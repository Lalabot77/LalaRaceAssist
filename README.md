# Lala Race Assist Plugin

[Strategy 020F review](Docs/Subsystems/Strategy/Service_Display.md#020f-approach-and-consumer-checks) · Offline guidance candidate. The matching dashboard is a separate review copy.

**Racing DEV evaluation** · [Four offline Race Plan examples](Docs/Features/Race_Engineer_Guide.md#racing-dev-examples) and [connected verification notes](Docs/Internal/Racing_DEV_030C.md) apply to this development branch. Production acceptance remains open.

[Manual pit fuel bindings](Docs/Features/Pit_Assist.md#one-way-max) distinguish the new one-way MAX request from the existing MAX / ZERO toggle. Live acceptance is pending.

The [pit fuel guidance candidate](Docs/Features/Fuel_Guidance.md#fuel-during-a-stop) separates requested fuel from measured delivery. The [display contract](Docs/Subsystems/Strategy/Service_Display.md) adds capacity warnings and a selected fuel margin. Existing dashboard packages still use their original bindings.

[Calibrate fuel in practice](Docs/Features/Fuel_Guidance.md#learn-validate-and-lock). Validate and lock consumption for each track condition and refuel rate for the car. The lock leaves measured fuel added available to Pit Debrief and Session Summary. A qualifying replay fill can update an unlocked rate. Include the grid and green flag when repeating a race in replay so [Pit Debrief](Docs/Features/Pit_Assist.md#completed-stop-debrief) can start the next race at visit 1.

Lala Race Assist is a SimHub plugin for iRacing that provides driver dashboards, strategy planning, race-awareness context, pit assistance, rejoin support, Standing Start Assist review, Shift Assist cueing, and profile-backed persistence. The plugin owns the learning, calculations, settings, actions, exports, and saved data; dashboards are presentation and control surfaces for those plugin-owned contracts.

[Race Engineer team guide](Docs/Features/Race_Engineer_Guide.md) · [Printable PDF](Docs/Features/Race_Engineer_Guide.pdf) — set up the plugin and dashboard, confirm spectator estimates and hand over a shift.

[Plan a lap-limited race](Docs/Features/Strategy_System.md#reading-a-lap-limited-plan) using the winner's distance. Your required stops and expected laps down stay visible while you scroll through the stints.

If Strategy clears the plan while you edit fuel consumption, [complete the Fuel per Lap entry](Docs/Features/Strategy_System.md#correcting-fuel-per-lap) to recalculate immediately.

## Product surfaces

- **Driver Dash** — tactical in-car support for immediate driving decisions.
- **Strategy Dash** — race-management and planning support for stints, fuel, pit windows, and race context.
- **Plugin UI** — setup, profiles, planning, bindings, settings, and review/debrief workflows.
- **Overlays** — temporary supporting surfaces for alerts, messages, comparisons, and focused tasks.

## Core systems

- **Strategy**
- **Profiles**
- **Pit System**
- **Traffic Awareness**
- **Race Awareness**
- **Shift Assist**
- **Standing Start Assist**
- **Rejoin Assist**
- **Dashboard Management**
- **Monitor System**
- **Driver Tagging**
- **Developer Tools** · [Property Snapshot limits and recovery](Docs/Internal/Property_Snapshot_Debug_Workflow.md#rolling-limits-and-recovery)

## Install summary

1. Copy `LaunchPlugin.dll` into the SimHub plugin folder.
2. Start or restart SimHub and confirm the plugin loads.
3. Import the matching dashboard package.
4. Open the plugin UI, check Monitor System status, choose or create Profiles, create a Strategy, and bind core controls.

For timed races, [read the finish and fuel forecast](Docs/Features/Strategy_System.md#reading-a-timed-plan) to distinguish racing laps, extra coverage and your selected reserve. The breakdown also shows expected laps down and when the first three losses are likely to last through the finish.

`RSC.iRacingExtraProperties.dll` is no longer required for current v1.1 plugin-owned runtime, pit command, or custom command workflows. Users upgrading older installs may still have legacy dashboards or button bindings that reference the old plugin, so review those during upgrade.

See [Quick Start](Docs/Quick_Start.md) for the install-first setup path.

## Documentation

- [Project Index](Docs/Project_Index.md) — canonical documentation map.
- [Quick Start](Docs/Quick_Start.md) — installation and first smoke test.
- [User Guide](Docs/User_Guide.md) — product surfaces, core systems, and driver mental model.
- [Product surfaces](Docs/Product/README.md) — Driver Dash, Strategy Dash, Plugin UI, and Overlays.
- [Core systems](Docs/Systems/README.md) — outside-in product architecture.
- [Feature docs](Docs/Features/README.md) — user-facing feature pages.
- [Subsystem docs](Docs/Subsystems/README.md) — technical/canonical implementation ownership.

## Support and community

Use the project issue tracker or community/support channel for installation problems, dashboard/package mismatches, reproducible bugs, and documentation gaps. Include plugin version, SimHub version, iRacing session type, dashboard package version, and relevant logs where possible.

## Licence

See [LICENSE](LICENSE).
