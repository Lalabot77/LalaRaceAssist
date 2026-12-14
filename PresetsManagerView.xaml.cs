// PresetsManagerView.xaml.cs
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LaunchPlugin
{
    public partial class PresetsManagerView : UserControl, INotifyPropertyChanged
    {
        private readonly FuelCalcs _vm;
        private Window _hostWindow;
        private bool _isVmSubscribed;
        private bool _isCleanedUp;

        private RacePreset _editingPreset;      // working copy for the right pane
        private RacePreset _editorSelection;    // local selection for the left list (decoupled from VM.SelectedPreset)
        private string _originalName;           // original name of the working copy, for rename-on-save
        private bool _autoConvertedFromLegacy;
        private double? _autoConvertedMaxFuelPercent;

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public RacePreset EditingPreset
        {
            get => _editingPreset;
            private set
            {
                _editingPreset = value;
                OnPropertyChanged(nameof(EditingPreset));
                OnPropertyChanged(nameof(EditingPreRaceModeIndex));
            }
        }

        public int EditingPreRaceModeIndex
        {
            get
            {
                int mode = EditingPreset?.PreRaceMode ?? 2;
                return mode >= 0 && mode <= 2 ? mode : 2;
            }
            set
            {
                if (EditingPreset == null || value < 0 || value > 2 || EditingPreset.PreRaceMode == value) return;
                EditingPreset.PreRaceMode = value;
                OnPropertyChanged(nameof(EditingPreRaceModeIndex));
            }
        }

        /// <summary>
        /// Local selection for the presets list on this view.
        /// This is intentionally NOT bound to VM.SelectedPreset so the Strategy tab combo won't jump.
        /// </summary>
        public RacePreset EditorSelection
        {
            get => _editorSelection;
            set
            {
                if (!ReferenceEquals(_editorSelection, value))
                {
                    _editorSelection = value;
                    OnPropertyChanged(nameof(EditorSelection));
                    RebuildWorkingCopyFromEditorSelection();
                    NotifyActivePresetIndicator();
                }
            }
        }

        public string ActivePresetHelperText
        {
            get
            {
                var active = GetActivePreset();
                var name = active?.Name ?? "(none)";
                return $"Active preset in Strategy tab: {name}";
            }
        }

        public bool IsEditingActivePreset
        {
            get
            {
                var active = GetActivePreset();
                if (active == null || EditorSelection == null) return false;

                return string.Equals(active.Name, EditorSelection.Name, StringComparison.OrdinalIgnoreCase);
            }
        }

        public PresetsManagerView(FuelCalcs fuelVm)
        {
            InitializeComponent();
            _vm = fuelVm ?? throw new ArgumentNullException(nameof(fuelVm));

            // Use the VM as DataContext for lists/collections, but keep selection local
            DataContext = _vm;

            _vm.PropertyChanged += OnVmPropertyChanged;
            _isVmSubscribed = true;
            _isCleanedUp = false;
            Loaded += OnViewLoaded;
            Unloaded += OnViewUnloaded;

            // Start with the active Strategy preset when possible, otherwise the first available preset.
            // EditorSelection = ResolveInitialSelection(); removed because possible simhub crash if presets are loaded asynchronously and this runs before they're ready. Instead, rely on the user to click/select a preset to start editing, which is more intuitive anyway.
        }

        private RacePreset GetActivePreset() => _vm?.AppliedPreset ?? _vm?.SelectedPreset;

        private RacePreset ResolveInitialSelection()
        {
            var presets = _vm?.AvailablePresets;
            if (presets == null || presets.Count == 0)
            {
                return null;
            }

            var active = GetActivePreset();
            if (active != null)
            {
                var activeMatch = presets.FirstOrDefault(x =>
                    x != null && string.Equals(x.Name, active.Name, StringComparison.OrdinalIgnoreCase));
                if (activeMatch != null)
                {
                    return activeMatch;
                }
            }

            return presets.FirstOrDefault(x => x != null);
        }

        private void OnVmPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(FuelCalcs.SelectedPreset) ||
                e.PropertyName == nameof(FuelCalcs.AppliedPreset) ||
                e.PropertyName == nameof(FuelCalcs.HasSelectedPreset))
            {
                NotifyActivePresetIndicator();
            }
        }

        private void CleanupSubscriptions()
        {
            if (_isCleanedUp)
            {
                return;
            }

            if (_isVmSubscribed)
            {
                _vm.PropertyChanged -= OnVmPropertyChanged;
                _isVmSubscribed = false;
            }

            if (_hostWindow != null)
            {
                _hostWindow.Closed -= OnHostWindowClosed;
                _hostWindow = null;
            }

            _isCleanedUp = true;
        }

        private void OnViewLoaded(object sender, RoutedEventArgs e)
        {
            // Resolve initial selection only after the control is fully loaded
            if (EditorSelection == null)
            {
                EditorSelection = ResolveInitialSelection();
            }

            var hostWindow = Window.GetWindow(this);
            if (ReferenceEquals(_hostWindow, hostWindow))
            {
                return;
            }

            if (_hostWindow != null)
            {
                _hostWindow.Closed -= OnHostWindowClosed;
            }

            _hostWindow = hostWindow;
            if (_hostWindow != null)
            {
                _hostWindow.Closed += OnHostWindowClosed;
            }
        }

        private void OnViewUnloaded(object sender, RoutedEventArgs e)
        {
            CleanupSubscriptions();
        }

        private void OnHostWindowClosed(object sender, EventArgs e)
        {
            CleanupSubscriptions();
        }

        private void NotifyActivePresetIndicator()
        {
            OnPropertyChanged(nameof(ActivePresetHelperText));
            OnPropertyChanged(nameof(IsEditingActivePreset));
        }

        /// <summary>
        /// Build/refresh the right-side editor from the local selection.
        /// </summary>
        // Build/refresh the right-side editor from the local selection.
        private void RebuildWorkingCopyFromEditorSelection()
        {
            var s = EditorSelection;
            EditingPreset = s != null ? CreateEditableCopy(s) : new RacePreset { Name = string.Empty };
            _originalName = s?.Name ?? string.Empty;
        }

        private RacePreset CreateEditableCopy(RacePreset p)
        {
            var clone = Clone(p);
            _autoConvertedFromLegacy = false;
            _autoConvertedMaxFuelPercent = null;
            if (!clone.MaxFuelPercent.HasValue && clone.LegacyMaxFuelLitres.HasValue)
            {
                var baseTank = _vm?.MaxFuelOverrideMaximum ?? 0.0;
                if (baseTank > 0.0)
                {
                    clone.MaxFuelPercent = Math.Round((clone.LegacyMaxFuelLitres.Value / baseTank) * 100.0, 1);
                    _autoConvertedFromLegacy = true;
                    _autoConvertedMaxFuelPercent = clone.MaxFuelPercent;
                }
            }

            return clone;
        }

        private static RacePreset Clone(RacePreset p) => new RacePreset
        {
            Name = p.Name,
            Type = p.Type,
            RaceMinutes = p.RaceMinutes,
            RaceLaps = p.RaceLaps,
            PreRaceMode = p.PreRaceMode,
            PitServiceRegulation = PitServiceTimeModel.NormalizeRegulation(p.PitServiceRegulation),
            TyreStopExpected = p.ResolvedTyreStopExpected,
            TireChangeTimeSec = p.TireChangeTimeSec,
            MaxFuelPercent = p.MaxFuelPercent,
            LegacyMaxFuelLitres = p.LegacyMaxFuelLitres,
            ContingencyInLaps = p.ContingencyInLaps,
            ContingencyValue = p.ContingencyValue
        };

        private void OnSaveEdits(object sender, RoutedEventArgs e)
        {
            try
            {
                if (EditingPreset == null || string.IsNullOrWhiteSpace(EditingPreset.Name))
                {
                    MessageBox.Show("Preset must have a name.", "Presets",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Normalize by type (only one of Minutes/Laps should be set)
                if (EditingPreset.Type == RacePresetType.TimeLimited)
                {
                    if (!EditingPreset.RaceMinutes.HasValue || EditingPreset.RaceMinutes.Value < 1)
                        EditingPreset.RaceMinutes = 1;
                    EditingPreset.RaceLaps = null;
                }
                else
                {
                    if (!EditingPreset.RaceLaps.HasValue || EditingPreset.RaceLaps.Value < 1)
                        EditingPreset.RaceLaps = 1;
                    EditingPreset.RaceMinutes = null;
                }

                // Save (VM updates in place, persists, refreshes collection, reapplies if active)
                var normalized = Clone(EditingPreset);
                if (normalized.MaxFuelPercent.HasValue)
                {
                    if (_autoConvertedFromLegacy &&
                        normalized.LegacyMaxFuelLitres.HasValue &&
                        normalized.MaxFuelPercent == _autoConvertedMaxFuelPercent)
                    {
                        normalized.MaxFuelPercent = null;
                    }
                    else
                    {
                        normalized.LegacyMaxFuelLitres = null;
                    }
                }

                var saved = _vm.SavePresetEdits(_originalName, normalized);
                _originalName = saved?.Name ?? EditingPreset.Name; // track new name for subsequent edits

                // Keep editing the same (possibly renamed) preset using LOCAL selection
                EditorSelection = saved ?? _vm.AvailablePresets?.FirstOrDefault(x =>
                    string.Equals(x.Name, _originalName, StringComparison.OrdinalIgnoreCase));

                var owner = Window.GetWindow(this);
                owner?.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Save Preset",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnCreateNewPreset(object sender, RoutedEventArgs e)
        {
            try
            {
                var created = _vm.CreatePresetFromDefaults();

                // Immediately select it locally so the right-hand editor shows it
                EditorSelection = created;

                // No need to call RebuildWorkingCopy... the EditorSelection setter already rebuilds
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Create Preset",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnDiscardChanges(object sender, RoutedEventArgs e) => RebuildWorkingCopyFromEditorSelection();

        /// <summary>
        /// This is the "Save Strategy Data as Preset" button (kept as-is, logic unchanged).
        /// It reads the current Strategy screen values via VM and saves a new preset.
        /// </summary>
        private void OnSaveCurrentAsPreset(object sender, RoutedEventArgs e)
        {
            try
            {
                var name = ActionNameBox.Text?.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Enter a preset name first.", "Presets",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var saved = _vm.SaveCurrentAsPreset(name, overwriteIfExists: false);
                ActionNameBox.Clear();

                // After VM save, reselect the newly created preset locally if it exists
                EditorSelection = saved ?? _vm.AvailablePresets?.FirstOrDefault(x =>
                    string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Save Preset",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnRenamePreset(object sender, RoutedEventArgs e)
        {
            try
            {
                var sel = EditorSelection;
                if (sel == null) return;

                var newName = ActionNameBox.Text?.Trim();
                if (string.IsNullOrEmpty(newName))
                {
                    MessageBox.Show("Enter the new name.", "Rename Preset",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                _vm.RenamePreset(sel.Name, newName);
                ActionNameBox.Clear();

                // Move local selection to the renamed item and rebuild editor
                EditorSelection = _vm.AvailablePresets?.FirstOrDefault(x =>
                    string.Equals(x.Name, newName, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Rename Preset",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnDeletePreset(object sender, RoutedEventArgs e)
        {
            try
            {
                var sel = EditorSelection;
                if (sel == null) return;

                var confirm = MessageBox.Show($"Delete preset '{sel.Name}'?",
                    "Delete Preset", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirm == MessageBoxResult.Yes)
                {
                    _vm.DeletePreset(sel.Name);
                    // pick first remaining item (or none) and rebuild editor
                    EditorSelection = _vm.AvailablePresets?.FirstOrDefault(x => x != null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Delete Preset",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
