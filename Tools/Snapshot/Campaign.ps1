# One log record per transition. START and STOP are operator actions, not inferred EOFs.
function New-Campaign([int]$Maximum) {
    if ($Maximum -lt 2) { throw 'Specify -MaxRaces (at least two) with -Supervised' }
    return @{ Maximum=$Maximum; Race=0; Phase='Live'; Pending=''; LastStamp=''; Events=[Collections.Generic.List[string]]::new() }
}

function Update-Campaign($State, [string]$Chunk) {
    $records = ($State.Pending + $Chunk).Split("`n")
    $State.Pending = $records[-1]
    if ($State.Pending.Length -gt 65536) { return 'unterminated log record' }
    for ($i=0; $i -lt $records.Length-1; $i++) {
        $line = $records[$i].TrimEnd("`r")
        if ($line -match 'OutOfMemoryException|Property snapshot .*?(failed|ignored|reset|archived)|DataUpdate.*exception') {
            return 'diagnostic failure'
        }
        if ($line -match 'Replay restarted') { return 'unexpected wrap' }
        $event = switch -Regex ($line) {
            '\] INFO - \[LalaPlugin:Debug\] Property snapshot rolling automation START\b' { 'Start'; break }
            '\] INFO - Replay mode : Replay$' { 'Replay'; break }
            '\] INFO - \[LalaPlugin:Finish\] finish_latch trigger=driver_checkered\b' { 'Finish'; break }
            '\] INFO - \[LalaPlugin:Debug\] Property snapshot rolling automation STOP\.$' { 'Stop'; break }
            '\] INFO - Replay mode : Live$' { 'Live'; break }
            'Replay mode|rolling automation|finish_latch|Starting SimHub v|Initializing LaunchPlugin.LalaLaunch plugin|Final Exit' { 'Invalid'; break }
        }
        if (!$event) { continue }
        if ($line -notmatch '^\[(\d{4}-\d\d-\d\d \d\d:\d\d:\d\d,\d{3})\]' -or $Matches[1] -le $State.LastStamp) {
            return 'ambiguous event time'
        }
        $State.LastStamp = $Matches[1]
        switch ("$($State.Phase)/$event") {
            'Live/Start'     { $State.Race++; $State.Phase='Armed' }
            'Armed/Replay'   { $State.Phase='Running' }
            'Running/Finish' { $State.Phase='Finished' }
            'Finished/Stop'  { $State.Phase='Stopped' }
            'Stopped/Live'   { $State.Phase=if ($State.Race -eq $State.Maximum) { 'Closing' } else { 'Live' } }
            default          { return "unexpected $event in $($State.Phase)" }
        }
        $State.Events.Add("$($State.Race)|$event|$($State.LastStamp)")
    }
}

function Get-CampaignStop($State, $Elapsed, $Deadline, $Healthy, $ClosingSince) {
    if (!$Healthy) { return 'monitor lost' }
    if ($Elapsed -ge $Deadline) { return 'deadline' }
    if ($State.Phase -eq 'Closing' -and $Elapsed - $ClosingSince -ge 5) { return 'campaign complete' }
}
