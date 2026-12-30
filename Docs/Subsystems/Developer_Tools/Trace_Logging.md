# Trace Logging

[CORE 030D](../../Internal/Racing_DEV_030D.md#scoring) · Join lap summaries by session, generation and completed lap. The line fixes the fuel measurement and interval eligibility. Diagnostic publication can follow scoring. A missing score leaves the lap time blank in the trace. A retired pending lap may have no summary. Compare against PER LAP and raw scoring independently. Repeated lap times alone do not identify duplicates.

TASK 010 reviewed main at 57be68e. See the [lifecycle, evidence and proposed completion criteria](../../Internal/Audits/Race_Summaries_010/README.md) for #919.

## Property Snapshot boundary

Developer Tools writes Property Snapshot separately from traces and Summary v2. The [rolling writer](../../Internal/Property_Snapshot_Debug_Workflow.md#rolling-limits-and-recovery) stages the sorted CSV union one row at a time and stops automatic capture on failure. The 8 MiB and 8,192 timestamp limits apply only to rolling snapshots. Settings shows STOPPED on a limit or failure. The existing reset action now archives each rolling file in place. Trace, telemetry, session, learning and pit transitions remain independent. [Fault and replay checks](../../../Tools/Snapshot/README.md)

## Purpose
Trace Logging captures **post-race forensic data** for:
- Fuel usage
- Pace evolution
- Pit phase and completed physical box count
- Strategy validation
- Session summary and per-lap trace exports

It is intentionally low-frequency and human-readable.

This subsystem documents **session summary / per-lap race traces**. Launch trace lifecycle and Standing Start Review file handling are owned by Launch Mode (`Docs/Subsystems/Standing_Start_Assist/Launch_Mode.md`).

---

## Inputs

- Lap crossings
- Fuel deltas
- Pace snapshots
- Witnessed lane entry, confirmed InBox and departure
- Session identity

---

## Internal State

- Static trace path, opened for each append
- Session summary model (v2 schema)
- Session metadata
- Green and finish latches, last lap, aggregate counters and optional pending terminal row

---

## Logic Blocks

### 1) File lifecycle in Racing DEV

[CORE 030F and #919](../../Internal/Racing_DEV_030F.md) supersede the entry latch reviewed in TASK 010.

1. Observe a pre-start with the same race identity, car, track and host mode. Require a qualified driver and advancing clock at the first state 4 sample on zero completed laps. Accept StartGo or Green there or within one adjacent 60 Hz sample. A rolling pre-line counter of −1 maps to zero for this check. Checkered vetoes green. The flag-bearing sample fixes start time and measured fuel. A late join or caution restart cannot manufacture a start.
2. Freeze the matching planner comparison, if available. Identity, basis, race length, tyre condition, planning mode and base result must agree. A missing or ambiguous basis, unrelated preset or absent comparison leaves the actual race eligible with comparison fields blank.
3. Reserve an exclusive trace on first write. Accept only increasing completed-lap numbers for this race. Keep the crossing quantities while the established scoring owner matches a time. An invalid score leaves the time blank.
4. On the existing verified driver verdict, freeze observed time, completed laps, measured level, additions, completed box count and valid sample aggregates. Leader finish alone cannot seal the row. Try the terminal trace before the single Summary append. Allow only the matching score within the existing three-second publication window. Expiry, changed epoch or retirement preserves a confirmed line with no guessed time. No late sample changes the totals.
5. Replay can write diagnostic CSVs. Use isolated storage for qualification. This grants no profile write, command or recovery permission.

---

### 2) Data Selection
Each ordinary row carries the following evidence.
- Lap number + lap time
- Fuel remaining + stable burn + confidence + laps-remaining estimate
- Pit stop index + pit stop phase
- After-zero usage seconds

The terminal row carries a zero remaining distance. Leave unobserved burn, confidence, phase and usage fields empty. PER LAP capture is independent of trace eligibility and can precede the settled score.

---

## Outputs

- Summary file: `SessionSummary.csv` under `Logs/LalaPluginData/LalaSessionSummaries` (runtime passes an empty override). A witnessed green and verified driver finish produce one `v2` row with actuals and optional comparison fields.
- Per-lap trace files: `SessionTrace_<car>_<track>_<timestamp>.csv` under `.../LalaSessionSummaries/Traces`. Trace rows include `PitStopIndex` and `PitStopPhase` alongside lap/fuel snapshots.
- Summary embedded in trace: AppendSummaryToTrace is unused. Current runtime writes no marker block.

---

## Session summary CSV v2 column map
Column 12 freezes the [base forecast](../Strategy/Fuel_Planner_Tab.md#expected-laps-down) at eligible green. Same lap is `0`. An unavailable estimate is blank. Column 28 requires a unique overall leader with an observed one-lap advance at the finish transition. A declared lap target can settle later while the same leader remains continuously identifiable and advances to that target before the driver finishes. Timed finishes require the edge itself. Leave an unsupported or negative difference blank.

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

Column 21 sums [completed uplifts](../Strategy/Fuel_Model_Subsystem.md#actual-fuel-added) in the active Summary. An observed zero and a session with no observed service contribute zero. An interrupted visit, unavailable measurement or still-open box at sealing leaves 21 empty for that row, even after a later known fill. Leave 23 (start + added − finish) and 24 (used / completed laps) empty too. Column 27 uses independent valid-lap evidence. Parse empty numeric fields as unavailable. Missing start or terminal fuel and negative mass balances also withhold consumption. Column 18 requires an observed zero instant. A measured zero remains numeric.

The values above map directly to `SessionSummaryModel` fields, and the `SchemaVersion` value is hard-coded to `v2`.

---

## Reset Rules

A new accepted green resets totals, comparison and trace identity. Identity loss, clock reversal or a retired observation discards incomplete race state. A confirmed pending finish flushes before retirement. A repeated low-level start with the same active key cannot reopen a result. Previously written partial traces stay available.

## Failure modes

- The v2 schema omits mode and session key. Keep recording identity and mode beside each qualification run.
- A trace append failure stops that trace. Existing files need compatible headers and a terminated last row. The runtime checks the length of its active trace and avoids silent recreation. Inspect the actual CSVs and failure logs, since an invocation log alone does not establish a successful append.
- A forced host exit before settlement may lose a pending result. There is no retry or recovery write.

## Test checklist

Use [the offline checks and subsequent native plan](../../Internal/Racing_DEV_030F.md#verification). Compare entry and green separately. Parse columns 12 and 16–30, independent valid counts and the final trace. Exercise duplicate callbacks and a second race with the same temporary key.

## Pit stop index semantics

`PitStopIndex` begins at zero. A continuous entry, confirmed InBox and explicit departure or continuous lane exit add one, including a stationary penalty without service. A drive-through, apparent stall spawn, lost visit or cooldown adds none. `Actual_PitStops` includes a completed departure even when the last sampled index preceded it. Service quantity, pit loss, forecast stops and prescribed plan counts have independent owners.
