# Task 015 · independent local acceptance register · #901 / #881

**All runtime gates are PENDING.** Task 016 preserves the requirements from draft #972 at 3db6318 without requiring its documentation checkout. This register authorises no deployment, merge, activation, acceptance waiver or edit to a production branch. Use the [runtime procedure](SimHub_Replay_Testing.md), [contract §8b](CODEX_CONTRACT.txt) and [recording inventory](Replay_Matrix_2026-12-14.md).

[Private-run worksheet template](Task_015_Runs.csv) · [#965](https://github.com/Lalabot77/LalaRaceAssist/pull/965) · [#967](https://github.com/Lalabot77/LalaRaceAssist/pull/967) · [#971](https://github.com/Lalabot77/LalaRaceAssist/pull/971) · [#972](https://github.com/Lalabot77/LalaRaceAssist/pull/972)

## Baseline and change control

Task 015 originally resolved the top-of-file conflicts in RepoStatus and Development_Changelog by retaining both histories through #969. Main advanced to 5d7b9a3fa4d94ccf78e4d84230f931a49aaa03b5 through #970 while this register was prepared. Only performance tools and documentation changed from 57be68e. A read-only Git merge-tree check again reports conflicts in those two documents on #965. No production branches were changed. Retain both histories on later reconciliation. Recheck each target and update the actual rollback SHAs before local acceptance. If main has the same build inputs, use that refreshed baseline for A after recording equivalence. A production difference requires re-baselining the affected checks.

## Workload and scope

Five distinct Release builds (A–E). The original six recordings require 16 measured playbacks. Their first 29,708 s (8 h 15 min 08 s) include only the first 1,125 s of Daytona. Budget its full 4,907 s. That gives **33,490 s (9 h 18 min 10 s)** at 1×. Daytona has only running state 4 in the inventory. Its full length cannot certify a finish. Provide another recording or connected evidence for any missing gate.

For #911 paired equivalence, budget four further E verbose-off controls on Imola, both Algarve runs and Daytona. R01 already includes both. The worksheet therefore lists **20 measured runs, 45,694 s (12 h 41 min 34 s)**. This is the recommended pre-merge paired schedule. Counts exclude interrupted experiments, any absent green/finish and all connected sessions.

|Build|Primary + additional paired runs|Full seconds including pairs|
|---|---:|---:|
|A|1 + 0|1,409|
|B|2 + 0|3,254|
|C|2 + 0|3,254|
|D|5 + 0|10,551|
|E|6 + 4|27,226|

Allow 20–35 min per build including suites, 5–10 min per run for clean state and evidence, and 2–4 h for comparison. Together with continuous playback this is about 18–23 h. Budget another 2–4 h for directed controls and troubleshooting, approximately **20–27 local hours** overall before connected driving, build failures or extra races. These are planning estimates. No evidence of available local machine throughput is assumed. Additional connected duration depends on event availability.

Use a single continuous run for all applicable earlier gates, synchronise one telemetry timeline and record separate verdicts. Batch by build to reduce DLL replacement. Restore equivalent starting profiles before paired runs. Use R01-D for a matching LIVE plan and R03-D for a deliberate matching MANUAL plan if eligible. Repeat those inputs on E. An observer, seat or role change is not a substitute for a continuous driver run. Reuse captured evidence only where conditions and hashes match. Never splice an interrupted race into an acceptance run.

## Build once per revision

Use separate clean working trees. Record branch, HEAD, full staged/unstaged/untracked/deleted state, dependencies, installation and protected profile baseline. Stop for unexplained changes. Exact rollback for each draft is the preceding row. Confirm the actual PR heads before testing and recompare any later changes.

|Build|Source|Gate|
|---|---|---|
|A|main 57be68e52dbc933f1247dcebae12f4109bfcb6cd|Reproduce the two finish problems and current writer under matched conditions|
|B|#965 · 849ba809e1ab6401d9a522792fc2290aaa4d4d71|#887 countdown validity independent of driver latching|
|C|#967 · 79646ba161f37271d5e270af04f625314eb28be3|#886 first driver line independent of writer eligibility|
|D|#971 · e03221f645eca8de0283c80b2d1b7d7178769400|#919 green, matching evidence, trace ownership and v2|
|E|#972 · 3db63184903f79e65a805428cbb8272d032ce0a1|#911 verbose off then on with identical authoritative outputs|

From the repository root run the following in Windows PowerShell for the standard installation. For another path pass SimHubInstallPath to MSBuild and -SimHub to Driver, Strategy, Engineer and EngineerView. The dashboard script takes no installation argument. Test-Driver.ps1 performs its own rebuild. Use that rebuild as the recorded build if the MSBuild executable and flags match. Otherwise run the explicit command below and verify the final DLL before testing. Preserve exact output and do not use a timed-only Strategy run.

```powershell
$ErrorActionPreference = 'Stop'
git status --short --branch --untracked-files=all
git rev-parse HEAD
# Stop here on unexplained status or an incorrect revision.
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$msbuild = & $vswhere -all -products '*' -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1
if (-not $msbuild) { throw 'Visual Studio MSBuild unavailable' }
& $msbuild LaunchPlugin.sln /t:Rebuild /p:Configuration=Release '/p:Platform=Any CPU' /v:minimal
if ($LASTEXITCODE) { throw 'Rebuild failed' }
powershell.exe -NoProfile -File .\Tools\Test-Driver.ps1 -Suite all
if ($LASTEXITCODE) { throw 'Driver checks failed' }
$dll = (Resolve-Path .\bin\Release\LaunchPlugin.dll).Path
[Reflection.AssemblyName]::GetAssemblyName($dll).Version
Get-FileHash -Algorithm SHA256 -LiteralPath $dll
foreach ($suite in 'Strategy','Engineer','EngineerDashboard','EngineerView') {
    powershell.exe -NoProfile -File ".\Tools\Test-$suite.ps1"
    if ($LASTEXITCODE) { throw "$suite failed" }
}
py -3 -B Tools/Test-Driver.py
if ($LASTEXITCODE) { throw 'Source driver checks failed' }
```

Record VS version and warnings/errors, exact scenario counts and all skips. Compare the full Strategy suite including timed/lap grids, tie funding, #922 reflection latch, stints, stops, three service rules and passive simulator against A. Compare actual ordered Standard and saving outputs, not just counts. Keep #942 known probes, #950 advisory findings and the DEBUG self-test discrepancy separate. Windows Driver skips M.policy and Rejoin, so retain Python coverage.

## Evidence collection and protection

1. With exclusive access verify the intended SimHub installation, plugin versions and hashes. Close host and verify process exit. Hash and back up DLL, profiles, settings, relevant persisted learning, existing Summary CSVs and traces. Use a clean authorised test copy with the same initial profile for paired runs. No unrelated settings, profile saves or dashboard edits. Back up each existing DLL with timestamp and verify its hash before replacing only the authorised plugin. Confirm installed build hash and successful load in startup logs. Restore verified original and stop on load failure.
2. Select CarOppH2H (Race, RaceFinish, class and RE), FuelStrategy (Fuel, Pace, MonitorSystem, Strategy and PreRace), PitPitExit (box and lane), RawDebug (identity and state) and MessageSystem for message checks. Add LeagueClass only for a verified league run. Property Snapshot list reviewed: yes. No new export required. Collect a separate raw timeline for fields missing from snapshots. Private shadow results are log-only.
3. Synchronise by session time and completed count. Record both IDs and session number, car and canonical track, subject and role, SessionState, SessionTime and remaining, both race limits and values, StartGo/Green, caution, checkered aliases, PlayerCarIdx, CompletedLaps, LastLapTime, fuel, tyre, plan source and condition. For both cars capture positions, class positions, lap, completed count, lap fraction, last pace, track surface and pit arrays. Record pit countdown, refuels, service completion, authority, end phase, likely, flags, warnings, snapshots, Summary and CrossingShadow logs. Collect full precision before rounding. Do not publish raw logs or participant identifiers.
4. Save each run's new rows, hashes and log interval before moving to the next. Compare profile learning and settings separately from CSV output. Preserve legitimate authorised learning. Stop playback, close test dashboards and host, restore authorised prior DLL and verify its hash. Retain backups and protected evidence. Release exclusive access. Mark every check PASS, FAIL, PARTIAL or UNCERTAIN with evidence.

## Continuous replay schedule and gates

Use continuous 1× from the file start for every measured race. No seek across a start or finish. Run seek and late-join controls independently. A single complete run supplies all earlier gates on a later build. Use targeted repeats for diagnosis only. Repeat from the start whenever an affected acceptance check requires lifecycle continuity.

|Recording and builds|Continuous playback|Acceptance|
|---|---|---|
|20261005_104221 · A–E|0 through 60 s, lap 12 and all 1,409 s including cooldown. E with verbose off and on.|B removes the −1 false likely and premature Monitor suppression. Require observed timed zero to establish phase 2 and retain it across gaps. Verify state 5 independently. C must withhold +38 driver substitution, preserve +44.2 and reject +156. Compare actual frame alignment. D first eligible row and final trace once. E paired parity.|
|20261005_101106 · B, C, D|0–1,845, Practice → Lone Qualify → Race through finish|Clear on sustained non-race, rearm on confirmed new grid, preserve transient identity and delayed position snapshots. Compare token and type order. Test back-to-back races in one process.|
|20260312_203911 Imola · D, E|0–4,062, include service, finish near 3,770 and cooldown|Compare observed leader and player lines, fuel additions and final residual. Inspect leader service uncertainty, held P1 pace and class separation. Only use verified independent rosters for league tests.|
|20260122_144613 Algarve and 20260120_215234 · D, E|0–1,749 through wet change and 0–1,486 partial wet race|Check matching condition, stale plan, withheld late-join comparison, zero versus unknown and incomplete traces. A partial recording cannot prove first green.|
|20261209_002845 · E|0–4,907, with observations at 890–1,125 and around 2,457|Check changing multiclass P1 and pit service. Withhold on ambiguity, then rebind. A missing finish is an incomplete check.|

**D.** Freeze a matching LIVE plan and separately a deliberately matching MANUAL plan. Vary intended plan before and after green in an authorised test copy. Test unrelated car, mismatched length/track/tyres, caution restart, duplicate start, missing flags and disconnect. Parse with a CSV parser. Require header and 30 v2 fields unchanged, columns 12 predicted and 28 actual separately, genuine zero versus blanks, completed racing laps and first driver line, time from green, starting + added − residual and stop count. Each trace gets a separate file, last lap exactly once, no cooldown or reopened row. Verify each fixture has enough evidence before expecting a value.

**E.** Compare matched frames in D and E and E verbose off/on. Require unchanged required fuel, delta, projected laps, after-zero source, stops, windows, refuelling, saving, warnings, dashboard/Engineer advice, profile state and Summary values except wall-clock recording metadata. Check sampled order, service evidence, reason transitions, tie cover and crossing times independently from raw line events. Compare elapsed and driving extra separately across service. Measure CPU and allocations, wall-time throttling and host latency. No private estimate may be consumed by guidance.

**Connected acceptance.** Require real standing and rolling starts, timed and lap-limited finishes, participant and observer, handover and second race. Verify host-specific flag aliases, origin sampling tolerances, countdown sentinels, first-lap expiry where possible, entry authority, caution, late flags and actual CSV trace order. Include real P1 handoff, multiclass, pit entry/box/exit, a lapped finish and class position delay. Record uncertainty for missing cases. No #912 live experiment, deployment or merge is authorised.

## Directed controls beyond the six recordings

Record one verdict per line, with build, revision and DLL hash, UTC, operator, replay identifier or session, evidence location and next action. Use a private copy of the worksheet. Keep private file paths, CSV content and participant identifiers out of GitHub. Run at least the following independent experiments. A controlled session may cover multiple checks only if it supplies all relevant states.

|ID|Candidate|Experiment and evidence required|
|---|---|---|
|T1|B onward|Unavailable countdown at green, negative, missing and recovered values, skipped zero, paused clock, very short first lap, dual or unknown limit. Inspect independent flag and origin, forward edge bounds (50 ms early, 1 s late) and Monitor eligibility.|
|T2|C onward|Flag before and after lap increment, exact measured zero versus unknown, delayed class snapshot, repeated callbacks and extra cooldown crossing. One supported driver line and one notification only. Historical times are alignment controls, not hardcoded timestamps.|
|T3|B–E as applicable|Separate late join, manual recovery, replay rewind, absent key, same-type token change, seat loss, caution restart and repeated race. Check independent finish and writer reset boundaries. No manufactured complete Summary.|
|T4|D and E|Standing and rolling, new grid with same key, identical names within one second, planner edits before and after green, unsuitable retained plan, mismatching car, missing green and interruption. Check preservation of old files and rows.|
|T5|E with D comparison|Paired source transitions, stale pace, pit delay and missing progress. Verify log reason recovery, separate P1/class authority, no guidance change and no storm. Check both verbose prerequisites, logging at most once per five wall seconds on changed reason or completed lap. Obtain other evidence for missing transitions.|
|T6|D and E|Compare historical Imola leader/driver extra 29.1/39.5 s and Algarve 42.1/50.0 s only where raw evidence supports the same edges. Different sample alignment needs investigation. A partial replay cannot certify completion.|

## Acceptance record and sequencing

Before merging each production candidate require its VS build, full suites, static and integration review, protected continuous and directed runs, measured connected evidence and explicit owner approval. The separate Cloud campaign remains advisory and its KNOWN controls require their own disposition. Carry unresolved issues forward visibly. No failure can be converted to a pass by a clean downstream run.

|Gate|Compilation|Automated local|Static / integration|Continuous + directed|Connected|Owner disposition|
|---|---|---|---|---|---|---|
|B #887 · clock|Pending|Pending|Pending|Pending|Pending|Hold|
|C #886 · finish|Pending|Pending|Pending|Pending|Pending|Hold|
|D #919 · v2 writer|Pending|Pending|Pending|Pending|Pending|Hold|
|E #911 · diagnostics|Pending|Pending|Pending|Pending|Pending|Hold|

**Post-merge connected observations authorised so far — none.** Only an explicit scoped owner decision can defer an identified case. Record issue, candidate, unverified scenario, risk, mitigating evidence, owner, follow-up date and rollback trigger before any such exception. Keep it pending until tested. Routine follow-up monitoring does not replace missing pre-merge evidence.

After any merge refresh the next PR base, diff, rollback and evidence mapping. Reject unexpected product or profile differences. Maintain four separate reports (compilation, automated logic, static/integration, host) and keep all skipped checks explicit.
