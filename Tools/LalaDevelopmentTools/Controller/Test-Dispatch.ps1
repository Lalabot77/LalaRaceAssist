#requires -Version 7.4
# Deterministic controller clock, synthetic workers, files and SDK receipts.
# Never start a launcher or query an installed host.
$ErrorActionPreference='Stop'
. "$PSScriptRoot/Campaign.ps1"
$base=Join-Path ([IO.Path]::GetTempPath()) ("Lala-IA1-"+[guid]::NewGuid())
$epoch=[datetime]::new(2026,12,26,17,36,15,625,[DateTimeKind]::Utc)
$origin=100*$frequency
$clock=@{ms=0}
function Get-Tick { $origin+[long]($clock.ms*$frequency/1000) }
function Set-Time($Millis) { $clock.ms=$Millis }
function Get-Stamp($Millis) { $epoch.AddMilliseconds($Millis) }
function Get-Process { if ($args[0] -eq '-Id') { return @{SessionId=1} } }
function Start-ReplayLauncher { throw 'Unexpected CLI' }
function Refuse([string]$Pattern,[scriptblock]$Action) {
    try { & $Action | Out-Null } catch {
        if ($_.Exception.Message -notmatch $Pattern) { throw }
        return
    }
    throw "Expected refusal $Pattern"
}

function New-Wait([int]$Code) {
    $script:root=Join-Path $base ([guid]::NewGuid())
    $script:log="$root/host.txt"
    $plan=Read-Campaign (Get-Content -Raw "$PSScriptRoot/single.json")
    $plan.campaignId=[guid]::NewGuid().ToString()
    $c=New-Run $plan 101
    $c.instance=[guid]::NewGuid().ToString('N')
    $c.home="$root/instances/$($c.instance)"
    foreach ($dir in "$($c.run)/guards","$root/Evidence","$($c.home)/out/$($c.id)") {
        [void][IO.Directory]::CreateDirectory($dir)
    }
    $c.offer=@{instance=$c.instance;offer='a'*32;hostId=101;hostStart=1}
    $c.recording=@{digest='B'*64}
    $c.guard=@{Origin=$origin;Offset=0}
    $c.planText=ConvertTo-Wire $c.guard
    Write-Record "$($c.run)/guards/plan.json" $c.planText
    $c.header=('Instance,Sequence,ManagerIdentity,ManagerMode,ModeAfter,ManagerState,StatusState,FrameMode,'+
        'HasStatus,HasFrame,StatusIdentity,File,Reader,Car,Track,Description,TotalRecords,UseTimestamps,HasTimestamps,'+
        'IsPaused,Speed,RangeMin,RangeMax,Position,CallbackManager,HasManager,FrameState,FrameRaw,DataCore,HasMetadata').Split(',')
    Set-Time 1847
    $c.permission=New-Permission $c
    $c.permission.utc=(Get-Stamp 1847).Ticks
    $c.wire=ConvertTo-Wire $c.permission
    $c.digest=Get-Digest $c.wire
    $c.events=@(@{phase='Received';tick=Get-Tick},@{phase='Armed';tick=Get-Tick})
    Set-Time 2079
    $c.dispatch=@{tick=Get-Tick;utc=(Get-Stamp 2079).Ticks}
    $c.launcher=[pscustomobject]@{Id=102;HasExited=$true;ExitCode=$Code}
    $c.launch=@{id=102;created=(Get-Stamp 2086).Ticks;dispatch=$c.dispatch;state='Created'}
    $c.children=@(foreach ($n in 1,2) { [pscustomobject]@{Id=200+$n;HasExited=$false;StartTime=$epoch;ExitCode=0} })
    $c.started=$epoch.Ticks
    $c.target=[pscustomobject]@{Id=101;HasExited=$false;Path=$exe;StartTime=$epoch;SessionId=1;Responding=$true;MainWindowHandle=[intptr]1}
    $c.target|Add-Member ScriptMethod Refresh {}
    $c.window=1
    Write-Record $log 'synthetic'
    $c.logStart=(Get-Item $log).CreationTimeUtc.Ticks
    $idx=0
    foreach ($role in 'primary','reserve') {
        $path="$($c.run)/guards/$role"
        $worker=$c.children[$idx++]
        Write-Record "$path.ready" "$($worker.Id) 101 $($c.started) 0 $($epoch.Ticks) $origin single"
        [IO.File]::WriteAllText("$path.err",'')
        Write-Record "$path.csv" 'heartbeat'
    }
    Set-Time 2863
    Update-Launcher $c
    if (!$c.launchExited -or $c.deliveryTick -or $c.launch.exitCode -ne $Code) { throw 'Exit classification' }
    $c
}

function Add-ReplayReceipt($C,$Ms,$Role) {
    $stamp=(Get-Stamp $Ms).ToString('o')
    $elapsed=($Ms/1000.0).ToString([cultureinfo]::InvariantCulture)
    Write-Record "$($C.run)/guards/$Role.receipts" ("$stamp,$elapsed,Replay|$stamp"+[Environment]::NewLine)
    Read-Native $C
}

function Add-PlaybackRow($C,$Number,$File='20260616_133857.telemetry.json',$Speed=1,$Timestamps='True') {
    $seq=80+$Number
    $event=if ($Number -eq 1) { 'RecordingConfirmed' } else { 'Advancing' }
    $C.events+=@{phase=$event;sequence=$seq;tick=Get-Tick}
    $identity=if ($Number -eq 1) { 'First' } else { 'Same' }
    $csv="$($C.instance),$seq,Same,Replay,Replay,Observed,Populated,Replay,True,True,$identity,$File,IRacing,"+
        "McLaren 720S GT3 EVO,spielberg gp,Pit Entries,9460,$Timestamps,True,False,$Speed,0,9460,$(30*$Number),True,True,Reported,Replay,Replay,True"
    $v=@{binding=$C.permission;digest=$C.digest;outcome='Observed';phase='Observation';number=$Number
        tick=Get-Tick;sequence=$seq;utc=(Get-Stamp $clock.ms).Ticks;csv=$csv}
    $sample='sample-{0:D3}.json' -f $Number
    Write-Record "$($C.home)/out/$($C.id)/$sample" (ConvertTo-Wire $v)
    Read-Exchange $C
}

function Set-FreshIdle($C) { $C.samples=@(@{tick=Get-Tick}) }

# Fail at the process boundary after one intent. No second creation attempt.
& {
    function Assert-Idle { }
    $c=New-Wait 0
    $c.dispatch=$c.launch=$c.launcher=$null
    $c.launchExited=$false
    [void][IO.Directory]::CreateDirectory("$($c.home)/inbox")
    Write-Record "$($c.home)/inbox/$($c.offer.offer).claimed.json" $c.wire
    Refuse 'Unexpected CLI' { Invoke-StartOnce $c }
    if ($c.launch.state -ne 'CreationUnconfirmed') { throw 'Missing creation failure' }
    Refuse 'Start refused' { Invoke-StartOnce $c }
}
'PASS process creation failure stops immediately without another attempt'

foreach ($code in 0,-1,7) {
    $c=New-Wait $code
    Set-Time 14999
    Set-FreshIdle $c
    Assert-Timing $c
    if ($c.deliveryTick) { throw 'False delivery' }
    Set-Time 15000
    Refuse 'acknowledgement timeout' { Assert-Timing $c }
    Refuse 'Start refused' { Invoke-StartOnce $c }
}
'PASS no playback for 0, -1 and 7, original gate +15 s and no redispatch'

$c=New-Wait -1
# Relative to the 17:36:15.625 gate. At the old abort tick the new
# controller is still waiting, even through the former close timestamp.
Set-Time 2882
Assert-Timing $c
Set-Time 3101
Add-ReplayReceipt $c 3101 primary
Set-Time 3157
Assert-Timing $c
if ($c.deliveryTick) { throw 'Insufficient evidence' }
Add-ReplayReceipt $c 3101 reserve
Add-PlaybackRow $c 1
Assert-Timing $c
if ($c.deliveryTick) { throw 'Single sample' }
Set-Time 3657
Add-PlaybackRow $c 2
Assert-Timing $c
if (!$c.deliveryTick -or (Read-Record "$($c.slot)/launcher.json"|ConvertFrom-Json).exitCode -ne -1) { throw 'Missing delivery' }
'PASS observed 17:36:17.704 dispatch, 18.488 exit -1, 18.507 old failure, 18.726 Replay, 18.782 old close and synthetic progression'

$c.cleared=1
Refuse 'Premature Live' { Assert-Timing $c }

foreach ($end in 14999,15000) {
    $c=New-Wait -1
    Set-Time 14490
    foreach ($role in 'primary','reserve') { Add-ReplayReceipt $c 14490 $role }
    Add-PlaybackRow $c 1
    Assert-Timing $c
    Set-Time $end
    Add-PlaybackRow $c 2
    if ($end -eq 14999) {
        Assert-Timing $c
        if (!$c.deliveryTick) { throw 'Valid near-boundary delivery refused' }
    } else { Refuse 'acknowledgement timeout' { Assert-Timing $c } }
}
$c=New-Wait -1
Set-Time 15001
Refuse 'Late native' { Add-ReplayReceipt $c 15001 primary }
$c=New-Wait -1
Set-Time 4000
Add-ReplayReceipt $c 4000 primary
Set-Time 7000
Set-FreshIdle $c
Refuse 'Missing playback' { Assert-Timing $c }
'PASS valid near-boundary progression, strict start and three-second acknowledgement deadlines'

foreach ($bad in 'file','speed','timing','host','exit','peer','abort','permission','conflict') {
    $c=New-Wait -1
    Assert-Host $c
    Assert-Workers $c
    Set-Time 3500
    Add-ReplayReceipt $c 3500 primary
    switch ($bad) {
        file { Refuse 'Recording or advancement' { Add-PlaybackRow $c 1 'other.json' } }
        speed { Refuse 'Recording or advancement' { Add-PlaybackRow $c 1 -Speed 2 } }
        timing { Refuse 'Recording or advancement' { Add-PlaybackRow $c 1 -Timestamps False } }
        host { $c.target.StartTime=$epoch.AddSeconds(1); Refuse 'Host changed' { Assert-Host $c } }
        exit { $c.target.HasExited=$true; Refuse 'Host changed' { Assert-Host $c } }
        peer { $c.children[1].HasExited=$true; Refuse 'Guard unhealthy' { Assert-Workers $c } }
        abort { Write-Record "$($c.run)/abort" 'stop'; Refuse 'aborted' { Assert-Timing $c } }
        permission { $c.permission.invokeUntil=Get-Tick; Refuse 'expired' { Assert-Timing $c } }
        conflict { Add-ReplayReceipt $c 3499 reserve; Refuse 'disagree' { Assert-Timing $c } }
    }
    if ($c.deliveryTick) { throw "Incorrect acceptance $bad" }
}
'PASS wrong recording, speed, timestamps, host replacement or exit, peer loss, abort, expiry and native conflict'

foreach ($missing in $false,$true) {
    $c=New-Wait -1
    $c.category='TransportUncertainty'
    $c.target.HasExited=$true
    foreach ($worker in $c.children) { $worker.HasExited=$true }
    foreach ($role in 'primary','reserve') {
        if ($missing -and $role -eq 'primary') { continue }
        Write-Record "$($c.run)/guards/$role.result" 'synthetic controller abort exit=True'
    }
    Write-Record $log ("[2026-12-26 17:36:18,726] INFO - Replay mode : Replay"+[Environment]::NewLine+
        "[2026-12-26 17:36:21,104] INFO - [LalaDevTools] ExchangeAborted v=0.6.3.0"+[Environment]::NewLine+
        "[2026-12-26 17:36:21,119] INFO - Final Exit") -Replace
    Write-Record "$($c.home)/$($c.offer.offer).rejected.json" '{}'
    Complete-Failure $c 'synthetic original failure' 3>$null
    $report=Save-Summary $c
    if ($report.firstFailure.category -ne 'TransportUncertainty' -or $report.firstFailure.message -ne 'synthetic original failure' -or
        $report.exit -ne 'PASS' -or $report.shutdownFailure -or $report.overall -ne 'FAIL' -or $report.evidence -ne 'FAIL' -or
        !$report.workers.primary.exited -or !$report.workers.reserve.exited -or $report.guards.reserve -notmatch 'controller abort' -or
        ($missing -ne ($report.guards.primary -eq 'UNKNOWN')) -or !$report.native.finalExit -or
        $report.native.retrospective[0].mode -ne 'Replay' -or $report.delivery -ne 'UNKNOWN' -or
        $report.plugin.phases[-1] -ne 'Armed' -or !$report.plugin.rejected -or $report.launcher.exitCode -ne -1 -or
        !(Test-Path "$($c.run)/native/failure.txt")) { throw 'Incomplete failure report' }
}
'PASS both guard outcomes and exits, missing primary, rejected exchange, preserved late log and original failure'


# Reconstruct the 002IB ordering with synthetic IDs and the original relative
# timestamps. An old rejection must be collectible even though it is never an
# admissible phase. No real evidence directory or host is required.
$c=New-Wait -1
$epoch=[datetime]::new(2026,12,26,19,15,58,[DateTimeKind]::Utc)
$c.permission.utc=(Get-Stamp 1847).Ticks
$c.wire=ConvertTo-Wire $c.permission
$c.digest=Get-Digest $c.wire
$c.dispatch.utc=(Get-Stamp 2040).Ticks
$c.dispatch.tick=$origin+[long](2.040*$frequency)
$c.header+=@('Utc')
$source="$($c.home)/out/$($c.id)"
foreach ($number in 1,2) {
    $mode=if ($number -eq 1) { 'Live' } else { 'Replay' }
    $seq=166+$number
    Set-Time @(2314,2830)[$number-1]
    $row=@($c.instance,$seq,'Same',$mode,$mode,'Observed','Absent','Unknown','False','False','Absent')+
        (@('')*13)+@('True','True','NoFrame','','','False',(Get-Stamp $clock.ms).ToString('o'))
    if ($row.Count -ne $c.header.Count) { throw 'Fixture header' }
    $v=@{binding=$c.permission;digest=$c.digest;phase='Observation';outcome='Observed';number=$number
        tick=Get-Tick;utc=(Get-Stamp $clock.ms).Ticks;sequence=$seq;csv=($row -join ',')}
    Write-Record "$source/sample-00$number.json" (ConvertTo-Wire $v)
    Read-Exchange $c
}
if ($c.progress.Count -or $c.transition.sequence -ne 168 -or $c.events.Count -ne 2 -or $c.deliveryTick) {
    throw 'Incomplete transition credited'
}
Set-Time 2831
$reject=@{binding=$c.permission;digest=$c.digest;phase='Rejected';outcome='Rejected';reason='RefusedEntry'
    number=3;sequence=168;utc=(Get-Stamp 2831).Ticks;tick=Get-Tick}
Write-Record "$source/event-003.json" (ConvertTo-Wire $reject)
Set-Time 2894
foreach ($role in 'primary','reserve') { Add-ReplayReceipt $c 2838 $role }
Set-Time 2948
$c.failure=@{category='TransportUncertainty';message='Exchange rejected or unavailable';utc=(Get-Stamp 2948).Ticks}
Save-RejectedExchange $c
$record=Read-Record "$($c.run)/$($c.failureEvidence)" 32768|ConvertFrom-Json
if ($record.failure.category -ne 'TransportUncertainty' -or $record.event.reason -ne 'RefusedEntry' -or
    $record.event.sequence -ne 168 -or $record.observation.sequence -ne 168 -or $record.observation.csv -cne $v.csv -or
    $record.observation.digest -cne $c.digest -or $record.observation.binding.requestId -cne $c.id -or
    !$record.native.primary.Count -or !$record.native.reserve.Count -or $c.deliveryTick -or $c.collectionErrors.Count) {
    throw 'Lost failure evidence'
}
Set-Time 5830
Set-FreshIdle $c
Refuse 'Missing playback' { Assert-Timing $c }
'PASS 002IB 167 Live, 168 manager Replay without context, earlier SDK clock, rejected event and matching observation with both receipts'
