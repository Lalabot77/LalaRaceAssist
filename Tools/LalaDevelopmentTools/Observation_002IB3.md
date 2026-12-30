# WORKFLOW 002IB3 — CLI Forwarding Process Observation

[002IB5B4 follow-up](Witness_002IB5B4.md) · the independent witness now preserves attempts and can complete pending metadata on its original pin. Targeted checks passed. Guard startup separately blocked combined qualification. The evidence below records the earlier revision.

**Laptop · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · internal diagnostics only**

[002IB2](Investigation_002IB2.md) accepted at `e198e22b`. The question is whether the extra processes sampled by both workers match the specific CLI child while the original host remains bound. The two archived failures still lack a census. A new trace cannot recover their missing identities.

## Boundaries and use

Only the separately authorised supervised single may opt in. Follow [controller protection and recovery](Controller/README.md) with the existing licensed host, owner and fallback, exclusive lock, original G, Snapshot OFF and fresh protection. No changes to the DLL, logging, authority, process allowance or guard timing. No second start. Use the existing Spielberg single configuration with a fresh ID.

1. In the **dedicated disposable controller process**, before arming, call [Start-Observation](Controller/Start-Observation.ps1) with a fresh private Directory, verified HostId and Campaign GUID. Stop on any error. Never use a shared interactive shell. The waiting controller alone joins an unnamed notification job. Its new children inherit membership. No job resource limits, UI restrictions or kill on close. Neither the pre-existing host nor the [separate witness](Controller/Watch-Forwarding.ps1) joins. Membership is an observable experimental difference from the prior campaigns.
2. The witness binds the original host and controller, associates the completion port and signals readiness on the controller membership packet. The controller checks that witness PID, creation, controller and campaign binding before arming and before launch. Use the existing Invoke-Campaign run handoff in the same dedicated process. Let it exit. No repeated invocation. Exit of the observer cannot close an application. Neither worker depends on its continued operation for protection.
3. Job packets 6 and 7/8 identify process addition and exit. The controller itself was already running at association. A background reader takes an independent Process handle immediately, before slower enrichment. Record **OS StartTime and ExitTime** from the retained instance separately from packet receipt and journal time. A 256-item queue stops on overflow. The observer also samples the image name outside the job (35 ms minimum rescan interval, variable delay), records first visible main window when observed, checks Win32_Process metadata against live PID, birth and path, and records available parent birth, session, arguments and on-disk image hash. Ancestor lookup can fail after exit. No audit settings or elevated WMI tracing. Metadata marked unavailable or incomplete never proves identity.
4. [Windows job notifications](https://learn.microsoft.com/en-us/windows/win32/api/winnt/ns-winnt-jobobject_associate_completion_port) can be lost. Cross-check lifecycle pairs against job drain, retained handles, independent guard polls and the controller journal. The witness stops on drain after host exit, has a 4,096-record bound and a 125 s process watchdog including pre-arm setup. Observation during the campaign is capped at the original 90 s from the guard plan. No extra runtime or shutdown delay to obtain a record. An unmatched relevant event, unknown birth, incomplete trace, ambiguity or missing stop record prevents a conclusive join. A brief unrelated process between samples can escape detection.
5. On each [worker](PairGuard.ps1) poll, retain in memory the original binding and frequency, decision clock, enumeration start/end, decision stamp, phase, count, first-positive clock, elapsed ticks, first matching predicate in code order, PID/birth list, UTC and trace tick. The original disjunction still decides. No disk writes in the census path. Counts, timing or settlement can overlap. The trace labels the first matching branch. Closure ticks mark actual calls before CloseMainWindow (zero means no call). The worker writes its own bounded .polls file after normal close attempts. Require a complete end row with no trace loss and cross-check .result and native receipts. An abrupt worker death can lose its buffer. Controller loss does not dispose the workers' buffers.
6. Archive trace and both worker records privately, verify actual exits and complete original-only restart, recovery and release. For correlation use PID **and** UTC creation ticks, exact controller lifetime and parent, executable path and pinned hash, session, arguments, campaign and dispatch. Keep native log stamps (milliseconds), UTC .NET ticks (100 ns units), Stopwatch frequency and event receipt latency distinct. Do not treat timestamp resolution as measurement accuracy. Convert monotonic differences from the same origin. Neither exit code nor window state establishes transport.

## Offline verification

* **Compilation PASS.** Visual Studio MSBuild 18.12.3 Release, .NET Framework 4.8, C# 7.3, zero warnings and errors. Unchanged Development Tools v0.6.1.0 SHA-256 `0190F7B31C72DB37B465F797E290867FC8B34E1CFF082C4C6A26CEE25A5DBFD3`.
* **Automated logic PASS.** [Test-Observation](Controller/Test-Observation.ps1) uses a dedicated waiting PowerShell child and isolated sleeping fixtures. Non-elevated WMI start/stop trace subscriptions were denied. Early synchronous enrichment missed a short process. The final independent port reader captured all five child lifecycles (1,793, 534, 792, 76 and 604 ms rounded). The first four matched parent handle creation and exit exactly. Concurrent children had verified parentage and arguments where available. The 76 ms child had unavailable metadata but retained both times and status. The last child survived its parent exiting 37. No installed host used.
* [Test-PollTrace](Controller/Test-PollTrace.ps1) executes the monitor fragment with a synthetic census. Traced and untraced decisions agree on threshold equality, settlement, multiple extras, empty reset, PID change and reuse and unknown birth. Two warmed 1,000-poll comparisons using fresh Process objects averaged 59/144 and 37/143 microseconds off/on. Synthetic single and pair worker traces covered 1,017 polls. Measured decision-to-trace stamp averaged 0.051–0.072 ms per worker, p95 at most 0.108 ms, maximum 4.063 ms including cold paths. These measurements exclude final output and scheduling outside this interval.
* Test-PairGuard, Test-Dispatch, both x86 Test-Wire profiles, Test-Offline (18 one-shot and 15 paired scenarios), Test-Campaign delayed single and delayed-context pair, all six controller loss exercises and both Test-Recovery outcomes passed. Loss checks required preserved worker traces. Run controller fixtures in separate fresh PowerShell processes to avoid duplicate Add-Type definitions. For synthetic worker tracing set the process-local LALA_PROCESS_OBSERVATION variable to fixture only in Test-Campaign's isolated test shell.
* **Static integration PASS.** Original controller and guard protection checks reviewed against the accepted source. No change to the SDK setter, Replay transition, timeout values or 100 ms sleep. Property Snapshot list reviewed: no, because no property changed.
* **Manual runtime performed** at the published diagnostic candidate. [The single observation](#supervised-spielberg-observation) reproduced the protective rejection. No allocation remains. 002IB unqualified. 002J and 003 on HOLD. Windows file access remains a separate unresolved reliability risk.

## Supervised Spielberg observation

**Diagnostic objective met for this run. Replay FAIL, delivery UNKNOWN, recovery PASS, [laptop released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8104035565).** At [0fbcb319](https://github.com/Lalabot77/LalaRaceAssist/commit/0fbcb319d684a2be58675bcf0cba17952f7166c6) both workers rejected **the authorised CLI launcher itself**. Both hit the one-second predicate with exactly one extra in FirstStart. No other SimHub instance appeared in either census. This reproduces the failure mechanism suspected in 002IB2. Neither archived pair has equivalent evidence, so the identities and exact branches in those two runs remain unproven.

### Identity and timing

The single permission, immutable intent, Campaign and request IDs, gate A and launch record match. The Windows witness and controller independently agree on the launcher's PID and exact birth. All 18 positive polls across both workers carried that same key. The witness bound its direct parent to the original controller PID **and birth**, in the same Windows session as the host. Observed arguments were `-startreplay IRacing 20260616_133857.telemetry`. Both processes resolved to the original installation's SimHubWPF.exe with on-disk SHA-256 `B43112A9C31DD578A65D60F03EA73DB538C9460B4F2B26A4E035D99CE546EC14`. The host had no replay arguments. Its initial starter was no longer available for birth verification. Only the original main window was observed. Window sampling cannot exclude a brief window between polls.

Job membership covered the controller, two workers, their two console hosts and the launcher. All six had paired addition and exit notifications. The independent witness and original SimHub were outside that job. The launcher was a direct child of the controller, separate from the two worker subtrees. All process identifiers and full records remain private.

**26 December 2026 UTC.** The private 352-row timeline includes each enumeration, worker decision, SDK observation, job event and exit. Below are the significant events. Times marked ~ map 10 MHz Stopwatch ticks to the recorded pre-call UTC. Journal and native times are their own stamps. Controller journal UTC differed from the mapped clock by at most 0.363 ms at paired samples. This is a consistency check, not an accuracy guarantee. Do not infer ordering across clocks from sub-millisecond gaps.

|Time|Event|
|---|---|
|21:42:27.0824002|Original host created. Development Tools started at 21:42:48.963.|
|21:43:29.0857232|Dedicated controller created.|
|21:43:33.262–33.747|Witness started, bound both originals, received controller association and observed original window.|
|21:43:36.6410212|Single guard origin. Primary and reserve created at 36.692 and 36.727.|
|21:43:39.557–39.606|Controller recorded both ready and issued one permission.|
|21:43:39.702|SDK Received and Armed on sample 95. Controller journalled both at 40.036 and 40.065.|
|~21:43:40.134609|Start intent.|
|21:43:40.2625954|Controller dispatch reference, +3.622 s from guard origin.|
|21:43:40.2871196|OS launcher creation. Job addition received at 40.2873402.|
|~21:43:40.297–40.316|First positive worker clocks and enumerations. Both enumeration end ticks precede the controller's LauncherCreated journal tick.|
|21:43:40.3166833 / 40.3804081|Controller journalled LauncherCreated and Dispatch. Witness persisted enriched identity at 40.4987253.|
|21:43:40.4856132 / 41.0028085|SDK samples 97 and 98 still Live without frame or status.|
|~21:43:41.403|Both workers selected threshold.|
|~21:43:41.412168 / 41.412422|Primary and reserve each attempted one CloseMainWindow against the original host.|
|21:43:41.417|Native closing began. No native Replay or subsequent return to Live.|
|21:43:41.5492764|OS launcher exit, status −1. Job exit packet received at 41.5534121.|
|21:43:41.5748446|Controller recorded initial HostSafety failure after closure began.|
|21:43:41.833 / 41.860|ExchangeAborted and Ended, then native Final Exit. Host exit observed by 41.882285.|
|21:43:41.969–42.037|Both workers recorded competing process with exit=True. Both exited with code 0.|
|~21:43:42.172970|Controller first collected launcher exit, journalled at 42.1802641.|
|21:43:42.315–42.351|Controller exited 1. Job drained with zero unmatched IDs. Witness recorded End. Actual witness exit checked separately.|

**Launcher lifetime 1.2621568 s.** The observed OS exit preceded controller collection by approximately 623.7 ms. Host closure started approximately 132 ms **before** the launcher exited. This run cannot establish uninterrupted lifetime, successful forwarding, the reason for −1 or the effect of logging. The existing-file RollingFileAppender diagnostic recurred. No access denial, sharing violation or evidence collection error was identified. Windows file-access contention remains a separate open reliability concern.

### Independent guard evidence

Milliseconds relative to dispatch, based on the workers' monotonic clocks. Each had 15 empty polls then nine consecutive positive polls. No timer reset, PID change, additional extra or settlement. The clock is sampled before enumeration. Predicate selection and trace writing follow enumeration.

|Positive poll|Primary clock|Reserve clock|Decision in both|
|---:|---:|---:|---|
|1|34.876|34.961|Start timer|
|2|186.781|187.429|Continue|
|3|327.930|328.242|Continue|
|4|465.527|465.493|Continue|
|5|602.775|602.655|Continue|
|6|727.883|727.656|Continue|
|7|860.178|864.572|Continue|
|8|987.741|988.536|Continue|
|9|1127.470|1127.326|Reject at **1092.5948 / 1092.3647 ms** elapsed|

First enumerations ended at +53.155 / +53.159 ms. LauncherCreated tick was +54.222 ms. Workers therefore must handle the interval before publication, even when the controller writes promptly. Final decisions were at +1140.545 / +1140.055 ms. Decision-to-trace intervals on positive polls averaged 0.944 / 0.621 ms, maximum 4.137 ms. Both final intervals were below 0.18 ms. No worker trace loss reported. Instrumentation adds work and job membership differs from prior runs. No uninstrumented counterfactual was attempted.

**Measurement limits.** The original host, reserve worker and its console host yielded invalid 1601 epoch exit values. Reject those values. Host shutdown is supported by the native ending, independent observed exit, worker confirmations and subsequent process checks. Reserve and console exits have separate job packets. Exact exit instants for these three are unavailable. The launcher has a valid retained-handle birth and exit pair, matching independent job events and controller identity. The membership stream does not cover unrelated processes outside the job. An unseen unrelated process between polls cannot be excluded.

### Runtime and protected recovery

One authorised single, one dispatch, no redispatch. The owner supervised without intervention and reported Replay Controls unseen or uncertain. The 90 s budget included guard startup. The timed phase ended at 5.657 s. Both Snapshot settings were off. All 98 samples showed manager Live with no frame or status. Zero SDK setter calls. No native transport receipt, advancing recording, second recording or successful playback assertion. The controller's standard playback evidence flag is FAIL, delivery, transport and assertions UNKNOWN. The separate diagnostic finding relies on the independently preserved process and poll records. No change to the controller verdict.

Verified exit of the host, both workers, controller and witness. All seven partial result references and the 39 timed, eight exchange, three witness and 44 final archive files passed hash checks. All timed files matched their final copies. Preserved the temporary DLL outside SimHub. Reconciled 56 campaign changes and one missing rotated log. Independent original-only restart showed licensed Live, Loaded, Monitor Ready and 15 profiles, with 737 production callbacks and normal shutdown. Reconciled 49 restart changes. Both checks covered the fresh 2,020-file baseline, original binaries, 12 Engineer assets, both Snapshot destinations, 156 recording entries and six selected family hashes. Claim reconciled and actual lock release verified at approximately 21:45:57 UTC. No further runtime authority remains.

### Recommendation for approval only

1. Reuse the existing one-shot intent and returned Process. Bind the intent to the controller lifetime, host, session, campaign, request, digest, ordinal and gate. Publish an atomic single-use birth receipt immediately with the exact returned PID, creation ticks and dispatch tick. Do not wait for the exit file or metadata enrichment.
2. Both workers retain their own census, clock and process reference. During the demonstrated publication race permit only one pending instance inside the matching launch window. Pin the first birth without resetting time. Require positive verification before the existing one-second cutoff or any earlier deadline. Reject conflicting evidence immediately. Fail closed if required evidence is missing or late.
3. Verify independently against OS identity, including direct parent lifetime, session, canonical pinned image and exact arguments. Keep slow metadata collection off the monitor loop. A controller claim, job membership or executable match alone cannot grant admission. Do not introduce a common observer capable of overriding either worker. Require equivalent lifetime proof for a child that vanishes before inspection.
4. Only that verified instance could remain beyond one second. For offline tests evaluate a **two-second hard ceiling from dispatch** for the positively identified child only, always subject to all earlier limits. This is a proposed test bound, not a qualified safe duration. One interrupted sample cannot set a reliable production limit. Retire on exit, reject replacements, reuse, independent host behaviour, additional instances, stale slots and any presence in settlement. Never grant transport credit for exit. Preserve controller loss, peer monitoring, original host continuity, all existing deadlines, one-shot permissions, normal closure and stop on failure.
5. Replay the recorded nine-poll sequence against the current and proposed predicates. Cover earlier/later publication, stalled metadata, boundary equality, unconfirmed short exit, genuine competition, reused PID, host swap, controller and peer loss, late delivery, missing native or SDK confirmation, cap expiry and evidence integrity. Retain the [002IB2 regression matrix](Investigation_002IB2.md#proposed-regression-requirements) and 002IB1 transition cases. Reject invalid OS exit stamps in future automated analysis.
6. Obtain separate Command Centre approval before implementing any exception or changing protection. Require offline equivalence and negative tests, then fresh authority for a supervised single before considering a separately authorised pair. Preserve 002IA1, the 002IB1 correction, worktrees, both branches, draft #1021 and private evidence. 002IB unqualified. 002J and 003 on HOLD. Next independent number 003.
