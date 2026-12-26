# TASK 003D · Race Engineer owner decisions

## Reading the pack

Use START-HERE.txt for the commission. This register captures the final review decisions and implementation boundaries. It supersedes earlier imagery wherever they differ.

- **01-Selected** contains five selected design references. Use RETURN B and alert treatment 2 for geometry. The five-symbol sheet supersedes the earlier example glyphs. Use 10 B for live edits, 14 Pit Exit for the road drawing and 14 A for Gap Trend.
- **02-Layout-guides** contains six newly drawn diagrams of the agreed changes. They illustrate placement with fictional values. They are neither separate owner approvals nor SimHub captures. Never copy example values, estimates, exact timings or thresholds into runtime logic.
- **03-Review-history** contains the 13 earlier comparison sheets covering 01–14. Ahead and Behind share a sheet. These preserve the underlying layout references. In particular, obsolete draft controls, pit timing rows, separate Wide Traffic and combined Pit Exit / Rejoin are superseded.

## Source and scope

Read root AGENTS.md and Docs/Project_Index.md first. Follow the active policy paths from the index, including Docs/Internal/CODEX_CONTRACT.txt, Architecture_Guardrails.md, CODEX_TASK_TEMPLATE.txt and Codex_Permissions.md in that directory. Treat Code_Snapshot.md as orientation only.

Read Docs/Subsystems/Race_Engineer.md, Docs/Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md, Docs/Features/Race_Engineer_Dash_Studio.md, the current HMI standard and Docs/Product/Race_Engineer_003B.md and Race_Engineer_003C.md. Check the linked 003B and 003C review records. Compare accepted main separately from G and the PR. At 003C, G was 46c822d552b8cf98435c49c92ca9419244d6be71 and the dashboard archive SHA-256 was 6538179D0E1D1C6CAFC107FD4711B03E75CED8DA02A9E2C5FE22E06771CF0C73.

This is a dashboard and documentation commission. Trace existing Engineer, SimHub and other available properties to their actual subjects, units, validity and update behaviour before requesting new ones. A property present while driving may refer to the wrong car while observing. Preserve camera-independent team identity, driver protections, read-only Strategy inputs, local planning and command silence. No edits to shared systems, plugin contracts, Follow, fuel accounting, learning, lifecycle, Strategy or other installed dashboards. Keep #903, #904, #919, #929, #931 and #932 boundaries. Never merge historical #985.

For missing capabilities give the smallest proposed owner, source, contract, guard and test. Leave unsupported data clearly unavailable. Retain a working control until its complete replacement is safe. Do not simulate transactions with chained button presses or display an uncommitted change as accepted.

## Common presentation

Keep the Overview grid and native editable 1200 × 800 construction. Use meaningful groups, reusable shared layers and widgets, labelled controls, representative editor Text and the existing licensed Roboto faces. No screenshot backgrounds or fake operational data. Preserve original navigation, target sizes, readability and protected hit areas.

- **RETURN B** uses the cyan outline, bent arrow and white label. Automatic pit uses × DISMISS for the current visit.
- **Alert 2** uses rounded corners, border, symbol, divider and message. Warning uses a red octagon with an exclamation mark, Caution an amber triangle with an exclamation mark, Advisory a cyan diamond with an exclamation mark, Info a circled i and Note a folded page. Retain the established priority and tap acknowledgement. BOX THIS LAP and FUEL UPDATE REQUIRED take precedence over traffic. Mask underlying touches. Preserve the existing Rejoin artwork.
- **Clocks** show REAL as UTC HHmmZ by default and SIM as simulation HHmm. Use compact Overview clocks and the larger shared detail header where applicable. Optional local time with zone and date-correct daylight saving needs an authorised setting. Keep planned local starts explicitly identified until a supported conversion exists.

## Screen register

**01 · Race Plan.** Keep four schedule rows, driver and engineer assignments, fuel, tyres, Follow status and Race Remaining access. Distinguish original plan, working forecast and actual events. Audit planned stops, duration, service estimates, summaries, schedule offset and lapping forecasts. No new optimisation.

**02 · Current Stint.** Keep the larger header clocks and team incidents against the verified next threshold. Show an unknown denominator if unsupported. Keep duration, progress, laps and qualified pace. Check tyre history, continuous and total driving time, comparisons and deltas.

**03 · Weather.** Six cards with aligned track / air temperatures in °C, trend when qualified, precipitation intensity, surface, wind and humidity. Locate and verify the existing SimHub intensity property and wind convention. Put next sunrise bottom left and next sunset bottom right using simulation time. No incident header.

**04 · Track Map.** Keep native static and driver-heading modes. Maximise map area, put track state beneath it, temperature bottom left and actual cars on track bottom right. Class SOF only if room. Omit the wind arrow in dynamic mode. Verify the team marker independently of camera.

**05 and 07 · Racing Ahead and Behind.** Use mirrored layouts. Separate class race order from nearest same-class physical traffic. Keep identity, gap, pace, ratings, timing, services and status tied to the same rival. Ahead gaps positive, behind negative. Rival pace minus ours gives negative for a faster rival. Use existing qualified FightLaps only when closing. Withdraw stale comparisons on target or rank change.

**06 · Our Car.** Keep the black background and existing H2H children for RACE, TRACK and PB with expanded views. Observer H2H must follow the team car. Verify ownership before exposing data and preserve the driver guard. Show closing on outer panels. For the centre comparison identify last lap versus eligible stint best until a genuine live reference is available. Keep Current Stint accessible.

**08 · Leaderboard.** CLASS pins P1 in purple with a strong separator and highlights our car once in white. Show three either side where possible, redistribute near the edges and avoid duplicate P1 or team rows. At P2 allow six following cars. Stack team and driver, show last lap, raw last-three average and comparable pace delta. Use minute formatting from 60 seconds and laps only when supported. Check Opp.AheadN/BehindN.LapsSincePit and PIT, OUT, PB states. Revalidate row identity before drill-down. TRACK shows all classes, five each side, with position, number, driver, class, signed gap, pace delta and status.

**09 · Estimated Fuel and Stint.** Keep target burn prominent in the title. Show fuel source, burn, reserve and PUSH / NORMAL / SAVE with a strong cyan active outline. Use consistent StintFuelMath results for simultaneous one-decimal reach where available. Keep confirmation age and lap. Highlight UPDATE in amber at the 20-minute reminder and preserve the main alert. Fuel, burn, reserve and update open 10.

**10 · Fuel controls B.** Use three live rows. Quantity ±1 L, burn ±0.1 L/lap displayed to two decimals, pit reserve ±5 percentage points within 0–30% of one lap. Show the equivalent litres. Inherit the setting as the initial value and keep overrides local to Engineer. Synchronise dashboard and plugin. Never overwrite measured fuel, global Strategy settings or the original plan.

Fuel or burn edits highlight CONFIRM FUEL in amber. Only explicit confirmation records quantity, lap progress and time and resets confirmation age. Reserve alone does neither. Preserve revision checks and account for movement exactly once. With full live editing, remove Apply and Reload and keep edits on RETURN and WIDGETS. No ASSUME FULL. If existing actions only support drafts, retain both cancellation paths and identify the required Engineer change before switching semantics.

**11 · Next Pit Stop.** Four equal-height rows. Fuel, tyres and Clear All / Select All first. Then PIT LANE TIME, BOX TIME and TOTAL PIT LOSS, keeping transit and service distinct and counting each component once. Then current ABS, TC and brake balance. Finally BEHIND / OUR CAR / AHEAD on exit, white emphasis on our car and no EST footers in that row. Label overall projections clearly. Show the selected service rule where space permits.

**12 · Adjust Pit Plan.** Direct ZERO and MAX with ±1 L. Check MAX minus one against actual available headroom. No intermediate MAX on a ZERO request. Four tyres cycle OFF / DRY / WET. Keep tear-off and fast repair. Use cyan on, blue wet, grey off, and preserve the ability to deselect an already selected repair. CLEAR ALL in red becomes SELECT ALL in green. Restore MAX, previous planned compound and tear-off, never auto-select fast repair. Changes are local. Show total loss and a short read-only reminder of the selected fuel/tyre rule, including sequential, simultaneous or configured NEC behaviour. Show pit lane, tyre and refuelling times using the existing service model. RETURN goes to 11.

**13 · Automatic pit.** Reuse 11. Show PIT STOP IN PROGRESS and the actual phase in the header, from entry through approach, box and exit. Change the timing row to lane elapsed, box elapsed and estimated time to exit. Use the enabled automatic trigger, no WIDGETS navigation, visit-specific DISMISS and rearm on the next genuine visit.

**14 · Gallery.** Keep four selectable columns. A full-column tap selects and returns to Overview. RETURN preserves the prior selection. Strong cyan selection highlight. Validate repeated touches and propagation to other displays.

1. Live Traffic combines ±5 s and ±25 s using the header toggle. Protect the team marker, actual gap anchors, edge handling and qualified threat priority.
2. Gap Trend replaces Wide Traffic. Plot the racing rivals ahead and behind over the last five laps, oldest first, with current gaps and gain or loss from our perspective. Reset each series on rival change. Do not connect missing samples.
3. Pit Exit alone uses the road, curved merge arrow, fixed team marker and predicted cars ahead and behind. Show exact signed gaps. Compress spacing for proximity and use amber or red only for supported threat states. Show automatically during the relevant pit phases and restore the previous selection afterwards. Do not substitute live traffic for an unavailable prediction.
4. Class Progress retains the compact eight-row view with class gaps and qualified PIT, OUT or PEN states.

### Rejoin Assist is separate and unchanged

Inspect Dash Files/Lala-Alerts Overlay.simhubdash on GitHub and compare the owner's existing working overlay. In LalaAlerts.djson the RejoinAssist parent hosts DashRejoinWidget.djson. Reference child SHA-256 at review was 529d9f87a117c9964f836c3629cb542db1dc0be23d04e538ca4bbae24dcc34cb. Verify the source and copied payload. Preserve the parent gate as well as the child.

```text
[LalaLaunch.RejoinAlertReasonCode] > 50
and [LalaLaunch.OverlayDashShowRejoinAssist]
and !(changed(20000, [LalaLaunch.MsgCxPressed]))
```

Reuse the complete existing automatic popup and trace its current tap-to-clear routing. Preserve enablement and the 20-second cancellation rule. Fit through the outer host only. Do not rewrite the child, invent a new trigger, change thresholds, write to a read-only property or add a gallery option. If the working copy differs or observer routing is unsupported, report the mismatch before changing behaviour.

## Evidence and briefing

- Review deltas against 003C's 18 root definitions, 767 root items, 14 widgets and 20 actions. Check navigation, stale identities, unavailable input, measured zero, repeated touches, alert masking, draft safety, service states and widget restoration. Verify packaged child, parent and acknowledgement paths separately.
- Report compilation with Visual Studio MSBuild Release Any CPU, .NET Framework 4.8 and C# 7.3 where applicable, automated logic, static/integration checks and licensed runtime separately. Review Property Snapshot coverage. Label skipped checks and distinguish illustrative renders from real telemetry.
- With fresh allocation only, use the original licensed installation, Live mode and targeted protection. Verify the installed pair, protect user data, inspect native editing and navigation, remove temporary definitions safely and release access to Dev Control. Retain physical tablet, connected, first-paint and endurance gates.
- Update the existing v0.4 draft and generate the corresponding searchable illustrated PDF with navigation, screen states, units, priorities, service assumptions, design exceptions and a source/verification matrix. Check every rendered page and link. Preserve v0.2 and v0.3. Update the canonical HMI text and matching PDF with the common standard. Other dashboards adopt it in later scoped work. List guide images to refresh later.
- Synchronise relevant maintenance and subsystem docs, index, status and changelog. Preserve the 003B/C records. Publish review-safe evidence under a distinct 003D folder on the existing branch. Show approved reference and current result together, with editor and unavailable states where relevant. Record blockers and rollback points without opening an administrative PR.
