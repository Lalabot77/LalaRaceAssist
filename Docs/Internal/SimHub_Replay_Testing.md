# SimHub Replay Runtime Integration Testing

Use the [CORE 012 acceptance matrix](Programme_Consolidation_012/05_Consolidated_Verification_Matrix.md) for the frozen candidate builds and continuous 1× campaign. The procedure below remains the general host reference.

Validated against commit: HEAD
Last updated: 2026-12-19

## Purpose and scope

Use the [driver coverage register](Driver_Regression_Coverage.md) to choose replay cases for gaps in offline evidence.

This guide describes an optional, risk-based way to exercise the installed plugin with an existing SimHub telemetry replay. Use it when a task changes behavior that benefits from direct runtime evidence. It complements compilation, automated tests, static checks, and release validation; it is not required for every task and does not replace live-session verification when live behavior is material.

Standing authority in [the contract](CODEX_CONTRACT.txt) §1a covers local deployment for in-scope testing. Reasonable temporary test changes are covered. Preserve unrelated data. Use the original installed licensed SimHub and retain settings, bindings, dashboards and licensing. Additional disposable installations require specific need and owner approval.

## Known demonstrated environment

The workflow has been demonstrated on a Windows development PC with:

- SimHub 9.13.11 installed under `C:\Program Files (x86)\SimHub`.
- Lala Race Assist plugin v1.1 at `C:\Program Files (x86)\SimHub\LaunchPlugin.dll`.
- A local iRacing replay library under `C:\Program Files (x86)\SimHub\Replays\IRacing`.
- Visual Studio 2022 MSBuild 17.14.60 for the classic WPF/.NET Framework solution.
- A multi-monitor desktop with three main displays and one display above them.

These are observed test conditions, not a supported-environment matrix. Consult the [machine register](Laptop_Development_Handover.md#machine-register), verify relevant inputs and update changed facts without recommissioning.

For the single-display laptop, see the [commissioning notes](Laptop_Development_Handover.md#o-single-screen-runtime-check). Use the procedure below across machines.

## Reusable test procedure

### 1. Plan and preflight

1. Read the current repository status, contract, and relevant subsystem documentation. Record branch, commit, and the complete working-tree state; preserve existing changes.
2. State why runtime testing is appropriate or unnecessary for this task. Select a replay or other scenario, expected behavior, observable evidence, authorized profile/configuration side effects, and cleanup.
3. Confirm local deployment is within the approved scope before replacing an installed plugin. Do not change Windows display configuration or modify the original replay.
4. Identify the expected car/track profile or configuration and capture a pre-test baseline before playback if learning or persistence may occur.

Reserve exclusive access on this machine. Record host and renderer state. Close offline readers before launch. With SimHub closed, identify actual write paths, including custom histories. Before potentially destructive tests privately back up at-risk settings, bindings, profiles, learned values and unique histories. Check recoverability. Use matching GitHub dashboard exports for recovery and protect unique unexported edits separately. Preserve original replay families. Avoid routine duplication, full installation backups, browser cache or temporary file copies and hashes. Retain gate-specific integrity checks.

### 2. Build and deploy, when authorized

1. Reuse a verified matching build or use the repository's Visual Studio MSBuild process and task-selected configuration. Record the build result, output DLL path, assembly version, and SHA-256.
2. Verify the intended SimHub installation and record the existing plugin DLL version/hash.
3. Confirm a known good repository build can recover the prior DLL. Preserve a unique unreproducible binary privately before replacement. Close SimHub completely and confirm exit.
4. Replace only the authorized plugin DLL. Verify the installed hash matches the build output, restart SimHub, and confirm the expected plugin version loads. Check startup logs for relevant load errors.
5. On deployment or load failure stop runtime checks, close the host, recover the known good DLL or original absence and verify recovery. If unsafe, preserve evidence and escalate.

Follow contract §1a for authorised commits and pushes and explicit production merge approval.

For a runtime-only follow-up on an already verified build, compare the installed assembly version and hash with the recorded local Release artifact. Investigate any mismatch before playback. Skip replacement when they match.

Launch the registered SimHub shortcut once. Wait for the splash screen to give way to the game window. Check the **current** startup log for `Administrator privileges : False`, creation and initialisation of `LaunchPlugin.LalaLaunch`, and load errors. Confirm Loaded and the expected version in Overview. Test a visible tab change. If the log reports elevation or input has no effect, stop and resolve the host privilege mismatch with the owner. A readable screen alone does not prove input works.

### 3. Operate the replay

The default is one pass per process. [CORE 018C/D](../../Tools/Snapshot/Successive.md) permits two supervised races that must share one process under #901. Keep one absolute deadline, at most 7,200 seconds. [CORE 018E](../../Tools/Snapshot/Termination.md) documents the interrupted 019G attempt and the bounded finish procedure under review. Verify STOP and Live before a fresh manual START. Every automatic wrap still requires shutdown.

For automated Property Snapshot work follow the [one-pass guard procedure](../../Tools/Snapshot/README.md#one-guarded-test-pass). Protect both installation and Documents destinations before launch. Arm both workers before capture and playback. Normally STOP capture, then return to Live before the recording ends. The guard allows five seconds for overlay shutdown and requests normal exit. First-wrap closure is a backstop and can coincide with GraphicalDash teardown errors. Check both guards, the saved log, evidence boundaries, process exit and restoration. Re-run any incomplete acceptance window.

1. Open Replay Manager and select an existing recording suitable for the behavior under test. Confirm its displayed identity, car, track, and duration against the intended recording.
2. Leave the original recording unchanged. Start playback and verify that the replay position advances and SimHub reports replay mode.
3. Where relevant, inspect Pause, Resume, playback speed, return to normal speed, seek, and Stop/return-to-Live controls. Verify each result visibly instead of assuming the control worked.
4. Use only enough replay time to exercise the expected behavior. Replay timing, hydration, and session lifecycle can differ from a live session; record replay-only findings as such.

Treat Replay Manager as a dialog owned by SimHub. Click the recording's play triangle after matching the metadata. Find **Replay Controls** separately by title. Compare its Position frame counter twice, pause and confirm it holds, then resume and confirm it advances. To check speed selection without contaminating learning, change the multiplier while paused, verify the displayed value, then restore and verify 1× with **Use record timestamps** before resuming. Keep pauses outside measured intervals.

### Working on one display

- Enumerate windows after each launch or close. Select one matching window by application and title, activate it and capture its current state. Use coordinates relative to that capture. After each action, check the resulting screen before continuing. Reacquire windows after restart. A popup or modal can have its own capture under the owner. Match visible content each time since capture order can change.
- Check window origins, bounds and reachable title bars against the current display. If a window is minimized, activate it, reacquire it and capture again. If an old position is unreachable, use the application's windowed launch or a supported window move. Leave monitor configuration and saved locations alone.
- Minimize **Replay Controls** using its title bar to expose the full plugin. Restore it by activating the named window. Verify the frame counter advanced. A foreground host may still be obscured by a topmost renderer.
- In **Available properties**, focus the filter and check for a caret. Enter `ActivityPhaseName;SessionTypeName;Fuel.LiveFuelPerLap;Fuel.Burn.Analysis.SampleCount;SpeedKmh`. Compare the **LalaLaunch** group with the host speed, Strategy and the log. A nonzero burn can be a profile seed. Check the stable source and fresh sample count. Restore the previous filter afterwards.

### Clock and recording checks

Use acceleration for navigation, broad transitions and non-timing UI checks. Run continuously at 1× before, through and after any measured event, including the next lap for delayed debrief. Restart from a clean baseline after seeking across a state edge. Some measurements use elapsed host time. Accelerated service, launch and lap samples can distort statistics and be saved to unlocked profiles. Check both initial and subsequent track identities in multi-session files. Preserve the recording, its index and available metadata together. A synthetic timestamp mode can demonstrate sequence but cannot establish true reaction time. See the [dated regression matrix](Replay_Matrix_2026-12-14.md).

### 4. Observe the plugin UI

1. Confirm the plugin is loaded in Overview, then navigate to the relevant subsystem pages.
2. Compare visible state and values with the task's expected behavior. Capture unavailable inputs, transitions, errors, or unexpected disabled/clipped controls.
3. Avoid saving presets, unrelated settings, or profile edits unless those side effects were authorized in the task.

### 5. Launch and observe a dashboard

1. Open the existing dashboard from Dash Studio using its normal launch flow. Choose Windowed mode where appropriate.
2. Identify the renderer window. On one screen, activate and capture each window in turn and correlate the session clock or frame with the log. On larger displays, arrange windows side by side when useful.
3. Confirm the dashboard renders and that relevant values change during playback. Compare related values with the plugin UI where possible.
4. Do not edit or save dashboard definitions unless explicitly authorized. Do not make automated resizing or physical monitor identification a prerequisite; record any placement limitation.

In Dash Studio, choose the dashboard tile and **Quick run → Windowed**. Target the named WPF Renderer directly for captures. Compare changing values or phase transitions with the plugin. Reveal the renderer title bar with a right-click on a non-interactive header and close only the test window. Avoid **Close all** when user windows exist.

For an authorised temporary overlay check, use **Overlays → New layout** on the existing overlay tile. The main window may minimize. Locate **Overlay edition** under the host, confirm the unsaved layout and on-screen position, then choose **OK** without saving. Select **Overlay control** and check the connection and visibility status. Use **Close layout** and verify the original saved layouts and autostart selections remain intact. Controller status alone cannot prove a particular alert rendered.

### 6. Compare profile and configuration data

1. Use the captured baseline to compare plugin data before and after playback. Identify changed files and the affected profile/configuration entries and values.
2. Keep relevant test learning privately as evidence. Leave unrelated profiles alone.
3. Restore protected user settings, profiles, histories and learned values changed by testing under section 8.

### 7. Capture evidence and report results

Record, where relevant:

- Git branch, commit, and working-tree state.
- Build configuration, output DLL hash, installed DLL hash, and plugin load/version confirmation.
- Replay identity, car, track, duration, tested controls, and playback state.
- Test steps, expected behavior, observed behavior, screenshots, and relevant log excerpts.
- Profile/configuration files changed and the relevant before/after values.
- Checks not completed and why; distinguish replay observations from live-session evidence.

Use these outcome labels:

| Status | Meaning |
|---|---|
| PASS | The expected behavior was observed with relevant evidence. |
| FAIL | Evidence shows the expected behavior did not occur. |
| PARTIAL | Some checks passed, but the task outcome or required evidence is incomplete. |
| UNCERTAIN | The observation or evidence is inconclusive; do not treat it as PASS. |

### 8. Cleanup

1. Close the test renderer and temporary overlay. Return to the plugin, select **Live** in the host and verify Replay Controls closes. In Strategy LIVE, check that session identity, countdown, detected race and tank clear. Confirm an invalid plan clears totals and the stop estimate. Profile fallbacks may remain.
2. Save the completed log after shutdown and before another launch rotates it. Store window captures, traces and logs outside the checkout in a private run folder. Label captures by sequence and event, record capture times and verify integrity as required by the gate. Avoid desktop-wide captures when a separate window image is available.
3. For a shutdown comparison, close the main window normally. Check for a tray process and wait for the final shutdown log and process exit before comparing files. Preserve the post-run state separately.
4. With the host closed compare affected fields against the immediate baseline. Restore only test changes, except dashboards covered by [development dashboard retention](../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md#development-dashboard-retention). Verify protected values. Preserve unrelated edits and genuine new data. If changes cannot be separated safely, retain both versions and escalate.
5. Leave the successful candidate installed unless directed otherwise. Record candidate, source commit, version and installed SHA-256. Return the host to the requested running state, verify any relaunch and release exclusive access. Keep backups and private evidence.

## Recording requests

Consult the [inventory](Replay_Matrix_2026-12-14.md#host-inventory) first. If coverage is missing, request a specific SimHub recording from the owner. Give session configuration (car, track, format, conditions and role), scenario, driver actions, recording start and end, expected observable events and the acceptance criteria each covers.

Prefer AI racing, private tests or unranked sessions. The owner controls all driving. Protect iRating and safety rating. Official ranked sessions allow normal driving and passive evidence collection only. Never request deliberate incidents or unsafe test manoeuvres there.

## Known limitations

- Computer Use may not be able to resize some dashboard windows or independently confirm which physical monitor contains a window. Manual mouse positioning/resizing is acceptable when available; a usable, visible layout is the goal.
- Replay telemetry can differ from live telemetry, especially around session transitions, hydration, timing, and opponent data. Replay-only evidence should not be presented as proof of live-session behavior.
- These checks cover specific Windows hosts, renderers and replay operations. Recheck window titles, control locations and access after host or display changes.
- Use normal application permissions. If the application or tool blocks access, record the limitation rather than adding unnecessary elevation or bypassing security.
