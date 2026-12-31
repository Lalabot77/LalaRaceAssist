# D CORE 023A — Racing DEV Pit Debrief Reconciliation and Iterative Regression Correction

**OWNER REVIEW · 31 December 2026 · UKSIM Desktop · offline only.** [Activation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8231598393) · [First DEV checkpoint](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8231375457) · [Assignment](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8239760267). Topic `codex/915-core-023a-racing-dev` starts at `f460d92d8903f2d4d9f6543eaa372d82840ffc73` and targets `codex/881-racing-dev`. Production remains `1946bf3d845c1348f231fc47134a21064adf8bfe`. Tested implementation and fixtures [`c12adb37`](https://github.com/Lalabot77/LalaRaceAssist/commit/c12adb371cf2141a6985dd6e72cbc24ed4a8b7be). No integration or installation.

## Reconciliation

| Evidence | What DEV already does | Decision |
|---|---|---|
| [#1012](https://github.com/Lalabot77/LalaRaceAssist/pull/1012), `59894949` from `f3256495` | CORE 021 recognises a witnessed race restart. Its fuel reset alone leaves the old Debrief FINAL, log and ordinal intact. | Forward that verdict once before PitEngine. Adapt the Debrief reset and synthetic cases only. Preserve the historical branch. |
| [030C](Racing_DEV_030C.md) and [030D](Racing_DEV_030D.md) | Host observation, driver qualification, outside re-arm, correlated delayed results and race limits already exist. | Retain current admission and callback order. Keep the observation fixture on the updated private signature. |
| [030F](Racing_DEV_030F.md), including #994–996 work | A discontinuity cancels untrusted timing and unfinished collection. A scored pair can be consumed once. Physical boxes and nullable fuel are independent of a published loss. | Leave those paths intact. An ordinary interruption retains the last FINAL and ordinal. Only a confirmed restart retires the previous race's serial, service and diagnostic state. Full session retirement still resets both producer and reader. |
| Retained entry serial | The historical watermark blocks the BAD override but a prior token, speed or finite loss can still populate the new entry. | Reject every serial through the retired producer value before latching any field. A newer serial can supply late evidence, including zero. No entry-estimator change. |
| [Same-number control](../Reviews/2026-12-18_Pit_Cycle_017/Correction.md) | The automatic save guard compares lap numbers across same-token races. It can consume a fresh pair without offering it to Debrief. | The first automatic candidate after a confirmed restart may finalize the current Debrief even on that lap number. Spend this allowance on the first take, including a different lap. Keep the save comparison, lock, debounce, learning, loss and Summary paths unchanged. |

## Corrective runs

1. On unmodified DEV a private diagnostic run reported 18 failed checks across two restart sequences, including follow-on errors from stale state. The diagnostic host continued after each failure to capture the full sequence. The checked-in runner stops on failure.
2. Adapting the historical reset restored stop one. The retained zero still appeared as measured. Filtering entry evidence at the retired serial fixed this, including delayed SAFE and NORMAL values and a late old callback after a fresh line.
3. The initial 60-check suite passed. An added production PitCycleLite and automatic dispatch case reproduced a missing first FINAL when two races finished a visit on the same numeric lap. The Debrief-only delivery change passed the expanded sequence. A direct seek still receives no new allowance.
4. Rebuilt and repeated the final 81-check lifecycle suite with the actual interruption and Debrief retirement sections. Failed runs remain private. No tolerance or existing acceptance criterion changed.

## Verification

- **Compilation.** Visual Studio MSBuild 17.14.60 rebuilt LaunchPlugin.sln Release / Any CPU, x86 WPF, .NET Framework 4.8, C# 7.3. Zero warnings and zero errors. Offline LaunchPlugin.dll 1.1.0.0 SHA-256 `11165560A9344D03924A9A241D9E6C45488CBD176D93EBA41E612551601A4C4D`.
- **Automated.** Three consecutive unchanged rounds of all 13 suites below passed. The source, fixture and binary fingerprint matched before and after every round. The isolated source fixtures also report unused or unassigned test fields. They do not run the entire host callback.
- **Static and integration.** Reviewed both finalization routes, the serial producer and consumer, the shared reset fields and the save and accounting guards. Property Snapshot list reviewed: yes. Existing `Pit.` and `PitExit.` names stay in `PitPitExit`. No registration, log schema, package, project, command, storage or dashboard binding change.
- **Native and connected.** Both deferred by owner. The prior installation and private recordings give no candidate runtime credit.

| Per-round checks | Result |
|---|---|
| [Lifecycle021](../../Tools/Lifecycle021/test.py), [Refuel020](../../Tools/Refuel020/test.py), [ActualFuel022](../../Tools/ActualFuel022/test.py) | 81 lifecycle checks, 80 refuel checks and 12 sealed rows. Includes retained FINAL, interrupted visits, a handover, transit, a stationary hold, fuel only, fuel with tyres and measured zero versus unavailable. |
| [Loss](../../Tools/Racing030F/loss.py), [accounting](../../Tools/Racing030F/accounting.py), [writer](../../Tools/Summary010/run.py) | Single consumption, delayed and invalid pairs, eight physical-accounting rows with terminal traces, strict writer isolation and reopening controls. |
| [CloudFinish](../../Tools/CloudFinish/run.py) default, `--integrity`, `--allowance`, `--summary --strict` | 39,905 finish assertions, 121 integrity assertions, 36 allowance controls, five strict Summary goals and exact v2 rows. |
| [Observations](../../Tools/Racing030A/test.py), [Snapshot](../../Tools/Snapshot/Run.ps1), [Strategy](../../Tools/Test-Strategy.ps1) | 93,129 checks with private file inputs across Live, Record and Replay models. Snapshot 41 including 1,200 writes. Strategy includes 4,608 timed crossings, 3,888 lap-limited crossings, 5,040 stop cases, 1,440 simulator comparisons and 67 distance checks. |

Run Python fixtures with `python -B` from the worktree and the PowerShell fixtures after a Release build. Observations without the private inputs run the synthetic subset. Use the [030F instructions](Racing_DEV_030F.md#verification) for combined coverage.

**Broader controls.** CORE 016 passed 179 isolated persistence checks. MAX, combined and precision passed 293, 86 and 2,034 checks. Command025's SDK selector found only SDK 9 and requires SDK 8. The 030F Windows compiler procedure passed all 244 transport-free checks three times. Driver reported 22 passes and six known #942 cases. Messaging reported 14 passes and six known cases. Dashboard and governance unit tests passed 16 and six. Pure finish passed nine.

**Inherited findings.** The separate DEBUG zero-projection expectation failed identically on the parent and candidate. Engineer passed 52 publication, 891 synthetic Engineer and 23 package checks before the same missing Rejoin expression on the archived 030F DLL and the candidate. The candidate executable passed with the earlier pinned package set, including 48 Rejoin and 240 H2H checks. Keep current package alignment and the prior dashboard audit open. No package substitution for acceptance.

## Recorded evidence and open questions

- Nine isolated numerical runs using the retained 030F inputs matched the previous Summary fields after excluding schema and write timestamp, with the schema checked separately by the writer suite. Every trace cell, capture count and loss count matched. These runs exercise the accounting paths. The same-token verdict is covered synthetically.
- The 030H Lime Rock matrices distinguish a lane transit, a stationary hold and serviced visits. The first visit reached awaiting-out-lap without a corresponding first final log before a later visit. This recording supplies no confirmed same-token restart. Keep that timing question and service wording separate. Road America showed an empty in-race Debrief and interrupted post-finish evidence without a counted service.
- Both completed Daytona practice finals matched their preceding entry-line estimates, including an excessive estimate. PitEngine estimates time over the first compliant distance using line speed with a low-speed floor. A long distance or near-stationary crossing can inflate that estimate before Debrief reads it. Loss persistence received separate values. Refer distance origin, speed floor and reset or retirement handling to [#888](https://github.com/Lalabot77/LalaRaceAssist/issues/888). No change to the estimator or marker learning.
- The previous numeric save guard still withholds a second automatic save on the same lap number. A completed Debrief is independent of permission to save. Review that persistence policy separately with [#992](https://github.com/Lalabot77/LalaRaceAssist/issues/992). No new authority for #915 handover learning, commands, profiles or recovery.

## Owner review and recovery

Only after separate approval, integrate this exact reviewed topic into the unchanged DEV parent. Verify the resulting tree, rebuild, repeat the affected suites and record the [required checkpoint](Programme_Consolidation_012/Integration/Governance.md#integration-checkpoint) on #881 before further intake. Leave #1046 unmerged and retain all nine production holds. Before integration leave the draft unmerged for rollback. After integration use a separately approved revert PR against DEV, preserving the first parent and all evidence.

For later supervised testing, capture Pit/PitExit through a prior FINAL, witnessed grid and zero-lap running on the same token. Verify EMPTY, stop one, one fresh line, one final log and a repeated lap number. Repeat with interrupted service, a pause, a seek, a real token change and a connected driver exchange. Compare measured fuel, physical visits, independent loss requests, the driver line and settled trace. Check a transit and a hold separately. Never infer a penalty duration from the service countdown.
