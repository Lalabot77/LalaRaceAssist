# Race Engineer dashboard · Consolidated briefing v0.4

**Draft for owner review · 23 December 2026 · UKSIM · TASK 003D · #904 / #1014**

[Illustrated draft PDF](Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.pdf) · [Mobile index](../Reviews/2026-12-23_Race_Engineer_003D/README.md) · [Owner decisions](../Reviews/2026-12-23_Race_Engineer_003D/Owner-Decisions.md) · [Binding audit](../Reviews/2026-12-23_Race_Engineer_003D/Audit.md)

## Authority and reading order

The written 003D decisions supersede conflicting artwork, including draft fuel controls, pit timing rows, the Wide gallery column and combined Pit Exit / Rejoin. Keep [Overview v0.3](Race_Engineer_Overview_Technical_Briefing_v0.3.pdf), [003B](Race_Engineer_003B.md), [003C](Race_Engineer_003C.md) and [v0.2](Race_Engineer_Technical_Briefing_v0.2.pdf) for unaffected scope. See the [HMI standard](HMI_Design_Standard.md) for RETURN B and alert style 2.

Read the design intent first, then the implemented behaviour and the acceptance boundary. The plates use illustrative editor values projected offline from native objects. They establish placement only. A dash means unavailable. White is neutral, cyan marks controls, violet estimates and amber cautions. Negative rival pace warns of a faster competitor. Negative team lap delta favours our car. Gap signs indicate direction.

## Navigation and screen states

### 00 · Overview

**Design.** Keep the 1200 × 800 grid. The four header tiles open 01–04. Six main tiles open 05–09 and 11. WIDGETS opens 14. The strip header changes Live Traffic scale.

**Implementation.** The linked header covers all four Overview taps during a message. BOX THIS LAP wins, then FUEL UPDATE REQUIRED, then eligible traffic and timed pit advice. Acknowledge affects this message. Its cause may remain.

**Boundary.** Compact REAL is UTC HHmmZ. SIM is simulation HHmm. Detail clocks reuse EngineerClock wherever selectors leave room. The mask spans 1200 pixels here and 903 on detail pages. Check alert priority, acknowledgements and restoration on hardware.

[![Overview · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/00.png)](../Reviews/2026-12-23_Race_Engineer_003D/00.png)

### 01 · Race Plan

**Design.** Read the current run and three upcoming runs across the four rows. Keep driver and engineer separate. Tap RACE REMAINING to open the original Race view. RETURN goes home.

**Implementation.** Run1–4 supply plan or working forecast text. LOCAL identifies scheduled starts. NOW marks the current estimate. Follow status comes from the original cursor and held-work text. Fuel and tyre cells describe intent. Live remaining time is separate.

**Boundary.** The table cannot reconstruct actual visits or an original schedule from forecast strings. Stops observed is unsuitable for stops left. Suppress unrecognised rows and unqualified totals. No remaining-race optimiser.

[![Race Plan · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/01.png)](../Reviews/2026-12-23_Race_Engineer_003D/01.png)

### 02 · Current Stint

**Design.** Read elapsed time, estimated time remaining, completed laps and estimated progress. Check team incidents against the next verified threshold and the count accrued this stint.

**Implementation.** The large shared clocks remain. Points keeps an unknown denominator. StintPoints, eligible average, last three and best use Engineer history. An unknown team limit stays unknown even when an event disqualification limit exists.

**Boundary.** Continuous drive, total drive, observed tyre age and all three historical comparison rows need qualified coverage. Current minus reference in seconds is green below zero and red above. Keep partial stints identifiable.

[![Current Stint · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/02.png)](../Reviews/2026-12-23_Race_Engineer_003D/02.png)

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

**Implementation.** Rival pace minus ours below zero is red. Positive pace is green and can mean we are closing. Only qualified FightLaps can show an intercept. Racing ratings and laps since pit require the current Opp.Ahead1 identity, number and rank.

**Boundary.** The first physical slot is shown only when its index and number match a verified class subject. Otherwise TRACK withholds it. No search through unknown-class cars. A service visit does not prove tyre age.

[![Racing Ahead · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/05.png)](../Reviews/2026-12-23_Race_Engineer_003D/05.png)

### 06 · Our Car / H2H

**Design.** Use RACE, TRACK or PB. Tap the black reference area for the existing full view. Tap the centre comparison to open 02. Outer cards show closing estimates.

**Implementation.** The original H2H children and expanded wrapper are retained. The centre compares the last lap with eligible stint best. Negative is beneficial here. The preview deliberately shows the unavailable driver reference.

**Boundary.** Driving remains the gate. A player reference cannot safely stand for an observed team. Observer comparisons and genuine live stint-best deltas remain separate work.

[![Our Car / H2H · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/06.png)](../Reviews/2026-12-23_Race_Engineer_003D/06.png)

### 07 · Racing Behind

**Design.** RACE follows the effective class competitor behind. TRACK has the same physical qualification rule as 05. The gap behind is negative.

**Implementation.** Rival minus team pace below zero is a faster pursuer and is red. A fight appears only with a current same-lap gap, closing direction and an existing valid FightLaps value. Rank changes invalidate the matched service and rating readouts.

**Boundary.** Opp.Behind1 is checked against RE.Behind. A position and number match qualifies a published last-three display only within the current board window. No calculated deltas from rounded display strings.

[![Racing Behind · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/07.png)](../Reviews/2026-12-23_Race_Engineer_003D/07.png)

### 08 · Class / Track

**Design.** CLASS pins P1 in purple and separates it from the window. The team appears once in white. TRACK shows all classes, five ahead and five behind, around a white team row.

**Implementation.** EngineerDisplay.Window redistributes at the edges. P2 permits six following cars. Signed gaps use minutes from 60 seconds. Board provides last, eligible three-lap average, comparable delta and PIT or OUT. Physical names need a matching Car slot. Rank requires native confirmation.

**Boundary.** The illustration shows TRACK. CLASS is linked from the review index. Team labels, rival stint lengths, PB, PEN and unverified physical pace remain blank or dashed. Rows are read-only until stable selection can be revalidated.

[![Class / Track · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/08.png)](../Reviews/2026-12-23_Race_Engineer_003D/08.png)

### 09 · Fuel and Stint

**Design.** Keep target burn in the title. Select PUSH, NORMAL or SAVE. Fuel, burn, pit reserve and UPDATE open 10 with Preview. The active choice has a cyan outline.

**Implementation.** Litres, litres per lap and selected reach come from the same Engineer operation. Preserve measured zero. Only the active reach is published. Confirmed and AgeSec retain their original meaning. The update cue turns amber when Reminder is true.

**Boundary.** Without measured fuel, a missing report or a report at least 1200 seconds old can trigger Reminder. Main alert arbitration still applies. No parallel fuel solver or derived confirmation lap.

[![Fuel and Stint · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/09.png)](../Reviews/2026-12-23_Race_Engineer_003D/09.png)

### 10 · Fuel controls

**Design.** Owner target B has immediate ±1 L, ±0.1 L/lap and ±5 percentage point reserve edits from 0 to 30% of one lap. Only an explicit fuel confirmation should record a report. Reserve alone must not reset age.

**Implementation.** Current safe fallback uses a revision-bound draft. Burn displays two decimals. Inherited reserve is read-only. RELOAD starts a fresh preview. APPLY explicitly confirms. RETURN and WIDGETS each discard the draft. No ASSUME FULL.

**Boundary.** The existing operation accounts for movement once from the preview observation. It cannot retain live edits or synchronise a local reserve override. Keep Apply and Reload until the full replacement is authorised.

[![Fuel controls · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/10.png)](../Reviews/2026-12-23_Race_Engineer_003D/10.png)

### 11 · Next Pit Stop

**Design.** Four equal rows place services above transit, box and total pit loss, then current setup, then BEHIND / OUR CAR / AHEAD on exit. ADJUST opens 12. RETURN goes home.

**Implementation.** EngineerStop shares fuel, compound and CLEAR ALL or SELECT ALL. Local estimates use BoxSec and LossSec. Loss already includes lane loss. The white centre exit card reports the separate player class projection when qualified.

**Boundary.** The class forecast belongs to Opponents. It does not predict the effect of an uncommitted Engineer adjustment. Overall exit, lane transit, setup and rule text stay unavailable where unsupported.

[![Next Pit Stop · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/11.png)](../Reviews/2026-12-23_Race_Engineer_003D/11.png)

### 12 · Adjust Pit Plan

**Design.** RETURN goes to 11. Service changes take effect locally at once. Four tyres cycle OFF, DRY and WET. Cyan means on, blue wet and grey off. A selected repair remains removable.

**Implementation.** CLEAR ALL removes services. SELECT ALL restores MAX, prior compound and tear-off without selecting repair. ZERO works from MAX. MAX works from finite quantities. ±1 L works only for finite requests. No intermediate MAX on ZERO.

**Boundary.** Direct ZERO from custom litres needs an idempotent action. Existing MAX decrement starts at tank capacity. Headroom is required before enabling it. Keep lane travel, tyre and fuel durations distinct from total loss.

[![Adjust Pit Plan · reference and illustrative object preview](../Reviews/2026-12-23_Race_Engineer_003D/12.png)](../Reviews/2026-12-23_Race_Engineer_003D/12.png)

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

The source condition is RejoinAlertReasonCode > 50 with OverlayDashShowRejoinAssist enabled and no changed MsgCxPressed in 20000 ms. The supplied Alerts root, parent and child contain no MsgCx tap button. The existing shared MsgCx action also affects other message engines and pit fault recovery. RE.Acknowledge clears Engineer messages only. No replacement dispatcher was installed. Verify the physical tap route, touch interception and observer policy before acceptance.

Live Traffic retains the 270-pixel half range and original signed anchor ticks. Label overlap suppression protects a 37-pixel team half-band and uses 33-pixel separation in upstream draw priority. Pit Exit draws a different road. The upper car has a positive projected gap, the lower a negative one. Labels move closer for smaller gaps and stop at the card bounds. Numeric gaps remain visible. No traffic values substitute for missing predictions.

## Dependency register

All rows require owner review before extending behaviour. Each proposal stays within the existing source owner.

|Area|Owner and source|Smallest change or decision|Guard and acceptance test|
|---|---|---|---|
|00 · Clocks|Engineer settings and original plan instants|Optional zone, local HHmm with zone, date-aware DST. Keep UTC as default.|Test ambiguous and skipped times, day rollover and SIM independence.|
|01 · Plan|Engineer plan cursor and actual receipts|Expose revisioned rows, remaining stops, target, service times, rotations and original offset. Lapping needs qualified leader forecasts.|Withdraw for held or mismatched revision. Test Follow edits against immutable original. Preserve #929.|
|02 · Stint|Engineer history and incident rules|Supply verified next threshold, observed tyre changes, continuous and total drive time, prior stint, prior driver stint and best comparable team stint.|Test partial visits, unknown tyres, missing rule, driver swap and eligible samples. Retain #931.|
|03–04 · Venue|Engineer weather and roster views|Add qualified trends, simulation-dated solar events, class SOF and true on-track count. Verify wind convention and map subject.|Test gaps, night rollover, no event, negative °C, spectators and camera changes.|
|05–08 · Identity|Engineer with Opponents, CarSA and lap references|Publish nearest same-class physical identity, team-safe H2H, matched team, service history, rating comparisons, raw eligible times, physical pace, PB and PEN. Use a stable row selection key.|Reject stale generations, licence mismatch, duplicate numbers, missing ranks and swaps. Test P1, P2, last and mixed classes.|
|09 · Reach|Engineer operations and StintFuelMath|Publish all three reaches and report lap from the same snapshot. Supply draft estimates only against a valid token.|Compare each to its selected result. Exercise measured zero, stale tokens and movement.|
|10 · Live edits|Engineer operations and plugin view|Authorise synchronised local edits, reserve in 5-point steps over 0–30% of one lap, equivalent litres and a dirty state. Only CONFIRM FUEL records fuel, progress and age.|Never write measured fuel or Strategy. Test reserve alone, conflict, movement exactly once, both exits and amber confirmation.|
|11–12 · Services|Engineer and existing service model|Add direct ZERO and MAX, headroom-aware steps, rule name, lane transit, tyre and fuel durations. Qualify ABS, TC and brake bias by car and units.|Test no intermediate MAX, actual available litres, sequential sum, concurrent service overlap and configured NEC logic. Count overhead once.|
|11–14 · Exit|Engineer projection using Opponents and local model|Add plan-specific overall and class exit, observer phases, uncertainty and verified threat flags. Keep current driver estimates distinct.|Test entry, box, exit, drive-through, stale order, missed box and competing visits. No inferred threat thresholds.|
|14 · Trend|Engineer history keyed by side, entry and generation|Supply five completed-lap gap samples, validity and team gain or loss. Preserve independent series and broken lines.|Test side changes, absent laps, lapping and restarts. No interpolation.|
|14 · Touch|Engineer display state if native pulses fail|Decide device scope and add atomic selection with readback only if host checks show a need.|Test repeated shortest touches, zoom, multiple renderers and restoration after visits.|
|Rejoin · Routing|Alerts and Engineer owners|Confirm the intended external tap source and observer eligibility. Authorise any local mapping separately after reviewing shared MsgCx effects.|Exercise enablement, reason 50 versus 51, 20 s cancellation, masked taps and driver withdrawal. Preserve the child.|

## Source and verification matrix

|Evidence|Result|Limit|
|---|---|---|
|003C bfc908c9 to 003D 8e1a1e8d|18 root definitions unchanged, 767 to 794 root items, 14 to 17 widgets, 20 local actions unchanged.|Controller behaviour and host rendering require native verification.|
|Visual Studio 2022 MSBuild 17.14.60|Release Any CPU, .NET Framework 4.8, C# 7.3. Zero warnings and errors.|Build DLL is separate from the installed DLL.|
|Automated logic|464 Engineer, 23 Driver/Strategy, 240 H2H, 17 lane/weather/pace and mask arbitration passed. Local Node probe exercised 183 JS sites and 120 assertions.|Synthetic inputs, including held rank, zero, sign, selector, active visit and unavailable cases.|
|Static integration|244 referenced RE properties in NCalc checks, 425 NCalc expressions, 20 actions. Source parent expression and child hash compared separately.|External host keys checked against source. No live availability claim.|
|Licensed runtime|Not performed for 003D. No renewed exclusive allocation confirmed. Installed Engineer files and DLL preserved.|Need native editor, SVG, Live waiting, buttons, masks, pit visits, export and reimport. Physical tablet, connected, first paint, day/night and endurance remain open.|

Property Snapshot list reviewed: yes, unchanged plugin exports and groups. Refresh guide images for all headers, alerts, 05–08 targets, 09–10 controls, 11–13 services and 14 selections after native acceptance. Retain #903, #904, #919, #929, #931 and #932. Hold #956 and #968. No merge, release or Daytona decision.
