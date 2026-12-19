# TASK 002 — RACE ENGINEER — Reliability and Operational Acceptance

## F · #956 · #899

Reviewed 5575937347bf88490e4b579d8d591f9fbec125e7. Historical integration f7c41c90e4e8db3953f447f43788647175103d9c. Forward merge d028952d3558ce458fedc704a66efa0c8621f855 with A 2eaf6c8f43cc610ed19999f2d3e59241b763e9cf. The five text conflicts were in the changelog, index, status, subsystem and user guide. The illustrated guide remains authoritative. No production conflicts with CORE 016. CORE 017 reconciled the recording library. #985 remains frozen evidence only.

### Risk and verification order

1. Identify each build, check the installed archive contents, run the local fixtures and protect data. Use isolated event stores for damage and recovery. CORE 016 protects separate profile, settings, marker and message stores. A readable file can still receive replay learning.
2. Compare A and F on the same driver source and seeds, tracking on and off. Observe the team entry across changes of camera, driver, pit and roster. Interrupt independently across entry and exit. Reject stale edits and expired observations. Neither Engineer operations nor the tablet can command iRacing. Keep Strategy, learning, assistance, driver finish and Summary authority unchanged.
3. Recheck Solo and Reset. The reviewed F adapter populated leader comparison fields for the indexed player even though Overview already suppressed self distance. This is inherited from main and is corrected independently here. The false expiry and relatch are shared lifecycle findings outside this correction.
4. Test G on F with the paired dashboard. Separate per-callback rank changes from the 250 ms projection and renderer. Keep physical CarSA traffic independent of Opponents class rivals. Check Spot first pass separately from directed pauses, Plan, Flags and repeated service. Preserve Team, Touch and Soak for coordinated acceptance.

Use the [original dispositions](../../Internal/Programme_Consolidation_012/acceptance_015.csv), [F verification card](../2026-12-17_Race_Engineer_Cloud/Laptop.md) and [CORE 013 comparison](../../Internal/Programme_Consolidation_012/16_Desktop_Acceptance_013.md). No transfer of results between binaries. A replay cannot establish connected or physical authority.

## Laptop verification · 19 December 2026

Windows LALA-MSI-LAPTOP. New attempts use the prefix RE002 and the original scenario suffix. Keep [015](../../Internal/Programme_Consolidation_012/17_Acceptance_015.md) as history. #985 is excluded. The SHA-256 values identify the actual artifacts. Rebuilding creates a new identity even where assembly version is unchanged.

|Build|Source|LaunchPlugin.dll|Engineer ZIP|
|---|---|---|---|
|A|2eaf6c8f43cc610ed19999f2d3e59241b763e9cf|1D62A713D85A060B2996AF29D4D5A9A2504348A5120E2A53BE4B11069A5E290A|6050168A196E16475A12EFDAF312127F8BFA2F0154CB9126A60003B27694A347|
|F|350040de4cd036e68dee75e13421724ce73dd052|DC2283C2ACC44A65ACA9C957A8801B2E5900322DB901D34C054C1C050A0EEC20|6050168A196E16475A12EFDAF312127F8BFA2F0154CB9126A60003B27694A347|

G has a [separate dependent review](https://github.com/Lalabot77/LalaRaceAssist/pull/968). Evidence-only commits require a tree comparison excluding Docs before reusing these identities.

### Compilation and automated logic

* Build-A-local and Build-F. Visual Studio MSBuild Release / Any CPU Rebuild, .NET Framework 4.8, C# 7.3, assembly 1.1.0.0. Both succeeded with zero warnings and zero errors. Windows Engineer checks passed 182 on A and 219 on F, plus 23 packaged driver and Strategy cases apiece and the mask and banner arbitration cases.
* Strategy per assembly passed 568 core, 73 simulator, 64 conditions, 151 fuel editor and 9 stint presentation checks plus 14,976 comparisons. The compiled Driver runner passed seven execution checks and one static check. It skips M.policy and R.* by design. Separate source runs passed 23 execution cases and one static check and retained six #942 known results.
* The native net8.0 source route is **not verified** here. The installed SDK is 11.0.101 and target pack resolution failed with NU1101. Supplementary runs changed only the temporary source harness target to net11.0. F passed 219 Engineer cases with five unused sliced-field CS0649 warnings. A long temporary path was shortened for the retry. Eight F review scenarios passed. No shipping framework change.

### Static and integration

Both packages passed 270 referenced properties, 20 local actions and 366 NCalc expressions, 17 screens, 528 items and five widgets. Compiled WPF passed bidirectional edits and navigation with the CORE 015 signature adapter. Each run passed the 14 dashboard contract unit tests, nine-archive structure audit and version audit. Advisory contracts remain **non-green** on both. Six error groups, 23 warnings and 16 informational messages matched, including three ToggleLaunchMode sites, two Strategy predicted gap sites and the Vertical Traffic Bar version. No waiver. RE properties route to CarOppH2H. Use FuelStrategy, PitPitExit, ShiftAssist, MessageSystem and RawDebug alongside it for authority and service comparisons.

### Independent assembly probes

See [fixture instructions](Probes/README.md). Tests below run separately on the exact assemblies outside SimHub. Source frame numbers are zero-based recording index ordinals. Seconds are recording offsets unless explicitly identified as session time. A test over selected frames does not establish wall latency, full host parity, connected command safety or renderer timing.

|RE002 attempt|A|F|
|---|---|---|
|Safety-A-local / Safety-F|13/14. Unpaired temporary fragment accepted as a fresh event.|14/14. Failed first-save artifact blocks opening. Cold process, delayed writer, lock denial, drain, explicit backup restore and replay isolation passed.|
|Drive-A / Drive-F, Off-A / Off-F|Both sampled paths passed|Both sampled paths passed|
|Gap-A / Gap-F|Four failures. Prior publication visible on return. The lane interruption also reported a duration.|Four passes. Old publication and preview unavailable. No trip invented across entry and no duration across a lane or exit gap.|
|Solo control / Solo-F|Self target incorrectly numeric +0.0 s|Self P1 reads OUR CAR with no gap, pace or fight. Independent of G.|
|Pause2470-F / Pause960-F plus A controls|Both API checks passed|Both API checks passed|
|Reset-A / Reset-F|Three session keys. No stale reads in probe.|Same result independently|
|R06 / local history|Three entries. Two completed lane intervals.|Same result independently|

* The recorded adapter ran 14,629 samples on each assembly. Counts were one entry, one exit, 100 dropout samples, 2,592 off-camera samples, 2,535 unavailable rank samples and 1,410 Solo samples. Use 20260117_152731 session 2 for Drive. The reduced callback test has 8,340 samples per variant. The two driver authority counts are 4,150 eligible and 4,190 pit-learning blocked, with two lane edges and zero command generations in all six variants. Continuous observation yielded one trip through substitution and 74.3667 session seconds. Injected local report 4.69 L at 3.2 L/lap from 2470.0016547 s, then Preview. The pair survived. Off never opened history. Independent gaps in seconds were [2500,2504), [2588,2598), [2613,2625) and [2662,2668). Counts describe sampled inputs, not learned laps.
* For elapsed freshness, test D frame 141749 at 2470.0016547 driving and S frame 55282 at 960.0115608 observing. Start a preview, wait 2.1 wall seconds, read while stalled, repeat the same clock and advance to the next **selected** samples 141809 and 55342. Both withdrew, stayed withdrawn and resumed on fresh publication. Old edits failed. Real pause, seek, switch, first callback and display latency still require SimHub. No #932 presentation change.
* 20261005_104221 session 2, player and camera 3. State 4 at frame 2539, state 5 at 76211, state 6 at 78761. Of 5,422 directed callbacks, 3,937 had driving P1 and 667 were outside state 4. No stale Stops or Fuel in those inactive reads. Synthetic self target tested separately. The shared false expiry (#887) and relatch (#886) remain outside the Engineer result. The historical Solo failure stays open.
* 20261005_101106 player 3 includes clock discontinuities at frames 73230 and 73245. Practice to qualifying at 80469 / 1372.5156 and race initialisation at 106916 / 1815.9326. Race ends in the file before green. 7,031 callbacks, 500 outside state 4. The session key checks do not prove same-key recovery or editor reset in the host.
* 20261209_002845 session 1, player and camera 0. 18,898 selected callbacks. Entries at 54683 / 914.7903, 146812 / 2456.8398, 222109 / 3718.1066. Each rearmed and dismissed once. First two exits at 60349 and 150604. Lane durations 94.85 and 63.5667 session seconds. Fuel rose from about 2.16 to 74.96 L and 31.28 to 75.00 L. Third duration unknown through frame 291430 / 4907.1730. This is a solo recording.
* Synthetic 86,401 one-second updates plus load retries. Hourly disk reload and a new session object after hour 11. All 24 visits, 16 substitutions, eight unchanged drivers, 24 incident points and 60 s lane intervals survived. This measures local history only. Queue headroom, CPU, real-time responsiveness, actual reconnects and continuous endurance remain open.

[Licensed laptop replay evidence and remaining gates](Runtime.md).
