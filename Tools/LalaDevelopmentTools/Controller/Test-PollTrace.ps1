# Exercise the exact monitor fragment without enumerating any SimHub processes.
$ErrorActionPreference='Stop'
$body=Get-Content -Raw "$PSScriptRoot/../PairGuard.ps1"
$begin=$body.IndexOf('if ($trace) { $prePoll=')
$end=$body.IndexOf('if (!$peerProcess',$begin)
if ($begin -lt 0 -or $end -le $begin) { throw 'Guard fragment changed' }
$fragment=$body.Substring($begin,$end-$begin)
$enumeration='Get-Process SimHubWPF | Where-Object Id -ne $plan.HostId'
if (!$fragment.Contains($enumeration)) { throw 'Guard census changed' }
$fragment=$fragment.Replace($enumeration,'$set')
$poll=[scriptblock]::Create("do { $fragment } while ("+'$false)')
$hz=[Diagnostics.Stopwatch]::Frequency
$one=[pscustomobject]@{Id=42;StartTime=[datetime]::UtcNow}
$reuse=[pscustomobject]@{Id=42;StartTime=$one.StartTime.AddSeconds(1)}
$other=[pscustomobject]@{Id=43;StartTime=$one.StartTime}
$missing=[pscustomobject]@{Id=44}
function Test-Poll($set,$time,$phase,$expect,$expectedKeys='') {
    $clock=$time
    $state=@{Phase=$phase}
    foreach ($enabled in $false,$true) {
        $trace=$null
        if ($enabled) { $trace=[Collections.Generic.List[string]]::new();$trace.Add('header') }
        $reason='monitor error'
        $extraSince=$script:since
        . $poll
        if (($reason -eq 'competing process') -ne ($expect -ne 'continue')) { throw 'Admission changed' }
        if (!$enabled) { $control=$extraSince;continue }
        $fields=$trace[1].Split(',')
        if ($control -ne $extraSince -or $fields[9] -ne $expect -or $fields[10].Trim() -ne $expectedKeys -or
            [long]$fields[7] -ne $extraSince -or [int]$fields[6] -ne @($set).Count) { throw "Bad trace $trace" }
    }
    $script:since=$extraSince
}
$since=0
Test-Poll @() $hz FirstStart continue
Test-Poll @($one) $hz FirstStart continue "42/$($one.StartTime.Ticks)"
Test-Poll @($reuse) (2*$hz-1) FirstStart continue "42/$($reuse.StartTime.Ticks)"
Test-Poll @($other) (2*$hz) FirstStart threshold "43/$($other.StartTime.Ticks)"
Test-Poll @() (3*$hz) FirstStart continue
Test-Poll @($missing) (4*$hz) FirstStart continue '44/unknown'
Test-Poll @($one,$other) (5*$hz) Settling multiple "42/$($one.StartTime.Ticks) 43/$($other.StartTime.Ticks)"
$since=0
Test-Poll @($one) $hz Settling settlement "42/$($one.StartTime.Ticks)"
'PASS traced and untraced admission, multiple, exact threshold, settlement, zero reset, PID change, reuse and missing birth'
$state=@{Phase='FirstStart'}
$clock=$hz
$extraSince=0
$reason='monitor error'
$cost=@()
foreach ($enabled in $false,$true,$false,$true) {
    $trace=$null
    if ($enabled) { $trace=[Collections.Generic.List[string]]::new(4096);$trace.Add('header') }
    $sum=0
    for ($i=0;$i -lt 1100;$i++) {
        $p=[Diagnostics.Process]::GetProcessById($PID)
        $set=@($p)
        $t=[Diagnostics.Stopwatch]::GetTimestamp()
        . $poll
        if ($i -ge 100) { $sum+=[Diagnostics.Stopwatch]::GetTimestamp()-$t }
        $p.Dispose()
    }
    $cost+=1000*$sum/$hz
    if ($enabled -and ($trace.Count -ne 1101 -or $traceLost)) { throw 'Lost samples' }
}
"Mean microseconds/poll off, on, off, on (fresh process object) $cost"
if ($cost[1] -gt $cost[0]+1000 -or $cost[3] -gt $cost[2]+1000) { throw 'Mean overhead over 1 ms' }
