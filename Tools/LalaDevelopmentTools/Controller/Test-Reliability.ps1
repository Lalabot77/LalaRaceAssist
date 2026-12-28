#requires -Version 7.4
# No installation access. One publisher, two readers and a disposable WinExe.
$ErrorActionPreference='Stop'
. "$PSScriptRoot/Campaign.ps1"
Initialize-WindowsExchange
$d=Join-Path ([IO.Path]::GetTempPath()) ('Lala-IB5B-birth-'+[guid]::NewGuid())
[void][IO.Directory]::CreateDirectory($d)
$d
$cc=& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -find 'MSBuild\**\Roslyn\csc.exe'|Select-Object -First 1
[IO.File]::WriteAllText("$d/early.cs",'class Early { static void Main() { System.Threading.Thread.Sleep(500); } }')
$name='Entry'+[guid]::NewGuid().ToString("N").Substring(0,10)
$path="$d\$name.exe"
& $cc /nologo /target:winexe /langversion:7.3 "/out:$path" "$d/early.cs"
if ($LASTEXITCODE) { throw 'Early fixture compilation' }
$session=[Diagnostics.Process]::GetCurrentProcess().SessionId

function Expect-Failure([scriptblock]$Check,$Pattern) {
    try { & $Check | Out-Null }
    catch {
        if ($_.Exception.GetBaseException().Message -notmatch $Pattern) { throw }
        return
    }
    throw "Missing refusal for $Pattern"
}

$file="$d/pulse"
Write-Record $file "0"
$held=[IO.File]::Open($file,'Open','Read','Read,Delete')
try {
    [IO.File]::WriteAllText("$file.tmp","1")
    try { [IO.File]::Move("$file.tmp",$file,$true); throw 'Missing Windows overwrite conflict' }
    catch {
        $cause=$_.Exception.GetBaseException()
        if ($cause -isnot [UnauthorizedAccessException] -or ($cause.HResult -band 65535) -ne 5) { throw }
    }
    [WindowsExchange]::PublishPulse("$file.tmp",$file)
    if ((Read-Record $file) -cne '1' -or [IO.StreamReader]::new($held).ReadToEnd() -cne '0') { throw 'Handle changed' }
} finally { $held.Dispose() }

# These are independent, overlapping opens. Even a single transient gap,
# malformed read or regression in the publisher sequence fails the fixture.
Add-Type -Language CSharp -CompilerOptions /langversion:7.3 -TypeDefinition @'
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
public static class PulseReaders {
    public static Task<int> Start(string path, CountdownEvent ready, CancellationToken end) {
        return Task.Run(() => {
            int count=0, last=0;
            while (!end.IsCancellationRequested) {
                int value;
                using (var s=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete))
                using (var reader=new StreamReader(s)) {
                    value=int.Parse(reader.ReadToEnd());
                }
                if (value<last || value<1 || value>1001) throw new InvalidDataException("Torn pulse");
                if (++count==1) ready.Signal();
                last=value;
                if (last==1001) return count;
                Thread.Sleep(1);
            }
            throw new TimeoutException();
        });
    }
}
'@
$ready=[Threading.CountdownEvent]::new(2)
$timer=[Threading.CancellationTokenSource]::new(30000)
try {
    $a=[PulseReaders]::Start($file,$ready,$timer.Token)
    $b=[PulseReaders]::Start($file,$ready,$timer.Token)
    if (!$ready.Wait(3000)) { throw 'Readers not ready' }
    foreach ($n in 2..1001) { Write-Record $file "$n" -Replace }
    $reads=@($a.GetAwaiter().GetResult(),$b.GetAwaiter().GetResult())
    if ($reads[0] -lt 2 -or $reads[1] -lt 2 -or (Read-Record $file) -cne '1001') { throw 'Missing pulse' }
    "PASS old overwrite error 5, retained reader, 1000 publications and two independent readers ($reads)"
} finally { $timer.Cancel(); $timer.Dispose(); $ready.Dispose() }

Write-Record "$file.interrupted.tmp" 'partial'
if ((Read-Record $file) -cne '1001') { throw 'Interrupted publication visible' }
$locked=[IO.File]::Open("$file.interrupted.tmp",'Open','Write','None')
try { Expect-Failure { [WindowsExchange]::PublishPulse("$file.interrupted.tmp",$file) } 'Pulse publication failed' }
finally { $locked.Dispose() }
if ((Read-Record $file) -cne '1001' -or (Read-Record "$file.interrupted.tmp") -cne 'partial') { throw 'Lost evidence' }
Write-Record "$d/request" 'immutable'
Expect-Failure { [WindowsExchange]::PublishPulse("$file.interrupted.tmp","$d/request") } 'Unexpected pulse path'
try { Write-Record "$d/request" 'overwritten'; throw 'Overwritten permission' }
catch { if ($_.Exception.GetBaseException() -isnot [IO.IOException]) { throw } }
if ((Read-Record "$d/request") -cne 'immutable') { throw 'Permission changed' }

$journal="$d/worker.receipts"
Add-Content $journal 'one'
$held=[IO.File]::Open($journal,'Open','Read','Read')
try {
    try { Add-Content $journal 'two'; throw 'Missing append conflict' }
    catch { if (($_.Exception.GetBaseException().HResult -band 65535) -ne 32) { throw } }
} finally { $held.Dispose() }
$writer=[IO.File]::Open($journal,'Append','Write','ReadWrite')
try {
    if ((Read-Receipts $journal) -cne 'one') { throw 'Lost receipt' }
    $writer.WriteByte(65)
    $writer.Flush()
    Expect-Failure { Read-Receipts $journal } 'Incomplete receipt'
} finally { $writer.Dispose() }
Expect-Failure { Save-Summary @{collectionErrors=@('exchange')} } 'Unresolved evidence'
'PASS interrupted, locked and immutable records, append conflict 32, shared receipts, malformed and unresolved evidence'
# Hold the first thread of our own benign local double at creation so that
# a pre-loader census is reproducible. Always resume it. No process mutation.
Add-Type -Language CSharp -CompilerOptions '/langversion:7.3' -TypeDefinition @'
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
public sealed class EarlyFixture : IDisposable {
    [StructLayout(LayoutKind.Sequential)]
    struct PI { public IntPtr Process, Thread; public int Id, Tid; }
    [DllImport("kernel32.dll", SetLastError=true, CharSet=CharSet.Unicode)]
    static extern bool CreateProcess(string image, string line, IntPtr a, IntPtr b, bool inherit,
        uint flags, IntPtr env, string cwd, IntPtr startup, out PI process);
    [DllImport("kernel32.dll")] static extern uint ResumeThread(IntPtr handle);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr handle);
    PI info;
    public int Id { get { return info.Id; } }
    public EarlyFixture(string path) {
        var data=new byte[IntPtr.Size==8 ? 104 : 68];
        data[0]=(byte)data.Length;
        var pin=GCHandle.Alloc(data,GCHandleType.Pinned);
        try {
            if (!CreateProcess(path,null,IntPtr.Zero,IntPtr.Zero,false,4,IntPtr.Zero,null,pin.AddrOfPinnedObject(),out info))
                throw new Win32Exception();
        } finally { pin.Free(); }
    }
    public void Dispose() {
        ResumeThread(info.Thread);
        CloseHandle(info.Thread);
        CloseHandle(info.Process);
    }
}
'@
$f=[EarlyFixture]::new($path)
try {
    $q=Get-Process -Id $f.Id
    $born=$q.StartTime.ToUniversalTime().Ticks
    $sid=$q.SessionId
    $early=$q.Path
    $window=$q.MainWindowHandle.ToInt64()
    if ($sid -ne $session -or $early -or $window -or !$born) { throw 'Prior startup rejection not reproduced' }
    $watch=@{session=$session}
    if ((Get-ProcessMismatch $q $watch @{Path=$path} 1) -or
        (Get-ProcessMismatch $q $watch @{Path="$path.wrong"} 1) -cne 'unexpected-image' -or
        (Get-ProcessMismatch $q @{session=-1} @{Path=$path} 1) -cne 'unexpected-session') { throw 'Early identity check' }
} finally { $f.Dispose() }
Start-Sleep -Milliseconds 100
$q.Refresh()
if ($q.Path -ne $path -or !$q.WaitForExit(2000) -or $q.ExitCode) { throw 'Startup continuity' }
'PASS empty pre-loader module, same native image before and after, foreign image and session refused'
