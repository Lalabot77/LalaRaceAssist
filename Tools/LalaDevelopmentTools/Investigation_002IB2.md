# WORKFLOW 002IB2 — CLI Process Identity and Forwarding Lifecycle Investigation

**OWNER REVIEW · Laptop · Offline · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)**

Both 002IB1 campaigns stopped because **each worker independently saw at least one extra process named SimHubWPF and rejected its count or elapsed presence**. The closure times fit the hypothesis that the authorised launcher was still visible at the one-second check. Neither worker recorded the set it saw. A second extra process, a succession of processes or an unrelated instance could also explain the stops. **Keep the protection unchanged pending evidence.** A genuine competitor warrants the existing stop.

Scope is Development Tools. Compare the [accepted 002IA1 single](Qualification_002IA.md#002ia1-supervised-spielberg-qualification) at `381592f6` (v0.5.1.0, evidence `8402ea09`) with [both 002IB1 attempts](Qualification_002IB.md#002ib1-supervised-campaigns) at `29999fdb` (v0.6.1.0, evidence `1b1e4e6d`). The two guard sources match across the tested revisions. The earlier 002IB RefusedEntry was a different stop. Neither 002IB1 run exercised the corrected Replay transition.

**Follow-up.** [002IB3 supervised observation](Observation_002IB3.md#supervised-spielberg-observation) confirmed a one-second rejection of the authorised launcher in a new single. The earlier pair identities remain unknown.

## What the workers decided

1. [PairGuard.ps1](PairGuard.ps1#L18-L44) arms against exactly one responsive windowed SimHubWPF at the original path, CloseInTray false, no iRacing. It binds PID, UTC start ticks, window, log creation and offset, controller PID and start ticks, profile and monotonic origin before starting the workers.
2. [Each worker](PairGuard.ps1#L110-L168) opens its own native stream, binds the controller and refreshes its own original target. [Test-PairBinding](PairState.ps1#L8-L12) checks exit, ID, path and birth. Controller exit, abort, invalid or five-second-stale pulse, changed log creation or window and simulator presence have distinct stops. The worker samples its Stopwatch clock before enumerating. Peer identity, exit, result, heartbeat and error checks and native parsing follow the competition test.
3. [Lines 150–156](PairGuard.ps1#L150-L156) enumerate `Get-Process SimHubWPF | Where-Object Id -ne $plan.HostId` once per controlled monitor iteration. Zero clears that worker's timer. First non-empty sample starts it. With a non-empty set, **count ≥2 OR elapsed ≥one Stopwatch second OR phase Settling** immediately selects `competing process`. Only one extra below that threshold outside settlement survives this check. No restriction to a dispatch, PID, path, session, parent or arguments. A different PID without an intervening empty poll inherits the elapsed time. The timer starts at the first positive poll, independently of child creation and gate time.
4. [The loop](PairGuard.ps1#L169-L222) requests 100 ms sleep when caught up and can iterate immediately with unread data. Work and scheduling vary. The roughly one-second memory CSV is a heartbeat. It has no process list. Each worker decides locally before reading the next log chunk. Both were still awaiting first Replay, ruling out settlement. Neither the common label nor matching outcomes prove the same subcondition or PID.
5. On failure both enter [normal close](PairState.ps1#L103-L117) without settlement or the success-only reserve wait. Each rechecks the original binding and can issue up to two CloseMainWindow calls with 10-second waits if still alive. No force termination. Each result is written **after** this path. It cannot identify the first caller, number of actual close calls or decision tick.

### Controller and worker disagreement is possible

[Campaign.ps1](Controller/Campaign.ps1#L396-L469) writes a request-bound start intent after Received and Armed, rechecks safety, then directly starts the pinned installation executable with shell execution disabled. All three intents and both source versions select `-startreplay IRacing 20260616_133857.telemetry`. The expected direct parent is the respective PowerShell controller. The plan preserves its PID and creation time. [Preflight](Controller/Campaign.ps1#L471-L490) checks the installation executable hash (SHA-256 prefix `B43112A9C31DD578`). The candidate field in host metadata identifies the Development Tools DLL.

The returned Process supplies PID and UTC creation ticks. LauncherCreated and Dispatch are journalled **after** launch. Assert-Host allows just that extra PID and birth, also checking original session, responsiveness, window and context. The workers do not consume this correlation. The controller samples separately and cannot exclude an extra that only the workers saw. No retained independent OS record verifies the child's loaded image, actual command line or parent. These are launch instructions and expected lineage. No additional identity can be assigned from the archives.

[Host checks precede exit polling](Controller/Campaign.ps1#L650-L661). The slot's launcher.json is written when HasExited is observed. [Failure collection](Controller/Campaign.ps1#L785-L793) can first record that observation retrospectively. A later LauncherExited journal entry adds more delay. None records actual OS exit time.

## Three dispatches on 26 December 2026

UTC, rounded to milliseconds. A and B denote separate attempts, both at ordinal one. Process labels are local to each column. Exact PID and birth pairs remain private. Dispatch is the stored pre-launch time, not journal append time.

|Evidence|002IA1 single|002IB1 A|002IB1 B|
|---|---:|---:|---:|
|Original host created|18:16:22.000|20:55:30.181|21:00:20.792|
|Controller created|18:17:36.202|20:56:11.218|21:00:56.959|
|Gate A|18:17:38.027|20:56:20.030|21:01:06.406|
|Controller records both ready|18:17:39.770|20:56:22.778|21:01:09.280|
|Dispatch|18:17:40.069|20:56:23.231|21:01:09.882|
|Launcher created|18:17:40.076|20:56:23.252|21:01:09.902|
|LauncherCreated journal|18:17:40.088|20:56:23.279|21:01:09.929|
|Native Replay|18:17:41.014|Absent|Absent|
|Primary / reserve Replay receipts|18:17:41.053 / 18:17:41.047|Absent|Absent|
|PlaybackConfirmed|18:17:42.117|Absent|Absent|
|Native Live after Replay|18:17:51.175|Absent|Absent|
|Native Closing simhub|18:17:56.368|20:56:24.383|21:01:10.984|
|Controller HostSafety first failure|None|20:56:24.536|21:01:11.296|
|Native Final Exit|18:17:56.640|20:56:24.708|21:01:11.158|
|Primary / reserve results, both exit=True|18:17:56.775 / 18:17:56.776|20:56:24.817 / 20:56:24.817|21:01:11.503 / 21:01:11.504|
|Exit observed relative to dispatch, all −1|+1.007882 s|+1.835857 s|+1.772595 s|
|Approximate birth to exit **observation**|1.001 s|1.815 s|1.752 s|

Use (observed − dispatch.tick) / recorded frequency (10 MHz). The last row also subtracts the UTC birth offset, so is approximate. Even the pass was observed about one second after creation. No row measures sustained worker visibility. The failures' exit observations came after Final Exit. They cannot establish that the child survived until closing or exceeded one second.

* Single — native Replay at dispatch +0.945 s, matching guard receipts, 20 Replay samples with frame and status among 99, advancing expected recording, one SDK call, native Live and SDK clearance. Both workers completed normally.
* A and B — last primary/reserve heartbeat before rejection at 20:56:23.494 / 20:56:23.494 and 21:01:10.111 / 21:01:10.068 respectively. Each rejection falls after its last heartbeat and before its result. Native closure began +1.152 s and +1.102 s after dispatch. For the launcher alone to trigger the initiating worker’s one-second rule, its first positive clock sample would have to be within about 131 ms and 82 ms of creation respectively (closing stamp minus birth minus one second, assuming aligned clocks and zero close latency). Plausible with these polls, unproven. The logged closing time is a host marker, not a guard timestamp.
* Both controller failures were the composite “Host changed or unsafe” after closing began. Neither pinpoints the failing predicate. All 54 and 56 SDK samples were Live with no frame or status. Only Received and Armed were acknowledged. No native Replay, SDK assignment, gate B or second dispatch. Delivery remains unknown. The initial mouse movement report and subsequent clarification do not establish causality. B had no owner interaction.
* The existing-log RollingFileAppender diagnostic recurred in the [accepted account](Qualification_002IA.md#limits-and-retained-state) and once in each failure console. It has no measured duration or process attribution. It distinguishes neither delivery nor lifetime. No basis to alter logging or attribute −1 to it.

**Evidence audit.** Rehashed all entries and checked counts against the private timed, exchange and final manifests (74/44/79, 37/8/42, 37/7/42). Every timed entry matched its final copy. Compared plans, host and launcher bindings, candidate hashes, controller decisions, request and plugin records, both sets of worker files, native logs, failure and recovery dispositions. All three final records show verified exit and recovery. The accepted single reached PASS after reconciliation. Both protected pair failures remain FAIL. No process census in the archives. No matching local Sysmon channel was available and Windows Security history required elevated access. No audit settings changed. Keep raw records and recovery copies private.

## Smallest conditional correction

**First obtain a decision trace.** If it shows genuine competition, keep the stop. If it shows only the authorised child reaching the threshold, reuse the controller's existing one-shot intent and returned Process identity. Avoid a second launcher service or a global timeout increase. The following is a design for approval only.

1. Before launch bind the immutable intent to controller PID and birth, original host and session, campaign, request, digest, ordinal, gate, exact executable and arguments and a single launch window. Require both workers ready for that intent. Keep all original pre-dispatch checks and time margins. Immediately publish one atomic creation receipt from the returned handle with intent reference, dispatch tick, PID and birth. Reuse the existing LauncherCreated fields. Bind the receipt to the current request and reject overwrites. Never wait for the exit file to publish identity.
2. Each worker continues enumerating independently. Outside an armed dispatch reject any extra immediately. During the publication race allow at most one **pending** candidate consistent with the intent. Pin the initial process instance and first-seen tick. No blocking wait, clock reset, transport credit or further start. Contradictions fail immediately. Missing publication must fail by the existing first-positive +1 s or any earlier limit. A process born before dispatch fails even if seen later.
3. Each worker must independently reconcile the receipt with OS evidence for PID plus exact creation, stable process reference, session, canonical image path and pinned binary, direct controller parent and lifetime, exact argument vector and dispatch interval. Controller assertions alone cannot qualify it. Reject inaccessible or conflicting evidence, additional processes, swaps, reused PID, stale or duplicate receipt, new host window or independent startup activity. For a child that exits before inspection require equivalent trustworthy start/exit evidence available to each worker or fail closed. Establish feasibility and latency offline before adopting this design.
4. Only a verified child could remain visible for one second or longer, only for its own unfinished dispatch and only with explicit approval. Require a short hard cap measured from dispatch, justified by observations and approved in advance, never later than the earliest applicable current limit. Until then retain today's cutoff. Track the same instance to exit, retire the exception permanently on exit and reject replacement or reappearance. No carry into the next gate or settlement. Identity proves which process was started, never successful or harmless forwarding.
5. Retain independent controller loss, pulse, peer, host, simulator, log and native checks during every state. Preserve permission and SDK silence limits, launcher exit and two fresh matching native receipts plus SDK identity and advancing samples before gate +15 s and within 3 s of first playback evidence. Preserve SDK target ~10 s, fallback immediately on uncertainty or ~15 s if unconfirmed, Live before the earlier of Replay +25 s or gate +40 s, existing invocation cutoff, intermediate Live target 15–20 s and hard cap 35 s, five-second final settlement and absolute 90/120 s including startup. Stop on failure, normal bound-host close, no repeated assignment, automatic redispatch or retry.

## Next evidence gate — separate approval required

No exercise performed. Offline fixtures can test correlation, publication races and decision logging. Existing authorised audit exports, if available, could narrow past process lifetimes without playback. They cannot reconstruct unrecorded worker polls. Idle or no-argument starts do not demonstrate forwarding of the approved replay command.

* **Question.** At each positive poll, was the only additional process the exact returned launcher, and which predicate caused each decision? First verify diagnostic overhead and event completeness with offline doubles. Obtain separate approval for diagnostic instrumentation and a fresh exclusive supervised allocation before any live activity.
* **Minimum live scope.** One protected licensed original host, Snapshot OFF, one Spielberg dispatch under the existing single profile, at most one conditional Live, no second recording. Both workers retain their existing independent decisions including the one-second threshold. Start capture before arming. Absolute 90 seconds from guard origin including startup, earlier normal limits always apply. End observation at verified closure or the cap. Continue protected recovery separately. A single cannot validate the pair profile or establish what a stopped launcher would have done later.
* **Capture.** Private, bounded, read-only OS start/exit event capture for SimHubWPF with initial census, pinned controller and worker identities and independent process-handle exit evidence. Require UTC and monotonic correlation, PID and creation, parent identity and creation, session, image path and hash, arguments, window appearance, exit time and code. Record intent, creation, publication, exit observation and native/SDK times. At **every existing enumeration** in both workers record pre/post ticks, phase, original binding, complete extra set with birth keys, timer origin, elapsed, matched predicate, decision and attempted close. Use bounded nonblocking traces, independent of protection. No extra sleep, synchronous expensive queries in the poll loop or new dependency on the observer for closure.
* **Stop and recover.** Refuse launch on missing supervision, licence, fallback, protection, trace readiness or either guard. Any capture loss, conflict, guard fault, controller loss, timing breach or uncertainty stops progression. Retain immediate owner fallback and [normal closure and recovery](Controller/README.md), verify actual exit, preserve evidence, reconcile baseline, recordings, dashboards and Snapshot locations, independently restart original G without tools or replay arguments, close and reconcile again before release. Hold on unresolved differences.
* **Acceptance.** Both independent decision streams must reconcile to a lossless process timeline through closure with bounded clock error. Distinguish exact child only, replacement, multiple extras and unrelated host. Missing joins or ambiguous ordering are inconclusive. A clean run without rejection measures one forwarding lifecycle only. No retrospective assignment of either failed run's PID and no automatic follow-up.

## Proposed regression requirements

[Current controller doubles](Controller/Test-Campaign.ps1) substitute the target for worker enumeration and simulate host checks and launch. Exercise the real decision conditions with scripted process sets and independent worker clocks, including different first sightings, backlog and boundary equality. Check the precise reason, bound closure, evidence preservation and command counts in each case.

|Scenario|Required result|
|---|---|
|Exact child, normal and >1 s, exit 0 or −1|Only the bound child qualifies under an approved cap. Current policy still stops at ≥1 s of sampled presence. Exit alone never confirms playback.|
|Publication before/after first poll, at expiry, missing or contradictory records, exit between polls|Correlate only in time with positive evidence. No grace renewal. Reject late, unverifiable and conflicting identities.|
|Wrong image, hash, parent, session, arguments, ordinal, intent or birth|Reject even a single short-lived matching name. Reject a pre-existing or out-of-gate extra.|
|Unrelated instance, two extras, alternating IDs, PID reuse, replacement after exit or new window|Immediate stop on conflict. Zero samples cannot revive a retired exception.|
|Host replacement, controller death or stale pulse during forwarding, peer loss or log change|Surviving worker stops independently. Never target a replacement for closure.|
|Exit without playback, partial or conflicting SDK/native evidence, late delivery or expired budget|No delivery credit or retry. Test both sides of every deadline, including 90/120 s, during pending and verified states.|
|Accepted single and ordered pair with distinct permissions, plus failed first slot|Require unchanged 002IA1 transport proof, 002IB1 transition rules, exact setter counts, immutable first result, new identity per slot, no second start after failure and verified recovery.|

**Separate open risk.** [Intermittent Windows file access](Qualification_002IB.md) remains unresolved in offline testing. Neither failed live campaign documented an access denial, sharing violation or collection fault. These short runs do not qualify sustained reliability. Keep that investigation separate from the console diagnostic and process decision.

**Verification and disposition.** Static source and archive checks passed. Compilation and automated logic suites were not repeated for documentation. No manual runtime, allocation, instrumentation, guard, deadline, executable, production or dashboard change. Property Snapshot list reviewed: no, because no property changed. Recommend owner acceptance of the findings only. Command Centre approval is required for instrumentation and live observation, any change to independent admission or the one-second rule, and any subsequent qualification. Retain the single pass, both branches and worktrees, draft #1021, conversation and private evidence. 002IB unqualified. 002J and 003 on HOLD. Next independent number 003.
