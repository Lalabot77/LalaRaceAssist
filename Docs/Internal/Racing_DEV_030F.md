# TASK 030F — CORE — Racing DEV Accounting, Learning and Finish Integrity

Private evidence is held on UKSIM. Development only. Starting candidate [#1046](https://github.com/Lalabot77/LalaRaceAssist/pull/1046) at `33c99a8b`. Earlier STRATEGY candidates stay independent, including their pinned Algarve evidence. No acceptance, deployment or transfer of historical verification.

## Reconciliation before implementation

| Draft and inspected tip | Relationship to 030E | Disposition |
|---|---|---|
| #965 `402abd90` | Countdown admission and observed expiry already covered by 030E #887. Historical identity assumptions differ. | Retain 030E, including its zero-ID and post-flag protections. |
| #967 `992f5253` | First continuous driver finish, cooldown retention and leader separation already owned by 030E #886. | Keep UpdateFinishTiming as sole driver finish authority. Share its verdict with the last line consumer. |
| #971 `6823dcd1` | Race-entry latch still present. Green witness, actual-only fallback, trace isolation, nullable observations and one append attempt needed. Historical trace intervals conflict with #1048. | Adapt writer and green lifecycle. Use correlated scoring from LapPublication, never derive the score from callback spacing. Keep CORE 022 nullable measurement. |
| #994 `e03ee4c5` | A consumed in/out pair can publish again on an ordinary lap. | Apply publication retirement to the completed-lap implementation. Do not restore value-change detection. |
| #995 `c2ba541e` | CORE 021 already observes continuity, but timing can still survive an interruption. | Reuse travel validation and timer cancellation at the existing boundary. Keep completed Debrief and fuel owners independent. |
| #996 `53136cfe` | Physical visits still incorrectly depend on saved loss. | Adapt witnessed entry, confirmed InBox and departure to current phase and continuity evidence, independent of quantity and timing. |
| #972 `b32a1a95` | Optional private crossing shadow, no required production accounting correction. | Leave diagnostic experiment on its own branch. |
| #1013 `a3ca84fe` | Overlap with #1049 on effective declaration and remaining distance. Its conservative dual-limit consensus and selector assumptions differ from the current limiting-basis contract. | No forecast or selector transplant. Retain actual native distance, genuine dual-limit and timed controls, and 030E post-flag behavior. |

## Risks and controls

Keep crossing, score settlement and file emission separate. Never count a pit-loss save as a service, infer an actual from a plan or repair a historical PB by guessing. Preserve the declared v2 columns. Keep marker capture, profile provenance, Replay storage restrictions, operational safeguards and existing holds independent.

## What changes

- **A · #919.** Later ordinary laps could republish the last in/out pair. The external stop counter advanced with the loss consumer. [PitCycleLite](../../PitCycleLite.cs) now retires the pair, preserves ordinary lap classification and requires a supported travel timer. An interrupted approach discards pending timing and unfinished debrief evidence. [SessionSummaryRuntime](../../SessionSummaryRuntime.cs) counts a witnessed approach, InBox and departure before finish processing. Lane transits, services, loss learning, forecast and plan retain their own meanings.
- **B · #919.** [DataUpdate](../../LalaLaunch.cs) previously latched the Race menu. Observe initial running and start flags under a continuous identity. Freeze actual measured fuel and time at green, observe CORE 022 additions once and seal at the driver’s line. An unrelated or unverified planner comparison stays empty. [Summary v2](../Subsystems/Developer_Tools/Trace_Logging.md) retains its field order and units. The new writer checks existing headers and file boundaries and reserves a distinct trace. An interrupted unfinished race cannot be reconstructed from a late join.
- **C · #1048.** Replacing a PB without split samples used to retain the previous set. [TrackStats](../../CarProfiles.cs) clears that condition on score replacement and accepts only a coherent complete set. LapPublication and the current lap cache still establish the association. Hydration preserves historical bytes. LapRef withholds inconsistent associations. Planner Save no longer rewrites the displayed PB. No change to incident policy, locks, fuel learning or provenance.
- **D · #886 and #1048.** The running fuel path could stop before a lapped driver reached the line. The existing verified driver verdict now requests a deduplicated PER LAP capture and freezes the final trace. Only a matched result from the scoring epoch can supply its time. Settlement, timeout or retirement releases one trace attempt followed by the Summary attempt. An unverified exit cannot create a finish. The overall and class adjudicators, countdown, race horizon and normal fuel crossing are unchanged.

The observation and measurement paths keep their prior authority boundaries. Temporary keys grant no durable identity. Replay may emit diagnostic CSVs in isolated storage. It cannot acquire profile learning, command, recovery or service authority from these changes. No new dashboard properties, dashboard packages, service controls, automatic recovery or simulator actions.

## Verification

| Level | Evidence and limits |
|---|---|
| 1 · Windows | Visual Studio MSBuild 17.14.60, Release / Any CPU, existing x86 WPF, .NET Framework 4.8, C# 7.3 and installed SimHub references. Rebuilds of runtime source `9bea2885` produced SHA-256 `9FA42689EB02C09AF546F4C68AA75B03A56589CB1BBBFD34B724CEC615F024DE`. Candidate retained offline. |
| 2 · Repeatable tests | Three passes each of the original 39,905 finish assertions, 121 integrity assertions, 36 allowance controls, strict Summary and isolated writer, physical accounting, loss, CORE 020–022, PER LAP and Snapshot, matched telemetry, Strategy and Engineer calculation controls. The strict baseline failed five writer goals. The candidate passed all five and the exact v2 checks. The independent persistence, command and precision suites passed. See the packaging exception below. |
| 3 · Static and integration | Reviewed the verified finish call, ordering, active token, per-lap deduplication, PB consumers and v2 schema. Private native and recorded inputs went through selected production methods and file writers with an inert host. Repeated outputs agreed for equivalent inputs. Sampling cadence affected sensor endpoints. Historical grade inclusion and selected host samples were supplied to isolate the writer. This is partial integration coverage. No owner inputs in published tests. |
| 4 · Native SimHub | Deferred by direction. CORE 030E remains installed. No candidate installation, host startup, simulator session or replay. |

### Repeat offline

Run against the Release build in disposable storage. Use [CloudFinish](../../Tools/CloudFinish/README.md) without flags, with `--integrity`, `--allowance` and `--summary --strict`. Use [Summary010](../../Tools/Summary010/run.py), [loss](../../Tools/Racing030F/loss.py), [accounting](../../Tools/Racing030F/accounting.py), [matched observations](../../Tools/Racing030A/test.py), [ActualFuel022](../../Tools/ActualFuel022/test.py) and the existing Strategy and Engineer runners. The fuel harness explicitly retires independent races sharing a key. Repeating the same start within an epoch still cannot reopen a sealed row.

Strategy covered 4,608 timed and 3,888 lap-bound crossings, 5,040 stop cases, 1,440 simulator comparisons, 67 race distance checks and the profile, condition, input and persistence controls. Matched observations covered Live, Record and host Replay. CORE 020, 021 and 022 passed 80, 31 and 12 controls respectively. Snapshot passed 41 checks including 1,200 consecutive writes. Command025, PitMax024, combined and precision passed 244, 293, 86 and 2,034 checks respectively with transport removed. Driver, Messaging, protected file cases and guard self-tests passed.

### Inherited findings and referrals

- **Dashboard and Engineer.** The current branch package lacks the Rejoin signatures sought by `EngineerBindings`. The runner passes 52 publication checks, 899 Engineer checks and 23 packaged expressions before failing the lookup. The same executable against the retained 030E dashboard test set passes the remaining checks, including 48 Rejoin and 240 H2H cases. This qualifies only that fixture. Align the package and test revision separately. Sixteen dashboard contract tests pass. The independent static audit still has six errors, 23 warnings and 16 informational findings, including legacy action names, PitExit references and a helper version.
- **Strategy.** The inherited DEBUG zero-strategy fallback assertion still fails on both baseline and candidate. Keep separate from the corrected release finish matrix. Active-service request interpretation remains evidence only for STRATEGY 020B. Incident eligibility needs a separate decision.
- **Workflow.** The 030E CloudFinish bridge cannot compile the old #996 signatures and frame against modern integrity fixtures. Its own pinned FinishRegression runner passes strict Summary. Keep historical evidence and the current suite separate. No change to playback controllers.
- **CORE.** Existing controls stay open for installed and connected verification. CORE 033 owns shared command investigation. No dashboard or competitor identity inference here.

## Native acceptance plan

1. Obtain separate authority. Preserve the installed 030E DLL and the full rollback chain. Protect settings, profiles, learning and diagnostic storage. Confirm both applications closed before any replacement. Check disconnected identity and logs first.
2. Use a protected recording from before formation through the driver line and score settlement. Require supervision for playback. Capture Raw Debug including all eleven Debug.Host fields, Fuel/Strategy, Car/Opp/H2H, Pit/PitExit and applicable Engineer fields. Mark grid and seated separately. Start PER LAP before green. No field-list change.
3. Compare formation and green fuel, a matched plan and a subsequent edit. Verify a non-service box, a transit and serviced visits independently of loss publication. Check a leader finish preceding the driver, one final marker, terminal time, trace order, additions and mass balance. Allow the scoring window to settle before closure. Parse files and check for duplicate or mixed rows.
4. Repeat with a timed finish, late join, interrupted visit, withdrawal and same-key restart. Confirm no false finish or learning. Check a new best with and without coherent sectors, both conditions and a reload on test data only. Reconcile protected files. Connected persistence and physical operation require their own acceptance.

Keep #881, #919, #886, #887 and the Racing DEV defects open. Retain #903, #1024 and all nine production holds. No deployment, merge or release.
