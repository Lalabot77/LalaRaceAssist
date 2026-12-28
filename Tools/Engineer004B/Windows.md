# ENGINEER 004B — Recovery Persistence Integrity

**Windows qualification transfer · HOLD · Separate future allocation only**

Use an isolated, clean copy of the reviewed candidate on local NTFS. Keep #1034 open. Record exact commits and source hashes, OS, volume type, bitness, .NET version, MSBuild path and version, build log, dependencies, controller version, timings and artifact inventory. Never target the installed event folder, existing host files or another process. No SimHub launch, installed DLL replacement or ACL changes. Use a fresh private scratch directory and synthetic data.

## Build and deterministic controls

Use the [004B runner](windows.py) with Python 3.12 and assertions enabled. Verify the approved checkout and #1030 ancestry first. Set the two paths below to the verified local Newtonsoft.Json reference and a private scratch directory. Use the approved Windows solution reference setup. No network restore.

    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    $ms = & $vswhere -all -products '*' -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1
    if (!$ms) { throw 'Visual Studio MSBuild missing' }
    & $ms LaunchPlugin.sln /t:Rebuild /p:Configuration=Release '/p:Platform=Any CPU' /v:minimal
    if ($LASTEXITCODE) { throw 'Solution build failed' }
    $json = (Resolve-Path '.\bin\Release\Newtonsoft.Json.dll').Path
    $scratch = (Resolve-Path 'D:\Private\Engineer004B').Path
    python -X utf8 -B Tools\Engineer004B\windows.py $ms $json $scratch
    if ($LASTEXITCODE) { throw 'Qualification incomplete' }

The unexecuted Windows launcher generates the same instrumented projection, builds a separate x86 .NET Framework 4.8 C# 7.3 fixture, runs the main controls and the [deterministic campaign](test.py), and leaves evidence in its uniquely named directory. Keep the original path for cold tests. Run the inherited process phase sequence from Test-EngineerCloud.py with that executable and a new folder per group as a separate control. Record fixture warnings and errors separately from the solution. Do not accept the projection as the production build.

## Acceptance matrix

|Stage|Procedure and pass condition|
|---|---|
|Compilation|Verify Release solution and generated WPF members, no new warnings or errors. Verify x86 fixture with the same JSON reference.|
|Deterministic cuts|Match [Linux marker expectations](Results.txt) at all 45 fixed cuts with a fresh reader and provider per case. Count admissions attempted and won, replacements attempted and completed, durable receipts and independent effects, plus disposal. Preserve actual bytes before any restart write.|
|Native NTFS race|Extend the disposable controller using the [Stage W procedure](https://github.com/Lalabot77/LalaRaceAssist/blob/9b01f499c47beaa23513a01b53ba2fa77067e71d/Tools/Recovery026J/run.py). Replace the parked pre-call marker in the test copy with a flushed nonparking marker. Terminate only that child at requested offsets 0, 50, 100, 200, 350, 500, 750 and 1500 µs for Save, Apply and Undo. Log actual offsets and races where the child already exited. Preserve each original set privately. Classify old, absent or new primary by exact bytes and transaction, including backup and temporary locations. Never require a particular frequency.|
|Cold evidence|Only matching complete results or a provable missing outcome may load. An absent expected primary, conflict, partial line, orphan, stale restoration or unprovable transaction must block before rotation. No automatic promotion or Follow. Test old and new provider intervals and duplicate challenges before and after four rotations.|
|Sharing and denial|Use disposable exclusive handles on primary, backup, temporary, lock and journal before preparation and after admission. Test a directory at the temporary path and a read-only journal, then release only fixture handles. Require zero admission on preflight failure and at most one on delivery failure. Preserve the evidence, report unsaved or reconciliation required, prohibit subsequent writes until resolved. Verify a second instance and process cannot rotate files.|
|History and succession|Repeat the Daytona example, two gaps, witnessed visits, driver change, interrupted visit, manual reconciliation, genuine zero and subsequent Undo rejection. Check confirmed time and progress after reload. Compare original archive bytes. Reject uncommitted retirement, wrong revision and reused ID. Failed successor must leave the prior plan retired.|
|Reserve and authority|Verify inherited, zero, override and reset on fresh processes. With the separately approved CORE integration repeat against the original observation and callback under [026C](https://github.com/Lalabot77/LalaRaceAssist/blob/9b01f499c47beaa23513a01b53ba2fa77067e71d/Docs/Subsystems/Recovery_Authority.md#calling-contract). Require one admission for the entire protected snapshot. Test changed interval, subject, service, acknowledgement and materiality before entry. Withdrawal after entry permits only the identical prepared object once.|
|Shutdown and latency|Park preparation, journal and replacement. Advance 600 callbacks, verify monitor acquisition, event-switch isolation and ordered drainage. Fail the first of three queued saves. No silent clearing by later work. Record preparation, journal, replacement, callback wait, queue and shutdown median/p95/p99/max, cold cost, bytes and ID retention. Repeat with the larger Stage W load under separate host allocation.|
|Disposition|Report PASS, FAIL, PARTIAL or UNCERTAIN per row and reference private evidence. Keep #1034 open pending resolution and review of both blockers. No power-loss, licensed runtime, release or Daytona inference.|

The native race, sharing matrix, actual CORE integration and larger load require work beyond the deterministic runner. Never copy unaccepted CORE branches into this candidate. Before any later downgrade isolate the complete directory, including the journal and plan archives. Preserve the original destination and last known independent observations.
