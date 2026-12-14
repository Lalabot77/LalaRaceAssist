// Build separately from LaunchPlugin.sln. Run the resulting console program in a fresh process.
using LaunchPlugin;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;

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
            Run();
            Console.WriteLine("PASS {0} checks", passed);
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    private static void Run()
    {
        // Redirect storage before calling any plugin path or loading any fixtures.
        string root = Path.Combine(Path.GetTempPath(), "LalaTests-" + Guid.NewGuid());
        typeof(PluginStorage).GetField("_commonBase", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, root);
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
        foreach (double laps in new[] { 19d, 21d })
        {
            Set(p, "_raceLaps", laps);
            p.CalculateStrategy();
            Console.WriteLine("OBS {0} laps, {1} planned, {2:F1} L\n{3}", laps, StintSum(p), p.TotalFuelNeeded, p.StintBreakdown);
        }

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

    private static int StintSum(FuelCalcs p)
    {
        int laps = 0;
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(
            p.StintBreakdown, @"STINT \d+:\s+(\d+) Laps"))
            laps += int.Parse(m.Groups[1].Value);
        return laps;
    }
}
