# Build the Release solution first. Launch the tests in a separate x86 process.
param([string] $SimHub = 'C:\Program Files (x86)\SimHub', [switch] $TimedOnly, [string] $TimingInputs)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$release = Join-Path $root 'bin\Release'
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$compiler = & $vswhere -all -products '*' -find 'MSBuild\**\Bin\Roslyn\csc.exe' | Select-Object -First 1
if (!$compiler) { throw 'Install the Visual Studio .NET desktop build tools.' }
$wpf = Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8'
$exe = Join-Path $release 'StrategyRegression.exe'
$SimHub = (Resolve-Path -LiteralPath $SimHub).Path
& $compiler /nologo /langversion:7.3 /target:exe /platform:x86 "/out:$exe" `
    "/r:$release\LaunchPlugin.dll" "/r:$wpf\PresentationFramework.dll" `
    "/r:$SimHub\SimHub.Plugins.dll" "/r:$SimHub\GameReaderCommon.dll" "$PSScriptRoot\StrategyRegression.cs"
if ($LASTEXITCODE -ne 0) { throw 'Strategy test compilation failed.' }
# The console process has no SimHub logging configuration or log destination.
@'
<configuration>
  <configSections>
    <section name="log4net" type="log4net.Config.Log4NetConfigurationSectionHandler,log4net"/>
  </configSections>
  <log4net><root><level value="OFF"/></root></log4net>
</configuration>
'@ | Set-Content -LiteralPath "$exe.config" -Encoding ASCII
if ($TimedOnly) { & $exe $SimHub --timed-only }
elseif ($TimingInputs) { & $exe $SimHub --timing $TimingInputs }
else { & $exe $SimHub }
if ($LASTEXITCODE -ne 0) { throw 'Strategy regression failed.' }
