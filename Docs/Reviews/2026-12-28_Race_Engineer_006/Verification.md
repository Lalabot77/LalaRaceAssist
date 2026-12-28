# ENGINEER 006 · Source, dependencies and verification

**Cloud · #1041 · OWNER REVIEW / HOLD** · [Mobile index](README.md) · [Field and action inventory](../../Internal/SimHubParameterInventory.md) · [Subsystem](../../Subsystems/Race_Engineer.md) · [Maintenance](../../Features/Race_Engineer_Dash_Studio.md)

The reviewed parent and rollback is [7610a58e45d10063db2c736db2311f69dd7383f4](https://github.com/Lalabot77/LalaRaceAssist/commit/7610a58e45d10063db2c736db2311f69dd7383f4). The dependent chain is #956 → #968 → #1014 → #1026 → #1030 → #1041. Production was a0c7a370 at preflight. Retain all candidates. Use the matching parent plugin and dashboard together for any separately authorised rollback. No deployment took place.

The [003E catalogue](../2026-12-23_Race_Engineer_003E/Matrix.csv), [003H matrix](../2026-12-26_Race_Engineer_003H/Matrix.md), [004A review](../2026-12-26_Race_Engineer_004/004A.md) and [005B evidence](../2026-12-28_Race_Engineer_005B/README.md) establish the earlier boundaries. The design ZIP matched `832a6e28380206739b2667e9ca7b295437c6db10576fd1297dd03a938e0dfa7f`. Nine internal hashes passed. 003G remains historical. No owner screenshot is embedded in the dashboard.

## Function and evidence matrix

|Class|Source and consumer|Boundary and follow-up|
|---|---|---|
|A · existing|EngineerContext binds the team and current driver. EngineerSession owns entry, stint and exit. EngineerOperations supplies PitLap, PitDuration, service actions, selected bands and the existing request limit.|Exercise camera changes, lost role, separate visits between display ticks and one active editor. Preserve Enable, DismissPit, Follow and manual attestation.|
|B · local|[EngineerPit](../../../EngineerPit.cs), EngineerOperations and EngineerDisplay publish request, fit, warning, visit and receipt fields. The root and EngineerStop own presentation. REVisit selects planning or active rows.|All service changes go through CommitOperation. Test whole litres, stale SET, conflicting keyboard input, explicit zero, bulk selection and revision invalidation. No shared setting, message engine or command changes.|
|C · fuel and service|CaptureEngineerInputs reads Fuel Model raw capacity with an explicit supported restriction and current driver measurement. StintFuelMath supplies reach. PitServiceTimeModel supplies sequential, IMSA simultaneous or NEC-adjusted timing.|Reject missing, held, override, sub-minimum and over-cap evidence. Current tank space never substitutes for entry space. Test fractions and percentages, widened Single versus Double, measured zero, full, excess, rate loss, transition and overhead. A 12 L opening with 20 L requested at 3 L/s takes 4 s. No space remains.|
|C · vehicle|PlayerTireCompound 0/1, FastRepairsLimit and FastRepairUsed require the matched driver. Count is separate from eligibility. An explicit unlimited string is display-only. TrackWetness 1 and 4–7 decide dry and wet. Only absent or NA may fall back to positive WeatherDeclaredWet.|Driver and Strategy packages compare declared wet with PitSvTireCompound or PlayerTireCompound in red on yellow. Engineer compares its local selection instead. Moist, damp and invalid codes stay undecided. Verify both directions, acknowledgement, five-second expiry, correction, withdrawal and re-entry.|
|C · visit|PitObservation, PitEngine.PitStopElapsedSec, explicit stall state and the witnessed stint supply lane and box durations. Driver PitRepairLeft and PitOptRepairLeft are independent. CORE 022 alone fills the matched stint net value.|Check lane-only, repair-only, role loss, missed-box codes, stall interruption, two current zeroes, substitution and summary expiry at ten session seconds. A fresh alert retires the band. Unknown work cannot turn green.|
|C · active exit|Opponents supplies an active player snapshot. Require current matched class rows, native rank, in-pit player identity, driver, session time remaining above 120 s and a new snapshot object. Match each rival number, user and class separately. Use the existing positive exit estimate only with that cycle.|Check a stale or repeated snapshot, suppression, class change, league mismatch, new visit, roster replacement and wrong subject. Signed change is current minus predicted rank. Exit rank uses the current native class position. CarSA Track slots supply live physical gaps across classes. They do not predict future merges.|
|D · shared contracts|[CORE 024D](https://github.com/Lalabot77/LalaRaceAssist/tree/ff5b0a0be57b82d6295ae1334b06a10431cb10d1/Tools/PitMax024) and [STRATEGY 020A](https://github.com/Lalabot77/LalaRaceAssist/blob/e536e2df9a1e503112763a59a75e2820411c6919/Docs/Subsystems/Strategy/DASH_003_Fuel_Contract.md) were inspected separately. Neither is incorporated. No Fuel.Guidance consumption on this parent.|Before integration test unchanged positive revision around READY, source, subject, restriction provenance and withdrawal. Keep Current, WillAdd and Plan distinct. No MAX permission follows from planning. Leave delivery detection to 020B, transport and admission to CORE 026, detached optimisation to #929 and shared stop counts to #919.|
|D · planning forecast|The player model has no detached same-team service override. Screen 11 comparison stays unavailable.|Opponents must accept both horizons, match local service assumptions and return a qualified identity without touching the active predictor. Test two plans against the same field.|
|E · vehicle and service evidence|No verified tyre-age history, per-car ABS/TC mapping, front-bias scale, optional request or observed tyre progress contract. The parent supplies no all-work completion feed. No scalar substitution for crew or spotters.|Witness a tyre change, unchanged stop and multiple compounds. Compare each setup with cockpit values including zero. Confirm actual selection versus remaining time. Feed verified required work and individual completion, then withdraw one, interrupt or change driver. Green is a synthetic contract state only. Test each crew role and camera under #903.|

## Independent persistence reconciliation

Keep #1034 OPEN and [#1040 at b46a727b](https://github.com/Lalabot77/LalaRaceAssist/blob/b46a727b7dac56ca2394896f6eea4d61260d45cc/EngineerStore.cs) separate. No journal, writer, storage migration, automatic Follow restoration or production recovery admission was added. 004D remains on HOLD pending separate Windows allocation.

Reconcile EngineerOperations.cs, EngineerSession.cs, LalaLaunch.cs, LaunchPlugin.csproj, Tools/EngineerRegression.cs, Test-Engineer.ps1 and Test-EngineerCloud.py explicitly, along with the shared guide, README, indices, inventories, status and changelog. Preserve 004C store extraction and its existing operation ID and interruption protections. PreserveOperations rejects changed Max, Add, Compound, Previous, TearOff or Repair at equal revision. Verify each edit, unchanged repeat and atomic bulk transition against that writer. Keep working fuel detached, confirmed progress intact and reserve inheritance distinct from local zero. PreserveDecision guards the visit, run, request, basis, assumed evidence and correction revision independently. The live overlay edits no decision. Re-run legacy backup, spent ID, lost primary, NTFS interruption, recovery preview materiality and Follow controls on a separately reconciled branch.

## Offline verification

|Level|Parent → candidate|
|---|---|
|Compilation|Cloud SDK 8.0.428, C# 7.3 Release isolated model and WPF BAML plus generated InitializeComponent passed twice with zero warnings and errors. The live adapter, installed assemblies and full .NET Framework project are outside this fixture.|
|Logic|1,060 → 1,157 Engineer assertions, 182 → 182 process checks, 64 → 64 CarSA, 29 → 29 Messaging, 21 → 21 Driver passes. No new failures or skipped cases in those runs. Six unchanged #942 lower-level transitions are known observations.|
|Static and integration|504 → 567 RE properties, 40 → 60 actions. 263 → 261 packaged JS sites, 199 → 201 assertions. 94 → 149 source intersections in [Rejoin.csv](Rejoin.csv) are proposed touch probes. 14 dashboard contract tests passed. Native archive CRC, 18 IDs, 15 unaffected screens, navigation, unchanged widgets except EngineerStop, remaining member bytes, two fonts and notices checked. 15 projections and modal/overlay states passed the offline expression subset. 005B retains 20 cases and 81 combinations on its pinned endpoint. Property Snapshot list reviewed, yes. RE.* remains in CarOppH2H.|
|Manual licensed runtime|NOT PERFORMED by direction. No UKSIM or laptop access, import, replay, deployment, tablet or connected observation.|

**Inherited finding.** Test-EngineerIntegrity.py compares the historical Package 2 member list with 55759373 and already fails “Archive membership or CRC” on 005B. The archive CRC passes independently. Keep that historical test intact. Test-Engineer005.py now checks its exact endpoint and Test-Engineer006.py compares this archive with that endpoint. The 003F JS fixture retains the original player-only branch for the older definition and now tests independent visit time, including a frozen final box.

Run from the repository root with the SDK, WindowsDesktop targeting pack, Node and Python available.

```sh
python3 -B Tools/Test-EngineerCloud.py --compile-view
python3 -B Tools/Test-Driver.py
python3 -B Tools/Test-Engineer005.py
python3 -B Tools/Test-Engineer003F.py
python3 -B Tools/Test-Engineer006.py
python3 -B Tools/Audit-Dashboard.py "Dash Files/Lala-Race Engineer.simhubdash"
python3 -B Tools/test_dashboard_contracts.py
```

Product commits 7585c9f4, e4210b9a, 432eba8e, 6c9f42fc, c1a82ff2 and c41692f8. Dashboard SHA-256 `4cef65f16e7a6e9e07b1a36cc5731721c9d24da173feb00ae3d1d3649c61878f`.

## Remaining qualification

1. Locate Visual Studio MSBuild.exe on an allocated Windows host. Rebuild LaunchPlugin.sln Release Any CPU, .NET Framework 4.8 and C# 7.3. Run Test-Engineer.ps1, Test-EngineerDashboard.ps1 and Test-EngineerView.ps1 with the matching dependencies. Check licensed NCalc, including absent fields, zeroes and combined alert conditions.
2. Import the paired archive under the approved host procedure. Inspect native Roboto fit, conditional groups, foreground RETURN, summary transparency, Gallery and widget scale restoration. Touch centres and corners on WPF and tablet. Repeat rapidly with Rejoin, simultaneous alerts, two clients, keypad cancellation, interrupted navigation and toggling Automatic Pit. A native button has no device or delivery ID. Verify single delivery for toggle presses.
3. Under separate runtime authority exercise the entry, stall and exit sequence continuously at 1×, alert pre-emption and repeated callbacks, a distinct second visit and driver substitution. Compare CORE 022 fuel, box and lane observations independently. Verify crew access live. Preserve all production holds and await technical and visual decisions.
