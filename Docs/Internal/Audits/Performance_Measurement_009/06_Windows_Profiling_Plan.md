# TASK 009 — Performance Investigation and Measurement Tooling
## Native evidence before adding instrumentation

* [Captured catalog](../../../../Resources/SimHub-property-catalog.json) lines 1–9 and 38071–38113, iRacing 9.13.2. In Available properties filter DataCorePlugin.Performance_. Exact Double suffixes are FrameDuration, CachedFormulasPerSecond, JSFormulasPerSecond, NALCFormulasPerSecond and NALCOptimizedFormulasPerSecond. Int64 suffixes are CreatedJSExpressions, CreatedNCALCExpressions, RecycledJSExpressions and RecycledNCALCExpressions. Preserve the NALC spelling. Check existence, units, scope, update cadence and reset on the installed build. Record host context only. A frame duration is insufficient to attribute plugin latency.
* [Historical review](../../Overnight_Review_2026-12-14.md#performance-and-diagnostics) records a host summary of 227,211 DataUpdate calls averaging 1.355 ms in mixed use. Search private session and shutdown logs for DataUpdate, plugin name, count and mean. Verify interval and scope before quoting. No current per-property timing, plugin percentile panel, JavaScript per-expression timer or public timing API established. Do not infer distributions from a mean.
* [Replay procedure](../../SimHub_Replay_Testing.md) documents 9.13.11 Replay Manager, Replay Controls and Available properties. [Formula wiki](https://github.com/SHWotever/SimHub/wiki/Javascript-Formula-Engine) describes possible same-frame caching. [Official release notes](https://www.simhubdash.com/download-2/) mention NCalc and JS optimisations in 9.13.4 and JS changes in 9.13.12. Pin the exact build. GetPropertyValue and AttachDelegate establish access, not stable buffers or timing. Use existing debug logs and snapshots in separate characterization passes to avoid self-measurement.

## Commissioning

1. Follow CODEX_CONTRACT §1a/8b and replay guide. Record clean status, accepted bc49138fa10790527f06b90837d5cee9618e19c5 and any newer accepted comparison separately. Use a disposable test installation and synthetic data only. No live user profile or recording edits. Record CPU, logical cores, RAM, disk, Windows build, power mode, temperatures/throttling, AC, display/refresh and process bitness. Fix host version, plugins, logging, overlay list, dashboards, renderer/browser, UI tabs, recording identity/hash, track variant and segment. Keep background updates, indexing, capture and other workloads consistent.
2. In a VS-equipped checkout with required SimHub references use PowerShell from the root.

~~~powershell
git status --short --branch --untracked-files=all
git rev-parse HEAD
$vs = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$ms = & $vs -all -products '*' -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1
if (!$ms) { throw 'Missing Visual Studio MSBuild' }
& $ms LaunchPlugin.sln /t:Rebuild /p:Configuration=Release '/p:Platform=Any CPU' /v:minimal
if ($LASTEXITCODE) { throw 'Build failed' }
$dll = Resolve-Path bin\Release\LaunchPlugin.dll
[Reflection.AssemblyName]::GetAssemblyName($dll.Path).FullName
Get-FileHash $dll -Algorithm SHA256
& .\Tools\Performance009\Run.ps1
~~~

3. Record absolute installed and built DLL path, assembly and SHA-256 using the same commands for both. For separately authorized local deployment only, close host, verify exit, timestamp backup, verify old hash, replace only DLL, verify new hash, restart and check startup log. Restore verified backup on failed load and stop. Hash disposable stores before and after, including backups and summaries. Keep raw evidence private.
4. Run three independent repetitions per condition with fresh identical test stores, 60 s warm-up and 300 s measured steady playback. Alternate baseline/candidate order. For short recordings predeclare a shorter shared segment and report it. Verify Position advances and Use record timestamps is on. Continuous 1× from before each event through the next lap. No pause, speed change or seek inside measured intervals. Separate restart/seek characterization and rebuild state afterwards. Use existing authorized Daytona pit and representative large multiclass segments when available. Count actual callbacks and field occupancy. Missing replay signals require connected verification.
5. Match stopped idle, stable running, invalid plan, restart and transition windows. Separate dashboard closed, driver only, full overlay set, Engineer tab and debug off/narrow/all. Change one factor at a time. Repeat fresh and seeded histories, then at least 60 min endurance with debug off and bounded monitored diagnostic trials. Preflight free space and stop on unexpected growth, dropped frames or data risk. Keep connected iRacing results separate by field, weather, track, traffic and hardware. Never send test pit commands.
6. Stop replay, close only test windows, restore filters and only authorized test changes. Compare test-generated files and learning against baseline, retain backups and evidence. Record PASS, FAIL, PARTIAL or UNCERTAIN with gaps.

## Measurement channels

|Tool|Collect and limit|
|---|---|
|[Visual Studio Performance Profiler](https://learn.microsoft.com/en-us/visualstudio/profiling/profiling-feature-tour) CPU Usage, Release without debugger|Attach to verified host PID if supported. Load matching symbols. Filter LaunchPlugin stacks, DataUpdate, Opponents, Rejoin, provider, getters, dispatcher and writer. Inclusive/exclusive CPU samples miss waits and short calls. Compare unprofiled controls|
|[Windows Performance Recorder and Analyzer](https://learn.microsoft.com/en-us/windows-hardware/test/wpt/), PerfMon|Trace CPU sampling, thread waits and File I/O with process/thread/path filters. Count logical bytes, operations and blocking separately from disk throughput. Log Process ID, % Processor Time, Private Bytes, Working Set and I/O Write Bytes/sec at 1 s. Divide process CPU by logical processors for machine share. Track renderer PIDs separately|
|[CLR counters](https://learn.microsoft.com/en-us/dotnet/framework/debug-trace-profile/performance-counters) and VS allocation tooling where supported|Match .NET CLR Memory Process ID. Sample Allocated Bytes/sec, # Gen 0/1/2 Collections deltas, % Time in GC and # Bytes in all Heaps. Compare private bytes slope after warm-up. Use separate allocation trace for type stacks if supported, otherwise mark unavailable. Process rates include other plugins|
|Host and renderer A/B|Compare same segment, formula rates and frame observations, getter stacks and renderer CPU. Cache hits, dashboard visibility and observer overhead prevent attribution to individual expressions|

Report per-run sample counts, medians and range across runs. For genuine per-call wall samples compute p50/p95/p99/max with enough observations, retain individual sparse edge samples. If unavailable, request separate approval for bounded test-build Stopwatch timestamps at entry/exit and ordered stages, provider path counts/null/type/reference changes, dispatcher wait and store reason/bytes/result counters. Fixed buffers, overflow count, no per-car logging, one post-run dump outside callback. Measure observer overhead against stock. No shipping instrumentation.
