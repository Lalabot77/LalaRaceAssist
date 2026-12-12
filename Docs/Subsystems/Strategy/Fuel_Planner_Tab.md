# Fuel Planner / Strategy Tab

Validated against commit: HEAD
Last updated: 2026-04-21
Branch: work

## Purpose
The Fuel Planner (surfaced as the top-level **Strategy** tab in the plugin UI) is the **human-in-the-loop planning interface** that:
- Presents a snapshot of live session state (fuel, pace, confidence).
- Allows the driver to **select authoritative planning inputs** (lap time + fuel per lap).
- Computes a **deterministic pit plan** using planner inputs, independent of live volatility.
- Exposes “readiness” gates so dashboards can safely auto-apply or inhibit live suggestions.

The planner does **not** replace the Fuel Model.
It consumes the Fuel Model’s **live snapshot** and produces **explicit planning outputs** that are stable unless the user changes them.
Live snapshot `Max Tank Limit` follows Fuel Model runtime live-cap authority, including early pre-grid DriverInfo restricted-cap detection when available.

Preset management remains part of the same subsystem, but it is no longer a separate top-level navigation tab. The Strategy tab keeps the inline `Race Preset` selector and opens the existing preset editor via a modal **Preset Manager** dialog beside that selector. The Preset Manager still owns preset editing only; its `PreRace Mode` combo now reuses the same standard WPF ComboBox pattern already working on the main Strategy page so the selected value stays readable without breaking normal dropdown interaction.

Canonical references:
- Fuel behaviour contract: `Docs/FuelProperties_Spec.md`
- Planner/live flow: `Docs/FuelTab_SourceFlowNotes.md`
- Export definitions: `Docs/Internal/SimHubParameterInventory.md`

---

## Scope and boundaries

This doc covers:
- Planner inputs and precedence rules.
- How live data is surfaced vs applied.
- Readiness gating and snapshot semantics.
- Planner outputs and how they relate to live fuel model outputs.

Out of scope:
- Fuel burn acceptance, stability, and projection internals (see `Fuel_Model.md`).
- Dash rendering or UI layout details (see `Subsystems/Dash_Integration.md`).

---

## Inputs (planner-side)

### User-controlled inputs
These are **authoritative** once set by the user:

- **Estimated Lap Time**
  - Manual entry (explicit numeric value).
  - PB-derived race pace.
  - Profile average.
  - Live average (if explicitly applied).

- **Fuel Per Lap**
  - Manual entry.
  - Profile average.
  - Live average.
  - Session max (for safety scenarios).

- **Fuel to Add (MFD request)**
  - Used for pit math and pit window evaluation.
  - Clamped by tank capacity.

- **Race Preset selection**
  - The Strategy tab keeps the inline preset combo as the active apply/select control.
  - The adjacent `Presets...` button opens the modal Preset Manager for create/rename/delete/edit/save-current flows without introducing a second preset-editing path.
  - Preset load/open paths now defensively skip null preset entries before binding the modal editor so malformed persisted rows do not hard-fail the popup open flow.
- **Preset tyre intent ownership:** presets now store `TyreStopExpected` intent only (include tyres vs no tyres in planned stop math). Presets no longer own tyre timing seconds.
- **Strategy tyre timing ownership:** `TireChangeTime` stays profile/strategy-slider owned; planner uses `EffectiveStrategyTyreTimeSeconds = StrategyTyresExpected ? TireChangeTime : 0` for strategy calculations only.

### Track-scoped planner persistence
These planner inputs persist on the selected `TrackStats` record rather than on the car profile:
- `Wet Fuel Multiplier`
- `Race Pace Delta`
- `Fuel Contingency Value`
- contingency mode (`laps` vs `litres`)

The current car profile still owns per-car items such as refuel rate, refuel-rate lock, base tank, tyre-change time, and pit-entry settings, but the four planner controls above are now **track-only**. With refuel-rate lock enabled and a usable stored value, planner/runtime keep using that stored value instead of applying later learned overwrite candidates (except the one-time locked first-fill fail-safe when no usable stored rate exists yet).

- Strategy tyre slider basis remains profile-owned: planner tyre time now seeds from active profile tyre time on profile load/switch and refreshes on active-profile tyre learn updates (no manual slider interaction required). Live pit prediction full-4 basis remains active profile tyre time (not Strategy slider what-if).
Tyre-change time follows the same car-level lock philosophy: `TireChangeTime` remains car-scoped and live tyre-time learning can update it only while unlocked (or one-time locked first-fill when no usable stored tyre time exists). Learning persists a corrected all-four service-time model from per-wheel clear flags (median-interval derived preferred, fixed-tail fallback), not raw start->all-four-clear timing. Derived correction uses `(firstClear-start) + 4*medianInterval + 1.0s` (jack/drop allowance), while fallback uses `raw + 6.0s + 1.0s`. Drivers should perform one clean all-four tyre stop to learn, validate, then lock in Profiles.

Planner inputs persist until explicitly changed by the user or reset by session identity change.

### Save All to Profile ownership (Strategy planner)
- `Save All to Profile` persists planner state to the **currently selected Strategy planner target** only:
  - car target: `FuelCalcs.SelectedCarProfile`,
  - track target: `FuelCalcs.SelectedTrackStats` / selected planner track key.
- This save path must not retarget to live runtime session identity (`LalaLaunch.ActiveProfile`, live car model, or live track key) unless those are already the selected planner objects.
- Confirmation messaging reflects the actual planner-selected profile/track that were written.
- `Apply to Live Session` remains a separate live-session action and does not redefine Save All ownership.

---

### Live snapshot inputs (read-only unless applied)
From the Fuel Model and Pace subsystem:
- Live fuel-per-lap (raw + stable).
- Fuel confidence.
- Live projection lap time.
- Tank capacity detection (live cap = MaxFuel × BoP, with BoP defaulting to 1.0).
- Pit loss estimates (lane + stop).
- Session context (race vs non-race).
- Live surface mode (wet/dry from tyre compound) and track wetness label for display.

These values **inform** the planner but do not overwrite user-selected inputs unless the user opts in.

Source of truth for snapshot flow: `FuelTab_SourceFlowNotes.md`.

---

## Internal state

### Planner-selected sources
The planner tracks *what source is currently active* for each input:

- `LapTimeSourceInfo`
  - manual / PB / profile / live
- `FuelPerLapSourceInfo`
  - manual / profile / live / max

### Race pace delta behaviour
- Each track stores a **default** race-pace delta for **Profile** planning mode.
- Loading a track does **not** force manual leader-delta mode.
- **Profile mode:** the pace-vs-leader slider remains editable, and planner saves persist the stored/default pace delta (or an explicit manual override).
- **Live Snapshot mode:** the effective planner delta follows the current live leader delta whenever live leader pace is available; entering Live Snapshot clears any manual leader-delta override instead of preserving it behind the scenes.
- **Live Snapshot fallback:** if live leader pace is unavailable, the effective leader delta falls back to `0.0` rather than reusing a stale manual or stored profile delta, so the planner does not masquerade as live while using old data.
- **Live Snapshot fuel-source recovery:** when live fuel becomes valid again after a profile fallback, `FuelPerLapSourceInfo` immediately flips back to live provenance even if the numeric fuel value remains inside deadband (source and value no longer require the same update trigger).
- The old manual "use live/reset to live" recovery path is no longer part of normal leader-delta operation.

### Track-condition handling (dry vs wet)
- **Manual selection:** Drivers can explicitly switch the planner into dry or wet mode (per-track).
- **Live Snapshot sync:** When the live surface mode is known (tyre compound), Live Snapshot mode auto-switches the planner to match unless the user has manually overridden the condition.
- **Wet factor support:** If wet mode is selected but only dry profile stats exist, the planner scales dry values by the selected track's wet-factor percentage and labels the source accordingly.

### Max fuel override handling (profile vs live)
- **Live Detect tank ownership:** while Race Basis is Live Detect, effective tank capacity comes from the current runtime live-cap resolver regardless of Planning Source. The tank slider is disabled and displays that cap, while the stored Profile/Preset/manual override remains unchanged. Leaving Live Detect restores the normal Profile or Live Snapshot authority.
- **Live Detect race-length presentation:** detected laps or minutes are exposed as effective display values without writing them into stored manual `RaceLaps` / `RaceMinutes`. The matching slider is displayed and disabled while Live Detect owns the basis; its range expands as needed to represent the detected value exactly. The inactive alternative remains hidden. Outside Live Detect the original slider limits remain. Leaving Live Detect restores its normal owner value.
- **Manual race-length editing:** the effective lap/time slider bindings write through to `RaceLaps` or `RaceMinutes` only when the matching manual Race Basis owner is selected. Live Detect continues to expose detected values read-only and cannot overwrite the stored manual values. Manual changes use the existing property notification and strategy recalculation path.
- **Live Snapshot lifecycle:** activation requires current connected/running game context, a valid SessionState, and fresh car plus track identity from current telemetry. Cached identity strings alone cannot reactivate the snapshot. Invalid context clears the live snapshot. SessionID/SubSessionID and session-type changes refresh snapshot data even when car and track are unchanged. An established replay-mode transition can refresh context but cannot independently make an invalid session valid; replay position or session-time movement does not trigger Snapshot resets. Driver-out state does not deactivate the snapshot because ordinary pit activity can produce that transition. Profile selection alone does not activate Live Snapshot.
- **Profile mode:** `MaxFuelOverride` is clamped to the profile base tank (`BaseTankLitres`), remains manually editable, and the UI shows a percent-of-base-tank badge.
- **Preset max fuel input:** Preset max fuel is expressed as a **percentage of base tank** (default 100%), making presets portable across cars with different base tanks.
- **Preset application in Profile mode:** applying/selecting a preset can still set the active planner max fuel exactly as before, subject to the existing profile-side clamp.
- **Shipped preset defaults:** when no persisted preset store exists yet, the plugin seeds the shipped default set directly from the embedded preset payload in `RacePresetStore`; there is no separate external default file dependency for repo/package shipping.
- **Live Snapshot mode:** the planner tank basis comes only from the live detected session cap (`MaxFuel × BoP`). Manual/profile/preset max-fuel values do not remain active underneath Live Snapshot.
- **Live Snapshot UI lock:** the max-fuel slider/input is non-editable in Live Snapshot and shows the live cap when available.
- **Runtime separation:** planner `MaxFuelOverride` ownership remains unchanged for strategy math, but this planner value no longer clamps live runtime pit tank-space exports when live cap authority exists.
- **Live Snapshot fallback:** if the live cap is unavailable, the planner uses `0` as the effective tank basis, surfaces an explicit “Live max fuel cap unavailable” validation error, and blocks strategy outputs rather than silently reusing an older profile/preset/manual value.
- **Mode transitions:** switching into Live Snapshot stores the prior Profile-mode override for later restoration but immediately stops using it as the active planner tank basis; switching back to Profile restores normal editability, restores the remembered profile value, and reapplies the selected preset (if any) under Profile-mode rules.
- **Ongoing live updates:** while Live Snapshot is active, live cap changes automatically update the planner tank basis and downstream strategy outputs, including first-stint fuel.
- **Live-cap expiry and runtime fallback:** the live-cap resolver uses the last valid cap for up to 30 seconds during missing telemetry. After expiry, Strategy Live Detect and Live Snapshot treat the planner cap as unavailable, notify calculations, and clear tank-dependent planner outputs until valid telemetry returns. Runtime capacity consumers have a separate existing fallback: when `EffectiveLiveMaxTank` is zero, `ResolveRuntimeLiveMaxTankCapacity()` returns `FuelCalculator.MaxFuelOverride`. Runtime pit-space, refuelling, PreRace, and remaining-stint calculations can therefore continue using the stored planner override after live-cap expiry. That override reflects current Profile/Preset/manual state or the existing Live Snapshot state. Fresh valid telemetry restores live-cap authority.

These are exposed to the UI so the driver can see **why** a number changed.

---

### Readiness and suggestion flags
- **IsFuelReady**
  - True only when Fuel Model stable confidence meets readiness threshold.
  - Used by dashboards and auto-apply logic to avoid premature live usage.

- **IsLiveLapPaceAvailable**
- **IsLiveFuelPerLapAvailable**
  - Indicate that live values exist, not that they should be used.

- **ApplyLiveFuelSuggestion / ApplyLiveLapSuggestion**
  - User-facing toggles.
  - Availability is tracked separately from application.

This separation is intentional and contractual.

---

## Calculation blocks (planner-side)

### 1) Source selection (authoritative precedence)
For both lap time and fuel per lap:

1. Manual entry (highest priority).
2. Explicit user action (PB / LIVE / PROFILE buttons).
3. Profile default (on load).
4. Live snapshot (suggestion only, unless applied).

At no point does live data silently override a user-selected value.

Contractual flow: `FuelTab_SourceFlowNotes.md`.

---

### 2) Planner projections
Using planner-selected lap time + fuel per lap:
- Total fuel required to finish.
- Fuel delta (surplus/deficit).
- Number of stops required by plan from the planner-feasible strategy result.
- Planner stop count and planner outputs are fully independent from the PreRace mode selector. PreRace Auto mirrors planner totals/stints when planner values are available, with runtime fallback only if planner values are unavailable. Auto delta only applies live pit-menu refuel intent when planner-required next add is greater than zero; otherwise it reuses the planner fuel-basis fallback so arbitrary pit-menu add does not mask Auto deficit.
- Dash-facing pre-race visibility uses `LalaLaunch.PreRace.Stints` instead of separate stop-count exports.

- Dashboard guidance boundary: pre-grid/planning pages may keep using `StrategyDash.*` and `LalaLaunch.PreRace.*`; runtime race pages should use `Fuel.Refuel.*` for next-stop refuel guidance, `Fuel.RequiredBurnToEnd*` for burn-to-end widgets, `Fuel.Contingency.*` for reserve visibility, and `Fuel.Delta.*` for tactical finish deltas.
- Pre-green adapter contract: `LalaLaunch.PreRace.*` and `StrategyDash.*` include Formation Lap Fuel exactly once in actionable pre-start/grid guidance before formation starts (`SessionState < 3`: race requirement + contingency + formation), while runtime `Fuel.*` tactical exports remain formation-excluded.
- Pit add requirement.

These values are **planner-only** and intentionally decoupled from live volatility.

Exports are prefixed or grouped to distinguish planner vs live-derived values.

---

### 3) Pit loss integration
Planner pit math incorporates:
- Fuel add time (liters × effective refuel rate).
- Optional tyre change time.
- Pit service regulations selected manually in Strategy and persisted in Race Presets: Default sequential (`fuel + tyres`), IMSA simultaneous (`max(fuel, tyres)`), and NEC simultaneous with the selected car profile's `NecRefuelRatePercent` applied to the normal refuel rate.
- Pit lane travel loss (direct or DTL-based).

Fuel/tyre service-time rules are routed through the shared `PitServiceTimeModel` seam used by runtime boxed-stop prediction; the planner does not own a duplicate `max(...)` or sequential formula. Loss values are sourced from the live pit timing subsystem but applied deterministically in the planner. No series, track, car, session, or preset-name auto-detection is performed. Pit/service loss remains a stationary time-loss input for strategy stop timing and comparisons only; after-zero and runtime fuel-to-end drive-time projection consume the planner's driving-only duration so slower service cannot add fuel-burn time.

---

### 4) Snapshot refresh rules
Live snapshot values update continuously, but planner-selected values:
- Only change on explicit user action.
- Or reset on session identity change.

This ensures that the planner remains **predictable mid-race**.

Additional Live Session rules:
- The Live Session panel is **live-only**. When no live samples exist, summaries render `-` rather than falling back to profile values.
- When the car/track combination changes, the live snapshot is cleared immediately to prevent stale values (including max-fuel displays).
- Live-cap authority for Strategy now follows plugin runtime authority (same seam as fuel runtime recovery), with bounded fallback behavior to avoid single-tick raw-read dropouts collapsing the live cap display.

---

## Outputs (exports + UI bindings)

### Key planner outputs
(See `Docs/Internal/SimHubParameterInventory.md` for full list.)

Typical outputs include:
- Planner fuel required to end.
- Planner fuel delta.
- Planner pit stop count.
- Planner pit add amount.
- Planner projected pit loss.

These are distinct from live fuel model outputs and are safe to use for:
- Strategy displays.
- Dash overlays.
- Pre-race planning via `LalaLaunch.PreRace.*` adapter outputs.

---

### UI indicators
- Source labels (manual / live / profile / PB).
- Confidence/readiness indicators.
- Live suggestion availability markers.

These indicators exist to explain behaviour, not just decorate the UI.

---

## Dependencies / ordering assumptions
- Fuel Model must update before planner snapshot refresh.
- Pace subsystem must update before lap-time suggestions are valid.
- Tank capacity detection must be resolved before planner pit math is trusted.

---

## Reset rules

Planner state resets on:
- Session identity change (new session token).
- Car or track change.

On reset:
- Session/combo identity resets still clear live snapshot displays until live data rehydrates.
- Planner-safe runtime recovery paths are expected to preserve planner intent (planning source, manual lap/fuel entries, and preset intent) while rebuilding runtime live-cap/fuel state.

Reset semantics are shared with the Fuel Model and documented centrally in:
`Docs/Reset_And_Session_Identity.md`.

---

## Failure modes / edge cases

- **Low confidence live data**
  - Live values may appear but `IsFuelReady == false`.
  - Planner must not auto-apply.

- **Tank capacity unknown**
  - Planner pit math may be inhibited or flagged.
  - UI should show explicit error/unknown state.

- **Replay sessions**
  - Live availability flags may flicker.
  - Planner stability should be verified via logs.

- **User confusion**
  - Most “why didn’t LIVE apply?” questions are explained by:
    - readiness gate,
    - source precedence,
    - or explicit manual override.

---

## Test checklist

1. **Pre-race load**
   - Planner defaults to profile lap time and fuel.
   - Live snapshot visible but not applied.

2. **Live suggestion gating**
   - Early laps: live values appear but `IsFuelReady == false`.
   - Once confidence rises: `IsFuelReady == true`.

3. **Explicit LIVE apply**
   - Press LIVE for lap time or fuel.
   - Source label updates.
   - Planner outputs recompute deterministically.

4. **Manual override**
   - Enter manual value.
   - Live suggestions no longer override.

5. **Session reset**
   - Change subsession/session.
   - Planner resets cleanly with no stale values.

---

## TODO / VERIFY

- TODO/VERIFY: Confirm exact confidence threshold used to set `IsFuelReady` and whether it differs for lap time vs fuel.
- TODO/VERIFY: Confirm whether planner pit loss always prefers DTL or falls back to direct lane loss when DTL unavailable.
- TODO/VERIFY: Confirm which planner outputs are exported as `_S` (smoothed) vs numeric only.


## 2026-05 Strategy UI pass
- Fuel-per-lap source/helper text now renders below the input to avoid narrow-width clipping.
- Track Condition now has explicit `Auto` / `Dry` / `Wet` ownership states. Auto clears manual override and shows `Automatic (dry|wet)`; manual states show `Manual override: dry|wet`.
- Race Type now includes persistent `Live Detect` ownership. While selected, race type/length consume declared race metadata (`SessionInfo.SessionsXX` where `IsRace==true`) and race-length controls are read-only.
- PreRace adapter semantics update: `LalaLaunch.PreRace.TotalFuelNeeded` uses matching Strategy planner authority when planner total, car, canonical track key, resolved Live Detect race basis/length, and any manually forced wet/dry condition match known live session context. Authority uses strict `0.001`-lap / `0.01`-minute tolerances and rejects manual Dry/Wet when live condition is unknown. In the accepted path it publishes `max(0, Strategy total - planned formation fuel + remaining formation fuel)`. If any hard gate fails, it retains the live/session fallback calculation (`base race fuel + active contingency litres + remaining formation fuel`).
- Added additive `StrategyDash.*` pre-green advice exports; planner ownership and runtime fuel ownership boundaries remain unchanged.
- Live Detect now shows helper text under Race Type (`current race/session, basis, value`; `race found, no valid length`; or `no declared race found`) and never silently defaults the UI to Lap-Limited when no valid declared race definition is available.
- Strategy calculation now resolves an explicit effective race basis/length seam:
  - manual `Time-Limited` => `RaceMinutes`,
  - manual `Lap-Limited` => `RaceLaps`,
  - `Live Detect` timed => detected minutes,
  - `Live Detect` lap-limited => detected laps,
  - `Live Detect` with no valid detected basis => strategy stays invalid (`Live Detect race definition unavailable`) and does not silently run lap-based math.
- Live Detect refresh now runs on session context transitions (session id/type changes) when Live Detect is selected, in addition to normal periodic polling.

- Strategy race-basis ownership now uses explicit owner modes (Preset/Lap/Time/Live Detect) with last-selected owner winning race type/length authority.
- Refresh Calcs is recompute-only: it recalculates strategy outputs and stint breakdown from current effective inputs, and does not reload profile/live data, reapply presets, or reset owner/source state.
- Preset modified badge now ignores PreRace-mode-only differences to avoid implying core strategy-output change.
- Pit Service Regulations are preset-owned strategy assumptions. Missing/legacy RacePreset JSON defaults to `Default` sequential service; unknown values normalize to `Default`.

- Preset row now includes a compact reapply button (`↻`) that reapplies the currently selected preset explicitly; same-item ComboBox reselection is no longer required.
- When Race Basis owner is `Preset` and no preset is selected/applied, planner outputs stay invalid with explicit validation (`Select a race preset`) rather than silently using stale race length.

- Owner-mode helpers (`IsRaceBasis*`) are UI ownership flags; effective helpers (`IsEffective*`, `EffectiveRaceBasisValid`) mirror the basis actually consumed by strategy calculations and dependent preset dirty/save logic.

- Live Detect owns race basis only while selected; invalid/no declared race definition intentionally invalidates strategy outputs (no silent fallback to manual race length) while preserving selected/applied preset state.

- Preset selector/reapply controls are shown for `Preset` and `Live Detect` owner modes only; they stay available in `Live Detect` so drivers can apply setup values without changing race-basis owner.
- Selecting/reapplying presets while `Live Detect` is active applies non-race-basis setup fields only (contingency, tyre intent, PreRace mode, profile-mode max fuel, and other existing setup fields); race type/length authority remains Live Detect and helper/cache state is preserved.
- Strategy startup now prefers `Live Detect` as initial race-basis owner once a live session context is active only while the startup/default owner is still untouched; explicit Preset/Lap/Time owner choices and manual Race Minutes/Laps edits are preserved.


## Dash Control contingency actions
`LalaLaunch.StrategyContingencyAdd1L` and `LalaLaunch.StrategyContingencyRemove1L` are SimHub/dashboard binding actions for the Strategy contingency input. They are litre controls: if the planner is currently in lap-based contingency mode, they first switch to `Extra Litres` through the existing `IsContingencyLitres`/`IsContingencyInLaps` property path, keep the current numeric `ContingencyValue`, then apply the +/- `1.0` litre adjustment. Add increases `FuelCalcs.ContingencyValue` by `1.0`, Remove decreases it by `1.0`, and both clamp to the existing Strategy UI litres range (`0..20`, with Remove clamped at zero). The actions use the existing `ContingencyValue` property path, so property notifications, strategy recalculation, preset modified state, and planner dirty state follow the same path as manual UI edits. They do not change fuel formulas or runtime fuel math.
