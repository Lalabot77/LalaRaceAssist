# TASK 011 — Verification and reproduction

Baseline 57be68e, Linux Cloud. Internal advisory checks only. Use a full-history checkout including the historical catalogue objects. Run from the repository root.

```sh
python3 Tools/Test-Messaging.py
python3 Tools/Audit-Messaging.py
git diff -- Docs/Internal/Audits/Messaging_Recovery_011/Register.json
python3 Tools/Test-Driver.py
python3 Tools/test_dashboard_contracts.py
python3 Tools/Audit-Dashboard.py --contracts
```

The first command needs Python 3.9+ and .NET 8 SDK on PATH. The second also needs openpyxl and reruns the first fixture, then rebuilds only Register.json. It reads historical cells without saving workbooks. openpyxl warns about unsupported validation extensions. No Excel validation logic is executed. Rules, token annotations and availability classifications are manually reviewed against MessageEvaluators and SignalProvider. Re-review on source changes. The script validates key uniqueness on these ASCII IDs and joins historical mappings. It is not an admission validator for user data.

## Verification levels

1. **Compilation.** Disposable net8.0 fixture compiled with SDK 8.0.419 and C# 7.3, zero warnings and errors. No Visual Studio MSBuild or installed SimHub on this host. LaunchPlugin.sln Release / Any CPU, WPF and Framework 4.8 compilation unverified. No production DLL executed.
2. **Automated logic.** [Results.tsv](Results.tsv) has 20 unchanged-source cases, 10 PASS and 10 KNOWN, zero mismatches. KNOWN asserts a specific current outcome and fails if it changes. It does not approve the behavior. An initial Blue Flag expectation targeted Msg in error. Stock enables Lala only. Final assertions require the exact Lala ID and empty Msg. Task 008 controls also returned 20 source passes, one static pass and six known #942 demotions. No independent model used for MSGV1.
3. **Static and integration.** Project includes, host registration, poll/reset paths, action fan-out, register joins, package expressions and inventories inspected. Task 007's 14 tests passed. Its six-package audit retains six error groups (ToggleLaunchMode on three surfaces, two Strategy PitExit names, VerticalTrafficBar version), 23 warning and 16 information groups. No new package edits. Separate register scan covers ten archives. Review under #950 and #904. Property Snapshot list reviewed: yes, with reason. ResolvePropertySnapshotGroup uses ordinal MSG/Message → MessageSystem, MsgCxPressed falls through to RawDebug, MonitorSystem → FuelStrategy and RE → CarOppH2H. No public changes require regrouping.
4. **Manual SimHub runtime.** Not performed. The Windows task covers deployment, actual files, integrated visibility, continuous 1× playback and connected sessions. No inference of installed catalogue, release behavior or physical latency.

## Execution boundary

Test-Messaging.py follows the [Task 008](../../Automated_Regression_Testing.md) temporary build pattern. Six unmodified Messaging sources plus TrackMarkerMessagingModels compile with Tools/MessagingCases.cs. SDK-bundled Json.NET substitutes for the installed assembly. Fake LalaLaunch fields and PluginManager supply synthetic values, null marker payloads and flags. PluginStorage redirects to a fresh working directory, migration is inert and logs are discarded. Loader, JSON read/write, actual evaluators, selection and suppression run. Legacy action dispatch, host role checks, installed file migration, actual telemetry, renderer and hardware do not.

Each case starts with fresh inputs. Deadline cases place private timestamps in past/future using reflection. Immediate paired calls exercise real UTC. No claim of precision at 350 ms. A jump in sampled position models a discontinuity only. A file change tests construction-time settings, not a live settings UI. The CLI exits nonzero on compilation failure or any unexpected trace. Check for all 20 rows.

|Expected trace|Interpretation|
|---|---|
|Blue Lala only, push after reset, conversion and telemetry loss|Actual stock lane settings, readiness and changing getter values|
|High then Med then Low, Low returns or expires unseen, first equal wins in fixture|Interrupt, stack and hidden lifetime, tie order is runtime-specific|
|Split lanes cancel Msg, slow presses step, rapid pair clears then rows return, held deadline then cooldown then repeat|Global removal, pulse and reactivation|
|Updated file takes effect after reconstruction|No tick-time reload|
|KNOWN pit remains after recovery, unresolved local-yellow text|#975 and #977|
|KNOWN constant token stays suppressed, null repeats, rank leaks across reset, report clears and paired press crosses reset|#976|
|KNOWN duplicate ArgumentException, null key ArgumentNullException, null row NullReferenceException, malformed file replaced|#961, consistent with [Task 006](../Persistence_Startup_006/02_Messages.md)|

Task 005 [performance map](../Technical_Health_2026-12/01_Performance_Audit.md) and Task 009 [investigation e8de1e5, subsequently integrated by #970](https://github.com/Lalabot77/LalaRaceAssist/tree/e8de1e5d338a11c0c832b664dfec44cc440ec604/Docs/Internal/Audits/Performance_Measurement_009) identify 26 accessor insertions per provider. At four polls per second that is 6,240 insertions/minute by arithmetic. No CPU benefit measured here. Keep #962 probes and #961 admission separate.

Reviewed index, RepoStatus, development log, dashboard standard, HMI alert guidance, integration and both messaging notes, property and action inventories, Monitor, Engineer, replay and user references. No changes to tooltips, public docs, log/property inventory or release changelog because the product and operator workflow are unchanged. Historical subsystem notes remain version-specific. Use this report for baseline discrepancies.
