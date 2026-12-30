# Evidence, decisions and qualification

[Findings](README.md) · [Scaling](Scaling.md) · [004D reproduction and limitations](https://github.com/Lalabot77/LalaRaceAssist/blob/56fa17f81bae70471367eb96c328165f7fce34de/Docs/Reviews/2026-12-30_Race_Engineer_004D/Reproduction.md)

## Inputs and scope

The analysis branch starts at accepted main `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. The separate detached evidence checkout is #1051. Its delta from #1040 contains only Tools and Docs. Verified Git ancestry #1030 → #1040 → #1051. [#881 allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8216839005) · [#1034](https://github.com/Lalabot77/LalaRaceAssist/issues/1034) · [#899 identity](https://github.com/Lalabot77/LalaRaceAssist/issues/899) · [#900 readiness](https://github.com/Lalabot77/LalaRaceAssist/issues/900).

|PR|Verified head|Use|
|---|---|---|
|#1051|56fa17f81bae70471367eb96c328165f7fce34de|004D offline tools and Windows evidence|
|#1040|b46a727b7dac56ca2394896f6eea4d61260d45cc|004B/C writer and legacy rules|
|#1030|7610a58e45d10063db2c736db2311f69dd7383f4|005B parent, working and confirmed fuel|
|#1041|4b98f31c60d56201ab4f4ac262fe29a0eeb5ca1f|Independent 006A pit intent and navigation|
|#1037|9b01f499c47beaa23513a01b53ba2fa77067e71d|026J adapter evidence and [026C admission contract](https://github.com/Lalabot77/LalaRaceAssist/blob/9b01f499c47beaa23513a01b53ba2fa77067e71d/Docs/Subsystems/Recovery_Authority.md#calling-contract)|
|#1046|33c99a8b333f0ee0675992e7e2e2e3b6263d436c|Independent 030E Racing DEV reference. The supplied 38-character string omitted two internal characters. Used the PR head recorded in 004D.|

## Cloud reproduction

Use a clean, trusted #1051 checkout alongside this review. Linux x64, CPython 3.12.14, .NET SDK 8.0.419 and its Newtonsoft.Json, C# 7.3, Release projection. Use a disposable temporary directory outside both checkouts with at least 20 GiB free. No installed event paths. The existing 004B campaign stops only its own synthetic children. The [probe](../../../Tools/Engineer004E/probe.py) generates test sources in temporary storage and deletes its disposable data on exit.

```sh
git fetch origin refs/pull/1051/head
git worktree add --detach ../evidence004d 56fa17f81bae70471367eb96c328165f7fce34de
python3 -B ../evidence004d/Tools/Engineer004B/test.py
python3 -B Tools/Engineer004E/probe.py ../evidence004d history
python3 -B Tools/Engineer004E/probe.py ../evidence004d restore
```

The last command **fails**. Keep its exit status and inspect the assertion. The original [Windows campaign](https://github.com/Lalabot77/LalaRaceAssist/blob/56fa17f81bae70471367eb96c328165f7fce34de/Tools/Engineer004D/campaign.py#L122-L144) remains untouched. Cloud uses the 004B SDK projection and split-write probes, the 004D Edges generator, the same strict child and isolated ticket, separate controls and a Python driver. It does not run the Windows controller. For history, Meter records queue order and observation seconds. JournalMatches counts compared bytes. No Cloud timing is substituted for 004D.

|Level|004E result|
|---|---|
|Compilation|Disposable SDK projections passed with zero warnings and errors. No product change or Visual Studio .NET Framework 4.8 build here. The prior Windows build applies only to 004D inputs.|
|Automated logic|PARTIAL. 45 fixed interruptions, 31 supplementary controls, 960 confirmations and two passes of 67 legacy pairs (47 blocked, 20 writable each) passed. History and six pre-challenge controls passed. Strict reissue failed repeatedly at “previously spent request denied”.|
|Static and integration|Source, ancestry, path binding, queue and recovery flow checked. 004D CSV counts reconciled (96 native, 45 fixed, 134 legacy, 19 fault rows, 36 scaling blocks). Cloud measured 5,896 scans and 1,853,118,917 bytes, with 982 queued IDs matching the journal in order after setup and the final primary matching the last. Property Snapshot list reviewed: yes, RE.* remains CarOppH2H on #1051. Shared CORE and native requalification outstanding.|
|Manual SimHub runtime|Not performed. Offline review only. No Windows machine access, host, replay, deployment or DLL change.|

The failing child's review-safe output was `REISSUE True 1 1 1 1 1 True 1 0436Z`. The fields mean submitted, attempts, admissions, replacement attempts, replacements, additional C, installed ID match, releases and pit. The final two journal operations were Return and Apply. The two intact controls printed `REISSUE False 0 0 0 0 0 False 0 0435Z`. Do not grant a pass for a different failure, including an unavailable fixture.

## Proposed gates for a separate implementation

1. **Restoration before mutation.** Keep the historical failing reproduction pinned. Add a positive prevention test at the earlier inspection boundary. Restore complete pre-Apply sets, pre-retirement sets and a journal prefix ending just before uncertain admission. Test intact, four rotations, simultaneous restoration of a local marker, selected files, stale/missing witness, clean empty folder after loss, divergent heads at equal sequence, wrong entry/path, migration and A → B → A. Challenge both old and fresh IDs with identical and changed intent. Require no writes, C repair, backup rotation, temporary, admission, release or Follow on a held set. Demonstrate the intact path still works with verified continuity. Preserve strict duplicate assertions even if a separate test now stops at the earlier gate.
2. **Ordering.** Inject before and after every local and independent flush, prepare, reservation, take, replacement, receipt, disposal and publication. Include denial, disk full, delayed or lost acknowledgement, stale writer, concurrent station, rewind and provider restart. Compare original bytes before reopening and record attempts, admissions, calls, installed transactions, receipts, effects and releases separately. Pending evidence never authorizes a retry. Only complete installed proof permits a receipt-only repair. Verify rejected IDs stay spent and committed IDs survive rotations. A first failure must suppress queued successors.
3. **Business evidence.** Replay the synthetic 0052Z–0412Z gap, five unverified stops, 48 L at 3.20 L/lap, 0440Z → 0435Z and unchanged 0520Z, later Undo refusal, multiple gaps, retirement and successor. Preserve immutable original and archived plan bytes, working rows, working versus confirmed quantity and origin, prospective burn, unknown versus measured zero, inherited/zero/override/reset reserve, sealed history, corrected service, interruptions and substitutions. Require fresh subject, proposal, materiality and acknowledgement after release. Never auto-attach Follow. Separately reconcile #1041 atomic intent and visit revisions before combining candidates.
4. **Windows repeat.** On separately approved offline local NTFS, record exact source, toolchain, references and digests. Rebuild with located Visual Studio MSBuild Release / Any CPU, x86 Framework 4.8 C# 7.3, check WPF generation. Rerun 004B/C and 004D, including all 45 cuts, 96 native attempts at the eight offsets, 19 faults, peer locks, both legacy passes and strict restoration. Classify observed outcomes without requiring a specific race distribution. Preserve missing primaries, torn chains and orphan evidence. Repeat with real CORE only under separate authority. Exercise withdrawal on both sides of irreversible admission and one delivery of the identical prepared object.
5. **Performance.** Compare paired unchanged and proposed builds on the same host, volume and generated inputs. Repeat continuous and gap histories, then a paced 24-hour run without per-second waits, at least 2,000 adverse transactions and late 32-item bursts with and without protection. Repeat 18,432 confirmations as a diagnostic. Separate 12 fresh-process reads per set from warm measurements. Exercise early, middle and late same-length edits, truncation, append, file replacement, identity changes, handle loss, event switching and shutdown under contention. No stale cache hit may authorize a write. Park each I/O boundary, acquire the session monitor and advance 600 callbacks. No filesystem work under either telemetry lock.
6. **Acceptance.** Require FIFO, exact outcome per ID, zero lost receipts or duplicate effects, no stale publication, no unacknowledged protected continuation, zero outstanding at successful shutdown and explicit unsaved state on failure. Report median/p95/p99/max for queue delay, pending age, preparation, comparisons, appends, replacement, completion, callbacks, cold read and drain. Include depth, private/working memory, storage, refusal counts and progress during stalls. Agree host budgets before the run. Escalate sustained queue growth, freshness losses attributable to I/O, memory pressure or drain overruns. Never credit a fast run with weakened checks. Process interruption gives no power-loss guarantee.

## Decisions and rollback

The owner must choose whether unprovable restores stay read-only indefinitely or same-event continuation warrants the independent record, define its backup and failure domain, availability and first-use policy, and accept or exclude whole-domain rollback. Approve any implementation and Windows allocation separately. Set acceptable latency, memory and shutdown limits before Daytona. Preserve connected, crew, shared authority and readiness gates.

Withhold this draft to retain main. No event migration, deployment or rollback action is needed. Keep #1051 and #1040 on their original parents, #1041 and #1046 independent and ENGINEER 007 separate. For any future witness or optimization rollout, stop writers and preserve every generation, witness state, archive and original path before downgrade. A verified compatible reader may return to full verification. Never bypass the restore fence, discard newer receipts or run an older writer against an incompatible set. If compatibility is uncertain, leave it offline.
