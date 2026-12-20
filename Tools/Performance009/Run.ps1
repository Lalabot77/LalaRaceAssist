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
    $source = Get-Content -Raw -LiteralPath (Join-Path $root 'LalaLaunch.cs')
    function Get-WriterSection($start,$end) {
        $i = $source.IndexOf($start,[StringComparison]::Ordinal)
        if ($i -lt 0) { throw "Missing $start" }
        $j = $source.IndexOf($end,$i,[StringComparison]::Ordinal)
        if ($j -le $i) { throw "Missing $end" }
        $source.Substring($i,$j-$i)
    }
    $failure = Get-WriterSection 'private static bool IsSnapshotStorageFailure' 'private void WriteSnapshotRollingWideWithFallback'
    $writer = Get-WriterSection 'private const int RollingMaxBytes' 'private bool IsPropertySnapshotGroupEnabled'
    $values = Get-WriterSection 'private static string SnapshotValueToString' 'private static void AppendCarSaDebugHeaderColumn'
    $header = 'using System; using System.IO; using System.Text; using System.Collections.Generic; using System.Globalization; namespace LaunchPlugin { partial class Wide {'
    [IO.File]::WriteAllLines($wide, [string[]](@($header) + @($failure,$writer,$values) + @('}}')))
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
