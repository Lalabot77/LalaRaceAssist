using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using SimHub.Plugins;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace LaunchPlugin
{
    public class FuelCalcs : INotifyPropertyChanged
    {
        // --- Enums and Structs ---
        public enum RaceType { LapLimited, TimeLimited, LiveDetect }
        public enum RaceBasisMode { Preset, LapLimited, TimeLimited, LiveDetect }
        public enum PlanningMode { Live, Manual }
        public enum TrackCondition { Dry, Wet }
        public enum PlanningSourceMode { Profile, LiveSnapshot }
        public enum PreRaceMode
        {
            NoStop = 0,
            SingleStop = 1,
            MultiStop = 2,
            Auto = 3 // legacy persisted alias (normalized to MultiStop)
        }
    public readonly struct FuelTimingSnapshot
    {
        public double RefuelRateLps { get; }
        public double TireChangeTimeSeconds { get; }
        public double PitLaneLossSeconds { get; }

        public FuelTimingSnapshot(double refuelRateLps, double tireChangeTimeSeconds, double pitLaneLossSeconds)
        {
            RefuelRateLps = refuelRateLps;
            TireChangeTimeSeconds = tireChangeTimeSeconds;
            PitLaneLossSeconds = pitLaneLossSeconds;
        }
    }

    private bool TryGetPresetRaceBasis(out bool isTimeLimited, out double raceLength)
    {
        isTimeLimited = false;
        raceLength = 0.0;

        if (_appliedPreset == null) return false;
        if (_appliedPreset.Type == RacePresetType.TimeLimited && _appliedPreset.RaceMinutes.HasValue
            && !double.IsNaN(_appliedPreset.RaceMinutes.Value) && !double.IsInfinity(_appliedPreset.RaceMinutes.Value)
            && _appliedPreset.RaceMinutes.Value > 0)
        {
            isTimeLimited = true;
            raceLength = _appliedPreset.RaceMinutes.Value;
            return true;
        }
        if (_appliedPreset.Type == RacePresetType.LapLimited && _appliedPreset.RaceLaps.HasValue
            && !double.IsNaN(_appliedPreset.RaceLaps.Value) && !double.IsInfinity(_appliedPreset.RaceLaps.Value)
            && _appliedPreset.RaceLaps.Value > 0)
        {
            isTimeLimited = false;
            raceLength = _appliedPreset.RaceLaps.Value;
            return true;
        }
        return false;
    }

    private bool TryGetLiveDetectedRaceBasis(out bool isTimeLimited, out double raceLength)
    {
        isTimeLimited = false;
        raceLength = 0.0;
        if (!IsLiveSessionActive || !_liveDetectedRaceType.HasValue) return false;

        if (_liveDetectedRaceType.Value == RaceType.TimeLimited && _lastLiveDetectedRaceMinutes > 0.0
            && !double.IsNaN(_lastLiveDetectedRaceMinutes) && !double.IsInfinity(_lastLiveDetectedRaceMinutes))
        {
            isTimeLimited = true;
            raceLength = _lastLiveDetectedRaceMinutes;
            return true;
        }
        if (_liveDetectedRaceType.Value == RaceType.LapLimited && _lastLiveDetectedRaceLaps > 0.0
            && !double.IsNaN(_lastLiveDetectedRaceLaps) && !double.IsInfinity(_lastLiveDetectedRaceLaps))
        {
            raceLength = _lastLiveDetectedRaceLaps;
            return true;
        }
        return false;
    }

    private bool TryGetEffectiveRaceBasis(out bool isTimeLimited, out double raceLength)
    {
        if (SelectedPlanningMode == PlanningMode.Live)
        {
            if (TryGetLiveDetectedRaceBasis(out isTimeLimited, out raceLength)) return true;
            return TryGetPresetRaceBasis(out isTimeLimited, out raceLength);
        }

        isTimeLimited = false;
        raceLength = 0.0;

        if (SelectedRaceBasisMode == RaceBasisMode.Preset)
        {
            return TryGetPresetRaceBasis(out isTimeLimited, out raceLength);
        }

        if (SelectedRaceBasisMode == RaceBasisMode.TimeLimited)
        {
            isTimeLimited = true;
            raceLength = RaceMinutes;
            return raceLength > 0.0 && !double.IsNaN(raceLength) && !double.IsInfinity(raceLength);
        }

        if (SelectedRaceBasisMode == RaceBasisMode.LapLimited)
        {
            isTimeLimited = false;
            raceLength = RaceLaps;
            return raceLength > 0.0 && !double.IsNaN(raceLength) && !double.IsInfinity(raceLength);
        }

        return false;
    }

    internal PlannerLiveSessionMatchSnapshot GetPlannerSessionMatchSnapshot()
    {
        string plannerCar = (SelectedCarProfile?.ProfileName ?? string.Empty).Trim();

        string plannerTrack = string.Empty;
        var selectedTrack = SelectedTrackStats;
        if (selectedTrack != null && !string.IsNullOrWhiteSpace(selectedTrack.Key))
        {
            plannerTrack = selectedTrack.Key.Trim();
        }
        else if (!string.IsNullOrWhiteSpace(_lastLoadedTrackKey))
        {
            // Keep the last planner track key as a bounded fallback to avoid transient
            // false mismatch windows while planner rows refresh after unrelated edits.
            plannerTrack = _lastLoadedTrackKey.Trim();
        }

        bool hasComparableBasis = SelectedPlanningMode == PlanningMode.Live
            ? TryGetLiveDetectedRaceBasis(out bool plannerTimeLimited, out double plannerRaceLength)
            : TryGetEffectiveRaceBasis(out plannerTimeLimited, out plannerRaceLength);

        return new PlannerLiveSessionMatchSnapshot
        {
            PlannerCar = plannerCar,
            PlannerTrack = plannerTrack,
            HasPlannerBasis = hasComparableBasis,
            PlannerBasisIsTimeLimited = plannerTimeLimited,
            HasPlannerRaceLength = hasComparableBasis && plannerRaceLength > 0.0,
            PlannerRaceLengthValue = plannerRaceLength
        };
    }

    private struct Visit
    {
        public int AfterLap;
        public double Start, Loss, Add, Refuel;
    }

    private sealed class StrategyResult
    {
        public string Error;
        public readonly List<Visit> Visits = new List<Visit>();
        public int PlayerLaps, FundedLaps;
        public double Pace, TotalFuel, FirstStintFuel, TotalTime;
        public StrategyResult Conditional;
        public bool EffectiveLeader, Uncertain;
        public double TotalDriveTime => PlayerLaps * Pace;
        public int Stops => Visits.Count;
    }

    // Matched pre-grid burn variants use the same funded distance, including any tie coverage.
    private const int MaxRaceLaps = 100000;
    internal int FundedRaceLaps { get; private set; }
    internal int TimedFuelLaps { get; private set; }

    // --- Private Fields ---
    private readonly LalaLaunch _plugin;
    private CarProfile _selectedCarProfile; // CHANGED to CarProfile object
    private string _selectedTrack;
    private RaceType _raceType;
    private RaceBasisMode _raceBasisMode = RaceBasisMode.TimeLimited;
    private bool _hasAutoSelectedLiveDetectDefault;
    private bool _raceBasisPlannerTouchedByUser;
    private bool _suppressRaceBasisPlannerTouch;
    private RaceType? _liveDetectedRaceType;
    private string _liveDetectHelperText = "Live Detect: no declared race found";
    private double _lastLiveDetectedRaceLaps;
    private double _lastLiveDetectedRaceMinutes;
    private double _raceLaps;
    private double _raceMinutes;
    private string _estimatedLapTime;
    private double _fuelPerLap;
    private TrackCondition _selectedTrackCondition;
    private double _maxFuelOverride;
    private double _tireChangeTime;
    private double _pitLaneTimeLoss;
    private PitServiceRegulation _selectedPitServiceRegulation = PitServiceRegulation.DefaultSequential;
    private double _fuelSaveTarget;
    private string _timeLossPerLapOfFuelSave;
    private double _formationLapFuelLiters = 1.5;
    private double _totalFuelNeeded;
    private int _requiredPitStops;
    private string _stintBreakdown;
    private int _stopsSaved;
    private string _totalTimeDifference;
    private string _extraTimeAfterLeader;
    private double _strategyLeaderExtraSecondsAfterZero;
    private double _strategyDriverExtraSecondsAfterZero;
    private double _firstStintFuel;
    private double _plannerNextAddLitres;
    private string _validationMessage;
    private double _firstStopTimeLoss;
    private double _refuelRate;
    private double _baseDryFuelPerLap;
    private bool _isTrackConditionManualOverride;
    private bool _isApplyingAutomaticTrackCondition;
    private string _trackConditionModeLabel = "Automatic (dry)";
    
    private double _lastLoggedLeaderDeltaSeconds = 0.0;
    private double _lastLoggedStrategyLeaderLap = 0.0;
    private double _lastLoggedStrategyEstLap = 0.0;

        // Leader delta handling
        private double _leaderDeltaSeconds;          // effective delta used by strategy & UI

        // Separate storage for live vs manual deltas
        private double _liveLeaderDeltaSeconds;      // from telemetry
        private double _manualLeaderDeltaSeconds;    // from the slider
        private string _manualLeaderDeltaCarKey = string.Empty;
        private string _manualLeaderDeltaTrackKey = string.Empty;
        private double _storedLeaderDeltaSeconds;    // per-track default loaded from profile

        private bool _hasLiveLeaderDelta;
        private bool _isLeaderDeltaManual;

    private string _lapTimeSourceInfo = "Manual (user entry)";
    private bool _isLiveLapPaceAvailable;

    private bool _isEstimatedLapTimeManual;

    private DateTime _lastStrategyResetLogUtc = DateTime.MinValue;
    private DateTime _lastSnapshotResetLogUtc = DateTime.MinValue;
    private DateTime _lastLiveCapLogUtc = DateTime.MinValue;
    private bool? _lastLiveCapAvailableState;
    private string _lastLiveCapSource = string.Empty;
    private bool _isFuelPerLapManual;

    private bool _isApplyingPlanningSourceUpdates;
    private bool _suppressManualOverrideTracking;
    private const double LiveFuelPerLapDeadband = 0.02;
    private const double LiveLapTimeDeadbandSeconds = 0.05;


    private string _liveLapPaceInfo = "-";
    private double _liveAvgLapSeconds = 0;   // internal cache of live estimate
    private double _liveDriverExtraSecondsAfterZero = 0.0;
    private bool? _liveWeatherIsWet;
    private string _liveSurfaceSummary;
    private bool _isLiveSessionActive;
    private bool _isLiveSessionSnapshotExpanded;
    private PlanningMode _planningMode = PlanningMode.Live;
    private string _liveCarName = "—";
    private string _liveTrackName = "—";
    private string _activeLiveCarKey;
    private string _activeLiveTrackKey;
    private bool _isApplyingLiveSessionSelection;
    private string _pendingLiveCarKey;
    private string _pendingLiveTrackKey;
    private string _liveSurfaceModeDisplay = "Dry";
    private string _liveFuelTankSizeDisplay = "-";
    private string _dryLapTimeSummary = "-";
    private string _wetLapTimeSummary = "-";
    private string _dryPaceDeltaSummary = "-";
    private string _wetPaceDeltaSummary = "-";
    private string _dryFuelBurnSummary = "-";
    private string _wetFuelBurnSummary = "-";
    private string _lastPitDriveThroughDisplay = "-";
    private string _lastRefuelRateDisplay = "-";
    private string _liveBestLapDisplay = "-";
    private string _liveLeaderPaceInfo = "-";
    private string _racePaceVsLeaderSummary = "-";
    private double _liveFuelTankLiters;
    private double _liveDryFuelAvg;
    private double _liveDryFuelMin;
    private double _liveDryFuelMax;
    private int _liveDrySamples;
    private double _liveWetFuelAvg;
    private double _liveWetFuelMin;
    private double _liveWetFuelMax;
    private int _liveWetSamples;

    private double _profileDryFuelAvg;
    private double _profileDryFuelMin;
    private double _profileDryFuelMax;
    private int _profileDrySamples;
    private double _profileWetFuelAvg;
    private double _profileWetFuelMin;
    private double _profileWetFuelMax;
    private int _profileWetSamples;
    private double _conditionRefuelBaseSeconds = 0;
    private double _conditionRefuelSecondsPerLiter = 0;
    private double _conditionRefuelSecondsPerSquare = 0;
    private bool _isRefreshingConditionParameters = false;
    private string _lastTyreChangeDisplay = "-";

    // --- Planner state tracking ---
    private bool _isPlannerDirty = false;
    private bool _suppressPlannerDirtyUpdates = false;
    private bool _isBatchUpdatingPlannerInputs = false;
    private bool _pendingBatchStrategyRecalc = false;
                                             
    // --- NEW: Local properties for "what-if" parameters ---
    private double _contingencyValue = 1.5;
    private bool _isContingencyInLaps = true;
    private double _wetFactorPercent = 90.0;

    // --- NEW: Fields for PB Feature ---
    private double _loadedBestLapTimeSeconds;

    // --- Tracking last loaded profile state to avoid resetting unrelated fields on track changes ---
    private CarProfile _lastLoadedCarProfile;
    private string _lastLoadedTrackKey;

    // --- Public Properties for UI Binding ---
    public ObservableCollection<CarProfile> AvailableCarProfiles { get; set; } // CHANGED
    public ObservableCollection<string> AvailableTracks { get; set; } = new ObservableCollection<string>();
    public string DetectedMaxFuelDisplay { get; private set; }
    private string _fuelPerLapText = "";
    private bool _suppressFuelTextSync = false;
    public string LapTimeSourceInfo
    {
        get => _lapTimeSourceInfo;
        set
        {
            if (_lapTimeSourceInfo != value)
            {
                _lapTimeSourceInfo = value;
                OnPropertyChanged(nameof(LapTimeSourceInfo));
                OnPropertyChanged(nameof(LiveAverageLapTimeDisplay));
            }
        }
    }

    public bool IsPlannerDirty
    {
        get => _isPlannerDirty;
        private set
        {
            if (_isPlannerDirty != value)
            {
                _isPlannerDirty = value;
                OnPropertyChanged(nameof(IsPlannerDirty));
            }
        }
    }

    private void MarkPlannerDirty()
    {
        if (_suppressPlannerDirtyUpdates || _isApplyingPlanningSourceUpdates) return;
        IsPlannerDirty = true;
    }

    private void ResetPlannerDirty()
    {
        IsPlannerDirty = false;
    }

    private void RequestStrategyRecalc()
    {
        if (_isBatchUpdatingPlannerInputs)
        {
            _pendingBatchStrategyRecalc = true;
            return;
        }

        CalculateStrategy();
    }

    public bool IsEstimatedLapTimeManual
    {
        get => _isEstimatedLapTimeManual;
        set { if (_isEstimatedLapTimeManual != value) { _isEstimatedLapTimeManual = value; OnPropertyChanged(); } }
    }
    private string _fuelPerLapSourceInfo = "Manual";
    private enum FuelChoiceBasis { Average, Eco, Max }
    private FuelChoiceBasis _selectedFuelChoiceBasis = FuelChoiceBasis.Average;
    private bool _hasStoredLeaderDelta;
    public string FuelPerLapSourceInfo
    {
        get => _fuelPerLapSourceInfo;
        set
        {
            if (_fuelPerLapSourceInfo != value)
            {
                _fuelPerLapSourceInfo = value;
                OnPropertyChanged();
                RaiseFuelChoiceIndicators();
            }
        }
    }

    public bool IsProfileAverageFuelChoiceActive => SelectedPlanningSourceMode == PlanningSourceMode.Profile
        && _selectedFuelChoiceBasis == FuelChoiceBasis.Average;

    public bool IsProfileEcoFuelChoiceActive => SelectedPlanningSourceMode == PlanningSourceMode.Profile
        && _selectedFuelChoiceBasis == FuelChoiceBasis.Eco;

    public bool IsProfileMaxFuelChoiceActive => SelectedPlanningSourceMode == PlanningSourceMode.Profile
        && _selectedFuelChoiceBasis == FuelChoiceBasis.Max;

    public bool IsLiveAverageFuelChoiceActive => SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot
        && _selectedFuelChoiceBasis == FuelChoiceBasis.Average;

    public bool IsLiveSaveFuelChoiceActive => SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot
        && _selectedFuelChoiceBasis == FuelChoiceBasis.Eco;

    public bool IsLiveMaxFuelChoiceActive => SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot
        && _selectedFuelChoiceBasis == FuelChoiceBasis.Max;

    private void RaiseFuelChoiceIndicators()
    {
        OnPropertyChanged(nameof(IsProfileAverageFuelChoiceActive));
        OnPropertyChanged(nameof(IsProfileEcoFuelChoiceActive));
        OnPropertyChanged(nameof(IsProfileMaxFuelChoiceActive));
        OnPropertyChanged(nameof(IsLiveAverageFuelChoiceActive));
        OnPropertyChanged(nameof(IsLiveSaveFuelChoiceActive));
        OnPropertyChanged(nameof(IsLiveMaxFuelChoiceActive));
    }

    private void RaiseSourceWetFactorIndicators()
    {
        OnPropertyChanged(nameof(SourceWetFactorPercent));
        OnPropertyChanged(nameof(HasSourceWetFactor));
        OnPropertyChanged(nameof(SourceWetFactorDisplay));
        CommandManager.InvalidateRequerySuggested();
    }

    public bool IsFuelPerLapManual
    {
        get => _isFuelPerLapManual;
        set { if (_isFuelPerLapManual != value) { _isFuelPerLapManual = value; OnPropertyChanged(); } }
    }

    public bool IsLeaderDeltaManual
    {
        get => _isLeaderDeltaManual;
        set { if (_isLeaderDeltaManual != value) { _isLeaderDeltaManual = value; OnPropertyChanged(); } }
    }

    public bool IsLeaderDeltaEditable => SelectedPlanningMode == PlanningMode.Manual;

    public double LiveLeaderDeltaSeconds
    {
        get => _liveLeaderDeltaSeconds;
        set
        {
            if (Math.Abs(_liveLeaderDeltaSeconds - value) < 0.0001) return;
            _liveLeaderDeltaSeconds = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(LivePaceVersusLeaderDisplay));

            if (!IsLeaderDeltaManual || SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot)
            {
                UpdateEffectiveLeaderDelta();
            }
        }
    }

    private PlanningSourceMode _planningSourceMode = PlanningSourceMode.LiveSnapshot;

    /// <summary>
    /// Controls LIVE detected versus MANUAL planner input ownership. This mode is in-memory only.
    /// </summary>
    public PlanningMode SelectedPlanningMode
    {
        get => _planningMode;
        set
        {
            if (_planningMode == value) return;

            bool preserveManualPace = value == PlanningMode.Manual && IsLeaderDeltaManual;
            double preservedManualPace = _manualLeaderDeltaSeconds;
            string preservedManualPaceCar = _manualLeaderDeltaCarKey;
            string preservedManualPaceTrack = _manualLeaderDeltaTrackKey;

            _planningMode = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsPlanningModeLive));
            OnPropertyChanged(nameof(IsPlanningModeManual));
            OnPropertyChanged(nameof(ShowPlannerIdentitySelectors));
            OnPropertyChanged(nameof(ShowLivePlanningLayout));
            OnPropertyChanged(nameof(ShowManualPlanningLayout));
            OnPropertyChanged(nameof(ShowRacePresetControls));
            OnPropertyChanged(nameof(ShowRacePresetSetupControls));
            OnPropertyChanged(nameof(ShowManualPresetRaceLength));
            OnPropertyChanged(nameof(SelectedPresetRaceLengthDisplay));
            OnPropertyChanged(nameof(IsMaxFuelControlEnabled));
            OnPropertyChanged(nameof(MaxFuelOverrideMaximum));
            OnPropertyChanged(nameof(LiveRaceDefinitionStatus));
            OnPropertyChanged(nameof(LiveTankCapacityStatus));
            RaiseRaceBasisStateChanged(includeOwner: false);

            if (value == PlanningMode.Manual)
            {
                if (SelectedRaceBasisMode == RaceBasisMode.LiveDetect)
                {
                    SetRaceBasisMode(_appliedPreset != null ? RaceBasisMode.Preset : RaceBasisMode.TimeLimited, markUserTouched: false);
                }

                // MANUAL owns an explicit deterministic condition. Do not carry an
                // automatically detected condition across the mode boundary.
                _isTrackConditionManualOverride = true;
                if (SelectedTrackCondition != TrackCondition.Dry)
                {
                    SelectedTrackCondition = TrackCondition.Dry;
                }
                else
                {
                    OnPropertyChanged(nameof(IsTrackConditionManualDry));
                    OnPropertyChanged(nameof(IsTrackConditionManualWet));
                }
                UpdateTrackConditionModeLabel();
                SelectedPlanningSourceMode = PlanningSourceMode.Profile;
                // LIVE may have loaded the selected profile without initializing the
                // MANUAL tank input. Seed an unavailable value from the selected car's
                // actual base tank, while preserving any existing manual or preset value.
                if (!(MaxFuelOverride > 0.0)
                    && TryGetSelectedProfileBaseTankLitres(out double profileTankLitres))
                {
                    MaxFuelOverride = profileTankLitres;
                }
                LoadProfileData();

                // Profile reload and identity synchronization can refresh the track's
                // stored pace. Keep a user-entered MANUAL pace across a mode round trip.
                if (preserveManualPace)
                {
                    _manualLeaderDeltaSeconds = preservedManualPace;
                    _manualLeaderDeltaCarKey = preservedManualPaceCar;
                    _manualLeaderDeltaTrackKey = preservedManualPaceTrack;
                    IsLeaderDeltaManual = true;
                    UpdateEffectiveLeaderDelta();
                }
            }
            else
            {
                SelectedPlanningSourceMode = PlanningSourceMode.LiveSnapshot;
                _isTrackConditionManualOverride = false;
                MaybeAutoApplyTrackConditionFromTelemetry(_liveWeatherIsWet);
                OnPropertyChanged(nameof(IsTrackConditionAuto));
                OnPropertyChanged(nameof(IsTrackConditionManualDry));
                OnPropertyChanged(nameof(IsTrackConditionManualWet));
            }

            if (value == PlanningMode.Live && IsLiveSessionActive)
            {
                ApplyLiveSession(LiveCarName, LiveTrackName);
            }

            RequestStrategyRecalc();
        }
    }

    public bool IsPlanningModeLive
    {
        get => SelectedPlanningMode == PlanningMode.Live;
        set { if (value) SelectedPlanningMode = PlanningMode.Live; }
    }

    public bool IsPlanningModeManual
    {
        get => SelectedPlanningMode == PlanningMode.Manual;
        set { if (value) SelectedPlanningMode = PlanningMode.Manual; }
    }

    public bool ShowPlannerIdentitySelectors => IsPlanningModeManual;
    public bool ShowLivePlanningLayout => IsPlanningModeLive;
    public bool ShowManualPlanningLayout => IsPlanningModeManual;

    public PlanningSourceMode SelectedPlanningSourceMode
    {
        get => _planningSourceMode;
        set
        {
            value = SelectedPlanningMode == PlanningMode.Live
                ? PlanningSourceMode.LiveSnapshot
                : PlanningSourceMode.Profile;
            if (_planningSourceMode == value) return;

            var previousMode = _planningSourceMode;
            _planningSourceMode = value;

            OnPropertyChanged();
            OnPropertyChanged(nameof(IsPlanningSourceProfile));
            OnPropertyChanged(nameof(IsPlanningSourceLiveSnapshot));
            OnPropertyChanged(nameof(ShowPlannerIdentitySelectors));
            OnPropertyChanged(nameof(IsLeaderDeltaEditable));
            OnPropertyChanged(nameof(ShowLiveLapHelper));
            OnPropertyChanged(nameof(ShowProfileLapHelper));
            OnPropertyChanged(nameof(MaxFuelOverrideMaximum));
            OnPropertyChanged(nameof(MaxFuelOverridePercentDisplay));
            OnPropertyChanged(nameof(MaxFuelOverrideDisplayValue));
            RaiseFuelChoiceIndicators();
            UpdateLiveFuelChoiceDisplays();
            RaiseSourceWetFactorIndicators();
            CommandManager.InvalidateRequerySuggested();

            // When the user changes the global planning source,
            // drop any manual overrides so the new source fully takes over.
            IsEstimatedLapTimeManual = false;
            IsFuelPerLapManual = false;
            // Keep MANUAL pace storage while mode-owned source selection changes.

            // Auto-expand/collapse the Live Session telemetry panel based on planning source.
            if (value == PlanningSourceMode.LiveSnapshot)
            {
                IsLiveSessionSnapshotExpanded = true;
            }
            else if (value == PlanningSourceMode.Profile)
            {
                IsLiveSessionSnapshotExpanded = false;
            }

            ApplyPlanningSourceToAutoFields(applyLapTime: true, applyFuel: true);

            if (value == PlanningSourceMode.Profile)
            {
                ClampMaxFuelOverrideToProfileBaseTank();
                UpdateProfileAverageDisplaysForCondition();
                if (previousMode != PlanningSourceMode.Profile && SelectedPreset != null)
                {
                    // Refresh preset-derived setup values (contingency/tyre/max-fuel etc.) without
                    // stealing race-basis ownership from the user's current owner mode.
                    ApplySelectedPreset(activatePresetOwner: false);
                }
            }

            RequestStrategyRecalc();
        }
    }

    public bool IsPlanningSourceProfile
    {
        get => SelectedPlanningSourceMode == PlanningSourceMode.Profile;
        set { if (value) SelectedPlanningSourceMode = PlanningSourceMode.Profile; }
    }

    public bool IsPlanningSourceLiveSnapshot
    {
        get => SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot;
        set { if (value) SelectedPlanningSourceMode = PlanningSourceMode.LiveSnapshot; }
    }

    public bool ShowLiveLapHelper => IsPlanningSourceProfile && IsLiveLapPaceAvailable;

    public bool ShowProfileLapHelper => IsPlanningSourceLiveSnapshot && !string.IsNullOrWhiteSpace(ProfileAvgLapTimeDisplay) && ProfileAvgLapTimeDisplay != "-";

    public bool IsLiveLapPaceAvailable
    {
        get => _isLiveLapPaceAvailable;
        private set
        {
            if (_isLiveLapPaceAvailable != value)
            {
                _isLiveLapPaceAvailable = value;
                OnPropertyChanged(nameof(IsLiveLapPaceAvailable));
                OnPropertyChanged(nameof(ShowLiveLapHelper));
                OnPropertyChanged(nameof(LiveAverageLapTimeDisplay));
            }
        }
    }

    public string LiveLapPaceInfo
    {
        get => _liveLapPaceInfo;
        set
        {
            if (_liveLapPaceInfo != value)
            {
                _liveLapPaceInfo = value;
                OnPropertyChanged(nameof(LiveLapPaceInfo));
            }
        }
    }

    public double LiveDriverExtraSecondsAfterZero
    {
        get => _liveDriverExtraSecondsAfterZero;
        private set
        {
            double clamped = Math.Max(0.0, value);
            if (Math.Abs(_liveDriverExtraSecondsAfterZero - clamped) > 0.001)
            {
                _liveDriverExtraSecondsAfterZero = clamped;
                OnPropertyChanged();
            }
        }
    }

        public int LiveFuelConfidence { get; private set; }
    public int LivePaceConfidence { get; private set; }
    public int LiveOverallConfidence { get; private set; }
    public string LiveConfidenceSummary { get; private set; } = "n/a";
    public bool IsLiveSessionActive
    {
        get => _isLiveSessionActive;
        private set
        {
            if (_isLiveSessionActive != value)
            {
                _isLiveSessionActive = value;
                SimHub.Logging.Current.Info(
                    $"[LalaPlugin:Strategy] Live Snapshot availability changed: active={value} car={LiveCarName} track={LiveTrackName} source={SelectedPlanningSourceMode}.");
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSelectLiveSnapshot));
                UpdateSurfaceModeLabel();
                UpdateLiveFuelChoiceDisplays();
                OnPropertyChanged(nameof(LiveRaceDefinitionStatus));
                OnPropertyChanged(nameof(LiveTankCapacityStatus));
                RaiseRaceBasisStateChanged(includeOwner: false);
                RequestStrategyRecalc();
            }
        }
    }

    public bool CanSelectLiveSnapshot => IsLiveSessionActive;
    public bool IsLiveSessionSnapshotExpanded
    {
        get => _isLiveSessionSnapshotExpanded;
        set
        {
            if (_isLiveSessionSnapshotExpanded == value) return;
            _isLiveSessionSnapshotExpanded = value;
            OnPropertyChanged();
        }
    }
    public string LiveCarName
    {
        get => _liveCarName;
        private set { if (_liveCarName != value) { _liveCarName = value; OnPropertyChanged(); } }
    }
    public string LiveTrackName
    {
        get => _liveTrackName;
        private set { if (_liveTrackName != value) { _liveTrackName = value; OnPropertyChanged(); } }
    }
    public string LiveSurfaceModeDisplay
    {
        get => _liveSurfaceModeDisplay;
        private set { if (_liveSurfaceModeDisplay != value) { _liveSurfaceModeDisplay = value; OnPropertyChanged(); } }
    }
    public string LiveFuelTankSizeDisplay
    {
        get => _liveFuelTankSizeDisplay;
        private set { _liveFuelTankSizeDisplay = value; OnPropertyChanged(); }
    }
    public bool IsLiveTankDisplayUnavailable => string.IsNullOrWhiteSpace(_liveFuelTankSizeDisplay) || _liveFuelTankSizeDisplay == "—";
    public string LiveBestLapDisplay
    {
        get => _liveBestLapDisplay;
        private set { if (_liveBestLapDisplay != value) { _liveBestLapDisplay = value; OnPropertyChanged(); } }
    }
    public string LiveLeaderPaceInfo
    {
        get => _liveLeaderPaceInfo;
        private set { if (_liveLeaderPaceInfo != value) { _liveLeaderPaceInfo = value; OnPropertyChanged(); } }
    }

    public double LiveLeaderAvgPaceSeconds => _plugin?.LiveLeaderAvgPaceSeconds ?? 0.0;

    public void RefreshConditionRefuelParameters(double baseSeconds, double secondsPerLiter, double secondsPerSquare)
    {
        // Prevent UI-triggered loops if bindings update while we set the backing fields
        if (_isRefreshingConditionParameters) return;

        _isRefreshingConditionParameters = true;
        ConditionRefuelBaseSeconds = Math.Max(0, baseSeconds);
        ConditionRefuelSecondsPerLiter = Math.Max(0, secondsPerLiter);
        ConditionRefuelSecondsPerSquare = Math.Max(0, secondsPerSquare);
        _isRefreshingConditionParameters = false;
    }
    public string DryLapTimeSummary
    {
        get => _dryLapTimeSummary;
        private set { if (_dryLapTimeSummary != value) { _dryLapTimeSummary = value; OnPropertyChanged(); } }
    }
    public string WetLapTimeSummary
    {
        get => _wetLapTimeSummary;
        private set { if (_wetLapTimeSummary != value) { _wetLapTimeSummary = value; OnPropertyChanged(); } }
    }
    public string DryPaceDeltaSummary
    {
        get => _dryPaceDeltaSummary;
        private set { if (_dryPaceDeltaSummary != value) { _dryPaceDeltaSummary = value; OnPropertyChanged(); } }
    }
    public string WetPaceDeltaSummary
    {
        get => _wetPaceDeltaSummary;
        private set { if (_wetPaceDeltaSummary != value) { _wetPaceDeltaSummary = value; OnPropertyChanged(); } }
    }
    public string DryFuelBurnSummary
    {
        get => _dryFuelBurnSummary;
        private set { if (_dryFuelBurnSummary != value) { _dryFuelBurnSummary = value; OnPropertyChanged(); } }
    }
    public string WetFuelBurnSummary
    {
        get => _wetFuelBurnSummary;
        private set { if (_wetFuelBurnSummary != value) { _wetFuelBurnSummary = value; OnPropertyChanged(); } }
    }
    public string RacePaceVsLeaderSummary
    {
        get => _racePaceVsLeaderSummary;
        private set { if (_racePaceVsLeaderSummary != value) { _racePaceVsLeaderSummary = value; OnPropertyChanged(); } }
    }
    public string LastPitDriveThroughDisplay
    {
        get => _lastPitDriveThroughDisplay;
        private set { if (_lastPitDriveThroughDisplay != value) { _lastPitDriveThroughDisplay = value; OnPropertyChanged(); } }
    }
    public string LastRefuelRateDisplay
    {
        get => _lastRefuelRateDisplay;
        private set { if (_lastRefuelRateDisplay != value) { _lastRefuelRateDisplay = value; OnPropertyChanged(); } }
    }
    public string LastTyreChangeDisplay
    {
        get => _lastTyreChangeDisplay;
        private set { if (_lastTyreChangeDisplay != value) { _lastTyreChangeDisplay = value; OnPropertyChanged(); } }
    }
    public double ConditionRefuelBaseSeconds
    {
        get => _conditionRefuelBaseSeconds;
        private set { if (Math.Abs(_conditionRefuelBaseSeconds - value) > 1e-9) { _conditionRefuelBaseSeconds = value; OnPropertyChanged(); } }
    }
    public double ConditionRefuelSecondsPerLiter
    {
        get => _conditionRefuelSecondsPerLiter;
        private set { if (Math.Abs(_conditionRefuelSecondsPerLiter - value) > 1e-9) { _conditionRefuelSecondsPerLiter = value; OnPropertyChanged(); } }
    }
    public double ConditionRefuelSecondsPerSquare
    {
        get => _conditionRefuelSecondsPerSquare;
        private set { if (Math.Abs(_conditionRefuelSecondsPerSquare - value) > 1e-9) { _conditionRefuelSecondsPerSquare = value; OnPropertyChanged(); } }
    }

    public string ProfileAvgLapTimeDisplay { get; private set; }
    public string ProfileAvgFuelDisplay { get; private set; }

    public string ProfileFuelSaveDisplay { get; private set; } = "-";
    public string ProfileFuelMaxDisplay { get; private set; } = "-";

    public string ProfileAvgDryLapTimeDisplay { get; private set; }
    public string ProfileAvgDryFuelDisplay { get; private set; }
    public string LiveFuelPerLapDisplay { get; private set; } = "-";
    public string LiveFuelSaveDisplay { get; private set; } = "-";
    public string LiveFuelMaxDisplay { get; private set; } = "-";

    public ObservableCollection<TrackStats> AvailableTrackStats { get; set; } = new ObservableCollection<TrackStats>();

    // --- Properties for PB Feature ---

    private string _historicalBestLapDisplay;
    public string HistoricalBestLapDisplay
    {
        get => _historicalBestLapDisplay;
        private set { if (_historicalBestLapDisplay != value) { _historicalBestLapDisplay = value; OnPropertyChanged(); } }
    }
    public bool IsPersonalBestAvailable { get; private set; }
    private string _livePaceDeltaInfo;
    public string LivePaceDeltaInfo
    {
        get => _livePaceDeltaInfo;
        private set { if (_livePaceDeltaInfo != value) { _livePaceDeltaInfo = value; OnPropertyChanged(); } }
    }

    // ---- Profile/live availability flags for buttons ----
    private bool _hasProfileFuelPerLap;
    public bool HasProfileFuelPerLap
    {
        get => _hasProfileFuelPerLap;
        private set
        {
            if (_hasProfileFuelPerLap != value)
            {
                _hasProfileFuelPerLap = value;
                OnPropertyChanged();
            }
        }
    }
    public bool IsProfileFuelSaveAvailable { get; private set; }
    public bool IsProfileFuelMaxAvailable { get; private set; }
    public bool HasProfilePitLaneLoss { get; private set; }

    // Live availability (fuel per lap comes from LalaLaunch)
    public double LiveFuelPerLap { get; private set; }
    public bool IsLiveFuelPerLapAvailable => ResolveFuelChoice(FuelChoiceBasis.Average).value.HasValue;
    public bool IsLiveFuelSaveAvailable { get; private set; }


    private double _liveMaxFuel;
    public bool IsMaxFuelOverrideTooHigh => MaxFuelOverride > _liveMaxFuel && _liveMaxFuel > 0;
    public string MaxFuelPerLapDisplay { get; private set; } = "-";
    public bool IsMaxFuelAvailable => ResolveFuelChoice(FuelChoiceBasis.Max).value.HasValue;
    public double MaxFuelOverrideMaximum => TryGetSelectedProfileBaseTankLitres(out double baseTank)
        ? baseTank
        : 500.0;
    public string MaxFuelOverridePercentDisplay => BuildMaxFuelOverridePercentDisplay();

        public double RefuelRateLps => _refuelRate;

        // Update profile if the incoming rate differs (> tiny epsilon), then recalc.
        public void SetRefuelRateLps(double rateLps)
        {
            if (rateLps <= 0) return;

            if (Math.Abs(_refuelRate - rateLps) > 1e-6)
            {
                _refuelRate = rateLps;
                _plugin?.SaveRefuelRateToActiveProfile(rateLps); // call into LalaLaunch
                RaiseRefuelRateChanged();
                RequestStrategyRecalc();
            }
        }

        private void RaiseRefuelRateChanged()
        {
            OnPropertyChanged(nameof(RefuelRateLps));
            OnPropertyChanged(nameof(EffectiveRefuelRateLps));
            OnPropertyChanged(nameof(TimingParameters));
        }

        private void ApplyRefuelRateFromProfile(double rateLps)
        {
            if (Math.Abs(_refuelRate - rateLps) > 1e-6)
            {
                _refuelRate = rateLps;
                RaiseRefuelRateChanged();
            }
            else
            {
                // Notify dependents even if the stored value matches the incoming one to refresh defaults/fallbacks.
                OnPropertyChanged(nameof(EffectiveRefuelRateLps));
                OnPropertyChanged(nameof(TimingParameters));
            }
        }

    // Presets — list exposed to UI
    private ObservableCollection<RacePreset> _availablePresets = new ObservableCollection<RacePreset>();
    public ObservableCollection<RacePreset> AvailablePresets
    {
        get { return _availablePresets; }
    }

    // Currently selected (in ComboBox). May be null at runtime.
    private RacePreset _selectedPreset;
    public RacePreset SelectedPreset
    {
        get { return _selectedPreset; }
        set
        {
            if (!object.ReferenceEquals(_selectedPreset, value))
            {
                _selectedPreset = value;
                OnPropertyChanged(nameof(SelectedPreset));
                OnPropertyChanged(nameof(HasSelectedPreset));

                // Auto-apply on selection change (removes need for an Apply button)
                if (value == null)
                {
                    // A cleared selection must also remove the applied fallback;
                    // otherwise the previous preset can silently remain effective.
                    _appliedPreset = null;
                    OnPropertyChanged(nameof(PresetBadge));
                    OnPropertyChanged(nameof(IsPresetModifiedFlag));
                    RaiseRaceBasisStateChanged(includeOwner: false);
                    RequestStrategyRecalc();
                }
                else
                {
                    ApplySelectedPreset(activatePresetOwner: IsPlanningModeManual || ShouldActivatePresetOwnerForPresetApply());
                }
            }
        }
    }


    // Has selection (for button enable)
    public bool HasSelectedPreset
    {
        get { return _selectedPreset != null; }
    }

    public RacePreset AppliedPreset => _appliedPreset;

    // Last applied preset (for badge + modified flag)
    private RacePreset _appliedPreset;
    private const double ManualRaceLapsDefault = 20.0;
    private const double ManualRaceMinutesDefault = 40.0;

    // Badge text shown under the selector
    public string PresetBadge
    {
        get
        {
            if (_appliedPreset == null) return "Preset: (none)";
            return IsPresetModified() ? "Preset: " + _appliedPreset.Name + " (modified)"
                                      : "Preset: " + _appliedPreset.Name;
        }
    }
    public bool IsPresetModifiedFlag
    {
        get { return IsPresetModified(); }
    }

    public bool ShowRacePresetControls => IsPlanningModeLive || IsRaceBasisPreset;
    public bool ShowRacePresetSetupControls => IsPlanningModeLive || IsRaceBasisPreset;
    public bool ShowManualPresetRaceLength => IsPlanningModeManual && IsRaceBasisPreset;
    public string SelectedPresetRaceLengthDisplay
    {
        get
        {
            if (!TryGetPresetRaceBasis(out bool timed, out double length)) return "Preset race length unavailable";
            return timed ? $"Preset race length: {length:0} min" : $"Preset race length: {length:0} laps";
        }
    }

    // Pit-lane live detection not implemented yet; hide the button for now
    public bool IsLivePitLaneLossAvailable => false;

    // ---- Commands for the buttons ----
    //public ICommand ResetFuelPerLapToProfileCommand { get; }
    public ICommand UseLiveFuelPerLapCommand { get; }
    public ICommand UseLiveFuelSaveCommand { get; }
    public ICommand ResetPitLaneLossToProfileCommand { get; }
    public ICommand UseLivePitLaneLossCommand { get; }
    // ---- Commands for the lap-time row ----
    public ICommand UseLiveLapPaceCommand { get; }
    public ICommand LoadProfileLapTimeCommand { get; }
    public ICommand SavePlannerDataToProfileCommand { get; }
    public ICommand UseProfileFuelPerLapCommand { get; }
        public ICommand UseProfileFuelSaveCommand { get; }
        public ICommand UseProfileFuelMaxCommand { get; }
        public ICommand UseMaxFuelPerLapCommand { get; }
        public ICommand RefreshLiveSnapshotCommand { get; }
        public ICommand RefreshPlannerViewCommand { get; }
        public ICommand ResetEstimatedLapTimeToSourceCommand { get; }
        public ICommand ResetFuelPerLapToSourceCommand { get; }
        public ICommand ApplyPresetCommand { get; private set; }
        public ICommand ClearPresetCommand { get; private set; }
        public ICommand ApplySourceWetFactorCommand { get; }

    private bool ShouldActivatePresetOwnerForPresetApply(bool explicitOwnerActivation = false)
    {
        return explicitOwnerActivation || (IsPlanningModeManual && IsRaceBasisPreset);
    }

    private void ApplyPresetValues(RacePreset preset, bool activatePresetOwner)
    {
        if (preset == null) return;

        var p = preset;
        _isBatchUpdatingPlannerInputs = true;
        _pendingBatchStrategyRecalc = false;
        try
        {

        // Race type + duration are only applied for explicit user intent paths
        // (preset select / preset reapply) that activate Preset ownership.
        if (activatePresetOwner && IsPlanningModeManual)
        {
            bool previousRaceBasisPlannerTouchSuppression = _suppressRaceBasisPlannerTouch;
            _suppressRaceBasisPlannerTouch = true;
            try
            {
                if (p.Type == RacePresetType.TimeLimited && p.RaceMinutes.HasValue) RaceMinutes = p.RaceMinutes.Value;
                if (p.Type == RacePresetType.LapLimited && p.RaceLaps.HasValue) RaceLaps = p.RaceLaps.Value;
            }
            finally
            {
                _suppressRaceBasisPlannerTouch = previousRaceBasisPlannerTouchSuppression;
            }
        }

        SelectedPreRaceMode = NormalizePitStrategyValue(p.PreRaceMode);
        SelectedPitServiceRegulation = p.PitServiceRegulation;

        // Preset tyre intent only: no preset ownership of tyre timing seconds.
        StrategyTyresExpected = p.ResolvedTyreStopExpected;

        // Max fuel override: only when specified
        if (IsPlanningModeManual)
        {
            var presetMaxFuel = GetPresetMaxFuelOverrideLitres(p);
            if (presetMaxFuel.HasValue)
            {
                MaxFuelOverride = presetMaxFuel.Value;
            }
        }

        // Contingency
        IsContingencyInLaps = p.ContingencyInLaps;
        IsContingencyLitres = !p.ContingencyInLaps;
        ContingencyValue = p.ContingencyValue;

        _appliedPreset = p;
        if (activatePresetOwner && IsPlanningModeManual)
        {
            SetRaceBasisMode(RaceBasisMode.Preset, markUserTouched: true);
        }
        RaiseRaceBasisStateChanged(includeOwner: false);

        if (IsPlanningModeManual)
        {
            ClampMaxFuelOverrideToProfileBaseTank();
        }

        }
        finally
        {
            _isBatchUpdatingPlannerInputs = false;
            if (_pendingBatchStrategyRecalc)
            {
                _pendingBatchStrategyRecalc = false;
            }
            CalculateStrategy();
        }
    }

    private void ApplySelectedPreset(bool activatePresetOwner)
    {
        ApplyPresetValues(_selectedPreset, activatePresetOwner);
    }

    public void ReapplySelectedPreset()
    {
        if (_selectedPreset != null)
        {
            ApplyPresetValues(_selectedPreset, activatePresetOwner: ShouldActivatePresetOwnerForPresetApply());
        }
    }

    private void ClearAppliedPreset()
    {
        _appliedPreset = null;
        RaiseRaceBasisStateChanged(includeOwner: false);
        RequestStrategyRecalc();
    }

    private bool IsPresetModified()
    {
        if (_appliedPreset == null) return false;

        bool comparePresetRaceBasis = IsPlanningModeManual && IsRaceBasisPreset;
        bool effectiveTimeLimited = false;
        double effectiveLength = 0.0;
        bool hasEffectiveBasis = !comparePresetRaceBasis
            || TryGetEffectiveRaceBasis(out effectiveTimeLimited, out effectiveLength);
        bool typeDiff = comparePresetRaceBasis && (!hasEffectiveBasis ||
            (_appliedPreset.Type == RacePresetType.TimeLimited && !effectiveTimeLimited) ||
            (_appliedPreset.Type == RacePresetType.LapLimited && effectiveTimeLimited));

        double appliedLength = _appliedPreset.Type == RacePresetType.TimeLimited
            ? (_appliedPreset.RaceMinutes ?? 0.0)
            : (_appliedPreset.RaceLaps ?? 0.0);
        bool durDiff = comparePresetRaceBasis && (!hasEffectiveBasis || Math.Abs(appliedLength - effectiveLength) > 0.05);

        bool regulationDiff = PitServiceTimeModel.NormalizeRegulation(_appliedPreset.PitServiceRegulation) != SelectedPitServiceRegulation;
        bool tyreIntentDiff = _appliedPreset.ResolvedTyreStopExpected != StrategyTyresExpected;

        var appliedMaxFuel = IsPlanningModeManual
            ? GetPresetMaxFuelOverrideLitres(_appliedPreset)
            : null;

        bool fuelDiff = appliedMaxFuel.HasValue &&
                        Math.Abs(appliedMaxFuel.Value - MaxFuelOverride) > 0.05;

        bool contDiff =
            (_appliedPreset.ContingencyInLaps != IsContingencyInLaps) ||
            Math.Abs(_appliedPreset.ContingencyValue - ContingencyValue) > 0.05;

        return typeDiff || durDiff || regulationDiff || tyreIntentDiff || fuelDiff || contDiff;
    }

    private void RaisePresetStateChanged()
    {
        OnPropertyChanged(nameof(AppliedPreset));
        OnPropertyChanged(nameof(PresetBadge));
        OnPropertyChanged(nameof(IsPresetModifiedFlag));
    }

    private void RaiseRaceBasisStateChanged(bool includeOwner = true)
    {
        if (includeOwner)
        {
            OnPropertyChanged(nameof(SelectedRaceBasisMode));
            OnPropertyChanged(nameof(SelectedRaceType));
            OnPropertyChanged(nameof(IsRaceBasisPreset));
            OnPropertyChanged(nameof(IsRaceBasisLapLimited));
            OnPropertyChanged(nameof(IsRaceBasisTimeLimited));
            OnPropertyChanged(nameof(IsRaceBasisLiveDetect));
            OnPropertyChanged(nameof(IsLiveDetectRace));
            OnPropertyChanged(nameof(IsLapLimitedRace));
            OnPropertyChanged(nameof(IsTimeLimitedRace));
            OnPropertyChanged(nameof(IsRaceLengthEditable));
            OnPropertyChanged(nameof(ShowRacePresetControls));
            OnPropertyChanged(nameof(ShowRacePresetSetupControls));
        }

        OnPropertyChanged(nameof(ShowEffectiveLapLimitedRace));
        OnPropertyChanged(nameof(ShowEffectiveTimeLimitedRace));
        OnPropertyChanged(nameof(ShowManualPresetRaceLength));
        OnPropertyChanged(nameof(SelectedPresetRaceLengthDisplay));
        OnPropertyChanged(nameof(EffectiveRaceBasisValid));
        OnPropertyChanged(nameof(IsEffectiveTimeLimitedRace));
        OnPropertyChanged(nameof(IsEffectiveLapLimitedRace));
        OnPropertyChanged(nameof(EffectiveRaceLength));
        OnPropertyChanged(nameof(EffectiveRaceLaps));
        OnPropertyChanged(nameof(EffectiveRaceMinutes));
        OnPropertyChanged(nameof(EffectiveRaceLapsMinimum));
        OnPropertyChanged(nameof(EffectiveRaceLapsMaximum));
        OnPropertyChanged(nameof(EffectiveRaceMinutesMinimum));
        OnPropertyChanged(nameof(EffectiveRaceMinutesMaximum));
        OnPropertyChanged(nameof(MaxFuelOverrideDisplayValue));
        OnPropertyChanged(nameof(MaxFuelOverrideMaximum));
        OnPropertyChanged(nameof(IsMaxFuelControlEnabled));
        OnPropertyChanged(nameof(LiveRaceDefinitionStatus));
        OnPropertyChanged(nameof(LiveTankCapacityStatus));
        OnPropertyChanged(nameof(LivePresetOverrideStatus));
        OnPropertyChanged(nameof(IsLiveRaceDefinitionOverridingPreset));
        OnPropertyChanged(nameof(IsLiveTankOverridingPreset));
        RaisePresetStateChanged();
    }

    public string FuelPerLapText
    {
        get => _fuelPerLapText;
        set
        {
            if (_fuelPerLapText == value) return;
            _fuelPerLapText = value ?? "";
            OnPropertyChanged(nameof(FuelPerLapText));

            if (!_isApplyingPlanningSourceUpdates && !_suppressManualOverrideTracking)
            {
                IsFuelPerLapManual = true;
                FuelPerLapSourceInfo = "Manual";
            }

            MarkPlannerDirty();

            // Accept partial inputs like "2.", ".8", "2," while typing.
            var s = _fuelPerLapText.Replace(',', '.').Trim();

            // Empty or just a dot/comma -> don't update the numeric value yet.
            if (string.IsNullOrEmpty(s) || s == ".")
                return;

            // Only update the real numeric when parsable and > 0
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && v > 0)
            {
                _suppressFuelTextSync = true;   // prevent feedback loop
                FuelPerLap = v;                 // your existing double property
                _suppressFuelTextSync = false;
            }
            // If not parsable, do nothing; user can keep typing until it becomes valid.
        }
    }

    public CarProfile SelectedCarProfile // CHANGED to CarProfile object
    {
        get => _selectedCarProfile;
        set
        {
            if (_selectedCarProfile != value)
            {
                if (_selectedCarProfile != null)
                {
                    _selectedCarProfile.PropertyChanged -= OnSelectedCarProfilePropertyChanged;
                }

                _selectedCarProfile = value;
                if (_selectedCarProfile != null)
                {
                    _selectedCarProfile.PropertyChanged += OnSelectedCarProfilePropertyChanged;
                }
                ResetTrackConditionOverrideForSessionChange();
                OnPropertyChanged();

                // Rebuild lists
                AvailableTracks.Clear();        // legacy string list – safe to keep for now
                AvailableTrackStats.Clear();    // object list for ComboBox

                // Preserve the user's current track selection when possible
                // so a car swap keeps the planner focused on the same circuit.
                var preferredTrack = _selectedCarProfile?.ResolveTrackByNameOrKey(_selectedTrack);

                if (_selectedCarProfile?.TrackStats != null)
                {
                    foreach (var t in _selectedCarProfile.TrackStats.Values
                                 .OrderBy(t => t.DisplayName ?? t.Key ?? string.Empty, StringComparer.OrdinalIgnoreCase))
                    {
                        AvailableTracks.Add(t.DisplayName);   // legacy
                        AvailableTrackStats.Add(t);           // object list
                    }
                }
                OnPropertyChanged(nameof(AvailableTracks));
                OnPropertyChanged(nameof(AvailableTrackStats));

                // Select the preferred track if it exists on the new profile; otherwise fall back to first
                if (preferredTrack == null)
                {
                    preferredTrack = AvailableTrackStats.FirstOrDefault();
                }

                // Temporarily suppress reloads while syncing the selected track; we'll trigger
                // one explicit LoadProfileData after the selection is settled.
                _suppressProfileDataReload = true;
                if (!ReferenceEquals(SelectedTrackStats, preferredTrack))
                {
                    SelectedTrackStats = preferredTrack;
                }
                else
                {
                    // Keep the legacy string SelectedTrack in sync even when the object didn't change
                    _suppressSelectedTrackSync = true;
                    SelectedTrack = preferredTrack?.DisplayName ?? string.Empty;
                    _suppressSelectedTrackSync = false;
                }
                _suppressProfileDataReload = false;

                LoadProfileData();
            }
        }
    }

    private void OnSelectedCarProfilePropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CarProfile.BaseTankLitres))
        {
            OnPropertyChanged(nameof(MaxFuelOverrideMaximum));
            ClampMaxFuelOverrideToProfileBaseTank();
            OnPropertyChanged(nameof(MaxFuelOverridePercentDisplay));
        }

        if (e.PropertyName == nameof(CarProfile.NecRefuelRatePercent))
        {
            RequestStrategyRecalc();
        }
    }

    // Cache of the resolved TrackStats for the current SelectedCarProfile + SelectedTrack
    private TrackStats _selectedTrackStats;
    private bool _suppressSelectedTrackSync;
    private bool _suppressProfileDataReload;

    public TrackStats SelectedTrackStats
    {
        get => _selectedTrackStats;
        set
        {
            if (!ReferenceEquals(_selectedTrackStats, value))
            {
                _selectedTrackStats = value;
                ResetTrackConditionOverrideForSessionChange();
                OnPropertyChanged(nameof(SelectedTrackStats));

                // Keep the legacy string SelectedTrack in sync (avoids touching other code)
                _suppressSelectedTrackSync = true;
                SelectedTrack = value?.DisplayName ?? "";
                _suppressSelectedTrackSync = false;

                // One authoritative reload when selection changes
                if (!_suppressProfileDataReload)
                {
                    LoadProfileData();
                }
            }
        }
    }

    // Resolve the SelectedTrack string to the actual TrackStats object (try key first, then display name)
    private TrackStats ResolveSelectedTrackStats()
    {
        return _selectedCarProfile?.ResolveTrackByNameOrKey(_selectedTrack);
    }

    public string SelectedTrack
    {
        get => _selectedTrack;
        set
        {
            if (_selectedTrack != value)
            {
                _selectedTrack = value;
                OnPropertyChanged();
                if (!_suppressSelectedTrackSync)
                {
                    LoadProfileData();
                }
            }
        }
    }

    public RaceBasisMode SelectedRaceBasisMode
    {
        get => _raceBasisMode;
        set => SetRaceBasisMode(value, markUserTouched: true);
    }

    private void SetRaceBasisMode(RaceBasisMode value, bool markUserTouched)
    {
        if (markUserTouched)
        {
            _raceBasisPlannerTouchedByUser = true;
        }

        if (_raceBasisMode == value) return;

        _raceBasisMode = value;
        if (_raceBasisMode == RaceBasisMode.LapLimited) _raceType = RaceType.LapLimited;
        else if (_raceBasisMode == RaceBasisMode.TimeLimited) _raceType = RaceType.TimeLimited;
        else if (_raceBasisMode == RaceBasisMode.LiveDetect) _raceType = RaceType.LiveDetect;

        RaiseRaceBasisStateChanged(includeOwner: true);
        RequestStrategyRecalc();
    }

    public bool IsRaceBasisPreset { get => SelectedRaceBasisMode == RaceBasisMode.Preset; set { if (value) SelectedRaceBasisMode = RaceBasisMode.Preset; } }
    public bool IsRaceBasisLapLimited { get => SelectedRaceBasisMode == RaceBasisMode.LapLimited; set { if (value) SelectedRaceBasisMode = RaceBasisMode.LapLimited; } }
    public bool IsRaceBasisTimeLimited { get => SelectedRaceBasisMode == RaceBasisMode.TimeLimited; set { if (value) SelectedRaceBasisMode = RaceBasisMode.TimeLimited; } }
    public bool IsRaceBasisLiveDetect { get => SelectedRaceBasisMode == RaceBasisMode.LiveDetect; set { if (value) SelectedRaceBasisMode = RaceBasisMode.LiveDetect; } }

    public RaceType SelectedRaceType
    {
        get => _raceType;
        set
        {
            if (value == RaceType.LapLimited) SelectedRaceBasisMode = RaceBasisMode.LapLimited;
            else if (value == RaceType.TimeLimited) SelectedRaceBasisMode = RaceBasisMode.TimeLimited;
            else if (value == RaceType.LiveDetect) SelectedRaceBasisMode = RaceBasisMode.LiveDetect;
        }
    }

    public bool IsLapLimitedRace
    {
        get => SelectedRaceBasisMode == RaceBasisMode.LapLimited;
        set { if (value) SelectedRaceBasisMode = RaceBasisMode.LapLimited; }
    }

    public bool IsTimeLimitedRace
    {
        get => SelectedRaceBasisMode == RaceBasisMode.TimeLimited;
        set { if (value) SelectedRaceBasisMode = RaceBasisMode.TimeLimited; }
    }
    public bool ShowEffectiveLapLimitedRace => IsPlanningModeManual && IsRaceBasisLapLimited;
    public bool ShowEffectiveTimeLimitedRace => IsPlanningModeManual && IsRaceBasisTimeLimited;
    public string LiveDetectHelperText => _liveDetectHelperText;
    public string LiveRaceDefinitionStatus
    {
        get
        {
            if (TryGetLiveDetectedRaceBasis(out bool liveTimeLimited, out double liveLength))
            {
                return liveTimeLimited
                    ? $"Live race definition: {liveLength:0} min"
                    : $"Live race definition: {liveLength:0} laps";
            }
            if (TryGetPresetRaceBasis(out bool presetTimeLimited, out double presetLength))
            {
                return presetTimeLimited
                    ? $"Preset fallback: {presetLength:0} min"
                    : $"Preset fallback: {presetLength:0} laps";
            }
            return "Race length unavailable";
        }
    }

    public string LiveTankCapacityStatus
    {
        get
        {
            double? currentLiveCap = GetCurrentLiveSessionCapLitresOrNull();
            if (currentLiveCap.HasValue) return $"Live max tank: {currentLiveCap.Value:F1} L";
            double? presetTank = GetPresetMaxFuelOverrideLitres(_appliedPreset);
            return presetTank.HasValue && presetTank.Value > 0.0
                ? $"Preset fallback: {presetTank.Value:F1} L"
                : "Max tank capacity unavailable";
        }
    }

    public string LiveAverageLapTimeDisplay
    {
        get
        {
            double lapSeconds = ParseLapTime(EstimatedLapTime);
            if (!(lapSeconds > 0.0)) return "Waiting for live or profile pace";
            string source = LapTimeSourceInfo?.IndexOf("Live", StringComparison.OrdinalIgnoreCase) >= 0
                ? "live"
                : LapTimeSourceInfo?.IndexOf("Profile", StringComparison.OrdinalIgnoreCase) >= 0
                    ? "profile"
                    : LapTimeSourceInfo;
            return $"{EstimatedLapTime} ({source})";
        }
    }

    public string LivePaceVersusLeaderDisplay
    {
        get
        {
            if (IsLiveSessionActive && _hasLiveLeaderDelta) return $"{LiveLeaderDeltaSeconds:F1} s (live)";
            if (_hasStoredLeaderDelta) return $"{_storedLeaderDeltaSeconds:F1} s (profile)";
            return "Waiting for leader pace";
        }
    }

    public bool IsLiveRaceDefinitionOverridingPreset
    {
        get
        {
            if (!TryGetLiveDetectedRaceBasis(out bool liveTimed, out double liveLength)
                || !TryGetPresetRaceBasis(out bool presetTimed, out double presetLength)) return false;
            return liveTimed != presetTimed || Math.Abs(liveLength - presetLength) > 0.05;
        }
    }

    public bool IsLiveTankOverridingPreset
    {
        get
        {
            double? currentLiveCap = GetCurrentLiveSessionCapLitresOrNull();
            double? presetTank = GetPresetMaxFuelOverrideLitres(_appliedPreset);
            return currentLiveCap.HasValue && presetTank.HasValue && Math.Abs(currentLiveCap.Value - presetTank.Value) > 0.05;
        }
    }

    public string LivePresetOverrideStatus
    {
        get
        {
            bool race = IsLiveRaceDefinitionOverridingPreset;
            bool tank = IsLiveTankOverridingPreset;
            if (race && tank) return "Live race length and tank override preset";
            if (race) return "Live race length overrides preset";
            if (tank) return "Live tank capacity overrides preset";
            return string.Empty;
        }
    }

    // Legacy owner helpers (IsLapLimitedRace/IsTimeLimitedRace/IsLiveDetectRace) are owner-mode flags.
    // Use effective helpers below for strategy/effective-basis semantics.
    public bool EffectiveRaceBasisValid => TryGetEffectiveRaceBasis(out _, out _);
    public bool IsEffectiveTimeLimitedRace => TryGetEffectiveRaceBasis(out bool isTimeLimited, out _) && isTimeLimited;
    public bool IsEffectiveLapLimitedRace => TryGetEffectiveRaceBasis(out bool isTimeLimited, out _) && !isTimeLimited;
    public double EffectiveRaceLength
    {
        get
        {
            return TryGetEffectiveRaceBasis(out _, out double length) ? length : 0.0;
        }
    }

    public double EffectiveRaceLaps
    {
        get => TryGetEffectiveRaceBasis(out bool timeLimited, out double length) && !timeLimited
            ? length
            : RaceLaps;
        set
        {
            if (SelectedRaceBasisMode == RaceBasisMode.LapLimited)
            {
                RaceLaps = value;
            }
        }
    }

    public double EffectiveRaceLapsMinimum => IsLiveDetectRace ? Math.Min(1.0, EffectiveRaceLaps) : 1.0;
    public double EffectiveRaceLapsMaximum => IsLiveDetectRace ? Math.Max(500.0, EffectiveRaceLaps) : 500.0;

    public double EffectiveRaceMinutes
    {
        get => TryGetEffectiveRaceBasis(out bool timeLimited, out double length) && timeLimited
            ? length
            : RaceMinutes;
        set
        {
            if (SelectedRaceBasisMode == RaceBasisMode.TimeLimited)
            {
                RaceMinutes = value;
            }
        }
    }

    public double EffectiveRaceMinutesMinimum => IsLiveDetectRace ? Math.Min(10.0, EffectiveRaceMinutes) : 10.0;
    public double EffectiveRaceMinutesMaximum => IsLiveDetectRace ? Math.Max(1440.0, EffectiveRaceMinutes) : 1440.0;

    public double RaceLaps
    {
        get => _raceLaps;
        set
        {
            if (_raceLaps != value)
            {
                if (!_suppressRaceBasisPlannerTouch)
                {
                    _raceBasisPlannerTouchedByUser = true;
                }
                _raceLaps = value;
                OnPropertyChanged("RaceLaps");
                if (!_suppressRaceBasisPlannerTouch && SelectedRaceBasisMode == RaceBasisMode.LapLimited)
                {
                    SimHub.Logging.Current.Debug(
                        $"[LalaPlugin:Strategy] Manual race length changed: basis=LapLimited laps={value:F3} recalc={(_isBatchUpdatingPlannerInputs ? "deferred" : "requested")}.");
                }
                RaiseRaceBasisStateChanged(includeOwner: false);
                RequestStrategyRecalc();
            }
        }
    }

    public double RaceMinutes
    {
        get => _raceMinutes;
        set
        {
            if (_raceMinutes != value)
            {
                if (!_suppressRaceBasisPlannerTouch)
                {
                    _raceBasisPlannerTouchedByUser = true;
                }
                _raceMinutes = value;
                OnPropertyChanged("RaceMinutes");
                if (!_suppressRaceBasisPlannerTouch && SelectedRaceBasisMode == RaceBasisMode.TimeLimited)
                {
                    SimHub.Logging.Current.Debug(
                        $"[LalaPlugin:Strategy] Manual race length changed: basis=TimeLimited minutes={value:F3} recalc={(_isBatchUpdatingPlannerInputs ? "deferred" : "requested")}.");
                }
                RaiseRaceBasisStateChanged(includeOwner: false);
                RequestStrategyRecalc();
            }
        }
    }

    public string EstimatedLapTime
    {
        get => _estimatedLapTime;
        set
        {
            if (_estimatedLapTime != value)
            {
                _estimatedLapTime = value;
                OnPropertyChanged("EstimatedLapTime");
                OnPropertyChanged(nameof(LiveAverageLapTimeDisplay));

                if (!_isApplyingPlanningSourceUpdates && !_suppressManualOverrideTracking)
                {
                    IsEstimatedLapTimeManual = true;
                    LapTimeSourceInfo = "Manual (user entry)";
                }
                RequestStrategyRecalc();
                MarkPlannerDirty();
            }
        }
    }

        // Effective leader delta (seconds), exposed to UI.
        // Setter is treated as **manual** input from the slider.
        public double LeaderDeltaSeconds
        {
            get => _leaderDeltaSeconds;
            set
            {
                if (SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot)
                {
                    return;
                }

                if (IsLeaderDeltaManual && Math.Abs(_manualLeaderDeltaSeconds - value) < 0.001)
                {
                    return;
                }

                _manualLeaderDeltaSeconds = value;
                _manualLeaderDeltaCarKey = SelectedCarProfile?.ProfileName ?? string.Empty;
                _manualLeaderDeltaTrackKey = SelectedTrackStats?.Key ?? SelectedTrack ?? string.Empty;
                IsLeaderDeltaManual = true;

                UpdateEffectiveLeaderDelta();
            }
        }

        /// <summary>Planner-only MANUAL pace input, kept separate from live/effective pace.</summary>
        public double ManualLeaderDeltaSeconds
        {
            get => IsLeaderDeltaManual ? _manualLeaderDeltaSeconds : _storedLeaderDeltaSeconds;
            set
            {
                if (SelectedPlanningMode != PlanningMode.Manual) return;
                if (IsLeaderDeltaManual && Math.Abs(_manualLeaderDeltaSeconds - value) < 0.001) return;

                _manualLeaderDeltaSeconds = value;
                _manualLeaderDeltaCarKey = SelectedCarProfile?.ProfileName ?? string.Empty;
                _manualLeaderDeltaTrackKey = SelectedTrackStats?.Key ?? SelectedTrack ?? string.Empty;
                IsLeaderDeltaManual = true;
                OnPropertyChanged();
                UpdateEffectiveLeaderDelta();
            }
        }

        /// <summary>
        /// Recomputes the effective leader delta based on planning source.
        /// Profile mode prefers manual input, then the stored track delta.
        /// Live Snapshot mode follows the current live delta and otherwise falls back to zero.
        /// </summary>
        private void UpdateEffectiveLeaderDelta()
        {
            OnPropertyChanged(nameof(LivePaceVersusLeaderDisplay));
            double newDelta;

            if (SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot)
            {
                newDelta = _hasLiveLeaderDelta ? LiveLeaderDeltaSeconds
                    : _hasStoredLeaderDelta ? _storedLeaderDeltaSeconds : 0.0;
            }
            else if (IsLeaderDeltaManual)
            {
                newDelta = _manualLeaderDeltaSeconds;
            }
            else
            {
                newDelta = _storedLeaderDeltaSeconds;
            }

            if (Math.Abs(_leaderDeltaSeconds - newDelta) < 0.001)
            {
                return;
            }

            _leaderDeltaSeconds = newDelta;
            OnPropertyChanged(nameof(LivePaceVersusLeaderDisplay));

            // Same behaviour as before: changing the effective delta recalculates the strategy.
            RequestStrategyRecalc();
            OnPropertyChanged(nameof(LeaderDeltaSeconds));
            OnPropertyChanged(nameof(ManualLeaderDeltaSeconds));
        }

        /// <summary>
        /// Fully clears all leader-delta state (live + manual) without calling the public setter.
        /// </summary>
        private void ClearLeaderDeltaState(bool clearStoredDelta = true)
        {
            LiveLeaderDeltaSeconds = 0.0;
            _manualLeaderDeltaSeconds = 0.0;
            _manualLeaderDeltaCarKey = string.Empty;
            _manualLeaderDeltaTrackKey = string.Empty;
            if (clearStoredDelta)
            {
                _storedLeaderDeltaSeconds = 0.0;
                _hasStoredLeaderDelta = false;
            }
            _hasLiveLeaderDelta = false;
            OnPropertyChanged(nameof(LivePaceVersusLeaderDisplay));
            IsLeaderDeltaManual = false;
            _leaderDeltaSeconds = 0.0;
            OnPropertyChanged(nameof(LeaderDeltaSeconds));
            OnPropertyChanged(nameof(ManualLeaderDeltaSeconds));
        }

        private void ClearLiveLeaderDeltaState()
        {
            LiveLeaderDeltaSeconds = 0.0;
            _hasLiveLeaderDelta = false;
            UpdateEffectiveLeaderDelta();
        }

        private void ClearManualLeaderDeltaOverride()
        {
            _manualLeaderDeltaSeconds = 0.0;
            _manualLeaderDeltaCarKey = string.Empty;
            _manualLeaderDeltaTrackKey = string.Empty;
            IsLeaderDeltaManual = false;
            OnPropertyChanged(nameof(ManualLeaderDeltaSeconds));
            UpdateEffectiveLeaderDelta();
        }

        private bool ManualLeaderDeltaMatchesIdentity(string carKey, string trackKey)
        {
            return string.Equals(_manualLeaderDeltaCarKey, carKey ?? string.Empty, StringComparison.OrdinalIgnoreCase)
                && string.Equals(_manualLeaderDeltaTrackKey, trackKey ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        }

    public double FuelPerLap
    {
        get => _fuelPerLap;
        set
        {
            if (Math.Abs(_fuelPerLap - value) > 1e-9)
            {
                _fuelPerLap = value;
                OnPropertyChanged(nameof(FuelPerLap));

                if (!_isApplyingPlanningSourceUpdates && !_suppressManualOverrideTracking)
                {
                    IsFuelPerLapManual = true;
                    FuelPerLapSourceInfo = "Manual";
                }

                MarkPlannerDirty();

                if (IsDry) { _baseDryFuelPerLap = _fuelPerLap; }
                RequestStrategyRecalc();

                // Keep the textbox text aligned unless the change originated from the textbox itself
                if (!_suppressFuelTextSync)
                {
                    _fuelPerLapText = _fuelPerLap.ToString("0.###", CultureInfo.InvariantCulture);
                    OnPropertyChanged(nameof(FuelPerLapText));
                }
            }
        }
    }

    public void SetPersonalBestSeconds(double pbSeconds)
    {
        if (pbSeconds <= 0)
        {
            _loadedBestLapTimeSeconds = 0;
            IsPersonalBestAvailable = false;
            HistoricalBestLapDisplay = "-";
            LiveBestLapDisplay = "-";
            OnPropertyChanged(nameof(IsPersonalBestAvailable));
            OnPropertyChanged(nameof(HistoricalBestLapDisplay));
            return;
        }

        _loadedBestLapTimeSeconds = pbSeconds;
        IsPersonalBestAvailable = true;

        var formatted = TimeSpan
            .FromSeconds(_loadedBestLapTimeSeconds)
            .ToString(@"m\:ss\.fff");

        // Update the PB displays
        HistoricalBestLapDisplay = formatted;
        LiveBestLapDisplay = formatted;

        OnPropertyChanged(nameof(IsPersonalBestAvailable));
        OnPropertyChanged(nameof(HistoricalBestLapDisplay));
        UpdateLapTimeSummaries();
    }

    private static string FormatFuelPerLapDisplay(double? value)
    {
        return value.HasValue ? $"{value.Value:F2}L" : "-";
    }

    private bool IsWetSurface() => SelectedPlanningMode == PlanningMode.Live
        && !_isTrackConditionManualOverride
        && _liveWeatherIsWet.HasValue
            ? _liveWeatherIsWet.Value
            : IsWet;

    private string FormatConditionSourceLabel(string baseLabel)
    {
        return IsWetSurface() ? $"{baseLabel} (wet)" : $"{baseLabel} (dry)";
    }

    private (double? value, string source) ResolveFuelChoice(FuelChoiceBasis basis)
    {
        bool liveSource = SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot;
        bool liveFuelAuthority = liveSource && IsLiveSessionActive
            && string.Equals(_plugin?.LiveFuelPerLap_StableSource, "Live", StringComparison.OrdinalIgnoreCase);
        if (liveFuelAuthority)
        {
            if (basis == FuelChoiceBasis.Average)
            {
                bool wet = IsWetSurface();
                double average = wet ? _liveWetFuelAvg : _liveDryFuelAvg;
                if (average > 0.0)
                    return (average, FormatConditionSourceLabel("Live avg"));

                // A compound change can leave a live burn from the previous condition.
                // Keep live ownership for reset/deadband without claiming a matching sample.
                if (LiveFuelPerLap > 0.0)
                    return (LiveFuelPerLap, wet ? "Fallback live avg (wet pending)" : "Fallback live avg (dry pending)");
            }
            else
            {
                double? live = basis == FuelChoiceBasis.Eco ? GetActiveLiveFuelMin() : GetActiveLiveFuelMax();
                if (live.HasValue && live.Value > 0.0)
                    return (live, FormatConditionSourceLabel(basis == FuelChoiceBasis.Eco ? "Live save" : "Live max"));
            }
        }

        if (basis == FuelChoiceBasis.Average)
        {
            if (TryGetProfileFuelForCondition(IsWet, out double profileAverage, out string profileSource))
                return (profileAverage, profileSource);
            double? simHubFuel = liveSource ? GetSimHubComputedFuelPerLap() : null;
            if (simHubFuel.HasValue && simHubFuel.Value > 0.0) return (simHubFuel, "SimHub computed");
        }
        else if (basis == FuelChoiceBasis.Eco)
        {
            double? profileEco = GetProfileFuelSaveForCurrentCondition();
            if (profileEco.HasValue && profileEco.Value > 0.0)
                return (profileEco, FormatConditionSourceLabel("Profile eco"));
        }
        else
        {
            double? profileMax = GetProfileFuelMaxForCurrentCondition();
            if (profileMax.HasValue && profileMax.Value > 0.0)
                return (profileMax, FormatConditionSourceLabel("Profile max"));
            if (liveFuelAuthority && _plugin?.MaxFuelPerLapDisplay > 0.0)
                return (_plugin.MaxFuelPerLapDisplay, "Live max (detected)");
        }

        return (null, null);
    }

    private (double? value, string source) GetActiveAverageFuel()
    {
        if (IsWet)
        {
            if (_liveWetFuelAvg > 0) return (_liveWetFuelAvg, "Live avg (wet)");
            if (_profileWetFuelAvg > 0) return (_profileWetFuelAvg, "Profile avg (wet)");
        }
        else
        {
            if (LiveFuelPerLap > 0) return (LiveFuelPerLap, "Live avg");
            if (_liveDryFuelAvg > 0) return (_liveDryFuelAvg, "Live avg");
            if (_profileDryFuelAvg > 0) return (_profileDryFuelAvg, "Profile avg");
        }

        return (null, null);
    }

    private double? GetActiveLiveFuelMin()
    {
        double value = IsWetSurface() ? _liveWetFuelMin : _liveDryFuelMin;
        return value > 0 ? value : (double?)null;
    }

    private double? GetActiveLiveFuelMax()
    {
        double value = IsWetSurface() ? _liveWetFuelMax : _liveDryFuelMax;
        return value > 0 ? value : (double?)null;
    }

    private void UseLiveFuelSave()
    {
        ApplySelectedFuelBasis(FuelChoiceBasis.Eco);
    }

    private void UseMaxFuelPerLap()
    {
        ApplySelectedFuelBasis(FuelChoiceBasis.Max);
    }

    // This pair correctly handles UI thread updates for Live Fuel
    public void SetLiveFuelPerLap(double value)
    {
        var disp = Application.Current?.Dispatcher;
        if (disp == null || disp.CheckAccess())
        {
            ApplySetLiveFuelPerLap(value);
        }
        else
        {
            disp.Invoke(() => ApplySetLiveFuelPerLap(value));
        }
    }
    private void ApplySetLiveFuelPerLap(double value)
    {
        LiveFuelPerLap = value;
        UpdateLiveFuelChoiceDisplays();

        OnPropertyChanged(nameof(LiveFuelPerLap));
        OnPropertyChanged(nameof(IsLiveFuelPerLapAvailable));

        if (SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot
            && !IsFuelPerLapManual
            )
        {
            ApplyPlanningSourceToAutoFields(applyLapTime: false, applyFuel: true);
        }
        else if (value <= 0.0 && SelectedPlanningMode == PlanningMode.Live)
        {
            InvalidateUnavailableLivePlanningInputs();
        }
    }

    // This pair correctly handles UI thread updates for Max Fuel
    public void SetMaxFuelPerLap(double value)
    {
        var disp = Application.Current?.Dispatcher;
        if (disp == null || disp.CheckAccess())
        {
            ApplySetMaxFuelPerLap(value);
        }
        else
        {
            disp.Invoke(() => ApplySetMaxFuelPerLap(value));
        }
    }
    private void ApplySetMaxFuelPerLap(double value)
    {
        if (value > 0)
        {
            MaxFuelPerLapDisplay = $"{value:F2}L";
        }
        else
        {
            MaxFuelPerLapDisplay = "-";
        }
        OnPropertyChanged(nameof(MaxFuelPerLapDisplay));
        OnPropertyChanged(nameof(IsMaxFuelAvailable));
        UpdateLiveFuelChoiceDisplays();
    }

    public void SetLiveSurfaceSummary(bool? isDeclaredWet, string summary)
    {
        var disp = Application.Current?.Dispatcher;
        if (disp == null || disp.CheckAccess())
        {
            ApplyLiveSurfaceSummary(isDeclaredWet, summary);
        }
        else
        {
            disp.Invoke(() => ApplyLiveSurfaceSummary(isDeclaredWet, summary));
        }
    }

    public void ResetTrackConditionOverrideForSessionChange()
    {
        if (SelectedPlanningMode == PlanningMode.Manual) return;
        _liveWeatherIsWet = null;
        _liveSurfaceSummary = null;
        if (!_isTrackConditionManualOverride)
        {
            MaybeAutoApplyTrackConditionFromTelemetry(null);
        }
        UpdateSurfaceModeLabel();
    }

    private void ApplyLiveSurfaceSummary(bool? isDeclaredWet, string summary)
    {
        bool wasWetVisible = ShowWetSnapshotRows;
        bool wasWetCondition = IsWet;

        _liveWeatherIsWet = isDeclaredWet;
        _liveSurfaceSummary = string.IsNullOrWhiteSpace(summary) ? null : summary.Trim();

        MaybeAutoApplyTrackConditionFromTelemetry(isDeclaredWet);

        bool isWetVisible = ShowWetSnapshotRows;
        if (isWetVisible != wasWetVisible)
        {
            OnPropertyChanged(nameof(ShowWetSnapshotRows));
            UpdateLapTimeSummaries();
            UpdatePaceSummaries();
        }

        if (IsWet != wasWetCondition && !_isTrackConditionManualOverride && SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot)
        {
            ApplyPlanningSourceToAutoFields(applyLapTime: true, applyFuel: true);
        }

        UpdateSurfaceModeLabel();
        UpdateTrackConditionModeLabel();
    }

    public void SetConditionRefuelParameters(double baseSeconds, double secondsPerLiter, double secondsPerSquare)
    {
        var disp = Application.Current?.Dispatcher;
        if (disp == null || disp.CheckAccess())
        {
            ApplyConditionRefuelParameters(baseSeconds, secondsPerLiter, secondsPerSquare);
        }
        else
        {
            disp.Invoke(() => ApplyConditionRefuelParameters(baseSeconds, secondsPerLiter, secondsPerSquare));
        }
    }

    private void ApplyConditionRefuelParameters(double baseSeconds, double secondsPerLiter, double secondsPerSquare)
    {
        if (_isRefreshingConditionParameters) return;
        _isRefreshingConditionParameters = true;

        ConditionRefuelBaseSeconds = baseSeconds;
        ConditionRefuelSecondsPerLiter = secondsPerLiter;
        ConditionRefuelSecondsPerSquare = secondsPerSquare;

        _isRefreshingConditionParameters = false;
    }

    public void SetLiveFuelWindowStats(double avgDry, double minDry, double maxDry, int drySamples,
        double avgWet, double minWet, double maxWet, int wetSamples)
    {
        var disp = Application.Current?.Dispatcher;
        if (disp == null || disp.CheckAccess())
        {
            ApplyLiveFuelWindowStats(avgDry, minDry, maxDry, drySamples, avgWet, minWet, maxWet, wetSamples);
        }
        else
        {
            disp.Invoke(() => ApplyLiveFuelWindowStats(avgDry, minDry, maxDry, drySamples, avgWet, minWet, maxWet, wetSamples));
        }
    }

    private void ApplyLiveFuelWindowStats(double avgDry, double minDry, double maxDry, int drySamples,
        double avgWet, double minWet, double maxWet, int wetSamples)
    {
        _liveDryFuelAvg = avgDry;
        _liveDryFuelMin = minDry > 0 ? minDry : 0.0;
        _liveDryFuelMax = maxDry > 0 ? maxDry : 0.0;
        _liveDrySamples = Math.Max(0, drySamples);

        _liveWetFuelAvg = avgWet;
        _liveWetFuelMin = minWet > 0 ? minWet : 0.0;
        _liveWetFuelMax = maxWet > 0 ? maxWet : 0.0;
        _liveWetSamples = Math.Max(0, wetSamples);

        UpdateFuelBurnSummaries();
        UpdateLiveFuelChoiceDisplays();
        RaiseSourceWetFactorIndicators();
        if (SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot && !IsFuelPerLapManual)
        {
            ApplyPlanningSourceToAutoFields(applyLapTime: false, applyFuel: true);
        }
    }

    private void UpdateLiveFuelChoiceDisplays()
    {
        var avg = ResolveFuelChoice(FuelChoiceBasis.Average);
        var min = ResolveFuelChoice(FuelChoiceBasis.Eco);
        var max = ResolveFuelChoice(FuelChoiceBasis.Max);

        LiveFuelPerLapDisplay = FormatFuelPerLapDisplay(avg.value);
        LiveFuelSaveDisplay = FormatFuelPerLapDisplay(min.value);
        LiveFuelMaxDisplay = FormatFuelPerLapDisplay(max.value);

        IsLiveFuelSaveAvailable = min.value.HasValue;

        OnPropertyChanged(nameof(LiveFuelPerLapDisplay));
        OnPropertyChanged(nameof(LiveFuelSaveDisplay));
        OnPropertyChanged(nameof(LiveFuelMaxDisplay));
        OnPropertyChanged(nameof(IsLiveFuelSaveAvailable));
        OnPropertyChanged(nameof(IsLiveFuelPerLapAvailable));
        OnPropertyChanged(nameof(IsMaxFuelAvailable));
        CommandManager.InvalidateRequerySuggested();
    }

    private double? GetProfileFuelSaveForCurrentCondition()
    {
        var ts = SelectedTrackStats;
        if (ts == null) return null;

        var dry = ts.MinFuelPerLapDry;
        var wet = ts.MinFuelPerLapWet;

        if (IsDry)
        {
            if (dry.HasValue && dry.Value > 0) return dry.Value;
        }
        else
        {
            if (wet.HasValue && wet.Value > 0) return wet.Value;
            if (dry.HasValue && dry.Value > 0) return dry.Value * (WetFactorPercent / 100.0);
        }

        return null;
    }

    private double? GetProfileFuelMaxForCurrentCondition()
    {
        var ts = SelectedTrackStats;
        if (ts == null) return null;

        var dry = ts.MaxFuelPerLapDry;
        var wet = ts.MaxFuelPerLapWet;

        if (IsDry)
        {
            if (dry.HasValue && dry.Value > 0) return dry.Value;
        }
        else
        {
            if (wet.HasValue && wet.Value > 0) return wet.Value;
            if (dry.HasValue && dry.Value > 0) return dry.Value * (WetFactorPercent / 100.0);
        }

        return null;
    }

    private void UpdateProfileFuelChoiceDisplays()
    {
        var min = GetProfileFuelSaveForCurrentCondition();
        var max = GetProfileFuelMaxForCurrentCondition();

        ProfileFuelSaveDisplay = FormatFuelPerLapDisplay(min);
        ProfileFuelMaxDisplay = FormatFuelPerLapDisplay(max);

        IsProfileFuelSaveAvailable = min.HasValue;
        IsProfileFuelMaxAvailable = max.HasValue;

        OnPropertyChanged(nameof(ProfileFuelSaveDisplay));
        OnPropertyChanged(nameof(ProfileFuelMaxDisplay));
        OnPropertyChanged(nameof(IsProfileFuelSaveAvailable));
        OnPropertyChanged(nameof(IsProfileFuelMaxAvailable));
        UpdateLiveFuelChoiceDisplays();
    }

    private void UpdateProfileAverageDisplays()
    {
        var ts = SelectedTrackStats;
        var dryLap = ts?.AvgLapTimeDry;
        var wetLap = ts?.AvgLapTimeWet;
        var dryFuel = ts?.AvgFuelPerLapDry;
        var wetFuel = ts?.AvgFuelPerLapWet;

        ProfileAvgLapTimeDisplay = IsDry
            ? (dryLap.HasValue ? TimeSpan.FromMilliseconds(dryLap.Value).ToString(@"m\:ss\.fff") : "-")
            : (wetLap.HasValue ? TimeSpan.FromMilliseconds(wetLap.Value).ToString(@"m\:ss\.fff") : "-");

        ProfileAvgFuelDisplay = IsDry
            ? (dryFuel.HasValue ? dryFuel.Value.ToString("F2") + "L" : "-")
            : (wetFuel.HasValue ? wetFuel.Value.ToString("F2") + "L" : "-");

        OnPropertyChanged(nameof(ProfileAvgLapTimeDisplay));
        OnPropertyChanged(nameof(ProfileAvgFuelDisplay));
        OnPropertyChanged(nameof(ShowProfileLapHelper));
    }

    public void SetLastPitDriveThroughSeconds(double seconds)
    {
        var disp = Application.Current?.Dispatcher;
        if (disp == null || disp.CheckAccess())
        {
            ApplyLastPitDriveThroughSeconds(seconds);
        }
        else
        {
            disp.Invoke(() => ApplyLastPitDriveThroughSeconds(seconds));
        }
    }

    private void ApplyLastPitDriveThroughSeconds(double seconds)
    {
        LastPitDriveThroughDisplay = seconds > 0 ? $"{seconds:F1}s" : "-";
    }

    public void SetLastRefuelRate(double litersPerSecond)
    {
        var disp = Application.Current?.Dispatcher;
        if (disp == null || disp.CheckAccess())
        {
            ApplyLastRefuelRate(litersPerSecond);
        }
        else
        {
            disp.Invoke(() => ApplyLastRefuelRate(litersPerSecond));
        }
    }

    private void ApplyLastRefuelRate(double litersPerSecond)
    {
        LastRefuelRateDisplay = litersPerSecond > 0 ? $"{litersPerSecond:F2}L/s" : "-";
    }

    public void SetLastTyreChangeSeconds(double seconds)
    {
        var disp = Application.Current?.Dispatcher;
        if (disp == null || disp.CheckAccess())
        {
            ApplyLastTyreChangeSeconds(seconds);
        }
        else
        {
            disp.Invoke(() => ApplyLastTyreChangeSeconds(seconds));
        }
    }

    private void ApplyLastTyreChangeSeconds(double seconds)
    {
        LastTyreChangeDisplay = seconds > 0 ? $"{seconds:F1}s" : "-";
    }

    public TrackCondition SelectedTrackCondition
    {
        get => _selectedTrackCondition;
        set
        {
            if (_selectedTrackCondition != value)
            {
                _selectedTrackCondition = value;

                if (!_isApplyingAutomaticTrackCondition)
                {
                    _isTrackConditionManualOverride = true;
                }

                IsEstimatedLapTimeManual = false;
                IsFuelPerLapManual = false;

                OnPropertyChanged(nameof(SelectedTrackCondition));
                OnPropertyChanged(nameof(IsDry));
                OnPropertyChanged(nameof(IsWet));
                OnPropertyChanged(nameof(IsTrackConditionAuto));
                OnPropertyChanged(nameof(IsTrackConditionManualDry));
                OnPropertyChanged(nameof(IsTrackConditionManualWet));
                OnPropertyChanged(nameof(IsEffectiveDryCondition));
                OnPropertyChanged(nameof(IsEffectiveWetCondition));
                OnPropertyChanged(nameof(ShowDrySnapshotRows));
                OnPropertyChanged(nameof(ShowWetSnapshotRows));
                UpdateTrackConditionModeLabel();
                UpdateLiveFuelChoiceDisplays();
                UpdateProfileFuelChoiceDisplays();

                // Apply fuel factor
                if (IsWet)
                {
                    ApplyWetFactor();
                }
                else
                {
                    ApplySourceUpdate(() =>
                    {
                        FuelPerLap = _baseDryFuelPerLap;
                    });
                }

                // --- NEW LOGIC: Update Estimated Lap Time based on condition ---
                var ts = SelectedTrackStats ?? ResolveSelectedTrackStats();

                if (ts != null)
                {
                    int? lapTimeMs = IsWet ? ts.AvgLapTimeWet : ts.AvgLapTimeDry;
                    if (lapTimeMs.HasValue && lapTimeMs > 0)
                    {
                        ApplySourceUpdate(() =>
                        {
                            EstimatedLapTime = TimeSpan.FromMilliseconds(lapTimeMs.Value).ToString(@"m\:ss\.fff");
                            LapTimeSourceInfo = FormatConditionSourceLabel("Profile avg");
                        });
                    }
                }
                UpdateProfileBestLapForCondition(ts);
                UpdateProfileAverageDisplaysForCondition();
                RefreshProfilePlanningData();
                UpdateTrackDerivedSummaries();
                UpdateSurfaceModeLabel();
            }
                OnPropertyChanged(nameof(ProfileAvgLapTimeDisplay));
                OnPropertyChanged(nameof(ShowProfileLapHelper));
                OnPropertyChanged(nameof(ProfileAvgFuelDisplay));
                RefreshConditionParameters();
                RaiseSourceWetFactorIndicators();
        }
    }

    public string TrackConditionModeLabel
    {
        get => _trackConditionModeLabel;
        private set
        {
            if (_trackConditionModeLabel != value)
            {
                _trackConditionModeLabel = value;
                OnPropertyChanged(nameof(TrackConditionModeLabel));
            }
        }
    }

    public bool IsDry
    {
        get => SelectedTrackCondition == TrackCondition.Dry;
        set
        {
            if (value)
            {
                _isTrackConditionManualOverride = true;
                SelectedTrackCondition = TrackCondition.Dry;
            }
        }
    }

    public bool IsWet
    {
        get => SelectedTrackCondition == TrackCondition.Wet;
        set
        {
            if (value)
            {
                _isTrackConditionManualOverride = true;
                SelectedTrackCondition = TrackCondition.Wet;
            }
        }
    }
    public bool IsTrackConditionAuto
    {
        get => !_isTrackConditionManualOverride;
        set
        {
            if (!value) return;
            if (_isTrackConditionManualOverride)
            {
                _isTrackConditionManualOverride = false;
                MaybeAutoApplyTrackConditionFromTelemetry(_liveWeatherIsWet);
                OnPropertyChanged(nameof(IsTrackConditionAuto));
                OnPropertyChanged(nameof(IsTrackConditionManualDry));
                OnPropertyChanged(nameof(IsTrackConditionManualWet));
            }
        }
    }
    public bool IsTrackConditionManualDry
    {
        get => _isTrackConditionManualOverride && SelectedTrackCondition == TrackCondition.Dry;
        set { if (value) IsDry = true; }
    }
    public bool IsTrackConditionManualWet
    {
        get => _isTrackConditionManualOverride && SelectedTrackCondition == TrackCondition.Wet;
        set { if (value) IsWet = true; }
    }
    public bool IsEffectiveDryCondition => SelectedTrackCondition == TrackCondition.Dry;
    public bool IsEffectiveWetCondition => SelectedTrackCondition == TrackCondition.Wet;
    public bool ShowDrySnapshotRows => IsEffectiveDryCondition;
    public bool ShowWetSnapshotRows => (_liveWeatherIsWet == true) || IsEffectiveWetCondition;

    private const double DefaultBaseTankLitres = 120.0;

    private double GetProfileBaseTankLitresOrDefault()
    {
        double? baseTank = SelectedCarProfile?.BaseTankLitres;
        if (!baseTank.HasValue || double.IsNaN(baseTank.Value) || double.IsInfinity(baseTank.Value) || baseTank.Value <= 0.0)
        {
            return DefaultBaseTankLitres;
        }

        return baseTank.Value;
    }

    private bool TryGetSelectedProfileBaseTankLitres(out double baseTank)
    {
        baseTank = 0.0;
        double? value = SelectedCarProfile?.BaseTankLitres;
        if (!value.HasValue || double.IsNaN(value.Value) || double.IsInfinity(value.Value) || value.Value <= 0.0)
            return false;
        baseTank = value.Value;
        return true;
    }

    private double? ConvertMaxFuelOverrideToPercent(double overrideLitres)
    {
        if (!TryGetSelectedProfileBaseTankLitres(out double baseTank))
        {
            return null;
        }

        return (overrideLitres / baseTank) * 100.0;
    }

    private double? ConvertPresetPercentToLitres(double percent)
    {
        if (double.IsNaN(percent) || double.IsInfinity(percent) || percent <= 0.0
            || !TryGetSelectedProfileBaseTankLitres(out double baseTank))
        {
            return null;
        }

        return baseTank * (percent / 100.0);
    }

    private double? GetPresetMaxFuelOverrideLitres(RacePreset preset)
    {
        if (preset == null)
        {
            return null;
        }

        if (preset.MaxFuelPercent.HasValue)
        {
            return ConvertPresetPercentToLitres(preset.MaxFuelPercent.Value);
        }

        if (preset.LegacyMaxFuelLitres.HasValue
            && !double.IsNaN(preset.LegacyMaxFuelLitres.Value)
            && !double.IsInfinity(preset.LegacyMaxFuelLitres.Value)
            && preset.LegacyMaxFuelLitres.Value > 0.0)
        {
            return preset.LegacyMaxFuelLitres.Value;
        }

        return null;
    }

    private double? GetLiveSessionCapLitresOrNull()
    {
        if (_plugin == null)
        {
            return null;
        }

        double liveCap;
        string source;
        bool hasLiveCap = _plugin.TryGetRuntimeLiveCapForStrategy(out liveCap, out source);
        bool available = hasLiveCap && liveCap > 0.0;

        bool sourceChanged = !string.Equals(source, _lastLiveCapSource, StringComparison.Ordinal);
        bool stateChanged = !_lastLiveCapAvailableState.HasValue || _lastLiveCapAvailableState.Value != available;
        bool timed = (DateTime.UtcNow - _lastLiveCapLogUtc) > TimeSpan.FromSeconds(8);
        if (sourceChanged || stateChanged || timed)
        {
            _lastLiveCapLogUtc = DateTime.UtcNow;
            _lastLiveCapAvailableState = available;
            _lastLiveCapSource = source ?? string.Empty;
            SimHub.Logging.Current.Info(
                $"[LalaPlugin:Strategy] live-cap authority available={available} source={source} litres={liveCap:F2}");
        }

        return available ? (double?)liveCap : null;
    }

    private double? GetCurrentLiveSessionCapLitresOrNull()
    {
        if (_plugin == null || !IsLiveSessionActive) return null;

        double liveCap;
        string source;
        if (!_plugin.TryGetRuntimeLiveCapForStrategy(out liveCap, out source)
            || !string.Equals(source, "raw", StringComparison.Ordinal)
            || double.IsNaN(liveCap) || double.IsInfinity(liveCap) || liveCap <= 0.0)
        {
            return null;
        }
        return liveCap;
    }

    private bool TryGetEffectiveTankCapacity(out double tankCapacity, out string source)
    {
        tankCapacity = 0.0;
        source = "unavailable";

        if (SelectedPlanningMode == PlanningMode.Live)
        {
            var liveTank = GetCurrentLiveSessionCapLitresOrNull();
            if (liveTank.HasValue)
            {
                tankCapacity = liveTank.Value;
                source = "live";
                return true;
            }

            var presetTank = GetPresetMaxFuelOverrideLitres(_appliedPreset);
            if (presetTank.HasValue && presetTank.Value > 0.0
                && !double.IsNaN(presetTank.Value) && !double.IsInfinity(presetTank.Value))
            {
                tankCapacity = presetTank.Value;
                source = "preset";
                return true;
            }
            return false;
        }

        tankCapacity = ClampMaxFuelOverride(MaxFuelOverride);
        source = SelectedCarProfile != null ? "profile/manual" : "manual";
        return tankCapacity > 0.0 && !double.IsNaN(tankCapacity) && !double.IsInfinity(tankCapacity);
    }

    private static double SafeReadDouble(PluginManager pluginManager, string propertyName, double fallback)
    {
        if (pluginManager == null)
        {
            return fallback;
        }

        object raw = pluginManager.GetPropertyValue(propertyName);
        if (raw == null)
        {
            return fallback;
        }

        try
        {
            return Convert.ToDouble(raw, CultureInfo.InvariantCulture);
        }
        catch
        {
            return fallback;
        }
    }

    private bool? GetGameConnectedOrNull()
    {
        var pluginManager = _plugin?.PluginManager;
        if (pluginManager == null)
        {
            return null;
        }

        object raw = pluginManager.GetPropertyValue("DataCorePlugin.GameData.GameConnected");
        if (raw == null)
        {
            return null;
        }

        if (raw is bool boolValue)
        {
            return boolValue;
        }

        if (raw is int intValue)
        {
            return intValue != 0;
        }

        if (raw is long longValue)
        {
            return longValue != 0;
        }

        if (raw is string text)
        {
            if (bool.TryParse(text, out bool parsedBool))
            {
                return parsedBool;
            }

            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedInt))
            {
                return parsedInt != 0;
            }
        }

        try
        {
            return Convert.ToBoolean(raw, CultureInfo.InvariantCulture);
        }
        catch
        {
            return null;
        }
    }

    private double ClampMaxFuelOverride(double value)
    {
        double clamped = value;
        if (double.IsNaN(clamped) || double.IsInfinity(clamped))
        {
            clamped = 0.0;
        }

        clamped = Math.Max(0.0, clamped);

        if (SelectedPlanningSourceMode == PlanningSourceMode.Profile && SelectedCarProfile != null
            && TryGetSelectedProfileBaseTankLitres(out double max))
        {
            clamped = Math.Min(clamped, max);
        }

        return clamped;
    }

    private void ClampMaxFuelOverrideToProfileBaseTank()
    {
        if (SelectedPlanningSourceMode != PlanningSourceMode.Profile)
        {
            return;
        }

        double clamped = ClampMaxFuelOverride(MaxFuelOverride);
        if (Math.Abs(MaxFuelOverride - clamped) > 0.001)
        {
            MaxFuelOverride = clamped;
        }
    }

    private string BuildMaxFuelOverridePercentDisplay()
    {
        if (SelectedPlanningSourceMode != PlanningSourceMode.Profile)
        {
            return "—";
        }

        double baseTank = GetProfileBaseTankLitresOrDefault();
        if (baseTank <= 0.0)
        {
            return "(0%)";
        }

        double percent = (MaxFuelOverride / baseTank) * 100.0;
        return $"({Math.Round(percent)}%)";
    }

    public double MaxFuelOverrideDisplayValue
    {
        get
        {
            if (IsLiveDetectRace || SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot)
            {
                var liveCap = GetLiveSessionCapLitresOrNull();
                if (liveCap.HasValue && liveCap.Value > 0.0)
                {
                    return liveCap.Value;
                }

                return 0.0;
            }

            // Profile mode display must always reflect the authoritative planner value.
            return MaxFuelOverride;
        }
        set => MaxFuelOverride = value;
    }

    public bool IsMaxFuelControlEnabled => IsPlanningModeManual;

    public double MaxFuelOverride
    {
        get => _maxFuelOverride;
        set
        {
            double clamped = ClampMaxFuelOverride(value);
            if (Math.Abs(_maxFuelOverride - clamped) > 0.001)
            {
                _maxFuelOverride = clamped;
                OnPropertyChanged("MaxFuelOverride");
                OnPropertyChanged(nameof(MaxFuelOverrideDisplayValue));
                OnPropertyChanged(nameof(IsMaxFuelOverrideTooHigh)); // Notify UI to re-check the highlight
                OnPropertyChanged(nameof(MaxFuelOverridePercentDisplay));
                RequestStrategyRecalc();
                RaisePresetStateChanged();
            }
        }
    }

    private bool _strategyTyresExpected = true;
    public bool StrategyTyresExpected
    {
        get => _strategyTyresExpected;
        set
        {
            if (_strategyTyresExpected != value)
            {
                _strategyTyresExpected = value;
                OnPropertyChanged(nameof(StrategyTyresExpected));
                OnPropertyChanged(nameof(EffectiveStrategyTyreTimeSeconds));
                RequestStrategyRecalc();
                RaisePresetStateChanged();
                MarkPlannerDirty();
            }
        }
    }

    public PitServiceRegulation SelectedPitServiceRegulation
    {
        get => PitServiceTimeModel.NormalizeRegulation(_selectedPitServiceRegulation);
        set
        {
            var normalized = PitServiceTimeModel.NormalizeRegulation(value);
            if (_selectedPitServiceRegulation != normalized)
            {
                _selectedPitServiceRegulation = normalized;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PitServiceRegulationHelperText));
                RequestStrategyRecalc();
                RaisePresetStateChanged();
                MarkPlannerDirty();
            }
        }
    }

    public string PitServiceRegulationHelperText
    {
        get
        {
            switch (SelectedPitServiceRegulation)
            {
                case PitServiceRegulation.ImsaSimultaneous:
                    return "IMSA: Fuel and tyres together";
                case PitServiceRegulation.NecSimultaneous:
                    return "NEC: Fuel and tyres together, restricted refuelling if configured";
                case PitServiceRegulation.DefaultSequential:
                default:
                    return "Default: Fuel then tyres";
            }
        }
    }

    public double EffectiveStrategyTyreTimeSeconds => StrategyTyresExpected ? TireChangeTime : 0.0;

    public double TireChangeTime
    {
        get => _tireChangeTime;
        set
        {
            if (_tireChangeTime != value)
            {
                _tireChangeTime = value;
                OnPropertyChanged("TireChangeTime");
                OnPropertyChanged(nameof(EffectiveStrategyTyreTimeSeconds));
                OnPropertyChanged(nameof(TimingParameters));
                RequestStrategyRecalc();
                RaisePresetStateChanged();
                MarkPlannerDirty();
            }
        }
    }

    public double PitLaneTimeLoss
    {
        get => _pitLaneTimeLoss;
        set
        {
            if (_pitLaneTimeLoss != value)
            {
                _pitLaneTimeLoss = value;
                OnPropertyChanged("PitLaneTimeLoss");
                OnPropertyChanged(nameof(TimingParameters));
                RequestStrategyRecalc();
                MarkPlannerDirty();
            }
        }
    }

    public double FuelSaveTarget
    {
        get => _fuelSaveTarget;
        set
        {
            if (_fuelSaveTarget != value)
            {
                _fuelSaveTarget = value;
                OnPropertyChanged("FuelSaveTarget");
                UpdateComparison();
            }
        }
    }

    public string TimeLossPerLapOfFuelSave
    {
        get => _timeLossPerLapOfFuelSave;
        set
        {
            if (_timeLossPerLapOfFuelSave != value)
            {
                _timeLossPerLapOfFuelSave = value;
                OnPropertyChanged("TimeLossPerLapOfFuelSave");
                UpdateComparison();
            }
        }
    }

    public double FormationLapFuelLiters
    {
        get => _formationLapFuelLiters;
        set
        {
            if (_formationLapFuelLiters != value)
            {
                _formationLapFuelLiters = value;
                OnPropertyChanged("FormationLapFuelLiters");
                RequestStrategyRecalc();
                MarkPlannerDirty();
            }
        }
    }

    // Keeps stint splits sane and hides a near-zero second stint.
    private static (double firstLaps, double secondLaps, bool showSecond)
    ClampStintSplits(double adjustedLaps, double plannedFirstStintLaps, double minSecondStintToShow = 0.5)
    {
        var first = Math.Max(0.0, Math.Min(adjustedLaps, plannedFirstStintLaps));
        var second = Math.Max(0.0, adjustedLaps - first);
        bool showSecond = second >= minSecondStintToShow;
        if (!showSecond) second = 0.0;
        return (first, second, showSecond);
    }

    // Maps stop-component times to a human-readable suffix for the STOP line.
    private static string BuildStopSuffix(double tyresSeconds, double fuelSeconds)
    {
        bool hasTyres = tyresSeconds > 0.0;
        bool hasFuel = fuelSeconds > 0.0;

        if (hasTyres && hasFuel) return "(Fuel+Tyres)";
        if (hasTyres) return "(Tyres)";
        if (hasFuel) return "(Fuel)";
        return "(Drive-through)";
    }

        // --- Default refuel rate to use when no car/profile rate is available (L/s) ---
        // Default refuel rate (L/s) used when no car/profile rate is available.
        public double DefaultRefuelRateLps { get; set; } = 2.5;

        // Return the effective refuel rate (L/s): profile if present, else fallback default.
        private double GetEffectiveRefuelRateLps()
        {
            // _refuelRate is set from car.RefuelRate when a car/profile is loaded.
            return (_refuelRate > 0.0) ? _refuelRate : DefaultRefuelRateLps;
        }

        public double EffectiveRefuelRateLps => GetEffectiveRefuelRateLps();

        private double GetSelectedCarNecRefuelRatePercent()
        {
            return PitServiceTimeModel.NormalizeNecRefuelRatePercent(SelectedCarProfile?.NecRefuelRatePercent ?? PitServiceTimeModel.DefaultNecRefuelRatePercent);
        }

        public FuelTimingSnapshot TimingParameters => new FuelTimingSnapshot(EffectiveRefuelRateLps, TireChangeTime, PitLaneTimeLoss);

        public double? TryGetProfileAvgLapTimeSec(string trackKey, string trackName, bool isWet)
        {
            var profile = _plugin?.ActiveProfile;
            if (profile == null) return null;

            var ts = profile.ResolveTrackByNameOrKey(trackKey) ?? profile.ResolveTrackByNameOrKey(trackName);
            if (ts == null) return null;

            int? ms = isWet ? ts.AvgLapTimeWet : ts.AvgLapTimeDry;
            if (!ms.HasValue || ms.Value <= 0) return null;

            return ms.Value / 1000.0;
        }

        public double? TryGetProfileFuelAvgPerLap(string trackKey, string trackName, bool isWet)
        {
            var profile = _plugin?.ActiveProfile;
            if (profile == null) return null;

            var ts = profile.ResolveTrackByNameOrKey(trackKey) ?? profile.ResolveTrackByNameOrKey(trackName);
            if (ts == null) return null;

            double? value = isWet ? ts.AvgFuelPerLapWet : ts.AvgFuelPerLapDry;
            if (!value.HasValue || value.Value <= 0.0) return null;

            return value.Value;
        }

        public double? TryGetProfileBestLapTimeSec(string trackKey, string trackName)
        {
            var profile = _plugin?.ActiveProfile;
            if (profile == null) return null;

            var ts = profile.ResolveTrackByNameOrKey(trackKey) ?? profile.ResolveTrackByNameOrKey(trackName);
            if (ts == null) return null;

            int? ms = ts.GetBestLapMsForCondition(isWetEffective: false);
            if (!ms.HasValue || ms.Value <= 0) return null;

            return ms.Value / 1000.0;
        }

    private double ComputeRefuelSeconds(double fuelToAdd)
    {
        return ComputeRefuelSeconds(fuelToAdd, 1.0);
    }

    private double ComputeRefuelSeconds(double fuelToAdd, double refuelRateFactor)
    {
        if (fuelToAdd <= 0.0) return 0.0;

        double safeFactor = refuelRateFactor;
        if (double.IsNaN(safeFactor) || double.IsInfinity(safeFactor) || safeFactor <= 0.0)
        {
            safeFactor = 1.0;
        }

        double baseSeconds = _conditionRefuelBaseSeconds;

        double pourSeconds;
        if (_conditionRefuelSecondsPerLiter > 0.0)
        {
            pourSeconds = (_conditionRefuelSecondsPerLiter * fuelToAdd) / safeFactor;
        }
        else
        {
            double rate = GetEffectiveRefuelRateLps() * safeFactor;
            pourSeconds = (rate > 0.0) ? (fuelToAdd / rate) : 0.0;
        }

        double curveSeconds = 0.0;
        if (_conditionRefuelSecondsPerSquare > 0.0)
        {
            curveSeconds = (_conditionRefuelSecondsPerSquare * fuelToAdd * fuelToAdd) / safeFactor;
        }

        double total = baseSeconds + pourSeconds + curveSeconds;
        return total < 0.0 ? 0.0 : total;
    }


        // --- REWIRED "What-If" Properties ---
        public void LoadProfileLapTime()
        {
            var ts = SelectedTrackStats ?? ResolveSelectedTrackStats();
            if (ts == null) return;

            var lap = GetProfileLapTimeForCondition(IsWet, out var lapSource);

            if (lap.HasValue)
            {
                EstimatedLapTime = lap.Value.ToString(@"m\:ss\.fff");
                LapTimeSourceInfo = FormatConditionSourceLabel("Profile avg");
                OnPropertyChanged(nameof(EstimatedLapTime));
                OnPropertyChanged(nameof(LapTimeSourceInfo));
                RequestStrategyRecalc();
            }
        }

        public double WetFactorPercent
    {
        get => _wetFactorPercent;
        set
        {
            if (_wetFactorPercent != value)
            {
                _wetFactorPercent = value;
                OnPropertyChanged();
                ApplyWetFactor();
                MarkPlannerDirty();
            }
        }
    }

    public double? SourceWetFactorPercent
    {
        get
        {
            if (!IsWet) return null;

            if (SelectedPlanningSourceMode == PlanningSourceMode.Profile)
            {
                var selectedTrack = SelectedTrackStats ?? ResolveSelectedTrackStats();
                var trackMultipliers = selectedTrack?.GetConditionMultipliers(true);
                double? trackWetMultiplier = selectedTrack != null && selectedTrack.HasWetFuelMultiplier
                    ? (double?)selectedTrack.WetFuelMultiplier
                    : null;
                return trackWetMultiplier ?? trackMultipliers?.WetFactorPercent ?? 90.0;
            }

            if (SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot)
            {
                if (_liveDryFuelAvg > 0 && _liveWetFuelAvg > 0)
                {
                    return (_liveWetFuelAvg / _liveDryFuelAvg) * 100.0;
                }
            }

            return null;
        }
    }

    public bool HasSourceWetFactor => SourceWetFactorPercent.HasValue;

    public string SourceWetFactorDisplay
    {
        get
        {
            var prefix = SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot ? "Live" : "Profile";
            return SourceWetFactorPercent.HasValue ? $"{prefix} wet factor: {SourceWetFactorPercent.Value:0.#}%" : $"{prefix} wet factor unavailable";
        }
    }

    public double ContingencyValue
    {
        get => _contingencyValue;
        set
        {
            if (_contingencyValue != value)
            {
                _contingencyValue = value;
                OnPropertyChanged();
                RequestStrategyRecalc();
                RaisePresetStateChanged();
                MarkPlannerDirty();
            }
        }
    }

    public bool IsContingencyInLaps
    {
        get => _isContingencyInLaps;
        set
        {
            if (_isContingencyInLaps != value)
            {
                _isContingencyInLaps = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsContingencyLitres));
                RequestStrategyRecalc();
                RaisePresetStateChanged();
                MarkPlannerDirty();
            }
        }
    }

    public bool IsContingencyLitres
    {
        get => !_isContingencyInLaps;
        set { IsContingencyInLaps = !value; }
    }

    private int _selectedPreRaceMode = (int)PreRaceMode.SingleStop;
    public int SelectedPreRaceMode
    {
        get => _selectedPreRaceMode;
        set
        {
            int normalized = NormalizePitStrategyValue(value);
            if (_selectedPreRaceMode != normalized)
            {
                _selectedPreRaceMode = normalized;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedPreRaceModeText));
                RaisePresetStateChanged();
            }
        }
    }

    public string SelectedPreRaceModeText
    {
        get
        {
            switch ((PreRaceMode)NormalizePitStrategyValue(_selectedPreRaceMode))
            {
                case PreRaceMode.NoStop: return "No Stop";
                case PreRaceMode.SingleStop: return "Single Stop";
                case PreRaceMode.MultiStop: return "Multi Stop";
                default: return "Multi Stop";
            }
        }
    }

    private static int NormalizePitStrategyValue(int raw)
    {
        if (raw == 3) return (int)PreRaceMode.MultiStop;
        return (raw >= 0 && raw <= 2) ? raw : (int)PreRaceMode.MultiStop;
    }

    private void RebuildAvailableCarProfiles()
    {
        // This now provides the full objects to the ComboBox
        AvailableCarProfiles = _plugin.ProfilesViewModel.CarProfiles;
        OnPropertyChanged(nameof(AvailableCarProfiles));
    }

    private void UseProfileFuelPerLap()
    {
        ApplySelectedFuelBasis(FuelChoiceBasis.Average);
    }

    private void UseProfileFuelSave()
    {
        ApplySelectedFuelBasis(FuelChoiceBasis.Eco);
    }

    private void UseProfileFuelMax()
    {
        ApplySelectedFuelBasis(FuelChoiceBasis.Max);
    }
    public double TotalFuelNeeded { get => _totalFuelNeeded; private set { _totalFuelNeeded = value; OnPropertyChanged("TotalFuelNeeded"); } }
    public int RequiredPitStops
    {
        get => _requiredPitStops;
        private set
        {
            _requiredPitStops = value;
            OnPropertyChanged(nameof(RequiredPitStops));
            OnPropertyChanged(nameof(IsPitstopRequired));
        }
    }
    public double PlannerTankBasisLitres { get; private set; }
    public int? LastLapsLappedExpected { get; private set; }
    public string StintBreakdown { get => _stintBreakdown; private set { _stintBreakdown = value; OnPropertyChanged("StintBreakdown"); } }
    public int StopsSaved { get => _stopsSaved; private set { _stopsSaved = value; OnPropertyChanged("StopsSaved"); } }
    public string TotalTimeDifference { get => _totalTimeDifference; private set { _totalTimeDifference = value; OnPropertyChanged("TotalTimeDifference"); } }
    public string ExtraTimeAfterLeader { get => _extraTimeAfterLeader; private set { _extraTimeAfterLeader = value; OnPropertyChanged("ExtraTimeAfterLeader"); } }
    public double StrategyLeaderExtraSecondsAfterZero
    {
        get => _strategyLeaderExtraSecondsAfterZero;
        private set { _strategyLeaderExtraSecondsAfterZero = value; OnPropertyChanged(); }
    }
    public double StrategyDriverExtraSecondsAfterZero
    {
        get => _strategyDriverExtraSecondsAfterZero;
        private set { _strategyDriverExtraSecondsAfterZero = value; OnPropertyChanged(); }
    }
    public double FirstStintFuel { get => _firstStintFuel; private set { _firstStintFuel = value; OnPropertyChanged("FirstStintFuel"); } }
    public double PlannerNextAddLitres { get => _plannerNextAddLitres; private set { _plannerNextAddLitres = value; OnPropertyChanged("PlannerNextAddLitres"); } }
    public string ValidationMessage
    {
        get => _validationMessage;
        private set
        {
            if (_validationMessage != value)
            {
                _validationMessage = value;
                if (!string.IsNullOrWhiteSpace(value))
                {
                    SimHub.Logging.Current.Info(
                        $"[LalaPlugin:Strategy] Calculation validation failed: reason={value} basis={SelectedRaceBasisMode} length={EffectiveRaceLength:F3} tank={PlannerTankBasisLitres:F2}.");
                }
                OnPropertyChanged("ValidationMessage");
                OnPropertyChanged("IsValidationMessageVisible");
            }
        }
    }
    public double FirstStopTimeLoss { get => _firstStopTimeLoss; private set { _firstStopTimeLoss = value; OnPropertyChanged(); } }
    public bool IsPitstopRequired => RequiredPitStops > 0;
    public string AvgDeltaToLdrValue { get; private set; }
    public string AvgDeltaToPbValue { get; private set; }
    public bool IsValidationMessageVisible => !string.IsNullOrEmpty(ValidationMessage);
    public event PropertyChangedEventHandler PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null) => this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    // --- DEBUG: what the plugin *actually* pushed to the UI ---
    private string _seenCarName = "—";
    public string SeenCarName
    {
        get => _seenCarName;
        private set { if (_seenCarName != value) { _seenCarName = value; OnPropertyChanged(nameof(SeenCarName)); } }
    }

    private string _seenTrackName = "—";
    public string SeenTrackName
    {
        get => _seenTrackName;
        private set { if (_seenTrackName != value) { _seenTrackName = value; OnPropertyChanged(nameof(SeenTrackName)); } }
    }

    private string _liveSessionHeader = "LIVE SESSION (no live data)";
    public string LiveSessionHeader
    {
        get => _liveSessionHeader;
        private set
        {
            if (_liveSessionHeader != value)
            {
                _liveSessionHeader = value;
                OnPropertyChanged(nameof(LiveSessionHeader));
            }
        }
    }

    private string _liveStatusSummary = "LIVE | Waiting for session data";
    public string LiveStatusSummary
    {
        get => _liveStatusSummary;
        private set { if (_liveStatusSummary != value) { _liveStatusSummary = value; OnPropertyChanged(); } }
    }

    private string _liveStatusRemainingTime = "--:--";
    public string LiveStatusRemainingTime
    {
        get => _liveStatusRemainingTime;
        private set { if (_liveStatusRemainingTime != value) { _liveStatusRemainingTime = value; OnPropertyChanged(); } }
    }

    // Presentation only: consumes the existing session identity/state and direct telemetry timer.
    internal void UpdateLiveStatusBanner(string sessionType, int sessionState, double secondsRemaining)
    {
        if (!IsLiveSessionActive)
        {
            LiveStatusSummary = "LIVE | Waiting for session data";
            LiveStatusRemainingTime = "--:--";
            return;
        }

        string normalized = string.IsNullOrWhiteSpace(sessionType) ? string.Empty : sessionType.Trim();
        string typeLabel;
        if (string.Equals(normalized, "Warmup", StringComparison.OrdinalIgnoreCase)) typeLabel = "Warm-up";
        else if (string.Equals(normalized, "Practice", StringComparison.OrdinalIgnoreCase)) typeLabel = "Practice";
        else if (string.Equals(normalized, "Lone Qualify", StringComparison.OrdinalIgnoreCase)) typeLabel = "Lone Qualifying";
        else if (string.Equals(normalized, "Open Qualify", StringComparison.OrdinalIgnoreCase)) typeLabel = "Open Qualifying";
        else if (string.Equals(normalized, "Race", StringComparison.OrdinalIgnoreCase)) typeLabel = sessionState >= 5 ? "Race Finished" : "Race";
        else typeLabel = string.Empty;

        if (string.IsNullOrEmpty(typeLabel))
        {
            LiveStatusSummary = "LIVE | Waiting for session data";
            LiveStatusRemainingTime = "--:--";
            return;
        }

        string car = string.IsNullOrWhiteSpace(LiveCarName) || LiveCarName == "-" ? "Car unavailable" : LiveCarName;
        string track = string.IsNullOrWhiteSpace(LiveTrackName) || LiveTrackName == "-" ? "Track unavailable" : LiveTrackName;
        LiveStatusSummary = $"LIVE | {car} | {track} | {typeLabel}";

        if (typeLabel == "Race Finished")
        {
            LiveStatusRemainingTime = "00:00";
        }
        else if (double.IsNaN(secondsRemaining) || double.IsInfinity(secondsRemaining) || secondsRemaining < 0.0 || secondsRemaining > TimeSpan.MaxValue.TotalSeconds)
        {
            LiveStatusRemainingTime = "--:--";
        }
        else
        {
            TimeSpan remaining = TimeSpan.FromSeconds(Math.Floor(secondsRemaining));
            LiveStatusRemainingTime = remaining.TotalHours >= 1.0
                ? string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}", (long)Math.Floor(remaining.TotalHours), remaining.Minutes, remaining.Seconds)
                : remaining.ToString(@"mm\:ss", CultureInfo.InvariantCulture);
        }
    }

    private string _seenSessionSummary = "No Live Data";
    public string SeenSessionSummary
    {
        get => _seenSessionSummary;
        private set { if (_seenSessionSummary != value) { _seenSessionSummary = value; OnPropertyChanged(nameof(SeenSessionSummary)); } }
    }

    // Call this whenever LalaLaunch updates its LiveFuelPerLap so the UI can enable/disable the Live button.
    public void OnLiveFuelPerLapUpdated()
    {
        OnPropertyChanged(nameof(IsLiveFuelPerLapAvailable));
        UpdateLiveFuelChoiceDisplays();
    }
    private void UseLiveFuelPerLap()
    {
        ApplySelectedFuelBasis(FuelChoiceBasis.Average);
    }

    private void ApplySelectedFuelBasis(FuelChoiceBasis basis)
    {
        _selectedFuelChoiceBasis = basis;
        RaiseFuelChoiceIndicators();
        var resolved = ResolveFuelChoice(basis);
        if (!resolved.value.HasValue || !(resolved.value.Value > 0.0)) return;
        ApplySourceUpdate(() =>
        {
            FuelPerLap = resolved.value.Value;
            FuelPerLapText = resolved.value.Value.ToString("0.00", CultureInfo.InvariantCulture);
            IsFuelPerLapManual = false;
            FuelPerLapSourceInfo = resolved.source;
        });
        RequestStrategyRecalc();
    }

    private void ResetStrategyInputs(bool preserveMaxFuel = false, bool preserveRaceDuration = false, bool preservePreRaceMode = false)
    {
        // Reset race-specific parameters to sensible defaults
        if (!preserveRaceDuration)
        {
            bool previousRaceBasisPlannerTouchSuppression = _suppressRaceBasisPlannerTouch;
            _suppressRaceBasisPlannerTouch = true;
            try
            {
                SetRaceBasisMode(RaceBasisMode.TimeLimited, markUserTouched: false);
                this.RaceLaps = 20;
                this.RaceMinutes = 40;
            }
            finally
            {
                _suppressRaceBasisPlannerTouch = previousRaceBasisPlannerTouchSuppression;
            }
        }
        if (!preservePreRaceMode)
        {
            this.SelectedPreRaceMode = (int)PreRaceMode.SingleStop;
        }

        // Smartly default Max Fuel: use the profile base tank (or default).
        if (!preserveMaxFuel && SelectedPlanningMode == PlanningMode.Manual)
            this.MaxFuelOverride = GetProfileBaseTankLitresOrDefault();

        var nowUtc = DateTime.UtcNow;
        if ((nowUtc - _lastStrategyResetLogUtc) > TimeSpan.FromSeconds(1))
        {
            SimHub.Logging.Current.Info("[LalaPlugin:Fuel Burn] Strategy reset – defaults applied.");
            _lastStrategyResetLogUtc = nowUtc;
        }
    }

    private void SavePlannerDataToProfile()
    {
        // Strategy planner ownership: Save All always targets planner-selected profile+track.
        var targetProfile = _selectedCarProfile;
        var selectedTs = ResolveSelectedTrackStats();

        // Guard: planner selection must resolve to a real profile+track target.
        if (targetProfile == null || string.IsNullOrEmpty(_selectedTrack))
        {
            MessageBox.Show("Please select a car and track profile first.", "No Profile Selected",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        string keyToSave = selectedTs?.Key ?? _selectedTrack;
        string nameToSave = selectedTs?.DisplayName ?? _selectedTrack;

        // Missing planner-track key: block save rather than falling back to live identity.
        if (selectedTs == null || string.IsNullOrWhiteSpace(selectedTs.Key))
        {
            MessageBox.Show(
                "This track doesn’t exist in the selected profile. Create it on the Profiles tab or start a live session first.",
                "Missing track key", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // 4) Ensure the record we’re saving into
        var trackRecord = targetProfile.EnsureTrack(keyToSave, nameToSave);

        // 5) Save remaining car-level settings
        targetProfile.PreRaceMode = NormalizePitStrategyValue(this.SelectedPreRaceMode);
        targetProfile.TireChangeTime = this.TireChangeTime;

        bool saveWet = IsWet || (IsPlanningSourceLiveSnapshot && _liveWeatherIsWet == true);
        bool saveDry = !saveWet;

        var profileCondition = targetProfile.GetConditionMultipliers(saveWet);
        profileCondition.FormationLapBurnLiters = this.FormationLapFuelLiters;

        // 6) Save track-specific settings
        var lapTimeMs = trackRecord.LapTimeStringToMilliseconds(EstimatedLapTime);
        double.TryParse(FuelPerLapText.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double fuelVal);
        bool fuelStamped = false;

        if (saveDry)
        {
            if (lapTimeMs.HasValue) trackRecord.AvgLapTimeDry = lapTimeMs;
            if (fuelVal > 0)
            {
                trackRecord.AvgFuelPerLapDry = fuelVal;
                fuelStamped = true;
            }
        }
        else // Wet
        {
            if (lapTimeMs.HasValue) trackRecord.AvgLapTimeWet = lapTimeMs;
            if (fuelVal > 0)
            {
                trackRecord.AvgFuelPerLapWet = fuelVal;
                fuelStamped = true;
            }
        }

        if (SelectedPlanningMode == PlanningMode.Live && saveWet)
        {
            if (_liveWetFuelAvg > 0)
            {
                trackRecord.AvgFuelPerLapWet = _liveWetFuelAvg;
                fuelStamped = true;
            }

            if (_liveWetFuelMin > 0) trackRecord.MinFuelPerLapWet = _liveWetFuelMin;
            if (_liveWetFuelMax > 0) trackRecord.MaxFuelPerLapWet = _liveWetFuelMax;
            if (_liveWetSamples > 0) trackRecord.WetFuelSampleCount = _liveWetSamples;
        }
        else if (SelectedPlanningMode == PlanningMode.Live)
        {
            if (_liveDryFuelAvg > 0)
            {
                trackRecord.AvgFuelPerLapDry = _liveDryFuelAvg;
                fuelStamped = true;
            }

            if (_liveDryFuelMin > 0) trackRecord.MinFuelPerLapDry = _liveDryFuelMin;
            if (_liveDryFuelMax > 0) trackRecord.MaxFuelPerLapDry = _liveDryFuelMax;
            if (_liveDrySamples > 0) trackRecord.DryFuelSampleCount = _liveDrySamples;
        }

        if (fuelStamped)
        {
            var source = IsLiveSessionActive ? "Telemetry" : "Planner save";
            if (saveWet)
            {
                trackRecord.MarkFuelUpdatedWet(source);
            }
            else
            {
                trackRecord.MarkFuelUpdatedDry(source);
            }
        }

        double existingPitLossSec = trackRecord.PitLaneLossSeconds ?? 0.0;
        bool pitLossChanged = Math.Abs(existingPitLossSec - this.PitLaneTimeLoss) > 0.0005;
        if (pitLossChanged)
        {
            trackRecord.PitLaneLossSeconds = this.PitLaneTimeLoss;
            trackRecord.PitLaneLossSource = "manual";
            trackRecord.PitLaneLossLearningMode = "manual";
        }

        if (IsPersonalBestAvailable && _loadedBestLapTimeSeconds > 0)
        {
            int pbMs = (int)(_loadedBestLapTimeSeconds * 1000);
            if (saveWet)
                trackRecord.BestLapMsWet = pbMs;
            else
                trackRecord.BestLapMsDry = pbMs;
        }

        var trackCondition = trackRecord.GetConditionMultipliers(saveWet);
        trackCondition.FormationLapBurnLiters = this.FormationLapFuelLiters;
        if (saveWet)
        {
            trackCondition.WetFactorPercent = this.WetFactorPercent;
        }

        trackRecord.FuelContingencyValue = this.ContingencyValue;
        trackRecord.IsContingencyInLaps = this.IsContingencyInLaps;
        trackRecord.WetFuelMultiplier = this.WetFactorPercent;
        trackRecord.RacePaceDeltaSeconds = GetPersistedRacePaceDeltaSeconds();

        // 7) Persist + refresh dependent UI
        _plugin.ProfilesViewModel.SaveProfiles();
        _plugin.ProfilesViewModel.RefreshTracksForSelectedProfile();
        LoadProfileData(); // refresh ProfileAvg labels/sources

        MessageBox.Show(
            $"All planner settings have been saved to the '{targetProfile.ProfileName}' profile for the track '{trackRecord.DisplayName}'.",
            "Planner Data Saved", MessageBoxButton.OK, MessageBoxImage.Information);

        ResetPlannerDirty();

    }

    public void ReloadPresetsFromDisk()
    {
        InitPresets();
    }

    private void InitPresets()
    {
        try
        {
            var loaded = LaunchPlugin.RacePresetStore.LoadAll() ?? new List<RacePreset>();
            ReplacePresetCollection(loaded);

            // Do NOT auto-select anything on load.
            // Leave both selection and applied preset null until the user picks one.
            _selectedPreset = null;
            _appliedPreset = null;

            OnPropertyChanged(nameof(AvailablePresets));
            OnPropertyChanged(nameof(SelectedPreset));
            OnPropertyChanged(nameof(HasSelectedPreset));
            RaiseRaceBasisStateChanged(includeOwner: false);
            RequestStrategyRecalc();
        }
        catch (Exception ex)
        {
            SimHub.Logging.Current.Error("[LalaPlugin:Fuel Burn] InitPresets: " + ex.Message);
            ReplacePresetCollection(Array.Empty<RacePreset>());
            _selectedPreset = null;
            _appliedPreset = null;
            OnPropertyChanged(nameof(AvailablePresets));
            OnPropertyChanged(nameof(SelectedPreset));
            OnPropertyChanged(nameof(HasSelectedPreset));
            RaiseRaceBasisStateChanged(includeOwner: false);
            RequestStrategyRecalc();
        }
    }

    private ObservableCollection<RacePreset> PresetList => _availablePresets ?? (_availablePresets = new ObservableCollection<RacePreset>());

    private void ReplacePresetCollection(IEnumerable<RacePreset> presets)
    {
        if (_availablePresets == null)
        {
            _availablePresets = new ObservableCollection<RacePreset>();
        }
        else
        {
            _availablePresets.Clear();
        }

        foreach (var preset in presets ?? Array.Empty<RacePreset>())
        {
            if (preset == null)
            {
                continue;
            }

            _availablePresets.Add(preset);
        }
    }

    private static void CopyPresetValues(RacePreset source, RacePreset target)
    {
        if (source == null || target == null) return;

        target.Type = source.Type;
        target.RaceMinutes = source.RaceMinutes;
        target.RaceLaps = source.RaceLaps;
        target.PreRaceMode = NormalizePitStrategyValue(source.PreRaceMode);
        target.PitServiceRegulation = PitServiceTimeModel.NormalizeRegulation(source.PitServiceRegulation);
        target.TyreStopExpected = source.ResolvedTyreStopExpected;
        target.TireChangeTimeSec = source.TireChangeTimeSec;
        target.MaxFuelPercent = source.MaxFuelPercent;
        target.LegacyMaxFuelLitres = source.LegacyMaxFuelLitres;
        target.ContingencyInLaps = source.ContingencyInLaps;
        target.ContingencyValue = source.ContingencyValue;
    }

    private static RacePreset ClonePreset(RacePreset source)
    {
        if (source == null) return null;

        return new RacePreset
        {
            Name = source.Name,
            Type = source.Type,
            RaceMinutes = source.RaceMinutes,
            RaceLaps = source.RaceLaps,
            PreRaceMode = NormalizePitStrategyValue(source.PreRaceMode),
            PitServiceRegulation = PitServiceTimeModel.NormalizeRegulation(source.PitServiceRegulation),
            TyreStopExpected = source.ResolvedTyreStopExpected,
            TireChangeTimeSec = source.TireChangeTimeSec,
            MaxFuelPercent = source.MaxFuelPercent,
            LegacyMaxFuelLitres = source.LegacyMaxFuelLitres,
            ContingencyInLaps = source.ContingencyInLaps,
            ContingencyValue = source.ContingencyValue
        };
    }

    private RacePreset FindPresetByName(string name, RacePreset ignore = null)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;

        return PresetList.FirstOrDefault(x => !ReferenceEquals(x, ignore)
            && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    private string GetUniquePresetName(string baseName, RacePreset ignore = null)
    {
        var seed = string.IsNullOrWhiteSpace(baseName) ? "Preset" : baseName.Trim();
        var candidate = seed;
        var i = 1;

        while (FindPresetByName(candidate, ignore) != null)
        {
            i++;
            candidate = $"{seed} {i}";
        }

        return candidate;
    }

    private RacePreset CreateOrUpdatePreset(RacePreset template, string originalName, bool allowOverwrite, bool forceUniqueName)
    {
        if (template == null || string.IsNullOrWhiteSpace(template.Name))
            throw new ArgumentException("Preset must include a name.", nameof(template));

        var requestedName = template.Name.Trim();
        var list = PresetList;

        var target = FindPresetByName(originalName);
        if (target == null)
        {
            target = FindPresetByName(requestedName);
        }

        var finalName = forceUniqueName ? GetUniquePresetName(requestedName, target) : requestedName;
        var conflict = FindPresetByName(finalName, target);

        if (conflict != null && !allowOverwrite)
        {
            throw new InvalidOperationException("A preset with that name already exists.");
        }

        if (conflict != null)
        {
            target = conflict;
        }

        if (target == null)
        {
            target = new RacePreset();
            list.Add(target);
        }

        CopyPresetValues(template, target);
        target.Name = finalName;

        return target;
    }

    private RacePreset ResolveSelection(RacePreset desired)
    {
        if (desired != null && PresetList.Contains(desired))
            return desired;

        return desired == null ? null : PresetList.FirstOrDefault();
    }

    private RacePreset ResolveAppliedPreset(RacePreset desired)
    {
        if (desired != null && PresetList.Contains(desired))
            return desired;

        return null;
    }

    private void CommitPresetChanges(RacePreset preferredSelection, bool reapplyAppliedPreset)
    {
        LaunchPlugin.RacePresetStore.SaveAll(PresetList.ToList());

        var previousApplied = _appliedPreset;
        _selectedPreset = ResolveSelection(preferredSelection ?? _selectedPreset);
        _appliedPreset = ResolveAppliedPreset(_appliedPreset);

        OnPropertyChanged(nameof(AvailablePresets));
        OnPropertyChanged(nameof(SelectedPreset));
        OnPropertyChanged(nameof(HasSelectedPreset));

        if (reapplyAppliedPreset && _appliedPreset != null)
        {
            ApplyPresetValues(_appliedPreset, activatePresetOwner: ShouldActivatePresetOwnerForPresetApply());
        }
        else
        {
            RaiseRaceBasisStateChanged(includeOwner: false);
            if (!ReferenceEquals(previousApplied, _appliedPreset))
            {
                RequestStrategyRecalc();
            }
        }
    }

    private RacePreset BuildPresetFromCurrentState(string name)
    {
        if (!TryGetEffectiveRaceBasis(out bool isTimeLimitedEffective, out double raceLengthEffective) || raceLengthEffective <= 0.0)
        {
            throw new InvalidOperationException("Cannot save preset: no valid effective race basis.");
        }

        int roundedLength = (int)Math.Round(Math.Max(0.0, raceLengthEffective), MidpointRounding.AwayFromZero);
        return new RacePreset
        {
            Name = name,
            Type = isTimeLimitedEffective ? RacePresetType.TimeLimited : RacePresetType.LapLimited,
            RaceMinutes = isTimeLimitedEffective ? (int?)roundedLength : null,
            RaceLaps = isTimeLimitedEffective ? null : (int?)roundedLength,

            PreRaceMode = NormalizePitStrategyValue(SelectedPreRaceMode),
            PitServiceRegulation = SelectedPitServiceRegulation,
            TyreStopExpected = StrategyTyresExpected,
            MaxFuelPercent = ConvertMaxFuelOverrideToPercent(MaxFuelOverride),
            LegacyMaxFuelLitres = null,

            ContingencyInLaps = IsContingencyInLaps,
            ContingencyValue = ContingencyValue
        };
    }

    private RacePreset BuildDefaultPresetTemplate()
    {
        return new RacePreset
        {
            Name = "New Preset",
            Type = RacePresetType.TimeLimited,
            RaceLaps = null,
            RaceMinutes = 40,
            PreRaceMode = (int)PreRaceMode.SingleStop,
            PitServiceRegulation = PitServiceRegulation.DefaultSequential,
            TyreStopExpected = true,
            MaxFuelPercent = 100,
            LegacyMaxFuelLitres = null,
            ContingencyInLaps = true,
            ContingencyValue = 1
        };
    }

    public RacePreset CreatePresetFromDefaults()
    {
        var template = BuildDefaultPresetTemplate();
        var preset = CreateOrUpdatePreset(template, originalName: null, allowOverwrite: false, forceUniqueName: true);

        CommitPresetChanges(preferredSelection: preset, reapplyAppliedPreset: false);
        return preset;
    }

    public RacePreset SavePresetEdits(string originalName, RacePreset updated)
    {
        if (updated == null || string.IsNullOrWhiteSpace(updated.Name)) return null;

        var template = ClonePreset(updated);
        var preset = CreateOrUpdatePreset(template, originalName, allowOverwrite: false, forceUniqueName: string.IsNullOrWhiteSpace(originalName));

        var keepSelection = ReferenceEquals(_selectedPreset, preset)
            || (!string.IsNullOrWhiteSpace(originalName)
                && _selectedPreset != null
                && string.Equals(_selectedPreset.Name, originalName, StringComparison.OrdinalIgnoreCase));
        var wasApplied = ReferenceEquals(_appliedPreset, preset);

        CommitPresetChanges(preferredSelection: keepSelection ? preset : null, reapplyAppliedPreset: wasApplied);
        return preset;
    }

    public RacePreset SaveCurrentAsPreset(string name, bool overwriteIfExists)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Preset name cannot be empty.", nameof(name));
        try
        {
            var template = BuildPresetFromCurrentState(name);
            var preset = CreateOrUpdatePreset(template, originalName: null, allowOverwrite: overwriteIfExists, forceUniqueName: !overwriteIfExists);

            CommitPresetChanges(preferredSelection: preset, reapplyAppliedPreset: false);
            return preset;
        }
        catch (InvalidOperationException ex)
        {
            SimHub.Logging.Current.Warn("[LalaPlugin:Fuel Burn] SaveCurrentAsPreset blocked: " + ex.Message);
            MessageBox.Show(ex.Message, "Save Preset", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
    }

    public void DeletePreset(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        var match = FindPresetByName(name);
        if (match == null) return;

        PresetList.Remove(match);
        var preferSelection = ReferenceEquals(_selectedPreset, match) ? PresetList.FirstOrDefault() : null;

        CommitPresetChanges(preferredSelection: preferSelection, reapplyAppliedPreset: false);
    }

    public void RenamePreset(string oldName, string newName)
    {
        if (string.IsNullOrWhiteSpace(oldName) || string.IsNullOrWhiteSpace(newName)) return;

        var match = FindPresetByName(oldName);
        if (match == null) return;

        if (FindPresetByName(newName, match) != null)
            throw new InvalidOperationException("A preset with that name already exists.");

        match.Name = newName.Trim();

        CommitPresetChanges(preferredSelection: match, reapplyAppliedPreset: ReferenceEquals(_appliedPreset, match));
    }

    // Unique id to make sure the UI and the engine are the same instance
    public string InstanceTag { get; } = Guid.NewGuid().ToString("N").Substring(0, 6);

    public FuelCalcs(LalaLaunch plugin)
    {
        _plugin = plugin;
        RebuildAvailableCarProfiles();

        ResetLiveSnapshotGuards();
        UpdateLiveFuelChoiceDisplays();

        UseLiveLapPaceCommand = new RelayCommand(_ => UseLiveLapPace(),_ => IsLiveLapPaceAvailable);
        UseLiveFuelPerLapCommand = new RelayCommand(_ => UseLiveFuelPerLap(), _ => IsLiveFuelPerLapAvailable);
        UseLiveFuelSaveCommand = new RelayCommand(_ => UseLiveFuelSave(), _ => IsLiveFuelSaveAvailable);
        LoadProfileLapTimeCommand = new RelayCommand(_ => LoadProfileLapTime(),_ => SelectedCarProfile != null && !string.IsNullOrEmpty(SelectedTrack));
        UseProfileFuelPerLapCommand = new RelayCommand(_ => UseProfileFuelPerLap(), _ => HasProfileFuelPerLap);
        UseProfileFuelSaveCommand = new RelayCommand(_ => UseProfileFuelSave(), _ => IsProfileFuelSaveAvailable);
        UseProfileFuelMaxCommand = new RelayCommand(_ => UseProfileFuelMax(), _ => IsProfileFuelMaxAvailable);
        UseMaxFuelPerLapCommand = new RelayCommand(_ => UseMaxFuelPerLap(), _ => IsMaxFuelAvailable);
        RefreshLiveSnapshotCommand = new RelayCommand(_ => RefreshLiveSnapshot());
        RefreshPlannerViewCommand = new RelayCommand(_ => RefreshPlannerView());
        ResetEstimatedLapTimeToSourceCommand = new RelayCommand(_ => ResetEstimatedLapTimeToSource());
        ResetFuelPerLapToSourceCommand = new RelayCommand(_ => ResetFuelPerLapToSource());
        ApplySourceWetFactorCommand = new RelayCommand(_ => ApplySourceWetFactorFromSource(), _ => HasSourceWetFactor);

        ApplyPresetCommand = new RelayCommand(o => ApplySelectedPreset(activatePresetOwner: ShouldActivatePresetOwnerForPresetApply()), o => HasSelectedPreset);
        ClearPresetCommand = new RelayCommand(o => ClearAppliedPreset());

        InitPresets();  // populate AvailablePresets + default SelectedPreset

        _plugin.ProfilesViewModel.CarProfiles.CollectionChanged += (s, e) =>
        {
            OnPropertyChanged(nameof(AvailableCarProfiles));
        };
        SavePlannerDataToProfileCommand = new RelayCommand(
            _ => SavePlannerDataToProfile(),
            _ => _selectedCarProfile != null && !string.IsNullOrEmpty(_selectedTrack)
        );
        SetUIDefaults();
        UpdateTrackConditionModeLabel();
        CalculateStrategy();
    }

    private void ResetLiveSnapshotGuards()
    {
        // Refuel-condition timings are reset early so bindings never see stale values
        ConditionRefuelBaseSeconds = 0;
        ConditionRefuelSecondsPerLiter = 0;
        ConditionRefuelSecondsPerSquare = 0;
        _isRefreshingConditionParameters = false;
    }

    public void RefreshLiveSnapshot()
    {
        SimHub.Logging.Current.Info("[LalaPlugin:Strategy] RefreshLiveSnapshot requested.");
        ApplyPlanningSourceToAutoFields(applyLapTime: false, applyFuel: true);
        CalculateStrategy();
    }

    private void ResetEstimatedLapTimeToSource()
    {
        IsEstimatedLapTimeManual = false;
        ApplyPlanningSourceToAutoFields(applyLapTime: true, applyFuel: false);
    }

    private void ResetFuelPerLapToSource()
    {
        IsFuelPerLapManual = false;
        ApplyPlanningSourceToAutoFields(applyLapTime: false, applyFuel: true);
    }

    public void ResetPlannerManualOverrides()
    {
        IsEstimatedLapTimeManual = false;
        IsFuelPerLapManual = false;
        ClearManualLeaderDeltaOverride();
        ApplyPlanningSourceToAutoFields(applyLapTime: true, applyFuel: true);
    }

    private void ApplySourceUpdate(Action updateAction)
    {
        var previous = _suppressManualOverrideTracking;
        _suppressManualOverrideTracking = true;
        try
        {
            updateAction?.Invoke();
        }
        finally
        {
            _suppressManualOverrideTracking = previous;
        }
    }

    private void ApplyPlanningSourceToAutoFields(bool applyLapTime = true, bool applyFuel = true)
    {
        if (_isApplyingPlanningSourceUpdates)
        {
            return;
        }

        _isApplyingPlanningSourceUpdates = true;

        try
        {
            if (applyLapTime && !IsEstimatedLapTimeManual)
            {
                TimeSpan? lap = null;
                bool isLiveLap = false;

                string lapSource = null;

                if (SelectedPlanningSourceMode == PlanningSourceMode.Profile)
                {
                    lap = GetProfileLapTimeForCondition(IsWet, out lapSource);
                }
                else if (SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot)
                {
                    // Lap time follows pace availability, not fuel readiness
                    if (IsLiveSessionActive && IsLiveLapPaceAvailable)
                    {
                        lap = GetLiveAverageLapTimeSnapshot();
                        lapSource = "Live avg";
                        isLiveLap = true;
                    }
                    else
                    {
                        lap = GetProfileLapTimeForCondition(IsWet, out lapSource);
                    }
                }

                if (lap.HasValue)
                {
                    double currentLapSeconds = ParseLapTime(EstimatedLapTime);
                    double nextLapSeconds = lap.Value.TotalSeconds;
                    bool shouldApply = true;

                    if (SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot
                        && isLiveLap
                        && currentLapSeconds > 0.0
                        && Math.Abs(nextLapSeconds - currentLapSeconds) < LiveLapTimeDeadbandSeconds)
                    {
                        shouldApply = false;
                    }

                    if (shouldApply)
                    {
                        ApplySourceUpdate(() =>
                        {
                            EstimatedLapTime = lap.Value.ToString("m\\:ss\\.fff");
                            IsEstimatedLapTimeManual = false;
                            LapTimeSourceInfo = isLiveLap
                                ? FormatConditionSourceLabel("Live avg")
                                : (lapSource ?? FormatConditionSourceLabel("Profile avg"));
                        });
                    }
                }
                else if (SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot
                    && !IsEstimatedLapTimeManual
                    && (LapTimeSourceInfo?.IndexOf("Live", StringComparison.OrdinalIgnoreCase) >= 0
                        || string.Equals(LapTimeSourceInfo, "SimHub est", StringComparison.OrdinalIgnoreCase)))
                {
                    ApplySourceUpdate(() =>
                    {
                        EstimatedLapTime = string.Empty;
                        LapTimeSourceInfo = "Waiting for live pace or profile data";
                    });
                }
            }

            if (applyFuel && !IsFuelPerLapManual)
            {
                var effectiveFuel = ResolveFuelChoice(_selectedFuelChoiceBasis);
                if (effectiveFuel.value.HasValue && effectiveFuel.value.Value > 0.0)
                {
                    string nextFuelSourceInfo = effectiveFuel.source;

                    bool shouldApplyFuelValue = true;
                    if (SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot
                        && nextFuelSourceInfo?.IndexOf("Live", StringComparison.OrdinalIgnoreCase) >= 0
                        && FuelPerLap > 0.0
                        && Math.Abs(effectiveFuel.value.Value - FuelPerLap) < LiveFuelPerLapDeadband)
                    {
                        shouldApplyFuelValue = false;
                    }

                    bool shouldApplyFuelSource = !string.Equals(FuelPerLapSourceInfo, nextFuelSourceInfo, StringComparison.Ordinal);
                    if (shouldApplyFuelValue || shouldApplyFuelSource)
                    {
                        ApplySourceUpdate(() =>
                        {
                            if (shouldApplyFuelValue)
                            {
                                FuelPerLap = effectiveFuel.value.Value;
                                _suppressFuelTextSync = true;
                                try
                                {
                                    FuelPerLapText = effectiveFuel.value.Value.ToString("0.00", CultureInfo.InvariantCulture);
                                }
                                finally
                                {
                                    _suppressFuelTextSync = false;
                                }
                            }

                            IsFuelPerLapManual = false;
                            FuelPerLapSourceInfo = nextFuelSourceInfo;
                        });
                    }
                }
                else
                {
                    IsFuelPerLapManual = false;
                    ApplySourceUpdate(() =>
                    {
                        FuelPerLap = 0.0;
                        FuelPerLapText = string.Empty;
                        FuelPerLapSourceInfo = SelectedPlanningSourceMode == PlanningSourceMode.Profile
                            ? "Waiting for profile fuel data"
                            : "Waiting for live or profile fuel data";
                    });
                }
            }
        }
        finally
        {
            _isApplyingPlanningSourceUpdates = false;
        }
    }

    private TimeSpan? GetProfileAverageLapTimeForCurrentCondition()
    {
        return GetProfileLapTimeForCondition(IsWet, out _);
    }

    private TimeSpan? GetLiveAverageLapTimeSnapshot()
    {
        if (_liveAvgLapSeconds > 0 && IsLiveLapPaceAvailable)
        {
            return TimeSpan.FromSeconds(_liveAvgLapSeconds);
        }

        return null;
    }

    private TimeSpan? GetSimHubEstimatedLapTime()
    {
        if (!IsPlannerLiveContextActiveForSimHubFallback())
        {
            return null;
        }

        var pluginManager = _plugin?.PluginManager;
        if (pluginManager == null)
        {
            return null;
        }

        double estLapSeconds = SafeReadDouble(
            pluginManager,
            "DataCorePlugin.GameRawData.SessionData.DriverInfo.DriverCarEstLapTime",
            0.0);

        if (double.IsNaN(estLapSeconds) || double.IsInfinity(estLapSeconds) || estLapSeconds <= 0.0)
        {
            return null;
        }

        return TimeSpan.FromSeconds(estLapSeconds);
    }

    private double? GetSimHubComputedFuelPerLap()
    {
        if (!IsPlannerLiveContextActiveForSimHubFallback())
        {
            return null;
        }

        var pluginManager = _plugin?.PluginManager;
        if (pluginManager == null)
        {
            return null;
        }

        double simFuelPerLap = SafeReadDouble(pluginManager, "DataCorePlugin.Computed.Fuel_LitersPerLap", 0.0);
        if (double.IsNaN(simFuelPerLap) || double.IsInfinity(simFuelPerLap) || simFuelPerLap <= 0.0)
        {
            return null;
        }

        return simFuelPerLap;
    }

    private bool IsPlannerLiveContextActiveForSimHubFallback()
    {
        string selectedCar = (SelectedCarProfile?.ProfileName ?? string.Empty).Trim();
        string selectedTrack = (SelectedTrackStats?.Key ?? SelectedTrack ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(selectedCar) || string.IsNullOrWhiteSpace(selectedTrack))
        {
            return false;
        }

        bool activeContextReady = IsLiveSessionActive
            && !string.IsNullOrWhiteSpace(_activeLiveCarKey)
            && !string.IsNullOrWhiteSpace(_activeLiveTrackKey);
        if (activeContextReady)
        {
            return string.Equals(selectedCar, _activeLiveCarKey.Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(selectedTrack, _activeLiveTrackKey.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        bool pendingContextReady = _isApplyingLiveSessionSelection
            && !string.IsNullOrWhiteSpace(_pendingLiveCarKey)
            && !string.IsNullOrWhiteSpace(_pendingLiveTrackKey);
        if (pendingContextReady)
        {
            return string.Equals(selectedCar, _pendingLiveCarKey.Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(selectedTrack, _pendingLiveTrackKey.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    private double ResolveDryEquivalentFuelBasis(double activeFuelPerLap)
    {
        if (!(activeFuelPerLap > 0.0))
        {
            return 0.0;
        }

        if (!IsWet)
        {
            return activeFuelPerLap;
        }

        double factor = WetFactorPercent / 100.0;
        if (factor > 0.0)
        {
            return activeFuelPerLap / factor;
        }

        return activeFuelPerLap;
    }

    private double? GetProfileAverageFuelPerLapForCurrentCondition()
    {
        return TryGetProfileFuelForCondition(IsWet, out var fuel, out _) ? fuel : (double?)null;
    }

    private bool TryGetProfileFuelForCondition(bool isWet, out double fuelPerLap, out string sourceLabel)
    {
        fuelPerLap = 0.0;
        sourceLabel = null;

        var ts = SelectedTrackStats;
        if (ts == null)
        {
            return false;
        }

        var dryFuel = ts.AvgFuelPerLapDry;
        var wetFuel = ts.AvgFuelPerLapWet;

        if (!isWet && dryFuel.HasValue && dryFuel.Value > 0)
        {
            fuelPerLap = dryFuel.Value;
            sourceLabel = "Profile avg (dry)";
            return true;
        }

        if (isWet && wetFuel.HasValue && wetFuel.Value > 0)
        {
            fuelPerLap = wetFuel.Value;
            sourceLabel = "Profile avg (wet)";
            return true;
        }

        if (isWet && dryFuel.HasValue && dryFuel.Value > 0)
        {
            fuelPerLap = dryFuel.Value * (WetFactorPercent / 100.0);
            sourceLabel = "Profile dry avg × wet factor";
            return true;
        }

        return false;
    }

    public void SetLiveSession(string carName, string trackName, bool forceSnapshotRefresh = false)
    {
        // Always push these UI-bound mutations to the Dispatcher thread
        var disp = System.Windows.Application.Current?.Dispatcher;
        if (disp == null || disp.CheckAccess())
        {
            ApplyLiveSession(carName, trackName, forceSnapshotRefresh);
        }
        else
        {
            disp.Invoke(() => ApplyLiveSession(carName, trackName, forceSnapshotRefresh));
        }
    }

    // Called by the Live button
    // Called by the Live button AND by live auto-updates
    public void UseLiveLapPace()
    {
        if (_liveAvgLapSeconds <= 0) return;

        // Treat this as a controlled source update, not a manual edit
        _isApplyingPlanningSourceUpdates = true;
        try
        {
            double estSeconds = _liveAvgLapSeconds;
            EstimatedLapTime = TimeSpan.FromSeconds(estSeconds).ToString(@"m\:ss\.fff");

            // This is explicitly “live average”, not manual
            LapTimeSourceInfo = FormatConditionSourceLabel("Live avg");
            IsEstimatedLapTimeManual = false;
        }
        finally
        {
            _isApplyingPlanningSourceUpdates = false;
        }

        // These are arguably redundant because the setter already raises
        // change notifications and calls CalculateStrategy, but we can
        // keep them for now to avoid side-effects.
        OnPropertyChanged(nameof(EstimatedLapTime));
        OnPropertyChanged(nameof(LapTimeSourceInfo));
        CalculateStrategy();
    }

        public void SetLiveLapPaceEstimate(double avgSeconds, int sampleCount)
    {
        // Ensure all UI updates happen on the UI thread
        var disp = System.Windows.Application.Current?.Dispatcher;
        if (disp == null || disp.CheckAccess())
        {
            ApplyLiveLapPaceEstimate(avgSeconds, sampleCount);
        }
        else
        {
            disp.Invoke(() => ApplyLiveLapPaceEstimate(avgSeconds, sampleCount));
        }
    }

    // NEW: Private helper to contain the original logic
    private void ApplyLiveLapPaceEstimate(double avgSeconds, int sampleCount)
    {
        if (avgSeconds > 0 && sampleCount >= 3)
        {
            _liveAvgLapSeconds = avgSeconds;
            IsLiveLapPaceAvailable = true;
            LiveLapPaceInfo = TimeSpan.FromSeconds(avgSeconds).ToString(@"m\:ss\.fff");
            if (_loadedBestLapTimeSeconds > 0)
            {
                double delta = avgSeconds - _loadedBestLapTimeSeconds;
                LivePaceDeltaInfo = $"Live Pace Delta: {delta:+#.0#;-#.0#;0.0}s";
            }
        }
        else
        {
            _liveAvgLapSeconds = 0;
            IsLiveLapPaceAvailable = false;
            LiveLapPaceInfo = "-";
            LivePaceDeltaInfo = ""; // Clear delta info when not available
        }
        OnPropertyChanged(nameof(LiveAverageLapTimeDisplay));

        // Update Delta to Leader Value + store their rolling average pace
        double leaderAvgPace = _plugin.LiveLeaderAvgPaceSeconds;
        if (leaderAvgPace > 0)
        {
            LiveLeaderPaceInfo = TimeSpan.FromSeconds(leaderAvgPace).ToString(@"m\:ss\.fff");
        }
        else
        {
            LiveLeaderPaceInfo = "-";
        }

        if (avgSeconds > 0 && leaderAvgPace > 0)
        {
            double delta = avgSeconds - leaderAvgPace;
            AvgDeltaToLdrValue = $"{delta:F2}s";

            LiveLeaderDeltaSeconds = Math.Max(0.0, delta);
            _hasLiveLeaderDelta = true;
        }
        else
        {
            // No usable live leader pace – clear the live-bound delta so
            // Live Snapshot mode cannot keep using stale leader pacing.
            AvgDeltaToLdrValue = "-";
            LiveLeaderDeltaSeconds = 0.0;
            _hasLiveLeaderDelta = false;
        }

        // Recompute the effective delta for the active planning source.
        UpdateEffectiveLeaderDelta();

        OnPropertyChanged(nameof(AvgDeltaToLdrValue));
        OnPropertyChanged(nameof(LivePaceVersusLeaderDisplay));

        // Update Delta to PB Value
        if (avgSeconds > 0 && _loadedBestLapTimeSeconds > 0)
        {
            double delta = avgSeconds - _loadedBestLapTimeSeconds;
            AvgDeltaToPbValue = $"{delta:F2}s";
        }
        else
        {
            AvgDeltaToPbValue = "-";
        }
        OnPropertyChanged(nameof(AvgDeltaToPbValue));
        UpdateTrackDerivedSummaries();

        if (SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot && !IsEstimatedLapTimeManual)
        {
            ApplyPlanningSourceToAutoFields(applyLapTime: true, applyFuel: false);
        }
    }

    public void SetLiveConfidenceLevels(int fuelConfidence, int paceConfidence, int overallConfidence)
    {
        var disp = System.Windows.Application.Current?.Dispatcher;
        if (disp == null || disp.CheckAccess())
        {
            ApplyLiveConfidenceLevels(fuelConfidence, paceConfidence, overallConfidence);
        }
        else
        {
            disp.Invoke(() => ApplyLiveConfidenceLevels(fuelConfidence, paceConfidence, overallConfidence));
        }
    }

    private void ApplyLiveConfidenceLevels(int fuelConfidence, int paceConfidence, int overallConfidence)
    {
        LiveFuelConfidence = ClampConfidence(fuelConfidence);
        LivePaceConfidence = ClampConfidence(paceConfidence);
        LiveOverallConfidence = ClampConfidence(overallConfidence);
        LiveConfidenceSummary = BuildConfidenceSummary();

        OnPropertyChanged(nameof(LiveFuelConfidence));
        OnPropertyChanged(nameof(LivePaceConfidence));
        OnPropertyChanged(nameof(LiveOverallConfidence));
        OnPropertyChanged(nameof(LiveConfidenceSummary));
    }

    private static int ClampConfidence(int value)
    {
        if (value < 0) return 0;
        if (value > 100) return 100;
        return value;
    }

    private string BuildConfidenceSummary()
    {
        if (LiveFuelConfidence <= 0 && LivePaceConfidence <= 0 && LiveOverallConfidence <= 0)
        {
            return "n/a";
        }

        return $"Fuel {LiveFuelConfidence}% | Pace {LivePaceConfidence}% | Overall {LiveOverallConfidence}%";
    }

    private void MaybeAutoApplyTrackConditionFromTelemetry(bool? isDeclaredWet)
    {
        if (SelectedPlanningMode == PlanningMode.Manual) return;
        if (_isTrackConditionManualOverride)
        {
            UpdateTrackConditionModeLabel();
            return;
        }

        if (!isDeclaredWet.HasValue)
        {
            if (SelectedTrackCondition != TrackCondition.Dry)
            {
                _isApplyingAutomaticTrackCondition = true;
                SelectedTrackCondition = TrackCondition.Dry;
                _isApplyingAutomaticTrackCondition = false;
            }
            UpdateTrackConditionModeLabel();
            return;
        }

        var liveCondition = isDeclaredWet.Value ? TrackCondition.Wet : TrackCondition.Dry;
        if (SelectedTrackCondition != liveCondition)
        {
            _isApplyingAutomaticTrackCondition = true;
            SelectedTrackCondition = liveCondition;
            _isApplyingAutomaticTrackCondition = false;
        }

        UpdateTrackConditionModeLabel();
    }

    private void UpdateTrackConditionModeLabel()
    {
        string modeText;
        if (_isTrackConditionManualOverride)
        {
            modeText = IsWet ? "Manual override: wet" : "Manual override: dry";
        }
        else
        {
            modeText = _liveWeatherIsWet.HasValue
                ? $"Automatic ({(IsWet ? "wet" : "dry")})"
                : "Automatic (waiting for live condition)";
        }

        TrackConditionModeLabel = modeText;
    }

    private void UpdateSurfaceModeLabel()
    {
        if (!IsLiveSessionActive)
        {
            LiveSurfaceModeDisplay = "-";
            return;
        }

        if (!string.IsNullOrWhiteSpace(_liveSurfaceSummary))
        {
            LiveSurfaceModeDisplay = _liveSurfaceSummary;
            return;
        }

        LiveSurfaceModeDisplay = _liveWeatherIsWet.HasValue
            ? (_liveWeatherIsWet.Value ? "Wet" : "Dry")
            : "Waiting for live condition";
    }

    private void ResetSnapshotDisplays()
    {
        _liveAvgLapSeconds = 0.0;
        IsLiveLapPaceAvailable = false;
        ClearLiveFuelSnapshot();
        ClearLiveLeaderDeltaState();
        _liveWeatherIsWet = null;
        _liveSurfaceSummary = null;
        MaybeAutoApplyTrackConditionFromTelemetry(null);
        OnPropertyChanged(nameof(ShowWetSnapshotRows));
        UpdateSurfaceModeLabel();
        InvalidateUnavailableLivePlanningInputs();
        IsLiveSessionActive = false;
        LiveCarName = "-";
        LiveTrackName = "-";
        _activeLiveCarKey = null;
        _activeLiveTrackKey = null;
        RefreshLiveMaxFuelDisplays(0);
        LiveBestLapDisplay = "-";
        LiveLeaderPaceInfo = "-";
        LiveLapPaceInfo = "-";
        AvgDeltaToLdrValue = "-";
        _hasLiveLeaderDelta = false;
        var nowUtc = DateTime.UtcNow;
        if ((nowUtc - _lastSnapshotResetLogUtc) > TimeSpan.FromSeconds(1))
        {
            SimHub.Logging.Current.Info("[LalaPlugin:Leader Lap] ResetSnapshotDisplays: cleared live snapshot including leader delta.");
            _lastSnapshotResetLogUtc = nowUtc;
        }
        AvgDeltaToPbValue = "-";
        DryLapTimeSummary = "-";
        WetLapTimeSummary = "-";
        DryPaceDeltaSummary = "-";
        WetPaceDeltaSummary = "-";
        DryFuelBurnSummary = "-";
        WetFuelBurnSummary = "-";
        RacePaceVsLeaderSummary = "-";
        LastPitDriveThroughDisplay = "-";
        LastRefuelRateDisplay = "-";
        LastTyreChangeDisplay = "-";
        ConditionRefuelBaseSeconds = 0;
        ConditionRefuelSecondsPerLiter = 0;
        ConditionRefuelSecondsPerSquare = 0;
        SeenCarName = LiveCarName;
        SeenTrackName = LiveTrackName;
        SeenSessionSummary = "No Live Data";
        LiveSessionHeader = "LIVE SESSION (no live data)";
        LiveStatusSummary = "LIVE | Waiting for session data";
        LiveStatusRemainingTime = "--:--";
    }

    private void ClearLiveFuelSnapshot()
    {
        // Withdraw the superseded session's prediction before resolving any LIVE fallbacks.
        if (IsPlanningModeLive)
        {
            LastLapsLappedExpected = null;
            _comparisonRace = null;
            UpdateComparison();
        }
        LiveFuelPerLap = 0.0;
        OnPropertyChanged(nameof(LiveFuelPerLap));
        OnPropertyChanged(nameof(IsLiveFuelPerLapAvailable));
        RefreshLiveMaxFuelDisplays(0);
        _liveDryFuelAvg = 0;
        _liveDryFuelMin = 0;
        _liveDryFuelMax = 0;
        _liveDrySamples = 0;
        _liveWetFuelAvg = 0;
        _liveWetFuelMin = 0;
        _liveWetFuelMax = 0;
        _liveWetSamples = 0;

        _profileDryFuelAvg = 0;
        _profileDryFuelMin = 0;
        _profileDryFuelMax = 0;
        _profileDrySamples = 0;
        _profileWetFuelAvg = 0;
        _profileWetFuelMin = 0;
        _profileWetFuelMax = 0;
        _profileWetSamples = 0;

        UpdateFuelBurnSummaries();
        UpdateLiveFuelChoiceDisplays();
        RaiseSourceWetFactorIndicators();
    }

    private void ClearLiveSnapshotForNewCombination()
    {
        LiveStatusSummary = "LIVE | Waiting for session data";
        LiveStatusRemainingTime = "--:--";
        ClearLiveFuelSnapshot();

        _liveAvgLapSeconds = 0;
        IsLiveLapPaceAvailable = false;
        LiveLapPaceInfo = "-";
        LivePaceDeltaInfo = string.Empty;
        AvgDeltaToPbValue = "-";
        LiveBestLapDisplay = "-";
        LiveLeaderPaceInfo = "-";
        AvgDeltaToLdrValue = "-";
        RacePaceVsLeaderSummary = "-";
        ClearLiveLeaderDeltaState();
        _liveWeatherIsWet = null;
        _liveSurfaceSummary = null;
        MaybeAutoApplyTrackConditionFromTelemetry(null);
        OnPropertyChanged(nameof(ShowWetSnapshotRows));
        UpdateSurfaceModeLabel();
        InvalidateUnavailableLivePlanningInputs();

        // Equal fallback inputs may skip every setter. Revalidate a withdrawn plan
        // once so the breakdown and nullable prediction agree even on a forced refresh.
        if (IsPlanningModeLive && FundedRaceLaps > 0 && !LastLapsLappedExpected.HasValue)
            RequestStrategyRecalc();

        ApplyLiveConfidenceLevels(0, 0, 0);

        UpdateTrackDerivedSummaries();
    }

    private void InvalidateUnavailableLivePlanningInputs()
    {
        if (SelectedPlanningMode != PlanningMode.Live) return;

        // AVG/ECO/MAX selections use the shared FuelPerLap setter. Provenance
        // distinguishes those live-owned values from an actual typed entry.
        if (FuelPerLapSourceInfo?.IndexOf("Live", StringComparison.OrdinalIgnoreCase) >= 0
            || string.Equals(FuelPerLapSourceInfo, "Max", StringComparison.OrdinalIgnoreCase))
        {
            IsFuelPerLapManual = false;
        }

        // Re-resolve non-manual fields from the current profile when possible.
        // ApplyPlanningSourceToAutoFields clears a missing live value when no
        // profile fallback exists, instead of retaining the prior session value.
        ApplyPlanningSourceToAutoFields(applyLapTime: true, applyFuel: true);
    }

    private void UpdateTrackDerivedSummaries()
    {
        UpdateLapTimeSummaries();
        UpdatePaceSummaries();
        UpdateRacePaceVsLeaderSummary();
    }

    private void UpdateLapTimeSummaries()
    {
        // Live session box should be live-only; no profile fallback.
        DryLapTimeSummary = BuildLiveLapSummary(ShowDrySnapshotRows, liveOnly: true);
        WetLapTimeSummary = BuildLiveLapSummary(ShowWetSnapshotRows, liveOnly: true);
    }

        private string BuildLiveLapSummary(bool isVisible, bool liveOnly)
        {
            if (!isVisible) return "-";

            var parts = new List<string>();

            // PB can remain (it’s a historical metric, not profile fallback).
            if (!string.IsNullOrWhiteSpace(LiveBestLapDisplay) && LiveBestLapDisplay != "-")
            {
                parts.Add($"PB {LiveBestLapDisplay}");
            }

            // Live-only: only show an average if we actually have a live estimate.
            if (liveOnly)
            {
                if (IsLiveLapPaceAvailable && _liveAvgLapSeconds > 0)
                {
                    parts.Add($"Avg {TimeSpan.FromSeconds(_liveAvgLapSeconds):m\\:ss\\.fff}");

                }
            }
            else
            {
                // Original behaviour (if you still want it elsewhere)
                var lap = GetConditionAverageLapTime(isWet: isVisible && ShowWetSnapshotRows, out var sourceLabel);
                if (lap.HasValue)
                {
                    var formatted = lap.Value.ToString(@"m\:ss\.fff");
                    parts.Add(string.IsNullOrWhiteSpace(sourceLabel)
                        ? $"Avg {formatted}"
                        : $"Avg {formatted} ({sourceLabel})");
                }
            }

            return parts.Count > 0 ? string.Join(" | ", parts) : "-";
        }


        private void UpdatePaceSummaries()
    {
        DryPaceDeltaSummary = BuildLivePaceDeltaSummary(ShowDrySnapshotRows, false);
        WetPaceDeltaSummary = BuildLivePaceDeltaSummary(ShowWetSnapshotRows, true);
    }

    private void UpdateRacePaceVsLeaderSummary()
    {
        var lap = GetConditionAverageLapTime(IsWet, out var sourceLabel);
        bool hasLeaderAvg = !string.IsNullOrWhiteSpace(LiveLeaderPaceInfo) && LiveLeaderPaceInfo != "-";
        if (!lap.HasValue || !hasLeaderAvg)
        {
            RacePaceVsLeaderSummary = "-";
            return;
        }

        string lapDisplay = lap.Value.ToString(@"m\:ss\.fff");
        var delta = LiveLeaderAvgPaceSeconds > 0
            ? NormalizeDelta((lap.Value.TotalSeconds - LiveLeaderAvgPaceSeconds).ToString("+0.00;-0.00;0.00"))
            : null;

        var labelSuffix = string.IsNullOrWhiteSpace(sourceLabel) ? string.Empty : $" ({sourceLabel})";
        RacePaceVsLeaderSummary = delta == null
            ? $"Avg {lapDisplay}{labelSuffix} vs Leader {LiveLeaderPaceInfo}"
            : $"Avg {lapDisplay}{labelSuffix} vs Leader {LiveLeaderPaceInfo} (Δ {delta})";
    }

        private string BuildLivePaceDeltaSummary(bool isVisible, bool isWet)
        {
            if (!isVisible) return "-";

            // LIVE SESSION WINDOW RULE:
            // If we're in a live/replay session but live lap pace isn't available yet, show dashes
            // (do NOT fall back to profile inside the live session box).
            if (IsLiveSessionActive && (!IsLiveLapPaceAvailable || _liveAvgLapSeconds <= 0))
            {
                return "-";
            }

            var lap = GetConditionAverageLapTime(isWet, out var sourceLabel);
            double? lapSeconds = lap?.TotalSeconds;

            if (!lapSeconds.HasValue)
            {
                return "-";
            }

            var parts = new List<string>();

            string pbDelta = null;
            if (_loadedBestLapTimeSeconds > 0)
            {
                pbDelta = NormalizeDelta((lapSeconds.Value - _loadedBestLapTimeSeconds).ToString("+0.00;-0.00;0.00"));
            }

            string leaderDelta = null;
            if (LiveLeaderAvgPaceSeconds > 0)
            {
                leaderDelta = NormalizeDelta((lapSeconds.Value - LiveLeaderAvgPaceSeconds).ToString("+0.00;-0.00;0.00"));
            }

            if (pbDelta != null) parts.Add($"Δ PB: {pbDelta}");
            if (leaderDelta != null) parts.Add($"Δ Leader: {leaderDelta}");

            // IMPORTANT:
            // Do NOT insert "Avg ..." here — Lap Times line already carries Avg + source label.
            return parts.Count > 0 ? string.Join(" | ", parts) : "-";
        }

        private static string NormalizeDelta(string value)
    {
        return string.IsNullOrWhiteSpace(value) || value == "-" ? null : value;
    }

    private TimeSpan? GetConditionAverageLapTime(bool isWet, out string sourceLabel)
    {
        sourceLabel = null;

        if (IsLiveLapPaceAvailable && _liveAvgLapSeconds > 0)
        {
            sourceLabel = "Live avg";
            return TimeSpan.FromSeconds(_liveAvgLapSeconds);
        }

        return GetProfileLapTimeForCondition(isWet, out sourceLabel);
    }

    private TimeSpan? GetProfileLapTimeForCondition(bool isWet, out string sourceLabel)
    {
        sourceLabel = null;
        var ts = SelectedTrackStats ?? ResolveSelectedTrackStats();
        if (ts == null)
        {
            return null;
        }

        int? lapMs = isWet ? ts.AvgLapTimeWet : ts.AvgLapTimeDry;
        if (lapMs.HasValue && lapMs.Value > 0)
        {
            sourceLabel = isWet ? "Profile avg (wet)" : "Profile avg (dry)";
            return TimeSpan.FromMilliseconds(lapMs.Value);
        }

        if (isWet && ts.AvgLapTimeDry.HasValue && ts.AvgLapTimeDry.Value > 0)
        {
            sourceLabel = "Profile avg (dry × wet factor)";
            double factor = WetFactorPercent / 100.0;
            double scaledMs = ts.AvgLapTimeDry.Value * factor;
            return TimeSpan.FromMilliseconds(scaledMs);
        }

        return null;
    }

    private string FormatLabel(string value, string fallback)
    {
        return string.IsNullOrWhiteSpace(value) ? fallback : value;
    }

    private void UpdateFuelBurnSummaries()
    {
        var dry = GetFuelSummaryInputs(isWet: false);
        DryFuelBurnSummary = BuildFuelSummary(dry.avg, dry.min, dry.max, dry.samples, dry.sourceLabel);

        var wet = GetFuelSummaryInputs(isWet: true);
        WetFuelBurnSummary = BuildFuelSummary(wet.avg, wet.min, wet.max, wet.samples, wet.sourceLabel);
    }

    private (double avg, double min, double max, int samples, string sourceLabel) GetFuelSummaryInputs(bool isWet)
    {
        double liveAvg = isWet ? _liveWetFuelAvg : _liveDryFuelAvg;
        double liveMin = isWet ? _liveWetFuelMin : _liveDryFuelMin;
        double liveMax = isWet ? _liveWetFuelMax : _liveDryFuelMax;
        int liveSamples = isWet ? _liveWetSamples : _liveDrySamples;

        // LIVE SESSION WINDOW RULE:
        // When a live session is active, the LIVE SESSION box must be live-only.
        // If there are zero live samples, render "-" (do NOT fall back to profile here).
        if (IsLiveSessionActive && liveSamples <= 0)
        {
            return (0, 0, 0, 0, null); // will render as "-"
        }

        double profileAvg = isWet ? _profileWetFuelAvg : _profileDryFuelAvg;
        double profileMin = isWet ? _profileWetFuelMin : _profileDryFuelMin;
        double profileMax = isWet ? _profileWetFuelMax : _profileDryFuelMax;
        int profileSamples = isWet ? _profileWetSamples : _profileDrySamples;

        if (liveAvg > 0 || liveMin > 0 || liveMax > 0 || liveSamples > 0)
        {
            return (liveAvg, liveMin, liveMax, liveSamples, "Live");
        }

        if (profileAvg > 0 || profileMin > 0 || profileMax > 0 || profileSamples > 0)
        {
            var sourceLabel = isWet ? "Profile (wet)" : "Profile (dry)";
            return (profileAvg, profileMin, profileMax, profileSamples, sourceLabel);
        }

        if (isWet && _profileDryFuelAvg > 0)
        {
            double factor = WetFactorPercent / 100.0;
            double scaledMin = _profileDryFuelMin > 0 ? _profileDryFuelMin * factor : 0.0;
            double scaledMax = _profileDryFuelMax > 0 ? _profileDryFuelMax * factor : 0.0;
            return (_profileDryFuelAvg * factor, scaledMin, scaledMax, _profileDrySamples, "Profile (dry × wet factor)");
        }

        return (0, 0, 0, 0, null);
    }

    private static string BuildFuelSummary(double avg, double min, double max, int samples, string sourceLabel)
    {
        var parts = new List<string>();
        if (avg > 0) parts.Add($"Avg {avg:F2}L");
        if (min > 0 && max > 0) parts.Add($"Range {min:F2}–{max:F2}L");
        else if (max > 0) parts.Add($"Max {max:F2}L");
        else if (min > 0) parts.Add($"Min {min:F2}L");
        if (samples > 0) parts.Add(samples == 1 ? "1 lap" : $"{samples} laps");
        if (parts.Count == 0) return "-";

        var summary = string.Join(" | ", parts);

        // Live is implied in the LIVE SESSION window, so don't prefix it.
        if (string.Equals(sourceLabel, "Live", StringComparison.OrdinalIgnoreCase))
        {
            return summary;
        }

        return string.IsNullOrWhiteSpace(sourceLabel) ? summary : $"{sourceLabel} · {summary}";

    }

        // Helper does the actual updates (runs on UI thread)
    private void ApplyLiveSession(string carName, string trackName, bool forceSnapshotRefresh = false)
    {
        bool hasCar = !string.IsNullOrWhiteSpace(carName) && !carName.Equals("Unknown", StringComparison.OrdinalIgnoreCase);
        bool hasTrack = !string.IsNullOrWhiteSpace(trackName) && !trackName.Equals("Unknown", StringComparison.OrdinalIgnoreCase);

        if (!hasCar && !hasTrack)
        {
            ResetSnapshotDisplays();
            return;
        }

        string normalizedCar = hasCar ? carName?.Trim() : null;
        string normalizedTrack = hasTrack ? trackName?.Trim() : null;
        string preliminaryTrackKey = null;
        if (!string.IsNullOrWhiteSpace(_plugin.CurrentTrackKey)
            && !_plugin.CurrentTrackKey.Equals("Unknown", StringComparison.OrdinalIgnoreCase))
        {
            preliminaryTrackKey = _plugin.CurrentTrackKey.Trim();
        }
        else if (hasTrack)
        {
            preliminaryTrackKey = normalizedTrack;
        }

        // Live identity can continue updating while MANUAL owns planner selection. Only
        // LIVE mode may route detected identity through the profile/track loading path.
        bool applyDetectedIdentityToPlanner = SelectedPlanningMode == PlanningMode.Live;
        _isApplyingLiveSessionSelection = applyDetectedIdentityToPlanner && hasCar && hasTrack;
        _pendingLiveCarKey = _isApplyingLiveSessionSelection ? normalizedCar : null;
        _pendingLiveTrackKey = _isApplyingLiveSessionSelection ? preliminaryTrackKey : null;

        // Resolve detected identity independently of the planner's current selection.
        var carProfile = AvailableCarProfiles.FirstOrDefault(
            p => p.ProfileName.Equals(carName, StringComparison.OrdinalIgnoreCase));

        TrackStats ts =
            carProfile?.FindTrack(_plugin.CurrentTrackKey) ??
            carProfile?.TrackStats?.Values
                .FirstOrDefault(t => t.DisplayName?.Equals(trackName, StringComparison.OrdinalIgnoreCase) == true);

        // In LIVE mode, preserve the existing detected-car/profile loading path. In MANUAL
        // mode, do not touch the selected profile, track list, or loaded planner values.
        if (applyDetectedIdentityToPlanner)
        {
            if (this.SelectedCarProfile != carProfile)
            {
                this.SelectedCarProfile = carProfile;
            }

            // Rebuild the Fuel tab track list strictly from the detected profile.
            AvailableTrackStats.Clear();
            if (SelectedCarProfile?.TrackStats != null)
            {
                foreach (var t in SelectedCarProfile.TrackStats.Values
                             .OrderBy(t => t.DisplayName ?? t.Key ?? string.Empty, StringComparer.OrdinalIgnoreCase))
                {
                    AvailableTrackStats.Add(t);
                }
            }
            OnPropertyChanged(nameof(AvailableTrackStats));
        }

        string resolvedTrackKey = null;
        if (ts != null && !string.IsNullOrWhiteSpace(ts.Key))
        {
            resolvedTrackKey = ts.Key.Trim();
        }
        else if (!string.IsNullOrWhiteSpace(_plugin.CurrentTrackKey)
            && !_plugin.CurrentTrackKey.Equals("Unknown", StringComparison.OrdinalIgnoreCase))
        {
            resolvedTrackKey = _plugin.CurrentTrackKey.Trim();
        }
        else if (hasTrack)
        {
            resolvedTrackKey = normalizedTrack;
        }

        _pendingLiveTrackKey = _isApplyingLiveSessionSelection ? resolvedTrackKey : null;

        bool comboChanged = IsLiveSessionActive
            && (!string.Equals(normalizedCar, _activeLiveCarKey, StringComparison.OrdinalIgnoreCase)
                || !string.Equals(resolvedTrackKey, _activeLiveTrackKey, StringComparison.OrdinalIgnoreCase));

        bool startingNewLiveSession = hasCar && hasTrack && (!IsLiveSessionActive || comboChanged || forceSnapshotRefresh);
        bool losingValidLiveSession = IsLiveSessionActive && (!hasCar || !hasTrack);

        // Select by instance only in LIVE mode (this triggers LoadProfileData).
        if (applyDetectedIdentityToPlanner)
        {
            try
            {
                if (ts != null && !ReferenceEquals(this.SelectedTrackStats, ts))
                {
                    this.SelectedTrackStats = ts;
                }
            }
            finally
            {
                _isApplyingLiveSessionSelection = false;
                _pendingLiveCarKey = null;
                _pendingLiveTrackKey = null;
            }
        }

        if (startingNewLiveSession || losingValidLiveSession)
        {
            ClearLiveSnapshotForNewCombination();
        }

        LiveCarName = hasCar ? carName : "-";
        LiveTrackName = hasTrack ? trackName : "-";
        var displayCarName = hasCar ? carName : "-";
        var displayTrackName = hasTrack ? trackName : "-";
        SeenCarName = LiveCarName;
        SeenTrackName = LiveTrackName;
        IsLiveSessionActive = hasCar && hasTrack;
        TryAutoSelectLiveDetectRaceBasisDefault();
        SeenSessionSummary = (hasCar || hasTrack)
            ? $"Live: {FormatLabel(displayCarName, "-")} @ {FormatLabel(displayTrackName, "-")}"
            : "No Live Data";
        LiveSessionHeader = (IsLiveSessionActive && (hasCar || hasTrack))
            ? $"LIVE SESSION: {FormatLabel(displayCarName, "-")} @ {FormatLabel(displayTrackName, "-")}"
            : "LIVE SESSION TELEMETRY (no live data)";

        _activeLiveCarKey = IsLiveSessionActive ? normalizedCar : null;
        _activeLiveTrackKey = IsLiveSessionActive ? resolvedTrackKey : null;

        UpdateTrackDerivedSummaries();

        // IMPORTANT: LIVE SESSION box includes fuel burn; refresh it here so it can render "-" in LiveSnapshot
        // instead of leaving the last profile-derived string sitting in the UI.
        UpdateFuelBurnSummaries();

        if (IsLiveSessionActive)
        {
            UpdateSurfaceModeLabel();
        }
        else
        {
            LiveSurfaceModeDisplay = "-";
        }
    }


    private void TryAutoSelectLiveDetectRaceBasisDefault()
    {
        if (SelectedPlanningMode == PlanningMode.Manual) return;
        if (_hasAutoSelectedLiveDetectDefault) return;
        if (!IsLiveSessionActive) return;

        // Startup-default preference only before any explicit user owner selection.
        if (_raceBasisPlannerTouchedByUser) return;

        // Allow the untouched initial TimeLimited default to move to LiveDetect, but do not
        // override any other internally/restored owner state before user intent exists.
        if (SelectedRaceBasisMode != RaceBasisMode.TimeLimited
            && SelectedRaceBasisMode != RaceBasisMode.LiveDetect)
        {
            return;
        }

        bool liveDetectHasDefinition = _liveDetectedRaceType.HasValue;
        if (liveDetectHasDefinition || IsLiveSessionActive)
        {
            SetRaceBasisMode(RaceBasisMode.LiveDetect, markUserTouched: false);
            _hasAutoSelectedLiveDetectDefault = true;
        }
    }

    private void SetUIDefaults()
    {
        ResetSnapshotDisplays();
        _raceLaps = 20.0;
        _raceMinutes = 40.0;
        _raceType = RaceType.TimeLimited;
        _raceBasisMode = RaceBasisMode.TimeLimited;
        _raceBasisPlannerTouchedByUser = false;
        _suppressRaceBasisPlannerTouch = false;
        _hasAutoSelectedLiveDetectDefault = false;
        _estimatedLapTime = string.Empty;
        LapTimeSourceInfo = "Waiting for live pace or profile data";
        FuelPerLap = 0.0;
        FuelPerLapSourceInfo = "Waiting for live or profile fuel data";
        _maxFuelOverride = 0.0;
        _tireChangeTime = 30.0;
        _pitLaneTimeLoss = 22.5;
        _selectedPitServiceRegulation = PitServiceRegulation.DefaultSequential;
        _fuelSaveTarget = 0.1;
        _timeLossPerLapOfFuelSave = "0:00.250";
        _contingencyValue = 1.5;
        _isContingencyInLaps = true;
        _wetFactorPercent = 90.0;
        HistoricalBestLapDisplay = "-";
        ProfileAvgDryLapTimeDisplay = "-";
        ProfileAvgDryFuelDisplay = "-";
        ProfileFuelSaveDisplay = "-";
        ProfileFuelMaxDisplay = "-";
        IsProfileFuelSaveAvailable = false;
        IsProfileFuelMaxAvailable = false;
        // UI/source defaults may be applied while LIVE identity resolution briefly
        // has no profile. Clear live and stored values without erasing the user's
        // MANUAL pace input.
        ClearLiveLeaderDeltaState();
        _storedLeaderDeltaSeconds = 0.0;
        _hasStoredLeaderDelta = false;
        if (!IsLeaderDeltaManual)
        {
            UpdateEffectiveLeaderDelta();
        }
    }

    private void ApplyTrackPlannerSettings(TrackStats track)
    {
        if (track == null) return;

        ContingencyValue = track.FuelContingencyValue;
        IsContingencyInLaps = track.IsContingencyInLaps;
        WetFactorPercent = track.WetFuelMultiplier;
        ApplyStoredLeaderDelta(track.RacePaceDeltaSeconds, track.HasRacePaceDeltaSeconds);
    }

    private void ApplyStoredLeaderDelta(double deltaSeconds, bool isAvailable = true)
    {
        if (double.IsNaN(deltaSeconds) || double.IsInfinity(deltaSeconds) || deltaSeconds < 0.0)
        {
            deltaSeconds = 0.0;
        }

        _storedLeaderDeltaSeconds = deltaSeconds;
        _hasStoredLeaderDelta = isAvailable;
        OnPropertyChanged(nameof(LivePaceVersusLeaderDisplay));
        if (!IsLeaderDeltaManual)
        {
            UpdateEffectiveLeaderDelta();
        }
    }

    private double GetPersistedRacePaceDeltaSeconds()
    {
        return IsLeaderDeltaManual ? _manualLeaderDeltaSeconds : _storedLeaderDeltaSeconds;
    }

    public void ForceProfileDataReload()
    {
        // Live profile-learning callbacks may refresh persisted data while MANUAL is
        // active. Keep planner inputs stable; explicit manual selection still loads.
        if (SelectedPlanningMode == PlanningMode.Manual) return;
        LoadProfileData();
    }

    private static double SanitizeProfileTireChangeTimeSeconds(double seconds)
    {
        if (double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds < 0.0)
        {
            return 0.0;
        }

        return seconds;
    }

    public void NotifyActiveTrackFuelProfileUpdated(bool persistedWet, CarProfile persistedProfile, TrackStats persistedTrackStats)
    {
        var disp = Application.Current?.Dispatcher;
        if (disp == null || disp.CheckAccess())
        {
            ApplyActiveTrackFuelProfileUpdated(persistedWet, persistedProfile, persistedTrackStats);
        }
        else
        {
            disp.Invoke(() => ApplyActiveTrackFuelProfileUpdated(persistedWet, persistedProfile, persistedTrackStats));
        }
    }

    private void ApplyActiveTrackFuelProfileUpdated(bool persistedWet, CarProfile persistedProfile, TrackStats persistedTrackStats)
    {
        var ts = SelectedTrackStats ?? ResolveSelectedTrackStats();
        if (ts == null)
        {
            return;
        }

        if (!ReferenceEquals(SelectedCarProfile, persistedProfile))
        {
            return;
        }

        if (!ReferenceEquals(ts, persistedTrackStats))
        {
            return;
        }

        bool hadValidProfileFuelForCurrentCondition = IsWet
            ? (_profileWetFuelAvg > 0 || _profileWetFuelMin > 0 || _profileWetFuelMax > 0)
            : (_profileDryFuelAvg > 0 || _profileDryFuelMin > 0 || _profileDryFuelMax > 0);

        bool wetAvgUsesDerivedFromDry = IsWet
            && IsProfileAverageFuelChoiceActive
            && !(ts.AvgFuelPerLapWet > 0)
            && (ts.AvgFuelPerLapDry > 0);
        bool wetEcoUsesDerivedFromDry = IsWet
            && IsProfileEcoFuelChoiceActive
            && !(ts.MinFuelPerLapWet > 0)
            && (ts.MinFuelPerLapDry > 0);
        bool wetMaxUsesDerivedFromDry = IsWet
            && IsProfileMaxFuelChoiceActive
            && !(ts.MaxFuelPerLapWet > 0)
            && (ts.MaxFuelPerLapDry > 0);
        bool wetFallbackAppliesForActiveChoice = wetAvgUsesDerivedFromDry
            || wetEcoUsesDerivedFromDry
            || wetMaxUsesDerivedFromDry;
        bool updateCurrentCondition = (persistedWet && IsWet)
            || (!persistedWet && IsDry)
            || (!persistedWet && wetFallbackAppliesForActiveChoice);

        _profileDryFuelAvg = ts.AvgFuelPerLapDry ?? 0;
        _profileDryFuelMin = ts.MinFuelPerLapDry ?? 0;
        _profileDryFuelMax = ts.MaxFuelPerLapDry ?? 0;
        _profileDrySamples = ts.DryFuelSampleCount ?? 0;
        _profileWetFuelAvg = ts.AvgFuelPerLapWet ?? 0;
        _profileWetFuelMin = ts.MinFuelPerLapWet ?? 0;
        _profileWetFuelMax = ts.MaxFuelPerLapWet ?? 0;
        _profileWetSamples = ts.WetFuelSampleCount ?? 0;

        if (_profileDryFuelAvg > 0)
        {
            _baseDryFuelPerLap = _profileDryFuelAvg;
        }

        HasProfileFuelPerLap = (ts.AvgFuelPerLapDry > 0) || (ts.AvgFuelPerLapWet > 0);
        UpdateProfileAverageDisplaysForCondition(ts);
        UpdateProfileFuelChoiceDisplays();
        UpdateFuelBurnSummaries();

        bool isProfileSource = FuelPerLapSourceInfo?.IndexOf("Profile", StringComparison.OrdinalIgnoreCase) >= 0;
        bool shouldRefreshActiveProfileFuelBasis = SelectedPlanningMode == PlanningMode.Live
            && SelectedPlanningSourceMode == PlanningSourceMode.Profile
            && updateCurrentCondition
            && !IsFuelPerLapManual
            && (isProfileSource || !hadValidProfileFuelForCurrentCondition);

        if (shouldRefreshActiveProfileFuelBasis)
        {
            bool applied = false;
            if (IsProfileEcoFuelChoiceActive)
            {
                var eco = GetProfileFuelSaveForCurrentCondition();
                if (eco.HasValue)
                {
                    applied = ApplyProfileFuelBasis(eco.Value, "Profile eco");
                }
            }
            else if (IsProfileMaxFuelChoiceActive)
            {
                var max = GetProfileFuelMaxForCurrentCondition();
                if (max.HasValue)
                {
                    applied = ApplyProfileFuelBasis(max.Value, "Profile max");
                }
            }

            if (!applied)
            {
                var avg = GetProfileAverageFuelPerLapForCurrentCondition();
                if (avg.HasValue)
                {
                    applied = ApplyProfileFuelBasis(avg.Value, "Profile avg");
                }
            }

            if (applied)
            {
                RequestStrategyRecalc();
            }
        }

        CommandManager.InvalidateRequerySuggested();
    }

    private bool ApplyProfileFuelBasis(double value, string sourceBaseLabel)
    {
        if (!(value > 0))
        {
            return false;
        }

        ApplySourceUpdate(() =>
        {
            FuelPerLap = value;
            _fuelPerLapText = value.ToString("0.00", CultureInfo.InvariantCulture);
            OnPropertyChanged(nameof(FuelPerLapText));

            IsFuelPerLapManual = false;
            FuelPerLapSourceInfo = FormatConditionSourceLabel(sourceBaseLabel);
        });

        return true;
    }

        public void RefreshPlannerView()
        {
            _suppressPlannerDirtyUpdates = true;
            try
            {
                RequestStrategyRecalc();
            }
            finally
            {
                _suppressPlannerDirtyUpdates = false;
            }
        }


        public void LoadProfileData()
    {
        _suppressPlannerDirtyUpdates = true;
        try
        {
            if (SelectedCarProfile == null || string.IsNullOrEmpty(SelectedTrack))
            {
                _lastLoadedCarProfile = null;
                _lastLoadedTrackKey = null;
                if (SelectedPlanningMode == PlanningMode.Manual)
                {
                    ResetTrackScopedProfileData();
                    EstimatedLapTime = string.Empty;
                    LapTimeSourceInfo = "Enter manually";
                    FuelPerLap = 0.0;
                    FuelPerLapText = string.Empty;
                    FuelPerLapSourceInfo = "Enter manually";
                    MaxFuelOverride = TryGetSelectedProfileBaseTankLitres(out double blankSelectionTank)
                        ? blankSelectionTank
                        : 0.0;
                    IsEstimatedLapTimeManual = true;
                    IsFuelPerLapManual = true;
                }
                else SetUIDefaults();
                RequestStrategyRecalc();
                return;
            }

            var car = SelectedCarProfile;

            // Keep an internal object reference in sync with the dropdown string
            SelectedTrackStats = ResolveSelectedTrackStats();
            var ts = SelectedTrackStats;

            var trackKey = ts?.Key ?? SelectedTrack;
            bool carChanged = !ReferenceEquals(car, _lastLoadedCarProfile);

            // Always clear stale track-scoped state before applying new data so
            // a car/track swap cannot leak lap times or fuel numbers from the
            // previous selection (e.g., switching from McLaren 720S to Ferrari 296).
            ResetTrackScopedProfileData();
            if (ts == null)
            {
                if (SelectedPlanningMode == PlanningMode.Manual)
                {
                    EstimatedLapTime = string.Empty;
                    LapTimeSourceInfo = "Enter manually";
                    FuelPerLap = 0.0;
                    FuelPerLapText = string.Empty;
                    FuelPerLapSourceInfo = "Enter manually";
                    IsEstimatedLapTimeManual = true;
                    IsFuelPerLapManual = true;
                    if (TryGetSelectedProfileBaseTankLitres(out double profileTank))
                        MaxFuelOverride = profileTank;
                }
                UpdateProfileAverageDisplaysForCondition(null);
                UpdateTrackDerivedSummaries();
                RequestStrategyRecalc();
                _lastLoadedCarProfile = car;
                _lastLoadedTrackKey = trackKey;
                return;
            }

            // --- Load Refuel Rate and remaining car-level settings only when the car changes ---
            if (carChanged || _lastLoadedCarProfile == null)
            {
                ApplyRefuelRateFromProfile(car.RefuelRate);
                TireChangeTime = SanitizeProfileTireChangeTimeSeconds(car.TireChangeTime);
                this.SelectedPreRaceMode = NormalizePitStrategyValue(car.PreRaceMode);
            }

            ApplyTrackPlannerSettings(ts);

            UpdateProfileBestLapForCondition(ts);

            IsEstimatedLapTimeManual = false;
            IsFuelPerLapManual = false;

            // --- Set the initial estimated lap time with truthful fallback chain ---
            var initialLap = GetProfileAverageLapTimeForCurrentCondition();
            if (initialLap.HasValue)
            {
                ApplySourceUpdate(() =>
                {
                    EstimatedLapTime = initialLap.Value.ToString(@"m\:ss\.fff");
                    LapTimeSourceInfo = FormatConditionSourceLabel("Profile avg");
                });
            }
            else
            {
                var simHubLap = SelectedPlanningMode == PlanningMode.Manual ? null : GetSimHubEstimatedLapTime();
                if (simHubLap.HasValue)
                {
                    ApplySourceUpdate(() =>
                    {
                        EstimatedLapTime = simHubLap.Value.ToString(@"m\:ss\.fff");
                        LapTimeSourceInfo = "SimHub est";
                    });
                }
                else
                {
                    ApplySourceUpdate(() =>
                    {
                        EstimatedLapTime = string.Empty;
                        LapTimeSourceInfo = SelectedPlanningMode == PlanningMode.Manual ? "Enter manually" : "Waiting for live pace or profile data";
                    });
                }
            }

            // --- Load historical/track-specific data ---
            if (ts?.AvgFuelPerLapDry is double avg && avg > 0)
            {
                _baseDryFuelPerLap = avg;

                var initialFuel = GetProfileAverageFuelPerLapForCurrentCondition();
                if (initialFuel.HasValue)
                {
                    ApplySourceUpdate(() =>
                    {
                        FuelPerLap = initialFuel.Value;
                        FuelPerLapSourceInfo = FormatConditionSourceLabel("Profile avg");
                    });
                    double factor = WetFactorPercent / 100.0;
                    if (IsWet && ts.AvgFuelPerLapWet.HasValue && ts.AvgFuelPerLapWet.Value > 0)
                    {
                        ApplySourceUpdate(() =>
                        {
                            FuelPerLap = ts.AvgFuelPerLapWet.Value;
                            FuelPerLapSourceInfo = "Profile avg (wet)";
                        });
                    }
                    else if (IsWet)
                    {
                        ApplySourceUpdate(() =>
                        {
                            FuelPerLap = avg * factor;
                            FuelPerLapSourceInfo = "Profile dry avg × wet factor";
                        });
                    }
                    else
                    {
                        ApplySourceUpdate(() =>
                        {
                            FuelPerLap = avg;
                            FuelPerLapSourceInfo = "Profile avg (dry)";
                        });
                    }
                }
            }
            else
            {
                // Preserve a non-zero wet basis when dry profile avg is missing so later
                // wet refreshes/ApplyWetFactor paths do not collapse to zero.
                if (ts?.AvgFuelPerLapWet is double wetAvg && wetAvg > 0.0)
                {
                    double factor = WetFactorPercent / 100.0;
                    _baseDryFuelPerLap = factor > 0.0 ? (wetAvg / factor) : wetAvg;
                }
                else
                {
                    _baseDryFuelPerLap = 0.0;
                }
            }

            if (ts?.PitLaneLossSeconds is double pll && pll > 0)
            {
                PitLaneTimeLoss = pll;
                HasProfilePitLaneLoss = true;
                SetLastPitDriveThroughSeconds(PitLaneTimeLoss);
            }
            else
            {
                PitLaneTimeLoss = 0.0;
                HasProfilePitLaneLoss = false;
                SetLastPitDriveThroughSeconds(0.0);
            }

            bool hasProfileFuel = TryGetProfileFuelForCondition(IsWet, out var profileFuelForCondition, out var profileFuelSourceForCondition);
            if (hasProfileFuel)
            {
                ApplySourceUpdate(() =>
                {
                    FuelPerLap = profileFuelForCondition;
                    FuelPerLapSourceInfo = profileFuelSourceForCondition;
                });
            }
            else
            {
                var simHubFuel = SelectedPlanningMode == PlanningMode.Manual ? null : GetSimHubComputedFuelPerLap();
                if (simHubFuel.HasValue)
                {
                    ApplySourceUpdate(() =>
                    {
                        FuelPerLap = simHubFuel.Value;
                        _baseDryFuelPerLap = ResolveDryEquivalentFuelBasis(simHubFuel.Value);
                        FuelPerLapSourceInfo = "SimHub";
                    });
                }
                else
                {
                    // Handle case where track exists but has no fuel data.
                    // Reset to the global default value and update the source text.
                    var defaultProfile = _plugin.ProfilesViewModel.GetProfileForCar("Default Settings");
                    var defaultFuel = SelectedPlanningMode == PlanningMode.Manual
                        ? 0.0
                        : (defaultProfile?.TrackStats?["default"]?.AvgFuelPerLapDry ?? 0.0);
                    ApplySourceUpdate(() =>
                    {
                        FuelPerLap = defaultFuel;
                        FuelPerLapText = SelectedPlanningMode == PlanningMode.Manual ? string.Empty : FuelPerLapText;
                        _baseDryFuelPerLap = defaultFuel > 0.0 ? ResolveDryEquivalentFuelBasis(defaultFuel) : 0.0;
                        FuelPerLapSourceInfo = SelectedPlanningMode == PlanningMode.Manual ? "Enter manually" : "Waiting for live or profile fuel data";
                    });
                }
            }

            // --- CONSOLIDATED: Populate all display properties ---
            var dryLap = ts?.AvgLapTimeDry;
            var wetLap = ts?.AvgLapTimeWet;
            var dryFuel = ts?.AvgFuelPerLapDry;
            var wetFuel = ts?.AvgFuelPerLapWet;

            UpdateProfileAverageDisplays();

            ProfileAvgDryLapTimeDisplay = (dryLap.HasValue && dryLap.Value > 0)
                ? TimeSpan.FromMilliseconds(dryLap.Value).ToString(@"m\:ss\.fff")
                : "-";

            ProfileAvgDryFuelDisplay = (dryFuel.HasValue && dryFuel.Value > 0)
                ? dryFuel.Value.ToString("F2") + "L"
                : "-";

            HasProfileFuelPerLap = ts?.AvgFuelPerLapDry > 0 || ts?.AvgFuelPerLapWet > 0;

            _profileDryFuelAvg = ts?.AvgFuelPerLapDry ?? 0;
            _profileDryFuelMin = ts?.MinFuelPerLapDry ?? 0;
            _profileDryFuelMax = ts?.MaxFuelPerLapDry ?? 0;
            _profileDrySamples = ts?.DryFuelSampleCount ?? 0;
            _profileWetFuelAvg = ts?.AvgFuelPerLapWet ?? 0;
            _profileWetFuelMin = ts?.MinFuelPerLapWet ?? 0;
            _profileWetFuelMax = ts?.MaxFuelPerLapWet ?? 0;
            _profileWetSamples = ts?.WetFuelSampleCount ?? 0;

                UpdateProfileFuelChoiceDisplays();
                UpdateFuelBurnSummaries();

                RefreshConditionParameters();
                // Only reset race-strategy defaults when the car changes; track changes should not touch these values.
                if (carChanged)
                {
                    // When switching cars, reinitialize the max-fuel override from the new car's tank size
                    // (or default) but keep the user's race duration/type selections intact.
                    ResetStrategyInputs(preserveMaxFuel: false, preserveRaceDuration: true, preservePreRaceMode: true);
                }

                OnPropertyChanged(nameof(MaxFuelOverrideMaximum));
                ClampMaxFuelOverrideToProfileBaseTank();
                OnPropertyChanged(nameof(MaxFuelOverridePercentDisplay));

                // Keep the user's AVG/ECO/MAX basis across identity and source transitions.
                ApplyPlanningSourceToAutoFields(applyLapTime: false, applyFuel: true);

                // Recompute with the newly loaded data
                RequestStrategyRecalc();

                UpdateTrackDerivedSummaries();

                _lastLoadedCarProfile = car;
                _lastLoadedTrackKey = trackKey;
            
        }
        finally
        {
            _suppressPlannerDirtyUpdates = false;
            ResetPlannerDirty();
        }
    }

    // Clears lap/fuel caches and display helpers that are scoped to the
    // current track selection. This avoids showing stale values when the
    // next track lacks saved data.
    private void ResetTrackScopedProfileData()
    {
        _loadedBestLapTimeSeconds = 0;
        IsPersonalBestAvailable = false;
        HistoricalBestLapDisplay = "-";
        OnPropertyChanged(nameof(IsPersonalBestAvailable));
        OnPropertyChanged(nameof(HistoricalBestLapDisplay));

        ProfileAvgLapTimeDisplay = "-";
        ProfileAvgFuelDisplay = "-";
        ProfileAvgDryLapTimeDisplay = "-";
        ProfileAvgDryFuelDisplay = "-";
        ProfileFuelSaveDisplay = "-";
        ProfileFuelMaxDisplay = "-";
        HasProfileFuelPerLap = false;
        HasProfilePitLaneLoss = false;
        PitLaneTimeLoss = 0.0;
        SetLastPitDriveThroughSeconds(0.0);

        OnPropertyChanged(nameof(ProfileAvgLapTimeDisplay));
        OnPropertyChanged(nameof(ProfileAvgFuelDisplay));
        OnPropertyChanged(nameof(ProfileAvgDryLapTimeDisplay));
        OnPropertyChanged(nameof(ProfileAvgDryFuelDisplay));
        OnPropertyChanged(nameof(ShowProfileLapHelper));

        _profileDryFuelAvg = 0;
        _profileDryFuelMin = 0;
        _profileDryFuelMax = 0;
        _profileWetFuelAvg = 0;
        _profileWetFuelMin = 0;
        _profileWetFuelMax = 0;
        _profileDrySamples = 0;
        _profileWetSamples = 0;
        _baseDryFuelPerLap = 0;

        UpdateProfileFuelChoiceDisplays();
        UpdateFuelBurnSummaries();
    }

    private void ApplySourceWetFactorFromSource()
    {
        var source = SourceWetFactorPercent;
        if (source.HasValue)
        {
            WetFactorPercent = source.Value;
        }
    }

    private void ApplyWetFactor()
    {
        if (IsWet)
        {
            ApplySourceUpdate(() =>
            {
                FuelPerLap = _baseDryFuelPerLap * (WetFactorPercent / 100.0);
            });
        }
        UpdateProfileFuelChoiceDisplays();
    }

    private void UpdateProfileBestLapForCondition(TrackStats ts = null)
    {
        if (ts == null)
        {
            ts = SelectedTrackStats ?? ResolveSelectedTrackStats();
        }

        int? ms = ts?.GetConditionOnlyBestLapMs(IsWet);
        if (ms.HasValue && ms.Value > 0)
        {
            _loadedBestLapTimeSeconds = ms.Value / 1000.0;
            IsPersonalBestAvailable = true;
            var formatted = TimeSpan.FromMilliseconds(ms.Value).ToString(@"m\:ss\.fff");
            HistoricalBestLapDisplay = formatted;
            LiveBestLapDisplay = formatted;
        }
        else
        {
            _loadedBestLapTimeSeconds = 0;
            IsPersonalBestAvailable = false;
            HistoricalBestLapDisplay = "-";
            LiveBestLapDisplay = "-";
        }

        OnPropertyChanged(nameof(IsPersonalBestAvailable));
        OnPropertyChanged(nameof(HistoricalBestLapDisplay));
    }

    private void UpdateProfileAverageDisplaysForCondition(TrackStats ts = null)
    {
        if (ts == null)
        {
            ts = SelectedTrackStats ?? ResolveSelectedTrackStats();
        }

        var dryLap = ts?.AvgLapTimeDry;
        var wetLap = ts?.AvgLapTimeWet;
        var dryFuel = ts?.AvgFuelPerLapDry;
        var wetFuel = ts?.AvgFuelPerLapWet;

        ProfileAvgLapTimeDisplay = IsDry
            ? (dryLap.HasValue && dryLap.Value > 0
                ? TimeSpan.FromMilliseconds(dryLap.Value).ToString(@"m\:ss\.fff")
                : "-")
            : (wetLap.HasValue && wetLap.Value > 0
                ? TimeSpan.FromMilliseconds(wetLap.Value).ToString(@"m\:ss\.fff")
                : "-");

        ProfileAvgFuelDisplay = IsDry
            ? (dryFuel.HasValue && dryFuel.Value > 0 ? $"{dryFuel.Value:F2}L" : "-")
            : (wetFuel.HasValue && wetFuel.Value > 0 ? $"{wetFuel.Value:F2}L" : "-");

        ProfileAvgDryLapTimeDisplay = (dryLap.HasValue && dryLap.Value > 0)
            ? TimeSpan.FromMilliseconds(dryLap.Value).ToString(@"m\:ss\.fff")
            : "-";

        ProfileAvgDryFuelDisplay = (dryFuel.HasValue && dryFuel.Value > 0)
            ? dryFuel.Value.ToString("F2") + "L"
            : "-";

        HasProfileFuelPerLap = (dryFuel.HasValue && dryFuel.Value > 0) || (wetFuel.HasValue && wetFuel.Value > 0);

        OnPropertyChanged(nameof(ProfileAvgLapTimeDisplay));
        OnPropertyChanged(nameof(ProfileAvgFuelDisplay));
        OnPropertyChanged(nameof(ProfileAvgDryLapTimeDisplay));
        OnPropertyChanged(nameof(ProfileAvgDryFuelDisplay));
        OnPropertyChanged(nameof(ShowProfileLapHelper));
    }

    private void RefreshProfilePlanningData()
    {
        if (SelectedPlanningSourceMode == PlanningSourceMode.Profile)
        {
            ApplyPlanningSourceToAutoFields(applyLapTime: true, applyFuel: true);
            return;
        }

        // Maintain live/manual values unless the user left the auto fields untouched.
        if (!IsFuelPerLapManual)
        {
            if (IsWet)
            {
                ApplyWetFactor();
            }
            else
            {
                ApplySourceUpdate(() =>
                {
                    FuelPerLap = _baseDryFuelPerLap;
                    FuelPerLapText = _baseDryFuelPerLap.ToString("0.00", CultureInfo.InvariantCulture);
                });
            }
        }

            if (!IsEstimatedLapTimeManual)
            {
                // In LiveSnapshot mode, lap time should come from planning source auto-apply logic
                // (live if available, else profile fallback).
                ApplyPlanningSourceToAutoFields(applyLapTime: true, applyFuel: false);
            }
        }

        private void RefreshConditionParameters()
        {
            if (_isRefreshingConditionParameters) return;
            _isRefreshingConditionParameters = true;
            try
            {
                var car = SelectedCarProfile;
                var ts = SelectedTrackStats ?? ResolveSelectedTrackStats();
                bool isWet = IsWet;

                var carMultipliers = car?.GetConditionMultipliers(isWet);
                var trackMultipliers = ts?.GetConditionMultipliers(isWet);

                double defaultFormation = carMultipliers?.FormationLapBurnLiters ?? 1.5;
                double targetFormation = trackMultipliers?.FormationLapBurnLiters ?? defaultFormation;

                if (targetFormation > 0 && Math.Abs(FormationLapFuelLiters - targetFormation) > 0.01)
                {
                    FormationLapFuelLiters = targetFormation;
                }

                if (isWet)
                {
                    double fallbackWet = 90.0;
                    double? trackWetMultiplier = ts != null && ts.HasWetFuelMultiplier
                        ? (double?)ts.WetFuelMultiplier
                        : null;
                    double targetWet = trackWetMultiplier ?? trackMultipliers?.WetFactorPercent ?? fallbackWet;
                    if (targetWet > 0 && Math.Abs(WetFactorPercent - targetWet) > 0.01)
                    {
                        WetFactorPercent = targetWet;
                    }
                }

                // --- Refuel timing (defensive clamps to prevent absurd stop times from bad units/data) ---
                var baseSec = trackMultipliers?.RefuelSecondsBase ?? carMultipliers?.RefuelSecondsBase ?? 0.0;
                var perLiter = trackMultipliers?.RefuelSecondsPerLiter ?? carMultipliers?.RefuelSecondsPerLiter ?? 0.0;
                var perSquare = trackMultipliers?.RefuelSecondsPerSquare ?? carMultipliers?.RefuelSecondsPerSquare ?? 0.0;

                // Clamp ranges (conservative, avoids UI showing nonsense if profile data is wrong)
                if (double.IsNaN(baseSec) || double.IsInfinity(baseSec) || baseSec < 0 || baseSec > 60) baseSec = 0.0;
                if (double.IsNaN(perLiter) || double.IsInfinity(perLiter) || perLiter < 0 || perLiter > 5) perLiter = 0.0;
                if (double.IsNaN(perSquare) || double.IsInfinity(perSquare) || perSquare < 0 || perSquare > 1) perSquare = 0.0;

                // Prefer assigning via properties if they exist (ensures PropertyChanged/UI updates),
                // otherwise fall back to backing fields.
                try { ConditionRefuelBaseSeconds = baseSec; } catch { _conditionRefuelBaseSeconds = baseSec; }
                try { ConditionRefuelSecondsPerLiter = perLiter; } catch { _conditionRefuelSecondsPerLiter = perLiter; }
                try { ConditionRefuelSecondsPerSquare = perSquare; } catch { _conditionRefuelSecondsPerSquare = perSquare; }
            }
            finally
            {
                _isRefreshingConditionParameters = false;
            }

            RaiseSourceWetFactorIndicators();
        }

        private void RefreshLiveMaxFuelDisplays(double liveMaxFuel)
    {
        _liveMaxFuel = liveMaxFuel;
        _liveFuelTankLiters = liveMaxFuel;

        LiveFuelTankSizeDisplay = liveMaxFuel > 0 ? $"{liveMaxFuel:F1}L" : "—";
        DetectedMaxFuelDisplay = liveMaxFuel > 0 ? $"(Detected Max: {liveMaxFuel:F1}L)" : "(Detected Max: —)";

        OnPropertyChanged(nameof(DetectedMaxFuelDisplay));
        OnPropertyChanged(nameof(IsMaxFuelOverrideTooHigh));
        OnPropertyChanged(nameof(MaxFuelOverrideDisplayValue));
        OnPropertyChanged(nameof(MaxFuelOverrideMaximum));
        OnPropertyChanged(nameof(LiveTankCapacityStatus));
        OnPropertyChanged(nameof(IsLiveTankOverridingPreset));
        OnPropertyChanged(nameof(LivePresetOverrideStatus));
        CommandManager.InvalidateRequerySuggested();
    }

    public void UpdateLiveDisplay(double liveMaxFuel)
    {
        bool? isConnected = GetGameConnectedOrNull();
        if (isConnected.HasValue && !isConnected.Value)
        {
            SimHub.Logging.Current.Info("[LalaPlugin:Strategy] UpdateLiveDisplay: disconnected -> reset snapshot displays.");
            ResetSnapshotDisplays();
            return;
        }

        RefreshLiveMaxFuelDisplays(liveMaxFuel);
        SimHub.Logging.Current.Info($"[LalaPlugin:Strategy] UpdateLiveDisplay: live max tank refresh {liveMaxFuel:F2}L.");

        OnPropertyChanged(nameof(LiveTankCapacityStatus));
        OnPropertyChanged(nameof(IsLiveTankOverridingPreset));
        OnPropertyChanged(nameof(LivePresetOverrideStatus));
        RequestStrategyRecalc();
    }

    public void CalculateStrategy()
    {
        void ClearInvalidPlan()
        {
            LastLapsLappedExpected = null;
            TotalFuelNeeded = 0.0;
            RequiredPitStops = 0;
            FirstStopTimeLoss = 0.0;
            StintBreakdown = "";
            _comparisonRace = null;
            UpdateComparison();
            ExtraTimeAfterLeader = "N/A";
            StrategyLeaderExtraSecondsAfterZero = 0.0;
            StrategyDriverExtraSecondsAfterZero = 0.0;
            FirstStintFuel = 0.0;
            PlannerNextAddLitres = 0.0;
            PlannerTankBasisLitres = 0.0;
            FundedRaceLaps = 0;
            TimedFuelLaps = 0;
            LiveDriverExtraSecondsAfterZero = 0;
        }
        var ts = _plugin.ProfilesViewModel.TryGetCarTrack(SelectedCarProfile?.ProfileName, SelectedTrack);
            bool usingDefaultProfile = false;
            if (ts == null)
            {
                // fall back to default profile track (if you have one), or leave current values
                var defaultProfile = _plugin.ProfilesViewModel.GetProfileForCar("Default Settings");
                ts = defaultProfile?.FindTrack("default");
                usingDefaultProfile = (ts != null);
            }

            double fuelPerLap = FuelPerLap;
            bool liveTankOwned = SelectedPlanningMode == PlanningMode.Live;
            bool hasTankCapacity = TryGetEffectiveTankCapacity(out double effectiveTankCapacity, out _);
            double maxFuelLimit = hasTankCapacity ? effectiveTankCapacity : 0.0;

            double laneLoss = PitLaneTimeLoss; // use the current value directly

            double playerPace = ParseLapTime(EstimatedLapTime);          // your estimated lap time
            bool leaderPaceAvailable = SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot
                ? (_hasLiveLeaderDelta || _hasStoredLeaderDelta)
                : LeaderDeltaSeconds > 0.0;
            double appliedDelta = SelectedPlanningSourceMode == PlanningSourceMode.LiveSnapshot
                ? (_hasLiveLeaderDelta ? LiveLeaderDeltaSeconds : _storedLeaderDeltaSeconds)
                : LeaderDeltaSeconds;
            double estimatedLeaderPace = leaderPaceAvailable
                ? playerPace - appliedDelta                       // leader pace (your pace - delta)
                : playerPace;                                           // fall back to your pace when no leader data

            if (appliedDelta > 0.0 && playerPace > 0.0)
            {
                double leaderLap = estimatedLeaderPace;
                bool shouldLog = Math.Abs(leaderLap - _lastLoggedStrategyLeaderLap) > 0.01 ||
                                 Math.Abs(playerPace - _lastLoggedStrategyEstLap) > 0.01 ||
                                 Math.Abs(appliedDelta - _lastLoggedLeaderDeltaSeconds) > 0.01;
                if (shouldLog)
                {
                    SimHub.Logging.Current.Info(string.Format(
                        "[LalaPlugin:Leader Lap] CalculateStrategy: estLap={0:F3}, leaderDelta={1:F3}, leaderLap={2:F3}",
                        playerPace,
                        appliedDelta,
                        leaderLap));

                    _lastLoggedStrategyLeaderLap = leaderLap;
                    _lastLoggedStrategyEstLap = playerPace;
                    _lastLoggedLeaderDeltaSeconds = appliedDelta;
                }
            }

            // --- Validation guards ---------------------------------------------------
            
            bool lapInvalid = double.IsNaN(playerPace) || double.IsInfinity(playerPace) ||
                              playerPace <= 0.0 || playerPace < 20.0 || playerPace > 900.0;

            bool leaderInvalid = leaderPaceAvailable && (double.IsNaN(estimatedLeaderPace) || double.IsInfinity(estimatedLeaderPace) ||
                                 estimatedLeaderPace <= 0.0 || estimatedLeaderPace < 20.0 || estimatedLeaderPace > 900.0);

            bool fuelInvalid = double.IsNaN(fuelPerLap) || double.IsInfinity(fuelPerLap) ||
                               fuelPerLap <= 0.0 || fuelPerLap > 50.0;

            bool liveCapMissing = liveTankOwned && !hasTankCapacity;
            double maxAllowed = !liveTankOwned && SelectedCarProfile != null
                ? MaxFuelOverrideMaximum
                : 500.0;
            bool tankInvalid = liveCapMissing ||
                               double.IsNaN(maxFuelLimit) || double.IsInfinity(maxFuelLimit) ||
                               maxFuelLimit <= 0.0 || maxFuelLimit > maxAllowed;

            PlannerTankBasisLitres = tankInvalid ? 0.0 : maxFuelLimit;

            if (lapInvalid)
            {
                ValidationMessage = "Error: Your Estimated Lap Time must be between 20s and 900s.";
            }
            else if (leaderInvalid)
            {
                ValidationMessage = "Error: Leader pace must be between 20s and 900s (check your delta).";
            }
            else if (fuelInvalid)
            {
                ValidationMessage = "Error: Fuel per Lap must be greater than zero and under 50L.";
            }
            else if (tankInvalid)
            {
                ValidationMessage = liveCapMissing
                    ? "Error: Live or preset max tank capacity unavailable."
                    : $"Error: Max Fuel Override must be between 0 and {maxAllowed:F1} litres.";
            }
            else
            {
                ValidationMessage = "";
            }

            if (IsValidationMessageVisible)
            {
                ClearInvalidPlan();
                return;
            }
            // ------------------------------------------------------------------------

            bool hasEffectiveRaceBasis = TryGetEffectiveRaceBasis(out bool effectiveRaceIsTimeLimited, out double effectiveRaceLength);
            if (!hasEffectiveRaceBasis || effectiveRaceLength <= 0.0)
            {
                ValidationMessage = IsPlanningModeLive
                    ? "Error: Live race definition and preset fallback unavailable."
                    : IsRaceBasisPreset && _appliedPreset == null
                    ? "Error: Select a race preset."
                    : IsLiveDetectRace
                    ? "Error: Live Detect race definition unavailable."
                    : "Error: Race length must be greater than zero.";
            }

            else if (!effectiveRaceIsTimeLimited && (effectiveRaceLength != Math.Truncate(effectiveRaceLength)
                || effectiveRaceLength > MaxRaceLaps))
            {
                ValidationMessage = "Error: Race laps must be a whole number from 1 to 100,000.";
            }

            if (IsValidationMessageVisible)
            {
                ClearInvalidPlan();
                return;
            }

            double clock = effectiveRaceIsTimeLimited ? effectiveRaceLength * 60.0 : 0.0;
            double leaderPace = Math.Min(playerPace, estimatedLeaderPace);
            double reserve = ReserveLitres(fuelPerLap);
            var leader = effectiveRaceIsTimeLimited
                ? SolveCrossing(clock, leaderPace, fuelPerLap, 0, maxFuelLimit, laneLoss)
                : CalculateSingleStrategy((int)effectiveRaceLength, fuelPerLap, leaderPace, laneLoss, maxFuelLimit, 0);
            var race = new RaceReference
            {
                Clock = clock, Leader = leader, Burn = fuelPerLap, Tank = maxFuelLimit, Lane = laneLoss
            };
            if (leader.Error == null && effectiveRaceIsTimeLimited && SameInstant(leader.TotalTime, clock))
                race.LaterLeader = SolveCrossing(clock, leaderPace, fuelPerLap, 0, maxFuelLimit, laneLoss, true);

            var plan = leader.Error == null ? SolvePlayer(race, playerPace, fuelPerLap, reserve, false) : leader;
            if (plan.Error != null)
            {
                ValidationMessage = plan.Error;
                ClearInvalidPlan();
                return;
            }

            int fundedLaps = plan.FundedLaps;
            FundedRaceLaps = fundedLaps;
            TimedFuelLaps = effectiveRaceIsTimeLimited ? fundedLaps : 0;
            TotalFuelNeeded = plan.TotalFuel;
            RequiredPitStops = plan.Stops;
            FirstStintFuel = plan.FirstStintFuel;
            PlannerNextAddLitres = plan.Stops > 0 ? plan.Visits[0].Add : 0;
            FirstStopTimeLoss = plan.Stops > 0 ? plan.Visits[0].Loss : 0;
            ApplyStrategyDriveTimeAfterZero(clock, effectiveRaceIsTimeLimited ? leader : null, plan);
            // Publish nominal base crossings only. Coverage and saving cannot change the deficit.
            int expected = Math.Max(0, leader.PlayerLaps - plan.PlayerLaps);
            LastLapsLappedExpected = expected;
            StintBreakdown = DescribeStrategy(plan, leader, clock, fuelPerLap, reserve, expected);

            race.Standard = plan;
            StandardScenario = null;
            _comparisonRace = race;
            UpdateComparison();
        }

    // These schedules belong to the last valid Standard calculation. Simulator
    // edits only read them. FinishAt always receives a fresh player ledger.
    private sealed class RaceReference
    {
        public double Clock, Burn, Tank, Lane;
        public StrategyResult Leader, LaterLeader, Standard;
    }

    private RaceReference _comparisonRace;

    private StrategyResult SolvePlayer(RaceReference race, double pace, double burn, double reserve, bool saving)
    {
        var leader = race.Leader;
        if (race.Clock > 0)
        {
            StrategyResult TimedPlayer(StrategyResult reference, bool strict)
            {
                if (reference.Error != null) return reference;
                if (saving && (strict || !SameInstant(reference.TotalTime, race.Clock)))
                {
                    var own = SolveCrossing(race.Clock, pace, burn, reserve, race.Tank, race.Lane, strict);
                    // Earlier service can put Saving in front. An earlier crossing
                    // a lap behind the benchmark cannot establish leadership.
                    if (own.Error == null && own.PlayerLaps >= reference.PlayerLaps &&
                        !Reached(own.TotalTime, reference.TotalTime, false))
                    {
                        own.EffectiveLeader = true;
                        return own;
                    }
                }
                return SolveCrossing(reference.TotalTime, pace, burn, reserve, race.Tank, race.Lane);
            }

            var result = TimedPlayer(leader, false);
            if (result.Error != null) return result;
            bool ownTie = result.EffectiveLeader && SameInstant(result.TotalTime, race.Clock);
            if (!ownTie && race.LaterLeader == null) return result;

            var cover = TimedPlayer(race.LaterLeader ?? leader, true);
            if (cover.Error != null)
            {
                if (!saving) return cover;
                result.Uncertain = true;
            }
            else if (cover.TotalFuel > result.TotalFuel)
            {
                if (cover.Stops != result.Stops)
                {
                    result.Conditional = cover;
                    // A tie at expiry can change who governs the race as well
                    // as the visit count. Do not price a disputed win.
                    if (ownTie) result.Uncertain = true;
                }
                else
                {
                    var replay = FinishAt(cover, ownTie ? race.Clock : leader.TotalTime);
                    if (!saving) return replay;
                    if (replay.Error == null && replay.PlayerLaps == result.PlayerLaps)
                    {
                        replay.EffectiveLeader = result.EffectiveLeader;
                        return replay;
                    }
                    result.Uncertain = true;
                }
            }
            return result;
        }

        int cap = leader.PlayerLaps;
        var plan = SolveCrossing(leader.TotalTime, pace, burn, reserve, race.Tank, race.Lane, winningLaps: cap);
        if (plan.Error == null && plan.PlayerLaps < cap && SameInstant(plan.TotalTime, leader.TotalTime))
        {
            var cover = SolveCrossing(leader.TotalTime, pace, burn, reserve, race.Tank, race.Lane,
                strict: true, winningLaps: cap);
            if (cover.Error != null) plan.Uncertain = true;
            else if (cover.FundedLaps > plan.FundedLaps)
            {
                if (cover.Stops == plan.Stops)
                {
                    var replay = FinishAt(cover, leader.TotalTime);
                    if (replay.Error == null && replay.PlayerLaps == plan.PlayerLaps)
                        return replay;
                    plan.Uncertain = true;
                }
                else if (cover.Stops > plan.Stops)
                    plan.Conditional = cover;
            }
        }
        return plan;
    }

    // Presentation snapshots are local WPF bindings, never planner handoff values.
    public sealed class ScenarioView
    {
        public double Burn { get; internal set; }
        public double Pace { get; internal set; }
        public int Laps { get; internal set; }
        public int Funded { get; internal set; }
        public int Down { get; internal set; }
        public int Stops { get; internal set; }
        public double Supplied { get; internal set; }
        public double Start { get; internal set; }
        public double Pit { get; internal set; }
        public double Reserve { get; internal set; }
        public string Notes { get; internal set; }
        public double RaceFuel => Laps * Burn;
        public double Drive => Laps * Pace;
        public double Elapsed => Drive + Pit;
        public string Distance => Funded == Laps ? Laps.ToString() : $"{Laps} ({Funded} funded)";
        public string LapTime => Duration(Pace);
        public string DrivingTime => Duration(Drive);
        public string ElapsedTime => Duration(Elapsed);
        private static string Duration(double seconds)
        {
            long ms = (long)Math.Round(seconds * 1000);
            return $"{ms / 3600000}:{ms / 60000 % 60:00}:{ms / 1000 % 60:00}.{ms % 1000:000}";
        }
    }

    public bool IsSimulatorExpanded
    {
        get => _plugin?.Settings?.FuelSimulatorExpanded ?? false;
        set
        {
            var settings = _plugin?.Settings;
            if (settings == null || settings.FuelSimulatorExpanded == value) return;
            settings.FuelSimulatorExpanded = value;
            OnPropertyChanged();
        }
    }

    public ScenarioView StandardScenario { get; private set; }
    public ScenarioView SavingScenario { get; private set; }
    public string SimulatorSummary { get; private set; }
    public string SimulatorNotice { get; private set; }
    public string BreakEvenText { get; private set; }
    public double? BreakEvenSeconds { get; private set; }
    public double? NetSeconds { get; private set; }

    private ScenarioView DescribeScenario(StrategyResult plan, double burn)
    {
        var leader = _comparisonRace.Leader;
        int down = Math.Max(0, leader.PlayerLaps - plan.PlayerLaps);
        var notes = new List<string>();
        double reserve = ReserveLitres(burn);
        if (FormationLapFuelLiters > 0) notes.Add($"Formation {FormationLapFuelLiters:0.##} L");
        if (reserve > 0) notes.Add($"Reserve {reserve:0.##} L");
        if (plan.FundedLaps > plan.PlayerLaps) notes.Add($"Coverage {(plan.FundedLaps - plan.PlayerLaps) * burn:0.##} L");
        if (down > 0) notes.Add("Sustained losses " + DescribeLapLosses(plan, leader, down));
        if (plan.EffectiveLeader) notes.Add("Earlier eligible leader finish");
        var extra = plan.Conditional;
        if (extra != null)
            notes.Add($"If extended to {extra.PlayerLaps} laps: {extra.TotalFuel:0.##} L, {extra.Stops} " +
                (extra.Stops == 1 ? "stop" : "stops"));
        return new ScenarioView
        {
            Burn = burn, Pace = plan.Pace, Laps = plan.PlayerLaps, Funded = plan.FundedLaps,
            Down = down, Stops = plan.Stops, Supplied = plan.TotalFuel, Start = plan.FirstStintFuel,
            Pit = plan.Visits.Sum(v => v.Loss), Reserve = reserve, Notes = notes.Count == 0 ? "" :
                (plan == _comparisonRace.Standard ? "Standard · " : "Saving · ") + string.Join("  •  ", notes)
        };
    }

    private static string TimeChange(double seconds)
    {
        if (Math.Round(seconds, 3) == 0) return "No time difference";
        return $"{Math.Abs(seconds):0.00#} s " + (seconds < 0 ? "saved" : "lost");
    }

    private void UpdateComparison()
    {
        var race = _comparisonRace;
        SavingScenario = null;
        NetSeconds = BreakEvenSeconds = null;
        StopsSaved = 0;
        TotalTimeDifference = "N/A";
        BreakEvenText = "Unavailable";
        SimulatorSummary = "";
        SimulatorNotice = "";
        if (race == null)
        {
            StandardScenario = null;
            SimulatorNotice = "Waiting for a valid Standard plan.";
        }
        else
        {
            if (StandardScenario == null) StandardScenario = DescribeScenario(race.Standard, race.Burn);
            double burn = race.Burn - FuelSaveTarget;
            string input = TimeLossPerLapOfFuelSave?.Trim().Replace(',', '.');
            if (!(FuelSaveTarget >= 0 && FuelSaveTarget <= 1 && burn > 0))
                SimulatorNotice = "Choose a saving from 0 to 1 L/lap below the Standard burn.";
            else if (input == null || !TimeSpan.TryParseExact(input, PenaltyFormats, CultureInfo.InvariantCulture, out var duration))
                SimulatorNotice = "Enter a valid pace loss (m:ss.fff), including 0:00.000 for zero.";
            else
            {
                var saving = SolvePlayer(race, race.Standard.Pace + duration.TotalSeconds, burn, ReserveLitres(burn), true);
                if (saving.Error != null) SimulatorNotice = "Saving unavailable. " + saving.Error;
                else CompareScenarios(saving, burn);
            }
        }
        OnPropertyChanged(nameof(StandardScenario));
        OnPropertyChanged(nameof(SavingScenario));
        OnPropertyChanged(nameof(SimulatorSummary));
        OnPropertyChanged(nameof(SimulatorNotice));
        OnPropertyChanged(nameof(BreakEvenText));
        OnPropertyChanged(nameof(BreakEvenSeconds));
        OnPropertyChanged(nameof(NetSeconds));
    }

    private static readonly string[] PenaltyFormats =
    {
        @"m\:ss", @"m\:ss\.f", @"m\:ss\.ff", @"m\:ss\.fff",
        @"mm\:ss", @"mm\:ss\.f", @"mm\:ss\.ff", @"mm\:ss\.fff"
    };

    private void CompareScenarios(StrategyResult saving, double burn)
    {
        var standard = _comparisonRace.Standard;
        var a = StandardScenario;
        var b = SavingScenario = DescribeScenario(saving, burn);
        StopsSaved = a.Stops - b.Stops;
        int count = Math.Abs(StopsSaved);
        string visits = count == 0 ? "Same number of stops" :
            $"{count} {(StopsSaved > 0 ? "fewer" : "additional")} {(count == 1 ? "stop" : "stops")}";
        double common = Math.Min(a.Laps, b.Laps) * FuelSaveTarget;
        int delta = b.Laps - a.Laps;
        double supply = a.Supplied - b.Supplied;
        string fuel = Math.Round(supply, 3) == 0 ? "Same supply" :
            $"{Math.Abs(supply):0.00#} L {(supply > 0 ? "less" : "more")} supplied";
        SimulatorSummary = $"{fuel}   •   {visits}";
        if (delta != 0)
        {
            int laps = Math.Abs(delta);
            double distance = laps * (delta < 0 ? a.Burn : b.Burn);
            SimulatorNotice = $"Saving completes {laps} {(delta < 0 ? "fewer" : "additional")} " +
                $"{(laps == 1 ? "lap" : "laps")}. Expected laps down {a.Down} → {b.Down}. Times cover different distances.";
            SimulatorSummary += $"\nLower burn saves {common:0.00#} L on shared laps. Distance " +
                $"{(delta < 0 ? "reduces" : "adds")} {distance:0.00#} L of racing fuel.";
            return;
        }

        if (standard.Uncertain || saving.Uncertain)
        {
            SimulatorNotice = "Finish coverage uncertain. No time verdict.";
            return;
        }
        if (standard.Conditional != null || saving.Conditional != null)
            SimulatorNotice = "Nominal comparison only. An extended finish may require another stop.";
        double pitSaved = a.Pit - b.Pit;
        SimulatorSummary += $"\nDriving · {TimeChange(b.Drive - a.Drive)}     Pit · {TimeChange(-pitSaved)}";
        double net = saving.TotalTime - standard.TotalTime;
        NetSeconds = net;
        TotalTimeDifference = TimeChange(net);
        double threshold = pitSaved / a.Laps;
        BreakEvenSeconds = threshold;
        BreakEvenText = Math.Round(threshold, 3) == 0 ? "No pace loss affordable" :
            threshold < 0 ? $"{-threshold:0.000} s/lap gain needed" : $"{threshold:0.000} s/lap";
    }

    private double ReserveLitres(double burn) => IsContingencyInLaps ? ContingencyValue * burn : ContingencyValue;

    // Relative numerical noise only. This is not a race-control time window.
    private static bool SameInstant(double a, double b) => Math.Abs(a - b) <= 1e-12 * Math.Max(1, Math.Abs(b));

    private static bool Reached(double crossing, double target, bool strict) =>
        SameInstant(crossing, target) ? !strict : crossing > target;

    private StrategyResult SolveCrossing(double target, double pace, double burn, double reserve,
        double tank, double lane, bool strict = false, int winningLaps = 0)
    {
        // With non-negative service, even uninterrupted running bounds the distance.
        // Full prefix fills followed by a growing final shortfall give non-decreasing
        // service cost. Search the first sufficient ledger, never iterate a stop guess.
        double upper = Math.Ceiling(target / pace) + (strict ? 1 : 0);
        if (winningLaps > 0) upper = Math.Min(upper, winningLaps);
        if (!(upper >= 1 && upper <= MaxRaceLaps && lane >= 0 && !double.IsInfinity(lane)))
            return new StrategyResult { Error = "Error: Invalid race duration or lane loss." };

        // A one-lap plan may be infeasible when formation and reserve cannot
        // coexist on the starting tank. Never probe it when it cannot reach the target.
        int low = winningLaps == 1 || Reached(pace, target, strict) ? 1 : 2;
        int high = (int)upper;
        while (low < high)
        {
            int mid = low + (high - low) / 2;
            var trial = CalculateSingleStrategy(mid, burn, pace, lane, tank, reserve);
            if (trial.Error != null)
                return trial;
            if (Reached(trial.TotalTime, target, strict)) high = mid;
            else low = mid + 1;
        }

        var result = CalculateSingleStrategy(low, burn, pace, lane, tank, reserve);
        if (result.Error != null) return result;
        // Reaching the prescribed distance first wins, even if the estimated P1 is still running.
        if (low == winningLaps && !Reached(result.TotalTime, target, strict)) return result;
        return FinishAt(result, target, strict: strict);
    }

    // When N-1's minimum fill finishes too early but N's fill delays crossing N-1
    // past the target, retain the necessary fill and its surplus. Never visit after finish.
    private static StrategyResult FinishAt(StrategyResult plan, double target, bool strict = false)
    {
        double delay = 0;
        int visit = 0;
        for (int lap = 1; lap <= plan.PlayerLaps; lap++)
        {
            double crossing = lap * plan.Pace + delay;
            if (Reached(crossing, target, strict))
            {
                if (visit != plan.Stops)
                    return new StrategyResult { Error = "Error: Planned stop would follow the finish." };

                plan.PlayerLaps = lap;
                plan.TotalTime = crossing;
                return plan;
            }
            if (visit < plan.Stops && plan.Visits[visit].AfterLap == lap)
                delay += plan.Visits[visit++].Loss;
        }
        return new StrategyResult { Error = "Error: Plan does not reach the finish." };
    }

    private void ApplyStrategyDriveTimeAfterZero(double clock, StrategyResult leader, StrategyResult plan)
    {
        StrategyLeaderExtraSecondsAfterZero = leader == null || SameInstant(leader.TotalTime, clock)
            ? 0 : Math.Max(0, leader.TotalTime - clock);
        double drive = leader == null || SameInstant(plan.TotalTime, clock) ? 0 : Math.Max(0, plan.TotalTime - clock);
        foreach (var visit in plan.Visits)
            drive -= Math.Max(0, visit.Start + visit.Loss - Math.Max(clock, visit.Start));
        StrategyDriverExtraSecondsAfterZero = Math.Max(0, drive);
        LiveDriverExtraSecondsAfterZero = StrategyDriverExtraSecondsAfterZero;
        ExtraTimeAfterLeader = leader == null ? "N/A" :
            TimeSpan.FromSeconds(StrategyDriverExtraSecondsAfterZero).ToString(@"h\:mm\:ss\.fff");
    }

    // The prefix stays greedy. Only split when the remaining distance needs zero stops
    // without reserve and one with it. The final tank bounds the shorter half.
    private static int DepartureLaps(int remaining, double aboard, double burn, double reserve, double tank, double tolerance)
    {
        if (remaining * burn > aboard + tolerance)
            return (int)Math.Floor((aboard + tolerance) / burn);
        if (remaining * burn + reserve <= aboard + tolerance)
            return remaining;

        int last = (int)Math.Min(remaining / 2, Math.Floor((tank - reserve + tolerance) / burn));
        return last > 0 ? remaining - last : 0;
    }

    // Shared #882 ledger. Allocation is side-effect free, including provisional timed candidates.
    private StrategyResult CalculateSingleStrategy(int totalLaps, double fuelPerLap, double playerPaceSeconds,
        double pitLaneTimeLoss, double maxFuelLimit, double contingencyFuel)
    {
        var result = new StrategyResult { PlayerLaps = totalLaps, FundedLaps = totalLaps, Pace = playerPaceSeconds };
        result.TotalFuel = totalLaps * fuelPerLap + contingencyFuel + FormationLapFuelLiters;
        double tolerance = Math.Min(maxFuelLimit, fuelPerLap) * 1e-12;
        if (!(totalLaps >= 1 && fuelPerLap > 0 && FormationLapFuelLiters >= 0 && contingencyFuel >= 0)
            || double.IsInfinity(result.TotalFuel))
            return new StrategyResult { Error = "Error: Invalid lap distance or fuel allowances." };
        if (FormationLapFuelLiters + fuelPerLap > maxFuelLimit + tolerance)
            return new StrategyResult { Error = "Error: Not enough fuel for one racing lap after formation." };
        if (contingencyFuel + fuelPerLap > maxFuelLimit + tolerance)
            return new StrategyResult { Error = "Error: Final lap and reserve exceed tank capacity." };

        result.FirstStintFuel = Math.Min(result.TotalFuel, maxFuelLimit);
        double supplied = result.FirstStintFuel;
        double aboard = supplied - FormationLapFuelLiters;
        double delay = 0;
        int remaining = totalLaps;
        while (remaining > 0)
        {
            int stint = DepartureLaps(remaining, aboard, fuelPerLap, contingencyFuel, maxFuelLimit, tolerance);
            if (stint < 1 || stint > remaining || aboard > maxFuelLimit + tolerance)
                return new StrategyResult { Error = "Error: No feasible racing stint." };
            double residual = aboard - stint * fuelPerLap;
            if (residual < -tolerance)
                return new StrategyResult { Error = "Error: Stint exceeds available fuel." };
            aboard = Math.Max(0, residual);
            remaining -= stint;
            if (remaining == 0) break;

            double target = Math.Min(maxFuelLimit, remaining * fuelPerLap + contingencyFuel);
            double fuelToAdd = target - aboard;
            if (!(fuelToAdd > 0))
                return new StrategyResult { Error = "Error: Unnecessary refuelling stop." };
            supplied += fuelToAdd;
            aboard = target;

            double necFactorPercent = GetSelectedCarNecRefuelRatePercent();
            double refuelRateFactor = SelectedPitServiceRegulation == PitServiceRegulation.NecSimultaneous
                ? necFactorPercent / 100.0
                : 1.0;
            double effectiveRefuelRate = GetEffectiveRefuelRateLps() * refuelRateFactor;
            double refuelTime = ComputeRefuelSeconds(fuelToAdd, refuelRateFactor);
            PitServiceTimeResult serviceTime = PitServiceTimeModel.CalculateFromFuelSeconds(
                SelectedPitServiceRegulation,
                refuelTime,
                effectiveRefuelRate,
                this.EffectiveStrategyTyreTimeSeconds,
                serviceOverheadSeconds: 0.0,
                necRefuelRatePercent: necFactorPercent);
            double totalStopTime = pitLaneTimeLoss + serviceTime.CoreServiceSeconds;

            if (!(totalStopTime >= 0 && totalStopTime < TimeSpan.MaxValue.TotalSeconds))
                return new StrategyResult { Error = "Error: Invalid service time." };
            int completed = totalLaps - remaining;
            result.Visits.Add(new Visit { AfterLap = completed, Start = completed * playerPaceSeconds + delay,
                Loss = totalStopTime, Add = fuelToAdd, Refuel = refuelTime });
            delay += totalStopTime;
        }
        if (Math.Abs(aboard - contingencyFuel) > tolerance || Math.Abs(supplied - result.TotalFuel) > tolerance * totalLaps)
            return new StrategyResult { Error = "Error: Stint distance or fuel balance is invalid." };
        result.TotalTime = result.TotalDriveTime + delay;
        return result;
    }

    // Track the beginning of the current uninterrupted run for each displayed deficit.
    // A recovery cancels that threshold, even if it was first reached many stints ago.
    private static string DescribeLapLosses(StrategyResult player, StrategyResult leader, int expected)
    {
        if (expected == 0) return "None";

        var laps = new int[Math.Min(3, expected)];
        int leaderLap = 0, leaderVisit = 0, playerVisit = 0;
        double leaderDelay = 0, playerDelay = 0;
        for (int lap = 1; lap <= player.PlayerLaps; lap++)
        {
            double elapsed = lap * player.Pace + playerDelay;
            while (leaderLap < leader.PlayerLaps &&
                Reached(elapsed, (leaderLap + 1) * leader.Pace + leaderDelay, false))
            {
                leaderLap++;
                if (leaderVisit < leader.Stops && leader.Visits[leaderVisit].AfterLap == leaderLap)
                    leaderDelay += leader.Visits[leaderVisit++].Loss;
            }

            int down = leaderLap - lap;
            for (int i = 0; i < laps.Length; i++)
            {
                if (down <= i) laps[i] = 0;
                else if (laps[i] == 0) laps[i] = lap;
            }
            if (playerVisit < player.Stops && player.Visits[playerVisit].AfterLap == lap)
                playerDelay += player.Visits[playerVisit++].Loss;
        }

        string remaining = expected > laps.Length ? $" (+{expected - laps.Length} further)" : "";
        return string.Join(", ", laps.Select(lap => $"L{lap}")) + remaining;
    }

    private string DescribeStrategy(StrategyResult plan, StrategyResult leader, double clock, double burn, double reserve, int expected)
    {
        var body = new StringBuilder();
        int completed = 0;
        for (int i = 0; i <= plan.Stops; i++)
        {
            string action = $"Start {plan.FirstStintFuel:F1} litres";
            if (i > 0)
            {
                var stop = plan.Visits[i - 1];
                body.AppendLine();
                body.AppendLine();
                string suffix = BuildStopSuffix(EffectiveStrategyTyreTimeSeconds, stop.Refuel);
                body.AppendLine($"STOP {i}:   Est {stop.Loss:F1}s   Lane {PitLaneTimeLoss:F1}s   Tyres {EffectiveStrategyTyreTimeSeconds:F1}s   Fuel {stop.Refuel:F1}s  {suffix}");
                body.AppendLine();
                action = $"Add {stop.Add:F1} litres";
            }

            int end = i < plan.Stops ? plan.Visits[i].AfterLap : plan.PlayerLaps;
            int count = end - completed;
            body.Append($"STINT {i + 1}:  {count} Laps   Est {TimeSpan.FromSeconds(count * plan.Pace):hh\\:mm\\:ss}   {action}");
            completed = end;
        }

        string summary = $"Summary:  {plan.PlayerLaps} Laps";
        if (plan.Stops > 0) summary += $" | {plan.Stops} Stops";
        summary += Environment.NewLine + $"Leader distance: {leader.PlayerLaps} laps | Player distance: {plan.PlayerLaps} laps | Expected laps down: {expected}"
            + Environment.NewLine + "Predicted laps lost (indicative, completed player laps): "
            + DescribeLapLosses(plan, leader, expected);
        double race = plan.PlayerLaps * burn;
        double finish = Math.Max(0, plan.TotalFuel - FormationLapFuelLiters - race);
        summary += Environment.NewLine + $"Race {race:F2} L | Finish {finish:F2} L (reserve {reserve:F2} L, coverage {Math.Max(0, finish - reserve):F2} L)";
        summary += Environment.NewLine + $"P1 {leader.TotalTime:F3}s ({leader.Stops} stops) | Player {plan.TotalTime:F3}s | Drive {plan.TotalDriveTime:F3}s";
        if (clock > 0)
            summary += $" | After zero {Math.Max(0, plan.TotalTime - clock):F3}s elapsed";
        else if (plan.FundedLaps > plan.PlayerLaps)
            summary += $" | Funded distance: {plan.FundedLaps} laps";
        if (plan.Conditional != null)
        {
            var cover = plan.Conditional;
            summary += Environment.NewLine + $"Conditional if extended: {cover.PlayerLaps} laps, {cover.TotalFuel:F2} L total, {cover.Stops} stops";
        }
        return summary + Environment.NewLine + Environment.NewLine + body;
    }

    public double ParseLapTime(string timeString)
    {
        if (string.IsNullOrWhiteSpace(timeString)) return 0.0;

        // be tolerant to comma decimals and stray spaces
        timeString = timeString.Trim().Replace(',', '.');

        try
        {
            // sanity: still enforce 0 <= seconds < 60 like before
            var parts = timeString.Split(':');
            if (parts.Length != 2) return 0.0;

            if (!double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var secs))
                return 0.0;
            if (secs < 0.0 || secs >= 60.0) return 0.0;

            // accept m:ss, m:ss.f, m:ss.ff, m:ss.fff (and mm: variants)
            string[] formats =
            {
            @"m\:ss\.fff", @"mm\:ss\.fff",
            @"m\:ss\.ff",  @"mm\:ss\.ff",
            @"m\:ss\.f",   @"mm\:ss\.f",
            @"m\:ss",      @"mm\:ss"
        };

            foreach (var fmt in formats)
            {
                if (TimeSpan.TryParseExact(timeString, fmt, CultureInfo.InvariantCulture, TimeSpanStyles.None, out var ts))
                    return ts.TotalSeconds;
            }
        }
        catch
        {
            // ignore and fall through
        }

        return 0.0;
    }


    public bool IsLiveDetectRace
    {
        get => IsPlanningModeLive || SelectedRaceBasisMode == RaceBasisMode.LiveDetect;
        set { if (value && IsPlanningModeManual) SelectedRaceBasisMode = RaceBasisMode.LiveDetect; }
    }

    public bool IsRaceLengthEditable => IsPlanningModeManual && (IsRaceBasisLapLimited || IsRaceBasisTimeLimited);

    public void UpdateLiveDetectedRaceDefinition(string detectedSessionLabel, bool? isLapLimited, double? raceLaps, bool? isTimeLimited, double? raceMinutes)
    {
        bool hasLap = isLapLimited == true && raceLaps.HasValue && raceLaps.Value > 0.0;
        bool hasTime = isTimeLimited == true && raceMinutes.HasValue && raceMinutes.Value > 0.0;
        bool shouldRecalculate = false;

        if (hasLap)
        {
            if (_liveDetectedRaceType != RaceType.LapLimited)
            {
                shouldRecalculate = true;
            }
            _liveDetectedRaceType = RaceType.LapLimited;

            if (Math.Abs(_lastLiveDetectedRaceLaps - raceLaps.Value) > 0.001)
            {
                shouldRecalculate = true;
            }
            _lastLiveDetectedRaceLaps = raceLaps.Value;
            RaiseRaceBasisStateChanged(includeOwner: false);
            OnPropertyChanged(nameof(EffectiveRaceLaps));
            OnPropertyChanged(nameof(EffectiveRaceLapsMinimum));
            OnPropertyChanged(nameof(EffectiveRaceLapsMaximum));
            string helperText = string.Format(
                CultureInfo.InvariantCulture,
                "Live Detect: {0}, lap-limited, {1:0} laps",
                string.IsNullOrWhiteSpace(detectedSessionLabel) ? "declared race" : detectedSessionLabel.Trim(),
                _lastLiveDetectedRaceLaps);
            if (!string.Equals(_liveDetectHelperText, helperText, StringComparison.Ordinal))
            {
                _liveDetectHelperText = helperText;
                shouldRecalculate = true;
                OnPropertyChanged(nameof(LiveDetectHelperText));
            }
        }
        else if (hasTime)
        {
            if (_liveDetectedRaceType != RaceType.TimeLimited)
            {
                shouldRecalculate = true;
            }
            _liveDetectedRaceType = RaceType.TimeLimited;

            if (Math.Abs(_lastLiveDetectedRaceMinutes - raceMinutes.Value) > 0.001)
            {
                shouldRecalculate = true;
            }
            _lastLiveDetectedRaceMinutes = raceMinutes.Value;
            RaiseRaceBasisStateChanged(includeOwner: false);
            OnPropertyChanged(nameof(EffectiveRaceMinutes));
            OnPropertyChanged(nameof(EffectiveRaceMinutesMinimum));
            OnPropertyChanged(nameof(EffectiveRaceMinutesMaximum));
            string helperText = string.Format(
                CultureInfo.InvariantCulture,
                "Live Detect: {0}, time-limited, {1:0} min",
                string.IsNullOrWhiteSpace(detectedSessionLabel) ? "declared race" : detectedSessionLabel.Trim(),
                _lastLiveDetectedRaceMinutes);
            if (!string.Equals(_liveDetectHelperText, helperText, StringComparison.Ordinal))
            {
                _liveDetectHelperText = helperText;
                shouldRecalculate = true;
                OnPropertyChanged(nameof(LiveDetectHelperText));
            }
        }
        else
        {
            if (_liveDetectedRaceType.HasValue)
            {
                shouldRecalculate = true;
            }
            _liveDetectedRaceType = null;
            OnPropertyChanged(nameof(EffectiveRaceLaps));
            OnPropertyChanged(nameof(EffectiveRaceMinutes));
            OnPropertyChanged(nameof(EffectiveRaceLapsMinimum));
            OnPropertyChanged(nameof(EffectiveRaceLapsMaximum));
            OnPropertyChanged(nameof(EffectiveRaceMinutesMinimum));
            OnPropertyChanged(nameof(EffectiveRaceMinutesMaximum));
            RaiseRaceBasisStateChanged(includeOwner: false);
            string helperText = string.IsNullOrWhiteSpace(detectedSessionLabel)
                ? "Live Detect: no declared race found"
                : string.Format(
                    CultureInfo.InvariantCulture,
                    "Live Detect: {0}, race found, no valid length",
                    detectedSessionLabel.Trim());
            if (!string.Equals(_liveDetectHelperText, helperText, StringComparison.Ordinal))
            {
                _liveDetectHelperText = helperText;
                shouldRecalculate = true;
                OnPropertyChanged(nameof(LiveDetectHelperText));
            }
        }

        if (shouldRecalculate && IsLiveDetectRace)
        {
            RequestStrategyRecalc();
            RaisePresetStateChanged();
        }
    }
}
}
