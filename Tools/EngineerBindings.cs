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
    internal static void Check()
    {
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
            var page = archive.GetEntry(package + "/" + package + ".djson");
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
