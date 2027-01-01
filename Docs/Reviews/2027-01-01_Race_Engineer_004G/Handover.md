# Phase 1 handover • HOLD

ENGINEER 004G • existing 004D conversation • Race Engineer Development • Lala Dev Control Centre 2

No automatic continuation. Physical testing takes priority. Sunday 3 January evening is a target only. Wait for explicit confirmation that weekend activity is complete and UKSIM Desktop is available. Allow at least 24 natural hours plus several hours for the extended matrices, post-run reconciliation and analysis. Keep #1059 draft and #1034, #1072 and #1073 open. #1046 remains permanent comparison only. ENGINEER 008 remains the single integration point. 007 deferred, next independent number 009.

## Pinned continuation

Use the separate `codex/1034-engineer-004g-windows` qualification branch. Product baseline `140dc67c8bdb122a5523ff788214c3cdff6d2e7b`. Preserve previous checkouts and all private oracles. Before any further qualification, verify GitHub heads, #881 and the programme register, clean source identity and environment. Preserve both local and independent stores, original plan and archives together. Do not restore or downgrade one domain in isolation.

The cumulative requirements remain in force. A partial result here leaves every unexercised combination open.

- [004F1 matrix](../2027-01-01_Race_Engineer_004F1/Windows.md) and [004F matrix](../2026-12-30_Race_Engineer_004F/Windows.md)
- [004D reproduction and historical failing controls](https://github.com/Lalabot77/LalaRaceAssist/blob/56fa17f81bae70471367eb96c328165f7fce34de/Docs/Reviews/2026-12-30_Race_Engineer_004D/Reproduction.md)
- [004E full qualification matrix](https://github.com/Lalabot77/LalaRaceAssist/blob/7d02c5b384672fea76f38e88d6673b560eec2cf3/Docs/Reviews/2026-12-30_Race_Engineer_004E/Qualification.md)

## Reproduce the bounded controls after release

Work only in a new private local NTFS directory outside checkouts and installed hosts. Keep at least 20 GiB free. Supply a clean pinned #1051 worktree as `$prior`, a newly created evidence directory as `$private`, approved read-only build reference directory as `$references`, and Python 3.12 as `$python`. Use Windows PowerShell-compatible commands from the qualification worktree. Keep original runs private. The following is an offline recipe, with no scheduler or paced runner.

```powershell
$ms = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -all -products '*' -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1
$env:TEMP = $env:TMP = $private
git diff --exit-code 140dc67c8bdb122a5523ff788214c3cdff6d2e7b -- '*.cs' '*.xaml' '*.csproj' '*.sln' 'Dash Files'
if ($LASTEXITCODE) { throw 'Product drift' }
& $ms LaunchPlugin.sln /t:Rebuild /p:Configuration=Release '/p:Platform=Any CPU' /m:1 /nr:false /p:UseSharedCompilation=false
if ($LASTEXITCODE) { throw 'Build failed' }
foreach ($suite in 'build','observe','start','initial','days','cold','late','actions','base','original','first','cuts','storage','slots','portable','faults','park','native') {
    & $python -X utf8 -B -u Tools/Engineer004G/windows.py $prior $private $ms "$references\Newtonsoft.Json.dll" $suite *> "$private\$suite.log"
    if ($LASTEXITCODE) { throw "Preserve and investigate $suite" }
}
& $python -X utf8 -B Tools/Engineer004G/summary.py $private
& $python -X utf8 -B Tools/Engineer004G/packages.py
& ./Tools/Engineer004G/view.ps1 "$private\view" $references
```

The original Engineer, dashboard and view wrappers, Driver Release compile/run steps, Test-Driver.py, Test-Messaging.py, Test-Engineer005.py, Test-Engineer003F.py and the historical Test-EngineerIntegrity.py are separate checks. Preserve the DLL before any rebuilding wrapper. The unadapted view and historical package failures remain expected evidence. The guarded profile experiment is private and separate. Never run station.py on Windows.

[Harness](../../../Tools/Engineer004G/windows.py) uses the pinned 004D generator and synthetic authority, the classic 004B project settings, temporary source copies, original integrated writer and the 004F and 004F1 hooks. The 004F comparison extracts source from its commit. Cuts retain original split-write controls where applicable. Matched jobs restore production single writes, with timestamps collected in memory. The [controller](../../../Tools/Engineer004G/controls.py) uses 004D live creation-handle checks. Never terminate by process name. Negative observation cases assert reproduction and explicitly log FAIL. Harness completion is not product acceptance.

During development, the initial observation fixture had two local name collisions, a zero-based roster slot, a missing empty-directory setup and a START case label colliding with a cut marker. All were isolated to test code. The clean rerun used one-based roster keys, fresh independent directories and a dedicated no-cut label. Raw earlier attempts remain private. The inherited time-series formatter labels both protected builds 004F. Version attribution uses the actual executable directory and source pin. The wrapper now identifies each result explicitly.

## Remaining Phase 2 work

1. **Observation and guidance.** Requalify the three authority failures in a separately approved successor and retain this exact negative baseline. Extend provider-at-load, provider restoration and withdrawal to every subject and operating mode, event, generation, station, missing progress, stale feed, genuine zero and age. Verify protected state fencing, original plans, history and profile exclusion, no simulator commands, service, observer attestation, Follow eligibility and exactly-once behavior across the full 002–005 matrix. Keep #929 and CORE 022 independent.
2. **Production path and interruptions.** Positive genuine LocalApplicationData pre-green write, cold reopen, station separation and blocked paths require a demonstrably disposable Windows profile. Retain the denied attempt. Add four trials at each original offset for independent first Move, first subsequent Replace, legacy enrolment, installed-receipt completion and independent proof replacement. Preserve inconclusive trials and both file domains. Extend readback, refusal, disposal and shutdown cuts to both slots. Repeat any affected original cuts on a successor.
3. **Restoration and duplicates.** Complete all 18 inherited classes for both slots. Cover missing primary, backup-only, temporary-only, journal damage, divergent or missing proof, selected files, four rotations, stale and equal-sequence heads, original, pre-Apply and pre-retirement directories, hold markers, orphan stages, path, profile, station, entry and competing stations. Include stale ordinary writer versus independent history. Cross old, new and reconstructed request and operation IDs with identical/changed intent and both acknowledgement states. Require two fresh inspections per outcome, independent byte oracles, proof transitions, admissions, releases, refusals, receipts and effects. Retain the coherent joint rollback limitation separately.
4. **Concurrency and fault depth.** At both roots cover denied reads and locks, missing directories, safe capacity simulation, read-only facility where available, delayed I/O, shutdown queued/admitted/installed/unacknowledged, stale completion, failure visibility, provider restart and competing readers/writers. Extend 600 advancing callbacks to independent START, Apply with changing decision time, refusal and all remaining I/O and disposal boundaries. No ACL or security changes, no host exhaustion.
5. **Operator and dependencies.** Full compiled START/RESUME walkthrough, scaling, supported sizes, keyboard, focus, long names, disabled states, hold and Unsaved messages, clock skew, day rollover, terminal schedules, feasibility, revision changes, cancellation, acknowledgement, pause/seek, service and subsequent interruptions. Review #1047 and #993, retain #942, #1072 and #1073 with CORE 035 / #886. Preserve #899, #900 and #901 ownership. CORE 026J `9b01f499c47beaa23513a01b53ba2fa77067e71d` remains reference only. Real admission, licensed rehearsal and release need separate authority.
6. **Performance and endurance.** Matched adverse 2,048 or more confirmations, 18,432 diagnostic writes, protected/unprotected early, middle and late event 32-choice bursts, continuous and interrupted normal and late-start events under representative frequencies and controlled competing load. Repeat twelve fresh reads per extended set. Measure private bytes, managed and working set drift, enqueue age, queue high water, proof and journal growth, callback, publication, cold recovery, shutdown and all outcomes. Reconcile every ID including explicit refusals. Genuine 24-hour paced operation must advance naturally without forced per-second drainage. Do not truncate journals. Report each objective separately.

RETURN TO: Race Engineer Development
