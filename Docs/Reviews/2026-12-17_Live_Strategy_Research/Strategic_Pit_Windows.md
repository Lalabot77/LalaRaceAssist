# Planner feasibility · #921 · phase 9

Future planning only. FuelCalcs.cs DepartureLaps and CalculateSingleStrategy (6036–6114) choose a nominal allocation with full prefixes and reserve-driven split. DescribeLapLosses (6117) walks completed racing lines, clears a threshold after recovery and reports up to three sustained losses. These are indicative timing comparisons with overall P1. No class-wide inference or automatic move. The tactical window and fractional selected markers in LalaLaunch.cs 5846–6039 have separate consumers and state.

## Independent calculation

Start departure A, formation G, capacity C, burn b, reserve R, funded laps N. With one stop after completed lap k, require k ≥ max(1, N−floor((C−R)/b)) and k ≤ min(N−1, floor((A−G)/b)). Check arrival, final reserve and actual addition too. No elective zero-fuel visit. A compulsory zero-fuel visit can still cost tyres and lane. Carry residual and add max(0, min(C, remaining × b + R) − residual). Keep excess actual departure when present. This policy fixes the fill allocation. Variable fill distributions could change service and need their own scope.

|Inputs at 1 L/lap|Feasible result|
|---|---|
|80 laps, 44 departure and capacity|L36–44, nominal L44. Supplied indicative event L38 lies inside. At L36 arrive 8 and add 36. At L44 arrive empty and add 36.|
|Same plus 2 formation, 3 reserve|L39–42. L38 is before. L43 would be after. At L39 arrive 3 and add 41 to fund 41 laps and 3 reserve.|
|Same without allowances but actual departure 38|L36–38, illustrating why capacity alone is wrong.|
|80 with 39 or 40 capacity and full departure|No one-stop solution or only L40 respectively.|
|25 laps, 10 capacity, two visits|First L5 leaves 20 requiring two full stints, second L15. First L10 permits L15–20. Pair L5,L20 fails.|
|10 laps, 10 capacity, reserve 2|A reserve-driven visit must leave ≤8 laps. L2–9 feasible under the specified fill rule.|
|5 laps, departure 5, capacity 8, compulsory L2|3 left on arrival, add zero, pay tyre and lane time.|

[Bounded enumeration](model/windows.py) fixes the earlier prefix, tests every allowed next lap against at least one complete suffix and returns a witness. Preserve gaps such as allowed {36,38,40}. Empty set differs from no stops required. Exact integer bounds for fixed fuel do not establish schedule validity. Lock manual choices and compulsory visits (#907), including later constraints. Check prefix fuel additions again when the funded distance changes.

## Independent timed counterexample

Set clock 2500 s and give P1 30 equal laps ending at 2516.5. Player 100 s, 10 L departure/capacity, 1 L/lap, 1 L/s, IMSA parallel 7 s tyres, zero lane. [Event tests](model/test_windows.py) reproduce the issue.

|Stints|Arrival residuals|Adds|Service|Lap 25|Result|
|---|---|---|---|---|---|
|10+10+5|0,0|10,5|max(10,7)+max(5,7)=17|2517|finishes 25|
|8+9+8|2,1|8,7|8+7=15|2515|short one racing lap|
|8+9+9|2,1|8,8|8+8=16|2516|still needs 26, finishes 2616|

The faster service buys another racing lap. Recompute sustained thresholds on each replay, including whether a visit delays only the next line. For the above P1 pace the first sustained loss occurs on L6 (100 s per player lap compared with 83.8833 s per leader lap, P1 has completed 7 by 600). The final deficit changes from five to four. An indicative event never guarantees a pass or an early stop benefit.

## Bounded proposal

Start with fixed-distance, one-visit, manual-constraint-aware ranges. Then allow conditional suffixes only after #907 rules are known. Prune by remaining capacity and discrete laps, retain witness schedules, split disjoint spans. Exhaustive combinations are a test oracle only. Limit long cases to proven results or unknown. Avoid an unbounded search on the UI thread. Reuse ComputeRefuelSeconds 2944 (base once on positive fill plus linear and quadratic terms divided by NEC rate factor), PitServiceTimeModel.CalculateFromFuelSeconds (Default sum, IMSA/NEC max), and existing crossing replay. Price even zero-fill compulsory visits correctly. For timed, guard every candidate with replay, equality coverage, cap, obligations and actual additions. Classify changed distance, extra visit and unresolved schedules separately. Preserve nominal plan, markers, controls, planner isolation and #909 events. No recommendation or optimizer.
