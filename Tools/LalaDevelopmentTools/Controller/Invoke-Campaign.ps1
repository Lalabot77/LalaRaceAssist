#requires -Version 7.4
# One supervised handoff. The only executable campaign is IA.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Configuration,
    [Parameter(Mandatory,ParameterSetName='Prepare')][switch]$Prepare,
    [Parameter(Mandatory,ParameterSetName='Prepare')][string]$Protection,
    [Parameter(Mandatory,ParameterSetName='Run')][int]$HostId,
    [Parameter(Mandatory,ParameterSetName='Prepare')]
    [Parameter(Mandatory,ParameterSetName='Run')][switch]$AllocatedAndSupervised,
    [Parameter(Mandatory,ParameterSetName='Run')][switch]$LicensedLiveAndFallbackReady,
    [Parameter(Mandatory,ParameterSetName='Recovered')][switch]$Reconciled,
    [Parameter(Mandatory,ParameterSetName='Restart')][switch]$OriginalRestartVerified,
    [Parameter(Mandatory,ParameterSetName='Restart')][string]$RestartLog,
    [Parameter(Mandatory,ParameterSetName='Restart')][ValidateSet('None','Fallback','Other')][string]$Intervention,
    [Parameter(Mandatory,ParameterSetName='Restart')][ValidateSet('Retained','Dismissed','Unknown','Obstructed')][string]$Controls
)
$ErrorActionPreference='Stop'
. "$PSScriptRoot/Campaign.ps1"
$original=Read-Record $Configuration 32768
$plan=Read-Campaign $original
if ($plan.profile -cne 'single' -or $plan.campaignId -eq '86572802-1205-4cb9-8a9e-c231a4360f88') { throw 'Require fresh single ID' }
$id=$plan.campaignId
$run="$root/runs/$id"
$ticket="$root/$id.preflight.json"
Assert-Local $root
if ($PSCmdlet.ParameterSetName -in 'Prepare','Run' -and !$AllocatedAndSupervised) { throw 'Require allocation and owner' }

function Assert-ClosedBaseline($Folder) {
    if ((Get-Process SimHubWPF,iRacingSim* -ErrorAction SilentlyContinue) -or
        (Test-Path "$install/LalaDevelopmentTools.dll")) { throw 'Require closed original installation' }
    Assert-Local $Folder
    Assert-SnapshotBaseline $Folder
    $entries=Import-Csv -LiteralPath "$Folder/protected.csv"
    $seen=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach ($entry in $entries) {
        $key=$entry.Relative
        if (!$seen.Add($key) -or $key -notmatch '^(LaunchPlugin\.dll|(Logs|PluginsData|DashTemplates)\\.+)$' -or
            $key.Contains(':') -or $key.Contains('/')) { throw 'Invalid protected inventory' }
        # Windows rejects or normalises trailing dots and spaces. Interior dots
        # are ordinary filename characters, including adjacent dots in PNG names.
        foreach ($part in $key.Split('\')) {
            if (!$part -or $part.EndsWith('.') -or $part.EndsWith(' ') -or
                $part.IndexOfAny([IO.Path]::GetInvalidFileNameChars()) -ge 0) { throw 'Invalid protected inventory' }
        }
        foreach ($base in $install,"$Folder/Restore") {
            Assert-Local "$base/$key"
            if ((Get-FileHash -LiteralPath "$base/$key").Hash -ne $entry.SHA256) { throw "Unreconciled file $key" }
        }
    }
    if (!$seen.Contains('LaunchPlugin.dll')) { throw 'Missing candidate' }
    foreach ($folderName in 'Logs','PluginsData','DashTemplates') {
        foreach ($file in Get-ChildItem -LiteralPath "$install/$folderName" -Force -Recurse -File) {
            if (!$seen.Contains([IO.Path]::GetRelativePath($install,$file.FullName))) { throw 'Unaccounted installation file' }
        }
    }
    $items=Get-ChildItem -LiteralPath "$install/Replays" -Force -File -Recurse | Sort-Object FullName |
        ForEach-Object { "$($_.FullName)|$($_.Length)|$($_.LastWriteTimeUtc.Ticks)" }
    Get-Digest ($items -join '|')
}

if ($Prepare) {
    if (Test-Path "$root/outstanding.json") { throw 'Reconciliation outstanding' }
    $folder=(Get-Item -LiteralPath $Protection).FullName
    if ($folder -eq $inventory -or (Test-Path $run)) { throw 'Require fresh protection' }
    $list=Assert-ClosedBaseline $folder
    $family=Get-Recording $plan
    [void][IO.Directory]::CreateDirectory($root)
    Assert-PrivateRoot
    Write-Record $ticket (ConvertTo-Wire @{campaignId=$id;folder=$folder;inventory=$list;family=$family.digest
        config=Get-Digest $original;manifest=(Get-FileHash "$folder/protected.csv").Hash;utc=[datetime]::UtcNow.Ticks})
    return
}

$before=Read-Record $ticket|ConvertFrom-Json
if ($before.campaignId -cne $id -or $before.config -cne (Get-Digest $original) -or
    $before.manifest -cne (Get-FileHash "$($before.folder)/protected.csv").Hash) { throw 'Protection or configuration changed' }

if ($Reconciled -or $OriginalRestartVerified) {
    $claim=Read-Record "$root/outstanding.json"
    if ($claim -cne (Read-Record "$run/claim.json") -or
        (Assert-ClosedBaseline $before.folder) -cne $before.inventory -or
        (Get-Recording $plan).digest -cne $before.family) { throw 'Recovery hold' }
    $check=@{campaignId=$id;baseline=$before.manifest;utc=[datetime]::UtcNow.Ticks;inventory=$before.inventory}
    if ($Reconciled) {
        Write-Record "$run/recovery/before-restart.json" (ConvertTo-Wire $check)
        return
    }
    $report=Read-Record "$run/summary.json"|ConvertFrom-Json
    if ($report.evidence -eq 'PASS') {
        if ((Get-EvidenceDigest $run) -cne (Read-Record "$run/timed.sha256")) { throw 'Timed evidence changed' }
        Assert-Seal "$run/01-$($report.requestId)"
    }
    $prior=Read-Record "$run/recovery/before-restart.json"|ConvertFrom-Json
    Assert-Local $RestartLog
    $logs=Get-Content -Raw -LiteralPath $RestartLog
    if ($prior.campaignId -cne $id -or $logs -match 'LalaDevTools|\] ERROR -|Replay mode : Replay' -or
        $logs -notmatch '(?s)\[([0-9: ,\-]+)\] INFO - Starting SimHub v9\.13\.11 .*Initializing LaunchPlugin.LalaLaunch plugin.*LaunchPlugin.LalaLaunch::DataUpdate\s+[1-9]\d*calls.*Final Exit' -or
        [datetime]::ParseExact($Matches[1],'yyyy-MM-dd HH:mm:ss,fff',[cultureinfo]::InvariantCulture).ToUniversalTime().Ticks -le $prior.utc) {
        throw 'Original restart evidence incomplete'
    }
    [IO.File]::Copy($RestartLog,"$run/recovery/restart.txt")
    $check.monitorReady=$true
    Write-Record "$run/recovery/verified.json" (ConvertTo-Wire $check)
    $report.manualIntervention=$Intervention
    $report.replayControls=$Controls
    $report.recovery='PASS'
    $report.hostSafety='SAFE'
    $report.release='READY'
    $report.overall=if (!$report.firstFailure -and !$report.shutdownFailure -and $report.transport -eq 'PASS' -and
        $report.assertions -eq 'PASS' -and $report.exit -eq 'PASS' -and $report.evidence -eq 'PASS' -and
        $Intervention -eq 'None' -and $Controls -ne 'Obstructed') { 'PASS' } else { 'FAIL' }
    Write-Record "$run/final.json" (ConvertTo-Wire $report)
    [IO.File]::Move("$root/outstanding.json","$run/recovery/reconciled-claim.json")
    $report
    if ($report.overall -ne 'PASS') { exit 1 }
    return
}

if ($PSCmdlet.ParameterSetName -ne 'Run' -or !$LicensedLiveAndFallbackReady) { throw 'No runtime authority' }
Assert-PrivateRoot
$c=New-Run $plan $HostId
try {
    Write-Record "$run/config.original.json" $original -Limit 32768
    Write-Record "$run/validated.json" (ConvertTo-Wire $plan) -Limit 32768
    Write-Record "$run/recovery/baseline.json" (Read-Record $ticket)
    $c.baseline=$before.utc
    Connect-Observer $c
    $c.recording=Get-Recording $plan
    if ($c.recording.digest -cne $before.family) { throw 'Family changed' }
    Write-Record "$run/recordings.json" (ConvertTo-Wire $c.recording)
    Invoke-Sequence $c
    $c.category='HostSafety'
    Confirm-Shutdown $c
    Confirm-Export $c
} catch {
    Stop-FailedRun $c $_.Exception.Message
    try {
        if ($c.children) { Confirm-Shutdown $c }
        if ($c.target -and $c.target.HasExited) {
            [IO.File]::Copy($log,"$run/native/failure.txt")
            if ($c.permission) { Read-Exchange $c }
        } else { throw 'Host exit unverified. Immediate supervised action required.' }
    } catch { $c.shutdownFailure=$_.Exception.Message; Write-Warning $c.shutdownFailure }
} finally {
    Save-Summary $c
}
if ($c.failure) { exit 1 }
# Timed phase complete. Success requires both subsequent reconciliation records.
exit 2
