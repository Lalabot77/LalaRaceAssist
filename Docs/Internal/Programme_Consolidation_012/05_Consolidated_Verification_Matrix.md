# CORE TASK 012 — Programme Consolidation

## One exclusive runtime, independent verdicts

For the desktop use [CORE 012B](11_Desktop_Campaign_012B.md), [recordings](12_Recording_Capabilities.md) and the [joined worksheet](13_Evidence_Collection.md). The schedule below is the original comparison baseline. The six-stage plan adds comparison reserves and final acceptance. No conditional shortcut has been approved.

[135 scheduled rows](verification.csv) · [exact commits and ZIPs](builds.csv) · [STRATEGY #982 criteria and controls](../Task_015_Acceptance.md) · [recordings](../Replay_Matrix_2026-12-14.md). Copy the worksheet to private storage. Every row starts PENDING. A row can require repetitions or multiple events. Create a child record for every actual run, repetition, variant, missing edge and individual criterion. Fields marked PENDING must be populated from the installed host. No DLL SHA, recording hash or SimHub version can be inferred from a source commit.

|Batch|Required coverage|Credit limits|
|---|---|---|
|A–E · 20 continuous|All 16 original runs plus four E controls, 45,694 s. Execute E verbose off before on. Apply the original R01–R06 gates including LIVE on R01-D, matching MANUAL on R03-D if eligible and identical E inputs. Repeat T1–T6 as applicable.|A records known defects. B no sentinel expiry, C first driver distinct from leaders, D green and final line once, E diagnostic parity. Run T5 against D. Preserve separate connected acceptance per PR.|
|A/F/G/H · 23 additional continuous|Daytona Drive, Off, Gap and Spot from zero, solo and reset controls per worksheet, 41,055 s. A shares R01-A as its solo control. Use A as actual baseline even where defects reproduce.|[F laptop gates](https://github.com/Lalabot77/LalaRaceAssist/blob/5575937/Docs/Reviews/2026-12-17_Race_Engineer_Cloud/Laptop.md) and [G laptop gates](https://github.com/Lalabot77/LalaRaceAssist/blob/6bf6f0d/Docs/Reviews/2026-12-17_Race_Engineer_Cloud_2/Laptop.md) apply in full. H repeats interaction checks against both E and G. One exclusive runtime per PC. Only use a second machine after [commissioning](14_Parallel_Testing.md).|
|Directed and local|[Driver coverage](../Driver_Regression_Coverage.md), [Summary tasks](../Audits/Race_Summaries_010/Windows.md), [MSG gates](../Audits/Messaging_Recovery_011/Windows.md) and [performance protocol](../Audits/Performance_Measurement_009/06_Windows_Profiling_Plan.md). Include settings and learning hashes, driver-only authority and crew fallback.|Separate pause, rewind, cold start, disabled tracking, manual changes, same-key restart, #931/#938/#939 evidence, audio and physical controls. Compare observed steps to actual recording coverage. Do not credit a partial race for a missing green or finish.|
|Connected and endurance|#902–904, #915–917. Safely supervised grid, finish, swaps, observer and spectator, reconnect, repeated service, real flags, confirmed roster and operational fallback. Pair command acknowledgement with actual delivery only when explicitly authorised.|No post-merge deferrals assumed. Preserve unknowns. No deliberate incident, unsolicited dispatch or dashboard import into the user's installation. A looped short replay cannot establish endurance.|

### Evidence rules

Ranges in the CSV use seconds from playback start unless marked otherwise. Continuous means **1× with record timestamps from zero**. Never pause, splice, seek or accelerate those runs. Capture the preceding and following samples for each event and a common session-time / lap index. Align Zandvoort +38 / +44.2 / +156, Imola 29.1 / 39.5 and Algarve 42.1 / 50.0 only as historical clues. Daytona 20261209_002845 is running-only. Observe 890–1125 and around 2457. The paired Daytona team recordings are separate observations.

Use [Property Snapshot guidance](../Property_Snapshot_Debug_Workflow.md) and [replay procedure](../SimHub_Replay_Testing.md). Pair nominal 2 Hz group snapshots with raw context, actual spacing, logs, synchronized video and permitted higher-rate evidence for sub-second transitions. Record race/session IDs, track, limits, timer, flags, role, roster, camera, active user, position, surface, pace age, P1 and player lap arrays, box, lane, service and burn. Inspect FuelStrategy, CarOppH2H, PitPitExit, ShiftAssist, MessageSystem, RawDebug and LeagueClass where supported.

Use a CSV parser. Require v2 with 30 ordered fields, one header, frozen prediction at 12 and independently sourced actual at 28. Reconcile elapsed time from green, laps, counts, starting plus added less residual fuel, blank versus zero, and nine trace fields with last line once. Compare final callback ordering, incomplete races and distinct paths. Do not count a log as a write. Eligible replays may write. Isolate every run.

Credit shared evidence only for matching SHA, DLL hash, ZIP, configuration, fresh initial state, continuous range and role. Keep independent issue-level PASS, FAIL, PARTIAL or UNCERTAIN, quantitative differences and private references. A safety violation fails the affected case. A missing signal cannot pass. An invalid measurement must be rerun. Compare H with E for driver outputs and G for team behavior, allowing only the reviewed parent differences.

### Workload estimate

Eight distinct Release identities. STRATEGY alone retains five builds, 12 h 41 min 34 s playback and approximately 20–27 local hours. The expanded 43 continuous runs require **24 h 05 min 49 s**. The extra builds add 60–105 min and the 23 extra resets add 115–230 min at the original rates. The 11 paired profiling conditions alone add 6 h 36 min at three six-minute repetitions on each build. This gives roughly **41–51 h** before additional directed Engineer and messaging exercises, profiling resets, analysis, troubleshooting, owner sessions, live events and the endurance soak. Add fresh/seeded and other protocol variants separately. Schedule in resumable batches and reserve the host only for its active batch.

### Execution order

CORE 012A retains every criterion in [verification.csv](verification.csv). Assign the 135 rows as follows. Times count only uninterrupted 1× playback. Before any runtime use, pass that build's installation and isolation checks. An unresolved parent blocks credit for the dependent comparison. Continue independent work safely.

|Stage|Worksheet allocation|Continuous|Exit evidence|
|---|---|---|---|
|1 · Windows commissioning|3 rows. Build-A, Safety-A, R01-A|1 · 00:23:29|Prove the clean Release identity, host access, tests, backups, restore and timestamp capture. Retain actual baseline failures and solo control.|
|2 · Critical corrections|22 rows. Build, R and T rows on B, C, D in order|9 · 04:44:19|B countdown validity, C first driver finish through cooldown, D green eligibility and exact v2 files. Save D's T5 comparison controls now. Retain R01 LIVE and R03 MANUAL inputs for E.|
|3 · RACE ENGINEER|28 rows. Remaining A continuous and Messages-A. On F then G run Build, Safety, continuous, Pause and Plan.|17 · 08:27:19|Match Drive, Off, Gap and Spot by seed. Compare continuity, swaps, withdrawal, service, previews and recovery. Verify G's paired ZIP. Hold physical and operational judgement.|
|4 · Combined integration|35 rows. E then H Build, R or team continuous, T, plus Safety-H, Pause-H, Plan-H and Messages-H.|16 · 10:30:42|E off before on per recording versus D. Verify H against E and G separately, including guidance, command silence, crew context and writer. Stop affected runs on data loss or authority leakage.|
|5 · Remaining verification|47 rows. 22 profiling, 16 connected, three Flags, four Touch and two Soak.|No fixed continuous rows|Follow the profiling order, fresh/seeded controls and repetitions. Capture real flags only under safe conditions. Supervise connected roles and physical controls. Require separate G and H endurance evidence and owner verdicts.|

Batch compatible A controls during commissioning while the same verified DLL is installed. Keep the stage allocation for reporting. Pre-book live events and owner windows. Run isolated profiling and directed variants separately. Restoring a recorded installation still requires hash and startup verification. A build failure, changed settings, missed event or incomplete time series cannot be repaired by borrowing another build's result.

### Playback audit

* No entire run among the 43 can be removed. Drive and Gap look identical by file and range but only Gap interrupts tracking. Off requires disabled tracking from startup. Spot has another role. E off/on is the diagnostic control. H has its own binary. Pause, seek and reconnect invalidate continuous timing evidence.
* Do not schedule another Solo-A. R01-A already supplies its 1,409 seconds. Extract T6-D/E alignment from eligible R03 and R04 logs and raw lines. Do not replay Imola or Algarve solely to read the same event. Keep every missing transition and separate T experiment pending.
* Capture passive message lanes and first-rank/reset history on Reset-A and Reset-H. If settings, initial state, observer and timestamps match, reference that evidence from Messages-A/H. This can avoid two **additional** 1,845 s observations (1 h 01 min 30 s) outside the 43. Keep startup variants, presses, preemption, expiry, display combinations and interruption experiments separate. Check CORE 011's original 57be68e inputs against A first.
* Capture passive pit, plan, history and rotation observations on Drive-F/G/H. Keep active What If edits, partial fills, missed service and conflicts separate. A safe team session may document several connected criteria on its own build. Record independent timestamps and verdicts for every role and event. Preserve distinct starts, rules, service variants, spectator sessions, owner approvals and actual duration.

No saving is subtracted twice. Retain the 41–51 h planning allowance and budget the unbounded work above separately. Keep exclusive control of each host and one evidence manifest per run. Stop before the next batch if safe restoration or test-data isolation cannot be demonstrated.
