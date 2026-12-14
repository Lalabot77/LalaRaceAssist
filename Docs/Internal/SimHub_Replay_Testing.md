# SimHub Replay Runtime Integration Testing

Validated against commit: HEAD
Last updated: 2026-12-14

## Purpose and scope

This guide describes an optional, risk-based way to exercise the installed plugin with an existing SimHub telemetry replay. Use it when a task changes behavior that benefits from direct runtime evidence. It complements compilation, automated tests, static checks, and release validation; it is not required for every task and does not replace live-session verification when live behavior is material.

Deployment and profile/configuration changes require explicit authorization in the task. This guide is for repeatable testing, not for changing plugin behavior or dashboard design.

## Known demonstrated environment

The workflow has been demonstrated on a Windows development PC with:

- SimHub 9.13.11 installed under `C:\Program Files (x86)\SimHub`.
- Lala Race Assist plugin v1.1 at `C:\Program Files (x86)\SimHub\LaunchPlugin.dll`.
- A local iRacing replay library under `C:\Program Files (x86)\SimHub\Replays\IRacing`.
- Visual Studio 2022 MSBuild 17.14.60 for the classic WPF/.NET Framework solution.
- A multi-monitor desktop with three main displays and one display above them.

These are observed test conditions, not a supported-environment matrix. Verify actual installed versions, paths, replay availability, and display arrangement before each task.

## Reusable test procedure

### 1. Plan and preflight

1. Read the current repository status, contract, and relevant subsystem documentation. Record branch, commit, and the complete working-tree state; preserve existing changes.
2. State why runtime testing is appropriate or unnecessary for this task. Select a replay or other scenario, expected behavior, observable evidence, authorized profile/configuration side effects, and cleanup.
3. Confirm deployment is explicitly authorized before replacing an installed plugin. Do not change Windows display configuration or modify the original replay.
4. Identify the expected car/track profile or configuration and capture a pre-test baseline before playback if learning or persistence may occur.

### 2. Build and deploy, when authorized

1. Use the repository's Visual Studio MSBuild process and task-selected configuration. Record the build result, output DLL path, assembly version, and SHA-256.
2. Verify the intended SimHub installation and record the existing plugin DLL version/hash.
3. Close SimHub completely and confirm it has exited. Make a timestamped DLL backup and verify its hash against the installed original.
4. Replace only the authorized plugin DLL. Verify the installed hash matches the build output, restart SimHub, and confirm the expected plugin version loads. Check startup logs for relevant load errors.
5. If deployment or plugin loading fails, restore the verified backup, verify the restored hash, and stop runtime testing.

Follow `CODEX_CONTRACT.txt` for deployment safeguards and verification levels. Do not commit, merge, or push without explicit authorization.

### 3. Operate the replay

1. Open Replay Manager and select an existing recording suitable for the behavior under test. Confirm its displayed identity, car, track, and duration against the intended recording.
2. Leave the original recording unchanged. Start playback and verify that the replay position advances and SimHub reports replay mode.
3. Where relevant, inspect Pause, Resume, playback speed, return to normal speed, seek, and Stop/return-to-Live controls. Verify each result visibly instead of assuming the control worked.
4. Use only enough replay time to exercise the expected behavior. Replay timing, hydration, and session lifecycle can differ from a live session; record replay-only findings as such.

### Clock and recording checks

Use acceleration for navigation, broad transitions and non-timing UI checks. Run continuously at 1× before, through and after any measured event, including the next lap for delayed debrief. Restart from a clean baseline after seeking across a state edge. Some measurements use elapsed host time. Accelerated service, launch and lap samples can distort statistics and be saved to unlocked profiles. Check both initial and subsequent track identities in multi-session files. Preserve the recording, its index and available metadata together. A synthetic timestamp mode can demonstrate sequence but cannot establish true reaction time. See the [dated regression matrix](Replay_Matrix_2026-12-14.md).

### 4. Observe the plugin UI

1. Confirm the plugin is loaded in Overview, then navigate to the relevant subsystem pages.
2. Compare visible state and values with the task's expected behavior. Capture unavailable inputs, transitions, errors, or unexpected disabled/clipped controls.
3. Avoid saving presets, unrelated settings, or profile edits unless those side effects were authorized in the task.

### 5. Launch and observe a dashboard

1. Open the existing dashboard from Dash Studio using its normal launch flow. Choose Windowed mode where appropriate.
2. Identify the renderer window and arrange the plugin UI, replay controls, and dashboard so they can be observed without obscuring one another. Position and resize by hand when necessary.
3. Confirm the dashboard renders and that relevant values change during playback. Compare related values with the plugin UI where possible.
4. Do not edit or save dashboard definitions unless explicitly authorized. Do not make automated resizing or physical monitor identification a prerequisite; record any placement limitation.

### 6. Compare profile and configuration data

1. Use the captured baseline to compare plugin data before and after playback. Identify changed files and the affected profile/configuration entries and values.
2. Preserve legitimate test-generated learning when authorized. Do not deliberately change unrelated profiles.
3. Do not automatically restore test-generated profile/configuration changes. Restore only when explicitly requested or when needed to recover from an unintended destructive change.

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

Stop replay playback, close test dashboard windows, and leave SimHub running normally on Live, Overview, or the task's requested page. Do not change monitor configuration. Preserve backups, evidence, legitimate test-generated data, and all repository changes. If deployment failed, restore and verify the original DLL before ending the test.

## Known limitations

- Computer Use may not be able to resize some dashboard windows or independently confirm which physical monitor contains a window. Manual mouse positioning/resizing is acceptable when available; a usable, visible layout is the goal.
- Replay telemetry can differ from live telemetry, especially around session transitions, hydration, timing, and opponent data. Replay-only evidence should not be presented as proof of live-session behavior.
- The demonstrated workflow covers one Windows/SimHub setup and selected replay operations. It does not establish that every plugin subsystem, replay format, dashboard, or Windows display arrangement can be tested autonomously.
- Use normal application permissions. If the application or tool blocks access, record the limitation rather than adding unnecessary elevation or bypassing security.
