# Cloud and local verification · phase 13

Checked the analysis branch against 82e5581e8e8d0bc0b721d8676001c3b5abed3e03. Version history and prior results in RepoStatus are context only. Research is internal, no release packaging or operational installation. No secrets, user telemetry or local presets required.

|Level|Task 013 result|
|---|---|
|1 Compilation|**Production not performed.** Linux has no Visual Studio MSBuild, .NET Framework 4.8 WPF tooling, x86 SimHub dependencies or PowerShell. No solution build diagnostics. Disposable .NET 8 subset compiled Release / C# 7.3 with zero warnings and zero errors. Python syntax checked separately.|
|2 Automated logic|**Passed for Python and isolated C# baseline characterisation. The probe deliberately asserts observed defects.** See [campaign](Independent_Test_Matrix.md). No execution of LaunchPlugin.dll. Tools/Test-Strategy.ps1 requires x86 Roslyn plus Release assembly, PresentationFramework, SimHub.Plugins and GameReaderCommon. Engineer tests also depend on assembly/NCalc or WPF. No production retargeting.|
|3 Static and integration|**Portable checks performed.** Manifest and structural dashboard audits, source and history inspection, project isolation, CSV source mapping and selected packaged guards. Isolated real Summary CSV and trace writer exercised with synthetic inputs. No host expression evaluator, device, deployment or profile persistence integration test.|
|4 Manual SimHub|**Not performed.** Explicitly excluded. No Windows access, replay, connected session, profile writes or pit commands. Runtime evidence is necessary for later behavioural acceptance.|

## Reproduction from repository root

```sh
python3 -B Docs/Internal/VersionManifestAudit.py
python3 -B Tools/Audit-Dashboard.py "Dash Files"/*.simhubdash
git diff --check 82e5581
git diff --name-only 82e5581
cd Docs/Reviews/2026-12-17_Live_Strategy_Research/model
python3 -B static_checks.py
python3 -B -m unittest -v
python3 -B campaign.py
python3 -B sensitivity.py
```

Version audit passed with no version discrepancies. Dashboard structural audit returned zero across all nine top-level packages. Project contains explicit includes, .NET Framework 4.8 and C# 7.3. No project items added. Review material lives only under Docs/Reviews. Property Snapshot list reviewed: yes, with reason. No exports or behaviours changed. ResolvePropertySnapshotGroup at LalaLaunch.cs 16611 keeps Fuel, MonitorSystem, Pace, Strategy and PreRace in FuelStrategy, Race/RaceFinish and RE in CarOppH2H, Pit in PitPitExit and MSG in MessageSystem. Recheck these groups on future semantics changes.

## Additional isolated C# evidence

A later cross-check of concurrent draft #956 suggested a viable disposable compiler. Installed the Microsoft Linux x64 SDK 8.0.428 in workspace scratch, SHA-512 checked against the official builds metadata. No solution, dependency or deployment changes. To reproduce with SDK 8.0.428 available on PATH, run `python3 -B probe.py` from model in a checkout retaining the baseline Git objects. [Runner](model/probe.py) creates a temporary console project with no package feeds and references the SDK's Newtonsoft.Json. [Fixture](model/Probe.cs.txt) remains plain text in the repository. Compilation uses `dotnet build -c Release --disable-build-servers` for that subset only. The first sandbox attempt failed to initialise the NuGet migration mutex. Approved execution succeeded.

The runner reads nine unchanged source files and exact timing excerpts by line range from Git object 82e5581. These include UpdateFinishTiming, ResetFinishTimingState, ComputeObservedExtraSeconds, MaybeLogAfterZeroResult, leader and flag helpers. Stand-ins provide host reads, properties, logging, role, planner fields, class lookup and snapshot reset. No DataUpdate loop, real profile, UI, full FuelCalcs, event ordering guarantee or simulated class transition. The real SessionSummaryRuntime, SessionSummaryLogger, SessionFileManager, trace and snapshot models write to temporary storage. It is a characterisation of specific code paths. A passing reproduction includes undesirable baseline behaviour.

* Re-evaluated the four DEBUG projection cases outside DEBUG. Three match. The last returns 100 against the source assertion of zero. The DEBUG executable itself was not run. Stint wrap 0.5 and service Default/IMSA/NEC 15/8/16 s passed.
* Synthetic state 4 with −1 → phase 2 and likely with no origin, 1197.3 → phase 1. Positive 1→0.4 after a lap latches origin in phase 1. Leader state 5 at +38 emits early result. Checkered at +44.2 and again at +156 overwrites timing. Active snapshot defers internal identity reset until running. See [actual row results](Finish_Detection_Review.md).
* A passing isolated CSV test differs from running the full Tools/StrategyRegression.cs fixture. Its CheckSummary uses a calculated planner and redirects a writer separately. The probe instead injects synthetic planner fields, calls the real timing and summary paths and independently parses files. Verify under Windows before runtime acceptance.

## Local matrix for a later authorised task

Use contract §8 and [replay procedure](../../Internal/SimHub_Replay_Testing.md). Discover Visual Studio MSBuild with vswhere. Rebuild LaunchPlugin.sln Release / Any CPU, record command, version, SHA-256, warnings and errors. Run Tools/Test-Strategy.ps1 against clean accepted and candidate Release assemblies, full and TimedOnly as needed. RepoStatus #936 records 865 assertions and 14,976 paired comparisons historically. Compare individual results and diagnostics. Run Tools/Test-Engineer.ps1, Test-EngineerDashboard.ps1 and Test-EngineerView.ps1 under their supported host prerequisites. Use isolated data, verify backups and installed hashes, retain evidence privately, compare legitimate learning separately, close test windows and stop playback. Record each as PASS, FAIL, PARTIAL or UNCERTAIN. Leave unattempted cases marked unperformed.

|Case|Windows isolation and continuous 1× replay|Connected evidence still needed|
|---|---|---|
|#887|20261005_104221 first 60 s, 20261005_101106 transition. Capture raw property type, source and presence, definition, origin, state, flags, completed count, phase, likely and warning log around −1→1197.3 and expiry.|Real grid through green, sparse zero, recovery, late join, timed and lap-limited. No negative-only end phase.|
|#886|Zandvoort through L12 and next crossing, Imola and Algarve first finishes. Align timestamps, derived leader, class and overall, actual driver, snapshot, first result log and one callback. Test key loss, next race, rewind and restart separately.|Official winning and player line order, class leader difference, delayed flags, finish with authority change.|
|#919|Read actual 30-field v2 rows from two races, missing plan, zero and positive forecast, true green, pre-grid edits, MANUAL mismatch, replay and late join. Reconcile starting + added − remaining, elapsed, trace last lap and file separation.|Verify genuine green, caution restart, Race→Race and incomplete-session eligibility against official laps and stops.|
|#911|Capture synchronised indexed lap, phase, pit status and held pace ages. Compare A/B/service bracket at final commitment to actual first finish. Repeat wet transition, wrap, retirement and disabled role.|Multiclass and P1 change, player leads, lapped, near-two-lap exposure and real service over zero. Record underfuel risks and recovery time.|
|#912|Reproduce four example durations and 50-minute join, reserve modes, known and unknown saving, noisy fuel and missed service. Compare per-mode windows and target versus effective command.|Validate MFD, Push/Norm/Save, standby, PLAN/LIVE, maximum override, fuel-off, actual delivery and mandatory visit even when reserve released. No observer commands.|
|#921|Assert ledger, suffix witnesses and schedule-specific timed finish. Inspect WPF invalid and recovery behaviour and unchanged tactical markers.|Only for related live handoff regressions. No automatic recommendation.|

Trace the frame preceding and following each change with a matched session marker and continuous playback. Keep wall time distinct from session elapsed. Do not pool historical traces with a different assembly or infer connected behaviour from playback.

Selected checks adapted from Tools/Test-EngineerDashboard.ps1 passed in Python. The Strategy target expression honours observer and input validity. The Engineer package has 17 unique root screen IDs including foreground, and inspected root/traffic actions stayed local with no simulated keys. A token scan of Fuel, Race, RaceFinish, MonitorSystem and PreRace returned 106 distinct names in Strategy, 38 in Driver and only Race.PlayerClassFieldSize in Engineer. Strategy references EndPhaseText, selected markers, target validity and refuel advice. Driver references stable laps, ByFuel and tactical window. String presence cannot establish active visibility or successful formula evaluation. The Summary source check found 30 header/value entries and forecast/actual deficit mapping at positions 12/28. The first link check identified this report as pending. After creating it, relative links and Python syntax passed.
