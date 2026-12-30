# Private witness journal only. No controller, admission or recovery authority.
# Caller owns the process handles, journal, clock cap and 35 ms census.
function Write-Sighting($kind,$id,$detail) {
    if (++$script:count -gt 4096) { throw 'Observation capacity' }
    $record=[ordered]@{tick=[Diagnostics.Stopwatch]::GetTimestamp();utc=[datetime]::UtcNow.Ticks
        kind=$kind;id=$id;data=$detail}
    $writer.WriteLine(($record|ConvertTo-Json -Compress -Depth 6))
}

function Get-WitnessError($Record) {
    $e=$Record.Exception.GetBaseException()
    @{type=$e.GetType().FullName;hresult=$e.HResult;native=$e.NativeErrorCode
      message=$e.Message.Substring(0,[math]::Min(256,$e.Message.Length))}
}

function Save-Process($p,$source,[long]$at=[Diagnostics.Stopwatch]::GetTimestamp()) {
    $id=$p.Id
    try {
        $pin=$p.SafeHandle
        $created=$p.StartTime.ToUniversalTime().Ticks
        if (!$created -or $pin.IsInvalid -or $pin.IsClosed) { throw 'Missing discovery pin' }
    } catch {
        Write-Sighting 'Unavailable' $id @{source=$source;discovered=$at;error=Get-WitnessError $_}
        return
    }
    $key="$id/$created"
    if ($seen.ContainsKey($key)) {
        # A later census object cannot replace the original handle, even at the same PID.
        if (![object]::ReferenceEquals($seen[$key].process,$p)) { $p.Dispose() }
        return
    }
    $until=[math]::Min($at+$frequency,[long]$watchUntil)
    $seen[$key]=@{process=$p;pin=$pin;id=$id;created=$created;source=$source;discovered=$at
        until=$until;closed=$false;window=$false;match=$false;attempts=0;known=@{};state='pending'}
    Write-Sighting 'Discovery' $id @{created=$created;source=$source;discovered=$at;until=$until}
}

function Get-WitnessTick { [Diagnostics.Stopwatch]::GetTimestamp() }

function Test-WitnessPin($item) {
    $p=$item.process
    !$item.pin.IsInvalid -and !$item.pin.IsClosed -and [object]::ReferenceEquals($item.pin,$p.SafeHandle) -and
        $p.Id -eq $item.id -and $p.StartTime.ToUniversalTime().Ticks -eq $item.created
}

function Complete-WitnessRecord($item,$state,$reason,$fields=@{}) {
    if ($item.state -ne 'pending') { throw 'Duplicate identity verdict' }
    $item.state=$state
    Write-Sighting 'Identity' $item.id ([ordered]@{
        created=$item.created;source=$item.source;discovered=$item.discovered;until=$item.until
        attempts=$item.attempts;metadata=$state;reason=$reason;verified=$item.verified
        path=$fields.path;session=$fields.session;parent=$fields.parent;parentBorn=$fields.parentBorn
        arguments=$fields.arguments;imageHash=$fields.imageHash
    })
}

function Read-WitnessRows($entries) {
    # One local query per census, even for simultaneous children. Keep the
    # existing CIM timeout. Only rows for pinned processes are requested.
    $filter=($entries | ForEach-Object { "ProcessId=$($_.id)" }) -join ' OR '
    Get-CimInstance Win32_Process -Filter $filter -OperationTimeoutSec 2 -ErrorAction Stop
}

# Query the retained kernel object directly. Process.Path may block on
# loader startup and return null. Still require the separate live CIM path.
function Read-WitnessImage($process) { [WindowsExchange]::Image($process) }

function Update-WitnessIdentities {
    $pending=@()
    foreach ($item in $seen.Values) {
        if ($item.closed -or $item.state -ne 'pending') { continue }
        $item.until=[math]::Min([long]$item.until,[long]$watchUntil)
        if (!(Test-WitnessPin $item)) { Complete-WitnessRecord $item contradictory pin; continue }
        if ($item.process.WaitForExit(0)) { Complete-WitnessRecord $item incomplete exited; continue }
        $at=Get-WitnessTick
        if ($at -ge $item.until) { Complete-WitnessRecord $item incomplete deadline; continue }
        $item.attempts++
        $item.sample=@{created=$item.created;attempt=$item.attempts;start=$at;until=$item.until
            values=@{};errors=@{};missing=@();conflict=@()}
        $p=$item.process
        $v=$item.sample.values
        $errors=$item.sample.errors
        try { $p.Refresh(); $v.path=Read-WitnessImage $p } catch { $errors.path=Get-WitnessError $_ }
        try { $v.session=$p.SessionId } catch { $errors.session=Get-WitnessError $_ }
        try { $v.name=$p.ProcessName } catch { $errors.name=Get-WitnessError $_ }
        if ($v.name -eq $name) { $item.match=$true }
        $pending+=$item
    }
    if (!$pending.Count) { return }
    $queryError=$null
    try { $rows=@(Read-WitnessRows $pending) }
    catch { $rows=@(); $queryError=Get-WitnessError $_ }
    foreach ($item in $pending) {
        $s=$item.sample
        $v=$s.values
        $errors=$s.errors
        $matchesForId=@($rows | Where-Object ProcessId -eq $item.id)
        $s.rows=$matchesForId.Count
        if ($queryError) { $errors.cim=$queryError }
        if ($s.rows -gt 1) { $s.conflict+='multiple rows' }
        $required=@('path','session','name','cimPath','cimSession','cimBorn','parent','parentBorn')
        if ($s.rows -eq 1) {
            $row=$matchesForId[0]
            $v.cimPath=$row.ExecutablePath
            $v.cimSession=$row.SessionId
            $v.parent=$row.ParentProcessId
            if ($row.CreationDate) {
                try { $v.cimBorn=$row.CreationDate.ToUniversalTime().Ticks }
                catch { $errors.cimBorn=Get-WitnessError $_ }
            }
            if ($v.cimBorn -and [math]::Abs($v.cimBorn-$item.created) -ge 10) { $s.conflict+='birth' }
            if ($null -ne $v.session -and $null -ne $v.cimSession -and $v.session -ne $v.cimSession) {
                $s.conflict+='session'
            }
            if ($v.path -and $v.cimPath -and $v.path -ne $v.cimPath) { $s.conflict+='path' }
            if ($v.parent -and !$s.conflict.Count) {
                try {
                    $ancestor=Get-Process -Id $v.parent -ErrorAction Stop
                    try { $v.parentBorn=$ancestor.StartTime.ToUniversalTime().Ticks }
                    finally { $ancestor.Dispose() }
                    if ($v.parentBorn -gt $item.created) { $s.conflict+='parent lifetime' }
                } catch { $errors.parentBorn=Get-WitnessError $_ }
            }
        }
        # Only collect command lines and hashes for the monitored image.
        if ($item.match) {
            $required+='arguments','imageHash'
            if (!$s.conflict.Count -and $s.rows -eq 1 -and $v.cimBorn) {
                $v.arguments=$row.CommandLine
                if ($v.path -and $v.cimPath) {
                    try { $v.imageHash=(Get-FileHash -LiteralPath $v.path -ErrorAction Stop).Hash }
                    catch { $errors.imageHash=Get-WitnessError $_ }
                }
            }
        }
        # Partial observations only constrain later attempts. Never fill a
        # missing field with a previous sample or data from another process.
        foreach ($key in $required) {
            $value=$v[$key]
            if ([string]::IsNullOrWhiteSpace([string]$value) -or
                ($key -in 'parent','parentBorn','cimBorn' -and $value -le 0)) {
                $s.missing+=$key
            } elseif ($item.known.ContainsKey($key)) {
                if ($item.known[$key] -cne $value) { $s.conflict+=$key }
            } else { $item.known[$key]=$value }
        }
        if (!(Test-WitnessPin $item)) { $s.conflict+='pin' }
        $s.exited=$item.process.WaitForExit(0)
        $s.finish=Get-WitnessTick
        $s.outcome=if ($s.conflict.Count) { 'contradictory' }
            elseif ($s.exited) { 'exited' }
            elseif ($s.finish -ge $item.until) { 'deadline' }
            elseif ($errors.Count -or $s.missing.Count) { 'pending' }
            elseif ($item.match) { 'bound' }
            else { 'context' }
        Write-Sighting 'IdentityAttempt' $item.id $s
        switch ($s.outcome) {
            'pending' { }
            'contradictory' { Complete-WitnessRecord $item contradictory conflict }
            'exited' { Complete-WitnessRecord $item incomplete exited }
            'deadline' { Complete-WitnessRecord $item incomplete deadline }
            default {
                if ($s.outcome -eq 'bound') { $item.verified=$s.finish }
                Complete-WitnessRecord $item $s.outcome complete $v
            }
        }
        $item.Remove('sample')
    }
}
