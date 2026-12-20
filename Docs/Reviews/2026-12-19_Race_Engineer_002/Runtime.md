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
