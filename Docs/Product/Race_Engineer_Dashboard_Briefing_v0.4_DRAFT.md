# Race Engineer dashboard · Consolidated briefing v0.4

**Draft for owner review · 23 December 2026**
UKSIM · TASK 003 · #904 / #1014

The engineer should be able to identify the monitored car, notice an urgent message, compare opponents, verify fuel and agree the next service without losing the current view of traffic. This draft brings the accepted Overview and the two rounds of approved artwork together. Acceptance of the native result and any new data contracts are separate decisions.

[Overview v0.3](Race_Engineer_Overview_Technical_Briefing_v0.3.pdf) · [01–04 design decisions](Race_Engineer_003B.md) · [05–14 design decisions](Race_Engineer_003C.md) · [General detail baseline v0.2](Race_Engineer_Technical_Briefing_v0.2.pdf)

## Reading the display

The 1200 × 800 layout reserves the top 94 pixels for navigation and alerts. The Overview header has four destinations. The main area pairs three racing tiles with class, fuel and pit information. The right strip normally holds the chosen widget. A large table or full reference uses the available width. Detail RETURN normally goes home. Adjust goes back to the pit plan, and DISMISS closes only the active visit.

![Native Overview with illustrative physical traffic](../Reviews/2026-12-23_Race_Engineer_003C/14/Live.png)

Read white as the normal foreground, cyan as control or heading, violet as estimated guidance, and inverse white as our car. Red and green depend on the comparison shown. Negative rival-minus-team pace warns of a faster rival. Negative team-minus-reference lap time favours the team. Signed gap alone indicates direction. An alert covers the underlying header actions. Acknowledge the visible message only. A continuing cause can remain on the relevant card.

REAL uses UTC with Z. SIM uses simulation HHmm. Plan starts marked LOC use the original schedule's local text. Keep the time-zone and simulation solar-event work separate. The examples throughout this document use illustrative data.

## Screen map and acceptance questions

|Page|Entry and task|What to confirm before operational acceptance|
|---|---|---|
|[01 Race Plan](../Reviews/2026-12-22_Race_Engineer_003/003B/01/Comparison.png)|Race Remaining → assignments and service intent. Tap remaining again for Race Overview.|Confirm Follow status, held rows, local start times and the original plan. Decide which missing summaries to fund.|
|[02 Current Stint](../Reviews/2026-12-22_Race_Engineer_003/003B/02/Comparison.png)|Est. Stint Remaining → elapsed, progress, eligible pace and incidents.|Check a partial stint, driver change and unknown incident threshold under #931.|
|[03 Weather](../Reviews/2026-12-22_Race_Engineer_003/003B/03/Comparison.png)|Track / Air Temps → six conditions cards.|Check the difference between current precipitation and surface. Verify wind convention and simulation date.|
|[04 Track Map](../Reviews/2026-12-22_Race_Engineer_003/003B/04/Comparison.png)|Track Conditions → tap the native map for static or driver heading.|Check actual geometry, team marker and loss of driving authority.|
|[05 Racing Ahead](../Reviews/2026-12-23_Race_Engineer_003C/05/C-Comparison.png)|Racing Ahead → RACE or TRACK.|Confirm a positive racing distance and a closing estimate only when our car is faster.|
|[06 Our Car · Head to Head](../Reviews/2026-12-23_Race_Engineer_003C/06/C-Comparison.png)|Our Car → RACE, TRACK or PB. Tap the body for full size, centre lower card for Stint.|Confirm reference scope and observer withdrawal. No stale driver after a swap.|
|[07 Racing Behind](../Reviews/2026-12-23_Race_Engineer_003C/07/C-Comparison.png)|Racing Behind → RACE or TRACK.|Check negative distance separately from negative rival pace. A faster rear rival is a threat.|
|[08 Class Leaderboard](../Reviews/2026-12-23_Race_Engineer_003C/08/C-Comparison.png)|Class Leader → CLASS or TRACK.|Verify leader and team at P1, an eight-row window and withdrawal when order is lost.|
|[09 Estimated Fuel and Stint](../Reviews/2026-12-23_Race_Engineer_003C/09/C-Comparison.png)|Fuel & Stint → choose PUSH, NORMAL or SAVE.|Check source, selected reach, reserve and permanent target at maximum lengths.|
|[10 Manual Fuel Confirmation](../Reviews/2026-12-23_Race_Engineer_003C/10/C-Comparison.png)|Tap quantity, burn or update → edit report.|Reload, apply after movement, reject a stale draft, cancel through each exit.|
|[11 Next Pit Stop](../Reviews/2026-12-23_Race_Engineer_003C/11/C-Comparison.png)|Next Pit Stop → local service plan.|Check box and loss estimates. Require a qualified projection for rejoin advice.|
|[12 Adjust Pit Plan](../Reviews/2026-12-23_Race_Engineer_003C/12/C-Comparison.png)|Adjust Pit Plan → volume and services.|Verify custom quantity to zero, repair availability, CLEAR ALL then SELECT ALL and return to 11.|
|[13 Automatic Pit Screen](../Reviews/2026-12-23_Race_Engineer_003C/13/C-Comparison.png)|Automatic entry when enabled and in lane.|Check masking, DISMISS, repeat entry and reset after a generation change.|
|[14 Graphical Widget Gallery](../Reviews/2026-12-23_Race_Engineer_003C/14/C-Comparison.png)|WIDGETS → select an entire column.|Retain the choice through navigation. Check rapid repeat taps, dense threats, both scales and multiple displays.|

## Three operational checks

1. **Before handing over** verify team number, current driver, active role, clock and class. If authority is missing, a blank reference is expected. A physical neighbour can still be valid while class order is unknown.
2. **Before confirming fuel** compare measured or estimated balance with the last report. The draft stays separate until Apply. Do not read dashes as a zero burn or a confirmed fill. Verify the correction after moving across a lap boundary.
3. **Before a stop** check the local plan against the simulator and the driver. A service selection describes intent. No control here sends a pit instruction to the simulator. Verify actual work and reconcile Follow after exit.

## Decisions requested

Review the native comparison in page order. Decide whether to accept the presentation with its explicit gaps, then prioritise a separate Engineer contract for rival context, fuel previews, service timing or exit prediction. Keep the existing threshold, remaining-race and TASK 002 acceptance work independent.

Use the [01–04 review](../Reviews/2026-12-22_Race_Engineer_003/003B/README.md) and [05–14 review](../Reviews/2026-12-23_Race_Engineer_003C/README.md) for individual approved, native and editor images. The [maintenance guide](../Features/Race_Engineer_Dash_Studio.md) covers implementation. This draft leaves all three original PDFs and the earlier review evidence intact.
