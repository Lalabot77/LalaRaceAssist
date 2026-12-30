# Only the installation and process boundary are replaced. Use the real worker
# processes, deadline parser, streams, readiness, pulse, peer and shutdown paths.
function New-TestWorkers($Path) {
    [void][IO.Directory]::CreateDirectory("$Path/PluginsData")
    [IO.File]::WriteAllText("$Path/PluginsData/GlobalSimhubSettings.json",'{"CloseInTray":false}')
    Copy-Item "$PSScriptRoot/../PairState.ps1","$PSScriptRoot/../Forwarding.ps1","$PSScriptRoot/Test-Host.ps1" -Destination $Path
    [void][IO.Directory]::CreateDirectory("$Path/Controller")
    Copy-Item -LiteralPath "$PSScriptRoot/WindowsExchange.cs.txt" -Destination "$Path/Controller"
    $body=Get-Content -Raw "$PSScriptRoot/../PairGuard.ps1"
    # Legacy file-backed fake host has no Windows process or ownership job.
    $body=$body.Replace('$useProtection=$true','$useProtection=$false')
    $body=$body.Replace("Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'SimHub'",'$PSScriptRoot')
    $body=$body.Replace('Logs\SimHub.txt','SimHub.txt').Replace('$target=Get-Process -Id $HostId',
        '$fixtureStart=(Get-Process -Id $HostId).StartTime; . "$PSScriptRoot/Test-Host.ps1"; $target=Get-FixtureHost')
    $body=$body.Replace('$target=Get-Process -Id $plan.HostId',
        '$HostId=$plan.HostId; $fixtureStart=[datetime]::new([long]$plan.Started,[DateTimeKind]::Utc); . "$PSScriptRoot/Test-Host.ps1"; $target=Get-FixtureHost')
    $body=$body.Replace('Get-Process SimHubWPF','$target').Replace('Get-Process iRacingSim* -ErrorAction SilentlyContinue','$null')
    if ($body -match 'GetFolderPath|\$target=Get-Process') { throw 'Unexpected production adapter' }
    [IO.File]::WriteAllText("$Path/PairGuard.ps1",$body)
}
