# Coordinated local acceptance · pending owner authorisation

Neither draft status nor Cloud execution authorises deployment. Use [runtime procedure](../../Internal/SimHub_Replay_Testing.md), [contract §8b](../../Internal/CODEX_CONTRACT.txt), [Task 014 Windows commands](../2026-12-17_Runtime_Finish/Verification.md#windows-checklist--pending-separate-runtime-authority) and [recording register](../../Internal/Replay_Matrix_2026-12-14.md). Keep evidence private.

## Build once per revision

Use separate clean working trees. Record branch, HEAD, full staged/unstaged/untracked/deleted state, dependencies, installation and protected profile baseline. Stop for unexplained changes. Exact rollback for each draft is the preceding row. Confirm the actual PR heads before testing and recompare any later changes.

|Build|Source|Gate|
|---|---|---|
|A|main 57be68e52dbc933f1247dcebae12f4109bfcb6cd|Reproduce the two finish problems and current writer under matched conditions|
|B|#965 · 849ba809e1ab6401d9a522792fc2290aaa4d4d71|#887 countdown validity independent of driver latching|
|C|#967 · 79646ba161f37271d5e270af04f625314eb28be3|#886 first driver line independent of writer eligibility|
|D|#971 · e03221f645eca8de0283c80b2d1b7d7178769400|#919 green, matching evidence, trace ownership and v2|
|E|#972 · ed35cee implementation with accepted infrastructure at 4931484, use current draft head|#911 verbose off then on with identical authoritative outputs|

From the repository root run the following in Windows PowerShell. Test-Driver.ps1 performs its own rebuild. Use that rebuild as the recorded build if the MSBuild executable and flags match. Otherwise run the explicit command below and verify the final DLL before testing. Preserve exact output and do not use a timed-only Strategy run.

```powershell
$ErrorActionPreference = 'Stop'
git status --short --branch --untracked-files=all
git rev-parse HEAD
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
& .\Tools\Test-Strategy.ps1
& .\Tools\Test-Engineer.ps1
& .\Tools\Test-EngineerDashboard.ps1
& .\Tools\Test-EngineerView.ps1
py -3 -B Tools/Test-Driver.py
if ($LASTEXITCODE) { throw 'Source driver checks failed' }
```

Record VS version and warnings/errors, exact scenario counts and all skips. Compare the full Strategy suite including timed/lap grids, tie funding, #922 reflection latch, stints, stops, three service rules and passive simulator against A. Compare actual ordered Standard and saving outputs, not just counts. Keep #942 known probes, #950 advisory findings and the DEBUG self-test discrepancy separate. Windows Driver skips M.policy and Rejoin, so retain Python coverage.

## Evidence collection and protection

1. With exclusive access verify the intended SimHub installation, plugin versions and hashes. Close host and verify process exit. Hash and back up DLL, profiles, settings, relevant persisted learning, existing Summary CSVs and traces. Use a clean authorised test copy with the same initial profile for paired runs. No unrelated settings, profile saves or dashboard edits. Back up each existing DLL with timestamp and verify its hash before replacing only the authorised plugin. Confirm installed build hash and successful load in startup logs. Restore verified original and stop on load failure.
2. Select CarOppH2H (Race, RaceFinish, class and RE), FuelStrategy (Fuel, Pace, MonitorSystem, Strategy and PreRace), PitPitExit (box and lane), RawDebug (identity and state) and MessageSystem for message checks. Add LeagueClass only for a verified league run. Property Snapshot list reviewed: yes. No new export required. Collect a separate raw timeline for fields missing from snapshots. Private shadow results are log-only.
3. Synchronise by session time and completed count. Record both IDs and session number, car and canonical track, subject and role, SessionState, SessionTime and remaining, both race limits and values, StartGo/Green, caution, checkered aliases, PlayerCarIdx, CompletedLaps, LastLapTime, fuel, tyre, plan source and condition. For both cars capture positions, class positions, lap, completed count, lap fraction, last pace, track surface and pit arrays. Record pit countdown, refuels, service completion, authority, end phase, likely, flags, warnings, snapshots, Summary and CrossingShadow logs. Collect full precision before rounding. Do not publish raw logs or participant identifiers.
4. Save each run's new rows, hashes and log interval before moving to the next. Compare profile learning and settings separately from CSV output. Preserve legitimate authorised learning. Stop playback, close test dashboards and host, restore authorised prior DLL and verify its hash. Retain backups and protected evidence. Release exclusive access. Mark every check PASS, FAIL, PARTIAL or UNCERTAIN with evidence.

## Minimal replay schedule and gates

Use continuous 1× from the file start for every measured race. No seek across a start or finish. Run seek and late-join controls independently. A single complete run supplies all earlier gates on a later build. Repeat only the affected segment on parent builds when a mismatch requires attribution.

|Recording and builds|Continuous playback|Acceptance|
|---|---|---|
|20261005_104221 · A–E|0 through 60 s, lap 12 and all 1,409 s including cooldown. E with verbose off and on.|B removes the −1 false likely and premature Monitor suppression. Require observed timed zero to establish phase 2 and retain it across gaps. Verify state 5 independently. C must withhold +38 driver substitution, preserve +44.2 and reject +156. Compare actual frame alignment. D first eligible row and final trace once. E paired parity.|
|20261005_101106 · B, C, D|0–1,845, Practice → Lone Qualify → Race through finish|Clear on sustained non-race, rearm on confirmed new grid, preserve transient identity and delayed position snapshots. Compare token and type order. Test back-to-back races in one process.|
|20260312_203911 Imola · D, E|0–4,062, include service, finish near 3,770 and cooldown|Compare observed leader and player lines, fuel additions and final residual. Inspect leader service uncertainty, held P1 pace and class separation. Only use verified independent rosters for league tests.|
|20260122_144613 Algarve and 20260120_215234 · D, E|0–1,749 through wet change and 0–1,486 partial wet race|Check matching condition, stale plan, withheld late-join comparison, zero versus unknown and incomplete traces. A partial recording cannot prove first green.|
|20261209_002845 · E|From 0 through 1,125 and continue to available finish|Check changing multiclass P1 and pit service. Withhold on ambiguity, then rebind. A missing finish is an incomplete check.|

**D.** Freeze a matching LIVE plan and separately a deliberately matching MANUAL plan. Vary intended plan before and after green in an authorised test copy. Test unrelated car, mismatched length/track/tyres, caution restart, duplicate start, missing flags and disconnect. Parse with a CSV parser. Require header and 30 v2 fields unchanged, columns 12 predicted and 28 actual separately, genuine zero versus blanks, completed racing laps and first driver line, time from green, starting + added − residual and stop count. Each trace gets a separate file, last lap exactly once, no cooldown or reopened row. Verify each fixture has enough evidence before expecting a value.

**E.** Compare matched frames in D and E and E verbose off/on. Require unchanged required fuel, delta, projected laps, after-zero source, stops, windows, refuelling, saving, warnings, dashboard/Engineer advice, profile state and Summary values except wall-clock recording metadata. Check sampled order, service evidence, reason transitions, tie cover and crossing times independently from raw line events. Compare elapsed and driving extra separately across service. Measure CPU and allocations, wall-time throttling and host latency. No private estimate may be consumed by guidance.

**Connected acceptance.** Require real standing and rolling starts, timed and lap-limited finishes, participant and observer, handover and second race. Verify host-specific flag aliases, origin sampling tolerances, countdown sentinels, first-lap expiry where possible, entry authority, caution, late flags and actual CSV trace order. Include real P1 handoff, multiclass, pit entry/box/exit, a lapped finish and class position delay. Record uncertainty for missing cases. No #912 live experiment, deployment or merge is authorised by Task 015.
