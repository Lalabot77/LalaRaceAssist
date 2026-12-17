# Daytona 2027 · Race Engineer cloud review

17 December 2026 · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [#899](https://github.com/Lalabot77/LalaRaceAssist/issues/899) · [#900](https://github.com/Lalabot77/LalaRaceAssist/issues/900) · [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904)

**Owner review** — The candidate withdraws stale publications during resume, clears interrupted stint points, preserves damaged first saves, validates fuel report pairs and scopes dismissal to observed visits. Keep incident predictions and replay freeze disabled pending evidence. No detail redesign, approval to deploy or readiness conclusion.

|Review|Decision to make next|
|---|---|
|[Incident counters, flags and rules](Incidents.md)|Match event configuration and Race Control edges before selecting a denominator or active status.|
|[Paused replay](Replay.md)|Confirm a supported independent host signal and seek/stop invalidation path.|
|[Traffic and competition](Traffic.md)|Resolve approach identity, rating cutoff, PB scope, driver attribution and projection evidence.|
|[Reliability and synthetic results](Reliability.md)|Review recovery policy and check matched driver parity, repeated visits and endurance.|
|[Every screen and widget](Dashboard.md)|Review missing-state labels, font substitution, selectors, shared controls and provisional routes.|
|[Laptop verification card](Laptop.md)|Run Windows checks, paired recordings, transport probe and physical review. Keep connected limitations explicit.|

## Verification at 0395aae

|Level|Outcome|
|---|---|
|1 · Compilation|**NOT RUN** for LaunchPlugin.sln Release / Any CPU. Linux lacks Visual Studio MSBuild, .NET Framework 4.8 WPF and installed host assemblies. No solution warning/error count. Isolated C# 7.3 compilation succeeded using .NET SDK 8.0.428 with five CS0649 warnings from excluded assignments (Rival Key, Last, Offset, PaceDelta and _currentRows).|
|2 · Automated logic|**PASS** 209 isolated Engineer assertions including long event, storage and alert edges. **PASS** eight [Python proposal tests](scenarios.py), independent of production. Windows binding suite, recorded adapter, WPF and Strategy regression **NOT RUN** here.|
|3 · Static and integration|**PASS** for git diff checks, archive structure, 17 root definitions, 528 root items, five widgets, 270 RE references and 20 local actions. Reviewed source owners, sidecars, fonts and route/guard gaps. Installed NCalc, JS execution, native import/export and live integration **NOT RUN**.|
|4 · Manual SimHub|**NOT RUN**. No installation, Windows machine, private recording access, renderer, tablet or connected simulator. Earlier reviews supply context only.|

Property Snapshot list reviewed: yes, with reason. ResolvePropertySnapshotGroup routes RE.* to CarOppH2H, including StintPoints, Storage and PitPopup. No new export or action. No change to driver authority, learning, profiles, shared calculations or dashboard bytes.

## Reproduce from the repository root

Use Python 3, the .NET 8 SDK and PowerShell (tested with 7.4.13). No SimHub installation required for these checks.

```sh
python3 Tools/Test-EngineerCloud.py
python3 Docs/Reviews/2026-12-17_Race_Engineer_Cloud/scenarios.py
python3 Tools/Audit-Dashboard.py "Dash Files/Lala-Race Engineer.simhubdash"
pwsh -NoProfile -File Tools/Test-EngineerDashboard.ps1
git diff --check 82e5581...HEAD
```

The [cloud runner](../../../Tools/Test-EngineerCloud.py) builds a disposable net8.0 executable using the SDK's Newtonsoft.Json, with no package download or production project edit. It copies the core source, retains the real NativeCarRow definition and removes the host-bound Opponents adapter and null owner arguments from temporary copies. It skips installed bindings and private replay reader. It checks the RE registration lists against the archive separately. Recheck extraction boundaries if source signatures change. This is a subset of production paths on a different runtime. No fake host assemblies. [Windows procedure](Laptop.md) remains authoritative.

## Checkpoint and rollback

Branch `codex/899-engineer-cloud-931-932`. Clean fetched main and rollback reference [82e5581](https://github.com/Lalabot77/LalaRaceAssist/commit/82e5581e8e8d0bc0b721d8676001c3b5abed3e03) includes #935 and #936. Commits [484ddd8](https://github.com/Lalabot77/LalaRaceAssist/commit/484ddd8176c7b877b00dc009ea5c7b9aafde542b) for session/recovery, [fe78521](https://github.com/Lalabot77/LalaRaceAssist/commit/fe785210e2ce4bda84ccee7d99462dd6fa44f64a) for visit dismissal and [0395aae](https://github.com/Lalabot77/LalaRaceAssist/commit/0395aae1c059d4a4afff1eef628c4c1a02b5d4a8) for confirmation timing. The final review commit and draft link are recorded on #899. For source rollback leave the draft unapplied or revert this series newest first in an isolated branch. Preserve later Strategy work. No installation changed.

Impact is user-facing and internal. The subsystem, inventory, recovery and usage guidance, project index, status and development changelog reflect the candidate. README, Quick Start and feature installation steps need no change. No release notes. Keep reports as development evidence only, review retention before merging and exclude from packaging. No private captures or identifiers included. On interruption recheck #899, branch, HEAD and all local changes against the checkpoint before continuing.
