# WORKFLOW 002E — Passive Replay Observation and SDK Qualification

[002D baseline](../../Docs/Reviews/2026-12-25_Workflow_002D/README.md) · [Five-property contract](../../Docs/Subsystems/Developer_Tools/Development_Plugin.md) · [Default one-pass protection](../Snapshot/README.md#one-guarded-test-pass)

## Offline decision

Reuse the accepted 0.1.0.0 x86 DLL from source `99baf4207bdfe92d5bb5e37a52c3f821e39cfc4a` under [#1021](https://github.com/Lalabot77/LalaRaceAssist/pull/1021) at `1346d68679ba07bed9971ed0489b815fe6c01649`. SHA-256 `AA95D245357A6F718434FC7D83008DF6A1067FC5033F1DB096D001058C7E416C`. Private build, removed copy, separate 002E copy, release output and dependency hashes checked. No source, project, property or logging changes. Reused 002D compilation. Offline lifecycle, freshness, failure, both parser paths and default guard self-test passed again.

|Evidence|What it establishes|Limit|
|---|---|---|
|[Vendor SDK guidance](https://github.com/SHWotever/SimHub/wiki/Plugin-and-extensions-SDKs) and installed PluginSdk|The supported scope follows examples. DataPluginDemo uses the supplied DataUpdate frame with null checks. The 46 inspected source and text files outside bin and obj contained no GameManager, ReplayMode, ReplayStatus or RequestedReplay reference.|No documented manager read thread or lifetime found.|
|Public metadata on 9.13.11|PluginManager.GameManager, IGameManager.ReplayMode and GetReplayStatus are public. ReplayStatus exposes FileName, Position, TotalRecords, HasTimestamps, UseTimestamps, IsPaused, ReplaySpeedMultiplier and PropertyChanged. Application exit notifications exist.|Accessibility and events establish no safe acquisition, replacement, snapshot consistency, nullability, notification thread or shutdown ordering.|
|Existing observer|Only the supplied callback can provide a normalised frame. A missing callback manager, frame or value is distinct from a recognised string. Samples expire on read after two seconds.|No direct game manager acquired or retained. No status reads or subscriptions. A sequence change proves a callback sample only. Native iRacing replay is distinct from SimHub transport.|

Before a manager extension, establish whether third-party access is supported, which thread can obtain the current manager and read status, when references can change or become null, what happens while idle or paused, and how shutdown invalidates reads. Neither a property callback, the UI dispatcher nor DataUpdate is assumed safe for arbitrary manager calls. Do not infer a conditional write or a safe return-to-Live setter from getter availability.

## Single-pass plan

Revalidated all three SHA-256 values against 002B for IRacing `20260616_133857.telemetry`, McLaren 720S GT3 EVO, spielberg gp, Pit Entries, 16 June 2026 13:38:57. The 236,505-byte index has a five-byte prefix and 9,460 inferred 25-byte records with increasing trailing seconds. One-based entries 300, 600, 900 and 9,460 give 4.9828521, 9.9820205, 14.9822287 and 158.2704278 seconds. The 2,779 screen captures are separate. Compare position deltas with indexed time subject to display refresh and frame numbering.

Require physical owner supervision before reserving. Apply [closed-host protection and recovery](README.md#temporary-qualification-and-recovery). Wait for activation and plugin-manager recreation to finish. Establish the original process, Live, Snapshot OFF, observer version and sequence. Prepare Available properties once and inspect the exact Manager row before arming. Use the default guard with two healthy workers and growing CSVs, one pass, 90 seconds, no extensions. No Snapshot, seek, pause, dispatch, automation of Live or second attempt.

Start through the Manager by arm +15 s. Observe Replay Controls, advancing position, recorded timestamps, 1× and property values using timed window observations. Owner selects Live around playback +15 s, immediately on uncertainty. Target acknowledgement within 10 s. Intervene by the earlier of playback +25 s and arm +40 s. Treat any uncertainty about identity, progress, timing, access, guard health, Snapshot or acknowledgement as an abort. Prioritise manual intervention and normal shutdown. Preserve five seconds of settling and the reserve delay.

Compare fresh native log boundaries from the workers' offset with visible state, Controls disappearance and post-Live samples in the same process. Distinguish event time, receipt and capture intervals. No exact input latency without an independently timed click. Verify both results, stderr, Final Exit and process absence. Remove the verified DLL only when closed and reconcile attributable differences before release.

## Result · 25 December 2026 · owner review

**Manual return to Live and protection passed. Development observation was partial.** The owner confirmed supervision before [acquisition](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8075036656), operated Live and confirmed the selection. [UKSIM released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8075147333) after reconciliation. The only authorised pass is consumed.

The licensed 9.13.11 host began closed. Only the hash-matched development DLL was installed. Enabling it recycled the plugin manager as expected. Lala Race Assist reinitialised and the development instance reported Started once. No simulator session was active. The same process, start time and main window covered setup, replay and return. Both default workers followed the same new log offset. No controller, capture action, seek, speed change, rearm or second pass.

### What was visible

|Phase|Host evidence|Development observation|
|---|---|---|
|Idle Live after activation|Live selected, waiting for data, GameRunning 0, IsGameReplay False, GameData.ReplayMode null, rolling Snapshot OFF.|Available True, version 0.1.0.0, NoFrame / Unknown. Sequence 69, then 254 before arming.|
|Active playback|Native Replay and game connection. Selected Manager row and separate Controls matched the McLaren, Spielberg, Pit Entries and 9,460 records. Visible Replay, recorded timestamps and 1×, advancing position.|Controls covered the value column in all five active main-window captures. A dashboard also obscured DataCore values. Cannot read active sequence, state or FrameMode from the labels.|
|Manual return|Owner selected Live. Native Live at 19:56:45.593 UTC, disconnect one millisecond later. Controls last observed at 19:56:44.493–44.610. Absent on the next enumeration, with Live selected on the original main window.|First post-return capture at 19:56:45.621–46.060 showed sequence 322 and NoFrame / Unknown. Exact change time unobserved.|
|Post-transition|No Controls or further progress visible. GameRunning 0, IsGameReplay False, rolling OFF. **DataCorePlugin.GameData.ReplayMode still displayed Replay** through the final observation, including a sample more than three seconds after native Live.|Sequences 325, 328 and 330, still NoFrame / Unknown. Matching Ended at 331. No positive Live value.|

The retained DataCore display conflicts with the current UI and native boundary. It cannot establish ongoing playback or completion. Its retention mechanism is unknown. It cannot be substituted for a contemporaneous NewData value. The development sample count cannot reconstruct past values. As a consistency check, the paired Started and Ended records bracket 331 samples. Even allowing 151 s before Replay and 6 s after Live, a single uninterrupted observer at a minimum half-second spacing could fit at most 303 + 13 samples outside playback. This supports sampling during replay if the host clock was stable and callbacks were serial as expected. It gives no direct sequence reading or mode during playback. No manager mode, recording filename or ReplayStatus was read in any phase. No independent plugin confirmation of playback, loaded file, progress or Live. Native simulator replay remains a separate question.

### Timing and recording evidence

The unique Manager row showed 16/06/26 13:38 and 2:38. The revalidated family, selection, car and track in the fresh log, Controls description and full range 0–9,460 corroborate the requested recording. No filename was present in the fresh log tail. File identity is corroborated externally without a direct loaded-path read.

|Replay Controls observation interval (UTC)|Position of 9,460|Index seconds assuming one-based display|
|---|---:|---:|
|19:56:32.408–32.533|204|3.3872|
|19:56:33.469–33.590|268|4.4494|
|19:56:37.594–37.706|514|8.5484|
|19:56:41.659–41.777|759|12.6322|
|19:56:44.493–44.610|929|15.4654|

The index advanced 12.078 s over 12.081 s between the first and last capture midpoints. The capture brackets alone allow about ±0.121 s on that elapsed interval, plus display refresh and frame convention uncertainty. Treat this as corroboration of recorded 1×, without assuming a precise frame clock. The host was approximately 142 seconds short of indexed EOF on return.

Times use the same UKSIM system clock on 25 December (local GMT, UTC+0). Observation brackets are wall-clock intervals around window reads. The replay index measures relative elapsed time only. Worker deadlines use their own monotonic clocks.

|Event|UTC|Interpretation|
|---|---|---|
|Default guard invocation|19:56:21.966|90 s budget. Both ready and both CSVs grew from one to two rows before play.|
|Manager play input issued|19:56:29.001|One deliberate UI selection.|
|Native Replay / first log receipt|19:56:29.103 / 29.158|7.137 s after guard invocation.|
|Native Live / first log receipt|19:56:45.593 / 45.621|16.490 s of native replay, 23.627 s from guard invocation. Both intervention limits met.|
|Plugin manager stopping / Final Exit|19:56:50.758 / 51.829|5.165 s settling to manager stop, 6.236 s to Final Exit after native Live.|

The read-only log tail polled at about 100 ms. Replay and Live became visible to that reader about 55 ms and 28 ms after the logged events. These delays include scheduling and buffering. **The owner's physical click was not timestamped.** The observed change fits the 10 s target, but precise click-to-acknowledgement latency is unmeasured. No second replay or restart appeared.

### Verification and recovery

1. **Compilation · reused PASS.** Accepted 002D Visual Studio MSBuild Release x86, .NET Framework 4.8, C# 7.3. No executable changes or rebuild.
2. **Automated logic · PASS.** Offline lifecycle and parser fixtures, default guard self-test and both actual development log messages checked against default and successive parsers.
3. **Static/integration · PASS within scope.** Verified reference and host identities, recording family, monotonic index, production separation, no new SDK calls, transport writes or control actions. No production packaging run.
4. **Manual UKSIM · PASS for supervised transport, termination and restoration. PARTIAL for frame observation.** Unchanged default primary and reserve each recorded 22 monitoring rows, maximum interval below 1.12 s, empty stderr and returned to Live with exit=True. One fresh Replay, one Live, no restart, no relevant exception and actual process exit. No change to the five-second wait or reserve delay. Development callback statistics were 10,060 calls and 6.895 ms cumulative across the enabled lifetime. No active-only performance claim.

The temporary DLL was removed while closed and retained privately. Preserved and restored 53 attributable files including activation, caches, backup rotations and the iRacing datastore changed at replay entry. All 3,496 protected paths and hashes matched. Engineer 003F remained unchanged. Both Snapshot destinations matched (four files), with no Snapshot log activity or evidence of capture. The 147-entry recording inventory matched by path, length and write time. Reused 002D independent restart evidence for the identical DLL and restored baseline. No additional host launch. Raw captures, logs, worker evidence and recovery material stay private.

### Decision for review

Accept the supervised manual route and the negative observation finding only. For a separately authorised 002F, first make active frame evidence readable independently of window placement, for example a bounded in-memory observation history with one safe summary after retirement. Recheck both guard parsers and distinguish absent frames from retained values. Resolve supported manager access and positive idle acknowledgement before considering writes. Require independent recording identity, fresh progression, operator and guard protection, verified thread and transition semantics, refusal while recording or in a genuine session, and measured independent Live confirmation before any explicit SDK request test. No further implementation or replay is commissioned.
