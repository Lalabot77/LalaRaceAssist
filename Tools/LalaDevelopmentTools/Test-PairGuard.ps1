# Offline only. The worker entry point is parsed, never started. No host access.
$ErrorActionPreference='Stop'
. "$PSScriptRoot/PairState.ps1"
$errors=$null
[void][Management.Automation.Language.Parser]::ParseFile("$PSScriptRoot/PairGuard.ps1",[ref]$null,[ref]$errors)
if ($errors) { throw "$errors" }
$origin=[datetime]::UtcNow.Date.AddHours(12)
function Get-FakeRecord($Kind,[double]$At) {
    $stamp=$origin.AddSeconds($At).ToLocalTime().ToString('yyyy-MM-dd HH:mm:ss,fff')
    "[$stamp] INFO - Replay mode : $Kind`r`n"
}
function Assert-Step($S,[double]$At,[string]$Text='',$Expected=$null,$Gate=$null,$Healthy=$true) {
    $actual=Update-PairGuard $S $Text $At $origin.AddSeconds($At) $Healthy $Gate
    if ($actual -ne $Expected) { throw "At $At ($($S.Phase)) expected [$Expected], got [$actual]" }
}
function New-TestPrefix($Through) {
    $s=New-PairState $origin
    if ($Through -ge 1) { Assert-Step $s 5.1 (Get-FakeRecord Replay 5) }
    if ($Through -ge 2) { Assert-Step $s 15.1 (Get-FakeRecord Live 15) }
    if ($Through -ge 3) { Assert-Step $s 30.1 '' $null 30 }
    if ($Through -ge 4) { Assert-Step $s 34.1 (Get-FakeRecord Replay 34) $null 30 }
    if ($Through -ge 5) { Assert-Step $s 44.1 (Get-FakeRecord Live 44) $null 30 }
    return $s
}

$primary=New-TestPrefix 2
$reserve=New-TestPrefix 2
Test-PairJournals $primary.Journal $reserve.Journal
Assert-Step $primary 29
Assert-Step $reserve 29
if ($primary.Phase -ne 'Between' -or $primary.Due -ne 50) { throw 'First Live must stay open' }
$valid=New-TestPrefix 5
Assert-Step $valid 49.09 '' $null 30
Assert-Step $valid 49.1 '' 'campaign complete' 30
if ($valid.Journal.Count -ne 4) { throw 'journal' }
Assert-Step (New-TestPrefix 0) 15 '' 'timeout FirstStart'
Assert-Step (New-TestPrefix 1) 30 '' 'timeout FirstRun'
Assert-Step (New-TestPrefix 1) 30 (Get-FakeRecord Live 29.9) 'timeout FirstRun'
Assert-Step (New-TestPrefix 2) 50 '' 'timeout Between'
Assert-Step (New-TestPrefix 3) 45 '' 'timeout SecondStart' 30
Assert-Step (New-TestPrefix 4) 59 '' 'timeout SecondRun' 30
Assert-Step (New-TestPrefix 5) 45 (Get-FakeRecord Replay 45) 'unexpected Replay in Settling' 30
Assert-Step (New-TestPrefix 2) 40 '' $null 39
Assert-Step (New-TestPrefix 2) 49 '' $null 48
$late=New-TestPrefix 2
Assert-Step $late 46 '' $null 45
Assert-Step $late 50 (Get-FakeRecord Replay 49.9) 'timeout SecondStart' 45
Assert-Step (New-TestPrefix 2) 20 (Get-FakeRecord Replay 20) 'unexpected Replay in Between'
Assert-Step (New-TestPrefix 2) 20 (Get-FakeRecord Replay 19) 'second replay predates gate' 19.5
Assert-Step (New-TestPrefix 3) 31 '' 'second gate changed' 30.1
Assert-Step (New-TestPrefix 1) 10 '' 'invalid second gate' 9
Assert-Step (New-TestPrefix 1) 8 "INFO - Replay restarted`n" 'unexpected wrap'
Assert-Step (New-TestPrefix 1) 8 (Get-FakeRecord Replay 8) 'unexpected Replay in FirstRun'
Assert-Step (New-TestPrefix 2) 16 (Get-FakeRecord Live 16) 'unexpected Live in Between'
Assert-Step (New-TestPrefix 0) 2 (Get-FakeRecord Live 1) 'unexpected Live in FirstStart'
Assert-Step (New-TestPrefix 0) 1 (Get-FakeRecord Record 1) 'invalid mode record'
Assert-Step (New-TestPrefix 0) 1 (Get-FakeRecord Replay -1) 'stale native event'
Assert-Step (New-TestPrefix 0) 9 (Get-FakeRecord Replay 5) 'stale native event'
Assert-Step (New-TestPrefix 1) 6 (Get-FakeRecord Live 5) 'stale native event'
Assert-Step (New-TestPrefix 2) 18 '' 'monitor lost' $null $false
Assert-Step (New-TestPrefix 4) 120 '' 'absolute deadline' 30
Assert-Step (New-TestPrefix 2) 18 "Property snapshot rolling automation START`n" 'unexpected activity'
Assert-Step (New-TestPrefix 2) 18 "finish_latch`n" 'unexpected activity'
Assert-Step (New-TestPrefix 2) 18 "Final Exit`n" 'unexpected activity'
Assert-Step (New-TestPrefix 0) 1 ('x'*65537) 'unterminated log record'
$s=New-TestPrefix 0
foreach($key in 'Started','InitFault','SampleFault','CleanupFault','ExchangeAborted','ExchangeFault','ExportFault','Ended') {
    Assert-Step $s 1 "[2026-12-26 11:55:01,000] INFO - [LalaDevTools] $key v=0.5.1.0 id=0123456789abcdef0123456789abcdef samples=380`n"
}
if ($s.Journal.Count) { throw 'development collision' }
$record=Get-FakeRecord Replay 5
for($i=0;$i -le $record.Length;$i++){
    $s=New-TestPrefix 0
    Assert-Step $s 5.1 ($record.Substring(0,$i))
    Assert-Step $s 5.2 ($record.Substring($i))
    if ($s.Phase -ne 'FirstRun' -or $s.Journal.Count -ne 1) { throw 'split' }
}
$bytes=[Text.Encoding]::UTF8.GetBytes((Get-FakeRecord Live -2)+$record)
$stream=[io.memorystream]::new($bytes)
$stream.Position=$bytes.Length-$record.Length
if ((Get-PairChunk $stream ([byte[]]::new(256))) -cne $record) { throw 'offset' }
$stream.Position=$stream.Length+1
try { Get-PairChunk $stream ([byte[]]::new(256));throw 'missed truncation' }
catch { if ($_.Exception.Message -ne 'log truncated') { throw } }
$stream.Dispose()
try {Test-PairJournals $primary.Journal @('Replay|x','Live|y');throw 'missed mismatch'}
catch {if ($_.Exception.Message -notlike 'Require two*') {throw}}
'PASS two native cycles, first Live held, distinct second gate, bounded stages, stale/duplicate/invalid events, offset, splits, peer loss, absolute and settling deadlines'

$plan=@{HostId=42;Path='fixture';Started=$origin.Ticks}
function New-TestTarget {
    $p=[pscustomobject]@{Id=42;Path='fixture';StartTime=$origin;HasExited=$false;Calls=0;Waits=@()}
    $p|Add-Member ScriptMethod Refresh {}
    $p|Add-Member ScriptMethod CloseMainWindow { $this.Calls++;$this.HasExited=$true;return $true }
    $p|Add-Member ScriptMethod WaitForExit {param($ms) $this.Waits+=$ms;return $this.HasExited}
    return $p
}
$p=New-TestTarget
$p.HasExited=$true
if ((Test-PairBinding $p $plan) -ne 'unexpected host exit') { throw 'missed exit' }
$p.HasExited=$false
$p.StartTime=$origin.AddSeconds(1)
if ((Invoke-PairClose $p $plan primary 'test') -ne 'host changed' -or $p.Calls) { throw 'PID reuse' }
$p.StartTime=$origin
$p.Path='replaced'
if ((Test-PairBinding $p $plan) -ne 'host changed') { throw 'path' }
foreach ($role in 'primary','reserve') {
    $p=New-TestTarget
    $reason=Update-PairGuard (New-TestPrefix 5) '' 49.2 $origin.AddSeconds(49.2) $true 30
    if ((Invoke-PairClose $p $plan $role $reason) -ne 'campaign complete' -or $p.Calls -ne 1) {throw 'normal close'}
    if (($role -eq 'reserve') -ne ($p.Waits[0] -eq 12000)) { throw 'reserve delay' }
    $p=New-TestTarget
    [void](Invoke-PairClose $p $plan $role 'monitor lost')
    if ($p.Calls -ne 1 -or $p.Waits[0] -ne 10000) { throw 'failure close' }
}
'PASS process exit and replacement, original process normal closure, reserve delay and emergency closure using doubles'

$one=New-PairState $origin single
Assert-Step $one 5.1 (Get-FakeRecord Replay 5)
Assert-Step $one 15.1 (Get-FakeRecord Live 15)
Assert-Step $one 20.09
Assert-Step $one 20.1 '' 'campaign complete'
Assert-Step $one 90 '' 'absolute deadline'
Assert-Step (New-PairState $origin single) 15 '' 'timeout FirstStart'
$early=New-PairState $origin single
Assert-Step $early 1.1 (Get-FakeRecord Replay 1)
Assert-Step $early 26 '' 'timeout FirstRun'
Assert-Step $one 18 (Get-FakeRecord Replay 17.9) 'unexpected Replay in Settling'
Assert-Step $one 18 '' 'invalid second gate' 17
'PASS opt-in single, start and playback deadlines, 90-second cap, no second gate and five-second settle'

$p=New-TestTarget
$p|Add-Member ScriptMethod CloseMainWindow { $this.Calls++; return $false } -Force
[void](Invoke-PairClose $p $plan primary 'blocked')
if ($p.HasExited -or $p.Calls -ne 2 -or ($p.Waits -join ',') -ne '10000,10000') { throw 'Blocked close' }
$p=New-TestTarget
$p|Add-Member ScriptMethod Refresh { $this.HasExited=$true } -Force
if ((Invoke-PairClose $p $plan primary 'controller exited') -ne 'controller exited' -or $p.Calls) { throw 'Simultaneous closure' }
'PASS blocked shutdown remains open and concurrent peer exit preserves failure reason'
