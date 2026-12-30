# Lala Development Tools

**[002IB6A permission-free idle](Idle_002IB6A.md) · OWNER REVIEW · offline PASS 3/3.** Candidate `4c0954d8` adds an explicit zero-recording profile. Normal closure requires five continuous seconds independently proven by each worker. No installed runtime. Retain the qualified 0.6.3.0 rollback. The earlier results below remain version-specific.

**[002IB5B6 concurrent shutdown and file availability](Reliability_002IB5B6.md) · accepted rollback · offline PASS 3/3.** Development Tools 0.6.3.0 replaces only the idle advertisement using a flushed sibling and an atomic Windows rename. Both guards require proof of a successful WM_CLOSE post before treating a vanished HWND as expected and still prove exit independently. Keep the controller, guards, witness, holder and DLL together. Retain the [002IB5B5 evidence](Startup_002IB5B5.md). [002IB6 installed idle assessment](Installed_Idle_002IB6.md) blocked before deployment. The qualified controller issues a recording permission immediately after guard readiness. Windows endurance remains open.

**[002IB4 supervised singles](Protection_002IB4.md#supervised-spielberg-runtime) · first FAIL with late Replay in the surviving launcher, second PASS with automatic return.** Both recovered. No allocation remains. Hold further runtime for protection review.

**Internal development only · [WORKFLOW 002IB4](Protection_002IB4.md) · [previous supervised single](Qualification_002IA.md#002ia1-supervised-spielberg-qualification).** Version 0.7.0.0 supports permission-free idle, the pinned single and the fixed Spielberg then Zandvoort pair. The separate DLL starts disarmed. Each recording requires its own controller permission. Only the controller dispatches the CLI. Retain the [manual pair](Qualification_002H.md) and 0.5.1.0 evidence separately.

Background in the preserved studies [002](https://github.com/Lalabot77/LalaRaceAssist/blob/287364c9425024614d4f991dee89ef38d09bca34/Docs/Internal/Audits/Replay_Workflow_002/README.md) · [002A](https://github.com/Lalabot77/LalaRaceAssist/blob/824ac5ceadbe69e63869432978dd5434b538dd7b/Docs/Internal/Audits/Replay_Workflow_002/Control_002A.md) · [002B](https://github.com/Lalabot77/LalaRaceAssist/blob/cef59313edf50845681442f9f516149206d404a8/Docs/Internal/Audits/Replay_Workflow_002/Installed_002B.md) · [002C](https://github.com/Lalabot77/LalaRaceAssist/blob/2d42a68839d16b876ffcc86edd7478b02e6527f7/Docs/Internal/Audits/Replay_Workflow_002/Design_002C.md). 002F authorises experimental public SDK reads without transport writes. See the [observation contract](../../Docs/Subsystems/Developer_Tools/Development_Plugin.md) and [UKSIM evidence](../../Docs/Reviews/2026-12-25_Workflow_002D/README.md).

[WORKFLOW 002I](Controller_002I.md) records the accepted architecture. The [first controller](Qualification_002IA.md#supervised-spielberg-runtime) aborted on −1 before the original host logged Replay. The [002IA1 offline correction](Qualification_002IA.md#002ia1-offline-correction) treats the code as diagnostic and requires positive native and advancing SDK evidence inside the original start window. The supervised correction passed with the same exit code. The [002IB supervised pair](Qualification_002IB.md#supervised-pair-attempt) stopped on incomplete Spielberg entry before any SDK assignment. Recovery passed. Allocation consumed. The [002IB1 offline correction](Qualification_002IB.md#002ib1-offline-correction) waits for missing context within the original clocks. Both [002IB1 campaigns](Qualification_002IB.md#002ib1-supervised-campaigns) stopped before Replay on a competing-process report. Further runtime requires fresh authority.

## Build and verify offline

For 002IB6A, use the [fixed combined profile](Controller/Test-Combined.ps1) and [evidence requirements](Idle_002IB6A.md). The individual commands below cover component development. They cannot establish a consecutive series. Keep outputs separate from earlier releases.

From the repository root on Windows with Visual Studio MSBuild, .NET Framework 4.8 targeting pack and the verified local SimHub installation, run in PowerShell 7.

```powershell
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$msbuild = & $vswhere -latest -products * -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
if (!$msbuild) { throw 'Visual Studio MSBuild required' }
$dir = 'Tools\LalaDevelopmentTools'
& $msbuild "$dir\LalaDevelopmentTools.csproj" /t:Rebuild /p:Configuration=Release /p:Platform=x86 /p:OutputPath=bin\002IB6A\Release\ /p:IntermediateOutputPath=obj\002IB6A\Release\
if ($LASTEXITCODE) { throw 'Build failed' }
pwsh -NoProfile -File "$dir\Test-Offline.ps1" -ControllerFixture -Handoff
if ($LASTEXITCODE) { throw 'Handoff checks failed' }
pwsh -NoProfile -File "$dir\Test-Offline.ps1"
if ($LASTEXITCODE) { throw 'Offline checks failed' }
pwsh -NoProfile -File "$dir\Controller\Test-IdleProfile.ps1"
if ($LASTEXITCODE) { throw 'Idle profile assertions failed' }
foreach ($case in 'Normal','Command','Controller','Peer','Simulator','Blocked') {
    pwsh -NoProfile -File "$dir\Controller\Test-IdleSession.ps1" -Case $case
    if ($LASTEXITCODE) { throw "Idle fixture failed $case" }
}
pwsh -NoProfile -File "$dir\Test-PairGuard.ps1"
if ($LASTEXITCODE) { throw 'Pair guard checks failed' }
pwsh -NoProfile -File "$dir\Controller\Test-Wire.ps1"
if ($LASTEXITCODE) { throw 'Wire checks failed' }
pwsh -NoProfile -File "$dir\Controller\Test-Dispatch.ps1"
if ($LASTEXITCODE) { throw 'Dispatch checks failed' }
pwsh -NoProfile -File "$dir\Controller\Test-Campaign.ps1" -KeepEvidence
if ($LASTEXITCODE) { throw 'Controller checks failed' }
pwsh -NoProfile -File "$dir\Controller\Test-Campaign.ps1" -DelayedReplay -KeepEvidence
if ($LASTEXITCODE) { throw 'Controller checks failed' }
pwsh -NoProfile -File "$dir\Controller\Test-Recovery.ps1"
if ($LASTEXITCODE) { throw 'Synthetic recovery checks failed' }
pwsh -NoProfile -File "$dir\Controller\Test-Recovery.ps1" -FailedCampaign
if ($LASTEXITCODE) { throw 'Failed campaign recovery checks failed' }
pwsh -NoProfile -File "$dir\Controller\Test-Wire.ps1" -Pair
if ($LASTEXITCODE) { throw 'Pair wire checks failed' }
pwsh -NoProfile -File "$dir\Controller\Test-Campaign.ps1" -Pair -KeepEvidence
if ($LASTEXITCODE) { throw 'Pair checks failed' }
pwsh -NoProfile -File "$dir\Controller\Test-Recovery.ps1"
if ($LASTEXITCODE) { throw 'Pair recovery failed' }
pwsh -NoProfile -File "$dir\Controller\Test-Recovery.ps1" -FailedCampaign
if ($LASTEXITCODE) { throw 'Pair failure recovery failed' }
foreach ($fault in 'Consumed','Wrong','Missing','Setter') {
    pwsh -NoProfile -File "$dir\Controller\Test-Campaign.ps1" -Pair -Fault $fault
    if ($LASTEXITCODE) { throw "Pair fault check failed for $fault" }
}
foreach ($missing in 'NoStatus','NoFrame','NoMetadata') {
    pwsh -NoProfile -File "$dir\Controller\Test-Campaign.ps1" -Absent $missing
    if ($LASTEXITCODE) { throw "Incomplete context check failed for $missing" }
}
pwsh -NoProfile -File "$dir\Controller\Test-Campaign.ps1" -DelayedReplay -DelayedContext -KeepEvidence
if ($LASTEXITCODE) { throw 'Delayed single failed' }
pwsh -NoProfile -File "$dir\Controller\Test-Campaign.ps1" -Pair -DelayedContext -KeepEvidence
if ($LASTEXITCODE) { throw 'Delayed pair failed' }
Get-ChildItem "$dir\bin\002IB6A\Release"
Get-FileHash "$dir\bin\002IB6A\Release\LalaDevelopmentTools.dll" -Algorithm SHA256
```

The classic library builds as x86 for this 32-bit host, C# 7.3, with independent bin and obj folders. Recheck host bitness and references on upgrades. Set the MSBuild property `SimHubInstallPath` or environment variable `SIMHUB_INSTALL_PATH` for a non-default installation. The default is SimHub under Program Files (x86).

* Assembly and file version **0.7.0.0** come from `Observation.Version`. The type is `Lala.Development.LalaDevelopmentTools`.
* Framework references are System.Runtime.Serialization, WindowsBase, PresentationFramework, System, System.Core and mscorlib 4.0.0.0. Host references on 9.13.11 are SimHub.Plugins, GameReaderCommon and SimHub.Logging 1.0.0.0 plus log4net 2.0.15.0 for the logger return type. All four host references have Copy Local disabled.
* Only `bin/002IB6A/Release/LalaDevelopmentTools.dll` is eligible for authorised temporary installation. Never copy SDK libraries or include this directory, its DLL or qualification evidence in production packages. The production solution and explicit source list exclude the tool. There is no project reference in either direction or change to the [release checklist](../../Docs/Internal/Release_Checklist.md).
* The [offline fixture](Test-Offline.ps1) compiles shared logic with the test-only 002H adapter against in-memory doubles. It checks lifecycle, failures, sample timing, replacement, stale and retained data, private CSV recovery and actual default and successive parser logic. It neither loads the host nor starts guard workers. Use a fresh process to avoid type reuse.

## Temporary qualification and recovery

Only with a dedicated allocation and local supervision under [host protection](../../Docs/Internal/SimHub_Replay_Testing.md). Keep all existing candidate and dashboard holds. Confirm no simulator, owner activity, recording or competing reservation. Identify the original licensed executable and installed candidate by path, version and hash. Establish the original state and require a closed host for file operations.

1. Preserve private verified copies and inventories of settings including activation and backups, bindings, profiles, learning, histories, dashboards including DEV, PREVIEW and Engineer assets, overlays, relevant data and candidate. Protect both [Snapshot](../Snapshot/README.md) locations and inventory recording names, lengths and write times. Preserve existing logs. Stop on a pre-existing development DLL or uncertain ownership.
2. Review the exact commit, output and dependencies. Copy only the verified new DLL beside the executable without overwrite, then verify its hash and identity. Start SimHub normally in Live. Enable only **Lala Development Tools**. Activation can restart the entire plugin manager, including Lala Race Assist. Never activate during a session.
3. Check plugin discovery, matching instance evidence, existing plugin status, licensed idle UI and Available properties. Abort on unexpected activity, mismatched identity or errors. Verify the private pending header and the three new manager properties. The [002H qualification](Qualification_002H.md) records the completed allocation. Keep raw files in private evidence storage. Close normally. Require matching Ended, host Final Exit and actual process exit. Save the log before restarting.
4. Remove only the matching temporary DLL to private storage. Compare the closed installation to baseline. Preserve session changes, including rotated backups, and restore only attributable differences from verified originals after checking for concurrent changes. Hold and investigate ambiguous differences. Recheck hashes, both Snapshot destinations and the recording inventory.
5. Repeat startup and shutdown without the development DLL. Check the original candidate, absence of a missing dependency or development load, responsiveness and process exit. Reconcile again, return to the original state and release the reservation promptly on #881. Keep raw evidence and binaries private.

## Qualification decisions

[002F qualification](Qualification_002F.md) recorded 50 advancing Replay samples and ten subsequent Live samples with absent status and retained DataCore Replay. The visible Live click attempt failed. Timely takeover was not verified. No SDK control tested.

[002G qualification](Qualification_002G.md) demonstrated a single Live return. Replay Controls stayed visible until approximately host exit. Preserve prior outputs through 0.6.1.0 and use the separate 002IB5B1 outputs above.

[002H laptop evidence](Qualification_002H.md#workflow-002h--command-centre-runtime-allocation) confirmed two one-shot SDK returns with fresh recording identity in one process. Retained Controls did not block the second recording. The Replay highlight and DataCore value persisted after transport stopped. Both guards confirmed exit and the original G installation was restored.

[25 December 2026](../../Docs/Reviews/2026-12-25_Workflow_002D/README.md) · Loading, idle property delivery, orderly removal and independent restart passed on UKSIM. The callback manager argument was present but there was no normalised frame. Neither authoritative mode nor replay status is available from this path at idle. Direct manager access requires a supported thread, lifetime, nullability and freshness contract. The 002D run gave no playback or transition credit.

[WORKFLOW 002E](Qualification_002E.md) used the same binary under separate authority. One supervised replay and manual return to Live succeeded. Playback windows obscured active frame values. After Live, the observer had no frame while DataCore still displayed Replay. Neither is a positive Live acknowledgement. Use independent host evidence. No control implementation or production acceptance.
