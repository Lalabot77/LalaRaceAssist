# Fuel and Burn Analysis design contract

[Briefing](Fuel.pdf) · [Phase matrix and approvals](README.md) · [Production objects](Bindings.md) · [Service calculations](Service.md)

This is a proposal for review, with no executable dashboard content. The accepted [v0.2.2](../2026-12-24_Strategy_Dash_002D/README.md) main screens stay intact. Names in tables omit the `LalaLaunch.` prefix unless identified as host data. [Registration](../../../LalaLaunch.cs#L8603-L8650) and the [inventory](../../Internal/SimHubParameterInventory.md) govern spelling.

## Shared content and local navigation

* Use the two existing DEV Fuel destinations as thin route holders. Basic fuel `388c32bc-2c50-5d96-b708-2d5e1f833bfa` returns to Basic `0777e00d-0362-5f1f-b6de-86c2bda20b77`. Advanced fuel `e9fbb71d-b8da-5330-b434-8e94908ebc0c` returns to Advanced `127680d9-7e7c-50fa-9ad5-bb05c81c88cd`. Share one design and content definition. Keep explicit native GoTo regions in the parent for each origin. No global mode writes, history guesses, cross-widget parent jumps or new plugin state.
* ANALYSIS opens a dedicated local page with the same origin. Use paired parent routes with common content for Analysis too. RETURN FUEL targets the matching Fuel ID, followed by RETURN to the matching main. SETTINGS on either page opens the corresponding mode menu. Provide a detail-local settings return path to the caller using an origin-specific shell if the existing menu cannot return there. Preserve existing menus, configuration and mode actions. This reuse and return path need native verification.
* The DEV package does not include the production fuel widgets. Future reuse means bringing the original tank definition across intact and referencing it with unique instance IDs. Do not import the legacy popup or its transparent touch surface. Do not embed a fuel command in a navigation object, even as an inactive default.
* The 1060 × 540 surface keeps y 0–43 free of controls. Within x 0–935 place navigation at y 46–99, three 300-wide cards at 110–218, context at 226–266, PBAs at 274–387, truth and mode at 397–460, adjustments at 469–531. The gauge occupies the full right rail. No traffic. Time survives on qualifying and meaningful service cues. Burn Analysis uses full width, five separate reset targets at the bottom and its own RETURN at the upper right.
* Use Roboto, dark surfaces, blue headers and cyan labels from the accepted main. Actual values white, unavailable grey with a dash, calculated targets violet and labelled, manual selections cyan with SEL and an outline. Positive margin green, negative red, protected zero neutral. Further fuel due on a multi-stop plan is amber with text. No flashing routine fuel changes. Distinguish confirmed cautions from performance colour. Allow full-width messages to pre-empt the context band with no invisible hit regions. Test command feedback, debrief, limiter and dark mode together.

## Native tank contract

[Production gauge ledger](Bindings.md#tank) · definition `pit fuel.djson` · SHA-256 `e424302064ad6864f906d741a665a3460703e10536d79f63dfc777e14001d1d5`. Use the existing single 151 × 692 screen at (941,0), AutoSizeScale 0.782, effective 118.082 × 541.144. Verify the existing 1.144 px lower overhang and border at device scale. Keep rotation 270°, native drawing order, separators, ¼, ½, ¾, maximum and contingency legend. The briefing projects the definition's geometry with illustrative values. It is not a substitute widget.

|Item|Exact source and interpretation|
|---|---|
|Maximum|Host `DataCorePlugin.GameData.MaxFuel` times `GameRawData.SessionData.DriverInfo.DriverCarMaxFuelPct`, default multiplier 1 if null. Same scale on all bars and whole-litre maximum. Compare with Fuel.MaxTank and Fuel.Pit.TankSpaceAvailable during future checks. The plugin can resolve a different live capacity fallback.|
|Blue tank|`Fuel` if positive, otherwise `Fuel.Setup.FuelLevel` or zero. Native #00BFFF measured bar and top whole-litre value. Contingency is #0000FF at 40% from Fuel.Contingency.Litres.|
|Expected and needed|When dpFuelFill = 1 the expected stack is raw Fuel plus Fuel.Pit.WillAdd outside the box or Fuel.Pit.WillAddRemaining in Pit.Box.Active. Need uses Fuel.LiveLapsRemainingInRace_Stable_S times the source rate plus Fuel.Contingency.Litres. Source 0 uses Fuel.PushFuelPerLap, 2 uses Fuel.FuelSavePerLap, other values use Fuel.LiveFuelPerLap_Stable.|
|Colour layers|At or below need, red #FF0000 to need behind magenta #FF00FF to expected. Above need, green #00FF00 to expected behind magenta to need. Tank overlays both. Equal endpoints have no exposed shortfall. Disabled refuel removes both comparison groups. Retain these owner colours even where magenta has another general HMI meaning.|
|Request and service|Footer always formats Fuel.Pit.WillAdd to whole litres, even while the stack switches to remaining. Show raw host PitSvFuel with dpFuelFill in its own card. The raw request is never the gauge footer contract. Label expected add and countdown separately.|
|Limits|Zero request or zero space can mean a real zero addition. Check valid empty, 100%, over-cap request, measured above cap, unknown multiplier, null, non-finite, negative and no plugin. Native scale and comparison formulas do not establish independent validity or guarantee clipping. Do not alter them or assert the renderer clamps. Mask the entire instance on invalid context and show validated values separately, subject to approval.|

**Verified discrepancy.** With Fuel = 0, RE.Driving true and setup 25 L, the left production text can say 0 while the rail reads 25. Its comparison still uses raw zero. It also lacks the menu’s observer veto and setup validity check. This is a formula finding. Whether any such frame occurs in service remains unverified. The WILL ADD footer is a different quantity by construction, and any decision to change it belongs separately to the owner. Preserve its bindings. Do not replicate the gauge's local requirement formula on the cards.

## Proposed property map

|Field|Published value and gating|
|---|---|
|Context|Use SessionType numeric class, ActivityPhase, confirmed driving/garage, RejoinCurrentPitPhase, Pit.Box.Active, Race.EndPhase and RaceFinish.PlayerSnapshotActive. Keep unknown distinct from no stop. Fuel.ObserverUnavailable vetoes driver guidance. A missing plugin, stale session or unproven driver must fail closed. Never let a zero fallback imply validity.|
|Measurement|Host Fuel with driver evidence, Fuel.Setup.FuelLevel with Fuel.Setup.FuelLevelValid and Fuel.Setup.FuelLevelSource in preparation, Fuel.MaxTank and Fuel.Pit.TankSpaceAvailable. Distinguish MFD enabled from its stored PitSvFuel. Use Fuel.Pit.WillAdd for a feasible add.|
|Learning and qualifying|DataCorePlugin.Computed.Fuel_LitersPerLap with explicit source if shown, Fuel.LiveFuelPerLap_Stable, Fuel.LiveFuelPerLap_StableSource, Fuel.LiveFuelPerLap_StableConfidence, Fuel.FuelBurnPredictor and Fuel.FuelBurnPredictorSource. Range from Fuel.LapsRemainingInTank. Use the accepted limit flags and Telemetry.SessionTimeRemain or GameData.LapsRemaining. No new local duration model.|
|Preparation|PreRace.LiveFacingBasisText, PreRace.TotalFuelNeeded, StrategyDash.RequiredStopsPreGreen, StrategyDash.NextRefuelTargetLitres and StrategyDash.NextRefuelAdviceText. Show Fuel.Contingency.Laps or .Litres with explicit unit. Use the published advice for rounding.|
|Race|Fuel.LiveLapsRemainingInRace_Stable, Fuel.PitStopsRequiredByFuel under the valid SessionType, Fuel.Refuel.Valid with NextText or NextLitresCeil, SelectedBurnPerLap and Fuel.Confidence where appropriate. Fuel.Pit.NeedToAdd is a base need before reserve. Never equate that with a command.|
|Burn Target tap|Fuel.Burn.Target, TargetText and TargetValid together. Show STINT, SESSION or END from the export. Do not manufacture a target from a selected rate. Mask unreliable service intent. DATA choice is **Fuel.Refuel.DataMode** (LIVE / SAVED). ACT is **Pit.FuelControl.DataText** (LIVE / PEND / SAVED / SIMH / DFALT / FAIL), numeric Data 0–5. DataColor is the legacy palette. Use explicit labels in the new HMI.|
|Source strip|**Fuel.Refuel.BurnSource** and **Fuel.Refuel.LapSource** give the resolved burn and pace basis of the recommendation. Display the emitted tokens, including PROFILE, PLAN, SIM or DEFAULT. Fuel.Refuel.BurnMode and SelectedBurnPerLap describe that selection. They do not prove all three rates or the provenance of STINT and END targets. Allow a tick transition between choice and computation. Withdraw mismatched advice.|
|Service and exit|Pit.Box.DistanceM, Pit.Box.RemainingSec for total box work, Fuel.Pit.Box.WillAddLatched, AddedSoFar and WillAddRemaining for selected service. Use recognised Pit.Debrief.StateText with finite Pit.Debrief.Service.FuelAddedLitres for completed measurement. Use PitExit.DistanceM and PitExit.TimeToExitSec for valid exit cues. PitExit.Valid qualifies a separate opponents prediction, not the distance itself. Keep existing command and verbose debrief semantics.|
|Result|RaceFinish.PlayerFuelLeft after the player snapshot, plus separate accepted session statistics. No leader-only switch, estimated delivered amount or live-reserve subtraction.|

Examples for the same DATA tile are LIVE / ACT LIVE / BURN LIVE, LIVE / ACT PEND / BURN PROFILE, and SAVED / ACT SAVED / BURN PROFILE. Pace can be different. A default or failed resolution must remain visibly degraded. Read [resolver](../../../LalaLaunch.cs#L1641-L1715), [authority](../../../LalaLaunch.cs#L11722-L11780) and [selected outputs](../../../LalaLaunch.cs#L12029-L12052). Do not infer them from configuration or the selected button.

## Controls and command boundaries

|One deliberate press|Existing registered action|Interpretation|
|---|---|---|
|MFD REFUEL|`Pit.ToggleFuel`|Direct MFD toggle. Read dpFuelFill for actual ON/OFF. Separate from ModeCycle and simulator AutoFuel.|
|−1 L and +1 L|`Pit.FuelRemove1` and `Pit.FuelAdd1`|Adjust request by one litre. Do not edit displayed fuel or send a follow-up.|
|MAX / ZERO|`Pit.FuelSetMax`|Existing production gauge-sized tap alternates +150 L and the zero command. The toggle flips before full-tank rejection. Pit.Command.FuelSetMaxToggleState is local action state, not MFD confirmation. A button promising MAX every time would be incorrect.|
|ZERO|`Pit.FuelSetZero`|Dedicated existing near-zero command (0.01 L), distinct from disabling refuel. No implied toggle reset.|
|MODE|`Pit.FuelControl.ModeCycle`|Read Mode and ModeText. OFF 0 → MAN 1 explicitly enables. MAN → AUTO 2 sends active source or parks STBY. AUTO → OFF requests explicit disable. Failure does not prove a mode change.|
|SOURCE / CYCLE|`Pit.FuelControl.SourceCycle`|Preserve STBY → NORM → PUSH → SAVE → STBY. Parking in STBY sends nothing. Do not simulate a direct STBY action with multiple sends.|
|Burn Target / DATA|`Pit.FuelControl.CycleData`|Use one selector. SetDataLive and SetDataPlan are direct alternatives already registered. Internal Plan maps to SAVED. The action persists the DATA setting, parks STBY, disarms AUTO and sends no fuel. No legacy SetPlan or local mode latch.|
|PUSH, NORM, SAVE|`Pit.FuelControl.SetPush`, `Pit.FuelControl.SetNorm`, `Pit.FuelControl.SetSave`|Bind one hit area per whole tile. Mode > 0 and actual Source 0, 1, 2 respectively set SEL. Source 4 is STBY, no outline. Do not light NORM just because the advisory selected delta defaults to it.|

[Fuel control](../../../PitFuelControlEngine.cs) and [command transport](../../../PitCommandEngine.cs) remain authoritative. OFF blocks direct sources and cycle. MAN direct choices can send immediately. AUTO sends and arms on success, with updates subject to existing gates. Allow simulator AutoFuel cancellation, external MFD takeover, delayed owned echoes, full-tank blocking, rounding, override and transport failure. Do not use a margin to construct a request. Keep Pit.FuelControl.TargetText, OverrideActive and Fault (1 mode, 2 source, 3 both) available for command feedback with Pit.Command.Active, DisplayText and Severity. Target, accepted selection and delivered result are separate facts.

The production opacity on the gauge tap does not disable it. The proposal visibly separates MFD, mode and adjustment actions. Preserve plugin CanConfigure, manager/session suppression, driver command authority and generation checks. The transport generation requires fresh non-replay, non-playback and non-spectating evidence with a positive local driver matching the active one. No generic ban on an active Offline Testing session. No service hit regions for disconnected, observer or result contexts. Do not treat a successful post as simulator confirmation. Unconfirmed permissions or hidden states require an inert surface.

## Burn Analysis

Production `FuelBurnDisplay.djson` is 780 × 530. Last falls back to host consumption or zero, Avg3 greys below three, and the header uses session SampleCount. Stint, session, max and a differently cased `Lalalaunch.Fuel.Burn.Analysis.minobserved` are present. The five resets already exist. Avg5, Avg10 and endurance are absent. Use canonical names even if the renderer tolerates case. The analysis section of [Fuel Model](../../Subsystems/Strategy/Fuel_Model_Subsystem.md#fuel-burn-analysis-popup-state) and [registrations](../../../LalaLaunch.cs#L8789-L8807) include fields omitted in some older summaries.

All value names below extend `LalaLaunch.Fuel.Burn.Analysis.`. Actions extend `LalaLaunch.`. The accepted stream combines fresh wet and dry laps without profile seeds. Never derive rolling samples from telemetry.

|Value|Readiness and reset|
|---|---|
|LastLap|Fresh accepted positive value only. No manual reset.|
|Avg3, Avg5, Avg10|AvgSampleCount is shared, capped at ten. Show available mean with BUILDING and count below each threshold. At 3/5/10 that window is ready. Zero count gives dashes. BurnAnalysisResetAverages clears all three and this count only.|
|CurrentStint|StintSampleCount > 0. BurnAnalysisResetCurrentStint or confirmed pit exit resets the pair.|
|SessionAvg|SessionSampleCount > 0. SampleCount is its alias only. BurnAnalysisResetSessionAverage clears this scope.|
|MaxObserved and RemainingLapsMin|Positive max, current usable fuel and valid published bound. Conservative. BurnAnalysisResetMaxObserved clears the high observation and hence its bound.|
|MinObserved and RemainingLapsMax|Positive min and corresponding valid fuel and bound. Optimistic. BurnAnalysisResetMinObserved acts independently.|

No fabricated counts for extrema or last lap. Invalid endurance also returns zero, so do not infer measured fuel from a bound. A temporary gap may retain accepted history. Label it as history and withhold live estimates. Explicit resets affect plugin statistics for all consumers. Only navigation is client-local. Never dispatch reset on opening, returning or touching a data card.

**Exit finding.** Both opening expressions specify `'LalaLaunch.BurnDisplayToggle'` and visibility follows `Fuel.Burn.DisplayAnalysis`, a plugin-wide flag. The child Exit at (5,85), 770 × 290, stores `LalaLaunch.Pit.FuelRemove1` with a Mode 2 TriggerAction expression `'LalaLaunch.BurnDisplayToggle'` matching the registered toggle. The override suggests intended dismissal. Static data cannot prove resolution, dispatch or fallback. Treat as a potential operational hazard. Use fresh navigation-only GoTo objects, no stored action, formula, inherited behaviour or underlying command tap. Check both serialized fields and hit testing, with another client’s popup already open and already closed. Do not toggle, reset or write global visibility. No change to existing clients.
