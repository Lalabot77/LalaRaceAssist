# WORKFLOW 002IB5B1 — Recording Exchange State Ownership Correction

[002IB5B2 follow-up](Exit_002IB5B2.md) · process checks PASS, combined FAIL 0/3. The later guard requires an exact retained signal, valid OS time and fresh census for launcher retirement. Final closure now requires independent signals for all consumed branches. The following evidence records the earlier revision.

**Laptop · existing WORKFLOW 002IB5B · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · offline only**

**Exchange handoff and paired setter fault PASS. Combined qualification FAIL · 0/3.** Two guard checks failed near the exit of an already verified process. The first batch was preserved. No second batch, installed qualification or further implementation.

## Reproduction and ownership

[002IB5B evidence](Reliability_002IB5B.md) at `626630f4bdd36244cf97ae32c7f8f41f599bd9c3` preserved implementation `4ba765c3ece40bac8bd065d53b4c774041e7f7d1`, its failed batch and the isolated diagnostic. The previous 186-file private manifest verified. Replaying that diagnostic against the accepted source reproduced the failure. With the first permission still bound and a fresh pulse, checking after the sampler reset the departure flag succeeded one second before A's entry deadline and threw `InvalidDataException` 139 ms after it. Consuming the queued retirement first avoided the check. The historical rejection is consistent with that race. The old worker discarded the exception, so its exact cause remains unproved.

The old worker checked A's permission against both a shared departure flag and the sampler's current return flag. Once the sampler switched, either flag could describe B. The queue preserved message order but did not protect those shared reads.

[TrialExchange.cs](TrialExchange.cs) now uses each existing `LiveTrial` as the owner of one request, its original deadline pair, first departure tick, consumption and return. Interlocked publication prevents rebinding or resetting departure. Volatile reads let the sampler see that recording's permission. The sampler and worker keep separate references so advancing the sampler cannot change the worker's deadline inputs.

|Stage|Sampler|Exchange worker|
|---|---|---|
|Active A|Latch the first departure once. Reject absent, late or contradictory admission. A stale dispatcher cannot borrow B's permission.|Claim the fresh request exclusively. Check A's first departure against A's issue and entry ticks. Check return against A's invocation deadline.|
|Sealed A awaiting retirement|After two clear samples and the authorised advance, require clean Live and a successful return. Stop A, create a fresh disarmed trial and enqueue the boundary carrying the exact A request before the next sample.|Keep A as the active recording. If a timed queue wait returns before boundary consumption, the worker still sees A's original departure and return.|
|Retirement|No B permission exists yet. Any premature Replay fails.|Require the exact queued binding, distinct unbound B, nine A events, valid clearance, consumed and returned A, valid departure, and the original intermediate bound at observation and consumption. Recheck A, abort, intent and controller pulse before retiring it.|
|Fresh B|Only the disarmed B trial can receive the new permission. Its departure starts unset. A remains unchanged.|Keep A's retired identity and spent request path, switch to B, rotate the offer and clear per-request bookkeeping. Only a fresh sample can advertise the offer. A reappearing consumed request stops the exchange.|

The old deadline still applies to A's admission. A legitimate prior departure remains valid past entry expiry while awaiting retirement. Missing departure at expiry, departure before issue or at or after expiry, and an unreturned invocation at expiry still fail. No deadline reset or execution extension. The controller still verifies the first seal, growing fresh samples, independent second gate, distinct permission and transport evidence.

## Private failure evidence

The worker revokes on failure, then records the exception before leaving the worker. Private create-only `Evidence/<instance>.exchange.json` and, if rejection publication itself fails, `<instance>.rejection.json` preserve the original classification, bounded type, message and stack, HRESULT, stage, instance, campaign, request and offer, active, retiring, queued, prior and sampler identities, departure ticks, return status, relevant deadlines, UTC, stopwatch tick and frequency, queue state and handoff phase. Each record is subject to the existing 8 KiB limit. There are at most two per instance. If writing the diagnostic fails, export reports a failure. No callback performs diagnostic I/O. No new thread, queue, transport command or public property was added.

The controller retains those private records under `observer` for failed runs and rejects a conflicting success. Negative tests check the expected exception for a consumed request, constrain any deadline exception and reject unrelated worker failures. The Setter case requires the faulted eighth event for the independent gate B permission, matching sample, both native journals, two starts, two setter attempts, unchanged first seal and both host-double exits.

## Verification

**Compilation PASS.** Release x86 Development Tools **0.6.2.0**. Visual Studio Community 18 MSBuild 18.12.3, .NET Framework 4.8, C# 7.3. Two rebuilds of committed source `ad7002d1fde00706aa3fb1aebfe15c451b4850b2` produced the same DLL SHA-256 `56C68C00E34FE0CEBFCE994875A45150A638975BB1EAA9DA87DAC74A3A506637` with zero warnings and errors. Separate `bin/002IB5B1` and `obj/002IB5B1` outputs preserve 0.6.1.0. The x86 wire test uses the new assembly.

**Targeted logic.** [HandoffFixture.cs.txt](Controller/HandoffFixture.cs.txt) uses isolated preloaded A state, the real sampler and worker methods and an injected monotonic clock in the test compilation only. The previous reset no longer exists. Both schedules exercise immediate FIFO retirement and a worker check after B has fresh state but before A retires. Tested entry expiry −1, 0 and +1 tick, +139 ms and past A's return deadline. Also checked delayed consumption, the 35-second boundary, stale and late departure, unreturned invocation, wrong binding, duplicate retirement, stale permission, premature B, abort and stale pulse. Two actual worker exceptions were checked for the queued and active identities, departure, timing, stage, stack, classification, rejection and retained first result. The controller-loss simulation at the boundary uses an abort marker or expired pulse. Separate OS fixtures exercise actual controller exit.

**Automated logic · exchange tests PASS, combined qualification FAIL.** The default [combined runner](Controller/Test-Combined.ps1) profile included the handoff check, original full suites, and the same 002IB3 archive argument used at baseline. The sequence started from zero. Each invocation runs three concurrent lanes. The lifecycle suite aggregates its cases, while a failed suite stops its lane. Already running lanes finish independently. No follow-up invocation or substitution.

|Attempt|Outcome|
|---|---|
|1 · 28 December 2026, 18:15:32–18:20:43 UTC · 311.687 seconds|**FAIL** · 31 checks passed, 2 failed, 6 unreached. Exit 1.|
|2 and 3|Not started under STOP on unexpected failure. Consecutive count **0/3**.|

- **Controller 11/11.** Normal and delayed singles, incomplete context followed by complete admission, normal and delayed-context pairs, six controller losses across four stages, corrupt evidence, unreconciled holds and restored, failed and assisted postflight. Intermediate Live intervals 16.657 and 16.462 s.
- **Protection 12/13 passed.** New handoff coverage, 18 one-shot and 15 pair scenarios, Windows publication stress (1,000 updates, 256 and 255 reader opens), original native timing and 817 stream splits, 19 Snapshot regressions, x86 wire checks, deterministic dispatch, synthetic and archived poll checks and OS observation passed. The full lifecycle suite reached 22/23 expected outcomes. Short failed. All other cases including the pair, blocked closure, verified termination, interlocks, controller and peer loss and unresolved safety holds passed.
- **Refusals 8/15 passed.** Consumed request, wrong recording, missing second playback, second setter fault, missing frame, status and metadata, and Exact forwarding passed. The ninth check, Late forwarding, failed. The six remaining forwarding cases received no credit.

The actual paired **Setter** fixture reached B's gate-bound event 8, `Faulted / SetterFault`, sequence 89, with two starts and two setter attempts. The first result hash still matched. Both guards observed Replay for B and verified normal fixture closure after abort. No collection errors. The exchange recorded specific spent-request and entry-expiry faults in their respective fixtures. Infrastructure failure cannot stand in for an intended SDK fault.

All 49 batch input hashes matched. Private result JSON SHA-256 `24064753DB2E64D35C8F365C64F847BD5C64D220E88F428529009A6B95E4AEF4`. The private 3,857-file evidence manifest SHA-256 is `21A66DFD7A776FCDCF1C9A966FFF9D9644C551E577EC56D5170A25C6F16B06ED`. No raw logs, test binaries, machine paths or private identities were published.

### Guard failures during process exit

Neither process fixture loads the development assembly or calls the recording exchange. Both use private executable names, system process enumeration and the unchanged [forwarding logic](https://github.com/Lalabot77/LalaRaceAssist/blob/c807ea72004a13525893fc6dc367f4e8b59a1105/Tools/LalaDevelopmentTools/Forwarding.ps1#L167-L218). Short also exercises the real Windows job protection. Late uses a file-backed original host and a separate transient Windows process with delayed receipt publication.

The times below are milliseconds from the respective dispatch. Census, verification, decisions and STOP use monotonic ticks at 10 MHz. OS creation and exit use the paired dispatch UTC timestamp. The clocks agree closely in nearby samples but do not prove an exact instruction order within fractions of a millisecond.

|Observation|Short|Late|
|---|---:|---:|
|OS child creation|14.213|27.785|
|Primary verified|534.870|678.683|
|Reserve verified|543.562|673.800|
|Worker reporting identity loss|Primary|Reserve|
|Final positive census on that worker|940.410–947.332|1437.022–1441.147|
|OS child exit|947.169|1446.083|
|Uninterrupted lifetime|932.957|1418.298|
|Identity unavailable decision|963.356|1452.548|
|Other worker's empty census|975.643–979.925|1456.008–1461.493|
|Other worker accepted pinned exit|989.175|1478.826|

In each fixture every positive census contained only the already verified PID and creation time. The executable hashes matched the launch receipts. Neither launcher exceeded its two-second ceiling. No evidence of a second competitor or a changed PID. Neither failed fixture had a stranded publication temporary.

**Short.** [PairGuard](https://github.com/Lalabot77/LalaRaceAssist/blob/c807ea72004a13525893fc6dc367f4e8b59a1105/Tools/LalaDevelopmentTools/PairGuard.ps1#L206-L218) collapsed the primary's exception to `identity-unavailable` and marked the branch refused. STOP occurred at +980.095 ms. The original exited at +1178.819 ms after a normal close request. Both workers recorded the two matching exits, zero active branch members and drained dispatch. The [shared uncertainty check](Controller/Lifecycle.ps1#L187-L219) still prevented confirmation. Primary recorded identity unavailable and reserve recorded unresolved after bounded closure. Both returned E, no forced action, claim retained. This is a failed expectation of A even though both processes exited. The synthetic controller's preprogrammed log markers are not host or playback evidence.

**Late.** Reserve requested normal host-double closure at +1463.973 ms. Primary recorded the pinned exit then saw the host double close. Both host-double exits were confirmed, but the reserve lacked an accepted launcher retirement. The fixture withheld credit. No job-based E verdict applies to this older host double.

**Isolated diagnostic only.** A single private sleeping executable was enumerated while alive. After its exit the enumeration object still supplied the correct creation time. Feeding that stale positive census to the unchanged function raised `System.InvalidOperationException` at the [image check](https://github.com/Lalabot77/LalaRaceAssist/blob/c807ea72004a13525893fc6dc367f4e8b59a1105/Tools/LalaDevelopmentTools/Forwarding.ps1#L11-L18). The separate retained process handle was signalled. An empty census returned `exited` for the same object. This reproduces a failure path when a previously verified process exits during inspection. The generic catch discards the exception, so the precise throw sites in Short and Late are probable. No guard, fixture or deadline was changed after the batch began.

**Recommended separate scope.** Preserve the worker's exact failing operation and exception. Test exit before, during and after the identity query. For an already verified and exactly matched launch, evaluate retirement using the retained handle, receipt, original PID and birth, trustworthy OS exit time and independent job accounting where applicable. Require a fresh census that excludes replacement and other processes. Reject ambiguous or contradictory identity, live children, invalid exit evidence and late exits. Keep original limits, independent decisions and protected STOP. Never convert an arbitrary query failure into acceptance. No such change was implemented here.

**Static and integration.** Both controller and holder validate the new build location. Wire schema, game recordings, SDK setter path, independent guards, forwarding checks, Windows publication helper, process jobs and emergency recovery remain unchanged. No production project or packaging change. Property Snapshot list reviewed. No update applies because the existing development version delegate reflects the assembly version and the new diagnostics are private files. No property name, type, registration or Snapshot export changed.

**Manual installed SimHub runtime NOT PERFORMED.** No installation, launch, playback, installed emergency action, unattended operation or runtime allocation.

## Candidate hashes

Local SHA-256 values cover Windows working-copy bytes at the implementation commit. The publication commit adds documentation only. Newline conversion may affect hashes on another checkout.

|File|SHA-256|
|---|---|
|Controller/Campaign.ps1|`519226C9418FC590DD07CD1A2BDB94E9853BB0BA2450C484437EDB7BDC23EA4D`|
|Controller/ProtectedSession.ps1|`B2630E9297F9EA0CE382C23E658F03C00916B1E18A0D5CB2A2FB0066B052D516`|
|Controller/Test-Campaign.ps1|`DFBADBA2658FFB8DC43580EE2FDD117E01E2D5EFBC6460727F06CD4618FF4060`|
|Controller/Test-Combined.ps1|`AF87FF19BA3465DFA5353563F34953A535EBF7D9CC9F6069857E47667FCA0146`|
|Controller/Test-Dispatch.ps1|`22280254427D555176CD1AE07908BB627255A02A37012ED0ABCAF45E53FCA9A8`|
|Controller/Test-Recovery.ps1|`98607ED3A050F7D4A0FB36927B7C92085344AB59429B3209D7A59ADB11B97738`|
|Controller/Test-Refusal.ps1|`FAEA9955307F8A000B7A92885F825B8FADD773AD5C52B32429C6FD37502D26DD`|
|Controller/Test-Session.ps1|`D1B31A0853D543EED4B34F54D00E7F828DD2442B64F1FA0A104C536EDEEA5F44`|
|Controller/Test-Wire.ps1|`E4EDEA913F56105C56722B0DAD0A1A3529313D8F8E775FB49A2B83A4C5364CD5`|
|Controller/HandoffFixture.cs.txt|`7F32437837BB88C4CD1A24E0CF7C04F9A75CFEF9709CCCEBD811887D0F8966CB`|
|LalaDevelopmentTools.csproj|`053EB5570D95FE18384CEEAC0CD30C07801BC6FDCA6CD4FBF942C6EEB4A24777`|
|Observation.cs|`4B0512064769086DD79F8D178C062F1E6631908EEED2164A6E4F351F3CF44DFD`|
|Test-Offline.ps1|`D0CDD1CCFC15022D3EDA47E6F115EEE9F452337AE1E49BCB1F4B907614F53648`|
|TrialExchange.cs|`38A04BFF57B37E17CC181C66996828F00D1929E262CED7B74D5C09718A9C8249`|
|Forwarding.ps1|`4566A69073E36AAD7B09C984725403BA60A6E4D712DCCB6C622C9EC7D81E8B0D`|
|PairGuard.ps1|`094D1C61F0C9A885226F5F55D85EEB0BA4917AD10653D5A5DE68205484D77B7B`|
|Controller/CampaignSpace.cs.txt|`4730715F6C1D1296EDD83BE323044EF49F91F16C841CBA26848457CE406A934D`|
|Controller/Lifecycle.ps1|`9E448F4ED8C7A179262B7F1D2BC4AF09003C07FBFEC901097372EA28CA88DD2A`|
|Controller/WindowsExchange.cs.txt|`865A4F828573A29F651DE80B7E62DEB8CE97CBEA91A2289F5BB1DB124BB76191`|

## Disposition

Retain the exchange correction for owner review. Hold idle job compatibility. Request separate scope for the guard exit race before restarting the clean count from zero. No authority for installed work follows from the exchange results.

STOP is irreversible and withdraws dispatch. Retain one second for unresolved identity, two seconds from dispatch for a verified launcher, original playback, intermediate Live, return and settlement limits, 90/120-second campaign caps, graceful closure at STOP +0–3 s and verified emergency action and independent exit checks only until +6 s. Unconfirmed safety remains unresolved and holds the claim. No retry.

Windows endurance remains open. 002IB is unqualified. Paired runtime, unattended operation, 002J and 003 remain on hold. Next independent WORKFLOW number 003. Preserve both branches and worktrees, draft #1021, accepted baselines, the existing conversation and all private evidence.
