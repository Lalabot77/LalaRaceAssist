# Staged implementation after review · phase 12

Order **#887 → #886 → #919 evidence review → #911 shadow then live → #912 → #921**. Keep #901 running across every step. #919 green/CSV implementation needs separate acceptance and can proceed independently once the measurement boundary is agreed. #921 planning can be studied independently after #907, without becoming a runtime dependency. Each proposed patch starts from newly fetched main with a rollback SHA and separate review. No change is authorised by this document.

## 1 · #887 clock evidence

* Finish timing in LalaLaunch.cs, UpdateFinishTiming and a narrowly scoped private predicate, plus Tools/StrategyRegression.cs or a separate isolated lifecycle fixture if needed. Raw definition, state, clock continuity and running evidence → validated zero, EndPhase and LastLapLikely. Record source of −1 before assigning a sentinel meaning. Preserve #844 and real flag handling. Risk of losing true expiry at low update rates.
* Prove −1/NaN/infinite/missing cannot create expiry, countdown recovery works, exact genuine zero and state 5 survive. Windows baseline/candidate predicate tests and Replay Matrix first minute plus transition. Connected first-lap and lap-limited controls must retain flags and monitor warnings.

## 2 · #886 first driver result

* Finish owner in LalaLaunch.cs, timing reset and diagnostic paths, isolated fixture. Depend on agreed #887 validity. Verified sample authority, count/flag edge, epoch and origin → one immutable driver observation and final diagnostic, independent of derived class and overall flags. Preserve position snapshots and Summary signature. Guard against premature rearm, missing late flags, silent loss on token changes and duplicate callbacks.
* Verify first event and exactly one callback in eligible controls with independent logger checks on Windows. Replay three finishes through cooldown and transition. Connected multiclass requires separate overall, class and driver timeline, role loss and next race. No guessed first finish on join.

## 3 · #919 evidence contract

* Session Summary owner. Review LalaLaunch entry/finish call sites, SessionSummaryRuntime.cs, SessionSummaryModel.cs, SessionSummaryLogger.cs, SessionPlannerSnapshot.cs and trace files before any patch. After #887/#886 compare verified green, race-entry plan and profile, true starting fuel, pit ledger and first finish → matched v2 proposal. Risks include identity aliasing, missing final lap, changed missing-value semantics and reused traces.
* Independently parse real isolated Windows writer rows for two races with different keys and a reused-key restart. Check all 30 columns, zero versus blank, edited and unrelated plans, one row per eligible event, no cooldown, correct trace separation. At 1× compare pre-grid, green, late join, restart, handover and missing-green cases. Connected controls need independent start and official finishing laps. Decide incomplete/replay eligibility before schema or persistence work.

## 4 · #911 shadow then adoption

* Pace & Projection owns LalaLaunch sample selection and FuelProjectionMath.cs. First prove #901 parity for any pure extraction from FuelCalcs.cs in a separate patch. Reuse PitServiceTimeModel. Shadow only from one coherent session, clock, indexed overall and player phase, stable pace and verified remaining service → crossing, nominal and funded distance, uncertainty. Exclude planner trial data and completed visits. Preserve class features. No service optimiser or writable Engineer link.
* Windows compare independent event fixtures, #883 controls and #920 cap. Measure latency, withdrawals and held-data age. At 1× log signed distance errors at final-stop decision and next crossings versus first actual player count. Require no cooldown or lapping deduction, bound all unfunded outcomes, show failures as well as improvements. Connected tests need position changes, P1 pits, wet transition and multiclass handover. Only then review activation in LiveLapsRemainingInRace, data-governed refuel and all monitor consumers together. Reject mismatched authority, preserve PLAN intent and verify max override.

## 5 · #912 reserve and saving

* Fuel Model in LalaLaunch stable-burn, targets, window and refuel seams. Start with a side-effect-free decision and tests. Inputs from verified #911, #887, obligations, measured fuel and supported saving → eligibility, essential deficit, attainable target and full necessary refill. Decide dynamic entry and confidence using connected data. Later audit PitFuelControlEngine.cs and MonitorSystem.cs consumers under their own owners. No automatic MFD/command policy change in the calculation patch.
* Windows reproduce exact thresholds, uncertainty, role guards and reset tests, including existing 40 s credit and per-mode reserve discrepancy. Replay reserve-only deficit → save → refuel → box → exit and lost clock. Connected controls exercise all sources, caps, disabled auto fuel, mandatory stop and transit without refuel. Reject any release outside window, reserve-only stop inside, contradictory safety call, suppression of service or persistent config change.

## 6 · #921 planner feasibility

* Strategy owner FuelCalcs.cs existing schedule, service and event replay, Tools/StrategyRegression.cs. Separate review for FuelCalculatorView.xaml presentation. After #907 define constraints. Fixed prefix, actual departure, mandatory events and funded target → conditional sets with witness schedules. Keep current nominal and runtime markers. Risk of displaying infeasible gaps, silently changing lap count or blocking WPF.
* Windows reproduce 36–44, 39–42, L5/L10 suffix cases, compulsory zero, quadratic NEC and 2516.5 s IMSA. Measure search bounds and verify invalidation. Replay both formats and LIVE/MANUAL refresh without changing pit commands. Connected regression for unchanged runtime markers and command isolation if presentation shares live data. No connected racing needed to prove the pure planner bounds.

Use the [local verification matrix](Verification_Report.md) at every affected seam. [Paste-ready follow-ups](Proposed_Codex_Tasks.md) cover the first two implementation patches and the first #911 shadow study.
