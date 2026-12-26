# Isolated 002H derivative of the supervised worker in ../Snapshot/ReplayGuard.ps1.
# PowerShell 7. No Snapshot events, no commands to the plugin, no automatic playback.
[CmdletBinding(DefaultParameterSetName='Arm')]
param(
    [Parameter(Mandatory,ParameterSetName='Arm')][int]$HostId,
    [Parameter(Mandatory)][string]$Evidence,
    [Parameter(Mandatory,ParameterSetName='Gate')][switch]$AllowSecond,
    [Parameter(Mandatory,ParameterSetName='Monitor')][ValidateSet('primary','reserve')][string]$Worker
)
$ErrorActionPreference='Stop'
. "$PSScriptRoot/PairState.ps1"
$install=Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'SimHub'
$exe=Join-Path $install 'SimHubWPF.exe'
$log=Join-Path $install 'Logs\SimHub.txt'
$hz=[Diagnostics.Stopwatch]::Frequency

if ($PSCmdlet.ParameterSetName -eq 'Arm') {
    $target=Get-Process -Id $HostId
    if ($target.Path -ne $exe -or !$target.Responding -or !$target.MainWindowHandle.ToInt64() -or
        @(Get-Process SimHubWPF).Count -ne 1 -or (Get-Process iRacingSim* -ErrorAction SilentlyContinue)) {
        throw 'Require the original idle host and no simulator'
    }
    if ((Get-Content -Raw "$install\PluginsData\GlobalSimhubSettings.json"|ConvertFrom-Json).CloseInTray -ne $false) {
        throw 'Require normal host exit'
    }
    if (Test-Path -LiteralPath $Evidence) { throw 'Require fresh private evidence directory' }
    $Evidence=(New-Item -ItemType Directory -Path $Evidence).FullName
    $origin=[Diagnostics.Stopwatch]::GetTimestamp()
    $utc=[datetime]::UtcNow
    $plan=@{HostId=$HostId; Started="$($target.StartTime.ToUniversalTime().Ticks)"; Path=$exe
        Window=$target.MainWindowHandle.ToInt64(); Offset=(Get-Item $log).Length
        Origin="$origin"; UtcTicks="$($utc.Ticks)"; Seconds=120}
    $plan|ConvertTo-Json|Set-Content "$Evidence/plan.json"
    $children=foreach($name in 'primary','reserve') {
        $arguments=@('-NoProfile','-File',('"{0}"' -f $PSCommandPath),'-Evidence',('"{0}"' -f $Evidence),'-Worker',$name)
        Start-Process -FilePath (Get-Process -Id $PID).Path -ArgumentList $arguments -WindowStyle Hidden -PassThru -RedirectStandardError "$Evidence/$name.err"
    }
    for ($i=0; $i -lt 65; $i++) {
        Start-Sleep -Milliseconds 100
        if ($children[0].HasExited -or $children[1].HasExited -or $target.HasExited) { throw 'Guard startup failed. Do not play.' }
        $ok=0
        foreach($name in 'primary','reserve') {
            if ((Test-Path "$Evidence/$name.ready") -and (Test-Path "$Evidence/$name.csv") -and
                @(Get-Content "$Evidence/$name.csv").Count -ge 2 -and !(Test-Path "$Evidence/$name.result") -and
                !(Get-Item "$Evidence/$name.err").Length) { $ok++ }
        }
        if ($ok -eq 2) {
            "Armed host $HostId for 120 seconds at $($utc.ToString('o')). Guard PIDs $($children.Id -join ', ')"
            return
        }
    }
    throw 'Two growing monitors not established. Do not play.'
}

$plan=Get-Content -Raw "$Evidence/plan.json"|ConvertFrom-Json
if ($plan.Path -ne $exe -or $plan.Seconds -ne 120) { throw 'Unexpected plan' }
$target=Get-Process -Id $plan.HostId
if (Test-PairBinding $target $plan) { throw 'Wrong host' }
$origin=[long]$plan.Origin
$gate="$Evidence/second.tick"
if ($AllowSecond) {
    # This is a guard boundary only. It does not arm the SDK or start a replay.
    if (!$target.Responding -or (Get-Process iRacingSim* -ErrorAction SilentlyContinue)) { throw 'Unsafe host' }
    Test-PairJournals @(Get-Content "$Evidence/primary.events") @(Get-Content "$Evidence/reserve.events")
    foreach ($name in 'primary','reserve') {
        $tokens=(Get-Content "$Evidence/$name.ready").Split(' ')
        if ($tokens[1] -ne $plan.HostId -or $tokens[2] -ne $plan.Started -or
            $tokens[3] -ne $plan.Offset -or !(Get-Process -Id $tokens[0]) -or
            (Get-Item "$Evidence/$name.err").Length -or (Test-Path "$Evidence/$name.result") -or
            ([datetime]::UtcNow-(Get-Item "$Evidence/$name.csv").LastWriteTimeUtc).TotalSeconds -ge 3) {
            throw 'Unhealthy guard'
        }
    }
    $tick=[Diagnostics.Stopwatch]::GetTimestamp()
    [io.file]::WriteAllText("$gate.tmp","$tick")
    [io.file]::Move("$gate.tmp",$gate)
    for ($i=0;$i -lt 15;$i++) {
        Start-Sleep -Milliseconds 100
        if ($target.HasExited -or (Test-Path "$Evidence/primary.result") -or (Test-Path "$Evidence/reserve.result")) { break }
        if ((Test-Path "$Evidence/primary.second") -and (Test-Path "$Evidence/reserve.second")) {
            $due=[math]::Min([double](Get-Content "$Evidence/primary.second"),[double](Get-Content "$Evidence/reserve.second"))
            $remaining=$due-([Diagnostics.Stopwatch]::GetTimestamp()-$origin)/$hz
            if ($remaining -lt 4) { break }
            "Second gate ready. Remaining seconds $remaining"
            return
        }
    }
    throw 'No safe second start. Do not play.'
}

$peer=if ($Worker -eq 'primary') { 'reserve' } else { 'primary' }
$reason='monitor error'
$stream=$null
try {
    $arm=[datetime]::new([long]$plan.UtcTicks,[DateTimeKind]::Utc)
    $state=New-PairState $arm
    $stream=[IO.File]::Open($log,'Open','Read','ReadWrite')
    $stream.Position=$plan.Offset
    $buffer=[byte[]]::new(65536)
    Set-Content "$Evidence/$Worker.ready" "$PID $($plan.HostId) $($plan.Started) $($plan.Offset)"
    $next=0
    $healthy=$true
    while ($true) {
        $target.Refresh()
        $invalid=Test-PairBinding $target $plan
        if ($invalid) { $reason=$invalid; break }
        $chunk=Get-PairChunk $stream $buffer
        $second=if (Test-Path $gate) { ([long](Get-Content $gate)-$origin)/$hz } else { $null }
        $elapsed=([Diagnostics.Stopwatch]::GetTimestamp()-$origin)/$hz
        if ($elapsed -ge $next) {
            Add-Content "$Evidence/$Worker.csv" "$([datetime]::UtcNow.ToString('o')),$($target.PrivateMemorySize64),$($target.WorkingSet64)"
            $next=$elapsed+1
            if ($elapsed -gt 5) {
                $healthy=([datetime]::UtcNow-(Get-Item "$Evidence/$peer.csv").LastWriteTimeUtc).TotalSeconds -lt 5 -and
                    !(Test-Path "$Evidence/$peer.result") -and !(Get-Item "$Evidence/$peer.err").Length
            }
        }
        $before=$state.Journal.Count
        $opening=$null -eq $state.Second -and $null -ne $second
        $now=[datetime]::UtcNow
        $stop=Update-PairGuard $state $chunk $elapsed $now $healthy $second
        for ($i=$before;$i -lt $state.Journal.Count;$i++) {
            Add-Content "$Evidence/$Worker.events" $state.Journal[$i]
            Add-Content "$Evidence/$Worker.receipts" "$($now.ToString('o')),$elapsed,$($state.Journal[$i])"
        }
        if ($stop -eq 'campaign complete' -and $stream.Position -ne $stream.Length) { continue }
        if ($stop) { $reason=$stop; break }
        if ($opening) {
            [io.file]::WriteAllText("$Evidence/$Worker.tmp","$($state.Due)")
            [io.file]::Move("$Evidence/$Worker.tmp","$Evidence/$Worker.second")
        }
        if ($stream.Position -eq $stream.Length) { Start-Sleep -Milliseconds 100 }
    }
} finally {
    # Normal close only. A peer failure or missed boundary takes the emergency path without settling.
    $reason=Invoke-PairClose $target $plan $Worker $reason
    if ($stream) { $stream.Dispose() }
    Set-Content "$Evidence/$Worker.result" "$([datetime]::UtcNow.ToString('o')) $reason exit=$($target.HasExited)"
    if (!$target.HasExited) { throw 'Host still open. Intervene immediately.' }
}
