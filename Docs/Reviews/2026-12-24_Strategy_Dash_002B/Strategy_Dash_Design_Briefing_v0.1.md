# Strategy Dash Design Briefing v0.1

**TASK 002B — DASH — Strategy Dash Native Design Pilot**
OWNER REVIEW · 24 December 2026 · UKSIM desktop · [Review files and verification](README.md)

Basic groups strategy, start fuel, burn and stops. Advanced adds detail and four direct controls. Both views use the same data.

**Review scope.** Decide whether to keep this visual hierarchy and the native navigation technique. Six layouts are built. Detail pages, other phases and device qualification remain on hold.

[Open the illustrated PDF](Strategy_Dash_Design_Briefing_v0.1.pdf) · [Safe six-screen walkthrough](Lala-002B-Preview-Only.simhubdash) · [Bound development dashboard](Lala-002B-Strategy-Lab.simhubdash)

The originals are licensed WPF captures from [002A at 0a97abc4](https://github.com/Lalabot77/LalaRaceAssist/tree/0a97abc4bfd23f4ca7eccc62bec508950214e199/Docs/Reviews/2026-12-23_Strategy_Dash_002A). All proposed screens marked PREVIEW use fixed examples in a separate, action-free SimHub template. Compare layout and meaning across the pair. Values are not matched telemetry. Tap anywhere in Preview Only to advance. Keep this review offline. The bound Lab contains real plugin actions.

## 01 · Idle

|Original · 002A|Proposed · fixed WPF example|
|---|---|
|[![Original](images/original-idle-simple.png)](images/original-idle-simple.png)|[![Preview](images/01-idle.jpg)](images/01-idle.jpg)|

Check readiness before choosing a view.

**Original.** Five rows mix switches and status. The old SIMPLE or ADVANCED choice belongs to the plugin. In the two-window test on #1015 one press changed both.

**Native pilot.** A shared Idle layer shows the plugin version, readiness, health, League state and roster size. The bottom controls retain Monitor, League, selected fuel DATA and dark mode. The selector stays in the title bar.

**Review.** Check whether the separate readiness and monitor cards justify the space. The preview uses a fictional roster. Bound WPF showed Disabled and a genuine count of zero.

## 02 · Configuration

|Original · 002A|Proposed · fixed WPF example|
|---|---|
|[![Original](images/original-idle-advanced.png)](images/original-idle-advanced.png)|[![Preview](images/02-configuration.jpg)](images/02-configuration.jpg)|

Keep a short route back to the selected mode.

**Original.** The comparison shows the old idle controls in Advanced. There was no equivalent nine-way menu in 002A. The Strategy page embeds DashOptions, which splits status, dash controls, Button Box, tools and an unfinished message page.

**Native pilot.** Settings offers mode and brightness controls. Fuel, Pit, H2H, Fuel Calculator, Track Learning and Shift Learning reserve their places. Button Box needs a key audit. Custom Messages remains unavailable.

**Review.** Only settings, the mode selector and RETURN are wired here. A main tile directs attention to its outlined menu entry. The other entries are labels until detail construction is approved.

## 03 · Basic gridding

|Original · 002A|Proposed · fixed WPF example|
|---|---|
|[![Original](images/original-09-grid-basic.jpg)](images/original-09-grid-basic.jpg)|[![Preview](images/03-basic-grid.jpg)](images/03-basic-grid.jpg)|

Separate the fuel in the car from the amount required.

**Original.** At Zandvoort, 410 / 110, the countdown read 46 seconds. Start fuel was OK, the fuel delta was positive and no fast repairs were available. The fuel quantity sat in the left rail.

**Native pilot.** The four tiles cover strategy, start fuel, burn and the next stop. The one-stop example puts 52.0 L measured beside a 52.0 L start target. The race total is 76.0 L. A +3.0 L margin includes the requested stop fuel.

**Review.** A positive margin can depend on the MFD request. Decide whether Basic should show the request beside the target. The lower-right line retains temperatures and track condition. Humidity and usage are deferred.

## 04 · Advanced gridding

|Original · 002A|Proposed · fixed WPF example|
|---|---|
|[![Original](images/original-09-grid-advanced.jpg)](images/original-09-grid-advanced.jpg)|[![Preview](images/04-advanced-grid.jpg)](images/04-advanced-grid.jpg)|

Read the plan and the MFD request independently.

**Original.** The three-second sample was still phase 110. The original grouped predicted stints with readiness and placed controls down the left. A distinct 120 sample is still missing.

**Native pilot.** The nine tiles separate the required strategy, start target, delta, fuel on board, burn, next stop, conditions, stints and repairs. In this example the plan calls for 24 L and the driver has requested 27 L. The extra 3 L explains the margin.

**Review.** The four two-part pushbuttons stay below the information tiles. Check the smallest readiness text on a phone. A tap on STRATEGY cycles the existing fuel source. It does not select Basic or Advanced.

## 05 · Basic formation

|Original · 002A|Proposed · fixed WPF example|
|---|---|
|[![Original](images/original-10-formation-basic.jpg)](images/original-10-formation-basic.jpg)|[![Preview](images/05-basic-formation.jpg)](images/05-basic-formation.jpg)|

Keep the four decisions in the same positions as the grid.

**Original.** At Algarve, 410 / 200, the screen showed no stop, 51 L total, a 3.06 L/lap profile burn and +15.1 L. Repairs ran close to the bottom edge. The header carried simulator time.

**Native pilot.** FORMATION replaces the grid label and track temperature replaces the countdown. The example shows 66.0 L measured, 50.9 L required and +15.1 L. No stop reads N/A. Unlimited repairs have their own field.

**Review.** The phase change keeps the same target and delta positions. The remaining formation allowance already enters the supplied calculation. The dashboard neither adds an allowance nor offers a simulator-time toggle.

## 06 · Advanced formation

|Original · 002A|Proposed · fixed WPF example|
|---|---|
|[![Original](images/original-10-formation-advanced.jpg)](images/original-10-formation-advanced.jpg)|[![Preview](images/06-advanced-formation.jpg)](images/06-advanced-formation.jpg)|

Keep the operating controls distinct from calculated advice.

**Original.** The Advanced formation example carried the burn plan, fuel total, repairs and direct selectors. Its legacy phase was 2, the same value recorded while gridding.

**Native pilot.** ActivityPhase 200 selects formation. The no-stop example combines N/A next refuel, an OFF MFD, OFF refuel and a subdued STBY source. The advisory burn can still read NORM / PROFILE. No service was requested.

**Review.** A grey source is unavailable while refuel is off. Keep the distinction between the active DATA basis and the selection. Decide whether the existing next-compound indicator needs a dedicated place beside TYRES.

## 07 · Editable construction

[edit-heading](images/edit-heading.jpg) · [edit-state](images/edit-state.jpg) · [edit-preview](images/edit-preview.jpg) · [edit-import](images/edit-import.jpg)

**Approved direction.** Use a 1060 × 540 landscape canvas on the 7-inch tablet and Samsung S23. Remove the permanent rail. Keep settings at the top right, a visible one-touch mode selector, common details and a bent-arrow RETURN. Omit the simulator-time switch.

**Pilot dimensions.** Basic uses two columns of 518 × 229. Advanced uses three columns of 342 × 119 above four 255 × 82 controls. The title band occupies 64 px. Rounded cards use a 13 px radius, a 2 px outline and a blue upper section. Roboto Bold separates 16–22 px labels from 27–40 px principal readings.

**Colour and meaning.** White identifies measurements, grey labels and missing values, cyan selections and routes, violet calculated guidance, green surplus, red shortfall and amber caution. Read the label and sign alongside colour. A valid zero stays numeric. Missing fuel and time use dashes.

**Editor procedure.** Open Basic or Advanced in Dash Studio. Expand Gridding or Formation. Hide the other layer while editing and restore the original eyes before saving. Select the text in the hierarchy beneath a transparent tap. In Advanced, expand Operations then Source. Change Source.State independently from Source.Tap. Keep the locked surfaces and local group coordinates.

**Evidence.** A native arrow-key edit moved Basic Heading.Name from x=25 to 26. The saved definition confirmed the change. It was restored to 25 and reopened. The final import covers the shared idle background behind each phase. For sample data use Preview Only, where the six tabs have editable text and no plugin actions.

## 08 · Navigation and return

[window-a-basic](images/window-a-basic.jpg) · [window-b-advanced](images/window-b-advanced.jpg) · [window-b-menu](images/window-b-menu.jpg) · [fuel-route](images/fuel-route.jpg) · [after-import](images/after-import.jpg) · [import](images/import.jpg)

**Local proof.** A and B both opened in Basic. Only B switched to Advanced. A remained Basic while B opened Configuration and returned to Advanced. A then opened its own Basic menu and returned. After reimport, changing mode in Configuration directed RETURN to the new mode.

**Native structure.** Two home screens each contain grid and formation layers. Both reference Shared idle. Ten thin screens reuse Shared configuration. Each mode has a plain menu and Fuel, Pit, Track or Calculator focus. The 14 editor entries represent six layouts. No shared StrategyDash mode property, toggle, mutable script or plugin field stores the view.

**Routes.** Settings opens the plain menu. Strategy and stints lead to Calculator, fuel quantities and burn to Fuel, and service or repairs to Pit. Advanced conditions lead to Track Learning. A cyan outline locates the intended destination. RETURN names the exact home screen. Changing mode on a focused menu clears focus.

**Limits.** The 800 × 408 desktop title bar intercepted a centre press. The lower edge worked, as did centre selection when maximized. SimHub recorded a QuickRun last idle screen. Simultaneous window independence does not establish separate saved defaults, device clients, role transitions or restart behaviour.

**Alternatives.** Keep the explicit return targets for the pilot. For the full suite compare two lightweight return hosts around each shared detail with a child widget that retains its own mode. Verify widget scope, touch, page resets and two-device isolation first. Avoid relying on an untested history stack or a shared global fallback.


## 09 · Property and control contracts

All plugin names below use the LalaLaunch prefix. The dashboard reads status and sends the original registered actions. No timing, learning, planning, command or fuel calculation moved into the display.

|Subject|Binding and decision|
|---|---|
|Eligibility|GameRunning off selects Idle. SessionType 400, 410, 420 or 430 plus ActivityPhase 110 or 120 selects grid or start ready. Phase 200 selects formation. Fuel.ObserverUnavailable blocks these layers. Other running contexts show an outside-pilot notice.|
|Idle|Plugin.VersionNumberText and StatusText, MonitorSystem.Text, LeagueClass.ConfigStatusText and LoadedCount, Fuel.Refuel.DataMode, Dash.DarkMode.ModeText, BrightnessPct and OpacityPct. Keep MonitorSystemToggle, LeagueClass.ToggleEnabled, ToggleDarkMode and DarkModeBrightnessDecrease / Increase.|
|Fuel on board|Use positive DataCorePlugin.GameRawData.Telemetry.FuelLevel in litres first. With SessionState 1–3 and no positive live reading, require Fuel.Setup.FuelLevelValid and positive Fuel.Setup.FuelLevel. Mark SETUP explicitly. Suppress unknowns. Never infer a measured empty tank from this fallback.|
|Requirement|PreRace.TotalFuelNeeded includes the remaining formation allowance once. Use StrategyDash.StartFuelRequiredLitres for the capped start target and StartFuelAdviceText / StartFuelStatus for the comparison. StatusText and StatusColour under PreRace describe feasibility. Stints and StrategyDash.StrategyText describe the requirement.|
|Margin and burn|PreRace.FuelDelta is signed. Only one-stop includes the requested add. StrategyDash.BurnPlanText describes the basis. Fuel.Refuel.SelectedBurnPerLap supplies L/lap. ContingencyText is supplied by StrategyDash. Keep forecast and source separate.|
|Service and conditions|StrategyDash.NextRefuelAdviceText is pre-green guidance. dpFuelFill and PitSvFuel report the MFD request. FastRepairAvailable above 250 displays UNLIMITED. Fuel.Live.TotalStopLoss is an estimate. RoadTemperature, AirTemperature and Surface.TrackWetnessLabel supply conditions. The clock formats valid SessionTimeRemain only.|
|Tyres and refuel|Pit.TyreControl.ModeCycle cycles OFF → DRY → WET → AUTO → OFF. Pit.FuelControl.ModeCycle cycles OFF → MAN → AUTO → OFF subject to engine guards and MFD ownership. Use their ModeText feedback. These actions can send real commands.|
|DATA and strategy|Pit.FuelControl.CycleData switches LIVE / SAVED and resets source to STBY. DataText shows the active basis including PEND, SIMH, DFALT or FAIL. Pit.FuelControl.SourceCycle follows STBY → NORM → PUSH → SAVE → STBY while refuel is enabled. SourceText reports the actual selection.|

## 10 · Phase matrix for preparation and qualifying

Only the first three rows are native. The remaining rows are proposals. Both modes follow the same presentation catalogue. A missing phase does not justify inferring one from the clock or a legacy mode.

|Session / activity|Basic priority|Advanced extension|
|---|---|---|
|Idle / menu|Shared readiness, selected DATA, League and display controls.|Same content. Keep the local choice on return.|
|Race / 110, 120|Countdown, start fuel, plan, conditions and repairs. Label 120 START READY.|Add stints, contingency, MFD and direct pushbuttons. Do not infer readiness at three seconds.|
|Race / 200|Keep the grid geometry, replace the timer with track temperature and show burn.|Retain the nine positions, selected burn basis and service controls.|
|100, 200 / 10|Practice garage shows conditions, profile readiness, supported fuel range and learning state.|Add profile references and pit loss. Label setup fuel. No physical traffic.|
|300, 310, 320 / 10|Qualifying garage leads with fuel endurance in laps, then best and last valid times.|Show burn and setup provenance. Withhold the range if unsupported. No garage traffic.|
|Race / 10, 100|Pre-race shows recommended start litres, PreRace.SelectedText and contingency.|Retain StrategyContingencyAdd1L and StrategyContingencyRemove1L. They alter the recommendation only. Never claim a car setup change.|
|200 / 310|Practice running leads with timing, fuel range and learning progress.|Add reference pace, burn confidence and track learning eligibility.|
|310 / 400, 320|Solo qualifying shows an outlap, then timed pace and remaining fuel. No traffic.|Compare personal best and current attempt. Retain OUT LAP until the owner reports a transition.|
|320 / 400, 330|Open qualifying keeps timing and fuel first. Add eligible nearby traffic on track.|Separate physical traffic from race order. Unknown qualifying type 300 withholds traffic.|

## 11 · Phase matrix for the race and exceptions

These concepts remain provisional. Preserve existing automatic interventions and dismissal semantics. A stable pit decision, a selected-burn forecast and a driver request answer different questions.

|Session / activity|Basic priority|Advanced extension|
|---|---|---|
|400 / 300|Race estimate unavailable. Show supported measured fuel and await classification.|Expose the missing estimate. Never treat unknown as no stop.|
|410 / 300|No-stop race shows finish margin, required burn and whether a stop has become necessary.|Show supported endurance, pace trend and reserve separately.|
|420 / 300|Single stop shows the stable pit decision, target and MFD request.|Add projected range, service loss and post-stop margin.|
|430 / 300|Multi-stop leads with the next stop and current stint. Refresh after each visit.|Separate later stints from the immediate fill and selected burn.|
|Window / 300|Fuel.PitWindowState and PitWindowLabel govern the decision. Preserve SET FUEL, N/A and unknown cases.|Label Fuel.PitWindow.SelectedOpeningLap and SelectedClosingLap as forecast. A zero forecast cannot force OPEN.|
|Any / 700–725|Physical entry, lane, approach, box and leaving box take priority over ordinary racing even at 410.|Preserve AutoPit and entry interventions. Show service progress, fuel to go and repairs only when supported.|
|Any / 730, 400|Give exit and rejoin warnings precedence, then show actual fuel and outlap context.|Keep the exit estimate distinct from observed traffic. Restore the selected view when safe.|
|Final laps / 850|Keep the player's fuel and lap decision while only the leader has finished.|Use Race.EndPhase and supported projections. A leader flag alone cannot trigger the player debrief.|
|Player 800 / end 900|Show results and end fuel. Suppress routine fuel warnings on player finish.|Retain valid RaceFinish snapshot values, class result, best laps and fuel debrief. Do not fabricate missing results.|
|Observer 20 / unknown 0|Withdraw personal calls, unsupported fuel and commands. State the missing context.|Retain only explicitly supported observer information. Re-evaluate after reconnect and session changes.|

## 12 · Decisions and verification

**Visual decision.** Keep or revise the four-card and nine-card hierarchy, blue header bands and bottom pushbutton row. Review phone readability, the placement of the MFD request in Basic and the proposed omission of humidity, track usage and the next-compound cue.

**Construction decision.** Accept or revise the shared backgrounds, conditional layers and explicit return targets. Confirm the preferred approach to desktop title-bar overlap and the number of editor routes before commissioning detail pages. The remaining phases are proposals only.

**Strategy and Fuel owners.** Review whether to publish a single valid fuel-basis label and an explicit pre-green validity flag. Confirm selected-burn provenance and garage endurance before wider binding. Do not repeat formation maths. Keep tactical Fuel.Refuel outputs for the race.

**Dashboard and Core owners.** The old Basic service gate excluded a no-stop box visit. The old Advanced forecast could disagree with the stable window. Legacy phase 2 cannot distinguish grid from formation. Verify solo outlap transitions, 850 during physical service, finish precedence, stale recovery and disabled hits. Keep #1016, #1017, #943 and #944 separate.

**Verification.** Native editor, WPF idle, independent selection, RETURN, six fixed previews and import were exercised. Offline checks passed for bounds, routes, registered actions, expression parsing and selected edge cases. No solution build was needed for this presentation-only package. No service dispatch, replay, connected test or physical device trial.

**Disposition.** Preserve 001, draft #1015 and the #1014 reference. No production package, plugin, Strategy or Engineer candidate changed. UKSIM was restored and released. Keep the pilot on the development branch for owner review. Wider construction needs acceptance.

### Reference record

- [Dash Studio standard](../../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md) · [Integration](../../Subsystems/Dashboard_Management/Dash_Integration.md) · [Parameters](../../Internal/SimHubParameterInventory.md) · [Fuel](../../Subsystems/Strategy/Fuel_Model_Subsystem.md) · [Pit controls](../../Subsystems/Pit_System/Pit_Commands_And_Fuel_Control.md)
- [Accepted Strategy package](https://github.com/Lalabot77/LalaRaceAssist/blob/f32564950c124cf0f3991f567d3dce7843625754/Dash%20Files/Lala-Strategy%20Dash.simhubdash) · [002A evidence and inventory](https://github.com/Lalabot77/LalaRaceAssist/blob/0a97abc4bfd23f4ca7eccc62bec508950214e199/Docs/Reviews/2026-12-23_Strategy_Dash_002A/README.md)
- [HMI v0.2](https://github.com/Lalabot77/LalaRaceAssist/blob/b28ebbea96f911c02790017ddc6f145694ebe5c5/Docs/Product/HMI_Design_Standard.md) · [Illustrated Engineer v0.4](https://github.com/Lalabot77/LalaRaceAssist/blob/b28ebbea96f911c02790017ddc6f145694ebe5c5/Docs/Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.pdf) · [Latest visual evidence](https://github.com/Lalabot77/LalaRaceAssist/tree/b28ebbea96f911c02790017ddc6f145694ebe5c5/Docs/Reviews/2026-12-23_Race_Engineer_003F). Style references only.
- [Host release on #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8032444543) · [Dashboard issue #904](https://github.com/Lalabot77/LalaRaceAssist/issues/904)
