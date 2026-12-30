#requires -Version 7.4
# End-to-end isolated process test. No installed path, replay or real SDK.
param([ValidateSet('Normal','Controller','Peer','Command','Simulator','Blocked')][string]$Case='Normal',[string]$Child)
$ErrorActionPreference='Stop'
if ($Child) {
    if ((Split-Path $Child -Leaf) -cnotmatch '^Lala-idle-[a-f0-9]{32}$' -or
        !(Test-Path "$Child/expected")) { throw 'Disposable fixture required' }
    . "$Child/Controller/ProtectedSession.ps1"
    $session=New-ProtectedHost "$Child/config.json" -AllocatedAndSupervised -IdleOnly
    $cap=(Get-Tick)+10*$frequency
    while ($true) {
        $session.target.Refresh()
        if ($session.target.HasExited -or (Get-Tick) -ge $cap) { throw 'Synthetic startup' }
        if ($session.target.MainWindowHandle.ToInt64() -and (Get-ChildItem "$Child/instances/*/idle.json" -ErrorAction SilentlyContinue)) { break }
        Start-Sleep -Milliseconds 100
    }
    if (Test-Path Env:LALA_IDLE_CAMPAIGN) { throw 'Inhibit escaped host launch' }
    try { Invoke-ProtectedSession $session -LicensedLiveAndFallbackReady }
    catch {
        if ($Case -notin 'Controller','Peer','Simulator' -or $_.Exception.Message -notlike 'Unresolved safety*') { throw }
    }
    return
}
$d=Join-Path ([IO.Path]::GetTempPath()) ("Lala-idle-"+[guid]::NewGuid().ToString('N'))
"Private $Case $d"
$name='Life'+[guid]::NewGuid().ToString('N').Substring(0,12)
$bin='bin/002IB6A/Release'
foreach ($folder in 'Controller','Logs','PluginsData/Common/LalaPlugin','Replays','DashTemplates','backup/Restore','backup/Snapshot',$bin) {
    [void][IO.Directory]::CreateDirectory("$d/$folder")
}
$source=& "$PSScriptRoot/../Test-Offline.ps1" -ControllerFixture -IdleSource
[IO.File]::WriteAllText("$d/fixture.cs",$source+(Get-Content -Raw "$PSScriptRoot/IdleFixture.cs.txt"))
$compiler=& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -find 'MSBuild\**\Roslyn\csc.exe'|Select-Object -First 1
& $compiler /nologo /nowarn:0105 /target:winexe /platform:x86 /langversion:7.3 "/out:$d/$name.exe" "$d/fixture.cs"
if ($LASTEXITCODE) { throw 'Fixture compilation failed' }
$hash=(Get-FileHash "$d/$name.exe").Hash
[IO.File]::WriteAllText("$d/LaunchPlugin.dll",'synthetic')
$production=(Get-FileHash "$d/LaunchPlugin.dll").Hash
[IO.File]::WriteAllText("$d/PluginsData/GlobalSimhubSettings.json",'{"CloseInTray":false}')
[IO.File]::WriteAllText("$d/PluginsData/Common/LalaPlugin/GlobalSettings.json",'{"EnablePropertySnapshot":false,"PropertySnapshotRollingActive":false}')
$files='PairGuard.ps1','PairState.ps1','Forwarding.ps1','Controller/Campaign.ps1','Controller/IdleProfile.ps1',
    'Controller/Invoke-Campaign.ps1','Controller/ProtectedSession.ps1','Controller/Lifecycle.ps1',
    'Controller/Watch-Forwarding.ps1','Controller/WitnessIdentity.ps1'
foreach ($file in $files) {
    $code=(Get-Content -Raw "$PSScriptRoot/../$file").Replace('SimHubWPF',$name)
    $code=$code.Replace('B43112A9C31DD578A65D60F03EA73DB538C9460B4F2B26A4E035D99CE546EC14',$hash)
    $code=$code.Replace('4D78AF546CE9D03B699B848D5754FBC57978367715FE47DEF36155FD66E04FAD',$production)
    $code=$code.Replace("[Environment]::GetFolderPath('MyDocuments')","'$d'")
    $code=$code.Replace('$env:LOCALAPPDATA/LalaDevelopmentTools/runs',"$d/runs")
    $code=$code.Replace('Logs\SimHub.txt','SimHub.txt')
    $code=$code -replace '(?m)^\$(install|root)=Join-Path \(\[Environment\]::GetFolderPath[^\r\n]+',('$$$1='''+$d+'''')
    if ($file -eq 'Controller/IdleProfile.ps1' -and $Case -in 'Controller','Peer','Command','Simulator') {
        # Fault only after the real witness and both workers are admitted.
        $fault=switch ($Case) {
            Controller { '[Environment]::Exit(37)' }
            Peer { 'Write-Record "$root/drop-reserve" "armed"' }
            Simulator { 'Write-Record "$root/simulator" "fixture signal"' }
            Command { 'Write-Record "$($C.home)/inbox/$($C.offer.offer).request.json" ''unauthorised fixture''' }
        }
        if ($Case -eq 'Peer') {
            $code=$code.Replace('$gate=[long](Read-Record "$base/idle.start")',
                'if ($C.role -eq "reserve" -and (Test-Path "$root/drop-reserve")) { [Environment]::Exit(38) }; $gate=[long](Read-Record "$base/idle.start")')
        }
        $code=$code.Replace('$C.idleProofs=@{}','Write-Record "$root/injected" "'+$Case+'"; '+$fault+'; $C.idleProofs=@{}')
    }
    [IO.File]::WriteAllText("$d/$file",$code)
}
foreach ($file in 'CampaignSpace.cs.txt','WindowsExchange.cs.txt','idle.json','single.json','pair.json') {
    Copy-Item -LiteralPath "$PSScriptRoot/$file" -Destination "$d/Controller"
}
if ($Case -eq 'Simulator') {
    $native=Get-Content -Raw "$d/Controller/CampaignSpace.cs.txt"
    $trigger='public static bool SimulatorPresent() {'
    [IO.File]::WriteAllText("$d/Controller/CampaignSpace.cs.txt",
        $native.Replace($trigger,$trigger+' if (File.Exists(@"'+$d+'\simulator")) return true;'))
}
if ($Case -eq 'Blocked') { [IO.File]::WriteAllText("$d/block","ignore close") }
Copy-Item -LiteralPath "$PSScriptRoot/../$bin/LalaDevelopmentTools.dll" -Destination "$d/$bin"
. "$d/Controller/Campaign.ps1"
if ($root -ne $d -or $install -ne $d -or $exe -ne "$d\$name.exe") { throw 'Fixture path' }
$plan=Read-Campaign (Read-Record "$d/Controller/idle.json")
$plan.campaignId=$id=[guid]::NewGuid().ToString()
Write-Record "$d/expected" $id
Write-Record "$d/config.json" (ConvertTo-Wire $plan)
$records=foreach ($relative in 'LaunchPlugin.dll','PluginsData\GlobalSimhubSettings.json','PluginsData\Common\LalaPlugin\GlobalSettings.json') {
    [void][IO.Directory]::CreateDirectory((Split-Path "$d/backup/Restore/$relative"))
    Copy-Item -LiteralPath "$d/$relative" -Destination "$d/backup/Restore/$relative"
    [pscustomobject]@{Relative=$relative;SHA256=(Get-FileHash "$d/$relative").Hash}
}
$records|Export-Csv "$d/backup/protected.csv" -NoTypeInformation
@("$d\Logs\LalaPluginData","$d\SimHub\Logs\LalaPluginData")|ForEach-Object {
    [pscustomobject]@{Path=$_;Relative='.';Rolling='False';Shots='False'}
}|Export-Csv "$d/backup/Snapshot/manifest.csv" -NoTypeInformation
$entry="$d/Controller/Invoke-Campaign.ps1"
$config="$d/config.json"
$prepare=@{Configuration=$config;Protection="$d/backup";Prepare=$true;AllocatedAndSupervised=$true}
try { & $entry @prepare; throw 'Missing intent accepted' } catch { if ($_.Exception.Message -ne 'Profile intent mismatch') { throw } }
& $entry @prepare -IdleOnly
Copy-Item -LiteralPath "$d/$bin/LalaDevelopmentTools.dll" -Destination $d
$run="$d/runs/$id"
$folder="$d/ownership/$id"
$power=(Get-Process -Id $PID).Path
$arguments=@('-NoProfile','-File',('"{0}"' -f $PSCommandPath),'-Child',('"{0}"' -f $d),'-Case',$Case)
$holder=Start-Process $power -ArgumentList $arguments -WindowStyle Hidden -PassThru -RedirectStandardError "$d/error" -RedirectStandardOutput "$d/output"
$pin=$holder.SafeHandle
if (!$holder.WaitForExit(70000) -or $holder.ExitCode) { Get-Content "$d/error"; throw 'Holder failed' }
$terminal=Read-Record "$folder/terminal.json"|ConvertFrom-Json
if ($Case -eq 'Simulator') {
    if ($terminal.class -ne 'E' -or $terminal.forced -or !$terminal.drained -or !(Test-Path "$d/outstanding.json") -or
        (Read-Record "$d/self-close") -ne 'synthetic release' -or (Read-Record "$d/writes") -ne '0' -or
        !(Select-String -Path "$run/guards/*.result" -Pattern 'live simulator') -or
        (Test-Path "$run/guards/idle.finish") -or (Get-Process $name -ErrorAction SilentlyContinue)) { throw 'Simulator refusal missing' }
    'PASS idle simulator signal, no termination, self-release, E, retained claim'
    return
}
if ($Case -eq 'Blocked') {
    if ($terminal.class -ne 'C' -or !$terminal.forced -or !$terminal.empty -or !$terminal.drained -or
        $terminal.controllerExit -ne 1 -or $terminal.exits.original.code -ne 0xE005A -or
        !(Test-Path "$d/outstanding.json") -or (Read-Record "$d/blocked") -ne '0' -or !(Test-Path "$run/guards/idle.finish")) {
        throw 'Emergency retirement not proven'
    }
    foreach ($role in 'primary','reserve') {
        $v=Read-Record "$run/guards/$role.lifecycle"|ConvertFrom-Json
        if (!$v.confirmed -or $v.class -ne 'C' -or $v.checked -lt $v.stop+3*$frequency -or
            $v.checked -ge $v.stop+6*$frequency) { throw 'Emergency window' }
    }
    'PASS idle blocked normal close, C, dual emergency exit proof within STOP +3 to +6, retained claim'
    return
}
if (!$terminal.empty -or !$terminal.drained -or $terminal.forced -or $terminal.witnessExit -ne 0 -or
    !(Test-Path "$d/outstanding.json") -or (Test-Path "$d/watchdog") -or (Read-Record "$d/writes") -ne '0' -or
    (Get-Process $name -ErrorAction SilentlyContinue)) { throw 'Unconfirmed idle retirement' }
if ($Case -ne 'Normal') {
    if ((Read-Record "$d/injected") -cne $Case -or (Test-Path "$run/guards/idle.finish") -or
        !(Test-Path "$run/guards/idle.start") -or $terminal.class -notin 'B','E') { throw 'Fault not reached' }
    $result=Read-Record "$run/guards/primary.result"
    if ($Case -eq 'Controller' -and ($terminal.controllerExit -ne 37 -or $result -notmatch 'controller exited|campaign stopped|controller abort')) { throw 'Controller loss' }
    if ($Case -eq 'Peer' -and ($terminal.exits.reserve.code -ne 38 -or !$terminal.exits.reserve.signalled -or
        $terminal.class -ne 'E' -or $terminal.controllerExit -ne 1)) { throw 'Peer loss' }
    if ($Case -eq 'Command') {
        $request=Get-ChildItem "$d/instances/*/inbox/*.request.json"
        $fault=Get-ChildItem "$d/Evidence/*.exchange.json"
        if ($terminal.controllerExit -ne 1 -or $request.Count -ne 1 -or (Read-Record $request.FullName) -cne 'unauthorised fixture' -or
            $fault.Count -ne 1 -or (Read-Record $fault.FullName|ConvertFrom-Json).stage -cne 'idle-inbox' -or
            (Read-Record $fault.FullName|ConvertFrom-Json).campaign -cne $id) { throw 'Command not rejected by SDK' }
    }
    "PASS idle $Case reached, stop, zero writes, retained claim, class $($terminal.class)"
    return
}
$report=Read-Record "$run/summary.json" 32768|ConvertFrom-Json
if ($terminal.class -ne 'A' -or $terminal.controllerExit -ne 2 -or $report.evidence -ne 'PASS' -or $report.firstFailure -or
    $report.requestId -or $report.ordinal -or (Get-ChildItem "$run/0[12]-*") -or
    $report.dispatch -or $report.launcher -or $report.transport -ne 'SKIPPED' -or
    (Get-ChildItem "$d/instances/*/inbox/*") -or (Get-ChildItem "$run" -Recurse -File -Filter '*permission*') -or
    (Get-ChildItem "$d/Evidence/*.events.csv") -or $report.orderedResults.Count -or
    $report.plugin.phases.Count -or (Test-Path "$run/guards/second.tick")) { throw 'Idle execution' }
foreach ($role in 'primary','reserve') {
    $proof=Read-Record "$run/guards/$role.idle.json"|ConvertFrom-Json
    $duration=($proof.last-$proof.rows[0].seen)/$frequency
    if ($duration -lt 5 -or $proof.worker -ne $terminal.exits.$role.id -or !$report.workers.$role.complete) { throw 'Guard evidence' }
    "PASS $role samples=$($proof.rows.Count) seconds=$duration maxGapMs=$($proof.maxGap*1000/$frequency)"
}
Move-Item -LiteralPath "$d/LalaDevelopmentTools.dll" -Destination "$d/backup/temporary.dll"
try { & $entry -Configuration $config -Reconciled; throw 'Absent holder proof accepted' }
catch { if ($_.Exception.GetBaseException() -isnot [IO.FileNotFoundException] -or $_.Exception.Message -notmatch 'holder-exit') { throw } }
Confirm-IdleHolderExit $id $holder $pin
& $entry -Configuration $config -Reconciled
if (!(Test-Path "$d/outstanding.json") -or (Test-Path "$run/final.json")) { throw 'Early release' }
$post=@{Configuration=$config;OriginalRestartVerified=$true;RestartLog="$d/restart.txt";Intervention='None';Controls='Unknown'}
Write-Record $post.RestartLog 'Final Exit'
try { & $entry @post; throw 'Missing restart accepted' }
catch { if ($_.Exception.Message -ne 'Original restart evidence incomplete' -or !(Test-Path "$d/outstanding.json")) { throw } }
Start-Sleep -Milliseconds 50
$stamp=[datetime]::Now.ToString('yyyy-MM-dd HH:mm:ss,fff')
Write-Record $post.RestartLog "[$stamp] INFO - Starting SimHub v9.13.11 synthetic Initializing LaunchPlugin.LalaLaunch plugin LaunchPlugin.LalaLaunch::DataUpdate 5calls Final Exit" -Replace
$final=& $entry @post
if ($final.overall -ne 'PASS' -or $final.protection -ne 'A' -or (Test-Path "$d/outstanding.json")) { throw 'Idle reconciliation' }
'PASS no permission, dispatch, setter or transition. Normal close, independent retirement, holder and synthetic restart gates'
