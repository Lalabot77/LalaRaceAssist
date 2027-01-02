# Quick Start

**020F review** · Compare the request with tank space before service. [Reading the fuel figures](Features/Fuel_Guidance.md) explains when a margin can be used.

**Racing DEV** · At Go to Grid, check the detected car, track and profile in **Strategy → LIVE**. Fresh fuel use and pace need driving evidence. A simulator playback flag can be present in the menu. [Connected checks](Internal/Racing_DEV_030C.md#connected-checks).

**Racing DEV only** · Open **Lala Plugin → Race Engineer → Race Plan → Examples → Open Copy** to try an [offline schedule](Features/Race_Engineer_Guide.md#racing-dev-examples). Exit Example returns to your workspace.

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

For a one-way MAX button, look for `LalaLaunch.Pit.FuelControl.SetMax` in SimHub Controls & Events. If unavailable, leave the button unbound. The older `Pit.FuelSetMax` alternates with ZERO. [Check the conditions](Features/Pit_Assist.md#one-way-max).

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

Before service, compare the request with available space. During service, use the measured tank and crew confirmation. [WILL ADD](Features/Fuel_Guidance.md#fuel-during-a-stop) can still include fuel already delivered.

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

When repeating a race in Racing DEV, include the grid and start so [Pit Debrief](Features/Pit_Assist.md#completed-stop-debrief) can recognise the restart.

Leave debugging off for normal use. For support captures, review [Property Snapshot limits and recovery](Internal/Property_Snapshot_Debug_Workflow.md#rolling-limits-and-recovery).

- [User Guide](User_Guide.md)
- [Product surfaces](Product/README.md)
- [Core systems](Systems/README.md)
- [Feature docs](Features/README.md)
- [Technical subsystem map](Subsystems/README.md)
