# Race Engineer

**Daytona 24 hours · 2027 team field guide**

Race Engineer helps your crew plan who drives next, monitor the team car, estimate fuel and prepare the next stop. Use the **Lala Race Assist** plugin in SimHub for planning and detailed edits. Keep **Lala-Race Engineer** open alongside it for the live picture and quick touch controls.

![Race Engineer in driving replay with team car, race rivals, next stop and physical traffic](../Reviews/2026-12-17_Race_Engineer_Overview/Screenshots/Driving.png)

*SimHub replay · Driving, 5-second scale. Dark rectangles mask private data. In the actual display, dashes mean information is unavailable.*

**Your first radio check** — “Confirm car number, driver, lap, litres aboard and planned stop.” Compare the answers with your screen before giving advice.

> **The driver owns the stop.** Race Engineer records a local plan. A tap cannot request fuel, tyres, a tear-off or a repair in iRacing. Get a read-back of the actual simulator selections.

[Contents](#contents) · [On-shift checklist](#quick-reference) · [Printable field guide](Race_Engineer_Guide.pdf)

Development baseline **8950204** · 17 December 2026 · [What is still pending](#version-notes)

## Contents

**First time here?** Work down the left column, then practise the right column during a team rehearsal. In the PDF the section links and bookmarks take you straight to each task.

|Setup and planning|Working a shift|
|---|---|
|[Quick reference](#quick-reference)|[Rivals and class order](#rivals-and-class-order)|
|[Open both displays](#open-both-displays)|[Traffic and warnings](#traffic-and-warnings)|
|[Find your workspace](#find-your-workspace)|[Message priority and colour](#message-priority-and-colour)|
|[Verify the team car](#verify-the-team-car)|[Race, stint and weather](#race-stint-and-weather)|
|[Set up the main Strategy planner](#set-up-the-main-strategy-planner)|[Strategy and fuel sources](#strategy-and-fuel-sources)|
|[Driver Rotation](#driver-rotation)|[Confirm fuel by keyboard](#confirm-fuel-by-keyboard)|
|[Race Plan inputs](#race-plan-inputs)|[Confirm fuel by touch](#confirm-fuel-by-touch)|
|[Build and save the schedule](#build-and-save-the-schedule)|[Choose a fuel target](#choose-a-fuel-target)|
|[Follow the race](#follow-the-race)|[Prepare the stop](#prepare-the-stop)|
|[What If](#what-if)|[Entry to exit](#entry-to-exit)|
|[Change the final fill](#change-the-final-fill)|[Hand over the shift](#hand-over-the-shift)|
|[Stint History](#stint-history)|[Troubleshooting](#troubleshooting)|
|[Competitors](#competitors)|[Fallback procedures](#fallback-procedures)|
|[Dashboard map](#dashboard-map)|[Version notes](#version-notes)|

### How to read the pictures

**SimHub replay** shows the dashboard during recorded playback. **Offline** shows real controls without a race. **Synthetic WPF** shows the compiled Windows plugin with invented practice data. **Dash Studio preview** shows fixed editor examples. None of these pictures demonstrates a connected Daytona race.

Numbered notes point out controls in the pictures. The PDF adds markers beside the images. The example numbers in the instructions form a separate exercise. Match the labels on your screen, even when your values differ.

## Quick reference

**Five things to ask before giving a call** — Right car? Current time? Fuel source? Which rival? Driver confirmed?

|When|What to do|What good looks like|
|---|---|---|
|Start of shift|Open **Our Car**. Check the number and driver with the team. Watch time and laps.|The team stays the same when the camera moves. The clock advances.|
|Fuel unknown|Ask for litres now, burn and lap. Use **Race Engineer → Strategy**.|The driver reports a number. Your screen shows a plausible estimate and a recent report.|
|Planning a pass|Check **Racing Ahead** or **Racing Behind**. Cross-check **Traffic**.|You know who matters for position and who is physically near.|
|Preparing a stop|Check reach, loss, fuel amount, tyres and next driver. Read the plan aloud.|Driver repeats the actual iRacing selections and pit lap.|
|After exit|Verify the new driver and get a fresh quantity. Review **Stint History**.|One observed stop, sensible progress and an updated fuel source.|
|End of shift|Use the [handover card](#hand-over-the-shift).|Incoming engineer repeats the call from their own station.|

### Which screen should I use?

**Top-level STRATEGY** is where you work out the race assumptions. **RACE ENGINEER → RACE PLAN** turns a copy of them into a duty schedule. **RACE ENGINEER → STRATEGY** handles fuel now, the next service and What If trials. **Overview** on the separate dashboard is the fast way to monitor and adjust that local operation.

A **stint** is one run between stops. A driver can do several. A **trip** is an observed visit to pit lane. A trip alone proves nothing about the work done in the box.

> **If the evidence conflicts, pause the call.** Switch to the driver’s fuel display, official timing and your written plan. Record the lap and time. Never treat a blank as zero.

## Open both displays

### On the engineer’s PC

1. With SimHub closed, follow [Quick Start](../Quick_Start.md) for the team-approved **LaunchPlugin.dll**. Use the matching **Lala-Race Engineer.simhubdash** from the same build. The version label alone may cover several different builds.
2. Start SimHub and confirm **Lala Race Assist** loads. Open its **RACE ENGINEER** tab immediately after **STRATEGY**. The inner **STRATEGY** workspace opens first. You can still plan offline if the live controls are grey.
3. Import the matching dashboard package into SimHub. Under **Dash Studio → Dashboards**, find **Lala-Race Engineer**. Use **Quick run → Windowed**. Move the window to your second display and keep the full 3:2 layout visible.
4. Check for four headers, six cards and a traffic strip on the right. A message may cover the headers. Tap **Our Car**, then **RETURN**. This tests navigation without changing any plan.

### On a tablet

Put the tablet and PC on the same trusted local network. Follow Dash Studio’s web-access instructions and open the address it shows in the tablet browser. Pick the Engineer dashboard, use landscape orientation and keep SimHub running on the PC. Test the corners, RETURN and the traffic scale before a shift. Use the windowed display if touch or fonts fail. [SimHub web access help](https://github.com/SHWotever/SimHub/wiki/Troubleshoot-Dashstudio-Web-access)

### Settings to check

Open **SETTINGS → Dashboards → Race Engineer**.

|Control|Starting point|
|---|---|
|Track Engineer race history and operations|On by default. Leave on from before the start. Turning it off can create a gap.|
|Automatic Engineer pit screen|Off by default. Enable for a full-screen local service reminder in lane.|
|Engineer traffic messages|On by default. At least one **Show Traffic Alerts** column must also be on for the shared traffic system.|

> The tablet controls the PC serving it. An independent teammate’s PC has its own local state. Agree who will edit each station.

## Find your workspace

![SimHub window with top-level Race Engineer selected and the inner Strategy workspace open](../Reviews/2026-12-16_Race_Engineer_Package_3/Screenshots/Plugin_Workspaces/HostTrial.jpg)

*SimHub offline · Earlier Windows host view. The plugin appears as Lala Plugin here. What If is expanded manually. Fuel is unavailable while waiting for a verified entry.*

**1 · Top tabs** — Choose **STRATEGY** here for the main planner. Then select **RACE ENGINEER** alongside it. You have entered the engineering area when you see a second row of five tabs below the team information.

**2 · Inner tabs** — Choose a workspace here. Scroll inside the plugin if the lower controls are out of view. Expand or collapse the small heading above the working area to show or hide planning fields.

|I need to…|Choose|
|---|---|
|Build a timed schedule and assign each run|**RACE PLAN**|
|Record a fuel report, change local services or try a different schedule|**STRATEGY** inside Race Engineer|
|Check a completed run or add a note|**STINT HISTORY**|
|Add people or enter an absence|**DRIVER ROTATION**|
|Inspect a rival’s recent stops or gaps|**COMPETITORS**|

**First rehearsal** — Main Strategy → Race Engineer → Driver Rotation → Race Plan → Save Original. Return to the inner Strategy tab for What If. The separate dashboard is where you monitor the run on a second screen.

## Verify the team car

![SimHub replay during handover with the new observed stint and fuel prompt](../Reviews/2026-12-17_Race_Engineer_Overview/Screenshots/Handover.png)

*SimHub replay · Earlier Overview build after a seat change. Private fields masked. The amber prompt asks the observer for fresh information.*

**1 · Our Car** — Tap the middle-left card. Check **ENTRY**, **DRIVER** and **ROLE**. Compare the car number with the race entry and ask who has the wheel. **Driving** and **Not driving** describe this station. **Role unknown** means wait.

**2 · Fuel & Stint** — Check the source before quoting a quantity. As a spectator, ask for a report even if an estimate is visible.

### What follows the car?

In a team race the plugin follows the player entry using team ID and car number. The local SimHub user, active driver and car in the camera can all be different. The displayed driver should change after a substitution while the entry continues. Watching another car does not select it for engineering.

The plugin header shows the entry, driver, race clock and storage status when ready. **WAITING FOR A VERIFIED RACE ENTRY** means you cannot yet rely on live operations.

The driver may see measured fuel and a driver reference. The engineer can watch team progress, record fuel reports, plan duties and estimate service. Each teammate runs independently. A note, dismissal, copied roster or correction on one PC does not update another.

> **Stop if the number is wrong.** Check the session and team registration with the driver. Wait for the roster to settle. A familiar name, camera view or held position is insufficient. On this build a previous name can linger after a swap.

## Set up the main Strategy planner

Start in **STRATEGY** on the main plugin tab bar. You need a credible tank, pace, consumption and service model before allocating a 24-hour duty rota.

1. Select **Planning Mode → MANUAL** and **Input Source → Profile** for an offline rehearsal. Pick the right **Car Profile**, **Track** and **Dry** or **Wet** condition. Use your team’s tested data. Check which source supplied each value.
2. For this exercise use **Avg Lap Time** 1:40.000, **Maximum Fuel** 80 L and **Fuel per Lap** 3.00 L. Review **Pace vs Leader** if available. These are teaching numbers, not Daytona targets.
3. Select **Time-Limited** and enter **1,440** race minutes for a 24-hour scenario. Check the event’s actual rules. Use **Multi Stop** where selectable as planning intent only. Set **Formation Lap Fuel** to 2 L and review the contingency separately.
4. Check **Pit Service**, **Pit Drive-Through Loss**, tyre setting and **Tyre Time**. For the exercise assume parallel work, a 25 s lane loss, 20 s tyres and an effective refuel rate of 2 L/s. Verify the rate again in Engineer.
5. Use **Refresh Calcs**. Read **Calculated Strategy**, required stops and the final stint. Resolve invalid inputs before copying. **Save All to Profile** changes profile data and is unnecessary for a rehearsal.

![Main Strategy calculated summary and stint breakdown for a 25-lap example](../Reviews/2026-12-17_Strategy_Readability/after-25.png)

*SimHub offline · Main Strategy in MANUAL, separate 25-lap example. Read the fixed summary above the scrolling service rows.*

**Success** — You can explain the planned tank and first stop, and the displayed summary matches the intended event basis. If a preset owns a field, review the preset or select an editable race basis. See [Strategy System](Strategy_System.md) for planner details.

## Driver Rotation

**RACE ENGINEER → DRIVER ROTATION** sets the order. Build it before the forecast. Use one agreed time zone in the crew notes and convert start and absence times to each PC’s local clock.

![Synthetic Driver Rotation with ordered roster, overrides and away period](../Reviews/2026-12-16_Race_Engineer_Package_3/Screenshots/Plugin_Workspaces/After-Rotation.png)

*Synthetic WPF · The roster is editable offline. The driver names and dates are examples.*

**1 · Roster** — Press **+ DRIVER** for each person. Enter a unique name and **Stints** for consecutive runs. Leave **Lap s** and **L/lap** blank for team defaults. Use **UP**, **DOWN** or **REMOVE** on the selected row.

**2 · Availability** — Enter both **Away from** and **Away until** in local date and time or leave both empty. Use the date format your Windows setup accepts. Include tomorrow’s date for an overnight absence. Finish the cell edit before changing pages.

**Try it** — Enter Alex for 2 stints, Morgan for 1 and Sam for 1. The cycle is Alex → Alex → Morgan → Sam. The next different driver normally engineers the current stint. One person alone triggers **Dual duty**.

Mark Morgan away from 13:00 to 13:30 on the practice date. At a 13:00 start the first row should flag **Engineer away**. Availability flags conflicts without rearranging duties. Correct the row in Race Plan. The totals below the roster count only complete, single-driver observations.

## Race Plan inputs

Open **RACE ENGINEER → RACE PLAN**. Expand **PLANNING INPUTS** above the working forecast. The start, number of stints and tyre cadence are your responsibility.

### Choose the starting values

- **MANUAL** copies the main planner’s selected values while it is in manual mode. Use this for the exercise.
- **LIVE** needs an active live session. It uses available live capacity, burn and pace. A live session can still lack a usable value.
- For a local plan, enter the fields yourself. A snapshot is a one-time copy. Editing it leaves the main planner alone. Copy again only if you intend to replace those fields.

If the source is unavailable, the old fields can remain. Check the snapshot message and every value. A blank needs attention. The main planner’s race length, stop count and contingency do not generate your Engineer schedule.

|Planning input|Exercise|How to set it|
|---|---|---|
|Local start|2027-01-30 13:00|Type year-month-day and 24-hour time exactly as shown. This is a practice date.|
|Stints|34|Enter the number of runs. This gives 33 services.|
|Tank L / L/lap / Lap s|80 / 3.00 / 100|Check the copied values. Enter lap time in seconds here.|
|Reserve L|3|Local reserve per run. Enter litres explicitly.|
|Formation L|2|Copied allowance charged once, on run one.|
|Lane loss s / Rate L/s|25 / 2|Verify the copied drive-through loss and effective refuelling rate.|
|Tyres s / Every N|20 / 2|Check copied service time. Set cadence locally. Zero skips scheduled tyres.|
|Parallel service|Checked|Confirm the copied service assumption against the rules. Parallel uses the longer task, sequential adds both.|

> **Three separate reserves** — Main Strategy contingency, Race Plan’s litres per run and the live pit-in percentage each serve different calculations. Verify each explicitly.

## Build and save the schedule

![Synthetic Race Plan with revision message, schedule and selected stint controls](../Reviews/2026-12-16_Race_Engineer_Package_3/Screenshots/Plugin_Workspaces/After-RacePlan.png)

*Synthetic WPF · Eight visible rows of a separate overnight example. Collapse Planning Inputs to see more rows.*

**1 · BUILD FORECAST** — Check the revision, planned runs and duty flags. Read **Duration** as driving time, **Elapsed** as race time at the start of that row and **Local** as the corresponding clock time. **Fill L / tyres** and **Pit** describe the stop after that run. The last row has no stop.

**2 · Selected stint** — Select row 1. Below the grid choose the driver, engineer and tyres in that order. Set Sam as engineer for Morgan’s absence. Press **UPDATE ROW** and check **Status**. **Default** returns an assignment to the schedule rule. Check every flag, including ones that affect service time.

### Check the first row by hand

80 − 2 formation − 3 reserve gives 75 usable litres. At 3 L/lap, expect 25 laps and 41:40 of driving. Arrival is 3 L. Filling to MAX adds 77 L in 38.5 s. With 25 s lane loss and no first-stop tyres, stint two starts about 13:42:44. Every N = 2 schedules dry tyres after stint two.

### Keep a recovery copy

While detached, click **SAVE ORIGINAL**. Look for **Saved a new original**. This archives the built schedule, so rebuild after typing changes. **COPY** puts the table on the local clipboard. **PRINT…** opens the print dialog. Give the crew a dated copy and agree on a revision. Earlier originals remain stored locally.

## Follow the race

![Four schedule rows with Race Overview below and Return at top right](../Reviews/2026-12-16_Race_Engineer_Package_3/Screenshots/Dashboard_Pages/Plan.jpg)

*SimHub offline · Earlier Race Plan layout. Empty rows show where the local schedule goes. The older TRAFFIC DETAIL footer is now WIDGETS.*

**1 · Race Remaining** opens this read-only schedule on the dashboard. Expect up to four **PLAN** rows starting at row one while detached. When following, look for **EST** and the first unfinished run. Read the current and upcoming duties to the crew.

**2 · RACE OVERVIEW** opens race facts. Use **RETURN** for home. Make edits in the plugin.

### Link a plan to observations

1. Start tracking before green. Build or load the right schedule in **RACE PLAN**. Once the race is underway, press **FOLLOW FROM START**. Check **Following** and the locked count. You need continuous coverage from the start, no partial runs and enough planned rows.
2. **Actual in history** and **In progress** lock completed and current rows. Their scheduled values stay visible. Use **Stint History** for actuals. Only change future rows.
3. Read **drift** against the saved original with matching start and sufficient rows, otherwise the working schedule. Positive means later. The current duration is still planned. At entry, actual driving replaces planned driving. **Lane loss pending** means a provisional stop until exit.
4. For **+90 s**, check whether the later handover overlaps an absence. Reassign the affected future duty and notify both people.

**DETACH** returns to a fully editable offline schedule. History remains separate. If following stops after a gap, use the written rota and actual clock. An offline forecast has no protected rows.

## What If

![Expanded What If controls with a local pace, lap count, dry tyres and preview](../Reviews/2026-12-16_Race_Engineer_Package_3/Screenshots/Plugin_Workspaces/After-Preview.png)

*Synthetic WPF · A 22-lap trial. The yellow summary compares the proposal with the working schedule.*

**1 · Scope** — Open **RACE ENGINEER → STRATEGY → WHAT IF**. **Next future** means the first unlocked row. Offline that is row one. **All future** repeats the override on every unlocked run. Check which run is first.

**2 · PREVIEW** — Leave unchanged fields blank or on **Keep**. Enter local **L/lap** or choose **Push**, **Normal** or **Save** when available. Use seconds for **Pace s**, whole **Laps** and litres per second for **Rate L/s**. Read the first run’s laps, duration and remaining fuel, then the combined service and schedule-end changes.

### Two laps early or one late?

While following run one, try **23** laps on run two. With the practice settings, 25 laps take 41:40 and leave 5 L. At 23 laps expect 38:20 and 11 L. Refilling 69 L takes 34.5 s instead of 37.5 s. With parallel 20 s tyres, the schedule ends **203 s earlier** and covers two fewer laps.

Try **26** instead. You need 78 L and have 77 usable. Expect insufficient fuel. For a change to the **current** stop, verify live reach and agree the call with the driver. A trial cannot edit that locked run.

Choose **DISCARD** to stay with the plan. To keep a trial, preview again and press **APPLY TO RACE FORECAST**. Confirm the revised rows. Re-preview after any edit, changed band, race transition or new lock.

## Change the final fill

### Rehearse a shorter last run

Start from the unchanged 34-run exercise. Check that the stop before the final stint is unlocked. Decide how many laps to cover independently using race control timing, leader progress, pace and a margin.

1. In **What If**, select **All future**. Clear earlier trial entries, especially **Laps**. Enter **41** in **Final tank L**. Preview before applying.
2. Check service and end-time changes. Apply to the forecast. In Race Plan inspect rows **33** and **34**. The first run shown in the preview can be much earlier than these rows.
3. Expect row 33 to finish with 5 L. A **41 L exit** needs **36 L added**, or 18 seconds at 2 L/s. With no tyres at that stop, planned loss is 43 seconds. Row 34 now runs 12 laps and returns with 5 L including the reserve.
4. Use **80** to restore a full final tank. Blank keeps the current choice. The target must fit the tank, leave enough above reserve for the run and cover at least the planned arrival quantity. A planned fill cannot remove fuel.

> **Check the units twice.** The dashboard schedule can still say **FULL TANK SCHEDULE** after a partial selection. Read the plugin’s **Fill L / tyres**. The local pit adjustment asks for litres to **add**. Recalculate that amount against the latest expected arrival.

### Change the tyres

For one stop, select the preceding run in **Race Plan**, choose **OFF**, **DRY** or **WET** and **UPDATE ROW**. In What If use either **Tyres** or **Tyres every**. A cadence of 2 means dry after even-numbered runs in scope. Zero turns scheduled changes off. Check the service time and the next driver’s availability again.

### Recover a known plan

Copy your current table first. **LOAD ORIGINAL** retrieves the latest local original and detaches the schedule. Check the date, roster, duties and revised rows before following again. A rebuild can carry row overrides forward by number. Changing the run count clears the final tank choice.

**Limit #929** — The full exercise covers 850 laps in about 24:11:04 including 33 stops. The fixed schedule cannot decide the finish lap, optimise the stop count or solve the rest of a race from an arbitrary mid-stint state.

## Stint History

![Completed stints with coverage, note, comparisons and driver changes](../Reviews/2026-12-16_Race_Engineer_Package_3/Screenshots/Plugin_Workspaces/After-History.png)

*Synthetic WPF · Alex and Morgan alternate in this separate example. The highlighted row owns the note.*

**1 · Completed stints** — Type part of a name in **Filter driver**. Select the run ending at pit entry. Inspect its session times, laps, pace, team points and **Coverage**. Clear the filter to see the whole sequence. Look below the grid again at exit for observed lane time and any measured rise in fuel.

**2 · SAVE NOTE** — Enter up to 500 characters, for example “Lap 50, Morgan in, driver confirmed dry tyres, radio check complete.” Save with that row selected and check the status. Notes are local. In SimHub replay they last only in memory. Check **DRIVER CHANGES** separately. A trip need not involve a change.

### How much can I trust this comparison?

- **Average** and **Last3** need three eligible laps. Best can appear sooner. Pit laps, disrupted laps, missing or off-track surface evidence and changing incident totals can exclude a sample.
- **Δ plan** compares observed driving time with scheduled driving time while following with full coverage. Below the grid a negative pace difference means the current average is faster than the indicated previous, same-driver or best team reference.
- Treat partial or mixed-driver runs as team context. Check complete single-driver totals in Driver Rotation. **Team pts** records a team change during the interval. It cannot establish fault.

## Competitors

![Selected class rival, observed stint lengths, recent gaps and physical traffic](../Reviews/2026-12-16_Race_Engineer_Package_3/Screenshots/Plugin_Workspaces/After-Competitors.png)

*Synthetic WPF · One selected rival and a separate physical list. The stop range is an estimate.*

**1 · Class order** — Open **COMPETITORS** and tick **Nearest ±3** to focus on up to three places each side. Untick for a wider view. Find the rival by position and car number. Read driver, gap, reference pace, iRating, state, observed laps, trips and **Est. stop lap**. This table is for inspection.

**2 · Select a row** — Read observed stint lengths and recent gaps below it. Toggle **Show lane time** to inspect visits instead. Gap samples are about 15 seconds apart. Compare the class leader, ahead and behind with the separate all-class physical list.

### Example call

A car behind changes from −4.0 s to −3.0 s. It has gained a second over those samples. Check traffic, laps and pit state before calling a sustained pace advantage. If a prototype is physically behind while the class rival is still distant, call the prototype first for awareness.

**When to trust the range** — Look for two consecutive comparable observed runs of at least four laps, within 15% in length, matching known wetness, no observed caution and lane visits within 15–120 seconds. The range allows an extra lap either side. A gap in coverage can force a new wait. Even an ordinary visit can hide repairs. Never infer the competitor’s compound, penalty or fuel load.

## Dashboard map

![Dash Studio preview with headers, team and rival cards, service plan and right-hand traffic strip](../Reviews/2026-12-17_Race_Engineer_Overview/Screenshots/Editor.png)

*Dash Studio preview · Fixed editor examples. Use this as a map. The cars, weather, coloured tags and targets are illustrative.*

**1 · Top row** — From left to right, tap **Race Remaining** for Race Plan, **Est. Stint Remaining** for Current Stint, and either **Track / Air Temps** or **Track Conditions** for Weather and Track. Tap an active banner to acknowledge it before using the hidden headers.

**2 · Right edge** — The strip title changes scale. **WIDGETS** at its foot opens Physical Traffic. It currently offers traffic information only.

|Row|Left card opens|Middle card opens|
|---|---|---|
|Top|Racing Ahead → class rival ahead|Class Leader → class leaderboard|
|Middle|Our Car → entry, H2H or Stint|Fuel & Stint → fuel, targets or confirmation|
|Bottom|Racing Behind → class rival behind|Next Pit Stop → local plan or adjustment|

### Getting home

**RETURN** at the top right of an ordinary detail goes straight to Overview, even several taps deep. It also cancels a fuel preview on Confirm. It leaves accepted changes in place. The optional automatic pit page has **DISMISS** instead.

**Try a safe route** — Race Remaining → RACE OVERVIEW → CLASS WINDOW → RETURN. You should be back at the six cards. Try the traffic scale and restore it before handing over.

## Rivals and class order

![Class page with eight slots, pace comparison label and Return button](../Reviews/2026-12-16_Race_Engineer_Package_3/Screenshots/Dashboard_Pages/Class.jpg)

*SimHub offline · Earlier Class layout. This shows the columns. A connected car list is required for positions.*

**1 · Class Leader** — Tap to open up to eight rows. Look for pinned P1 and your highlighted entry. Compare **LAST**, recent **AVG 3**, **Δ / LAP** and state. The comparison can use blended reference pace. It need not equal the difference between two last laps. Self-comparisons can be blank.

**2 · RETURN**, then **Racing Ahead** or **Racing Behind** — The upper class race is for position. The **TRACK NEAREST** row is physical proximity. Check who is in the pits before quoting a fight estimate.

|Example|Read it aloud|
|---|---|
|Gap +2.4 s, pace +0.32 s|“Ahead by 2.4, three tenths slower than us.”|
|Gap −3.8 s, pace −0.18 s|“Behind by 3.8, gaining nearly two tenths a lap.”|
|+2L or −1L|Two laps ahead or one lap behind. Do not read this as seconds.|

**Pace is rival minus team** on both sides. Positive can lack a plus on older details. Long gaps can use minutes and seconds. Check timing near a minute boundary if rounding shows 60 seconds. A fight estimate assumes the closing rate continues. Leader stint length and stops cover only observed running.

### Our Car and Head to Head

When this station is driving, tap **Our Car → HEAD TO HEAD**. Tap inside the widget to cycle **Racing**, **Track** and **Delta** for race, physical and driver lap references. Delta uses existing session and profile references. A missing reference can leave gaps. The link hides for spectators. A seat change on H2H can show an unavailable notice. Use class cards instead.

## Traffic and warnings

![SimHub replay showing a traffic approach banner and physical traffic at the wide scale](../Reviews/2026-12-17_Race_Engineer_Overview/Screenshots/Traffic.png)

*SimHub replay · A brief traffic message covers the headers. Private fields masked.*

**1 · TRACK TRAFFIC** — Tap the strip title for **±5 s** in close company or **±25 s** for a wider picture. The scale carries across pages. Read above the white **OUR CAR** row for cars ahead, below for cars behind. This is physical traffic across all classes, up to five each side. Close bars can overlap.

**2 · WIDGETS** — Open **PHYSICAL TRAFFIC / ALL CLASSES** for the wide view and its own scale control. A car outside the scale can keep its text without a marker. Use **RETURN** to go home.

### Decode one bar at a time

- Class colour and position help identify the car. An inverted rank can mark a matched same-lap race neighbour. The compact strip omits car numbers.
- **FAST! / SLOW!** flag a potential speed conflict. **OFF**, **OUT** and **PIT** describe a compromised car, out-lap or pits. **BAD**, **FRIEND** and **TEAM** are existing driver tags. **RCE** marks racing context. Only one status fits. A higher-priority tag can hide a lap difference.
- A traffic banner gives a short warning. It cannot reliably identify a unique bar. Check mirrors, spotter and car number before a directional call. Treat the timing as provisional, especially across the line.

> **Radio example** — “Faster class approaching, check mirrors.” Avoid promising a side or exact catch time from the banner. Neither a tag nor a low rating proves an outstanding penalty.

## Message priority and colour

![Red Box This Lap over the overview with a caution on the service card](../Reviews/2026-12-17_Race_Engineer_Overview/Screenshots/Box.png)

*SimHub replay · Earlier Overview revision. The urgent banner and the amber no-service cue answer different questions.*

**1 · Read the banner first.** During a race the first eligible, undismissed message wins.

|Order|Meaning and response|
|---|---|
|1 · BOX THIS LAP|Known off lane, usable progress and estimated reach below one lap. Verify fuel with the driver immediately.|
|2 · FUEL UPDATE REQUIRED|Unknown balance or overdue confirmation. Ask for a fresh report.|
|3 · Traffic|A brief approach cue, normally up to six seconds. Cross-check visually.|
|4 · PIT EST|Within five or ten minutes on a usable estimate. Rehearse the next stop.|

**2 · Check the card too.** Near a stop look for **NO SERVICES SELECTED** or a dry-tyre caution on a wet track. Tap the banner once to acknowledge it locally. A second message can appear immediately. The underlying card can still require action. Cleared conditions can recur, and a new trip or event can reset dismissals.

### Read the label as well as the colour

White is neutral or actual, grey secondary or unavailable. Green favours our team. Red text can mean slower performance. **Filled red** is a warning, **amber** a caution. Cyan often marks controls or manual choices. Violet marks calculated guidance. Reserve a fastest-lap interpretation for explicitly labelled best performance, normally magenta. A class badge is identity only. Older details vary.

## Race, stint and weather

![Current Stint in playback showing 30 seconds observed and no completed laps](../Reviews/2026-12-17_Race_Engineer_Overview/Screenshots/Stint.jpg)

*SimHub replay · Earlier detail capture. With zero observed laps, points can be zero while pace is still unavailable.*

**1 · CURRENT STINT** — Open from the second header or **Our Car → CURRENT STINT**. **REMAINING EST** uses supported fuel and pace. **OBSERVED** is time seen in this run. Read completed laps, recent three, average, best and points gained separately.

**2 · RETURN** — On Our Car’s Overview card, compare last lap with this stint’s eligible best. Here **+0.24 s** means our last lap was slower. A new best can read zero because the current crossing counts. Wait for a clean crossing after a swap or pit visit.

### Check the event

Tap **Race Remaining → RACE OVERVIEW** for time left, entry, points, observed trips and estimated pit lap. **CLASS WINDOW** opens Class. **RACE PLAN** returns to the schedule. A late connection can undercount trips. Verify both the team and the race session before counting stops.

**Incidents** — Read the team count only. Overview can show a count over dashes. A denominator elsewhere is unsafe for predicting a penalty or disqualification. Check the official session rules, simulator warnings and race control for remaining allowance, outstanding penalties and clearance.

### Check the surface before committing to tyres

Either weather header opens **WEATHER AND TRACK**. Overview gives **track then air** in °C. The detail lists **air first**. Read surface and any precipitation percentage separately. The detail can hide a negative temperature still visible in the header. Never convert a blank into zero. Check the driver’s grip report and simulator weather. There is no usable forecast map here.

## Strategy and fuel sources

![Strategy showing a local report, source and age, guidance and next pit stop](../Reviews/2026-12-16_Race_Engineer_Package_3/Screenshots/Plugin_Workspaces/After-Strategy-900.png)

*Synthetic WPF · Practice report of 41 L and 3.15 L/lap. The REPLAY label is part of this example.*

**1 · Read the source** in **RACE ENGINEER → STRATEGY** before repeating **FUEL ABOARD**. Check the last report and age as well as the current value.

|Source|What you can safely say|
|---|---|
|MEASURED|This station is identified as driving and has a current fuel reading. Even zero counts. It takes priority.|
|EST|An estimate from a report or previous measurement, reduced by distance travelled at adopted burn.|
|ASSUMED EST|Someone explicitly assumed a full tank after an eligible stop. Verify it urgently.|
|UNKNOWN or dashes|We have no usable balance. Ask the driver and avoid a range call.|

**2 · Check ADOPTED BURN** in litres per lap. The starting value can come from driving data or matching car, track and condition data. A local correction can replace it. The guidance panel uses this and any available bands. **NEXT PIT STOP** underneath controls the local service plan.

> **Spectating?** Never call those litres measured. “Last report 41, estimate 33.4” is useful. “We have 41” can put the car at risk. The clock beside the report ages in session time. A recent report can still be obsolete after a stop.

## Confirm fuel by keyboard

![Spotter replay with low estimated fuel after a deliberately entered practice amount](../Reviews/2026-12-17_Race_Engineer_Overview/Screenshots/Manual.png)

*SimHub replay · Earlier spotter trial with a synthetic 3 L report. The falling estimate triggered a warning. This is a test input, never a recommended race quantity.*

### Example at the end of a long green run

1. Confirm that the team is moving, off pit lane and reporting valid progress. Ask “Litres aboard **now**, and average burn?” Suppose the driver reports **41.00 L** and **3.15 L/lap**. Note lap and time.
2. On the plugin’s Engineer **STRATEGY**, click **RESET** to abandon any old typing. Enter **Litres** and **L/lap**. Use a non-negative quantity within capacity and a burn of at least 0.01. Press **APPLY** promptly.
3. Look for **Local fuel confirmation recorded.** Check **EST**, the last report, age and adopted burn. After 2.40 laps at 3.15 L/lap, expect **41 − 7.56 = 33.44 L**, displayed with rounding. Ask again if the numbers diverge.

### Correct only the burn

Focusing a fuel field starts the edit. If the prefilled litres text stays identical, applying a new burn preserves that opening quantity and time. For example, opening at 33.44 and changing to 3.20 after half a lap gives about **31.84 L**. This can span the timing line once progress agrees.

Changing the litres text makes it a report **at Apply**. Ask again if the driver’s report has aged. Even reformatting the same number can change the interpretation. RESET reloads current values. It cannot undo a confirmation already applied.

## Confirm fuel by touch

![Confirmation screen with paired adjustments, Discard Reload, Apply Adjustments and Current](../Reviews/2026-12-16_Race_Engineer_Package_3/Screenshots/Dashboard_Pages/Confirm.jpg)

*SimHub offline · Earlier confirmation layout. Real controls, no usable live values in this picture.*

**1 · Open and adjust** — Tap **Fuel & Stint → UPDATE FUEL AND BURN**. Compare **LAST MANUAL**, the draft **QUANTITY** and **BURN**, and the **CURRENT** line. Tap in steps of **±1 L** and **±0.1 L/lap**. Use the keyboard for precise radio reports.

**2 · Keep or abandon** — Tap **APPLY ADJUSTMENTS** once. Verify CURRENT and the plugin source, report and age before returning. **DISCARD / RELOAD** replaces the draft with the latest values. **RETURN** cancels pending edits and takes you home.

### Why did the value change on Apply?

A prefilled touch draft stays tied to the instant you opened it, even if you tap quantity. Suppose it opens at 40 L. You correct that opening figure to 41 L and burn to 3.10. Half a lap passes. Expect **39.45 L** on applying. With no starting estimate a new quantity is taken at Apply. Confirm both values. Never tap up from unknown to guess a balance.

> **Use RETURN to cancel.** In this build leaving through the traffic shortcut can leave a preview outstanding. Reopen from Fuel and reload before editing again. After a pit entry, another local change, a gap or a session switch, discard old figures and request fresh ones.

## Choose a fuel target

![Replay in observer mode with the fuel update banner above the fuel card and wide traffic strip](../Reviews/2026-12-17_Race_Engineer_Overview/Screenshots/Spotter.png)

*SimHub replay · Observer with insufficient fuel information. A visible race gap does not establish fuel range.*

**1 · FUEL UPDATE REQUIRED** — Without measurement, expect a reminder when a manual report has no age or reaches **20 minutes** of session time. An unknown quantity also needs attention. Acknowledging the message leaves the fuel problem unresolved.

**2 · Fuel & Stint** — After confirmation, choose **Push** for higher consumption, **Normal** for adopted burn or **Save** for lower consumption. Ask whether the driver can achieve that pace and burn. These buttons change guidance. The running estimate continues to use adopted burn. Update it separately if actual consumption changes.

### Read the pit call

- Check **SETTINGS → Fuel Strategy → Pit-in Fuel Reserve**. A 10% margin at 3.15 L/lap protects **0.315 L**, a fraction of one lap. The schedule’s 3 L exercise reserve is separate.
- **REACH EST** includes the fraction to pit entry and supported whole laps. At progress 100.4 with 6.4 laps of reach, the estimated pit lap is **107**. Add progress and reach, round down and add one. Check the driver’s lap convention. Remaining time also needs pace.
- **TARGET CALC** needs a feasible target inside supported consumption bands. A missing Push or Save value, pit location, pace or capacity can leave parts blank. Cross-check the active profile and conditions. Use the driver’s verified figures and a conservative agreed stop if guidance is incomplete.

## Prepare the stop

![Next Pit Stop local plan showing fuel, tyres, tear-off, repair and time estimates](../Reviews/2026-12-16_Race_Engineer_Package_3/Screenshots/Dashboard_Pages/Pit.jpg)

*SimHub offline · Earlier Pit page. Wait for valid values before touching a service.*

**1 · Open Next Pit Stop** — Fuel toggles between zero and **MAX**. Tapping a partial quantity jumps to MAX. Tyres cycle **OFF → DRY → WET → OFF**. Check the resulting label after every tap. The plugin’s Engineer Strategy workspace offers the same local plan.

**2 · ADJUST PIT PLAN** — Start at zero and use **±1 L** for litres to add. From MAX, minus starts at capacity less one. Set **TEAR-OFF** and, if eligible, **FAST REPAIR**. **NEXT PIT STOP** goes back to Pit. Changes take effect locally as you tap. RETURN is navigation only.

**CLEAR ALL** removes all services. **SELECT ALL** restores MAX, the last non-off compound (initially dry) and tear-off. Repair stays off. Check selections afresh on every visit. Changes to a forecast row do not programme this panel.

### Rehearse the last stop

Expecting 5 L at arrival and needing 41 L on exit? Plan **36 L to add**. If the expected arrival changes to 7 L, revise to **34 L**. Check the actual simulator’s units with the driver.

**BOX EST** models service using available tank space, rate, tyres and service rules. **TOTAL LOSS EST** includes lane loss and transition allowance. Do not add these twice. Repair or missing inputs can suppress estimates. Leave class exit unknown until independently verified.

## Entry to exit

![Replay after acknowledgment with another message over the same local no-service plan](../Reviews/2026-12-17_Race_Engineer_Overview/Screenshots/AfterBox.png)

*SimHub replay · Earlier Overview after acknowledgment. Traffic is now visible. The service warning remains.*

### One call, from preparation to exit

1. **Before the lane** — “Box this lap. Aim 41 aboard, expect five on arrival, add 36. No tyres. Sam stays in. Read back fuel and tyres.” Require the driver or authorised crew member to set and verify iRacing. Include tear-off, repairs and any substitution explicitly.
2. **Entry** — Note the lap and time. If enabled, **Automatic Engineer pit screen** shows the local plan. It offers fuel, tyres and all-service toggles. A banner tap acknowledges a message. **DISMISS** dismisses the overlay for this visit and reveals the underlying page.
3. **In the box** — Check official service progress. Compare the intended and actual work over voice. Do not treat a lane duration as proof of fuel or tyres. Check the outgoing interval in Stint History.
4. **Exit** — Verify the car, driver and new stint. Recheck lane duration, any measured rise and schedule drift. Entry invalidates the old fuel estimate. Ask for litres aboard after exit and confirm again off lane. Check the new source.

### When ASSUME FULL is appropriate

Only use the plugin’s **ASSUME FULL** if the crew confirms a full fill. It needs evidence of a measured rise above 1 L in lane, usable exit progress, capacity and burn, with no measured departure. Travel since exit is deducted. It cannot certify a full tank or provide a new manual report. For our partial stop, leave it alone.

## Hand over the shift

**Start ten minutes early.** Keep one person responsible for calls until the incoming engineer explicitly accepts. Switching engineers has no automatic effect on either PC. A driver change is a separate event.

### Outgoing engineer

- [ ] Read back event, car number, class, driver, race time left and current lap. Point out any gap in observations.
- [ ] Give last reported litres, lap, age, current estimate, burn, mode, reserve and pit lap. Say which items are assumptions.
- [ ] Read the next service, tyre compound, amount **to add**, expected loss, weather and actual simulator confirmation status.
- [ ] Give current duty row, drift, next two drivers and engineers, absences and agreed revision. Share a dated table through the crew’s normal channel.
- [ ] Review recent trips, notes, rivals, race control instructions, unresolved warnings and dismissed messages.

### Incoming engineer

- [ ] Open your own Overview and plugin. Confirm the same car, driver and moving clock. Check class order and scale independently.
- [ ] Compare the roster and plan. A late join can leave **FOLLOW FROM START** unavailable. Keep the written timing sheet. Never reconstruct missed observations as completed rows.
- [ ] Request a fresh fuel reading. Enter it on your station if spectating. Confirm the local service choices separately. Verify the actual stop with the driver.
- [ ] Agree who watches traffic, who calls the box and when to wake the next driver. Save any new note against the correct completed run.

> **Read-back** — “Car 77, Sam driving. Estimate five on arrival, add 36 for 41 aboard, dry tyres stay on. Driver still to confirm. I have the radio from lap 814.” Wait for the outgoing engineer to acknowledge the transfer.

[Quick reference](#quick-reference) · [Fuel report](#confirm-fuel-by-keyboard) · [Pit checklist](#entry-to-exit)

## Troubleshooting

![Spotter replay with missing race ranks while physical traffic is still visible](../Reviews/2026-12-17_Race_Engineer_Overview/Screenshots/Withdrawn.png)

*SimHub replay · Earlier build during a change of camera. Class rank and comparison data have withdrawn. Physical traffic is still populated.*

### The display stopped or the car looks wrong

1. Check SimHub game connection or replay playback, session, advancing time and the **Track Engineer race history and operations** setting. After roughly two seconds without advancing session time, live values can disappear. This also applies to paused replay. There is no confirmed frozen replay mode.
2. Resume and wait for fresh progress. Following a seek, disconnect, session change or identity loss, confirm the entry and active driver again. Recheck the plan state and get a fresh fuel report. Avoid relying on the previous estimate or interval across the gap.
3. If the number stays wrong, stop using the station for calls. Verify that this PC joined the correct team entry. Changing camera will not repair an incorrect registration.

### A driver just switched

Wait for a consistent entry, driver and lane state. A familiar name can lag behind a changed seat, particularly on detail pages. A missing lane value can look like **OFF**. Verify actual exit with the driver. Check **Driver Changes** and **Stint History** individually. If a lap, points change or service cannot be attributed, leave it unassigned.

**Fuel still blank?** Wait until off lane with settled progress, check the matching profile and ask for both litres and burn. RESET and retry when the lap and fraction agree. Use official driver data until the station agrees.

## Fallback procedures

![Class information visible again with a local fuel update still required](../Reviews/2026-12-17_Race_Engineer_Overview/Screenshots/Recovery.png)

*SimHub replay · Earlier Overview after rank recovery. Fuel still needs separate attention.*

### Missing or surprising positions

The class window follows the effective order, which can include **League Class** rules. Compare like with like before disputing a native simulator rank. Wait for a current leader, unique entry and valid lap progress. Positions, names and pace can return separately. If a name is stale, duplicated or inconsistent after a slot change, verify the number against official scoring and withhold driver-specific advice.

### Missing or unsaved history

**Loading** means wait. **Local** uses this computer. **Replay** keeps event data in memory. **Unsaved** or **Recovery required** means preserve a written record now. Avoid overwriting another event or promising recovery. Tell the team lead.

With SimHub stopped, the maintainer should preserve the whole plugin storage **RaceEngineer** directory, including **Plans**, event JSON, backups and temporary files. Only restore a checked matching backup with the originals protected. Never promote an interrupted temporary save by guesswork. Treat restored history as partial. A saved plan does not recover missing telemetry.

### Blank widget or broken layout

Check driver eligibility first for H2H. Compare the windowed dashboard with the tablet. Confirm the paired plugin and complete dashboard package, embedded widgets, file-name case and Roboto availability. Back up any owner edits before reimporting a known matching package. Use plugin and timing screens if the problem persists.

## Version notes

This guide describes the **17 December 2026** development baseline [8950204](https://github.com/Lalabot77/LalaRaceAssist/commit/89502046aac9e9455e3cd572bcfbdca781adb497). Confirm the paired build before rehearsal. It carries no race-readiness approval.

### What is still pending?

|Reference|How it affects a shift|
|---|---|
|[Draft #956](https://github.com/Lalabot77/LalaRaceAssist/pull/956)|Reliability changes around gaps and saved state remain under review. Use fresh reports after interruptions.|
|[Draft #968](https://github.com/Lalabot77/LalaRaceAssist/pull/968)|Depends on #956. Display validity, signs, temperatures, labels, resources and cancellation improvements are outside this baseline.|
|[#929](https://github.com/Lalabot77/LalaRaceAssist/issues/929)|Verify the remaining race and final fuel separately from the fixed schedule.|
|[#931](https://github.com/Lalabot77/LalaRaceAssist/issues/931) and [#938](https://github.com/Lalabot77/LalaRaceAssist/issues/938)|Team incidents cannot tell you the next penalty, the offender or whether a penalty remains.|
|[#932](https://github.com/Lalabot77/LalaRaceAssist/issues/932)|Paused replay can lose live values. Resume and recheck before using them.|
|[#939](https://github.com/Lalabot77/LalaRaceAssist/issues/939)|Traffic message identity and fallback timing need further validation.|

[Draft #918](https://github.com/Lalabot77/LalaRaceAssist/pull/918) and [draft #925](https://github.com/Lalabot77/LalaRaceAssist/pull/925) cover telemetry research and architecture. Neither adds controls.

### Before the first race shift

Practise a seat change, a partial fill and an interrupted report with the crew. Use windowed SimHub and the intended tablet. Make each engineer demonstrate which fuel number is measured, which is estimated and who actually confirms the simulator settings.

**About this edition** — The illustrations reuse reviewed examples. Earlier builds can differ in text fit and footer captions. Future design artwork is excluded. The editable Markdown guide is the source for the PDF. Keep the same edition on every station.

[Contents](#contents) · [Radio handover](#hand-over-the-shift) · [Quick reference](#quick-reference)
