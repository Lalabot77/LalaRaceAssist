# Frozen observations are local to this test script. The witness itself has
# no injection switches, fixture admission or access to controller commands.
param([Parameter(Mandatory)][string]$Directory)
$ErrorActionPreference='Stop'
. "$PSScriptRoot/../Forwarding.ps1"
Initialize-WindowsExchange
. "$PSScriptRoot/WitnessIdentity.ps1"
$frequency=[Diagnostics.Stopwatch]::Frequency
$watchUntil=[long]::MaxValue
$count=0
$writer=[IO.StreamWriter]::new("$Directory/completion.jsonl",$false)
$writer.AutoFlush=$true
$launcher="$Directory/LalaObservationFixture.exe"
$name='LalaObservationFixture'
$realImage=(Get-Command Read-WitnessImage).ScriptBlock
$realRows=(Get-Command Read-WitnessRows).ScriptBlock
function Read-WitnessImage($process) {
    if ($mode -eq 'missing') { return }
    if ($mode -eq 'error') { throw [ComponentModel.Win32Exception]::new(5) }
    & $realImage $process
}
function Read-WitnessRows($entries) {
    if ($mode -eq 'noCim') { throw [ComponentModel.Win32Exception]::new(6) }
    if ($frozen) { return $frozen }
    & $realRows $entries
}
function Get-WitnessTick {
    if ($clock.Count) { return $clock.Dequeue() }
    [Diagnostics.Stopwatch]::GetTimestamp()
}
function Start-IdentityCase($Process,$case) {
    $script:mode='normal'
    $script:seen=@{}
    $script:clock=[Collections.Generic.Queue[long]]::new()
    Write-Sighting 'Case' $Process.Id $case
    Save-Process $Process job
    $script:item=@($seen.Values)[0]
}
function Assert-State($expected,$attempts) {
    if ($item.state -ne $expected -or $item.attempts -ne $attempts -or
        ($expected -ne 'bound' -and $item.verified)) { throw "Unexpected $($item.state) after $($item.attempts)" }
}
try {
    # Warm CIM and the PowerShell function paths on the test shell.
    $me=Get-Process -Id $PID
    Start-IdentityCase $me context
    Update-WitnessIdentities
    $p=Start-Process $launcher -ArgumentList '1700' -WindowStyle Hidden -PassThru
    Start-IdentityCase $p complete
    $pin=$item.pin
    $origin=$item.discovered
    $mode='missing'
    Update-WitnessIdentities
    Assert-State pending 1
    Save-Process (Get-Process -Id $p.Id) census
    $mode='normal'
    Update-WitnessIdentities
    Assert-State bound 2
    Update-WitnessIdentities
    Assert-State bound 2
    if ($seen.Count -ne 1 -or $origin -ne $item.discovered -or ![object]::ReferenceEquals($pin,$item.pin) -or
        $item.known.parent -ne $PID -or $item.known.parentBorn -ne $me.StartTime.ToUniversalTime().Ticks -or
        $item.known.imageHash -ne (Get-FileHash $launcher).Hash -or !$item.known.arguments.EndsWith(' 1700')) {
        throw 'Lifetime or metadata changed'
    }
    $rows=Get-Content "$Directory/completion.jsonl"|ConvertFrom-Json
    $attempts=@($rows|Where-Object { $_.kind -eq 'IdentityAttempt' -and $_.id -eq $p.Id })
    if ($attempts.Count -ne 2 -or 'path' -notin $attempts[0].data.missing -or
        $attempts[1].data.outcome -ne 'bound' -or $attempts[1].data.finish -ge $item.until) { throw 'Lost failed query' }
    "PASS missing path, same pin and discovery, full later join in $(($item.verified-$origin)*1000/$frequency) ms"

    Start-IdentityCase $p exit
    $mode='missing'
    Update-WitnessIdentities
    Assert-State pending 1
    if (!$p.WaitForExit(4000) -or $p.ExitCode -ne 23) { throw 'Missing exit' }
    Update-WitnessIdentities
    Assert-State incomplete 1
    'PASS exit before completion stays incomplete'

    # Reuse a captured OS row of this test shell. Keep a real live pin.
    $name=$me.ProcessName
    $frozen=Get-CimInstance Win32_Process -Filter "ProcessId=$PID" -OperationTimeoutSec 2
    Start-IdentityCase $me persistent
    $mode='error'
    Update-WitnessIdentities
    Assert-State pending 1
    $mode='noCim'
    Update-WitnessIdentities
    Assert-State pending 2
    $clock.Enqueue($item.until)
    Update-WitnessIdentities
    Assert-State incomplete 2
    $rows=Get-Content "$Directory/completion.jsonl"|ConvertFrom-Json
    $failed=@($rows|Where-Object { $_.kind -eq 'IdentityAttempt' -and $_.id -eq $PID })
    if ($failed[-2].data.errors.path.native -ne 5 -or !$failed[-2].data.errors.path.hresult -or
        $failed[-1].data.errors.cim.native -ne 6 -or $failed[-1].data.errors.cim.type -ne 'System.ComponentModel.Win32Exception') {
        throw 'Query fault details lost'
    }
    'PASS persistent absence, image and CIM errors retained, no stitching or late completion'

    foreach ($case in 'conflict','birth','replacement','arguments','parent') {
        Start-IdentityCase $me $case
        $mode='missing'
        Update-WitnessIdentities
        Assert-State pending 1
        $mode='normal'
        $real=$frozen
        $frozen=$real|Select-Object ProcessId,SessionId,CreationDate,ExecutablePath,ParentProcessId,CommandLine
        switch ($case) {
            conflict { $frozen.ExecutablePath+='.other' }
            birth { $frozen.CreationDate=$real.CreationDate.AddTicks(100) }
            replacement { $item.process=Get-Process -Id $PID }
            arguments { $frozen.CommandLine+=' other' }
            parent { $frozen.ParentProcessId=$PID }
        }
        Update-WitnessIdentities
        $frozen=$real
        $item.process=$me
        Update-WitnessIdentities
        Assert-State contradictory $(if ($case -eq 'replacement') { 1 } else { 2 })
    }
    'PASS conflicting path, simulated PID reuse, replacement handle, changed arguments or parent stay contradictory'

    foreach ($delta in -1,0,1) {
        Start-IdentityCase $me "boundary$delta"
        $mode='missing'
        Update-WitnessIdentities
        Assert-State pending 1
        $mode='normal'
        $clock.Enqueue($item.until-2)
        $clock.Enqueue($item.until+$delta)
        Update-WitnessIdentities
        Assert-State $(if ($delta -lt 0) { 'bound' } else { 'incomplete' }) 2
    }
    'PASS completion one tick before deadline, exact and late refusal'
    Start-IdentityCase $me cap
    $watchUntil=$item.discovered+1
    $clock.Enqueue($watchUntil)
    Update-WitnessIdentities
    Assert-State incomplete 0
    if ($item.until -ne $watchUntil) { throw 'Watchdog ceiling moved' }
    'PASS earlier absolute cap withdraws observation before any query'
} finally { $writer.Dispose() }
