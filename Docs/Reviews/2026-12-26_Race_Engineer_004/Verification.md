# ENGINEER 004 — Race Plan Recovery and RESUME FROM NOW

[Decision record and exact identities](README.md) · [Fixture](../../../Tools/EngineerRecoveryCases.cs) · [Runner](../../../Tools/Test-EngineerCloud.py)

## Daytona 24 · GT3 #77

One synthetic session starts on 30 January 2027 at 18:01:08 UTC. The operating inputs below are fictional. A new EngineerSession reads the flushed event from disk. No prior session object, formatted row or newest plan file supplies the working state. A second test runs three separate processes for save, return with Apply, and cold receipt verification. The runner waits for process exit between each. The licensed simulator and plugin host remain untested.

|Observation|Result|
|---|---|
|James 0052Z → Michael 0412Z|One 3 h 20 m DATA GAP. Five original stops unverified. Zero invented trips, completed stints or service records. No substitution time.|
|Fuel|The old report retains its age and loses the usable anchor. New report 48 L, 3.20 L/lap, 106 s/lap. Fixture-only one-lap reserve leaves 14 complete laps and reach 04:36:44Z.|
|Row 16|0440Z has a 196 s shortfall. 0435Z is 23 minutes away with 104 s margin. The saved original stays at 0440Z.|
|Rows 17 and 18|Andy at 0520Z and 0600Z. The 45-minute interval exceeds the fixture's planned range. Missing capacity yields “Check fuel range”.|
|After Apply|FOLLOWING / PARTIAL HISTORY. Duplicate request returns the receipt. Eligible undo restores the previous deadline with gap and audit retained. New qualified service progresses once and rules out undo.|

[004A continuation results and negative controls](004A.md#reproduction-and-results) supersede the check counts below.

## Cloud evidence

Run from this checkout with Python 3, Node, .NET SDK 8.0.428 and matching Microsoft.WindowsDesktop.App.Ref 8.0.34 for the optional markup step.

```sh
python3 -B Tools/Test-EngineerCloud.py --compile-view
python3 -B Tools/Test-Engineer003F.py
git diff --check 8ed026227b460c536557825be3195dc8500252b7 HEAD
```

1. **Compilation** · Release isolated C# 7.3 and SDK net8.0-windows WPF markup succeeded, zero warnings and errors. Verified generated EngineerView.g.cs and BAML. Uses the SDK JSON assembly, selected source slices and abstract FuelCalcs.EngineerBasis signature. Omits the live Opponents adapter, simulator, package expression runtime and private recording reader. No authoritative .NET Framework 4.8 solution build.
2. **Automated** · 822 baseline Engineer checks plus 54 recovery checks, 876 total. The separate restart sequence passed 2 + 4 + 2 additional checks. 64 CarSA and 29 Messaging characterizations. Tested cold reconstruction, switched team/event/driver, camera independence, stale reports and measured zero, unknown range, timing edits, midnight, terminal row, two outages, missing progress and lane proof, role and generation changes, replay, expired admission and commit, reversal, missing or altered data, disk replacement, failed save, leftover temporary, duplicate requests and callbacks, superseded trial, retained Partial, manual correction and undo. Synthetic epoch only.
3. **Static/integration** · 492 referenced Engineer properties, 20 actions. 003F package check covered 256 JavaScript sites, 199 assertions and 74 source intersections. No dashboard changes. Property Snapshot list reviewed: yes, ResolvePropertySnapshotGroup maps RE.* to CarOppH2H. No registration or grouping additions. Check partial coverage and fixed offsets in the native gates.
4. **Licensed SimHub** · Not performed. No deployment, host, replay, device or connected test. No release or operational verdict.

## Acceptance still required

- [ ] Obtain and integrate [the shared CORE decision](README.md#core-dependency). Test conflicting mode sources, silent expiry with and without reads, queued restoration, rapid event changes and stale request rejection at the actual commit boundary.
- [ ] Locate Visual Studio MSBuild.exe, rebuild LaunchPlugin.sln Release / Any CPU, .NET Framework 4.8 and C# 7.3 with supported references. Run Test-Engineer.ps1, Test-EngineerView.ps1 and Test-EngineerDashboard.ps1. Preserve [002E](../2026-12-19_Race_Engineer_002/002E-G-Resume.md) and [003G gates](../2026-12-26_Race_Engineer_003H/Acceptance.md).
- [ ] On a separately allocated licensed host verify native scaling, tab order, focus, disabled controls, midnight UTC date, stale withdrawal, repeated clicks, text edits, acknowledgement reset, accessible open work, history rows, compact status, copy/print and Undo. Confirm original files and user reserve unchanged.
- [ ] Exercise true process shutdown/restart, hard interruption on both sides of replacement, write denial, old files, changed versions, backup protection and disk latency with private fixtures. Check real UTC alignment, local DST ambiguity, prolonged observations and two independent gaps.
- [ ] #899 / #902 / #903 / #904 / #932 remain open. Verify indexed observer lane truth, player and relief roles, camera changes, pause/seek and two qualified visits with CORE 022, meter interruption, unknowns and service corrections. Require connected and physical evidence for operational acceptance. Verify no shared writes or simulator sends. WORKFLOW retains runtime priority.
