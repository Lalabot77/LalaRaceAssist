param(
    [string] $SimHub = 'C:\Program Files (x86)\SimHub',
    [string] $Evidence = (Join-Path $env:TEMP ("EngineerView-" + [guid]::NewGuid()))
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$release = Join-Path $root 'bin\Release'
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$compiler = & $vswhere -all -products '*' -find 'MSBuild\**\Bin\Roslyn\csc.exe' | Select-Object -First 1
$fw = Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8'
$exe = Join-Path $release 'EngineerViewRegression.exe'
& $compiler /nologo /langversion:7.3 /platform:x86 "/out:$exe" "/r:$release\LaunchPlugin.dll" "/r:$fw\PresentationCore.dll" "/r:$fw\PresentationFramework.dll" "/r:$fw\WindowsBase.dll" "/r:$fw\System.Xaml.dll" "$PSScriptRoot\EngineerViewRegression.cs"
if ($LASTEXITCODE) { throw 'View test compilation failed.' }
[void][IO.Directory]::CreateDirectory($Evidence)
& $exe $SimHub "$release\LaunchPlugin.dll" $Evidence
if ($LASTEXITCODE) { throw 'View regression failed.' }
"Isolated synthetic WPF renders in $Evidence"
