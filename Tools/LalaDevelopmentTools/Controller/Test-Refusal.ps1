# Assertions on the recorded STOP, never on console text or setter counts alone.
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
        if (!$field -or $row.$field -cne 'False' -or $row.ManagerMode -cne 'Replay' -or
            ($why -cne 'Missing playback acknowledgement' -and
                ($why -cnotin 'Exchange rejected or unavailable','Invalid event-003.json' -or
                    $Proof.event.reason -cne 'RefusedEntry'))) { throw "Incorrect incomplete entry $Kind ($why)" }
    }
}
