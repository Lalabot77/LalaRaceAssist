# Race Engineer dashboard · Consolidated briefing v0.4

**Draft for owner review · 23 December 2026 · UKSIM · TASK 003E · #904 / #1014**

[Illustrated draft PDF](Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.pdf) · [Mobile index](../Reviews/2026-12-23_Race_Engineer_003E/README.md) · [Owner decisions](../Reviews/2026-12-23_Race_Engineer_003D/Owner-Decisions.md) · [Binding audit](../Reviews/2026-12-23_Race_Engineer_003E/Audit.md)

## Authority and reading order

The written 003D decisions supersede conflicting artwork, including draft fuel controls, pit timing rows, the Wide gallery column and combined Pit Exit / Rejoin. Keep [Overview v0.3](Race_Engineer_Overview_Technical_Briefing_v0.3.pdf), [003B](Race_Engineer_003B.md), [003C](Race_Engineer_003C.md) and [v0.2](Race_Engineer_Technical_Briefing_v0.2.pdf) for unaffected scope. See the [HMI standard](HMI_Design_Standard.md) for RETURN B and alert style 2.

Read the design intent first, then the implemented behaviour and the acceptance boundary. 003E captures use the licensed native renderer with illustrative inputs. Other plates are 003D offline previews. Neither proves telemetry availability. See the [field matrix](../Reviews/2026-12-23_Race_Engineer_003E/Matrix.csv) and [catalogue](../Reviews/2026-12-23_Race_Engineer_003E/Catalogue.md). A dash means unavailable. White is neutral, cyan marks controls, violet estimates and amber cautions. Negative rival pace warns of a faster competitor. Negative team lap delta favours our car. Gap signs indicate direction.

## Navigation and screen states

### 00 · Overview

**Design.** Keep the 1200 × 800 grid. The four header tiles open 01–04. Six main tiles open 05–09 and 11. WIDGETS opens 14. The strip header changes Live Traffic scale.

**Implementation.** The linked header covers all four Overview taps during a message. BOX THIS LAP wins, then FUEL UPDATE REQUIRED, then eligible traffic and timed pit advice. Acknowledge affects this message. Its cause may remain.

**Boundary.** Compact REAL is UTC HHmmZ. SIM is simulation HHmm. Detail clocks reuse EngineerClock wherever selectors leave room. The mask spans 1200 pixels here and 903 on detail pages. Check alert priority, acknowledgements and restoration on hardware.

[![Overview · native illustrative capture](../Reviews/2026-12-23_Race_Engineer_003E/00.jpg)](../Reviews/2026-12-23_Race_Engineer_003E/00.jpg)

### 01 · Race Plan

**Design.** Read the current run and three upcoming runs across the four rows. Keep driver and engineer separate. Tap RACE REMAINING to open the original Race view. RETURN goes home.

**Implementation.** Structured Plan.Row1–4 show driver, engineer, local start, fuel intent, tyres, box and loss. The current cursor supplies remaining planned stops, planned duration and the next assignments. NOW identifies a working estimate. Timing holds remove start times.

**Boundary.** Offset compares the forecast end including service with the matching original run. Withhold it during a hold or in lane. Keep visits, trial and original separate. No lapping forecast or remaining-race optimisation.

[![Race Plan · native illustrative capture](../Reviews/2026-12-23_Race_Engineer_003E/01.jpg)](../Reviews/2026-12-23_Race_Engineer_003E/01.jpg)

### 02 · Current Stint

**Design.** Read elapsed time, estimated time remaining, completed laps and estimated progress. Check team incidents against the next verified threshold and the count accrued this stint.

**Implementation.** The large shared clocks remain. Points keeps an unknown denominator. StintPoints, eligible average, last three and best use Engineer history. An unknown team limit stays unknown even when an event disqualification limit exists.

**Boundary.** Previous, same-driver and best team comparisons use qualified history. Current minus reference is green below zero and red above. Suppress time across gaps and mixed-driver selection. Seat time, verified thresholds and tyre age remain open.

[![Current Stint · native illustrative capture](../Reviews/2026-12-23_Race_Engineer_003E/02.jpg)](../Reviews/2026-12-23_Race_Engineer_003E/02.jpg)

### 03 · Weather

**Design.** Use six cards. Track and air temperatures share the top-left card. Current rain intensity and surface share the other. Wind and humidity follow. Sunrise and sunset use the bottom left and right.

**Implementation.** Temperature is °C. Valid Telemetry.Precipitation and RelativeHumidity fractions become percentages. Surface is separate from intensity and forecast probability. WindVel becomes km/h and WindDir becomes numeric degrees.

**Boundary.** The host path and published units are documented in the audit. In-session availability and the direction convention still need comparison to the simulator. No wind arrow. Trends and solar times require simulation-dated sources.

[![Weather · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/03.png)](../Reviews/2026-12-23_Race_Engineer_003D/03.png)

### 04 · Track Map

**Design.** Tap the map to switch between static and driver-heading displays. Keep temperature and surface at lower left, actual on-track count at lower right and rubber state across the width.

**Implementation.** EngineerCircuit retains both native generated-map objects. The heading view requires Driving. The static observer view warns that the marker is unverified. Wind stays numeric. The offline plate reserves the map area for the host.

**Boundary.** Camera independence of the native cursor needs a moving session. SOF and cars on track remain unavailable. Neither an entry total nor ten spatial slots proves active car count.

[![Track Map · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/04.png)](../Reviews/2026-12-23_Race_Engineer_003D/04.png)

### 05 · Racing Ahead

**Design.** RACE follows the effective class competitor ahead. TRACK requests the nearest physical same-class car. Read a positive distance as ahead, not as an advantage.

**Implementation.** RACE pace compares eligible last-three averages before rounding. Negative rival minus team is red. Fight retains its independent blended closing model. Observed entries include drive-throughs. Ratings and fallback laps since pit require a matched Opp.Ahead1.

**Boundary.** The first physical slot is shown only when its index and number match a verified class subject. Otherwise TRACK withholds it. No search through unknown-class cars. A service visit does not prove tyre age.

[![Racing Ahead · native illustrative capture](../Reviews/2026-12-23_Race_Engineer_003E/05.jpg)](../Reviews/2026-12-23_Race_Engineer_003E/05.jpg)

### 06 · Our Car / H2H

**Design.** Use RACE, TRACK or PB. Tap the black reference area for the existing full view. Tap the centre comparison to open 02. Outer cards show closing estimates.

**Implementation.** The original H2H children and expanded wrapper are retained. The centre compares the last lap with eligible stint best. Negative is beneficial here. The preview deliberately shows the unavailable driver reference.

**Boundary.** Driving remains the gate. A player reference cannot safely stand for an observed team. Observer comparisons and genuine live stint-best deltas remain separate work.

[![Our Car / H2H · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/06.png)](../Reviews/2026-12-23_Race_Engineer_003D/06.png)

### 07 · Racing Behind

**Design.** RACE follows the effective class competitor behind. TRACK has the same physical qualification rule as 05. The gap behind is negative.

**Implementation.** Rival minus team pace below zero is a faster pursuer and is red. A fight appears only with a current same-lap gap, closing direction and an existing valid FightLaps value. Rank changes invalidate the matched service and rating readouts.

**Boundary.** Compare the raw eligible threes, independently of the eight-row window. Observed entries describe witnessed visits only. Retain the matched Opp.Behind1 fallback. No delta from rounded strings.

[![Racing Behind · native illustrative capture](../Reviews/2026-12-23_Race_Engineer_003E/07.jpg)](../Reviews/2026-12-23_Race_Engineer_003E/07.jpg)

### 08 · Class / Track

**Design.** CLASS pins P1 in purple and separates it from the window. The team appears once in white. TRACK shows all classes, five ahead and five behind, around a white team row.

**Implementation.** EngineerDisplay.Window redistributes at the edges. P2 permits six following cars. Signed gaps use minutes from 60 seconds. Board provides last, eligible three-lap average, comparable delta and PIT or OUT. Physical names need a matching Car slot. Rank requires native confirmation.

**Boundary.** CLASS shows matched team labels, observed stint laps and raw three-lap comparisons. PB, PEN and unverified physical pace remain open. Selection needs a stable identity and revalidation.

[![Class / Track · native illustrative capture](../Reviews/2026-12-23_Race_Engineer_003E/08.jpg)](../Reviews/2026-12-23_Race_Engineer_003E/08.jpg)

### 09 · Fuel and Stint

**Design.** Keep target burn in the title. Select PUSH, NORMAL or SAVE. Fuel, burn, pit reserve and UPDATE open 10 with Preview. The active choice has a cyan outline.

**Implementation.** PUSH, NORMAL and SAVE show simultaneous reach using the same reserve and pit fraction. Selection still governs the target lap and time. Zero remains measured. The original manual report supplies its lap during this session. Age and reminder retain their meaning.

**Boundary.** Without measured fuel, a missing report or age of at least 1200 seconds can trigger Reminder. No substituted burn band. A moving anchor cannot recover the original report lap after reload.

[![Fuel and Stint · native illustrative capture](../Reviews/2026-12-23_Race_Engineer_003E/09.jpg)](../Reviews/2026-12-23_Race_Engineer_003E/09.jpg)

### 10 · Fuel controls

**Design.** Owner target B has immediate ±1 L, ±0.1 L/lap and ±5 percentage point reserve edits from 0 to 30% of one lap. Only an explicit fuel confirmation should record a report. Reserve alone must not reset age.

**Implementation.** Current safe fallback uses a revision-bound draft. Burn displays two decimals. Inherited reserve is read-only. RELOAD starts a fresh preview. APPLY explicitly confirms. RETURN and WIDGETS each discard the draft. No ASSUME FULL.

**Boundary.** The existing operation accounts for movement once from the preview observation. It cannot retain live edits or synchronise a local reserve override. Keep Apply and Reload until the full replacement is authorised.

[![Fuel controls · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/10.png)](../Reviews/2026-12-23_Race_Engineer_003D/10.png)

### 11 · Next Pit Stop

**Design.** Four equal rows place services above transit, box and total pit loss, then current setup, then BEHIND / OUR CAR / AHEAD on exit. ADJUST opens 12. RETURN goes home.

**Implementation.** EngineerStop shares local services and toggles. The rule names sequential or simultaneous operation and shows the NEC factor when applicable. Lane loss includes transition. Box includes overhead. Total loss includes both once. Class exit remains the player forecast.

**Boundary.** The Opponents forecast does not consume the Engineer plan. Overall exit, true lane transit and unverified car adjustments remain unknown.

[![Next Pit Stop · native illustrative capture](../Reviews/2026-12-23_Race_Engineer_003E/11.jpg)](../Reviews/2026-12-23_Race_Engineer_003E/11.jpg)

### 12 · Adjust Pit Plan

**Design.** RETURN goes to 11. Service changes take effect locally at once. Four tyres cycle OFF, DRY and WET. Cyan means on, blue wet and grey off. A selected repair remains removable.

**Implementation.** CLEAR ALL removes services. SELECT ALL restores MAX, prior compound and tear-off without selecting repair. ZERO works from MAX. MAX works from finite quantities. ±1 L works only for finite requests. No intermediate MAX on ZERO.

**Boundary.** Modelled tyre and refuel seconds are separate, even when concurrent. Direct ZERO and MAX and a headroom-aware step down remain deferred. Existing MAX decrement uses capacity.

[![Adjust Pit Plan · native illustrative capture](../Reviews/2026-12-23_Race_Engineer_003E/12.jpg)](../Reviews/2026-12-23_Race_Engineer_003E/12.jpg)

### 13 · Automatic Pit

**Design.** When enabled, a genuine lane visit opens the shared service view. The title reads PIT STOP IN PROGRESS. DISMISS affects this visit only. The strip has no WIDGETS exit.

**Implementation.** REVisit switches the timing row to lane elapsed, active box elapsed and estimated time to exit. Player readouts require the current driving subject. PitEngine supplies entry, approach, box, missed-box, leaving and exit phases.

**Boundary.** Use the qualified lane and pit cycle. A latched previous time cannot stand for a new stop. Zero in-box time is valid only while active. The Pit Exit display is temporary. Verify dismissal, next-visit rearm and restoration in SimHub.

[![Automatic Pit · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/13.png)](../Reviews/2026-12-23_Race_Engineer_003D/13.png)

### 14 · Widget Gallery

**Design.** Tap a whole column to select and return home. RETURN preserves the prior selection. Live Traffic contains both ±5 s and ±25 s. Gap Trend replaces the former Wide column. Pit Exit and Class Progress complete the set.

**Implementation.** Live keeps true anchor positions, suppresses conflicting labels and repeats the highest qualified in-range threat. Gap Trend shows current gaps but has no historical samples. Pit Exit uses signed projected neighbours around a fixed marker. Class Progress shows eight board slots and PIT or OUT.

**Boundary.** The lane view temporarily overrides the strip. No synthetic threats or inferred gain. Desired trend order runs oldest to latest across five completed laps, independently reset per target, with breaks for missing observations. Check rapid taps and propagation on physical displays.

[![Widget Gallery · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/14.png)](../Reviews/2026-12-23_Race_Engineer_003D/14.png)

## Automatic assistance and activation

Rejoin Assist remains independent of Pit Exit. The unmodified Alerts child sits inside the original RejoinAssist parent, fitted at 75% by its outer host. The outer Engineer instance requires RE.Driving. An inert shield mirrors the gate to protect underlying touches. No gallery choice selects it. Existing driver cancellation remains external.

The source condition is RejoinAlertReasonCode > 50 with OverlayDashShowRejoinAssist enabled and no changed MsgCxPressed in 20000 ms. The supplied Alerts root, parent and child contain no MsgCx tap button. The existing shared MsgCx action also affects other message engines and pit fault recovery. RE.Acknowledge clears Engineer messages only. No replacement dispatcher was installed. Control Mapper routes MsgCx to the shared action. The 003E probe reproduced blocked central taps with the outer host visible and child inactive. Resolve routing before acceptance.

Live Traffic retains the 270-pixel half range and original signed anchor ticks. Label overlap suppression protects a 37-pixel team half-band and uses 33-pixel separation in upstream draw priority. Pit Exit draws a different road. The upper car has a positive projected gap, the lower a negative one. Labels move closer for smaller gaps and stop at the card bounds. Numeric gaps remain visible. No traffic values substitute for missing predictions.

## Dependency register

All rows require owner review before extending behaviour. Each proposal stays within the existing source owner.

|Area|Owner and source|Smallest change or decision|Guard and acceptance test|
|---|---|---|---|
|00 · Clocks|Engineer settings and original plan instants|Optional zone, local HHmm with zone, date-aware DST. Keep UTC as default.|Test ambiguous and skipped times, day rollover and SIM independence.|
|01 · Plan|Engineer plan and history|Rows, target, service and offset now published. Class and overall lapping still need qualified forecasts.|Check hold and original revision parity. Preserve #929.|
|02 · Stint|Engineer and incident rules|Historical comparisons now published. Verify initial and subsequent incident warnings. Seat time and tyre changes need evidence.|Test counter resets, swaps and missing coverage. Retain #931.|
|03–04 · Venue|Engineer weather and roster views|Add qualified trends, simulation-dated solar events, class SOF and true on-track count. Verify wind convention and map subject.|Test gaps, night rollover, no event, negative °C, spectators and camera changes.|
|05–08 · Identity|Engineer, Opponents, CarSA and LapReference|Raw comparisons, team and observed laps added. Need same-class search, observer H2H, ratings, PB, PEN and drill-down.|Reject stale generation, mismatched user, slot and rank. Test swaps.|
|09 · Reach|Engineer operations and StintFuelMath|All reaches and in-memory report lap added. Draft estimates still need a valid token.|Test each mode, measured zero, reload, conflicts and movement.|
|10 · Live edits|Engineer operations and plugin view|Authorise synchronised local edits, reserve in 5-point steps over 0–30% of one lap, equivalent litres and a dirty state. Only CONFIRM FUEL records fuel, progress and age.|Never write measured fuel or Strategy. Test reserve alone, conflict, movement exactly once, both exits and amber confirmation.|
|11–12 · Services|Engineer and current model|Rule, NEC, lane loss and components added. Need true transit, direct controls, headroom and verified car settings.|Check overlap, transition, overhead, no rate and repair.|
|11–14 · Exit|Engineer projection using Opponents and local model|Add plan-specific overall and class exit, observer phases, uncertainty and verified threat flags. Keep current driver estimates distinct.|Test entry, box, exit, drive-through, stale order, missed box and competing visits. No inferred threat thresholds.|
|14 · Trend|Engineer history keyed by side, entry and generation|Supply five completed-lap gap samples, validity and team gain or loss. Preserve independent series and broken lines.|Test side changes, absent laps, lapping and restarts. No interpolation.|
|14 · Touch|Engineer display state if native pulses fail|Decide device scope and add atomic selection with readback only if host checks show a need.|Test repeated shortest touches, zoom, multiple renderers and restoration after visits.|
|Rejoin · Routing|Alerts and Engineer|Outer driver host blocked covered taps. Authorise a host-only fix that preserves parent cancellation and original widget.|Retest centre and edge, reason 50/51, 20 s suppression and role loss.|

## Source and verification matrix

|Evidence|Result|Limit|
|---|---|---|
|003D bacf39e0 to 003E 0b400570|115 new Engineer fields. 110 directly consumed. Five native definitions changed. No control or layout change.|Installed DLL lacks 122 candidate names, including seven earlier fields.|
|Visual Studio 2022 MSBuild 17.14.60|Release Any CPU, .NET Framework 4.8, C# 7.3. Zero warnings and errors.|Build DLL is separate from the installed DLL.|
|Automated logic|482 Engineer, 23 Driver/Strategy, 240 H2H, 17 lane/weather/pace and masks passed. JS probe covered 207 sites and 120 assertions.|Synthetic WPF and Strategy passed. Driver retains six known #942 cases.|
|Static integration|378 RE references, 441 distinct NCalc expressions, 20 actions. Geometry, routes and original child stable.|Six contract errors outside Engineer. Dynamic references need host checks.|
|Licensed runtime|9.13.11 waiting. Native fixtures, SVG, warnings, touch and 29/29 round trip. Allocation released. Protected files matched.|Blocked central targets. Active driver, spectator, tablet, paired DLL and endurance remain open.|

Property Snapshot list reviewed: yes, all 115 additions inherit CarOppH2H. No new group. Refresh user guide images after acceptance. Retain #903, #904, #919, #929, #931 and #932. Hold #956 and #968. No merge or release.
