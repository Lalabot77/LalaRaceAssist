# Build, deployment and dependency evidence · TH16 #955

LaunchPlugin.sln 6–17 contains one classic C# project with Debug and Release Any CPU configurations. LaunchPlugin.csproj 1–41 targets .NET Framework 4.8, C# 7.3, library LaunchPlugin, deterministic output, Debug symbols and optimized Release. Release explicitly selects x86. Debug lacks that explicit platform target. Keep solution and process platform distinct. Properties/AssemblyInfo.cs 32–34 identifies assembly/file 1.1.0.0 and informational 1.1.0. A version match alone cannot distinguish accepted builds.

The project XML contains 82 Compile, 12 Page, 24 Reference, 3 EmbeddedResource and 6 conditional Resource entries. All listed source/page/resource paths exist. WPF markup compilation and actual references remain unverified in Cloud.

|Dependency|Role and confidence|
|---|---|
|GameReaderCommon, SimHub.Plugins, SimHub.Logging|Direct telemetry types, plugin entry points/extensions, XAML styles/UI and logging. Build and host dependencies. Preserve host-provided identity.|
|Newtonsoft.Json|Direct serialization, converters and JToken compatibility checks. Build and runtime. No explicit Private=false here. Engineer runner reads bin/Release/Newtonsoft.Json.dll. Check actual copy-local output.|
|log4net|Host logging dependency candidate. No direct namespace hit. Logger return types or metadata may require resolution. Do not remove based on using statements.|
|NCalc|No direct plugin reference by namespace found. Direct test consumer in Tools/EngineerBindings.cs 15/135 and Test-Engineer.ps1 L7. Host expression engine dependency is separate from project necessity.|
|MahApps.Metro, AvalonDock, GongSolutions.WPF.DragDrop, SimHubWPF.exe|Referenced by HintPath. No explicit namespace match in production C# or XAML scan. Potential indirect styles, assemblies or historical dependencies. SimHubWPF also lacks explicit Private=false. Unknown removal safety.|
|Framework|System, Core, Drawing, Windows.Forms, Xaml, Xml.Linq, Data.DataSetExtensions, Data, Net.Http, Xml, Microsoft.CSharp, PresentationCore, PresentationFramework and WindowsBase. Framework targeting pack and WPF required. Verify individual transitive references locally. Net.Http supports Overview checks and Forms keys support command handling.|
|Embedded and optional|NativeClassNames.json with logical name, ShiftAssist_DefaultBeep.wav and version manifest embedded at 205–207/260/263. Six preview PNGs conditional at 264–269. SimHub-property-catalog.json and sample JSON are reference data, not additional embedded defaults.|
|External services and dashboard facilities|DashboardAvailableVersionManifest.cs 79–104 limits the remote fetch to metadata, five-second timeout, unavailable result on failure. Preserve separate installed, bundled and available states. ShakeIT is also an optional trace source (L28065–72). ATSR and PersistantTracker references are dashboard-side in the audited expressions. Lovely integration optional. No evidence supports restoring RSC.|
|Tools only|Python standard library, Node for these probes, Windows PowerShell and VS compiler/MSBuild for project runners, installed host and WPF for integration. No production additions.|

## Reproducibility experiment

1. From clean accepted and candidate worktrees locate Visual Studio MSBuild with vswhere per CODEX_CONTRACT §8a. Record toolset, framework pack, actual host build and resolved paths privately. Compare SIMHUB_INSTALL_PATH override with default ProgramFiles(x86) SimHub. Supply matching -SimHub to the applicable runners. Inspect reference resolution and generated WPF fields.
2. Rebuild Debug and Release with solution Platform=Any CPU. Record warnings, errors, architecture, DLL versions, SHA-256 and actual copied assemblies. Never package the host directory or infer that a copied executable is redistributable. Compare embedded resource names and preview loading.
3. Only in a separately authorised candidate, test a single apparently unused reference at a time. Require clean rebuild, assembly reference diff, all runners, host load, styles and full navigation. Stop if any indirect consumer fails. Preserve NCalc access for the fixture regardless of project decision.
4. Run VersionManifestAudit and all six contract checks before packaging. Keep the two unlisted exports, Engineer candidate, extracted material and research tooling outside the release selection unless explicitly included. No retarget, substitute DLL, deployment or publication in this audit.
