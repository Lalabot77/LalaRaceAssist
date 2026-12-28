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
        bool valid = false, double fuel = 0, double target = 0, int indexed = -1, string message = null,
        string cell = null, object value = null, Dictionary<string, object> reference = null)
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
        if (cell != null) exp.Parameters["LalaLaunch.RE." + cell] = value;
        exp.Parameters["DataCorePlugin.GameData.PlayerClassPosition"] = rank;
        exp.Parameters["PlayerClassOpponentsCount"] = 14;
        exp.Parameters["LalaLaunch.RE.ClassRank"] = indexed;
        exp.Parameters["LalaLaunch.SessionType"] = 420;
        exp.Parameters["LalaLaunch.ActivityPhase"] = 10;
        exp.Parameters["GameRawData.Telemetry.SessionState"] = 4;
        exp.Parameters["LalaLaunch.Fuel.PitStopsRequiredByFuel"] = 1;
        exp.Parameters["LalaLaunch.MonitorSystem.Text"] = "FUEL HEALTH OK";
        if (reference != null)
            foreach (var entry in reference) exp.Parameters[entry.Key] = entry.Value;
        // Stub only the host helpers used by these expressions.
        exp.EvaluateFunction += (name, args) =>
        {
            if (name == "secondstotimespan") args.Result = TimeSpan.FromSeconds(Convert.ToDouble(args.Parameters[0].Evaluate()));
            if (name == "isnull") args.Result = args.Parameters[0].Evaluate() ?? args.Parameters[1].Evaluate();
            if (name == "format") args.Result = string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "{0:" + args.Parameters[1].Evaluate() + "}", args.Parameters[0].Evaluate());
        };
        return exp.Evaluate();
    }

    private static string Formula(string package, string member, string signature, bool exact = false)
    {
        string root = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Dash Files");
        using (var archive = ZipFile.OpenRead(Path.Combine(root, package + ".simhubdash")))
        using (var reader = new StreamReader(archive.GetEntry(package + "/" + member + ".djson").Open()))
            return JObject.Parse(reader.ReadToEnd()).Descendants().OfType<JProperty>()
                .Where(p => p.Name == "Expression" && p.Value.Type == JTokenType.String)
                .Select(p => (string)p.Value).Where(s => exact ? s == signature : s.Contains(signature)).Distinct().Single();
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

    private static void CheckReferences(string dash)
    {
        int checks = 0;
        var fields = new Dictionary<string, object>();
        void Expect(string source, object expected)
        {
            var value = Evaluate(source, reference: fields);
            if (!Equals(value, expected))
                throw new Exception($"H2H guard expected {expected}, got {value} from {source}");
            checks++;
        }
        foreach (var family in new[] { "Race", "Track" })
        {
            string widget = "h2h" + family.ToLowerInvariant();
            string root = "LalaLaunch.H2H" + family;
            string player = root + ".Player.LastLapSec";
            fields["DataCorePlugin.GameData.LastLapTime"] = TimeSpan.FromSeconds(95);
            string own = Formula(dash, widget, ",[DataCorePlugin.GameData.LastLapTime]");
            fields[player] = 0d;
            Expect(own, "--");
            fields[player] = 95d;
            Expect(own, TimeSpan.FromSeconds(95));
            foreach (var side in new[] { "Ahead", "Behind" })
            {
                string target = root + "." + side;
                string name = "LalaLaunch.RE.H2H" + family + "." + side + ".Name";
                fields[target + ".CarNumber"] = "11";
                fields[target + ".Valid"] = true;
                fields[name] = "Example";
                string cover = Formula(dash, widget, "isnull([" + target + ".CarNumber]");
                Expect(cover, false);
                fields[name] = null;
                Expect(cover, true);
                fields[name] = "Example";
                fields[target + ".Valid"] = false;
                Expect(cover, true);
                fields[target + ".Valid"] = true;
                string last = target + ".LastLapSec";
                string time = Formula(dash, widget, "secondstotimespan([" + last + "])");
                string delta = Formula(dash, widget, "-([" + target + ".LastLapDeltaToPlayerSec])");
                fields[target + ".LastLapDeltaToPlayerSec"] = 0d;
                fields[last] = 0d;
                Expect(time, "--");
                Expect(delta, "--");
                fields[last] = 95d;
                Expect(time, TimeSpan.FromSeconds(95));
                Expect(delta, 0d);
                fields[player] = 0d;
                Expect(delta, "--");
                fields[player] = 95d;
                fields[target + ".LastLapDeltaToPlayerSec"] = 0.5;
                Expect(delta, -0.5);
                string pos = target + ".PositionInClass";
                string rank = Formula(dash, widget, "isnull([" + pos + "]");
                fields[pos] = -1;
                Expect(rank, "--");
                fields[pos] = 3;
                Expect(rank, 3);
                Sectors(widget, target, -1);
            }
        }
        void Sectors(string member, string prefix, int sign)
        {
            for (int i = 1; i <= 6; i++)
            {
                string key = prefix + ".S" + i;
                string text = Formula(dash, member, key + "State]");
                fields[key + "DeltaSec"] = 0d;
                foreach (var state in new object[] { null, 0, 1 })
                {
                    fields[key + "State"] = state;
                    Expect(text, "--");
                }
                fields[key + "State"] = 2;
                Expect(text, 0d);
                fields[key + "DeltaSec"] = 0.125;
                Expect(text, sign * 0.125);
            }
        }
        foreach (var subject in new[] { "ProfileBest", "SessionBest" })
        {
            string prefix = "LalaLaunch.LapRef." + subject;
            string last = prefix + ".LapTimeSec";
            string time = Formula(dash, "h2hdelta", "secondstotimespan([" + last + "])");
            string visible = Formula(dash, "h2hdelta", "and isnull([" + prefix + ".Valid]");
            fields["LalaLaunch.LapRef.Player.LapTimeSec"] = 95d;
            fields["LalaLaunch.LapRef.Player.Valid"] = true;
            fields[prefix + ".Valid"] = false;
            fields[last] = 95d;
            Expect(time, "--");
            Expect(visible, false);
            fields[prefix + ".Valid"] = true;
            fields[last] = 0d;
            Expect(time, "--");
            Expect(visible, false);
            fields[last] = 95d;
            Expect(time, TimeSpan.FromSeconds(95));
            Expect(visible, true);
            Sectors("h2hdelta", "LalaLaunch.LapRef.Compare." + subject, 1);
        }
        Console.WriteLine($"PASS {checks} embedded Engineer H2H guard checks with simulated host functions");
    }

    internal static void Check()
    {
        CheckDriverGuards();
        const string rejoinPackage = "Lala-Race Engineer";
        string active = Formula(rejoinPackage, rejoinPackage, "changed(20000, [LalaLaunch.MsgCxPressed])");
        string host = Formula(rejoinPackage, rejoinPackage, "isnull([variable.RERejoinActive],false)", exact: true);
        string pad = Formula(rejoinPackage, rejoinPackage, "isnull([LalaLaunch.RE.PadActive],false) and not " + host, exact: true);
        foreach (bool driving in new[] { false, true })
        foreach (bool enabled in new[] { false, true })
        foreach (int reason in new[] { 0, 50, 51 })
        foreach (int since in new[] { 0, 19999, 20000, 20001 })
        {
            var inputs = new Dictionary<string, object> {
                ["LalaLaunch.RejoinAlertReasonCode"] = reason,
                ["LalaLaunch.OverlayDashShowRejoinAssist"] = enabled
            };
            // Simulate the host's changed() result. Do not implement a dashboard timer.
            var gate = active.Replace("changed(20000, [LalaLaunch.MsgCxPressed])", since < 20000 ? "true" : "false");
            inputs["variable.RERejoinActive"] = Evaluate(gate, driving: driving, reference: inputs);
            if (!Equals(Evaluate(host, reference: inputs), driving && enabled && reason > 50 && since >= 20000))
                throw new Exception("Rejoin visibility and masking");
            foreach (bool open in new[] { false, true })
            {
                inputs["LalaLaunch.RE.PadActive"] = open;
                if (!Equals(Evaluate(pad, reference: inputs), open && !(bool)inputs["variable.RERejoinActive"]))
                    throw new Exception("Keypad must yield to Rejoin");
            }
        }
        Console.WriteLine("PASS 48 Rejoin host states with simulated changed()");
        const string dash = "Lala-Race Engineer";
        CheckReferences(dash);
        void Cell(string key, string signature, object input, string expected)
        {
            string member = key.EndsWith(".ThreeDeltaSec", StringComparison.Ordinal)
                ? "Engineer" + key.Split('.')[0] : dash;
            string formula = Formula(dash, member, signature);
            if (!Equals(Evaluate(formula, cell: key, value: input), expected))
                throw new Exception("Engineer display mismatch for " + key);
        }
        const string lane = "if(isnull([LalaLaunch.RE.Lane],true)";
        Cell("Lane", lane, null, "--");
        Cell("Lane", lane, false, "OFF");
        Cell("Lane", lane, true, "ON");
        foreach (var key in new[] { "AirC", "TrackC" })
        {
            var signature = "format([LalaLaunch.RE." + key + "],'0.0')";
            Cell(key, signature, null, "--");
            Cell(key, signature, -4.5, "-4.5\u00b0C");
            Cell(key, signature, 0, "0.0\u00b0C");
        }
        foreach (var side in new[] { "Ahead", "Behind" })
        {
            var key = side + ".ThreeDeltaSec";
            var signature = "format([LalaLaunch.RE." + key + "],'+0.00;-0.00;0.00')+'s'";
            Cell(key, signature, null, "--");
            Cell(key, signature, 1.25, "+1.25s");
            Cell(key, signature, -1.25, "-1.25s");
            Cell(key, signature, 0, "0.00s");
        }
        Console.WriteLine("PASS 17 Engineer lane, weather and pace cases with simulated host functions");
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
        if (Environment.GetEnvironmentVariable("ENGINEER_LIST_NAMES") == "1")
            foreach (var name in fields.Keys.OrderBy(k => k, StringComparer.Ordinal))
                Console.WriteLine("PROPERTY LalaLaunch." + name);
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
                if (p.Name != "Expression") continue;
                if (value.Contains("return "))
                {
                    foreach (Match m in Regex.Matches(value, @"\$prop\(['""]LalaLaunch\.(RE\.[\w.]+)['""]\)"))
                    {
                        var name = m.Groups[1].Value;
                        if (!fields.ContainsKey(name)) throw new Exception("Unknown JS property " + name);
                        references.Add(name);
                    }
                    continue;
                }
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
