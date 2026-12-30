# Independent per-worker process protection. No SDK writes, dispatch or UI automation.
if (!('CampaignSpace' -as [type])) {
    Add-Type -Language CSharp -CompilerOptions '/langversion:7.3' -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot/CampaignSpace.cs.txt"))
}

function New-ProtectionState($Space,$Plan,$Target,$Evidence,$Role) {
    if (!$Space.Bound($Target,0,[long]$Plan.Started,$Plan.Path) -or $Target.Id -ne $Plan.HostId -or
        (Get-FileHash -LiteralPath $Plan.Path).Hash -cne $forwardImage) { throw 'Unowned original' }
    $pins=@{0=$Target}
    @{space=$Space;plan=$Plan;role=$Role;run=Split-Path $Evidence;folder=$Evidence;pins=$pins;proof=@{};actions=@{}
      fault=$null;events=[Collections.Generic.List[object]]::new();seen=@{};totals=@{};released=@{}}
}

function Add-ProtectionEvent($Life,$Branch,$Event) {
    $item=[ordered]@{tick=[Diagnostics.Stopwatch]::GetTimestamp();utc=[datetime]::UtcNow.Ticks;branch=$Branch;event=$Event}
    if ($Life.events.Count -ge 128) { $Life.fault='event overflow'; return }
    $Life.events.Add($item)
    try { [IO.File]::AppendAllText("$($Life.folder)/$($Life.role).recovery.jsonl",($item|ConvertTo-Json -Compress)+[Environment]::NewLine) }
    catch { $Life.fault='lost recovery journal' }
}

function Update-ProtectionCensus($Life) {
    $s=$Life.space
    foreach ($branch in 0,1,2) {
        $counts=$s.Counts($branch)
        $Life.totals[$branch]=$counts
        if (($branch -gt 0 -and $Life.plan.Profile -eq 'idle') -or $counts[0] -gt 1 -or ($branch -eq 2 -and $Life.plan.Profile -ne 'pair')) {
            if ($counts[0] -gt 0) { $Life.fault="unexpected descendant or slot $branch" }
        }
        if (!$counts[1]) { continue }
        foreach ($number in $s.Members($branch)) {
            $published=$s.Id($branch)
            if ($number -ne $published) {
                # The creator stores PID then birth after atomic job admission.
                # Only a zero read can straddle that publication. Reconcile it
                # once against the now-published ID, then require Bound as usual.
                if (!$s.Birth($branch)) { continue }
                if ($published -or $number -ne $s.Id($branch)) {
                    $Life.fault="additional member $branch"
                    continue
                }
            }
            if (!$Life.pins.ContainsKey($branch)) {
                try {
                    $process=[Diagnostics.Process]::GetProcessById($number)
                    [void]$process.Handle
                    if (!$s.Bound($process,$branch,$s.Birth($branch),$Life.plan.Path)) {
                        if (!$process.HasExited) { $Life.fault="invalid member $branch" }
                        continue
                    }
                    $Life.pins[$branch]=$process
                } catch {
                    if ($s.Counts($branch)[1]) { $Life.fault="inaccessible member $branch" }
                }
            }
        }
    }
}

function Test-ProtectionIdentity($Life,$Branch) {
    $s=$Life.space
    $plan=$Life.plan
    $p=$Life.pins[$Branch]
    if ($s.Refused($Branch)) { return $false }
    $born=$s.Birth($Branch)
    if (!$s.Bound($p,$Branch,$born,$plan.Path) -or (Get-FileHash -LiteralPath $plan.Path).Hash -cne $forwardImage) { return $false }
    if (!$Branch) { return ($p.Id -eq $plan.HostId -and $born -eq [long]$plan.Started) }
    $gate=if ($Branch -eq 1) { [long]$plan.Origin } else { [long](Read-ForwardFile "$($Life.folder)/second.tick") }
    $context=Get-ForwardIntent $Life.run $plan $Branch $gate ([Diagnostics.Stopwatch]::Frequency)
    $claim=Read-ForwardFile "$($Life.run)/claim.json"|ConvertFrom-Json
    if ($claim.campaignId -cne $context.permission.campaignId -or $claim.hostId -ne $plan.HostId -or
        $claim.pid -ne $plan.Controller -or (($Branch -eq 1) -ne ($claim.requestId -ceq $context.permission.requestId)) -or
        $born -lt $context.permission.utc) { return $false }
    $wire="$($Life.folder)/launch-$Branch.json"
    $receipt=''
    if ([IO.File]::Exists($wire)) {
        $receipt=Read-ForwardFile $wire
        $record=$receipt|ConvertFrom-Json
        $dispatch=@{tick=[long]$record.dispatch;utc=[long]$record.utc}
        if ($receipt -cne (New-ForwardReceipt $plan $context.permission $context.hash $dispatch $p.Id $born $p.SessionId) -or
            $dispatch.tick -lt $context.tick -or $dispatch.utc -gt $born -or $dispatch.utc -lt $context.permission.utc) { return $false }
    }
    # A death before receipt cannot grant admission. For recovery the
    # per-dispatch creation job plus OS parent, birth and exact command are
    # independent of the dead controller and the witness.
    if (!$Life.proof.ContainsKey($Branch)) {
        $row=Get-CimInstance Win32_Process -Filter "ProcessId=$($p.Id)" -OperationTimeoutSec 1 -ErrorAction Stop
        if (!$row -or $row.ParentProcessId -ne $plan.Controller -or $born -le $plan.Created -or
            [math]::Abs($row.CreationDate.ToUniversalTime().Ticks-$born) -ge 10 -or $row.SessionId -ne $p.SessionId -or
            $row.ExecutablePath -ne $plan.Path -or $row.CommandLine -cne ('"'+$plan.Path+'" '+(Get-ForwardArguments $Branch))) { return $false }
        $Life.proof[$Branch]=@{hash=$context.hash;receipt=$receipt}
    }
    $proof=$Life.proof[$Branch]
    if (!$proof.receipt -and $receipt) { $proof.receipt=$receipt }
    $proof.hash -ceq $context.hash -and $proof.receipt -ceq $receipt
}

# The root also contains both workers and their console infrastructure.
# Exclude only exact infrastructure. Never give a root-only member close rights.
function Test-ProtectionRoster($Life) {
    $roster=@{}
    $plan=$Life.plan
    $roster[[int]$plan.Controller]=[long]$plan.Created
    foreach ($role in 'primary','reserve') {
        $file="$($Life.folder)/$role.ready"
        if ([IO.File]::Exists($file)) {
            $fields=(Read-ForwardFile $file).Split(' ')
            if ($fields.Length -ne 7 -or $fields[1] -ne "$($plan.HostId)" -or $fields[5] -ne "$($plan.Origin)") { return $false }
            $roster[[int]$fields[0]]=[long]$fields[4]
        }
    }
    foreach ($number in $Life.space.Members(-1)) {
        try {
            $p=[Diagnostics.Process]::GetProcessById($number)
            if (!$Life.space.Contains(-1,$p)) { return $false }
            $born=$p.StartTime.ToUniversalTime().Ticks
            if ($roster.ContainsKey($number)) {
                if ($born -ne $roster[$number] -or $p.Path -ne [Diagnostics.Process]::GetCurrentProcess().MainModule.FileName) { return $false }
                continue
            }
            if ($p.Path -ne "$env:windir\System32\conhost.exe") { return $false }
            $row=Get-CimInstance Win32_Process -Filter "ProcessId=$number" -OperationTimeoutSec 1 -ErrorAction Stop
            if (!$row -or !$roster.ContainsKey([int]$row.ParentProcessId) -or
                $born -lt $roster[[int]$row.ParentProcessId] -or [math]::Abs($born-$row.CreationDate.ToUniversalTime().Ticks) -ge 10) { return $false }
        } catch {
            if ($Life.space.Members(-1) -contains $number) { return $false }
        }
    }
    $true
}

function Invoke-ProtectedClose($Life,$Reason) {
    $s=$Life.space
    $hz=[Diagnostics.Stopwatch]::Frequency
    $at=$s.Stop($Reason -ne 'campaign complete')
    $limit=$at+6*$hz
    $role=$Life.role
    if ($Life.slot -and $Life.slot.verified) {
        $slot=$Life.slot
        if ($s.Id($slot.ordinal) -ne $slot.id -or $s.Birth($slot.ordinal) -ne $slot.born) {
            $s.Refuse($slot.ordinal)
            $Life.fault='verified dispatch binding lost'
        } else {
            $Life.proof[$slot.ordinal]=@{hash=$slot.context.hash;receipt=$slot.wire}
            $Life.pins[$slot.ordinal]=$slot.process
        }
    }
    $confirmed=$false
    $name=[IO.Path]::GetFileNameWithoutExtension($Life.plan.Path)
    Add-ProtectionEvent $Life -1 "stop $Reason"
    if ($s.Failed) {
        try { [IO.File]::WriteAllText("$($Life.run)/abort-$role","$at")
            if (![IO.File]::Exists("$($Life.run)/abort")) {
                $f=[IO.File]::Open("$($Life.run)/abort",'CreateNew','Write','Read')
                $f.Dispose()
            }
        } catch { if (![IO.File]::Exists("$($Life.run)/abort")) { $Life.fault='abort publication' } }
    }
    while ([Diagnostics.Stopwatch]::GetTimestamp() -lt $limit) {
        try {
            Update-ProtectionCensus $Life
            $force=[Diagnostics.Stopwatch]::GetTimestamp()-$at -ge 3*$hz
            foreach ($branch in 1,2,0) {
                $p=$Life.pins[$branch]
                if (!$p -or $p.HasExited) { continue }
                $key="$branch/$force"
                if ($Life.actions[$key]) { continue }
                if (!$force -and $Life.seen[$key] -eq 'window unavailable') {
                    $p.Refresh()
                    if (!$p.MainWindowHandle.ToInt64()) { continue }
                }
                # Only the first close on successful settlement is coordinated.
                # A missing peer cannot inhibit independent emergency action.
                if (!$s.Failed -and $role -eq 'reserve' -and [Diagnostics.Stopwatch]::GetTimestamp()-$at -lt $hz) { continue }
                try {
                    if (!(Test-ProtectionIdentity $Life $branch)) { throw 'identity contradiction' }
                    $result=$s.Request($p,$branch,$s.Birth($branch),$Life.plan.Path,$force)
                    if ($s.LastWindow -and $Life.seen[$key] -ne $result) {
                        Add-ProtectionEvent $Life $branch "window $result $($s.LastWindow)"
                    }
                    if ($result -in 'identity lost','simulator','window changed') { throw $result }
                    if ($result -notin 'window unavailable','busy','inactive','grace') { $Life.actions[$key]=$result }
                    if ($Life.seen[$key] -ne $result) {
                        Add-ProtectionEvent $Life $branch "$($p.Id) $result"
                        $Life.seen[$key]=$result
                    }
                } catch {
                    if (!$p.HasExited) {
                        $s.Refuse($branch)
                        $Life.fault="refused $branch $($_.Exception.Message)"
                        $Life.actions["$branch/True"]=$Life.actions["$branch/False"]='refused'
                        Add-ProtectionEvent $Life $branch $Life.fault
                    }
                }
            }
            if ($s.Drained()) {
                $empty=$true
                foreach ($branch in 0,1,2) {
                    $p=$Life.pins[$branch]
                    $n=$s.Counts($branch)
                    if ($n[1] -or ($p -and !$p.HasExited)) { $empty=$false; continue }
                    if (($branch -eq 0 -or $n[0]) -and ($n[0] -ne 1 -or !$s.Birth($branch))) { $Life.fault="incomplete birth $branch" }
                    if ($n[0] -and !$Life.released["$branch"]) {
                        $signal=$p -and $p.Id -eq $s.Id($branch) -and
                            $p.StartTime.ToUniversalTime().Ticks -eq $s.Birth($branch) -and $p.WaitForExit(0)
                        if (!$signal) { $Life.fault="missing independent exit signal $branch" }
                        $stamp=if ($signal) { Get-ForwardExit $p $s.Birth($branch) }
                        $Life.released["$branch"]=@{id=$s.Id($branch);born=$s.Birth($branch);signal=$signal;osExit=$stamp;active=$n[1]}
                        Add-ProtectionEvent $Life $branch "exit $($s.Id($branch))"
                    }
                }
                if ($empty) {
                    if ($role -ne 'holder' -and !(Test-ProtectionRoster $Life)) { $Life.fault='unresolved root job member' }
                    if ([Diagnostics.Process]::GetProcessesByName($name).Length) {
                        $Life.fault='unaccounted process or replacement'
                    }
                    if ($s.Drained() -and !$s.Uncertain -and !$Life.fault -and [Diagnostics.Stopwatch]::GetTimestamp() -lt $limit) { $confirmed=$true }
                    break
                }
            }
        } catch { $Life.fault=$_.Exception.Message }
        Start-Sleep -Milliseconds 40
    }
    if (!$confirmed) {
        [void]$s.Stop($true)
        if (!$Life.fault) { $Life.fault='unresolved after bounded closure' }
    }
    $class=if (!$confirmed) { 'E' } elseif ($s.Forced) { 'C' } elseif ($s.Failed) { 'B' } else { 'A' }
    $outcome=[ordered]@{worker=$role;reason=$Reason;campaign=[IO.Path]::GetFileName($Life.run);stop=$at;deadline=$limit
        checked=[Diagnostics.Stopwatch]::GetTimestamp();class=$class;confirmed=$confirmed;failure=$Life.fault
        forced=$s.Forced;drained=$s.Drained();exits=$Life.released;actions=$Life.actions}
    $path="$($Life.folder)/$role.lifecycle"
    [IO.File]::WriteAllText("$path.tmp",($outcome|ConvertTo-Json -Depth 6 -Compress))
    [IO.File]::Move("$path.tmp",$path)
    $outcome
}
