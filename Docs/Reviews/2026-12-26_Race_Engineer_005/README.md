# ENGINEER 005 — Local Fuel, Burn and Pit Reserve Management

**DRAFT HOLD · [#1030](https://github.com/Lalabot77/LalaRaceAssist/pull/1030) · offline Cloud · 26 December 2026**

[Transaction analysis and diagram](Decision.md) · [Operator steps](../../Features/Race_Engineer_Guide.md#confirm-fuel-by-touch) · [Property and action contract](../../Internal/SimHubParameterInventory.md#005--engineer-fuel) · [Subsystem](../../Subsystems/Race_Engineer.md#005--local-fuel-transaction) · [Illustrated v0.4 with addendum](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_005.pdf)

## Visual review

|Screen|Vertical comparison|Individual PNGs|
|---|---|---|
|09 · Estimated fuel and stint|[v0.4 reference and 005](09-compare.png)|[Normal](09-normal.png) · [Overdue](09-overdue.png)|
|10 · Update fuel and burn|[v0.4 reference and 005](10-compare.png)|[Inherited](10-inherited.png) · [Local](10-local.png) · [Dirty](10-dirty.png) · [Restricted](10-restricted.png)|

Each comparison starts with the historical 003G illustration used by 003H on pages 12–13. Written decisions govern. The new panels are **offline projections** using native geometry, packaged Roboto, fictional text, schematic shared clock, RETURN and Gap Trend. The footer sits outside the 1200 × 800 design. The ordinary shared alert is assumed acknowledged on the overdue example. These images cannot establish binding execution, font metrics, overlay priority or touch behaviour in SimHub.

Regenerate with `python3 -B Tools/Test-Engineer005.py --render` at the repository root with parent history, ReportLab 4.4.9 and PyMuPDF 1.26.6. The [original 003H PDF](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.pdf) remains intact. The 24-page edition adds three comparison pages. Two renders produced the same eight PNGs and PDF. Checked the individual compositions, comparison strips, page renders and PNG metadata. [Checksums](SHA256SUMS).

## State and compatibility

* Use the dashboard and DLL from one revision. One Engineer session lock protects both editors. Time and distance continue between actions. Enter or leave a field to finish a keyboard edit. The displayed revision must still match. A tablet opens a revision with OpenFuel. A successful tap advances it. A competing edit, lost freshness, role/subject or capacity change can require reopening. RETURN and WIDGETS release the tablet token without discarding the working observation. A camera change alone confers no authority.
* Native triggers carry neither a device identity nor a unique delivery ID. Consume at most one fuel edit per published frame. Wait for feedback before another tap. A duplicate confirmation cannot stamp a later reading during the same opening without a new edit. Reopen to report again. Delayed duplicate adjustments across fresh frames are indistinguishable from intentional taps. Two physical tablets and real callback sequencing need acceptance. No independent timer or new telemetry poll.
* Without measured fuel, start an unknown quantity through WPF. Enter the rate first if also unknown. Never seed an adjustment from a guessed empty tank. Reject negative, nonfinite and over-capacity edits where capacity is known. Keep genuine measured zero. No measured amount can be edited into a report from the new controls. Historical Last Confirmed and current Fuel remain distinct. A newer measurement supersedes a pending quantity. Active visits and invalid progress lock the editor.
* An older dashboard sees a read-only compatibility preview. Its draft adjustment and Apply actions cannot mutate the new transaction. Its Cancel only closes the compatibility snapshot. An older DLL lacks new edit actions and readiness. Do not rely on mixed displays. The existing plugin AssumeFull remains separate. Never send a command from a fuel control.

## Storage and shared decisions

The existing schema 1 event stores legacy report quantity, observation time and burn on explicit confirmation. A new working quantity, rate, pending report and original lap/progress stay in memory. An ordinary save can advance the operations revision but cannot turn an edit into a report. Preserve the existing clean event key, clock, history, corruption and queued restore checks. No invented lap on cold read. No separate file, migration pass or automatic schedule rewrite.

A missing or null PitReservePercent means inherited. Zero is explicit. Reject off-grid or out-of-range records. Reset removes the value. The override follows the in-memory event through driver changes. A new event instance starts inherited unless qualified storage restores it. Recheck on reconnect or restart. Only the synthetic fixture binds AdmitReserve and RecoveryAuthority. The adapter supplies neither. Without admission, no new reserve write runs and no later ordinary save copies a volatile override. A protected record waits for qualified restore. Replay remains memory-only.

|Boundary|Required evidence and remaining dependency|
|---|---|
|Reserve edit, reset and ordinary saves|Prepare the ordered snapshot, check primary identity and compare event store, local revision, fraction and original epoch. The fixture admits a bound write or denies it. A later epoch cannot retry an expired change. Keep the guard on ordinary saves even after reset. Unsaved is not durable.|
|Checkpoint, retirement, replacement, recovery Apply and Undo|Retain 004A validation, revision and supersession. A protected snapshot also passes reserve admission. The existing recovery and replacement lock order is unqualified. Keep operational recovery disabled.|
|[026A](https://github.com/Lalabot77/LalaRaceAssist/pull/1027) at 03c2c694 and [026B](https://github.com/Lalabot77/LalaRaceAssist/pull/1029) at d21645ce|A final Boolean read cannot authorise a later replacement. [026C owner decision](https://github.com/Lalabot77/LalaRaceAssist/blob/d21645ceafaf8899e6f5298c43426f1ae1c0af65/Docs/Subsystems/Recovery_Authority.md) requires single-use irreversible admission serialised against withdrawal after flush, original instance/interval, operation ID and destination, both ages, validated restore and revision, exclusive storage, filesystem work outside telemetry locks and reconciliation on restart. Withdrawal before admission vetoes. An admitted transaction may finish after withdrawal. Passive ReadFor is insufficient. The synthetic seam cannot qualify those guarantees.|
|[024A #1020](https://github.com/Lalabot77/LalaRaceAssist/pull/1020), [025C #1025](https://github.com/Lalabot77/LalaRaceAssist/pull/1025), [024B #1028](https://github.com/Lalabot77/LalaRaceAssist/pull/1028)|Reviewed 20f7687c, cc3d5190 and fce58807. No integration. Fuel Model owns finite unrounded capacity and validated restrictions. The parent adapter cannot attest restriction provenance. Treat its capacity as advisory only. Unknown leaves capacity-dependent service unavailable. Never promote held, assumed-unrestricted or degraded evidence to command permission. No command ticket or authority reuse.|
|[020A #1022](https://github.com/Lalabot77/LalaRaceAssist/pull/1022) at e536e2df|No Fuel.Guidance dependency. A future consumer needs READY, matching positive bracketing revisions, independently qualified freshness, subject, family and validity. Keep Current, WillAdd and Plan separate from actual delivery. Actual minus target requires comparable observed L/lap on the same basis. Manual, profile and stable guidance alone cannot supply it. Keep dashes until qualified, then red positive and green negative. No 020B or detached #929 optimisation.|

## Verification

1. **Compilation** · `python3 -B Tools/Test-EngineerCloud.py --compile-view` passed on SDK 8.0.428 with matching WindowsDesktop reference pack 8.0.34. C# 7.3 source slices, generated InitializeComponent and BAML, zero warnings and errors. An initial 8.0.28 pack did not resolve. No Visual Studio MSBuild.exe, licensed assemblies or full .NET Framework 4.8 Release / Any CPU solution build here.
2. **Automated logic** · 881 Engineer, 64 CarSA, 29 Messaging and all 61 original separate-process cases passed. 118 additional process checks passed, split into working 91, save 5, restart 3, expiry 7, reset 4 and recovery advice 8. Only disposable data. Driver source checks returned 21 passes and six known #942 cases. 14 dashboard-contract unit tests passed. Full Strategy, 240 H2H guards, native NCalc, 23 Driver/Strategy expressions and Windows WPF interaction tests require the Windows installation. Preserve those gates.
3. **Static and integration** · 496 referenced RE properties and 23 actions. Property Snapshot list reviewed: yes, LalaLaunch.ResolvePropertySnapshotGroup routes RE.* to CarOppH2H. No new logging. `python3 -B Tools/Test-Engineer003F.py` passed 256 JS sites, 199 assertions and 76 touch intersections. The two new intersections are reserve steps. `python3 -B Tools/Audit-Dashboard.py "Dash Files/Lala-Race Engineer.simhubdash"` and `python3 -B Tools/Test-Engineer005.py` passed. Only the root djson differs. Screen IDs, routes, non-content navigation geometry, 16 other screens, widgets, fonts and licensing preserved. Balanced formula delimiters and registration checks cannot prove host evaluation.
4. **Licensed SimHub** · NOT PERFORMED by direction. No installation, host access, deployment, runtime allocation, playback or connected testing.

|Control|Result|
|---|---|
|60 L, ten laps at 3.20, change to 3.10|28.0 L immediately and 24.9 L after one more lap. Also tested fractional rate reversals, 100 paired changes and a changing inherited rate.|
|48 L report, two decrements|46 L working with revised reach. 48 L and original age retained.|
|25 L at 3.00, half a lap before confirmation|23.5 L current, 25 L original at progress 11.5, lap 12. Reminder false at 1199 and true at 1200 session seconds.|
|0, 5, 10, 15, 20, 25, 30% at 3.20|0.00, 0.16, 0.32, 0.48, 0.64, 0.80, 0.96 L. Changing inherited 12.5% to 17% cannot change an active override.|
|Daytona recovery|[004A baseline](../2026-12-26_Race_Engineer_004/004A.md) retained including one gap, five unverified deadlines, +104 s at 0435Z, shortfall, following range, queued withdrawal, undo and service progression. Changing local reserve vetoes queued recovery while leaving report age and future reserve alone.|

Superseded expectations are confined to the fuel editor. Four Preview entries and two Cancel exits now open and close input without undo. Legacy draft adjustment tests assert rejection. The moving wrap uses two 0.05 decrements for the previous 0.10 change and still expects 24.38 L. The Windows keyboard fixture now settles 0.25 lap at 3.19 before adopting 3.20, giving 36.4525 L instead of 36.45. The numerical AssumeFull check and other 004A results remain unchanged.

## Native acceptance checklist

- [ ] After separate allocation, verify the paired DLL and dashboard identity, then run Release / Any CPU and the Windows Engineer, dashboard, view, Strategy and Driver controls. Check expression logs, tablet fonts, units, bounds, portrait scaling, dark mode, targets and active mode indicator.
- [ ] Try every entry, both exits, stale and rapid presses, two editors, two displays, Enter, lost focus, missing quantity and invalid input. Verify amber, missing/overdue reports, genuine zero and source withdrawal. Repeat with camera changes and substitutions.
- [ ] Check BOX before fuel before traffic, dismissal, automatic pit entry/exit and Rejoin masking. Test the 76 intersections, edges, centre, inactive and active. Confirm independent driver operation, no spurious commands, actual service evidence and no schedule edits.
- [ ] After CORE qualification only, exercise both withdrawal orders, first write, ordinary saves, restore, cold restart, changed event/team, interruption, failed replacement, undo, two consecutive visits and reconciliation. Keep #902, #903, #904 and #932 open.

## Checkpoint and rollback

Branch `codex/900-engineer-005-local-fuel`. Source through `a4e406dde730fc1036248ac2c6a217288ca26b98`. Review assets at `bf8df4368b727dd1b8df2a40bf8125b6fc7b856d`. Final documentation head and tracker receipt on [#1030](https://github.com/Lalabot77/LalaRaceAssist/pull/1030) and [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881). Main observed at a0c7a37041b4a420c2621bf3f466c76e8a8524d4.

|Retained candidate|Verified revision|
|---|---|
|#956 HOLD|24f3e4afa54f6ecec7eda64531517e2d3df04393|
|#968 HOLD|46c822d552b8cf98435c49c92ca9419244d6be71|
|#1014 HOLD|8ed026227b460c536557825be3195dc8500252b7|
|#1026 HOLD · parent and rollback|7145d3e11ecff49ad847b064c2023405f91d0a43|

Withhold #1030 to retain #1026 on `codex/900-engineer-004-recovery`. No installation to reverse. If later commissioned, preserve event, backup and pending files before reverting to the matched parent pair. Parent dashboard SHA-256 096bb0fa6b946ea66853847ab5a5cf8749c75a76dbcd527f16d70eb3ac9cc3d9. Never open protected synthetic files in an older writer. Keep #985 historical only. Retain ENGINEER 002–005 for pending review. No production acceptance, release or Daytona decision.
