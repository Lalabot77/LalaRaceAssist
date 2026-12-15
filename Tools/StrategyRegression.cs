// Build separately from LaunchPlugin.sln. Run the resulting console program in a fresh process.
using LaunchPlugin;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

internal static class StrategyRegression
{
    private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
    private static int passed;

    private static void Set(object obj, string name, object value)
    {
        var field = obj.GetType().GetField(name, Private);
        if (field == null) throw new MissingFieldException(name);
        field.SetValue(obj, value);
    }

    private static void Check(bool ok, string label)
    {
        if (!ok) throw new InvalidOperationException(label);
        ++passed;
    }

    [STAThread]
    private static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string host = Path.GetFullPath(args[0]);
        AppDomain.CurrentDomain.AssemblyResolve += (sender, e) =>
        {
            string path = Path.Combine(host, new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        try
        {
            bool timedOnly = args.Length > 1 && args[1] == "--timed-only";
            string root = RedirectStorage();
            if (!timedOnly) Run(root);
            int original = passed;
            CheckTimedControls(timedOnly);
            int timed = passed - original;
            if (timedOnly)
            {
                Console.WriteLine("PASS {0} timed compatibility checks", timed);
                return 0;
            }
            CheckStints();
            Console.WriteLine("PASS {0} checks ({1} original, {2} stint, {3} timed)", passed, original, passed - original - timed, timed);
            CheckMinimumStops();
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    private static string RedirectStorage()
    {
        // Redirect storage before calling any plugin path or loading any fixtures.
        string root = Path.Combine(Path.GetTempPath(), "LalaTests-" + Guid.NewGuid());
        typeof(PluginStorage).GetField("_commonBase", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, root);
        return root;
    }

    private static void Run(string root)
    {
        string file = RacePresetStore.GetFilePath();
        Check(file == Path.Combine(root, "LalaPlugin", "RacePresets.json"), "test root");
        try
        {
            var rows = new[] {
                @"{""PreRaceMode"":0,""MandatoryStopRequired"":false}",
                @"{""MandatoryStopRequired"":false,""PreRaceMode"":0}",
                @"{""PreRaceMode"":1,""PitStrategyMode"":2}",
                @"{""PreRaceMode"":3,""MandatoryStopRequired"":true}",
                @"{""MandatoryStopRequired"":true}",
                @"{""MandatoryStopRequired"":false}",
                @"{""PitStrategyMode"":0}"
            };
            int[] expected = { 0, 0, 1, 3, 1, 2, 0 };
            for (int i = 0; i < rows.Length; ++i)
            {
                string list = "[" + rows[i] + "]";
                foreach (string json in new[] { list, "{\"Presets\":" + list + "}" })
                {
                    File.WriteAllText(file, json);
                    var presets = RacePresetStore.LoadAll();
                    Check(presets.Count == 1 && presets[0].PreRaceMode == expected[i], json);
                    Check(File.ReadAllText(file) == json, "load changed file");
                }
            }
        }
        finally
        {
            File.Delete(file);
            Directory.Delete(Path.GetDirectoryName(file));
            Directory.Delete(root);
        }

        var converter = new PlannerSourceConverter();
        foreach (var source in new[] { "Live avg (dry)", "Live max (detected)", "Live save (wet)" })
            Check((bool)converter.Convert(source, typeof(bool), "LiveFuel", null), source);
        foreach (var source in new[] { "Waiting for live or profile fuel data", "SimHub computed", "Profile avg (dry)", "Manual" })
            Check(!(bool)converter.Convert(source, typeof(bool), "LiveFuel", null), source);

        foreach (var input in new[] { "0.0 s (live)", "1:40.123 (live)", "1.0 s (profile)", "Waiting for live or profile pace" })
        {
            string suffix = (string)converter.Convert(input, typeof(string), "Suffix", null);
            Check(suffix == (input.Contains("(live)") ? " (live)" : ""), "suffix " + input);
            Check((string)converter.Convert(input, typeof(string), null, null) + suffix == input, "text " + input);
        }

        // Inert owners for these calculation paths only. Skip devices, timers and plugin initialization.
        var owner = (LalaLaunch)FormatterServices.GetUninitializedObject(typeof(LalaLaunch));
        var profiles = (ProfilesManagerViewModel)FormatterServices.GetUninitializedObject(typeof(ProfilesManagerViewModel));
        profiles.CarProfiles = new ObservableCollection<CarProfile>();
        Set(owner, "<ProfilesViewModel>k__BackingField", profiles);
        var p = (FuelCalcs)FormatterServices.GetUninitializedObject(typeof(FuelCalcs));
        Set(p, "_plugin", owner);
        Set(p, "_planningMode", FuelCalcs.PlanningMode.Manual);
        Set(p, "_planningSourceMode", FuelCalcs.PlanningSourceMode.Profile);
        Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.LapLimited);
        Set(p, "_raceLaps", 10d);
        Set(p, "_estimatedLapTime", "1:40.000");
        Set(p, "_fuelPerLap", 3d);
        Set(p, "_maxFuelOverride", 30d);
        Set(p, "_refuelRate", 2d);
        bool notified = false;
        p.PropertyChanged += (sender, e) => { if (e.PropertyName == "IsPitstopRequired") notified = true; };
        foreach (int laps in new[] { 10, 11, 21, 19, 20 })
        {
            Set(p, "_raceLaps", (double)laps);
            p.CalculateStrategy();
            Check(p.RequiredPitStops == (laps - 1) / 10, "stops " + laps);
            Check(p.TotalFuelNeeded == laps * 3 && p.FirstStintFuel == 30, "fuel " + laps);
            Check(StintSum(p) == laps, "whole stints " + laps);
        }
        Set(p, "_formationLapFuelLiters", 1d);
        Set(p, "_isContingencyInLaps", true);
        Set(p, "_contingencyValue", 1d);
        Set(p, "_raceLaps", 11d);
        p.CalculateStrategy();
        Check(p.TotalFuelNeeded == 37 && p.PlannerNextAddLitres == 7, "formation + extra lap once");
        Set(p, "_isContingencyInLaps", false);
        Set(p, "_contingencyValue", 3d);
        p.CalculateStrategy();
        Check(p.TotalFuelNeeded == 37 && p.PlannerNextAddLitres == 7, "litres equivalent");
        foreach (var invalid in new[] { "_fuelPerLap", "_raceLaps" })
        {
            p.CalculateStrategy();
            Check(p.FirstStopTimeLoss > 0 && p.IsPitstopRequired, "valid required stop");
            notified = false;
            Set(p, invalid, 0d);
            p.CalculateStrategy();
            Check(notified && !p.IsPitstopRequired && p.FirstStopTimeLoss == 0 && p.TotalFuelNeeded == 0, "invalidate " + invalid);
            Set(p, invalid, invalid == "_fuelPerLap" ? 3d : 11d);
        }
        Set(p, "_formationLapFuelLiters", 0d);
        Set(p, "_contingencyValue", 0d);
        Set(p, "_fuelSaveTarget", 0.30d);
        Set(p, "_timeLossPerLapOfFuelSave", "0:00.250");
        p.CalculateStrategy();
        Check(p.StopsSaved == 1 && p.TotalTimeDifference == "+0:01.250", "save simulator " + p.TotalTimeDifference);
        Set(p, "_fuelSaveTarget", 0d);
        Set(p, "_timeLossPerLapOfFuelSave", "0:00.000");
        Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.TimeLimited);
        Set(p, "_maxFuelOverride", 75d);
        Set(p, "_raceMinutes", 20d);
        p.CalculateStrategy();
        Check(p.TotalFuelNeeded == 36 && p.StrategyDriverExtraSecondsAfterZero == 0, "exact multiple");
        Check(p.StopsSaved == 0 && p.TotalTimeDifference == "+0:00.000", "identical strategies");

        // Observations only. Avoid making known projection questions into acceptance criteria.
        foreach (double minutes in new[] { 19.99, 20.01 })
        {
            Set(p, "_raceMinutes", minutes);
            p.CalculateStrategy();
            Console.WriteLine("OBS {0:F1}s clock, {1} displayed laps, {2:F3} L, {3:F1}s driver after zero",
                minutes * 60, StintSum(p), p.TotalFuelNeeded, p.StrategyDriverExtraSecondsAfterZero);
        }
        Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.LapLimited);
        Set(p, "_maxFuelOverride", 30d);
        Set(p, "_fuelPerLap", 3.1d);

        Set(p, "_planningSourceMode", FuelCalcs.PlanningSourceMode.LiveSnapshot);
        Set(p, "_isLiveSessionActive", true);
        Set(p, "_hasStoredLeaderDelta", true);
        Set(p, "_storedLeaderDeltaSeconds", 3d);
        Set(p, "_hasLiveLeaderDelta", true);
        Set(p, "_liveLeaderDeltaSeconds", 0d);
        Check(p.LivePaceVersusLeaderDisplay == "0.0 s (live)", "zero live leader");
        Set(p, "_hasLiveLeaderDelta", false);
        Check(p.LivePaceVersusLeaderDisplay == "3.0 s (profile)", "stored leader");
        Set(owner, "<LiveFuelPerLap_StableSource>k__BackingField", "Live");
        Set(p, "_liveDryFuelAvg", 3d);
        Set(p, "_liveDryFuelMin", 2.9d);
        Set(p, "_liveDryFuelMax", 3.2d);
        var resolve = typeof(FuelCalcs).GetMethod("ResolveFuelChoice", Private);
        var basis = resolve.GetParameters()[0].ParameterType;
        int index = 0;
        foreach (string name in new[] { "Average", "Eco", "Max" })
        {
            object choice = Enum.Parse(basis, name);
            var pair = ((double? value, string source))resolve.Invoke(p, new[] { choice });
            Check(pair.value == new[] { 3d, 2.9d, 3.2d }[index++] && pair.source.StartsWith("Live "), name);
            Set(p, "_selectedFuelChoiceBasis", choice);
            Set(owner, "<LiveFuelPerLap_StableSource>k__BackingField", "Profile");
            var fallback = ((double? value, string source))resolve.Invoke(p, new[] { choice });
            Check(fallback.source == null || !fallback.source.StartsWith("Live "), name + " lost authority");
            Set(owner, "<LiveFuelPerLap_StableSource>k__BackingField", "Live");
        }
        Check(p.IsLiveMaxFuelChoiceActive, "MAX basis before reset");
        Set(p, "_hasLiveLeaderDelta", true);
        var avgChoice = new[] { Enum.Parse(basis, "Average") };
        foreach (bool wet in new[] { true, false })
        {
            Set(p, "_selectedTrackCondition", wet ? FuelCalcs.TrackCondition.Wet : FuelCalcs.TrackCondition.Dry);
            string field = wet ? "_liveWetFuelAvg" : "_liveDryFuelAvg";
            Set(p, field, 0d);
            Set(p, "<LiveFuelPerLap>k__BackingField", 3.294d);
            var pending = ((double? value, string source))resolve.Invoke(p, avgChoice);
            Check(pending.value == 3.294 && pending.source == (wet ? "Fallback live avg (wet pending)" :
                "Fallback live avg (dry pending)"), "preserve fallback");
            Check(!(bool)converter.Convert(pending.source, typeof(bool), "LiveFuel", null), "neutral fallback");
            Set(p, field, 3.10d);
            var learned = ((double? value, string source))resolve.Invoke(p, avgChoice);
            Check(learned.value == 3.10 && learned.source == (wet ? "Live avg (wet)" : "Live avg (dry)"), "matching window");
            Check((bool)converter.Convert(learned.source, typeof(bool), "LiveFuel", null), "green matching sample");
        }
        typeof(FuelCalcs).GetMethod("ResetSnapshotDisplays", Private).Invoke(p, null);
        Check(!p.IsLiveSessionActive && p.IsLiveMaxFuelChoiceActive, "basis on reset");
        Check(p.LivePaceVersusLeaderDisplay != "0.0 s (live)", "delta cleared");
        foreach (string field in new[] { "_liveDryFuelAvg", "_liveWetFuelAvg", "_liveDryFuelMin", "_liveDryFuelMax" })
            Check((double)typeof(FuelCalcs).GetField(field, Private).GetValue(p) == 0, "clear " + field);
    }

    private static FuelCalcs Plan(double laps, double burn, double reserve = 0, double formation = 0,
        double tank = 30, bool reserveLaps = false, PitServiceRegulation regulation = PitServiceRegulation.DefaultSequential,
        double tyres = 0, double saving = 0, int intent = 1)
    {
        var owner = (LalaLaunch)FormatterServices.GetUninitializedObject(typeof(LalaLaunch));
        var profiles = (ProfilesManagerViewModel)FormatterServices.GetUninitializedObject(typeof(ProfilesManagerViewModel));
        profiles.CarProfiles = new ObservableCollection<CarProfile>();
        Set(owner, "<ProfilesViewModel>k__BackingField", profiles);
        var p = (FuelCalcs)FormatterServices.GetUninitializedObject(typeof(FuelCalcs));
        Set(p, "_plugin", owner);
        Set(p, "_planningMode", FuelCalcs.PlanningMode.Manual);
        Set(p, "_planningSourceMode", FuelCalcs.PlanningSourceMode.Profile);
        Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.LapLimited);
        Set(p, "_estimatedLapTime", "1:40.000");
        Set(p, "_raceLaps", laps);
        Set(p, "_fuelPerLap", burn);
        Set(p, "_maxFuelOverride", tank);
        Set(p, "_refuelRate", 2d);
        Set(p, "_formationLapFuelLiters", formation);
        Set(p, "_contingencyValue", reserve);
        Set(p, "_isContingencyInLaps", reserveLaps);
        Set(p, "_selectedPitServiceRegulation", regulation);
        Set(p, "_strategyTyresExpected", tyres > 0);
        Set(p, "_tireChangeTime", tyres);
        Set(p, "_fuelSaveTarget", saving);
        Set(p, "_selectedPreRaceMode", intent);
        if (regulation == PitServiceRegulation.NecSimultaneous)
            Set(p, "_selectedCarProfile", new CarProfile { NecRefuelRatePercent = 50 });
        p.CalculateStrategy();
        return p;
    }

    // Compatibility with d54ccbf only. These controls do not settle #883 or #884.
    private static void CheckTimedControls(bool verbose)
    {
        var controls = new[] {
            (rule: PitServiceRegulation.DefaultSequential, first: 39.45, shortDelta: "+0:02.150", longDelta: "+0:32.261"),
            (rule: PitServiceRegulation.ImsaSimultaneous, first: 29.45, shortDelta: "+0:05.550", longDelta: "+0:32.571"),
            (rule: PitServiceRegulation.NecSimultaneous, first: 43.90, shortDelta: "+0:01.200", longDelta: "+0:28.100")
        };
        foreach (var control in controls)
        foreach (bool fractional in new[] { false, true })
        {
            var rule = control.rule;
            var p = Plan(10, 3.1, reserve: fractional ? 0.5 : 2, formation: 1,
                reserveLaps: fractional, regulation: rule, tyres: 10, saving: 0.3);
            Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.TimeLimited);
            Set(p, "_raceMinutes", fractional ? 60.5d : 37.5d);
            Set(p, "_pitLaneTimeLoss", 15d);
            Set(p, "_leaderDeltaSeconds", fractional ? 5d : 0d);
            Set(p, "_timeLossPerLapOfFuelSave", fractional ? "0:01.000" : "0:00.250");
            p.CalculateStrategy();
            if (verbose)
            {
                Console.WriteLine($"{rule} fractional={fractional} fuel={p.TotalFuelNeeded:R} start={p.FirstStintFuel:R} " +
                    $"stops={p.RequiredPitStops} add={p.PlannerNextAddLitres:R} loss={p.FirstStopTimeLoss:R} " +
                    $"leader={p.StrategyLeaderExtraSecondsAfterZero:R} driver={p.StrategyDriverExtraSecondsAfterZero:R} " +
                    $"saved={p.StopsSaved} delta={p.TotalTimeDifference} lapped={p.LastLapsLappedExpected}");
                Console.WriteLine(p.StintBreakdown);
            }
            string label = rule + (fractional ? " 60.5 min" : " 37.5 min");
            Check(!p.IsValidationMessageVisible && p.RequiredPitStops == (fractional ? 3 : 2)
                && StintSum(p) == (fractional ? 36 : 22), label + " distance");
            Check(Math.Abs(p.TotalFuelNeeded - (fractional ? 115.45526315789473 : 71.2)) < 1e-9
                && p.FirstStintFuel == 30 && Math.Abs(p.PlannerNextAddLitres - 28.9) < 1e-9, label + " fuel");
            Check(Math.Abs(p.FirstStopTimeLoss - control.first) < 1e-9, label + " service");
            Check(Math.Abs(p.StrategyLeaderExtraSecondsAfterZero - (fractional ? 75 : 50)) < 1e-9
                && Math.Abs(p.StrategyDriverExtraSecondsAfterZero - (fractional ? 42.105263157894512 : 0)) < 1e-9,
                label + " after zero");
            Check(p.StopsSaved == 0 && p.TotalTimeDifference == (fractional ? control.longDelta : control.shortDelta),
                label + " comparison");
            // #909 tracks the legacy mismatch and stale value. Keep them visible until separately approved.
            Check(p.LastLapsLappedExpected == (fractional ? 2 : 0) &&
                Regex.Matches(p.StintBreakdown, "LAPPED:").Count == (fractional ? 1 : 0), label + " lapping");
            Set(p, "_fuelPerLap", 0d);
            p.CalculateStrategy();
            Check(p.IsValidationMessageVisible && p.LastLapsLappedExpected == (fractional ? 2 : 0), label + " invalidation");
        }
    }

    private static void CheckStints()
    {
        var shortPlan = Plan(19, 3.1);
        var excess = Plan(21, 3.1);
        decimal supplied = (decimal)excess.FirstStintFuel;
        foreach (Match m in Regex.Matches(excess.StintBreakdown, @"Add ([\d.]+) litres"))
            supplied += decimal.Parse(m.Groups[1].Value);
        Console.WriteLine("19-lap coverage {0}, 21-lap supply {1} L", StintSum(shortPlan), supplied);
        Check(supplied == 65.1m, "excess supply");
        Check(StintSum(shortPlan) == 19, "missing lap");

        Ledger(Plan(10, 3), 3m, "10", "");
        Ledger(Plan(11, 3), 3m, "10+1", "3");
        Ledger(Plan(19, 3), 3m, "10+9", "27");
        Ledger(Plan(20, 3), 3m, "10+10", "30");
        Ledger(Plan(21, 3), 3m, "10+10+1", "30,3");
        Ledger(shortPlan, 3.1m, "9+9+1", "27.9,1");
        Ledger(excess, 3.1m, "9+9+3", "27.9,7.2");
        Ledger(Plan(10, 2.999), 2.999m, "10", "");
        Ledger(Plan(10, 3.001), 3.001m, "9+1", "0.01");
        Ledger(Plan(11, 3, 3, 1), 3m, "9+2", "7", 3, 1);
        Ledger(Plan(11, 3, 1, 1, reserveLaps: true), 3m, "9+2", "7", 3, 1);
        Ledger(Plan(19, 3, 6), 3m, "10+5+4", "30,3", 6);
        Ledger(Plan(18, 3, 9), 3m, "10+4+4", "30,3", 9);
        Ledger(Plan(19, 3, 24), 3m, "10+7+2", "30,21", 24);
        Ledger(Plan(10, 3, 3), 3m, "5+5", "3", 3);
        Ledger(Plan(11, 3, 27), 3m, "10+1", "30", 27);
        Ledger(Plan(9, 3, 3, 1), 3m, "5+4", "1", 3, 1);
        Ledger(Plan(28, 3.1), 3.1m, "9+9+9+1", "27.9,27.9,1");
        Ledger(Plan(27, 3.1), 3.1m, "9+9+9", "27.9,25.8");
        Ledger(Plan(19, 3.1, 3.1), 3.1m, "9+9+1", "27.9,4.1", 3.1m);
        Ledger(Plan(10, 3, formation: 27), 3m, "1+9", "27", formation: 27);
        Ledger(Plan(8, 3, 3, 1), 3m, "8", "", 3, 1);
        Ledger(Plan(2, 3, tank: 3), 3m, "1+1", "3", tank: 3);
        Ledger(Plan(2, 3, intent: 2), 3m, "2", ""); // Intent does not force a stop.
        Ledger(Plan(10, 3, tank: 29.99), 3m, "9+1", "0.01", tank: 29.99m);
        Ledger(Plan(20, 2.9, tank: 29), 2.9m, "10+10", "29", tank: 29);

        foreach (var invalid in new[] { Plan(3, 3, tank: 2.999), Plan(11, 3, 27.001),
            Plan(11, 3, formation: 27.001), Plan(10.5, 3), Plan(1, 3, 1, 27) })
            Check(invalid.IsValidationMessageVisible && invalid.TotalFuelNeeded == 0 &&
                invalid.RequiredPitStops == 0 && invalid.FirstStopTimeLoss == 0 &&
                invalid.PlannerNextAddLitres == 0 && invalid.FirstStintFuel == 0 &&
                invalid.StintBreakdown == "" && invalid.TotalTimeDifference == "N/A", "infeasible plan");
        Set(shortPlan, "_raceLaps", 19.5);
        shortPlan.CalculateStrategy();
        Check(shortPlan.IsValidationMessageVisible && !shortPlan.IsPitstopRequired &&
            shortPlan.FirstStopTimeLoss == 0 && shortPlan.StintBreakdown == "", "stale output");
        Set(shortPlan, "_raceLaps", 19d);
        shortPlan.CalculateStrategy();
        Check(!shortPlan.IsValidationMessageVisible && shortPlan.RequiredPitStops == 2, "recovery");

        var saving = Plan(19, 3.1, saving: 0.1);
        Check(saving.StopsSaved == 1 && saving.TotalTimeDifference == "-0:00.950",
            "saving crosses capacity " + saving.TotalTimeDifference);
        Check(excess.StopsSaved == 0 && excess.TotalTimeDifference == "+0:00.000", "identical plans");
        var savingReserve = Plan(19, 3, 2, reserveLaps: true, saving: 0.2);
        // At 2.8 L/lap the last nine laps plus two reserve laps still need 30.8 L.
        Check(savingReserve.StopsSaved == 0 && savingReserve.TotalTimeDifference == "-0:02.100",
            "reserve conversion per plan " + savingReserve.TotalTimeDifference);
        CheckPreRaceFormation();
        foreach (var rule in new[] { PitServiceRegulation.DefaultSequential,
            PitServiceRegulation.ImsaSimultaneous, PitServiceRegulation.NecSimultaneous })
        {
            var p = Plan(21, 3.1, regulation: rule, tyres: 10);
            double first = rule == PitServiceRegulation.DefaultSequential ? 23.95 :
                rule == PitServiceRegulation.ImsaSimultaneous ? 13.95 : 27.9;
            string second = rule == PitServiceRegulation.DefaultSequential ? "13.6" : "10.0";
            Check(Math.Abs(p.FirstStopTimeLoss - first) < 1e-9 &&
                p.StintBreakdown.Contains("STOP 2:   Est " + second + "s"), rule + " " + p.StintBreakdown);
        }
    }

    // Independent shortest path over possible pit laps, in integer millilitres.
    // A direct edge from start to finish must pay both allowances.
    private static void CheckMinimumStops()
    {
        int cases = 0, feasible = 0;
        foreach (int burn in new[] { 2999, 3000, 3001, 3100, 30000, 31000 })
        foreach (int formation in new[] { 0, 1000, 27000, 30000 })
        foreach (int reserve in new[] { 0, 1000, 3000, 6000, 27000, 27001 })
        for (int laps = 1; laps <= 35; laps++)
        {
            var stints = new int[laps + 1];
            for (int end = 1; end <= laps; end++)
            {
                stints[end] = laps + 1;
                for (int start = 0; start < end; start++)
                {
                    int load = (end - start) * burn + (start == 0 ? formation : 0) + (end == laps ? reserve : 0);
                    if (load <= 30000)
                        stints[end] = Math.Min(stints[end], stints[start] + 1);
                }
            }
            var p = Plan(laps, burn / 1000d, reserve / 1000d, formation / 1000d);
            bool possible = stints[laps] <= laps;
            if (possible) feasible++;
            if (p.IsValidationMessageVisible == possible ||
                (possible && (p.RequiredPitStops != stints[laps] - 1 || StintSum(p) != laps)))
                throw new InvalidOperationException($"Distance {laps}, burn {burn}, formation {formation}, reserve {reserve}: {p.ValidationMessage} {p.StintBreakdown}");
            cases++;
        }
        Console.WriteLine("PASS {0} minimum-stop cases ({1} feasible, {2} infeasible)", cases, feasible, cases - feasible);
    }

    private static void CheckPreRaceFormation()
    {
        var planner = Plan(11, 3, 3, 1);
        var owner = (LalaLaunch)typeof(FuelCalcs).GetField("_plugin", Private).GetValue(planner);
        Set(owner, "<FuelCalculator>k__BackingField", planner);
        var resolve = typeof(LalaLaunch).GetMethod("TryResolvePlannerAuthoritativePreRaceTotal", Private);
        var parameters = resolve.GetParameters();
        var snapshot = Activator.CreateInstance(parameters[0].ParameterType);
        var match = Activator.CreateInstance(parameters[1].ParameterType);
        snapshot.GetType().GetField("LiveRaceLengthValue").SetValue(snapshot, 11d);
        snapshot.GetType().GetField("PlannerRaceLengthValue").SetValue(snapshot, 11d);
        match.GetType().GetField("IsMatch").SetValue(match, true);
        foreach (double remaining in new[] { 1d, 0.5d, 0d })
        {
            object[] args = { snapshot, match, 1d, remaining, true, false, 0d };
            Check((bool)resolve.Invoke(owner, args) && (double)args[6] == 36 + remaining,
                "matched PreRace formation remaining " + remaining);
        }
    }

    // Replay independently specified decimal amounts. Check numeric properties
    // before comparing the one-decimal breakdown, which can hide a 0.01 L add.
    private static void Ledger(FuelCalcs p, decimal burn, string split, string additions,
        decimal reserve = 0, decimal formation = 0, decimal tank = 30)
    {
        int[] lengths = Array.ConvertAll(split.Split('+'), int.Parse);
        decimal[] adds = additions == "" ? new decimal[0] : Array.ConvertAll(additions.Split(','), decimal.Parse);
        int laps = 0;
        foreach (int n in lengths) laps += n;
        decimal required = laps * burn + formation + reserve;
        decimal start = adds.Length == 0 ? required : tank;
        string label = split + " " + p.ValidationMessage + " " + p.StintBreakdown;
        Check(!p.IsValidationMessageVisible && p.RequiredPitStops == adds.Length &&
            StintSum(p) == laps && p.StintBreakdown.StartsWith("Summary:  " + laps + " Laps" +
                (adds.Length > 0 ? " | " + adds.Length + " Stops" : "") + Environment.NewLine) &&
            Regex.Matches(p.StintBreakdown, @"STOP \d+:").Count == adds.Length, label);
        Check((decimal)p.TotalFuelNeeded == required && (decimal)p.FirstStintFuel == start &&
            Math.Abs(p.PlannerNextAddLitres - (adds.Length == 0 ? 0 : (double)adds[0])) < 1e-9 &&
            Math.Abs(p.FirstStopTimeLoss - p.PlannerNextAddLitres / 2) < 1e-9, label);
        decimal fuel = start - formation;
        for (int i = 0; i < lengths.Length; i++)
        {
            decimal load = i == 0 ? start : adds[i - 1];
            if (i > 0) fuel += load;
            string row = "STINT " + (i + 1) + ":  " + lengths[i] + " Laps";
            string action = (i == 0 ? "Start " : "Add ") + load.ToString("F1") + " litres";
            Check(fuel <= tank && fuel >= lengths[i] * burn && lengths[i] > 0 && load > 0 &&
                Regex.IsMatch(p.StintBreakdown, Regex.Escape(row) + ".*" + Regex.Escape(action)), label);
            fuel -= lengths[i] * burn;
        }
        Check(fuel == reserve, label);
    }

    private static int StintSum(FuelCalcs p)
    {
        int laps = 0;
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(
            p.StintBreakdown, @"STINT \d+:\s+(\d+) Laps"))
            laps += int.Parse(m.Groups[1].Value);
        return laps;
    }
}
