using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace LaunchPlugin
{
    public partial class EngineerView : UserControl
    {
        private readonly EngineerSession _state;
        private readonly FuelCalcs _planner;
        private readonly DispatcherTimer _refresh = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        private string _edit, _feedbackToken, _initialQuantity;
        private double? _editProgress, _editTime;
        private readonly Brush _selected = new SolidColorBrush(Color.FromRgb(8, 99, 123));
        private readonly Brush _idle = new SolidColorBrush(Color.FromRgb(16, 61, 75));

        internal EngineerView(EngineerSession state, FuelCalcs planner)
        {
            InitializeComponent();
            _state = state;
            PreparePlan();
            _planner = planner;
            FuelTab.Background = _selected;
            _refresh.Tick += (s, e) => Refresh();
            Loaded += (s, e) => { Refresh(); _refresh.Start(); };
            Unloaded += (s, e) => _refresh.Stop();
            Quantity.GotKeyboardFocus += (s, e) => BeginEdit();
            Burn.GotKeyboardFocus += (s, e) => BeginEdit();
            Refresh();
        }

        private void BeginEdit()
        {
            lock (_state.Sync)
            {
                if (_edit != null) return;
                _edit = _state.EditProgress.HasValue ? _state.EditToken : "";
                _initialQuantity = Quantity.Text;
                _editProgress = _state.Operation("Fuel") != null ? _state.EditProgress : null;
                _editTime = _editProgress.HasValue ? _state.Clock : null;
            }
        }

        private void Navigate(object sender, RoutedEventArgs args)
        {
            var page = (args.Source as Button)?.Tag as string;
            if (page == null) return;
            foreach (var panel in new FrameworkElement[] { Plan, Fuel, History, Cars, Rotation })
                panel.Visibility = panel.Name == page ? Visibility.Visible : Visibility.Collapsed;
            foreach (var button in new[] { PlanTab, FuelTab, HistoryTab, CarsTab, RotationTab })
                button.Background = button.Tag as string == page ? _selected : _idle;
            Refresh();
        }

        private static bool Parse(string text, out double result)
        {
            return double.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out result) ||
                double.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out result);
        }

        private void Operate(object sender, RoutedEventArgs args)
        {
            var action = (args.Source as Button)?.Tag as string;
            if (action == null) return;
            Feedback.Text = "";
            _feedbackToken = null;
            if (action == "Reset") _edit = null;
            else if (action == "Apply")
            {
                bool retained = Quantity.Text == _initialQuantity;
                if (!Parse(Quantity.Text, out double litres) || !Parse(Burn.Text, out double burn) ||
                    !_state.Confirm(_edit, litres, burn, false, retained ? _editProgress : null, retained ? _editTime : null))
                    Feedback.Text = "Check quantities and current team progress. Reset to reload a changed plan.";
                else
                {
                    _edit = null;
                    _feedbackToken = _state.EditToken;
                    Feedback.Text = "Local fuel confirmation recorded.";
                }
            }
            else if (!_state.Act(action)) Feedback.Text = "Unavailable for the current observation.";
            Refresh();
        }

        private static string Show(object value, string format = "0.0")
        {
            if (value is double n) return n.ToString(format, CultureInfo.CurrentCulture);
            return string.IsNullOrWhiteSpace(value?.ToString()) ? "—" : value.ToString();
        }

        internal void Refresh()
        {
            lock (_state.Sync)
            {
                string Read(string key) => Show(_state.Read(key));
                string Op(string key, string format = "0.0") => Show(_state.Operation(key), format);
                bool Flag(string key) => _state.Operation(key) as bool? == true;
                var ready = _state.EditToken.Length > 0;
                if (!ready || (_feedbackToken != null && _feedbackToken != _state.EditToken))
                {
                    Feedback.Text = "";
                    _feedbackToken = null;
                    if (!ready) _edit = null;
                }
                var record = _state.Record;
                bool teamVisible = _state.Read("Team") != null;
                Identity.Text = teamVisible ? Read("Team") + "    " + record.Drivers.LastOrDefault()?.Name : "RACE ENGINEER";
                Clock.Text = teamVisible ? Read("RaceRemaining") : "—";
                Status.Text = teamVisible ? _state.Storage.ToUpperInvariant() + "     /     " + Op("FuelSource") +
                    "     /     TEAM POINTS   " + Read("Points") : "WAITING FOR A VERIFIED RACE ENTRY";
                // With no callbacks the view can age out before the session sees the gap.
                if (_state.FollowExpired)
                {
                    DriftLabel.Text = "Follow unavailable · observations expired";
                    Schedule.ItemsSource = null;
                    PlanResult.Text = "";
                    _trial = null;
                    TrialResult.Text = "";
                }
                else
                {
                    DriftLabel.Text = _state.Drift ?? "Offline schedule";
                    if (Schedule.ItemsSource != _state.Runs && _state.Forecast != null) ShowSchedule();
                }
                LiveControls.IsEnabled = ready;
                RefreshService(ready);
                Amount.Text = Op("Fuel") + " L";
                Rate.Text = Op("Burn", "0.00") + " L/lap";
                Remaining.Text = Op("StintRemaining");
                Anchor.Text = "Source   " + Op("FuelSource") + "     /     Last report   " + Op("Confirmed") + " L     /     Age   " +
                    EngineerSession.Duration(_state.Operation("AgeSec") as double?) + (Flag("Reminder") ? "     CHECK FUEL" : "");
                Anchor.Foreground = Flag("Reminder") ? Brushes.Orange : Brushes.LightGray;
                if (_edit == null)
                {
                    Quantity.Text = Op("Fuel", "0.##");
                    Burn.Text = Op("Burn", "0.00");
                }
                Full.Visibility = Flag("CanAssume") ? Visibility.Visible : Visibility.Collapsed;
                foreach (var button in new[] { Push, Normal, Save })
                {
                    button.Content = button.Name.ToUpperInvariant() + "   " + Op(button.Name, "0.00");
                    button.IsEnabled = _state.Operation(button.Name) != null;
                    button.Background = Op("Mode") == button.Name.ToUpperInvariant() ? _selected : _idle;
                }
                Target.Text = "Reserve   " + Op("Reserve", "0.000") + " L     /     Target   " + Op("Target", "0.00") +
                    " L/lap     /     Pit lap   " + Op("PitLap", "0") + "     /     Reach   " + Op("Reach") + " laps";
                Services.Content = Op("ServiceAction");
                Services.Background = Services.Content as string == "CLEAR ALL" ? Brushes.DarkRed : _idle;
                Add.Content = "FUEL   " + Op("FuelAdd");
                Tyres.Content = "TYRES   " + Op("Tyres");
                Tear.Content = "TEAR-OFF   " + (Flag("TearOff") ? "ON" : "OFF");
                Repair.Content = "REPAIR   " + (Flag("Repair") ? "ON" : "OFF");
                Repair.IsEnabled = Flag("RepairAvailable") || Flag("Repair");
                Loss.Text = "Box   " + Op("BoxSec") + " s     /     Loss   " + Op("LossSec") + " s   EST";
                if (History.Visibility == Visibility.Visible) ShowHistory(record);
                if (Rotation.Visibility == Visibility.Visible) DrivingTotals.Text = Totals(record);
                if (Cars.Visibility == Visibility.Visible)
                {
                    var selected = ClassGrid.SelectedItem as EngineerRival;
                    var rows = _state.ClassField.Where(r => ready && r.Offset != 0 &&
                        (Nearby.IsChecked != true || Math.Abs(r.Offset) <= 3)).ToArray();
                    if (ClassGrid.Items.Cast<EngineerRival>().SequenceEqual(rows))
                        ClassGrid.Items.Refresh();
                    else ClassGrid.ItemsSource = rows;
                    ClassGrid.SelectedItem = rows.Contains(selected) ? selected : rows.FirstOrDefault();
                    Timeline.Text = (ClassGrid.SelectedItem as EngineerRival)?.Detail(LaneTime.IsChecked == true)
                        ?? "Waiting for a verified class field";
                    Rivals.Text = string.Join("\n", new[] { "Leader", "Ahead", "Behind" }.Select(side =>
                        side + "    " + Read(side + ".Line") + "    " + Read(side + ".Name")));
                    Traffic.Text = string.Join("\n", Enumerable.Range(1, 5).Reverse().Select(n => Read("Track.Ahead" + n + ".Line"))
                        .Concat(new[] { Read("Team") }).Concat(Enumerable.Range(1, 5).Select(n => Read("Track.Behind" + n + ".Line"))));
                }
            }
        }
    }
}
