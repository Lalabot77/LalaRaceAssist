# Integration handover · phase 8

Read against main with #927 and #935. Open discovery drafts #918/#925 and concurrent #956 are parallel work. Recheck freshness withdrawal on suspension, lost intervals and pit reminder dismissal across visits if #956 lands. No edits to Engineer or its docs. Source positions refer to LalaLaunch.cs unless named.

|Current path|Conflict to prevent|
|---|---|
|11906 observes EngineerContext freshness and DriverAuthority, 12138–55 joins indexed pit evidence, Engineer.Update, pit and learning gates. 12974 SetInputs and Publish run at 250 ms, before the normal 500 ms fuel refresh.|A seat change or old generation can expose another driver's sample. Keep Controls, Samples, pit evidence and generation checks at use and at send. Never substitute camera data.|
|CaptureEngineerInputs 23327 selects measured Fuel only when driving. Active matching driver uses PacePredictor, stable/Push/Save and runtime tank fallback. Others use wet/dry profile pace and avg/max/min, possibly LiveCarMaxFuel. Matching plan references influence rate, tyre and lane, separate margin and repair evidence. Shared service delegate includes overhead and transition allowance.|Inputs do not convey authoritative remaining race distance or reserve-release permission. Different age, profile, lane and assumed rate can change a local trial. No cross-seat fill instruction.|
|EngineerOperations.cs 235–280 uses local burn edits, measured or estimated quantity, reserve, progress and pit geometry via StintFuelMath. Reach, PitLap, stint time, service and loss are local. EngineerPlan.cs 107–119 and trials reuse stint and service math. EngineerCompetitors tracks entries. Overview uses CarSA physical and Opponents race order.|Local schedule, pit reminders, assumed fills and final tank trial are explicitly estimates. Keep them available without granting authority to alter the driver, infer P1 inventory, spend reserve or declare a flag.|
|11236–78 BuildPitFuelControlSnapshot derives targets from negative Current mode deltas with PLAN overrides, tank space, last fuel, auto fuel and PitSvFuel. OnTelemetryTick at 6072 under Controls. PitFuelControlEngine.cs 555–589 arms Push/Norm/Save max override above 1.10 planned stops, disarms below 1.05, caps and rounds up.|The planner total may still be two after one visit. A different Fuel.Refuel.NextLitres display need does not update the command. Check all modes, standby, manual, auto fuel, disabled and observed roles separately. Preserve deliberate MFD choices.|
|Monitor 12245, 18429–18905 observes lane/service snapshots, plugin next litres and MFD, disputed role suppression, phase ≥2 filters and independent Computed.Fuel_LitersPerLap × GameData.LapsRemaining shortfall beyond one lap (setup fuel on grid or measured fuel with selected MFD as applicable). Health checks 17498ff remain independent.|Do not let a released optional deficit create REFUEL OFF or MFD FUEL LOW while advice says finish. Retain true service, exit and safety faults. A gross check can miss smaller real deficits. Phase suppression alone is unsafe.|
|Dashboard resolver 1975 uses valid ByFuel only → 400/410/420/430, session complete affects activity at 2035. Selector 2893 checks observer unavailability. StrategyDash/PreRace are separate. Summary copies planner and profile on Race entry and actuals on driver callback.|A dashboard displaying no base stop may still need mandatory service. Never reinterpret classification as complete strategy. No CSV feedback into prediction, no rewriting starting snapshot at release.|

## Proposed one-way flow for parallel work

```mermaid
flowchart LR
  T[Validated race and crossing evidence] --> P[Pace and Projection]
  O[Overall samples and stable pace] --> P
  V[Verified outstanding service] --> P
  P --> F[Fuel Model]
  B[Stable burn, tank, actual fuel and selected reserve] --> F
  F --> A[Live advice and reason]
  A --> M[Monitor and dashboards]
  A --> E[Engineer read only]
  A --> G[Existing pit control gates]
  T --> S[Summary actuals]
  R[Matched starting plan] --> S
```

One internal calculation per coherent live update. Pace & Projection owns nominal/covered distance, ETA, generation and timing validity. Fuel Model owns essential and coverage litres, resolved desired contingency, required saving, sustainable capability, refill necessity, target and combined confidence. Strategy retains configured reserve, service assumptions and planner results. Actual obligation evidence must remain independent of the fuel decision. Carry unknown separately from false. Finish timing owns observed edges and eligibility. Pit control alone applies command rules. Monitor owns severity and suppression. Display, Engineer and Summary consume facts without rebuilding thresholds.

For the parallel conversation, preserve local labels and histories, tolerate unavailable advice, and require an epoch/freshness match before any future read-only adoption. Existing telemetry refresh is enough. No new RE properties or shared cache requested. When advice and local trial differ show the source or withhold actionable guidance. Test seat-out, disputed lane, replay, teammate handover, stale recovery, alternate PLAN and fuel correction while editing. No auto-correction of a local plan.
