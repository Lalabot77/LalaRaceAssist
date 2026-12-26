# CORE 026C — Recovery Commit Admission and Storage Qualification

**OWNER REVIEW · Cloud · Internal only · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)**

[Canonical contract](../../Docs/Subsystems/Recovery_Authority.md) · [Admission implementation](../../RecoveryCommit.cs) · [Publication](../../RecoveryAuthority.cs) · [Original 13 cases](../Recovery026/Contract.md)

The production change adds admission to the existing CORE provider without wiring a caller. All host observations remain denied. The owner experiment below runs on disposable files and instrumented copies. It does not establish readiness to enable recovery or reserve persistence.

Base and rollback parent [#1029](https://github.com/Lalabot77/LalaRaceAssist/pull/1029) `d21645ceafaf8899e6f5298c43426f1ae1c0af65` over [#1027](https://github.com/Lalabot77/LalaRaceAssist/pull/1027) `03c2c694c80bd5a401e350cee2541d642c3020da`. Accepted main `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. Withhold this dependent draft to retain passive publication alone. No migration or DLL change.

## Reproduce

Use Python 3.12 with assertions enabled, Git supporting `--no-lazy-fetch` and .NET SDK 8.0.428 with its reference pack and Newtonsoft.Json. Provision the trusted [004A object](https://github.com/Lalabot77/LalaRaceAssist/pull/1026) locally first. The [026A instructions](../Recovery026/README.md) describe obtaining it. No SimHub, Development Tools, credentials, private recordings or network restore are required for the fixtures.

```sh
git --no-lazy-fetch cat-file -e 7145d3e11ecff49ad847b064c2023405f91d0a43^{commit}
python3 -B Tools/Recovery026/test.py
python3 -B Tools/Recovery026B/test.py
python3 -B Tools/Recovery026C/test.py
```

[Runner](test.py) reuses 026A's pinned baseline and independent save process. Only after baseline success does it alter temporary sources at checked anchors. It compiles both CORE source files unchanged, uses the checkout resolver with a deterministic tick substitution in the legacy age getter, and keeps 004A's queue, snapshot construction, preview comparison, file codec, checkpoint validation and predecessor rules. Synthetic frames supply the complete inputs that the host adapter lacks. The fixture's compatibility epoch is deliberately constant for qualified reads. Repeated epoch numbers cannot replace CORE interval identity.

[Writer adapter](Writer.cs.txt) routes the temporary Save and RequestRecovery paths through a frozen proposal and prepared payload. It verifies temporary content and primary provenance, distinguishes initial creation from replacement and moves the actual storage call outside the session monitor. It suppresses Follow on completion. Only a separate test precondition selects the compensation window after Apply to exercise 004A's restricted Undo checks. This is an experiment with a modified writer. The held candidates still have their original locking and publication behavior.

## Observed results

|Boundary|Deterministic observation|
|---|---|
|[Authority](Admission.cs.txt) · matrix 01–08|A missing owner lock, local veto, empty ID or observation, mismatched event or entry, stale frame, pending callback, mutation, lifetime replacement and event, team, role or generation changes denied. Same-subject forward movement could retain the starting observation. Silent and frozen 1,999 ms passed, 2,000 and 2,001 ms expired. Requalification never restored the expired operation.|
|Validation order|An independent thread withdrew authority during owner validation. It completed before the owner returned and the final gate refused. A writer still holding the owner monitor could not take delivery. No new freshness or replay detector.|
|Duplicate and redirected operations|One writer at a time, including across End and Start on the same provider. An unrelated prepared object could not consume the reservation. A second delivery, duplicate ID in the same interval and delivery after disposal failed. Old disposal could not release a newer writer. A failed or abandoned reservation never restored the consumed ID.|
|[Storage trials](Storage.cs.txt) and [ordering](Ordering.cs.txt) · matrix 09–12|For each of ordinary save, Apply and Undo, the writer parked during temporary writing, after preparation, after admission, at replacement and after replacement. Telemetry advanced the actual session, withdrew and switched events before the writer resumed. The other event received no receipt or file. No sleeps decide order. Timeouts fail the trial.|
|Withdrawal first|The admission attempt failed. Prior primary and backup bytes survived unchanged. Interrupted preparation and altered temporary content could not reach admission.|
|Admission first|The immutable original-event transaction could complete even after withdrawal. Each successful replacement put the previous primary in the backup. A fresh store read saw the intended save or exactly one new receipt. Separate same-event End controls confirmed no authority or Follow returned.|
|Lost storage|Deleting the temporary file at the physical replacement boundary forced failure after admission. No new receipt, primary change or backup change. A distinct subsequent proposal succeeded. Missing or externally changed primaries before or after admission were never recreated or overwritten in these controlled cuts.|
|Owner changes|Superseded save versions, withdrawn acknowledgement, material fuel change from 48.2 to 44, expiry and provider restart refused the prepared work. Failure counters distinguish expected vetoes from writer exceptions.|
|Checkpoint lineage|First history write requires authority. A checkpoint must be durably retired before a successor replaces it. Withdrawal preserved the predecessor at the relevant boundary. Success produced a distinct plan and higher revision.|
|Historical evidence|Detached restoration retained one DATA GAP with five unverified deadlines. Apply moved 0440Z to 0435Z and left 0520Z fixed. Undo retained both receipts and restored 0440Z. No historical gap became a service observation.|

### Lock and failure limits

Preparation, file verification, replacement and waits run without the publisher or session monitor. Local validation runs under owner synchronization before CORE enters its monitor. CORE compares current publication under the same monitor as withdrawal. Its reservation persists across the file call without holding a monitor. Disposal releases only that writer. The ID set grows with admissions in one continuous interval and is replaced at the next interval's first admission. No production caller currently allocates this set. Measure long-session growth and contention before activation.

The owner must serialize **preparation** too. CORE cannot protect two competing writers sharing a temporary path. Rechecking the expected file helps with observed changes. It cannot exclude an external swap between the last comparison and the filesystem call. Require exclusive ownership. A cold read here means a new store object. The inherited baseline also has separate process tests. Neither proves Windows power-loss durability or full reconciliation of pending edits after a crash.

## Four verification levels

1. **Compilation** · Linux Cloud, .NET SDK 8.0.428, isolated Release C# 7.3 passed with zero warnings and errors. The 026B callback harness also passed with the additional admission source compiled in a temporary copy. Visual Studio MSBuild for the full .NET Framework 4.8 WPF solution was unavailable.
2. **Automated logic** · 651 checks including 102 direct admission checks in each of three final runs, one complete run and two fresh disposable repeats from the same pinned baseline. Unchanged 026A 850 and 026B 512 passed. Pinned 004A baseline passed 881 Engineer, 61 recovery process, 64 CarSA and 29 Messaging checks plus 492 property and 20 action bindings. Existing [026B matrix 13 controls](../Recovery026B/README.md) remain scoped to their pins. No changes to command, lifecycle, service or fuel code.
3. **Static and integration** · Reviewed project registration, no production consumer, callback and lock ordering, receipt and failure paths, candidate separation, links and staged diff. Property Snapshot list reviewed: yes, RE.* remains in CarOppH2H and no public export changed. No settings, dashboard, logging, command ticket or user workflow change. No Development Tools dependency.
4. **Manual SimHub** · Unrun. No runtime allocation, connected testing, deployment or production merge. No native or operational acceptance.

## Remaining gates

- **Positive host evidence.** Require supported, coherent manager/status and normalized/DataCore reads bound to the exact Race callback, independent simulator playback, explicit pause, seek and host restoration clearance, continuity, first usable reconnect, provider replacement and observer/relief evidence. [#932](https://github.com/Lalabot77/LalaRaceAssist/issues/932) paused display cannot grant permission. Preserve [#992](https://github.com/Lalabot77/LalaRaceAssist/issues/992) discontinuity, wrap and pit-loss gates and [#903](https://github.com/Lalabot77/LalaRaceAssist/issues/903) connected, service, audio and physical controls.
- **Windows.** Use Visual Studio MSBuild Release / Any CPU and actual SDK references. Repeat file creation, flush, replacement, backup, access denial, sharing violations, interrupted process, restart, contention and shutdown on supported Windows storage. Verify native UI acknowledgement and connected telemetry latency under separate authority.
- **Engineer integration.** [004A](https://github.com/Lalabot77/LalaRaceAssist/blob/7145d3e11ecff49ad847b064c2023405f91d0a43/Docs/Reviews/2026-12-26_Race_Engineer_004/004A.md) and [005](https://github.com/Lalabot77/LalaRaceAssist/blob/72e75f5f56e35c9ce767e71fb20bc744ae517e5b/Docs/Reviews/2026-12-26_Race_Engineer_005/README.md) remain independent. The 005 AdmitReserve hook and outer Apply/replacement locks need a coordinated writer design. Bind working versus confirmed fuel, adopted burn, reserve value including zero/reset, edit revision, service and preview materiality to one operation. Recheck every protected ordinary save and successor. Do not let an ordinary save promote working edits to a report. Qualify loads against store, event, revision and interval. Reconcile completion by original operation and event while preserving newer edits, observed service and sealed history. Exercise two visits, failure, retries with new authorization and cold restart. No automatic Follow or replay-to-live promotion.
- Keep #899, #900, #902, #904, #915, #919 and #1024 open within their own scopes. No 024B or 005 code incorporated. Operational recovery and new reserve persistence stay disabled. Next independent CORE **027**.
