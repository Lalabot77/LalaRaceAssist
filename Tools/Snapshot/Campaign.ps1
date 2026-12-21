# One log record per transition. START and STOP are operator actions, not inferred EOFs.
function New-Campaign([int]$Maximum) {
    if ($Maximum -lt 2) { throw 'Specify -MaxRaces (at least two) with -Supervised' }
    return @{ Maximum=$Maximum; Race=0; Phase='Live'; Pending=''; LastStamp=''; LiveBy=$null
              Events=[Collections.Generic.List[string]]::new() }
}

function Update-Campaign($State, [string]$Chunk, [double]$Elapsed=0, [datetime]$Now=[datetime]::MinValue) {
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
        # Reject late events even if Finish, Stop and Live arrive in one read.
        # In a worker, charge any log delivery delay and never extend the
        # monotonic cutoff (including when STOP is observed).
        $stamp = [datetime]::ParseExact($State.LastStamp,'yyyy-MM-dd HH:mm:ss,fff',[cultureinfo]::InvariantCulture)
        if ($null -ne $State.LiveBy -and ($stamp -ge $State.LiveBy -or $Now -ge $State.LiveBy -or
            $Elapsed -ge $State.LiveElapsed)) { return 'Live timeout' }
        switch ("$($State.Phase)/$event") {
            'Live/Start'     { $State.Race++; $State.Phase='Armed' }
            'Armed/Replay'   { $State.Phase='Running' }
            'Running/Finish' { $State.Phase='Finished' }
            'Finished/Stop'  { $State.Phase='Stopped' }
            'Stopped/Live'   { $State.Phase=if ($State.Race -eq $State.Maximum) { 'Closing' } else { 'Live' } }
            default          { return "unexpected $event in $($State.Phase)" }
        }
        $State.Events.Add("$($State.Race)|$event|$($State.LastStamp)")
        if ($event -eq 'Finish' -or $event -eq 'Stop') {
            $limit = if ($event -eq 'Finish') { 25 } else { 15 }
            $due = $stamp.AddSeconds($limit)
            $remaining = [math]::Min([double]$limit,($due - $Now).TotalSeconds)
            if ($event -eq 'Finish' -or $due -lt $State.LiveBy) { $State.LiveBy = $due }
            if ($event -eq 'Finish' -or $Elapsed + $remaining -lt $State.LiveElapsed) {
                $State.LiveElapsed = $Elapsed + $remaining
            }
        } elseif ($event -eq 'Live') {
            $State.LiveBy = $null
        }
    }
}

function Get-CampaignStop($State, $Elapsed, $Deadline, $Healthy, $ClosingSince) {
    if (!$Healthy) { return 'monitor lost' }
    if ($Elapsed -ge $Deadline) { return 'deadline' }
    if ($null -ne $State.LiveBy -and $Elapsed -ge $State.LiveElapsed) { return 'Live timeout' }
    if ($State.Phase -eq 'Closing' -and $Elapsed - $ClosingSince -ge 5) { return 'campaign complete' }
}

function Test-Transition($Primary, $Reserve, $Race, $Until) {
    $order = 'Start','Replay','Finish','Stop','Live'
    $expected = 5 * ($Race-1) + $(if ($Until -eq 'Finish') { 3 } else { 5 })
    if ($Primary.Count -gt $expected -or $Reserve.Count -gt $expected) { throw 'Transition already passed' }
    if ($Primary.Count -ne $expected -or $Reserve.Count -ne $expected) { return $false }
    for ($i=0; $i -lt $expected; $i++) {
        $prefix = "$([math]::Floor($i/5)+1)|$($order[$i%5])|"
        if ($Primary[$i] -cne $Reserve[$i] -or !$Primary[$i].StartsWith($prefix) -or
            $Primary[$i].Length -ne $prefix.Length+23) { throw 'Journal mismatch' }
    }
    return $true
}
