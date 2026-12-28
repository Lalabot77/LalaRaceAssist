# Real process exercise. Only a unique, locally compiled sleeping Windows fixture
# is enumerated. The original host, simulator, native stream and exit are doubles.
param([ValidateSet('Exact','Late','Missing','Wrong','Long','Multiple','Peer','Controller')][string]$Case='Exact',[string]$DepartureFile)
$ErrorActionPreference='Stop'
. "$PSScriptRoot/Campaign.ps1"
. "$PSScriptRoot/Test-Workers.ps1"
if ($Case -eq 'Controller' -and !$DepartureFile) {
    $marker=Join-Path ([IO.Path]::GetTempPath()) ("Lala-depart-"+[guid]::NewGuid())
    $parent=Start-Process -FilePath (Get-Process -Id $PID).Path -WindowStyle Hidden -PassThru -ArgumentList @(
        '-NoProfile','-File',('"{0}"' -f $PSCommandPath),'-Case','Controller','-DepartureFile',('"{0}"' -f $marker)) -RedirectStandardError "$marker.err"
    if (!$parent.WaitForExit(20000) -or $parent.ExitCode -ne 37) { throw "Unexpected fixture exit $(Get-Content "$marker.err")" }
    $evidence=[IO.File]::ReadAllText($marker)
    $limit=(Get-Tick)+6*$frequency
    foreach ($role in 'primary','reserve') {
        while (![IO.File]::Exists("$evidence/$role.result") -and (Get-Tick) -lt $limit) { Start-Sleep -Milliseconds 50 }
        $trace=Get-Content "$evidence/$role.polls"
        if ($trace[-1] -notmatch ',controller exited,True,False$' -or !($trace -match ',verified,') -or
            (Get-Item "$evidence/$role.err").Length) { throw "Unexpected $role loss result $($trace[-1])" }
    }
    if (!(Test-Path "$evidence/*.close")) { throw 'Missing protective closure' }
    "PASS both independent workers closed on controller loss during verified forwarding $evidence"
    return
}
$root=Join-Path ([IO.Path]::GetTempPath()) ("Lala-forward-"+[guid]::NewGuid())
New-TestWorkers $root
$name='Fixture'+[guid]::NewGuid().ToString('N').Substring(0,12)
$path="$root\$name.exe"
$delay=if ($Case -in 'Long','Controller') { 2550 } else { 1340 }
$compiler=& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -find 'MSBuild\**\Roslyn\csc.exe'|Select-Object -First 1
[IO.File]::WriteAllText("$root/Sleep.cs","class Sleep { static void Main() { System.Threading.Thread.Sleep($delay); } }")
& $compiler /nologo /target:winexe /langversion:7.3 "/out:$path" "$root/Sleep.cs"
if ($LASTEXITCODE) { throw 'Fixture compilation failed' }
$worker=Get-Content -Raw "$root/PairGuard.ps1"
$worker=$worker.Replace('SimHubWPF.exe',"$name.exe").Replace('$others=@($target |',('$others=@(Get-Process '+$name+' -ErrorAction SilentlyContinue |'))
if ($worker.Contains('SimHubWPF') -or !$worker.Contains("Get-Process $name ")) { throw 'Unisolated census' }
if ($Case -eq 'Peer') {
    # In the disposable copy only, let reserve leave the loop and finish
    # normally without simulating host closure or publishing a result.
    $worker=$worker.Replace('        $target.Refresh()',@'
        if ($Worker -eq 'reserve' -and [IO.File]::Exists("$Evidence/depart")) { $depart=$true;break }
        $target.Refresh()
'@).Replace('    # Normal close only.',@'
    if ($depart) { $stream.Dispose() } else {
    # Normal close only.
'@)+"`n}"
}
[IO.File]::WriteAllText("$root/PairGuard.ps1",$worker)
$library=Get-Content -Raw "$root/Forwarding.ps1"
$library=$library.Replace($forwardImage,(Get-FileHash $path).Hash)
[IO.File]::WriteAllText("$root/Forwarding.ps1",$library)
. "$root/Forwarding.ps1"
$log="$root/SimHub.txt"
[IO.File]::WriteAllText($log,'')
$plan=Read-Campaign (Get-Content -Raw "$PSScriptRoot/single.json")
$plan.campaignId=[guid]::NewGuid().ToString()
$c=New-Run $plan $PID
$evidence="$($c.run)/guards"
"Private exercise $evidence"
$children=& "$root/PairGuard.ps1" -HostId $PID -ControllerProfile single -Evidence $evidence
$c.guard=Get-Content -Raw "$evidence/plan.json"|ConvertFrom-Json
$c.offer=@{hostId=$PID;hostStart=[long]$c.guard.Started;offer='a'*32;instance='b'*32}
$c.recording=@{digest='C'*64}
$c.permission=New-Permission $c
$request=ConvertTo-Wire $c.permission
$intent=ConvertTo-Wire ([ordered]@{binding=$c.permission;digest=Get-Digest $request;tick=Get-Tick})
Write-Record "$($c.slot)/request.json" $request
Write-Record "$($c.slot)/start-intent.json" $intent
$start=[Diagnostics.ProcessStartInfo]::new($path)
$start.UseShellExecute=$false
$start.Arguments=if ($Case -eq 'Wrong') { 'wrong' } else { Get-ForwardArguments 1 }
$dispatch=@{tick=Get-Tick;utc=[datetime]::UtcNow.Ticks}
$p=[Diagnostics.Process]::Start($start)
if ($Case -eq 'Multiple') { $other=[Diagnostics.Process]::Start($start) }
$receipt=New-ForwardReceipt $c.guard $c.permission (Get-ForwardDigest $intent) $dispatch $p.Id $p.StartTime.ToUniversalTime().Ticks $p.SessionId
if ($Case -eq 'Late') { Start-Sleep -Milliseconds 550 }
if ($Case -ne 'Missing') { Write-Record "$evidence/launch-1.json" $receipt }
if ($Case -eq 'Controller') {
    [IO.File]::WriteAllText($DepartureFile,$evidence)
    Start-Sleep -Milliseconds 1150
    if ($p.HasExited) { throw 'Expected living child' }
    exit 37
}
if ($Case -eq 'Peer') {
    [IO.File]::WriteAllText("$evidence/depart",'leave fixture')
}
if ($Case -in 'Exact','Late') {
    if (!$p.WaitForExit(3000)) { throw 'Fixture hung' }
    Start-Sleep -Milliseconds 250
    [IO.File]::WriteAllText("$($c.run)/abort",'end synthetic observation without playback')
}
foreach ($worker in $children) {
    if (!$worker.WaitForExit(8000) -or $worker.ExitCode) { throw 'Worker failed' }
}
$rejections=0
foreach ($role in 'primary','reserve') {
    if ($Case -eq 'Peer' -and $role -eq 'reserve') { continue }
    $trace=Get-Content "$evidence/$role.polls"
    $rows=@($trace|Where-Object {$_ -like 'poll,*' -and $_.Split(',')[6] -ne '0'})
    $checks=@($rows|ForEach-Object {$_.Split(',')[9]})
    "$role $checks $($trace[-1])"
    if ($trace[-1] -notmatch ',True,False$' -or (Get-Item "$evidence/$role.err").Length) { throw 'Incomplete trace' }
    if ($Case -in 'Exact','Late') {
        $entry=Read-Record "$evidence/$role.forward.json" 32768|ConvertFrom-Json
        $exit=$entry.events[0]
        if ($entry.events.Count -ne 1 -or $entry.fault -or $exit.worker -cne $role -or
            $exit.campaign -cne $plan.campaignId -or $exit.request -cne $c.permission.requestId -or
            $exit.child -ne $p.Id -or $exit.born -ne $p.StartTime.ToUniversalTime().Ticks -or
            $exit.exit -ne $p.ExitTime.ToUniversalTime().Ticks -or $exit.signal -cne 'signalled' -or
            $exit.fresh -cne 'host=False extra=0' -or $exit.decision -cne 'exited') { throw "Missing $role independent exit" }
        $verified=@($rows|Where-Object { $_.Split(',')[9] -eq 'verified' })
        if (!$verified.Count -or [long]$verified[-1].Split(',')[8] -lt $frequency -or
            !$trace.Where({$_ -match ',exited,'}) -or ($Case -eq 'Late' -and $checks[0] -ne 'pending')) {
            throw 'Missing extended verified lifetime or retirement'
        }
        "$role verification +$(([long]$verified[0].Split(',')[14]-$dispatch.tick)/1e4) ms"
    } elseif ($Case -eq 'Peer') {
        if ($trace[-1] -match ',peer lost,') { $rejections++ }
    } else {
        $predicate=@{Missing='unresolved-timeout';Wrong='os-mismatch';Long='dispatch-ceiling';Multiple='multiple'}[$Case]
        if ($checks -contains $predicate) { $rejections++ }
    }
}
if ($Case -notin 'Exact','Late' -and !$rejections) { throw 'No independent protective rejection' }
if (!(Test-Path "$evidence/*.close")) { throw 'No normal closure request' }
if (!$p.WaitForExit(4000) -or ($other -and !$other.WaitForExit(4000))) { throw 'Synthetic exit missing' }
"PASS $Case independent enumeration, normal host-double closure"
