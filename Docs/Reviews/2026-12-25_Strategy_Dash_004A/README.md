# DASH 004A — Pit Detail Screen Audit and Design

**OWNER REVIEW** · UKSIM desktop · New DASH 004 · offline design only · [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904) · [#881 allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8067627959) · [draft #1018](https://github.com/Lalabot77/LalaRaceAssist/pull/1018)

[Mobile PDF](Owner-review.pdf) · [Editable illustrated design](Design.md) · [Single-file HTML with editable inline vectors](Pit-design.html) · [Complete object and binding register](Bindings.md)

Keep the service controls fixed. Give the remaining box time and actual work the most space once service starts. Separate local navigation, automatic presentation and acknowledgement. Use the existing tank and show the remaining delivery in its footer only when valid. **Review the five choices on PDF p. 34 before commissioning 004B.** No dashboard behaviour changed.

![Fixed active service example](images/service.svg)

## How to review

Pages 1–14 compare the production layout with the proposed phases. Pages 15–24 cover controls and data ownership. Pages 25–33 give the production audit, issue findings and phase matrix. Pages 34–36 cover decisions, next scope and verification. Pages 37–49 map object paths to expressions. Use the PDF bookmarks for direct access. Download the HTML for an offline, self-contained copy. Edit its text and inline SVG in a text editor, or use Design.md and individual SVGs. No dashboard actions or script execution are required.

|Existing layout|Proposed layout|
|---|---|
|[![Manual reconstruction](images/legacy.svg)](images/legacy.svg)|[![Manual proposal](images/manual.svg)](images/manual.svg)|
|[![AutoPit reconstruction and hidden touch area](images/legacy-auto.svg)](images/legacy-auto.svg)|[![Automatic lane proposal](images/lane.svg)](images/lane.svg)|

**All 15 figures are original 1060 × 540 vector diagrams.** The two reconstructions map production Strategy v1.1.1 objects and simplify appearance. The other figures are fixed design examples against accepted v0.3.1. No native Pit render, command, calculated outcome or runtime change is claimed. For earlier native evidence only, see [003C Service](../2026-12-25_Strategy_Dash_003C/images/Service.jpg) and [002A paired mains](https://github.com/Lalabot77/LalaRaceAssist/tree/0a97abc4/Docs/Reviews/2026-12-23_Strategy_Dash_002A). Neither is a render of this proposal.

## Phase and figure register

|State and artwork|Manual Pit|Automatic presentation and limit|
|---|---|---|
|[Normal racing and manual selection](images/manual.svg)|Home until local tap. Review service, window and forecast.|Independent plugin force can show the overlay. Local GoTo has no arming effect.|
|[Approach and entry](images/entry.svg) · 700|Distance, MFD and tyre mismatch.|Only if already triggered. Retain warning gates. No new braking cue.|
|[Lane](images/lane.svg) · 710|Same cards with local navigation.|After plugin activation show the automatic header and ACK MSG.|
|[Box approach](images/box.svg) · 715|Box distance and selected work.|Three physical slots and separate predicted rank. A miss suppresses invented service.|
|[Active service](images/service.svg) · 720|Box progress and distinct MFD, WILL ADD and TO GO.|Same service priorities. A selected latch alone does not prove flow.|
|[Repairs](images/repairs.svg) · 720|Mandatory and optional remaining readings.|Keep plugin box countdown. No local sum or optional-inclusion assumption.|
|[Uncertain service](images/interrupt.svg) · 720|Measured fuel survives deselection.|Command failure example is independent of OFF. Clear unreliable progress.|
|[Departure](images/release.svg) · 725|Preliminary review, actual delivery if recognised.|Lane estimate stays. No second fuel stack.|
|[Exit](images/exit.svg) · 730|Physical and forecast targets. Manual report access.|Withdraw with plugin trigger. Retain Rejoin Assist.|
|[Report](images/report.svg) · out lap and later|Progressive until valid final. No extra history.|Transient verbose gates only. No automatic full report takeover.|
|[Observer or unavailable](images/unavailable.svg)|Local return and settings only.|Withhold. Player finish uses the existing result route.|
|[Tank options](images/gauge.svg)|Same passive geometry on Fuel and Pit proposed.|Comparison studies only. STRATEGY 020A and 020B pending.|
|[Traffic alternatives](images/traffic.svg)|Compact exit cards.|Recommend B with fixed physical rows, pending owner choice.|

## Acceptance choices

1. Accept the common 11-action layout for a development trial or retain larger targets. Keep the original eight actions, add the existing direct MFD switch, DATA cycle and ZERO. The ±1 and toggle faces retain their enable and dimming distinction. CLEAR ALL stays physically separate.
2. Accept a distinct automatic header and visible ACK MSG in place of the transparent lower strip, or keep the lower region and label it. Preserve the independent TogglePitScreen action. Plugin force must be distinguishable from automatic activation. Local RETURN and SETTINGS remain on manual pages.
3. Approve the proposed Pit and Fuel reuse scope for the agreed footer and tick changes. Keep the current MAX / ZERO toggle explicitly labelled until CORE 024A. Leave direct source choices on Fuel and preserve existing fault and warning contracts.
4. Choose the traffic representation. The recommended rows keep the three physical targets without a dependency on their rank. Retaining the vertical view needs a new fit and collision study.
5. Accept a local stop report with the progressive and final plugin text alongside unchanged transient gates. Leave unqualified predictions and completion states unavailable.

## Implementation boundaries for a later task

Reviewed branch `codex/904-dash-002b-native` at `9bb12dd754cc0e97d498d392558b042f320f0154`. Main `a0c7a37041b4a420c2621bf3f466c76e8a8524d4` matches for production packages and C# sources. The two reviewed development pit destinations are currently menu placeholders. The automatic overlay still carries the original eight service commands and MsgCx, with additional role and phase guards. The proposal reuses their identities.

|Parent|Local destination|Explicit home|
|---|---|---|
|Basic pit|c3edfff7-8869-53bd-adfe-6c2adeaacd82|0777e00d-0362-5f1f-b6de-86c2bda20b77|
|Advanced pit|6b2ac872-249e-502e-a857-4734d423416b|127680d9-7e7c-50fa-9ad5-bb05c81c88cd|
|AutoPit|b25d827a-f1ba-52a8-a814-1c6ed27b2cf5|No GoTo on dismissal|

Use thin, explicit parent routes and one shared detail definition. Keep per-origin settings return and same-origin Fuel links. Preserve access to Strategy and H2H through the menu. No conversion of a global command into navigation. Carry forward the 003A Burn Analysis Exit hazard as a reason to use clean GoTo objects. Reuse StrategyFuelTank definition d13ade2e-d738-5c8a-af61-b907da3c6bb8 with unique instances and existing resources. Recheck shared instance isolation. Never attach MAX to its volume.

The plugin owns toggles, command timing, transport, wet-weather corrections, validity, repair inclusion, debrief quality, learning and every derived quantity. Race Engineer supplies visual conventions only. Keep navigation masks separate from commands. Keep the existing warning layers above service and the command strip above routine feedback. A conditional warning must suppress covered hits. Validate simultaneous limiter alerts against the original host before changing their order. Respect monitor priority for unresolved fuel health, pit risk and traffic reliability without importing external alert logic.

## Evidence and open gates

- [DASH 001 carry-forward](../2026-12-24_Strategy_Dash_002B/README.md) and 002A source maps, [002D](../2026-12-24_Strategy_Dash_002D/README.md), [003A](../2026-12-25_Strategy_Dash_003A/Service.md), [003B](../2026-12-25_Strategy_Dash_003B/Gauge.md) and [003C](../2026-12-25_Strategy_Dash_003C/README.md). No separate 001 file identified.
- [HMI](../../Product/HMI_Design_Standard.md), [Engineer conventions](https://github.com/Lalabot77/LalaRaceAssist/blob/9e146a314220bbd2e31d9b161409b8d6690f64d4/Docs/Product/HMI_Design_Standard.md) and [Dash Studio](../../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md). Use the Strategy local header, PBA face and neutral cards, the Engineer pattern of a single upper-right return and covered-tap masking. Do not transplant Engineer’s local pit plan or its dismissal action.
- [Pit commands](../../Subsystems/Pit_System/Pit_Commands_And_Fuel_Control.md), [entry](../../Subsystems/Pit_System/Pit_Entry_Assist.md), [timing](../../Subsystems/Pit_System/Pit_Timing_And_PitLoss.md), [fuel](../../Subsystems/Strategy/Fuel_Model_Subsystem.md), [Opponents and PitExit](../../Subsystems/Race_Awareness/Opponents.md), [CarSA](../../Subsystems/Traffic_Awareness/CarSA.md) and [export inventory](../../Internal/SimHubParameterInventory.md).
- [Actions](../../../LalaLaunch.cs#L8600-L8627), [feedback and selectors](../../../LalaLaunch.cs#L9092-L9123), [pit screen](../../../LalaLaunch.cs#L11441-L11484), [service model](../../../PitServiceTimeModel.cs), [repair and loss](../../../LalaLaunch.cs#L23849-L24050), [exit blend](../../../LalaLaunch.cs#L22242-L22319) and [debrief](../../../PitDebriefEngine.cs#L631-L770).
- [#944](https://github.com/Lalabot77/LalaRaceAssist/issues/944) confirms stale sizing names on the mains. [#1016](https://github.com/Lalabot77/LalaRaceAssist/issues/1016) confirms an error without instance attribution. [#1017](https://github.com/Lalabot77/LalaRaceAssist/issues/1017) confirms getter exceptions without proving an embedded widget failure. No issue resolved here.
- STRATEGY 020A and 020B remain open for protected requirements, source and service validity. CORE 024A remains open for genuine MAN MAX. No guessed exports. Preserve the existing CORE 023A hold. WORKFLOW has first call on later runtime allocation.

## Verification

|Level|Result|
|---|---|
|Compilation|Skipped. Documentation and design only. No C# or project changes.|
|Automated logic tests|Skipped. No executable behaviour changed. No expression evaluation.|
|Static and integration|Production ZIP CRC, screen and widget walks, GoTo destinations, actions and source comparison. 170 objects, 221 binding sites and 109 distinct configurations. PDF rendered for layout inspection, all 15 SVGs checked, links and scoped diff checked. No project or release packaging change.|
|Manual SimHub|Not performed. No host, editor, replay, device or connected access. Retained v0.3.1 DEV and PREVIEW left untouched. No installed identity recheck.|

Property Snapshot list reviewed: no, as no property, action, group or runtime contract changed. Internal-only changelog impact. Review retention before any future integration. This evidence is outside the release inputs. Retain the existing branch, worktree and conversation for owner review. No implementation or merge authorised.
