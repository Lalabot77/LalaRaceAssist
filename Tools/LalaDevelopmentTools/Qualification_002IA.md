# WORKFLOW 002IA — Offline qualification

**Current status** · [002IA1 supervised single PASS](#002ia1-supervised-spielberg-qualification) · protected recovery PASS · laptop released · 002IB on hold. The earlier 002IA sections preserve the previous failure.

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

The console also emitted a log4net rolling-appender error about the existing native log. One rotated log was absent after the run. The cause of the launcher return code remains unknown. The observed code failed the [launcher's explicit zero-exit requirement](https://github.com/Lalabot77/LalaRaceAssist/blob/bf97f95c11524618fe3e92c035aed4a5fba4d939/Tools/LalaDevelopmentTools/Controller/Campaign.ps1). The later native event shows why a nonzero return cannot establish that no playback started. Do not infer that −1 generally means successful forwarding.

### Evidence and qualification limits

* Both workers remained bound to the original process. They recorded failure closure with empty error streams and both processes exited. Neither journal recorded a Replay or Live receipt before abort. The native Replay line is retrospective evidence only. No independent native Live confirmation, successful settling interval or SDK transport confirmation.
* The SDK event export ends at Armed. All 82 distinct observation sequences show manager Live and absent status. No SDK recording identity, 1× advancement, target-time evidence, invocation, return or clearance. The last pre-entry sample cannot establish a return to Live. The owner reported no intervention and did not notice Controls. Window presence remains unknown.
* Seven sealed evidence references and 33 archived run files verified by hash. The request, claim, intent, launcher status, two receipts, samples, controller journal, abort, guard records, result and summary survived. The exchange marked rejection and logged ExportFault at End. [TrialExchange](https://github.com/Lalabot77/LalaRaceAssist/blob/bf97f95c11524618fe3e92c035aed4a5fba4d939/Tools/LalaDevelopmentTools/TrialExchange.cs) also marks an aborted exchange incomplete even when separate CSV files exist. The CSV files survived. Successful export qualification remains unavailable.
* The failure path in [Confirm-Shutdown](https://github.com/Lalabot77/LalaRaceAssist/blob/bf97f95c11524618fe3e92c035aed4a5fba4d939/Tools/LalaDevelopmentTools/Controller/Campaign.ps1) throws on the first non-completion guard result. The structured report therefore lists only the primary and labels the abort a shutdown failure even though actual process exit passed. That exception also skipped the automatic failure-log copy in [Invoke-Campaign](https://github.com/Lalabot77/LalaRaceAssist/blob/bf97f95c11524618fe3e92c035aed4a5fba4d939/Tools/LalaDevelopmentTools/Controller/Invoke-Campaign.ps1). Both raw results were checked separately and the original native log was preserved manually before restoration. The immutable outcome remains FAIL with transport, assertions and evidence UNKNOWN, exit PASS, recovery PASS and host SAFE.

### Recovery and disposition

Archived the exact temporary DLL, observer files and session evidence. Reconciled 56 changed or new entries, including the activation backup, and restored one absent rotated log. The first closed comparison passed. An independent licensed restart without Development Tools showed G Loaded and Monitor Ready, recorded 1,486 production callbacks and exited normally. Archived and reconciled 49 restart changes. Both reconciliations covered 2,020 protected hashes, both Snapshot destinations and 156 recording inventory entries. All six selected recording hashes, all 12 Engineer package files and original G matched. The outstanding claim was reconciled. The laptop returned to its original closed state and the lock holder exited.

Compilation and automated results above carry forward unchanged for the actual DLL and corrected scripts. Static integration and protection checks passed within their stated scope. Manual SimHub runtime failed. Property Snapshot list reviewed: no, because this return changes evidence only and Snapshot remained off.

Hold 002IB. First investigate launcher return semantics, logging contention and delayed delivery offline. Regression-test a nonzero exit followed by a late native Replay, accounting for both guard outcomes and preserving failure logs even on abort. Keep the fail-closed policy pending review. Any further supervised single needs new explicit playback authority. Retain this conversation, both branches, draft #1021, binaries and private evidence. No production changes or merge. CORE 025 retains production authority. UKSIM unverified. Next independent WORKFLOW number 003.

## 002IA1 offline correction

**WORKFLOW 002IA1 — CLI Dispatch Acknowledgement and Failure Reporting Correction** · laptop · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · offline PASS · supervised runtime pending fresh authority. [Source 887ba0b5aad25799bdcb0dc9cd9310f03a873669](https://github.com/Lalabot77/LalaRaceAssist/commit/887ba0b5aad25799bdcb0dc9cd9310f03a873669) continues [failure evidence and rollback parent 4a127d3f](https://github.com/Lalabot77/LalaRaceAssist/commit/4a127d3f15b6295418f9a3fd832996033d39b738) on `codex/881-workflow-002h-laptop`. The earlier runtime used `bf97f95c11524618fe3e92c035aed4a5fba4d939`. No new host session, lock or allocation.

### Why the controller stopped

The original controller classified any nonzero launcher exit as CommandDispatch failure. The [original UTC sequence](#supervised-spielberg-runtime) shows one dispatch at 17:36:17.704, launcher creation at .711, −1 observed at 17:36:18.488, failure at .507, native Replay at .726, matching car and track at .766 and closure starting at .782. The controller saw the exit 784 ms after dispatch, about 777 ms after process creation. This bounds the launcher lifetime from above. The exact exit instant was not recorded.

The [SimHub CLI reference](https://github.com/SHWotever/SimHub/wiki/Command-line-interface) describes commands for a running instance and commands during initial load. The dispatch used the documented reader and telemetry filename without the metadata suffix. No documented return code or request token establishes delivery. The original host remained present, the owner did not intervene and native Replay followed the sole command. This supports forwarding to that host, with no proof of the internal handoff or reason for −1. Either zero or nonzero can leave delivery unresolved. The old abort occurred 219 ms before native Replay. SDK progression and Live remain unverified for that run.

### Exchange retirement and logging

* Rechecked the 33 archived run files, seven sealed references and four exchange records against retained material. The CSVs contain all 82 distinct observation sequences and the Received and Armed events. No demonstrated loss from either CSV write. The last SDK sample was about 560 ms after dispatch, before native entry. There is no recording confirmation, progression, invocation, clearance or guard receipt to recover. Ended and the surviving files cannot establish that all required runtime evidence was ever generated.
* In [0.5.0.0](https://github.com/Lalabot77/LalaRaceAssist/blob/bf97f95c11524618fe3e92c035aed4a5fba4d939/Tools/LalaDevelopmentTools/TrialExchange.cs), Check threw on abort, the worker marked failure and wrote a rejection, and Export could throw “Exchange incomplete” **after** history publication, worker join and event export. End mapped that exception to ExportFault. This explains the rejection, both intact files and ExportFault without requiring a disk error. The old log lacks the exception and stack, so the precise worker exception and a specific failed file operation cannot be established.
* Version 0.5.1.0 stops the trial on detected abort and drains queued records. ExchangeAborted, ExchangeFault and ExportFault distinguish cancellation, worker failure and failure during finish, including join or CSV errors. A failed history write still runs exchange retirement and event export. Separate destination collisions verified preservation of the existing file and production of the independent CSV. All faults invalidate qualification.
* The separate console diagnostic involved the log4net rolling appender and an existing active log. Read-only inspection found rolling at the shared native log path with append disabled, extension preservation and 20 backups. During the failed campaign 19 prior contents matched by hash two positions later, including the active log at position 2, with position 1 missing. The original-only restart showed a one-position shift for 20 files. A second roll attempt or contention during launcher startup is plausible. These differences do not identify the writer or explain −1. [Apache log4net issue 163](https://github.com/apache/logging-log4net/issues/163) illustrates a similar message under other conditions. No logging configuration, host binary or guard tolerance changed.

### Decision and evidence rules

[Campaign.ps1](Controller/Campaign.ps1) records intent, the single dispatch attempt, launcher identity and observed exit separately. Creation failure stops immediately. An exited launcher leaves delivery unknown until both guards agree on fresh Replay and the SDK confirms the pinned Spielberg context and advancement. The controller checks two increasing, sequence-linked samples, recorded timestamps, speed 1×, range, host and manager continuity, worker health and an unexpired one-shot permission. PlaybackConfirmed records the qualifying samples and exit code. A return requires both native Live receipts, the linked invocation and return, two cleared SDK samples and the complete phase sequence. No redispatch.

A contradiction, stale evidence, lost peer, unsafe host or revoked permission stops the run. Require full start confirmation strictly before gate +15 s and before the first playback evidence ages three seconds. Keep Armed within two seconds, more than four seconds remaining at dispatch, SDK silence below two seconds, the 9.65–11 s SDK trial window, permission expiry at the earlier of issue +30 s and gate +40 s, and controller return confirmation before 13 s. The guards retain their transient-launcher protection, earlier of Replay +25 s or gate +40 s for Live, five-second settling and 90-second absolute budget.

The first failure stays in the report. Independent collection retains both guard results, process exits and codes, stderr sizes, host exit, launcher status, native receipts and retrospective transitions, SDK phases, observations, rejection, retirement, available exports and collection errors. A missing result stays unknown. After verified closure the collector preserves the available native log and observer files even after guard non-completion. It cannot qualify delivery retroactively. The original result stays sealed. The [entry point](Controller/Invoke-Campaign.ps1) records protected recovery and release readiness separately. A successful restart cannot turn failed playback into PASS.

### Exact artefacts

SHA-256 of the Release output and tested Windows checkout bytes (CRLF for the five text files). Use the source commit for Git-normalised content.

|File relative to this directory|SHA-256|
|---|---|
|bin/002IA1/Release/LalaDevelopmentTools.dll · 0.5.1.0|`314B2BF4A6C5C2CF31FEC541EA69C09B2CA767C4B441CFF88F5C1A948FDDBF21`|
|Controller/Campaign.ps1|`5F4F6D8C784B18BF1B2F61207F8CC84F6232218D885236035AFCF03F9EFB1FD5`|
|Controller/Invoke-Campaign.ps1|`12E12C29CE82BA99645313D993FD142BC6C909CD5FC09C69A161EF150D83E4DF`|
|Controller/single.json|`70870F6FFEFF682903EC6BC59CDC1AE7587980B37069AF44814D2C4403117E33`|
|PairGuard.ps1|`76DD1FE1AADAA4C7D62CE251012DBCB828103694A365DA8C28441D1C4D9C6D76`|
|PairState.ps1|`8930F3FE6BDB00D4CBDE5ABFEBFA97CFD00256FCD73684DED2A4124365AFEDD8`|

### Verification at the corrected source

1. **Compilation PASS.** Installed Visual Studio MSBuild rebuilt the isolated x86 Release library for .NET Framework 4.8, C# 7.3. Zero warnings and errors. The post-commit rebuild reproduced the DLL hash. The 0.4.0.0 and 0.5.0.0 hashes above still match.
2. **Automated logic PASS.** [Offline commands](README.md#build-and-verify-offline). Lifecycle, history, sample cadence, 18 one-shot and 15 pair regressions, single and paired guard deadlines, peer loss, blocked close and three independent controller-loss trials passed. Both detached workers observed parent exit 37 in each trial. Seventeen exchange refusals, two CSV collisions, queue saturation, idle contention, 13 invalid inventory keys, missing phases, duplicate attempts, hung launcher, altered evidence and both recovery verdicts passed. Snapshot guard and campaign checks covered 817 stream splits and 19 Python tests.
3. **Static and integration PASS within the offline boundary.** Eleven scripts parsed. Both permission and intent decoded with the built x86 CLR assembly. IL showed 32BITREQUIRED and one ReplayMode setter call site. Only the development DLL was emitted. Production solution, project and packaging remain separate. Both guard sources, LiveTrial, templates and Snapshot tooling are unchanged. Property Snapshot list reviewed: no, because no SimHub property or export contract changed.
4. **Manual SimHub runtime NOT PERFORMED for 002IA1.** Synthetic evidence cannot verify vendor forwarding, actual recording mode, Controls, timing or live recovery. The previous supervised result remains FAIL.

[Deterministic fixture](Controller/Test-Dispatch.ps1) reproduced the original dispatch, exit, failure, Replay and closure timestamps. The new controller still waited at the former abort and close points. Only the subsequent synthetic second advancing observation completed the proof. Exit codes 0, −1 and 7 without playback timed out. Full evidence at gate +14.999 s passed. Completion at +15.000 s, native entry at +15.001 s and three seconds without progression failed. Creation failure, wrong recording, speed or timestamp mode, early Live, replaced or missing host, lost peer, abort, expiry and conflicting journals failed. No second dispatch. Both guard outcomes survived abort. A missing primary left the reserve result available. A late raw Replay remained retrospective.

[Integrated synthetic campaigns](Controller/Test-Campaign.ps1) used real worker processes, a synthetic log, SDK doubles and a simulated launcher and host. Times below are milliseconds from dispatch in the retained runs. Each had one start, one setter, two successful worker outcomes, SDK and native confirmation, normal synthetic exit and completed evidence.

|Exit code|Replay|PlaybackConfirmed|Invoking|SdkCleared|Observations|
|---|---:|---:|---:|---:|---:|
|0|23|762|9839|10854|30|
|−1 delayed|1037|1719|10864|11876|32|

### Authority requested

Request fresh Command Centre authority for **one** supervised Spielberg run using this source and DLL. The [commissioning and recovery instructions](Controller/README.md#commissioning-after-separate-allocation-only) apply. Reconfirm exclusive laptop availability, current licence and owner fallback. Protect the closed installation afresh, preserve earlier copies, G, dashboards and recordings, and keep Snapshot off. Require both independent guards before one dispatch. Allow one conditional SDK Live, zero planned owner interaction and zero further Codex turns through guarded closure. Intervene immediately on doubt or at about playback +15 s without confirmation. STOP on failure. No retry or repeated assignment for Controls. Require normal close, protected reconciliation, independent original G restart, second reconciliation and explicit release.

Keep 002IB on hold. Preserve both branches and worktrees, the existing conversation, private evidence and draft #1021. No production change or merge. UKSIM remains unverified. CORE 025 retains production replay-state authority. Next independent WORKFLOW number 003.

## 002IA1 supervised Spielberg qualification

**PASS · 26 December 2026 UTC · [laptop released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8100055455) · allocation consumed.** The [tested HEAD 381592f6851b1970cdfc36d8d94e27b621ecbdd4](https://github.com/Lalabot77/LalaRaceAssist/commit/381592f6851b1970cdfc36d8d94e27b621ecbdd4) includes [source 887ba0b5](https://github.com/Lalabot77/LalaRaceAssist/commit/887ba0b5aad25799bdcb0dc9cd9310f03a873669) and the [verified artefacts](#exact-artefacts). Development Tools 0.5.1.0 SHA-256 `314B2BF4A6C5C2CF31FEC541EA69C09B2CA767C4B441CFF88F5C1A948FDDBF21` matched the local build, temporary installation and archived DLL. This result covers one controller-managed start and termination on the original licensed laptop installation. The [earlier failure](#supervised-spielberg-runtime) remains recorded.

### Authority and configuration

Command Centre allocated one supervised pass. The owner confirmed physical presence and immediate fallback. [Exclusive reservation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8099954400) covered closed preparation through final reconciliation. Fresh verified copies matched the previous 2,020 protected hashes. Both Snapshot switches were off, close-to-tray was off and no simulator was running. SimHub 9.13.11 displayed Licensed, Live and Waiting for data. Original G was Loaded and Monitor Ready. Only the temporary development plugin was enabled at discovery. After manager recreation, its Started record, pending evidence and fresh idle offer agreed.

Used [single.json](Controller/single.json) with a fresh private campaign ID. The PowerShell controller bound the host and recording family and issued one conditional permission. The plugin accepted that request only. Both independent guard processes bound the same original PID, start time, gate and native log offset before dispatch. The controller alone dispatched `-startreplay IRacing 20260616_133857.telemetry` once. The plugin alone could perform the conditional SDK Live assignment. No user input, additional Codex turn, retry, guard change or deadline extension during the timed phase.

### Measured sequence

UTC stamps below distinguish native log times, plugin events and controller observations. The launcher observation is a monotonic offset from dispatch. The exact OS exit time was unavailable.

|UTC or offset|Evidence|
|---|---|
|18:17:38.027|Guard gate opened with the unchanged 90 s budget.|
|18:17:39.769|Controller recorded both workers ready, about 299 ms before dispatch.|
|18:17:39.836|Received and Armed, about 63 ms after issue.|
|18:17:40.068671|Single dispatch at gate +2.042 s. Transient launcher created about 7 ms later.|
|18:17:41.014|Native Replay at dispatch +0.945 s. Reserve and primary observed it about 33 and 39 ms later.|
|Dispatch +1.008 s|Controller observed launcher exit −1. Neither guard triggered its transient-process limit.|
|18:17:41.472 / 41.982|RecordingConfirmed and Advancing at positions 27 and 58.|
|Dispatch +2.045 s|All playback evidence accepted at gate +4.087 s, about 10.913 s before the start deadline.|
|18:17:51.169|Queued at position 609, sample 89.|
|18:17:51.175|Admitted and Invoking on the dispatcher. Native Live logged in the same millisecond. Returned once.|
|18:17:51.177 / 51.296|Primary and reserve independently received native Live.|
|18:17:51.681 / 52.197|Two fresh Live samples with absent status. SdkCleared at sequence 91.|
|18:17:52.268|TransportConfirmed about 11.254 s after native Replay, inside the 13 s controller limit.|
|18:17:56.368 / 56.628 / 56.640|Normal close started, Ended at 99 samples and native Final Exit.|
|18:17:56.776|Both workers reported campaign complete and confirmed exit. End verification completed about 18.964 s after gate.|

The original host stayed bound throughout. The native Replay interval was **10.161 s**. Twenty consecutive unpaused SDK Replay observations matched IRacing, the Spielberg GP McLaren 720S GT3 EVO recording, Pit Entries, full range 0–9,460, recorded timestamps and 1×. Position rose from 27 to 609 over 9.695 s. Sample gaps ranged from 500.2 to 517.9 ms. The sole invocation came 9.705 s after the first SDK Replay sample. The setter returned in about 0.286 ms. The controller journal observed the nine plugin phases about 38–161 ms after their event ticks. Transport credit required the separate native and SDK evidence.

Both workers read the same native log independently. They agreed on both transition stamps, each completed its own five-second settle, exited with code zero and produced no stderr. Native Live arrived about 14.84 s inside the playback +25 s limit and well before gate +40 s. The controller returned timed code 2 pending recovery. The final report recorded delivery CONFIRMED, transport, assertions, evidence, exit and recovery PASS, host SAFE and overall PASS.

### Limits and retained state

The launcher again returned −1 and the console again showed the rolling-appender diagnostic. This time the controller observed the exit after the native Replay stamp. The [offline analysis](#why-the-controller-stopped) still applies. Neither the reason for −1 nor a causal link to logging is established. The native log remained usable. One rotated backup was absent and was restored.

The owner confirmed **no intervention** and **Replay Controls retained with fallback accessible**. No extra Live assignment was made. After native Live, all ten remaining samples showed manager Live, absent ReplayStatus and no frame, while DataCore still reported Replay through sample 99. The toolbar highlight was not independently recorded during the timed phase. These observations leave production replay-state authority with CORE 025. They do not establish successive automatic playback.

### Evidence and recovery

The sealed first result had 37 evidence references. The controller retained 33 online observations, all nine ordered phases, both native journals, one invocation, the matching 99-row history with no field faults, event CSV, Ended and Final Exit. No ExportFault, exchange fault or rejection. Verified private copies covered 74 timed files, 44 exchange files and 79 final files including recovery. The final copy includes the timed records. Raw files, recording data and recovery material remain private.

After actual host and worker exit the verified temporary DLL was archived outside the installation. Archived and reconciled 57 changed or new files including activation settings and the iRacing database written 116 ms after native Replay. Restored the missing rotated log. The first closed comparison passed. Independent original-only restart displayed Licensed, Live, Loaded and Monitor Ready with no development load. The responsive host recorded 1,395 production callbacks and closed normally. Archived and reconciled 49 restart changes. Both comparisons covered 2,020 protected hashes, both Snapshot locations, all 12 Engineer package files, 156 recording inventory entries and six selected family hashes. The original candidate remained intact. The outstanding claim was reconciled. Verified actual lock release and closed installation after final PASS.

Compilation, automated logic and static integration PASS carry forward from the [unchanged verified source](#verification-at-the-corrected-source). Manual SimHub runtime PASS within this single allocation. Property Snapshot list reviewed: no, because this continuation publishes evidence only and changes no SimHub property. No production, dashboard or guard changes.

**Disposition** · owner review. Hold 002IB pending separate authority. Recommended next scope is offline design and testing of ordered Spielberg then Zandvoort in the same host, distinct permissions and start gates, first-result preservation and mandatory stop on uncertainty. Review the retained Controls and launcher behaviour before any separately allocated pair. Preserve both branches, draft #1021, the existing conversation, worktrees, binaries and private recovery copies. UKSIM remains unavailable and unverified. Next independent WORKFLOW number 003.
