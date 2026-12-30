# TASK 004D — ENGINEER — Integrated Windows Persistence Qualification

**OWNER REVIEW · HOLD · 30 December 2026** · [#1034 open](https://github.com/Lalabot77/LalaRaceAssist/issues/1034) · [#1040 unchanged](https://github.com/Lalabot77/LalaRaceAssist/pull/1040) · [Build identities, commands and failed attempts](Reproduction.md) · [Endurance and scaling](Performance.md)

UKSIM offline Windows, synthetic events only. With the event evidence retained, the integrated writer protected every observed interruption and refused spent IDs even after multiple rotations. **Restoring an entire consistent older event defeats local proof of later admissions.** A deliberately reconstructed ID was admitted again twice in two independent rollback experiments. No automatic retry was observed. Keep shared authority, operational recovery and production acceptance deferred.

|Question|Disposition|Evidence and boundary|
|---|---|---|
|Interrupted replacement reconciliation|PASS|45 fixed and 96 native cuts. The reader blocked ambiguous evidence and completed only independently provable installations. No power-loss claim.|
|Durable duplicate and receipt protection|PARTIAL|PASS with retained evidence. FAIL on the deliberately restored coherent set and reconstructed ID. The admission ledger was rolled back along with the event.|
|Legacy reconciliation|PASS|Both passes matched all 67 historical 004C pairs, with 47 protected and 20 accepted per pass.|
|Integrated writer|PASS|Within isolated admission. Contention, immutable delivery, failure and shutdown controls passed. Unresolved evidence can take an event out of service.|
|Endurance and performance|PARTIAL|Two synthetic days completed. Growing verification cost limited the separate large physical run to 18,432 of 86,400. No elapsed-day or licensed-host latency result.|
|Shared CORE provider and operational recovery|NOT RUN|Separate gates. The [026C contract](https://github.com/Lalabot77/LalaRaceAssist/blob/9b01f499c47beaa23513a01b53ba2fa77067e71d/Docs/Subsystems/Recovery_Authority.md#calling-contract) remains authoritative. No positive host authority.|

## Interruption and durable evidence

[Fixed cuts](Fixed.csv) match all original six counters in [Results.txt](../../../Tools/Engineer004B/Results.txt). Save, Apply and Undo each exercised 11 cuts from half preparation to the durable receipt before session publication. First creation, detached return, retirement, successor, reserve reset and confirmation each added two. Of 45, 33 blocked, nine repaired only the receipt and three were already complete. A torn outcome blocked even with new bytes. At the pre-call marker a call attempt is counted before kernel entry. Disposed is zero at these fixed cuts because the process ends inside or before the reservation scope. No disposal is credited to a terminated child.

[Native timing and byte classification](Native.csv) gives each requested delay, actual controller issue and return times in µs, observed process exit, call markers, physical state and cold outcome. Four repeats at each of 0, 50, 100, 200, 350, 500, 750 and 1,500 µs per operation. All 96 used a verified live child handle. Timings start when the controller observed the flushed marker, including the subsequent identity check. The range at termination request was 166–4,945.1 µs. The first zero-offset case was late. Kernel timing remains unknown.

|Operation|Old primary|Absent primary|New, pending|New, committed|
|---|---:|---:|---:|---:|
|Save|15|9|5|3|
|Apply|17|7|8|0|
|Undo|14|11|4|3|
|Total|46|27|17|6|

The controller compared exact original, backup and prepared bytes, including the operation ID and independent SHA-256 checks against the complete pending record. The old-primary cases retained their previous backup state and the prepared temporary. The 27 absent cases all held old bytes in backup and prepared bytes in temporary. The 23 installed cases held old bytes in backup and no temporary. No native outcome required construction. The deliberate missing-primary, damaged journal, moved path, backup-only and rollback fixtures are separate.

All 96 reached one admission and one pre-call marker. Six had a durable final C before restart. The post-call marker was seen 16 times. Exact bytes proved 23 installations, including seven without a returned-call marker. No disposal marker was observed. An absent marker does not prove whether the call returned before process death. For each of the 73 incomplete sets two fresh process reads used interval values 1 and 98. No admission, publication or destructive return was possible. For 17 installed pending records a fresh store added one C without repeating the effect. Six complete sets required no repair. Readers checked the actual service choice or schedule and audit, and challenged the spent ID with unchanged and changed intent before and after four further rotations. Follow stayed detached. [Detailed method](../../../Tools/Engineer004D/campaign.py).

## Complete restoration boundary

The strict `restore` test **fails reproducibly** on the last assertion. First, Apply changed the next pit to 0435Z. Two independent controls re-opened the event, one immediately and one after four rotations. Each reconstructed both the request and its bound proposal ID on a 0436Z preview. Neither got a second admission. Standalone tests also rejected a foreign event, changed lineage, regressed operations revision and regressed checkpoint revision. Partial restorations, missing expected primaries, prepared-only and backup-only receipts stayed blocked.

In the final challenge the fixture replaced the complete synthetic file set with the prior internally consistent set **at the original path**, including the journal and predecessor. A fresh provider interval and an explicitly acknowledged, deliberately reconstructed preview were needed. Each of two repetitions produced these counts for the challenged request alone.

|Evidence before request|Attempts|Admitted|Calls|Completed|New C|New effects|Disposed|Pit|
|---|---:|---:|---:|---:|---:|---:|---:|---|
|Intact, immediate|0|0|0|0|0|0|0|0435Z|
|Intact, rotated|0|0|0|0|0|0|0|0435Z|
|Complete older set|1|1|1|1|1|1|1|0436Z|

[EngineerStore.Read and Replay](../../../EngineerStore.cs) rebuild spent IDs from the local journal and checkpoint audit. [RequestRecovery](../../../EngineerRecovery.cs) checks the current store, issued proposal, audit and materiality. Neither local history still contained the later ID. No evidence establishes an ordinary UI route to choose IDs. The test deliberately restored the files to measure the documented external-evidence boundary. The issue also matters to any owner relying solely on a restored local event to identify newer facts.

**Recommended bounded decision.** Before integration, define how an operator establishes the latest accepted event generation independently of a restore. Hold known restores for external comparison before any return save. If automatic rollback detection is required, separately specify a trusted independent durable record of event identity, last verified head and spent operations, including failure ordering. Another file restored with the same set cannot supply that proof. Keep the strict failing challenge. No new mechanism or operational change was implemented.

## Writer, authority and service

- [19 additional fault and peer cases](Faults.csv) include seven preflight failures with zero admission, locked or altered evidence after admission, primary/backup/temporary handles at replacement, read-only journal and journal contention after installation. The two installed-but-unreceipted outcomes repaired without a second operation. Failed deliveries remained unsaved. After admission every live reservation released once. The owner retained its lock against a second store and the fixed-cut process held off a separate reader. A separate non-delete-sharing reader reproduced the interrupted-history failure. Access denial can require manual intervention even with an intact predecessor.
- [All 31 prior supplementary outcomes](../../../Tools/Engineer004B/Results.txt) repeated. Original subject, generation, interval, service and editor changes vetoed stale work. A changed temporary failed verification. A distinct but equal prepared object and a second take were refused. Withdrawal before admission rejected delivery. Withdrawal after admission allowed only the bound object once, without restoring Follow. One reservation covered the checkpoint and local reserve. This fixture tests the Engineer side only.
- The writer checks the journal and files on the background chain outside Sync. Admission re-enters the owner monitor briefly. The reader queues behind writes. A monitor acquisition and 600 callbacks succeeded at each of five additional parks. Temporary before flush, journal before flush, prepared, pending and pre-replacement took 8.824, 8.987, 8.743, 10.118 and 8.354 ms respectively for all 600 updates. Four inherited parks also passed. Shutdown waited through the 40 ms control and returned 12.857 ms after release. Two queued old-event saves were refused without admission after switching events. First-of-three failure left Unsaved and suppressed successors. Ordered success preserved all three receipts.
- [Daytona controls](../../../Tools/EngineerRecoveryCases.cs) repeated 0052Z to 0412Z, one 12,000-second DATA GAP, five unverified stops, 48.0 L at 3.20 L/lap and 04:36:44Z reach. Only 0440Z changed to 0435Z. 0520Z stayed fixed. Archive bytes, compensating Undo, corrected and interrupted service, substitutions, later Undo refusal, multiple gaps, retirement, successor failure and stale What If and material preview controls passed. Confirmed progress, time and lap survived reload. Working quantity stayed volatile. Prospective burn, measured zero, inherited reserve, override, explicit zero and protected reset remained distinct.
- [134 legacy observations](Legacy.csv) matched the 004C rows of [LegacyResults.tsv](../../../Tools/Engineer004B/LegacyResults.tsv) exactly. Both documents were individually decoded. Two processes with epochs 7 and 8 attempted return and unrelated Select or Clear. All 47 conflicts per process preserved both files byte for byte without temporary or journal creation. All counters were zero. The 20 compatible pairs each recorded two admissions, replacements, receipts and releases per pass, one service transition and a successful independent read. Receipt counts are cumulative. Disposals follow the separately asserted release count.

## Verification and disposition

1. **Compilation PASS.** [Untouched solution and separate fixture identities](Reproduction.md). Visual Studio MSBuild Release / Any CPU, x86 Framework 4.8 C# 7.3. Zero product warnings and errors.
2. **Automated logic PARTIAL.** 1,063 Engineer, 182 checks in 17 process phases, 64 CarSA, 29 Messaging and 21 Driver controls passed. Six known [#942](https://github.com/Lalabot77/LalaRaceAssist/issues/942) observations remain. Strict complete-rollback test failed twice.
3. **Static and integration PARTIAL.** 504 RE properties, 40 actions, 647 NCalc expressions, 263 JavaScript sites with 199 assertions, 94 source intersections, 005/005A and 005B 20 states and 81 combinations passed. Historical Package 2 membership mismatch retained. Property Snapshot list reviewed: yes. `ResolvePropertySnapshotGroup` retains RE.* under CarOppH2H. No export, host log, tooltip, setting, dashboard, public workflow or release change.
4. **Manual licensed SimHub runtime NOT RUN.** Prohibited. No host, simulator, connected run, replay, installation, private event access or recovery enablement.

Retain this evidence and all ENGINEER 002–006 sources. [#1041](https://github.com/Lalabot77/LalaRaceAssist/pull/1041) remains independent. Recheck atomic service intent, visit revisions and the full matrix when separately reconciling 006A and Racing DEV. Keep #899, #900, #901 and #1034 open. ENGINEER 007 stays separate. Technical review goes to Race Engineer Development. No release, merge or Daytona readiness decision.
