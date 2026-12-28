# Race Engineer

## ENGINEER 006A · Keypad feedback and Automatic Pit

[Evidence and state table](../Reviews/2026-12-28_Race_Engineer_006A/README.md#exit-and-navigation) · [Operator guidance](../Features/Race_Engineer_Guide.md#adjust-the-local-pit-plan). UpliftProblem validates the current editor and opening token for both preview and SET. ServiceValue reads the typed amount only for UpliftFitsText and UpliftExcess. PitSpace remains the single entry estimate. UpliftSpaceText floors it to tenths. Empty, stale or invalid input and unknown space withdraw preview feedback. Only SET commits a valid edit. Plan timing and FitsText retain committed intent.

Update receives the existing Automatic Pit setting on each tracked callback, including exit, independently of the 250 ms input sample. A disabled callback or input retires the summary. Lane transitions invalidate earlier inputs, so a change comparison alone cannot protect the exit. FinishPitPresentation excludes disabled exits and active Rejoin. SummaryActive also requires enabled inputs. Only an enabled summary masks ordinary navigation. The four buttons check the same setting as the overlay to cover a setting change before the next callback. Existing modal and Rejoin guards remain independent.

## ENGINEER 006 · Local pit planning and service management

[Operator steps](../Features/Race_Engineer_Guide.md#prepare-the-stop) · [Native maintenance](../Features/Race_Engineer_Dash_Studio.md) · [Publication inventory](../Internal/SimHubParameterInventory.md) · [Dependency and verification matrix](../Reviews/2026-12-28_Race_Engineer_006/Verification.md). Candidate #1041 supersedes earlier descriptions of Screens 11–13 only.

EngineerOperations and the EngineerPit partial of EngineerSession serialize intent under Sync. A change commits one revision through CommitOperation, retiring the old editor and invalidating recovery context. ZERO, MAX and fixed repeats are idempotent. Toggle actions represent individual presses. Whole litres use the inherited request ceiling. A fixed request survives a change in predicted entry space. On MAX, decrease starts at the floor of achievable litres and subtracts one with a zero floor. Local intent cannot set the simulator, change the measured quantity, update a report or advance the schedule.

CaptureEngineerInputs uses the existing driver gate, PitObservation, TryGetRuntimeLiveCapForStrategy raw result and explicit restriction evidence. The request ceiling remains separate from the unrounded permitted cap. Entry space requires off-lane coherent progress, measured balance within that cap and a qualified selected reach. Expected arrival subtracts reach times the adopted band burn. Unknown reach, capacity or arrival withholds space. Round displayed space down and excess up to tenths. The existing PitServiceTimeModel receives only what fits. Lane includes 2 s transition and box includes 1 s overhead once. Unsupported repair overlap withdraws estimates. For unequal simultaneous service, search tenths within remaining space against the same model and original duration.

EngineerDisplay prioritises box, fuel and traffic above the five-second compound advisory. A continuing mismatch stays highlighted. Fitted tyres require current driver evidence. The existing player forecast is never a local-plan forecast. The active cycle uses the matching current class feed, team row, rank and fresh snapshot object, excluding final suppression, substitutions and league ambiguity. The strip uses existing physical Track slots and current gaps.

A witnessed entry retains the existing stint row in memory. ObserveBox consumes the PitEngine clock and explicit stall transitions. The exit receipt follows that exact row, including a same-callback CORE 022 completion. The summary uses session time from exit, never a repeating timer. No row or forecast is restored from disk for presentation. Unsupported work and crew observations remain unknown. No changes to 002 service reconciliation, automatic progression, original plan, reserve inheritance or recovery admission.

## 005B · Confirmation presentation

[Screen 10 states](../Reviews/2026-12-28_Race_Engineer_005B/README.md) · [Operator steps](../Features/Race_Engineer_Guide.md#confirm-fuel-by-touch). Confirm.Report.Tap continues to require TabletCanConfirm and an inactive keypad. Its unchanged expression also gates the fill and both captions. Grey takes priority over FuelDirty and Reminder. Measured fuel, including zero, locks reporting. An eligible editor without usable burn prompts burn first, then quantity once burn is available. Preserve EDIT LOCKED for protected input and REPORT RECORDED for an existing clean report with confirmation inhibited.

Only enabled confirmation shows CONFIRM FUEL. Unconfirmed changes take precedence over an overdue update, both amber. Otherwise show the cyan working estimate. The global message and Screen 09 reminder operate independently. No new RE properties, actions or persistence paths.

## 005A · Tablet numeric entry

[Review and limitations](../Reviews/2026-12-28_Race_Engineer_005A/README.md) · [Operator sequence](../Features/Race_Engineer_Guide.md#confirm-fuel-by-touch) · [Native maintenance](../Features/Race_Engineer_Dash_Studio.md#005a--modal-entry). The paired 005A tablet can initialise manual values. Keep the 005 calculation and report contract below.

EngineerKeypad is part of EngineerSession. A single transient entry holds mode, text, a correction flag and the opening edit token under Sync. This keeps token validation, prospective accounting and concurrent WPF edits in the existing owner. Dashboard variables cannot arbitrate those commits. No event, checkpoint, timer or per-device file holds typed digits. The tablet must open a qualified revision. Measured quantity, including zero, locks both quantity input routes. Burn stays independently editable. Without a usable burn establish it first. Unknown quantity stays unknown. No quick step seeds a value.

Digits arrive individually. A second point or excess precision latches an error until backspace or cancel. Require a complete invariant decimal, at most one fractional digit for litres and two for burn, unchanged on the numeric precision check. Zero litres is valid. Require at least 0.01 L/lap and respect qualified capacity when present. No assumed tank size. SET requires the matching mode, fresh eligible subject and revision, off-lane progress, no active visit, and an unused published frame. EditFuel repeats the numerical checks and advances the revision once. SET FUEL anchors at the accepted observation. SET BURN settles movement first. A successful SET closes the entry and retains the new working state. Only explicit confirmation promotes a report. A same-frame attempt after a successful edit waits for a new frame and retains the digits.

Cancel discards typing. OpenFuel and both CloseFuel exits clear the entry. A conflicting commit, eligibility or event change, progress interruption, visit, new measurement, change of capacity or inherited basis, operational banner or Rejoin interruption also retires it. ObserveRejoin reads the existing driver reason and enablement immediately after the owner update. It conservatively blocks entry while the reason qualifies, including the host cancellation window. The existing dashboard variable still owns visual suppression. No extra shared polling or freshness detector. Acknowledge or clear alerts, verify working values and reopen as needed. Automatic pit and foreground alerts retain priority.

Both displays share the session. Native literal triggers carry no delivery or device identity. Each delivered digit is meaningful. Keep one operator at a time. Stale and duplicate SET without a matching open entry fail. The host cannot identify a delayed duplicate arriving in another valid same-mode entry. See the [acceptance checklist](../Reviews/2026-12-28_Race_Engineer_005A/README.md#native-acceptance).

## 005 · Local fuel transaction

[Decision record](../Reviews/2026-12-26_Race_Engineer_005/Decision.md) · [Evidence and gates](../Reviews/2026-12-26_Race_Engineer_005/README.md) · [Operator steps](../Features/Race_Engineer_Guide.md#confirm-fuel-by-keyboard). 005A extends this workflow on the tablet. This section supersedes earlier fuel-edit descriptions.

EngineerOperations owns one session-locked working state. A fresh matched driving measurement wins, including zero. An observer uses a qualified estimate. The last reported quantity, observation time, progress and lap are independent. Each quantity change replaces the pending observation at that instant. A rate change settles the old segment and starts a new segment at the current progress. Only CONFIRM FUEL promotes the pending reading. Without a pending quantity, confirm the current balance. A backdated report never recharges the already settled segment. The existing schema stores report litres and time. Original progress and lap remain session-only. Missing history stays unknown.

Use the adopted burn times the effective one-lap fraction once before StintFuelMath. This sets all three reach bands and the inputs to target, stop, time and service estimates. PUSH and SAVE select guidance only. Recovery uses this same fraction for current advice. A local edit advances the operations revision. Re-evaluate SameDecision at WPF refresh, admission and queued commit. Keep 004A materiality for ordinary movement, whole laps, margin sign and the following range. The latter still uses the fixed forecast reserve.

The override lives on the event instance. A new event or team starts inherited. A qualified synthetic restart can restore the optional PitReservePercent. The production adapter has no admission provider, so reserve changes stay in memory. No ordinary event save may carry a new override. Existing reports and service history continue using the legacy store. No new shared setting, replay detector, optimisation, fuel learning or operational recovery.

## 004A · Checkpoint and preview integrity

[Correction record and evidence](../Reviews/2026-12-26_Race_Engineer_004/004A.md). Explicit Detach or offline replacement retires the checkpoint. Only eligible continuous Follow can create a new identity and higher revision after retirement. An interruption retains the prior working rows. A replacement requires the recorded predecessor retirement and fresh authority at commit. Unsaved changes have no restart guarantee.

Reconfirm changes to fuel source, availability or zero, adopted burn, mode, reserve, whole-lap reach, margin sufficiency or following range. Forward time, report age and small fuel changes can retain approval within the same decision. The view, admission and queued commit share the comparison. Operational recovery remains disabled pending CORE 026.

## 004 · Fixed-schedule recovery

[Architecture, decisions and exact dependency](../Reviews/2026-12-26_Race_Engineer_004/README.md) · [Regression and remaining acceptance](../Reviews/2026-12-26_Race_Engineer_004/Verification.md). This supersedes the 003H proposal for the plugin only. The dashboard and ordinary continuous Follow remain separate. No operational recovery provider is connected.

The local schema 1 event can retain an optional checked Recovery object. Its original and working inputs, typed rows, absolute pit entries, progress, position, gaps and compensating audit share the existing writer and backup. Follow changes capture the projected rows before Detach rebuilds the offline copy. Event saves, suspension and End flush retain qualified observations. A legacy file cannot establish a proposed row. Recovery held means the store is waiting for qualified evidence. Recovery required means validation failed. Protect the primary, backup and temporary file together.

A qualified return remains detached until the local operator confirms. One DATA GAP represents each missing interval. No recorded service is synthesized or replayed. Withhold endpoint lap totals across TimingGap and identify incomplete coverage. Keep open requests visible. A pre-anchor service correction updates its evidence independently of prospective position. Later visits still require the existing service evidence. Approval, driver and simulator command paths remain separate.

## 003G · Paired desktop evidence

[Native checks](../Reviews/2026-12-24_Race_Engineer_003G/Audit.md) · [Registration comparison](../Reviews/2026-12-24_Race_Engineer_003G/Catalogue.md). Only connector geometry changed. The same WPF Behind tap passed when inactive and stayed shielded when active. Simulated input suppression spanned page changes. Recheck onset after a counter change while reason is ineligible. No claim for mapped cancellation or active telemetry. Keep original crossing and role authorities. Candidate #1014 remains distinct from main.

## 003F · Subject, line and venue projections

[Authority, precise guards and open decisions](../Reviews/2026-12-23_Race_Engineer_003F/Audit.md) · [Registration map](../Reviews/2026-12-23_Race_Engineer_003F/Publications.csv). Supersedes the 003E driver-only display limitation for the Engineer observer branch. Existing H2HEngine driving guards, alert algorithms and profile ownership remain unchanged.

EngineerContext still selects the represented team. EngineerSession observes its coherent progress before publishing the new comparison views. An extra crossing sample borrows the current class feed without refreshing service inputs, class history or alerts. Only signed raw observations enter the independent five-lap queues. Completed-lap references and partial sectors remain in memory. Never infer a lap from camera movement. Missing comparisons withdraw individually. Class order withdrawal leaves qualified physical comparisons available.

Driver substitutions retain team history and replace active credentials. A grid-qualified arithmetic mean is distinct from the live mean. Occupancy counts current competing entries on track or in lane transit. Unknown coverage must stay visible. Temperature windows use session seconds. The tablet owns visual formatting and a single shared outer Rejoin activation gate. The [offline report](../Reviews/2026-12-23_Race_Engineer_003F/README.md) leaves host acceptance open.

## 003E · Read-only dashboard publications

[Binding decisions and proposals](../Reviews/2026-12-23_Race_Engineer_003E/Audit.md) · [Exact keys](../Reviews/2026-12-23_Race_Engineer_003E/Candidate.csv) · [Owner review](../Reviews/2026-12-23_Race_Engineer_003E/README.md).

EngineerSession.Read resolves Plan fields under Sync, including detached schedules. Follow additionally needs the same ready event. The offset uses the locked forecast end minus the corresponding original end. Detachment, holds, missing original and lane states cannot provide it. A terminal END has no planned box or loss. Trials cannot drive these bindings.

Projection supplies historical cohorts and matched class data. The immediate previous row never skips an incomplete stint. Driver history requires the same unmixed user. Eligible means require three samples. Current minus history favours negative. Rival minus our three favours positive. Keep the independent blended closing model for fight estimates. Never concatenate samples across an occupant change. Entry counts can include visits without service.

Operations exposes three independently qualified reaches from StintFuelMath. Confirmation lap is in memory only and refers to the original quantity observation. Reporting, elapsed age, measured-zero precedence, movement correction, transactions and persisted schema are unchanged. The same PitServiceTimeResult supplies component times, current box and loss. Preserve the model's overhead and transition once. Lane loss is not a transit clock.

Native tests found an Overview hit area blocked while the outer Rejoin widget was visible with its child inactive. Keep operational approval open. No shared Rejoin or cancellation change.

## 003D · Prior display and action boundary

The [v0.4 draft](../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.md) supersedes earlier presentation descriptions where the owner revised them. See the [property and action map](../Reviews/2026-12-23_Race_Engineer_003D/Audit.md). The local surface still issues 20 Engineer actions. There is no simulator command or plugin change.

Race rivals, physical traffic, the automatic driver Rejoin Assist and the player pit projection are four different subjects. Check RE rank state and matched slot identity before ratings and laps since pit. The physical same-class view requires a verified first slot. A player forecast requires RE.Driving, matching indices, current rank, PitExit.Valid and agreement between Lane and ActivePitCycle. No claim of observer or local service forecast support.

005 supersedes the original fuel preview. Service selection is immediate and local. The dashboard guards MAX decrement and custom ZERO. The service rule, headroom and component timings need additional source contracts. Trend history is unavailable. The lane state temporarily replaces the ordinary display without changing its selection. Rejoin uses the original gated child and external cancellation separately.

The earlier 003C and 003B sections below describe those checkpoints only.

## 003C · Dashboard consumers

Use [the 05–14 supplement](../Product/Race_Engineer_003C.md) and [consolidated draft](../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.md) for the review candidate. Earlier milestone descriptions remain historical. Race and physical targets remain separate. The RE projection owns signed gaps, rival-minus-team pace, valid order, fight laps and conflict priority. A qualified class row can supply a last-three display only when rank and number match. The native display never changes relative position to resolve a collision.

The dashboard selects local views. The shared scale remains RE.WideTraffic. 005 uses immediate edits and explicit confirmation. Service changes are immediate and local. The same service widget appears on Pit and Automatic pit. The popup continues to use the visit-specific gate. No changes to Follow, learned state, Strategy, fuel or plugin commands. The gallery rejoin view requires separate projection approval.

## 003B · Read-only detail projections

Use the [003B supplement](../Product/Race_Engineer_003B.md) for 01–04. The earlier coverage table and navigation maps describe their own milestones. Only the existing four RunLine values can populate schedule rows. Missing or held rows cannot authorise work or reconstruct the original. Preserve qualified stint measurements and show the incident total over dashes under #931. The new native circuit widget changes its own view only. Driving gates heading mode. Native player and team marker agreement is still an acceptance check. [UKSIM evidence](../Reviews/2026-12-22_Race_Engineer_003/003B/README.md).

## 002B · Publication boundaries

Under the session lock, an observed lane transition withdraws the previous visit, stint values and operational advice. Losing progress after the existing skew guard or changing role also invalidates dependent advice. The previous class and traffic projection retains its own freshness and identity guards. Only an independent traffic alert can remain. A role or progress change permits fresh traffic projection even without a fuel sample. The next current observation needs its own inputs and completed projection before controls recover. Confirmed amounts and manual burn survive anchor invalidation. Fresh measured zero remains valid.

Class rank loss or change clears previous race targets, class rows and racing emphasis before the next projection. Recovery requires a new verified projection. This does not change physical positions or the upstream order. Both native exits on Confirm cancel the preview. Follow continues to count observed visits. A forecast lock alone gives no evidence of service or substitution. See [002B verification](../Reviews/2026-12-19_Race_Engineer_002/002B.md).

The 250 ms projection consumes the latest confirmed class order. A change or loss of team rank withdraws the previous class rows, racing labels and comparisons at the Engineer session update. A brief recovery waits for a new projection. Physical evidence remains usable without class order. Both cars need current indexed progress. An on-track slot repeated within the ten physical inputs is ambiguous and disappears until unique. Loss of driving immediately removes Engineer H2H names, even if the occupant is unchanged. Consumers refresh on their own schedules. Within the Engineer archive the Race and Track references also require a valid target and the projected name to uncover its row. Lap deltas require both positive lap times. Segment state 2 permits signed comparisons including ties. Empty and pending sectors retain their locations without publishing numeric zero. See [the binding notes](../Features/Race_Engineer_Dash_Studio.md#embedded-driver-reference).

## Current driver and display validity · #899 / #904

[Cloud package 2 evidence](../Reviews/2026-12-17_Race_Engineer_Cloud_2/README.md) · [Candidate checks](../Reviews/2026-12-17_Race_Engineer_Cloud_2/Laptop.md)

Use the same verified roster for current names on the dashboard, competitor grid and desktop heading. Require unique indexed and active user identity, car number and, for teams, team ID. Reject duplicate entries and ambiguous effective positions. A changed player index or active user withdraws the prior publication between updates. Do not use a history name to fill a current blank. Keep entry history through a swap, reset the rival three-lap sample on a new user and omit that crossing. Car laps and blended paces remain entry observations.

Opponents owns the current class set, effective order and gaps. Verify positive official rank against the indexed array separately from effective order. A valid active League Class supplies the class caption for the team and race rivals. Keep physical traffic with CarSA and match the slot user, number, team, index, valid progress and finite gap before showing it. A rankless physical car cannot become a class rival. Ahead and Behind require a matching target user. The leader selection omits IDs, so verify the indexed effective P1 row. H2H names in this package additionally require driving, owner validity and the same verified subject on the same side. Unavailable observations clear rather than borrow a name from a nearby car.

A non-driving team member needs indexed evidence for OFF. Preserve a held lane visit. Unknown lane suppresses the off-lane reminders. Both Confirm exits discard the local preview. Signed gaps use tenths below a rounded minute and whole seconds above it. Rival lap clocks carry milliseconds across minute boundaries. Team incident displays use the observed count over --. IncidentLimit remains raw. The shared flag lifetime and approach investigations are [separate](../Reviews/2026-12-17_Race_Engineer_Cloud_2/Flags.md).

At class P1 the team retains leader identity and observed timing. The Engineer comparison line reads OUR CAR. Self has no gap, relative pace or fight projection and cannot be Ahead or Behind.

## Interrupted observation and recovery · #899

An explicit suspension retires an attached Follow immediately. The offline forecast returns with a new revision, invalidating earlier trials. Further suspensions leave that revision alone. With no callback, WPF hides the followed rows and drift after the existing two-second observation limit. Copy and print reject that stale projection. The display check does not change the forecast. The next gap update detaches. A continuously observed pit boundary still works during transient fuel input withdrawal.

A rolling start can reach green with indexed lap 0 and completed laps −1. Keep the original observation time. With continuous tracking from pre-green, wait for valid indexed progress and the transition to lap 1 with zero completed. That sample establishes the first lap baseline and start coverage. Until then the observed stint has no lap count and Follow is unavailable. A missing or inconsistent index or position, interrupted coverage, a lane visit or replacement generation cancels the pending check. The check stays in memory only. A late start or restored partial history cannot acquire coverage this way. A valid zero already present at green follows the existing path.

Suspend withdraws the last publication even if the session clock resumes within two seconds in the same generation. Wait for Publish before reading live cells or accepting operational edits. An interrupted stint has no attributable point delta, including when the first observation back is in lane. The current team total can still be known. A dismissed pit overlay stays dismissed through a gap without evidence of a new visit. A new observed trip clears dismissal even when exit and re-entry both precede the next display update.

Suspending during a visit invalidates the lane duration even if the car is still in lane on return. The observed trip and its dismissal remain. A stint interrupted off lane keeps its eligible laps and observed boundaries, but its elapsed time and attributable incident change stay unknown. The optional schema 1 flag `TimingGap` records this distinction only on interrupted rows. Older rows without this field retain their original interpretation. Older builds ignore this flag and can lose it on resave. Preserve the original files before rollback.

An event file needs both quantity and report time or neither. A saved quantity, including zero, requires its manual burn. The report cannot postdate the saved observation. A missing primary with a lone temporary save also requires recovery. Stop the host, preserve the primary, .tmp and .bak privately and validate event key, schema, history and time before restoring a known good copy. A temporary file alone may be incomplete. No automatic promotion. Existing files are not migrated.

Run `python3 Tools/Test-EngineerCloud.py` with .NET SDK 8 for isolated synthetic checks. The runner compiles temporary C# 7.3 copies without the Opponents adapter, WPF, host expressions or recording reader. It uses the SDK copy of Newtonsoft.Json. Follow the Windows procedure below for product verification.

For operating procedures see the [Race Engineer team guide](../Features/Race_Engineer_Guide.md).

## Follow service reconciliation · 002D candidate

The decision lives on the existing completed stint. A qualified exit on a followed run with a next row binds the request and forecast revision. The session, team entry, slot, active driver, local identity and role must remain continuous. The driver's matched CORE 022 completed box result, positive net rise and clear stall establish the default **Assumed** planning decision. It advances one request. The request can include MAX and tyres. Neither becomes an observation. There is no separate service, tyre or repair detector. A positive but short delivery may need manual correction because uplift cannot certify an exit target. Zero conflicts with the planned fill. Missing, interrupted, conflicting stall, substitutions and lane-only evidence leave work open. A prior partial report on the same run also requires review. An observer has no driver receipt and the indexed stall/tow surface cannot qualify a normal stop. Only a witnessed normal visit supports a manual **Observer assumption**.

Race Plan → Service Review shows the observation and decision separately. A correction names a visit and must use the current revision. Retain, Repair only and Partial reopen the same request. Record reported added litres separately from the net measurement. Confirmed requires the target and any requested compound. Deviation explicitly accepts different work. Neither feeds operational fuel or learning. Correcting an earlier visit withdraws Follow because later requests might move. Detached decisions stay in history and prevent automatic rebasing in that event. Schema 1 reads older events without decisions. Recovery restores the report and previous-assumption flag, never an active forecast. Replay remains isolated.

## Actual fuel for future Follow work

Consume the [Fuel Model completion](Strategy/Fuel_Model_Subsystem.md#actual-fuel-added) in the matching driver, session and pit visit only. `Result.Completed` carries nullable, unrounded litres. Positive is delivered uplift, zero is observed no rise, null is insufficient evidence. `Interrupted` cancels the observation without a completed stop. Do not poll provisional litres, infer litres from RefuelObserved or carry a result across authority changes. In the 002C candidates the adapter binds Started to the same observed entry, player slot and local active driver. Only the matching terminal callback can write a receipt, including on exit. A lost role, gap or changed session invalidates an open receipt. A replay cannot write live history. Optional schema 1 fields preserve result, nullable litres, driver ID and witnessed substitution. Older records default to unknown. A driver change requires consecutive available active IDs on the same team slot at or during the visit. The driver timeline records observations even when the change itself was unobserved. Strategy continuation remains separate under #929.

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

Race Plan opens on the working schedule. Expand Planning Inputs to edit local assumptions. Strategy → What If previews changes to the first future run or all future runs. Explicit laps, burn, pace, tyre cadence or compound override the working copy. Live bands require available operational values. Apply checks the originating revision, generation, locked rows and band again. Discard leaves the forecast alone. Follow requires coverage from pre-green with no partial stints. Attach before the first planned service. Each observed visit advances history independently, including a short run, missed box or repair. Entry holds timing. On accepted progression the next start uses the observed exit less the first start, including all intervening visits once. Pending work keeps later starts and availability withheld. What If deltas compare plans only. A single END row reports an extra visit. Every entry and exit retires prior trials even if the same work stays outstanding. Update may record these boundaries during fuel withdrawal. This permission is private to the observed boundary. It does not authorise a new Follow, trial or fuel edit. On a change of driving authority, wait for the next qualified publication before editing. Cached fuel, related cues and the active message withdraw immediately. A new or unresolved occupant or changed player slot withdraws the previous display. Neither a role change nor a camera move starts a new visit. Existing anchor, progress and coverage rules still apply. After two seconds without advancing observations the next observation follows the gap path, even without a callback at the stale clock. Confirmed reports survive, estimates need a new anchor, Follow detaches and unobserved intervals are partial. An expired display alone invalidates drafts without breaking continuous observations. Acknowledge and pit dismissal require current evidence. This uses the existing freshness rule. A small forward seek within the fresh window can still appear continuous. Displayed drift compares against an original with matching start when available. Interruptions can detach follow. Stop count is fixed. Service uses the existing timing owner. No race finish, optimal final refuel, remaining-race optimisation or arbitrary continuation is inferred. Those require a detached Strategy solution for that state. A changed working revision replaces the displayed What If preview or applied result with a prompt to preview again. Inputs remain editable.

## D · Competitors

Competitors keeps in-memory history within one event generation by class, team (or solo user) and car number. Opponents owns class order, reference pace and progress gaps. Missing rows interrupt coverage. The class view offers ±3 filtering, selected lane or stint history and up to 24 recent gap samples at 15-second intervals. The lap range uses the last two contiguous observed runs (at least four laps, lengths within 15%, one-lap padding, same known wetness and no observed caution). Lane durations outside 15–120 seconds disqualify comparisons as a conservative screen. Normal-duration repairs cannot be distinguished. No tyre or fuel inference. Verify thresholds on replay before relying on estimates.

## C · Stint History

Stint History lists intervals up to pit entry including short runs. Select a row for session boundaries, lane time, observed net uplift or no rise, interrupted or unknown fuel and observed driver changes. Tyres stay unknown. A lane duration alone cannot prove service. Filter by driver name. Save Note stores up to 500 characters on a completed interval. Replay stays in memory. Comparisons require three eligible laps and complete coverage. Negative delta is faster. Driver Rotation totals include only complete single-driver intervals and team points during those intervals. Boundary changes stay unassigned. No individual blame or fair-share inference. Older records without driver identity remain unattributed.

## B · Race Plan and Driver Rotation

Add an ordered roster in Driver Rotation. Runs repeats a driver. Optional unavailable periods use local dates and times. The next different driver defaults to engineer. Single-person rotation flags dual duty. Race Plan uses a specified number of runs, initially full tanks. The reserve is in litres on each run. Formation applies once. Unless the final tank level is overridden, each service fills to capacity at the entered effective linear rate using parallel or sequential service. The last row ends the schedule with no added stop. No race finish prediction. LIVE reads active data. MANUAL reads the currently selected manual planner only. Otherwise enter local inputs. Build Forecast applies fields. Select a row and Update Row to change driver, engineer and tyres. Save Original creates a timestamped schema 1 version in RaceEngineer/Plans. Load Original opens the latest. Forecast edits are local in memory. Copy or print an explicit built schedule. No Strategy mutation.

## A · Authority and recovery

Offline selection is local. An immediate command stage and authority change share a lock. Delays remain outside it. Frames expire two seconds after session time last advanced. Constant readings with advancing time are valid. Class rows require owner build age within one session second, unheld identity, matching car number and indexed position. Event reads wait on earlier writes on a background queue. Loading withdraws edits. For recovery stop the host, preserve both files and restore a validated matching prior revision. Corrupt data is never overwritten. PUSH below adopted burn or SAVE above it is withdrawn, as are infeasible targets.

## Tablet prototype

The four top areas open race, current stint and conditions details. The six main tiles open racing ahead, our car, racing behind, the local class window, fuel and the next stop. The physical strip positions bars by seconds on the selected ±5/25 scale. WIDGETS opens the gallery. RETURN goes home except from Adjust, which returns to Pit. Tap a traffic message to dismiss it locally. A changing ETA does not restart the six-second overlay for that position and class. The traffic column separates identification from gap and status. Class P1 reads the existing Opponents effective leader and gap without feeding its pace cache. Auto pit is optional. Enable Automatic Engineer pit screen in Settings under Dashboards. The opaque panel opens on lane entry. DISMISS at the upper right keeps the plan and hides the panel for that visit. Use the paired 005A editor for immediate changes. All services are local.

This prototype has no readiness claim. Class window pins P1 and fills spare rows from the other side using owner class rows. Team rank in the window follows effective class order. Pit reminders at ten and five minutes require a credible estimate and are locally dismissible. Turning off Engineer tracking leaves the driver protections and identity diagnostics in place. The existing H2H is restricted to observed driving. Return is at top right. Acknowledge any active alert before returning. No spectator PB, inferred repair duration, track map, unverified pit exit, complete warning arbitration or connected command workflow.

## Plugin tab

Open Race Engineer after Strategy. Strategy edits current fuel and next service. Finish typing with Enter or move focus. Race Plan copies planning inputs without changing Strategy. History lists observed intervals and driver changes. Competitors separates class rivals and physical neighbours. Offline planning and rotation remain available.

## Fuel and service

Working changes take effect separately from confirmation. Measured driving fuel takes priority. The Strategy dashboard requires Fuel.Burn.TargetValid for its TargetBurn display. A missing validity flag shows dashes. Manual or last observed fuel decreases by adopted burn, independent of selected guidance. The 20 minute reminder uses session seconds. Lane entry and gaps withdraw anchors. AssumeFull requires evidence of rising measured fuel, coherent exit progress and explicit local selection. Distance since exit is already consumed. A measured departure cancels this option. No automatic refill. Never infer tyre work from lane time.

Reach uses the shared StintFuelMath and the effective one-lap pit reserve. Remaining time and local service estimates assume selected burn, known pit geometry, pace and arrival balance. Service time uses the local selection. Add normalised lane loss and the pit transition allowance once. No lane evidence leaves total loss unknown. Observer burn bands and pace require a matching car and track profile, with last-three pace as an observed fallback. Fast repair requires a finite available allowance and suppresses unmodelled time. Local Clear removes all services. Select restores MAX, previous compound (initially dry) and tear-off. No action sends a simulator command.

## Overview

At the existing 250 ms update, match CarSA player for physical all-class traffic and Opponents player for race rivals. Native class position is separate from effective order. Withdraw the race view on absent current rank or target progress. Read gap and pace values from the subsystem, with signed display text (+ ahead, − behind). Use RE.Acknowledge for the current local Engineer banner only. Stint elapsed describes coverage. Remaining time needs a fuel estimate.

## Local event history

RaceEngineer under plugin storage contains one schema 1 JSON file per hashed event and entry, plus the previous revision as .bak. No automatic deletion. SimHub host replay stays in memory. The simulator playback flag can change when a seat is vacated, so it vetoes commands independently and does not reset the team event. An absent schema, incomplete history structure, mismatched event or future revision blocks writes and reports Recovery required. Restore a checked backup with SimHub stopped. Recovered stints are partial. Driver changes are distinct from lane trips. Pace excludes pit laps, missing or implausible times, missing or off-track indexed surfaces, changing team points and disrupted laps. A one-sided lap wrap cannot accept a new confirmation. Persistent disagreement or missing progress invalidates the fuel anchor. Three eligible samples qualify the recent average. Team counter resets invalidate attribution. No individual blame is inferred.

## Passive context

EngineerContext.Update reads the current iRacing session and joins the player slot against Drivers01–64 on CarIdx. A team uses its team ID and car number across substitutions. Solo uses user ID and number. The camera is diagnostic only. Conflicting indexes, duplicate matches, unknown team mode and changed entry identity withdraw the binding. Session change, replay rewind, a gap over five session seconds or disconnect starts a new observation generation. A fresh frame can contain unchanged values. The two-second advancing frame limit is provisional pending replay.

RE.Driving requires matching local and active IDs, both track flags and explicit non-spectator status. It describes observed driving only. It does not decide pre-grid commands. RoleKnown distinguishes unknown from a negative observation. DriverAuthority now separates control eligibility from team driving samples. The driver may configure controls before gridding. During a team handover the crossing detector continues, but mixed laps do not enter fuel, pace, LapRef or summary learning. Loss cancels launch traces and shift cues. Existing authorised dirty profile edits may still save. Connected role semantics and delayed callback behaviour need verification.

After the Release build run Tools/Test-Engineer.ps1, Tools/Test-EngineerDashboard.ps1 and Tools/Test-EngineerView.ps1. The first checks local actions, referenced properties and NCalc syntax against the installed assembly. It evaluates eight packaged Driver and Strategy expressions with local substitutes for isnull and format. It checks measured zero, missing guidance, observer routing, genuine pre-grid and current versus absent rank. The last check renders compiled WPF with synthetic observations and exercises local service and fuel edits in both directions. It does not operate SimHub. Spotter replay exercised Driver and Strategy in separate test copies. Observer gating also covers Driver pre-green and garage overlays and the Strategy stint rail and positive fuel health message. The Driver Timing page requires positive host rank. During active race observation the same guard used for observer guidance also requires agreement with RE.ClassRank. Disagreement and missing values display `--`. RE.LastClassRank is history only. This changes no League Class ordering. Full driver parity and connected checks remain pending.
