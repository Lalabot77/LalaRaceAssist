#requires -Version 7.4
# All images and storage are unique disposable doubles. No installed application.
param([string[]]$Cases=@('Session','Joined','Control','Delayed','Short','Pair','Window','Blocked','Late','Controller','Pending','Peer','Witness','Tree','Denied','Wrong','Unrelated','Race','Expired','Identity','Simulator','Replacement','BlockedHost'),
    [string]$Child)
$ErrorActionPreference='Stop'
. "$PSScriptRoot/Campaign.ps1"
. "$PSScriptRoot/Lifecycle.ps1"

if ($Child) {
    try {
        $f=Get-Content -LiteralPath "$Child/case.json" -Raw|ConvertFrom-Json
        if ($f.case -eq 'Joined') {
            $cutoff=(Get-Tick)+10*$frequency
            while (![IO.File]::Exists("$Child/trace/witness.ready")) {
                if ((Get-Tick) -ge $cutoff) { throw 'Joined observer failed' }
                Start-Sleep -Milliseconds 40
            }
            $ready=(Read-Record "$Child/trace/witness.ready").Split(' ')
            $f.witness=[int]$ready[0]
            $f.witnessBorn=[long]$ready[1]
        }
        $root=$install=$Child
        $exe="$Child\$($f.name).exe"
        $s=[CampaignSpace]::new($f.key,$false,$true)
        if (!$s.Contains(-1,[Diagnostics.Process]::GetCurrentProcess()) -or $s.Id(0) -ne $f.original -or
            $f.name -cnotmatch '^Life[a-f0-9]{12}$') { throw 'Fixture binding' }
        . "$Child/Forwarding.ps1"
        $profile=if ($f.case -eq 'Pair') { 'pair' } else { 'single' }
        $plan=Read-Campaign (Get-Content -Raw "$PSScriptRoot/$profile.json")
        $plan.campaignId=$f.key
        $c=New-Run $plan $f.original
        $c.space=$s
        $owner=@{controller=$PID;hostId=$f.original;campaign=$f.key;key=$f.key;witness=$f.witness;witnessBorn=$f.witnessBorn}
        Write-Record "$($c.run)/ownership.json" (ConvertTo-Wire $owner)
        $dir="$($c.run)/guards"
        $children=& "$Child/PairGuard.ps1" -HostId $f.original -ControllerProfile $profile -Evidence $dir
        $c.guard=Read-Record "$dir/plan.json"|ConvertFrom-Json
        $c.offer=@{hostId=$f.original;hostStart=[long]$c.guard.Started;offer='a'*32;instance='b'*32}
        $c.recording=@{digest='C'*64}
        foreach ($ordinal in 1..$plan.recordings.Count) {
            if ($ordinal -eq 2) {
                $between=(Get-Tick)+15*$frequency
                while ((Get-Tick) -lt $between) { Update-Pulse $c; Start-Sleep -Milliseconds 80 }
                Update-Pulse $c
                & "$Child/PairGuard.ps1" -Evidence $dir -AllowSecond|Out-Null
                $c.secondGate=[long](Read-Record "$dir/second.tick")
                $c.first=$c.Clone()
                $c.ordinal=2
                $c.offer.offer='d'*32
                $c.id=[guid]::NewGuid().ToString()
                $c.slot="$($c.run)/02-$($c.id)"
                [void][IO.Directory]::CreateDirectory($c.slot)
            }
            $c.permission=New-Permission $c
            $request=ConvertTo-Wire $c.permission
            $intent=ConvertTo-Wire ([ordered]@{binding=$c.permission;digest=Get-Digest $request;tick=Get-Tick})
            Write-Record "$($c.slot)/request.json" $request
            Write-Record "$($c.slot)/start-intent.json" $intent
            if ($f.case -eq 'BlockedHost') {
                # This fixture needs sustained forwarding through the ceiling.
                # Require a real clear census from each worker after intent.
                # Wait only in the fixture controller, before the one dispatch.
                $cutoff=[math]::Min([long]$c.permission.entryUntil,(Get-Tick)+$frequency)
                Write-Record "$dir/check-intent" "$($c.id)"
                foreach ($role in 'primary','reserve') {
                    while (![IO.File]::Exists("$dir/$role.clear")) {
                        if ($s.Stopped -or (Get-Tick) -ge $cutoff) { throw "No clear precondition $role" }
                        Start-Sleep -Milliseconds 5
                    }
                    if ((Read-Record "$dir/$role.clear") -cne $c.id) { throw 'Wrong fixture precondition' }
                }
                if ((Get-Tick) -ge $cutoff) { throw 'Late fixture precondition' }
            }
            if ($f.case -eq 'Expired') {
                try { $s.Begin((Get-Tick)); throw 'Accepted expired execution' }
                catch { if ($_.Exception.Message -notmatch 'Dispatch closed') { throw } }
                [void]$s.Stop($true)
                foreach ($worker in $children) { if (!$worker.WaitForExit(8000)) { throw 'Expiry hold' } }
                exit 0
            }
            $s.Begin($c.permission.entryUntil)
            $dispatch=@{tick=Get-Tick;utc=[datetime]::UtcNow.Ticks}
            if ($f.case -eq 'Wrong') { $p=$s.Start(1,$exe,'wrong',$root,$c.permission.entryUntil) }
            else { $p=Start-ReplayLauncher $c }
            if ($f.case -eq 'Pending') { [Environment]::Exit(37) }
            if ($f.case -eq 'Race') {
                [void]$s.Stop($true)
                Start-Sleep -Milliseconds 700
                if (Test-Path "$dir/*.result") { throw 'Retired inside dispatch' }
            }
            $receipt=New-ForwardReceipt $c.guard $c.permission (Get-ForwardDigest $intent) $dispatch $p.Id $p.StartTime.ToUniversalTime().Ticks $p.SessionId
            Write-Record "$dir/launch-$ordinal.json" $receipt
            $s.End()
            if ($ordinal -eq 1) { Write-Record "$Child/launched" "$($p.Id)" }
            if ($f.case -in 'Short','Pair') {
                foreach ($mode in 'Replay','Live') {
                    Update-Pulse $c
                    Start-Sleep -Milliseconds 960
                    [IO.File]::AppendAllText("$Child/SimHub.txt","[$([datetime]::Now.ToString('yyyy-MM-dd HH:mm:ss,fff'))] INFO - Replay mode : $mode"+[Environment]::NewLine)
                }
            }
        }
        if ($f.case -in 'Controller','Peer') {
            Start-Sleep -Milliseconds 920
            if ($f.case -eq 'Controller') { [Environment]::Exit(37) }
            Write-Record "$dir/depart" 'peer'
        }
        $limit=(Get-Tick)+14*$frequency
        while (!$children[0].HasExited -or !$children[1].HasExited) {
            if ((Get-Tick) -ge $limit) { throw 'Worker did not finish' }
            Update-Pulse $c
            Start-Sleep -Milliseconds 80
        }
        if (!$s.Drained()) { throw 'Gate not drained' }
        try { $s.Begin([long]::MaxValue); throw 'Reopened gate' }
        catch { if ($_.Exception.Message -notmatch 'Dispatch closed') { throw } }
        exit 0
    } catch { [IO.File]::WriteAllText("$Child/error.txt","$_ $($_.ScriptStackTrace)"); exit 1 }
}

$base=Join-Path ([IO.Path]::GetTempPath()) ("Lala-IB5A-"+[guid]::NewGuid())
[void][IO.Directory]::CreateDirectory($base)
"Private fixtures $base"
$compiler=& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -find 'MSBuild\**\Roslyn\csc.exe'|Select-Object -First 1
& $compiler /nologo /target:winexe /langversion:7.3 "/out:$base/Life.exe" "$PSScriptRoot/LifecycleFixture.cs.txt"
if ($LASTEXITCODE) { throw 'Fixture compilation' }
$errors=0
foreach ($case in $Cases) {
    $key=[guid]::NewGuid().ToString()
    $folder="$base\$case"
    [void][IO.Directory]::CreateDirectory("$folder/PluginsData")
    $name='Life'+[guid]::NewGuid().ToString('N').Substring(0,12)
    $path="$folder\$name.exe"
    Copy-Item -LiteralPath "$base/Life.exe" -Destination $path
    $mode=@{Control='delayed';Short='short';Pair='short';Delayed='delayed';Blocked='blocked';Late='late';Tree='tree';Window='normal'}[$case]
    if (!$mode) { $mode='none' }
    foreach ($role in 'host','child','descendant') {
        $value=if ($role -eq 'host' -and $case -eq 'Control') { 'early' } elseif ($role -eq 'host') { 'normal' } else { $mode }
        if ($role -eq 'host' -and $case -eq 'Pair') { $value='pair' }
        if ($role -eq 'host' -and $case -eq 'BlockedHost') { $value='blocked' }
        if ($role -eq 'descendant') { $value='none' }
        [IO.File]::WriteAllText("$folder/$role.mode",$value)
    }
    [IO.File]::WriteAllText("$folder/SimHub.txt",'')
    [IO.File]::WriteAllText("$folder/PluginsData/GlobalSimhubSettings.json",'{"CloseInTray":false}')
    Copy-Item -LiteralPath "$PSScriptRoot/../PairState.ps1" -Destination $folder
    [void][IO.Directory]::CreateDirectory("$folder/Controller")
    Copy-Item -LiteralPath "$PSScriptRoot/Lifecycle.ps1","$PSScriptRoot/CampaignSpace.cs.txt","$PSScriptRoot/WindowsExchange.cs.txt" -Destination "$folder/Controller"
    $worker=Get-Content -Raw "$PSScriptRoot/../PairGuard.ps1"
    $worker=$worker.Replace("Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'SimHub'",'$PSScriptRoot')
    $worker=$worker.Replace('Logs\SimHub.txt','SimHub.txt').Replace('SimHubWPF',$name)
    if ($case -eq 'BlockedHost') {
        $marker=@'
        if ($predicate -eq 'clear' -and $state.Phase -eq 'FirstStart' -and !$acknowledgedIntent -and
            [IO.File]::Exists("$Evidence/check-intent")) {
            $acknowledgedIntent=Read-ForwardFile "$Evidence/check-intent"
            [IO.File]::WriteAllText("$Evidence/$Worker.clear.tmp",$acknowledgedIntent)
            [IO.File]::Move("$Evidence/$Worker.clear.tmp","$Evidence/$Worker.clear")
        }
'@
        $anchor='        if ($stream.Position -eq $stream.Length) { Start-Sleep -Milliseconds 100 }'
        $worker=$worker.Replace($anchor,$marker+[Environment]::NewLine+$anchor)
    }
    if ($case -eq 'Peer') {
        $worker=$worker.Replace('        $target.Refresh()', '        if ($Worker -eq "reserve" -and [IO.File]::Exists("$Evidence/depart")) { [Environment]::Exit(37) }'+[Environment]::NewLine+'        $target.Refresh()')
    }
    if ($case -eq 'Simulator') {
        $native=Get-Content -Raw "$folder/Controller/CampaignSpace.cs.txt"
        $native=$native.Replace('if (SimulatorPresent()) {','if (branch==1) {')
        [IO.File]::WriteAllText("$folder/Controller/CampaignSpace.cs.txt",$native)
    }
    if ($case -eq 'Denied') {
        $native=Get-Content -Raw "$folder/Controller/CampaignSpace.cs.txt"
        $native=$native.Replace('!TerminateProcess(p.SafeHandle,0xE005A)','p.Id>0')
        [IO.File]::WriteAllText("$folder/Controller/CampaignSpace.cs.txt",$native)
    }
    if ($worker -match 'SimHubWPF|GetFolderPath') { throw 'Installation adapter' }
    [IO.File]::WriteAllText("$folder/PairGuard.ps1",$worker)
    $lib=Get-Content -Raw "$PSScriptRoot/../Forwarding.ps1"
    [IO.File]::WriteAllText("$folder/Forwarding.ps1",$lib.Replace($forwardImage,(Get-FileHash $path).Hash))
    if ($case -eq 'Session') {
        . "$PSScriptRoot/Test-Session.ps1"
        Test-SessionBoundary $folder $name $key
        continue
    }
    $s=[CampaignSpace]::new($key,$true,$false)
    $other=$null
    try {
        $original=$s.Start(0,$path,'',$folder,[long]::MaxValue)
        if ($case -eq 'Identity') {
            [void]$s.Stop($true)
            Start-Sleep -Milliseconds 3100
            $born=$s.Birth(0)
            if ($s.Request($original,0,($born+1),$path,$true) -ne 'identity lost' -or
                $s.Request($original,0,$born,"$path.wrong",$true) -ne 'identity lost' -or
                $s.Request($original,1,$born,$path,$true) -ne 'identity lost' -or $original.HasExited) {
                throw 'Identity mismatch permitted'
            }
            Start-Sleep -Milliseconds 3000
            if ($s.Request($original,0,$born,$path,$true) -ne 'expired' -or $original.HasExited -or $s.Forced) { throw 'Expiry not enforced' }
            'PASS simulated PID reuse, wrong path, wrong role and real six-second authority expiry refused'
            continue
        }
        if ($case -eq 'Control') {
            # A non-protected counterfactual fixture only. Its timer markers do
            # not represent playback. Original exits while launcher survives.
            $survivor=Start-Process -FilePath $path -ArgumentList (Get-ForwardArguments 1) -WindowStyle Hidden -PassThru
            if (!$original.WaitForExit(4000) -or $survivor.HasExited -or !$survivor.WaitForExit(48000)) { throw 'Control lifetime' }
            $lines=Get-Content "$folder/child.events"
            if (($lines|ForEach-Object { $_.Split(' ')[0] }) -join ',' -cne 'birth,window,Replay,Live,exit') { throw 'Control order' }
            "PASS synthetic control $lines"
            continue
        }
        $witness=Get-Process -Id $PID
        if ($case -eq 'Witness') {
            $witness=Start-Process -FilePath $witness.Path -ArgumentList '-NoProfile','-Command',('"$time=[datetime]::UtcNow.AddSeconds(12);while(!(Test-Path ''{0}/launched'') -and [datetime]::UtcNow -lt $time){{Start-Sleep -Milliseconds 50}}"' -f $folder) -WindowStyle Hidden -PassThru
        }
        $binding=@{key=$key;name=$name;original=$original.Id;case=$case;witness=$witness.Id;witnessBorn=$witness.StartTime.ToUniversalTime().Ticks}
        Write-Record "$folder/case.json" (ConvertTo-Wire $binding)
        $controller=$s.Start(-1,(Get-Process -Id $PID).Path,('-NoProfile -File "{0}" -Child "{1}"' -f $PSCommandPath,$folder),$folder,[long]::MaxValue)
        if ($case -eq 'Joined') {
            [void][IO.Directory]::CreateDirectory("$folder/trace")
            $a=@('-NoProfile','-File',('"{0}/Watch-Forwarding.ps1"' -f $PSScriptRoot),'-Fixture','-Directory',('"{0}/trace"' -f $folder),
                '-HostId',$original.Id,'-HostStart',$s.Birth(0),'-Campaign',$key,'-Controller',$controller.Id,
                '-Born',$controller.StartTime.ToUniversalTime().Ticks,'-Holder',$PID,'-SpaceKey',$key)
            $witness=Start-Process -FilePath (Get-Process -Id $PID).Path -ArgumentList $a -PassThru -WindowStyle Hidden -RedirectStandardError "$folder/witness.err"
        }
        $dir="$folder/runs/$key/guards"
        $limit=(Get-Tick)+$(if ($case -eq 'Pair') { 43 } else { 23 })*$frequency
        while ((Get-Tick) -lt $limit) {
            if (($case -eq 'Unrelated' -or ($case -eq 'Replacement' -and $original.HasExited)) -and !$other -and $s.Id(1)) {
                $other=Start-Process -FilePath $path -ArgumentList 'helper' -PassThru -WindowStyle Hidden
            }
            if ($controller.HasExited -and ($controller.ExitCode -ne 37 -or ((Test-Path "$dir/primary.result") -and (Test-Path "$dir/reserve.result")))) { break }
            Start-Sleep -Milliseconds 80
        }
        if (!$controller.HasExited -or $controller.ExitCode -notin 0,37) {
            throw "Controller failed $(Get-Content "$folder/error.txt","$dir/*.err" -ErrorAction SilentlyContinue)"
        }
        $expected=switch ($case) {
            Short { 'A' }
            Pair { 'A' }
            { $_ -in 'Window','Late','Expired' } { 'B' }
            { $_ -in 'Wrong','Denied','Unrelated','Tree','Simulator','Replacement' } { 'E' }
            default { 'C' }
        }
        if (($case -in 'Controller','Pending') -ne ($controller.ExitCode -eq 37)) { throw 'Unexpected controller exit' }
        $outcomes=@()
        $polls=@()
        foreach ($worker in 'primary','reserve') {
            if ($case -eq 'Peer' -and $worker -eq 'reserve') {
                if (Test-Path "$dir/reserve.lifecycle") { throw 'Lost peer returned a verdict' }
                continue
            }
            $v=Get-Content -Raw "$dir/$worker.lifecycle"|ConvertFrom-Json
            $outcomes+=$v
            $trace=Get-Content "$dir/$worker.polls"
            $polls+=$trace
            $stderr=Get-Content "$dir/$worker.err" -Raw
            $result=Read-Record "$dir/$worker.result"
            if ($v.worker -cne $worker -or $v.campaign -cne $key -or $v.stop -ne $s.StopTick -or
                $v.deadline -ne $v.stop+6*$frequency -or ($v.confirmed -and $v.checked -ge $v.deadline) -or
                ($v.reason -in 'controller silent','monitor error') -or
                $trace[-1] -notlike "end,*,$($v.reason),$($v.confirmed),False" -or
                !$result.EndsWith(" $($v.reason) exit=$($v.confirmed)") -or
                ($expected -ne 'E' -and $stderr) -or ($expected -eq 'E' -and
                    ($stderr -notmatch 'Unresolved process safety' -or $stderr -match 'access .*denied|IOException|being used'))) {
                throw "Incomplete guard evidence $worker $result $stderr"
            }
            if ($v.confirmed -and !(Test-WorkerRetirement $v $s $worker)) { throw "Missing $worker retirement proof" }
            if ($case -in 'Short','Pair') {
                $proof=Read-Record "$dir/$worker.forward.json" 32768|ConvertFrom-Json
                $total=if ($case -eq 'Pair') { 2 } else { 1 }
                if ($proof.events.Count -ne $total -or $proof.fault) { throw "Incomplete $worker exit journal" }
                foreach ($i in 1..$total) {
                    $event=$proof.events[$i-1]
                    if ($event.worker -cne $worker -or $event.campaign -cne $key -or $event.ordinal -ne $i -or
                        $event.signal -cne 'signalled' -or $event.decision -cne 'exited' -or $event.fresh -cne 'host=True extra=0' -or
                        $event.child -ne $s.Id($i) -or $event.born -ne $s.Birth($i) -or !$event.exit -or
                        $event.exit -ne $v.exits."$i".osExit) { throw "Incomplete $worker exit proof $i" }
                }
            }
            if ($v.class -ne $expected -or $v.confirmed -ne ($expected -ne 'E') -or !$v.drained) {
                throw "$worker $($v.class) expected $expected $($v.reason) $($v.failure)"
            }
        }
        # A class alone cannot prove that the intended fault occurred.
        $required=switch ($case) {
            { $_ -in 'Joined','Delayed','Late','Denied','Simulator','Replacement','BlockedHost' } { 'dispatch-ceiling' }
            { $_ -in 'Blocked','Window' } { 'unexpected-window' }
            Wrong { 'os-mismatch' }
            Unrelated { 'multiple' }
        }
        if ($required -and !($polls -match ",$required,")) { throw "Missing $required" }
        $cause=@{Controller='controller exited';Pending='controller exited';Peer='peer lost';Witness='witness lost'
            Expired='campaign stopped';Race='campaign stopped'}[$case]
        if ($cause -and $cause -notin $outcomes.reason) { throw "Missing $cause" }
        if (($case -eq 'Denied' -and 'termination refused' -notin $outcomes.actions.'1/True') -or
            ($case -eq 'Simulator' -and 'refused 1 simulator' -notin $outcomes.failure) -or
            ($case -eq 'Tree' -and 'additional member 1' -notin $outcomes.failure) -or
            ($case -in 'Replacement','Unrelated' -and 'unaccounted process or replacement' -notin $outcomes.failure)) {
            throw "Missing specific refusal $case"
        }
        if ($case -eq 'Pair' -and ($s.Counts(2)[0] -ne 1 -or $s.Counts(2)[1] -or $s.Id(1) -eq $s.Id(2))) { throw 'Second slot' }
        if ($case -eq 'Joined') {
            if (!$witness.WaitForExit(5000) -or $witness.ExitCode -or $s.Counts(-1)[1] -or
                (Get-Content "$folder/trace/process.jsonl" -Tail 1|ConvertFrom-Json).kind -ne 'End') { throw 'Independent witness not drained' }
        }
        if ($case -in 'Replacement','Unrelated' -and !$other) { throw 'No bystander' }
        if ($other -and ($other.HasExited -or $s.Contains(-1,$other))) { throw 'Unrelated process harmed' }
        if ($expected -ne 'E' -and ($s.Counts(1)[1] -or !$original.HasExited)) { throw 'Surviving target' }
        if ($case -in 'Denied','Wrong','Tree','Simulator' -and !$s.Counts(1)[1]) { throw 'Missing unresolved process' }
        if ($case -eq 'BlockedHost' -and ($original.ExitCode -ne 0xE005A -or
            !(Select-String -LiteralPath "$folder/host.events" -Pattern '^close ') -or
            'posted' -notin $outcomes.actions.'0/False' -or 'termination requested' -notin $outcomes.actions.'0/True')) {
            throw 'Blocked original missing post, close callback or escalation'
        }
        if ($case -eq 'Delayed' -and (Get-Content "$folder/child.events" -Raw) -match 'Replay|window') { throw 'Late activity' }
        if (!(Test-Path "$folder/outstanding.json")) { throw 'Claim lost' }
        "PASS $case $expected $($v.reason) elapsed=$([math]::Round(($v.checked-$v.stop)/$frequency,3))s"
    } catch { $errors++; "FAIL $case $_" }
    finally { $s.Dispose() }
}
if ($errors) { throw "$errors lifecycle cases failed" }
