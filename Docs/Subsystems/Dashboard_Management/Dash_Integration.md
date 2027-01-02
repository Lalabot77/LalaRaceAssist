# Dash Integration

[020F binding inventory](../../Reviews/Strategy_020F/README.md#binding-inventory) maps the 008B derivative in #1092 to service guidance and confirmed MAX/ZERO. Its native actions require the matching CORE stack.

[007C review](../../Reviews/2027-01-02_DASH_007C/README.md) pairs a 1:1 native 848 × 432 wrapper with scaled non-interactive H2H leaves. The dedicated 008B Pit gate reads DataCorePlugin.GameRunning. A valid witnessed final overlay uses the remaining CORE AgeSec interval, including time spent behind warnings. Keep the private 034B9 binding comparison separate.

[DASH 007A](../../Reviews/2027-01-02_H2H_DASH_007A/README.md) contains isolated review copies and a route and property inventory. Keep the selected H2H gap separate from the physical Driver slot. Only the 008B derivative includes the current Strategy pit work. Preserve the original template and any local edits. Native qualification is pending.

[CORE 029](../../Internal/Connected_Race_029.md) uses the external 005B development pair. Select **Lala-Strategy 005 DEV** for live evaluation. PREVIEW uses fixed examples without operational inputs. The saved Shift Assist switch and current runtime state can differ.

Use the [Dash Studio development standard](Dash_Studio_Development_Standard.md) for construction, verification and packaging.

[Lala-Race Engineer](../../../Dash%20Files/Lala-Race%20Engineer.simhubdash) is a separate 1200 × 800 review candidate. Its bindings use [local Engineer controls](../Race_Engineer.md) and the existing driver-only H2H widget. The [Overview candidate](../../Reviews/2026-12-17_Race_Engineer_Overview/README.md) pairs the new RE.Overview and RE.Bar fields with a packaged EngineerTraffic widget and a linked detail foreground. Keep the [native editing guide](../../Features/Race_Engineer_Dash_Studio.md) with the package. Desktop import and rendering were exercised on 9.13.11. Physical tablet verification remains open.

> Product name: **Dashboard Management**. Technical implementation name: **Dash Integration**. Contract warning: do not rename SimHub exports/actions, persisted settings, dashboard JSON contracts, profile/preset schema fields, or code contracts from documentation wording alone.


Validated against commit: HEAD
Last updated: 2026-12-12
Branch: codex/native-class-catalogue-diagnostics

## Purpose
Define how Lala Race Assist Plugin exports should be consumed by dashboards.

## HMI design reference

New and revised dashboard presentation should follow the [HMI Design Standard](../../Product/HMI_Design_Standard.md) (v0.1 review baseline). This standard governs visual and interaction design, not subsystem logic, export semantics, action ownership or existing technical contracts. Preserve existing plugin-owned colours, severity, timing and visibility contracts until an explicitly approved migration reconciles them with the HMI standard. Existing dashboards are not changed by adoption of the design reference.

## Dashboard state resolver
The plugin publishes `SessionType` / `SessionTypeName`, `ActivityPhase` / `ActivityPhaseName`, and `VehicleClass` / `VehicleClassName` / `VehicleClassLongName` as presentation-only state catalogues. These values are resolved in `LalaLaunch` from existing session, StrategyDash, PitEngine, race-finish, and native iRacing telemetry sources. They are intended for page and overlay visibility; they do not replace subsystem exports or move detection ownership into dashboards.

`SessionType` uses `0=UNKNOWN`, `100=OFFLINE TESTING`, `200=PRACTICE` (including Warmup), `300=QUALIFYING`, `310=SOLO QUALIFYING`, `320=OPEN QUALIFYING`, `400=RACE` (unclassified stop estimate), `410=RACE - NO STOPS`, `420=RACE - ONE STOP`, and `430=RACE - MULTIPLE STOPS`. For Race, classification uses only the Fuel Model's capacity-based `Fuel.PitStopsRequiredByFuel` estimate and its internal calculation-validity flag. A valid count maps 0→410, 1→420, and 2 or more→430; invalid, reset, unavailable, or negative estimates remain 400. The resolver does not switch to a Strategy Planner stop estimate when live fuel authority becomes available. `210` remains reserved.

`ActivityPhase` uses `0=UNKNOWN / INACTIVE`, `10=IN GARAGE`, `20=SPECTATING`, `100=PRE-GRID`, `110=GRIDDING`, `120=START READY`, `200=FORMATION LAP`, `210=reserved`, `220=reserved`, `300=RACE RUNNING`, `310=PRACTICE RUNNING`, `320=SOLO QUALIFYING RUNNING`, `330=OPEN QUALIFYING RUNNING`, `400=OUT LAP`, `700=PIT ENTRY`, `710=PIT LANE`, `715=APPROACHING PIT BOX`, `720=PIT BOX`, `725=LEAVING PIT BOX`, `730=PIT EXIT`, `800=PLAYER FINISHED`, `850=LEADER FINISHED`, and `900=SESSION COMPLETE`. Running states require recognized session type and explicit `IsInGarage=false` and `Spectating=false`. Priority is session complete, player finish, overall leader finish, pit activity, player out lap, formation, start ready, gridding, running, then garage/spectating/pre-grid. Race finish, formation, gridding, and start-ready codes are considered only in a Race session; pit and out-lap codes remain available in any session where their existing sources report them. `StrategyDash.Phase` itself retains its existing behavior and may report gridding/start-ready outside Race; the resolver gates gridding/start-ready to Race to avoid labeling Practice or Qualifying staging as race-grid activity. Both `GRIDDING` and `START READY` additionally require a successfully parsed pre-race `SessionState` value 1–3. This current-state check prevents a cached StrategyDash phase from keeping `GRIDDING` active after SessionState advances to 4 between its 500 ms source updates; missing or invalid session state cannot leave either phase active. At the low-priority classification step, simultaneous garage and spectating evidence resolves to Unknown. Missing/unconvertible nullable inputs are not treated as false; normal-running and pre-grid require both current values to be explicitly false. Formation uses raw `SessionState==3` only in Race context; race running uses state 4. Finish values consume `Race.EndPhase`, `RaceFinish.PlayerSnapshotActive`, and `Race.OverallLeaderHasFinished`; out-lap consumes pit-lane exit plus completed-lap progression, with the existing PitEngine measurement state as an additional source. Pit values mirror `CurrentPitPhase`, with confirmed lane-only evidence for 710. Green-transition and countdown codes are not currently emitted because there is no reliable existing lifecycle seam. Standing Start 250 is not emitted: the launch subsystem has no automatic/manual origin state that survives into its shared completed-results state.

`VehicleClass` is the native player class ID (`Telemetry.PlayerCarClassID`, falling back to `DriverInfo.DriverCarClassID`). `VehicleClassName` is the short display value and `VehicleClassLongName` is the long display value. Both prefer resolved League Class presentation, then same-row DriverInfo values or the native catalogue by positive `CarClassID`. `GameData.CarClass` is used only when those names are empty, the current player/opponent/CarSA slot is valid and owned, and Opponents has resolved native state to `SingleClass`. This is a best-effort presentation fallback: no reliable session-ready or roster-complete signal is currently exposed, and `WeekendInfo.NumCarClasses` can be temporarily underreported so an incomplete multiclass roster may briefly resolve `SingleClass`. Global names are recalculated after the current Opponents update and withdraw the fallback when state changes to `MultiClass` or `Unresolved`; invalid, unowned, stale, or empty slots do not receive it. The fallback never determines native identity or membership. All seven resolver exports are in the existing Property Snapshot `RawDebug` group.

When `DataUpdate` receives `!GameRunning` or null `NewData`, all seven resolver exports return to their neutral values (`0` / `UNKNOWN` for session type, `0` / `UNKNOWN / INACTIVE` for activity, and `0` / empty for vehicle class names). Valid game data resumes normal per-tick resolution. Other plugin/subsystem state is not reset by this resolver-specific clear.

This document is the canonical dash-facing contract layer. It does **not** redefine subsystem behavior; it explains:
- which plugin outputs are meant for dash consumption,
- how dashboards should gate and render them,
- where the plugin ends and dashboard presentation begins.

## Core principles
- **The plugin owns logic; dashboards own presentation.**
- **Prefer stable exports** when both raw/live and stable variants exist.
- **Use explicit visibility gates** instead of guessing from text/value presence.
- **Do not renormalize plugin units** unless the dash needs purely visual scaling.
- **Clear state aggressively on session transitions** so stale visuals do not linger.
- Use single plugin-qualified public names in dashboard formulas. For example, use `LalaLaunch.PreRace.StatusText` and `LalaLaunch.Friends.Count`; do not bind accidental double-prefix names such as `LalaLaunch.LalaLaunch.PreRace.*`.


## Plugin idle/control-centre status contract
The Strategy Dash idle/control-centre top row should use plugin-owned status exports instead of rebuilding priority in dashboard formulas:
- `LalaLaunch.Plugin.VersionNumberText` — version number only, with no leading `v`.
- `LalaLaunch.Plugin.StatusText` — shows `STARTING` while the messaging engine initializes, then `MESSAGING DEGRADED` for any [catalogue warning](Message_System_V1.md#messagesjson-recovery). Otherwise priority is `UPDATE AVAILABLE`, `DEBUG ACTIVE`, `NO PROFILES`, then `READY`. The current plugin-owned state does not expose a reliable release-check flag, so `UPDATE AVAILABLE` is reserved and not currently emitted; the Overview tab's GitHub check remains UI-local.
- `LalaLaunch.Plugin.StatusLineText` — composed as `LALA RACE ASSIST v<VersionNumberText>    <StatusText>`.

League Class missing/unloaded state is intentionally not part of `Plugin.StatusText`, because League Class is optional for many users and must not make the plugin appear unhealthy.


## Root version manifest and dashboard package versions
`LalaRaceAssist.VersionManifest.json` at the repository root is the release/version source of truth for v1.1 plugin and dashboard package audits. The same file is embedded into `LaunchPlugin.dll` at build time for runtime Overview/export use, so normal installs do not require users or install scripts to copy the JSON beside the DLL. The manifest records the current plugin release identity, the compatible plugin family, one entry per distributable dashboard/overlay asset, and release-audit metadata for the official SimHub `.simhubdash` export packages.

Repository release validation and runtime installed detection intentionally use different sources. The repository stores official `Dash Files/*.simhubdash` export packages as the release artefacts; unpacked dashboard folders are no longer required in the repository. The release audit opens those export packages directly and reads only the declared `releaseAudit.rootFile` `.djson` from each archive. Runtime installed detection remains separate: it reads the user's installed SimHub `DashTemplates` folders through the existing manifest `folder` / `file` / `versionProperty` fields. Do not repurpose those runtime fields for release package paths.

Dashboard and overlay package assets are versioned individually through their main/root `.djson` `DashboardVersion` metadata inside the official export package. Shared copied widgets are **not** independently versioned: PitEntry, BoxEntry, PitPopup, RejoinAssist, LaunchAssist, copied H2H/Fuel/traffic/alert widgets, and similar common surfaces inherit the version of the containing dashboard or overlay package. The audit must not recursively accept arbitrary copied-widget `DashboardVersion` fields; only the manifest-declared release root file determines the package version.

The manifest `releaseCritical` flag separates packages that must match before a release from auxiliary/non-critical packages. Release-critical mismatches should block release prep until resolved; non-critical mismatches must still be reported and triaged, but they are separated from release-critical failures so the release owner can make an explicit go/no-go decision.

Current manifest-tracked assets are:
- release-critical: `Lala-Driver Dash`, `Lala-Strategy Dash`, `Lala-Alerts Overlay`, and `Lala-VerticalTrafficBar Overlay`;
- non-release-critical: logical asset keys `Lala-Head 2 Head` and `Lala-Fuel Calculator` (the Head2Head package folder, dashboard file, and archive use `Lala-Head2Head`).

The plugin consumes the embedded copy of the root manifest at runtime for bundled dashboard/overlay compatibility display and export. Runtime manifest validation requires the official six-asset release catalogue above to be complete and valid, including parseable `v?major.minor[.patch[.revision]]` latest versions, before `Dashboards.Manifest.Valid` becomes true. That completeness check validates the release catalogue only; it does **not** mean a user has installed all six assets, and users may install only the dashboards/overlays they need.

The Overview page shows three independent version facts: **Installed** is read from local SimHub `DashTemplates` metadata, **Bundled** comes from the embedded DLL manifest, and **Available** comes from the current raw GitHub root manifest. `Dashboards.<Package>.ExpectedVersion` and the compatibility `LatestVersion` export remain the embedded bundled value. The remote manifest is matched to embedded assets by stable manifest key and contributes only available version, minimum supported version, plugin family, and `requiresPlugin`; it never supplies filesystem paths, folders, filenames, archive paths, or executable behavior. Installed versions are detected locally by treating the loaded plugin DLL directory as the primary SimHub root, validating its `DashTemplates` folder, falling back to the parent `DashTemplates` folder only for non-standard layouts, and reading only the deterministic embedded-manifest root `.djson` path for each package. The scanner maps manifest package folders such as `Dash Files/Lala-Driver Dash` to installed SimHub folders such as `DashTemplates/Lala-Driver Dash`, opens the manifest-declared root file, and reads exact `Metadata.DashboardVersion` metadata. It does not recursively search `DashTemplates`, does not scan arbitrary folders, and does not inspect dashboard JavaScript.

Installed scan states remain `INSTALLED`, `NOT INSTALLED`, and `UNKNOWN`. Package status can also be `NOT CHECKED` before the first request, `CHECKING` during a request, `CHECK UNAVAILABLE` after a failed/invalid request, `UP TO DATE`, `UPDATE AVAILABLE`, `UPDATE REQUIRED`, or `NEWER THAN AVAILABLE`. Version comparison is numeric by component and pads omitted trailing components with zero. Compatibility is based on the loaded plugin assembly identity and version (`LaunchPlugin` assembly name/version; family is derived from its major/minor version), not the embedded manifest's `releaseFamily`. The available asset's family and `requiresPlugin` range are evaluated before reporting `UP TO DATE`; if plugin identity or compatibility cannot be established, an equal or older installed package is `UPDATE REQUIRED`. A compatible older package is `UPDATE AVAILABLE`; a newer installed package remains `NEWER THAN AVAILABLE`. Bundled mismatch remains visible but does not override installed-versus-available status.

A GitHub timeout, network failure, malformed/incomplete manifest, or invalid remote asset data degrades to `CHECK UNAVAILABLE` and never claims up-to-date. The async remote check starts when Overview opens. **Check Now** refreshes the installed scan, remote manifest, and existing plugin release check. When a manual request arrives during an active request, it advances a serialized request generation; the active result is discarded if that generation changed, then one fresh request runs. Repeated clicks coalesce into that next request. Refresh registration and result publication share a lock, so a refresh arriving as a request completes either causes a retry or starts a new request after completion; it cannot be cleared by completion. Prior remote data is cleared while checking. A successful retry replaces failure state. The Overview status snapshot composes embedded/local and GitHub status in one helper, and the recurring status timer only reads cached state; it does not fetch. No package is downloaded or installed automatically.

## Version manifest audit workflow
Run the read-only release-prep audit before packaging dashboards or publishing a release, and after changing manifest-tracked version exports:

```bash
python3 Docs/Internal/VersionManifestAudit.py
```

The audit reports assembly version attributes, confirms the manifest is embedded in the project, reports manifest plugin version fields, manifest asset latest versions, opens each manifest-declared `.simhubdash` package without extracting it, reads the declared root `.djson` member with UTF-8-SIG tolerant decoding, and reports any missing package, non-zip package, missing/ambiguous root file, invalid JSON, missing/blank/unparsable version, or manifest/package version mismatch. Release-critical and non-critical mismatches are reported separately. The audit must not edit files; fix mismatches manually in the manifest or root dashboard metadata, export the dashboard package again from SimHub, then rerun the audit.

Release package workflow: edit the dashboard in SimHub, update the root `Metadata.DashboardVersion`, export the dashboard from SimHub to `Dash Files/*.simhubdash`, update `LalaRaceAssist.VersionManifest.json`, run `python3 Docs/Internal/VersionManifestAudit.py`, build the plugin so the manifest is embedded, and release the plugin with the exported dashboard packages.

## MonitorSystem contract
`LalaLaunch.MonitorSystem.*` is the dedicated dash-facing monitoring surface. Dashboards should bind directly to:
- `State` (`OFF` when disabled, `ON` when enabled; active runtime no longer emits `AUTO`),
- `Text`,
- `BackgroundColour`,
- `TextColour`,
- `Enum` (`0=OFF`, `1=OK`, `2=WATCH`, `3=CAUTION`, `4=WARNING`, `5=FAULT`, `6=RECOVERED`).

Phase 1 exposes the existing start/runtime fuel-health evaluation and planner-safe recovery outcomes. Phase 2A adds an internal pit-stop trigger framework that records edge-only evidence logs for Fuel Control mode/DATA changes, predictive two-laps-fuel remaining, pit-road entry/exit, and pit-box entry. Phase 2B uses those trigger edges for the first driver-facing pit-stop fuel warnings: `REFUEL OFF`, `MFD FUEL LOW`, and `EXIT FUEL SHORT`; Phase 2C adds the independent baseline `BASELINE SHORT` sanity warning; Phase 3A adds Car/Opp/H2H impossible-state texts; Phase 4A/4B adds report-only stale-state WATCH texts for long-running active Launch/Rejoin alerts and plugin-owned Fuel projection/model/learning staleness. MonitorSystem still does not add automatic command sending, pit/refuel strategy recalculation, self-healing, fallback target selection, MSGV1 routing, or new dashboard exports. `MonitorSystem.*` is presentation/health feedback only: it is not `Pit.Command`, does not send commands, and must not replace `Pit.Command.*` action feedback.

Dashboard logic should use `MonitorSystem.Text` and the paired colour exports rather than reconstructing fuel-health conditions. The persisted `Enable Monitor System` setting defaults on and is shown under `Settings -> Plugin Monitor`; dashboards/hardware can toggle it with `LalaLaunch.MonitorSystemToggle`: enabled state starts as `ON` / `MONITOR READY` / enum `1`; disabled state is `OFF` / `MONITOR OFF` / enum `0`; re-enabling returns to the enabled ready state. Fuel-health, pit-stop, baseline, Car/Opp/H2H, and stale-state warning messages publish only while enabled. `FUEL DATA RECOVERED` is a short confirmation state only: after a 10 second hold, it clears directly to `MONITOR READY` if MonitorSystem is still enabled and the active text is still exactly `FUEL DATA RECOVERED`; replacement warnings/faults/stale-state messages are left untouched. CAUTION/WATCH styling is yellow background with black text; WARNING/FAULT styling is red background with yellow text. Message definitions follow `Docs/Internal/MonitorSystem_Messages.csv`; its categories intentionally match the Monitor Event CSV `Category` values.

MonitorSystem warning ownership/priority is: unresolved fuel-health alerts (`CHECK FUEL DATA` / `FUEL DATA FAULT`) first; pit-stop and baseline fuel warnings (`REFUEL OFF`, `MFD FUEL LOW`, `EXIT FUEL SHORT`, `BASELINE SHORT`) second; Car/Opp/H2H reliability warnings (`OPPONENT DATA UNRELIABLE`, `TRAFFIC DATA UNRELIABLE`, `H2H DATA UNRELIABLE`) third; stale-state WATCH messages (`LAUNCH ACTIVE TOO LONG`, `REJOIN ACTIVE TOO LONG`, `FUEL PROJECTION STALE`, `FUEL MODEL STALE`, `FUEL LEARNING STALE`) last. Lower-priority checks observe and log as documented by their subsystems, but they do not publish over higher-priority active MonitorSystem texts. Once the existing finish authority reports `Race.EndPhase >= 2` (`AfterZeroLeaderRunning` or later), MonitorSystem suppresses only late-race actionable fuel guidance (`REFUEL OFF`, `MFD FUEL LOW`, and predictive/off-pit-road CAUTION `BASELINE SHORT`). This suppression does not clear active warnings, does not create Monitor Event CSV rows, and does not affect `EXIT FUEL SHORT`, pit/box/exit WARNING `BASELINE SHORT`, fuel-health, Car/Opp/H2H, Launch, or Rejoin stale-state messages.

The debug-only `Enable Monitor Event CSV` setting writes non-normal MonitorSystem publication changes (`WATCH`, `CAUTION`, `WARNING`, `FAULT`, `RECOVERED`) to `Logs/LalaPluginData/MonitorSystem_Events.csv`. It can also write evidence-only `Lifecycle` rows (`OPPONENTS RESTARTED`, `CARSA RESTARTED`, `H2H RESTARTED`, optional `LAPREF RESTARTED`) after an existing lifecycle/manual reset fanout when the subsystem first reaches a conservative healthy proxy; those rows bypass MonitorSystem publication and do not change `MonitorSystem.Text`, warning priority, exports, or dashboard behavior. It does not write `MONITOR OFF`, `MONITOR READY`, `FUEL HEALTH OK`, the automatic `FUEL DATA RECOVERED` -> `MONITOR READY` clear, or per-tick OK rows; file I/O failure disables the CSV writer after one warning. Shift Assist remains out of MonitorSystem unless real logs prove a monitoring need.

## High-level dash ownership map
### Strategy / fuel / pace
- Use stable strategy/fuel exports for labels and decision widgets. `LalaLaunch.Fuel.Refuel.DataMode` is allowed to reflect the selected DATA mode (`LIVE`/`SAVED`) while idle/no live game/no profile, even when refuel recommendation values remain invalid/default.
- Treat `LalaLaunch.PreRace.*` as a separate on-grid/pre-race info layer, not a replacement for live `Fuel.*` or Strategy planner ownership.
- Consume `LalaLaunch.PreRace.StatusText` together with `LalaLaunch.PreRace.StatusColour` (`green`/`orange`/`red`) for simple dash styling; do not recreate planner/live mismatch or multi-stop decision logic in dash scripts.
- `LalaLaunch.PreRace.FuelDelta` is a live on-grid seam and should be expected to move immediately with fuel changes:
  - PreRace current-fuel basis uses live current fuel when valid/positive; setup fallback (`Fuel.Setup.FuelLevel`) is used only during pre-race/grid/formation phases, and active race-running stays live-fuel authoritative even when live fuel is `0`,
  - required one-stop path uses `(effective current fuel + pit fuel request) - total fuel needed`,
  - required no-stop/multi-stop paths use `effective current fuel - total fuel needed`.
- `LalaLaunch.PreRace.FuelSource` / `LapTimeSource` / `LiveFacingBasisText` contract:
  - `LiveFacingBasisText` format is `DATA <LIVE|SAVED> | LAP <LIVE|PROFILE|SIM|PLAN|DEFAULT> / BURN <LIVE|PROFILE|SIM|DEFAULT>`,
  - only approved tokens are emitted by the DATA-governed resolver: `LIVE`, `SAVED`, `PROFILE`, `SIM`, `DEFAULT`,
  - DATA `LIVE` labels now reflect the true selected provenance (not just positive runtime values): burn/lap report `LIVE` only when selected stable source is truly live-accepted runtime data,
  - DATA `SAVED` never emits `LIVE` or `SIM`; it remains `PLAN -> PROFILE -> DEFAULT` for both burn and lap.
  - manual PreRace selections may still emit `live` when planner fuel value is active from live snapshot/runtime source labeling.
- PreRace status is scenario-first (`required strategy` vs `selected strategy`) and fully partitioned:
  - required `No Stop` => `SINGLE STINT OKAY` or `ADD START FUEL FOR SINGLE STINT`; selecting stop strategies shows `SINGLE STINT POSSIBLE`,
  - required `One Stop` => no-stop `SINGLE STINT NOT POSSIBLE`, one-stop feasibility (pit-stop refill-capacity gate, then phase-routed next-stint advisory split: `PRE GRID`/`GRIDDING` publish `SINGLE STOP POSSIBLE`; `START READY`/`RACE` may publish `2 STINT PLAN REQUIRES MORE FUEL` or `CHECK NEXT STINT FUEL`; plus `OVERFUELLED` or `SINGLE STOP OKAY`), multi-stop `SINGLE STOP POSSIBLE`,
  - required `Multi Stop` => non-multi selections publish `MULTI STINTS REQUIRED`; multi-stop publishes `MAX FUEL SET FOR MULTI STOP` or max-fuel-required guidance.
- If a widget is meant to represent runtime truth, prefer stable `Fuel.*` / pace outputs over UI-only text from elsewhere.
- Race-end dash gating should consume plugin-owned finish-phase exports directly: `Race.EndPhase` / `Race.EndPhaseText` / `Race.EndPhaseConfidence` plus `Race.LastLapLikely`; dashboards must not infer leader finish from player white/checkered flags or track-disappearance heuristics.
- Finish leader-finished booleans for dashboards are `Race.OverallLeaderHasFinished` and `Race.ClassLeaderHasFinished`; legacy/duplicate derived `Race.LeaderHasFinished` is no longer part of the core dash export surface.
- `SessionState 4 -> 5` should be interpreted as overall race lifecycle/overall leader finish phase. Dashboards must not interpret that transition as player-class-leader finished in multiclass; class finish is plugin-resolved independently.
- For finish/post-race summary widgets, use frozen `RaceFinish.*` exports instead of live `ClassLeader.*`/`ClassBest.*` values. `RaceFinish` is split-stage: class snapshot and player snapshot, and resets when session leaves post-finish lifecycle.
- `RaceFinish.Active` means either stage is active (`ClassSnapshotActive || PlayerSnapshotActive`).
- Class stage captures class-winner identity when class winner finishes; player stage captures player fields (position/fuel/player best/class best) when player finishes.
- Before class snapshot, player-facing `RaceFinish` fields stay neutral defaults for finish widgets (`0` / `"-"`). While class snapshot is active and player snapshot is still pending, player-facing fields publish live values (position, fuel, best lap), then freeze once player snapshot activates. `RaceFinish.PlayerClassPosition` requires a computed League effective-cohort rank when League Class is enabled and resolved; a raw native position seed is not a substitute, so unavailable computed rank publishes `0`. With League Class disabled or unresolved, its existing native telemetry preference and effective-position fallback remain.
- `Race.FieldSize` / `Race.PlayerClassFieldSize` are live plugin-owned race/count exports (pace car excluded) and should be preferred over dash-side DriverInfo counting expressions.
- `RaceFinish.PlayerOverallFieldSize` / `RaceFinish.PlayerClassFieldSize` freeze the corresponding live `Race.*` counts at class snapshot (not player snapshot) so `Pxx / yy` denominators do not drift when drivers quit before player finish. `Race.PlayerClassFieldSize` denominator is strict current-session League subclass cohort from `DriverInfo.Drivers##` when League Class resolves valid, with native/session telemetry fallback only when strict cohort resolution is unavailable; it does not use CSV registered class-membership counts.
- `RaceFinish.PlayerFinishGapSec` (and compatibility mirror `ClassWinnerGapSec`) is a live timer after class snapshot and freezes at player snapshot.
- Player snapshot trigger hierarchy is plugin-owned: per-car finish-like flags are used only after the plugin finish-lifecycle stale-flag gate, robust player-checkered seams (`GameData.Flag_Checkered` / `SessionFlagsDetails.IsCheckered*`) are used before `SessionState==6` safety fallback. Dashboards must consume exported snapshot flags and must not reimplement finish crossing heuristics.
- RaceFinish reset semantics are lifecycle-scoped: active class/player snapshots may remain valid in post-timer-zero `SessionState 4` during multiclass class-finish flow, and are only expected to clear when race lifecycle is left (`SessionState<4`) or on explicit finish/session reset paths.
- Pit service regulation math is plugin-owned. Dashboards consume existing pit/strategy exports (`Fuel.Live.RefuelRate_Lps`, `Fuel.Live.TotalStopLoss`, `Pit.Box.*`, `PitExit.*`, `StrategyDash.*`, `PreRace.*`) and must not reimplement Default/IMSA/NEC fuel-vs-tyre timing formulas. `Fuel.Live.RefuelRate_Lps` is the active effective runtime service rate: Default/IMSA mirror the stored normal profile/FuelCalculator baseline, while NEC applies the selected car-profile NEC percentage factor at export time without changing stored `CarProfile.RefuelRate`.
- Strategy fuel guidance should consume plugin-owned tactical exports directly:
  - `Fuel.RequiredBurnToEnd*` for burn-to-end guidance/state/source,
  - `Fuel.Contingency.*` for active reserve display/debug,
  - `Fuel.Refuel.*` for race-running next-stop refuel guidance (`NextLitres`, `NextLitresCeil`, `NextText`, `Valid`, and basis context),
  - `Fuel.Burn.Target`, `Fuel.Burn.TargetText`, and `Fuel.Burn.TargetValid` for a plugin-owned STINT/SESSION/END burn target selector,
  - `Fuel.Delta.LitresCurrent/Plan/WillAdd` + Push/Save variants for tactical deltas.
  - `Fuel.Delta.AfterStop.Selected` for a single plugin-owned after-stop selected delta field (DATA governs basis, SOURCE governs NORM/PUSH/SAVE/STBY selection; STBY uses advisory NORM).
- `Fuel.Refuel.*` is runtime tactical guidance and should be preferred over `StrategyDash.NextRefuel*` during race-running usage; StrategyDash next-refuel helpers remain pre-green/planning oriented (not obsolete).
- `LalaLaunch.PreRace.*` and `StrategyDash.*` actionable pre-start/grid/formation guidance includes Formation Lap Fuel through the PreRace seam. Use `LalaLaunch.PreRace.FormationFuelPlanned` for the planner allowance, `LalaLaunch.PreRace.FormationFuelRemaining` for the remaining pre-start/formation allowance, and `LalaLaunch.PreRace.TotalFuelNeeded` / `StrategyDash.StartFuelRequiredLitres` for start-fuel guidance. Do **not** use `Fuel.Pit.TotalNeededToEnd` for formation-inclusive pre-race start fuel; `Fuel.Pit.*` remains the runtime/pit-owned fuel-to-end seam. When planner/live authority gates pass, `PreRace.TotalFuelNeeded` anchors to Strategy total and dynamically replaces planned formation fuel with remaining formation fuel; authority requires the resolved Live Detect race basis/length, strict race-length tolerances, and known matching live condition for manually forced Dry/Wet. When any hard gate fails it retains the live/session fallback calculation. `StrategyDash.StartFuelRequiredLitres` means fuel required to join grid/start with, inherits that existing PreRace seam, and is capped by effective tank capacity when published.
- `StrategyDash.AdvancedMode` / `StrategyDash.ModeText` are presentation-mode status exports only. `StrategyDash.ModeToggle` flips Advanced/Simple dash presentation state; it must not be used as a strategy/fuel calculation input.
- Export cleanup caution: no fuel-facing export should be removed until both checks are complete: dashboard JSON usage audit and internal C# reference/consumer audit.
- Do not rebuild burn-to-end with dash-side NCALC formula chains from raw fuel/time/pace properties; use plugin-owned `Fuel.RequiredBurnToEnd`.
- Tactical delta exports are contingency-aware on the required-to-finish side only; `Fuel.Pit.WillAdd` remains clamp mirror and should not be treated as reserve-augmented request.
- Dashboard burn-target widgets should consume `Fuel.Burn.Target*` directly. SESSION is intentionally tied to the driver-selected MFD fuel request (`PitSvFuel` gated by `dpFuelFill`) before tank-space clamp and is the only selector branch that requires raw MFD availability; the plugin also applies the fixed 40.0-second-per-calculated-remaining-stop SESSION pit fuel-burn credit internally. Dashboards must not substitute `Fuel.Refuel.NextLitresCeil`, `Fuel.Pit.WillAdd`, planner values, plugin recommendation exports, learned pit loss, or dashboard-side stop-count math.
- Pit-window OPEN/status feasibility is contingency-aware on the required side (`CLEAR PUSH`/`RACE PACE`/`FUEL SAVE` require burn+reserve fit now), while `Fuel.Pit.WillAdd` remains unchanged clamp output.
- Smooth pit-window range bars should use `Fuel.PitWindow.SelectedOpeningLap` / `Fuel.PitWindow.SelectedClosingLap` when they need decimal lap endpoints that follow the selected runtime PUSH/NORM/SAVE burn basis. These selected endpoints are independent of the existing stable/NORM state-machine window-needed gate and stable-fuel confidence readiness, so valid selected fallback recommendations can still drive the smooth range. They fail closed to `0.0` / `0.0` for impossible inverted intervals. Keep `Fuel.PitWindowOpeningLap` / `Fuel.PitWindowClosingLap` for the existing state-machine integer markers and do not rebuild plugin fuel-window math in dashboard formulas.
- Runtime pit-space exports are live-cap authoritative when available: `Fuel.Pit.TankSpaceAvailable` reflects live remaining capacity and `Fuel.Pit.WillAdd`/`Fuel.Pit.FuelOnExit` consume that runtime cap seam (not Strategy/Profile max-fuel override when live cap exists).
- Setup fallback seam for pre-grid/pre-race: dashboards may consume `Fuel.Setup.FuelLevel`/`Fuel.Setup.FuelLevelValid`/`Fuel.Setup.FuelLevelSource` when live tank telemetry is zero/unavailable. This setup seam is read-only and does not replace runtime `Fuel.*` telemetry once live fuel is available.
- Max-tank/runtime-cap dashboards (`Fuel.MaxTank`, Strategy `Max Tank Limit`) follow the live-cap authority seam, which now prefers early DriverInfo restricted-cap reads (`DriverCarFuelMaxLtr * DriverCarMaxFuelPct`) before later GameData max-fuel availability.

### Launch
- Gate live launch widgets on `LaunchModeActive` and related launch-visible state.
- Keep **Standing Start Assist** concepts separate from live launch widgets; dashboards can show results, but trace review belongs to the plugin review surface.

### Rejoin / pit / messages
- Rejoin widgets should respect the explicit rejoin exports rather than infer active state from message text alone.
- Pit-screen / pit-entry widgets should combine pit visibility toggles with pit-specific active flags.
- Pit command buttons in strategy/pit widgets must bind to plugin-owned actions (`LalaLaunch.Pit.ClearAll`, `LalaLaunch.Pit.ClearTires`, `LalaLaunch.Pit.ToggleFuel`, `LalaLaunch.Pit.FuelSetZero`, `LalaLaunch.Pit.FuelAdd1`, `LalaLaunch.Pit.FuelRemove1`, `LalaLaunch.Pit.FuelAdd10`, `LalaLaunch.Pit.FuelRemove10`, `LalaLaunch.Pit.FuelSetMax`, `LalaLaunch.Pit.ToggleTiresAll`, `LalaLaunch.Pit.ToggleFastRepair`, `LalaLaunch.Pit.ToggleAutoFuel`, `LalaLaunch.Pit.Windshield`, `LalaLaunch.Pit.FuelControl.SourceCycle`, `LalaLaunch.Pit.FuelControl.ModeCycle`, `LalaLaunch.Pit.FuelControl.SetPush`, `LalaLaunch.Pit.FuelControl.SetNorm`, `LalaLaunch.Pit.FuelControl.SetSave`, `LalaLaunch.Pit.FuelControl.SetDataLive`, `LalaLaunch.Pit.FuelControl.SetDataPlan`, `LalaLaunch.Pit.FuelControl.CycleData`, `LalaLaunch.Pit.FuelControl.SetPlan`, `LalaLaunch.Pit.TyreControl.ModeCycle`, `LalaLaunch.Pit.TyreControl.SetOff`, `LalaLaunch.Pit.TyreControl.SetDry`, `LalaLaunch.Pit.TyreControl.SetWet`, `LalaLaunch.Pit.TyreControl.SetAuto`) rather than `IRacingExtraProperties` action ids.
- Built-in pit command rows are user-configured in plugin **Bindings → Pit Commands**; dashboards should bind those action ids directly and not carry raw transport syntax.
- For [custom chat buttons 01–10](../../Internal/SimHubParameterInventory.md#custom-message-buttons), bind each label to `LalaLaunch.Pit.CustomMessage01.Name` and use `LalaLaunch.Pit.CustomMessage01.Configured` for presentation. Substitute the matching two-digit slot in both properties and in the existing `LalaLaunch.CustomMessage01` action. Keep empty slots inactive even when a default label exists. A true flag says only that text is configured. Leave authority, transport and feedback to the plugin.
- Message-dash widgets should consume the message engine outputs directly rather than rebuilding message priority logic in SimHub expressions.
- Offline Testing Track Learning lock/review pages should consume the `TrackLearning.*` export family and actions (`TrackLearning.PitLoss.ToggleLock`, `TrackLearning.Markers.ToggleLock`, `TrackLearning.Condition.ToggleLock`) as a pure consumer surface; dashboards must not reimplement profile lock routing or persistence behavior.

### Pit command transport contract
- Dashboards trigger pit actions only; transport ownership is in-plugin.
- Transport is fixed to plugin-owned direct iRacing window-message delivery (`WM_KEYDOWN/UP T` → `WM_CHAR` text → `WM_KEYDOWN/UP Enter`). Dashboards and users do not choose Auto/Legacy/Direct transport modes.
- Legacy foreground `SendInput` and Auto fallback are no longer part of the normal command path; direct-window transport may still fail when no usable iRacing main window is available.
- Transport truth model: successful direct-message queueing is only `attempted=true` / `delivery=unverified` for custom messages, raw commands, and stateless built-ins (no post-send effect confirmation seam).
- Stateful built-ins keep authoritative before/after telemetry confirmation ownership (`effect-confirmed=true|false`).
- Dashboards can bind short-lived user feedback exports `LalaLaunch.Pit.Command.DisplayText` and `LalaLaunch.Pit.Command.Active` for command confirmations/failures.
- `LalaLaunch.Pit.Command.Active` is a restartable pulse/hold gate (re-published identical text retriggers the hold window).
- Dashboards should style pit feedback from `LalaLaunch.Pit.Command.Severity` / `LalaLaunch.Pit.Command.SeverityText` and should not parse `DisplayText` for priority.
- Publish-priority rule: while an active pit feedback message is live, lower-severity incoming feedback is suppressed; equal/higher severity replaces immediately and restarts the hold.
- Dash visual mapping contract:
  - Severity 0 None:
    - no display
  - Severity 1 Info:
    - black background
    - white text
    - no blink
  - Severity 2 Advisory:
    - black background
    - cyan text
    - no blink
  - Severity 3 Caution:
    - yellow background
    - red text
    - no blink
  - Severity 4 Warning:
    - red background
    - yellow text
    - blink for 1 second at 750ms
- Dashboards can also bind `LalaLaunch.Pit.Command.LastAction`/`LastRaw` for diagnostics, plus `LalaLaunch.Pit.Command.FuelSetMaxToggleState` for real `Pit.FuelSetMax` MAX/ZERO toggle state (`false=last press sent ZERO / next press sends MAX`, `true=last press sent MAX / next press sends ZERO`). Tank-full short-circuit applies to MAX phase only; ZERO phase is still transported as `#fuel 0.01`.
- Dashboards can bind `LalaLaunch.Pit.FuelControl.*` exports (`Data/DataText`, `Source/SourceText`, `Mode/ModeText`, `TargetLitres`, `OverrideActive`, ) for pit fuel control state display; dashboards do not own data/source/mode logic.
- Dashboards can bind `LalaLaunch.Pit.TyreControl.Mode` / `ModeText` for plugin-owned tyre control display (`OFF`/`DRY`/`WET`/`AUTO`); dashboards must not implement tyre decision logic.
- Tyre control display contract: outside AUTO (`OFF`/`DRY`/`WET`) those exports are bounded truth-synced with MFD state (all-four tyre-change flags + `PitSvTireCompound` dry/wet family mapping) **before** manual enforcement (so stale manual intent does not fight external MFD truth); `ResetToOff()` safety resets remain latched at `OFF` and do not immediately remap back to `DRY/WET` on the next tick.
- Tyre control ON/OFF service truth is four-flag authoritative: ON/OFF is authoritative only when all four tyre flags are available; partial/missing tyre-flag telemetry is unknown/unavailable and service enforcement is held (no additional resend attempts while unknown).
- Tyre control command model is explicit raw command ownership in-plugin (no internal toggle semantics): `OFF => #cleartires$`; `DRY/WET/AUTO => #tc ...$` only (no internal `#t$` pre-send).
- Tyre control confirmation model is single-send/single-window: each manual action or AUTO target change attempts one send, waits a short confirmation window (~0.9 s), and if unconfirmed publishes specific pit command failure feedback then remaps mode to current MFD truth (no retry loop, no stale intended mode hold).
- AUTO ownership contract includes plugin-owned send-observation protection: MFD tyre changes immediately after plugin sends are ignored as plugin-owned; delayed convergence is treated as plugin-owned only when observed truth matches the full relevant pending plugin intent (service and compound when both are pending/relevant). Only concrete external/manual truth outside plugin-owned protection cancels AUTO (publish `TYRE AUTO CANCELLED` and remap mode out of AUTO to `OFF`/`DRY`/`WET`). Ambiguous/unavailable truth does not cancel AUTO and does not force `OFF`.
- In plugin Bindings → Pit Commands, tyre-control binding UI intentionally exposes only `Tyre Mode Cycle`; direct `SetOff/SetDry/SetWet/SetAuto` actions remain available for direct binding in SimHub Controls & Events / Dash Studio.
- Pit Fuel Control ownership/reset contract for dash rendering: only AUTO is plugin-owned; outside AUTO, mode is always MFD truth from `dpFuelFill` (`OFF` unchecked, `MAN` checked). DATA selection control remains internal (`LIVE` or `SAVED`, defaults to `LIVE` on session/control reset; `SetDataLive`/`SetDataPlan`/`CycleData` force `SOURCE=STBY` with no fuel send). Driver-facing exports `Pit.FuelControl.Data` / `DataText` / `DataColor` now report **active runtime authority state** (`LIVE`, `PEND`, `SAVED`, `SIMH`, `DFALT`, `FAIL`), not just selected DATA mode. Driver-facing DATA LIVE PEND fallback now follows runtime truth (`BURN: LIVE -> PROFILE -> SIMH -> DFALT`, `LAP: LIVE -> PROFILE -> SIM -> PLAN -> DEFAULT`) and does not consume Strategy-tab planner preview burn values as runtime authority. `SIMH`/burn `SIM` is emitted only for genuine DataCore computed fallback burn; synthetic/plugin fallback burn remains `DFALT`/`DEFAULT`. SOURCE is now only `STBY`/`NORM`/`PUSH`/`SAVE`; `SOURCE=PLAN` is retired. Legacy `SetPlan` is kept for one release as `DATA=SAVED` + `SOURCE=STBY` with `FUEL DATA SAVED` feedback. `ModeCycle` remains `OFF -> MAN -> AUTO -> OFF` with explicit raw commands only (no internal `Pit.ToggleFuel`). `OFF -> MAN` explicitly sends `#+fuel$`, then mirrors `MAN STBY`; OFF source/set actions stay isolated (`OFF STBY`, no send). `SourceCycle` order is `STBY -> NORM -> PUSH -> SAVE -> STBY`. `NORM` follows DATA (`LIVE` = runtime/live stable normal target, `SAVED` = stored/profile normal target); `PUSH`/`SAVE` keep DATA behavior (`LIVE` = live triplet push/save, `SAVED` = stored/profile triplet push/save). External MFD OFF/ON/fuel-change actions are monitor+mirror only (no plugin send): AUTO publishes `AUTO REFUEL CANCELLED BY MFD` and mirrors to `OFF STBY`/`MAN STBY`; MAN/OFF publish `REFUEL SET OFF BY MFD`, `REFUEL SET ON BY MFD`, or `FUEL CHANGED BY MFD` and mirror to `OFF STBY`/`MAN STBY`. MAN-owned plugin sends are consumed as owned mirror echoes so delayed telemetry is not misclassified as external takeover. Stale owned fuel-request expectations expire after the bounded confirmation window and are handled as manual MFD takeover so long-lived request faults do not latch after a driver override; MsgCx also performs a no-command Pit Fuel Control recovery check after normal message cancellation, routing only already-stale/expired pending requests through the same external/manual takeover handling. iRacing AutoFuel ownership, Offline Testing suppression, and `Telemetry.IsOnTrackCar` edges still force inert disarmed STBY safety.
- Pit Fuel Control migration note for dashboards:
  - replace any `Pit.FuelControl.Source == 3` / `SourceText == "PLAN"` checks with active-authority checks on `Pit.FuelControl.Data`/`DataText` (`PEND=1`, `SAVED=2`, `SIMH=3`, `DFALT=4`, `FAIL=5`) as needed by the widget intent;
  - do not use `Pit.FuelControl.Data` as a pure selected-mode check anymore: it now reports active runtime authority, not just selected DATA mode;
  - replace buttons that used `Pit.FuelControl.SetPlan` as a direct planner refuel send with `SetDataPlan` followed by an explicit source button (`SetPush`, `SetSave`, or `SetNorm`) when a command should be sent;
  - keep existing `SetPlan` bindings only as a short-term compatibility path: it now selects DATA SAVED, parks SOURCE at STBY, and does not send fuel.
- The same transport seam also dispatches custom-message actions; dashboards should keep custom-message content authored in plugin Settings rather than hardcoding message text in dash scripts/buttons.

### H2H / traffic
- `H2HRace.*` and `H2HTrack.*` are already flattened for dashboard binding; dashboards should not try to recreate selector logic. `H2HTrack.Ahead/Behind.LiveGapSec` now follows the selected CarSA slot directional `Gap.TrackSec` magnitude, while `H2HRace.*.LiveGapSec` remains race-context H2H timing.
- League Class presentation/cohort contract (including `H2HRace.*`, `H2HTrack.*`, CarSA/Opp/H2H class-facing exports, and effective `PositionInClass` semantics) is canonicalized in `Docs/Subsystems/Race_Awareness/League_Class_System.md`; dashboards should consume plugin exports directly and not recreate resolver logic.
- CarSA / Opponents data that is not part of a published dash contract should stay a technical dependency, not a dashboard-owned truth source.

## Visibility and gating
### Dash visibility toggles
Use the exported visibility families as hard gates:
- `LalaDashShow*` = `DRIVER` column in Settings -> Dashboards = Lala Race Dash visibility
- `MsgDashShow*` = `STRATEGY` column in Settings -> Dashboards = Lala Strategy Dash visibility
- `OverlayDashShow*` = `OVERLAY` column in Settings -> Dashboards = overlay visibility

First-run v1.1 defaults are intentionally asymmetric and apply only when a settings file or a specific persisted field is missing: Driver and Overlay enable launch, pit-entry, pit-box, pit-limiter, automatic pit screen, and rejoin surfaces while leaving verbose race messages, race flags, radio messages, and traffic alerts off; Strategy disables launch/pit/rejoin surfaces while leaving verbose race messages, race flags, radio messages, and traffic alerts on. Existing persisted user visibility choices are preserved on load.

Pit visibility is intentionally split into four independent rows per dash family:
- `Pit Entry Assist` gates pit-entry approach/braking widgets. New dashboards should prefer `DashVisibility.<Driver|Strategy|Overlay>.PitEntryAssist`; legacy-family aliases are `LalaDashShowPitEntryAssist`, `MsgDashShowPitEntryAssist`, and `OverlayDashShowPitEntryAssist`.
- `Pit Box Assist` gates pit-box stopping/box-entry widgets. New dashboards should prefer `DashVisibility.<Driver|Strategy|Overlay>.PitBoxAssist`; legacy-family aliases are `LalaDashShowPitBoxAssist`, `MsgDashShowPitBoxAssist`, and `OverlayDashShowPitBoxAssist`.
- `Pit Limiter` gates pit-limiter assist widgets. New dashboards should prefer `DashVisibility.<Driver|Strategy|Overlay>.PitLimiter`; legacy-family aliases are `LalaDashShowPitLimiter`, `MsgDashShowPitLimiter`, and `OverlayDashShowPitLimiter`. The old `*ShowPitLimiter` exports are retained as compatibility aliases because existing dashboard JSON uses them.
- `Show Automatic Pit Screen` remains separate from the assist rows. New dashboards should prefer `DashVisibility.<Driver|Strategy|Overlay>.AutoPitScreen`; legacy-family aliases remain `LalaDashShowPitScreen`, `MsgDashShowPitScreen`, and `OverlayDashShowPitScreen`.

Dash Visibility pit-control mapping:

| UI label | Backing settings | Preferred SimHub exports | Dashboard intended use | Current consumers / compatibility path |
| --- | --- | --- | --- | --- |
| Pit Entry Assist | `LalaDashShowPitEntryAssist`, `MsgDashShowPitEntryAssist`, `OverlayDashShowPitEntryAssist` | `DashVisibility.Driver.PitEntryAssist`, `DashVisibility.Strategy.PitEntryAssist`, `DashVisibility.Overlay.PitEntryAssist` | Gate pit-entry approach/braking widgets. | New row/export family; no dashboard JSON changes in this cleanup. Use same-family `*ShowPitEntryAssist` aliases if a dash follows legacy naming. |
| Pit Box Assist | `LalaDashShowPitBoxAssist`, `MsgDashShowPitBoxAssist`, `OverlayDashShowPitBoxAssist` | `DashVisibility.Driver.PitBoxAssist`, `DashVisibility.Strategy.PitBoxAssist`, `DashVisibility.Overlay.PitBoxAssist` | Gate pit-box stopping / box-entry widgets. | New row/export family; no dashboard JSON changes in this cleanup. Use same-family `*ShowPitBoxAssist` aliases if a dash follows legacy naming. |
| Pit Limiter | `LalaDashShowPitLimiter`, `MsgDashShowPitLimiter`, `OverlayDashShowPitLimiter` | `DashVisibility.Driver.PitLimiter`, `DashVisibility.Strategy.PitLimiter`, `DashVisibility.Overlay.PitLimiter` | Gate pit-limiter assist widgets only. | Existing dashboards consume `*ShowPitLimiter`; those exports remain and now explicitly mean Pit Limiter compatibility aliases. |
| Show Automatic Pit Screen | `LalaDashShowPitScreen`, `MsgDashShowPitScreen`, `OverlayDashShowPitScreen` | `DashVisibility.Driver.AutoPitScreen`, `DashVisibility.Strategy.AutoPitScreen`, `DashVisibility.Overlay.AutoPitScreen` | Gate automatic pit screen/page presentation. | Existing dashboards consume `*ShowPitScreen`; those exports remain unchanged as compatibility aliases. |

These toggles are the contract between plugin settings and dash layout visibility. The short UI labels are only there to fit the matrix width; dashboards should still treat the exported families above as the canonical technical meaning. Dash JSON should not fight them.

### Session-reset expectations
Hide or clear visuals when:
- session identity changes,
- a subsystem’s explicit active flag goes false,
- the relevant dash visibility toggle goes false,
- a widget’s source data is clearly invalid / unavailable.

If runtime data appears stalled after a session boundary, the plugin now exposes a manual recovery re-arm path via the Overview reset button and the `PrimaryDashMode` action binding; both invoke the same transient runtime reset orchestration in-plugin.

## Pit Entry Assist binding
### Primary properties
- `Pit.EntryAssistActive`
- `Pit.EntryDistanceToLine_m`
- `Pit.EntryRequiredDistance_m`
- `Pit.EntryMargin_m`
- `Pit.EntryCue`
- `Pit.EntryCueText`
- `Pit.EntryBrakeCueText`
- `Pit.EntryBrakeCueState`
- `Pit.EntrySpeedDelta_kph`
- `Pit.EntryDecelProfile_mps2`
- `Pit.EntryBuffer_m`

### Consumption guidance
- Use `Pit.EntryAssistActive` as the hard visibility gate.
- Use `Pit.EntryMargin_m` as the primary continuous signal.
- Treat cue value and `Pit.EntryCueText` as secondary state, not the main visualization input.
- Use `Pit.EntryBrakeCueText` when a dashboard wants direct plugin-owned driver wording; build custom wording from `Pit.EntryBrakeCueState`, `Pit.EntrySpeedDelta_kph`, and `Pit.EntryMargin_m` only when the widget deliberately wants a different presentation.
- Use `Pit.EntryBrakeCueState` for cue colours/animations; do not parse `Pit.EntryBrakeCueText` for visual state.
- Expect `Pit.EntryAssistActive` to remain true briefly after pit-entry crossing for speed-settling text until the existing Pit Box distance seam reports handover range (`Pit.Box.DistanceM < 200m`); during that post-line hold, `Pit.EntryDistanceToLine_m`, `Pit.EntryRequiredDistance_m`, `Pit.EntryMargin_m`, and `Pit.EntryCue` are neutralized so stale brake-marker geometry is not rendered.
- `RejoinCurrentPitPhase` mirrors the plugin-owned pit phase and must continue progressing during first-lap/pre-race pit-road passes where pit-loss learning is suppressed; dashboards should still expect Box Entry widgets to become eligible from `ApproachingBox` plus valid `Pit.Box.DistanceM` evidence rather than a permanently latched `EnteringPits` phase.
- For Box Entry approach widgets, use plugin-owned `Pit.LimiterSpeedKph`, `Pit.Box.RunwayRangeM`, and `Pit.Box.RunwayScale01` instead of reading `DataCorePlugin.GameData.PitLimiterSpeed`, parsing `WeekendInfo.TrackPitSpeedLimit`, or duplicating runway scaling formulas in Dash Studio. `Pit.Box.RunwayRangeM` is `clamp(Pit.LimiterSpeedKph * 0.75, 40.0, 80.0)` and `Pit.Box.RunwayScale01` is the clamped `distance / range` visual position; both fail closed to `0` when unavailable.
- A fixed-scale marker is preferred over re-scaling around the current cue for Pit Entry braking widgets.

### Recommended visualization
- Fixed ±150 m vertical or horizontal marker range.
- Center line = ideal braking point.
- Up/positive = early; down/negative = late.
- Keep cue colors simple so small margin changes remain visible.

## Pit screen mode
### Properties
- `PitScreenActive`
- `PitScreenMode`

### Contract
- `auto` = plugin-driven pit-screen activation.
- `manual` = user-forced pit screen while on track.

Dashboards can style these differently, but they should not reinterpret the lifecycle. Manual pit-screen state is reset by the plugin on major session/combo resets.

## Message engine consumption
For dashboards that use the v1 message engine:
- bind directly to `MSGV1.*` exports for active text, colors, counts, and stack state,
- keep `MsgCx` / clear behavior in the plugin action path,
- avoid recreating priority resolution in dash expressions.

The subsystem docs own message-system behavior; dashboards should remain consumers only.

## Strategy Dash mode integration
### Stable exports for dashboards
- `LalaLaunch.StrategyDash.AdvancedMode`
- `LalaLaunch.StrategyDash.ModeText`

### Binding and consumption rules
- Bind **Strategy Dash Mode** through the plugin action `LalaLaunch.StrategyDash.ModeToggle`.
- `AdvancedMode=true` means Advanced presentation; `false` means Simple presentation.
- The first-run/default state is Simple (`AdvancedMode=false`); persisted user changes remain authoritative on load.
- `ModeText` is label-only (`ADVANCED` / `SIMPLE`).
- This mode is a presentation seam only. Strategy, fuel, PreRace, and pit/refuel calculations remain owned by the plugin/subsystems and must not be reimplemented in dashboard expressions.

## Fuel burn analysis popup integration
### Stable exports for dashboards
- `LalaLaunch.Fuel.Burn.DisplayAnalysis`
- `LalaLaunch.Fuel.Burn.Analysis.LastLap`
- `LalaLaunch.Fuel.Burn.Analysis.Avg3`
- `LalaLaunch.Fuel.Burn.Analysis.Avg5`
- `LalaLaunch.Fuel.Burn.Analysis.Avg10`
- `LalaLaunch.Fuel.Burn.Analysis.CurrentStint`
- `LalaLaunch.Fuel.Burn.Analysis.SessionAvg`
- `LalaLaunch.Fuel.Burn.Analysis.MaxObserved`
- `LalaLaunch.Fuel.Burn.Analysis.MinObserved`
- `LalaLaunch.Fuel.Burn.Analysis.RemainingLapsMin`
- `LalaLaunch.Fuel.Burn.Analysis.RemainingLapsMax`
- `LalaLaunch.Fuel.Burn.Analysis.AvgSampleCount`
- `LalaLaunch.Fuel.Burn.Analysis.StintSampleCount`
- `LalaLaunch.Fuel.Burn.Analysis.SessionSampleCount`
- `LalaLaunch.Fuel.Burn.Analysis.SampleCount` (compatibility alias of `SessionSampleCount`)

### Binding and consumption rules
- Bind the popup/page toggle through plugin action `LalaLaunch.BurnDisplayToggle`; `Fuel.Burn.DisplayAnalysis=false` means normal fuel-burn display and `true` means analysis display.
- Optional popup reset controls bind to `LalaLaunch.BurnAnalysisResetAverages`, `LalaLaunch.BurnAnalysisResetCurrentStint`, `LalaLaunch.BurnAnalysisResetSessionAverage`, `LalaLaunch.BurnAnalysisResetMaxObserved`, and `LalaLaunch.BurnAnalysisResetMinObserved`. The max/min reset actions are independent.
- Analysis values are plugin-owned fresh accepted-fuel-lap summaries across wet/dry. Dashes must consume them as published and must not rebuild lap acceptance, averaging, session counting, stint reset, extrema tracking, or remaining-laps range math in expressions.
- Use `AvgSampleCount >= 3` for Avg3 confidence colouring, `AvgSampleCount >= 5` for Avg5 confidence colouring, and `AvgSampleCount >= 10` when full-window Avg10 readiness matters. Use `StintSampleCount` for `CurrentStint` readiness and `SessionSampleCount` for `SessionAvg` readiness. Keep `SampleCount` only as the session-count compatibility alias.
- `RemainingLapsMin` is conservative (`current fuel / MaxObserved`); `RemainingLapsMax` is optimistic (`current fuel / MinObserved`). Both fail safe to `0.0` when their inputs are invalid or empty.
- This is an additive analysis/presentation seam only. Existing tactical fuel display and calculation consumers continue to use the existing canonical `Fuel.LiveFuelPerLap_Stable`, `Fuel.Refuel.*`, `Fuel.RequiredBurnToEnd*`, and `Fuel.Pit.*` families as appropriate.

## Dark Mode integration
### Stable exports for dashboards
- `LalaLaunch.Dash.DarkMode.Mode`
- `LalaLaunch.Dash.DarkMode.Active`
- `LalaLaunch.Dash.DarkMode.BrightnessPct`
- `LalaLaunch.Dash.DarkMode.LovelyAvailable`
- `LalaLaunch.Dash.DarkMode.OpacityPct`
- `LalaLaunch.Dash.DarkMode.ModeText`

### Consumption rules
- Bind dashboards to the `LalaLaunch.Dash.DarkMode.*` exports, not Lovely internals.
- `BrightnessPct` remains `0..100`.
- `Mode` contract is:
  - `0` = Off
  - `1` = Manual
  - `2` = Auto
- When Lovely override is enabled and available, dashboards should still trust the plugin export rather than probing Lovely directly.

## Expression hygiene
- Force floating-point math in SimHub expressions where scaling matters.
- Prefer simple thresholding over deeply nested expression trees.
- Avoid dash-side smoothing that masks the plugin’s own stable-vs-live contract.

## Logging alignment
Dash developers/support work can cross-check live visuals against plugin logs for:
- launch state changes,
- pit-entry assist activation / line / end events,
- message engine behavior,
- projection source changes,
- rejoin state transitions.

## Non-goals
Dashboards should **not**:
- recreate strategy math,
- own H2H selector logic,
- own launch or rejoin logic,
- bypass plugin visibility toggles,
- depend on undocumented internal state when a canonical export already exists.

## v1 documentation note
The v1 GitHub docs now present dashboards as the presentation layer across all systems. This page is the canonical technical companion to the user-facing `Docs/Features/Dashboards.md` page.

- Added additive `StrategyDash.*` V2 seam for pre-green dashboards (planning + grid/formation).
- StrategyDash phase contract is `0=IDLE`, `1=PRE GRID`, `2=GRIDDING`, `3=START READY`, `5=RACE`.
- `StrategyDash.*` remains publish-safe in race-running phase but is not the primary runtime contract; keep race-running widgets on existing `Fuel.*`, `Fuel.Pit.*`, `Fuel.Delta.*`, `Fuel.RequiredBurnToEnd*`, `Pit.FuelControl.*`, and boxed refuel latch seams.
- `StrategyDash.StartFuelAdviceText/StartFuelStatus` are owned by a dedicated start-fuel check (live fuel, then setup fallback only when pre-race/grid/formation fallback is allowed (`SessionState < 4`), else unknown) against `StrategyDash.StartFuelRequiredLitres` with a `1.0 L` tolerance; they are intentionally not mapped from `LalaLaunch.PreRace.StatusText`.
- StrategyDash pre-green helpers:
  - `StrategyDash.BurnPlanText` is a concise no-stop/grid helper (`BURN PLAN: NORM/SAVE/PUSH`, optional `/ LIVE` or `/ MEMORY`) so dashes can show useful burn intent when next-refuel is not applicable; `NORM` now follows DATA basis (`LIVE` vs `SAVED`), while `PUSH`/`SAVE` suffixes continue following DATA when the basis is clear,
  - `StrategyDash.NextRefuelDeltaLitres` is `requested refuel - StrategyDash.NextRefuelTargetLitres`, using the exact same burn/source/DATA basis as the target,
  - `StrategyDash.NextRefuelStatus` aligns to absolute delta (`<=0.5 OK`, `<=2.0 CHECK`, else ACTION).


## Fuel PROFILE provenance contract
When `Fuel.LiveFuelPerLap_StableSource` resolves to `Profile`, runtime numeric fuel burn consumed by fuel outputs is profile-backed for that condition; SimHub/DataCore fallback must not be used in parallel as numeric authority.

## Fuel Revamp Phase 3E — Dashboard migration design pass (no JSON edits)

Date: 2026-05-28

Design-only outcome:
- No dashboard `.djson` files are currently present in this repository working tree under `Docs/Dash Files/` (or elsewhere), so exact widget/formula-line replacement edits cannot be executed in-repo in this phase.
- Migration plan below is therefore a **pre-implementation checklist** anchored to canonical export semantics and the Phase 3D consumer findings referenced by task context.
- No plugin exports are removed/renamed in this phase.

### Phase 3E mirror/smoothing decision matrix
| Current export consumer | Role intent | Smoothing display-critical? | Proposed action | Replacement status |
|---|---|---:|---|---|
| `Fuel.LiveLapsRemainingInRace_Stable_S` | anti-flicker numeric/text display | Yes | Keep current usage until implementation validation proves equivalent visual stability | Defer migration |
| `Fuel.LiveLapsRemainingInRace_Stable` | stable numeric seam | Yes (stable) | Keep as canonical stable numeric seam where already used | No change |
| `Fuel.LiveFuelPerLap_Stable` | stable burn display and pacing basis | Yes | Keep as canonical stable burn seam | No change |
| `Fuel.LiveFuelPerLap_StableSource` | provenance/debug label | N/A | Keep helper usage for source text; do not replace with inferred dash logic | No change |
| `Fuel.LiveFuelPerLap_StableConfidence` | confidence/state gating | Usually yes | Keep helper usage for confidence colours/visibility gates | No change |
| `_S` mirrors (general) | display smoothing wrappers | Case-by-case | Migrate only where replay validation shows no flicker/regression | Conditional future |

### Safe future replacement rules (implementation-phase only)
- Prefer keeping `_Stable` over raw live exports for tactical fuel widgets.
- Treat `_S` fields as display helpers, not math authority; remove only if equivalent anti-flicker behavior is proven in replay/live validation.
- Preserve existing caution/warning thresholds, colour bands, and visibility timing during any property swap.
- Do not migrate or reinterpret canonical tactical/lifecycle families (`Fuel.Refuel.*`, `Fuel.RequiredBurnToEnd*`, `Fuel.Delta.*`, `Fuel.Contingency.*`, `Fuel.Pit.*`, `Pit.Box.*`, `RaceFinish.*`, `Race.EndPhase*`, `Race.LastLapLikely`).

### Per-dashboard migration checklist template (for later implementation)
For each `.djson` dashboard file:
1. Record widget id/name and formula path.
2. Capture old export reference and intended visual role (text/colour/visibility/gauge/control).
3. Propose new export only when visual equivalence is expected.
4. Validate across: pre-grid, formation, race running, pit entry, in-box, pit exit, final stint, surplus, deficit, contingency transitions, and finish/post-finish if touched.
5. Mark risk (`low/medium/high`) and keep compatibility export when risk is not low.

## Pit Stop Debrief bindings

Dashboard layout files are not changed by the Pit Debrief V2 refinement. Dashboards consume plugin-owned outputs only and must not recompute service delta, box delta, loss delta, exit accuracy, or summary text. `SummaryText` can update before `Valid` becomes true, but overlay visibility remains dashboard-owned; existing alerts overlays that key on `Valid`/`AgeSec` continue to show only finalized, latched summaries.

Alerts overlay contract:

- Visible when `LalaLaunch.Pit.Debrief.Valid == true` and `LalaLaunch.Pit.Debrief.AgeSec < 15`.
- Title: `PIT STOP DEBRIEF — STOP ` + `LalaLaunch.Pit.Debrief.StopIndex`.
- Body: `LalaLaunch.Pit.Debrief.SummaryText` (progressive while collecting, final-latched after `Valid`; format `ENTRY ... (Δ ...) | BOX ... (Δ .../PENDING) | SVC ... | STRAT Δ ...`, with no exit verdict text). The entry headline is performance-oriented from line time loss, while limiter/safety quality remains in debug fields and can be `POOR` when the line-speed compliance verdict was bad. Box delta uses Pit Debrief's repair-excluded basis (`repair-adjusted actual boxed elapsed - repair-excluded debrief service target`; positive slower, negative faster) and any finite valid value is shown regardless of magnitude; `Δ PENDING` means the completed source is unavailable, invalid, or not completed yet; preliminary box-entry target/elapsed evidence is not treated as a completed box delta. The debrief service target includes modeled fuel service, tyre service, and boxed-service overhead, but excludes optional and mandatory repair duration; served repair time is also removed from the elapsed side when repair-left evidence is available, so optional repair abandonment and waited-out repairs do not dominate the box-performance comparison. Repair context can still label the `SummaryText` box section as `BOX MAND REPAIR`, `BOX OPT REPAIR`, or `BOX REPAIRS`; `Pit.Debrief.Box.QualityText` remains the quality enum (`GOOD`/`OVERSHOT`/`MISSED`/`UNKNOWN`). Runtime `Pit.Box.LastDeltaSec` remains the separate repair-aware dashboard/popup seam (`target - actual`, positive quicker/better) and dashboards must not invert it to recreate `Pit.Debrief.SummaryText`.

Debug page fields:

- Entry: `LalaLaunch.Pit.Debrief.Entry.QualityText`, `LineTimeLossSec`, `DecelQualityText`, `LimiterQualityText`. `LineTimeLossSec` is a raw numeric export; debug pages should format it to two decimals for review.
- Box: `LalaLaunch.Pit.Debrief.Box.QualityText`, `MissedReason`, `StationarySec`. `Box.QualityText` is a quality enum (`GOOD`/`OVERSHOT`/`MISSED`/`UNKNOWN`); repair wording is only in `SummaryText`.
- Service: `LalaLaunch.Pit.Debrief.Service.FuelAddedLitres`, `FuelTargetLitres`, `RefuelDurationSec`, `RefuelRateLps`, `TyreChangeCount`. Treat nonfinite added litres as pending or unavailable. Only a measured zero represents no rise. Use `Fuel.Pit.AddedSoFar` for live gauge progress.
- Timing: `LalaLaunch.Pit.Debrief.Timing.PredictedTotalLossSec`, `ActualTotalLossSec`, `LossDeltaSec`, `LossSource`.
- Exit: `LalaLaunch.Pit.Debrief.Exit.PredictedPositionInClass`, `ActualPositionInClass`, `PositionDelta`, `AccuracyText`.


## Pit Debrief diagnostics note

Pit Debrief box/fuel diagnostics are SimHub log-only source traces. They add no dashboard JSON/layout contract, no new exports, and no regrouping. Box target modeling uses the frozen current-stop latched tyre count, so confirmed fuel-only stops must not carry stale/default 4-tyre timing and real tyre stops are not overwritten by in-service flag clear-down; the 4-tyre fallback is retained when tyre-service evidence is unavailable before service. `Pit.Debrief.Service.FuelTargetLitres` remains debug/readout-only and preserves positive requested-add evidence through normal refuel completion/reset or deselect when positive fuel movement exists and added fuel is within the completion-tolerance window, while still clearing explicit in-box refuel-cancel before natural completion and true no-refuel/pre-flow cancel cases.

## Dash Control actions
Dash Control binding actions include `LalaLaunch.DarkModeBrightnessDecrease`, `LalaLaunch.DarkModeBrightnessIncrease`, `LalaLaunch.ShiftAssistToggle`, `LalaLaunch.StrategyContingencyAdd1L`, and `LalaLaunch.StrategyContingencyRemove1L`. The brightness actions adjust the same `Settings.DarkModeBrightnessPct` value used by the Settings -> Dashboards brightness slider in 5 percentage point steps, clamp to the slider's `0..100` range, save settings, and leave Dark Mode Off/Manual/Auto and Lovely True Dark ownership semantics unchanged. Shift Assist delegates to the subsystem enable setting and notifies the Profiles checkbox ViewModel. Strategy contingency +/- are litre controls: they switch the planner to Extra Litres mode when needed, keep the existing numeric value, then apply +/-1L through the Strategy planner property path.
