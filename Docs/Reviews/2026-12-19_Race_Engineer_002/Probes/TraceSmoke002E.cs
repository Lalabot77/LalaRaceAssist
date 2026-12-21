// Diagnostic build only. Synthetic rank transition and popup, no host or native action.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;

class TraceSmoke002E
{
    const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    static object New(string name) => Activator.CreateInstance(Assembly.Load("LaunchPlugin")
        .GetType("LaunchPlugin.Engineer" + name, true), true);
    static void Set(object obj, string key, object value) => obj.GetType().GetField(key, Flags).SetValue(obj, value);
    static object Call(object obj, string key, params object[] args) =>
        obj.GetType().GetMethod(key, Flags).Invoke(obj, args);

    static void Main(string[] args)
    {
        if (args.Length != 1) throw new ArgumentException("Dependency directory required");
        AppDomain.CurrentDomain.AssemblyResolve += (sender, e) => {
            string dep = Path.Combine(args[0], new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(dep) ? Assembly.LoadFrom(dep) : null;
        };
        var session = New("Session");
        var context = New("Context");
        var path = (string)session.GetType().GetField("TracePath",
            BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        if (Path.GetFileName(path) != "paintE.tsv" || File.Exists(path))
            throw new Exception("Use the E probe with a fresh trace only");
        var properties = new Dictionary<string, Func<object>>();
        Action<string, Func<object>> attach = (name, read) =>
            properties.Add(name, (Func<object>)Call(session, "TraceGetter", name, read));
        Call(context, "Register", attach);
        Call(session, "Register", attach);
        attach("RE.AutoPit", () => true); // Host setting simulated.
        Func<string, object> source = k => k.EndsWith("CarIdxLapDistPct") ? new[] { .5 } : null;
        void Tick(int time, int? rank, bool lane)
        {
            var f = New("Frame");
            Set(f, "Player", 0); Set(f, "Active", 1); Set(f, "Entry", "test"); Set(f, "Event", "fixture");
            Set(f, "Number", "01"); Set(f, "SessionState", 4); Set(f, "TeamRace", true); Set(f, "Replay", true);
            Set(f, "Time", (double)time); Set(f, "Received", Stopwatch.GetTimestamp());
            Set(f, "LastRank", 10); Set(f, "Rank", rank); Set(context, "Current", f);
            Call(session, "Update", f, null, source, lane);
            var inputs = New("Inputs");
            Set(inputs, "Normal", 4d);
            Set(inputs, "Capacity", 80d);
            Call(session, "SetInputs", inputs);
            Call(session, "Publish", f, source, null, null, null, null, true, null, null);
        }
        void Check(string key, object expected)
        {
            var actual = properties["RE." + key]();
            if (!Equals(actual, expected)) throw new Exception(key + " returned " + actual);
        }
        Tick(60, 10, false);
        Check("AutoPit", true); Check("ClassRankState", "Current"); Check("ClassRank", 10); Check("PitPopup", false);
        Tick(61, null, true);
        Check("ClassRankState", "Held"); Check("ClassRank", -1); Check("PitPopup", true);
        foreach (string field in new[] { "Ahead.Position", "Behind.Position", "Leader.Position", "Bar1.Gap", "Bar1.Rank" })
            properties["RE." + field]();
        Call(session, "DismissPit");
        Check("PitPopup", false);
        Tick(62, 10, false);
        Check("ClassRankState", "Current"); Check("ClassRank", 10);
        ((StreamWriter)session.GetType().GetField("_trace", Flags).GetValue(session)).Dispose();
        var keys = new HashSet<string>();
        foreach (var line in File.ReadAllLines(path))
        {
            string[] cells = line.Split('\t');
            if (cells.Length != 14) throw new Exception("Trace width");
            keys.Add(cells[12]);
        }
        foreach (string key in new[] { "publish", "withdraw", "RE.AutoPit", "RE.ClassRankState", "RE.ClassRank",
            "RE.PitPopup", "act.DismissPit", "RE.Ahead.Position", "RE.Behind.Position", "RE.Leader.Position",
            "RE.Bar1.Gap", "RE.Bar1.Rank" })
            if (!keys.Contains(key)) throw new Exception("Absent trace " + key);
        Console.WriteLine("10 value checks and 12 trace keys passed");
    }
}
