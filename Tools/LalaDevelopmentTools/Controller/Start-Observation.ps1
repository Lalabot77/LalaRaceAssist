# Run only in a fresh, disposable PowerShell process dedicated to one campaign.
# This must return successfully before calling the standard controller.
param([Parameter(Mandatory)][string]$Directory,[Parameter(Mandatory)][int]$HostId,
    [Parameter(Mandatory)][guid]$Campaign,[switch]$Fixture)
$ErrorActionPreference='Stop'
if (Test-Path -LiteralPath $Directory) { throw 'Need a new private trace folder' }
$folder=(New-Item -ItemType Directory -Path $Directory).FullName
$self=Get-Process -Id $PID
$born=$self.StartTime.ToUniversalTime().Ticks
$hostStart=(Get-Process -Id $HostId).StartTime.ToUniversalTime().Ticks
$arguments=@('-NoProfile','-File',('"{0}/Watch-Forwarding.ps1"' -f $PSScriptRoot),
    '-Directory',('"{0}"' -f $folder),'-Controller',$PID,'-Born',$born,'-HostId',$HostId,
    '-HostStart',$hostStart,'-Campaign',$Campaign)
if ($Fixture) { $arguments+='-Fixture' }
$watch=Start-Process -FilePath $self.Path -WindowStyle Hidden -PassThru -ArgumentList $arguments -RedirectStandardError "$folder/witness.err"
$ready="$folder/witness.ready"
$deadline=[Diagnostics.Stopwatch]::StartNew()
while (![IO.File]::Exists($ready) -and !$watch.HasExited -and $deadline.Elapsed.TotalSeconds -lt 12) {
    Start-Sleep -Milliseconds 40
}
if ($watch.HasExited -or ![IO.File]::Exists($ready) -or
    [IO.File]::ReadAllText($ready) -cne "$($watch.Id) $($watch.StartTime.ToUniversalTime().Ticks) $PID $born $Campaign") {
    throw "No witness readiness. Do not arm. $(Get-Content "$folder/witness.err")"
}
$env:LALA_PROCESS_OBSERVATION=$folder
