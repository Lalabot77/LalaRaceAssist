# Pit detail and AutoPit

DASH 004A · UKSIM · OWNER REVIEW · [PDF](Owner-review.pdf) · [Complete production bindings](Bindings.md) · [Evidence and route map](README.md)

## 01  Pit detail and AutoPit

![Pit detail and AutoPit · CONCEPT   /   FIXED EXAMPLE](images/manual.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

Keep the service controls in one place. Change the information above them as the car enters, stops and leaves. The priority in the box is time left and work remaining.

**Read this first**

The two homes open the same Pit design. AutoPit shares its service controls but has a different header and an automatic lifetime. A selection is never proof of delivery.

**Scope**

DASH 004A · UKSIM desktop · 25 December 2026. Static design from v0.3.1 for draft #1018. All diagrams use invented figures. None is a host capture.

**Decision**

Review the proposed controls, traffic and warning treatment on the decision page. Implementation and runtime allocation remain on hold.

## 02  Manual Pit today

![Manual Pit today · PRODUCTION MAP   /   RECONSTRUCTION](images/legacy.svg)

PRODUCTION MAP   /   RECONSTRUCTION · 1060 × 540

This reconstruction shows where to reach the eight service controls. The left edge navigates. Timing stays at the bottom even while the car is stationary.

**What works**

Large 170 × 170 targets, a single press per action, distinct current and next tyres and a clear view of the MFD request. Preserve all four.

**What competes**

The estimate covers part of the timing row. Command feedback and three debrief messages share one strip. Neither the live uplift nor the individual repair clocks has a dedicated field.

**Proposed change**

Give each value a labelled place. Move the controls below the information, retain their order across phases and separate CLEAR ALL. The drawings simplify colours and fonts.

## 03  AutoPit today

![AutoPit today · PRODUCTION MAP   /   RECONSTRUCTION](images/legacy-auto.svg)

PRODUCTION MAP   /   RECONSTRUCTION · 1060 × 540

The automatic overlay substitutes physical traffic for the left menu. The cyan outline reveals an invisible hit area for this audit. A driver would see the timing row there.

**What stays**

AutoPit has the same eight command targets, one pixel to the left. It adds a mode border, the vertical widget and a bottom target at (7,461), size 1048 × 76.

**What needs care**

That target is named Exit and dispatches MsgCx. It can affect messages, Rejoin Assist and expired fuel-request recovery. It does not call TogglePitScreen. A tap on a time may therefore acknowledge a message.

**Proposal**

Move that action to a visible ACK MSG key. Confirm this change in reach before implementation. Keep the existing plugin toggle for manual force, hide and restore.

## 04  Prepare the stop

![Prepare the stop · CONCEPT   /   FIXED EXAMPLE](images/manual.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

Racing normally keeps the chosen main screen. A Pit tap opens service planning locally. Never call TogglePitScreen as a side effect of looking at the plan.

**Read across**

A 20 L MFD selection fits 48 L of space. OPEN refers to the fuel window. Four dry tyres are selected. The estimated 50 s loss includes the lane and service. The 20 L recommendation is independent of MFD selection.

**Direct access**

FUEL opens the existing Fuel page. SETTINGS returns to the originating Pit route. RETURN goes to the corresponding home. Keep plan and H2H reachable via the local menu. No shared mode writes.

**Owner choice**

The compact face adds MFD, DATA and ZERO access to the eight existing actions. PUSH, NORM and SAVE remain one-touch selections on Fuel.

## 05  Check the compound

![Check the compound · CONCEPT   /   FIXED EXAMPLE](images/entry.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

In this alternative the driver has dry tyres fitted, wet tyres selected and a wet declaration. The mismatch belongs to the current tyres. The next set already matches.

**Before the line**

ActivityPhase 700 can appear on a manually opened page before the automatic overlay is eligible. Show distance only while Entry Assist supplies valid geometry. Withdraw it at handover.

**Warnings**

Compare current and next independently. Keep red on yellow with explicit NOW or NEXT wording. Unknown telemetry never becomes a reassuring DRY label.

**Driving cues**

Leave routine braking, runway and limiter instructions with the driving display. Retain the existing full-screen limiter exceptions and external intervention routes.

## 06  In the lane

![In the lane · CONCEPT   /   FIXED EXAMPLE](images/lane.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

A 320 m box distance and the selected work lead. The lower row answers where the car may emerge in class. The entry assessment appears only under the existing verbose gate.

**Activation**

The plugin owns the visit. Entering the lane clears manual force. The popup can appear after more than 200 ms on the lane timer, subject to dismissal and visibility settings.

**Navigation**

The automatic shell covers the current page. ACK MSG retains MsgCx semantics. Removing the overlay reveals the underlying route. It must never navigate that route to a particular home.

**Manual variant**

For a local Pit page in the same phase, use the same cards with FUEL, SETTINGS and RETURN. Keep the automatic shell independent of either home. Label plugin-forced presentation MANUAL PIT when PitScreenMode is manual.

## 07  Approaching the box

![Approaching the box · CONCEPT   /   FIXED EXAMPLE](images/box.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

At 62 m the distance and approach estimate change place with the plan. Service keys stay under the same fingers. The selected tyre count stays visible even if the mode changes.

**Handover**

Use Pit.Box.DistanceM and TimeS only with valid approach evidence. The plugin ends entry settling as box distance drops below 200 m in lane. Never recreate that threshold as a local phase machine.

**Missed stop**

Use published phase and missed reason when known. Withhold service progress on a miss or drive-through. Box proximity alone cannot start the timer.

**Traffic**

A physical GTP car behind can appear beside the GT3 forecast. Keep the class and time direction visible. Never infer a release instruction from a gap.

## 08  Follow the work

![Follow the work · CONCEPT   /   FIXED EXAMPLE](images/service.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

The illustration starts with 12 L on board and a 20 L latch. Two seconds into service, 8 L has arrived. The tank now reads 20 L. Another 12 L remains against the latch.

**Why two fuel figures remain**

The MFD still requests 20 L and the space limit permits it. WILL ADD therefore still reads 20 L. TO GO describes the remaining delivery. The violet tank segment ends at 32 L.

**Timing**

The plugin reports a 22 s target and 20 s left. Use those publications independently. Keep four selected wheels visible without implying fitment or completion.

**Priority**

Leave the active box timer visible during command feedback. A zero countdown is never a release signal.

## 09  Repairs extend the stop

![Repairs extend the stop · CONCEPT   /   FIXED EXAMPLE](images/repairs.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

This alternative stop has 68 s of mandatory work and 35 s of optional work left. The plugin reports 68 s remaining in the box. Display the three readings independently.

**Why separate clocks matter**

The optional inclusion setting belongs to the plugin. It can affect the estimate without changing what the raw repair clocks report. Never add repair durations or promise that optional work will finish.

**Fast repair**

Show selection separately from availability. Here one is available and none selected. Missing or unlimited counts need explicit handling. A selected fast repair does not prove use.

**Completion**

Fuel has reached the latch. The segment clears. The zero WILL ADD example assumes confirmed zero request. Repairs can continue after delivery ends.

## 10  A request changes

![A request changes · CONCEPT   /   FIXED EXAMPLE](images/interrupt.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

An example confirmation failure appears in the message strip. The current MFD reading is OFF. The two facts are separate. The text gives no cause for the change.

**After deselection**

The plugin clears boxed fuel latches. Keep measured 20 L, drop TO GO and the violet segment, show a confirmed disabled zero only when valid. No local freeze of the last positive value.

**If delivery pauses**

A selection and a nonzero latch can precede flow. If current delivery becomes uncertain, withdraw the active claim. Do not infer interruption, completion or a restart from a flat sample.

**On departure**

Wait for the recognised stop measurement. Never use a disappeared latch, zero estimate or a previous stop as proof of delivery.

## 11  Leaving the box

![Leaving the box · CONCEPT   /   FIXED EXAMPLE](images/release.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

A measured uplift replaces progress. The car is still on pit road. The estimate to the exit is separate from stationary time and from the actual loss, which is pending.

**Read the evidence**

The example shows a recognised 20 L delivery and 22.4 s stationary. A measured zero is valid. Withhold missing fuel or service evidence even if a target was recorded.

**Preliminary review**

The lower strip may carry the plugin’s progressive summary when eligible. Keep service available on the page and leave the final loss blank until the out-lap result arrives.

**No second addition**

Show the current tank alone. The last MFD request cannot create another violet volume as the car pulls away.

## 12  Separate the two gaps

![Separate the two gaps · CONCEPT   /   FIXED EXAMPLE](images/exit.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

This is a local Pit page near the exit. The physical GTP car is 1.4 s behind. The GT3 car forecast to be behind after the stop is 2.4 s away. Both can be correct.

**At lane exit**

Withdraw the lane clock when lane authority ends. AutoPit drops with its trigger. A manually selected page can remain. Do not latch the last predicted rank as an actual result.

**Rejoin**

Preserve Rejoin Assist and its own cancellation route. Avoid a second driving instruction. Unknown traffic never earns a CLEAR indication.

**After the line**

Show the captured actual class exit only when available. A later live class position belongs in a distinctly labelled LIVE field.

## 13  Review a completed stop

![Review a completed stop · CONCEPT   /   FIXED EXAMPLE](images/report.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

The example loses 51.2 s against 50.0 s predicted. Positive 1.2 s means slower. P9 against predicted P8 gives +1 place numerically, one position worse. CLOSE is the supplied accuracy label.

**Keep the summary intact**

Wrap Pit.Debrief.SummaryText at available space. Preserve its words, signs and pending tokens. Do not split it to manufacture independent classifications. The panel shows a fixed illustrative string.

**Local access**

Use an explicit STOP REPORT link in the manual context strip when eligible. SERVICE PLAN restores controls. Never swap an active command target for a report link during a touch.

**Scope**

This page is read-only. Automatic messages retain their own time limits. A new stop or session invalidates the previous record.

## 14  Observer or missing data

![Observer or missing data · CONCEPT   /   FIXED EXAMPLE](images/unavailable.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

Keep SETTINGS and RETURN within the local shell. Use one reason for the unavailable view. No stale gauge, repair clock, traffic clearance, action targets or command acknowledgement underneath.

**Different cases**

Observer gets read-only context. For disconnected or unknown identity, show DATA UNAVAILABLE. For garage, return to preparation or the qualified setup view. Never use setup fuel in place of measured zero.

**Session end**

A player finish snapshot or session completion wins over live pit presentation. Leader finish alone is distinct. Re-evaluate eligibility on every session and role transition.

**Partial loss**

If only a forecast is missing, withdraw just that forecast. Do not discard a trustworthy box clock or suppress an independent warning.

## 15  Eleven direct controls

Use a 1060 × 540 canvas. Leave the top 44 units clear of taps. The manual header starts at y47, two card rows at y107 and y210, the message strip at y313. Keep the passive 112 × 484 tank at (941,47).

**Upper row at y382**

Six 146 × 67 targets start at x10, 165, 320, 475, 630 and 785. MFD REFUEL uses Pit.ToggleFuel. MODE cycles Pit.FuelControl.ModeCycle. SOURCE uses SourceCycle. DATA uses CycleData. TYRE MODE uses Pit.TyreControl.ModeCycle. FAST REPAIR uses Pit.ToggleFastRepair.

**Lower row at y458**

Use Pit.FuelRemove1 and FuelAdd1 at x10 and 165. The 211-wide MAX / ZERO TOGGLE at x320 uses Pit.FuelSetMax. Separate ZERO at x540 uses Pit.FuelSetZero. Leave space before Pit.ClearAll at x785. Other widths are 146 and heights 67.

**PBA feedback**

A fixed upper legend identifies the push button. The lower annunciator follows its owner. Cyan marks a manual selection, violet an automatic target and white a reading. Keep OFF legible. A press may invert briefly but cannot announce success.

**Safety**

Direct actions receive one existing binding each. No macros, retries, confirmation dialog or automatic step through a cycle. Disable covered regions, including the old invisible acknowledgement strip. Test these smaller targets on real devices before acceptance.

## 16  Four different kinds of evidence

**1   Request**

Pit.FuelControl.TargetLitres, TargetText and OverrideActive describe controller intent. A Pit.Command pulse can report an attempt or failure. Neither is accepted MFD truth. SIM selection and ownership can change independently.

**2   Simulator selection**

Read dpFuelFill and PitSvFuel, the four dp…TireChange flags, PitSvTireCompound and dpFastRepair. Keep raw requested litres distinct from Fuel.Pit.WillAdd and Fuel.Refuel.NextText with NextLitres and Valid. Partial wheels stay partial. Unknown stays unknown.

**3   Active work**

Require current driver and box authority. Use elapsed, remaining and fuel progress evidence. Do not convert selected wheels, a compound match or a repair selection into a live completion lamp. Uncertain service keeps unsupported values pending.

**4   Completed work**

Use the matching Pit.Debrief stop, actual fuel and stationary evidence. A change in PlayerTireCompound shows current fitment. It does not prove which individual wheels were serviced. TyreChangeCount records the stop selection basis. Retain the plugin’s own service wording.

**Guardrails**

The plugin checks live identity before dispatch and between transport steps. Replay, spectator and uncertain identity cannot dispatch. A lost role can interrupt the sequence. A dashboard cannot recall input already delivered. No sending from PREVIEW, observer, hidden or disabled surfaces.

## 17  Preserve mode and ownership

**MFD and mode**

The direct fuel switch and ModeCycle are distinct. Non-AUTO follows dpFuelFill as OFF or MAN. ModeCycle can enable MAN STBY, arm AUTO with a usable source, or turn fuel off. No presumed successful transition. Show ModeText and SourceText from Pit.FuelControl.

**Source**

Keep STBY → NORM → PUSH → SAVE → STBY. STBY parks without sending. OFF guards the source actions. Keep Fuel’s SetPush, SetNorm and SetSave direct bindings. Never cycle repeatedly to achieve a direct selection.

**DATA**

CycleData changes the basis, returns to STBY and disarms AUTO without sending a fuel command. Use the selected LIVE or SAVED basis from Fuel.Refuel.DataMode. Pit.FuelControl.DataText and DataColor describe authority. Distinguish a PLAN setting and a fallback from the effective rate.

**MAX**

FuelSetMax is the legacy toggle. FuelSetMaxToggleState changes the paired legend. It cannot establish actual uplift. Retain the toggle and independent ZERO until CORE 024A supplies and qualifies a one-way MAN action, including STBY, capacity and service guards. Never emulate it.

**Other registered actions**

Pit.ClearTires, ToggleTiresAll, ToggleAutoFuel, Windshield, FuelAdd10, FuelRemove10, configurable FuelAdd and FuelRemove and direct TyreControl.SetOff, SetDry, SetWet and SetAuto are outside both production Pit grids. Preserve their external routes. No extra commands proposed.

## 18  One reusable tank

![One reusable tank · CONCEPT   /   FIXED EXAMPLE](images/gauge.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

The last two studies require Strategy data. Red spans an 8 L uncovered requirement. Green spans a 4 L surplus. Neither changes the physical fuel on board.

**Reuse**

Use StrategyFuelTank at native size, with a distinct instance ID. White marks the measured boundary, blue the level, violet the permitted addition. Keep quarter ticks at local y146, 232 and 318. Remove the three internal labels.

**Scale**

Use finite measured FuelLevel and positive permitted Fuel.MaxTank. Zero keeps the baseline. Full keeps the top boundary. Invalid or over-capacity input withdraws the live rail.

**Reserve**

Show Fuel.Contingency.Litres with known provenance. Never stack RES onto the physical volume or stretch the scale to an above-cap requirement.

## 19  When the footer changes

**Before flow**

Label the footer WILL ADD. Require a valid request and enable state, space from Fuel.Pit.TankSpaceAvailable and coherent WillAdd and FuelOnExit. The MFD may exceed space. At 48 L in a 60 L tank with 20 L requested, show 12 L permitted and ABOVE SPACE.

**In service**

Require Pit.Box.Active, selected fill, a bounded Fuel.Pit.Box.WillAddLatched and coherent Fuel.Pit.AddedSoFar and Fuel.Pit.WillAddRemaining. With valid active refuelling, put TO GO on the rail and keep WILL ADD on a separate card. Scale only the published remaining segment above measured fuel.

**Uncertain work**

A latch alone precedes flow. EntryFuel may be zero before or during a real empty start. Require trustworthy current delivery evidence. If the existing values cannot prove it, keep TO GO pending for STRATEGY 020B. Never time fuel movement in the dashboard.

**Changes**

Withdraw on deselection, interruption without validity, departure or replacement of the visit. A late MFD edit can change WILL ADD while the latch stays fixed. Do not present an edited request as credible remaining delivery.

**Comparison gate**

Keep STRATEGY 020A open for protected requirements, rate provenance and validity, and 020B for service-aware delivery and feasible exit comparisons. These are requested inputs pending owner contracts. Withhold unsupported red, green, above-cap arrows and margins. No local subtraction from a Plan margin. Keep all calculations and learning upstream.

## 20  Which clock to show

**Before the stop**

Use Fuel.Live.PitLaneLoss_S for drive-through loss, TireChangeTime_S and TireChangeCount under Fuel.Live for tyre inputs and Fuel.Live.TotalStopLoss for the overall estimate. Require meaningful current inputs. Suppress missing or unqualified estimates. Zero tyres can be genuine.

**Service estimate**

The production fuel tile divides WillAdd by RefuelRate_Lps with a 2.5 fallback. Do not port that calculation. No separately qualified general pre-box service duration or fuel-duration preview was identified for this selection. Withhold until the owning subsystem supplies one. Never derive it by removing the lane from total loss.

**Regulations**

PitServiceTimeModel sequences fuel and tyres under Default. IMSA overlaps them. NEC overlaps them with the configured NEC refuel factor. The plugin owns the 1 s service overhead, repairs and 2 s exit allowance. Do not apply any twice or add stationary time to drive-time projections.

**In box**

Use Pit.Box.Active with the current stall, lane and InBox evidence. TargetSec can settle for the first second, then freeze. ElapsedSec is the plugin timer. RemainingSec is repair-aware. Require finite nonnegative values and a credible target. Display a genuine active zero without a GO instruction.

**Exit**

PitExit.TimeToExitSec is the blended estimate in lane. TimeS is kinematic. RemainingCountdownSec belongs to the forecast cycle. Neither substitutes for box time. Zero outside the lane or without valid inputs is unavailable.

## 21  Repairs and actual duration

**Live repair detail**

Read the host’s GameRawData.Telemetry.PitRepairLeft and PitOptRepairLeft in seconds when present and valid. The plugin can also read GameData fallbacks. Label these raw readings separately. Do not infer whether optional work is included from the larger number.

**Regulation and availability**

PitBoxIncludeOptionalRepairs affects the plugin’s remaining-time authority. Work can overlap. Abandoned optional repairs can change the outcome. Do not synthesize a completion percentage, mandatory plus optional sum or time saved by a fast repair.

**Fast repair**

dpFastRepair is selected state. FastRepairAvailable and FastRepairUsed describe entitlement and use. Preserve the existing enable binding. Show both raw counts with their own labels where valid. Avoid interpreting a missing count as 100 or reporting a computed remaining entitlement.

**Actual duration**

Pit.Debrief.Box.StationarySec is boxed time. Service.RefuelDurationSec and RefuelRateLps under Pit.Debrief relate to refuelling only. Require matching positive evidence. Withhold absent detail. No confirmed separate actual tyre or repair duration was found.

**Example basis**

The ordinary example uses 26 s lane loss, 5 s fuel, 16 s tyres and sequential service with the plugin allowances. Supplied target 22 s and total 50 s are fixed design values. The wet, interruption and repair illustrations are separate branches.

## 22  Choose a traffic view

![Choose a traffic view · CONCEPT   /   FIXED EXAMPLE](images/traffic.svg)

CONCEPT   /   FIXED EXAMPLE · 1060 × 540

A retains the familiar vertical scale. It shows closing order quickly but needs room for coincident labels, the EXIT marker and a fivefold change of scale in the stall.

**B is recommended**

Reserve three CarSA rows in the approach or exit context. Use the spare width for numbers and class badges. Keep PitExit ahead and behind separate. Use the compact card version where space limits the row count, with the full three rows in AutoPit.

**Why it matters**

Class rank can be unstable under #1017. Use the car number and class without reading PositionInClass for the physical rows. Never substitute Opp race targets or label absent telemetry CLEAR.

**Decision**

Choose B or retain A with bounded geometry and collision testing. The separate VerticalTrafficBar overlay is outside this change.

## 23  Three kinds of neighbour

**Physical**

CarSA owns Car.Behind01…03. Require Car.Valid, a valid slot, coherent identity and finite signed Gap.RelativeSec. Behind is negative. Keep class text and bounded ClassColorHex identity. A genuine empty valid window can say NO TRAFFIC IN RANGE. Suppress stale, solo and unqualified slots.

**Race order**

Opp.Ahead1 and Opp.Behind1 are same-class race targets. Their identity, position and gap may differ from the nearest physical cars. They are neither a replacement forecast nor the proposed release display.

**Predicted**

Require race context, PitExit.Valid and positive PredictedPositionInClass. For each Ahead or Behind target require identity and a positive finite GapSec. Use CarNumber, Name when space permits and ClassColor. Label the player’s resolved class context only when proven. Absence of one side leaves the other intact.

**Cycle**

Respect ActivePitCycle, RemainingCountdownSec and the owner’s suppression near the finish. Never start a second full loss or locally decrement a forecast. Keep effective League selection and native fallback upstream. Colour alone cannot determine membership.

**Actual**

Use Pit.Debrief.Exit.ActualPositionInClass for the captured exit. Car.Player.PositionInClass is current position, subject to Car.Valid and a valid player. No overall rank substitute. Compare only the same class basis and stop.

## 24  Pending is a real state

**Lifecycle**

Pit.Debrief.StateText moves through EMPTY, COLLECTING, LANE_EXIT, AWAITING_OUT_LAP and FINAL. Match StopIndex and session evidence. Use progressive SummaryText while collecting. Require Valid and FINAL for final claims. Valid alone cannot qualify every number.

**Entry and box**

Preserve Entry.SummaryText, QualityText, LineTimeLossSec, DecelQualityText and LimiterQualityText. Keep kph and metres for bad-entry evidence. Use Box.QualityText and MissedReason for stopping. The summary can say BOX MAND REPAIR, BOX OPT REPAIR or BOX REPAIRS. Never invent grades.

**Different signs**

Pit.Box.LastDeltaSec is repair-aware target minus actual. Positive is quicker. Production negates it and treats zero as pending. The plugin summary uses adjusted elapsed minus repair-excluded target. Positive is slower. Use the summary unchanged. The two deltas cannot be substituted.

**Loss**

Under Pit.Debrief.Timing, require positive PredictedTotalLossSec and ActualTotalLossSec and meaningful LossSource (dtl or direct) for LossDeltaSec. Actual minus predicted in seconds, positive worse. An unavailable source stays pending. DTL learning and total loss are distinct.

**Exit and delivery**

Under Pit.Debrief.Exit require both positive class ranks for PositionDelta, actual minus predicted. Preserve AccuracyText. Exit is separate from SummaryText. Service.FuelAddedLitres requires a finite recognised measurement, including zero. FuelTargetLitres is diagnostic only.

## 25  Navigation and activation

**Package**

Strategy v1.1.1, saved for 9.13.11, contains 19 definitions. Root Pit is in-game screen 3, with overlays allowed. AutoPit is overlay 10, no minimum or maximum duration specified beyond zero. Neither uses the native PitScreen role. Neither instantiates PitEntry, BoxEntry, pitpopup or pit fuel.

**Into Pit**

MainScreen-Basic, MainScreen, Strategy and Fuel have GoToPit at (0,240), 160 × 150. Inside Pit, GoToSession opens H2H at y0–90. Strategy takes y90–240 and Fuel y390–540. The three are 160 wide.

**Overlapping exits**

ExitScreen targets MainScreen at (5,230), 150 × 140. ExitSimple at (−15,240), 181 × 148, targets MainScreen-Basic when StrategyDash.AdvancedMode is false. It extends off canvas and overlaps the first exit. The first also overlaps Strategy. Actual hit arbitration remains untested.

**AutoPit**

PitScreenActive AND MsgDashShowPitScreen triggers it. TogglePitScreen uses raw OnPitRoad for dismissal or manual force off road. UpdatePitScreenState uses DisplayLane, clears manual force on road and clears dismissal and timer off road. Session and combination resets return to auto. Disable the presentation without writing any of these flags.

**Entry Assist**

Plugin manual force on track within the entry window can arm the assist, as can EnteringPits or limiter with more than 2 kph overspeed. Keep marker, speed, 500 m boundary and post-line hold upstream. Local page navigation cannot arm it.

## 26  Reading the original fields

**Menu**

SessionTypeName labels H2H. Stops shows Fuel.Live.TotalStopLoss. Strat chooses Fuel.PitStopsRequiredByFuel after SessionState > 3 or starred StrategyDash.RequiredStopsPreGreen earlier, then displays stints. Fuel uses Fuel, RE.Driving for genuine zero or starred Fuel.Setup.FuelLevel. Observer hides the latter fuel and stint values only.

**Top line**

REFUEL, PitSvFuel and the Space / Will Add line dim to 40% without positive request. Red indicates request above Fuel.Pit.WillAdd or WillAdd below Fuel.Pit.NeedToAdd after _SessionTime > 1. Otherwise green. Use explicit ABOVE SPACE and BELOW BASE cues. Neither comparison proves reserve coverage.

**Bottom**

DT uses Fuel.Live.PitLaneLoss_S. Refuel applies the old rate division above 1 L. Tyres uses Fuel.Live.TireChangeTime_S above 1 s. Both show zero otherwise and grey below 1. TotalPit uses Fuel.Live.TotalStopLoss. Its lime or red border follows Fuel.IsPitWindowOpen. Keep the window state in words. BoxTimeRemain covers the first three, with positive remaining time and PlayerCarInPitStall.

**ExitPos**

PitExit.PredictedPositionInClass has no explicit Valid gate here. Either positive Ahead.GapSec or Behind.GapSec below 1, 2 or 5 seconds yields orange, yellow or white, otherwise lime. Missing gaps can fall through. Retain close-gap emphasis for valid targets only. Never imply release clearance.

**Layers**

Background, bands, menu or grid, timing, buttons, top line, optional widget, alerts and dark mode share the canvas. AutoPit adds a mode frame (auto magenta, manual cyan) and its final transparent action. Candidate styling uses explicit mode text and keeps magenta for best performance.

## 27  Touch and selected states

**Row one**

At y85, x165, 345, 525, 705 and 885 map respectively to Pit.FuelControl.ModeCycle, Pit.FuelControl.SourceCycle, Pit.FuelRemove1, Pit.FuelAdd1 and Pit.FuelSetMax. All service squares are 170 wide and high. AutoPit subtracts one from each x.

**Row two**

At y285, x345, 705 and 885 map to Pit.TyreControl.ModeCycle, Pit.ToggleFastRepair and Pit.ClearAll. NOW and NEXT are readouts. Control mode and simulator selection can disagree. There is no separate production Pit compound key or individual-wheel command.

**Fuel states**

Mode and source drive borders and ModeText or SourceText. Mode zero dims the source group to 30% and disables its target. dpFuelFill dims the ±1 and toggle faces to 20% without disabling them. FuelSetMaxToggleState alternates white and grey MAX and ZERO. Do not infer a disabled key from opacity.

**Faults**

FuelControl.Fault drives colour on REFUEL and STRAT, with blink tests 1 and 2 respectively. Preserve diagnostics including combined fault 3, without generating faults from colour. TyreControl.Fault drives the tyre label. The appendix records exact gradients.

**Service guards**

FastRepairAvailable drives enablement. With dpFastRepair off the state is grey. Otherwise used at or above available is red, else lime. PitSvFlags > 0 enables CLEAR ALL and drives the orange border, else grey with dim label. Leave CLEAR ALL direct and separated from ZERO.

## 28  Tyre and message behaviour

**Tyres**

Pit.TyreControl.ModeCycle follows OFF → DRY → WET → AUTO → OFF. ModeText and the frame use grey, white, aqua and magenta. The proposal labels automated selection in violet. AUTO corrections remain plugin-owned. Telemetry wet is 1. Do not reuse a command encoding as a telemetry value.

**Mismatch**

WeatherDeclaredWet compares separately with PlayerTireCompound and PitSvTireCompound. Mismatch is red on yellow. A matched current set is white dry or aqua wet. Matched next is grey without LF request, otherwise aqua. Next opacity is full with all four wheel flags or dpTireChange, otherwise 70%. Preserve warnings, explicitly mark partial sets and withdraw unknown comparisons.

**Feedback**

Pit.Command.Active gates DisplayText. Severity 0 hides, 1 white on black, 2 cyan on black, 3 red on yellow, 4 yellow on red. Preserve the specified warning blink for 1 s at 750 ms. The saved item binds blink to severity 4 with delay 750. Exact runtime duration needs verification.

**Arbitration**

The engine holds feedback for 3000 ms, restarts on equal or higher severity including repeats and suppresses lower messages during the hold. Preserve WINDOW, CHAT, SEND and CONFIRM failure wording. Never synthesize TIMEOUT. LastAction and LastRaw are diagnostic.

**Overlap**

Production places debrief after PitCmdText in the same area. Preserve both gates, prioritise active command feedback over routine summaries and reveal the summary only if still eligible. Actual host paint order and touch masking need proof.

## 29  Interventions stay authoritative

**Limiter off**

With MsgDashShowPitLimiter enabled, IsInPitLane, SpeedKmh > 20 and PitLimiterOn false give a full-screen red-on-yellow LIMITER OFF with 500 ms blink delay. Keep the full-screen warning even on this secondary display.

**Overspeed**

Under the same setting, lane, limiter or Pit.EntryAssistActive qualifies the speed test. SpeedKmh minus 1 greater than Pit.LimiterSpeedKph triggers SLOW DOWN. White on red in lane, blue on orange outside. Preserve rounded SpeedLocal and PitLimiterSpeed readouts and the 150 ms blinking frame. Verify local units.

**Limiter left on**

Also gated by the setting. Outside the lane with limiter on and LapDistPct strictly between DriverPitTrkPct and that value plus 0.2, preserve Turn OFF Limiter! in blue on orange. Test wrap. Do not invent new triggers. Keep the stored alert sequence pending arbitration checks.

**Other owners**

Retain Rejoin Assist above routine content with its reason > 50, MsgDashShowRejoinAssist and SessionType ≠ 310 gates. Production also lists TrackLearning and LaunchScreen. The reviewed DEV overlay list contains AutoPit and Rejoin Assist. No additions to that list.

**Layer policy**

Cover and block underlying command taps during interventions. Keep independent cancellation. Use Dash.DarkMode.Active and OpacityPct, with ModeText on a 2 s Mode change. Preserve existing monitor precedence and colours externally. No new alarm engine, automatic acknowledgement or duplicate BRAKE NOW.

## 30  When debrief messages appear

**Shared parent**

Pit and AutoPit both require MsgDashShowVerboseMessaging, CompletedLaps > 0 and IsOnTrackCar. These are the automatic message gates. A manual report must never force verbose messaging on.

**Entry**

RejoinCurrentPitPhase 2 and no change to MsgCxPressed for 20 s. Entry.SummaryText with GOOD green, NORMAL white with black text, POOR orange, otherwise black. Preserve BAD evidence and units even when the quality field is unknown.

**Box**

Phase 4 or 5, positive Box.StationarySec and the same 20 s suppression. Legacy combines Box.QualityText and negated LastDeltaSec, with zero pending. Below −0.5 s is lime, above +1 s red, otherwise white. Proposed review uses the plugin summary for the adjusted delta.

**Loss**

Valid, StateText FINAL, AgeSec strictly between 0 and 30, completed laps and no MsgCxPressed change for 30 s. Unavailable source yields pending. Otherwise LossDeltaSec ≤ −3 s green, through +3 white, through +10 orange, then red. Keep these bands on the transient legacy assessment.

**Timing risk**

The overlay can disappear before FINAL. Leave the latest matching report reachable from the manual page and the established out-lap route. No local stop history, replay cache or claim that every out-lap finalises. Retain the CORE 023A lifecycle hold.

## 31  Vertical widget limits

**Instance**

AutoPit embeds VertTrafficDisplay.djson at (8,9) scaled 1.35, size 143.1 × 639.9 on a 540-high page. The extent reaches y648.9. Parent clipping and visible loss need host proof. Its traffic layer excludes the literal host session name Lone Qualify.

**Eligibility**

Behind01, 02 and 03 require IsValid and Gap.RelativeSec strictly between −6 and −0.1 s, or −30 and −0.1 s in the stall. NoTraffic shows CLEAR if none qualify. Traffic uses the first qualifying slot for its heading colour. Missing telemetry can therefore resemble an empty window.

**Geometry**

Five labels switch from 1–5 s to 5–25 s. Each marker starts at local y40 plus the gap magnitude scaled by 80 or 16 pixels per second. EXIT starts at y60 using PitExit.TimeToExitSec on the same scale whenever RejoinCurrentPitPhase > 1. Verify zero and out-of-range placement.

**Identity**

Each gap marker uses P plus PositionInClass or # plus CarNumber when rank is zero. Matching player ClassColorHex selects yellow on red, otherwise silver on dim grey. Colour match is presentation only. Coincident labels and the EXIT marker can overlap by geometry.

**Alternative**

Keep all three slots with explicit signed times, an independent exit estimate and class badge in the automatic view. Do not import the separate overlay’s five-slot expressions. Preserve the existing operational traffic intervention independently.

## 32  Confirmed and unresolved

**#1016 confirmed log**

Daytona at service recorded an input format error and 30 s retry. Basic showed a blank earlier than a later 21 s reading. Five same-named instances occur in both homes, Pit, Fuel and AutoPit. The emitting instance, input and relationship to the blank are unresolved.

**Timing proposal**

The existing expression branches at 60 between formatted seconds and a TimeSpan, appends a string and also has a Text format. Propose one finite numeric seconds format and a separate label with no second conversion. Test null, NaN, negative, 0, 59.9, 60, 60.1, 120, 600 and exit. No fix claimed.

**#944 confirmed source**

Both production mains size PitExitPos using unregistered PitExit.PredictedGapAheadSeconds and PredictedGapBehindSeconds. TrackLearning has a separate unqualified fallback. Neither alias is needed on Pit. Size by the displayed rank. Test absent targets, 99/100 rank and ±99/100 s formatting. Leave other owners unchanged.

**#1017 confirmed logs**

Two Behind01.PositionInClass getter failures involved collection modification. Six separate overlay retries include modified collections and null references. The embedded widget reads related getters. Its failure or a common cause is unproven. Keep the issue open.

**#904 acceptance**

Static overlaps, clipping risk, conflicting messages, opacity versus enabled state and unknowns appearing safe need focused host verification. Authored diagrams establish no rendering or touch result.

## 33  Which surface wins

**Normal and manual**

300 racing stays on the chosen home. Manual navigation opens planning, including in eligible practice or qualifying without race prediction. Manual force from the plugin may independently display AutoPit off road. Never write a global mode to distinguish clients.

**700 / 710 / 715**

Entry leads with selected service and approach distance. Lane promotes forecast and entry summary. Box approach promotes distance, service selection and local traffic. Lane eligibility controls the automatic shell separately. Missed-box phases 6–9 take precedence over approach estimates.

**720**

Confirmed boxed service promotes RemainingSec, delivery and selected tyres. Repair clocks can replace secondary forecasts. Disagreement, unknown flow or interruption removes uncertain progress. A raw stall bit alone cannot certify service.

**725 / 730 / 400**

Departure swaps to measured uplift. Exit promotes physical traffic and time to exit. Off road drops the automatic layer. Out lap keeps the preliminary review until valid final evidence. A completed report stays local. Do not infer a pit visit solely from ActivityPhase 400.

**Vetoes**

Use GameRunning, Fuel.ObserverUnavailable, SessionType, ActivityPhase and RaceFinish.PlayerSnapshotActive. Carry DEV’s AutoPit guards for session > 0, activity > 10 excluding 20, 800 and 900, no player snapshot and the production trigger. Verify stale identity separately. Rejoin and active safety masks pre-empt routine touch.

## 34  What to approve for 004B

**1   Layout**

Approve the shared Basic and Advanced Pit page with two fixed rows and passive right rail. Approve the smaller keys subject to touch testing, or retain the larger production geometry and reduce simultaneous information.

**2   AutoPit**

Approve the shared controls with an automatic header, visible ACK MSG and no invisible bottom target. Keep dismissal on TogglePitScreen. An alternative is retaining the original bottom hit area with a labelled acknowledgement band.

**3   Service**

Approve separate MFD, DATA and ZERO actions on Pit and the clearly marked legacy toggle. Preserve direct source selection on Fuel. Reserve one-way MAX for CORE 024A. The gauge refinements are already agreed. Confirm applying them to both consumers in the next task.

**4   Traffic**

Choose fixed physical rows with separate forecast cards, recommended, or a bounded vertical rail. Keep the exception warnings and reject unsupported clearance claims in either design.

**5   Debrief**

Approve an explicit manual stop report alongside the existing gated announcements. Use the unmodified plugin summary and captured exit comparison. Keep unsupported duration and completion fields pending.

**Boundary**

Decisions can be made independently. No implementation, runtime allocation, production acceptance or merge follows automatically.

## 35  Proposed DASH 004B scope

**Native structure**

After approval, fill the existing Basic pit and Advanced pit routes using one shared content definition. Keep native GoTo, settings and return targets in each parent. Use passive children with unique IDs. AutoPit can compose the same readouts without a child-to-parent jump.

**Candidate boundaries**

Work only on the approved development pair. Preserve main pages and unrelated widgets. Apply the approved tank text and tick changes once. Keep PREVIEW action-free, with local review navigation. Compare packaged IDs, visibility, control names and hidden taps before any host work.

**Acceptance tests**

Check both homes, settings, local return, coverage masks, simultaneous clients and role changes. Exercise fuel-off, clamp, genuine zero, empty, full, mixed wheels, mismatch, no fast repair, repair overlap, interrupted service, drive-through, missed box, second stop, finish, stale data and reconnect.

**Later allocation only**

Obtain separate UKSIM allocation after WORKFLOW priority. Reopen and export in the authorised host. Compare 1× phase boundaries and message collisions against timestamped properties. Verify phone fit and touch independently. Replay cannot prove live dispatch. Any live command test requires separate authority.

**Holds**

STRATEGY 020A and 020B, CORE 024A and existing issue gates remain open. No changes to Engineer, shared code, settings ownership, timing, prediction or existing production packages.

## 36  What was verified

**Baseline**

DASH 003C design accepted at 9bb12dd7. Production v1.1.1 matches main a0c7a370. DASH 001 inventory survives through the 002A maps. No standalone 001 file was identified. The 002A Basic and Advanced service divergence supports shared detail content.

**Design lineage**

002D supplies the phase hierarchy. 003A separates request and measurement. 003B supplies direct actions. 003C supplies the passive tank. Race Engineer contributes stable navigation, bounded class identity and alert masking. Its local pit plan, dismissal and command model are excluded.

**Static inspection**

The appendix and Bindings.md cover 82 Pit objects, 72 AutoPit objects and 16 widget objects. It maps 221 binding sites to 109 distinct configurations with 99 input spellings. Includes nested borders, local geometry, routes and formula formats. Use it for exact source lookup.

**Verification limits**

No compilation or automated plugin logic tests for design-only work. Package and document checks only. No SimHub, Dash Studio, replay, connected, device or dispatch checks. No installation inspection. Retained v0.3.1 DEV and PREVIEW untouched.

**Disposition**

Draft #1018 remains open for owner review under #904 and #881. The review directory contains the editable text, vector artwork and binding register. Do not package it for release.
