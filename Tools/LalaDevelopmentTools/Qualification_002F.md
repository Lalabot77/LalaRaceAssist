# WORKFLOW 002F — Experimental Replay SDK Access and Diagnostic Evidence Qualification

[Draft #1021](https://github.com/Lalabot77/LalaRaceAssist/pull/1021) continues reviewed 002E at `d74c705f02666aaad2d556ab1322f5c09ca282e6`. [002E](Qualification_002E.md) established manual termination but playback windows obscured active property values. The [0.2.0.0 observer](../../Docs/Subsystems/Developer_Tools/Development_Plugin.md) captures private sample history independent of visibility. The verified 0.1.0.0 reference from `99baf4207bdfe92d5bb5e37a52c3f821e39cfc4a` is preserved separately, SHA-256 `AA95D245357A6F718434FC7D83008DF6A1067FC5033F1DB096D001058C7E416C`.

## Experimental boundary

Sample the current GameManager on the same DataUpdate callback that supplies the normalised frame. Compare frame and DataCore independently. Read ReplayMode before and after GetReplayStatus and its public status fields. Keep only copied values plus weak identity references. The callback gives a testable existing context, without introducing UI dispatch or new threads. Operational behaviour remains experimental. No replay assignments, status changes, commands, playback actions or production dependencies.

## Verification plan

Use the [independent build](README.md) and synthetic fixture. Exercise null, faulted and replaced objects, changing mode, Record, Replay, retained status after Live, stale delegates, history rollover and recovery of the active row through normal End. Require that shared development log lines cannot trigger either guard parser. Verify idle manager behaviour and a completed private export before using a replay pass.

Require current physical supervision, exclusive allocation and closed-host protection. Revalidate the same three recording hashes, metadata and index as 002E. Use one fresh licensed process per pass, Snapshot OFF, both default [ReplayGuard workers](../Snapshot/README.md#one-guarded-test-pass) with a 90-second budget, growing CSVs and separate evidence. Start the matching Pit Entries row within 15 seconds of arming, with recorded timestamps and 1×. Owner selects Live at about playback +15 seconds, immediately on uncertainty. Target acknowledgement in 10 seconds. Intervene by the earlier of playback +25 seconds and arm +40 seconds. Keep the settling window and reserve unchanged. Require normal exit, full reconciliation and evidence review before considering another pass. Up to three attempts only where necessary.

## Production boundary

The 002E DataCore display retained Replay after native Live. The public display, plugin property lookup and frame are separate evidence sources. A displayed value alone establishes no production fault.

- `LalaLaunch.IsReplayActiveForSnapshot` reads DataCore ReplayMode with simulator playback fallback. Its transition flag contributes to live snapshot refresh, fuel-frame continuity and refuel-learning eligibility alongside session, telemetry and driver checks. A delayed edge could change which update is excluded. A retained mode alone does not establish a bad fuel write.
- `EngineerContext.Resolve` can classify a Replay string as replay while tracking simulator playback separately. Session identity and other required inputs still matter. Check the first valid frames after a genuine reconnection before inferring a live-session effect.
- `IsShiftAssistReplayActive` can contribute to optional replay audio suppression. This does not prove a missed alert. Review diagnostic suppression and telemetry freshness separately from audio. No direct evidence that this property alone enables or disables Property Snapshot recording.

No changes to Lala Race Assist, Snapshot routing, guard workers or release packaging.

## Offline qualification · 25 December 2026

Source `e7aa4730898f844aef35e85e38c2b6b3552f64b8`, Visual Studio 2022 MSBuild 17.14.60+43b635718, .NET Framework 4.8, C# 7.3, Release x86. Zero warnings and errors. One 19,456-byte DLL, version 0.2.0.0, SHA-256 `CE95F96B76D6E5616846DECB562D6FC32329DEC79A1AF48CC23B27077A12B5B0`. Verified the separate private copy and original reference. The compiled member list contains the expected read accessors and no transport setter or action registration. Production solution, project, manifests, release and ReplayGuard remain unchanged.

The isolated callback fixture recovered three ordered CSV rows with manager Live → Replay → Live, frame Unknown → Replay → Unknown and a retained post-Live status. Synthetic only. Additional cases covered absent and replaced managers and status objects, Record, out-of-range position, mode changes during reads, read fault isolation and retry suppression, stale delegates, failed export, rollback and disposal. The history test retained the initial sample plus 2,048 latest rows after rollover. Both guard parsers ignored all 12 fixture lines and their native controls still triggered. Default guard self-test passed.

The three recording hashes match 002B. The Pit Entries index still contains 9,460 increasing entries through 158.2704278 seconds. No installed qualification credit at this checkpoint.

## Idle Live experiment · 25 December 2026

Licensed SimHub 9.13.11, new verified process. Activation restarted the plugin manager and LalaLaunch initialised again. After activation the host was waiting for data, Live visibly selected, Snapshot OFF and GameRunning 0. Available Properties showed version 0.2.0.0, Available true and sequence advancing from 223 to 251. No playback, recording or guard arming in this check.

|State|Native evidence|DataCore|Callback|Manager|Status|File, progress, timing, pause|
|---|---|---|---|---|---|---|
|Idle Live|Live selected, no transition event required or credited|UI null, CSV blank|NoFrame / Unknown|Observed / Live|Absent|Unavailable|

The instance-matched normal shutdown CSV contained 272 consecutive samples over 138.233 seconds. All had a callback manager and the same GameManager after first access, both mode reads Live, no status object and no recorded read faults. No status member access can be credited on this run. One managed callback thread was observed. This establishes a working idle read context for this installation only.

Sample gaps ranged from 500.002 to 517.399 ms, averaging 510.084 ms. First read took 2.8871 ms. Subsequent reads averaged 0.0083 ms, maximum 0.0225 ms. SimHub attributed 11.464 ms to 8,323 DataUpdate calls, and 0.003 s to End. Timing includes no playback load. Normal Final Exit and process exit were verified. No relevant exception was logged.

Restored the 52 changed settings, cache and backup files after private preservation and removal of the verified DLL. A fresh production-only process showed Lala Race Assist v1.1 Loaded and Monitor Ready, handled 1,564 callbacks and exited normally without a development dependency. Restored the 39 attributable restart changes. Both reconciliations matched all 3,496 protected hashes, both Snapshot destinations and the 147-file recording inventory. The original candidate was unchanged. [UKSIM released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8075742435) with SimHub closed and no worker active.

**HOLD before playback** at owner request. Zero of three attempts consumed. No observation of active playback, return, retained values or transition timing on 0.2.0.0. No SDK control recommendation can be qualified from idle. Resume only with current supervision, fresh allocation, protection and a clear start cue. Manual Live takes priority over repositioning windows. The history does not depend on screen visibility.
