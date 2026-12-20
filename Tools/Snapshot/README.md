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

The 8 MiB budget fits the 512-column example. It keeps the synchronous rewrite short on this host. A narrow selection can use up to 8,192 captures, enough for an hour at 2 Hz **only if the bytes fit**. Wider rows shorten that window. The writer streams the ordinal union, preserving escaped history, padding absences and staging on the destination volume. The live history cost is bounded by a row and stream buffers, plus the current capture. Total work still scales with bytes per append. No queue, eviction, background writer or replay control runs inside the plugin.

Desktop results on 20 December 2026 from `e24e5a42` against `2eaf6c8f`:

- Visual Studio MSBuild 17.14.60 Release / Any CPU, zero warnings and errors. The project retains x86 output.
- 33 source-extracted checks including 1,200 consecutive automatic writes, marker and previous-value parity, frequency and lap gates, missing values, quote escaping, changing groups, schema reset, exact last column, oversized input/output, malformed order, replacement lock, fallback limit, double failure, injected memory fault and rearm. The fixture substitutes host settings, getters, logging and Documents. The earlier Performance009 source controls and C# probe also passed, including 63 measured wide parity trials.
- Licensed SimHub 9.13.11, non-elevated, loaded v1.1. Virginia McLaren 32-second recorded 1× pass. All seven groups, 57 automatic captures at a 2 Hz setting (median gap 517 ms, maximum 2.394 s), one Event Marker matching all 2,358 rolling values, four historical columns preserved. The primary ended at 637,590 bytes. No snapshot warning. Fallback unchanged. During the pass, 28 primary guard samples peaked at 574 MB private and 484 MB resident across the whole host. This short replay cannot establish long-run host memory stability.
- Both guards observed one restart. Shutdown began 78 ms later, final exit 3.701 s after restart. One trailing column was excluded by the extractor. SimHub reported null references in GraphicalDash DataUpdate and overlay closing during teardown. Treat host teardown as partial. All 331 protected non-log, non-DLL originals and the separate two-root snapshot manifest verified after restoration. Per-lap, limit, interruption and storage faults have isolated coverage only. No live racing or Strategy acceptance credit.

## One guarded test pass

1. Reserve the original host exclusively. Follow [replay protection](../../Docs/Internal/SimHub_Replay_Testing.md) for settings, bindings, profiles, histories, host logs and recovery. With SimHub closed run `./Tools/Snapshot/Protect.ps1 -Evidence <fresh-private-before-directory>`. Review both roots, including absence, existing rolling size, one-shots and staging files. The script copies and hashes snapshots only. Keep raw data private.
2. Run `./Tools/Snapshot/ReplayGuard.ps1 -SelfTest`. The controls cover stale and split wrap messages, peer loss, deadline, fault and truncation. Launch the verified build into Live. Confirm normal close exits the process, current log and the exact PID. This Windows harness targets the standard installation. Use an exclusive supervised run with no other host work.
3. **Before START or playback**, run `./Tools/Snapshot/ReplayGuard.ps1 -HostId <SimHubWPF-PID> -Seconds <elapsed-budget> -Evidence <fresh-private-guard-directory>` from PowerShell 7. Budget setup plus one pass and a small margin, 10–7,200 seconds total. Require Armed and both growing CSVs (UTC, private bytes, working set). Each detached worker tails new log bytes, checks its peer and has its own elapsed deadline. On first restart, return to Live, snapshot failure, stale peer or timeout they request normal exit of that process. Losing the initiating conversation does not cancel them. They never force-kill a hung host. Keep intervention available for a blocked close or loss of both workers.
4. Select only necessary groups and the shortest relevant window. Prefer per lap for long tests. Confirm recording, recorded timestamps, speed and advancing frames. Avoid modal dialogs. Verify exit, both result files, stderr, restart count and final log. A second restart, a missed deadline, unexpected output or a failed exit invalidates the run. Stop and investigate before repeating.
5. Run Protect again to a separate directory after shutdown. Preserve the complete raw outputs first. For a single completed pass run `python Tools/Snapshot/first_pass.py <saved-SimHub.txt> <saved-rolling.csv> <new-private-output.csv>` on the same host with unchanged local time zone and clock. Require one start, one wrap, final exit and valid row widths. The extractor uses UTC capture stamps in the half-open playback interval. Check each destination separately. Never assume instant termination or silently splice fallback history. Discard a partial extract on error.
6. Compare against the before manifests. Restore verified originals changed by the test, isolate only confirmed new test files, and check hashes and prior absence in both locations. Leave the verified candidate installed. Release the runtime slot.
