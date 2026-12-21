# TASK 018E — CORE — Runtime Termination Reliability

**OWNER REVIEW · UKSIM · 21 December 2026** · [#901 incident](https://github.com/Lalabot77/LalaRaceAssist/issues/901#issuecomment-7913510376) · [#919 investigation](https://github.com/Lalabot77/LalaRaceAssist/issues/919#issuecomment-7913525370) · [accepted 018C/D scope](https://github.com/Lalabot77/LalaRaceAssist/issues/901#issuecomment-7897297482)

## Why the Live action failed

The desktop call targeted a window **after its process had exited**. In the retained 019G E evidence, the operator stopped capture and the host kept playing. The next desktop call was issued 359.054 seconds after STOP. The foreground PID error is consistent with that stale target. There is no evidence of a timely click being ignored, focus loss during playback or a missing Live log from a successful transition. The cause of the gap between calls remains unknown.

|UTC|Evidence|
|---|---|
|13:15:41.670|Imola driver checkered. Both journals recorded race two Finish.|
|13:15:49.937|Snapshot STOP, 8.267 s later. The STOP call returned at 13:15:50.041 with READY observed.|
|13:20:22.244|First automatic restart, 272.307 s after STOP. Both workers detected the wrap. Application exit began at 13:20:22.346.|
|13:20:25.474|GraphicalDashPlugin.DataUpdate threw NullReferenceException during shutdown. Preserve separately from the earlier missing transition.|
|13:20:26.253|Final Exit. Both workers reported exit.|
|13:21:48.991|Desktop Live call issued 82.738 s after Final Exit. Foreground window reported no process ID at 13:21:58.241.|

Before editing, replayed the retained host log from byte 8,650 in 509-byte chunks through the accepted parser. All nine events matched both journals. The state stayed Stopped until unexpected wrap. The original extractor returned 1, reproducing the manifest byte for byte with 11 first-race and 34 interrupted second-race samples. Desktop call timestamps come from the retained task record, independently of the host log. No deliberate wrap or stale desktop click was needed.

## Operator sequence

Use the [two-race preflight, protection, arming and recovery steps](Successive.md). Run the checks from the repository root in PowerShell 7 with visibility of the host and worker processes. Keep an operator at the desktop ready to perform both actions immediately. Do not rely on another remote turn arriving before EOF. The scripts observe the log and request normal close on failure. They do not send clicks.

1. In Live, match the installed executable, process ID and creation time. Match the unique main window handle and title to the new plan. On UKSIM the title was **SimHub - IRacing**. Replay Controls, Replay Manager and overlays can share the executable. Foreground PID alone cannot identify the target. Check both workers and the `018E` plan marker.
2. Check advancing frames, recorded 1× timing, capture growth and the indexed time to EOF. In advance of each finish activate that same main window. Expose Settings → Debug with RECORDING, STOP and the Live control visible together. Clear obstructions. After any layout or focus change inspect again. Never carry screen coordinates across observations.
3. In the last 30 seconds before the expected driver line, monitor both journals without shifting focus. The read-only [cue](Wait-Transition.ps1) polls every 100 ms, checks worker binding and health and waits up to 60 seconds for matching Finish entries. Set the current race number explicitly. Maintain an independent earlier abort point if the expected finish is missing or EOF approaches. Never wait out a timer near EOF.

   ```powershell
   $race = 1  # use 2 for the second race
   ./Tools/Snapshot/Wait-Transition.ps1 -Evidence $guard -Race $race -Until Finish
   ```

4. On the paired driver checkered signal, click **STOP** once. Inspect the refreshed main window for READY, disabled STOP and Replay still selected. Immediately select **Live** on that window. Do no Summary, trace or file analysis between these actions. Aim for under 10 seconds to STOP and under 10 more to Live.
5. Verify Live selected, Replay Controls gone and one fresh `Replay mode : Live` after STOP. The following check waits up to three seconds for both journals to agree through this race. Run it promptly while the host is active, especially before authorising race two. At final shutdown the original log, both complete journals and successful extraction remain available for verification after exit.

   ```powershell
   ./Tools/Snapshot/Wait-Transition.ps1 -Evidence $guard -Race $race -Until Live
   ```

6. On an uncertain input, check for a logged transition first. Never replay a stale action. If still running, re-identify the original process and window, inspect the current controls and intervene locally while safe. If identity, finish, capture, heartbeats or confirmation are uncertain, abort and retain evidence. No further START. If already closed, collect evidence only. Keep five seconds for final settling, the reserve close and the normal exit checks.

Both supervised workers independently require Live **strictly before the earlier of Finish + 25 s and STOP + 15 s**. The extra five seconds above each operator target allow for refresh and delivery. STOP can shorten the first timer. It cannot extend it. Log timestamps reject late batches and a monotonic deadline also runs during silence. A timeout requests normal exit and invalidates the run. Shutdown latency is unbounded if the host stalls. Choose ample EOF margin even with these checks. The first-wrap stop, absolute campaign deadline, peer checks, 8 MiB and 8,192 timestamps remain in force. No rearm, seek, acceleration or force kill.

## Verification and limits

* PowerShell 7 passed guard self-test, 817 stream splits, ordering and failure cases, missing STOP/Live, buffered and late delivery, peer loss, deadline and paired-journal tests. Isolated process doubles exercised the cue, including stale finish, changed window and exited process. Replaying E with the original event times and a silent tail gives a close request due at 13:16:04.937. This is a simulation.
* Python 3.12 passed 19 extraction tests. New plans enforce the two latency limits. Historical C, D and E logs, CSV slices and manifests reproduced byte for byte with exits 0, 0 and 1. Preserve [both successful Zandvoort orders](https://github.com/Lalabot77/LalaRaceAssist/issues/919#issuecomment-7910877590). Their earlier rules still apply to that evidence.
* No production compilation or deployment. Reused the verified Visual Studio MSBuild 17.14.60 Release / Any CPU build with zero warnings and errors at #996 `438d7da0e2eae6ab80a04eda2cd76acbf6f76ff5`. Installed LaunchPlugin.dll 1.1.0.0 SHA-256 `3ECBB33085109EC026830D5B385894E8C04288BFEA6FAB711C0141C6A35BC6C6` matched and remains for controlled testing only.
* Licensed non-elevated SimHub 9.13.11 loaded the plugin. One **single-pass control** used 240 seconds of guard budget, the opening of R01 at timestamped 1× and temporary 2 Hz capture. Frames advanced from 314 to 783 of 83,938. Reacquired the original main window from Replay Controls. Replay 14:08:59.946, STOP 14:09:27.922, Live 14:09:35.498 (**7.576 s after STOP**), Final Exit 14:09:41.969. Observed READY, selected Live, waiting for data, Replay Controls gone, one Live log, 50 extracted samples, 465,134 bytes rolling, two normal exit results and empty stderr. No restart or exception. All 341 protected originals and both Snapshot manifests verified after restoring five changes. Recording inventory unchanged. Host and workers closed. UKSIM released.
* This tests the interaction. No full finish, successive licensed run with new timers, worst-case scheduling bound or short-tail acceptance is claimed. The new deadlines turn a missed interaction into an early failure. A present operator is still necessary. Preserve all nine holds.

## Repeated fuel service

**Recommend two Mugello passes in 6,000 seconds for owner review** if the gate permits another fuel-only recording. The [inventory](../../Docs/Internal/Replay_Matrix_2026-12-14.md) and local scouting support McLaren 720S GT3 EVO `20251202_221329`, 168,727 frames. A rolling grid leads to racing at 304.412 s. Across 2,370 consecutive records around the visit, player and camera matched, lane signals agreed, maximum session step was 0.2834 s and maximum frozen-clock fuel movement was under 0.001 L. Moving entry at 1,924.211 s, one stall with active service and a rise from 4.95154047 to 29.9515171 L, moving exit at 1,960.278 s. Checkered followed by the player crossing to 22 completed laps at 2,713.934 s leaves 150.360 s to indexed EOF. Two lines take 5,427.869 s, leaving 572.131 s for setup, both terminations, the Live gap and settling. Confirm actual callbacks, each independent Summary, learning and preservation of race one on the intended build. Recorded inputs alone cannot prove host continuity.

* Algarve R04 has a combined fuel and tyre visit and only 33.899 s after the line. Defer it for short-tail verification. McLaren Zandvoort has an unresolved interrupted measurement. The Caterham controls lack a fill. Road America has a cooldown stall. Misano, Zolder and Magny-Cours scouting found no positive race service. Historic Daytona includes repair demand and session changes.
* A specific **Imola repeat** remains separate. If required, propose **8,100 seconds for exactly two R03 passes** of `20260312_203911` in one process. The player lines alone take 7,539.529 s. Reserve 180 s for initial setup, 180 s for the manual restart, 50 s for both transitions, 5 s settling and about 145 s contingency. This would need separate owner approval and a scoped guard and extractor change. The existing 7,200 s maximum is unchanged. Neither campaign was run.
