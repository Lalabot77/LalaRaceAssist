# Exercise the real outside holder, protected entry, observer and both guards
# against the disposable installation created by Test-Lifecycle only.
function Test-SessionBoundary($Folder,$Name,$Campaign) {
    if ($Name -cnotmatch '^Life[a-f0-9]{12}$' -or !(Test-Path "$Folder/$Name.exe")) { throw 'Disposable image required' }
    $dir="$Folder/Controller"
    foreach ($file in 'single.json','Invoke-Campaign.ps1','Watch-Forwarding.ps1','WitnessIdentity.ps1') {
        Copy-Item "$PSScriptRoot/$file" $dir
    }
    [IO.File]::WriteAllText("$Folder/LaunchPlugin.dll",'fake')
    $session=Get-Content -Raw "$PSScriptRoot/ProtectedSession.ps1"
    $session=$session.Replace('SimHubWPF',$Name).Replace('4D78AF546CE9D03B699B848D5754FBC57978367715FE47DEF36155FD66E04FAD',(Get-FileHash "$Folder/LaunchPlugin.dll").Hash)
    $session=$session.Replace('$install/LalaDevelopmentTools.dll','$install/LaunchPlugin.dll').Replace('$PSScriptRoot/../bin/002IB5B1/Release/LalaDevelopmentTools.dll','$install/LaunchPlugin.dll')
    $session=$session.Replace("'-SpaceKey',","'-Fixture','-SpaceKey',")
    [IO.File]::WriteAllText("$dir/ProtectedSession.ps1",$session)
    $body=(Get-Content -Raw "$PSScriptRoot/Campaign.ps1").Replace('SimHubWPF',$Name)
    $body+=@'

$root=$install=(Get-Item "$PSScriptRoot/..").FullName
$exe=(Get-ChildItem $install -File -Filter 'Life*.exe').FullName
if ([IO.Path]::GetFileName($exe) -cnotmatch '^Life[a-f0-9]{12}\.exe$') { throw 'No fixture' }
$log="$install\SimHub.txt"
function Assert-PrivateRoot { if (!(Test-Path "$root/host.mode")) { throw 'Fixture only' } }
function Get-Families { @{digest='fake';items=@(@{digest='A'*64;files=@()})} }
function Connect-Observer($C) {
    $C.target=Get-Process -Id $C.hostId
    $C.started=$C.target.StartTime.ToUniversalTime().Ticks
    $C.window=$C.target.MainWindowHandle.ToInt64()
    $C.logStart=(Get-Item $log).CreationTimeUtc.Ticks
    $C.home="$root/mock"
    [void][IO.Directory]::CreateDirectory("$root/mock/inbox")
    $C.offer=@{hostId=$C.hostId;hostStart=$C.started;offer='a'*32;instance='b'*32}
}
function Assert-Idle($C) { }
function Invoke-Sequence($C) {
    Assert-Witness $C
    $workers=@(Start-Workers $C)
    $C.children=$workers
    $C.planText=Read-Record "$($C.run)/guards/plan.json"
    $C.guard=$C.planText|ConvertFrom-Json
    Send-Permission $C
    Write-Record "$($C.home)/inbox/$($C.offer.offer).claimed.json" $C.wire
    $C.events=@(@{phase='Received'},@{phase='Armed'})
    Invoke-StartOnce $C
    $end=(Get-Tick)+4*$frequency
    while (!$C.space.Stopped -and (Get-Tick) -lt $end) { Update-Pulse $C; Start-Sleep -Milliseconds 60 }
    throw 'Expected failed forwarding'
}
'@
    [IO.File]::WriteAllText("$dir/Campaign.ps1",$body)
    . "$dir/ProtectedSession.ps1"
    $template=Get-Content -Raw "$dir/single.json"
    $raw=$template.Replace(($template|ConvertFrom-Json).campaignId,$Campaign)
    if ($raw -ceq $template) { throw 'Unbound test configuration' }
    Write-Record "$root/config.json" $raw
    foreach ($part in 'Snapshot','Logs','DashTemplates') { [void][IO.Directory]::CreateDirectory("$root/$part") }
    Write-Record "$root/Snapshot/manifest.csv" 'synthetic'
    Write-Record "$root/protected.csv" ("Relative,SHA256"+[Environment]::NewLine+"LaunchPlugin.dll,"+(Get-FileHash "$root/LaunchPlugin.dll").Hash)
    Write-Record "$root/$Campaign.preflight.json" (ConvertTo-Wire @{campaignId=$Campaign;folder=$root;utc=[datetime]::UtcNow.Ticks
        snapshot=(Get-FileHash "$root/Snapshot/manifest.csv").Hash
        manifest=(Get-FileHash "$root/protected.csv").Hash;config=Get-Digest $raw;family='fake'})
    $hostSession=New-ProtectedHost "$root/config.json" -AllocatedAndSupervised
    try {
        $result=Invoke-ProtectedSession $hostSession -LicensedLiveAndFallbackReady
        $summary=Read-Record "$root/runs/$Campaign/summary.json" 32768|ConvertFrom-Json
        foreach ($role in 'primary','reserve') {
            $outside=$result.exits[$role]
            $inside=$summary.workers.$role
            if (!$outside.signalled -or !$inside.exited -or $outside.id -ne $inside.pid -or
                $outside.born -ne $inside.born -or $outside.exitUtc -ne $inside.exitUtc -or
                $outside.code -ne $inside.exitCode) { throw 'Independent exit mismatch' }
        }
        if ($result.changes -ne 1 -or $result.class -ne 'C' -or !$result.empty -or $result.witnessExit -ne 0 -or $result.controllerExit -ne 1 -or
            $summary.collectionErrors.Count -or $summary.shutdownFailure -or
            !(Select-String -Path "$root/runs/$Campaign/guards/*.polls" -Pattern ',dispatch-ceiling,') -or
            $summary.firstFailure.message -ne 'Expected failed forwarding' -or $summary.protection -ne 'C' -or
            !(Test-Path "$root/outstanding.json")) { throw "Session result $($summary.firstFailure.message)" }
        "PASS outside holder, observed roots, protected controller, immutable dispatch, C and persistent claim"
    } finally { $hostSession.space.Dispose() }
}
