# Default to one exclusive pass in the installed SimHub. Arm in Live before playback.
[CmdletBinding(DefaultParameterSetName='Arm')]
param(
    [Parameter(Mandatory,ParameterSetName='Test')][switch]$SelfTest,
    [Parameter(Mandatory,ParameterSetName='Arm')][int]$HostId,
    [Parameter(Mandatory,ParameterSetName='Arm')][ValidateRange(10,7200)][int]$Seconds,
    [Parameter(Mandatory,ParameterSetName='Arm')][string]$Evidence,
    [ValidateSet('primary','reserve')][string]$Worker,
    [long]$Started,
    [long]$Offset,
    [Parameter(ParameterSetName='Arm')][switch]$Supervised,
    [Parameter(ParameterSetName='Arm')][ValidateRange(2,2147483647)][int]$MaxRaces,
    [long]$Origin
)
$ErrorActionPreference = 'Stop'

function Get-StopReason($Tail, $Elapsed, $Deadline, $Healthy) {
    if ($Tail.Contains('INFO - Replay restarted')) { return 'first wrap' }
    if ($Tail.Contains('Replay mode : Live')) { return 'returned to Live' }
    if ($Tail -match 'OutOfMemoryException|Property snapshot [^\r\n]*?failed(?![^\r\n]*Rolling CSV limit \()') {
        return 'diagnostic failure'
    }
    if (!$Healthy) { return 'monitor lost' }
    if ($Elapsed -ge $Deadline) { return 'deadline' }
}

function Read-GuardTail($Stream, $Cursor) {
    if ($Stream.Length -lt $Stream.Position) { throw 'log truncated' }
    # Read a bounded chunk and retain overlap for split log messages.
    $count = $Stream.Read($Cursor.Buffer,0,$Cursor.Buffer.Length)
    $tail = $Cursor.Last + [Text.Encoding]::UTF8.GetString($Cursor.Buffer,0,$count)
    $Cursor.Last = $tail.Substring([Math]::Max(0,$tail.Length-256))
    return $tail
}

$cursor = @{Buffer=[byte[]]::new(65536);Last=''}
if ($SelfTest) {
    $data = [IO.MemoryStream]::new()
    $bytes = [Text.Encoding]::UTF8.GetBytes('INFO - Replay restarted')
    $data.Write($bytes,0,$bytes.Length)
    $data.Write($bytes,0,13)
    $data.Position = $bytes.Length
    if (Get-StopReason (Read-GuardTail $data $cursor) 1 10 $true) { throw 'old wrap' }
    $data.Write($bytes,13,($bytes.Length-13))
    $data.Position -= ($bytes.Length-13)
    if ((Get-StopReason (Read-GuardTail $data $cursor) 2 10 $true) -ne 'first wrap') { throw 'split wrap' }
    if ((Get-StopReason '' 1 10 $false) -ne 'monitor lost') { throw 'interruption' }
    if ((Get-StopReason '' 10 10 $true) -ne 'deadline') { throw 'deadline' }
    if ((Get-StopReason 'Property snapshot export failed' 1 10 $true) -ne 'diagnostic failure') { throw 'fault' }
    if (Get-StopReason 'Property snapshot export failed for marker count 0: Rolling CSV limit (8 MiB or 8192 captures).' 2 10 $true) { throw 'expected bounded stop' }
    if ((Get-StopReason 'Replay mode : Live' 2 10 $true) -ne 'returned to Live') { throw 'Live' }
    $data.SetLength(0)
    $data.Position = 1
    try { Read-GuardTail $data $cursor; throw 'missed truncation' } catch { if ($_.Exception.Message -ne 'log truncated') { throw } }
    'PASS guard controls'
    return
}

if ($Supervised) {
    . "$PSScriptRoot/Campaign.ps1"
    $campaign = New-Campaign $MaxRaces
} elseif ($MaxRaces) { throw '-MaxRaces requires -Supervised' }

$install = Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'SimHub'
$target = Get-Process -Id $HostId
if ($target.Path -ne (Join-Path $install 'SimHubWPF.exe')) { throw 'Unexpected process' }
$log = Join-Path $install 'Logs\SimHub.txt'
if (!$Worker) {
    $Started = $target.StartTime.ToUniversalTime().Ticks
    if ((Get-Content -Raw "$install\PluginsData\GlobalSimhubSettings.json" | ConvertFrom-Json).CloseInTray -ne $false) {
        throw 'Normal window close must exit SimHub'
    }
    if (Test-Path -LiteralPath $Evidence) { throw 'Use a fresh guard evidence folder' }
    $Evidence = (New-Item -ItemType Directory -Path $Evidence).FullName
    $Offset = (Get-Item -LiteralPath $log).Length
    if ($Supervised) {
        if (!$target.MainWindowHandle.ToInt64()) { throw 'Require the main SimHub window in Live' }
        $Origin = [Diagnostics.Stopwatch]::GetTimestamp()
        @{hostId=$HostId; started="$Started"; offset=$Offset; maximum=$MaxRaces; seconds=$Seconds
          utc=[datetime]::UtcNow.ToString('o'); termination='018E'; window=$target.MainWindowHandle.ToInt64()
          title=$target.MainWindowTitle} | ConvertTo-Json | Set-Content "$Evidence/plan.json"
    }
    $children = foreach ($name in 'primary','reserve') {
        $arguments = @('-NoProfile','-File',('"{0}"' -f $PSCommandPath),'-HostId',$HostId,'-Seconds',$Seconds,
            '-Evidence',('"{0}"' -f $Evidence),'-Worker',$name,'-Started',$Started,'-Offset',$Offset)
        if ($Supervised) { $arguments += @('-Supervised','-MaxRaces',$MaxRaces,'-Origin',$Origin) }
        Start-Process -FilePath (Get-Process -Id $PID).Path -ArgumentList $arguments -WindowStyle Hidden -PassThru -RedirectStandardError "$Evidence\$name.err"
    }
    for ($i=0; $i -lt 50; $i++) {
        Start-Sleep -Milliseconds 100
        if ($children[0].HasExited -or $children[1].HasExited) { throw 'Guard startup failed. Do not play.' }
        if ((Test-Path "$Evidence\primary.ready") -and (Test-Path "$Evidence\reserve.ready")) {
            "Armed host $HostId for $Seconds seconds. Guard PIDs $($children.Id -join ', ')"
            return
        }
    }
    throw 'Guard not ready. Do not play.'
}

if ($target.StartTime.ToUniversalTime().Ticks -ne $Started) { throw 'Host changed' }
$clock = [Diagnostics.Stopwatch]::StartNew()
$reason = 'monitor error'
try {
    $share = if ($Supervised) { 'ReadWrite' } else { 'ReadWrite, Delete' }
    $stream = [IO.File]::Open($log,'Open','Read',$share)
    if ($Supervised) {
        $rolling = Join-Path $install 'Logs/LalaPluginData/PropertySnapshot_Rolling.csv'
        $initialSize = if (Test-Path -LiteralPath $rolling) { (Get-Item -LiteralPath $rolling).Length } else { 0 }
        $closingSince = $null
    }
    $stream.Position = $Offset
    Set-Content "$Evidence\$Worker.ready" "$PID $HostId $Started $Offset"
    $nextSample = 0
    while (!$target.HasExited) {
        if ($Supervised) {
            # Same monotonic origin for both workers, including startup and Live gaps.
            $elapsed = ([Diagnostics.Stopwatch]::GetTimestamp() - $Origin) / [Diagnostics.Stopwatch]::Frequency
        } else {
            $tail = Read-GuardTail $stream $cursor
            $elapsed = $clock.Elapsed.TotalSeconds
        }
        $healthy = $true
        if ($elapsed -ge $nextSample) {
            $target.Refresh()
            Add-Content "$Evidence\$Worker.csv" "$([datetime]::UtcNow.ToString('o')),$($target.PrivateMemorySize64),$($target.WorkingSet64)"
            $nextSample = $elapsed + 1
            $peer = if ($Worker -eq 'primary') { 'reserve' } else { 'primary' }
            if ($elapsed -gt 6) {
                $healthy = ([datetime]::UtcNow - (Get-Item "$Evidence\$peer.csv").LastWriteTimeUtc).TotalSeconds -lt 5
            }
        }
        if ($Supervised) {
            if ($stream.Length -lt $stream.Position) { throw 'log truncated' }
            $count = $stream.Read($cursor.Buffer,0,$cursor.Buffer.Length)
            $before = $campaign.Events.Count
            $stop = Update-Campaign $campaign ([Text.Encoding]::UTF8.GetString($cursor.Buffer,0,$count)) $elapsed ([datetime]::Now)
            for ($i=$before; $i -lt $campaign.Events.Count; $i++) {
                $event = $campaign.Events[$i]
                Add-Content "$Evidence/$Worker.events" $event
                if ($event.Contains('|Stop|')) {
                    $size = (Get-Item -LiteralPath $rolling).Length
                    if ($size -le $initialSize -or $size -gt 8MB) { throw 'missing or invalid capture' }
                    $initialSize = $size
                }
            }
            if ($campaign.Phase -eq 'Closing' -and $null -eq $closingSince) { $closingSince = $elapsed }
            if (!$stop) { $stop = Get-CampaignStop $campaign $elapsed $Seconds $healthy $closingSince }
        } else {
            $stop = Get-StopReason $tail $elapsed $Seconds $healthy
        }
        if ($stop) { $reason = $stop; break }
        if ($stream.Position -eq $stream.Length) { Start-Sleep -Milliseconds 100 }
    }
} finally {
    # A failing recorder must not bypass shutdown. Never kill a process or follow a recycled PID.
    if (!$target.HasExited) {
        # When the operator has already stopped playback, allow the overlay to unload before host exit.
        if ($reason -eq 'returned to Live') { [void]$target.WaitForExit(5000) }
        if ($Worker -eq 'reserve' -and (!$Supervised -or $reason -eq 'campaign complete')) { [void]$target.WaitForExit(12000) }
        for ($i=0; $i -lt 2 -and !$target.HasExited; $i++) {
            $target.Refresh()
            if ($target.StartTime.ToUniversalTime().Ticks -ne $Started) { throw 'Host changed' }
            [void]$target.CloseMainWindow()
            [void]$target.WaitForExit(10000)
        }
    } else { $reason = 'host exited' }
    if ($stream) { $stream.Dispose() }
    Set-Content "$Evidence\$Worker.result" "$([datetime]::UtcNow.ToString('o')) $reason exit=$($target.HasExited)"
    if (!$target.HasExited) { throw 'Host still open. Intervene immediately.' }
}
