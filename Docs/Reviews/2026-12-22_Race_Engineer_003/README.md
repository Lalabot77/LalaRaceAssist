# TASK 003 — RACE ENGINEER — Dashboard Refinement

**003A · Detail Screen Visual Review**  ·  22 December 2026  ·  UKSIM  ·  OWNER REVIEW  ·  [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904) / [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)

**Start with 01 · Race Plan**  —  [A · Original](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/01/A-race-plan.png)  ·  [B · Current G](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/01/B-race-plan-illustrative.png)  ·  [B · Race Overview](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/01/B-race-overview-illustrative.png)

Can the engineer read remaining time, stops left and target stint duration without leaving the plan? G puts time on Race Overview. The other two summary values are missing. Review the original arrangement first. The implemented Overview remains the styling reference. No screen change is authorised here.

<a id="images"></a>

## Individual PNGs

Tap the screen name for notes. A and B open individual image files. Copy an image link to share that view in ChatGPT. All B values are illustrative. Screen 04 shares the Weather destination and 13 shares the pit design.

|Screen|A · v0.2|B · SimHub|
|---|---|---|
|[01 Race Remaining / Race Plan](#screen-01)|[p9](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/01/A-race-plan.png)|[Race Plan](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/01/B-race-plan-illustrative.png) · [Race Overview](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/01/B-race-overview-illustrative.png)|
|[02 Estimated Stint Remaining](#screen-02)|[p10](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/02/A-stint.png)|[G](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/02/B-stint-illustrative.png)|
|[03 Track / Air Temperatures and Weather](#screen-03)|[p11](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/03/A-weather.png)|[G](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/03/B-weather-illustrative.png)|
|[04 Track Conditions and Map](#screen-04)|[p12](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/04/A-track-map.png)|[Weather destination](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/04/B-weather-destination-illustrative.png)|
|[05 Racing Ahead](#screen-05)|[p13](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/05/A-ahead.png)|[G](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/05/B-ahead-illustrative.png)|
|[06 Our Car / H2H](#screen-06)|[p15](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/06/A-h2h.png)|[Our Car](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/06/B-our-car-illustrative.png) · [Race](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/06/B-race-illustrative.png) · [Track](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/06/B-track-illustrative.png) · [PB / Delta](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/06/B-pb-delta-illustrative.png)|
|[07 Racing Behind](#screen-07)|[p14](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/07/A-behind.png)|[G](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/07/B-behind-illustrative.png)|
|[08 Class Leader / Leaderboard](#screen-08)|[p16](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/08/A-class.png)|[G](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/08/B-class-illustrative.png)|
|[09 Estimated Fuel and Stint](#screen-09)|[p17](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/09/A-fuel.png)|[G](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/09/B-fuel-illustrative.png)|
|[10 Fuel Confirmation](#screen-10)|[p18](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/10/A-confirmation.png)|[G](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/10/B-confirmation-illustrative.png)|
|[11 Next Pit Stop](#screen-11)|[p19](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/11/A-pit.png)|[G](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/11/B-pit-illustrative.png)|
|[12 Adjust Pit Plan](#screen-12)|[p20](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/12/A-adjust.png)|[G](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/12/B-adjust-illustrative.png)|
|[13 Automatic Pit Screen](#screen-13)|[Pit p19](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/13/A-pit-reference.png)|[Overlay](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/13/B-automatic-illustrative.png)|
|[14 Traffic and Graphical Widget Gallery](#screen-14)|[p21](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/14/A-gallery.png)|[±5 s](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/14/B-traffic-5s-illustrative.png) · [±25 s](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/66be73e1b83ec442b75b2f68e1b5d48d788fcede/Docs/Reviews/2026-12-22_Race_Engineer_003/14/B-traffic-25s-illustrative.png)|

[Capture method and limits](#evidence) · [Brief v0.2](../../Product/Race_Engineer_Technical_Briefing_v0.2.pdf) · [Overview v0.3](../../Product/Race_Engineer_Overview_Technical_Briefing_v0.3.pdf) · [HMI](../../Product/Lala_HMI_Design_Standard.pdf)

## Reading the comparisons

**Use the implemented Overview as the visual reference.** Carry forward its dark cards, title bands, Roboto hierarchy and restrained outlines. Keep actual values white, estimates labelled, manual selections distinct and missing data explicit. A styling pass covers typography, contrast and spacing. Restoring the brief’s arrangement, changing routes or adding controls requires a separate screen decision. No proposals below have been implemented.

The binding names below use the `LalaLaunch.RE.` prefix unless another owner is named. Actions and routes describe the **original G definition**. The shared detail foreground keeps RETURN at the upper right. It goes home, including from H2H. The message target acknowledges an episode. On ordinary pages the banner occupies the title area. Class and H2H use the full body width. Other ordinary pages carry the strip. Confirm cancels its draft on either exit.

<a id="screen-01"></a>

## 01 · Race Remaining / Race Plan

[A · Design](01/A-race-plan.png)  ·  **B** [Race Plan](01/B-race-plan-illustrative.png) · [Race Overview](01/B-race-overview-illustrative.png)  ·  [Index](#images)

The four lines contain run number, driver, engineer, laps, local start and fuel/tyre intent. The first is cyan. The separate Race Overview holds time left, entry, points, observed trips and estimated pit lap. Observed trips cannot answer “How many stops are left?”

- **Bindings and controls** — Race opens Race Plan. Its footer opens Race Overview, which links back to the plan or across to Class. Both return home. `RE.Run1…4` are formatted strings. `RaceRemaining` already exists and `Stops` counts visits. A held run can lose its timing.
- **Dashboard** — Use the approved three summary cells, four-row table and four lower panels as the reference. Apply the Overview title bands, number alignment and source labels. Keep the existing Race Overview link and engineer assignment accessible.
- **Data and behaviour** — The clock can be rebound. Separate, validity-aware row fields are needed for reliable columns. Confirm forecast ownership for stops left, target duration, per-stop box/loss, tyre and driver summaries and class/overall catch projections. Current pit loss cannot populate every row. Never infer encounters from race order alone.

<a id="screen-02"></a>

## 02 · Estimated Stint Remaining

[A · Design](02/A-stint.png)  ·  **B** [G](02/B-stint-illustrative.png)  ·  [Index](#images)

Seven stacked rows show remaining time, elapsed seconds, laps, three-lap pace, average, best and points gained. The driver/stint header, progress bar, tyre endurance, continuous/total driving and three reference rows are absent.

- **Bindings and controls** — Stint opens directly. `StintRemaining`, `StintElapsedSec`, `StintLaps`, `LastThreeSec`, `StintAverageSec`, `BestSec` and `StintPoints` supply the rows. No comparison selector.
- **Dashboard** — Use clock and lap formats, group the three pace values and distinguish partial observation with `StintPartial`. Keep the brief’s comparison order.
- **Data and behaviour** — Qualify progress and driver history. Expose prior stint, that driver’s previous stint and team best only after three eligible laps. Verify continuous time and tyre evidence separately. A trip through the lane cannot establish tyre age.

<a id="screen-03"></a>

## 03 · Track / Air Temperatures and Weather

[A · Design](03/A-weather.png)  ·  **B** [G](03/B-weather-illustrative.png)  ·  [Index](#images)

Three rows occupy the upper half. Air precedes track, then surface. The four weather panels, trends, wind, humidity, sky, sim time and daylight event are missing.

- **Bindings and controls** — Both weather-related header taps open Weather. `AirC`, `TrackC` and `Surface` are bound. `Overview.Weather` already combines surface with a bounded precipitation percentage when available. No drill-down.
- **Dashboard** — Return to track-first order, explicit °C and the four agreed groups. Use the existing qualified rain summary where suitable.
- **Data and behaviour** — Verify available native weather sources before adding exports. Trend history, intensity classification, local sunrise/sunset timing and change alerts need qualified inputs and state. Never extrapolate a forecast from a single sample.

<a id="screen-04"></a>

## 04 · Track Conditions and Map

[A · Design](04/A-track-map.png)  ·  **B** [Weather destination](04/B-weather-destination-illustrative.png)  ·  [Index](#images)

**Missing page.** B is the same Weather render as 03. It contains temperature and surface only. There is no map object, wind arrow, rubber description, class strength, class count or on-track count here.

- **Bindings and controls** — Conditions points to Weather. No static/dynamic switch or map screen ID exists. `TrackC` and `Surface` can be reused.
- **Dashboard** — Retain the map above the conditions cells, with double width for rubber. Use the native map tools only after checking the reference car.
- **Data and behaviour** — A distinct destination and switch require dashboard work. Verify team highlighting with another camera target, map orientation and native fields. Qualify counts outside pits/garage and class strength with their data owners before requesting missing exports.

<a id="screen-05"></a>

## 05 · Racing Ahead

[A · Design](05/A-ahead.png)  ·  **B** [G](05/B-ahead-illustrative.png)  ·  [Index](#images)

A positive class gap, identity, last lap, coloured pace delta and fight estimate sit above a separate nearest-track line. In B, #23 is the rival while #14 is the nearest car. The comparison grid, ratings, stint and service history are absent.

- **Bindings and controls** — Ahead opens directly. `Ahead.Line/Name/Class/LastLap/PaceDeltaSec/FightLaps` and `Track.Ahead1.Line` feed different rows. There is no Race/Track selector.
- **Dashboard** — Use the agreed summary and comparison grid. Keep the plus sign neutral and positive rival-minus-team pace green. Label the physical row as all classes.
- **Data and behaviour** — A same-class physical selector needs verified identity and lap relationship. Qualify rival three-lap/stint/best references, rating differences and service history. Withdraw on rank loss or swap and leave unknown tyres blank.

<a id="screen-06"></a>

## 06 · Our Car / H2H

[A · Design](06/A-h2h.png)  ·  **B** [Our Car](06/B-our-car-illustrative.png) · [Race](06/B-race-illustrative.png) · [Track](06/B-track-illustrative.png) · [PB / Delta](06/B-pb-delta-illustrative.png)  ·  [Index](#images)

Our Car first shows entry, driver, points, role and lane. The separate full-width black H2H widget has three six-sector views. The illustrated integrated title selector, right strip and bottom fight/stint-best cells are missing.

- **Bindings and controls** — Our Car links to Current Stint and H2H. Tapping the widget cycled **Class → On Track → Delta** in WPF. Delta shows all-time and session best. RETURN goes home. `Driving` gates the reference, with `H2HRace`, `H2HTrack` and `LapRef` feeding the embedded widgets.
- **Dashboard** — Keep the native aspect ratio and show which mode a tap selects. Frame the widget with Overview styling. Retain the entry and stint information when reviewing the original arrangement.
- **Data and behaviour** — Check existing fight fields and `Overview.Delta` before adding anything. A qualified last-lap comparison must say so. Observer H2H and continuous live stint-best delta need independent validation. Do not bypass the driver gate or sector state checks.

<a id="screen-07"></a>

## 07 · Racing Behind

[A · Design](07/A-behind.png)  ·  **B** [G](07/B-behind-illustrative.png)  ·  [Index](#images)

The same seven rows as Ahead show the lower-ranked rival and nearest physical car. In B, #44 trails by 3.8 s and its faster pace is red. #63 is a separate physical threat. No pace matrix, ratings, tyre age or stop history.

- **Bindings and controls** — Behind uses `Behind.*` and `Track.Behind1.Line`. There is no same-class Track toggle. RETURN goes home.
- **Dashboard** — Mirror 05. Keep negative distance neutral. Distinguish an unfavourable closing rival from a favourable widening gap without relying on colour alone.
- **Data and behaviour** — Share the verified comparison and service sources with 05. A closing estimate requires valid pace and separation. Check lapped cars, out-laps, absent targets and driver swaps before enabling the alternate mode.

<a id="screen-08"></a>

## 08 · Class Leader / Leaderboard

[A · Design](08/A-class.png)  ·  **B** [G](08/B-class-illustrative.png)  ·  [Index](#images)

Eight full-width rows retain P1 and a white team row. Rank, car, driver, gap, last, average three, delta and state are present. Team name, stint laps and the mode selector are absent.

- **Bindings and controls** — Leader and Race Overview open Class. `Board1…8` supply cells and `BoardNUs` identifies our car. Rows have no tap targets. RETURN goes home.
- **Dashboard** — Keep the pinned leader, team emphasis and readable full width. Align signed times, label delta scope and reserve the agreed selector position.
- **Data and behaviour** — Physical ordering, stint laps and selected-rival detail need trustworthy per-entry data and a routing decision. Keep rank withdrawal, unique P1 and team identity through swaps. Confirm drill-down return behaviour first.

<a id="screen-09"></a>

## 09 · Estimated Fuel and Stint

[A · Design](09/A-fuel.png)  ·  **B** [G](09/B-fuel-illustrative.png)  ·  [Index](#images)

Fuel with source, adopted burn, reserve, three modes, estimated reach, pit lap and target are visible. The original per-mode ranges, time to pit and last-confirmation panel are missing.

- **Bindings and controls** — Fuel opens directly. `Push/Normal/Save` change the local mode. `Mode`, `Reach`, `PitLap`, `Target` and `Reminder` drive feedback. UPDATE opens Confirm with Preview.
- **Dashboard** — Restore the grouped cards. Keep a clear selected state and distinguish estimates from manual selections. Reuse `BurnSource`, `Confirmed`, `AgeSec` and `StintRemaining` when valid.
- **Data and behaviour** — Separate simultaneous mode ranges need qualified projections. The reminder currently uses 1,200 seconds when unmeasured. Configurability requires a settings decision. Keep estimates out of driver learning.

<a id="screen-10"></a>

## 10 · Fuel Confirmation

[A · Design](10/A-confirmation.png)  ·  **B** [G](10/B-confirmation-illustrative.png)  ·  [Index](#images)

Last manual quantity and age, draft litres and burn, reload, Apply and the current pair are visible. The approved post-edit laps/time preview is absent. The two step controls sit below each value.

- **Bindings and controls** — Fuel → Preview → Confirm. `PreviewFuel` and `PreviewBurn` change by 1 L and 0.1 L/lap. DISCARD / RELOAD refreshes the draft. Apply commits locally. RETURN and WIDGETS both invoke Cancel when leaving.
- **Dashboard** — Keep the large signed steps, make Apply visually dominant and clearly separate draft from current. Format age as time and retain Reload.
- **Data and behaviour** — A draft-aware reach/time prediction requires a qualified preview source. Never show current reach as the effect of an unapplied edit. Retain expiry, progress correction and cancellation on exit.

<a id="screen-11"></a>

## 11 · Next Pit Stop

[A · Design](11/A-pit.png)  ·  **B** [G](11/B-pit-illustrative.png)  ·  [Index](#images)

Fuel, compound, tear-off, fast repair, box and total loss are present. The target lap/time, predicted class exit, setup row and three-car exit briefing are absent. Adjust sits at the bottom.

- **Bindings and controls** — Pit binds `FuelAdd`, `Tyres`, `TearOff`, `RepairAvailable/Repair`, `BoxSec`, `LossSec` and `ServiceAction`. Fuel, tyres and clear/select are active. Tear-off and repair are readouts here. Adjust opens 12.
- **Dashboard** — Restore the title action and grouped service cells, retain LOCAL PLAN and use existing pit lap/time only when valid. Separate the clear action from navigation.
- **Data and behaviour** — Verify setup availability by role and qualify class exit neighbours, gaps, rejoin timing and warning triggers. A class position prediction cannot identify physical traffic. No simulator commands.

<a id="screen-12"></a>

## 12 · Adjust Pit Plan

[A · Design](12/A-adjust.png)  ·  **B** [G](12/B-adjust-illustrative.png)  ·  [Index](#images)

The header repeats Next Pit Stop. Fuel and tyres share the top row, ±1 L sits below, then tear-off and repair. Combined box/loss replace the illustrated lane, tyre and refuel breakdown.

- **Bindings and controls** — Adjust uses `ZeroMax`, `AddDown/Up`, `Tyres`, `TearOff`, `Repair` and `ToggleServices`. Changes are immediate and local. NEXT PIT STOP returns to 11. RETURN goes home without undoing intent.
- **Dashboard** — Use the distinct Adjust title and four equal service controls. Make ZERO and MAX effects obvious. Keep repair unavailable when unverified.
- **Data and behaviour** — Separate ZERO/MAX targets may need explicit actions. A verified component breakdown must use the applicable sequential or concurrent service rules. Avoid summing overlapping operations.

<a id="screen-13"></a>

## 13 · Automatic Pit Screen

[A · Pit reference](13/A-pit-reference.png)  ·  **B** [Overlay](13/B-automatic-illustrative.png)  ·  [Index](#images)

**Shared reference.** Pages 19 and 22 specify the pit detail or an adaptation. There is no independent automatic-screen drawing. B shows the opaque pit overlay content with DISMISS in place of Adjust, no RETURN and an empty top-right area.

- **Bindings and controls** — The trigger requires `AutoPit` and `PitPopup`. A lane visit opens the enabled overlay. `DismissPit` suppresses it for that visit. Fuel, tyre and service toggles remain. The WIDGETS caption has no parent gallery action here.
- **Dashboard** — Keep the 11 service hierarchy, mark automatic context clearly and retain a prominent, separate DISMISS. Review the inactive gallery cue.
- **Data and behaviour** — No new trigger is needed for a visual pass. Exit/setup gaps follow 11. Verify lane entry, message priority, dismissal, repeat visits and first paint on a matched host before acceptance.

<a id="screen-14"></a>

## 14 · Traffic and Graphical Widget Gallery

[A · Design](14/A-gallery.png)  ·  **B** [±5 s](14/B-traffic-5s-illustrative.png) · [±25 s](14/B-traffic-25s-illustrative.png)  ·  [Index](#images)

**Gallery missing.** Both images show the existing all-class list, scaled bars and shared ladder. At ±5 s distant entries read OUTSIDE SCALE. At ±25 s nearby labels disappear under OUR CAR, including part of the threat indication. The left list still identifies the cars.

- **Bindings and controls** — WIDGETS opens Traffic on eligible parents. The scale action and ladder title use `TrafficScale` with `WideTraffic`. `Track.Ahead/Behind1…5` drive rows and `Bar1…10` drive the strip. RETURN goes home. There is no four-way selection or persisted choice.
- **Dashboard** — Preserve both scales, true gap positions and the central team marker. Review an explicit way to read overlapping labels before moving any marker. Retain four gallery columns as the design target.
- **Data and behaviour** — Choosing an Overview widget needs an agreed local state contract. Pit-exit/rejoin and class-progress options need validated prediction and history sources. Keep threat ordering and verified physical traffic independent of class rank.

<a id="evidence"></a>

## Evidence and limits

- **Baseline** — [G 46c822d5](https://github.com/Lalabot77/LalaRaceAssist/commit/46c822d552b8cf98435c49c92ca9419244d6be71) on [#968](https://github.com/Lalabot77/LalaRaceAssist/pull/968), dependent on [#956](https://github.com/Lalabot77/LalaRaceAssist/pull/956) at `24f3e4af`. Both retain their production holds. Accepted main at inspection was `f3256495`. Dashboard archive SHA-256 `2E8EEE470383480025DBD4C261E878A7B728CB7D4C7F7DDDDE1F69AAADAA722B`.
- **A** — Original vector illustrations rendered directly from the indicated PDF page at 2400 × 1600. Page 15 precedes 14 here to follow the Overview. The brief illustrates one H2H mode and both scales in the gallery. Page 22 describes automatic behaviour over an alert example. Page 19 supplies its pit reference.
- **B** — Licensed SimHub 9.13.11, Dash Studio inspection and WPF rendering in Live mode with no game data. A disposable copy of G used fictional inputs in the native expressions. The layout, groups, fonts and embedded components came from the archive. Editor placeholders and historic examples were unsuitable for this complete populated set. Each capture retains the 1620 × 1080 dashboard pixels from a 1920 × 1080 frame with a 48 px provenance strip below. The native canvas is 1200 × 800. Values across examples are independent and do not constitute a race record.
- **Test-only changes** — Separate template identity, idle eligibility, capture order and invisible advance target. Plugin actions were disconnected. The overlay was exposed as a page and the wide view used a second copy of the same strip with the scale input fixed. Class, On Track and Delta were cycled in the native widget. The same Weather frame documents both routes. No replacement artwork or production dashboard edits.
- **Environment** — UKSIM's pre-existing LaunchPlugin 1.1.0 DLL SHA-256 `12A6A9B4790DAACA08ADED688182EF31A2D080E380FE7B5C2990E16125904B45` differs from the [tested G laptop build](../2026-12-19_Race_Engineer_002/002E-G-Resume.md). Nine of twelve installed template files matched G. The three H2H child files differed. Captures used G copies for all three. Host closed in Live, temporary template removed, 51 protected files matched preflight after restoration. No replay or deployment.
- **Verification** — No compilation or logic suite for evidence-only work. Archive audit and Engineer dashboard contract checks passed on G, covering 17 root screens, 528 root items and five packaged widgets. PNGs, metadata, crops and links checked. Rendering is visual evidence only. Real publication, button side effects, automated entry, first paint, stale/zero values, reconnects, crew authority, tablet touch and endurance remain unverified here. Preserve [002 acceptance gates](../2026-12-19_Race_Engineer_002/002D.md).
- **Scope** — Review branch only. Revisit image retention before any future integration. Exclude these files from distribution. No merge, release or behaviour change.

[Native construction](../../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md) · [Maintenance](../../Features/Race_Engineer_Dash_Studio.md) · [Field ownership](../../Subsystems/Race_Engineer.md) · [Package](../../../Dash%20Files/Lala-Race%20Engineer.simhubdash) · [Back to images](#images)
