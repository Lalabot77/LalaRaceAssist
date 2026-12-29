# TASK 030D — CORE — Consolidated Racing DEV Calculation Integrity and Regression Correction

**29 December 2026 · UKSIM Desktop · existing CORE 030 · OWNER REVIEW**
[Draft #1046](https://github.com/Lalabot77/LalaRaceAssist/pull/1046) continues [030C](Racing_DEV_030C.md) at `f6d59d30`. Development only. Keep #1043, #1044, #1047, #1048 and #1049 open. All nine production holds remain. The owner accepted the 030C connected and supervised observations within their demonstrated scope. The corrected runtime has only been exercised disconnected in SimHub.

## Scoring

[Issue #1048](https://github.com/Lalabot77/LalaRaceAssist/issues/1048) · `8f8a2020`. In the starting trace the counter advanced while both result channels could still describe the previous lap. Four of six connected and five of six replay pace samples were stale. The settled display could look correct after the wrong value had entered the average. A best time and its six saved splits disagreed.

1. [The existing player frame](../../EngineerContext.cs) carries the completed lap and a qualified score. SessionTime minus LapCurrentLapTime identifies the current lap's start. Once the clock resets near the line, the difference between consecutive starts must agree with LapLastLapTime within 0.5 ms. Indexed count and last time must agree when present. Equal successive times are permitted. A missing prior origin, a skipped lap or conflicting channels cannot prove a result.
2. [The fuel path](../../LalaLaunch.cs) retains DetectLapCrossing, the driver gate, measurement boundary, watermark and PER LAP request. CapturePendingLap freezes crossing evidence once. ResolvePendingLap and GradeLap consume it at most once after scoring or expiry. The three-second scoring window is bounded by continuous observations. A two-second freshness break, replay discontinuity, driver or entry change, reset or generation retirement can invalidate the pending join earlier. Late data cannot reinstate it. An unscored interval cannot qualify via the previous lap.
3. Keep pit, warm-up, incident latch, tyre condition, leader, burn and line sectors with their interval. Preserve the original sample quality and learning rules. Permanent updates additionally require continuing eligibility on the same profile. The player as overall leader uses the matched result. Other cars retain indexed sources. [PitCycleLite](../../PitCycleLite.cs) uses completed lap identity for in and out laps. Service accounting, PER LAP timing, command permission and operational recovery are unchanged.
4. [Engineer](../../EngineerSession.cs) retains its own eligibility at the line and awaits indexed confirmation of that same result. It includes a valid first lap and rejects the observed incident interval under its surface and team evidence rules. Strategy excluded its opening interval but the existing Rejoin latch did not reject that incident. Comparing the two averages requires comparing the admitted laps. The correction leaves that policy difference visible.
5. For PB association require six positive sectors from the captured line and a sum within 3.5 ms of the score, allowing for millisecond rounding. Omit unreliable splits. An already stored equal PB may prevent replacement. Earlier dry average, timestamps and split provenance need separate review. A saved dry value can influence initial estimates and derived wet fallback. Existing fuel history was independently supported. There is no profile migration. Preserve a verified backup before any separately approved, narrowly scoped repair.

## Race distance

[Issue #1049](https://github.com/Lalabot77/LalaRaceAssist/issues/1049) · `69b437e5` and `cdaff371`. LIVE correctly detected a lap race. The runtime forecast still preferred any positive clock, and Engineer separately displayed the raw countdown. An administrative ceiling produced thousands of projected laps and dozens of fuel visits.

[ResolveRaceDistance](../../FuelProjectionMath.cs) qualifies only the current race and its explicit limits. The planner can detect a later race independently. Use the full declaration before green. Once running, a lap race uses SessionLapsRemainEx including the current lap, even for a lapped player. A positive normalized count can fill an absent Ex. Zero is meaningful. Reject contradictory counts and the unlimited sentinel. Do not unlock the clock when an asserted lap limit has no reliable remaining count.

For time limits use a qualified countdown and the existing after-zero allowance. With two limits the clock can shorten the lap budget only when comparable at the applicable pace. No timed extension applies to a lap basis. Preserve leader, player and session completion as distinct boundaries. Publish distance independently of burn. Recompute fuel needed, deficit and fuel visits from that horizon. Keep the selected DATA inputs, contingency, reserve and prescribed plan visits under their existing owners. [Engineer](../../EngineerDisplay.cs) can show LAP or LAPS with no synthetic race seconds.

Synthetic example with a 26-lap declaration, a 24-hour ceiling, 19 laps remaining, 1.3 L/lap, 22.5 L on board and 33 L capacity gives 24.7 L needed, 2.2 L short and one fuel visit. A prescribed plan can still show zero. A genuinely shorter 500 s horizon at 50 s/lap and zero allowance yields ten laps.

**FINAL LAPS at green**. Both Strategy views consumed Race.LastLapLikely or Race.EndPhase 2 on the active race pages. Both logs showed phase 2 with a negative countdown sentinel immediately after green. UpdateFinishTiming now requires a coherent running transition from positive to zero to establish expiry. A checkered flag can confirm presentation at zero after progress without manufacturing a timer origin. A first zero, negative sentinel or discontinuous clock is insufficient. Corrected visual behavior awaits a connected observation.

## Planner text

[Issue #1044](https://github.com/Lalabot77/LalaRaceAssist/issues/1044) · `5c3ff30d`. The general duration parser interprets `1:26` as 5,160 seconds. The starting 030C short parser already returned 86 but accepted `1:26.1234` when the planner rejected it. GetProjectionLapSeconds and ResolveDataGovernedBurnAndPaceBasis now use the planner grammar for short text. Accept dot or comma and up to three fractional digits. Keep the explicit longer-duration path, preset precedence and LIVE and MANUAL ownership. The original keystrokes are unknown.

## Verification

| Level | Evidence and limits |
|---|---|
| 1 · Build | Visual Studio 2022 MSBuild Release / Any CPU, x86 WPF, .NET Framework 4.8, C# 7.3, installed references. Rebuild succeeded with zero warnings and errors. Runtime source `cdaff371ded430d8765347429950b6e8eb5eecef`. Subsequent changes cover tests and documentation only. |
| 2 · Corrective | Three consistent passes each of Strategy, Engineer, matched observation (93,129), countdown (247) and allowance (36). Seven correct scores in each Live, Record and Replay fixture on clean and existing disposable profiles. Readiness after three accepted results, single grading, no command generation, connected copy updated and Replay unchanged even on subsequent save. Engineer reproduced the expected eligible sequence on both sources at strides 1, 7, 30 and 61. Additional three passes of Strategy and Engineer after moving fixture expectations to local inputs. |
| 2 · Wider | Strategy includes 4,608 timed, 3,888 lap, 5,040 minimum-stop, 1,440 simulator comparisons, profile, condition, editor, 59 distance and 60 compiled observation checks. Engineer 899 checks with paired bindings. CORE 020/020A/021/022, command expiry and preparation, PitMax, combined integrity and precision, snapshot writer, Driver, Messaging, WPF and contract checks exercised. Physical transport excluded. See exceptions below. |
| 3 · Integration | Reviewed crossing to grade order, existing frame and lock ownership, entry and lifetime resets, profile writes, forecast and finish exports, snapshot selection and dashboard bindings. Sixteen contract tests passed, as did the current 17-screen Engineer package check and separate Strategy 005 assessment. Existing paired fixtures test the corresponding package revision. No package, new property, command, AUTO, recovery, service or simulator changes. |
| 4 · Host | One licensed disconnected 9.13.15 startup. Initialization including the profile load path completed, 3,765 DataUpdate callbacks, both local Quick Run pages idle and normal final exit confirmed. No direct loaded-count assertion, connected selection, driving, simulator launch, command, unattended replay or physical monitor qualification. |

**Remaining checks**. The wider proposed CloudFinish suite still fails 5,121 of 39,905 assertions against 7,857 on the starting tree. No new failing assertion IDs in that comparison. Eleven driver and 5,110 lifecycle expectations remain. Summary reproduces existing gaps. The zero strategy debug probe still fails on both versions. Legacy PitCycle extraction lacks the historical scLoss anchor on the baseline. Direct tests exercise the revised owner. Six known Driver cases (#942), six Messaging findings and the dashboard advisory audit (six errors, 23 warnings, 16 informational results) remain separate. No acceptance criteria were relaxed for these findings.

### Repeating the offline comparison

Run [Strategy](../../Tools/Test-Strategy.ps1) and [Engineer](../../Tools/Test-Engineer.ps1) against the Release build with their corresponding packages. Default synthetic checks require no recording. Optional `-TimingInputs` points to a private disposable folder. The test scripts execute production calculations with reconstructed inputs, without driving the SimHub callback loop. The optional comparison is specific to the seven-line case. Never commit or attach the inputs, profile or detailed results.

- Headerless Native.csv and SimHub.csv in time order contain session seconds, tick, completed laps, current lap seconds, last lap seconds, remaining Ex, team incidents or sole local equivalent, player surface, pit road Boolean, fuel litres, lap fraction, session state and current lap.
- Checks.csv contains completed lap, independent scored seconds, then line session seconds, measured fuel and stable burn for Record, then the same three for replay, then remaining Ex. Use invariant decimals. Freeze the original line inputs when comparing fuel projections. These are estimates at measured inputs, not a prediction of exact future callback timing.
- Fixture.txt contains six lines for car name, track key, track label, start seconds, end seconds and the original saved dry average in milliseconds. Use a copied connected/plugin/CarProfiles.json. The tests redirect saves to isolated storage. Keep a separate copy of the originals.
- Compare after warm-up for Strategy and after excluding the incident line for Engineer. Observe raw counter advances independently of score arrival. The probes also exercise identical times, immediate to 2.5 s delays, missing and invalid results, expiry, substitution, stale input, seeks and loss of identity.

## Separate referrals

- **Opponents and Engineer**. The roster lacked usable positive native class IDs. Track neighbours and raw player rank could coexist with suppressed race comparisons. Check effective class membership, unique order, active driver, progress and official agreement per entry. The exact failing join is unresolved. Never substitute a track neighbour for a verified rival.
- **Dashboard**. Inspect the nested race H2H time cell at web scale, placeholders, singular sample label and read-only control wording. Review traffic widget and garage colour audit findings separately. A natural Rejoin warning establishes visibility only. Launch and untouched controls remain unverified. No dashboard definition or later Engineer candidate was imported.
- **Workflow**. Repair the obsolete historical extraction separately. Continue supervised replay with positive advancement, process ownership, independent closure protection and post-exit reconciliation. A disconnected load does not qualify unattended replay.

## Installation and rollback

Installed LaunchPlugin.dll 1.1.0.0 SHA-256 `B7896F133B7521E6B9072BF61277EF38A2875D35E6689839779DC8E95725B383`. Preserved 030C SHA-256 `140864D5AE6AB11A47D5B08445BAA6A6E7862CF17A3F5065DFE909F04F7A91BA` and the earlier recovery chain. Rehearsed the private DLL-only rollback with hash guards. Host and simulator were closed at replacement. After normal exit, retained both versions of host housekeeping writes and restored the protected baseline except for the DLL. Profile bytes and recording inventory matched. UKSIM released with SimHub closed. Never restore old settings over subsequent owner work.

## Owner checks

1. Preserve the current profile and begin recording before grid. Use Raw Debug, Fuel/Strategy and Car/Opp/H2H. Mark Go to Grid and seated separately. Check car, track, LIVE, host mode, simulator playback and temporary generation. Zero IDs must give no command authority.
2. Start PER LAP before green. Check actual declared distance and no early FINAL LAPS. Compare native remaining laps, fuel on board, selected rate, deficit and fuel visits against plan visits separately.
3. Complete at least three qualifying laps after warm-up. Prefer seven scored crossings. Compare each settled score, pace readiness, Engineer last three and stint, PB and any splits with the same lap. Check one eligible capture per line even if a result follows later.
4. Stop capture and recording safely, close normally and retain evidence. Compare connected learning and subsequent supervised replay separately. Confirm no replay writes and no stale values on a new observation. Retain timed, dual-limit, lapped and finish cases for owner qualification.

RETURN TO: Lala Dev Control Centre
