using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace LaunchPlugin
{
    public partial class EngineerView
    {
        private readonly ObservableCollection<EngineerDuty> _people = new ObservableCollection<EngineerDuty>();
        private string _basis = "LOCAL";
        private readonly List<EngineerStint> _reviews = new List<EngineerStint>();
        private int _reviewRevision = -1;

        // A change of revision clears the selected action. Never carry an edit to the next visit.
        private void RefreshService(bool ready)
        {
            if (_reviewRevision != _state.ForecastRevision)
            {
                _reviewRevision = _state.ForecastRevision;
                ServiceVisit.Items.Clear();
                _reviews.Clear();
                if (_state.FollowKey != null)
                {
                    var actual = _state.Record.Actual;
                    for (int i = actual.Count - 1; i >= 0; i--)
                    {
                        if (actual[i].Decision == null) continue;
                        _reviews.Add(actual[i]);
                        ServiceVisit.Items.Add("Visit " + (i+1) + " · run " + actual[i].Decision.Run);
                    }
                }
                if (_reviews.Count > 0) ServiceVisit.SelectedIndex = 0;
                ServiceReview.Visibility = _reviews.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
                if (_trial != null && _trial.Revision != _reviewRevision)
                {
                    _trial = null;
                    TrialResult.Text = "Forecast changed · preview again";
                }
            }
            ServiceReview.IsEnabled = ready && _state.Record?.Current != null;
        }

        private void SelectService(object sender, SelectionChangedEventArgs e)
        {
            if (ServiceVisit.SelectedIndex < 0) return;
            var visit = _reviews[ServiceVisit.SelectedIndex];
            var item = visit.Decision;
            ServiceEvidence.Text = "Observed · " + visit.ServiceDetail;
            ServiceDetail.Text = "Forecast · " + item.Description;
            ServiceChoice.SelectedIndex = -1;
            ServiceFuel.SelectedItem = item.Fuel;
            ServiceTyres.SelectedItem = item.Tyres;
            ServiceLitres.Text = item.ReportedLitres?.ToString(CultureInfo.CurrentCulture) ?? "";
            ServiceWarning.Text = ServiceVisit.SelectedIndex > 0 ?
                "Earlier visit · applying any correction stops Follow. Later visits stay on record." :
                "Retain, Partial and Repair only keep work open. Confirmed, Deviation and Observer assumption advance. No telemetry changes.";
        }

        private void ReconcileService(object sender, RoutedEventArgs e)
        {
            if (ServiceVisit.SelectedIndex < 0) return;
            try
            {
                double? litres = null;
                if (!string.IsNullOrWhiteSpace(ServiceLitres.Text))
                {
                    EngineerPlan.Require(Parse(ServiceLitres.Text, out double value), "Check delivered litres.");
                    litres = value;
                }
                _state.Reconcile(_reviews[ServiceVisit.SelectedIndex], _reviewRevision, (string)ServiceChoice.SelectedItem,
                    (string)ServiceFuel.SelectedItem, (string)ServiceTyres.SelectedItem, litres);
                Refresh();
            }
            catch (InvalidDataException error) { ServiceWarning.Text = error.Message; }
        }

        private void PreparePlan()
        {
            ServiceChoice.ItemsSource = new[] { "Retain", "Partial", "Repair only", "Confirmed", "Deviation", "Observer assumption" };
            ServiceFuel.ItemsSource = new[] { "Unknown", "Target met", "Partial", "None" };
            ServiceTyres.ItemsSource = new[] { "Unknown", "None", "DRY", "WET" };
            TrialScope.ItemsSource = new[] { "Next future", "All future" };
            TrialBand.ItemsSource = new[] { "Local", "Push", "Normal", "Save" };
            TrialTyres.ItemsSource = new[] { "Keep", "OFF", "DRY", "WET" };
            TrialScope.SelectedIndex = TrialBand.SelectedIndex = TrialTyres.SelectedIndex = 0;
            ExampleChoice.ItemsSource = EngineerPlan.Examples;
            ExampleChoice.SelectedIndex = 0;
            Roster.ItemsSource = _people;
            StartDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            RunTyres.ItemsSource = new[] { "Default", "OFF", "DRY", "WET" };
            if (_state.Forecast != null) Populate(_state.Forecast.Copy());
        }

        private void OpenExampleClick(object sender, RoutedEventArgs e) => Attempt(() =>
        {
            var session = EngineerPlan.Example(ExampleChoice.SelectedIndex, _state.PlanFolder);
            var copy = new EngineerView(session, null);
            copy.ExamplePicker.Visibility = copy.FollowControls.Visibility = copy.ImportControls.Visibility =
                copy.EventHeader.Visibility = copy.Status.Visibility = copy.HistoryTab.Visibility =
                copy.CarsTab.Visibility = copy.FuelTab.Visibility = Visibility.Collapsed;
            copy.ExampleTitle.Text = session.Forecast.Source;
            copy.ExampleBanner.Visibility = Visibility.Visible;
            copy.PlanInputs.IsExpanded = true;
            copy.PlanTab.RaiseEvent(new RoutedEventArgs(Button.ClickEvent, copy.PlanTab));
            copy.CloseExample.Click += (s, args) =>
            {
                ExampleHost.Content = null;
                ExampleHost.Visibility = Visibility.Collapsed;
                Workspace.Visibility = Visibility.Visible;
                Refresh();
            };
            ExampleHost.Content = copy;
            ExampleHost.Visibility = Visibility.Visible;
            Workspace.Visibility = Visibility.Collapsed;
        });

        private EngineerTrial _trial;
        private string TrialKey() => string.Join("/", TrialScope.SelectedIndex, TrialBand.SelectedIndex, TrialTyres.SelectedIndex,
            TrialBurn.Text, TrialPace.Text, TrialLaps.Text, TrialCadence.Text, TrialTank.Text, TrialRate.Text);
        private string _trialKey;
        private int? _trialResultRevision;

        private void TryScenario(object sender, RoutedEventArgs e)
        {
            _trialResultRevision = null;
            try
            {
                double? Value(TextBox b)
                {
                    if (string.IsNullOrWhiteSpace(b.Text)) return null;
                    if (!Parse(b.Text, out double number)) throw new InvalidDataException("Invalid " + b.Name);
                    return number;
                }
                int? Whole(TextBox b) => string.IsNullOrWhiteSpace(b.Text) ? (int?)null : int.Parse(b.Text);
                string Choice(ComboBox b) => b.SelectedIndex > 0 ? (string)b.SelectedItem : null;
                switch ((string)((Button)sender).Tag)
                {
                    case "Preview":
                        _trial = _state.Preview(TrialScope.SelectedIndex == 1, Choice(TrialBand), Value(TrialBurn),
                            Value(TrialPace), Whole(TrialLaps), Whole(TrialCadence), Choice(TrialTyres), Value(TrialTank), Value(TrialRate));
                        _trialKey = TrialKey();
                        _trialResultRevision = _trial.Revision;
                        TrialResult.Text = "Preview · " + _trial.Description;
                        return;
                    case "Apply":
                        EngineerPlan.Require(_trialKey == TrialKey(), "Preview these changes first.");
                        _state.Apply(_trial);
                        ShowSchedule();
                        _trialResultRevision = _state.ForecastRevision;
                        TrialResult.Text = "Applied to revision " + _state.ForecastRevision + " · " + _trial.Description;
                        break;
                    default: TrialResult.Text = "Discarded. Forecast unchanged."; break;
                }
                _trial = null;
            }
            catch (Exception ex) { _trial = null; TrialResult.Text = ex.Message; }
        }

        private void SetFollow(object sender, RoutedEventArgs e) => Attempt(() =>
        {
            EngineerPlan.Require(_state.Forecast != null, "Build a schedule first.");
            _state.SetPlan(_state.Forecast, false, (string)((Button)sender).Tag == "Follow");
            ShowSchedule();
        });

        private void Attempt(Action action)
        {
            try { action(); }
            catch (Exception error) { PlanResult.Text = "Check schedule · " + error.Message; }
        }

        private void ImportBasis(object sender, RoutedEventArgs e)
        {
            var mode = (string)((Button)sender).Tag;
            var values = _planner?.EngineerBasis(mode == "LIVE");
            if (values == null)
            {
                PlanResult.Text = mode + " inputs unavailable. Current fields unchanged.";
                return;
            }
            _basis = mode;
            StrategySource.Text = mode + " snapshot · fields below override this copy only";
            var boxes = new[] { Tank, PlanBurn, PlanPace, Lane, RateLps, TyreTime, Formation };
            for (int i = 0; i < boxes.Length; i++)
                boxes[i].Text = values[i] >= 0 ? values[i].ToString("0.###", CultureInfo.CurrentCulture) : "";
            ParallelService.IsChecked = values[7] == 1;
            StrategyInputs.Text = "Inherited tank / burn / pace / lane / rate / tyres / formation    " +
                string.Join("   ·   ", boxes.Select(b => b.Text.Length == 0 ? "—" : b.Text));
            PlanResult.Text = "Review service rate and formation. Blank values require local input.";
        }

        private void RosterAction(object sender, RoutedEventArgs e)
        {
            string action = (string)((Button)sender).Tag;
            int i = Roster.SelectedIndex;
            if (action == "Add") { _people.Add(new EngineerDuty()); Roster.SelectedIndex = _people.Count - 1; }
            else if (i >= 0 && action == "Remove") _people.RemoveAt(i);
            else if (action == "Up" && i > 0) _people.Move(i, i - 1);
            else if (action == "Down" && i >= 0 && i + 1 < _people.Count) _people.Move(i, i + 1);
        }

        private void BuildPlan(object sender, RoutedEventArgs e)
        {
            Attempt(() =>
            {
                EngineerPlan.Require(Roster.CommitEdit(DataGridEditingUnit.Cell,true) &&
                    Roster.CommitEdit(DataGridEditingUnit.Row,true), "Finish editing the roster.");
                double Get(TextBox box)
                {
                    if (!Parse(box.Text, out double n)) throw new InvalidDataException("Missing or invalid " + box.Name);
                    return n;
                }
                var plan = new EngineerPlan
                {
                    Source = _basis, Start = DateTime.ParseExact(StartDate.Text, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                    Count = int.Parse(RunCount.Text), Capacity = Get(Tank), Burn = Get(PlanBurn), Pace = Get(PlanPace),
                    Lane = Get(Lane), Rate = Get(RateLps), TyreTime = Get(TyreTime), Reserve = Get(MarginLitres),
                    Formation = Get(Formation), Cadence = int.Parse(Frequency.Text), Parallel = ParallelService.IsChecked == true,
                    Roster = _people.ToList()
                };
                if (_state.Forecast != null)
                    plan.Changes = _state.Forecast.Changes.Where(p => p.Key <= plan.Count).ToDictionary(p => p.Key, p => p.Value);
                if (_state.Forecast?.Count == plan.Count) plan.FinalTank = _state.Forecast.FinalTank;
                _state.SetPlan(plan, false, _state.FollowKey != null);
                ShowSchedule();
            });
        }

        private void ShowSchedule()
        {
            // Reload, row edits and followed pit boundaries can replace the schedule
            // while What If is hidden. Keep inputs, but retire the previous result.
            if (_trialResultRevision.HasValue && _trialResultRevision != _state.ForecastRevision)
            {
                _trial = null;
                _trialKey = null;
                _trialResultRevision = null;
                TrialResult.Text = "Forecast changed. Preview again.";
            }
            Schedule.ItemsSource = _state.Runs;
            PlanResult.Text = "Revision " + _state.ForecastRevision + "   /   " + _state.Runs.Count +
                " planned runs   /   " + _state.Runs.Count(x => x.Status.Contains("away") || x.Status.Contains("Dual duty")) +
                " duty flags   /   Stop shows fill to litres or MAX. Linear service. No finish prediction.";
        }

        private void Populate(EngineerPlan plan)
        {
            _basis = plan.Source;
            StrategySource.Text = _basis + " · saved values";
            StrategyInputs.Text = "Local schedule. Review assumptions before rebuilding.";
            StartDate.Text = plan.Start.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            var boxes = new[] { Tank, PlanBurn, PlanPace, Lane, RateLps, TyreTime, Formation, MarginLitres, Frequency, RunCount };
            var values = new[] { plan.Capacity, plan.Burn, plan.Pace, plan.Lane, plan.Rate, plan.TyreTime, plan.Formation,
                plan.Reserve, plan.Cadence, plan.Count };
            for (int i = 0; i < boxes.Length; i++) boxes[i].Text = values[i].ToString(CultureInfo.CurrentCulture);
            ParallelService.IsChecked = plan.Parallel;
            _people.Clear();
            foreach (var person in plan.Roster) _people.Add(person);
            ShowSchedule();
        }

        private void SavePlanClick(object sender, RoutedEventArgs e) => Attempt(() =>
        {
            EngineerPlan.Require(_state.Forecast != null && _state.FollowKey == null, "Build an offline schedule first.");
            _state.SaveOriginal(_state.Forecast);
            PlanResult.Text = "Saved a new original from the built schedule. Earlier versions retained.";
        });

        private void LoadPlan(object sender, RoutedEventArgs e) => Attempt(() =>
        {
            var plan = _state.Latest();
            EngineerPlan.Require(plan != null, "No saved original available.");
            _state.SetPlan(plan, true, false);
            Populate(plan);
        });

        private void SelectRun(object sender, SelectionChangedEventArgs e)
        {
            var row = Schedule.SelectedItem as EngineerRun;
            if (row == null) return;
            var choices = new[] { "Default" }.Concat(_state.Forecast.Roster.Select(p => p.Driver.Trim())).ToArray();
            RunDriver.ItemsSource = RunEngineer.ItemsSource = choices;
            _state.Forecast.Changes.TryGetValue(row.No, out var edit);
            RunDriver.SelectedItem = edit?.Driver ?? "Default";
            RunEngineer.SelectedItem = edit?.Engineer ?? "Default";
            RunTyres.SelectedItem = edit?.Tyres ?? "Default";
            RunTyres.IsEnabled = row.No < _state.Forecast.Count;
        }

        private void ChangeRow(object sender, RoutedEventArgs e) => Attempt(() =>
        {
            var row = Schedule.SelectedItem as EngineerRun;
            EngineerPlan.Require(row != null && row.No > _state.LockedRuns, "Select a future stint.");
            var plan = _state.Forecast.Copy();
            if (!plan.Changes.TryGetValue(row.No, out var edit)) plan.Changes[row.No] = edit = new EngineerStop();
            string Choice(ComboBox box) => box.SelectedIndex > 0 ? (string)box.SelectedItem : null;
            edit.Driver = Choice(RunDriver);
            edit.Engineer = Choice(RunEngineer);
            edit.Tyres = Choice(RunTyres);
            _state.SetPlan(plan, false, _state.FollowKey != null);
            ShowSchedule();
            Schedule.SelectedIndex = row.No - 1;
        });

        private string ScheduleText()
        {
            EngineerPlan.Require(!_state.FollowExpired, "Follow unavailable. Detach to use the offline schedule.");
            EngineerPlan.Require(_state.Runs.Count > 0,"Build a schedule first.");
            return "STINT    DRIVER    ENGINEER    LAPS    DRIVE    START    LOCAL    SERVICE    LOSS    STATUS\n" +
                string.Join("\n",_state.Runs.Select(r => string.Join("    ",r.No,r.Driver,r.Engineer,r.Laps,r.Duration,
                    r.Elapsed,r.Local,r.Stop,r.Pit,r.Status)));
        }
        private void CopySchedule(object sender, RoutedEventArgs e) => Attempt(() =>
        {
            Clipboard.SetText(ScheduleText());
            PlanResult.Text = "Schedule copied locally.";
        });
        private void PrintSchedule(object sender, RoutedEventArgs e) => Attempt(() =>
        {
            var doc = new FlowDocument(new Paragraph(new Run(ScheduleText()))) { FontSize = 12, ColumnWidth = 1600 };
            var dialog = new PrintDialog();
            if (dialog.ShowDialog() == true)
                dialog.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, "Engineer schedule");
        });
    }
}
