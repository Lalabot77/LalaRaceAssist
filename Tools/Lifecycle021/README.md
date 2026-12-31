# TASK 021 — CORE — Shared Lifecycle Integrity

[CORE 023A on Racing DEV](../../Docs/Internal/Racing_DEV_023A.md) adds restart and serial checks to the Windows runner. Run `python -B Tools/Lifecycle021/test.py` without private inputs for 81 checks. The fixture uses the production verdict, interruption, Debrief reset, PitCycleLite pair and automatic delivery code with inert timers and a counting save sink. A confirmed restart permits one fresh FINAL at a reused lap number. The save count stays unchanged. A direct seek cannot repeat that exception.

The historical results below refer to CORE 021. On [CORE 022](../ActualFuel022/README.md), the candidate fixture observes completed uplifts instead of legacy flow notifications. It adds six independence controls for 33 checks with recordings.

20 December 2026 · LALA-MSI-LAPTOP · [Fuel Model](../../Docs/Subsystems/Strategy/Fuel_Model_Subsystem.md#fuel-lifecycle) · [Package B](../../Docs/Internal/Audits/Shared_Fuel_019/README.md#lifecycle-and-selective-resets)

## What survived CORE 020

At `7c3631b6` the old single deadline was already gone. A witnessed fresh approach can supersede RefuelLearning's deadline. Its consumed visit cannot rearm from mere expiry. The independent legacy gauge, debrief and Summary path still suppresses flow until its old session time is reached. DetectLapCrossing can rebase on regression while the enclosing completed-lap comparison still rejects the entire next race. Summary cannot repair upstream state.

Product `424b15f16201a43b7d1e61299f098ade04b67026` interrupts pending measurements before pit and finish edges. The gauge baseline is cleared before debrief can compare an unrelated fuel level. An interruption preserves the two deadlines and the processed lap number. A witnessed restart also resets those three values. No change to the CORE 020 visit qualification, rate math, persistence, planner, Summary writer or finish latch.

## Reproduce

Run from the worktree on Windows with Python 3.10+, the accepted Git object, Visual Studio Roslyn, MSBuild and Framework 4.8 targeting support.

```powershell
python -B Tools/Lifecycle021/test.py --recordings '<private iRacing replay directory>'
python -B Tools/Refuel020/test.py --recordings '<private iRacing replay directory>'
./Tools/Snapshot/Run.ps1
```

[Runner](test.py) · [Cases](Cases.cs.txt) · [CORE 020 fixture](../Refuel020/README.md). The runner uses the 019 source loader, lap detector and synthetic race pattern with the 020 service host. The admitted crossing dispatch, profile store, before/after lane, box, gauge and notification sinks are modelled. Production code supplies the lifecycle decisions, detector, burn expression, flow window, qualification, authority and save decisions. The compressed clock exercises a second visit inside the prior deadline. This does not execute full DataUpdate or assert CSV rows.

| Identical synthetic control | Accepted main | Candidate |
|---|---:|---:|
| Two 35-lap races, ordinary accepted crossings | 34 | 68 |
| Flow notifications across those races | 1 | 2 |
| Qualified learning opportunities | 2 | 2 |
| Interrupted flow followed by seek outside, notifications | 1 | 0 |

State changes to 5 at lap 35. The ordinary detector processes 1–34 per race. The last line and result are separate. The third race uses a fresh session signal and reaches 102 ordinary callbacks. Checks include grid without green, direct rewind, caution, duplicate laps, broken burn recovery, pending detector, team seat loss, authority, pause, lock and failed storage. All 27 candidate checks passed (25 without recordings). With the optional recording directory the runner also splices the same Imola frames 144000–149000 after two synthetic starts, using raw lane, fuel, stall and service with a fixed lap. Main notified once and learned twice. The candidate notified twice and learned twice. CORE 020 passed 238 including zero unsupported requests in 39 Sebring controls and one per Imola service in all 39 controls. CORE 016 profile case 940 passed 48 against the Release DLL. Snapshot passed 41 including 1,200 writes.

Visual Studio MSBuild 18.12.3 Release Any CPU, .NET Framework 4.8 and C# 7.3 passed with zero warnings and errors. CloudFinish parent parity passed 4,620 assertions. Its offline net8.0 reference packs were missing (NU1100), so only the disposable runner target was changed in memory to net10.0. Eight unused fixture field warnings. Property Snapshot list reviewed: yes. Existing FuelStrategy and PitPitExit group assignments stand.

## Licensed replay

**PASS for the same-token restart and lap callbacks.** SimHub 9.13.11 non-elevated, Loaded v1.1, Strategy tab responsive. Installed LaunchPlugin.dll 1.1.0.0 SHA-256 `07467E5EAF33021F82D2B4601C71F49310216BFDC48BAB36B55DE01EE93EBD69`. Retained prior `7c3631b6` build for recovery.

[Guard procedure](../Snapshot/README.md#one-guarded-test-pass) with one manual rewind, two race segments maximum, 480-second deadline, first automatic wrap shutdown and two growing worker logs confirmed before opening Replay. Used the existing lap logs, no rolling capture. One token throughout Imola 20260312_203911. Paused and sought outside the lane to frame 143834. At recorded 1×, entry at 2523.983 s, lap 23 rejected as a pit lap, box at 2540.600 and exit at 2568.450. Paused after departure, rewound to frame 546 and resumed at 7506. State 1 then 4. Continuous 1× through lap 1 (warm-up) and lap 2 (accepted dry 3.231 L/lap). Exactly one PACE and fuel callback each for 23, 1 and 2. The original trace contains only lap 23. Its separate writer retained the prior line number.

Paused at 21065 of 234179, returned to Live, no automatic wrap or logged error, both guards recorded exit and empty stderr. Both Snapshot destinations matched. The locked car rate was unchanged. Shutdown replaced dry fuel and pace counts 5 and 6 with 1 each. The existing accepted-lap path assigns current sample counts independently of value locks. No other profile difference. Archived test outputs privately, restored the original profile, verified 58 protected files and released the closed host with the candidate installed.

**Limits.** Direct host proof covers the manual restart, not unattended EOF or two complete host races. The two full synthetic sequences and repeated recording window exercise the boundaries without looping the host. Deadline values and qualification in blocked storage are fixture evidence.

## Integration limits

* #967 at `4ae2405` retains independent identity deferral, restart and checkered crossing checks. Missing grid and flag timing remain relevant. The historical last three missing notifications are unexplained. No fallback or result inferred.
* #995 at `132baca` and #996 at `68cb6b4` are held. Reconcile the shared completed-lap and lane reads once before PitEngine. Preserve their interruption veto, completed box count and #971 green capture. No second pit timer or visit counter. This is a source review only.
* Production Summary still starts on Race entry or startup. A new upstream epoch does not guarantee another CSV row. Neither a detector notification nor a saved rate establishes delivered litres. CORE 022 owns that accounting. #993 covers late attachment. Connected team changes still need live evidence on #915.
