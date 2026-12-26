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

The owner paused before playback on 25 December. No pass consumed that day.

## Supervised playback · 26 December 2026

**OWNER REVIEW · observation succeeded on one pass. Timely desktop termination was not demonstrated.** The owner resumed supervision and requested a first attempt at the visible Live button with owner takeover at 15 seconds. [Exclusive acquisition](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8081038647) followed confirmation of no competing reservation. The previous owner session had already exited. The new closed-host baseline included the owner's adjusted window positions. The candidate, SDK and recording family hashes matched. Activation and manager recreation completed before the baseline. A fresh licensed 9.13.11 process ran Lala Race Assist and the same development DLL described above. Snapshot OFF. No active simulator.

### Comparison

One normal End exported 323 consecutive, instance-matched, 34-field rows. All manager reads agreed across the status call. No field faults. Replay here means SimHub telemetry playback. The visible simulator-specific IsGameReplay flag was false even during this playback.

|Sample sequence|Visible host and native evidence|DataCore lookup|NewData frame|GameManager|GetReplayStatus and recording|Timing and validity|
|---|---|---|---|---|---|---|
|1–263 idle|Live visibly selected, waiting, GameRunning 0, no new Replay yet|Blank, UI null|NoFrame / Unknown|Observed Live|Absent|No position or timing|
|264–313 active|Native Replay, Replay selected, Controls present, GameRunning 1|Replay|Reported / Replay|Observed Replay|Populated, Pit Entries, 24 → 1,521 / 9,460|50 advancing samples, timestamps present and used, 1×, unpaused|
|314 first sample after return|Native Live and disconnect, Controls no longer listed on subsequent inspection. No saved post-click Live highlight|Replay|NoFrame / Unknown|Observed Live|Absent|Position, identity and timing cleared|
|315–323 settling|No native restart, then normal exit|Replay|NoFrame / Unknown|Observed Live|Absent|Nine further samples with no playback fields|

The visible property panel at sequence 265 showed both reported modes as Replay, status Populated and Snapshot OFF. The second window showed Pit Entries, McLaren 720S GT3 EVO at Spielberg GP, 96/9,460, range 0–9,460, recorded timestamps selected and speed ×1. Every populated SDK status matched the authorised recording basename (including the JSON suffix), car, track, description, total, range, timestamp flags, multiplier and pause state. Only the basename and selected metadata were sampled. The three independently verified file hashes establish which local recording family was expected. SDK metadata alone cannot authenticate content.

|Representative sequence|UTC within 01:18|Manager|Frame|DataCore|Status|Position|
|---|---|---|---|---|---|---|
|263|19.226|Live|Unknown|blank|Absent|—|
|264|19.727|Replay|Replay|Replay|Populated|24|
|266|20.778|Replay|Replay|Replay|Populated|87|
|267|21.295|Replay|Replay|Replay|Populated|118|
|313|44.728|Replay|Replay|Replay|Populated|1,521|
|314|45.244|Live|Unknown|Replay|Absent|—|
|323|49.860|Live|Unknown|Replay|Absent|—|

### Evidence and limits

The visible 96 was bracketed by SDK positions 87 and 118. With a one-based interpretation of the verified increasing index, positions 24 and 1,521 correspond to 0.3868278 and 25.4650519 seconds. Index advance was 25.0782 seconds over 25.0011 monotonic seconds (ratio 1.0031). A zero-based interpretation gives 25.0833 seconds. This supports effective 1× without resolving exact frame numbering, refresh latency or a precise instantaneous rate. No rewind or restart observed. About 132 seconds of indexed EOF margin remained at native Live.

All times below use the same UKSIM GMT / UTC clock, 01:18 on 26 December. Wall-clock observations are rounded to milliseconds. The log tail polled about every 100 ms. Receipt includes buffering and scheduling. Neither a native event nor a sampled value timestamps a physical click.

|Event|Seconds within minute|Interpretation|
|---|---|---|
|Guard invocation|13.626|Both original workers matched process start and log offset. Both CSVs grew from one row to two before play. 90-second budget.|
|Play input request / native Replay / first receipt|19.232 / 19.321 / 19.438|Replay 5.695 s after guard invocation. First sampled Replay about 406 ms after native entry.|
|Desktop Live request|31.208|11.887 s after native Replay. The tool rejected the screenshot reference after inspecting the second window. No successful click by Codex.|
|Native Live / receipt / first sampled Live|45.182 / 45.218 / 45.244|25.861 s after Replay and 31.556 s after guard invocation. Sampled Live about 62 ms after native Live.|
|Manager stopping / Final Exit|50.665 / 50.724|5.483 s to manager stop after Live. Original settling and reserve behaviour preserved.|

The owner was the manual fallback. Replay was still visible after the planned takeover point. The successful input source and exact selection time were not independently recorded. The native acknowledgement arrived 0.861 s after the earlier intervention boundary (Replay +25 s) and before guard +40 s. Neither on-time intervention nor the 10-second click-to-ack target is verified. The desktop tool's expired screenshot reference is a concrete failure of this attempt. Do not rely on conversational timing. No automated controller, repeat pass or change to the guard. One of three authorised passes used. Another pass would add exposure without resolving a missing observation.

### Callback and recovery

All 323 samples used one managed callback thread with the same manager after first access. The first populated status was followed by 49 observations of the same wrapper and then null. There was no sampled replacement or disagreement. These are installation-specific observations, without a thread-safety or lifetime guarantee. A transition between samples or callbacks stopping entirely can leave a blind interval. Idle callbacks continued here. A stale delegate or absent frame cannot certify Live.

Gaps were 500.006–537.639 ms (mean 509.935 ms). Active read times averaged 0.026 ms with a 0.7264 ms maximum. SimHub reported 12.429 ms across 9,839 development callbacks and 0.003 s for End. These are short-run measurements. No relevant exception or host stall observed.

Both default workers recorded 30 monitoring rows apiece, maximum gap below 1.107 s, empty error files and returned to Live with exit=True. Original process and both workers exited. No restart or Snapshot activity. Preserved log, receipts, guard outputs, CSV and changed files privately. Removed only the verified development DLL and archived its export. Restored 55 attributable settings, cache, backup and data-store changes. All 3,496 protected hashes matched the fresh baseline, including retained dashboards and existing candidate. Both Snapshot roots (four files), 147 recording entries and three recording hashes matched. Reused the preceding production-only restart for the unchanged binary. No new dependency or loader problem required a second restart. [UKSIM released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8081148548) closed with no guard outstanding.

### Disposition

- **Transport observation** — GameManager positively distinguished Live from unavailable frame data and tracked native Replay and return in this run. Normalised Replay was useful during playback only. Status identified progress and timing while populated and cleared on return. Validate fresh mode, expected identity and advancing status together.
- **Production follow-up** — DataCore retained Replay through the last sample 4.678 s after native Live. This confirms a retained lookup beyond the earlier UI finding. Production logged session invalidation and loss of live snapshot availability on disconnect. No evidence of corrupt learning, an incorrect Engineer decision, diagnostic suppression or a stale live session. Investigate disconnect and the first valid reconnect separately in the consumers above. No production fix in scope.
- **Future control** — The observation path merits a separately authorised feasibility test. Read success establishes no setter safety. Require a verified execution context, expected active recording, fresh matching process and mode, refusal during Record, real simulator use, ambiguous data or shutdown, one explicit request and no retries. Keep the owner and independent guard. Require native Live plus independent UI evidence, no advancing replay and no restart. Compare with fresh manager Live. Instrument request and receipt on a common clock. Do not use DataCore or lack of frames as a completion signal. No control or subsequent work commissioned.

Compilation, isolated tests and static checks remain those of the unchanged verified binary above. Installed qualification is limited to one supervised observation and protected recovery. No SDK write, reliable desktop termination, repeatability, Snapshot acceptance or production readiness claim.
