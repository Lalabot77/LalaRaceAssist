# Reproducing ENGINEER 004D

Use the qualification branch on a trusted offline Windows desktop. The event path is part of the journal identity. Use a **new, short, private path on local NTFS outside every checkout and installed host directory**. Keep at least 20 GiB free for these runs. Do not open an active workload file, even to read it. Monitor the separate console logs. No replays, user data, installed events, host process or network restore are needed.

## Sources and builds

The product input is [draft #1040](https://github.com/Lalabot77/LalaRaceAssist/pull/1040) at `b46a727b7dac56ca2394896f6eea4d61260d45cc` including 004B `986d6613712566a533429ec27e003e1808f97524` and 004C `a5e6c7ca8fad8737de6797b419b779669609f766`. The qualification changes only Tools and Docs. [Earlier ancestry](../../../Tools/Engineer004B/README.md#scope-and-source-identities) was checked against the open GitHub heads through #1030 `7610a58e45d10063db2c736db2311f69dd7383f4`. Main observed separately at `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. No incorporation of sibling #1041 `4b98f31c60d56201ab4f4ac262fe29a0eeb5ca1f`, [026J](https://github.com/Lalabot77/LalaRaceAssist/tree/9b01f499c47beaa23513a01b53ba2fa77067e71d/Tools/Recovery026J) or #1046 `33c99a8b333f0ee0675992e7e2e2e3b6263d436c`.

Windows Pro 26H2 build 26300.10253 x64, local NTFS, Framework Full release 534296, VS 2022 Community MSBuild `17.14.60+43b635718` at `C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\amd64\MSBuild.exe`. Solution Release / Any CPU, project x86, Framework 4.8, C# 7.3. [Reference assembly names and SHA-256](References.csv) include the local SimHub references, key framework assemblies and Newtonsoft.Json 13.0.0.0. No deployment targets. Generated 12 BAML and 12 InitializeComponent implementations including EngineerView with Clock, Identity and Status fields. Zero warnings and errors in successful builds. Read-only installed LaunchPlugin.dll 1.1.0.0 before and after `436E50DC3FDF8B7281936430DACEBD86A20F2E9F238CA9B6406C933F5FBF8C1C`.

|Artifact or experiment|SHA-256 for the recorded build|
|---|---|
|Untouched Release DLL|`57C7F03731E820E5C10DB659F95CF5788E9853F960D9BB80E515928430806A0A`|
|004B/C Qualification.exe after dispatcher correction|`97F3FCAA0B7B168872601DC65A7BEA38766F4AD4A43E5DFA685F0A1EF2F0ACBF`|
|Measured, scaling|`ced6a9f9ef3e8dee3fcdacf8e7b85931b0bb996f689cfb7069a7d5598a4e821d`|
|Measured, native race|`a53c434a8986844bcebd87c3703b9a88e90f504876a43c09f31ed18af791abc9`|
|Measured, first contention matrix|`890bf733b53c312e91d77f16e912dee50753dafba514f4c86134a2c33b3b4c84`|
|Measured, interrupted history|`04cedfcf9532a1efbd426ea78a3b0b5317fba2a9ba2ad8c25d20839ae38d8c67`|
|Measured, both completed histories and ticket loop|`8197ff9870ba07e63061e0eb3b57c7df098783cb38dc5f059b3c2df150d37c8c`|
|Measured, ordered bursts|`e8c95f6e9bb2ea515f27b51b706b297460766bdc55e9136acc0fd023234df452`|
|Measured, final contention matrix and rollback failures|`24a199aadc33700d14e2bb4c85cd54e1a56e107592f83b94fcc3cbce2622ac4b`|
|Measured, fresh reads and stale event switch|`36fe36b6f0ac8567aebc5e0bdc3b5d0b1337d7c3d247f6decb2454d96db1c7e7`|

The projected executables use warnings as errors. The final generator includes the preceding experiments together. Build identities distinguish incremental measurement builds. The projection uses real EngineerSession, EngineerStore, codec, queue and event methods with the isolated ticket, synthetic observations and null class feed from [the existing projection](../../../Tools/Test-EngineerCloud.py). It omits licensed host adapters. The native race and timers use single writes instead of the deterministic half-write hooks. Timings include test instrumentation.

## Commands

Run in PowerShell from the qualification worktree. Set `$python` to CPython 3.12 (tested 3.12.14 x64) and `$private` to an existing private parent. Keep each generated directory. For a separate solution build use the identical production tree and the installed reference arrangement. The Driver wrapper rebuilds the DLL, so preserve the solution identity first or use its compile and run steps against the verified build as done here.

```powershell
$ms = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -all -products '*' -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1
$root = (New-Item -ItemType Directory (Join-Path $private ([guid]::NewGuid()))).FullName
$env:TEMP = $env:TMP = $root
git diff --exit-code b46a727b -- '*.cs' '*.csproj' '*.sln' '*.xaml' 'Dash Files'
if ($LASTEXITCODE) { throw 'Review product drift' }
& $ms LaunchPlugin.sln /t:Rebuild /p:Configuration=Release '/p:Platform=Any CPU' /m:1 /nr:false /p:UseSharedCompilation=false
if ($LASTEXITCODE) { throw 'Review build' }
Get-FileHash bin/Release/LaunchPlugin.dll
& ./Tools/Test-Engineer.ps1
foreach ($test in 'Driver','Engineer005','Engineer003F','EngineerIntegrity') {
    & $python -X utf8 -B "Tools/Test-$test.py"
}
$json = (Resolve-Path bin/Release/Newtonsoft.Json.dll).Path
& $python -X utf8 -B -u Tools/Engineer004B/windows.py $ms $json $root *> "$root/standard.log"
if ($LASTEXITCODE) { throw 'Preserve and review standard.log' }
$control = (Get-Content "$root/standard.log" -First 1).Substring(9)
& $python -X utf8 -B -u Tools/Engineer004D/build.py $control $ms *> "$root/build.log"
if ($LASTEXITCODE) { throw 'Preserve and review build.log' }
$out = Get-Content "$root/build.log" -First 1
$exe = "$out/out/Measured.exe"
$env:TEMP = $env:TMP = $out
& $python -X utf8 -B -u Tools/Engineer004D/campaign.py $out race 4 *> "$out/race.log"
if ($LASTEXITCODE) { throw 'Review native outcomes' }
& $python -X utf8 -B -u Tools/Engineer004D/campaign.py $out faults *> "$out/faults.log"
if ($LASTEXITCODE) { throw 'Review fault cases' }
foreach ($row in 'gap History/36','full History/36/continuous','burst Burst/ok','provider Opportunity/ok','physical Scale/86400') {
    $name,$phase = $row.Split(' ')
    & $exe "$out\$name" "storage/$phase" *> "$out/$name.log"
    if ($LASTEXITCODE) { throw "Preserve $name" }
}
& $python -X utf8 -B Tools/Engineer004D/restart.py $out "$control/stress" "$out/gap" "$out/full" "$out/burst" "$out/physical"
& $python -X utf8 -B Tools/Engineer004D/report.py "$root/tables" "$root/standard.log" "$out/race/race.csv" "$out/faults.log" $out $out $out
# Negative regression. Review the final REISSUE line, including on nonzero exit.
& $python -X utf8 -B -u Tools/Engineer004D/campaign.py $out restore *> "$out/restore.log"
```

`Test-EngineerIntegrity.py` remains a historical Package 2 comparison. It raises the archive membership/CRC exception on this later package. ZIP CRC passed independently. There were 12 members in the historical archive and 34 in this one. The current package is byte-identical to #1030 (blob `33c0c5549140bca7f460bb4bc6c57d3407ae61ac`). The independent binding, expression and parent-relative checks are separate controls.

[Controller](../../../Tools/Engineer004D/campaign.py) creates only synthetic children. Windows interruption uses the retained Popen creation handle, matching process ID and exact image path immediately before termination. No PID lookup or host stop. Fixed cuts park. Timed cuts flush a nonparking stdout marker immediately before replacement. For each race, `-before` contains the original primary, any backup, complete pending record and prepared bytes. `-raw` retains the interrupted set before a cold reader runs in the original directory. Never point these commands at real event data. Restoring a complete earlier set deliberately removes the later independent evidence and is confined to the negative test's own new directory.

## Preserved unsuccessful attempts

- The first Windows launcher built but failed when the main test called RecoveryCases with no phase. Legacy and storage extensions dereferenced null. Null-safe dispatch keeps the original default test. The complete main and separate-process sequences now precede the storage tests. First executable `A5B3086FBDA890C3117206A11A0449080EF7491C1A953363F7B2CCF9A82D22D2`.
- Two experimental builds failed on C# local-name collisions. Renamed only test locals. The first long history failed at second 76,600 during a diagnostic read of the active primary. The pending and F records, previous bytes and prepared file survived. A new process refused it. A fixture reader allowing read/write but denying delete independently reproduced IOException at File.Replace. This is consistent with observer contention. The initial exception did not identify the holding process. Subsequent runs observed separate progress logs only.
- The initial burst reused a single frame past its two-second validity after 128 writes. Supply a fresh observation before each burst. No freshness checks changed. An early rollback harness assumed that reopening did not cause a detached save, then used a start time earlier than that save. Separate the immediate session challenge and advance the test clock past the saved observation. Successful controls and both negative rollback runs use the corrected setup.
- The first table check assumed every queued transaction must commit. Inspection showed two explicit R outcomes at suspension. The exporter now requires precisely these two refusals with zero replacement and a committed Return after each. It still checks every ID, expected outcome, count, final transaction and temporary absence. [A complete older event still fails the duplicate assertion](README.md). No production changes.

For rollback withhold this review branch. Its parent is the unchanged #1040 tip. Withholding #1040 retains #1030. Do not downgrade installed event data or mix generations. Keep complete original directories, archives and external observations. No installation or migration took place.
