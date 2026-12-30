#requires -Version 7.4
# Fresh private workers and file-backed host doubles only. Faults are text
# changes to the disposable copies. Production workers have no fault switches.
param([ValidateSet('Target','Stress','Combined')][string]$Profile='Target',
    [string]$Group,[string]$Folder)
$ErrorActionPreference='Stop'
. "$PSScriptRoot/Campaign.ps1"
. "$PSScriptRoot/Test-Workers.ps1"
$pwsh=(Get-Process -Id $PID).Path

function Set-StartupFault($Case,$Path) {
    $arm=Get-Content "$Path/PairGuard.ps1" -Raw
    $lib=Get-Content "$Path/Forwarding.ps1" -Raw
    $before=$arm+$lib
    switch ($Case) {
        Normal { return }
        Ordering {
            # Freeze both in the old ready-before-first-poll gap. Neither
            # can append a monitoring sample until the peer has inspected it.
            $arm=$arm.Replace('    $extraSince=0',@'
    $until=[Diagnostics.Stopwatch]::GetTimestamp()+2*$hz
    while (![IO.File]::Exists("$Evidence/$peer.ready")) {
        if ([Diagnostics.Stopwatch]::GetTimestamp() -ge $until) { throw 'Missing ready peer' }
        [Threading.Thread]::Sleep(5)
    }
    if ([IO.File]::ReadAllLines("$Evidence/$peer.csv").Length -ne 1) { throw 'Missing initial peer sample' }
    $boot.inspected=[Diagnostics.Stopwatch]::GetTimestamp()
    [IO.File]::WriteAllText("$Evidence/$Worker.checked",'ok')
    while (![IO.File]::Exists("$Evidence/$peer.checked")) {
        if ([Diagnostics.Stopwatch]::GetTimestamp() -ge $until) { throw 'Missing inspection' }
        [Threading.Thread]::Sleep(5)
    }
    $extraSince=0
'@)
        }
        Partial {
            $arm=$arm.Replace('            $child=Start-Process',@'
            if ($name -eq 'reserve') { throw 'fixture reserve creation refused' }
            $child=Start-Process
'@)
        }
        { $_ -in 'Primary','Reserve','Both' } {
            $arm=$arm.Replace('        $watch=@{run=',(('        if ($Worker -eq "'+$Case+'" -or "'+$Case+'" -eq "Both") { throw "fixture init $Worker" }')+[Environment]::NewLine+'        $watch=@{run='))
        }
        Publish {
            $arm=$arm.Replace('    [IO.File]::Move("$Evidence/$Worker.ready.tmp"',@'
    if ($Worker -eq 'reserve') { throw 'fixture readiness publication failed' }
    [IO.File]::Move("$Evidence/$Worker.ready.tmp"
'@)
        }
        Peer {
            $arm=$arm.Replace('    $boot.publishing=',@'
    if ($Worker -eq 'reserve') { [Environment]::Exit(37) }
    $boot.publishing=
'@)
        }
        Lost {
            $arm=$arm.Replace('        for ($i=0; $i -lt 65;',@'
        $end=[Diagnostics.Stopwatch]::GetTimestamp()+6*$hz
        while (![IO.File]::Exists("$Evidence/pins")) {
            if ([Diagnostics.Stopwatch]::GetTimestamp() -ge $end) { throw 'Outside observer missing' }
            Start-Sleep -Milliseconds 10
        }
        [Environment]::Exit(37)
        for ($i=0; $i -lt 65;
'@)
        }
        { $_ -in 'Discovery','Cim','Image','Hash','Near','Late' } {
            $stage=@{Discovery='lookup';Cim='key';Image='identity';Hash='image';Near='hashed';Late='key'}[$Case]
            $point='$timing.'+$stage+'=[Diagnostics.Stopwatch]::GetTimestamp()'
            $inject='[Threading.Thread]::Sleep(140)'
            if ($Case -in 'Near','Late') {
                $ms=if ($Case -eq 'Near') { 1650 } else { 2020 }
                $inject='$timing.held=[Diagnostics.Stopwatch]::GetTimestamp(); while (!$timing.waitStart -and [Diagnostics.Stopwatch]::GetTimestamp()-$timing.held -lt [Diagnostics.Stopwatch]::Frequency) { [Threading.Thread]::Sleep(1) }; $left=[int](($timing.waitStart-[Diagnostics.Stopwatch]::GetTimestamp())*1000/[Diagnostics.Stopwatch]::Frequency)+'+$ms+'; if ($left -gt 0) { [Threading.Thread]::Sleep($left) }'
            }
            $lib=$lib.Replace($point,($point+'; if ($timing.role -eq "primary") { '+$inject+' }'))
        }
        default { throw 'Unknown startup case' }
    }
    if ($before -ceq ($arm+$lib)) { throw "Missing injection $Case" }
    [IO.File]::WriteAllText("$Path/PairGuard.ps1",$arm)
    [IO.File]::WriteAllText("$Path/Forwarding.ps1",$lib)
}

function Invoke-StartupCase($Case,$Path) {
    $root=$Path
    New-TestWorkers $root
    Set-StartupFault $Case $root
    $log="$root/SimHub.txt"
    [IO.File]::WriteAllText($log,'')
    $plan=Read-Campaign (Get-Content "$PSScriptRoot/pair.json" -Raw)
    $plan.campaignId=[guid]::NewGuid().ToString()
    $c=New-Run $plan $PID
    $c.started=(Get-Process -Id $PID).StartTime.ToUniversalTime().Ticks
    $c.recording=@{digest='test'}
    $dir="$($c.run)/guards"
    $c.target=[pscustomobject]@{}
    $c.target|Add-Member ScriptProperty HasExited {
        [IO.File]::Exists("$dir/primary.close") -or [IO.File]::Exists("$dir/reserve.close")
    }
    $failure=$null
    try {
        $pair=@(& "$root/PairGuard.ps1" -Evidence $dir -HostId $PID -ControllerProfile pair -Startup $c)
        if ($pair.Count -ne 2) { throw 'Missing worker pair' }
    } catch { $failure=$_ }
    $why=if ($failure) { $failure.Exception.Message } else { 'fixture retirement after acknowledgement' }
    Complete-Failure $c $why $failure 3>$null
    $summary=Save-Summary $c
    $ok=$Case -in 'Normal','Ordering','Discovery','Cim','Image','Hash','Near'
    $count=if ($Case -eq 'Partial') { 1 } else { 2 }
    if ($ok -ne [bool]$c.guardStart.acknowledged -or $ok -eq [bool]$failure -or
        !$summary.outstanding -or $summary.dispatch -or $summary.firstFailure.message -cne $why -or
        $summary.transport -ne 'SKIPPED' -or $summary.exit -ne 'PASS' -or $c.children.Count -ne $count -or
        $summary.collectionErrors.Count -or (Read-Record "$($c.run)/abort"|ConvertFrom-Json).message -cne $why) {
        throw "Wrong $Case outcome $why / $($summary.shutdownFailure)"
    }
    $boots=@{}
    foreach ($role in 'primary','reserve') {
        $status=$summary.workers[$role]
        if ($role -eq 'reserve' -and $Case -eq 'Partial') {
            if ($status.exited -or $summary.shutdownFailure -ne 'Worker exit unverified' -or
                $why -ne 'fixture reserve creation refused') { throw 'Partial fault lost' }
            continue
        }
        if (!$status.exited -or !$status.signalled -or $status.exitUtc -le $status.born -or
            $status.pid -ne $c.guardStart.workers[$role].id) { throw "$role lost its pin" }
        if ($Case -eq 'Peer' -and $role -eq 'reserve') {
            if ($status.exitCode -ne 37 -or $status.ready) { throw 'Unexpected peer exit' }
            continue
        }
        $b=Read-Record "$dir/$role.startup.json" 16384|ConvertFrom-Json
        $boots[$role]=$b
        if (!$b.safe -or $b.pid -ne $status.pid -or $b.born -ne $status.born) { throw 'Trace mismatch' }
        if ($ok -and (!$b.journal -or $b.journal -gt $b.ready -or
            [IO.File]::ReadAllLines("$dir/$role.csv").Length -lt 3 -or
            ($Case -eq 'Ordering' -and $b.inspected -le $b.ready))) { throw "Invalid $role heartbeat order" }
        if ($ok -and (!$b.ready -or !$b.signalled -or !$b.self.imageHash -or $b.self.parent -ne $PID -or
            $b.self.parentBorn -ne $c.started -or $b.ready -gt $c.guardStart.acknowledged -or
            $status.exitCode -or $status.stderrBytes -or $b.fault)) { throw "Invalid $role success" }
        if (($role -eq $Case -or $Case -eq 'Both') -and $status.startup.message -cne "fixture init $role") {
            throw "Wrong initialisation fault $role"
        }
    }
    if ($Case -ne 'Partial' -and $summary.shutdownFailure) { throw $summary.shutdownFailure }
    $a=$boots.primary
    switch ($Case) {
        Publish { if ($boots.reserve.fault.message -ne 'fixture readiness publication failed' -or $boots.reserve.ready) { throw 'Wrong publication failure' } }
        Late { if ($a.signalled -or $a.ready -or $a.fault.message -ne 'Worker identity provider unavailable' -or
            !$a.held -or $a.atTimeout -ne 'key' -or $a.waitEnd-$a.waitStart -lt 1.79*$frequency) { throw 'Late proof accepted' } }
        Near { if (!$a.held -or !$a.signalled -or $a.finished-$a.waitStart -lt 1.6*$frequency -or
            $a.finished-$a.waitStart -ge 1.8*$frequency) { throw 'Near boundary not observed' } }
        Discovery { if ($a.found-$a.lookup -lt 0.13*$frequency) { throw 'Missing delayed lookup' } }
        Cim { if ($a.cim-$a.key -lt 0.13*$frequency) { throw 'Missing delayed CIM' } }
        Image { if ($a.image-$a.identity -lt 0.13*$frequency) { throw 'Missing delayed image' } }
        Hash { if ($a.hashed-$a.image -lt 0.13*$frequency) { throw 'Missing delayed hash' } }
    }
    "PASS $Case created=$count acknowledged=$ok retained claim, all created exits verified"
}

function Test-StartupLoss($Path) {
    $deadline=(Get-Tick)+15*$frequency
    $proc=Start-Process $pwsh -WindowStyle Hidden -PassThru -ArgumentList @(
        '-NoProfile','-File',('"{0}"' -f $PSCommandPath),'-Group','Lost','-Folder',('"{0}"' -f $Path)) -RedirectStandardError "$Path.err"
    $pins=@{}
    $proof=@{}
    do {
        $dir=Get-ChildItem "$Path/runs/*/guards" -Directory -ErrorAction SilentlyContinue|Select-Object -First 1 -ExpandProperty FullName
        if ((Get-Tick) -ge $deadline -or $proc.HasExited) { throw 'Controller exited before pinning' }
        Start-Sleep -Milliseconds 20
    } until ($dir -and (Test-Path "$dir/reserve.creation.startup.json"))
    foreach ($role in 'primary','reserve') {
        $record=Read-Record "$dir/$role.creation.startup.json"|ConvertFrom-Json
        $p=Get-Process -Id $record.id
        [void]$p.Handle
        if ($p.StartTime.ToUniversalTime().Ticks -ne $record.born) { throw 'Lost fixture birth' }
        $pins[$role]=$p
    }
    Write-Record "$dir/pins" 'observed'
    if (!$proc.WaitForExit(8000) -or $proc.ExitCode -ne 37) { throw 'Wrong controller exit' }
    foreach ($role in 'primary','reserve') {
        $p=$pins[$role]
        $birth=$p.StartTime.ToUniversalTime().Ticks
        if (!$p.WaitForExit(12000)) { throw 'Guard still running' }
        $stamp=Get-ForwardExit $p $birth
        $b=Read-Record "$dir/$role.startup.json" 16384|ConvertFrom-Json
        if (!$stamp -or !$b.safe -or $b.born -ne $birth -or (Test-Path "$dir/controller.startup.json") -or
            ($b.reason -ne 'controller exited' -and $b.fault.message -notmatch "process.*$($proc.Id)")) {
            throw "Loss not established $role"
        }
        $proof[$role]=@{id=$p.Id;born=$birth;signalled=$true;exitUtc=$stamp;code=$p.ExitCode}
    }
    if (!(Test-Path "$Path/outstanding.json") -or !(Test-Path "$dir/*.close")) { throw 'Lost controller claim' }
    Write-Record "$Path/independent.json" (ConvertTo-Wire $proof)
    'PASS Lost independent pins before controller exit 37, both worker exits and retained claim'
}

if ($Group) {
    $full=[IO.Path]::GetFullPath($Folder)
    $temp=[IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\')
    if (!$full.StartsWith("$temp\",[StringComparison]::OrdinalIgnoreCase) -or
        $full.Substring($temp.Length) -notmatch '^\\Lala-IB5B5-start-[a-f0-9-]{36}\\[a-zA-Z0-9]+$' -or (Test-Path $full)) {
        throw 'Private fresh path required'
    }
    if ($Group -eq 'Warm') {
        Invoke-StartupCase Normal ($full+'a')
        Invoke-StartupCase Normal ($full+'b')
    } else { Invoke-StartupCase $Group $full }
    return
}
$base=Join-Path ([IO.Path]::GetTempPath()) ('Lala-IB5B5-start-'+[guid]::NewGuid())
[void][IO.Directory]::CreateDirectory($base)
"Private fixtures $base"
# Each string is one wave. '+' means concurrently scheduled fresh
# controllers. Warm keeps a controller process for two fresh worker pairs.
$waves=switch ($Profile) {
    Target { 'Normal','Ordering','Discovery','Cim','Image','Hash','Near','Late','Primary','Reserve','Both','Partial','Publish','Peer','Lost' }
    Stress { 'Normal','Normal','Normal','Warm','Normal+Normal','Normal+Normal','Primary','Reserve','Partial','Publish' }
    Combined { 'Normal','Partial','Primary' }
}
Write-Record "$base/profile.json" (ConvertTo-Wire @{profile=$Profile;waves=$waves;head=(git -C $PSScriptRoot rev-parse HEAD)})
$index=0
$failures=0
foreach ($wave in $waves) {
    $jobs=foreach ($case in $wave.Split('+')) {
        $index++
        $folder="$base/$index$case"
        if ($case -eq 'Lost') { continue }
        $p=Start-Process $pwsh -WindowStyle Hidden -PassThru -ArgumentList @(
            '-NoProfile','-File',('"{0}"' -f $PSCommandPath),'-Group',$case,'-Folder',('"{0}"' -f $folder)) -RedirectStandardOutput "$folder.out" -RedirectStandardError "$folder.err"
        @{process=$p;path=$folder;expected=if ($case -eq 'Warm') { 2 } else { 1 }}
    }
    if ($wave -eq 'Lost') { Test-StartupLoss $folder; continue }
    foreach ($job in $jobs) {
        if (!$job.process.WaitForExit(60000)) { throw 'Unresolved startup fixture' }
        $lines=Get-Content "$($job.path).out"
        if ($job.process.ExitCode -or (Get-Item "$($job.path).err").Length -or @($lines -cmatch '^PASS ').Count -ne $job.expected) {
            $failures++
            "FAIL $($job.path)"
            Get-Content "$($job.path).err"
        } else { $lines }
    }
}
if ($failures) { throw "$failures startup fixture failures. Preserve all records." }
