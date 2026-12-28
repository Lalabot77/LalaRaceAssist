# WORKFLOW 002IB5B — Controller and Guard Reliability Correction

[002IB5B3 follow-up](Availability_002IB5B3.md) · the initial and paired idle reader now handles a temporarily missing name within the original cutoffs. Targeted checks passed. A separate witness identity failure reset combined qualification to 0/3. The evidence below records the earlier revision.

**Laptop · existing WORKFLOW 002IB5A · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · offline only**

[002IB5B1 follow-up](Exchange_002IB5B1.md) corrected the exchange handoff and reached the paired setter fault. Two separate process fixtures failed in the new combined run. This page retains the original 0.6.1.0 observations.

**Combined qualification FAIL · 0 of 3 clean runs · HOLD installed qualification.** The first protected batch stopped its refusal lane during the handoff to the second recording. The setter fault was never reached. No retry. The other two lanes completed independently.

[Accepted partial evidence](Recovery_002IB5A.md) at `1aba89ed2264265252b41df51c17d93b32cc1c0f` preserved the executable and test baseline `cf30f4b9664b2121d946f38e20ec2eac59dc4faa`. The implementation and regression candidate is `4ba765c3ece40bac8bd065d53b4c774041e7f7d1`. A separate evidence commit contains documentation only. The [issue record](https://github.com/Lalabot77/LalaRaceAssist/issues/881) identifies the published tip.

## Windows exchange

The following distinctions matter for diagnosis. A terminal error can identify the failed call without identifying the particular reader holding a handle. The archive does not record every handle owner.

|Boundary|Evidence and finding|Current rule|
|---|---|---|
|Guard startup|The controller in [PairGuard.ps1](PairGuard.ps1) initially creates `runs/<campaign>/pulse`. During startup it wrote `pulse.tmp` and used the overwrite overload of `File.Move`. The temporary fixture also uses `loss/pulse`. Thirteen retained startup temporaries still had the previous target beside them.|One writer. Both guards and the development exchange still open the target with read and delete sharing and close it after reading. Only the replacement operation changed.|
|Controller heartbeat|[Update-Pulse and Write-Record](Controller/Campaign.ps1) used the same overwrite operation after startup with `pulse.<nonce>.tmp`. Six more interrupted publications were retained. Eight controller failure records described denied moves across the reviewed evidence. These counts overlap and do not establish 27 distinct incidents.|One private same-directory file per update. Flush and close before publishing. A stopped writer leaves an old pulse subject to the original five-second limit. No retry.|
|Native receipts|A guard appends to its own `guards/<worker>.receipts`. The controller's previous `ReadAllLines` share mode denied an overlapping write. This was reproduced separately. It is not established as the cause of any archived pulse failure.|Read one bounded prefix with read/write sharing, validate complete lines and keep all receipt ordering, identity, time, prior-line and agreement checks. A malformed or truncated record fails.|
|Idle offer and request|[TrialExchange.cs](TrialExchange.cs) already uses `File.Replace` for a mutable `instances/<instance>/idle.json`. Three retained inactive-offer stops had the deliberately reissued first request and a rejected new offer. No demonstrated idle access error in those stops.|Keep the existing single 10 ms reread on sharing violation, or a momentary missing idle advertisement during handoff. The same freshness and dispatch checks still apply. The plugin exclusively moves a request to its claimed name. No retries on commands.|
|Evidence|Older copies of a rejection labelled exchange collection failure do not record a failing system call. An unverified host exit and the earlier competing abort-marker publication are separate cases.|Keep the first failure, monotonic tick, exception type, HRESULT, native code when available and source position in private evidence. Keep collection-stage names and the first collection exception separately. An incomplete poll footer or write now prevents successful worker completion. Unresolved collection errors preclude a successful summary.|

**Reproduction.** On this Windows volume, forcing the old overwrite while a reader was alive produced `System.UnauthorizedAccessException` (Win32 5) with read, read/delete and read/write/delete sharing. Holding the handle past the move was sufficient. There was no need for two publishers, a leaked handle or external software. The original archive cannot establish which worker or external process had the file open. `File.Replace` was also sensitive to the reader's sharing mode. With read alone it returned a sharing violation. The independent receipt reproduction returned `IOException` (Win32 32) when a read-only share overlapped `Add-Content`.

**Correction.** [WindowsExchange.cs.txt](Controller/WindowsExchange.cs.txt) uses the Windows [extended file rename class](https://learn.microsoft.com/en-us/windows/win32/api/minwinbase/ne-minwinbase-file_info_by_handle_class) with [replace and POSIX rename semantics](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/ntifs/ns-ntifs-_file_rename_information). This permits an existing reader to finish on the old object while the next open sees the new pulse. The helper is confined to a sibling pulse temporary and the exact target leaf. Immutable controller publications and permission claims keep their create-only operations. An unsupported volume or failed publication stops the attempt. There is no fallback overwrite or delay. The isolated test reproduced the failure, held the original reader across a successful publication, overlapped two fresh readers with 1,000 updates and tested a stranded partial temporary, a locked source, protected commands and incomplete receipts. No change to heartbeat frequency.

## Short forwarding rejection

The earlier Short fixture used a private WinExe. Times below are milliseconds relative to its recorded dispatch. Monotonic ticks ran at 10 MHz. OS creation and exit UTC ticks use the paired dispatch UTC reference. File times are supporting observations, subject to filesystem resolution and buffering. They cannot timestamp an atomic rename to the same precision. Original IDs and absolute clocks remain in the private evidence.

|Offset (ms)|Reconstruction|
|---:|---|
|−4130.33, −4115.49|Original host created in branch 0, then controller in the same root job. The outside holder was the witness.|
|−2720.62|Guard origin. Both workers checked root membership, original host, controller and witness.|
|−2668.44, −2650.72|Primary and reserve creation. Their ready file times were approximately −1309 and −1332 ms.|
|0|Slot 1 dispatch after the immutable request and start intent.|
|+2.60|Primary's last empty census ended.|
|+13.12|OS creation of the authorised child in branch 1.|
|+14.17 to +19.59|Reserve enumerated one additional PID and birth matching that child.|
|+23.05|Reserve returned the old composite `unexpected-host` before establishing its slot.|
|+38.05|Shared irreversible STOP. Reserve requested normal original closure. Primary observed campaign stop.|
|about +43, +48|Matching launcher receipt file timestamps, then the fixture's launched marker. The predicate did not test for missing publication.|
|+74.26|Child's own first marker.|
|+335.01, +894.04|Actual original and child exits. Child lifetime 880.920 ms. Both independent records confirmed branch retirement and B.|

The old [forwarding check](Forwarding.ps1) rejected a wrong session, a differing module path **including an empty one**, or a nonzero window. The archive recorded the union only. The child matched the launch receipt, branch and both exit records. There is no evidence of a separate competing host. A normal start sample of 24 children did not reproduce the empty path. Holding the primary thread of a new disposable child before loader startup reproduced the old rejection with the correct session, no window, an empty PowerShell path and a correct executable reported by [QueryFullProcessImageNameW](https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-queryfullprocessimagenamew). After release the module path agreed. This establishes a startup observation defect and a credible explanation for Short. The historic subcondition cannot be uniquely proved.

Each worker now queries the pinned process image directly in its census and its asynchronous proof. A protected child must belong to the root and the expected slot job. Session, image, window and job failures are distinct. A missing kernel identity fails closed. The independent CIM, command line, parent, birth, hash, intent and receipt checks remain required for extended admission. No startup grace, generic exemption or extra process. Ownership, final pre-termination verification and simulator exclusion remain in the unchanged [job helper](Controller/CampaignSpace.cs.txt) and [recovery procedure](Controller/Lifecycle.ps1).

## Verdicts and protection

The old Missing test could count two starts, one setter, no second progress and two exits after a denied pulse move, and print PASS. Exclude that historical result. [Refusal assertions](Controller/Test-Refusal.ps1) now require the sealed first result, gate B plus 15 seconds, actual launcher retirement, Received and Armed only, fresh bound idle SDK evidence, neither worker acknowledging a second Replay, no progression or delivery, and healthy evidence collection. The first observer of expiry can be the controller, SDK exchange or guard. A generic stop alone never suffices. The original reason stays recorded. Injecting the old access error or a collection error into an otherwise complete timeout must fail the assertion.

Wrong recording and setter failures require the intended bound event and sample. Partial-entry tests check the actual absent field. Reuse requires the spent request, matching claim and rejected next offer. The [lifecycle batch](Controller/Test-Lifecycle.ps1) checks class, timing, terminal records, poll footers and specific fault evidence. During targeted development a test mistakenly matched the directory name `Denied` in the intended unresolved-safety exception. The diagnostic check now distinguishes access errors from the fixture name. A fresh focused Denied, Expired and Pending check passed before the candidate freeze.

|Outcome|Meaning|
|---|---|
|A|Autonomous execution with normal retirement. Overall success also requires transport, evidence and reconciliation.|
|B|Graceful protective shutdown. Execution failed.|
|C|Autonomous emergency recovery. Execution failed.|
|D|Assisted recovery cannot qualify execution.|
|E|Safety or recovery unresolved. Retain the claim and escalate.|

Execution still ends irrevocably on STOP. One second for unresolved identity, two seconds from original dispatch for a verified launcher, existing entry, playback, termination, intermediate Live and settlement limits, and 90/120-second absolute budgets remain unchanged. Recovery grants no transport permission. Graceful closure runs from STOP to +3 seconds, verified last-resort emergency action and exit checks only until +6 seconds, then unresolved if unconfirmed. Neither a peer's exit nor an original-host exit releases an outstanding child. No automatic redispatch or campaign retry.

## Verification

**Compilation PASS.** Visual Studio Community 18 MSBuild 18.12.3 rebuilt Release to separate `bin/002IB5B` and `obj/002IB5B` outputs with zero warnings and errors. .NET Framework 4.8 and C# 7.3. Development Tools 0.6.1.0 SHA-256 `0190F7B31C72DB37B465F797E290867FC8B34E1CFF082C4C6A26CEE25A5DBFD3` matches the retained binary used for the x86 wire tests. The external PowerShell helper compiles independently with C# 7.3.

**Automated logic · targeted checks PASS, combined qualification FAIL.** [Test-Combined.ps1](Controller/Test-Combined.ps1) starts one profile per invocation. Three concurrent lanes use fresh processes and isolated trees. Recovery consumes the exact retained synthetic campaign ID from that lane. Each lane stops on a failed suite. The other already launched lanes finish independently. The lifecycle suite records all case outcomes. There is no retry loop. This run used PowerShell 7.6.9, Python 3.12.14 and the retained 002IB3 archive option in addition to the deterministic poll replay. The same committed inputs were checked on exit.

|Attempt|Result|
|---|---|
|1 · 28 December 2026, 17:50:06–17:55:23 UTC · 316.942 s|**FAIL**. 26 checks passed, one failed, 11 were not reached. Exit 1.|
|2 and 3|Not started under the stop-on-failure instruction. Consecutive clean count **0/3**.|

- **Controller 11/11.** Normal and delayed Replay, delayed context, normal pair and delayed-context pair, six losses across four stages, atomic permissions, refusals, damaged evidence, protected reconciliation, failed and assisted outcomes. Intermediate intervals were 16.555 and 16.624 s.
- **Protection 12/12.** Both pulse readers made 252 reads during the stress exercise. All 18 one-shot and 15 pair logic scenarios, stream timing and 817 splits, 19 Python regressions, x86 single and pair wire checks, deterministic dispatch, archived and synthetic poll evidence and independent OS event observation passed. All 23 lifecycle cases passed, including Short, Joined, delayed surviving launcher, blocked close, genuine external fixture, replacement, simulator interlock, peer loss, denied termination and independent retirement.
- **Refusals 3/15 passed.** Reused permission, wrong recording and the actual missing-playback deadline passed, including incorrect-credit controls. Check 4 failed. The remaining three partial-entry and eight forwarding worker modes received no combined credit. Earlier focused checks of the four paired faults and three partial-entry cases are development evidence only.

The private result JSON SHA-256 is `243EC0FB445FEAB726A475B1F3353309A1D6A8166F112579AC9012972E58AA38`. A separate 186-file manifest of the batch logs, failed fixture and diagnostic evidence has SHA-256 `4D80A34CF672E2C94EEE1DEDD81C79354ACD7C968074D6C8EBD490F414298714`. The manifest retains the initial timing comparison as well as the corrected comparison scoped to A's request, since a wildcard can select B's ninth event on a completed pair. The failed case has only A. No private logs or recordings are committed.

### Why the paired setter test failed

The test intended to throw on the second Live setter. The first transport completed, with one start, nine acknowledgements, both native Replay/Live sequences and 23 bound samples. The controller sealed result A. It stopped during the offer handoff with `IncompleteEvidence` and `Intermediate deadline or abort`. [Assert-Between](Controller/Campaign.ps1#L576-L583) combines three conditions. Only the first offer's rejection marker fits the retained sequence. Just 1.586 seconds had elapsed since native Live, well inside the 35-second limit. The controller's abort marker contains this new failure and follows the rejection. Both workers recorded controller abort, successful host-double exit, clean stderr and exit code 0. No B slot, second permission, second dispatch or injected setter fault occurred.

|UTC, 28 December 2026|Evidence|
|---|---|
|17:52:08.229|First native Replay|
|17:52:18.521|First native Live and successful setter return|
|17:52:19.527|SDK cleared at sample 34|
|17:52:19.790|Controller journal records the sealed first result. Advance tick was 115.54 ms before the original entry deadline.|
|about 17:52:19.908|Original 15-second entry deadline, projected from the permission UTC and monotonic pair|
|17:52:20.040|Clean Live sample 35 appears in the final history. Slot A's last exchange sample was 34.|
|about 17:52:20.047|File modification time for the rejection of A's original nonce. The idle file still held A.|
|17:52:20.107|Controller first failure, 206.916 ms past the original entry deadline by monotonic clock. The latest pulse was 312.54 ms old.|
|about 17:52:20.118–20.260|Abort marker, ExchangeFault, Ended, synthetic final exit and both guard results|

Time sources differ by several milliseconds. No pending temporary, denied operation or collection error was recorded in this run. That evidence cannot exclude every I/O exception inside the SDK double.

**Reproduced race, historical attribution limited.** [Observe](https://github.com/Lalabot77/LalaRaceAssist/blob/4ba765c3ece40bac8bd065d53b4c774041e7f7d1/Tools/LalaDevelopmentTools/TrialExchange.cs#L285-L302) advances the sampling state and resets `departed` before the worker consumes `NextSlot`. The worker can return from its timed queue wait just before that enqueue. It can then [check the old binding](https://github.com/Lalabot77/LalaRaceAssist/blob/4ba765c3ece40bac8bd065d53b4c774041e7f7d1/Tools/LalaDevelopmentTools/TrialExchange.cs#L429-L445) with `departed == 0` after A's entry deadline. Only [NextSlot](https://github.com/Lalabot77/LalaRaceAssist/blob/4ba765c3ece40bac8bd065d53b4c774041e7f7d1/Tools/LalaDevelopmentTools/TrialExchange.cs#L368-L381) retires the old binding. The [worker exception handler](https://github.com/Lalabot77/LalaRaceAssist/blob/4ba765c3ece40bac8bd065d53b4c774041e7f7d1/Tools/LalaDevelopmentTools/TrialExchange.cs#L475-L528) drops the exception detail, leaving the same rejection marker for multiple causes.

After the failure, an isolated in-memory diagnostic used the unmodified exchange methods and synthetic preloaded state. No campaign, SDK host, worker thread or transport command ran. With A cleared, handoff authorised, a fresh pulse and a clean sample 35, the sampler queued the boundary while A was still bound. Calling Check at that point with a nominal second remaining passed. With the entry deadline 139 ms in the past it threw `InvalidDataException`. Processing the boundary first removed A and skipped its check. The delayed-context pair in the same batch also crossed A's deadline and succeeded. Expiry alone is insufficient to explain a rejection. The problematic ordering is reproducible, but the original worker interleaving and exact exception were not logged.

**Next offline scope.** Preserve the old permission's departure state until the worker retires its binding. Initialise the new departure state as part of that retirement before publishing B, retaining immediate rejection of any out-of-order Replay. Add a bounded fault-stage and exception record, and deterministic checks for both orderings on each side of entry expiry. Keep missing playback, reissued requests, unexpected Replay, stale pulses, abort and all deadlines fail-closed. This would change the development exchange and requires separate scope. No such change was made here.

**Static and integration.** Parsed 25 PowerShell files. Verified script hashes and scoped changes. Neither project file, plugin sources, production packaging, Snapshot sources, campaign profiles nor emergency implementation changed. Property Snapshot list reviewed: no, because no SimHub property or export changed.

**Manual SimHub runtime NOT PERFORMED.** No installed launch, deployment, emergency action, playback or runtime allocation. No production changes or merge.

### Local script SHA-256

Exact Windows working-copy bytes for the implementation commit. Each private profile also records its inputs and execution logs. Different checkout newline policies can change local hashes.

|File|SHA-256|
|---|---|
|Controller/Campaign.ps1|`2C293F1A72FD07BE5CD731EBD88ED39CB6BB965466246A27790434B0CFFB0AAF`|
|Controller/Invoke-Campaign.ps1|`4B0E45ECAF8B8537615128A62685E67A79CA9E80D0A535EA81E20025880A55BB`|
|Controller/Test-Campaign.ps1|`E60CE49514977BC310F04C43D8ACCB7042015EF38216D16CF67E8F8C63277936`|
|Controller/Test-Combined.ps1|`9DC7DD8DD4803AB3DD8D460AA0841B97A2908A66E3DFB9E9ED63CE58859BB5B3`|
|Controller/Test-Dispatch.ps1|`ED458DE08C7E071D0A3347DFBDA7B891DC1F634288F03DC3A18FB936A0034772`|
|Controller/Test-Lifecycle.ps1|`F57740D500E0C4319EA0D7B2C0FBF7710C409F075E487AFB709332344B5857B2`|
|Controller/Test-Recovery.ps1|`C60DF5D821490A8CED05B1FD2D1017A232E98F0A9866ED4766EEC6EEC9E75B5D`|
|Controller/Test-Refusal.ps1|`D7558FD895569F5E9D34FDEF7213B3A1460AAF2C2C6FAD4ACF0D82761550E4F2`|
|Controller/Test-Reliability.ps1|`BA7F0BD42DE22DC7FFB4F49BDF187AC7B01C04E97C599341BAFA411302A95891`|
|Controller/Test-Session.ps1|`6FC37F1043C3EB3E4B6D72041E6CBD5B07FAD982E72FB7622723C1D5FB474235`|
|Controller/Test-Workers.ps1|`74D6347A06D14E74AB1A49B59226811D4C04CB8166ABCB4F939D2D0E5E2306D4`|
|Controller/WindowsExchange.cs.txt|`865A4F828573A29F651DE80B7E62DEB8CE97CBEA91A2289F5BB1DB124BB76191`|
|Forwarding.ps1|`4566A69073E36AAD7B09C984725403BA60A6E4D712DCCB6C622C9EC7D81E8B0D`|
|PairGuard.ps1|`094D1C61F0C9A885226F5F55D85EEB0BA4917AD10653D5A5DE68205484D77B7B`|

## Disposition

Hold idle job compatibility and all installed work. Seek a separate offline exchange investigation and correction decision first. After any correction, restart the count from zero with the full fixed profile. Three consecutive clean passes on one unchanged candidate are required before requesting separate supervised idle authority. The observed Windows fixes are limited to the tested local volume and fixtures. The file-access concern remains open for endurance and unattended operation. No unattended authority.

002IB remains unqualified. Paired qualification, 002J and 003 remain on HOLD. Next independent number 003. Preserve both branches and worktrees, draft #1021, accepted baselines, this conversation and the private evidence.
