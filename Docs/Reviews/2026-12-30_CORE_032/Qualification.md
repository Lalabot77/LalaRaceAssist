# CORE 032 · Offline qualification

[Contract](README.md) · [Source authority](Authority.md) · [Dashboard briefing](Dashboard.md)

**PASS for the scoped offline checks. Native evidence and production gates remain open.** Synthetic frames, public source and repository documentation only. The fixture is outside the plugin project. No candidate file, executable package, runtime property or private telemetry is included.

## Four verification levels

|Level|Executed in Cloud|Limit|
|---|---|---|
|Compilation|.NET SDK 8.0.428, isolated Release C# 7.3 probe, 0 errors and 0 warnings. Both #1046 CloudFinish builds had 0 errors and 12 CS0649 warnings each from unassigned fixture fields.|No production change. No Windows VS MSBuild, .NET Framework 4.8 WPF build or DLL qualification.|
|Automated logic|#1046 original 39,905/39,905 (247 countdown, 17 driver, 39,641 lifecycle over 480 variations) and 121/121 integrity assertions passed. 12/12 additional pinned projection controls, publication probe, original and revised header cases and 14/14 main dashboard contract unit tests passed.|Selected extracted methods, controlled inputs and synthetic publication. No production header exists. No Summary writer acceptance, full candidate suite or live scoring proof.|
|Static and integration|Verified pinned main and PR heads, runtime source comparison, existing Dashboard/Fuel/Engineer paths, Snapshot grouping, #1053 package hashes, 44 DEV pairs and 44 fixed PREVIEW pairs. Inspected changed paths, local links and whitespace.|No production integration. #1053's wider advisory errors, historical render, safety and package gates remain as reported. No new full package certification.|
|Manual SimHub|Not performed. Cloud offline scope only.|No desktop, laptop, device, host, replay, connected test, installation or deployment. No installed DLL assertion. UKSIM discovery and renderer verification remain required.|

## What passed

[run.py](run.py) reads the pinned Git objects. It extracts the original 005B and 005C expressions from native archives, executes unchanged `verify.cjs`, then instruments its input boundaries **in memory**. Original assertions remain active. This retains undefined, NaN, Infinity and delayed frames. [contract.cjs](contract.cjs) independently checks the proposed fields and one-read view against the historical outputs with only the locked wording changes. Each unique Main case is compared once and counted for its two historically verified modes. Fixed examples are matched to revised cases by layer. The fixture leaves existing non-race rendering to the original package and asserts an empty race publication there.

|Fixture family|Observed result or explicit reconciliation|
|---|---|
|Historical 005B defect and 005C coverage|Reproduced unavailable normalized laps and near-24-hour raw time on the old pair. 248 original mode/pair evaluations passed. The historical build still contains the rejected wording. No claim it already meets the decision.|
|Locked expectations|248 revised equivalents, **60 changed**, 188 unchanged. `TO N LAP CAP / TIME?` becomes `LEFT OF N LAPS`. `LAP CAP / TIME?` becomes `LAP CAP`. Remove the suffix from utility limits. 2 of 7 Session calls change. 6 of 44 fixed pairs change, grid, formation and Single in each mode. All other expected pair values and existing selector assertions stand. Historical 1000-second “dual” has no proof input and remains lap-only visibly.|
|Session routing|PreRace 10/100, grid 110/120 and formation 200 publish schedules only. Active 400–430 race categories, pit and out-lap keep the correct basis. Non-race and qualifying singular/plural controls unchanged. Observer, unknown session, game off, mismatched race gate and Finish routes preserved. Phase 800 routes to Finish even before a player snapshot. No synthetic driver crossing.|
|Lime Rock, delay, lapping|26 at green and 19 at lap seven. Repeated 19 held only on fresh samples. 26, 25, 19, 19, 18, 1, 0 passed against conflicting normalized and player progress. Valid 1 and 32766 caps. Invalid Ex or missing native input leaves cap visible even with a plausible short, normalized or forecast value.|
|Time and rule controls|20 minutes and 14:15, 59.1 → 01:00, 24:00:00, 25:01:01 and 167:59:59. Same raw mixed frame with synthetic ceiling, dual and missing/conflicting proof yields the three [specified outcomes](README.md#decision-in-the-reference-case). A short ceiling also stays hidden. This tests conditional support only.|
|Invalid and partial|Missing flags stay unknown. Wrong types, null, bad units, fractional laps, unlimited sentinel, range violations, mismatched phase, invalid aliases and conflicting fields rejected. Confirmed dual retains independent time on lap loss and independent laps on clock loss. No replacement with integer forecast, 20.6, 0, player count or normalized data.|
|Expiry and finish|Initial zero without proof gives no countdown. Phase 2 plus zero permits 00:00. Phase-only rebound and negative controls blank the timed Final. Proven zero survives replacement and a requalified observation with a restored lifecycle latch. A clock regression cannot erase an independent counter. Ex continues 19 → 18 → 17 after zero, class-only snapshot does not end it. State 5/phase 3, including pit, suppresses remainders despite positive post-flag time. Driver latch, player snapshot, cooldown and rejection of terminal regression covered.|
|Identity and recovery|Model supplies mode, positive/temporary scope, loss, same-value recovery, change, reset/reconnect, backwards seek and forward discontinuity. Retired tickets rejected. New observation gets new epoch and revision 1. No revision change on unchanged rounded value. Withdrawal and recovery increment. Older same-epoch order rejected. These are simulated lifecycle inputs, not actual DataCore detection.|
|Version and compatibility|One getter call. Missing or throwing old getter, empty, malformed, missing required fields, unsupported version, invalid counters, unsafe revisions, wrong source and illegal phase combinations withdraw. Additive unknown key ignored. Historical JS passed both without the property and with an extra unsupported v2 value available. No host compatibility claim.|
|Independent fuel path|[Probe.cs.txt](Probe.cs.txt) compiles unchanged #1046 FuelProjectionMath. At 19 laps, 500 s can select clock at 50 s/lap and laps at 25 s/lap. Changing pace cannot change event rules. Projection permits a positive normalized fallback, 20.6 driving laps, and a residual lap horizon after flag. Official fields never adopt those policies.|
|Publication|One writer, four readers, 10,000 synchronized races between read and replacement, 40,000 reads. Every value was the complete previous or current immutable string. A forced write between two independent reads returned different revisions. No claim about source atomicity, Jint caching, callback ordering, paused readers or device paint.|

### Cost and safety

One illustrative Release run serialized 10,000 synthetic DTOs in 41.1 ms with SDK Newtonsoft.Json. Last payload 192 ASCII characters, mean allocation about 1,919 bytes per serialization including the anonymous object. Node 24.22.3 performed 100,000 reads with parse and validation in 111 ms. These are warm process observations, variable by run. No plugin callback, SimHub bridge, .NET Framework GC, Jint, GPU or network cost was measured.

Evaluate evidence on every callback, compare typed fields before allocating JSON, serialize only semantic changes. A continuously advancing whole-second clock typically changes once per second. A lap-only value often changes only at scoring lines. Immediately publish any withdrawal, transition, counter, basis or validity change. At an illustrative 60 callbacks/s the measured allocation would scale to about 115 kB/s if serialized every tick versus roughly 1.9 kB/s at one change/s. Getter reads should only check current authority and return a cached reference. No side effects, extra background service or per-getter JSON.

One visible unit evaluated at 20 Hz would parse 20 times/s. If all 44 pairs were evaluated as independent lines at 20 Hz the upper example is 1,760 parses/s before the utility, per package instance. Neither frequency nor hidden evaluation is established. Measure actual callbacks, parse counts, p95/p99 latency, allocations, GC, stale cutoff, hidden layers, Snapshot and multi-client load. Test changed-only versus typed access on the target before setting a budget. Do not trade immediate withdrawal or zero for throttling.

## Reproduce

Use a trusted repository with Python 3.12, Node 24 and .NET SDK 8.0.428, including the SDK's own Newtonsoft.Json. Make the pinned objects available first. Run from the repository root. Git archive below is a disposable copy of #1046, never a checkout onto a candidate branch. Use a fresh scratch path and retain no generated project in the tree.

```sh
git fetch origin refs/pull/1046/head refs/pull/1053/head
python3 -B Docs/Reviews/2026-12-30_CORE_032/run.py
python3 -B -m unittest discover -s Tools -p test_dashboard_contracts.py
scratch=$(mktemp -d)
git archive 33c99a8b333f0ee0675992e7e2e2e3b6263d436c -- '*.cs' Tools/CloudFinish | tar -xf - -C "$scratch"
python3 -B "$scratch/Tools/CloudFinish/run.py"
python3 -B "$scratch/Tools/CloudFinish/run.py" --integrity
```

The pinned [source identities](Authority.md#baselines-and-evidence-levels) are required even if a branch advances. The runner supports `--dash-only` and `--probe-only`. It executes code from trusted revisions. No packages are installed by the runner. For private native verification follow the separate [UKSIM plan](Authority.md#required-uksim-evidence).
