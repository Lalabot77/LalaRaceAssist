#requires -Version 7.4
# Dot-source in the existing external reservation holder. No action on import.
. "$PSScriptRoot/Campaign.ps1"
. "$PSScriptRoot/Lifecycle.ps1"

function New-ProtectedHost([string]$Configuration,[switch]$AllocatedAndSupervised,[switch]$IdleOnly) {
    $ErrorActionPreference='Stop'
    Assert-PrivateRoot
    $original=Read-Record $Configuration 32768
    $plan=Read-Campaign $original
    if ($IdleOnly -and !(Test-Path "$PSScriptRoot/IdleProfile.ps1")) { throw 'Idle support missing' }
    if (($plan.profile -ceq 'idle') -ne [bool]$IdleOnly -or (Test-Path Env:LALA_IDLE_CAMPAIGN)) { throw 'Profile intent mismatch' }
    $id=$plan.campaignId
    $baseline=Read-Record "$root/$id.preflight.json"|ConvertFrom-Json
    if (!$AllocatedAndSupervised -or $baseline.campaignId -cne $id -or
        $baseline.manifest -cne (Get-FileHash "$($baseline.folder)/protected.csv").Hash -or
        $baseline.snapshot -cne (Get-FileHash "$($baseline.folder)/Snapshot/manifest.csv").Hash -or $baseline.config -cne (Get-Digest $original) -or
        (Test-Path "$root/runs/$id") -or (Test-Path "$root/outstanding.json") -or
        (Get-Process SimHubWPF,iRacingSim* -ErrorAction SilentlyContinue) -or
        (Get-FileHash $exe).Hash -cne $forwardImage -or
        (Get-FileHash "$install/LaunchPlugin.dll").Hash -cne '4D78AF546CE9D03B699B848D5754FBC57978367715FE47DEF36155FD66E04FAD' -or
        (Get-FileHash "$install/LalaDevelopmentTools.dll").Hash -cne (Get-FileHash "$PSScriptRoot/../bin/002IB6A/Release/LalaDevelopmentTools.dll").Hash) {
        throw 'Closed protected setup required'
    }
    $key=[guid]::NewGuid().ToString()
    $s=[CampaignSpace]::new($key,$true,$false)
    $folder="$root/ownership/$id"
    [void](New-Item -ItemType Directory -Path $folder)
    if ($IdleOnly) { $s.SelectIdle() }
    $claim=ConvertTo-Wire @{campaign=$id;holder=$PID;holderBorn=[Diagnostics.Process]::GetCurrentProcess().StartTime.ToUniversalTime().Ticks;key=$key;utc=[datetime]::UtcNow.Ticks}
    Write-Record "$root/outstanding.json" $claim
    Write-Record "$folder/reservation.json" $claim
    # Only the original child inherits this inhibit. No machine/user settings.
    try {
        if ($IdleOnly) { $env:LALA_IDLE_CAMPAIGN=$id }
        $p=$s.Start(0,$exe,'',$install,[long]::MaxValue)
    } finally { if ($IdleOnly) { $env:LALA_IDLE_CAMPAIGN=$null } }
    if (!$s.Bound($p,0,$p.StartTime.ToUniversalTime().Ticks,$exe)) { throw 'Unresolved startup. Retain claim.' }
    @{space=$s;target=$p;folder=$folder;claim=$claim;configuration=(Get-Item $Configuration).FullName
      profile=$plan.profile;id=$id;key=$key;holder=$PID}
}

# Observe creation independently of .ready and of a successful Arm return.
# Pin only the published birth inside the existing infrastructure job.
# This observer grants no authority over a worker or payload.
function Update-WorkerPins($Pins,$Run,$Space) {
    foreach ($role in 'primary','reserve') {
        $path="$Run/guards/$role.creation.startup.json"
        if ($Pins[$role] -or ![IO.File]::Exists($path)) { continue }
        try {
            $created=Read-Record $path|ConvertFrom-Json
            $process=[Diagnostics.Process]::GetProcessById($created.id)
            $pin=$process.SafeHandle
            if ($pin.IsInvalid -or $pin.IsClosed -or $process.StartTime.ToUniversalTime().Ticks -ne $created.born -or
                !$Space.Contains(-1,$process)) { throw 'Outside worker binding' }
            $Pins[$role]=@{child=$process;handle=$pin;born=$created.born;id=$created.id}
        } catch { $Pins[$role]=@{error=Get-ForwardFault $_} }
    }
}

function Invoke-ProtectedSession($Session,[switch]$LicensedLiveAndFallbackReady) {
    $ErrorActionPreference='Stop'
    $s=$Session.space
    $id=$Session.id
    $folder=$Session.folder
    $original=$Session.target
    if (($Session.profile -ceq 'idle') -ne $s.IdleOnly -or !$LicensedLiveAndFallbackReady -or $Session.holder -ne $PID -or $Session.consumed -or $s.Stopped -or
        $Session.claim -cne (Read-Record "$root/outstanding.json") -or
        !$s.Bound($original,0,$s.Birth(0),$exe) -or [CampaignSpace]::SimulatorPresent()) { throw 'Protected session not ready' }
    $Session.consumed=$true
    $run="$root/runs/$id"
    $seconds=if ($Session.profile -eq 'pair') { 120 } else { 90 }
    $fallbackPlan=@{HostId=$original.Id;Started=$s.Birth(0);Path=$exe;Profile=$Session.profile}
    $fallback=New-ProtectionState $s $fallbackPlan $original $folder holder
    $fallback.run=$run
    $retained=@{}
    $controller=$observer=$null
    $failure=$null
    $secondary=@()
    $pins=@{}
    try {
        $argsText='-NoProfile -File "{0}\Invoke-Campaign.ps1" -Configuration "{1}" -HostId {2} -AllocatedAndSupervised -LicensedLiveAndFallbackReady' -f $PSScriptRoot,$Session.configuration,$original.Id
        if ($s.IdleOnly) { $argsText+=' -IdleOnly' }
        $controller=$s.Start(-1,(Get-Process -Id $PID).Path,$argsText,$folder,[long]::MaxValue)
        $fallbackPlan.Controller=$controller.Id
        $fallbackPlan.Created=$controller.StartTime.ToUniversalTime().Ticks
        $observation="$folder/observation"
        [void][IO.Directory]::CreateDirectory($observation)
        $arguments=@('-NoProfile','-File',('"{0}/Watch-Forwarding.ps1"' -f $PSScriptRoot),
            '-Directory',('"{0}"' -f $observation),'-Controller',$controller.Id,'-Born',$controller.StartTime.ToUniversalTime().Ticks,
            '-HostId',$original.Id,'-HostStart',$s.Birth(0),'-Campaign',$id,'-SpaceKey',$Session.key,'-Holder',$PID,'-Seconds',$seconds)
        $observer=Start-Process -FilePath (Get-Process -Id $PID).Path -WindowStyle Hidden -PassThru -ArgumentList $arguments -RedirectStandardError "$folder/witness.err"
        if ($s.IdleOnly) {
            $infra=@{controller=$controller;witness=$observer;original=$original}
            $retained=@{}
            foreach ($part in $infra.Keys) {
                $child=$infra[$part]
                $retained[$part]=@{id=$child.Id;born=$child.StartTime.ToUniversalTime().Ticks;child=$child;handle=$child.SafeHandle}
            }
        }
        $end=(Get-Tick)+12*$frequency
        while (!(Test-Path "$observation/witness.ready")) {
            if ($controller.HasExited -or $observer.HasExited -or (Get-Tick) -ge $end) { throw 'Witness not ready' }
            Start-Sleep -Milliseconds 40
        }
        # Publish the same preparation cutoff the outside holder enforces.
        $until=(Get-Tick)+15*$frequency
        $owner=@{prepareUntil=$until;key=$Session.key;claim=$Session.claim;campaign=$id;controller=$controller.Id;created=$controller.StartTime.ToUniversalTime().Ticks
            hostId=$original.Id;started=$s.Birth(0);witness=$observer.Id;witnessBorn=$observer.StartTime.ToUniversalTime().Ticks}
        Write-Record "$folder/ready.json" (ConvertTo-Wire $owner)
        $armed=$false
        while (!$controller.HasExited) {
            if (!$armed -and (Test-Path "$run/guards/plan.json")) {
                $binding=Read-Record "$run/guards/plan.json"|ConvertFrom-Json
                $until=[long]$binding.Origin+$seconds*$frequency
                $armed=$true
            }
            if (!$s.Stopped -and ($observer.HasExited -or (Get-Tick) -ge $until)) { throw 'Observation or execution deadline' }
            if ($s.Stopped) { break }
            if ($armed -and $pins.Count -lt 2) { Update-WorkerPins $pins $run $s }
            Start-Sleep -Milliseconds 80
        }
        if (!$s.Stopped) { throw 'Controller retired without stop' }
    } catch { $failure=$_.Exception.Message; [void]$s.Stop($true) }

    # Holder stays outside the job. Independent local fallback if workers
    # never start, both disappear, or controller fails during preparation.
    if (!$s.StopTick) { [void]$s.Stop($true) }
    $end=$s.StopTick+36*$frequency
    $limit=$s.StopTick+6*$frequency
    $escalated=$false
    while ((Get-Tick) -lt $end -and ($s.Counts(-1)[1] -or ($observer -and !$observer.HasExited))) {
        $pending=!$s.Drained() -or $s.Counts(0)[1] -or $s.Counts(1)[1] -or $s.Counts(2)[1]
        if ($pending -and (Get-Tick) -ge $limit) {
            $escalated=$true
            Write-Warning 'Unresolved process safety at recovery deadline. Retain reservation.'
            break
        }
        if ($pending -and $fallback) {
            $active=$false
            foreach ($role in 'primary','reserve') {
                try {
                    $entry=(Read-Record "$run/guards/$role.ready").Split(' ')
                    $worker=Get-Process -Id $entry[0] -ErrorAction Stop
                    if ($worker.StartTime.ToUniversalTime().Ticks -eq $entry[4] -and $s.Contains(-1,$worker)) { $active=$true }
                } catch { continue }
            }
            if (!$active) {
                try {
                    if (Test-Path "$run/guards/plan.json") {
                        $fallbackPlan.Origin=(Read-Record "$run/guards/plan.json"|ConvertFrom-Json).Origin
                        $fallback.folder="$run/guards"
                    }
                    [void](Invoke-ProtectedClose $fallback 'no active guards')
                } catch { $secondary+=Get-ForwardFault $_ }
                $fallback=$null
            }
        }
        if ($pins.Count -lt 2) { Update-WorkerPins $pins $run $s }
        # Infrastructure collection can continue after all payload exits.
        # No further process action can begin outside the six-second bound.
        Start-Sleep -Milliseconds 80
    }
    $empty=!$escalated -and !$s.Uncertain -and $s.Drained() -and $original.HasExited -and !$s.Counts(-1)[1] -and !$s.Members(-1).Length -and
        $controller -and $controller.HasExited -and $observer -and $observer.HasExited -and
        ![Diagnostics.Process]::GetProcessesByName('SimHubWPF').Length -and ![CampaignSpace]::SimulatorPresent()
    $report=@{campaign=$id;stop=$s.StopTick;drained=$s.Drained();empty=[bool]$empty;forced=$s.Forced;error=$failure
        witnessExit=if ($observer -and $observer.HasExited) { $observer.ExitCode }
        controllerExit=if ($controller -and $controller.HasExited) { $controller.ExitCode }
        utc=[datetime]::UtcNow.Ticks;class='E';claim='retained';restoration='pending'}
    $report.exits=@{}
    if ($s.IdleOnly) { $pins+=$retained }
    foreach ($role in @('primary','reserve')+@($retained.Keys | Where-Object { $_ })) {
        $bound=$pins[$role]
        $exit=@{id=$bound.id;born=$bound.born;error=$bound.error;observed=Get-Tick}
        $report.exits[$role]=$exit
        if (!$bound.child) { continue }
        try {
            if (![object]::ReferenceEquals($bound.handle,$bound.child.SafeHandle) -or
                $bound.handle.IsClosed -or $bound.handle.IsInvalid) { throw 'Outside handle lost' }
            if ($s.IdleOnly -and $empty -and $role -ne 'original') {
                $exit.signalled=Wait-IdleInfrastructureSignal $bound.child $end
                $exit.observed=Get-Tick
            } else {
                $exit.signalled=$bound.child.WaitForExit(0)
            }
            if ($exit.signalled) {
                $exit.exitUtc=Get-ForwardExit $bound.child $bound.born
                $exit.code=$bound.child.ExitCode
            }
        } catch { $exit.error=Get-ForwardFault $_ }
    }
    if ($empty) {
        try {
            $report.workers=@{}
            foreach ($role in 'primary','reserve') {
                $exit=$report.exits[$role]
                if (!$exit.signalled -or !$exit.exitUtc -or $exit.error) { throw 'Outside worker exit unverified' }
                $wire=Read-Record "$run/guards/$role.lifecycle"
                $v=$wire|ConvertFrom-Json
                if (!$v.confirmed -or !$v.drained -or $v.worker -cne $role -or $v.stop -ne $s.StopTick -or
                    !(Test-WorkerRetirement $v $s $role) -or
                    $v.campaign -ne $id -or $v.checked -ge $v.deadline -or (Read-Record "$run/guards/$role.result") -notmatch 'exit=True') {
                    throw 'Incomplete protection'
                }
                $report.workers[$role]=Get-Digest $wire
            }
            if ($s.IdleOnly) {
                foreach ($part in 'controller','witness','original') {
                    $proof=$report.exits[$part]
                    if (!$proof.signalled -or !$proof.exitUtc -or $proof.error) { throw 'Outside retirement unverified' }
                }
                Confirm-IdleWitness $id $report
            }
            $report.class=if ($s.Forced) { 'C' } elseif ($failure -or $s.Failed -or $controller.ExitCode -ne 2 -or $observer.ExitCode) { 'B' } else { 'A' }
        } catch { $secondary+=Get-ForwardFault $_ }
    }
    if ($report.class -ne 'E') {
        try {
            $report.changes=Save-ProtectionInventory $id $folder
        } catch {
            $secondary+=Get-ForwardFault $_
            $report.class='E'
        }
    }
    $report.secondary=$secondary
    if (!$report.error -and $secondary.Count) { $report.error=$secondary[0].message }
    Write-Record "$folder/terminal.json" (ConvertTo-Wire $report)
    $report
    if ($report.class -eq 'E') { throw 'Unresolved safety. Retain reservation and claim. Owner attention required.' }
}

# Automatic, non-destructive reconciliation. Never overwrite an installation
# difference merely because it appeared during a protected session.
function Save-ProtectionInventory($Id,$Folder) {
    $baseline=Read-Record "$root/$Id.preflight.json"|ConvertFrom-Json
    $manifest="$($baseline.folder)/protected.csv"
    if ((Get-FileHash $manifest).Hash -cne $baseline.manifest -or
        (Get-FileHash "$($baseline.folder)/Snapshot/manifest.csv").Hash -cne $baseline.snapshot) { throw 'Protection metadata changed' }
    $pins=@{}
    foreach ($item in Import-Csv -LiteralPath $manifest) { $pins.Add($item.Relative,$item.SHA256) }
    if (!$pins.ContainsKey('LaunchPlugin.dll')) { throw 'Production pin missing' }
    $files=@(Get-Item -LiteralPath "$install/LaunchPlugin.dll")
    foreach ($tree in 'Logs','PluginsData','DashTemplates') {
        $files+=@(Get-ChildItem -LiteralPath "$install/$tree" -Recurse -File -Force)
    }
    $changes=@(
        foreach ($file in $files) {
            Assert-Local $file.FullName
            $relative=[IO.Path]::GetRelativePath($install,$file.FullName)
            $hash=(Get-FileHash -LiteralPath $file.FullName).Hash
            if ($pins[$relative] -cne $hash) {
                [pscustomobject]@{relative=$relative;before=$pins[$relative];after=$hash}
            }
            $pins.Remove($relative)
        }
        foreach ($missing in $pins.Keys) { [pscustomobject]@{relative=$missing;before=$pins[$missing];after=$null} }
    )
    $changes|Export-Csv -LiteralPath "$Folder/installation-changes.csv" -NoTypeInformation -NoClobber
    $changes.Count
}
