# Exercise both postflight parameter sets on a copy of a retained synthetic run.
# No installation, process launch, or real claim. Run Test-Campaign -KeepEvidence first.
param([switch]$FailedCampaign,[switch]$Assisted,[guid]$CampaignId)
$ErrorActionPreference='Stop'
. "$PSScriptRoot/Campaign.ps1"
$archive="$PSScriptRoot/../bin/002IB5B6/Offline"
$source=if ($CampaignId) {
    Get-Item -LiteralPath "$archive/$CampaignId/runs/$CampaignId/timed.sha256"
} else {
    Get-ChildItem $archive -Recurse -Filter timed.sha256 | Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1
}
if (!$source -or !(Test-Path "$($source.DirectoryName)/guards/primary.close")) { throw 'Require synthetic evidence' }
$test=Join-Path ([IO.Path]::GetTempPath()) ("Lala-recovery-"+[guid]::NewGuid())
$private="$test/private"
$run="$private/runs/$($source.Directory.Name)"
$tools="$test/Controller"
foreach ($folder in "$private/runs","$test/install/Replays","$test/install/Logs","$test/install/PluginsData","$test/install/DashTemplates",
    "$test/backup/Restore","$test/backup/Snapshot",$tools) { [void][IO.Directory]::CreateDirectory($folder) }
Copy-Item -LiteralPath "$PSScriptRoot/../PairState.ps1","$PSScriptRoot/../Forwarding.ps1" -Destination $test
Copy-Item -LiteralPath "$PSScriptRoot/Invoke-Campaign.ps1","$PSScriptRoot/single.json","$PSScriptRoot/pair.json" -Destination $tools
# Bind the copied entry point to synthetic storage, a pinned synthetic family and closed process boundary.
$library=Get-Content -Raw "$PSScriptRoot/Campaign.ps1"
$library=$library.Replace("[Environment]::GetFolderPath('MyDocuments')",'$test')
$library+=@'

$root="$test/private"
$install="$test/install"
function Assert-PrivateRoot { if ($root -ne "$test/private") { throw 'Test root only' } }
function Get-Recording { @{digest='synthetic'} }
function Get-Process { return }
function Start-ReplayLauncher { throw 'Forbidden during recovery' }
'@
[IO.File]::WriteAllText("$tools/Campaign.ps1",$library)
$config=Read-Record "$($source.DirectoryName)/config.original.json" 32768|ConvertFrom-Json
if (!$config.synthetic) { throw 'Synthetic only' }
$plan=$config.plan
$json=ConvertTo-Wire $plan
Write-Record "$test/config.json" $json
Write-Record "$test/install/LaunchPlugin.dll" 'synthetic'
Copy-Item -LiteralPath "$test/install/LaunchPlugin.dll" -Destination "$test/backup/Restore"
$asset='DashTemplates\ControlCenter\ControlCenterBackgound..png'
foreach ($base in "$test/install","$test/backup/Restore") {
    [void][IO.Directory]::CreateDirectory("$base/DashTemplates/ControlCenter")
    Write-Record "$base/$asset" 'synthetic asset'
}
$records=foreach ($key in 'LaunchPlugin.dll',$asset) {
    [pscustomobject]@{Relative=$key;SHA256=(Get-FileHash -LiteralPath "$test/install/$key").Hash}
}
@("$test/install\Logs\LalaPluginData","$test\SimHub\Logs\LalaPluginData") | ForEach-Object {
    [pscustomobject]@{Path=$_;Relative='.';Rolling='False';Shots='False'}
} | Export-Csv "$test/backup/Snapshot/manifest.csv" -NoTypeInformation
$entry="$tools/Invoke-Campaign.ps1"
$prepare=@{Configuration="$test/config.json";Protection="$test/backup";Prepare=$true;AllocatedAndSupervised=$true}
foreach ($bad in 'DashTemplates\..\LaunchPlugin.dll','Logs\.\x','Logs\\x','Logs\','Logs\x.','Logs\.. \x',
    'Logs\file:stream','PluginsData\/x','C:\Logs\x','\\other\share\x','Logs\x*','Other\file','launchplugin.dll') {
    @($records[0],[pscustomobject]@{Relative=$bad;SHA256=$records[1].SHA256}) |
        Export-Csv "$test/backup/protected.csv" -NoTypeInformation
    try { & $entry @prepare; throw "Accepted invalid key $bad" }
    catch { if ($_.Exception.Message -ne 'Invalid protected inventory') { throw } }
    if (Test-Path "$private/$($plan.campaignId).preflight.json") { throw 'Ticket on refusal' }
}
$records|Export-Csv "$test/backup/protected.csv" -NoTypeInformation
# Stage the synthetic timed evidence only after the closed preflight has passed.
& $entry @prepare
Copy-Item -LiteralPath $source.DirectoryName -Destination "$private/runs" -Recurse
Copy-Item -LiteralPath "$run/claim.json" -Destination "$private/outstanding.json"
$owner="$private/ownership/$($plan.campaignId)"
[void][IO.Directory]::CreateDirectory($owner)
Copy-Item "$run/claim.json" "$run/reservation.json"
Copy-Item "$run/claim.json" "$owner/reservation.json"
$terminal=@{campaign=$plan.campaignId;empty=$false;drained=$true;forced=$false;class='E';stop=1;workers=@{}}
Write-Record "$owner/terminal.json" (ConvertTo-Wire $terminal)
try { & $entry -Configuration "$test/config.json" -Reconciled; throw 'Unresolved released' }
catch { if ($_.Exception.Message -ne 'Recovery hold' -or !(Test-Path "$private/outstanding.json")) { throw } }
$timed=Read-Record "$run/summary.json" 32768|ConvertFrom-Json
$terminal.exits=@{}
$terminal.empty=$true
$terminal.class=if ($FailedCampaign) { 'C' } else { 'A' }
$terminal.forced=[bool]$FailedCampaign
foreach ($role in 'primary','reserve') {
    $w=$timed.workers.$role
    $terminal.exits[$role]=@{id=$w.pid;born=$w.born;signalled=$w.signalled;exitUtc=$w.exitUtc;code=$w.exitCode}
    $proof=ConvertTo-Wire @{campaign=$plan.campaignId;worker=$role;confirmed=$true;drained=$true;checked=2;stop=1;deadline=3}
    $terminal.workers[$role]=Get-Digest $proof
    Write-Record "$run/guards/$role.lifecycle" $proof
}
$terminal.exits.reserve.signalled=$false
Write-Record "$owner/terminal.json" (ConvertTo-Wire $terminal) -Replace
try { & $entry -Configuration "$test/config.json" -Reconciled; throw 'Missing exit accepted' }
catch { if ($_.Exception.Message -ne 'Guard exit evidence incomplete' -or !(Test-Path "$private/outstanding.json")) { throw } }
'PASS independent worker proof required even on failed recovery'
$terminal.exits.reserve.signalled=$timed.workers.reserve.signalled
Write-Record "$owner/terminal.json" (ConvertTo-Wire $terminal) -Replace
Write-Record "$run/timed.sha256" (Get-EvidenceDigest $run) -Replace
'PASS unresolved claim retained'
Write-Record "$test/install/$asset" 'partial write' -Replace
try { & $entry -Configuration "$test/config.json" -Reconciled; throw 'Accepted protected damage' }
catch { if ($_.Exception.Message -notlike 'Unreconciled file*' -or !(Test-Path "$private/outstanding.json")) { throw } }
Copy-Item "$test/backup/Restore/$asset" "$test/install/$asset" -Force
'PASS retained claim on incomplete protected file, verified fixture restoration'
'PASS closed preflight with interior double dot and 13 invalid or duplicate keys'
& $entry -Configuration "$test/config.json" -Reconciled
Start-Sleep -Milliseconds 50
$stamp=[datetime]::Now.ToString('yyyy-MM-dd HH:mm:ss,fff')
Write-Record "$test/restart.txt" "[$stamp] INFO - Starting SimHub v9.13.11 synthetic Initializing LaunchPlugin.LalaLaunch plugin LaunchPlugin.LalaLaunch::DataUpdate 5calls Final Exit"
$post=@{Configuration="$test/config.json";OriginalRestartVerified=$true;RestartLog="$test/restart.txt";Intervention='None';Controls='Retained'}
if ($Assisted) { $post.Intervention='Fallback' }
if ($FailedCampaign) {
    $timed=Read-Record "$run/summary.json" 32768|ConvertFrom-Json
    $timed.firstFailure=@{category='TransportUncertainty';message='synthetic timeout'}
    $timed.evidence='FAIL'
    $timed.transport='UNKNOWN'
    $timed.overall='FAIL'
    Write-Record "$run/summary.json" (ConvertTo-Wire $timed) -Limit 32768 -Replace
    $report=& $entry @post
    if ($LASTEXITCODE -ne 1 -or $report.protection -ne 'C' -or !$report.emergencyTermination -or $report.overall -ne 'FAIL' -or $report.firstFailure.message -ne 'synthetic timeout' -or
        $report.recovery -ne 'PASS' -or $report.release -ne 'READY' -or (Test-Path "$private/outstanding.json")) {
        throw 'Incorrect recovered failure'
    }
    'PASS verified recovery leaves failed playback failed'
    exit 0
}
Write-Record "$run/native/SimHub.txt" 'changed' -Replace
try { & $entry @post; throw 'Accepted incomplete evidence' } catch { if ($_.Exception.Message -ne 'Timed evidence changed') { throw } }
Copy-Item -LiteralPath "$($source.DirectoryName)/native/SimHub.txt" -Destination "$run/native/SimHub.txt" -Force
$report=& $entry @post
if ($Assisted) {
    if ($report.protection -ne 'D' -or $report.overall -ne 'FAIL' -or $report.recovery -ne 'PASS') { throw 'Assisted recovery' }
    'PASS assisted recovery cannot qualify'
    exit 0
}
if ($report.protection -ne 'A' -or $report.overall -ne 'PASS' -or (Test-Path "$private/outstanding.json")) { throw 'Recovery gate' }
'PASS synthetic reconciliations, interrupted evidence hold, independent restart record and final verdict'
