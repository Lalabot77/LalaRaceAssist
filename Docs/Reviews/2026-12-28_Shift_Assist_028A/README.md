# CORE 028A — Shift Assist Property Qualification

**OWNER REVIEW · 28 December 2026 · UKSIM desktop · disconnected PASS**
[Draft #1039](https://github.com/Lalabot77/LalaRaceAssist/pull/1039) · [#1036](https://github.com/Lalabot77/LalaRaceAssist/issues/1036) · [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904) · [Runtime released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8160506688)

Use `LalaLaunch.ShiftAssist.Enabled` for the current global setting. A saved value of true coexisted with runtime `Off` throughout the idle checks. The [read-only getter](../../../LalaLaunch.cs#L9238) reads the setting on demand. A successful restart establishes persistence separately from an in-memory edit.

## Native observations

Licensed SimHub 9.13.11 showed the plugin loaded and waiting for data. Both filtered exports reported `activeGame.isRunning=false`. Available properties listed the exact key once under LalaLaunch. Its exported declaration was **`System.Object`** in both files, consistent with `AttachCore(Func<object>)`. The values were JSON booleans, and the WPF card's strict JavaScript Boolean branches matched. A catalogue filter requiring a concrete `System.Boolean` declaration remains unqualified.

| Observation in order | Enabled | ShiftLightEnabled | Learn.Enabled | State |
|---|---|---|---|---|
| Original setting on candidate | true | 1 | 0 | Off |
| Shift Light off | true | 0 | 0 | Off |
| Learning mode on | true | 0 | 1 | Off |
| Profiles → Gear Shift → Enable Shift Assist off | false | 0 | 1 | Off |
| Action saved true, then normal restart | true | 0 | 1 | Off |
| Restored ENGINEER, original settings | absent | 1 | 0 | Off |

The checkbox change appeared in the same session. GlobalSettings.json held false at shutdown. The next process logged false at startup and displayed OFF. A temporary F13 binding to the existing `LalaLaunch.ShiftAssistToggle` produced one log entry per press. The open card followed ON → OFF → ON at the first capture after each press (350 ms observation delay, no latency guarantee). The file and third process both showed true. Two further presses changed Available properties to false then true without changing light, learning or State. The picker briefly cleared while refreshing.

SimHub's installed NCalc 3.1.0.0, run separately with the native export values as parameters, returned `ON / Off` and `OFF / Off`. The in-app tester lost keyboard focus. The external runner used `NoCache` because the modern PowerShell runtime rejected the library's legacy serializer on a repeated evaluation. This checks consumption with the property present. Guard missing properties separately.

```text
if([LalaLaunch.ShiftAssist.Enabled], 'ON', 'OFF') + ' / ' + [LalaLaunch.ShiftAssist.State]
```

## Driver Dash Settings

[005B source and reference](https://github.com/Lalabot77/LalaRaceAssist/blob/f131ae38f27cd1f057ccb516c9a5b3d8ddf0389e/Docs/Reviews/2026-12-28_Strategy_Dash_005/Completion.md) · Native WPF 800 × 408. The existing unmodified 005B probe uses the same five Shift Assist expressions as installed DEV v0.5.0. Only local navigation was used. The operational action was exercised separately via Bindings. The captures establish presentation only. No DEV control was pressed and PREVIEW uses fixed examples.

| Capture | Loaded build | Expected and observed right-hand card |
|---|---|---|
| [Disabled after restart](disabled.jpg) | CORE 028 | OFF, cyan toggle label |
| [Enabled by the action](enabled.jpg) | CORE 028 | Green ON, cyan toggle label |
| [After withdrawal](unavailable.jpg) | ENGINEER | Smaller UNAVAILABLE, grey toggle label despite the original true setting |

## Build and regression

1. **Compilation PASS.** Clean independent worktree at `8e038d22858fe65f8651030e10de4ba11173b980`, sole commit above main and rollback parent `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. VS 2022 Community amd64 MSBuild 17.14.60 located by vswhere. `LaunchPlugin.sln /t:Rebuild /p:Configuration=Release "/p:Platform=Any CPU"` produced 13 WPF generated C# files, zero warnings and zero errors. Both C# invocations targeted x86 with Framework 4.8 references and C# 7.3. Installed bytes matched `bin/Release/LaunchPlugin.dll` 1.1.0.0, SHA-256 `36B86C37B512FB2710AA18882AE2E09A6BE7D9E8A2D2FA9B527A3CB8B75124D7`.
2. **Automated PASS with inherited observations.** Reused that build for the [Windows runner](../../../Tools/Test-Driver.ps1) compilation and execution steps. Seven assembly passes including S.gears, S.cues and S.rate, plus M.catalogue static PASS. M.policy and R.* skipped there by design. Python Driver shift 4/4 including [S.enabled](../../../Tools/Driver/ShiftExport.cs), all 22 PASS and six KNOWN #942. Messaging 14 PASS and six KNOWN. Dashboard contract tests 14/14.
3. **Static and integration PASS against main.** Property Snapshot list reviewed: yes, the existing ShiftAssist prefix grouped the registered getter. No native snapshot CSV captured. Only the boxed values and getter were added to production source. The advisory contract audit exited 1 on both revisions with identical six error, 23 warning and 16 information groups. Registrations rose from 2,347 to 2,348 with 127 actions unchanged. Both action names call the same method. Only the requested primary action was fired natively.
4. **Native disconnected PASS within the limits above.** Three candidate processes and one restored ENGINEER process logged plugin initialisation and Final Exit. No replay, connected session, simulator dispatch, definition edits or production deployment. The temporary probe and its screen state were taken off host. All 3,497 protected files matched the original inventory with no additions or losses, including controller mappings, settings, backups, profiles, histories and all 54 retained DEV and PREVIEW files. Original ENGINEER LaunchPlugin.dll 1.1.0.0 SHA-256 `3C8F809FB5E8B79C15C1BCD7DEC1503BE222C5972F3F178D0A1AE24E7A406216` restored. SimHub closed.

## Remaining decision

Accept the disconnected value and presentation evidence for #1036. Keep the issue open for its driver-sample comparison or explicit deferral. Under separate connected authority compare enabled and disabled against valid samples, missing targets, cooldown and session reset. Verify the same value in a native Shift Assist snapshot and check the legacy action separately for full checklist coverage. DASH 005 still needs a build carrying the export for operational use. This evidence does not qualify live DEV taps, physical hardware or the wider #904 campaign. Keep the draft on hold for owner review. Review image retention before merge and exclude evidence from release packages.
