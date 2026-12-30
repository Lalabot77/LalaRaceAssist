# Isolated 002H derivative of the supervised worker in ../Snapshot/ReplayGuard.ps1.
# PowerShell 7. No Snapshot events, no commands to the plugin, no automatic playback.
[CmdletBinding(DefaultParameterSetName='Arm')]
param(
    [Parameter(Mandatory,ParameterSetName='Arm')][int]$HostId,
    [Parameter(Mandatory)][string]$Evidence,
    [Parameter(ParameterSetName='Arm')][ValidateSet('single','pair','idle')][string]$ControllerProfile,
    [Parameter(ParameterSetName='Arm')][hashtable]$Startup,
    [Parameter(Mandatory,ParameterSetName='Gate')][switch]$AllowSecond,
    [Parameter(Mandatory,ParameterSetName='Monitor')][ValidateSet('primary','reserve')][string]$Worker
)
$entryTick=[Diagnostics.Stopwatch]::GetTimestamp()
$ErrorActionPreference='Stop'
. "$PSScriptRoot/PairState.ps1"
. "$PSScriptRoot/Forwarding.ps1"
$install=Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'SimHub'
$exe=Join-Path $install 'SimHubWPF.exe'
$log=Join-Path $install 'Logs\SimHub.txt'
$hz=[Diagnostics.Stopwatch]::Frequency
$loadedTick=[Diagnostics.Stopwatch]::GetTimestamp()
$useProtection=$true
$life=$null

if ($PSCmdlet.ParameterSetName -eq 'Arm') {
    $target=Get-Process -Id $HostId
    if ($target.Path -ne $exe -or !$target.Responding -or !$target.MainWindowHandle.ToInt64() -or
        @(Get-Process SimHubWPF).Count -ne 1 -or (Get-Process iRacingSim* -ErrorAction SilentlyContinue)) {
        throw 'Require the original idle host and no simulator'
    }
    if ((Get-Content -Raw "$install\PluginsData\GlobalSimhubSettings.json"|ConvertFrom-Json).CloseInTray -ne $false) {
        throw 'Require normal host exit'
    }
    if (Test-Path -LiteralPath $Evidence) { throw 'Require fresh private evidence directory' }
    $Evidence=(New-Item -ItemType Directory -Path $Evidence).FullName
    if ($ControllerProfile) { Initialize-WindowsExchange }
    $origin=[Diagnostics.Stopwatch]::GetTimestamp()
    $utc=[datetime]::UtcNow
    $plan=@{HostId=$HostId; Started="$($target.StartTime.ToUniversalTime().Ticks)"; Path=$exe
        Window=$target.MainWindowHandle.ToInt64(); Offset=(Get-Item $log).Length
        Origin="$origin"; UtcTicks="$($utc.Ticks)"; Seconds=120}
    if ($ControllerProfile) {
        $plan.Profile=$ControllerProfile
        if ($ControllerProfile -in 'single','idle') { $plan.Seconds=90 }
        if ($ControllerProfile -eq 'idle') {
            if (!$Startup.space.IdleOnly -or !$Startup.offer.idleCampaign) { throw 'Idle inhibit missing' }
            $plan.Instance=$Startup.instance
            $plan.Offer=$Startup.offer.offer
            $plan.Expires=$Startup.offer.expires
        }
        $plan.Controller=$PID
        $plan.Created=(Get-Process -Id $PID).StartTime.ToUniversalTime().Ticks
        $plan.LogStart=(Get-Item $log).CreationTimeUtc.Ticks
        $run=Split-Path $Evidence
        if ($useProtection) {
            $owner=Read-ForwardFile "$run/ownership.json"|ConvertFrom-Json
            if ($owner.controller -ne $PID -or $owner.hostId -ne $HostId -or
                $owner.campaign -cne [IO.Path]::GetFileName($run)) { throw 'Ownership binding' }
            $plan.Space=$owner.key
            $plan.Witness=$owner.witness
            $plan.WitnessBorn=$owner.witnessBorn
        }
        [IO.File]::WriteAllText("$run/pulse","$origin")
    }
    [IO.File]::WriteAllText("$Evidence/plan.tmp",($plan|ConvertTo-Json))
    [IO.File]::Move("$Evidence/plan.tmp","$Evidence/plan.json")
    # Publish into caller-owned storage immediately. A throw from Arm cannot
    # erase processes created before a peer failed. Never reacquire by PID.
    if (!$Startup) { $Startup=@{} }
    if ($Startup.guardStart) { throw 'Guard startup already attempted' }
    $children=[Collections.Generic.List[Diagnostics.Process]]::new(2)
    $Startup.children=$children
    $Startup.guardPins=@{}
    $armLog=@{origin=$origin;frequency=$hz;controller=$PID;entered=$entryTick;loaded=$loadedTick
        utc=$utc.Ticks;workers=@{}}
    $Startup.guardStart=$armLog
    try {
        foreach ($name in 'primary','reserve') {
            $arguments=@('-NoProfile','-File',('"{0}"' -f $PSCommandPath),'-Evidence',('"{0}"' -f $Evidence),'-Worker',$name)
            $launch=@{requested=[Diagnostics.Stopwatch]::GetTimestamp()}
            $armLog.workers[$name]=$launch
            $child=Start-Process -FilePath (Get-Process -Id $PID).Path -ArgumentList $arguments -WindowStyle Hidden -PassThru -RedirectStandardError "$Evidence/$name.err"
            $children.Add($child)
            $launch.returned=[Diagnostics.Stopwatch]::GetTimestamp()
            $launch.id=$child.Id
            $pin=$child.SafeHandle
            $Startup.guardPins[$name]=$pin
            $launch.born=$child.StartTime.ToUniversalTime().Ticks
            $launch.pinned=[Diagnostics.Stopwatch]::GetTimestamp()
            if (!$launch.born -or $pin.IsInvalid -or $pin.IsClosed) { throw "Worker pin unavailable $name" }
            Write-GuardStartup $Evidence "$name.creation" $launch
        }
        # The controlled journal starts with a binding sample. Require the
        # same two subsequent monitoring passes as before to acknowledge.
        $requiredRows=if ($ControllerProfile) { 3 } else { 2 }
        for ($i=0; $i -lt 65; $i++) {
            Start-Sleep -Milliseconds 100
            if ($children[0].HasExited -or $children[1].HasExited -or $target.HasExited) { throw 'Guard startup failed. Do not play.' }
            if ($ControllerProfile -and $i % 8 -eq 0) {
                [IO.File]::WriteAllText("$run/pulse.tmp","$([Diagnostics.Stopwatch]::GetTimestamp())")
                [WindowsExchange]::PublishPulse("$run/pulse.tmp","$run/pulse")
            }
            $ok=0
            foreach($name in 'primary','reserve') {
                if ((Test-Path "$Evidence/$name.ready") -and (Test-Path "$Evidence/$name.csv") -and
                    @(Get-Content "$Evidence/$name.csv").Count -ge $requiredRows -and !(Test-Path "$Evidence/$name.result") -and
                    !(Get-Item "$Evidence/$name.err").Length) {
                        if (!$armLog.workers[$name].observed) {
                            $armLog.workers[$name].observed=[Diagnostics.Stopwatch]::GetTimestamp()
                        }
                        $ok++
                    }
            }
            if ($ok -eq 2) {
                $armLog.acknowledged=[Diagnostics.Stopwatch]::GetTimestamp()
                if ($ControllerProfile) { return $children }
                "Armed host $HostId for 120 seconds at $($utc.ToString('o')). Guard PIDs $($children.Id -join ', ')"
                return
            }
        }
        throw 'Two growing monitors not established. Do not play.'
    } catch {
        $armLog.failed=[Diagnostics.Stopwatch]::GetTimestamp()
        $armLog.error=Get-ForwardFault $_
        throw
    } finally {
        try { Write-GuardStartup $Evidence controller $armLog }
        catch {
            $armLog.recordError=Get-ForwardFault $_
            if (!$armLog.error) { throw }
        }
    }
}

$boot=[hashtable]::Synchronized(@{entry=$entryTick;loaded=$loadedTick;pid=$PID;role=$Worker;frequency=$hz})
try {
    $plan=Get-Content -Raw "$Evidence/plan.json"|ConvertFrom-Json
    $boot.origin=[long]$plan.Origin
    $boot.born=[Diagnostics.Process]::GetCurrentProcess().StartTime.ToUniversalTime().Ticks
    $controlled=$null -ne $plan.Profile
    $profileName=if ($controlled) { $plan.Profile } else { 'pair' }
    $limit=if ($profileName -cin 'single','idle') { 90 } else { 120 }
    if ($plan.Path -ne $exe -or $plan.Seconds -ne $limit -or $profileName -cnotin 'single','pair','idle') { throw 'Unexpected plan' }
    $target=Get-Process -Id $plan.HostId
    if (Test-PairBinding $target $plan) { throw 'Wrong host' }
    $origin=[long]$plan.Origin
    $gate="$Evidence/second.tick"
    $boot.bound=[Diagnostics.Stopwatch]::GetTimestamp()
} catch {
    if ($Worker) {
        $boot.error=Get-ForwardFault $_
        try { Write-GuardStartup $Evidence $Worker $boot } catch { Write-Warning 'Startup evidence unavailable' }
    }
    throw
}
if ($AllowSecond) {
    if ($profileName -ceq 'idle') { throw 'Idle replay inhibited' }
    # This is a guard boundary only. It does not arm the SDK or start a replay.
    if (!$target.Responding -or (Get-Process iRacingSim* -ErrorAction SilentlyContinue)) { throw 'Unsafe host' }
    Test-PairJournals @(Get-Content "$Evidence/primary.events") @(Get-Content "$Evidence/reserve.events")
    foreach ($name in 'primary','reserve') {
        $tokens=(Get-Content "$Evidence/$name.ready").Split(' ')
        if ($tokens[1] -ne $plan.HostId -or $tokens[2] -ne $plan.Started -or
            $tokens[3] -ne $plan.Offset -or !(Get-Process -Id $tokens[0]) -or
            (Get-Item "$Evidence/$name.err").Length -or (Test-Path "$Evidence/$name.result") -or
            ([datetime]::UtcNow-(Get-Item "$Evidence/$name.csv").LastWriteTimeUtc).TotalSeconds -ge 3) {
            throw 'Unhealthy guard'
        }
    }
    $tick=[Diagnostics.Stopwatch]::GetTimestamp()
    if ($controlled -and $useProtection) {
        . "$PSScriptRoot/Controller/Lifecycle.ps1"
        $gateSpace=[CampaignSpace]::new($plan.Space,$false,$false)
        if ($gateSpace.Counts(1)[1] -or $gateSpace.Counts(1)[0] -ne 1 -or !$gateSpace.Birth(1)) { throw 'First child unresolved' }
        $gateSpace.Begin($origin+$limit*$hz)
    }
    try {
        [io.file]::WriteAllText("$gate.tmp","$tick")
        if ($gateSpace -and $gateSpace.Stopped) { throw 'Second gate withdrawn' }
        [io.file]::Move("$gate.tmp",$gate)
    } finally { if ($gateSpace) { $gateSpace.End(); $gateSpace.Dispose() } }
    for ($i=0;$i -lt 15;$i++) {
        Start-Sleep -Milliseconds 100
        if ($target.HasExited -or (Test-Path "$Evidence/primary.result") -or (Test-Path "$Evidence/reserve.result")) { break }
        if ((Test-Path "$Evidence/primary.second") -and (Test-Path "$Evidence/reserve.second")) {
            $due=[math]::Min([double](Get-Content "$Evidence/primary.second"),[double](Get-Content "$Evidence/reserve.second"))
            $remaining=$due-([Diagnostics.Stopwatch]::GetTimestamp()-$origin)/$hz
            if ($remaining -lt 4) { break }
            "Second gate ready. Remaining seconds $remaining"
            return
        }
    }
    throw 'No safe second start. Do not play.'
}

$peer=if ($Worker -eq 'primary') { 'reserve' } else { 'primary' }
$reason='monitor error'
# Controlled workers buffer poll evidence in memory until normal close handling.
$trace=$null
if ($controlled) {
    $trace=[Collections.Generic.List[string]]::new(4096)
    $trace.Add("binding,$PID,$($plan.HostId),$($plan.Started),$origin,$hz,$([datetime]::UtcNow.Ticks)")
    $traceLost=$false
    $closureTicks=[long[]]::new(2)
}
$stream=$null
try {
    $arm=[datetime]::new([long]$plan.UtcTicks,[DateTimeKind]::Utc)
    $state=New-PairState $arm $profileName
    $run=Split-Path $Evidence
    if ($controlled) {
        if ((Read-ForwardFile "$Evidence/plan.json"|ConvertFrom-Json).Origin -ne $plan.Origin) {
            throw 'Guard origin changed'
        }
        if ($useProtection) {
            . "$PSScriptRoot/Controller/Lifecycle.ps1"
            $space=[CampaignSpace]::new($plan.Space,$false,$false)
            $life=New-ProtectionState $space $plan $target $Evidence $Worker
            if ($space.IdleOnly -ne ($profileName -ceq 'idle')) { throw 'Profile intent mismatch' }
            if ($space.IdleOnly) {
                . "$PSScriptRoot/Controller/Campaign.ps1"
                $assessment=New-IdleObserver $run $plan $target $space $Worker
            }
            if (!$space.Contains(-1,[Diagnostics.Process]::GetCurrentProcess())) { throw 'Worker outside campaign' }
            $witness=Get-Process -Id $plan.Witness
            if ($witness.StartTime.ToUniversalTime().Ticks -ne $plan.WitnessBorn -or $space.Contains(-1,$witness)) { throw 'Witness binding' }
        }
        $boot.protection=[Diagnostics.Stopwatch]::GetTimestamp()
        Initialize-WindowsExchange
        $boot.exchange=[Diagnostics.Stopwatch]::GetTimestamp()
        $controller=Get-Process -Id $plan.Controller
        if ($life -and !$space.Contains(-1,$controller)) { throw 'Controller outside campaign' }
        if ($controller.StartTime.ToUniversalTime().Ticks -ne $plan.Created) { throw 'Controller replaced' }
        if ($target.SessionId -ne $controller.SessionId) { throw 'Wrong host session' }
        $watch=@{run=$run;session=$controller.SessionId;hz=$hz;probe=New-ForwardProbe $boot
            worker=$Worker;original=$target;journal=[Collections.Generic.List[object]]::new(3)}
        if ($life) { $watch.space=$space }
        $peerProcess=$null
    }
    $boot.providerReady=[Diagnostics.Stopwatch]::GetTimestamp()
    $stream=[IO.File]::Open($log,'Open','Read','ReadWrite')
    $stream.Position=$plan.Offset
    $buffer=[byte[]]::new(65536)
    $ready="$PID $($plan.HostId) $($plan.Started) $($plan.Offset)"
    if ($controlled) { $ready+=" $((Get-Process -Id $PID).StartTime.ToUniversalTime().Ticks) $origin $profileName" }
    $boot.publishing=[Diagnostics.Stopwatch]::GetTimestamp()
    [IO.File]::WriteAllText("$Evidence/$Worker.ready.tmp",$ready)
    if ($controlled) {
        # No peer may see ready before the journal exists. Never recreate
        # or overwrite an existing journal to satisfy the first peer check.
        $sample="$([datetime]::UtcNow.ToString('o')),$($target.PrivateMemorySize64),$($target.WorkingSet64)"
        [IO.File]::WriteAllText("$Evidence/$Worker.csv.tmp",$sample+[Environment]::NewLine)
        [IO.File]::Move("$Evidence/$Worker.csv.tmp","$Evidence/$Worker.csv")
        $boot.journal=[Diagnostics.Stopwatch]::GetTimestamp()
    }
    [IO.File]::Move("$Evidence/$Worker.ready.tmp","$Evidence/$Worker.ready")
    $boot.ready=[Diagnostics.Stopwatch]::GetTimestamp()
    $extraSince=0
    $next=0
    $healthy=$true
    while ($true) {
        $target.Refresh()
        if ($controlled -and $controller.HasExited) { $reason='controller exited'; break }
        $invalid=Test-PairBinding $target $plan
        if ($invalid) { $reason=$invalid; break }
        if ($controlled) {
            if ($life) {
                if ([CampaignSpace]::SimulatorPresent()) {
                    foreach ($n in 0,1,2) { $space.Refuse($n) }
                    $reason='live simulator'
                    break
                }
                if ($space.Failed) { $reason='campaign stopped'; break }
                if ($witness.HasExited) { $reason='witness lost'; break }
                Update-ProtectionCensus $life
                if ($life.fault) { $reason=$life.fault; break }
            }
            if ([IO.File]::Exists("$run/abort")) { $reason='controller abort'; break }
            $streamPulse=[IO.File]::Open("$run/pulse",'Open','Read','Read,Delete')
            try {
                if ($streamPulse.Length -gt 20) { throw 'Invalid pulse' }
                $pulse=[long][IO.StreamReader]::new($streamPulse).ReadToEnd()
            } finally { $streamPulse.Dispose() }
            $clock=[Diagnostics.Stopwatch]::GetTimestamp()
            if ($pulse -lt $origin -or $pulse -gt $clock -or $clock-$pulse -ge 5*$hz) { $reason='controller silent'; break }
            if ((Get-Item $log).CreationTimeUtc.Ticks -ne $plan.LogStart -or
                $target.MainWindowHandle.ToInt64() -ne $plan.Window -or
                (Get-Process iRacingSim* -ErrorAction SilentlyContinue)) { $reason='host context changed'; break }
            # Each worker repeats the census after a pinned exit signal.
            if ($trace) { $prePoll=[Diagnostics.Stopwatch]::GetTimestamp() }
            $others=@(Get-Process SimHubWPF | Where-Object Id -ne $plan.HostId)
            if ($trace) { $postPoll=[Diagnostics.Stopwatch]::GetTimestamp() }
            try {
                $secondTick=if ($null -ne $state.Second) { $origin+[long][math]::Round($state.Second*$hz) } else { $null }
                $predicate=Update-ForwardGuard $watch $plan $others $state.Phase $clock $postPoll $secondTick
            } catch {
                $traceLost=$true
                $predicate='identity-unavailable'
                $pollFailure=Get-ForwardFault $_
            }
            if ($predicate -notin 'clear','pending','verified','exited') {
                $reason='competing process'
                if ($life -and $predicate -in 'identity-unavailable','changed-receipt','receipt-mismatch','os-mismatch','changed-intent','ambiguous-os','replacement') {
                    $life.fault=$predicate
                    if ($watch.slot) { $space.Refuse($watch.slot.ordinal) }
                }
            }
            if ($trace) {
                try {
                    $decision=[Diagnostics.Stopwatch]::GetTimestamp()
                    $slot=$watch.slot
                    $extraSince=if ($others.Count -and $slot) { $slot.since } else { 0 }
                    $elapsedExtra=if ($extraSince) { $clock-$extraSince } else { 0 }
                    $keys=''
                    foreach ($extra in $others) {
                        if ($keys.Length -gt 1024) { $traceLost=$true; break }
                        try { $birth=$extra.StartTime.ToUniversalTime().Ticks } catch { $birth='unknown' }
                        $keys+="$($extra.Id)/$birth "
                    }
                    if ($trace.Count -lt 4096) {
                        $trace.Add("poll,$clock,$prePoll,$postPoll,$decision,$($state.Phase),$($others.Count),$extraSince,$elapsedExtra,$predicate,$keys,$([datetime]::UtcNow.Ticks),$([Diagnostics.Stopwatch]::GetTimestamp()),$($slot.proof),$($slot.verified),$($slot.dispatch),$($slot.exit)")
                    } else { $traceLost=$true }
                } catch { $traceLost=$true }
            }
            if ($reason -eq 'competing process') { break }
            if (!$peerProcess -and [IO.File]::Exists("$Evidence/$peer.ready")) {
                $r=[IO.File]::ReadAllText("$Evidence/$peer.ready").Split(' ')
                $peerProcess=Get-Process -Id $r[0]
                if ($peerProcess.Id -eq $PID -or $peerProcess.StartTime.ToUniversalTime().Ticks -ne $r[4] -or
                    $r[5] -ne "$origin" -or $r[6] -ne $profileName) { $reason='peer changed'; break }
            }
            if (($peerProcess -and $peerProcess.HasExited) -or [IO.File]::Exists("$Evidence/$peer.result") -or
                ($clock-$origin -ge 5*$hz -and (!$peerProcess -or
                ([datetime]::UtcNow-(Get-Item "$Evidence/$peer.csv").LastWriteTimeUtc).TotalSeconds -ge 5))) {
                $reason='peer lost'; break
            }
        }
        $chunk=Get-PairChunk $stream $buffer
        $second=if (Test-Path $gate) { ([long](Get-Content $gate)-$origin)/$hz } else { $null }
        $elapsed=([Diagnostics.Stopwatch]::GetTimestamp()-$origin)/$hz
        if ($elapsed -ge $next) {
            Add-Content "$Evidence/$Worker.csv" "$([datetime]::UtcNow.ToString('o')),$($target.PrivateMemorySize64),$($target.WorkingSet64)"
            $next=$elapsed+1
            if ($elapsed -gt 5) {
                $healthy=([datetime]::UtcNow-(Get-Item "$Evidence/$peer.csv").LastWriteTimeUtc).TotalSeconds -lt 5 -and
                    !(Test-Path "$Evidence/$peer.result") -and !(Get-Item "$Evidence/$peer.err").Length
            }
        }
        $before=$state.Journal.Count
        $opening=$null -eq $state.Second -and $null -ne $second
        $now=[datetime]::UtcNow
        $stop=Update-PairGuard $state $chunk $elapsed $now $healthy $second
        for ($i=$before;$i -lt $state.Journal.Count;$i++) {
            Add-Content "$Evidence/$Worker.events" $state.Journal[$i]
            Add-Content "$Evidence/$Worker.receipts" "$($now.ToString('o')),$elapsed,$($state.Journal[$i])"
        }
        if (!$stop -and $profileName -ceq 'idle') {
            if ($state.Pending -or $stream.Position -ne $stream.Length) { $reason='incomplete native observation'; break }
            if (Update-IdleObserver $assessment) {
                $state.SettledAt=([Diagnostics.Stopwatch]::GetTimestamp()-$origin)/$hz
                $stop='campaign complete'
            }
        }
        if ($stop -eq 'campaign complete' -and $stream.Position -ne $stream.Length) { continue }
        if ($controlled -and $stop -eq 'campaign complete') {
            # Separate receipt times mean the two settling intervals rarely end
            # together. Neither worker may mistake its peer's close for a crash.
            [IO.File]::WriteAllText("$Evidence/$Worker.settled","$elapsed")
            $handoff=[math]::Min([double]$limit,$state.SettledAt+1)
            if ($profileName -ceq 'idle') { $handoff=[math]::Min($handoff,15.0) }
            while (![IO.File]::Exists("$Evidence/$peer.settled")) {
                if ($controller.HasExited -or $peerProcess.HasExited -or [IO.File]::Exists("$run/abort") -or
                    ([Diagnostics.Stopwatch]::GetTimestamp()-$origin)/$hz -ge $handoff) {
                    $stop='peer did not settle'; break
                }
                Start-Sleep -Milliseconds 15
            }
            if (!$stop -and $profileName -ceq 'idle') {
            if ($state.Pending -or $stream.Position -ne $stream.Length) { $reason='incomplete native observation'; break }
            if (Update-IdleObserver $assessment) {
                $state.SettledAt=([Diagnostics.Stopwatch]::GetTimestamp()-$origin)/$hz
                $stop='campaign complete'
            }
        }
        if ($stop -eq 'campaign complete' -and $stream.Position -ne $stream.Length) {
                $tail=Get-PairChunk $stream $buffer
                $elapsed=([Diagnostics.Stopwatch]::GetTimestamp()-$origin)/$hz
                $stop=Update-PairGuard $state $tail $elapsed ([datetime]::UtcNow) $true $second
                if (!$stop -or $stream.Position -ne $stream.Length) { $stop='unexpected late activity' }
            }
        }
        if ($profileName -ceq 'idle' -and $stop -eq 'campaign complete' -and
            ([Diagnostics.Stopwatch]::GetTimestamp()-$origin -ge 15*$hz -or $witness.HasExited -or $controller.HasExited)) {
            $stop='idle completion lost'
        }
        if ($stop) { $reason=$stop; break }
        if ($opening) {
            [io.file]::WriteAllText("$Evidence/$Worker.tmp","$($state.Due)")
            [io.file]::Move("$Evidence/$Worker.tmp","$Evidence/$Worker.second")
        }
        if ($stream.Position -eq $stream.Length) { Start-Sleep -Milliseconds 100 }
    }
} catch {
    $boot.failureTick=[Diagnostics.Stopwatch]::GetTimestamp()
    $boot.fault=Get-ForwardFault $_
    throw
} finally {
    # Normal close only. The manual profile has no campaign job or emergency authority.
    $safe=$false
    try {
        if ($life) {
            $life.slot=$watch.slot
            $terminal=Invoke-ProtectedClose $life $reason
            $safe=$terminal.confirmed
            # Keep this worker and its console stable during the peer's
            # independent root census. Both decisions precede this barrier.
            if ($profileName -ceq 'idle' -and $safe -and $peerProcess) {
                while (![IO.File]::Exists("$Evidence/$peer.lifecycle") -and !$peerProcess.HasExited -and
                    [Diagnostics.Stopwatch]::GetTimestamp() -lt $terminal.deadline) {
                    Start-Sleep -Milliseconds 10
                }
            }
            if ($terminal.class -ne 'A' -and $reason -eq 'campaign complete') { $reason="shutdown $($terminal.class)" }
        } elseif (!$controlled -or !$useProtection) {
            $reason=Invoke-PairClose $target $plan $Worker $reason $closureTicks
            $safe=$target.HasExited
        } else { $reason='protection not established' }
    } catch { $reason="closure fault ($reason) $($_.Exception.Message)" }
    if ($stream) { $stream.Dispose() }
    if ($controlled) {
        # Diagnostic writes are outside both the ready and monitoring paths.
        $boot.closed=[Diagnostics.Stopwatch]::GetTimestamp()
        $boot.reason=$reason
        $boot.safe=$safe
        try { Write-GuardStartup $Evidence $Worker ($boot.Clone()) }
        catch { $traceLost=$true; $reason+=' startup evidence unavailable' }
    }
    if ($trace) {
        try {
            $trace.Add("close,$($closureTicks[0]),$($closureTicks[1])")
            $trace.Add("end,$([Diagnostics.Stopwatch]::GetTimestamp()),$([datetime]::UtcNow.Ticks),$reason,$safe,$traceLost")
            if ($watch.journal.Count -or $pollFailure) {
                $summary=@{events=$watch.journal;fault=$pollFailure;worker=$Worker;reason=$reason;safe=$safe}
                $json=ConvertTo-Json $summary -Depth 6 -Compress -WarningAction Stop
                if ([Text.Encoding]::UTF8.GetByteCount($json) -gt 32768) { throw 'Forward evidence size' }
                [IO.File]::WriteAllText("$Evidence/$Worker.forward.tmp",$json)
                [IO.File]::Move("$Evidence/$Worker.forward.tmp","$Evidence/$Worker.forward.json")
            }
            [IO.File]::WriteAllLines("$Evidence/$Worker.polls",$trace)
        } catch { $traceLost=$true; $reason+=" trace error $($_.Exception.GetBaseException().Message)" }
        if ($traceLost) { $reason+=' incomplete guard evidence' }
    }
    [IO.File]::WriteAllText("$Evidence/$Worker.result.tmp","$([datetime]::UtcNow.ToString('o')) $reason exit=$safe")
    [IO.File]::Move("$Evidence/$Worker.result.tmp","$Evidence/$Worker.result")
    if (!$safe) { throw 'Unresolved process safety. Retain claim and escalate.' }
    if ($trace -and $traceLost) { throw $reason }
}
