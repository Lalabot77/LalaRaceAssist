# CORE 034 — Repository Consolidation, Integration Governance and Programme Recovery

**OWNER REVIEW · Cloud · 30 December 2026 · [#1060](https://github.com/Lalabot77/LalaRaceAssist/pull/1060)**

Start in [Programme status](../Programme_Status.md#task-allocation). That table owns allocation. [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) owns live decisions and exact publication revisions. This directory supplies its integration evidence and action lists. The [012 inventory](../01_PR_Integration_Register.md), [015 branch history](../20_Repository_015.md), [acceptance rows](../acceptance_015.csv) and [Daytona checklist](../07_Daytona_Readiness_Register.md) remain historical evidence.

## Five-minute review

|Decision point|Position|
|---|---|
|Accepted production|main a0c7a37041b4a420c2621bf3f466c76e8a8524d4 via #1019. Previous main f32564950c124cf0f3991f567d3dce7843625754. No production change here.|
|Shared development|#1046 codex/881-racing-dev 4247f5dd0df6403021310b763936a77961b9931b, 39 ahead and zero behind main. 030F accepted offline. Keep existing ref, pending [transition](Governance.md) approval. Current origin/main policy remains mandatory.|
|Installed, owner-reported only|UKSIM 030E 33c99a8b333f0ee0675992e7e2e2e3b6263d436c, LaunchPlugin.dll 1.1.0.0 SHA-256 436E50DC3FDF8B7281936430DACEBD86A20F2E9F238CA9B6406C933F5FBF8C1C. Preserve [030D and earlier rollback chain](https://github.com/Lalabot77/LalaRaceAssist/blob/4247f5dd0df6403021310b763936a77961b9931b/Docs/Internal/Racing_DEV_030E.md). Strategy 005B DEV/PREVIEW 0.5.0 and Engineer DEV 0.1.1 are distinct installed assets. No laptop DLL inference.|
|Immediate risk|Zero-ID calculations can work while physical commands remain denied. Independent dashboard guards can block the same action. Prioritise 033. Retain #1012 restart reset and #1054 selector corrections. Do not replay the old Strategy chain.|
|Integration bottleneck|#1059 persistence and #1041 pit operations diverge from #1030. DEV already contains earlier Engineer code. Qualify 004F1 and 004G, then reconcile 008 against approved DEV. Keep 026 admission separate from commands.|
|Authority now|Implementation commissioning paused. Laptop WORKFLOW 002IB6A may continue offline. Existing desktop CORE 030 may assess private monitoring evidence only. All production holds remain. No Daytona readiness.|

[Source and workstream review](Reconciliation.md) · [Sequencing, decisions and housekeeping](Plan.md) · [Operating policy proposal](Governance.md)

## Inventory and method

Snapshot **2026-12-30 14:19:36 UTC** after opening #1060. Initial 78 open issues, 45 drafts and 94 heads became **78, 46 and 95** solely through this allocation. The self row records first publication e7baeed3cd452ff8edae0f7ea5c27f0e8c9009e3. Counts, diffs and conflicts refer to that cut. The containing commit cannot include its own hash. Resolve the reviewed revision and subsequent observations on #881 and the PR. Never exempt that ref from drift review.

* [Issues](issues.csv) includes actual labels and last update, proposed owner, priority, action, evidence state, dependencies, intake candidate and individual remaining gate. Read the issue and discussion before acting. Bare numeric dependencies refer to GitHub unless part of a task code. DEV means the proposed integration line. “Merged” refers to implementation only. Owner disposition is pending for every proposed administrative action.
* [Pull requests](pulls.csv) is the candidate register. Each row names head, declared target, target PR if stacked, live and reported base, common ancestor, files, exact conflicts, evidence, disposition and gate. Confidence is confidence in that scoped source disposition. A candidate can be required yet conflicting. PR URLs use https://github.com/Lalabot77/LalaRaceAssist/pull/ followed by the number.
* [Branches](branches.csv) includes both merge bases, exact ahead/behind counts, exclusive commits unreachable from **all** other inventoried heads, child PRs, literal branch references in tracked Docs Markdown, text and CSV on main and DEV, review batch and disposition. An empty reference cell cannot exclude other branches, dashboards, issue links, local work or private evidence.
* [Recent PRs](recent.csv) covers all 20 closures since 18 December UTC, including 16 merges. No issue closed in that window. #989–991 evidence was consolidated through #999. #1000 was closed separately. Retain their original refs. #1001/2/3/5 startup protection, #1004 inventory, #1006 Snapshot, #1007–9 fuel, #1010/11 guards and #1019 administration are already on main.
* [Source matrix](source.csv) covers 191 PR-relative root C#, XAML and project deltas, with Git blobs at PR merge base, head, main and DEV. Empty blob means absent. Counts compare positive line multiplicities over the same base, ignoring order. Treat them as search aids only. [Package matrix](packages.csv) separates archive bytes from installed identities. Exact unchanged non-Docs paths among each PR's changes are listed in identical_main/dev. List fields use a vertical bar.
* GitHub connector searches used separate open issue and PR filters, both creation orders and a 100-result limit. Both sets fit a single page. Individual PR metadata and issue details plus full #881 discussion were checked. Git ls-remote --heads enumerated the entire namespace. Full local history and blob comparisons avoid API diff truncation. Git cherry found no additional whole non-merge patch matches outside ancestry within the PR deltas. Literal transfers and adapted hunks still occur.
* Local git merge-tree conflict previews used current target tips without checkout or ref changes. GitHub's six conflicting drafts reported older base SHAs. Five conflict only in docs (#956, #965, #1012, #1013, #1015). #985 also conflicts in LalaLaunch and SessionSummaryRuntime. Against 030F, 38 drafts conflict somewhere, 23 in production source or project files. These counts include overlapping stacks. Textual compatibility cannot establish authority, safe ordering or native correctness.
* Cloud cannot inspect UKSIM or laptop worktrees, unsent commits, protected profiles, actual loaded binaries, local recordings, private cuts, installed dashboards, physical keys or online roles. Reconfirm all locally before cleanup, deployment or acceptance. No private data copied.

## Verification of this register

1. Compilation inapplicable to the plugin. No solution input changed. No Visual Studio build on Cloud.
2. Four isolated reporting tests passed. On exported 030F, 16 dashboard validator tests passed. #1058 button checks repeated with 030F registration passed 468 characterisation cases, including the denial behaviour.
3. Git graph, source, archive and link checks passed. The independent contract audit still fails with six errors. See [findings and boundaries](Reconciliation.md). Property Snapshot list reviewed: yes. ResolvePropertySnapshotGroup still routes Fuel to FuelStrategy, Pit/PitExit to PitPitExit, RE/H2H/Race to CarOppH2H, ShiftAssist to ShiftAssist and Debug to RawDebug. No properties, settings, log contracts, packages, public release notes or runtime behaviour changed. Review routing again on actual implementation.
4. Manual SimHub runtime not performed. Out of scope for this investigation. No deployment or installed verification.

## Maintenance

At commissioning CORE checks #881, current main, approved integration and dependency tips, branch exclusivity and local reservations. Update the [allocation table](../Programme_Status.md#task-allocation) and affected rows only. Each stream supplies the intended correction, exact parent, candidate, rollback and verification debt. At push or closeout record new identities on #881, refresh affected comparisons including descendants, and update evidence links. Preserve historical rows at their original scope in Git. Reconcile other writers before publication.

Run from a full checkout with all recorded objects available after fetching the relevant refs. Python 3.9+ needs no packages.

```sh
cd Docs/Internal/Programme_Consolidation_012/Integration
python3 -B test_check.py
python3 -B check.py
python3 -B check.py --remote
```

The default validates relationships, counts, candidate trees, package hashes and document targets offline. Remote mode checks every branch, including this PR. After publication supply --publication with the independently reviewed full #1060 SHA from #881 to compare its successor. A newer head, removed ref or added branch requires review. Never substitute the live tip just to clear an alert. Re-query GitHub for issue changes, PR bases and state, labels and new discussion separately. The tool neither updates rows nor authorises cleanup.

Weekly and before each integration or release, CORE should repeat the full inventory, resolve new dependencies, review stale labels and evidence, then issue a separately selectable action batch. Preserve all in-flight work and record skipped items on #881.
