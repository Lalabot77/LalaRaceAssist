# TASK 002E — RACE ENGINEER — Continuous Race Acceptance

## Reallocation · 21 December 2026 · #881

Supplement to [the two earlier race passes](002E.md). Retain original CORE 015 dispositions and both production holds. This work covers verification only. The post-shutdown integration of #1011 is the [accepted CORE 018E/F procedure](https://github.com/Lalabot77/LalaRaceAssist/issues/901#issuecomment-7915671287). The supervised pair exception does not apply to these partial windows. Keep #919 with shared Pit and Summary, #929 with Strategy, #903 and #904 with the owner. No automatic observer service inference.

### Recording suitability

The installed library has 45 recording indexes. A first scouting sweep sampled the player every 2.5 seconds and more often in lane. A second sampled at the next indexed frame at least one second after each observation, grouped by SubSessionID, session number and player slot. It found 37 Race groups within files. Select completed player lane passages beginning in state 4 with an in-lane tank rise above 0.01 L for closer inspection. Only two groups had at least two such passages. These scans can miss short events. A tank change is a scouting signal only. Use the complete indexed lane windows to examine continuity and the compiled measurement result to adjudicate service.

| Recording | Source ordinals, zero based | Qualification |
| --- | --- | --- |
| 20261209_002845 | 54683–60349 and 146812–150604 | Two exits. No clock breaks in the checked windows. Starts running in lap 14, SubSessionID 0. EngineerContext requires a positive identifier and Follow requires coverage from start. Excluded. |
| 20241227_230039 | 142900–145151 and 201324–203263 | Session 2 slot 14. First in-stall equal-time rises at 144241, 144357 and 144416 above 0.02 L. Both previous licensed runs interrupted that visit. The later visit qualified. No basis for two consecutive automatic advances. |
| 20260602_200359 | 95954–98008 | Session 3 slot 7, Donington. Race grid and first crossing available. One potential qualified visit. Full ordinal check 95500–98199 had no backward jumps, intervals above 0.5 s or equal-time fuel changes above 0.02 L. Suitable for an independent G correction. |
| 20241203_211322 | 91897–93424 | One Race visit at Spa. The later tank rise in this file belongs to practice in another event. |
| 20251202_221329 | 113400–115517 | One Mugello service. A second replay would be a separate race. |

Do not join files, invent a starting identity or alter the recording clock to satisfy the two-stop requirement. A continuous qualified race with positive session ID, witnessed start, two normal boxes with uninterrupted same-driver authority, and usable post-exit time is still needed.

### Assembly controls

Compile [Control002E.cs](Probes/Control002E.cs) independently per [the probe instructions](Probes/README.md). Use the matching Release output for each [002D identity](002D.md). Pass the installed dependency directory as argument one and either `numeric` on A or `follow` on F and G. The fixture uses no host or history writes.

- A passed 2 assertions. F and G each passed 43, including the same 2 numeric controls. Both published input sets from Sebring sample 6 went through all three compiled StintFuelMath.Calculate methods with a zero origin and the published fractional distance. Every assembly returned 8 stable whole laps for F's inputs and 7 for G's. This tests the downstream threshold only. It cannot explain the different sampled inputs.
- Two entirely synthetic runs per candidate at 0.1 s intervals. Simulated authority, phases, pit surface, speed and capacity. Real ObserveFuelFrame → PitFuelMeasurement → EngineerSession service and schedule methods with three notifications per eligible callback. Two 10 L completions advanced planned rows 1 and 2 exactly once each, locking 2 then 3. Tyres stayed unknown. Elapsed time included each visit once.
- A separate equal-time 0.2 L rise interrupted the first service. It remained pending with no net quantity and one locked row. The next normal completion advanced row 1, leaving two locked. In both runs a Partial correction after visit two preserved history and 10 L measured, reopened the work, retained assumption provenance and rejected the superseded revision.
- The synthetic results extend the earlier direct meter check across the upstream continuity decision. They do not qualify a licensed two-service race, host callback delivery, tyre replacement, an actual substitution or a full tank. No command, shared fuel, learning, Strategy or lifecycle changes.

### Identities

The accepted main at preflight was f32564950c124cf0f3991f567d3dce7843625754. Relative to Build-A, only Docs and Tools/Snapshot changed. Candidate worktrees at 0c008dded72887d5cdd20412670fa80f1b8f03ce and 8d258b8f9cd940aa13f567e74cfb453c54ac3472 already included that merge. No additional reconciliation needed. Reused the [exact 002D MSBuild outputs](002D.md#build-afg--compilation) and matching packages, comparing the installed assembly and each of 12 archive files before testing. This review adds no plugin or package changes. Retain the inherited failures in the earlier register, including #942, #919 and the shared fuel continuity questions. #985 remains historical only.

### Numeric fuel · earlier Plan-F/G extracts

Used [ClockFuel002E.py](Probes/ClockFuel002E.py) on the two separately qualified Sebring extracts, with the private [Segments CSV schema](Probes/README.md), session 2, player 14 and skip 2 to omit Lone Qualify. Run with Python 3, passing source CSV, session, player, first-pass CSV and number of leading columns to skip (excluding the property key). For each Car.Debug.SessionTimeSec use every indexed observation within 0.1 µs, round the recorded gauge to binary32, then compare all possible start minus end differences to Fuel.Burn.Analysis.LastLap in the **next** PER LAP column, only where SessionSampleCount increases by one. This uses observed clocks and callback order. No interpolation, selection among ambiguous deltas, or pairing across attempts. A unique difference does not identify an ordinal where clocks and quantities tie. The last crossing has no subsequent observation.

All nine accepted laps on each candidate (2, 4, 5, 8, 10, 11, 16–18) agreed to within 1e−10 L. Some clocks recur, always with the same fuel at these endpoints. At lap 10 both received 122232 → 129364 and both reported **3.40073871612549 L**. For the burn used on race sample 6:

| Candidate | Lap 2 endpoints | Lap 4 endpoints | Litres on laps 2 and 4 | Mean L/lap |
| --- | --- | --- | --- | --- |
| F | 65886 → 73090 | 79995/6 → 87023 | 3.21710968017578 and 3.27251815795898 | 3.24481391906738 |
| G | 65880 → 73070 | 79995/6 → 87040/1 | 3.20959091186523 and 3.28393936157227 | 3.24676513671875 |

The two means independently reproduce the two stable burns. As a cross-check, the live lap 5 result had already entered the analysis count at sample 6, but the stable value was still the two-sample mean. The earlier floor difference has a quantified upstream input explanation. This does not attribute callback timing to a candidate or prove identical frame delivery. Do not change thresholds. The actual A Sebring race and whole-race numeric parity remain open.

## Drive and Off · Daytona Early Stint

20260117_152731 · Race session 2, driver slot 5, camera 5 at crossings. Original licensed host 9.13.11, fresh process per attempt. Use identical protected data, the existing locked dry track profile and default assistance. Confirm Engineer tracking in Settings before each pass. Use recorded timestamps 1× continuously from start to just after lap 100 (approximately 09:35 of 44:50, 154317 on the replay counter). No seek, pause, EOF or second race. Use PER LAP Fuel/Strategy, Car/Opp/H2H, Pit/PitExit, Raw Debug and Shift Assist, plus muted replay Shift Assist debug at a 10 Hz maximum. No manual inputs during the driving window. These are opening comparisons. The later continuous handover remains separate.

### Protection and timestamps

UTC, 21 December. Single-pass ReplayGuard from accepted #1011, 990 seconds per process. Checked initial DLL, all 12 package files, self-test, correct host PID, worker readiness and both growing journals **before** START. On Off-G the first directory check preceded journal creation. Stayed Live and checked both processes and both growing files again before starting. STOP, observed READY, immediate Live, confirmed Final Exit and both worker results, preserved full private captures, ran first_pass.py, isolated replay outputs and restored affected originals. No successive-race exception.

| ID | PID | Workers | START | Replay | STOP | Live | Exit | Bytes |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Drive-A | 19832 | 24912/24852 | 19:46:50.611 | 19:47:19.781 | 19:57:00.707 | 19:57:05.372 | 19:57:11.011 | 152410 |
| Drive-F | 6744 | 9200/6980 | 19:23:45.294 | 19:24:07.037 | 19:33:43.930 | 19:33:47.362 | 19:33:52.635 | 152295 |
| Drive-G | 16088 | 17144/17760 | 19:01:05.852 | 19:01:26.397 | 19:10:59.942 | 19:11:02.849 | 19:11:08.151 | 149683 |
| Off-A | 14592 | 21380/1332 | 20:00:24.062 | 20:00:44.094 | 20:10:29.726 | 20:10:34.976 | 20:10:40.574 | 132620 |
| Off-F | 10000 | 3628/19636 | 19:35:33.945 | 19:35:47.395 | 19:45:31.054 | 19:45:35.222 | 19:45:40.818 | 133143 |
| Off-G | 19884 | 16576/25592 | 19:12:21.179 | 19:12:33.824 | 19:22:14.003 | 19:22:17.212 | 19:22:22.459 | 132597 |

### Crossings and fuel

Raw lap transitions at ordinals 4278, 9985, 15677, 21215, 26762 and 32246 (76.2351, 174.5690, 273.2344, 369.8022, 465.6024, 561.8678 s). Compare each session clock to the indexed observations from 70 frames before through 119 after its transition using ClockFuel002E.py with session 2, slot 5 and skip 0. Ordinals are zero-based. Slashes within an endpoint retain repeated clocks. These are clock matches, not assertions of a specific delivered frame. Snapshot reads can straddle updates. For example Drive-G's lap 95 clock matches 4306 while the Engineer fuel value matches 4294 in that window. Avoid using RE.Fuel as the Driver learning anchor.

| ID | Clock matches for 95 through 100 | 96 L | 97 L | 99 L | Final stable L/lap | RE.PitLap |
| --- | --- | --- | --- | --- | --- | --- |
| Drive-A | 4308 · 10006 · 15686 · 21242/21243 · 26767 · 32248 | 3.037445 | 3.111778 | 3.174889 | 3.108037 | 121/121/121/122/–/121 |
| Drive-F | 4306 · 10002 · 15685 · 21221/21222 · 26786 · 32257 | 3.035881 | 3.114082 | 3.205276 | 3.118413 | 121/121/121/122/122/121 |
| Drive-G | 4306 · 9999 · 15685 · 21223 · 26770 · 32275 | 3.033592 | 3.116371 | 3.192368 | 3.114110 | 121/121/121/122/122/121 |
| Off-A | 4311 · 10007 · 15688 · 21239/21240 · 26762 · 32273 | 3.035873 | 3.112534 | 3.173363 | 3.107257 | –/–/–/–/–/– |
| Off-F | 4313 · 10004 · 15716 · 21242/21243 · 26779 · 32249 | 3.032005 | 3.136078 | 3.183998 | 3.117360 | –/–/–/–/–/– |
| Off-G | 4291 · 10001 · 15685 · 21239/21240 · 26791/26792 · 32247 | 3.044456 | 3.114845 | 3.195389 | 3.118230 | –/–/–/–/–/– |

### Shift and host sampling

| ID | Debug rows | 7790 RPM target | Cue active | Trigger samples | Peak private bytes | Peak working bytes |
| --- | --- | --- | --- | --- | --- | --- |
| Drive-A | 4364 | 3582 | 3238 | 31 | 502652928 | 585465856 |
| Drive-F | 4661 | 3821 | 3448 | 24 | 569221120 | 649580544 |
| Drive-G | 4636 | 3793 | 3413 | 24 | 498896896 | 579624960 |
| Off-A | 4438 | 3653 | 3303 | 33 | 494366720 | 574107648 |
| Off-F | 4381 | 3600 | 3256 | 22 | 510267392 | 587739136 |
| Off-G | 4694 | 3849 | 3470 | 22 | 520183808 | 599474176 |

Guard peaks are sampled over both journals. Shift counters are sampled flags, not counts of audible cues. Do not expect the same number of debug samples across processes.

### Disposition

- All six extracts qualify, six observations each, zero at or after the boundary. Both guards returned to Live with exit=True, empty stderr. No restart. The 60 protected files and both Snapshot roots compared identical to their pre-run state after each restoration.
- All six rejected the first pace result (95, 0 s) and its fuel. Pace accepted 96–100 at 98.009, 98.339, 98.639, 96.574 and 95.799 s. Fuel accepted only 96, 97 and 99. The shared fuel<=0 exclusions on 98 and 100 coincide with recorded discontinuities at 17282 (301.7388 s, 1.1333 s step) and 29000 (505.5043 s, 1.4333 s step). Do not infer zero fuel aboard. At 24246 (422.3028 s) the indexed lap, camera and fuel drop to zero. Drive-G and all three Off runs logged paired host errors for missing wear and one skipped packet, then recovered. Drive-A and Drive-F did not log the pair.
- **18/18** accepted lap values match their own clock-indexed gauge differences within 1e−10 L. Each final stable value agrees with the mean of its own three accepted laps. The full spread is 0.011156 L/lap at displayed precision. This supports the numeric calculation across the delivered inputs, with different sampling. It does not establish equality of per-frame outputs.
- Locked profile throughout. The after-state profiles matched across all six, including the inherited changes from 5 to 3 dry fuel samples and 6 to 5 dry pace samples. These metadata writes occur separately from the value lock in the shared LalaLaunch.cs assignments (around 5162 and 5204). The stored learned values did not change. Post-run global settings matched except for EngineerTracking between groups. No additional differences in protected data beyond the generated trace, profile backup and test settings. All isolated or restored.
- At all 36 crossings Pit.Command.Active was false, LastAction empty, LaunchModeActive false and ShiftAssist.State NoData. The separate Shift trace demonstrates live targets, cues and triggers. LearnEnabled and UrgentPlayed remained zero. No audio or active launch test. No evidence of an Engineer command. No real driver-command path exercised.
- Off retained valid Driving identity with Offline storage and withdrawn Engineer operational fuel/pit estimates. Drive-F/G had matching pit laps. **Main-only sample to retain** at 19:55:05.525 Drive-A lap 99 (clock at 26767), valid Driving, Replay storage and Current rank, but blank RE fuel, burn, reserve, reach, pit lap, target and mode. Recovered by 100. A single crossing cannot determine duration, cause or presented pixels.
- Accept the **opening** Drive-A/F/G and Off-A/F/G comparisons for these observations. Keep the remaining handover, command/assistance coverage, finish, full parity and endurance criteria separate. See [earlier evidence](002E.md). No transfer of diagnostic acceptance or shared stop-count workaround.

### Review and continuation · #956

1. Compilation evidence reused from [002D](002D.md). No new production builds.
2. Automated logic passed 2/43/43 assertions on A/F/G respectively. Retain the previous single-offer failures on all three under #919.
3. Static and integration checks confirmed unchanged production sources, accepted guard files, matching release packages, numeric endpoint comparisons and independent extraction. Driver parity has the scope above.
4. Manual runtime added the six licensed comparisons. The original Plan-F result stands, including its interrupted service. No qualified back-to-back advances under licensed playback yet. **HOLD**.

Keep manual observer attestation separate from measurement. Review a new recording with a positive SubSessionID from the start of one race. Check every clock and fuel transition through both visits, the actual CORE 022 completions, one lock increase per visit, partial reversal and stale trial rejection independently on each candidate. Do not substitute the shared Summary index for observed Engineer visits. Retain connected crew, physical navigation and traffic, full Driver parity, persistence and sustained running gates.

Rollback from a stopped host uses the verified [A release pair](002D.md), after protecting affected data. Check the two SHA-256 values and match all 12 installed files against the A package. Keep historical attempts intact. No release or production approval.

RETURN TO: Lala Dev Control Centre
