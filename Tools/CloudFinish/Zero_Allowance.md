# #901 · Zero allowance investigation

Accepted 57be68e. Run `python3 -B Tools/CloudFinish/run.py --debug-probe` first. Exit 1 is the preserved fifth assertion from b1949eb. With 100 s pace and 50 s remaining, a zero argument to EstimateDriveTimeAfterZero returns 100. Run `python3 -B Tools/CloudFinish/run.py --allowance` for 36 characterisation assertions. The latter compiles FuelProjectionMath, the actual source-selection block and fuel stop formula from LalaLaunch in a disposable project. Planner and log sink are synthetic. The examples pin the discrepancy without making it a new requirement.

## Where information is lost

1. FuelCalcs resets StrategyDriverExtraSecondsAfterZero to zero before evaluation. ApplyStrategyDriveTimeAfterZero also supplies zero for a prescribed race, equality with the clock or zero remaining **driving** time after subtracting service. Standard with positive extra supplies that measured duration. An absent calculator is coalesced to zero at the caller. At that numeric boundary, absent, invalidated, inapplicable and intentional zero cannot be distinguished. NaN passed directly to the helper propagates through Math.Max, a different path.
2. EstimateDriveTimeAfterZero ignores both clocks and expiry evidence. It substitutes one positive reference lap for any nonpositive numeric allowance. LalaLaunch suppresses this estimate until verified expiry, and selects it only when session time is strictly later than the finite origin. The probe injects the origin. On accepted main UpdateFinishTiming can latch an invalid edge from above 0.5 to at most 0.5 after a completed lap, including a negative sentinel. Only the pending #887 gate strengthens that evidence. Before selection the planner value wins. An invalid clock alone must not authorize a change.
3. ComputeProjectedLapsRemaining divides positive remaining time plus selected extra by pace. Zero projected seconds falls through to ResolveSimLapsRemaining (positive simulator value, last simulator value, last projection, then zero). Returning zero from the helper therefore cannot guarantee zero distance. Stale fallback is a separate risk.
4. Stable projected distance feeds required litres, DeltaLaps, burn target, Pit_NeedToAdd, fuel stop count, post-stop deltas, reserve-protected shortfall and pit windows. Fuel stops round positive shortfall up by effective capacity. Planned stops and Pit_StopsRequiredToEnd remain planner-owned. MFD requested addition and available space bound actual fill. A changed shortfall alone does not demonstrate a changed command.

## Reproduced consequences

At 100 s per lap, 3 L/lap, 1 L aboard, 44 L effective tank and no reserve, these are instantaneous unsmoothed quantities. Litres delta means aboard minus essential. DeltaLaps uses fuel endurance minus distance. Both missing and explicit zero produce identical rows.

|Clock evidence|Sim laps|Used extra|Laps|Essential L|Delta L / laps|Shortfall L|Fuel stops|
|---|---:|---:|---:|---:|---:|---:|---:|
|50 s remaining|0.25|0|0.50|1.50|−0.50 / −0.167|0.50|1|
|Exact origin or unverified zero|0.25|0|0.25|0.75|+0.25 / +0.083|0|0|
|1 s after verified origin|0.25|100|1|3|−2 / −0.667|2|1|
|Same with 15 s planner value|0.25|15|0.15|0.45|+0.55 / +0.183|0|0|

Holding sim distance at 0.25, activating the fallback changes distance by +0.75 lap, essential by +2.25 L and apparent fuel stops by one. At sim 1.5 the direction reverses, from 4.5 L to 3 L. With 3.5 L aboard this changes a one-litre shortfall to a half-litre surplus. Merely deleting fallback can increase or decrease risk. These are synthetic threshold examples, not observed live commands.

## Minimum future correction

Require explicit owner agreement on intended zero. Keep public doubles. Pass internal availability from a successfully completed, current, matching timed Standard plan through the existing handoff. Clear it with invalidation, mismatch, restart and reset. Route a supported zero through a zero-preserving branch. Send unknown through an explicit legacy fallback branch. Keep positive values, flag authority and the #887 clock gate intact. Handle verified driver completion independently. Do not infer finish from zero allowance. If no reliable remaining distance exists, withhold confidence in the comparison before changing a fuel action.

First add separate tests of zero, unavailable, stale, nonfinite and positive inputs before, at and after expiry with simulator values 0, 0.25 and 1.5, no pace, first-lap expiry, prescribed races and delayed driver flags. Require the original DEBUG assertion, independently labelled unknown fallback, paired fuel, count and refuelling output checks, full Windows regression and protected replay. Review the present Release pin explicitly when changing the contract. No correction or assertion removal in Task 016.
