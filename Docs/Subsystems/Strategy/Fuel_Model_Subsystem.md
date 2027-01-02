# Fuel Model

[CORE 030C](../../Internal/Racing_DEV_030C.md#functional-parity) separates sample admission from durable profile updates. The same qualified driver interval in Live, Record or SimHub Replay feeds burn, pace, projections and PER LAP. During simulator playback, an observer interval or a disputed handover, withhold driver samples. A zero-ID restart resets the existing lifecycle even when the raw token repeats. A host playback switch clears the previous model. Continuous Live → Record preserves it.

[Racing DEV](../../Internal/Racing_DEV_030A.md#observation-and-commands) accepts verified Live and Record observations with an absent legacy replay flag. Retain driver, freshness, condition, service, sample-quality, lock and persistence gates. An accepted crossing can request PER LAP capture before a clean sample qualifies. Profile burn remains distinct from a fresh measurement.

## Capacity and measurement

CORE 024B combines [STRATEGY 020A](../../../Tools/Fuel020A/README.md) and [one-way MAX](../Pit_System/Pit_Commands_And_Fuel_Control.md#one-way-man-max). Fuel Model owns the calculation in `ComputeLiveMaxFuelFromSimhub`. All consumers use finite positive base litres. Prefer DriverInfo with an explicit restriction, then GameData MaxFuel, then CarSettings_MaxFUEL. Values in (0, 1] are fractions and values in (1, 100] are percentages. Apply the factor once at full precision. A restriction below the source encoding of 1% keeps its exact value for guidance and cannot authorise MAX.

[CORE 024D](../../../Tools/PitMax024/Integration.md#precision-boundaries) compares the minimum against `0.01f` only for a boxed Single. All other numeric inputs use the Double limit. A Double equal to the widened Single boundary is below the Double limit. No inference from displayed digits and no upward clamp.

Without a usable factor, only a supported GameData base can supply a fresh unrestricted estimate. The existing LIVE token identifies the current feed. Its internal assumption flag degrades capacity-dependent WillAdd margins. The 30 s hold includes the boundary. Once it expires runtime guidance can use a finite positive configured override. Neither path grants a press permission. The display jitter filter and rounded Fuel.MaxTank never determine MAX headroom.

A poll requires finite nonnegative NewData.Fuel and GameData.Fuel, agreement on empty versus nonempty and agreement within the existing 0.02 L fuel noise tolerance. MAX independently reads raw FuelLevel and checks GameData.Fuel when present. Missing and contradictory measurements cannot become an empty tank. Preserve a measured over-capacity value for Current and intent, but invalidate space and achievable margins. A genuine zero remains valid even with setup fuel available.

For agreement only, allow the sum of half a representable step per reading at its source precision. Include subtraction uncertainty near empty. Never widen by as much as the threshold itself. Compare zero separately first. This leaves measured quantities, accounting and all other fuel noise checks unchanged.

The poll invalidates the old revision before recalculation and commits the new immutable guidance before the fuel controller processes the crossing. Expired identity withdraws the old revision before a matching refresh. DATA changing during calculation also cancels publication. [Combined checks](../../../Tools/PitMax024/Integration.md).

## Pit service guidance

[020E display contract](Service_Display.md) adds a pre-service capacity comparison, evidence states and a selected runtime delta. A sealed stop waits for a newer fuel poll. The departure deadline is compared directly with session time.

[STRATEGY 020C service contract](Fuel_Service_Guidance.md) adds per-frame Fuel.Service outputs for DASH 008A. PitFuelMeasurement owns visit identity edges and actual uplift. Strategy subtracts delivered litres from a supported pre-flow request, limits the balance to current space and adds only that balance to the measured tank. Runtime row totals include reserve once. Withdraw estimates on ambiguous intent, inactive delivery or departure. Keep the measured result available through departure. The tactical and gauge contracts below remain unchanged.

## Tactical fuel guidance

[Property contract for DASH 003](DASH_003_Fuel_Contract.md) · [Regression evidence](../../../Tools/Fuel020A/README.md).

The fuel poll publishes a revision after calculating both bases. Current uses measured fuel. WillAdd applies the enabled amount clipped to current space. Plan adds the enabled request before clipping, even above capacity. These are not estimates of remaining service delivery. Retain the original lap units for Pit deltas, including PUSH at valid zero fuel. The existing EMA initializes from the corrected raw sample.

Runtime rates use matching condition windows and supported stable normal. SAVED guidance uses the corresponding profile mean and independent maximum and minimum. A nonfinite, nonpositive or wrong-side extremum cannot represent PUSH above or SAVE below normal. Derive just that side at 102% or 97% and identify the origin. Never rewrite the profile. The pre-green profile guard remains separate. The command engine retains its own pair and guard policy. Changes in common upstream operands can affect downstream numeric targets.

Use the existing driver, fuel-frame and observer gates. The measured zero survives preparation. Without evidence, only explicitly identified setup preview is eligible. Read capacity even before burn is available. Use the capacity policy above. Retain an over-cap measurement and withdraw feasibility. A complete calculation replaces the previous revision. Do not use previous simulator laps or a stale projection as new evidence.

## Actual fuel added

[PitFuelMeasurement](../../../PitFuelMeasurement.cs) owns a physical change in tank level for one continuous driver visit. PitObservation and PitEngine supply the lane, phase and stall evidence. CORE 021 checks continuity before PitEngine runs. A valid moving outside seed can arm the next moving entry, including the first seed of a new epoch. A seed never completes a service.

* Capture the last valid approach reading before InBox. Include any rise on the first boxed sample. Allow idle burn to lower the baseline until the first rise. Keep the highest level through pauses, cancellation, split delivery and the departure tick. The difference is observed net uplift in litres, with no rounding or pump correction.
* Require finite levels within live capacity. Withhold the quantity for a missing in-lane stall signal during measurement, a step over 2 L, a fall over 0.1 L per sample or a drop from positive to zero. The step limit protects against spikes. Sparse sampling can make even a real fill unavailable. A partial fill counts at its observed value.
* Publish once after InBox on LeavingBox with explicit stall clearance, or at continuous lane exit. Ignore repeated edges until a new approach. A drive-through or missed box alone yields no service. A complete, flat repair or cancelled stop yields zero. An interrupted observation withdraws evidence and cannot complete on reconnect.
* LalaLaunch passes the same nullable value to Pit Debrief and Session Summary before UpdateFinishTiming. Pending gauge values and legacy flow duration cannot complete a quantity. No request, rate, learning result, lock, cooldown or save outcome enters the measurement.

[CORE 030F](../../Internal/Racing_DEV_030F.md) uses the measured green level plus completed additions less the measured driver-finish level. Both levels use the existing host fuel check. A seated formation level, setup quantity, forecast or service request cannot replace either measurement. A genuine zero is valid. Missing evidence or negative consumption leaves the derived fuel fields blank. Independent valid-lap samples remain available.

[Regression and host evidence](../../../Tools/ActualFuel022/README.md) · [Summary v2](../Developer_Tools/Trace_Logging.md#session-summary-csv-v2-column-map)

## Fuel lifecycle

LalaLaunch observes the current token, normalized phase, race state, completed laps, clock, Driver authority and PitObservation before PitEngine, finish timing and either fuel calculation path. Missing token or blank phase cannot replace the last usable identity. Existing session and car/track resets, practice-to-race seeds and planner ownership still apply.

* A usable new token or phase starts a new fuel epoch. Within Race, after progress or finish, observe state 1–3 with zero completed laps followed by state 4 still at zero. A clock rewind from running to the grid also qualifies. Only then clear both session-time deadlines, lap and leader duplicate keys and old pit/incident exclusions. Keep valid history and profile-specific rate smoothing.
* Loss of data, ownership or lane authority, a driver or playback change, backward clock or lap, multi-lap jump, gap over 0.5 s or movement above fuel noise at a frozen clock breaks continuity. Discard the pending crossing, fuel baseline, rise window, box gauge and unfinished rate sample. Ignore the broken burn interval. Seed outside before accepting another flow. CORE 020 still requires its own witnessed moving approach and service. No interrupted visit can complete on an apparent exit.
* Pausing at unchanged values, returning to a seat, seeking directly to running or restarting under caution with laps retained grants no new epoch. Completing a visit still consumes its learning opportunity before lock and storage decisions.

[Evidence and integration limits](../../../Tools/Lifecycle021/README.md). See [actual fuel added](#actual-fuel-added) for the completion rules. Summary and finish eligibility remain independent.

## Driver refuel rate learning

[Learn, validate and lock](../../Features/Fuel_Guidance.md#learn-validate-and-lock) consumption by condition and rate by car. Service measurement uses the same driver criteria across modes. Only qualified connected service can persist a learned rate. Engineer tracking and the camera do not grant authority.

- `DataUpdate` takes `PitEngine.IsOnPitRoad` immediately before and after its existing update. A moving outside observation followed by moving lane entry with explicit clear stall arms learning. Starting in lane cannot arm it. Within the 20 s cooldown the outside sample must also have a prior outside tick. A fresh approach can override the deadline. Expiry, checkbox changes, box chatter and pauses alone cannot.
- Require DriverAuthority samples, PitObservation learning permission, a fresh driving identity, current profile, session and car, a finite tank reading within live capacity and session time above 5 s. Invalidate on loss, recovery, profile or authority change, clock or lap regression, gaps over 0.5 s or fuel movement above noise at a frozen timestamp. Reacquire outside.
- Measure only between readings with lane, explicit stall, PitEngine InBox and PitstopActive. Anchor at the reading before the first rise above 0.02 L. Reject drops beyond noise, jumps above 2 L or above 10 L/s plus tick noise. Confirm at least 0.40 L after 0.50 s of rise. At 0.50 s idle or explicit service end use the last supported rise. Missing evidence discards the window. A short burst can yield to a later full interval. Never bridge a long pause.
- Require at least 1 L and 2 s at 0.05–10 L/s. Consume before the car-scoped exponential average (new weight 0.35), lock and save decision. A usable lock retains the stored rate. First fill and CORE 016 storage protection still apply. Only a confirmed save gets the learned log. The effective rate feeds Strategy and pit predictions as before.

**Accounting boundary.** The legacy flow detector supplies the gauge and Debrief duration. [Actual fuel](#actual-fuel-added) and learned rates have separate qualification. Initial attachment eligibility remains separate under #993. See [the original controls](../../Internal/Audits/Shared_Fuel_019/README.md) and [current checks](../../../Tools/Refuel020/README.md).

StintFuelMath shares the original whole-lap target calculation with Engineer using explicit positions and burns. Driver inputs, fallback, band deadband and Strategy semantics are unchanged.

For observer use see Fuel.ObserverUnavailable. The Strategy dashboard withholds driving guidance for observers. Empty measured fuel remains a measurement, with no positive STINT advice inferred from zero. Planner inputs and calculations are unchanged.

> Product name: **Strategy / Fuel Guidance**. Technical implementation name: **Fuel Model**. Contract warning: do not rename SimHub exports/actions, persisted settings, dashboard JSON contracts, profile/preset schema fields, or code contracts from documentation wording alone.


Validated against commit: HEAD
Last updated: 2026-11-17
Branch: codex/dashboard-state-runtime-refinements

## Purpose
The Fuel Model is the runtime fuel-learning and fuel-projection engine. It:
- captures accepted live fuel-burn samples lap by lap,
- maintains dry/wet rolling windows,
- publishes a stable fuel-per-lap value for dashboards and runtime calculations,
- persists trustworthy condition-specific values into profiles,
- projects race distance / after-zero behavior for timed races,
- feeds pit-need, pit-window, and stint-burn guidance outputs.

For GitHub readers, the practical split is:
- **`Docs/Features/Fuel_Guidance.md`** = driver-facing explanation of what to trust.
- **`Docs/Subsystems/Fuel_Model.md`** = canonical runtime behavior and ownership.
- **`Docs/Subsystems/Strategy/Fuel_Planner_Tab.md`** = the separate Strategy-tab planning workflow that consumes fuel-model outputs but does not replace the runtime engine.

Canonical companion docs:
- `Docs/Internal/SimHubParameterInventory.md`
- `Docs/Internal/SimHubLogMessages.md`
- `Docs/Subsystems/Strategy/Pace_And_Projection.md`
- `Docs/Subsystems/Strategy/Fuel_Planner_Tab.md`

## Scope and boundaries
- Pre-green planning adapter (`LalaLaunch.PreRace.*` / `StrategyDash.*`) includes Formation Lap Fuel only for actionable pre-start/grid/formation guidance. `LalaLaunch.PreRace.FormationFuelPlanned` mirrors the planner setting, `LalaLaunch.PreRace.FormationFuelRemaining` is planned before formation (`SessionState 1/2`), burns down from a live-fuel baseline during formation (`SessionState 3`) when valid fuel telemetry exists, and becomes `0` once race-running starts (`SessionState >=4`). Runtime race-running families (`Fuel.Refuel.*`, `Fuel.Delta.*`, `Fuel.RequiredBurnToEnd*`, `Fuel.Pit.*`, `Pit.FuelControl.*`) intentionally do not add formation fuel again because current fuel already reflects that burn after formation.
This doc covers the **runtime** fuel path:
- lap acceptance,
- rolling fuel windows,
- stable burn selection,
- race-distance projection inputs,
- pit math,
- pit-window states,
- profile persistence of learned fuel values.

## Stop estimate validity for dashboard classification
`Fuel.PitStopsRequiredByFuel` is calculated from required fuel minus current fuel, divided by the effective live tank capacity and rounded up. Its invalid-burn branch resets the count to zero, and a missing capacity also produces zero, so the integer count alone cannot distinguish a genuine no-stop result from a default. The Fuel Model maintains an internal, non-exported validity flag alongside this calculation. It is valid only when the selected burn basis, projected remaining laps, required fuel, and effective tank capacity are positive and current fuel is finite and non-negative. The flag is cleared whenever `ResetLiveFuelModelForNewSession` or `ClearFuelInstructionOutputs` invalidates the corresponding result.

The Dashboard State Resolver consumes `Fuel.PitStopsRequiredByFuel` exclusively when its validity flag is true. It does not switch to the plan-first `Fuel.Pit.StopsRequiredToEnd` or depend on Strategy Planner settings, Fuel Model live authority, or readiness. It does not recreate the Fuel Model's stop calculation.

Out of scope:
- Strategy-tab input ownership and preset behavior,
- user-facing planner workflow,
- dashboard artwork/layout decisions,
- Pit Fuel Control DATA/SOURCE/MODE behavior (for example DATA PLAN assisted Push/Save target selection), which is owned by the Pit Commands/Fuel Control subsystem.

## MonitorSystem stale-state observations
MonitorSystem Phase 4B adds report-only WATCH observations for plugin-owned Fuel Model/projection/learning staleness. These checks do not validate fuel correctness, compare against SimHub telemetry, recalculate fuel burn, reinterpret Strategy/planner expectations, mutate Fuel Model state, reset learning, send commands, or route through MSGV1; their WATCH publication yields to active fuel-health, pit, and Car/Opp/H2H reliability warnings.

- `FUEL PROJECTION STALE` observes the plugin-owned `Fuel.Live.ProjectedDriveSecondsRemaining` projection while race-running, actively driving, not in pit lane/stall, and projection inputs are already valid. It warns only when the projection output remains unchanged for about 30 seconds, and clears when movement resumes or the gate is no longer valid.
- `FUEL MODEL STALE` observes the existing live-authority handoff: when `Fuel.LiveFuelPerLap > 0` and `Fuel.Confidence >= Fuel.FuelReadyConfidenceThreshold`, the stable source is expected to transition to `Live`; if `Fuel.LiveFuelPerLap_StableSource` remains non-`Live` beyond a 5 second grace, MonitorSystem reports the stale publication. It does not judge the burn value itself.
- `FUEL LEARNING STALE` observes accepted fuel-learning sample progression only. It uses existing accepted-sample counters/windows and waits until at least lap 5, then requires roughly 3 completed laps without accepted fuel-learning progress before warning; existing accepted-sample counter resets/decreases rebaseline the monitor and clear stale observation. It does not decide whether any particular lap should have been accepted.

## MonitorSystem baseline gross fuel check
MonitorSystem Phase 2C adds a separate, intentionally crude `BASELINE SHORT` sanity check. It is documented here because it reads fuel telemetry, but it does **not** become Fuel Model ownership and does not replace runtime fuel/refuel math.

Inputs are limited to SimHub/iRacing telemetry plus the existing pre-race setup-fuel seam:
- current fuel: `DataCorePlugin.GameData.NewData.Fuel` (`GameData.NewData.Fuel` in the plugin data object);
- fuel per lap: `DataCorePlugin.Computed.Fuel_LitersPerLap`;
- remaining laps: `DataCorePlugin.GameData.LapsRemaining`;
- MFD fuel add: `DataCorePlugin.GameRawData.Telemetry.PitSvFuel`;
- refuel enabled: `DataCorePlugin.GameRawData.Telemetry.dpFuelFill`;
- pre-race setup fuel source: existing `Fuel.Setup.FuelLevel` / `Fuel_Setup_FuelLevel` seam populated from car setup fuel-level candidates.

Formula:
- pre-race/grid available fuel = valid setup fuel, otherwise current fuel;
- predictive / pit-road-entry / pit-box-entry available fuel = current fuel + `PitSvFuel` only when `dpFuelFill` is enabled;
- pit-road-exit available fuel = current fuel only, because the stop is complete and a still-selected MFD request is not available for the just-completed stop;
- required fuel = `Fuel_LitersPerLap * LapsRemaining`;
- warning threshold = `required - available > Fuel_LitersPerLap * 1.0` (`MonitorBaselineFuelToleranceLaps`).

The check fails silently when current fuel is invalid or zero/non-positive, or when fuel-per-lap or remaining laps are invalid/non-positive. It adds no telemetry-validity layer, fallback substitution, planner/strategy consumption, contingency/formation/after-zero logic, `Fuel.Refuel.*` change, Pit Fuel Control change, Pit Command change, export, health-logic-specific CSV, or per-tick evaluation. It only runs on existing MonitorSystem edges: predictive two-laps-remaining, pit-road entry, pit-box entry, and pit-road exit; the pit-road-exit edge intentionally excludes selected MFD fuel and evaluates actual exit fuel only. When pit-road exit fires, the same update skips the predictive block so a pit-exit WARNING is not downgraded to a predictive CAUTION before the tick ends. Once finish authority reaches `Race.EndPhase >= 2`, only predictive/off-pit-road CAUTION `BASELINE SHORT` is suppressed as late-race guidance noise; pit-road, pit-box, and pit-exit WARNING `BASELINE SHORT` contexts remain eligible and no fuel/baseline math changes.

## Inputs (source + cadence)
### Live maximum tank-capacity expiry and consumers
`TryGetRuntimeLiveCapForStrategy(...)` prefers a valid raw live cap, then the last valid cap while its existing 30-second freshness window remains open. When that bounded fallback expires, `UpdateLiveMaxFuel(...)` clears `EffectiveLiveMaxTank` and `LiveCarMaxFuel` and publishes one unavailable update to the Strategy planner. Fresh valid telemetry republishes the live cap and restores the live path.

Strategy planner calculations have their own invalidation behavior: while Live Detect or Live Snapshot owns the tank, a missing resolved live cap invalidates tank-dependent planner results. Runtime capacity consumers remain separate: `ResolveRuntimeLiveMaxTankCapacity()` falls back to `FuelCalculator.MaxFuelOverride` when `EffectiveLiveMaxTank` is zero. Runtime pit-space/refuelling calculations, PreRace consumers, and remaining-stint calculations may therefore continue using the stored planner override after live-cap expiry. Its value depends on the existing Planning Source and state. This runtime fallback is unchanged by the Strategy expiry notification; it is not evidence that the runtime live-cap resolver still considers telemetry fresh.

### Runtime telemetry
- Fuel level / fuel delta at lap transitions.
- Session type, session time remaining, timer-zero state, and laps-completed state.
- Pit-lane / pit-trip state.
- Refuel request and live tank-capacity inputs.
- Tyre compound / wetness context used to separate dry vs wet learning.

### Profile baselines
- Track/car dry and wet fuel averages.
- Track/car lap-time baselines used to keep acceptance and projection behavior defensible.
- Condition lock state that prevents telemetry-driven overwrites when a condition has been intentionally frozen.
- Car-level refuel rate (`CarProfile.RefuelRate`) plus a persisted lock (`CarProfile.RefuelRateLocked`) that can block auto-learned refuel-rate overwrites while still allowing runtime learning/validation to run. `CarProfile.NecRefuelRatePercent` is a separate Strategy-selected NEC pit-service timing factor and does not replace or alter normal refuel-rate learning.

### Pace / projection dependency
- Projection lap-time selection from the Pace & Projection subsystem.
- Strategy-derived after-zero allowance when no live after-zero estimate is ready yet.

## Internal state
### Rolling fuel windows
- Separate dry and wet accepted-lap windows.
- Per-session max-burn tracking with spike protection.
- Seed markers so carry-over baseline values are not immediately evicted on a session transition.

### Fuel burn target selector state
- `Fuel.Burn.Target`, `Fuel.Burn.TargetText`, and `Fuel.Burn.TargetValid` are plugin-owned dashboard selector exports layered over existing Fuel Model guidance; dashboards should not rebuild the selector in JSON/NCALC.
- The selector uses the validated `Fuel.Live.RemainingStints` basis only after runtime refuel/projection context has been resolved; reset/default `0` without the internal validity bit is not treated as END.
- Phase selection uses `effectiveTargetStints = Fuel.Live.RemainingStints + 1.0` because `Fuel.Live.RemainingStints` excludes the current stint. Selection order is `STINT` (`effectiveTargetStints > 2.0`, equivalent raw `Fuel.Live.RemainingStints > 1.0`, target = `Fuel.StintBurnTarget`), `SESSION` (`effectiveTargetStints > 1.0`, equivalent raw `Fuel.Live.RemainingStints > 0.0 && <= 1.0`, target = session calculation), `END` (`effectiveTargetStints <= 1.0`, equivalent raw `Fuel.Live.RemainingStints == 0.0`, target = `Fuel.RequiredBurnToEnd`, subject to validity and END reserve guard), else `INVALID`/`0`/`false`.
- Only SESSION requires raw MFD request availability; STINT and END ignore that seam. SESSION uses the raw driver-selected MFD fuel request seam (`PitSvFuel`, gated to zero when `dpFuelFill` says refuel is not selected) before tank-space clamp, then applies a fixed stationary no-burn pit-box service-time credit: `(min(current fuel + selected MFD request, max tank) - active contingency litres + stationaryNoBurnCreditLitres) / Fuel.LiveLapsRemainingInRace_Stable`, where `stationaryNoBurnCreditLitres = ceil(validated Fuel.Live.RemainingStints) * 40.0s * (Fuel.Refuel.SelectedBurnPerLap / selected runtime refuel projection lap seconds)`. This credit accounts for the stationary car not burning fuel during pit-box service time; it is not a timed-race distance or required-laps reduction, so timed projections and lap-limited fallback projections keep the same `Fuel.LiveLapsRemainingInRace_Stable` remaining-lap denominator while still receiving the stationary no-burn box-time credit when selected burn, projection lap seconds, and remaining stops are valid/positive. If selected burn, projection lap seconds, or remaining stops are invalid/non-positive, SESSION falls back to the prior no-credit calculation instead of invalidating. It does not use `Fuel.Refuel.NextLitresCeil`, `Fuel.Pit.WillAdd`, plugin-recommended refuel values, planner fuel values, or tank-space-clamped add values to decide selected fuel or stop count.
- END has an explicit reserve-protected guard: when current fuel plus one tank cannot cover the active guard burn/projection plus active contingency, the selector publishes INVALID instead of END even if the base remaining-stints value is `<= 1`.

### Fuel burn analysis popup state
- `Fuel.Burn.Analysis.*` is an additive dashboard-analysis observer fed only by the existing accepted-fuel-lap insertion seam.
- Analysis samples are one combined chronological fresh accepted-lap stream across wet and dry; seeded profile/race-start model values are intentionally excluded.
- Independently resettable backing groups preserve action semantics: Avg3/Avg5/Avg10 rolling list (also `AvgSampleCount`), current-stint sum/count (also `StintSampleCount`), session-average sum/count (also `SessionSampleCount` and compatibility alias `SampleCount`), max-observed value, and min-observed value. `LastLap` updates on every accepted fuel lap and has no manual reset action.
- `RemainingLapsMin` is the conservative `current fuel litres / MaxObserved` bound; `RemainingLapsMax` is the optimistic `current fuel litres / MinObserved` bound. They use the current driver-authorised tank sample and publish `0.0` when current fuel or the matching observed burn is invalid, non-finite, empty, or non-positive.
- One dedicated burn-analysis lock protects accepted-sample recording, scoped resets, lifecycle reset, and property reads so aggregate pairs and remaining-laps bound reads cannot be observed mid-update or mid-reset.
- `CurrentStint` resets on the existing confirmed pit-exit edge. Temporary telemetry gaps retain the last accepted analysis state, matching the broader Fuel Model lifecycle behavior.

### Stable burn state
- A continuously evaluated candidate burn.
- A stable exported burn value held with a deadband so dashboards do not thrash on minor changes.
- Source/confidence tags so consumers can tell whether the value is live, profile-backed, or fallback-driven.

### Wet/dry routing

Strategy can display a matching AVG as live only after fresh matching fuel acceptance under stable Live authority. A retained or seeded window alone cannot promote it. During a change, matching profile burn precedes neutral carried AVG, which precedes the dry-to-wet fuel estimate. Pace readiness has its own gate. A rejected fuel delta can still yield accepted pace. Existing shared lap exclusions, runtime confidence, stable selection and readiness remain in force. See [planner source order](Fuel_Planner_Tab.md#condition-sources-885).

- Wet mode follows tyre-compound telemetry for learning/persistence routing.
- Track wetness is exported for UI use, but tyre mode remains the canonical routing choice for fuel learning.
- Cross-condition fallback is allowed, but confidence is penalized when dry data is being used in wet mode or vice versa.
- Track Learning dash condition exports (`TrackLearning.Condition.*`) consume this same active wet/dry routing and do not introduce a parallel condition authority seam.

### Persistence state
- Dry and wet condition stats persist independently.
- Each condition has its own sample count, last-updated metadata, and lock gate.
- Refuel rate persistence is car-scoped and now includes a dedicated lock gate; when locked with a usable stored value, runtime refuel learning does not overwrite the stored profile value and runtime/planner keep using the locked stored rate.
- Locked fail-safe first-fill: if a profile is locked but has no usable stored refuel rate, the first valid learned rate is allowed to populate once; subsequent locked overwrite attempts are blocked normally.
- Session-transition seeding is used to reduce race-session cold starts.

### Projection and pit-window state
- Last valid live max tank for stable tank-space behavior.
- Current after-zero source (`planner` vs `live`).
- Debounced pit-window state / label so logs and dashes do not chatter.

## Calculation blocks (high level)
### 1) Lap acceptance
On lap completion, the subsystem calculates the lap fuel delta and rejects non-representative samples.

Common reject cases include:
- race warmup / earliest laps,
- pit-involved laps or the first lap after pit exit,
- incident-latched laps when that signal is active,
- impossible or clearly bad fuel deltas,
- deltas that fall too far outside the saved profile baseline when a baseline exists.

Wet/dry mode does **not** change the validity rules; it only decides which condition window receives an accepted sample.
For persistence routing, lap condition is latched at accepted-lap time so downstream profile/PB writes use the same wet/dry value even if live tyre signal changes later in the tick.

### 2) Rolling window maintenance
Accepted samples are inserted into the active condition window.
The subsystem then:
- enforces maximum window size,
- updates min/max guidance values,
- refreshes session max-burn state inside guarded bounds,
- protects newly seeded values until enough fresh live data exists.
- pace/avg-lap persistence is driven by **pace-accepted laps** (not gated behind fuel-sample acceptance), so valid wet pace can continue feeding Strategy/Profile lap-time data even when a lap's fuel delta is rejected.

### 3) Stable burn selection
The runtime stable/active burn authority must keep source and numeric value aligned: when valid profile fuel exists and accepted live laps are unavailable, profile fuel is the active burn basis; SimHub/DataCore fallback is last-resort only.
The runtime chooses a stable burn candidate from:
1. trustworthy live window data,
2. profile condition averages,
3. safe fallback behavior.

Fallback promotion guardrail:
- Fallback must never become or remain stable authority when a valid profile candidate exists, or when trusted live confidence is reached.
- If current stable source is fallback and a valid Profile/Live candidate appears, stable value and source are replaced together immediately (no deadband hold against authority replacement).

Only the same condition and source may hold a value inside the 0.03 L/lap deadband. Live requires matching fresh samples and confidence. Eligible profile and then actual simulator burn follow. Positive low values survive. Without support, publish zero with Held for historical context or None without history. Neither can establish endurance. The numerical floor is removed.

### 4) Confidence growth
Fuel confidence rises as accepted live samples accumulate and becomes weaker when:
- samples are sparse,
- opposite-condition data is being reused,
- the session is too young,
- the accepted sample set is still noisy or incomplete.

### 5) Race-distance projection input

For matched PreRace advice in either format, Strategy supplies the funded lap count, including coverage and excluding formation. Selected burn and reserve conversion use that distance, with remaining formation added once. Rejected matches retain the existing independent fallback. The [lap-limited forecast](Fuel_Planner_Tab.md#lap-limited-finish-and-fuel-coverage) contributes zero after-zero seconds.

`Fuel.PitStopsRequiredByPlan` feeds `Fuel.Pit.StopsRequiredToEnd`. Crossing between one and two planned visits can change the existing Push, Norm and Save maximum-fill override. `Fuel.PitStopsRequiredByFuel` and race classification keep their runtime inputs.

[CORE 030D](../../Internal/Racing_DEV_030D.md#race-distance) · Check IsRace, then use ReadRaceLimits for the current session’s explicit lap and time declarations. FuelProjectionMath.ResolveRaceDistance qualifies these before publication. The planner can independently detect a later race during practice.

- Before green use the full declared race. From running use leader-relative SessionLapsRemainEx including the current lap. Use a positive normalized count only when Ex is absent. Respect native zero. Reject fractional, excessive and unbounded counts. Do not subtract the player's completed laps.
- For timed races convert the valid countdown with selected pace and applicable after-zero allowance. For real dual limits use the clock only if that horizon is shorter than the valid lap budget at that pace. A lap basis has no timed extension. CORE 030E preserves a verified timer zero while waiting for the player. A positive post-race countdown in state 5 cannot add racing distance or replace a missing origin. Keep the existing after-zero allowance and finish rules. A missing running count on a declared lap race cannot unlock a long administrative timer.
- Publish distance before burn is available. Reset smoothing on discrete count changes. Use the selected distance for required litres and the positive shortfall against measured fuel. Round the shortfall divided by usable tank capacity up for fuel visits. Check validity before interpreting zero. Prescribed plan visits stay separate.
- Fuel measurement and PER LAP still occur at the physical line. The existing quality gate grades the frozen fuel interval when its lap can be scored. Late scoring does not start another interval or request another snapshot.

### 6) Pit math and stint guidance
Using current fuel, stable burn, projection laps, runtime tank-cap authority, and pit-menu add intent, the subsystem computes:
- laps remaining in tank,
- total fuel needed to end,
- fuel to add,
- stops required,
- current-stint burn target and burn band.
- live tyre-service estimate (`Fuel.Live.TireChangeTime_S`) and runtime selected tyre count (`Fuel.Live.TireChangeCount`) from per-wheel DP tyre flags (fail-open to 4 tyres when flags are unavailable or partial).


Runtime tank-cap ownership:
- Runtime pit exports (`Fuel.Pit.TankSpaceAvailable`, `Fuel.Pit.WillAdd`, `Fuel.Pit.FuelOnExit`) now resolve tank cap from the live session authority seam first (`EffectiveLiveMaxTank` raw/fresh fallback path).
- Live cap detection now prefers the earliest iRacing DriverInfo restricted seam when available: `DriverCarFuelMaxLtr * DriverCarMaxFuelPct` (with defensive `0..1` or `0..100` percent normalization). If DriverInfo is unavailable, fallback remains `GameData.MaxFuel/CarSettings_MaxFUEL` with pct applied.
- Strategy/Profile `MaxFuelOverride` remains planner-owned and does not clamp these runtime pit exports when live cap authority exists.
- If no live cap authority is currently available, runtime safely falls back to planner/profile cap (`MaxFuelOverride`) so outputs remain bounded instead of collapsing.

`Fuel.Pit.WillAdd` remains runtime math output (`min(requestedAdd, tankSpaceAvailable)`) and is intentionally clamp-driven. During an in-box fill, rising current fuel can reduce remaining tank space, so `WillAdd` may step down near end-of-stop; this is expected from the clamp model and is retained for runtime semantics.

For pit-popup gauge stability, a dedicated boxed-refuel seam now exports:
- `Fuel.Pit.Box.EntryFuel` (latched fuel at in-box refuel entry),
- `Fuel.Pit.Box.WillAddLatched` (latched purple target captured early from `Fuel.Pit.WillAdd` when boxed service is active and refuel is selected),
- `Fuel.Pit.AddedSoFar` (`max(0, FuelNow - EntryFuel)`),
- `Fuel.Pit.WillAddRemaining` (`max(0, Fuel.Pit.Box.WillAddLatched - AddedSoFar)`).

Latch semantics are lifecycle-based (not `WillAdd`-driven): within valid boxed service, `WillAddLatched` latches immediately when refuel is selected so boxed UI targets are available on box entry, while `EntryFuel` still latches on first refuel-flow detection (`fuel rise` or refuel-learning active seam). If refuel is deselected while still boxed, boxed refuel latches clear to zero immediately (`EntryFuel`, `WillAddLatched`, `AddedSoFar`, `WillAddRemaining`) so no stale pending-fuel countdown remains. Values also reset when boxed service ends. This keeps dashboard logic simple and avoids clamp-driven active-state twitching.

### 7) Pit-window state machine
Pit window state is race-only and depends on stable confidence plus contingency-aware tank feasibility.
Typical states include:
- `N/A`
- `NO DATA YET`
- `SET FUEL!`
- `TANK ERROR`
- open-window states such as `CLEAR PUSH`, `RACE PACE`, or `FUEL SAVE`
- `TANK SPACE` when required fuel cannot fit under the current assumptions.
- Open feasibility (`CLEAR PUSH` / `RACE PACE` / `FUEL SAVE`) now evaluates contingency-aware required add per mode: `needAdd = lapsRemaining * burn + contingencyForMode - currentFuel`.
- If contingency is configured in litres, the same litres value is applied across PUSH/STD/ECO pit-window checks.
- If contingency is configured in laps, contingency litres are resolved per burn basis (PUSH uses push burn, RACE PACE uses stable burn, FUEL SAVE uses save burn).
- Fuel-only `N/A` now means no stop is needed after reserve protection too; base-distance no-stop without reserve coverage still enters pit-window feasibility states.

Selected-burn dashboard range markers are parallel outputs only:
- `Fuel.PitWindow.SelectedOpeningLap` and `Fuel.PitWindow.SelectedClosingLap` do not replace the state machine markers above.
- They use the same runtime selected burn authority as `Fuel.Refuel.SelectedBurnPerLap` so PUSH/NORM/SAVE selection changes can move the smooth visual range bar, including selected fallback recommendations before the stable fuel source reaches the normal readiness threshold.
- They publish decimal completed-lap points rounded to 2 decimals: closing is current fuel endurance under selected burn; opening is the point where selected-burn fuel-to-finish plus active contingency can fit available tank capacity.
- They are independent of the existing stable/NORM state-machine "window needed" gate so selected PUSH/SAVE context can still publish a smooth range when its own basis is valid.
- Invalid/no-race/no-projection/no-tank contexts, and impossible intervals where selected opening would be after selected closing, publish `0.0` / `0.0`.

## Outputs (exports + logs)
### Core exports
The full authoritative export list lives in `Docs/Internal/SimHubParameterInventory.md`. The key Fuel Model families are:
- `Fuel.LiveFuelPerLap*`
- `Fuel.Burn.DisplayAnalysis` (presentation-only popup/page state toggled by `LalaLaunch.BurnDisplayToggle`)
- `Fuel.Burn.Analysis.*` (fresh accepted-lap popup analysis: `LastLap`, `Avg3`, `Avg5`, `CurrentStint`, `SessionAvg`, `MaxObserved`, `AvgSampleCount`, `StintSampleCount`, `SessionSampleCount`, and compatibility alias `SampleCount`)
- `Fuel.LiveLapsRemainingInRace*`
- `Fuel.LapsRemainingInTank`
- `Fuel.RequiredBurnToEnd*`
- `Fuel.Contingency.*`
- `Fuel.TargetFuelPerLap`
- `Fuel.Delta*`
- `Fuel.Pit.*`
- `Fuel.Setup.*` (read-only setup-session fallback export family for pre-grid/pre-race when live tank telemetry is unavailable/zero)
- `Fuel.StintBurnTarget*`
- `Fuel.Live.ProjectedDriveSecondsRemaining`
- `LalaLaunch.PreRace.*` as the separate pre-race/on-grid info layer. PreRace planner-authority matching consumes the resolved Live Detect race-definition seam (`IsLimitedSessionLaps` / `IsLimitedTime`, compatibility fields, then `SessionsXX` fallback) rather than independently interpreting raw session fields.
- `LalaLaunch.PreRace.*` current-fuel basis uses a narrow fallback seam for pre-grid telemetry gaps: live current fuel when valid/positive; setup fallback (`Fuel.Setup.FuelLevel` when valid) is allowed only during pre-race/grid/formation phases (SessionState `<4`); active race-running (SessionState `==4`) stays live-fuel authoritative even if live fuel is `0`; otherwise `0`.
- `LalaLaunch.PreRace.TotalFuelNeeded` is the driver-facing pre-race/start requirement seam. It first uses gated Strategy planner authority when planner total is valid and planner/live car, canonical track key, resolved Live Detect race basis, strict race length, and manually forced Dry/Wet condition gates pass; manual Dry/Wet requires a known matching live condition. The accepted path is `max(0, FuelCalculator.TotalFuelNeeded - FormationFuelPlanned + FormationFuelRemaining)`. If any authority gate fails, the rejected path retains `base race fuel + active contingency + FormationFuelRemaining`. `FormationFuelRemaining` is `0` for invalid/unknown session state and race-running/post-race, so runtime fuel families remain formation-excluded and unchanged.

- For a matching timed plan, pre-grid burn variants use the planner’s funded laps. Otherwise pre-grid rounds `(duration + after-zero driving) / projection pace` up to whole laps, ignoring floating-point noise. This fallback has no matched pit schedule and may differ from the planner. Live remaining laps and live contingency policy are separate.

Setup-fuel fallback export semantics:
- `Fuel.Setup.FuelLevel` publishes setup-derived litres when a valid setup value is available, else `0`.
- `Fuel.Setup.FuelLevelValid` is `true` only when setup-derived litres are valid and `>0`.
- `Fuel.Setup.FuelLevelSource` publishes `brakesdriveunit`, `chassis.front`, `chassis.rear`, `suspension.rear`, or `none`.
- String setup values must be explicitly litre-labelled (`L`, `litre/litres`, `liter/liters`); known non-litre units (for example `gal`, `gallon`) and bare numeric strings are rejected for safety.
- This seam is read-only and does not overwrite `Telemetry.FuelLevel`, `Fuel.LiveFuelPerLap`, pit math, planner math, max tank, or PreRace strategy logic.

Contingency-aware tactical contract:
- Runtime race-running next-stop guidance is canonical on `Fuel.Refuel.*` (`NextLitres`, `NextLitresCeil`, `NextText`, `Valid`, `BurnSource`, `LapSource`, `DataMode`, `BurnMode`). `Fuel.Refuel.DataMode` may update while idle/no live session/no profile to mirror the selected DATA mode (`LIVE`/`SAVED`); calculation validity and recommendation values remain governed by normal runtime context.
- `StrategyDash.NextRefuel*` remains supported for pre-green/planning pages and is not obsolete, but new race-running dash work should prefer `Fuel.Refuel.*`.
- Export cleanup caution: do not remove/rename exports until both checks are complete: dashboard JSON usage audit and internal C# reference/consumer audit.
- `Fuel.RequiredBurnToEnd*` provides driver-facing burn-to-end guidance while protecting active contingency reserve.
- Active contingency authority is planner-first, then profile track fallback, then default fallback.
- `Fuel.Delta.LitresCurrent/Plan/WillAdd` and Push/Save variants protect active contingency on the **required-to-finish side only**. `LitresPlan/PlanPush/PlanSave` remain after-stop/after-planned-add deltas (name unchanged), and their burn/lap basis is now DATA-aware (`DATA LIVE` uses live/stable basis; `DATA PLAN` uses condition profile normal, then explicitly degraded SIM when available). `Fuel.Delta.AfterStop.Selected` is plugin-owned selected after-stop delta (`SOURCE PUSH/SAVE/NORM/STBY` => `PlanPush/PlanSave/Plan/Plan`, STBY advisory NORM).
- race-end phase classification is finish-detection owned; dash-side stability behavior near finish should consume `Race.EndPhase` / `Race.EndPhaseText` / `Race.EndPhaseConfidence` and `Race.LastLapLikely` rather than player-scoped flag inference.
- `Fuel.Pit.WillAdd` remains pure clamp mirror (`min(requestedAdd, tankSpaceAvailable)`) and does not add contingency directly.
- `Fuel.Refuel.*` is the canonical runtime next-stop refuel guidance family:
  - `Fuel.Refuel.NextLitres` is next-stop actionable guidance (not always raw finish-from-here deficit),
  - runtime computes `BaseToFinish=(projectedLaps*selectedBurn)-currentFuel`, `FinalStopNeed=BaseToFinish+contingency`, and compares against runtime effective restricted tank capacity from the live-cap authority seam (`ResolveRuntimeLiveMaxTankCapacity`: live restricted cap first, planner/profile fallback only when live cap is unavailable),
  - if `FinalStopNeed <= decision capacity`, publish `max(0, FinalStopNeed)` (final-stop guidance; contingency included once),
  - if `FinalStopNeed > decision capacity`, publish conservative multi-stop add guidance from runtime add-cap seam (`Fuel.Pit.TankSpaceAvailable`) rather than reporting full tank size as an add amount; contingency is not repeatedly stacked on non-final max-fill stops,
  - `Fuel.Refuel.NextLitresCeil` is `ceil(max(0, NextLitres))` and `Fuel.Refuel.NextText` is short dash-safe (`CHECK FUEL`, `NO REFUEL`, `REFUEL {N}L`),
  - Pit Fuel Control DATA/SOURCE (`DATA=LIVE/PLAN`, `SOURCE=STBY/NORM/PUSH/SAVE`) informs basis selection read-only; PLAN is DATA (not SOURCE), and command-send ownership remains unchanged in Pit Fuel Control.

### Logging expectations
The subsystem logs:
- lap acceptance / rejection summaries,
- projection source changes,
- after-zero source changes,
- pit-window state changes,
- wet/dry mode flips with surface context.

Canonical wording remains in `Docs/Internal/SimHubLogMessages.md`.

## Dependencies / ordering assumptions
- Lap detection must happen before live fuel capture for that lap.
- Pace/projection selection must be ready before final fuel-to-end and pit-window outputs are finalized.
- The Strategy tab reads the live snapshot from this subsystem but remains the separate human-owned planning layer.

## Reset rules
Fuel-model state resets on:
- session-token changes,
- session-type changes,
- broader combo/identity resets,
- any reset path that must clear stale live windows, projection state, and pit-window labels.

Runtime recovery now distinguishes between:
- **planner-safe targeted runtime recovery** for fuel/live-snapshot health issues (preferred),
- broader transient runtime reset paths for full re-arm scenarios.

Planner-safe targeted recovery is intended to rebuild live-cap/runtime truth without silently clearing Strategy manual overrides or preset intent.
Manual recovery may short-circuit on planner-safe success only while an active live session is present; outside active live session, manual reset continues into the broad reset path.

Phase 1 `MonitorSystem.*` visibility is attached at the existing health-result seams without changing this ownership or recovery logic. Publication occurs only while the persisted `MonitorSystemEnabled` setting is enabled; disabling the monitor does not disable or alter the underlying fuel-health checks/recovery:
- an existing healthy queued check publishes `FUEL HEALTH OK`,
- an existing unhealthy observation publishes `CHECK FUEL DATA`,
- an attempted recovery publishes `FUEL DATA RECOVERED` or `FUEL DATA FAULT` from the existing health verdict; deferred/not-attempted recovery retains `CHECK FUEL DATA`. `FUEL DATA RECOVERED` is held for 10 seconds as confirmation, then clears directly to `MONITOR READY` only if MonitorSystem is still enabled and the active text is still exactly `FUEL DATA RECOVERED`; it does not step through `FUEL HEALTH OK` and does not clear replacement warnings/faults/stale-state messages.

The monitor does not change fuel-model learning, the two-sample unhealthy streak, the 450 ms evaluation throttle or two-second recovery throttle, or runtime fuel values. Phase 2B pit-stop warnings are limited to edge-triggered cross-checks against existing Phase 2A snapshots/refuel seams; Phase 2C adds only the separate edge-triggered `BASELINE SHORT` SimHub gross sanity check described above. Fuel-model gross-check warnings remain out of scope. A transient `CHECK FUEL DATA` clears to `FUEL HEALTH OK` when a later evaluation satisfies the existing valid healthy pass basis. Recovery rejected by the existing throttle (or otherwise not attempted) remains WATCH rather than being classified as FAULT; `FUEL DATA FAULT` is reserved for an attempted recovery whose existing post-refresh health verdict is false. Manual targeted recovery publishes the same outcome mapping while retaining its existing successful early-return and unsuccessful/deferred broad-reset behavior.

Phase 2A adds pit-stop trigger evidence only. It observes existing Fuel Model/Pit Fuel Control/Pit Timing state to log edge-only trigger moments and freezes a lightweight pit-entry snapshot for later checks. It does not change `Fuel.Refuel.*`, `Fuel.Pit.*`, fuel-health recovery, Pit Fuel Control DATA/MODE/SOURCE behavior, or pit command sending.

Phase 2B adds edge-triggered `MonitorSystem.*` pit-stop warnings using only the Phase 2A snapshot/evidence fields and existing plugin refuel recommendation seams. The warning basis is the existing runtime recommendation `Fuel.Refuel.NextLitres` / `Fuel.Refuel.Valid`, not the MFD-selected add amount (`PitSvFuel`), MFD refuel enable state (`dpFuelFill`), or `Pit_WillAdd`/`Fuel.Pit.WillAdd` mirror of the currently selected add. This keeps `REFUEL OFF` valid when refuel is disabled and keeps `MFD FUEL LOW` comparing the selected MFD add against an independent recommendation. MonitorSystem trusts the SimHub/iRacing telemetry seams used for these simple race-risk checks (`dpFuelFill` and `PitSvFuel`) and does not add telemetry-validity/fallback layers around hypothetical missing SimHub values; missing SimHub telemetry is outside MonitorSystem scope unless real project logs prove a problem. If `Fuel.Refuel.Valid` is false or the recommendation is not finite/non-negative, Phase 2B service warnings fail closed. Predictive two-laps-fuel checks can publish `REFUEL OFF` or `MFD FUEL LOW` as CAUTION; pit-road entry, pit-box entry, and on-pit-road/boxed Fuel Control mode changes can publish those messages as WARNING; pit-road exit can publish `EXIT FUEL SHORT` as WARNING when the pit-entry snapshot had a meaningful required add (`PluginNextLitres > 0.5L`) and actual exit fuel is below the pit-entry snapshot's expected fuel-on-exit. A first tick that starts while already on pit road seeds the pit-entry snapshot for later exit checking but does not publish a warning on that priming tick. A clean relevant edge, including an off-pit-road Fuel Control mode edge while still inside the predictive low-fuel window after an earlier clean one-shot predictive pass, clears an active Phase 2B pit-warning text back to `MONITOR READY`. Unresolved fuel-health alerts (`CHECK FUEL DATA` or `FUEL DATA FAULT`) block pit-warning publication/clearing; auto-recoverable `FUEL DATA RECOVERED` does not block urgent pit warnings. The refuel-off check is guarded by refuel completion (`CurrentFuel + 0.75L >= pit-entry PluginFuelOnExit` or `PluginNextLitres <= 0.5L`) so the normal late switch to OFF after fuel has been added is not warned. After the existing pit-road-exit seam fires, MonitorSystem also inhibits only `REFUEL OFF` until the first completed outlap after exit is complete by latching `CompletedLaps` at exit and suppressing while current completed laps is less than or equal to that latched value; `MFD FUEL LOW`, `EXIT FUEL SHORT`, `BASELINE SHORT`, fuel-health faults, stale-state, and Car/Opp/H2H warnings remain eligible. Suppressed `REFUEL OFF` does not publish a MonitorSystem event or Monitor Event CSV row and only emits concise log evidence. Phase 2C adds `BASELINE SHORT` as the separate SimHub-only baseline sanity check described above. Predictive, pit-road-entry, and pit-box-entry baseline checks can include selected MFD fuel when refuel is enabled; pit-road-exit baseline checks use actual exit fuel only. MonitorSystem still does not add `FUEL MODEL CHECK`, planner/after-zero/remaining-stint/contingency recomputation, pit command behavior, automatic command sending, new exports, or fuel-health-specific CSV spam. The optional debug-only Monitor Event CSV records changed non-normal MonitorSystem publications only when explicitly enabled.

Driving → Race transitions can seed race state from the just-learned baseline instead of forcing a full cold start. Those seeds intentionally do not enter `Fuel.Burn.Analysis.*`, which remains fresh-sample-only.

Fuel-burn popup analysis reset rules:
- normal Fuel Model lifecycle reset clears `LastLap`, Avg3/Avg5, `AvgSampleCount`, `CurrentStint`, `StintSampleCount`, `SessionAvg`, `SessionSampleCount`, compatibility alias `SampleCount`, and `MaxObserved`,
- confirmed pit exit clears only `CurrentStint` and `StintSampleCount`,
- `LalaLaunch.BurnAnalysisResetAverages` clears only Avg3/Avg5 and `AvgSampleCount`,
- `LalaLaunch.BurnAnalysisResetCurrentStint` clears only `CurrentStint` and `StintSampleCount`,
- `LalaLaunch.BurnAnalysisResetSessionAverage` clears only `SessionAvg`, `SessionSampleCount`, and compatibility alias `SampleCount`,
- `LalaLaunch.BurnAnalysisResetMaxObserved` clears only `MaxObserved`.

## Failure modes / edge cases
- **Replay timing anomalies:** acceptance/projection behavior may need log verification.
- **Missing live tank cap:** runtime keeps the last valid cap for stability, while UI can still clear user-facing displays when no current valid cap exists.
- **Live-cap authority seam:** Strategy live-cap consumption now uses the same runtime-authoritative seam used by fuel runtime recovery (`raw -> bounded fallback` only) so stale cached caps cannot outlive the fallback freshness window when raw reads disappear.
- **Weak early-session data:** profile-backed fallback may legitimately remain safer than live values until confidence improves.
- **Cross-condition reuse:** dry/wet fallback works, but confidence should be interpreted as lower.
- **Session-change starvation hardening.** Both visit qualification and legacy notification suppression are local. Neither exits the full `DataUpdate` tick. Downstream fuel, session and Strategy refresh paths continue.

## v1 documentation note
Use **Strategy** terminology for GitHub-facing explanations. Treat older “Fuel tab” wording as legacy technical language only; the canonical UI story is now the Strategy tab plus the separate runtime Fuel Model.

- `LalaLaunch.PreRace.TotalFuelNeeded` first uses the gated Strategy planner total with dynamic formation replacement (`max(0, FuelCalculator.TotalFuelNeeded - FormationFuelPlanned + FormationFuelRemaining)`); rejected authority retains the live/session fallback (`base race fuel + active contingency + FormationFuelRemaining`). It no longer applies the legacy hardcoded `+2 laps` PreRace buffer.
- Added additive `StrategyDash.*` pre-green advice seam; it does not replace runtime `Fuel.*`, `Fuel.Pit.*`, `Fuel.Delta.*`, `Fuel.RequiredBurnToEnd*`, or `Pit.FuelControl.*` ownership.


## Fuel Revamp Phase 3B — Temporal semantics and lifecycle classification (analysis snapshot)

This section documents current **as-implemented** temporal semantics without changing runtime behavior.

### Canonical seam split (unchanged)
- `Fuel.Refuel.*` = runtime next-stop tactical guidance seam (race-running authority).
- `StrategyDash.*` + `LalaLaunch.PreRace.*` = pre-green/planning guidance seam.
- These seams are intentionally separate and must not be merged.

### Lifecycle map by family
| Family / export group | Temporal type | Owner | Reset / invalidation trigger | Dash preference | Risk if changed |
|---|---|---|---|---|---|
| `Fuel.LiveFuelPerLap` | live/raw | Fuel Model | 500 ms poll; session/runtime reset; next valid sample | support/debug input; not primary UI value | medium |
| `Fuel.LiveFuelPerLap_Stable` | stable-held | Fuel Model | 500 ms poll with deadband hold; reset on session/runtime reset | preferred fuel-burn seam | do not touch |
| `Fuel.LiveFuelPerLap_StableSource`, `...StableConfidence` | provenance/source-label | Fuel Model | updates with stable authority transitions | debug/provenance + trust widgets | high |
| `Fuel.LiveLapsRemainingInRace` | stable-held (runtime mirror) | Fuel Model + Pace & Projection input | 500 ms poll; projection invalidation/reset | use only if `_Stable` unavailable; otherwise treat as compatibility mirror | medium |
| `Fuel.LiveLapsRemainingInRace_Stable` | stable-held | Fuel Model | 500 ms poll; reset/invalidation follows projection validity | preferred numeric laps-to-end seam | do not touch |
| `Fuel.LiveLapsRemainingInRace_S`, `Fuel.LiveLapsRemainingInRace_Stable_S` | smoothed-display | Dashboard helper (Fuel model EMA state) | 500 ms poll EMA; reset when projection invalid or runtime reset | display-only widgets; do not use for control logic | high |
| `Fuel.RequiredBurnToEnd*` | live/raw + debounced-state (state text/classification) | Fuel Model | 500 ms poll; invalid when basis missing | preferred tactical burn-to-end seam | do not touch |
| `Fuel.Refuel.*` | live/raw + provenance labels + command-context mirrors (`DataMode`,`BurnMode`) | Fuel Model (with Pit Fuel Control DATA/SOURCE selector inputs) | 500 ms poll; invalid on missing basis/cap context; reset on runtime/session reset | preferred runtime next-stop seam | do not touch |
| `Fuel.Delta.*` incl `AfterStop.Selected` | live/raw (selected seam includes source selection) | Fuel Model | 500 ms poll; selected variant follows SOURCE each tick | preferred tactical delta seams | high |
| `Fuel.Contingency.*` | live/raw + provenance/source-label | Fuel Model (+ planner/profile fallback) | 500 ms poll; changes on planner/profile/manual contingency changes | preferred reserve visibility seam | high |
| `Fuel.StintBurnTarget*`, `Fuel.FuelBurnPredictor*` | live/raw + helper-text/source labels | Fuel Model | 500 ms poll; reset on session/runtime reset | secondary guidance; useful on strategy pages | medium |
| `Fuel.Pit.*` | mixed: live/raw + smoothed-display + latched (`Fuel.Pit.Box.*`) | Fuel Model + Pit Timing | 500 ms poll; box variants per-tick; box latches reset on deselect/box exit | runtime pit widgets should use these directly | do not touch |
| `Pit.Box.*` | live/raw + frozen-for-stop target (`TargetSec`) | Pit Timing | per-tick in box; reset on box exit/session reset | preferred in-box lifecycle seam | do not touch |
| `Fuel.Live.TireChangeCount`, `Fuel.Live.TireChangeTime_S`, `Fuel.Live.TotalStopLoss`, `Fuel.Live.PitLaneLoss_S`, `Pit.LastPaceDeltaNetLoss` | mixed: live/raw and smoothed-display | Pit Timing + Fuel Model consumer seams | per pit lifecycle / 500 ms poll; reset/session transitions | preferred pit prediction/perf seams; `TotalStopLoss` is regulation-aware via shared pit service-time authority | high |
| `Fuel.Live.RemainingStints`, `Fuel.MaxTank` | live/raw | Fuel Model | 500 ms poll; cap seam invalidation/reset | preferred runtime capacity context | high |
| `LalaLaunch.PreRace.*`, `StrategyDash.*`, `Fuel.Setup.*` | planner-deterministic + helper-text + session-static fallback (`Fuel.Setup.*`) | Strategy Planner + PreRace adapter | per-tick/500 ms; session phase transitions; live/setup availability | preferred pre-green seams only | do not use for race-running refuel widgets |
| `Fuel.ProjectionLapTime_Stable`, `Fuel.ProjectionLapTime_StableSource` | stable-held + provenance/source-label | Pace & Projection | 500 ms poll; deadband hold; reset on runtime/session reset | preferred projection seam | do not touch |
| `Fuel.Live.DriveTimeAfterZero`, `Fuel.Live.ProjectedDriveSecondsRemaining`, `Fuel.After0.*` | live/raw + held-through-gap fallback between planner/live after-zero | Pace & Projection + Fuel Model | 500 ms poll; timer-zero/lap-cross transitions; reset | support/runtime projection seams; not primary dash headline | medium |
| `Race.EndPhase*`, `Race.LastLapLikely` | debounced-state | RaceFinish lifecycle | per-tick with confidence/debounce; session/lifecycle reset | preferred finish-phase seam | do not touch |
| `RaceFinish.*` | frozen-post-event + staged latch (class snapshot then player snapshot) | RaceFinish lifecycle | latch on finish triggers; reset when leaving finish lifecycle/session reset | preferred post-finish widgets | do not touch |

Projection invariant: `Fuel.After0.PlannerSeconds`, `Fuel.Live.DriveTimeAfterZero`, `Fuel.Live.ProjectedDriveSecondsRemaining`, `Fuel.LiveLapsRemainingInRace(_Stable)`, `Fuel.Pit.TotalNeededToEnd`, `Fuel.Pit.NeedToAdd`, `Fuel.Refuel.*`, `Fuel.Delta.*`, and `StrategyDash.NextRefuel*` are fuel/drive-time seams. They may consume pit-service regulation for stop-loss displays or strategy time-loss comparison, but stationary pit/service time must not be added to projected race-driving seconds or laps-to-end.

### Direct answers for Phase 3B questions
1. Stable exports genuinely needed: `Fuel.LiveFuelPerLap_Stable`, `Fuel.LiveFuelPerLap_StableSource`, `Fuel.LiveFuelPerLap_StableConfidence`, `Fuel.LiveLapsRemainingInRace_Stable`, `Fuel.ProjectionLapTime_Stable`, `Fuel.ProjectionLapTime_StableSource`.
2. `Fuel.LiveLapsRemainingInRace` is effectively already stable in current runtime flow, but should be treated as a compatibility mirror seam rather than the explicit contract anchor.
3. `Fuel.LiveLapsRemainingInRace_Stable` adds explicit contract clarity/intent for dashboards/debug tools and isolates future rationalisation from the ambiguous non-suffixed name.
4. `_Stable_S` adds EMA display smoothing only (visual anti-jitter), not new calculation authority.
5. Dashboards should prefer `Fuel.LiveLapsRemainingInRace_Stable` for numeric logic, `_Stable_S` only for visual text/needle smoothing.
6. `_S` display-smoothing families include `Fuel.LiveLapsRemainingInRace_S`, `Fuel.LiveLapsRemainingInRace_Stable_S`, plus other `_S` pit display exports (for example `Fuel.Pit.TotalNeededToEnd_S`, pit delta `_S` variants, `Fuel.Live.PitLaneLoss_S`, `Fuel.Live.TireChangeTime_S`).
7. Latched/frozen/held/debounced examples:
   - latched: `Fuel.Pit.Box.EntryFuel`, `Fuel.Pit.Box.WillAddLatched`, boxed stop target `Pit.Box.TargetSec`.
   - frozen-post-event: `RaceFinish.*` snapshots.
   - held-through-gap: stable fuel/projection source/value holds, after-zero planner/live handoff holds.
   - debounced-state: pit-window state text transitions, `Race.EndPhase*` confidence staging.
8. Preferred dashboard seams: runtime race work => `Fuel.Refuel.*`, `Fuel.RequiredBurnToEnd*`, `Fuel.Delta.*`, `Fuel.Contingency.*`, `Fuel.Pit.*`, `Pit.Box.*`, `Fuel.ProjectionLapTime_Stable`, `Race.EndPhase*`, `RaceFinish.*`.
9. Debug/provenance/internal-first seams: `...StableSource`, `...StableConfidence`, `Fuel.Refuel.BurnSource/LapSource/DataMode/BurnMode/SelectedBurnPerLap`, most explicit helper text fields.
10. Future rationalisation candidates (not removal now): redundant mirror pairs around `LiveLapsRemainingInRace` vs `_Stable`, overlapping `_S` smoothing duplicates, helper/provenance naming consistency across fuel/projection families.

### Do-not-touch-yet list (high coupling)
- `Fuel.Refuel.*` runtime next-stop contract.
- `Fuel.RequiredBurnToEnd*` state classification contract.
- `Fuel.Delta.*` tactical contingency-protected semantics.
- `Fuel.Pit.Box.*` latch lifecycle.
- `Race.EndPhase*` and `RaceFinish.*` finish lifecycle exports.

### Property Snapshot contract check
- Property Snapshot list reviewed: **yes**.
- Reason: `MonitorSystem.*` is already registered through `AttachCore` and mapped by the existing `MonitorSystem.` prefix to the Fuel/Strategy Property Snapshot group; no new export/property or snapshot group was added.
