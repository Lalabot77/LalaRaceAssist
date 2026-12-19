# TASK 002 — RACE ENGINEER — Reliability and Operational Acceptance · G

Dependent on [F](README.md). Original head 6bf6f0da8a0db309f7eabd094b1be53124f97705. Historical reconciliation 81e36549dbe3cd32acef182996095694ff498237. The [G card](../2026-12-17_Race_Engineer_Cloud_2/Laptop.md) still applies.

## Class rank and traffic

A frame can lose official rank between 250 ms projections. A directed 1/60 s update with a new frame failed before the correction. The old target indexes survived even with Held context. On loss or rank change the Engineer session now clears race rows and racing emphasis while retaining independent physical markers. Reappearance requires a coherent projection. Source-frame evidence does not establish the ordering inside either historic desktop sample.

Additional negative tests reproduced a same-occupant change to observer retaining Engineer H2H names, duplicate placement of one physical index, and traffic when player progress was unavailable. The correction affects only the Engineer projection. Preserve freshness expiry and #932. No new pause mode.

The [CORE 013 paired comparison](../../Internal/Programme_Consolidation_012/16_Desktop_Acceptance_013.md) found median differences of 0.054 s and 0.074 s across the two narrow rear windows. Spatial gap represents lap-distance separation scaled into seconds. The reference prefers fresh filtered checkpoint timing. Neither measures time to collision. Keep spatial position on the existing ±5 and ±25 scales. Keep the real marker coordinate and threat paint order. A message without a stable identity cannot identify a particular car.

For #904 owner review, evaluate a separate label lane or grouped labels with leaders to the actual coordinates, plus an outlined centre marker with an unobstructed origin. Prioritise verified conflict, then proximity. Test readability with the nearest cars on both sides in dense traffic. Preserve all identities. Measure raw transition to visible withdrawal and recovery on the target device. Proposed budget for discussion is one publication interval plus one measured renderer refresh for new data, with removal at the first available refresh after invalidation. Confirm on tablet before adopting a numerical limit. No geometry, filtering, displacement or label policy change here.

## G · independent laptop evidence

Build-G source 92c5339f108d8bc004733334d4387d374c5da192, Release / Any CPU, .NET Framework 4.8, C# 7.3, assembly 1.1.0.0. DLL SHA-256 4EDF75F9CE54BB0F9A8E931A358305BCF43AA0C25463D6CEE788C21226C12117. Matching Engineer ZIP SHA-256 FCF5D7A3F00266D52A1B6E2E46B17AA349837937524CA30D6B56890EE04F7411. Compare to [A and F](README.md) only where explicitly paired.

* Visual Studio MSBuild Rebuild passed with no warnings or errors. 266 Windows Engineer cases plus 23 packaged driver/Strategy and 17 Engineer expressions, mask and arbitration passed. Strategy passed 865 checks plus 14,976 comparisons. Same Driver runner outcome as F including the two compiled skips and six known #942 results. Supplementary SDK 11 source runs passed 266 Engineer, 64 CarSA and 29 Messaging checks and the Driver source cases under the limitations in the F report. Eight review scenarios passed.
* Compiled WPF edits and navigation, 17 screens, 528 items, five widgets, 274 properties, 20 actions, 369 NCalc expressions, 14 audit tests, nine archives and version checks passed. All 18 reviewed archive values matched, with other JSON and resources preserved. Advisory contracts retain the same six error groups, 23 warnings and 16 informational findings. Seven added RE exports fall in CarOppH2H.
* Safety-G passed 14/14. Drive-G, Off-G and all four Gap-G assembly variants passed with the same observations as F. Independent recorded adapter ran 14,629 samples. Pause2470-G and Pause960-G withdrew at the 2.1 s read, rejected old edits and recovered. Solo-G self P1 fields were null with OUR CAR. Reset-G, Solo-G and R06 selected callbacks produced the same counts as F. Independent synthetic day passed 24 visits and 16 substitutions. These are offline attempts with the same limitations as F. They do not supersede the inherited Solo failure.

### Spot-G rank investigation

The [probe](Probes/RankProbe.cs) replayed the native rank and session clock for every indexed frame of 20260117_205753 over a controlled two-car projection. Five loss intervals are listed inclusive. All 2,535 invalid inputs were −1. The other 91,067 were rank 10.

|First frame|Last frame|First offset (s)|Last offset (s)|
|---:|---:|---:|---:|
|74740|74789|1295.2698375|1296.0864378|
|82684|84351|1431.9141533|1460.4825253|
|84367|84373|1460.7501796|1460.8497012|
|88970|89764|1542.2061982|1555.7942656|
|89870|89884|1557.8570872|1558.0904002|

At 0, 83 and 166 ms initial phases, 93,602 frames per pass included 2,535 unavailable. There were zero stale Ahead.CarIdx reads in the pre-projection loss window or after projection during loss. Five confirmed returns per pass and 5,982 / 5,982 / 5,981 positive publications. The old code failed a directed read between callbacks on 8c9fdc2. This distinguishes a real vulnerable interval from a pure sampling explanation. It cannot resolve which callback a historical CSV cell read. The paired renderer, native rivals and actual device latency are separate gates.
