$ErrorActionPreference = 'Stop'
$root = Split-Path (Split-Path $PSScriptRoot)
$vs = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$csc = & $vs -all -products '*' -find 'MSBuild\**\Bin\Roslyn\csc.exe' | Select-Object -First 1
if (!$csc) { throw 'Visual Studio Roslyn required' }
$refs = Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8'
$dir = New-Item -ItemType Directory -Path (Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString()))
$exe = Join-Path $dir.FullName 'Probe.exe'
$wide = Join-Path $dir.FullName 'Wide.cs'
try {
    # Fail closed if the audited source ranges move.
    $lines = [IO.File]::ReadAllLines((Join-Path $root 'LalaLaunch.cs'))
    if ($lines[16506] -notmatch 'private void WriteSnapshotRollingWide\(' -or
        $lines[16652] -notmatch 'private static string SnapshotValueToString\(' -or
        $lines[16723] -notmatch 'AppendCarSaDebugHeaderColumn') { throw 'Review writer ranges' }
    $header = 'using System; using System.IO; using System.Text; using System.Collections.Generic; using System.Globalization; namespace LaunchPlugin { partial class Wide {'
    [IO.File]::WriteAllLines($wide, [string[]](@($header) + $lines[16506..16592] + $lines[16652..16721] + @('}}')))
    & $csc /nologo /noconfig /nostdlib+ /langversion:7.3 /optimize+ /platform:x86 "/out:$exe" `
        "/r:$refs\mscorlib.dll" "/r:$refs\System.dll" "/r:$refs\System.Core.dll" `
        $wide "$PSScriptRoot\Probe.cs" "$root\Messaging\SignalProvider.cs" "$root\RejoinAssistEngine.cs"
    if ($LASTEXITCODE) { throw 'Probe compilation failed' }
    & $exe
    if ($LASTEXITCODE) { throw 'Probe controls failed' }
} finally {
    if (Test-Path -LiteralPath $exe) { Remove-Item -LiteralPath $exe }
    if (Test-Path -LiteralPath $wide) { Remove-Item -LiteralPath $wide }
    Remove-Item -LiteralPath $dir.FullName
}
