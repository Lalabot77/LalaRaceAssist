# PowerShell 7, fresh process. No host assemblies, SDK calls, or guard workers. Synthetic exports use a fresh temp folder.
param([switch]$ControllerFixture,[switch]$Handoff,[switch]$IdleSource)
$ErrorActionPreference = 'Stop'
$guard = Join-Path $PSScriptRoot '../Snapshot'
. "$guard/Campaign.ps1"
$ast = [System.Management.Automation.Language.Parser]::ParseFile(
    (Resolve-Path "$guard/ReplayGuard.ps1").Path, [ref]$null, [ref]$null)
$reason = $ast.Find({ param($n)
    $n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq 'Get-StopReason'
}, $true)
if (!$reason) { throw 'Guard parser missing' }
. ([scriptblock]::Create($reason.Extent.Text))
if ((Get-StopReason 'Replay mode : Live' 1 10 $true) -ne 'returned to Live') { throw 'Guard control' }

$double = @"
namespace System.Windows {
    public class Application {
        public static Application Current = new Application();
        public FakeQueue Dispatcher = new FakeQueue();
    }
    public class FakeQueue {
        public Action Pending;
        public bool HasShutdownStarted, HasShutdownFinished;
        public bool CheckAccess() => true;
        public void BeginInvoke(Action work) {
            if(Pending!=null) throw new Exception("duplicate queue");
            Pending=work;
        }
    }
}
namespace Lala.Development {
    internal static class TestClock {
        internal static long Now = 0;
        internal static long Frequency => System.Diagnostics.Stopwatch.Frequency;
        internal static long GetTimestamp() => Now;
    }
}
namespace GameReaderCommon {
    public enum ReplayModes { Live, Replay, Record }
    public class ReplayMetadata { public string CarModel, TrackName, Description, GameAndReader; }
    public class Status {
        public int Position, TotalRecords = 9460, RangeMin, RangeMax = 9460, ReplaySpeedMultiplier = 1;
        public string FileName = "case.telemetry.json";
        public bool HasTimestamps = true, UseTimestamps = true, IsPaused;
        public ReplayMetadata Metadata = new ReplayMetadata { Description = "text, with \"quotes\"\nand newline" };
    }
    public class GameManager {
        public ReplayModes Value;
        public Status Current;
        public bool FailStatus, Change;
        public int Attempts;
        public bool IgnoreWrite, ThrowWrite;
        public int Writes;
        public ReplayModes ReplayMode {
            get => Value;
            set {
                Writes++;
                if (value!=ReplayModes.Live || ThrowWrite) throw new InvalidOperationException("Replay restarted");
                if (!IgnoreWrite) { Value=value; Current=null; }
            }
        }
        public Status GetReplayStatus() {
            Attempts++;
            if (FailStatus) throw new InvalidOperationException("Replay restarted");
            if (Change) Value = ReplayModes.Live;
            return Current;
        }
    }
    public class GameData { public Frame NewData; }
    public class Frame {
        public bool Throw;
        public string Value = "Live";
        public string ReplayMode => Throw ? throw new Exception("Replay mode : Live") : Value;
    }
}
namespace SimHub {
    public static class Logging { public static List<string> Current = new List<string>(); }
    public static class LogDouble { public static void Info(this List<string> log, string message) => log.Add(message); }
}
namespace SimHub.Plugins {
    public class PluginNameAttribute : Attribute { public PluginNameAttribute(string name) {} }
    public class PluginAuthorAttribute : Attribute { public PluginAuthorAttribute(string author) {} }
    public class PluginDescriptionAttribute : Attribute { public PluginDescriptionAttribute(string text) {} }
    public interface IDataPlugin { PluginManager PluginManager {get;} }
    public class PluginManager {
        public Dictionary<string,Delegate> Props = new Dictionary<string,Delegate>();
        public int Limit = 8;
        public GameManager GameManager;
        public string CoreMode = "Replay";
        public object GetPropertyValue(string name) => CoreMode;
        public bool CleanupFault;
        public void DetachDelegate(string key, Type plugin) {
            Props.Remove(key);
            if (CleanupFault) throw new Exception("Final Exit");
        }
    }
    public static class Extensions {
        public static void AttachDelegate<T>(this IDataPlugin plugin, string key, Func<T> read) {
            var m = plugin.PluginManager;
            if (m.Props.Count >= m.Limit) throw new Exception("Replay restarted");
            m.Props.Add(key, read);
        }
    }
}
"@
# Combine the development sources with in-memory doubles, keeping assembly attributes first.
$files = 'Observation.cs','LalaDevelopmentTools.cs','TransportProbe.cs','LiveTrial.cs' | ForEach-Object { Join-Path $PSScriptRoot $_ }
$src = $files | ForEach-Object { Get-Content -Raw -LiteralPath $_ }
$obs = $src[0].Substring($src[0].IndexOf('namespace Lala.Development'))
$obs += $src[2].Substring($src[2].IndexOf('namespace Lala.Development'))
$common = "using System.Globalization; using System.Collections.Generic; using System.IO; using System.Text; using System.Linq; using SimHub; "
if ($ControllerFixture) {
    $exchange = Get-Content -Raw "$PSScriptRoot/TrialExchange.cs"
    $publisher = Get-Content -Raw "$PSScriptRoot/IdlePublisher.cs"
    $publisherBody = $publisher.IndexOf('namespace Lala.Development')
    $imports = $exchange.Substring(0,$exchange.IndexOf('namespace Lala.Development'))
    $combined = $common + $imports + $publisher.Substring(0,$publisherBody) + $src[1] + $obs + $double + $src[3].Substring($src[3].IndexOf('namespace Lala.Development')) + $exchange.Substring($imports.Length) + $publisher.Substring($publisherBody)
    if ($IdleSource) {
        return $combined + (Get-Content -Raw "$PSScriptRoot/Controller/Fixture.cs.txt")
    }
    if ($Handoff) {
        # Only the isolated clock exercise uses a synthetic monotonic tick.
        $source=$combined.Replace('Stopwatch.GetTimestamp()', 'HandoffFixture.Now')
        Add-Type -TypeDefinition ($source + (Get-Content -Raw "$PSScriptRoot/Controller/HandoffFixture.cs.txt")) -CompilerOptions '/nowarn:0105'
        $location=Join-Path ([IO.Path]::GetTempPath()) ("Lala-IB5B1-handoff-"+[guid]::NewGuid())
        "Private handoff evidence $location"
        [Lala.Development.HandoffFixture]::Verify($location)
        'PASS both handoff orders at expiry -1/0/+1 tick, delayed retirement, independent departure and return state'
        'PASS stale and late admission, wrong or duplicate retirement, abort, stale pulse, premature Replay and retained diagnostics'
        return
    }
    Add-Type -TypeDefinition ($combined + (Get-Content -Raw "$PSScriptRoot/Controller/Fixture.cs.txt")) -CompilerOptions '/nowarn:0105'
    return
}
$legacy = Get-Content -Raw "$PSScriptRoot/LegacyFixture.cs.txt"
$obs = $obs.Replace('TrialExchange','TrialPair') + $legacy.Substring($legacy.IndexOf('namespace Lala.Development')).Replace('Stopwatch.', 'TestClock.')
$obs += $src[3].Substring($src[3].IndexOf('namespace Lala.Development')).Replace('Stopwatch.', 'TestClock.')
$fixture = @"
public static class Checks {
    private static void Trial(string folder, string scenario) {
        var id = Guid.NewGuid();
        var probe = new TransportProbe(id, folder);
        var a = new GameManager();
        var m = new PluginManager { GameManager = a };
        var ui = System.Windows.Application.Current.Dispatcher;
        ui.Pending = null;
        var clk = Stopwatch.Frequency;
        var start = Stopwatch.GetTimestamp();
        var path = Path.Combine(folder, id.ToString("N"));
        Action<GameData,int> sample = (data, n) => {
            TestClock.Now = start + n * clk / 2;
            var row = probe.Capture(m, data, TestClock.Now, n + 1);
            row.FrameMode = row.FrameRaw ?? "Unknown";
            probe.Append(row);
            probe.Consider(row, m);
        };
        sample(null, 0);
        if (scenario != "off") File.WriteAllText(path+".1.arm", "");
        if (scenario == "expired") File.SetLastWriteTimeUtc(path+".1.arm", DateTime.UtcNow.AddSeconds(-16));
        var frame = new GameData { NewData = new Frame { Value = "Replay" } };
        var status = new Status { FileName = "20260616_133857.telemetry.json",
            Metadata = new ReplayMetadata { GameAndReader = "IRacing", CarModel = "McLaren 720S GT3 EVO",
                TrackName = "spielberg gp", Description = "Pit Entries" } };
        a.Current = status;
        a.Value = ReplayModes.Replay;
        a.ThrowWrite = scenario == "exception";
        a.IgnoreWrite = scenario == "noack";
        if (scenario == "wrong") status.FileName = "other.telemetry.json";
        if (scenario == "record") a.Value = ReplayModes.Record;
        if (scenario == "paused") status.IsPaused = true;
        if (scenario == "speed") status.ReplaySpeedMultiplier = 2;
        if (scenario == "timing") status.UseTimestamps = false;
        if (scenario == "missing") a.Current = null;
        for (int i=1; i<=21; i++) {
            status.Position = scenario == "frozen" ? 20 : 30*i-10;
            if (i==12 && scenario=="gap") continue;
            sample(frame, i);
        }
        if (a.Writes!=0) throw new Exception("synchronous write");
        if (scenario=="shutdown") probe.Trial.Stop();
        if (scenario=="live") a.Value=ReplayModes.Live;
        if (scenario=="switch") status.Metadata.Description="Other";
        if (scenario=="stale") TestClock.Now += clk;
        if (scenario=="replace") m.GameManager=new GameManager();
        ui.Pending?.Invoke();
        for(int i=22;i<=28;i++) {
            status.Position=30*i-10;
            sample(a.Value==ReplayModes.Live?null:frame,i);
        }
        bool wrote=scenario=="ok" || scenario=="exception" || scenario=="noack";
        if (a.Writes!=(wrote?1:0) || m.GameManager.Writes!=a.Writes) throw new Exception("one-shot "+scenario);
        probe.Trial.Stop();
        probe.Finish();
        var lines=File.ReadAllText(path+".1.events.csv");
        if (wrote!=lines.Contains(",Invoking,") || (scenario=="exception")!=lines.Contains(",SetterFault,") ||
            (scenario=="ok"||scenario=="noack")!=lines.Contains(",Returned,") || lines.Contains("Replay restarted") ||
            !lines.Contains(","+(wrote?"Admitted":scenario=="off"?"Disarmed":
            scenario=="shutdown"?"RefusedDispatch":scenario=="live"||scenario=="replace"?"RefusedMode":
            scenario=="switch"?"RefusedStatus":scenario=="stale"?"RefusedFinal":scenario=="gap"?"Expired":
            scenario=="frozen"?"RefusedProgress":"RefusedEntry") + ",")) throw new Exception("trial events "+scenario+lines);
        string last=File.ReadAllLines(path+".csv").Last();
        if (scenario=="ok" && (!last.Contains("\"Live\"") || !last.Contains("\"Absent\"")) ||
            scenario=="noack" && !last.Contains("\"Populated\"")) throw new Exception("acknowledgement evidence");
    }
    public static void Trials(string folder) {
        foreach (string scenario in "ok off expired wrong record paused speed timing missing frozen gap shutdown live switch stale replace exception noack".Split(' '))
            Trial(folder,scenario);
    }
    public static void Pairs(string folder) {
        foreach(string scenario in "ok implicit wrong stale priorManager swapStatus pending fail noack invalid expired shutdown1 shutdown2 duplicate lostBaseline".Split(' ')) {
            var path=Path.Combine(folder,scenario);
            var id=Guid.NewGuid();
            var prefix=Path.Combine(path,id.ToString("N"));
            var q=new TransportProbe(id,path);
            var a=new GameManager();
            var m=new PluginManager { GameManager=a };
            var ui=System.Windows.Application.Current.Dispatcher;
            ui.Pending=null;
            var frame=new GameData { NewData=new Frame { Value="Replay" } };
            int seq=0;
            TestClock.Now=Stopwatch.GetTimestamp();
            Action sample=()=>{
                TestClock.Now+=Stopwatch.Frequency/2;
                var row=q.Capture(m,a.Value==ReplayModes.Replay?frame:null,TestClock.Now,++seq);
                row.FrameMode=row.FrameRaw??"Unknown";
                q.Append(row);
                q.Consider(row,m);
            };
            sample();
            File.WriteAllText(prefix+".1.arm","");
            a.Value=ReplayModes.Replay;
            var old=new Status { FileName="20260616_133857.telemetry.json",
                Metadata=new ReplayMetadata { GameAndReader="IRacing",CarModel="McLaren 720S GT3 EVO",
                    TrackName="spielberg gp",Description="Pit Entries" } };
            a.Current=old;
            for(int i=0;i<=20;i++){old.Position=20+30*i;sample();}
            var one=ui.Pending??throw new Exception("first queue");
            ui.Pending=null;
            if(scenario=="shutdown1")q.Trial.Stop();
            a.ThrowWrite=scenario=="fail";
            a.IgnoreWrite=scenario=="noack";
            if(scenario!="pending")one();
            if(scenario=="invalid")a.Current=old;
            sample();
            if(Directory.GetFiles(path,"*.ready").Length!=0)throw new Exception("premature second offer");
            if(scenario=="pending")one();
            if(scenario=="noack"||scenario=="fail"){a.Value=ReplayModes.Live;a.Current=null;}
            sample();
            var ready=Directory.GetFiles(path,"*.ready").SingleOrDefault();
            bool denied="pending fail noack invalid shutdown1".Split(' ').Contains(scenario);
            if(denied!=(ready==null))throw new Exception("baseline "+scenario);
            if(scenario=="lostBaseline"){
                a.Current=old;sample();a.Current=null;
                if(File.Exists(ready)||!File.Exists(Path.ChangeExtension(ready,".withdrawn")))
                    throw new Exception("stale offer");
            }
            for(int i=0;i<26;i++)sample();
            if(scenario=="duplicate")File.WriteAllText(prefix+".1.arm","");
            if(ready!=null && scenario!="implicit" && scenario!="duplicate"){
                var marker=Path.ChangeExtension(ready,".arm");
                File.WriteAllText(marker,"");
                if(scenario=="expired")File.SetLastWriteTimeUtc(marker,DateTime.UtcNow.AddSeconds(-16));
            }
            if(scenario=="priorManager")m.GameManager=a=new GameManager();
            var next=new Status { FileName="20261005_104221.telemetry.json",TotalRecords=83938,RangeMax=83938,
                Metadata=new ReplayMetadata { GameAndReader="IRacing",CarModel="Caterham 420R",TrackName="zandvoort 2023 gp" } };
            if(scenario=="wrong")next.Metadata.TrackName="spielberg gp";
            a.Value=ReplayModes.Replay;
            a.Current=scenario=="stale"?old:next;
            for(int i=0;i<=20;i++){
                if(i==8 && scenario=="swapStatus")a.Current=new Status {
                    FileName=next.FileName,TotalRecords=83938,RangeMax=83938,Metadata=next.Metadata };
                a.Current.Position=20+30*i;
                sample();
            }
            if(scenario=="shutdown2")q.Trial.Stop();
            ui.Pending?.Invoke();
            for(int i=0;i<8;i++)sample();
            q.Trial.Stop();
            q.Finish();
            int expected=scenario=="ok"?2:scenario=="shutdown1"||scenario=="pending"||scenario=="priorManager"?0:1;
            if(a.Writes!=expected)throw new Exception("writes "+scenario+" "+a.Writes);
            if(scenario!="ok" && ui.Pending!=null && scenario!="shutdown2")throw new Exception("queued "+scenario);
            if(scenario=="ok" && (Directory.GetFiles(path,"*.used").Length!=2 ||
                Directory.GetFiles(path,"*.events.csv").Length!=2 || Directory.GetFiles(path,"*.accepted").Length!=1 || a.Value!=ReplayModes.Live))
                throw new Exception("separate histories");
        }
    }
    public static void Run(string folder) {
        long hz = System.Diagnostics.Stopwatch.Frequency;
        var s = Observation.Waiting.Next(0, true, true, "Live");
        if (s.Mode(0) != "Live" || s.Due(hz/2-1) || !s.Due(hz/2) ||
            s.State(2*hz) != "Stale" || s.Mode(2*hz) != "Unknown") throw new Exception("freshness");
        if (s.Next(hz,true,true,null).State(hz) != "NoMode" ||
            s.Next(hz,false,true,"Live").State(hz) != "NoCallbackManager" ||
            s.Next(hz,true,true,"Replay restarted").Mode(hz) != "Unknown" ||
            Observation.Retired.Due(5*hz)) throw new Exception("invalidation");
        var p = new LalaDevelopmentTools { EvidenceDirectory = folder };
        var m = new PluginManager();
        GameData data = null;
        p.Init(null);
        m.Limit = 2;
        p.Init(m);
        if (m.Props.Count != 0) throw new Exception("partial registration");
        m.Limit = 8;
        p.Init(m);
        p.Init(m);
        var active = (Func<bool>)m.Props["Replay.Available"];
        var state = (Func<string>)m.Props["Replay.ObservationState"];
        var seq = (Func<long>)m.Props["Replay.Sequence"];
        if (m.Props.Count != 8 || !active() || state() != "Waiting") throw new Exception("init");
        p.DataUpdate(m, ref data);
        if (seq() != 1 || state() != "NoFrame") throw new Exception("null data");
        p.End(m);
        p.End(m);
        p.DataUpdate(m, ref data);
        if (m.Props.Count != 0 || active() || state() != "Retired") throw new Exception("retire");
        p.Init(m);
        data = new GameData { NewData = new Frame { Throw = true } };
        for (int i = 0; i < 1000; i++) p.DataUpdate(m, ref data);
        if (!active() || state() != "FrameFault" || seq() != 1) throw new Exception("fault isolation");
        m.CleanupFault = true;
        p.End(m);
        if (m.Props.Count != 0) throw new Exception("detach");

        var id = Guid.NewGuid();
        var q = new TransportProbe(id, folder);
        var a = new GameManager();
        m.GameManager = a;
        var idle = q.Capture(m, null, 0, 1);
        if (idle.Mode != "Live" || idle.StatusState != "Absent" || idle.ManagerId != "First")
            throw new Exception("idle");
        var sample = Observation.Waiting.Next(0, true, false, null, idle);
        if (sample.ManagerMode(0) != "Live" || sample.Mode(0) != "Unknown" ||
            sample.ManagerMode(2*hz) != "Unknown" || sample.StatusState(2*hz) != "Stale")
            throw new Exception("independent manager freshness");
        q.Append(idle);
        for (int i=2; i<=TransportProbe.Capacity; i++) q.Append(q.Capture(m, null, i*hz, i));
        a.Current = new Status { Position = 300 };
        a.Value = ReplayModes.Replay;
        data = new GameData { NewData = new Frame { Value = "Replay" } };
        var activeRow = q.Capture(m, data, 2049*hz, 2049);
        if (activeRow.FrameRaw != "Replay" || activeRow.ManagerId != "Same" ||
            activeRow.StatusState != "Populated" || activeRow.StatusId != "First" ||
            activeRow.Position != 300 || activeRow.Speed != 1) throw new Exception("playback");
        q.Append(activeRow);
        a.Value = ReplayModes.Live;
        var after = q.Capture(m, null, 2050*hz, 2050);
        if (after.DataCore != "Replay" || after.Mode != "Live" ||
            after.StatusState != "OutsideReplay" || after.StatusId != "Same") throw new Exception("retained");
        q.Append(after);
        q.Finish();
        var other = new GameManager { Current = new Status(), Value = ReplayModes.Record };
        m.GameManager = other;
        var swap = q.Capture(m, null, 0, 1);
        if (swap.Mode != "Record" || swap.ManagerId != "Changed" || swap.StatusId != "Changed")
            throw new Exception("replacement");
        GC.KeepAlive(a);
        other.Current.Position = 9999;
        other.Value = ReplayModes.Replay;
        if (q.Capture(m, null, 0, 1).StatusState != "Inconsistent") throw new Exception("position");
        other.Change = true;
        if (q.Capture(m, null, 0, 1).ManagerState != "Changing") throw new Exception("transition");
        other.Change = false;
        other.FailStatus = true;
        int attempts = other.Attempts;
        var fault = q.Capture(m, null, 0, 1);
        if (fault.Mode != "Live" || fault.StatusState != "Fault" ||
            !fault.Faults.Contains("InvalidOperationException")) throw new Exception("status isolation");
        for (int i=0; i<1000; i++) q.Capture(m, null, 0, 1);
        if (other.Attempts != attempts + 1) throw new Exception("retry");
        if (q.Capture(null, null, 0, 1).HasManager) throw new Exception("callback");
        m.GameManager = null;
        if (q.Capture(m, null, 0, 1).ManagerState != "NoManager") throw new Exception("manager");

        // Use the real callback and normal End path to verify what survives a transition.
        m.CleanupFault = false;
        m.GameManager = a;
        p.Init(m);
        var mode = (Func<string>)m.Props["Replay.ManagerMode"];
        var status = (Func<string>)m.Props["Replay.StatusState"];
        var frame = (Func<string>)m.Props["Replay.FrameMode"];
        GameData empty = null;
        p.DataUpdate(m, ref empty);
        if (mode() != "Live" || frame() != "Unknown" || status() != "OutsideReplay")
            throw new Exception("idle delegates");
        Thread.Sleep(520);
        a.Value = ReplayModes.Replay;
        p.DataUpdate(m, ref data);
        if (mode() != "Replay" || frame() != "Replay" || status() != "Populated")
            throw new Exception("active delegates");
        Thread.Sleep(520);
        a.Value = ReplayModes.Live;
        p.DataUpdate(m, ref empty);
        if (mode() != "Live" || frame() != "Unknown") throw new Exception("return");
        p.End(m);
        if (mode() != "Unknown" || status() != "Retired") throw new Exception("retired delegates");

        // Force an export failure using only a fixture-owned file.
        p.Init(m);
        var pending = Directory.GetFiles(folder, "*.pending").Single();
        File.Move(pending, Path.ChangeExtension(pending, ".csv"));
        p.End(m);
    }
}
"@
$code = "using System.Globalization; using System.Collections.Generic; using System.IO; using System.Text; using System.Linq; using SimHub; " + $src[1] + $obs + $double +
    "namespace Lala.Development { $fixture }"
Add-Type -TypeDefinition $code
$folder = Join-Path ([io.path]::GetTempPath()) ("LalaFixture-" + [guid]::NewGuid().ToString("N"))
[Lala.Development.Checks]::Run($folder)
$rows = @(Import-Csv -LiteralPath (Get-ChildItem $folder -Filter '*.csv'|Sort-Object Length -Descending|Select-Object -First 1).FullName)
if ($rows.Count -ne 2049 -or $rows[0].Sequence -ne 1 -or $rows[1].Sequence -ne 3 -or
    $rows[-2].ManagerMode -ne 'Replay' -or $rows[-2].FrameRaw -ne 'Replay' -or $rows[-2].Position -ne 300 -or
    $rows[-2].Description -ne 'text, with "quotes" and newline' -or $rows[-1].ManagerMode -ne 'Live' -or
    $rows[-1].DataCore -ne 'Replay' -or $rows[-1].StatusState -ne 'OutsideReplay') { throw 'bounded CSV' }
"PASS private synthetic export, ring rollover, Replay and retained post-Live rows, replacements and per-field faults"
$session = @(Get-ChildItem $folder -Filter '*.csv' | Where-Object {
    @(Get-Content -LiteralPath $_.FullName).Count -eq 4
})
if ($session.Count -ne 1) { throw 'missing callback history' }
$actual = @(Import-Csv -LiteralPath $session[0].FullName)
if (($actual.ManagerMode -join ',') -ne 'Live,Replay,Live' -or
    ($actual.FrameMode -join ',') -ne 'Unknown,Replay,Unknown' -or
    ($actual.FrameState -join ',') -ne 'NoFrame,Reported,NoFrame' -or
    $actual[-1].StatusState -ne 'OutsideReplay' -or $actual[-1].DataCore -ne 'Replay' -or
    ($actual.Instance | Sort-Object -Unique) -ne $session[0].BaseName) { throw 'callback history' }
"PASS lifecycle CSV retained active manager and frame evidence after Live"
$lines = [SimHub.Logging]::Current
if ($lines.Count -ne 12) { throw 'Unexpected log count' }
. "$PSScriptRoot/PairState.ps1"
$baseline = [datetime]::UtcNow
$paired = New-PairState $baseline
$campaign = New-Campaign 2
foreach ($message in $lines) {
    if ($message -cnotmatch '^\[LalaDevTools\] (Started|InitFault|SampleFault|Ended|CleanupFault|ExchangeAborted|ExchangeFault|ExportFault) v=0\.7\.0\.0 id=[0-9a-f]{32} samples=\d+$') {
        throw 'Unexpected payload'
    }
    $line = '[2026-12-25 12:00:00,000] INFO - ' + $message + [Environment]::NewLine
    if ((Update-PairGuard $paired $line 1 $baseline.AddSeconds(1) $true) -or $paired.Journal.Count) { throw 'Pair parser collision' }
    if (Get-StopReason $line 1 10 $true) { throw 'Default parser collision' }
    for ($i=0; $i -lt $line.Length; $i++) {
        if (Update-Campaign $campaign $line.Substring($i,1) 1 ([datetime]'2026-12-25')) { throw 'Campaign collision' }
    }
}
if ($campaign.Events.Count -or $campaign.Pending -or $campaign.Phase -ne 'Live') { throw 'Campaign state changed' }
if ((Update-Campaign $campaign ("Replay restarted" + [Environment]::NewLine) 1 ([datetime]'2026-12-25')) -ne 'unexpected wrap') {
    throw 'Campaign control'
}
"PASS lifecycle, faults, 2 Hz boundary, staleness, $($lines.Count) lines, default, successive and pair parsers"
[Lala.Development.Checks]::Trials((Join-Path $folder 'trial'))
$events = @(Get-ChildItem "$folder/trial" -Filter '*.events.csv' | ForEach-Object { Import-Csv $_.FullName })
if (@($events | Where-Object Event -eq Invoking).Count -ne 3 -or
    @($events | Where-Object Event -eq SetterFault).Count -ne 1) { throw 'Trial event totals' }
"PASS 18 one-shot scenarios including exception, no acknowledgement and preserved history"
[Lala.Development.Checks]::Pairs((Join-Path $folder 'pairs'))
$pair = Join-Path $folder 'pairs/ok'
$journals = @(Get-ChildItem $pair -Filter '*.events.csv')
foreach ($journal in $journals) {
    $entries = @(Import-Csv $journal.FullName)
    if (@($entries | Where-Object Event -eq Invoking).Count -ne 1 -or
        @($entries | Where-Object Event -eq Returned).Count -ne 1) { throw 'single assignment' }
}
$history = @(Import-Csv (Get-ChildItem $pair -Filter '*.csv' | Where-Object Name -NotMatch 'events').FullName)
if ($history.Count -ne 79 -or $history[21].TotalRecords -ne 9460 -or $history[22].StatusState -ne 'Absent' -or
    $history[50].TotalRecords -ne 83938 -or $history[-1].ManagerMode -ne 'Live') { throw 'pair history' }
"PASS 15 pair scenarios, independent permissions, dispatcher cancellation and two request histories"
