#requires -Version 7.4
# Instrument only disposable copies. The actual guard decision, job, clock and
# child retirement remain in the Pending controller-loss case.
param([ValidateSet('Gone','Foreign','Unproven')][string]$Case='Gone')
$ErrorActionPreference='Stop'
$root=Join-Path ([IO.Path]::GetTempPath()) ('Lala-IB5B6-window-'+[guid]::NewGuid())
"Private window evidence $root"
$dir="$root/Controller"
[void][IO.Directory]::CreateDirectory($dir)
foreach ($file in 'PairGuard.ps1','PairState.ps1','Forwarding.ps1') { Copy-Item "$PSScriptRoot/../$file" $root }
foreach ($file in 'Campaign.ps1','WindowsExchange.cs.txt','single.json','Test-Lifecycle.ps1') { Copy-Item "$PSScriptRoot/$file" $dir }
function Edit-Copy($Name,$Before,$After) {
    $file="$dir/$Name"
    $body=if (Test-Path $file) { Get-Content $file -Raw } else { Get-Content "$PSScriptRoot/$Name" -Raw }
    if (!$body.Contains($Before)) { throw "Missing fixture insertion $Before" }
    [IO.File]::WriteAllText($file,$body.Replace($Before,$After))
}
# Keep the host process alive after its real HWND is destroyed.
Edit-Copy 'LifecycleFixture.cs.txt' 'mark("close");' @'
mark("close");
            if (role=="host") {
                File.WriteAllText(Path.Combine(folder,"closing"),"");
                long limit=Stopwatch.GetTimestamp()+2*Stopwatch.Frequency;
                while (!File.Exists(Path.Combine(folder,"sampled")) && Stopwatch.GetTimestamp()<limit) Thread.Sleep(1);
            }
'@
Edit-Copy 'LifecycleFixture.cs.txt' 'mark("exit");' @'
mark("exit");
        File.WriteAllText(Path.Combine(folder,"loop-ended"),"");
        Thread.Sleep(1250);
'@
# Reserve must actually post first. Primary still performs both owner checks.
Edit-Copy 'Lifecycle.ps1' '                    $result=$s.Request(' @'
                    if (!$force -and !$branch -and $role -eq 'primary') {
                        $wait=[Diagnostics.Stopwatch]::GetTimestamp()+2*$hz
                        while (![IO.File]::Exists((Join-Path (Split-Path $Life.plan.Path) 'closing'))) {
                            if ([Diagnostics.Stopwatch]::GetTimestamp() -ge $wait) { throw 'Missing peer close' }
                            Start-Sleep -Milliseconds 1
                        }
                    }
                    $result=$s.Request(
'@
# This runs between the original two native checks, under the real action mutex.
# Use a second disposable window for the contradictory native owner test.
Edit-Copy 'CampaignSpace.cs.txt' '            if (SimulatorPresent()) {' @'
            string folder=Path.GetDirectoryName(image);
            if (!force && branch==0 && File.Exists(Path.Combine(folder,"closing"))) {
                int before,after;
                uint tid=GetWindowThreadProcessId(window,out before);
                File.WriteAllText(Path.Combine(folder,"sampled"),"");
                long limit=Now+Stopwatch.Frequency;
                while (!File.Exists(Path.Combine(folder,"loop-ended")) && Now<limit) Thread.Sleep(1);
                string other=Path.Combine(folder,"other");
                if (File.Exists(other)) window=new IntPtr(long.Parse(File.ReadAllText(other)));
                uint next=GetWindowThreadProcessId(window,out after);
                int error=Marshal.GetLastWin32Error();
                File.WriteAllText(Path.Combine(folder,"sample.txt"),String.Join(",",
                    p.Id,tid,before,next,after,error,p.HasExited,Now-StopTick));
            }
            if (SimulatorPresent()) {
'@
if ($Case -eq 'Unproven') {
    # Simulate loss of the shared proof after delivery. Later OS exit cannot
    # make that unrecorded post a valid explanation for lost ownership.
    Edit-Copy 'CampaignSpace.cs.txt' 'state.Write(slot,window.ToInt64());' '/* withheld in this fixture */'
}
if ($Case -eq 'Foreign') {
    # Hidden helpers have no discoverable MainWindowHandle. Capture the
    # actual HWND in Shown and require the native owner to match its PID.
    Edit-Copy 'LifecycleFixture.cs.txt' 'form.Shown+=(s,e)=>mark("window");' @'
form.Shown+=(s,e)=>{ mark("window"); File.WriteAllText(Path.Combine(folder,"hwnd"),form.Handle.ToInt64().ToString()); };
'@
    Edit-Copy 'LifecycleFixture.cs.txt' 'var ms=timer.ElapsedMilliseconds;' 'var ms=timer.ElapsedMilliseconds; if(File.Exists(Path.Combine(folder,"retire"))) Application.ExitThread();'
    Edit-Copy 'Test-Lifecycle.ps1' '        $binding=@{key=' @'
        $helper="$base/helper"
        [void][IO.Directory]::CreateDirectory($helper)
        Copy-Item "$base/Life.exe" "$helper/Other.exe"
        [IO.File]::WriteAllText("$helper/host.mode","normal")
        $second=Start-Process "$helper/Other.exe" -WindowStyle Hidden -PassThru
        $cut=(Get-Tick)+4*$frequency
        while (!(Test-Path "$helper/hwnd")) {
            Start-Sleep -Milliseconds 10
            if ($second.HasExited -or (Get-Tick) -ge $cut) { throw 'Missing second window' }
        }
        Write-Record "$folder/other" (Read-Record "$helper/hwnd")
        Write-Record "$folder/other-id" "$($second.Id)"
        $binding=@{key=
'@
    Edit-Copy 'Test-Lifecycle.ps1' '        $expected=switch ($case) {' @'
        Write-Record "$helper/retire" 'retire'
        if (!$second.WaitForExit(4000) -or $second.ExitCode) { throw 'Helper retirement' }
        $expected=switch ($case) {
            Pending { 'E' }
'@
} elseif ($Case -eq 'Unproven') {
    Edit-Copy 'Test-Lifecycle.ps1' '        $expected=switch ($case) {' @'
        $expected=switch ($case) {
            Pending { 'E' }
'@
}
$pw=(Get-Process -Id $PID).Path
& $pw -NoProfile -NonInteractive -File "$dir/Test-Lifecycle.ps1" -Cases Pending *> "$root/run.txt"
$code=$LASTEXITCODE
$logs=Get-Content "$root/run.txt"
$base=$logs[0].Substring(17)
"Private fixtures $base"
$folder="$base/Pending"
if ($code) { throw "Pending exercise failed $($logs -match '^FAIL ')" }
$guards=Get-ChildItem "$folder/runs/*/guards" -Directory | Select-Object -First 1 -ExpandProperty FullName
$sample=(Get-Content "$folder/sample.txt" -Raw).Split(',')
if ($sample[0] -ne $sample[2] -or $sample[1] -eq '0' -or $sample[6] -ne 'False') { throw 'Initial owner not witnessed' }
$a=Get-Content "$guards/primary.lifecycle" -Raw|ConvertFrom-Json
$b=Get-Content "$guards/reserve.lifecycle" -Raw|ConvertFrom-Json
if ($a.checked -ge $a.deadline -or $b.checked -ge $b.deadline -or $a.stop -ne $b.stop -or
    $b.actions.'0/False' -ne 'posted' -or $a.reason -ne 'controller exited' -or $b.reason -ne 'controller exited' -or
    !$a.drained -or !$b.drained -or !$a.forced -or !$b.forced -or !(Test-Path "$folder/outstanding.json") -or
    (Test-Path "$guards/launch-1.json") -or @((Get-Content "$folder/host.events") -match '^close ').Count -ne 1) { throw 'Missing pending overlap' }
foreach ($slot in '0','1') {
    $x=$a.exits.$slot
    $y=$b.exits.$slot
    if (!$x.signal -or !$y.signal -or $x.active -or $y.active -or $x.id -ne $y.id -or $x.born -ne $y.born -or
        $x.osExit -le $x.born -or $x.osExit -ne $y.osExit) { throw 'Missing independent exit proof' }
}
if ($Case -eq 'Foreign') {
    if ($sample[3] -eq '0' -or $sample[4] -eq $sample[0] -or $sample[4] -ne (Get-Content "$folder/other-id") -or
        (Get-Content "$base/helper/host.events") -match '^close ') { throw 'Foreign owner not witnessed' }
} elseif ($sample[3] -ne '0' -or $sample[5] -ne '1400') { throw 'Window still present' }
"Observed $Case second thread $($sample[3]) error $($sample[5]) outcome $($a.class)/$($b.class) reason $($a.failure)"
$trace=Get-Content "$guards/primary.recovery.jsonl" | ForEach-Object { $_ | ConvertFrom-Json } |
    Where-Object { $_.branch -eq 0 -and $_.event -like 'window *check=*' } | Select-Object -First 1
if (!$trace -or $trace.event -notmatch ' prior=(\d+) current=(\d+) check=\S+ check=\S+' -or
    ($Case -eq 'Unproven' -and $Matches[1] -ne '0') -or
    ($Case -ne 'Unproven' -and ($Matches[1] -eq '0' -or $Matches[1] -ne $Matches[2]))) { throw 'Wrong prior post evidence' }
if ($Case -ne 'Gone') {
    if ($a.class -ne 'E' -or $b.class -ne 'E' -or $a.failure -ne 'refused 0 window changed' -or
        $a.confirmed -or $b.confirmed -or !($logs -match '^PASS Pending E controller exited')) {
        throw 'Contradiction did not retain E'
    }
} elseif ($code -or $a.class -ne 'C' -or $b.class -ne 'C' -or !$a.confirmed -or !$b.confirmed -or
    $a.actions.'0/False' -ne 'close pending' -or !($logs -match '^PASS Pending C controller exited')) {
    throw 'Disappeared window after verified post did not recover'
}
"PASS $Case authenticated overlap, controller loss, independent exit proof, $($a.class)/$($b.class)"
