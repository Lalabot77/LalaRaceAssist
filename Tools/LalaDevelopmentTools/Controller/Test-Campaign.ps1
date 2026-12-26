#requires -Version 7.4
param([switch]$LossChild,[string]$Folder,[switch]$LossOnly,[switch]$KeepEvidence,[switch]$DelayedReplay)
$ErrorActionPreference='Stop'
. "$PSScriptRoot/Campaign.ps1"
if ($LossChild) {
    # An unexpected nonzero exit, with neither a stop flag nor a close request.
    $children=& "$Folder/PairGuard.ps1" -Evidence "$Folder/loss" -HostId $PID -ControllerProfile single
    [IO.File]::WriteAllLines("$Folder/ids",[string[]]$children.Id)
    exit 37
}
. "$PSScriptRoot/../Test-Offline.ps1" -ControllerFixture
. "$PSScriptRoot/Campaign.ps1"
function Expect-Refusal([scriptblock]$Case) {
    try { & $Case|Out-Null } catch { return }
    throw "Unexpected acceptance $Case"
}
function New-TestPlan {
    $value=Read-Campaign (Get-Content -Raw "$PSScriptRoot/single.json")
    $value.campaignId=[guid]::NewGuid().ToString()
    $value
}

# Only the installation and process boundary are replaced. Use the real worker
# processes, deadline parser, streams, readiness, pulse, peer and shutdown paths.
function New-TestWorkers($Path) {
    [void][IO.Directory]::CreateDirectory("$Path/PluginsData")
    [IO.File]::WriteAllText("$Path/PluginsData/GlobalSimhubSettings.json",'{"CloseInTray":false}')
    Copy-Item "$PSScriptRoot/../PairState.ps1","$PSScriptRoot/Test-Host.ps1" -Destination $Path
    $body=Get-Content -Raw "$PSScriptRoot/../PairGuard.ps1"
    $body=$body.Replace("Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'SimHub'",'$PSScriptRoot')
    $body=$body.Replace('Logs\SimHub.txt','SimHub.txt').Replace('$target=Get-Process -Id $HostId',
        '$fixtureStart=(Get-Process -Id $HostId).StartTime; . "$PSScriptRoot/Test-Host.ps1"; $target=Get-FixtureHost')
    $body=$body.Replace('$target=Get-Process -Id $plan.HostId',
        '$HostId=$plan.HostId; $fixtureStart=[datetime]::new([long]$plan.Started,[DateTimeKind]::Utc); . "$PSScriptRoot/Test-Host.ps1"; $target=Get-FixtureHost')
    $body=$body.Replace('Get-Process SimHubWPF','$target').Replace('Get-Process iRacingSim* -ErrorAction SilentlyContinue','$null')
    if ($body -match 'GetFolderPath|\$target=Get-Process') { throw 'Unexpected production adapter' }
    [IO.File]::WriteAllText("$Path/PairGuard.ps1",$body)
}

function Start-Workers($C) {
    & "$root/PairGuard.ps1" -Evidence "$($C.run)/guards" -HostId $PID -ControllerProfile single
}
function Assert-Host($C) { if ($C.hostId -ne $PID) { throw 'Wrong target' } }
function Start-ReplayLauncher($C) {
    if (++$C.starts -ne 1) { throw 'Duplicate CLI dispatch' }
    $fake=[pscustomobject]@{Id=100;StartTime=[datetime]::Now;ExitCode=0;tick=$C.dispatch.tick}
    if ($DelayedReplay) {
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
    $ctx.starts=0
    $ctx.recording=@{digest=('A'*64);files=@()}
    $ctx.logStart=(Get-Item $log).CreationTimeUtc.Ticks
    $ctx
}

$root=Join-Path ([IO.Path]::GetTempPath()) ("Lala-IA-"+[guid]::NewGuid())
$log="$root/SimHub.txt"
if (!$LossOnly) {
    New-TestWorkers $root
    $fixture=[Lala.Development.Fixture]::new($root)
    $ctx=New-TestRun
    "Private synthetic run $($ctx.run)"
    try {
        Start-Sleep -Milliseconds 900
        Invoke-Sequence $ctx
        $end=(Get-Tick)+8*$frequency
        while (![IO.File]::Exists("$($ctx.run)/guards/primary.close")) {
            if ((Get-Tick) -ge $end) { throw 'Missing close' }
            Update-Pulse $ctx
            Start-Sleep -Milliseconds 100
        }
    } catch {
        Stop-FailedRun $ctx $_.Exception.Message
        throw
    } finally { $fixture.End() }
    $ctx.target=[pscustomobject]@{HasExited=$true}
    Confirm-Shutdown $ctx
    Confirm-Export $ctx
    foreach ($item in 'config.original.json','validated.json','host.json','recordings.json','recovery/baseline.json') {
        Write-Record "$($ctx.run)/$item" (ConvertTo-Wire @{synthetic=$true;plan=$ctx.plan})
    }
    $summary=Save-Summary $ctx
    if ((Get-EvidenceDigest $ctx.run) -cne (Read-Record "$($ctx.run)/timed.sha256")) { throw 'Incomplete manifest' }
    if ($fixture.Writes -ne 1 -or $summary.overall -ne 'UNKNOWN' -or $summary.transport -ne 'PASS') { throw 'Integrated path' }
    $expectedCode=if ($DelayedReplay) { -1 } else { 0 }
    if ($ctx.starts -ne 1 -or $summary.launcher.exitCode -ne $expectedCode -or
        $summary.delivery -ne 'CONFIRMED' -or !$summary.workers.primary.complete -or !$summary.workers.reserve.complete -or
        ($DelayedReplay -and $ctx.launch.observed -ge $ctx.replay)) { throw 'Delivery acknowledgement' }
    "PASS exit $expectedCode, Replay $([math]::Round(($ctx.replay-$ctx.dispatch.tick)*1000/$frequency)) ms, confirmed $([math]::Round(($ctx.deliveryTick-$ctx.dispatch.tick)*1000/$frequency)) ms"
    $ctx.events|Format-Table phase,sequence,@{l='ms from dispatch';e={[math]::Round(1000*($_.tick-$ctx.dispatch.tick)/$frequency,2)}}
    "PASS synthetic sequence, $($ctx.samples.Count) observations, one start, one setter, two detached guards, native and SDK confirmation, shutdown and End"
}
$successRoot=$root
if (!$DelayedReplay) {
foreach ($iteration in 1..3) {
    $root="$successRoot/death-$iteration"
    New-TestWorkers $root
    [IO.File]::WriteAllText("$root/SimHub.txt",'')
    $power=(Get-Process -Id $PID).Path
    $parent=Start-Process $power -ArgumentList @('-NoProfile','-File',('"{0}"' -f $PSCommandPath),'-LossChild','-Folder',('"{0}"' -f $root)) -PassThru -WindowStyle Hidden -RedirectStandardError "$root/child.err"
    if (!$parent.WaitForExit(15000) -or $parent.ExitCode -ne 37) { throw "Synthetic controller failed $(Get-Content "$root/loss/*.err") $(Get-Content "$root/loss/*.result" -ErrorAction SilentlyContinue) $(Get-Content -Raw "$root/child.err")" }
    $ids=@(Get-Content "$root/ids")
    if ($ids.Count -ne 2 -or $ids[0] -eq $ids[1]) { throw 'Worker identities' }
    foreach ($name in 'primary','reserve') {
        $result="$root/loss/$name.result"
        $end=(Get-Tick)+7*$frequency
        while (![IO.File]::Exists($result) -and (Get-Tick) -lt $end) { Start-Sleep -Milliseconds 50 }
        $outcome=if (Test-Path $result) { [IO.File]::ReadAllText($result) }
        if (!$outcome -or $outcome -notmatch 'controller exited exit=True' -or
            (Get-Item "$root/loss/$name.err").Length) { throw "Controller loss $name $(Get-ChildItem "$root/loss" -Name) $(Get-Content "$root/loss/*.err") $(Get-Content $result -ErrorAction SilentlyContinue)" }
    }
    "PASS both independent processes observed exit 37 after parent loss and completed normal close using host doubles"
}
}
if ($LossOnly) { return }
if ($KeepEvidence) {
    $destination="$PSScriptRoot/../bin/002IA1/Offline/$($ctx.plan.campaignId)"
    [void][IO.Directory]::CreateDirectory($destination)
    foreach ($part in 'runs','instances','Evidence','death-1','death-2','death-3') {
        if ($DelayedReplay -and $part -like 'death-*') { continue }
        Copy-Item -LiteralPath "$successRoot/$part" -Destination $destination -Recurse
    }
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
    $copy=$ctx.Clone()
    $copy.home=$root
    Assert-Idle $copy
    if ($counter.reads -ne 2) { throw 'Expected fresh observation' }
    $held=[IO.File]::Open($temp,'Open','ReadWrite','None')
    try { Expect-Refusal { Assert-Idle $copy } } finally { $held.Dispose() }
    if ($counter.reads -ne 4) { throw 'Sharing wait not bounded' }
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
$pair=Read-Campaign (Get-Content -Raw "$PSScriptRoot/pair.json")
Expect-Refusal { Invoke-Sequence @{plan=$pair} }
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
'PASS profile validation, pair inhibition, claim/dispatch reuse, nine missing phases, order, stale and conflicting evidence, hung launcher, atomic seal, blocked reads'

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
            profile { $p.profile='pair' }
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
