# ENGINEER 004C — Legacy Persistence Reconciliation Integrity

**Cloud offline · OWNER REVIEW · [draft #1040](https://github.com/Lalabot77/LalaRaceAssist/pull/1040) remains on HOLD** · [#1034](https://github.com/Lalabot77/LalaRaceAssist/issues/1034) open · [Exact rules](../../Docs/Subsystems/Race_Engineer.md#004c--legacy-reconciliation) · [Per-case observations](LegacyResults.tsv) · [Windows transfer](Windows.md)

Continue the [004B candidate](README.md) from 0f6f1fa260d84ec632c4202e4f14282cc8e04c70 on codex/1034-engineer-004b-persistence. Implementation and tests at a5e6c7ca8fad8737de6797b419b779669609f766. #1030 remains the PR base at 7610a58e45d10063db2c736db2311f69dd7383f4. The 004C rollback point is 0f6f1fa2. Preserve the full event set before any downgrade. Reverting the correction can allow ambiguous backups to be overwritten. Retain ENGINEER 002–005, this conversation and all candidate evidence. Keep ENGINEER 006 independent and reconcile any shared #1030 changes before combining.

## Investigation and result

Two individually decodable schema 1 documents can have the same revision and disagree on a confirmed report or an operator decision. The 004B reader checked monotonic counters and some immutable history. Without a journal it accepted conflicting evidence as a predecessor, then the ordinary return save could rotate the only backup before the unrelated edit. The journal cannot recover information already lost at adoption.

|Outcome in each of two fresh processes|004B|004C|
|---|---:|---:|
|Conflicts that reached the writer|38|0|
|Conflicts protected with unchanged evidence|9|47|
|Compatible controls saved and reloaded|20|20|

For the 48 L backup and 38 L primary, 004B recorded two gate calls, two admissions, two physical attempts, two completions, two committed receipts and one change to the installed service selection on the first pass. A new process performed two further writes. Both 004C passes returned Recovery required with all six counts zero. The comparison covers the primary, backup, temporary and journal by exact name and bytes, ignoring the inert lock and standalone validation directory. No repair, imported authority or automatic retry.

### Why the counters differ

* The original confirmation writer at 9d3fb2c8 and #1026 at 7145d3e1 increment operations on confirmation. An editor can retain an earlier observation time. #1030 separates working values and pending observations. Measured anchors can move, disappear or end an assumption at equal revision. Only an explicit report promotes quantity and time. A later assumption may change burn without reporting fuel. A report may replace another at the same clock. Missing legacy lap and progress stay unknown.
* The event override introduced at 5ad6ce48 uses ProtectReserve followed by CommitOperation. A nullable percentage alone cannot distinguish an unmarked legacy reset from lost protection. 004B added the durable marker. Require a higher operations revision for a change and continuity of protection. Check the existing event and checkpoint lineage separately. An unrelated operations increment cannot make a lost marker safe.
* The visit writer at 986872f7 uses a forecast-based decision revision. Pending exit evidence can resolve later. Reconcile retains the run, request, basis and prior assumption provenance. Physical delivery, interrupted and unknown results are separate from a manual quantity. A note or newly observed substitution can change independently of either counter.
* Read and Describe share the predecessor check. Write validates it before temporary preparation or admission. Journalled data also needs the existing exact file and chain checks. No storage format, authority, snapshot timing, queue, lock, retry, Follow, Strategy, telemetry or command changes. No blanket comparison of the serialized event. The only production edit is in EngineerStore.cs.

The known metadata conflicts and protected-null marker cases are synthetic unmarked documents exercising the current schema reader. Pre-004B files did not normally serialize these fields. A higher compatible revision does not prove who made the change. A missing standalone historical report, an unmarked reset without predecessor evidence or a coherent whole-set rollback cannot be reconstructed. [Keep the originals](../../Docs/Features/Race_Engineer_Guide.md#3--application-or-storage-failure) and require independent evidence for manual reconciliation.

## Reproduce

Use the [004B prerequisites](README.md#reproduction) with Python 3.12 assertions enabled and the pinned Git object locally available.

    python3 -B Tools/Engineer004B/test.py --legacy before
    python3 -B Tools/Engineer004B/test.py --legacy after
    python3 -B Tools/Engineer004B/test.py
    python3 -B Tools/Test-EngineerCloud.py --compile-view
    python3 -B Tools/Test-Engineer005.py
    python3 -B Tools/Test-Driver.py
    python3 -B Tools/Engineer004B/before.py

The first two commands isolate the [pair matrix](legacy.py). The full campaign includes the corrected matrix. The before option selects the exact pinned store and verifies that other C# sources still match. The final command repeats the older 005B investigation separately.

The [case driver](Legacy.cs.txt) validates each half as a standalone primary, opens the pair through the real EngineerSession and attempts Select. A second process and interval repeat the load and attempt Clear. Both trigger ordinary observation saves on eligible returns. The synthetic gate, physical boundary probes, durable C counts and observed changes to the installed MAX selection are independent. In the TSV, counts are per pass except cumulative receipts. The two successful passes produce two then four receipts. Each blocked pass must match the original file set, including continued absence of temporary and journal evidence. Each control must permit both writes and pass an independent cold read. Both the standalone and full corrected runs produced identical results.

## Verification

1. **Compilation** · Isolated C# 7.3 Release and SDK WPF markup passed, zero warnings and errors. Visual Studio MSBuild .NET Framework 4.8 solution build outstanding.
2. **Automated logic** · 1,063 Engineer, 182 separate-process, 64 CarSA and 29 Messaging checks passed. All 67 additional pairs passed twice. Inherited 45 controlled interruptions, 31 supplementary storage cases and 960 ordered writes passed. Driver controls returned 21 PASS and the same six KNOWN #942 cases.
3. **Static and integration** · 504 RE properties, 40 actions, 005/005A controls and 005B 20 states and 81 combinations passed. Property Snapshot list reviewed: yes, RE.* stays in CarOppH2H. No new property, log, tooltip or setting. Existing cold receipt, uncertain delivery, duplicate, ordered retirement, protected reset, Apply, prospective Undo and later service checks retained.
4. **Manual licensed runtime** · No Windows, SimHub or deployment. After offline technical acceptance request separately authorised [integrated Windows qualification](Windows.md). Preserve #1034 and operational holds.

The final Linux synthetic run drained 960 reports in 5.357 seconds. Journal including setup 550,417 bytes, small final snapshot 728 bytes and one cold read 49.077 ms. Preparation median / p95 1.606 / 2.831 ms and replacement 0.050 / 0.121 ms. Each of four parked-writer probes completed 600 callbacks. Shutdown drained 1.435 ms after release. No performance tuning or native latency claim. These runs cannot establish endurance, sustained queue behaviour, NTFS interruption, power-loss durability or actual CORE integration.
