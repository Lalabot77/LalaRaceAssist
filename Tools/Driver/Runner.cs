using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using LaunchPlugin;

internal static class Runner
{
#if ISOLATED
    const string Mode = "SOURCE-BASED EXECUTION";
#else
    const string Mode = "PRODUCTION EXECUTION";
#endif
    static int failures;
    internal static string[] Rows;

    static void Report(string mode, string id, string status, string detail)
    {
        if (status == "FAIL" || status == "XPASS") failures++;
        Console.WriteLine("{0}\t{1}\t{2}\t{3}", mode, id, status,
            detail.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' '));
    }

    internal static void Case(string id, Action run, string mode = Mode)
    {
        try
        {
#if ISOLATED
            LaunchPlugin.DateTime.Start();
#endif
            run();
            Report(mode, id, "PASS", "");
        }
        catch (Exception ex) { Report(mode, id, "FAIL", ex.GetBaseException().Message); }
    }

    internal static void Equal(object expected, object actual, string label = "")
    {
        if (!object.Equals(expected, actual))
            throw new Exception(label + " expected [" + expected + "] got [" + actual + "]");
    }

#if ISOLATED
    internal static void Demotion(ThreatLevel from, ThreatLevel to, Func<ThreatLevel> sample)
    {
        string id = "R942." + from + "." + to;
        try
        {
            LaunchPlugin.DateTime.Start();
            var actual = sample();
            string result = actual == to ? "KNOWN" : actual == from ? "XPASS" : "FAIL";
            Report(Mode, id, result, "#942 first lower sample +10ms, actual " + actual +
                ", prior " + from + ((int)from - (int)to == 1 ? " expected held" : " bypass probe, skipped-level policy open"));
        }
        catch (Exception ex) { Report(Mode, id, "FAIL", ex.GetBaseException().Message); }
    }
#endif

    static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
#if !ISOLATED
        AppDomain.CurrentDomain.AssemblyResolve += (sender, e) =>
        {
            string file = Path.Combine(args[2], new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(file) ? Assembly.LoadFrom(file) : null;
        };
#endif
        string suite = args[0];
        Console.WriteLine("category\tid\tstatus\tdetail");
        if (suite == "monitor" || suite == "all")
        {
            Rows = File.ReadAllLines(args[1]);
            Case("M.catalogue", Catalogue, "STATIC CONTRACT");
            Case("M.output", Output);
            Case("M.toggle", Toggle);
#if ISOLATED
            MonitorFixture.Run();
#else
            Report("SOURCE-BASED EXECUTION", "M.policy", "SKIP", "Run isolated LalaLaunch members via Python");
#endif
        }
        if (suite == "rejoin" || suite == "all")
        {
#if ISOLATED
            RejoinCases.Run();
#else
            Report("SOURCE-BASED EXECUTION", "R.*", "SKIP", "Run synthetic host and clocks via Python");
#endif
        }
        if (suite == "shift" || suite == "all") ShiftCases.Run();
        if (suite == "pit" || suite == "all")
        {
            Case("P.service", Service);
            Case("P.bounds", Bounds);
        }
#if !ISOLATED
        if (suite == "rejoin") return 2;
#endif
        return failures > 0 ? 1 : 0;
    }

    // The first four catalogue columns contain no quoted commas.
    static void Catalogue()
    {
        string[] labels = { "0MONITOR OFF", "1MONITOR READY", "1FUEL HEALTH OK", "2CHECK FUEL DATA",
            "6FUEL DATA RECOVERED", "5FUEL DATA FAULT", "3REFUEL OFF", "4REFUEL OFF", "3MFD FUEL LOW",
            "4MFD FUEL LOW", "4EXIT FUEL SHORT", "3BASELINE SHORT", "4BASELINE SHORT",
            "3OPPONENT DATA UNRELIABLE", "3TRAFFIC DATA UNRELIABLE", "2H2H DATA UNRELIABLE",
            "2LAUNCH ACTIVE TOO LONG", "2REJOIN ACTIVE TOO LONG", "2FUEL PROJECTION STALE",
            "2FUEL MODEL STALE", "2FUEL LEARNING STALE" };
        Equal(labels.Length + 1, Rows.Length);
        var remaining = new System.Collections.Generic.List<string>(labels);
        for (int i = 1; i < Rows.Length; i++)
        {
            string[] row = Rows[i].Split(',');
            Equal(true, remaining.Remove(row[0] + row[2]), Rows[i]);
            Equal("OFF OK WATCH CAUTION WARNING FAULT RECOVERED".Split(' ')[int.Parse(row[0])], row[1]);
        }
    }

    // Internal type in the Release DLL. Use the same access path for both builds.
    sealed class Display
    {
        readonly Type type = typeof(PitServiceTimeModel).Assembly.GetType("LaunchPlugin.MonitorSystem", true);
        readonly object owner;
        public Display() { owner = Activator.CreateInstance(type); }
        public void Check(string name, object value) => Equal(value, type.GetProperty(name).GetValue(owner), name);
        public object Enable(bool enabled) => type.GetMethod("SetEnabled").Invoke(owner, new object[] { enabled });
        public object Publish(int code, string text)
        {
            var method = type.GetMethod("Publish");
            var severity = Enum.ToObject(method.GetParameters()[0].ParameterType, code);
            return method.Invoke(owner, new object[] { severity, text });
        }
    }

    static void Output()
    {
        string[] bg = { "#202020", "#0B5D1E", "#F0A000", "#F0A000", "#FF0000", "#FF0000", "#007C91" };
        string[] fg = { "#C0C0C0", "#FFFFFF", "#000000", "#000000", "#FFFF00", "#FFFF00", "#FFFFFF" };
        for (int i = 1; i < Rows.Length; i++)
        {
            var d = new Display();
            var row = Rows[i].Split(',');
            int code = int.Parse(row[0]);
            string text = row[2];
            Equal(text != "MONITOR READY", d.Publish(code, " " + text + " "), text);
            Equal(false, d.Publish(code, text), text);
            d.Check("DisplayText", text);
            d.Check("Enum", code);
            d.Check("IsEnabled", code != 0);
            d.Check("StateText", code == 0 ? "OFF" : "ON");
            d.Check("BackgroundColour", bg[code]);
            d.Check("TextColour", fg[code]);
            d.Check("IsFuelDataCheckActive", text == "CHECK FUEL DATA");
            d.Check("IsFuelHealthAlertActive", text == "CHECK FUEL DATA" || text == "FUEL DATA FAULT");
            d.Check("IsPhase2BPitWarningActive", row[3] == "FuelPitStop");
            d.Check("IsBaselineFuelWarningActive", row[3] == "BaselineFuel");
            d.Check("IsMonitorPitWarningActive", row[3] == "FuelPitStop" || row[3] == "BaselineFuel");
            d.Check("IsCarOppH2HHealthWarningActive", row[3] == "CarOppH2H");
            d.Check("IsStaleHealthWarningActive", row[4] == "StaleState");
        }
    }

    static void Toggle()
    {
        var d = new Display();
        d.Check("DisplayText", "MONITOR READY");
        Equal(true, d.Publish(3, "REFUEL OFF"));
        Equal(true, d.Publish(4, "REFUEL OFF"));
        Equal(true, d.Publish(2, "CHECK FUEL DATA"));
        d.Check("IsMonitorPitWarningActive", false);
        Equal(true, d.Enable(false));
        Equal(false, d.Publish(5, "FUEL DATA FAULT"));
        d.Check("IsFuelHealthAlertActive", false);
        d.Check("DisplayText", "MONITOR OFF");
        Equal(true, d.Enable(true));
        Equal(false, d.Publish(1, " "));
        d.Check("Enum", 1);
        d.Check("DisplayText", "MONITOR READY");
    }

    static void Service()
    {
        var seq = PitServiceTimeModel.Calculate(PitServiceRegulation.DefaultSequential, 40, 2, 30, 1, 50);
        Equal(51d, seq.ServiceSecondsWithOverhead);
        var imsa = PitServiceTimeModel.Calculate(PitServiceRegulation.ImsaSimultaneous, 40, 2, 30, 1, 50);
        Equal(31d, imsa.ServiceSecondsWithOverhead);
        var nec = PitServiceTimeModel.Calculate(PitServiceRegulation.NecSimultaneous, 40, 2, 30, 1, 50);
        Equal(1d, nec.EffectiveRefuelRateLps);
        Equal(41d, nec.ServiceSecondsWithOverhead);
        Equal(41d, PitServiceTimeModel.CalculateFromFuelSeconds(nec.Regulation, 40, 1, 30, 1, 50).ServiceSecondsWithOverhead);
    }

    static void Bounds()
    {
        var invalid = PitServiceTimeModel.Calculate((PitServiceRegulation)99, 40, 0, double.NaN, -1, 50);
        Equal(PitServiceRegulation.DefaultSequential, invalid.Regulation);
        Equal(0d, invalid.ServiceSecondsWithOverhead);
        Equal(20d, PitServiceTimeModel.NormalizeNecRefuelRatePercent(1));
        Equal(120d, PitServiceTimeModel.NormalizeNecRefuelRatePercent(121));
        Equal(100d, PitServiceTimeModel.NormalizeNecRefuelRatePercent(double.PositiveInfinity));
    }
}
