# First paint on the desktop

Use [FirstPaint002D.patch](FirstPaint002D.patch) only in a disposable worktree. This is the corrected, Balance-guarded 002D probe from the Daytona attempt in [002D](../002D.md). The earlier empty Sebring trace is invalid. This file is inert in both release projects. It changes the timing of reads by locking, writing and flushing on the caller's thread. Never merge the applied changes, build this for normal use or count it as candidate parity.

## Reproduce the source

In PowerShell 7 at the repository root on the G evidence branch, with project dependencies available, use a fresh directory. The patch was exported with git diff --unified=2 from c16987be. Its LF SHA-256 is `90D40E7BA92D6F068A94FDDA5DC73DFCB7E9C42212992A5252E64F28DF2A5249`. The laptop's retained diagnostic DLL SHA-256 is `5D8B6672E79F6F6685300AD629F960E5153C3B7E2CC266BC4F2A983D67F524CF`. Record each local build's own hash.

~~~powershell
$ErrorActionPreference = 'Stop'
$patch = (Resolve-Path 'Docs/Reviews/2026-12-19_Race_Engineer_002/Probes/FirstPaint002D.patch').Path
$dir = Join-Path (Get-Location) 'obj/paint-review'
git worktree add --detach $dir c16987be07171768418fd09c4b2fdc10891180a2
if ($LASTEXITCODE) { throw 'Worktree creation failed' }
git -C $dir apply --check $patch
if ($LASTEXITCODE) { throw 'Patch check failed' }
git -C $dir apply $patch
if ($LASTEXITCODE) { throw 'Patch failed' }
git -C $dir diff --stat
$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
$ms = & $vswhere -latest -products '*' -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1
& $ms "$dir/LaunchPlugin.csproj" /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU /p:LangVersion=7.3 /verbosity:minimal
if ($LASTEXITCODE) { throw 'Diagnostic build failed' }
Get-FileHash "$dir/bin/Release/LaunchPlugin.dll","$dir/Dash Files/Lala-Race Engineer.simhubdash"
$private = Join-Path $HOME 'AppData/Local/Temp/RE002D-20261221'
if (Test-Path "$private/paint2.tsv") { throw 'Preserve the previous private trace before a new pass' }
if (!(Test-Path $private)) { New-Item -ItemType Directory $private }
~~~

Expect only EngineerDisplay.cs and LalaLaunch.cs modified, Framework 4.8 and the G package `2E8EEE470383480025DBD4C261E878A7B728CB7D4C7F7DDDDE1F69AAADAA722B`. Use a separately allocated host with a verified rollback DLL and package. Apply the [one-pass procedure](../../../../Tools/Snapshot/README.md) including the protected roots, exact PID, self-test, two growing guards, elapsed budget, STOP → Live, exit and first_pass.py. Keep one private trace per process. The probe appends, so never reuse an existing file. Use short, targeted passes to stay below 130,000 writes. Check for "Paint disabled", truncation, missing end events and dropped frames. Restore the intended uninstrumented pair and verify protected data before releasing the host.

## Evidence contract

TSV, no header, process culture for numbers. Columns in order are call, UTC, Stopwatch ticks, publish sequence, session clock, Ops revision, Ready, guidance pending, lane, measured input, normal burn input, ready balance, event/property, result. A dash is a null result. Calls are scoped to an available record. Publication increments sequence, withdrawal records visitChanged and act.* records the returned action result. No guarantee of a final partial buffer. Sequence and revision are local to this instance.

1. Use a synchronised recording of the presented dashboard, actions and host clock. Record frame rate and clock uncertainty. Use host binding evaluation traces where supported. Getter calls alone cannot name the consumer or establish the first presented frame. The existing probe covers selected fuel, BOX, lane and pit fields. It does not trace class ranks or every navigation binding.
2. In 20260117_152731 start ahead of the 6.6 L window and use recorded 1×. Open a draft, RETURN near the 3.5 L window and inspect the first visible Overview and Our Car frames, including BOX THIS LAP. Exercise WIDGETS and confirmation separately. Compare the first and subsequent reads, inputs, revision, cancel result and publication sequence. Keep a paused attempt separate.
3. In 20241227_230039 session 2 inspect pit entry 201324–201325, exit 203263 and lane-only visit 210059–211318. Enable automatic Engineer pit display for that test and record activation and dismissal. In 20260117_205753 correlate recovery around 89870–89890 with a separate short Snapshot, indexed rank and presented frames. Retain sampling gaps.
4. A current getter with an old pixel needs consumer and presentation order before attributing cause. An identical line following a fresh publication can be valid. Keep raw logs, video, recordings and identifying data private. Publish anonymised observations and explicit coverage gaps only.
