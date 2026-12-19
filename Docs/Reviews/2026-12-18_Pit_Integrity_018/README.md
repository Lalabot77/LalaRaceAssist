# Task 018 · Pit-cycle integrity and race Summary

**Owner review only.** #919 with #901, #915 and #881. No integration, release, simulator operation or profile maintenance. See the [Task 017 evidence and identities](https://github.com/Lalabot77/LalaRaceAssist/tree/fcb481750464481e1197dfe25d5e6e2261afcfb9/Docs/Reviews/2026-12-18_Pit_Cycle_017), laptop #989 and desktop #990. The older letters A–H in those records designate builds. Here A–C designate corrections.

The command centre accepted and formally closed Strategy Task 017. CORE 015 owns documentation and regression-tool consolidation of #991. Do not merge #991 independently. #965 and #967 remain on HOLD with all directed and connected gates intact.

## Checkpoints and integration order

Main at preflight was `a1ac0782bbf4a80f410369f8bd2973b8a2037901`. The owner confirmed #971 at `e03221f645eca8de0283c80b2d1b7d7178769400` as parent. Frozen D `540997efb9f898eb19977b0a9699cb57962b8f0c` differs only under Docs and Tools. Leave #965, #967, #971 and #972 untouched. The command centre owns bringing this stack in ahead of #972 and retesting the resulting shadow integration.

|Review order and branch|Regression first|Tested code|Rollback to|
|---|---|---|---|
|A · #994 · codex/919-pit-publication-once|6706346|f2f1b382e0a71d1f16c3ad09ffba59371350bd0d|e03221f|
|B · #995 · codex/919-pit-continuity|f51aaf6|84d7a845fdc7479ca497232a1b9a77d0bf9945f7|f2f1b38|
|C · earlier service criteria|8a720f4|7be7a225ac776cc4871d3fd50d6e6ab1288a3a3c|84d7a84|
|C · #996 · codex/919-summary-service-stops · owner closeout|c749618|1e34ba12dd5bfaebc6efecfb3649c1066db84254|1b2b7fb for this follow-up, 84d7a84 for all of C|

A alone still permits the first invalid wrap write. B still counts learning dispatches. Hold the complete correction for Windows and observed runtime acceptance. Reject a layer by withholding it and descendants. For rollback after authorized integration, revert the corresponding range newest first on a reviewed branch. Never rewrite shared history. No migration or correction of old CSVs or learned values.

## Changes and limits

1. **A · PitCycleLite.cs.** Changing last-lap times recomputed the same latched pair after a successful take. Spend a private permission when publishing. A held value is stable. Clear pending evidence on reset or superseding entry. Renew only on a moving, non-stall entry. Keep latched measurements visible, retain direct/DTL choice and leave the consumer unchanged. A second entry before the first pair completes supersedes it. Both visits may still be serviced.
2. **B · LalaLaunch.cs, PitEngine.cs, PitCycleLite.cs, PitDebriefEngine.cs.** A wrap could present the falling edge of an unfinished visit, with stale lane and box stopwatches. The direct display guard alone did not protect Lite or the transition flush. Before the edge, use the existing driver generation, team observation, replay and session signals plus clock, lap and restart evidence. Discard incomplete timing, pairing, pending take and collecting debrief. Require outside-lane evidence before a fresh visit. Do not flush an old candidate into a new token. Preserve a finalized debrief. Validate lane and box before publication even if transport evidence is missing. The existing 0–300 s travel band applies after subtracting stationary service. A long repair can qualify. Normal phase detection and profile lock logic remain in their owners.
3. **C · LalaLaunch.cs and SessionSummaryRuntime.cs.** The learning consumer advanced a racing statistic before adoption, even for unserviced travel. Use existing PitEngine lane transitions and InBox samples, scoped to the eligible green epoch. Count once at a confirmed box departure before the finish handoff, with continuous lane exit as a fallback. Trace samples show the running total. The final row also includes an exit after the most recent trace sample. No synthetic lap, duplicate finish, or new column. An open box at finish, a disputed handover or a cooldown visit contributes zero. See [box visit evidence](../../Subsystems/Developer_Tools/Trace_Logging.md) and [driver instructions](../../User_Guide.md#establish-and-lock-pit-lane-loss). FuelCalculatorView.xaml and ProfilesManagerView.xaml change only three tooltip strings. User-facing correction and internal safeguards recorded in RepoStatus and Development_Changelog. Root README and public CHANGELOG reviewed. No release entry or version bump here.

The owner chose completed pit-box visits as the statistic. Seeing InBox during a witnessed lane visit establishes box presence. LeavingBox with an explicitly clear stall flag establishes departure, even if the driver then finishes inside the lane. Without that confirmation, wait for continuous lane exit. A lone LeavingBox phase can reflect track position during transit. A missing stall sample by itself cannot close a visit. The existing Pit System owns phases. A penalty served in the box, a cancelled order or unknown work still counts when the physical visit is confirmed. No service type is inferred. Confirm phase and flag ordering, disputed handovers and short visits in SimHub.

## Regression-first evidence

Use the [source fixture](../../../Tools/CloudFinish/PitCycle/README.md) from C. The historical table is unchanged from #991. Each scenario runs in its own directory. Counts come from entry inputs, observed publications and takes, persistence decisions, debrief completion, box handoff, caller index and CSV parsing. Timers, lane inputs, host and profile storage are controlled doubles. This does not execute the whole host update or prove callback order.

```sh
p=Tools/CloudFinish/PitCycle/run.py
python3 -B "$p" e03221f
python3 -B "$p" e03221f --strict   # expected failure
python3 -B "$p" f2f1b38 --stage A
python3 -B "$p" 84d7a84 --stage B
python3 -B "$p" 1b2b7fb --stage C-service
python3 -B "$p" 1e34ba1 --stage C
python3 -B "$p" 1e34ba1 --strict
```

* Main, frozen D and owner D matched the historical 36 cases. Strict failed with 13 rearming cases and stale behavior. One ordinary visit produced 11 takes, 11 requests and one debrief. Four additional producer checks failed before A. A passes six producer checks and 36 corrected cases.
* Nine interruption probes failed against A. The wrap still reached 509.12 s once. B passes the 36-row comparison, 11 continuity cases, eight raw timing checks and a fresh same-lap epoch control. The 509.12, 509.16 and approximately 509.6 s travel observations are invalid even before considering repeat publication. A rewind with plausible travel and locked/unlocked interruption cases also reject the first request. Constant session time by itself does not cancel the fixture. The 1,800 s repair plus 25 s travel remains valid.
* On B the first C matrix found 20 index, row or trace discrepancies in 52 scenarios. Additional probes exposed late repair evidence, a prior cancellation and unknown compound. All 56 on the prior revision still match [stageC.tsv](../../../Tools/CloudFinish/PitCycle/stageC.tsv), including all original cases. The table remains unchanged.
* The owner closeout controls exposed 11 differences on 1b2b7fb. Ten previously excluded visits actually entered the box, and one departed before checkered while still in the lane. All [62 physical visit cases](../../../Tools/CloudFinish/PitCycle/stageC-box.tsv) and strict producer checks pass on 1e34ba1. Publication, persistence and debrief expectations remain unchanged for all 56 retained scenarios.

|C scenario|Entries / confirmed|Publications / takes|Requests / adopted|Final debriefs|v2 stops|Trace|
|---|---|---|---|---|---|---|
|Ordinary|1 / 1|1 / 1|1 / 1|1|1|0,0 then flat 1|
|Locked|1 / 1|1 / 1|1 / 0|1|1|0,0 then flat 1|
|Two complete|2 / 2|2 / 2|2 / 2|2|2|0,0,1,1,2|
|Consecutive|2 / 2|1 / 1|1 / 1|1|2|0,0,1,2|
|Cancelled order with box visit|1 / 1|1 / 1|1 / 1|1|1|0,0,1|
|Box left before flag|1 / 1|1 / 1|1 / 1|1|1|0,0|
|Missing stall signal before flag|1 / 0|1 / 1|1 / 1|1|0|0,0|
|Drive-through|1 / 0|1 / 1|1 / 1|1|0|flat 0|
|Exit at line|1 / 1|0 / 0|0 / 0|0|1|0,0,1|
|Missing out-lap|1 / 1|0 / 0|0 / 0|0|1|0,0|
|Wrap|1 / 0|0 / 0|0 / 0|0|no row|flat 0|
|Zero|0 / 0|0 / 0|0 / 0|0|0|flat 0|

A locked valid take can update blocked metadata and call save. The learned seconds remain at the seed. An interrupted measurement must produce no request at all, including blocked metadata.

## Verification levels at all three revisions

1. **Compilation · partial.** Isolated .NET SDK 8.0.428 Release C# 7.3. The original fixture against A/B/C produced 0 errors and 13/7/4 warnings respectively. Revised C has zero errors and five fixture warnings. CS0169, CS0414 and CS0649 were unused or unassigned fields in Host and Probe. No Windows WPF compilation.
2. **Automated logic.** In addition to the matrix above, the A, B, original C and revised C Summary-profile runs agree. Timing 39,905, Engineer 51, pure 9, shadow 12,171 and allowance characterization 36 passed. Strict #971 rows and isolation passed. Driver 20 passed, six known #942 failures. DEBUG zero projection still fails. The two historical Summary groups still reproduce. Separate messaging on each revision gave 10 passes and 10 known outcomes. No unexpected failure or acceptance waiver.
3. **Static and integration · partial.** Used accepted main Tools/Test-Programme.py with `--profile summary` in detached candidate trees, supplying missing CloudFinish and Performance009 tooling from frozen D and running accepted Test-Messaging.py with MessagingCases.cs separately. Production files unchanged in each test tree. Classifier, dashboard tests, manifest, archive (17 screens, 528 items, five widgets), persistence, performance and comparator passed. Dashboard audit retained six errors, 23 warnings and 16 informational groups. Three accepted programme/desktop/parallel runner suites passed five tests each. Separate EngineerCloud and integrity fixtures absent. Diff hygiene, project scope, historical table and parsed XAML comparisons passed. No new dependency, export, dashboard binding or CSV layout change.
4. **SimHub · not performed.** No installation, live writes, user data access or connected credit. The [targeted acceptance plan](Acceptance.md) is the next gate. Do not infer acceptance from a different candidate's replay.
