# Race Engineer · Cloud package 2

17 December 2026 · [#899](https://github.com/Lalabot77/LalaRaceAssist/issues/899) · [#900](https://github.com/Lalabot77/LalaRaceAssist/issues/900) · [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904)

**Review decision** — Verify the candidate on the laptop before accepting the data presentation. A driver name can disappear during a handover. The entry and its history continue. A name returns on a coherent publication. No new incident forecast, frozen replay, approach highlight or active penalty indication.

|Evidence|Review focus|
|---|---|
|[Display and synthetic evidence](Display.md)|Identity joins, substitutions, effective order, missing data and all changed page bindings|
|[Exact package comparison](Package.txt)|18 scalar changes in four definitions against #956|
|[Individual flags](Flags.md)|#938 and #958, individual meaning, lost high bits and lifetime|
|[Approach selection](Approach.md)|#939 and #949, phase counterexample and proposed Messaging contract|
|[Laptop checklist](Laptop.md)|Build, recording windows, snapshot groups, visual and interaction checks|

## Branch and scope

Fetched main at `82e5581e8e8d0bc0b721d8676001c3b5abed3e03` after Strategy readability #936. [Parent draft #956](https://github.com/Lalabot77/LalaRaceAssist/pull/956) at `5575937347bf88490e4b579d8d591f9fbec125e7` supplies the regression runner and the suspension, recovery and pit-dismissal baseline exercised here. No review comments or threads were outstanding at inspection. [Package 1](../2026-12-17_Race_Engineer_Cloud/README.md) records the open findings. The owner accepted progression only. Review `codex/899-engineer-integrity-904-938-939` against `codex/899-engineer-cloud-931-932`. Recheck both heads if either moves.

Implementation, package and tests in [e9162a5](https://github.com/Lalabot77/LalaRaceAssist/commit/e9162a5926b1be260209e64114dbe9d05ab530c7). Roll back the pair together by reverting that commit on the task branch after checking subsequent edits. The complete prior plugin source and ZIP are at 5575937. The owner issue records the documentation commit and final head. No installed changes to undo.

**Behaviour changes** are confined to Engineer presentation, availability and cancellation of a local draft. EngineerSession consumes EngineerContext, indexed telemetry, PitObservation, Opponents, CarSA, H2H, the existing class resolver and local plan. Dashboard and desktop consume the same projected rows. LalaLaunch supplies only the class label and selected H2H outputs at its existing Engineer call. No change to calculations or selection by those owners, Strategy, driver learning, profiles, persistence, command authority or shared dashboards. Session time, two-second expiry, one-second class-row age, traffic order, existing dismissal and message priority remain in force. The accepted Overview construction and v0.2 detail layouts are preserved.

## Reproduce from the repository root

Use Python 3, .NET SDK 8 with its own Newtonsoft.Json, PowerShell 7 and a checkout containing the parent commit. These tools read the archive. None writes it.

```sh
python3 Tools/Test-EngineerCloud.py
python3 Docs/Reviews/2026-12-17_Race_Engineer_Cloud/scenarios.py
python3 Tools/Test-EngineerIntegrity.py
python3 Tools/Audit-Dashboard.py 'Dash Files/Lala-Race Engineer.simhubdash'
pwsh -NoProfile -File Tools/Test-EngineerDashboard.ps1
git diff --check 5575937 HEAD
```

|Level|Cloud result|
|---|---|
|Isolated compilation|PASS · Linux SDK 8.0.428, C# 7.3, temporary net8.0 console project. No simulator libraries or package restore from the network. Includes the production projection, H2H and actual owner data types or source excerpts. Omits the live Publish adapter, WPF, installed bindings and recording adapter.|
|Full production compilation|NOT RUN · Visual Studio MSBuild, .NET Framework 4.8 WPF generation and installed references unavailable. Production project and language targets unchanged.|
|Automated logic|PASS · 246 Engineer assertions including the prior endurance sequence, 64 CarSA and 29 Messaging characterization assertions, plus eight separate incident and replay proposal cases. Characterization succeeds when the existing defects reproduce.|
|Static package and integration review|PASS · 274 distinct RE properties including JS references and 20 local actions matched. ZIP and semantic checks, PowerShell structure, C# 7.3 syntax parse of all 11 affected C# sources, project and view XML and whitespace checked.|
|Installed integration|NOT RUN · compiled plugin, installed NCalc including 17 additional cell cases, WPF navigation, Strategy suite and private TSV unavailable.|
|Manual SimHub runtime|NOT RUN · no Windows host, recordings or simulator. Rendering, hit testing, live timing, attribution during source lag and cost require the laptop.|

Property Snapshot list reviewed: yes, with reason. The existing RE.* prefix in LalaLaunch.ResolvePropertySnapshotGroup routes the seven new strings and all changed Engineer outputs to CarOppH2H. No selector, capture cadence, group migration, setting, tooltip UI or logging changes. See [inventory](../../Internal/SimHubParameterInventory.md).

## Handoff

Pending decisions include the #931 denominator, #932 independent pause evidence, #938 lifetime and source validity, #939 subject and gap semantics and owner visual review. Keep unresolved issues open. At a usage limit finish active operations and record branch, HEAD, status including untracked files, test deltas, blockers and next step locally and on #899. On continuation check the issue, fetch heads and compare the tree before resuming. No merge, deployment, release or readiness approval.
