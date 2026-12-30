#requires -Version 7.4
# Closed qualification profiles. Dot-sourcing this library never starts a process.
$frequency=[Diagnostics.Stopwatch]::Frequency
$install=Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) SimHub
$exe="$install\SimHubWPF.exe"
$log="$install\Logs\SimHub.txt"
$root=Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) LalaDevelopmentTools
$inventory="$env:USERPROFILE\AppData\Local\Temp\Lala-W002H-Laptop-90d712de-preapproval"
$phases='Received','Armed','RecordingConfirmed','Advancing','Queued','Admitted','Invoking','Returned','SdkCleared'
$utf8=[Text.UTF8Encoding]::new($false,$true)
. "$PSScriptRoot/../PairState.ps1"
. "$PSScriptRoot/../Forwarding.ps1"
if (Test-Path "$PSScriptRoot/IdleProfile.ps1") { . "$PSScriptRoot/IdleProfile.ps1" }

function Get-Tick { [Diagnostics.Stopwatch]::GetTimestamp() }
function ConvertTo-Wire($Value) { ConvertTo-Json -InputObject $Value -Depth 12 -Compress -WarningAction Stop }
function Get-Digest([string]$Text) { [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($utf8.GetBytes($Text))) }

function Assert-Local([string]$Path) {
    $p=[IO.Path]::GetFullPath($Path)
    if ($p.StartsWith('\\') -or [IO.DriveInfo]::new([IO.Path]::GetPathRoot($p)).DriveType -ne 'Fixed') { throw 'Local disk required' }
    while ($p) {
        if (([IO.File]::Exists($p) -or [IO.Directory]::Exists($p)) -and
            ([IO.File]::GetAttributes($p) -band [IO.FileAttributes]::ReparsePoint)) { throw 'Redirected path' }
        $p=[IO.Path]::GetDirectoryName($p)
    }
}

function Read-Record($Path,$Limit=8192) {
    Assert-Local $Path
    $stream=[IO.File]::Open($Path,'Open','Read','Read,Delete')
    try {
        if (!$stream.Length -or $stream.Length -gt $Limit) { throw 'Invalid record length' }
        $bytes=[byte[]]::new($stream.Length)
        $stream.ReadExactly($bytes,0,$bytes.Length)
        $utf8.GetString($bytes)
    } finally { $stream.Dispose() }
}

function Write-Record($Path,[string]$Text,[switch]$Replace,[int]$Limit=8192) {
    Assert-Local $Path
    $bytes=$utf8.GetBytes($Text)
    if (!$bytes.Length -or $bytes.Length -gt $Limit) { throw 'Record exceeds budget' }
    $tmp="$Path.$([guid]::NewGuid()).tmp"
    $stream=[IO.File]::Open($tmp,'CreateNew','Write','None')
    try { $stream.Write($bytes,0,$bytes.Length); $stream.Flush($true) } finally { $stream.Dispose() }
    if ($Replace -and [IO.Path]::GetFileName($Path) -ceq 'pulse') {
        Initialize-WindowsExchange
        [WindowsExchange]::PublishPulse($tmp,$Path)
    } else {
        [IO.File]::Move($tmp,$Path,$Replace.IsPresent)
    }
}

function Assert-Shape($Actual,$Spec,[int]$Depth=0) {
    if ($Actual.ValueKind -ne $Spec.ValueKind) { throw 'Wrong JSON type' }
    switch ($Spec.ValueKind.ToString()) {
        Object {
            $keys=[Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
            foreach ($pair in $Actual.EnumerateObject()) {
                if (!$keys.Add($pair.Name)) { throw 'Duplicate key' }
                $field=$Spec.GetProperty($pair.Name)
                if (!$Depth -and $pair.Name -ceq 'name') {
                    if ($pair.Value.GetString() -cnotmatch '\A[A-Za-z0-9 _-]{1,80}\z') { throw 'Display name' }
                } elseif (!$Depth -and $pair.Name -ceq 'campaignId') {
                    $id=$pair.Value.GetString()
                    if ($id -cne [guid]::ParseExact($id,'D').ToString() -or $id -eq [guid]::Empty.ToString()) { throw 'Campaign ID' }
                } else { Assert-Shape $pair.Value $field ($Depth+1) }
            }
            foreach ($pair in $Spec.EnumerateObject()) { if (!$keys.Contains($pair.Name)) { throw 'Missing key' } }
        }
        Array {
            if ($Actual.GetArrayLength() -ne $Spec.GetArrayLength()) { throw 'Wrong array length' }
            for ($i=0;$i -lt $Spec.GetArrayLength();$i++) { Assert-Shape $Actual[$i] $Spec[$i] ($Depth+1) }
        }
        default { if ($Actual.GetRawText() -cne $Spec.GetRawText()) { throw 'Unsupported value' } }
    }
}

function Read-Campaign([string]$Text) {
    if ($utf8.GetByteCount($Text) -gt 32768) { throw 'Plan too large' }
    $doc=[Text.Json.JsonDocument]::Parse($Text,[Text.Json.JsonDocumentOptions]::new())
    try {
        $kind=$doc.RootElement.GetProperty('profile').GetString()
        if ($kind -cnotin 'single','pair','idle') { throw 'Unknown profile' }
        $spec=[Text.Json.JsonDocument]::Parse([IO.File]::ReadAllText("$PSScriptRoot/$kind.json"),[Text.Json.JsonDocumentOptions]::new())
        try { Assert-Shape $doc.RootElement $spec.RootElement } finally { $spec.Dispose() }
        $Text|ConvertFrom-Json
    } finally { $doc.Dispose() }
}

function Get-Families($Plan) {
    if ($Plan.profile -ceq 'idle') { return @{items=@();digest=Get-Digest '[]'} }
    $items=@(for ($i=0;$i -lt $Plan.recordings.Count;$i++) { Get-Recording $Plan $i })
    @{items=$items;digest=Get-Digest (ConvertTo-Wire @($items.digest))}
}

function Get-Recording($Plan,$IndexNumber=0) {
    $record=$Plan.recordings[$IndexNumber]
    $base="$install\Replays\IRacing\$($record.file).json"
    $approved=Import-Csv -LiteralPath "$inventory\selected.csv"
    $lengths=Import-Csv -LiteralPath "$inventory\replays.csv"
    $files=foreach ($path in $base,"$base.metadata","$($base)idx") {
        Assert-Local $path
        $pin=@($approved|Where-Object Path -eq $path)
        $size=@($lengths|Where-Object FullName -eq $path)
        $item=Get-Item -LiteralPath $path
        if ($pin.Count -ne 1 -or $size.Count -ne 1 -or $item.Length -ne $size[0].Length -or
            (Get-FileHash -LiteralPath $path).Hash -cne $pin[0].Hash) { throw 'Recording family modified' }
        [ordered]@{path=$path;length=$item.Length;modified=$item.LastWriteTimeUtc.Ticks;hash=$pin[0].Hash}
    }
    $meta=Get-Content -Raw -LiteralPath "$base.metadata"|ConvertFrom-Json
    if ($meta.GameAndReader -cne $Plan.game -or $meta.IsEmpty -ne $false -or $meta.TrackName -cne $record.track -or
        $meta.CarModel -cne $record.car -or $meta.Description -cne $record.description -or
        [math]::Abs(($meta.EndDate-$meta.StartDate).TotalSeconds-$record.durationSeconds) -gt 0.001) { throw 'Metadata mismatch' }
    $index=[IO.File]::ReadAllBytes("$($base)idx")
    if ($index[0] -ne 2 -or $index.Length -ne 5+25*$record.records) { throw 'Index format' }
    $last=-1
    $time=-1
    for ($i=5;$i -lt $index.Length;$i+=25) {
        $offset=[BitConverter]::ToInt64($index,$i+1)
        $stamp=[BitConverter]::ToDouble($index,$i+17)
        if ($index[$i] -ne 1 -or $offset -le $last -or $offset -ge $files[0].length -or
            ![double]::IsFinite($stamp) -or $stamp -le $time) { throw 'Invalid recording index' }
        $last=$offset
        $time=$stamp
    }
    if ([math]::Abs($time-$record.durationSeconds) -gt 0.001 -or $time -le 25) { throw 'Duration or EOF margin' }
    @{ files=$files; digest=Get-Digest (ConvertTo-Wire $files); expected=$record }
}

function Assert-ReplayAllowed($C) {
    if ($C.plan.profile -eq 'idle' -or ($C.space -and $C.space.IdleOnly)) { throw 'Idle replay inhibited' }
}

function New-Permission($C) {
    Assert-ReplayAllowed $C
    $ordinal=if ($C.first) { 2 } else { 1 }
    $r=$C.plan.recordings[$ordinal-1]
    $offer=$C.offer
    $gate=if ($C.first) { $C.secondGate } else { [long]$C.guard.Origin }
    $now=Get-Tick
    # Alphabetical fields match DataContractJsonSerializer's canonical order.
    [ordered]@{
        campaignId=$C.plan.campaignId;entryUntil=$gate+15*$frequency
        expected=[ordered]@{car=$r.car;description=$r.description;durationSeconds=$r.durationSeconds;file=$r.file;records=$r.records;track=$r.track}
        family=$C.recording.digest;frequency=$frequency;gate=$(if ($C.first) {'B'} else {'A'});gateTick=$gate
        hostId=$offer.hostId;hostStart=$offer.hostStart;instance=$offer.instance
        invokeUntil=[math]::Min([long]($now+30*$frequency),[long]($gate+40*$frequency))
        issued=$now;offer=$offer.offer;operation='returnLiveOnce';ordinal=$ordinal;profile=$C.plan.profile;reader='IRacing'
        requestId=$C.id;schema=1;target=10;utc=[datetime]::UtcNow.Ticks
    }
}

function Add-Decision($C,$Phase,$Detail=$null) {
    $line=ConvertTo-Wire ([ordered]@{campaignId=$C.plan.campaignId;requestId=$C.id;ordinal=$C.ordinal;hostId=$C.hostId
        instance=$C.offer.instance;number=++$C.number;writer='controller';utc=[datetime]::UtcNow.Ticks
        tick=Get-Tick;phase=$Phase;detail=$Detail})
    $journal=[IO.File]::Open("$($C.run)/controller.jsonl",'Append','Write','Read')
    try {
        $bytes=$utf8.GetBytes($line+[Environment]::NewLine)
        $journal.Write($bytes,0,$bytes.Length)
        $journal.Flush($true)
    } finally { $journal.Dispose() }
}

function Update-Pulse($C) {
    $now=Get-Tick
    if ($now-$C.pulse -ge $frequency/2) {
        Write-Record "$($C.run)/pulse" "$now" -Replace
        $C.pulse=$now
    }
}

# Idle is the only replaceable offer. Commands, acknowledgements, pulses
# and sealed evidence must never inherit this read allowance.
function Assert-IdleWindow($C,[long]$Until,[long]$Reserve=0) {
    if ((Get-Tick)+$Reserve -ge $Until -or ($C.space -and $C.space.Stopped) -or
        ($C.target -and $C.target.HasExited) -or [IO.File]::Exists("$($C.run)/abort")) {
        throw 'Idle observation withdrawn or expired'
    }
}

function Read-Idle($C,[long]$Until) {
    $path="$($C.home)/idle.json"
    $audit=$C.idleReads
    $audit.last=@{ordinal=$C.ordinal;start=Get-Tick;until=$Until;attempts=0}
    $sample=$audit.last
    Assert-IdleWindow $C $Until
    $sample.attempts=1
    try { $raw=Read-Record $path }
    catch [IO.IOException] {
        $cause=$_.Exception.GetBaseException()
        $sample.first=@{type=$cause.GetType().FullName;hresult=$cause.HResult;tick=Get-Tick}
        # Only ERROR_FILE_NOT_FOUND or ERROR_SHARING_VIOLATION. A missing
        # directory, denied access, invalid bytes or content remain terminal.
        if ($C.plan.profile -ceq 'idle') { throw }
        if ($cause.HResult -notin -2147024894,-2147024864) { throw }
        Assert-IdleWindow $C $Until ([long]($frequency/100))
        Start-Sleep -Milliseconds 10
        Assert-IdleWindow $C $Until
        $sample.attempts=2
        $sample.secondTick=Get-Tick
        if (!$audit.first) { $audit.first=$sample.first }
        $audit.rereads++
        $raw=Read-Record $path
    }
    $sample.opened=Get-Tick
    Assert-IdleWindow $C $Until
    # Require the exact typed SDK shape for this profile. In particular, do not
    # collapse duplicate keys or allow PowerShell string/number coercion.
    $doc=[Text.Json.JsonDocument]::Parse([string]$raw)
    try {
        $data=[ordered]@{}
        foreach ($field in $doc.RootElement.EnumerateObject()) {
            if ($data.Contains($field.Name)) { throw 'Duplicate idle field' }
            if ($field.Name -ceq 'idleCampaign' -and $C.plan.profile -ceq 'idle') { $data.idleCampaign=$field.Value.GetString() }
            elseif ($field.Name -cin 'instance','offer','version') { $data[$field.Name]=$field.Value.GetString() }
            elseif ($field.Name -cin 'hostId','hostStart','frequency','expires','sequence','tick','utc') {
                $data[$field.Name]=$field.Value.GetInt64()
            } else { throw 'Unexpected idle field' }
        }
        if ($C.plan.profile -ceq 'idle') {
            if ($data.Count -ne 11 -or $data.idleCampaign -cne $C.plan.campaignId) { throw 'Idle profile mismatch' }
        } elseif ($data.Count -ne 10) { throw 'Incomplete idle advertisement' }
        [pscustomobject]$data
    } finally { $doc.Dispose() }
}

function Assert-Idle($C,[long]$Until=[long]::MaxValue,[string]$Previous) {
    # Before arming, the first read has no gate yet. Never move a known
    # expiry, original guard cap, handoff limit or dispatch margin.
    if ($C.plan.campaignId -cne [IO.Path]::GetFileName($C.run)) { throw 'Idle campaign changed' }
    if (!$C.guard -and $C.space) {
        $Until=[math]::Min($Until,[long]$C.prepareUntil)
    }
    if ($C.guard) {
        $Until=[math]::Min($Until,[long]$C.guard.Origin+[long]$C.guard.Seconds*$frequency)
        if ($C.plan.profile -ceq 'idle') {
            $Until=[math]::Min($Until,[long]$C.guard.Origin+15*$frequency)
        } elseif (!$C.sealed) {
            $gate=if ($C.ordinal -eq 2) { [long]$C.secondGate } else { [long]$C.guard.Origin }
            $Until=[math]::Min($Until,$gate+11*$frequency)
        }
    }
    if ($C.offer) { $Until=[math]::Min($Until,[long]$C.offer.expires) }
    if ($C.betweenDeadline) { $Until=[math]::Min($Until,[long]$C.betweenDeadline-4*$frequency) }
    $o=Read-Idle $C $Until
    $now=Get-Tick
    if ($o.hostId -ne $C.hostId -or $o.hostStart -ne $C.started -or $o.instance -cne $C.instance -or
        $o.version -cne '0.7.0.0' -or $o.sequence -lt 2 -or $o.frequency -ne $frequency -or
        $o.offer -cnotmatch '\A[a-f0-9]{32}\z' -or [IO.File]::Exists("$($C.home)/$($o.offer).rejected.json")) {
        throw 'Inactive offer'
    }
    # During handoff A's last advertisement can still be visible. It is
    # never admissible for B and cannot satisfy either fresh-sample check.
    if (!$C.offer -and $Previous -and $o.offer -ceq $Previous) { return }
    if ($o.tick -gt $now -or $now-$o.tick -ge $frequency -or $o.expires -le $now -or
        [math]::Abs(([datetime]::UtcNow.Ticks-$o.utc)/1e7-($now-$o.tick)/$frequency) -gt 1 -or
        ($C.offer -and ($o.offer -cne $C.offer.offer -or $o.expires -ne $C.offer.expires -or
            $o.sequence -lt $C.offer.sequence -or $o.tick -lt $C.offer.tick))) { throw 'Inactive offer' }
    Assert-IdleWindow $C ([math]::Min($Until,[math]::Min($o.expires,$o.tick+$frequency)))
    $C.idleReads.last.accepted=$o.sequence
    $C.offer=$o
}

function Assert-Workers($C) {
    $folder="$($C.run)/guards"
    if ($C.children.Count -ne 2 -or $C.children[0].Id -eq $C.children[1].Id -or
        (Read-Record "$folder/plan.json") -cne $C.planText) { throw 'Guard plan changed' }
    $idx=0
    foreach ($name in 'primary','reserve') {
        $worker=$C.children[$idx++]
        $prefix="$folder/$name"
        $ready="$($worker.Id) $($C.hostId) $($C.started) $($C.guard.Offset) $($worker.StartTime.ToUniversalTime().Ticks) $($C.guard.Origin) $($C.plan.profile)"
        if ($worker.HasExited -or (Read-Record "$prefix.ready").Trim() -cne $ready -or
            (Get-Item "$prefix.err").Length -or [IO.File]::Exists("$prefix.result") -or
            ([datetime]::UtcNow-(Get-Item "$prefix.csv").LastWriteTimeUtc).TotalSeconds -ge 3) { throw 'Guard unhealthy' }
    }
}

function Read-Receipts($Path) {
    # The worker owns this append-only journal. File.ReadAllLines denies its
    # write handle. Read exactly one bounded prefix, require complete lines.
    $stream=[IO.File]::Open($Path,'Open','Read','ReadWrite')
    try {
        $size=$stream.Length
        if ($size -gt 8192) { throw 'Oversized receipt journal' }
        if (!$size) { return }
        $data=[byte[]]::new($size)
        $stream.ReadExactly($data,0,$size)
        if ($data[-1] -ne 10) { throw 'Incomplete receipt' }
        $utf8.GetString($data,0,$size-1).Split([char]10) | ForEach-Object { $_.TrimEnd([char]13) }
    } finally { $stream.Dispose() }
}

function Read-Native($C) {
    foreach ($name in 'primary','reserve') {
        $file="$($C.run)/guards/$name.receipts"
        if (![IO.File]::Exists($file)) {
            if ($C.first -or $C.native[$name].Count) { throw 'Missing prior native receipt' }
            continue
        }
        $rows=@(Read-Receipts $file)
        if ($C.first) {
            if ($rows.Count -lt 2 -or $rows[0] -cne $C.first.native[$name][0].line -or
                $rows[1] -cne $C.first.native[$name][1].line) { throw 'First native receipts changed' }
            $rows=@($rows | Select-Object -Skip 2)
        }
        if ($rows.Count -gt 2 -or $rows.Count -lt $C.native[$name].Count) { throw 'Invalid receipt count' }
        for ($i=0;$i -lt $rows.Count;$i++) {
            $parts=$rows[$i].Split(',')
            $event=$parts[-1].Split('|')
            if ($event[0] -cne @('Replay','Live')[$i] -or $parts.Count -ne 3 -or !$C.dispatch) { throw 'Unexpected native transition' }
            $utc=[datetime]::Parse($event[1]).ToUniversalTime().Ticks
            $observed=[datetime]::Parse($parts[0]).ToUniversalTime().Ticks
            $elapsed=[double]$parts[1]
            $tick=[long]$C.guard.Origin+[long]($frequency*$elapsed)
            if (!$i -and $tick -ge $C.permission.entryUntil) { throw 'Late native acknowledgement' }
            if ($utc -lt $C.dispatch.utc-10000 -or $observed -lt $utc-100000 -or $observed-$utc -gt 2e7 -or
                $tick -lt $C.dispatch.tick -or $tick -gt (Get-Tick)) { throw 'Out of window native event' }
            if ($i -lt $C.native[$name].Count) {
                if ($C.native[$name][$i].line -cne $rows[$i]) { throw 'Rewritten native evidence' }
                continue
            }
            $receipt=@{line=$rows[$i];utc=$utc;received=$tick;at=$tick-[long]([math]::Max(0.0,($observed-$utc)/1e7)*$frequency)}
            if (!$i -and $C.first) {
                if ($receipt.at -le $C.secondGate -or $tick -ge $C.betweenDeadline) { throw 'Intermediate deadline' }
                $C.intermediateSeconds=($utc-$C.first.native.primary[1].utc)/1e7
                if ($C.intermediateSeconds -le 0 -or $C.intermediateSeconds -ge 35) { throw 'Intermediate interval' }
            }
            $C.native[$name]+=$receipt
            Add-Decision $C "$name.$($event[0])" $receipt
            if (!$i -and (!$C.replay -or $receipt.at -lt $C.replay)) { $C.replay=$receipt.at }
        }
    }
}

# Independently validate partial SDK evidence. A partial sample starts the
# existing clocks but cannot contribute to either positive progress sample.
function Test-RecordingContext($C,$Row) {
    $r=$C.permission.expected
    if ($Row.CallbackManager -cne 'True' -or $Row.HasManager -cne 'True' -or
        $Row.HasFrame -cnotin 'True','False' -or $Row.HasStatus -cnotin 'True','False' -or
        $Row.HasMetadata -cnotin 'True','False' -or ($Row.DataCore -and $Row.DataCore -cne 'Replay') -or
        ($Row.FrameRaw -and $Row.FrameRaw -cne 'Replay') -or
        ($Row.HasFrame -ceq 'True' -and $Row.FrameState -cnotin 'Reported','NoMode') -or
        ($Row.HasFrame -ceq 'False' -and $Row.FrameState -cne 'NoFrame') -or
        $Row.FrameMode -cnotin 'Unknown','Replay') { throw 'Unsafe Replay context' }
    if ($Row.HasStatus -ceq 'False') {
        if ($C.statusSeen -or $Row.StatusState -cne 'Absent' -or $Row.StatusIdentity -cne 'Absent' -or
            $Row.HasMetadata -cne 'False' -or $Row.File -or $Row.Position) { throw 'Unexpected absent status' }
        return $false
    }
    if (($C.statusSeen -and $Row.StatusIdentity -cne 'Same') -or
        (!$C.statusSeen -and $C.first -and $Row.StatusIdentity -cnotin 'Changed','PreviousCollected') -or
        (!$C.statusSeen -and !$C.first -and $Row.StatusIdentity -cne 'First') -or
        $Row.StatusState -cnotin 'Populated','Incomplete' -or
        ($Row.File -and $Row.File -cne "$($r.file).json") -or ($Row.Reader -and $Row.Reader -cne 'IRacing') -or
        ($Row.Car -and $Row.Car -cne $r.car) -or ($Row.Track -and $Row.Track -cne $r.track) -or
        ($Row.Description -and $Row.Description -cne $r.description) -or
        $Row.TotalRecords -cne [string]$r.records -or $Row.RangeMax -cne [string]$r.records -or
        $Row.UseTimestamps -cne 'True' -or $Row.HasTimestamps -cne 'True' -or
        $Row.IsPaused -cne 'False' -or $Row.Speed -cne '1' -or $Row.RangeMin -cne '0' -or
        $Row.Position -cnotmatch '^[0-9]+$' -or (!$C.progress.Count -and [int]$Row.Position -gt 65) -or
        ($C.statusSeen -and [int]$Row.Position -lt $C.lastPosition) -or
        ($C.progress.Count -and [int]$Row.Position -le $C.progress[-1].position)) {
        throw 'Recording or advancement mismatch'
    }
    $C.statusSeen=$true
    $C.lastPosition=[int]$Row.Position
    return $Row.HasFrame -ceq 'True' -and $Row.FrameState -ceq 'Reported' -and
        $Row.FrameMode -ceq 'Replay' -and $Row.DataCore -ceq 'Replay' -and
        $Row.StatusState -ceq 'Populated' -and $Row.HasMetadata -ceq 'True' -and
        $Row.File -and $Row.Reader -and $Row.Car -and $Row.Track -and
        [string]$Row.Description -ceq [string]$r.description
}

function Read-Exchange($C) {
    if ([IO.File]::Exists("$($C.home)/$($C.offer.offer).rejected.json")) { throw 'Exchange rejected or unavailable' }
    foreach ($kind in 'event','sample') {
        $items=if ($kind -eq 'event') { 'events' } else { 'samples' }
        $folder=if ($kind -eq 'event') { 'acknowledgements' } else { 'observations' }
        while ($true) {
            $number=$C[$items].Count+1
            $name='{0}-{1:D3}.json' -f $kind,$number
            $file="$($C.home)/out/$($C.id)/$name"
            if (![IO.File]::Exists($file)) { break }
            $raw=Read-Record $file
            Write-Record "$($C.slot)/$folder/$name" $raw
            $v=$raw|ConvertFrom-Json
            $last=$C[$items][-1]
            if ($v.number -ne $number -or $v.digest -cne $C.digest -or
                (ConvertTo-Wire $v.binding) -cne $C.wire -or $v.outcome -cne 'Observed' -or
                $v.tick -lt $C.permission.issued -or $v.tick -gt (Get-Tick) -or ($last -and $v.tick -lt $last.tick) -or
                [math]::Abs(($v.utc-$C.permission.utc)/1e7-($v.tick-$C.permission.issued)/$frequency) -gt 1) { throw "Invalid $name" }
            if ($kind -eq 'event') {
                if ($v.phase -cne $phases[$number-1] -or $number -gt $phases.Count -or
                    ($number -gt 2 -and (!$C.dispatch -or $v.tick -lt $C.dispatch.tick))) { throw 'Unexpected SDK phase' }
                Add-Decision $C $v.phase $v.tick
            } else {
                if ($number -gt 96 -or $v.phase -cne 'Observation' -or ($last -and
                    ($v.sequence -ne $last.sequence+1 -or $v.tick-$last.tick -ge $frequency))) { throw 'Sample gap' }
                $row=$v.csv|ConvertFrom-Csv -Header $C.header
                if ($row.Instance -cne $C.instance -or $row.Sequence -ne $v.sequence -or $row.ManagerIdentity -ne 'Same' -or
                    $row.Faults -or $row.ManagerMode -cne $row.ModeAfter -or $row.ManagerState -cne 'Observed') { throw 'SDK continuity' }
                if ($row.ManagerMode -ceq 'Replay') {
                    if (!$C.dispatch -or $v.tick -lt $C.dispatch.tick -or $C.cleared) { throw 'Unexpected Replay' }
                    if (!$C.transition) { $C.transition=@{tick=$v.tick;sequence=$v.sequence} }
                    if (Test-RecordingContext $C $row) {
                        $C.progress+=@{tick=$v.tick;position=[int]$row.Position;sequence=$v.sequence}
                    } elseif ($C.progress.Count) { throw 'Lost recording context' }
                } elseif ($row.ManagerMode -ceq 'Live' -and $row.StatusState -ceq 'Absent' -and
                    $row.HasFrame -eq 'False' -and !$row.File -and !$row.Position) {
                    if ($C.transition -and !$C.progress.Count) { throw 'Replay reverted during entry' }
                    if ($C.progress.Count) { $C.cleared++ }
                } else { throw 'Unexpected SDK state' }
            }
            $C[$items]+=$v
        }
    }
}

function Assert-Timing($C) {
    $now=Get-Tick
    $p=$C.permission
    $n=$C.events.Count
    $last=if ($C.samples.Count) { $C.samples[-1].tick } else { $p.issued }
    if (($n -lt 2 -and $now-$p.issued -ge 2*$frequency) -or
        ($n -ge 2 -and $C.events[1].tick-$p.issued -ge 2*$frequency)) { throw 'Permission timeout' }
    if ($now-$last -ge 2*$frequency) { throw 'SDK silence' }
    if ([IO.File]::Exists("$($C.run)/abort")) { throw 'Campaign aborted' }
    $first=$C.replay
    if ($C.transition -and (!$first -or $C.transition.tick -lt $first)) { $first=$C.transition.tick }
    if ($C.progress.Count -and (!$first -or $C.progress[0].tick -lt $first)) { $first=$C.progress[0].tick }
    $a=$C.native.primary
    $b=$C.native.reserve
    for ($i=0;$i -lt [math]::Min($a.Count,$b.Count);$i++) {
        if ($a[$i].utc -ne $b[$i].utc) { throw 'Native journals disagree' }
    }
    if (!$C.deliveryTick) {
        if ($C.first -and (!$a.Count -or !$b.Count) -and $now -ge $C.betweenDeadline) { throw 'Intermediate deadline' }
        if ($now -ge $p.entryUntil) { throw 'Playback acknowledgement timeout' }
        if ($first -and $now-$first -ge 3*$frequency) { throw 'Missing playback acknowledgement' }
        if ($now -ge $p.invokeUntil -or $a.Count -gt 1 -or $b.Count -gt 1 -or $C.cleared -or $n -gt 4) {
            throw 'Permission expired or premature transition'
        }
        # Even a clean process exit needs independent playback evidence.
        if ($C.launchExited -and $a.Count -eq 1 -and $b.Count -eq 1 -and $n -eq 4 -and $C.progress.Count -ge 2) {
            if ($C.events[2].sequence -ne $C.progress[0].sequence -or
                $C.events[3].sequence -ne $C.progress[1].sequence -or
                $C.progress[1].position -le $C.progress[0].position -or
                $C.progress[1].tick -le $C.progress[0].tick -or
                $now-$last -ge $frequency) { throw 'Playback evidence mismatch' }
            $C.deliveryTick=$now
            Add-Decision $C PlaybackConfirmed @{exitCode=$C.launch.exitCode;first=$C.progress[0];second=$C.progress[1]}
        }
    }
    if ($C.deliveryTick -and ($a.Count -gt 1 -or $b.Count -gt 1 -or $C.cleared) -and
        $now-$C.transition.tick -lt 9.65*$frequency) { throw 'Premature Live' }
    if ($first -and !$C.sealed -and $now-$first -ge 13*$frequency) {
        throw 'Return unconfirmed. Select Live immediately.'
    }
}

function Test-Transport($C) {
    if ($C.events.Count -ne 9 -or $C.cleared -lt 2 -or $C.progress.Count -lt 2 -or !$C.deliveryTick -or
        $C.native.primary.Count -ne 2 -or $C.native.reserve.Count -ne 2) { return $false }
    $events=$C.events
    $first=$C.progress[0]
    $last=$C.progress[-1]
    $call=$events[6]
    if ($events[2].sequence -ne $first.sequence -or $events[3].sequence -ne $C.progress[1].sequence -or
        $events[8].sequence -ne $last.sequence+2 -or $call.sequence -ne $last.sequence -or
        $last.position -lt 550 -or $last.position -gt 690 -or
        ($last.tick-$C.transition.tick)/$frequency -lt 9.65 -or ($last.tick-$C.transition.tick)/$frequency -gt 11 -or
        $call.tick -ge $C.permission.invokeUntil -or $events[7].tick -gt $C.samples[-$C.cleared].tick) { throw 'SDK timing mismatch' }
    foreach ($i in 0,1) {
        if ($C.native.primary[$i].utc -ne $C.native.reserve[$i].utc) { throw 'Native journals disagree' }
    }
    foreach ($name in 'primary','reserve') {
        $live=$C.native[$name][1]
        if ($live.received -lt $call.tick -or $live.utc -lt $call.utc-10000) { throw 'Premature native Live' }
    }
    return $true
}

function Start-ReplayLauncher($C) {
    Assert-ReplayAllowed $C
    if (!$C.space -or $C.space.Stopped -or $C.permission.expected.file -cne (Get-ForwardArguments $C.ordinal).Split(' ')[2]) {
        throw 'Unowned or withdrawn dispatch'
    }
    $C.space.Start($C.ordinal,$exe,(Get-ForwardArguments $C.ordinal),$install,($C.permission.entryUntil-4*$frequency))
}

# Protected campaigns require a live independent witness before both gates.
function Assert-Witness($C) {
    if (!$env:LALA_PROCESS_OBSERVATION) {
        if ($C.space) { throw 'Missing process witness' }
        return
    }
    $fields=[IO.File]::ReadAllText("$env:LALA_PROCESS_OBSERVATION/witness.ready").Split(' ')
    $watch=Get-Process -Id $fields[0]
    if ($fields.Count -ne 5 -or $watch.HasExited -or $watch.StartTime.ToUniversalTime().Ticks -ne $fields[1] -or
        $fields[2] -ne $PID -or [long]$fields[3] -ne (Get-Process -Id $PID).StartTime.ToUniversalTime().Ticks -or
        $fields[4] -cne $C.plan.campaignId -or ($C.plan.profile -cne 'single' -and !$C.space)) { throw 'Diagnostic witness lost' }
}

function Invoke-StartOnce($C) {
    Assert-ReplayAllowed $C
    if ($C.dispatch -or $C.events.Count -ne 2 -or $C.ordinal -ne $C.permission.ordinal -or $C.plan.profile -cne $C.permission.profile) { throw 'Start refused' }
    if ($C.first) {
        Assert-FirstResult $C
        if ((Get-Tick)+4*$frequency -ge $C.betweenDeadline -or $C.offer.offer -ceq $C.first.offer.offer -or
            $C.id -ceq $C.first.id -or $C.permission.gateTick -ne $C.secondGate) { throw 'Second start refused' }
    }
    Assert-Witness $C
    $intent=[ordered]@{binding=$C.permission;digest=$C.digest;tick=Get-Tick}
    $intentWire=ConvertTo-Wire $intent
    $intentHash=Get-ForwardDigest $intentWire
    $session=[Diagnostics.Process]::GetCurrentProcess().SessionId
    Write-Record "$($C.slot)/start-intent.json" $intentWire
    Assert-Idle $C
    Assert-Workers $C
    Assert-Host $C
    foreach ($file in $C.recording.files) {
        $item=Get-Item -LiteralPath $file.path
        if ($item.Length -ne $file.length -or $item.LastWriteTimeUtc.Ticks -ne $file.modified) { throw 'Recording changed' }
    }
    if ((Get-Tick)+4*$frequency -ge $C.permission.entryUntil -or [IO.File]::Exists("$($C.run)/abort") -or
        (Read-Record "$($C.home)/inbox/$($C.offer.offer).claimed.json") -cne $C.wire -or
        (Get-Item $log).Length -lt $C.guard.Offset) { throw 'Unsafe dispatch' }
    Read-Native $C
    if ([IO.File]::Exists("$($C.run)/abort") -or [IO.File]::Exists("$($C.home)/$($C.offer.offer).rejected.json") -or
        (Get-Tick)+4*$frequency -ge $C.permission.entryUntil) { throw 'Dispatch withdrawn' }
    if ($C.space) { $C.space.Begin($C.permission.entryUntil-4*$frequency) }
    try {
        $C.dispatch=@{tick=Get-Tick;utc=[datetime]::UtcNow.Ticks}
        $C.launch=@{dispatch=$C.dispatch;state='CreationPending'}
        try {
            $process=Start-ReplayLauncher $C
            if (!$process -or $process.Id -eq $C.hostId) { throw 'Invalid launcher process' }
            $C.launcher=$process
        } catch {
            $C.launch.state='CreationUnconfirmed'
            throw
        }
        $C.launch=@{id=$C.launcher.Id;created=$C.launcher.StartTime.ToUniversalTime().Ticks;dispatch=$C.dispatch;state='Created'}
        # Create-only atomic publication before journal I/O. A failure consumes this dispatch.
        $receipt=New-ForwardReceipt $C.guard $C.permission $intentHash $C.dispatch $C.launch.id $C.launch.created $session
        Write-Record "$($C.run)/guards/launch-$($C.ordinal).json" $receipt
    } finally { if ($C.space) { $C.space.End() } }
    Add-Decision $C LauncherCreated $C.launch
    Add-Decision $C Dispatch $C.launch
    Assert-Host $C
}

function Update-Launcher($C,[switch]$CollectOnly) {
    if (!$C.launcher -or $C.launchExited) { return }
    if ($C.launcher.HasExited) {
        $now=Get-Tick
        $C.launchExited=$true
        $C.launch.state='Exited'
        $C.launch.exitCode=$C.launcher.ExitCode
        $C.launch.observed=$now
        $C.launch.exitUtc=Get-ForwardExit $C.launcher $C.launch.created
        Write-Record "$($C.slot)/launcher.json" (ConvertTo-Wire $C.launch)
        Add-Decision $C LauncherExited $C.launch
        if (!$CollectOnly -and (($C.launch.exitUtc -and $C.launch.exitUtc-$C.dispatch.utc -ge 20000000L) -or
            (!$C.launch.exitUtc -and $now-$C.dispatch.tick -ge 2*$frequency))) { throw 'Launcher ceiling' }
        if (!$CollectOnly -and $now -ge $C.permission.entryUntil) { throw 'Late launcher exit' }
    } elseif (!$CollectOnly -and ((Get-Tick) -ge $C.permission.entryUntil -or
        (Get-Tick)-$C.dispatch.tick -ge 2*$frequency)) { throw 'Launcher did not exit' }
}

function Assert-Host($C) {
    if ($C.space -and $C.space.Failed) { throw 'Campaign stopped' }
    $target=$C.target
    $target.Refresh()
    $extra=@(Get-Process SimHubWPF | Where-Object Id -ne $C.hostId)
    if ($target.HasExited -or $target.Path -ne $exe -or $target.StartTime.ToUniversalTime().Ticks -ne $C.started -or
        $target.SessionId -ne (Get-Process -Id $PID).SessionId -or !$target.Responding -or
        !$C.window -or $target.MainWindowHandle.ToInt64() -ne $C.window -or
        ($extra.Count -and ($extra.Count -ne 1 -or !$C.launcher -or $extra[0].Id -ne $C.launcher.Id -or
            $extra[0].StartTime.ToUniversalTime().Ticks -ne $C.launch.created)) -or
        (Get-Process iRacingSim* -ErrorAction SilentlyContinue) -or (Get-Item $log).CreationTimeUtc.Ticks -ne $C.logStart) {
        throw 'Host changed or unsafe'
    }
}

function Connect-Observer($C) {
    $target=Get-Process -Id $C.hostId
    $C.started=$target.StartTime.ToUniversalTime().Ticks
    $C.window=$target.MainWindowHandle.ToInt64()
    $C.logStart=(Get-Item $log).CreationTimeUtc.Ticks
    if ($target.Path -ne $exe -or $C.started -le $C.baseline -or $C.started -gt [datetime]::UtcNow.Ticks) { throw 'Require a fresh host' }
    $C.target=$target
    Assert-Host $C
    $settings=Get-Content -Raw "$install/PluginsData/Common/LalaPlugin/GlobalSettings.json"|ConvertFrom-Json
    if ($settings.EnablePropertySnapshot -ne $false -or $settings.PropertySnapshotRollingActive -ne $false) { throw 'Snapshot must be off' }
    $dll="$install/LalaDevelopmentTools.dll"
    $candidate="$PSScriptRoot/../bin/002IB6A/Release/LalaDevelopmentTools.dll"
    if ((Get-FileHash $exe).Hash -ne 'B43112A9C31DD578A65D60F03EA73DB538C9460B4F2B26A4E035D99CE546EC14' -or
        (Get-FileHash "$install/LaunchPlugin.dll").Hash -ne '4D78AF546CE9D03B699B848D5754FBC57978367715FE47DEF36155FD66E04FAD' -or
        (Get-FileHash $dll).Hash -ne (Get-FileHash $candidate).Hash) { throw 'Installed binary mismatch' }
    $lines=Get-Content -LiteralPath $log
    $startup=@($lines -cmatch 'Starting SimHub v9\.13\.11 ')
    $match=@($lines -cmatch '\[LalaDevTools\] Started v=0\.7\.0\.0 id=[a-f0-9]{32} samples=0$')
    if ($startup.Count -ne 1 -or !$match.Count -or $lines -match 'Replay mode : Replay|Replay restarted|Property snapshot\b|Final Exit|\] ERROR -' -or
        $match[-1] -cnotmatch ' id=([a-f0-9]{32}) samples=0$') { throw 'Host log preflight' }
    $C.instance=$Matches[1]
    if ($C.plan.profile -ceq 'idle' -and ($match.Count -ne 1 -or $lines -match 'Replay mode : (?!Live)|Recording started')) {
        throw 'Non-idle startup'
    }
    $C.home="$root/instances/$($C.instance)"
    $C.header=(Read-Record "$root/Evidence/$($C.instance).pending").Trim().Split(',')
    if ($C.header.Count -ne 35 -or $C.header[-1] -cne 'Reader') { throw 'Pending header mismatch' }
    Write-Record "$($C.run)/host.json" (ConvertTo-Wire @{id=$C.hostId;started=$C.started;window=$C.window
        path=$exe;instance=$C.instance;logStart=$C.logStart;candidate=(Get-FileHash $dll).Hash})
}

function Start-Workers($C) {
    & "$PSScriptRoot/../PairGuard.ps1" -Evidence "$($C.run)/guards" -HostId $C.hostId -ControllerProfile $C.plan.profile -Startup $C
}

function Set-Result($C,$Verdict) {
    $slot=$C.slot
    $hashes=Get-ChildItem "$slot/*" -Recurse -File | Sort-Object FullName | ForEach-Object {
        "$([IO.Path]::GetRelativePath($slot,$_.FullName)) $((Get-FileHash $_.FullName).Hash)"
    }
    $result=[ordered]@{campaignId=$C.plan.campaignId;requestId=$C.id;ordinal=$C.ordinal;verdict=$Verdict
        launcher=$C.launch;deliveryTick=$C.deliveryTick;family=$C.recording.digest;expected=$C.plan.recordings[$C.ordinal-1];observed=$C.progress.Count
        observedIdentity=$(if ($C.progress.Count) { $C.permission.expected })
        transition=$C.transition;first=$C.progress[0];last=$C.progress[-1];native=$C.native;dispatch=$C.dispatch
        invocations=@($C.events|Where-Object phase -eq Invoking).Count;phases=@($C.events|Select-Object phase,tick,utc,sequence)
        assertions=$C.assertions;fallback='UNKNOWN';failure=$C.failure;evidence=$hashes}
    Write-Record "$slot/result.json" (ConvertTo-Wire $result) -Limit 32768
    $C.sealed=$true
    $C.transport=$Verdict
}

function Open-SecondGate($C) {
    Assert-ReplayAllowed $C
    & "$PSScriptRoot/../PairGuard.ps1" -Evidence "$($C.run)/guards" -AllowSecond | Out-Null
}

function Assert-FirstResult($C) {
    if (!$C.first.sealed -or $C.first.transport -ne 'PASS' -or
        (Get-FileHash "$($C.first.slot)/result.json").Hash -cne $C.first.resultHash) { throw 'Lost first result' }
    Assert-Seal $C.first.slot
}

function Assert-Between($C) {
    if ((Get-Tick) -ge $C.betweenDeadline -or [IO.File]::Exists("$($C.run)/abort") -or
        [IO.File]::Exists("$($C.home)/$($C.offer.offer).rejected.json")) { throw 'Intermediate deadline or abort' }
    Update-Pulse $C
    Assert-Host $C
    Assert-Workers $C
    Read-Native $C
    Read-Exchange $C
    if (!(Test-Transport $C)) { throw 'Intermediate Live not confirmed' }
}

function Start-SecondSlot($C) {
    Assert-ReplayAllowed $C
    if ($C.plan.profile -cne 'pair' -or $C.first -or $C.ordinal -ne 1 -or !$C.sealed -or
        $C.transport -ne 'PASS' -or !(Test-Transport $C)) { throw 'First result required' }
    Assert-Seal $C.slot
    $C.resultHash=(Get-FileHash "$($C.slot)/result.json").Hash
    $live=[math]::Min([long]$C.native.primary[1].at,[long]$C.native.reserve[1].at)
    $C.betweenDeadline=$live+35*$frequency
    Assert-Between $C
    $advance=[ordered]@{binding=$C.permission;digest=$C.digest;tick=Get-Tick}
    if ($C.space) { $C.space.Begin($C.betweenDeadline) }
    try { Write-Record "$($C.slot)/advance.json" (ConvertTo-Wire $advance) }
    finally { if ($C.space) { $C.space.End() } }
    Add-Decision $C FirstSealed $C.resultHash
    $candidate=$C.Clone()
    $candidate.offer=$null
    # Retain pulse and host monitoring throughout the approved Live interval.
    # Require a distinct nonce and growing SDK sequence before opening gate B.
    $initial=$null
    while ($true) {
        Assert-Between $C
        $now=Get-Tick
        $until=$C.betweenDeadline-15*$frequency
        if (!$initial) {
            $until=[math]::Min($until,[long]$advance.tick+2*$frequency)
            if ($now -ge $until) { throw 'No fresh second offer' }
        }
        Assert-Idle $candidate $until $C.offer.offer
        if (!$candidate.offer) {
            Start-Sleep -Milliseconds 75
            continue
        }
        $fresh=$candidate.offer
        if ($fresh.offer -cne $C.offer.offer) {
            if ($fresh.tick -le $advance.tick -or $fresh.sequence -le $C.events[8].sequence) { throw 'Stale second offer' }
            if (!$initial) { $initial=$fresh.sequence }
            if ($fresh.sequence -gt $initial -and $now-$live -ge 15*$frequency) { break }
        }
        Start-Sleep -Milliseconds 100
    }
    $C.category='HostSafety'
    if ((Get-Tick)+15*$frequency -ge $C.betweenDeadline) { throw 'Insufficient gate B margin' }
    Open-SecondGate $C
    $folder="$($C.run)/guards"
    $gate=[long](Read-Record "$folder/second.tick")
    $now=Get-Tick
    if ($gate -le $advance.tick -or $gate -gt $now -or $now+4*$frequency -ge $C.betweenDeadline) { throw 'Unsafe second gate' }
    foreach ($role in 'primary','reserve') {
        $due=[double](Read-Record "$folder/$role.second")
        $remaining=$due-($now-[long]$C.guard.Origin)/$frequency
        $expectedDue=($gate-[long]$C.guard.Origin)/$frequency+15
        if (![double]::IsFinite($due) -or $remaining -le 4 -or $remaining -gt 15 -or
            [math]::Abs($due-$expectedDue) -gt 0.001) { throw 'Invalid second acknowledgement' }
    }
    Assert-Between $C
    Assert-Idle $candidate ($gate+11*$frequency)
    $C.first=$C.Clone()
    $C.ordinal=2
    $C.secondGate=$gate
    $C.id=[guid]::NewGuid().ToString()
    $C.slot="$($C.run)/02-$($C.id)"
    $C.recording=$C.secondRecording
    $C.offer=$candidate.offer
    $C.native=@{primary=@();reserve=@()}
    $C.events=@(); $C.samples=@(); $C.progress=@(); $C.cleared=0
    foreach ($key in 'dispatch','launcher','launch','launchExited','permission','wire','digest','deliveryTick','replay','resultHash','transition','statusSeen','lastPosition') {
        $C.Remove($key)
    }
    $C.sealed=$false; $C.transport='SKIPPED'; $C.assertions='UNKNOWN'
    foreach ($dir in 'observations','acknowledgements') { [void][IO.Directory]::CreateDirectory("$($C.slot)/$dir") }
    Assert-FirstResult $C
    $C.pulse=0
    Update-Pulse $C
    Assert-Workers $C
    Assert-Host $C
    Assert-Idle $C
    Read-Native $C
    Add-Decision $C SecondGate @{tick=$gate;offer=$C.offer}
}

function Send-Permission($C) {
    Assert-ReplayAllowed $C
    if ($C.permission -or $C.dispatch -or $C.sealed -or ($C.ordinal -eq 2 -and !$C.first)) { throw 'Permission already issued or out of order' }
    $C.category='CommandDispatch'
    $C.permission=New-Permission $C
    $C.wire=ConvertTo-Wire $C.permission
    $C.digest=Get-Digest $C.wire
    Write-Record "$($C.slot)/request.json" $C.wire
    if ($C.space) { $C.space.Begin($C.permission.entryUntil-4*$frequency) }
    try {
        if ($C.space -and $C.space.Stopped) { throw 'Permission withdrawn' }
        Write-Record "$($C.home)/inbox/$($C.offer.offer).request.json" $C.wire
    } finally { if ($C.space) { $C.space.End() } }
    Add-Decision $C Permission $C.digest
}

function Invoke-Sequence($C) {
    if ($C.plan.profile -ceq 'idle') {
        if (!$C.space.IdleOnly -or $C.plan.recordings.Count) { throw 'Idle profile not locked' }
    } elseif ($C.plan.profile -ceq 'pair') {
        if ($C.plan.recordings.Count -ne 2 -or !$C.secondRecording -or
            $C.secondRecording.digest -ceq $C.recording.digest) { throw 'Missing pair inventory' }
    } elseif ($C.plan.profile -cne 'single' -or $C.plan.recordings.Count -ne 1) { throw 'Unknown sequence' }
    Assert-Idle $C
    $initial=$C.offer.sequence
    Start-Sleep -Milliseconds 650
    Assert-Idle $C
    if ($C.offer.sequence -le $initial) { throw 'No fresh idle sample' }
    Add-Decision $C Idle $C.offer
    $C.category='HostSafety'
    Assert-Witness $C
    # Arm stores every process in C as it is created, including on throw.
    $startedWorkers=@(Start-Workers $C)
    $C.children=$startedWorkers
    $C.planText=Read-Record "$($C.run)/guards/plan.json"
    $C.guard=$C.planText|ConvertFrom-Json
    if ($C.guard.Seconds -ne $C.plan.limitsSeconds.campaign -or $C.guard.Profile -cne $C.plan.profile -or $C.guard.HostId -ne $C.hostId -or
        $C.guard.Started -ne "$($C.started)" -or $C.guard.Controller -ne $PID -or $C.guard.LogStart -ne $C.logStart) { throw 'Plan binding' }
    Update-Pulse $C
    Assert-Workers $C
    Assert-Host $C
    Assert-Idle $C
    Read-Native $C
    Add-Decision $C GuardsReady $C.guard
    if ($C.plan.profile -ceq 'idle') { Invoke-IdleAssessment $C; return }
    Send-Permission $C
    while ($true) {
        Update-Pulse $C
        $C.category='HostSafety'
        if ((Get-Tick)-[long]$C.guard.Origin -ge $C.guard.Seconds*$frequency) { throw 'Absolute budget' }
        if ($C.sealed -and ($C.children[0].HasExited -or $C.children[1].HasExited -or
            (Get-Tick)-$C.native.primary[1].received -ge 4*$frequency)) { break }
        Assert-Workers $C
        Assert-Host $C
        $C.category='CommandDispatch'
        Update-Launcher $C
        $C.category='TransportUncertainty'
        Read-Native $C
        Read-Exchange $C
        Assert-Timing $C
        if (!$C.dispatch -and $C.events.Count -eq 2) {
            $C.category='CommandDispatch'
            Invoke-StartOnce $C
        }
        if (!$C.sealed -and (Test-Transport $C)) {
            $C.category='TestAssertion'
            if ($C.progress[0].tick -ge $C.permission.entryUntil -or $C.progress[-1].position -le $C.progress[0].position) { throw 'Playback assertion' }
            $C.assertions='PASS'
            $C.category='IncompleteEvidence'
            Add-Decision $C TransportConfirmed $C.native
            Set-Result $C PASS
            if ($C.plan.profile -ceq 'pair' -and !$C.first) {
                Start-SecondSlot $C
                Send-Permission $C
            }
        }
        Start-Sleep -Milliseconds 75
    }
}

function Read-GuardOutcomes($C) {
    $C.workers=@{}
    $index=0
    foreach ($role in 'primary','reserve') {
        $path="$($C.run)/guards/$role"
        $status=@{exited=$null;exitCode=$null;outcome='UNKNOWN';stderrBytes=$null;complete=$false}
        $C.workers[$role]=$status
        $child=if ($index -lt $C.children.Count) { $C.children[$index] }
        $index++
        try {
            if ($child) {
                $status.pid=$child.Id
                if ($C.guardStart) {
                    $pin=$C.guardPins[$role]
                    $created=$C.guardStart.workers[$role]
                    $status.born=$child.StartTime.ToUniversalTime().Ticks
                    if (!$pin -or $pin.IsClosed -or $pin.IsInvalid -or
                        ![object]::ReferenceEquals($pin,$child.SafeHandle) -or
                        $status.pid -ne $created.id -or $status.born -ne $created.born) {
                        throw 'Guard process pin changed'
                    }
                    $status.signalled=$child.WaitForExit(0)
                    $status.observed=Get-Tick
                    if ($status.signalled) {
                        $status.exitUtc=Get-ForwardExit $child $status.born
                        if (!$status.exitUtc) { throw 'Worker exit time missing' }
                        $status.exitCode=$child.ExitCode
                        $status.exited=$true
                    }
                } else {
                    # Process-free assertion doubles have no startup record.
                    if ($child -is [Diagnostics.Process]) { throw 'Guard pin missing' }
                    $status.exited=$child.HasExited
                    if ($status.exited) { $status.exitCode=$child.ExitCode }
                }
            }
        } catch { $status.processError=Get-ForwardFault $_ }
        if ($C.guardStart -and $child) {
            try {
                $boot=Read-Record "$path.startup.json" 16384|ConvertFrom-Json
                if ($boot.pid -ne $status.pid -or $boot.born -ne $status.born -or $boot.role -ne $role -or
                    $boot.origin -ne $C.guardStart.origin) { throw 'Guard startup trace mismatch' }
                $status.startup=$boot.fault
                if (!$status.startup) { $status.startup=$boot.error }
                $status.ready=$boot.ready
                $status.provider=$boot.signalled
            } catch { $status.startupRecordError=Get-ForwardFault $_ }
        }
        try {
            $status.outcome=(Read-Record "$path.result").Trim()
            $status.stderrBytes=(Get-Item -LiteralPath "$path.err").Length
            $status.complete=$status.exited -and $status.exitCode -eq 0 -and $status.stderrBytes -eq 0 -and
                (!$C.guardStart -or ($status.provider -and $status.ready -and !$status.startupRecordError)) -and
                $status.outcome -cmatch ' campaign complete exit=True$'
        } catch { $status.resultError=$_.Exception.GetType().Name }
        $C.verdicts[$role]=$status.outcome
    }
}

function Confirm-Shutdown($C) {
    $pulseFailed=$false
    if (!$C.closeDeadline) { $C.closeDeadline=(Get-Tick)+36*$frequency }
    try {
        while ($C.children -and @($C.children|Where-Object {
            if ($_ -is [Diagnostics.Process]) { !$_.WaitForExit(0) } else { !$_.HasExited }
        }).Count) {
            if ((Get-Tick) -ge $C.closeDeadline) { throw 'Blocked guard or host shutdown' }
            if (!$pulseFailed) {
                try { Update-Pulse $C }
                catch {
                    if (!$C.failure) { throw }
                    $pulseFailed=$true
                    Add-CollectionError $C 'shutdown pulse' $_
                }
            }
            Start-Sleep -Milliseconds 100
        }
    } finally {
        Read-GuardOutcomes $C
        if ($C.target) {
            $C.hostExited=$C.target.HasExited
            $C.exit=if ($C.hostExited -and !(Get-Process SimHubWPF -ErrorAction SilentlyContinue)) { 'PASS' } else { 'FAIL' }
        }
    }
    if ($C.space) {
        $C.protection='E'
        try {
            if (!$C.space.Drained()) { throw 'Outstanding dispatch' }
            foreach ($branch in 0,1,2) {
                if ($C.space.Counts($branch)[1]) { throw 'Outstanding process' }
            }
            foreach ($role in 'primary','reserve') {
                $verdict=Read-Record "$($C.run)/guards/$role.lifecycle"|ConvertFrom-Json
                if (!$C.workers[$role].exited -or $C.workers[$role].exitCode -ne 0 -or !$verdict.confirmed -or
                    $verdict.campaign -cne $C.plan.campaignId -or $verdict.worker -cne $role -or !$verdict.drained -or
                    !(Test-WorkerRetirement $verdict $C.space $role) -or
                    $verdict.stop -ne $C.space.StopTick -or $verdict.checked -ge $verdict.deadline) { throw 'Independent exit proof missing' }
            }
            $C.protection=if ($C.space.Forced) { 'C' } elseif ($C.failure -or $C.space.Failed) { 'B' } else { 'A' }
        } catch { $C.exit='FAIL'; throw }
        if (!$C.failure -and $C.protection -ne 'A') { throw 'Protective shutdown' }
    }
    if ($C.exit -ne 'PASS') { throw 'Host still open. Intervene immediately.' }
    if (!$C.workers.primary.exited -or !$C.workers.reserve.exited) { throw 'Worker exit unverified' }
    if ($C.failure) { return } # Abort is a protection outcome, independent of process exit.
    if (!$C.workers.primary.complete -or !$C.workers.reserve.complete) { throw 'Guard did not complete successfully' }
    if ($C.plan.profile -ceq 'idle') { Confirm-IdleClosure $C; return }
    if ($C.first) {
        $a=@(Get-Content "$($C.run)/guards/primary.events")
        $b=@(Get-Content "$($C.run)/guards/reserve.events")
        if ($a.Count -ne 4 -or $b.Count -ne 4) { throw 'Need two complete guard cycles' }
        Test-PairJournals $a[0..1] $b[0..1]
        Test-PairJournals $a[2..3] $b[2..3]
        return
    }
    Test-PairJournals @(Get-Content "$($C.run)/guards/primary.events") @(Get-Content "$($C.run)/guards/reserve.events")
}

function Get-FaultDetail($Record) {
    $exception=$Record.Exception.GetBaseException()
    $native=if ($exception -is [ComponentModel.Win32Exception]) { $exception.NativeErrorCode }
    [ordered]@{type=$exception.GetType().FullName;hresult=$exception.HResult;native=$native
        message=$exception.Message;position=$Record.InvocationInfo.PositionMessage}
}

function Add-CollectionError($C,$Stage,$Record) {
    $C.collectionErrors+=$Stage
    # Keep summary.json bounded even when every sample is corrupt.
    if (!$C.collectionDetail) { $C.collectionDetail=@{stage=$Stage;error=Get-FaultDetail $Record} }
}

# Collect independently of live admission and immutable slot results. In
# particular, a rejected event must not prevent reading its matching sample.
function Save-RejectedExchange($C) {
    $dir="$($C.run)/failure-$($C.ordinal)"
    [void][IO.Directory]::CreateDirectory($dir)
    $samples=@{}
    $reason=$latest=$null
    foreach ($kind in 'event','sample') {
        $limit=if ($kind -eq 'event') { 12 } else { 96 }
        for ($i=1;$i -le $limit;$i++) {
            $name='{0}-{1:D3}.json' -f $kind,$i
            $path="$($C.home)/out/$($C.id)/$name"
            if (![IO.File]::Exists($path)) { continue }
            try {
                $raw=Read-Record $path
                $v=$raw|ConvertFrom-Json
                if ($v.number -ne $i -or $v.digest -cne $C.digest -or
                    (ConvertTo-Wire $v.binding) -cne $C.wire -or
                    $v.tick -lt $C.permission.issued -or $v.tick -gt (Get-Tick) -or
                    [math]::Abs(($v.utc-$C.permission.utc)/1e7-($v.tick-$C.permission.issued)/$frequency) -gt 1) {
                    throw 'Unbound failure record'
                }
                Write-Record "$dir/$name" $raw
                if ($kind -eq 'event') {
                    if (!$reason -and $v.outcome -cin 'Rejected','Faulted') { $reason=$v }
                } else {
                    $row=$v.csv|ConvertFrom-Csv -Header $C.header
                    if ($v.phase -cne 'Observation' -or $row.Instance -cne $C.instance -or
                        $row.Sequence -ne $v.sequence -or $samples.ContainsKey([string]$v.sequence)) {
                        throw 'Unbound observation'
                    }
                    $samples[[string]$v.sequence]=$v
                    $latest=$v
                }
            } catch { Add-CollectionError $C "failure $name" $_ }
        }
    }
    $match=if ($reason) { $samples[[string]$reason.sequence] } else { $latest }
    if ($reason -and !$match) { $C.collectionErrors+='missing rejection sample' }
    $report=[ordered]@{failure=$C.failure;ordinal=$C.ordinal;requestId=$C.id;digest=$C.digest
        event=$reason;observation=$match;native=$C.native}
    Write-Record "$dir/admission.json" (ConvertTo-Wire $report) -Limit 32768
    $C.failureEvidence="failure-$($C.ordinal)/admission.json"
}

# Retrospective observations never advance delivery, authorise another command,
# or replace the first failure and the immutable per-recording result.
function Save-FailureEvidence($C) {
    $C.evidence='FAIL'
    try { Update-Launcher $C -CollectOnly } catch { Add-CollectionError $C 'launcher' $_ }
    if ($C.exit -ne 'PASS') { $C.collectionErrors+='host exit unverified'; return }
    try {
        $copy="$($C.run)/native/failure.txt"
        [IO.File]::Copy($log,$copy)
        $C.nativeLog='native/failure.txt'
        if ($C.guard) {
            $raw=[IO.File]::ReadAllBytes($copy)
            $offset=[int]$C.guard.Offset
            $tail=$utf8.GetString($raw,$offset,$raw.Length-$offset)
            $C.nativeTail=@([regex]::Matches($tail,'(?m)^\[([\d :,.-]+)\] INFO - Replay mode : (\w+)\r?$') |
                Select-Object -First 5 | ForEach-Object { @{stamp=$_.Groups[1].Value;mode=$_.Groups[2].Value} })
            $C.finalExit=$tail -match '\] INFO - Final Exit'
            $C.retirement=@([regex]::Matches($tail,'\[LalaDevTools\] (\w+) ')|ForEach-Object { $_.Groups[1].Value })
        }
    } catch { Add-CollectionError $C 'native log' $_ }
    if (!$C.instance) { return }
    foreach ($suffix in '.csv','.events.csv','.pending','.exchange.json','.rejection.json') {
        $name="$($C.instance)$suffix"
        try {
            $from="$root/Evidence/$name"
            if ([IO.File]::Exists($from)) {
                $to="$($C.run)/observer/$name"
                if (![IO.File]::Exists($to)) { [IO.File]::Copy($from,$to) }
                $C.exports+=$suffix
            }
        } catch { Add-CollectionError $C "observer $suffix" $_ }
    }
    if (!$C.permission) { return }
    $C.rejected=[IO.File]::Exists("$($C.home)/$($C.offer.offer).rejected.json")
    try { Read-Native $C } catch { Add-CollectionError $C 'native receipts' $_ }
    try { Save-RejectedExchange $C } catch { Add-CollectionError $C 'exchange' $_ }
}

function Complete-Failure($C,$Message,$Record=$null) {
    try { Stop-FailedRun $C $Message $Record }
    catch { Add-CollectionError $C 'abort or result publication' $_ }
    try { Confirm-Shutdown $C }
    catch { $C.shutdownFailure=$_.Exception.Message; Write-Warning $C.shutdownFailure }
    try { Save-FailureEvidence $C } catch { Add-CollectionError $C 'failure evidence' $_ }
}

function Confirm-Export($C) {
    $C.category='IncompleteEvidence'
    Read-Native $C
    if ($C.plan.profile -cne 'idle') { Read-Exchange $C }
    $session="$($C.run)/native/SimHub.txt"
    [IO.File]::Copy($log,$session)
    $raw=[IO.File]::ReadAllBytes($session)
    $tail=$utf8.GetString($raw,[int]$C.guard.Offset,$raw.Length-[int]$C.guard.Offset)
    $instance=$C.instance
    if ($tail -match '\[LalaDevTools\] (?!Ended)|\] ERROR -|Replay restarted|Property snapshot\b|Starting SimHub v' -or
        $tail -notmatch "(?s)\[LalaDevTools\] Ended v=0\.7\.0\.0 id=$instance samples=(\d+).*Final Exit") { throw 'Missing or conflicting lifecycle' }
    $total=[int]$Matches[1]
    if ($C.plan.profile -ceq 'idle') { Confirm-IdleExport $C $total ($utf8.GetString($raw)); return }
    $modes=[regex]::Matches($tail,'(?m)^\[([^\]]+)\] INFO - Replay mode : (Replay|Live)\r?$')
    $cycles=if ($C.first) { $C.first; $C } else { $C }
    if ($modes.Count -ne 2*$C.plan.recordings.Count) { throw 'Native transition count' }
    $receipts=@($cycles|ForEach-Object { $_.native.primary })
    for ($i=0;$i -lt $modes.Count;$i++) {
        $line=$modes[$i]
        $stamp=[datetime]::ParseExact($line.Groups[1].Value,'yyyy-MM-dd HH:mm:ss,fff',[cultureinfo]::InvariantCulture).ToUniversalTime()
        if ($stamp.Ticks -ne $receipts[$i].utc -or $line.Groups[2].Value -cne @('Replay','Live')[$i%2]) { throw 'Native receipt mismatch' }
        Add-Decision $C NativeOffset @{offset=$C.guard.Offset+$utf8.GetByteCount($tail.Substring(0,$line.Index));line=$line.Value}
    }
    if ([IO.File]::Exists("$root/Evidence/$instance.exchange.json") -or
        [IO.File]::Exists("$root/Evidence/$instance.rejection.json")) { throw 'Worker exception during exchange' }
    $base="$($C.run)/observer/$instance"
    foreach ($suffix in '.csv','.events.csv') { [IO.File]::Copy("$root/Evidence/$instance$suffix","$base$suffix") }
    $rows=@(Import-Csv "$base.csv")
    $history=@(Import-Csv "$base.events.csv")
    if ($rows.Count -ne $total -or $rows[-1].Sequence -ne "$total" -or
        ($history.Event -join ',') -cne (($phases * $C.plan.recordings.Count) -join ',') -or !(Test-Transport $C)) { throw 'Export mismatch' }
    $phaseIndex=0
    foreach ($cycle in @($cycles)) {
        foreach ($event in $cycle.events) {
            $saved=$history[$phaseIndex++]
            if ([long]$saved.Sequence -ne $event.sequence -or [long]$saved.Thread -ne $event.thread -or
                [datetime]::Parse($saved.Utc).ToUniversalTime().Ticks -ne $event.utc) { throw 'Event attribution mismatch' }
        }
    }
    if ($C.first) {
        Assert-FirstResult $C
        for ($seq=$C.first.events[8].sequence;$seq -lt $C.transition.sequence;$seq++) {
            $row=$rows[$seq-1]
            if ([long]$row.Sequence -ne $seq -or $row.ManagerIdentity -cne 'Same' -or $row.ManagerMode -cne 'Live' -or
                $row.ModeAfter -cne 'Live' -or $row.StatusState -cne 'Absent' -or $row.HasFrame -cne 'False' -or
                $row.Faults) { throw 'Intermediate history mismatch' }
        }
        if (!(Test-Transport $C.first)) { throw 'First transport incomplete' }
    }
    foreach ($sample in @($cycles|ForEach-Object { $_.samples })) {
        if ($rows[$sample.sequence-1].Utc -cne ($sample.csv|ConvertFrom-Csv -Header $C.header).Utc) { throw 'Observation mismatch' }
    }
    Add-Decision $C EndVerified $total
    Assert-Seal $C.slot
    $C.exports=@('.csv','.events.csv')
    $C.nativeLog='native/SimHub.txt'
    $C.finalExit=$true
    $C.retirement=@('Ended')
    $C.evidence='PASS'
}

function New-Run($Plan,$HostId,$Ownership=$null) {
    $run="$root/runs/$($Plan.campaignId)"
    Assert-Local $run
    if ([IO.Directory]::Exists($run)) { throw 'Existing campaign' }
    $id=$slot=$null
    $ordinal=0
    $folders=@("$run/native","$run/recovery","$run/observer")
    if ($Plan.profile -cne 'idle') {
        $ordinal=1
        $id=[guid]::NewGuid().ToString()
        $slot="$run/01-$id"
        $folders+="$slot/observations","$slot/acknowledgements"
    }
    [void][IO.Directory]::CreateDirectory($run)
    $claim=ConvertTo-Wire @{campaignId=$Plan.campaignId;requestId=$id;pid=$PID;hostId=$HostId;utc=[datetime]::UtcNow.Ticks}
    Write-Record "$run/claim.json" $claim
    if ($Ownership) {
        # A claim already exists from before original-host creation.
        if ((Read-Record "$root/outstanding.json") -cne $Ownership.claim) { throw 'Reservation changed' }
        Write-Record "$run/reservation.json" $Ownership.claim
        Write-Record "$run/ownership.json" (ConvertTo-Wire $Ownership)
    } else { Write-Record "$root/outstanding.json" $claim }
    foreach ($folder in $folders) {
        [void][IO.Directory]::CreateDirectory($folder)
    }
    @{plan=$Plan;ordinal=$ordinal;run=$run;slot=$slot;id=$id;hostId=$HostId;number=0;events=@();samples=@();progress=@();cleared=0
        prepareUntil=$Ownership.prepareUntil;idleReads=@{rereads=0};workers=@{};exports=@();collectionErrors=@();nativeTail=@();retirement=@()
        native=@{primary=@();reserve=@()};verdicts=@{};category='HostSafety';transport='SKIPPED';assertions='UNKNOWN'
        exit='UNKNOWN';evidence='UNKNOWN';pulse=0;sealed=$false}
}

function Stop-FailedRun($C,$Message,$Record=$null) {
    $stopError=$null
    if ($C.space) {
        try { [void]$C.space.Stop($true) }
        catch { $stopError=$_ }
    }
    $C.failure=@{category=$C.category;message=$Message;utc=[datetime]::UtcNow.Ticks;tick=Get-Tick}
    if ($stopError) { Add-CollectionError $C 'protective stop' $stopError }
    if ($Record) { $C.failure.detail=Get-FaultDetail $Record }
    if ($C.idleReads.last -and !$C.idleReads.last.accepted) { $C.failure.idleRead=$C.idleReads.last }
    Write-Warning "STOP. Check Live immediately and verify normal closure. $Message"
    try {
        if (![IO.File]::Exists("$($C.run)/abort")) { Write-Record "$($C.run)/abort" (ConvertTo-Wire $C.failure) }
    } catch {
        if (![IO.File]::Exists("$($C.run)/abort")) { Add-CollectionError $C 'abort' $_; Write-Warning 'Abort publication failed' }
    }
    if (!$C.space -and $C.target -and (!$C.children -or !@($C.children|Where-Object { !$_.HasExited }).Count) -and
        !$C.target.HasExited -and $C.target.Path -eq $exe -and
        $C.target.Id -eq $C.hostId -and $C.target.StartTime.ToUniversalTime().Ticks -eq $C.started) {
        [void]$C.target.CloseMainWindow()
        [void]$C.target.WaitForExit(10000)
    }
    if (!$C.sealed -and $C.plan.profile -cne 'idle') {
        $verdict=if (!$C.dispatch) { 'SKIPPED' } elseif ($C.category -eq 'TestAssertion') { 'FAIL' } else { 'UNKNOWN' }
        Set-Result $C $verdict
    }
    Add-Decision $C Failure $C.failure
}

function Save-Summary($C) {
    if (!$C.failure -and $C.collectionErrors.Count) { throw 'Unresolved evidence errors' }
    $summary=[ordered]@{campaignId=$C.plan.campaignId;requestId=$C.id;overall=$(if ($C.failure) {'FAIL'} else {'UNKNOWN'})
        idleReads=$C.idleReads;firstFailure=$C.failure;failureEvidence=$C.failureEvidence;shutdownFailure=$C.shutdownFailure;transport=$C.transport;assertions=$C.assertions
        dispatch=$C.dispatch;launcher=$C.launch;deliveryTick=$C.deliveryTick
        delivery=$(if ($C.deliveryTick) {'CONFIRMED'} elseif ($C.dispatch) {'UNKNOWN'} else {'SKIPPED'})
        native=@{receipts=$C.native;retrospective=$C.nativeTail;log=$C.nativeLog;finalExit=$C.finalExit}
        plugin=@{phases=@($C.events|ForEach-Object phase);samples=$C.samples.Count;advancingSamples=$C.progress.Count
            rejected=$C.rejected;retirement=$C.retirement;exports=$C.exports}
        guardStart=$C.guardStart;outstanding=[IO.File]::Exists("$root/outstanding.json")
        workers=$C.workers;collectionErrors=$C.collectionErrors;firstCollectionError=$C.collectionDetail
        guards=$C.verdicts;hostExited=$C.hostExited;exit=$C.exit;evidence=$C.evidence;protection=$C.protection;hostSafety='UNKNOWN';recovery='UNKNOWN';release='UNKNOWN'
        intermediateSeconds=$C.intermediateSeconds;profile=$C.plan.profile;ordinal=$C.ordinal
        firstResultHash=$(if ($C.first) { $C.first.resultHash } else { $C.resultHash })
        campaignSeconds=$(if ($C.guard) { ((Get-Tick)-[long]$C.guard.Origin)/$frequency })
        orderedResults=@(if ($C.first) { "01-$($C.first.id)/result.json" }; "0$($C.ordinal)-$($C.id)/result.json");manualIntervention='UNKNOWN';replayControls='UNKNOWN'}
    if ($C.plan.profile -ceq 'idle') {
        $summary.orderedResults=@()
        $summary.idle=$C.idleProofs
    }
    if ($C.replay) {
        $summary.entryMargin=($C.permission.entryUntil-$C.replay)/$frequency
        if ($C.native.primary.Count -eq 2) { $summary.liveMargin=25-($C.native.primary[1].received-$C.replay)/$frequency }
    }
    Write-Record "$($C.run)/summary.json" (ConvertTo-Wire $summary) -Limit 32768
    if (!$C.failure -and $C.evidence -eq 'PASS') {
        Write-Record "$($C.run)/timed.sha256" (Get-EvidenceDigest $C.run)
    }
    $summary
}

function Assert-SnapshotBaseline($Folder) {
    $paths="$install\Logs\LalaPluginData","$([Environment]::GetFolderPath('MyDocuments'))\SimHub\Logs\LalaPluginData"
    $manifest=Import-Csv -LiteralPath "$Folder/Snapshot/manifest.csv"
    $index=0
    foreach ($path in $paths) {
        $entries=@($manifest|Where-Object Path -eq $path)
        $rolling="$path/PropertySnapshot_Rolling.csv"
        $shots="$path/PropertySnapshots"
        if (!$entries.Count -or $entries[0].Relative -ne '.' -or
            [bool]::Parse($entries[0].Rolling) -ne [IO.File]::Exists($rolling) -or
            [bool]::Parse($entries[0].Shots) -ne [IO.Directory]::Exists($shots)) { throw 'Snapshot roots differ' }
        $files=@(
            if (Test-Path -LiteralPath $rolling) { Get-Item -LiteralPath $rolling }
            if (Test-Path -LiteralPath $shots) { Get-ChildItem -LiteralPath $shots -File -Force -Filter 'PropertySnapshot_*.csv' }
            if (Test-Path -LiteralPath $path) {
                Get-ChildItem -LiteralPath $path -File -Force -Filter 'PropertySnapshot_Rolling_*.csv'
                Get-ChildItem -LiteralPath $path -File -Force -Filter 'Snapshot-*.tmp'
            }
        )
        if ($entries.Count -ne 1+$files.Count) { throw 'Snapshot count' }
        foreach ($file in $files) {
            $relative=[IO.Path]::GetRelativePath($path,$file.FullName)
            $pin=@($entries|Where-Object Relative -eq $relative)
            if ($pin.Count -ne 1 -or (Get-FileHash -LiteralPath $file.FullName).Hash -ne $pin[0].Hash -or
                (Get-FileHash -LiteralPath "$Folder/Snapshot/root$index/$relative").Hash -ne $pin[0].Hash) { throw 'Snapshot change' }
        }
        $index++
    }
}

function Assert-PrivateRoot {
    Assert-Local $root
    $allowed='S-1-5-18','S-1-5-32-544',[Security.Principal.WindowsIdentity]::GetCurrent().User.Value
    $acl=Get-Acl -LiteralPath $root
    foreach ($rule in $acl.GetAccessRules($true,$true,[Security.Principal.SecurityIdentifier])) {
        if ($rule.AccessControlType -eq 'Allow' -and $rule.IdentityReference.Value -notin $allowed) { throw 'Nonprivate root' }
    }
}

function Assert-Seal($Slot) {
    $result=Read-Record "$Slot/result.json" 32768|ConvertFrom-Json
    if ($result.verdict -ne 'PASS' -or $result.invocations -ne 1 -or $result.evidence.Count -lt 14) { throw 'Incomplete result' }
    foreach ($record in $result.evidence) {
        if ($record -cnotmatch '^((?:observations\\sample-\d{3}|acknowledgements\\event-\d{3}|request|start-intent|launcher)\.json) ([A-F0-9]{64})$') { throw 'Unexpected reference' }
        if ((Get-FileHash -LiteralPath "$Slot/$($Matches[1])").Hash -cne $Matches[2]) { throw 'Evidence changed' }
    }
}

# Seal the completed timed phase separately. Recovery appends its own evidence.
function Get-EvidenceDigest($Run) {
    $files=foreach ($dir in (Get-ChildItem -LiteralPath $Run -Directory | Where-Object Name -Match '^(guards|native|observer|0[12]-.+)$')) {
        Get-ChildItem -LiteralPath $dir.FullName -Recurse -File
    }
    $files+=foreach ($item in 'config.original.json','claim.json','validated.json','host.json','recordings.json',
        'controller.jsonl','summary.json','recovery/baseline.json') { Get-Item -LiteralPath "$Run/$item" }
    foreach ($item in 'reservation.json','ownership.json') {
        if ([IO.File]::Exists("$Run/$item")) { $files+=Get-Item -LiteralPath "$Run/$item" }
    }
    $lines=foreach ($file in $files|Sort-Object FullName) {
        $key=[IO.Path]::GetRelativePath($Run,$file.FullName)
        "$key|$((Get-FileHash -LiteralPath $file.FullName).Hash)"
    }
    Get-Digest ($lines -join '|')
}
