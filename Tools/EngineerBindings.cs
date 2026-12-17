using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using LaunchPlugin;
using Newtonsoft.Json.Linq;

internal static class EngineerBindings
{
    private static object Evaluate(string source, bool observer = false, bool driving = false, int rank = 0,
        bool valid = false, double fuel = 0, double target = 0, int indexed = -1, string message = null)
    {
        var exp = new NCalc.Expression(source, NCalc.EvaluateOptions.IgnoreCase);
        exp.Parameters["LalaLaunch.Fuel.ObserverUnavailable"] = observer;
        exp.Parameters["LalaLaunch.Fuel.Burn.TargetValid"] = valid;
        exp.Parameters["LalaLaunch.Fuel.Burn.Target"] = target;
        exp.Parameters["LalaLaunch.StrategyDash.Phase"] = 1;
        exp.Parameters["LalaLaunch.RE.Driving"] = driving;
        exp.Parameters["LalaLaunch.Fuel.Setup.FuelLevel"] = 42;
        exp.Parameters["Fuel"] = fuel;
        exp.Parameters["LalaLaunch.RE.Message"] = message;
        exp.Parameters["DataCorePlugin.GameData.PlayerClassPosition"] = rank;
        exp.Parameters["PlayerClassOpponentsCount"] = 14;
        exp.Parameters["LalaLaunch.RE.ClassRank"] = indexed;
        exp.Parameters["LalaLaunch.SessionType"] = 420;
        exp.Parameters["LalaLaunch.ActivityPhase"] = 10;
        exp.Parameters["GameRawData.Telemetry.SessionState"] = 4;
        exp.Parameters["LalaLaunch.Fuel.PitStopsRequiredByFuel"] = 1;
        exp.Parameters["LalaLaunch.MonitorSystem.Text"] = "FUEL HEALTH OK";
        // Stub only the host helpers used by these expressions.
        exp.EvaluateFunction += (name, args) =>
        {
            if (name == "isnull") args.Result = args.Parameters[0].Evaluate() ?? args.Parameters[1].Evaluate();
            if (name == "format") args.Result = string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "{0:" + args.Parameters[1].Evaluate() + "}", args.Parameters[0].Evaluate());
        };
        return exp.Evaluate();
    }

    private static string Formula(string package, string member, string signature)
    {
        string root = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Dash Files");
        using (var archive = ZipFile.OpenRead(Path.Combine(root, package + ".simhubdash")))
        using (var reader = new StreamReader(archive.GetEntry(package + "/" + member + ".djson").Open()))
            return JObject.Parse(reader.ReadToEnd()).Descendants().OfType<JProperty>()
                .Where(p => p.Name == "Expression" && p.Value.Type == JTokenType.String)
                .Select(p => (string)p.Value).Where(s => s.Contains(signature)).Distinct().Single();
    }

    private static void CheckDriverGuards()
    {
        const string strategy = "Lala-Strategy Dash";
        string rank = Formula("Lala-Driver Dash", "DashMain", "if(isnull([DataCorePlugin.GameData.PlayerClassPosition],0)>0");
        string fuel = Formula(strategy, strategy, "and [Fuel]=0");
        string target = Formula(strategy, strategy, "or not isnull([LalaLaunch.Fuel.Burn.TargetValid]");
        string grid = Formula(strategy, strategy, "false and ([LalaLaunch.StrategyDash.Phase]<2)");
        if (!Equals(Evaluate(rank, rank: 2), "P2/14") || !Equals(Evaluate(rank), "--") || !Equals(Evaluate(rank, rank: -1), "--"))
            throw new Exception("Driver rank guard");
        if (!Equals(Evaluate(target, observer: true, valid: true, target: 3), "--") ||
            !Equals(Evaluate(target, driving: true), "--") || !Equals(Evaluate(target, valid: true, target: 3), "3.00"))
            throw new Exception("Burn target guard");
        if (!Equals(Evaluate(fuel, observer: true, fuel: 12), "--") ||
            !Equals(Evaluate(fuel), "42*") || !Equals(Evaluate(fuel, driving: true), 0.0) ||
            !Equals(Evaluate(fuel, driving: true, fuel: 12), 12.0))
            throw new Exception("Fuel display guard");
        if (!Equals(Evaluate(grid), true) || !Equals(Evaluate(grid, observer: true), false))
            throw new Exception("Strategy pre-grid guard");
        const string driver = "Lala-Driver Dash";
        string pre = Formula(driver, driver, "false and ([LalaLaunch.SessionType]>399)");
        string garage = Formula(driver, driver, "false and ([LalaLaunch.ActivityPhase] == 10)");
        string stops = Formula(strategy, strategy, "1* Stint");
        string monitor = Formula(strategy, strategy, "='FUEL HEALTH OK'");
        foreach (string route in new[] { pre, garage })
            if (!Equals(Evaluate(route), true) || !Equals(Evaluate(route, observer: true), false))
                throw new Exception("Driver pre-race routing");
        if (!Equals(Evaluate(stops), "2 Stints") || !Equals(Evaluate(stops, observer: true), "--") ||
            !Equals(Evaluate(monitor), "FUEL HEALTH OK") || !Equals(Evaluate(monitor, observer: true), "--"))
            throw new Exception("Strategy rail or fuel health guard");
        if (!Equals(Evaluate(rank, observer: true, rank: 2), "--") ||
            !Equals(Evaluate(rank, observer: true, rank: 2, indexed: 3), "--") ||
            !Equals(Evaluate(rank, observer: true, rank: 2, indexed: 2), "P2/14"))
            throw new Exception("Observer Timing requires current matching rank");
        Console.WriteLine("PASS 23 packaged Driver and Strategy expression cases with simulated host functions");
    }

    internal static void Check()
    {
        CheckDriverGuards();
        const string dash = "Lala-Race Engineer";
        string header = Formula(dash, dash, "RE.Message],'')=''");
        string mask = Formula(dash, dash, "RE.Message],'')<>''");
        foreach (var msg in new[] { "P3 GT 0.1s", "", null, "BOX THIS LAP" })
        {
            bool visible = !string.IsNullOrEmpty(msg);
            if (!Equals(Evaluate(mask, message: msg), visible) || !Equals(Evaluate(header, message: msg), !visible))
                throw new Exception("Alert and navigation overlap at message boundary");
        }
        Console.WriteLine("PASS packaged mask and header arbitration for active, expired, missing and replaced messages");
        var root = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Dash Files");
        var fields = new Dictionary<string, Func<object>> { ["RE.AutoPit"] = () => false };
        new EngineerContext().Register(fields.Add);
        new EngineerSession().Register(fields.Add);
        var actions = new HashSet<string>(EngineerSession.LocalActions) { "Acknowledge", "DismissPit", "TrafficScale" };
        var actual = new HashSet<string>();
        var formulas = new HashSet<string>();
        var references = new HashSet<string>();
        foreach (var package in new[] { "Lala-Race Engineer", "Lala-Strategy Dash" })
        using (var archive = ZipFile.OpenRead(Path.Combine(root, package + ".simhubdash")))
        {
            foreach (var page in archive.Entries.Where(e => e.Name.EndsWith(".djson") &&
                (package == "Lala-Race Engineer" || e.Name == package + ".djson")))
            using (var reader = new StreamReader(page.Open()))
            foreach (var p in JObject.Parse(reader.ReadToEnd()).Descendants().OfType<JProperty>())
            {
                if (p.Value.Type != JTokenType.String) continue;
                string value = (string)p.Value;
                const string prefix = "LalaLaunch.RE.";
                if (!value.Contains(prefix)) continue;
                if (p.Name == "TriggerAction")
                {
                    if (!value.StartsWith(prefix, StringComparison.Ordinal) || !actions.Contains(value.Substring(prefix.Length)))
                        throw new Exception("Unknown local action " + value);
                    actual.Add(value);
                }
                if (p.Name != "Expression" || value.Contains("return ")) continue;
                foreach (Match m in Regex.Matches(value, @"\[LalaLaunch\.(RE\.[^\]]+)\]"))
                {
                    string field = m.Groups[1].Value;
                    if (!fields.ContainsKey(field)) throw new Exception("Unknown property " + field);
                    references.Add(field);
                }
                if (!formulas.Add(value)) continue;
                var expression = new NCalc.Expression(value);
                if (expression.HasErrors()) throw new Exception(expression.Error + " in " + value);
            }
        }
        if (actual.Count == 0 || references.Count == 0 || formulas.Count == 0) throw new Exception("No Engineer bindings");
        Console.WriteLine($"PASS {references.Count} referenced properties, {actual.Count} local actions and {formulas.Count} NCalc expressions");
    }
}
