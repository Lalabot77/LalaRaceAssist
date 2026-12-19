# Task 016 · Strategic pit windows · #921

[Owner workflow and #907 roadmap](Presentation.md) · [Proposed Codex task](Task_921.md) · [Independent oracle](model/oracle.py) · [Source probe](model/production.py)

Branch codex/921-planner-windows from main 57be68e52dbc933f1247dcebae12f4109bfcb6cd (rollback). Internal research for #881 and #901. No product changes, recommendations, new controls or service commands. The owner can review this independently of #965–#972. [Task 013](https://github.com/Lalabot77/LalaRaceAssist/pull/957) supplied two anchor cases. This study tests whole schedule membership, conditional ranges and changed timing against accepted main.

## Decision

Start with **one stop, prescribed distance, stable Standard inputs**, and show a window only for a verified complete schedule. Use completed player racing laps, excluding formation. Keep the nominal stop, absolute fuel quantities, published service and existing lapping text unchanged. Withhold results for a disputed boundary, unresolved timing or unsupported constraints. Give each displayed lap a complete witness. A range describes feasibility, never which lap to choose.

## Ownership on accepted main

* FuelCalcs.CalculateSingleStrategy and DepartureLaps (#882) own nominal allocation. No-stop supply is exact. A stopped plan normally starts full. Deduct formation once. Carry actual residual, including into a short final stint. Keep greedy prefixes and the exceptional reserve-only split, earlier half receiving the odd lap. Preserve RequiredPitStops even where another distribution is possible.
* SolveCrossing and FinishAt (#883) take the smallest sufficient allocation and replay its lines. A bigger fill can move an earlier line through the flag. Keep surplus and distinguish nominal racing distance from funded distance. A tied expiry uses a separately solved strict reference. The overall leader uses the faster resolved pace, its own service schedule and no player reserve.
* SolvePlayer (#920) uses the winning cap for prescribed races. A lapped exact tie needs strict coverage. A separate visit for cover is conditional. A same-count larger fill must be replayed. Apply the existing SameInstant tolerance (relative 1e−12 with unit floor) and allocation tolerance in any product code.
* DescribeLapLosses (#909) counts P1 lines reached when each player lap ends. A recovery clears the threshold. Show the beginning of each final uninterrupted deficit, up to three. These are projected overall events. A class, an overtake or a pit opportunity cannot be inferred from them.
* The #884 saving comparison has independent pace, burn and possible leadership. It cannot supply these Standard windows. No reverse flow into Standard, session matching, PreRace, v2 Summary, shadow diagnostics, runtime Fuel.PitWindow, selected markers, pit commands or Engineer. [Planner contract](../../Subsystems/Strategy/Fuel_Planner_Tab.md).

## Exact fuel bounds

Write N for nominal racing laps, H for funded laps (H ≥ N), C for capacity, A for actual pre-formation departure, G for formation, b for burn and R for finishing reserve. Require positive burn, 0 ≤ A ≤ C, an attainable first racing lap and enough final capacity for the last lap plus cover and reserve. A voluntary stop requires positive addition. If A−G already covers H × b + R there is no voluntary fuel stop. A zero-stop plan has the empty schedule when fully funded. An empty set of feasible schedules means something different.

For one voluntary stop after k, the exact fuel interval is

    B = H − floor((C − R) / b)
    max(1, B) ≤ k ≤ min(N − 1, floor((A − G) / b))

The upper bound certifies arrival. The lower bound certifies the suffix. Residual is A−G−kb. Buy only max(0, min(C,(H−k)b+R) − residual). Count the stop after the line. Preserve surplus when actual aboard already exceeds target. At 80 laps and 1 L/lap with 44 L capacity and departure the interval is **L36–L44**. L36 leaves 8 L, L44 leaves zero, both add 36 L. With 2 L formation and 3 L reserve it becomes **L39–L42**. L39 leaves 3 L and adds 41 L. A 38 L start without either allowance narrows the first interval to L36–L38. Capacity 40 leaves L40 alone. Capacity 39 has no one-stop solution.

For unrestricted fixed fuel, let f=floor(C/b), j be the last fixed line, m the number of visits **after** the next one, and u the reachable laps from j. Initially j=0 and u=floor((A−G)/b). After a nonfinal fill u=f. The next line lies in

    max(j+1, B−mf) … min(j+u, B−m if m>0 else N−1)

Every nonfinal visit must occur before B. From B onward a fill covers the entire suffix and a further voluntary visit would add zero. The lower bound lets the remaining full stints reach B. Conversely a permitted nonfinal line leaves between m and mf laps to B. Split that integer distance into m positive segments of at most f laps and put the last stop at B. This proves sufficiency with the stated constraints. Check each fixed prefix step first. Cost is linear in the supplied prefix with constant working space. The analytic shortcut excludes mandatory visits, closed laps, manual fill limits and crossing dependencies.

At 25 laps and 10 L, first L5 fixes second L15. First L10 permits second L15–L20. The pair L5,L20 cannot be selected. For 10 laps with 10 L and 2 L reserve the reserve-driven window is L2–L9. A five-lap race with 5 L departure and a compulsory L2 visit can arrive with 3 L and add zero. Lane and tyre service still count.

## Service and timing

[windows.py](model/windows.py) also performs a bounded prefix search. Prune by remaining full tanks, maximum funded last stint, reachable next lap, pending fixed visits, forbidden lines and positive voluntary fills. Reprice each addition. Default sums tyre and fuel times, IMSA and NEC take their maximum, then add lane loss. A positive fill q costs base plus (linear × q + quadratic × q²) divided by the applicable rate factor for the pour terms only. The fixed base is paid once. A zero fill has zero fuel time. No rounding before comparisons.

Given complete overall line times, certify the first eligible player line. For prescribed races reaching the cap also ends the race. A timed tie needs an explicit later reference. A lapped prescribed tie needs funding for the strict next crossing. Validate all visits before the nominal line. Compare elapsed times with service only on following lines. When a path changes nominal or funded distance, reassess its entire ledger. The small timed alternatives routine holds the visits fixed and searches for minimum sufficient funding per consistent distance. It cannot approve a changed winner or change Standard's stop count.

**Timed IMSA regression.** Timer 2,500 s, P1 L30 at 2,516.5 s. Player 100 s, 10 L capacity, 1 L/lap, 1 L/s, seven-second tyres, zero lane.

|Stints|Residuals|Adds|Total service|L25|Result|
|---|---|---|---:|---:|---|
|10 + 10 + 5|0, 0|10, 5|17 s|2,517|Finishes L25, five down|
|8 + 9 + 8|2, 1|8, 7|15 s|2,515|Another lap needed|
|8 + 9 + 9|2, 1|8, 8|16 s|2,516|Finishes L26 at 2,616, four down|

The nominal L25 choice with visits L10,L20 has a sustained first loss at L6. Seven stop pairs preserve that 25-lap distance. A schedule buying an extra lap needs its own comparison. The #883 surplus control also verifies that additional funding can delay an earlier crossing enough to finish there.

**A genuine hole without a closed lap.** N=10, C=A=5, b=1, R=1, two stops, 100 s pace. Timed P1 L11 at 1,027 s after a 1,000 s limit. Synthetic service q+q² seconds, no tyres or lane. Fills x and 6−x take 32, 26, 24, 26, 32 seconds as x varies from one to five. Only first **L1 or L5** reaches the flag on L10. The complete schedules are (1,6), (5,6), (5,7), (5,8), (5,9). An initial expectation of two complete paths confused first-lap choices with suffix count. Both algorithms agreed on five and the test now pins every pair. A display of L1–L5 would promise three impossible choices.

## Verification

From this directory use Python 3.12 without optimisation.

    python3 -B model/campaign.py
    python3 -B model/production.py

The first command has no dependencies beyond the standard library. The second uses SDK 8 with SDK Newtonsoft.Json and an offline temporary project. No plugin or hardware required.

1. **Compilation.** Extracted C# 7.3 methods and intact PitServiceTimeModel built in isolated net8.0 Release on SDK 8.0.428 with zero warnings or errors. Synthetic properties replace WPF inputs and rate lookups. Full Windows MSBuild unperformed.
2. **Automated.** 9,574 plans, 250,571 exhaustive combinations, 28,747 complete witnesses and 40,262 prefix projections. 203 projections were disjoint, including constrained inputs. All exact comparisons matched. The independent oracle debits each lap, accumulates supplied fuel, integrates the refuel curve incrementally, processes crossing events chronologically and scans deficits backwards. It compares path keys, per-visit residuals, additions, delays, remaining fuel and sustained events. Grids cover 0–3 stops, short final stints, extra fuel, underfilled departures, near equality, mandatory and closed lines, all three service rules and recovery. The 100,000-lap bounds and 999-stop prefix are analytic controls only.
3. **Static and source integration.** [Production probe](model/production.py) extracts the accepted allocation, crossing, player, service and loss methods. On 1,152 synthetic cases, 1,095 ordinary plans matched, 39 had separate conditional visits and six flagged uncertainty. All 1,140 returned nominal ledgers agreed on visits, fill, service, elapsed time and events. **Twelve additional timed cases returned an error**. They are explicit reproductions, excluded from successful ledgers. [Investigation #979](https://github.com/Lalabot77/LalaRaceAssist/issues/979). No UI, runtime source, project or dependency diff.
4. **Host.** No WPF, SimHub or connected execution. No deployment. Property Snapshot list reviewed: yes, no product exports change. Guide, release notes, parameters, logging and tooltips stay unchanged. Internal research only.

### #979 guard

At equal 100 s pace, 10 L capacity, 1 L/lap, 1 L reserve, 1,000 s timer, P1 finishes on L10. Nominal L5 reserve stop adds 1 L. The strict solution stops at L10 for L11. Replaying against nominal P1 rejects that visit because it follows the finish. The error is reproducible across all three services, two curves and two formation cases. An L5 fill of 2 L covers both lines without an extra visit. In six separate lap-limited ties the accepted solver flags uncertainty, with an earlier same-prefix alternative also feasible. This finding requires a separate policy decision and Windows reproduction. Never substitute these witnesses for accepted Standard. Withhold the range.

### Limits

Inputs are integer units (scale fractional fuel and time consistently) with rational NEC timing. Exact comparisons check mathematics away from floating-point noise. Production retains its own tolerance. The leader stream is supplied, never inferred from a class. Arbitrary changes in pace, penalties, unknown obligations, alternate leadership and pit lane geography are outside the proof. The bounded reference search can be combinatorial. Exceeding 250,000 edges or 100 visits raises an error and discards results. Timed horizon search has a separate budget. Never run either exhaustive method on the UI thread.
