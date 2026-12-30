# Ordered persistence over a synthetic day

**PARTIAL.** Two accelerated race histories completed with no lost receipts. Sustained high-frequency confirmations showed a growing cost even with a nearly constant snapshot. There was no elapsed-day test. [Workload source](../../../Tools/Engineer004D/History.cs.txt) · [scaling loop](../../../Tools/Engineer004D/Scale.cs.txt) · [all distributions](Distributions.csv) · [all 36 scaling blocks](Scaling.csv).

## What actually ran

|Run|Elapsed seconds|Committed writes¹|Final journal bytes|Final snapshot bytes|High water²|Shutdown ms|
|---|---:|---:|---:|---:|---:|---:|
|004B confirmation control|17.759|960|550,417|728|Drained each|Unmeasured|
|[Continuous](full.csv) 5,184,000 callbacks|37.032|982|629,126|36,491|1|25.939|
|[Two gaps](gap.csv) 5,180,400 callbacks|37.435|984|631,871|37,429|1|22.464|
|Unprotected bursts|6.918 in 12 drains³|384|220,753|681|32|546.448|
|Continuous small-store scaling|775.945|18,432|10,587,741|734|1|0.038|

¹ Excludes one committed setup record per journal. The history totals include one final shutdown checkpoint after the last per-stint sample. Every reported transaction ID was compared in FIFO order to the journal and final primary. Each qualifying admission had one replacement, receipt and release. The two suspensions additionally produced exactly two positive refusals before provider entry. No outstanding writes, missing outcomes or temporary files remained in these successful runs. No truncation, reset or compaction.

² Includes the active writer. Each workload used its own destination. Capacity samples stayed above 116.02 billion bytes free. The scale run overlapped other offline controls on the same volume. Timings include scheduler, filesystem and instrumentation effects. They establish neither isolated device throughput nor native UI response.

³ Twelve groups of 32 alternating service selections were enqueued under the session monitor. The ordinary unprotected writer committed all 384 in order. Eleven Flush calls and one Shutdown drained outside the monitor. The last group took 546.448 ms. Maximum observed pending age was 637.125 ms. The first four groups in a separate discarded attempt exposed an expired synthetic frame. [Failure record](Reproduction.md#preserved-unsuccessful-attempts).

The two histories drive 60 session updates per synthetic second with one projection per second. Each covers 756 laps over 36 runs, 90-second pit visits, 37 driver records, 12 interruptions, 12 positive and 12 zero service observations, 36 working edits, 72 reports and 44 manual decision changes. Fuel measurements and operator decisions remained separate. The final confirmed 32 L report with 3.20 L/lap was at second 85,350, progress 747.272727, lap 748. Neither final snapshot retained a working anchor. In the gap run two explicit suspensions skipped 30 seconds each. The previously queued checkpoints lost current authority before entry, recorded R without replacement, then a Return committed in each new interval. Only explicit Apply restored the schedules. No speculative retry.

The event writer chooses when to persist. To avoid turning 24 compressed hours into a queue of obsolete observations, the history loop waits outside the callback between synthetic seconds when the writer is busy. It does not call Flush every second. This limits the backlog that the test can observe. The burst loop tests contention separately. No host performance budget or sustained real-time guarantee follows from either.

## Latency

All values below are milliseconds. Distributions use nearest ranks, including maxima. Enqueue through completion includes writer scheduling and publication. Pending age reaches its maximum for each transaction at its completion on this ordered queue. The CSV's `age` samples the oldest item at enqueue only. `wait` is queue delay. Preparation spans serialization through flushed temporary verification. `verify` sums the journal comparisons inside Verify. It overlaps preparation. `append` sums physical journal appends and chain work. Never sum overlapping phase measurements.

|Measurement|Median|p95|p99|Max|
|---|---:|---:|---:|---:|
|Continuous end to end|20.726|31.351|59.464|114.597|
|Two gaps end to end|21.302|25.790|28.278|37.696|
|Continuous callback|0.0010|0.0016|0.0174|1.9150|
|Gap-run callback|0.0011|0.0017|0.0177|1.9532|
|Burst queue wait|276.854|541.395|589.236|619.699|
|Burst end to end|294.625|559.964|605.158|637.125|
|Burst drain|574.165|637.158|637.158|637.158|
|Scale preparation|9.607|13.487|14.890|69.550|
|Scale journal verification|30.961|52.157|54.683|93.212|
|Scale journal append|1.822|2.692|4.577|38.723|
|Scale replacement|1.256|1.568|1.787|8.706|
|Scale end to end|41.736|63.395|66.851|129.873|

The separate **86,400 synthetic opportunities** took 26.206 ms for the loop including object construction. Every ticket delivered once and rejected a second take. This used the isolated monitor and ticket only with one synthetic frame, no disk operations inside the loop, no CORE freshness or interval registry. Median duration rounded to zero at the 0.1 µs counter resolution. The p95 and p99 were one tick, maximum 98.9 µs. The measured writer and callback results are separate experiments.

## Growth and practicality

|Comparable windows|Early median ms|Middle median ms|Late median ms|
|---|---:|---:|---:|
|Continuous, 100 committed writes|19.284|20.779|23.697|
|Two gaps, 100 committed writes|19.334|20.515|22.983|
|Small snapshots, 512 commits|17.034|41.816|64.339|
|Small snapshots, journal verification|7.579|31.308|53.363|
|Small snapshots, physical replacement|1.142|1.254|1.307|

The first and last windows are at the endpoints. The middle history windows straddle half distance by committed count. The middle scale block is writes 9,217–9,728. Continuous history snapshots grew from 14,073 bytes after stint one to 36,491 bytes at shutdown. The continuous journal averaged 640 bytes per committed transaction including setup. The gap journal averaged 641.49 bytes per commit including the cost of the two refusals. Small confirmations averaged 574.39 bytes. Sampled process working sets peaked at 43.26 MB continuous, 43.96 MB with gaps and 120.08 MB during scaling. The latter included repeated new readers and test allocations. No leak diagnosis.

```mermaid
xychart-beta
    title "Median confirmation latency for successive sampled blocks"
    x-axis "Writes completed" [2048,4096,6144,8192,10240,12288,14336,16384,18432]
    y-axis "Milliseconds" 0 --> 70
    line [20.52,27.24,34.77,37.68,43.28,48.95,54.28,59.56,64.34]
```

At 512, 9,216 and 18,432 writes the growing journal measured 293,713, 5,289,323 and 10,587,741 bytes. New stores in the same process took 9.900, 149.517 and 279.922 ms to read it. The 512-write blocks took 8.821, 21.070 and 33.570 s respectively. The [writer](../../../EngineerStore.cs) checks the complete journal repeatedly during a successful transaction. With fixed-size records that makes the total comparison work grow quadratically with the number of writes. The primary stayed within 728–734 bytes. The median comparison increase accounts for most of the observed latency rise. Rolling the backup does not bound this cost.

The scale loop attempted 86,400 physical writes. I used a practicality checkpoint after at least 8,192 writes, evaluated every 512. At 18,432 the **observed mean** projected more than one hour for the full count even with no further slowing. The measured late rate was already about 15 writes per second. At constant bytes per transaction the journal alone would approach 50 MB. These are planning estimates. The remaining 67,968 writes were not run. The growing per-call verification time limited this run. Repeated large histories and bursts could increase pending age and delay shutdown. Assess a bounded verification strategy separately while preserving durable spent IDs, predecessor proof and orphan handling. No performance correction was made.

## Cold reconciliation

Twelve separate fresh x86 processes per completed directory read the original destination, compared the final transaction and left all four evidence files byte-identical. [Restart harness](../../../Tools/Engineer004D/restart.py). Values in ms. With 12 samples p95 and p99 both equal the maximum. Wall time includes startup and exit. In-process read includes first-use costs. No OS cache eviction.

|Workload|Read median|Read p95 / p99 / max|Wall median|Wall p95 / p99 / max|
|---|---:|---:|---:|---:|
|960 confirmations|45.615|49.770|121.006|126.460|
|Two gaps|72.845|74.893|150.410|153.999|
|Continuous|70.549|73.779|146.137|149.874|
|Burst|35.615|36.967|110.681|113.550|
|18,432 confirmations|329.955|347.321|406.904|420.968|
