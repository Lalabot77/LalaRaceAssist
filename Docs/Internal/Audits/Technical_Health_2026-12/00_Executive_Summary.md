# Lala Race Assist · technical health audit

Task 005 · [#937](https://github.com/Lalabot77/LalaRaceAssist/issues/937) under [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [accepted main after #936](https://github.com/Lalabot77/LalaRaceAssist/commit/82e5581e8e8d0bc0b721d8676001c3b5abed3e03) · 17 December 2026

**Protect existing files and startup before optimising the update loop.** A malformed input can lead to replacement of recoverable profiles, settings or markers. A syntactically valid message catalogue can interrupt plugin initialization. These are the four P1 findings. No owner data was examined or changed and no live data loss is claimed.

The product has useful separation between spatial awareness, race order, planning and presentation. The accepted Strategy and Engineer suites provide a foundation. The largest gaps are failed-load recovery, multi-frame state tests and checking what dashboard controls actually invoke. The first performance targets are repeated reads, growing diagnostic history and avoidable allocations. A shared cache or slower telemetry rate is not justified.

**Task 005A · [PR #963](https://github.com/Lalabot77/LalaRaceAssist/pull/963).** The owner accepted these findings as a development backlog. Each proposed fix, test gate and design decision still needs its own review and implementation authority. Current subsystem contracts remain authoritative.

## Scope and counts

[37 findings](09_Prioritised_Development_Backlog.md) across 32 implementation or investigation issues. Four P1, 25 P2 and eight P3. Eight confirmed source or package defects, four confirmed performance inefficiencies, four potential performance opportunities and 21 other items. The latter include six unverified hypotheses, four test gaps, three contract discrepancies, three architectural weaknesses, three maintenance improvements and two documentation discrepancies. Runtime frequency and visible impact remain unmeasured.

## Ten recommended improvements in order

|Order|Decision|Why now|
|---:|---|---|
|1|TH01 #940 protect profiles through startup and End|A failed parse can erase learned state and locks.|
|2|TH02 #941 isolate fallback settings|Later saves must not replace a failed primary.|
|3|TH06 #945 prevent partial marker writes|A one-track edit can affect every track.|
|4|TH35 #961 validate message IDs|Avoid a startup exception from one bad row.|
|5|TH03 #942 restore threat demotion holds|All falling pairs currently bypass hysteresis.|
|6|TH11/04/05/34 #950 #943 #944 #960 validate packages and repair controls|Name existence misses a valid but wrong G7 action.|
|7|TH28/14 #958 #953 isolate engine and warning transitions|Detect timing changes before optimizing.|
|8|TH07 #946 retire unloaded Overview timers|A bounded lifetime fix with a measurable result.|
|9|TH32/17 #891 measure and bound diagnostic cost|Wide history growth can dominate long captures.|
|10|TH09/27/36 #948 #949 #962 reduce stable repeat reads and accessor construction|Keep the same outputs and sample timing.|

Run storage tests on disposable inputs first. Start the #919 replay contract review and #939/#949 matched approach-time measurement in parallel. Quick wins are the tab inventory, helper comparison, G7 binding after intent check and Overview lifetime. Keep structural redesign, rolling retention changes and native substitutions behind evidence.

## Reading order

[Task pack](10_Implementation_Task_Pack.md) · [Register JSON](findings.json) · [Checks and limits](11_Verification_and_Evidence.md)

[01 Performance](01_Performance_Audit.md) · [02 Native SimHub](02_Native_SimHub_Opportunities.md) · [03 Dashboards](03_Dashboard_Audit.md) · [04 Architecture](04_Architecture_and_Code_Health.md) · [05 Reliability](05_Reliability_and_Persistence.md) · [06 Tests](06_Regression_and_Testing.md) · [07 Contracts](07_Documentation_and_Contracts.md) · [08 Build](08_Dependency_and_Build_Audit.md)

Research only. Native rendering, production compilation, installed SDK behaviour, replay recordings, connected iRacing and physical hardware were unavailable in Cloud. No release, merge or production change.
