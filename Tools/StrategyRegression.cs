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
            CheckCrossings();
            CheckTimedControls(timedOnly);
            CheckLapping();
            CheckTimedGrid();
            int timed = passed - original;
            if (timedOnly)
            {
                Console.WriteLine("PASS {0} timed checks", timed);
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
        Check(p.TotalFuelNeeded == 39 && StintSum(p) == 12 && p.StrategyDriverExtraSecondsAfterZero == 0, "nominal tie with coverage");
        Check(p.StopsSaved == 0 && p.TotalTimeDifference == "+0:00.000", "identical strategies");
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

    // Independent crossing and fuel examples. Equality is a planner policy, not an SDK assertion.
    private static FuelCalcs Timed(double clock, double delta = 0, double tank = 75,
        double lane = 0, double reserve = 0, double formation = 0, string pace = "1:40.000")
    {
        var p = Plan(10, 3, reserve, formation, tank);
        Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.TimeLimited);
        Set(p, "_raceMinutes", clock / 60);
        Set(p, "_leaderDeltaSeconds", delta);
        Set(p, "_pitLaneTimeLoss", lane);
        Set(p, "_estimatedLapTime", pace);
        p.CalculateStrategy();
        return p;
    }

    private static void CheckCrossings()
    {
        foreach (double offset in new[] { -0.6, -0.000001, 0, 0.000001, 0.6 })
        {
            var p = Timed(1200 + offset);
            int laps = offset > 0 ? 13 : 12;
            double extra = laps * 100 - (1200 + offset);
            Check(StintSum(p) == laps && p.RequiredPitStops == 0 &&
                p.StintBreakdown.Contains("Race " + laps * 3 + ".00 L"), "nominal distance " + offset);
            Check(p.TotalFuelNeeded == (offset < 0 ? 36 : 39) && p.FirstStintFuel == p.TotalFuelNeeded &&
                p.StintBreakdown.Contains("Finish " + (offset == 0 ? "3.00" : "0.00") + " L"), "coverage " + offset);
            Check(Math.Abs(p.StrategyDriverExtraSecondsAfterZero - extra) < 1e-8 &&
                Math.Abs(p.StrategyLeaderExtraSecondsAfterZero - extra) < 1e-8, "clock " + offset);
        }
        var tie = Timed(1200, reserve: 3, formation: 1);
        Check(tie.TotalFuelNeeded == 43 && tie.StintBreakdown.Contains("Finish 6.00 L") &&
            tie.StintBreakdown.Contains("reserve 3.00 L") && tie.StintBreakdown.Contains("coverage 3.00 L"), "separate reserve");
        var tight = Timed(1200, tank: 36);
        Check(tight.RequiredPitStops == 0 && tight.TotalFuelNeeded == 36 &&
            tight.StintBreakdown.Contains("Conditional") && tight.StintBreakdown.Contains("39.00 L"), "no post-finish stop");
        var oscillation = Timed(1200.6, tank: 36, lane: 10);
        Ledger(oscillation, 3m, "12+1", "3", tank: 36, lane: 10);
        Check(Math.Abs(oscillation.StrategyLeaderExtraSecondsAfterZero - 110.9) < 1e-8 &&
            Math.Abs(oscillation.StrategyDriverExtraSecondsAfterZero - 100) < 1e-8 &&
            oscillation.StintBreakdown.Contains("1311.500"), "service across zero");
        var cycle = Timed(1300, 19, 30, 10);
        Check(cycle.StrategyLeaderExtraSecondsAfterZero == 15 && StintSum(cycle) == 13 &&
            cycle.TotalFuelNeeded == 42 && cycle.PlannerNextAddLitres == 12 && cycle.RequiredPitStops == 1 &&
            cycle.StrategyDriverExtraSecondsAfterZero == 16 && cycle.StintBreakdown.Contains("Finish 3.00 L") &&
            cycle.TotalTimeDifference == "+0:00.000", "1314.5 too early, 1316 qualifies with surplus");
        var close = Timed(1188.1, 8.24, pace: "1:47.240");
        Check(StintSum(close) == 13 && Math.Abs(close.StrategyDriverExtraSecondsAfterZero - 206.02) < 1e-8,
            "player crosses 0.12 s before P1");
        foreach (var c in new[] { (5d, 1235, 0), (10d, 1260, 1), (18d, 1230, 2) })
        {
            var p = Timed(1199.4, c.Item1);
            Check(StintSum(p) == 13 && p.TotalFuelNeeded == 39 &&
                Math.Abs(p.StrategyLeaderExtraSecondsAfterZero + 1199.4 - c.Item2) < 1e-8 &&
                Math.Abs(p.StrategyDriverExtraSecondsAfterZero - 100.6) < 1e-8 &&
                p.LastLapsLappedExpected == c.Item3 && HasEvents(p, new[] { "None", "L9", "L5, L10" }[c.Item3]), "independent P1 " + c.Item1);
        }
        Check(StintSum(Timed(1199.4, -5, pace: "1:35.000")) == 13, "faster player governs");
        Check(StintSum(Timed(1199.4)) == 12, "missing leader uses player");
        var bad = Timed(1199.4, 90);
        Check(bad.IsValidationMessageVisible && bad.TotalFuelNeeded == 0, "invalid leader");
        Set(bad, "_leaderDeltaSeconds", 0d);
        bad.CalculateStrategy();
        Check(bad.TotalFuelNeeded == 36, "recovered pace");
        Ledger(Timed(999, tank: 30, reserve: 3), 3m, "5+5", "3", 3);
        Ledger(Timed(1050, tank: 30, formation: 1), 3m, "9+2", "4", formation: 1);
        Check(Timed(1050, tank: 30, reserve: 28).IsValidationMessageVisible, "reserve infeasible");
        CheckPreRaceFormation(tie, 42);
        Ledger(Timed(150, tank: 6, reserve: 1, formation: 3), 3m, "1+1", "4", 1, 3, 6);
        var different = Timed(1100.6, 20, 36, 10);
        // P1 needs lap 14 (1120 + 10 + 6/2). Player finishes on 12 without stopping.
        Check(different.StintBreakdown.Contains("P1 1133.000s (1 stops)") &&
            different.RequiredPitStops == 0 && StintSum(different) == 12, "independent leader stop");
        var longLoss = Timed(1200.6, tank: 36, lane: 250);
        Check(Math.Abs(longLoss.StrategyLeaderExtraSecondsAfterZero - 350.9) < 1e-8 &&
            longLoss.StrategyDriverExtraSecondsAfterZero == 100, "uncapped elapsed and stationary overlap");
        var near = Timed(1200 + 2.3e-13);
        Check(StintSum(near) == 12 && near.StrategyDriverExtraSecondsAfterZero == 0, "double noise");
        var provisional = typeof(FuelCalcs).GetMethod("SolveCrossing", Private);
        Set(tie, "<LastLapsLappedExpected>k__BackingField", 7);
        provisional.Invoke(tie, new object[] { 1800d, 100d, 3d, 0d, 30d, 10d, false });
        Check(tie.LastLapsLappedExpected == 7, "candidate publication");
        Set(tie, "_planningSourceMode", FuelCalcs.PlanningSourceMode.LiveSnapshot);
        Set(tie, "_hasStoredLeaderDelta", true);
        Set(tie, "_storedLeaderDeltaSeconds", 5d);
        Set(tie, "_hasLiveLeaderDelta", true);
        Set(tie, "_liveLeaderDeltaSeconds", 0d);
        tie.CalculateStrategy();
        Check(StintSum(tie) == 12, "live zero takes priority over stored leader");
        Set(tie, "_hasLiveLeaderDelta", false);
        tie.CalculateStrategy();
        Check(StintSum(tie) == 13, "stored leader fallback");

        var fallback = typeof(LalaLaunch).GetMethod("PreRaceTimedLaps", BindingFlags.NonPublic | BindingFlags.Static);
        Check((double)fallback.Invoke(null, new object[] { 1199.4, 0.6, 100d }) == 12 &&
            (double)fallback.Invoke(null, new object[] { 1200.6, 0d, 100d }) == 13, "unmatched pre-grid full laps");
    }

    private static void CheckTimedControls(bool verbose)
    {
        // 2250s: 22 laps. P1 adds 28.9 + 10.3 L, player adds 28.9 + 12.3.
        // 3630s: P1 needs 37 laps (38 IMSA). 36 player laps cost 114.15 L.
        // IMSA needs lap 37, including a fourth 25s loss after expiry.
        var controls = new[] {
            (rule: PitServiceRegulation.DefaultSequential, first: 39.45, shortDelta: "+0:02.200", longDelta: "+0:30.525",
                shortLeader: 19.6, shortPlayer: 20.6, longLeader: 27.85, longPlayer: 87.075),
            (rule: PitServiceRegulation.ImsaSimultaneous, first: 29.45, shortDelta: "+0:05.550", longDelta: "+0:08.150",
                shortLeader: 4.45, shortPlayer: 4.45, longLeader: 92.35, longPlayer: 157.35),
            (rule: PitServiceRegulation.NecSimultaneous, first: 43.90, shortDelta: "+0:03.300", longDelta: "+0:25.050",
                shortLeader: 19.2, shortPlayer: 21.2, longLeader: 39.7, longPlayer: 99.15)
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
            bool extraStop = fractional && rule == PitServiceRegulation.ImsaSimultaneous;
            string label = rule + (fractional ? " 60.5 min" : " 37.5 min");
            Check(!p.IsValidationMessageVisible && p.RequiredPitStops == (extraStop ? 4 : fractional ? 3 : 2)
                && StintSum(p) == (extraStop ? 37 : fractional ? 36 : 22), label + " distance");
            Check(Math.Abs(p.TotalFuelNeeded - (extraStop ? 117.25 : fractional ? 114.15 : 71.2)) < 1e-9
                && p.FirstStintFuel == 30 && Math.Abs(p.PlannerNextAddLitres - 28.9) < 1e-9, label + " fuel");
            Check(Math.Abs(p.FirstStopTimeLoss - control.first) < 1e-9, label + " service");
            Check(Math.Abs(p.StrategyLeaderExtraSecondsAfterZero - (fractional ? control.longLeader : control.shortLeader)) < 1e-9
                && Math.Abs(p.StrategyDriverExtraSecondsAfterZero - (fractional ? control.longPlayer : control.shortPlayer)) < 1e-9,
                label + " after zero");
            Check(p.StopsSaved == (extraStop ? 1 : 0) && p.TotalTimeDifference == (fractional ? control.longDelta : control.shortDelta),
                label + " comparison");
            // Under NEC the leader's third visit gives back the lap at player L27.
            string events = !fractional ? "None" : rule == PitServiceRegulation.NecSimultaneous ? "L28" : "L19";
            Check(p.LastLapsLappedExpected == (fractional ? 1 : 0) && HasEvents(p, events), label + " lapping");
            Set(p, "_fuelPerLap", 0d);
            p.CalculateStrategy();
            Check(p.IsValidationMessageVisible && p.LastLapsLappedExpected == null, label + " invalidation");
        }
    }

    // Independent linear scan for 1 L/lap, no reserve and 6 s tyres. Clocks end in
    // .25 so half-second crossing times cannot trigger conditional tie coverage.
    private static void CheckTimedGrid()
    {
        int cases = 0;
        foreach (int seconds in new[] { 499, 900, 1199, 1501, 1800, 2400, 3599, 5400 })
        foreach (int delta in new[] { 0, 1, 5, 10, 15, 20 })
        foreach (int tank in new[] { 6, 10, 15, 30 })
        foreach (int lane in new[] { 0, 10, 30, 110 })
        foreach (PitServiceRegulation rule in Enum.GetValues(typeof(PitServiceRegulation)))
        foreach (int formation in new[] { 0, 1 })
        {
            double clock = seconds + 0.25;
            double Service(int litres)
            {
                double fuel = litres / (rule == PitServiceRegulation.NecSimultaneous ? 1d : 2d);
                return lane + (rule == PitServiceRegulation.DefaultSequential ? fuel + 6 : Math.Max(fuel, 6));
            }

            // For each possible distance price full fills plus the last partial fill.
            // An increased last fill can make the previous crossing sufficient.
            (int laps, double finish, int stops, int supply) Scan(int pace, double target)
            {
                for (int n = 1; n <= Math.Ceiling(target / pace); n++)
                {
                    int add = Math.Max(0, n + formation - tank);
                    int full = add / tank, last = add % tank;
                    double time = n * pace + full * Service(tank) + (last == 0 ? 0 : Service(last));
                    if (time < target) continue;
                    bool earlier = last != 1 && time - pace >= target;
                    return (earlier ? n - 1 : n, earlier ? time - pace : time, full + (last > 0 ? 1 : 0), n + formation);
                }
                throw new InvalidOperationException("unreachable scan target");
            }

            var leader = Scan(100 - delta, clock);
            var driver = Scan(100, leader.finish);
            var p = Plan(10, 1, formation: formation, tank: tank, regulation: rule, tyres: 6);
            Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.TimeLimited);
            Set(p, "_raceMinutes", clock / 60);
            Set(p, "_leaderDeltaSeconds", (double)delta);
            Set(p, "_pitLaneTimeLoss", (double)lane);
            p.CalculateStrategy();
            if (p.IsValidationMessageVisible || StintSum(p) != driver.laps || p.TotalFuelNeeded != driver.supply ||
                p.RequiredPitStops != driver.stops || p.LastLapsLappedExpected != Math.Max(0, leader.laps - driver.laps) ||
                Math.Abs(clock + p.StrategyLeaderExtraSecondsAfterZero - leader.finish) > 1e-7 ||
                !p.StintBreakdown.Contains($"Player {driver.finish:F3}s"))
                throw new InvalidOperationException($"timed grid {clock} {delta} {tank} {lane} {rule} {formation} {p.StintBreakdown}");
            cases++;
        }
        Console.WriteLine("PASS {0} independent timed crossing cases", cases);
    }

    private static void CheckLapping()
    {
        var p = Timed(1800, 5, tank: 100, pace: "1:35.000");
        Set(p, "_fuelSaveTarget", 0.3d);
        Set(p, "_timeLossPerLapOfFuelSave", "0:05.000");
        p.CalculateStrategy();
        Check(p.TotalFuelNeeded == 60 && StintSum(p) == 19 && p.LastLapsLappedExpected == 1 &&
            p.StintBreakdown.Contains("Leader distance: 20 laps | Player distance: 19 laps | Expected laps down: 1") &&
            HasEvents(p, "L18"), "saving overcount and exact timer coverage");
        Set(p, "_timeLossPerLapOfFuelSave", "0:00.000");
        foreach (double saving in new[] { 0.3, 0, 4 })
        {
            Set(p, "_fuelSaveTarget", saving);
            p.CalculateStrategy();
            Check(p.LastLapsLappedExpected == 1 && (p.TotalTimeDifference == "N/A") == (saving == 4),
                "equal, disabled and invalid comparisons " + saving);
        }
        CheckSummary(p);

        var under = Timed(1199.4, 10);
        Check(under.LastLapsLappedExpected == 1 && HasEvents(under, "L9"), "saving undercount");
        Set(under, "_fuelPerLap", 0d);
        under.CalculateStrategy();
        Check(under.LastLapsLappedExpected == null && under.StintBreakdown == "", "clear invalid base");
        Set(under, "_fuelPerLap", 3d);
        Set(under, "_leaderDeltaSeconds", 0d);
        under.CalculateStrategy();
        Check(under.LastLapsLappedExpected == 0 && HasEvents(under, "None"), "recover valid zero");
        Check(Timed(1200, tank: 36).LastLapsLappedExpected == 0, "conditional visit excluded");
        Check(Timed(1050, tank: 30, reserve: 28).LastLapsLappedExpected == null, "failed ledger");
        Check(HasEvents(Timed(2699, 10, tank: 100), "L9, L18, L27"), "three losses");
        Check(HasEvents(Timed(1100.6, 20, 36, 10), "L4, L8"), "leader stops, player does not");

        // Equal pace. Reserve forces a player visit after 10 or 9 laps with a 1 L shortfall.
        var single = Timed(1990, tank: 60, lane: 109.5, reserve: 4);
        var pair = Timed(1990, tank: 60, lane: 209.5, reserve: 7);
        Check(single.LastLapsLappedExpected == 1 && HasEvents(single, "L11"), "service loss");
        Check(pair.LastLapsLappedExpected == 2 && HasEvents(pair, "L10, L10"), "same-lap losses");

        var shortRace = Timed(2400, 6, 15, 20);
        Set(shortRace, "_fuelPerLap", 1d);
        shortRace.CalculateStrategy();
        Check(shortRace.RequiredPitStops == 1 && StintSum(shortRace) == 25 &&
            shortRace.LastLapsLappedExpected == 1 && HasEvents(shortRace, "L16"), "40 minutes");
        var endurance = Plan(10, 1, tank: 40);
        Set(endurance, "_raceBasisMode", FuelCalcs.RaceBasisMode.TimeLimited);
        Set(endurance, "_raceMinutes", 1440d);
        Set(endurance, "_pitLaneTimeLoss", 20d);
        Set(endurance, "_leaderDeltaSeconds", 5d);
        endurance.CalculateStrategy();
        // P1 reaches 40 at player L38 but stops. The deficit returns to one on L39.
        Check(endurance.RequiredPitStops == 21 && StintSum(endurance) == 857 &&
            endurance.LastLapsLappedExpected == 44 && endurance.StintBreakdown.Contains("Leader distance: 901 laps") &&
            HasEvents(endurance, "L19, L41, L57 (+41 further)"), "24h recovered pit-cycle deficit");

        var reset = typeof(FuelCalcs).GetMethod("ResetSnapshotDisplays", Private);
        var scenario = Timed(1199.4, 10);
        Set(scenario, "_storedLeaderDeltaSeconds", 10d);
        reset.Invoke(scenario, null);
        Check(scenario.LastLapsLappedExpected == 1 && HasEvents(scenario, "L9"), "MANUAL survives disconnect");
        Set(scenario, "_planningMode", FuelCalcs.PlanningMode.Live);
        Set(scenario, "_planningSourceMode", FuelCalcs.PlanningSourceMode.LiveSnapshot);
        Set(scenario, "_isLiveSessionActive", true);
        typeof(FuelCalcs).GetMethod("ClearLiveSnapshotForNewCombination", Private).Invoke(scenario, null);
        Check(scenario.LastLapsLappedExpected == null && scenario.StintBreakdown == "", "superseded LIVE combination");

        // A forced refresh can keep exactly the same effective inputs, so no setter triggers a calculation.
        var fallback = Timed(1200);
        Set(fallback, "_planningMode", FuelCalcs.PlanningMode.Live);
        Set(fallback, "_planningSourceMode", FuelCalcs.PlanningSourceMode.LiveSnapshot);
        Set(fallback, "_isLiveSessionActive", true);
        Set(fallback, "_isEstimatedLapTimeManual", true);
        Set(fallback, "_isFuelPerLapManual", true);
        Set(fallback, "_appliedPreset", new RacePreset { RaceMinutes = 20, LegacyMaxFuelLitres = 75 });
        fallback.CalculateStrategy();
        Check(fallback.LastLapsLappedExpected == 0, "valid LIVE preset");
        var refresh = typeof(FuelCalcs).GetMethod("ClearLiveSnapshotForNewCombination", Private);
        refresh.Invoke(fallback, null);
        Check(fallback.LastLapsLappedExpected == 0 && HasEvents(fallback, "None"), "unchanged LIVE fallback");
        Set(fallback, "_appliedPreset", null);
        refresh.Invoke(fallback, null);
        Check(fallback.LastLapsLappedExpected == null && fallback.StintBreakdown == "", "lost LIVE fallback");
    }

    private static bool HasEvents(FuelCalcs p, string expected) =>
        p.StintBreakdown.Contains("Predicted laps lost (indicative, completed player laps): " + expected + Environment.NewLine);

    private static void CheckSummary(FuelCalcs p)
    {
        // Use the real Race-entry latch. Direct the writer to a new temporary folder only.
        var runtime = typeof(FuelCalcs).Assembly.GetType("LaunchPlugin.SessionSummaryRuntime");
        var start = runtime.GetMethod("OnRaceSessionStart");
        var field = runtime.GetField("_summary", BindingFlags.NonPublic | BindingFlags.Static);
        var logger = new SessionSummaryLogger(new SessionFileManager());
        string folder = Path.Combine(Path.GetTempPath(), "LalaSummary-" + Guid.NewGuid());
        string file = logger.BuildSummaryFilename(folder);
        try
        {
            foreach (string key in new[] { "positive", "zero", "unavailable" })
            {
                object[] args = { key, "Race", "car", "track", "track", "preset", p, true, 30d, 0d };
                start.Invoke(null, args);
                if (key == "positive")
                {
                    Set(p, "_leaderDeltaSeconds", 0d);
                    p.CalculateStrategy();
                    start.Invoke(null, args);
                    Check(p.LastLapsLappedExpected == 0, "planner changed after capture");
                }
                else if (key == "zero")
                {
                    Set(p, "_leaderDeltaSeconds", 5d);
                    Set(p, "_estimatedLapTime", "1:40.000");
                    Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.LapLimited);
                    Set(p, "_raceLaps", 19d);
                    p.CalculateStrategy();
                    Check(p.LastLapsLappedExpected == null && StintSum(p) == 18 && p.TotalFuelNeeded == 54 &&
                        p.StintBreakdown.Contains("Expected laps down: unavailable") &&
                        !p.StintBreakdown.Contains("Predicted laps lost"), "preserve lap-limited allocation");
                }
                var captured = (SessionSummaryModel)field.GetValue(null);
                captured.CheckeredSeen = true;
                logger.AppendSummaryRow(captured, folder);
            }
            var lines = File.ReadAllLines(file);
            Check(lines.Length == 4 && lines[0].Split(',').Length == 30 &&
                lines[0].Split(',')[11] == "Planner_LapsLappedExpected", "CSV v2 header");
            int row = 1;
            foreach (string value in new[] { "1", "0", "" })
            {
                var cells = lines[row++].Split(',');
                Check(cells.Length == 30 && cells[0] == "v2" && cells[11] == value, "retained CSV [" + value + "]");
            }
        }
        finally
        {
            if (File.Exists(file)) File.Delete(file);
            if (Directory.Exists(folder)) Directory.Delete(folder);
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

    private static void CheckPreRaceFormation(FuelCalcs planner = null, double withoutFormation = 36)
    {
        planner = planner ?? Plan(11, 3, 3, 1);
        var owner = (LalaLaunch)typeof(FuelCalcs).GetField("_plugin", Private).GetValue(planner);
        Set(owner, "<FuelCalculator>k__BackingField", planner);
        var resolve = typeof(LalaLaunch).GetMethod("TryResolvePlannerAuthoritativePreRaceTotal", Private);
        var parameters = resolve.GetParameters();
        var snapshot = Activator.CreateInstance(parameters[0].ParameterType);
        var match = Activator.CreateInstance(parameters[1].ParameterType);
        snapshot.GetType().GetField("LiveBasisIsTimeLimited").SetValue(snapshot, withoutFormation == 42);
        snapshot.GetType().GetField("LiveRaceLengthValue").SetValue(snapshot, 11d);
        snapshot.GetType().GetField("PlannerRaceLengthValue").SetValue(snapshot, 11d);
        Check(!(bool)resolve.Invoke(owner, new object[] { snapshot, match, 1d, 1d, true, false, 0d }), "unmatched rejects planner");
        match.GetType().GetField("IsMatch").SetValue(match, true);
        foreach (double remaining in new[] { 1d, 0.5d, 0d })
        {
            object[] args = { snapshot, match, 1d, remaining, true, false, 0d };
            Check((bool)resolve.Invoke(owner, args) && (double)args[6] == withoutFormation + remaining,
                "matched PreRace formation remaining " + remaining);
        }
    }

    // Replay independently specified decimal amounts. Check numeric properties
    // before comparing the one-decimal breakdown, which can hide a 0.01 L add.
    private static void Ledger(FuelCalcs p, decimal burn, string split, string additions,
        decimal reserve = 0, decimal formation = 0, decimal tank = 30, double lane = 0)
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
            Math.Abs(p.FirstStopTimeLoss - lane - p.PlannerNextAddLitres / 2) < 1e-9, label);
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
