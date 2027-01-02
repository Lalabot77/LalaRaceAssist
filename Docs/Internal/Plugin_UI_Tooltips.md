# Plugin UI Tooltips

004O · **ACKNOWLEDGE** — “Clear the displayed refusal and failure counts only. Verify history before retrying.” The [save summary](../Features/Race_Engineer_Guide.md#check-the-save-outcome) remains available across Engineer tabs. Pending counts and independent warnings survive acknowledgement.

004L · [CONFIRM FUEL](../Features/Race_Engineer_Guide.md#check-the-save-outcome) updates the local report. Read Fuel report for Pending, Committed, Refused, Failed or Session only. A separate header message identifies the latest other edit.

[004H Race Plan](../Features/Race_Engineer_Guide.md#when-history-is-held) · MONITOR ONLY permits current readings. Review the reserve source again. Pit reserve unavailable means no usable current projection. A dash for litres leaves the amount unknown.

[004F1 Race Plan](../Features/Race_Engineer_Guide.md#joining-a-race-in-progress) · Preview Start From Now reviews a separate partial recording without a plan. Preview With Saved Original reads the latest version without replacing the working schedule. Check entry, local date, station UTC and the displayed original. Cancel discards the preview. START FROM NOW never attaches Follow. Undo Alignment applies only to the prospective deadline. The live build lacks a protected admission provider.

[004F plugin header](../Features/Race_Engineer_Guide.md#check-history-before-using-the-plan) · Continuity verified describes historical storage. Recovery available requires a separately eligible preview. History read-only names the cause. Unsaved can include an incomplete transaction. Stop edits and preserve both evidence roots. No new control or tooltip.

[004B storage](../Features/Race_Engineer_Guide.md#3--application-or-storage-failure) · Unsaved or Recovery required calls for preserving the full event set. A duplicate cannot renew an earlier decision. No new tooltip, control or setting.

Race Plan → Recovery · [004 candidate](../Reviews/2026-12-26_Race_Engineer_004/README.md). Minus and plus adjust one minute. HHmmZ entry requires checking the displayed date. Edits and material changes to fuel or range clear acknowledgement. Review the refreshed values before confirming again. Earlier service corrections before the recovery anchor cannot advance the current schedule. No operational writer.

[003E read-only publications](../Reviews/2026-12-23_Race_Engineer_003E/Audit.md) · Existing Property Snapshot group CarOppH2H includes the new RE fields. Its UI label and controls are unchanged. No new local-time, edit or confirmation setting.

[003C dashboard](../Product/Race_Engineer_003C.md) · The new selectors are native dashboard controls. No plugin tooltip or local-time setting was added. A gallery selection does not change Strategy or send a simulator command.

[003B clock convention](../Product/Race_Engineer_003B.md) · REAL shows UTC and SIM shows simulation time. The local-time preference is a proposal. There is no plugin switch or tooltip for it in this candidate.

Race Plan → Service Review · choose a completed visit. Confirm all requested work or accept a deviation to progress. Partial, Retain and Repair only keep the request open. Applying an earlier correction stops Follow.

Engineer 002B keeps a current team header while fuel controls wait for publication. A blank quantity is unavailable. A displayed zero is a reading. No tooltip change.

The Competitors grid can clear between updates as rank changes. The physical strip is independent. No tooltip or layout changes. Missing lap or sector data in the embedded reference uses dashes or the existing unavailable state.

Race Engineer display review (#904). The existing Car/Opp/H2H Property Snapshot description includes the new RE lap clocks and verified H2H names. No changes to the selector, tooltips or capture rate. Confirm uses the same Cancel action on RETURN and Traffic.

Stint History retains the observed boundaries but leaves Time blank across tracking gaps. Lane time requires uninterrupted coverage from observed entry to departure. In Follow, lane loss pending means the planned allowance still applies until observed exit. No tooltip change. Reopen fuel edits after a role change. After expiry, wait for a fresh display before dismissing an alert or pit panel.

The Engineer leader line uses OUR CAR at self P1. A blank comparison is intentional. No tooltip or command change.
Replay restarts preserve profile locks. [Fuel lifecycle](../Subsystems/Strategy/Fuel_Model_Subsystem.md#fuel-lifecycle) requires no new control or tooltip.

Expand Planning Inputs to edit assumptions. Strategy → What If remains available offline. Race Plan snapshots the available Strategy basis. Build updates the working schedule. Save Original adds a version. Follow locks observed rows. What If accepts optional future overrides and requires Preview before Apply. Toggle Services clears the local plan or restores maximum fuel, the remembered compound and tear-off. Fast repair stays off on restore.

Track Engineer race history and operations defaults on. Turning it off suspends local history and projections. Identity diagnostics and driver protections remain active. Re-enabling tracking requires a new display publication before local operation edits resume.

Race Engineer 005A. The WPF INHERIT button and tablet RESET RESERVE clear the same override. The tablet keypad uses SET before separate confirmation. No new WPF controls or settings. Enter or leave the field to adopt working litres or prospective two-decimal burn. Confirm the driver report separately. INHERIT restores the plugin pit-entry fraction without changing report age. Service choices are immediate and local. Automatic Engineer pit screen defaults off and traffic messages default on. This setting controls ordinary approach messages. The local BOX THIS LAP and FUEL UPDATE REQUIRED banners take precedence independently. Acknowledgement does not change the plan. No new settings or tooltip controls in #904.

Validated against commit: HEAD
Last updated: 2026-12-16
Branch: main

Strategy review for #920 found no tooltip or control changes. Race Laps is the prescribed winning distance. See [lap-limited coverage](../Subsystems/Strategy/Fuel_Planner_Tab.md#lap-limited-finish-and-fuel-coverage) for the breakdown.

Fuel per Lap keeps its override tooltip. The [validation message](../Subsystems/Strategy/Fuel_Planner_Tab.md#fuel-per-lap-validation) gives the inclusive 50 L upper limit. The Save All confirmation identifies a skipped invalid fuel average.

## CopyProfileDialog.xaml
- L17: Profile you are copying from.
- L21: Choose whether to create a new profile or overwrite an existing one.
- L24: Create a new profile using the source settings.
- L27: Name for the new profile.
- L30: Overwrite the selected existing profile with the source settings.
- L34: Choose which existing profile to overwrite.
- L38: Confirm the copy action.
- L40: Close without copying.

## DashesTabView.xaml
- The plugin top-level tabs now run `OVERVIEW`, `STRATEGY`, `PROFILES`, `LAUNCH SYSTEM`, `BINDINGS`, `SETTINGS`. The Bindings tab uses expander groups for General / Dash Controls, Launch, Pit Commands, and Custom Messages.
- `Bindings` contains only the common dash bindings for `Acknowledge` (`LalaLaunch.MsgCx`), `Toggle Pit Screen Popup`, `Plugin Quick Reset` (`LalaLaunch.PrimaryDashMode`), `Toggle Strategy Dash Mode` (`LalaLaunch.StrategyDash.ModeToggle`), `Cycle Declutter Mode`, `Toggle Dark Mode`, plus `League Class Toggle` (existing plugin action `LalaLaunch.LeagueClass.ToggleEnabled`).
- `Toggle Strategy Dash Mode` tooltip says the binding toggles the Strategy Dash between Advanced and Simple and that current state is exported as `LalaLaunch.StrategyDash.AdvancedMode` (`true` = Advanced, `false` = Simple).
- League Class resolver precedence, fallback behavior, and cohort semantics are documented canonically in `Docs/Subsystems/Race_Awareness/League_Class_System.md` (tooltips should stay workflow-focused).
- `Acknowledge` tooltip says: "Acknowledge or dismiss plugin messages, prompts and alerts. This is the primary user response button used throughout Lala Race Assist."
- `Plugin Quick Reset` / `PrimaryDashMode` binding is a manual plugin recovery trigger (runtime re-arm/reset seam) while preserving the existing action name for compatibility.
- `Bindings -> Pit Commands` exposes the common fuel controls including existing action `LalaLaunch.Pit.FuelSetZero` as `Fuel 0`; advanced Pit Fuel Control source/mode actions remain available through normal SimHub Controls & Events / Dash Studio rather than extra common binding rows.
- `Settings -> Plugin Monitor` contains `Enable Monitor System`. `Settings -> Dashboards` contains auto screen selection, dark-mode controls, brightness, and Dash Visibility; v1.1 first-run defaults are auto screen selection on, Dark Mode Auto, and brightness 90%.
- `Bindings -> General / Dash Controls` contains the dark-mode action binding row; `Settings -> Dashboards` contains the Dark Mode selector, `Use Lovely True Dark`, and brightness setting.
- `Settings -> Fuel Strategy`: `Fuel Ready Confidence` sets the live-fuel readiness threshold (v1.1 first-run default 30%), `Pit-in Fuel Reserve` sets the stint reserve margin (default 10%), `Fuel Data Plan Mode` is a two-state toggle for Pit Fuel Control DATA (default OFF=`LIVE`, ON=`PLAN` for PUSH/SAVE memory/profile assumptions), and `DATA PLAN Push/Save Guard (%)` clamps DATA PLAN PUSH/SAVE burn around live stable NORM burn (default 10%).
- `Dash Visibility` keeps the visibility matrix but replaces the former broad `Pit Assists` row with independent `Pit Entry Assist`, `Pit Box Assist`, and `Pit Limiter` rows. `Show Automatic Pit Screen` remains a separate row, and the release-facing column headers remain `DRIVER`, `STRATEGY`, and `OVERLAY`.
- `Dash Visibility` header tooltips make the short labels explicit: `DRIVER = Lala Race Dash`, `STRATEGY = Lala Strategy Dash`, and `OVERLAY = overlay surfaces`.
- `Launch Mode`, `Event Marker`, and `Post-Launch Results Display Time` are split between Standing Start Assist settings and the Bindings tab after this reorganisation.

## GlobalSettingsView.xaml
- Fuel readiness help refers to the configured confidence threshold. The previous fixed 20% example did not follow the slider.
- Debug Options: `Enable Monitor Event CSV` writes changed non-normal MonitorSystem publications to `Logs/LalaPluginData/MonitorSystem_Events.csv` for troubleshooting only. It is off by default and depends on `Enable Monitor System`.
- Debug Options: Car Tracking Probe CSV shows a `PROBE CSV:` status pill (`OFF`, `READY`, `RECORDING`, `FAILED`) under the START/STOP/RESET row; START is enabled only in `READY`, STOP only in `RECORDING`, and RESET in `READY`/`RECORDING`/`FAILED`.

## LaunchPluginSettingsUI.xaml
- `Enable Monitor System` no longer appears in the Launch UI / Bindings section; the persisted setting is shown under Settings -> Plugin Monitor.

## FuelCalculatorView.xaml
- The existing stint breakdown labels indicative losses by completed player racing lap. It shows up to three and the remaining count. No separate tooltip or control was added.

Lap-limited output guidance for existing controls. **Add** accounts for residual fuel. The reserve applies at the finish and may split the last two stints. A validation message takes precedence over cleared stop metrics. No tooltip or binding changes.
- Main planner navigation: top-level `FUEL` tab is now `STRATEGY`, and preset management is opened from the `Presets...` button beside the `Race Preset` selector instead of a separate top-level `PRESETS` tab.
- L114: Inputs used to calculate the race strategy plan.
- Planning Mode LIVE/MANUAL is in-memory and owned by FuelCalcs. LIVE uses detected identity and gives current valid live race/tank values priority over preset fallbacks. MANUAL protects selected profile, track, and planner inputs from live telemetry; profile/track selection still loads saved values.
- LIVE shows read-only detected car/track/tank/track state/lap pace/leader delta. MANUAL shows editable profile/track, lap time, pace, and maximum fuel controls.
- Only effective `(live)` pace and delta suffixes and the effective live fuel helper turn green. Fallback and waiting text stay neutral. An invalid plan clears the stop estimate along with the count.
- A generic live average without a matching condition window shows neutral pending text. Formation, contingency laps or litres, pit lane loss and tyre time show up to two decimal places.
- LIVE Track Condition offers Auto/Dry/Wet; Auto follows valid tyre telemetry and shows waiting when unavailable, while Dry/Wet overrides survive session transitions until changed or Auto is selected. MANUAL offers only Dry/Wet and telemetry cannot alter its selection.
- Session loss/new identity invalidates live-owned lap/fuel values; valid profile seeds remain usable, otherwise those inputs become unavailable and block calculation.
- Planning Source radio is hidden; the internal source is mode-owned (Live Snapshot in LIVE, Profile in MANUAL).
- Fuel per Lap retains AVG/ECO/MAX selection across source transitions. LIVE uses Fuel Model stable Live authority when available and otherwise the corresponding condition-aware profile value; the source helper identifies the value actually used. Button availability and commands share that resolution.
- Legacy Live Session expander is hidden; the LIVE layout shows concise read-only status rows.
- L190: Confidence in the live fuel/pace data. Low confidence may use profile estimates.
- L195: Confidence builds with more clean laps; some fields stay locked until confident.
- L247: Choose which car profile to use for planning.
- L252: Select a car profile to plan a strategy for.
- L255: Choose the track and layout for planning.
- L260: Select the track and layout.
- L268: Select automatic, dry, or wet planning mode for this track.
- L270: Use automatic dry/wet detection.
- L272: Plan using dry track data.
- L274: Plan using wet track data and the independent pace and fuel multipliers.
- L276: Scale fuel burn for wet running (%). Higher = higher burn.
- L280: Apply the suggested wet factor from saved or live data.
- L293: Average lap time used for strategy (m:ss.fff).
- L296: Edit average lap time in m:ss.fff (used for strategy calculations).
- L307: Data source hint for the lap time estimate.
- L314: Live rolling average lap time.
- L321: Saved average lap time from profile (condition aware).
- L337: How many seconds slower your average lap time is compared to the race leader.
- L359: Adjust the pace delta to the leader (sec) used in MANUAL planning; LIVE shows read-only live pace.
- L382: User-facing label is Maximum Fuel (litres), editable only in MANUAL.
- L385: MANUAL edits maximum fuel; LIVE displays live capacity or preset fallback as read-only status.
- L414: Fuel burn per lap used for strategy (L/lap).
- L417: Fuel burn per lap (L/lap). Edit to override the suggested value.
- L452: Use the average fuel per lap saved in the selected profile.
- L453: Use the most fuel-efficient lap stored in the selected profile.
- L454: Use the highest recorded fuel per lap stored in the selected profile.
- L474: Use the live rolling average fuel per lap.
- L475: Use the most fuel-efficient lap observed in the current live session.
- L476: Use the highest valid fuel per lap observed in the current live session.
- L485: Live rolling average fuel per lap.
- L486: Most efficient lap recorded in this session.
- L487: Highest valid fuel per lap recorded in this session.
- L513: Select which preset is active for Preset race-basis ownership.
- L520: Reapply selected preset values.
- L526: Open the Preset Manager to create, rename, edit, or delete strategy presets.
- Race Basis appears only in MANUAL and offers Preset, Lap-Limited, and Time-Limited. LIVE uses current live race definition with preset fallback.
- L535: Lap-Limited owner: use the manual race laps slider.
- L537: Time-Limited owner: use the manual race minutes slider.
- The LIVE layout indicates when detected race length or tank capacity overrides a preset.
- L541: Total race distance in laps.
- L543: Total race duration in minutes.
- L546: Fuel to reserve for formation or pace laps (L).
- L551: Choose whether contingency is in laps or litres.
- L553: Add extra laps of fuel as a safety margin.
- L555: Add extra litres as a safety margin.
- L558: Number of extra laps of fuel to add.
- L560: Extra fuel to add as a safety margin (L).
- L569: Driver-selected mode for the PreRace on-grid info layer only. PreRace total fuel uses planner authority only when planner/live car, track, race basis, race length, and any manually forced wet/dry condition agree; otherwise it falls back to the live/session estimate. Manual modes only affect PreRace outputs and never change planner/live fuel behavior.
- L580: Estimated pit lane loss per stop. Auto selection uses: drive-through loss, then direct pit entry-to-exit time, then the default.
- L592: Additional stationary time if tyres are changed. Set to 0s for a drive-through-only stop.
- L606: Recompute calculated strategy outputs/stints from current selected inputs only; no profile reload, preset reapply, or owner/source reset.
- L612: Save the current Race and PreRace mode parameters to the selected car/track profile (PreRace mode persistence is independent from planner calculations).
- L697: Fuel to save per lap (L/lap) for the simulator.
- L702: Estimated time lost per lap when saving fuel (m:ss.fff).
- LIVE and MANUAL use one shared Strategy page with separate two-column input cards; calculated outputs and Fuel Save vs. Time Loss are single shared panels.
- Panel labels use `CAR & TRACK`, `LIVE RACE STRATEGY`, and `MANUAL RACE STRATEGY`. The tyre time slider is labelled `Tyre Time (s)` with `Tyres Expected` alongside it.
- Fuel-per-lap helper text identifies the active source as Profile or Live session.

## LaunchAnalysisControl.xaml
- L27: Select a launch trace file to review in this tab.
- L33: Pick a trace file captured from a launch session.
- L37: Reloads the list of files from the path specified in Standing Start Settings.
- L41: Temporarily browse a different folder for launch trace files.
- L46: WARNING: Permanently deletes the selected trace file from your disk.
- L55: Auto-generated summary for the selected trace file.
- L60: Raw telemetry samples for the selected trace file.
- L78: Pick telemetry channels to plot below.
- L89: Select the first telemetry channel to plot.
- L94: Pick the telemetry channel for Plot 1.
- L99: Select the second telemetry channel to plot.
- L104: Pick the telemetry channel for Plot 2.
- L114: When checked, scales each graph's Y-axis from its own min to max value (or 0-Max for RPM), making it easier to see the shape of the data. Uncheck to see the true values.
- L154: Zoom the time window (sec) shown in the graphs.


## GlobalSettingsView.xaml
- `Enable debugging mode` is the master operational kill switch for debug capture/logging systems; turning it off hides Debug Options and stops/flushes runtime debug CSV/rolling capture state without clearing child preferences.
- Debug Options is organized into sections: General logging, Property Snapshot, CarSA diagnostics, Car Tracking Probe CSV, Shift Assist diagnostics, and Debug Actions.
- General logging: `Enable Debug Logging` controls extra/detail SimHub logs only while master debugging mode is enabled; `Enable Monitor Event CSV` remains the default-off MonitorSystem file writer control and depends on `Enable Monitor System`. The old visible `PitExit Verbose Logging` toggle is removed and PitExit math-audit/detail logs now use this gate.
- When rolling capture stops on a limit or failure, Settings shows amber STOPPED and recovery guidance until a successful reset or restart. [Limits and recovery](Property_Snapshot_Debug_Workflow.md#rolling-limits-and-recovery)
- Property Snapshot: all child controls (group selection, changed-vs-previous, rolling combined CSV, rolling mode/frequency/buttons/status, and helper text) are hidden until `Enable Property Snapshot` is checked. Rolling controls/status are visible only when `Write rolling combined CSV` is enabled. `Frequency Hz` appears only in `FREQUENCY` mode and is normalized to the 1–2 Hz runtime cap.
- CarSA diagnostics: `CarSA Debug CSV` enables the debug CSV writer while master debugging mode is on. Cadence options are `Tick`, `MiniSector`, and `Event changes only`; `Tick mode max Hz` appears only for `Tick`. `Write CarSA events CSV` keeps the separate events CSV behavior for event-change cadence diagnostics.
- Car Tracking Probe CSV: child controls (`Probe A/B CarIdx`, frequency, START/STOP/RESET, and explanatory text) are visible only when `Enable Car Tracking Probe` is checked; runtime capture still requires master debugging mode and START.
- Shift Assist diagnostics: `Shift Assist Debug Max Hz` is visible only when `Shift Assist Debug CSV` is checked; CSV writing is also master-gated. `Mute Shift Assist sound in replay` remains a normal Shift Assist debug preference.

## LaunchPluginSettingsUI.xaml
- L26: Save the current launch settings to this profile.
- L31: Resets the view to the 'Default Settings' profile.
- L34: Set your ideal engine speed for the moment the clutch bites.
- L36: Allowed deviation (±RPM) from the target launch RPM before it is flagged.
- L37: Set your ideal throttle for the moment the clutch bites.
- L39: Allowed deviation (±%) from the target launch throttle before it is flagged.
- L40: Set this to match your wheel setting for bite point.
- L42: Allowed deviation (±%) around the bite point target.
- L43: If the engine RPM drops below this percentage of the initial Launch RPM, the run will be flagged as 'Bogged'.
- L44: Sets the sensitivity for detecting game-assisted anti-stall. % is delta between paddle and in game clutch.
- Standing Start Settings content appears inside the Standing Start Assist tab under a collapsed `Standing Start Settings` expander; action bindings remain in the Bindings tab.
- LAUNCH UI section hosts `Post-Launch Results Display Time`; the existing `LalaLaunch.LaunchMode` action is shown in Bindings -> Launch as `Toggle Launch Mode`.
- L26-L27 of the moved block: `Launch Mode` manually primes/aborts launch mode for testing and non-standing-start sessions.
- L32-L37 of the moved block: `Post-Launch Results Display Time` controls how long the results screen stays visible after a launch.
- L51: Location for the one-line launch summary CSV. Leave blank to use the default path shown.
- L66: Enable or disable writing the one-line summary of each launch.
- L70: Custom path for the summary CSV. Leave blank to use the default path.
- L73: Browse for a summary CSV location.
- L76: Location for detailed launch trace files used by the Standing Start Assist tab in the top-level navigation. Leave blank to use the default path shown.
- L91: Enable or disable creating detailed trace files for the 'LAUNCH ANALYSIS' tab in the top-level navigation.
- L95: Custom path for launch trace files. Leave blank to use the default path.
- L98: Browse for a launch trace folder.

## PresetsManagerView.xaml
- L34: Manage reusable race strategy presets.
- L42: Create a new preset with default values.
- L48: Delete the selected preset from disk.
- L55: Select a preset to edit.
- L112: Name shown in the preset list.
- L137: Choose whether the race is limited by laps or time.
- L143: Plan for a fixed number of laps.
- L149: Plan for a fixed race duration (minutes).
- L156: Total race duration in minutes.
- L176: Total race distance in laps.
- L199: Preset PreRace mode for on-grid outputs only. Persists with the preset and does not alter planner calculations.
- L206: Additional stop time when changing tyres (sec).
- L212: Limit usable tank size for the preset (L).
- L218: Choose whether contingency is in laps or litres.
- L222: Add extra laps of fuel as a safety margin.
- L226: Add extra litres as a safety margin.
- L233: Number of extra laps of fuel to add.
- L250: Extra fuel to add as a safety margin (L).
- L276: Enter a preset name: use for Save Current or Rename
- L283: Save current Strategy tab settings into a new preset name.
- L289: Rename the selected preset using the name box.
- L301: Revert edits to the last saved preset values.
- L303: Save edits to the selected preset.
- The `Stint Plan` combo now reuses the same standard ComboBox interaction pattern as the main Strategy tab while keeping the selected value readable against the plugin’s dark theme.

## ProfilesManagerView.xaml
- L22: Manage car profiles stored on disk.
- L25: Create a new empty car profile.
- L27: Copy the selected profile into another profile.
- L29: Delete the selected profile from disk.
- L32: Select the car profile to edit.
- L38: Edit settings for the selected car profile.
- L42: Rename the selected profile.
- L46: Instantly copies these settings to the active car for this session.
- L48: Saves all profiles to the JSON file.
- L52: `CAR` tab header replaces the old `DASH` tab.
- Refuel Rate field · “Set the normal baseline refuel rate (L/s). NEC regulations apply the NEC factor to this baseline only when selected.”
- Locked · “Lock to prevent live refuel learning from overwriting this value.” The existing wording also applies to qualifying replay service. The first-fill exception covers a missing or unusable baseline. See [fuel calibration](../Features/Fuel_Guidance.md#learn-validate-and-lock).
- L77: Base tank capacity for this car. Use Learn from Live to pull from live max fuel.
- L86: Base tank size (L). Leave blank to use the default.
- L91: Capture the current live max fuel as the base tank size.
- L97: How long the rejoin warning remains visible after returning to the track (in seconds).
- L107: The minimum speed (in km/h) above which the rejoin warning automatically clears.
- L117: Yaw rate (degrees per second) above which a spin event is detected and triggers rejoin assist.
- L127: How many seconds behind an approaching car must be projected to trigger the overtake alert.
- L137: Target deceleration for pit entry braking assist (m/s²).
- L147: Distance before the pit entry trigger point to start the braking assist.
- L162: `LAUNCH` tab header for per-profile launch controls.
- L166: The target engine RPM to hold during launch control activation.
- L176: Allowed deviation (±RPM) from the target launch RPM before the system flags it as out of range.
- L186: Throttle percentage to apply when holding the launch RPM target.
- L196: Accepted throttle percentage deviation from target before launch control gives a warning.
- L206: Clutch engagement percentage considered the ideal bite point for launch.
- L216: Allowed deviation (±%) around the target bite point during launch setup.
- L226: Launch performance reduction factor to simulate clutch bog or wheel slip.
- L236: Throttle or clutch percentage threshold below which an anti-stall warning is triggered.
- L775: `TRACKS` tab header now hosts track-scoped planning controls and track data editors.
- L784: Tracks with saved data for this profile.
- L788: Delete the selected track data from this profile.
- L791: Select a track to edit its saved data.
- L797: `Track Planning` group contains track-scoped planner values stored on the selected track record.
- L799: Track-scoped contingency amount added to fuel plans.
- L801: Track-scoped contingency mode: laps when checked, litres when unchecked.
- L811: How many seconds slower your average race pace is compared to your personal best lap (e.g., 1.2).
- L817: Track-scoped pace delta used for planning (sec).
- L826: Edit saved data for the selected track.
- L833: Pit lane loss and pit entry/exit markers for this track.
- L1028: Best dry lap time is telemetry-owned from validated laps (read-only).
- L1183: Best wet lap time is telemetry-owned from validated laps (read-only).
- Profiles and Strategy show Wet Fuel Multiplier (%) and Wet Pace Multiplier (%). The pace tooltip reads “Estimates wet lap time from dry lap time when no matching wet pace is available. 115% makes the estimated lap 15% slower. Does not affect fuel consumption.”
- The remainder of the `TRACKS` tab continues to expose the existing pit-loss, marker, dry-condition, wet-condition, and delta editors; contingency/mode and race pace delta now persist per track in the top planning block, while `Wet Fuel Multiplier` now sits in the `Wet vs Dry Avg Deltas` section near the wet-condition context.
- `ProfilesManagerView.xaml` CAR tab tyre timing controls now include:
  - `Tyre Change Time (s)` slider tooltip describing manual car-level tyre service timing,
  - adjacent `Locked` checkbox tooltip mirroring refuel-lock semantics (prevents live tyre-time learning overwrite while locked).

## Shift Assist controls
- `ProfilesManagerView.xaml` L251: `SHIFT` tab header for per-profile shift controls.
- `ProfilesManagerView.xaml` L257: `Enable Shift Assist` toggle exists without a tooltip string.
- `ProfilesManagerView.xaml` L274-L280: `Shift Light` toggle and duration tooltip clarify canonical `ShiftAssist.ShiftLight` latch/export semantics.
- `ProfilesManagerView.xaml` L320-L356: `Shift Light Mode` label/selector tooltip says audio is controlled separately by Shift Sound / Urgent sound.
- `ProfilesManagerView.xaml` L373: `Shift Sound` toggle exists without a tooltip string.
- `ProfilesManagerView.xaml` L394: `Test Sound` button exists without a tooltip string.
- `ProfilesManagerView.xaml` L395-L411: `Beep volume` label/slider tooltip says it controls primary beep volume and urgent beep derives at 50% of this value.
- `ProfilesManagerView.xaml` L411-L417: `Urgent sound` tooltip says it plays a delayed secondary shift beep at 50% of the main beep volume.
- `ProfilesManagerView.xaml` L522: `Learning mode` tooltip explains shift-point data mining and learning-overlay visibility.
- `ProfilesManagerView.xaml` L751-L768: custom WAV controls include the existing path/browse affordance while some adjacent labels remain tooltip-free.
- `GlobalSettingsView.xaml` is now the top-level `SETTINGS` tab, with visible main-tab order `OVERVIEW`, `STRATEGY`, `PROFILES`, `LAUNCH SYSTEM`, `BINDINGS`, `SETTINGS`.
- `GlobalSettingsView.xaml` now surfaces settings-only expanders in order: Plugin Monitor, Dashboards, League Classes, Fuel Strategy, Friends List, then Debug.
- `GlobalSettingsView.xaml` no longer contains the duplicated per-profile `USER VARIABLES` block; the Settings tab now begins with the Friends List tools/import flow.
- `GlobalSettingsView.xaml` DEBUG section hosts the master debug toggle and sectioned Debug Options (`General logging`, `Property Snapshot`, `CarSA diagnostics`, `Car Tracking Probe CSV`, `Shift Assist diagnostics`, `Debug Actions`); Standing Start Settings lives in the Standing Start Assist tab; Debug remains settings-only.
- `GlobalSettingsView.xaml` shows the warning text `Debug mode is for troubleshooting only. Leave this off unless asked to enable it.` directly below `Enable debugging mode`.
- `GlobalSettingsView.xaml` `Enable Debug Logging` tooltip says it enables extra troubleshooting/detail logs only while master debugging mode is also enabled.
- `GlobalSettingsView.xaml` Property Snapshot rolling frequency tooltip documents the runtime 1–2 Hz cap and normalizes higher entries; all Property Snapshot children are hidden unless `Enable Property Snapshot` is enabled, rolling controls are hidden unless `Write rolling combined CSV` is enabled, and frequency is hidden unless `FREQUENCY` mode is selected. Debug Options includes parent-hidden `Enable Car Tracking Probe`, Probe A/B `CarIdx` inputs, `Frequency Hz`, `START`, `STOP`, `RESET CSV`, and a `PROBE CSV:` status pill (`OFF`, `READY`, `RECORDING`, `FAILED`) for a diagnostics-only CSV writer. The removed OffTrack Debug CSV controls are no longer documented. The Car Tracking Probe frequency tooltip documents the 1–20 Hz range.
- `GlobalSettingsView.xaml` no longer exposes `PitExit Verbose Logging`; PitExit math-audit/detail logs are controlled by master debugging mode plus `Enable Debug Logging`.
- `GlobalSettingsView.xaml` `Pit.Box: include optional repairs in service countdown` toggle is default-on for new installs and its tooltip says optional repair time is included in Pit.Box target/remaining and shared total-stop-loss prediction when enabled; mandatory repairs remain included by default when valid while boxed.
- `DashesTabView.xaml` now includes a collapsed `Pit Commands` expander in the Bindings tab with:
  - built-in pit-action binding rows (`Pit Clear All`, `Clear Tyres`, `Toggle Fuel`, `Fuel +/-1`, `Fuel +/-10`, `Fuel MAX`, `Toggle Tyres`, `Toggle Fast Repair`, `Toggle Auto Fuel`, `Toggle Tear-off`),
  - the obsolete direct-transport note has been removed from the Pit Commands binding UI,
  - no `Pit command transport` combo/tooltip is exposed; pit/custom commands use fixed plugin-owned direct window-message transport.
- `DashesTabView.xaml` now includes a collapsed `Custom Messages` expander in the Bindings tab with 10 rows; each row has a `Label` textbox tooltip (friendly feedback name), `Message` textbox tooltip (message text to send), and a binding row for `LalaLaunch.CustomMessage01..10`.
- `GlobalSettingsView.xaml` `Mute Shift Assist sound in replay` tooltip says replay sessions suppress only Shift Assist audio while lights, learning, and other Shift Assist logic continue normally.
- `GlobalSettingsView.xaml` `Shift Assist Debug CSV` tooltip explains per-tick diagnostic CSV logging.
- `GlobalSettingsView.xaml` `Shift Assist Debug Max Hz` textbox tooltip documents valid range (1..60 Hz).
- `GlobalSettingsView.xaml` `Enable Property Snapshot` toggle writes one CSV snapshot per Event Marker press (when debug mode is enabled), with group checkboxes, optional changed-vs-previous column, and optional rolling combined CSV output hidden until the toggle is on.
- Property Snapshot offers MANUAL, FREQUENCY (1–2 Hz) and PER LAP. The bordered pill shows OFF in grey, READY in blue, RECORDING in green or a local STOPPED warning in amber. ARCHIVE & RESET moves both current files to timestamped siblings.
- START requires READY (including the local STOPPED warning). STOP requires RECORDING. ARCHIVE & RESET is available in both states.

## OverviewTabView.xaml
- Top-level `OVERVIEW` tab is now the plugin landing/front-door page before `STRATEGY`.
- Header displays plugin name, installed version string, tagline, and a reserved logo placeholder area.
- `Quick Links` section includes buttons for Quick Start, User Guide, GitHub repo, Releases, and Report Issue.
- `Status` section shows lightweight runtime state (game, plugin, profiles, track markers, current car/track) without deep subsystem wiring.
- `Status` section `Restart Plugin` button wiring now triggers the same manual recovery runtime reset seam used by the `PrimaryDashMode` action (button remains a bounded recovery trigger, not a full profile/settings reset).
- `Updates` section shows installed version, latest release tag, status (`Up to date`/`Update available`/`Unable to check`), and `Check Now`/`Open Releases` actions.
- `Dashboard / Overlay Packages` section shows six package cards with `Installed` local SimHub metadata, `Bundled` embedded-DLL versions, and `Available` versions from the validated raw GitHub root manifest. Status can be `NOT CHECKED`, `CHECKING`, `CHECK UNAVAILABLE`, `NOT INSTALLED`, `UNKNOWN`, `UP TO DATE`, `UPDATE AVAILABLE`, `UPDATE REQUIRED`, or `NEWER THAN AVAILABLE`. Compatibility uses the loaded plugin assembly family/version, and is evaluated before `UP TO DATE`; colors remain grey, amber, green, orange, red, and blue-grey as appropriate.
- The remote manifest contributes versions and compatibility metadata only; local scan paths always come from the embedded manifest. A bounded asynchronous check starts when Overview opens. Failure leaves installed and bundled values visible and never reports `UP TO DATE`. No automatic package download/install occurs.
- `Check Now` refreshes the cached installed dashboard scan, queues a fresh GitHub manifest request behind any active request (coalescing repeated clicks), and retains the existing plugin release check. Request registration and result publication are serialized by a generation counter, so a refresh at completion either triggers the queued fetch or starts a new request after completion. Prior remote data is cleared during the refresh, and the recurring Overview status timer composes the current embedded/local and GitHub statuses without performing network access.
- `Help / Notes` section contains concise driver reminders for touch vs bindings, Next/Previous screen behavior, Primary Dash Mode manual-recovery usage, and optional `TractionLoss` export setup.


### Strategy tyre intent separation (May 2026)
- Strategy tab: `TYRES EXPECTED` toggle tooltip explains planner intent gate (ON includes tyre service, OFF uses 0s).
- Strategy tab: `TYRE TIME (s)` slider tooltip explains profile-seeded/manual what-if timing ownership.
- Preset Manager: `Tyres Expected` tooltip explains preset intent-only ownership and that tyre seconds are no longer preset-owned.

## Pit service regulations UI
- FuelCalculatorView.xaml: Pit Service Regulations combo chooses the manual service model for Strategy stop timing: Default = fuel then tyres; IMSA = fuel and tyres together; NEC = fuel and tyres together with the car-profile NEC refuel-rate factor. No automatic series/track/session/preset-name detection is performed.
- PresetsManagerView.xaml: Pit Service Regulations persists the same strategy assumption into RacePreset JSON; missing/legacy values default to Default sequential.
- ProfilesManagerView.xaml: Pit Stop / Pit Assist group contains Base Tank, Refuel Rate, NEC Refuel Rate Factor (%), Tyre Change Time, Pit Entry Decel, and Pit Entry Buffer. Base Tank uses a constrained textbox with Learn from Live beside it; Refuel Rate displays to two decimals; Refuel Rate, NEC factor, and Tyre Change Time use aligned narrow numeric textboxes; Pit Entry Decel/Buffer are full-width bottom sliders. Refuel Rate remains the normal baseline; NEC factor is clamped to 20–120% and only applies to NEC regulation calculations. Pit Entry controls remain Pit Entry Assist-owned even though they are visually grouped near pit service fields.

### Strategy LIVE/MANUAL redesign (2026-12-14)

The shared Stint Breakdown shows predicted race burn, finish fuel split, elapsed crossings and conditional stops in timed mode. The after-zero field is driving time. The scroll area allows up to 96 pixels. Existing controls and tooltip bindings are unchanged.
- LIVE status banner shows current detected identity, session type, and direct session time remaining; unavailable values are shown as waiting/placeholder information. The clock display is not projected. MANUAL retains its blue mode banner.
- LIVE and MANUAL share the action row above Calculated Strategy. Refresh Calcs and Save All to Profile retain their tooltips and the modified indicator.
- The [stint summary](../Subsystems/Strategy/Fuel_Planner_Tab.md#reading-calculated-strategy) stays above the scrollable rows. Stop counts and conditional wording are inline text with no additional tooltip.
- The bottom expander compares Standard and Saving. Trial inputs apply throughout the race. Break-even assumes fixed laps and stops. Only expansion state survives normal shutdown.
- Race Basis is hidden in LIVE. MANUAL exposes exactly Preset, Lap-Limited, and Time-Limited with conditional race controls.
- The Strategy page and Preset Manager display Stint Plan; the bound SelectedPreRaceMode and persisted PreRaceMode field are unchanged.
- LIVE lap pace falls back to the matching profile value until the existing three-sample planner pace gate is met. The live fuel choice retains AVG/ECO/MAX independently of its current live/profile source, and helper text reflects the resolved calculation input.
- Preset Manager Stint Plan edits the selected working copy. A valid canonical PreRaceMode takes precedence over legacy aliases in memory; loading does not rewrite user preset JSON. The embedded Sprint 20m default uses No Stop.
