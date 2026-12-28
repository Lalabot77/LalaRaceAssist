#requires -Version 7.4
# Standalone fixture joins its own waiting parent. A protected campaign already owns both roots.
param([Parameter(Mandatory)][string]$Directory,[int]$Controller,[long]$Born,
    [int]$HostId,[long]$HostStart,[guid]$Campaign,[switch]$Fixture,[string]$SpaceKey,[int]$Holder,[int]$Seconds=90)
$ErrorActionPreference='Stop'
. "$PSScriptRoot/../Forwarding.ps1"
$frequency=[Diagnostics.Stopwatch]::Frequency
$watchStart=[Diagnostics.Stopwatch]::GetTimestamp()
$timer=[Diagnostics.Stopwatch]::StartNew()
$limit=if ($Fixture) { 20 } else { 125 }
$watchUntil=$watchStart+$limit*$frequency
$parent=Get-Process -Id $Controller
$expectedParent=if ($SpaceKey) { $Holder } else { $Controller }
if ($SpaceKey) {
    . "$PSScriptRoot/Lifecycle.ps1"
    $space=[CampaignSpace]::new($SpaceKey,$false,$false)
    if (!$space.Contains(-1,$parent) -or $space.Contains(-1,[Diagnostics.Process]::GetCurrentProcess()) -or
        $Seconds -notin 90,120) { throw 'Invalid witness boundary' }
}
if ($parent.StartTime.ToUniversalTime().Ticks -ne $Born -or $parent.Path -ne (Get-Process -Id $PID).Path -or
    (Get-CimInstance Win32_Process -Filter "ProcessId=$PID").ParentProcessId -ne $expectedParent) { throw 'Require dedicated parent' }
$name=if ($Fixture) { 'LalaObservationFixture' } else { 'SimHubWPF' }
$original=Get-Process -Id $HostId
if ($original.StartTime.ToUniversalTime().Ticks -ne $HostStart -or
    (!$Fixture -and ($original.ProcessName -ne $name -or $original.Id -eq $Controller))) { throw 'Original binding' }
# A private job with only a notification port. No limits, UI restrictions or
# kill-on-close. In protected mode it already includes the original host.
Add-Type -Language CSharp -CompilerOptions '/langversion:7.3' -TypeDefinition @'
using System;
using System.ComponentModel;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
public sealed class BirthPort : IDisposable {
    [StructLayout(LayoutKind.Sequential)]
    struct Association { public IntPtr Key, Port; }
    [DllImport("kernel32.dll", SetLastError=true, CharSet=CharSet.Unicode)]
    static extern SafeFileHandle CreateJobObject(IntPtr security, string name);
    [DllImport("kernel32.dll", SetLastError=true)]
    static extern SafeFileHandle CreateIoCompletionPort(IntPtr file, IntPtr existing, UIntPtr key, uint workers);
    [DllImport("kernel32.dll", SetLastError=true)]
    static extern bool SetInformationJobObject(SafeFileHandle job, int type, ref Association value, int length);
    [DllImport("kernel32.dll", SetLastError=true)]
    static extern bool AssignProcessToJobObject(SafeFileHandle job, IntPtr process);
    [DllImport("kernel32.dll", SetLastError=true)]
    static extern bool GetQueuedCompletionStatus(SafeFileHandle port, out uint code, out UIntPtr key, out IntPtr pid, uint ms);
    [DllImport("kernel32.dll", SetLastError=true, CharSet=CharSet.Unicode)]
    static extern SafeFileHandle OpenJobObject(uint access, bool inherit, string name);
    readonly SafeFileHandle job;
    readonly SafeFileHandle port = CreateIoCompletionPort(new IntPtr(-1), IntPtr.Zero, UIntPtr.Zero, 1);
    public BirthPort(IntPtr process, string root) {
        job=String.IsNullOrEmpty(root) ? CreateJobObject(IntPtr.Zero,null) : OpenJobObject(2,false,root+"0");
        var a = new Association { Key = new IntPtr(1), Port = port.DangerousGetHandle() };
        if (job.IsInvalid || port.IsInvalid || !SetInformationJobObject(job, 7, ref a, Marshal.SizeOf(a))
            || (String.IsNullOrEmpty(root) && !AssignProcessToJobObject(job, process))) throw new Win32Exception();
    }
    public sealed class Packet {
        public int Code, Id;
        public long Tick, Utc;
        public Process Target;
        public string Error;
    }
    readonly BlockingCollection<Packet> queue = new BlockingCollection<Packet>(256);
    volatile bool stop;
    Thread reader;
    public void Start() {
        reader = new Thread(Pump) { IsBackground = true };
        reader.Start();
    }
    void Pump() {
        try {
            while (!stop) {
                int pid;
                int code = Read(out pid);
                if (code==0) continue;
                var item = new Packet { Code=code, Id=pid, Tick=Stopwatch.GetTimestamp(), Utc=DateTime.UtcNow.Ticks };
                if (code==6) {
                    try {
                        Process p=Process.GetProcessById(pid);
                        _ = p.Handle;
                        _ = p.StartTime;
                        item.Target=p;
                    } catch (Exception e) when (e is ArgumentException || e is InvalidOperationException || e is Win32Exception) {
                        item.Error=e.GetType().FullName+" HRESULT="+e.HResult+" native="+(e as Win32Exception)?.NativeErrorCode;
                    }
                }
                if (!queue.TryAdd(item)) break;
            }
        } catch (Exception) { /* Completed queue is a terminal observation fault. */ }
        finally { queue.CompleteAdding(); }
    }
    public Packet Next() {
        Packet item;
        if (queue.TryTake(out item,12)) return item;
        if (queue.IsCompleted) throw new InvalidOperationException("Process event stream lost");
        return null;
    }
    int Read(out int pid) {
        uint code; UIntPtr key; IntPtr id;
        bool ok = GetQueuedCompletionStatus(port, out code, out key, out id, 12);
        pid = id.ToInt32();
        if (!ok && Marshal.GetLastWin32Error()!=258) throw new Win32Exception();
        return ok ? (int)code : 0;
    }
    public void Dispose() { stop=true; if (reader!=null) reader.Join(500); job.Dispose(); port.Dispose(); }
}
'@
Initialize-WindowsExchange
$seen=@{}
$script:count=0
. "$PSScriptRoot/WitnessIdentity.ps1"
$writer=[IO.StreamWriter]::new([IO.File]::Open("$Directory/process.jsonl",'CreateNew','Write','Read'))
$writer.AutoFlush=$true
$port=$null
try {
    Write-Sighting 'Start' $PID @{frequency=$frequency;campaign=$Campaign;host=$HostId;controller=$Controller}
    Save-Process $original 'host'
    Save-Process $parent 'controller'
    if ($seen.Count -ne 2) { throw 'Missing original handles' }
    Update-WitnessIdentities
    $port=[BirthPort]::new($parent.Handle,$space.RootName)
    $port.Start()
    $active=@{}
    $next=0
    $ready=$false
    $drained=$false
    while ($timer.Elapsed.TotalSeconds -lt $limit) {
        if (!$Fixture -and $ready -and !$armed) {
            $planFile="$env:LOCALAPPDATA/LalaDevelopmentTools/runs/$Campaign/guards/plan.json"
            if ([IO.File]::Exists($planFile)) {
                $armed=[long]([IO.File]::ReadAllText($planFile)|ConvertFrom-Json).Origin
                $watchUntil=[math]::Min([long]$watchUntil,($armed+$Seconds*$frequency))
            }
        }
        if ($armed -and [Diagnostics.Stopwatch]::GetTimestamp()-$armed -ge $Seconds*$frequency) {
            throw 'Observation reached guard cap'
        }
        $packet=$port.Next()
        $code=$packet.Code
        if ($code) {
            $id=$packet.Id
            Write-Sighting 'Job' $id @{code=$code;received=$packet.Tick;utc=$packet.Utc}
            if ($code -eq 6) {
                $active[$id]=$true
                if ($packet.Target) { Save-Process $packet.Target 'job' $packet.Tick }
                else { Write-Sighting 'Unavailable' $id @{source='job';discovered=$packet.Tick;error=$packet.Error} }
            } elseif ($code -in 7,8) { $active.Remove($id) }
            elseif ($code -eq 4) { $drained=$true }
        }
        if ($timer.ElapsedMilliseconds -ge $next) {
            foreach ($p in [Diagnostics.Process]::GetProcessesByName($name)) {
                Save-Process $p 'census'
            }
            Update-WitnessIdentities
            foreach ($obj in $seen.Values) {
                if ($obj.closed -or !$obj.match -or $obj.window) { continue }
                try {
                    $obj.process.Refresh()
                    $window=$obj.process.MainWindowHandle.ToInt64()
                } catch { $window=$null }
                if ($window) {
                    Write-Sighting 'Window' $obj.process.Id $window
                    $obj.window=$true
                }
            }
            $next=$timer.ElapsedMilliseconds+35
        }
        foreach ($entry in $seen.Values) {
            # Exit status can be readable before the retained kernel object is
            # signalled. Keep observing within the existing loop and cap.
            if ($entry.closed -or !$entry.process.WaitForExit(0)) { continue }
            $signalTick=[Diagnostics.Stopwatch]::GetTimestamp()
            $signalUtc=[datetime]::UtcNow.Ticks
            $p=$entry.process
            $birth=$p.StartTime.ToUniversalTime().Ticks
            if ($entry.state -eq 'pending') { Complete-WitnessRecord $entry incomplete exited }
            $exitTime=Get-ForwardExit $p $birth
            Write-Sighting 'Exit' $p.Id @{created=$birth;signalTick=$signalTick;signalUtc=$signalUtc
                exited=$exitTime;status=$p.ExitCode;identity=$entry.state;retired=($exitTime -gt $birth -and $exitTime -le $signalUtc)}
            $entry.closed=$true
        }
        if (!$ready -and $active.ContainsKey($Controller)) {
            $ready=$true
            $text="$PID $((Get-Process -Id $PID).StartTime.ToUniversalTime().Ticks) $Controller $Born $Campaign"
            [IO.File]::WriteAllText("$Directory/witness.tmp",$text)
            [IO.File]::Move("$Directory/witness.tmp","$Directory/witness.ready")
        }
        if ($drained -and ($Fixture -or $original.HasExited) -and !$code) {
            foreach ($entry in $seen.Values) {
                if ($entry.state -eq 'pending') { Complete-WitnessRecord $entry incomplete drained }
            }
            Write-Sighting 'End' $PID @{unmatched=$active.Count;until=$watchUntil}
            return
        }
    }
    throw 'Witness observation incomplete'
} finally {
    if ($port) { $port.Dispose() }
    $writer.Dispose()
    foreach ($entry in $seen.Values) { $entry.process.Dispose() }
}
