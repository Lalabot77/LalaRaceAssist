# STRATEGY 020C — Service-Aware Fuel Guidance Implementation

[020E selected delta, capacity comparison and delivery states](Service_Display.md) add 16 display bindings for DASH 008A Revision 3 and 008B. The original 18 bindings below keep their meanings.

**Offline candidate for DASH 008A** · [#1074 investigation and 24 controls](https://github.com/Lalabot77/LalaRaceAssist/issues/1074#issuecomment-8292382764) · [Binding checkpoint](https://github.com/Lalabot77/LalaRaceAssist/issues/1074#issuecomment-8293463481) · [020A tactical contract](DASH_003_Fuel_Contract.md)

The tank already contains the fuel delivered so far. With 12 L on arrival, an unchanged original request of 20 L and 8 L delivered, the tank reads 20 L. With sufficient space the crew could add another 12 L. The predicted exit is **32 L**, giving **0 L** against a runtime total of 32 L. Applying the original request again gives 40 L and a false +8 L margin.

## DASH 008A bindings

Prefix every suffix with `LalaLaunch.Fuel.Service.`. The 18 properties are registered by [AttachFuelService](../../../LalaLaunch.cs) in Property Snapshot **Fuel/Strategy**. All physical quantities are full-precision Double litres. Round for display only. Show unavailable as **—** and measured zero as **0.0 L**. Suppress the service panel when the plugin lacks these bindings.

|Suffix|Type|Meaning and display|
|---|---|---|
|Revision|Int64|Per-frame service publication. Require the same positive revision around a read.|
|Visit|Int64|Local token assigned only on CORE 022 Started. Zero unavailable. Discard cached rows when this changes. Never join it to a persistent stop number or Debrief serial.|
|State|String|UNAVAILABLE outside usable visits. APPROACH before the box. IN_BOX includes waiting, unsupported and paused samples. ESTIMATING marks a supported rising sample. DEPARTED retains a closed box result.|
|TankLitres|Double|Measured tank on this callback. NaN on missing or contradictory tank evidence.|
|RequestState|String|ON for a readable enabled quantity, OFF for explicit deselection, UNAVAILABLE for missing intent or departure.|
|RequestedLitres|Double|REQUESTED. Current enabled MFD quantity before clipping. OFF gives effective zero even if the field retains a number. ON can also be zero. UNAVAILABLE gives NaN.|
|DeliveredValid|Boolean|True only for a numeric CORE 022 result, including zero.|
|DeliveredLitres|Double|ADDED. CORE visit uplift so far in the box, final at departure, otherwise NaN. A flat open visit can read zero so far.|
|ProjectionValid|Boolean|True only in ESTIMATING. Hide both estimates immediately when false.|
|RemainingLitres|Double|EST. TO GO. Conditional unfulfilled litres limited to current tank space. NaN without projection.|
|ExitFuelLitres|Double|EST. EXIT. Measured tank plus remaining delivery once. NaN without projection.|
|GuidanceRevision|Int64|Matching positive Fuel.Guidance.Revision for margins. Zero when the basis cannot be paired.|
|ExitMargin.Push, ExitMargin.Norm, ExitMargin.Save|Double|Signed predicted exit less the corresponding runtime total. Negative means short. NaN if unavailable.|
|ExitMargin.PushStatus, ExitMargin.NormStatus, ExitMargin.SaveStatus|String|Per-row VALID, DEGRADED or UNAVAILABLE. Mark degraded estimates and hide unavailable rows.|

Read the service revision before and after a group. For margins also bracket the read with the **same positive** `Fuel.Guidance.Revision`, require `Fuel.Guidance.State = READY` and match `Fuel.Service.GuidanceRevision` to it. Reject mixed reads. The fuel poll can revise a requirement between service frames. The service revision alone cannot synchronise the two. Reuse the matching runtime source and condition for labels. Never substitute Plan, a setup value, raw MFD, a cached forecast or WILL ADD.

## What qualifies an estimate

[FuelServiceGuidance](../../../FuelServiceGuidance.cs) observes [CORE 022](../../../PitFuelMeasurement.cs) read-only. CORE 021 supplies session and driver continuity, including the 0.50 s maximum session-clock gap. PitEngine and PitObservation own lane and box evidence. Use fresh driver sample authority in Live, Record and SimHub Replay. No command permission or permanent learning grant is required.

1. Start only at a continuous moving lane entry witnessed by CORE. Before service, with stall and PitstopActive both false, the entire enabled request is still unfulfilled. Retain that positive quantity only with explicit dpFuelFill, native dpAutoFuel off, plugin AUTO absent, a measured tank and a live capacity with an explicit valid restriction. A held, assumed or planner capacity cannot qualify.
2. Require this same quantity and capacity throughout the approach and service. An in-lane pre-box phase other than EnteringPits or ApproachingBox, a pre-box rise above the 0.02 L noise threshold, unknown inputs, edits in either direction, a countdown, cancellation, reselection, automatic ownership or a broken measurement retire the target for this visit. Current intent and physical measurement remain independent. Never reinterpret a revised quantity as a total or a new segment.
3. Require InBox, confirmed stall, active service, advancing time and an increase of more than 0.02 L between CORE uplift samples. CORE includes the approach-to-first-box rise. A flat sample withdraws the projection immediately. A later rise can qualify again only while the original evidence holds. Inactive service after material delivery, over-delivery beyond tolerance or reaching the target or cap ends eligibility. A qualified final rise may publish zero remaining once.
4. Compute `remaining = max(0, min(capacity − tank, original request − delivered))` and `exit = tank + remaining`. For each row subtract `Fuel.Guidance.Runtime.<row>.Total` once. Its reserve is already included, either fixed litres or reserve laps at that row's burn. Use the current feasible LIVE, unassumed guidance with matching capacity. Its older tank never enters the sum. A missing basis suppresses only margins.
5. Publish before periodic and per-lap snapshot collection. Read the matching immutable runtime basis at binding time so a new poll can change a margin without replaying delivery. No new timer, polling thread, delivery accumulator or dashboard arithmetic.

These gates support a **conditional estimate**. They cannot identify an unobserved edit between callbacks, guarantee a future fill or prove the simulator's quantity convention in other modes. Stepped telemetry can leave gaps between eligible samples. Keep ADDED visible across those gaps. Neither zero remaining, earlier uplift, tyre selection, elapsed time nor general service activity proves fuel flow or tyre completion.

## Departure and migration

CORE Completed seals the final high point including departure, even when it is zero or unknown. DEPARTED drops intent and every forecast. It keeps the matching actual through the remaining lane transit and for under two session seconds from the first outside sample, including direct exits. Clear on re-box, disputed identity, interruption, stale frame, restart or next visit. An unboxed transit has no result. A driver handover cannot recover the previous driver's total. No history is persisted.

|Existing consumer or binding|Compatibility and migration|
|---|---|
|Fuel.Pit.WillAdd and Fuel.Pit.FuelOnExit|Keep enabled quantity clipped to current space and tank plus that quantity. These answer “if applied now”. WillAdd continues feeding pit service time, cache keys, the gauge latch, Debrief target, cancellation and diagnostics.|
|Fuel.Delta.LitresCurrent, LitresPlan and LitresWillAdd with Push/Save variants|Keep Current for on-board runtime balance, control needs and messaging. Plan uses enabled intent and selected DATA, feeding AfterStop.Selected. WillAdd uses FuelOnExit against runtime. Preserve 020A row gates. Replace active-service margins with ExitMargin rows.|
|Fuel.Pit.*DeltaAfterStop and smoothed variants|These remain lap deltas from the legacy exit at each rate. Correct any litre label when migrating a one-stop tile.|
|Fuel.Pit.Box.EntryFuel, Box.WillAddLatched, AddedSoFar and WillAddRemaining|The gauge can latch a stale zero or miss first-sample delivery. Its net rise and residual cannot establish completion. Use DeliveredLitres and gated RemainingLitres instead. Debrief and Summary keep their own existing CORE result paths.|
|Strategy Basic and Advanced PitOverlay FuelToGo, Pit and AutoPit RefuelLbl, fuel gauge footer and stack, stall margin tiles|Use actual, remaining, exit and matching margins above. Keep REQUESTED separate. Retire tank-plus-WillAdd stacks and entry-plus-latch margin arithmetic during service.|
|StrategyPit cards, Shared Fuel detail and StrategyFuelTank in DASH 004B/005B/005C, Driver, Alerts and both Lovely pit fuel widgets|Audit all inherited pit, entry and popup bindings during DASH migration. Never switch back to WILL ADD at zero. Keep the unfinished service visible independently. DASH owns page selection, units, overlays and navigation.|

## Verification and remaining evidence

Run `python3 -B Tools/Fuel020C/test.py` with Python 3 and .NET SDK 8. [The isolated fixture](../../../Tools/Fuel020C/Cases.cs.txt) compiles production C# 7.3 service, measurement, authority, continuity, host readers, registrations and snapshot grouping with synthetic inputs and stubbed host side effects. Cases A–N cover fuel-only, combined service with independent tyre timing, tyres-only, restrictions and top-offs, pauses, edits, cancellation, both automatic modes, zero and first-rise handling, gaps, departure, transit and handover. Tyre ordering is represented by general service continuing or ending independently of fuel. There is no tyre progress sensor in this model.

Use the existing supervised CORE 033C campaign. Align session time, cadence, driver continuity, lane, stall, PitstopActive, dpFuelFill, dpAutoFuel, PitSvFuel, tank, restriction and capacity provenance with CORE uplift, both revisions, row totals, statuses, actual DASH page and independent tyre timing. Check retained totals versus countdowns, changed and cancelled requests, stepped delivery, both completion orders, top-off, departure and next visit. Confirm NaN and zero rendering and Snapshot timing. Keep captures private. Until qualified, use native iRacing controls and crew confirmation at Daytona. No dashboard package, CORE measurement, command, profile, learning, persistence or race solver change.
