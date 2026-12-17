# Laptop verification card · #899 / #900 / #904 / #931 / #932

Future work on an available Windows machine. All host and recording checks below are **NOT RUN** in this branch's cloud review. This card grants no deployment, profile changes, command testing or connected access.

## Build and isolate

1. Use a clean dedicated worktree at the exact draft head. Record git status including untracked files, commit, installed SimHub version, accepted ZIP hash and installed file comparison. Keep Strategy work separate. Follow [contract §8](../../Internal/CODEX_CONTRACT.txt) and [replay safeguards](../../Internal/SimHub_Replay_Testing.md). Establish exclusive access and private verified backups including event files, profiles, settings and logs. Stop on unexpected edits or mismatched binaries.
2. From the repo root in Windows PowerShell use the installed SimHub reference path and Visual Studio build tools. Record all warnings/errors, version and SHA-256. Stop on failure.

```powershell
$ErrorActionPreference = 'Stop'
$hub = if ($env:SIMHUB_INSTALL_PATH) { $env:SIMHUB_INSTALL_PATH } else { Join-Path ${env:ProgramFiles(x86)} 'SimHub' }
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$build = & $vswhere -all -products '*' -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1
if (!$build) { throw 'Visual Studio MSBuild missing' }
& $build LaunchPlugin.sln /t:Rebuild /p:Configuration=Release '/p:Platform=Any CPU' /v:minimal
if ($LASTEXITCODE) { throw 'Rebuild failed' }
Get-FileHash .\bin\Release\LaunchPlugin.dll -Algorithm SHA256
(Get-Item .\bin\Release\LaunchPlugin.dll).VersionInfo.FileVersion
.\Tools\Test-Engineer.ps1 -SimHub $hub
.\Tools\Test-EngineerDashboard.ps1
.\Tools\Test-EngineerView.ps1 -SimHub $hub
.\Tools\Test-Strategy.ps1 -SimHub $hub
python .\Tools\Audit-Dashboard.py 'Dash Files\Lala-Race Engineer.simhubdash'
if ($LASTEXITCODE) { throw 'Package audit failed' }
```

Expect 209 core assertions at this revision, installed NCalc and Driver/Strategy checks, exact 17/528/5 package counts, WPF navigation and unchanged Strategy outputs against the same main baseline. Where the private redacted TSV is available repeat Test-Engineer.ps1 with -Samples pointing to that TSV. Keep raw recordings separate. Run storage corruption cases only in the isolated temporary fixture. Never damage or promote a real history file to test recovery.

## Capture setup

Use only an independently authorised matching test installation for runtime. Record whether it is the baseline or candidate. Start each comparison with equivalent protected data. Confirm non-elevated startup, loaded assembly, dashboard hash, renderer, recording, race segment, team/solo mode, role and session. Use **record timestamps, continuous 1×**, replay position and session time. Scout separately. Restart before timed transitions. Pair rolling FREQUENCY at nominal 2 Hz with one-shots before, at and after each edge. Record actual intervals and screen time. Subsecond arbitration needs a synchronized trace or exact synthetic case. No callback while paused means no fresh snapshot.

|Property Snapshot groups|Key channels and external observations|
|---|---|
|Car/Opp/H2H + Raw Debug|RE.Event, Generation, Valid, FrameAgeSec, Entry, TeamID, CarNumber, PlayerCarIdx, DriverCarIdx, CameraCarIdx, LocalUserID, ActiveUserID, Status, RoleKnown, Driving, ClassRank, LastClassRank, ClassRankState, Lane, Stops, Storage, Incidents, IncidentLimit, Points, StintPoints and Overview.*. Compare Car.Ahead01/Behind01 through 05, Opp.Ahead1/Behind1, H2HRace/H2HTrack, LapRef and Car.Debug.* where enabled.|
|Fuel/Strategy + Pit/PitExit + Car/Opp/H2H|RE.Fuel, FuelSource, Burn, Confirmed, AgeSec, Reminder, Reach, PitLap, Revision, PreviewFuel, BoxSec, LossSec, PitPopup. Compare Fuel.ObserverUnavailable, Fuel.Burn.TargetValid, service and driver pit state. Add Shift Assist for matched driver parity.|
|Message System + Car/Opp/H2H + League Class|MSG.OvertakeApproachLine, MSG.OtherClassBehindGap, message queue, RE.Message, Overview.Severity/Box/FuelDue, Bar1–10, effective vs native class and H2H validity.|

Raw Debug is a plugin group. Independently inspect SimHub Available Properties or a permitted private reader for DataCore paths in [Incidents](Incidents.md) and [Replay](Replay.md). Capture T.SessionNum/State/Time, PlayerCarIdx, CamCarIdx, CarIdxLap, LapCompleted and LapDistPct arrays, OnPitRoad, TrackSurface, indexed best/last laps, flags and all three incident counts. Match Y.WeekendInfo.SubSessionID and TeamRacing, rules, DriverInfo.DriverUserID, DriverCarIdx and unique roster row by CarIdx. Log missing fields explicitly, never trust a row suffix or silently interpolate a gap.

## Matched windows

Times are offsets in the [prior study](https://github.com/Lalabot77/LalaRaceAssist/blob/234fd7152e73d4ab0776be0d3b6e44ebfead5640/Docs/Internal/Race_Engineer_Phase_1.md) and [matrix](../../Internal/Replay_Matrix_2026-12-14.md). Check local index alignment first.

|Recording / interval|Action and expected result|
|---|---|
|Daytona Early Stint 20260117_152731, 00:00–06:00|Compare accepted vs candidate with tracking on and off. Check opening crossing, following three eligible laps, driver burn, pace, Shift, target validity, profiles and command inactivity. Off suspends Engineer operations and observations, retaining independent identity diagnostics. Re-enable within two seconds with preview open. No prior message or points before Publish, old Apply rejected.|
|Same, continuous 39:38–44:46|At 41:10 confirm driver fuel. Entry ~43:11, stall ~43:27, substitution 43:36–44:46, movement ~44:26, camera return ~44:39. Expect stable team, separate active driver, one qualified trip and no extra exit at seat loss. No observer scalar-zero fill, no mixed-lap learning. Repeat separately with tracking off before entry and back in lane. Expect partial interval, unknown points, no inferred trip across the gap.|
|Daytona As Spotter 20260117_205753, start, 15:50–16:10, 17:30–17:55, 23:40–24:35, 25:35–26:10|Check spectator fuel absent, team indexed progress, totals and matched roster. Around 24:05 the viewed car's neighbour differed. Rank loss must suppress current class claims and recover without camera rebinding. Verify five per side and ±5/25 s. Locate the reported 25/1/13 tuple if present. Record exact position privately.|
|Zandvoort solo 20261005_104221, 00:00–01:00 then through 21:26|Pre-grid zero then driving, check counter agreement and real rank, self-leader suppression, finish and cooldown withdrawal. Use 20261005_101106 practice → qualifying → race for segment reset. No old stint, editor, suppression or entry transfer.|
|Explicit pause probe, independent rerun at spotter 16:00 and driving 41:10|Collect −5 s, just before pause, +0.5, +2, +3, +10 and +30 s wall time. Compare Replay Controls Position, GameRunning, GamePaused, ReplayMode, IsGameReplay/IsReplay, raw simulator fields, callback count, clock, RE.Valid and both surfaces. Today stale output must withdraw at two seconds. No frozen banner expected. Resume at 1× and sample first callback and next advancement. Repeat seeking ±1 and ±10 s while paused, stop to Live and switch recordings. Record any silent or late transition.|
|Missing controls requiring additional evidence|With suitable authorisation, compare an ordinary live telemetry stall, paused game, relief playback, host disconnect and reconnect. Stale live data must never become paused replay. Require transport events independent of frozen data and verify no held actions, alerts, history, command or learning changes before any future freeze.|
|Incident rule supplement|Use existing material if possible, otherwise seek a suitable sanctioned recording. Match published rules and Race Control from 15 s before each 99→100 and 119→120 crossing through assessment, entry, service, exit and next lap. Include multi-point overshoot, DQ-only and combined limits, no penalties, furled/repair without DT, outstanding across lap, cleared flag, local relief and unknown opponent. Record thresholds actually present. Absence of an edge is UNCERTAIN. Do not cause incidents to obtain examples.|

## Owner and endurance checks

Exercise the [screen matrix](Dashboard.md) at native and intended tablet scale, light/dim, offline and missing plugin in a disposable copy. Inspect font substitutions, validity, masks, nested widget case, touch corners and linked changes without saving over accepted assets. Exercise BOX + fuel + approach, dismissal, traffic expiry at 5.999 / 6 / 6.001 s, five/ten-minute escalation and a second distinct pit visit. Test ±1 L and ±0.1 L/lap, stale edit, measurement priority, 1,199/1,200 s age and unsupported service estimates. Recheck mirrored gap/pace signs, off-track vs suspect, PB tie, large lap difference and wet conditions.

A continuous multi-stint soak must include repeated stops, handover, suspension, reconnect and finish. Record working set, CPU, callback intervals, queue drain, history size, save latency and input response at start and every hour. A short recording loop resets coverage. Use ordinary race control and independent crew notes as fallback whenever identity, authority or freshness fails. Stop on cross-entry data, unexpected persistence, changed driver learning or command attempts. Preserve private evidence and label each case PASS, FAIL, PARTIAL or UNCERTAIN.

Stop playback, select Live, verify release of state, close test windows, wait for writes and close the host before hash comparison. Retain backups, isolate test-generated files, account for changes and follow the approved rollback procedure. No raw traces, driver identities, event files or recordings in GitHub.
