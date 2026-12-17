# TASK 010 — Verification and checkpoint

**Baseline and rollback** 57be68e52dbc933f1247dcebae12f4109bfcb6cd, clean checkout. Branch task-010-919-race-summary-prep. Fixture 10a331d pushed. Final audit commit, PR and clean-state checkpoint recorded on [#919](https://github.com/Lalabot77/LalaRaceAssist/issues/919). Resume by comparing issue, origin/main and git status including untracked paths. Review [decisions](Decisions.md) before any implementation. No production changes in this branch.

## TASK 010A — Research acceptance in #978

The pre-merge main and rollback reference is 5d7b9a3fa4d94ccf78e4d84230f931a49aaa03b5. The complete Summary010 characterization passed again with the same 30 v2 fields. Only documentation and isolated test tools differ from that main. The strict harness below returned the same five expected failures on both main revisions.

| Known lifecycle defect | Original 57be68e and updated 5d7b9a3 | Separate draft #971 e03221f |
|---|---|---|
| Trace shared across keys | One file with laps 11, 1, 3 | Separate traces |
| Entry overrides green evidence | 30 L, 1244.2 s, forecast 1 | 28 L, 1234.2 s, forecast 0 |
| Final lap lost | Lap 12 missing | Lap 12 once |
| Late join counted as complete | Seven-lap row | Excluded |
| Duplicate start reopens result | Extra two-lap row | No duplicate |

Only the research and fixture are accepted. Keep #919 open for [decisions](Decisions.md) and [Windows acceptance](Windows.md). Review countdown validity #965 (#887), then first driver finish #967 (#886), then the Summary candidate #971 (#919) separately. None of these drafts is included here. See #919 for the accepted merge SHA and rollback checkpoint.

## Reproduction

Use Python 3 without optimization, Git and .NET SDK 8 (tested Linux 8.0.418). Use trusted revisions only. The first command pins baseline behavior, including KNOWN defects. Revisit those expectations on any port. The separate strict checks express proposed outcomes. Use the draft harness from its own detached checkout, without copying its implementation onto main.

```sh
python3 -B Tools/Summary010/run.py
git fetch origin codex/919-summary-epoch
git worktree add --detach ../review-919 e03221f645eca8de0283c80b2d1b7d7178769400
cd ../review-919
python3 -B Tools/FinishRegression/run.py --summary --strict --revision 57be68e
# Run each strict command separately. Both main revisions return 1 for the five known defects.
python3 -B Tools/FinishRegression/run.py --summary --strict --revision 5d7b9a3
# The isolated candidate returns 0.
python3 -B Tools/FinishRegression/run.py --summary --strict --revision e03221f
```

1. **Compilation.** No VS MSBuild or WPF/SimHub on Linux. LaunchPlugin.sln Release Any CPU .NET Framework 4.8 unverified. C# 7.3 net8 Release isolated builds only. Local fixture 0 warnings/errors. Draft harness over baseline 8 CS0649 warnings (unused match snapshot inputs), 0 errors. Draft over candidate clean.
2. **Automated logic.** [Fixture](../../../../Tools/Summary010/Fixture.cs.txt) and [reader](../../../../Tools/Summary010/run.py) passed characterization. Task 008 temporary source pattern. Six unchanged production files, actual disk writers, synthetic planner/profile returns, Info sink and direct callbacks. Independent CSV parser and literal expectations. No independent lifecycle model. Draft harness also executes extracted timing methods, with synthetic host, authority inputs and event adapter differing by revision. No full DataUpdate loop, WPF solver, PitLite or learning execution.
3. **Static and integration.** Reviewed call sites, authority, reset/order, snapshot grouping, project includes, history, schema, documentation and draft diff. See [map](README.md). Source integration establishes the writer handoff only. No change to plugin build inputs.
4. **Manual SimHub.** Not performed. [Windows task](Windows.md) required for completion because of live validity, ordering and persistence risk. No real profiles, recordings or user telemetry used.

## Results from this run

- Characterization wrote four parsed 30-field records and one nine-column trace. French numeric culture, quoted comma, double quote and embedded CRLF round-tripped. Entry forecast 1 survived edits to 0 and null. Other rows preserved 0 and blank. Two indexed stops, additions 4.5 + 2.5 L, 10 + 7 − 1 = 16 L over four laps and 400 s. Independent pace 90.5 s (2) and burn 3.5 L (1). Wrong-key add and repeated lap ignored. No cooldown overwrite.
- Known defects reproduced. Trace 1,2,3,2,1 mixes races, omits post-finish lap 4, ignores rewind to 1 within the second race and retains an abandoned lap. Replay true with sentinel −1:−1 wrote a no-stop row and another after restart. Direct NaN start serialized as text. A replacement start dropped abandoned totals, then 200 s and 4 L divided by eight laps gave misleading 25 s and 0.5 L per lap.
- Strict baseline failed **all five** proposed checks. Keys shared laps 11,1,3. Start 30 L, 1244.2 s and forecast 1 survived simulated green at 28 L, 10 s and forecast 0. Lap 12 arrived too late. Late join and duplicate start emitted rows. Four rows with distances 12,1,2,7. Timing notified at +44.2 and +156 s, only the former persisted for that start.
- Separately on #971 all five passed. Seven rows (12,1,1,1,1,1,11), eight race traces including abandoned, plus two filename probes. First trace 11,12, only +44.2 notification, 1234.2 s, 28 + 4 − 2 = 30 L, predicted 0 and actual 1. Includes rolling, timed and prescribed distance, caution, post-green edit, missing flag, changed car, interruption, seek, repeated grid, MANUAL and mismatch. Its host explicitly supplies IsReplay true. This proves isolated replay writes can occur even there. No evidence of universal host behavior.
- Static risks still open. Existing empty or wrong-header files append unchecked, no automatic repair. Append exceptions can escape the logger, and the invocation log precedes success. Same-second collisions, nonfinite samples, loss of authority, delayed lap validity and mid-service exit need separate host or failure-injection controls. Do not treat passing characterization as acceptance.
