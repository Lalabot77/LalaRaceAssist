# WORKFLOW 002IB5B3 — Idle Advertisement and File Exchange Availability Correction

[002IB5B4 follow-up](Witness_002IB5B4.md) · the independent witness now preserves attempts and can complete pending metadata on its original pin. Targeted checks passed. Guard startup separately blocked combined qualification. The evidence below records the earlier revision.

**Laptop · existing WORKFLOW 002IB5B2 · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · offline only**

**Idle advertisement correction PASS in targeted Windows fixtures. Combined qualification FAIL, 0/3.** The first batch passed. In the second batch the independent process witness missed required metadata for a long-lived child. The test refused the incomplete evidence. Stop the sequence and keep installed idle qualification on hold.

## What failed

The accepted [002IB5B2 evidence](Exit_002IB5B2.md#final-sequence--publication-and-exit-checks) at `644daf3067abc769f918f46b482d9b48f8d8265a` identifies controller check 6, a delayed single with delayed recording context. The controller journal shows a valid growing advertisement through sequence 4. After worker startup the post-arm read failed at the open of `idle.json` with `System.IO.FileNotFoundException`, HRESULT `0x80070002`. The later retained file contained sequence 10 of the same offer and instance, sampled 24.021 ms before the recorded failure. The clock measures sampling, not the filesystem operation. The sealed result was SKIPPED, zero invocations and no dispatch. Both workers confirmed closure.

A fresh initial open on the [previous reader](https://github.com/Lalabot77/LalaRaceAssist/blob/644daf3067abc769f918f46b482d9b48f8d8265a/Tools/LalaDevelopmentTools/Controller/Campaign.ps1#L168-L193) reproduced the exact exception. A missing name received one reread only inside the active pair handoff. Error 32 already had a single reread. This explains the different treatment of a missing initial advertisement.

A separate disposable Windows experiment matched the SDK's sibling temporary, exclusive create, flush to disk, move on first publication and `File.Replace` on subsequent publications. Two concurrent readers used read/delete sharing. After the initial move the writer performed 1,000 replacements with no explicit deletion. Both readers had opened the file before replacement began.

|Reader|Complete reads|Missing name (2)|Sharing violation (32)|Distinct versions observed|
|---|---:|---:|---:|---:|
|1|12,254|1,447|16,601|1,000|
|2|12,276|1,449|16,633|1,000|

The final sequence was 1,001. Complete reads never regressed or tore. The experiment demonstrates that a name can be temporarily unavailable during this publication pattern on the tested volume. The archived failure has no simultaneous writer trace, so its precise filesystem cause remains unproved. The high-frequency experiment measures exposure to a gap, not the incidence at the SDK's sampling rate.

## Reader and publisher contract

- The [exchange worker](TrialExchange.cs#L576-L619) owns publication. While unbound and before departure it takes a clean sample, updates monotonic and UTC timestamps and sequence, checks simulator absence and advertises from sequence 2. The worker checks for a request only after advertisement. It also refuses a sample aged one second or an expired offer before claim. The initial expiry is fixed at first issue +120 s. After A's verified FIFO retirement a distinct offer uses first clearance +35 s. A new sequence does not renew either expiry. [Publication](TrialExchange.cs#L275-L286) still writes a complete unique sibling with exclusive access, flushes it and then moves or replaces it. The sampler performs no idle file I/O.
- The [controller](Controller/Campaign.ps1#L168-L252) opens one UTF-8 record of 1–8,192 bytes with read and delete sharing. Only an idle open reporting exactly file-not-found or sharing violation may wait 10 ms for **one** further open. The first exception is retained. A failed second read propagates. A missing directory, denied access, invalid encoding, length, syntax, duplicate, unexpected, incomplete or mistyped fields never qualify for another read.
- The advertisement contains exactly ten fields. It identifies the host PID and creation time, instance, offer, assembly version, frequency, sequence, monotonic tick, UTC sample time and fixed expiry. The campaign UUID belongs to the controller's run directory, claim and permission. No campaign field was added to the plugin wire. The reader checks the plan against the run name, then binds the instance and host. Once observed, offer and expiry must remain identical. Sequence and tick cannot regress. A fresh sample is strictly younger than one second, cannot be in the future and must agree with UTC within one second. Rejection markers still stop admission.
- [Protected preparation](Controller/ProtectedSession.ps1) now publishes the holder's original 15 s cutoff in the private ownership record. The holder starts that clock before writing the record. No second preparation clock is created. The reader checks the remaining allowance before sleeping, before the second open and after reading. A final check precedes offer acceptance. A blocking OS call or scheduler delay cannot grant late admission. An expired window, stopped job, aborted run or exited target denies authority.
- Initial admission requires two increasing samples separated by a 650 ms wait. The controller checks again after startup and before dispatch. Once armed, use the existing absolute campaign cap and the original gate +15 s entry limit less its four-second dispatch margin. The paired handoff observes one file generation per check. The prior offer may still be visible but cannot admit B. Require a distinct fresh offer within two seconds of advancement, growing samples, the original 15 s gate margin within the 35 s interval, and then B's own gate and dispatch margins. Recording A is already sealed. Neither request nor transport is retried.
- The private summary retains a reread count, first transient cause when a reread occurs and the last observation. A failed observation retains the open count, original deadline, first I/O cause if any and the terminal error through existing STOP records. An open or parse failure cannot be converted into permission.

## Adjacent exchange review

|Record|Availability and ownership|Decision|
|---|---|---|
|Initial idle, post-arm, pre-dispatch and B handoff|One unbound SDK publisher, one controller, same mutable name. Previously the handoff could consume separate generations for the nonce probe and validation.|One bounded idle policy. Check the same parsed generation before binding. The consumed-request assertion reads the final stopped fixture as evidence. It gets no live reread.|
|Controller startup and monitoring pulse|One publisher uses the existing [restricted Windows rename](Controller/WindowsExchange.cs.txt). The guards and SDK open with read/delete sharing and enforce the five-second age and gate checks.|Preserve the [002IB5B correction](Reliability_002IB5B.md). The pulse is not published via the idle replacement path. No new retry.|
|Worker health, logs and receipts|Health comes from process identity and append timestamps. The native stream is read with write sharing. The controller reads bounded, newline-complete receipt prefixes with write sharing.|Append-only streams and observations retain existing freshness and incomplete-record rejection.|
|Permissions, start intents, receipts and approvals|Create-only finals, unique requests, claimed by exclusive move. Acknowledgement and sample files are immutable, numbered and bound to the request digest.|Keep one-shot consumption, original polling deadlines, order checks, seals and stop on contradictions. No generic file fallback.|
|Readiness, gates, retirement and recovery|Private ready and result publications are final markers. Job and process signals are independently checked. Recovery uses claims, verified inventories and sealed terminal evidence.|Preserve existing checks. No equivalent mutable advertisement defect demonstrated. A missing claim or incomplete terminal proof still blocks release.|

## Verification

**Compilation and identity.** Candidate `912e18f5e884822e49469e35eee1b76af1597e5f`. PowerShell controller and offline tests only. No compiled product change. Development Tools **0.6.2.0**, SHA-256 `56C68C00E34FE0CEBFCE994875A45150A638975BB1EAA9DA87DAC74A3A506637`, matches the [two Visual Studio MSBuild rebuilds](Exchange_002IB5B1.md#verification). Visual Studio Community 18 MSBuild 18.12.3, Release x86, .NET Framework 4.8, C# 7.3. Both prior rebuilds had zero warnings and errors. The isolated fixtures compile disposable helpers only.

**Targeted logic.** [Test-Idle.ps1](Controller/Test-Idle.ps1) exercises genuine failed opens, a controlled publication before the second open, a second read completing too late, insufficient wait budget, expired preparation, campaign and dispatch windows, a withdrawn job, a departed process, a persistent lock, stale, changed, foreign and malformed records, paired handoff, a retained reader across replacement and verified STOP after persistent absence. Tests move the fixture clock to the far side of cutoffs without changing production clocks. On persistent absence, the abort and sealed result retained both errors, SKIPPED, no command and an outstanding synthetic claim. A private stress exercise checks two readers across 200 replacements. Delayed single, normal pair, consumed request and outside-holder Session checks passed separately. Independent pulse stress completed 1,000 updates with 661 and 660 reader opens.

The initial handoff test failed because its injection counter included the earlier A observation. Resetting the fixture's per-observation counter allowed it to publish B as intended. A separate local launcher argument was split into characters and rejected before the paired fixture started. The remaining tests ran with a typed argument list. No batch credit was assigned to targeted checks.

### Consecutive qualification

Started at zero after the last test change. Each invocation used [Test-Combined.ps1](Controller/Test-Combined.ps1) with the same Python interpreter, archived 002IB3 input and default three concurrent groups under PowerShell 7.6.9. The candidate stayed clean and unchanged. Both input lists contained the same 51 files and hashes. SHA-256 of each private input list was `59822BDE7CEACC26C4873E1243CF82929CFC458B01FF73987C896089482A6014`.

|Run|Duration (s)|Controller|Protection|Refusals|Outcome|Consecutive|
|---|---:|---:|---:|---:|---|---:|
|1|431.722|11/11|15/15|15/15|PASS · 41/41|1|
|2|312.634|11/11|12/15|15/15|FAIL · 38 passed, 1 failed, 2 unreached|0|

**Run 1.** All three singles and both paired cases completed. Intermediate Live intervals were 16.933 and 16.783 s. The original delayed context case passed. All six independent exit-37 observations, 18 exit checks, 23 lifecycle cases, six idle groups, 18 one-shot and 15 pair scenarios, native timing tests, 817 stream splits and 19 Python regressions passed. Both workers agreed on five pinned launcher exits, including a stale positive image exception in the Late reserve, and reported no fresh extra. Recovery included normal, failed and assisted fixtures and the refusal group reached the intended second setter fault with A's seal preserved.

The controller recorded 16 bounded rereads across seven synthetic runs. The wrong-recording refusal first saw error 2, recovered the advertisement and then reached its intended refusal. The other six first causes were error 32. Only the first cause per run is summarised. Two readers observed 595 complete pulse opens each over 1,000 publications. For 200 idle replacements the two readers returned 2,258 and 2,262 complete generations, 256 and 261 missing names and 2,036 and 2,063 sharing violations. Both observed all 201 distinct versions.

**Run 2.** Both controller and refusal groups completed. The delayed single reached native and SDK confirmation with one synthetic start, one setter and both guards. The paired Live intervals were 16.992 and 17.103 s. The second setter fault retained the original seal. Six controller-loss observations passed. Both workers agreed on the Exact and Late exits. The protection group passed the first 12 checks, including the 18 exit tests and 1,000 pulse publications with 603 and 601 reader opens. It failed at the independent process witness. The lifecycle suite and dedicated idle suite were unreached. The other groups recorded 17 bounded rereads across six synthetic runs, each reporting sharing violation as the first cause. No synthetic summary had a collection or shutdown error.

**Run 3 was not started.** The failed group stopped. The two already running groups completed independently within the original invocation. No failed batch was retried. The two unreached checks have no credit in run 2. The separate targeted results do not count toward consecutive qualification.

### Why run 2 failed

[Protection check 13](https://github.com/Lalabot77/LalaRaceAssist/blob/3c43ebccbc1fdddf22bab3a2e8ab4f70de67b52d/Tools/LalaDevelopmentTools/Controller/Test-Observation.ps1#L43-L63) compares independent witness data to five isolated Windows process fixtures. The first 1,700 ms sleeper failed the required parent, parent birth, arguments and executable hash checks. Its session and creation time were recorded. The witness classified metadata as `unavailable` and recorded null path, parent, parent birth, arguments and hash.

|Long sleeper timing in ms|Run 1|Run 2|
|---|---:|---:|
|Birth to job creation notification receipt|0.1097|0.2955|
|Birth to first identity record|172.2933|250.6261|
|OS lifetime|1,791.4081|1,801.6075|
|OS exit to observed signal|3.2891|33.4052|
|Metadata|bound|unavailable|

Times use UTC ticks with 100 ns representation. These are recorded differences, with no claim of 100 ns measurement accuracy. In run 2 the witness published the partial identity **1,550.9814 ms before exit**. The retained handle later signalled, exit time matched the parent fixture's OS timestamp, status was 23 and the job stream ended with zero unmatched processes. Independent inspection found both job events and ordered exits for all five children. The deliberately short child lacked optional metadata in both batches. For the long sleeper the metadata is mandatory. This differs from the earlier missing exit timestamp in [002IB5B2](Exit_002IB5B2.md#first-sequence--guard-correction).

[Save-Process](https://github.com/Lalabot77/LalaRaceAssist/blob/3c43ebccbc1fdddf22bab3a2e8ab4f70de67b52d/Tools/LalaDevelopmentTools/Controller/Watch-Forwarding.ps1#L112-L145) adds the PID and birth to its seen table before attempting metadata binding. Further sightings of that key return without enriching the record. The recorded null path and unbound metadata establish a missing join. The trace does not identify why the path was absent or which comparison failed. No evidence ties this to idle file exchange. No witness, guard, test expectation or timing changes were made in response.

Private process trace SHA-256 values are `15461BA3FB38A29352EE6B5761CBBC5D6155A15CF926B51F5292E64FCE36556B` (run 1) and `3689A84A51E11619914C21CD5A9122CFA73A73CA2EA43A7C4307D252B57064D0` (run 2).

### Evidence integrity

Private SHA-256 references for the batch results and the verified 8,087-file manifest covering the reproductions, preliminary work, targeted fixtures and both combined batches follow. No raw private evidence is published.

|Record|SHA-256|
|---|---|
|Run 1 result|`ADCE6B062F991EB4305CF0680736DAB76D2DADABDBF3D02F218131D16B7D472B`|
|Run 2 result|`A08A8FA104B0636DB2F39BBC9A2C9DB0AE60D2D8D5DD81876E6EF4010E53CCB2`|
|Private manifest|`A54FFC1EE576636D58EAE40540E6CF906EE2ADFFD17F482C247BF954D5674E9B`|

### Static integration and runtime

**Static and integration.** All 27 scripts parsed. The development assembly, SDK exchange, Windows pulse helper, guard admission, job accounting, exit handling, witness and emergency actions are unchanged. Production project and packaging exclusion verified. Property Snapshot list reviewed: yes. No change to properties, registrations, types, groups, dashboard assets or Snapshot output.

**Manual installed SimHub runtime NOT PERFORMED.** No installed host, playback, runtime reservation, production changes, unattended session or merge.

## Script hashes

SHA-256 of Windows working-copy bytes for the development tool and controller scripts. The publication commit changes documentation only.

|File|SHA-256|
|---|---|
|Controller/Campaign.ps1|`4BC233494B303D5D006E2B1CCDD4D24A1A96ABAAA349031096AFEDA43A1D04B4`|
|Controller/Invoke-Campaign.ps1|`4B0E45ECAF8B8537615128A62685E67A79CA9E80D0A535EA81E20025880A55BB`|
|Controller/Lifecycle.ps1|`777C69D97AD837BA728FC1453D4B3B51FEEF079E3F9F66A23971923343129B89`|
|Controller/ProtectedSession.ps1|`0D0DF0EC8C0F11CD9A241F4C96843C752CC6E5FDA5B45E9E8374636AB10A18B2`|
|Controller/Start-Observation.ps1|`35F11084DABEEB65A0348328B0FE7C3075C753CB42A01FBD173FEDD6698CC65D`|
|Controller/Test-Campaign.ps1|`60FF4023DFA574325EEE1E412029EB3838DDDFDCF060B798EE054782E94FF1FC`|
|Controller/Test-Combined.ps1|`D8CCF1E38B533F889F9A3C4B305DAF725B4323B3EAF82952D281BA0C6280BF4B`|
|Controller/Test-Dispatch.ps1|`22280254427D555176CD1AE07908BB627255A02A37012ED0ABCAF45E53FCA9A8`|
|Controller/Test-Exit.ps1|`AAB824DF1DBD386C8F2D4AA6CEB707B4A5F3C518407E500B1502358CC3A129F3`|
|Controller/Test-ForwardWorkers.ps1|`0A10459813042227540AE8893211A5E40D5318D7129B6F3F4A5A4541B2AD4201`|
|Controller/Test-Host.ps1|`4BF78C971251FF8B6D9786EC31EA37FC30E13C4ED21EE3D36ED10D11CFA0EF63`|
|Controller/Test-Idle.ps1|`7AB9E9A3C62F230EFAA2D4DBEEE46CF15758AE591F64D686FE1AFCE702713CED`|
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

**OWNER REVIEW · hold installed idle qualification.** Request separate offline scope for the witness identity gap. Preserve the first identity observation, distinguish missing data from contradictions and record which query failed. Assess whether the existing census can complete metadata on the same retained, still-living process within the existing cap. Require matching process, creation time, path, parent and birth, command, session and image hash. Reject contradictory, expired or replaced identities. Cover early missing image, later positive binding, persistent absence, conflicting evidence, exit before binding, PID reuse and controller loss. Keep the present join assertion, both guards and all deadlines. Start a new three-batch sequence at zero after review and any correction. No retry or installed activity under this task.

Both branches and worktrees, draft #1021, prior candidates, this conversation and private evidence are retained. Preserve independent one-shot permissions and retirement, irreversible STOP, the one-second unresolved and two-second verified limits, original 90/120-second budgets, all intermediate, playback and SDK limits, graceful recovery through STOP +3 s, controlled emergency action and exit checks through +6 s and unresolved safety thereafter. Windows endurance remains open. 002IB is unqualified. Unattended operation, 002J and 003 remain on hold. Next independent WORKFLOW number 003.
