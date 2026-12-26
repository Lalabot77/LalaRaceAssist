# WORKFLOW 002IB4 — Identity-Bound CLI Forwarding Protection

**Laptop · offline only · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · no runtime allocation**

The [002IB3 observation](Observation_002IB3.md#supervised-spielberg-observation) at `0fbcb319`, accepted evidence `f4d7060f`, showed that both workers rejected the exact authorised child. The new exception applies to one independently identified process instance for one dispatch. Unresolved identity still expires at one second. The [earlier pair identities](Investigation_002IB2.md) remain unknown.

## Implementation

* [Campaign.ps1](Controller/Campaign.ps1) preserves the original start intent, final checks and pre-call dispatch reference. Immediately after Process.Start returns the controller writes a create-only, atomically renamed `guards/launch-1.json` (or `launch-2.json` for the second ordinal) before LauncherCreated and Dispatch. It records the intent SHA-256, campaign, ordinal, request, gate and tick, profile, controller/host/child PID and UTC birth, installation path, pinned image hash, session, exact arguments and dispatch UTC and Stopwatch ticks. Failure consumes the attempt. Neither the later exit file nor the journal is used for positive admission. The guard directory is covered by the timed evidence digest on success and retained on failure.
* [PairGuard.ps1](PairGuard.ps1) keeps the two original controlled workers, their original host binding, window, log offset, pulse and peer checks, independent native readers and polling schedule. Each has a private [PowerShell query](Forwarding.ps1) warmed against its own process before readiness. Each pins the first candidate handle and PID/birth, records the initial poll clock and checks local process image path, session and absence of a main window. A new query for the observed slot runs asynchronously. There is no shared identity authority, extra service or dependency on a common diagnostic verdict.
* Each worker verifies the unique slot, exact start intent against request bytes and digest, campaign directory and claim, controller, host, gate A or B, profile, ordinal, recording, reader and dispatch interval. Both independently resolve the Windows process, compare CIM creation at microsecond precision against exact Process birth, check direct parent PID and lifetime, session, exact command line, canonical pinned executable path and on-disk SHA-256. A claim from the controller alone cannot grant extra time. An absent or failed probe cannot promote the candidate.
* The original host check still runs every controlled iteration. Controller exit, missed pulse, peer loss, abort, host replacement, simulator presence and native faults retain protective normal closure. No force termination, retry, automatic rearm or second dispatch on failure. The 002IA1 exit semantics, 002IB1 Replay transition and production DLL are unchanged. Neither witness data nor receipt admission grants transport credit.

## Decision rules

|Observation|Independent worker action|
|---|---|
|No extra before dispatch|Continue existing protection.|
|Multiple extras, settlement, wrong phase, absent slot/intent, different PID/birth, contradictory OS proof, wrong session, path, arguments, host-like window, mismatching or changed receipt|Reject on detection. No delay to complete the one-second interval.|
|One candidate during publication|Preserve the original first-positive clock. Pending while evidence arrives. Never block the loop on CIM or image hashing. At **≥1 s** without previous positive verification reject, including when proof first arrives on that poll.|
|Verified child|Require the same instance and unchanged records. Reject at **≥2 s from dispatch**, even if the receipt arrived late. The controller also checks this limit while waiting for exit.|
|First empty census after sighting|Require the pinned process to have exited. Retire that instance permanently. Reject a late exit or unmeasurable exit across the applicable deadline. Reject a replacement or reappearance in the same slot. A new slot requires its own intent, permission, receipt and gate.|

The one-second clock is monotonic and starts at the existing pre-enumeration sample. The two-second clock is monotonic from the original dispatch. A valid OS exit time can establish an earlier exit between polls. Zero FILETIME (1601), pre-birth, future and inaccessible exit timestamps are unavailable. Observation ticks remain separate. As with the other sampled limits, the next poll can observe a crossing after the exact boundary. Neither clock restarts on verification. Unrelated processes too short for any sample remain outside the census.

Worker .polls rows retain enumeration and decision ticks, original identity, extra keys, first clock, elapsed ticks, phase and exact decision. Appended fields are OS proof state, first verification tick, bound dispatch tick and valid observed exit UTC ticks when available. Calculate unresolved duration from first clock to verification or rejection. Use the private [002IB3 witness](Controller/Watch-Forwarding.ps1) for independent start/exit evidence. Preserve worker results, normal closure attempts, native receipts, SDK history and failure records. An absent or invalid measurement cannot support a lifetime claim.

## Offline comparison

[Test-PollTrace](Controller/Test-PollTrace.ps1) checks the normalized nine-poll series and accepts an optional private `-Archive`. Both modes passed. All four private 002IB3 manifests were rechecked (39 timed, eight exchange, three witness and 44 final files) with seven partial references and the OS identity join. The archived replay uses the original clocks, dispatch, birth, controller, command, image and intent. Receipt publication and verification by poll three are modeled because the new receipt and CIM timestamp field did not exist in 002IB3.

|Worker|Old predicate at poll nine|Corrected sequence given timely receipt and OS match|
|---|---|---|
|Primary|Rejected at 1.0925948 s of consecutive presence|Two pending, seven verified. Still admitted at dispatch +1.1274704 s.|
|Reserve|Rejected at 1.0923647 s|Two pending, seven verified. Still admitted at dispatch +1.1273260 s.|

Tests covered first proof one tick before, exactly at and one tick beyond one second. Only proof before expiry qualified. The verified child passed one tick before the two-second dispatch ceiling and failed at equality and beyond. Mutations covered each receipt binding, stale campaign and request, wrong birth, PID reuse, replacement, parent, path, hash, session, arguments, missing proof, settlement, multiple extras, retirement and invalid exit stamps.

### Isolated Windows exercise

[Test-ForwardWorkers](Controller/Test-ForwardWorkers.ps1) compiles a uniquely named sleeping executable in a temporary folder. It replaces the installation, image pin, process name and host/window boundary **only in that folder**. The two worker processes enumerate real children independently and run the actual identity, timing, pulse and close logic. No SimHub process, telemetry or production binary is used.

|Case|Observed outcome|
|---|---|
|Exact|Verified at dispatch +352 / +389 ms, remained verified beyond one second and retired on exit.|
|Late|Receipt deliberately held 550 ms. Both verified by +777 ms, retaining the original first poll.|
|Wrong|Both rejected contradictory OS command lines.|
|Missing|Both rejected unresolved identity at the first expired sample.|
|Long|Both verified and then rejected at the first expired dispatch sample.|
|Multiple|Both rejected immediately.|
|Controller|Both detected the exiting controller during verified forwarding and completed normal closure of the host double.|
|Peer|One synthetic worker departed. The survivor detected peer loss during verified forwarding and closed the host double.|

First positive decision work in the exact case fell from roughly 177 ms during development to 58–61 ms after moving intent validation into the independent query. Subsequent verified checks were normally a few milliseconds. First use and scheduling still have a cost. The two late-publication workers spent up to 81 ms on a positive decision. Polling, disk, antivirus, CIM and scheduling latency on a real run remain unqualified.

### Bound and future authority

Recommend retaining **two seconds from dispatch for the verified launcher only** for one supervised single. The observed OS lifetime was 1.2621568 s. With 24.5242 ms of pre-creation delay, the launcher exited at dispatch +1.286681 s, about 713 ms below the proposed limit. Host closure had already begun. The earlier +1.008, +1.836 and +1.773 s controller observations were collection times. None establishes uninterrupted lifetime. The new bound covers the captured sequence and stays inside the required pre-dispatch margin. It never adds time to the gate +15 s or first evidence +3 s acknowledgement requirements.

A future qualification needs fresh Command Centre authority, exclusive laptop access, current owner supervision, fresh protection, licensed original G, Snapshot OFF, two healthy workers and the independent witness active before arming. Follow the [single handoff](Controller/README.md) and [witness procedure](Observation_002IB3.md#boundaries-and-use). Require one Spielberg dispatch, both independent identity decisions, valid launcher lifecycle, native and SDK recording and advancing proof at recorded 1×, one conditional SDK Live, independent transport confirmation, five-second settlement, normal closure, protected recovery and independent original-only restart. Retain fallback and every existing deadline including 90 s single, 120 s pair, Live before Replay +25 s or gate +40 s whichever is earlier and intermediate cap 35 s. Any failure stops progress. No automatic repeat.

No runtime requested from the laptop by these tests. No installation, production or dashboard changes, Snapshot migration or merge. Paired runtime on HOLD. 002IB unqualified. 002J and 003 on HOLD. Next independent number 003.

## Offline verification and candidate

**OWNER REVIEW · Laptop · 2026-12-26.** Tested source [`3804de5e377e34695623a1c9f05c2e346d3baaf6`](https://github.com/Lalabot77/LalaRaceAssist/commit/3804de5e377e34695623a1c9f05c2e346d3baaf6) on `codex/881-workflow-002h-laptop`. Parent `f4d7060f02d57fd2c736397a737e4fe88fe9fa16` retains the 002IB3 investigation, the 002IB1 correction and accepted 002IA1 evidence. This verification record changes documentation only.

1. **Compilation PASS.** Visual Studio MSBuild 18.12.3 rebuilt the existing Development Tools Release project for .NET Framework 4.8, C# 7.3. Zero warnings and errors. The v0.6.1.0 DLL matches the prior SHA-256. No compiled component changed.
2. **Automated logic PASS in separate fixtures.** Both poll trace modes, synthetic single and pair, one-shot logic, dispatch, entry transitions, shutdown, loss, evidence and recovery cases passed as detailed below. Combined runs also exposed Windows file-access failures. Preserve those failures in the reliability assessment.
3. **Static and integration checks PASS within offline scope.** PowerShell parse and checkout hashes, scoped diff and whitespace checks, local documentation links, both wire profiles, private evidence checks and real isolated Windows child enumeration. The worker, observer and controller exercises use distinct fixtures. No single offline run reproduces the complete installed environment.
4. **Manual SimHub runtime NOT PERFORMED.** No reservation, installation, SimHub launch or actual replay dispatch. No runtime acceptance for this correction or the pair. Property Snapshot list reviewed: no, because no SimHub property or export changed.

### Regression evidence

* Guard parser and timing checks covered split and invalid native events, stale or duplicate phases, original host change, peer loss, start, Live, intermediate, final settlement and absolute cutoffs, reserve fallback and blocked normal shutdown. The first empty sample after either identity cutoff required an OS exit strictly before that cutoff. Equal, later or absent timestamps stopped progress. A retired slot refused reuse.
* The dispatch fixture rejected missing playback after exit codes 0, −1 and 7, preserved late native evidence and the original failure, and accepted valid delayed confirmation within the unchanged limits. The independent process witness exercised five children, including overlapping lifetimes, parent loss and a short child of about 106 ms whose detailed CIM metadata was unavailable. Missing metadata gives no worker identity credit.
* Both workers verified the real sleeping child in the exact and delayed exercises above. The fixture requests an abort after observing retirement. In the exact case one worker saw the abort and the other saw the host double exit first. Both reported exit. This checks normal close handling without asserting delivery. A development-only peer simulation originally collided with its own result file. The disposable adapter now allows that peer to leave without writing a competing result.
* The SDK logic suite passed 18 one-shot and 15 paired-request scenarios. The standard synthetic single saw Replay at +18 ms and delivery confirmation at +919 ms with exit 0. The delayed single saw Replay at +1,026 ms and confirmation at +2,141 ms with exit −1. Each used one start, one conditional setter, native and SDK confirmation, normal closure and End. The first single also covered 17 refusal cases, two export collisions, queue saturation, stale and out-of-order input, blocked reads and evidence alteration.
* Both independent guards detected unexpected controller exit in six loss fixtures (three initial, intermediate Live, second Replay and incomplete transition). The separate forwarding exercise also tested controller death while the verified child was present. The default [Test-Campaign](Controller/Test-Campaign.ps1) still includes the six loss cases. Use `-SkipLoss -KeepEvidence` and `-LossOnly` together as separate test invocations to reproduce the split coverage.
* The synthetic delayed-context pair used two distinct permissions, dispatches and setters, with intermediate Live of 16.909 s. SDK sequence progression was 12 → 13 → 14 and 66 → 67 → 68. Archived A and B receipts both bound to their own intents. A presented for B failed. Stale evidence, duplicate or third starts, missing intermediate evidence, expiry and altered second evidence were rejected. Consumed, Wrong, Missing and Setter fault cases preserved the first result. NoStatus, NoFrame and NoMetadata stopped without advancement or a setter. This preserves the 002IB1 transition in the fixture.
* Both protected recovery fixtures passed, including the 13 invalid or duplicate keys, interrupted evidence, independent restart record and preservation of a failed playback verdict after recovery. The independent restart here is simulated.

### Reliability exceptions and scope of review

**Windows file-access contention remains OPEN.** Separate synthetic runs stopped on denied heartbeat file moves at worker startup (including delayed publication and controller-loss fixtures), during a single and during a pair after the first result was sealed. A different intermediate loss exercise stopped on the existing clock-change check. Neither a clean combined run nor long-duration reliability is claimed. The successful cases above used fresh isolated test directories. No heartbeat, clock, retry or contention policy was changed. Preserve the private successful and failed evidence separately.

Request fresh Command Centre authority for **one supervised single** using the existing Spielberg profile and independent process witness. Require both verified identities, actual lifecycle evidence and full automatic playback and return, including protected recovery. A protective stop is a failed qualification. Retain the existing conversation, worktrees, both branches, draft PR #1021 and private archives. No paired allocation or merge requested.

### SHA-256 of the laptop checkout

Hashes below cover the Windows files as tested, including line endings. The DLL is a local build output. The executable candidate is pinned by the source commit above.

|Relative to this folder|SHA-256|
|---|---|
|`Forwarding.ps1`|`B70A64F3EE31C71C61EAC44E60F7068EC020FC24D35EAB0498F09551B3572333`|
|`PairGuard.ps1`|`73CB0A1A565B5401AA01FE7D0A1B5AF27A0FFE92428CE758D1DE0A8264B80506`|
|`Controller/Campaign.ps1`|`56BA3D510FEA912B0279FA429CAC6002CB476B1FAC12AD0064DB4D9436FDDDD5`|
|`Controller/Watch-Forwarding.ps1`|`10E953A4FB4EE2C4D326294A1353316C1A8454CDF86800AEDF626868C0B02634`|
|`Controller/Test-Campaign.ps1`|`77C5DF61C58A7FF53B0CF7541E1BCF8B676319CD37A2A1F407AA55D85FD2C676`|
|`Controller/Test-Workers.ps1`|`8D5F81AB4C86394FFA47F2579713646E48A11D2AEA7DB431C456E42440C26F04`|
|`Controller/Test-Host.ps1`|`4BF78C971251FF8B6D9786EC31EA37FC30E13C4ED21EE3D36ED10D11CFA0EF63`|
|`Controller/Test-ForwardWorkers.ps1`|`4B0F3378EBB1EE8C8036CF5AD06C637D890A25330C0EA051D3A74995315E768E`|
|`Controller/Test-PollTrace.ps1`|`4AF7C799E55C505143DA9C5AE10FC59FA783D34B9686F41E8CB5FEDCCF2233CD`|
|`Controller/Test-Recovery.ps1`|`D385CF6CD5EC504CD2409DE5196D31FA2DBB0FD1BA9F966764FEF9B206F922B2`|
|`PairState.ps1`|`B62D482EE975181DC222FD85458949FF3575BDD5E70AD92691B0E0B11DB5931F`|
|`Controller/Start-Observation.ps1`|`35F11084DABEEB65A0348328B0FE7C3075C753CB42A01FBD173FEDD6698CC65D`|
|`Controller/Invoke-Campaign.ps1`|`254031F16A2D003F72C8C425165D61A21B21A50B244DBEA2C9824949D66C8839`|
|`bin/002IB1/Release/LalaDevelopmentTools.dll`|`0190F7B31C72DB37B465F797E290867FC8B34E1CFF082C4C6A26CEE25A5DBFD3`|
