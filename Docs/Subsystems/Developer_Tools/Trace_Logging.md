# Trace Logging

[CORE 030D](../../Internal/Racing_DEV_030D.md#scoring) · Join lap summaries by session, generation and completed lap. The line fixes the fuel measurement and interval eligibility. Diagnostic publication can follow scoring. A missing score leaves the lap time blank in the trace. A retired pending lap may have no summary. Compare against PER LAP and raw scoring independently. Repeated lap times alone do not identify duplicates.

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
- Race entry (including startup in Race) sets GreenSeen before confirmed green. The runtime selects a path when identity permits. The first actual append creates the file.
- Matching increasing lap callbacks append until emission. A missing path skips output. An existing path can persist across races.
- A matching driver checkered callback computes totals and calls the writer. The logger requires GreenSeen and CheckeredSeen. Timing runs before ordinary lap processing, so a later final crossing can be missing.
- No Summary-specific replay exclusion was found at these callbacks or in the writer. Treat replay as capable of writing and isolate test storage.

---

### 2) Data Selection
One row per lap crossing:
- Lap number + lap time
- Fuel remaining + stable burn + confidence + laps-remaining estimate
- Pit stop index + pit stop phase
- After-zero usage seconds

---

## Outputs

- Summary file: `SessionSummary.csv` under `Logs/LalaPluginData/LalaSessionSummaries` (runtime passes an empty override). Rows require the Race-entry latch and checkered and include planner, profile, and actual race stats in schema version `v2`.
- Per-lap trace files: `SessionTrace_<car>_<track>_<timestamp>.csv` under `.../LalaSessionSummaries/Traces`. Trace rows include `PitStopIndex` and `PitStopPhase` alongside lap/fuel snapshots.
- Summary embedded in trace: AppendSummaryToTrace is unused. Current runtime writes no marker block.

---

## Session summary CSV v2 column map
Column 12 copies the [final base forecast for either race format](../Strategy/Fuel_Planner_Tab.md#expected-laps-down) at Race entry. A valid same-lap prediction writes `0`. Invalid or absent predictions leave the field empty. Repeated starts for the same active key and subsequent recalculations leave this copy intact. Capture can precede green. [#919](https://github.com/Lalabot77/LalaRaceAssist/issues/919) covers timing, eligibility and the separate unpopulated `Actual_LapsLapped` field.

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

Column 21 sums [completed uplifts](../Strategy/Fuel_Model_Subsystem.md#actual-fuel-added) in the active Summary. An observed zero and a session with no observed service contribute zero. An interrupted visit, unavailable measurement or still-open box at sealing leaves 21 empty for that row, even after a later known fill. Leave 23 (start + added − finish) and 24 (used / completed laps) empty too. Column 27 uses independent valid-lap evidence. Parse empty numeric fields as unavailable. The existing Race-entry snapshot and stop-index sources can still give misleading start, burn or count values after a seek.

The values above map directly to `SessionSummaryModel` fields, and the `SchemaVersion` value is hard-coded to `v2`.

---

## Reset Rules

A new accepted start replaces totals and snapshots. Same-key starts before emission may repair blank identity. After emission the same key can reopen. A token-only change does not guarantee a start. Session exit does not discard incomplete traces.

## Failure Modes

- GameData.IsReplay is stored on the model and absent from v2. Other feature replay policies do not guarantee suppression here.
- Missed callbacks leave partial traces. A retained filename can mix races.
- The invocation log precedes file IO. Existing headers are not validated and append errors can propagate.

## Test Checklist

Use the [protected Windows procedure](../../Internal/Audits/Race_Summaries_010/Windows.md). Compare entry and green separately. Parse actual files for one completed result, column 12 retention, independent counts and missing or mixed laps.

## Pit stop index semantics

The external index starts at 0 and increments on a distinct saved lap when PitLite supplies a completed candidate. The first completed cycle is 1. Actual_PitStops takes the largest sampled index, otherwise the current finish caller supplies null. A pending cycle may be absent.
