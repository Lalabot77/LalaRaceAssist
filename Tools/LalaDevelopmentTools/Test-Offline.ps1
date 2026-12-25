# PowerShell 7, fresh process. No host assemblies, SDK calls, guard workers or file writes.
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
namespace GameReaderCommon {
    public class GameData { public Frame NewData; }
    public class Frame {
        public bool Throw;
        public string ReplayMode => Throw ? throw new Exception("Replay mode : Live") : "Live";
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
        public int Limit = 5;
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
# Combine the two product files with in-memory doubles, keeping assembly attributes first.
$files = 'Observation.cs','LalaDevelopmentTools.cs' | ForEach-Object { Join-Path $PSScriptRoot $_ }
$src = $files | ForEach-Object { Get-Content -Raw -LiteralPath $_ }
$obs = $src[0].Substring($src[0].IndexOf('namespace Lala.Development'))
$fixture = @"
public static class Checks {
    public static void Run() {
        long hz = System.Diagnostics.Stopwatch.Frequency;
        var s = Observation.Waiting.Next(0, true, true, "Live");
        if (s.Mode(0) != "Live" || s.Due(hz/2-1) || !s.Due(hz/2) ||
            s.State(2*hz) != "Stale" || s.Mode(2*hz) != "Unknown") throw new Exception("freshness");
        if (s.Next(hz,true,true,null).State(hz) != "NoMode" ||
            s.Next(hz,false,true,"Live").State(hz) != "NoCallbackManager" ||
            s.Next(hz,true,true,"Replay restarted").Mode(hz) != "Unknown" ||
            Observation.Retired.Due(5*hz)) throw new Exception("invalidation");
        var p = new LalaDevelopmentTools();
        var m = new PluginManager();
        GameData data = null;
        p.Init(null);
        m.Limit = 2;
        p.Init(m);
        if (m.Props.Count != 0) throw new Exception("partial registration");
        m.Limit = 5;
        p.Init(m);
        p.Init(m);
        var active = (Func<bool>)m.Props["Replay.Available"];
        var state = (Func<string>)m.Props["Replay.ObservationState"];
        var seq = (Func<long>)m.Props["Replay.Sequence"];
        if (m.Props.Count != 5 || !active() || state() != "Waiting") throw new Exception("init");
        p.DataUpdate(m, ref data);
        if (seq() != 1 || state() != "NoFrame") throw new Exception("null data");
        p.End(m);
        p.End(m);
        p.DataUpdate(m, ref data);
        if (m.Props.Count != 0 || active() || state() != "Retired") throw new Exception("retire");
        p.Init(m);
        data = new GameData { NewData = new Frame { Throw = true } };
        for (int i = 0; i < 1000; i++) p.DataUpdate(m, ref data);
        if (active()) throw new Exception("fault still active");
        m.CleanupFault = true;
        p.End(m);
        if (m.Props.Count != 0) throw new Exception("detach");
    }
}
"@
$code = "using System.Globalization; using System.Collections.Generic; using SimHub; " + $src[1] + $obs + $double +
    "namespace Lala.Development { $fixture }"
Add-Type -TypeDefinition $code
[Lala.Development.Checks]::Run()
$lines = [SimHub.Logging]::Current
if ($lines.Count -ne 8) { throw 'Unexpected log count' }
$campaign = New-Campaign 2
foreach ($message in $lines) {
    if ($message -cnotmatch '^\[LalaDevTools\] (Started|InitFault|SampleFault|Ended|CleanupFault) v=0\.1\.0\.0 id=[0-9a-f]{32} samples=\d+$') {
        throw 'Unexpected payload'
    }
    $line = '[2026-12-25 12:00:00,000] INFO - ' + $message + [Environment]::NewLine
    if (Get-StopReason $line 1 10 $true) { throw 'Default parser collision' }
    for ($i=0; $i -lt $line.Length; $i++) {
        if (Update-Campaign $campaign $line.Substring($i,1) 1 ([datetime]'2026-12-25')) { throw 'Campaign collision' }
    }
}
if ($campaign.Events.Count -or $campaign.Pending -or $campaign.Phase -ne 'Live') { throw 'Campaign state changed' }
if ((Update-Campaign $campaign ("Replay restarted" + [Environment]::NewLine) 1 ([datetime]'2026-12-25')) -ne 'unexpected wrap') {
    throw 'Campaign control'
}
"PASS lifecycle, faults, 2 Hz boundary, staleness, $($lines.Count) lines, both guard parsers"
