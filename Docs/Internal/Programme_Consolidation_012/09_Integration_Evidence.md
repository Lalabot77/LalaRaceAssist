# CORE TASK 012 — Programme Consolidation

## Original CORE 012 checkpoint · 17 December 2026

The [CORE 012A rerun](10_Cloud_Closeout_012A.md) resolves the eight fixture errors below. Keep the earlier raw outcomes for comparison.

1. **Compilation.** No VS MSBuild or full LaunchPlugin.sln Release / Any CPU build on Linux. No production assembly executed. No production warning count. Isolated .NET SDK 8.0.428 C# 7.3 builds ran. F emits five CS0649 warnings from deliberately excluded assignments. The old Summary fixture has eight setup errors on D/E/H as detailed below.
2. **Automated logic.** [139 individual suite and mode results](cloud_results.csv) from clean detached worktrees at the [eight stage SHAs](builds.csv). Python 3.12.14 and PowerShell 7.4.13. Four runner controls passed. Removing PowerShell from the available commands returned dependency status 2, then full A and H execution returned 0 with known results visible. No XPASS. A executes accepted source. B–H execute candidate source with unchanged portions where applicable. Model and static results remain separate.
3. **Static and integration.** Scope, merge parents, tree equality, reference resolution, project isolation, manifests, dashboard structure and reviewed ZIP differences checked. Each accepted tree matched its pre-merge tree. No required status contexts or workflow runs reported on the integrated heads. Six known advisory error groups remain. SDK Roslyn parsed 82 production Compile items at C# 7.3 on each of A–H with zero syntax errors. This cannot establish type binding or WPF generation. No hosted gate added.
4. **Manual SimHub.** NOT RUN. No Windows, replay, connected, physical, deployment or operational acceptance. No release. Use [the local task](06_Windows_Acceptance_Task.md).

|Stages|Timing failures of 39,905|Strict writer failures|Shadow assertions passed|Engineer source beyond the common 51|
|---|---:|---:|---:|---|
|A, F, G|7,857|5|12,171|A none, F 209, G 246|
|B|5,113|5|12,171|None|
|C|0|5|12,171|None|
|D|0|0|12,171|None|
|E, H|0|0|24,321|E none, H 246|

All eight matched the CloudFinish fingerprints. A/F/G split into 119 countdown, 11 driver and 7,727 lifecycle failures. B retains 11 and 5,102. Nine math and 36 allowance controls passed per stage. All reproduce the fifth DEBUG assertion failure, explicit zero yields 100 rather than the asserted zero. Leave #901 open. E/H additionally pass 47 live-sampling cases, 46,696 offline release assertions and 4,620 parity checks against D. This does not authorise contingency release.

**Summary discrepancy.** The separate CORE 010 legacy characterization runs on A/B/C/F/G. On D/E/H its temporary project lacks PlannerLiveSessionMatchHelper and the FuelCalcs stub lacks the #971 match snapshot, mode, preset and StandardScenario members. Compiler CS0103 and CS1061 occur before any writer assertion. The helper and members exist in the actual project. Preserve the failed attempt and the legacy tests. Use the #974 adapter with strict real-writer checks against D/E/H. It provides the new green and matching inputs. This does not prove a solution build or settle policy.

**Driver, Engineer and messages.** Identical Driver output across all eight, 20 source passes, one static, six KNOWN #942 demotions. F/G/H also pass eight independent proposal cases. G/H include 64 CarSA and 29 Messaging characterizations. CORE #981 separately returned 10 passes and 10 known with unchanged Messaging sources, including stock pit, yellow, suppression, reset and catalogue cases. Register regeneration was byte-identical. openpyxl warned about validation extensions during read-only workbook access. No workbook saved. The #981 fixture is outside the eight frozen trees. Messaging source and TrackMarkerMessagingModels match the tested branch at every stage.

**Dashboard.** Each stage passed 14 unit tests, nine archive structure audits, manifest and 17-screen / 528-item / five-widget Engineer checks. The manifest-wide contract command returns 1 with three missing ToggleLaunchMode actions, two stale PitExit gap bindings and a VerticalTrafficBar helper mismatch (#943/#944/#950), 23 warning and 16 information groups. G/H increase registrations by seven, from 2,347 to 2,354. No new diagnostic lines. Only the Engineer ZIP changed. Semantic comparison passed exactly 18 reviewed values in four definitions, other resources preserved. G/H verify 274 RE references and 20 local actions. No NCalc or rendering inference.

**Research.** STRATEGY #957 passed 20 model tests, campaign and sensitivity sweeps and the pinned 82e5581 C# defect probe. #974 reproduced five profiles, adversarial classifier checks and historical #972 boundary checks. #980 independently enumerated 250,571 combinations across 9,574 plans. Source probe produced 1,140 nominal ledgers including 39 conditional, six uncertain and 12 separate timed rejections (#979). #982 matched five SHAs, six recordings and 45,694 seconds. CORE #964 passed six independent models and one static test across all stages. CORE #970 sentinels, 36 synthetic envelopes and comparator controls passed. Baseline benchmark completed. #963 parsed 9,543 JS bodies without syntax failures and reproduced the inventory probes and wide CSV controls. No host performance claims.

**Contracts.** Property Snapshot list reviewed: yes, with reason. ResolvePropertySnapshotGroup still routes RE, Race and RaceFinish to CarOppH2H, Fuel, Strategy, MonitorSystem, Pace and PreRace to FuelStrategy, Pit and PitExit to PitPitExit, MSG and MSGV1 to MessageSystem, ShiftAssist and LeagueClass to their own groups and fallback to RawDebug. RE additions on G/H are covered. No new public shadow or main export, log, action, tooltip, user workflow or package contract. Changelog internal only. Root release notes stay unchanged.

## Resume

Fetch origin, read #881 and inspect full worktree status. Pin [#985](https://github.com/Lalabot77/LalaRaceAssist/pull/985) at e59153aa, recheck later main against A and record exact differences. #981 merged at 7e0c5fef. Check RACE ENGINEER Cloud Package 3 and #983 for movement. Next run the [protected Windows campaign](05_Consolidated_Verification_Matrix.md). Keep the last installed DLL and user evidence private. No production candidate merge is authorised.
