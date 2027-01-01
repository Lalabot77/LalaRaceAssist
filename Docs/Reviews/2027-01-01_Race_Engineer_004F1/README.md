# ENGINEER 004F1 — Independent Mid-Race Recording and START FROM NOW

**Cloud A · offline evidence · technical review · DRAFT HOLD** · [#1059](https://github.com/Lalabot77/LalaRaceAssist/pull/1059) on #1040 · [#1034 open](https://github.com/Lalabot77/LalaRaceAssist/issues/1034) · [034B7 restart](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8286397482) · [Subsystem](../../Subsystems/Race_Engineer.md#004f1--independent-mid-race-recording) · [Crew decisions](../../Features/Race_Engineer_Guide.md#joining-a-race-in-progress) · [004G transfer](Windows.md)

## Why the earlier join failed

[Reproduction](../../../Tools/Engineer004F1/before.py) on [004F](https://github.com/Lalabot77/LalaRaceAssist/tree/449c25b30650a6831080045dd0b2b8689c117703) disables automatic fixture enrolment. With the race already running, EngineerSession.Open could not satisfy EngineerStore.CanStart. Without an independent head, Read rejected an empty destination. Loading discarded the writer. A partial observation appeared with “History read-only · Continuity evidence unavailable”, no event file and no recovery preview. That gate protects normal first use against missing history. Broadening it would silently enrol a late arrival.

[Implementation](https://github.com/Lalabot77/LalaRaceAssist/commit/1228c0475bc86f16b69cf63c621eb9f74c934951) keeps normal and verified recovery routes. One separate event-bound slot and proof, protected by the original two leases, can only be created by a reviewed Start. Independent history can coexist with an isolated lone unmarked legacy primary under the [selection rules](../../Subsystems/Race_Engineer.md#selection-and-ownership). Preserve it in place. Any uncertain set holds. No merging, network transfer, new identity owner, automatic Follow or relaxed receipt rules. [Driver totals](https://github.com/Lalabot77/LalaRaceAssist/commit/0ee7b03f2f86179376ed9f9265fc486e3691bae6) carry the partial-history warning immediately.

**Operational boundary.** The plugin has no qualified CORE 026 admission provider. A first late join can monitor and preview. Protected creation, continuation and compensation are demonstrated only with the isolated provider. Current readings do not prove storage or command authority. No change to pre-green eligibility, shared freshness, learning, physical accounting, simulator dispatch or finish logic. No Daytona or installation claim.

## Illustrative Race Plan preview

Fictional WPF text sketch for review. Native layout and interaction remain unqualified.

```text
START FROM NOW   /   INDEPENDENT RECORDING   /   PREVIEW
Entry 77    Current driver Rowan    Observer    31 Jan 0412Z
DATA GAP    Earlier activity and duration unknown    PARTIAL
Original “Night crew”    15 earlier planned stops unverified
Row    Original    Working             Review
16     0440Z       [−] 0435Z [+]       Proposed current row
17     0520Z           0520Z           Fixed
18     0600Z           0600Z           Fixed
Between stops 45 min    Check following fuel range
[ ] I verified the entry, UTC and plan choice. Earlier activity is unknown.
CANCEL                    START FROM NOW (disabled without authority)
MONITOR ONLY              Follow stays detached
```

UTC is sampled at review and advanced by observed session seconds for the schedule. Confirm the station clock, local date conversion, capacity and applicability of the latest saved original. An unbound original needs operator verification. A bound mismatch is rejected. The no-plan choice needs no archive. Earlier deadlines never establish visits, actual drivers or services. A prospective Undo can compensate an eligible adjustment without deleting the initial gap. Only a separately eligible team checkpoint after interruption can offer RESUME. Preserve #929 separately.

## Verification

1. **Compilation.** Isolated SDK 8.0.419 C# 7.3 Release projection and WPF markup compilation with WindowsDesktop references 8.0.25 passed with zero warnings and errors. Generated EngineerView.g.cs, InitializeComponent and BAML checked. Project remains classic .NET Framework 4.8. Visual Studio MSBuild.exe unavailable here.
2. **Automated logic.** 1,063 Engineer checks, 182 checks in 17 separate-process phases, 64 CarSA and 29 Messaging characterisations passed. New [START controller](../../../Tools/Engineer004F1/run.py) and [projected cases](../../../Tools/Engineer004F1/Start.cs.txt) passed 179 checks in 18 phases, plus cuts, separation and scale below. Driver retained 21 passes and six known #942 findings.
3. **Static and integration.** Existing project entries, XAML names, events, changed links and Git scope checked. Property Snapshot list reviewed: yes, existing RE.* selection in CarOppH2H covers RE.Storage. No list, callback, registration, log or package change. Audit passed 504 properties, 40 actions, 005A and 005B including 20 states and 81 flag combinations, 263 packaged JS sites, 199 assertions and 94 intersections. No NCalc execution or integrated host verification.
4. **Manual SimHub runtime.** Not performed by allocation. No Windows machine, licensed host, Dash Studio, simulator, installation, connected session, playback, deployment or hardware test.

|Area|Evidence and limits|
|---|---|
|Subject and authority|Synthetic driver, observer, local driving solo, indexed slot and session number zero, ambiguous and missing identity, substitutions, camera away and back, stale reconnect, seek back and return, role and event A → B → A, changed generation, host replay and simulator veto, withdrawn epoch, changed provider, queued invalidation and absent provider. Live, Record and Replay inputs exercised offline. Missing and zero SubSessionID remain unbound on this pinned line pending #1047. No solo historical recovery grant.|
|Coverage and operating advice|One initial gap of unknown length, one partial stint and only the observed driver. Independent simulator total seven, no imported fuel. Repeated callbacks, excluded first fragment, first witnessed pit boundary and two later gaps. Plan and plan-free creation, cancellation, midnight, final and expired schedules, incompatible entry, fixed following interval, changed advice, superseded What If, duplicate submission and prospective Undo with identical archive bytes. Retained fuel, measured zero, report, provenance, burn, reserve, attestation, interrupted visits and separately eligible one-time Follow tests. CORE 022 owns physical fuel. #993 remains a runtime learning dependency.|
|Retained storage|45 original cuts, 31 supplementary checks, 960 confirmations and 67 legacy pairs twice passed. Each pass had 20 compatible, 47 blocked and zero conflicting exposures. All 38 [004F cuts](../2026-12-30_Race_Engineer_004F/Cuts.csv) matched row for row. Thirteen portable faults and the isolated production-path station control passed. Detached Return, six-hour gap, retirement, succession, rollback, stale queue and writer holds retained.|
|Negative controls|Original 004B control exposed 38 legacy conflicts per pass. Pinned 004D under 004E still exits 1 on strict pre-Apply rollback. Intact and rotated controls reject reissue. Rolled-back history permits Return then a repeated Apply at 0436Z. Current event-only restoration holds before Return. A coherent rollback of both domains can still pass.|
|Dashboard exceptions|Historical Package 2 integrity check still exits 1 on membership or CRC. Direct ZIP checks passed. Under #1072 the unchanged candidate archive has 34 entries and the three expected Rejoin bindings once each. Approved DEV has 12 entries and none of those three. Blob IDs are `33c0c5549140bca7f460bb4bc6c57d3407ae61ac` and `e0d140082198475d802f72103cd5c0cd8ecd7a5f` respectively. No substitution. #1073 remains with CORE 035 / #886.|

**Repeatability.** During concurrent runs individual attempts stopped at a Follow prerequisite, a report, fault setup or a missing expected cut after zero admissions. Completed affected phases separately with unchanged freshness and admission gates. Preserve these stops as timing sensitivity under load. The isolated results establish functional checks only. An early change exposed the reserve-only hold and a status-prefix regression. Both were corrected and the affected controls passed.

## First transaction and evidence separation

[Creation ledger](Cuts.csv) records the state at 38 child-process stops. The pre-call marker counts an attempted Move. Installed counts observed returns from that operation. Receipts count local C records. Effects count the matching recording and initial audit in installed bytes. The terminal proof is a second transition. An interrupted admission has no inferred release.

- Across distinct stopped children there were 26 attempts, 17 admissions, 15 call markers, 12 installations, 10 local C records, 12 effects, 38 proof transitions and two observed releases. No child had a second effect.
- 27 held, including staged proof despite local C. Exact installed evidence permitted two completions of C plus head and three of head only. Five already verified. Two cold inspections proved stability. No pending-only success. One clean refusal rejected reconstructed identical and changed acknowledgements under the spent ID. A fresh acknowledged ID created one recording and survived two reads.
- Eleven additional mutations or losses beside a separate recording were held through two cold opens each. They covered changed or missing old bytes, a new old backup, hold or journal, lost independent head, primary or journal, temporary-only, backup-only and orphan proof. Compared both sets byte for byte apart from inert lock files. The original isolated primary stayed accessible without importing observations.
- With the independent P flush parked, 600 callbacks took 1.889 ms in aggregate in the final cases run. Drain waited, then one admission, installation and release completed. Lost final acknowledgement stayed Unsaved. A new current observation or authority change can prevent publication. This cannot establish NTFS or power-loss behaviour.

## Accelerated Linux measurements

[Performance ledger](Performance.csv) · [Earlier 004F sample](../2026-12-30_Race_Engineer_004F/Performance.csv). Milliseconds except byte sizes, depth and counts. Completion includes queue time. Nearest-rank percentiles over commits, early/middle/late medians over 100 operations each, cold maximum of three fresh processes, wall including startup. Memory columns are maximum samples. Zero memory or None callbacks mean unsampled. Units and counter definitions follow [004F](../2026-12-30_Race_Engineer_004F/README.md#separate-performance-finding).

|Ordinary workload|004F P95|004F1 P95|Callback P99|Depth|Max wait|Shutdown|Cold wall max|
|---|---:|---:|---:|---:|---:|---:|---:|
|36 stints continuous|31.36|44.83|0.02050|1|15.29|16.59|864.02|
|36 stints with gaps|26.63|44.35|0.02051|1|70.59|34.14|781.29|
|12 bursts of 32|324.36|**827.40**|—|32|1,207.41|922.08|575.87|
|2,048 confirmations|32.04|44.08|—|1|19.17|0.15|1,159.40|

Each full series reconciled 4,398 measured commits, two positive refusals and four unmetered seeds. The 60 Hz day workloads had 5,184,000 and 5,180,400 callbacks. In the final series the adverse journal reached 1,174,891 bytes. Median completion rose from 17.08 to 34.10 ms. Maximum sampled working set was 243,281,920 bytes and managed memory 150,566,992 bytes.

**The 100 ms provisional completion target remains missed in bursts.** The earlier, concurrently loaded development sample is retained as 004F1-load alongside 004D-load. It precedes the final separation, status and coverage refinements. Burst P95 was 1,000.38 ms versus 506.51 ms on 004D. Gapped and adverse P95 reached 101.81 and 132.45 ms. Continuous cold maximum 3,191.19 ms and wall 3,849.84 ms also exceeded 2 s. The isolated rerun used the same candidate workloads sequentially. Separate runs and different Cloud conditions cannot isolate a code cost. No compaction, caching or weakened verification.

**Independent sample.** One reviewed plan, 512 confirmation cycles with observation saves and eight queued choices. The first preview through drain took 231.13 ms, including 184.95 ms from enqueue through first completion. One sample cannot establish a percentile. The journal grew from 559 to 657,705 bytes, with a 1,054-byte head. The 512 report medians for the first and final 100 were 35.50 and 30.60 ms, overall P95 43.89 ms. Depth eight, longest wait 215.25 ms, shutdown 244.47 ms, maximum cold read 486.26 ms and wall 773.61 ms. Sampled working set 245,002,240 bytes and managed memory 121,640,936 bytes. All 1,033 distinct operations reconciled in order, with 1,026 admissions, call markers, installations, C records and releases, seven superseded refusals and zero remaining depth. No duplicate effect observed.

These are disposable SDK processes with explicit drains. Neither elapsed endurance nor sustained arrival capacity, power-loss durability or bounded lifetime memory follows. Full journals and spent-ID sets grow. Keep performance and Windows review open.

## Reproduction

Use the [004F instructions and retained commands](../2026-12-30_Race_Engineer_004F/README.md#reproduce-offline), including the expected strict and Package 2 failures, on Linux with Python assertions, disposable private scratch space and the pinned, clean detached trees. #1051 is `56fa17f81bae70471367eb96c328165f7fce34de` and #1055 is `7d02c5b384672fea76f38e88d6673b560eec2cf3`. Run one workload at a time. Tiered PGO was disabled for selected repeated checks. Do not extend freshness. The retained measure.py names the current candidate 004F in raw output. Identify runs by source revision.

```sh
python3 -B Tools/Engineer004F1/before.py
python3 -B Tools/Engineer004F1/run.py ../evidence004d
```

Optional suite arguments are cases, cuts, separation and performance. Run without arguments after the pinned tree for all four. Controllers use disposable directories only. Keep raw output private.

## Recovery and decision

Retain [004F rollback](https://github.com/Lalabot77/LalaRaceAssist/commit/449c25b30650a6831080045dd0b2b8689c117703) for source comparison. Withhold the draft. Stop all writers and preserve both sets of files, independent proofs, holds, plans and revisions as separate immutable generations before any recovery. Use the [incident procedure](../../Features/Race_Engineer_Guide.md#3--application-or-storage-failure). An older binary may ignore independent history. **Binary-only downgrade is unsafe.**

Request technical review of isolation, station time, unbound plans and performance. Keep #1034 open, #1041 separate and 004G under its own Windows authority. Only ENGINEER 008 coordinates integration. Keep 007 deferred and 009 next independent. E1 observation, E2 engineering with P1 START and selective E3 recovery with P2 RESUME and automated Follow remain capability objectives only.

RETURN TO: Race Engineer Development
