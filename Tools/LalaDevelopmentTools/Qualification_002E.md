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
