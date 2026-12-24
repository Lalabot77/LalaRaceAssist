# DASH 002D — Main Screen Design Refinement

**OWNER REVIEW** · UKSIM desktop · Existing conversation · [#904 disposition](https://github.com/Lalabot77/LalaRaceAssist/issues/904#issuecomment-8041649442) · [Draft #1018](https://github.com/Lalabot77/LalaRaceAssist/pull/1018) · [UKSIM allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8049521266) · [Released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8049925282)

[Owner briefing with all 54 native examples](Strategy_Dash_Owner_Review_v0.2.2.pdf) · [Compare 002C and 002D side by side](Strategy_Dash_002D_Comparisons.pdf) · [PREVIEW with local navigation only](Lala-Strategy%20Dash%20PREVIEW.simhubdash) · [DEV with real actions](Lala-Strategy%20Dash%20DEV.simhubdash) · [002C WPF evidence and previous hashes](../2026-12-24_Strategy_Dash_002C/README.md)

**Review the main screens in v0.2.2.** Both candidates remain installed on UKSIM. Check the class comparison and outlap priorities on briefing pages 10–14, the multi-stop margin on page 18 and pit service through rejoin on pages 20–25. Accept the layout or identify a phase and mode for revision. Shared detail pages and production acceptance require separate decisions.

The 30-page briefing compares Basic and Advanced. The 27-page comparison places the earlier 002C WPF captures on the left and 002D on the right. Both use fixed examples, including the historical pit-entry distances on the left. Each phase is a separate snapshot. Repeated timestamps across pit phases do not represent elapsed time.

Use PREVIEW for the walkthrough. A card or the pictured pushbutton row advances to the next view. Tap the left title to go back, the opposite mode to compare a pair, or the gear for Configuration. RETURN leads to Standby. The last view wraps. DEV has real controls. Do not operate service commands during visual verification.

## What changed

|Comparison pages|Driver decision|Presentation and limits|
|---|---|---|
|1–3|Select the mode and confirm start readiness.|The upper 44 design pixels are clear of main-screen touch targets. The controls begin below the identity band. Gridding and formation share the limit indicator and keep conditions on the cards.|
|4–7|Check remaining session time, readiness and start guidance.|Practice retains timing and learning. Qualifying garage adds the class reference and personal comparison. No garage traffic. Start guidance remains with PreRace and StrategyDash.|
|8–9|Compare qualifying pace against class pole.|Read live class position, class session best, own best and the signed difference. Advanced adds the last-lap difference, pole car and class scope. Only open qualifying has physical gaps.|
|10–12|Prepare for the next lap.|Conditions, track usage and tank range lead. Open qualifying retains traffic. Solo and unknown qualifying types omit it. Race outlap keeps delivered fuel, stop loss, burn target and next fill. Practice uses profile references in the shared outlap.|
|13–17|Decide whether more fuel is required.|Unknown classification withholds stop advice. No-stop and final laps keep the finish margin. One-stop and multi-stop views label the margin after the driver's request. Further visits, reserve and projected distance remain visible for a multi-stop race.|
|18–20|Compare service advice and selections before stopping.|The recommended fill, MFD amount, measured fuel, tank space, selected tyres and fast repair take priority. Distance stays available. The two automatic overlays, triggers, widgets and actions are unchanged.|
|21–23|Track service, departure and rejoin.|The box countdown, fuel delivered, latched target and remaining litres are distinct. On release the measured uplift replaces in-box progress. Check predicted class exit, estimated traffic and the debrief state.|
|24–27|Review results or withhold invalid driver information.|Finish and session summary omit live countdowns and service controls. Observer and unavailable retain mode and settings access. Unknown context has a single explanation.|

The 1060 × 540 canvas, card style, four/nine information hierarchy, separate PBA controls, mode-specific homes and menu routes remain. The same ScreenIds support explicit navigation. No global mode setting, shared detail construction, command changes or new plugin logic. Within the 800 × 408 desktop example the 44-unit allowance is about 33 pixels. In the WPF test the floating title bar covered the identity strip and cleared the mode selectors, timer and gear. The bottom resize handle overlaps a small part of the lower row. Other scales and physical touch remain open.

## Source and validity review

- **Session limit.** CurrentSessionInfo.IsLimitedTime and IsLimitedSessionLaps independently select Telemetry.SessionTimeRemain and GameData.LapsRemaining. When both flags are true the lap count labels the clock. Lap-only sessions suppress the timer. Genuine zero remains visible. Missing, negative, non-finite, sentinel or unconfirmed inputs show dashes. The clock rounds up to the next second and can exceed 24 hours. Projected fuel laps are separately labelled. There is no simulator-time switch.
- **Qualifying.** Car.Valid, a present player index and positive Car.Player.PositionInClass supply LIVE CLASS. This is the existing effective/live class context with its native fallback, which can differ from qualifying order. Overall position is never substituted. LeagueClass.Enabled and LeagueClass.Player.Valid identify cohort scope. ClassBest.Valid, a resolved holder and positive ClassBest.BestLapTimeSec gate the current class pole reference. The comparison is the personal best or last lap minus that reference, rounded at displayed millisecond precision. Positive is slower. ClassBest.GapToPlayerSec is physical separation and is excluded. Open qualifying uses valid signed Car.Ahead01P and Car.Behind01P gaps only.
- **Conditions.** CurrentSessionInfo.SessionTrackRubberState supplies the current session's reported usage. It is a description and has no measured grip implication. Surface.TrackWetnessLabel and track and air temperatures are separate. Missing usage is withheld. The correct session and update behaviour still require runtime qualification.
- **Fuel.** SessionType 430 owns multi-stop classification. Fuel.PitStopsRequiredByFuel supplies the capacity estimate. Fuel.Pit.NeedToAdd is the live base requirement above current fuel, excluding contingency. Fuel.Refuel.Valid and NextText govern the next advised fill. PitSvFuel and dpFuelFill identify the MFD request. The selected Fuel.Delta.AfterStop.Selected margin follows DATA and SOURCE and includes reserve. It describes the requested amount before tank-space clamp. It cannot prove actual delivery or the final result after every future visit.
- **Read comparison page 16 or briefing page 18.** With 28.4 L measured, the example needs a further 116.7 L before reserve. The estimate is two fuel stops. The advice is 62 L, the request is 60 L and the reserve is 2 L. The displayed −58.7 L is the remaining margin after that request. Amber signals further fuel is needed. A negative final or single-stop margin remains red. The original pit-window warning state stays red. A valid zero and missing advice have different displays. No stop, reserve or fuel projection is calculated by the dashboard.
- **Pits.** The four dp tyre change flags show selected wheels. The PBA retains tyre mode. dpFastRepair and FastRepairAvailable distinguish selection from available count. Pit.Box.RemainingSec remains repair-aware. Fuel.Pit.AddedSoFar, WillAddRemaining and Box.WillAddLatched are shown only with active boxed refuelling. Comparison page 21 uses 12.5 L added and 19.5 L remaining against 32 L, with 40.9 L measured. Departure shows 60.4 L after a 32 L uplift from 28.4 L. Pit.Debrief.Service.FuelAddedLitres requires a recognised stop state and a finite measurement. Zero is meaningful. Pending stop loss is withheld until final validity. PitExit.Valid, a race session and positive rank gate estimated exit class. Gaps additionally require a named car number and a positive interval. The blended PitExit.TimeToExitSec supplies the estimate.
- **Dependencies.** DEV uses existing LalaLaunch exports and actions, SimHub DataCore and iRacing channels, DashRejoinWidget and VertTrafficDisplay. PREVIEW has fixed values and no plugin or telemetry binding. Both include Roboto Regular and Bold with licence and notice. DEV needs a compatible LalaLaunch build exposing the registered properties and actions. The tested host used the ENGINEER 003F candidate retained by 003G, with no DLL replacement. Loading and standby were observed. Live compatibility and a minimum supported build remain unverified.

See [Dash integration](../../Subsystems/Dashboard_Management/Dash_Integration.md), [Opponents](../../Subsystems/Race_Awareness/Opponents.md), [fuel accounting](../../Subsystems/Strategy/Fuel_Model_Subsystem.md#actual-fuel-added), [property inventory](../../Internal/SimHubParameterInventory.md) and [native construction and retention](../../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md#development-dashboard-retention).

## Potential plugin improvements for the subsystem owners

No shared change was made. These are follow-up proposals.

1. Opponents could expose a qualifying-specific class rank with cohort, timing-sheet validity and age. That would distinguish a computed League ranking from a native seed when live class order is incomplete.
2. Fuel Model could publish a valid, plan-wide residual after all remaining fills with basis, clamp and reserve context. Today a single requested-fill margin cannot determine whether the complete plan is feasible.
3. Dashboard state could supply a normalised session-limit display with explicit time, lap, combined, expired and unavailable states. Track Learning could expose current-session usage with provenance and freshness.

## Verification

|Level|Result|
|---|---|
|Compilation|Skipped. Native dashboards, test scripts and review documentation only. No solution or plugin change.|
|Automated logic|14 dashboard regressions, 768 phase cases, 799 JavaScript sites with null, undefined and zero, and 103 targeted field checks passed. Inputs are synthetic.|
|Static and integration|DEV has 4,969 items across three definitions, 106 action sites, 487 NCalc expressions and 799 JS expressions. All 487 parsed with NCalc 3.1.0.0. The saved definition retains every reviewed expression. Both packages passed structural and bounds checks. Compared phase predicates, mode targets, PBA actions, overlays and widget bytes with 002C. Version manifest passed. The repository contract audit has six existing errors, 23 warnings and 16 informational groups elsewhere. No finding names either candidate. Property Snapshot list reviewed: yes, no shared exports changed.|
|Manual SimHub|SimHub 9.13.11 offline. DEV opened, saved, closed, reopened and ran in WPF. Checked mode and menu navigation. PREVIEW opened in the editor and ran through all 54 WPF screens. Declined saving editor state for PREVIEW. Both exported via Dashboards → More. No service dispatch, connected testing, replay or production change.|

PREVIEW has 5,057 items, 54 labelled views and exactly 214 GoToScreen buttons. The [verifier](verify.py) checks expected targets, script and binding absence, action strings, input mapping, simulated keys, widget and file exclusions, the empty resource archive and SVG contents. The [field checks](verify.cjs) execute the actual packaged JS formulas with mock property readers.

```powershell
$review = 'Docs/Reviews/2026-12-24_Strategy_Dash_002D'
python "$review/verify.py"
python Tools/test_dashboard_contracts.py
python Docs/Internal/VersionManifestAudit.py
python Tools/Audit-Dashboard.py "$review/Lala-Strategy Dash DEV.simhubdash" "$review/Lala-Strategy Dash PREVIEW.simhubdash"
python Tools/Audit-Dashboard.py --contracts "$review/Lala-Strategy Dash DEV.simhubdash" "$review/Lala-Strategy Dash PREVIEW.simhubdash"
```

## Native evidence

UKSIM desktop, SimHub 9.13.11, v0.2.2. The 1060 × 540 designs ran at 800 × 408. The editor images show editable structures at 100%. Each PREVIEW image shows a fixed layout with local navigation only. The table describes what to look for in each pair. Next wrapped from Unavailable to Standby. The grid selector switched modes, the gear opened Configuration and Return led to Standby.

|Phase|Basic|Advanced|Review point|
|---|---|---|---|
|Standby and configuration|[Standby](images/view00.jpg)|[Configuration](images/view01.jpg)|The header moves below the desktop window controls. The fixed PREVIEW tour keeps the same local return route.|
|Gridding|[Basic](images/view02.jpg)|[Advanced](images/view03.jpg)|The clock now uses the current session limit flags. The start target, measured fuel and next service remain distinct.|
|Formation|[Basic](images/view04.jpg)|[Advanced](images/view05.jpg)|The session limit takes the former header temperature slot. Conditions remain on the cards. Formation fuel stays under PreRace authority.|
|Practice garage|[Basic](images/view06.jpg)|[Advanced](images/view07.jpg)|Check the remaining session time beside the phase title. Profile readiness, endurance and the learning samples remain together.|
|Qualifying garage|[Basic](images/view08.jpg)|[Advanced](images/view09.jpg)|The class benchmark and personal laps replace repeated references. A missing class time withdraws the comparison. Garage traffic stays hidden.|
|Pre-race|[Basic](images/view10.jpg)|[Advanced](images/view11.jpg)|Compare the measured start fuel with the recommendation and total. In DEV, plus and minus adjust contingency only.|
|Practice running|[Basic](images/view12.jpg)|[Advanced](images/view13.jpg)|Keep timing and learning in view while the session limit stays visible above the cards.|
|Solo qualifying|[Basic](images/view14.jpg)|[Advanced](images/view15.jpg)|Read live class position, class pole and personal best together. Positive seconds mean slower than pole. No car proximity is shown.|
|Open qualifying|[Basic](images/view16.jpg)|[Advanced](images/view17.jpg)|The same benchmark sits beside physical gaps. The gaps describe cars on track, independent of the class comparison.|
|Solo qualifying outlap|[Basic](images/view18.jpg)|[Advanced](images/view19.jpg)|The dual limit shows both remaining timed access and the lap count. Track usage and range lead. Compare the pole before starting a lap.|
|Open qualifying outlap|[Basic](images/view20.jpg)|[Advanced](images/view21.jpg)|Find grip conditions, endurance and surrounding cars before the class lap comparison. The running stopwatch is omitted.|
|Race outlap|[Basic](images/view22.jpg)|[Advanced](images/view23.jpg)|Read the completed uplift and pit report before setting the next stint. Practice shares this layout with a profile reference in place of race advice.|
|Race estimate pending|[Basic](images/view24.jpg)|[Advanced](images/view25.jpg)|A working session timer does not imply a valid stop count. Driver requests and the unknown estimate remain separate.|
|No-stop race|[Basic](images/view26.jpg)|[Advanced](images/view27.jpg)|Look for the current finish margin and the fuel physically available. The second burn target in Advanced has been removed.|
|One-stop race|[Basic](images/view28.jpg)|[Advanced](images/view29.jpg)|The after-request margin is based on the selected MFD amount. The recommended fill and that request can differ.|
|Multi-stop race|[Basic](images/view30.jpg)|[Advanced](images/view31.jpg)|The base add excludes reserve. Two estimated visits and a signed margin after the request show why additional fuel may still be needed.|
|Final laps|[Basic](images/view32.jpg)|[Advanced](images/view33.jpg)|Zero time does not prove a player finish. The fuel decision remains visible until the owning subsystem confirms the result.|
|Pit entry|[Basic](images/view34.jpg)|[Advanced](images/view35.jpg)|Choose the fill and check tyre and fast-repair selections. A line distance replaces the dominant driving instruction in Advanced.|
|Pit lane|[Basic](images/view36.jpg)|[Advanced](images/view37.jpg)|The MFD tyre flags describe selected wheels. The separate PBA row still controls the tyre mode. Check the predicted class exit.|
|Box approach|[Basic](images/view38.jpg)|[Advanced](images/view39.jpg)|The distance to the box stays secondary to service choices. Dedicated automatic interventions and their triggers are unchanged.|
|Pit service|[Basic](images/view40.jpg)|[Advanced](images/view41.jpg)|Read fuel added, remaining and latched. The 12.5 L delivery plus 19.5 L remaining matches the 32 L target. Service time is repair-aware.|
|Leaving the box|[Basic](images/view42.jpg)|[Advanced](images/view43.jpg)|Measured fuel has risen from 28.4 L to 60.4 L. Completed uplift can be available while the final debrief is pending.|
|Pit exit|[Basic](images/view44.jpg)|[Advanced](images/view45.jpg)|Check rejoin context and the estimated gaps beside predicted class position. A pending stop report withholds final loss.|
|Race finish|[Basic](images/view46.jpg)|[Advanced](images/view47.jpg)|The timer and operating row withdraw at player finish. Compare results and fuel debrief in both modes.|
|Session complete|[Basic](images/view48.jpg)|[Advanced](images/view49.jpg)|A non-race summary keeps timing, conditions and learning. It has no countdown or service controls.|
|Observer|[Basic](images/view50.jpg)|[Advanced](images/view51.jpg)|Driver guidance and service actions remain unavailable. Check the header location in both modes.|
|Unavailable data|[Basic](images/view52.jpg)|[Advanced](images/view53.jpg)|The unresolved phase now has one explanation. A missing context cannot expose an old timer or numerical driving advice.|

[PREVIEW in Dash Studio](images/preview-editor.jpg) shows review buttons above the fixed groups. [Reopened DEV](images/dev-reopen.jpg) shows the editable Unavailable fallback. The offline test resolved [Basic standby](images/dev-start.jpg), switched to [Advanced](images/dev-advanced.jpg), opened [Advanced settings](images/dev-settings.jpg), selected [Basic in settings](images/dev-basic-menu.jpg) and [returned to Basic standby](images/dev-return.jpg). These show the installed plugin's idle state and desktop navigation. No PBA, simulated key, service or settings command was exercised.

## Installed identities and preservation

Reviewed 002C head `025b919b0b3edc1dfd810650dc144760f29c693d`. [Offline 002D candidate](https://github.com/Lalabot77/LalaRaceAssist/commit/09af804e5034b2899177dd24c2a36e23ec3be56a) includes the #1019 guidance on main baseline `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. No merge to main. Both v0.2.2 folders remain under DashTemplates. Each review package contains editable source.

|Installed v0.2.2|Dashboard ID|Root .djson SHA-256|Review package SHA-256|
|---|---|---|---|
|Lala-Strategy Dash DEV|`217e7680-75d2-4f5a-b2c7-1e12dab0cdfd`|`9618bb38a0f01c8c0c408ed5fe8dddbe34415f2ba53e58202849e8834eff84c1`|`2cdf2152a501f3983bda96526d0063325ce9c171e2572900084216ebd68579d1`|
|Lala-Strategy Dash PREVIEW|`62ae84cc-aaee-51eb-ae25-59824ccada19`|`893e021ece1a7a766c4e51a903b6b138302b180e69346ef47137744eb271d5c4`|`2214c83b3724413a875ca45a012af94c1dbaa64f79bdfe273c77ad0c7774e8b9`|

- **DEV.** Saving replaced the offline dashboard ID `c322d0d4-c982-47b6-a798-d31eeee1b79e` and omitted empty child arrays and zero corner radii. All 20 screen IDs, bindings and actions survived. The sidecar adds null Category and SettingsBuilder.Prefix fields. Native export SHA-256 `74ce76e994e3a10d3cd1aee76df963bf19aed1a4646af7bf8509884356c00c6d` is retained privately. All 61 members matched the closed installation. The review archive retains 28 byte-identical files including 17 fresh thumbnails and excludes 33 additional host fonts. Verified Roboto Regular and Bold 2.137 (2017), Google 2011, Apache 2.0 and the licence and notice.
- **PREVIEW.** The review archive is the native export. All nine members match the closed installation and the offline candidate. The archive hash changed with native packaging. No plugin dependency or operational actions.
- **Host.** LaunchPlugin.dll 1.1.0.0 SHA-256 `3c8f809fb5e8b79c15c1bcd7dec1503be222c5972f3f178d0a1ae24e7a406216` matches the [003G audit](https://github.com/Lalabot77/LalaRaceAssist/blob/9e146a314220bbd2e31d9b161409b8d6690f64d4/Docs/Reviews/2026-12-24_Race_Engineer_003G/Audit.md). SimHub logged initialization and clean shutdown. The idle calculator logged an informational rejection of empty session inputs. No warning or error level entries in the session log. No claim of active fuel validation.
- **Recovery.** Before installation all 72 previous candidate files matched the retained 002C baseline and were backed up. The two DEV backups rotated intact on save. Preserved 73 final development files including all three backups. Kept private copies of both installations, extracted review sources, full exports and recovery evidence in the isolated worktree under `bin/private/d/native`. The previous pair is the rollback reference. Compare owner changes and obtain allocation before any further host work.
- **Release.** Both editors, renderers and SimHub closed. Restored 22 changed settings, cache and backup files with hash checks. All 3,303 protected entries outside the pair matched baseline, including 76 Engineer files, production, profiles and DLL. The separate property snapshot matched too. Production Strategy package SHA-256 `d257ca3f138e676a98d1ad7c1352d53f6fed84d35d0b1709abed07e9db5cc673` remained unchanged.

Physical devices, independent clients, scaling, font portability, restart persistence, automatic phase changes, role recovery, live timing, class identity and order, fuel validity, pit lifecycle, overlay priority and service effects stay open. No shared detail construction or production acceptance. RETAIN draft #1018, isolated worktree, existing conversation and evidence for owner disposition.

RETURN TO: Lala Dev Control Centre
