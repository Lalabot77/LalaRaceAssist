# Idle shares campaign ownership, native guards, pulse, STOP and retirement.
# Loaded by Campaign.ps1. No action, command channel or timer on import.
function Assert-IdleNative([string]$Text,$Instance) {
    if ($Instance -cnotmatch '^[a-f0-9]{32}$' -or
        [regex]::Matches($Text,'Starting SimHub v9\.13\.11 ').Count -ne 1 -or
        $Text -notmatch 'Initializing LaunchPlugin.LalaLaunch plugin' -or
        $Text -cnotmatch "\[LalaDevTools\] Started v=0\.7\.0\.0 id=$Instance samples=0" -or
        $Text -match 'Replay mode : (?!Live)|Replay restarted|Recording started|Property snapshot\b|\] ERROR -') {
        throw 'Invalid native idle history'
    }
}

function New-IdleObserver($Run,$Plan,$Target,$Space,$Role) {
    if (!$Space.IdleOnly -or $Plan.Profile -cne 'idle' -or $Plan.Seconds -ne 90 -or
        $Plan.Offer -cnotmatch '^[a-f0-9]{32}$' -or $Plan.Expires -le (Get-Tick)) { throw 'Idle binding missing' }
    $campaign=[IO.Path]::GetFileName($Run)
    Assert-IdleNative (Get-Content -Raw -LiteralPath $log) $Plan.Instance
    @{plan=@{profile='idle';campaignId=$campaign};run=$Run;guard=$Plan;role=$Role;instance=$Plan.Instance
      target=$Target;hostId=$Plan.HostId;started=[long]$Plan.Started;space=$Space
      home="$root/instances/$($Plan.Instance)";idleReads=@{rereads=0};ordinal=0}
}

function Assert-IdleInhibit($C) {
    if (!$C.space.IdleOnly -or $C.space.Counts(1)[0] -or $C.space.Counts(2)[0] -or
        $C.permission -or $C.dispatch -or $C.launcher -or $C.events.Count -or
        [IO.Directory]::GetFileSystemEntries("$($C.home)/inbox").Length -or
        [IO.File]::Exists("$($C.run)/guards/second.tick")) { throw 'Unexpected idle command or launch' }
}

# A repeated read of the same publication is not a sample. Both elapsed
# observation time and consecutive producer time must cover the interval.
function Add-IdleSample($Track,$Sample,[long]$Now) {
    if ($Now -ge $Track.until -or $Now -lt $Sample.tick -or $Now-$Sample.tick -ge $frequency -or
        $Now -ge $Sample.expires) { throw 'Idle observation expired' }
    if ($Track.last) {
        $pause=$Now-$Track.last
        if ($pause -lt 0 -or $pause -ge $frequency) { throw 'Observer gap' }
        $Track.maxGap=[math]::Max([long]$Track.maxGap,$pause)
    }
    $Track.last=$Now
    if ($Sample.tick -le $Track.gate) {
        if ($Track.rows.Count) { throw 'Idle regression' }
        return $false
    }
    $prior=$Track.rows[-1]
    if ($prior) {
        if ($Sample.sequence -eq $prior.sequence) {
            if ($Sample.tick -ne $prior.tick -or $Sample.utc -ne $prior.utc) { throw 'Idle sequence rewritten' }
            return $false
        }
        if ($Sample.sequence -ne $prior.sequence+1 -or $Sample.tick -le $prior.tick -or
            $Sample.tick-$prior.tick -ge $frequency -or $Sample.utc -le $prior.utc) { throw 'Idle sequence gap' }
    }
    $Track.rows+=@{sequence=$Sample.sequence;utc=$Sample.utc;tick=$Sample.tick;seen=$Now}
    $first=$Track.rows[0]
    $Sample.tick-$first.tick -ge 5*$frequency -and $Now-$first.seen -ge 5*$frequency
}

function Update-IdleObserver($C) {
    Assert-IdleInhibit $C
    Assert-Idle $C
    if ($C.offer.offer -cne $C.guard.Offer -or $C.offer.expires -ne $C.guard.Expires) { throw 'Idle offer changed' }
    $base="$($C.run)/guards"
    if (![IO.File]::Exists("$base/idle.start") -and !$C.track) { return $false }
    $gate=[long](Read-Record "$base/idle.start")
    if (!$C.track) {
        if ($gate -le [long]$C.guard.Origin -or $gate -gt (Get-Tick)) { throw 'Idle gate invalid' }
        $C.track=@{gate=$gate;until=[long]$C.guard.Origin+15*$frequency;rows=@();role=$C.role
            campaign=$C.plan.campaignId;instance=$C.instance;offer=$C.guard.Offer
            worker=$PID;born=[Diagnostics.Process]::GetCurrentProcess().StartTime.ToUniversalTime().Ticks}
    }
    if ($C.track.gate -ne $gate) { throw 'Idle gate changed' }
    $complete=Add-IdleSample $C.track $C.offer (Get-Tick)
    if ($complete -and !$C.digest) {
        $proof=ConvertTo-Wire $C.track
        Write-Record "$base/$($C.role).idle.json" $proof
        $C.digest=Get-Digest $proof
    }
    if (!$C.digest -or ![IO.File]::Exists("$base/idle.finish")) { return $false }
    $receipt=Read-Record "$base/idle.finish"|ConvertFrom-Json
    if ($receipt.($C.role) -cne $C.digest -or !$receipt.primary -or !$receipt.reserve) { throw 'Idle receipt mismatch' }
    Assert-IdleWindow $C $C.track.until
    return $true
}

function Assert-IdleProof($C,$Role,$Proof) {
    $worker=$C.guardStart.workers.$Role
    if ($Proof.worker -ne $worker.id -or $Proof.born -ne $worker.born -or $Proof.role -cne $Role -or
        $Proof.gate -ne $C.idleGate -or $Proof.gate -le $C.guardStart.acknowledged -or
        $Proof.campaign -cne $C.plan.campaignId -or $Proof.instance -cne $C.instance -or
        $Proof.offer -cne $C.guard.Offer -or $Proof.until -ne [long]$C.guard.Origin+15*$frequency -or
        $Proof.maxGap -le 0 -or $Proof.maxGap -ge $frequency -or $Proof.last -gt (Get-Tick) -or
        $Proof.last -ne $Proof.rows[-1].seen -or $Proof.rows[0].tick -le $Proof.gate -or
        $Proof.rows[-1].tick-$Proof.rows[0].tick -lt 5*$frequency -or
        $Proof.last-$Proof.rows[0].seen -lt 5*$frequency) { throw 'Invalid idle proof' }
    $previous=$null
    foreach ($row in $Proof.rows) {
        if ($row.seen -ge $Proof.until -or $row.seen -lt $row.tick -or $row.seen-$row.tick -ge $frequency -or
            ($previous -and ($row.sequence -ne $previous.sequence+1 -or $row.tick -le $previous.tick -or
                $row.tick-$previous.tick -ge $frequency -or $row.utc -le $previous.utc -or $row.seen -le $previous.seen))) {
            throw 'Disconnected idle proof'
        }
        $previous=$row
    }
}

function Invoke-IdleAssessment($C) {
    $base="$($C.run)/guards"
    Assert-IdleInhibit $C
    Assert-Witness $C
    $owner=Read-Record "$($C.run)/ownership.json"|ConvertFrom-Json
    $holder=$owner.claim|ConvertFrom-Json
    $expected=@{original=@{id=$C.hostId;born=$C.started};controller=@{id=$PID;born=$owner.created}
        primary=$C.guardStart.workers.primary;reserve=$C.guardStart.workers.reserve}
    Assert-IdleIdentities $owner $holder $expected (Read-IdleJournal "$env:LALA_PROCESS_OBSERVATION/process.jsonl")
    Assert-IdleNative (Get-Content -Raw -LiteralPath $log) $C.instance
    Assert-Workers $C
    Assert-Host $C
    Assert-Idle $C
    $C.idleGate=Get-Tick
    $until=[long]$C.guard.Origin+15*$frequency
    Assert-IdleWindow $C $until (5*$frequency)
    Write-Record "$base/idle.start" "$($C.idleGate)"
    $continuous=$false
    $track=@{gate=$C.idleGate;until=$until;rows=@()}
    $C.idleProofs=@{}
    while ($true) {
        Update-Pulse $C
        Assert-Workers $C
        Assert-Witness $C
        Assert-Host $C
        Assert-IdleInhibit $C
        Assert-Idle $C $until
        if (Add-IdleSample $track $C.offer (Get-Tick)) { $continuous=$true }
        foreach ($role in 'primary','reserve') {
            $file="$base/$role.idle.json"
            if ($C.idleProofs[$role] -or ![IO.File]::Exists($file)) { continue }
            $wire=Read-Record $file
            Assert-IdleProof $C $role ($wire|ConvertFrom-Json)
            $C.idleProofs[$role]=Get-Digest $wire
        }
        if ($continuous -and $C.idleProofs.Count -eq 2) {
            Write-Record "$base/controller.idle.json" (ConvertTo-Wire $track)
            Add-Decision $C IdleVerified $C.idleProofs
            Assert-IdleWindow $C $until
            Write-Record "$base/idle.finish" (ConvertTo-Wire $C.idleProofs)
            return
        }
        Start-Sleep -Milliseconds 80
    }
}

function Confirm-IdleClosure($C) {
    Assert-IdleInhibit $C
    $posted=$false
    foreach ($role in 'primary','reserve') {
        $base="$($C.run)/guards/$role"
        $v=Read-Record "$base.lifecycle"|ConvertFrom-Json
        if ($v.class -cne 'A' -or $v.reason -cne 'campaign complete' -or
            [IO.File]::Exists("$base.events") -or [IO.File]::Exists("$base.receipts") -or
            (Get-Digest (Read-Record "$base.idle.json")) -cne $C.idleProofs[$role]) { throw 'Idle completion lost' }
        if ($v.actions.'0/False' -ceq 'posted') { $posted=$true }
    }
    if (!$posted -or !$C.space.Stopped -or $C.space.StopTick -ge [long]$C.guard.Origin+15*$frequency) {
        throw 'Normal idle close not acknowledged'
    }
}

function Confirm-IdleExport($C,$Total,$Text) {
    Assert-IdleNative $Text $C.instance
    Assert-IdleInhibit $C
    $source="$root/Evidence/$($C.instance)"
    foreach ($suffix in '.events.csv','.exchange.json','.rejection.json','.pending') {
        if ([IO.File]::Exists("$source$suffix")) { throw 'Unexpected idle exchange' }
    }
    if ([IO.File]::Exists("$($C.home)/$($C.offer.offer).rejected.json")) { throw 'Idle exchange rejected' }
    $file="$($C.run)/observer/$($C.instance).csv"
    [IO.File]::Copy("$source.csv",$file)
    $rows=@(Import-Csv $file)
    if (!$Total -or $rows.Count -ne $Total) { throw 'Missing idle samples' }
    $i=0
    foreach ($row in $rows) {
        $i++
        if ($row.Instance -cne $C.instance -or $row.Sequence -cne "$i" -or
            $row.CallbackManager -cne 'True' -or $row.HasManager -cne 'True' -or
            ($i -gt 1 -and $row.ManagerIdentity -cne 'Same') -or $row.ManagerMode -cne 'Live' -or
            $row.ModeAfter -cne 'Live' -or $row.ManagerState -cne 'Observed' -or $row.StatusState -cne 'Absent' -or
            $row.HasStatus -cne 'False' -or $row.HasFrame -cne 'False' -or $row.Faults -or
            ($row.DataCore -and $row.DataCore -cne 'Live')) { throw 'Non-idle SDK export' }
    }
    foreach ($role in 'primary','reserve','controller') {
        $proof=Read-Record "$($C.run)/guards/$role.idle.json"|ConvertFrom-Json
        foreach ($sample in $proof.rows) {
            if ([datetime]::Parse($rows[$sample.sequence-1].Utc).ToUniversalTime().Ticks -ne $sample.utc) {
                throw 'Idle sample attribution'
            }
        }
    }
    Add-Decision $C EndVerified $Total
    $C.exports=@('.csv')
    $C.nativeLog='native/SimHub.txt'
    $C.finalExit=$true
    $C.retirement=@('Ended')
    $C.assertions=$C.evidence='PASS'
}

function Read-IdleJournal($Path) {
    # The live writer permits readers sharing write access. Ignore only an
    # unfinished trailing line. No partial record can supply an identity.
    $stream=[IO.File]::Open($Path,'Open','Read','ReadWrite')
    try {
        if ($stream.Length -gt 4MB) { throw 'Witness journal overflow' }
        $raw=[IO.StreamReader]::new($stream).ReadToEnd()
        $raw.Substring(0,$raw.LastIndexOf([char]10)+1).Split([char]10,[StringSplitOptions]::RemoveEmptyEntries) |
            ForEach-Object { $_|ConvertFrom-Json }
    } finally { $stream.Dispose() }
}

function Assert-IdleIdentities($Owner,$Holder,$Expected,$Records) {
    if ($Records[0].kind -cne 'Start' -or $Records[0].id -ne $Owner.witness -or
        $Records[0].data.campaign -cne $Owner.campaign -or $Records[0].data.host -ne $Owner.hostId -or
        $Records[0].data.controller -ne $Owner.controller -or $Records.kind -contains 'Unavailable') { throw 'Witness binding missing' }
    $identities=@($Records|Where-Object kind -eq Identity)
    if (@($identities|Where-Object { $_.data.metadata -eq 'bound' }).Count -ne 1) { throw 'Unexpected monitored identity' }
    foreach ($part in 'original','controller','primary','reserve') {
        $expectedId=$Expected[$part]
        $parent=if ($part -in 'primary','reserve') { $Expected.controller } else { @{id=$Holder.holder;born=$Holder.holderBorn} }
        $matchesForId=@($identities|Where-Object id -eq $expectedId.id)
        $row=$matchesForId[0].data
        if ($matchesForId.Count -ne 1 -or $row.created -ne $expectedId.born -or $row.parent -ne $parent.id -or
            $row.parentBorn -ne $parent.born -or $row.reason -cne 'complete' -or
            ($part -eq 'original' -and ($row.metadata -cne 'bound' -or !$row.verified -or $row.verified -ge $row.until -or
                $row.path -ne $exe -or $row.imageHash -cne $forwardImage)) -or
            ($part -ne 'original' -and ($row.metadata -cne 'context' -or $row.path -ne (Get-Process -Id $PID).Path))) {
            throw "Unverified idle identity $part"
        }
    }
}

function Confirm-IdleWitness($Id,$Report) {
    $folder="$root/ownership/$Id"
    $owner=Read-Record "$folder/ready.json"|ConvertFrom-Json
    $journal="$folder/observation/process.jsonl"
    $records=@(Read-IdleJournal $journal)
    Assert-IdleIdentities $owner ($owner.claim|ConvertFrom-Json) $Report.exits $records
    if ($owner.witness -ne $Report.exits.witness.id -or $owner.witnessBorn -ne $Report.exits.witness.born -or
        $Report.witnessExit -ne 0 -or $records[-1].kind -cne 'End' -or $records[-1].id -ne $owner.witness -or
        $records[-1].data.unmatched -ne 0) { throw 'Witness incomplete' }
    foreach ($part in 'original','controller','primary','reserve') {
        $p=$Report.exits[$part]
        $rows=@($records|Where-Object { $_.kind -eq 'Exit' -and $_.id -eq $p.id })
        if ($rows.Count -ne 1 -or !$rows[0].data.retired -or $rows[0].data.created -ne $p.born -or
            $rows[0].data.exited -ne $p.exitUtc -or $rows[0].data.status -ne $p.code) { throw "Missing witness exit $part" }
    }
    $Report.journal=(Get-FileHash -LiteralPath $journal).Hash
}

# An exit status can precede the kernel signal. Use only for infrastructure
# after payload collection. The absolute holder deadline is shared by all
# handles. No new grace interval, process action or PID lookup.
function Wait-IdleInfrastructureSignal($Process,[long]$Deadline) {
    $remaining=$Deadline-(Get-Tick)
    if ($remaining -le 0) { return $false }
    $ms=[int][math]::Floor(1000.0*$remaining/$frequency)
    $Process.WaitForExit($ms) -and (Get-Tick) -lt $Deadline
}

# Called outside the dedicated holder, with the process and SafeHandle
# retained from creation. A PID lookup or a terminal file is insufficient.
function Confirm-IdleHolderExit([guid]$Campaign,[Diagnostics.Process]$Process,$Pin) {
    $folder="$root/ownership/$Campaign"
    $claim=Read-Record "$folder/reservation.json"|ConvertFrom-Json
    if ($claim.campaign -ne "$Campaign" -or $Process.Id -ne $claim.holder -or
        ![object]::ReferenceEquals($Pin,$Process.SafeHandle) -or $Pin.IsClosed -or $Pin.IsInvalid -or
        $Process.StartTime.ToUniversalTime().Ticks -ne $claim.holderBorn -or !$Process.WaitForExit(0)) { throw 'Holder not retired' }
    $stamp=Get-ForwardExit $Process $claim.holderBorn
    if (!$stamp) { throw 'Holder exit time unavailable' }
    Write-Record "$folder/holder-exit.json" (ConvertTo-Wire @{campaign="$Campaign";id=$Process.Id;born=$claim.holderBorn
        exitUtc=$stamp;code=$Process.ExitCode;terminal=(Get-FileHash "$folder/terminal.json").Hash})
}

function Assert-IdleRetirement($Id,$Terminal,$Wire) {
    $folder="$root/ownership/$Id"
    $holder=Read-Record "$folder/holder-exit.json"|ConvertFrom-Json
    $claim=$Wire|ConvertFrom-Json
    if ($holder.campaign -cne $Id -or $holder.id -ne $claim.holder -or $holder.born -ne $claim.holderBorn -or
        $holder.exitUtc -le $Terminal.utc -or $holder.exitUtc -gt [datetime]::UtcNow.Ticks -or $holder.code -ne 0 -or
        $holder.terminal -cne (Get-FileHash "$folder/terminal.json").Hash -or
        $Terminal.journal -cne (Get-FileHash "$folder/observation/process.jsonl").Hash) { throw 'Idle retirement hold' }
    foreach ($part in 'original','controller','witness') {
        $exit=$Terminal.exits.$part
        if (!$exit.signalled -or !$exit.id -or !$exit.born -or $exit.exitUtc -le $exit.born -or $exit.error) {
            throw 'Incomplete retirement'
        }
    }
}
