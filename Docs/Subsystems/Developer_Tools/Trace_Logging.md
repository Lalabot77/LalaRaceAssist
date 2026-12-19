# Trace Logging

Validated against commit: HEAD
Last updated: 2026-04-09
Branch: work

## Purpose
Trace Logging captures **post-race forensic data** for:
- Fuel usage
- Pace evolution
- Pit loss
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

- Active trace file handle
- Session summary model (v2 schema)
- Session metadata
- Trace validity flags

---

## Logic Blocks

### 1) File Lifecycle
- Require a coherent Race token, car, track, role and pre-start with zero completed laps. The first advancing state 4 sample must carry StartGo or Green without checkered. Read exactly one current race limit. Missing start proof, a late join or an interrupted race cannot produce a complete comparison.
- At that green freeze time, fuel, format and length. Copy the matching plan and profile values once. A LIVE plan or deliberately selected MANUAL non-LiveDetect basis must match car, canonical track, format, length (0.01 minute or 0.001 lap tolerance), known tyre condition and a valid Standard result. Otherwise leave these fields blank. Never use passive saving results.
- Reserve a new path on the first written lap with exclusive file creation and numeric suffix on collision. Retain incomplete traces. Accept increasing racing laps only. At the #886 driver line include the final lap once even if ordinary lap learning runs later. Missing final trace metrics stay blank.
- Emit one v2 row at that first verified driver line. Ignore repeats and cooldown. The private finish log includes nominal Standard laps when available.

---

### 2) Data Selection
One row per lap crossing:
- Lap number + lap time
- Fuel remaining + stable burn + confidence + laps-remaining estimate
- Pit stop index + pit stop phase
- After-zero usage seconds

---

## Outputs

- Summary file: `SessionSummary.csv` under `Logs/LalaPluginData/LalaSessionSummaries` (or configured path). Rows require verified green and driver checkered and include planner, profile, and actual race stats in schema version `v2`.
- Per-lap trace files: `SessionTrace_<car>_<track>_<timestamp>.csv` under `.../LalaSessionSummaries/Traces`. Trace rows include `PitStopIndex` and `PitStopPhase` alongside lap/fuel snapshots.
- Summary embedded in trace: the summary row can be appended inside the trace file between `#[SessionSummary]` markers for later parsing.

---

## Session summary CSV v2 column map
Column 12 freezes [predicted laps down](../Strategy/Fuel_Planner_Tab.md#expected-laps-down) at green. Column 28 requires a unique in-world overall P1 with the same slot and one completed-lap advance on state 4 → 5. A lap race must also match its prescribed count. Subtract the verified player count once. Missing or contradictory observations stay blank. Numeric zero is meaningful, including after-zero seconds. Planned racing distance remains diagnostic because v2 has no column for it.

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

The values above map directly to `SessionSummaryModel` fields, and the `SchemaVersion` value is hard-coded to `v2`.

---

## Reset Rules

- New session identity → new trace + summary context reset.
- Identity, replay mode, role interruption, disconnect, rewind or regressed count invalidates comparison. A witnessed fresh grid and green can start another race with the same key. Caution restarts cannot refresh the plan.

---

## Failure Modes

- Eligible replay runs can write rows. Use a protected test directory and retain the private evidence.
- Missing lap events → partial trace.
- File IO errors → logged.

---

## Test Checklist

- Trace opens at the first accepted lap after green.
- One row per lap (with pit stop index/phase fields populated as expected).
- Confirm one row after verified green and checkered. Change the plan after capture and verify column 12 retains the original value.

---

## Pit stop index semantics

Task 018 corrects the meaning of column 17, `Actual_PitStops`, and the trace field `PitStopIndex`. The v2 schema stays at 30 columns and the trace stays at nine. Historical files retain their original values. Earlier builds counted learning dispatches, which could multiply on ordinary laps or omit real stops.

The trace starts at zero. Increment once when the same car exits a witnessed, serviced pit visit during the eligible race. Process the exit before the driver finish and final trace callback. Completed visits remain counted without a valid pace or out-lap, and regardless of a profile lock, rejected loss or save. The final count includes a verified exit after the most recent trace sample. Ignore open visits at the finish, cooldown, repeated exit calls and interrupted visits. Never reopen a completed race. No claim of service during a driver authority gap.

Only PitEngine InBox samples can establish work. Evidence is a measured fuel gain of at least the existing 0.4 L rise threshold, a fitted dry/wet compound change, a fast repair increment, or a falling positive mandatory/optional repair stream. A witnessed in-progress to complete service with corresponding tyre or tear-off selection clearing can also qualify. Missing flags do not use the planner's four-tyre default. A vanished repair stream, countdown reset to zero alone, penalty dwell, elapsed time, selections alone and transit are insufficient. Several services in one visit count once. Small or poorly sampled services may remain unconfirmed. Verify the status and flag sequences on connected telemetry.

## TODO / VERIFY

- TODO/VERIFY: Confirm pre-start and StartGo/Green ordering, flag timing and lap evidence on standing and rolling replays and connected starts.
