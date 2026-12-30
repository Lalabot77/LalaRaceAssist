# WORKFLOW 002IB4. Shared wire format, independent state and OS query in each worker.
# This module never starts a launcher, grants SDK permission or confirms playback.
$forwardImage='B43112A9C31DD578A65D60F03EA73DB538C9460B4F2B26A4E035D99CE546EC14'

function Initialize-WindowsExchange {
    if (!('WindowsExchange' -as [type])) {
        Add-Type -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot/Controller/WindowsExchange.cs.txt")) -Language CSharp -CompilerOptions /langversion:7.3
    }
}

function Get-ProcessMismatch($Extra,$Watch,$Plan,$Ordinal) {
    if ($Extra.SessionId -ne $Watch.session) { return 'unexpected-session' }
    # The PEB may not be populated at first census. Require the kernel image
    # even then, plus the exact job branch for process-backed campaigns.
    $Watch.image='query'
    if ([WindowsExchange]::Image($Extra) -ne $Plan.Path) {
        $Watch.image='mismatch'
        return 'unexpected-image'
    }
    $Watch.image='matched'
    if ($Extra.MainWindowHandle.ToInt64()) { return 'unexpected-window' }
    # Preserve first-negative rejection. Never query the slot after a
    # failed root check or replace the original verdict with a later census.
    if ($Watch.space) {
        if (!$Watch.space.Contains(-1,$Extra)) { $Watch.jobMismatch='root'; return 'outside-job' }
        if (!$Watch.space.Contains($Ordinal,$Extra)) { $Watch.jobMismatch="slot-$Ordinal"; return 'outside-job' }
    }
}

function Get-ForwardArguments($Ordinal) {
    if ($Ordinal -eq 1) { return '-startreplay IRacing 20260616_133857.telemetry' }
    if ($Ordinal -eq 2) { return '-startreplay IRacing 20261005_104221.telemetry' }
    throw 'Unexpected launcher ordinal'
}

function Get-ForwardDigest([string]$Wire) {
    [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($Wire)))
}

function New-ForwardReceipt($Plan,$Permission,$IntentHash,$Dispatch,$Child,$Created,$Session) {
    [ordered]@{
        schema=1;campaign=$Permission.campaignId;ordinal=$Permission.ordinal;request=$Permission.requestId
        intent=$IntentHash;gate=$Permission.gate;gateTick=$Permission.gateTick;profile=$Plan.Profile
        controller=$Plan.Controller;controllerBorn=$Plan.Created;host=$Plan.HostId;hostBorn=[long]$Plan.Started
        child=$Child;childBorn=$Created;image=$Plan.Path;sha256=$forwardImage;session=$Session
        arguments=Get-ForwardArguments $Permission.ordinal;dispatch=$Dispatch.tick;utc=$Dispatch.utc
    } | ConvertTo-Json -Compress
}

function Read-ForwardFile($Path) {
    $file=[IO.File]::Open($Path,'Open','Read','Read')
    try {
        if (!$file.Length -or $file.Length -gt 8192) { throw 'Invalid forwarding record size' }
        $bytes=[byte[]]::new($file.Length)
        $file.ReadExactly($bytes,0,$bytes.Length)
        [Text.UTF8Encoding]::new($false,$true).GetString($bytes)
    } finally { $file.Dispose() }
}

function Get-ForwardIntent($Run,$Plan,$Ordinal,$Gate,$Hz) {
    $campaign=[IO.Path]::GetFileName($Run)
    $slots=[IO.Directory]::GetDirectories($Run,"0$Ordinal-*")
    if ($slots.Length -ne 1) { throw 'unexpected slot' }
    $slot=$slots[0]
    $request=Read-ForwardFile "$slot/request.json"
    $intent=Read-ForwardFile "$slot/start-intent.json"
    $p=$request|ConvertFrom-Json
    $tick=[long]($intent|ConvertFrom-Json).tick
    $digest=Get-ForwardDigest $request
    $label=if ($Ordinal -eq 1) { 'A' } else { 'B' }
    if ($intent -cne ('{"binding":'+$request+',"digest":"'+$digest+'","tick":'+$tick+'}') -or
        $p.campaignId -cne $campaign -or $p.requestId -cne [IO.Path]::GetFileName($slot).Substring(3) -or
        $p.ordinal -ne $Ordinal -or $p.profile -cne $Plan.Profile -or $p.operation -cne 'returnLiveOnce' -or
        $p.hostId -ne $Plan.HostId -or $p.hostStart -ne [long]$Plan.Started -or $p.frequency -ne $Hz -or
        $p.gate -cne $label -or $p.gateTick -ne $Gate -or $p.entryUntil -ne $Gate+15*$Hz -or
        $p.issued -lt $Gate -or $tick -lt $p.issued -or $tick -ge $p.entryUntil -or
        "-startreplay $($p.reader) $($p.expected.file)" -cne (Get-ForwardArguments $Ordinal)) {
        throw 'invalid intent'
    }
    @{request=$request;intent=$intent;permission=$p;tick=$tick;hash=Get-ForwardDigest $intent;slot=$slot}
}

# Slow CIM and file hashing never run on the monitoring thread. One local
# runspace per worker, one query per observed slot, no shared verdict.
function Write-GuardStartup($Folder,$Role,$Data) {
    $text=ConvertTo-Json -InputObject $Data -Depth 7 -Compress -WarningAction Stop
    if ([Text.Encoding]::UTF8.GetByteCount($text) -gt 16384) { throw 'Guard startup record exceeds budget' }
    $file="$Folder/$Role.startup"
    [IO.File]::WriteAllText("$file.tmp",$text)
    [IO.File]::Move("$file.tmp","$file.json")
}

function New-ForwardProbe($Timing) {
    Initialize-WindowsExchange
    if (!$Timing) { $Timing=[hashtable]::Synchronized(@{}) }
    $Timing.providerStart=[Diagnostics.Stopwatch]::GetTimestamp()
    $probe=[PowerShell]::Create()
    $Timing.runspaceCreate=[Diagnostics.Stopwatch]::GetTimestamp()
    [void]$probe.AddScript('. $args[0]').AddArgument("$PSScriptRoot/Forwarding.ps1").Invoke()
    $probe.Commands.Clear()
    $Timing.runspaceLoaded=[Diagnostics.Stopwatch]::GetTimestamp()
    # Warm local serialization, hashing and the CIM provider before readiness.
    # No target process evidence is carried across to the actual query.
    $self=[Diagnostics.Process]::GetCurrentProcess()
    $warm=Start-ForwardProbe $probe $self.Id $self.StartTime.ToUniversalTime().Ticks $null $Timing
    $Timing.submitted=[Diagnostics.Stopwatch]::GetTimestamp()
    [void](Get-ForwardDigest (New-ForwardReceipt @{} @{ordinal=1} '' @{} 0 0 0))
    # Same wait at the original site. Neither instrumentation nor a later
    # completion provides a second opportunity to become ready.
    $Timing.waitStart=[Diagnostics.Stopwatch]::GetTimestamp()
    $signalled=$warm.AsyncWaitHandle.WaitOne(1800)
    $Timing.waitEnd=[Diagnostics.Stopwatch]::GetTimestamp()
    $Timing.signalled=$signalled
    if (!$signalled) {
        # Record the last completed stage at the failed wait. In-flight
        # operations can still unwind during protective closure.
        $cut=$Timing.Clone()
        $Timing.atTimeout='submitted'
        foreach ($stage in 'scheduled','lookup','found','handle','key','cim','parent','identity','image','hashed','finished') {
            if ($cut[$stage] -and $cut[$stage] -le $cut.waitEnd) { $Timing.atTimeout=$stage }
        }
        throw 'Worker identity provider unavailable'
    }
    $sample=$probe.EndInvoke($warm)
    $Timing.collected=[Diagnostics.Stopwatch]::GetTimestamp()
    if ($sample.Count -ne 1 -or $sample[0].id -ne $PID -or !$sample[0].hash -or
        $sample[0].born -ne $self.StartTime.ToUniversalTime().Ticks -or
        [math]::Abs($sample[0].cimBorn-$sample[0].born) -ge 10 -or
        $sample[0].session -ne $self.SessionId -or !$sample[0].parent -or
        !$sample[0].parentBorn -or $sample[0].parentBorn -gt $sample[0].born -or
        !$sample[0].command) { throw 'Worker identity probe failed' }
    $Timing.self=@{id=$self.Id;born=$sample[0].born;parent=$sample[0].parent
        parentBorn=$sample[0].parentBorn;session=$sample[0].session;imageHash=$sample[0].hash}
    $probe
}
function Start-ForwardProbe($Probe,$Child,$Born,$Binding=$null,$Timing=$null) {
    $Probe.Commands.Clear()
    $Probe.Streams.Error.Clear()
    [void]$Probe.AddScript({
        param($child,$born,$binding,$timing)
        if ($timing) { $timing.scheduled=[Diagnostics.Stopwatch]::GetTimestamp() }
        $ErrorActionPreference='Stop'
        if ($binding) {
            $context=Get-ForwardIntent $binding.run $binding.plan $binding.ordinal $binding.gate $binding.hz
            $claim=Read-ForwardFile "$($binding.run)/claim.json"|ConvertFrom-Json
            if ($claim.pid -ne $binding.plan.Controller -or $claim.hostId -ne $binding.plan.HostId -or
                $claim.campaignId -cne $context.permission.campaignId -or
                (($binding.ordinal -eq 1) -ne ($claim.requestId -ceq $context.permission.requestId))) {
                throw 'Invalid controller claim'
            }
        }
        $p=$parent=$null
        try {
            if ($timing) { $timing.lookup=[Diagnostics.Stopwatch]::GetTimestamp() }
            $p=[Diagnostics.Process]::GetProcessById($child)
            if ($timing) { $timing.found=[Diagnostics.Stopwatch]::GetTimestamp() }
            [void]$p.Handle
            if ($timing) { $timing.handle=[Diagnostics.Stopwatch]::GetTimestamp() }
            if ($timing) {
                # The self-test knows its exact Win32_Process key. Keep the
                # launcher's existing filter and independent proof unchanged.
                $instance=New-CimInstance -ClassName Win32_Process -Property @{Handle=[string]$child} -Key Handle -ClientOnly
                $timing.key=[Diagnostics.Stopwatch]::GetTimestamp()
                $row=Get-CimInstance -InputObject $instance -OperationTimeoutSec 2
                if ($row.ProcessId -ne $child) { throw 'Worker CIM identity mismatch' }
            } else {
                $row=Get-CimInstance Win32_Process -Filter "ProcessId=$child" -OperationTimeoutSec 2
            }
            if ($timing) { $timing.cim=[Diagnostics.Stopwatch]::GetTimestamp() }
            if (!$row -or $p.HasExited) { return }
            $parent=[Diagnostics.Process]::GetProcessById($row.ParentProcessId)
            if ($timing) { $timing.parent=[Diagnostics.Stopwatch]::GetTimestamp() }
            $evidence=@{id=$p.Id;born=$p.StartTime.ToUniversalTime().Ticks
                cimBorn=$row.CreationDate.ToUniversalTime().Ticks;path=$row.ExecutablePath
                session=$row.SessionId;command=$row.CommandLine;parent=$parent.Id
                parentBorn=$parent.StartTime.ToUniversalTime().Ticks}
            if ($timing) { $timing.identity=[Diagnostics.Stopwatch]::GetTimestamp() }
            if ($evidence.born -eq $born -and $evidence.path -eq [WindowsExchange]::Image($p)) {
                if ($timing) { $timing.image=[Diagnostics.Stopwatch]::GetTimestamp() }
                $evidence.hash=(Get-FileHash -LiteralPath $evidence.path).Hash
                if ($timing) { $timing.hashed=[Diagnostics.Stopwatch]::GetTimestamp() }
            }
            if ($binding) { $evidence.context=$context }
            if (!$p.HasExited) { $evidence }
        } catch {
            if ($timing) { $timing.error=Get-ForwardFault $_ }
            throw
        } finally {
            if ($parent) { $parent.Dispose() }
            if ($p) { $p.Dispose() }
            if ($timing) { $timing.finished=[Diagnostics.Stopwatch]::GetTimestamp() }
        }
    }).AddArgument($Child).AddArgument($Born).AddArgument($Binding).AddArgument($Timing)
    if ($Timing) { $Timing.submit=[Diagnostics.Stopwatch]::GetTimestamp() }
    $Probe.BeginInvoke()
}

function Test-ForwardProof($Proof,$Plan,$Slot,$Session) {
    if (!$Proof) { return 'pending' }
    if ($Proof.id -ne $Slot.id -or $Proof.born -ne $Slot.born -or
        [math]::Abs($Proof.cimBorn-$Slot.born) -ge 10 -or
        $Proof.parent -ne $Plan.Controller -or $Proof.parentBorn -ne $Plan.Created -or
        $Proof.session -ne $Session -or $Proof.path -ne $Plan.Path -or
        $Proof.command -cne ('"'+$Plan.Path+'" '+(Get-ForwardArguments $Slot.ordinal)) -or
        $Proof.hash -cne $forwardImage) { return 'os-mismatch' }
    'matched'
}

function Test-ForwardReceipt($Text,$Plan,$Slot,$Session,$Now,$Hz) {
    $record=$Text|ConvertFrom-Json
    $dispatch=@{tick=[long]$record.dispatch;utc=[long]$record.utc}
    $expected=New-ForwardReceipt $Plan $Slot.context.permission $Slot.context.hash $dispatch $Slot.id $Slot.born $Session
    if ($Text -cne $expected -or $dispatch.tick -lt $Slot.context.tick -or $dispatch.tick -gt $Slot.firstEnd -or
        $dispatch.tick -gt $Now -or $dispatch.tick+4*$Hz -ge $Slot.context.permission.entryUntil -or
        $dispatch.utc -gt $Slot.born -or $dispatch.utc -lt $Slot.context.permission.utc -or
        [math]::Abs(($dispatch.utc-[long]$Plan.UtcTicks)/1e7-($dispatch.tick-[long]$Plan.Origin)/$Hz) -gt 0.1) {
        return 'receipt-mismatch'
    }
    $Slot.utc=$dispatch.utc
    $Slot.dispatch=$dispatch.tick
    $Slot.receipt=$Text
    'bound'
}

# Equality fails. First sight and dispatch are immutable, distinct clocks.
function Get-ForwardDecision($Slot,$Now,$Hz) {
    if ($Slot.retired) { return 'retired' }
    if ($Slot.dispatch -and $Now-$Slot.dispatch -ge 2*$Hz) { return 'dispatch-ceiling' }
    if (!$Slot.verified) {
        if ($Now-$Slot.since -ge $Hz) { return 'unresolved-timeout' }
        if (!$Slot.receipt -or $Slot.proof -ne 'matched') { return 'pending' }
        $Slot.verified=$Now
    }
    'verified'
}

# The pinned process is the worker's original handle, never opened by PID here.
# Only actual OS exit strictly before the applicable bound can retire a slot.
function Test-ForwardExitTime($Slot,$Stamp) {
    $limit=if ($Slot.verified) { $Slot.utc+20000000L } else { $Slot.firstUtc+10000000L }
    if (!$Stamp -or $Stamp -le $Slot.born -or $Stamp -gt [datetime]::UtcNow.Ticks -or $Stamp -ge $limit) {
        return 'late-or-unknown-exit'
    }
}

function Confirm-ForwardExit($Watch,$Plan) {
    $slot=$Watch.slot
    $p=$slot.process
    $Watch.signal='unavailable'
    if (!$slot.pin -or $slot.pin.IsInvalid -or $slot.pin.IsClosed -or
        ![object]::ReferenceEquals($slot.pin,$p.SafeHandle) -or $p.Id -ne $slot.id -or
        $p.StartTime.ToUniversalTime().Ticks -ne $slot.born) { return 'identity-unavailable' }
    if (!$p.WaitForExit(0)) {
        $Watch.signal='running'
        if ($Watch.imageError) { return 'identity-unavailable' }
        return 'lost-child'
    }
    $Watch.signal='signalled'
    $slot.exit=$p.ExitTime.ToUniversalTime().Ticks
    $invalid=Test-ForwardExitTime $slot $slot.exit
    if ($invalid) { return $invalid }
    if ($slot.verified -and ($slot.proof -ne 'matched' -or !$slot.context -or !$slot.receipt -or
        $slot.receipt -cne $slot.wire -or !$slot.dispatch -or !$slot.utc)) { return 'identity-unavailable' }
    if ($slot.wire -and (Read-ForwardFile $slot.path) -cne $slot.wire) { return 'changed-receipt' }
    $context=$slot.context
    if ($context -and ((Read-ForwardFile "$($context.slot)/request.json") -cne $context.request -or
        (Read-ForwardFile "$($context.slot)/start-intent.json") -cne $context.intent)) { return 'changed-intent' }

    # Repeat the name census AFTER the signal. Even a survivor bearing the old
    # PID is a refusal. The file-backed host double has no real host process.
    $Watch.fresh='unavailable'
    $rows=[Diagnostics.Process]::GetProcessesByName([IO.Path]::GetFileNameWithoutExtension($Plan.Path))
    try {
        $found=$false
        $extra=0
        foreach ($row in $rows) {
            if ($row.Id -ne $Plan.HostId) { $extra++; continue }
            if ($found -or $row.StartTime.ToUniversalTime().Ticks -ne [long]$Plan.Started) {
                $Watch.fresh='host-replaced'
                return 'replacement'
            }
            $found=$true
        }
        $Watch.fresh="host=$found extra=$extra"
        if ($extra -gt 1) { return 'multiple' }
        if ($extra) { return 'replacement' }
        $s=$Watch.space
        if ($s) {
            $n=$s.Counts($slot.ordinal)
            if (!$found -or !$s.Bound($Watch.original,0,[long]$Plan.Started,$Plan.Path) -or
                $s.Id($slot.ordinal) -ne $slot.id -or $s.Birth($slot.ordinal) -ne $slot.born -or
                $n[0] -ne 1 -or $n[1] -ne 0 -or $s.Members($slot.ordinal).Length) {
                return 'identity-unavailable'
            }
        }
    } finally { foreach ($row in $rows) { $row.Dispose() } }
    $slot.retired=$true
    'exited'
}

# Private worker evidence. Capture only on retirement or rejection. Never
# serialize or write inside the protection loop. Two slots and one failure.
function Get-ForwardFault($Record) {
    $cause=$Record.Exception.GetBaseException()
    $message=$cause.Message
    $stack=[string]$Record.ScriptStackTrace
    @{type=$cause.GetType().FullName;code=$cause.HResult
      message=$message.Substring(0,[math]::Min(320,$message.Length))
      stack=$stack.Substring(0,[math]::Min(768,$stack.Length))}
}

function Update-ForwardGuard($Watch,$Plan,$Others,$Phase,$Clock,$End,$Second) {
    $Watch.image='not queried'
    $Watch.signal='not checked'
    $Watch.fresh='not run'
    $Watch.imageError=$null
    $Watch.jobMismatch=$null
    $Watch.censusId=$Watch.censusBirth=$null
    $failure=$null
    try { $decision=Invoke-ForwardPoll $Watch $Plan $Others $Phase $Clock $End $Second }
    catch {
        $failure=Get-ForwardFault $_
        $decision='identity-unavailable'
    }
    if ($null -ne $Watch.journal -and $decision -notin 'clear','pending','verified') {
        $a=$Watch.slot
        if ($Watch.journal.Count -ge 3) { throw 'Forward evidence overflow' }
        $deadline=if ($a.verified) { $a.dispatch+2*$Watch.hz } elseif ($a) { $a.since+$Watch.hz }
        $Watch.journal.Add([ordered]@{
            worker=$Watch.worker;campaign=[IO.Path]::GetFileName($Watch.run);request=$a.context.permission.requestId
            ordinal=$a.ordinal;phase=$Phase;child=$a.id;born=$a.born;verified=$a.verified;proof=$a.proof
            observed=$Others.Count;censusId=$Watch.censusId;censusBirth=$Watch.censusBirth
            first=$a.since;dispatch=$a.dispatch;deadline=$deadline;hz=$Watch.hz
            tick=[Diagnostics.Stopwatch]::GetTimestamp();exit=$a.exit;signal=$Watch.signal;image=$Watch.image
            fresh=$Watch.fresh;imageError=$Watch.imageError;jobMismatch=$Watch.jobMismatch;failure=$failure;decision=$decision
        })
    }
    $decision
}

function Invoke-ForwardPoll($Watch,$Plan,$Others,$Phase,$Clock,$End,$Second) {
    $slot=$Watch.slot
    $hz=$Watch.hz
    if ($Others.Count -gt 1) { return 'multiple' }
    if ($Others.Count -and $Phase -eq 'Settling') { return 'settlement' }

    if (!$Others.Count) {
        if (!$slot -or $slot.retired) { return 'clear' }
        return Confirm-ForwardExit $Watch $Plan
    }

    $ordinal=if ($Phase -in 'FirstStart','FirstRun') { 1 }
        elseif ($Phase -in 'SecondStart','SecondRun' -and $Plan.Profile -eq 'pair' -and $Second) { 2 }
        else { return 'outside-dispatch' }
    $extra=$Others[0]
    $Watch.censusId=$extra.Id
    if ($slot -and $slot.ordinal -eq $ordinal -and $slot.retired) { return 'retired' }
    if ($slot -and !$slot.retired -and ($slot.ordinal -ne $ordinal -or $extra.Id -ne $slot.id)) {
        return 'replacement'
    }
    $born=$extra.StartTime.ToUniversalTime().Ticks
    $Watch.censusBirth=$born
    if ($slot -and $slot.born -ne $born -and !$slot.retired) { return 'replacement' }
    try { $mismatch=Get-ProcessMismatch $extra $Watch $Plan $ordinal }
    catch {
        # Only the image query of a previously verified, exact PID and birth
        # can enter the stale-positive path. Never convert a mismatch to exit.
        if ($Watch.image -ne 'query' -or !$slot.verified -or $slot.retired -or
            $_.Exception.GetBaseException() -isnot [InvalidOperationException]) { throw }
        $Watch.imageError=Get-ForwardFault $_
        $Watch.image='failed'
        return Confirm-ForwardExit $Watch $Plan
    }
    if ($mismatch) { return $mismatch }
    if (!$slot -or $slot.ordinal -ne $ordinal) {
        if ($slot -and $slot.pending -and !$slot.pending.IsCompleted) { return 'prior-query' }
        $pin=$extra.SafeHandle
        $gate=if ($ordinal -eq 1) { [long]$Plan.Origin } else { [long]$Second }
        $slot=@{id=$extra.Id;born=$born;process=$extra;pin=$pin;ordinal=$ordinal;since=$Clock;firstEnd=$End
            firstUtc=[datetime]::UtcNow.Ticks-[long](([Diagnostics.Stopwatch]::GetTimestamp()-$Clock)*1e7/$hz)
            proof='pending';path="$($Watch.run)/guards/launch-$ordinal.json"}
        $Watch.slot=$slot
        $dirs=[IO.Directory]::GetDirectories($Watch.run,"0$ordinal-*")
        if ($dirs.Length -ne 1 -or ![IO.File]::Exists("$($dirs[0])/start-intent.json")) { return 'no-intent' }
        $binding=@{run=$Watch.run;plan=$Plan;ordinal=$ordinal;gate=$gate;hz=$hz}
        $slot.pending=Start-ForwardProbe $Watch.probe $slot.id $born $binding
    }
    if ($slot.process.HasExited) {
        if (!$slot.verified) { return 'identity-unavailable' }
        return Confirm-ForwardExit $Watch $Plan
    }
    # Reject a different child even while the independent query is outstanding.
    if ($slot.wire) {
        if ((Read-ForwardFile $slot.path) -cne $slot.wire) { return 'changed-receipt' }
    } elseif ([IO.File]::Exists($slot.path)) {
        $slot.wire=Read-ForwardFile $slot.path
        $record=$slot.wire|ConvertFrom-Json
        if ($record.child -ne $slot.id -or $record.childBorn -ne $born -or
            $record.controller -ne $Plan.Controller -or $record.controllerBorn -ne $Plan.Created -or
            $record.host -ne $Plan.HostId -or $record.hostBorn -ne [long]$Plan.Started -or
            $record.session -ne $Watch.session -or $record.image -ne $Plan.Path -or
            $record.sha256 -cne $forwardImage -or $record.ordinal -ne $ordinal -or
            $record.arguments -cne (Get-ForwardArguments $ordinal) -or
            $record.campaign -cne [IO.Path]::GetFileName($Watch.run)) { return 'receipt-mismatch' }
    }
    if ($slot.pending -and $slot.pending.IsCompleted) {
        $output=$Watch.probe.EndInvoke($slot.pending)
        $slot.pending=$null
        if ($output.Count -gt 1) { return 'ambiguous-os' }
        if ($output.Count) {
            $slot.context=$output[0].context
            if ($slot.context.tick -gt $slot.firstEnd -or $born -lt $slot.context.permission.utc) { return 'predates-intent' }
            $slot.proof=Test-ForwardProof $output[0] $Plan $slot $Watch.session
            if ($slot.proof -ne 'matched') { return $slot.proof }
        }
    }
    $context=$slot.context
    if ($context -and $slot.wire -and !$slot.receipt) {
        $status=Test-ForwardReceipt $slot.wire $Plan $slot $Watch.session $End $hz
        if ($status -ne 'bound') { return $status }
    }
    if ($context -and ((Read-ForwardFile "$($context.slot)/request.json") -cne $context.request -or
        (Read-ForwardFile "$($context.slot)/start-intent.json") -cne $context.intent)) { return 'changed-intent' }
    Get-ForwardDecision $slot ([Diagnostics.Stopwatch]::GetTimestamp()) $hz
}

# The controller and outside holder each require BOTH workers' own terminal
# proofs. A launch receipt, peer signal or empty job alone is insufficient.
function Test-WorkerRetirement($Verdict,$Space,$Role) {
    if ($Verdict.worker -cne $Role -or !$Verdict.exits) { return $false }
    foreach ($branch in 0,1,2) {
        $counts=$Space.Counts($branch)
        $exit=$Verdict.exits."$branch"
        if (!$counts[0] -and !$counts[1] -and $branch -and !$exit -and !$Space.Birth($branch) -and !$Space.Id($branch)) { continue }
        if ($counts[0] -ne 1 -or $counts[1] -ne 0 -or !$exit -or $exit.signal -isnot [bool] -or
            !$exit.signal -or $exit.active -ne 0 -or !$exit.born -or !$exit.id -or
            $exit.id -ne $Space.Id($branch) -or $exit.born -ne $Space.Birth($branch)) { return $false }
    }
    $true
}

# Windows can transiently report zero FILETIME (1601). Never turn an
# observation time or an out-of-range sentinel into an actual exit.
function Get-ForwardExit($Process,[long]$Born) {
    try {
        $stamp=$Process.ExitTime.ToUniversalTime().Ticks
        if ($stamp -gt $Born -and $stamp -le [datetime]::UtcNow.Ticks) { return $stamp }
    } catch { }
    return $null
}
