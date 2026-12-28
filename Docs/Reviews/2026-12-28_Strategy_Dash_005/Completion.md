# TASK 005B — DASH — Native Verification Completion

**Owner review · development only · UKSIM released**
[Allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8159027934) · [Release](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8159558048) · [Draft #1038](https://github.com/Lalabot77/LalaRaceAssist/pull/1038) · [005A record](Native.md) · [Acceptance #904](https://github.com/Lalabot77/LalaRaceAssist/issues/904)

Use [PREVIEW](Lala-Strategy%20005%20PREVIEW.simhubdash) for inspection. [DEV](Lala-Strategy%20005%20DEV.simhubdash) contains operational actions and simulated keys. Keep it passive. Both are editable v0.5.0 **full Dash Studio exports**. They contain the same files as approved 08685058. Commit dd838662 had added tests and documentation only. No dashboard logic or touch geometry changed in 005B.

## Retention and recovery

|005 development folder|Root ID|Files compared|Full native export SHA-256|
|---|---|---:|---|
|Lala-Strategy 005 DEV|`3342d051-ffe0-41ea-9944-1abcc835c21b`|25/25|`7541619F8AAE9DBB6AB611CD13439DB584E4738CE219F2848AEA57C5F39AD832`|
|Lala-Strategy 005 PREVIEW|`bbebe796-5768-4ab2-8960-e7323b4f4efc`|29/29|`E7F896432B202DDCBE3638E44ACAE6ACBE78830E420A4112D20D1FC5C6595B1C`|

[All installed SHA-256 values](Installed.sha256) use paths relative to DashTemplates. [Archive checksums](SHA256SUMS.txt) include both untouched initial exports. The native ZIP encoding changed. Each decompressed member matched before export, after independent import into empty locations and after shutdown. The revisions supersede the two initial installations under the same IDs. Changes from initial are confined to the two roots and DEV metadata. Do not import both generations together.

Fresh preflight found no owner changes in the initial 54 files or protected inventory. Backed up the installed pair before replacing it. Protected scope included settings, profiles, snapshots, both plugin data log locations, dashboards, overlays, ENGINEER and the host binary. All four disconnected sessions ended normally on 28 December 2026 UTC (17:51:38, 18:00:37, 18:04:50 and 18:05:44). Global settings matched at every stop. Restored host caches, settings, editor layout, recent list and rotated backups, moving new test screen states, editor copies and fixtures to private storage. Final comparison against the **fresh** baseline matched 3,443/3,443 with no missing files or extras outside the retained pair. No operational action observed in the walkthroughs or log review. No message sent, service, reset, simulated key, connected game or replay exercise.

## Messages and saved Shift Assist

Licensed SimHub 9.13.11, WPF 800 × 408, waiting for data. Used a separate fixture containing a ten-row probe and the revised DEV Messages and Driver faces with action and key fields removed. Preserved the binding expressions and enabled-state logic. NEXT FIXTURE only changes pages locally. The two DLL copies were made separately with the host closed and verified by SHA-256.

|Loaded DLL|Ten rows in order 01–10|Messages|Driver|
|---|---|---|---|
|[CORE 027A #1032](https://github.com/Lalabot77/LalaRaceAssist/pull/1032) · Release 1.1.0.0 · e860ca797724ba321bd2574bf1ca20b50279c7bc|[NCalc and JavaScript](completion/Metadata027.jpg) agreed on the ten default names. 01 true, 02–10 false.|[Custom Msg 1 and nine unavailable slots](completion/Messages027.jpg). No active feedback.|[Missing saved property](completion/Shift027.jpg) · UNAVAILABLE, disabled.|
|Original ENGINEER after restoration|[Withdrawal](completion/MetadataRestored.jpg) · names absent, NCalc flags fall back to false, JS distinguishes absent from false.|[All ten unavailable](completion/MessagesRestored.jpg), no stale label.|[UNAVAILABLE](completion/ShiftRestored.jpg) with grey disabled control.|

* Temporary DLL SHA-256 `F1E231515BBAD55C934FB87FBD45777F38EA4788AA931B3CF4DD3C3D0575EC41`, matched immediately before installation and on the host.
* Original ENGINEER SHA-256 `3C8F809FB5E8B79C15C1BCD7DEC1503BE222C5972F3F178D0A1AE24E7A406216`, verified on restoration, restart and final close. No temporary plugin left installed.

For each NN, NCalc read `LalaLaunch.Pit.CustomMessageNN.Name` with a dash fallback and `.Configured` with a false fallback. JavaScript required a string and strict Boolean equality. A nonblank configured name controls presentation. The plugin alone decides whether to dispatch. Static comparison confirmed only the corresponding `LalaLaunch.CustomMessageNN` action for every original DEV slot. [Fixed examples](completion/NestedMessages.jpg) show reduced and ellipsized slot 06 and unavailable 10 without editing settings. No active feedback, expiry or delivery claim.

Only the read-only Boolean `LalaLaunch.ShiftAssist.Enabled` from [CORE 028 #1039](https://github.com/Lalabot77/LalaRaceAssist/pull/1039) supplies ON/OFF. Missing or invalid values disable the existing `LalaLaunch.ShiftAssistToggle` and show UNAVAILABLE. Runtime State never supplies saved enablement. [#1036](https://github.com/Lalabot77/LalaRaceAssist/issues/1036) still needs native true/false, persistence and reload. CORE 028 was never installed.

## Touch incident and safe navigation

At 17:23:44 UTC in 005A a click intended for Next reached Brightness + (100 → 100). The DEV idle Raise face occupies x 271–526, y 458–532 in the 1060 × 540 design. The renderer can draw temporary controls above it. The dashboard has no second navigation button at that location.

In an isolated PREVIEW Idle copy a transparent witness matching that exact rectangle linked only to the metadata page. The extra H2H fixture label over the title belongs only to this probe. The [renderer bar](completion/Bar.jpg) [remained under the pointer](completion/Hover.jpg) beyond four seconds. Moving away and waiting three seconds [exposed the underlying face](completion/Hidden.jpg). A click at window (344,391), approximately design (456,518), [reached the local witness](completion/Witness.jpg). This demonstrates the interception risk when the bar disappears. The original pointer timing is unknown. A stale automation coordinate is plausible. A fixed timeout and overlapping dashboard controls were not established.

The [Calculator RETURN](completion/NestedCalculator.jpg) also lies partly beneath [transient WPF title controls](completion/TopChrome.jpg). A click at (710,30) minimised this fixture. Reactivating it and clicking the exposed lower edge at (727,37) returned to the correct hub. These coordinates describe one window size only. Use PREVIEW, favour persistent in-dashboard navigation, and recheck what is exposed after moving the pointer. Avoid renderer navigation above live controls and never retry a stale coordinate on DEV. No demonstrated dashboard-owned collision justified a layout or input change.

## Navigation and restart

Fixed examples, WPF at the same size, original ENGINEER. No data or hardware qualification. The Detail fixture used the PREVIEW pages with Detail Practice first under a temporary identity. The other routes below used the clean native reimport.

|Path|Observed result|
|---|---|
|[Fuel Detail](completion/Detail.jpg) → [settings](completion/DetailHub.jpg) → [Messages](completion/NestedMessages.jpg) → settings → [Detail](completion/DetailReturn.jpg)|Both reserve faces fit. Each measures 97 × 53 at y 46, starting at x 265 and 368 with a six-unit gap. Analysis starts at 474. DEV references StrategyContingencyRemove1L and Add1L separately. No reserve action exercised.|
|Detail → [Analysis](completion/Analysis.jpg) → [settings](completion/AnalysisHub.jpg) → [Calculator](completion/NestedCalculator.jpg) → settings → [Analysis](completion/AnalysisReturn.jpg) → Fuel → [Basic Practice](completion/DetailBasic.jpg)|Nested navigation recovered the labelled origin. RETURN FUEL was local in this fixture. The operational Burn Analysis Exit hold remains.|
|[Configuration](completion/ImportStart.jpg) → Idle → Gridding → [Basic settings](completion/BasicHub.jpg) → [Session](completion/BasicSession.jpg) → settings → [Basic Practice](completion/BasicReturn.jpg)|PREVIEW targets the labelled Practice example for that family. DEV origin-specific routes verified statically.|
|Advanced → [settings](completion/AdvancedHub.jpg) → [Driver](completion/AdvancedDriver.jpg) → settings → [Advanced Practice](completion/AdvancedReturn.jpg)|Correct mode on return and fixed unavailable example.|
|Close while on Advanced Practice → restart SimHub → Quick Run → [Configuration](completion/Restart.jpg) → [Basic Standby](completion/Recovery.jpg)|Quick Run saved Configuration as last idle and selected screen. The transient Advanced page did not persist. The fresh session recovered through RETURN. No promise of live phase or mode persistence.|

## Editor round trip and resources

Exported each clean revised template through Dash Studio before testing Save. Saved, closed and reopened [DEV](completion/EditorDEV.jpg) and [PREVIEW](completion/EditorPREVIEW.jpg) in the editor. Both reopened with their 113 and 180 screens respectively. **Save is not identity-preserving.** The private editor copies acquired root IDs `86992d2b-987b-44fe-9be0-a0c674d2243e` and `0d820fcd-b466-4b5a-a9bb-8971de67a59d`. Each gained 33 font files and a backup, plus 99 and 173 PNGs respectively. The editor rewrote defaults and SVG cache URLs, added null listing fields and rounded one DEV width by about 10⁻¹³. The exports include both local SVG files and Roboto Regular and Bold. The inherited SVGPath cache strings reference the old title. Local WPF gears rendered and the editor regenerated paths for the correct folder. Browser rendering and an isolated font installation remain untested.

Save also added SimulateKey=true and MyButton defaults to 19 disabled PREVIEW faces. All retained IsEnabled=false, key 0 and no modifiers in that editor copy. Do not distribute a resave without rechecking. The retained PREVIEW has zero operational actions, simulated keys and executable bindings. Editor-generated copies are off host. After moving them away with SimHub closed, imported [DEV](completion/ImportDEV.jpg) ([success](completion/SuccessDEV.jpg)) and [PREVIEW](completion/ImportPREVIEW.jpg) ([success](completion/SuccessPREVIEW.jpg)) through Import dashboard. No overwrite or identifier repairs.

Every original DEV widget file remained byte-identical through the parent save and reopen, including H2H. Retain the [005A isolated H2H switching and two-window evidence](Native.md#metadata-and-h2h) and [#1035](https://github.com/Lalabot77/LalaRaceAssist/issues/1035). The repeated instance ID remains. Parent save does not exercise separate widget reserialization, live aliasing or key paths.

## Verification and decision

1. **Compilation** · No shared source or project change. Used the exact Windows-qualified DLL. No rebuild.
2. **Automated logic passed** · 14 dashboard tests and [candidate checks](verify.py) with [JS cases](verify.cjs). 50 saved/runtime combinations, 213 utility and reserve expressions, 100 slot scenarios, 768 phase cases, 799 home bindings × 3 input sets, 103 field cases, 726 Fuel cases, 48 fixed details, 21 service steps and 76 Pit expectations.
3. **Static and integration** · Standard audit passed. CRC, references, 98 DEV and 172 PREVIEW reachable interactive pages, bounds, returns, file hashes and IDs passed. Compared protected Main, Fuel, Pit and overlays with 004B, original Button Box and resources with production, original Fuel Calculator and class sidecar with the calculator export, Launch and Rejoin with preserved sources. Advisory contracts exited 1 with 28 error, 26 warning, 21 information and zero unresolved groups. Six production errors, inherited Launch ToggleLaunchMode and 21 separate-branch properties. Registrations checked at #1032 and #1039. Keep #943, #944, #950, #960, #1016 and #1017 open. Property Snapshot list reviewed. Existing Pit and ShiftAssist groups apply.
4. **Manual SimHub** · Passed the disconnected scope above with the editor and WPF limitations recorded. Carry forward [005A utility and independence evidence](Native.md#what-the-renderer-showed). No live action, reset, key, physical display, replay or connected acceptance.

Retain [Stage A rollback](https://github.com/Lalabot77/LalaRaceAssist/commit/0e819290a2c0fb8ce1c65da733ba30fd20ff8197) and shelved [v0.4.0 #1018](../2026-12-26_Strategy_Dash_004B/README.md) at da2fb1de07ad481b70d7d4a1bb253010d743b05a. Keep CORE 024B–D, STRATEGY 020A, deferred 020B and the Burn Analysis Exit FuelRemove1 versus BurnDisplayToggle safety referral. Retain both DASH conversations and worktrees. Review disconnected evidence only. No production replacement, release or merge.
