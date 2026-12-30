# L WORKFLOW 002IB5B6 — Concurrent Shutdown and File Availability Reliability

**Follow-up · [002IB6A permission-free idle](Idle_002IB6A.md).** The historical findings below apply to the original 0.6.3.0 candidate. The new offline profile still requires an independent restoration restart. Installed compatibility remains unverified.

Laptop · Existing WORKFLOW conversation · OWNER REVIEW · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)

**Offline qualification passed 3/3.** Windows endurance remains open. The original installed idle recommendation is superseded by the [002IB6 preflight](Installed_Idle_002IB6.md). The accepted profiles require replay permission. No installed session, replay, unattended operation, production change or merge. 002IB is unqualified pending acceptance. 002J and 003 remain on hold.

|Checkpoint|Git identity|
|---|---|
|[Partial acceptance 002IB5B5](Startup_002IB5B5.md)|`884ff9832f19d7b2efb017b4ad4d71932b376143`|
|Window, publication and stress fixtures|`bdfc9d4568bdaee59f0e26de392be28fd2137152`|
|Partial Replay refusal assertions|`ae6de4ead2e2c5f414841170aa0c572aa56d7127`|
|Binding sample, peer availability and offline scheduling|`87de88a4859aa18d8ace8705b155a5f225fde6ce`|
|Final candidate, including recovery scheduling and precondition checks|`daaee6a634af669f9b1d568e8543f514d27829cc`|

Keep the laptop branch `codex/881-workflow-002h-laptop`, desktop source, both worktrees, draft [#1021](https://github.com/Lalabot77/LalaRaceAssist/pull/1021), previous baselines, original private folders and all failed evidence. The laptop line continues from the published main baseline through its own task commits. No branch reset or merge was used.

## A. Concurrent host shutdown

In [002IB5B5 Pending](Startup_002IB5B5.md#protection-14-pending), both workers completed startup. The fixture exited its controller with code 37 after creating the child and before publishing its launcher receipt. Reserve posted normal closure at STOP +216.609 ms. The host entered FormClosing at +216.645 ms and left the message loop at +223.519 ms. Primary recorded “refused 0 window changed” at +270.771 ms. Its journal UTC stamp precedes actual host process exit by 10.741 ms. Both guards eventually confirmed the same two process identities, signals and exit times. The shared refusal required class E.

[The original request](https://github.com/Lalabot77/LalaRaceAssist/blob/884ff9832f19d7b2efb017b4ad4d71932b376143/Tools/LalaDevelopmentTools/Controller/CampaignSpace.cs.txt#L209-L242) serialized each action but kept no shared record of an accepted normal close. It checked HWND ownership twice around simulator and process verification. Primary could see the correct owner at the first check, then observe a destroyed window while the process was still alive. A zero native return and a foreign owner both led to refusal.

[Controlled reproduction](Controller/Test-Concurrent.ps1) used the real Pending case with barriers in disposable copies. Reserve really posted WM_CLOSE. The host held its form open until primary sampled it, destroyed the window and delayed process return. Against the accepted source the initial native check identified the host. The second lookup returned zero while the retained process was still alive. Both guards returned E with independent exit proof. The old interop declaration did not preserve a reliable last error. This reproduces the exact failure path. The historical journals cannot determine whether the old lookup returned zero or another owner.

### Correction

* [CampaignSpace](Controller/CampaignSpace.cs.txt#L209-L271) records one HWND per immutable campaign branch **after** PostMessage succeeds under the existing action mutex. The three 64-bit slots occupy offsets 80–103. Every participant must use this revision together. The stored value conveys no new action or admission right.
* Each worker still checks its own process, branch PID and birth, image, job, session, simulator state and the two window observations. The native binding now captures last error. A prior successful post on that branch, the exact original HWND, a failed lookup with error 1400 and a negative IsWindow are required to account for a disappeared window at the checks. A conflicting nonzero current HWND, a foreign owner, an ambiguous failed lookup or loss of the sampled HWND without recorded delivery remains a refusal. An initially windowless child retains the existing window-unavailable path.
* A second normal request on a verified posted window returns **close pending**. The initial post is evidence only of queue acceptance. A blocked process still requires the independent bounded recovery path. The normal post checks the three-second boundary again immediately before posting. [The lifecycle journal](Controller/Lifecycle.ps1#L164-L220) retains change-of-result diagnostics, including prior and current window, query tick, observed thread, owner and native error.
* Window conflicts latch under the mutex. A later process exit cannot erase them. Both workers still need their own retained process handles, matching creation and OS exit times, signalled handles, empty branches, resolved dispatch and clean inventory. Either guard can act if its peer is absent. No identity decision is delegated to a peer.

## B. Idle advertisement publication

[The old reader](Availability_002IB5B3.md) already opens a short-lived read-only handle with read/delete sharing. The SDK flushed and closed an exclusively created sibling, then called File.Replace for an existing name. [The earlier Consumed failure](Startup_002IB5B5.md#consumed-and-windows-contention) recorded HRESULT 0x80070020 at both permitted opens after recording A cleared. The second attempt started 5.664 ms after the first recorded error. Neither read succeeded. The archive does not identify the conflicting process.

Two isolated readers reproduced both missing names and successive sharing failures while that replacement pattern ran with no external locker introduced. A separate exclusive handle deterministically caused error 32 on **both** controller attempts and stopped preparation. This establishes a source of contention on the tested volume. The high-frequency probe does not estimate an installed failure rate.

[IdlePublisher](IdlePublisher.cs) specializes the existing [Windows pulse rename](Controller/WindowsExchange.cs.txt) for idle.json alone. It writes a unique sibling, flushes to disk and releases the exclusive writer. The rename handle requests DELETE with read/delete sharing. FileRenameInfoEx replaces the name with POSIX semantics in a single same-directory operation. Existing readers retain the old complete file. New readers open the new one. A publication error stops the exchange. There is no fallback to delete, overwrite in place, split replacement or repeated publication attempts.

[TrialExchange](TrialExchange.cs#L583-L604) retains local path validation, serialization, monotonic sequence and the original fixed expiry. Permissions, claims, intents and immutable results retain create-only semantics. The [controller](Controller/Campaign.ps1#L170-L251) still allows just one reread for a missing name or sharing violation within the original cutoffs. Validation includes exact typed fields, host identity, instance, offer, clocks, freshness, sequence and unchanged expiry. There is no relaxed share mode or extra retry. The version pin advances with the development DLL.

## C. CORE referrals

Reviewed draft [#1046](https://github.com/Lalabot77/LalaRaceAssist/pull/1046) at `33c99a8b333f0ee0675992e7e2e2e3b6263d436c`, the [030C](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/Docs/Internal/Racing_DEV_030C.md), [030D](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/Docs/Internal/Racing_DEV_030D.md) and [030E](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/Docs/Internal/Racing_DEV_030E.md#supervised-observations) records, the programme updates and related issues. The common ancestor is `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`.

* [030C monitors-off evidence](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8184878368) reported a supervised pass with seven crossings, correlated dashboard observations, an owner exception for normal closure before EOF, verified retirements and reconciliation. 030D documented disconnected verification and the outstanding historical PitCycle scLoss extraction. That obsolete fixture remains separate.
* [030E runtime closeout](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8198131269) covers two separately supervised hosts at runtime source `4f72e9b2`. The first closed early. A second normal request on the same verified process succeeded after the alert. The second campaign reached its planned cutoff. The supervisor failed to read a post-exit timestamp. Host logs, both worker results and independent process checks supported retirement. The supervised web assessment has repeatable utility. It supplies no autonomous or unattended qualification.
* [ReplayGuard](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/Tools/Snapshot/ReplayGuard.ps1#L98-L170) has identical Git blob `ae6dac74855d85b211566bb7056202e56b6f385f` on CORE, main and this laptop branch. Its latest file change is CORE 018E. [PairGuard originated as a derivative in 002H](https://github.com/Lalabot77/LalaRaceAssist/blob/ab57d61448dd93676ad4d39cbc04ce8bd17b47e8/Tools/LalaDevelopmentTools/PairGuard.ps1#L1-L3). CORE's published tree does not contain this WORKFLOW controller, CampaignSpace or the idle advertisement exchange. No direct path connects either B6 change to the CORE failures.
* **Missing evidence.** No authorised copy of the private UKSIM supervisor source, exact invocation, first exception, window dispositions or raw timestamp exception was found in the published records or available laptop evidence. No UKSIM access was attempted. The exact running supervisor and worker hashes remain unknown.

### Recommendations to CORE

1. **Early protective closure.** Keep the initiating condition unknown. Capture the first stop decision, exception, monotonic tick, guard reason and native tail before cleanup. Store any timeout separately. The published guard can report monitor loss, deadlines and transport or diagnostic stops. None is proven here. Do not attribute the early stop to the WORKFLOW race or sharing violations.
2. **Normal-close acknowledgement.** The published guard discards both return values from CloseMainWindow and WaitForExit and ultimately samples HasExited. Record target birth, handle, HWND, owner, action result, waits and independent signals for each request. Distinguish an accepted request from completed process exit. If multiple closers participate, correlate prior delivery while preserving independent verification. No WORKFLOW emergency authority transfers to CORE.
3. **Timestamp after exit.** ReplayGuard records a result-write UTC timestamp. It does not read Process.ExitTime. Inspect the local supervisor separately. Retain the original SafeHandle through signal, exit-code and OS-time collection. Capture the exact exception and API status, then dispose. If time is unavailable, mark it unavailable alongside independent retirement evidence. Never substitute a log or observation timestamp or infer a new action right. Handle disposal, access rights and a stale process object are possibilities only.

No CORE, Snapshot, PitCycle, dashboard or production edits were made.

## Targeted verification and predetermined stress

The unchanged 002IB5B5 guard reproduced E/E for the controlled disappearance before the correction. The corrected positive fixture required two independent C decisions, the exact same posted window and error 1400. Substitution of another disposable form at the second native lookup required a real, distinct owner PID, E/E and an untouched helper. Withholding the post record required E/E despite subsequent exit. The setup barriers live only in private fixture copies. No deadlines, clocks or safety classifications were replaced in the guard under test.

Two early foreign-window setups could not discover a hidden helper through MainWindowHandle. One attempted edit failed to parse and left the old setup in place for the second exercise. Both results are retained without credit. The fixed fixture captures the real HWND in Form.Shown and verifies its native owner and retirement. The first x86 reflection check failed on a PowerShell-wrapped path before publication. The corrected fixture passes a CLR string and verifies the held and reopened file using the actual x86 development DLL. None of these setup results counts as qualification.

[Idle tests](Controller/Test-Idle.ps1) checked both permitted failed opens, a controlled missing name, initial and post-arm preparation, paired handoff, held readers, absent publisher, expired and withdrawn authority, persistent absence, stale and contradictory advertisements, regression, malformed data, immutable command exclusion and rejected offers. The original [Consumed test](Controller/Test-Refusal.ps1) reached exactly one start and one setter, preserved the first seal and refused the reappearing prior request before B. The ordinary Pending case returned C at STOP +3.395 s.

|Isolated publication test|Replacements|Complete reads|Missing|Sharing violations|Longest successive sharing failures|Publish ms, min / median / P95 / max|
|---|---:|---:|---:|---:|---:|---|
|Original replace|200|4,171|532|2,371|37|6.89 / 9.17 / 12.48 / 20.47|
|Corrected rename|200|1,077|0|0|0|1.11 / 2.75 / 3.60 / 6.49|
|Corrected stress|600|1,803|0|0|0|0.88 / 2.35 / 3.39 / 14.54|

Two concurrent readers per wave opened the real current name throughout. Each test started with an initial publication. Counts exclude the initial write and include every read in the measurement loops. Readers required complete data with nondecreasing sequences and multiple distinct versions. Reads depend on writer duration. A reader need not see every intermediate version. No torn or regressing sample occurred. P95 uses nearest rank.

The 11-exercise schedule was saved before execution at `bdfc9d4568bdaee59f0e26de392be28fd2137152`. It ran Unproven, Gone, Foreign, Gone, Foreign, Gone, then three waves of 200 idle replacements, the unmodified Pending, Controller and Peer loss cases, and Consumed. All 11 passed. Zero unexpected stress failures or excluded starts. Every deliberately overlapping pair retained a claim and independently matched both payload identities, signals, OS times and zero active counts.

|Window stress|N|Min / median / P95 / max, ms|
|---|---:|---|
|Pair acknowledgement from origin|6|2,577.17 / 4,043.48 / 4,932.17 / 4,932.17|
|Primary window diagnosis from STOP|6|274.40 / 339.58 / 424.71 / 424.71|
|Later independent final check from STOP|6|3,321.69 / 3,432.57 / 3,443.73 / 3,443.73|

Both guards classified all three Gone cases C, both Foreign cases E and the Unproven case E. Ordinary Pending, Controller and Peer each reached their intended cause and class C at 3.421, 3.530 and 3.483 s respectively. The peer-loss case cannot supply a verdict from the deliberately departed worker.

## Iteration history

The first default profile attempt at `bdfc9d4568bdaee59f0e26de392be28fd2137152` **failed** at Refusals 7. Controller 11/11 and Protection 18/18 passed. Refusals passed six checks before stopping. Its eight remaining checks received no credit. Both of the corrected defects passed in that batch. All 56 inputs were unchanged, and the twelve campaign summaries had zero idle rereads.

NoMetadata entered Replay with metadata absent at positions 19, 50 and 81. The controller had consumed events 1 and 2, then copied observation 4 at sequence 18. The unchanged first-progress limit is 65. Position 81 caused “Recording or advancement mismatch” before the next event scan. The SDK independently wrote rejection 3, RefusedEntry, for sequence 18. The retained failure observation exactly matched the copied observation. No advancing sample or setter was credited. The historical test recognized event-first refusal and acknowledgement expiry but missed this valid sample-first ordering.

The [assertion correction](Controller/Test-Refusal.ps1) is test-only. It requires an exact bound rejection, the unaccepted observation in the original slot, no third consumed acknowledgement, the same requested missing field across consecutive partial Replay samples and the position crossing. It preserves the original assertions on native receipts, workers, errors, zero progress and zero setters. No new exception is accepted for NoStatus. The original failure archive passed this specific check and ten altered variants were refused. Fresh NoMetadata, NoFrame and NoStatus cases passed, with NoFrame independently exercising the sample-first path. Only Test-Refusal.ps1 differed between the two input manifests. The count restarted at zero. No unchanged failed batch was retried.

The second attempt at `ae6de4ead2e2c5f414841170aa0c572aa56d7127` **failed**. Refusals 15/15 passed. Controller 1 reached the fifth controller-loss exercise (Second) but failed before the intended loss. Protection passed 13 checks, then stopped in the first lifecycle case (Session). No expected-negative credit for either. The 56 inputs again matched.

The Wrong refusal pair began about 2.9 s before the two failing pairs and had yet to acknowledge. The origin ticks of the two failing pairs were about 110 ms apart. Four PowerShell workers took 2.20–2.33 s from their respective origins just to reach script entry. The records establish overlap and long start times. They do not identify a particular OS scheduling or resource bottleneck.

|Worker|Self-probe wait, ms|Ready from origin, ms|Evidence at first check after 5 s|
|---|---:|---:|---|
|Second primary|504|4,919|Peer identity visible, reserve.csv missing at fault +5,173 ms|
|Second reserve|529|5,116|Both CSVs eventually contained one row each|
|Session primary|1,235|6,266|Stopped on campaign STOP|
|Session reserve|528|5,931|Peer lost before primary readiness, neither journal created|

No worker exhausted the 1,800 ms identity wait. In Second, the old sequence published ready, entered the process census and checked the peer before writing its first heartbeat. Ready could thus identify a process whose journal did not exist. In Session the missing peer really was late. This was a valid protective stop with class B and no dispatch. Neither failure was a sharing violation or an idle validation failure.

[Controlled workers](PairGuard.ps1) now commit a closed initial binding sample to a new journal before publishing readiness. Arm requires that row **plus two monitoring rows**. The binding sample cannot earn an acknowledgement on its own or replace either monitoring pass. The manual guard path is unchanged. A missing, stale, exited or contradictory peer is still refused. There is no wait for a missing file. The [Ordering fixture](Controller/Test-Startup.ps1) holds both disposable workers immediately after ready until each verifies exactly one row for the other, then requires the original growth and retirement evidence.

The [default offline runner](Controller/Test-Combined.ps1) keeps all three lanes, all cases and their ordering, with a per-batch two-slot Windows semaphore for outer suites that start synthetic guard pairs. A third such suite waits **before** starting its test process, or fails after 180 seconds waiting for lab capacity. The semaphore cannot affect an active fixture or installed session. Startup stress still explicitly runs overlapping pairs. No credit is claimed for sustaining three simultaneous campaign startups. This scheduling change and journal fix restart the count at zero.

Targeted recheck passed the protected Session, all six death stages including Second, and 15 startup cases including Ordering. The fixed 13-attempt startup Stress profile passed all nine acknowledgements and all four intended refusals, with 25 verified worker exits. It included a warm controller and two waves of two simultaneous fresh pairs. No unexpected failures. Acknowledgement took 2,360.23 / 3,997.23 / 4,288.41 / 4,288.41 ms from origin and the 18 successful probe waits took 129.05 / 216.24 / 232.67 / 232.67 ms (minimum / median / P95 / maximum). The deliberately delayed near-boundary probe in Target took 1,669.33 ms. The over-limit case correctly refused. These isolated tests used the staged scripts before the candidate commit. The default combined runs use the committed inputs.

At `87de88a4859aa18d8ace8705b155a5f225fde6ce` the next complete run **passed**. Its 44 suites completed in 474.320 s. Each of 12 controller and refusal summaries had two verified worker exits and zero idle rereads. The next batch **failed**, cancelling the streak. Both batches had identical 56-input manifests.

* Refusals 3 (Missing) failed before the intended B fault. The last idle sample for recording A, sequence 24, was 1,523.30 ms old by the recorded failure. The read succeeded on the first open. There were about 712 ms from permission issue to Armed and 1,406 ms from issue to start intent. Once claimed, the idle advertisement correctly stopped advancing. The controller refused this stale sample before dispatch. Recording A was SKIPPED with no invocation. Both guards confirmed exit. The outer assertion tried to validate a successful A seal and obscured the initiating “Inactive offer” with “Incomplete result”.
* Controller 5 (delayed Replay) observed launcher exit at dispatch +1,110.485 ms after native Replay at +1,036.377 ms. Delivery, transport and both worker exits were verified, but the intended exit-before-Replay observation was absent. That fixture failed. Confirmation of transport alone is insufficient.
* Protection 14 passed 22 of 23 cases. Windows recorded Modern Standby for lid closure at 09:49:48.504 UTC, then exit at 09:55:30.120 UTC on 30 December 2026 (Kernel-Power events 506 and 507). This interrupted the synthetic Pair between recordings. One guard saw controller silence, the other saw changed host context. Both confirmed exit. The gate could no longer bind the original host. This external interruption occurred **after** the first two failures. It cannot explain them. No OS power settings changed.

The timestamps show a third heavyweight workload. Recovery began at 09:47:50.601 while Missing and Lifecycle ran. A fresh recovery process hashed its fixture tree, outside the original two-slot limit. Recovery took 24.89 s. Both Missing workers took over 3.3 s just to reach script entry. The records show overlap and slow execution but do not prove a specific CPU or I/O cause.

The runner now includes recovery in the same two-slot control. [The campaign assertions](Controller/Test-Campaign.ps1) identify a pre-handoff stop before trying to validate a successful A seal. They require both timestamps for delayed cases and report the actual order before checking the rest of the delivery proof. The 784 ms and 1,022 ms stimuli remain independent. The one-second freshness rule, idle sample ownership, exit ceiling and all campaign limits are unchanged. No gaps were filled from later evidence. These are test-only changes.

The isolated replay delay and historical dispatch tests then passed. Missing reached the actual missing playback on B, with two starts, one setter, preserved A seal, playback acknowledgement timeout and verified exits. The isolated lifecycle Pair reached A (successful execution). Fresh qualification started from zero. No previous win was carried forward.

## Combined qualification

From Tools/LalaDevelopmentTools in PowerShell 7.6.9 with the authoritative Release x86 build present, use the same Python interpreter and authorised private 002IB3 archive. Invoke the [default runner](Controller/Test-Combined.ps1) once per batch, on a clean committed candidate.

```powershell
& ./Controller/Test-Combined.ps1 -Python $python -Archive $archive
```

Do not start a replacement batch on failure. Preserve all outputs, check the first failure and issued permissions, correct a demonstrated cause, verify it in isolation and restart the three-run count. One failed suite invalidates the whole invocation. Independent lanes can finish after another lane has stopped. The figures count only complete passed suites per lane. No partial cases contributed. All inputs were checked after each invocation against the corresponding private manifest.

|Attempt|Source|Decision|Wall s|Controller / Refusals / Protection|Result JSON SHA-256|
|---|---|---|---:|---|---|
|1|bdfc9d45|FAIL|431.107|11 / 6 / 18|`7246E5432B7804A70067751BAA7621B27F22A369B446AA46E060641609BBF3B0`|
|2|ae6de4ea|FAIL|276.281|0 / 15 / 13|`F31D3C84E0C4A408EE19F1D987C8BED90BDD277171B6B04EF299A975071A64FE`|
|3|87de88a4|PASS|474.320|11 / 15 / 18|`E9D079F85E498BC5E6B66B49A3C5CD86D7C1309B2612A1DD67C6119B17B2088A`|
|4|87de88a4|FAIL|699.913|4 / 2 / 13|`F8A2A0CA31FA2CCEF2F5330FAF004EF77E77A40312E019C1B4FBCE0FE81C966F`|
|5|daaee6a6|PASS|400.657|11 / 15 / 18|`2D5CA3EFBA5ADD44517BFA5A7B7459F949AB9CC4FAEC7A907A3932A3124961BD`|
|6|daaee6a6|PASS|400.310|11 / 15 / 18|`4E846098E8CE2DF2E5FFC3699E14DEB9B0441A79F41E93AA3601F732A6BA3B25`|
|7|daaee6a6|PASS|400.074|11 / 15 / 18|`CC98A02DDE1B680A441FB77696323E1E3C5CF8E6D986D7018EDAD3AFACD5B010`|

Only runs 5–7 qualify. The default profile within this series was identical. Each run required all 11 controller, 15 refusal and 18 protection suites. The final two-slot offline runner permits up to two simultaneous synthetic campaign or recovery suites. Each campaign still uses two independent workers. It has no impact on their original clocks. No installed workload was run.

|Final run|Intermediate Live s, pair / delayed pair|Pending|Gone|Foreign|Complete idle reads|
|---|---|---|---|---|---:|
|1|16.517 / 16.617|C/C +3.306|C/C +3.348|E/E +3.338|108|
|2|16.578 / 16.695|C/C +3.368|C/C +3.350|E/E +3.362|120|
|3|16.519 / 16.565|C/C +3.335|C/C +3.368|E/E +3.331|132|

The window columns show the two independent outcomes and the later final check in seconds from STOP. Both guards agreed on host and child exits in each case. A confirmed exit cannot remove the E classification. All 36 controller and refusal summaries contained matching worker PID and birth, verified exits on retained handles, zero idle rereads and no collection or shutdown errors. Every Consumed refusal retained the A seal with one start, one setter and no B dispatch. Each complete run independently reached the six controller-loss cases, the eight forwarder cases, all 23 lifecycle cases, 18 exit checks, 12 observation checks, six idle and three startup checks, plus both controlled window tests. The three observation archives held 18 timed exits including the controllers. Both guards agreed on five launcher exits per run across Short, Pair, Exact and Late.

The final series added 600 idle replacements, 360 complete reads, no missing names and no sharing failures, with 1.105 / 1.597 / 2.233 / 5.710 ms minimum / median / P95 / maximum publication time. These are separate from the predetermined isolated stress schedule.

|Attempts|Private 56-input CSV SHA-256|
|---|---|
|1|`0D1BDE94729256A329EE7C0FCBF8F44D82646A7B24F4705F8D9DDC492DC9D8B2`|
|2|`FD5EC1FD78F57CB165FE03E5E2FA423B89829305A23E2F04058621E74E84E393`|
|3–4|`627DEB5E8DB64518CC3FFA233B1F041AEC86848EA7C27E902F70DB807882BB4D`|
|5–7|`53D87EB6D55B9F5AEA6037FD3684CE31AECD7C6DB763BEBF8B01B20243D7AB75`|

The private manifest includes 39,409 fixture and campaign files from 425 directories, including 33 recovery copies, and the recorded standby diagnostic. All 39,410 entries were rehashed successfully. Manifest SHA-256 `DF3749EDD70ED47A7DDD7506B7164BB734B5E08DCABD9CA9C5BEAB602DCA3437`. It references the original local files. Keep the entire private evidence collection with it. Neither the local paths nor the raw process and campaign journals are published.

## Verification and limits

1. **Compilation passed.** Visual Studio MSBuild 18.12.3 rebuilt the isolated development project for .NET Framework 4.8, C# 7.3, Release x86, zero warnings and zero errors. Assembly version 0.6.3.0 is pinned by the controller and holder. The compiled inputs have not changed since the first B6 candidate. The production project and packages are unchanged.
2. **Automated logic passed.** Each complete run includes 18 one-shot scenarios, 15 paired requests, controller and exchange fixtures, independent worker and witness tests, 23 lifecycle cases, startup and exit verification, Snapshot guard and 817 stream splits, and 19 Python regressions. The controlled Gone, Foreign and missing-delivery tests are distinct from ordinary recovery paths.
3. **Static and integration checks passed.** PowerShell parsed 31 scripts. Checked the version pins, immutable seals, evidence identities and deadlines, actual x86 publication with a held reader, project separation, tree scope and input hashes. The Property Snapshot list needs no update. The development delegates have no new, removed or renamed property. No production export, dashboard dependency, Snapshot vocabulary or migration changed.
4. **Manual SimHub runtime was not performed.** All process, playback, SDK and installation doubles were disposable. No allocation or playback authority was used.

The original deadlines remain in force. Each worker has the 1,800 ms identity wait. Unresolved launcher identity has one second and the verified ceiling remains dispatch +2 s. Existing playback entry, SDK return and intermediate Live limits, the 90/120 s budgets, separate permissions and exclusive command consumption remain unchanged. STOP permanently withdraws execution and prevents redispatch. Only the existing six-second recovery period follows. Graceful actions run before +3 s. Verified last-resort action and independent exit checks must complete before +6 s. An unresolved process or contradictory ownership cannot earn a successful classification. A, B, C, D and E still distinguish success, protective closure, autonomous recovery, assistance and unresolved safety respectively. Retain the outstanding claim until protected reconciliation.

Windows rename support and file availability on the installed volume, cold startup variability, file contention from external holders and prolonged operation remain open. Scheduler delays can still cause correct fail-closed decisions. Neither the high-frequency probe nor three short batches qualify endurance. Keep the laptop awake during future tests. Treat any standby interruption as a failed exercise. Owner acceptance and separate authority are needed before protected installed idle checks. Do not dispatch a replay under that scope.

## Candidate hashes

The SHA-256 values below are for the actual laptop inputs. Paths are relative to this document. The manifest also includes the unchanged Snapshot regression inputs. The project file outside the runner's input glob is included here for build provenance.

|File|SHA-256|
|---|---|
|`LalaDevelopmentTools.csproj`|`D4C93FB482EC850A7B37D7E2520C16DF90EFB5A513B309C3B973A1BBD29EB6B2`|
|`../Snapshot/Campaign.ps1`|`298587A9E0708E115D211BDC1C489B497ECF1D5182BE664E8A4C09A7CA21A8E8`|
|`../Snapshot/Probe.cs`|`7E3D566EAE762C5EA427B9A04BCAC3E93FDBF58DBAEB515D05CAAACEF88C0117`|
|`../Snapshot/Protect.ps1`|`A76C60E0BB7EF4B47A0543E4421AD30B511165B3851C8B4F1E3C759FFCDA83C7`|
|`../Snapshot/ReplayGuard.ps1`|`3FAA2A4DFFAEFFA068021BE965C58FF2ADBA4F70D08AD7BA983A0A34D624FD62`|
|`../Snapshot/Run.ps1`|`7C509A1723180157AF1D3D0321622B30E91DA5D462D79125945319DCFAD7EB6C`|
|`../Snapshot/Test-Campaign.ps1`|`D24D2A00AF23E463964932FA7B6E73D94A9EB7E14693658B59CF7EA5DC3BB63A`|
|`../Snapshot/Wait-Transition.ps1`|`63142F71C165D4299D36A6B99E8A7599EA7FCDD6EF2CAFAB24E17A0E89F89AC0`|
|`../Snapshot/campaign.py`|`3B6E48D3D979310DB68F0CA4B039F44818FA732C51640CF322AB6C34F1C4E521`|
|`../Snapshot/first_pass.py`|`10A1FBCDD4A93669ADFA4B5440AD87CD6EEE03EAAD21D6174EF3CB857DFEC305`|
|`../Snapshot/test_campaign.py`|`964E7A7001C1E4FDCE217304B871483D828E9150E146EE63F955923D0EFF3E80`|
|`Controller/Campaign.ps1`|`AEFF4F4EE3D792740D67489DFDEE2EA34C3BE8AEE9A54EEB35DD8127175063B4`|
|`Controller/CampaignSpace.cs.txt`|`C71D6B38CC695628566D34C32DB1762C7E930A0CA9E9E07A05FC5535605A23AF`|
|`Controller/Fixture.cs.txt`|`0C46454CDD953A91FBDDAE361780EBC30A84ADCFB0416B889AE086CA41A40AA4`|
|`Controller/HandoffFixture.cs.txt`|`7F32437837BB88C4CD1A24E0CF7C04F9A75CFEF9709CCCEBD811887D0F8966CB`|
|`Controller/Invoke-Campaign.ps1`|`06824FEDC192A42744C39FEE156C0C8A81EA4265E94C88109A034A55AEA17000`|
|`Controller/Lifecycle.ps1`|`A1A2F57E9FAAC291814E72097DAFDBBA969F877683ECCC78570FFECCABD98578`|
|`Controller/LifecycleFixture.cs.txt`|`AC6BF116FE80B89853907A9945DFA67B0E17DA4941CAE466319EE4CB5AE4694E`|
|`Controller/ProtectedSession.ps1`|`3B60170682F05D67ABA5B301A509646514195E40F6B0441154550AEC0235C1A9`|
|`Controller/Start-Observation.ps1`|`35F11084DABEEB65A0348328B0FE7C3075C753CB42A01FBD173FEDD6698CC65D`|
|`Controller/Test-Campaign.ps1`|`8252526CD57744C2D98C3024B0D041C878D4EA2B3066313B5B03A7CC1D247374`|
|`Controller/Test-Combined.ps1`|`C4C1253D1C9C6A62A2512664FD13BF5DC1E8FCF814BE554B1086DE19E0AD77A3`|
|`Controller/Test-Concurrent.ps1`|`19083D22497FB803BA39DE20C94E501D064B83A878D347E73D76ADC4340382DA`|
|`Controller/Test-Dispatch.ps1`|`628E798FCB43F2F2F47AB4F427F59525060AF514ACC63E5EA826EA3D3FC7C4A1`|
|`Controller/Test-Exit.ps1`|`AAB824DF1DBD386C8F2D4AA6CEB707B4A5F3C518407E500B1502358CC3A129F3`|
|`Controller/Test-ForwardWorkers.ps1`|`0A10459813042227540AE8893211A5E40D5318D7129B6F3F4A5A4541B2AD4201`|
|`Controller/Test-Host.ps1`|`4BF78C971251FF8B6D9786EC31EA37FC30E13C4ED21EE3D36ED10D11CFA0EF63`|
|`Controller/Test-Idle.ps1`|`9BD0EFB870B012409C77594ED350F636988C361A7D4C7B61174D4DAF8FC91E06`|
|`Controller/Test-Lifecycle.ps1`|`BD14C13429FE26D416382929F3488FEDC9AF6D87C753D3DDFCF1155CE8E27545`|
|`Controller/Test-Observation.ps1`|`4DF9BFEE53919381F27955474C0763F0B7DF88BF43BE2AB9566AEE214BFF6D94`|
|`Controller/Test-PollTrace.ps1`|`20AABF931192738F593CAA09E30D9FC64C929EDA1D59E902AA5BF66241A902CE`|
|`Controller/Test-Recovery.ps1`|`4A5AE98C0368049BE9D6598F9990608D78953CDB6B918BCA30D1FD8C0761E376`|
|`Controller/Test-Refusal.ps1`|`7AC41F95F4A0E439F3F5CFD8A918E8FBA03B1C5D7EB21352BA4A4C1A1190F4B6`|
|`Controller/Test-Reliability.ps1`|`BA7F0BD42DE22DC7FFB4F49BDF187AC7B01C04E97C599341BAFA411302A95891`|
|`Controller/Test-Session.ps1`|`161C3492CD21CDC46E7FFF4E79B46CEE1002F9986B2E1E844AB547967E997245`|
|`Controller/Test-Startup.ps1`|`0CCA404DA3ABA120A13B8928F9A7E045D71AE9D55A9D39A70800C62725EBC30A`|
|`Controller/Test-Wire.ps1`|`8D1CF7D81509CB7BBF27A0DF7ACCF4E93CB7A60FAE99A66EB1DA606B55D580A3`|
|`Controller/Test-Witness.ps1`|`4E8356C973F62C49F9FAA4146E6CA3753D7D901216485B3D9E32D27215E5CB77`|
|`Controller/Test-Workers.ps1`|`74D6347A06D14E74AB1A49B59226811D4C04CB8166ABCB4F939D2D0E5E2306D4`|
|`Controller/Watch-Forwarding.ps1`|`6F09A8A9C8025CE8BB4E0B199039BD170E3FB5D85789D92FA831CAA95F612A5F`|
|`Controller/WindowsExchange.cs.txt`|`865A4F828573A29F651DE80B7E62DEB8CE97CBEA91A2289F5BB1DB124BB76191`|
|`Controller/WitnessIdentity.ps1`|`FCC28CA2C2B5CD927A21D019CE686BC4AB0A646B3B4230BB8294331B8494E44C`|
|`Controller/pair.json`|`256B9E968E6B2A39A1EEFED78598945F990BD06BCAB30789CD0B76514D7D9FAD`|
|`Controller/single.json`|`70870F6FFEFF682903EC6BC59CDC1AE7587980B37069AF44814D2C4403117E33`|
|`Forwarding.ps1`|`0FDC051FEE30640039D937E9AA26DACD876639EB7F357388F3EBBC2AE7A8F6F8`|
|`IdlePublisher.cs`|`A05FFB7298DFF17EBD6EA380035BBC53D9CE8D392028C4EF03805AC9D2C36962`|
|`LalaDevelopmentTools.cs`|`8236FFFCA44D124B0A811B17F057C50F1046BEBDCF4D791A001AFD3CCF0E1970`|
|`LegacyFixture.cs.txt`|`A9EF5535AEECEE4B2750E7AA657063C07034012AF6C5F514888B05BE89EC550D`|
|`LiveTrial.cs`|`94A6F51133461DD4D03AC4A072FBA96FD44D66C5C4D232A3DB13D12D46C8464B`|
|`Observation.cs`|`AB176F306394879345E83D682BE1BA744A12B982D6EC2A4FD66D681BCE1E55F2`|
|`PairGuard.ps1`|`FE517F632F1375EAF0C3A06608FA62456ECFF45A665F9E62541ABA6AFF79EFBE`|
|`PairState.ps1`|`B62D482EE975181DC222FD85458949FF3575BDD5E70AD92691B0E0B11DB5931F`|
|`Test-Offline.ps1`|`CF6F30A08CBA5CC072AB1E331BAF5896412BD7AAA539E3AFE85A89D0B48747A9`|
|`Test-PairGuard.ps1`|`FC69676ECAF51ED7FA4FD741A68C47F4FB1A7872BD1C5F5A39D6874D486F83AC`|
|`TransportProbe.cs`|`E4D86D88FAA062FC44963AA34B837ECA358B46616CBDF86A1EC296911E45C049`|
|`TrialExchange.cs`|`C888C37E117CAEE3F1AFEE7BD4C46A38AF6C1399D795F9D09F547A3056D199DA`|
|`bin/002IB5B6/Release/LalaDevelopmentTools.dll`|`74ED2823AD479CDEC68B3B40C7186CA414DED75F701181D13E175F8A2A9C7550`|
