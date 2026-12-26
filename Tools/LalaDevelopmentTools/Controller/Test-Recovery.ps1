# Exercise both postflight parameter sets on a copy of a retained synthetic run.
# No installation, process launch, or real claim. Run Test-Campaign -KeepEvidence first.
$ErrorActionPreference='Stop'
. "$PSScriptRoot/Campaign.ps1"
$source=Get-ChildItem "$PSScriptRoot/../bin/002IA/Offline" -Recurse -Filter timed.sha256 |
    Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1
if (!$source -or !(Test-Path "$($source.DirectoryName)/guards/primary.close")) { throw 'Require synthetic evidence' }
$test=Join-Path ([IO.Path]::GetTempPath()) ("Lala-recovery-"+[guid]::NewGuid())
$private="$test/private"
$run="$private/runs/$($source.Directory.Name)"
$tools="$test/Controller"
foreach ($folder in "$private/runs","$test/install/Replays","$test/install/Logs","$test/install/PluginsData","$test/install/DashTemplates",
    "$test/backup/Restore","$test/backup/Snapshot",$tools) { [void][IO.Directory]::CreateDirectory($folder) }
Copy-Item -LiteralPath $source.DirectoryName -Destination "$private/runs" -Recurse
Copy-Item -LiteralPath "$run/claim.json" -Destination "$private/outstanding.json"
Copy-Item -LiteralPath "$PSScriptRoot/../PairState.ps1" -Destination $test
Copy-Item -LiteralPath "$PSScriptRoot/Invoke-Campaign.ps1","$PSScriptRoot/single.json" -Destination $tools
# Bind the copied entry point to synthetic storage, a pinned synthetic family and closed process boundary.
$library=Get-Content -Raw "$PSScriptRoot/Campaign.ps1"
$library=$library.Replace("[Environment]::GetFolderPath('MyDocuments')",'$test')
$library+=@'

$root="$test/private"
$install="$test/install"
function Get-Recording { @{digest='synthetic'} }
function Get-Process { return }
function Start-ReplayLauncher { throw 'Forbidden during recovery' }
'@
[IO.File]::WriteAllText("$tools/Campaign.ps1",$library)
$config=Read-Record "$run/config.original.json" 32768|ConvertFrom-Json
if (!$config.synthetic) { throw 'Synthetic only' }
$plan=$config.plan
$json=ConvertTo-Wire $plan
Write-Record "$test/config.json" $json
Write-Record "$test/install/LaunchPlugin.dll" 'synthetic'
Copy-Item -LiteralPath "$test/install/LaunchPlugin.dll" -Destination "$test/backup/Restore"
[pscustomobject]@{Relative='LaunchPlugin.dll';SHA256=(Get-FileHash "$test/install/LaunchPlugin.dll").Hash}|
    Export-Csv "$test/backup/protected.csv" -NoTypeInformation
@("$test/install\Logs\LalaPluginData","$test\SimHub\Logs\LalaPluginData") | ForEach-Object {
    [pscustomobject]@{Path=$_;Relative='.';Rolling='False';Shots='False'}
} | Export-Csv "$test/backup/Snapshot/manifest.csv" -NoTypeInformation
Write-Record "$private/$($plan.campaignId).preflight.json" (ConvertTo-Wire @{
    campaignId=$plan.campaignId;config=Get-Digest $json;folder="$test/backup";family='synthetic'
    manifest=(Get-FileHash "$test/backup/protected.csv").Hash;inventory=Get-Digest ''
})
$entry="$tools/Invoke-Campaign.ps1"
& $entry -Configuration "$test/config.json" -Reconciled
Start-Sleep -Milliseconds 50
$stamp=[datetime]::Now.ToString('yyyy-MM-dd HH:mm:ss,fff')
Write-Record "$test/restart.txt" "[$stamp] INFO - Starting SimHub v9.13.11 synthetic Initializing LaunchPlugin.LalaLaunch plugin LaunchPlugin.LalaLaunch::DataUpdate 5calls Final Exit"
$post=@{Configuration="$test/config.json";OriginalRestartVerified=$true;RestartLog="$test/restart.txt";Intervention='None';Controls='Retained'}
Write-Record "$run/native/SimHub.txt" 'changed' -Replace
try { & $entry @post; throw 'Accepted incomplete evidence' } catch { if ($_.Exception.Message -ne 'Timed evidence changed') { throw } }
Copy-Item -LiteralPath "$($source.DirectoryName)/native/SimHub.txt" -Destination "$run/native/SimHub.txt" -Force
$report=& $entry @post
if ($report.overall -ne 'PASS' -or (Test-Path "$private/outstanding.json")) { throw 'Recovery gate' }
'PASS synthetic reconciliations, interrupted evidence hold, independent restart record and final verdict'
