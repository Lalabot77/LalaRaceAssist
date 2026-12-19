# Separate process against the local Release DLL. Never deploy the plugin.
param(
    [ValidateSet('all','monitor','rejoin','shift','pit')] [string] $Suite = 'all',
    [string] $SimHub = 'C:\Program Files (x86)\SimHub'
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$bin = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' |
    Where-Object { Test-Path (Join-Path (Split-Path $_) 'Roslyn\csc.exe') } | Select-Object -First 1
if (!$bin) { throw 'Visual Studio MSBuild and Roslyn required.' }
$csc = Join-Path (Split-Path $bin) 'Roslyn\csc.exe'
$SimHub = (Resolve-Path -LiteralPath $SimHub).Path
& $bin "$root\LaunchPlugin.sln" /t:Rebuild /p:Configuration=Release '/p:Platform=Any CPU' "/p:SimHubInstallPath=$SimHub" /v:minimal | ForEach-Object { [Console]::Error.WriteLine([string]$_) }
if ($LASTEXITCODE) { exit 2 }
$dll = "$root\bin\Release\LaunchPlugin.dll"
[Console]::Error.WriteLine("$dll $([Reflection.AssemblyName]::GetAssemblyName($dll).Version) SHA256 $((Get-FileHash $dll).Hash)")
$exe = "$root\bin\Release\DriverRegression.exe"
$framework = Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8'
& $csc /nologo /langversion:7.3 /target:exe /platform:x86 /nostdlib /noconfig "/out:$exe" "/r:$dll" `
    "/r:$framework\mscorlib.dll" "/r:$framework\System.dll" "/r:$framework\System.Core.dll" `
    "$PSScriptRoot\Driver\Runner.cs" "$PSScriptRoot\Driver\ShiftCases.cs" | ForEach-Object { [Console]::Error.WriteLine([string]$_) }
if ($LASTEXITCODE) { exit 2 }
& $exe $Suite.ToLowerInvariant() "$root\Docs\Internal\MonitorSystem_Messages.csv" $SimHub
exit $LASTEXITCODE
