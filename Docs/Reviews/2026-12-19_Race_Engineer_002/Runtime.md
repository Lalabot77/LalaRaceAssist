## SimHub runtime · RE002

Original licensed SimHub 9.13.11 on LALA-MSI-LAPTOP. Release binaries from [the build table](README.md) verified by installed SHA-256 before launch and after shutdown. A and F used the same 12 matching installed files. Plugin Loaded, 15 profiles and Monitor ready. Cold settings seeds differ only in EngineerTracking for paired controls. Engineer automatic pit page off, Shift replay mute on, verbose off. All Property Snapshot groups, requested 2 Hz frequency. Use private capture names below beneath the run directory. Do not distribute source recordings, profile contents or named renderers.

### Driver controls · 20260117_152731 · session 2

Recorded timestamps, continuous 1× from start. Player and camera 5, driving during the opening. Offset bounds below are first and last uniquely matched snapshots, not transport start and stop. Join the source clock to Car.Debug.SessionTimeSec rounded to six decimal places, excluding duplicate or missing keys. No interpolation. Opening files each contain 2,359 distinct property rows. Times in UTC on 19 December 2026.

|Scenario and private reference|First wall sample|Columns / unique matches|Matched frames|Offsets in seconds|Median / max interval in seconds|Final three-lap L/lap|
|---|---|---:|---|---|---|---:|
|Drive-A · DriveA-open.csv|20:18:08.095|578 / 515|55–23596|0.9684–411.0848|0.699 / 1.752|3.088191|
|Off-A · Off-A/capture.csv|21:06:05.169|601 / 517|57–23657|1.0014–412.1024|0.6705 / 1.610|3.082776|
|Off-F · Off-F/capture.csv|21:15:24.743|600 / 525|56–23758|0.9859–413.8021|0.682 / 1.654|3.084966|
|Drive-F · DriveF-open.csv|21:24:16.964|585 / 511|48–23721|0.8520–413.1853|0.700 / 1.560|3.080462|

The opening required more than 360 s for three eligible laps. All four reached three, stable projection 98.2 s, pit pace 98.174 s and Shift delay counts 5 each in gears 2–6. No sampled active pit command, launch state other than 0 or issued Shift audio. Muting was intentional. Logged pace and fuel rejected the first incomplete lap. Off withheld Engineer operations while retaining role. Launch activation, real audio, physical input, multisession writer ownership and actual native transport remain unproved.

Pairwise common frames were 27 on A on/off, 27 on A/F on, 27 on A/F off and 18 on F on/off. Of 17 selected properties, agreement covered burn sample count, stable projection, three LapRef times, pit average pace, active and last raw pit command, pit entry assist, launch state, Shift audio issued, target RPM, effective target, gear stack and learned gear. LastLap fuel and Avg3 differed at 7, 10, 7 and 8 common samples respectively. Preserve the difference.

The driver code subtracts the observed quantity from the previous lap anchor. Compare native single-precision fuel values around the four raw lap edges at frames 4278, 9985, 15677 and 21215. Search [edge − 120, edge + 120) for one chain matching all three observed differences to within 1e−9 L. The unique value chains map to these candidate ordinals. Repeated equal readings remain ambiguous.

|Attempt|First|Second|Third|Fourth|
|---|---:|---:|---:|---|
|Drive-A|4300|10020|15680|21252 or 21253|
|Off-A|4306|10004|15701|21236|
|Off-F|4302|10011|15711|21241|
|Drive-F|4304|10019|15697|21225 or 21226|

The fuel values are compatible with different host sampling times even on A. These ordinals are a reconstruction, not a direct callback trace. Do not assign causation or certify exact parity. Neither candidate changes the driver subtraction. A had one startup column with RE.Burn 0.1 before the profile value appeared. Do not use that transient for planning.

Both Off shutdowns changed only two fields in CarProfiles.json, dry pace count 6 to 3 and fuel count 5 to 3. This occurred even without Engineer history or a handover. The separate full-length Drive-A had no profile change on shutdown. Both previous copies matched the original seed. Preserve each test output privately and restore the seed before the next test. [Reported to #915](https://github.com/Lalabot77/LalaRaceAssist/issues/915#issuecomment-7874844381). Profile counter policy belongs to Driver. No change to CORE 016.

### Drive-A handover

Continuous playback through the gap between snapshot windows. One host packet rejected for missing wear at 20:25:09.872. Private Drive-A/capture.csv started 20:56:44.196, 519 columns, median 0.704 s and max 2.028 s. Within the source extract there were 393 unique joins from frame 136432 / 2378.2019 s through 154056 / 2685.2528 s. No matched player, camera or rank differences. Last matched sample precedes the card endpoint at 2686 s. Stopped before rollover.

* Dashboard observed BOX THIS LAP and pit estimate banners. Preview first sampled at 140663 / 2451.235, applied by 141743 / 2469.902. The renderer showed 5.5 L with original observation age 20 s and 4.7 L measured. Confirmed 5.466396 L and 3.07 L/lap remained together. Measured fuel lag versus raw peaked at 0.5563 L during the window. No synchronous fuel equality claim.
* First qualified visit at 148787 / 2591.768. Role loss and rank Held at 150163 / 2615.869, camera 10 at 150214 / 2616.719. A blank Stops and Lane sample at 150308 / 2618.286, followed by the same trip. Driver changed by 150467 / 2622.718. One event and entry throughout. The renderer showed the new driver with unknown fuel and withdrawn class targets. No observed scalar zero adopted while observing.
* Lane false by 152930 / 2665.937. Camera back by 153696 / 2678.969 and rank Current by 154005 / 2684.401. After stop the renderer withdrew values and traffic. On both selectable traffic scales the centre marker obscured nearby labels. The reviewed package has no presentation redesign.

### Drive-F handover

Continuous playback 21:24:16 to 22:09:02 UTC. SimHub rejected one packet for missing wear at 21:31:18.850, at the same recording point as A. The private Drive-F/capture.csv began 22:02:52.126. 527 columns, median 0.699 s and maximum 1.889 s. 399 unique joins from frame 136483 / 2379.0522 s to 154093 / 2685.8696 s within the handover extract. No player, camera or rank mismatches among them. No interpolation through the remaining fraction of a second. Stopped before rollover. No profile or Engineer history changes after shutdown.

* Preview visible at 140529 / 2448.969. Apply observed by 141738 / 2469.819. The renderer showed the original 5.5 L report aged 21 s alongside 4.7 L current. The stored 5.532749 L and 3.07 L/lap persisted together. Peak measured fuel difference from joined source 0.5192 L. One trip and popup from 148765 / 2591.402. Both lane and popup ended by 152946 / 2666.202 with one trip retained.
* One event and entry. Role loss with Held rank by 150171 / 2616.002. Camera 10 by 150220 / 2616.819. Active driver changed by 150464 / 2622.669. WPF Renderer showed a new occupant while class comparisons were withdrawn and physical traffic remained. Camera back by 153685 / 2678.792, rank Current by 154039 / 2684.969. All 83 non-driving samples had UNKNOWN fuel and unavailable observer fuel. All 444 driving samples had MEASURED. After stop, no retained rivals, values or physical markers.
* Drive-F-resources.csv covers 21:33:15.529–21:58:18.772 UTC with snapshots stopped and renderer closed. 151 of 151 SimHub process checks reported responsive at roughly ten-second intervals. Across eight logical processors, median CPU 14.34%, maximum interval 16.31%. Working set 478.9–589.7 MiB, private memory 401.3–513.6 MiB, handles 1,545–1,582. These are host observations in the middle of functional playback with debug enabled. They cannot establish per-plugin overhead or sustained Soak-G.

**F remains on hold.** These captures support continued controlled testing. Retain Gap-F for the separate tracking gap in the host and Solo-F for actual finish behaviour. Do not infer connected authority or full driver parity. Retain the [crew checklist](https://github.com/Lalabot77/LalaRaceAssist/issues/903#issuecomment-7874378565) and [tablet checklist](https://github.com/Lalabot77/LalaRaceAssist/issues/904#issuecomment-7874381168).

### Spot-F

20260117_205753 session 2, slot 5 observing. Continuous recorded 1× without pause or seek from 22:11:45 until 22:38:42 UTC. Stopped short of rollover. First file SpotF-open.csv 971 columns at median 0.831 s and maximum 1.977 s. Second Spot-F/capture.csv 926 columns at median 0.844 s and maximum 2.144 s. The rolling file rotated from 22:25:09.260 to 22:25:23.162. Playback continued. Matched source ranges 43–46274 / 0.8793–804.5638 s and 47073–93210 / 818.4481–1615.5947 s. Do not extrapolate to EOF.

* Of 1,897 columns, 1,895 reported UNKNOWN fuel and two were blank. No held column among 38 had an Ahead, Behind or Leader index. At 956.225 s the team was P10. With camera 1 at 1060.450 the team remained P10. At 1439.131 and 1545.240 with camera 3 the class targets had withdrawn and physical traffic remained. Recovery by 1466.201 and 1566.791 included the change of Ahead from index 9 to 3 on the second return. The actual windowed display supported this sequence. Rank and values cleared on stop.
* 1,740 unique joins, 47 camera-away. No player, active driver, roster number, team, camera or rank disagreement in those joins. 5,105 race targets and 17,328 physical slots, 370 physical slots during matched Held. No duplicate index within a physical display. No profile or history changes on shutdown.
* Adjacent absolute gaps were inverted 868 times, including 20 cases where a later gap was below 90% of the preceding gap. CarSA uses 0.90 replacement hysteresis. Slot numbers alone cannot define nearest order. Fourteen side differences from current raw progress need callback timing. Four physical samples at frames 27043, 27371, 31346, 32380 and the Behind rival at 57205 referenced an index with unavailable current progress. Time since last valid indexed progress was 0.067–0.150 s. Do not equate a slower projection with wrong identity. No displacement or re-sorting applied.

Twelve discrepancies had valid indexed progress on both sides. Looking back at most 60 raw frames, the last sample consistent with the published side was 0.0167–0.2321 s earlier. Published gap magnitudes were 0.002–0.064 s. The other two side comparisons used unavailable positions and cannot establish a side. All twelve are consistent with a crossing during one 250 ms projection interval. This is a bound from adjacent raw frames, not a measurement of renderer delay. Do not displace the markers.

### Cross-surface pace · inherited · decision requested

For each unique clock join with Current rank compare the numeric Racing pace against Class for a unique matching number, excluding self. Number is a comparison aid only. On the Early Stint opening, 275 of 515 comparable Ahead observations on A and 278 of 511 on F had opposite signs. In SoloF-open.csv there were 91 such Behind observations among 94 comparable target pairs. These are repeated snapshots, not numbers of distinct passes.

At Solo frame 16396 / 275.2168 s, our entry P1, the Behind target was index 2, number 3. The same column had RE.Overview.Behind.Delta −4.81707 and RE.Board2.Delta +0.34. The rendered pages agreed with each respective value. Opponents uses a 103.01793 s target blend against 107.835 s driver stint pace. The board uses both native row blends. The sign conversion is correct for each basis. A negative sign on one page and a positive on the other can suggest opposite decisions. Do not rely on Fight where these disagree. [Request for common reference and observer policy](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7876153716). Preserve Opponents authority. No new estimator.

### Flags-F and control · offline

R06 session 1, player and camera 0. Frame 0 and each count and bit edge below, plus 291430, had unlimited for incident limit and both warning limits. The team total began at 2. Subsequent values 4, 6, 8, 10, 14 and 15 occurred at frames 63213, 69279, 72007, 86487, 103248 and 121472. No numeric threshold follows from this recording.

|Indexed 0x80000 set, first clear frame exclusive|Offset seconds|Points|Lane|
|---|---|---|---|
|63290–63338|1058.9231–1059.7230|4|No|
|64040–64136|1071.4568–1073.0757|4|No|
|103376–103455|1729.5731–1730.9065|14|No|
|251217–251429|4214.6431–4218.3740|15|Yes|

The 435 frames had 0xC0000 on the player. All other frames had 0x40000. On those eight edges both repair clocks and used fast repairs were zero. The last pulse was during the uncompleted third visit. Clearing did not require a new lap, a new count or a proven service. No Race Control confirmation. Neither a penalty nor its clearance can be inferred.

[Segments with the flag switch](Probes/README.md) tested each exact assembly independently. A and F each matched incident totals and the supplied raw limit in 18,920 callbacks, with F displaying count over unlimited. **Both failed the isolated shared decoder check**, exit 2. Of 32 sampled bit-positive calls all 32 decoded as repair and none as furled. Preserve #938 and #942. This does not prove a PEN display on any actual rival. Full rival, expiry, threat, service and supervised tests remain open.

### Solo-F · FAIL on shared finish, scoped self comparison passes

20261005_104221 session 2 player and camera 3 driving. Recorded 1× uninterrupted 22:43:30 to 23:06:54 UTC. SoloF-open.csv 508 columns, 499 unique joins frames 53–19167 / 0.8829–321.7163 s. Solo-F/capture.csv 478 columns, 443 joins frames 65571–83595 / 1100.5159–1403.3485 s. Median interval 0.633 s in each, maximum 0.863 and 0.862. Stopped before EOF.

* False LastLapLikely from 22:44:13.216 to 22:44:14.902 with −1 s. Three matched false positives at 2560, 2594, 2626. Engineer left time blank until positive evidence. Effective P1 self at 14988 precedes official rank 1 at 15179. Of 91 + 266 matched driving state 4 official P1 observations, 357 showed OUR CAR and zero had numeric gap, delta or fight. Renderer confirmed Overview and class table. Acknowledging PIT EST restored all four headers with no active command. True zero was displayed.
* State 5 at 76211, LeaderFinished sampled at 76234. Renderer cleared quantities and traffic. All 177 matched cooldown snapshots withheld fuel, trips, leader, nearest slots and countdown. Finish log retained 37.9 s leader but changed driver from 44.1 s at 23:04:56.040 to 156.0 s at 23:06:47.892 after SessionComplete. The separate P1 RaceFinish player snapshot fuel was 2.19757 L. The one appended v2 Summary retained first crossing 44.11667 s, 12 laps, zero stops, start 0 L, finish 2.10868 L. Trace held 11 unique laps. Keep #887, #886 and #919 with their owners.
* After closure the private archive retained the new row, 11-lap trace, both generations of dry Zandvoort learning and the added track marker. Verified original Summary prefix before restoring the original file, profiles and markers. No new Engineer history. The two Early Stint driver traces contained 27 unique laps each, both Off controls four each. All five test traces archived outside the live log tree.

**Disposition before G.** Hold #956. The Engineer self-gap correction on F stands independently. Do not infer parity, physical controls, protected live recovery, connected handover, actual Gap or pause in the host, full planning or event-length assurance from the scoped passes. Continue independent G checks with the matching package.

### Gap-A · host control · 20 December

20260117_152731 session 2, slot 5. Continuous recorded 1× from about 00:34:55 to 01:19:41 UTC before rollover. Gap-A/capture.csv 566 columns, 375 unique joins in the extract from frame 136421 / 2378.019 s through 154083 / 2685.703 s. Median interval 0.706 s, maximum 2.146. Camera 5 to 10 at 150195 then 5 at 153659. One entry key throughout. No sampled Launch activation or Shift audio.

* At 137550 / 2397.535 there were 24 laps, two stint points and zero stops. Preview at 140569 / 2449.636, confirmed 5.536488 L and 3.07 L/lap by 141772 / 2470.386. Replacement draft 3.89038 L at 142909 / 2490.369. Tracking off before entry, first blank 148596 / 2588.587. Tracking restored in lane 149180 / 2598.753. Measured fuel, confirmed pair, zero stops and revision 7, no draft. Renderer cleared during disable and rejected stale Apply on return. Substitution sampled 150419 / 2621.923, exit 152933 / 2665.986, rank returned at 154027 / 2684.772. No inference about closed interval points or lane duration from these properties. Keep the independent pre-publication and history failures on A.
* **Failed role withdrawal.** At 150138 / 2615.453 the same column showed RE.Driving false, Fuel.ObserverUnavailable true, Held, camera 5, RE.FuelSource MEASURED and RE.Fuel 18.045952 L. The raw reading then was 18.565126 L. The displayed quantity matches frames 150124 and 150125 before IsOnTrack fell at 150127 / 2615.269. UNKNOWN by 150195. A column is not atomic. Check this interval independently.

### Role loss · assembly comparison

A new 1/60 s directed test failed on F before the correction. A second [test](Probes/README.md) exercised all 1,631 native source frames at 2600–2630 s with 250 ms projection deadlines, native role flags, redacted team identity and measurement gated to driving only. A callback reading observer fuel as measured is a failure, including one immediately before the new projection. Fresh input could arrive on that same callback. This isolates session behaviour without asserting a specific host callback phase.

|Initial phase ms|Last sampled driver frame|A mixed reads before / after projection opportunity|Corrected F ed82c7d before / after|
|---:|---:|---:|---:|
|0|150126|15 / 14|0 / 0|
|83|150116|5 / 4|0 / 0|
|166|150121|10 / 9|0 / 0|

Role loss was frame 150127 each time. The previous sample can survive on A independently of snapshot skew. A returned exit 2. Corrected F returned 0. This says nothing about atomicity across independent host getters or a physical screen's refresh.

### Gap-F · directed interruption on ed82c7d · 20 December

Source and DLL in [the role build](README.md). This pass precedes c5517dc. Original licensed installation, 12 files verified. 20260117_152731 session 2, continuous recorded 1× from about 01:28:51 UTC to Live at 02:13:36.554. Gap-F/capture.csv 538 columns, 2,359 properties. Median interval 0.701 s, maximum 2.207. 378 unique joins to the private extract from 136463 / 2378.719 s to 154051 / 2685.169 s. No matched player, camera or rank differences. Player 5. Camera 5 → 10 at 150235 / 2617.069 → 5 at 153674 / 2678.603.

* At 147291 / 2565.990 the pre-entry sample showed 26 laps, two stint points, zero stops, still driving. Draft 5.535747 L by 140574 / 2449.719, applied by 141752 / 2470.052 with 3.07 L/lap. The screen showed 22 seconds of report age and current 4.7 L after Apply. Second draft 3.880457 L by 142918 / 2490.519.
* Disable before entry. First blank 148594 / 2588.553. Renderer cleared report, draft, current amounts and traffic. Restore in lane, 149180 / 2598.753. Zero stops, confirmed pair retained, no draft. Pressing Apply on the empty editor kept revision 7. No sampled new stop in the entire run.
* **No MEASURED fuel in 77 observer columns.** First sampled role loss 150132 / 2615.352 with withdrawn source, UNKNOWN at 150188 / 2616.286. One blank at 150324 / 2618.553 near the raw clock discontinuity. Changed active identifier and name with withdrawal at 150419 / 2621.923. Same pair at 150471 / 2622.785. Exit at 152924 / 2665.835. WPF and dashboard agreed on the replacement driver, absent class rank and fuel. Dashboard stopped with blank live fields. WPF history retained one Partial row with 26 laps, average 1:37.025, best 1:35.381, last three 1:36.681, elapsed and stint points unavailable. Two distinct driver observations. No inferred duration or delta. Global settings only changed at shutdown. Trace archived privately.
* Scoped observed Gap-F criteria met on this identity. This does not establish exact first-callback timing or carry the pause result to a later binary.

### Pause960-F · c5517dc · 20 December

As Spotter 20260117_205753 session 2, player 5 observing. Recorded 1× from 02:16:15.663 UTC to Live at 02:33:11.229. Pause960-F/capture.csv has 488 columns and 477 unique joins to source including repeated reads of the same frame. 2,359 property rows, maximum interval 0.991 s. Window read times bracket requests and responses, not paint times.

* Applying a missing quantity left revision 1 and UNKNOWN. A 1 L preview at frame 41884 cleared on RETURN by 42301. At 43395 another draft had 3.25 L/lap. WIDGETS to Traffic and switching to ±25 at 44213 left the draft intact. Returning via Traffic still showed it. Adopted burn stayed 3.15. This navigation defect remains on F and belongs to G. At wide scale the centre marker covered a +0.2 s label.
* Pause requested at 02:32:15.675. Transport position 55297 at +0.297 and +30.278 s. Source 55297 / 960.2602 s, camera 5. Populated renderer at +0.511–0.757 and +2.014–2.158, blank at +3.005–3.107 and +30.015–30.264. WPF clock withdrawn and inputs disabled at +10.354–10.754. Still valid age 1.9793 s at 02:32:18.002. Invalid age 2.7959 s by 02:32:18.820. All 45 stale columns through age 37.8002 s had empty Stops, Fuel, PreviewBurn, Ahead.CarIdx, Track.Ahead1.CarIdx and Message.
* Resume requested 02:32:54.183. Transport 55307. First matched recovery 55318 / 960.6099 s at 02:32:54.654, same generation 1, revision 2, P10, UNKNOWN, zero stops, no prior draft, no inferred elapsed or stint points. Populated renderer at +0.770–1.022. Live cleared both surfaces. Only settings changed at shutdown.
* Clock age, sampled validity and actual screens support withdrawal in this case. No assertion of the exact first callback, availability of host pause flags, or precise refresh latency. See [Age](Probes/README.md) for isolated discontinuities. No seek on real history.

### Plan-F · c5517dc · operator check during Pause2470-F

Verified the existing single saved plan against the baseline before and after. Loaded into the local working forecast. Twelve runs. Mid-race Follow refused for lack of continuous coverage from the start. A dual-duty assignment on run one showed one warning at revision 2. LOAD ORIGINAL returned zero warnings at revision 3. The deselected editor retained a prior crew choice. Check selection before editing.

What If, all future runs, 40 L final tank. Discard reported unchanged and retained the input field. Preview again and apply to local forecast only. Revision 4 gave 11 final laps, 2.05 L reserve, 43.7 s penultimate stop, no terminal service and no finish prediction. LOAD ORIGINAL at revision 5 restored MAX, 65.2 s and 25 final laps. No save over the original. The separate synthetic Follow test covers reflow with pre-green coverage. This replay starts mid-race.

### Pause2470-F · c5517dc · 20 December

Early Stint 20260117_152731 session 2, slot 5. Recorded timestamps 1× from about 02:35:14 UTC until Live at 03:20:37.316, with the following pause. Pause2470-F/capture.csv 718 columns, 2,359 rows. 367 unique source joins including repeated reads during the pause. Maximum interval 2.546 s. Transport through handover, stopped before rollover.

* WPF Renderer open on Overview with snapshots stopped during Pause2470-F-resources.csv. All 157 process checks responsive, 02:42:23.765–03:08:27.257 UTC. Host CPU median 16.63%, max interval 18.96% of eight logical processors. Working set 308.7–442.1 MiB. Private memory 401.9–518.5 MiB. Handles 1,557–1,627. No event-length inference.
* Class H2H cycled through Track and Delta. P13 last lap 0:00.00, six grey 0.0 sectors and 0.0 comparison visible again near frame 137346 / 2394.136. In 610 valid driving columns, the two Behind indices were 11. Engineer lap empty, shared last lap and difference zero, 3,660 sector states zero. Preserve as an F display limitation for G.
* Draft 6.369193 L by 138682 / 2417.119. Pause requested 03:16:24.436, position 141764 at +0.315 and +30.508 s. Source 2470.2523 s, camera 5, P12. Current 4.7 L, draft 6.4 L, 3.08 L/lap on screen at +0.510–0.773 and +2.012–2.153. Withdrawn by +3.004–3.108 and still blank at +30.003–30.302. WPF clock and live quantities unavailable at +11.916–12.289. What If retained its earlier applied-revision message even after reloading the original. Use the current working revision in Race Plan.
* Valid age 1.9911 at 03:16:26.545, invalid age 2.8696 by 03:16:27.421. All 42 invalid columns through 37.4494 s empty across the same six fields as Pause960-F. RE.Status still describes the last observation, Driving. Use RE.Valid and RE.RoleKnown for current authority. Resume requested at 03:17:02.191. Position 141773. First recovered sample 141796 / 2470.7859 at 03:17:02.912. Same generation, revision 4, MEASURED, no draft, zero trips, no inferred elapsed or incident delta. Renderer repopulated by +0.766–1.032. Stale Apply left the report and draft empty.
* **Check first paint on RETURN.** The first Overview read after leaving the empty editor showed the old 6.6 L and earlier rival time. Property columns from 03:17:20.814–35.506 went from 3.94 to 3.49 L. The next read was current at 3.5 L. A later RETURN at 03:18:08.133 showed a current 2.6 L at +0.142–0.527. There is no evidence of renewed draft authority or a return to 6.6 in the sampled plugin. Retain the display observation. Do not infer exact paint duration.
* A local 1 L pit addition by 147185 / 2564.219 changed box from 1.0 to 1.5 s and loss from 29.5 to 29.9 s. The adjustment page, plan and Overview agreed. Pit.Command.LastRaw empty in all 718 samples. Six active samples with Pit.TyreControl.TruthMirror at resume and in the stall. TYRE OFF also on Drive-A at 149743 / 2608.518 without the local edit. No evidence of a native Engineer send.
* One trip and popup from 148778 / 2591.619 through departure by 152914 / 2665.669. Held with UNKNOWN fuel at 150154 / 2615.720. Camera to 10 at 150219 / 2616.802. Active driver changed by 150444 / 2622.336. Camera returned at 153695 / 2678.958. All 66 valid observer columns UNKNOWN. Same event and entry throughout. Final column Current at 03:20:36.413 without unique raw join. No extrapolation. Live cleared the dashboard and WPF live fields. Settings were the only changed plugin data. Archived trace privately.

**Independent recommendation for #956**. Keep draft and HOLD. The corrected source passes the scoped local safety, self, interruption, plan and expiry checks. The two physical pauses support withdrawal and recovery. Host flags, exact first callback and protected physical seek and switch are open. The inherited finish and flag failures, display and pace limitations, profile counter findings, incomplete reset and parity evidence and supervised gates remain. No connected, tablet, endurance or production claim.

### Plan-F · f050623 · indexed replay probe · 20 December

[PlanProbe](Probes/README.md#planprobeexe-sebringindexedcsv) passed 10,538 selected callbacks from 20241227_230039 session 2, player and camera 14 remapped to a synthetic single-car test. Read actual CarIdxLap for every selected frame. At 57615 Follow refused. At 57616 it qualified with baseline zero. Recorded lane edges 142900–145151, 201324–203263 and 210059–211318. One, two, three locked runs at the three entries with lane loss pending, then two, three, four at departure and drift −23.3, −28.5, −41.0 s against the synthetic plan. Attached throughout. Two serviced visits and a lane transit. A lane trip still advances a run even when the source has no active service. Review this limitation with the crew before relying on the forecast following a drive-through. No new penalty or scheduling inference.

### Spot-A · 2eaf6c8 · inherited Held failure · 20 December

Licensed 9.13.11, tracking on and automatic Engineer pit screen off. 20260117_205753, session 2, observer slot 5, recorded time 1× continuously 07:17:27.627–07:44:23.715 UTC. All groups, 2,359 rows. Rotation stopped snapshots only 07:30:36.954–49.149. Stop short of EOF, Overview cleared. Only settings changed. No claim about time beyond the last sample.

|Private file|UTC first to last|Columns / joins|Frames and offsets (s)|Median / max interval (s)|
|---|---|---|---|---|
|SpotA-open.csv|07:17:28.041–07:30:36.030|966 / 905|45–45337 / 0.9123–788.3944|0.820 / 2.346|
|Spot-A/capture.csv|07:30:49.166–07:44:23.132|946 / 850|46092–93129 / 801.5299–1614.2403|0.873 / 2.526|

Across 1,755 unique joins, 40 away, no disagreement on indexed rank, team, driver, car, or camera. Observer quantity unavailable. 1,910 columns UNKNOWN, empty at startup and 84855 / 1469.1504 when the current projection was also missing. No measured fuel attribution. 5,150 race targets, 17,483 physical slots including 370 on matched Held samples. No wrong roster number, duplicate physical index or wrong rival class in this check. 861 gap order inversions, 17 sign differences versus raw spatial progress and three physical slots with unavailable progress at 23056, 27366 and 87745. These counts include asynchronous reads.

* At 07:33:25.600–25.780 P10 / 14, car #3, 25 / --, fuel unavailable. As on F the A export RE.Points used unlimited while the Overview showed --. G changed that export. Slot 5 remained the observer subject while camera 1 watched a competitor at 61088 / 1059.8843, P10 still on the dashboard 07:35:08.600–08.792. The amber FUEL UPDATE REQUIRED stayed visible through sampled rank loss. No manual edits.
* Timed renderer brackets below are relative to 07:17:27.600 plus raw offset. They include replay scheduler, projection and rendering. The short loss at 74740 / 1295.2698 showed P10 at +0.441–0.739 s, blank class at +1.443–1.557. Joined 74783 / 1295.9865 Held, no rivals, physical Ahead1 23. Current by 74845 / 1297.0204. The panel can trail the data.
* At 82684 / 1431.9142 rank loss, P10 visible +0.263–0.379 s, withdrawn +0.758–0.895. Joined 82738 / 1432.8138 camera 3, Held, no rivals, physical Ahead1 36. Around the brief alternating ranks from 84352 / 1460.4996, still blank +0.444–0.609, P10 and rows restored +1.515–1.631. Joined 84551 / 1463.8161 camera 5, Ahead 9, Behind 1, Leader 12.
* At 88970 / 1542.2062 P10 and Ahead #194 still on screen +0.366–0.543 s. Blank +1.156–1.265 and +3.215–3.328. Joined 89166 / 1545.4901 Held, camera 3, physical Ahead1 34. At 89765 / 1555.8073 recovery, P10, #194 and rows present +1.005–1.163 and +4.056–4.173. Joined 89944 / 1559.0907 camera 5, Ahead 3, Behind 1, Leader 12. No claim about every intermediate frame.

**FAIL on A**. Of 39 Held columns, 37 matched. At 89877 / 1557.9737, 07:43:25.672, camera 5 and indexed −1, RE.ClassRankState Held, RE.ClassRank −1, Ahead 3, Behind 1 and Leader 12 still present. The adjacent joined samples 89809 / 1556.8395 and 89944 / 1559.0907 were Current with those same rivals. Do not infer the exact ordering of reads in a wide CSV.

**Independent A and F check**. [HeldBoundary.cs](Probes/HeldBoundary.cs), compiled as the other assembly probes without arguments, intentionally injects a populated display after Publish at the clock of 89869. Update and Read then run at the clocks of 89870, 89877 and 89885 without another projection. A and revised F f050623 each returned all three previous target indices and Overview.Rank during loss and on return before re-projection, exit 2. Physical index retained. This establishes a real vulnerable interval independently of host sampling. F retains this display limitation under #968 even though no such column was sampled on the earlier Spot-F host. This probe does not replay camera, host cadence or real rival selection.

### Plan-F · Rolling-F installed f050623 · 20 December

A/F dashboard. Licensed 9.13.11, Monitor ready, 15 profiles. 20241227_230039 session 2, Sebring driver and camera 14, recorded timestamps continuous 1× from 07:46:50.103 to 08:05:54.982 UTC. Tracking on, automatic Engineer panel off. All groups. Rolling-F/capture.csv 07:58:54.193–08:05:54.783, 2,359 rows, 614 columns, median 0.681 s, max 1.097. 547 unique joins from 42701 / 723.9690 to 67354 / 1143.6359. No command sampled. Header and WPF timing observations only.

* Loaded the existing local 12-run original without saving. Offline before green (07:59:18.771) and between green and first crossing (08:03:04.499–05.686). Joined 57455 and 57496, completed −1, OBS. STINT 01. At 57626 / 977.2853 raw zero, label still observed. At 57670 / 978.0217 zero laps and STINT 01. FOLLOW FROM START at 08:03:15.192–16.758 succeeded, revision 2, one locked, run 1 in progress, 0.0 s drift. Confirmed first completed lap by 66560 / 1129.7526. No trips. Scope PASS for the delayed crossing.
* **FAIL after disconnect**. Logged 08:05:55.153. WPF header withdrew but Following, one locked and In progress remained at 08:06:13.486. The schedule used the previous state until the next update. No new event or seek. Preserved the trace and affected files, restored the isolated profile and class cache changes. Test this withdrawal separately on the following build.

### Build-F · suspension correction · 20 December

Source **986246244e00841f48dd9a836db30431f2d194c6**, LaunchPlugin.dll **C81E3397C6BD7235D2B6228F3ACF525608C2B53E0859FC8CFF914FEB699FA23A**, A/F ZIP **6050168A196E16475A12EFDAF312127F8BFA2F0154CB9126A60003B27694A347**. Visual Studio MSBuild 18.12.3 Release / Any CPU Rebuild, Framework 4.8, C# 7.3, assembly 1.1.0.0. Zero warnings, zero errors. The only shipping differences from f050623 are in EngineerSession, EngineerView.xaml.cs and EngineerPlanView. The previous attachment is retired on suspension. No callback is required for the WPF view to hide an expired followed schedule or refuse its export. Silent expiry alone does not edit the schedule. The gap path still invalidates the revision. Offline planning, observed pit transitions, Estimate versus Plan rows, Driver, shared timing and the dashboard archive retain their existing owners.

* Automated logic on this build passed 270 Engineer checks, 23 packaged cases, mask and header arbitration, 14,629 recorded adapter frames. Strategy 865 checks plus 14,976 comparisons passed. Driver eight passes and two source-only skips. Same isolated probes recompiled here. Cold storage 14/14, Plan 36 assertions, indexed Sebring 10,538 selected callbacks, WPF import 11, synthetic 24 h with 24 visits and 16 changes, Drive, Off, four interruption cases, three role sweeps, both pause variants including silence and clock overrides, self-comparison, R02 7,033 callbacks and three R06 dismissals passed within their earlier limitations.
* HeldBoundary FAIL exit 2. All four previous fields still readable through loss. The separate G correction is required. Shared flags FAIL exit 2. 32/32 repair, zero furled. Zero count or limit mismatches on 18,920 updates. No shared fix.
* Static and integration passed compiled WPF including silent withdrawal, export rejection and offline recovery, 17 screens, 528 items, five widgets, 270 properties, 20 local actions, 366 expressions, 14 contract unit tests, nine archives, version audit and eight review scenarios. Advisory audit exit 1 again, six error groups, 23 warnings, 16 informational. The earlier net8.0 pack failure still applies. Supplementary temporary net11.0 source check passed 270 cases with five CS0649 sliced-field warnings in retained scratch output after WinError 32 on temporary directory cleanup. No shipping target change. No carry-forward of a full runtime pass.

### Plan-F · Withdraw-F installed 9862462 · 20 December

Same seed and qualified source as Rolling-F, 20241227_230039, camera and driver 14, session 2, 1× continuous from 08:14:36.206 to 08:33:37.692 UTC. All groups, 2,359 rows and 628 columns 08:26:25.680–08:33:37.297. Median 0.682 s, maximum 1.138. Matched 546 columns uniquely, frames 41840–67201 / 709.3851–1141.0529 s. No sampled raw command.

* WPF Follow stayed offline before green at 08:26:39.080 and again 08:30:50.402–51.587. Joined frames 57459–57502 completed −1. Last matched observed label at 57593 / 976.7361, zero and STINT 01 by 57638 / 977.4851. Request 08:30:58.527, Following at revision 2 by 08:31:00.082, first row In progress, one lock and 0.0 s drift. At 66286 / 1125.1020, one lap, no trips, 42.607 L measured.
* Logged disconnect 08:33:37.712. At 08:33:40.297–40.607 and again at 49.499 WPF reported Follow stopped, offline schedule only. Revision 3, first row Planned, header waiting. **PASS for this withdrawal**, no implication about first-paint latency. Original not overwritten. Trace and both test file generations archived privately, user seed restored and Summary unchanged.

### Safety-F · qualifying refuel anomaly · Driver ownership

The 1× lead-in has an additional learning risk. 20241227_230039, qualifying session 1, car and camera 14. Withdraw-F log at 08:17:17.313 accepted 17.0 L over 15.8 s, 1.07 L/s. Protected profile comparison 2.7764 → 1.0726 L/s. Rolling-F with the same initial seed had no such log and the original refuel rate. Earlier dependent Sebring-G also logged 1.06 L/s before the two genuine services.

* At 8552 / 144.8188 the scalar quantity is zero and the car is off track. 48.5 L at 8579 / 145.2695 while still off. Zero at 9327 / 157.9696. At 9478 / 160.4848 the car returns with 17 L, lane false then true at 9479. Across 8552–9574 inclusive, 1,023 frames, no PitstopActive or PlayerCarInPitStall. A return to the track is not proof of refuelling. Timing of the host read matters. Preserve raw versus processed evidence separately.
* The shared auto-learn window and SaveRefuelRateToActiveProfile in LalaLaunch.cs are unchanged against A on F. There was no qualified Engineer Follow or Engineer race operation during qualifying. This does not establish a new F regression or prove main host reproduction. Re-test the same qualifying window with tracking off and on under protected seeds. Inspect the shared rise window across a lane or driver-authority interruption. Keep genuine service and locked-profile controls. Preserve #915 ownership and the hold.

### Independent disposition for #956 · 20 December

**HOLD for operational acceptance.** The latest safety, plan, expiry, first-line and self-comparison fixes have scoped support. The final DLL was exercised on the laptop for the rolling start and disconnect. Retain the earlier installed Drive, Off, Gap, Spot, Solo and Pause attempts under their own hashes. No retrospective full pass. The A/F Held defect needs the independent G review. The common finish, flags and learning findings, first-paint and parity questions, uncompleted matrix and crew gates remain blocking. No merge. Use the original A/F archive and the listed A DLL with SimHub stopped for a known-main rollback. Do not replace later user history or learning with an old test seed.
