#requires -Version 7.4
param([switch]$LossChild,[string]$Folder,[switch]$LossOnly,[switch]$SkipLoss,[switch]$KeepEvidence,[switch]$DelayedReplay,[switch]$Pair,[switch]$DelayedContext,
    [ValidateSet('Wrong','Missing','Setter','Consumed')][string]$Fault,
    [ValidateSet('NoStatus','NoFrame','NoMetadata')][string]$Absent,
    [ValidateSet('First','Between','Second','Transition')][string]$LossStage='First')
$ErrorActionPreference='Stop'
. "$PSScriptRoot/Campaign.ps1"
if ($SkipLoss) {
    if ($LossOnly -or $LossChild -or $Pair -or $DelayedReplay -or $Absent) { throw 'Use -SkipLoss only for the standard single fixture' }
    'Single fixture only. Run the separate -LossOnly suite for all six loss checks.'
}
if ($Fault -and !$Pair) { throw 'Pair fault requires -Pair' }
if ($LossChild -and $LossStage -ne 'Transition') {
    # An unexpected nonzero exit, with neither a stop flag nor a close request.
    $kind=if ($LossStage -eq 'First') { 'single' } else { 'pair' }
    $children=& "$Folder/PairGuard.ps1" -Evidence "$Folder/loss" -HostId $PID -ControllerProfile $kind
    if ($kind -eq 'pair') {
        function Write-Transport($mode,$count) {
            $stamp=[datetime]::Now.ToString('yyyy-MM-dd HH:mm:ss,fff')
            Add-Content "$Folder/SimHub.txt" "[$stamp] INFO - Replay mode : $mode"
            $limit=(Get-Tick)+2*$frequency
            foreach ($role in 'primary','reserve') {
                $path="$Folder/loss/$role.receipts"
                while (!(Test-Path $path) -or @(Get-Content $path).Count -lt $count) {
                    if ((Get-Tick) -ge $limit) { throw "Missing $mode" }
                    Start-Sleep -Milliseconds 30
                }
            }
        }
        Write-Transport Replay 1
        Write-Transport Live 2
        if ($LossStage -eq 'Second') {
            Start-Sleep -Milliseconds 1100
            Write-Record "$Folder/pulse" "$(Get-Tick)" -Replace
            & "$Folder/PairGuard.ps1" -Evidence "$Folder/loss" -AllowSecond | Out-Null
            Write-Transport Replay 3
        }
    }
    [IO.File]::WriteAllLines("$Folder/ids",[string[]]$children.Id)
    exit 37
}
. "$PSScriptRoot/../Test-Offline.ps1" -ControllerFixture
. "$PSScriptRoot/Campaign.ps1"
[Lala.Development.Fixture]::CheckTransitions()
'PASS SDK entry arrival orders, partial contradictions, replay clocks, status freshness and stale slot refusal'
function Expect-Refusal([scriptblock]$Case) {
    try { & $Case|Out-Null } catch { return }
    throw "Unexpected acceptance $Case"
}
function New-TestPlan {
    $profileName=if ($Pair) { 'pair' } else { 'single' }
    $value=Read-Campaign (Get-Content -Raw "$PSScriptRoot/$profileName.json")
    $value.campaignId=[guid]::NewGuid().ToString()
    $value
}

. "$PSScriptRoot/Test-Workers.ps1"
. "$PSScriptRoot/Test-Refusal.ps1"

function Start-Workers($C) {
    & "$root/PairGuard.ps1" -Evidence "$($C.run)/guards" -HostId $PID -ControllerProfile $C.plan.profile -Startup $C
}
function Open-SecondGate($C) {
    if ($Fault -eq 'Consumed') {
        Write-Record "$($C.home)/inbox/$($C.offer.offer).request.json" $C.wire
        Start-Sleep -Milliseconds 200
    }
    & "$root/PairGuard.ps1" -Evidence "$($C.run)/guards" -AllowSecond | Out-Null
}
function Assert-Witness($C) { } # Host doubles only. The OS witness has its own fixture.
function Assert-Host($C) {
    if ($C.hostId -ne $PID) { throw 'Wrong target' }
    if ($LossChild -and $C.transition -and $C.native.primary.Count -and $C.native.reserve.Count) {
        if ($C.progress.Count -or $fixture.Writes -or $C.events.Count -ne 2) { throw 'Unexpected admission' }
        [IO.File]::WriteAllLines("$Folder/ids",[string[]]$C.children.Id)
        [IO.File]::WriteAllText("$Folder/guardPath","$($C.run)/guards")
        exit 37
    }
}
function Start-ReplayLauncher($C) {
    if (++$C.starts -ne $C.ordinal) { throw 'Duplicate CLI dispatch' }
    $fake=[pscustomobject]@{Id=100;StartTime=[datetime]::Now;ExitCode=0;tick=$C.dispatch.tick}
    if ($C.ordinal -eq 2) {
        if (!$Pair -or !$C.first.sealed -or $C.first.offer.offer -eq $C.offer.offer -or
            $C.permission.expected.file -cne '20261005_104221.telemetry') { throw 'Second context' }
        $fake.ExitCode=-1
        $fake|Add-Member ScriptProperty HasExited { (Get-Tick)-$this.tick -ge 0.784*$frequency }
        if ($Fault -eq 'Wrong') { $fixture.StartAt($C.dispatch.tick) }
        elseif ($Fault -ne 'Missing') {
            if ($Fault -eq 'Setter') { $fixture.FailSetter() }
            $fixture.SecondAt([long]($C.dispatch.tick+1.022*$frequency))
        }
    } elseif ($DelayedReplay) {
        $fake.ExitCode=-1
        $fake|Add-Member ScriptProperty HasExited { (Get-Tick)-$this.tick -ge 0.784*$frequency }
        $fixture.StartAt([long]($C.dispatch.tick+1.022*$frequency))
    } else {
        $fake|Add-Member NoteProperty HasExited $true
        $fixture.StartAt($C.dispatch.tick)
    }
    $fake
}

function New-TestRun {
    $ctx=New-Run (New-TestPlan) $PID
    $ctx.started=(Get-Process -Id $PID).StartTime.ToUniversalTime().Ticks
    $ctx.instance=$fixture.Instance
    $ctx.home="$root/instances/$($ctx.instance)"
    $ctx.header=(Read-Record "$root/Evidence/$($ctx.instance).pending").Trim().Split(',')
    if ($Pair) { $ctx.secondRecording=@{digest=('B'*64);files=@()} }
    $ctx.starts=0
    $ctx.recording=@{digest=('A'*64);files=@()}
    $ctx.logStart=(Get-Item $log).CreationTimeUtc.Ticks
    $ctx
}

$root=Join-Path ([IO.Path]::GetTempPath()) ("Lala-IA-"+[guid]::NewGuid())
$log="$root/SimHub.txt"
if ($LossChild) { $Absent='NoStatus' }
if (!$LossOnly) {
    New-TestWorkers $root
    $fixture=[Lala.Development.Fixture]::new($root)
    if ($DelayedContext) { $fixture.InitialContext='Delayed' }
    if ($Absent) { $fixture.InitialContext=$Absent }
    $ctx=New-TestRun
    "Private synthetic run $($ctx.run)"
    try {
        Start-Sleep -Milliseconds 900
        Invoke-Sequence $ctx
        if ($Fault) { throw "Accepted fault $Fault" }
        $end=(Get-Tick)+8*$frequency
        while (![IO.File]::Exists("$($ctx.run)/guards/primary.close")) {
            if ((Get-Tick) -ge $end) { throw 'Missing close' }
            Update-Pulse $ctx
            Start-Sleep -Milliseconds 100
        }
    } catch {
        $reason=$_.Exception.Message
        if ($ctx.guardStart -and !$ctx.guardStart.acknowledged) {
            # Even a refusal fixture must fail if it never reached dispatch.
            # Retain both the real worker exit proof and the host double state.
            $ctx.target=[pscustomobject]@{}
            $ctx.target|Add-Member ScriptProperty HasExited {
                [IO.File]::Exists("$($ctx.run)/guards/primary.close") -or [IO.File]::Exists("$($ctx.run)/guards/reserve.close")
            } -Force
            Complete-Failure $ctx $reason $_ 3>$null
            [void](Save-Summary $ctx)
            throw
        }
        if (!$Fault -and !$Absent) { Stop-FailedRun $ctx $reason $_; throw }
        if ($reason -like 'Accepted fault*') { throw }
        Stop-FailedRun $ctx $reason $_ 3>$null
    } finally {
        # A lost controller cannot publish a simulated normal host exit. Let
        # the independent workers observe child exit and close the host double.
        if (!$LossChild) { $fixture.End() }
    }
    if ($Absent) {
        $ctx.target=[pscustomobject]@{HasExited=$true}
        Confirm-Shutdown $ctx
        Save-FailureEvidence $ctx
        $summary=Save-Summary $ctx
        $proof=Read-Record "$($ctx.run)/$($summary.failureEvidence)" 32768|ConvertFrom-Json
        Assert-RefusalEvidence $ctx $summary $proof $Absent
        if (!$reason -or !$ctx.transition -or $ctx.starts -ne 1 -or $fixture.Writes -or $ctx.progress.Count -or
            $ctx.events.Count -ne 2 -or $ctx.deliveryTick -or !$proof.observation -or $ctx.collectionErrors.Count -or
            $summary.overall -ne 'FAIL' -or $summary.exit -ne 'PASS' -or $summary.campaignSeconds -ge 15 -or
            !$proof.native.primary.Count -or !$proof.native.reserve.Count) { throw "Unsafe incomplete entry $Absent $reason" }
        "PASS $Absent stopped with no progress or setter, both receipts. $reason"
        return
    }
    if ($Fault) {
        $ctx.target=[pscustomobject]@{HasExited=$true}
        Confirm-Shutdown $ctx
        Save-FailureEvidence $ctx
        $summary=Save-Summary $ctx
        $first=if ($ctx.first) { $ctx.first } else { $ctx }
        # Before testing any B fault the original recording must already
        # have a successful seal. Keep the actual A failure visible.
        if (!$first.sealed -or !$first.resultHash) {
            throw "Failed before $Fault fixture reached handoff. First recording stopped with $reason"
        }
        $firstHash=(Get-FileHash "$($first.slot)/result.json").Hash
        Assert-Seal $first.slot
        $expectedStarts=if ($Fault -eq 'Consumed') { 1 } else { 2 }
        $expectedWrites=if ($Fault -eq 'Setter') { 2 } else { 1 }
        if ($summary.overall -ne 'FAIL' -or $firstHash -cne $first.resultHash -or $ctx.starts -ne $expectedStarts -or
            $fixture.Writes -ne $expectedWrites -or $summary.guards.primary -notmatch 'exit=True' -or
            $summary.guards.reserve -notmatch 'exit=True' -or !$summary.workers.primary.exited -or !$summary.workers.reserve.exited -or
            ($Fault -eq 'Setter' -and !(Select-String 'SetterFault' "$root/Evidence/$($ctx.instance).events.csv")) -or
            ($Fault -eq 'Missing' -and $ctx.progress.Count) -or ($Fault -eq 'Consumed' -and $ctx.first)) { throw "Failure check $Fault $reason" }
        $proof=Read-Record "$($ctx.run)/$($summary.failureEvidence)" 32768|ConvertFrom-Json
        Assert-RefusalEvidence $ctx $summary $proof $Fault
        if ($Fault -eq 'Missing') {
            # Replay the false-positive shape with otherwise sufficient counters.
            $bad=$ctx.Clone()
            $bad.failure=$ctx.failure.Clone()
            $bad.failure.message='Exception calling Move: Access to the path is denied.'
            $bad.failure.detail=@{type='System.UnauthorizedAccessException'}
            $altered=$proof.PSObject.Copy()
            $altered.failure=$bad.failure
            Expect-Refusal { Assert-RefusalEvidence $bad $summary $altered Missing }
            $bad=@{}+$summary
            $bad.collectionErrors=@('exchange')
            Expect-Refusal { Assert-RefusalEvidence $ctx $bad $proof Missing }
            'PASS no missing-playback credit for access denial or unresolved evidence'
        }
        "PASS $Fault stopped, first seal preserved, both exits, $($ctx.starts) starts, $($fixture.Writes) setters. $reason"
        return
    }
    $ctx.target=[pscustomobject]@{HasExited=$true}
    Confirm-Shutdown $ctx
    Confirm-Export $ctx
    foreach ($item in 'config.original.json','validated.json','host.json','recordings.json','recovery/baseline.json') {
        Write-Record "$($ctx.run)/$item" (ConvertTo-Wire @{synthetic=$true;plan=$ctx.plan})
    }
    $summary=Save-Summary $ctx
    if ((Get-EvidenceDigest $ctx.run) -cne (Read-Record "$($ctx.run)/timed.sha256")) { throw 'Incomplete manifest' }
    if ($fixture.Writes -ne $ctx.plan.recordings.Count -or $summary.overall -ne 'UNKNOWN' -or $summary.transport -ne 'PASS') { throw 'Integrated path' }
    $expectedCode=if ($DelayedReplay -or $Pair) { -1 } else { 0 }
    if ($DelayedReplay -or $Pair) {
        # Preserve independent 784 ms exit and 1022 ms native stimulus
        # clocks. An observed reversal never earns delayed-exit credit.
        $exitMs=1000*($ctx.launch.observed-$ctx.dispatch.tick)/$frequency
        $replayMs=1000*($ctx.replay-$ctx.dispatch.tick)/$frequency
        if (!$ctx.launch.observed -or !$ctx.replay -or $ctx.launch.observed -ge $ctx.replay) {
            throw "Delayed stimulus out of order. Exit observed at $exitMs ms, Replay at $replayMs ms"
        }
    }
    if ($ctx.starts -ne $ctx.plan.recordings.Count -or $summary.launcher.exitCode -ne $expectedCode -or
        $summary.delivery -ne 'CONFIRMED' -or !$summary.workers.primary.complete -or !$summary.workers.reserve.complete) { throw 'Delivery acknowledgement' }
    if ($DelayedContext) {
        foreach ($cycle in @($ctx.first,$ctx)) {
            if (!$cycle) { continue }
            $partial=$cycle.samples|Where-Object sequence -eq $cycle.transition.sequence
            $row=$partial.csv|ConvertFrom-Csv -Header $cycle.header
            if ($cycle.progress[0].sequence -ne $cycle.transition.sequence+1 -or
                $cycle.events[3].sequence -ne $cycle.transition.sequence+2 -or $row.HasFrame -ne 'False' -or
                ($cycle.ordinal -eq 1 -and ($row.HasStatus -ne 'False' -or $row.DataCore)) -or
                ($cycle.ordinal -eq 2 -and ($row.HasStatus -ne 'True' -or $row.HasMetadata -ne 'False'))) {
                throw 'Incomplete transition incorrectly credited'
            }
            "PASS delayed slot $($cycle.ordinal) transition $($cycle.transition.sequence) confirmed $($cycle.progress[0].sequence) advancing $($cycle.progress[1].sequence)"
        }
    }
    if ($Pair) {
        Assert-FirstResult $ctx
        if ($summary.orderedResults.Count -ne 2 -or $ctx.intermediateSeconds -lt 15 -or $ctx.intermediateSeconds -gt 20 -or
            $ctx.id -eq $ctx.first.id -or $ctx.first.events.Count -ne 9 -or
            $ctx.events.Count -ne 9 -or $ctx.first.permission.gate -ne 'A' -or $ctx.permission.gate -ne 'B') { throw 'Pair did not qualify' }
        "PASS independent permissions and seals, second exit -1, intermediate $($ctx.intermediateSeconds) s"
    }
    "PASS exit $expectedCode, Replay $([math]::Round(($ctx.replay-$ctx.dispatch.tick)*1000/$frequency)) ms, confirmed $([math]::Round(($ctx.deliveryTick-$ctx.dispatch.tick)*1000/$frequency)) ms"
    $ctx.events|Format-Table phase,sequence,@{l='ms from dispatch';e={[math]::Round(1000*($_.tick-$ctx.dispatch.tick)/$frequency,2)}}
    "PASS synthetic sequence, $($ctx.samples.Count) observations, $($ctx.starts) starts, $($fixture.Writes) setters, two detached guards, native and SDK confirmation, shutdown and End"
}
$successRoot=$root
if (!$DelayedReplay -and !$Pair -and !$SkipLoss) {
foreach ($iteration in 1..6) {
    $stage=@('First','First','First','Between','Second','Transition')[$iteration-1]
    if ($LossOnly -and $PSBoundParameters.ContainsKey('LossStage') -and $stage -ne $LossStage) { continue }
    $root="$successRoot/death-$iteration"
    New-TestWorkers $root
    [IO.File]::WriteAllText("$root/SimHub.txt",'')
    $power=(Get-Process -Id $PID).Path
    $parent=Start-Process $power -ArgumentList @('-NoProfile','-File',('"{0}"' -f $PSCommandPath),'-LossChild','-LossStage',$stage,'-Folder',('"{0}"' -f $root)) -PassThru -WindowStyle Hidden -RedirectStandardError "$root/child.err"
    if (!$parent.WaitForExit(15000) -or $parent.ExitCode -ne 37) { throw "Synthetic controller failed $(Get-Content "$root/loss/*.err","$root/loss/*.result" -ErrorAction SilentlyContinue) $(Get-Content -Raw "$root/child.err")" }
    $guardPath=if ($stage -eq 'Transition') { Get-Content "$root/guardPath" } else { "$root/loss" }
    $ids=@(Get-Content "$root/ids")
    if ($ids.Count -ne 2 -or $ids[0] -eq $ids[1]) { throw 'Worker identities' }
    foreach ($name in 'primary','reserve') {
        $result="$guardPath/$name.result"
        $end=(Get-Tick)+7*$frequency
        while (![IO.File]::Exists($result) -and (Get-Tick) -lt $end) { Start-Sleep -Milliseconds 50 }
        $outcome=if (Test-Path $result) { [IO.File]::ReadAllText($result) }
        if (!$outcome -or $outcome -notmatch 'controller exited exit=True' -or
            (Get-Content "$guardPath/$name.polls" -Tail 1) -notmatch ',controller exited,True,False$' -or
            (Get-Item "$guardPath/$name.err").Length) { throw "Controller loss $name $(Get-ChildItem $guardPath -Name) $(Get-Content "$guardPath/*.err") $(Get-Content $result -ErrorAction SilentlyContinue)" }
    }
    "PASS both independent processes observed exit 37 after parent loss at $stage and completed normal close using host doubles"
}
}
if ($LossOnly) { return }
if ($KeepEvidence) {
    "Retained campaign $($ctx.plan.campaignId)"
    $destination="$PSScriptRoot/../bin/002IB5B6/Offline/$($ctx.plan.campaignId)"
    [void][IO.Directory]::CreateDirectory($destination)
    foreach ($part in 'runs','instances','Evidence','death-1','death-2','death-3','death-4','death-5','death-6') {
        if (($DelayedReplay -or $Pair -or $SkipLoss) -and $part -like 'death-*') { continue }
        Copy-Item -LiteralPath "$successRoot/$part" -Destination $destination -Recurse
    }
}
if ($Pair) {
    # Mutate only the temporary synthetic tree, after copying the clean run.
    Expect-Refusal { Invoke-StartOnce $ctx }
    Expect-Refusal { Send-Permission $ctx }
    Expect-Refusal { Start-SecondSlot $ctx }
    $a=$ctx.first.Clone()
    $a.native=$a.native.Clone()
    $a.native.reserve=@($a.native.reserve[0])
    Expect-Refusal { Start-SecondSlot $a }
    $a=$ctx.first.Clone()
    $a.cleared=1
    Expect-Refusal { Start-SecondSlot $a }
    $a.betweenDeadline=Get-Tick
    try { Assert-Between $a; throw 'Accepted expired interval' }
    catch { if ($_.Exception.Message -notmatch 'Intermediate deadline') { throw } }
    $foreign=$ctx.Clone()
    $foreign.events=@()
    $foreign.slot="$root/stale"
    [void][IO.Directory]::CreateDirectory("$($foreign.slot)/acknowledgements")
    $firstReceipt=Read-Record "$($ctx.first.slot)/acknowledgements/event-001.json"
    Write-Record "$($ctx.home)/out/$($ctx.id)/event-001.json" $firstReceipt -Replace
    try { Read-Exchange $foreign; throw 'Accepted stale acknowledgement' }
    catch { if ($_.Exception.Message -notmatch 'Invalid event-001') { throw } }
    Add-Content "$($ctx.run)/guards/primary.receipts" 'extra Replay'
    Expect-Refusal { Read-Native $ctx }
    Write-Record "$($ctx.slot)/request.json" 'tampered' -Replace
    if ((Get-EvidenceDigest $ctx.run) -ceq (Read-Record "$($ctx.run)/timed.sha256")) { throw 'Second slot excluded' }
    Expect-Refusal { Assert-Seal $ctx.slot }
    Assert-FirstResult $ctx
    'PASS stale first acknowledgement, missing intermediate native or SDK, expiry, duplicate B, third start, extra Replay, sealed first result'
    return
}
if ($DelayedReplay) { return }
$root=$successRoot
Write-Record "$($ctx.run)/native/SimHub.txt" 'altered' -Replace
if ((Get-EvidenceDigest $ctx.run) -ceq (Read-Record "$($ctx.run)/timed.sha256")) { throw 'Accepted altered evidence' }
# A transient Windows sharing violation on the idle advertisement may clear.
# A persistent lock, corrupt JSON or a stale sample still inhibits dispatch.
& {
    $readOriginal=(Get-Command Read-Record).ScriptBlock
    $counter=@{reads=0}
    function Read-Record($Path) {
        $counter.reads++
        if ($counter.reads -eq 1) { throw [IO.IOException]::new('test sharing',-2147024864) }
        & $readOriginal $Path
    }
    $temp="$root/idle.json"
    $o=$ctx.offer
    $o.tick=Get-Tick
    $o.utc=[datetime]::UtcNow.Ticks
    $o.expires=$o.tick+10*$frequency
    Write-Record $temp (ConvertTo-Wire $o)
    # This is an isolated pre-arm advertisement check, after the completed
    # campaign's gate expired and its fixture target exited.
    $copy=$ctx.Clone()
    $copy.guard=$copy.target=$null
    $copy.idleReads=@{rereads=0}
    $copy.home=$root
    Assert-Idle $copy
    if ($counter.reads -ne 2) { throw 'Expected fresh observation' }
    $copy.betweenDeadline=(Get-Tick)+35*$frequency
    function Read-Record($Path) {
        $counter.reads++
        if ($counter.reads -eq 3) { throw [IO.FileNotFoundException]::new('replacing') }
        & $readOriginal $Path
    }
    Assert-Idle $copy
    if ($counter.reads -ne 4) { throw 'Second offer observation not bounded' }
    $counter.reads=0
    function Read-Record($Path) { $counter.reads++; & $readOriginal $Path }
    $held=[IO.File]::Open($temp,'Open','ReadWrite','None')
    try { Expect-Refusal { Assert-Idle $copy } } finally { $held.Dispose() }
    if ($counter.reads -ne 2) { throw 'Sharing wait not bounded' }
    $o.tick-=2*$frequency
    Write-Record $temp (ConvertTo-Wire $o) -Replace
    Expect-Refusal { Assert-Idle $copy }
}
'PASS transient idle replacement, persistent lock refusal and original freshness bound'
$valid=Get-Content -Raw "$PSScriptRoot/single.json"
foreach ($invalid in @(
    $valid.Replace('"schema": 1','"schema": 1,"schema": 1'),
    $valid.Replace('"schema": 1','"schema": "1"'),
    $valid.Replace('"campaign": 90','"campaign": 120'),
    $valid.Replace('"runs"','"../other"'),
    $valid.Replace('9460','9461'),
    $valid.Replace('"retryCount": 0','"retryCount": 1'),
    $valid.Replace('"schema": 1','"other": 1'),
    $valid.Replace('158.2704278','1e999'),
    $valid.Replace('true','false'),
    $valid.Substring(0,25)
)) { Expect-Refusal { Read-Campaign $invalid } }
$incompletePair=Read-Campaign (Get-Content -Raw "$PSScriptRoot/pair.json")
Expect-Refusal { Invoke-Sequence @{plan=$incompletePair} }
Expect-Refusal { New-Run $ctx.plan $PID }
Expect-Refusal { New-Run (New-TestPlan) $PID }
Expect-Refusal { Invoke-StartOnce $ctx }
$sealed=(Get-FileHash "$($ctx.slot)/result.json").Hash
Expect-Refusal { Write-Record "$($ctx.slot)/result.json" 'overwritten' }
$ctx.category='IncompleteEvidence'
Stop-FailedRun $ctx 'synthetic post-seal failure' 3>$null
if ($sealed -ne (Get-FileHash "$($ctx.slot)/result.json").Hash -or !(Test-Path "$($ctx.run)/abort")) { throw 'Lost evidence' }
$start=$ctx.events
for ($i=0;$i -lt 9;$i++) {
    $ctx.events=@($start|Where-Object number -ne ($i+1))
    if (Test-Transport $ctx) { throw 'Missing acknowledgement accepted' }
}
$ctx.events=$start
$ctx.native.reserve[1].utc--
Expect-Refusal { Test-Transport $ctx }
$ctx.native.reserve[1].utc++
$ctx.samples=@()
$ctx.events=@()
$ctx.permission.issued=(Get-Tick)-3*$frequency
Expect-Refusal { Assert-Timing $ctx }
$ctx.samples=@()
$ctx.events=@()
$ctx.slot="$root/out-of-order"
[void][IO.Directory]::CreateDirectory("$($ctx.slot)/acknowledgements")
$path="$($ctx.home)/out/$($ctx.id)/event-001.json"
Write-Record $path ((Read-Record $path).Replace('"Received"','"Armed"')) -Replace
Expect-Refusal { Read-Exchange $ctx }
$ctx.launchExited=$false
$ctx.launcher.HasExited=$false
$ctx.permission.entryUntil=(Get-Tick)-1
Expect-Refusal { Update-Launcher $ctx }
Expect-Refusal { Write-Record "$root/too-big" ('a'*8193) }
$testLock=[IO.File]::Open("$root/locked",'CreateNew','Write','None')
try { Expect-Refusal { Read-Record "$root/locked" } } finally { $testLock.Dispose() }
'PASS profile validation, incomplete pair inhibition, claim/dispatch reuse, nine missing phases, order, stale and conflicting evidence, hung launcher, atomic seal, blocked reads'

foreach ($case in 'partial','malformed','key','host','start','instance','nonce','recording','profile','ordinal','expired','future','duplicate','abort','output','stale','intent','historyCollision','eventsCollision') {
    $root=Join-Path ([IO.Path]::GetTempPath()) ("Lala-negative-"+[guid]::NewGuid())
    $log="$root/SimHub.txt"
    $fixture=[Lala.Development.Fixture]::new($root)
    $ctx=New-TestRun
    try {
        Start-Sleep -Milliseconds 750
        Assert-Idle $ctx
        $ctx.guard=@{Origin=Get-Tick}
        Update-Pulse $ctx
        $p=New-Permission $ctx
        $name="$($ctx.home)/inbox/$($p.offer)"
        $out="$($ctx.home)/out/$($ctx.id)"
        Write-Record "$name.request.json.tmp" '{'
        Start-Sleep -Milliseconds 90
        if (Test-Path "$name.claimed.json") { throw 'Consumed temporary file' }
        switch ($case) {
            host { $p.hostId++ }
            start { $p.hostStart++ }
            instance { $p.instance='f'*32 }
            nonce { $p.offer='e'*32 }
            recording { $p.expected.file='wrong.telemetry' }
            ordinal { $p.ordinal=2 }
            profile { $p.profile='unbounded' }
            expired { $p.entryUntil=(Get-Tick)-1 }
            future { $p.issued+=3*$frequency }
            stale { $p.issued-=3*$frequency }
            output { Write-Record "$($ctx.home)/out" 'blocked' }
        }
        $wire=ConvertTo-Wire $p
        if ($case -eq 'partial') { $wire=$wire.Substring(0,100) }
        if ($case -eq 'malformed') { $wire='not json' }
        if ($case -eq 'key') { $wire=$wire.Replace('"schema":1','"schema":1,"schema":1') }
        Write-Record "$name.request.json" $wire
        if ($case -in 'duplicate','abort','intent','historyCollision','eventsCollision') {
            $until=(Get-Tick)+$frequency
            while (!(Test-Path "$out/event-002.json") -and (Get-Tick) -lt $until) { Start-Sleep -Milliseconds 30 }
            if (!(Test-Path "$out/event-002.json")) { throw 'Expected Armed' }
            switch ($case) {
                { $_ -in 'historyCollision','eventsCollision' } {
                    $csv="$root/Evidence/$($fixture.Instance)"
                    $blocked=if ($case -eq 'historyCollision') { "$csv.csv" } else { "$csv.events.csv" }
                    $remaining=if ($case -eq 'historyCollision') { "$csv.events.csv" } else { "$csv.csv" }
                    Write-Record $blocked 'preserved'
                    Write-Record "$($ctx.run)/abort" 'stop'
                }
                duplicate { Write-Record "$name.request.json" $wire }
                abort { Write-Record "$($ctx.run)/abort" 'stop' }
                intent { Write-Record "$($ctx.slot)/start-intent.json" (ConvertTo-Wire ([ordered]@{binding=$p;digest='bad';tick=Get-Tick})) }
            }
        }
        $until=(Get-Tick)+$frequency
        $rejected="$($ctx.home)/$($ctx.offer.offer).rejected.json"
        while (!(Test-Path $rejected) -and (Get-Tick) -lt $until) { Start-Sleep -Milliseconds 25 }
        if (!(Test-Path $rejected) -or !(Test-Path "$name.claimed.json") -or $fixture.Writes -or
            (Test-Path "$out/event-003.json")) { throw "Failed refusal $case" }
    } finally { $fixture.End() }
    $collision=$case -like '*Collision'
    if ($collision -and ((Read-Record $blocked) -ne 'preserved' -or !(Import-Csv $remaining))) { throw "Lost evidence $case" }
    $expectedEvent=if ($collision -or $case -eq 'abort') { 'ExchangeAborted' } else { 'ExchangeFault' }
    $lines=Get-Content -Raw -LiteralPath $log
    if ($lines -notmatch "LalaDevTools\] $expectedEvent " -or $collision -ne ($lines -match 'ExportFault')) { throw "Incorrect retirement event $case" }
}
'PASS 17 worker refusals and two independent CSV collisions with SDK doubles, exclusive consumed slot, no setter, bounded End'
$overflow=[Lala.Development.Fixture]::new((Join-Path $root 'overflow'))
try { $overflow.Saturate() } finally { $overflow.End() }
if ($overflow.Writes -or !([SimHub.Logging]::Current -match "ExchangeFault .* id=$($overflow.Instance) ")) { throw 'Overflow not signalled' }
'PASS queue saturation cancelled and joined the worker'
