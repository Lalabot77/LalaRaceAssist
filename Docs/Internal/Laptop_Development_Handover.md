# Laptop development handover | Lala Race Assist

14 December 2026 · Windows · accepted overnight work · v1.1 development

**For repeat runs, start with [the single-screen workflow](#o-single-screen-runtime-check).** The [first laptop task](#m-first-laptop-task) is historical. You can reproduce the planner boundary cases without recordings, a running SimHub instance, the desktop's files or the PDF password. A compatible SimHub installation supplies build references. Do not apply the original offline patch over main.

## Machine register

Accepted main #999 (`a9a82659`, frozen comparison A `fca4620`). Windows observations remain at #988. Refresh the accepted baseline after merges. Update only changed fields at handoff, including active worktree branch/commit and installed DLL source, version and hash. Check local status before reuse. Unknown means unverified, never idle by implication. Keep paths private.

|Host and role|Worktrees last reported|Installed plugin and SimHub|Environment, inventory and limits|
|---|---|---|---|
|Desktop · primary|CORE 015 `codex/881-core-015-programme-reconciliation` at `37d4040` merged via #997. Confirm active trees locally.|9.13.11. Original installed DLL identity unconfirmed. Lab runs do not establish it.|Windows 26300.10253, MSBuild 17.14.60, .NET Framework 4.8. CORE 013 found 44/44. Serial runtime queue.|
|Laptop · reserve|CORE 014 closed. Worktree retention unknown.|9.13.11, original 1.1.0.0 restored, SHA-256 `D56C5EDE4140F71ECAD859C60E9F6F7005E11371CB6493060E86F87C3654B1AC`, source unknown.|Windows 26300.10251, MSBuild 18.12.3, .NET Framework 4.8. R02 archived, R05 missing at inspection. No active campaign.|
|Cloud · development and docs|CORE 015A `codex/881-core-015a-workflow` from #988 checked against #999, current tip on #881|No Windows host or candidate|Linux Git checkout. Inventory by records only. No installed runtime credit.|

Use [host inventory and evidence](Replay_Matrix_2026-12-14.md#host-inventory). Reserve independent worktrees and one exclusive SimHub session per machine. For repeat work apply [contract §8b](CODEX_CONTRACT.txt) and [replay safeguards](SimHub_Replay_Testing.md). Historical observations and the original commissioning example below confer no new assignment.

## Execution permissions

See [Codex permissions](Codex_Permissions.md) for Windows profiles, Cloud environments and testing narrow command rules. If permission profiles are active, keep that scheme and skip the older sandbox settings below.

The owner supplied the CORE 015 in-chat approval audit from Lala Dev Control Centre. It identifies **11 request types**. Some recurred. The number of manual clicks is unknown. Most work already had standing authority or specific approval. A Codex permission prompt can still occur when the sandbox, application or credential store controls access.

### Windows setup on each machine

1. Start in the trusted task worktree with the normal Windows account. In Codex settings choose workspace-write with approval on request where available. Respect managed policy. Keep Windows sandboxing, UAC and branch protections enabled. Avoid full access and globally disabling prompts.
2. For clients using [Codex configuration](https://developers.openai.com/codex/config-reference/), open the user configuration from settings (normally `%USERPROFILE%\.codex\config.toml`). Reconcile these top-level keys with existing settings before any section headings. Avoid duplicate keys. Apply user-wide defaults only if suitable for all projects. Otherwise use the session option below.

```toml
sandbox_mode = "workspace-write"
approval_policy = "on-request"
```

3. Create one private task evidence folder outside Git and sync services. When the CLI supports it, start from the worktree in PowerShell with the following example, replacing the path with that existing folder. The extra directory is writable. Omit it for tasks that only need workspace access.

```powershell
codex --sandbox workspace-write --ask-for-approval on-request --add-dir 'C:\LalaPrivate\CORE-016'
```

4. In the app, use an additional writable folder only where supported. Otherwise approve the specific checkpoint write when prompted. Keep credentials, personal folders, protected Git metadata, replay originals and the SimHub installation outside broad writable grants. No machine settings were changed by this documentation task.

|Machine|Routine access to configure where supported|Keep limited to the active task|
|---|---|---|
|Desktop · primary|Use the normal Windows account. Work in the dedicated checkout with build outputs and a private evidence directory. Let Codex mediate protected Git writes. Read installed SimHub references and selected replay families. Locate Visual Studio MSBuild with vswhere.|CORE 016 needs only its authorised build, test and recovery paths. CORE 017 needs read-only inventory access and report writes. Reserve the licensed host exclusively for assigned runtime work.|
|Laptop · reserve|Reuse its own checkout, MSBuild and private evidence directory when assigned. Check local grants independently. Keep SimHub and replay access idle by default.|For CORE 017 consult #989 and existing manifests first. If insufficient, request only the missing read-only metadata. No sync, launch or installation for inventory work. Confirm normal input access on the single display before a later authorised runtime run.|

### Apply the CORE 015 audit

|Observed requests|Practical permission choice|
|---|---|
|1. Fetch origin. 2. List and verify remote branches.|Verify the repository and origin first. Reuse one `git fetch --no-prune origin` result for local comparisons. Use `git branch -r` for the cached view and `git ls-remote --heads origin` for live checks when required. Prefer repository-scoped read access. Keep network prompts if the client cannot restrict the operation.|
|3. Push reconciliation. 8. Push evidence consolidation. 10. Commit and push evidence closeout.|Use the existing authenticated account. Inspect staged paths and destination. Group related changes into coherent commits and push the named task branch at handoff or a required checkpoint. Use a repository and branch constrained non-destructive operation if supported, otherwise approve individual Git writes in the client. No new owner decision for routine in-scope work.|
|4. Read repository and branch protection. 5. Use existing authentication to check automatic branch deletion.|Prefer the GitHub connection scoped to this repository or an existing Git Credential Manager / GitHub CLI session appropriate to the operation. Read repository metadata including `delete_branch_on_merge` and applicable branch protections through supported APIs. If access is insufficient, request the missing read capability only. Never extract tokens, persist credential-store access or change protection settings to perform a check.|
|6. Preview 15 deletions. 7. Execute the 15 approved deletions.|Keep preview and execution separate and individually scoped. A preview cannot authorise execution. Follow the [specific approval packet](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7867376709). Recheck exact tips, dependencies, worktrees, protections and approved list before action. Stop on drift. The completed approval cannot be reused. Never persist destructive permissions.|
|9. Save final programme status. 11. Save local continuity checkpoint.|Write tracked documentation inside the worktree and private continuity records in the designated evidence folder. Reuse the same paths across resumptions. Confirm the checkpoint is readable before closing. Keep private material out of commits.|

For example, with an already authenticated GitHub CLI, read just the automatic deletion flag. A missing value or denied request leaves the setting unverified.

```powershell
gh api --method GET repos/Lalabot77/LalaRaceAssist --jq '.delete_branch_on_merge'
```

### Remembered approvals and checks

- If the installed client offers automatic approval review and local policy permits it, consider it for routine sandbox escalations on the desktop. Check `codex --help` for `--approve-for-me` before using that CLI alternative. Keep owner decisions separate. Leave the reserve laptop on request until assigned.
- When offered, inspect the actual remembered rule, account, scope and duration. Prefer a narrowly scoped read operation or a task directory over a shell command prefix. Use direct, consistent commands so the client can recognise them. Avoid blanket permissions for Git, GitHub CLI, PowerShell, interpreters, arbitrary scripts or network access.
- A [Codex prefix rule](https://developers.openai.com/codex/rules/) can match additional arguments. Even a push prefix naming a branch can match a deletion flag appended later. Do not persist a push prefix, merge, force-push, deletion, credential access or security override. If the client offers only a broader rule, use a one-time approval. Where available, use `codex execpolicy check --rules <file> -- <command>` to inspect matching without running the command.
- Verify with `git status --short --branch`, a repository read and a private checkpoint save at the next authorised handoff. Confirm the expected scope in a later session. Review stored rules in the client or its active rules file and retire obsolete grants. Record recurring prompts by host and operation, including whether a manual click was observed. Do not infer click counts from requests.
- For authorised deployment, request only the required operation on installed `LaunchPlugin.dll` if blocked. Follow the [deployment and restoration procedure](SimHub_Replay_Testing.md). Keep normal host privileges. On denial record the exact operation, reason and minimum missing access. Continue independent work and update the machine register when access changes.

## A. Project orientation

Lala Race Assist is a classic WPF SimHub plugin for iRacing. It turns simulator data into race strategy, live fuel guidance, car and rival context, pit assistance, start and shift aids, warnings and saved reviews. The plugin owns calculations and actions. Dashboards render values and invoke controls.

Read [AGENTS](../../AGENTS.md), [Project Index](../Project_Index.md), [engineering contract](CODEX_CONTRACT.txt), [guardrails](Architecture_Guardrails.md) and [task template](CODEX_TASK_TEMPLATE.txt). Read the relevant [subsystem contracts](../Subsystems/README.md) before [RepoStatus](../RepoStatus.md) and the [development changelog](Development_Changelog.md). Subsystem contracts take precedence over status, then code. Code_Snapshot is orientation only. This document records a dated baseline and open questions. Keep future behaviour changes in their owning documents.

| Where to look | Responsibility and boundary |
|---|---|
| Root `LaunchPlugin.sln`, `LaunchPlugin.csproj`, `LalaLaunch.cs` | Build, SimHub initialisation, DataUpdate orchestration, lifecycle, actions and exports. Prefer local subsystem edits over adding work here. |
| [Planner](../Subsystems/Strategy/Fuel_Planner_Tab.md), [Fuel Model](../Subsystems/Strategy/Fuel_Model_Subsystem.md), [projection](../Subsystems/Strategy/Pace_And_Projection.md) | FuelCalcs plans. The Fuel Model owns live learning and tactical guidance. Preserve plan, pre-grid and runtime distinctions. |
| [Profiles](../Subsystems/Profiles/Profiles.md), [pit system](../Systems/Pit_System.md) | Profiles persist baselines and locks. PitEngine owns markers and pit events. PitServiceTimeModel supplies shared service assumptions. |
| [CarSA](../Subsystems/Traffic_Awareness/CarSA.md), [Opponents](../Subsystems/Race_Awareness/Opponents.md), [H2H](../Subsystems/Race_Awareness/H2H.md), [League](../Subsystems/Race_Awareness/League_Class_System.md) | Physical proximity, race order, head-to-head consumers and effective class cohorts respectively. Keep physical selection independent of league labels. |
| [Launch](../Subsystems/Standing_Start_Assist/Launch_Mode.md), [Shift](../Subsystems/Shift_Assist/Shift_Assist.md), [Rejoin](../Subsystems/Rejoin_Assist/Rejoin_Assist.md) | State, capture, cues and hazards. Separate live logic from WPF review and saved trace readers. |
| Root XAML and code-behind, Resources, Tools, Docs | Views and bindings, embedded defaults, standalone checks and documentation. Start with product and feature pages for visible workflows. Use [parameter inventory](SimHubParameterInventory.md), [log inventory](SimHubLogMessages.md) and [tooltips](Plugin_UI_Tooltips.md) for integration. |

Before edits report owner, dependencies, consumers, recent changes, invariants, risks, boundaries, behaviour impact, documentation and verification plan. Preserve update cadence, public names, action semantics, JSON compatibility, locks and ownership. No new dependencies, framework changes or global WPF overrides. Review `ResolvePropertySnapshotGroup` for any changed export. Use a clean dedicated branch from freshly fetched origin/main. Isolate unexplained changes. Follow standing authority in contract §1a, including separate approval for production merges and destructive operations.

## B. Baseline and history

[Current main](https://github.com/Lalabot77/LalaRaceAssist/commits/main/) is the transfer point. Resolve its exact SHA with section C after fetching. The immutable accepted production and harness commit is [603478aaadde8a168bf0f0152641e774ed4e7ba8](https://github.com/Lalabot77/LalaRaceAssist/commit/603478aaadde8a168bf0f0152641e774ed4e7ba8). The handover and publication documentation follow that commit. A newer main is expected to contain it. Use the ancestry check below rather than pinning a working branch to an older commit.

- `e9eaa49` integrated LIVE/MANUAL. LIVE follows valid session identity, race definition and tank with valid fallbacks. MANUAL protects selected inputs from telemetry. Mode is in memory. Refresh recomputes without implicitly reloading saved selections.
- `0acdd90` established the accepted Strategy layout. `7840587` was the pre-audit main. It restored profile-backed LIVE startup, condition-aware AVG/ECO/MAX retention, true zero leader delta and editable Stint Plan persistence. Valid canonical PreRaceMode wins over legacy aliases on load without rewriting legacy data. Embedded Sprint 20m starts No Stop. Populated user JSON remains authoritative.
- `f5dcfc8` preserved the encrypted review. `603478a` contains the six accepted changes below. The fresh build reports 1.1.0.0. [Release history](../../CHANGELOG.md) still marks v1.1 unreleased. No release tag or installer is implied.

| Accepted result | Implementation and regression boundary |
|---|---|
| Independent green live sources | FuelCalculatorView and its local converter colour only the final live suffix and genuine live helper. A zero delta can be green beside neutral profile pace. |
| Pending weather source | FuelCalcs.ResolveFuelChoice retains generic AVG with neutral wet/dry pending text until matching samples arrive. Preserve live ownership for reset and deadband. |
| Clear invalid stop time | Both validation exits clear FirstStopTimeLoss. The count setter notifies IsPitstopRequired. Session summaries reading an invalid plan see zero. |
| Fractional inputs | Existing SimHub sliders show up to two decimals for formation, both contingencies, lane loss and tyre time. Steps and stored precision are unchanged. |
| Tyre Time editor | ProfilesManagerView sizes the column from 42 to 160 units. Preserve numeric binding, lock and focus-loss update. |
| Confidence help | GlobalSettingsView refers to the chosen readiness threshold. Default 30%, range 0–100%. No preference migration. |

## C. Laptop first run

Use Windows PowerShell or PowerShell 7, Git, Visual Studio with .NET desktop development, the .NET Framework 4.8 developer pack, SimHub and Codex desktop. Check permissions, trusted source and free space. Do not bypass execution policy or modify unrelated host settings.

**1. Obtain a clean main.** For a new clone run `git clone https://github.com/Lalabot77/LalaRaceAssist.git` and `Set-Location LalaRaceAssist`. For an existing clone start at its root. Verify origin and inspect all local changes first. Preserve local commits and stop on divergence.

```powershell
git remote -v
git status --short --branch --untracked-files=all
if (git status --porcelain --untracked-files=all) { throw 'Review existing work before switching' }
git fetch origin
if ($LASTEXITCODE) { throw 'Fetch failed' }
git switch main
if ($LASTEXITCODE) { throw 'Check the local branch' }
git merge --ff-only origin/main
if ($LASTEXITCODE) { throw 'Resolve divergence with the owner' }
git rev-parse HEAD main origin/main
if ((git rev-parse HEAD) -ne (git rev-parse origin/main)) { throw 'Local main differs' }
git merge-base --is-ancestor 603478aaadde8a168bf0f0152641e774ed4e7ba8 HEAD
if ($LASTEXITCODE) { throw 'Accepted baseline missing' }
```

Record the SHA. To recover the exact publication revision even after subsequent development, run `git log -1 --diff-filter=A --format=%H origin/main -- Docs/Internal/Laptop_Development_Handover.md` in a full clone. The pre-closeout main was `7840587549320a3abaca7dea97f4a935354f2456`.

For implementation create a fresh task branch, for example `git switch -c codex/strategy-stint-investigation origin/main`. The read-only setup task needs no source edits.

**2. Resolve dependencies.** Locate SimHubWPF.exe using the actual shortcut target or running process path. Substitute its folder below. The desktop used `C:\Program Files (x86)\SimHub`, checkout `C:\Projects\Github\LalaLaunchPlugin` and VS 2022 Community. Neither those paths nor the monitor arrangement is portable.

```powershell
$sim = 'C:\Program Files (x86)\SimHub'  # replace if different
$env:SIMHUB_INSTALL_PATH = (Resolve-Path -LiteralPath $sim -ErrorAction Stop).Path
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$build = & $vswhere -all -products '*' -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1
if (!$build) { throw 'Visual Studio MSBuild is missing' }
$fx = Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8\PresentationFramework.dll'
if (!(Test-Path $fx)) { throw 'Check the Framework 4.8 developer pack' }
[xml]$project = Get-Content .\LaunchPlugin.csproj -Raw
$missing = foreach ($hint in $project.SelectNodes("//*[local-name()='HintPath']")) {
    $path = $hint.InnerText.Replace('$(SimHubInstallPath)', $env:SIMHUB_INSTALL_PATH)
    if (!(Test-Path -LiteralPath $path)) { $path }
}
if ($missing) { $missing; throw 'Check local SimHub references' }
& $build LaunchPlugin.sln /t:Rebuild /p:Configuration=Release '/p:Platform=Any CPU' /v:minimal /clp:Summary
if ($LASTEXITCODE) { throw 'Release build failed' }
$dll = (Resolve-Path .\bin\Release\LaunchPlugin.dll).Path
[Reflection.AssemblyName]::GetAssemblyName($dll).FullName
Get-FileHash $dll
& .\Tools\Test-Strategy.ps1 -SimHub $sim
```

Use Visual Studio MSBuild for WPF markup generation. C# 7.3, .NET Framework 4.8 and the Release project x86 target under solution Any CPU are deliberate. If references fail, check SimHub.Plugins, GameReaderCommon, SimHubWPF and companion assemblies in that installation. Missing InitializeComponent can indicate a WPF toolchain problem. Do not retarget or substitute SDK build results.

**3. Locate local inputs.** Resolve against the actual host, including any redirected paths. With the host closed, inventory these locations before testing.

| Relative to the observed SimHub installation | What to verify |
|---|---|
| `LaunchPlugin.dll` beside `SimHubWPF.exe` | Record current version and hash, or absence. Only deploy the plugin DLL. |
| `PluginsData\Common\LalaPlugin` | Protect at-risk data including CarProfiles, RacePresets, GlobalSettings, TrackMarkers, NativeClassNames, messages, shift data and backups. Protect Control Mapper settings separately under Common. |
| `Replays\IRacing` | Enumerate `*.telemetry.json` and matching `.telemetry.jsonidx` and `.telemetry.json.metadata` where present. Check the Replay Manager list. Do not invent missing metadata. |
| `Logs`, `Logs\LalaPluginData` and `Logs\LaunchData` | Locate current host logs, snapshots, LalaSessionSummaries, daily summaries and trace folders. Check configured launch paths and write access. |

**4. Deploy in scope.** Follow the [deployment procedure](SimHub_Replay_Testing.md). Skip replacement on an identity match. Check startup, plugin initialisation and Overview version. Recover failed deployments before continuing.

**5. Verify interaction.** Check Codex desktop can see and control the intended SimHub window, capture a non-sensitive screenshot and read the active log. Check actual DPI, focus, keyboard mappings and tool availability. Confirm the replay clock advances, Pause holds, Resume advances and Stop returns to Live. If desktop control is unavailable, report the limitation and complete offline checks. See section I for cleanup.

**Transfer separately if absent.** The owner expects most older recordings on the laptop. Check `20261005_101106` and `20261005_104221` (Caterham), `20261209_002845` (simulated Daytona 24-hour excerpt) and `20261202_215623` (mixed Suzuka/Daytona) first. Transfer missing replay families with sidecars privately. For league work obtain the correct Imola CSV, class definitions and event expectations. For matching historical forecasts use authorised copies of the relevant profiles, locks, markers, presets and service assumptions in an isolated baseline. Preserve laptop preferences. Dashboard packages, launch traces for saved-run comparisons and the PDF password are separate optional inputs. No desktop DLL, raw log or offline patch is required to build.

## D. Overnight evidence

Read the [full review and defect register](Overnight_Review_2026-12-14.md) and [matrix](Replay_Matrix_2026-12-14.md). The original [24-page review](../Reviews/2026-12-14/01-Runtime-review.pdf), [five-page matrix](../Reviews/2026-12-14/02-Replay-matrix.pdf) and [113-page gallery](../Reviews/2026-12-14/03-Screen-gallery.pdf) are encrypted. Download before opening and obtain the password privately from the owner. Gallery pages 1–108 match capture numbers. The PDFs predate acceptance and the additional replay analysis. Use current Markdown for publication, test selection and Daytona status.

| Race | Grid / learned / actual laps | Grid estimate / starting fuel | Recorded service and finish fuel | Grid burn / green burn | First driver seconds after zero, sampled / logged |
|---|---|---|---|---|---|
| Zandvoort 20 min | 12 / 12 / 12 | 15.1 / 15.50 L | None, 2.10 L left | 13.40 / 13.32 L | 44.4 / 44.2 |
| Imola 60 min | 35 / 35 / 35 | 118.1 / 77 L | One +44 L, 5.86 L left | 115.14 / 113.95 L | 39.5 / 39.5 |
| Algarve 25 min | 15 / 12 wet / 12 | 49.7 / 66 L | Four tyres and +27 L, 55.30 L left | 37.70 / 34.65 L | 49.9 / 50.0 |

Use starting fuel plus actual additions less finish fuel. Separate formation and reserve from operating consumption. Late Imola fell to 34 laps. Algarve changed weather and the driver elected to stop. Neither discrepancy by itself proves faulty arithmetic.

- Six recordings exercised in SimHub 9.13.11. The first repair build covered the three races and Daytona. The final build covered condition transitions, decimal readouts, assisted starts, rejoin, profile and settings restart, picker cancellation and practice/qualifying/race transitions. Repeated automatic loops count once.
- Daytona showed rejected partial and pit laps, dry confidence rising to 100%, independent sources and class vs physical targets in a rolling snapshot. Sampled H2H, LapRef, Shift target RPM, warning text and monitor state. Checked launch logs, profile locks and post-stop debrief. A profile change can survive shutdown without a second explicit save.
- Confirmed isolated distance and carry discrepancies, repeated finish timing and early diagnostic substitution. Requirements remain open for projections and weather. Exit rank, pit-line interpretation and profile consequences require investigation.
- Desktop Release rebuild passed with zero warnings/errors and 91 isolated checks. Desktop DLL SHA-256 `600BFB8E62304405F3001443C2E2C35E3AB2BA0F8BB9359CCBCB2CE2FF6F6032` matched deployment. Compare laptop deployment to its own build. Earlier runtime evidence stands separately. No connected simulator, physical controls, audio latency, enabled league race, full multi-stop race, nonzero repairs, pit command dispatch or end-to-end dashboard rendering verification.

## E. Strategy calculation investigation

Start with [FuelCalcs.cs](../../FuelCalcs.cs) and the [fixture](../../Tools/StrategyRegression.cs). Run section J first. Reproduce in its inert MANUAL, Profile, LapLimited model with a 100 s player lap (`1:40.000`), leader delta 0, 30 L maximum, 2 L/s refuelling, zero lane loss, tyres, formation, contingency and saving unless specified. This removes weather, presets and discretionary service. Keep the displayed breakdown, numeric fields and independent fuel ledger together.

| Case | Observed | Interpretation |
|---|---|---|
| 3.0 L/lap, 10, 11, 19, 20, 21 laps | 0, 1, 1, 1, 2 stops respectively. Stint sums match. | Whole ten-lap tanks are controls. Eleven laps with 1 L formation and either one extra lap or 3 L reserve give 37 L total and 7 L added. |
| 3.1 L/lap, 19 laps | 58.9 L, one stop. Start 30, add 27.9, schedule 9 + 9. | **Confirmed infeasible.** A full tank covers nine complete laps. Two stints cannot complete 19. At least two stops are needed. With 9 + 9 + 1, 2.1 L remains at each arrival after a full tank. A final 1.0 L addition would cover the last lap under these assumptions. |
| 3.1 L/lap, 21 laps | 65.1 L required, two stops, 9 + 9 + 3. Start 30, add 27.9 then 9.3. | **Confirmed excess.** The additions imply 67.2 L. After the second nine laps 2.1 L is still aboard. The last three laps need 9.3 L in the tank, only 7.2 L more. No reserve requested. |

In `CalculateSingleStrategy` compare `baseStopsRequired` from aggregate pit litres with the floored range of each actual tank. The fixed stop loop can end with distance outstanding. Inspect `fuelAtPitIn` after subtracting `lapsInNextStint` from `lapsRemaining`. The conditional comparing those two values can discard residual even when a final shorter stint follows. Check total distance, start plus additions less consumption, non-negative residual, tank headroom, reserves exactly once, no zero-progress loop, and arithmetic near equality before accepting a proposal. Preserve the distinction between litres added and target in-tank litres. Test both extra-laps and extra-litres modes, partial first tanks and no feasible full lap. Check planner summaries, next add, PreRace consumers and simulator together.

### Timer zero and the last lap

Switch the same fixture to TimeLimited, 75 L, 3 L/lap, no service, identical leader and player pace of 100 s. The middle row is an existing assertion for driver time. The neighbours are diagnostics.

| Minutes / clock | Displayed laps / fuel / driver extra | If fuel must cover the first crossing at or after zero |
|---|---|---|
| 19.99 / 1199.4 s | 12 / 35.982 L / 99.4 s | 12 laps, 36 L, 0.6 s |
| 20 / 1200 s | 12 / 36 L / 0 s | 12 laps, 36 L, 0 s under inclusive semantics |
| 20.01 / 1200.6 s | 12 / 36.018 L / 0.6 s | 13 laps, 39 L, 99.4 s |

`CalculateStrategy` derives a fractional distance, calls a provisional timed strategy, then calls again with an extended drive budget but the same distance input. `ComputeDriveTimeAfterZero` uses the remaining leader fraction (one full lap at an exact multiple) and a lower bound based on the elapsed driver fraction. `ApplyStrategyDriveTimeAfterZero` publishes estimates. Inspect the caps, displayed whole-lap formatting and driving-only TotalDriveTime separately from TotalTime including service. The observed asymmetry is reproducible. The right column is a **candidate interpretation**, pending agreement on exact ties, first leader vs player crossing, lapped drivers, pit delay, time precision and whether final-lap coverage is mandatory independently of reserve.

### Fuel Save vs. Time Loss

At 11 laps, 3.0 L/lap, save 0.30 L/lap at +250 ms/lap with no allowances. The base needs 3 L added (1.5 s), the saving plan fits 29.7 L. Current expectation is one stop saved and +1.250 s net. Zero saving and zero penalty at 20 min give zero differences. In `CalculateStrategy` follow both `CalculateSingleStrategy` calls. The alternate uses reduced burn, increased player pace and base seconds, with the shared initial distance. Compare identical inputs first, then crossing a stop threshold and changing timed distance. Decide whether equal duration or equal distance is the intended comparison. Preserve shared Default, IMSA and NEC service rules. No algorithm change is approved by this handover.

## F. Race finish and session lifecycle

Trace `LalaLaunch.UpdateFinishTiming`, `ResetFinishTimingState`, `ComputeObservedExtraSeconds`, `MaybeLogAfterZeroResult`, race finish snapshots and `SessionSummaryRuntime.OnDriverCheckered`. Use the [export contract](SimHubParameterInventory.md) for Race.EndPhase, Race.LastLapLikely and RaceFinish fields. Distinguish a timing log, a frozen snapshot and a persisted summary.

- Zandvoort `20261005_104221`. Continue beyond lap 12 through another checkered crossing. The first driver timing was +44.2 s, then +156.0 s with the same origin. The lapCompleted and checkeredFlag path assigns the driver timestamp again. Trace the first eligible event and subsequent ticks separately.
- Early After0Result driver values equalled the leader at 38.0 / 29.1 / 42.1 s for Zandvoort / Imola / Algarve. Driver events later gave 44.2 / 39.5 / 50.0. Current session time can substitute before a valid driver event. Decide whether provisional output should be marked or withheld.
- At Zandvoort green, remaining time was briefly −1 and LastLapLikely true, then false at 1197.3 s. State 4 accepts a non-NaN nonpositive time. The timer origin separately requires previous >0.5, now ≤0.5 and completed laps >0. Distinguish a missing sentinel, genuine zero and a late join.
- Check session ID/type changes, transient post-finish identity churn, the active snapshot deferral in states ≥5, sustained non-race reset after three ticks, explicit resets, rewind and restart. Use the Caterham transition file. A reset must permit the next genuine race without losing the previous frozen result early.
- The summary writer guards the active key and already-emitted row. A repeated timing log alone cannot establish a second row or profile corruption. Compare summary count and values, finish exports, learned profile fields and hashes before and after cooldown and the next reset. Do not change learning authority on this evidence.

## G. Wet weather

Use Algarve `20260122_144613`. LIVE Auto follows valid tyre condition, with explicit overrides retained. MANUAL owns its choice. In `FuelCalcs` inspect `GetProfileLapTimeForCondition`, `TryGetProfileFuelForCondition`, `ResolveFuelChoice` and the matching live windows. A valid wet average takes precedence within the profile path. A missing wet baseline can use the dry value times the track wet factor.

At the compound switch near 537 s, 103.8 s × 0.90 yielded 93.42 s and 16 projected laps. This is faster than dry. First clean wet pace was 131.895 s. Pit laps 3–4 and warm-up lap 5 were excluded. Wet lap 6 gave 3.100 L at 17% confidence. Dry samples stayed separate. The later wet reference was 127.489 s and 2.800 L. Reproduce once without wet history and again after learning and restart.

The accepted change only identifies a carried generic live average as neutral and pending until a matching window exists. It preserves numeric selection. Decide whether missing wet pace should be unavailable, dry, or independently scaled and how to expose uncertainty. A burn reduction alone is insufficient evidence for a pace rule.

## H. Pit Assist

Use [Pit Entry](../Subsystems/Pit_System/Pit_Entry_Assist.md), [markers](../Subsystems/Pit_System/Track_Markers.md) and [timing and loss](../Subsystems/Pit_System/Pit_Timing_And_PitLoss.md). Normal-speed measurements agreed with raw pit-road intervals.

| Circuit | Lane / stopped / travel, seconds | Service | Box / strategy, seconds | Class exit predicted / actual |
|---|---|---|---|---|
| Daytona | 94.81 / 60.62 / 34.19 | 72.84 L, four tyres | +0.6 / +17.0 | P9 / P6 |
| Imola | 44.48 / 17.07 / 27.42 | 44 L, fuel only | −0.5 / −18.9 | P23 / P3 |
| Algarve | 54.15 / 22.24 / 31.91 | 27 L, four tyres | −11.5 / +47.5 | Unavailable |

**Daytona remains an investigation.** A reading of 5686.6 m appeared about 23 ms after END on a 5687.3 m circuit. The [recording-by-recording comparison](Replay_Matrix_2026-12-14.md#daytona-marker-investigation) finds an older 2025 entry around 0.9661 and a newer 2026 group around 0.9586. The exit evidence is much closer together. Check build and segment, track 192 Road Course configuration, original entry and exit references, stored key, lock, profile generation and telemetry alignment. Repeat with matching contemporary markers at 1×, logging the line crossing and subsequent activation. Establish whether the wrap persists before proposing a code change.

For exit rank record native vs effective cohort, leader gaps and missing samples, timestamp, locked loss, service assumptions and actual drivers at exit. Compare against pit-in estimates, separately from grid estimates. Imola's locked 41.48 s vs 24.72 s candidate and changing service assumptions complicate interpretation. No exit predictor, marker or learning changes were made.

## I. Replay workflow

The [complete 44-file inventory and 11 test windows](Replay_Matrix_2026-12-14.md) is the maintained test list. Follow the [host procedure](SimHub_Replay_Testing.md) and [snapshot workflow](Property_Snapshot_Debug_Workflow.md). Compare the local library by stem, track, car and actual segment. Missing files are coverage gaps. Record any substitute explicitly.

1. Define expected behaviour, sensors, initial locks, host, build, clock and cleanup. Protect affected data per [preflight](SimHub_Replay_Testing.md#1-plan-and-preflight).
2. Start normally, confirm Overview and log, then replay. Accelerate only for scouting, long gaps and broad source transitions. Run continuously at 1× across launch, lap learning, pit entry through debrief, timer zero, finish and reset boundaries. Replay speed can alter wall-clock calculations. Daytona at 10× produced 9.47 s lane instead of 94.81. Accelerated data may persist into unlocked profiles. Never use contaminated learning as the next baseline.
3. Capture the raw clock, surface, lap count, session state, pit flag, fuel, service, source, projections, relevant exports and logs. Record screenshots before and after transitions and separate first crossing from cooldown. Close offline readers before host playback. Keep identifiable evidence outside Git. Label PASS, FAIL, PARTIAL, UNCERTAIN or NOT TESTED with reasons.
4. Follow [cleanup](SimHub_Replay_Testing.md#8-cleanup). Restore clock mode, disable temporary captures and preserve test evidence separately.

| Regression group | Procedure and expected evidence |
|---|---|
| Starts and rejoin | Watkins Glen `20250529_193726` has deliberately irregular starts and off-track manoeuvres. Use Ignore record timestamps if stuck at zero. Check automatic sequence through Logging, Completed and Idle, off-track, spin and wrong-way states. Synthetic timing cannot validate reaction times. Sebring `20250602_223556` is manual F3 testing at about 40, 57, 114, 140 (gear 2), 168, 185 and 198 s. Confirm manual activation, capture or abort and reset. |
| League | Imola `20260312_203911` was a league race. First establish native behaviour. Obtain the event roster, reload CSV-only mode with enabled matching classes and no player override. Compare membership, ranks, class leader, pit exit, H2H and finish to an independent order. Desktop roster overlap was only 23 of 45 sampled IDs. Validate unresolved and disabled fallbacks. |
| Race and fuel | Use Imola for one stop, Algarve for weather, Caterham `20261005_104221` for a sprint and `20261005_101106` for transitions. Verify distance, burn, source recovery, reset and cooldown against sections D–G. |
| Traffic, pit and shift | Use the Daytona files and controls in section H for physical vs class targets and marker history. Spielberg `20260616_133857` is an approach control. Monza `20260228_130755` is a gear/RPM control. Neither substitutes for physical hardware testing. |

## J. Automated regression harness

Run the [PowerShell runner](../../Tools/Test-Strategy.ps1) after the Release rebuild in C. From the repo root use `& .\Tools\Test-Strategy.ps1 -SimHub $sim`. The default path is the standard x86 Program Files SimHub directory. The runner locates Visual Studio Roslyn, references the framework and host assemblies, builds an x86 console executable under bin\Release and supplies its own log4net configuration. No test framework or active simulator is required.

[StrategyRegression.cs](../../Tools/StrategyRegression.cs) runs STA with invariant culture. It resolves local host dependencies and accesses the real compiled LaunchPlugin.dll. It redirects PluginStorage to a unique temporary root before writing fixture JSON. It constructs inert objects without plugin initialisation and sets private fields by reflection. Never point the fixture at real presets. Changes to field names can break the fixture independently of calculation results.

- Expect `PASS 91 checks` at this revision. Coverage includes bare and wrapped preset precedence and unchanged files, label splitting, authority loss and recovery, pending dry/wet, zero delta, reset and basis retention, exact-capacity stints, allowances, both invalidation exits, an exact clock multiple and simulator controls.
- Four `OBS` cases print regardless of assertion count. Compare 1199.4 and 1200.6 seconds and 19 and 21 laps against section E. A green run can still print an impossible strategy.
- For a new test, isolate the inputs and reset inherited fields. Compute the expected outcome independently. Exercise the production entry point and assert numeric values, notifications and rendered totals as appropriate. Include controls either side of every threshold. Run on the accepted baseline and feature branch. Check stale binaries, host version, field names, rounding and assumptions before classifying a failure.
- Use a diagnostic until the user agrees ambiguous requirements. Then record the rule in the canonical owner document and turn the agreed case into an assertion. Never change expected values solely to get a passing run. Real WPF, clocks, session lifecycle and persistence still require integration evidence.

## K. Visual redesign proposals

The accepted Strategy visual reference is `FuelCalculatorView.xaml`. Retain navy surfaces, teal panel borders and headers, cyan icons, consistent typography and spacing, blue actions, separators and green for genuinely live state with a text cue. Prefer keyed view-local resources and existing SimHub controls. Preserve precision, keyboard access, validation and bindings. Test narrow and wide hosts and 100%, 125% and 150% DPI.

**None of the five studies has implementation approval.** Before any redesign, inventory every current control, data field, command, dialog, visibility condition and keyboard route. For each, record current location and owner, proposed destination, interaction, persistence, disabled and empty states and a parity test. Resolve every unmapped capability before implementation. The table describes review goals only. Use a separate bounded task per view, then secondary dialogs.

| Study | Proposed improvement | Essential preservation checks |
|---|---|---|
| [Overview](../Images/OvernightReview/Overview.png) | Prioritise status, session and next useful action | Monitor, package versions, links, update states, no-session and error flows |
| [Settings](../Images/OvernightReview/Settings.png) | Group dependencies and advanced controls | Every expander, defaults, limits, diagnostics, league and persistence |
| [Profiles](../Images/OvernightReview/Profiles.png) | Keep identity and lock scope visible | Every sub-tab, create/copy/save, edits on switch, dry/wet statistics, precision and locks |
| [Bindings](../Images/OvernightReview/Bindings.png) | Make press type and conflicts legible | Host editor, all groups, assignments, clear/cancel, dynamic message slots and accessibility |
| [Standing Start](../Images/OvernightReview/StandingStart.png) | Distinguish active setup from the selected historical run | Preserve the complete analysis workflow detailed below |

The Standing Start study does not show how to reach every feature. Start the mapping at `LaunchAnalysisControl.xaml`, its code-behind and the hosted settings view. Preserve all current and historical data, launch settings, summary and trace paths, results dwell, existing file format, folder changes, refresh, file selection and loading, existing delete flow and protected completed traces. Keep detailed summaries, all raw telemetry columns, both plot selectors, comparisons, true and normalised scales, time-range zoom, axes, crosshairs and cursor readout. Test switching between saved launches, a trace from a different car, no file and invalid file, with the active profile unchanged. Compare with the [current workflow](../Features/Standing_Start_Assist.md) and gallery pages 89–98. Do not silently remove, simplify or bury an existing capability.

## L. Prioritised backlog

| Order | Task | Dependencies and exit evidence |
|---|---|---|
| 1 | Stint feasibility and residual accounting | Begin with isolated lap-limited cases. Confirm full distance, conservation, caps and simulator parity before timed extensions. |
| 2 | Timer zero and final-lap semantics | Agree leader, tie, fuel and lapping rules. Use common controls from step 1 and compare all downstream displays. |
| 3 | Race finish and session lifecycle | Capture independent event traces in parallel with steps 1–2. Confirm first finish, reset and persisted rows before changing logic. |
| 4 | Wet pace fallback | Can investigate independently using Algarve and fresh profiles. Agree separate pace/burn requirements. |
| 5 | Pit Assist | Gather matched marker sets and league roster independently. Reproduce wrapping and exit-rank discrepancies before any proposal. |
| 6 | Usability and diagnostics | Check idle validation, keyboard conflicts, clipping and shutdown save expectations. Count actual writes and repeated reset/validation logs before optimisation. |
| 7 | Plugin-wide visual work | Inventory can proceed independently. Approve each mapping and prototype before its own implementation and regression task. |
| 8 | Full regression and release preparation | Rebuild, run assertions and agreed replay controls, obtain separate hardware/live evidence where required, review docs, dashboard compatibility and [release checklist](Release_Checklist.md). |

## M. First laptop task

Historical commissioning transcript only. Do not rerun this block or reuse its authority or backup scope.

Paste the following into a new Codex task opened in the laptop checkout. The scope is a baseline check with reversible deployment and replay testing.

```text
Establish the Lala Race Assist laptop baseline. Read AGENTS.md, Docs/Project_Index.md, Docs/Internal/CODEX_CONTRACT.txt, architecture guardrails, task template, relevant subsystem docs, RepoStatus and recent development history. Use Docs/Internal/Laptop_Development_Handover.md sections B, C, I and J and the current Markdown replay matrix.

Do not implement fixes, edit source, commit, push or create a release. Check all Git changes and stop before modifying a dirty checkout. On a clean checkout fetch origin, update main by fast-forward only and verify local and remote SHAs and ancestry of 603478a. Locate Visual Studio MSBuild and the actual SimHub path. Check references, build Release / Any CPU with .NET Framework 4.8 and C# 7.3, record warnings, errors, version and SHA-256. Run Tools/Test-Strategy.ps1 with the local SimHub folder. Report assertion count and the four observations separately.

For this baseline check I authorise closing and restarting SimHub, backing up the existing plugin DLL, settings and histories, deploying only a successful Release LaunchPlugin.dll when needed, and exercising an existing replay. Preserve all unrelated data. Verify installation hashes and plugin startup. Roll back a failed deployment and stop runtime testing. Do not bypass OS approvals. Verify desktop interaction capabilities. Inventory the local replay library against the matrix, including October Caterham and December Daytona. Check whether the event roster is available without disclosing personal information.

Use an available representative replay, preferably an older Imola or Algarve recording, and verify advancing telemetry, pause, resume, profile/live sources where available, stop and reset. Use 1× around measured events. Do not send pit commands or change hardware mappings. Archive test evidence privately, restore only test-induced profile/settings/history changes from verified backups with the host closed, and return the host to its initial state. Report unavailable tests honestly.

Return separate compilation, automated logic, static/integration and manual SimHub results, missing assets, current SHA and clean status. Include the Property Snapshot review statement. Stop before any calculation or UI changes.
```

## N. Decisions still required

1. What is the intended final reserve and surplus policy, including infeasible tanks, minimum additions, service rounding and a fractional final stint?
2. At timer equality which crossing ends the race? Which leader governs, how are lapped drivers and pit delays treated, and must fuel always cover the final crossing? Compare simulator plans at equal time or distance?
3. Which finish event is authoritative for diagnostics, exports and persistence? How should a late join, rewind, unknown timer or provisional observation appear?
4. Should missing wet pace use dry pace, an independent factor or no estimate? Should a pending generic burn remain eligible, and how should confidence appear?
5. Which marker sets and league roster apply to each event? What services and class basis should exit prediction assume? Establish comparable evidence first.
6. Should unsaved profile edits survive switching and exit? Agree any keyboard, precision, idle validation or diagnostic changes separately.
7. Approve a complete control map and navigation for each redesign, especially saved launch analysis. Agree release gates for connected driving, hardware, dashboards and remaining regression gaps.

Acceptance covers the six bounded fixes. These questions and the studies remain proposals.

## O. Single-screen runtime check

Follow the [shared replay procedure](SimHub_Replay_Testing.md) for future tests. This section records the laptop setup for [#905](https://github.com/Lalabot77/LalaRaceAssist/issues/905) on 14 December 2026. The first-run checklist in M is historical once commissioning is complete.

**Launch.** On this laptop, turning off SimHub's own administrator preference left the executable's all-users Windows Compatibility setting **Run this program as an administrator** enabled. The owner cleared that setting. No global Windows policy change was required. Use the ordinary SimHub shortcut and check the new session in `Logs\SimHub.txt` for non-elevated execution. Recheck both settings with the owner if controls ever become read-only again. Do not elevate the automation helper.

**Windows.** SimHub 9.13.11 opened as **SimHub - IRacing** on one display. Replay Manager appeared inside the host capture. **Replay Controls** was a separate window that covered part of Strategy even after switching back to the host. Minimize the controls and reactivate the host. Restore the controls by title when needed. All tested windows were reachable without changing display settings or selecting a saved monitor.

**Short regression run.** Start in Strategy LIVE and use the [Imola full race](Replay_Matrix_2026-12-14.md#repeatable-checks) dated 12 March 2026. Match the McLaren 720S GT3 EVO, Imola GP and 1 h 07 min 42 s in Replay Manager. While paused on the grid, select 2× and return to 1× by mouse. The left arrow did not reliably move the slider. Resume with recorded timestamps and run uninterrupted through lap four. Compare formation and race running in Available properties with the dashboard. Check the fuel log for sample acceptance. On this run the first lap failed the pace check, the next three were accepted and Strategy changed from profile to live dry fuel. Treat this as an observation. The stable number can hold when its source changes.

**Renderers.** The Strategy dashboard opened as **Lala-Strategy Dash (WPF Renderer)**. The existing Alerts overlay had no saved layout. A temporary layout minimized the host. Reactivating it exposed an owned **Overlay edition** dialog. **OK** opened **Overlay control : Unsaved**. Close that layout without saving and recheck the original autostart state. Alert content and all package combinations remain separate checks under [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904).

**Reset and exit.** Choose **Live** in the host. Strategy returned to waiting with no detected car, track, tank or race length, zero totals and an empty stint breakdown. Profile values and the last car and track in Overview remained until restart. Return to Overview, focus the host and use **Alt+F4**. Confirm plugin shutdown, `Final Exit` and process exit. Both launches ran without a prompt. After restart, Overview showed Loaded with no car or track detected. No operator input was needed for this sequence.

**Data and limitations.** Before each run, follow [preflight](SimHub_Replay_Testing.md#1-plan-and-preflight) and [cleanup](SimHub_Replay_Testing.md#8-cleanup). Here the backup covered `LaunchPlugin.dll`, all of `PluginsData`, `Logs\LalaPluginData` and `Logs\LaunchData`. Even a short replay changed dry sample counts and native classes, added a backup and a trace, and updated SimHub's own fuel history, database and window state. An idle launch also rewrote host settings and rotated backups. Compare against the immediate pre-run snapshot after each shutdown. Check other plugins separately if browsing properties reports errors. Third-party sector reads failed on this run while Lala telemetry continued.
