# C ENGINEER 004H — Authority Loss and Monitoring Continuity Correction

**Cloud offline · dependent draft · technical review only · 1 January 2027**

[Windows finding on #1059](https://github.com/Lalabot77/LalaRaceAssist/pull/1059#issuecomment-8291177962) · [withdrawal evidence on #1034](https://github.com/Lalabot77/LalaRaceAssist/issues/1034#issuecomment-8291038194) · [full 004G qualification](https://github.com/Lalabot77/LalaRaceAssist/tree/c634958871729897cfe88d72a48e4de098ca52a7/Docs/Reviews/2027-01-01_Race_Engineer_004G) · [lifecycle](../../Subsystems/Race_Engineer.md#004h--authority-loss-and-monitoring) · [operator response](../../Features/Race_Engineer_Guide.md#when-history-is-held).

The isolated branch starts at #1059 `140dc67c8bdb122a5523ff788214c3cdff6d2e7b` over #1040 `b46a727b7dac56ca2394896f6eea4d61260d45cc`. No #1041 ancestry beyond the common base. Main `1946bf3d` and approved DEV `45f21c85` remain separate. 004G adds evidence and tools to the exact parent. Its product is unchanged. Keep #1034 open, #1059 on draft hold and 004J performance work separate.

## Reproduction and correction

The unchanged product reproduced the Windows observations before editing. [All 28 comparisons](Observation.csv) use synthetic driver and team observer sessions with 600 counted callbacks per row. The opening sample, stale input and subsequent restoration or event-switch checks are outside the count. The controller compares every original row with the pinned Windows CSV. A passing negative control reproduces the defect.

|Input|004G Windows and portable baseline|004H portable|
|---|---|---|
|Protected zero or explicit reset only, no grant|Six rows at 0/600, including switch and later restoration. Direct context was valid.|Six at 600/600. Reserve held, inherited advice and no historical adoption.|
|Adopted recovery, withdrawal before callback 60|Both roles stopped at 59/600 while storage said Local.|600/600 each. Recovery required and partial live observation from callback 60.|
|Adopted zero, same withdrawal|600/600 but protected 0% and 0 L survived.|600/600 each. Local 0% through 59. From 60, inherited 10% × 3.20 L/lap = 0.32 L.|
|Independent START, same withdrawal|600/600 each.|600/600 each. No additional installation or automatic Follow.|
|Empty, ordinary, cold recovery, cold START, missing or damaged proof, competing lock, operator hold|Remaining 16 rows at 600/600.|All retained, including their distinct storage states.|

**E1.** EngineerSession.Loaded returned false for a completed reserve-only read lacking permission, leaving that task in place. Each Update exited before publishing the independent session. An adopted recovery with a withdrawn grant called Suspend and returned on every callback because the same checkpoint remained attached. The held read now releases the observation path. Requalification reads the store again and checks the same transaction and current eligibility. A revoked, previously adopted event loses its writer and live association. The replacement monitor can progress in the same callback.

**E2.** The protected reserve epoch guarded writes. EffectiveMargin still preferred the copied override after that interval ended. A local zero has a value, so it continued to win over the independent setting. Adopted state is now bound to its grant. Withdrawal withholds dependent reads, invalidates old actions and clears the protected source, recovered schedule and service assumptions. On fresh inputs the existing calculation runs again. A missing independent burn leaves litres and reach unknown. At 32.1 L and 106 s/lap, the separate boundary case moved reach from 10 to 9 laps, pit lap from 11 to 10 and remaining time from 1,060 to 954 seconds. Both roles check the new Overview text.

**Scope.** EngineerSession owns the lifecycle and held read. EngineerRecovery binds the grant and tracks recovered schedules. EngineerOperations and EngineerDisplay gate guidance. EngineerPlan and EngineerHistory close Follow and annotation paths on a held monitor. EngineerView.xaml.cs withholds the affected presentation. No store or continuity implementation, schema, registration, host, dashboard or shared setting changed. The [existing process fixture](../../../Tools/EngineerRecoveryCases.cs) now asserts observation during a hold, fresh proof before adoption and separate validated setup after revoked requests.

## Repeat the portable checks

Use clean detached evidence trees at 004D `56fa17f81bae70471367eb96c328165f7fce34de` and 004G `c634958871729897cfe88d72a48e4de098ca52a7`. Supply the SDK and WindowsDesktop reference pack used by the [004F1 tools](../2027-01-01_Race_Engineer_004F1/README.md). Run from this candidate in separate processes. The [controller](../../../Tools/Engineer004H/run.py) uses the original 004G Observe fixture and the existing isolated projection. For the candidate it replaces the defect expectations, waits for a fresh proof read and adds per-frame assertions. The [additional cases](../../../Tools/Engineer004H/Checks.cs.txt) use the same disposable writer probes. No real event folder or host is required.

```sh
export DOTNET_TieredPGO=0
python3 -B Tools/Engineer004H/run.py ../evidence004d ../evidence004g --before
python3 -B Tools/Engineer004H/run.py ../evidence004d ../evidence004g observe
python3 -B Tools/Engineer004H/run.py ../evidence004d ../evidence004g extra
python3 -B Tools/Test-EngineerCloud.py --compile-view
python3 -B Tools/Engineer004B/test.py
python3 -B Tools/Engineer004F/check.py ../evidence004d
python3 -B Tools/Engineer004F/station.py
python3 -B Tools/Engineer004F1/run.py ../evidence004d cases cuts separation
python3 -B Tools/Engineer004F1/run.py ../evidence004d performance
```

## Verification by level

**Compilation.** The isolated Release projection and WPF markup check passed with SDK 8.0.419 and WindowsDesktop references 8.0.25, including generated EngineerView, InitializeComponent and BAML. Zero warnings or errors. The project still specifies .NET Framework 4.8 and C# 7.3. Visual Studio MSBuild.exe was unavailable here.

**Automated logic.** 12,118/16,800 session publications before, 16,800/16,800 after. The corrected fixture checks current driver and clock, rank, traffic, race countdown, current stint, effective reserve and measured zero. It includes camera movement at 120 and 480, driver substitution at 360, a stale callback, reconnect and event changes. All 28 negative and positive comparisons matched the original Windows rows before correction. The new assertions also check the previously silent guidance fault.

|Suite|Portable result|
|---|---|
|[Additional lifecycle checks](Additional.csv)|732 checks across 27 cases × two roles. Protected zero, nonzero and reset, untouched inheritance, monitor-only edits, proof change, grant change during read, local zero, working input, missing rate, derived range, detached original, recovered plan, START with and without marker, provider replacement, identity, disconnect and repeated cycling.|
|Admission boundary|Pending withdrawal produced no installation or receipt. Withdrawal after admission or after replacement preserved one effect and one receipt, with no publication into the new monitor. Both roles retained Unsaved for an outstanding operation.|
|Core and process regressions|1,065 Engineer, 183 across 17 process phases, 64 CarSA and 29 Messaging checks passed.|
|Original storage|45 interruption points, 31 additional checks, 960 confirmations and two sets of 67 legacy pairs. Each set had 20 positive controls and zero conflicting exposures.|
|Restoration|All 38 [Apply cuts](../2026-12-30_Race_Engineer_004F/Cuts.csv) matched. Existing restoration holds, revision, replay, service, retirement, competing owner, stale queue and ticket controls, 13 portable faults and the separate station path check passed. The deliberate rollback of both domains still allowed Return.|
|Independent START|179 checks across 18 phases. All 38 [first-write cuts](../2027-01-01_Race_Engineer_004F1/Cuts.csv) matched and 11 separation mutations held. The workload reconciled 1,026 commits for 512 reporting cycles plus observation and queued operations. This is a functional comparison only.|

**Repeatability.** During overlapping runs an Apply setup could not queue, a reserve edit failed its setup and a START delivery cut was never reached with zero admission attempts. The affected suites were repeated separately without changing freshness, writer checks, eligibility or timeouts. Record the concurrent failures as a remaining qualification risk. No causal timing claim follows from the reruns.

**Static and integration checks.** Seven production files already in the project, 21 unique WPF click/change handlers, changed Markdown links, scope and whitespace checked. Property Snapshot list reviewed: yes. LalaLaunch already groups RE.* in CarOppH2H. 504 RE properties and 40 actions passed the archive audit. Test-Engineer005 covered 20 states and 81 flag combinations. Test-Engineer003F passed 199 assertions over 263 packaged JS sites and checked 94 intersections. Test-Driver retained 21 passes and six known #942 findings.

**Known exception.** Test-EngineerIntegrity still exits 1 on historical archive membership or CRC. Direct ZIP tests passed. The unchanged candidate archive has 34 entries, one MsgCxPressed gate and three Rejoin bindings. Approved DEV has 12 entries and lacks those bindings. The pinned 004G package comparison reproduced #1072. No archive was substituted.

**Documentation.** Both operator-facing and internal impact. Updated the crew guide, quick references, subsystem, development changelog, inventory, tooltip and logging notes, status and programme register. Root CHANGELOG.md stays unchanged because no release is being prepared.

**Manual SimHub.** Unrun. No install, deployment, connected session, operational grant or integration. No owner acceptance implied. The host lacks a qualified CORE authority provider. Synthetic checks cannot establish native durability, the actual UI experience or provider correctness outside observed callbacks.

## Disposition and Windows work

Keep the correction on draft hold for technical review. Preserve 004G as the failing comparison. The Cloud result does not change the Windows RED disposition. No UKSIM allocation, integrated authority, connection, deployment or merge follows from this task. Carry the complete [004G handover](https://github.com/Lalabot77/LalaRaceAssist/blob/c634958871729897cfe88d72a48e4de098ca52a7/Docs/Reviews/2027-01-01_Race_Engineer_004G/Handover.md), [004F1 requirements](../2027-01-01_Race_Engineer_004F1/Windows.md) and [004F requirements](../2026-12-30_Race_Engineer_004F/Windows.md) forward. Specifically require the following under separate authority.

1. Verify the exact dependent SHA and diff. Use Visual Studio MSBuild.exe for a clean Release / Any CPU build, verify the x86 .NET Framework 4.8 output, C# 7.3, generated WPF/BAML and DLL identity. Run the unchanged 004G control on the old build and adapt the qualification harness to the new product and assertions. Keep the original failed Confirm invocation and verify the corrected four-argument adapter separately.
2. Repeat all 28 × 600 observations and both roles for each additional case. Check the withdrawal frame, stale callbacks, callback gaps, between-frame reads, missing progress, camera, relief driver, event, epoch, generation, provider restart and reconnect. Extend every storage state across load, loss and restoration. Check both reserve sources, measured zero, unknown burn, fresh reports, drafts and all dependent advice. With a genuinely qualified CORE 026 provider prove authority expiry and revocation in callback order. A synthetic grant cannot qualify the host.
3. Exercise compiled WPF with focus, keyboard, scaling and long names. Confirm both history statuses, unavailable fields, source labels, partial coverage, service visibility, cleared schedule, invalidated previews and Undo. Run START with and without an original, detached alignment, repeated gaps, UTC rollover and clock skew, explicit RESUME and prospective Undo. Compare archives and later deadlines.
4. On private local NTFS repeat 45 + 38 + 38 cuts, both legacy passes, 96 native interruption trials, 13 portable and 19 native faults and 64 parked trials. Extend both slots to the full restoration and duplicate matrices, competing owners, delayed I/O, first Move and Replace, interrupted enrolment, receipt completion, withdrawal and shutdown before and after admission. Include advancing 600-frame loads. Prove a positive real LocalApplicationData write and cold reopen in a disposable profile. The earlier denied attempt remains unresolved.
5. Keep 004J separate. The 004G Windows burst P95 of 1,145.44 ms exceeded the provisional 100 ms target. Repeat matched continuous and interrupted workloads, 2,048 or more confirmations, 18,432 diagnostic writes, early/middle/late bursts of 32, fresh reads, drain, memory and 24-hour endurance. Retain the outstanding #942, #993, #1047, #1072 and #1073 / CORE 035 checks. ENGINEER 008 remains preparation only.

RETURN TO: Lala Dev Control Centre 2
