# Which event happened?

Evidence at [these exact builds](Identity.md). Line numbers refer to accepted main a1ac078 unless stated. See [Pit timing](../../Subsystems/Pit_System/Pit_Timing_And_PitLoss.md), [trace contract](../../Subsystems/Developer_Tools/Trace_Logging.md) and [programme ownership](../../Internal/Programme_Consolidation_012/03_Production_Candidate_Chains.md). In particular, a service, a debrief, a valid learning sample and a recorded stop have different eligibility.

```mermaid
flowchart TD
  T[Host lane, car slot, identity, role, stall and speed] --> O[PitObservation and DriverAuthority]
  O --> R[Engineer owned-car visit history]
  O --> P[PitEngine lane and stall timers]
  P --> L[PitCycleLite entry and exit flags]
  L --> V[Debrief collection and PitExit edges]
  T --> X[Changed positive LastLapTime and current baseline]
  X --> Q[Lite in/out measurement and publication]
  L --> Q
  Q --> A[Take once per currently ready value]
  A --> M[Manual or token flush]
  M --> S[Profile decision]
  A --> G[Automatic distinct-lap guard]
  G --> I[Summary counter]
  G --> S
  G --> F[Try final debrief]
  V --> F
  P --> D[Separate PitEngine pace path]
  D --> F
  I --> C[Lap trace and maximum at finish]
  S --> W[Write learned loss or locked metadata]
  W --> U[Profile consumers including loss predictions]
```

## Ownership boundaries

|Fact|Owner, lifetime and evidence|
|---|---|
|Physical visit|One continuous owned-car lane occupancy. Begins on confirmed entry, closes on corresponding exit in the same generation. An entry still open at EOF is observable but incomplete. PitObservation supplies the reconciled lane and PitEngine owns the pit lifecycle. No common durable visit ID flows through Lite. Preserve observation through a disputed seat without granting learning rights.|
|Completed measurement cycle|Lite needs a qualified entry and coherent in/out evidence to describe one visit. Present source infers laps from time changes and can miss, combine or replay them. Lane timers alone cannot manufacture an out-lap. PitEngine also has an independent pace state.|
|Learning|Lite selects a lane-equivalent estimate. LalaLaunch and Profiles decide acceptance for the current track and authority. A blocked candidate is metadata. A write decision is one adopted value, not an appended observation history. Durable success needs a closed-file comparison.|
|Service and debrief|PitEngine and the box logic own stationary, fuel, tyre and repair observations. PitDebriefEngine owns a pending visit, lane-exit position, loss normalization inputs and one final report. An exit with no service is possible. A pending collection can finalize even with unavailable timing. Its entry ordinal and Valid flag are insufficient proof of serviced stops.|
|Actual stops|Today the launch-side counter reflects successful automatic takes on different lap numbers. Summary records sampled indices for the eligible race and freezes at driver finish. Recommended semantic owner is Summary's race-scoped handoff using confirmed physical completion with an explicit stop definition. Keep planner required stops, serviced visits and sampling eligibility separate.|

## Event sequence and ordering

1. Each update observes the driver. Revocation resets Lite (11915). PitObservation uses solo scalar lane or reconciles team state. During disputed handover it can hold lane through scalar loss until fresh indexed exit and movement, suppressing learning. At 12143–52 the same observed lane goes to Engineer and PitEngine. PitEngine.Update (307+) controls stopwatches, track markers, pit phase and baseline eligibility. Without learning permission it clears box timing and pace state. A legal role change must not invent a second car visit.
2. Finish timing runs before this frame's Lite dispatch. Lite is reset when Samples or Learn is false. Otherwise it receives PitEngine lane, scalar stall/speed, completed count, LastLapTime, debug average then dry track fallback in seconds, else zero. Entry on a rising lane edge outside stall above 5 km/h sets Armed and clears measured values. Exit latches lane and stationary seconds. More than one second in box gives StopValid, else DriveThrough. This heuristic proves neither fuel nor tyres. Current entry does not explicitly discard old pending readiness or both old lap flags.
3. Lite processes edges before its lap test. A positive LastLapTime unequal to the cache triggers evaluation even if completed count is unchanged. Equal-duration successive laps may delay evidence. Exit takes precedence over entry, so both flags within one interval can leave no in-lap. Flags clear after evaluation. LalaLaunch derives entry/exit pulses from surviving flag rises (12198), so same-tick crossings require special testing. A second entry before the first out-lap clears measurements and can leave flags from different visits.
4. With in and out positive and a baseline, DTL = in + out − 2 × average − stationary. Select positive DTL, otherwise direct = max(0, lane − stationary). Without average use direct if both laps and lane are positive. **Both publication branches** (218, 240) run on later ordinary changes, regardless of Armed or previous consumption. wasReady gates logging only. A pending value can be recalculated. ConsumeCandidate aliases TryGetFinishedOutlap (98+) which clears only ready. A second immediate take correctly fails.
5. Standard automatic take at 12938 runs before the 250 ms group. A different completed count from _lastSavedLap advances debug and _summaryPitStopIndex, calls persistence, tries final debrief and remembers the count. Equal count discards an already taken value. This field has only initialization and the successful-path assignment on main. It can also suppress a new race's first candidate at the same numeric lap. ResetCycle clears ready, status, lap cache and edges but retains the numbers for display. A positive time after reset can therefore rebuild a stale candidate **without an entry**. Test distinguishes unchanged- and changed-lap dispatch.
6. UpdateLiveFuelCalcs at 12999 and recovery call site 25501 supplies lap handoff at 5256, independently of raw update rate. SessionSummaryRuntime retains the largest sampled index and falls back to pitStopsDone only if none sampled. D adds green ownership and final trace handling. Neither a final maximum nor raw request logs establish a one-to-one correspondence to lap samples. An index advanced after driver finish can miss the row. Cooldown cannot repair that row.

## Consumer register

|Consumer and anchor|Reach, mutation and limits|
|---|---|
|Automatic block, LalaLaunch 12938–50|Every regenerated value can be consumed. Same-lap check only blocks downstream work on that number. Update frequency and LastLapTime resampling explain why event cardinalities need independent ledgers.|
|Token flush 12068–90|Logs readiness and consumes pending before session recovery. Calls persistence only, no index or finalizer. Even the skip-save diagnostic cannot prove no take. No synthesis of missing out-lap. Stale pending/identity alignment is a risk.|
|SavePendingPitLaneLossIfAny 9820|Same destructive read and sink, reports take even when persistence declines. No internal caller found. Can compete for one ready value, cannot protect against re-publication. No observed user invocation claimed.|
|Learning sink 9633–56 and following|Guards Samples, Learn, profile and key before request. DTL within 0.01 s of last saved is skipped regardless of time. Nonpositive/NaN and rounded-invalid values are rejected. Within 10 s, nearly identical losses are suppressed except DTL/total overriding direct. These value tests can skip equal legitimate samples and allow changed or later duplicates. No visit memory.|
|Track record and ProfilesManagerViewModel.SaveProfiles 2099|Rounded to two decimals. Existing valid locked value stays fixed but blocked value/source/time can be rewritten and saved. Invalid/unset existing value takes initial WRITE even under lock. Unlocked WRITE updates seconds, source, learning mode and timestamp. Either path updates last-save memory. SaveProfiles serializes the full v2 profile store and catches errors, so logs and call counts do not establish durable saves. No migration or profile cleanup.|
|FuelCalcs and Strategy|WRITE calls SetLastPitDriveThroughSeconds and ForceProfileDataReload. Profile load around 5211 sets PitLaneTimeLoss. TimingParameters and planning loss at 5552 can change with a contaminated track. Identical direct saves may only refresh metadata and UI. Forecasts, feasibility, stops or fuel targets changing are risks, not measured effects. No direct route from Summary indices back to strategy.|
|Pit service and PitExit|Entry pulses reset tyre selection, drive display/freeze and start debrief. Re-publication alone creates no pulse or box service. Independent fuel/tyre/repair evidence remains separate. Lane model at 23641 combines normalized profile loss with modeled box/repair and transition. Later predictions and relative positions could change. LogPitExitPitInSnapshot 24555 reads retained Lite measures.|
|Debrief|UpdatePitDebriefLifecycle 24044 starts a new entry, tracks phase and latches exit position. Box handlers supply stationary and service. Auto and independent UpdateLiveFuelCalcs out-lap path (4718–50) both try finalization, adding stationary once to lane-equivalent timing. FinalizeDebrief (290) requires collecting and not Valid, then one final log. Repeats normally have no second report. Stale pending evidence reaching a new collection or a false exit can still corrupt it.|
|PitEngine legacy path|FinalizePaceDeltaCalculation also publishes an event (841), no repository subscription found. It writes separate debug and live values through its caller, including direct and tyre time. No corresponding Summary increment. Engine rejects direct outside 0–300 s (352), but Lite rebuilds from timers independently.|
|Summary / trace / historical files|Counter before persistence corrupts PitStopIndex and Actual_PitStops even for blocked or skipped learning. Existing rows stay wrong. No duplicate CSV append is needed. No safe automatic repair from an index alone. Preserve existing rows, schema and private backups.|
|Race Engineer|Uses observed lane and its own generation and tracking state. A/F/G team evidence shows one logical visit. No candidate-driven duplicate visit found. LalaLaunch 23337 also supplies profile-derived LaneLoss to EngineerInputs, used for LossSec in EngineerOperations 276. A bad profile can affect loss presentation independently of visit history.|
|Exports, dashboards and diagnostics|PitLite.TotalLossSec and TotalLossPlusBoxSec may recompute with baseline. PitLite.LastSaved.Sec is a debug value also written by the other path, even before sink rejection. PitLite.Live timers and Pit.LastDirectTravelTime remain separate. Fuel.Live.PitLaneLoss_S and TrackLearning.PitLoss.* reflect profile state. COMPLETE, Persist request, WRITE, BLOCKED_CANDIDATE, final logs, snapshots and actual files answer different questions. No separate direct UI take found.|

## What is proven about persistence?

The laptop's locked path and wrong trace/row are confirmed. Twelve requests at Imola and nine at Algarve are not counts of accepted samples. Desktop R06 D shows repeated writes on ordinary laps after visit two. At automatic loop, visit three was open. A clock regression around 6572 → 1666 s and apparent lane exit produced a false debrief. The disposable D profile changed **29.38 → 509.12 s** (1189.56 − 680.44), and E-off **29.17 → 509.16 s** (1189.50 − 680.34). The writes repeated. This proves durable corruption in the test copies. It does not identify any affected owner file. The first bad write at wrap requires separate discontinuity handling. R06's first partial lap learning and R05's early player display freeze are separate observations.
