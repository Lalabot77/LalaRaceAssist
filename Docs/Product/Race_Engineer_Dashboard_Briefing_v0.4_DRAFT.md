# Race Engineer dashboard · Consolidated briefing v0.4

**ENGINEER 005B · Confirmation presentation** · [Current illustrated briefing, pages 25–30](Race_Engineer_Dashboard_Briefing_v0.4_005B.pdf) · [Mobile comparison](../Reviews/2026-12-28_Race_Engineer_005B/10-comparison.png). This edition supersedes earlier Screen 10 report colours and wording. Prior editions remain available for comparison. All figures are offline projections.

**ENGINEER 005A · Owner-approved entry design** · [Illustrated edition](./Race_Engineer_Dashboard_Briefing_v0.4_005A.pdf) · [Review index](../Reviews/2026-12-28_Race_Engineer_005A/README.md). Pages 25–29 supersede earlier Screen 09 and 10 figures. Pages 1–24 preserve the design history. All new figures are offline projections.

**ENGINEER 005 · Screens 09–10** · [Illustrated v0.4 with candidate addendum](Race_Engineer_Dashboard_Briefing_v0.4_005.pdf) · [09 comparison](../Reviews/2026-12-26_Race_Engineer_005/09-compare.png) · [10 comparison](../Reviews/2026-12-26_Race_Engineer_005/10-compare.png). Pages 22–24 supersede the historical implementation notes on pages 12–13. Offline projections only. Preserve all other design decisions.

**Owner design review complete · 26 December 2026 · ENGINEER 003H · Draft #1014 on HOLD**

[003H illustrated PDF · historical](Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.pdf) · [Review package](../Reviews/2026-12-26_Race_Engineer_003H/README.md) · [Screen matrix](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md) · [Dependencies](../Reviews/2026-12-26_Race_Engineer_003H/Dependencies.md) · [Acceptance](../Reviews/2026-12-26_Race_Engineer_003H/Acceptance.md) · [Recovery proposal](../Reviews/2026-12-26_Race_Engineer_003H/Recovery.md)

## Authority and reading order

The 003H written decisions govern all 15 design targets and supersede conflicting captions, fixtures and [003D artwork](../Reviews/2026-12-23_Race_Engineer_003D/Owner-Decisions.md). Retain [v0.2](Race_Engineer_Technical_Briefing_v0.2.pdf), [Overview v0.3](Race_Engineer_Overview_Technical_Briefing_v0.3.pdf) and the [HMI standard](HMI_Design_Standard.md) for unaffected rules. The 004 plugin addendum below has separate implementation authority. The archived PDF remains the 003H design record.

Accepted main a0c7a370 defines production behaviour. Current below means the [003G candidate](../Reviews/2026-12-24_Race_Engineer_003G/Audit.md) at 9e146a31. Historical WPF examples use illustrative inputs. The three new plates are proposed designs, with fictional inputs and no native acceptance. A registered name does not establish a usable team value or a correct operational display.

## Shared decisions

**Shared presentation.** Use editable native groups and shared widgets on the 1200 × 800 Roboto grid. Preserve page IDs, navigation, RETURN B, the linked header and rounded alert style 2. Retain all five HMI symbols with text. Use REAL HHmmZ by default, an explicit date-aware zone when local is selected and SIM HHmm. Qualify day rollover. Preserve signed units, table headings and meaningful source, status, uncertainty and action labels. Centre values when a caption disappears. Screen 12 keeps service captions. Green favours us, red warns of disadvantage, violet marks predictions.

**Touch and identity.** Alerts shield covered controls only while visible. Protect the active automatic overlay. Keep the original DashRejoinWidget, driver gate, reason > 50, enablement and external MsgCx 20-second suppression. No new timer or cancellation route. Pit Exit remains separate. Confirm session, represented entry, current driver, class, freshness and role per field. Never substitute camera, local spectator, held rank or a guessed zero. Preserve DATA GAP, measured zero, the original plan and independent driver behaviour.

**Compound caution.** Across Engineer views, distinguish the planned compound from the fitted compound. Prefer actual track wetness. Use declared wet only when actual is unavailable. A verified incompatible DRY or WET selection triggers temporary CHECK TYRE COMPOUND and persistent red on yellow while the mismatch lasts. OFF, unknown compound, unmapped wetness or stale evidence cannot trigger it. Never infer replacement from a pit visit. No automatic correction, dispatch or change to service authority.

**Automatic Pit repairs.** Keep mandatory amber and optional white. Show verified completion green. Only two independently known current zeroes permit TYRE STATUS / CAR SETUP to replace the repair row. Reclaim it immediately if either becomes unknown, stale or positive. Optional remaining time does not prove work was requested. Never add overlapping work twice. Clear prior visit data on a new visit. Observer-safe items stay visible independently. Connected crew fuel remains open.

## Navigation and screen states

### 00 · Overview

**Design.** Keep the four header tiles, six main cards, destinations, strip and alert hierarchy. Show the selected target burn in L/lap on the fuel line. Hide the position slash when class size is absent. On both rivals show LAST LAP when there is no qualified fight. BOX THIS LAP and FUEL UPDATE REQUIRED outrank ordinary traffic.

**Current.** Fuel.Target reads RE.Overview.FuelDetail. It can rotate to report age. FuelLine carries reach and pit lap. Team.Order.Left.Value always appends a slash. Both Bottom outputs already fall back to last lap. RE.Message and RE.Acknowledge own the alert surface.

**Boundary.** Keep report age available on 09. Verify the target against RE.Mode for each supported band. Mask exactly the covered controls, including the first frame.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/00.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s00)

### 01 · Race Plan

**Design.** Keep four rows, current plus the next three. Separate driver and engineer, start, fuel, tyres, box and loss. Use the REAL header basis with day rollover. Label target duration, e.g. 40 MIN. Use violet estimates and signed offset. Show FOLLOWING green, HOLD amber or DETACHED white. Remove redundant LIVE, PLAN and PLANNED captions.

**Current.** RE.Plan.Row1–4 use Driver, Engineer, Start, Fuel, Tyres, BoxSec and LossSec. PlanValue returns local starts and joined rotation lists. Mode can be PLAN, EST or a held state. TargetSec, Stops and OffsetSec are conditional.

**Boundary.** Name a verified pattern such as EVERY 2 STOPS or DOUBLE STINT, otherwise CUSTOM. Keep class and overall lapping context unavailable until qualified. Keep RESUME FROM NOW in the plugin only.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/01.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s01)

### 02 · Current Stint

**Design.** Keep team and stint incidents, REAL and SIM clocks, driver and consecutive stint count. Enlarge progress and the comparison table. Preserve previous, previous applicable driver and comparable team best, with signed deltas. Show time to applicable configured limits or minimums.

**Current.** RE.History.Previous, Driver and BestTeam expose qualified comparisons. RE.Points and stint evidence do not establish a penalty threshold. Use only valid elapsed, completed lap and estimated remaining data.

**Boundary.** Count in-box time in continuous duty. Exclude it from total driving. Mark missing coverage PARTIAL. Never invent unobserved driving, unlimited incidents, a reset or a substitution.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/02.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s02)

### 03 · Weather

**Design.** Keep six cards. Show separate track and air changes to one decimal over five minutes. WARMING at +0.5 °C or higher is amber, COOLING at −0.5 °C or lower cyan, otherwise STABLE. Keep actual signed change. Separate measured intensity, wet surface and forecast probability. Retain humidity and distinct simulation sunrise and sunset with real elapsed countdowns.

**Current.** RE.TrackChangeC and AirChangeC use session coverage. RE.RainPercent and Surface are distinct. Existing wind is raw. Solar values remain blank. Omit redundant SIM TIME and humidity captions where headings and units suffice.

**Boundary.** Classify before rounding. Verify intensity bands and wind FROM, radians and map orientation first. FogLevel is an investigation lead only. No desktop date or guessed solar event.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/03.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s03)

### 04 · Track Map

**Design.** Keep both native maps, circuit configuration and readable starting and live CLASS AVG. Show track temperature, surface, rubber and active/original count, e.g. 42/56. Count all classes including lane transit. Exclude box occupants and ineligible entries. Disable unsupported modes.

**Current.** EngineerCircuit uses RE.Driving and RE.Valid. RE.StartingAverage, LiveAverage, Occupancy and StartingField require their own coverage. Idle static geometry was absent. Observer heading was unavailable.

**Boundary.** Use a static wind arrow only after frame qualification. Keep unknown starting fields unknown after late joins. Investigate per-car WATCH colour support without a custom map or promised native recolouring.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/04.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s04)

### 05 · Racing Ahead

**Design.** Mirror 07. Distinguish effective class race order from nearest same-class physical traffic. Keep signed gap, qualified three-lap pace, lap deltas, team, car type, licence/SR, iRating comparison, friend or risk tags, visits and transient notices. Provide a WATCH shortcut.

**Current.** EngineerAhead switches RE.Ahead and RE.Physical.Ahead. A negative rival-minus-us pace means a faster rival and is red. Higher rival iRating is red, higher comparable SR green. Require matching licence class and discipline for numerical SR differences.

**Boundary.** Prefer full iRating. Compact 1350 to 1.4k only for display. Remove repeated AHEAD, RIVAL, EST and formula explanations. Preserve alert, provenance and invalidity cues. WATCH is pending.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/05.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s05)

### 06 · Our Car and H2H

**Design.** Keep the black background, six sectors and existing driver widgets. Enlarge names and timings. Use qualified class colours and an expand symbol instead of FULL REFERENCE. Retain RACE, TRACK, PB or future WATCH through expansion and return. Centre Fight Ahead, Last vs Stint Best and Fight Behind.

**Current.** EngineerDuel and H2HStratDash choose guarded driver children or EngineerObserverRace, Physical and PB. RE.Subject remains the team. PB compares the active driver’s observed race best and the team race best independently, with separate wet and dry histories.

**Boundary.** Expanding PB opened RACE in 003G. Retention is now decided. Keep existing qualified H2H as fallback. Missing sectors stay individually blank. No mixed-driver, camera or shared learning substitution.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/06.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s06)

### 07 · Racing Behind

**Design.** Mirror 05. Preserve signed trailing gap, same-class TRACK alternative, three-lap pace, valid deltas, team and car type, licence/SR, iRating, risk or friend, pit visits, temporary notices and WATCH shortcut. Remove redundant BEHIND, RIVAL, EST and formula captions.

**Current.** EngineerBehind reads RE.Behind and RE.Physical.Behind. Preserve comparable licence rules and signed rival-minus-us pace. A shrinking trailing separation is a threat. Keep the team history through an active driver change.

**Boundary.** Distinguish visits from tyre age. Do not fabricate penalties, record laps or service changes. Never replace unknown rank with P0. Keep meaningful invalidity and transient notices.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/07.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s07)

### 08 · Class Leaderboard

**Design.** Add both clocks and CLASS / TRACK / WATCH. Remove the pace formula subtitle. Bold team above driver. Keep signed pace deltas, a purple pinned leader and one white team row without duplicated OUR CAR. If we lead, show one white row with a purple leader cue. TRACK shows five ahead and five behind across classes with class colours.

**Current.** EngineerOrder reads RE.Board1–8 including TeamName, Driver, Gap, ThreeDeltaSec, Notice and Status. The existing CLASS / TRACK presentation has no stable WATCH selector. An incomplete number left a bare # in the illustrative physical view.

**Boundary.** Up to three same-class team entries retain amber stars through substitutions. Revalidate identity before a qualified own-class row opens detail. Preserve PIT, OUT, driver change and evidenced PB/PEN only. Never infer an event.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/08.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s08)

### 09 · Estimated Fuel and Stint

**Design.** Keep target burn, source and clocks in the header. Centre fuel, burn and reserve. Show percentage and equivalent litres. Compare observed actual minus valid target only on a common basis, in L/lap. Positive overburn red, negative saving green. PUSH / NORMAL / SAVE show one-decimal reaches and active cyan border plus dot.

**Current.** RE.Mode, Target, BurnSource, FuelSource, Reserve and ReachPush / ReachNormal / ReachSave use EngineerOperations and StintFuelMath. RE.Confirmed and ConfirmedLap preserve original report evidence where known. RE.AgeSec and Reminder exist. The confirmation lap is not durable. 005 adds the report clock and effective reserve percentage. 005A suppresses actual minus target pending comparable observed burn. Compact clocks drop leading zero hours. The three predictions use centred values without repeated captions.

**Boundary.** Keep target pit lap, laps and time to pit. Remove repetitive EST/CALC only. Show amount, original lap and age. Without measurement retain the missing-report reminder and highlight overdue in amber at 20 minutes. Measured zero wins over any estimate.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/09.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s09)

### 10 · Update Fuel and Burn

**004F1** · Use [Race Plan in the plugin](../Features/Race_Engineer_Guide.md#joining-a-race-in-progress) for a late-start preview. No dashboard control creates a recording. Check the plugin header before relying on persistence. With a history warning, record reports separately. An edit on this screen cannot prove that a report was saved. Current measured zero stays distinct from unavailable fuel.

**Design.** Latest target uses ±1 L quantity and ±0.05 L/lap burn to two decimals. Reserve changes by five percentage points over 0–30% of one lap, with equivalent litres. Live Engineer edits persist through RETURN and WIDGETS. Only CONFIRM FUEL records amount, progress and report time. Show target pit lap, laps and time to pit.

**005A candidate.** Tap a centre value to open [fuel](../Reviews/2026-12-28_Race_Engineer_005A/10-fuel.png) or [burn](../Reviews/2026-12-28_Race_Engineer_005A/10-burn.png). Enter a replacement to one or two decimal places respectively. Set burn first if both are unknown. CANCEL discards typing. SET adopts a working value. CONFIRM FUEL separately records a report. RESET RESERVE restores inheritance. Movement settles at the previous rate. Both exits keep the edits. An override follows the event in memory. Restart and store admission remain synthetic only.

**005B boundary.** A disabled report control stays grey. Measured zero locks the report. Missing burn or quantity directs the operator to the corresponding field. Keep EDIT LOCKED and REPORT RECORDED where applicable. Only an enabled action shows CONFIRM FUEL. Amber marks unconfirmed changes first, then overdue updates. Cyan shows the ordinary working estimate. Global alerts remain independent. Reserve alone neither dirties fuel nor resets age. Reject stale revision and correct movement exactly once. Measured data remains authoritative. No ASSUME FULL or shared reserve write.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/10.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s10)

### 11 · Next Pit Stop

**Design.** Four equal rows. Header shows target lap, countdown and service regulation. Row one has fuel, achievable MAX uplift when known, tyres and bulk selection. Row two reconciles PIT LANE LOSS, BOX TIME and TOTAL PIT LOSS. Row three defaults to TYRE STATUS with selectable CAR SETUP. Row four shows same-class BEHIND / OUR CAR / AHEAD, white centre outline and signed position change.

**Current.** EngineerStop shares RE.ZeroMax, Tyres and ToggleServices. LaneLossSec includes transition. BoxSec includes service overhead. LossSec sums them once. ServiceRule and NecPercent label the selected model. Existing exit estimates are player-based.

**Boundary.** Start with pit this lap, optionally next planned stop. Freeze a qualified forecast per visit and compare with actual after exit. Keep history only on an identity match. Do not substitute a player projection for a local plan.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/11.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s11)

### 12 · Adjust Pit Plan

**Design.** Keep large service captions, immediate local taps and RETURN to 11. Target direct ZERO from custom and direct MAX. Step down from achievable headroom, flag fixed requests above space and grey unsupported controls. Show remaining fast repairs, unlimited only with evidence, otherwise a dash. A selected repair stays removable.

**Current.** RE.ZeroMax currently toggles. AddDown from MAX uses capacity. RE.RepairAvailable is boolean. ToggleServices clears all requests or restores MAX, previous planned compound and tear-off without repair. LaneLossSec, TyreServiceSec, RefuelSec and LossSec use the selected rule.

**Boundary.** Investigate repeat only. Under simultaneous service alone, show model-supported limiting work and spare time or extra feasible fuel as advice. Apply the shared compound warning throughout Engineer views. Never change a request automatically.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/12.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s12)

### 13 · Automatic Pit

**Design.** Keep enablement, phase title, regulation, DISMISS for this visit and genuine next-visit rearm. No Gallery shortcut. Show missed box only on evidence. Prioritise in-box progress with compact local controls and Adjust. Row one separates live team fuel, tyre progress and selected, observed, assumed or confirmed work. Row two shows lane elapsed, box elapsed and predicted exit time.

**Current.** RE.AutoPit and RE.PitPopup gate the overlay. RE.DismissPit is lane-bound. EngineerStop and the fixed Pit Exit strip reuse player-oriented inputs. 003G forced the mask and inspected the editor. That does not prove service, automatic dismissal or crew fuel visibility.

**Boundary.** Keep final verified box time through exit, then clear it. Row three obeys the two-repair gate. Row four holds same-class rivals and predicted position. The separate strip shows all-class forecast traffic with a single EXIT marker. See both design plates.

[003G editor view](../Reviews/2026-12-24_Race_Engineer_003G/13.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s13)

![Illustrative target with team evidence](../Reviews/2026-12-26_Race_Engineer_003H/13-team.png)

![Illustrative limited observer target](../Reviews/2026-12-26_Race_Engineer_003H/13-observer.png)

### 14 · Widget Gallery

**Design.** Keep four full-height columns in order. Retain clocks, enlarge titles, omit the selection subtitle and use a cyan border with green SELECTED. A full-column tap selects and returns home. RETURN changes neither widget nor scale. Disable every nested toggle, shortcut and service action in Gallery.

**Current.** REPanel maps LalaRE003View1–4 pulses to Live, Gap Trend, Pit Exit and Class Progress. RE.WideTraffic is independent plugin memory. RELocked limits embedded inputs. DEV switched all four and zoomed. This proves neither restart persistence nor universal masking.

**Boundary.** Persist the last manual widget and last manual scale independently. First use Live ±5 s. Preserve both during automatic override. Ordinary strip shortcuts only. See the populated plate and interaction contract for all four widgets.

[003G illustrative desktop view](../Reviews/2026-12-24_Race_Engineer_003G/14.jpg) · [Matrix and test](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md#s14)

![Illustrative populated gallery target](../Reviews/2026-12-26_Race_Engineer_003H/14-gallery.png)

## Strip and gallery contract

**Live Traffic.** One ordinary header toggles ±5 s / ±25 s. Preserve true anchor positions and the team marker, class edges, concise notices, qualified threat priority and amber WATCH stars. Move labels only. Suppress incomplete threat strings.

**Gap Trend.** Show larger signed current gaps, position and number. Plot five completed team laps, oldest left. Join adjacent valid points with straight segments and break on missing data. Keep histories and resets independent. Use GAINED / LOST from our perspective. Outside Gallery the Ahead graph opens 05 and Behind opens 07. Unknown history never generates a point.

**Pit Exit.** All instances use one fixed white EXIT P7 marker, or EXIT — if position is unavailable. Remove OUR EXIT and the separate class-position footer. Keep the curved merge arrow, all-class forecast neighbours, signed gaps, proximity spacing and qualified threats. Never fill a missing forecast with live traffic. Separate same-class outcome rows from the physical merge strip.

**Class Progress.** Eight compact rows, purple leader, one white team row, amber WATCH stars and qualified statuses. Outside Gallery a tap opens 08 CLASS. The existing linked traffic strip stays shared.

**Preference lifetime.** Save the last manual widget and last manual Live scale independently, including a deliberate Pit Exit selection. Defaults are Live and ±5 s. An automatic override affects only the visible strip. Restore the manual pair on leaving override. Navigation, dismissal, preview construction, automatic entry and exit never save a choice.

## Automatic assistance and activation

**Rejoin Assist.** In 003G, RERejoinActive gates Overview, detail navigation and automatic pit hosts. Driving, RejoinAlertReasonCode > 50, OverlayDashShowRejoinAssist and no changed MsgCxPressed within 20000 ms govern the outer shield. Preserve the original child and existing priority. Retest all 74 overlaps, the 50/51 boundary and delayed onset separately.

**Cancellation.** Control Mapper routes MsgCx externally. It also affects other message engines and pit fault recovery. The Alerts root, parent and child supply no MsgCx tap button. RE.Acknowledge clears Engineer messages only. Do not add another dispatcher or timer.

**Traffic geometry.** 003G Live Traffic uses a 270-pixel half range, true signed anchors, a protected 37-pixel team half-band and 33-pixel label separation in upstream priority order. Preserve qualified threats. The separate Pit Exit road places positive gaps above and negative below, moving labels with proximity within bounds. Keep the numbers visible.

**Evidence limit.** 003E reproduced the hidden obstruction. The 003G inactive Behind tap passed in desktop WPF. A forced mask and simulated counter cannot prove physical routing, mapped cancellation, exact onset or first paint. No active session or installation check in 003H.

## Dependency register

Use the [screen-by-screen register](../Reviews/2026-12-26_Race_Engineer_003H/Matrix.md) for owners, missing inputs and next tests. See [interface decisions](../Reviews/2026-12-26_Race_Engineer_003H/Dependencies.md) and [all 49 proposed guidance keys](../Reviews/2026-12-26_Race_Engineer_003H/Guidance.csv) before proposing shared inputs. Strategy stays read-only.

## Source and verification matrix

Retain the [003G verification record](../Reviews/2026-12-24_Race_Engineer_003G/Audit.md) for historical compilation, offline suites, inherited findings, 31 unchanged payloads and native limits. The [003H checklist](../Reviews/2026-12-26_Race_Engineer_003H/Acceptance.md) distinguishes outstanding tests from that evidence. No transfer of runtime acceptance to a design target.

## Decision and evidence

### 004F1 · Recording and recovery requirements

Use the native Race Plan workspace for each explicit choice. Keep normal pre-green recording, a new partial recording and verified continuation distinct. Preview the current entry, driver, clock, incomplete coverage, fuel and optional original. Require current authority, renewed material confirmation and verified durable installation before publishing a new recording. Only the next working deadline may move. Earlier activity remains unknown and Follow stays detached. A gap after verified recording may qualify separately for RESUME. Keep qualified observation available when recording is blocked. No live grant exists in this candidate.

[Operator decision table](../Features/Race_Engineer_Guide.md#joining-a-race-in-progress) · [Fictional preview](../Reviews/2027-01-01_Race_Engineer_004F1/README.md#illustrative-race-plan-preview) · [Storage requirements](../Subsystems/Race_Engineer.md#004f1--independent-mid-race-recording)

### 004F · Read the plugin header before the illustrated recovery panel

```mermaid
flowchart TD
    A[Confirm live event and entry] --> B{History status}
    B -->|Verified| C[Review last coverage and DATA GAP]
    C --> D{Recovery available in qualification?}
    D -->|Yes| E[Check pit, following stint and fuel before explicit Resume From Now]
    D -->|No| F[Stay detached]
    B -->|Preview available| I[Review independent START with or without original]
    I -->|No qualified admission| H
    I -->|Acknowledged in qualification| J[Wait for verified partial recording]
    B -->|Blocked or unsaved| G[Stop edits and preserve both sets]
    G --> H[Use qualified live readings and separate crew records]
```

[Warning meanings and controlled restoration](../Features/Race_Engineer_Guide.md#check-history-before-using-the-plan). The earlier panel shows a synthetic verified return. No tablet control releases a hold. The printable edition predates this check.

**004 addendum** · [Plugin-only fixed-schedule recovery](../Reviews/2026-12-26_Race_Engineer_004/README.md) supersedes the proposal in the 003H PDF. [Illustrated panel](../Reviews/2026-12-26_Race_Engineer_004/Recovery.svg) · [Verification](../Reviews/2026-12-26_Race_Engineer_004/Verification.md). The synthetic candidate retains partial coverage, fixed later deadlines and separate Service Review. [004A](../Reviews/2026-12-26_Race_Engineer_004/004A.md) renews confirmation when operational advice changes. Live recovery is disabled pending CORE 026. Screen 01 gains no controls. No automatic replacement, optimisation, simulator commands, settings changes or changes to Strategy, Follow or shared learning. Preserve [ENGINEER 002E](../Reviews/2026-12-19_Race_Engineer_002/002E-G-Resume.md) and [003G gates](../Reviews/2026-12-26_Race_Engineer_003H/Acceptance.md). A future native allocation is separate. Preserve #956, #968 and #1014 as independent draft holds and #985 as historical evidence.
