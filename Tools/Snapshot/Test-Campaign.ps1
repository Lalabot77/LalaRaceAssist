$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Campaign.ps1"
$tokens = @{
    A='[LalaPlugin:Debug] Property snapshot rolling automation START (runtime-only).'
    R='Replay mode : Replay'
    F='[LalaPlugin:Finish] finish_latch trigger=driver_checkered'
    S='[LalaPlugin:Debug] Property snapshot rolling automation STOP.'
    L='Replay mode : Live'
    W='Replay restarted'
    X='Property snapshot export failed for marker count 0: Rolling CSV limit (8 MiB or 8192 captures).'
    E='Property snapshot per-lap export failed'
    O='System.OutOfMemoryException'
    U='Replay mode : Unknown'
}
function Get-Records($Sequence) {
    $i=0
    foreach ($key in $Sequence.ToCharArray()) {
        $i++
        "[2026-12-20 12:00:$($i.ToString('00')),100] INFO - $($tokens[[string]$key])`r`n"
    }
}
foreach ($max in 0,1) {
    try { New-Campaign $max; throw 'accepted invalid bound' } catch { if ($_.Exception.Message -notlike 'Specify*') { throw } }
}
$valid = (Get-Records 'ARFSLARFSL') -join ''
foreach ($split in 0..$valid.Length) {
    $state = New-Campaign 2
    if (Update-Campaign $state $valid.Substring(0,$split)) { throw "first chunk $split" }
    if (Update-Campaign $state $valid.Substring($split)) { throw "second chunk $split" }
    if ($state.Phase -ne 'Closing' -or $state.Events.Count -ne 10) { throw 'lost event' }
}
if (Get-CampaignStop $state 8 10 $true 4) { throw 'early exit' }
if ((Get-CampaignStop $state 9 10 $true 4) -ne 'campaign complete') { throw 'missing close' }
if ((Get-CampaignStop $state 10 10 $true 4) -ne 'deadline') { throw 'absolute deadline' }
if ((Get-CampaignStop $state 8 10 $false 4) -ne 'monitor lost') { throw 'peer loss' }
foreach ($bad in 'R','ARL','ARS','ARW','ARWW','ARFW','ARFSW','ARFSLW','ARFSLR','ARFSLARFSLR',
                 'ARFSLARFSLA','ARFSLARFSLW','ARFSLARFSLL','ARX','ARE','ARO','ARU','ARR','ARFF','AAR') {
    if (!(Update-Campaign (New-Campaign 2) ((Get-Records $bad) -join ''))) { throw "accepted $bad" }
}
$state = New-Campaign 3
if (Update-Campaign $state $valid) { throw 'premature closure' }
if ($state.Phase -ne 'Live' -or (Get-CampaignStop $state 10 10 $true 0) -ne 'deadline') { throw 'gap deadline' }
if (!(Update-Campaign $state $valid)) { throw 'clock reversal' }
"PASS campaign bounds, $($valid.Length+1) stream splits, transitions, failures, peer loss and deadline"

# Simulate a stalled operator between independent desktop calls. No log
# activity, peer failure, EOF or host fault is necessary to trigger close.
$state = New-Campaign 2
$finish = (Get-Records 'ARF') -join ''
$stop = (Get-Records 'ARFS')[-1]
$live = (Get-Records 'ARFSL')[-1]
if (Update-Campaign $state $finish 10) { throw 'finish' }
if ((Get-CampaignStop $state 35 90 $true 0) -ne 'Live timeout') { throw 'missing STOP' }
if (Update-Campaign $state $stop 11) { throw 'STOP' }
if (Get-CampaignStop $state 25.999 90 $true 0) { throw 'early timeout' }
if ((Get-CampaignStop $state 26 90 $true 0) -ne 'Live timeout') { throw 'missing Live' }
if ((Get-CampaignStop $state 20 20 $true 0) -ne 'deadline') { throw 'deadline during STOP' }
if ((Update-Campaign $state $live 26) -ne 'Live timeout') { throw 'late delivery' }
$state = New-Campaign 2
if (Update-Campaign $state $finish 0) { throw 'second control' }
if (Update-Campaign $state ($stop.Replace(':04,',':20,')) 17) { throw 'late STOP' }
if ((Get-CampaignStop $state 25 90 $true 0) -ne 'Live timeout') { throw 'STOP extended finish' }
foreach ($late in @(
    ($finish + $stop + $live.Replace(':05,',':19,')),
    ($finish + $stop.Replace(':04,',':20,') + $live.Replace(':05,',':28,'))
)) {
    if ((Update-Campaign (New-Campaign 2) $late) -ne 'Live timeout') { throw 'late buffered Live' }
}
$state = New-Campaign 2
if (Update-Campaign $state ($finish+$stop) 50 ([datetime]'2026-12-20 12:00:16.100')) { throw 'buffered STOP' }
if ((Get-CampaignStop $state 53 100 $true 0) -ne 'Live timeout') { throw 'lost log delay' }
if (Update-Campaign $state $live 52 ([datetime]'2026-12-20 12:00:18.100')) { throw 'timely Live' }
if (Get-CampaignStop $state 80 100 $true 0) { throw 'timeout persisted through Live' }
'PASS finish and STOP timeouts, absolute deadline, delayed logs, confirmed Live'

$state = New-Campaign 2
if (Update-Campaign $state $valid) { throw 'fixture' }
$events = $state.Events.ToArray()
if (!(Test-Transition $events[0..7] $events[0..7] 2 Finish)) { throw 'missed finish' }
if (Test-Transition $events $events[0..8] 2 Live) { throw 'one worker only' }
if (Test-Transition $events[0..4] $events[0..4] 2 Live) { throw 'stale Live' }
if (!(Test-Transition $events $events 2 Live)) { throw 'missed paired Live' }
try { Test-Transition $events $events 1 Live; throw 'accepted old race' }
catch { if ($_.Exception.Message -ne 'Transition already passed') { throw } }
$other = $events.Clone()
$other[9] = $other[9].Replace('100','101')
try { Test-Transition $events $other 2 Live; throw 'accepted mismatch' }
catch { if ($_.Exception.Message -ne 'Journal mismatch') { throw } }
'PASS paired Finish and Live, stale race, single worker and disagreement'

# 019G E timing, relative to the second driver flag. A stalled client
# supplies no more records until EOF, even though both workers are healthy.
$state = New-Campaign 2
$prefix = (Get-Records 'ARFSLARF') -join ''
if (Update-Campaign $state $prefix 0) { throw 'race two' }
if (Update-Campaign $state ($stop.Replace(':04,100',':16,367')) 8.267) { throw 'race two STOP' }
if (Get-CampaignStop $state 23.266 6000 $true 0) { throw 'early race two close' }
if ((Get-CampaignStop $state 23.267 6000 $true 0) -ne 'Live timeout') { throw '019G silence' }
'PASS 019G second race stops on silence before wrap'
