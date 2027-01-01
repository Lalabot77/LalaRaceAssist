using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LaunchPlugin
{
    // This is a planning decision about one existing history row, never a fuel input.
    // Replace the object on correction so queued save snapshots keep their own version.
    internal sealed class EngineerServiceDecision
    {
        public int Run, Revision;
        public string Request, Basis, Choice, Fuel, Tyres;
        public double? ReportedLitres;
        public bool WasAssumed;
        internal bool Advances => Choice == "Assumed" || Choice == "Confirmed" ||
            Choice == "Deviation" || Choice == "Observer assumption";
        internal bool Valid() => Run > 0 && Run < 240 && Revision > 0 &&
            !string.IsNullOrEmpty(Request) && Request.Length <= 60 && !string.IsNullOrEmpty(Basis) && Basis.Length <= 80 &&
            (Advances || Choice == "Pending" || Choice == "Retain" || Choice == "Partial" || Choice == "Repair only") &&
            (Fuel == "Unknown" || Fuel == "Target met" || Fuel == "Partial" || Fuel == "None") &&
            (Tyres == "Unknown" || Tyres == "None" || Tyres == "DRY" || Tyres == "WET") &&
            (!ReportedLitres.HasValue || (ReportedLitres >= 0 && ReportedLitres < 5000));
        internal string Description => "Run " + Run + " · r" + Revision + " · " + Request + " · " + Basis +
            (WasAssumed && Choice != "Assumed" && Choice != "Observer assumption" ? " · previously assumed" : "") + " · " + Choice +
            (Choice == "Pending" || Choice == "Assumed" || Choice == "Observer assumption" ? "" :
                " · manual fuel " + Fuel + (ReportedLitres.HasValue ? " (" + ReportedLitres + " L)" : "") +
                " · tyres " + Tyres);
    }

    internal sealed class EngineerTrial
    {
        internal int Revision, Generation, Fixed;
        internal EngineerPlan Candidate;
        internal string Description, Band;
        internal double? Burn;
    }

    internal sealed partial class EngineerSession
    {
        internal string Drift { get; private set; }
        private int _completed, _fixed;

        private bool _inLane;
        private EngineerFrame _serviceEntry, _exitFrame;
        private bool _uncertainVisit;
        private int _advanced;
        internal bool TimingHeld => FollowKey != null && Record?.Actual.Count > (_fixedSchedule ? _anchorVisits : 0) &&
            (Record.Current == null || Record.Actual.Last().Decision?.Advances != true);

        private void BeginService(EngineerFrame frame)
        {
            _serviceEntry = FollowKey == null ? null : frame;
            _uncertainVisit = !(frame.Active > 0) || !frame.Driving.HasValue;
        }

        private void TrackService(EngineerFrame frame)
        {
            _exitFrame = null;
            if (_serviceEntry == null) return;
            _uncertainVisit |= _serviceEntry.Active != frame.Active || _serviceEntry.Player != frame.Player ||
                _serviceEntry.Driving != frame.Driving || _serviceEntry.Local != frame.Local ||
                _serviceEntry.Generation != frame.Generation || _serviceEntry.Entry != frame.Entry ||
                _serviceEntry.Event != frame.Event;
        }

        // Exit is the existing pit boundary. CORE 022 may finish later in this same callback.
        private void FinishService(EngineerFrame frame, EngineerStint stint)
        {
            if (FollowKey == null || _serviceEntry == null || _advanced >= Runs.Count - 1 ||
                stint.Decision != null || !stint.LaneSeconds.HasValue) return;
            _exitFrame = frame;
            var prior = Record.Actual.Count > 1 ? Record.Actual[Record.Actual.Count - 2].Decision : null;
            string basis = _uncertainVisit || stint.DriverChanged || stint.LaneSeconds <= 0 ? "Ambiguous visit" :
                (prior?.Choice == "Partial" || prior?.Basis == "Partial work outstanding") && prior.Run == _advanced + 1 ? "Partial work outstanding" :
                frame.Driving == false ? "Observer · box unverified" : "Box unverified";
            stint.Decision = new EngineerServiceDecision {
                Run = _advanced + 1, Revision = ForecastRevision + 1, Request = Runs[_advanced].Stop,
                Choice = "Pending", Fuel = "Unknown", Tyres = "Unknown", Basis = basis
            };
            ResolveService(stint);
        }

        private void ResolveService(EngineerStint stint)
        {
            var pending = stint.Decision;
            if (pending?.Basis != "Box unverified" || pending.Choice != "Pending" || FollowKey == null) return;
            if (stint.FuelResult == EngineerFuelResult.Unknown) return;
            bool assume = stint.FuelResult == EngineerFuelResult.Completed && stint.ActualFuelAdded > 0 &&
                stint.FuelDriver == _serviceEntry?.Active;
            stint.Decision = new EngineerServiceDecision {
                Run = pending.Run, Revision = ForecastRevision + 1, Request = pending.Request,
                Fuel = "Unknown", Tyres = "Unknown", WasAssumed = assume,
                Choice = assume ? "Assumed" : "Pending",
                Basis = assume ? "Qualified box" : stint.FuelResult == EngineerFuelResult.Interrupted ?
                    "Interrupted" : stint.ActualFuelAdded == 0 ? "No rise" : "Insufficient evidence"
            };
            if (assume) _advanced++;
        }

        internal bool IsPreAnchor(EngineerStint visit) => _fixedSchedule && Record.Actual.IndexOf(visit) < _anchorVisits;

        internal void Reconcile(EngineerStint visit, int revision, string choice, string fuel, string tyres, double? litres)
        {
            lock (Sync)
            {
                EngineerPlan.Require(FollowKey != null && Ready && Record.Current != null && _lane == false &&
                    revision == ForecastRevision && Record.Actual.Contains(visit) && visit?.Decision != null &&
                    (!_fixedSchedule || (QualifiedEpoch() == _followingEpoch && _visit == null && Equals(Read("Lane"), false))),
                    "Select a completed visit on the current forecast.");
                var prior = visit.Decision;
                EngineerPlan.Require(choice != null, "Select a decision.");
                var next = new EngineerServiceDecision {
                    Run = prior.Run, Request = prior.Request, Basis = prior.Basis, Revision = revision + 1,
                    WasAssumed = prior.WasAssumed || choice == "Observer assumption",
                    Choice = choice, Fuel = fuel, Tyres = tyres, ReportedLitres = litres
                };
                EngineerPlan.Require(next.Valid() && choice != "Assumed" && choice != "Pending" &&
                    !(litres > Forecast.Capacity) && !(fuel == "None" && litres > 0) &&
                    !(fuel == "Partial" && litres == 0), "Check service details and delivered litres.");
                EngineerPlan.Require(choice != "Confirmed" || (fuel == "Target met" &&
                    (Runs[prior.Run - 1].Tyres == "OFF" || tyres == Runs[prior.Run - 1].Tyres)),
                    "Confirm all planned items or explicitly accept a deviation.");
                EngineerPlan.Require(choice != "Partial" || fuel != "Unknown" || tyres != "Unknown" || litres.HasValue,
                    "Record the known partial work.");
                EngineerPlan.Require(choice != "Repair only" || (fuel == "None" && tyres == "None" &&
                    !(visit.ActualFuelAdded > 0)), "Repair only requires no fuel or tyre work.");
                EngineerPlan.Require(choice != "Observer assumption" || (prior.Basis == "Observer · box unverified" &&
                    prior.Choice == "Pending" && fuel == "Unknown" && tyres == "Unknown" && !litres.HasValue),
                    "Only attest an observed normal box visit without a service report.");
                visit.Decision = next;
                if (IsPreAnchor(visit))
                {
                    // The decision predates the prospective anchor. Never replay it as a new visit.
                    FixedBoundary();
                }
                else if (visit != Record.Actual.Last())
                {
                    // Later assignments may now address a different stop. Never re-map them silently.
                    Detach();
                    Drift = "Follow stopped · earlier service corrected · review later visits";
                }
                else
                {
                    _advanced = prior.Run - (next.Advances ? 0 : 1);
                    Reproject();
                }
                Save(edit: "Service decision");
            }
        }

        // Elapsed at the last observed boundary includes prior lane time exactly once.
        internal static double ObservedElapsed(EngineerEvent record) =>
            (record.Current?.Start ?? record.Actual.Last().End.Value) - record.Actual.First().Start;

        private List<EngineerRun> Project(EngineerPlan plan, bool follow, bool observedBoundary = false)
        {
            if (!follow) return plan.Schedule();
            EngineerPlan.Require(!_fixedSchedule, "Detach the fixed schedule before replanning.");
            EngineerPlan.Require((observedBoundary || Ready) && Record.FromStart && !Record.Actual.Any(a => a.Partial || !a.End.HasValue) &&
                Record.Current?.Partial != true, "Follow needs uninterrupted coverage from race start.");
            int n = Record.Actual.Count > 0 || Record.Current != null ? _advanced + 1 : 0;
            var basis = FollowKey == null ? plan.Schedule() : Runs;
            EngineerPlan.Require(n > 0 && n <= plan.Count && n <= basis.Count, "Check schedule coverage.");
            EngineerPlan.Require(FollowKey == null || (Record.Key == FollowKey && plan.Start == Forecast.Start),
                "Detach before moving the race start.");
            if (FollowKey != null && n >= Math.Min(plan.Count, Forecast.Count) - 1)
                EngineerPlan.Require(plan.Count == Forecast.Count && plan.Capacity == Forecast.Capacity &&
                    plan.FinalTank == Forecast.FinalTank, "The last fill is already locked. Keep the existing tank and run count.");
            var locked = basis.Take(n).Select(x => x.Copy()).ToList();
            var current = locked.Last();
            var last = Record.Actual.LastOrDefault();
            bool hold = last != null && (Record.Current == null || last.Decision?.Advances != true);
            current.Status = !hold ? "In progress" : current.Tyres == "END" ? "Extra visit" : "Service pending";
            if (last?.Decision?.Advances == true && Record.Current != null)
            {
                var previous = locked[n - 2];
                previous.Status = last.Decision.Choice;
                current.Start = ObservedElapsed(Record);
                EngineerPlan.Require(current.Start >= 0 && current.Start < (DateTime.MaxValue - plan.Start).TotalSeconds,
                    "Check observed elapsed time.");
                current.Local = plan.Start.AddSeconds(current.Start).ToString("dd MMM HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
            }
            var rows = plan.Schedule(locked, current.Start + current.Seconds + current.Loss);
            if (hold)
                foreach (var row in rows.Skip(n))
                {
                    row.Local = "—";
                    row.Status = "Plan only";
                }
            return rows;
        }

        private double? _originalOffsetSec;

        private void UpdateDrift()
        {
            _originalOffsetSec = null;
            _fixed = LockedRuns;
            _completed = Record?.Actual.Count ?? 0;
            _inLane = Record?.Current == null;
            Drift = null;
            if (FollowKey == null) return;
            if (TimingHeld)
            {
                Drift = "Following · " + _completed + " visits · " + Duration(ObservedElapsed(Record)) +
                    (_inLane ? " at entry" : " at exit") + " · " + Runs[_advanced].Status + " · timing held";
                return;
            }
            int n = _fixed;
            var reference = Forecast.Schedule()[n-1];
            double planned = reference.Start + reference.Seconds + reference.Loss;
            if (Original != null && Original.Start == Forecast.Start && Original.Count >= n)
            {
                var row = Original.Schedule()[n-1];
                planned = row.Start + row.Seconds + row.Loss;
                var current = Runs[_advanced];
                _originalOffsetSec = current.Start + current.Seconds + current.Loss - planned;
            }
            Drift = "Following · " + n + " locked · " + (_advanced > 0 ? Runs[_advanced-1].Status + " · " : "") + "drift " +
                ((Runs[_advanced].Start + Runs[_advanced].Seconds + Runs[_advanced].Loss) - planned).ToString("+0.0;-0.0;0.0") + " s" +
                (Record.Current == null ? " · lane loss pending" : " · planned current duration");
        }

        private void Boundary()
        {
            if (FollowKey == null) return;
            if (_inLane == (Record.Current == null) && _fixed == LockedRuns && _completed == Record.Actual.Count &&
                (_fixedSchedule || Record.Current?.Partial != true) && !_gap) return;
            Reproject();
        }

        private void Reproject()
        {
            try
            {
                if (_gap) throw new InvalidDataException();
                // Update has a fresh frame. Entry invalidates fuel inputs before the next
                // publication, but the observed history still anchors this schedule.
                if (_fixedSchedule) { FixedBoundary(); return; }
                Runs = Project(Forecast, true, observedBoundary: true);
                ForecastRevision++;
                UpdateDrift();
                CaptureSchedule();
            }
            catch (InvalidDataException) { Detach(); }
        }

        private void ClearFollowContext()
        {
            _fixedSchedule = false;
            _undo = null;
            _advanced = 0;
            _serviceEntry = _exitFrame = null;
        }

        private void Detach()
        {
            if (FollowKey == null) return;
            FollowKey = null;
            ClearFollowContext();
            Runs = Forecast.Schedule();
            ForecastRevision++;
            Drift = "Follow stopped · offline schedule only";
        }

        internal EngineerTrial Preview(bool all, string band, double? burn, double? pace, int? laps, int? cadence, string tyres,
            double? finalTank = null, double? rate = null)
        {
            lock (Sync)
            {
                int first = LockedRuns;
                EngineerPlan.Require(HistoryVisible && Forecast != null && first < Runs.Count, "Build a schedule with future runs.");
                if (band != null)
                {
                    EngineerPlan.Require(!burn.HasValue, "Choose a band or enter a local burn.");
                    burn = Operation(band) as double?;
                    EngineerPlan.Require(burn > 0, "This operating band is unavailable.");
                }
                EngineerPlan.Require(!cadence.HasValue || (cadence >= 0 && cadence <= 240 && tyres == null),
                    "Enter a cadence or a tyre selection.");
                EngineerPlan.Require(!finalTank.HasValue || (all && first < Runs.Count - 1),
                    "Final tank requires All future and an unlocked stop before the final stint.");
                EngineerPlan.Require(first < Runs.Count - 1 || (!rate.HasValue && !cadence.HasValue && tyres == null),
                    "There are no future services.");
                EngineerPlan.Require(laps.HasValue || burn.HasValue || pace.HasValue || cadence.HasValue || tyres != null ||
                    finalTank.HasValue || rate.HasValue,
                    "Enter a trial change.");
                var candidate = Forecast.Copy();
                if (finalTank.HasValue) candidate.FinalTank = finalTank;
                int through = all ? candidate.Count : first + 1;
                for (int n = first + 1; n <= through; n++)
                {
                    if (!candidate.Changes.TryGetValue(n, out var x)) candidate.Changes[n] = x = new EngineerStop();
                    if (burn.HasValue) x.Burn = burn;
                    if (pace.HasValue) x.Pace = pace;
                    if (laps.HasValue) x.Laps = laps;
                    if (n < candidate.Count && rate.HasValue) x.ServiceRate = rate;
                    if (n < candidate.Count && cadence.HasValue)
                        x.Tyres = cadence > 0 && n % cadence == 0 ? "DRY" : "OFF";
                    if (n < candidate.Count && tyres != null) x.Tyres = tyres;
                }
                var preview = Project(candidate, FollowKey != null);
                var before = Runs[first];
                var after = preview[first];
                double end = preview.Last().Start + preview.Last().Seconds - Runs.Last().Start - Runs.Last().Seconds;
                double loss = preview.Sum(r => r.Loss) - Runs.Sum(r => r.Loss);
                return new EngineerTrial
                {
                    Revision = ForecastRevision, Generation = _generation, Fixed = first,
                    Candidate = candidate, Band = band, Burn = burn,
                    Description = "Runs " + (first+1) + "–" + through + " · first " + before.Laps + " → " + after.Laps +
                        " laps · " + before.Duration + " → " + after.Duration + " · reserve " +
                        before.Reserve.ToString("0.00") + " → " + after.Reserve.ToString("0.00") + " L · " + after.Stop +
                        "\nService Δ " + loss.ToString("+0.0;-0.0;0.0") + " s · planned end Δ " +
                        end.ToString("+0.0;-0.0;0.0") + " s · " + (Runs.Count-1) + " fixed stops · no finish prediction" +
                        (candidate.FinalTank.HasValue ? "\nFinal tank " + candidate.FinalTank.Value.ToString("0.##") +
                            " L · " + preview.Last().Laps + " laps · reserve " + preview.Last().Reserve.ToString("0.00") + " L" : "")
                };
            }
        }

        internal void Apply(EngineerTrial trial)
        {
            lock (Sync)
            {
                EngineerPlan.Require(HistoryVisible && trial != null && trial.Revision == ForecastRevision && trial.Generation == _generation &&
                    trial.Fixed == LockedRuns && (trial.Band == null || (Operation(trial.Band) as double?) == trial.Burn),
                    "Stale or missing trial. Preview again.");
                SetPlan(trial.Candidate, false, FollowKey != null);
            }
        }
    }
}
