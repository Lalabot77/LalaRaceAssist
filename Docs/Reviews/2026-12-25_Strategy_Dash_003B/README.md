# DASH 003B — Fuel Detail Implementation and Gauge Redesign

**OWNER REVIEW · offline v0.3.0. Native work awaits [exclusive UKSIM allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8062498657).** Existing DASH 003, [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904), [draft #1018](https://github.com/Lalabot77/LalaRaceAssist/pull/1018), `codex/904-dash-002b-native`. Reviewed `1528f17f5bf440bfdcc16a1638cfd424e12df34b`. The owner accepted [003A](../2026-12-25_Strategy_Dash_003A/README.md) with a revised tank brief.

[Illustrated review · 27 pages](Owner-review.pdf) · [Gauge audit and design decision](Gauge.md) · [Editable DEV package](Lala-Strategy%20Dash%20DEV.simhubdash) · [Action-free PREVIEW](Lala-Strategy%20Dash%20PREVIEW.simhubdash) · [Verification](#verification)

**Owner decision.** Review the implemented pages on pp. 1–13 and the tank concepts on pp. 14–26. Recommend **A**, one broad measured level with a striped achievable addition. B compares two totals. Confirm the passive rail, setup outline, reserve bracket, requirement and overflow markings, and ADD versus LEFT behaviour before any widget construction. Both candidates reserve the space. There is no operational hit area on it.

![One stop with NORM selected and zero margin](images/Request.png)

## What changed

* One shared Fuel background and one shared Burn Analysis background at 1060 × 540. Basic and Advanced retain their existing Fuel destinations and own their buttons. ANALYSIS opens the matching analysis parent. RETURN FUEL → that Fuel parent. RETURN → the originating main. SETTINGS → a local route using the existing configuration background → the calling page. The configuration now reports Fuel available from main. The two accepted main definitions, including their v0.2.2 labels, and automatic layers are unchanged. Traffic remains on the mains only.
* DEV can issue real commands. The legacy Exit stored a removal action behind a formula. These navigation buttons store only local GoTo behaviours. No action expression, key, popup toggle, global mode write or dependency on another client. Legacy packages are untouched. Reset effects still belong to the shared plugin.
* PREVIEW has 54 previous examples plus 20 paired Fuel and Analysis examples. From standby use the previous region in the heading, or advance past Unavailable. Tap Fuel cards to advance and the title to go back. ANALYSIS and RETURN FUEL link matching examples. Fuel RETURN goes to a representative main example. SETTINGS uses the existing fixed review menu. The painted service and reset labels never operate the plugin.
* The images are offline drawings from the fixed package examples, using synthetic data evaluated against DEV. Pages 2–4 pair these with approved 003A illustrations. The production reference is reconstructed. The gauge pictures are concepts. None is a new SimHub capture. Typography, clipping, refresh and touch behaviour need a native pass.

## Phase and binding map

Names omit `LalaLaunch.` except for host fields. [Original matrix](../2026-12-25_Strategy_Dash_003A/README.md) and [calculation trace](../2026-12-25_Strategy_Dash_003A/Service.md) describe the starting behaviour. [Fixtures](examples.json) list exact paths. A dash indicates unavailable data. PENDING means a comparison cannot be justified yet.

|State and example|Displayed authority and reason|
|---|---|
|[Offline](images/Offline.png), [observer](images/Observer.png), unknown|GameRunning, SessionType, ActivityPhase, Fuel.ObserverUnavailable and RE.Valid qualify the view. Driving pages require RE.Driving. Missing, conflicting or unsupported context suppresses service interaction. No setup substitution for a live tank.|
|[Garage](images/Garage.png), [practice](images/Practice.png)|Fuel.Setup.FuelLevel with FuelLevelValid and FuelLevelSource, Fuel.FuelBurnPredictor with its source. Practice shows accepted history, SimHub Fuel_LitersPerLap, stable confidence, stint and Fuel.LapsRemainingInTank. Resets moved to Analysis.|
|[Qualifying garage](images/QualGarage.png), [running](images/Qualifying.png)|CurrentSessionInfo.IsLimitedTime and IsLimitedSessionLaps select Telemetry.SessionTimeRemain and GameData.LapsRemaining. Compare measured range and DataCorePlugin.Computed.Fuel_RemainingTime with session limits. Recognise TotalSeconds or a time string. No valid setup-duration export in garage. Show the predictor, setup and limit with duration unavailable.|
|[Pre-race, gridding and formation](images/Formation.png)|Race garage and activities 100, 110, 120 and 200 retain PreRace.TotalFuelNeeded and LiveFacingBasisText, StrategyDash.RequiredStopsPreGreen, NextRefuelTargetLitres and NextRefuelAdviceText. Distinguish setup or measured fuel, selected refuel burn, MFD and contingency.|
|[No stop](images/NoStop.png), [one stop](images/Request.png), [multi-stop](images/Multi.png)|SessionType 410, 420, 430. Measured litres or Fuel.Refuel.NextLitresCeil with Valid, Fuel.Confidence, raw enabled request and Fuel.Pit.WillAdd. Amber further stops identify projected future fuel. [400 unclassified](images/Invalid.png) withholds the recommendation and margins.|
|[Approach](images/Approach.png), [service](images/Service.png), [cancel](images/Cancel.png)|ActivityPhase, RejoinCurrentPitPhase, OnPitRoad, PlayerCarInPitStall and Pit.Box.Active take precedence over running. Show Pit.Box.DistanceM then measured fuel, selected latch, added, remaining, raw MFD and Pit.Box.RemainingSec for total work. No fabricated exit margin.|
|[Departure, exit](images/Exit.png), outlap|725/730 or pit phases 4/5 move to PitExit.DistanceM and TimeToExitSec after clearing box indicators. Pit.Debrief.Service.FuelAddedLitres requires recognised debrief context. Resume on-board comparison. Outlap uses measured fuel.|
|[Final laps](images/Final.png), [finish](images/Result.png)|Race.LastLapLikely, Race.EndPhase or 850 use on-board guidance. Leader finish alone does not finish the player. Race 800/900 or RaceFinish.PlayerSnapshotActive outranks pit layers. PlayerFuelLeft requires that snapshot. Session end shows accepted history, no service commands.|
|[Analysis](images/Analysis.png), [building](images/Building.png)|Fuel.Burn.Analysis.LastLap, Avg3/5/10 with AvgSampleCount, CurrentStint with StintSampleCount, SessionAvg with SessionSampleCount, MaxObserved and MinObserved. RemainingLapsMin pairs with maximum, RemainingLapsMax with minimum. Missing rate or empty scope withdraws the corresponding figure. Partial windows show BUILDING until full.|

### Commands and feedback

All action names below have the `LalaLaunch.` prefix. [Registration](../../../LalaLaunch.cs), [control engine](../../../PitFuelControlEngine.cs) and [transport](../../../PitCommandEngine.cs) remain authoritative.

|Touch region|Direct action and displayed state|
|---|---|
|Burn Target|`Pit.FuelControl.CycleData`. Fuel.Burn.Target, TargetText and TargetValid supply STINT, SESSION and END. DATA is Fuel.Refuel.DataMode. ACT is Pit.FuelControl.DataText. The recommendation strip reports Fuel.Refuel.BurnSource and LapSource. Examples include [LIVE with PEND](images/Practice.png) and [SAVED with PROFILE](images/Saved.png). The sources describe the recommendation, not every target calculation.|
|PUSH, NORM, SAVE|`Pit.FuelControl.SetPush`, `SetNorm`, `SetSave` under the same prefix. Pit.FuelControl.Source 0/1/2 drives cyan SEL when enabled. STBY 4 selects none. Direct source actions only on the race margin row.|
|Mode and source|`Pit.FuelControl.ModeCycle` and `Pit.FuelControl.SourceCycle`. Mode 0 OFF blocks direct and cyclic source selection. 1 MAN and 2 AUTO retain the existing send and arming behaviour. Show ModeText, SourceText, active override or applicable AUTO TargetText. No local click prediction.|
|MFD and adjustments|`Pit.ToggleFuel`, `Pit.FuelRemove1`, `Pit.FuelAdd1`, `Pit.FuelSetMax` and `Pit.FuelSetZero`. The fourth is explicitly **MAX / ZERO TOGGLE**. ZERO is independent. No one-way MAX emulation.|
|Analysis only|`BurnAnalysisResetCurrentStint`, `BurnAnalysisResetSessionAverage`, `BurnAnalysisResetAverages`, `BurnAnalysisResetMaxObserved` and `BurnAnalysisResetMinObserved`. The rolling reset covers all three windows.|

The command areas start hidden and disabled. Matching visibility and enabled bindings require a known driver context, active session, explicit non-replay host mode and no replay-playing indication. Result, inactive, observer, garage and unconfirmed states have no active service regions. The plugin decides command authority and suppression. The top 40 pixels prioritise Pit.Command.Active, DisplayText and Severity, then control fault and applicable practice or verbose pit debrief. The inherited overlay remains present. Confirmation from transport or simulator cannot be inferred from a button state.

### Litre margins and outstanding Strategy work

* Telemetry.FuelLevel must be finite, nonnegative, driver-qualified and within a positive Fuel.MaxTank. Preserve a genuine zero. Show Fuel.Pit.TankSpaceAvailable separately. Telemetry.dpFuelFill and PitSvFuel supply intent. A disabled request is OFF. Space-limited WillAdd is distinct.
* **ON BOARD** uses Fuel.Delta.LitresCurrentPush, LitresCurrent, LitresCurrentSave against Fuel.PushFuelPerLap, LiveFuelPerLap_Stable and FuelSavePerLap. Use during no-stop, final, exit and outlap contexts. This is the runtime basis even if the selector says SAVED. A valid zero remains neutral.
* **AFTER REQUEST** uses Fuel.Delta.LitresPlanPush, LitresPlan, LitresPlanSave with the same rates only for matching LIVE evidence. Require aligned selection and BurnMode, LIVE authority, burn, lap and stable source, and known intent. Guard both families with measured context, stable distance, normal burn, contingency, Refuel.Valid, classified race, per-rate and finite delta checks and explicit clearance from stall and box. No lap-valued DeltaAfterStop field carries a litre suffix. An above-space request can overstate the achievable result. It is labelled as intent.
* **IN BOX** suppresses margins, including entry before the latch. At 12 L entry, 20 L requested and 8 L delivered, the tank reads 20 L. The positive selected latch is 20 L and remaining delivery reads 12 L. A new 20 L request would imply 40 L. The intended endpoint is 32 L only if delivery completes. On cancellation withdraw cleared progress. Changed requests may diverge from the latch. The dashboard never adds delivered fuel, freezes a number, smooths it or infers service completion.
* **Fuel Model dependencies.** Publish validity and a common update identity for each of the three litre margins and exact rates, selected burn and pace provenance including SAVED/fallback, active reserve per rate, permitted capacity and measured validity, protected need, feasible and service exit litres and matching margins. Include service lifecycle, revised intent, latch validity, partial/cancelled uplift and reliable remaining versus delivered quantities. Current checks cannot disambiguate every upstream zero sentinel or mixed-tick update. A validated garage qualifying endurance pair and a full multi-stop feasibility result are also missing. Do not infer either. [Tank contract](Gauge.md) separates supported fields from proposals.
* **Pit Fuel Control dependency.** Wait for a registered one-way MAX with owner-confirmed semantics. Keep the toggle label until then. Strategy Dev owns the referrals. No shared code, commands, snapshots, learning, Fuel Calculator or production changes.

## Verification

|Level|Result|
|---|---|
|Compilation|Skipped. No C# or project changes. No DLL produced or installed.|
|Automated logic|[Python checks](verify.py) and [JS harness](verify.cjs) passed. 768 baseline phase cases, 799 home expressions with three input sets, 103 field cases, 726 detail combinations, 118 distinct detail expressions and 40 paired fixed views. Synthetic evaluation only. No plugin logic suite or action dispatch.|
|Static integration|ZIP CRC, metadata and roles, resources, accepted DEV screen equality, registered 93 detail properties and 16 actions, reset scopes, local return links and overlay objects checked. Detail hit regions in bounds, at least 100 × 50, clear of y 0–43 and pairwise disjoint. PREVIEW has 94 reachable screens, 374 navigation buttons and zero formulas or operational triggers. Contract audit found six errors, 23 warnings and 16 informational groups in existing packages, none against either candidate. The repository-wide audit is not green.|
|Manual SimHub|**Blocked pending exclusive allocation.** No native construction, save, reload, installation, export, live data, replay, physical touch or operational verification in 003B. No allocation acquired or released.|

Run from a trusted checkout with Python 3 and Node on PATH.

```powershell
python Docs/Reviews/2026-12-25_Strategy_Dash_003B/verify.py
$review = "Docs/Reviews/2026-12-25_Strategy_Dash_003B"
python Tools/Audit-Dashboard.py --contracts "$review/Lala-Strategy Dash DEV.simhubdash" "$review/Lala-Strategy Dash PREVIEW.simhubdash"
```

## Candidate retention and acceptance

The packages contain the editable root `.djson` and matching metadata. One-time offline edits use the [002D saved sources](../2026-12-24_Strategy_Dash_002D/README.md). Native edits remain authoritative. No ongoing generator. Stale native thumbnails excluded. DEV targets the plugin contracts at the reviewed commit. PREVIEW has no plugin dependency. The last recorded host was SimHub 9.13.11 with LaunchPlugin.dll 1.1.0.0 under 002D. Current installed build and retained copies are unverified.

|v0.3.0 candidate|Dashboard ID|Root SHA-256|Package SHA-256|
|---|---|---|---|
|Lala-Strategy Dash DEV · 28 screens|`217e7680-75d2-4f5a-b2c7-1e12dab0cdfd`|`092c0d85bf15b32f00b4f2c23b4e5f31f5998b21464662317ad991ebddd80b63`|`4e9cd02f3e852f2b1027c2bdb8905f8125b2d245c46900044c4e6d27f70bcf90`|
|Lala-Strategy Dash PREVIEW · 94 screens|`62ae84cc-aaee-51eb-ae25-59824ccada19`|`ddba3a6194a4ea35df5e6d14d637e5495b2ef4a4400cde21a3f5ffc4a8579962`|`34cc1c29a9c40b7ae83429a0eade6b1b94ca556564c986666c53088f512bdbb9`|

On confirmed allocation compare both installations with 002D and preserve any owner edits before touching either. Save and reopen both in Dash Studio, compare IDs, resources, bindings, roles, hit testing and action isolation again, then retain both named development folders with matching editable sources and native exports. Compare closed files and restore unrelated host state before releasing the allocation.

Retain all 002D gates including device sizing and font portability, two independent clients, persistence and role recovery, automatic transitions, class order and timing, fuel freshness and validity, pit lifecycle, message and overlay priority, input latency and service effects. Confirm source changes, request edits, reset isolation and result transitions with separately authorised evidence. No production replacement, merge or operational acceptance. Retain draft, worktree and existing conversation pending owner decision and native work.

RETURN TO: Lala Dashboard Development
