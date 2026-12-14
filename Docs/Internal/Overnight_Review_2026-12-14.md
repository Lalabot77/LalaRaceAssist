# Lala Race Assist runtime review · 14 December 2026

## Executive summary

**The source and reset fixes passed replay checks. The planner can still suggest an impossible race distance.** In an isolated 19-lap case it scheduled 9 + 9 laps with one stop. A second case exposed an apparent reversal in the time to the next crossing around timer zero. These affect decisions about how much fuel to take. Resolve both before relying on a marginal fuel plan.

Across three races the grid estimates were **12 / 35 / 15** laps against **12 / 35 / 12** recorded. After wet learning the third forecast fell to 12. At normal speed, pit lane times agreed closely with telemetry. Accelerated replays distorted pit and launch durations. The first finish measurement matched all three races within 0.2 s, but another checkered lap overwrote it at Zandvoort.

Six bounded corrections cover live colour, pending weather sources, stale stop time, decimal readouts, a clipped field and a misleading hint. This review leaves fuel and timing algorithms intact. Next, agree the finish rule and test fuel conservation, isolate the cooldown overwrite and investigate the Daytona marker history, then review the wet pace rule and exit prediction. Defer broader styling until those decisions are stable.

[Replay inventory and repeatable test windows](Replay_Matrix_2026-12-14.md) cover 44 recordings. Six distinct files ran in SimHub. The encrypted review pairs current screens with five isolated proposals. Unencrypted captures and machine configuration are excluded from the repository.

## Acceptance and later evidence

The user accepted the six corrections and approved publication. The [three encrypted PDFs](../Reviews/2026-12-14/) preserve the original review. This Markdown and the [updated matrix](Replay_Matrix_2026-12-14.md) supersede their publication status, replay labels and preliminary Daytona interpretation. Use the [laptop handover](Laptop_Development_Handover.md) for the current workflow. The password is intentionally excluded.

Watkins Glen was an intentional launch and off-track test, including unusual early activity. The dedicated Sebring Dallara F312 F3 recording has seven candidate departures outside pits. Imola was a league race, but the original run used native classes. The available roster only partially matches. Later offline file analysis is separate from the six SimHub runs.

## Scope and baseline

Local Windows, SimHub 9.13.11, plugin 1.1, iRacing telemetry replays. These tests cannot establish behaviour on a connected simulator, physical pedals, wheel or audio hardware. Unencrypted screenshots, extracted samples, original settings, DLLs and raw logs stay local. Screenshot numbers below refer to the local evidence folder.

The clean checkout, fetched `origin/main`, local `main` and `feature/strategy-planner-functional-refinement` already agreed at `7840587`. Reviewed the ten-file change from `0acdd90`, including preset alias precedence, editable Stint Plan, effective source selection and matching documentation. The user confirmed profile-backed LIVE startup, AVG/ECO/MAX retention, transition to live, valid zero delta, MANUAL isolation and preset persistence. Acceptance was already recorded in RepoStatus and the development changelog. No additional promotion was necessary. All new work belongs to `feature/overnight-plugin-review`.

## Test design and evidence

Strategy owns the plan. Fuel Model, detected race and profile values feed FuelCalcs. The view renders the effective labels. The session summary can read the first-stop estimate. The view and validation changes below preserve fuel math, learning, timing, preference values, bindings and exports. Risk areas are partial hydration, a zero delta, a mixed live/profile plan, valid no-stop plans and lost telemetry. Test the actual WPF triggers in SimHub, then compare race observations with recorded frames. Use normal speed for timing and keep accelerated samples separate.

Before playback, verified a matching copy of each of 27 plugin files and Control Mapper settings. Original DLL SHA-256 `E8E7C70539522C803E61FE7B88759B18ABB25B9733AAA54FA4ACD55755A0C1BB`. Baseline run changed CarProfiles only. The final restoration is detailed below.

### First pass on the accepted build

- 01–03. Overview loaded 19 profiles, Monitor Ready, League disabled. Idle LIVE had no identity or usable plan. Daytona 9 December started mid-race, lap 14, three classes. The 24-hour race metadata is real even though only 81m47s is recorded. The profile forecast used 99.555 s, +1.0 s, AVG 3.19 L, 75 L cap, 1.5 L formation and 0.50 contingency laps. The old controls rounded the last two to 2 and 1. It displayed 853 laps, 2722.9 L, 75 L first stint, 36 stops and 1m01s after zero. Do not score this excerpt as a complete 24-hour race.
- 04–06. Position advanced at 1× and 10×. The opening partial lap was rejected (profileBracket, ratio 0.16). Laps 15–19 grew dry samples 1 through 5 and fuel confidence 17, 40, 60, 80, 100%. Lap 23 was rejected while pitting. At 101.039 s, +5.3 s and 3.14 L live AVG, both live annotations and the helper were still neutral. After the pit the effective 3.12 L and the 3.13 L choice readout differed slightly. The live update deadband is relevant here.
- 07. Returning to Live cleared identity, timer, race and tank, restored profile fallbacks and invalidated totals. The stop count became zero but the time estimate remained 85.9 s.

### Retest and dashboard probes

- 08–15. New assembly loaded. Idle, profile AVG and selected profile MAX remained neutral. A live delta turned green while profile pace stayed neutral. Once learned, 101.181 s and +5.4 s showed green suffixes and the MAX helper was green at 3.10 L. ECO switched to 3.05 and AVG back to 3.10 L. 36–37. From a populated 85.0 s stop, Live returned to zero stops, “No stops”, zero totals and neutral fallback. Repeated after Imola.
- Local rolling Property Snapshot at 2 Hz, 16 samples around 00:44:46–54. Nearest traffic ahead was index 11, GTP. Opp.Ahead1 was 35, LMP2, class P8. Both H2H ahead selections pointed to 35, P8. Front and rear targets were valid. League was off. Vehicle class and long name were LMP2 and Dallara P217. Player, session best and profile best LapRef were valid. Gear 6→5→4→3→2 corresponded to effective targets 0, 7400, 7119, 7108, 7400. Delay RPM at beep was 7402. Stable burn source was Live. Debrief delta was 16.957 s. No conclusion about audio or physical hardware.
- Daytona normal speed, shots 19–25. Raw pit road from 914.79 to 1009.60 s, about 60.95 s under 0.5 m/s. Fuel rose from 2.16 to 74.99 L without repairs. Plugin measured lane 94.81, stopped 60.62, direct travel 34.19 s, 72.84 L in 39.18 s and four tyres. Box +0.6 s. Strategy +17.0 s against 85.7 s predicted and 102.7 actual. Class exit forecast P9 vs P6. Loss candidate 42.06 s blocked by locked 25.26 s. At 10× lane/stop/direct were 9.47/6.08/3.38 s, box −45.2 s and loss candidate 96.60 s. These wall-clock values are unsuitable for learning. Back up unlocked profiles before accelerated testing.
- Imola normal speed, 54–57. Lap 23 entry 0.5 km/h under limit, 17.4 m below-limit margin. 44.48 s lane, 17.07 stopped, 27.42 direct. Raw 1 s samples indicate roughly 43–44 s pit road. Refuel 44 L in 16 s, no tyres or repairs, box −0.5 s. Final debrief followed on the next lap at 09:21:05. Actual loss 41.8 s against pit-in 60.6 s, displayed −18.9 s with internal precision. Candidate 24.72 s blocked by locked 41.48 s. Class exit P23 vs P3. The cached loss and missing live leader gap merit a predictor trace. The pre-race model's 79.5 s includes tyre time and a different service assumption.

## Numerical results

Each row is a full-race estimate with the selected AVG basis at that instant. Delta is seconds slower than the leader. A positive delta shortens the leader reference, e.g. 93.420 − 0.858 = 92.562 s. No sign inversion observed. Grid uses profiles. Learned values use the effective field, which can differ from a choice preview inside the 0.02 L deadband. Formation allowance was 1.5 L. Stored extra laps were 0.50 for Caterham, 1.16 for McLaren. Caps were 55, 77 and 110 L respectively. The earlier integer slider readouts obscured these distinctions. The examples are recorded scenarios, not shipped defaults.

| Circuit and stage (shot) | Clock min | Lap s | Delta s | L/lap | Total / first L | Stint laps | Stops | After zero s |
|---|---:|---:|---:|---:|---:|---|---:|---:|
| Zandvoort grid 38–39 | 20 | 103.276 | 1.0 | 1.11 | 15.1 / 15.1 | 12 | 0 | 75 |
| Learned 44 | 20 | 104.270 | 1.2 | 1.11 | 15.0 / 15.0 | 12 | 0 | 66 |
| Late 46 | 20 | 103.374 | 0.0 | 1.11 | 14.9 / 14.9 | 12 | 0 | 62 |
| Imola grid 48–50 | 60 | 102.167 | 1.0 | 3.23 | 118.1 / 77 | 23 + 12 | 1 | 97 |
| Learned 53 | 60 | 102.456 | 0.0 | 3.25 | 117.4 / 77 | 23 + 12 | 1 | 52 |
| Late 58 | 60 | 102.872 | 0.3 | 3.23 | 116.6 / 77 | 23 + 11 | 1 | 47 |
| Algarve grid 61 | 25 | 103.800 | 1.0 | 3.06 | 49.7 / 49.7 | 15 | 0 | 61 |
| Wet change 67 | 25 | 93.420 profile | 0.9 | 3.29 carried | 58.6 / 58.6 | 16 | 0 | 19 |
| Wet learned 71 | 25 | 123.547 | 0.0 | 2.88 | 39.8 / 39.8 | 12 | 0 | 17 |
| At zero 73 | 25 | 127.489 | 0.1 | 2.80 | 37.7 / 37.7 | 12 | 0 | 98 |

### Recorded outcomes

Read indexed records independently, decompress sampled telemetry and compare session clock plus remaining time with the first completed player lap after the flag. Use the last positive race countdown before it reaches zero. Reject the cooldown clock and any subsequent crossing. Samples at 1 s intervals reproduce the first driver latch to within about a second. Race duration below starts at the scheduled clock start. Grid fuel is the pre-start maximum. Green uses the first sampled active frame with positive time remaining. Burn = starting fuel + observed service gain − finish fuel. A running engine during service introduces a small uncertainty.

| Circuit | Laps | Clock to line s | After zero, sampled / plugin s | Grid / green L | Stops and add L | Finish L | Burn from grid / green L |
|---|---:|---:|---:|---:|---|---:|---:|
| Zandvoort | 12 | 1244 | 44.4 / 44.2 | 15.50 / 15.42 | 0 | 2.10 | 13.40 / 13.32 |
| Imola | 35 | 3639 | 39.5 / 39.5 | 77.00 / 75.81 | 1 × 44 | 5.86 | 115.14 / 113.95 |
| Algarve | 12 | 1550 | 49.9 / 50.0 | 66.00 / 62.95 | 1 × 27 | 55.30 | 37.70 / 34.65 |

- Zandvoort had minimal pre-green consumption. Grid plan less 1.5 L formation and about 0.56 L reserve gives 13.04 L, within 0.3 L of the green burn. A valid zero delta stayed live. The simulator's 0.10 L/lap saving at 250 ms/lap showed zero stops saved and +2.902 s. The last stint read 20 minutes alongside +62 s after zero. The two durations have different definitions.
- Imola's grid add was 41.1 L. Removing formation and 1.16 × 3.23 L reserve gives approximately 112.85 L against 113.95 consumed. The car took fuel on the lap 23 cycle. A fuel-only stop and changing pace matter at this boundary. Early plans matched 35, late plan missed one. Do not pin the whole difference on rounding.
- Algarve changed compound at recording second 537. Wetness rose from 1 through 6. The dry estimate could not anticipate changing conditions, the driver’s initial 66 L or an elective tyre stop with 27 L added. The final wet total matching grid consumption is coincidental. At the wet change there was no stored wet lap, and applying the 90% fuel factor to dry pace made the projected lap **faster**. Once learned, the stored wet lap was 127.489 s and burn 2.800 L. Restart read that new profile pace correctly.

### Wet routing and service

Algarve ran at 17× into the opening laps, 1× from before entry to beyond exit and 19× to the flag. Wet request preceded the compound switch. Entry was +0.3 km/h inside the displayed 1 km/h margin. Lane 54.15 s, box 22.24 s and direct travel 31.91 s agree with the sampled road interval 512–566 s. Refuel 27 L over 9.8 s, four tyres, no repair evidence. A 22.6 s tyre candidate was suppressed by the lock. Box −11.5 s and strategy +47.5 s include assumptions about service overlap and the exceptionally slow wet out lap. A blocked 83.23 s loss candidate versus 26.00 s stored illustrates the risk of learning during a weather change. Exit rank was unavailable.

The first accepted dry burn was 3.294 L. The pit laps 3 and 4 and warm-up lap 5 did not enter the wet window. Lap 6 supplied 3.100 L at 17% fuel confidence. Wet sample counts then went 2, 3, 4, 5 with 36%, 54%, 72%, 90% while the dry count stayed at one. The dry burn shown as green wet before lap 6 was a provenance error. Retest shots 84–88 used accelerated playback for labels only. One dry observation was now 2.898 L. Its carry showed neutral “Fallback live avg (wet pending)” until a matching wet observation turned the helper green at 2.64 L. Individual accelerated lap burns vary with sample timing. Use 1× for a learning accuracy gate.

## Standing starts and rejoin

- Shots 89–92. Standing Start Settings exposes profile launch parameters, result dwell, summary and trace paths. The selected trace controls the summary, raw telemetry and two plots. Refresh File List selects the latest. The selected historical car can differ from the active profile above it. Make the distinction explicit. Never use a replay preview graphic as plugin evidence.
- Zandvoort 1×. At 00:45:59 Idle → AutoPrimed → InProgress, 00:46:07.483 Logging, 11.667 Completed, 16.671 Idle. Trace showed 7821 RPM, 73% throttle, 45% target bite, reaction 535 ms, clutch release 974 ms and 0–100 in 4112 ms. The accelerated loop reported 40/64/297 ms at the same launch RPM.
- The dedicated 29 May file sits at the bottom with 0:00. Recorded timestamps continually restarted on frame zero. Ignore record timestamps advanced through 31,244 frames at nominal 1×. Car and track resolved to Porsche 911 GT3 Cup (992), Watkins Glen Classic. The first grid showed first gear, ~8733 RPM and clutch channel 0 at frame 1500, then ~7020 RPM and 1 at 1800. The two starts exercised the same five transitions, both returning to Idle after five seconds. Shots 93–98. First summary 8762 RPM, reaction 589 ms, clutch 579 ms, 0–100 5910 ms and wheelspin true. Second 8710 RPM, 416/2489/3987 ms and wheelspin false. These are software results with synthetic playback cadence. Physical travel and response are unverified.

- Fully stopping playback and reloading the dedicated file repeated both sequences. The host reverted to recorded timing on load. A second switch to alternate timing was required. The 141 sampled columns on reload included LaunchStateCode 3/4/5/0 (InProgress/Logging/Completed/Idle), LaunchModeActive toggling, bite target 45, last launch RPM 8762 then 8710, RPM at clutch release 5799 then 4480. Short AutoPrimed was visible in the log. Reload clutch times ~605 and ~2302 ms illustrate timing uncertainty.
- 156 earlier snapshots after seeking to frame ~15957 captured OffTrackHighSpeed, StoppedOnTrack, OffTrackLowSpeed, clear, caution, warning and danger levels. Warning text included “OFF TRACK - CHECK TRAFFIC” and “STOPPED ON TRACK - HAZARD!”. The reload also captured WrongWay, Spin, InPit and RaceStart and appropriate wrong-way/spin text. This establishes transitions, without certifying alert latency or real traffic distances.
- Keyboard navigation activated ManualPrimed while disconnected at 09:42:36 and a second press logged Cancelled → Idle at 09:42:53. Focus moved as well.

## Defect register

Severity reflects potential impact on a decision. Open items have no production fix in this branch.

| Priority and status | Reproduce and expected result | Observation and cause | Next step |
|---|---|---|---|
| High · FAIL · stint feasibility | Lap-limited, 19 laps, 30 L, 3.1 L/lap, zero extra fuel. Sum should be 19 with no stint over nine whole laps. | 58.9 L, one stop, 9 + 9. Aggregate capacity permits the fuel but stranded residue prevents a tenth lap. Two stops are needed. At 21 laps, 9 + 9 + 3 covers the distance yet 30 + 27.9 + 9.3 = 67.2 L against 65.1 required. | In FuelCalcs.CalculateSingleStrategy review stop feasibility and residual fuel after each stint. Add conservation assertions and use the same rules for both simulator plans. |
| High · FAIL against next-line interpretation | Time limit, driver and leader 100 s, delta 0, no stops, 3 L/lap. At 1199.4 and 1200.6 s the next crossing is 0.6 and 99.4 s away. | ComputeDriveTimeAfterZero reports 99.4 and 0.6 s respectively. Both summaries say 12 laps. 35.982 and 36.018 L cover fractional clock distance, versus 36 and 39 L through the line. Exact 1200 s returned 36 L and zero extra. | Agree exact-boundary semantics, leader and lapped-driver rules, pit delays and how much of the final lap fuel must cover. Make one consistent projection before changing downstream consumers. |
| High · FAIL · cooldown | Let Zandvoort run beyond lap 12. Keep the first driver finish. | 00:47:44 driver +44.2 s. 00:47:52 driver +156.0 s for the same timer origin. The lap-completed plus checkered branch writes the timestamp and calls the session summary again. | Test a once-per-session latch including replay rewind. SessionSummaryRuntime guards already emitted rows. Check reset boundaries and other consumers before inferring persistence effects. |
| Medium · FAIL · diagnostic timing | Compare After0Result against first driver latch on each race. | Early driver equalled leader at 38.0, 29.1 and 42.1 s. Later driver values were 44.2, 39.5 and 50.0 s. Current session time substitutes before the driver crosses. | Publish an unknown or provisional diagnostic until the driver event. Check dashboard semantics separately. |
| Investigation · UNCERTAIN · Daytona entry | December run at 1×. Expect one approach and exit from guidance. | At 00:41:20.917 END, then about 23 ms later 5686.6 m against ~5687.3 m, −3.9 km/h and +10.52 s POOR. The 2025 and 2026 raw entry edges differ by about 43 m. No implementation cause established. | Check the [marker comparison](Replay_Matrix_2026-12-14.md#daytona-marker-investigation) and reproduce with contemporary entry, exit and profile data before proposing changes. |
| High · PARTIAL · wet pace | Algarve, switch to wets without a wet lap. Expect a credible estimate or clear uncertainty. | Shot 67, 103.8 × 0.90 = 93.42 s, 16 laps. First clean wet lap 131.895 s. Applying a consumption multiplier to seconds makes a lower factor faster. | Review the documented fallback with the owner. Consider separate pace and burn assumptions. Keep the source fix independent. |
| Medium · UNCERTAIN · exit rank | Follow Imola lap 23 at 1×. Compare predicted and actual class exit on the same basis. | P23 against P3, Daytona P9 against P6. Service mismatch, a locked historical loss and gap availability complicate attribution. | Capture class roster, reference gaps, predicted service and timestamps before changing the model. |
| Medium · PARTIAL · first lap | Watch Zandvoort at green. A missing timer should not imply final lap. | Last-lap indication true around 00:46:07.983 with −1 remaining, false at 09.616 with 1197.3 s. The state 4 end-phase path accepts a nonpositive value without the completed-lap check used elsewhere. | Trace raw validity and phase together at 1× before changing this shared signal. |
| Medium · PARTIAL · logging | Loop the transition recording. Expect isolated change messages. | Repeated finish resets and validation at frame cadence, counts below. A repeated request does not establish a disk write. | Count write completions and log only changed reasons after profiling. |
| Low · observed · idle | Return to LIVE with no identity. Expect a waiting indication. | Input validation says “Estimated Lap Time must be between 20s and 900s” even without a session (83). | Distinguish waiting for telemetry from invalid manual input. |
| Low · observed · bindings | Inspect mixed press modes at current width. Expect the full type. | The host editor shortens the type to ShortAndL… (99–104). Keyboard navigation also primed a launch with the test mapping. | Reserve space and review keyboard conflicts without modifying assignments. |

### Corrections in the review branch

| Severity · result | Reproduce and expectation | Cause and bounded fix | Evidence and risk |
|---|---|---|---|
| Low · PASS | Learn pace, delta and fuel independently. Only live sources should be green. | Entire labels used neutral text. A local converter splits the final live suffix and recognises an effective Live prefix for fuel. | 05 vs 12–15, 46 and 88. Numeric text, zero and profile fallback preserved. Test source strings when changing labels. |
| Medium · PASS | Enter wet conditions without a wet average. Do not claim a wet sample yet. | The generic live AVG inherited a condition label. Mark it neutral and pending while preserving the value and live ownership for reset and deadband. | 67 vs 86–88 plus both directions in the harness. A carried value still participates in the estimate. |
| Medium · PASS | Stop a valid race replay. The previous stop cost should disappear. | Both invalid exits skipped clearing seconds and notifying the dependent flag. Clear seconds and notify with the count. | 07 vs 36–37, 83 and isolated validation. A session summary reading an invalid plan now gets zero seconds. |
| Low · PASS | Open a plan with fractional allowances. Show effective inputs. | Integer slider formatting hid precision. Display up to two decimals on formation, both contingencies, lane loss and tyre time. | 84 shows 1.5, 1.16 and 22.6 with unchanged 49.7 L. 105 shows 0.5 and 15.07. Steps and stored numbers unchanged. |
| Low · PASS | View a long learned Tyre Time. Keep the editor readable. | A fixed 42-unit column clipped the value. Let it size between 42 and 160. | 79 shows 57.0000000006366. Precision and focus-loss update retained. Review extreme DPI and rounding separately. |
| Low · PASS | Change the fuel readiness threshold. Hint should follow the setting. | Static 20% copy contradicted the configurable value. Refer to the chosen threshold. | 31 vs 82. The 0–100 range, default 30 and rounding remain intact. |

## Runtime and subsystem map

The plugin receives host updates in LalaLaunch. Session identity and telemetry validity gate downstream state. Each subsystem owns its calculations. Profiles provide persisted seeds and locks. FuelCalcs consumes live and saved inputs for planning. Dashboard properties, messages, WPF views, logs and snapshots expose different slices of the state. The tests below compare those outputs with the [ownership map](../Subsystems/README.md) and sampled replay data.

| Area | Recording / exercise | Result and remaining gap |
|---|---|---|
| Session identity and resets | Caterham 101106, switch sessions and loop. Stop Daytona and Imola. | PARTIAL. Planner invalidates and rehydrates. Start sentinel and cooldown findings above. |
| Strategy, pace and projections | Three complete race comparisons, Daytona, isolated calculations | FAIL on specific boundaries. Source selection, zero delta, valid no-stop and one-stop controls passed. No complete multi-stop race verified. |
| Fuel Model and guidance | Daytona rejects, confidence, Algarve compound change | PARTIAL. Separate windows observed. No independent check of every guidance mode or real telemetry gap. |
| Profiles and PB | Dallara, McLaren, blank profile, restart and LapRef | PASS for selection, editing and restart. Wet learning persisted. Sector PB update and conflicting simultaneous edits untested. |
| Pit Entry Assist and markers | Daytona, Imola and Algarve approach, speed and line | PARTIAL. Entry margins visible, possible wrap. No marker edits or physical limiter test. |
| Pit timing, loss and debrief | Three 1× service windows and delayed results | PARTIAL. Lane, box, travel, tyres, fuel, strategy delta and locked writes observed. No unlocked drive-through learning proof, nonzero repair or definitive cross-session debrief clear. |
| Pit commands and fuel control | Binding review and passive service telemetry | NOT TESTED for dispatch, auto-fuel interaction and command acknowledgement. No commands sent. |
| CarSA and Opponents | Daytona snapshot, physical vs class order | PASS for sampled distinction. No missing-roster recovery test. |
| H2H and LapRef | Daytona near and class targets, references | PARTIAL. Expected class opponent and valid references sampled. No full battle or PB promotion. |
| League classes | Disabled state, native multiclass | NOT TESTED for enabled ranking, overlays and class finish. |
| Standing Start Assist | Caterham 1× and Watkins Glen twice | PASS for software transitions, trace selection and reset. Alternate clock limits timing claims. |
| Shift Assist | Dallara downshifts, profile settings | PARTIAL. Target and beep RPM values present. No sound, latency or threshold calibration test. |
| Rejoin Assist | Watkins Glen seek and reload | PARTIAL. Warning levels and reasons change. Physical hazard timing unverified. |
| Dashboard integration and messages | Overview, snapshot properties, warning text, ten custom slots | PARTIAL. No package update, dashboard rendering, message dispatch or arbitration test. |
| Settings, bindings and monitor | Idle, restart, keyboard and picker | PARTIAL. Representative persistence and cancellation passed. Device conflicts and monitor fault injection untested. |
| Diagnostics and traces | Rolling captures, launch traces, logs, accelerated soak | PARTIAL. Usable data and no reported binding errors. Repetition needs attention. |

### Session controls

Shots 105–108 follow Caterham practice from wet to dry. At 1.08 L and +0.5 s live, profile pace remained neutral. With no usable definition the plan cleared. In Lone Qualifying the session banner showed 5:18 while the future race supplied 20 minutes, 12 laps and 15.1 L with profile 1.11 and neutral +1. The log identified the current 20-minute race at 09:45:10.488 and practice again at 09:45:11.785. The short race transition is log evidence only. Playback continued automatically at 24× during an interruption, looping 41 times before host exit at 10:37:06. Count this as one repeated recording, with no continuous visual observation.

## Interface review

The five studies are proposals only. Before redesigning any tab, inventory each control and capability, map it to the proposed location and test its behaviour. Standing Start must retain settings, all saved data, file selection and loading, complete telemetry, graph interactions, comparisons and existing analysis workflows. The study does not yet show a route to all of these.

Screen numbers refer to the 108 private captures. The linked PNGs are static WPF studies rendered separately at 1200 × 790. Sample labels, actions and values illustrate layout. The Standing Start chart uses the normal-speed Caterham trace. No prototype resources enter the plugin build.

1. [Overview study](../Images/OvernightReview/Overview.png) · 01, 08, 78. Put session, connection, monitor and the next useful action before links and packages. Idle showed 19 profiles, Monitor Ready, League disabled and unavailable identity. After creating a test profile the count was 20. Distinguish installed 1.1 from latest 1.0 marked up to date, and replace the logo placeholder.
2. [Settings study](../Images/OvernightReview/Settings.png) · 29–35, 77, 81–82. Group all six expanders by consequence, expose dependencies and keep advanced diagnostics collapsed. Reviewed monitor, automatic screens, reserve, plan guard and repair preferences. Brightness 85 → 86 survived restart and returned to 85. Friends integration lacked iOverlay. Debug snapshot controls enabled as expected and were disabled after capture. Checked clamping statically, without injecting malformed configuration.
3. [Profiles study](../Images/OvernightReview/Profiles.png) · 16–18, 26–28, 74–80. Keep car and track visible above Settings, Tracks, Launch and Gear Shift. Dallara auto-selected the expected tank and locked rate. Daytona to Default cleared unavailable cells. Dry locks and empty wet values were distinguishable. Show units and lock scope beside each value.
4. [Bindings study](../Images/OvernightReview/Bindings.png) · 99–104. Preserve the host editor. Give press type and conflicts space. General, Standing, Pit and Custom Messages were accessible. All 28 distinct static editor names in DashesTabView matched literal AddAction registrations among 104. Fifteen lacked a direct tooltip. Dynamic messages are separate. Registration count alone cannot identify missing UI actions.
5. [Standing Start study](../Images/OvernightReview/StandingStart.png) · 89–98. Separate the current profile from the selected historical launch. Prioritise timing, RPM, clutch and chart scales, with raw rows and paths available below.
6. For secondary windows, start with the preset, copy-profile and assignment dialogs. Reuse explicit keyed resources at UserControl or dialog scope for navy panels, teal borders, cyan icons, type, spacing and blue actions. Reserve green for effective live status and retain text cues. Keep host controls and validation templates. Test narrow windows, keyboard focus, disabled states, 125% and 150% scaling before sharing a dictionary. Avoid application-wide implicit styles.

**Save behaviour.** New Profile inherited the default setup and Daytona and Default track keys, with empty tank and statistics. Saving throttle 80 → 81 wrote 81. Setting 82 and switching away without saving showed Dallara 80 and New Profile 82 on return. Disk still held 81. Normal shutdown persisted 82, confirmed after restart. Default and Dallara stayed at 80. Switching profiles is not a discard operation. Make pending edits and shutdown persistence explicit.

**Binding safety.** Opened Pick a control for an unassigned action. Short/long options were visible. Save was disabled pending input. Checked input-device availability. Cancel left the configuration intact. Inspected Change, Clear and Add affordances. No new assignment, removal, persistence round-trip, global conflict scan or hardware actuation was attempted.

## Performance and diagnostics

- Five-second process samples on 20 logical CPUs gave about 1.67 cores at 1× and 1.87 cores at 10×. Working set changed 347.3 → 342.4 MiB and 361.2 → 357.3 MiB respectively. These include the whole host. Short samples cannot rule out leaks or attribute cost to a subsystem.
- Earlier review log had three errors, one host file access conflict while a sampler was open and two idle DirectInput device-loss entries. Closing the reader allowed replay. Seven warnings comprised four debug, two pace-car and one roster message. No BindingExpression entries. Counted 163 live-cap messages, 36 persist requests and 21 decisions. Verify actual disk writes separately.
- Final log recorded zero errors and zero BindingExpression entries. Of 217 warnings, 213 concerned snapshot capture with SoftDebug off, three roster or pace-car handling and one missing marker. There were 3,688 finish timing reset messages, often ~50 ms apart, 2,388 validation failures including same-time repeats and 452 live-cap messages about 8.2 s apart. Host summary reported 227,211 DataUpdate calls averaging 1.355 ms across mixed use. Profile repeated validation and logging before touching telemetry cadence. No attributable fatal plugin exception observed.

## Repository and verification

The review started from `7840587549320a3abaca7dea97f4a935354f2456`. The initial publication block was resolved by explicit approval. The encrypted reports were committed separately at `f5dcfc8`. The following paths describe the original development work.

- Production files are FuelCalcs.cs, FuelCalculatorView.xaml and its code-behind, GlobalSettingsView.xaml and ProfilesManagerView.xaml.
- Documentation covers Project_Index, RepoStatus, Development_Changelog, Plugin_UI_Tooltips, Strategy_System, Profiles and Fuel_Planner_Tab. New material comprises this report, Replay_Matrix_2026-12-14 and five PNGs under Docs/Images/OvernightReview. Both user-facing and internal. No release notes or new dashboard properties.
- Developer tools are [Test-Strategy.ps1](../../Tools/Test-Strategy.ps1) and [StrategyRegression.cs](../../Tools/StrategyRegression.cs), outside the solution.

| Level | Result | Scope |
|---|---|---|
| Compilation | PASS | Visual Studio 2022 Community MSBuild 17.14.60, LaunchPlugin.sln Release / Any CPU Rebuild, both builds 0 errors and 0 warnings. Project targets x86, .NET Framework 4.8, C# 7.3. |
| Automated logic | PASS for 91 assertions | Real Release assembly in an x86 console process. Four additional observations print separately and remain open. |
| Static and integration | PASS | XAML parsed, diff whitespace checked, source and binding references reviewed, build and deployed SHA-256 matched. Property Snapshot list reviewed, group ownership unchanged. |
| Manual SimHub | PARTIAL overall | Both builds loaded in 9.13.11. Three full race comparisons and Daytona used the first repair build. The final build covered Algarve source and precision retests, restart, launches, rejoin, bindings and session changes. No connected iRacing or hardware run. |

The harness redirects preset storage to a unique temporary folder and checks bare and wrapped JSON with canonical and legacy fields in different orders. A console-only configuration suppresses an initial missing log4net configuration error. Inert model instances and private field fixtures avoid SimHub startup. Checks include selection and fallback, zero delta, wet and dry labels, validation, reset, capacity, stints and simulator controls. Private names can drift. Run after each Release build. Add assertions for complete stint distance, fuel carried vs added, exact and adjacent timer crossings and repeat finish events once intended semantics are agreed. Retain replay tests for WPF, clocks and persistence.

### Installation and restoration

The original DLL was copied to `LaunchPlugin-20261214-003651.dll` and verified before replacement. First repair build SHA-256 `7B7A7A06A9DACB1F4B4ED0CF09FFBB8C6D43809E9BF1A016EAC7D4FE8AAE1CAE` was preserved as `LaunchPlugin-20261214-093103.dll`. Final `bin\Release\LaunchPlugin.dll` and installed `LaunchPlugin.dll` are version 1.1.0.0, SHA-256 `600BFB8E62304405F3001443C2E2C35E3AB2BA0F8BB9359CCBCB2CE2FF6F6032`. Creation and initialisation logged at 09:31:09. The final build remains installed and SimHub is closed as found.

Private evidence is under `bin\overnight-20261214`. With SimHub closed, restored changed profile, global settings, native class catalogue and backup, and marker files. All 27 plugin files matched the baseline manifest, with no extra files. Control Mapper and the restored rolling snapshot matched their backups. Preserved six launch and three session traces in post-run storage. Removed six appended launch rows and one summary row from active histories after saving copies. Verified the retained byte prefixes (775 and 26,103 bytes) and pre-test timestamps. These two CSVs had no independent pre-test hash. Host diagnostic logs remain. No replay or dashboard edits.

## Second Windows computer

1. Use Visual Studio 2022 with .NET desktop tools and the .NET Framework 4.8 developer pack. Install compatible SimHub locally. Use that machine's own profiles and replay library. Keep the private review off public repositories.
2. Update from GitHub main using the [laptop checklist](Laptop_Development_Handover.md). Do not apply the original offline patch on top of the accepted changes.
3. Run the following in PowerShell from the repository root. The path supplies local assembly references. Change it for a custom install.

```powershell
$env:SIMHUB_INSTALL_PATH = 'C:\Program Files (x86)\SimHub'
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$build = & $vswhere -all -products '*' -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1
if (!$build) { throw 'Visual Studio MSBuild required' }
& $build LaunchPlugin.sln /t:Rebuild /p:Configuration=Release '/p:Platform=Any CPU' /v:minimal /clp:Summary
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
& .\Tools\Test-Strategy.ps1 -SimHub $env:SIMHUB_INSTALL_PATH
Get-FileHash .\bin\Release\LaunchPlugin.dll
```

4. Follow the [replay procedure](SimHub_Replay_Testing.md). Close SimHub before deployment, preserve that computer's DLL, configuration and history, compare the installed hash with its local build and verify startup. Start with Zandvoort, Imola and Algarve. Record first crossings separately from cooldown. Keep service and launch clocks at 1×. Close the host before restoring temporary data.
