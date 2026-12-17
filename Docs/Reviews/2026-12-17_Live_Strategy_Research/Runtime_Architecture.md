# Live chain at 82e5581 · phase 1

References without filename are LalaLaunch.cs. Cadences are code gates under DataUpdate, never a guaranteed telemetry rate. F means eligible frame, H the 500 ms group (12995–13000), Q the 250 ms group (12956), L a detected completed lap within H. Session/combo resets below mean ResetLiveFuelModelForNewSession, HandleSessionChangeForFuelModel and ResetConfidenceForNewCombo (around 3900–4076), including targeted carry across eligible transitions. Full recovery and finish resets have different scopes (10270–10383, 10995). A held source label does not prove a current sample.

```mermaid
flowchart TD
  IR[GameData and raw iRacing] --> A[Identity and DriverAuthority]
  IR --> T[Clock and finish evidence]
  IR --> O[Overall rank and progress]
  IR --> C[Opponents and class order]
  T --> S[RaceFinish and Summary]
  O --> P[Pace and Projection]
  IR --> P
  P --> F[Fuel Model]
  F -->|observations| B[FuelCalcs base plan]
  B -->|allowance and planned stops| F
  B --> G[Matched PreRace and StrategyDash]
  B --> S
  B --> W[Passive comparison only]
  F --> D[Driver and Strategy dashboards]
  F --> M[Monitor checks]
  F --> R[Pit fuel snapshot]
  A --> R
  R --> K[Pit command gates]
  C --> E[Engineer view and local trials]
  A --> E
  T --> D
```

The two arrows between model and planner are a feedback risk across refreshes. No proof of recursive invocation. Keep the proposed live forecast independent of changing plan results, monitor messages and issued commands.

|Owner and source anchors|Input → calculation and consumers|Cadence, missing data and lifetime|
|---|---|---|
|DataUpdate 11904–12165, UpdateLiveFuelCalcs 4354–4543|Telemetry.SessionTime, SessionTimeRemain, SessionState, CurrentSessionInfo.IsRace, IsLimitedSessionLaps/Time, _SessionLaps/_SessionTime → finish, planner detection, projection|F clock (0 and NaN defaults), H independent reread. Detection can use alternate fields and Sessions list, laps take precedence. States 1–3 can substitute duration minus elapsed. State 4 uses raw. Re-evaluate definition each H, invalidate LIVE selection on transition, preserve MANUAL.|
|Lap detector 4077–4255, 4769ff|GameData.CompletedLaps and LapDistPct wrap, running state and duplicate guards → lap learning and trace. Finish reads completed count directly|L with wrap and count alternatives. Zero default is ambiguous at join. Reset on session/combo. Raw post-finish counts can advance.|
|Overall identification 22975, 25636, 25922–26256|CarIdxPosition, ClassPosition, TrackSurface, Lap, OnPitRoad, LastLapTime, BestLapTime → overall P1 pace, leader delta and planner. Separate class/H2H 22200–22739|F finish identity, L sample (4618). Prefer overall and class P1 then overall P1 with native class ID (22218). IsCarInWorld at 22943 accepts a missing or short surface array, so require stronger presence proof for refinement. Reject pit or missing lap, require 20 < seconds < 900, dedupe, pool last three across identities. Bounded same player lap hold then withdraw, empty-window best seed only. Reset with pace. No live incorporation of indexed phase into fuel distance.|
|Pace 4790–5210, 25057–25149|Clean player laps → chronological stint then last five above confidence gate, else profile average, FuelCalculator.EstimatedLapTime, telemetry last → projection, pit, PreRace, dashes|L observations, H selection plus other readers. Round candidate to tenths, deadband, retain previous on loss. Reject warm-up, pit/exit and compromised laps. Condition-specific #885 windows serve learning separately. Session/combo reset.|
|Strategy FuelCalcs.cs 5650–6050, PreRace 2241–2473|LIVE or MANUAL race, burn, leader delta, tank, formation, service and reserve → independent P1 and player, nominal crossing, funded coverage, planner stops, driving allowance, snapshot. Matched pre-grid replaces formation with remainder|Input changes and LIVE refresh. Invalid edits withdraw plan. Planner session match for PreRace, fallback runtime burn/length. Planner estimates persist by mode. #884 has independent trials.|
|Projection 5449–5516, 25150–25184, FuelProjectionMath.cs|positive remaining seconds + after-zero seconds divided by stable pace → LiveLapsRemainingInRace and identical Stable, for fuel, monitors, pit|H when burn usable, otherwise clear. Before observed expiry planner seconds. Afterwards positive estimate labelled live yet constant planner seconds or one pace lap. No subtraction of elapsed after expiry. Fallback GameData.LapsRemaining then last sim then last projection. These can recirculate until reset.|
|Fuel learning 4515, 4900–5336, 24720–24816|NewData.Fuel and clean lap deltas, wet/dry samples → LiveFuelPerLap_Stable → all tactics|L acceptance, H selection. Confidence-qualified Live then matching Profile (confidence floor), Computed.Fuel_LitersPerLap fallback. Deadband or held triple. Session/combo resets and carry can outlive fresh samples. A zero default on missing quantity is unsafe as evidence.|
|Fuel 5518–5613, 5645–5740|distance × burn = base need. Pit_NeedToAdd clips shortfall. DeltaLaps uses aboard/burn minus distance. Current, Plan and WillAdd litre deltas subtract burn plus contingency from aboard, requested exit and space-limited exit respectively|H. ResolveActiveContingency 2764 uses planner, track then default 1.5 laps, converting laps per burn for deltas. Invalid burn clears outputs. Capacity validated separately.|
|Stop estimates 5575–5613, 11271|ceil(base shortfall / effective tank) and exact ratio → dashboard classification with finite-positive validity and nonnegative fuel. RequiredPitStops from planner → ByPlan and Pit.StopsRequiredToEnd → pit control|H. Planner defaults zero, copied total has no decrement for completed visits here. Fuel count excludes reserve and mandatory visits. Neither proves a feasible schedule.|
|Target selector 2893ff, 5529–5572, 5685–5715|RequiredBurnToEnd uses (aboard − contingency)/distance clamped to save/push after state assessment. TargetFuelPerLap limited by 90% normal. StintFuelMath uses margin, track and pit phase. SESSION uses MFD, END guard includes reserve|H. Invalid basis withdraws. Extrema and percentage fallbacks detailed in saving review. Recompute after stops. Distinct stint, race and driver request semantics.|
|Refuel 11248–11755|Selected LIVE or PLAN basis plus Push/Norm/Save → projected laps, contingency, next litres and ceiling, fractional remaining stints. EvaluateRuntimeRefuelNeed compares final shortfall to decision capacity, otherwise display cap|H advice and gated control tick, actions can read snapshot. LIVE lap token can reuse stable distance, other tokens reproject with selected pace and same seconds. Bad context resets validity. Plan/profile burns and command paths can differ. Runtime cap update Q/H (25282ff), with retained fallback distinct from planner.|
|Pit window 5846–6039|Running Race, base count or reserve shortfall, confidence, refuel selection/request and tank → N/A, waiting, set fuel, tank error or push/normal/eco feasibility. Compare required add with space. Open now or ceil excess/burn later, close current lap + floor(aboard/burn). Selected markers use completed + fractional offsets|H, invalid/reset clears markers. Selected depends on selected refuel basis. No strategic schedule solver.|
|Finish, Monitor, Engineer and Summary|See [finish](Finish_Detection_Review.md) and [integration](Race_Engineer_Integration.md) for event ordering, reset and consumers|F flags before H fuel, Q messaging, event-driven snapshots and CSV. Do not assume same-frame synchrony.|

## Evidence and risks

* Confirmed source discrepancy. FuelProjectionMath.EstimateDriveTimeAfterZero ignores both clocks and timerZeroSeen. Its DEBUG self-test expecting zero for zero planner and 100 s pace contradicts its return of 100. A constant allowance can leave predicted distance flat after zero. Confirmed in the isolated C# probe, no host trace.
* Confirmed difference from Fuel_Model_Subsystem.md §7. Lines 5922–24 assign the same Contingency_Litres to all modes despite per-burn conversions at 5655 and the documented per-mode window. With one reserve lap, 10 to go, ECO 2.7 and normal 3, ECO needs 29.7 L per documentation versus 30 L by code. A 29.8 L tank changes the answer. Isolate contract reconciliation from release.
* Risks requiring replay. H selection uses time availability rather than positive format proof, held values may survive lost signals, planner seconds can reflect a different MANUAL race, PLAN reprojection may undo a LIVE fix. Never silently switch PLAN commands to runtime assumptions. Validate freshness, provenance, mode and session before sharing advice. Test the H tick that precedes session-type handling at 13142 and monitor consumption of the previous H sample.
