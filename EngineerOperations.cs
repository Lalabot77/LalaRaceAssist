using System;
using System.Globalization;

namespace LaunchPlugin
{
    internal sealed class EngineerOperations
    {
        public int Revision;
        internal EngineerOperations Copy() => (EngineerOperations)MemberwiseClone();
        internal bool Valid()
        {
            bool Amount(double? x) => !x.HasValue || (x >= 0 && x < double.PositiveInfinity);
            return Revision >= 0 && Amount(Quantity) && Amount(ReportedAt) && Amount(Anchor) && Amount(AtProgress)
                && Anchor.HasValue == AtProgress.HasValue && Amount(Add) && (!Burn.HasValue || (Amount(Burn) && Burn >= .01))
                && (Compound == "OFF" || Compound == "DRY" || Compound == "WET")
                && (Previous == "DRY" || Previous == "WET") && (Mode == "NORMAL" || Mode == "SAVE" || Mode == "PUSH");
        }
        // Only the original report has a lap. Recovery and moving anchors cannot reconstruct it.
        [Newtonsoft.Json.JsonIgnore] internal double? ConfirmationLap;
        public double? Quantity, ReportedAt, Burn, Anchor, AtProgress;
        public bool Assumed;
        public string Compound = "OFF", Previous = "DRY", Mode = "NORMAL";
        public bool Max, TearOff, Repair;
        public double Add;
    }

    internal sealed class EngineerInputs
    {
        internal double? Measured, Pit, Capacity, Pace, Normal, Push, Save, TyreSeconds, LaneLoss;
        internal double Margin;
        internal bool RepairAvailable;
        internal PitServiceRegulation Regulation;
        internal double NecPercent;
        internal Func<double, double, PitServiceTimeResult> Service;
    }

    internal sealed partial class EngineerSession
    {
        private EngineerInputs _inputs;
        private double? _previewFuel, _previewBurn, _previewProgress, _previewTime, _exitProgress;
        internal double? EditProgress => Ready && _lane == false && !_skewSince.HasValue ? Progress : null;
        private bool CanAssume => _canAssume && _exitProgress.HasValue && EditProgress.HasValue &&
            !_inputs.Measured.HasValue && _inputs.Capacity > 0 && Burn > 0;
        private string _previewToken;
        private bool _canAssume;
        private double? _laneFuel;
        private EngineerOperations Ops => Record?.Operations;
        private bool Ready => !_guidancePending && Available && _published?.Fresh == true && _published.Generation == _generation &&
            _inputs != null && Ops != null;
        internal string EditToken => Ready ? _generation + "/" + Ops.Revision : "";
        private double? Burn => Ops.Burn ?? _inputs.Normal;
        private double? Push => _inputs.Push >= Burn && Burn > 0 ? _inputs.Push : null;
        private double? Economy => _inputs.Save <= Burn && _inputs.Save > 0 ? _inputs.Save : null;
        private double? Balance
        {
            get
            {
                if (_inputs.Measured.HasValue) return _inputs.Measured;
                var distance = Progress - Ops.AtProgress;
                var amount = Ops.Anchor - distance * Burn;
                return distance >= 0 && amount >= 0 ? amount : null;
            }
        }

        private void BreakAnchor()
        {
            _inputs = null;
            _previewToken = null;
            _canAssume = false;
            _laneFuel = _exitProgress = null;
            if (Ops == null) return;
            Ops.Anchor = Ops.AtProgress = null;
            Ops.Assumed = false;
            Ops.Revision++;
        }

        internal void SetInputs(EngineerInputs inputs)
        {
            lock (Sync)
            {
                if (!Available) return;
                if (inputs.Pace == null && Record.Current?.LastThree > 0)
                    inputs.Pace = Record.Current.LastThree;
                if (_lane == true && inputs.Measured.HasValue)
                {
                    if (!_laneFuel.HasValue) _laneFuel = inputs.Measured;
                    if (inputs.Measured > _laneFuel + 1) _canAssume = true;
                }
                if (inputs.Measured.HasValue && _lane == false)
                    _canAssume = false;
                if (inputs.Measured.HasValue && _lane == false && Progress.HasValue && !_skewSince.HasValue)
                {
                    Ops.Anchor = inputs.Measured;
                    Ops.AtProgress = Progress;
                    Ops.Assumed = false;
                }
                _inputs = inputs;
            }
        }

        private static bool Valid(double? n) => n >= 0 && n < double.PositiveInfinity;
        internal bool Confirm(string token, double quantity, double burn, bool assumed = false,
            double? observedProgress = null, double? observedTime = null)
        {
            lock (Sync)
            {
                if (!Ready || token != EditToken || !Progress.HasValue || _skewSince.HasValue || _lane != false ||
                    !Valid(quantity) || !Valid(burn) || burn < 0.01 || quantity > _inputs.Capacity ||
                    (assumed && !CanAssume)) return false;
                // A prefilled quantity belongs to the observation that opened the editor.
                double? origin = assumed ? _exitProgress : observedProgress ?? Progress;
                double adopted = Math.Round(burn, 2, MidpointRounding.AwayFromZero);
                if (!(Progress >= origin && quantity >= (Progress - origin) * adopted)) return false;
                Ops.Anchor = quantity;
                Ops.AtProgress = origin;
                Ops.Burn = adopted;
                Ops.Assumed = assumed;
                if (!assumed)
                {
                    Ops.Quantity = quantity;
                    Ops.ReportedAt = observedTime ?? Clock;
                    Ops.ConfirmationLap = Math.Floor(origin.Value) + 1;
                }
                _canAssume = false;
                return CommitOperation();
            }
        }

        private bool CommitOperation()
        {
            Ops.Revision++;
            _previewToken = null;
            Save();
            return true;
        }

        private static bool AnyService(EngineerOperations o) => o.Max || o.Add > 0 || o.TearOff || o.Repair || o.Compound != "OFF";

        internal bool Act(string action)
        {
            lock (Sync)
            {
                if (action == "Cancel") { _previewToken = null; return true; }
                if (!Ready) return false;
                var o = Ops;
                if (action == "ToggleServices") action = AnyService(o) ? "Clear" : "Select";
                switch (action)
                {
                    case "Preview":
                        if (!EditProgress.HasValue) return false;
                        _previewProgress = Balance.HasValue ? Progress : null;
                        _previewTime = Balance.HasValue ? Clock : null;
                        _previewToken = EditToken;
                        _previewFuel = Balance;
                        _previewBurn = Burn;
                        return true;
                    case "LitreUp": case "LitreDown": case "BurnUp": case "BurnDown":
                        if (_previewToken != EditToken) return false;
                        if (action.StartsWith("Litre", StringComparison.Ordinal))
                            _previewFuel = Math.Min(_inputs.Capacity ?? double.MaxValue,
                                Math.Max(0, (_previewFuel ?? 0) + (action == "LitreUp" ? 1 : -1)));
                        else
                            _previewBurn = Math.Max(0, Math.Round((_previewBurn ?? 0) + (action == "BurnUp" ? 0.1 : -0.1), 2));
                        return true;
                    case "Apply":
                        return _previewFuel.HasValue && _previewBurn.HasValue &&
                            Confirm(_previewToken, _previewFuel.Value, _previewBurn.Value, false, _previewProgress, _previewTime);
                    case "AssumeFull":
                        return _inputs.Capacity > 0 && Burn > 0 &&
                            Confirm(EditToken, _inputs.Capacity.Value, Burn.Value, true);
                    case "ZeroMax": o.Max = !o.Max; o.Add = 0; break;
                    case "AddUp": case "AddDown":
                        if (!(_inputs.Capacity > 0)) return false;
                        o.Add = Math.Min(_inputs.Capacity.Value, Math.Max(0,
                            (o.Max ? _inputs.Capacity.Value : o.Add) + (action == "AddUp" ? 1 : -1)));
                        o.Max = false;
                        break;
                    case "Tyres":
                        o.Compound = o.Compound == "OFF" ? "DRY" : o.Compound == "DRY" ? "WET" : "OFF";
                        if (o.Compound != "OFF") o.Previous = o.Compound;
                        break;
                    case "TearOff": o.TearOff = !o.TearOff; break;
                    case "Repair":
                        if (!_inputs.RepairAvailable && !o.Repair) return false;
                        o.Repair = !o.Repair;
                        break;
                    case "Clear": case "Select":
                        o.Max = o.TearOff = action == "Select";
                        o.Add = 0;
                        o.Repair = false;
                        o.Compound = o.Max ? o.Previous : "OFF";
                        break;
                    case "Push": case "Normal": case "Save":
                        if ((action == "Push" && !(Push > 0)) || (action == "Save" && !(Economy > 0)))
                            return false;
                        o.Mode = action.ToUpperInvariant();
                        break;
                    default: return false;
                }
                return CommitOperation();
            }
        }

        private static readonly string[] OperationsFields =
        {
            "Fuel", "Burn", "BurnSource", "FuelSource", "Confirmed", "AgeSec", "Reminder", "PreviewFuel", "PreviewBurn",
            "Reserve", "Mode", "Push", "Normal", "Save", "Target", "Reach", "PitLap", "StintRemaining",
            "StintRemainingSec", "FuelAdd", "Tyres", "TearOff", "Repair", "RepairAvailable", "BoxSec", "LossSec",
            "CanAssume", "Revision", "ServiceAction", "ConfirmedLap", "ReachPush", "ReachNormal", "ReachSave",
            "ServiceRule", "NecPercent", "LaneLossSec", "TyreServiceSec", "RefuelSec"
        };

        internal static readonly string[] LocalActions =
        {
            "Preview", "Cancel", "LitreUp", "LitreDown", "BurnUp", "BurnDown", "Apply", "AssumeFull",
            "ZeroMax", "AddUp", "AddDown", "Tyres", "TearOff", "Repair", "Clear", "Select", "ToggleServices", "Push", "Normal", "Save"
        };

        private void RegisterOperations(Action<string, Func<object>> attach)
        {
            foreach (var field in OperationsFields) attach("RE." + field, () => Operation(field));
        }

        internal object Operation(string field)
        {
            lock (Sync)
            {
                if (!Ready) return null;
                var o = Ops;
                var input = _inputs;
                var fuel = Balance;
                var age = Clock - o.ReportedAt;
                var burn = Burn;
                var reserve = burn * input.Margin;
                switch (field)
                {
                    case "ServiceAction": return AnyService(o) ? "CLEAR ALL" : "SELECT ALL";
                    case "Fuel": return fuel;
                    case "Burn": case "Normal": return burn;
                    case "FuelSource": return input.Measured.HasValue ? "MEASURED" : !fuel.HasValue ? "UNKNOWN" :
                        o.Assumed ? "ASSUMED EST" : "EST";
                    case "Confirmed": return o.Quantity;
                    case "ConfirmedLap": return o.ConfirmationLap;
                    case "LaneLossSec": return input.LaneLoss > 0 ? input.LaneLoss : null;
                    case "ServiceRule":
                        switch (input.Regulation)
                        {
                            case PitServiceRegulation.ImsaSimultaneous: return "IMSA · SIMULTANEOUS";
                            case PitServiceRegulation.NecSimultaneous: return "NEC · SIMULTANEOUS";
                            default: return "DEFAULT · SEQUENTIAL";
                        }
                    case "NecPercent": return input.Regulation == PitServiceRegulation.NecSimultaneous
                        ? (object)PitServiceTimeModel.NormalizeNecRefuelRatePercent(input.NecPercent) : null;
                    case "AgeSec": return age;
                    case "Reminder": return !input.Measured.HasValue && (!age.HasValue || age >= 1200);
                    case "PreviewFuel": return _previewToken == EditToken ? _previewFuel : null;
                    case "PreviewBurn": return _previewToken == EditToken ? _previewBurn : null;
                    case "Reserve": return reserve;
                    case "Mode": return o.Mode;
                    case "Push": return Push;
                    case "BurnSource": return o.Burn.HasValue ? "MANUAL" : burn.HasValue ? "INHERITED" : "--";
                    case "Save": return Economy;
                    case "FuelAdd": return o.Max ? "MAX" : o.Add.ToString("0.#", CultureInfo.InvariantCulture) + " L";
                    case "Tyres": return o.Compound;
                    case "TearOff": return o.TearOff;
                    case "Repair": return o.Repair;
                    case "RepairAvailable": return input.RepairAvailable;
                    case "Revision": return o.Revision;
                    case "CanAssume": return CanAssume;
                }

                if (!(fuel > reserve && burn > 0 && input.Pit >= 0 && input.Pit <= 1 && Progress.HasValue)) return null;
                double? selected = o.Mode == "SAVE" ? Economy : o.Mode == "PUSH" ? Push : burn;
                var reach = StintFuelMath.Calculate((fuel - reserve).Value, burn.Value,
                    Economy ?? burn.Value, Push ?? burn.Value, Progress.Value % 1, input.Pit.Value);
                // Fallback inputs keep the selected calculation intact, never publish a substituted band.
                if (field == "ReachNormal") return reach.Stable >= 0 ? (object)(reach.Stable + reach.Fraction) : null;
                if (field == "ReachPush") return Push > 0 && reach.Push >= 0 ? (object)(reach.Push + reach.Fraction) : null;
                if (field == "ReachSave") return Economy > 0 && reach.Economy >= 0 ? (object)(reach.Economy + reach.Fraction) : null;
                if (!(selected > 0)) return null;
                double laps = o.Mode == "SAVE" ? reach.Economy : o.Mode == "PUSH" ? reach.Push : reach.Stable;
                if (laps < 0) return null;
                var distance = laps + reach.Fraction;
                switch (field)
                {
                    case "Target": return Economy > 0 && Push > 0 && reach.Target >= Economy && reach.Target <= Push && distance > 0 && distance * reach.Target <= fuel - reserve + .00001 ? (object)reach.Target : null;
                    case "Reach": return distance;
                    case "PitLap": return Math.Floor(Progress.Value + distance) + 1;
                    case "StintRemainingSec": return distance * input.Pace;
                    case "StintRemaining": return Duration(distance * input.Pace);
                }
                if (o.Repair || !(input.Capacity > 0) || input.Service == null ||
                    (o.Compound != "OFF" && !(input.TyreSeconds > 0))) return null;
                var space = Math.Max(0, input.Capacity.Value - Math.Max(0, fuel.Value - distance * selected.Value));
                var service = input.Service(o.Max ? space : Math.Min(o.Add, space), o.Compound == "OFF" ? 0 : input.TyreSeconds.Value);
                if (field == "TyreServiceSec") return service?.TyreSeconds;
                if (field == "RefuelSec") return service?.FuelSeconds;
                var box = service?.ServiceSecondsWithOverhead;
                if (field == "BoxSec") return box;
                return field == "LossSec" && input.LaneLoss > 0 ? box + input.LaneLoss : null;
            }
        }
    }
}
