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
        [Newtonsoft.Json.JsonIgnore] internal double? ConfirmationLap, ConfirmationProgress;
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
        internal bool RepairAvailable, Approach;
        internal bool AutoPit { get; set; }
        internal bool UnlimitedRepairs { get; set; }
        internal double? Permitted;
        internal bool? Wet;
        internal int? RepairsLeft;
        internal string Fitted;
        internal EngineerPitSample PitSample;
        internal PitServiceRegulation Regulation;
        internal double NecPercent;
        internal Func<double, double, PitServiceTimeResult> Service;
    }

    internal sealed partial class EngineerSession
    {
        private EngineerInputs _inputs;
        private double? _exitProgress;
        // A working observation never enters the legacy event snapshot through an ordinary save.
        private double? _workingFuel, _workingAt, _workingBurn;
        private double? _pendingQuantity, _pendingProgress, _pendingTime;
        private bool _dirty, _fromReport, _tabletReported;
        private string _tabletToken;
        private EngineerFrame _consumedFrame;
        private long _editGeneration;
        private bool Editable => EditProgress.HasValue && !_observedEntry && _visit == null && !_visitPending &&
            _lastObservation?.Fresh == true &&
            _published.Local == _lastObservation.Local && _published.Active == _lastObservation.Active &&
            _published.Spectating == _lastObservation.Spectating && _published.Driving == _lastObservation.Driving &&
            _published.Active > 0 && _published.Local > 0 &&
            _published.Driving.HasValue && _published.Spectating.HasValue &&
            (_published.Driving == false || (_published.Spectating == false && _published.Local == _published.Active));
        private bool CanConfirm => Editable && !_inputs.Measured.HasValue && Balance.HasValue &&
            Burn >= .01 && !((_pendingQuantity ?? Balance) > _inputs.Capacity) &&
            (_dirty || Ops.ReportedAt != Clock);
        private void ClearPending()
        {
            _pendingQuantity = _pendingProgress = _pendingTime = null;
        }
        private void ClearWorking()
        {
            ClearPending();
            _workingFuel = _workingAt = _workingBurn = null;
            _dirty = _fromReport = false;
            CloseTablet();
            _editGeneration++;
        }
        internal double? EditProgress => Ready && _lane == false && !_skewSince.HasValue ? Progress : null;
        private bool CanAssume => _canAssume && _exitProgress.HasValue && EditProgress.HasValue &&
            !_inputs.Measured.HasValue && _inputs.Capacity > 0 && Burn > 0;
        private string _previewToken;
        private double? _previewFuel, _previewBurn;
        private bool _canAssume;
        private double? _laneFuel;
        private EngineerOperations Ops => Record?.Operations;
        private bool Ready => !_guidancePending && Available && _published?.Fresh == true && _published.Generation == _generation &&
            _inputs != null && Ops != null;
        internal string EditToken => Ready ? _generation + "/" + _editGeneration + "/" + Ops.Revision : "";
        private int? _reservePercent;
        private double EffectiveMargin => _reservePercent.HasValue ? _reservePercent.Value / 100d : _inputs.Margin;
        private double? Burn => _workingBurn ?? Ops.Burn ?? _inputs.Normal;
        private double? Push => _inputs.Push >= Burn && Burn > 0 ? _inputs.Push : null;
        private double? Economy => _inputs.Save <= Burn && _inputs.Save > 0 ? _inputs.Save : null;
        private double? Balance => _inputs.Measured ?? Estimate(Burn);

        private double? Estimate(double? rate)
        {
            var distance = Progress - (_workingAt ?? Ops.AtProgress);
            var amount = (_workingFuel ?? Ops.Anchor) - distance * rate;
            return distance >= 0 && amount >= 0 ? amount : null;
        }

        private void SetWorkingAnchor(double? amount)
        {
            _workingFuel = amount;
            _workingAt = amount.HasValue ? Progress : null;
            if (!amount.HasValue)
            {
                Ops.Anchor = Ops.AtProgress = null;
                ClearPending();
            }
        }

        private void BreakAnchor()
        {
            _inputs = null;
            _previewToken = null;
            ClearWorking();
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
                if (!Valid(inputs.Measured)) inputs.Measured = null;
                if (!(inputs.Capacity > 0 && Valid(inputs.Capacity))) inputs.Capacity = null;
                if (!(inputs.Normal > 0 && Valid(inputs.Normal))) inputs.Normal = null;
                bool rateChanged = _inputs != null && !_workingBurn.HasValue && !Ops.Burn.HasValue &&
                    _inputs.Normal != inputs.Normal;
                if (rateChanged && !inputs.Measured.HasValue)
                {
                    // The inherited basis can also change between two unconfirmed observations.
                    SetWorkingAnchor(_skewSince.HasValue || !inputs.Normal.HasValue ? null : Estimate(_inputs.Normal));
                }
                // Lane edges withdraw the previous input before the first post-exit sample.
                if (!inputs.AutoPit) _summary = null;
                if (_inputs != null && _inputs.AutoPit != inputs.AutoPit)
                {
                    _adjustVisit = false;
                    _uplift = null;
                    _summary = null;
                }
                if (_inputs != null && (_inputs.Measured.HasValue != inputs.Measured.HasValue ||
                    _inputs.Capacity != inputs.Capacity || rateChanged ||
                    (!_reservePercent.HasValue && _inputs.Margin != inputs.Margin)))
                {
                    _editGeneration++;
                    CloseTablet();
                }
                if (inputs.Measured.HasValue)
                {
                    // Supersede a pending quantity even at a staggered wrap. Never revive it on withdrawal.
                    ClearPending();
                    _workingFuel = _workingAt = null;
                    _fromReport = false;
                    if (_skewSince.HasValue || !Progress.HasValue) Ops.Anchor = Ops.AtProgress = null;
                }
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
        // Explicit legacy report / existing assumed-exit path. A measurement still wins.
        internal bool Confirm(string token, double quantity, double burn, bool assumed = false)
        {
            lock (Sync)
            {
                if (!EditProgress.HasValue || token != EditToken || !Valid(quantity) || !Valid(burn) ||
                    burn < .01 || quantity > _inputs.Capacity || (assumed && !CanAssume)) return false;
                var origin = assumed ? _exitProgress : Progress;
                var adopted = Math.Round(burn, 2, MidpointRounding.AwayFromZero);
                if (!(Progress >= origin && quantity >= (Progress - origin) * adopted)) return false;
                ClearWorking();
                Ops.Anchor = quantity;
                Ops.AtProgress = origin;
                Ops.Burn = adopted;
                Ops.Assumed = assumed;
                if (!assumed) Report(quantity, origin.Value, Clock.Value);
                _canAssume = false;
                return CommitOperation();
            }
        }

        private void Report(double quantity, double progress, double time)
        {
            Ops.Quantity = quantity;
            Ops.ReportedAt = time;
            Ops.ConfirmationProgress = progress;
            Ops.ConfirmationLap = Math.Floor(progress) + 1;
            _fromReport = !_inputs.Measured.HasValue;
        }

        internal bool EditFuel(string token, double? quantity, double? rate)
        {
            lock (Sync)
            {
                if (!Editable || token != EditToken || (!quantity.HasValue && !rate.HasValue) ||
                    (quantity.HasValue && (!Valid(quantity) || _inputs.Measured.HasValue || quantity > _inputs.Capacity)) ||
                    (rate.HasValue && (!Valid(rate) || rate < .01 || rate > _inputs.Capacity))) return false;
                var adopted = rate.HasValue ? Math.Round(rate.Value, 2, MidpointRounding.AwayFromZero) : Burn;
                if (!(adopted >= .01) || (!quantity.HasValue && adopted == Burn)) return false;

                // Settle the entire previous segment before assigning the new rate.
                var current = quantity ?? Balance;
                if (quantity.HasValue)
                {
                    _pendingQuantity = quantity;
                    _pendingProgress = Progress;
                    _pendingTime = Clock;
                    _canAssume = false;
                }
                if (!_inputs.Measured.HasValue) SetWorkingAnchor(current);
                if (rate.HasValue) _workingBurn = adopted;
                _dirty = true;
                _fromReport = false;
                return CommitOperation(false);
            }
        }

        internal bool ConfirmFuel(string token)
        {
            lock (Sync)
            {
                if (!CanConfirm || token != EditToken) return false;
                var current = Balance.Value;
                var burn = Burn.Value;
                Report(_pendingQuantity ?? current, _pendingProgress ?? Progress.Value, _pendingTime ?? Clock.Value);
                // The reported reading and today's corrected balance need not coincide.
                Ops.Anchor = current;
                Ops.AtProgress = Progress;
                Ops.Burn = burn;
                Ops.Assumed = false;
                _workingFuel = _workingAt = _workingBurn = null;
                _dirty = _canAssume = false;
                ClearPending();
                return CommitOperation();
            }
        }

        internal bool AdjustFuel(string token, string action)
        {
            lock (Sync)
            {
                if (!Editable || token != EditToken) return false;
                switch (action)
                {
                    case "FuelPlus": case "FuelMinus":
                        if (!Balance.HasValue || _inputs.Measured.HasValue) return false;
                        var litres = Balance.Value + (action == "FuelPlus" ? 1 : -1);
                        return EditFuel(token, litres, null);
                    case "RatePlus": case "RateMinus":
                        return EditFuel(token, null, Burn + (action == "RatePlus" ? .05 : -.05));
                    case "ReserveUp": case "ReserveDown": case "InheritReserve":
                        int? next = null;
                        if (action != "InheritReserve")
                        {
                            // Directional first step from a non-grid inherited setting. Leave it exact until tapped.
                            var percent = EffectiveMargin * 100;
                            if (!(percent >= 0 && percent <= 30)) return false;
                            next = 5 * (int)(action == "ReserveUp" ? Math.Floor(percent / 5) + 1 :
                                Math.Ceiling(percent / 5) - 1);
                            if (next < 0 || next > 30) return false;
                        }
                        if (next == _reservePercent) return false;
                        _reservePercent = next;
                        return CommitOperation(ProtectReserve());
                    case "ConfirmFuel": return ConfirmFuel(token);
                    default: return false;
                }
            }
        }

        private bool TabletEdit(string action)
        {
            // Native triggers carry no revision or delivery ID. Bind to entry and consume
            // at most one successful edit per published frame, including concurrent taps.
            if (_pad != null || _tabletToken != EditToken || _consumedFrame == _published ||
                (action == "ConfirmFuel" && _tabletReported) || !AdjustFuel(_tabletToken, action))
                return false;
            FinishTabletEdit(action == "ConfirmFuel");
            return true;
        }

        private void FinishTabletEdit(bool reported)
        {
            if (reported || _dirty) _tabletReported = reported;
            _consumedFrame = _published;
            _tabletToken = EditToken;
        }

        private bool CommitOperation(bool persist = true)
        {
            _pad = _uplift = null;
            Ops.Revision++;
            CheckCompound();
            _previewToken = null;
            if (persist) Save();
            return true;
        }

        private static bool AnyService(EngineerOperations o) => o.Max || o.Add > 0 || o.TearOff || o.Repair || o.Compound != "OFF";

        internal bool Act(string action)
        {
            lock (Sync)
            {
                if (action == "CloseSummary") { _summary = null; return true; }
                if (action == "ClosePit")
                {
                    _uplift = null;
                    _summary = null;
                    _showSetup = _adjustVisit = false;
                    return true;
                }
                if (action != null && action.StartsWith("Uplift", StringComparison.Ordinal)) return UpliftAction(action);
                if (_uplift != null) return false;
                if (action == "OpenFuel") _summary = null;
                if (action == "CloseFuel") { CloseTablet(); return true; }
                if (action == "Cancel") { _previewToken = null; return true; }
                if (action != null && action.StartsWith("Pad", StringComparison.Ordinal)) return PadAction(action);
                if (!Ready) return false;
                var o = Ops;
                if (action == "VisitAdjust")
                {
                    if (!PitReady || !_inputs.AutoPit || _lane != true || _dismissPit) return false;
                    _adjustVisit = true;
                    return true;
                }
                if (action == "ToggleSetup") { if (!PitReady) return false; _showSetup = !_showSetup; return true; }
                if (action == "ToggleServices") action = AnyService(o) ? "Clear" : "Select";
                switch (action)
                {
                    case "OpenFuel":
                        _pad = null;
                        _tabletReported = false;
                        _tabletToken = Editable ? EditToken : null;
                        return _tabletToken != null;
                    case "FuelPlus": case "FuelMinus": case "RatePlus": case "RateMinus":
                    case "ReserveUp": case "ReserveDown": case "InheritReserve":
                    case "ConfirmFuel": return TabletEdit(action);
                    // Old dashboards may inspect a read-only opening snapshot. Never
                    // interpret their draft controls as immediate edits or confirmation.
                    case "Preview":
                        if (!EditProgress.HasValue) return false;
                        _previewToken = EditToken;
                        _previewFuel = Balance;
                        _previewBurn = Burn;
                        return true;
                    case "AssumeFull":
                        return _inputs.Capacity > 0 && Burn > 0 &&
                            Confirm(EditToken, _inputs.Capacity.Value, Burn.Value, true);
                    case "ZeroMax": return PitReady && SetRequest(!o.Max, 0);
                    case "Zero": return PitReady && SetRequest(false, 0);
                    case "Max": return PitReady && SetRequest(true, 0);
                    case "AddUp": return PitReady && CanStepUp && SetRequest(false, o.Add + 1);
                    case "AddDown":
                        if (!PitReady || !CanStepDown) return false;
                        return SetRequest(false, Math.Max(0, (o.Max ? Math.Floor(PitSpace().Value) : o.Add) - 1));
                    case "Tyres":
                        if (!PitReady) return false;
                        o.Compound = o.Compound == "OFF" ? "DRY" : o.Compound == "DRY" ? "WET" : "OFF";
                        if (o.Compound != "OFF") o.Previous = o.Compound;
                        break;
                    case "TearOff": if (!PitReady) return false; o.TearOff = !o.TearOff; break;
                    case "Repair":
                        if (!PitReady || (!_inputs.RepairAvailable && !o.Repair)) return false;
                        o.Repair = !o.Repair;
                        break;
                    case "Clear": case "Select":
                        if (!PitReady) return false;
                        bool all = action == "Select";
                        if (o.Max == all && o.TearOff == all && o.Add == 0 && !o.Repair &&
                            o.Compound == (all ? o.Previous : "OFF")) return true;
                        o.Max = o.TearOff = all;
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
            "PitReady", "CanAdd", "CanSubtract", "UpliftReady", "UpliftActive", "UpliftEntry", "UpliftCanSet", "UpliftHint",
            "UpliftSpaceText", "UpliftFitsText", "UpliftExcess",
            "UpliftLimit", "UnlimitedRepairs", "CompoundWarning", "RepairCount", "Fitted", "Setup", "VisitAdjust", "Phase", "LaneElapsed",
            "BoxElapsed", "ExitSeconds", "TeamFuel", "Mandatory", "Optional", "OptionalWork", "NoRepairs", "Changed",
            "Complete", "PitSummary", "NetAdded", "Receipt", "ActualBox", "ActualLane", "PredictedRank", "ActualRank",
            "PitSpace", "Achievable", "Excess", "FitsText", "SpaceText", "RefuelDetail", "Limiting", "ExtraFuel",
            "PitDuration", "ReportDuration", "PadReady", "PadActive", "PadIsFuel", "PadEntry", "PadHint", "PadCanSet", "PadCorrection",
            "ReportAge", "FuelEditorReady", "FuelDirty", "CanConfirm", "TabletCanConfirm", "FuelEditable", "Fuel", "Burn", "BurnSource", "FuelSource", "Confirmed", "AgeSec", "Reminder", "PreviewFuel", "PreviewBurn",
            "ReservePercent", "ReserveLocal", "Reserve", "Mode", "Push", "Normal", "Save", "Target", "Reach", "PitLap", "StintRemaining",
            "StintRemainingSec", "FuelAdd", "Tyres", "TearOff", "Repair", "RepairAvailable", "BoxSec", "LossSec",
            "CanAssume", "Revision", "ServiceAction", "ConfirmedLap", "ReachPush", "ReachNormal", "ReachSave",
            "ServiceRule", "NecPercent", "LaneLossSec", "TyreServiceSec", "RefuelSec"
        };

        internal static readonly string[] LocalActions =
        {
            "PadFuel", "PadBurn", "PadBack", "PadPoint", "PadCancel", "PadSetFuel", "PadSetBurn",
            "Pad0", "Pad1", "Pad2", "Pad3", "Pad4", "Pad5", "Pad6", "Pad7", "Pad8", "Pad9",
            "ReserveUp", "ReserveDown", "InheritReserve", "OpenFuel", "CloseFuel", "FuelPlus", "FuelMinus", "RatePlus", "RateMinus", "ConfirmFuel",
            "Preview", "Cancel", "LitreUp", "LitreDown", "BurnUp", "BurnDown", "Apply", "AssumeFull",
            "CloseSummary", "Zero", "Max", "ToggleSetup", "ClosePit", "VisitAdjust", "UpliftOpen", "UpliftCancel", "UpliftSet", "UpliftBack",
            "Uplift0", "Uplift1", "Uplift2", "Uplift3", "Uplift4", "Uplift5", "Uplift6", "Uplift7", "Uplift8", "Uplift9",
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
                var reserve = burn * EffectiveMargin;
                switch (field)
                {
                    case "UpliftSpaceText": case "UpliftFitsText": case "UpliftExcess":
                    case "PitSpace": case "Achievable": case "Excess": case "FitsText": case "SpaceText":
                    case "RefuelDetail": case "Limiting": case "ExtraFuel":
                    case "TyreServiceSec": case "RefuelSec": case "BoxSec": case "LossSec":
                        return ServiceValue(field);
                    case "ServiceAction": return AnyService(o) ? "CLEAR ALL" : "SELECT ALL";
                    case "PadReady": return PadReady;
                    case "PadActive": return _pad != null && PadReady;
                    case "PadIsFuel": return _pad?.Fuel;
                    case "PadEntry": return _pad?.Text;
                    case "PadCorrection": return _pad?.Error != null;
                    case "PadCanSet": return PadProblem(out _) == null;
                    case "PadHint": return PadProblem(out _);
                    case "ReportDuration": return ShortDuration(age);
                    case "ReportAge": return Duration(age);
                    case "FuelEditorReady": return Editable && _tabletToken == EditToken;
                    case "FuelDirty": return _dirty;
                    case "CanConfirm": return CanConfirm;
                    case "TabletCanConfirm": return _pad == null && CanConfirm && !_tabletReported && _tabletToken == EditToken;
                    case "FuelEditable": return Editable;
                    case "Fuel": return fuel;
                    case "Burn": case "Normal": return burn;
                    case "FuelSource": return input.Measured.HasValue ? "MEASURED" : !fuel.HasValue ? "UNKNOWN" :
                        _dirty ? "WORKING EST" : o.Assumed ? "ASSUMED EST" : "EST";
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
                    case "ReservePercent": return EffectiveMargin * 100;
                    case "ReserveLocal": return _reservePercent.HasValue;
                    case "Reserve": return reserve;
                    case "Mode": return o.Mode;
                    case "Push": return Push;
                    case "BurnSource": return _workingBurn.HasValue || o.Burn.HasValue ? "MANUAL" : burn.HasValue ? "INHERITED" : "--";
                    case "Save": return Economy;
                    case "FuelAdd": return o.Max ? "MAX" : o.Add.ToString("0.#", CultureInfo.InvariantCulture) + " L";
                    case "Tyres": return o.Compound;
                    case "TearOff": return o.TearOff;
                    case "Repair": return o.Repair;
                    case "RepairAvailable": return input.RepairAvailable;
                    case "Revision": return o.Revision;
                    case "CanAssume": return CanAssume;
                }

                switch (field)
                {
                    case "ReachNormal": case "ReachPush": case "ReachSave": case "Reach": case "Target":
                    case "PitLap": case "StintRemainingSec": case "PitDuration": case "StintRemaining": break;
                    default: return PitValue(field);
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
                    case "PitDuration": return ShortDuration(distance * input.Pace);
                    case "StintRemaining": return Duration(distance * input.Pace);
                }
                return null;
            }
        }
    }
}
