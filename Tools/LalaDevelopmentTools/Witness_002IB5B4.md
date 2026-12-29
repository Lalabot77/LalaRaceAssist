# WORKFLOW 002IB5B4 — Independent Witness Identity Completion Correction

[002IB5B5 follow-up](Startup_002IB5B5.md) · startup PASS, combined FAIL 0/3. Independent startup measurements and worker exit proofs are now retained. The earlier failure below remains part of the record.

**OWNER REVIEW · Laptop · existing WORKFLOW conversation · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · offline only**

**Witness correction PASS in isolated Windows exercises. Combined qualification FAIL, 0/3.** The first combined batch failed during independent guard startup in a refusal fixture that has no witness. Keep installed idle qualification on hold.

## Reproduction and scope

The [002IB5B3 report](Availability_002IB5B3.md#why-run-2-failed) at `3c43ebccbc1fdddf22bab3a2e8ab4f70de67b52d` and both retained process traces were checked again. In the failed batch a child lived 1,801.6075 ms, with matching birth, two job packets, OS exit, signalled handle and status 23. The witness recorded its first identity 250.6261 ms after birth with a session, null path, null parent and parent birth, null arguments, null hash and metadata `unavailable`. The stream drained with zero unmatched processes.

[The original Save-Process](https://github.com/Lalabot77/LalaRaceAssist/blob/3c43ebccbc1fdddf22bab3a2e8ab4f70de67b52d/Tools/LalaDevelopmentTools/Controller/Watch-Forwarding.ps1#L112-L145) cached PID and creation ticks before checking metadata. Every later sighting returned early. A null PowerShell `Process.Path` is established. There was no per-query journal. The historical CIM row, branch and underlying cause of that null value cannot be recovered. The blank parent, arguments and hash are downstream of a failed join and do not establish five independent query failures.

Two disposable startup exercises used the existing [early process fixture](Controller/Test-Reliability.ps1) with an isolated 1,700 ms sleeper. The first thread was always resumed.

1. Before loader startup, both `Process.Path` and `MainModule.FileName` were null. `Win32_Process.ExecutablePath` was also null, while the kernel image was available and birth and session agreed. Two null paths passed the old equality check. The old script reached hashing without a path and recorded incomplete metadata. After startup, all three image queries agreed. A second sighting produced no update.
2. Resuming the child between the old path read and the CIM query reproduced the archived **unavailable** shape. The CIM path was present for the same living child, the earlier path was null, and the equality check failed. The parent, arguments and hash branch was skipped. A later census still returned early. This establishes a possible query ordering and the definite finalisation defect. The historical ordering remains unknown.

An intermediate design kept `Process.Path`. Its held-startup exercise exceeded the original cutoff. Removing extra probes still left a 915 ms first attempt. The second observation finished at 1,130.6490 ms from discovery and correctly stayed incomplete. Both failed experiments are retained. Neither counted toward combined qualification.

## Identity and exit contract

The [observer](Controller/Watch-Forwarding.ps1) imports [WitnessIdentity.ps1](Controller/WitnessIdentity.ps1) and uses the existing [kernel image helper](Controller/WindowsExchange.cs.txt). Keep these files together with [Forwarding.ps1](Forwarding.ps1). The outside-holder fixture copies the new helper into its disposable installation.

|State|Evidence and transition|
|---|---|
|Discovered|Retain the original process and safe handle, PID, exact birth, discovery source and monotonic tick. Record job packet receipt separately. A failed pin is recorded as unavailable. A census object cannot replace the first handle.|
|Pending|During the existing census, record each attempt, monotonic start and finish, UTC journal stamp, deadline, values, absent fields, conflicts, exception types, HRESULTs, native codes where available and bounded messages. A pending process may be observed again on that same live pin.|
|Bound|Require one complete observation. The retained kernel image and independently returned CIM image must agree, along with session and creation time to the existing sub-microsecond tolerance. Require the monitored name, parent PID and birth, command line and SHA-256 of the file at that path. Check the pin and exit signal again before accepting. Other processes receive context records only.|
|Contradictory|A changed field, mismatched session, birth or path, implausible parent birth, duplicate CIM rows or switched pin prevents completion. Prior nonempty fields constrain later observations. Never combine partial samples to form proof.|
|Incomplete|Exit, deadline or job drain while pending leaves a terminal incomplete record. A short child can still have a verified lifetime without a verified identity.|
|Retired|Keep the identity verdict separate from the retained process signal, OS exit time and status. Exit publication still follows a signalled zero-time wait. An absent or inconsistent exit time cannot count as verified retirement.|

A single filtered local CIM query covers pending PIDs on each existing census. Record only relevant command lines and hashes. No new polling loop, sleep, grant or wait inside a worker. The 35 ms minimum rescan interval, 256-packet queue, 4,096 journal entries, two-second CIM operation timeout and 20 s fixture or 125 s process watchdog remain. Metadata acceptance stops strictly before discovery +1 s or the earlier applicable watchdog or armed campaign cutoff. An OS call may finish later. Its result cannot bind late. A witness interval does not move either guard's independent clock.

### Adjacent review and protection

The old code could label a process bound before parent birth, image hash or arguments were available. The revised terminal check covers these missing fields and the original null-path comparison. Unknown pin, missing parent, short child, main-window observation, job membership and retirement remain distinct. Original host and controller readiness retain their existing process bindings. A ready file means the observer is active. It confers no launcher identity or termination privilege.

Neither [guard](PairGuard.ps1) reads the witness identity archive. Each worker retains its own receipt, handle, independent OS probe, deadlines and retirement checks. [Emergency action](Controller/Lifecycle.ps1) still requires independent live ownership and job checks. A witness result of any kind cannot fill a missing guard proof. The controller, protected holder, SDK, recording exchange, idle reader, [exit checks](Exit_002IB5B2.md) and guards are unchanged. Both the targeted and combined Joined cases produced separate primary and reserve class C records with confirmed drain and exit evidence, and a separate witness End record.

Preserve the one-second unresolved limit, two-second verified launcher ceiling, 90/120 s campaign caps, intermediate Live and SDK limits, independent one-shot permissions and irreversible STOP. Graceful closure lasts through STOP +3 s. Emergency action and independent exit verification end at +6 s. Missing proof leaves safety unresolved. No redispatch, continuation or retry.

## Verification

**Compilation PASS.** Candidate `660b8cd3646af6bd994880ee4664b81ab78e5c55` uses unchanged Development Tools **0.6.2.0**. Visual Studio Community 18 MSBuild 18.12.3 built [LalaDevelopmentTools.csproj](LalaDevelopmentTools.csproj) to separate offline output in Release x86, .NET Framework 4.8, C# 7.3, zero warnings and errors. SHA-256 `56C68C00E34FE0CEBFCE994875A45150A638975BB1EAA9DA87DAC74A3A506637` matched the accepted DLL and the combined profile input. The PowerShell witness compiles its process notification helper locally with C# 7.3.

**Targeted automated logic PASS.** In the real pre-loader case the retained kernel image was available, the CIM path was missing and attempt one remained pending. After resume the same handle and birth yielded matching paths and complete metadata **448.2318 ms** after discovery. The original attempt, missing CIM field and deferred hash remained in the journal. The child exited with code 23.

[The five-child test](Controller/Test-Observation.ps1) retains its job, independent OS times, ancestry, arguments, overlap, status and controller-loss requirements. [Additional cases](Controller/Test-Witness.ps1) exercise a deliberately missing image, a second complete observation, persistent query failures, native errors 5 and 6, changed path, parent or arguments, simulated PID reuse, a different process handle, exit before binding and earlier cap withdrawal. Controlled clocks accepted completion one tick before expiry and refused equality and one tick late. These boundary checks use a real live pin and a captured test-shell CIM row. No natural PID reuse is claimed.

|Windows fixture|Targeted|Combined run 1|
|---|---:|---:|
|Witness checks|12/12|12/12|
|1,700 ms child OS lifetime|1,797.0409 ms|1,754.5807 ms|
|Discovery to verified identity|221.5640 ms|174.8295 ms|
|Injected missing image to complete identity|327.4126 ms|263.2674 ms|
|Zero-delay child, incomplete at exit|92.8891 ms|48.7089 ms|
|Child surviving controller exit|656.1675 ms, bound|600.9707 ms, incomplete|

In the combined run the surviving child outlived its controller. The parent birth lookup failed three times with `Microsoft.PowerShell.Commands.ProcessCommandException` (HRESULT −2146233087). It stayed incomplete. All five lifetimes had paired job events, one retained exit each, status 23 and ordered timestamps. The original checks require full identity for the three positive-duration children with parent-supplied timing. The orphan case requires overlap and independent exit evidence. No missing metadata was credited as verification. Timing differences are measurements from these exercises. They do not guarantee a future completion time.

### Complete combined qualification

Started at zero on the committed clean candidate. [Test-Combined.ps1](Controller/Test-Combined.ps1) ran once with its default concurrent profile, the same archived 002IB3 input and Python interpreter as the previous checkpoint, under PowerShell 7.6.9. The witness check now requires all 12 PASS lines. All 53 inputs retained the same hashes. No test was omitted from the profile or given credit for a separate exercise.

|Run|Duration (s)|Controller|Protection|Refusals|Outcome|Consecutive|
|---|---:|---:|---:|---:|---|---:|
|1|328.620|11/11|15/15|0/15|FAIL · 26 passed, one failed, 14 unreached|0|

The refusal group stopped on its first failure. The other groups already running completed independently. **Runs 2 and 3 were not started.** No retry. The intended Consumed outcome and the remaining refusal cases have no qualification credit.

- The three synthetic singles and two pairs passed. The paired Live intervals were 16.514 and 16.597 s. Each pair recorded three idle rereads with sharing violation as the first cause. All six independent controller-loss checks passed, along with normal, failed and assisted recovery exercises.
- Protection included 18 exit checks, 18 one-shot and 15 paired scenarios, native timing, 817 stream splits, 19 Python regressions, wire and dispatch tests, both poll traces, the witness, 23 lifecycle cases and six idle groups. Both guards agreed on all three Short and Pair launcher exits and found zero remaining extras. Covered peer and witness loss, denied termination, simulated PID reuse, replacement and simulator interlock.
- Pulse stress retained 625 and 626 reader opens across 1,000 publications. During 200 concurrent idle replacements both readers saw 201 versions. Missing names and sharing violations were recorded by the stress fixture. This does not establish unattended endurance.

## Independent startup blocker

The first refusal was the paired Consumed fixture. It should start A once and reject the reappearing permission before B. Instead it stopped before any permission. The [fixture substitutes the host and does not start the witness](https://github.com/Lalabot77/LalaRaceAssist/blob/c08f5938ea56a6217e0ddf4eb02d44dc8cd62f31/Tools/LalaDevelopmentTools/Controller/Test-Campaign.ps1#L60-L71). Its private [guard probe](https://github.com/Lalabot77/LalaRaceAssist/blob/c08f5938ea56a6217e0ddf4eb02d44dc8cd62f31/Tools/LalaDevelopmentTools/Forwarding.ps1#L82-L134) matched the accepted file byte for byte. The failure preceded the combined witness exercise by over 33 s.

- [Primary](https://github.com/Lalabot77/LalaRaceAssist/blob/c08f5938ea56a6217e0ddf4eb02d44dc8cd62f31/Tools/LalaDevelopmentTools/PairGuard.ps1#L142-L174) failed `New-ForwardProbe` at `WaitOne(1800)` with **Worker identity provider unavailable**. Its asynchronous self-query did not signal inside that wait. No primary ready file was published. There is no recorded breakdown of runspace scheduling, process lookup, CIM, parent or image/hash latency. No specific slow query or Windows file contention is established.
- Reserve published readiness. Its first census saw zero extra processes at origin +5.370 s and [peer monitoring](https://github.com/Lalabot77/LalaRaceAssist/blob/c08f5938ea56a6217e0ddf4eb02d44dc8cd62f31/Tools/LalaDevelopmentTools/PairGuard.ps1#L243-L253) reported peer lost. Primary requested normal fixture closure at +5.443 s. Reserve and primary ended at +5.502 and +5.559 s. Their `exit=True` refers to the file-backed host double.
- [Guard startup](https://github.com/Lalabot77/LalaRaceAssist/blob/c08f5938ea56a6217e0ddf4eb02d44dc8cd62f31/Tools/LalaDevelopmentTools/PairGuard.ps1#L57-L81) threw before returning the worker array. The controller recorded HostSafety STOP at +5.867 s. The retained initial result is SKIPPED, zero invocations, no request and no dispatch. [Shutdown verification](https://github.com/Lalabot77/LalaRaceAssist/blob/c08f5938ea56a6217e0ddf4eb02d44dc8cd62f31/Tools/LalaDevelopmentTools/Controller/Campaign.ps1#L798-L859) then lacked returned worker handles and raised **Worker exit unverified**. No normal summary was written. The abort, controller journal, result, both worker traces, primary error and synthetic outstanding claim remain available. A later check found all three fixture PIDs absent. This cannot supply the missing contemporaneous proof.

This separate guard startup and failure-reporting problem is outside witness identity completion. Do not expand the readiness window or use witness metadata to compensate. Review startup timing and independent worker handle retention under separate offline authority. Preserve the first fault and subsequent shutdown outcome together.

### Evidence integrity

The private SHA-256 manifest covers 3,141 files, including the original reproductions, preliminary failures, build log, targeted exercises, combined batch and incomplete refusal record. Each file was hashed and checked again. No raw process logs or private paths are published.

|Record|SHA-256|
|---|---|
|53 combined inputs, CSV|`C6151316CAA3F1E94D55B1191C1A6ACFE2DEA238F206CCBA1ED4CA07E7896E1C`|
|Targeted five-child process trace|`82D41B0B2A637F479E71AC8F93527209CBEA7F7A90488A499946AF2B6E9F8A8C`|
|Combined five-child process trace|`58EC9B9254515EEF9E6BD34DE852F8523842B6776E7BDFE795B32FD3168F80CC`|
|Combined completion cases|`53D6CC3EFC8DFD9B935E3A4E598749CA22FB6A96BCADF797F2847CD0705F0B5A`|
|Consumed fixture SKIPPED result|`4037C8106E91FFFE0D4B811301F79A45440D82A6EBDCB110D433E0E1A4C6F1BD`|
|Combined batch result|`DFDC14BDE9AD9C6682BA35A7570B9E1FE6639E8FFC081B7B21405163C220B07B`|
|Private manifest|`D8979FE18529240FB1674A42B317E36098092AF28018618AC239220413DD2DD2`|

**Static integration PASS.** All 29 scripts parsed. The only implementation changes are in the independent witness. Tests and the disposable session copy include the new helper. No changes to production project inputs or packaging. Property Snapshot list reviewed: yes. No properties, registrations, types, groups, dashboards or Snapshot destinations change.

**Manual installed SimHub runtime NOT PERFORMED.** No installed launch, replay, allocation, production change, unattended use or merge.

## Script hashes

Windows working-copy SHA-256. The subsequent publication commit is documentation only.

|File|SHA-256|
|---|---|
|Controller/Campaign.ps1|`4BC233494B303D5D006E2B1CCDD4D24A1A96ABAAA349031096AFEDA43A1D04B4`|
|Controller/Invoke-Campaign.ps1|`4B0E45ECAF8B8537615128A62685E67A79CA9E80D0A535EA81E20025880A55BB`|
|Controller/Lifecycle.ps1|`777C69D97AD837BA728FC1453D4B3B51FEEF079E3F9F66A23971923343129B89`|
|Controller/ProtectedSession.ps1|`0D0DF0EC8C0F11CD9A241F4C96843C752CC6E5FDA5B45E9E8374636AB10A18B2`|
|Controller/Start-Observation.ps1|`35F11084DABEEB65A0348328B0FE7C3075C753CB42A01FBD173FEDD6698CC65D`|
|Controller/Test-Campaign.ps1|`60FF4023DFA574325EEE1E412029EB3838DDDFDCF060B798EE054782E94FF1FC`|
|Controller/Test-Combined.ps1|`F983FCCC4014E3B95D525CB2758D0802F6D099E03E23A4491FBCB3684D62004F`|
|Controller/Test-Dispatch.ps1|`22280254427D555176CD1AE07908BB627255A02A37012ED0ABCAF45E53FCA9A8`|
|Controller/Test-Exit.ps1|`AAB824DF1DBD386C8F2D4AA6CEB707B4A5F3C518407E500B1502358CC3A129F3`|
|Controller/Test-ForwardWorkers.ps1|`0A10459813042227540AE8893211A5E40D5318D7129B6F3F4A5A4541B2AD4201`|
|Controller/Test-Host.ps1|`4BF78C971251FF8B6D9786EC31EA37FC30E13C4ED21EE3D36ED10D11CFA0EF63`|
|Controller/Test-Idle.ps1|`7AB9E9A3C62F230EFAA2D4DBEEE46CF15758AE591F64D686FE1AFCE702713CED`|
|Controller/Test-Lifecycle.ps1|`BD14C13429FE26D416382929F3488FEDC9AF6D87C753D3DDFCF1155CE8E27545`|
|Controller/Test-Observation.ps1|`4DF9BFEE53919381F27955474C0763F0B7DF88BF43BE2AB9566AEE214BFF6D94`|
|Controller/Test-PollTrace.ps1|`20AABF931192738F593CAA09E30D9FC64C929EDA1D59E902AA5BF66241A902CE`|
|Controller/Test-Recovery.ps1|`98607ED3A050F7D4A0FB36927B7C92085344AB59429B3209D7A59ADB11B97738`|
|Controller/Test-Refusal.ps1|`FAEA9955307F8A000B7A92885F825B8FADD773AD5C52B32429C6FD37502D26DD`|
|Controller/Test-Reliability.ps1|`BA7F0BD42DE22DC7FFB4F49BDF187AC7B01C04E97C599341BAFA411302A95891`|
|Controller/Test-Session.ps1|`E9794AA06E0C92B1E98605315043BBECF71F8B9313DD8A24EA961E2B1C14AEEA`|
|Controller/Test-Wire.ps1|`E4EDEA913F56105C56722B0DAD0A1A3529313D8F8E775FB49A2B83A4C5364CD5`|
|Controller/Test-Witness.ps1|`4E8356C973F62C49F9FAA4146E6CA3753D7D901216485B3D9E32D27215E5CB77`|
|Controller/Test-Workers.ps1|`74D6347A06D14E74AB1A49B59226811D4C04CB8166ABCB4F939D2D0E5E2306D4`|
|Controller/Watch-Forwarding.ps1|`6F09A8A9C8025CE8BB4E0B199039BD170E3FB5D85789D92FA831CAA95F612A5F`|
|Controller/WitnessIdentity.ps1|`FCC28CA2C2B5CD927A21D019CE686BC4AB0A646B3B4230BB8294331B8494E44C`|
|Forwarding.ps1|`12BB55C1759645D0DC096219F572E25070478817CABB8952918B284546BF9518`|
|PairGuard.ps1|`CE4F90E6FC06832AAB6CA66DBD1376A0E957FDC2F2C0CA6A68D11BBAA19CA242`|
|PairState.ps1|`B62D482EE975181DC222FD85458949FF3575BDD5E70AD92691B0E0B11DB5931F`|
|Test-Offline.ps1|`D0CDD1CCFC15022D3EDA47E6F115EEE9F452337AE1E49BCB1F4B907614F53648`|
|Test-PairGuard.ps1|`FC69676ECAF51ED7FA4FD741A68C47F4FB1A7872BD1C5F5A39D6874D486F83AC`|

## Disposition

**Hold installed idle qualification.** Review the witness correction and separately scope the startup failure. Restart the full three-run sequence at zero after any correction. Windows endurance remains OPEN. 002IB is unqualified. Unattended operation, 002J and 003 remain on HOLD. Next independent WORKFLOW number 003. Retain the conversation, both branches and worktrees, prior baselines, draft #1021 and all private evidence.
