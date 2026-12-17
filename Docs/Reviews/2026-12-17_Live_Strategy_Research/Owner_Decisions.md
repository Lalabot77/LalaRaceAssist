# Design review and provisional decisions · phase 11

## What dominates error

[Paired experiment](model/sensitivity.py) uses 4,536 deterministic synthetic cases per row. With 1 or 3 completed laps difference, 9 phase pairs, 3 paces per car, 7 horizons and a 2×2 delay grid, the event queue supplies the actual schedule. P1 is delayed now by 0 or 70 s, player by 0 or 20 s after its next crossing. Results are for **nominal distance**. No real-world frequencies or probabilities can be inferred.

|Forecast|Mean absolute error, laps|Under|Over|
|---|---:|---:|---:|
|A, 0 s allowance|0.8763|4445|71|
|A, 50 s|0.4623|3497|897|
|A, 100 s|0.3485|1755|2441|
|B, current phases|0.2220|338|669|
|B plus known player service|0.1731|389|396|
|C exact future service|0|0|0|
|C with P1 pace 1% slower|0.0340|58|96|
|C with a spurious 70 s P1 delay|0.3329|771|739|

A is the **running handoff formula** under three supplied allowance assumptions, not execution of FuelCalcs or a replay of actual plan inputs. C with exact future inputs is a consistency control. Real future service is unobservable. B plus known player service reduces average absolute error here but has 51 more short forecasts than B. Assuming an extra P1 delay can even shorten the race if a crossing moves from before to after expiry. Do not select a supposedly conservative direction of delay or pace. Evaluate plausible **both-sided** alternatives and inspect the largest credible distance. A continuous interval can contain a worse case than its endpoints when a line changes. Include adjacent sides of intervening expiry and player crossing thresholds or mark unresolved. If capacity cannot fund the upper branch, never claim safe or quietly add a visit.

The 306.00→306.01 s boundary in scenarios.csv adds one nominal player lap at 90/100 pace with no P1 delay. The numerical tolerance does not cover a real 500 ms tick. Stable projection rounds pace to tenths, so even ±0.05 s/lap can shift arrival by ±5 s over 100 laps. Fractional progress is track distance, while time and fuel through slow and full-throttle sectors vary. Near the line use real crossing evidence. Treat just enough fuel and newly changed pace as uncertain until demonstrated.

## Decisions for review

|Decision|Working choice and rationale|Alternative and cost|
|---|---|---|
|Finish validity|#887 explicit format and positive countdown history or independent proof. #886 preserve first driver event and withhold early diagnostic. Keep class timing independent.|Using state 5 as the driver event is early. A late zero read without history cannot establish the origin. Mark unavailable.|
|Live authority|Shadow B with trusted outstanding player service. Add verified P1 commitments only, compare scenarios. Invalid → lower-confidence A for continuity, no release authorisation. Reacquire after coherent samples.|Predict all rivals and hidden service to catch leader changes. Too little reliable opponent evidence, particularly multiclass. Unknown third-car risk remains.|
|Last fill|Fund credible upper same-visit coverage after replay, separate optional reserve and conditional extra-visit exposure. Retain obligation until positive evidence of compliance.|Always add a lap can force unnecessary stops. Pure nominal can strand the car. Confirm funding policy and uncertainty bounds with first-line replays.|
|Release time|Player finish including service, same elapsed basis for both formats. Dynamic two fresh eligible ticks and immediate invalidation. Hold transaction once in service.|Advertised timer opens earlier. A latch can stay open outside a revised boundary. Confirm elapsed green and late-join eligibility.|
|Saving|Two supporting fresh accepted laps out of at least three and a guarded matching profile bound when available. Unknown → no assurance, keep recovery options.|A session minimum or 3% guess can cancel a necessary stop. Stricter all-lap evidence misses real opportunities. Confirm measured repeatability and noise margin.|
|Compulsory service|Independent obligation and completion evidence. Unknown compliance blocks a definitive no-stop verdict. No automatic inference from planner totals or observed trips.|Blind decrement misses zero-fuel or unqualified visits. Identify authoritative competition rules before activation.|
|Summary|Review real green, partial sessions, key churn and v2 evidence separately. Keep unsupported actuals absent.|Retrofitting missing history risks plausible but false start and finish values. Confirm replay row/trace retention.|
|Windows|Fixed-count conditional feasibility with gaps and verified suffix, beginning with one visit.|Independent ranges and general optimizers misrepresent constraints or add cost. Set manual constraints with #907 first.|

## Cost and failure policy

A constant number of current streams and fixed visits costs O(1 + visits) per forecast. No update-thread history scan or per-frame planner run. Minimum of three 10,000-call Python trials on this Linux instance measured about 11–14 µs per direct call for 600 s and 24 h horizons with one player delay. Validation and allocation in the Windows host are unmeasured. The reference event loop scales with crossings, bounded at 300,000 groups. Exhaustive suffix enumeration scales combinatorially. Keep both offline. Validate finite values and range before any conversion to integer or time span. Avoid comparing formatted outputs. Guard command rounding separately.

Use existing session ownership, stable observation windows and driver controls. Recover dynamically from missing signals without refreshing unrelated profiles. Withdraw stale optimism immediately and delay favourable changes until corroborated. Do not resurrect obsolete transactions or suppress safety messages because a plan says zero. Keep disagreements explicit, including different PLAN requests versus LIVE evidence, and keep the prior handler available for rollback while measuring in shadow. No new public property, toggle, optimizer, parallel caches or Engineer logic proposed.
