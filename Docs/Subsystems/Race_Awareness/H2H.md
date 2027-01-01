# Head-to-Head (H2H)

> Product name: **Traffic Awareness / Race Awareness**. Technical implementation name: **H2H**. Contract warning: do not rename SimHub exports/actions, persisted settings, dashboard JSON contracts, profile/preset schema fields, or code contracts from documentation wording alone.


[CORE 031A offline qualification and native gates](../../../Tools/H2H031A/README.md)

## Purpose
Head-to-Head is a standalone dash-facing comparison subsystem that publishes two concurrent export families:
- `H2HRace.*` = class race targets ahead/behind
- `H2HTrack.*` = class on-track targets ahead/behind

`H2HRace.*` inherits race-target identity from the Opponents selector seam. Opponents now builds live normal-driver rows from `DriverInfo.Drivers##.*` only; `DriverInfo.CompetingDrivers[*]` rows are not allowed into live Opponents rows and therefore cannot seed H2HRace targets.

LapRef (`LapRef.*`) is a separate offline player-reference subsystem and does not alter H2H contracts or behavior.

The feature provides a flat, explicit contract for Dash Studio consumption with player/ahead/behind lap summaries, direct `LastLapColor` exports, fixed 6-sector state, sector deltas published from the CarSA-owned cache, canonical `#RRGGBB` class colors, and active-segment outputs.

## Ownership and subsystem boundaries
- **H2H owns** family/side publication, selector-driven identity/cosmetic outputs, live-gap values, lap-summary values, active-segment outputs, and presentation of the flat dash contract.
- **Opponents owns only race-target selection** for `H2HRace.*` via current class-ahead / class-behind identity (`Opp.Ahead1` / `Opp.Behind1`).
- **CarSA owns track-target selection** for `H2HTrack.*` via the current ahead/behind slot set, `CarIdx`, and already-resolved cosmetic metadata. H2HTrack also consumes the selected CarSA slot `Gap.TrackSec` as the directional track-loop authority for `LiveGapSec`; H2HRace keeps its independent race-selector/race-gap behavior.
- **CarSA also owns the fixed-6-sector timing cache** for all cars. H2H is now a read-only consumer of that cache through the narrow CarSA accessor seam; H2H no longer owns a target-bound sector stopwatch runtime for published `S1..S6*`.
- H2H does **not** move timing responsibility into Opponents, and selector ownership remains unchanged.

## Sector publication model
H2H sector publication is intentionally simple:
- fixed **6 sectors** sourced from the CarSA-owned per-car cache (not official dynamic sectors)
- **no** live in-segment fill bars
- sector state contract is now purely cache-presence based:
  - `0 = empty`
  - `1 = pending`
  - `2 = valid`
- delta contract:
  - `0` when the target sector is missing/invalid
  - `0` when the player sector is missing/invalid
  - `target.DurationSec - player.DurationSec` only when both sectors are valid
- active segment contract:
  - `0 = unknown / not started`
  - `1..6 = current active segment`

## Target behavior

A default selector has no selection, even though its integer field is zero. Both families require explicit owner selection, a colour and car number forming an identity key, a non-self index and usable player and target lap progress. Either participant can occupy index zero. Names and positive user IDs improve presentation but cannot establish selection by themselves.

### H2HTrack
- Use the nearest valid, on-track, non-held CarSA slot matching the existing normalized player colour filter. An incomplete selected identity withdraws that side. This physical filter makes no assertion about native race membership.
- Invalid CarSA output or an absent or out-of-world player surface withdraws Track selection. CarSA may keep its own blink cosmetics independently.
- CarSA may retain resolved slot cosmetics while the current driver row disappears or changes. Verify the player number and colour at the current player index and match the selected slot key against current DriverInfo at that exact index. A missing or conflicting row withdraws the side. Publish the current name on a match. This uses the existing CarSA identity reader without another search by car number, inferred membership or changes to the physical slots.
- The selected slot supplies the magnitude of `Gap.TrackSec`. Missing directional evidence leaves the gap unavailable. DASH should show a dash for an unavailable gap and genuine zero for a measured zero. Guard time conversion even on hidden items. Native rendering remains open under [#1071](https://github.com/Lalabot77/LalaRaceAssist/issues/1071).

### H2HRace
- Take the index, identity and effective rank together from the current `Opp.Ahead1` or `Opp.Behind1`. Never rebind by nearby car number or reuse a previous side's index, name or rank.
- Opponents can explicitly retain an identity during a brief telemetry loss. Only a complete held identity with `IsValid=false` and `CarIdx=-1` can keep cosmetics while player context remains usable. The hold has no live position, timing or comparison. Expiry clears the side.
- Race keeps the existing lap-progress gap calculation and lap scale. Unresolved membership can withdraw Race while an independent physical Track selection remains available.

### Withdrawal and comparison
Loss of evidence clears the affected row on that update. `Valid=false`, `CarIdx=-1`, blank identity (except the hold above), rank zero, white lap colour, cleared lap, pace, segment and sector outputs, and an unavailable gap replace the previous values. Player PB and LapRef remain independent. A different index, key or user ID starts fresh H2H lap timing. CarSA still owns the current per-index timing and sector cache.

Disconnect and session reset clear H2H. A player change or backwards session clock discards H2H history before reading the new sample. An invalid clock prevents live comparison. A forward jump alone does not identify a seek.

An empty row alone cannot establish first or last place. Confirm a boundary from complete independent order evidence. If a consumer needs a reason code for absence versus unresolved selection, that requires separately approved owner evidence and an export.

## Numeric semantics
- `PositionInClass = 0` when unavailable.
- `LiveGapSec` remains a double. Both families publish `NaN` for an unavailable gap, including a cleared row. Display only a finite value on a valid side. Zero is a valid measured gap. `Valid` alone cannot establish gap availability.
- Check positive last laps on both sides before comparing pace. A cleared delta and a genuine tie can both be zero. Use sector states and both participants' timing evidence for sector comparisons.
- `H2HTrack.Ahead/Behind.LiveGapSec` preserves the existing positive display convention by publishing `abs(selected CarSA Gap.TrackSec)`. This remains the direct directional TrackSec baseline in this phase: `Car.*.Gap.RelativeSec` retains its visual/proximity contract, while `Car.Ahead01P/Behind01P.Gap.Sec` now reconcile checkpoint precision onto TrackSec's direction/lap branch without changing H2HTrack consumption.
- Published `PositionInClass` for `H2HRace.*` and `H2HTrack.*` now includes both target rows and `Player.*` rows, and follows effective/live race-order semantics when available (RaceProgress-first context from Opponents), with local selector/native fallback only when effective context is unavailable.
- `LiveDeltaToBestSec = 0` when insufficient data exists.
- Sector delta values reset to `0` whenever their sector state is not `valid`.
- Sector publication is **not bind-aware** after the cache switchover. H2H does not rebuild rows from target-bound stopwatch completions and does not carry a special lap-wrap sector-6 timing path; sector 6 simply publishes whenever CarSA records the `50→0` completion into cache.
- `LastLapColor` uses direct dash-ready `#RRGGBB` outputs: white `#FFFFFF` for a normal last lap, lime `#00FF00` when the corresponding published last lap is also that participant's valid PB, and magenta `#FF00FF` when that valid PB also matches the same-class session-best; session-best overrides PB, and invalid faster raw last laps do not trigger PB/session-best coloring. Native class-state authority is shared from Opponents: filtered DriverInfo rows carry numeric `CarClassID`, and the observed distinct positive ID count must agree with positive `WeekendInfo.NumCarClasses` for SingleClass/MultiClass resolution. Unresolved roster/class identity leaves the session-best value at `0`; `HasMultipleClassOpponents`, class names, and colours do not determine native membership. A valid resolved League Class cohort keeps its existing precedence. This same class-best holder seam also feeds plugin-owned `ClassBest.*` exports in `LalaLaunch.cs`.
- `Valid` is true only when a side has a resolved live target and usable H2H timing context.
- H2H fails closed at the target update seam when a resolved ahead/behind target `CarIdx` equals the current `PlayerCarIdx`; the target row resets instead of publishing the player as their own H2HTrack or H2HRace opponent.

## Export contract summary
Car Tracking Probe CSV diagnostics can copy current `H2HTrack.Ahead/Behind` and `H2HRace.Ahead/Behind` validity, `CarIdx`, and live-gap values into a debug CSV row for correlation only. This read-only observation does not change H2H race selectors, H2H track selectors, live-gap computation, sector state, or dashboard export names.

Both `H2HRace.*` and `H2HTrack.*` expose the same flat shape:
- family-level field: `ClassSessionBestLapSec`
- `Ahead.*` / `Behind.*` identity fields: `Valid`, `CarIdx`, `IdentityKey`, `Name`, `CarNumber`, `ClassColor`, `PositionInClass`
- `Player.*`, `Ahead.*`, `Behind.*` lap-summary fields: `LastLapSec`, `BestLapSec`, `LastLapDeltaToBestSec`, `LiveDeltaToBestSec`, `LastLapColor`, `ActiveSegment`, `LapRef`
- `Player.*` identity/context field: `PositionInClass` (effective/live race-order context when available)
- `Ahead.*` / `Behind.*` comparison fields: `LastLapDeltaToPlayerSec`, `LiveGapSec`
- `Ahead.S1..S6DeltaSec`, `Ahead.S1..S6State`
- `Behind.S1..S6DeltaSec`, `Behind.S1..S6State`

## Update flow
- `LalaLaunch.cs` reads the existing raw telemetry/session-info inputs and builds race/track selector snapshots.
- `CarSAEngine` maintains the per-car fixed-6-sector cache derived from the existing 60-checkpoint progression and exposes it via `TryGetFixedSectorCacheSnapshot`.
- The standalone `H2HEngine` updates both families every tick.
- `H2HEngine` now reads the player/target cache snapshots from CarSA and derives `S1..S6State` / `S1..S6DeltaSec` directly from those snapshots.
- `AttachCore` publishes the flat `H2HRace.*` and `H2HTrack.*` exports for dash use.

## Runtime timing notes
- H2H does not synthesize a lap-start timestamp from the current tick when a participant is first observed or rebound mid-lap; live-delta context remains incomplete until a real lap boundary is seen.
- H2H still keeps lightweight participant context for `ActiveSegment`, `LapRef`, `LiveGapSec`, `LiveDeltaToBestSec`, and lap-summary publication; for H2HTrack only, the live-gap value is supplied by the selected CarSA slot directional `Gap.TrackSec` override when finite.
- H2H no longer owns target-bound sector completion timing, bind-aware row rebuild mechanics, or sector-6 lap-wrap carryover. Those published sector outputs are now entirely driven by the CarSA cache.
- `ClassColor` / `ClassColorHex` are published as dash-ready `#RRGGBB` on H2H exports.
- `H2HTrack.*` keeps CarSA-owned physical target selection, while League-aware class presentation and effective-cohort semantics are documented canonically in `Docs/Subsystems/Race_Awareness/League_Class_System.md`; disabled/unresolved paths remain native fallback.
- `H2HTrack.*` selected-target class presentation now passes through selected-slot `UserID` identity when available, enabling CSV-first League Class color resolution parity with CarSA/H2HRace; suffix fallback remains secondary when CSV is unavailable and mode permits it.

- 2026-04-30 Phase 1 League Race Class infrastructure: no H2HRace/H2HTrack selector behavior changes yet; H2HTrack remains CarSA-native selection.
- 2026-05-03 League Race Phase 3:
  - `H2HRace.*` target identity can now change in enabled+valid League Class mode because its selector seam (`Opp.Ahead1` / `Opp.Behind1`) is now effective-class-cohort aware in Opponents;
  - `H2HTrack.*` selection remains unchanged and CarSA-native;
  - H2H lap/sector/delta calculation ownership and behavior remain unchanged.

- 2026-05-04 League Race Final Behaviour phase: `H2HTrack.*` remains unchanged and CarSA-owned; no H2H sector/delta behavior changes.


## Log hygiene note
- Native class-best unresolved diagnostics remain transition-latched Info. Obsolete legacy ExtraProperties fallback-removal warnings are not emitted; missing native authority is represented by the current unresolved-reason diagnostics instead.
