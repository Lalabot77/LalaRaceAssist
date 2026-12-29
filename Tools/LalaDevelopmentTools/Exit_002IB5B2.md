# WORKFLOW 002IB5B2 — Process Exit Verification Correction

[002IB5B3 follow-up](Availability_002IB5B3.md) · the initial and paired idle reader now handles a temporarily missing name within the original cutoffs. Targeted checks passed. A separate witness identity failure reset combined qualification to 0/3. The evidence below records the earlier revision.

**Laptop · existing WORKFLOW 002IB5B1 · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · offline only**

**Process exit verification PASS within the isolated fixtures. Combined qualification FAIL, 0/3.** The final revision passed all protection and refusal checks. An initial idle advertisement was missing on a controller read before permission or dispatch. Idle SimHub qualification remains blocked.

## Evidence and reproduction

The accepted [002IB5B1 report](Exchange_002IB5B1.md#guard-failures-during-process-exit) at `c807ea72004a13525893fc6dc367f4e8b59a1105` records the two failures. The previous 3,857-file private manifest verified again. Both workers had matched the same image, launch receipt, PID and creation time before the final positive sample. Times below are milliseconds from each dispatch.

|Fixture|Lifetime|Worker reporting uncertainty|Last positive census|OS exit|Identity unavailable|Peer accepted exit|
|---|---:|---|---:|---:|---:|---:|
|Short|932.957|Primary|940.410–947.332|947.169|963.356|989.175|
|Late|1,418.298|Reserve|1437.022–1441.147|1446.083|1452.548|1478.826|

At that revision a new isolated Windows sleeper reproduced the race. A retained handle was acquired while the child was alive. A separate census observed that same PID. The child exited naturally after 445.9052 ms. The census object still supplied the original birth, but the image query threw `System.InvalidOperationException` at [the previous line 15](https://github.com/Lalabot77/LalaRaceAssist/blob/c807ea72004a13525893fc6dc367f4e8b59a1105/Tools/LalaDevelopmentTools/Forwarding.ps1#L15). The previous empty-census path accepted the pinned exit. The positive path discarded the exception and refused identity. There was also a second window after successful inspection in which an exited pin returned `replacement`.

The mechanism is confirmed. The two historical exception sites remain probable. The clocks mix OS UTC with paired monotonic samples and do not establish instruction ordering at sub-millisecond resolution.

## Worker decision

Each [guard](PairGuard.ps1) keeps its own [forwarding state](Forwarding.ps1). The process retained at first inspection and its exact safe handle stay bound to the birth and ordinal. The other worker never supplies an admission or retirement verdict.

1. Keep existing phase, extra count, PID, birth, session, kernel image, window, job, independent OS proof and immutable receipt checks for running processes. An observed contradiction still rejects immediately.
2. An empty sample for an active slot requires the pin. A stale positive can enter the same [exit check](https://github.com/Lalabot77/LalaRaceAssist/blob/644daf3067abc769f918f46b482d9b48f8d8265a/Tools/LalaDevelopmentTools/Forwarding.ps1#L182) only for an already verified matching instance when the image call throws the reproduced invalid-operation exception or inspection succeeds and the pin has exited. A new, ambiguous or mismatching image earns no such exception.
3. Require the original open handle, matching PID and birth, a nonblocking signalled wait and a valid OS exit after birth and no later than current UTC. Require exit strictly before dispatch +2 s if verified, or first observation +1 s for a pending instance disappearing from the census. A pending exit never grants verification or an additional second. The corrected path refuses missing or invalid times even before a cutoff. No replacement clock, observation-time fallback, grace period or retry.
4. Recheck the bound receipt and intent records. Repeat enumeration after the signal. Reject any surviving extra, including another process with the same PID. For a protected host require the exact living original in its job and a matching launcher job with one cumulative birth, no active process and no remaining members. Only then mark that slot retired. The older file-backed host fixture has no actual original host process.
5. Keep campaign closure separate. The [lifecycle worker](Controller/Lifecycle.ps1) requires its own signalled process and matching PID and birth for every consumed branch. A process too fast for a worker to pin now leaves safety unresolved even if job accounting later shows zero active members. This stricter outcome can retain a claim for a very short process. The [controller](Controller/Campaign.ps1) and [outside holder](Controller/ProtectedSession.ps1) check each role's exit records against the job counts and birth records. A missing worker, missing signal or contradictory record prevents release. Root inventory, descendant accounting, simulator interlock, dispatch drain, claim and recovery requirements still apply.

### Adjacent paths and diagnostic limits

The controller polls its own launcher and checks extra PID and birth against the original dispatch. Its status observation cannot replace worker exit proof. The witness records process exits independently. Neither has the same stale image decision. The initial asynchronous OS probe cannot promote a missing proof. The recovery path rechecks live identity before action and separately establishes final retirement. No image, window, command, PID lookup or peer verdict grants new termination rights. Missing independent signals were the adjacent terminal gap addressed here.

The guard buffers at most three forwarding decisions in memory, covering two exits and one refusal. Each private `<worker>.forward.json` is published once after closure handling, capped at 32 KiB. It records the campaign, worker, request and ordinal when available, census and retained identities, phase, proof, verification and deadline ticks, signal, image and fresh census outcomes, OS exit, decision and final closure status. Image errors and subsequent failures retain type, HRESULT, bounded message and script stack fields. Diagnostic overflow or export failure prevents a clean result. No diagnostic file operation runs inside the decision loop. Ordinary poll and recovery records continue separately.

## Verification

**Compilation and identity.** Implementation `f3303bd5f70b3e89d3868ba390431517a928ddbf` changes only PowerShell. Development Tools **0.6.2.0** is the unchanged Visual Studio MSBuild Release x86 binary verified in [002IB5B1](Exchange_002IB5B1.md#verification), .NET Framework 4.8 and C# 7.3. SHA-256 `56C68C00E34FE0CEBFCE994875A45150A638975BB1EAA9DA87DAC74A3A506637`. No production or development assembly rebuild required. Offline fixtures compile their own disposable doubles.

**Targeted automated logic.** The [exit fixture](Controller/Test-Exit.ps1) passed the original 17 checks and the publication check added in the final revision. It seeds the prior verification and uses separate real process objects for the census and retained pin. The child exits on a marker before inspection, inside inspection just before image acquisition, or directly after the image call. This controls the inspection order without claiming a precise interruption inside a Windows system call. A live image fault is injected separately. Tests cover empty census, missing and wrong pins, unverified process, changed receipt, contradictory birth simulating PID reuse, real additional survivors, missing independent evidence and the live path. Boundary tests place the deadline one 100 ns tick after, at and before the measured exit. [Poll tests](Controller/Test-PollTrace.ps1) also exercise both limits and missing, pre-birth, zero and future timestamps.

[Short](Controller/Test-Lifecycle.ps1) and [Late](Controller/Test-ForwardWorkers.ps1) independently passed before and after tightening the test assertions. The final targeted child lifetimes were 881.2835 and 1,399.8990 ms. Both workers separately recorded the same birth and OS exit, a signalled handle and zero fresh extras. Short kept the original host, checked the job and closed as A. Late used the delayed publication and normal host-double close after intentional abort. The separate outside-holder Session case returned C with its claim retained. These isolated results do not count toward the combined sequence.

### First sequence · guard correction

The [default combined profile](Controller/Test-Combined.ps1) ran on `5e7d0cd4ce7e4080826135b9eb273f09cca4777c` with the same archived 002IB3 input as the previous qualification. It includes the 17 exit checks. Each invocation has three concurrent groups. An unexpected failure stops that group and the others already running finish independently. All 50 inputs matched within each batch. No failed invocation was retried.

|Run|Duration (s)|Controller|Protection|Refusals|Result|Consecutive|
|---|---:|---:|---:|---:|---|---:|
|1|323.853|11/11|14/14|15/15|PASS|1|
|2|327.796|11/11|14/14|15/15|PASS|2|
|3|245.488|11/11|12/14|15/15|FAIL · 38 passed, 1 failed, 1 unreached|0|

Run 1 captured the **actual stale positive twice** without injected timing. The Short primary caught the image exception and the reserve observed an empty census. Both independently established the 951.6013 ms lifetime. The Late reserve caught the exception and the primary saw an empty census. Both established 1,433.9104 ms. In each case the fault was `System.InvalidOperationException`, both workers had independent signals, and no extra remained. Run 2 used the empty-census path for both workers at 898.0330 and 1,397.3961 ms. These new records demonstrate both paths. The precise historical throws remain unknown.

**Run 3 failed at independent observation.** In [the earlier witness](https://github.com/Lalabot77/LalaRaceAssist/blob/5e7d0cd4ce7e4080826135b9eb273f09cca4777c/Tools/LalaDevelopmentTools/Controller/Watch-Forwarding.ps1#L192-L198), a positive `HasExited` sample permanently closed the record. The 1,700 ms sleeper had matching job creation and exit, birth, parent, image, arguments and status 23. The witness recorded a null exit time **0.5855 ms before** the fixture's OS exit time. The job exit notification arrived 0.4997 ms after that exit. The independently timed lifetime was 1,784.6554 ms. The controller's exit timestamp was also missing. Job accounting ended at zero unmatched. This explains the failed join. The internal timestamp rejection or exception was not recorded. The lifecycle check was unreached and received no credit. All failed evidence is retained.

**Adjacent process exit correction.** Only [the witness](Controller/Watch-Forwarding.ps1) and [its test](Controller/Test-Observation.ps1) changed after that finding. The witness now samples a zero-time wait on the already retained process handle within its existing loop. It records the signal observation in UTC and monotonic ticks separately from the OS exit time. No substituted timestamps, new delays, extensions, dispatch rights or change to guard admission. The test now also requires one exit per child and OS exit no later than signal observation. The targeted five-child test passed, including a 46.5714 ms child and a child that outlived the controller. Both the failure and subsequent source change reset the count. The corrected candidate began a new qualification from zero.

First-sequence private result SHA-256 values in invocation order

1. `2A09FE834D67E79D8239416F89262EAA125F8A200BE1EAF14B749554C0ADD8FF`
2. `7B099E44A26C84A97AE7E4A6A6DDB5EDB19A116A6BC152C991EB4AFB1F88E56B`
3. `341B5508695CB2BB70FA3F80557A5CAEA0AFDB45FF3FAA9B0B0313D9D1703FF7`

Private manifest including the initial targeting and failed sequence, 11,746 verified files, SHA-256 `99E915271ABDBB88AE7AD36A460B1E02F3F45CC72724E2F549FCE717DA47B868`.

### Second sequence · signalled witness

At `d6c754dc8a74a7b872a1fb9cfa6589fdd7658b81`, run 1 took 337.665 s. Controller 11/11, refusals 15/15, protection 13/14. **39 passed, 1 failed, 0 unreached.** Clean count 0/3. The new witness check passed, including separate times for all five children and the controller. Short and Late passed at 904.0481 and 1,425.4878 ms. Both guard pairs agreed. The lifecycle suite passed 22/23. No second or third run on that revision.

**STOP during dispatch.** The Race case deliberately stops inside an outstanding dispatch and holds the gate for 700 ms. The reserve reported `additional member 1` before any positive forwarding sample. The primary returned C, the reserve returned E with the unresolved claim retained. Both recorded matching original and child signals, matching exits, zero active members and drained dispatch. The primary requested controlled fixture termination at STOP +3.081 s. Independent retirement failed because the reserve verdict was unresolved. The result SHA-256 is `EC2C1B66155EBC664FE61343404775EA8C331B69B36F4DBA1980B52B1D880767`. The private manifest including the targeted witness check covers 4,088 verified files, SHA-256 `DCF2BFA0CDFAD8A8073D90ADB5225E29731BD20CF44F0EF82C9AE64CE0F5397D`.

**Publication ordering.** [CampaignSpace](Controller/CampaignSpace.cs.txt#L172-L182) creates the child inside the job, then writes PID and birth in that order. The [previous census](https://github.com/Lalabot77/LalaRaceAssist/blob/d6c754dc8a74a7b872a1fb9cfa6589fdd7658b81/Tools/LalaDevelopmentTools/Controller/Lifecycle.ps1#L32-L50) could read zero PID, observe the publication, then read a nonzero birth and classify the same member as additional. A deterministic interleaving using a read-only fixture process reproduced that exact predicate. The historical intermediate reads were not logged, so this is a demonstrated mechanism and a probable explanation.

The [updated census](Controller/Lifecycle.ps1#L32-L54) reconciles a zero PID once if birth has become available. Only an exact match can proceed to the original job, image and creation checks. A nonzero mismatch stays rejected. No sleep, change of deadline, automatic dispatch or new close authority. The added check covers nine schedules including wrong identity, incomplete publication, real mismatches and an additional descendant. All 18 targeted checks passed. The standalone Race job fixture returned the expected C in 3.508 s. The combined runner requires the additional test result and the next candidate starts again from zero.

### Final sequence · publication and exit checks

At `f3303bd5f70b3e89d3868ba390431517a928ddbf`, run 1 took 302.707 s. **FAIL · 34 passed, one failed, five unreached**. Runs 2 and 3 were not started. The consecutive count is **0/3**. The controller group passed 5 of 11 checks, with 1 failure and 5 unreached. Input manifest SHA-256 `42E53DBD8AB3BEF41F67C56E6D6A17215CDB11DCA2A90D01DC85FDA402489E42`. The 50 inputs were unchanged. Private result SHA-256 `67C0807D3FBFF071F0347AC0B7CBAC10D6420ABA50A9F8C7D188301488C4763C`. Private manifest including the targeted census tests covers 3,159 verified files, SHA-256 `E48DC266079869E277C44EF1376249A6CD7A276F9A74219ADADFF0380ECB89E7`.

- **Protection 14/14.** All 23 lifecycle and 18 exit checks passed. Race returned C at STOP +3.440 s. The additional descendant, termination denial, contradictory identity, replacement and simulated live session cases remained E. No unverified release. Independent witness records covered all five children and the controller. Both workers agreed on five exits across Short (874.5116 ms), Pair (881.0378 and 872.8261 ms), Exact (1,390.1576 ms) and Late (1,402.0069 ms). The guard retirement records used the empty-census path. Injected stale positive tests passed separately within this run.
- **Refusals 15/15.** The second Setter fault reached sequence 83 after two starts and two setter attempts. The hash of recording A's sealed result still matched. Controller and peer loss during forwarding triggered the intended shutdown.
- **Controller 5/11 passed.** Normal single, three recovery variants and delayed single passed. Six controller-loss exercises were recorded. Check 6 failed. Checks 7–11, including the normal and delayed paired controller campaigns, were unreached. The paired guard and negative fixtures cannot qualify those campaigns.
- **Other regression evidence.** Both exchange orderings, 18 one-shot and 15 paired logic scenarios, replay transition and startup checks, wire and dispatch checks, synthetic and archived poll traces, 817 stream splits and 19 Python tests passed. Windows pulse stress recorded 1,000 updates with 309 and 306 reader opens.

**Controller blocker.** The sixth controller check was a delayed-Replay, delayed-context single. The controller had already confirmed a growing offer and journalled Idle at sequence 4. The [post-arm idle check](https://github.com/Lalabot77/LalaRaceAssist/blob/644daf3067abc769f918f46b482d9b48f8d8265a/Tools/LalaDevelopmentTools/Controller/Campaign.ps1#L682-L700) failed before GuardsReady and before publishing permission. The recorded `HostSafety` failure at 19:03:10.0978517 UTC on 28 December 2026 was `System.IO.FileNotFoundException` opening `idle.json` at [Read-Record](https://github.com/Lalabot77/LalaRaceAssist/blob/644daf3067abc769f918f46b482d9b48f8d8265a/Tools/LalaDevelopmentTools/Controller/Campaign.ps1#L30), HRESULT `0x80070002`. No request, dispatch, launcher, native event or setter. The first result was SKIPPED. The guard polls saw no extra process. Primary closed on controller abort, reserve observed the host double exit and both confirmed closure. The synthetic outstanding claim remains. The unexpected-failure path rethrew after persisting the abort, journal and slot result, so there is no final campaign summary for this case.

A later inspection found the same instance and offer at sequence 10, sampled 24.0210 ms before the recorded failure. The name can disappear around [advertisement replacement](TrialExchange.cs#L599). There is no record establishing which filesystem operation caused the gap. [Read-Idle](https://github.com/Lalabot77/LalaRaceAssist/blob/644daf3067abc769f918f46b482d9b48f8d8265a/Tools/LalaDevelopmentTools/Controller/Campaign.ps1#L168-L182) permits one bounded reread for sharing error 32 and for error 2 only inside an active pair handoff. This was an initial single. The evidence shows a missing file. No access-denied or sharing-violation code was recorded for this failure. No file-access policy, freshness test or time allowance was changed.

### Coverage limits

The sequence results are separate. The first two clean batches exercise full normal and delayed singles and pairs, independent seals, controller and peer loss, abort and assisted recovery, protected reconciliation, one-shot and transition tests, lifecycle and emergency handling, Windows stress, wire identity, native streams, evidence integrity and 19 Python regressions. Their results cannot replace full qualification on the latest revision. A 1,000-publication pulse stress pass is limited to its own protocol. It cannot establish endurance of the idle advertisement path.

**Static and integration.** All 26 PowerShell files parsed. Production project and solution exclude this development tool. The accepted exchange, Windows publication helper, native process job code and playback logic are unchanged. Property Snapshot list reviewed. No export, registration, type, property behaviour or Snapshot grouping changed.

**Manual installed SimHub runtime NOT PERFORMED.** No installation, runtime reservation, playback, unattended session, live process action or production merge.

## Script identity

SHA-256 over Windows working-copy bytes of the 26 development and controller scripts at the implementation commit. The evidence commit changes documentation only.

|File|SHA-256|
|---|---|
|Controller/Campaign.ps1|`C74788660FB9215AEB98DF8D699240F8DE599FFE85614C9747C14F532D24EE17`|
|Controller/Invoke-Campaign.ps1|`4B0E45ECAF8B8537615128A62685E67A79CA9E80D0A535EA81E20025880A55BB`|
|Controller/Lifecycle.ps1|`777C69D97AD837BA728FC1453D4B3B51FEEF079E3F9F66A23971923343129B89`|
|Controller/ProtectedSession.ps1|`5A49C7F2076EAE1CADAB703EC4609384154C2E10B7F007F7A7132CF31D88E4D1`|
|Controller/Start-Observation.ps1|`35F11084DABEEB65A0348328B0FE7C3075C753CB42A01FBD173FEDD6698CC65D`|
|Controller/Test-Campaign.ps1|`DFBADBA2658FFB8DC43580EE2FDD117E01E2D5EFBC6460727F06CD4618FF4060`|
|Controller/Test-Combined.ps1|`6A0E70B7EC3763E0CB3CAF06AF0B01F7D184298E605737FC20FD4D9B1D780A0D`|
|Controller/Test-Dispatch.ps1|`22280254427D555176CD1AE07908BB627255A02A37012ED0ABCAF45E53FCA9A8`|
|Controller/Test-Exit.ps1|`AAB824DF1DBD386C8F2D4AA6CEB707B4A5F3C518407E500B1502358CC3A129F3`|
|Controller/Test-ForwardWorkers.ps1|`0A10459813042227540AE8893211A5E40D5318D7129B6F3F4A5A4541B2AD4201`|
|Controller/Test-Host.ps1|`4BF78C971251FF8B6D9786EC31EA37FC30E13C4ED21EE3D36ED10D11CFA0EF63`|
|Controller/Test-Lifecycle.ps1|`BD14C13429FE26D416382929F3488FEDC9AF6D87C753D3DDFCF1155CE8E27545`|
|Controller/Test-Observation.ps1|`B957EAC6BBA7A155771A3B222335537D6E454D4FFBF6F736B45100BEF26BD90D`|
|Controller/Test-PollTrace.ps1|`20AABF931192738F593CAA09E30D9FC64C929EDA1D59E902AA5BF66241A902CE`|
|Controller/Test-Recovery.ps1|`98607ED3A050F7D4A0FB36927B7C92085344AB59429B3209D7A59ADB11B97738`|
|Controller/Test-Refusal.ps1|`FAEA9955307F8A000B7A92885F825B8FADD773AD5C52B32429C6FD37502D26DD`|
|Controller/Test-Reliability.ps1|`BA7F0BD42DE22DC7FFB4F49BDF187AC7B01C04E97C599341BAFA411302A95891`|
|Controller/Test-Session.ps1|`D1B31A0853D543EED4B34F54D00E7F828DD2442B64F1FA0A104C536EDEEA5F44`|
|Controller/Test-Wire.ps1|`E4EDEA913F56105C56722B0DAD0A1A3529313D8F8E775FB49A2B83A4C5364CD5`|
|Controller/Test-Workers.ps1|`74D6347A06D14E74AB1A49B59226811D4C04CB8166ABCB4F939D2D0E5E2306D4`|
|Controller/Watch-Forwarding.ps1|`F4AECFB6A12AECF3E9390DF7A9BE28434FE82AC85A7520B01C9DBEED2477240C`|
|Forwarding.ps1|`12BB55C1759645D0DC096219F572E25070478817CABB8952918B284546BF9518`|
|PairGuard.ps1|`CE4F90E6FC06832AAB6CA66DBD1376A0E957FDC2F2C0CA6A68D11BBAA19CA242`|
|PairState.ps1|`B62D482EE975181DC222FD85458949FF3575BDD5E70AD92691B0E0B11DB5931F`|
|Test-Offline.ps1|`D0CDD1CCFC15022D3EDA47E6F115EEE9F452337AE1E49BCB1F4B907614F53648`|
|Test-PairGuard.ps1|`FC69676ECAF51ED7FA4FD741A68C47F4FB1A7872BD1C5F5A39D6874D486F83AC`|

## Disposition

Retain the process corrections for owner review. **Idle SimHub qualification is blocked.** The final issue is outside process identity and retirement. Request separate bounded offline work on the initial idle advertisement. Reproduce the reader and writer interleaving, retain first and final read details and distinguish a temporary replacement window from a genuinely missing or changed offer. Keep fail-closed handling, freshness, original deadlines and one-shot authority. Require three consecutive clean complete runs from zero on one unchanged candidate before reconsidering installed idle qualification. No further invocation was made.

Preserve immediate STOP, irreversible dispatch withdrawal, independent permissions and worker decisions, all playback, SDK and intermediate Live deadlines, 90/120-second execution limits, normal closure through STOP +3 s, verified emergency action and exit checks only through +6 s, and unresolved safety with retained claims if proof is missing. No automatic redispatch or continuation.

Windows file-access endurance remains open. 002IB is unqualified. Unattended operation, 002J and 003 remain on hold. The next independent WORKFLOW number is 003. Keep both branches and worktrees, draft #1021, accepted baselines, this conversation and all private evidence.
