# Phase 1 results • Windows NTFS and synthetic performance

## Integrity

|Area|Outcome|Disposition|
|---|---|---|
|Original Windows cases|All 45 interruption cuts, 31 additional controls and 960 confirmations passed. Load elapsed 37.65 s, journal 550,417 bytes. Confirmed 960 admissions, installations, releases and new receipts.|GREEN for original controls|
|[Apply continuity](ApplyCuts.csv) and [independent first write](StartCuts.csv)|38 cuts each. Each set had 27 blocked, 2 completed C, 3 completed independent head, 5 verified, 1 spent refusal. Pending by itself never qualified as success.|GREEN for these boundaries|
|[Native Save, Apply, Undo](Native.csv)|96 live children verified by creation handle, PID and full image path before stopping. Four trials per operation at each of 0, 50, 100, 200, 350, 500, 750 and 1,500 µs after the pre-call signal. 96 attempts, admissions and pre-call markers. 27 new primary images, 19 observed return markers, 8 existing C receipts. Zero observed disposal markers before termination.|GREEN for these attempts, AMBER for extended reconciliation|
|Legacy|Both passes of 67 pairs. 20 positive controls per pass, zero exposed negative pairs. Absent, wrong and reviewed proof checked.|GREEN for pairs, AMBER for interrupted enrolment|
|Historical continuity|17 adverse ordinary restoration variants held on two fresh checks each. Intact and four rotations passed. Eleven independent legacy/START damage variants held twice each. Complete coherent restoration of both domains still permits Return.|AMBER, retain joint rollback limitation|
|Duplicate and receipt protection|Uncertain state stayed held. Exact installed bytes with matching proof could complete a missing receipt. Spent request, changed intent, reconstructed operation, duplicate submission and detached Return probes passed where exercised.|AMBER pending full cross-product|
|Faults and concurrency|13 portable and 19 native NTFS cases passed. Synthetic exhaustion, provider change, lost response, stale queued save, subject change, ticket reuse rejection, sharing, peer and mutation controls passed. 32 parked stages for Save and 32 for Apply, each with 600 callbacks. Longest callback batch 18.802 ms. Maximum release-to-drain 43.572 ms.|GREEN sampled writer logic, AMBER remaining environments|

Native blocked / repair / clean by operation were Save 22 / 6 / 4, Apply 24 / 6 / 2 and Undo 23 / 7 / 2. Measured request delays ranged from 147.3 to 4,947.1 µs. A pre-call marker alone cannot prove kernel entry. Eight installations lacked even a returned marker. Cold oracles compared old, staged, primary and backup bytes with the journal, then checked the protected store and challenged duplicates. Never infer a successful release from a killed process. Preserve the previous 004D and 004E failures. Local protection cannot detect a coherent rollback of both domains.

Parked Save advanced the simulated clock and Apply repeated the same decision time with fresh receive stamps. Both checked independent monitor entry, waiting outside the monitor, release and one verified effect. Probes fail when the writer thread holds the telemetry monitor at an instrumented I/O boundary. No global host lock claim. Additional withdrawal paths remain open in the [observation report](README.md).

## Matched performance

Instrumented Release x86 builds ran sequentially on the same Windows host and NTFS volume. Same history generator, schedules, clock and measurement method. Protection settings unchanged. No other qualification workload ran during the pairs. Normal ambient OS and security activity was uncontrolled. No isolated source-level attribution of individual outliers. Extra readings used an independent controller log. Workload files were inspected only after process exit. The 004D history itself performs its own drained checks.

[Nearest-rank latency and timing spans](Performance.csv), ms. Each paired cell gives 004F then 004F1. Completed records exclude explicit refusals, which have their own rows. Every measured ID was compared in order to its journal entry and terminal outcome. Matched history seeds precede the timed records. The controller checked final primary and independent head. Depth excludes transactions already removed from the queue.

|Workload per revision|Median|P95|P99|Maximum|Depth|Shutdown|
|---|---:|---:|---:|---:|---:|---:|
|Continuous, 982 C|41.89 / 42.23|45.82 / 45.52|48.51 / 48.51|54.95 / 61.68|1 / 1|43.28 / 43.14|
|Interrupted, 984 C + 2 R|42.12 / 42.67|45.46 / 46.38|48.19 / 49.39|68.18 / 54.44|1 / 1|42.05 / 43.59|
|12 bursts of 32 unprotected choices|624.88 / 608.81|1157.30 / 1145.44|1232.64 / 1210.37|1308.52 / 1224.02|32 / 32|1196.75 / 1224.03|
|24 zero, 24 override, 24 reset, 128 sequential reports|36.48 / 36.78|39.38 / 39.58|41.59 / 43.43|44.81 / 54.87|1 / 1|Fully drained|

- **Accelerated representative histories GREEN against timing objectives, endurance AMBER.** 36 stints each, 5,184,000 continuous and 5,180,400 interrupted callbacks per revision. Callback P99 was 0.0172 / 0.0220 ms and 0.0173 / 0.0221 ms. No loss, duplicates or undrained work detected. Continuous and interrupted journals ended at 629,126 and 631,871 bytes respectively, each head 1,057 bytes. 004F1 continuous early/middle/late 100-operation medians 40.87 / 42.40 / 44.03 ms. Clock acceleration uses waits. Paced behavior remains unknown.
- **Bursts RED for completion, GREEN for measured shutdown.** Depth 32, ordinary selections deliberately queued without a provider. Wait P95 1120.31 / 1108.35 ms, service P95 42.12 / 40.43 ms. 004F1 first, middle and final groups had P95 1107.14 / 1142.39 / 1185.93 ms. A miss occurs even in the first group. Serial queue accumulation over a roughly 37 ms median write dominates. Journal checks contribute to service and growth. The ordinary separation check on 004F1 was 0.195 ms P95 here. This run does not reproduce a large F1-specific slowdown. No journal truncation, compaction or durability changes.
- **Isolated operations.** 004F1 P95 zero 40.32, 5% override 39.58, reset 41.49, sequential reports 39.40 ms. Four extra matched fresh Apply and Undo trials per build. Apply range 40.93–43.08 / 42.93–45.11 ms, Undo 35.83–38.55 / 37.20–38.55 ms. Small sets support ranges only.
- **Independent START AMBER.** 004F1 review through first receipt 89.17 ms, including 75.99 ms queued completion. 512 sequential reports P95 62.93 ms. Overall 1,026 C and 7 explicit R, 1,026 admissions, installations and releases. Depth 8, maximum wait 289.16 ms, shutdown 332.62 ms, outstanding zero. Journal 657,705 bytes, head 1,054. Three fresh reads maximum 77.47 ms internally, 157 ms wall. Repeat on a paced late start.
- **Cold opening GREEN in measured sets.** Twelve additional fresh processes for each of full, interrupted and burst on each build, 72 total. All under 80 ms internally and 160 ms wall. Event and proof bytes unchanged. No OS cache purge. Controlled-load and extended cold sets remain open.
- **Memory AMBER.** Across 004F1 full and interrupted, sampled peak working set 44,179,456 bytes and managed memory 14,818,532 bytes. No conclusion on long-run drift or private bytes. Extreme workload untested. Thresholds remain callback P99 below 1 ms, completion P95 below 100 ms, normal cold and shutdown below 2 s, burst shutdown below 5 s.

Timing columns can overlap. Snapshot is the ordinary Save copy before enqueue where instrumented. Completion runs from enqueue through publication, service subtracts wait. Preparation includes serialization, temporary write and verification. Journal, file readback, independent checks, proof installation, flush, admission, replace, terminal append and publication have distinct probes. The admission span on ordinary unprotected saves covers the empty gate. A zero for an unreached stage is not a speed measurement. For sample rows, P95 requires at least 20 observations and P99 at least 100.

RETURN TO: Race Engineer Development
