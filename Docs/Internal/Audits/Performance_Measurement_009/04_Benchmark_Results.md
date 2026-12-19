# TASK 009 — Performance Investigation and Measurement Tooling
## Reproduction

From repository root with standard CPython 3.12 and assertions enabled, use a disposable OS temp location. No network, recordings or external packages needed.

~~~sh
python3 Tools/Performance009/check.py
python3 Tools/Performance009/compare.py
python3 Tools/Performance009/bench.py
~~~

A = actual production execution, none on this baseline. B = unchanged source with stubs (Windows pending). C = independent algorithm. D = source counts. E = host verification required. [Captured C results](isolated.json) preserve runtime, kernel, byte counts, peak and distribution. Timings have no acceptance threshold.

### C · Cloud Linux x86-64 CPython 3.12.14

One untimed warm-up, 21 independent extensions of the same seeded file per size, perf_counter_ns, median / nearest-rank p95 / maximum in µs. Read cached file, decode, parse, union, sort and encode in memory. No output write in the CSV timer. Check full expected bytes after timing. One additional traced run for peak Python allocations live during operation, excluding seed and expected output. Shared host scheduling, GC and filesystem caches affect tails. No CLR allocation or RSS inference.

|P × final captures × value width|Final bytes|Calculated cumulative output bytes|µs median / p95 / max|Peak traced bytes|
|---|---:|---:|---:|---:|
|20 × 10 × 4|1,246|7,555|46 / 71 / 199|169,202|
|500 × 10 × 4|28,606|173,155|1,290 / 3,012 / 3,147|686,748|
|500 × 100 × 4|254,416|13,022,050|7,998 / 9,156 / 10,456|5,229,768|
|500 × 1,000 × 4|2,512,516|1,259,270,500|83,345 / 90,162 / 99,170|51,368,361|
|500 × 100 × 32|1,654,416|83,722,050|38,000 / 39,728 / 39,780|18,095,768|
|500 × 1,000 × 4 capped at 60|154,056|149,615,070|4,469 / 6,730 / 7,529|3,179,166|

Five-character keys, eight-character synthetic stamps, ASCII and CRLF. At column k size = 16+7P+k(9+P(1+width)). Sum over captures using min(k,60) for hypothetical retention. Cap case seeds 59 prior samples and excludes eviction. 1,000 at 2 Hz represents 500 seconds of scheduled opportunities. Repeated dummy stamps isolate width. These byte totals model output volume, not physical I/O. Controls cover legacy reset, comma/quote, absent and added rows. Python csv does not establish exact C# parsing.

JSON controls include serialization, direct overwrite or same-folder stage + os.replace, and readback. Same bytes each pass, 22 timed/traced plus one warm-up write per case excluding seed. At 20 rows (830 bytes), direct 208 / 336 / 565 µs and staged 166 / 436 / 888. At 2,000 (86,890 bytes), direct 839 / 1,234 / 2,176 and staged 964 / 1,095 / 1,108. No flush guarantee, contention, backups, Windows sharing, Json.NET or schema migration. No speed ranking justified.

### D and C · deterministic

check.py checks source order, row read sites, two loop lookups, 26 distinct registrations and wide read/sort/write. Deliberately sensitive to line drift. Counts assume paths in 02. The 36-row JSON matrix crosses 12 scenario labels with 20/30/60 Hz for ten seconds. Idle has callbacks but no connected work. Entries and exits place one edge on the last poll. Missing represents connected missing rows. Reset, seek, history and class labels specify workload envelopes for 05, without simulating those engines. Filter column assumes slots equal rows with a valid player. In real sessions sparse arrays can stay full. Duplicate ceiling covers two normal fields only. At 60 Hz pit entry gives 621 calls and up to 74,520 repeated fields at 60 rows. No timer used.

### B · prepared, NOT RUN

Run Tools/Performance009/Run.ps1 in Windows PowerShell with Visual Studio Roslyn and Framework 4.8 targeting pack. It builds x86 C# 7.3 outside the solution, using unchanged SignalProvider and RejoinAssistEngine plus verbatim LalaLaunch 16507–93 and 16653–16722 under a test class. Recheck ranges when rebasing. Fake host returns fixed game frame, 5 km track, missing estimates, player fallback index 0, one near rival when possible, and simple mutable plugin fields. No SimHub lookup cost. Logging is inert. Only GUID temp paths are written.

For empty and two-read accessor loops (False = fresh, True = reused) and 1/20/60/64-slot Update, warm 1,000 operations then 21 × 10,000 including dispatch and checks. Wide 500-row benchmark seeds 9/99/999 columns outside each timed call, one warm-up then 21 single extensions including actual temp rewrite. Verify every output line. Capture stderr frequency and CLR, stdout CSV. Divide ticks by frequency and operations per batch, compute median, 20th sorted sample and max. Domain allocated bytes include harness noise, Gen0 is process-wide. Repeat fresh processes and reverse case order before decisions. Excludes evaluator arbitration, real getters, fallback paths and installed host. No inferred p99 from 21 batches.
