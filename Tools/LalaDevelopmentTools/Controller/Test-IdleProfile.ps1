#requires -Version 7.4
# Exact faults and controlled time. Process-level checks are in Test-IdleSession.
$ErrorActionPreference='Stop'
. "$PSScriptRoot/Campaign.ps1"
. "$PSScriptRoot/Lifecycle.ps1"
$root=Join-Path ([IO.Path]::GetTempPath()) ('Lala-profile-'+[guid]::NewGuid())
[void][IO.Directory]::CreateDirectory($root)
"Private assertions $root"

function Expect-IdleFault([scriptblock]$Action,[string]$Message) {
    try { & $Action | Out-Null }
    catch {
        if ($_.Exception.GetBaseException().Message -cne $Message) { throw }
        return
    }
    throw "Fault absent $Message"
}

$plan=Read-Campaign (Read-Record "$PSScriptRoot/idle.json")
$plan.campaignId=[guid]::NewGuid().ToString()
$json=ConvertTo-Wire $plan
foreach ($kind in 'single','pair') {
    $replay=Read-Campaign (Read-Record "$PSScriptRoot/$kind.json")
    $replay.campaignId=$plan.campaignId
    Write-Record "$root/$kind.json" (ConvertTo-Wire $replay)
    Expect-IdleFault { & "$PSScriptRoot/Invoke-Campaign.ps1" -Configuration "$root/$kind.json" -Prepare -Protection $root -AllocatedAndSupervised -IdleOnly } 'Profile intent mismatch'
    Expect-IdleFault { Read-Campaign ($json.Replace('"idle"','"'+$kind+'"')) } 'Unsupported value'
}
Expect-IdleFault { Read-Campaign ($json.Replace('"recordings":[]','"recordings":[{}]')) } 'Wrong array length'
Expect-IdleFault { Read-Campaign ($json.Replace('"observation":5','"observation":4')) } 'Unsupported value'
Expect-IdleFault { Read-Campaign ($json.Replace('"campaign":90','"campaign":120')) } 'Unsupported value'
'PASS explicit intent, no recordings and closed limits'
$key=[guid]::NewGuid().ToString()
$space=[CampaignSpace]::new($key,$true,$false)
$space.SelectIdle()
$client=[CampaignSpace]::new($key,$false,$true)
$c=New-Run $plan $PID
$c.space=$client
foreach ($kind in 'idle','single','pair') {
    $plan.profile=$kind
    foreach ($functionName in 'New-Permission','Send-Permission','Invoke-StartOnce','Start-ReplayLauncher','Open-SecondGate','Start-SecondSlot') {
        Expect-IdleFault { & $functionName $c } 'Idle replay inhibited'
    }
}
$plan.profile='idle'
Expect-IdleFault { $client.Begin([long]::MaxValue) } 'Idle dispatch inhibited'
foreach ($branch in 1,2) {
    Expect-IdleFault { $client.Start($branch,'invalid','',$root,[long]::MaxValue) } 'Idle launcher inhibited'
}
if ($client.Counts(1)[0] -or $client.Counts(2)[0] -or $c.permission -or $c.dispatch) { throw 'Unexpected authority' }
'PASS 18 permission, launcher and handoff boundaries plus Job denial'
$arm=[datetime]::UtcNow
foreach ($line in 'Replay mode : Replay','Replay mode : Record','Recording started','Replay mode : Live') {
    $guard=New-PairState $arm idle
    if ((Update-PairGuard $guard ($line+[Environment]::NewLine) 1 $arm.AddSeconds(1) $true) -ne 'unexpected idle activity') {
        throw "Native activity not rejected $line"
    }
}
$guard=New-PairState $arm idle
if ((Update-PairGuard $guard '' 14.999 $arm.AddSeconds(14.999) $true) -or
    (Update-PairGuard $guard '' 15 $arm.AddSeconds(15) $true) -ne 'timeout Idle' -or
    (Update-PairGuard $guard '' 90 $arm.AddSeconds(90) $true) -ne 'absolute deadline') { throw 'Idle deadlines' }
foreach ($kind in 'single','pair') {
    $state=New-PairState $arm $kind
    if ((Update-PairGuard $state '' 15 $arm.AddSeconds(15) $true) -ne 'timeout FirstStart') { throw 'Replay guards changed' }
}
'PASS native Replay, Record and transitions refused, unchanged single/pair timeout'
$c.instance='a'*32
$c.home="$root/instances/$($c.instance)"
$c.started=[Diagnostics.Process]::GetCurrentProcess().StartTime.ToUniversalTime().Ticks
$c.prepareUntil=(Get-Tick)+15*$frequency
[void][IO.Directory]::CreateDirectory("$($c.home)/inbox")
$file="$($c.home)/idle.json"
try { Assert-Idle $c; throw 'Missing accepted' }
catch {
    if ($_.Exception.GetBaseException() -isnot [IO.FileNotFoundException] -or
        !$c.idleReads.last.first -or $c.idleReads.last.attempts -ne 1) { throw }
}
$wire=@{offer='b'*32;sequence=2;instance=$c.instance;hostId=$PID;hostStart=$c.started;frequency=$frequency
    version='0.7.0.0';idleCampaign=$plan.campaignId;expires=(Get-Tick)+100*$frequency}
foreach ($fault in 'Stale','Foreign','Host','Incomplete','Valid') {
    $o=$wire.Clone()
    $o.tick=Get-Tick
    $o.utc=[datetime]::UtcNow.Ticks
    $errorText='Inactive offer'
    switch ($fault) {
        Stale { $o.tick-=$frequency; $o.utc-=10000000 }
        Foreign { $o.idleCampaign=[guid]::NewGuid().ToString(); $errorText='Idle profile mismatch' }
        Host { $o.hostStart++ }
        Incomplete { $o.Remove('offer'); $errorText='Idle profile mismatch' }
    }
    Write-Record $file (ConvertTo-Wire $o) -Replace
    if ($fault -eq 'Valid') { Assert-Idle $c }
    else { Expect-IdleFault { Assert-Idle $c } $errorText }
}
if ($c.offer.sequence -ne 2 -or $c.idleReads.rereads) { throw 'Incorrect idle read' }
'PASS missing, stale, foreign campaign, wrong birth, incomplete publication and valid control'
$half=[long]($frequency/2)
foreach ($fault in 'Late','Interrupted','Lost','Rewrite','Near') {
    $track=@{rows=@();gate=9*$frequency;until=15*$frequency}
    $first=10*$frequency-1
    $sample=@{expires=120*$frequency;tick=$first;utc=$first;sequence=20}
    if (Add-IdleSample $track $sample $first) { throw 'Instant credit' }
    switch ($fault) {
        Interrupted { Expect-IdleFault { $sample.tick+=$frequency; Add-IdleSample $track $sample $sample.tick } 'Observer gap' }
        Lost { Expect-IdleFault { $sample.sequence+=2; $sample.tick+=$half; Add-IdleSample $track $sample $sample.tick } 'Idle sequence gap' }
        Rewrite { Expect-IdleFault { $sample.utc++; Add-IdleSample $track $sample ($first+1) } 'Idle sequence rewritten' }
        default {
            foreach ($i in 1..10) {
                $sample.sequence++
                $sample.tick+=$half
                $sample.utc+=$half
                if ($i -eq 10 -and $fault -eq 'Late') {
                    Expect-IdleFault { Add-IdleSample $track $sample ($sample.tick+1) } 'Idle observation expired'
                } elseif ((Add-IdleSample $track $sample $sample.tick) -ne ($i -eq 10)) { throw "Wrong credit $i" }
            }
        }
    }
}
'PASS observation gap, lost sequence, rewrite, five seconds at deadline minus one tick, expiry at equality'
# A real root-only, no-window pwsh child belongs to neither launcher slot.
# A second empty Job must also reject the same process at the root check.
Initialize-WindowsExchange
$foreign=[CampaignSpace]::new([guid]::NewGuid().ToString(),$true,$false)
$power=(Get-Process -Id $PID).Path
$probe=$space.Start(-1,$power,'-NoProfile -NonInteractive -Command "Start-Sleep -Seconds 3"',$root,[long]::MaxValue)
$birth=$probe.StartTime.ToUniversalTime().Ticks
if (!$space.Contains(-1,$probe) -or $foreign.Contains(-1,$probe)) { throw 'Fixture root binding' }
foreach ($expected in 'root','slot-1','slot-2') {
    $watch=@{session=$probe.SessionId;space=$client;hz=$frequency;run=$c.run;worker='primary'
        journal=[Collections.Generic.List[object]]::new()}
    if ($expected -eq 'root') { $watch.space=$foreign }
    $phase=if ($expected -eq 'slot-2') { 'SecondStart' } else { 'FirstStart' }
    $decision=Update-ForwardGuard $watch @{Path=$power;Profile='pair'} @($probe) $phase (Get-Tick) (Get-Tick) 1
    $event=$watch.journal[0]
    if ($decision -cne 'outside-job' -or $event.jobMismatch -cne $expected -or $event.censusId -ne $probe.Id -or
        $event.censusBirth -ne $birth -or $watch.slot -or $probe.HasExited) { throw "Wrong Job refusal $expected" }
}
if (!(Wait-IdleInfrastructureSignal $probe ((Get-Tick)+6*$frequency)) -or $probe.ExitCode -or !$probe.WaitForExit(0) -or $space.Counts(-1)[1]) { throw 'Probe exit' }
'PASS root and both launcher Job mismatches remain immediate refusals with exact diagnostics'
# Force the observed ordering with a deterministic clock. A zero-time
# probe, a missing signal and a signal arriving at expiry must all fail.
& {
    $script:fixtureTick=100*$frequency
    function Get-Tick { $script:fixtureTick }
    $deadline=$script:fixtureTick+$frequency
    $d=[pscustomobject]@{HasExited=$true;ExitCode=0;signal=$false;cost=0L;calls=0;waitMs=0}
    $d|Add-Member ScriptMethod WaitForExit {
        param($ms)
        $this.calls++
        $this.waitMs=$ms
        $script:fixtureTick+=$this.cost
        $this.signal -and $ms -gt 0
    }
    if (!$d.HasExited -or $d.WaitForExit(0) -or (Wait-IdleInfrastructureSignal $d $deadline)) { throw 'Status credited' }
    $d.signal=$true
    $d.cost=[long]($frequency/4)
    if (!(Wait-IdleInfrastructureSignal $d $deadline) -or $d.waitMs -ne 1000) { throw 'Early status lost signal' }
    $d.cost=3*[long]($frequency/4)
    if ((Wait-IdleInfrastructureSignal $d $deadline) -or $d.waitMs -ne 750 -or
        (Wait-IdleInfrastructureSignal $d $deadline) -or $d.calls -ne 4) { throw 'Infrastructure deadline changed' }
}
'PASS status before signal, no signal, retained process, shared collection deadline and strict expiry'
[void]$space.Stop($true)
Expect-IdleFault { Assert-Idle $c } 'Idle observation withdrawn or expired'
if (!$client.Failed -or !$client.Drained() -or !(Test-Path "$root/outstanding.json")) { throw 'STOP lost' }
'PASS irreversible STOP and claim retention'
