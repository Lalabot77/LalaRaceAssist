# CORE 029 · Connected race test

UKSIM development trial only, [#881 reservation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8160760877), #903, #904 and #1036. Keep all production holds. No dashboard package or manifest change.

## Pairing and rollback

Main a0c7a37041b4a420c2621bf3f466c76e8a8524d4 supplies the branch base. The [003G audit](https://github.com/Lalabot77/LalaRaceAssist/blob/8ed026227b460c536557825be3195dc8500252b7/Docs/Reviews/2026-12-24_Race_Engineer_003G/Audit.md) identifies 003F source 47ea4d1d772effb01a89716bc4f0808dd46c696f. Its retained Release binary and the preflight installation both hash to 3C8F809FB5E8B79C15C1BCD7DEC1503BE222C5972F3F178D0A1AE24E7A406216. Later 003G/H commits change no plugin source. Only the four additive LalaLaunch.cs hunks from [#1032](https://github.com/Lalabot77/LalaRaceAssist/commit/e860ca797724ba321bd2574bf1ca20b50279c7bc) and [#1039](https://github.com/Lalabot77/LalaRaceAssist/commit/3e79176ce2723de5b3aaf083897db6111d168d5a) differ from this plugin. No new fuel, recovery, Engineer persistence, workflow or cosmetic work.

Use **Lala-Strategy 005 DEV** v0.5.0 from [005B](https://github.com/Lalabot77/LalaRaceAssist/blob/f131ae38f27cd1f057ccb516c9a5b3d8ddf0389e/Docs/Reviews/2026-12-28_Strategy_Dash_005/Completion.md). DEV contains real actions and keys. Prefer persistent navigation away from renderer bars. PREVIEW has fixed examples. Pit.CustomMessage01 through 10 expose Name and Configured without message bodies. Configured does not imply delivery. ShiftAssist.Enabled is the saved switch. State may be Off while enabled. Lala-Race Engineer DEV v0.1.1 is observational. Production Engineer v0.1.0 is separate. Leave unavailable values unknown. No team, spectator, service, recovery or pit-command acceptance.

Rollback with SimHub fully exited. Replace only LaunchPlugin.dll from the verified private original and compare SHA-256 above. Keep racing data. Revert only temporary recording choices. Use production dashboards after rollback as both new dependencies withdraw.

## Offline checks

Visual Studio 2022 MSBuild Release / Any CPU, WPF x86, Framework 4.8 and C# 7.3, zero warnings or errors. DLL 1.1.0.0 SHA-256 167943A98341A0117FA83EDD81084AD8AE8CC415B7015A8958E5CB9C435248AB.

- Driver 22 passed with six known #942 observations. Assembly runner seven production passes and one static pass, two source groups covered separately. Messaging 15 passed with six known observations. Dashboard unit checks 15 passed. Strategy passed including 568 planner checks, 3,888 crossing, 5,040 minimum-stop and 1,440 simulator comparisons.
- Engineer WPF edits and navigation passed. Run the inherited Engineer tests in a private fixture tree with candidate source, Tools and Release binaries plus the Dash Files and Test-EngineerDashboard.ps1 from 8ed02622. The tests require the paired 003G source archive (096bb0fa6b946ea66853847ab5a5cf8749c75a76dbcd527f16d70eb3ac9cc3d9), absent from main. 822 checks, 48 Rejoin states, 240 H2H guards, 23 Driver/Strategy expressions, 17 lane/weather/pace checks, message masks, 492 properties, 20 local actions and 610 NCalc expressions passed.
- 005B checks passed including 98 reachable DEV pages, 172 PREVIEW pages, nested returns, service steps and withdrawal. All 25 + 29 installed Strategy and 32 + 32 Engineer files matched. 2,591 to 2,612 static properties, unchanged 127 actions and all 634 RE names. Property Snapshot list reviewed: yes, PitPitExit and ShiftAssist prefixes already apply.
- Advisory audit exits 1 on both versions. Same six errors, 23 warnings and 16 information groups. ToggleLaunchMode unresolved in Driver, Alerts and Strategy, two old Strategy PitExit prediction names and VerticalTrafficBar version mismatch. The DEV reference to ToggleLaunchMode also lacks a registration. Do not rely on it. No physical touch, live timing or connected evidence from static tests.

## Installed verification · 28 December 2026

Installed commit 80a7dcac0f970fdf8745dd0f715d1d057a46c3bd. The evidence commit changes documentation only. [UKSIM released to Andy](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8161041709). Retain the branch, offline backup and draft for post-race review.

1. **Compilation passed** with VS MSBuild 17.14.60. Installed version and hash matched the Release output above, before startup and after cleanup.
2. **Logic passed with inherited observations** as detailed above. The separate 003G package fixture used the candidate binaries and sources. The recovery rehearsal restored the exact DLL and seven preferences on offline copies and preserved a separate settings edit.
3. **Integration passed against the installed baseline.** No additional advisory findings. Both development pairs verified again after shutdown. Strategy DEV root 3342d051-ffe0-41ea-9944-1abcc835c21b, PREVIEW bbebe796-5768-4ab2-8960-e7323b4f4efc. Engineer DEV ff738be5-11d8-5240-9fc5-6331abd4d1aa. Driver v1.1.1 and Alerts v1.1.0 were checked through installed references, inherited tests and Overview. No active warning or hardware exercise.
4. **Manual SimHub passed disconnected only.** Licensed 9.13.11 Live, waiting for data. Non-elevated startup at 18:56:42 UTC, creation and initialisation logged, v1.1 Loaded and Monitor Ready. The inherited estimated-lap validation appeared at idle. Engineer waited for a verified race entry with RE.Driving false. In the existing 005B action-free probe, NCalc and JavaScript agreed on ten labels and flags. Slot 01 was configured and 02–10 unavailable. The Driver face read ON. Available Properties showed Enabled true and State Off together. Unmodified DEV rendered Standby, Basic, DEBUG ACTIVE, Fuel LIVE and Monitor Ready. No DEV taps. PREVIEW Configuration → Messages → Configuration → Standby passed. WPF chrome can cover the top of the local target. No simulator commands, replay, remote device, actual driver or operational acceptance.

Final Exit at 18:59:46 UTC. No warning or error level entries in the run log. Archived the temporary fixture and three new screen states off host. Restored 47 changed cache, host setting and rotated backup files. All 3,575 protected paths remained, no extras. Only the candidate and GlobalSettings.json differed. Licence files compared by hash in place. No profile, controller, production dashboard or prior recording changes.

## Recording and observations

Normal logs, eligible Race-entry and checkered summaries, and session traces remain available. Enabled Monitor Event CSV, debugging mode and Property Snapshot with Fuel/Strategy, Shift Assist and Message System added to existing Car/Opp/H2H, League and Raw groups. Chose PER LAP. Left verbose and high-rate debug streams off. DEBUG ACTIVE is expected. The monitor CSV collects eligible events only.

**Before driving**, Lala Plugin → Settings → Debug → Debug Options → Property Snapshot → START once per SimHub launch if desired. Confirm RECORDING. STOP after the last session. READY alone does not record. Keep previous columns. Do not reset between races. Per-lap data cannot reconstruct brief warnings, exact page changes or frame timing. Note approximate lap and page only when convenient. [Limits and archive](Property_Snapshot_Debug_Workflow.md#rolling-limits-and-recovery).

- Caterham — notice grid to race, start and any naturally occurring Rejoin or warning.
- GT3 — glance at fuel and page transitions, Shift Assist setting versus cues, and H2H. No test actions during racing.
- Optional Daytona LMP2 practice — observe class traffic and whether Engineer finds the driver. A verified race entry may be absent in practice.

Private evidence under SimHub Logs, including SimHub.txt, LalaPluginData/MonitorSystem_Events.csv, LalaPluginData/LalaSessionSummaries/SessionSummary.csv and Traces. PropertySnapshot_Rolling.csv uses LalaPluginData or the Documents/SimHub/Logs/LalaPluginData fallback. Keep both histories. The live owner session remains untested.
