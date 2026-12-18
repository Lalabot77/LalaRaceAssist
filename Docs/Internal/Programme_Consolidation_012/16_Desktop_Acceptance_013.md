# CORE TASK 013 — Desktop Overnight Race Engineer Acceptance

Programme tracker [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881). Machine DESKTOP. SimHub 9.13.11, Windows build 26300.10253, Visual Studio MSBuild 17.14.60, .NET Framework 4.8, C# 7.3. This entry records the desktop observations against the [frozen matrix](05_Consolidated_Verification_Matrix.md) and [build register](builds.csv). The 135 original criteria and three comparison reserves still apply.

## Production identity

[CORE 012B #988](https://github.com/Lalabot77/LalaRaceAssist/pull/988) advanced accepted main to `a1ac0782bbf4a80f410369f8bd2973b8a2037901`. The frozen comparison baseline remains `fca4620fb58c67b9b7271881070511f7e0c55bcf`. Its product files match accepted main. F and G remain production-equivalent to their owner heads outside Docs and Tools. H retains E and G as its two parents and stays in draft. An additional Race Engineer Cloud Package 3 candidate was not identified in the register or the inspected refs.

| Stage | Frozen commit | MSBuild Release / Any CPU, initial DLL SHA-256 |
|---|---|---|
| A | `fca4620f` | `34657A432A128C5B0F9294E2B90C0A44CE62E88D92A403CC65C0418D44B1427C` |
| F ([#956](https://github.com/Lalabot77/LalaRaceAssist/pull/956)) | `f7c41c90` | `23C2BB85E0D43B10553176E9A453F8F7F46E7D78B2C68606AF21A6CB35E60ABB` |
| G ([#968](https://github.com/Lalabot77/LalaRaceAssist/pull/968)) | `81e36549` | `538F124D7C16345CB0CF2C431108D55C98A85FD588EF82650F93CF2C3E6A6827` |
| H ([#985](https://github.com/Lalabot77/LalaRaceAssist/pull/985)) | `e59153aa` | `579E639A070C4142190828B1C0827BD1E649A245C40A1D1645A078FC2DE010BE` |

All four builds passed with zero warnings and errors. Supplemental D and E parent builds passed with zero warnings and errors. The Driver runner rebuilt the A/F/G/H binaries separately. An installed result uses its own observed DLL hash.

## Verification levels

1. Compilation PASS for frozen A/D/E/F/G/H. Production assemblies built with Visual Studio MSBuild and installed SimHub references.
2. Automated logic PARTIAL overall. Strategy passed 865 checks and 14,976 oracle comparisons across A/F/G/H. Engineer returned 182/209/246/246 checks respectively, plus shared NCalc cases and 17 G/H lane, weather and signed pace cases. Windows Driver production cases passed. Its Rejoin and Monitor policy cases ran at source level with the registered known limitations. The optional adapter passed on all four using 17,304 redacted samples at 4 Hz across the recorded driving, observer and solo inputs. It verified a matched entry, driver/relief separation, one qualified lane entry/exit, dropout handling, camera independence, rank withdrawal and replay command gating within its fixture.
3. Static/integration PARTIAL. Engineer package counts were 17 screens, 528 items and five widgets. G/H matched the registered package and the reviewed 18 archive changes. The full dashboard audit reproduced six known error groups. The Property Snapshot list was reviewed. The `RE.*` and RaceFinish groups remain with Car/Opp/H2H. Reviewed Fuel/Strategy, Pit/PitExit, MSG and raw scopes. The original G/H WPF fixture raised a parameter-count exception. The test-only runner now invokes both reviewed publication signatures and takes the declared defaults for the extra inputs. Existing assertions passed on all four exact Release assemblies, with 12 synthetic renders per stage.
4. Manual SimHub runtime PARTIAL. Stage A completed a continuous 44:50 team replay in the disposable installation. Drive-A remains partial at criterion level. Package 1 has started its own matched run. The full register requires independent F, G and H verdicts.

Known baselines include #942 source characterizations, the six advisory dashboard contract error groups, the finish diagnostic zero discrepancy and the CORE 010 legacy groups. H passed the strict v2 and #971 paired checks. Accepted-register Messaging returned 10 PASS and 10 KNOWN. The original synthetic persistence test failed at hard-link creation in the sandbox, then passed all seven tests using normal Windows permissions on disposable data. The continuous recorded adapter eliminated a generation reset caused by a deliberately discontinuous sample extract. Assertion semantics and production files are identical to the frozen candidates.

## Recording qualification

All 44 indexed iRacing entries were present. Selected replay copies and their companions were verified by SHA-256. Raw frame reads used private original files while any SimHub playback used separate verified copies.

- R06 `20261209_002845` is the Dallara P217 Daytona solo capture. Its raw race definition is 86,400 seconds, unlimited laps, with team mode off. The recording spans 1:21:47 and begins during the race. Raw pit windows include entry around 915 s, stall around 926 s, exit around 1,010 s, next entry around 2,457 s and exit around 2,521 s. The approximately 24-minute pit-exit-to-pit-entry stint is suitable for a full-stint observation. Race green, finish, actual team handover and 24-hour uptime remain outside this asset's coverage.
- `20260117_152731` confirms a genuine team handover. The camera changes around 2,616.5 s, the driver loses seat authority around 2,618.5 s and the owned slot changes occupant around 2,622 s while its player-car index is retained. Indexed lane evidence returns after the dropout and clears around 2,665.5 s. The camera returns around 2,678.5 s. The separate `20260117_205753` observer capture supports camera-separation and rank-loss checks.
- `20261005_104221` includes grid, transition into racing, finish and cooldown. Future runtime use retains the original 1,409-second timeline.

## Safety and evidence

The original SimHub installation and dashboard packages were preserved. The disposable instance uses a separate SimHub app directory, profiles, settings, dashboard templates, logs and replay copies. An initial smoke wrote files in the shared WebView2 profile. Subsequent launches scoped WebView2 to a separate process-specific profile and checked the original profile for further writes. Raw telemetry, screenshots, protected files and diagnostic CSVs are held privately. Owner-dependent connected, physical acceptance and Daytona decisions stay open.

## Completed baseline team replay

The installed lab binary SHA-256 is `B293DB39EDCE01624856EB98B9789668ED24088D06F6FC233A770E8599124419` from the advisory Driver rebuild at the same frozen commit. The smoke confirmed SimHub load, replay start, measured driver fuel, timestamped exports and normal shutdown. It used 1×, 2× and 23×, so it does not supply a continuous Drive-A result. An owner-requested sidebar adjustment interrupted the next attempt. A new matching run started at frame zero from a fresh lab profile with record timestamps at 1×.

Drive-A completed frame zero through 154,317 at recorded timestamps and 1×. The automatic loop after completion is excluded. Two targeted capture windows and brief post-loop controls retained 953 snapshots across 2,358 properties with no malformed rows. Median spacing was 0.650 s in the early control and 0.832 s across the retained export. Rolling capture was stopped during the middle segment while playback continued.

The late control showed about 4.5 L measured near 41:10, then about 0.6 L measured near pit entry. A single logical pit visit remained associated with the same team-car slot through the recorded driver change. The camera moved away, driving authority withdrew and the roster then moved to a different occupant on the same slot. Observed fuel went UNKNOWN with a blank quantity. The indexed lane state cleared once near 44:25 and the camera returned near 44:39. The stint history showed 26 laps, 43:11 elapsed, and two attributed incident points. The plug-in returned to its waiting-for-entry state after playback stopped. Pressing Live supplies a different stimulus from a deliberate pause or an interrupted tracker. Repeated pit-panel presentation, mixed-learning checks, interrupted save protection and the directed withdrawal remain open.

Mid-run navigation reached Race Plan, Strategy, Stint History, Driver Rotation and Competitors in the plug-in. The dashboard package imported all 12 archive files byte-for-byte, including both bundled fonts. Native WPF rendered the Overview and Fuel & Stint pages. The upper 1920×1080 screen showed nearby traffic badges can overlap and some car labels are abbreviated. Baseline pace sign uses the pre-G convention. Package 2 presentation gates need their paired archive and independent runtime observations.

The Task 009 isolated probe and comparator controls passed. Process sampling on A observed 4.74% normalized desktop CPU and 379 MiB median private memory over a short quiet slice. The 244 s snapshot slice recorded 5.79% CPU, 424.5 MiB median private memory and 1,319 MiB aggregate process writes. At shutdown SimHub reported LaunchPlugin DataUpdate at 5.922 ms per call over 137,678 calls. That aggregate includes different render and diagnostic states. The cases do not establish a matched diagnostic cost or candidate delta. SimHub logged recurring exceptions in a separate third-party plug-in. Race Assist continued producing data during the observed intervals.
