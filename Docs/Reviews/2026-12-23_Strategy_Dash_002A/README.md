# TASK 002A — DASH — Main Screen Visual and Functional Baseline

**Partial · idle verified, replay blocked pending supervision.** UKSIM desktop, 23 December 2026. [Tracker #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [Rendering #904](https://github.com/Lalabot77/LalaRaceAssist/issues/904)

[Download the mobile review and individual images](DASH-002A.zip) · [Self-contained HTML](Review.html) · [Checksums](SHA256SUMS.txt)

Open Review.html in a browser. Checksums cover the archive contents using LF text endings. The phase selector covers all 20 requested contexts. Idle has a WPF pair. The other 19 have **no runtime captures**. Their 38 diagrams use the accepted item bounds and touch regions. Each comparison includes source conditions, recording cues, limitations, recommendations and a decision for review. No sample was substituted for a running screen.

## What changed on screen

One press in the second window changed the mode label in **both** WPF windows. The unpressed window showed the new choice too. SimHub recorded one action at 21:06:49.980 UTC. Independently selectable devices will need local presentation state. Reusing the same [persisted toggle](https://github.com/Lalabot77/LalaRaceAssist/blob/f32564950c124cf0f3991f567d3dce7843625754/LalaLaunch.cs#L165-L175) would preserve the coupling. The two windows tested the shared idle role only.

|Basic · SIMPLE|Advanced|
|---|---|
|[![Basic idle](images/idle-simple.png)](images/idle-simple.png)|[![Advanced idle](images/idle-advanced.png)](images/idle-advanced.png)|

|Original resolution · WPF|UTC on 23 Dec|Context and limit|
|---|---|---|
|[Basic · SIMPLE](images/idle-simple.png) · 1920 × 1080|21:01:58.945|Shared idle role. Inspect mode and health.|
|[Advanced · ADVANCED](images/idle-advanced.png) · 1920 × 1080|21:01:38.527|Shared idle role. Inspect mode and health.|
|[Window A · before](images/idle-a-before.png) · 800 × 408|21:06:40.365|Compare with the other window at the same step.|
|[Window B · before](images/idle-b-before.png) · 800 × 408|21:06:40.478|Compare with the other window at the same step.|
|[Window A · after](images/idle-a-after.png) · 800 × 408|21:06:50.949|Compare with the other window at the same step.|
|[Window B · after · touched](images/idle-b-after.png) · 800 × 408|21:06:50.826|Compare with the other window at the same step.|

The first single-window press logged Advanced=False at 21:01:47.105. In Live with no game the property viewer then showed SessionType 0, ActivityPhase 0, StrategyDash.Phase 0, SIMPLE, Fuel.ObserverUnavailable false and Fuel.IsPitWindowOpen false. Two windows later showed SIMPLE together before pressing B. The 62% automatic brightness setting was retained. The source selector still said LIVE without a running session. These are desktop observations. Touch on a 7-inch tablet, landscape S23, in-game return routes and web clients remain open.

## Static review

* The [accepted export](https://github.com/Lalabot77/LalaRaceAssist/blob/f32564950c124cf0f3991f567d3dce7843625754/Dash%20Files/Lala-Strategy%20Dash.simhubdash) has 19 definitions, 47 screens and 2,212 items. Basic has seven ActivityPhase visibility formulas. Advanced has zero. Both use numeric session gates outside Race. Advanced combines the unqualified session name, legacy phase, raw state, timer, stops and remaining stints. See the [presentation catalogue](https://github.com/Lalabot77/LalaRaceAssist/blob/f32564950c124cf0f3991f567d3dce7843625754/Docs/Subsystems/Dashboard_Management/Dash_Integration.md).
* Verify unclassified 400, negative time at green, status during pit exits, observer withdrawal and finish recovery before migrating Advanced. A zero fuel-stop value does not guarantee a valid 410. The stable pit-window label and the [selected-burn markers](https://github.com/Lalabot77/LalaRaceAssist/blob/f32564950c124cf0f3991f567d3dce7843625754/Docs/Subsystems/Strategy/Fuel_Model_Subsystem.md#7-pit-window-state-machine) have different meanings.
* Check the Advanced source and repair controls sharing a rectangle when the two parent conditions overlap. Check debrief versus title hit testing. Static overlap cannot establish an intercepted input. Preserve operation ownership and the solo qualifying Rejoin exclusion.
* [#943](https://github.com/Lalabot77/LalaRaceAssist/issues/943) and [#944](https://github.com/Lalabot77/LalaRaceAssist/issues/944) account for the five invalid sites. Preserve [#950](https://github.com/Lalabot77/LalaRaceAssist/issues/950) and [#960](https://github.com/Lalabot77/LalaRaceAssist/issues/960). Nothing was fixed or re-exported.

## Verification and recovery

1. Visual Studio 2022 MSBuild 17.14.60 rebuilt LaunchPlugin.sln Release / Any CPU from [accepted main](https://github.com/Lalabot77/LalaRaceAssist/commit/f32564950c124cf0f3991f567d3dce7843625754), .NET Framework 4.8, C# 7.3. No errors or warnings reported. Thirteen generated WPF sources.
2. Dashboard contract fixtures passed 14/14. ReplayGuard self-test passed. No calculation changes or business-logic suite.
3. ZIP integrity, navigation and structural audit passed. Advisory contract scan returned 1 with three Strategy error groups, ten warnings and six informational groups. The mobile document passed navigation, zoom and overflow checks at five viewport sizes. Property Snapshot list reviewed: yes, existing RawDebug session and activity grouping unchanged.
4. Licensed SimHub 9.13.11, non-elevated, loaded v1.1. Strategy 1.1.1 installed, bundled and available versions agreed. No binding errors seen in the idle log. No connected session. No replay or automated capture started. The [single-pass procedure](https://github.com/Lalabot77/LalaRaceAssist/blob/f32564950c124cf0f3991f567d3dce7843625754/Tools/Snapshot/README.md#one-guarded-test-pass) requires supervision. Reconfirm exclusive access and the local backstop before playing.

The tested assembly was 1.1.0.0. All 79 accepted dashboard files matched in the closed-host test setup. The local definition was different, including both Observer objects absent. After normal exit, the pre-test DLL and definition were restored with the changed settings and backups. All 3,236 protected files and the two-root snapshot manifest matched. Original images, logs, settings and recovery data remain private.

|SHA-256 identity|Value|
|---|---|
|Accepted package|`d257ca3f138e676a98d1ad7c1352d53f6fed84d35d0b1709abed07e9db5cc673`|
|Tested definition|`7c17d17cfd523ba0aec9d341690c2eb31a0e6a7158aacb00b121cc508749c477`|
|Accepted-main DLL|`75154d71f138c1ea2c3d596fd225ef1da2194a64100856705ad13d3862ff53a8`|
|Installed DLL before and after|`12a6a9b4790daaca08aded688182ef31a2d080e380fe7b5c2990e16125904b45`|
|Local definition before and after|`1fd8765f2581d2d618c92c9ee6d105f131bc04ff9b3942a4458f7b3878f78c7f`|

Review evidence only. Exclude from production packaging. Retain the original DASH 001 inventory and this partial record for the supervised follow-up. No behaviour, candidate, dashboard package or release change.

RETURN TO: Lala Dashboard Development
