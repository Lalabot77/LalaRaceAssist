# ENGINEER 004B — Recovery Persistence Integrity

[ENGINEER 004C — Legacy Persistence Reconciliation Integrity](Legacy.md) continues [draft #1040](https://github.com/Lalabot77/LalaRaceAssist/pull/1040) on this branch. The original 004B evidence below remains pinned. The full runner now also exercises the 004C legacy matrix.

**DRAFT HOLD · Cloud offline · [#1034](https://github.com/Lalabot77/LalaRaceAssist/issues/1034) remains OPEN** · [Architecture and reconciliation](../../Docs/Subsystems/Race_Engineer.md#004b--event-persistence) · [Operator procedure](../../Docs/Features/Race_Engineer_Guide.md#3--application-or-storage-failure) · [Process observations](Results.txt) · [Windows transfer](Windows.md)

## Scope and source identities

|Source|Pinned commit|
|---|---|
|#956|24f3e4afa54f6ecec7eda64531517e2d3df04393|
|#968|46c822d552b8cf98435c49c92ca9419244d6be71|
|#1014|8ed026227b460c536557825be3195dc8500252b7|
|#1026|7145d3e11ecff49ad847b064c2023405f91d0a43|
|#1030 parent and rollback|7610a58e45d10063db2c736db2311f69dd7383f4|
|004B implementation and tests|986d6613712566a533429ec27e003e1808f97524|
|Accepted main observed|a0c7a37041b4a420c2621bf3f466c76e8a8524d4|
|[CORE 026J reference only](https://github.com/Lalabot77/LalaRaceAssist/tree/9b01f499c47beaa23513a01b53ba2fa77067e71d/Tools/Recovery026J)|9b01f499c47beaa23513a01b53ba2fa77067e71d|

Branch `codex/1034-engineer-004b-persistence` depends on `codex/900-engineer-005-local-fuel`. Withhold the dependent draft to keep #1030. Protect every event artifact and Plans before any future downgrade. No binary-only rollback. Retain all candidates and evidence. Reconcile any independent ENGINEER 006 changes against this work before combining branches. #929 stays separate. No CORE code imported, production authority, native commands, calculation changes, deployment or acceptance.

## Before editing

EngineerSession owns event selection from the matched event and team entry. EngineerOperations and the keypad separate prospective changes from confirmed observations. EngineerHistory annotates sealed visits. EngineerPlan archives originals separately and changes the working forecast. EngineerRecovery owns material decisions, detached gaps, audit and Undo. WPF consumes those decisions, history and storage status. End drains the task chain. The 004A lineage checks and 005–005B editor and confirmation semantics must survive interruptions, handover, stale observations, measured zero and service changes.

The earlier store truncated a fixed temporary before checking the predecessor. Read checked orphans only without a primary. A new save could rotate evidence before the duplicate check. Unprotected ordinary writes lacked predecessor verification. The transient reserve flag depended on a nullable value at cold load. Apply, Undo and replacement could carry Sync into filesystem work. A later queue success could hide an earlier failure. Preserve the existing writer, add one journal per destination, compare complete bytes, require positive retirement and refuse ambiguous states. This trades automatic availability for preserving evidence. No extra telemetry polling.

## Reproduction

Use Git with the pinned parent available, Python 3.12 with assertions, .NET SDK 8 (Cloud used 8.0.419) and its Newtonsoft.Json. The optional isolated view needs the matching WindowsDesktop reference pack (8.0.25 here). Run from the candidate root. All writer data is synthetic and temporary.

    python3 -B Tools/Engineer004B/before.py
    python3 -B Tools/Test-EngineerCloud.py --compile-view
    python3 -B Tools/Engineer004B/test.py
    python3 -B Tools/Test-Engineer005.py
    python3 -B Tools/Test-Driver.py

[Before](before.py) instruments temporary pinned sources with a lock probe, deliberate ID reconstruction and controlled file arrangements. Baseline controls passed 1,060 Engineer, 182 process, 64 CarSA and 29 Messaging checks. [After](test.py) uses the same source projection with [boundary probes](Probe.cs.txt) and [cases](Cases.cs.txt). It splits temporary and journal writes for controlled partial cuts and observes the synthetic gate. No substitute store or authority provider in the host. One disposable controller kills only the child that printed the requested marker. A fresh process reads at the same original destination. The controller's prior ID and observations never supply evidence to the store.

|Challenge|005B observed|004B observed|
|---|---|---|
|New preview, old ID, changed time, primary receipt|Returned true, no additional Apply|Refused. No further admission or replacement after reload and four rotations|
|Temporary or backup contains the only receipt|Each returned true and added one Apply after a detached save|Cold writer blocked before rotation. Legacy backup control also blocked|
|Simulated missing primary|Earlier cold reader already rejected an orphan|Save, Apply and Undo preserved backup and prepared bytes, blocked on restart|
|Explicit reset|Next process reported Local and lost protection|Reserve held without admission, inherited and still protected with admission|
|First queued write throws|Two calls, final Local|Only first attempted. Unsaved retained, zero new receipts|
|Apply replacement|Observed inside Sync|All probe points outside Sync. Single permission also covers protected reserve|

These challenges require deliberate reconstruction or controlled file arrangements. The old implementation has no real CORE gate, so an old extra effect cannot be reported as a second CORE admission. CORE 026J saw five missing primaries among 24 timed NTFS races within 42 interruptions on the separate adapter. That result is neither an incidence estimate nor an integrated Windows result.

## Verification at the implementation commit

1. **Compilation** · C# 7.3 temporary SDK Release projection and isolated WPF markup passed, zero warnings and errors. Generated BAML and InitializeComponent checked. The authoritative Visual Studio .NET Framework 4.8 solution build remains open.
2. **Logic** · 1,063 Engineer checks, 182 existing separate-process checks, 64 CarSA, 29 Messaging. The three extra main checks support revised rollback, fresh confirmation and temporary preservation. Older tests that rewound only a primary now use complete synthetic sets for independent scenarios. The 0052Z–0412Z gap, five unverified stops, 0440Z → 0435Z with 0520Z unchanged, compensating Undo, multiple gaps, manual service, measured zero and archived revisions remain covered. Driver controls returned 21 PASS and six KNOWN #942. No change to Rejoin.
3. **Static and integration** · 504 RE properties and 40 actions, 005/005A checks and 005B 20 states and 81 combinations passed. Property Snapshot list reviewed: yes, RE.Storage and RE.ConfirmedLap stay under CarOppH2H. Only the Engineer shutdown call changes in LalaLaunch. No shared registration or dashboard edits. See the integrated writer campaign below.
4. **Manual licensed SimHub runtime** · Not performed. Separate allocation required for Windows and any subsequent licensed, connected, replay or endurance qualification. #899, #900, #901, #903 and #932 gates remain.

### Interpreting Results.txt

The six counts per cut are gate calls, admissions, physical call attempts, completed calls, matching durable C records before restart and installed transaction IDs. The replacement probe sits immediately before the call. At that cut the attempt is counted but the kernel has not been entered. Check the actual persisted operation separately on successful cold reads. A receipt count alone is insufficient.

45 Linux child interruptions passed. Save, Apply and Undo each cover partial temporary, pre-flush, post-flush, partial pending, durable pending, before entry, admitted, pre-replacement, post-replacement, partial outcome and durable outcome before session publication. First creation, detached return, retirement, successor, reserve reset and confirmed report each cover admitted and replaced. Fresh readers blocked incomplete evidence, added only a missing final receipt for provable installations and recognized complete outcomes unchanged. Torn outcome records remained blocked even with installed bytes.

Additional controls cover deliberate withdrawal or refusal, newer edits and service evidence, changed destination, competing process, failed retirement and successor, ordered queue, shutdown, missing primary, corrupt or truncated files, rollback, explicit zero, override and reset, working versus confirmed observation, combined admission and two real synthetic lane visits with a substitution and interruption. The second process held off while the first owned the event. The denied transaction path releases no reservation. Successful and failed deliveries each release once.

### Measurements

Accelerated Linux fixture only. Existing in-memory 86,400-second history exercises 36 visits and 37 driver records. Separately, 960 alternating confirmation saves approximate one per 90 seconds over 24 hours by count. No wall-clock 24-hour claim. Actual frequency is event-driven, including lap, points, lane, report, service and plan changes. No added cadence.

* 960 sequential drained writes in 5.107 s. Journal including initial save 550,417 bytes, about 573 bytes per transaction for this input. Final small event 728 bytes. One new reader took 51.332 ms. Larger histories and acknowledgements cost more.
* Median / p95 preparation through flushed temporary verification 1.553 / 2.546 ms. Replacement call 0.051 / 0.129 ms. These probes exclude parts of queueing, journal I/O and validation. The full run includes them.
* Three queued unprotected saves produced three ordered receipts. Injected predecessor failure stopped both waiting successors. Four parked writer tests each completed 600 callbacks in 20.766–95.396 ms total. The shutdown drain remained waiting through the 40 ms control and returned 1.274 ms after release. Synthetic probe windows do not establish a host latency budget.

No new CORE API requested. The isolated provider models entry, a bound single-use reservation, delivery and release. It cannot qualify native provider lifetime, callback identity, expiry, replay detection or simultaneous withdrawal under the actual CORE monitor. Keep those integration gates open. Never use this fixture as live authority.
