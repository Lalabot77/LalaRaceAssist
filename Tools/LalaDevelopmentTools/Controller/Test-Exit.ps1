#requires -Version 7.4
# Only disposable Windows processes. No installed image, dispatch or close authority.
$ErrorActionPreference='Stop'
. "$PSScriptRoot/../Forwarding.ps1"
Initialize-WindowsExchange
$folder=Join-Path ([IO.Path]::GetTempPath()) ('Lala-IB5B2-exit-'+[guid]::NewGuid())
[void][IO.Directory]::CreateDirectory($folder)
"Private exit evidence $folder"
$name='Exit'+[guid]::NewGuid().ToString('N').Substring(0,12)
$path="$folder\$name.exe"
$cc=& "$([Environment]::GetFolderPath('ProgramFilesX86'))\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -find 'MSBuild\**\Roslyn\csc.exe'|Select-Object -First 1
[IO.File]::WriteAllText("$folder/Wait.cs",@'
class Child {
    static void Main(string[] args) {
        var until=System.Diagnostics.Stopwatch.StartNew();
        while (!System.IO.File.Exists(args[0]) && until.ElapsedMilliseconds<6000)
            System.Threading.Thread.Sleep(2);
    }
}
'@)
& $cc /nologo /target:winexe /langversion:7.3 "/out:$path" "$folder/Wait.cs"
if ($LASTEXITCODE) { throw 'Exit fixture compilation' }
function Start-ExitDouble($Marker) {
    Start-Process -FilePath $path -WindowStyle Hidden -PassThru -ArgumentList ('"{0}"' -f $Marker)
}
function Complete-ExitDouble($Process,$Marker) {
    [IO.File]::WriteAllText($Marker,'finish')
    if (!$Process.WaitForExit(2000) -or $Process.ExitCode) { throw 'Natural exit not established' }
}
function Check-Exit($Watch,$Extra,$Expected) {
    $tick=[Diagnostics.Stopwatch]::GetTimestamp()
    $decision=Update-ForwardGuard $Watch $plan $Extra FirstRun $tick $tick $null
    if ($decision -cne $Expected -or [bool]$Watch.slot.retired -ne ($Expected -ceq 'exited')) {
        throw "$case expected $Expected saw $decision"
    }
}
$hz=[Diagnostics.Stopwatch]::Frequency
$plan=@{Path=$path;HostId=$PID;Profile='single'}
$inspect=(Get-Command Get-ProcessMismatch).ScriptBlock.ToString()
foreach ($case in 'Before','During','After','Empty','NoSignal','NoPin','WrongPin','Unverified','Replacement','Multiple','Changed','Reused','Early','Equal','Beyond','Running') {
    $marker="$folder/$case.done"
    $p=$null
    $others=@()
    $watch=$null
    try {
        # Instrument this test process only on either side of the image call.
        $body=$inspect
        $pause='Complete-ExitDouble $Watch.slot.process $marker'
        if ($case -eq 'During') { $body=$body.Replace('$Watch.image=''query''','$Watch.image=''query''; '+$pause) }
        if ($case -eq 'After') { $body=$body.Replace('$Watch.image=''matched''','$Watch.image=''matched''; '+$pause) }
        if ($case -eq 'NoSignal') {
            $body=$body.Replace('$Watch.image=''query''','$Watch.image=''query''; throw [InvalidOperationException]::new("injected live image error")')
        }
        Set-Item Function:Get-ProcessMismatch ([scriptblock]::Create($body))
        $dispatch=[Diagnostics.Stopwatch]::GetTimestamp()
        $utc=[datetime]::UtcNow.Ticks
        $p=Start-ExitDouble $marker
        $pin=$p.SafeHandle
        $born=$p.StartTime.ToUniversalTime().Ticks
        $q=Get-Process -Name $name
        if ($q.Id -ne $p.Id -or $p.HasExited -or $q.StartTime.ToUniversalTime().Ticks -ne $born) { throw 'Initial census' }
        $dir="$folder/$case"
        [void][IO.Directory]::CreateDirectory($dir)
        foreach ($file in 'request','start-intent','wire') { [IO.File]::WriteAllText("$dir/$file.json",$file) }
        # Only seed the matched state here. Short and Late verify the real
        # startup, CIM, digest, immutable context and dual-worker paths.
        $slot=@{process=$p;pin=$pin;id=$p.Id;born=$born;ordinal=1;since=$dispatch;firstUtc=$utc
            verified=[Diagnostics.Stopwatch]::GetTimestamp();proof='matched';dispatch=$dispatch;utc=$utc
            context=@{slot=$dir;request='request';intent='start-intent';permission=@{requestId=$case}}
            path="$dir/wire.json";receipt='wire';wire='wire'}
        $watch=@{slot=$slot;session=$p.SessionId;hz=$hz;run=$folder;worker='primary'
            journal=[Collections.Generic.List[object]]::new(3)}
        $expected='exited'
        $extra=@($q)
        if ($case -notin 'During','After','NoSignal','Running') { Complete-ExitDouble $p $marker }
        switch ($case) {
            Empty { $extra=@() }
            NoSignal { $expected='identity-unavailable' }
            NoPin { $slot.pin=$null; $expected='identity-unavailable' }
            WrongPin { $slot.pin=[Diagnostics.Process]::GetCurrentProcess().SafeHandle; $expected='identity-unavailable' }
            Unverified { $slot.verified=$null; $expected='identity-unavailable' }
            Changed { [IO.File]::WriteAllText($slot.path,'different'); $expected='changed-receipt' }
            Reused { $slot.born++; $expected='replacement' }
            { $_ -in 'Early','Equal','Beyond' } {
                # Place the existing deadline around the real exit FILETIME.
                $delta=@{Early=-1;Equal=0;Beyond=1}[$case]
                $slot.utc=$p.ExitTime.ToUniversalTime().Ticks-20000000L-$delta
                if ($delta -ge 0) { $expected='late-or-unknown-exit' }
            }
            Running {
                Check-Exit $watch @() lost-child
                if ($watch.signal -ne 'running') { throw 'Missing PID substituted for exit' }
                $expected='verified'
            }
            { $_ -in 'Replacement','Multiple' } {
                $others+=Start-ExitDouble "$marker.other"
                $expected='replacement'
                if ($case -eq 'Multiple') {
                    $others+=Start-ExitDouble "$marker.other"
                    $expected='multiple'
                }
            }
        }
        Check-Exit $watch $extra $expected
        if ($case -eq 'Running') {
            Complete-ExitDouble $p $marker
            Check-Exit $watch @() exited
        }
        if ($case -in 'Before','During','NoSignal') {
            $e=$watch.journal[0]
            if ($e.imageError.type -ne 'System.InvalidOperationException' -or !$e.imageError.stack -or
                !$e.imageError.message -or $e.worker -ne 'primary' -or $e.request -ne $case -or
                $e.child -ne $p.Id -or $e.born -ne $born -or $e.deadline -ne $dispatch+2*$hz -or
                $e.image -ne 'failed' -or $e.decision -ne $expected) { throw 'Image fault missing' }
        }
        if ($case -eq 'NoSignal' -and ($p.HasExited -or $watch.signal -ne 'running')) { throw 'Live process accepted' }
        if ($case -in 'Replacement','Multiple' -and $watch.fresh -ne "host=False extra=$($others.Count)") {
            throw 'Fresh survivor census missing'
        }
        if ($case -eq 'After' -and $watch.image -ne 'matched') { throw 'Post-image checkpoint missed' }
        if ($slot.retired) {
            if ($watch.fresh -ne 'host=False extra=0' -or $watch.signal -ne 'signalled' -or
                $slot.exit -ne $p.ExitTime.ToUniversalTime().Ticks) { throw 'Incomplete retirement' }
            if ((Update-ForwardGuard $watch $plan @($q) FirstRun 0 0 $null) -ne 'retired') { throw 'Reappeared' }
        }
        if ($others.Where({$_.HasExited}).Count) { throw 'Bystander exited' }
        "PASS $case $expected"
    } finally {
        if ($watch) { ConvertTo-Json -InputObject $watch.journal -Depth 6 | Set-Content "$folder/$case.json" }
        if ($p -and !$p.HasExited) { Complete-ExitDouble $p $marker }
        foreach ($other in $others) { Complete-ExitDouble $other "$marker.other" }
    }
}

# Refuse absent, contradictory or borrowed independent terminal proof.
$s=[pscustomobject]@{}
$s|Add-Member ScriptMethod Counts { param($n) @([int]($n -lt 2),0) }
$s|Add-Member ScriptMethod Id { param($n) if ($n -lt 2) { $n+1 } else { 0 } }
$s|Add-Member ScriptMethod Birth { param($n) if ($n -lt 2) { $n+55 } else { 0 } }
$v=@{worker='primary';exits=@{'0'=@{signal=$true;born=55;id=1;active=0};'1'=@{signal=$true;born=56;id=2;active=0}}}
if (!(Test-WorkerRetirement $v $s primary) -or (Test-WorkerRetirement $v $s reserve)) { throw 'Peer proof substituted' }
foreach ($field in 'signal','born','id','active') {
    $old=$v.exits.'1'[$field]
    $v.exits.'1'[$field]=if ($field -eq 'signal') { $false } else { $old+1 }
    if (Test-WorkerRetirement $v $s primary) { throw "Accepted contradictory $field" }
    $v.exits.'1'[$field]=$old
}
$v.exits.Remove('1')
if (Test-WorkerRetirement $v $s primary) { throw 'Missing retirement accepted' }
'PASS per-worker retirement proof, creation binding, branch counts and missing signal'

# A job member can be visible before the publisher stores PID and birth.
# Interleave those stores with the reader without changing any guard clock.
# Use this fixture process only for a read-only pin. No action methods exist.
. "$PSScriptRoot/Lifecycle.ps1"
function Get-CensusFixture($Schedule) {
    $p=[Diagnostics.Process]::GetCurrentProcess()
    $s=[pscustomobject]@{mode=$Schedule;member=$p.Id;born=$p.StartTime.ToUniversalTime().Ticks;reads=0;checks=0}
    $s|Add-Member ScriptMethod Counts { param($n)
        if ($n -eq 1) { if ($this.mode -eq 'Tree') { return @(2,1) }; return @(1,1) }
        @(0,0)
    }
    $s|Add-Member ScriptMethod Members { param($n) $this.member }
    $s|Add-Member ScriptMethod Id { param($n)
        $this.reads++
        if ($this.mode -in 'Pending','NoId' -or ($this.mode -in 'Crossed','Foreign' -and $this.reads -eq 1)) { return 0 }
        if ($this.mode -in 'Foreign','Different') { return $this.member+1 }
        $this.member
    }
    $s|Add-Member ScriptMethod Birth { param($n)
        if ($this.mode -in 'Pending','PidOnly') { return 0 }
        if ($this.mode -eq 'WrongBirth') { return $this.born+1 }
        $this.born
    }
    $s|Add-Member ScriptMethod Bound { param($process,$branch,$birth,$path)
        $this.checks++
        $branch -eq 1 -and $process.Id -eq $this.member -and $birth -eq $this.born -and $process.Path -eq $path
    }
    $state=@{space=$s;plan=@{Profile='single';Path=$p.Path};totals=@{};pins=@{}}
    Update-ProtectionCensus $state
    $state
}
foreach ($schedule in 'Current','Crossed','PidOnly','Pending','Different','Foreign','NoId','WrongBirth','Tree') {
    $v=Get-CensusFixture $schedule
    $expected=switch ($schedule) {
        { $_ -in 'Different','Foreign','NoId' } { 'additional member 1' }
        { $_ -in 'PidOnly','WrongBirth' } { 'invalid member 1' }
        Tree { 'unexpected descendant or slot 1' }
    }
    if ($v.fault -cne $expected) { throw "Unexpected $schedule result $($v.fault)" }
    if ($schedule -in 'Current','Crossed') {
        if ($v.pins[1].Id -ne $PID -or $v.space.checks -ne 1) { throw "Unbound $schedule" }
    } elseif ($schedule -ne 'Tree' -and $v.pins.Count) { throw "Premature $schedule pin" }
}
'PASS job publication interleavings, pending state, contradictory member, PID and birth, extra descendant'
