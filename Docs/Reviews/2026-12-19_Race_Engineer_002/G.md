# TASK 002 — RACE ENGINEER — Reliability and Operational Acceptance · G

Dependent on [F](README.md). Original head 6bf6f0da8a0db309f7eabd094b1be53124f97705. Historical reconciliation 81e36549dbe3cd32acef182996095694ff498237. The [G card](../2026-12-17_Race_Engineer_Cloud_2/Laptop.md) still applies.

## Class rank and traffic

A frame can lose official rank between 250 ms projections. A directed 1/60 s update with a new frame failed before the correction. The old target indexes survived even with Held context. On loss or rank change the Engineer session now clears race rows and racing emphasis while retaining independent physical markers. Reappearance requires a coherent projection. Source-frame evidence does not establish the ordering inside either historic desktop sample.

Additional negative tests reproduced a same-occupant change to observer retaining Engineer H2H names, duplicate placement of one physical index, and traffic when player progress was unavailable. The correction affects only the Engineer projection. Preserve freshness expiry and #932. No new pause mode.

The [CORE 013 paired comparison](../../Internal/Programme_Consolidation_012/16_Desktop_Acceptance_013.md) found median differences of 0.054 s and 0.074 s across the two narrow rear windows. Spatial gap represents lap-distance separation scaled into seconds. The reference prefers fresh filtered checkpoint timing. Neither measures time to collision. Keep spatial position on the existing ±5 and ±25 scales. Keep the real marker coordinate and threat paint order. A message without a stable identity cannot identify a particular car.

For #904 owner review, evaluate a separate label lane or grouped labels with leaders to the actual coordinates, plus an outlined centre marker with an unobstructed origin. Prioritise verified conflict, then proximity. Test readability with the nearest cars on both sides in dense traffic. Preserve all identities. Measure raw transition to visible withdrawal and recovery on the target device. Proposed budget for discussion is one publication interval plus one measured renderer refresh for new data, with removal at the first available refresh after invalidation. Confirm on tablet before adopting a numerical limit. No geometry, filtering, displacement or label policy change here.

## G · independent laptop evidence

Build-G source 92c5339f108d8bc004733334d4387d374c5da192, Release / Any CPU, .NET Framework 4.8, C# 7.3, assembly 1.1.0.0. DLL SHA-256 4EDF75F9CE54BB0F9A8E931A358305BCF43AA0C25463D6CEE788C21226C12117. Matching Engineer ZIP SHA-256 FCF5D7A3F00266D52A1B6E2E46B17AA349837937524CA30D6B56890EE04F7411. Compare to [A and F](README.md) only where explicitly paired.

* Visual Studio MSBuild Rebuild passed with no warnings or errors. 266 Windows Engineer cases plus 23 packaged driver/Strategy and 17 Engineer expressions, mask and arbitration passed. Strategy passed 865 checks plus 14,976 comparisons. Same Driver runner outcome as F including the two compiled skips and six known #942 results. Supplementary SDK 11 source runs passed 266 Engineer, 64 CarSA and 29 Messaging checks and the Driver source cases under the limitations in the F report. Eight review scenarios passed.
* Compiled WPF edits and navigation, 17 screens, 528 items, five widgets, 274 properties, 20 actions, 369 NCalc expressions, 14 audit tests, nine archives and version checks passed. All 18 reviewed archive values matched, with other JSON and resources preserved. Advisory contracts retain the same six error groups, 23 warnings and 16 informational findings. Seven added RE exports fall in CarOppH2H.
* Safety-G passed 14/14. Drive-G, Off-G and all four Gap-G assembly variants passed with the same observations as F. Independent recorded adapter ran 14,629 samples. Pause2470-G and Pause960-G withdrew at the 2.1 s read, rejected old edits and recovered. Solo-G self P1 fields were null with OUR CAR. Reset-G, Solo-G and R06 selected callbacks produced the same counts as F. Independent synthetic day passed 24 visits and 16 substitutions. These are offline attempts with the same limitations as F. They do not supersede the inherited Solo failure.

### Spot-G rank investigation

The [probe](Probes/RankProbe.cs) replayed the native rank and session clock for every indexed frame of 20260117_205753 over a controlled two-car projection. Five loss intervals are listed inclusive. All 2,535 invalid inputs were −1. The other 91,067 were rank 10.

|First frame|Last frame|First offset (s)|Last offset (s)|
|---:|---:|---:|---:|
|74740|74789|1295.2698375|1296.0864378|
|82684|84351|1431.9141533|1460.4825253|
|84367|84373|1460.7501796|1460.8497012|
|88970|89764|1542.2061982|1555.7942656|
|89870|89884|1557.8570872|1558.0904002|

At 0, 83 and 166 ms initial phases, 93,602 frames per pass included 2,535 unavailable. There were zero stale Ahead.CarIdx reads in the pre-projection loss window or after projection during loss. Five confirmed returns per pass and 5,982 / 5,982 / 5,981 positive publications. The old code failed a directed read between callbacks on 8c9fdc2. This distinguishes a real vulnerable interval from a pure sampling explanation. It cannot resolve which callback a historical CSV cell read. The paired renderer, native rivals and actual device latency are separate gates.

### Flags-G · offline

Same R06 frame evidence and [method](Runtime.md) as the A and F controls. G matched incident count and supplied limit at 18,920 callbacks. The raw value remained unlimited. The presentation showed the observed count over -- as specified, including 15 / --. No invented threshold. Shared decoder FAILED independently with exit 2, 32 repair and zero furled results for 32 bit-positive calls. No change to CarSA or Messaging. Flags-G remains open for the full stimulus.

### Spot-G · initial host observations

20260117_205753, session 2, slot 5 observing. Licensed SimHub 9.13.11, 15 profiles loaded, monitor ready. Matched all 12 installed files to the G package. Same ON seed and capture configuration as F.

* WPF showed P10, 24 / --, unknown fuel, no adopted quantity, 3.15 L/lap. Competitors showed P1, P9, P11 and separate physical traffic. Nearest ±3 limited the rival list to 7, 8, 9 and 11. After clearing the filter and clicking Dash Studio the old Competitors view remained visible at 15:44:48 race time across several reads while transport, status FPS and snapshots advanced. Reselecting the plugin refreshed the page and a second navigation succeeded. No logged exception found around the transition. Attribution unresolved. Check this sequence under load before accepting responsiveness.
* Windowed renderer, 800 × 534 observed. Acknowledged FUEL UPDATE REQUIRED. Applying with no fuel left revision 1, UNKNOWN and no confirmation at frame 9582 / 165.364 s. At 10523 / 181.399 preview burn 3.25. RETURN cleared it by 10770 / 185.700. Reopening loaded 3.15 and no quantity. Incrementing from unknown made a draft of 1 L. At 12391 / 213.393 it had 3.05 L/lap. WIDGETS opened physical traffic and cleared both by 12835 / 221.054. No change to the adopted burn or revision. Header and detail controls changed both displays between ±5 and ±25 and restored ±5. Out-of-scale rows remained labelled. Dense labels overlapped the centre at ±25.
* P9 Ahead detail showed +03:12 while the same entry was physically +3.1 s and +2 laps. P11 Behind was −02:53 while nearest behind was another class at −1.4 s and −22 laps. P1 pinned, P10 highlighted with OUR CAR. Our Car showed no driving and offered Current Stint, with no H2H. Observed 300 seconds, three laps, no estimated remaining. RETURN went directly home. Race Remaining opened a blank local schedule with no forecast, Race Overview then Class Window and RETURN worked. Header presses during traffic did not reliably navigate. Do not assume touch access under alerts.
* Next Pit Stop → Adjust → +1 L → dry → tear-off → Next Pit Stop showed the same selections on detail, Overview where applicable and WPF Strategy within Race Engineer. Disabled repair showed OFF in WPF and -- on detail. WPF Clear All returned the tyres and tear-off to off with revision 5 by the matched frame 27713 / 482.983 and no observed command. This is local editing evidence only. It does not replace a seeded Plan-G attempt.

#### Timed renderer observations

These are UTC capture request and completion windows on 19 December, independent of raw frame timing. They are not the actual paint timestamps. No skipped frames filled in. Synchronise to the source using uniquely matched property columns below. Do not publish named screenshots.

* At the short 1295 s event, P10 and class targets were present at 23:31:32.454–.620, absent at 33.244–.331 and still absent at 34.095–.179. They recovered on a subsequent read. Traffic and observed points remained available.
* Six reads around the longer 1431.914 s loss. P10, P9, P11 and P1 visible at 23:33:49.166–.343. Team rank and class targets gone on the next read at .429–.573 and the next four through 23:33:50.217. The team number and driver remained. The class label beside the team number outlasted the rank briefly. At matched frame 83125 / 1439.531 s the camera was 3 with Held rank, no rival indices and physical Ahead1 index 36.
* Across the two closely spaced returns near 1460 s, four reads from 23:34:17.873 through 18.606 remained withdrawn. P10 and rivals were present at 18.882–.966 and 19.285–.376. This sample cannot establish behaviour during every native frame of the brief intermediate return. The per-frame assembly control above remains necessary.

* At frame 89123 / 1544.774 camera 3 had Held, class targets withdrawn and physical Ahead1 index 34. Reads at 23:35:54.759–.902, 55.564–.662 and 56.402–.493 all showed P10 with a new P9. The middle read is close to a 0.23 s raw loss. No joined column proves an invalid publication there. A subsecond visible hold cannot be ruled out. Do not assign renderer reads to an interpolated frame.

#### Spot-G · measured coverage

Uninterrupted recorded-time 1× playback from 23:09:57 to 23:36:54 UTC, stopped before rollover. Dashboard cleared on stop. Settings the only changed plugin file. Each file had 2,366 property rows. Same [join method](Runtime.md) as F.

|Private file|UTC first to last|Columns / matches|Matched frames and offsets (s)|Median / max interval (s)|
|---|---|---|---|---|
|SpotG-open.csv|23:09:57.802–23:23:15.000|948 / 884|48–45864 · 0.9625–797.4623|0.848 / 1.826|
|Spot-G/capture.csv|23:23:31.565–23:36:53.567|939 / 823|46825–93166 · 814.0465–1614.8621|0.835 / 1.965|

Of 1,887 columns, 1,886 had UNKNOWN fuel, one blank. No H2H name or populated raw pit command. All 40 Held columns had no Ahead, Behind or Leader indices or names, first board driver or Overview rival identities. 39 had unique joins with 390 physical slots. At frame 82684, the first frame of the long loss, a joined Held column already withdrew those rivals. At 84397 / 1461.250, index 9 returned. At 55538 / 964.276 and 61188 / 1061.550 camera changed 5 to 1 while team P10 and target indices 9, 1, 12 held. At 90450 / 1567.825 camera was 5 and Ahead was index 3.

Across 1,707 joins including 39 away, no team, active driver, player, camera, rank or roster-number mismatches. 5,004 race targets in class and 17,009 physical slots. No duplicated physical index, wrong signed physical gap or self slot. Physical slot order differed from absolute gap order 849 times, 17 below the 90% threshold. Of 13 current-side differences, 12 valid crossings had the displayed side 0.0170–0.2337 s earlier and gap magnitudes ≤0.042 s. One used unavailable progress. Four physical observations (5063, 30760, 32380, 33297), Leader 20494 and Behind 57201 showed a target whose progress was now absent. Last valid raw progress 0.0326–0.1328 s earlier. Compatible with the publication interval, with no proof of continued display through another projection. No instantaneous withdrawal claim. Retain the latency, threat and overlap decisions under #904.

### Driver opening and Off-G · original 92c5339 binary

Continuous 1× from the start of 20260117_152731, session 2, camera and player 5, driving P13. Identical ON and OFF seeds to the [paired controls](Runtime.md). All 2,366 rows per capture. 19 December UTC.

|Attempt|Wall samples|Columns / matches|Matched bounds|Interval median / max|Three eligible laps, L/lap|
|---|---|---|---|---|---:|
|Off-G/capture.csv|23:39:24.118–23:46:16.905|600 / 523|54–23723 · 0.9524–413.2189 s|0.667 / 1.584|3.082530|
|DriveG-open.csv|23:47:57.981–23:56:41.146|685 / 559|53–28145 · 0.9368–489.4183 s|0.7405 / 2.079|3.082993|

All driving. No role, camera, player or rank discrepancy at matched frames. Off withheld Stops and FuelSource, yet dry pace and fuel counters changed from 6 and 5 to 3 each on shutdown, as on A and F. Preserved outputs and restored original before Drive. At three eligible laps both had 98.174 s pit pace and 98.2 s stable projection. Drive continued into a fourth eligible lap. No active command, launch state other than 0 or issued Shift audio. Reconstruction using the same single-precision method as A and F found candidate edges 4307, 10014, 15703, 21236 for Off and 4286, 9986, 15682, 21222 (last value duplicated) for Drive.

G on/off had 22 common ordinals. A/G on and off had 18 and 24, F/G on and off 17 and 26. Of 17 selected fields only LastLap and Avg3 differed, at 5, 3, 3, 3 and 11 ordinals respectively. No exact fuel parity claim. Opposite signs on Racing Ahead vs the same unique number on the board in 271/559 comparisons. Preserve [the pace decision](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7876153716).

Between capture windows in the driving pass the rendered Our Car page opened Class H2H. A P12 rival and P13 team were present with no Behind row. On Track showed different P2 and P10 entries. Delta reported missing all-time sector data separately from the 1:33.59 best. A further press returned to Class, then RETURN to Overview. Track conditions and temperatures opened Weather showing dry, track 21.7 °C and air 20.3 °C. One centre press did not visibly navigate. The next press nearer the edge did. WIDGETS opened Physical Traffic, where +0.1 and −0.5 s were distinct rows despite the dense centre on the ladder. Stint showed 702 s, seven laps and last three 96.215 s. These reads have no joined frame and cannot establish latency.

### Build-G · 20 December · on corrected F

Source **38e61695b3c88f82eb9ede6f85ca13bbd9151158**, Release / Any CPU, .NET Framework 4.8, C# 7.3, 1.1.0.0. SHA-256 **7D05CF7B2C3226E69A192B22CDBB3FC60D92CADE45C8DD56C615620FB8FB00EB**. Same verified ZIP as the first G. Compared to 92c5339 only EngineerTrial.cs changed in production. The same four planning methods as [F](README.md) changed among 7,947 declarations in the compiled comparison. Earlier G timings remain on 92c5339. The corresponding observations concern sessions without Follow.

* Visual Studio MSBuild Rebuild passed, zero warnings and errors. Windows Engineer 271, 23 packaged Driver and Strategy cases, 17 Engineer cases, arbitration, 14,629 recorded samples and Strategy 865 plus 14,976 comparisons passed. Compiled WPF and packaged checks passed with the same G counts above.
* Plan-G reproduced the t=900 s failure on 92c5339 and passed all 19 assertions on 38e6169. Independently recompiled the full fixture set. Safety-G 14/14, Drive-G, Off-G and four Gap-G variants, both Pause-G reads, self, synthetic day and the three recorded segments replicated their scoped results. The three rank phases again had no stale reads, five returns each. Flags-G failed again on 32 of 32 decoder calls with no count or limit mismatch. No connected, imported schedule or live latency claim.

**Additional Plan-G and Reset-G attempts**. On 38e6169 the compiled WPF import passed the same 11 assertions as [F](README.md) independently, including the saved original, refused unpreviewed change, inactive Live and unavailable pace. On R02 both seeded report and preview pairs were invalidated. No stale dismissal at 73230. Six visible and separately dismissed entries, 7,033 reduced callbacks, 500 inactive and zero stale reads. The same limits on synthetic identity, live workflow and pre-green ending apply.

### Drive-G handover · original 92c5339 and FCF5D7A3 package

Same uninterrupted 1× pass, 23:47:57–00:32:43 UTC across midnight, 19–20 December. Stop before rollover. Handover capture 00:26:36.060–00:32:42.625, 517 columns, 397 unique joins within the extract, median 0.704 s and max 1.953 s. Matched frames 136424 / 2378.069 through 154034 / 2684.893. The last joined sample precedes 2686. No player, camera or rank discrepancy on joins. Maximum measured difference to indexed fuel 0.5562 L. One event, one entry, two active users. Only settings changed at shutdown.

* Preview 140537 / 2449.102. Apply sampled by 141787 / 2470.636. Report 5.528183 L and 3.07 L/lap, revision 3. Renderer showed 5.5 L at age 21 s and 4.7 L current, then the pit reminder and BOX THIS LAP. Missing fuel at 148742 / 2591.022, lane and one visit at 148792 / 2591.853. The report and burn were present again, revision 4.
* Role loss at 150165 / 2615.902. Camera 10 at 150216 / 2616.754. The H2H renderer reads at 00:31:32.512–.618 and .853–.933 showed the driving view, the read at 33.179–.265 showed reference unavailable. Times are capture bounds only. RETURN showed the new driver with no fuel or race targets. No H2H names, current fuel or raw command in 82 observer columns. No Ahead or Leader indices in 81 Held columns.
* The name and active identifier changed together in the sample at 150419 / 2621.923. Blank lane, stops and confirmation on that column. One visit and the same confirmed pair at 150474 / 2622.836. Exit at 152951 / 2666.286, camera 5 at 153695 / 2678.958. Current rank on the final join.
* Resource sample from 00:01:11 to 00:33:25 includes other work on the machine, capture start and replay stop. 194 checks at roughly ten-second intervals, all Responding. Mean SimHub process CPU 16.4% over eight logical processors. Private memory 462–639 MiB, working set 400–578 MiB, handles 1543–1625. No queue limit, real-time latency or event-length inference.

### Embedded H2H · reproduced defect and package change

Before the role change the embedded Class reference displayed 0:00.00, a 0.0 comparison and zero sectors for the rival behind. At 144832 / 2523.471 the H2H and Engineer target were both index 11 in pit, positive position, no Engineer lap and H2HRace last lap and difference both zero. All 434 driving columns with Behind.Valid in the closing window had no positive Behind lap, and 2,604 empty sector states. The shared output uses zero for an unavailable input. Valid qualifies the timing context only.

The G-only dashboard update uses the existing target cover and positive lap and position tests. State 2 qualifies each sector. A genuine zero difference remains numeric. No change to the shared engines, other packages or navigation. [Binding rules](../../Features/Race_Engineer_Dash_Studio.md#embedded-driver-reference). Original archive and timings remain on their earlier identities.

### Build-G · embedded reference update · 20 December

Source **98078c2d15d3d9303f61cb65f712ba9df42d6259**, including 9f61093 package change. Visual Studio MSBuild 18.12.3 Rebuild Release / Any CPU, C# 7.3, .NET Framework 4.8, assembly 1.1.0.0, no warnings or errors. DLL SHA-256 **7D05CF7B2C3226E69A192B22CDBB3FC60D92CADE45C8DD56C615620FB8FB00EB**, byte-identical to 38e6169. New ZIP SHA-256 **2E8EEE470383480025DBD4C261E878A7B728CB7D4C7F7DDDDE1F69AAADAA722B**. Keep the earlier package as a separate identity. Five definitions differ from A/F, including h2hdelta. No shared package changed.

* Repeated 271 Engineer checks, 23 packaged Driver and Strategy cases, 17 Engineer cases, mask and header arbitration, 14,629 recorded callbacks, compiled WPF and 865 Strategy checks plus 14,976 comparisons passed. **240 new packaged H2H cases passed** with simulated host functions. These exercise missing, pending, valid and equal values. They do not render native FormatString. Driver runner on this exact DLL and corrected F gave one static and seven production passes each, M.policy and R.* skipped in the compiled runner. The separate standard Driver script also rebuilt G with its own MSBuild invocation and explicit SimHub path (AAE5EE3998ED743B18A47271E757DFCDCD4C0B53D927C90B93E19A8F0AA31726). Same result. That binary was never installed.
* All 79 expected changed values against the reviewed F archive matched, including the original 18. The additional 61 are 22 each in Race and Track and 17 in Delta. Other JSON, widgets and resources preserved. 274 properties, 20 local actions and 373 distinct expressions. Layout check passed 17 screens, 528 items and five widgets. All nine archive checks, 14 audit tests and manifest versions passed. Advisory contracts exited 1 with the same six error groups, 23 warnings, 16 informational groups. Dashboard-only change. Reuse the exact DLL probes above. Require fresh renderer evidence on this package.

### Build-G · 20 December · role boundary

Source **d58a7a9660ce0f335c9a1ea0f5bb1dd8c20d0f5c**, DLL SHA-256 **0811A714521B2E97084ADCC3DE90CE3BE17AF7F7D94E54E8C6FD317D46947545**, archive **2E8EEE470383480025DBD4C261E878A7B728CB7D4C7F7DDDDE1F69AAADAA722B**. Visual Studio MSBuild 18.12.3 Rebuild Release / Any CPU, .NET Framework 4.8, C# 7.3, assembly 1.1.0.0, no warnings or errors.

* The only changed method against 98078c2d15d3d9303f61cb65f712ba9df42d6259 in the Framework 4.8 disassembly was EngineerSession.Update (7,947 declarations compared in order). New role changes clear input authority, drafts and cached fuel cues immediately. A changed or missing active identity or changed player withdraws the old projection. Neither case resets the team history. No change to shared learning, timing or command transport. Compare earlier runtime on unchanged paths only. Retest transition timing separately. Preserve prior failures.
* Passed 280 Engineer checks including nine new role cases, 23 packaged Driver and Strategy checks, arbitration, 17 Engineer and 240 H2H simulated expression cases, 14,629 adapter samples, compiled WPF, 865 Strategy checks and 14,976 comparisons. Unchanged archive passed 17 screens, 528 items, five widgets, 274 referenced properties, 20 local actions and 373 expressions. Driver runner had one static and seven production passes with two compiled skips (source-only M.policy and R.*). Keep earlier advisory findings. No claim of a new complete Driver source audit.
* On this DLL the isolated store passed 14/14, Timeline passed Drive, Off and four Gap variants. Both Pause clocks expired and recovered without the old edit. Plan passed 19 checks and 11 WPF import checks. Reset passed the additional 7,033 callback test. Solo self comparison passed. R06 had three separately dismissed entries, two complete lane timings. The synthetic 24-hour case passed 16 substitutions and eight unchanged occupants. RankProbe repeated all three 93,602-frame passes with zero stale reads and five recoveries each. Flags again matched counts and raw limit over 18,920 callbacks and failed on all 32 sampled shared bit decodes (exit 2). No change to #938.

* Repeat of [the Gap-A role test](Runtime.md) on this G DLL returned zero mixed reads before or after projection at all three phases. Independent class and traffic evidence remained available on a role-only transition in the directed regression.

### Build-G · 20 December · expiry with no intermediate callback

Source **db5193b39ed804ffcdf9afba8d84df060c1b529f**, DLL SHA-256 **C8B0D9B9FFB5E43D4E4D5644D9B45CB80243AA20F2C2279FB92BBA4EFCC786B4**, unchanged archive **2E8EEE470383480025DBD4C261E878A7B728CB7D4C7F7DDDDE1F69AAADAA722B**. Release / Any CPU, Framework 4.8, C# 7.3, assembly 1.1.0.0. Visual Studio MSBuild 18.12.3 Rebuild passed without warnings or errors.

* On A and on d58a7a9660ce0f335c9a1ea0f5bb1dd8c20d0f5c the Age test passed when a frozen callback reached Update after 2.1 s. Removing that one callback failed both variants. The getters expired correctly, then an old fuel draft returned and the prior edit token was accepted on renewed publication. Driving at 141749 / 2470.00165 to 141809 / 2471.00204 in Early Stint, observer 55282 / 960.01156 to 55342 / 961.00966 in As Spotter. These inputs exercise the engine, without assuming how SimHub pauses.
* Now Update checks the preceding race observation before replacing it. A stale observation uses the existing interrupted-coverage path, even if the new clock advances. Stale display alone withdraws edit authority without discarding continuously observed history. Dismissal requires a current lane display, acknowledgement a current message. No new pause mode or control signal. The [two Age runs](Probes/README.md) passed on this DLL. Two frozen and two silent real waits plus eight clock overrides after artificial ageing. No previous draft or successful stale edit. Short forward seeks during freshness can still appear continuous.
* Against the previous role build above, 71 of 7,947 disassembled declarations differ before normalising compiler-generated closure and lambda ordinals. After that normalisation only EngineerSession.Suspend, Update, DismissPit and Acknowledge differ. Compare the two sources excluding Docs, Tools and Markdown. Retain earlier runtime evidence only for unchanged paths. In particular the Gap-F run started on ed82c7d, before this change.
* Repeated 288 Engineer checks, 23 packaged Driver and Strategy cases, mask and arbitration, 17 Engineer and 240 embedded checks, 14,629 adapter samples, compiled WPF and 865 Strategy checks plus 14,976 comparisons. All passed. The exact assembly Driver runner again passed eight with the two source-only skips. Archive passed 17 screens, 528 items, five widgets, 274 properties, 20 actions, 373 expressions. Earlier advisory failures remain open.
* Safety 14/14. Drive, Off, all four Timeline interruptions, three complete role sweeps (zero mixed reads), Solo self, Reset including populated predecessor, Plan 19 plus 11 import checks, 24-hour synthetic continuity and R06 three distinct dismissals passed. All three full rank sweeps passed again with zero stale reads and five recoveries each. Flags failed again on the shared interpretation, 32 of 32 read as repair, zero furled. Zero raw count or limit mismatches over 18,920 callbacks. No live soak or deduction of penalty thresholds.
