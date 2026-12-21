# TASK 018 — CORE — Property Snapshot Runtime Protection

[Incident on #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7885328207) · [019C hold](https://github.com/Lalabot77/LalaRaceAssist/issues/901#issuecomment-7885324886) · [Original cost model](../../Docs/Internal/Audits/Performance_Measurement_009/03_Persistence_And_Snapshot_Performance.md) · [Capture workflow](../../Docs/Internal/Property_Snapshot_Debug_Workflow.md)

## What failed

The incident primary had 2,278 property rows, 10,610 timestamps including four earlier samples, and 176,503,038 bytes. Nine replay restarts and ten primary memory failures appear in the host log. The first eight wraps preceded the first memory warning. Some primary writes succeeded between failures. The final fallback had ten samples. The previous protection list took only the installation tree into account. The separate offline Monitor fixture tested race warnings. Neither that fixture nor the collection scripts stopped a looping host.

The accepted writer and the incident branch share the same failure mechanism. Each update retained all lines, parsed per-cell strings and lists for over 24 million cells, rebuilt the whole table in a UTF-16 builder, then requested another contiguous string to write it. Even rolling-only captures formatted a one-shot body. The 32-bit CLR could exhaust address space on a single append. Twice the accepted writer threw in `StringBuilder.ToString()` in isolation. The incident warning contains no stack or heap dump, so the exact failing host allocation is unknown. The evidence establishes allocation pressure without requiring a persistent leak. The old catch-all retried against independent history in Documents. Failure of both writes could leave frequency capture due on the next tick.

## Reproduction and results

With Visual Studio installed, run `./Tools/Snapshot/Run.ps1` in PowerShell. Optional `-Baseline` extracts the accepted writer from `2eaf6c8f` and **intentionally stresses a disposable x86 process**. Close the host first and allow at least 2 GB of free memory. Both use Roslyn, C# 7.3 and Framework 4.8 references. Each row below is one append in a fresh process to 2,278 synthetic rows with six-character values. Peak working set includes seeding and CLR startup. AppDomain allocation is cumulative during the append. Measurements are illustrative single runs on the desktop.

|Existing captures|File bytes|Accepted ms / peak MB / allocated MB|Candidate ms / peak MB / allocated MB|
|---:|---:|---:|---:|
|16|278,316|10 / 20.2 / 4.8|13 / 16.7 / 0.9|
|256|4,111,116|107 / 58.7 / 73.1|22 / 20.4 / 9.7|
|512|8,199,436|233 / 109.3 / 144.9|31 / 20.6 / 21.3|
|1,000|15,992,796|393 / 175.0 / 245.5|Stopped 3 / 20.3 / 0.008|
|2,048|32,729,356|932 / 405.6 / 563.0|Stopped 4 / 20.3 / 0.008|
|4,096|65,435,916|1,954 / 761.2 / 1,105.9|Stopped 3 / 20.4 / 0.008|
|10,610|169,464,496|OOM after 5,338 / 1,368.1 / 2,316.4|Stopped 3 / 17.5 / 0.008|

The 8 MiB budget fits the 512-column example. See the 018A timings below for the cost to the synchronous update path. A narrow selection can use up to 8,192 captures, enough for an hour at 2 Hz **only if the bytes fit**. Wider rows shorten that window. The writer streams the ordinal union, preserving escaped history, padding absences and staging on the destination volume. The live history cost is bounded by a row and stream buffers, plus the current capture. Total work still scales with bytes per append. No queue, eviction, background writer or replay control runs inside the plugin.

Desktop results on 20 December 2026 from `e24e5a42` against `2eaf6c8f`:

- Visual Studio MSBuild 17.14.60 Release / Any CPU, zero warnings and errors. The project retains x86 output.
- 33 source-extracted checks including 1,200 consecutive automatic writes, marker and previous-value parity, frequency and lap gates, missing values, quote escaping, changing groups, schema reset, exact last column, oversized input/output, malformed order, replacement lock, fallback limit, double failure, injected memory fault and rearm. The fixture substitutes host settings, getters, logging and Documents. The earlier Performance009 source controls and C# probe also passed, including 63 measured wide parity trials.
- Licensed SimHub 9.13.11, non-elevated, loaded v1.1. Virginia McLaren 32-second recorded 1× pass. All seven groups, 57 automatic captures at a 2 Hz setting (median gap 517 ms, maximum 2.394 s), one Event Marker matching all 2,358 rolling values, four historical columns preserved. The primary ended at 637,590 bytes. No snapshot warning. Fallback unchanged. During the pass, 28 primary guard samples peaked at 574 MB private and 484 MB resident across the whole host. This short replay cannot establish long-run host memory stability.
- Both guards observed one restart. Shutdown began 78 ms later, final exit 3.701 s after restart. One trailing column was excluded by the extractor. SimHub reported null references in GraphicalDash DataUpdate and overlay closing during teardown. Treat host teardown as partial. All 331 protected non-log, non-DLL originals and the separate two-root snapshot manifest verified after restoration. At this stage per-lap, limit, interruption and storage faults had isolated coverage only. No live racing or Strategy acceptance credit.

## TASK 018A — CORE — Snapshot Technical Acceptance

### Why the limit stays at 8 MiB

The limiting cost is time spent inside the update callback. A larger file still needs a complete read and rewrite for every new timestamp. Nothing here moves that work to a background thread.

Run `./Tools/Snapshot/Run.ps1 -Scale` for an isolated size sweep. Only the test copy raises the byte ceiling to 72 MiB. Each size starts a new x86 process with exactly the stated input bytes and 2,278 synthetic getters. The probe times the complete rolling-only `WritePropertySnapshotCsv` call, including getter selection, formatting, merging and replacement. It excludes the rest of DataUpdate, real getter costs, the scheduling interval and dashboard work. One warm-up followed by 20 consecutive measured calls adds 15,970 bytes per call. The desktop repeated the sweep in reverse order. Results pool 40 measured calls per size. Peak working set includes setup and warm-up. Allocation is the mean AppDomain allocation per call. Retained memory is a separate measure. P95 uses nearest rank.

|Initial MiB|Median ms|P95 ms|Max ms|Peak working set MiB|Allocated MiB/call|Gen 2 collections|
|---:|---:|---:|---:|---:|---:|---:|
|2|13.51|14.55|14.77|22.11|5.22|4|
|4|19.62|44.60|49.90|21.12|10.12|10|
|8|31.68|58.96|65.00|21.33|21.62|10|
|16|60.25|124.69|259.99|21.88|51.38|12|
|32|106.57|264.04|864.67|22.58|131.62|20|
|64|185.31|193.88|214.34|22.96|266.26|24|

At 60 updates per second, the 8 MiB median already spans about two 16.7 ms intervals. The 16 MiB median spans 3.6 and its P95 spans 7.5. The longest 32 MiB observation exceeded the 500 ms interval requested at 2 Hz. The probe measures potential stalls. It does not count lost frames. Frequency timing restarts after the write completes. The outlier is retained without attributing it to a particular device or collector. Peak memory stayed low but allocation traffic and tail latency rose. Keep 8 MiB as an upper bound and aim for smaller files. For timing-sensitive work prefer a marker, fewer properties or PER LAP, and archive early. A missed event is still missing evidence.


### Installed acceptance on UKSIM

On 20 December 2026 the original licensed SimHub 9.13.11 loaded the Release v1.1 candidate from `c4fdc7a9`. All five controls used the same McLaren Spielberg recording, recorded timestamps and 1× playback, with the LD Standard overlay. The full pass took 158.29 seconds. Host figures below are sampled process values, including other plugins. They cannot be compared directly to isolated process peaks.

- **PER LAP** recorded exactly six columns for six completed laps (10–15), showing player laps 11–16, PER LAP and RECORDING. Offsets were 19.738, 43.145, 66.077, 100.296, 127.834 and 154.836 seconds. The four existing columns survived across 2,358 properties. The file grew from 75,211 to 144,752 bytes. Across 148 first-pass samples, private bytes peaked at 508.6 MB and working set at 425.2 MB. Median private memory in the last two sample blocks was 411.4 then 409.8 MB.
- **FREQUENCY at 2 Hz** began with 430 synthetic columns (7,167,553 bytes, real keys) and a distinct staged Documents CSV. All 430 columns survived. The writer added 150 columns across 2,358 properties, median gap 551 ms, maximum 1.748 s. At 84.926 s the next append would have exceeded the cap. One warning, no retry or spillover during the remaining 73 seconds. Final size 8,384,325 bytes. Across 147 samples, peak private memory was 513.5 MB and working set 426.9 MB. No memory exception. Both detached workers observed the first wrap and process exit.
- **Restart** with that same file reproduced the amber STOPPED message and recovery instructions. ARCHIVE & RESET returned the control to READY. Both timestamped files matched their respective pre-reset SHA-256 hashes. START showed RECORDING and produced 15 fresh columns in a new 182,181-byte primary, median gap 517 ms. STOP and Live ended playback before the wrap. The guard requested normal shutdown after 5.116 seconds in Live. Clean exit.
- Over the entire processes, SimHub reported LalaLaunch.DataUpdate means of 0.846 ms (PER LAP), 0.856 ms (aged frequency including stopped time) and 0.772 ms (disabled full pass). Different callback counts and periods without capture dilute these means. They do not measure individual stalls. The synthetic sweep gives the direct append timings. No hour-long installed soak, live racing or guaranteed frame rate is inferred.
- 41 isolated checks including 1,200 writes, archive collision, partial reset and recovery passed. Guard self-test passed. First-pass extraction returned 6, 150 and 15 columns respectively, reproduced the original Virginia extract byte for byte and rejected missing, repeated or mixed boundaries. Protected originals (331 files) and both snapshot manifests matched after recovery. Storage and memory faults remain injected tests. Original marker parity evidence above is reused.

### GraphicalDash shutdown

|Control|Normal close began|GraphicalDash null references|
|---|---|---|
|018 Virginia, recording|78 ms after wrap|DataUpdate and OverlayEditor_Closing|
|018A Spielberg, PER LAP|87 ms after wrap|DataUpdate|
|Spielberg, frequency already stopped at limit|79 ms after wrap|None|
|Spielberg, snapshots disabled|140 ms after wrap|None|
|Spielberg, disabled, manual title-bar close|47.736 s into playback|None|
|Spielberg, fresh capture stopped, then Live|5.116 s after Live|None|

Both error runs show disconnect and reconnection before close. DataUpdate failed inside SimHub GraphicalDash during its own finalization. The second Virginia error was in its overlay closing handler. Neither stack identified the snapshot writer. The 018A error preceded any repeat close request. Eleven retained earlier replay logs (nine ending in Live) contained neither stack. This is consistent with a timing-sensitive host teardown problem exposed by closing immediately on wrap. It does not establish a pre-existing fault independent of shutdown timing, or prove a causal link to the watchdog. OverlayEditor_Closing did not recur. Use Live before the end as the normal route. First-wrap closure is emergency protection and any teardown fault must be reported separately from capture correctness.

## One guarded test pass

This is the default. See [CORE 018C/D](Successive.md) for the two-race exception and [018E](Termination.md) for the supervised termination changes under review. Never restart playback under the default guard.

1. Reserve the original host exclusively. Follow [replay protection](../../Docs/Internal/SimHub_Replay_Testing.md) for settings, bindings, profiles, histories, host logs and recovery. With SimHub closed run `./Tools/Snapshot/Protect.ps1 -Evidence <fresh-private-before-directory>`. Review both roots, including absence, existing rolling size, archived histories, one-shots and staging files. This script covers snapshot files only. Keep raw evidence private.
2. Run `./Tools/Snapshot/ReplayGuard.ps1 -SelfTest`. Launch the verified build into Live. Confirm normal close exits the process, current log and the exact PID. This Windows harness targets the standard installation. Use one supervised pass per process.
3. **Before START or playback**, run `./Tools/Snapshot/ReplayGuard.ps1 -HostId <SimHubWPF-PID> -Seconds <elapsed-budget> -Evidence <fresh-private-guard-directory>` in PowerShell 7. Budget setup, one pass and a small margin, 10–7,200 seconds total. Require Armed and both growing CSVs (UTC, private bytes, working set). Each detached worker tails new log bytes, checks its peer and has its own elapsed deadline. A restart, diagnostic failure, stale peer or timeout triggers normal host exit. Expected limit stops leave time to inspect the UI. A return to Live allows five seconds for overlay shutdown. The reserve delays its close attempt by 12 seconds. Workers never force-kill a hung host. Keep intervention available for blocked close or loss of both workers.
4. For Strategy and Race Engineer use only necessary groups and a short evidence window. Confirm required keys, including Raw Debug for PitLite. Prefer PER LAP for lap-level evidence. Use Event Marker or short frequency windows for events between crossings. A 1–2 Hz sample cannot prove every transition. Check recorded timestamps, speed, advancing frames and RECORDING. Avoid modal dialogs. If STOPPED appears, check both histories and the log. [Archive and restart](../../Docs/Internal/Property_Snapshot_Debug_Workflow.md#rolling-limits-and-recovery) for a new window. Re-run a missed event.
5. **STOP, then select Live before playback ends.** Verify both results, stderr, final log, restart count and process exit. First-wrap shutdown is a backstop. A second restart, unexpected output, failed exit or missed deadline invalidates the run. Investigate shutdown errors and repeat via Live for a clean result.
6. Run Protect again into a new directory after shutdown. Preserve complete outputs first. Run `python Tools/Snapshot/first_pass.py <saved-SimHub.txt> <saved-rolling.csv> <new-private-output.csv>` on the same host with unchanged time zone and clock. Require one start, exactly one Live or restart boundary, final exit and valid row widths. Only UTC samples from start up to but excluding the boundary qualify. Check each file separately. Never silently splice fallback history. Discard partial extracts on error. Check event coverage and all owning acceptance gates independently.
7. Restore verified originals changed by testing, isolate only confirmed test outputs, check hashes and prior absence in both locations and release the slot. Leave the verified candidate installed.
