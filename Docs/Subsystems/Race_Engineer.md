# Race Engineer

## Racing DEV · Scored laps and current race

[CORE 030D](../Internal/Racing_DEV_030D.md) captures stint eligibility on the player's completed-lap transition. Require a matched shared score and agreeing indexed time before adding pace. Pending last lap can be blank. A new incident belongs to the next interval. Lane entry, identity loss, gaps or timing reset can discard a pending result. Stint and last-three calculations keep Engineer's surface and incident policy. Other cars still use indexed evidence. A raw class rank alone cannot populate an unverified comparison.

RE.RaceRemaining and the Overview race field show a qualified duration or the current lap budget with LAP or LAPS. RE.RaceRemainingSec is absent on the lap basis. An invalid race basis leaves a placeholder. Session identification, event storage and access to commands are unchanged.

## Temporary sessions

[CORE 030C](../Internal/Racing_DEV_030C.md#functional-parity) accepts explicit zero session IDs for local observation. A fresh unique player entry still needs a valid clock, roster, number and positive participant or team identity. With either ID zero, RE.Event is a local generation label and storage is Temporary. Never open the Engineer event store or resume a previous event from that label. A repeated raw pair can begin a new generation. A menu playback indication permits car and track identification while suspending verified race work. A verified observer can follow the entry without lending driver samples.

## CORE 030A · Isolated Race Plan examples

[Example instructions and assumptions](../Features/Race_Engineer_Guide.md#racing-dev-examples). Each selection creates a fresh EngineerPlan and EngineerSession. Only the example subdirectory derives from the parent plan folder. The nested EngineerView receives no planner, event connection or action registrations. It exposes Race Plan and Driver Rotation. SaveOriginal and Latest operate inside Plans/Examples/A through D, outside the top-level original file search. Closing unloads the copy and returns to the existing view. No Follow, adoption, recovery or profile writes. The connected [host classification](../Internal/Racing_DEV_030A.md#observation-and-commands) still precedes Engineer updates.

## CORE 029 · Driver observation

This draft preserves the [003F source](https://github.com/Lalabot77/LalaRaceAssist/commit/47ea4d1d772effb01a89716bc4f0808dd46c696f) and [003G tablet contract](https://github.com/Lalabot77/LalaRaceAssist/blob/8ed026227b460c536557825be3195dc8500252b7/Docs/Subsystems/Race_Engineer.md). EngineerContext selects the represented team. EngineerSession projects coherent crossing comparisons, qualified credentials and weather. Missing authority can withdraw fields independently. Use the installed 003G DEV v0.1.1 for passive observation only. The repository package remains on main’s design. See [limits and pairing](../Internal/Connected_Race_029.md).

For operating procedures see the [Race Engineer team guide](../Features/Race_Engineer_Guide.md).

## Actual fuel for future Follow work

Consume the [Fuel Model completion](Strategy/Fuel_Model_Subsystem.md#actual-fuel-added) in the matching driver, session and pit visit only. `Result.Completed` carries nullable, unrounded litres. Positive is delivered uplift, zero is observed no rise, null is insufficient evidence. `Interrupted` cancels the observation without a completed stop. Do not poll provisional litres, infer litres from RefuelObserved or carry a result across authority changes. No new Engineer input, observer authority or Follow behaviour ships here. Strategy continuation remains separate under #929.

## Overview v0.3 · #904

The [ten-page Overview brief](../Product/Race_Engineer_Overview_Technical_Briefing_v0.3.pdf) replaces only the Overview portion of the v0.2 baseline. Use the matching candidate plugin and dashboard together. See the [source matrix](../Reviews/2026-12-17_Race_Engineer_Overview/Matrix.md) and [editing guide](../Features/Race_Engineer_Dash_Studio.md).

The existing Engineer publication owns the new read-only presentation. It checks the team, generation and source freshness before constructing a new frame. SessionType 400–430 qualifies race time and race alerts. For a current target, match the indexed roster and user before displaying driver-specific context. Disagreement can leave a valid class position without a name. A physical neighbour alone never supplies the race rival. A matched nonzero lap relationship can replace the signed time gap. Otherwise retain time. Compare rival pace minus ours on both sides. The leader uses existing blended paces and shows only observed stops. Suppress self comparisons. Show the last lap delta against the best including that lap only on a matching eligible crossing. Clear the crossing on a gap, lane, substitution or reset. The three-lap average gate is unchanged.

The traffic widget draws up to five current CarSA slots per side. Match index, number, user and indexed progress. A confirmed current class neighbour on the same lap receives inverse rank. Conflict, compromised/out/pit, existing driver tags and lap or racing context share one status cell. Proximity and directional conflict change paint order only. A textual approach notification lacks stable car identity, so never use its ETA to pick a bar. Safety rating cut-offs, active penalties, PB transitions, class lapping/exit predictions and weather intensity codes require further evidence. Show team points over -- until #931. #932 retains stale withdrawal. #929 remains independent.

With a valid local plan and known off-lane state, BOX THIS LAP requires a supported reach in [0,1) and coherent progress. Unknown balance or overdue manual confirmation prompts FUEL UPDATE REQUIRED. Order is box, fuel, ordinary traffic, then five/ten-minute stops. Acknowledge locally. The ordinary traffic banner expires after six seconds. A tap at expiry leaves the next approach eligible. If operational inputs are absent, withdraw fuel guidance and keep the other supported fields available. An unresolved condition keeps a card cue. A cleared condition can recur, and generation or trip changes reset suppression. A caution may replace loss/exit with no services near the stop or dry tyres in known wet conditions. No changes to driver warnings, authority, learning, profiles, Strategy, storage or command paths.

## v0.2 milestone coverage

The owner accepted #927 as a development milestone with incomplete HMI coverage. [Technical briefing v0.2](../Product/Race_Engineer_Technical_Briefing_v0.2.pdf) governs the design alongside the separate [HMI standard](../Product/HMI_Design_Standard.md). The design examples are illustrative. See [evidence and verification limits](../Reviews/2026-12-16_Race_Engineer_Package_3/Verification.md) before relying on a field.

|Briefing pages|Current implementation|Open work|
|---|---|---|
|1–6, 30–33|Independent local context, observation, recovery and authority checks|Full endurance, driver lifecycle parity and connected verification|
|7–8|Four headers, six tiles, scale controls, traffic, RETURN and message mask|Final visual review, tablet targets and native conditions destination|
|9–12|Upcoming schedule, current stint and observed weather|Recent comparisons on tablet, weather detail, native map and verified team marker|
|13–16|Class rivals and separate physical neighbour, driving-only H2H, pinned class table|Subject selector, attributable references and observer fallback|
|17–20|Local fuel corrections and shared service intent|Full service breakdown, attributable car controls and reliable rejoin information|
|21–22|Physical traffic scales, local acknowledgements and optional pit screen|Four-widget gallery, remaining alert types and arbitration checks|
|23–25|Permanent tab, original schedule, forecast and isolated Strategy trials|Full remaining-race feasibility awaits #929|
|26–29|History, competitor observations, roster and unavailable intervals|Graphical timelines, comparison charts and verified longer observations|

The verified development installation may remain on the owner laptop. Retain rollback copies before replacing an installed build. No public release or Daytona readiness is implied.

See the [Dash Studio owner guide](../Features/Race_Engineer_Dash_Studio.md) and [screen map](../Reviews/2026-12-16_Race_Engineer_Package_3/Navigation.md). The tablet uses 5 or 25 seconds either side of the centre. Cars beyond the scale retain their text and lose their marker. Race remaining goes straight to the schedule. Conditions uses Weather while the map is unverified. RETURN stays available alongside detail alerts.

## Package 3 · Class presentation

In the retained RE.Track detail fields, number and class share a label. The compact widget omits car numbers. Distance and the wide view use the full signed lap difference once. The CarSA short status caps lapping text at nine and is suppressed only for those two lapping states. Other statuses such as OUT remain visible.

The display adapter converts Opponents closing rate to rival minus team for the rear target. A negative delta means a faster rival on either side. A positive delta indicates a slower rival. Gap signs continue to describe position, not pace. Class cells use the same current rows and pinned leader as the existing lines. Lap times use minutes and seconds to milliseconds. Missing lap times remain unavailable. No driver, Strategy, Opponents, logging or action contracts changed.

## E follow-up · Final tank and service rate

Final tank L sets an explicit exit quantity on the last future stop. Choose All future with the preceding stop unlocked. Planned arrival fuel cannot be removed. Rate L/s applies to eligible future services in scope. The service owner receives only the difference. The last run uses the specified onboard quantity and the same reserve and reachable-lap calculation. The table shows fill-to litres or MAX. Changing run count resets the last quantity. This does not determine whether the race can be finished. #929 tracks detached continuation.

## G · Handover and recovery

Pit exit refreshes the selected lane and fuel-rise evidence without replacing an unsaved note. RE.Driver withdraws on expired frames. Detail traffic starts below the alert mask and tear-off shows unknown when local controls are unavailable. Invalid totals, excessive trips, overlapping observations and non-finite lane durations require recovery. Synthetic consecutive visits preserve separate short intervals. Genuine closely spaced stops and sustained driver parity remain open.

## G · Same-frame precision

EngineerContext keeps finite float and double values in binary. The previous default Framework text conversion could round the very same tick behind the owner. The one-second maximum owner age stays unchanged. Opponents fight estimates at its 999-lap ceiling are withheld. No change to driver classification, League Class or Strategy.

## F · Tablet and local services

The four equal headers show time, estimated stint remaining, track before air and surface. A full-width mask covers them during messages. Race → Race Plan shows four rows from the local forecast. The overview has two columns of three tiles and a centred CarSA ladder. Tap its scale header for 5/25 seconds. Class uses eight slots, highlights the team and includes available last, observed three-lap mean and rival minus team pace. One local button clears or restores services on both surfaces. Ordinary traffic precedes time reminders but follows box and fuel warnings. Driver-only assistance, radio, unverified penalties, car controls and precise rejoin advice remain unavailable. No additional Engineer switches for unsupported messages.

## E · Schedule drift and trials

Race Plan opens on the working schedule. Expand Planning Inputs to edit local assumptions. Strategy → What If previews changes to the first future run or all future runs. Explicit laps, burn, pace, tyre cadence or compound override the working copy. Live bands require available operational values. Apply checks the originating revision, generation, locked rows and band again. Discard leaves the forecast alone. Follow requires coverage from pre-green with no partial stints. It locks planned rows through the current run, leaves observed results in Stint History and replaces elapsed time at pit boundaries. The next exit replaces provisional lane loss. Displayed drift compares against an original with matching start when available. Interruptions can detach follow. Stop count is fixed. Service uses the existing timing owner. No race finish, optimal final refuel, remaining-race optimisation or arbitrary continuation is inferred. Those require a detached Strategy solution for that state.

## D · Competitors

Competitors keeps in-memory history within one event generation by class, team (or solo user) and car number. Opponents owns class order, reference pace and progress gaps. Missing rows interrupt coverage. The class view offers ±3 filtering, selected lane or stint history and up to 24 recent gap samples at 15-second intervals. The lap range uses the last two contiguous observed runs (at least four laps, lengths within 15%, one-lap padding, same known wetness and no observed caution). Lane durations outside 15–120 seconds disqualify comparisons as a conservative screen. Normal-duration repairs cannot be distinguished. No tyre or fuel inference. Verify thresholds on replay before relying on estimates.

## C · Stint History

Stint History lists intervals up to pit entry including short runs. Select a row for session boundaries, lane time and measured fuel rise. A lane duration alone cannot prove service. Filter by driver name. Save Note stores up to 500 characters on a completed interval. Replay stays in memory. Comparisons require three eligible laps and complete coverage. Negative delta is faster. Driver Rotation totals include only complete single-driver intervals and team points during those intervals. Boundary changes stay unassigned. No individual blame or fair-share inference. Older records without driver identity remain unattributed.

## B · Race Plan and Driver Rotation

Add an ordered roster in Driver Rotation. Runs repeats a driver. Optional unavailable periods use local dates and times. The next different driver defaults to engineer. Single-person rotation flags dual duty. Race Plan uses a specified number of runs, initially full tanks. The reserve is in litres on each run. Formation applies once. Unless the final tank level is overridden, each service fills to capacity at the entered effective linear rate using parallel or sequential service. The last row ends the schedule with no added stop. No race finish prediction. LIVE reads active data. MANUAL reads the currently selected manual planner only. Otherwise enter local inputs. Build Forecast applies fields. Select a row and Update Row to change driver, engineer and tyres. Save Original creates a timestamped schema 1 version in RaceEngineer/Plans. Load Original opens the latest. Forecast edits are local in memory. Copy or print an explicit built schedule. No Strategy mutation.

## A · Authority and recovery

Offline selection is local. An immediate command stage and authority change share a lock. Delays remain outside it. Frames expire two seconds after session time last advanced. Constant readings with advancing time are valid. Class rows require owner build age within one session second, unheld identity, matching car number and indexed position. Event reads wait on earlier writes on a background queue. Loading withdraws edits. For recovery stop the host, preserve both files and restore a validated matching prior revision. Corrupt data is never overwritten. PUSH below adopted burn or SAVE above it is withdrawn, as are infeasible targets.

## Tablet prototype

The four top areas open race, current stint and conditions details. The six main tiles open racing ahead, our car, racing behind, the local class window, fuel and the next stop. The physical strip positions bars by seconds on the selected ±5/25 scale. WIDGETS opens Traffic. Return goes home. Tap a traffic message to dismiss it locally. A changing ETA does not restart the six-second overlay for that position and class. The traffic column separates identification from gap and status. Class P1 reads the existing Opponents effective leader and gap without feeding its pace cache. Auto pit is optional. Enable Automatic Engineer pit screen in Settings under Dashboards. The opaque panel opens on lane entry. Dismiss below the service controls keeps the plan and hides the panel for that visit. Fuel preview changes become active only on Apply. Reload refreshes a stale preview. All services are local.

This prototype has no readiness claim. Class window pins P1 and fills spare rows from the other side using owner class rows. Team rank in the window follows effective class order. Pit reminders at ten and five minutes require a credible estimate and are locally dismissible. Turning off Engineer tracking leaves the driver protections and identity diagnostics in place. The existing H2H is restricted to observed driving. Return is at top right. Acknowledge any active alert before returning. No spectator PB, inferred repair duration, track map, unverified pit exit, complete warning arbitration or connected command workflow.

## Plugin tab

Open Race Engineer after Strategy. Strategy edits current fuel and next service. Reset discards typed fuel values. Race Plan copies planning inputs without changing Strategy. History lists observed intervals and driver changes. Competitors separates class rivals and physical neighbours. Offline planning and rotation remain available.

## Fuel and service

An edited keyboard quantity or a newly entered amount with no previous estimate reports litres at Apply. Dashboard adjustments to a prefilled quantity and keyboard burn-only edits retain the opening progress and time. The new burn applies over the distance travelled while editing. Reload if the preview was invalidated. Measured driving fuel takes priority. The Strategy dashboard requires Fuel.Burn.TargetValid for its TargetBurn display. A missing validity flag shows dashes. Manual or last observed fuel decreases by adopted burn, independent of selected guidance. The 20 minute reminder uses session seconds. Lane entry and gaps withdraw anchors. AssumeFull requires evidence of rising measured fuel, coherent exit progress and explicit local selection. Distance since exit is already consumed. A measured departure cancels this option. No automatic refill. Never infer tyre work from lane time.

Reach uses the shared StintFuelMath and current one-lap reserve setting. Remaining time and local service estimates assume selected burn, known pit geometry, pace and arrival balance. Service time uses the local selection. Add normalised lane loss and the pit transition allowance once. No lane evidence leaves total loss unknown. Observer burn bands and pace require a matching car and track profile, with last-three pace as an observed fallback. Fast repair requires a finite available allowance and suppresses unmodelled time. Local Clear removes all services. Select restores MAX, previous compound (initially dry) and tear-off. No action sends a simulator command.

## Overview

At the existing 250 ms update, match CarSA player for physical all-class traffic and Opponents player for race rivals. Native class position is separate from effective order. Withdraw the race view on absent current rank or target progress. Read gap and pace values from the subsystem, with signed display text (+ ahead, − behind). Use RE.Acknowledge for the current local Engineer banner only. Stint elapsed describes coverage. Remaining time needs a fuel estimate.

## Local event history

RaceEngineer under plugin storage contains one schema 1 JSON file per hashed event and entry, plus the previous revision as .bak. No automatic deletion. SimHub host replay stays in memory. The simulator playback flag can change when a seat is vacated, so it vetoes commands independently and does not reset the team event. An absent schema, incomplete history structure, mismatched event or future revision blocks writes and reports Recovery required. Restore a checked backup with SimHub stopped. Recovered stints are partial. Driver changes are distinct from lane trips. Pace excludes pit laps, missing or implausible times, missing or off-track indexed surfaces, changing team points and disrupted laps. A one-sided lap wrap cannot accept a new confirmation. Persistent disagreement or missing progress invalidates the fuel anchor. Three eligible samples qualify the recent average. Team counter resets invalidate attribution. No individual blame is inferred.

## Passive context

EngineerContext.Update reads the current iRacing session and joins the player slot against Drivers01–64 on CarIdx. A team uses its team ID and car number across substitutions. Solo uses user ID and number. The camera is diagnostic only. Conflicting indexes, duplicate matches, unknown team mode and changed entry identity withdraw the binding. Session change, replay rewind, a gap over five session seconds or disconnect starts a new observation generation. A fresh frame can contain unchanged values. The two-second advancing frame limit is provisional pending replay.

RE.Driving requires matching local and active IDs, both track flags and explicit non-spectator status. It describes observed driving only. It does not decide pre-grid commands. RoleKnown distinguishes unknown from a negative observation. DriverAuthority now separates control eligibility from team driving samples. The driver may configure controls before gridding. During a team handover the crossing detector continues, but mixed laps do not enter fuel, pace, LapRef or summary learning. Loss cancels launch traces and shift cues. Existing authorised dirty profile edits may still save. Connected role semantics and delayed callback behaviour need verification.

After the Release build run Tools/Test-Engineer.ps1, Tools/Test-EngineerDashboard.ps1 and Tools/Test-EngineerView.ps1. The first checks local actions, referenced properties and NCalc syntax against the installed assembly. It evaluates eight packaged Driver and Strategy expressions with local substitutes for isnull and format. It checks measured zero, missing guidance, observer routing, genuine pre-grid and current versus absent rank. The last check renders compiled WPF with synthetic observations and exercises local service and fuel edits in both directions. It does not operate SimHub. Spotter replay exercised Driver and Strategy in separate test copies. Observer gating also covers Driver pre-green and garage overlays and the Strategy stint rail and positive fuel health message. The Driver Timing page requires positive host rank. During active race observation the same guard used for observer guidance also requires agreement with RE.ClassRank. Disagreement and missing values display `--`. RE.LastClassRank is history only. This changes no League Class ordering. Full driver parity and connected checks remain pending.
