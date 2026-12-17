# Dashboard contract audit

Run from the repository root with Python 3.9+ and optionally Node 18+ on PATH. On Windows use `py -3` in place of `python3`. No pip, npm, SimHub, network or extraction step is needed. Use trusted local exports. The audit reads ZIP members into memory and has no hostile archive size limits.

```sh
python3 Tools/Audit-Dashboard.py --contracts
python3 Tools/Audit-Dashboard.py --contracts --details
python3 Tools/Audit-Dashboard.py --contracts --json > dashboard-report.json
python3 Tools/Audit-Dashboard.py --contracts "Dash Files/Lala-Race Engineer.simhubdash"
python3 Tools/test_dashboard_contracts.py
```

Keep reports outside release assets and Git. They include expression text. PowerShell 7.4+ preserves native stdout bytes when redirecting. In Windows PowerShell use `| Out-File -Encoding utf8 dashboard-report.json`. Check `$LASTEXITCODE`.

This is an advisory check under [#950](https://github.com/Lalabot77/LalaRaceAssist/issues/950). Keep the [release checklist](Release_Checklist.md), [Dash Studio process](../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md), Engineer checks and host review under #904. The owner accepted the advisory tooling in #966. Windows verification and dashboard corrections remain open. No CI or release gate changes.

## Reading results

The default contract set comes from every manifest asset's releaseAudit.package. Additional positional ZIPs extend that set and need distinct filenames. Without `--contracts` the existing positional structural audit still works independently. The version audit also remains independently runnable.

|Exit|Meaning|
|---|---|
|0|No confirmed errors. Check warnings and unresolved work before drawing conclusions.|
|1|One or more errors, including existing defects and noncritical assets.|
|2|Usage or input failure preventing a report.|

JSON includes package counts, source inventory, severity totals by group and findings. Each ID hashes package, rule and referenced name with SHA-256 truncated to 12 hex digits. Sites retain document, screen, nearest named item, JSON pointer or script line, and expression or action where applicable. Package-wide checks leave inapplicable fields blank. Repeated NCalc reads within one formula count once per name. Compare reports from the same Python and Node versions. For a future reviewed baseline, store the accepted commit, IDs, site pointers, owning issues and review dates separately. Compare sites as well as IDs so another copy of an old defect is visible. No baseline suppresses output or changes exit codes.

- **ERROR** includes unreadable packages, structural failures, unknown qualified static plugin names, mismatched versions, unbalanced delimiters and Node syntax failures.
- **WARNING** includes case drift, suspected wrong prefixes, unqualified dotted plugin names, deprecated reads, removed providers, missing helper declarations and uncertain local resources.
- **INFORMATION** includes possible external dependencies and ambiguous unqualified single names such as SessionTypeName. Check provider presence, missing-value behavior and native collisions manually.
- **UNRESOLVED** includes unsupported dynamic registrations, computed references, unknown interpreters and skipped Node checks. An unresolved registration makes unknown names of the same kind uncertain.

## Evidence and limits

The existing [structural tool](../../Tools/Audit-Dashboard.py) checks CRC, case collisions, root identity, IDs, linked layers, widgets and GoTo targets. Its standalone output also reports naming, repetition and font metrics. [VersionManifestAudit](VersionManifestAudit.py) checks assembly and embedded manifest alignment, asset schema, required keys and root metadata. Contract mode reuses both and adds exact package/root naming, helper ID and version, the assembly source family and inclusive lower/exclusive upper requiresPlugin range. Head2Head keeps its spaced logical key. Shared widgets inherit root versions. Actual loaded assembly and installed/available state still need host checks.

[Registration inventory](../../Tools/dashboard_inventory.py) extends the [Task 005 analysis](https://github.com/Lalabot77/LalaRaceAssist/blob/16c194592cf74749e9c5140e16a176a35a39f0ad/Tools/Technical_Health_2026-12/inventory.py) with project Compile inputs, method scopes, source constants, call arguments, bounded loops and Engineer field/action arrays. It recognizes AttachCore, conditional AttachVerbose, direct AttachDelegate/AddProperty, AddAction and Engineer delegates. Aliases are accepted when registered. Group hints follow ResolvePropertySnapshotGroup prefixes and RawDebug fallback for core getters. The JSON mentioned flag compares literal tokens in [SimHubParameterInventory](SimHubParameterInventory.md), [Dash Integration](../Subsystems/Dashboard_Management/Dash_Integration.md) and [UI tooltips](Plugin_UI_Tooltips.md). Families, shorthand and prose make this an approximate comparison. A missing literal alone proves no defect. Provider mentions use the same documents.

The scanner models current C# patterns. Changes to wrappers, indentation of unbraced Engineer loops, preprocessor branches, multiline declarations, registration reachability or generated formats can invalidate expansions. Recheck source and add fixtures when these change. Review unknowns before acting. External and native names lack an authoritative inventory. The removed provider policy follows the [dependency audit](iRacingExtraProperties_Dependency_Audit.md).

[Contract checks](../../Tools/dashboard_contracts.py) walk all definitions, even hidden and unused ones. They inspect TriggerAction literals and bindings, NCalc bracket reads and balanced delimiters, JavaScript $prop calls and the bundled ExpectedVersion construction. Node compiles function bodies and scripts without invoking them. Node and SimHub dialects can differ. Computed strings, regular expressions, templates, alternate helper definitions, dynamic resources, overrides and full NCalc semantics need review. Resource coverage includes declared image names used in static image fields, nested .ressources archives and local file hints. Unused image catalogue rows are ignored. Native library paths and case differences on Windows need care.

## Cloud control runs on 82e5581 and e752b84

[Task 005 findings](https://github.com/Lalabot77/LalaRaceAssist/blob/16c194592cf74749e9c5140e16a176a35a39f0ad/Docs/Internal/Audits/Technical_Health_2026-12/03_Dashboard_Audit.md) still reproduce. Six official packages contain 60 documents, 109 screens, 3,891 items, 4,239 NCalc and 15 JS formulas, six scripts and 212 action entries including None and formula bindings. The inventory found 2,347 properties and 127 actions, with 523 and 54 literal documentation matches respectively.

|Evidence|Disposition|
|---|---|
|Driver, Alerts and Strategy LaunchToggle use ToggleLaunchMode|Three errors, #943|
|Strategy PitExitPos FontSize reads PredictedGapAheadSeconds and PredictedGapBehindSeconds on MainScreen-Basic and MainScreen|Two error groups, four sites, #944|
|VerticalTrafficBar helper v1.0.9 versus root and manifest 1.1.0|One error, #950. No visible impact established.|
|Strategy TrackLearning PitData fallback lacks LalaLaunch prefix|Warning, #944|
|Driver OnTrackOpp reads deprecated Radio.TransmitFrequencyName on Main, Ahead and Behind|Warning, #904|
|Strategy ShiftLearning G7 unlocks while G1–6 toggle|Both actions exist. Intent needs a control specification and interaction test under #960. No parity heuristic.|

The advisory command returns 1. There are six error groups, 23 warnings including casing, 16 informational groups and zero unresolved groups with Node. Check ATSR_Hub, ShakeITMotorsV3Plugin and PersistantTrackerPlugin fallbacks. No rendering, reachability, touch or telemetry verdict follows from this scan.
