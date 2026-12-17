# Consolidated laptop verification · #899 / #900 / #904

Every Windows, installed and runtime step below is **NOT RUN** here. The cloud task grants no installation, connected command or deployment permission. Use a separately authorised matching test installation and test copies only.

## Prepare and build

1. Read [contract §8](../../Internal/CODEX_CONTRACT.txt) and [replay safeguards](../../Internal/SimHub_Replay_Testing.md). Use separate clean worktrees for 5575937 and the draft head recorded on #899. Check untracked files and confirm both hashes. Keep Strategy work separate. Record host, SDK, renderer, package, plugin version and SHA-256. Preserve profiles, event data, settings, logs and originals privately. Stop on conflicts or a mismatched binary.
2. Run the [cloud commands](README.md#reproduce-from-the-repository-root) on the candidate and record the counts. In Windows PowerShell from each repository root use the actual SimHub reference path.

```powershell
$ErrorActionPreference = 'Stop'
$hub = if ($env:SIMHUB_INSTALL_PATH) { $env:SIMHUB_INSTALL_PATH } else { Join-Path ${env:ProgramFiles(x86)} 'SimHub' }
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$msbuild = & $vswhere -all -products '*' -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1
if (!$msbuild) { throw 'Visual Studio MSBuild missing' }
& $msbuild LaunchPlugin.sln /t:Rebuild /p:Configuration=Release '/p:Platform=Any CPU' /v:minimal
if ($LASTEXITCODE) { throw 'Build failed' }
Get-FileHash .\bin\Release\LaunchPlugin.dll -Algorithm SHA256
(Get-Item .\bin\Release\LaunchPlugin.dll).VersionInfo.FileVersion
Get-FileHash '.\Dash Files\Lala-Race Engineer.simhubdash' -Algorithm SHA256
.\Tools\Test-Engineer.ps1 -SimHub $hub
.\Tools\Test-EngineerDashboard.ps1
.\Tools\Test-EngineerView.ps1 -SimHub $hub
.\Tools\Test-Strategy.ps1 -SimHub $hub
```

3. Stop on errors. Record warnings and verify Framework 4.8, C# 7.3, 246 candidate Engineer assertions, the additional 17 packaged lane, temperature and signed pace cases, installed syntax/binding tests, WPF navigation and local controls, 17 screens / 528 items / five widgets and unchanged Strategy results. Repeat Test-Engineer with -Samples pointing to the private redacted TSV if available. No recording is bundled.
4. Start only an authorised, hash-matched installation. Verify startup logs and available properties before collecting results. Use continuous 1× with record timestamps, identical initial data and aligned session segments for both passes. Scout separately. Record replay offset, wall time, session time, team, role, camera and player at each edge.

## Capture

Enable master debug and Property Snapshot in the test setup. Use FREQUENCY at nominal 2 Hz plus one-shot markers just before, at and after each transition. Save actual intervals. Use synchronized video and an authorised higher resolution trace for 250 ms updates and 350 ms holds. Missing callback means missing evidence.

|Groups|Channels and comparisons|
|---|---|
|Car/Opp/H2H + Raw Debug|RE.Event, Generation, Valid, FrameAgeSec, Entry, PlayerCarIdx, CameraCarIdx, DriverCarIdx, TeamID, ActiveUserID, LocalUserID, Driver, RoleKnown, Driving, ClassRank, LastClassRank, ClassRankState, Team, TeamClass, Overview.*, Board1–8, Ahead/Behind/Leader including LastLap and LastLapSec, Track.*, Bar1–10, RE.H2HRace and RE.H2HTrack names. Pair with Opp.Ahead1/Behind1, Car.Ahead01/Behind01 through 05, H2HRace/Track, LapRef and Race.PlayerClassFieldSize.|
|League Class + Car/Opp/H2H|LeagueClass.Enabled, Player.Valid, Name, ShortName, Source, DriverCount and OverrideActive. Compare a known active league, unresolved player and native class. Record differences in group membership, label, official and effective ranks.|
|Fuel/Strategy + Pit/PitExit + Shift Assist + Car/Opp/H2H|RE.Lane, Stops, PitPopup, Storage, Fuel, FuelSource, Revision, Confirmed, AgeSec, Burn, PreviewFuel, PreviewBurn, Reach, LossSec, Overview.Box/FuelDue. Compare driver fuel validity, pit phases, learning and local plan before/after each change.|
|Message System + Car/Opp/H2H + Raw Debug|MSG.OvertakeApproachLine, MSG.OtherClassBehindGap, RE.Message, Overview.Severity, traffic slots, class, number, index, user, StatusE, StatusEReason, SessionFlagsRaw and Car.Debug.HasCarIdxSessionFlags. Verify raw slot mode separately. Compare RE.Incidents, Points, IncidentLimit and StintPoints.|

Inspect raw DataCore values separately in Available Properties or a permitted private trace. Match SessionNum, SessionState, SessionTime, SubSessionID, player and camera, TeamRacing, DriverInfo.DriversNN joined by CarIdx with TeamID, UserID, UserName and CarNumber. Capture CarIdxClassPosition, Lap, LapCompleted, LapDistPct, LastLapTime, OnPitRoad, TrackSurface, EstTime and SessionFlags arrays, scalar SessionFlags, team incident count, event options, air and road temperatures and Rain/TrackWetness if available. Capture the primary behind list and both relative gap properties where exposed. Keep names, raw arrays, profiles and recordings private.

## Replay and visual passes

|Window|Expected checks|
|---|---|
|Daytona Early Stint 20260117_152731, 00:00–06:00|Compare tracking on/off across three eligible laps. No driver, shift, Strategy, authority or learned-profile differences. Disable and re-enable during a draft. Stale values stay withdrawn until a new publication.|
|Same, 39:38–44:46 continuous|Fuel edit near 41:10, lane ~43:11, stall ~43:27, substitution 43:36–44:46, motion ~44:26, camera return ~44:39. One team visit. No old occupant in WPF, Our car, H2H, Class or cards during disagreement. Observer OFF needs indexed evidence. Held ON follows pit owner. Report any false exit, mixed pace attribution, rank drift or stale preview.|
|Daytona As Spotter 20260117_205753 at start, 15:50–16:10, 17:30–17:55, 23:40–24:35 and 25:35–26:10|At ~24:05 compare viewed and team neighbours. Camera cannot select the class subject. Rank loss withdraws claims. Physical slots can survive missing rank. Verify authenticated recovery and H2H driver-only gate. Team points end in / -- for numeric or unlimited options.|
|Zandvoort 20261005_104221, 00:00–01:00 and through 21:26, then 20261005_101106 across session changes|Check start, leadership changes, self P1 without gap or pace, unknowns, finish withdrawal and segment reset. Pause spotter at 16:00 and driving at 41:10, check +0.5/+2/+3/+10 s, seek both directions, resume and disconnect. No frozen mode, stale cells withdraw.|
|Additional matched flags and traffic, −15 to +15 s around each edge and through next lap|For #938 compare indexed hex, actual SDK, status and Race Control for black, furled, DQ, repair, service, combinations, missing index, pit, NIW, clear, lap and reuse. Check #931 across assessment and service. For #939 record primary hit and miss, opposite sides of start/finish, same separation at a different lap phase, pit and two classes with order changes. Pair #949 distance and time by index. Separate held line from current evidence. Compare with [flag](Flags.md) and [approach](Approach.md) predictions. Do not manufacture unsafe events.|
|Disposable dashboard copy, desktop and target tablet|Check Overview at 1200×800, masks and RETURN under alerts, every destination, scale, driver-only H2H Race → Track → Delta child cycling, font fallback and case-sensitive resource loading. Confirm → Traffic and RETURN both abandon edits without changing revision or balance. Reopen and Apply once. Test a partial final tank, lane null/false/true, negative/zero temperatures, missing driver and role, both delta signs, absent values and 59.95/59.9998 carries. Inspect logs for formula errors, clipping, stale sectors and duplicate taps. Check editor round trip only in an authorised disposable copy.|

Where a transition is absent mark it UNCERTAIN or NOT RUN. Record exact observations and differences per build. Stop playback, close test windows, compare protected data and retain evidence privately. No merge or readiness decision follows automatically.
