using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LaunchPlugin
{
    // Only the observation for the current subject and callback may populate these fields.
    // Selection, remaining time and a completed fuel receipt are never work confirmations.
    [Flags]
    internal enum EngineerWork { Fuel = 1, Tyres = 2, TearOff = 4, Repair = 8, Optional = 16 }

    internal sealed class EngineerPitSample
    {
        internal double? Mandatory, Optional, ExitSeconds;
        internal bool? OptionalSelected { get; set; }
        internal int? Changed { get; set; }
        internal EngineerWork? Required { get; set; }
        internal EngineerWork Verified { get; set; }
        internal bool Complete => Required.HasValue && Required.Value != 0 &&
            (Verified & Required.Value) == Required.Value && Mandatory == 0 &&
            (Optional == 0 || OptionalSelected == false && Optional > 0) &&
            (!Required.Value.HasFlag(EngineerWork.Tyres) || Changed == 4);
    }

    internal sealed partial class EngineerSession
    {
        private NumericEntry _uplift;
        private bool _adjustVisit, _showSetup;
        private double? _compoundSince;
        private string _mismatch;
        private EngineerStint _pitVisit, _summary;
        private double? _summaryEnd, _boxTime;
        private bool _inBox, _boxInterrupted;
        private int? _exitRank;
        private static readonly CultureInfo PitCulture = CultureInfo.InvariantCulture;

        // Raw, explicit restriction only. The Fuel Model performs all normalization and multiplication.
        internal static double? PermittedCapacity(double cap, string source, object restriction)
        {
            var pct = EngineerContext.Numeric(restriction);
            double minimum = restriction is float ? (double).01f : .01;
            return source == "raw" && pct >= minimum && pct <= 100 && cap > 0 && Valid(cap) ? (double?)cap : null;
        }

        internal static bool? WetTrack(object actual, object declared)
        {
            // Moist and Damp are distinct conditions. Do not invent a crossover threshold.
            var code = EngineerContext.Integer(actual);
            if (actual == null || code == 0) return EngineerContext.Flag(declared) == true ? (bool?)true : null;
            if (code == 1) return false;
            return code >= 4 && code <= 7 ? (bool?)true : null;
        }

        private void CheckCompound()
        {
            string conflict = !Ready || !_inputs.Wet.HasValue ? null :
                _inputs.Wet.Value && Ops.Compound == "DRY" ? "WET TRACK" :
                !_inputs.Wet.Value && Ops.Compound == "WET" ? "DRY TRACK" : null;
            if (conflict == _mismatch) return;
            _mismatch = conflict;
            _compoundSince = conflict == null ? null : Clock;
            _dismissed.Remove("compound");
            if (_alertKey == "compound") _display["Message"] = "";
        }

        private bool PitReady => Ready && _lastObservation?.Fresh == true &&
            _lastObservation.Player == _published.Player && _lastObservation.Active == _published.Active &&
            _lastObservation.Local == _published.Local && _lastObservation.Driving == _published.Driving &&
            _lastObservation.Spectating == _published.Spectating && _published.Driving.HasValue &&
            _published.Spectating.HasValue && _published.Active > 0 && !_padRejoin && _pad == null;
        private bool UpliftReady => PitReady && _inputs.Capacity > 0 && !_skewSince.HasValue &&
            (_lane == false || _adjustVisit || _dismissPit || !_inputs.AutoPit) &&
            (!_display.TryGetValue("Message", out var m) || string.IsNullOrEmpty(m as string));

        private string UpliftProblem(out int litres)
        {
            litres = 0;
            if (!UpliftReady || _uplift?.Token != EditToken) return "REOPEN ENTRY";
            if (_uplift.Error != null) return _uplift.Error;
            if (_uplift.Text.Length == 0) return "ENTER WHOLE LITRES";
            if (!int.TryParse(_uplift.Text, NumberStyles.None, PitCulture, out litres) || litres > _inputs.Capacity)
                return "EXCEEDS REQUEST LIMIT";
            return null;
        }

        private bool SetRequest(bool maximum, double litres)
        {
            if (!Valid(litres) || maximum && litres != 0) return false;
            if (Ops.Max == maximum && Ops.Add == litres) return true;
            Ops.Max = maximum;
            Ops.Add = litres;
            return CommitOperation();
        }

        private bool UpliftAction(string action)
        {
            if (action == "UpliftCancel") { _uplift = null; return true; }
            if (!UpliftReady || _uplift != null && _uplift.Token != EditToken)
            {
                _uplift = null;
                return false;
            }
            if (action == "UpliftOpen" && _uplift == null)
            {
                _summary = null;
                _uplift = new NumericEntry { Token = EditToken };
                return true;
            }
            if (_uplift == null) return false;
            if (action == "UpliftSet")
            {
                if (UpliftProblem(out var litres) != null) return false;
                _uplift = null;
                return SetRequest(false, litres);
            }
            return action != "UpliftPoint" && _uplift.Key("Pad" + action.Substring("Uplift".Length));
        }

        private double? PitSpace()
        {
            if (_lane != false || _skewSince.HasValue || !(_inputs.Permitted > 0) ||
                !Valid(_inputs.Permitted) || !Valid(Balance) || Balance > _inputs.Permitted) return null;
            double? selected = Ops.Mode == "SAVE" ? Economy : Ops.Mode == "PUSH" ? Push : Burn;
            var distance = Operation("Reach") as double?;
            var arrival = Balance - distance * selected;
            return Valid(arrival) ? _inputs.Permitted - arrival : null;
        }

        private bool CanStepUp => !Ops.Max && Ops.Add + 1 <= _inputs.Capacity;
        private bool CanStepDown => Ops.Max ? PitSpace() > 0 : Ops.Add > 0;
        private static string Litres(double value) =>
            (Math.Floor(value * 10) / 10).ToString("0.#", PitCulture) + " L";

        private object ServiceValue(string field)
        {
            var space = PitSpace();
            if (field == "UpliftSpaceText") return space.HasValue ? Litres(space.Value) : null;

            // A valid editor changes only these preview reads. Timing and plan fields always use Ops.
            bool preview = field == "UpliftFitsText" || field == "UpliftExcess";
            int entry = 0;
            if (preview && (UpliftProblem(out entry) != null || !space.HasValue)) return null;
            bool maximum = !preview && Ops.Max;
            double requested = preview ? entry : Ops.Add;
            double? amount = !maximum && requested == 0 ? 0d :
                !space.HasValue || maximum ? space : Math.Min(space.Value, requested);
            var excess = maximum || !space.HasValue ? 0 : Math.Max(0, requested - space.Value);
            string over = excess > 0 ? "   ·   " + (Math.Ceiling(excess * 10) / 10).ToString("0.#", PitCulture) + " L OVER" : "";
            switch (field)
            {
                case "PitSpace": return space;
                case "UpliftExcess": return excess;
                case "Achievable": return amount;
                case "Excess": return space.HasValue ? (object)excess : null;
                case "SpaceText": return space.HasValue ? "EST. SPACE " + Litres(space.Value) + " AT PIT ENTRY" + over : "PIT ENTRY SPACE —";
                case "UpliftFitsText":
                case "FitsText": return !space.HasValue ? "EST. ADD —" : maximum ? "EST. ADD " + Litres(space.Value) :
                    Litres(amount.Value) + " FITS" + over;
            }

            if (Balance == 0 || Ops.Repair || _inputs.Service == null) return null;
            double? tyres = Ops.Compound == "OFF" ? 0d : _inputs.TyreSeconds > 0 ? _inputs.TyreSeconds : null;
            var service = _inputs.Service(amount ?? 0, tyres ?? 0);
            if (field == "TyreServiceSec") return tyres;
            if (service == null || amount > 0 && (!(service.EffectiveRefuelRateLps > 0) ||
                !Valid(service.EffectiveRefuelRateLps) || !Valid(service.FuelSeconds))) return null;
            if (field == "RefuelSec") return amount.HasValue ? (object)service.FuelSeconds : null;
            if (field == "RefuelDetail") return amount.HasValue && Valid(service.EffectiveRefuelRateLps) && service.EffectiveRefuelRateLps > 0
                ? Litres(amount.Value) + " AT " + service.EffectiveRefuelRateLps.ToString("0.0#", PitCulture) + " L/s" : null;
            if (!amount.HasValue || !tyres.HasValue) return null;
            if (field == "BoxSec") return service.ServiceSecondsWithOverhead;
            if (field == "LossSec") return _inputs.LaneLoss > 0 ? _inputs.LaneLoss + service.ServiceSecondsWithOverhead : null;
            if (service.Regulation == PitServiceRegulation.DefaultSequential) return null;
            if (field == "Limiting") return service.FuelSeconds > service.TyreSeconds ? "FUEL" :
                service.TyreSeconds > service.FuelSeconds ? "TYRES" : null;
            if (field != "ExtraFuel" || !(space > amount) || !(service.TyreSeconds > service.FuelSeconds) ||
                !(service.EffectiveRefuelRateLps > 0)) return null;
            // Ask the same model for the largest extra tenth that fits both constraints.
            if (space > int.MaxValue) return null;
            double low = 0, high = Math.Floor((space.Value - amount.Value) * 10);
            while (low < high)
            {
                double mid = Math.Ceiling((low + high) / 2);
                var trial = _inputs.Service(amount.Value + mid / 10, tyres.Value);
                if (trial == null || mid == low) return null;
                if (trial.ServiceSecondsWithOverhead <= service.ServiceSecondsWithOverhead) low = mid;
                else high = mid - 1;
            }
            return low > 0 ? (object)(low / 10) : null;
        }

        // Opponents owns the active player cycle. Never reuse it for the local planning horizon.
        private OpponentsEngine.PitExitSnapshot _lastExit;
        private int? _prediction;
        private void ProjectExit(EngineerFrame f, ClassFeed field, Dictionary<int, OpponentsEngine.NativeCarRow> rows,
            int? rank, double? remaining, Dictionary<string, object> view)
        {
            if (_lane != true) return;
            _prediction = null;
            var exit = field?.Exit;
            bool repeated = ReferenceEquals(exit, _lastExit);
            _lastExit = exit;
            if (exit == null || repeated || !exit.Valid || !exit.ActivePitCycle ||
                !(remaining > 120) || _pitVisit == null || f.Driving != true || f.DriverIndex != f.Player ||
                f.Local != f.Active || _pitVisit.DriverChanged || field.League != null || rank != f.Rank ||
                !(rank > 0) || exit.PlayerPositionInClass != rank || !(exit.PredictedPositionInClass > 0) ||
                string.IsNullOrEmpty(exit.PlayerIdentityKey) || !rows.TryGetValue(field.Player, out var us) ||
                !us.IsInPit || us.IdentityKey != exit.PlayerIdentityKey || !(us.CarClassID > 0)) return;

            _prediction = exit.PredictedPositionInClass;
            view["Exit.Rank"] = _prediction;
            view["Exit.Change"] = (rank.Value - _prediction.Value).ToString("+0;-0;0", PitCulture);
            void Rival(string side, int id, string number, double gap)
            {
                if (id <= 0 || id == f.Active || !Valid(gap) || !rows.Values.Any(r =>
                    r.CarClassID == us.CarClassID && r.UserID == id && SameNumber(number, r.CarNumber))) return;
                view["Exit." + side] = "#" + number.TrimStart('#');
                view["Exit." + side + "Gap"] = SignedGap(gap, side == "Ahead");
            }
            Rival("Ahead", exit.AheadUserID, exit.AheadCarNumber, exit.AheadGapSec);
            Rival("Behind", exit.BehindUserID, exit.BehindCarNumber, exit.BehindGapSec);
        }

        private void ResetPitPresentation()
        {
            _uplift = null;
            _adjustVisit = _inBox = _boxInterrupted = false;
            _summary = _pitVisit = null;
            _summaryEnd = _boxTime = _compoundSince = null;
            _mismatch = null;
            _exitRank = _prediction = null;
            // Keep the last snapshot identity as a veto across a rapid re-entry.
        }

        private void FinishPitPresentation(EngineerStint visit, EngineerFrame f, bool autoPit, bool indexedExit)
        {
            _adjustVisit = false;
            _uplift = null;
            if (!autoPit || _padRejoin || _dismissPit || visit != _pitVisit || !(visit.LaneSeconds > 0)) return;
            if (f.TeamRace == true && f.Driving != true && !indexedExit) return;
            _summary = visit; // CORE 022 can still close this exact row later in the same callback.
            _summaryEnd = Clock + 10;
            _exitRank = f.Rank > 0 ? f.Rank : null;
        }

        internal void ObserveBox(EngineerFrame f, bool? stall, bool box, double seconds)
        {
            lock (Sync)
            {
                if (f != _lastObservation || !f.Fresh || _pitVisit == null || _boxInterrupted) return;
                if (!stall.HasValue || !Valid(seconds) || stall == true && !box ||
                    _inBox && seconds < _boxTime || stall == true && !_inBox && _boxTime.HasValue)
                {
                    _boxInterrupted = true;
                    _inBox = false;
                    _boxTime = null;
                    return;
                }
                if (stall == true && _lane == true) _inBox = true;
                if (!_inBox) return;
                _boxTime = seconds;
                if (stall == false) _inBox = false;
            }
        }

        private bool SummaryActive => _inputs?.AutoPit == true && _summary != null && Clock < _summaryEnd && _lane == false &&
            !_dismissPit && !_padRejoin && _pad == null && _uplift == null;
        private object PitValue(string field)
        {
            var sample = _inputs.PitSample;
            switch (field)
            {
                case "PitReady": return PitReady && _uplift == null;
                case "CanAdd": return CanStepUp;
                case "CanSubtract": return CanStepDown;
                case "UpliftReady": return UpliftReady;
                case "UpliftActive": return _uplift != null && UpliftReady;
                case "UpliftEntry": return _uplift?.Text;
                case "UpliftCanSet": return UpliftProblem(out _) == null;
                case "UpliftHint": return UpliftProblem(out _);
                case "UpliftLimit": return _inputs.Capacity;
                case "CompoundWarning": return _mismatch;
                case "UnlimitedRepairs": return _inputs.UnlimitedRepairs;
                case "RepairCount": return _inputs.RepairsLeft;
                case "Fitted": return _inputs.Fitted;
                case "Setup": return _showSetup;
                case "VisitAdjust": return _adjustVisit && _lane == true;
                case "Phase": return _lane != true ? null : _inBox ? "IN BOX" :
                    _boxTime.HasValue ? "DEPARTURE" : _inputs.Approach ? "PIT APPROACH" : "IN PIT LANE";
                case "LaneElapsed": return _lane == true ? Clock - _pitVisit?.End : null;
                case "BoxElapsed": return _lane == true ? _boxTime : null;
                case "ExitSeconds": return _lane == true && _prediction.HasValue ? sample?.ExitSeconds : null;
                case "TeamFuel": return _lane == true && _published.Driving == true && sample != null ? _inputs.Measured : null;
                case "Mandatory": return _lane == true ? sample?.Mandatory : null;
                case "Optional": return _lane == true ? sample?.Optional : null;
                case "OptionalWork": return _lane == true ? sample?.OptionalSelected : null;
                case "NoRepairs": return _lane == true && sample?.Mandatory == 0 && sample.Optional == 0;
                case "Changed": return _inBox && sample?.Changed >= 0 && sample.Changed <= 4 ? sample.Changed : null;
                case "Complete": return _inBox && !_boxInterrupted && sample?.Complete == true;
                case "PitSummary": return SummaryActive;
            }
            if (!SummaryActive) return null;
            switch (field)
            {
                case "NetAdded": return _summary.FuelResult == EngineerFuelResult.Completed ? _summary.ActualFuelAdded : null;
                case "Receipt": return _summary.FuelResult == EngineerFuelResult.Interrupted ? "INTERRUPTED" :
                    _summary.ActualFuelAdded.HasValue ? "MEASURED NET" : "UNKNOWN";
                case "ActualBox": return _inBox ? null : _boxTime;
                case "ActualLane": return _summary.LaneSeconds;
                case "PredictedRank": return _prediction;
                case "ActualRank": return _exitRank;
                default: return null;
            }
        }
    }
}
