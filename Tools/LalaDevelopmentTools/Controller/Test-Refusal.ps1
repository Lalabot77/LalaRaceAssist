# Assertions on the recorded STOP, never on console text or setter counts alone.
# The controller can see a newly published observation in the same pass
# that already checked for event 3. Only prove that specific ordering from
# the original append-only slot and the SDK rejection of that exact sample.
function Test-IncompletePositionStop($C,$Proof,$Kind) {
    $v=$Proof.observation
    $e=$Proof.event
    if ($Kind -notin 'NoMetadata','NoFrame' -or $C.failure.message -cne 'Recording or advancement mismatch' -or
        $C.failure.category -cne 'TransportUncertainty' -or !$C.transition -or $C.progress.Count -or
        $C.deliveryTick -or $C.cleared -or !$C.statusSeen -or $C.ordinal -ne 1 -or
        ($C.events.phase -join ',') -cne 'Received,Armed' -or !$C.samples.Count -or
        $v.number -ne $C.samples.Count+1 -or $v.sequence -ne $C.samples[-1].sequence+1 -or
        $v.tick -lt $C.samples[-1].tick -or $v.tick-$C.samples[-1].tick -ge $frequency -or
        $v.tick -gt $C.failure.tick -or $v.tick -ge $C.permission.entryUntil -or
        $e.number -ne 3 -or $e.phase -cne 'Rejected' -or $e.outcome -cne 'Rejected' -or
        $e.reason -cne 'RefusedEntry' -or $e.sequence -ne $v.sequence -or $e.tick -lt $v.tick -or
        $e.digest -cne $C.digest -or $v.digest -cne $C.digest -or
        (ConvertTo-Wire $e.binding) -cne $C.wire -or (ConvertTo-Wire $v.binding) -cne $C.wire) { return $false }
    $name='sample-{0:D3}.json' -f $v.number
    $seen=Read-Record "$($C.slot)/observations/$name"|ConvertFrom-Json
    if ((ConvertTo-Wire $seen) -cne (ConvertTo-Wire $v) -or
        [IO.File]::Exists("$($C.slot)/acknowledgements/event-003.json")) { return $false }
    $expected=$C.permission.expected
    $field=if ($Kind -eq 'NoMetadata') { 'HasMetadata' } else { 'HasFrame' }
    $partial=0
    foreach ($sample in @($C.samples)+$v) {
        if ($sample.sequence -lt $C.transition.sequence) { continue }
        $row=$sample.csv|ConvertFrom-Csv -Header $C.header
        $partial++
        if ($row.$field -cne 'False' -or $row.HasStatus -cne 'True' -or $row.Faults -or
            $row.ManagerMode -cne 'Replay' -or $row.ModeAfter -cne 'Replay' -or
            $row.File -cne "$($expected.file).json" -or $row.TotalRecords -cne [string]$expected.records -or
            $row.RangeMax -cne [string]$expected.records -or $row.RangeMin -cne '0' -or
            $row.UseTimestamps -cne 'True' -or $row.HasTimestamps -cne 'True' -or
            $row.Speed -cne '1' -or $row.IsPaused -cne 'False' -or $row.Position -cnotmatch '^[0-9]+$' -or
            ($Kind -eq 'NoMetadata' -and ($row.Car -or $row.Reader -or $row.Track -or $row.Description)) -or
            ($Kind -eq 'NoFrame' -and ($row.HasMetadata -cne 'True' -or $row.Reader -cne 'IRacing' -or
                $row.Car -cne $expected.car -or $row.Track -cne $expected.track -or $row.Description -cne $expected.description))) {
            return $false
        }
    }
    return $partial -ge 2 -and $row.StatusIdentity -ceq 'Same' -and $C.lastPosition -le 65 -and
        [int]$row.Position -gt 65 -and [int]$row.Position -le $expected.records
}

function Assert-RefusalEvidence($C,$Summary,$Proof,$Kind) {
    $why=$C.failure.message
    if ($Summary.overall -cne 'FAIL' -or $Summary.exit -cne 'PASS' -or $Summary.shutdownFailure -or
        $Summary.collectionErrors.Count -or $Proof.failure.message -cne $why -or $Proof.requestId -cne $C.id -or
        $Proof.digest -cne $C.digest -or $C.failure.detail.type -cne 'System.Management.Automation.RuntimeException') {
        throw "Infrastructure or evidence failure during $Kind ($why)"
    }
    foreach ($worker in 'primary','reserve') {
        $status=$Summary.workers[$worker]
        if (!$status.exited -or $status.exitCode -ne 0 -or $status.stderrBytes -ne 0 -or
            $status.outcome -cnotmatch ' (controller abort|unexpected host exit|timeout SecondStart) exit=True$' -or
            ($Kind -ne 'Missing' -and $status.outcome -match 'timeout') -or
            (Get-Content -LiteralPath "$($C.run)/guards/$worker.polls" -Tail 1) -cnotmatch ',True,False$') {
            throw "Unexpected $worker outcome in $Kind ($why)"
        }
    }
    $private="$($C.run)/observer/$($C.instance)"
    if ((Test-Path "$private.rejection.json") -or 'ExportFault' -in $C.retirement) { throw 'Unresolved worker evidence' }
    $fault=if (Test-Path "$private.exchange.json") { Read-Record "$private.exchange.json"|ConvertFrom-Json }
    if ($fault -and ($fault.classification -cne 'ExchangeFault' -or $fault.instance -cne $C.instance -or
        $fault.type -cne 'System.IO.InvalidDataException' -or $fault.requestId -cne $C.id -or !$fault.stack -or
        $Kind -notin 'Consumed','Missing')) { throw "Unrelated worker exception during $Kind" }
    if ($Kind -eq 'Consumed') {
        if ($fault.message -cne 'Consumed permission reappeared' -or $fault.priorRequest -cne $C.id -or
            $fault.stage -cne 'handoff' -or $fault.activeOrdinal -ne 2 -or $fault.activeRequest) {
            throw 'Consumed permission fault not established'
        }
        $offer=Read-Record "$($C.home)/idle.json"|ConvertFrom-Json
        $rejected=Read-Record "$($C.home)/$($offer.offer).rejected.json"|ConvertFrom-Json
        if ($why -cne 'Inactive offer' -or $C.first -or $offer.offer -ceq $C.offer.offer -or
            $rejected.offer -cne $offer.offer -or $rejected.instance -cne $C.instance -or
            (Read-Record "$($C.home)/inbox/$($C.offer.offer).request.json") -cne $C.wire -or
            (Read-Record "$($C.home)/inbox/$($C.offer.offer).claimed.json") -cne $C.wire) {
            throw "Missing consumed permission rejection ($why)"
        }
        return
    }
    $sample=$Proof.observation
    if (!$sample -or $sample.digest -cne $C.digest -or $sample.binding.requestId -cne $C.id) {
        throw "Missing bound observation ($why)"
    }
    $row=$sample.csv|ConvertFrom-Csv -Header $C.header
    if ($Kind -eq 'Missing') {
        # The controller, plugin and workers can each observe gate B expiry first.
        # Require the real gate, both journals and a continuing idle SDK stream.
        $workerTimeout=$Summary.guards.Values -match ' timeout SecondStart exit=True$'
        $allowed=$why -ceq 'Playback acknowledgement timeout' -or
            ($why -ceq 'Guard unhealthy' -and $workerTimeout) -or
            ($why -ceq 'Exchange rejected or unavailable' -and $C.rejected)
        $until=$C.permission.entryUntil
        if ($fault -and ($fault.message -cne 'Entry deadline expired' -or $fault.ordinal -ne 2 -or
            $fault.entryUntil -ne $until -or $fault.tick -lt $until -or $fault.departure -ne 0)) {
            throw 'Unrelated error at missing playback deadline'
        }
        if (!$allowed -or $C.ordinal -ne 2 -or !$C.first.sealed -or $C.permission.gate -cne 'B' -or
            $until -ne $C.secondGate+15*$frequency -or $C.failure.tick -lt $until -or
            $sample.tick -lt $until-$frequency -or $row.ManagerMode -cne 'Live' -or
            !$C.launchExited -or $C.launch.exitCode -ne -1 -or $C.launch.observed -ge $until -or
            ($C.events.phase -join ',') -cne 'Received,Armed' -or $C.deliveryTick -or $C.transition -or
            $C.progress.Count -or $C.cleared -or $C.replay -or $Proof.native.primary.Count -or $Proof.native.reserve.Count) {
            throw "Missing did not reach the playback deadline without acknowledgement ($why)"
        }
        return
    }
    if ($Proof.native.primary.Count -ne 1 -or $Proof.native.reserve.Count -ne 1 -or
        $Proof.native.primary[0].utc -ne $Proof.native.reserve[0].utc) { throw "Missing Replay proof ($why)" }
    if ($Kind -in 'Wrong','Setter') {
        if ($Kind -eq 'Setter' -and ($C.ordinal -ne 2 -or $Proof.event.binding.ordinal -ne 2 -or
            $Proof.event.phase -cne 'Faulted' -or $Proof.event.number -ne 8 -or
            $Proof.event.binding.gate -cne 'B' -or $Proof.event.binding.requestId -ceq $C.first.id)) {
            throw 'Did not reach the second setter'
        }
        $expected=if ($Kind -eq 'Wrong') { 'RefusedEntry' } else { 'SetterFault' }
        $allowed=if ($Kind -eq 'Wrong') { 'Recording or advancement mismatch','Invalid event-003.json' }
                 else { 'Invalid event-008.json' }
        if (($why -cne 'Exchange rejected or unavailable' -and $why -cnotin $allowed) -or
            $Proof.event.reason -cne $expected -or $Proof.event.sequence -ne $sample.sequence -or
            $Proof.event.binding.requestId -cne $C.id) { throw "Missing $expected evidence ($why)" }
    } else {
        $field=@{NoFrame='HasFrame';NoMetadata='HasMetadata';NoStatus='HasStatus'}[$Kind]
        if ($why -ceq 'Recording or advancement mismatch' -and (Test-IncompletePositionStop $C $Proof $Kind)) { return }
        if (!$field -or $row.$field -cne 'False' -or $row.ManagerMode -cne 'Replay' -or
            ($why -cne 'Missing playback acknowledgement' -and
                ($why -cnotin 'Exchange rejected or unavailable','Invalid event-003.json' -or
                    $Proof.event.reason -cne 'RefusedEntry'))) { throw "Incorrect incomplete entry $Kind ($why)" }
    }
}
