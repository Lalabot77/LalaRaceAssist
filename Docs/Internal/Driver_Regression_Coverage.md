# TASK 008 — Automated Regression Infrastructure

[Guide and commands](Automated_Regression_Testing.md) · [PR #969](https://github.com/Lalabot77/LalaRaceAssist/pull/969) · [programme #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [testing #901](https://github.com/Lalabot77/LalaRaceAssist/issues/901)

## Implementation report and checkpoint

2026-12-17 · baseline and rollback bc49138fa10790527f06b90837d5cee9618e19c5 · branch `codex/958-driver-regression-infrastructure` · tool commit 6453b4e. Internal only. No behavioral changes. Retain existing text identities for now. Catalogue and arbitration tests protect the coupling without a production migration.

1. **Compilation** passed in Linux with SDK 8.0.416, C# 7.3 and zero final warnings or errors. Production Visual Studio MSBuild Release / Any CPU and Windows x86 runner NOT RUN.
2. **Automated logic** passed 20 source cases with six additional KNOWN observations. Production assembly and independent models NOT RUN. Two complete TSV runs were byte-identical and matched concatenated suite selections.
3. **Static and integration** passed M.catalogue. In disposable test copies, changing one input or expectation per passing case produced 21 matching FAIL rows. Examples included recovery at 10000 instead of 9999 ms, 51 instead of 50 km/h in spin, 90% instead of 89% throttle and an incorrect 52 s sequential total. Returning the prior level from the test probe produced six XPASS rows. Both combined and XPASS-only runs exited 1. These were runner controls, with unchanged engine source. No production, project, dashboard, Strategy assertion, dependency, user data or CI diff. Property Snapshot list reviewed: yes, ResolvePropertySnapshotGroup still routes MonitorSystem to FuelStrategy and no exports changed.
4. **Manual SimHub** NOT RUN. Offline-only tooling needs no deployment. The owner accepted the advisory infrastructure in TASK 008A. Run the guide on Windows and record production assembly results under #901, Monitor runtime evidence under #953 and driver runtime evidence under #958. Keep #942 open for separate remediation. Use [replay procedures](SimHub_Replay_Testing.md) for runtime work. No mandatory release gate.

## Coverage register

All rows are SOURCE-BASED EXECUTION unless marked static. PASS means observed output matched the stated expectation. Windows candidates are pending PRODUCTION EXECUTION. Local evidence in the last column remains RUNTIME REQUIRED unless marked DLL. Prior coverage comes from the [audit](Audits/Technical_Health_2026-12/06_Regression_and_Testing.md) and baseline Tools. No equivalent driver sequence suite existed on main. Engineer bindings use sample text and Strategy tests include planner-level service examples.

### Monitor System · [#953](https://github.com/Lalabot77/LalaRaceAssist/issues/953)

[Contract](../Systems/Monitor_System.md) · [catalogue](MonitorSystem_Messages.csv) · [parameters](SimHubParameterInventory.md) · [logs](SimHubLogMessages.md)

| Test | Expected invariant | Actual | Outstanding evidence |
|---|---|---|---|
| M.catalogue (static) | 21 severity and text pairs including both levels of each repeated label | PASS | Review wording against rendered overlay |
| M.output | All rows map to expected colors, state, enum and exact owner predicates. Trim and deduplicate | PASS | DLL and dashboard colors |
| M.toggle | Ready by default, replace even at lower severity, reject while disabled, enable resets ready | PASS | DLL and settings/action wiring |
| M.policy.csv | Watch through recovered eligible except neutral texts. Correct categories. Repeats suppressed, severity changes dispatched | PASS | File settings, actual rows, header, lifecycle writes and failure latch |
| M.policy.priority | Fuel health blocks pit and traffic. Pit blocks traffic. Traffic replaces stale. Opponents precede CarSA then H2H | PASS | Trigger timing, authority, warmup, repeated traffic logs |
| M.policy.recovery | Recovery visible at 9999 ms, ready at 10000 ms, replacement survives expiry | PASS | Actual update cadence and duplicate recovery restart |
| M.policy.stale | Launch first at 60 s, one repeat after another 60 s, log recovery once, surface Rejoin, clear on reset | PASS | Session token dispatch, stale fuel predicates and log sinks |
| M.policy.pit | Phase 2 suppresses refuel and MFD plus predictive baseline caution. Service baseline and exit exception retained. Post-exit inhibit lasts through exit lap | PASS | Evaluate with real pit transitions, observer mode, fuel state and finish inputs |

M.output and M.toggle exercise MonitorSystem directly. M.policy uses selected LalaLaunch methods with supplied state. No claim about the full caller chain, eligibility or real telemetry. Replay a fuel fault competing with pit, traffic and stale warnings, enable transitions and recovery. Compare display, overlay, log times and event CSV.

### Rejoin Assist · [#958](https://github.com/Lalabot77/LalaRaceAssist/issues/958) and [#942](https://github.com/Lalabot77/LalaRaceAssist/issues/942)

[Rejoin contract](../Subsystems/Rejoin_Assist/Rejoin_Assist.md). Prior evidence was a static audit. The R942 cases include three adjacent and three skipped-level drops.

| Test | Expected invariant or diagnostic | Actual | Outstanding evidence |
|---|---|---|---|
| R.thresholds | Strict 10/5/2 s thresholds and immediate escalation to danger at 1 s | PASS | Raw EstTime interpretation |
| R.slots | Ignore NaN, far and spike samples, pit, NIW and self. Respect short arrays, final slot and null positions | PASS | Multiple simultaneous rivals and live slot mapping |
| R.fallback | Missing EstTime gives 6.25 s from distance, stationary proximity can still signal danger. Invalid player indices characterize current scan | PASS | Decide invalid-index policy |
| R.dropout | No candidate retains TTC at 799 ms, expires at 800 ms. Empty array clears severity | PASS | Dropout across reset and reconnect |
| R.suppression | Pit, IsOnTrack=false, race start and pit exit override spin logic | PASS | Garage telemetry, Launch and host gating |
| R.spin | HOLD BRAKES at 50 km/h with 5 s TTC, safe text at 51, blank on linger, MsgCx override and reset | PASS | Overlay, physical override and spin replay |
| R.linger | Low-speed off-track latches at 1 s. Cleared reason hides text. Both time and speed required for dismissal | PASS | High-speed and stopped delays |
| R.rewind | S/F wraps safely, smaller backward step detects wrong way, Reset clears history | PASS | Actual seek, pause and session handoff |
| R942.CAUTION.CLEAR | Hold 1000 ms | KNOWN CLEAR at +10 ms | #942 |
| R942.WARNING.CAUTION | Hold 800 ms | KNOWN CAUTION at +10 ms | #942 |
| R942.DANGER.WARNING | Hold 600 ms | KNOWN WARNING at +10 ms | #942 |
| R942.WARNING.CLEAR | Observe bypass, policy open | KNOWN CLEAR at +10 ms | #942 |
| R942.DANGER.CAUTION | Observe bypass, policy open | KNOWN CAUTION at +10 ms | #942 |
| R942.DANGER.CLEAR | Observe bypass, policy open | KNOWN CLEAR at +10 ms | #942 |

Retain the prior level across valid samples in a separate approved fix. Review skipped levels, invalid and missing samples, reset of cached TTC, rewind and EMA before changing semantics. Verify the adjacent boundary and interruption vectors in the guide, then replay spin messaging and suppression. The current tests establish source behavior only.

### Other driver engines · #958

[Shift contract](../Subsystems/Shift_Assist/Shift_Assist.md) · [pit contract](../Subsystems/Pit_System/Pit_Timing_And_PitLoss.md)

| Test | Expected invariant | Actual | Outstanding evidence |
|---|---|---|---|
| S.enabled (CORE 028, isolated) | One registered Boolean follows edits, toggle and reload independently of all four engine states. Snapshot group ShiftAssist. | PASS | [Windows restart and native values passed](../Reviews/2026-12-28_Shift_Assist_028A/README.md). Driver samples pending under #1036. |
| S.gears | Reject 0 and 9, rearm after shifts only below reset RPM | PASS | DLL, gearbox and gear profile mapping |
| S.cues | Throttle and cooldown gates, urgent at 1 s once, reset rearms | PASS | DLL, audio timing and physical output |
| S.rate | 4000 rpm/s predicts 5600 rpm threshold, spike blocks two samples | PASS | DLL and real sample jitter |
| P.service | Sequential 51 s, IMSA 31 s, NEC 41 s. Precomputed fuel time avoids double scaling | PASS | DLL, pit box countdown |
| P.bounds | Invalid regulation falls back, invalid durations sanitized, NEC clamps and fallback | PASS | DLL and configured inputs |

## Selection and remaining gaps

Shift and pit service combine high cue or timing risk with low isolation cost. Shift exposes a clock delegate and returns decisions independently of sound and learning. Pit service is stateless. Keep #901 planning, #950 dashboard validation and parallel Engineer evidence separate.

| Deferred owner | Risk and existing evidence | Cloud opportunity and constraint | Windows or connected acceptance |
|---|---|---|---|
| Standing Start | High, abort and retention, audit only here | LalaLaunch uses driver authority, timers and saved results. Isolate capture before replay | Verify launch controls, abort and persistence |
| Pit phases | High, missed stop and double consumption, planner indirect | PitEngine uses three stopwatches, host and cycle history. Build aligned lane and box frames | Replay drive-through, service and exit |
| Opponents | High, wrong race target, Engineer overlap | Synthetic ties need roster, class and authority data | Connected multiclass target changes |
| CarSA | High, stale spatial identity, parallel #938 flag probes | Reuse those fixtures after reconciliation, add slot reuse, missing flags and sector invalidation | Connected NIW and rewind |
| H2H | High, stale gaps, no full sequence here | Requires coordinated spatial and race checkpoints and lap references | Compare both targets through reconnect |
| Native class | Medium, labels, catalogue audit | Static cache and JSON require disposable root and fresh process | Verify installed fallback and labels |
| League Class | High, incorrect membership, indirect race evidence | CSV, manual and roster precedence need isolated inputs | Compare class replacement and race order |
| Dashboard resolver | Medium, stale state, Task 007 structural only | LalaLaunch session and activity inputs need host adapter | Render in SimHub across session transitions |

Use disposable Windows roots for [Task 006 fault injection](Audits/Persistence_Startup_006/README.md). No real profile recovery, connected iRacing, WPF, audio device, physical control or dashboard rendering was exercised here.
