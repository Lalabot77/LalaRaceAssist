# WORKFLOW 002IA — Offline qualification

**Laptop · offline checks passed · [supervised Spielberg runtime failed and recovery passed](#supervised-spielberg-runtime).** [Source 41a431c9a5f166be9c7c1068cb8951d6e48f8aa4](https://github.com/Lalabot77/LalaRaceAssist/commit/41a431c9a5f166be9c7c1068cb8951d6e48f8aa4) on `codex/881-workflow-002h-laptop`. [Accepted architecture](Controller_002I.md) and rollback parent `180e6fb6ae4f5af2641f94ae6f024f30f36c4de7`. [Prior supervised evidence](Qualification_002H.md) at `5121dcd96c5d07aedd5fac330a64b59489f68d72` belongs to a different candidate and manual starts. Retain both branches and [draft #1021](https://github.com/Lalabot77/LalaRaceAssist/pull/1021).

[Controller guide](Controller/README.md) · [single example](Controller/single.json) · [build and tests](README.md#build-and-verify-offline) · [tracker](https://github.com/Lalabot77/LalaRaceAssist/issues/881)

## Candidate and verification

1. **Compilation passed.** Installed Visual Studio MSBuild 18.12.3, Release x86, .NET Framework 4.8, explicit C# 7.3. The source rebuild gave zero warnings and errors and the same SHA-256. Only LalaDevelopmentTools.dll 0.5.0.0 in bin/002IA/Release. SHA-256 `5907DC4DEFF7BAB204A6F249DF7282FD69755A4AEDE68DE00E0E110A6B442DBB`. The separate 0.4.0.0 DLL still hashes to `9FCD857B7A3EBEE17DA754092A20A1B6EABF6512EEC5DED082D5666C6DD356E6`.
2. **Automated logic passed.** Lifecycle and 2 Hz sampling, bounded history, 12 log payloads, 18 one-shot and 15 pair cases using the legacy test adapter. Original guard controls, paired transitions, single deadlines, stream splits, stale records, peer failure, host replacement, blocked close and simultaneous exit. Snapshot suites passed 817 splits and 19 Python tests. New tests rejected invalid schemas, changed limits, wrong routing, conflicting and incomplete events, duplicate start, output collision, loss of receipts at each phase and hung or failed launchers. All 17 worker rejection cases and queue saturation completed without a setter. End joined the worker. The isolated recovery test held on a modified native log and checked the final verdict only after synthetic reconciliation and restart.
3. **Static and offline integration passed.** IL requires 32-bit, contains one SDK setter call site and excludes legacy markers. A 32-bit Framework process decoded canonical permission and start intent using the built DLL. The controller checked the retained private hashes and lengths of all three Spielberg files, metadata and 9,460 ordered index entries ending at 158.2704278 s. The family leaves 133.270 s beyond the playback limit. The host SDK references are non-copying. Production projects, solution and Snapshot sources are unchanged. Installed G still matched the retained hash. No development DLL installed. Property Snapshot list reviewed: no, because this adds no production property, group or capture path.
4. **Manual SimHub runtime not performed.** No allocation, deployment, current licence check, live CLI process, playback, SDK call, UI observation, restoration, original restart or release under IA. No playback pass consumed. No intervention assessment. UKSIM remains unavailable and unverified.

## Retained synthetic measurement

The last full [fixture](Controller/Test-Campaign.ps1) used real local files and clocks, two detached PowerShell workers, synthetic process and SDK objects, a simulated launcher, a shared synthetic native log and a normal-close double. One dispatch, positions 8 through 617, 31 online observations and exactly one setter invocation. The following elapsed times are relative to simulated dispatch and describe only this run.

|Event|Elapsed seconds|
|---|---:|
|Received / Armed|−0.14806 / −0.14774|
|RecordingConfirmed / Advancing|0.15055 / 0.66426|
|Queued / Admitted|10.29715 / 10.29860|
|Invoking / Returned|10.29863 / 10.29880|
|SdkCleared / TransportConfirmed|11.31999 / 11.38873|

Both guards read the same Replay and Live stamps 10.289 s apart. Each received Live about 90 ms after the native stamp. Both settled, recorded normal exit and finished successfully. The immutable result survived a later simulated failure. The timed report deliberately held overall qualification at UNKNOWN. The final recovery test ran only on a copy. Raw fixtures and machine-specific evidence remain private.

Repeated loss tests exposed competing close observations, heartbeat file sharing and a race between the two settling intervals. The final controller profile uses replace-compatible pulse reads, rechecks exit after refresh, publishes terminal results atomically and requires both settlement signals before successful closure. It never extends the absolute deadline. In three final independent trials the synthetic controller exited with code 37 after both workers established heartbeats. Both workers in each trial observed the loss and completed failure closure. A missed result, blocked exit or controller crash still requires supervised reconciliation.

## Original offline disposition

Seek a new exclusive laptop allocation and fresh supervision for exactly one Spielberg campaign. Retain immediate fallback and the 90-second budget. Actual CLI forwarding and launcher lifetime, real-time timing, live recording identity, Controls interference, installed worker independence, normal exit and two-stage recovery remain open. An unexpected launcher lasting a second can trigger a guard refusal. Never repeat on uncertainty.

Only after IA runtime review consider 002IB with a fresh second offer and permission, one original host, confirmed first seal and clean intermediate Live, Spielberg then Zandvoort, both B gates, 15–20 s intermediate target, 35 s cap and 120 s absolute limit. No complete race, unattended operation, production merge or replay-authority transfer. CORE 025 retains production investigation. Next independent WORKFLOW number 003.

## Closed-host preflight

**Runtime blocked before deployment at [52905d90](https://github.com/Lalabot77/LalaRaceAssist/commit/52905d908586ecc7f386993886ddd7fcbf543bda).** Command Centre confirmed one supervised Spielberg allocation. The GitHub candidate and local worktree matched, the installation was closed, no competing reservation was found, and the [exclusive lock was acquired](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8098153598). The preparation command refused a legitimate dashboard filename containing two adjacent dots inside its basename. The same asset matched the earlier recovery copy. The invalid inventory error came from testing the whole relative path for a substring. No exception was made for the asset and no dashboard file was renamed or omitted.

The fresh backup and independent closed-host reconciliation covered 2,020 hashes, including hidden files and all 12 Engineer package files. Both Snapshot destinations and the 156-entry recording inventory matched. Both Snapshot switches remained off. Original G and the approved DLL hash matched. The [lock was released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8098193157) and exclusive reopening verified. All previous copies remain. No ticket, runtime claim, installed development DLL, host launch, guard pair, CLI start, SDK assignment, intervention or restart. No automatic retry. No evidence of current licence activation or live supervision was assumed. No UKSIM activity.

### Offline follow-up

The controller now validates Windows filename components individually. The [recovery fixture](Controller/Test-Recovery.ps1) invokes the actual preparation entry point on isolated data, accepts the representative interior double dot and rejects 13 invalid or duplicate keys without creating a ticket. Both synthetic reconciliations and the altered-evidence hold passed. A separate read-only invocation of the corrected inventory function verified the complete fresh laptop inventory without creating a ticket.

A further synthetic test encountered Windows sharing violation 32 while the plugin atomically replaced its idle observation. Only that observation may be read once more after 10 ms. The original freshness checks still apply. The [controller suite](Controller/Test-Campaign.ps1) exercised transient replacement, a persistent lock and a stale sample. All passed. No additional command, permission, launcher attempt, setter call or guard time was added.

Compilation evidence carries forward from the unchanged 0.5.0.0 DLL, with SHA-256 rechecked. The final offline run passed the legacy 18 single and 15 pair tests, single and pair guard tests, compiled x86 decoder checks, synthetic campaign, three detached controller-loss tests, 17 negative exchange cases, queue saturation and synthetic recovery. Static scope excludes production, SDK source, dashboards and guard changes. Property Snapshot list reviewed: no, because only controller validation and regression coverage changed. Manual runtime remains outstanding. Any supervised handoff must use a current allocation, current owner confirmation, fresh baseline and new campaign ID.

## Supervised Spielberg runtime

**26 December 2026 · FAIL · host safe · recovery passed · [laptop released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8099217004).** One authorised external start consumed the allocation at [bf97f95c11524618fe3e92c035aed4a5fba4d939](https://github.com/Lalabot77/LalaRaceAssist/commit/bf97f95c11524618fe3e92c035aed4a5fba4d939). The CLI launcher returned −1. The controller stopped. The original host logged Replay shortly afterwards during normal closure. There was no second dispatch, fallback, SDK assignment or 002IB. Keep the original failure verdict.

### Preflight and execution

Command Centre accepted both corrections and the owner confirmed current supervision. The matching laptop worktree and GitHub HEAD were clean. No competing reservation, simulator, host, deployment or outstanding claim was found. Acquired the [exclusive laptop lock](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8099122190). The fresh protected inventory matched all 2,020 entries of the previous closed-host baseline. Both Snapshot switches were off. The original licensed SimHub 9.13.11 installation showed Live. After enabling only the verified 0.5.0.0 DLL and allowing plugin manager recreation, production G showed Loaded and Monitor Ready. The instance advertised a fresh advancing idle sequence with matching pending header.

The controller selected the [single Spielberg configuration](Controller/single.json), verified the McLaren family and armed two separate workers with a shared starting offset on the original host. Both produced ready records and three heartbeats each. Their 90 s absolute budget, 15 s start gate, earlier of playback +25 s and gate +40 s, owner fallback at about +15 s or immediately on doubt and five-second success settle were unchanged. Failure required immediate normal closure. No conversation or UI action was needed during dispatch or containment.

### Timeline

UTC from the private records. Native timestamps are millisecond log stamps. Relative times use the controller's saved dispatch tick where available. The launcher observation records when the controller detected exit. Exact exit time is unknown.

|UTC|Relative to dispatch|Evidence|
|---|---:|---|
|17:36:15.625|−2.079 s|Guard origin. Both ready before permission publication.|
|17:36:17.536|−0.168 s|Plugin Received then Armed at SDK sequence 80. Both digests and the exclusive claim matched the preserved request.|
|17:36:17.704|0|One start intent and one external dispatch for IRacing and 20260616_133857.telemetry.|
|17:36:17.748 and 18.264|+0.044 and +0.560 s|SDK sequences 81 and 82 still reported Live and absent status.|
|17:36:18.488|+0.784 s|Controller observed launcher exit code −1.|
|17:36:18.507|+0.803 s|First failure recorded as CommandDispatch. Controller signalled abort.|
|17:36:18.726|+1.022 s|Original host logged native Replay about 219 ms after the failure timestamp.|
|17:36:18.766|+1.062 s|Host identified McLaren 720S GT3 EVO and Spielberg GP.|
|17:36:18.782|+1.078 s|Host began normal closure, 56 ms after the Replay log stamp.|
|17:36:21.104|+3.400 s|ExportFault and Ended at 82 samples.|
|17:36:21.119|+3.415 s|Native Final Exit. Both guard results reported controller abort and confirmed exit by 17:36:21.194.|

The console also emitted a log4net rolling-appender error about the existing native log. One rotated log was absent after the run. The cause of the launcher return code remains unknown. The observed code failed the [launcher's explicit zero-exit requirement](Controller/Campaign.ps1). The later native event shows why a nonzero return cannot establish that no playback started. Do not infer that −1 generally means successful forwarding.

### Evidence and qualification limits

* Both workers remained bound to the original process. They recorded failure closure with empty error streams and both processes exited. Neither journal recorded a Replay or Live receipt before abort. The native Replay line is retrospective evidence only. No independent native Live confirmation, successful settling interval or SDK transport confirmation.
* The SDK event export ends at Armed. All 82 distinct observation sequences show manager Live and absent status. No SDK recording identity, 1× advancement, target-time evidence, invocation, return or clearance. The last pre-entry sample cannot establish a return to Live. The owner reported no intervention and did not notice Controls. Window presence remains unknown.
* Seven sealed evidence references and 33 archived run files verified by hash. The request, claim, intent, launcher status, two receipts, samples, controller journal, abort, guard records, result and summary survived. The exchange marked rejection and logged ExportFault at End. [TrialExchange](TrialExchange.cs) also marks an aborted exchange incomplete even when separate CSV files exist. The CSV files survived. Successful export qualification remains unavailable.
* The failure path in [Confirm-Shutdown](Controller/Campaign.ps1) throws on the first non-completion guard result. The structured report therefore lists only the primary and labels the abort a shutdown failure even though actual process exit passed. That exception also skipped the automatic failure-log copy in [Invoke-Campaign](Controller/Invoke-Campaign.ps1). Both raw results were checked separately and the original native log was preserved manually before restoration. The immutable outcome remains FAIL with transport, assertions and evidence UNKNOWN, exit PASS, recovery PASS and host SAFE.

### Recovery and disposition

Archived the exact temporary DLL, observer files and session evidence. Reconciled 56 changed or new entries, including the activation backup, and restored one absent rotated log. The first closed comparison passed. An independent licensed restart without Development Tools showed G Loaded and Monitor Ready, recorded 1,486 production callbacks and exited normally. Archived and reconciled 49 restart changes. Both reconciliations covered 2,020 protected hashes, both Snapshot destinations and 156 recording inventory entries. All six selected recording hashes, all 12 Engineer package files and original G matched. The outstanding claim was reconciled. The laptop returned to its original closed state and the lock holder exited.

Compilation and automated results above carry forward unchanged for the actual DLL and corrected scripts. Static integration and protection checks passed within their stated scope. Manual SimHub runtime failed. Property Snapshot list reviewed: no, because this return changes evidence only and Snapshot remained off.

Hold 002IB. First investigate launcher return semantics, logging contention and delayed delivery offline. Regression-test a nonzero exit followed by a late native Replay, accounting for both guard outcomes and preserving failure logs even on abort. Keep the fail-closed policy pending review. Any further supervised single needs new explicit playback authority. Retain this conversation, both branches, draft #1021, binaries and private evidence. No production changes or merge. CORE 025 retains production authority. UKSIM unverified. Next independent WORKFLOW number 003.
