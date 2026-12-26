# WORKFLOW 002G — Experimental Explicit SDK Return-to-Live Qualification

[Draft #1021](https://github.com/Lalabot77/LalaRaceAssist/pull/1021) continues [002F](Qualification_002F.md) at `7c67e568d72cdb760f87e307ce1d2bc10ff927ad`. Retain its failed desktop click and missed intervention boundary. The experiment addresses exactly one local Live request, without any playback startup, retry, general action or external controller.

## Candidate and offline evidence

Source `50c4dda50b3971828c66852fcd12a1b3b3f19384`, 0.3.0.0, SHA-256 `36DF4E7773E5CEBB69A3370C44627B3D1F1C13A6FC5B08CA47906895E4113B96`. Visual Studio 2022 MSBuild 17.14.60 Release x86, .NET Framework 4.8, C# 7.3. Zero warnings and errors. One 25,088-byte DLL. Preserved both earlier binaries. The compiled member list includes the intended ReplayMode setter and BeginInvoke. No other transport write, deployment target, production dependency or guard edit.

The [isolated fixture](Test-Offline.ps1) uses a simulated dispatcher, clock and SDK. It covers 18 trial scenarios including absent and expired permission, wrong identity, invalid mode and progression, paused or wrong timing, missing status, replacement, shutdown, stale dispatch, exception, single execution and a setter that returns without stopping playback. A failing gap test led to rejecting intervals of one second or longer. The final suite passed, including 002F observation, rollover, callback and disposal checks. No new shared log vocabulary. Both guard parser paths ignored all 12 fixture lines and accepted native controls.

## Scope and admission

- Disarmed on each Init. Authorised only with the [protected original host](README.md#temporary-qualification-and-recovery), confirmed supervision and both healthy independent default guard workers. Verify idle Live, Snapshot OFF, no simulator, correct instance, private pending file, exact recording hashes and fresh guard log offsets first.
- For this experiment only, a new empty instance-specific `.arm` file beside the private pending file creates one opportunity. It is local operator intent, not authentication or proof of guard health. The first departure from idle claims it by rename to `.used`. Entry requires a marker age of 0–15 seconds, recent clean idle, matching manager and an early position (0–65). No persistent toggle. Archive either file on recovery. A new instance cannot reuse it.
- Require advancing 002F observations with matching Replay sources, the same status object, exact authorised basename and IRacing metadata (McLaren 720S GT3 EVO, Spielberg GP, Pit Entries), 9,460 records, full range, recorded timestamps, unpaused 1× and progression consistent with ~60 records/s. Reject read faults, large gaps and contradictions. DataCore is an entry cross-check only. The host GameRunning flag rises during playback. Check the actual iRacing simulator process independently.
- Target the first eligible callback 9.65–11 seconds after the first accepted Replay sample at positions 550–690. Consume permission before asynchronous WPF dispatch. The existing application dispatcher avoids invoking the setter inline on a telemetry callback. No synchronous cross-thread wait. This is an experimental context. Recheck instance lifetime, dispatcher, simulator absence, current manager, status identity, metadata, timing, position and mode on the UI thread. Reject stale work over one third of a second old, elapsed marker budget of 30 seconds, or observed shutdown. No atomic SDK compare-and-set exists here. Last-moment races remain possible.
- Assign only `game.ReplayMode = ReplayModes.Live` once. A setter exception, delay or missing acknowledgement never authorises another request. No retry on a later replay. No progress without callbacks. No SDK write is supported outside this supervised test.

## Evidence requirements

The [observer](../../Docs/Subsystems/Developer_Tools/Development_Plugin.md) retains the eight existing properties and adds Reader to its private sample CSV. The instance-matched events CSV records UTC, monotonic elapsed milliseconds, sample sequence, managed thread, event and exception type. Armed denotes plugin acceptance of the marker. Separate recording confirmation, queue, refusal or admission, invocation and return or fault from the subsequent sampled observations. Normal End writes both files. A crash, hang or failed export can lose evidence.

One guarded pass only. Start within 15 seconds of guard arming (90-second absolute budget). Use manual Replay Manager selection. Owner selects Live immediately on uncertainty or at about playback +15 s if still playing. Intervene by the earlier of playback +25 s or arm +40 s. No seeking, acceleration, EOF, rearming or automatic retry. Preserve the five-second settling interval and reserve delay. Require a fresh native Live event after invocation, observed manager Live, absent status, no progression or restart, Replay Controls gone, original process continuity, no owner fallback, both guard outcomes, clean exit, removal, production-only restart and reconciliation. A return from the setter alone cannot qualify termination.

## UKSIM result · 26 December 2026

**OWNER REVIEW · PARTIAL.** The SDK assignment stopped the observed telemetry playback. The owner confirmed no manual Live selection. Replay Controls stayed visible briefly and appeared to close at the same time as the main SimHub window. This is a visual estimate. The exact window close order was not measured. That failed a required acceptance criterion. The window could still be enumerated more than four seconds after native Live. Host exit cannot qualify independent dismissal.

One pass used under [exclusive allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8081841818). No retries. The original licensed 9.13.11 host started from closed. Verified both plugins after activation recycled the manager, matching private pending header, no marker at idle, advancing idle observations, visible Live and Snapshot OFF. Confirmed current supervision before arming. The original process and main window persisted through the transition. Selected the recording manually in Replay Manager. The plugin had no playback-start capability.

### Recovered observations

|Sequence|Manager and status|Frame and DataCore|Evidence|
|---|---|---|---|
|1–350|Live, absent|NoFrame / Unknown, DataCore blank|Idle before playback. No setter event.|
|351–370|Replay, populated|Reported Replay, DataCore Replay|20 advancing samples. Positions 20 → 602 of 9,460.|
|371–380|Live, absent|NoFrame / Unknown, DataCore Replay|All ten samples have no recording or progress fields. No restart before exit.|

All 380 rows were consecutive and matched the instance and End count. Same GameManager, one populated status wrapper during playback, matching bracketing mode reads, no recorded faults. All active rows matched the authorised file, IRacing metadata, unpaused full range, recorded timestamp flags and multiplier 1. Replay Controls showed the expected Pit Entries description, 101/9,460, recorded timing and 1×. Index elapsed between positions 20 and 602 was 9.6997 seconds assuming one-based positions, versus 9.7028 monotonic seconds between samples. The verified index ends at 158.2704278 seconds. No seek, EOF or wrap.

### Timeline

UTC seconds within 01:59 on UKSIM, GMT. Times rounded. The instance CSV and events share a Stopwatch origin. Independent observers use wall-clock UTC. Do not subtract elapsed values with different origins.

|Event|UTC seconds|Observation|
|---|---:|---|
|Guard invocation / marker created|12.716 / 14.560|90 seconds, same original process and log offset, both CSVs growing before the marker|
|Play input / native Replay / log receipt|18.009 / 18.110 / 18.140|Native entry 5.394 seconds after guard invocation|
|Armed and identity confirmed|18.459–18.460|Sample 351, callback thread 68|
|Queued|28.163|Sample 370, position 602, permission consumed|
|Admitted / invoking / returned|28.16784|WPF application dispatcher thread 1. One setter, no exception.|
|Native Live / disconnect|28.167 / 28.172|Fresh Live event in the same logged millisecond as invocation, 10.057 seconds after native Replay|
|First receipt of Live|28.18215|About 14.3 ms after the invocation marker|
|Manager Live and absent status|28.67265|Sample 371, 504.63 ms after invocation on the common monotonic clock|
|Last positive window observation|32.509–32.525|Replay Controls and original main window both listed|
|Last manager sample|33.289|Still Live, absent status, DataCore retained Replay|
|Stopping manager / Final Exit|33.607 / 33.671|5.440 seconds to manager stop after native Live|

The queue-to-invocation interval was 4.18 ms. The monotonic marks surrounding the setter were 0.104 ms apart including instrumentation. Native log precision is milliseconds. The order of invocation and native event within that millisecond is unresolved. The first receipt is an observable delay including a roughly 40 ms polling cycle, scheduling and buffering. It cannot time the internal transition. The first subsequent sample also includes sampling delay (all gaps 500–551 ms). No intervening manual selection was reported. Together the native change, disconnect, manager samples, lost status and cessation of progress strongly support actual transport termination. They do not prove complete UI cleanup or repeatability.

### Verification and disposition

1. **Compilation PASS.** Exact independently built candidate above, installed and removed hashes matched.
2. **Automated logic PASS.** Isolated observations, bounded export, trial cases and both parsers as above.
3. **Static and integration PASS within scope.** Reviewed diff, dependencies, one setter, unchanged guard, no start path or production edits. Three recording hashes and original candidate verified. No production package built.
4. **Installed runtime PARTIAL.** Transport evidence positive. Replay Controls dismissal failed. No active-playback screenshot was used to trigger termination. No second attempt authorised.

Primary and reserve each captured 15 rows, maximum interval below 1.105 seconds, empty error files and returned to Live with exit=True. Final Exit and actual process and worker exits confirmed. Development callback total 20.546 ms over 11,568 calls, End 0.005 s. No relevant exception. The same Strategy capacity validation message occurred on disconnect in 002F. DataCore retention was reproduced and [referred to Dev Control](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8081722359) for separate CORE review.

Saved private logs, timestamps, event and sample exports, marker, binaries, backups and manifests. Removed the verified DLL while closed. Preserved and restored 78 attributable changes including settings and backup rotations. A fresh production-only host showed Lala Race Assist v1.1 Loaded and Monitor Ready, handled 1,493 callbacks, then exited normally without the development dependency. Restored 65 attributable restart changes. Both reconciliations matched 3,499 protected hashes, both Snapshot destinations (four files), retained dashboards, the installed ENGINEER candidate and 147 recording inventory entries. [UKSIM released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8081952281) closed and clear.

Recommend retaining the transport result and UI failure together. Before considering a controller, scope 002H separately to determine whether the remaining window is stale, which visible controls reflect Live, and whether a supported cleanup route exists. Preserve the guard, owner and a manual reference. Do not infer that another write or closing the window is safe. No further pass, campaign qualification or production merge.
