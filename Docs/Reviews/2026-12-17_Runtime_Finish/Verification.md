# Task 014 · Review and local acceptance

[Countdown #965](https://github.com/Lalabot77/LalaRaceAssist/pull/965) from and rollback to 82e5581e8e8d0bc0b721d8676001c3b5abed3e03. [Driver #967](https://github.com/Lalabot77/LalaRaceAssist/pull/967) from and rollback to 3b7a2165bdd478636c8d0008d25a9d96b674e76c. Use these refs in separate clean checkouts. Keep both drafts open. Fetched main remained unchanged at final review. Neither depends on merging research #957.

## Behaviour and residual risk

* **#887** addresses the false last lap at green. The raw property is converted by SafeReadDouble. An absent property or conversion exception produces NaN. An actual −1 survives conversion. Its provider and lifetime require a recording. State 4 with unknown evidence stays Running, likely false. Genuine state 5 remains LeaderFinished, likely true. State 6 is SessionComplete, likely false. Monitor still suppresses selected warnings from phase 2. No change to per-car flags. Explicit time limit, explicit absence of lap limit and positive running countdown immediately before a clock-consistent zero are conservative requirements. First lap allowed. Preserve verified expiry through countdown gaps. Verify the provisional 50 ms early and 1 s late bounds. A missed zero, negative post-zero sentinel without a sampled zero, dual limits or absent definition can leave the origin unknown. No interpolation. A session clock of 0 can also mean a read failure. A same-key rewind to exactly 0 without grid evidence is ambiguous.
* **#886** fixes diagnostic substitution and repeated callbacks. DataUpdate revokes the lap baseline on lost authority. ManualRecoveryReset on token change precedes timing and type handling follows it. A recovery call alone no longer destroys active race timing. UpdateFinishTiming compares current SessionID and SubSessionID, drops the lap baseline on missing identity, and defers changed tokens during an active finish with state 5+, unknown state or state 4 with checkered. A running changed key above lap zero with active finish needs confirmation unless already deferred. Re-evaluate the current token, never adopt a stale pending key. Grid states 1–3 with count zero after racing rearm even for the same key. Three consecutive known non-race ticks end a race. Blank/Unknown type breaks this streak. Brief blips retain outputs. A same-key running rewind can clear countdown proof but cannot re-notify a completed driver. A restart without a new key or pre-start evidence cannot be reliably distinguished from rewind.
* The player requires Samples, a known token, running unflagged baseline, one completed-lap increment, advancing positive session time, state 4 or 5 and contemporaneous checkered. The count can remain unchanged while waiting for the line. Repeated flags, cooldown, jumps, role gaps and joining in state 5 cannot establish a new result. A missed flag at a state-5 increment consumes the opportunity. A first visible increment already in state 6, a zero/missing session clock at the line or a late flag may therefore **miss** a real finish. Test actual flag order and cadence before approval. There is no independent geometric or stale-flag proof. Class and overall timestamps are first observations, potentially via state or heuristic. Unknown elapsed time logs n/a and retains numeric zero at the Summary call. Measured zero is 0.0s. Driver fuel, time and count are passed once by value without a second ledger. Predictions in the log are context, not observed times.
* RaceFinish position capture, held identity and pending-position recovery stay in their existing methods. Their snapshot-only reset below state 4 remains separate. The harness sets or clears snapshot-active flags, without exercising actual positioning. Check delayed player position and class winner independently. [#919](Summary_919.md) still owns entry, eligibility, persistence and trace defects.

## Four levels

|Verification|#887 alone|Combined #886 on #887|
|---|---|---|
|Compilation|Isolated net8.0 Release, C# 7.3, 0 warnings/errors. Windows WPF unperformed.|Same isolated result. Windows WPF unperformed.|
|Automated|247/247 countdown. Driver and lifecycle negatives expected below. 51 Engineer subset and 9 pure controls pass.|39,905/39,905 timing assertions. Same 51 and 9 pass. Real writer baseline reproduced with 5 deliberately failing future controls. 12,171 shadow checks pass.|
|Static and integration|Version manifest, nine top-level dashboard audits, diff whitespace and registration review passed.|Same plus reset-order review, real writer output and source boundaries. No full host integration.|
|Manual SimHub|Unperformed. No deployment, replay or connected race.|Unperformed. No deployment, replay or connected race.|

[Test instructions](../../../Tools/FinishRegression/README.md). Red before fix in 2319ddc (84/212 original) and fedae41 (11/264 against #887). Production changes in 7952790, 87859b8 and d706b40. Initial #886 passed the small suite. A brief state-4 token change after a driver finish lost origin and timestamp in eight further assertions. Rechecking the current pair while checkered and requiring confirmation during running fixed it. Final suite adds real property conversion paths and actual sample authority. Use #967 fixtures for the cross-revision comparison. Counts below are **failed assertions**, including multiple checks per tick.

|Source|Clock / 247|Driver / 17|Lifecycle / 39,641|Total / 39,905|
|---|---:|---:|---:|---:|
|82e5581|119|11|7,727|7,857|
|3b7a216|0|11|5,102|5,113|
|Combined|0|0|0|0|

The 480 variations cross five initial countdowns, three edge intervals, four lap counts, single/multiclass, snapshot presence and reset timing. Each checks phase and confidence, likely, origin, Monitor decisions, leader/class state, driver timestamp and call/log counts across green, recovery, expiry, separate lines, churn, cooldown and a second race. Additional targeted checks cover delayed flag, paused running, unknown format, aliases, role loss, rewind, sustained non-race, validity recovery, grid restart and lap-limited finish. Earlier builds logged driver +38.0 before the line and sent +44.2 and +156.0. Combined retains +44.2, lap 12 and 2 L once. The writer kept that first row across builds. No observed change in the portable math, Engineer or shadow controls. The full Strategy planner depends on actual FuelCalcs, WPF and SimHub assemblies. Windows suites remain unperformed. A pre-existing DEBUG zero-allowance expectation conflicts with the one-lap fallback. No numerical fix here.

Property Snapshot list reviewed: yes. ResolvePropertySnapshotGroup already covers Race/RaceFinish in CarOppH2H and MonitorSystem/Fuel in FuelStrategy. No new property or grouping required. No export registration, dashboard, Engineer, Summary source, profile, project, dependency or planner changes. The harness and review files have no Compile entries. #887 is internal and driver-visible. #886 is internal. Updated Pace and Projection, parameter and log inventories, status and internal changelog. Fuel Guidance updated for #887. Reviewed Project Index, public README, release changelog, quick start, user guide and UI tooltips. No new setup, controls, release or navigation to describe. Keep public release notes for release preparation.

## Windows checklist · pending separate runtime authority

1. Verify branch, full SHA, clean staged/unstaged/untracked/deleted status and available references. Test baseline, #965 head then #967 head with matching configuration and profile baseline. Keep logs private and identify the exact build on each run. Use repository root in Windows PowerShell with the VS .NET desktop workload, 4.8 targeting pack and correct local SimHub assemblies.

```powershell
$ErrorActionPreference = 'Stop'
git status --short --branch --untracked-files=all
git rev-parse HEAD
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$msbuild = & $vswhere -all -products '*' -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1
if (-not $msbuild) { throw 'Visual Studio MSBuild was not found.' }
& $msbuild LaunchPlugin.sln /t:Rebuild /p:Configuration=Release '/p:Platform=Any CPU' /v:minimal
if ($LASTEXITCODE) { throw 'Rebuild failed' }
$dll = (Resolve-Path .\bin\Release\LaunchPlugin.dll).Path
[Reflection.AssemblyName]::GetAssemblyName($dll).Version
Get-FileHash -Algorithm SHA256 -LiteralPath $dll
& .\Tools\Test-Strategy.ps1
& .\Tools\Test-Engineer.ps1
& .\Tools\Test-EngineerDashboard.ps1
& .\Tools\Test-EngineerView.ps1
```

2. Record engine path, configuration, warnings, errors, DLL path, version and hash. Use full Strategy without TimedOnly. Compare planner numeric outputs and ordered service allocations against accepted controls including #883/#920, #922, simulator and formation. Record actual assertion and scenario counts. Run Engineer bindings, role, plan, dashboard and compiled WPF checks. Stop on unexpected changes. Preserve separate test output per candidate.
3. Only with later authorisation follow [contract §8b](../../Internal/CODEX_CONTRACT.txt) and [runtime guide](../../Internal/SimHub_Replay_Testing.md). Lock exclusive test access, identify installation, hash protected profiles, settings and relevant data and record original DLL hash/version. Close SimHub and confirm process exit. Timestamp backup and verify original hash. Replace only authorised DLL. Verify installed hash, version and startup logs. On failure restore verified backup, verify and stop. No dashboard edits or unrelated profile changes.
4. [Recordings](../../Internal/Replay_Matrix_2026-12-14.md) at continuous 1× from before each start. Run 20261005_104221 from 0 through first 60 s, lap 12 and entire cooldown including lap 13. Run 20261005_101106 through Practice → Lone Qualify → Race → finish. Compare raw SessionTime, SessionTimeRemain, both limit fields, counts, flags, SessionState, samples, token, likely, phase, warning eligibility, origin, leader/class/driver diagnostics, RaceFinish positions, Summary rows/traces and profile differences. Expect no false likely at −1, no premature suppression, one #886 driver result at the verified line and no cooldown overwrite. Use the historical +38.0 / +44.2 / +156.0 as alignment controls, not fixed required timestamps across different samples.
5. Repeat Imola and Algarve (historical leader/driver 29.1/39.5 and 42.1/50.0). Include 20260312_203911 through service and finish and 20261209_002845 for multiclass. Compare class winner and held player positions. Exercise late join, seat loss, flag before/after increment, caution restart, repeated race, absent keys, manual recovery and rewind as separate runs. Validate one row per eligible race independently of notification count. Mark missing evidence uncertain. Do not fabricate missing scenarios in replay.
6. Connected checks require genuine timed and lap races, driver and observer, first-lap edge where available, multiclass and a second session. Verify cadence, live format, real driver flag meaning, pressure on warning logic and the physical line versus delayed lap count. Stop playback, close test windows and host, compare hashes and expected learning, preserve legitimate data, restore authorised prior DLL with verified hash, retain private evidence and release exclusive access. Report PASS, FAIL, PARTIAL or UNCERTAIN per scenario. No such runtime work occurred here.
