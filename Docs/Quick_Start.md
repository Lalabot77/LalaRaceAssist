# Quick Start

Race Engineer 004O candidate · [Check the latest save and the outstanding counts](Features/Race_Engineer_Guide.md#check-the-save-outcome). Review any refused or failed saves before choosing **ACKNOWLEDGE**. [Held history](Features/Race_Engineer_Guide.md#when-history-is-held) still allows valid live monitoring. Recheck fuel and reserve after any interruption. Joining mid-race offers [a monitor-only preview](Features/Race_Engineer_Guide.md#joining-a-race-in-progress) when eligible. Protected recording still requires separate authority. On a history fault or **Unsaved**, stop edits and [preserve event history and independent evidence separately](Features/Race_Engineer_Guide.md#3--application-or-storage-failure). Operational recovery remains disabled.

**Engineer 005B candidate** · [Tap the centre value](Features/Race_Engineer_Guide.md#confirm-fuel-by-touch) on Screen 10. Set burn first if both values are unknown. Grey means confirmation is unavailable. Verify the source and press CONFIRM FUEL only for a genuine report. RETURN and WIDGETS keep the edits. Check the reserve after reconnecting.

**After an absence** · Keep Follow detached. Verify the current driver, fuel and open work with the team. [Race Plan recovery](Features/Race_Engineer_Guide.md#after-an-absence) is an offline candidate with live Apply disabled.

On [003C](Reviews/2026-12-23_Race_Engineer_003C/README.md), use WIDGETS to choose a strip and Class Leader → TRACK to inspect physical traffic. RETURN on Adjust goes to Next Pit Stop.

On the [003B review dashboard](Reviews/2026-12-22_Race_Engineer_003/003B/README.md), tap Track / Air Temps for Weather or Track Conditions for Track Map. RETURN brings you home. Dashes mean unavailable.

On the 002B candidate, wait for fresh fuel guidance after entering or leaving pit lane.

In Race Engineer, use current class rivals for order and the traffic strip for physical proximity. Wait for a new class comparison after rank loss. A zero sector difference in the driver reference requires a valid comparison.

In Race Engineer, wait for a fresh update after tracking resumes. Treat missing durations as unobserved. To use Follow, start tracking before green and keep it on through the pit stop. Reopen the fuel editor after changing roles or losing coverage. OUR CAR on the leader line has no comparison gap.

This install-first path gets Lala Race Assist running, verifies the plugin and dashboards, and points you to the v1.1 documentation structure.

## 1. Install the plugin

1. Close SimHub.
2. Copy `LaunchPlugin.dll` into the SimHub plugin folder.
3. Start SimHub.

`LaunchPlugin.dll` is required. `RSC.iRacingExtraProperties.dll` is no longer required for active v1.1 runtime, pit command, custom command, or current plugin-owned paths. Old dashboards or user-local legacy experiments may still contain old references, but the v1.1 plugin workflow should not require installing it.

## 2. Confirm the plugin loads

Confirm Lala Race Assist appears in the SimHub plugin list, then open the plugin UI and confirm the main areas are available. Public documentation uses **Standing Start Assist** and **Driver Tagging**; internal contracts may still use launch/friend names where those are existing code, action, export, setting, or schema names.

## 3. Import dashboards

1. Import the matching Lala Race Assist dashboard package.
2. Confirm the Driver Dash and Strategy Dash are available in SimHub.
3. Use the dashboard package that matches the plugin release whenever possible.

For a team shift, pair **Lala-Race Engineer** with the same development build. [Open the plugin and dashboard](Features/Race_Engineer_Guide.md#open-both-displays), verify the team car and use the [pre-race rehearsal sheet](Features/Race_Engineer_Guide.md#pre-race-rehearsal).

Dashboards present plugin-owned outputs. They do not own strategy math, fuel learning, pit timing, race-awareness selection, Shift Assist learning, Standing Start Assist recording, or persistence.

## 4. Bind core controls

Bind the controls you expect to use while driving, including dashboard controls, pit commands, Strategy controls, Standing Start Assist controls, Shift Assist controls, and message acknowledgement.

For current installs, use the plugin-owned pit/custom command actions documented in the Bindings UI and Pit System docs. Older `iRacingExtraProperties` pit/custom command actions should not be used for the v1.1 plugin-owned workflow. If you are upgrading existing dashboards, Stream Deck pages, button boxes, or wheel bindings, review them for old action IDs before assuming the new plugin flow is in control.

Public docs may say Standing Start Assist, but existing SimHub action names remain unchanged unless a future task explicitly approves a contract change.

## 5. Check Monitor System

Open Monitor System status in the plugin or dashboard and confirm it is not reporting a fault. If Monitor System reports unreliable data, fix that before trusting race guidance.

See [Monitor System](Systems/Monitor_System.md).

## 6. Choose or create Profiles

Run clean laps and a steady pit fill in practice. [Validate and lock](Features/Fuel_Guidance.md#learn-validate-and-lock) fuel use for each track condition and refuel rate for the car before relying on them in a race. Keep the rate locked when checking actual litres after a stop. For replay practice, start before green and drive into the lane without seeking through service.

Profiles store car, track, sound, pit, Shift Assist, and related persisted data. Personal-best/reference data is stored data inside Profiles, not a separate subsystem title.

See [Profiles](Systems/Profiles.md) and [Profiles System](Features/Profiles_System.md).

## 7. Create Strategy

In MANUAL, enter a complete Fuel per Lap value above 0 and up to 50 L/lap. If the plan clears while you type, finish the number to see the new result.

Check the condition and both source labels. Under Wet, set pace and fuel separately. Pace starts at 115% of dry lap time when no wet time is saved. Use Save All to Profile to keep the settings for this track.

Set the race format, fuel, reserve and pit service assumptions in Strategy. Check your lap and stop counts at the top of **Stint Breakdown**, then scroll through the service rows below.

For a timed race, check the [predicted laps, finish fuel and any conditional stop](Features/Strategy_System.md#reading-a-timed-plan) before setting the starting load. For a [lap-limited race](Features/Strategy_System.md#reading-a-lap-limited-plan), enter the winning distance. Both formats already account for expected laps down. Do not subtract those laps from your fuel plan.

See [Strategy](Systems/Strategy.md), [Strategy System](Features/Strategy_System.md), and [Fuel Guidance](Features/Fuel_Guidance.md).

## 8. First smoke test

Before racing, run a short session and confirm:

- Driver Dash opens and updates.
- Strategy Dash shows sensible race/fuel context.
- Monitor System is healthy or clearly explains missing data.
- Profiles load the expected car/track data.
- Pit System widgets fail closed when no pit data is available.
- Traffic Awareness and Race Awareness populate only when session data supports them.
- Shift Assist, Rejoin Assist, Standing Start Assist, and Driver Tagging are configured only where you intend to use them.

## 9. Next reading

Leave debugging off for normal use. For support captures, review [Property Snapshot limits and recovery](Internal/Property_Snapshot_Debug_Workflow.md#rolling-limits-and-recovery).

- [User Guide](User_Guide.md)
- [Product surfaces](Product/README.md)
- [Core systems](Systems/README.md)
- [Feature docs](Features/README.md)
- [Technical subsystem map](Subsystems/README.md)
