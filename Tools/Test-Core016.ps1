param([string]$SimHub = 'C:\Program Files (x86)\SimHub')
$ErrorActionPreference = 'Stop'
$release = Join-Path (Split-Path $PSScriptRoot) 'bin\Release'
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$csc = & $vswhere -all -products '*' -find 'MSBuild\**\Bin\Roslyn\csc.exe' | Select-Object -First 1
foreach ($case in Get-ChildItem "$PSScriptRoot\Core016-*.cs") {
    $exe = Join-Path $release ($case.BaseName + '.exe')
    & $csc /nologo /langversion:7.3 /platform:x86 "/out:$exe" "/r:$release\LaunchPlugin.dll" `
        "/r:$SimHub\SimHub.Plugins.dll" "/r:$SimHub\GameReaderCommon.dll" "/r:$SimHub\Newtonsoft.Json.dll" `
        "$PSScriptRoot\Core016.cs" $case.FullName
    if ($LASTEXITCODE) { throw 'Fixture compilation failed' }
    '<configuration><configSections><section name="log4net" type="log4net.Config.Log4NetConfigurationSectionHandler,log4net"/></configSections><log4net><appender name="Console" type="log4net.Appender.ConsoleAppender"><layout type="log4net.Layout.PatternLayout"><conversionPattern value="%message%newline"/></layout></appender><root><level value="WARN"/><appender-ref ref="Console"/></root></log4net></configuration>' | Set-Content "$exe.config"
    & $exe $SimHub (Split-Path $PSScriptRoot)
    if ($LASTEXITCODE) { throw "Failed $case" }
}
