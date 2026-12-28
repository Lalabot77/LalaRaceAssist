#requires -Version 7.4
# Standalone fixture joins its own waiting parent. A protected campaign already owns both roots.
param([Parameter(Mandatory)][string]$Directory,[int]$Controller,[long]$Born,
    [int]$HostId,[long]$HostStart,[guid]$Campaign,[switch]$Fixture,[string]$SpaceKey,[int]$Holder,[int]$Seconds=90)
$ErrorActionPreference='Stop'
. "$PSScriptRoot/../Forwarding.ps1"
$frequency=[Diagnostics.Stopwatch]::Frequency
$timer=[Diagnostics.Stopwatch]::StartNew()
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
                    } catch (ArgumentException) {} catch (InvalidOperationException) {} catch (Win32Exception) {}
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
$seen=@{}
$script:count=0
function Write-Sighting($kind,$id,$detail) {
    if (++$script:count -gt 4096) { throw 'Observation capacity' }
    $record=[ordered]@{tick=[Diagnostics.Stopwatch]::GetTimestamp();utc=[datetime]::UtcNow.Ticks
        kind=$kind;id=$id;data=$detail}
    $writer.WriteLine(($record|ConvertTo-Json -Compress -Depth 4))
}
function Save-Process($p,$source) {
    $id=$p.Id
    try {
        [void]$p.Handle
        $created=$p.StartTime.ToUniversalTime().Ticks
    } catch { Write-Sighting 'Unavailable' $id $source; return }
    $key="$id/$created"
    if ($seen.ContainsKey($key)) {
        if (![object]::ReferenceEquals($seen[$key].process,$p)) { $p.Dispose() }
        return
    }
    $seen[$key]=@{process=$p;closed=$false;window=$false;match=$false}
    $data=[ordered]@{created=$created;source=$source;path=$null;session=$null;parent=$null
        parentBorn=$null;arguments=$null;imageHash=$null;metadata='unavailable'}
    try {
        $seen[$key].match=$p.ProcessName -eq $name
        $data.path=$p.Path
        $data.session=$p.SessionId
        $row=Get-CimInstance Win32_Process -Filter "ProcessId=$id" -OperationTimeoutSec 2
        if ($row -and !$p.HasExited -and $row.ExecutablePath -eq $data.path -and
            [math]::Abs($row.CreationDate.ToUniversalTime().Ticks-$created) -lt 10) {
            $data.parent=$row.ParentProcessId
            $data.metadata='bound'
            if ($p.ProcessName -eq $name) {
                $data.arguments=$row.CommandLine
                $data.imageHash=(Get-FileHash -LiteralPath $data.path).Hash
            }
            $ancestor=Get-Process -Id $data.parent -ErrorAction SilentlyContinue
            if ($ancestor -and $ancestor.StartTime.ToUniversalTime().Ticks -le $created) {
                $data.parentBorn=$ancestor.StartTime.ToUniversalTime().Ticks
            }
        }
    } catch { $data.metadata='incomplete' }
    Write-Sighting 'Identity' $id $data
}
$writer=[IO.StreamWriter]::new([IO.File]::Open("$Directory/process.jsonl",'CreateNew','Write','Read'))
$writer.AutoFlush=$true
$port=$null
try {
    Write-Sighting 'Start' $PID @{frequency=$frequency;campaign=$Campaign;host=$HostId;controller=$Controller}
    Save-Process $original 'host'
    Save-Process $parent 'controller'
    if ($seen.Count -ne 2) { throw 'Missing original handles' }
    $port=[BirthPort]::new($parent.Handle,$space.RootName)
    $port.Start()
    $active=@{}
    $next=0
    $ready=$false
    $drained=$false
    $limit=if ($Fixture) { 20 } else { 125 }
    while ($timer.Elapsed.TotalSeconds -lt $limit) {
        $packet=$port.Next()
        $code=$packet.Code
        if ($code) {
            $id=$packet.Id
            Write-Sighting 'Job' $id @{code=$code;received=$packet.Tick;utc=$packet.Utc}
            if ($code -eq 6) {
                $active[$id]=$true
                if ($packet.Target) { Save-Process $packet.Target 'job' }
                else { Write-Sighting 'Unavailable' $id 'job' }
            } elseif ($code -in 7,8) { $active.Remove($id) }
            elseif ($code -eq 4) { $drained=$true }
        }
        if ($timer.ElapsedMilliseconds -ge $next) {
            foreach ($p in [Diagnostics.Process]::GetProcessesByName($name)) {
                Save-Process $p 'census'
            }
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
            Write-Sighting 'Exit' $p.Id @{created=$birth;signalTick=$signalTick;signalUtc=$signalUtc
                exited=Get-ForwardExit $p $birth;status=$p.ExitCode}
            $entry.closed=$true
        }
        if (!$Fixture -and $ready -and !$armed) {
            $planFile="$env:LOCALAPPDATA/LalaDevelopmentTools/runs/$Campaign/guards/plan.json"
            if ([IO.File]::Exists($planFile)) {
                $armed=[long]([IO.File]::ReadAllText($planFile)|ConvertFrom-Json).Origin
            }
        }
        if ($armed -and [Diagnostics.Stopwatch]::GetTimestamp()-$armed -ge $Seconds*$frequency) {
            throw 'Observation reached guard cap'
        }
        if (!$ready -and $active.ContainsKey($Controller)) {
            $ready=$true
            $text="$PID $((Get-Process -Id $PID).StartTime.ToUniversalTime().Ticks) $Controller $Born $Campaign"
            [IO.File]::WriteAllText("$Directory/witness.tmp",$text)
            [IO.File]::Move("$Directory/witness.tmp","$Directory/witness.ready")
        }
        if ($drained -and ($Fixture -or $original.HasExited) -and !$code) {
            Write-Sighting 'End' $PID @{unmatched=$active.Count}
            return
        }
    }
    throw 'Witness observation incomplete'
} finally {
    if ($port) { $port.Dispose() }
    $writer.Dispose()
    foreach ($entry in $seen.Values) { $entry.process.Dispose() }
}
