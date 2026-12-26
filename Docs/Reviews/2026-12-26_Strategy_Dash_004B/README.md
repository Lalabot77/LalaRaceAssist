# DASH 004B — Pit Detail and AutoPit Implementation

**OWNER REVIEW** · UKSIM desktop · Existing DASH 004 · 26 December 2026 · [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904) · [Draft #1018](https://github.com/Lalabot77/LalaRaceAssist/pull/1018) · [Allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8082355018) · [UKSIM released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8082839319)

[11-page mobile review](Owner-review.pdf) · [PREVIEW, local navigation only](Lala-Strategy%20Dash%20PREVIEW.simhubdash) · [DEV, real controls](Lala-Strategy%20Dash%20DEV.simhubdash) · [Individual captures](#capture-register) · [004A audit](../2026-12-25_Strategy_Dash_004A/README.md)

![Fixed native manual Pit with fuel selected](images/Manual.jpg)

**Review the layout using PREVIEW.** From standby tap the title below PIT REVIEW, or start directly on Pit Manual. NEXT and BACK cycle through 15 examples. MENU returns to standby. Tap the tank or traffic scale to switch the whole right column. The gallery buttons replace live navigation and acknowledgement. All figures, commands, failures and colours in this gallery are illustrations. Older gallery examples remain accessible from the standby cards.

**Owner decision requested.** Review the four cards, the two control rows, the rail defaults and the priority given to repairs and interrupted work. Decide whether to retain this candidate for a later combined-plugin test. No operational acceptance, production replacement, replay or merge is requested here. The replacement pit-window graphic and alternative triggers remain deferred.

## Native source and behaviour

The two packages are editable Dash Studio sources and exports. Each is a ZIP with the named root .djson, local widget definitions, metadata, resources, licensed Roboto Regular and Bold and notices. Open the installed candidate in Dash Studio for further edits. No runtime generator or extra plugin is needed for the review. Development started from the retained [003C pair](../2026-12-25_Strategy_Dash_003C/README.md) and accepted [004A design](../2026-12-25_Strategy_Dash_004A/Design.md) at af48819a. One-time offline preparation assembled native objects and froze examples. Dash Studio saved and reopened DEV. PREVIEW was inspected without an editor save and its listing metadata was aligned with the root before final export.

* Basic and Advanced main tiles retain their existing routes to separate local Pit parents. Each has REPORT, FUEL, SETTINGS and RETURN. Settings and report return to the same Pit parent. FUEL opens the corresponding Fuel page, whose RETURN still goes to its own main. Burn Analysis RETURN still targets Fuel only.
* Both parents and AutoPit use one shared StrategyPit.djson definition at (0,47), 1060 × 484, inside the 1060 × 540 page. Each instance has its own ID. Manual starts at fuel, automatic at traffic. The only widget button is NextScreen on the full 112 × 484 rail at local x 941. Phase changes update the same instance through bindings. They do not navigate or write a shared preference. The fixed PREVIEW pages use separate frozen two-view widgets. Switching pages in the gallery cannot demonstrate continuous live AutoPit behaviour.
* AutoPit keeps the baseline overlay ID, trigger, duration, recovery mechanism and full-screen alerts. The existing PitScreenActive and MsgDashShowPitScreen gates still apply. The large invisible production Exit target becomes a labelled ACK MSG wired to MsgCx. Acknowledgement respects plugin suppression. It is neither a forced page change nor a simulated pit command. The underlying page remains under SimHub control. Rejoin Assist and the dimmer remain in place.
* The four cards present request or delivery, tyre selection or repairs, timing and estimated or recorded class exit. Window, required stops and fast repairs used versus available share a strip. Command feedback takes priority over debrief on the strip. The legacy verbose debrief keeps its MsgCx timing gates. The local report reads the plugin stop fields separately. Red on yellow distinguishes a current or next compound mismatch. No new braking instructions were added.
* Selection feedback uses the MFD flags, current and next compound and the existing mode, fault and command publications. The control lamps show the selection. Added fuel, stationary time, recorded outcomes and the plugin summary provide separate evidence. No tyre or repair completion is inferred from a switch. Off-session, observer and invalid driver presentations hide service controls. Replay and warning guards inhibit contacts. These are source-level safeguards pending live checks.

|Fixed DEV contacts|Single action under LalaLaunch.Pit|
|---|---|
|MFD REFUEL, MODE, SOURCE, DATA|ToggleFuel, FuelControl.ModeCycle, FuelControl.SourceCycle, FuelControl.CycleData|
|TYRE MODE, FAST REPAIR|TyreControl.ModeCycle, ToggleFastRepair|
|−1 L, +1 L, MAX / ZERO, ZERO, CLEAR ALL|FuelRemove1, FuelAdd1, FuelSetMax, FuelSetZero, ClearAll|

The upper six contacts start at y 382. The lower five start at y 458. Each is 67 px high and ends before x 941. The legacy MAX / ZERO command alternates. Its next indication comes from FuelSetMaxToggleState. ZERO remains independent. No synthetic sequence or one-way MAN MAX is bound.

## What the numbers mean

|Presentation|Authority and limits|
|---|---|
|Request and plan|PitSvFuel with dpFuelFill gives the MFD selection. The local comparison subtracts validated Fuel.Refuel.NextLitres from requested litres to displayed tenths. It requires LIVE data, LIVE burn and lap sources, matching PUSH, NORM or SAVE source and no override. Otherwise plan and advice are withheld. This narrow comparison does not calculate strategy or prove publication coherence.|
|Tank|StrategyFuelTank.djson is a passive 112 × 484 widget shared with Fuel detail. Physical volume uses 371 px, the maximum permitted tank and measured FuelLevel. The current figure sits above, MAX and RES inside, with three unnumbered ticks. Measured zero remains zero. The existing explicitly identified setup path stays separate. Blue is measured and violet is achievable uplift. No live red or green comparison is enabled.|
|Delivery|Fuel.Pit.WillAdd is achievable uplift before service. The card keeps Box.WillAddLatched during supported service. TO GO uses WillAddRemaining with a plausible active stall, positive AddedSoFar, capacity, space and timing checks. This is a conservative display gate. A positive accumulated value cannot establish instantaneous flow, a pause, or completion. Unsupported estimates are withheld on inconsistent box state or command failure.|
|Timing|Fuel.Live.TotalStopLoss, Pit.Box.DistanceM, TimeS, TargetSec, ElapsedSec and RemainingSec and PitExit.TimeToExitSec drive the changing card. Whole countdown seconds round upward, then split into minutes and two-digit seconds at 60. Mandatory PitRepairLeft leads while positive, followed by PitOptRepairLeft. The display never schedules sequential or simultaneous work.|
|Traffic|Car.Valid and valid Car.Ahead01–03 and Behind01–03 slots provide signed relative gaps, car number and class colour. EXIT maps planned total loss before entry and plugin exit time in lane. EXIT > indicates beyond 25 s. Nearby labels may overlap in dense traffic. The adjacent PitExit card uses the predicted class rank and its own gap targets, never physical rank.|
|Debrief|Departure and exit show recorded stop data where available. Preliminary and final use Pit.Debrief state, signed summary, timing source, predicted and actual exit samples and plugin quality. The actual exit sample is historical. No classification, pit loss or opponent order is reconstructed.|

## Verification

|Level|Result|
|---|---|
|Compilation|Not run. Native dashboard assets and review material only. No changes to the shared plugin, solution or installed DLL.|
|Automated logic|From a trusted checkout run Python 3 on [verify.py](verify.py) with Node on PATH. It checks the archive hashes before [verify.cjs](verify.cjs) evaluates packaged JavaScript with [fixed data](examples.json). 149 distinct expressions sampled and 76 explicit expectations passed, including rounding, zero, missing values, provenance, replay inhibition, interrupted service and EXIT movement. No SimHub interpreter, command transport or live timing is simulated.|
|Static and integration|Both packages passed ZIP CRC, source, metadata, role, local target, action, widget, geometry and regression checks. Tools/Audit-Dashboard.py reported no generic items and no PREVIEW formula sites. The original DEV screens outside Pit, AutoPit and the settings legend match after normalising version text. The shared tank is intentionally revised. The overlay trigger and alerts match the baseline. All 29 images were inspected and the PDF rendered for review.|
|Manual native|Licensed SimHub 9.13.11 on UKSIM, disconnected. Saved, closed and reopened DEV, inspected PREVIEW in the editor, exported both. Used the WPF next-screen control because standby lacks the running Pit tile. Both settings loops and both main returns worked. Basic report returned to Pit. Both Fuel parents showed offline inhibition. PREVIEW rendered all 15 examples, manual and active-service rail changes and retained manual traffic after wrapping the gallery. Verified revised lane, repairs, interruption and departure examples. No operational contact, reset, replay or connected testing.|

### Remaining gates and referrals

* CORE 024A [#1020](https://github.com/Lalabot77/LalaRaceAssist/pull/1020) must supply verified LalaLaunch.Pit.FuelControl.SetMax before a genuine MAN MAX can replace the labelled toggle. STRATEGY 020A [#1022](https://github.com/Lalabot77/LalaRaceAssist/pull/1022) is unbound. A later integration must check Fuel.Guidance READY, a positive unchanged Revision bracketing related reads and VALID, DEGRADED or UNAVAILABLE independently. Confirm native read behaviour and coherent rate, distance, requirement, reserve, capacity and source. A shared frame alone proves nothing. Never combine runtime, LIVE and SAVED bases.
* STRATEGY 020B still needs explicit stop identity, authoritative active flow, interruption and completion validity and a service-aware remaining requirement before live comparisons. If standalone tyre and repair outcomes or per-value freshness are needed, request explicit plugin validity and completion exports. Do not infer these from selection or available space. Neither plugin candidate was installed or combined.
* Keep #1016 open. The new Pit timing path avoids the failing formatting pattern. The production emitting instance and the historical blank remain unattributed. Keep #944 for stale production sizing and Track Learning bindings and #1017 for opponent getter failures. This rail avoids PositionInClass. No upstream fix or attribution is claimed. #943 popup launch toggle, #950 release binding checks and #960 ShiftLearning remain outside scope.
* Safety referral retained. Production Burn Analysis Exit stores a FuelRemove1 action under a conflicting BurnDisplayToggle override. It was never dispatched. Review that source separately before operational use.
* Require separate approval for live or replay checks of activation, dismissal, warning priority, underlying-page recovery, continuous automatic rail retention, simultaneous clients, device touch and readability, MFD acceptance, command failure, service regulations, interrupted delivery, traffic, stop finalisation and regression under load. Disconnected rendering does not settle these.

## Installation and retention

Both installations remain in DashTemplates. The original 81 files, full native exports and pre/post configuration copies remain private. All 73 DEV export members and 22 PREVIEW members matched installed bytes. The full DEV export SHA-256 is `a5e94f1a78691d609bb9f9d52d819ff4aba89371bcd2e771cbbdc84614576c9c`. The public DEV review keeps 40 byte-identical members, excluding 33 extra host fonts. PREVIEW is the complete export. Archive hashes are pinned in verify.py. Dash Studio regenerated the DEV ID and omitted default zero radius values. The PREVIEW ID is retained. Both root and listing report v0.4.0.

|Installed root|ID|SHA-256|
|---|---|---|
|DEV v0.3.1|612702d8-d9f8-447d-823e-7e8d66007998|9d2b291f9bc56127bdd251388dab785813fe17fd76a6054b79686437ce1805d0|
|DEV v0.4.0|9296910c-1854-47f1-b632-cde5ed83e7fa|9dd32cdcf0f9273733158c2201be47887d2dfd42e7ebb734f5518632663f3a27|
|PREVIEW v0.3.1 and v0.4.0|62ae84cc-aaee-51eb-ae25-59824ccada19|Before 87b3480d3d20d0e0726e40fd9ebab4c12ce7ca72d29a8c4aadb5ea3fcd6e6af2 · After 5f95b3214efaf184d1217468edebdb196aa9f4c26ac17aae75e85cc189b4b2d0|

LaunchPlugin.dll stayed at 1.1.0.0 with SHA-256 `3c8f809fb5e8b79c15c1bcd7dec1503be222c5972f3f178d0a1ae24e7a406216`. After shutdown 62 changed configuration and backup files were restored. All 3,341 protected files matched the baseline, including 1,927 other dashboard files, 1,267 plugin data files, overlay layout, 144 plugin data and log files across the two snapshot locations, executable and DLL. Production Strategy and all three Engineer trees were unchanged. Keep this worktree, conversation and draft. Reassess temporary review evidence before any release.

## Capture register

All images are full-resolution v0.4.0 native captures. WPF titles or pointers may be visible. PREVIEW uses fixed examples only. DEV shows disconnected state only. Editor images establish editability only. The two production diagrams in the PDF use the [manual](../2026-12-25_Strategy_Dash_004A/images/legacy.svg) and [automatic](../2026-12-25_Strategy_Dash_004A/images/legacy-auto.svg) static reconstructions.

|Capture|Context and expected presentation|
|---|---|
|[Manual](images/Manual.jpg)|PREVIEW WPF • Fuel first|
|[ManualTraffic](images/ManualTraffic.jpg)|PREVIEW WPF • Traffic selected|
|[Entry](images/Entry.jpg)|PREVIEW WPF • Entry line  /  tyre mismatch|
|[Lane](images/Lane.jpg)|PREVIEW WPF • In lane  /  320 m to box|
|[Approach](images/Approach.jpg)|PREVIEW WPF • Box approach  /  62 m|
|[Service](images/Service.jpg)|PREVIEW WPF • In box  /  20 s left|
|[ServiceFuel](images/ServiceFuel.jpg)|PREVIEW WPF • 20 L uplift  /  12 L to go|
|[Empty](images/Empty.jpg)|PREVIEW WPF • Measured zero  /  60 L of space|
|[Mandatory](images/Mandatory.jpg)|PREVIEW WPF • Mandatory  /  1 minute 8 seconds|
|[Optional](images/Optional.jpg)|PREVIEW WPF • Optional  /  35 seconds|
|[Interrupt](images/Interrupt.jpg)|PREVIEW WPF • Service check  /  confirmation failed|
|[Departure](images/Departure.jpg)|PREVIEW WPF • Leaving the box  /  9 seconds to exit|
|[Exit](images/Exit.jpg)|PREVIEW WPF • Pit exit  /  2.6 seconds|
|[Preliminary](images/Preliminary.jpg)|PREVIEW WPF • Preliminary  /  loss pending|
|[Final](images/Final.jpg)|PREVIEW WPF • Final  /  51.2 seconds|
|[Report](images/Report.jpg)|DEV WPF • DEV disconnected  /  report|
|[Observer](images/Observer.jpg)|PREVIEW WPF • Observer|
|[Unavailable](images/Unavailable.jpg)|PREVIEW WPF • Unavailable|
|[BasicPit](images/BasicPit.jpg)|DEV WPF • Pit standby  /  local navigation|
|[BasicFuel](images/BasicFuel.jpg)|DEV WPF • Fuel detail  /  read only|
|[PreviewEditor](images/PreviewEditor.jpg)|PREVIEW editor • editable fixed manual page with the local controls.|
|[ReopenedPit](images/ReopenedPit.jpg)|DEV editor • reopened Basic Pit with standby visible.|
|[BasicReturn](images/BasicReturn.jpg)|DEV WPF • local RETURN selects Basic.|
|[AdvancedPit](images/AdvancedPit.jpg)|DEV WPF • Advanced Pit after returning from settings.|
|[AdvancedReturn](images/AdvancedReturn.jpg)|DEV WPF • local RETURN selects Advanced.|
|[BasicPitSettings](images/BasicPitSettings.jpg)|DEV WPF • local settings, Pit link guidance.|
|[AdvancedFuel](images/AdvancedFuel.jpg)|DEV WPF • Advanced Fuel inhibited.|
|[Retained](images/Retained.jpg)|PREVIEW WPF • manual traffic selected after gallery wrap.|
|[ManualSmall](images/ManualSmall.jpg)|PREVIEW WPF • manual on a smaller renderer.|
