# CORE 026J — Windows Admission and Storage Qualification

**OWNER REVIEW · 28 December 2026 · UKSIM desktop · offline Windows only · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)**

**Keep integrated storage on HOLD.** [#1034](https://github.com/Lalabot77/LalaRaceAssist/issues/1034) tracks two remaining problems. A process interrupted during replacement can leave no primary. A fresh caller can also reuse a spent operation ID if the primary has no receipt. The [026C contract](../../Docs/Subsystems/Recovery_Authority.md#calling-contract) assigns durable reconciliation to the owner. The isolated tests support keeping the existing CORE decision irreversible.

The parent and rollback point for this review is [#1033](https://github.com/Lalabot77/LalaRaceAssist/pull/1033) `083d0481a95a49b018e8ba46044c3b4995d8d89c`, including [#1031](https://github.com/Lalabot77/LalaRaceAssist/pull/1031) `46bf34689c2da194b4609092aa7c7ea63080e713`. Accepted main `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. Withhold this dependent review to retain the parent. No deployment or migration.

## What was exercised

- The [native runner](run.py) uses Visual Studio MSBuild, C# 7.3, .NET Framework 4.8 references, Release and x86. It projects the pinned [004A](https://github.com/Lalabot77/LalaRaceAssist/pull/1026) test sources and runs their controls before using the [026C adapter](../Recovery026C/Writer.cs.txt). It stops both source generators before their SDK builds. No package restore or SimHub process.
- [RecoveryAuthority.cs](../../RecoveryAuthority.cs) and [RecoveryCommit.cs](../../RecoveryCommit.cs) were compiled unchanged. The projected resolver uses the 026C deterministic freshness clock. Synthetic frames supply explicit clear observations. The current host adapter remains denied. No unsupported-key capability was selected.
- The disposable 004A writer retains the ordered queue, session, event codec, temporary preparation, Flush(true), initial move, replacement, backup, preview, checkpoint and receipt checks described in [026C](../Recovery026C/README.md). Additional hooks capture the operation ID at proposal, observe errors and measure phase boundaries. The half-write case flushes only its first half and parks. Only test copies include the hooks. Undo uses 026C's explicit compensation precondition. No completion reattaches Follow.
- [Windows.cs.txt](Windows.cs.txt) controls errors, termination and readback. [Boundaries.cs.txt](Boundaries.cs.txt) exercises a fresh caller and concurrent updates. [Load.cs.txt](Load.cs.txt) measures retention, rotation, telemetry and the ordered writer. Separate folders contain synthetic history only. The controller's saved bytes and ID are external test oracles, unavailable to the writer as a recovery mechanism.

## Interruption and reconciliation

One controller killed only its own child after a marker. A new x86 process checked the original event and entry using a new store. It compared exact bytes, validated checkpoint lineage and the receipt count, and checked the represented quantity or corrected schedule. No fallback write or automatic retry was invoked. A deliberate duplicate challenge ran on a **separate copy**.

| Operation | Fixed cuts with previous primary | Fixed cuts with new primary | Race with previous primary | Race with missing primary | Race with new primary |
|---|---:|---:|---:|---:|---:|
| Ordinary save | 5 | 1 | 4 | 3 | 1 |
| Apply | 5 | 1 | 5 | 1 | 2 |
| Undo | 5 | 1 | 5 | 1 | 2 |

The 18 fixed cuts were halfway through preparation, after writing before the explicit flush, after preparation, after admission, immediately before File.Replace and immediately after replacement before completion. Only the last installed the new primary. After admission the ID was spent even when the old file survived. A committed save stored the requested quantity without a recovery receipt. Apply and Undo added exactly one corresponding receipt on success. Undo preserved Apply. The previous primary became the backup on success.

The 24 additional races scheduled termination 0–1,500 µs after the controller observed the pre-replacement marker. These are requested offsets, without a guarantee of kernel timing. **Five cold reads found no primary**, with the old primary byte-for-byte in the backup and the exact prepared transaction in the temporary file. In Apply and Undo the new receipt existed only in prepared bytes. The reader correctly threw InvalidDataException and left both files unchanged. The original exploratory failure was preserved and independently re-read on a copy. The table covers the final run only. Different schedules can yield different counts. No inference about field incidence or power loss.

### Restart duplicate challenge

Each fresh session reloaded an independent copy under a new synthetic interval, completed a detached return save and received an explicitly acknowledged new preview carrying the old ID by test-only reflection. The test distinguishes the Boolean answer from admission and physical mutation.

| Original state | Receipt after return | Further admissions / replacements | Finding |
|---|---|---:|---|
| Committed Apply in primary | Present | 0 / 0 | Duplicate acknowledged with no second effect. Primary and backup unchanged by the challenge. |
| Killed after admission, before delivery | Absent | 1 / 1 | Reusing the ID was possible. The orphan was insufficient to distinguish an admitted operation from a prepared one. |
| Simulated rollback, committed receipt only in backup | Absent | 1 / 1 | The detached return save rotated away the only matching receipt before the challenge. |

All three ended with one matching receipt in the final primary. Counting that receipt alone would miss the extra admission. This reproduces an owner-side gap under deliberate ID reuse, without claiming the UI normally permits it. A separate direct negative control supplied a previously observed ID to a fresh CORE provider with coherent synthetic authority. CORE had no cross-process memory. The experiment provides no restart guarantee for ordinary saves, which carry no Apply or Undo receipt.

### Contention and ordering

- For each of save, Apply and Undo, an exclusively held temporary path, directory at the temporary path, read-only temporary file and exclusively held primary during verification all failed before admission. Locking the primary, backup or prepared source against deletion at replacement failed **after** admission. All 21 failures preserved the prior primary and backup and created no new receipt. Windows returned access denied (5), sharing violation (32) or unable to remove replaced file (1175). No user ACL or installation setting was changed.
- All three shutdown tests ended the provider with an admitted writer, joined the session flush and drained the original transaction. No Follow or new authority. Damage controls rejected orphan backup, orphan temporary, torn primary, wrong event and invalid checksum. A valid primary still loaded with a damaged backup.
- Native [ordering tests](../Recovery026C/Ordering.cs.txt) parked each operation at five boundaries, advanced telemetry, withdrew and switched to a different event. Only an admitted transaction could complete and only at its original destination. The other event received no receipt or file. The historical DATA GAP retained five unverified deadlines. Apply changed 0440Z to 0435Z and preserved 0520Z. Undo restored 0440Z. First creation, withdrawal before retirement and durable retirement before a higher-revision successor were exercised.

## Endurance and timing

**Accelerated equivalent only.** Synthetic time advanced 86,400 seconds at 60 Hz. One admission per synthetic second is a chosen stress profile, independent of the production save policy. 5,184,000 callbacks, 86,400 admissions, 86,400 second delivery refusals and 86,400 duplicate ID refusals ran in 2.654 s on the test host. They exercised the provider in memory. A separate test exercised real disk I/O for the same number of ordinary writes at a fixed synthetic event. Neither is an elapsed 24-hour run.

| Simulated hours | IDs retained | Managed heap change after forced collection |
|---:|---:|---:|
| 6 | 21,600 | 1,018,152 B |
| 12 | 43,200 | 2,112,560 B |
| 18 | 64,800 | 2,112,560 B |
| 24 | 86,400 | 4,380,728 B |

The set grows with distinct admissions within a continuous interval. End, restart and a stale refusal retained all 86,400 IDs. The first admission in a new interval replaced the set with one ID. A weak reference to the prior set cleared after forced collection and the heap delta fell to 1,056 B. Another 1,024 withdrawal, seed and admission cycles each retired the old interval and rejected the stale proposal. Heap changes include runtime effects. This is neither a fixed per-ID cost nor a memory bound for a busier race.

### Progress and latency

In the parked test, 600 callbacks advanced ten synthetic seconds while the admitted writer could not replace. All competing writer attempts failed. End then allowed only the admitted original operation to finish. In the separate overlapping run, all 1,024 callback sequences began and finished between the writer probes bracketing File.Replace. These are measured probe windows. They do not locate the exact instant of kernel entry.

All timings below are microseconds from a 10 MHz performance counter, using nearest-rank percentiles. The marker, scheduler, GC and thread handoff costs are included. Source timings cover synthetic frame construction, Begin, Publish and ReadFor. Session timings include Update, SetInputs and Project. The owner wait measurement is a separate monitor acquisition. No SimHub callback budget is inferred.

| Measurement | Samples | Median | p95 | p99 | Max |
|---|---:|---:|---:|---:|---:|
| Synthetic source every sixtieth callback | 86,400 | 0.40 | 0.50 | 1.00 | 137.00 |
| Uncontended owner lock and CORE admission | 86,400 | 0.50 | 0.80 | 1.40 | 648.00 |
| Session with writer parked | 600 | 14.80 | 22.00 | 62.10 | 1,828.60 |
| Concurrent source, owner and session | 1,024 | 44.90 | 68.20 | 159.80 | 295.70 |
| Concurrent owner wait | 1,024 | 0.20 | 0.30 | 0.40 | 8.40 |
| Concurrent replacement window | 1,024 | 1,106.60 | 1,351.10 | 1,520.50 | 4,326.60 |

### Ordered disk run

The separate ordered writer completed **86,400 flushed NTFS replacements in 636.200 seconds**. The fixture alternated confirmed quantities of 45 and 46 at a fixed event clock and drained each request. It sampled the first write and each 3,600th write, verified one retained ID per admission plus the initial detached save, checked the previous primary against the final backup and left no temporary. These are operation counts at a synthetic event, without a full day's telemetry or queue backlog. This run overlapped an exploratory run on the same volume in a different directory for part of the measurement.

| Measured phase in µs | Median | p95 | p99 | Max |
|---|---:|---:|---:|---:|
| Confirmation, queue, encode and temporary write | 564.00 | 714.60 | 837.70 | 32,978.00 |
| Flush(true) | 599.50 | 983.20 | 3,380.70 | 26,794.80 |
| Close, primary identity and preparation finish | 183.10 | 254.20 | 358.50 | 11,036.70 |
| File verification and prepared object construction | 4,333.20 | 6,032.00 | 6,726.30 | 20,932.30 |
| Owner monitor acquisition | 0.30 | 0.50 | 0.60 | 117.50 |
| Owner validation through CORE admission and unlock | 5.10 | 6.40 | 8.20 | 931.00 |
| Delivery and verification before replacement | 182.00 | 269.80 | 352.60 | 4,731.00 |
| File.Replace and store bookkeeping | 1,074.10 | 1,282.20 | 1,447.20 | 51,084.20 |
| Reservation disposal and queue completion | 15.40 | 24.00 | 56.70 | 612.80 |

Each row measures consecutive probes over 86,400 operations. Do not add percentiles to estimate end-to-end latency. File verification, serialization, flush and replacement are outside the owner monitor. The admission row includes the in-memory owner checks and entry to the CORE monitor. No individual CORE monitor hold time is inferred.

An earlier build completed the same disk count in 645.248 s before its subsequent interruption reader stopped on a missing primary. Both that state and the first isolated interruption failure were retained and cold-checked separately. The final reader explicitly recognizes the missing-primary state only when the original bytes are in backup, the exact proposed bytes are in temporary and a new store refuses to load. This is a blocking observation. Only final-run measurements appear in the tables.

## Four verification levels

1. **Compilation.** Visual Studio 2022 MSBuild 17.14.60 rebuilt LaunchPlugin.sln with installed SDK references in Release / Any CPU, C# 7.3, .NET Framework 4.8, x86 WPF. Zero warnings and errors. Offline DLL SHA-256 `DFED143743963FABA2F64A6FAEF53D431A34508309CCC6B2D6464FECB1C76A22`. The module ID and hash differ from the [026H installed test build](https://github.com/Lalabot77/LalaRaceAssist/pull/1033#issuecomment-8154483756). Assembly references, aggregate method-body bytes across 7,965 method definitions and all 21 resource entries agreed. No byte identity or runtime equivalence claim. The control, native 026C and Stage W executables built with warnings treated as errors. UKSIM CLR 4.0.30319.42000, 32-bit process, installed v4 Full release 534296, local NTFS.
2. **Automated logic.** The pinned projected controls passed 881 Engineer, 64 CarSA, 29 Messaging and 61 recovery process checks. The native 026C suite passed 651 including 102 direct admission checks. Stage W verified the measured outcomes above. The runner deliberately checks for the observed owner gap and prints HOLD. Successful execution cannot qualify durable duplicate refusal.
3. **Static and integration.** Verified the pinned CORE sources, project registration, single default resolver, no production commit caller, original-event binding, preparation order, monitor boundaries and cold file identities. Reviewed [ENGINEER 005B](https://github.com/Lalabot77/LalaRaceAssist/tree/7610a58e45d10063db2c736db2311f69dd7383f4) separately. Property Snapshot list reviewed, RE.* remains in CarOppH2H. No new exports, log messages, deployment, settings or history changes.
4. **Manual SimHub runtime.** Unrun by design. No runtime, replay, connected simulator, native command dispatch or positive authority. The [accepted recorded negative qualification](https://github.com/Lalabot77/LalaRaceAssist/pull/1033#issuecomment-8155789888) remains separate.

## Reproduction

Use a trusted Windows checkout with the two commit objects available locally, Python 3.12 with assertions, Git supporting `--no-lazy-fetch`, VS 2022 MSBuild with the Framework 4.8 developer pack and the installed SDK's Newtonsoft.Json. Use a local NTFS worktree. The runner leaves generated files and evidence under a new ignored `bin/W-*` directory. Its controller terminates only children it created for interruption tests. Host process and product settings are outside the test.

```powershell
$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
$ms = & $vswhere -latest -requires Microsoft.Component.MSBuild -find MSBuild\Current\Bin\MSBuild.exe
$json = "${env:ProgramFiles(x86)}\SimHub\Newtonsoft.Json.dll"
& $ms LaunchPlugin.sln /t:Rebuild /p:Configuration=Release '/p:Platform=Any CPU' /m:1 /nr:false
if ($LASTEXITCODE) { throw 'Solution failed' }
python -B -u Tools/Recovery026J/run.py $ms $json
if ($LASTEXITCODE) { throw 'Review failed control or unexpected outcome' }
```

## Remaining gates

- **Integrated Engineer storage.** Reconcile the original event and spent operation before any subsequent write, including a detached return save. Protect uncertain admission, retained and backup-only receipts, mismatched requests, older primary rollback, history without a receipt, initial creation, retirement and successor identity. Require exclusive ownership from preparation through completed reconciliation. Recheck the real read queue, startup, fresh interval binding, shutdown, acknowledgement, supersession and competing edits. Preserve sealed history, two separate service visits and an interrupted visit without inferring service from gaps. No automatic Follow or replay promotion.
- **[ENGINEER 005](https://github.com/Lalabot77/LalaRaceAssist/pull/1030).** The [reserve hook](https://github.com/Lalabot77/LalaRaceAssist/blob/7610a58e45d10063db2c736db2311f69dd7383f4/EngineerSession.cs) cannot independently approve a second part of a snapshot. Qualify a single immutable transaction for acknowledged quantity and original observation, adopted burn, reserve, edit and checkpoint revisions, service and preview materiality. Preserve inherited, explicit zero and reset through protected ordinary saves. Keep working edits volatile. Audit the outer locks around [Apply and Undo](https://github.com/Lalabot77/LalaRaceAssist/blob/7610a58e45d10063db2c736db2311f69dd7383f4/EngineerRecovery.cs) and checkpoint replacement so the physical call runs outside telemetry locks. The held candidate was neither altered nor combined here.
- **Connected evidence.** Separate authority is required for an event-bound team Race, indexed player and role through driver, observer, relief and camera changes, first fresh data after retention, manager/status, normalized and DataCore mode, simulator playback under Live, explicit pause, seek, restoration and continuity, loss and rejoin, both two-second deadlines, withdrawal and fresh seed then advancement. Measure native callback and UI latency with the integrated writer. Preserve #900, #903, #932 and #992. Keep the unsupported-key exemption disabled and recovery denied.
- **Limits.** No elapsed-day endurance, power loss, storage-device cache or other filesystem guarantee. No production acceptance or merge. Next independent CORE 028.
