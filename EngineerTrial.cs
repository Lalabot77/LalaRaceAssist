using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LaunchPlugin
{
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

        // Elapsed at the last observed boundary includes prior lane time exactly once.
        internal static double ObservedElapsed(EngineerEvent record) =>
            (record.Current?.Start ?? record.Actual.Last().End.Value) - record.Actual.First().Start;

        private List<EngineerRun> Project(EngineerPlan plan, bool follow, bool observedBoundary = false)
        {
            if (!follow) return plan.Schedule();
            EngineerPlan.Require((observedBoundary || Ready) && Record.FromStart && !Record.Actual.Any(a => a.Partial || !a.End.HasValue) &&
                Record.Current?.Partial != true, "Follow needs uninterrupted coverage from race start.");
            int n = Record.Actual.Count > 0 || Record.Current != null ? 1 : 0;
            var basis = FollowKey == null ? plan.Schedule() : Runs;
            EngineerPlan.Require(n > 0 && n <= plan.Count && n <= basis.Count, "Check schedule coverage.");
            EngineerPlan.Require(FollowKey == null || (Record.Key == FollowKey && plan.Start == Forecast.Start),
                "Detach before moving the race start.");
            if (FollowKey != null && n >= Math.Min(plan.Count, Forecast.Count) - 1)
                EngineerPlan.Require(plan.Count == Forecast.Count && plan.Capacity == Forecast.Capacity &&
                    plan.FinalTank == Forecast.FinalTank, "The last fill is already locked. Keep the existing tank and run count.");
            // Retain the locked request. Later rows are still editable plan scenarios,
            // but their start times and availability depend on unconfirmed work.
            var first = basis[0].Copy();
            bool hold = Record.Actual.Count != 0;
            first.Status = !hold ? "In progress" : first.Tyres == "END" ? "Extra visit" : "Service pending";
            var rows = plan.Schedule(new List<EngineerRun> { first }, first.Seconds + first.Loss);
            if (hold)
                foreach (var row in rows.Skip(1))
                {
                    row.Local = "—";
                    row.Status = "Plan only";
                }
            return rows;
        }

        private void UpdateDrift()
        {
            _fixed = LockedRuns;
            _completed = Record?.Actual.Count ?? 0;
            _inLane = Record?.Current == null;
            Drift = null;
            if (FollowKey == null) return;
            if (_completed > 0)
            {
                Drift = "Following · " + _completed + " visits · " + Duration(ObservedElapsed(Record)) +
                    (_inLane ? " at entry" : " at exit") + " · " + Runs[0].Status + " · timing held";
                return;
            }
            int n = _fixed;
            double planned = Runs[n-1].Start + Runs[n-1].Seconds + Runs[n-1].Loss;
            if (Original != null && Original.Start == Forecast.Start && Original.Count >= n)
            {
                var row = Original.Schedule()[n-1];
                planned = row.Start + row.Seconds + row.Loss;
            }
            Drift = "Following · " + n + " locked · drift " +
                ((Runs[0].Seconds + Runs[0].Loss) - planned).ToString("+0.0;-0.0;0.0") + " s" +
                (Record.Current == null ? " · lane loss pending" : " · planned current duration");
        }

        private void Boundary()
        {
            if (FollowKey == null) return;
            if (_inLane == (Record.Current == null) && _fixed == LockedRuns && _completed == Record.Actual.Count &&
                Record.Current?.Partial != true && !_gap) return;
            try
            {
                if (_gap) throw new InvalidDataException();
                // Update has a fresh frame. Entry invalidates fuel inputs before the next
                // publication, but the observed history still anchors this schedule.
                Runs = Project(Forecast, true, observedBoundary: true);
                ForecastRevision++;
                UpdateDrift();
            }
            catch (InvalidDataException) { Detach(); }
        }

        private void Detach()
        {
            if (FollowKey == null) return;
            FollowKey = null;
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
                EngineerPlan.Require(Forecast != null && first < Runs.Count, "Build a schedule with future runs.");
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
                EngineerPlan.Require(trial != null && trial.Revision == ForecastRevision && trial.Generation == _generation &&
                    trial.Fixed == LockedRuns && (trial.Band == null || (Operation(trial.Band) as double?) == trial.Burn),
                    "Stale or missing trial. Preview again.");
                SetPlan(trial.Candidate, false, FollowKey != null);
            }
        }
    }
}
