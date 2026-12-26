# WORKFLOW 002I — External Controller and Command Dispatch

**ACCEPTED at `180e6fb6` · Laptop · offline architecture only · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881).** The owner accepted [002H at 5121dcd9](https://github.com/Lalabot77/LalaRaceAssist/blob/5121dcd96c5d07aedd5fac330a64b59489f68d72/Tools/LalaDevelopmentTools/Qualification_002H.md). Its single allocation is consumed. The original proposal is retained below. See [002IA](Controller/README.md) for the authorised offline implementation and separate runtime gate. No implementation, runtime, deployment, production integration or unattended operation is authorised here. Retain the independent laptop branch, desktop candidate and [draft #1021](https://github.com/Lalabot77/LalaRaceAssist/pull/1021). UKSIM remains unverified.

**002IA1 amendment.** Following the [failed single](Qualification_002IA.md#supervised-spielberg-runtime), the [controller](Controller/README.md) supersedes the clean-exit rule below. Any recorded exit code still requires complete timely native and SDK proof. A missing exit, invalid process, contradiction or timeout fails. All protection limits remain in force.

**Recommendation.** Build one short-pass controller in PowerShell 7. Use two supervised qualification gates. First prove that the installed CLI starts Spielberg in the intended process. Only after review qualify automatic local sequencing to Zandvoort. Retain the early one-shot Live permission and SDK timing that worked in 002H. The controller issues the conditional permission before playback. It should never have to win a scheduling race at second ten.

## What can be reused

|Evidence|Consequence for the design|
|---|---|
|[002](https://github.com/Lalabot77/LalaRaceAssist/blob/824ac5ceadbe69e63869432978dd5434b538dd7b/Docs/Internal/Audits/Replay_Workflow_002/README.md) and [002A](https://github.com/Lalabot77/LalaRaceAssist/blob/824ac5ceadbe69e63869432978dd5434b538dd7b/Docs/Internal/Audits/Replay_Workflow_002/Control_002A.md)|An earlier delayed Live interaction followed a wrap and exit. Put dispatch, deadlines and evidence on the host machine. Keep the independent workers.|
|[002B](https://github.com/Lalabot77/LalaRaceAssist/blob/2d42a68839d16b876ffcc86edd7478b02e6527f7/Docs/Internal/Audits/Replay_Workflow_002/Installed_002B.md) and [002C](https://github.com/Lalabot77/LalaRaceAssist/blob/2d42a68839d16b876ffcc86edd7478b02e6527f7/Docs/Internal/Audits/Replay_Workflow_002/Design_002C.md)|Installed evidence identifies `IRacing`. CLI start is documented. No demonstrated file-selecting action or explicit Live CLI. Named actions lack the required request payload and receipt.|
|[002D](../../Docs/Reviews/2026-12-25_Workflow_002D/README.md), [002E](Qualification_002E.md) and [002F](Qualification_002F.md)|Activation can recycle the plugin manager. Missing frames and a disconnected DataCore value are ambiguous. Fresh manager mode, status, recording and position matter. A desktop Live attempt missed the intervention boundary.|
|[002G](Qualification_002G.md) and [002H](Qualification_002H.md#two-sdk-returns-in-one-host)|Two manually started recordings, one process, native Live after 10.219 and 10.159 s. Controls persisted without blocking the next selection. DataCore retained Replay on all 72 post-stop Live samples. The 31.935 s gap left 3.065 s of headroom. CLI delivery remains untested.|
|[Development Tools 0.4.0.0](../../Docs/Subsystems/Developer_Tools/Development_Plugin.md) · [trial](LiveTrial.cs) · [probe](TransportProbe.cs)|Two hard-coded identities, instance markers, second nonce, 2 Hz sampling, UI dispatcher revalidation and one setter. The first row plus latest 2,048 rows and per-trial events export at End. A pending header or a used marker cannot supply online confirmation.|
|[Single and successive protection](../Snapshot/ReplayGuard.ps1), [campaign parser](../Snapshot/Campaign.ps1), [termination evidence](../Snapshot/Termination.md), [pair workers](PairGuard.ps1) and [state](PairState.ps1)|Ordinary mode closes on first Live without the pair's staged checks. Successive mode requires actual Snapshot and finish events. The 002H pair waits for B after Live 1. None directly covers a single CLI pass with every 002H protection.|

This proposal addresses test transport. [#902](https://github.com/Lalabot77/LalaRaceAssist/issues/902) owns replay coverage, [#901](https://github.com/Lalabot77/LalaRaceAssist/issues/901) Strategy evidence, [#932](https://github.com/Lalabot77/LalaRaceAssist/issues/932) paused display and [#954](https://github.com/Lalabot77/LalaRaceAssist/issues/954) Snapshot routing. No connected-use credit under [#903](https://github.com/Lalabot77/LalaRaceAssist/issues/903). CORE 025 retains production replay and command authority including [#1024](https://github.com/Lalabot77/LalaRaceAssist/issues/1024). No changes to production, dashboards, bindings, learning, SDK references or Snapshot groups.

## Owners and trust boundary

|Owner|Sole responsibility|
|---|---|
|Codex|Prepare the private configuration and test expectations, obtain the allocation and launch the local controller once. Analyse saved evidence and write the qualification report. No timed messages, screenshots, desktop actions or remote calls in the control loop.|
|Local controller|Own the run claim, preflight, ordered selection, permission publication, **only** CLI start, reconciliation of receipts, assertions, progression, result files and recovery coordination. It never writes a simulated transport observation or invokes the SDK.|
|Lala Development Tools|Observe actual SDK state, validate the entry and progression, admit one bound request, execute the qualified Live operation and publish facts. Never start playback, select the next test or relax a guard.|
|Two independent ReplayGuard workers|Each owns its own deadlines, native log reader, peer checks and normal close authority for the original host. They have no positive dependency on a controller heartbeat to keep time.|
|Owner during IA and IB|Confirm licence, activation, exclusive use, clear access to Live and continuous supervision before arming. Intervene immediately on doubt or by about playback +15 s without confirmed termination. Any intervention ends the campaign.|

Use a private, local, same-user directory with restricted access. No network drive, synchronised folder, reparse point, general file watcher, service, listener, database or controller UI. IDs prevent stale routing. They do not authenticate against a malicious same-user process. Depend on an exclusive trusted laptop session. In this proposal the plugin accepts only a fixed short trial and cannot be instructed to execute arbitrary actions, read arbitrary paths or alter the host configuration.

## Proposed campaign schema

The following is an inert **002IB example**, not a standing permission. For IA use a new ID, `profile: single` and only the first entry. The controller assigns a fresh request ID per ordinal. Use the same request ID to correlate start intent and the conditional stop.

```json
{
  "schema": 1,
  "campaignId": "3dff2a30-493d-410d-89bb-1b36f0d7ca29",
  "name": "Spielberg then Zandvoort",
  "profile": "pair",
  "game": "IRacing",
  "recordingManifest": "qualified-002h",
  "output": "runs",
  "supervised": true,
  "snapshot": false,
  "onFailure": "stop",
  "retryCount": 0,
  "recovery": "restoreAndVerifyOriginalRestart",
  "evidence": ["native", "bothGuards", "requests", "sdk", "endExport", "recovery"],
  "limitsSeconds": {
    "campaign": 120,
    "gateToReplay": 15,
    "replayToLive": 25,
    "gateToLive": 40,
    "intermediateTarget": [15, 20],
    "intermediateMax": 35,
    "ownerFallback": 15,
    "settle": 5
  },
  "recordings": [
    {
      "file": "20260616_133857.telemetry",
      "car": "McLaren 720S GT3 EVO",
      "track": "spielberg gp",
      "description": "Pit Entries",
      "records": 9460,
      "durationSeconds": 158.2704278,
      "playback": {"timestamps": true, "speed": 1, "range": "full", "progress": "strict"},
      "termination": {"operation": "returnLiveOnce", "targetSeconds": 10}
    },
    {
      "file": "20261005_104221.telemetry",
      "car": "Caterham 420R",
      "track": "zandvoort 2023 gp",
      "description": null,
      "records": 83938,
      "durationSeconds": 1409.0488363,
      "playback": {"timestamps": true, "speed": 1, "range": "full", "progress": "strict"},
      "termination": {"operation": "returnLiveOnce", "targetSeconds": 10}
    }
  ]
}
```

Use UTF-8 JSON, closed objects, required fields and exact types. Reject duplicate keys before conversion, unknown schema, extra fields, coercion, non-finite times, unsupported combinations, reused IDs and path syntax in names used as keys. Only the two fixed profiles and the exact ordered fixtures above are in scope. The limits are reviewed constants checked against the profile. Reject overrides. The intermediate values apply only to a pair. The name is display text. `runs` and `qualified-002h` are allowlisted local keys, never arbitrary directories. Generate a new private UUID for every real launch and refuse existing output.

Resolve the manifest **before** arming. It must independently pin each recording, index and metadata SHA-256, file lengths and expected identity from verified private inventory. Reject missing or ambiguous files, changed content, mismatched reader, bad offsets, non-increasing timestamps, duration mismatch beyond 1 ms or insufficient EOF margin. The fixtures leave 133.270 and 1,384.049 s at +25 s. Verify hashes closed-host and after recovery, recheck lengths and write times immediately before dispatch. Preserve the validated manifest and digest. No bulk hashing in the timed loop. No recording or real digest needs publishing to GitHub.

## Starting the specified replay

[SimHub CLI reference](https://github.com/SHWotever/SimHub/wiki/Command-line-interface) and 002B give these proposed Windows command lines. Each line represents a separate dispatch after its own checks. Do not paste them as a sequence.

```text
"C:\Program Files (x86)\SimHub\SimHubWPF.exe" -startreplay IRacing "20260616_133857.telemetry"
"C:\Program Files (x86)\SimHub\SimHubWPF.exe" -startreplay IRacing "20261005_104221.telemetry"
```

Use the verified executable and three literal arguments through PowerShell 7's .NET process API with shell execution disabled. Resolve the code against the installation's PluginsData game folder and the replay reader. Strip only the final `.json` from the verified data basename. Never supply a full recording path, metadata file, selector index, additional game switch or action.

The vendor documents an already-running host and also allows relevant initial-load commands. There is no documented PID selector, reliable exit-code contract, correlation token, single-delivery guarantee or timing-mode switch. Start a fresh host **without** replay arguments first. Bind executable, OS session, PID, process creation time, main window, current log file and offset, settled plugin instance and unique idle host. Recheck immediately before and after dispatch. Record launcher PID, creation, exit, code and elapsed time asynchronously. Distinguish this specific transient launcher from the bound host. Require it to exit cleanly within the start budget for the first qualification. A nonzero, hung or ambiguous launch fails even if playback appeared. Zero alone proves nothing.

A host exit between check and invocation can launch a new unguarded instance. Refuse changed targets, extra persistent hosts or log replacement. Never adopt or close another process by name. Escalate for immediate supervised containment. This race and unknown forwarding behaviour are concrete blockers to unattended use. Test missing files locally before invoking SimHub. Simulate delayed, wrong and duplicate delivery offline. Any deliberate negative live launch requires separate approval.

## One permission per recording

**One pre-authorisation covers one expected entry and one conditional Live call.** There is no second stop message at ten seconds. Hold the consent before dispatch, claim it once against fresh Live, then apply the existing entry tests at the first departure. This changes the marker handshake and needs qualification. It preserves the 002H operation and timing. Never accept both legacy markers and JSON commands in one instance.

### Local exchange

1. On settled idle startup the plugin advertises a fresh instance UUID, version, host binding, sequence and an initially disarmed mailbox under a fixed private `instances/<instance>/` root. After two consecutive clean Live samples on the same manager, issue an offer with an explicit monotonic expiry. Require a complete request before that expiry. Limit the initial offer to 120 s from publication and the second to 35 s from the new baseline, subject to the earlier guard cutoff. Expired offers remain retired. Match Started in the new native log segment and the instance pending header. Invalidate on gaps, simulator activity, departure, replacement, shutdown or expiry. No replay permission exists yet.
2. Create the campaign directory exclusively and hold its claim for the run. A request goes only to that instance's `inbox/<offer>.request.json`. The plugin reads only its currently offered name. Publish sequence-stamped idle samples at the existing cadence so the controller can check the offer is still current. The first claim binds the instance irrevocably to that campaign and profile. Offer ordinal two only for a pair after a successful first return and the qualified two-sample baseline. Never recycle a nonce or re-offer a failed slot. Reject stale files from any other campaign, ordinal, request or instance. Reinitialisation starts disarmed and invalidates the run.
3. The controller alone publishes after both guards are ready for the corresponding gate. Require an unexpired offer, a fresh sample and sufficient time for receipt and entry. The plugin claims the final file by a same-directory, no-overwrite rename to `<offer>.claimed.json` before parsing. A malformed, expired or conflicting claim consumes the offer and fails closed. The controller retains the exact original bytes and hash. The plugin writes its own immutable, numbered acknowledgement files in `instances/<instance>/out/<requestId>/` for validated IDs. For malformed IDs, report only against the trusted offer name.
4. Every writer creates a unique temporary sibling exclusively, writes bounded UTF-8, flushes and closes it, then renames on the same local volume without replacement. Only complete final files count. Limit each control record to 8 KiB and configuration to 32 KiB. Retain the claim, record the consumed slot in memory and refuse duplicate or conflicting final names. Validate size before parsing, path confinement, sequence, schema and digest. Readers may reread evidence until the original deadline. Never replay a command. Test atomic visibility, sharing violations, disk failure and crash windows on the actual filesystem. A rename cannot make file publication and an SDK call one transaction.
5. Any file failure, overflow, stale offer or missing acknowledgement blocks further starts. Never resume dispatch after controller restart. A new run requires a new process, allocation, campaign, instance and permissions. An invocation whose outcome cannot be reconstructed stays **unknown**. The guarantee sought is at most one attempt, never guaranteed delivery.

Use the fixed private root `%LOCALAPPDATA%\LalaDevelopmentTools`. Before binding, expose just one current idle observation with the instance offer, replaced atomically. Count advancing samples rather than file modification times. Refuse a sample older than one second. After binding, journal only the bounded trial and clearance data. Link each permission to the expected immutable `runs/<campaignId>/<ordinal>-<requestId>/start-intent.json` under this root (two-digit ordinal). The controller creates it after Armed and before spawn, including the binding, request digest and monotonic intent tick. The exchange worker must see the matching intent before admission. Keep observing from the first departure even if that file has not yet been read. Missing intent, a pre-intent Replay, a stale controller heartbeat or an abort inhibits invocation. Use a single campaign abort file in the run root, visible directly to both workers and the exchange. Cancellation is best effort across a process boundary. Guards remain independent if the exchange stalls.

### Wire fields and clocks

|Record|Required values|
|---|---|
|Binding|Schema, campaign UUID, profile, ordinal, request UUID, plugin instance UUID, offer nonce, host PID and creation ticks, gate A or B and the gate's monotonic tick. Generate safe filenames from verified UUIDs only.|
|Request|Binding, `returnLiveOnce`, target 10 s, expected recording object from the plan, reader, validated family digest, issue UTC and monotonic tick, tick frequency, entry expiry and final invocation expiry. The plugin checks the allowlisted profile and SDK identity. The controller alone verifies the disk family. Bind the request digest to its exact published bytes.|
|Acknowledgement|Binding, request digest, monotonically increasing event number, phase, UTC, monotonic tick, observation sequence, thread, outcome and bounded reason. Include relevant manager mode, status, file, metadata, position, total, speed, timing and faults with transport observations.|
|Native evidence|Preserve original lines, byte offsets, timestamps and both independent receipt times. Associate by process lifetime, offset, gate interval and ordinal in the controller journal. Native lines contain no request ID.|

Use the local monotonic timebase shared by the existing guards. Validate frequency and cross-process alignment in IA. Log UTC for audit, reject future or inconsistent clocks and preserve the guard's one-second divergence limit. Never extend an expiry because the reader was delayed.

* Entry must be observed before the earliest of gate +15 s, permission issue +15 s, campaign cutoff and, for B, Live 1 +35 s. Use the stricter observed sample deadline even if native Replay was slightly earlier. An expired entry cannot authorise a later file.
* Invocation must also precede issue +30 s, gate +40 s and the absolute cutoff. Keep the local first-sample window of 9.65–11 s, the original gap, age and dispatcher limits and the independent native playback +25 s guard. No new expiry on file movement. Expiry, End or cancellation invalidates queued work before the setter. A call already entered cannot be recalled.
* Proposed controller cutoffs for supervised measurement are two seconds from publication for readiness, three seconds from native Replay for confirmed progress, two seconds without new observations for a stall, and playback +13 s for the complete return evidence. Check all continuously and use the earliest applicable limit. Refuse to launch with less than four seconds left for entry. These are conservative trial settings to validate. Never wait for a longer guard limit to report a failure.

### What an acknowledgement proves

|Ordered fact|Producer and required check|
|---|---|
|Received|Plugin claimed a complete request. No authority to start yet.|
|Armed or rejected|Plugin validated the request, same clean Live offer, campaign and expiry. Armed means ready to evaluate the next entry. Only now may the controller persist a single start intent and invoke the CLI once.|
|Recording confirmed and advancing|Require matching fresh native Replay from both workers **and** two or more fresh SDK observations with the expected reader, basename, car, track, description, total, full range, timestamps enabled, unpaused 1× and increasing position. First position ≤65. Retain manager continuity, stable status during progress, gaps below 1 s and the existing near-60-record/s tolerance. Empty and null description are equivalent for Zandvoort only.|
|Queued, admitted or refused|Consume the attempt before queuing. Only the WPF dispatcher may admit after final reference, context, expiry, simulator-absence, shutdown and progress checks in [LiveTrial](LiveTrial.cs). Preserve the 550–690 position window and fresh status re-read. Only the qualified dispatcher path executes the setter.|
|Invoking|Plugin records entry immediately before the single `game.ReplayMode = ReplayModes.Live` assignment. This marks an attempt. A crash here leaves an uncertain effect.|
|Returned or faulted|Plugin reports the call outcome separately. No automatic retry on failure, timeout, loss of receipt or retained UI.|
|SDK cleared|After return require two consecutive fresh same-manager Live samples with absent status, no file, position or frame and no faults, for **both** ordinals. No premature Live, continuing progression, restart or prior context.|
|Transport confirmed|Controller correlates those samples and the event sequence with both workers' fresh native Live for this Replay. Require post-invocation receipt, native time consistent with invocation at log precision and no intervening transition. Record shared-log dependence. Never infer sub-millisecond ordering or use acknowledgement file arrival order as event time.|

For example, trial 1 in a pair uses one request ID throughout. Its plugin events are `Received → Armed → RecordingConfirmed → Advancing → Queued → Admitted → Invoking → Returned → SdkCleared`. The controller records `TransportConfirmed` separately after matching both guard receipts. A refusal ends with `Rejected(reason)` before invocation. A thrown setter ends with `Faulted(reason)`. None permits reuse. A command arriving when the host is already Live after a completed trial has no current offer for that trial and earns no credit.

Treat early Live, duplicate events, missing sequence numbers, stale or conflicting evidence, Record and unexpected host activity as terminal. Buffer asynchronous evidence only within the original budget. A file can arrive after the transition it describes. The two workers share one native log, so the SDK stream is essential corroboration. The Replay highlight, DataCore value, window presence, blank frame, disconnect or successful process exit alone cannot establish transport.

Keep SDK calls on their existing threads. Prefer one small bounded, instance-owned file exchange worker for parsing and publication, using immutable value records only. No SDK objects, sleeps, disk flushes or polling on DataUpdate or the dispatcher. Sample at the current cadence. Preserve each phase and short trial's observations as they happen. Signal overflow or publication failure, retire eligibility, cancel pending work and fail the controller on silence. Qualify queue exhaustion, late callbacks, bounded shutdown and export ordering explicitly. This new worker requires approval before implementation. The existing End export remains a separate integrity check.

## Controller lifecycle and independent protection

```text
Claim → Preflight → Fresh host → Verified idle → Guards ready A
  → Permission armed → Start intent → CLI → Replay confirmed → Progress
  → Live attempt → Native and SDK Live confirmed → Seal recording
  → [pair only: verify intermediate Live → gate B → new permission → same sequence]
  → Final settle and normal close → Reconcile → Original restart → Verify → Release
Any failure → Inhibit progression → Contain → Preserve → Recover or hold → Report
```

* **Before the timed window.** Recheck [allocation and machine](../../Docs/Internal/Laptop_Development_Handover.md), local lock, closed licensed installation, verified candidate, simulator absence, recovery and free space. Follow the [host procedure](../../Docs/Internal/SimHub_Replay_Testing.md) and [temporary installation rules](README.md#temporary-qualification-and-recovery). Inventory settings, backups, profiles, histories, bindings, installed dashboard variants, overlays, candidates, logs, both Snapshot roots and recording families. Preserve both earlier protection sets. Create a fresh run baseline. Require normal exit settings and Snapshot OFF. A supervised operator may perform activation and licence checks before handing off. No automatic startup playback.
* **Guard handoff.** Launch two detached workers outside the controller's lifetime and any kill-on-parent-exit job. Verify that property by killing a synthetic controller before any host trial. Both independently bind the original identity, fresh log offset, monotonic origin, immutable profile and deadlines. Require matching ready records, two growing heartbeat streams, empty error streams and no prior events. Guard A starts its clock at arm, including worker readiness. The controller cannot extend, reset or disarm it.
* **Sequence.** Persist each start intent with exclusive create **before** spawn. One request maps to exactly one intent. If the spawn result is lost, block further dispatch. Watch both journals and plugin outcomes continuously. After a complete success, seal the per-recording result immediately. For a pair preserve the original process, retire the old slot and pending work, verify ongoing clean Live, healthy guards and a new second offer. Target 15–20 s from Live 1 to Replay 2. Issue the existing second-gate signal once and require both workers' matching acceptance and sufficient remaining time before publishing permission two. A retained Controls window alone does not block progression. Obstruction of emergency intervention does.
* **Minimum proposed guard change, later approval only.** Leave [Snapshot protection](../Snapshot/README.md) and the [accepted 002H mode](Qualification_002H.md#proposed-independent-guard) intact. Add an explicit controller profile to the development guard with an immutable count of one or two. One goes directly to final settle at Live 1. Two retains the existing A and B transitions. Neither needs fake Snapshot, finish or plugin events. Add a fail-only abort flag and controller PID/start binding with a monotonic heartbeat from its actual decision loop (proposed every second, fail at five seconds of silence). Each worker checks these independently. No heartbeat constitutes success or buys time.
* **Hard limits.** Preserve both native readers, split-line handling, stale-event checks, peer health, strict deadlines and original normal-close strategy. Replay before its gate +15 s. Live before the earlier of Replay +25 s and gate +40 s. Replay 2 also before Live 1 +35 s. Entire timed window capped at A +120 s including final five-second settle. Keep the owner fallback at about +15 s or immediately on uncertainty. Settle only after final Live. Primary requests normal close, reserve waits up to 12 s on success. On failure request normal closure immediately. Retain at most two normal close attempts per worker with 10 s waits. Exit verification can outlast the monitoring budget. Never force kill.
* **Release.** Require both worker conclusions, actual process exit, Ended, complete exports and Final Exit. Preserve originals before another launch rotates logs. Archive the verified temporary DLL while closed, reconcile only attributable changes, verify baseline and prior absences, restart the original candidate independently and verify responsiveness, normal exit and a second reconciliation. Record release on #881. Compare before restoring, preserve unexpected changes and never overwrite ambiguous data. The [Snapshot helper](../Snapshot/Protect.ps1) alone does not protect the complete installation.

The controller writes the decision-loop heartbeat and abort flag beneath the campaign root, outside the pristine guard evidence folder. Before dispatch require the original guard PIDs and start times, the same bound host, both fresh heartbeats, no terminal result, no worker error and the original approved plan. If either worker detects controller loss it enters the normal failure-close path without waiting for a peer decision. Workers never consume plugin command files. Keep a persistent local incomplete-run claim across controller death even when an OS lock has been released.

The guards do not know the expected recording or SDK health from native mode lines. They can close on controller loss, abort, invalid sequence or elapsed time even with a dead plugin. A dead controller cannot supervise its own recovery. A missing final summary or an outstanding claim means reconciliation is required before another launch. Startup before binding, simultaneous worker loss, machine failure, hidden prompts, licensing, recovery after a crash and a hung normal close remain supervised gaps. Overnight operation needs independently proven local startup, failure containment, recovery and durable reporting across those gaps.

## Stop on the first failure

There is no retry, skip, automatic resume or second setter. A campaign-scoped, create-once abort flag can only shorten a run. Inhibit the next entry, withdraw any unconsumed permission, retire the trial and signal both guards without waiting for a plugin response. Recheck cancellation immediately before dispatch. Keep recording any late effects. An abort racing an already-entered call is uncertain until reconciled.

|Condition|Required action and verdict|
|---|---|
|Invalid plan, missing or changed family, occupied host, wrong baseline, no supervision or missing worker readiness|No CLI call. Abort startup, protect any already-open verified host and recover. Mark unstarted entries skipped.|
|Controller crash, stalled decision loop or peer loss|Surviving workers independently enforce loss checks and close the bound host normally. If both fail, the owner intervenes immediately. Controller disappearance never authorises a fresh dispatcher.|
|Missing receipt or start acknowledgement, wrong file, frozen position, stale or paused samples, unexpected Live, setter fault or no actual Live|Fail the recording and stop. Signal abort and use supervised fallback on uncertainty. No compensating SDK call. The workers retain their native timeouts if the controller cannot signal.|
|Unexpected restart, extra Replay, Record, truncated log, clock discontinuity, changed host, Snapshot activity or absolute timeout|The native guard rejects the sequence or deadline. Never retarget a replacement. Escalate unknown activity to the owner.|
|Failed test assertion with confirmed safe Live|Record the assertion failure separately. No next recording. Proceed to protected close and recovery. A failure during playback uses containment immediately.|
|Incomplete evidence, blocked close, crash or ambiguous restore|Mark evidence incomplete or host unsafe as applicable. Preserve both versions. No destructive recovery, restart over a live process, false release or pass. Keep a machine hold until the owner verifies safe reconciliation.|

## Private evidence and reporting

```text
runs/<campaignId>/
  config.original.json     validated.json        recordings.json
  claim.json               controller.jsonl      host.json
  guards/                  native/               observer/
  01-<requestId>/          02-<requestId>/
    request.json           start-intent.json     launcher.json
    acknowledgements/      observations/         result.json
  recovery/                summary.json
```

Keep the guard's raw plan, ready records, both worker streams, receipts, results and stderr unchanged. Preserve raw native logs for host and restart, relevant byte ranges, private SDK exports and marker history. Mirror complete instance outbox records incrementally into the corresponding ordinal. Preserve the source through reconciliation. Record UTC and elapsed times, writer, campaign, ordinal, request, instance, host identity, sequence and evidence references in the controller journal. Flush critical events and retain torn tails as incomplete. Store no credentials. Publish only sanitised findings.

Seal each result with recording digest, expected versus observed identity, progress range, invocation count, transition times, assertion outcomes, fallback, verdict, first failure and evidence hashes **before** advancing. A first result survives failure of the second. A later summary can invalidate qualification on missing End or mismatched evidence without rewriting that result. The summary records ordered outcomes, skipped entries, timing margins, guard verdicts, transport, assertions, evidence completeness, host exit, recovery, release and overall outcome. Use separate `PASS / FAIL / UNKNOWN / SKIPPED` fields and `SAFE / UNSAFE / UNKNOWN` for host state. Return success only if all required checks pass, all evidence is complete and recovery is safe. A missing summary, exit code alone or a surviving pending header cannot confer credit.

On abnormal exit preserve partial journals and any pending CSV. A crash before a queued event reaches disk can lose it. Do not reconstruct missing invocation or response from elapsed time. Permit only read-only evidence analysis and supervised recovery of an interrupted campaign. Never dispatch from recovered files. No general-purpose recorder, property selection or Snapshot migration.

## Implementation boundaries and decisions

All paths below are prospective under `Tools/LalaDevelopmentTools/`. Keep the production solution, release package, original guard defaults and `Tools/Snapshot/` unchanged.

|Later file or area|Bounded responsibility|
|---|---|
|`Controller/Invoke-Campaign.ps1`, `Controller/Campaign.ps1`|One entry point and testable validation, lifecycle, local launch adapter, journal, deadlines, results and recovery functions. No arbitrary executable paths, script hooks or UI automation.|
|`TrialExchange.cs`, `LiveTrial.cs`, `TransportProbe.cs`, `LalaDevelopmentTools.cs`, development project only|Fixed protocol, bounded file exchange, lifecycle attachment and cancellation, reuse existing admission and exclusive setter. Use framework JSON facilities after strict parsing tests. Keep .NET Framework 4.8, C# 7.3, x86 and the existing passive property contract.|
|`PairGuard.ps1`, `PairState.ps1`|Only the separately approved opt-in profile and fail-only inputs above. Regression-protect the original invocation and timings.|
|`Controller/Test-Campaign.ps1`, `Test-Offline.ps1`, `Test-PairGuard.ps1`, qualification notes|Synthetic process, filesystem, clock and SDK doubles. Replay the accepted pair and all failure paths. No live launch by default.|

**002IA · first implementation and supervised single.** Review the above boundaries and protection delta before coding. Compile with Visual Studio MSBuild. Exercise malformed JSON, stale or swapped identities, torn writes, competing claims, expiry, late dispatcher, lost receipts at each phase, process reuse, failed or duplicate starts, cooldown, blocked file output, controller death, peer loss, deadline edges, failed close and interrupted recovery offline. Check controller-independent worker survival, packaging and unchanged legacy tests. Use one separately allocated supervised Spielberg run. Establish actual launcher lifetime, forwarding, existing process continuity, default timestamps and 1×, recording identity, progress, explicit one-shot termination, request-specific events, independent native and SDK Live, export, normal shutdown and original restart. Measure file and dispatch latency, sample gaps and deadline headroom. A failure stops here.

**002IB · supervised pair after IA review.** Reuse the same implementation. Enable the second slot only under the separately approved pair profile. Run Spielberg then Zandvoort in one new process, including the still-visible Controls case if it occurs naturally. Require independent identities and permissions, a sealed first result, clean intermediate Live, both guard gates, locally initiated second start, two complete confirmations and recovery. No interaction from Codex or the operator between starts except emergency intervention. Recheck the intermediate target and hard cap. Keep one development branch and shared fixtures. Combining the engineering is reasonable. Combining first-use CLI discovery and successive runtime qualification would risk a second dispatch before the routing and protection assumptions are established.

**002J and 003.** A later reviewed full-race profile could replace only the fixed short trigger with verified race identity, driver finish evidence, conservative indexed EOF margin and approved longer deadlines. Existing [finish and STOP rules](../Snapshot/Successive.md) apply where relevant. Do not infer finish from a stale label, a single file or EOF. Reserve selected-property recording and Snapshot decisions for WORKFLOW 003, the next independent number. Neither milestone implies unattended approval.

**Decisions requested from Workflow & Tools Management.** Accept or amend the PowerShell and same-user file design, the one pre-authorised conditional Live request per entry, the bounded plugin exchange worker and the opt-in single/pair guard profile with fail-only inputs. Approve the shared implementation scope and the two review gates separately from runtime allocation. Keep controller deadlines provisional until measured. Require fresh authority for executable work, each supervised qualification and any future unattended design. No desktop change or production merge is requested.
