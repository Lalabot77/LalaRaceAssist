# Task 018 · Local acceptance register

All entries pending. The command centre must authorize installation and reserve exclusive host access first. Use the [protected replay procedure](../../Internal/SimHub_Replay_Testing.md). No active campaign may be interrupted. The order and exact rollback revisions are in the [review](README.md).

## Build and protect

1. Record a clean checkout, candidate and parent, host identity and framework versions. Build each reviewed stage separately in an isolated Windows workspace with .NET Framework 4.8 and C# 7.3. Check project post-build actions before invoking MSBuild. Prevent any deployment into a live installation. Use Visual Studio Developer PowerShell and verify the selected engine with `Get-Command MSBuild.exe`. Stop on any unexpected nonzero exit or missing dependency.

```powershell
MSBuild.exe LaunchPlugin.sln /t:Rebuild /p:Configuration=Release "/p:Platform=Any CPU"
.\Tools\Test-Driver.ps1 -Suite all
.\Tools\Test-Strategy.ps1
.\Tools\Test-Engineer.ps1
.\Tools\Test-EngineerDashboard.ps1
.\Tools\Test-EngineerView.ps1
Get-FileHash .\bin\Release\LaunchPlugin.dll -Algorithm SHA256
```

2. Run the source tests from the [review](README.md). Keep raw counts, warnings, failures and skips. Check both tooltips in Profiles and the Strategy help text. Record the final DLL hash after all runners. Keep verified backups and hashes of the original DLL, complete learning and profile trees, dashboard packages, settings, logs and summaries. Compare only authorized disposable copies. Record installation and loaded identity, settings, role, seed and recording hashes including sidecars. Preserve all originals. Do not issue simulator commands.
3. Replay the combined candidate for the independent gates below. Reuse #989/#990 baselines only with matched build provenance, host, recording, settings, seed, diagnostic mode and coverage. If attribution fails, rerun only the affected gate on its parent in an isolated host. Do not install A as a rollover remedy. Keep #971 lifecycle and #972 shadow acceptance separate.

## Continuous Race passes

Play from recording zero, through eligible first green and all in/box/out samples to first driver finish, cooldown and first EOF. No seek, pause, acceleration or restart in a measured interval. Three passes total 7,220 seconds (2 h 00 min 20 s) plus setup, extra controls and analysis.

|Recording|Expected evidence on the combined candidate|
|---|---|
|R03 Imola 20260312_203911 · 4,062 s|35 laps, L23 about 44 L, no tyres. One physical visit, one confirmed box departure, one final debrief, one eligible publication and take, at most one request. One stop, previously 11.|
|R04 Algarve 20260122_144613 · 1,749 s|12 laps, dry to wet, about 27 L and four tyres. One visit, one confirmed exit, one debrief, one eligible publication and take, at most one request. One stop, previously eight on D. No relatching as pace changes.|
|R01 Zandvoort 20261005_104221 · 1,409 s|12 laps. Zero entries, service, final debriefs, publications, requests, adoption or stops. Flat zero trace.|

**A.** Match the lane edges to raw car identity. Reconcile entry, stall, exit, completed lap times, pace, in/out latches, direct/DTL source, readiness, take, request, adoption and final debrief separately. Verify later ordinary laps cannot change a held candidate or republish it. Compare the pre-existing lane/box phase and pit warning behaviour.

**B.** R06 solo Daytona 20261209_002845, 4,907 s. Preserve both valid visits (about 72.842 L plus four tyres, then 43.720 L fuel only). Keep recording across the third open visit and label the automatic wrap separately. Confirm session time regression around 6572 to 1666. No first or subsequent ghost take, request, blocked metadata change, debrief or phantom box completion. The mid-join cannot produce a complete row. Compare values immediately before wrap, after wrap and after reload. Historical disposable transitions 29.38 → 509.12, 29.17 → 509.16 and 29.01 → 509.61 s must not recur. Repeat the boundary on both authorized lock seeds. Check separate rewind, restart, token change, interruption in stall and fresh entry recovery. Preserve a continuous repair over 300 s with normal travel. Require valid evidence for the whole stationary interval.

**C.** Parse delimited files with a CSV reader. Compare exact 30-field v2 header and nine-field trace with the seed. Verify one append per eligible race, no partial or cooldown row, one final racing lap, preserved earlier bytes and distinct race traces. Check Actual_PitStops against confirmed completed box visits independent of requests or detectable work. PitStopIndex starts at zero and reflects the cumulative exits at each sample. Confirm an InBox followed by LeavingBox with the stall flag explicitly clear before checkered, even if lane exit follows the finish. Count once, including without another trace sample. If departure evidence is missing, wait for a continuous lane exit. An open box at the line and a cooldown visit count zero. Test simultaneous exit/line ordering, a disabled learning path and consecutive races.

## Additional directed evidence

* Confirm the actual track and car for 20241227_230039 (measured Sebring). Start before 3312 s, cover 3502–3537 and 3658–3680 and subsequent laps. Verify lap numbers. If they are not consecutive, collect a separate adjacent pair before first out-lap eligibility. Two completed box visits can yield one complete learning pair. Use a full eligible race for multi-stop row acceptance.
* Check the short #927 Pit Entries recording only if raw stall, work and line evidence are adequate. Otherwise obtain a true drive-through and bare transit. Include penalty-only dwell, cancelled orders, unknown flags, tyre-only same compound, tear-off, fuel-only, combined, optional and mandatory repairs, fast repair, a tiny fuel rise and an aborted visit. Require one count for a completed box visit even with a cancelled request, a penalty only or no work signal. Require zero for orders without a visit, missed box alone, transit and a drive-through, even with eligible travel. Confirm no second count on repeated box phases or lane exit.
* Rerun the relevant Daytona team 20260117_152731 approach through slot 5 handover (lane near 2591 s, seat change near 2618.5 s), indexed exit and following ordinary laps. No split or attribution of disputed work. Verify learning can resume on a fresh authorized visit. Require separate supervised connected evidence for ambiguous order/flag timing, team authority and service not observable in recordings. No automatic waiver.

## Evidence and cleanup

Property Snapshot list reviewed: yes, existing groups cover the unchanged export surface. Capture PitPitExit, RawDebug (PitLite and TrackLearning), FuelStrategy, CarOppH2H and MessageSystem. Correlate pit phase, lane/box totals, direct and DTL, last saved, profile source and lock, debrief, strategy and finish with session time, token, replay state, player and indexed lane, stall, speed, lap, fuel, PlayerCarPitSvStatus, tyre selections, compound, tear-off, fast repair and both repair streams. Use private logs for missing short edges. Record any unavailable signal and withhold dependent credit.

For each run diff the disposable tree against its own seed, including value, source, timestamps, lock, blocked metadata and unrelated fields. A valid locked sample may record rejection metadata. Interrupted measurements must not reach that path. Verify reload and compare before and after each visit. Stop the test host, restore authorized originals, verify hashes and remove only session-owned temporary artifacts. Keep private evidence local. Report PASS, FAIL, PARTIAL or UNCERTAIN per gate with build and coverage, then return to the command centre.
