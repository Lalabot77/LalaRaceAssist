# DASH 002D — Main Screen Design Refinement

**BLOCKED for native verification** · UKSIM desktop · Existing conversation · [#904 disposition](https://github.com/Lalabot77/LalaRaceAssist/issues/904#issuecomment-8041649442) · [Draft #1018](https://github.com/Lalabot77/LalaRaceAssist/pull/1018) · [Exclusive allocation requested](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8041936217)

[Compare all 54 views in 27 pages](Strategy_Dash_002D_Comparisons.pdf) · [PREVIEW with local navigation only](Lala-Strategy%20Dash%20PREVIEW.simhubdash) · [DEV with real actions](Lala-Strategy%20Dash%20DEV.simhubdash) · [002C WPF evidence and previous hashes](../2026-12-24_Strategy_Dash_002C/README.md)

**Offline v0.2.2 is ready for native verification.** Both columns in the PDF use fixed PREVIEW examples rendered from each native definition. The right column shows 002D. The left preserves the 002C examples, including the old inconsistent pit-entry distances. Type, borders and icons are approximations. The images demonstrate intended reading order. No 002D SimHub session, live samples, editor round trip, installation or retention verification took place.

Use PREVIEW for the walkthrough once allocated. A card or the pictured pushbutton row advances to the next view. Tap the left title to go back, the opposite mode to compare a pair, or the gear for Configuration. RETURN leads to Standby. The last view wraps. DEV has real controls. Do not operate service commands during visual verification.

## What changed

|PDF pages|Driver decision|Presentation and limits|
|---|---|---|
|1–3|Select the mode and confirm start readiness.|The upper 44 design pixels are clear of main-screen touch targets. The controls begin below the identity band. Gridding and formation share the limit indicator and keep conditions on the cards.|
|4–7|Check remaining session time, readiness and start guidance.|Practice retains timing and learning. Qualifying garage adds the class reference and personal comparison. No garage traffic. Start guidance remains with PreRace and StrategyDash.|
|8–9|Compare qualifying pace against class pole.|Read live class position, class session best, own best and the signed difference. Advanced adds the last-lap difference, pole car and class scope. Only open qualifying has physical gaps.|
|10–12|Prepare for the next lap.|Conditions, track usage and tank range lead. Open qualifying retains traffic. Solo and unknown qualifying types omit it. Race outlap keeps delivered fuel, stop loss, burn target and next fill. Practice uses profile references in the shared outlap.|
|13–17|Decide whether more fuel is required.|Unknown classification withholds stop advice. No-stop and final laps keep the finish margin. One-stop and multi-stop views label the margin after the driver's request. Further visits, reserve and projected distance remain visible for a multi-stop race.|
|18–20|Compare service advice and selections before stopping.|The recommended fill, MFD amount, measured fuel, tank space, selected tyres and fast repair take priority. Distance stays available. The two automatic overlays, triggers, widgets and actions are unchanged.|
|21–23|Track service, departure and rejoin.|The box countdown, fuel delivered, latched target and remaining litres are distinct. On release the measured uplift replaces in-box progress. Check predicted class exit, estimated traffic and the debrief state.|
|24–27|Review results or withhold invalid driver information.|Finish and session summary omit live countdowns and service controls. Observer and unavailable retain mode and settings access. Unknown context has a single explanation.|

The 1060 × 540 canvas, card style, four/nine information hierarchy, separate PBA controls, mode-specific homes and menu routes remain. The same ScreenIds support explicit navigation. No global mode setting, shared detail construction, command changes or new plugin logic. Within the 800 × 408 desktop example the 44-unit allowance is about 33 pixels. Window scaling, actual title-bar clearance and physical touch remain open.

## Source and validity review

- **Session limit.** CurrentSessionInfo.IsLimitedTime and IsLimitedSessionLaps independently select Telemetry.SessionTimeRemain and GameData.LapsRemaining. When both flags are true the lap count labels the clock. Lap-only sessions suppress the timer. Genuine zero remains visible. Missing, negative, non-finite, sentinel or unconfirmed inputs show dashes. The clock rounds up to the next second and can exceed 24 hours. Projected fuel laps are separately labelled. There is no simulator-time switch.
- **Qualifying.** Car.Valid, a present player index and positive Car.Player.PositionInClass supply LIVE CLASS. This is the existing effective/live class context with its native fallback, which can differ from qualifying order. Overall position is never substituted. LeagueClass.Enabled and LeagueClass.Player.Valid identify cohort scope. ClassBest.Valid, a resolved holder and positive ClassBest.BestLapTimeSec gate the current class pole reference. The comparison is the personal best or last lap minus that reference, rounded at displayed millisecond precision. Positive is slower. ClassBest.GapToPlayerSec is physical separation and is excluded. Open qualifying uses valid signed Car.Ahead01P and Car.Behind01P gaps only.
- **Conditions.** CurrentSessionInfo.SessionTrackRubberState supplies the current session's reported usage. It is a description and has no measured grip implication. Surface.TrackWetnessLabel and track and air temperatures are separate. Missing usage is withheld. The correct session and update behaviour still require runtime qualification.
- **Fuel.** SessionType 430 owns multi-stop classification. Fuel.PitStopsRequiredByFuel supplies the capacity estimate. Fuel.Pit.NeedToAdd is the live base requirement above current fuel, excluding contingency. Fuel.Refuel.Valid and NextText govern the next advised fill. PitSvFuel and dpFuelFill identify the MFD request. The selected Fuel.Delta.AfterStop.Selected margin follows DATA and SOURCE and includes reserve. It describes the requested amount before tank-space clamp. It cannot prove actual delivery or the final result after every future visit.
- **Read page 16.** With 28.4 L measured, the example needs a further 116.7 L before reserve. The estimate is two fuel stops. The advice is 62 L, the request is 60 L and the reserve is 2 L. The displayed −58.7 L is the remaining margin after that request. Amber signals further fuel is needed. A negative final or single-stop margin remains red. The original pit-window warning state stays red. A valid zero and missing advice have different displays. No stop, reserve or fuel projection is calculated by the dashboard.
- **Pits.** The four dp tyre change flags show selected wheels. The PBA retains tyre mode. dpFastRepair and FastRepairAvailable distinguish selection from available count. Pit.Box.RemainingSec remains repair-aware. Fuel.Pit.AddedSoFar, WillAddRemaining and Box.WillAddLatched are shown only with active boxed refuelling. Page 21 uses 12.5 L added and 19.5 L remaining against 32 L, with 40.9 L measured. Departure shows 60.4 L after a 32 L uplift from 28.4 L. Pit.Debrief.Service.FuelAddedLitres requires a recognised stop state and a finite measurement. Zero is meaningful. Pending stop loss is withheld until final validity. PitExit.Valid, a race session and positive rank gate estimated exit class. Gaps additionally require a named car number and a positive interval. The blended PitExit.TimeToExitSec supplies the estimate.
- **Dependencies.** DEV uses existing LalaLaunch exports and actions, SimHub DataCore and iRacing channels, DashRejoinWidget and VertTrafficDisplay. PREVIEW has fixed values and no plugin or telemetry binding. Both include Roboto Regular and Bold with licence and notice. The previous run loaded SimHub 9.13.11 and LaunchPlugin.dll 1.1.0.0. Binary provenance is unknown. Compatibility with the currently installed binary and current owner edits needs a new check.

See [Dash integration](../../Subsystems/Dashboard_Management/Dash_Integration.md), [Opponents](../../Subsystems/Race_Awareness/Opponents.md), [fuel accounting](../../Subsystems/Strategy/Fuel_Model_Subsystem.md#actual-fuel-added), [property inventory](../../Internal/SimHubParameterInventory.md) and [native construction and retention](../../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md#development-dashboard-retention).

## Potential plugin improvements for the subsystem owners

No shared change was made. These are follow-up proposals.

1. Opponents could expose a qualifying-specific class rank with cohort, timing-sheet validity and age. That would distinguish a computed League ranking from a native seed when live class order is incomplete.
2. Fuel Model could publish a valid, plan-wide residual after all remaining fills with basis, clamp and reserve context. Today a single requested-fill margin cannot determine whether the complete plan is feasible.
3. Dashboard state could supply a normalised session-limit display with explicit time, lap, combined, expired and unavailable states. Track Learning could expose current-session usage with provenance and freshness.

## Offline verification

|Level|Result|
|---|---|
|Compilation|Skipped. Native dashboards, test scripts and review documentation only. No solution or plugin change.|
|Automated logic|14 dashboard regressions, 768 phase cases, 799 JavaScript sites with null, undefined and zero, and 103 targeted field checks passed. Inputs are synthetic.|
|Static and integration|DEV has 4,969 items across three definitions, 106 action sites, 487 NCalc expressions and 799 JS expressions. All NCalc expressions occur in the prior verified package. No fresh SimHub parser run. Both packages passed structural and bounds checks. Compared phase predicates, mode targets, PBA actions, overlays and widget bytes with 002C. Version manifest passed. The repository contract audit has six existing errors, 23 warnings and 16 informational groups elsewhere. No finding names either candidate. Property Snapshot list reviewed: yes, no shared exports changed.|
|Manual SimHub|Pending renewed allocation. 002C evidence remains limited to that revision. No connected testing, replay, dispatch, production install or merge.|

PREVIEW has 5,057 items, 54 labelled views and exactly 214 GoToScreen buttons. The [verifier](verify.py) checks expected targets, script and binding absence, action strings, input mapping, simulated keys, widget and file exclusions, the empty resource archive and SVG contents. The [field checks](verify.cjs) execute the actual packaged JS formulas with mock property readers.

```powershell
$review = 'Docs/Reviews/2026-12-24_Strategy_Dash_002D'
python "$review/verify.py"
python Tools/test_dashboard_contracts.py
python Docs/Internal/VersionManifestAudit.py
python Tools/Audit-Dashboard.py "$review/Lala-Strategy Dash DEV.simhubdash" "$review/Lala-Strategy Dash PREVIEW.simhubdash"
python Tools/Audit-Dashboard.py --contracts "$review/Lala-Strategy Dash DEV.simhubdash" "$review/Lala-Strategy Dash PREVIEW.simhubdash"
```

## Candidate identities and handoff

Reviewed parent `025b919b0b3edc1dfd810650dc144760f29c693d`. Current production baseline `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. The existing draft incorporates the accepted #1019 documentation. No main update from DASH. Each package contains editable native source. Stale 002C thumbnails are omitted. The separate extracted copies match every archive member.

|Offline candidate|Existing dashboard ID|Root .djson SHA-256|Package SHA-256|
|---|---|---|---|
|Lala-Strategy Dash DEV v0.2.2|`c322d0d4-c982-47b6-a798-d31eeee1b79e`|`dd953e5ea5e4cc6082892ddc36f4a6106a3228b630971a1bcd562a17d836bd89`|`4360832b473f1580e4740d65600da2d924ede5e8f587108fc5896350b9776348`|
|Lala-Strategy Dash PREVIEW v0.2.2|`62ae84cc-aaee-51eb-ae25-59824ccada19`|`893e021ece1a7a766c4e51a903b6b138302b180e69346ef47137744eb271d5c4`|`7e2fb2c1343377f31b7eb12a4c90ba91bbfc886f6b2bc5bd154c22915b34048b`|

**Installation outstanding.** The last verified installed pair was v0.2.1. The [ENGINEER release record](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8041711324) reports both unchanged. DASH 002D did not inspect the host. No exclusive slot held. Before applying the matching IDs, obtain renewed allocation, back up the closed host and compare every existing file with the previous retained identities. Preserve owner edits and superseded assets. Verify native editing, save, reopen, WPF, both modes and navigation. Recheck the actual exports, PREVIEW safety, fonts and installed hashes after exit. Preserve Engineer assets, production, profiles, settings and DLL. Restore protected data and release the slot before owner review.

Physical devices, font portability, restart persistence, automatic phase changes, role recovery, live timing and class identity, pit lifecycle, overlay priority and service effects stay open. No shared detail pages or production acceptance. RETAIN the draft, independent worktree, existing conversation and evidence.

RETURN TO: Lala Dev Control Centre
