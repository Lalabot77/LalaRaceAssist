#requires -Version 7.4
# One supervised handoff. Idle requires matching explicit intent at both entry points.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Configuration,
    [switch]$IdleOnly,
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
if ($plan.campaignId -in '86572802-1205-4cb9-8a9e-c231a4360f88','3dff2a30-493d-410d-89bb-1b36f0d7ca29') { throw 'Require fresh campaign ID' }
$idle=$plan.profile -ceq 'idle'
if ($PSCmdlet.ParameterSetName -in 'Prepare','Run' -and $idle -ne [bool]$IdleOnly) { throw 'Profile intent mismatch' }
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
    $family=Get-Families $plan
    [void][IO.Directory]::CreateDirectory($root)
    Assert-PrivateRoot
    Write-Record $ticket (ConvertTo-Wire @{campaignId=$id;folder=$folder;inventory=$list;family=$family.digest
        snapshot=(Get-FileHash "$folder/Snapshot/manifest.csv").Hash
        config=Get-Digest $original;manifest=(Get-FileHash "$folder/protected.csv").Hash;utc=[datetime]::UtcNow.Ticks})
    return
}

$before=Read-Record $ticket|ConvertFrom-Json
if ($before.campaignId -cne $id -or $before.config -cne (Get-Digest $original) -or
    $before.snapshot -cne (Get-FileHash "$($before.folder)/Snapshot/manifest.csv").Hash -or
    $before.manifest -cne (Get-FileHash "$($before.folder)/protected.csv").Hash) { throw 'Protection or configuration changed' }

if ($Reconciled -or $OriginalRestartVerified) {
    $claim=Read-Record "$root/outstanding.json"
    $terminal=Read-Record "$root/ownership/$id/terminal.json"|ConvertFrom-Json
    if ($claim -cne (Read-Record "$run/reservation.json") -or
        $claim -cne (Read-Record "$root/ownership/$id/reservation.json") -or
        $terminal.campaign -cne $id -or $terminal.class -cnotin 'A','B','C' -or !$terminal.drained -or !$terminal.empty -or
        $terminal.forced -ne ($terminal.class -eq 'C') -or
        (Assert-ClosedBaseline $before.folder) -cne $before.inventory -or
        (Get-Families $plan).digest -cne $before.family) { throw 'Recovery hold' }
    # A drained payload or a ready marker cannot prove either worker exit.
    # This gate applies even to a failed run without a timed evidence seal.
    $report=Read-Record "$run/summary.json" 32768|ConvertFrom-Json
    foreach ($role in 'primary','reserve') {
        $created=$report.guardStart.workers.$role
        $worker=$report.workers.$role
        $outside=$terminal.exits.$role
        if (!$created.id -or !$created.born -or !$created.pinned -or
            $report.guardStart.workers.primary.id -eq $report.guardStart.workers.reserve.id -or
            $worker.exited -isnot [bool] -or !$worker.exited -or $worker.signalled -isnot [bool] -or !$worker.signalled -or
            $worker.pid -ne $created.id -or $worker.born -ne $created.born -or $worker.exitUtc -le $created.born -or
            $outside.signalled -isnot [bool] -or !$outside.signalled -or $outside.error -or $outside.id -ne $created.id -or
            $outside.born -ne $created.born -or $outside.exitUtc -ne $worker.exitUtc -or
            $outside.code -ne $worker.exitCode) { throw 'Guard exit evidence incomplete' }
        $record=Read-Record "$run/guards/$role.lifecycle"
        $proof=$record|ConvertFrom-Json
        if ((Get-Digest $record) -cne $terminal.workers.$role -or $proof.campaign -cne $id -or
            !$proof.confirmed -or !$proof.drained -or $proof.worker -cne $role -or $proof.stop -ne $terminal.stop -or
            $proof.checked -ge $proof.deadline) { throw 'Recovery proof missing' }
    }
    if ($idle) {
        Assert-IdleRetirement $id $terminal $claim
        if ($report.profile -cne 'idle' -or $report.ordinal -or $report.requestId -or $report.dispatch -or $report.launcher -or $report.orderedResults.Count -or
            $report.transport -cne 'SKIPPED' -or $report.plugin.phases.Count) { throw 'Unexpected idle activity' }
    }
    $check=@{campaignId=$id;baseline=$before.manifest;terminal=(Get-FileHash "$root/ownership/$id/terminal.json").Hash;utc=[datetime]::UtcNow.Ticks;inventory=$before.inventory}
    if ($Reconciled) {
        Write-Record "$run/recovery/before-restart.json" (ConvertTo-Wire $check)
        return
    }
    if ($report.evidence -eq 'PASS') {
        if ((Get-EvidenceDigest $run) -cne (Read-Record "$run/timed.sha256")) { throw 'Timed evidence changed' }
        if ($report.orderedResults.Count -ne $plan.recordings.Count) { throw 'Incomplete order' }
        for ($i=0;$i -lt $report.orderedResults.Count;$i++) {
            $relative=$report.orderedResults[$i]
            if ($relative -cnotmatch '^0([12])-([0-9a-f-]{36})/result\.json$' -or [int]$Matches[1] -ne $i+1) { throw 'Invalid result path' }
            Assert-Seal (Split-Path "$run/$relative")
        }
    }
    $prior=Read-Record "$run/recovery/before-restart.json"|ConvertFrom-Json
    Assert-Local $RestartLog
    $logs=Get-Content -Raw -LiteralPath $RestartLog
    if ($prior.campaignId -cne $id -or $prior.terminal -cne $check.terminal -or $logs -match 'LalaDevTools|\] ERROR -|Replay mode : Replay' -or
        $logs -notmatch '(?s)\[([0-9: ,\-]+)\] INFO - Starting SimHub v9\.13\.11 .*Initializing LaunchPlugin.LalaLaunch plugin.*LaunchPlugin.LalaLaunch::DataUpdate\s+[1-9]\d*calls.*Final Exit' -or
        [datetime]::ParseExact($Matches[1],'yyyy-MM-dd HH:mm:ss,fff',[cultureinfo]::InvariantCulture).ToUniversalTime().Ticks -le $prior.utc) {
        throw 'Original restart evidence incomplete'
    }
    [IO.File]::Copy($RestartLog,"$run/recovery/restart.txt")
    $check.monitorReady=$true
    Write-Record "$run/recovery/verified.json" (ConvertTo-Wire $check)
    $report.manualIntervention=$Intervention
    $report.replayControls=$Controls
    $report|Add-Member -Force NoteProperty protection $terminal.class
    $report|Add-Member -Force NoteProperty emergencyTermination $terminal.forced
    if ($Intervention -ne 'None') { $report.protection='D' }
    $report.recovery='PASS'
    $report.hostSafety='SAFE'
    $report.release='READY'
    $report.overall=if ($report.protection -eq 'A' -and !$report.firstFailure -and !$report.shutdownFailure -and ($report.transport -eq 'PASS' -or ($idle -and $report.idle.primary -and $report.idle.reserve)) -and
        $report.assertions -eq 'PASS' -and $report.exit -eq 'PASS' -and $report.evidence -eq 'PASS' -and
        $Intervention -eq 'None' -and $Controls -ne 'Obstructed') { 'PASS' } else { 'FAIL' }
    Write-Record "$run/final.json" (ConvertTo-Wire $report) -Limit 32768
    [IO.File]::Move("$root/outstanding.json","$run/recovery/reconciled-claim.json")
    $report
    if ($report.overall -ne 'PASS') { exit 1 }
    return
}

if ($PSCmdlet.ParameterSetName -ne 'Run' -or !$LicensedLiveAndFallbackReady) { throw 'No runtime authority' }
Assert-PrivateRoot
# Only the dedicated controller, born into the protected job, can run.
. "$PSScriptRoot/Lifecycle.ps1"
$folder="$root/ownership/$id"
$until=(Get-Tick)+12*$frequency
while (![IO.File]::Exists("$folder/ready.json")) {
    if ((Get-Tick) -ge $until) { throw 'No protected session' }
    Start-Sleep -Milliseconds 40
}
$owner=Read-Record "$folder/ready.json"|ConvertFrom-Json
$space=[CampaignSpace]::new($owner.key,$false,$true)
if ($space.IdleOnly -ne $idle -or $owner.controller -ne $PID -or $owner.created -ne (Get-Process -Id $PID).StartTime.ToUniversalTime().Ticks -or
    $owner.campaign -cne $id -or $owner.hostId -ne $HostId -or $space.Stopped -or
    !$space.Contains(-1,[Diagnostics.Process]::GetCurrentProcess()) -or
    !$space.Bound((Get-Process -Id $HostId),0,$owner.started,$exe)) { throw 'Ownership unavailable' }
$env:LALA_PROCESS_OBSERVATION="$folder/observation"
$c=New-Run $plan $HostId $owner
$c.space=$space
$c.protection='E'
try {
    Write-Record "$run/config.original.json" $original -Limit 32768
    Write-Record "$run/validated.json" (ConvertTo-Wire $plan) -Limit 32768
    Write-Record "$run/recovery/baseline.json" (Read-Record $ticket)
    $c.baseline=$before.utc
    Connect-Observer $c
    $families=Get-Families $plan
    if (!$idle) { $c.recording=$families.items[0] }
    if ($plan.profile -eq 'pair') { $c.secondRecording=$families.items[1] }
    if ($families.digest -cne $before.family) { throw 'Family changed' }
    Write-Record "$run/recordings.json" (ConvertTo-Wire $families)
    Invoke-Sequence $c
    $c.category='HostSafety'
    Confirm-Shutdown $c
    Confirm-Export $c
} catch {
    Complete-Failure $c $_.Exception.Message $_
} finally {
    Save-Summary $c
}
if ($c.failure) { exit 1 }
# Timed phase complete. Success requires both subsequent reconciliation records.
exit 2
