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
