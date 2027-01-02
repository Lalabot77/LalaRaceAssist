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
        private string _edit, _feedbackToken, _initialQuantity, _entryMessage;
        private string _initialBurn, _shownToken;
        private bool _entryRejected;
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
            foreach (var input in new[] { Quantity, Burn })
            {
                input.GotKeyboardFocus += (s, e) => BeginEdit();
                input.LostKeyboardFocus += (s, e) => FinishEdit();
                input.KeyDown += (s, e) =>
                {
                    if (e.Key != System.Windows.Input.Key.Enter) return;
                    e.Handled = true;
                    FinishEdit();
                    BeginEdit();
                };
            }
            Refresh();
        }

        private void BeginEdit()
        {
            if (_edit != null) return;
            _entryRejected = false;
            _edit = _shownToken;
            _initialQuantity = Quantity.Text;
            _initialBurn = Burn.Text;
        }

        private bool FinishEdit()
        {
            if (_edit == null) return true;
            var token = _edit;
            _edit = null;
            bool amount = Quantity.Text != _initialQuantity, rate = Burn.Text != _initialBurn;
            if (!amount && !rate) return true;
            double litres = 0, burn = 0;
            bool accepted = (!amount || Parse(Quantity.Text, out litres)) && (!rate || Parse(Burn.Text, out burn)) &&
                _state.EditFuel(token, amount ? (double?)litres : null, rate ? (double?)burn : null);
            _entryRejected = !accepted;
            _entryMessage = accepted ? "Working values changed. Confirm the driver report separately." :
                "Entry rejected. Check the current values, source and team progress.";
            _feedbackToken = _state.EditToken;
            Refresh();
            return accepted;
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
            _entryMessage = null;
            _feedbackToken = null;
            if (action == "ConfirmFuel" || action == "FuelPlus" || action == "FuelMinus" ||
                action == "RatePlus" || action == "RateMinus" || action == "ReserveUp" ||
                action == "ReserveDown" || action == "InheritReserve")
            {
                // Focus can leave invalid or superseded text on the same press.
                // Never turn that press into a report of the newly refreshed values.
                if (!FinishEdit() || _entryRejected)
                {
                    _entryRejected = false;
                    _entryMessage = "Entry rejected. Review the displayed values before trying again.";
                    Refresh();
                    return;
                }
                if (!_state.AdjustFuel(_shownToken, action))
                    _entryMessage = "Unavailable, at limit or changed. Check the current working values.";
                else if (action == "ConfirmFuel") _entryMessage = null;
                _feedbackToken = _state.EditToken;
            }
            else if (!_state.Act(action)) _entryMessage = "Unavailable for the current observation.";
            Refresh();
        }

        private static string Show(object value, string format = "0.0")
        {
            if (value is double n) return n.ToString(format, CultureInfo.CurrentCulture);
            return string.IsNullOrWhiteSpace(value?.ToString()) ? "—" : value.ToString();
        }

        private RecoveryPreview _recovery;
        private EngineerCheckpoint _displayedCheckpoint;
        private int _displayedIndex;
        private DateTime? _displayedPit;
        private bool _displayedFollow;
        private EngineerGap _shownGap;
        private bool _settingPit, _following;
        private string _editedPit;

        private void DeadlineEdited(object sender, TextChangedEventArgs args)
        {
            if (_settingPit || _state == null) return;
            _editedPit = Deadline.Text;
            AcceptGap.IsChecked = false;
            Refresh();
        }

        private void AdjustPit(object sender, RoutedEventArgs args)
        {
            if (_recovery?.Pit == null) return;
            Deadline.Text = RecoveryPreview.Z(_recovery.Pit.Value.AddMinutes(int.Parse((string)((Button)sender).Tag)));
        }

        private void AcknowledgeRecovery(object sender, RoutedEventArgs args) => Refresh();

        private void PreviewStart(object sender, RoutedEventArgs args)
        {
            _state.CancelStart();
            _editedPit = null;
            AcceptGap.IsChecked = false;
            Attempt(() =>
            {
                bool withPlan = (string)((Button)sender).Tag == "Original";
                var plan = withPlan ? _state.Latest() : null;
                EngineerPlan.Require(!withPlan || plan != null, "No saved original. Preview without a plan.");
                _state.PrepareStart(plan);
                PlanResult.Text = "";
                RecoveryPanel.IsExpanded = true;
            });
            Refresh();
        }

        private void CancelRecovery(object sender, RoutedEventArgs args)
        {
            _state.CancelStart();
            _editedPit = null;
            AcceptGap.IsChecked = false;
            RecoveryPanel.IsExpanded = false;
            Refresh();
        }

        private void CommitRecovery(object sender, RoutedEventArgs args)
        {
            bool accepted = sender == StartNow ? _state.RequestStart(_recovery, AcceptGap.IsChecked == true) :
                _state.RequestRecovery(_recovery, AcceptGap.IsChecked == true);
            AcceptGap.IsChecked = false;
            Refresh();
            if (!accepted) RecoveryResult.Text = "Decision changed or storage busy · check and confirm again";
        }

        private void RefreshRecovery(EngineerEvent record)
        {
            var start = _state.InspectStart(_editedPit);
            var c = start != null ? start.Source : record?.Recovery;
            var gap = c?.Gaps.LastOrDefault();
            bool following = _state.FollowKey != null && gap != null;
            bool alignment = record?.Recording != null && gap == null && c != null && !following;
            var undo = alignment ? _state.InspectRecovery(null, true) : null;
            StartOptions.Visibility = _state.CanPreviewStart ? Visibility.Visible : Visibility.Collapsed;
            StartOptions.IsEnabled = !_state.BusyRecording;
            RecordingStatus.Text = (record != null && _state.Storage == "Local" && record.Recording == null && record.Recovery == null ?
                "NORMAL RECORDING · " : "") + _state.HistoryStatus + (record?.Recording == null ? "" : "   /   " + record.Recording.Summary) +
                (_state.SeparateHistory ? "   /   Earlier file isolated, read-only" : "") +
                (_state.Storage == "Unsaved" ? "   /   " + _state.RecoveryMessage : "") +
                (_state.EditFeedback == null ? "" : "   /   " + _state.EditFeedback);
            bool partial = start != null || undo != null || _state.Storage == "Recovery held" || gap != null || record?.Current?.TimingGap == true || record?.Actual.Any(a => a.TimingGap) == true;
            RecoveryPanel.Visibility = partial ? Visibility.Visible : Visibility.Collapsed;
            if (_shownGap != gap || following != _following || !partial || _recovery?.Start != start?.Start)
            {
                _shownGap = gap;
                if ((following && !_following) || (_recovery?.Start != null && record?.Recording != null && c != null))
                    Populate(_state.Forecast.Copy());
                _following = following;
                _editedPit = null;
                _recovery = null;
                AcceptGap.IsChecked = false;
                RecoveryPanel.IsExpanded = start != null || (gap != null && !following);
            }
            if (!partial) return;
            RecoveryPanel.Header = start != null ? "START FROM NOW    /    INDEPENDENT RECORDING    /    PREVIEW" :
                undo != null ? "WORKING SCHEDULE    /    DETACHED    /    PARTIAL HISTORY" : following && !_state.FollowExpired ? "FOLLOWING / PARTIAL HISTORY" :
                "RACE PLAN RECOVERY    /    DETACHED    /    PARTIAL HISTORY";
            var p = start ?? undo ?? _state.InspectRecovery(_editedPit, following);
            if (_recovery == null || !_recovery.SameDecision(p)) AcceptGap.IsChecked = false;
            _recovery = p;
            bool ready = start != null || (p?.Epoch != null && !_state.FollowExpired);
            bool allow = ready && p.Block == null && !_state.BusyRecording;
            Coverage.Text = start != null ? "DATA GAP · earlier activity and duration unknown. Start a PARTIAL stint. Follow stays detached." :
                record?.Recording != null && gap == null ? record.Recording.Summary : gap?.Summary ?? "Missing coverage · qualified UTC boundaries unavailable";
            Outstanding.Text = string.Join("\n", record.Actual.Select((s,i) => s.Decision != null && !s.Decision.Advances ?
                "OPEN · Visit " + (i+1) + " · " + s.Decision.Description : null).Where(t => t != null));
            Outstanding.Visibility = Outstanding.Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
            Stay.Visibility = following ? Visibility.Collapsed : Visibility.Visible;
            Stay.Content = start == null ? "STAY DETACHED" : "CANCEL";
            Stay.IsEnabled = !_state.BusyRecording;
            StartNow.Visibility = start == null ? Visibility.Collapsed : Visibility.Visible;
            Resume.Visibility = start == null && undo == null && !following ? Visibility.Visible : Visibility.Collapsed;
            UndoAnchor.Visibility = following || undo != null ? Visibility.Visible : Visibility.Collapsed;
            UndoAnchor.Content = undo != null ? "UNDO ALIGNMENT" : "UNDO RECOVERY";
            AcceptGap.Content = start != null ? "I verified the entry, UTC and plan choice. Earlier activity is unknown." :
                "I acknowledge the gap. Unverified work stays open.";
            Resume.IsEnabled = UndoAnchor.IsEnabled = StartNow.IsEnabled = allow && AcceptGap.IsChecked == true;
            AcceptGap.IsEnabled = allow;
            DeadlineControls.Visibility = ready && c != null && c.Rows[p.Index].PitUtc.HasValue && !p.Undo ?
                Visibility.Visible : Visibility.Collapsed;
            RecoveryRows.Visibility = ready && c != null ? Visibility.Visible : Visibility.Collapsed;
            if (!ready)
            {
                RecoveryFacts.Text = "Read only · qualified checkpoint and CORE 026 authority required";
                RecoveryRows.ItemsSource = null;
                PreviewLabel.Text = FuelReach.Text = RangeCheck.Text = RecoveryResult.Text = "";
                return;
            }
            string At(DateTime? time) => time?.ToString("dd MMM HH:mm:ss'Z'", CultureInfo.InvariantCulture) ?? "END";
            string Delta(TimeSpan? span) => EngineerSession.Duration(span?.TotalSeconds);
            RecoveryFacts.Text = (gap == null ? p.Frame.Event + " / " + p.Frame.Entry + " · " + At(p.Now) +
                " · session " + EngineerSession.Duration(p.Time) + " · progress " + Show(p.Progress, "0.00") :
                "Last observed   " + RecoveryPreview.Z(gap.StartUtc) + " · " + Show(gap.LastDriver)) +
                "      Current   " + Show(p.Frame.Driver) + " · " + (p.Frame.Driving == true ? "Driver" : p.Frame.Driving == false ? "Observer" : "Role unknown") +
                "\nFuel   " + Show(p.Fuel) + " L · " + p.FuelSource +
                (p.ReportAge.HasValue ? " · " + EngineerSession.Duration(p.ReportAge) + " ago" : "") +
                "      Burn   " + Show(p.Burn,"0.00") + " L/lap · " + p.BurnSource +
                "      Reserve   " + Show(p.Reserve,"0.000") + " L      Capacity   " + Show(p.Capacity) + " L";
            _settingPit = true;
            Deadline.Text = _editedPit ?? RecoveryPreview.Z(p.Pit);
            _settingPit = false;
            TimeToPit.Text = p.Pit > p.Now ? Delta(p.Pit - p.Now) + " to pit · from " + At(p.Now) : "Check deadline";
            FuelReach.Text = "Fuel reach · EST   " + (p.Reach.HasValue ? At(p.Reach) + " · " + Show(p.Laps,"0.##") + " laps" : "unavailable") +
                (c == null ? "" : "      Following stop   " + At(p.Following));
            RecoveryResult.Text = _state.BusyRecording ? "Saving · wait for verified recording" :
                p.Block ?? _state.RecoveryMessage ?? (c == null ? "No schedule will be attached." :
                    "Only the next working pit changes. Later deadlines stay fixed.");
            if (c == null)
            {
                RangeCheck.Text = "";
                PreviewLabel.Text = "NO ORIGINAL PLAN SELECTED";
                RecoveryRows.ItemsSource = null;
                return;
            }
            RangeCheck.Foreground = p.Margin < TimeSpan.Zero ? Brushes.Orange : Brushes.LightCyan;
            RangeCheck.Text = !p.Source.Rows[p.Index].PitUtc.HasValue ? "END OF PLAN · no future stop" :
                (p.Margin < TimeSpan.Zero ? "Fuel shortfall   " + Delta(-p.Margin) : "Fuel margin   " + Delta(p.Margin)) +
                (p.Interval.HasValue ? "      Between stops   " + Delta(p.Interval) + " · " + p.Warning +
                    (p.FollowingLaps.HasValue ? " · " + Show(p.FollowingLaps,"0") + " laps estimated" : "") : "");
            PreviewLabel.Text = start != null ? "ORIGINAL   " + Show(c.Original.Source) + " · " + At(c.StartUtc) +
                (c.Original.EntryKey == null ? " · Check unbound plan" : "") + " · Stint " + (p.Index+1) +
                " · " + p.Index + " earlier stops unverified" :
                (following ? "FIXED SCHEDULE" : "WORKING FORECAST / PREVIEW") +
                "    ·    Original r" + c.OriginalRevision + " preserved    ·    Working r" + c.Revision;
            if (_displayedCheckpoint == c && _displayedIndex == p.Index && _displayedPit == p.Pit && _displayedFollow == following &&
                RecoveryRows.ItemsSource != null) return;
            _displayedCheckpoint = c;
            _displayedIndex = p.Index;
            _displayedPit = p.Pit;
            _displayedFollow = following;
            RecoveryRows.ItemsSource = c.Rows.Skip(p.Index).Select((r,i) => new {
                Row = r.No, r.Driver, Original = r.No <= c.OriginalPits.Count ? At(c.OriginalPits[r.No-1]) : "—",
                Working = i == 0 && !p.Pit.HasValue && r.PitUtc.HasValue ? "—" : At(i == 0 ? p.Pit : r.PitUtc),
                Status = i == 0 ? (following ? "Current" : "Proposed current row") : r.Status
            }).ToList();

        }

        private object _shownReview;

        private void ReviewSaveOutcomes(object sender, RoutedEventArgs args)
        {
            _state.AcknowledgeSaves(_shownReview);
            Refresh();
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
                    _entryMessage = null;
                    _feedbackToken = null;
                    if (!ready) _edit = null;
                }
                var report = ready ? _state.ReportFeedback : null;
                Feedback.Text = _entryMessage == null ? report ?? "" : report == null ? _entryMessage :
                    _entryMessage + "     /     " + report;
                var record = _state.HistoryVisible ? _state.Record : null;
                bool teamVisible = _state.Read("Team") != null;
                Identity.Text = teamVisible ? Read("Team") + "    " + Read("Overview.Driver") : "RACE ENGINEER";
                Clock.Text = teamVisible ? Read("RaceRemaining") : "—";
                Status.Text = teamVisible ? _state.HistoryStatus.ToUpperInvariant() + "     /     " + Op("FuelSource") +
                    "     /     TEAM POINTS   " + Read("Points") : "WAITING FOR A VERIFIED RACE ENTRY";
                if (teamVisible && _state.EditFeedback != null) Status.Text += "     /     " + _state.EditFeedback;
                SaveSummary.Text = _state.SaveSummary(out _shownReview);
                SavePanel.Visibility = SaveSummary.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
                ReviewSaves.Visibility = _shownReview == null ? Visibility.Collapsed : Visibility.Visible;
                SaveSummary.Foreground = _shownReview == null ? Brushes.LightCyan : Brushes.Orange;
                // With no callbacks the view can age out before the session sees the gap.
                if (!_state.HistoryVisible || _state.FollowExpired || (_state.Forecast == null && Schedule.ItemsSource != null))
                {
                    DriftLabel.Text = !_state.HistoryVisible || _state.FollowExpired ?
                        "Follow unavailable · review current authority" : _state.Drift;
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
                if (record == null)
                {
                    _reviewRevision = -1;
                    ServiceReview.Visibility = Visibility.Collapsed;
                }
                else RefreshService(ready);
                RefreshRecovery(record);
                Amount.Text = Op("Fuel") + " L";
                Rate.Text = Op("Burn", "0.00") + " L/lap";
                Remaining.Text = Op("StintRemaining");
                Anchor.Text = "Source   " + Op("FuelSource") + "     /     Last report   " + Op("Confirmed") + " L     /     Age   " +
                    EngineerSession.Duration(_state.Operation("AgeSec") as double?) + (Flag("Reminder") ? "     CHECK FUEL" : "");
                if (Flag("FuelDirty")) Anchor.Text += "     UNCONFIRMED";
                bool attention = Flag("Reminder") || Flag("FuelDirty");
                Anchor.Foreground = attention ? Brushes.Orange : Brushes.LightGray;
                ConfirmFuel.Foreground = attention ? Brushes.Orange : Brushes.White;
                ConfirmFuel.IsEnabled = Flag("CanConfirm");
                ReserveStatus.Text = !ready ? "Pit reserve unavailable" : "Pit reserve   " + Op("ReservePercent","0.####") + "%   /   " +
                    Op("Reserve","0.00") + " L   ·   " + (Flag("ReserveLocal") ? "LOCAL" : "INHERITED");
                Quantity.IsReadOnly = !Flag("FuelEditable") || Op("FuelSource") == "MEASURED";
                Burn.IsReadOnly = !Flag("FuelEditable");
                if (_edit == null)
                {
                    _shownToken = _state.EditToken;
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
