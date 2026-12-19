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
