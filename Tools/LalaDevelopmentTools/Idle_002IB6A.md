# L WORKFLOW 002IB6A — Permission-Free Idle Qualification Profile

**Laptop · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · Offline profile accepted · [002IB6B installed idle](Installed_Idle_002IB6B.md) · class A PASS.** The following report describes the original offline qualification.

**Offline PASS 3/3.** No installation, SimHub session, recording, replay, simulator or runtime allocation was used. The separate Windows fixtures exercised the process and evidence boundaries. Installed results were recorded separately in 002IB6B.

## Candidate register for CORE 034

| Item | Identity |
|---|---|
| Branch | `codex/881-workflow-002h-laptop` |
| Starting publication | `88f33afff97cb59a701500f65e07ac6385af84aa` |
| Accepted 002IB5B6 rollback | `daaee6a634af669f9b1d568e8543f514d27829cc` · 0.6.3.0 · `74ED2823AD479CDEC68B3B40C7186CA414DED75F701181D13E175F8A2A9C7550` |
| New source and scripts | [`4c0954d8caedbdcef5381060c1341ffe4dd90c47`](https://github.com/Lalabot77/LalaRaceAssist/commit/4c0954d8caedbdcef5381060c1341ffe4dd90c47) |
| Development Tools | 0.7.0.0 · `bin/002IB6A/Release/LalaDevelopmentTools.dll` |
| SHA-256 | `DBE6F90E0F5D807F20EA532A08C7897D92753C069489F0A626BE4D3C56349F4A` |
| Main reviewed at entry | `a0c7a37041b4a420c2621bf3f466c76e8a8524d4` |
| Desktop and [draft #1021](https://github.com/Lalabot77/LalaRaceAssist/pull/1021) | `d40dc244a55991d714696dc890d72d88df25d59d` retained |

The [rollback qualification](Reliability_002IB5B6.md) remains independent. Its DLL, three retained batches and common 56-input manifest (`53D87EB6D55B9F5AEA6037FD3684CE31AECD7C6DB763BEBF8B01B20243D7AB75`) were verified at entry. No merge, rebase or CORE integration. Use the new source as a complete unit, including the Job state, worker scripts and matching versioned SDK. A DLL hash alone cannot identify the script revision.

## Verification levels

1. **Compilation PASS.** Visual Studio MSBuild 18.12.3, Release x86, .NET Framework 4.8, C# 7.3, deterministic. Rebuild of committed source reproduced the targeted DLL with zero warnings and zero errors. The rollback output directory was untouched.
2. **Automated logic PASS.** Targeted tests, retained failures, corrective verification and three consecutive complete runs are detailed below. The earlier incomplete batch received no credit.
3. **Static and integration PASS.** PowerShell parse, project and source scope, compiler inputs, binary version, line endings, documentation links, production packaging exclusion and evidence audits. No production source or dashboard changes. The six development sources remain outside the production solution and explicit build list. No reference in either direction. Property Snapshot list reviewed: yes, with no membership change. The eight development delegates retain their meanings. The assembly version advances. The additional campaign field belongs to the private file exchange. The production resolver and seven groups remain unchanged.
4. **Manual installed SimHub runtime NOT PERFORMED.** No licence revalidation, SDK loading in SimHub, actual Monitor Ready, host closure, live transport or restoration restart is claimed.

## What changed

The [installed preflight](Installed_Idle_002IB6.md) found a real admission problem. Single and pair reject an empty list. GuardsReady previously led directly to Send-Permission. The workers needed Replay and Live receipts, so a healthy idle host reached FirstStart timeout at 15 s. The final gate also needed an independent restoration restart. The new route solves the first three constraints and deliberately keeps that restart.

The [closed idle template](Controller/idle.json) permits zero recordings only. It shares the usual fixed supervision, Snapshot off, STOP, no retries, recovery policy and 90 s cap. Use a fresh canonical campaign ID. The checked-in template ID is intentionally unusable, as for single. No recording family is resolved or selected. Preflight still inventories the entire recording tree and checks the protected copies and both Snapshot destinations. A run has ordinal zero, no request ID, no recording slot, no ordered recording result and transport SKIPPED.

### Authority and inhibition

* [Preparation and execution](Controller/Invoke-Campaign.ps1) and [original host creation](Controller/ProtectedSession.ps1) require explicit `-IdleOnly` agreement with the validated template. An accidental single or pair configuration fails before launch. The outside holder seals the profile in [shared Job state](Controller/CampaignSpace.cs.txt) before the first birth. The controller and each worker compare their own view with their plan. Both Begin and launcher branches 1 and 2 refuse this profile. Any such birth is an unexpected member.
* Only the original host inherits the campaign ID in the process environment during creation. The holder rejects pre-existing values and clears its temporary variable in a finally block. [TrialExchange](TrialExchange.cs) latches this inhibit before starting its worker and echoes the campaign on the otherwise standard idle advertisement. Missing or mismatched binding fails validation. Replay profiles keep their original ten-field wire format.
* The controller enters observation before Send-Permission. Separate checks cover permission construction and publication, start intent, launcher creation, second gate and handoff. The SDK samples clean Live only, bypasses trial progression, checks the inbox without claiming or moving files, rejects Claim and denies setter admission. There is no Record operation. Unexpected commands, playback, recording activity, simulator detection or identity loss enter the existing protective path. No redispatch, mode change or next slot follows a stop.

### When five seconds count

1. [Controller](Controller/Campaign.ps1) checks a fresh original process, pinned installation, Snapshot settings, pending export, startup log and advancing idle offer. Both [workers](PairGuard.ps1) retain independent bindings, native streams and heartbeat journals. Readiness still needs the binding row and two further monitoring rows for each. The independent Windows witness must bind the monitored host and identify its controller and both workers by PID, birth, image and parent lifetime. The host image hash must match. A ready file by itself gives no assessment credit.
2. After those checks, the controller publishes one immutable monotonic gate. Each worker and the controller start **separately on their first accepted SDK publication generated strictly after that gate**. Samples from startup do not count. Each worker reads the native stream from its own offset, validates startup and production initialisation, checks the same host, window, log identity and peer, and reads the SDK file itself. Native idle means continuity of this checked startup without activity, errors, partial records or mode transitions. SDK Live is positive evidence. No synthetic Live transition or replay receipt is required.
3. [IdleProfile](Controller/IdleProfile.ps1) fixes campaign, host birth, instance, nonce, frequency and expiry. Every accepted sample must be less than one second old, with coherent UTC and monotonic time. Sequence numbers advance by exactly one, ticks and UTC increase, consecutive sample and observer gaps stay below one second. Rereading the same sequence adds no credit and cannot change its timestamps. Missing, unreadable, incomplete, stale, regressing, skipped or contradictory evidence stops assessment. The replay preparation reread allowance is unavailable here. No fragments are accumulated after an interruption.
4. Both producer and local observation spans must reach five seconds. Each worker publishes its own identity, gate, observation rows and maximum poll gap. The controller validates both and its separate continuous observation before returning their digests. Each worker keeps checking until it receives its own digest and both settle. Completion and normal STOP must precede origin +15 s. Equality fails. The original 90 s cap remains. No additional allowance for observation, slow launches or closure.
5. Normal completion uses the existing protected close. At least one successful close post, two independently confirmed lifecycle records, no recording job births, clean SDK End rows matching the observed sequences and UTC, no setter-event export, no exchange fault and native Final Exit are required. The timed seal covers worker records, traces, controller observation, native evidence, SDK export and summary. The holder verifies the final witness journal, all four exit timestamps and retained handles including the witness, complete empty Job and installation delta. The independent outer caller pins the dedicated holder at creation and records its signalled exit against the terminal digest via `Confirm-IdleHolderExit`.
6. Reconciliation still verifies the protected inventory, claim, outside and inside worker exits and retirement evidence. The first pass keeps the claim. Release requires a separate, later original-only restart record, production loading and DataUpdate evidence, normal exit, a second baseline comparison and intact evidence. The synthetic restart test exercises record validation only. A failure cannot become a successful execution by cleaning up. Class A is success, B graceful protective stop, C autonomous emergency recovery, D assisted recovery and E unresolved safety. Missing proof blocks release.

The 1,800 ms startup allowance, one-second unresolved identity bound, two-second verified launcher ceiling, one-shot permissions, replay and SDK deadlines, intermediate Live checks, and 90/120 s caps remain unchanged. STOP withdraws authority permanently. Normal closure is bounded by STOP +3 s. Existing positive-ownership emergency controls and independent exit verification end at STOP +6 s. Unverified, replaced, unrelated or simulator processes never acquire termination authority. Idle workers publish their independent verdicts before waiting for the peer’s lifecycle publication or observed exit, bounded by the same deadline. This keeps their console processes stable during the peer’s roster check. It grants no extra action time.

## Targeted verification before combined qualification

[Test-IdleProfile](Controller/Test-IdleProfile.ps1) passed all eight final assertion groups. A valid publication and clock were positive controls. Missing, stale, malformed by omission, wrong campaign or birth, one-second observer interruption, skipped and rewritten samples, bad mode records, second-profile configuration, changed duration, relaxed cap and withdrawn authority failed at the intended checks. Producer and observer spans of exactly five seconds completed one tick before the limit. Completion at equality failed. Single and pair still time out in FirstStart without playback. The script exercises six replay boundaries with each of three profile values under the idle Job lock, plus native dispatch and both launcher denials. An independent, real no-window probe verifies immediate rejection at root and each launcher Job boundary.

[Test-IdleSession](Controller/Test-IdleSession.ps1) compiled a disposable x86 [window](Controller/IdleFixture.cs.txt) with the actual development sources and SDK doubles. It substituted fixture paths, process name, hashes, storage, startup text and controlled fault signals only. The dedicated holder, controller, witness, two guards, shared Job, kernel signals, atomic publications and closure used real Windows facilities. The installed candidate DLL was never loaded in SimHub. The synthetic session exercises the source with doubles. The wire suite separately loads the built x86 assembly.

| Injected condition | Required evidence and result |
|---|---|
| Normal | A. After slot removal, primary 5.0716 s and reserve 5.0989 s, 11 samples each. Zero requests, launches, setter writes or transitions. Missing outside-holder evidence and incomplete restart each retained the claim. Valid synthetic restart and second reconciliation released it |
| Controller disappearance | Exit 37 after gate, protective shutdown B, zero writes, claim retained |
| Reserve disappearance | Independently signalled exit 38, no second lifecycle proof, unresolved E, claim retained |
| Unexpected command | The unconsumed payload remained intact. The SDK reported idle-inbox with correct campaign ID, zero setter calls, B |
| Simulated simulator signal | Worker saw the signal, refused action, fixture closed itself, E and claim retained. No actual simulator |
| Blocked normal close | Verified fixture ignored the normal post. C, exact emergency process exit code, both guards confirmed at STOP +3.4463 and +3.4183 s, claim retained |

Targeted replay controls also passed the outside-holder boundary, single campaign, six controller-loss positions or repetitions, refusal and saturation controls, and ordered pair with two starts, two setters, dual native and SDK checks, and a sealed first result. The existing simulator fixture separately confirmed last-moment refusal.

### Two targeted failures preserved without pass credit

* The first injected command landed during the SDK queue wait. It reached the later Claim denial, reported “Idle cannot claim”, left the file untouched and stopped with B. The test required the earlier inbox diagnostic. The corrected worker checks after waiting, never calls Claim in this mode and labels the fault with the campaign. Private terminal SHA-256 `9CE1D30BE2D809A7AFA11700D8823C1C2BC7D8E6A531AFB3F3A5C4803B1C6DC6`.
* During the first blocked-window exercise both guards saw the same emergency exit. Reserve reported C at +3.4487 s. Primary reported “unresolved root job member” at +3.5354 s. Reserve and its console exited during that interval. This supports a retirement overlap but does not identify the exact failing roster query. The holder preserved E. The correction keeps an already-decided idle worker present for the other census. No member is whitelisted, no uncertain identity is accepted and no clock is reset. Private terminal SHA-256 `1017CF8BF2370A56356E4D1892E0F66BAFDE37919435FD0447B43EE736930B4D`.

The retained failed fixtures and all targeted checks are outside the consecutive count. No unrelated failure can satisfy an injected fault.

## Combined qualification

### First combined attempt and count reset

Source [23df11ff](https://github.com/Lalabot77/LalaRaceAssist/commit/23df11ffdd7a5148ce02665223677a2eddfd937c) used the same DLL. The default batch failed after 463.426 s. Controller passed 14/14 and Refusals 18/18. Protection passed 13 checks, then 22/23 lifecycle results. The remaining five Protection checks did not run. **No credit. Count reset to zero.**

BlockedHost requires a verified forwarder to reach dispatch +2 s, a blocked original and emergency retirement. The reserve saw the receipt's PID and creation time with a matching image but reported outside-job in a poll ending about 106 ms after dispatch. Its recorded verdict was about 156 ms after dispatch. Primary recorded pending on the same birth. STOP followed at +186 ms. Both workers subsequently proved the same two exits and C. These later proofs cannot retroactively authorise the first sighting. Neither worker reached dispatch-ceiling. The old predicate did not distinguish missing root membership from missing slot membership. The exact Windows ordering is unknown. Treat an early negative Job observation as a real unresolved replay reliability risk.

[ed325435](https://github.com/Lalabot77/LalaRaceAssist/commit/ed325435bc618ad06a707c421b469ce4806f0b46) records which original membership check failed. It still stops at the first negative, without another lookup, waiting period or exemption. Only the **BlockedHost fixture** now requires a clear FirstStart census from each worker at the intent boundary before its one dispatch. The disposable controller waits at most one second inside the original entry deadline. There is no worker delay, rearm or second dispatch. This isolates the intended blocked-close scenario. All other lifecycle launches retain their original scheduling. A successful fixture cannot rule out the earlier race in unsynchronised launches.

The test additionally requires a posted normal close, the fixture’s actual close callback, a termination request and exact forced exit code. The separate active probe verified immediate root, slot 1 and slot 2 refusals. The targeted BlockedHost then reached dispatch-ceiling on both sides, with the later independent emergency check at STOP +3.539 s. All 18 exit cases, poll traces and a fresh two-worker idle session passed before restarting combined qualification.

| Retained failed evidence | SHA-256 |
|---|---|
| Input CSV | `4C9E7A9A629A1A8680FEE44F1C8C5DE0B64921FE42BAEA15512EE0F661A8381D` |
| Batch result | `796535942AED502F6D7DECF3776482090BB0BB566EE8FB0A8B4EF236C5629A88` |
| Lifecycle transcript | `7ABB1C07546B63A725FDF46FF5552269BFEDA309E84660C255AE024F9FED8D52` |
| Reserve forwarding verdict | `9BA553EECCA1F0BD516F6A920324AAC724EE2DB577514D488279445FE39FA48A` |

### Second series and witness retirement correction

The next three batches used ed325435, common input CSV `0A190C51CFDE2584A245A12774857EE5B7E36C1E3B506B83F8678E7BA9C100CB` and the same 0.7.0.0 DLL. The first two complete passes belong to this superseded script set only.

| Attempt | Seconds | Controller | Refusals | Protection | Result | Batch result SHA-256 |
|---|---:|---:|---:|---:|---|---|
| 2 | 491.201 | 14/14 | 18/18 | 19/19 | PASS 1/3 | `FF1652E1432967B1EE3F94BDAAADD9DBCBC5769A453C17B3BA36D33A569476AB` |
| 3 | 462.530 | 14/14 | 18/18 | 19/19 | PASS 2/3 | `980D5F1AE781157884F26975BD746D9B4A5CCA3382F94DE0A41EDC8038E3D7F9` |
| 4 | 445.997 | 11 passed, 12 failed, 2 unrun | 18/18 | 19/19 | FAIL, reset 0/3 | `294C87B11314D1FF1D50887E0A31192CF9EC0DA6D6549DBB59C021E4BE24CAF2` |

Attempt 4 failed at Controller-12, the normal idle fixture. The two guards confirmed the same original exit. The controller recorded provisional A. The witness journal ended with zero unmatched entries. The holder could read witness exit code zero, but the retained witness handle returned false to WaitForExit(0). It correctly classified E, retained the synthetic claim and refused reconciliation. The evidence does not establish the eventual witness signal time. No normal completion credit.

* Failed session transcript SHA-256 `5A24919B9455FAD4195BFD9793B6E7700043AEF1072FF6833C06DD26101448E5`.
* Failed terminal SHA-256 `340A7FFA14EBA1A8F5406E357FE1EFB859C970FE1E9EFD111E2D1343F4C10ABA`.

[4c0954d8](https://github.com/Lalabot77/LalaRaceAssist/commit/4c0954d8caedbdcef5381060c1341ffe4dd90c47) keeps the stronger proof. Once the Job is empty, the outside idle holder checks each retained infrastructure handle against the **remaining** time before the original common STOP +36 s collection cutoff. It requires the actual signal before that cutoff and the OS exit time on the same handle. No reset per process. This changes no payload decision, +3/+6 s emergency limit, host signal requirement or dispatch window. The outside caller must still independently verify the dedicated holder.

A controlled clock test reproduced available exit status before signal, persistent absence, positive signal within budget, declining remaining milliseconds and refusal at exact expiry. A real retained process also signalled. Targeted idle passed again with 11 samples on each side, 5.0566 and 5.0887 s. The original protected replay holder fixture retained its expected C outcome and claim. All eight assertion groups passed before starting the next series at zero.

### Three consecutive complete runs on 4c0954d8

Default combined profile, PowerShell 7.6.9, same committed checkout and input hashes. Each new invocation followed a verified pass. All times are seconds unless labelled. STOP is measured from guard origin. Exit times show the later of the two independent payload retirement checks measured from STOP, first for normal idle and then for the separate blocked idle fixture.

| Run | Total | Controller | Refusals | Protection | Primary / reserve elapsed | Normal STOP | Normal / blocked exit |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1 | 472.413 | 14/14 | 18/18 | 19/19 | 5.5447 / 5.5630 | 12.0284 | 0.5373 / 3.4799 |
| 2 | 475.863 | 14/14 | 18/18 | 19/19 | 5.1191 / 5.1144 | 10.1943 | 0.5231 / 3.5518 |
| 3 | 461.771 | 14/14 | 18/18 | 19/19 | 5.1046 / 5.5852 | 10.1692 | 0.5558 / 3.5483 |

| Run | SDK rows P / R | Producer spans P / R | Largest poll gap P / R (ms) | Controller elapsed | Atomic reads / missing / sharing | Campaign rereads | BlockedHost ceiling polls |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1 | 12 / 12 | 5.5830 / 5.5830 | 170.55 / 187.69 | 5.5845 | 108 / 0 / 0 | 0 | 2.0461, 2.0524 |
| 2 | 11 / 11 | 5.0915 / 5.0915 | 208.47 / 192.37 | 5.1338 | 109 / 0 / 0 | 0 | 2.0362, 2.0356 |
| 3 | 11 / 12 | 5.0927 / 5.6086 | 230.91 / 272.96 | 5.546 | 116 / 0 / 0 | 0 | 2.0084 |

The file figures cover the two readers of the 200-publication atomic replacement test. Rereads cover the 12 synthetic replay campaign summaries per batch. The ceiling column lists the detecting worker polls. A peer can instead observe the shared STOP. The threshold remains exactly two seconds from dispatch.

Each batch retained the 18 one-shot and 15 paired SDK scenarios, handoff tests, 817 stream splits, 19 Python regressions, wire and dispatch checks, archived poll evidence, 18 exit and 12 observation cases, 23 lifecycle cases, six file availability groups, three startup cases, disappeared and foreign-window shutdown cases, six controller-loss exercises and the original recovery variants. The eight idle assertion groups and six process sessions are additional. Existing single and pair success still require individual permissions, actual synthetic Replay and Live transitions, native and SDK acknowledgement, exactly one or two dispatches and setter invocations respectively, plus the original intermediate and final gates. All observed intermediate intervals remained within the 15–20 s target.

Each successful idle session had no recording slot, permission, CLI dispatch, setter or mode transition. The retained positive evidence includes separate worker rows and exit proofs, the independent witness, outside holder proof, timed seal and final reconciled claim. The controller-loss, peer-loss, command, simulated simulator and blocked-window sessions produced the intended protective outcomes. Only the normal case released its synthetic claim. Each process test generated a fresh isolated directory.

### Evidence fingerprints

SHA-256 for each private batch result, aggregate transcript manifest and the successful idle session. The transcript aggregate hashes sorted lines of uppercase file digest, two spaces, suite filename and LF for the 51 lane transcripts. Raw paths, PID ledgers, inventories and diagnostics stay private.

| Run | Evidence | SHA-256 |
|---|---|---|
| 1 | Batch result | `6A15CB02DA3E1EFB3A82E7F1FAB99B3A0ED44A01BFE865093F30909332B90C57` |
| 1 | 51 transcripts | `90C943D0D922A576510B0D81787EF322864C172AD7BF4930EE503BAACE9E69D5` |
| 1 | Idle timed seal | `F1CC0DC304C7049589B5D753E7C07377B9C246E6CA8C7ECE74668610BA7CEEB8` |
| 1 | Idle terminal | `E4438A032D052E8A27EB957DFF9EC9805AB77BFE56C6A7902B45A12DFCE4BE60` |
| 1 | Idle final | `F3021FCFBC3EF506428076772AA522256606C837A4633FF79E43C015C857C08E` |
| 2 | Batch result | `44EEDEF9DE4F0261359CC5DA17B0145FAF7D5C0C7C4E571162D96F980C133761` |
| 2 | 51 transcripts | `3BFCE35BAD5061838D6FE784185F7C3AC84E6571D800E046ED85325DA8C317CD` |
| 2 | Idle timed seal | `E55FEF69662D716C2DBE3B35F20EDCE7CD81533C3033710892E215BD70AB8CDD` |
| 2 | Idle terminal | `429B514E06F4552830B62502EBA857A2C3FA4A05C5D922DD477DB97E96708F61` |
| 2 | Idle final | `3565AE2D748BE864FE532B105FC6A28C537364D6068B2D6BEF2DFB08A551693B` |
| 3 | Batch result | `D1CBE35BCC54FC60902CFDCC1260B87CFB4C48D17DC27BC970CE072799D09024` |
| 3 | 51 transcripts | `2F3D655A8A5AC21819478A07DBDA2B43B75408A05C6DD32A209EC2097A1B2BC3` |
| 3 | Idle timed seal | `83F0DD058C6932E494B4B85E63A3272F60B61F24BA7E7C7498E9FBAA6624313A` |
| 3 | Idle terminal | `837B48B8F34338ED11974DA7D96D3D8026A4BAF3B0D72FF20D0190EA7104F29A` |
| 3 | Idle final | `EE5D0A08C4B3180BD556D9351E7D1EA8D61B958414A44F9F003DD7110C7DBCCD` |

## Progression to independent launches

This is a recommendation for later allocations. No scheduling, fresh-host loop, race execution, connected collection or native replay control was added.

| Stage | Smallest useful next demonstration | Evidence required before progression |
|---|---|---|
| A. Installed idle | One supervised, licensed, protected original host with the idle inhibit and separately authorised clean restart | Actual startup and witness timings, production Monitor Ready, Snapshot off, five continuous seconds per worker, zero activity, normal retirement and both reconciliations |
| B. Protected closure and recovery | Review installed normal close evidence first. Exercise any approved protective path in isolation with owner fallback | Exact window and exit attribution, no surviving process, timely independent decisions, no loss of protected data. A forced termination always stops the campaign |
| C. Single replay | One explicitly authorised recording in a fresh protected host, one CLI dispatch and one conditional SDK return | Recording and context match, native and SDK transitions, playback progression, accessible fallback, zero intervention on success, complete clean restart and sealed evidence |
| D. Complete race | Qualify one representative full duration under a separately reviewed timing policy | Complete timestamped race with bounded memory, logs, file availability, phase coverage, final Live and recovery. The present short-run deadlines do not authorise this |
| E. Multiple recordings | One recording per independent launch, sequentially, after each preceding release | Individual permission, recording digest, campaign ID, host birth, Job, witness, guards and protected baseline per recording. Seal the run and verify complete retirement, restart and reconciliation before a new authorisation can take effect |
| F. Extended unattended | Seek separate approval only after supervised endurance and recovery evidence | Stress file replacement and reads, clock gaps, resource growth, sleep and session interruption, partial writes, controller loss and retention. Stop on missing evidence. Measure reliability over representative durations |
| G. Evidence analysis | Start with a read-only analyser over sealed per-recording bundles | Verify hashes and completeness before aligning monotonic and UTC markers. Separate transport, product assertions and safety. Surface uncertain intervals, review anomalies and retain raw evidence |

Extra startup and shutdown time is acceptable. Only an independently authorised, completely reconciled class A result may be considered for progression. Any failure, assisted recovery, emergency action, contradictory identity, incomplete retirement or uncertain restoration stops the series. No automatic retry or continuation.

**Keep same-process coverage.** Only uninterrupted tests expose A’s retirement and B’s new offer within the same SDK instance, stale A requests, duplicate, premature or third starts, sealed A before B, intermediate Live timing and journal continuity, controller or peer loss at handoff, and retained controls or stale session state after a context change. Preserve the ordered pair and those refusal tests. Fresh launches suit independent recording accuracy, startup defaults, race-specific assertions, full-race history, and isolation between recordings. They cannot prove reset of in-memory state in a continuing host.

## Requirements backlog

* **Assisted connected sessions.** For owner-controlled driving, passively correlate live logs, telemetry, authorised Property Snapshot observation, dashboard screenshots and timestamped owner markers. Present test cards and instructions for controlled offline sessions and assemble post-session analysis. In competitive racing prioritise non-interference, no prompts during driving, no control inputs or configuration changes, and review after the session. Capture scope, privacy and simulator rules require explicit review before collection.
* **Native iRacing replay feasibility.** Separately investigate opening saved native replays, seeking to recorded incidents, selecting cameras, inspecting visuals and correlating native telemetry for rejoin, traffic and pit events. Keep native player capability and evidence distinct from SimHub telemetry playback. No feasibility or runtime claim here.

## Installed handoff and holds

Seek one supervised installed idle assessment plus explicit authority for the independent restoration-verification restart. Verify exclusive availability and the current owner at the laptop, licence, production candidate, Monitor Ready and fallback first. Preserve earlier backups. Take a fresh closed baseline including dashboards, profiles, both Snapshot destinations and all recording families. Keep Snapshot off. Use a dedicated external holder process pinned by its caller under the exclusive reservation through reconciliation. Require normal host closure and verified retirement before archiving and removing the temporary development components. Restore only attributable differences. If identity, log, SDK, protection or reconciliation evidence is missing, stop, retain the claim and escalate.

Windows file availability and endurance remain OPEN. Short synthetic passes cannot establish installed file sharing, long-duration reliability, actual host child topology, SDK availability at startup or timing under load. The observed shutdown overlap also warrants installed scrutiny. No replay, live driving, unattended use, source integration, production change, package release or merge is authorised. UKSIM untouched. 002IB remains unqualified. 002IB7 and 002IB8 remain pending. 002J and 003 remain on HOLD. Next independent WORKFLOW number remains 003.

## Reproduction and input hashes

Use the existing laptop branch at `4c0954d8caedbdcef5381060c1341ffe4dd90c47` with its matched scripts, SDK and test files. Build the [standalone project](LalaDevelopmentTools.csproj) with Visual Studio MSBuild using Rebuild, Release, x86 and the project’s isolated 002IB6A output and intermediate paths. Use PowerShell 7.4 or newer on Windows, Python and the retained private 002IB3 archive with the default [combined runner](Controller/Test-Combined.ps1). Use a clean checkout. Each invocation creates a new evidence directory, validates source and file hashes at both ends, and stops a failing lane. Do not resume, omit suites or rerun a failed batch to manufacture a pass.

These are SHA-256 values for laptop bytes. Each aggregate over paths uses sorted names, uppercase digest, two spaces, relative name and LF per line, UTF-8 without BOM. In the compiler reference list, prefix the four local SDK filenames with SDK/ and all other filenames with net48/. The private CSV includes absolute paths and is intentionally kept off GitHub.

| Item | SHA-256 |
|---|---|
| Candidate DLL | `DBE6F90E0F5D807F20EA532A08C7897D92753C069489F0A626BE4D3C56349F4A` |
| Project | `E7E2994B14EF9F9A3AB9865E0C6E36F73619A1F362FD307640492566DF5E7604` |
| Generated framework attributes | `AF4C24EFDD16C0CB3946E8E148FB6DF4FC9C501C71CC718738B4728808737373` |
| 115 compiler references | `CC24C6412BBD69FE6AABF8DD6F9AAD616501FFC49B1B1A15AC829FBFB810B303` |
| Committed rebuild log | `5FFCA01F98EE2CE954CB509D7779CE956AF09E1084158564522D889B424C0366` |
| Private 61-input CSV | `715B64505BF6FF15DCFB28309E146455BD1D18D031FC8C36A45752E68E23653B` |
| Relative 61-input listing below | `4FBEE61ECD3622D489E16D8FE5FFCFD33F157A2A9F575BAD1698F0FD19056442` |

### Local SDK references

```text
0FBD043DC1899CD6615424FEF7AF38881EFA928E9ADC001F0473F1BF90C8547F  SDK/GameReaderCommon.dll
F158BB2634F85509A9305B1738D034E7508C32BB81AB3E4A3FAA418823186299  SDK/SimHub.Logging.dll
AEE0CE600E5A5B59E6BAEF5F2CBA3ABD0D6A058F4609BD45BB263BB0AAD6F9A9  SDK/SimHub.Plugins.dll
1D45A6AFA38F0B10814063F2A42E6EFCE45752853667650E765844B8566B3332  SDK/log4net.dll
```

### Combined inputs

```text
DE784EBF3801700AFB5AC88DEF3E59066B2109CD34946E0313D7B0769771553A  Tools/LalaDevelopmentTools/Controller/Campaign.ps1
E53CF575346B335D2706DD169507FC749A55C818E114948BB0108A9A481BEB4E  Tools/LalaDevelopmentTools/Controller/CampaignSpace.cs.txt
F03AAA44A79583C07FA41310E4C12E2DA8B5408F2476F42C7E0AA25C44F6823B  Tools/LalaDevelopmentTools/Controller/Fixture.cs.txt
7F32437837BB88C4CD1A24E0CF7C04F9A75CFEF9709CCCEBD811887D0F8966CB  Tools/LalaDevelopmentTools/Controller/HandoffFixture.cs.txt
E45AB0B83D7D40A709FF4AF6302F01F08C4B370C5FDDF7AD274C20B8EE7A1F60  Tools/LalaDevelopmentTools/Controller/IdleFixture.cs.txt
236B255270073188AEB61BB4F1E6F3D1850B4143080CD0A3F771C1AEF0CB5DC1  Tools/LalaDevelopmentTools/Controller/IdleProfile.ps1
50A545F7096E94B545531A021AB000EDFC1B23F5B23AC2158E43B9AE449A0A23  Tools/LalaDevelopmentTools/Controller/Invoke-Campaign.ps1
0155471D23B250A1B9910E9055AD2DE4B882CAC94E6E1810743B59FE904DA5AE  Tools/LalaDevelopmentTools/Controller/Lifecycle.ps1
AC6BF116FE80B89853907A9945DFA67B0E17DA4941CAE466319EE4CB5AE4694E  Tools/LalaDevelopmentTools/Controller/LifecycleFixture.cs.txt
BCCE6464115CC04D0564D5E8E662C4CBEC03489892291E67A1C2103DFEB06A5C  Tools/LalaDevelopmentTools/Controller/ProtectedSession.ps1
35F11084DABEEB65A0348328B0FE7C3075C753CB42A01FBD173FEDD6698CC65D  Tools/LalaDevelopmentTools/Controller/Start-Observation.ps1
240794C0605BBBE2E452C0C497C0C54792D386754F3F6B3B5F8E979517797F20  Tools/LalaDevelopmentTools/Controller/Test-Campaign.ps1
8679E8969BCE32DA21B5C01C658748B40438D92923930FABBBDD61CEAD66D5AA  Tools/LalaDevelopmentTools/Controller/Test-Combined.ps1
19083D22497FB803BA39DE20C94E501D064B83A878D347E73D76ADC4340382DA  Tools/LalaDevelopmentTools/Controller/Test-Concurrent.ps1
3E556078F2F43DAA6DD37F4DB84CDB83D160913BB76B8A3EB272F2C37C71A4DF  Tools/LalaDevelopmentTools/Controller/Test-Dispatch.ps1
AAB824DF1DBD386C8F2D4AA6CEB707B4A5F3C518407E500B1502358CC3A129F3  Tools/LalaDevelopmentTools/Controller/Test-Exit.ps1
0A10459813042227540AE8893211A5E40D5318D7129B6F3F4A5A4541B2AD4201  Tools/LalaDevelopmentTools/Controller/Test-ForwardWorkers.ps1
4BF78C971251FF8B6D9786EC31EA37FC30E13C4ED21EE3D36ED10D11CFA0EF63  Tools/LalaDevelopmentTools/Controller/Test-Host.ps1
9841275552F83E9E27F3657ABD67802768D6192B500B6EE67028E4E0E85D6956  Tools/LalaDevelopmentTools/Controller/Test-Idle.ps1
F2E7A94EDFF1D368837E779F57C83B8B31656751281A3354AEC3D3084974A92B  Tools/LalaDevelopmentTools/Controller/Test-IdleProfile.ps1
9DB84E03BB7EDDDE74B382D015A1557BCE392C7B544CE3F0213E063F88ADE673  Tools/LalaDevelopmentTools/Controller/Test-IdleSession.ps1
36ECDB88F25C2155871600AEAEA572A73BD5D302C18BC33A3607494FF9BF4336  Tools/LalaDevelopmentTools/Controller/Test-Lifecycle.ps1
4DF9BFEE53919381F27955474C0763F0B7DF88BF43BE2AB9566AEE214BFF6D94  Tools/LalaDevelopmentTools/Controller/Test-Observation.ps1
20AABF931192738F593CAA09E30D9FC64C929EDA1D59E902AA5BF66241A902CE  Tools/LalaDevelopmentTools/Controller/Test-PollTrace.ps1
08A8DAA4E90AB1F71AD5D70E3EAA71B14345AD83C25CF05D7C591BDA32DEAB29  Tools/LalaDevelopmentTools/Controller/Test-Recovery.ps1
7AC41F95F4A0E439F3F5CFD8A918E8FBA03B1C5D7EB21352BA4A4C1A1190F4B6  Tools/LalaDevelopmentTools/Controller/Test-Refusal.ps1
BA7F0BD42DE22DC7FFB4F49BDF187AC7B01C04E97C599341BAFA411302A95891  Tools/LalaDevelopmentTools/Controller/Test-Reliability.ps1
14C932A6CE3951C0D519E94B03860A62D58C2A7F6D3E41DBF3B3DAEA07AFB114  Tools/LalaDevelopmentTools/Controller/Test-Session.ps1
0CCA404DA3ABA120A13B8928F9A7E045D71AE9D55A9D39A70800C62725EBC30A  Tools/LalaDevelopmentTools/Controller/Test-Startup.ps1
726603E75D972654FDD4D13823CFE1C1E411B7F49B35F9CFC216CDEB126B239A  Tools/LalaDevelopmentTools/Controller/Test-Wire.ps1
4E8356C973F62C49F9FAA4146E6CA3753D7D901216485B3D9E32D27215E5CB77  Tools/LalaDevelopmentTools/Controller/Test-Witness.ps1
74D6347A06D14E74AB1A49B59226811D4C04CB8166ABCB4F939D2D0E5E2306D4  Tools/LalaDevelopmentTools/Controller/Test-Workers.ps1
6F09A8A9C8025CE8BB4E0B199039BD170E3FB5D85789D92FA831CAA95F612A5F  Tools/LalaDevelopmentTools/Controller/Watch-Forwarding.ps1
865A4F828573A29F651DE80B7E62DEB8CE97CBEA91A2289F5BB1DB124BB76191  Tools/LalaDevelopmentTools/Controller/WindowsExchange.cs.txt
FCC28CA2C2B5CD927A21D019CE686BC4AB0A646B3B4230BB8294331B8494E44C  Tools/LalaDevelopmentTools/Controller/WitnessIdentity.ps1
ABCB79B792AC53A18B74212ACC57489F0E23AC1F9B9D8B0ED585201F183F73DE  Tools/LalaDevelopmentTools/Controller/idle.json
256B9E968E6B2A39A1EEFED78598945F990BD06BCAB30789CD0B76514D7D9FAD  Tools/LalaDevelopmentTools/Controller/pair.json
70870F6FFEFF682903EC6BC59CDC1AE7587980B37069AF44814D2C4403117E33  Tools/LalaDevelopmentTools/Controller/single.json
79599296E4626A0CB2F6040B790195C8305D54E608069009CA3592D0F8D2E41C  Tools/LalaDevelopmentTools/Forwarding.ps1
A05FFB7298DFF17EBD6EA380035BBC53D9CE8D392028C4EF03805AC9D2C36962  Tools/LalaDevelopmentTools/IdlePublisher.cs
8236FFFCA44D124B0A811B17F057C50F1046BEBDCF4D791A001AFD3CCF0E1970  Tools/LalaDevelopmentTools/LalaDevelopmentTools.cs
A9EF5535AEECEE4B2750E7AA657063C07034012AF6C5F514888B05BE89EC550D  Tools/LalaDevelopmentTools/LegacyFixture.cs.txt
94A6F51133461DD4D03AC4A072FBA96FD44D66C5C4D232A3DB13D12D46C8464B  Tools/LalaDevelopmentTools/LiveTrial.cs
9F8434D930F0E6C3BEEE7C1732B657CFCFED4928E58FFCA62AA1FEABAE8AEEE1  Tools/LalaDevelopmentTools/Observation.cs
A6604B2BB34A52A4754FCC687E2D6E951F25AC70C2596EED8ADD932F47D63090  Tools/LalaDevelopmentTools/PairGuard.ps1
404D17CFFBE897D20C8B02AEB80678C3C546DBECC1F5BFA7CCD8BE5A8569AB7F  Tools/LalaDevelopmentTools/PairState.ps1
3E62821D5A7909D67AA41891156E640F40ADB27D69BB74B3785E8FD094661E98  Tools/LalaDevelopmentTools/Test-Offline.ps1
FC69676ECAF51ED7FA4FD741A68C47F4FB1A7872BD1C5F5A39D6874D486F83AC  Tools/LalaDevelopmentTools/Test-PairGuard.ps1
E4D86D88FAA062FC44963AA34B837ECA358B46616CBDF86A1EC296911E45C049  Tools/LalaDevelopmentTools/TransportProbe.cs
EF7657D3F9FCF998C6B6EE936FC8F6DBD8F2439069EC7057CC062E25DDDD9F89  Tools/LalaDevelopmentTools/TrialExchange.cs
DBE6F90E0F5D807F20EA532A08C7897D92753C069489F0A626BE4D3C56349F4A  Tools/LalaDevelopmentTools/bin/002IB6A/Release/LalaDevelopmentTools.dll
298587A9E0708E115D211BDC1C489B497ECF1D5182BE664E8A4C09A7CA21A8E8  Tools/Snapshot/Campaign.ps1
7E3D566EAE762C5EA427B9A04BCAC3E93FDBF58DBAEB515D05CAAACEF88C0117  Tools/Snapshot/Probe.cs
A76C60E0BB7EF4B47A0543E4421AD30B511165B3851C8B4F1E3C759FFCDA83C7  Tools/Snapshot/Protect.ps1
3FAA2A4DFFAEFFA068021BE965C58FF2ADBA4F70D08AD7BA983A0A34D624FD62  Tools/Snapshot/ReplayGuard.ps1
7C509A1723180157AF1D3D0321622B30E91DA5D462D79125945319DCFAD7EB6C  Tools/Snapshot/Run.ps1
D24D2A00AF23E463964932FA7B6E73D94A9EB7E14693658B59CF7EA5DC3BB63A  Tools/Snapshot/Test-Campaign.ps1
63142F71C165D4299D36A6B99E8A7599EA7FCDD6EF2CAFAB24E17A0E89F89AC0  Tools/Snapshot/Wait-Transition.ps1
3B6E48D3D979310DB68F0CA4B039F44818FA732C51640CF322AB6C34F1C4E521  Tools/Snapshot/campaign.py
10A1FBCDD4A93669ADFA4B5440AD87CD6EEE03EAAD21D6174EF3CB857DFEC305  Tools/Snapshot/first_pass.py
964E7A7001C1E4FDCE217304B871483D828E9150E146EE63F955923D0EFF3E80  Tools/Snapshot/test_campaign.py
```
