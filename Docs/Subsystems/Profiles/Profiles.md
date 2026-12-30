# Profiles and Personal Bests

## Telemetry selection and learning

[Observed identity](../../Internal/Architecture_Guardrails.md#functional-telemetry-parity) selects an existing car and track without invoking creation. A missing car uses detached defaults. A missing LIVE track can use a working row outside the catalogue. Recheck the same combo when a connected driver qualifies, including after Go to Grid. Explicit zero IDs do not bar qualified connected learning by car and track.

SimHub Replay and simulator playback cannot automatically create or learn into the catalogue. Apply this before changing records, since shutdown or a later user save can serialize the collection. PB, condition statistics, service rates, pit loss, shifts and gear hints follow this rule. Explicit editor commands remain owner actions. No migration or automatic deletion of earlier Lime Rock records.

## Racing DEV scoring

[CORE 030D](../../Internal/Racing_DEV_030D.md#scoring) associates a completed player lap with scoring before a new average or PB update. Freeze the profile at the line. Require learning permission through resolution on that same profile. Accept split evidence only from a coherent line capture with six positive durations agreeing with the score within rounding tolerance. Discard unproved splits. Earlier averages can still seed a plan and an equal PB may leave existing splits untouched. Never infer a repair from the sample count. No existing data is migrated.

## Racing DEV average pace

Dry and wet average editors commit on focus loss. The numeric milliseconds remain authoritative. A blank, incomplete, invalid or out-of-range edit preserves the prior value and timestamp. A changed valid entry (20–900 seconds) marks that condition Manual. The planner also bounds manual saves. Explicit relearning and locks retain their existing meanings. No migration, inferred times or backfill. See [qualification](../../Internal/Racing_DEV_030A.md#verification).

A team observer does not create or automatically select a driver car/track profile. Engineer can read matching stored assumptions without changing the selection.

> Product name: **Profiles**. Technical implementation name: **Profiles and stored PB/profile data**. Contract warning: do not rename SimHub exports/actions, persisted settings, dashboard JSON contracts, profile/preset schema fields, or code contracts from documentation wording alone.


Validated against commit: HEAD
Last updated: 2026-12-14
Branch: main

## Purpose
Profiles provide **persistent baselines** for saved setup data; personal-best/reference values are stored profile data for:
- Fuel per lap (dry/wet)
- Lap time (dry/wet)
- Pit lane loss per track
- PB fixed-sector data (dry/wet, optional S1..S6 ms fields)
- Condition lock flags and condition multipliers
- Optional per-car base tank capacity
- Per-car NEC refuel-rate percentage factor (`NecRefuelRatePercent`, default 100%, clamped to 20–120%) used only when Strategy selects NEC pit service regulations

They seed live models but never override confirmed live data when locks are enabled.

---

## Editing a profile

The profile Settings tab sizes the Tyre Time field to show long learned values (42–160 device-independent units). The existing numeric binding, focus-loss update and lock still govern edits. Changing the selected car retains in-memory edits. A normal host shutdown can persist them even without another Save All Changes.

## Inputs
- Car ID + track identity
- Session results and valid lap samples
- Fuel windows and pace windows
- User edits and lock/relearn actions

---

## Storage & schema
- Profiles save to `PluginsData/Common/LalaPlugin/CarProfiles.json` using the schema-v2 wrapper `CarProfilesStore` (with `SchemaVersion = 2`).
- Legacy `LalaLaunch_CarProfiles.json` is migrated on load if the new file is missing.
- Track stats are serialized via opt-in fields only, so UI text helpers are not persisted.

---

## Internal State
- Per-car profile settings (launch, fuel, dash, pit entry defaults, pit service baselines such as refuel rate / tyre time / base tank / NEC refuel-rate factor).
- Per-track stats (dry/wet fuel windows, avg lap times, PBs, pit loss, lock flags).
- Per-track PB sectors: `BestLapSector1..6DryMs` and `BestLapSector1..6WetMs` are optional and only populated when real fixed-sector data exists.
- Condition-specific “last updated” metadata for PB, avg lap time, and fuel burn.
- Track keys normalized to lowercase to avoid duplicates.

---

## Logic Blocks

### 1) Profile Loading
On session start:
- Matching profile is loaded and applied to live session state.
- Track keys are canonicalized (trimmed + lowercase) to ensure lookups are stable.
- Invalid base tank values (NaN/∞/≤0) are cleared on load.

---

### 2) Live persistence (fuel + pace)
When enough valid samples exist:
- **Fuel burn**: min/avg/max fuel-per-lap and sample counts persist per condition (dry/wet) unless the condition is locked.
- **Avg lap time** uses at least two accepted laps from the same condition. Condition locks protect stored averages. Strategy Save All can save intentional entries independently, never an automatic estimate or carried fuel.
- **Wet vs Dry Avg Deltas** includes Wet Fuel Multiplier (%) and Wet Pace Multiplier (%). TrackStats stores WetPaceMultiplier in whole percentage points from 100 to 200. Missing or malformed data defaults to 115. Invalid edits retain the last setting. New tracks can inherit the template and profile copies include both factors. No automatic learning changes either setting. Existing condition averages remain valid without sample metadata.
- Each update stamps condition-specific “last updated” metadata for the UI (separate dry vs wet timestamps/sources).

---

### 3) PB Capture
PB laps are captured when:
- Lap is valid.
- Lap improves the stored PB for the active condition.
- Session context allows PB capture.
- PB values are telemetry-owned in Profiles; the PB display is read-only in the Profiles workflow (no manual PB editing path).

Authoritative write seam:
- PB persistence now runs directly on the accepted validated-lap gate in `UpdateLiveFuelCalcs`, using the same authoritative lap-time handoff used for LapRef validated capture (`CarIdxLastLapTime` freshness-guarded against the accepted-lap candidate).
- The periodic native best-lap event remains a readback refresh seam for downstream consumers, but no longer owns PB write timing.

PB metadata (source + timestamp) is stored separately for dry and wet laps. The **active condition** (dry vs wet) is driven by live wet-mode detection (tyre compound), so PB capture always aligns to the current surface mode.
PB write gating treats `0`/non-positive cleared PB values as unavailable (same as `null`) so first valid relearn lap after a clear can persist.
When periodic best-lap polling cannot validate the event against the current accepted lap, condition-only PB readback falls back to current live wet mode (instead of stale accepted-lap wet latch) so downstream PB seconds stay aligned with actual active surface mode.
[Racing DEV 030F](../../Internal/Racing_DEV_030F.md) retires the old fixed sectors for that condition when the PB changes. Only the same validated crossing can supply a replacement set. Require six positive splits and a matching total after rounding (within 3 ms for integer milliseconds). A better time alone stays valid with no splits. Equal results leave the existing PB untouched. Strategy displays the selected PB and cannot write its rounded or fallback display value back to the profile.

Loading preserves historical fields and provenance. A partial or inconsistent set cannot supply a complete sector indicator or LapRef comparison. Arithmetic agreement alone cannot prove the origin of an old file. No historical repair runs on load.

---

### 4) Condition locks

The car's **Refuel Rate** lock is independent of condition locks. Learn in practice, compare saved consumption and fill rate against representative runs, then lock each. [Fuel Model](../Strategy/Fuel_Model_Subsystem.md#driver-refuel-rate-learning) qualifies at most one opportunity per visit, including replay. A locked finite rate in (0, 10] L/s wins. An unusable locked rate permits first fill on a qualified connected visit. A failed write can populate memory only, so confirm persistence on restart. Locks must never decide how many litres were delivered.
- `DryConditionsLocked` / `WetConditionsLocked` prevent automatic telemetry persistence for that condition.
- Locks persist immediately on toggle.
- Pit loss locking uses a separate `PitLaneLossLocked` flag and stores a blocked candidate record when auto-updates are rejected.
- The `TrackLearning.Condition.Locked` export maps to the active condition lock (`DryConditionsLocked` when dry, `WetConditionsLocked` when wet) and therefore gates both condition avg-lap and fuel persistence.

---

### 5) Relearn actions
Profiles UI exposes buttons to reset and relearn track data:
- **Relearn Pit Data**: clears pit loss values/metadata and resets track markers for that track before saving.
- **Relearn Dry/Wet Conditions**: clears PB, avg lap time, and fuel stats for the chosen condition, unlocks the condition, and saves.
- **Clear PB Data** (per dry/wet block): clears only that condition PB lap + PB sectors (`S1..S6`) and PB updated metadata, then immediately clears the visible PB text in-place in the editor via property-change refresh.

---

## Outputs
- Profile lap time (dry/wet)
- Profile fuel per lap (dry/wet min/avg/max)
- PB lap time (dry/wet)
- PB fixed sectors (dry/wet, optional)
- Track condition locks + pit-loss lock
- Per-condition “last updated” display strings used in the Profiles UI
- Base tank capacity (`BaseTankLitres`) used to clamp max-fuel overrides in Profile planning mode.
- NEC refuel-rate factor (`NecRefuelRatePercent`) used by the shared pit service-time model only when the Strategy-selected regulation is NEC; normal `RefuelRate` remains the baseline.

---

## Reset Rules
- Profiles persist across sessions.
- Live seeds reset on session identity change (but profile baselines remain).

---

## Failure Modes
- Bad samples → rejected by bounds.
- Profile drift → mitigated by averaging.
- PB overwrite errors → logged and rejected.
- Locked condition prevents telemetry updates; ensure the correct track is selected before toggling.

---

## Test Checklist
- Profile loads on session start and auto-selects the active car/track.
- PB captured on valid improvement (dry and wet).
- PB text is visible but non-editable in Profiles UI (dry and wet).
- Fuel and avg lap updates persist after sample thresholds are met.
- Relearn buttons clear the intended fields and reset locks/track markers.

## CarProfiles.json recovery

Legacy arrays and schema 2 wrappers with an explicit Profiles array remain supported. A valid empty list still seeds Default Settings. A failed read retains the last collection or a session-only baseline. Save All, learned refuel and shift data, edits and shutdown cannot write it back. Restoring the file discards session-only changes.

If the log reports protection, stop SimHub and preserve the primary and all side files. Repair access or restore a verified copy, then restart. Never edit during a save. A new file requires confirmed absence. A changed or unreadable file, unsupported shape or version, or failed write blocks further saves. Each changed save validates a flushed stage and compares the original bytes before replacement. The reserved .previous.bak holds the displaced version. Inspect any leftover stages separately. There is no automatic restore.

The Profiles warning means edits and learned values can still affect this session. Record any changes you want to reapply before stopping. After a validated restart check the warning has cleared and re-enter those edits. Strategy keeps its modified indicator and shows **Planner data unsaved** if Save All to Profile fails.

The public SaveProfiles callback remains a void action. Consumers reporting success use TrySaveProfiles, which checks target membership and returns true only for a confirmed matching file or completed save. Protected, failed and queued reentrant requests return false. Active and shift edit flags stay dirty on failure. A learned value can still feed live calculations without a save pulse or saved log. Existing lock and sampling rules apply.
