# WORKFLOW 002IB5B5 — Independent Guard Startup Reliability Correction

[002IB5B6 follow-up](Reliability_002IB5B6.md) · offline PASS 3/3. This page retains the original partial acceptance and failed-run evidence.

**OWNER REVIEW · Laptop · existing WORKFLOW conversation · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · offline only**

**Startup fixtures and stress passed. Combined qualification failed, 0/3. Hold installed idle qualification.** Batch one passed. Batch two failed during normal window closure after controller loss in the Pending lifecycle case. Both guards had already started. A separate targeted Consumed execution exhausted the existing idle reread. No retry or third batch.

Source `840e369b3c561cb28cce8d1b9505d45cfbdf8a94` on `codex/881-workflow-002h-laptop`. Development Tools 0.6.2.0. No changes to installed software, production plugins, packaging, dashboards, Snapshot lists, Windows settings or logging configuration.

## Failure reconstruction

[Accepted witness checkpoint](Witness_002IB5B4.md) `c08f5938ea56a6217e0ddf4eb02d44dc8cd62f31` contains the unsuccessful Consumed fixture. The archived copy of Forwarding.ps1 matched that version. The fixture used a host double and did not start the process witness. The primary worker's asynchronous self-probe failed to signal inside [the original wait](https://github.com/Lalabot77/LalaRaceAssist/blob/c08f5938ea56a6217e0ddf4eb02d44dc8cd62f31/Tools/LalaDevelopmentTools/Forwarding.ps1#L82-L96). Reserve was ready but saw no primary by the peer check. Its first census at origin +5.370 s had no extra process. Primary requested normal closure at +5.443 s. The host double closure records at +5.502 and +5.559 s did not prove either worker's own exit. At +5.867 s the controller recorded STOP. The initial result was SKIPPED, with zero invocations, no dispatch and no permission. Its SHA-256 is `4037C8106E91FFFE0D4B811301F79A45440D82A6EBDCB110D433E0E1A4C6F1BD`.

Two findings have different levels of certainty.

* **Startup** failed at the bounded self-probe wait. The archive has no internal stage timestamps. It cannot distinguish asynchronous scheduling, a provider stall, parent lookup, image access or hashing. No natural overrun recurred during the comparative measurements. A controlled hold between key construction and query completion reproduced the exact timeout and recorded the last completed operation. That injection cannot identify the historical operation.
* **Lost ownership** is explained by the old [Arm return path](https://github.com/Lalabot77/LalaRaceAssist/blob/c08f5938ea56a6217e0ddf4eb02d44dc8cd62f31/Tools/LalaDevelopmentTools/PairGuard.ps1#L57-L81). On a throw the array of already-created workers never reached the caller. A reserve creation exception could also interrupt the array's construction. Shutdown then failed with “Worker exit unverified” and the fixture threw before writing its normal summary. Neither that error nor the absence of a ready file established a live worker.

## Measured startup work

Six fresh Windows processes per variant ran as waves of two then four. Each repeated its probe on the same initialized runspace. All 36 probes completed. The keyed read uses a local client-only Win32_Process instance to address the exact Handle. It still obtains the full CIM row. These are small local measurements, with no assertion of a worst-case bound or a cold OS cache.

|Self-probe method|First handle to CIM return, ms|Warm handle to CIM return, ms|First submit to finish, ms|
|---|---|---|---|
|Original PID filter|141.27 / 152.90 / 193.04|99.95 / 106.11 / 130.95|165.08 / 185.68 / 238.77|
|Exact Handle key|127.86 / 134.56 / 158.43|69.36 / 72.43 / 92.69|154.58 / 173.81 / 198.09|
|Projected query|153.44 / 158.86 / 163.21|116.36 / 122.71 / 146.03|180.51 / 184.99 / 194.86|

Columns give minimum, median and maximum. The original first query interval, including cmdlet activation, dominated the asynchronous path. Original submit to runspace entry took 4.29–17.75 ms and hashing took 2.41–3.90 ms. The [keyed self-query](https://github.com/Lalabot77/LalaRaceAssist/blob/884ff9832f19d7b2efb017b4ad4d71932b376143/Tools/LalaDevelopmentTools/Forwarding.ps1#L90-L192) reduced the measured median time including key creation. The actual forwarding proof still uses the existing filtered command, with a separate runspace in each worker.

The self-test compares PID and process birth, CIM creation time, session and executable path against the pinned process, requires parent birth and command data and hashes the verified image. Launch order, local serialization warm-up and the original single `WaitOne(1800)` are unchanged. There is no second wait or late admission. A timeout snapshots the last observed completed async stage. Worker diagnostics are published after the protective action. Failure to collect a valid record prevents a successful controller verdict.

## Ownership and shutdown

1. [Arm](https://github.com/Lalabot77/LalaRaceAssist/blob/884ff9832f19d7b2efb017b4ad4d71932b376143/Tools/LalaDevelopmentTools/PairGuard.ps1#L60-L123) records the process immediately after each creation in caller-owned storage. It retains the original SafeHandle with PID and UTC creation ticks before attempting the next worker. A bounded atomic creation record is independent of readiness. A throw preserves the partial set and the original error. Both growing journals and the existing health checks are still required.
2. [The outside holder](https://github.com/Lalabot77/LalaRaceAssist/blob/884ff9832f19d7b2efb017b4ad4d71932b376143/Tools/LalaDevelopmentTools/Controller/ProtectedSession.ps1#L36-L54) independently binds published workers by PID, creation time and campaign job membership on its existing watch loop. It does not need a ready signal. No extra dispatch, worker termination or recovery authority is granted. If the controller disappears before publication or a worker dies before outside binding, unavailable proof stays unresolved. The holder continues its existing payload protection.
3. [STOP and collection](https://github.com/Lalabot77/LalaRaceAssist/blob/884ff9832f19d7b2efb017b4ad4d71932b376143/Tools/LalaDevelopmentTools/Controller/Campaign.ps1#L800-L909) distinguish the controller error, the individual worker fault, closure result, collection errors and actual worker termination. A failed pulse during an existing abort cannot skip exit collection. A retained handle must signal and the OS exit time must follow creation. No PID lookup replaces a controller pin. A missing role stays unverified. Host-double exit, missing readiness and thrown exceptions cannot stand in for signal evidence.
4. The [holder's terminal record](https://github.com/Lalabot77/LalaRaceAssist/blob/884ff9832f19d7b2efb017b4ad4d71932b376143/Tools/LalaDevelopmentTools/Controller/ProtectedSession.ps1#L154-L204) retains both exit observations and secondary errors separately. [Recovery](https://github.com/Lalabot77/LalaRaceAssist/blob/884ff9832f19d7b2efb017b4ad4d71932b376143/Tools/LalaDevelopmentTools/Controller/Invoke-Campaign.ps1#L88-L119) requires distinct identities, matching creation, signal, exit time and status from both observers even when timed evidence failed. Missing proof keeps the claim. The existing job, payload drainage, independent lifecycle, restart and inventory gates still apply. A recovered failure remains failed.

Published startup records are capped at 16 KiB each. Private worker records use a common Stopwatch frequency and origin, plus OS UTC birth and exit stamps. They separate controller request, Start-Process return, pin, worker script entry and load, host binding, exchange setup, self-query stages, publication and acknowledgement. Time to script entry includes OS scheduling and PowerShell startup. Thread CPU time and internal Windows provider latency are unavailable. Async submission, caller warm-up and the wait overlap. Do not add those intervals together.

No changes to the independent witness, file exchange, permission scope, transport, SDK or playback deadlines. The unresolved and verified launcher limits remain one second and two seconds respectively. The 90/120 s budgets, intermediate Live limits and irreversible STOP remain in force. Graceful recovery runs to STOP +3 s. Emergency action and payload exit verification end at +6 s. Infrastructure evidence collection cannot extend those limits. No retry or continuation.

## Isolated Windows verification

[Target profile](Controller/Test-Startup.ps1) passed twice during development, including the final source before commit. The fixture edits only disposable worker copies. Each target pass launched 27 workers in 14 attempts, including the outside observation of controller loss. Six acknowledged pairs retired under deliberate abort. Eight adverse scenarios never admitted a pair. The 13 controller summaries and the outside loss proof verified all created workers. All 14 synthetic claims remained present. The file-backed host is a test double. The separate [protected session](Controller/Test-Session.ps1) also matched independent worker exits under real Windows job protection with disposable binaries.

|Final targeted case|Recorded outcome|
|---|---|
|Normal|Primary and reserve ready in 1,042.10 and 992.61 ms from their requests. Both growing journals required.|
|Discovery, CIM, image, hash|Injected 140 ms at each boundary independently. Corresponding measured intervals 168.32, 263.98, 148.73 and 146.33 ms. Each pair acknowledged.|
|Delayed asynchronous completion|Primary finished at wait +1,664.50 ms and signalled. A distinct hold past the deadline stopped at the key-to-query boundary. The 1,800 ms wait returned false at +1,805.64 ms including scheduling. No primary readiness or later credit.|
|Primary, reserve, both|The named initialization failures survived in the worker records. No acknowledged pair.|
|Partial|Reserve creation refused. Primary was still pinned, signalled and verified. The reserve remained absent and unverified. The creation error survived alongside the separate shutdown failure.|
|Publication|The reserve completed its probe but failed the atomic readiness publication and remained unready.|
|Peer|Reserve exited with code 37 before publication. The controller verified its exit on the retained handle and withdrew the pair.|
|Controller|A separate observer pinned both workers before intentional controller exit 37. Both workers protected the fixture and exited. The observer retained both exit stamps without a successful Arm return.|

Seven dispatch regression groups passed. The separate protected session passed class C, preserving the claim and the intended forwarding failure. Exit proof, cleanup and the original cause are checked independently.

### Consumed and Windows contention

An early targeted Consumed exercise reached the required inactive offer with the consumed prior request, one start, one setter, first seal intact and two verified exits. Summary SHA-256 `1624B988C5EA58F3809A22F870CB89B38B5657BB704CFF93F4E97E0E36D9FE30`.

**A later targeted Consumed exercise failed.** Both guards were acknowledged and A reached SdkCleared. At dispatch +16.027 s the controller stopped with IncompleteEvidence during the intermediate idle read. The open of idle.json and its one permitted reread both reported HRESULT `0x80070020` (sharing violation). The second attempt began 5.66 ms after the first recorded error. Five rereads were recorded in total across the run. There was no B dispatch. Both guard exits were verified and the claim remained. The refusal assertion rejected this unrelated cause. No negative-test credit, automatic rerun, file-exchange edit or timing adjustment. Summary SHA-256 `D11400192B5FB84F1F9D3B31BFE49B7F8CCD9E1D965604FB1BCF559B93E6F356`. The owner of the conflicting share is unknown.

The independently required combined profile starts its own count at zero after startup stress. Its first Consumed exercise reached the exact intended refusal on the frozen candidate. Summary SHA-256 `97EDC202A26B00CEF77B43D507F4AC7ACC094E415EDB8AA6FB525C37509168EF`. That result leaves the separate Windows availability risk open.

## Predetermined stress profile

The [profile source](Controller/Test-Startup.ps1) and its private schedule were fixed before the stress run. Three consecutive fresh controllers each launched a pair. One warm controller launched two further fresh pairs. Two waves of two concurrent controllers each started four workers. Lastly four isolated controllers exercised primary failure, reserve failure, partial creation and reserve publication failure. All workers used new PowerShell processes. This represents local startup concurrency, without a system reboot, cache flush or endurance claim. Profile SHA-256 `6A76F1DC1F760F707E87472958AACB575473EEFA20748A81B4A3A6D3029269DC`.

**13 attempts, 9 acknowledged pairs, 4 expected refusals, zero unexpected startup failures.** Of 26 planned roles, 25 processes were created. Two injected faults preceded self-probe, 23 signalled, 22 published readiness, one publication failed and one process was intentionally never created. Four ready peers belonged to refused pairs. All 25 created workers had verified exits. All 13 synthetic claims remained for reconciliation. No exclusion of slow or failed attempts.

|Pair type|Origin to controller acknowledgement, ms|
|---|---|
|Fresh consecutive|2,422.5 / 2,157.6 / 2,214.5|
|Same controller, successive fresh pairs|2,350.7 / 2,188.5|
|Concurrent wave 1|2,679.3 / 2,602.7|
|Concurrent wave 2|2,555.3 / 2,479.1|

All reached stages follow. Columns report milliseconds from the first named event to the second. The median averages the two middle values when needed. P95 is the nearest rank. A missing stage on a failed path contributes no fabricated duration. The closed timestamp is the protective decision after the fixture's deliberate stop. It is distinct from the later OS exit.

|Interval|N|Min / median / P95 / max, ms|
|---|---:|---|
|arm failure from origin|4|55.64 / 1079.20 / 1305.34 / 1305.34|
|requested returned|25|10.24 / 25.23 / 30.37 / 33.14|
|returned pinned|25|0.03 / 0.04 / 3.39 / 3.88|
|returned entry|25|308.78 / 348.47 / 544.85 / 562.89|
|entry loaded|25|61.74 / 71.44 / 137.25 / 142.26|
|loaded bound|25|62.27 / 81.54 / 137.23 / 139.66|
|bound protection|25|16.93 / 21.13 / 28.69 / 32.19|
|protection exchange|25|181.34 / 219.87 / 413.52 / 424.40|
|exchange providerStart|23|10.48 / 12.03 / 14.51 / 17.81|
|providerStart runspaceCreate|23|0.98 / 1.17 / 1.78 / 2.03|
|runspaceCreate runspaceLoaded|23|26.35 / 31.59 / 45.55 / 49.44|
|runspaceLoaded submit|23|6.91 / 7.96 / 11.59 / 12.02|
|submit submitted|23|1.64 / 2.87 / 16.23 / 16.71|
|submitted waitStart|23|26.72 / 32.83 / 41.60 / 43.45|
|submit scheduled|23|3.45 / 4.61 / 17.73 / 18.11|
|scheduled lookup|23|0.40 / 0.45 / 0.54 / 0.63|
|lookup found|23|1.04 / 1.18 / 2.17 / 2.20|
|found handle|23|0.74 / 0.88 / 10.43 / 10.75|
|handle key|23|27.75 / 37.76 / 51.52 / 61.15|
|key cim|23|90.89 / 104.78 / 123.23 / 198.94|
|cim parent|23|2.13 / 2.67 / 3.32 / 4.39|
|parent identity|23|2.04 / 2.26 / 3.51 / 4.67|
|identity image|23|3.35 / 3.82 / 4.66 / 6.52|
|image hashed|23|2.43 / 2.60 / 4.87 / 5.13|
|hashed finished|23|2.03 / 2.30 / 3.91 / 4.57|
|submit finished|23|145.58 / 162.43 / 212.45 / 286.99|
|waitStart waitEnd|23|116.72 / 129.88 / 163.21 / 235.75|
|waitEnd collected|23|1.30 / 1.43 / 2.06 / 2.09|
|collected providerReady|23|13.31 / 14.91 / 17.17 / 17.29|
|providerReady publishing|23|3.59 / 4.18 / 4.92 / 5.03|
|publishing ready|22|3.13 / 3.53 / 4.45 / 4.87|
|requested ready|22|913.99 / 1131.80 / 1396.20 / 1473.05|
|origin ready|22|927.16 / 1165.03 / 1426.67 / 1527.54|
|requested closed|25|778.56 / 2300.36 / 2728.10 / 2733.27|
|ack from origin|9|2157.63 / 2422.47 / 2679.32 / 2679.32|
|ready observed|18|1126.29 / 1166.04 / 1242.37 / 1242.37|

Most elapsed time before script entry was spent in process scheduling and PowerShell startup. Exchange initialization was the largest measured in-script step outside the self-test. Within the asynchronous probe the keyed CIM call was slowest. Controller observation includes waiting for journal growth after readiness. None of those wider startup intervals are the 1,800 ms provider wait.

## Combined qualification from zero

The unchanged [default profile](Controller/Test-Combined.ps1) ran in PowerShell 7.6.9 on Windows with the same Python interpreter and retained 002IB3 archive. The controller, refusal and protection lanes ran concurrently. The protection lane now ends with normal, partial and failed primary startup cases. Previously accepted checks remain required. The exact 54 inputs were checked before and after each batch and independently rehashed.

|Run|Duration|Controller|Refusals|Protection|Result|Consecutive|
|---|---:|---:|---:|---|---|---:|
|1|325.176 s|11/11|15/15|16/16|PASS|1|
|2|321.382 s|11/11|15/15|13 passed, 14 failed, 15–16 unreached|FAIL|0|
|3|—|—|—|—|Withheld after failure|0|

Each batch passed the exact Consumed predicate, 18 single and 15 paired logic scenarios, exchange handoff and retirement, 18 exit checks, 12 witness checks, 817 stream splits, 19 Python regressions, recovery gate negatives and six controller-loss exercises within the controller lane. Paired intermediate Live times were 16.781 and 16.450 s, then 16.519 and 16.532 s. Each batch recorded 11 bounded idle rereads across the controller and refusal summaries. The 12 campaign worker pairs per batch all acknowledged and had both exits verified without a shutdown or collection error. Other independent fixtures have their own verdicts. The first batch also passed all 23 lifecycle cases, six idle checks and three startup cases. The second passed 22/23 lifecycle cases and stopped the protection lane. No isolated result substitutes for the missed checks.

|Campaign summaries|Request to worker ready, ms|Self-probe wait, ms|Pair acknowledgement from origin, ms|
|---|---|---|---|
|Run 1|978.61 / 1,430.42 / 1,781.40 / 1,793.04|121.47 / 153.37 / 225.94 / 295.58|2,205.17 / 2,822.46 / 3,054.15 / 3,054.15|
|Run 2|990.18 / 1,683.46 / 1,959.33 / 1,971.90|118.89 / 145.76 / 179.18 / 206.33|2,207.86 / 2,918.17 / 3,312.70 / 3,312.70|

Each row gives minimum, median, P95 and maximum for 24 worker observations and 12 pair acknowledgements. The provider wait covers only its original async completion check.

### Protection 14, Pending

[Pending](https://github.com/Lalabot77/LalaRaceAssist/blob/884ff9832f19d7b2efb017b4ad4d71932b376143/Tools/LalaDevelopmentTools/Controller/Test-Lifecycle.ps1#L55-L78) exits the fixture controller with status 37 immediately after starting the child and before publishing the launcher receipt or ending the dispatch. Both guards saw controller exit. The original host and child were separate disposable processes. The expected class is C, autonomous emergency recovery. The [verdict check](https://github.com/Lalabot77/LalaRaceAssist/blob/884ff9832f19d7b2efb017b4ad4d71932b376143/Tools/LalaDevelopmentTools/Controller/Test-Lifecycle.ps1#L212-L258) correctly rejected E, unresolved safety. CampaignSpace and Lifecycle in both Pending fixture copies were byte-identical to the accepted sources.

|Evidence|Run 1, C/C|Run 2, E/E|
|---|---:|---:|
|Primary and reserve self-probe waits|169.00 / 149.84 ms|196.51 / 190.95 ms|
|Ready from origin|1,784.82 / 1,766.51 ms|2,017.84 / 2,054.29 ms|
|Pair acknowledged from origin|3,111.16 ms|3,275.16 ms|
|Dispatch intent from origin|3,162.14 ms|3,326.68 ms|
|STOP from origin|3,438.67 ms|3,661.06 ms|
|Reserve posted normal host close from STOP|210.71 ms|216.61 ms|
|Host closing event from STOP|210.77 ms|216.64 ms|
|Host message loop returned from STOP|216.48 ms|223.52 ms|
|Primary host action from STOP|busy at 207.47 ms|refused 0 window changed at 270.77 ms|
|Primary and reserve observed original exit from STOP|276.72 / 278.56 ms|344.62 / 336.86 ms|
|Emergency child termination requested from STOP|reserve at 3,037.81 ms|primary at 3,056.68 ms|
|Both observed child exit by|3,085.62 ms|3,111.38 ms|
|Primary and reserve final checks from STOP|3,345.68 / 3,347.02 ms|3,369.19 / 3,361.83 ms|

[The host marker](https://github.com/Lalabot77/LalaRaceAssist/blob/884ff9832f19d7b2efb017b4ad4d71932b376143/Tools/LalaDevelopmentTools/Controller/LifecycleFixture.cs.txt#L23-L37) records return from the Windows Forms loop. The actual host OS exit in batch two was 10.74 ms **after** the primary refusal journal's UTC stamp. Both independent lifecycle records agreed on the original and child PID, birth, signalled handles, OS exit times and zero active members. The child fixture recorded birth alone. The guards reported drained but unconfirmed, with both results `exit=False` and the claim retained. Those flags describe the protection verdict. No surviving fixture process was seen at postflight.

[Request](https://github.com/Lalabot77/LalaRaceAssist/blob/884ff9832f19d7b2efb017b4ad4d71932b376143/Tools/LalaDevelopmentTools/Controller/CampaignSpace.cs.txt#L209-L233) serializes individual actions. It validates window ownership twice around simulator and binding checks. There is no common successful-post flag for normal closure. “window changed” means the second lookup returned zero or a different owner. [The primary](https://github.com/Lalabot77/LalaRaceAssist/blob/884ff9832f19d7b2efb017b4ad4d71932b376143/Tools/LalaDevelopmentTools/Controller/Lifecycle.ps1#L164-L216) still observed a living process in the catch and refused branch 0. [Shared uncertainty](https://github.com/Lalabot77/LalaRaceAssist/blob/884ff9832f19d7b2efb017b4ad4d71932b376143/Tools/LalaDevelopmentTools/Controller/CampaignSpace.cs.txt#L91-L93) then prevented confirmation by either worker. Reserve reported “unresolved after bounded closure”. The six-second deadline was not exhausted.

The ordering is consistent with a peer's accepted close destroying the window before the process signalled. The second native return, owner value and handle history were not journalled. This does not prove a benign disappearing window or exclude conflicting ownership. A later signal cannot retroactively authorize the disputed action. This is a post-dispatch host closure decision, outside guard initialization. No lifecycle predicate or expected class was changed.

## Verification and decision

* **Compilation PASS.** Visual Studio MSBuild 18.12.3 rebuilt the unchanged Release x86 development assembly with .NET Framework 4.8 and C# 7.3, zero warnings and zero errors. Rebuild and fixture DLL SHA-256 `56C68C00E34FE0CEBFCE994875A45150A638975BB1EAA9DA87DAC74A3A506637`.
* **Automated logic FAIL overall.** Startup Target and Stress passed. The targeted sharing failure and the second combined batch are retained. Consecutive clean count 0/3.
* **Static integration PASS.** All 30 PowerShell scripts parsed. Only the external development scripts, fixtures and documentation changed. The production project and packaging remain unchanged. Property Snapshot list reviewed. No new properties, registrations, types, groups or destination changes. No migration applies.
* **Manual installed SimHub runtime NOT PERFORMED.** No runtime allocation, installation, playback, production change or merge.

**Decision requested.** Review the bounded startup change separately from combined qualification. Keep installed idle qualification on hold. Scope a separate offline review of concurrent normal closure, including both window lookups, actual owner and last error where available, prior successful post, pinned process signal and exit correlation. Test peer loss before and after a post, refused or blocked closure, missing or replaced windows, unrelated owners, PID reuse and the unchanged +3/+6 s boundaries. Never turn contradictory ownership into permission. Independently investigate idle publication contention under the existing bounded reader. Any correction requires a fresh series from zero.

Windows endurance remains OPEN. 002IB remains unqualified. Unattended operation, 002J and 003 remain on HOLD. The next independent WORKFLOW number remains 003. Retain both branches, worktrees, draft [#1021](https://github.com/Lalabot77/LalaRaceAssist/pull/1021), accepted candidates, this conversation, prior records and all private evidence.

## Integrity record

Raw records stay private. The manifest covers 12,147 files across 80 evidence roots and retained synthetic campaign copies, including 12 recovery copies. Its hash records the local capture and verification. It does not guarantee future retention of temporary storage.

|Record|SHA-256|
|---|---|
|Private manifest|`95C2137C5FCFB530F0633E7DE3AA5902DF221617B21E13057AB864E600D793D8`|
|Both input inventories|`B67292712AF7314B21ADFD32E2424C0A62FE6BAC6653A84794128D4FB17573B2`|
|Run 1 result|`50EAAC93B813565EA03EE00863B7F01CC35F1934CACD08C4BA1038C8A54FF388`|
|Run 2 result|`86AEB8C884396B529AA4A4FA31BFE443F0DFA541173754664CF6A7FD1B22250C`|
|Run 1 witness|`73152D90BB39707957D825F5E7158ADF04FBFE87C7D19B062947BD8270AEE150`|
|Run 2 witness|`AA3101E772D1BB79B1E9DB37FC347BF3C1E18777036A28BFE86717C5391655D5`|
|Failed lifecycle output|`8E7CE6FB8C0E999E2CECF656ABD2B1158D067513FAB422AD8D6FC6A00446C1BE`|
|Pending primary, run 2|`C039CF5CF11EBDE68503C9B3960D968630999A79DB6101CB8FAE87FCA06FAF7B`|
|Pending reserve, run 2|`ABA95583BEE81E20CC7124F6D15493E5F9C05F89411CA7CB6F3D33CECD65D44F`|

### Candidate scripts

SHA-256 over the Windows working files used for verification. The full input inventory also covers the existing Snapshot regression inputs.

|File|SHA-256|
|---|---|
|Controller/Campaign.ps1|`1D45B40363E54AD4FDE84EAA8A5B4E126981642C7D0B4B2134D3D667D2B2BC55`|
|Controller/Invoke-Campaign.ps1|`06824FEDC192A42744C39FEE156C0C8A81EA4265E94C88109A034A55AEA17000`|
|Controller/Lifecycle.ps1|`777C69D97AD837BA728FC1453D4B3B51FEEF079E3F9F66A23971923343129B89`|
|Controller/ProtectedSession.ps1|`99B1838B845A41D9425510976F1B935B41FAAF1AC12A0C2D90188188778EF324`|
|Controller/Start-Observation.ps1|`35F11084DABEEB65A0348328B0FE7C3075C753CB42A01FBD173FEDD6698CC65D`|
|Controller/Test-Campaign.ps1|`B2D2E0577A4086891B5984E1DCA8960C0E142EDF19B12AF50E035EA499D3EAF7`|
|Controller/Test-Combined.ps1|`CAEA021AD2557A47B61664D015006142AF9CCC820C75779AA1A12D1F8D841748`|
|Controller/Test-Dispatch.ps1|`22280254427D555176CD1AE07908BB627255A02A37012ED0ABCAF45E53FCA9A8`|
|Controller/Test-Exit.ps1|`AAB824DF1DBD386C8F2D4AA6CEB707B4A5F3C518407E500B1502358CC3A129F3`|
|Controller/Test-ForwardWorkers.ps1|`0A10459813042227540AE8893211A5E40D5318D7129B6F3F4A5A4541B2AD4201`|
|Controller/Test-Host.ps1|`4BF78C971251FF8B6D9786EC31EA37FC30E13C4ED21EE3D36ED10D11CFA0EF63`|
|Controller/Test-Idle.ps1|`7AB9E9A3C62F230EFAA2D4DBEEE46CF15758AE591F64D686FE1AFCE702713CED`|
|Controller/Test-Lifecycle.ps1|`BD14C13429FE26D416382929F3488FEDC9AF6D87C753D3DDFCF1155CE8E27545`|
|Controller/Test-Observation.ps1|`4DF9BFEE53919381F27955474C0763F0B7DF88BF43BE2AB9566AEE214BFF6D94`|
|Controller/Test-PollTrace.ps1|`20AABF931192738F593CAA09E30D9FC64C929EDA1D59E902AA5BF66241A902CE`|
|Controller/Test-Recovery.ps1|`266576D52F114A75F9962D3D619F62C69F9F17B3176AF8107162C347E211C64E`|
|Controller/Test-Refusal.ps1|`FAEA9955307F8A000B7A92885F825B8FADD773AD5C52B32429C6FD37502D26DD`|
|Controller/Test-Reliability.ps1|`BA7F0BD42DE22DC7FFB4F49BDF187AC7B01C04E97C599341BAFA411302A95891`|
|Controller/Test-Session.ps1|`1A5C718CE93E4CAF41CA956D15383FBB49A27950EA65A6C6BD3E12A6ACB9A336`|
|Controller/Test-Startup.ps1|`52AACA3000C3CFB1862F43B2BCE86E4AD003B147EEDACA92FDF06B53D33622EE`|
|Controller/Test-Wire.ps1|`E4EDEA913F56105C56722B0DAD0A1A3529313D8F8E775FB49A2B83A4C5364CD5`|
|Controller/Test-Witness.ps1|`4E8356C973F62C49F9FAA4146E6CA3753D7D901216485B3D9E32D27215E5CB77`|
|Controller/Test-Workers.ps1|`74D6347A06D14E74AB1A49B59226811D4C04CB8166ABCB4F939D2D0E5E2306D4`|
|Controller/Watch-Forwarding.ps1|`6F09A8A9C8025CE8BB4E0B199039BD170E3FB5D85789D92FA831CAA95F612A5F`|
|Controller/WitnessIdentity.ps1|`FCC28CA2C2B5CD927A21D019CE686BC4AB0A646B3B4230BB8294331B8494E44C`|
|Forwarding.ps1|`0FDC051FEE30640039D937E9AA26DACD876639EB7F357388F3EBBC2AE7A8F6F8`|
|PairGuard.ps1|`CF1659358F39E4C552CB91E499D30390648D77279333B9D8A790A8D50C8D62E6`|
|PairState.ps1|`B62D482EE975181DC222FD85458949FF3575BDD5E70AD92691B0E0B11DB5931F`|
|Test-Offline.ps1|`D0CDD1CCFC15022D3EDA47E6F115EEE9F452337AE1E49BCB1F4B907614F53648`|
|Test-PairGuard.ps1|`FC69676ECAF51ED7FA4FD741A68C47F4FB1A7872BD1C5F5A39D6874D486F83AC`|
