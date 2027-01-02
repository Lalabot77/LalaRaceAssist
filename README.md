# Lala Race Assist Plugin

Race Engineer 004O candidate · [Check the latest save and the outstanding counts](Docs/Features/Race_Engineer_Guide.md#check-the-save-outcome). Review any refused or failed saves before choosing **ACKNOWLEDGE**. [Held history](Docs/Features/Race_Engineer_Guide.md#when-history-is-held) still allows valid live monitoring. Recheck fuel and reserve after any interruption. Joining mid-race offers [a monitor-only preview](Docs/Features/Race_Engineer_Guide.md#joining-a-race-in-progress) when eligible. Protected recording still requires separate authority. On a history fault or **Unsaved**, stop edits and [preserve event history and independent evidence separately](Docs/Features/Race_Engineer_Guide.md#3--application-or-storage-failure). Operational recovery remains disabled.

[ENGINEER 005B · Fuel confirmation](Docs/Reviews/2026-12-28_Race_Engineer_005B/README.md) · [Operator steps](Docs/Features/Race_Engineer_Guide.md#confirm-fuel-by-touch). Match the DLL and tablet. Edits affect estimates immediately. Confirm reports separately. Offline draft #1030 on HOLD.

[Race Plan recovery candidate](Docs/Reviews/2026-12-26_Race_Engineer_004/README.md) · Offline verification only. Keep the schedule detached after missing coverage. [004A checkpoint and confirmation checks](Docs/Reviews/2026-12-26_Race_Engineer_004/004A.md) passed offline. Operational recovery requires CORE 026.

[Race Engineer 003C review](Docs/Reviews/2026-12-23_Race_Engineer_003C/README.md) · [Consolidated dashboard briefing for owner review](Docs/Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.md). The approved designs are implemented through the widget gallery. Review data limitations before testing.

[Race Engineer 003B review](Docs/Reviews/2026-12-22_Race_Engineer_003/003B/README.md) · The first four detail pages now include a separate native Track Map. Both TASK 002 candidates remain on hold.

Engineer 002D candidate · [Review a pit service](Docs/Features/Race_Engineer_Guide.md#correct-a-stop-in-002d) when a normal stop advances Follow incorrectly or the visit remains pending. Measured uplift, forecast assumptions and operator reports stay separate.

[Engineer 002B candidate checks](Docs/Reviews/2026-12-19_Race_Engineer_002/002B.md) cover temporary blanks at pit boundaries, rank loss and leaving Confirm. Both drafts remain on HOLD.

Use the matching dashboard for [Race Engineer display integrity](Docs/Reviews/2026-12-19_Race_Engineer_002/G.md). In its driver reference, dashes can mean the comparison is still waiting for a valid lap or sector.

[Race Engineer development limits](Docs/Reviews/2026-12-19_Race_Engineer_002/README.md) include interrupted tracking and self leadership. Follow requires continuous coverage from before green. Reopen the fuel editor after changing roles. After a stale interval, check tracking coverage and reopen fuel edits. Operational acceptance remains open.

[Calibrate fuel in practice](Docs/Features/Fuel_Guidance.md#learn-validate-and-lock). Validate and lock consumption for each track condition and refuel rate for the car. A qualifying replay fill can update an unlocked rate.
[Calibrate fuel in practice](Docs/Features/Fuel_Guidance.md#learn-validate-and-lock). Validate and lock consumption for each track condition and refuel rate for the car. The lock leaves measured fuel added available to Pit Debrief and Session Summary. A qualifying replay fill can update an unlocked rate. Include the grid and green flag when repeating a race in replay.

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
