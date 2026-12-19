# Task 017 · Pit-cycle ownership and duplicate consumption

Analysis only · [#919](https://github.com/Lalabot77/LalaRaceAssist/issues/919) · #915 · #901 · #881 · branch `codex/919-pit-cycle-analysis` · baseline and rollback `a1ac0782bbf4a80f410369f8bd2973b8a2037901`.

**One service can be counted on every later lap.** PitCycleLite makes old measurements ready again whenever a positive last-lap time changes. The automatic consumer deduplicates by completed lap and advances the Summary index before profile checks. The trace maximum therefore grows even when no further service or accepted learning occurs. D recorded 11 stops at Imola and eight at Algarve, each with one finalized debrief. A recorded 11 and seven. E inherited both D counts. Zandvoort D correctly recorded zero. No evidence of extra physical visits or duplicated Engineer trips is needed to explain these results.

**Recommended decision** — authorize a separate producer-only change after review. Grant one publication opportunity per armed cycle while retaining diagnostic measurements. Preserve the current counting contract initially. Decide independently whether to count completed serviced visits, including those without measurable loss. Treat the false exit across replay wrap as a separate persistence safety defect. Even the first 509-second write must be prevented. Preserve all existing user data.

**Programme recommendation** — hold #965 and #967 for their own outstanding evidence, integration and approvals. The inherited #919 failure does not invalidate their scoped timing observations. Hold #971 and dependent #972 for their own gates. No merge, integration, deployment or new activation authorized.

## Review map

* [Exact PR heads, frozen sources and DLLs](Identity.md) reconciles laptop [#989](https://github.com/Lalabot77/LalaRaceAssist/pull/989) and desktop [#990](https://github.com/Lalabot77/LalaRaceAssist/pull/990).
* [Root cause, diagram, register and persistence](Ownership.md) separates entry, service, timing, adoption, debrief and trace.
* [Options, test findings and edit boundaries](Correction.md) compares A/B/C and separates the first change from future work.
* [Runnable source fixture](../../../Tools/CloudFinish/PitCycle/README.md) and [36-case results](../../../Tools/CloudFinish/PitCycle/observed.tsv).
* [Focused future replay procedure](Replay.md) and [independent #965/#967 acceptance review](Acceptance.md).
* [Paste-ready producer task](Implementation_Task.md) uses the repository template. The task text requires new authority.

## Task 017 verification

1. **Compilation** — isolated Release C# 7.3 / .NET 8.0.428 source subsets compiled at current main and frozen A–H. No new Windows/WPF build. Prior host results are attributed separately.
2. **Automated logic** — 36 synthetic scenarios × nine source revisions = 324 scenario runs matching the reviewed baseline, including failures. The additional strict main run exits 1 as expected for 13 scenarios with excess publication and one cross-entry pending case. The independent desktop reflection proof already established 11 takes from one input on A/D/E/F/G/H. B/C source probes reproduce it too. Both standard B/C campaigns matched their expected results. Four additional flag-order observations are reported separately. No corrected producer tested.
3. **Static and integration** — compared each frozen/owner pair outside Docs and Tools, compared producer blobs, traced consumers, reviewed project inclusion and Git merge status. Real writer rows parsed in temporary directories. Pit timers, host, service input and profile storage are synthetic. No production project, package, schema, dashboard, dependency or public behavior change. Property Snapshot list reviewed: yes, existing groups suffice alongside raw chronology, logs and files.
4. **Manual SimHub runtime** — not performed in Task 017. Prior completed and incomplete evidence remains scoped to its own DLL, host and criteria. No private recordings, DLLs, profiles or raw logs in this review.

## Checkpoint and next decision

Fixture checkpoint `7570ca4`. Final documentation commit is the review branch tip, identifiable by `git log -1 -- Docs/Reviews/2026-12-18_Pit_Cycle_017`. Phases 1–8 recorded. The review PR and issue ledger identify delivery commits. Resume only with programme direction. Next decisions are producer authority and parent, service definition, separate discontinuity protection and outstanding B/C directed and connected gates. Keep this review outside release packaging.
