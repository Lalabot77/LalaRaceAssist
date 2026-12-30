# WORKFLOW 002H only. Inputs are native host records, monotonic time and operator intent.
function New-PairState([datetime]$ArmUtc, [ValidateSet('single','pair','idle')]$Profile='pair') {
    $limit=if ($Profile -in 'single','idle') { 90.0 } else { 120.0 }
    @{ Limit=$limit; Profile=$Profile; Arm=$ArmUtc; Phase=$(if ($Profile -eq 'idle') { 'Idle' } else { 'FirstStart' }); Due=15.0; Pending=''; Last=$ArmUtc; Second=$null
       Journal=[Collections.Generic.List[string]]::new(); SettledAt=$null }
}

function Test-PairBinding($Target, $Plan) {
    if ($Target.HasExited) { return 'unexpected host exit' }
    if ($Target.Id -ne $Plan.HostId -or $Target.Path -ne $Plan.Path -or
        $Target.StartTime.ToUniversalTime().Ticks -ne [long]$Plan.Started) { return 'host changed' }
}

function Update-PairGuard($State, [string]$Chunk, [double]$Elapsed, [datetime]$NowUtc,
        [bool]$Healthy, $SecondAt=$null) {
    if (!$Healthy) { return 'monitor lost' }
    if ($Elapsed -ge $State.Limit) { return 'absolute deadline' }
    if ($Elapsed -lt 0 -or [math]::Abs(($NowUtc-$State.Arm).TotalSeconds-$Elapsed) -gt 1) { return 'clock changed' }
    if ($Elapsed -ge $State.Due) { return "timeout $($State.Phase)" }

    # Only an explicit, immutable second gate can admit another Replay entry.
    if ($null -ne $State.Second) {
        if ($null -eq $SecondAt -or $SecondAt -ne $State.Second) { return 'second gate changed' }
    } elseif ($null -ne $SecondAt) {
        if ($State.Phase -ne 'Between' -or ![double]::IsFinite([double]$SecondAt) -or
            $SecondAt -gt $Elapsed -or $SecondAt -lt $State.LiveAt + 1) { return 'invalid second gate' }
        $State.Second=[double]$SecondAt
        $State.Due=[math]::Min([double]$State.Due,$State.Second+15.0)
        $State.Phase='SecondStart'
        if ($Elapsed -ge $State.Due) { return 'timeout SecondStart' }
    }

    $records=($State.Pending+$Chunk).Split("`n")
    $State.Pending=$records[-1]
    if ($State.Pending.Length -gt 65536) { return 'unterminated log record' }
    for ($i=0; $i -lt $records.Length-1; $i++) {
        $line=$records[$i].TrimEnd("`r")
        if ($line -match 'Replay restarted') { return 'unexpected wrap' }
        if ($line -match 'OutOfMemoryException|DataUpdate.*exception|Property snapshot\b|rolling automation|finish_latch|Starting SimHub v|Initializing LaunchPlugin.LalaLaunch plugin|Final Exit|\] ERROR -') {
            return 'unexpected activity'
        }
        if ($State.Phase -eq 'Idle' -and $line -match 'Replay mode|Recording started|\[LalaDevTools\]') {
            return 'unexpected idle activity'
        }
        if ($line -notmatch 'Replay mode') { continue }
        if ($line -cnotmatch '^\[(\d{4}-\d\d-\d\d \d\d:\d\d:\d\d,\d{3})\] INFO - Replay mode : (Replay|Live)$') {
            return 'invalid mode record'
        }
        $kind=$Matches[2]
        $stamp=[datetime]::ParseExact($Matches[1],'yyyy-MM-dd HH:mm:ss,fff',[cultureinfo]::InvariantCulture).ToUniversalTime()
        $age=($NowUtc-$stamp).TotalSeconds
        if ($stamp -le $State.Last -or $age -lt -0.01 -or $age -gt 2) { return 'stale native event' }
        $State.Last=$stamp
        # Charge delivery delay against each deadline. Neither wall-clock changes nor batching buy time.
        $at=[math]::Min([double]$Elapsed,($stamp-$State.Arm).TotalSeconds)
        $at=[math]::Min([double]$at,$Elapsed-[math]::Max(0.0,$age))
        if ($at -ge $State.Due -or $Elapsed -ge $State.Due) { return "late $kind" }
        switch ("$($State.Phase)/$kind") {
            'FirstStart/Replay' {
                $State.Phase='FirstRun'
                $State.Due=[math]::Min(40.0,$at+25.0)
            }
            'FirstRun/Live' {
                if ($State.Profile -eq 'single') {
                    $State.Phase='Settling'
                    $State.SettledAt=$Elapsed+5.0
                    $State.Due=$State.Limit
                    break
                }
                $State.Phase='Between'
                $State.LiveAt=$at
                $State.Due=$at+35.0
            }
            'SecondStart/Replay' {
                if ($at -le $State.Second) { return 'second replay predates gate' }
                $State.Phase='SecondRun'
                $State.Due=[math]::Min($State.Second+40.0,$at+25.0)
            }
            'SecondRun/Live' {
                $State.Phase='Settling'
                $State.SettledAt=$Elapsed+5.0
                $State.Due=120.0
            }
            default { return "unexpected $kind in $($State.Phase)" }
        }
        $State.Journal.Add("$kind|$($stamp.ToString('o'))")
    }
    if ($State.Phase -eq 'Idle' -and $null -ne $State.SettledAt -and !$State.Pending) { return 'campaign complete' }
    if ($State.Phase -eq 'Settling' -and $Elapsed -ge $State.SettledAt) {
        if ($State.Pending.Length) { return 'incomplete final record' }
        return 'campaign complete'
    }
}

function Test-PairJournals($Primary,$Reserve) {
    if ($Primary.Count -ne 2 -or $Reserve.Count -ne 2 -or
        $Primary[0] -cnotmatch '^Replay\|' -or $Primary[1] -cnotmatch '^Live\|' -or
        $Primary[0] -cne $Reserve[0] -or $Primary[1] -cne $Reserve[1]) { throw 'Require two matching first-cycle journals' }
}

function Get-PairChunk($Stream,$Buffer) {
    if ($Stream.Length -lt $Stream.Position) { throw 'log truncated' }
    $count=$Stream.Read($Buffer,0,$Buffer.Length)
    [Text.Encoding]::UTF8.GetString($Buffer,0,$count)
}

function Invoke-PairClose($Target,$Plan,$Worker,$Reason,$ClosureTicks=$null) {
    if ($Worker -eq 'reserve' -and $Reason -eq 'campaign complete') { [void]$Target.WaitForExit(12000) }
    for ($i=0;$i -lt 2 -and !$Target.HasExited;$i++) {
        $Target.Refresh()
        # The other worker can complete the close between the loop test and Refresh.
        if ($Target.HasExited) { return $Reason }
        if (Test-PairBinding $Target $Plan) {
            if ($Target.HasExited) { return $Reason }
            return 'host changed'
        }
        if ($null -ne $ClosureTicks) { $ClosureTicks[$i]=[Diagnostics.Stopwatch]::GetTimestamp() }
        [void]$Target.CloseMainWindow()
        [void]$Target.WaitForExit(10000)
    }
    return $Reason
}
