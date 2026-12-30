# Fuel Planner / Strategy Tab

## Racing DEV · Runtime estimates

[CORE 030D](../../Internal/Racing_DEV_030D.md) aligns both runtime estimator consumers with planner entry. `1:26` means 86 seconds. Use two seconds digits below 60 and optionally one to three decimals with a dot or comma. Empty, partial, invalid or over-precise short text gives no estimate. Existing explicit longer durations retain their runtime syntax. The selected DATA source still owns its burn and pace. A selected time conversion cannot extend the current lap budget. MANUAL race inputs and prescribed stops remain separate from runtime fuel visits.

## Racing DEV observed identity

[CORE 030C](../../Internal/Racing_DEV_030C.md) publishes valid car and track independently of command eligibility and seated status. LIVE selects the existing row or a temporary row for this combo. The latter stays in the LIVE list through LoadProfileData and is never inserted into the owner's profile by Replay. MANUAL keeps the operator's selections. Missing session evidence withdraws the LIVE banner. A binding cannot supply missing capacity, lap validity, duration or a verified race entry.

## Purpose
The Fuel Planner (surfaced as the top-level **Strategy** tab in the plugin UI) is the **human-in-the-loop planning interface** that:
- Presents live session state (fuel, pace, confidence) separately from planner-selected identity and inputs.
- Uses the selected LIVE or MANUAL ownership rules for lap time, fuel, race definition, tank capacity, and track condition.
- Computes a pit plan from effective inputs and blocks calculation when required current/fallback inputs are unavailable.
- Exposes “readiness” gates so dashboards can safely auto-apply or inhibit live suggestions.

The planner does **not** replace the Fuel Model. The Fuel Model and pace telemetry continue updating independently; LIVE may use valid current-session values while MANUAL remains isolated from them.
Live snapshot `Max Tank Limit` follows Fuel Model runtime live-cap authority, including early pre-grid DriverInfo restricted-cap detection when available.

LIVE and MANUAL have separate input cards and a shared action row directly above Calculated Strategy. Refresh Calcs (138 × 30) and Save All to Profile (178 × 30) retain their commands, validation and tooltips, with an 8-unit gap and the existing modified indicator. Refresh only recalculates. Profile saves retain the existing condition and mode restrictions.

The dark navy page uses teal panels and cyan icons. LIVE shows identity, session type and direct time remaining in green, with a waiting state for missing data. MANUAL uses a blue banner. The four headline metrics and scrollable stint breakdown precede the collapsible Fuel Save vs. Time Loss simulator. Scroll the page to reach it on shorter screens.

Preset management remains part of the same subsystem, but it is no longer a separate top-level navigation tab. The Strategy tab keeps the inline `Race Preset` selector and opens the existing preset editor via a modal **Preset Manager** dialog beside that selector. The Strategy page and Preset Manager call the existing PreRace intent selector **Stint Plan**; its `SelectedPreRaceMode` binding and persisted `PreRaceMode` values are unchanged. In the editor, Stint Plan is bound to the editable preset copy; legacy mode value `3` displays as Multi Stop without being rewritten merely by opening the editor.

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

## Reading Calculated Strategy

In LIVE and MANUAL, the first line gives the player's racing laps and required stops, including **0 stops**. The P1 line uses the leader's own count. A conditional line gives the alternative total if the race extends. Never add its stops to the main count.

`FuelCalcs` formats the Standard result once. `StintSummary` includes the finish and any conditional line. Only `StintDetails` (STINT and STOP rows) scrolls inside the 96-unit detail viewer. Both clear on invalidation. `StintBreakdown` still returns both sections together. The view never forces a scroll reset on recalculation. Shorter schedules can naturally limit the available offset. The outer page still scrolls on smaller screens.

## Inputs (planner-side)

### Effective source indicators and invalid plans

Formation, contingency, lane and tyre inputs now show up to two decimals on the existing SimHub controls. In LIVE, a generic live AVG carried while the selected condition has no matching window is labelled `Fallback live avg (wet pending)` or `Fallback live avg (dry pending)` in neutral text. The live deadband and session reset still apply. Matching stored burn precedes pending carry. Only fresh matching observations under stable Live authority restore the green helper.

The lap-time and leader-delta readouts colour only the final `(live)` suffix green. The fuel helper is green only for an effective source beginning with `Live `. Profile, SimHub, manual and waiting text stay neutral. Each indicator updates independently, including a valid live zero delta. The view does not infer authority from the mode or the availability of telemetry.

When a required input or race definition fails validation, the planner clears both the stop count and first-stop seconds. The time card returns to `No stops` while the validation message explains why there is no valid plan. Consumers of the first-stop value, including session summaries, no longer receive an estimate from the previous valid plan.

### Fuel per Lap validation

The editor sends each text change to `FuelPerLapText`. A complete finite value above 0 and at most 50 L/lap supplies the numeric burn. A dot or comma works as the decimal separator. A trailing separator is incomplete. The editor keeps the text as typed, including an empty field. An invalid edit sets the planner burn to zero so the existing validation clears Standard, the stint breakdown, the two simulator columns, funded laps and after-zero allowances. A matched PreRace total is then unavailable. Independent session and runtime fallbacks remain eligible.

Tab and Refresh Calcs leave the edit in place. Completing the number recalculates immediately. Save All skips an invalid manual burn, keeps the text visible and confirms the skipped average while saving other eligible settings. Explicit source, condition and profile selections can still replace the edit. Automatic display rounding never supplies the numeric burn.

### Calculation boundaries

`FuelCalcs.CalculateStrategy` establishes the reference and publishes the final Standard plan. Both player scenarios use `SolvePlayer` and the same whole-lap allocation and service rules. Each converts contingency laps using its own burn.

### Expected laps down

Only the final base plan in either race format publishes `LastLapsLappedExpected`. Use the larger of zero and overall P1 racing laps minus player racing laps. Both distances already include the effect of necessary service. Never deduct the difference again. Funded headroom and conditional extensions do not count as racing laps. Trial and fuel-saving results cannot publish this value.

Zero means a valid same-lap finish. Invalid plans publish null. LIVE snapshot resets withdraw the previous prediction and allow valid fallbacks to recalculate. MANUAL retains its own scenario across unrelated live changes.

At each completed player racing lap, count overall P1 crossings up to that instant using the solver's equality tolerance. Each stop delays crossings after its assigned lap. A deficit of *k* laps becomes sustained at the first crossing from which the gap stays at least *k* through the finish. A recovery clears the tentative event for that threshold. The display tracks the first three thresholds in one pass and derives the remaining count from the final distances. Multiple thresholds may start on the same lap. These indicative laps exclude formation and cooldown and do not locate a physical pass or predict class traffic.

[Session Summary](../Developer_Tools/Trace_Logging.md#session-summary-csv-v2-column-map) freezes the nullable count at witnessed green for a matching LIVE plan or an explicitly selected, non-auto MANUAL comparison. Subsequent edits leave the comparison unchanged. Missing agreement leaves comparison fields empty and retains eligible actuals.

### Lap-limited finish and fuel coverage

Accept a prescribed winning distance of 1 to 100,000 whole laps. Reject fractional, non-finite and out-of-range values without clamping. Allocate that distance for overall P1 at the faster of player and resolved leader pace, with the same burn, tank, formation and service model but no personal reserve. The player's independent schedule includes the selected reserve. The shared `SolveCrossing` search and `FinishAt` replay find the first crossing at or after P1 finishes. Reaching the prescribed distance first also ends the race. Service delays crossings after the stop lap. No visit is added to shorten the race.

For 19 laps at 95 s P1 and 100 s player pace without service, L18 at 1800 s precedes the flag at 1805 s. The player completes L19 at 1900 s and needs 57 L at 3 L/lap. The deficit is zero.

Equality uses the timed numerical tolerance below. Only a lapped tie prompts a strict player search against the same P1 finish, capped at the winning distance. Carry a larger fill if visits stay unchanged and replay preserves the nominal finish. Show an extra-visit alternative as conditional. A 10-lap race at 90/100 s and 3 L/lap with a 30 L tank gives nine racing laps, ten funded and one lap down. A necessary larger fill can also delay an earlier crossing enough to finish. Show that surplus separately from reserve. Lap races have zero after-zero allowances and no timer line.

Matched PreRace selected-burn advice uses Standard funded racing laps for both formats. Apply the selected burn and corresponding reserve, then add remaining formation once. A rejected match retains the session fallback. Simulator edits leave this path unchanged.

### Whole-lap allocation

A no-stop start carries exactly formation fuel, funded racing burn and finishing reserve. A stopped plan starts full. Deduct formation once before lap one. Reject a start that cannot complete a racing lap, a final tank that cannot carry one lap plus reserve, or a plan that would need a stop before starting or after finishing.

Each departure normally runs as many whole laps as possible. Once the remaining laps fit without reserve, compare them with the fuel needed including reserve. If reserve alone changes zero further stops to one, split that remaining distance as evenly as possible. Give the earlier stint the odd lap and shorten the last stint only as needed to fit its burn plus reserve. Earlier stints remain unchanged. Stint Plan still controls PreRace intent.

At every stop carry the actual residual. The target is the smaller of tank capacity and remaining burn plus finishing reserve. Add only the positive difference between target and arrival fuel. Intermediate stints may use the whole tank. Count actual visits and compute existing service times from unrounded additions. Each iteration must reduce the remaining distance. Check complete coverage, tank bounds, final reserve and total supply before publishing. Invalid plans clear the results. Numeric comparisons allow floating-point noise at whole-lap boundaries.

| Laps | Tank | Burn per lap | Reserve | Stints | Additions | Finish |
|---|---|---|---|---|---|---|
| 19 | 30 L | 3.1 L | 0 L | 9 + 9 + 1 | 27.9 L, 1 L | 0 L |
| 21 | 30 L | 3.1 L | 0 L | 9 + 9 + 3 | 27.9 L, 7.2 L | 0 L |
| 19 | 30 L | 3 L | 6 L | 10 + 5 + 4 | 30 L, 3 L | 6 L |

These examples assume zero formation. See the [isolated regression fixture](../../../Tools/StrategyRegression.cs) for controls and service timing.

### Timed finish and fuel coverage

Predict the first **overall** leader crossing at or after expiry, then the player's first crossing at or after that finish. The model starts both clocks together, with constant pace and no initial gap. Use the existing overall P1 delta (including live zero), stored or MANUAL inputs as applicable, and player pace if missing. A faster player can set the pace. Do not deduct lapping again. Class comparisons retain their own sources.

Estimate P1 separately using the same tank, burn, formation, lane and service characteristics, without the player's finishing reserve or optional saving choice. This simple assumption is less reliable across different classes. There is no opponent pit tracking. Stint Plan does not force a visit.

`SolveCrossing` searches whole distances up to the uninterrupted crossing bound. For a given distance, the same whole-lap allocation as above computes actual visits, refuel additions and Default, IMSA or NEC service. Full prefix fills and a growing last shortfall give non-decreasing elapsed finish times. Search for the smallest sufficient distance, then replay its scheduled crossings. A visit starts after its assigned lap. If the longer fill makes an earlier crossing eligible, keep the necessary fuel and end the last stint there. Reject a visit at or beyond the finish. This avoids alternating between two stop guesses. Provisional plans publish nothing.

For example, with 100 s laps, 3 L/lap, a 36 L tank, 10 s lane loss and 2 L/s, 1200.6 s requires 12 + 1 laps. Both cars add 3 L and finish at 1311.5 s. Of 110.9 s elapsed after expiry, 10.9 s overlaps the stop. The driving allowance is 100 s. It has no one- or two-lap cap. A 1300 s race at 81 s P1 and 100 s player pace with a 30 L tank instead gives P1 at 1315 s. A 9 L fill finishes lap 13 at 1314.5 s. Funding the possible next lap requires 12 L, moving lap 13 to 1316 s and leaving 3 L surplus.

| Clock at equal 100 s pace | Racing laps | Race burn at 3 L/lap | Drive after zero | Total supplied with 75 L tank |
|---|---:|---:|---:|---:|
| 1199.4 s | 12 | 36 L | 0.6 s | 36 L |
| 1200 s | 12 | 36 L | 0 s | 39 L |
| 1200.6 s | 13 | 39 L | 99.4 s | 39 L |

Examples exclude formation, selected reserve and service unless stated. Compare unrounded seconds with a relative 1e-12 numerical tolerance. Only a P1 tie with expiry triggers a second, strictly later forecast. Carry the higher supply if the visit count is unchanged and calculate nominal crossing times with those fills. When the extended case requires another visit, label its distance, total and stops **Conditional** in the breakdown. The main plan retains only necessary nominal visits. Finish fuel includes selected reserve plus any surplus coverage. Coverage is separate from the user's contingency. There is no unconditional extra lap.

This is a prediction. The [Sporting Code §§7.2–7.3](https://ir-core-sites.iracing.com/members/pdfs/iRacing_Sporting_Code.pdf#page=28) explains the flags. The exact equality and predictive white thresholds remain unconfirmed. Recorded flag, session-state and lap-counter edges can differ. Exclude cooldown.

The six timed fixtures verify whole crossings. Run `./Tools/Test-Strategy.ps1 -TimedOnly` after a Release build, or omit the switch for the complete suite.

### Fuel Save vs. Time Loss simulator

Standard alone publishes fuel, visits, first fill and next addition, first stop loss, funded and timed laps, after-zero allowances, expected lapping and stint breakdown. Saving has no apply action or path to PreRace, live fuel, pit commands, dashboards, learning or Session Summary. Simulator edits reuse the last valid Standard reference and update only the comparison, even when collapsed.

- Saving subtracts the target from burn and adds the penalty to player pace on every racing lap. Explicit zero is valid. Invalid targets, non-positive resulting burn and malformed, partial, negative or non-finite penalties withdraw Saving. An invalid Standard withdraws both. The penalty has its own validation.
- Both plans face the same nominal and strict-expiry P1 references using Standard leader pace, Standard burn, equivalent tank, formation and service assumptions and zero personal reserve. Each player owns its ledger and crossing replay, including starting load, residuals, actual additions, service, sustained losses and coverage. Funded distance can exceed nominal laps. A conditional extra visit stays a structured alternative outside the nominal totals.
- In timed races Saving may lead if its valid crossing reaches at least the reference distance after expiry and before P1. An earlier crossing with fewer laps or before expiry cannot establish leadership. The existing crossing tolerance and conservative coverage rules apply. Lap-limited races retain the prescribed cap.
- For equal nominal laps, driving loss and elapsed difference use Saving minus Standard. Pit saving and stops avoided use Standard minus Saving. Use unrounded values. Fixed-plan break-even divides pit saving by nominal laps. Zero allows no pace loss and a negative result requires a pace gain. Changing visits or distance changes the estimate. A conditional extension qualifies a nominal result. Unresolved finish authority or coverage suppresses both verdicts.
- Different distances show the lap and deficit changes, separating burn reduction on shared laps from racing fuel for the difference in laps. Neither net time nor break-even applies. Expected laps down do not predict position.

Only `LaunchPluginSettings.FuelSimulatorExpanded` persists through the existing GlobalSettings.json shutdown cycle. Missing values default to collapsed. Tab changes, recalculation and mode changes retain the state. Expansion never triggers calculations. Targets, penalties and results remain transient and leave profile dirty flags alone.

### Condition sources (#885)

Resolve the two fields separately. The first eligible value wins in each column. A deliberate entry owns its field until the user resets or changes the source or condition. Refresh Calcs only recomputes.

| Priority | Lap time | AVG consumption |
|---|---|---|
| LIVE with matching observations | Three fresh accepted laps in the current condition | Stable Live source and a fresh matching accepted burn |
| Selected car and track | Matching saved time | Matching saved average |
| LIVE with only carried burn under Live authority | Continue to estimate or fallback | Neutral pending AVG |
| Wet without matching history | Dry milliseconds × Wet Pace Multiplier / 100 | Dry litres per lap × Wet Fuel Multiplier / 100 |
| LIVE without the above | Context-valid SimHub estimate | Context-valid SimHub computed burn |
| No eligible input | Waiting or manual entry | Waiting or manual entry |

MANUAL uses the selected profile and explicit entries. Skip LIVE rows and SimHub. A valid condition-specific legacy value needs no modern sample count. Profile labels describe stored values and make no claim about telemetry origin. ECO and MAX keep their selected basis. A derived wet value remains an estimate. No wet value is inverted to supply dry history.

Auto follows tyre condition. A change withdraws live eligibility. Returning to a condition can reuse its saved history. A seed alone never clears pending. Session and combination resets invalidate live data. During loss of signal Auto waits. Only matching live sources are green. An authority change updates the label even at identical numerical values.

At 103.800 s and 3.060 L/lap, 115% pace and 90% fuel give 119.370 s and 2.754 L/lap. The textbox may display fewer decimals. FuelCalcs uses the resolved precision. Estimates supply the existing Standard and passive Saving calculations. Runtime projection, fuel confidence, pit windows and PreRace matching keep their existing owners.

### Planner inputs and mode ownership
MANUAL values and selections are planner-owned until the user changes them or explicitly selects another profile/track. LIVE uses current valid session telemetry for LIVE-owned inputs, with valid profile and preset values as the documented fallbacks. Live-owned values are invalidated when the session inputs become invalid; a previous session's lap, fuel, or condition is never treated as current.

- **Estimated Lap Time**
  - LIVE: current valid live average after the existing three-sample planner pace gate; otherwise the condition-aware profile or valid SimHub estimate. The readout shows the effective value and its source.
  - MANUAL: selected profile average or manual entry.

- **Fuel Per Lap**
  - LIVE: the selected AVG/ECO/MAX basis is retained independently from its source. The effective value uses current-session fuel only when Fuel Model stable authority is `Live`; otherwise it uses the matching condition-aware profile value, then the existing SimHub computed fallback for AVG. Missing choices are unavailable. Source text identifies the value used by the calculation.
  - MANUAL: profile-derived AVG/ECO/MAX starting choices or manual entry.

- **Fuel to Add (MFD request)**
  - Used for pit math and pit window evaluation.
  - Clamped by tank capacity.

- **Race Preset selection**
  - The Strategy tab keeps the inline preset combo as the active apply/select control.
  - The adjacent `Presets...` button opens the modal Preset Manager for create/rename/delete/edit/save-current flows without introducing a second preset-editing path.
  - Preset load/open paths now defensively skip null preset entries before binding the modal editor so malformed persisted rows do not hard-fail the popup open flow.
  - The embedded `Sprint 20m` default uses No Stop. A populated user `RacePresets.json` continues to take precedence as-is; shipped defaults are not merged into an existing user file. When canonical `PreRaceMode` and legacy alias properties conflict, a valid canonical value controls the in-memory preset; loading does not rewrite the user's JSON.
- **Preset tyre intent ownership:** presets now store `TyreStopExpected` intent only (include tyres vs no tyres in planned stop math). Presets no longer own tyre timing seconds.
- **Strategy tyre timing ownership:** `TireChangeTime` stays profile/strategy-slider owned; planner uses `EffectiveStrategyTyreTimeSeconds = StrategyTyresExpected ? TireChangeTime : 0` for strategy calculations only.

### Track-scoped planner persistence
These planner inputs persist on the selected `TrackStats` record rather than on the car profile:
- `Wet Fuel Multiplier`
- `Wet Pace Multiplier`
- `Race Pace Delta`
- `Fuel Contingency Value`
- contingency mode (`laps` vs `litres`)

The current car profile still owns per-car items such as refuel rate, refuel-rate lock, base tank, tyre-change time, and pit-entry settings, but the planner controls above are now **track-only**. With refuel-rate lock enabled and a usable stored value, planner/runtime keep using that stored value instead of applying later learned overwrite candidates (except the one-time locked first-fill fail-safe when no usable stored rate exists yet).

- Strategy tyre slider basis remains profile-owned: planner tyre time now seeds from active profile tyre time on profile load/switch and refreshes on active-profile tyre learn updates (no manual slider interaction required). Live pit prediction full-4 basis remains active profile tyre time (not Strategy slider what-if).
Tyre-change time follows the same car-level lock philosophy: `TireChangeTime` remains car-scoped and live tyre-time learning can update it only while unlocked (or one-time locked first-fill when no usable stored tyre time exists). Learning persists a corrected all-four service-time model from per-wheel clear flags (median-interval derived preferred, fixed-tail fallback), not raw start->all-four-clear timing. Derived correction uses `(firstClear-start) + 4*medianInterval + 1.0s` (jack/drop allowance), while fallback uses `raw + 6.0s + 1.0s`. Drivers should perform one clean all-four tyre stop to learn, validate, then lock in Profiles.

MANUAL planner inputs are not reset by session identity changes. LIVE continues the detected profile/track loading path when identity changes.

### Save All to Profile ownership (Strategy planner)
- Only confirmed profile persistence clears the modified indicator and permits the saved confirmation. A blocked or failed write shows **Planner data unsaved** and leaves changes in memory. Follow [profile recovery](../Profiles/Profiles.md#carprofilesjson-recovery) before relying on the edits.
- Save All stores both factors. Only deliberately entered values can replace unlocked condition averages through this action. Automatic telemetry persistence uses its own gates. Estimates, pending carry and generic computed fallbacks cannot overwrite averages.
- `Save All to Profile` persists planner state to the **currently selected Strategy planner target** only:
  - car target: `FuelCalcs.SelectedCarProfile`,
  - track target: `FuelCalcs.SelectedTrackStats` / selected planner track key.
- This save path must not retarget to live runtime session identity (`LalaLaunch.ActiveProfile`, live car model, or live track key) unless those are already the selected planner objects.
- Confirmation messaging reflects the actual planner-selected profile/track that were written.
- `Apply to Live Session` remains a separate live-session action and does not redefine Save All ownership.

---

### Live observation and planning inputs
From the Fuel Model and Pace subsystem:
- Live fuel-per-lap (raw + stable).
- Fuel confidence.
- Live projection lap time.
- Tank capacity detection (live cap = MaxFuel × BoP, with BoP defaulting to 1.0).
- Pit loss estimates (lane + stop).
- Session context (race vs non-race).
- Live surface mode (wet/dry from tyre compound) and track wetness label for display.

Live observation continues in both modes. LIVE uses the live race/tank authority rules above and existing learned pace/fuel behavior. MANUAL does not consume telemetry as a planning input; live detection and learning continue independently.

Source of truth for snapshot flow: `FuelTab_SourceFlowNotes.md`.

---

## Internal state

### Planning Mode and identity ownership
- `SelectedPlanningMode` is an in-memory Strategy planner setting with LIVE as its startup default; it is not persisted. `FuelCalcs` owns the only mode state.
- Live car/track identity and session validity continue to update through `LalaLaunch` → `FuelCalcs.ApplyLiveSession(...)` in both modes. LIVE uses detected identity for the existing profile/track lookup and seeding path. MANUAL preserves its selected profile, track, and loaded values during all automatic identity updates.
- Explicit MANUAL profile/track changes load their saved data. With no profile or track, lap time and fuel burn are blank and the user can enter them; when the editable maximum has no meaningful value, it initializes from 100% of the selected profile's actual base tank, otherwise it must be entered.
- Stint Plan starts at the existing Single Stop default, then follows the selected car profile or applied preset. It remains PreRace intent only; the preset modified badge intentionally ignores a Stint Plan-only difference.
- Planning Source remains an internal compatibility/input provenance property, forced to Live Snapshot in LIVE and Profile in MANUAL. It is not a second user mode. Live telemetry cannot supply MANUAL lap, fuel, pace, tank, or track-condition inputs. Live fuel/pace learning and snapshot validity continue independently.
- Background profile-learning callbacks do not reload MANUAL planner inputs. Explicit MANUAL car/track selection still loads saved data, while learning/persistence continues through its existing live path.
- LIVE race length uses a valid current detected race definition, then the selected preset as fallback. MANUAL exposes exactly Preset, Lap-Limited, and Time-Limited Race Basis choices. Preset selection applies setup values normally; manual lap/minute values own race length when their basis is selected.
- LIVE tank capacity uses the current raw live cap, then a valid selected preset tank assumption. A stale last-valid runtime cap is not a planning fallback. MANUAL uses its editable maximum-fuel value, limited by the selected car's actual base tank when present. Percentage preset values resolve against that selected profile base tank; without one, that percentage cannot supply a tank value.
- Effective live race/tank values never overwrite stored preset or manual values. Presets continue applying their non-race setup assumptions in both modes. Refresh Calcs remains recompute-only.
- Snapshot activation/recovery, fuel learning, pit/refuel behavior, PreRace outputs, exports, and the Strategy calculation engine retain their existing subsystem contracts.

### Planner-selected sources
The planner tracks *what source is currently active* for each input:

- `LapTimeSourceInfo`
  - manual / PB / profile / live
- `FuelPerLapSourceInfo`
  - manual / profile / live / max

### Race pace delta behaviour
- Each track stores a **default** race-pace delta used by MANUAL planning until the user adjusts it.
- Loading a track does **not** force manual leader-delta mode.
- **MANUAL:** the pace-vs-leader slider is editable, and planner saves persist the stored/default pace delta or explicit manual override.
- **LIVE:** the effective planner delta follows a valid current-session driver/leader pace pair, including a measured `0.0 s` delta. When current live leader pace is unavailable, a stored selected-track delta is used if the profile contains one; otherwise the plan uses no leader adjustment. The LIVE UI labels live and profile values distinctly.
- **LIVE fuel-source recovery:** the selected AVG/ECO/MAX basis survives source changes. It resolves to Fuel Model stable `Live` authority when available and returns to a matching profile fallback when live authority is lost. Button availability, command behavior, helper values, and `FuelPerLapSourceInfo` use the same resolver.
- The old manual "use live/reset to live" recovery path is no longer part of normal leader-delta operation.

### Track-condition handling (dry vs wet)
- **LIVE:** Auto, Dry, and Wet are available. Auto follows valid current-session tyre-condition telemetry. When that telemetry is unavailable, the UI reports that Auto is waiting and uses the dry profile basis until a condition is confirmed. Dry/Wet are explicit overrides that survive identity/session transitions until the user selects the other override or Auto.
- **MANUAL:** Only Dry and Wet are available. MANUAL starts with a deterministic Dry selection and telemetry never changes its selection or effective profile basis. Switching into MANUAL does not carry an automatically detected wet condition across from LIVE.
- Wet settings expose independent fuel and pace percentages. Pace ranges from 100% through 200% in whole percentage points and defaults to 115%.

### Max fuel override handling (profile vs live)
- **MANUAL:** `MaxFuelOverride` is editable and capped at the selected car profile's actual `BaseTankLitres` when available. Without a selected car with a valid base tank, the manual value is not clamped to a guessed profile capacity.
- **LIVE:** the current raw live tank cap is authoritative. If it is unavailable, a valid selected preset max-fuel assumption is used. If neither exists, strategy calculation is blocked with an unavailable-capacity message. The 30-second last-valid runtime cap is not used as a planner fallback.
- Preset percentage values resolve against the selected profile's actual base tank. A percentage cannot supply a fallback when no such base tank is selected; legacy positive litre values remain supported.
- Applying presets updates their normal setup assumptions in both modes. In LIVE, effective race length and tank capacity can override preset values without changing the stored preset or planner max-fuel value. In MANUAL, a preset owns race length only while Race Basis is Preset; Lap-Limited and Time-Limited use the manual lap/minute fields.
- The Strategy upper layout shows effective LIVE race/tank status and a small override note. MANUAL shows the editable maximum-fuel input.
- **Live Snapshot lifecycle:** activation requires `GameRunning`, current game data, a valid `SessionState`, and fresh car plus track identity from current telemetry. SimHub does not expose `GameData.GameConnected` in the supported property set, so activation does not depend on that unavailable property. Cached identity strings alone cannot reactivate the snapshot. Invalid context clears the live snapshot. SessionID/SubSessionID and session-type changes refresh snapshot data even when car and track are unchanged. Replay uses the same validity criteria; a replay-mode transition can refresh context but cannot independently make an invalid session valid, and replay position or session-time movement does not trigger Snapshot resets. Driver-out state does not deactivate the snapshot because ordinary pit activity can produce that transition. Profile selection alone does not activate Live Snapshot.
- **Runtime separation:** runtime fuel, pit-space, refuelling, PreRace, and remaining-stint capacity retain the Fuel Model's existing authority and fallback behavior. Strategy's effective LIVE capacity is planner-only.
- **Shipped preset defaults:** when no persisted preset store exists yet, the plugin seeds the shipped default set directly from the embedded preset payload in `RacePresetStore`; there is no separate external default file dependency for repo/package shipping.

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

### 1) Source selection (current LIVE/MANUAL ownership)
- **LIVE lap time:** valid current-session average pace; otherwise a valid selected profile estimate; otherwise unavailable.
- **LIVE fuel per lap:** the selected current-session AVG/ECO/MAX learning choice; otherwise the valid profile seed/fallback; otherwise unavailable.
- **MANUAL lap time and fuel:** profile-seeded values or user-entered values. Telemetry does not populate or replace them.
- Explicit MANUAL profile/track selection reloads that target's saved values. A session identity change only reloads planner identity/data in LIVE.
- Session invalidation clears live-owned values and re-resolves profile fallbacks. If no fallback exists, calculation validation blocks the strategy.

The older source-flow notes below describe historical source-button behavior and are not the current mode ownership contract.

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

Fuel/tyre service-time rules are routed through the shared `PitServiceTimeModel` seam used by runtime boxed-stop prediction; the planner does not own a duplicate `max(...)` or sequential formula. Loss values are sourced from the live pit timing subsystem but applied deterministically in the planner. No series, track, car, session, or preset-name auto-detection is performed. Pit/service loss changes elapsed crossing times. Only driving after expiry feeds the planner allowance in the runtime projection.

---

### 4) Snapshot refresh rules
Live detection and learning continue independently in both modes. In LIVE, current-session inputs can update the planner and are invalidated on session loss or a new session/identity combination; profile values remain eligible fallbacks. In MANUAL, snapshot updates do not replace selected identity, lap/fuel inputs, pace, or track condition. Snapshot display values clear when their live session becomes invalid.

Additional Live Session rules:
- The Live Session panel is **live-only**. When no live samples exist, summaries render `-` rather than falling back to profile values.
- When the car/track combination changes, the live snapshot is cleared immediately to prevent stale values (including max-fuel displays).
- Strategy tank authority uses the current raw live cap or preset fallback; it does not use the Fuel Model's retained runtime cap after live validity expires.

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

Session token, identity, invalid-context, and forced snapshot refreshes clear live snapshot state. In LIVE, live-sourced planner lap/fuel inputs are replaced by valid profile fallback values or marked unavailable; MANUAL entries and pace remain owned by MANUAL. MANUAL profile/track changes are explicit user actions and load the newly selected saved data. LIVE explicit Dry/Wet overrides survive resets; Auto clears stale telemetry condition and waits for a current valid signal.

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

> Historical implementation notes below are superseded by the current LIVE/MANUAL ownership rules above. `Live Detect` remains an internal compatibility state, not a user-facing Planning Mode or Race Basis choice.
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

## GlobalSettings.json recovery

Sparse settings and version 2 still load. A failed read leaves preferences in memory only. Startup, ordinary saves, the 500 ms custom message debounce and shutdown cannot overwrite the file. Hard debug enforcement still applies. A failed migration retains the validated legacy preferences in memory.

If the log reports protection, stop SimHub and preserve the primary and all side files. Repair access or restore a verified copy, then restart. Never edit during a save. A new file requires confirmed absence. A changed or unreadable file, unsupported shape or version, or failed write blocks further saves. Each changed save validates a flushed stage and compares the original bytes before replacement. The reserved .previous.bak holds the displaced version. Inspect any leftover stages separately. There is no automatic restore.

Settings protection is reported in the SimHub log only. If you see **GlobalSettings.json protected**, record any preferences you want to reapply before stopping. Check that the warning clears after restart.
