# Pace and Projection

[CORE 030F](../../Internal/Racing_DEV_030F.md) consumes the existing driver finish once for PER LAP capture and terminal trace settlement. This adds no running fuel interval, pace sample or new finish detector. Profile PB replacements keep only coherent same-line sectors for the appropriate condition. Projection, timer, incident eligibility and command policy are unchanged.

## Racing DEV · Finish evidence

CORE 030E · UpdateFinishTiming owns the first verified driver finish. Arm from an eligible running lap, require a one-lap advance with a checkered flag and advancing valid clock, and reject cooldown, jumps or entry after the leader flag. Preserve independent first overall and class times. Temporary loss of the selected leader cannot move that clock. Only a verified driver finish supplies the final driver diagnostic. No timing change to planned coverage or physical fuel.

A type or token change can run recovery on either side of timing. Defer transient post-finish token changes, re-evaluate the current pair on return to running and clear on a new grid, sustained non-race, explicit reset or new observation. A repeated temporary session key cannot preserve a retired result. Do not infer a timed-only race from a missing lap-limit flag.

## Racing DEV · Crossing and scoring

[030D evidence](../../Internal/Racing_DEV_030D.md#scoring) · DetectLapCrossing still owns the physical line. Freeze the lap number, fuel, condition, pit, warm-up, incident, profile and sector evidence for grading. The shared player frame checks a reset lap clock against the previous start, completed lap, raw result and any indexed confirmation. A match may arrive on the same callback or within three session seconds. Skipped counters, a changed driver or generation, stale frames and seeks invalidate the join. Do not backfill a missing lap with the previous result. Equal times on successive proven laps are valid.

Grade at most once. LIVE readiness counts three qualifying matching-condition results. A saved estimate can therefore remain through the third crossing until scoring catches up. Only associate the six captured line sectors with a lap when all are positive and the sum agrees within 3.5 ms of its score. Existing inconsistent stored sectors require separate review.

[Parity requirement](../../Internal/Architecture_Guardrails.md#functional-telemetry-parity) · All three modes use the same validated crossing and condition windows. LIVE pace requires three matching clean laps. A saved estimate can be visible earlier. On a new temporary observation discard seeds, last best, interval evidence, completion watermark and pace readiness.

## Racing DEV · Planner lap text

GetProjectionLapSeconds and ResolveDataGovernedBurnAndPaceBasis share ParseProjectionLapSeconds. A single colon means minutes and two seconds digits. `1:26` yields 86 seconds. Both runtime paths and FuelCalcs use FuelProjectionMath.ParsePlannerLapSeconds. The optional fraction accepts one to three digits with dot or comma. Explicit multi-colon TimeSpan durations keep their existing interpretation. Invalid or unfinished short entries supply no estimate. Source precedence and the separate 20–900 s planning range are unchanged. [Crossing eligibility](../../Internal/Racing_DEV_030A.md#observation-and-commands) precedes three-sample LIVE readiness.

Validated against commit: HEAD
Last updated: 2026-06-08
Branch: work

## Purpose

Strategy learning uses separate six-lap dry and wet windows in LalaLaunch. Each condition uses up to its last five accepted observations for comparison. After three observations the existing gross deviation and slow-lap gates apply within that condition. Mixed or unknown laps cannot enter learning. At two matching observations the unlocked profile can update. Strategy requires three fresh matching observations for live pace after a tyre change. A return retains the condition baseline but resets freshness. Session and car/track resets clear both.

The shared chronological accepted laps still supply runtime stint pace, last five, confidence, projection, pit calculations and Session Summary. The planner-only wet estimate never enters this stream.

The Pace & Projection subsystem owns the runtime lap-time reference used by the plugin when it needs a defensible answer to:
- “What lap pace should the runtime trust right now?”
- “How many laps are realistically left in this timed race?”
- “How should fuel-to-end and pit-window math be driven when live pace is weak or noisy?”

It explicitly separates:
- **observed pace** from recent live laps,
- **stable projection pace** for runtime use,
- **fallback pace** when live data is not ready.

Canonical companion docs:
- `Docs/Internal/SimHubParameterInventory.md`
- `Docs/Internal/SimHubLogMessages.md`
- `Docs/Subsystems/Fuel_Model.md`
- `Docs/Subsystems/Strategy/Fuel_Planner_Tab.md`
- `Docs/Subsystems/Pit_System/Pit_Timing_And_PitLoss.md`

## Scope and boundaries
This subsystem covers:
- live lap-time acceptance / rejection,
- recent-lap and leader-lap pace windows,
- runtime projection source selection,
- stable projection lap-time export,
- after-zero-aware race-distance input into Fuel Model.

Out of scope:
- the Strategy tab’s deterministic planning math,
- fuel-burn modeling,
- dashboard layout/rendering.

## Inputs (source + cadence)
### Runtime inputs
- Lap completion events and lap times.
- Session type / time remaining / timer-zero state.
- Pit-trip state and pit-exit warmup context.
- Incident / off-track state used to reject compromised laps.
- Overall race-leading pace timing when available from native CarIdx telemetry.

### Baselines and fallbacks
- Profile lap-time averages.
- Session PB fallback where appropriate.
- Sim/session fallback values when live pace cannot yet be trusted.

## Internal state
### Recent pace windows
- Recent accepted clean laps for live pace.
- Last-5 / rolling-average style windows.
- Overall leader rolling pace: last 3 valid samples from the car that is overall P1 at each sample point.

### Stable projection state
- Current stable projection lap time.
- Current stable source label.
- Last logged source/value so source changes can be debounced and explained.

### Confidence state
- Pace confidence from accepted sample count and quality.
- Combined/overall confidence signals published for dashboards and runtime consumers.

## Calculation blocks (high level)
### 1) Pace lap acceptance
Recent lap times are accepted only when they look representative.
Common reject paths include:
- race warmup / earliest laps,
- pit laps and first lap after pit exit,
- off-track / incident-latched laps,
- impossible or grossly outlying lap times.

### 2) Rolling pace maintenance
Accepted laps update the runtime clean-lap windows.
Leader-lap timing is maintained separately so the plugin can use it as context without letting it silently replace the player-focused live pace path.
For timed-race projection, Leader Lap authority means **overall race-leading pace**, not player-class leader pace:
- identity resolves current overall P1 using the same semantics as finish timing (`CarIdxPosition == 1 && CarIdxClassPosition == 1`, then `CarIdxPosition == 1`, requiring an in-world car),
- use the matched result for a player leading overall and current overall P1 `CarIdxLastLapTime` for other leaders, validated by absolute plausibility only (`>20s`/`<900s`, finite/positive) with no player-pace comparison floor,
- the rolling window keeps the last 3 valid overall-P1 samples and is not tied to one `CarIdx`, so overall-leader changes do not clear the window by themselves,
- if the overall-P1 identity/feed is temporarily unavailable after valid samples exist, the previous rolling average may be held through the same completed-player-lap interval for projection continuity,
- once that bounded hold expires without a valid overall P1 returning, leader authority fails closed,
- when the rolling window is empty, current overall P1 `CarIdxBestLapTime` may seed the published leader pace as a low-confidence fallback, but it is not ingested into the rolling window,
- class leader, class best, H2H class session-best, LapRef, and iRacing ExtraProperties are not valid Leader Lap authorities.

Leader Lap observability keeps always-on transition/rate-limited Info for authority loss/fail-closed, hold start, hold expiry, and authority recovery. Routine candidate sampling, accept/use, reject, and low-confidence fallback details are Soft-Debug-gated Info so normal sessions do not spam SimHub logs while retaining focused diagnostics.

### 3) Baseline selection
When enough live pace is not available, the subsystem falls back through guarded baseline choices such as:
- profile average,
- session-PB-style fallback,
- safe default/fallback behavior.

The exact chosen source is published and logged so downstream behavior stays explainable.

### 4) Stable projection selection
The subsystem selects a runtime projection lap time and then stabilizes it so dashes and fuel math do not oscillate constantly.
[STRATEGY 020A guidance](DASH_003_Fuel_Contract.md) uses fresh matching-condition pace at the existing confidence gate. Condition changes retire live authority. For wet profile fallback use learned wet seconds first, otherwise dry seconds × the track WetPaceMultiplier divided by 100 (default 115). Never apply WetFuelMultiplier here. Dry uses dry pace. No estimate is persisted. LIVE retains the eligible planner and telemetry fallbacks. SAVED requires profile pace for time conversion. Direct remaining laps need no conversion.

### 5) Timed-race projection support

Strategy uses the overall P1 delta to forecast whole crossings. The [planner allowance](Fuel_Planner_Tab.md#timed-finish-and-fuel-coverage) measures driving between expiry and the player finish, excluding overlapping stop loss. It may exceed one lap. Runtime projection retains its existing source gates and update cadence.
The resulting projection lap time feeds the Fuel Model’s timed-race math together with:
- session time remaining,
- planner after-zero allowance,
- live after-zero estimate once timer-zero has genuinely been observed.
- PreRace Auto now also consumes this same runtime projection seam (`ProjectionLapTime_Stable`) instead of planner lap-time authority.
- Race-end interpretation should use finish-phase authority exports (`Race.EndPhase*` / `Race.LastLapLikely`) from finish detection ownership; Pace & Projection remains a pace/time projection subsystem and does not own race-finish classification.

Session phase split:
- Before green use the full current race declaration. Do not subtract the practice or formation clock.
- From running, use the [active distance basis](Fuel_Model_Subsystem.md#5-race-distance-projection-input). Only a limiting clock needs conversion to laps.

## Outputs (exports + logs)
### Core exports
Representative outputs include:
- `Pace.StintAvgLapTimeSec`
- `Pace.Last5LapAvgSec`
- `Pace.LeaderAvgLapTimeSec` (overall race-leading rolling/fallback pace)
- `ProjectionLapTime_Stable`
- `ProjectionLapTime_StableSource`
- overall/live pace confidence values used elsewhere in the plugin

### `Fuel.ProjectionLapTime_StableSource` raw token catalogue (code-derived)
The stable-source export is owned by `GetProjectionLapSeconds(...)` and is populated from projection candidate selection + stable deadband/hold behavior.

| Raw token | Assigned where | Condition that produces it | Suggested driver-facing label |
| --- | --- | --- | --- |
| `pace.stint` | GetProjectionLapSeconds | Trusted matching-condition mean with fresh acceptance | LIVE STINT |
| `profile.wetDerived` | GetProfileAvgLapSeconds | Dry profile converted once with wet pace factor | DRY × WET PACE |
| `profile.avg` | `LalaLaunch.cs` (`GetProjectionLapSeconds`) | Live-pace candidate is not eligible and `GetProfileAvgLapSeconds() > 0`. | `PROFILE` |
| `fuelcalc.estimated` | `LalaLaunch.cs` (`GetProjectionLapSeconds`) | Live and profile candidates are unavailable, and `FuelCalculator.EstimatedLapTime` parses to a positive duration. | `PLANNER EST` |
| `telemetry.lastlap` | `LalaLaunch.cs` (`GetProjectionLapSeconds`) | Estimator was not available/valid, and telemetry last-lap time is positive. | `LAST LAP` |
| `fallback.none` | `LalaLaunch.cs` (`GetProjectionLapSeconds`) + reset path | No valid live/profile/estimator candidate exists; also set on reset/initialization. | `NO DATA` |

A missing candidate clears the stable pace. The existing rounding and deadband can hold only within the same source and condition. The live stream used by other displays and persistence is unchanged.

### Dash-facing source text companion export
- `Fuel.ProjectionLapTime_StableSource` remains the canonical diagnostic provenance token.
- `Fuel.ProjectionLapTime_StableSourceText` is a plugin-owned presentation helper for dashboards.
- Mapping contract:
  - `pace.stint` → `LIVE STINT`
  - Legacy `pace.last5` → `LIVE AVG5`
  - `profile.wetDerived` → `DRY × WET PACE`
  - `profile.avg` → `PROFILE`
  - `fuelcalc.estimated` → `PLANNER EST`
  - `telemetry.lastlap` → `LAST LAP`
  - `fallback.none` → `NO DATA`
- Unknown/unmapped non-blank values pass through unchanged; blank/null defensively resolves to `NO DATA`.

See `Docs/Internal/SimHubParameterInventory.md` for the authoritative inventory.

### Logs
Important log families include:
- pace acceptance / rejection summaries,
- baseline selection changes,
- projection source changes,
- after-zero source changes when the runtime moves from planner to live behavior.

## Dependencies / ordering assumptions
- Lap detection must complete before pace windows are updated.
- Pace / projection must settle before Fuel Model consumes the result for fuel-to-end and pit-window math.
- Strategy can display runtime pace context, but it remains a separate human-owned planner.

## Reset rules
Pace and projection state resets on:
- session identity changes,
- combo changes,
- broader fuel/runtime resets that must prevent stale live pace from leaking into a new session.

Runtime-health handling is now expected to prefer targeted fuel/live-snapshot recovery first, with pace/projection transient re-arm only when dependency ordering requires it.

## Failure modes / safeguards
- **Heavy traffic / compromised laps:** confidence falls and fallback pace may legitimately take over.
- **Dropped overall leader feed:** a missing overall-P1 identity/feed can hold the previous rolling average through the same completed-player-lap interval for projection continuity, then clears/fails closed if no valid overall P1 returns.
- **Short or noisy sessions:** projection may stay profile/fallback driven for longer than the driver expects.
- **Replay timing:** source changes should be verified with logs.

## Test checklist
- Run clean laps and confirm pace confidence rises while the stable source stays sensible.
- Trigger pit/off-track rejection scenarios and confirm the affected laps do not contaminate projection pace.
- Remove/lose leader timing and confirm leader context clears without reviving stale values.
- In timed sessions, confirm planner after-zero is used first and live after-zero can later take over when valid.

## v1 documentation note
Use **Strategy** for the user-facing planning story, but keep **Pace & Projection** as the canonical runtime subsystem that feeds fuel math and stable live race-distance behavior.


## Race End / Finish Lifecycle
Race end/finish contract remains distributed by design: exports are owned by `Docs/Internal/SimHubParameterInventory.md` (`RaceFinish.*`, `Race.EndPhase.*`), observability is owned by `Docs/Internal/SimHubLogMessages.md`, and validated-change history belongs in `Docs/RepoStatus.md` and `Docs/Internal/Development_Changelog.md`. This subsystem references lifecycle behavior but is not the canonical contract owner for those internal finish exports/log tags.
