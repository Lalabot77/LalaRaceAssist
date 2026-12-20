param([switch]$Baseline,[switch]$Scale)
if ($Baseline -and $Scale) { throw 'Scale requires the streaming candidate' }
$ErrorActionPreference = 'Stop'
$root = Split-Path (Split-Path $PSScriptRoot)
$vs = Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'Microsoft Visual Studio\Installer\vswhere.exe'
$csc = & $vs -all -products '*' -find 'MSBuild\**\Bin\Roslyn\csc.exe' | Select-Object -First 1
$refs = Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8'
$dir = New-Item -ItemType Directory -Path (Join-Path $root ('bin\snapshot-' + [guid]::NewGuid().ToString('N')))
$exe = Join-Path $dir.FullName 'Snapshot.exe'
if ($Baseline) {
    $src = (git -C $root show 2eaf6c8f43cc610ed19999f2d3e59241b763e9cf:LalaLaunch.cs) -join [Environment]::NewLine
} else {
    $src = Get-Content -Raw -LiteralPath "$root\LalaLaunch.cs"
}
function Get-SnapshotSection($from, $to) {
    $i = $src.IndexOf("        $from", [StringComparison]::Ordinal)
    if ($i -lt 0) { throw "Missing $from" }
    $j = $src.IndexOf("        $to", $i, [StringComparison]::Ordinal)
    if ($j -le $i) { throw "Missing $to" }
    $src.Substring($i, $j-$i)
}
# Extract production capture methods. Redirect only Documents to the isolated probe root.
$parts = @(
    'using System; using System.IO; using System.Text; using System.Collections.Generic; using System.Globalization; partial class Snapshot {'
    [regex]::Matches($src,'(?m)^        private .* (?:_eventMarkerPressCount|_attachedCoreGetters|_propertySnapshot(?!RollingPersistedStateCleared)\w+|PropertySnapshotRollingFrequency\w+)(?: = .*)?;\r?$') | ForEach-Object Value
    Get-SnapshotSection 'public void StartPropertySnapshotRolling(' 'private void RequestDebugUiRefresh('
    Get-SnapshotSection 'private int NormalizePropertySnapshotRollingMode(' 'private string ResolveCarTrackingProbeCsvStatusText('
    Get-SnapshotSection 'private string ResolvePropertySnapshotRollingStatusText(' 'private static void AppendCarSaDebugHeaderColumn('
    'class Options {'
    [regex]::Matches($src,'(?m)^        public (?:bool|int|double) (?:EnablePropertySnapshot|PropertySnapshot\w+) \{ get; set; \} = .*;\r?$') | ForEach-Object Value
    '}}'
)
$code = $parts -join [Environment]::NewLine
if ($Scale) {
    $pattern = 'private const int RollingMaxBytes = [0-9]+ \* 1024 \* 1024;'
    if ([regex]::Matches($code,$pattern).Count -ne 1) { throw 'Review byte guard' }
    $code = $code -replace $pattern,'private const int RollingMaxBytes = 72 * 1024 * 1024;'
}
$documents = 'Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)'
if (!$code.Contains($documents)) { throw 'Review fallback isolation' }
$code.Replace($documents,'Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documents")') | Set-Content "$dir\Extract.cs" -Encoding UTF8
$flags = if ($Baseline) { '/define:BASELINE' } else { '/define:CANDIDATE' }
& $csc /nologo /noconfig /nostdlib+ /langversion:7.3 /optimize+ /platform:x86 "/out:$exe" $flags "/r:$refs\mscorlib.dll" "/r:$refs\System.dll" "/r:$refs\System.Core.dll" "$dir\Extract.cs" "$PSScriptRoot\Probe.cs"
if ($LASTEXITCODE) { throw 'Probe compilation failed' }
if ($Scale) {
    'MiB,trial,ms,allocated,peakWS,peakCommit,gen2'
    foreach ($size in 2,4,8,16,32,64) {
        & $exe scale $size
        if ($LASTEXITCODE) { throw "Scale probe failed at $size MiB" }
    }
    return
}
foreach ($n in 16,256,512,1000,2048,4096,10610) {
    & $exe $n
    if ($LASTEXITCODE) { throw "Probe failed at $n" }
}
if (!$Baseline) {
    & $exe
    if ($LASTEXITCODE) { throw 'Snapshot regression failed' }
}
