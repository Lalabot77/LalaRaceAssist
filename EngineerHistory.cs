using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LaunchPlugin
{
    internal sealed partial class EngineerSession
    {
        internal bool Annotate(EngineerEvent owner, EngineerStint item, string note)
        {
            lock (Sync)
            {
                if (owner == null || Record != owner || !owner.Actual.Contains(item) || note == null ||
                    note.Length > 500 || _loading != null || _heldTransaction.HasValue || !HistoryVisible ||
                    _store?.Blocked == true || _storage == "Recovery required") return false;
                item.Note = note;
                Save(edit: "Stint note");
                return true;
            }
        }

        internal static string Comparison(EngineerEvent record)
        {
            var live = record?.Current;
            string Delta(EngineerStint reference)
            {
                double? change = live?.Average - reference?.Average;
                return change.HasValue && live.Partial == false && reference.Partial == false
                    ? change.Value.ToString("+0.000;-0.000;0.000") + " s" : "—";
            }
            if (live == null) return "No current stint comparison";
            var valid = record.Actual.Where(s => !s.Partial && s.Average.HasValue);
            return "Current average vs previous   " + Delta(record.Actual.LastOrDefault()) +
                "     /     Same driver   " + Delta(valid.LastOrDefault(s => s.User > 0 && s.User == live.User && !s.Mixed && !live.Mixed)) +
                "     /     Best team   " + Delta(valid.OrderBy(s => s.Average).FirstOrDefault()) + "     (− faster)";
        }
    }

    public partial class EngineerView
    {
        private EngineerEvent _historyOwner;
        private EngineerStint _chosenStint;
        private double? _shownLane;
        private string _shownService;
        private int _historyCount = -1;
        private string _historyFilter;
        private int _historyRevision = -1;

        private void ShowHistory(EngineerEvent record)
        {
            bool reset = record != _historyOwner;
            if (reset)
            {
                _chosenStint = null;
                Note.Text = "";
                StintDetail.Text = "";
                _historyOwner = record;
                Filter.Text = "";
            }
            InitialGap.Text = record?.Recording?.Summary;
            HistoryGaps.ItemsSource = record?.Recovery?.Gaps != null && record.Interruptions?.Count > 0
                ? record.Recovery.Gaps.Concat(record.Interruptions) : record?.Recovery?.Gaps ?? record?.Interruptions;
            var current = record?.Current;
            Stints.Text = EngineerSession.Comparison(record);
            Drivers.Text = record == null ? "No observations" : string.Join("     →     ", record.Drivers.Select(d =>
                EngineerSession.Duration(d.At) + "  " + Show(d.Name)));
            Trend.Text = "Eligible laps, newest at right     " +
                (current == null ? "—" : string.Join("    ", current.Pace.Skip(Math.Max(0,current.Pace.Count - 7)).Select(p => p.ToString("0.000"))));
            // Pit exit completes the selected row without necessarily adding a new row.
            if (_chosenStint != null && (_shownLane != _chosenStint.LaneSeconds || _shownService != _chosenStint.ServiceDetail || _historyRevision != _state.ForecastRevision))
                ShowDetail(_chosenStint);
            var filter = Filter.Text.Trim();
            if (!reset && _historyCount == (record?.Actual.Count ?? 0) && filter == _historyFilter &&
                _historyRevision == _state.ForecastRevision) return;
            _historyRevision = _state.ForecastRevision;
            _historyFilter = filter;
            _historyCount = record?.Actual.Count ?? 0;
            var rows = record?.Actual.Select((s,i) => new
            {
                No = i + 1, Driver = s.Mixed ? "Mixed" : s.Driver ?? "—",
                Time = EngineerSession.Duration(s.Elapsed(s.End)),
                Laps = s.ObservedLaps, Average = EngineerSession.RacingTime(s.Average), Best = EngineerSession.RacingTime(s.Best),
                Last3 = EngineerSession.RacingTime(s.LastThree), Points = s.Points?.ToString() ?? "—",
                Plan = !s.Partial && record.Key == _state.FollowKey && i == 0 && i < _state.Runs.Count && s.End.HasValue ?
                    (s.End.Value - s.Start - _state.Runs[i].Seconds).ToString("+0;-0;0") + " s" : "—",
                Coverage = s.Partial ? "Partial" : "Complete", Item = s
            }).Where(x => x.Driver.IndexOf(filter,StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            HistoryTable.ItemsSource = rows;
            HistoryTable.SelectedItem = rows?.FirstOrDefault(x => x.Item == _chosenStint);
            if (HistoryTable.SelectedItem == null) { _chosenStint = null; Note.Text = ""; StintDetail.Text = ""; }
        }

        private void ChooseStint(object sender, SelectionChangedEventArgs args)
        {
            var item = HistoryTable.SelectedValue as EngineerStint;
            if (item == null || _chosenStint == item) return;
            _chosenStint = item;
            Note.Text = item.Note ?? "";
            ShowDetail(item);
        }

        private void ShowDetail(EngineerStint item)
        {
            _shownLane = item.LaneSeconds;
            _shownService = item.ServiceDetail;
            StintDetail.Text = "Session   " + EngineerSession.Duration(item.Start) + " → " + EngineerSession.Duration(item.End) +
                "     /     Lane   " + EngineerSession.Duration(item.LaneSeconds) + "     /     " +
                _shownService + "     /     Eligible laps   " + item.Pace.Count +
                (item.Decision == null ? "" : "\nForecast · " + item.Decision.Description);
        }

        private void WriteNote(object sender, RoutedEventArgs e)
        {
            StintDetail.Text = _state.Annotate(_historyOwner,_chosenStint,Note.Text) ?
                "Note edited locally · check history status" : "Select a completed stint with writable history.";
        }

        private static string Totals(EngineerEvent record)
        {
            if (record == null) return "No observed history";
            var rows = record.Actual.Where(s => s.User > 0 && !s.Mixed && !s.Partial && s.End.HasValue);
            return (record.Recording != null || record.Recovery?.Gaps.Count > 0 ? "PARTIAL HISTORY · incomplete driver totals\n" : "") + "Complete single-driver runs only · team points during those intervals\n" +
                string.Join("\n", rows.GroupBy(s => s.User).Select(group =>
                    group.Last().Driver + "   " + EngineerSession.Duration(group.Sum(s => s.End.Value - s.Start)) +
                    "   /   " + (group.All(s => s.LastLap >= s.FirstLap) ? group.Sum(s => s.LastLap - s.FirstLap).ToString() : "—") +
                    " laps   /   " + group.Count() + " runs   /   " +
                    (group.All(s => s.Points.HasValue) ? group.Sum(s => s.Points).ToString() : "—") + " pts"));
        }
    }
}
