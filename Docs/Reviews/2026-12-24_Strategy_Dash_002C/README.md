# TASK 002C — DASH — Complete Main Screen Presentations

**OWNER REVIEW** · UKSIM desktop · Existing conversation · [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904) · [Draft #1018](https://github.com/Lalabot77/LalaRaceAssist/pull/1018) · [Allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8036997506) · [Released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8037659869)

[Open the illustrated review](Strategy_Dash_Owner_Review_v0.2.1.pdf) · [PREVIEW, local navigation only](Lala-Strategy%20Dash%20PREVIEW.simhubdash) · [DEV, live controls](Lala-Strategy%20Dash%20DEV.simhubdash) · [Accepted pilot and original comparisons](../2026-12-24_Strategy_Dash_002B/README.md)

**Use Lala-Strategy Dash PREVIEW for review.** Both v0.2.1 dashboards are already installed on UKSIM. In Windowed Quick Run look for the amber PREVIEW label. Tap any card or the pictured button row to advance, the left title to go back, the other mode on paired views to compare, or the gear for Configuration. RETURN goes to Standby. The final view wraps to Standby. The example readings are fixed and independent. DEV has real actions and requires a separate controlled test for commands.

The [owner accepted the pilot](https://github.com/Lalabot77/LalaRaceAssist/issues/904#issuecomment-8034124025) at `f2c5baeb`. The common header, blue card bands, four and nine tile hierarchy, separate pushbuttons, local modes and information refinements carry forward. **Decide whether to accept the 24 additional pairs** on pages 6–29 for design. Pages 3–5 show the shared screens, grid and formation. Page 30 shows DEV. No release decision is requested.

- Compare pit advice, request and plan margin on pages 17–18. The fill recommendation and driver's MFD request can differ.
- Review repetition on pages 10, 12 and 20–24. Solo repeats profile lap or pit loss. Some pit views repeat the request, repairs or limit. Consider using that space for a larger cue.
- Desktop WPF window controls can cover the upper edge of navigation. The lower edge worked here. Check physical touch targets separately. Page 20 combines a 23 m box example with 148 m to the line. Those distances cannot describe a single approach.
- New detail pages, release packaging and any shared subsystem changes remain outside this checkpoint. Earlier [static drawings](Main-screen-pairs.pdf) and [v0.2.0 source](Lala-Strategy-DEV-002C.simhubdash) remain as historical evidence at `cfe9e51b`.

## Illustrated walkthrough

These are SimHub 9.13.11 WPF captures at 800 × 408 of the 1060 × 540 PREVIEW design. The two columns link each original view. The first pair shares both modes. The remaining rows show Basic and Advanced. Each row describes the intended reading and an owner check. Static values demonstrate layout only. They cannot prove DEV's live data, transitions or command delivery.

|PDF|Phase|First view|Second view|What to read|Review point|
|---|---|---|---|---|---|
|3|Standby and configuration|[Standby](images/view00.jpg)|[Configuration](images/view01.jpg)|Check readiness, monitor state, roster size and brightness before a session. Both modes share Standby.|The gear opens Configuration. RETURN leads back to Standby here. Detail destinations marked planned are outside this review.|
|4|Gridding|[Basic](images/view02.jpg)|[Advanced](images/view03.jpg)|Compare the 52.0 L target with 52.0 L measured. Read the total race requirement separately.|The next fill is 24 L. The MFD requests 27 L. Can you tell which figure the driver has selected?|
|5|Formation|[Basic](images/view04.jpg)|[Advanced](images/view05.jpg)|The example carries 66.0 L against a 50.9 L start target. The green margin belongs to the selected plan.|Look for the change to no stop. The dashboard uses the existing formation allowance once.|
|6|Practice garage|[Basic](images/view06.jpg)|[Advanced](images/view07.jpg)|Read conditions before deciding whether the stored reference suits the session. Check endurance and samples.|The fuel model can be ready while shift learning is still sampling. Are those two states easy to distinguish?|
|7|Qualifying garage|[Basic](images/view08.jpg)|[Advanced](images/view09.jpg)|Start with laps in the tank, then compare last and best lap. The car is still in the garage.|The remaining time sits beside pace references. Neither view shows physical gaps here.|
|8|Pre-race|[Basic](images/view10.jpg)|[Advanced](images/view11.jpg)|Compare the start target with the measured fuel. The race total includes fuel planned for later stops.|In DEV the minus and plus controls adjust contingency in litres. They change the recommendation only.|
|9|Practice running|[Basic](images/view12.jpg)|[Advanced](images/view13.jpg)|Read the current lap and best time together. Endurance and sample counts show the state of the run.|Compare recent pace with the stint average. Check whether the shift-learning state remains legible at a glance.|
|10|Solo qualifying|[Basic](images/view14.jpg)|[Advanced](images/view15.jpg)|Pace and profile replace traffic. The profile lap appears twice in Basic.|Advanced repeats pit loss. One option is to use the spare space for time remaining in Basic and remove the repeated loss in Advanced.|
|11|Open qualifying|[Basic](images/view16.jpg)|[Advanced](images/view17.jpg)|Four tiles retain range and pace while the bottom right shows the cars physically ahead and behind.|The two gaps are separate. Missing or wrong-side gaps should disappear. Actual traffic changes still need a live check.|
|12|Solo qualifying outlap|[Basic](images/view18.jpg)|[Advanced](images/view19.jpg)|The outlap label replaces lap timing. A stored profile remains visible while physical traffic stays hidden.|This shares the solo repetition issue. Unknown qualifying type also uses the traffic-free layout on an outlap.|
|13|Open qualifying outlap|[Basic](images/view20.jpg)|[Advanced](images/view21.jpg)|Look at the ahead and behind gaps while preparing a timed lap. The endurance estimate stays in view.|Can you find both gaps without confusing either number with the session clock?|
|14|Race outlap|[Basic](images/view22.jpg)|[Advanced](images/view23.jpg)|Time the new lap and check fuel range after leaving the pits. The session determines the title.|The recorded stop loss appears in Pit Debrief. Compare it with the profile reference. They describe different events.|
|15|Awaiting an estimate|[Basic](images/view24.jpg)|[Advanced](images/view25.jpg)|An unknown stop count leaves the decision open. The driver can still see endurance and timing.|The MFD request can exist before a plan. Check that the visible request cannot be mistaken for strategy advice.|
|16|No-stop race|[Basic](images/view26.jpg)|[Advanced](images/view27.jpg)|Start with the finish margin and the burn needed to reach the flag. The next service tile says no refuel.|The selected plan has no pit window. Check the distinction between tank range and laps to the finish.|
|17|One-stop race|[Basic](images/view28.jpg)|[Advanced](images/view29.jpg)|Read the pit decision before the forecast. Compare the advised 31 L with the 32 L request.|The current deficit and the positive margin after the planned fill refer to different points in the race. Are the signs clear?|
|18|Multi-stop race|[Basic](images/view30.jpg)|[Advanced](images/view31.jpg)|Tank space limits the next stop. The forecast is unavailable. The negative margin includes only the next planned fill.|A further stop can still be required. Is the scope of the after-stop figure clear enough?|
|19|Final laps|[Basic](images/view32.jpg)|[Advanced](images/view33.jpg)|The driver still needs a finish margin and burn target. The result waits for evidence that the player has finished.|Leader finish and player finish are separate events. Automatic priority between them still requires verification.|
|20|Pit entry|[Basic](images/view34.jpg)|[Advanced](images/view35.jpg)|The entry cue and line distance lead. The box distance and line distance are independent example values and cannot describe one approach.|Check the repeated request and repairs values. Compare prominence of the cue with the speed and limit.|
|21|Pit lane|[Basic](images/view36.jpg)|[Advanced](images/view37.jpg)|Read distance to the box, speed and the limit. Compare the MFD request with the next fill.|The request and repairs each appear twice. Consider giving speed more space if these duplicates are removed.|
|22|Box approach|[Basic](images/view38.jpg)|[Advanced](images/view39.jpg)|A red brake cue accompanies the short distance. Basic repeats the MFD request in two cards.|Review the size of the brake cue. The automatic pit intervention is separate and did not trigger during this test.|
|23|Pit service|[Basic](images/view40.jpg)|[Advanced](images/view41.jpg)|Read elapsed and remaining time, then compare litres added with litres still to go.|The 32 L latched target equals 12.5 L added plus 19.5 L remaining. The MFD request is separate and can change.|
|24|Leaving the box|[Basic](images/view42.jpg)|[Advanced](images/view43.jpg)|Distance and time to exit lead the screen. Predicted position and caution are grouped below.|Check the separation between projected exit position and current class position. The speed limit repeats in Basic.|
|25|Pit exit|[Basic](images/view44.jpg)|[Advanced](images/view45.jpg)|Rejoin caution moves to the first card. Measured fuel and range stay visible beside it.|Look for the car behind and the exit estimate. The automatic rejoin overlay still needs a separate runtime check.|
|26|Race finish|[Basic](images/view46.jpg)|[Advanced](images/view47.jpg)|Compare class and overall position with the finish fuel and sample count. The controls are withdrawn.|The winner, gap and best laps occupy separate cards. Long names and the actual finish snapshot still need testing.|
|27|Session complete|[Basic](images/view48.jpg)|[Advanced](images/view49.jpg)|A non-race session ends with timing, fuel, conditions and learning progress.|Check whether the session label and stored profile are enough to explain the numbers without race results.|
|28|Observer|[Basic](images/view50.jpg)|[Advanced](images/view51.jpg)|Only session and activity remain. The message explains why driver information and commands are unavailable.|Both modes withhold calls. A real change of driver role still needs a test for stale data.|
|29|Unavailable data|[Basic](images/view52.jpg)|[Advanced](images/view53.jpg)|The display waits for valid context. Unknown labels are explicit and the service row is absent.|Check whether a single explanation would read better than the repeated unknown labels. Recovery requires runtime evidence.|

## What the driver sees

|Earlier static PDF pages|When|Basic priorities|Advanced additions|
|---|---|---|---|
|1–2|Practice or qualifying garage|Conditions, stored profile, learning samples and endurance. Qualifying leads with laps remaining.|Fuel basis, profile lap, timing, confidence and condition history. No physical traffic.|
|3|Race garage or pre-grid|Start target against measured or valid setup fuel, selected plan, total, margin and conditions.|Contingency −/+ invokes the existing one-litre adjustment actions. Only the recommendation changes. MFD and the advised fill stay separate.|
|4|Practice running|Current lap, timing, endurance, samples and shift learning.|Stint pace, conditions and profile references.|
|5–8|Solo or open qualifying, flying lap or outlap|Timing, endurance and pace. Only open qualifying displays nearby cars.|Separate ahead and behind gaps. A missing or wrong-side gap is withheld. Unknown qualifying type on an outlap shares the traffic-free layout.|
|9|Practice or race outlap|Timing, conditions, fuel range and pace.|Pit debrief with a validity gate. The title follows the session.|
|10–13|Race estimate pending, no stop, one stop or multiple stops|Withhold the decision until classified. No stop leads with finish margin. One and multiple stops lead with range, the pit window, the next fill and the driver request.|Burn source, reserve, selected forecast, position and post-stop margin. A negative margin after a planned stop can still imply another stop.|
|14|Last lap likely, time expired or leader finished|Keep the player's fuel decision visible while racing continues.|Use the leader-finished title on 850. Personal results require player finish evidence.|
|15–20|Entry, lane, approach, service, departure and exit|Entry cue, speed, box distance, service progress and rejoin context take priority over race estimates.|Distinguish measured fuel, latched target, added fuel, remaining fuel and exit prediction.|
|21–22|Player finish or session complete|Results, best laps, remaining fuel and average burn. Non-race sessions show a timing and learning summary.|Class and overall field sizes, class winner, gap and fuel sample count. No operating row.|
|23–24|Observer or unsupported context|Withhold driver calls and commands. Show the available session and activity labels.|Same safe state. Mode and settings remain accessible.|

Idle, Configuration, grid, start ready and formation continue from 002B. The Basic grid and formation footer now places the MFD request beside the conditions. Start and total requirements still use the existing StrategyDash and PreRace results. No formation allowance is added by the dashboard.

## Native structure and authority

- Both homes use identical visibility functions under SessionType and ActivityPhase. There are 26 conditional layers per home including grid and formation. The shared Idle background handles a stopped game. Select a layer in the hierarchy to edit it, then restore its visibility binding and editor state. The editor initially shows Unavailable. The locked full-size background prevents overlap.
- There are 20 root screen entries. Two homes and two shared backgrounds support fourteen menu destinations including the plain menu in each mode. The two additional entries are automatic pit and rejoin overlays. Local navigation uses explicit GoTo targets and a dedicated RETURN. The H2H and Shift Learning routes highlight their menu positions. Full detail pages remain separate work.
- The four pushbuttons retain the existing tyre, refuel, DATA and source actions. Source stays disabled when refuel is off. The original AutoPit and Rejoin Assist interventions and their two widgets are carried forward with driver gates. The pit cancel remains MsgCx. Unassigned key simulation is off. Automatic overlays, cancellation, re-entry and interaction with finish states need runtime evidence. LaunchScreen and the unresolved launch action remain outside this main-screen change.
- The race estimate follows the 400/410/420/430 catalogue. Fuel.PitWindowState and Fuel.PitWindowLabel own the stable decision. SelectedOpeningLap and SelectedClosingLap only describe a forecast. Unsupported zero or inverted ranges show dashes. Fuel.Refuel.NextText and Valid govern the next service. PitSvFuel with dpFuelFill describes the request. Fuel.Delta.AfterStop.Selected is plan-based. It is not a measurement of the completed stop.
- Fuel.LapsRemainingInTank is shown only with positive measured fuel and a stable burn basis. Setup fuel is explicitly labelled in eligible pre-green views. The live timing examples depend on iRacing lap-time channels. No range, pace, race classification or formation math is recreated. The profile card displays the stored reference and sample count. Fuel-model readiness is a separate signal.
- Session finish and a player snapshot suppress routine service guidance. When 850 hides ordinary pit activity, Pit.Box.Active, RejoinCurrentPitPhase and OnPitRoad retain the physical context. This is a presentation rule to verify. The numeric pit phase mirror, transition timing, stale withdrawal, finish snapshot availability and observer recovery are still runtime gates. The two automatic overlays retain separate SimHub trigger expressions.
- Field contracts are documented in the [parameter inventory](../../Internal/SimHubParameterInventory.md), [dashboard integration](../../Subsystems/Dashboard_Management/Dash_Integration.md) and [pit controls](../../Subsystems/Pit_System/Pit_Commands_And_Fuel_Control.md). The [construction standard](../../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md) governs import and export.

## Native evidence and installation

At normal exit on 24 December 2026 both new folders were retained under `C:\Program Files (x86)\SimHub\DashTemplates` with all their files, including the DEV backups. No prior candidate was removed. The branch packages are ZIPs containing editable Dash Studio definitions. Open their root .djson files and edit the native hierarchy. Preserve local edits before any future replacement.

|Installed title and version|Dashboard ID|Installed root .djson SHA-256|Review archive SHA-256|
|---|---|---|---|
|Lala-Strategy Dash DEV v0.2.1|`c322d0d4-c982-47b6-a798-d31eeee1b79e`|`84e2e41fa63c6a2952f9bf52db1db87271d3a054f321ab742e78b1bef349e29f`|`f50943642b6ed161c92a508e5a6a1d639a6634668811ca32b7f4e295a38ec91f`|
|Lala-Strategy Dash PREVIEW v0.2.1|`62ae84cc-aaee-51eb-ae25-59824ccada19`|`1b4fd3f117799d31dec1e2b6015bc5a4a57a83f7b463dfc82f967948f7683a67`|`2afd038c51c0a6252dfb7c951a55d6f8193fd71ccc2784d021bf7547ef949dd2`|

- SimHub discovered templates installed by extraction into new, previously absent folders. Both opened in Dash Studio. DEV was saved, exported and [reopened in the editor](images/dev-reopened.jpg). The editor initially shows Unavailable. Compare [Basic Standby](images/dev-idle.jpg), [Configuration with Advanced selected](images/dev-menu.jpg) and [RETURN to Advanced](images/dev-return.jpg) with the game stopped. These captures show actual offline UI, including configured brightness.
- In the reopened editor test [Advanced was selected](images/dev-test-advanced.jpg). A second [Quick Run opened in Basic](images/dev-quick-basic.jpg) while the first remained open. [Advanced remained selected after closing Quick Run](images/dev-after-quick.jpg). The Quick Run image also shows title bar interference. This tests desktop windows within one process.
- Against reviewed head `cfe9e51bfbccd740a542f6ef8f7ead5c618461bc`, DEV retains all screen definitions apart from default border and lock serialization and retargeted SVG paths. Positions, formulas, actions and both widget definitions match. Root identity, metadata and editor window geometry changed. Native export SHA-256 `e2d1d6ed99d2dcbbce4d5ac88fc35ffb0f1c720a29630762aef4572c88400ef3` matched 61 installed files. All 28 published members match installed bytes. The private original retains 33 extra font files added by SimHub. Both shareable packages keep licensed Roboto Regular and Bold, licence and notice.
- PREVIEW uses the shared pilot examples and fixed values for each added phase. The original nine-member export matches the installed files byte for byte. Automatic approval review blocked an extra editor save and a native Save As over source integrity and filename concerns. PREVIEW remained unchanged. Fresh isolated extraction verified both archives. A native wizard reimport, a second PREVIEW export and a clean-client font test remain unverified.
- DEV depends on SimHub WPF, DataCore game and iRacing telemetry, registered LalaLaunch properties and actions, and the bundled DashRejoinWidget and VertTrafficDisplay. Installed LaunchPlugin.dll assembly 1.1.0.0, SHA-256 `12a6a9b4790daaca08aded688182ef31a2d080e380fe7b5c2990e16125904b45`, loaded and ran offline. The source commit of that binary is unknown. PREVIEW has no LalaLaunch or telemetry dependency. A plugin-absent host was not exercised.
- Normal exit logged without WARN or ERROR. Restored 17 changed settings, backup and cache files. Archived two new test screen states after matching the screen IDs. The other 3,236 protected files match the closed baseline, including 1,863 template files, 1,152 plugin data files, 220 protected logs and the DLL. The separate Documents property snapshot also matches. Private recovery copies and editable trees stay outside Git.
- Production baseline `f32564950c124cf0f3991f567d3dce7843625754`. Unchanged Strategy archive SHA-256 `d257ca3f138e676a98d1ad7c1352d53f6fed84d35d0b1709abed07e9db5cc673`. Unchanged installed production definition SHA-256 `1fd8765f2581d2d618c92c9ee6d105f131bc04ff9b3942a4458f7b3878f78c7f`.

## Verification

Run at repository root with Python and Node. The last command includes all manifest packages and reports existing findings.

```powershell
$review = 'Docs/Reviews/2026-12-24_Strategy_Dash_002C'
python "$review/verify.py"
python Tools/test_dashboard_contracts.py
python Docs/Internal/VersionManifestAudit.py
python Tools/Audit-Dashboard.py "$review/Lala-Strategy Dash DEV.simhubdash" "$review/Lala-Strategy Dash PREVIEW.simhubdash"
python Tools/Audit-Dashboard.py --contracts "$review/Lala-Strategy Dash DEV.simhubdash" "$review/Lala-Strategy Dash PREVIEW.simhubdash"
```

|Level|Result|
|---|---|
|Compilation|Skipped. No C#, project or build change.|
|Automated logic|14 dashboard tests passed. [Package checks](verify.py) and [JavaScript tests](verify.cjs) passed 768 synthetic phase cases, 702 JavaScript sites with null, undefined and zero, and 11 targeted cases.|
|Static and integration|DEV has 4,825 items and 106 action sites. All 490 NCalc expressions parsed with NCalc 3.1.0.0, including 16 nested style expressions and two overlay triggers. PREVIEW has 4,761 items, no formulas, operational actions, input mapping, key simulation or scripts. Its 214 buttons target only the expected local screen IDs. Version audit passed. Full contract audit returned six errors, 23 warnings and 16 informational groups elsewhere. Three obsolete launch action references, two PitExit gap references and a traffic helper version account for the errors. Neither review package has a finding. Property Snapshot list reviewed: yes, no shared exports changed.|
|Manual SimHub|DEV offline editor save, reopen, WPF menu and mode return, two-window check and export verified. PREVIEW rendered all 54 screens, including wrap to Standby. No replay, connected testing or service dispatch.|

**Still open** · Phone, tablet and web rendering, font portability, independent physical devices, restart persistence, automatically selected phases, stale data recovery, pit and finish precedence, overlays and cancellation, service effects, real values and timing. Refer cross-subsystem changes to the owning team. No shared change was made.

**RETAIN** draft #1018, worktree, existing conversation, both installed dashboards and earlier evidence for owner review. UKSIM is released. No merge or production replacement.

RETURN TO: Lala Dashboard Development
