# Automated regression testing

Start with the [programme regression register](Programme_Consolidation_012/04_Regression_Tool_Register.md) for the advisory [Cloud runner](../../Tools/Test-Programme.py), candidate profiles and separate evidence levels. For D/E/H run the accepted runner from the candidate directory. Require the [paired Summary checks](Programme_Consolidation_012/10_Cloud_Closeout_012A.md) and strict writer separately. This page owns Driver fixture details.

[TASK 011 — MSG V2 Development Recovery](Audits/Messaging_Recovery_011/README.md) · [Isolated messaging checks](Audits/Messaging_Recovery_011/Evidence.md)

Maintainer guide · TASK 008 — Automated Regression Infrastructure · [coverage and evidence](Driver_Regression_Coverage.md) · [PR #969](https://github.com/Lalabot77/LalaRaceAssist/pull/969)

These driver checks are advisory. The owner accepted the infrastructure in TASK 008A. Windows assembly and SimHub verification remain open. Run from the repository root. They do not install a plugin, open SimHub, play sounds or require profiles, recordings or network services.

## Run the driver suites

Use Python 3.9+ and the .NET 8 SDK with its net8.0 targeting pack. Put the SDK on PATH. No package download or production retargeting is required.

```sh
python3 Tools/Test-Driver.py > ../driver.tsv
python3 Tools/Test-Driver.py monitor
python3 Tools/Test-Driver.py rejoin
python3 Tools/Test-Driver.py shift
python3 Tools/Test-Driver.py pit
```

Use a path outside the checkout for saved evidence. All suites compile together even when selecting a single suite. The temporary SDK project uses C# 7.3, local restore sources and its own package cache. Compilation failure invalidates the run. A source boundary error means the fixture must be reviewed against the current owner.

For Windows acceptance, use a clean development checkout with Visual Studio desktop build tools, vswhere, the .NET Framework 4.8 targeting pack and the project's installed SimHub dependencies. Record branch, HEAD and full status before rebuilding. Run in a child PowerShell process and check its exit code.

```powershell
powershell.exe -NoProfile -File .\Tools\Test-Driver.ps1 -Suite all
$LASTEXITCODE
powershell.exe -NoProfile -File .\Tools\Test-Driver.ps1 -Suite shift -SimHub 'C:\Program Files (x86)\SimHub'
```

The script rebuilds LaunchPlugin.sln Release / Any CPU with Visual Studio MSBuild. It reports the DLL path, version and SHA-256 on stderr, then compiles Runner.cs and ShiftCases.cs with VS Roslyn into bin/Release/DriverRegression.exe (x86). Preserve the build log and TSV separately. The production run covers M.output, M.toggle, S.gears, S.cues, S.rate and P.*. Run S.enabled with Python only. Expect M.catalogue as a separate static check. M.policy and R.* explicitly skip because their fixtures require isolated compilation. Rejoin alone exits 2 on this runner. Run Python as well for full coverage. [CORE 028A](../Reviews/2026-12-28_Shift_Assist_028A/README.md) verified the Windows runner against the Release DLL and checked native persistence separately.

## Evidence and exit status

Standard output is tab-separated with category, id, status and detail. The all run orders Monitor, Rejoin, Shift and pit. Each case gets fresh state. An assertion failure ends that case and the runner continues.

| Category | Evidence boundary |
|---|---|
| PRODUCTION EXECUTION | Local Release assembly. Direct public pit API and reflection over internal Monitor and Shift types. Only count rows actually executed. |
| SOURCE-BASED EXECUTION | Unchanged C# source compiled with the documented fixtures below. Includes selected orchestration methods. |
| STATIC CONTRACT | M.catalogue pins the enum, severity and exact labels of all 21 CSV entries including repeated labels. No plugin execution. |
| INDEPENDENT MODEL | Separate reference calculations such as the [persistence probes](Audits/Persistence_Startup_006/README.md). No new model here. Expected literals are test oracles. |
| RUNTIME REQUIRED | Host acquisition, scheduling, rendering, hardware and installed behavior need separate evidence. |

PASS matches the expected trace. KNOWN prints the observed #942 outcome and remains visible with exit 0. SKIP names an unsupported group. FAIL or XPASS returns 1, including a changed known result even when all other rows pass. Usage, missing dependencies and build errors return nonzero. Require the expected rows as well as a successful exit. Never interpret an absent or skipped group as a pass.

### #942 handling

At 100 km/h with a car 100 m behind, feed raw time-to-threat values 1, 3, 7 or 12 seconds for DANGER, WARNING, CAUTION or CLEAR. Each descending pair starts fresh. The first lower sample is 10 ms after the seed. The present implementation resets severity to CLEAR before comparing. All six traces immediately publish the lower level.

For adjacent drops the independent expectation is the prior level on the first lower sample and until one millisecond before expiry, then the target at and after 600, 800 or 1000 ms respectively from that first lower sample. An intervening escalation must restart the hold. The runner checks the full trace against the immediate and held alternatives. Mixed traces fail. For nonadjacent drops, retaining the prior level flags a changed result for review. No skipped-level duration is endorsed. Decide that policy, invalid frames, rewind and EMA publication under [#942](https://github.com/Lalabot77/LalaRaceAssist/issues/942). After an approved fix, require the held trace unconditionally for resolved cases and remove their KNOWN classification. Never change a hold to match a failing observation.

## Isolation and ownership

- [Python runner](../../Tools/Test-Driver.py) copies MonitorSystem, RejoinAssistEngine, TrackLengthHelper, ShiftAssistEngine and PitServiceTimeModel into a temporary directory. It selects complete private members and field declarations from LalaLaunch by name and indentation. The selected text compiles in a partial MonitorFixture. No WPF initialization or plugin lifecycle runs. Recheck member boundaries and call sites after owner changes.
- [Monitor fixture](../../Tools/Driver/MonitorFixture.cs) supplies a fresh monitor, enabled setting, race phase, completed lap and in-memory log and CSV sinks. Only the decisions leading to those calls are covered. Writer settings, failure latch, lifecycle evidence path, file sharing, formatting and real log routing remain local checks. Feed already determined conditions to test arbitration. Verify upstream fuel health, driver authority, stale eligibility, impossible targets and pit events separately.
- [Stubs](../../Tools/Driver/Stubs.cs) bind unqualified DateTime and Stopwatch inside LaunchPlugin to a shared millisecond clock in the isolated assembly. Only subtraction, comparison, reset, restart and elapsed semantics used here are provided. No scheduler jitter, OS clock changes or independent monotonic drift. Shift uses its existing clock delegate. For future full-assembly timing tests consider a separately approved internal timestamp argument for assessment and elapsed inputs for alert timers.
- [Rejoin fixture](../../Tools/Driver/RejoinCases.cs) supplies a GameData sample, exact raw keys through a dictionary PluginManager (missing keys return null), typed arrays and a phase-only PitEngine. SimHub.Logging discards Info. No coercion, caching, connection or raw sensor validation. Session reset is explicit. A backwards position sample tests distance history, not host replay seek handling.
- Newtonsoft types only satisfy the unused pit converter signature. [Shift](../../Tools/Driver/ShiftCases.cs) checks engine decisions. [S.enabled](../../Tools/Driver/ShiftExport.cs) compiles the actual setting, toggle, getter registrations, AttachCore and snapshot resolver. It captures the host delegate and substitutes an in-memory System.Text.Json round trip for persistence. Windows settings files, the UI and native property discovery require separate checks. [Shared cases](../../Tools/Driver/Runner.cs) read the catalogue's first five simple comma-separated columns. Review parsing if quoting changes.

## Add a regression

1. Link the owning issue and canonical contract in the register. Identify whether the input belongs to an engine or its caller.
2. Add a stable suite-prefixed Case with a fresh owner. Supply only necessary synthetic fields with explicit units. Advance time in integer milliseconds. Exercise the boundary and a negative control. Keep production clocks and files untouched.
3. Prefer a shared Release/source case where possible. Keep host stand-ins out of the Windows compile list. For extracted members verify uniqueness, required fields and the owner call path. Never silently accept missing members.
4. Run twice and compare the TSV with the individual selection. Perturb an input in a disposable fixture and require the intended ID to fail with nonzero exit. Document remaining runtime evidence and review any XPASS before changing expectations.

## Related workflows

[Strategy](../../Tools/Test-Strategy.ps1) uses a separately built Release assembly, direct calls and reflection, including isolated storage. Keep its assertions and #901 evidence independent. [Engineer](../../Tools/Test-Engineer.ps1) owns team fixtures. [Dashboard contracts](Dashboard_Contracts.md) cover package structure and bindings. Use [replay guidance](SimHub_Replay_Testing.md) and the [deployment contract](CODEX_CONTRACT.txt) for optional installed tests. No hosted CI or release gate is added.
