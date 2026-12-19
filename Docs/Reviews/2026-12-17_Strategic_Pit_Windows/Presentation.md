# Planner presentation and future constraints

Research only · [#921](https://github.com/Lalabot77/LalaRaceAssist/issues/921) · [#907](https://github.com/Lalabot77/LalaRaceAssist/issues/907)

## Keep #914 intact

The accepted FuelCalculatorView.xaml places StintSummary above a 96-unit maximum-height ScrollViewer containing the wrapped 13-point StintDetails. The passive simulator has a separate expander below. DescribeStrategy builds the details. Keep the summary fixed, existing service quantities, singular stop labels, button order, simulator expansion and LIVE/MANUAL input ownership. Add one compact text line under an existing stop **inside** the details. Keep current top-level lapping information. A per-stop event is the nominal sustained P1 deficit nearest this window. Do not imply that moving the visit leaves it fixed.

Example text, with the original fuel and service lines retained in the real view

    80 laps · 1 stop                          [fixed summary]
    --------------------------------------------------------
    STOP 1 · planned L44                      [scrollable]
    Feasible L36–L44 · nominal lap loss L38

    STOP 1 · planned L42
    Feasible L39–L42 · nominal lap loss L38 (before)

    STOP 1 · planned L10
    Feasible L5–L10
    STOP 2 · planned L20
    After L10 · feasible L15–L20

    STOP 2 · after fixed L5
    Feasible L15 only · nominal lap loss L18 (after)

    STOP 1 · planned L5
    Feasible L1 or L5 · other laps change finish

    STOP 1 · planned L10
    Window unavailable · finish cover unresolved

The conditional examples illustrate later stages. The 80-lap illustration uses the supplied L38 marker. Its position is relative to the printed range. The synthetic service replay moves that first sustained event earlier when pitting on L36. A lap loss means P1 has completed an extra crossing, with no inference about an entire class. Never highlight a preferred lap.

* If no stop is required, omit the window entirely. On a transient invalid plan clear the previous range and event.
* For a supported complete schedule display singletons, contiguous spans or small disjoint spans joined by “or”. If they do not fit, use “Separate feasible laps · details unavailable” until a tested exact representation exists. Never collapse a hole to min–max.
* Keep “No feasible schedule under these constraints” distinct from insufficient evidence. Current Standard rejection stays authoritative. Omit the new detail where a solver-owned error is already visible.
* Validate narrow widths, long plans, scaling, keyboard scrolling and simulator collapse. Repeat the #914 41-minute → 25-lap change at 100 s, 3 L/lap, 78 L, 1.5 L formation and 4.5 L reserve. Keep the replacement summary visible and avoid moving the reader during routine LIVE updates. No extra configuration or automatic action.

## #907 · phased proposal, subject to later approval

1. **Reference.** Standard remains a read-only answer from FuelCalcs. Store no alternatives in #921. A later planning-only experiment can clone a coherent snapshot of effective race, weather, tank, pace, burn, formation, reserve, regulations and timing. Identify changes in any source and invalidate stale previews.
2. **Constraints.** Represent a proposed departure before formation. Specify minimum versus exact visit counts explicitly. Preserve required tyre-only visits when fuel addition is zero. Bind manual stint lengths to ordered completed laps. A locked addition is litres to add, distinct from desired departure fuel. Reject overflow, negative residual, fractional laps, late service and contradictory locks. Never dump fuel or silently shorten a locked stint. A prefix alone cannot certify later locks.
3. **Alternatives.** Evaluate A/B/C independently with the same underlying solver and backward feasibility evidence. Preserve the accepted unmodified reference alongside them. Recompute every path from its own residuals and service, including terminal reserve and strict coverage. Distinguish infeasible, unknown and changed-distance results. No automated search for a fastest plan.
4. **Comparison.** Only compare elapsed times directly on equal distance and equivalent conditions. Otherwise show separate nominal/funded distance, expected deficit, fuel supplied, residual, visits and losses. Do not monetise an extra racing lap as a time saving. Changing one trial must leave the other two and #884 untouched.
5. **Possible later UI.** Review an optional advanced dialog with an explicit discard path and synthetic examples before considering persistence. A trial cannot mutate session detection, stored presets, Standard, PreRace intent, runtime windows, pit commands, Summary or Engineer. Any future promotion into another owner needs separate approval and integration tests.

Owners still need to decide exact versus minimum mandatory visits, qualifying service, permissible manual fills, error treatment and persistence. The #921 initial task needs none of those controls.
