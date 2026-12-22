# Trace Logging

TASK 010 reviewed main at 57be68e. See the [lifecycle, evidence and proposed completion criteria](../../Internal/Audits/Race_Summaries_010/README.md) for #919.

## Property Snapshot boundary

Developer Tools writes Property Snapshot separately from traces and Summary v2. The [rolling writer](../../Internal/Property_Snapshot_Debug_Workflow.md#rolling-limits-and-recovery) stages the sorted CSV union one row at a time and stops automatic capture on failure. The 8 MiB and 8,192 timestamp limits apply only to rolling snapshots. Settings shows STOPPED on a limit or failure. The existing reset action now archives each rolling file in place. Trace, telemetry, session, learning and pit transitions remain independent. [Fault and replay checks](../../../Tools/Snapshot/README.md)

## Purpose
Trace Logging captures **post-race forensic data** for:
- Fuel usage
- Pace evolution
- Pit phase and completed cycle index
- Strategy validation
- Session summary and per-lap trace exports

It is intentionally low-frequency and human-readable.

This subsystem documents **session summary / per-lap race traces**. Launch trace lifecycle and Standing Start Review file handling are owned by Launch Mode (`Docs/Subsystems/Standing_Start_Assist/Launch_Mode.md`).

---

## Inputs

- Lap crossings
- Fuel deltas
- Pace snapshots
- Pit cycle completion
- Session identity

---

## Internal State

- Static trace path, opened for each append
- Session summary model (v2 schema)
- Session metadata
- Entry and emission latches, last lap and aggregate counters

---

## Logic Blocks

### 1) File Lifecycle
- Require a coherent Race token, car, track, role and pre-start with zero completed laps. Require StartGo or Green without checkered on the first advancing state 4 sample. If state 4 precedes the flag, allow only the next advancing observation within one 60 Hz tick (plus 1 µs for rounding). An unchanged clock cannot extend the window. Checkered, lost continuity or a completed lap precludes confirmation. Capture fuel and clock at the witnessed flag. Never reconstruct the previous sample. A prior race’s completed row cannot qualify a caution restart. Summary requires a present completed-lap value. A shared default zero cannot supply proof. Negative observations remain invalid. Missing start proof, a late join or an interrupted race cannot produce a complete comparison.
- At that green freeze time and measured fuel. Actual recording continues even without a plan or an authoritative distance. Freeze format and length for comparison only when both limit flags are readable, exactly one is true and its length is finite and positive (whole for laps). Both true, both false, missing flags and unsupported lengths mean unknown basis. Never apply a later plan or backfill the start. Copy the matching plan and profile values once. A LIVE plan or deliberately selected MANUAL non-LiveDetect basis must match car, canonical track, format, length (0.01 minute or 0.001 lap tolerance), known tyre condition and a valid Standard result. Require supported expected laps down. Otherwise leave preset and columns 7–15 blank. Never use passive saving results.
- Reserve a new path on the first written lap with exclusive file creation and numeric suffix on collision. Retain incomplete traces. Accept increasing racing laps only. At the #886 driver line include the final lap once even if ordinary lap learning runs later. Missing final trace metrics stay blank.
- Emit one v2 row at that first verified driver line. Ignore repeats and cooldown. The private finish log includes nominal Standard laps when available.

---

### 2) Data Selection
One row per lap crossing:
- Lap number and sampled lap time. In #971, `LapTimeSeconds` is the difference in session seconds between consecutive witnessed player lines. Each requires a single completed-lap increment, an advancing clock and a wrap from 0.95–1.001 to 0–0.05 within 50 ms (three nominal 60 Hz frames, allowing 1 µs for rounding). Allow up to 0.1% pre-line overshoot because Imola reached 1.00033593 immediately before the counter changed. These trace quality limits are independent of countdown sampling.
- The first lap has no preceding measured finish line. Leave its time blank, as well as any interval with an unsupported endpoint. A fresh pair restores timing. Keep the row and the other eight fields. The same rule applies to the final lap before sealing. Official scoring and the upstream last-lap value can update after publication, so this field is not an official classification time. Do not use it to reconstruct pace, fuel or laps down.
- Fuel remaining + stable burn + confidence + laps-remaining estimate
- Pit stop index + pit stop phase
- After-zero usage seconds

---

## Outputs

- Summary file: `SessionSummary.csv` under `Logs/LalaPluginData/LalaSessionSummaries` (runtime passes an empty override). Rows require verified green and driver checkered and include actual race stats and optional planner and profile comparisons in schema version `v2`.
- Per-lap trace files: `SessionTrace_<car>_<track>_<timestamp>.csv` under `.../LalaSessionSummaries/Traces`. Trace rows include `PitStopIndex` and `PitStopPhase` alongside lap/fuel snapshots.
- Summary embedded in trace: AppendSummaryToTrace is unused. Current runtime writes no marker block.

---

## Session summary CSV v2 column map
Column 12 freezes [predicted laps down](../Strategy/Fuel_Planner_Tab.md#expected-laps-down) at green. Column 28 requires a unique in-world overall P1 with the same slot and one completed-lap advance on state 4 → 5. A lap race must also match its prescribed count. An unknown race basis leaves column 28 blank even with an observed leader increment. A known basis can support column 28 without a planner. Subtract the verified player count once. Missing or contradictory observations stay blank. Numeric zero is meaningful, including after-zero seconds. Planned racing distance remains diagnostic because v2 has no column for it.

Columns are emitted in the exact order below (see `SessionSummaryLogger.BuildSummaryHeaderLine`).

1. `SchemaVersion`
2. `RecordedAtUtc`
3. `SessionType`
4. `PresetName`
5. `CarIdentifier`
6. `TrackKey`
7. `Planner_TrackCondition`
8. `Planner_TotalFuelNeeded_L`
9. `Planner_EstDriveTimeAfterTimerZero_Sec`
10. `Planner_EstTimePerStop_Sec`
11. `Planner_RequiredPitStops`
12. `Planner_LapsLappedExpected`
13. `Profile_AvgLapTimeSec`
14. `Profile_FuelAvgPerLap_L`
15. `Profile_BestLapTimeSec`
16. `Actual_LapsCompleted`
17. `Actual_PitStops`
18. `Actual_AfterZeroSeconds`
19. `Actual_TotalTimeSec`
20. `Actual_FuelStart_L`
21. `Actual_FuelAdded_L`
22. `Actual_FuelFinish_L`
23. `Actual_FuelUsed_L`
24. `Actual_AvgFuelPerLap_L_AllLaps`
25. `Actual_AvgLapTimeSec_AllLaps`
26. `Actual_AvgLapTimeSec_ValidLaps`
27. `Actual_AvgFuelPerLap_L_ValidLaps`
28. `Actual_LapsLapped`
29. `Actual_ValidPaceLapCount`
30. `Actual_ValidFuelLapCount`

Column 21 sums [completed uplifts](../Strategy/Fuel_Model_Subsystem.md#actual-fuel-added) in the active Summary. An observed zero and a session with no observed service contribute zero. An interrupted visit, unavailable measurement or still-open box at sealing leaves 21 empty for that row, even after a later known fill. Leave 23 (start + added − finish) and 24 (used / completed laps) empty too. Column 27 uses independent valid-lap evidence. Parse empty numeric fields as unavailable. Capture column 20 only at witnessed green. A seek into running cannot supply a start. Apply the CORE 022 measurement before sealing on the first verified driver finish. The #996 layer shares one nullable stall observation with CORE 022. Apply the box departure before the final trace and Summary seal even when uplift is unknown.

The values above map directly to `SessionSummaryModel` fields, and the `SchemaVersion` value is hard-coded to `v2`.

---

## Reset Rules

- New session identity → new trace + summary context reset.
- Identity, replay mode, role interruption, disconnect, rewind or regressed count invalidates comparison. A witnessed fresh grid and green can start another race with the same key. Caution restarts cannot refresh the plan.

---

## Failure Modes

- Eligible replay runs can write rows. Use a protected test directory and retain the private evidence.
- Missing lap events → partial trace.
- The invocation log precedes file IO. Verify the closed files using the [protected Windows procedure](../../Internal/Audits/Race_Summaries_010/Windows.md).
- **Strategy 019 · #971.** Existing files require the exact 30-column Summary or nine-column trace header in UTF-8 (optional BOM, LF or CRLF) and a trailing newline. A missing Summary can be created. Empty, incompatible or unterminated files are left alone. The writer checks the prefix and last byte under the same handle as the append. It does not audit or repair historical rows.
- Each eligible race owns one reserved trace. If it disappears, its recorded length changes or a write fails, the log marks the trace incomplete once with the affected lap. The remaining trace writes for that race stop. Lap observations, pit counts, fuel and pace accounting and the independent Summary continue. A valid Summary does not certify trace completeness. Compare actual rows and lap numbers.
- The finish consumes one Summary attempt, even if storage rejects it. A failure is logged once for that output. A fresh eligible race starts with a new trace and may attempt its own Summary. No replay of failed writes, changes to prior bytes or automatic repair. A storage failure during append can leave a partial tail. Preserve it for review.

---

## Test Checklist

- Trace opens at the first accepted lap after green.
- One row per lap (with pit stop index/phase fields populated as expected).
- Confirm one row after verified green and checkered. Change the plan after capture and verify column 12 retains the original value.

---

## Pit stop index semantics

Task 018 corrects the meaning of column 17, `Actual_PitStops`, and the trace field `PitStopIndex`. The v2 schema stays at 30 columns and the trace stays at nine. Historical files retain their original values. Earlier builds counted learning dispatches, which could multiply on ordinary laps or omit real stops.

The trace starts at zero. Within the eligible racing epoch, require lane entry and an observed PitEngine `InBox` for the same car. Count once on `LeavingBox` with a confirmed clear stall flag, or at a continuous lane exit if the earlier departure was unavailable. `LeavingBox` alone can reflect track position during a drive-through. A missing stall sample alone cannot complete a stop. After completion, ignore repeated phases until a new lane entry.

The command centre chose physical box visits as the measure. A confirmed visit counts with empty orders, cancelled requests, a penalty only or missing service telemetry. Requested services, stationary time and learning outcomes cannot establish a visit. Ignore drive-throughs, missed boxes without a later valid stop, disputed handovers, interrupted visits, open boxes at the finish and cooldown. A verified box departure before the driver finish counts even if the car is still in pit lane. Process the departure before the finish and final trace callback. Include it in the final total even without another lap sample. No dependency on pace, profile lock, out-lap eligibility or persistence.

## TODO / VERIFY

- TODO/VERIFY: Confirm pre-start and StartGo/Green ordering, flag timing and lap evidence on standing and rolling replays and connected starts.
