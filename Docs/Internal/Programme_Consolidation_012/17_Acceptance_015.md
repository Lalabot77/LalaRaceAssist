# Windows acceptance register · CORE 015

[Current programme](Programme_Status.md) · [All 144 dispositions](acceptance_015.csv) · [Decision gates](18_Decisions_015.md) · [Work packages](19_Corrections_015.md) · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)

**19 December 2026. Four build gates passed among 135 originals. No production PR has full acceptance.** This register supersedes planning-time status and reconciles two independent host reports. The owner withdrew the simultaneous trial requirement. No concurrency, live driving or cross-machine timing equivalence is inferred.

## Scheduling after CORE 014 closure

CORE 014 is formally closed and approved for archiving at #989, commit abbbe9c. All subsequent local verification runs on the desktop only until further notice. This supersedes the dual-host allocation for future work. In the CSV, `assigned` preserves the original allocation and `host` records the campaign attribution after R05 transfer. Neither column schedules a future run. Keep the historical rows intact. Use the same scenario ID with a new desktop attempt ID for missing criteria or a changed candidate.

The 21 untouched laptop originals now belong to the desktop queue. They comprise T1/T3-B, T1–T3-C, T1–T4-D, T1–T4-E, Clock-B/C/D/E, Finish-C/D/E and Shadow-E. Preserve the five historical build passes including the local control. Retain all scoped observations, failed attempts and unfinished criteria. A laptop-specific control stays attached to its original machine. Demonstrate any required desktop safety or comparison control locally. No additional row, acceptance credit or retest follows from the transfer.

## Counting rules

The CSV is the single disposition list. Join `scenario` to [verification.csv](verification.csv) and [desktop_matrix.csv](desktop_matrix.csv) at #988 for all original ranges, requirements, child variants, evidence and roles. The CSV retains the criteria, required events and minimum focus. Also apply [Strategy #982](../Task_015_Acceptance.md), the [full matrix and linked cards](05_Consolidated_Verification_Matrix.md), [collection rules](13_Evidence_Collection.md) and [stage exits](11_Desktop_Campaign_012B.md). Originals stay frozen. [Desktop012B](../../../Tools/Desktop012B.py) defines the reserves and [Parallel012B](../../../Tools/Parallel012B.py) the six local controls. Strip `-local` to find a local parent. Do not feed this manual crosswalk back to the fixed-allocation validator.

|Unique scope|PASS|FAIL|PARTIAL|NOT RUN|BLOCKED|Total|
|---|---:|---:|---:|---:|---:|---:|
|Originals attributed to laptop|4|2|16|21|0|43|
|Originals attributed to desktop including R05|0|8|18|20|46|92|
|**Original programme**|**4**|**10**|**34**|**41**|**46**|**135**|
|Comparison reserves|0|1|2|0|0|3|
|Host controls|1|0|3|2|0|6|
|All distinct records|5|11|39|43|46|144|

PASS requires evidence for the row at its assigned scope. FAIL preserves an explicit row failure even with successful child checks. PARTIAL means useful but incomplete evidence, including scoped observations from an interrupted or directed run. Child failures and inherited faults remain open even on a partial comparison. NOT RUN means no qualifying attempt identified for that stimulus, including unscheduled supervised cases. BLOCKED means a specific prerequisite prevents execution. There are 35 untouched H rows plus 11 paired A profiling rows blocked by the installed H join. Build-H and Safety-H have offline evidence only. No new failure or pass is inferred from an unobserved edge. Stage 6 is a decision outside the denominator.

|Original stage|PASS|FAIL|PARTIAL|NOT RUN|BLOCKED|
|---|---:|---:|---:|---:|---:|
|1 · Commissioning|0|1|2|0|0|
|2 · Critical runtime|3|3|7|9|0|
|3 · Engineer|0|2|15|11|0|
|4 · Integration|1|4|10|4|16|
|5 · Owner, performance and connected|0|0|0|17|30|

## Chain of evidence

- [#989 at abbbe9c1](https://github.com/Lalabot77/LalaRaceAssist/blob/abbbe9c18200f3cd6ff16b0c1b6e164b6c863c80/Docs/Internal/CORE_Task_014_Laptop_Verification.md) and [laptop closeout](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7824500100) report 5 PASS, 2 FAIL, 19 PARTIAL, 24 pending across 50. No private laptop row export was available here. This is a **report-based reconstruction**, using Release and full-suite results for Build-B/C/D/E and Build-A-local, explicit D failures, 15 other measured rows including two reserves, Safety-A-local and the documented partial T5-E, T6-D/E evidence. The latter three use existing service, clock and diagnostic observations only. Use the final report as the historical source. If a child result cannot be substantiated, retain the gap and seek only the missing evidence on desktop. No laptop access or rerun is required.
- [#990 at c6ce101b](https://github.com/Lalabot77/LalaRaceAssist/blob/c6ce101b8b59029a4e1cb7d7241139ebb538be59/Docs/Internal/Programme_Consolidation_012/16_Desktop_Acceptance_013.md) and [batch closeout](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7852028491) match the desktop worksheet of 138 including reserves and placeholders for laptop work. It has 9 FAIL, 20 PARTIAL and 109 pending. Move desktop Build-D/E to local controls and retain original Build-D/E on laptop. Desktop R01-A-local and R01-Eoff-local remain NOT RUN. Do not add the two raw sheets or count child assertions as rows.
- [Transfer on 18 December](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7841325380) moved the complete wet Algarve family from laptop to desktop due to unavailable media. Match original **R05-D, R05-Eoff, R05-Eon** one-to-one to the same desktop IDs. The three sealed desktop handoff entries match the desktop ledger by run, build, installed DLL, recording and verdict. These desktop results replace the three pending laptop allocations in full. The desktop comparison uses local D and E, separate fresh seeds and the full 0–1486 s recorded 1× range. Each is FAIL. No laptop rerun or transfer required.
- [Build and package manifest](builds.csv) and [#991 binary crosswalk](https://github.com/Lalabot77/LalaRaceAssist/blob/fcb481750464481e1197dfe25d5e6e2261afcfb9/Docs/Reviews/2026-12-18_Pit_Cycle_017/Identity.md) distinguish original branches, frozen source and final post-runner binaries. #991 cites an earlier #990 revision. Use the later report above for G and the final worksheet. Both hosts used SimHub 9.13.11. Visual Studio MSBuild Release / Any CPU reported zero warnings or errors on laptop A–E and desktop A/D/E/F/G/H. Desktop Build rows retain PARTIAL for full suite limitations. Preserve skipped and source-only cases, the original G/H WPF fixture mismatch and scoped adapter results. No installed H.

## Findings by scenario

|Scope|Retain|Outstanding or failed|
|---|---|---|
|Laptop R01 and R02|A exposed false expiry and relatch. B rejected the sentinel and cleared on completion. C retained +43.4 s distinct from leader +37.1 s. D and both E modes produced 12 trace laps and zero stops on R01. B/C/D cleared sampled prior state through the next grid.|Pre-D trace ended at 11 and starting fuel was zero. R02 has a gap and ends before green. Finish order, eligible warning, reset, plan and connected variants remain.|
|Laptop R03/R04|One physical service each. A reserves establish 11/7 reported stops. D wrote the final lap once, with 35/12 laps. E off/on reproduced D. Retain 17 full laptop passes plus the separate master-off probe.|**R03-D, R04-D FAIL** at 11/8 stops. E's inherited writer failure remains a blocker. E comparison rows stay PARTIAL pending causality and precision checks. Preserve A control limitations including the Imola observation interruption.|
|Desktop R05|One authoritative driver latch per run. No eligible Summary or trace on late join. E logging off silent and on throttled.|**All three FAIL** for partial wet burn and early display freeze. Explicit retained-plan mismatch and after-zero source parity missing. Positive writer evidence belongs to eligible races.|
|Desktop R06|Two real services. Solo mid-race, no eligible row. In E-on all 59 usable forecasts identified overall P1 and player. No team or 24-hour coverage.|**Both E originals and D reserve FAIL** for incomplete dry burn and false exit with durable write at wrap. Keep first pass and transport failure separate.|
|Desktop A/F/G|Drive observed one owned visit through relief. F/G tracking gaps preserved prior laps, withheld unobserved duration and points, rejected stale edits and invented no trip. Both reopened the automatic pit panel on a second visit. G cancelled both draft exits. Off preserved three eligible laps.|**Safety-A FAIL** on orphan temporary data. F/G/H exact assembly storage probes passed at their limited scope. Cold restart, save faults, active Shift, attribution, Gap-A and full viewer coverage remain. Later G loops excluded.|
|Desktop Solo, Spot and Reset|G removed F's numeric self-gap. Spot-G withdrew rank in 33 loss samples with physical slots available. Reset-G cleared sampled state through the grid.|**Solo-F and Solo-G FAIL** on inherited false expiry and relatch. F also showed a numeric self-gap. Two G held-rank boundary columns need attribution. Paused F is directed evidence only. Reset needs prior populated state and a continuing race.|

[Task 017 #991](https://github.com/Lalabot77/LalaRaceAssist/blob/fcb481750464481e1197dfe25d5e6e2261afcfb9/Docs/Reviews/2026-12-18_Pit_Cycle_017/README.md) contributes isolated source and real-writer evidence across main and A–H. Its 324 scenario runs matched the historical baseline. Strict main remains red for 13 excess publications and one stale pending case. Its synthetic profile sink cannot prove file persistence. Task 017 added no Windows rows and tested no correction. [Task 018](18_Decisions_015.md) adds separate isolated correction results on #994–996. None of those identities is a frozen A–H build. Retain original failures until corrected installed evidence is recorded in a separate follow-up.

## Strategy integration amendment

Tasks 017 and 018 are development complete. **Strategy development is on HOLD.** The owner approved the sequence #965 → #967 → #971 → #994 → #995 → #996, then reconciliation of #972. No further Strategy implementation or production merges are authorised. The following entries supplement the frozen register. They add no Windows credit and leave all 135 original criteria, three reserves and six controls unchanged.

|Review|Disposition|Remaining acceptance|
|---|---|---|
|#991 · `fcb4817`|Research accepted for documentation and regression-tool consolidation|Preserve historical fixtures and diagnostics. No independent merge.|
|#994 · `f2f1b38`|Single-publication pit cycle on #971|NOT RUN on Windows. One invalid write remained possible at wrap.|
|#995 · `84d7a84`|Required replay-discontinuity protection on #994|NOT RUN on Windows. Verify the first write is prevented under both lock states.|
|#996 · `bad0466`|Completed pit-box counting on #995|NOT RUN on Windows. Verify the 30-column Summary v2 contract and nine-field trace.|
|#972 · `3db6318`|Existing shadow still based on #971|BLOCKED for reconciliation and corrected-parent parity. Retain existing E evidence separately.|

Apply the [targeted desktop requirements](21_Strategy_Desktop_015.md) alongside the [full campaign](18_Decisions_015.md). No gate is waived or transferred between candidates.

## Verification of this register

CORE 015 changed documentation only. Compilation and manual SimHub testing were not performed because no executable input changed. Automated worksheet testing passed all ten cases in `test_desktop012b.py` and `test_parallel012b.py`. Static checks covered scope, identity, frozen criteria, dispositions and repository coverage. These checks do not validate private host measurements. Property Snapshot list reviewed: no, registration and routing are unchanged. No inventory, tooltip, feature guide or public release note changes are needed.

For reuse, preserve each closed attempt and exact original source, parent, final DLL, package, host, media family, role, seed, logging, range, speed, actual sample spacing and complete child records privately. Match by source frame and epoch. Do not splice, average, borrow another host's timing or replace a failure with a later pass. Reopen only affected comparisons on changed inputs or conflicting evidence. The laptop restored 315 protected files with no additions. Desktop verified its normal DLL, 3,308 protected files and 531 post-smoke browser guards after isolating initial shared WebView writes. Retain the isolation exception and any failed attempts.
