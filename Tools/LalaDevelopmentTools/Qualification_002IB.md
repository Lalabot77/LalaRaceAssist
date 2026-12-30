# WORKFLOW 002IB — Successive Controller-Managed Replay Qualification

**[002IB6A permission-free idle](Idle_002IB6A.md) · OWNER REVIEW · offline PASS 3/3.** Candidate `4c0954d8` adds an explicit zero-recording profile. Normal closure requires five continuous seconds independently proven by each worker. No installed runtime. Retain the qualified 0.6.3.0 rollback. The earlier results below remain version-specific.

**[002IB5B6 concurrent shutdown and file availability](Reliability_002IB5B6.md) · accepted rollback · offline PASS 3/3.** Development Tools 0.6.3.0 replaces only the idle advertisement using a flushed sibling and an atomic Windows rename. Both guards require proof of a successful WM_CLOSE post before treating a vanished HWND as expected and still prove exit independently. Keep the controller, guards, witness, holder and DLL together. Retain the [002IB5B5 evidence](Startup_002IB5B5.md). [002IB6 installed idle assessment](Installed_Idle_002IB6.md) blocked before deployment. The qualified controller issues a recording permission immediately after guard readiness. Windows endurance remains open.

**002IB1 · [offline correction](#002ib1-offline-correction) · [two supervised campaigns FAIL](#002ib1-supervised-campaigns) · recovery PASS · laptop released.**

**002IB · laptop · offline PASS · [supervised pair FAIL](#supervised-pair-attempt) · recovery PASS · laptop released.** [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [controller and operating instructions](Controller/README.md) · [pair configuration](Controller/pair.json) · [offline reproduction](README.md#build-and-verify-offline).

## Candidate and scope

[Implementation 0c8904e8a982ee87b24c905a9fc629e2cb220b6c](https://github.com/Lalabot77/LalaRaceAssist/commit/0c8904e8a982ee87b24c905a9fc629e2cb220b6c) on `codex/881-workflow-002h-laptop`. Preserve the [accepted 002IA1 single at 8402ea09](https://github.com/Lalabot77/LalaRaceAssist/blob/8402ea090b97f74050e77c994fd7d14974108d0c/Tools/LalaDevelopmentTools/Qualification_002IA.md#002ia1-supervised-spielberg-qualification) as rollback parent and retain its separate 0.5.1.0 binary. Command Centre accepted and closed 002IA and 002IA1 in their single scope. The [002H pair](Qualification_002H.md) used manual starts. This qualification uses controller-managed starts.

The private PowerShell 7 controller accepts the single or the exact fixed order. Before the second permission it requires the first native and SDK acknowledgements, a sealed result and verified references, continuing healthy workers and host, fresh Live, a new SDK offer and gate B acknowledged by both guards. The single bounded exchange worker creates a distinct disarmed trial only after an explicit bound handoff. The second one-shot request and start intent carry their own ordinal, family, gate, nonce, request ID and digest. Reappearing consumed requests fail. There is no third slot. The unchanged SDK dispatcher owns the only setter call. A nonzero launcher exit remains diagnostic. Neither launcher status nor retained Controls or DataCore can prove transport.

The [existing guard state machine](PairState.ps1) and [workers](PairGuard.ps1) are unchanged. Each independently reads the original native stream. The 120 s budget includes guard startup and final settling. Replay must start before each gate +15 s and second Replay before first Live +35 s. Native Live must precede the earlier of that Replay +25 s and its gate +40 s. Gate B opens after 15 s of continuing Live to target a 15–20 s interval. The controller refuses to open it without room for the full gate under the intermediate cap. The 13 s controller return limit, fallback on doubt or at approximately 15 s, 9.65–11 s SDK window, five-second final settlement, pulse and peer protection remain. No repeated assignment, retry, automatic recovery launch or deadline extension.

## Offline verification

1. **Compilation PASS.** Visual Studio MSBuild, Release x86, .NET Framework 4.8 and C# 7.3. Zero warnings and errors. Development Tools 0.6.0.0 under `bin/002IB/Release`. DLL SHA-256 `12FE4C6E2AE3312345373356991A76FA0F216B13CF7F32AFC8A509B54DC982D2`.
2. **Automated logic PASS.** Single exit zero and delayed −1 paths each completed one start and one setter with SDK and native proof. Passed 18 one-shot, 15 paired legacy cases, 17 worker refusals, two CSV collisions, saturation, timing and lifecycle, CLI boundary and loss cases, 13 invalid protected keys and both recovery verdicts. Snapshot regression tests passed 817 stream splits and 19 Python cases. A transient missing idle filename during synthetic handoff exposed the replacement window. The pair now permits the same single read-only 10 ms re-observation used for sharing contention. The age limit still applies. No command is repeated.
3. **Static and offline integration PASS.** Eleven scripts parsed. Both canonical permission and intent shapes round-tripped in the x86 CLR including the null description. IL showed 32BITREQUIRED and one Live setter. The development output contains only its own DLL. The production solution, project, packaging, LiveTrial, both guard scripts, Snapshot tools and recording templates remained unchanged. Property Snapshot list reviewed: no, because no exposed property changed.
4. **Manual runtime FAIL.** See the [supervised attempt](#supervised-pair-attempt) separately from the synthetic results below.

### Synthetic measurements

Two real worker processes used a temporary native stream, process doubles and SDK fixture. The final synthetic pair reached its timed summary at gate +44.355 s with two complete guard journals. First playback advanced from 19 to 601 in 10.022 s of native Replay. Second playback advanced from 5 to 586 in 9.770 s. Intermediate Live lasted 16.698 s. The first launcher returned 0 and the second returned −1 before delayed Replay. Two starts, two distinct permissions, one invocation each, 35 and 36 sealed evidence references. Both recovery paths passed including simulated failed playback followed by safe release.

Reusing the consumed first permission stopped before dispatch two. Wrong and missing second playback and a second setter exception stopped progression. All four preserved the sealed first result and both worker exits. Negative checks also covered stale first acknowledgements, missing intermediate Live or clearance, elapsed cap, duplicate dispatch and permission, extra Replay and altered second evidence. In three readiness trials, one intermediate Live trial and one second-playback trial, both workers independently observed parent exit 37 and closed the synthetic host normally.

### Recording validation

The six retained family hashes and lengths matched the private inventory. Version 2 indices contained strictly increasing in-file offsets and finite increasing timestamps. Metadata durations matched the last timestamps exactly. Full ranges, recorded timestamps, unpaused 1× and the expected identities are mandatory.

|Order|IRacing telemetry|Car and track|Description|Records|Seconds|
|---|---|---|---|---:|---:|
|1|`20260616_133857.telemetry`|McLaren 720S GT3 EVO · Spielberg GP|Pit Entries|9,460|158.2704278|
|2|`20261005_104221.telemetry`|Caterham 420R · Zandvoort 2023 GP|null|83,938|1409.0488363|

### Tested checkout hashes

SHA-256 values below refer to the Windows checkout with CRLF. Raw recordings, family manifests, private configuration, recovery copies and local logs stay outside Git.

|File|SHA-256|
|---|---|
|Controller/Campaign.ps1|`6B3D899750A2D0F699180D29E36E44842A11647B38D50645483BEE0EAE73F987`|
|Controller/Invoke-Campaign.ps1|`254031F16A2D003F72C8C425165D61A21B21A50B244DBEA2C9824949D66C8839`|
|Controller/pair.json|`256B9E968E6B2A39A1EEFED78598945F990BD06BCAB30789CD0B76514D7D9FAD`|
|PairGuard.ps1|`76DD1FE1AADAA4C7D62CE251012DBCB828103694A365DA8C28441D1C4D9C6D76`|
|PairState.ps1|`8930F3FE6BDB00D4CBDE5ABFEBFA97CFD00256FCD73684DED2A4124365AFEDD8`|

## Supervised pair attempt

**26 December 2026 · laptop qualification FAIL · protected recovery PASS · [runtime released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8101190608).** The [one allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8101096299) was consumed on [7367128d1069b55d518d3d96e55d000566bb348d](https://github.com/Lalabot77/LalaRaceAssist/commit/7367128d1069b55d518d3d96e55d000566bb348d), with the exact 0.6.0.0 DLL above. No further campaign is authorised.

The owner confirmed supervision and immediate fallback. The laptop was exclusively held. Both recording families passed preflight. Original signed SimHub 9.13.11 was licensed, Live and responsive. Installed ENGINEER G was Loaded and Monitor Ready. Only the verified development DLL was added. Snapshot stayed off. The controller confirmed a matching idle offer and both independent workers before permission. One host and one plugin instance persisted until normal abort closure. No owner intervention, additional Codex turn during execution, retry, redispatch, rearm, forced exit or deadline extension.

### Spielberg entry and abort

Times are UTC. Gate offsets use the controller's monotonic clock. Worker receipt offsets record observation, distinct from the native timestamp and subsequent controller collection.

|Event|Evidence|
|---|---|
|Ready and authorised|Both workers ready +1.863 s. One gate A permission published +1.881 s. Received and Armed at sample 166.|
|Start|One Spielberg CLI dispatch at 19:16:00.040356, gate +1.998 s. Launcher exit −1 observed +2.870 s. The RollingFileAppender diagnostic reported Append false and an existing SimHub.txt. Preserved privately. Logging configuration unchanged.|
|SDK|Sample 167 was Live. At 19:16:00.830294 (+2.788 s), sample 168 read the same manager in Replay twice but had no frame, no DataCore value, absent ReplayStatus and no metadata or position. The exchange rejected ordinal 1 with `RefusedEntry` at 19:16:00.831302.|
|Native|Replay logged 19:16:00.838, 0.798 s after dispatch. McLaren 720S GT3 EVO and Spielberg GP appeared at 19:16:00.894. Primary received Replay at +2.843 s and reserve at +2.840 s. Neither saw Live.|
|Stop|First failure at 19:16:00.948177 was `TransportUncertainty` (exchange rejected or unavailable). Normal close began 19:16:00.985. ExchangeFault and Ended were logged, followed by Final Exit at 19:16:03.285. Both workers confirmed exit at 19:16:03.432, process codes 0, no stderr. Both sequences incomplete. Timed result at +5.652 s of 120 s.|

The [entry check](TrialExchange.cs) applies [Expected](LiveTrial.cs) to the first observation outside clean Live. Sample 168 cannot satisfy that predicate. The [controller](Controller/Campaign.ps1) also requires populated status, frame and matching playback details. This is consistent with observing a transition before the recording context was available. The evidence ends before any subsequent populated sample. It cannot establish whether or when the context would have completed. The launcher code did not decide the result.

* **Spielberg** · one permission consumed by rejection, zero SDK invocations. Native entry and manager mode alone cannot verify file identity, timestamps, range, effective speed or advancing playback. Slot verdict, delivery, transport and assertions UNKNOWN. No RecordingConfirmed, Advancing, SDK return or native Live. No post-Live DataCore observation.
* **Zandvoort** · blocked before gate B. No second offer used, permission, dispatch, invocation or result. Intermediate Live, second startup with retained Controls, post-Live lifecycle and final success settlement were never reached. The owner saw Controls with fallback accessible before closure. The final Retained field refers only to that observation.

### Evidence and recovery

The timed evidence verdict is **FAIL**. Neither slot was sealed. The partial first result lists six verified references and no native receipts. Both native entries were collected into the campaign summary during abort. The normal exchange reader stops on the rejection marker. Its collection pass encountered a rejected event before collecting the second sample. The separate private exchange preserves that sample and the rejection. The sample matches observer CSV row 168, the rejection sequence and the request digest. Both guard journals, the native failure log, observer exports and controller records remain private. All files in the timed (34), exchange (8) and final (39) copies passed manifest hash verification. These copies preserve the failure without upgrading the verdict.

The closed-host baseline contained 2,020 files including 1,648 dashboard files, 279 PluginsData files, 92 logs and LaunchPlugin.dll. Archived and removed the verified temporary DLL after process exit. Archived and reconciled 57 changed or new files, including the replay-time iRacing store, and restored one missing rotated log. Verified the baseline before independent original G startup. Licensed Live, Loaded, 15 profiles, Monitor Ready and 671 DataUpdate calls without Development Tools or replay. Normal Final Exit. Archived and reconciled 49 restart changes. Both passes verified binaries, the 156-file recording inventory, all six selected hashes and both empty Snapshot destinations. Host SAFE, exit and recovery PASS, release READY. Claim reconciled, lease released at 19:17:41 UTC and lock independently checked free.

**Disposition** · Hold successive qualification. Preserve 002IA1 single acceptance and the 002H manual pair separately. Recommend an offline reproduction of sample 167 → 168, including delayed, missing and contradictory status and complete rejected-event collection. Any future design must preserve positive identity, advancing playback, all deadlines and one-shot protection. A corrective candidate and a fresh supervised allocation would be needed before progression. No unattended operation, production change, UKSIM verification, 002J or 003 execution.

## 002IB1 offline correction

**WORKFLOW 002IB1 — Replay Transition Admission Correction** · Laptop · offline only. The previous playback allocation is consumed. No installation, host launch or runtime reservation. Retain the [failed 002IB evidence](https://github.com/Lalabot77/LalaRaceAssist/commit/38d0e922c9c6c94f22117c524259031b787f4992) and the accepted 002IA1 single separately.

### Reconstruction and behaviour

Rechecked the private timed, exchange and final manifests and the request binding. Sample 167 was clean manager Live without a frame or status. On 168, both manager reads returned Replay while frame, DataCore, status, metadata and position were missing. The SDK refusal preceded native Replay and the car and track lines. The [002IA1 entry predicate](https://github.com/Lalabot77/LalaRaceAssist/blob/8402ea090b97f74050e77c994fd7d14974108d0c/Tools/LalaDevelopmentTools/TrialExchange.cs) already required the entire matching context at the first departure from clean Live. The controller independently required a populated Replay row. This assumption predates the paired implementation. The trace does not establish whether a complete context would ever have followed.

The [SDK trial](TrialExchange.cs) and [controller](Controller/Campaign.ps1) now check each available field for contradictions on both entries. Stable same-manager Replay with compatible missing context waits on the current permission. This contributes no progress or command. A status arriving early must already have fresh identity for this ordinal and must persist. Wrong identity, unsafe playback, regression, status replacement or loss, manager change and reversion fail closed. The initial position limit remains 65. Only a full matching sample and a later advancing sample can establish playback. The [dispatcher](LiveTrial.cs) still revalidates before its one setter.

The first manager Replay starts the SDK clock even during a wait. The controller takes the earliest native or SDK evidence for acknowledgement and return limits. No gate, offer, intent, permission or deadline is renewed. The existing 3 s acknowledgement, gate +15 s, 9.65–11 s SDK window, 13 s return limit and all paired guard budgets above still apply. The second trial resets entry state only after the existing independent clearance and seal checks.

After verified exit, failed campaigns have a separate bounded event and observation scan. The summary links to `failure-<ordinal>/admission.json` with the original failure, request, digest, both available guard receipts, rejected event and matching observation. Its CSV includes frame, manager, status and metadata fields. With no SDK rejection the event remains null and the latest available observation is retained. Missing or malformed evidence stays unqualified. This does not alter a sealed result. Replaying the archived 002IB records through the collector recovered the original TransportUncertainty, RefusedEntry and sample 168 with both native receipts. The corrected controller classified that same sample as incomplete.

### 002IB1 verification

[Source 0dc81024e8d281ec86db8c60597d061ff735bdda](https://github.com/Lalabot77/LalaRaceAssist/commit/0dc81024e8d281ec86db8c60597d061ff735bdda) · Development Tools 0.6.1.0 · `bin/002IB1/Release/LalaDevelopmentTools.dll` · SHA-256 `0190F7B31C72DB37B465F797E290867FC8B34E1CFF082C4C6A26CEE25A5DBFD3`. Retain the previous binaries and the private evidence separately. [Reproduction steps](README.md#build-and-verify-offline).

1. **Compilation PASS.** Rebuilding the committed source reproduced the DLL hash above. Visual Studio MSBuild 18.12.3, .NET Framework 4.8, Release x86, C# 7.3, zero warnings and errors.
2. **Automated logic PASS on completed fixtures.** Entry permutations covered frame first, status first, metadata before frame, delayed positive identity, contradictory fields, changed manager, status reuse and replacement constraints, gate and acknowledgement boundaries and permission expiry. Permanently missing status, frame or metadata stopped with no progress and no setter. The synthetic 167–168 replay preserved the original event and observation despite rejection. Both workers observed controller exit during incomplete entry, at readiness, between recordings and in playback two. Wrong or absent second playback, consumed request reuse and second setter failure stopped with both worker exits and the original first seal intact. Single regressions, 18 one-shot and 15 paired legacy cases, 17 worker refusals, two CSV collisions, saturation, dispatch and guard suites passed. Snapshot regressions passed 817 splits and 19 Python tests.
3. **Static and offline integration PASS.** Eleven scripts parsed. Both profiles round-tripped permission and intent in the 32-bit CLR. IL shows one Live setter and 32BITREQUIRED. Six family files, metadata, durations and ordered indices revalidated. No production project or packaging inclusion, guard or template changes. Property Snapshot list reviewed: no, because no exposed property changed.
4. **Manual SimHub runtime pending at the offline checkpoint.** See the subsequent [supervised results](#002ib1-supervised-campaigns). UKSIM recovery was reported complete by management. This work stayed on the laptop.

|Synthetic profile|Native Replay seconds|Intermediate Live seconds|Timed seconds|Starts / setters|
|---|---|---:|---:|---:|
|Single exit 0|9.806|—|18.888|1 / 1|
|Single delayed −1|9.887|—|20.220|1 / 1|
|Single delayed −1 and context|10.351|—|21.370|1 / 1|
|Pair, second exit −1|9.935 and 10.418|17.105|47.031|2 / 2|
|Pair, delayed context on both|9.799 and 9.790|17.259|46.505|2 / 2|

Rechecked the timed digests and all seven result seals across the five passing synthetic campaigns. In the delayed pair, samples 13 and 66 were partial, 14 and 67 fully matched, and 15 and 68 established advancement. Both delayed profiles passed synthetic protected reconciliation and restart checks, including retention of a failed verdict after safe recovery.

**Limitations.** Separate offline attempts stopped on intermittent Windows file-access errors or an inactive idle offer. Fresh isolated tests completed. The controller-loss test initially emitted a synthetic host exit during child cleanup. The fixture now allows the independent workers to observe the controller exit first. No guard or timing change was made. Real context arrival order, file reliability and successive transport remain unqualified.

**Original request at the offline checkpoint** · One fresh supervised laptop allocation for Spielberg then Zandvoort in the same licensed host, subject to all original 002IB preflight, protection, timing, independent permissions, result sealing, zero interaction, shutdown and recovery conditions. No authority to launch, retry or progress to 002J or 003.

## 002IB1 supervised campaigns

**26 December 2026 · laptop runtime FAIL twice · recovery PASS twice · laptop released.** The [approved checkout](https://github.com/Lalabot77/LalaRaceAssist/commit/29999fdb3ea0ff4bd6c3f63748dd56508bc1c4ee) used the verified 0.6.1.0 DLL above. The [first campaign](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8103041308) ended with [recovery and release](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8103124776). Command Centre separately authorised [one new campaign](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8103138028) with a fresh lease, protected baseline, host, campaign ID and request. [Second release](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8103225620). Both allocations consumed. No automatic retries.

Both preflights verified the signed original installation, licensed SimHub 9.13.11 in Live, G Loaded and Monitor Ready, fresh matching offers, Snapshot off, both recording families and two ready guard workers. In each run the plugin acknowledged Received and Armed for Spielberg. The controller dispatched that file once. The primary and reserve guards independently reported `competing process`. The host began normal closure before the controller recorded `HostSafety` with message `Host changed or unsafe`. Both worker processes exited with code 0 and empty stderr. Neither completed a transport cycle.

|UTC or elapsed measurement|First allocation|Second allocation|
|---|---:|---:|
|Guards ready after gate A|2.749 s|2.874 s|
|Spielberg dispatch|20:56:23.231|21:01:09.882|
|Dispatch after gate A|3.202 s|3.475 s|
|Native closure began|20:56:24.383|21:01:10.984|
|First controller failure|20:56:24.536|21:01:11.296|
|Native Final Exit|20:56:24.708|21:01:11.158|
|Launcher −1 observed after dispatch|1.836 s|1.773 s|
|Timed duration of 120 s|5.338 s|5.453 s|
|Last observer sequence|54|56|
|Independent G restart DataUpdate calls|495|438|
|Lease released|20:58:24.909|21:03:36.358|

**Interpretation.** All 54 and 56 observer samples showed manager Live with absent status and no frame. Neither native log nor either guard recorded Replay. Both launcher exit observations came during failure collection. The exact exit time and the identities and counts of additional processes were not captured by the guards. The [unchanged guard](PairGuard.ps1) allows a single additional SimHub process for less than one second outside settlement. A longer forwarding process could explain the timing. Multiple additional processes also trigger this result. The evidence cannot distinguish those cases. Launcher −1 alone does not determine delivery. The existing-file RollingFileAppender diagnostic appeared once per run and was preserved privately. No access denial, sharing violation, stranded temporary file in the run or exchange, or collection error was observed.

**Limits.** Neither attempt reached the corrected Replay admission path. Delivery, transport, identity and assertion verdicts remain UNKNOWN. There was no SDK assignment, positive progression, intermediate Live interval, second permission, Zandvoort start or successful slot seal. Timed evidence FAIL in both. Post-Live DataCore behaviour and Controls interference could not be assessed. The owner reported incidental mouse movement in the first run, subsequently confirmed no intervention, and reported no interaction in the second. The first immutable report records Other, with the clarification retained separately. Controls were not seen or uncertain in both. No additional Codex turn occurred during either timed run. No repeated assignment, redispatch, guard change, extension or forced termination.

**Evidence and recovery.** Both failure reports retained the original classification and latest matching bound observation with no SDK rejection event or native receipt. The first plugin reported ExchangeAborted then Ended, the second Ended. Verified all seven partial result references per run and the timed, exchange and final archive manifests (37/8/42 and 37/7/42 files). In each session the temporary DLL was archived and removed after exit. Reconciled 56 changed or new files and one rotated log. Independently restarted the original G without Development Tools or replay arguments, verified licensed Live, Loaded, Monitor Ready and 15 profiles, closed normally and reconciled 49 restart changes. Each reconciliation verified the 2,020-file baseline, binaries, 156 recording inventory entries, six selected hashes and both Snapshot destinations. Claims reconciled, locks checked free and host closed. No production or guard changes.

**Disposition** · Hold successive qualification. Review launcher lifetime and the extra-process check offline before seeking another allocation. Capture exact process identities, creation and exit times and decision reasons in any separately approved follow-up. Preserve the existing safety limits.

## 002IB2 offline investigation

[CLI process identity and forwarding lifecycle](Investigation_002IB2.md) · OWNER REVIEW. In each attempt both workers saw a non-empty extra process set before Replay. Each rejected the count or the elapsed time since the first consecutive positive poll. Neither saved the set or branch. All three compared launchers returned −1, including the accepted single. Neither failure observation establishes launcher lifetime. Preserve the transition correction and unchanged guards. Seek decision evidence before considering an identity-bound exception. No new runtime authority.

**Separate open reliability concern.** Intermittent Windows file access remains unresolved. Neither 002IB1 failure demonstrated that fault. Sustained reliability remains unqualified.

## 002IB4 forwarding protection

[Implementation, captured sequences, fixture results and limits](Protection_002IB4.md). The one-second expiry remains for unresolved identity. Only the exact verified launcher can continue to the proposed two-second ceiling measured from dispatch. [Supervised singles](Protection_002IB4.md#supervised-spielberg-runtime) at `5fbb847d` produced a two-second stop followed by late Replay in the surviving launcher, then a separately authorised PASS with a 0.8170416 s launcher. Both recoveries passed. Laptop released. Successive replay remains unqualified.
