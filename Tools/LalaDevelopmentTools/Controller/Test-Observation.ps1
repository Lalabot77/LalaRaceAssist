#requires -Version 7.4
# Synthetic processes only. No installed application or configuration access.
param([string]$ChildFolder,[int]$Outside)
$ErrorActionPreference='Stop'
if ($ChildFolder) {
    . "$PSScriptRoot/Campaign.ps1"
    $c=@{plan=@{campaignId=[guid]::NewGuid().ToString();profile='single'}}
    & "$PSScriptRoot/Start-Observation.ps1" -Directory "$ChildFolder/trace" -HostId $Outside -Campaign $c.plan.campaignId -Fixture
    Assert-Witness $c
    $launcher="$ChildFolder/LalaObservationFixture.exe"
    $children=foreach ($ms in 1700,450,700,0) {
        $start=[Diagnostics.ProcessStartInfo]::new($launcher)
        $start.UseShellExecute=$false
        $start.ArgumentList.Add("$ms")
        $p=[Diagnostics.Process]::Start($start)
        [pscustomobject]@{process=$p;ms=$ms;birth=$p.StartTime.ToUniversalTime().Ticks}
    }
    foreach ($item in $children) {
        $p=$item.process
        if (!$p.WaitForExit(4000)) { throw 'Synthetic timeout' }
        "$($p.Id) $($item.birth) $($p.ExitTime.ToUniversalTime().Ticks) $($item.ms)"|Add-Content "$ChildFolder/truth"
    }
    # Deliberately exit with an outstanding child and no witness shutdown signal.
    $p=Start-Process -FilePath $launcher -WindowStyle Hidden -ArgumentList 550 -PassThru
    [IO.File]::WriteAllText("$ChildFolder/orphan","$($p.Id) $($p.StartTime.ToUniversalTime().Ticks)")
    Start-Sleep -Milliseconds 100
    exit 37
}
$dir=Join-Path ([IO.Path]::GetTempPath()) ("Lala-IB3-"+[guid]::NewGuid())
[void][IO.Directory]::CreateDirectory($dir)
"Private exercise $dir"
$compiler=& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -find 'MSBuild\**\Roslyn\csc.exe'|Select-Object -First 1
[IO.File]::WriteAllText("$dir/Sleep.cs",'class Sleep { static int Main(string[] a) { System.Threading.Thread.Sleep(int.Parse(a[0])); return 23; } }')
& $compiler /nologo /target:winexe /langversion:7.3 "/out:$dir/LalaObservationFixture.exe" "$dir/Sleep.cs"
if ($LASTEXITCODE) { throw 'Fixture compilation failed' }
$child=Start-Process -FilePath (Get-Process -Id $PID).Path -WindowStyle Hidden -PassThru -ArgumentList @(
    '-NoProfile','-File',('"{0}"' -f $PSCommandPath),'-ChildFolder',('"{0}"' -f $dir),'-Outside',$PID) -RedirectStandardError "$dir/child.err"
if (!$child.WaitForExit(23000) -or $child.ExitCode -ne 37) { throw "Controller failure $(Get-Content "$dir/child.err")" }
$ready=([IO.File]::ReadAllText("$dir/trace/witness.ready")).Split(' ')
$w=Get-Process -Id $ready[0] -ErrorAction SilentlyContinue
if ($w -and $w.StartTime.ToUniversalTime().Ticks -eq $ready[1] -and !$w.WaitForExit(6000)) { throw 'Witness not closed' }
if ((Get-Item "$dir/trace/witness.err").Length) { throw "$(Get-Content "$dir/trace/witness.err")" }
$rows=Get-Content "$dir/trace/process.jsonl"|ConvertFrom-Json
if ($rows[-1].kind -ne 'End' -or $rows[-1].data.unmatched -or $rows.kind -contains 'Unavailable') { throw 'Incomplete observation' }
$children=@(Get-Content "$dir/truth","$dir/orphan")
if ($children.Count -ne 5) { throw 'Expected five children' }
foreach ($line in $children) {
    $id,$birth,$exitStamp,$ms=$line.Split(' ')
    $events=@($rows|Where-Object id -eq $id)
    $discovery=@($events|Where-Object kind -eq Discovery)
    $verdict=@($events|Where-Object kind -eq Identity)
    $identity=$verdict[0].data
    $attempts=@($events|Where-Object kind -eq IdentityAttempt)
    if ($discovery.Count -ne 1 -or $verdict.Count -ne 1 -or $identity.discovered -ne $discovery[0].data.discovered -or
        $identity.created -ne $discovery[0].data.created -or $identity.until -gt $discovery[0].data.until -or
        $identity.attempts -ne $attempts.Count -or $identity.metadata -notin 'bound','incomplete' -or
        ([int]$ms -gt 0 -and $identity.metadata -ne 'bound')) { throw "Discovery or identity gap for $id" }
    if ($identity.metadata -eq 'bound' -and (!$attempts.Count -or $attempts[-1].data.outcome -ne 'bound' -or
        $identity.verified -ne $attempts[-1].data.finish -or $identity.verified -ge $identity.until -or
        $identity.path -ne "$dir\LalaObservationFixture.exe" -or $identity.session -ne [Diagnostics.Process]::GetCurrentProcess().SessionId -or
        $identity.imageHash -ne (Get-FileHash "$dir/LalaObservationFixture.exe").Hash)) { throw "Partial identity for $id" }
    $exitRows=@($events|Where-Object kind -eq Exit)
    if ($exitRows.Count -ne 1) { throw "Require one pinned exit for $id" }
    $end=$exitRows[0].data
    if (!$end.retired -or $end.identity -ne $identity.metadata -or !$end.signalTick -or $end.signalTick -gt $exitRows[0].tick -or
        !$end.exited -or $end.signalUtc -lt $end.exited -or $end.signalUtc -gt $exitRows[0].utc) {
        throw "Invalid exit sequence for $id. OS $($end.exited), signal observed $($end.signalUtc), recorded $($exitRows[0].utc)"
    }
    $codes=@(($events|Where-Object kind -eq Job).data.code)
    if ($codes.Count -ne 2 -or $codes[0] -ne 6 -or $codes[1] -ne 7 -or $identity.created -ne $birth -or
        $end.created -ne $birth -or $end.status -ne 23 -or $end.exited -le $end.created -or
        ($exitStamp -and $end.exited -ne $exitStamp) -or ([int]$ms -gt 0 -and ($identity.parent -ne $child.Id -or
        $identity.parentBorn -ne $child.StartTime.ToUniversalTime().Ticks -or !$identity.arguments.EndsWith(" $ms") -or
        $identity.imageHash -ne (Get-FileHash "$dir/LalaObservationFixture.exe").Hash))) { throw "Missing independent join for $id" }
    if (!$ms -and $end.exited -le $child.ExitTime.ToUniversalTime().Ticks) { throw 'No controller loss overlap' }
    if ([int]$ms -eq 1700 -and $end.exited-$end.created -le 1e7) { throw 'Long fixture too short' }
    if ($ms -eq '0' -and $end.exited-$end.created -ge 1e7) { throw 'Short fixture too long' }
    if ([int]$ms -eq 1700) { $last=$end.exited }
    if ($ms -eq '450' -and $last -le $birth) { throw 'Expected overlap' }
    "PASS metadata $($identity.metadata), independent job creation and exit, handle lifetime $(($end.exited-$end.created)/1e4) ms, code 23"
}
'PASS short, long, overlapping, parent and orphan lifetimes'

& "$PSScriptRoot/Test-Witness.ps1" -Directory $dir
