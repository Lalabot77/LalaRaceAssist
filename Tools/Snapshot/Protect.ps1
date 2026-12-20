# Run with SimHub closed. Also protect the other settings, histories and logs listed in the replay guide.
param(
    [Parameter(Mandatory)][string]$Evidence,
    [string]$Install = (Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'SimHub')
)
$ErrorActionPreference = 'Stop'
if (Get-Process SimHubWPF -ErrorAction SilentlyContinue) { throw 'Close SimHub before protection' }
if (Test-Path -LiteralPath $Evidence) { throw 'Use a fresh directory' }
$documents = [Environment]::GetFolderPath('MyDocuments')
if (!$documents) { throw 'Documents is unavailable' }
$paths = @((Join-Path $Install 'Logs\LalaPluginData'),(Join-Path $documents 'SimHub\Logs\LalaPluginData')) | Select-Object -Unique
$index = 0
$records = foreach ($path in $paths) {
    $dest = Join-Path $Evidence "root$index"
    $index++
    New-Item -ItemType Directory "$dest\PropertySnapshots" | Out-Null
    $rolling = Join-Path $path 'PropertySnapshot_Rolling.csv'
    $shots = Join-Path $path 'PropertySnapshots'
    [pscustomobject]@{Path=$path;Relative='.';Hash='';Rolling=(Test-Path -LiteralPath $rolling);Shots=(Test-Path -LiteralPath $shots)}
    $files = @(
        if (Test-Path -LiteralPath $rolling) { Get-Item -LiteralPath $rolling }
        if (Test-Path -LiteralPath $shots) { Get-ChildItem -LiteralPath $shots -File -Force -Filter 'PropertySnapshot_*.csv' }
        if (Test-Path -LiteralPath $path) {
            Get-ChildItem -LiteralPath $path -File -Force -Filter 'PropertySnapshot_Rolling_*.csv'
            Get-ChildItem -LiteralPath $path -File -Force -Filter 'Snapshot-*.tmp'
        }
    )
    foreach ($file in $files) {
        $relative = $file.FullName.Substring($path.Length+1)
        $copy = Join-Path $dest $relative
        [IO.File]::Copy($file.FullName,$copy,$false)
        $hash = (Get-FileHash -LiteralPath $copy).Hash
        if ($hash -ne (Get-FileHash -LiteralPath $file.FullName).Hash) { throw "Mismatch $relative" }
        [pscustomobject]@{Path=$path;Relative=$relative;Hash=$hash;Rolling='';Shots=''}
    }
}
$records | Export-Csv "$Evidence\manifest.csv" -NoTypeInformation
"Protected $index roots, $(@($records).Count - $index) files"
