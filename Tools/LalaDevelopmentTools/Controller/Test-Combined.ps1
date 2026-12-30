#requires -Version 7.4
# One fixed offline profile per invocation. No loop over attempts, resume or
# exclusion list. Parallel lanes use unique fixture trees and fresh processes.
param([string]$Python='python',[string]$Archive,
    [ValidateSet('Controller','Refusals','Protection')][string]$Lane,[string]$Directory)
$ErrorActionPreference='Stop'
$power=(Get-Process -Id $PID).Path
$tools=(Get-Item "$PSScriptRoot/..").FullName

function Invoke-Check($Script,[string[]]$Options=@()) {
    # Limit heavyweight synthetic campaign and recovery suites to two.
    # Recovery also starts a fresh process and hashes fixture trees. Never wait
    # inside a controller, guard, witness or running fixture.
    if ($Script -in 'Controller/Test-Campaign','Controller/Test-Recovery','Controller/Test-Lifecycle','Controller/Test-ForwardWorkers',
        'Controller/Test-Startup','Controller/Test-Concurrent','Controller/Test-IdleSession') {
        if (!$slots.WaitOne(180000)) { throw "Offline fixture capacity unavailable for $Script" }
        try { Invoke-Suite $Script $Options }
        finally { [void]$slots.Release() }
    } else { Invoke-Suite $Script $Options }
}

function Invoke-Suite($Script,[string[]]$Options) {
    $state.index++
    $label="$Lane-$($state.index)"
    $output="$Directory/$label.txt"
    Add-Content "$Directory/$Lane.log" "$([datetime]::UtcNow.ToString('o')) BEGIN $label $Script $Options"
    if ($Script -eq 'SnapshotPython') {
        Push-Location "$tools/../Snapshot"
        try { & $Python -B -m unittest discover -s . -p 'test*.py' *> $output }
        finally { Pop-Location }
    } else {
        & $power -NoProfile -NonInteractive -File "$tools/$Script.ps1" @Options *> $output
    }
    $exitCode=$LASTEXITCODE
    $lines=Get-Content -LiteralPath $output
    $pass=@($lines -cmatch '^PASS ').Count
    Add-Content "$Directory/$Lane.log" "$([datetime]::UtcNow.ToString('o')) END $label exit=$exitCode passes=$pass"
    if ($exitCode -or !$lines -or ($lines -match '^FAIL ')) { throw "Failed $label $Script $Options" }
    if ($Script -eq 'SnapshotPython') {
        if (!($lines -match 'Ran 19 tests') -or !($lines -match '^OK$')) { throw 'Incomplete Snapshot suite' }
    } elseif (!$pass -or ($Script -eq 'Controller/Test-Lifecycle' -and $pass -ne 23) -or
        ($Script -eq 'Controller/Test-Exit' -and $pass -ne 18) -or
        ($Script -eq 'Controller/Test-Observation' -and $pass -ne 12) -or
        ($Script -eq 'Controller/Test-Idle' -and $pass -ne 6) -or
        ($Script -eq 'Controller/Test-Startup' -and $pass -ne 3) -or
        ($Script -eq 'Controller/Test-IdleProfile' -and $pass -ne 8) -or
        ($Script -eq 'Controller/Test-IdleSession' -and $pass -ne $(if ('Normal' -in $Options) { 3 } else { 1 })) -or
        ($Script -eq 'Controller/Test-Concurrent' -and $pass -ne 1)) {
        throw "Incomplete $label $Script"
    }
    if ($Script -eq 'Controller/Test-Campaign' -and '-KeepEvidence' -in $Options) {
        $retained=@($lines -cmatch '^Retained campaign ')
        if ($retained.Count -ne 1) { throw 'Retained run missing' }
        $state.id=[guid]$retained[0].Split(' ')[2]
    }
}

if ($Lane) {
    $state=@{index=0}
    $slots=[Threading.Semaphore]::new(2,2,"Local\$(Split-Path $Directory -Leaf)-offline")
    switch ($Lane) {
        Controller {
            foreach ($mode in 'single','pair') {
                $argsList=@('-KeepEvidence')
                if ($mode -eq 'pair') { $argsList+='-Pair' }
                Invoke-Check Controller/Test-Campaign $argsList
                foreach ($variant in 'normal','-FailedCampaign','-Assisted') {
                    $options=@('-CampaignId',"$($state.id)")
                    if ($variant -ne 'normal') { $options+=$variant }
                    Invoke-Check Controller/Test-Recovery $options
                }
                if ($mode -eq 'single') {
                    $argsList+='-DelayedReplay'
                    Invoke-Check Controller/Test-Campaign $argsList
                }
                Invoke-Check Controller/Test-Campaign ($argsList+'-DelayedContext')
            }
            foreach ($case in 'Normal','Controller','Peer') {
                Invoke-Check Controller/Test-IdleSession @('-Case',$case)
            }
        }
        Refusals {
            foreach ($fault in 'Consumed','Wrong','Missing','Setter') {
                Invoke-Check Controller/Test-Campaign @('-Pair','-Fault',$fault)
            }
            foreach ($field in 'NoFrame','NoStatus','NoMetadata') {
                Invoke-Check Controller/Test-Campaign @('-Absent',$field)
            }
            foreach ($case in 'Exact','Late','Missing','Wrong','Long','Multiple','Controller','Peer') {
                Invoke-Check Controller/Test-ForwardWorkers @('-Case',$case)
            }
            foreach ($case in 'Command','Simulator','Blocked') {
                Invoke-Check Controller/Test-IdleSession @('-Case',$case)
            }
        }
        Protection {
            Invoke-Check Controller/Test-Reliability
            Invoke-Check Controller/Test-Exit
            Invoke-Check Test-Offline
            Invoke-Check Test-Offline @('-ControllerFixture','-Handoff')
            Invoke-Check Test-PairGuard
            Invoke-Check ../Snapshot/Test-Campaign
            Invoke-Check SnapshotPython
            Invoke-Check Controller/Test-Wire
            Invoke-Check Controller/Test-Wire @('-Pair')
            Invoke-Check Controller/Test-Dispatch
            Invoke-Check Controller/Test-PollTrace
            if ($Archive) { Invoke-Check Controller/Test-PollTrace @('-Archive',$Archive) }
            Invoke-Check Controller/Test-Observation
            Invoke-Check Controller/Test-Lifecycle
            Invoke-Check Controller/Test-Idle @('-Profile','Combined')
            Invoke-Check Controller/Test-Startup @('-Profile','Combined')
            Invoke-Check Controller/Test-Concurrent @('-Case','Gone')
            Invoke-Check Controller/Test-Concurrent @('-Case','Foreign')
            Invoke-Check Controller/Test-IdleProfile
        }
    }
    $slots.Dispose()
    "PASS $Lane $($state.index) checks"
    return
}

$Directory=Join-Path ([IO.Path]::GetTempPath()) ("Lala-IB5B-batch-"+[guid]::NewGuid())
[void](New-Item -ItemType Directory -Path $Directory)
"Private combined evidence $Directory"
$head=git -C $tools rev-parse HEAD
if ($LASTEXITCODE -or !$head -or (git -C $tools status --porcelain)) { throw 'Require clean committed candidate' }
$py=(Get-Command $Python -CommandType Application|Select-Object -First 1).Source
$inputs=@(Get-ChildItem -File "$tools/*","$tools/Controller/*","$tools/../Snapshot/*" -Include '*.ps1','*.cs','*.cs.txt','*.json','*.py')
$inputs+=Get-Item "$tools/bin/002IB6A/Release/LalaDevelopmentTools.dll"
$hashes=$inputs|Get-FileHash
$hashes|Export-Csv "$Directory/inputs.csv" -NoTypeInformation
$start=[datetime]::UtcNow
"HEAD $head start=$($start.ToString('o')) PS=$($PSVersionTable.PSVersion) archive=$Archive"|Set-Content "$Directory/profile.txt"
$jobs=@{}
foreach ($name in 'Protection','Controller','Refusals') {
    $arguments=@('-NoProfile','-NonInteractive','-File',('"{0}"' -f $PSCommandPath),'-Lane',$name,
        '-Directory',('"{0}"' -f $Directory),'-Python',('"{0}"' -f $py))
    if ($Archive) { $arguments+=@('-Archive',('"{0}"' -f $Archive)) }
    $jobs[$name]=Start-Process $power -ArgumentList $arguments -WindowStyle Hidden -PassThru -RedirectStandardOutput "$Directory/$name.out" -RedirectStandardError "$Directory/$name.err"
}
$failed=@()
foreach ($name in $jobs.Keys) {
    $job=$jobs[$name]
    $job.WaitForExit()
    $end=Get-Content "$Directory/$name.out" -Raw
    if ($job.ExitCode -or (Get-Item "$Directory/$name.err").Length -or !$end -or !$end.StartsWith("PASS $name ")) {
        $failed+=$name
        Get-Content "$Directory/$name.err"
    } else { $end.Trim() }
}
if ((git -C $tools rev-parse HEAD) -ne $head -or (git -C $tools status --porcelain) -or
    (Compare-Object $hashes ($inputs|Get-FileHash) -Property Path,Hash)) { $failed+='source' }
$finish=[datetime]::UtcNow
$summary=@{head=$head;failed=$failed;ended=$finish;seconds=($finish-$start).TotalSeconds}
$summary|ConvertTo-Json|Set-Content "$Directory/result.json"
if ($failed.Count) { throw "Combined failure $failed. Preserve $Directory and investigate. No retry." }
"PASS complete combined run $head in $($summary.seconds) s"
