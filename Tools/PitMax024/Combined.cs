using System;
using System.Collections.Generic;

namespace LaunchPlugin
{
    // Shared synthetic host for MAX, the publication delegates and MAN/AUTO numeric control.
    partial class Fixture
    {
        const string G = EngineerContext.G;
        readonly EngineerContext _engineer = new EngineerContext();
        EngineerFrame _fuelFrame;
        readonly Dictionary<string, Func<object>> fields = new Dictionary<string, Func<object>>();
        void AttachCore(string name, Func<object> read) => fields.Add(name, read);
        object Get(string key) => fields["Fuel.Guidance." + key]();

        class Planner
        {
            internal double MaxFuelOverride;
            internal void UpdateLiveDisplay(double value) { }
        }
        readonly Planner FuelCalculator = new Planner();
        double EffectiveLiveMaxTank, LiveCarMaxFuel, _lastValidLiveMaxFuel, _lastAnnouncedMaxFuel;
        DateTime _lastValidLiveMaxFuelUtc;
        void LogLiveMaxFuelHealth(double value, string source) { }
        bool? _lastIsWetTyres = false;
        double LiveFuelPerLap_Stable, _lastFuelLevel, Pit_TankSpaceAvailable;
        double Fuel_Delta_LitresCurrent, Fuel_Delta_LitresCurrentPush, Fuel_Delta_LitresCurrentSave;
        const double Pit_StopsRequiredToEnd = 0, LiveLapsRemainingInRace_Stable = 10;
        const object _currentTickGameData = null;
        // No saved profile in this host. Fuel020A exercises the saved and derived operands.
        bool TryResolvePlanNormNeed(object data, double laps, double fuel, out double norm)
        { norm = 0; return false; }
        bool TryResolveProfileAssistedPushSaveNeeds(double laps, double fuel, out double push, out double save)
        { push = save = 0; return false; }

        void Poll(double fuel, double burn = 3)
        {
            InvalidateGuidance("PENDING");
            UpdateLiveMaxFuel(PluginManager);
            _measuredFuelAvailable = HasFuelAuthority() && HasMeasuredFuel(PluginManager, fuel);
            IsRefuelSelected(PluginManager);
            bool readable = TryReadRawMfdSelectedFuelRequestLitres(out _);
            double capacity = ResolveRuntimeLiveMaxTankCapacity();
            Pit_TankSpaceAvailable = Math.Max(0, capacity - fuel);
            _lastFuelLevel = fuel;
            LiveFuelPerLap_Stable = burn;
            var basis = new FuelBasis(10, "SIM_LAPS", new FuelRate(4, "LIVE"),
                new FuelRate(burn, "LIVE"), new FuelRate(2, "LIVE"), 0, false, false);
            Fuel_Delta_LitresCurrent = basis.Norm.Margin(fuel);
            Fuel_Delta_LitresCurrentPush = basis.Push.Margin(fuel);
            Fuel_Delta_LitresCurrentSave = basis.Save.Margin(fuel);
            PublishFuelGuidance(fuel, capacity, readable, _pitFuelControlEngine.Data == PitFuelControlData.Plan,
                burn > 0 ? basis : null, burn > 0 ? basis : null);
        }

        // Recreate the 024C grids from decimal inputs, then cast once at the simulated feed.
        void Precision()
        {
            _engineer.Current = _fuelFrame = Driver();
            AttachFuelGuidance();
            var pm = PluginManager;
            string tank = D + "DriverCarFuelMaxLtr", pct = D + "DriverCarMaxFuelPct";
            const string raw = T + "FuelLevel", host = G + "Fuel";
            pm[pct] = 1d;

            object Encode(decimal value, bool single) => single ? (object)(float)value : (double)value;
            void Agreement(decimal a, decimal b, bool rawSingle, bool hostSingle, bool accept)
            {
                pm[raw] = Encode(a, rawSingle);
                pm[host] = Encode(b, hostSingle);
                Poll((double)a); // GameReaderCommon NewData.Fuel is Double.
                string id = $"agreement {a}/{b} single={rawSingle}/{hostSingle}";
                Check(accept ? (double)Get("Tank") == (double)a : double.IsNaN((double)Get("Tank")), id);
                Press(accept, id);
            }
            void Space(decimal capacity, decimal room, bool single, bool send)
            {
                pm[host] = pm[raw] = Encode(capacity - room, single);
                Press(send, $"headroom {capacity}/{room} single={single}");
                Check(_pitCommandEngine.DisplayText == (send ? "MAX REQUEST SENT" : "FUEL MAX"), "feedback");
            }

            foreach (bool single in new[] { false, true })
            {
                pm[tank] = 120d;
                for (int i = 1; i <= 100; i++)
                {
                    Agreement(i, i + .02m, false, single, true);
                    Agreement(i + .02m, i, single, false, true);
                }
                foreach (decimal start in new[] { .009m, 1.24m, 32.01m, 48m, 99.95m })
                {
                    decimal step = single ? .00002m : .000000000001m;
                    Agreement(start, start + .02m - step, single, single, true);
                    Agreement(start, start + .02m, single, single, true);
                    Agreement(start, start + .02m + step, single, single, false);
                }
                Agreement(0, 0, single, single, true);
                Agreement(0, .000001m, single, single, false);
                Agreement(.000001m, 0, single, single, false);

                for (int i = 1; i <= 100; i++)
                {
                    pm[tank] = Encode(i, single);
                    Space(i, .05m, single, false);
                }
                foreach (decimal capacity in new[] { 1m, 60m, 99.9m, 100m, 210m })
                {
                    pm[tank] = Encode(capacity, single);
                    decimal step = single ? .00004m : .000000000001m;
                    Space(capacity, .05m - step, single, false);
                    Space(capacity, .05m, single, false);
                    Space(capacity, .05m + step, single, true);
                }
            }

            pm[tank] = 120d;
            pm[host] = pm[raw] = 0d;
            void Restriction(object value, bool eligible)
            {
                pm[pct] = value;
                Poll(0);
                Check((double)Get("Capacity") == 120 * Convert.ToDouble(value), "unrounded product");
                Press(eligible, "restriction " + value);
            }
            long d = BitConverter.DoubleToInt64Bits(.01);
            int f = BitConverter.ToInt32(BitConverter.GetBytes(.01f), 0);
            Restriction(BitConverter.Int64BitsToDouble(d - 1), false);
            Restriction(.01d, true);
            Restriction(BitConverter.Int64BitsToDouble(d + 1), true);
            Restriction(BitConverter.ToSingle(BitConverter.GetBytes(f - 1), 0), false);
            Restriction(.01f, true);
            Restriction(BitConverter.ToSingle(BitConverter.GetBytes(f + 1), 0), true);
            Restriction((double).01f, false); // No evidence that this Double was a Single.
            Restriction(.005f, false);

            // An upward-rounded restriction can itself create apparent headroom.
            foreach (object restriction in new object[] { .6f, 60.1f })
            {
                pm[pct] = restriction;
                decimal cap = restriction.Equals(.6f) ? 72m : 72.12m;
                Space(cap, .05m, false, false);
                Space(cap, .05002m, false, true);
            }
        }

        void Combined()
        {
            _engineer.Current = _fuelFrame = Driver();
            AttachFuelGuidance();
            var pm = PluginManager;
            var control = _pitFuelControlEngine;
            string pct = D + "DriverCarMaxFuelPct", tank = D + "DriverCarFuelMaxLtr";
            string current = "Runtime.Norm.CurrentStatus", add = "Runtime.Norm.WillAddStatus";
            void Level(double v) { pm[G+"Fuel"] = pm[T+"FuelLevel"] = v; Poll(v); }
            pm[T+"PitSvFuel"] = 0;
            FuelCalculator.MaxFuelOverride = 25;
            Level(0);
            Check(fields.Count == 49 && (string)Get("State") == "READY" && (long)Get("Revision") > 0, "ready");
            Check((double)Get("Tank") == 0 && (bool)Get("SpaceValid") && (string)Get("Request") == "ON", "zeros");
            Press(true, "empty, zero request");
            long revision = (long)Get("Revision");
            pm[tank] = 120.04;
            pm[pct] = 50;
            Level(59.96);
            Check((long)Get("Revision") > revision && (double)Get("Capacity") == 60.02, "unrounded inside jitter");
            Press(true, "0.06 L");
            pm[tank] = 120;
            Press(false, "changed between poll and press");
            Level(60);
            Check((bool)Get("SpaceValid") && Pit_TankSpaceAvailable == 0, "full");
            Press(false, "full");
            Level(61);
            Check((double)Get("Tank") == 61 && !(bool)Get("SpaceValid") && (string)Get(add) == "UNAVAILABLE", "anomaly");
            Press(false, "above cap");
            pm.Remove(tank);
            pm[G+"MaxFuel"] = double.PositiveInfinity;
            pm[G+"CarSettings_MaxFUEL"] = 120;
            Level(0);
            Check((double)Get("Capacity") == 60 && (string)Get(add) == "VALID", "settings restricted once");
            Press(true, "explicit host restriction");
            pm[G+"MaxFuel"] = 100;
            foreach (object value in new object[] { null, true, "bad", double.NaN, double.PositiveInfinity, 101, -1, 0 })
            {
                pm[pct] = value;
                Poll(0);
                Check((double)Get("Capacity") == 100 && (string)Get(add) == "DEGRADED" &&
                    (string)Get(current) == "VALID" && (string)Get("Plan.Norm.Status") == "VALID", "assumed");
                Press(false, "assumption veto " + value);
            }
            pm[pct] = .005;
            Poll(0);
            Check((double)Get("Capacity") == .5, "no upward clamp");
            Press(false, "sub-floor restriction");
            pm[pct] = .6;
            Poll(0);
            pm.Remove(G+"MaxFuel");
            pm.Remove(G+"CarSettings_MaxFUEL");
            Now = Now.AddSeconds(30);
            Poll(0);
            Check((string)Get("CapacitySource") == "HELD" && (string)Get(add) == "DEGRADED", "30 s");
            Press(false, "held");
            Now = Now.AddMilliseconds(1);
            Poll(0);
            Check((string)Get("CapacitySource") == "OVERRIDE" && (string)Get(add) == "DEGRADED", "expired");
            Press(false, "override");
            FuelCalculator.MaxFuelOverride = 0;
            Poll(0);
            Check((string)Get("CapacitySource") == "NONE" && (string)Get(current) == "VALID" &&
                (string)Get(add) == "UNAVAILABLE" && (string)Get("Plan.Norm.Status") == "VALID", "no capacity");
            Press(false, "none");
            pm[tank] = 100;
            pm[pct] = "0.6";
            Level(0);
            Check((string)Get("CapacitySource") == "LIVE" && (double)Get("Capacity") == 60, "recovered");
            Press(true, "fresh restriction after expiry");
            Poll(0, 0);
            Check((string)Get(current) == "UNAVAILABLE" && (bool)Get("SpaceValid"), "space without burn");
            Press(true, "independent of burn");
            PublishFuelGuidance(0, 60, true, true, null, null);
            Check((long)Get("Revision") == 0 && (string)Get("State") == "STALE", "DATA changed during poll");
            pm[T+"dpFuelFill"] = false;
            pm[T+"PitSvFuel"] = null;
            Poll(0);
            Check((string)Get("Request") == "OFF" && (string)Get(add) == "VALID", "disabled zero");
            Press(false, "off");
            pm[T+"dpFuelFill"] = 2;
            pm[T+"PitSvFuel"] = 10;
            Poll(0);
            Check((string)Get("Request") == "UNAVAILABLE", "bad selector");
            Press(false, "ambiguous");
            pm[T+"dpFuelFill"] = true;
            pm[T+"PitSvFuel"] = false;
            Poll(0);
            Check((string)Get("Request") == "UNAVAILABLE" && (string)Get(add) == "UNAVAILABLE", "bad quantity");
            Press(false, "bad quantity");
            pm[T+"PitSvFuel"] = 1;
            pm[G+"Fuel"] = 4;
            Poll(0);
            Check(double.IsNaN((double)Get("Tank")) && (string)Get(current) == "UNAVAILABLE", "contradictory zero");
            Press(false, "conflict");
            pm.Remove(G+"Fuel");
            Poll(0);
            Check(double.IsNaN((double)Get("Tank")), "missing host");
            Attempts.Clear();
            control.SetNorm();
            Check(Attempts.Count == 0 && control.Source == PitFuelControlSource.Stby &&
                _pitCommandEngine.DisplayText == "FUEL TARGET N/A", "missing measurement cannot become target");
            _pitCommandEngine.ResetFeedbackState();
            Level(30);
            control.SetNorm();
            Check(Attempts.Count == 1 && Attempts[0] == "#fuel 0" &&
                _pitCommandEngine.DisplayText == "NORM 0L SENT", "real balanced target");
            control.SetDataPlan();
            control.SetNorm();
            Check(Attempts.Count == 1, "old DATA refused");
            Level(28);
            control.SetNorm();
            Check(Attempts.Count == 2 && Attempts[1] == "#fuel 2", "fresh DATA fallback");
            control.ModeCycle();
            Check(control.AutoArmed && Attempts.Count == 2, "armed without another submission");
            Poll(28, 0);
            control.OnLapCross();
            Check(control.TargetText == "N/A", "unavailable target shown");
            control.SetSave();
            control.SourceCycle();
            Check(Attempts.Count == 2 && control.AutoArmed && control.Source == PitFuelControlSource.Norm,
                "unsupported AUTO and selection preserve committed source");
            Level(25);
            control.OnLapCross();
            Check(Attempts.Count == 3 && Attempts[2] == "#fuel 5", "new crossing");
            _engineer.Current.Received = 0;
            Check((long)Get("Revision") == 0 && (string)Get("State") == "STALE", "expired");
            control.OnLapCross();
            Check(Attempts.Count == 3, "no stale command");
            InvalidateGuidance("STALE");
            _engineer.Current = _fuelFrame = Driver();
            Check((long)Get("Revision") == 0, "no resurrection");
            Level(0);
            Check((long)Get("Revision") > revision && (string)Get("State") == "READY", "republished");
        }
    }
}
