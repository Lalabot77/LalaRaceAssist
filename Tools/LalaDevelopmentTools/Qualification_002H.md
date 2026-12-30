# WORKFLOW 002H — Post-Termination Lifecycle and Repeatability

**OWNER REVIEW · Laptop transport and recovery PASS · [runtime released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8095018081).** The approved pair is complete. Replay Controls persisted after Live but did not prevent a second recording. Independent window dismissal remains unverified. No repeat, deployment or merge authorised by this result.

## WORKFLOW 002H — Command Centre Runtime Allocation

On 26 December 2026 the owner approved the [unchanged guard plan](#proposed-independent-guard) at [90d712de](https://github.com/Lalabot77/LalaRaceAssist/commit/90d712de4d5a215a05ae06583a70d50839837390) for one supervised laptop campaign. [Exclusive acquisition](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8094810188) used the [refreshed 2,015-file baseline](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8094657275), preserving the intervening session and the earlier backup. The [offline build and tests](#workflow-002h--laptop-recovery-and-continuation) apply unchanged.

The installed 9.13.11 UI showed Licensed and Live. Activation recycled the plugin manager before arming. The original G plugin showed Loaded and Monitor Ready. The 0.4.0.0 DLL matched the published hash. One Started instance matched the private header. Its idle sequence advanced from 57 to 81 with observed manager Live, no frame and absent status. Snapshot stayed off. The owner confirmed continuous supervision and subsequently confirmed no intervention. Both guards reported ready against the same process, start time and log offset with advancing heartbeats before the first permission. Each recording was started manually in Replay Manager.

### Two SDK returns in one host

|Evidence · UTC|Spielberg · Pit Entries|Zandvoort · 10:42 recording|
|---|---|---|
|Independent gate|14:08:24.591|14:09:09.324|
|Native Replay|14:08:37.732|14:09:19.886|
|Start after gate · limit 15 s|13.141 s|10.562 s|
|Recorded 1× samples|601–620 · 20 rows|683–701 · 19 rows|
|Strictly advancing position|12 → 612 of 9,460|24 → 599 of 83,938|
|UI dispatcher Invoking → Returned|Once at sequence 620|Once at sequence 701|
|Native Live|14:08:47.951|14:09:30.045|
|Replay to Live|10.219 s|10.159 s|
|Game disconnected|14:08:47.953|14:09:30.052|
|Next manager Live with absent status|621 · +0.502 s|702 · +0.490 s|

Both workers captured the same four fresh native lines in order. Each journal is an independent reading of the same log. The two event exports each contain one admission, invocation and return. Native Live and invocation coincide within the log’s millisecond resolution. Their sub-millisecond order cannot be resolved. Both workers received the Live lines after invocation. The subsequent callback samples independently showed clearance. Position was absent throughout both Live intervals. No wrap or unexpected restart appeared.

Rows 621–682 remained clean Live. The second permission followed the baseline at 622, a fresh nonce receipt and a separate acknowledged gate. The second status identity changed and all recorded file, car, track, reader, length and playback checks matched the new recording. The same host process, main window, plugin instance and manager persisted. All 711 rows were contiguous, without field faults. The largest observed sample interval was 0.772 s. All ten final rows remained Live with absent status.

**Timing caveat.** The 31.935 s between Live 1 and Replay 2 exceeded the 15–20 s target. Only 3.065 s remained before the 35 s cap. Both starts and both terminations met their hard limits. Maximum worker heartbeat intervals were 1.110 and 1.153 s. Both workers reported campaign complete with exit confirmed about 71.45 s after arming, within 120 s. Neither the approved budgets nor the guard implementation changed.

### Replay Controls and host presentation

After Live 1, Replay Controls was still enumerated. The main window highlighted Replay even though the footer showed Waiting for data and the manager reported Live. Replay Manager reopened with the first Controls window still present. Selecting the second recording produced a different Controls window identifier. It showed the Caterham at Zandvoort with 382 of 83,938 records, replacing the earlier Spielberg display of 414 of 9,460. Both showed 1× with recorded timestamps. No dismissal or extra Live assignment was needed.

After Live 2 the second Controls window was still present at inspection, with Replay highlighted on the host and manager Live at sample 702. Neither window remained after exit. DataCore continued reporting Replay throughout all 72 post-stop Live samples. The retained UI and DataCore value cannot independently establish active playback. No claim about automatic dismissal, longer sessions, general reliability or production replay authority follows. CORE 025 retains that investigation.

### Closure and recovery

The guards allowed the five-second final settle. Ended matched all 711 samples, followed by Final Exit at 14:09:35.766. Both worker error streams were empty. No shared-log error or exception was found. Two Pit Entry Assist warnings concerned the missing Zandvoort marker. Strategy logged unavailable inputs during transitions. Neither interrupted playback.

Archived the matching DLL, six private observer files, worker evidence and session changes. Reconciled 58 campaign files including one new activation backup. The independent licensed restart without Development Tools showed G loaded and Monitor Ready, ran 656 callbacks and exited normally. Reconciled 49 restart changes. Each check matched the refreshed 2,015 protected hashes, both Snapshot destinations, all 12 Engineer package files, 156 replay inventory entries and six selected recording hashes. The laptop was left closed with the original G candidate. Earlier copies remain private. UKSIM remains unverified. Retain both branches, G and F holds and draft #1021.

[002G](Qualification_002G.md) is accepted within scope at `3045374729fd0f142129be62b5b764aa5dc7c933`. Its single Live request stopped playback. The owner reported that Replay Controls appeared to close with SimHub. This left the next load in the same process as the question for 002H.

## WORKFLOW 002H — Laptop Recovery and Continuation

**Historical offline checkpoint · 26 December 2026.** The [desktop checkpoint on #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8094111086) and [draft #1021](https://github.com/Lalabot77/LalaRaceAssist/pull/1021) agree with the fetched branch and PR refs. Both 002H commits descend from accepted 002G. The laptop worktree on `codex/881-workflow-002h-laptop` starts at `d40dc244a55991d714696dc890d72d88df25d59d` and retains the implementation at `ab57d61448dd93676ad4d39cbc04ce8bd17b47e8`. No change to the guard, SDK operation or production behaviour. No desktop access, recovery or release inferred.

1. **Compilation passed.** Visual Studio MSBuild 18.12.3, Release x86, .NET Framework 4.8, C# 7.3. Zero warnings and errors. The single 27,136-byte DLL matches the 0.4.0.0 hash below.
2. **Automated logic passed.** Repeated the [offline suites](#verification-and-decision) including the accepted guards and 19 Python tests. An additional local simulation used two separate PowerShell jobs with a temporary log and process doubles. Both worker loops read the same four native-format events, accepted the explicit second gate and completed after the five-second settle. The simulated playback intervals were 10.017 and 10.020 seconds with 16.107 seconds between them. The simulation supplied the plan directly. Real worker launch, host binding, UI and exit remain untested.
3. **Static and integration checks passed within scope.** Installed SDK identities match the [reference list](README.md#build-and-verify-offline). IL shows one ReplayMode setter and requires 32-bit execution. The production project, dashboards and Snapshot tools match the main baseline. Both [recordings](#candidate-and-recording-checks) match the admission fields. Every indexed timestamp increases and each offset is in range. The margin at playback +25 s is 133.270 s and 1,384.049 s respectively.
4. **Manual laptop runtime at this checkpoint.** No allocation, installation, host launch, playback or SDK call. The last local startup log identifies licensed SimHub 9.13.11 and a normal exit. Verify current activation in the UI after approval. The closed host has normal exit enabled, both Snapshot switches off and no installed Development Tools DLL.

The [held Race Engineer G installation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7925752809) matches its retained Release build from `c16987be`. LaunchPlugin.dll 1.1.0.0 SHA-256 `4D78AF546CE9D03B699B848D5754FBC57978367715FE47DEF36155FD66E04FAD`. All 12 Engineer files match the Git package. Preserve the F and G holds. The laptop has nine Lala dashboard and overlay folders including IdleLala, with no separate DEV or PREVIEW folder observed. Keep the laptop baseline independent of desktop DASH changes.

Verified 2,013 private recovery copies covering the installed candidate, settings, activation, bindings, profiles, learning, histories, logs, dashboard and overlay files. Checked both Snapshot destinations, including preservation of historical rolling files through the log backup. Inventoried 156 replay files including 45 complete iRacing families and repeated all six selected hashes. Revalidate under exclusive allocation before deployment. Refresh protection on any drift.

**Original request, subsequently approved and consumed.** Approve the [existing pair guard](#proposed-independent-guard) for one locally supervised laptop campaign with the 35-second intermediate cap and 120-second absolute limit. Recheck #881 for laptop contention, current owner presence, single-display access to Live and both manual selections before arming. Abort if the retained controls obscure verification or safe intervention. Record window behaviour separately from fresh manager Live, status clearance and both independent native journals. Reconcile against the laptop baseline and verify a restart with the original G installation and no development DLL. No repeat or merge.

## Candidate and recording checks

[Build and recovery instructions](README.md) · [observation contract](../../Docs/Subsystems/Developer_Tools/Development_Plugin.md) · [host protection](../../Docs/Internal/SimHub_Replay_Testing.md)

* Source `ab57d61448dd93676ad4d39cbc04ce8bd17b47e8` · LalaDevelopmentTools.dll 0.4.0.0 · SHA-256 `9FCD857B7A3EBEE17DA754092A20A1B6EABF6512EEC5DED082D5666C6DD356E6`.
* Release x86, Visual Studio 2022 MSBuild 17.14.60, .NET Framework 4.8, C# 7.3. One 27,136-byte DLL, no warnings or errors. Separate bin and obj. Previous builds and raw evidence retained privately.
* Verified the three files per IRacing recording against the prior inventory, inspected metadata and timestamp indexes and compared repeat SHA-256 measurements. Retain the six exact hashes privately. Recheck before use and after recovery.

|Order and recording|Car and track|Description|Indexed records|Indexed duration|Time near record 600|
|---|---|---|---:|---:|---:|
|1 · 20260616_133857.telemetry|McLaren 720S GT3 EVO · spielberg gp|Pit Entries|9,460|158.2704278 s|9.982 s|
|2 · 20261005_104221.telemetry|Caterham 420R · zandvoort 2023 gp|empty|83,938|1,409.0488363 s|10.117 s|

The second is [R01](../../Docs/Internal/Replay_Matrix_2026-12-14.md), a previously exercised standing grid. Select the 10:42 entry on 5 October, duration 23:29. Avoid the similar 10:11 entry. Its initial race session clock can be a sentinel. Use recorded timestamps, index and position for progress. Both have over 130 seconds of margin at a 25-second intervention. No seeking, acceleration, EOF or loop.

## Two independent permissions

[LiveTrial.cs](LiveTrial.cs) keeps separate trial objects for the entire instance. Each owns its marker, timing, progress, consumed flag, dispatcher callback and journal. The eight passive properties are unchanged. No action, replay start, controller or additional SDK setter. The sole operation remains `game.ReplayMode = ReplayModes.Live` on the WPF dispatcher.

1. Confirm the current instance from Started and its private pending header after activation settles. Check advancing Sequence, Observed manager Live, Absent status, no frame and no simulator. In that evidence directory, create an empty `<instance>.1.arm` with exclusive create only after both workers are ready. No wildcard writes.
2. Each request claims its own marker as .used on departure from idle. Require a fresh empty file (at most 15 s), expected file and metadata, manager continuity, early position ≤65, full range, timestamps in use, 1× and unpaused. Require matching Replay samples, advancing position near 60 records/s and stable status. At roughly 10 s from the first sample, consume once, queue and revalidate references, mode, status, identity, progress, simulator absence, age and shutdown. A return from the setter gives no independent acknowledgement.
3. Trial one must have returned before the next sample. Require two consecutive clean Live samples on the same manager with absent status and frame, no faults and gaps below 1 s. Retire the first trial. Only then can the plugin issue `<instance>.2.<nonce>.ready`. A rejection, delayed dispatcher or failed baseline blocks the second request. Lost eligibility before tracking withdraws the receipt where possible. Treat a receipt as historical evidence until current Live is independently checked.
4. After the independent second gate below, check the same instance, current clean Live and unique fresh receipt again. Explicitly create the matching empty .arm sibling. Successful entry moves .ready to .accepted. No automatic rearm. Repeating the first marker cannot authorise the second. Abort on any uncertainty.
5. End retires both trials and exports separate .events.csv files alongside the instance observation CSV. Require one Invoking and Returned per trial, matching sequences, no faults and both independent acknowledgements. The first sample plus 2,048 most recent samples covers the 120 s window (at most 241 samples at 2 Hz). Confirm continuity across both cycles. A crash can prevent export.

## Proposed independent guard

This section preserves the approved procedure for review. The allocation was consumed.

The [default worker](../Snapshot/ReplayGuard.ps1) closes on Live 1. The [successive parser](../Snapshot/Campaign.ps1) requires real Snapshot activity, file checks and finish evidence. Neither protocol fits this Snapshot-OFF pair. Leave both unchanged. [PairGuard.ps1](PairGuard.ps1) and [PairState.ps1](PairState.ps1) isolate the two-worker design, native log monitoring, heartbeat, normal close and reserve strategy. No fake race or capture events. Neither worker reads plugin acknowledgements or needs a chat turn for protection.

After approval and [closed-host protection](README.md#temporary-qualification-and-recovery), verify the licensed installation, original candidate and no owner or simulator activity. Install only the matching DLL, activate in idle Live and allow manager recreation. Confirm the original process, normal exit setting, host responsiveness, candidate load, Snapshot OFF, monitoring and both manual selections prepared. Brief the owner before arming. Use PowerShell 7 from the repository root with a verified PID and a new absolute private guard directory.

* Initial arm A — `& ./Tools/LalaDevelopmentTools/PairGuard.ps1 -HostId $verifiedPid -Evidence $guard`. Confirm both PIDs, ready records, growing CSVs and empty error streams. Arm trial one separately and start manually.
* Each hidden process checks executable path, PID and start ticks. Both consume the same fresh byte boundary on independent streams. Require exact, increasing native mode lines after arming, at most 2 s old. Charge delivery delay against deadlines. Preserve partial lines. Poll near 100 ms, sample process memory about every second and check peer heartbeat after 5 s with a 5 s freshness limit. Scheduling and disk stalls can delay detection.
* Intermediate Live — confirm original responsive process, native Live in both journals, no continuing progression, manager Live, absent status and trial readiness. Record whether Replay Controls remains, updates or obstructs selection. Dismiss manually only if essential and safe, record any intervention. No repeated Live assignment. Select the verified second recording.
* Second gate B — `& ./Tools/LalaDevelopmentTools/PairGuard.ps1 -AllowSecond -Evidence $guard` once during clean Live. This requires matching first-cycle journals and healthy workers. Both must acknowledge the same new monotonic gate and leave at least 4 s to start. Check remaining time, arm trial two separately and start manually. Stop if time is insufficient.

|Expected native sequence|Strict deadline from shared monotonic origin|
|---|---|
|Idle → Replay 1|Before A + 15 s|
|Replay 1 → Live 1|Before the earlier of Replay 1 + 25 s and A + 40 s|
|Live 1 → second gate → Replay 2|Target 15–20 s after Live 1. Before both Live 1 + 35 s and B + 15 s. The extra 15 s accommodates manual selection and cross-checks.|
|Replay 2 → Live 2|Before the earlier of Replay 2 + 25 s and B + 40 s|
|Live 2 → settle → normal close|Observe for 5 s after receipt. Absolute guard limit A + 120 s throughout. No deadline extension.|

Owner watches continuously and selects Live at about 15 s **on either playback** if termination is unconfirmed, immediately on uncertainty. Abort on fallback, identity or timing mismatch, loss of supervision, stalled progress, interference, missed acknowledgement or inability to establish a fresh Live baseline. Intervene before the applicable hard boundary. Never proceed after a failed first cycle. Do not wait for a message.

Workers reject out-of-order, duplicate, stale, unexpected Record, restart, extra playback, Snapshot activity, peer loss, clock divergence over 1 s and missed deadlines. Failure triggers immediate normal closure of the bound process only. After successful settling the primary requests close and the reserve waits up to 12 s for exit before backing it up. Each may request normal close twice with 10 s exit waits. Exit verification can outlast the monitoring budget. Never force exit or accept unknown dialogues. Supervision covers worker startup failures, blocked processes, unknown UI and conditions invisible to the native log.

## Verification and decision

* **Compilation** passed as above.
* **Automated logic** passed [offline fixtures](Test-Offline.ps1) including 18 one-shot and 15 pair cases, invalid baselines, stale or replaced inputs, pending work, shutdown, permission expiry, two histories, rollover and 12 development log samples against three parsers. [Pair tests](Test-PairGuard.ps1) covered both transitions, held first Live, missing events, wrong order, log splits, deadlines, lost peer, changed process and closure on doubles. Existing guard self-test, campaign suite (817 splits) and 19 Python regressions passed.
* **Static and integration** checked output references and setter, independent packaging and unchanged Snapshot guard sources. Worker logic was simulated before the supervised run.
* **Manual runtime** passed for the [authorised laptop pair](#workflow-002h--command-centre-runtime-allocation). The desktop checkpoint reported zero campaigns and no allocation. Independent window dismissal remains open.

Require two distinct advancing recordings in the same process, exactly one SDK request each, independent native Live twice, manager Live with status cleared and progression stopped each time, no stale first context, fallback or restart. Compare both native journals, receipt times, host log, properties, owner evidence and callback CSV with sampling uncertainty. Report window behaviour separately. Retention alone does not fail transport.

Verify both worker outcomes, process exits, Ended, Final Exit, export integrity and exceptions. Follow the linked recovery procedure against a **fresh machine-specific** baseline including installed DASH, DEV/PREVIEW and ENGINEER assets where present, candidates, settings, bindings, profiles, histories, learning, both Snapshot locations and recording inventory. Remove only the verified development DLL while closed. Restore attributable changes, verify production-only restart and shutdown, reconcile again and release immediately on #881. Preserve incomplete evidence on failure. No second campaign. CORE 025 retains production authority. Defer 002I until review. Next independent number 003.
