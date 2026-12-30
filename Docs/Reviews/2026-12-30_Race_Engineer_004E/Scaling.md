# B · Journal cost over 24 hours

**Yes, the current journal is adequate for the representative Daytona transaction volume.** Keep it intact. This is an engineering estimate for one event on one station under the tested write policy. Sustained host latency, adverse bursts, shared admission and operational recovery remain unqualified. A new witness would change the latency budget.

[Review](README.md) · [Qualification](Qualification.md) · [004D measurements](https://github.com/Lalabot77/LalaRaceAssist/blob/56fa17f81bae70471367eb96c328165f7fce34de/Docs/Reviews/2026-12-30_Race_Engineer_004D/Performance.md) · [Windows distributions](https://github.com/Lalabot77/LalaRaceAssist/blob/56fa17f81bae70471367eb96c328165f7fce34de/Docs/Reviews/2026-12-30_Race_Engineer_004D/Distributions.csv)

## Measured Windows baseline

|004D run|Commits excluding setup|Final journal bytes|Early → late median ms|Overall p95 / p99 / max ms|Fresh process median read ms|
|---|---:|---:|---:|---:|---:|
|Continuous history|982|629,126|19.284 → 23.697|31.351 / 59.464 / 114.597|70.549|
|Two reconnects|984|631,871|19.334 → 22.983|25.790 / 28.278 / 37.696|72.845|
|Tight confirmation loop|18,432|10,587,741|17.034 → 64.339|63.395 / 66.851 / 129.873|329.955|

History windows contain 100 commits and confirmation windows 512. Cold measurements are 12 new x86 processes per set without evicting OS caches. The [36 physical blocks](https://github.com/Lalabot77/LalaRaceAssist/blob/56fa17f81bae70471367eb96c328165f7fce34de/Docs/Reviews/2026-12-30_Race_Engineer_004D/Scaling.csv) took 775.945 s in total. The 86,400 physical target stopped at the practicality checkpoint. The separate 86,400 ticket opportunities had no disk traffic.

The fixed-size control isolates the trend better than the history. The primary stayed at 728–734 bytes. Median verification rose 7.579 → 53.363 ms against 1.142 → 1.307 ms for replacement. The verification increase of 45.783 ms is close to the 47.305 ms end-to-end increase. Medians are not additive. Preparation includes some verification. A descriptive least-squares fit of block median ms against ending journal size in decimal MB gives 15.70 + 4.68 × MB (R² 0.997, 36 points). Use only within this series. Scheduling and storage contention were uncontrolled. In the history the snapshot grew from 14,073 to 36,491 bytes and verification rose only 7.368 → 9.235 ms. Journal cost alone cannot explain all history latency.

## Where the work goes

[EngineerStore](https://github.com/Lalabot77/LalaRaceAssist/blob/b46a727b7dac56ca2394896f6eea4d61260d45cc/EngineerStore.cs#L117-L241) serializes cooperating processes with an exclusive lock file per read or transaction. Cold Read decodes and validates the full chain, IDs, destination, records and transitions. It checks the actual primary, backup, absence of temporary, checkpoint lineage, operations and history. Pending P or F can only finish with C on exact installed evidence. A refusal R also spends its ID. Legacy evidence must pass the same predecessor rules. No age-based eviction.

On a warm save, HashSet membership in _spent and _plans is already expected constant time. Recovery audit searches and history preservation can still grow separately. Append checks length, adds and flushes a new chained record, then extends a MemoryStream. **Verify compares the entire journal byte by byte** in 16 KiB buffers against that stream. The lock file does not stop an external editor. File.OpenRead and the append handle are short-lived. Comparing only the ending hash, path, timestamp or length would miss an equal-length prefix edit.

|Successful Write stage|Journal bytes compared|
|---|---:|
|Before proposal validation, then after flushing temporary|2J|
|After P, after admission before replacement, after installation|3(J + P)|
|After C|J + P + C|

J is the prior length. P and C include their line framing. Total **6J + 4P + C** plus independent snapshot checks. Refusal, exception and cold repair paths have different counts. At roughly b bytes per transaction this is O(n) per late save and about 3bn² bytes over n successful saves. Those are logical comparisons, often served from cache. Physical disk traffic is unknown. Cold replay is linear in journal bytes plus snapshot and history validation. Memory includes the full cached stream, growing sets, cold decoding and temporary allocations. 004D sampled process peaks of 43.26 MB continuous and 120.08 MB stress include the fixture and repeated readers.

**Cloud count experiment.** The [disposable probe](../../../Tools/Engineer004E/probe.py) measured 5,896 nonempty JournalMatches scans and **1,853,118,917 bytes** compared for 983 committed pairs including setup. The first two probes saw no journal. Summing the formula using actual line lengths reproduced the counter exactly. Final length 629,126 bytes. The 910 Checkpoint, 72 Report and one setup Save records include no automatic periodic writes. This checks work and ordering only. Windows remains the timing baseline.

## Workload budget

[Session](https://github.com/Lalabot77/LalaRaceAssist/blob/b46a727b7dac56ca2394896f6eea4d61260d45cc/EngineerSession.cs#L570-L718) combines dirty observations in a callback. [Working fuel](https://github.com/Lalabot77/LalaRaceAssist/blob/b46a727b7dac56ca2394896f6eea4d61260d45cc/EngineerOperations.cs#L202-L249) advances a revision without an immediate save. Confirmation, protected reserve, service intent, note or plan changes can save separately. A checkpoint rides an existing save. Suspension, a qualified return, an acknowledged decision and final drain can each create further work. Rejected work can append P/R even when commitments stay flat.

The [004D generator](https://github.com/Lalabot77/LalaRaceAssist/blob/56fa17f81bae70471367eb96c328165f7fce34de/Tools/Engineer004D/History.cs.txt) models 36 × 40 minutes, 110-second laps and 90-second visits. The Cloud projection matched the Windows continuous total. Queue times below are synthetic observation seconds within each stint. These are modeled crew frequencies, not measured race behavior.

|Boundary|Representative Cloud commits|Adverse planning assumption, separate saves|
|---|---:|---:|
|Off-lane lap transitions|720 (20 per stint, seconds 110–2,200). The 21st crossing coincides with lane entry.|860|
|Other dirty observations, e.g. incident changes|12 at second 1,733|60|
|Pit entries and exits|72 at 2,310 and cycle boundary|96 for 48 visits|
|Separate observed service outcomes|24 at 2,325. Twelve interrupted visits added no distinct commit at that second.|48|
|Substitutions|36 at 2,355, yielding 37 driver records|48|
|Working quantity edits / confirmations|0 for 36 edits / 72 reports at 241 and 1,350|0 / 192|
|Service decisions and corrections|44 at second 4|144|
|Extra persisted intent, reserve or note edits|0|144|
|Coverage interruptions|0 in continuous run|72 for 24 × suspension, Return and explicit Apply|
|Plan start, other plan checkpoints and shutdown|2|38|
|Total per 24 hours excluding setup|**982 · 40.9/h · one per 88 s**|**1,702 · 70.9/h · one per 51 s**|

The adverse column is a deliberately additive test budget. Actual triggers can coincide or lose authority. In the Windows gap variant two suspensions generated two R records, two committed Returns and two explicit Applies. It finished with just two more commits than continuous coverage. Do not count every missed lap, telemetry frame, projection or unverified stop as a transaction. Repeated telemetry oscillation or rapid service taps may instead create short queues. Test loss of authority separately from throughput.

- **Representative.** At 60 Hz the continuous history covered 5,184,000 callbacks. Windows callback p99 was 0.0174 ms, max 1.915 ms. Queue high water was one, shutdown 25.939 ms (gaps 22.464 ms). The harness waited between synthetic seconds, so it limits observed backlog. The 88-second mean spacing leaves substantial headroom for ordinary separated writes.
- **Adverse, extrapolated.** At 640 bytes per committed pair, 1,702 implies about 1.09 MB and 5.56 GB of comparisons before extra refusals. Qualify at least 2,000 transactions with full history, refusals and concentrated edits. No worst-case latency follows from the average.
- **Artificial.** The 18,432 loop flushed each confirmation, equivalent by count to 768/h or one every 4.69 s. Approximately 585 GB of logical comparisons at 574.39 bytes per pair. Separately 12 unprotected 32-item bursts reached 637.125 ms maximum pending age and 546.448 ms final drain. A simple 32 × 64.339 ms late-cost illustration gives 2.06 s, near the CORE freshness boundary. It is neither measured queue latency nor a prediction of admission. Never relax current-callback checks to drain a queue.

## Options and decision

|Design|Durability, external changes and recovery|Queue, shutdown and resources|Complexity and decision|
|---|---|---|---|
|A · Current full comparisons|All IDs and receipts retained. Detects sampled byte changes, including same-size edits. Cold reconciliation on switch. Historical limit in A of the review.|Six scans increase writer time and drain tails. No I/O under telemetry locks. Linear retained bytes and IDs.|Low. Keep now.|
|B · Full cold verification plus protected incremental work|Only credible with proven exclusive ownership of the actual journal across the interval, verified file and path identity, no untrusted mutation channel and exact appended-byte readback. Keep all P/C/R/F, predecessor checks and cold repair rules.|Potentially O(new bytes) warm journal checks. Keep ID sets and disk log. Long handles can block peers, readers and restore. Release after ordered drain outside locks.|Medium to high. First experiment if needed. Loss, close, uncertain flush, switch or restore invalidates the cache. Reopen with full replay and independent continuity check.|
|C · Bounded index or validated cache|Existing spent set already avoids repeated journal searches. An exact hot index needs full authoritative lookup on misses. A bounded byte cache needs complete prefix validation or B's protection.|Can reduce retained buffers, with extra reads on misses. Full comparison still scales. Rebuilding on each switch can slow shutdown and return.|Medium. No demonstrated lookup bottleneck. Reject suffix-only, recent-ID-only and metadata-only shortcuts.|
|D · Immutable segments or checkpoint plus append-only tail|Already append-only. A checkpoint must prove prefix identity, preserve every ID, receipt, refusal and plan lineage, and handle interrupted manifest updates. Keep old evidence and verify externally mutable segments.|Potentially faster cold starts under trusted storage. More files, storage, flushes and recovery states. No assured warm benefit.|High. No demonstrated need. No truncation, automatic compaction or replacement of original receipts.|

All options need the same restore policy. A lock on a sibling file cannot justify B. Even an exclusive handle may miss latent prefix damage. If equivalent detection at each current barrier cannot be demonstrated, keep A. A lower-risk trial could accelerate the exact buffer comparison while retaining all six passes. Preserve FIFO, external modification checks, fault outcomes and callback independence in every variant. Revisit only on measured pressure against agreed Windows budgets.
