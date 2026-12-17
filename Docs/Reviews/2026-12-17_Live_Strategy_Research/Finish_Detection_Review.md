# Clock, first crossing and records · #887, #886, #919

## What the baseline does

Source anchors in LalaLaunch.cs unless stated. Historical evidence comes from [14 December review](../../Internal/Overnight_Review_2026-12-14.md) defect register and issues, with no new replay. Git pickaxe locates the driver assignment in b1949eb and last-lap predicate in e6e6f74. Preserve #707 snapshot lifetime (751c538), #721 reset/capture handling (12d967c), #814 suppression (13944cf), #844 per-car flag protection (461a63d, related #835/#608) and 4f9d5bd League denominator corrections.

```mermaid
sequenceDiagram
  participant H as Host
  participant F as UpdateFinishTiming
  participant S as SessionSummaryRuntime
  participant D as RaceFinish snapshots
  H->>F: frame, token, state, clock and completed count
  F->>F: identity, zero edge, EndPhase, leader and checkered
  opt session ended before driver
    F->>F: current time can consume one-shot result log
  end
  opt authorised lap increment with checkered
    F->>S: driver time, fuel, lap and token
    S->>S: key and emitted guard, append if eligible
  end
  H->>D: class then player capture with separate evidence
  H->>S: later fuel tick may submit last lap after emission
```

1. Frame reads SessionTime (0 on failure) and Telemetry.SessionTimeRemain (NaN on missing/conversion failure, SafeReadDouble 21285), completed count, SessionID and SubSessionID (12035–12165). A numeric −1 survives conversion. The code does not establish which upstream producer emitted it or for how long. A later H read can differ. UpdateFinishTiming 25448 sees ID and type, Summary uses ID:SubSessionID. Token change invokes ManualRecoveryReset at 12095 **before** timing and clears finish state at 10995. A type change can invoke it again at 13151. This can pre-empt deferred identity handling inside timing.
2. Identity deferral (25463–25524) requires Race, state ≥5 and active class or player snapshot. Pending change cancels on return, otherwise applies when no longer deferred. A real change resets _afterZeroResultLogged separately at 25496 and may call UpdateLiveFuelCalcs immediately in Live Detect, an exception to H. Three non-race ticks have another reset path conditional on active finish signals. An ID/type change may already reset earlier. ResetFinishTimingState (10354) clears zero, timestamps, previous count, phase, leader history and snapshots, **not** that diagnostic latch. Snapshot-only reset when state <4 at 12406 does not itself reset timing. Same-key rewind lacks an explicit monotone-time test here.
3. **Confirmed #887.** Lines 25545–25632 equate non-NaN with timed. With state 4, −1 gives AfterZeroLeaderRunning (2), confidence 3 and LastLapLikely even at 0 laps. Historical Zandvoort true at −1 then false at 1197.3 agrees. Infinity passes the format gate too. Origin independently requires previous >0.5, current ≤0.5 and completed >0. Positive 0.4 can latch early, −1 after a running lap can latch falsely, genuine zero after a gap or in lap one can be missed. Unknown state → phase 0, state 4 otherwise Running (1), 5 LeaderFinished (3) and likely, ≥6 SessionComplete (4) and unlikely. Phase ≥2 gates REFUEL OFF, MFD FUEL LOW and selected caution BASELINE SHORT at 18648. Actual warning loss in that trace is unproven.
4. Per-car flags Crossed/Checkered at 22956–72 and 25663ff use stricter finite nonnegative countdown validity, require state ≥5 when known, else valid zero/origin or completed laps when invalid. Overall flags or lifecycle, class equivalence/wrap, and separate post-zero heuristics 25711–25811 can establish different leaders. **Multiclass ambiguity** at 25812–20. _leaderCheckeredSessionTime records the derived valid class leader transition in multiclass, overall otherwise. A validity drop/return can create another rising edge. Do not score #911 against this as an unconditional overall timestamp. Capture a separate internal first overall observation with provenance, preserve class semantics.
5. **Confirmed #886.** 25826–76 requires Samples, previous count established, greater count and SessionFlagsDetails.IsCheckeredFlag/IsCheckered. No first-event guard, no explicit cooldown cutoff. Every qualifying crossing assigns _driverCheckeredSessionTime, logs and calls Summary. Historical Zandvoort lap 12 +44.2 then +156.0 on the next line shares one origin. Losing Samples resets previous count to −1. Count jumps, delayed flags, same-frame authority loss and late join can also miss the event. A repeat callback is distinct from a duplicate CSV row.
6. ComputeObservedExtraSeconds 25397 returns zero for missing origin or invalid finish and clamps elapsed. This conflates unavailable with genuine zero and measures elapsed including service. MaybeLogAfterZeroResult 25412 consumes its latch at sessionEnded (≥5), substitutes now for nonpositive driver extra and never corrects that result. Historical early versus later driver values were 38.0/44.2, 29.1/39.5, 42.1/50.0 s. Withhold driver result until the crossing. Print unavailable when origin is unknown. Retain measured zero. Do not compare elapsed to planner driving seconds across service without normalising.
7. RaceFinish is parallel. TryCaptureRaceFinishClassSnapshot 10418 accepts finished class or state 6 with current or held identity, relaxed at 6. TryCaptureRaceFinishPlayerSnapshot 10502 accepts 6, trusted indexed flags or class snapshot plus player checkered (also GameData.Flag_Checkered, 12424–54). It remembers observed time pending valid class position outside 6. Active snapshots return early. Position gap advances while pending. Repeated timing writes do not by themselves overwrite these snapshots. A session-complete snapshot is not evidence of the driver's line.

## Proposed lifetime and controls

Use one race epoch under existing lifecycle ownership. Validate format before interpreting countdown. Require finite nonnegative monotonic evidence with anchored expiry, observe exact zero after a valid countdown or corroborated independent expiry. Preserve a proven origin across negative post-zero samples. Record an unknown origin for an unproved late join. Never extrapolate across a seek. Inspect sparse updates skipping zero at 1× before selecting interpolation or tolerance. Keep state and genuine flag precedence, preserve lap-race evidence. LastLapLikely is advisory and must never supply a finish timestamp.

Latch the first supported driver crossing and its count, fuel and elapsed evidence once. Decouple publication and summary eligibility from snapshot display, including position pending. Retain through checkered repeats, cooldown, transient key loss and caution. Require corroborated new race (identity plus phase/start evidence) to rearm, including Race→Race. On rewind quarantine old evidence, start a separate replay segment only on verified restart. A drop in count alone is insufficient. Route reconnect and missing-key cases to uncertainty. Do not treat an entry first observed in cooldown as a finish. Keep the existing flag-only and delayed cases diagnostic until replay establishes edge order. Verify both reset paths above, including no snapshot active, sustained non-race and return to same ID.

[Model](model/lifecycle.py) and [controls](model/test_lifecycle.py) separate predicates from proposed behaviour. The model assumes validated consecutive samples, external epoch and driver-edge proof. It cannot establish flag meaning, unique persistence or correct reset policy on its own. Resolve #887 and #886 before accepting #911 evidence or enabling #912.

## #919 implications

* Race entry or startup in Race invokes OnRaceSessionStart only with Controls (13124–77), irrespective of genuine green. SessionSummaryRuntime.cs 38–124 marks _greenSeen, captures start fuel, time, planner/profile values, LastLapsLappedExpected and possibly trace filename. Same un-emitted key can fill identity only. Pre-grid edits can make it stale. Changed token with unchanged type may leave no new start. Missing IDs can alias as −1:−1. A later key mismatch drops data. Same key after emission can start again on a new callback.
* OnLapCrossed 126–215 filters key, green, emitted and increasing lap number, updates max observed pit index and writes trace. _activeTraceFile is built only when blank or repaired when unknown and has no per-start clearing assignment. Consecutive valid sessions could append to one trace. OnValidPaceLap, OnValidFuelLap and OnFuelAdded are separately gated. Driver checkered precedes H processing so final lap trace and valid aggregates can lag or be omitted. Stop index can also lag. Test ordering independently.
* OnDriverCheckered 217–297 uses lock, emitted and matching key. Stores count, fuel, elapsed, observed extra, max pit index or null argument, actual laps lapped **null**, fuel used start + added − finish. Logger.AppendSummaryRow (SessionSummaryLogger.cs 49–78) requires GreenSeen and CheckeredSeen, writes header on creation then appends, no replay veto there. Caller sets emitted after return. No guarantee of a row for a skipped start, failed I/O or wrong key. No evidence that cooldown duplicated persisted rows or mutated profiles. Diff learning files separately.
* Future review should bind green and first finish to one epoch. Capture eligible matched LIVE or explicitly matching MANUAL snapshot once at real green. Keep valid zero separate from absence. Label incomplete starts, omit unsupported totals, preserve v2 column order. Reconcile absolute overall and player counts at first flag, including fuel additions, settled final lap and visits. Verify real writer in isolated storage with two distinct trace files and parsed rows before changing CSV policy. [Proposed controls](Verification_Report.md) include replay and connected checks. #919 remains analysis-first.

## Additional direct reproduction at 82e5581

The [C# probe](model/probe.py) exercises actual extracted timing methods with synthetic dependencies and calls the unchanged Summary runtime and writer. See [scope and compilation](Verification_Report.md). This strengthens the source findings without asserting any specific host sequence.

|Input order in one fresh process|Actual observation|
|---|---|
|A starts with fuel 30, expected deficit 1, time 0. Same-key start with fuel 28, expected 0 at time 10. Add 4, driver crosses L12 at 1244.2 with 2 left.|First row keeps expected 1, fuel 30 + 4 − 2 = 32 consumed, elapsed 1244.2 and observed extra +44.2. Repeated start cannot correct a premature capture.|
|State 5 at +38, L12 checkered +44.2, L13 still checkered in state 6 at +156.|Early log says driver +38.0, two driver latches, final internal timestamp +156. **One** A summary with L12 and +44.2. An L12 trace callback submitted after emission is ignored.|
|Distinct B starts with expected 0, different car and track. Wrong-key callback then correct B finish. C begins without plan and finishes.|Three total v2 rows of 30 fields with expected 1, 0, blank. Actual deficit empty throughout. Wrong key adds no row.|
|A L11 trace before flag, A L12 after, B L1 before its flag.|One trace contains laps 11 and 1 across different identities. This confirms trace reuse in the isolated runtime. The different car and track exclude a same-second naming collision.|

Separately verify two genuine host races in one plugin instance. Cover trace rollover and final-lap ordering under #919. Re-running the probe after a future fix requires a new baseline and expressly revised expected behaviour.
