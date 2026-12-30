// In file: CarProfiles.cs
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace LaunchPlugin
{
    public class CarProfile : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _profileName = "New Profile";
        public string ProfileName { get => _profileName; set { if (_profileName != value) { _profileName = value; OnPropertyChanged(); } } }

        // --- Launch Control Properties ---
        private double _targetLaunchRPM = 6000;
        public double TargetLaunchRPM { get => _targetLaunchRPM; set { if (_targetLaunchRPM != value) { _targetLaunchRPM = value; OnPropertyChanged(); } } }
        private double _optimalRPMTolerance = 1000;
        public double OptimalRPMTolerance { get => _optimalRPMTolerance; set { if (_optimalRPMTolerance != value) { _optimalRPMTolerance = value; OnPropertyChanged(); } } }
        private double _targetLaunchThrottle = 80.0;
        public double TargetLaunchThrottle { get => _targetLaunchThrottle; set { if (_targetLaunchThrottle != value) { _targetLaunchThrottle = value; OnPropertyChanged(); } } }
        private double _optimalThrottleTolerance = 5.0;
        public double OptimalThrottleTolerance { get => _optimalThrottleTolerance; set { if (_optimalThrottleTolerance != value) { _optimalThrottleTolerance = value; OnPropertyChanged(); } } }
        private double _targetBitePoint = 45.0;
        public double TargetBitePoint { get => _targetBitePoint; set { if (_targetBitePoint != value) { _targetBitePoint = value; OnPropertyChanged(); } } }
        private double _bitePointTolerance = 3.0;
        public double BitePointTolerance { get => _bitePointTolerance; set { if (_bitePointTolerance != value) { _bitePointTolerance = value; OnPropertyChanged(); } } }
        private double _bogDownFactorPercent = 55.0;
        public double BogDownFactorPercent { get => _bogDownFactorPercent; set { if (_bogDownFactorPercent != value) { _bogDownFactorPercent = value; OnPropertyChanged(); } } }
        private double _antiStallThreshold = 10.0;
        public double AntiStallThreshold { get => _antiStallThreshold; set { if (_antiStallThreshold != value) { _antiStallThreshold = value; OnPropertyChanged(); } } }

        // --- Fuel & Pit Properties ---
        private int _pitStrategyMode = 2;
        public int PreRaceMode
        {
            get => (_pitStrategyMode >= 0 && _pitStrategyMode <= 3) ? (_pitStrategyMode==3?2:_pitStrategyMode) : 2;
            set
            {
                int normalized = (value >= 0 && value <= 3) ? value : 2;
                if (normalized == 3) normalized = 2;
                if (_pitStrategyMode != normalized)
                {
                    _pitStrategyMode = normalized;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(LegacyPitStrategyMode));
                }
            }
        }

        // Backward compatibility for older profile JSON key.
        [JsonProperty("PitStrategyMode", NullValueHandling = NullValueHandling.Ignore)]
        public int LegacyPitStrategyMode
        {
            get => PreRaceMode;
            set => PreRaceMode = value;
        }

        // Legacy compatibility when older profile JSON includes a mandatory-stop bool.
        [JsonProperty("MandatoryStopRequired", NullValueHandling = NullValueHandling.Ignore)]
        public bool MandatoryStopRequired
        {
            get => PreRaceMode == 1;
            set => PreRaceMode = value ? 1 : 2;
        }

        private double? _legacyFuelContingencyValue;
        [JsonProperty("FuelContingencyValue", NullValueHandling = NullValueHandling.Ignore)]
        private double? LegacyFuelContingencyValue
        {
            get => _legacyFuelContingencyValue;
            set => _legacyFuelContingencyValue = value;
        }

        private bool? _legacyIsContingencyInLaps;
        [JsonProperty("IsContingencyInLaps", NullValueHandling = NullValueHandling.Ignore)]
        private bool? LegacyIsContingencyInLaps
        {
            get => _legacyIsContingencyInLaps;
            set => _legacyIsContingencyInLaps = value;
        }

        private double? _legacyWetFuelMultiplier;
        [JsonProperty("WetFuelMultiplier", NullValueHandling = NullValueHandling.Ignore)]
        private double? LegacyWetFuelMultiplier
        {
            get => _legacyWetFuelMultiplier;
            set => _legacyWetFuelMultiplier = value;
        }

        private double? _legacyRacePaceDeltaSeconds;
        [JsonProperty("RacePaceDeltaSeconds", NullValueHandling = NullValueHandling.Ignore)]
        private double? LegacyRacePaceDeltaSeconds
        {
            get => _legacyRacePaceDeltaSeconds;
            set => _legacyRacePaceDeltaSeconds = value;
        }

        private double _tireChangeTime = 22;
        public double TireChangeTime { get => _tireChangeTime; set { if (_tireChangeTime != value) { _tireChangeTime = value; OnPropertyChanged(); } } }
        private bool _tireChangeTimeLocked;
        [JsonProperty]
        public bool TireChangeTimeLocked
        {
            get => _tireChangeTimeLocked;
            set
            {
                if (_tireChangeTimeLocked != value)
                {
                    _tireChangeTimeLocked = value;
                    OnPropertyChanged();
                }
            }
        }

        // --- NEW Per-Car Property ---
        private double _refuelRate = 2.7;
        public double RefuelRate { get => _refuelRate; set { if (_refuelRate != value) { _refuelRate = value; OnPropertyChanged(); } } }
        private double _necRefuelRatePercent = PitServiceTimeModel.DefaultNecRefuelRatePercent;
        [JsonProperty]
        public double NecRefuelRatePercent
        {
            get => _necRefuelRatePercent;
            set
            {
                double normalized = PitServiceTimeModel.NormalizeNecRefuelRatePercent(value);
                if (Math.Abs(_necRefuelRatePercent - normalized) > 0.0001)
                {
                    _necRefuelRatePercent = normalized;
                    OnPropertyChanged();
                }
            }
        }
        private bool _refuelRateLocked;
        [JsonProperty]
        public bool RefuelRateLocked
        {
            get => _refuelRateLocked;
            set
            {
                if (_refuelRateLocked != value)
                {
                    _refuelRateLocked = value;
                    OnPropertyChanged();
                }
            }
        }

        private double? _baseTankLitres;
        [JsonProperty]
        public double? BaseTankLitres
        {
            get => _baseTankLitres;
            set
            {
                if (_baseTankLitres != value)
                {
                    _baseTankLitres = value;
                    OnPropertyChanged();
                }
            }
        }

        private ConditionMultipliers _dryConditionMultipliers = ConditionMultipliers.CreateDefaultDry();
        private ConditionMultipliers _wetConditionMultipliers = ConditionMultipliers.CreateDefaultWet();

        [JsonProperty]
        public ConditionMultipliers DryConditionMultipliers
        {
            get => _dryConditionMultipliers;
            set
            {
                var next = value ?? ConditionMultipliers.CreateDefaultDry();
                if (!ReferenceEquals(_dryConditionMultipliers, next))
                {
                    _dryConditionMultipliers = next;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty]
        public ConditionMultipliers WetConditionMultipliers
        {
            get => _wetConditionMultipliers;
            set
            {
                var next = value ?? ConditionMultipliers.CreateDefaultWet();
                if (!ReferenceEquals(_wetConditionMultipliers, next))
                {
                    _wetConditionMultipliers = next;
                    OnPropertyChanged();
                }
            }
        }

        public ConditionMultipliers GetConditionMultipliers(bool isWet)
        {
            return isWet
                ? (WetConditionMultipliers ?? ConditionMultipliers.CreateDefaultWet())
                : (DryConditionMultipliers ?? ConditionMultipliers.CreateDefaultDry());
        }

        [JsonIgnore]
        public bool HasLegacyTrackPlannerSettings =>
            _legacyFuelContingencyValue.HasValue ||
            _legacyIsContingencyInLaps.HasValue ||
            _legacyWetFuelMultiplier.HasValue ||
            _legacyRacePaceDeltaSeconds.HasValue;

        private TrackStats GetPlannerTemplateTrack(string targetTrackKey = null)
        {
            var defaultTrack = FindTrack("default");
            if (defaultTrack != null && !string.Equals(defaultTrack.Key, targetTrackKey, StringComparison.OrdinalIgnoreCase))
            {
                return defaultTrack;
            }

            return TrackStats?.Values
                .FirstOrDefault(t =>
                    t != null &&
                    !string.Equals(t.Key, targetTrackKey, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(t.DisplayName, "Default", StringComparison.OrdinalIgnoreCase));
        }

        private void ApplyPlannerDefaultsToTrack(TrackStats targetTrack, TrackStats templateTrack = null)
        {
            if (targetTrack == null) return;

            double defaultContingency = templateTrack != null && templateTrack.HasFuelContingencyValue
                ? templateTrack.FuelContingencyValue
                : 1.5;
            bool defaultContingencyMode = templateTrack != null && templateTrack.HasContingencyMode
                ? templateTrack.IsContingencyInLaps
                : true;
            double defaultWetMultiplier = templateTrack != null && templateTrack.HasWetFuelMultiplier
                ? templateTrack.WetFuelMultiplier
                : 90.0;
            double defaultRacePaceDelta = templateTrack != null && templateTrack.HasRacePaceDeltaSeconds
                ? templateTrack.RacePaceDeltaSeconds
                : 1.2;

            targetTrack.FuelContingencyValue = defaultContingency;
            targetTrack.IsContingencyInLaps = defaultContingencyMode;
            targetTrack.WetFuelMultiplier = defaultWetMultiplier;
            targetTrack.WetPaceMultiplier = templateTrack?.WetPaceMultiplier ?? 115;
            targetTrack.RacePaceDeltaSeconds = defaultRacePaceDelta;
        }

        [JsonProperty]
        public Dictionary<string, TrackStats> TrackStats { get; set; } = new Dictionary<string, TrackStats>(System.StringComparer.OrdinalIgnoreCase);

        [JsonProperty]
        public Dictionary<string, ShiftStackData> ShiftAssistStacks { get; set; } = new Dictionary<string, ShiftStackData>(StringComparer.OrdinalIgnoreCase);

        [JsonProperty]
        public int MaxForwardGearsHint { get; set; } = 0;

        // --- Dash Display Properties ---
        private double _rejoinWarningLingerTime = 10.0;
        public double RejoinWarningLingerTime { get => _rejoinWarningLingerTime; set { if (_rejoinWarningLingerTime != value) { _rejoinWarningLingerTime = value; OnPropertyChanged(); } } }
        private double _rejoinWarningMinSpeed = 50.0;
        public double RejoinWarningMinSpeed { get => _rejoinWarningMinSpeed; set { if (_rejoinWarningMinSpeed != value) { _rejoinWarningMinSpeed = value; OnPropertyChanged(); } } }
        private double _spinYawRateThreshold = 15;
        public double SpinYawRateThreshold { get => _spinYawRateThreshold; set { if (_spinYawRateThreshold != value) { _spinYawRateThreshold = value; OnPropertyChanged(); } } }
        private double _trafficApproachWarnSeconds = 5.0;
        public double TrafficApproachWarnSeconds { get => _trafficApproachWarnSeconds; set { if (_trafficApproachWarnSeconds != value) { _trafficApproachWarnSeconds = value; OnPropertyChanged(); } } }
        private double _pitEntryDecelMps2 = 13.5;
        public double PitEntryDecelMps2 { get => _pitEntryDecelMps2; set { if (_pitEntryDecelMps2 != value) { _pitEntryDecelMps2 = value; OnPropertyChanged(); } } }
        private double _pitEntryBufferM = 15.0;
        public double PitEntryBufferM { get => _pitEntryBufferM; set { if (_pitEntryBufferM != value) { _pitEntryBufferM = value; OnPropertyChanged(); } } }

        private int _shiftAssistShiftLightMode = 2;
        [JsonProperty]
        public int ShiftAssistShiftLightMode
        {
            get => _shiftAssistShiftLightMode;
            set
            {
                int normalized = value;
                if (normalized < 0) normalized = 0;
                if (normalized > 2) normalized = 2;

                if (_shiftAssistShiftLightMode != normalized)
                {
                    _shiftAssistShiftLightMode = normalized;
                    OnPropertyChanged();
                }
            }
        }

        // --- Helper methods (unchanged and preserved) ---
        private static string CanonicalizeTrackKey(string trackKey)
        {
            return (trackKey ?? string.Empty).Trim().ToLowerInvariant();
        }

        public TrackStats FindTrack(string trackKey)
        {
            var canonicalKey = CanonicalizeTrackKey(trackKey);
            if (string.IsNullOrWhiteSpace(canonicalKey) || TrackStats == null) return null;

            // Simple, direct lookup using the TrackCode as the key.
            TrackStats.TryGetValue(canonicalKey, out var trackRecord);
            return trackRecord;
        }

        public TrackStats ResolveTrackByNameOrKey(string nameOrKey)
        {
            if (string.IsNullOrWhiteSpace(nameOrKey) || TrackStats == null) return null;


            // 1) Try as key (direct)
            var ts = FindTrack(nameOrKey);
            if (ts != null) return ts;

            // 2) Fallback: match by DisplayName (case-insensitive)

            return TrackStats.Values
                .FirstOrDefault(t => t.DisplayName?.Equals(nameOrKey, StringComparison.OrdinalIgnoreCase) == true);
        }

        public TrackStats EnsureTrack(string trackKey, string trackDisplay)
        {
            var canonicalKey = CanonicalizeTrackKey(trackKey);
            if (string.IsNullOrWhiteSpace(canonicalKey)) return null;

            if (TrackStats == null)
            {
                TrackStats = new Dictionary<string, TrackStats>(StringComparer.OrdinalIgnoreCase);
            }

            // Try to find an existing record using the reliable key.
            string existingKey = null;
            foreach (var key in TrackStats.Keys)
            {
                if (string.Equals(key, canonicalKey, StringComparison.OrdinalIgnoreCase))
                {
                    existingKey = key;
                    break;
                }
            }

            if (existingKey != null && TrackStats.TryGetValue(existingKey, out var existingRecord))
            {
                if (!string.Equals(existingKey, canonicalKey, StringComparison.Ordinal))
                {
                    TrackStats.Remove(existingKey);
                    TrackStats[canonicalKey] = existingRecord;
                }
                // Record found. Just update its DisplayName in case it has changed.
                existingRecord.DisplayName = trackDisplay;
                existingRecord.Key = canonicalKey;
                return existingRecord;
            }
            else
            {
                // No record found. Create a new one.
                var newRecord = CreateWorkingTrack(canonicalKey, trackDisplay);
                TrackStats[canonicalKey] = newRecord;
                return newRecord;
            }
        }

        internal TrackStats CreateWorkingTrack(string trackKey, string trackDisplay)
        {
            var canonicalKey = CanonicalizeTrackKey(trackKey);
            var templateTrack = GetPlannerTemplateTrack(canonicalKey);
            var newRecord = new TrackStats
            {
                Key = canonicalKey,
                DisplayName = trackDisplay,
                DryConditionMultipliers = ConditionMultipliers.CreateDefaultDry(),
                WetConditionMultipliers = ConditionMultipliers.CreateDefaultWet()
            };
            if (!HasLegacyTrackPlannerSettings || templateTrack != null)
            {
                ApplyPlannerDefaultsToTrack(newRecord, templateTrack);
            }
            return newRecord;
        }

        public bool EnsureTrackPlannerSettings(TrackStats track)
        {
            if (track == null) return false;

            bool changed = false;
            var templateTrack = GetPlannerTemplateTrack(track.Key);

            if (!track.HasFuelContingencyValue)
            {
                track.FuelContingencyValue = _legacyFuelContingencyValue
                    ?? (templateTrack != null && templateTrack.HasFuelContingencyValue ? (double?)templateTrack.FuelContingencyValue : null)
                    ?? 1.5;
                changed = true;
            }

            if (!track.HasContingencyMode)
            {
                track.IsContingencyInLaps = _legacyIsContingencyInLaps
                    ?? (templateTrack != null && templateTrack.HasContingencyMode ? (bool?)templateTrack.IsContingencyInLaps : null)
                    ?? true;
                changed = true;
            }

            if (!track.HasRacePaceDeltaSeconds)
            {
                track.RacePaceDeltaSeconds = _legacyRacePaceDeltaSeconds
                    ?? (templateTrack != null && templateTrack.HasRacePaceDeltaSeconds ? (double?)templateTrack.RacePaceDeltaSeconds : null)
                    ?? 1.2;
                changed = true;
            }

            if (!track.HasWetFuelMultiplier)
            {
                var trackWetMultiplier = track.GetConditionMultipliers(true)?.WetFactorPercent;
                var templateWetMultiplier = templateTrack != null && templateTrack.HasWetFuelMultiplier
                    ? (double?)templateTrack.WetFuelMultiplier
                    : null;
                double fallbackWet = _legacyWetFuelMultiplier
                    ?? templateWetMultiplier
                    ?? trackWetMultiplier
                    ?? 90.0;
                if (fallbackWet <= 0)
                {
                    fallbackWet = 90.0;
                }

                track.WetFuelMultiplier = fallbackWet;
                changed = true;
            }

            return changed;
        }

        public bool ClearLegacyTrackPlannerSettings()
        {
            bool changed = HasLegacyTrackPlannerSettings;
            _legacyFuelContingencyValue = null;
            _legacyIsContingencyInLaps = null;
            _legacyWetFuelMultiplier = null;
            _legacyRacePaceDeltaSeconds = null;
            return changed;
        }

        public ShiftStackData EnsureShiftStack(string gearStackId)
        {
            string key = string.IsNullOrWhiteSpace(gearStackId) ? "Default" : gearStackId.Trim();
            if (ShiftAssistStacks == null)
            {
                ShiftAssistStacks = new Dictionary<string, ShiftStackData>(StringComparer.OrdinalIgnoreCase);
            }

            ShiftStackData data;
            if (!ShiftAssistStacks.TryGetValue(key, out data) || data == null)
            {
                data = new ShiftStackData();
                ShiftAssistStacks[key] = data;
            }

            data.EnsureValidShape();
            return data;
        }

        public int GetShiftTargetForGear(string gearStackId, int gear)
        {
            if (gear < 1 || gear > 8)
            {
                return 0;
            }

            string key = string.IsNullOrWhiteSpace(gearStackId) ? "Default" : gearStackId.Trim();
            ShiftStackData data;
            if (ShiftAssistStacks == null || !ShiftAssistStacks.TryGetValue(key, out data) || data == null)
            {
                return 0;
            }

            data.EnsureValidShape();
            return data.ShiftRPM[gear - 1];
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            if (ShiftAssistStacks == null)
            {
                ShiftAssistStacks = new Dictionary<string, ShiftStackData>(StringComparer.OrdinalIgnoreCase);
            }

            var normalized = new Dictionary<string, ShiftStackData>(StringComparer.OrdinalIgnoreCase);
            foreach (var kvp in ShiftAssistStacks)
            {
                string key = string.IsNullOrWhiteSpace(kvp.Key) ? "Default" : kvp.Key.Trim();
                ShiftStackData data = kvp.Value ?? new ShiftStackData();
                data.EnsureValidShape();
                normalized[key] = data;
            }

            ShiftAssistStacks = normalized;
            if (MaxForwardGearsHint < 0)
            {
                MaxForwardGearsHint = 0;
            }
        }
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class ShiftStackData
    {
        [JsonProperty]
        public int[] ShiftRPM { get; set; } = new int[8];

        [JsonProperty]
        public bool[] ShiftLocked { get; set; } = new bool[8];

        public void EnsureValidShape()
        {
            if (ShiftRPM == null || ShiftRPM.Length != 8)
            {
                var corrected = new int[8];
                if (ShiftRPM != null)
                {
                    int count = Math.Min(8, ShiftRPM.Length);
                    for (int i = 0; i < count; i++)
                    {
                        corrected[i] = ShiftRPM[i] < 0 ? 0 : ShiftRPM[i];
                    }
                }

                ShiftRPM = corrected;
            }
            else
            {
                for (int i = 0; i < ShiftRPM.Length; i++)
                {
                    if (ShiftRPM[i] < 0)
                    {
                        ShiftRPM[i] = 0;
                    }
                }
            }

            if (ShiftLocked == null || ShiftLocked.Length != 8)
            {
                var correctedLocks = new bool[8];
                if (ShiftLocked != null)
                {
                    int count = Math.Min(8, ShiftLocked.Length);
                    for (int i = 0; i < count; i++)
                    {
                        correctedLocks[i] = ShiftLocked[i];
                    }
                }

                ShiftLocked = correctedLocks;
            }
        }

        public ShiftStackData Clone()
        {
            EnsureValidShape();
            var cloned = new ShiftStackData();
            for (int i = 0; i < 8; i++)
            {
                cloned.ShiftRPM[i] = ShiftRPM[i];
                cloned.ShiftLocked[i] = ShiftLocked[i];
            }

            return cloned;
        }
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class CarProfilesStore
    {
        [JsonProperty]
        public int SchemaVersion { get; set; } = 2;

        [JsonProperty]
        public ObservableCollection<CarProfile> Profiles { get; set; } = new ObservableCollection<CarProfile>();
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class TrackStats : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        [JsonIgnore]
        private bool _isHydrating;

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            _isHydrating = true;
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            _isHydrating = false;

            if (_wetFuelMultiplier.HasValue)
            {
                if (WetConditionMultipliers == null)
                {
                    WetConditionMultipliers = ConditionMultipliers.CreateDefaultWet();
                }

                WetConditionMultipliers.WetFactorPercent = _wetFuelMultiplier.Value;
            }
        }

        // --- Helper for String-to-Double/Int Conversion ---
        public double? StringToNullableDouble(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (double.TryParse(s.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double d))
                return d;
            return null;
        }
        public string MillisecondsToLapTimeString(int? milliseconds)
        {
            if (!milliseconds.HasValue) return string.Empty;
            return TimeSpan.FromMilliseconds(milliseconds.Value).ToString(@"m\:ss\.fff");
        }

        public int? LapTimeStringToMilliseconds(string timeString)
        {
            if (string.IsNullOrWhiteSpace(timeString)) return null;

            // Use the same robust parsing from FuelCalcs, but convert to TotalMilliseconds
            string[] formats = { @"m\:ss\.fff", @"m\:ss\.ff", @"m\:ss\.f", @"m\:ss" };
            if (TimeSpan.TryParseExact(timeString.Trim(), formats, System.Globalization.CultureInfo.InvariantCulture, TimeSpanStyles.None, out var ts))
            {
                return (int)ts.TotalMilliseconds;
            }
            return null; // Return null if parsing fails
        }

        [JsonIgnore]
        public Action RequestSaveProfiles { get; set; }


        // --- Core Data ---
        private string _displayName;
        [JsonProperty] public string DisplayName { get => _displayName; set { if (_displayName != value) { _displayName = value; OnPropertyChanged(); } } }
        private string _key;
        [JsonProperty] public string Key { get => _key; set { if (_key != value) { _key = value; OnPropertyChanged(); } } }

        private double? _fuelContingencyValue;
        [JsonProperty("FuelContingencyValue", NullValueHandling = NullValueHandling.Ignore)]
        private double? FuelContingencyValueStorage
        {
            get => _fuelContingencyValue;
            set => _fuelContingencyValue = value;
        }

        [JsonIgnore]
        public bool HasFuelContingencyValue => _fuelContingencyValue.HasValue;

        [JsonIgnore]
        public double FuelContingencyValue
        {
            get => _fuelContingencyValue ?? 1.5;
            set
            {
                double normalized = Math.Round(value, 2);
                if (!_fuelContingencyValue.HasValue || Math.Abs(_fuelContingencyValue.Value - normalized) > 0.0001)
                {
                    _fuelContingencyValue = normalized;
                    OnPropertyChanged();
                }
            }
        }

        private bool? _isContingencyInLaps;
        [JsonProperty("IsContingencyInLaps", NullValueHandling = NullValueHandling.Ignore)]
        private bool? IsContingencyInLapsStorage
        {
            get => _isContingencyInLaps;
            set => _isContingencyInLaps = value;
        }

        [JsonIgnore]
        public bool HasContingencyMode => _isContingencyInLaps.HasValue;

        [JsonIgnore]
        public bool IsContingencyInLaps
        {
            get => _isContingencyInLaps ?? true;
            set
            {
                if (_isContingencyInLaps != value)
                {
                    _isContingencyInLaps = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _wetPaceMultiplier = 115;

        // Tolerate malformed legacy JSON without losing the rest of the track.
        [JsonProperty("WetPaceMultiplier", ObjectCreationHandling = ObjectCreationHandling.Replace)]
        private object WetPaceMultiplierStorage
        {
            get => _wetPaceMultiplier;
            set => _wetPaceMultiplier = double.TryParse(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture),
                System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double n)
                && n >= 100 && n <= 200 ? Math.Round(n) : 115;
        }

        [JsonIgnore]
        public double WetPaceMultiplier
        {
            get => _wetPaceMultiplier;
            set
            {
                if (!(value >= 100 && value <= 200) || Math.Round(value) == _wetPaceMultiplier) return;
                _wetPaceMultiplier = Math.Round(value);
                OnPropertyChanged();
            }
        }

        private double? _wetFuelMultiplier;
        [JsonProperty("WetFuelMultiplier", NullValueHandling = NullValueHandling.Ignore)]
        private double? WetFuelMultiplierStorage
        {
            get => _wetFuelMultiplier;
            set => _wetFuelMultiplier = value;
        }

        [JsonIgnore]
        public bool HasWetFuelMultiplier => _wetFuelMultiplier.HasValue;

        [JsonIgnore]
        public double WetFuelMultiplier
        {
            get => _wetFuelMultiplier ?? 90.0;
            set
            {
                double normalized = Math.Round(value, 2);
                if (!_wetFuelMultiplier.HasValue || Math.Abs(_wetFuelMultiplier.Value - normalized) > 0.0001)
                {
                    _wetFuelMultiplier = normalized;
                    OnPropertyChanged();

                    if (WetConditionMultipliers == null)
                    {
                        WetConditionMultipliers = ConditionMultipliers.CreateDefaultWet();
                    }

                    WetConditionMultipliers.WetFactorPercent = normalized;
                }
            }
        }

        private double? _racePaceDeltaSeconds;
        [JsonProperty("RacePaceDeltaSeconds", NullValueHandling = NullValueHandling.Ignore)]
        private double? RacePaceDeltaSecondsStorage
        {
            get => _racePaceDeltaSeconds;
            set => _racePaceDeltaSeconds = value;
        }

        [JsonIgnore]
        public bool HasRacePaceDeltaSeconds => _racePaceDeltaSeconds.HasValue;

        [JsonIgnore]
        public double RacePaceDeltaSeconds
        {
            get => _racePaceDeltaSeconds ?? 1.2;
            set
            {
                double normalized = Math.Round(value, 2);
                if (!_racePaceDeltaSeconds.HasValue || Math.Abs(_racePaceDeltaSeconds.Value - normalized) > 0.0001)
                {
                    _racePaceDeltaSeconds = normalized;
                    OnPropertyChanged();
                }
            }
        }

        private int? _bestLapMsDry;
        private string _bestLapMsDryText;
        private int? _bestLapMsWet;
        private string _bestLapMsWetText;

        [JsonProperty]
        public int? BestLapMsDry
        {
            get => _bestLapMsDry;
            set
            {
                if (_bestLapMsDry != value)
                {
                    var old = _bestLapMsDry;
                    _bestLapMsDry = value;
                    // The old split set belongs to a different result. Hydration
                    // may supply fields in any order and must not edit saved data.
                    if (!_isHydrating) ClearBestLapSectorsForCondition(false);
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(BestLapTimeDryText));

                    if (!_isHydrating)
                    {
                        try
                        {
                            SimHub.Logging.Current.Info(
                                $"[LalaPlugin:Profile/Pace] PB Dry updated for track '{DisplayName ?? "(null)"}' ({Key ?? "(null)"}): " +
                                $"'{MillisecondsToLapTimeString(old)}' -> '{MillisecondsToLapTimeString(_bestLapMsDry)}'"
                            );
                        }
                        catch { }
                    }

                    _bestLapMsDryText = MillisecondsToLapTimeString(_bestLapMsDry);
                    RaiseBestLapSectorStatusChanged();
                }
            }
        }

        public string BestLapTimeDryText
        {
            get
            {
                return _bestLapMsDryText;
            }
            set
            {
                string normalized = MillisecondsToLapTimeString(BestLapMsDry);
                if (_bestLapMsDryText != normalized)
                {
                    _bestLapMsDryText = normalized;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty]
        public int? BestLapMsWet
        {
            get => _bestLapMsWet;
            set
            {
                if (_bestLapMsWet != value)
                {
                    var old = _bestLapMsWet;
                    _bestLapMsWet = value;
                    // The old split set belongs to a different result. Hydration
                    // may supply fields in any order and must not edit saved data.
                    if (!_isHydrating) ClearBestLapSectorsForCondition(true);
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(BestLapTimeWetText));

                    if (!_isHydrating)
                    {
                        try
                        {
                            SimHub.Logging.Current.Info(
                                $"[LalaPlugin:Profile/Pace] PB Wet updated for track '{DisplayName ?? "(null)"}' ({Key ?? "(null)"}): " +
                                $"'{MillisecondsToLapTimeString(old)}' -> '{MillisecondsToLapTimeString(_bestLapMsWet)}'"
                            );
                        }
                        catch { }
                    }

                    _bestLapMsWetText = MillisecondsToLapTimeString(_bestLapMsWet);
                    RaiseBestLapSectorStatusChanged();
                }
            }
        }

        public string BestLapTimeWetText
        {
            get => _bestLapMsWetText;
            set
            {
                string normalized = MillisecondsToLapTimeString(BestLapMsWet);
                if (_bestLapMsWetText != normalized)
                {
                    _bestLapMsWetText = normalized;
                    OnPropertyChanged();
                }
            }
        }

        public int? GetBestLapMsForCondition(bool isWetEffective)
        {
            if (isWetEffective)
            {
                if (BestLapMsWet.HasValue && BestLapMsWet.Value > 0) return BestLapMsWet;
                if (BestLapMsDry.HasValue && BestLapMsDry.Value > 0) return BestLapMsDry;
                return null;
            }

            if (BestLapMsDry.HasValue && BestLapMsDry.Value > 0) return BestLapMsDry;
            return null;
        }

        public int? GetConditionOnlyBestLapMs(bool isWetEffective)
        {
            int? lapMs = isWetEffective ? BestLapMsWet : BestLapMsDry;
            return (lapMs.HasValue && lapMs.Value > 0) ? lapMs : (int?)null;
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? BestLapSector1DryMs { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? BestLapSector2DryMs { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? BestLapSector3DryMs { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? BestLapSector4DryMs { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? BestLapSector5DryMs { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? BestLapSector6DryMs { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? BestLapSector1WetMs { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? BestLapSector2WetMs { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? BestLapSector3WetMs { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? BestLapSector4WetMs { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? BestLapSector5WetMs { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? BestLapSector6WetMs { get; set; }

        public int? GetBestLapSectorMsForCondition(bool isWetEffective, int sectorIndex)
        {
            if (sectorIndex < 0 || sectorIndex >= 6)
            {
                return null;
            }

            if (isWetEffective)
            {
                switch (sectorIndex)
                {
                    case 0: return BestLapSector1WetMs;
                    case 1: return BestLapSector2WetMs;
                    case 2: return BestLapSector3WetMs;
                    case 3: return BestLapSector4WetMs;
                    case 4: return BestLapSector5WetMs;
                    case 5: return BestLapSector6WetMs;
                    default: return null;
                }
            }

            switch (sectorIndex)
            {
                case 0: return BestLapSector1DryMs;
                case 1: return BestLapSector2DryMs;
                case 2: return BestLapSector3DryMs;
                case 3: return BestLapSector4DryMs;
                case 4: return BestLapSector5DryMs;
                case 5: return BestLapSector6DryMs;
                default: return null;
            }
        }

        public bool SetBestLapSectorsForCondition(bool isWetEffective, int?[] sectorMs)
        {
            // Only the line owner can supply a replacement set. A changed
            // PB has already retired the previous association in its setter.
            if (sectorMs == null || sectorMs.Length != 6) return false;
            long total = 0;
            foreach (var sector in sectorMs)
            {
                if (!(sector > 0)) return false;
                total += sector.Value;
            }
            if (!MatchesBestLap(isWetEffective, total)) return false;

            bool changed = false;
            for (int i = 0; i < 6; i++)
            {
                int? next = (i < sectorMs.Length && sectorMs[i].HasValue && sectorMs[i].Value > 0)
                    ? sectorMs[i].Value
                    : (int?)null;
                int? current = GetBestLapSectorMsForCondition(isWetEffective, i);
                if (current != next)
                {
                    changed = true;
                }

                if (isWetEffective)
                {
                    switch (i)
                    {
                        case 0: BestLapSector1WetMs = next; break;
                        case 1: BestLapSector2WetMs = next; break;
                        case 2: BestLapSector3WetMs = next; break;
                        case 3: BestLapSector4WetMs = next; break;
                        case 4: BestLapSector5WetMs = next; break;
                        case 5: BestLapSector6WetMs = next; break;
                    }
                }
                else
                {
                    switch (i)
                    {
                        case 0: BestLapSector1DryMs = next; break;
                        case 1: BestLapSector2DryMs = next; break;
                        case 2: BestLapSector3DryMs = next; break;
                        case 3: BestLapSector4DryMs = next; break;
                        case 4: BestLapSector5DryMs = next; break;
                        case 5: BestLapSector6DryMs = next; break;
                    }
                }
            }

            if (changed)
            {
                RaiseBestLapSectorStatusChanged();
            }
            return changed;
        }

        public void ClearBestLapSectorsForCondition(bool isWetEffective)
        {
            if (isWetEffective)
            {
                BestLapSector1WetMs = null;
                BestLapSector2WetMs = null;
                BestLapSector3WetMs = null;
                BestLapSector4WetMs = null;
                BestLapSector5WetMs = null;
                BestLapSector6WetMs = null;
            }
            else
            {
                BestLapSector1DryMs = null;
                BestLapSector2DryMs = null;
                BestLapSector3DryMs = null;
                BestLapSector4DryMs = null;
                BestLapSector5DryMs = null;
                BestLapSector6DryMs = null;
            }

            RaiseBestLapSectorStatusChanged();
        }

        // Persisted durations are integers. The 3.5 ms rounded-score tolerance
        // admits a maximum integral error of three milliseconds.
        private bool MatchesBestLap(bool wet, long total)
        {
            var lap = GetConditionOnlyBestLapMs(wet);
            return lap.HasValue && Math.Abs(total - lap.Value) <= 3;
        }

        public bool HasCompleteBestLapSectorDataForCondition(bool isWetEffective)
        {
            long total = 0;
            for (int i = 0; i < 6; i++)
            {
                int? value = GetBestLapSectorMsForCondition(isWetEffective, i);
                if (!value.HasValue || value.Value <= 0)
                {
                    return false;
                }
                total += value.Value;
            }

            return MatchesBestLap(isWetEffective, total);
        }

        public bool ShouldShowMissingBestLapSectorStatusForCondition(bool isWetEffective)
        {
            return GetConditionOnlyBestLapMs(isWetEffective).HasValue
                && !HasCompleteBestLapSectorDataForCondition(isWetEffective);
        }

        [JsonIgnore]
        public bool HasDryBestLapSectorData => HasCompleteBestLapSectorDataForCondition(false);

        [JsonIgnore]
        public bool HasWetBestLapSectorData => HasCompleteBestLapSectorDataForCondition(true);

        [JsonIgnore]
        public bool ShowNoSectorDataDry => ShouldShowMissingBestLapSectorStatusForCondition(false);

        [JsonIgnore]
        public bool ShowNoSectorDataWet => ShouldShowMissingBestLapSectorStatusForCondition(true);

        public void ClearBestLapAndSectorsForCondition(bool isWetEffective)
        {
            if (isWetEffective)
            {
                BestLapMsWet = 0;
                WetBestLapUpdatedSource = null;
                WetBestLapUpdatedUtc = null;
                _bestLapMsWetText = string.Empty;
                OnPropertyChanged(nameof(BestLapTimeWetText));
            }
            else
            {
                BestLapMsDry = 0;
                DryBestLapUpdatedSource = null;
                DryBestLapUpdatedUtc = null;
                _bestLapMsDryText = string.Empty;
                OnPropertyChanged(nameof(BestLapTimeDryText));
            }

            ClearBestLapSectorsForCondition(isWetEffective);
            RaiseBestLapSectorStatusChanged();
        }

        private void RaiseBestLapSectorStatusChanged()
        {
            OnPropertyChanged(nameof(HasDryBestLapSectorData));
            OnPropertyChanged(nameof(HasWetBestLapSectorData));
            OnPropertyChanged(nameof(ShowNoSectorDataDry));
            OnPropertyChanged(nameof(ShowNoSectorDataWet));
        }
        private double? _pitLaneLossSeconds;
        [JsonProperty] public double? PitLaneLossSeconds { get => _pitLaneLossSeconds; set { if (_pitLaneLossSeconds != value) { _pitLaneLossSeconds = value; OnPropertyChanged(); OnPropertyChanged(nameof(PitLaneLossSecondsText)); } } }
        public string PitLaneLossSecondsText
        {
            get => PitLaneLossSeconds?.ToString(System.Globalization.CultureInfo.InvariantCulture);
            set
            {
                var parsed = StringToNullableDouble(value);
                double? rounded = parsed.HasValue ? (double?)Math.Round(parsed.Value, 2) : null;

                if (PitLaneLossSeconds != rounded)
                {
                    PitLaneLossSeconds = rounded;
                    PitLaneLossSource = "manual";
                    PitLaneLossLearningMode = "manual";
                    PitLaneLossUpdatedUtc = DateTime.UtcNow;
                    if (!_isHydrating)
                    {
                        RequestSaveProfiles?.Invoke();
                    }
                }
            }
        }

        private bool _pitLaneLossLocked;
        [JsonProperty]
        public bool PitLaneLossLocked
        {
            get => _pitLaneLossLocked;
            set
            {
                if (_pitLaneLossLocked != value)
                {
                    _pitLaneLossLocked = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PitLaneLossBlockedCandidateDisplay));
                }
            }
        }

        private bool _dryConditionsLocked;
        [JsonProperty]
        public bool DryConditionsLocked
        {
            get => _dryConditionsLocked;
            set
            {
                if (_dryConditionsLocked != value)
                {
                    _dryConditionsLocked = value;
                    OnPropertyChanged();
                    if (!_isHydrating)
                    {
                        RequestSaveProfiles?.Invoke();
                    }
                }
            }
        }

        private bool _wetConditionsLocked;
        [JsonProperty]
        public bool WetConditionsLocked
        {
            get => _wetConditionsLocked;
            set
            {
                if (_wetConditionsLocked != value)
                {
                    _wetConditionsLocked = value;
                    OnPropertyChanged();
                    if (!_isHydrating)
                    {
                        RequestSaveProfiles?.Invoke();
                    }
                }
            }
        }

        private double _pitLaneLossBlockedCandidateSeconds;
        [JsonProperty]
        public double PitLaneLossBlockedCandidateSeconds
        {
            get => _pitLaneLossBlockedCandidateSeconds;
            set
            {
                if (Math.Abs(_pitLaneLossBlockedCandidateSeconds - value) > 0.0001)
                {
                    _pitLaneLossBlockedCandidateSeconds = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PitLaneLossBlockedCandidateDisplay));
                }
            }
        }

        private DateTime? _pitLaneLossBlockedCandidateUpdatedUtc;
        [JsonProperty]
        public DateTime? PitLaneLossBlockedCandidateUpdatedUtc
        {
            get => _pitLaneLossBlockedCandidateUpdatedUtc;
            set
            {
                if (_pitLaneLossBlockedCandidateUpdatedUtc != value)
                {
                    _pitLaneLossBlockedCandidateUpdatedUtc = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PitLaneLossBlockedCandidateDisplay));
                }
            }
        }

        private string _pitLaneLossBlockedCandidateSource;
        [JsonProperty]
        public string PitLaneLossBlockedCandidateSource
        {
            get => _pitLaneLossBlockedCandidateSource;
            set
            {
                if (_pitLaneLossBlockedCandidateSource != value)
                {
                    _pitLaneLossBlockedCandidateSource = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PitLaneLossBlockedCandidateDisplay));
                }
            }
        }

        [JsonIgnore]
        public string PitLaneLossBlockedCandidateDisplay
        {
            get
            {
                if (!PitLaneLossLocked) return string.Empty;
                if (PitLaneLossBlockedCandidateSeconds <= 0) return string.Empty;
                if (!PitLaneLossBlockedCandidateUpdatedUtc.HasValue) return string.Empty;
                var source = string.IsNullOrWhiteSpace(PitLaneLossBlockedCandidateSource)
                    ? "unknown"
                    : PitLaneLossBlockedCandidateSource;
                return $"Blocked candidate: {PitLaneLossBlockedCandidateSeconds:0.0}s @ {PitLaneLossBlockedCandidateUpdatedUtc.Value:yyyy-MM-dd HH:mm} ({source})";
            }
        }

        private ConditionMultipliers _dryConditionMultipliers = ConditionMultipliers.CreateDefaultDry();
        private ConditionMultipliers _wetConditionMultipliers = ConditionMultipliers.CreateDefaultWet();

        [JsonProperty]
        public ConditionMultipliers DryConditionMultipliers
        {
            get => _dryConditionMultipliers;
            set
            {
                var next = value ?? ConditionMultipliers.CreateDefaultDry();
                if (!ReferenceEquals(_dryConditionMultipliers, next))
                {
                    _dryConditionMultipliers = next;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty]
        public ConditionMultipliers WetConditionMultipliers
        {
            get => _wetConditionMultipliers;
            set
            {
                var next = value ?? ConditionMultipliers.CreateDefaultWet();
                if (!ReferenceEquals(_wetConditionMultipliers, next))
                {
                    _wetConditionMultipliers = next;
                    OnPropertyChanged();
                }
            }
        }

        public ConditionMultipliers GetConditionMultipliers(bool isWet)
        {
            return isWet
                ? (WetConditionMultipliers ?? ConditionMultipliers.CreateDefaultWet())
                : (DryConditionMultipliers ?? ConditionMultipliers.CreateDefaultDry());
        }

        private string _pitLaneLossSource;
        [JsonProperty]
        public string PitLaneLossSource
        {
            get => _pitLaneLossSource;
            set { if (_pitLaneLossSource != value) { _pitLaneLossSource = value; OnPropertyChanged(); } }
        }

        private string _pitLaneLossLearningMode;
        [JsonProperty]
        public string PitLaneLossLearningMode
        {
            get => _pitLaneLossLearningMode;
            set { if (_pitLaneLossLearningMode != value) { _pitLaneLossLearningMode = value; OnPropertyChanged(); } }
        }

        private DateTime? _pitLaneLossUpdatedUtc;
        [JsonProperty]
        public DateTime? PitLaneLossUpdatedUtc
        {
            get => _pitLaneLossUpdatedUtc;
            set { if (_pitLaneLossUpdatedUtc != value) { _pitLaneLossUpdatedUtc = value; OnPropertyChanged(); } }
        }

        private string _dryFuelUpdatedSource;
        [JsonProperty]
        public string DryFuelUpdatedSource
        {
            get => _dryFuelUpdatedSource;
            set
            {
                if (_dryFuelUpdatedSource != value)
                {
                    _dryFuelUpdatedSource = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DryFuelLastUpdatedText));
                }
            }
        }

        private DateTime? _dryFuelUpdatedUtc;
        [JsonProperty]
        public DateTime? DryFuelUpdatedUtc
        {
            get => _dryFuelUpdatedUtc;
            set
            {
                if (_dryFuelUpdatedUtc != value)
                {
                    _dryFuelUpdatedUtc = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DryFuelLastUpdatedText));
                }
            }
        }

        private string _wetFuelUpdatedSource;
        [JsonProperty]
        public string WetFuelUpdatedSource
        {
            get => _wetFuelUpdatedSource;
            set
            {
                if (_wetFuelUpdatedSource != value)
                {
                    _wetFuelUpdatedSource = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(WetFuelLastUpdatedText));
                }
            }
        }

        private DateTime? _wetFuelUpdatedUtc;
        [JsonProperty]
        public DateTime? WetFuelUpdatedUtc
        {
            get => _wetFuelUpdatedUtc;
            set
            {
                if (_wetFuelUpdatedUtc != value)
                {
                    _wetFuelUpdatedUtc = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(WetFuelLastUpdatedText));
                }
            }
        }

        private string _dryBestLapUpdatedSource;
        [JsonProperty]
        public string DryBestLapUpdatedSource
        {
            get => _dryBestLapUpdatedSource;
            set
            {
                if (_dryBestLapUpdatedSource != value)
                {
                    _dryBestLapUpdatedSource = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DryBestLapLastUpdatedText));
                }
            }
        }

        private DateTime? _dryBestLapUpdatedUtc;
        [JsonProperty]
        public DateTime? DryBestLapUpdatedUtc
        {
            get => _dryBestLapUpdatedUtc;
            set
            {
                if (_dryBestLapUpdatedUtc != value)
                {
                    _dryBestLapUpdatedUtc = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DryBestLapLastUpdatedText));
                }
            }
        }

        private string _wetBestLapUpdatedSource;
        [JsonProperty]
        public string WetBestLapUpdatedSource
        {
            get => _wetBestLapUpdatedSource;
            set
            {
                if (_wetBestLapUpdatedSource != value)
                {
                    _wetBestLapUpdatedSource = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(WetBestLapLastUpdatedText));
                }
            }
        }

        private DateTime? _wetBestLapUpdatedUtc;
        [JsonProperty]
        public DateTime? WetBestLapUpdatedUtc
        {
            get => _wetBestLapUpdatedUtc;
            set
            {
                if (_wetBestLapUpdatedUtc != value)
                {
                    _wetBestLapUpdatedUtc = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(WetBestLapLastUpdatedText));
                }
            }
        }

        private string _dryAvgLapUpdatedSource;
        [JsonProperty]
        public string DryAvgLapUpdatedSource
        {
            get => _dryAvgLapUpdatedSource;
            set
            {
                if (_dryAvgLapUpdatedSource != value)
                {
                    _dryAvgLapUpdatedSource = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DryAvgLapLastUpdatedText));
                }
            }
        }

        private DateTime? _dryAvgLapUpdatedUtc;
        [JsonProperty]
        public DateTime? DryAvgLapUpdatedUtc
        {
            get => _dryAvgLapUpdatedUtc;
            set
            {
                if (_dryAvgLapUpdatedUtc != value)
                {
                    _dryAvgLapUpdatedUtc = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DryAvgLapLastUpdatedText));
                }
            }
        }

        private string _wetAvgLapUpdatedSource;
        [JsonProperty]
        public string WetAvgLapUpdatedSource
        {
            get => _wetAvgLapUpdatedSource;
            set
            {
                if (_wetAvgLapUpdatedSource != value)
                {
                    _wetAvgLapUpdatedSource = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(WetAvgLapLastUpdatedText));
                }
            }
        }

        private DateTime? _wetAvgLapUpdatedUtc;
        [JsonProperty]
        public DateTime? WetAvgLapUpdatedUtc
        {
            get => _wetAvgLapUpdatedUtc;
            set
            {
                if (_wetAvgLapUpdatedUtc != value)
                {
                    _wetAvgLapUpdatedUtc = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(WetAvgLapLastUpdatedText));
                }
            }
        }

        private static string NormalizeUpdateSource(string source)
        {
            if (string.IsNullOrWhiteSpace(source)) return string.Empty;
            var trimmed = source.Trim();
            if (string.Equals(trimmed, "Manual fuel edit", StringComparison.OrdinalIgnoreCase)) return "Manual";
            if (string.Equals(trimmed, "Telemetry fuel", StringComparison.OrdinalIgnoreCase)) return "Telemetry";
            if (string.Equals(trimmed, "manual", StringComparison.OrdinalIgnoreCase)) return "Manual";
            if (string.Equals(trimmed, "telemetry", StringComparison.OrdinalIgnoreCase)) return "Telemetry";
            return trimmed;
        }

        private string FormatUpdatedText(DateTime? updatedUtc, string source, bool requireSource)
        {
            if (!updatedUtc.HasValue) return string.Empty;
            var normalized = NormalizeUpdateSource(source);
            if (requireSource && string.IsNullOrWhiteSpace(normalized)) return string.Empty;
            var label = string.IsNullOrWhiteSpace(normalized) ? "Last updated" : normalized;
            return $"{label} {updatedUtc.Value:yyyy-MM-dd HH:mm}";
        }

        [JsonIgnore]
        public string FuelLastUpdatedText
        {
            get
            {
                return string.Empty;
            }
        }

        [JsonIgnore]
        public string DryFuelLastUpdatedText
        {
            get
            {
                return FormatUpdatedText(_dryFuelUpdatedUtc, _dryFuelUpdatedSource, requireSource: false);
            }
        }

        [JsonIgnore]
        public string WetFuelLastUpdatedText
        {
            get
            {
                return FormatUpdatedText(_wetFuelUpdatedUtc, _wetFuelUpdatedSource, requireSource: false);
            }
        }

        [JsonIgnore]
        public string DryBestLapLastUpdatedText => FormatUpdatedText(_dryBestLapUpdatedUtc, _dryBestLapUpdatedSource, requireSource: true);

        [JsonIgnore]
        public string WetBestLapLastUpdatedText => FormatUpdatedText(_wetBestLapUpdatedUtc, _wetBestLapUpdatedSource, requireSource: true);

        [JsonIgnore]
        public string DryAvgLapLastUpdatedText => FormatUpdatedText(_dryAvgLapUpdatedUtc, _dryAvgLapUpdatedSource, requireSource: true);

        [JsonIgnore]
        public string WetAvgLapLastUpdatedText => FormatUpdatedText(_wetAvgLapUpdatedUtc, _wetAvgLapUpdatedSource, requireSource: true);

        public void MarkFuelUpdatedDry(string source, DateTime? whenUtc = null)
        {
            DryFuelUpdatedSource = source;
            DryFuelUpdatedUtc = whenUtc ?? DateTime.UtcNow;
        }

        public void MarkFuelUpdatedWet(string source, DateTime? whenUtc = null)
        {
            WetFuelUpdatedSource = source;
            WetFuelUpdatedUtc = whenUtc ?? DateTime.UtcNow;
        }

        public void MarkBestLapUpdatedDry(string source, DateTime? whenUtc = null)
        {
            DryBestLapUpdatedSource = source;
            DryBestLapUpdatedUtc = whenUtc ?? DateTime.UtcNow;
        }

        public void MarkBestLapUpdatedWet(string source, DateTime? whenUtc = null)
        {
            WetBestLapUpdatedSource = source;
            WetBestLapUpdatedUtc = whenUtc ?? DateTime.UtcNow;
        }

        public void MarkAvgLapUpdatedDry(string source, DateTime? whenUtc = null)
        {
            DryAvgLapUpdatedSource = source;
            DryAvgLapUpdatedUtc = whenUtc ?? DateTime.UtcNow;
        }

        public void MarkAvgLapUpdatedWet(string source, DateTime? whenUtc = null)
        {
            WetAvgLapUpdatedSource = source;
            WetAvgLapUpdatedUtc = whenUtc ?? DateTime.UtcNow;
        }

        public void RelearnPitLoss()
        {
            PitLaneLossSeconds = null;
            PitLaneLossSource = null;
            PitLaneLossLearningMode = null;
            PitLaneLossUpdatedUtc = null;
            PitLaneLossBlockedCandidateSeconds = 0;
            PitLaneLossBlockedCandidateSource = null;
            PitLaneLossBlockedCandidateUpdatedUtc = null;
        }

        public void RelearnDryConditions()
        {
            BestLapMsDry = 0;
            ClearBestLapSectorsForCondition(false);
            _bestLapMsDryText = string.Empty;
            OnPropertyChanged(nameof(BestLapTimeDryText));

            AvgLapTimeDry = 0;

            _suppressDryMinFuelSync = true;
            MinFuelPerLapDry = null;
            _suppressDryMinFuelSync = false;
            _minFuelPerLapDryText = string.Empty;
            OnPropertyChanged(nameof(MinFuelPerLapDryText));

            _suppressDryFuelSync = true;
            AvgFuelPerLapDry = null;
            _suppressDryFuelSync = false;
            _avgFuelPerLapDryText = string.Empty;
            OnPropertyChanged(nameof(AvgFuelPerLapDryText));

            _suppressDryMaxFuelSync = true;
            MaxFuelPerLapDry = null;
            _suppressDryMaxFuelSync = false;
            _maxFuelPerLapDryText = string.Empty;
            OnPropertyChanged(nameof(MaxFuelPerLapDryText));

            DryLapTimeSampleCount = 0;
            DryFuelSampleCount = 0;
            DryFuelUpdatedSource = null;
            DryFuelUpdatedUtc = null;
            DryBestLapUpdatedSource = null;
            DryBestLapUpdatedUtc = null;
            DryAvgLapUpdatedSource = null;
            DryAvgLapUpdatedUtc = null;
        }

        public void RelearnWetConditions()
        {
            BestLapMsWet = 0;
            ClearBestLapSectorsForCondition(true);
            _bestLapMsWetText = string.Empty;
            OnPropertyChanged(nameof(BestLapTimeWetText));

            AvgLapTimeWet = 0;

            _suppressWetMinFuelSync = true;
            MinFuelPerLapWet = null;
            _suppressWetMinFuelSync = false;
            _minFuelPerLapWetText = string.Empty;
            OnPropertyChanged(nameof(MinFuelPerLapWetText));

            _suppressWetFuelSync = true;
            AvgFuelPerLapWet = null;
            _suppressWetFuelSync = false;
            _avgFuelPerLapWetText = string.Empty;
            OnPropertyChanged(nameof(AvgFuelPerLapWetText));

            _suppressWetMaxFuelSync = true;
            MaxFuelPerLapWet = null;
            _suppressWetMaxFuelSync = false;
            _maxFuelPerLapWetText = string.Empty;
            OnPropertyChanged(nameof(MaxFuelPerLapWetText));

            WetLapTimeSampleCount = 0;
            WetFuelSampleCount = 0;
            WetFuelUpdatedSource = null;
            WetFuelUpdatedUtc = null;
            WetBestLapUpdatedSource = null;
            WetBestLapUpdatedUtc = null;
            WetAvgLapUpdatedSource = null;
            WetAvgLapUpdatedUtc = null;
        }


        /// --- Dry Conditions Data ---
        private double? _avgFuelPerLapDry;
        private string _avgFuelPerLapDryText;
        private bool _suppressDryFuelSync = false;

        private double? _minFuelPerLapDry;
        private string _minFuelPerLapDryText;
        private bool _suppressDryMinFuelSync = false;

        private double? _maxFuelPerLapDry;
        private string _maxFuelPerLapDryText;
        private bool _suppressDryMaxFuelSync = false;

        public void RefreshFuelPerLapDisplayTextFromStorage()
        {
            SetFuelPerLapDisplayText(ref _avgFuelPerLapDryText, nameof(AvgFuelPerLapDryText), _avgFuelPerLapDry);
            SetFuelPerLapDisplayText(ref _minFuelPerLapDryText, nameof(MinFuelPerLapDryText), _minFuelPerLapDry);
            SetFuelPerLapDisplayText(ref _maxFuelPerLapDryText, nameof(MaxFuelPerLapDryText), _maxFuelPerLapDry);
            SetFuelPerLapDisplayText(ref _avgFuelPerLapWetText, nameof(AvgFuelPerLapWetText), _avgFuelPerLapWet);
            SetFuelPerLapDisplayText(ref _minFuelPerLapWetText, nameof(MinFuelPerLapWetText), _minFuelPerLapWet);
            SetFuelPerLapDisplayText(ref _maxFuelPerLapWetText, nameof(MaxFuelPerLapWetText), _maxFuelPerLapWet);
        }

        private void SetFuelPerLapDisplayText(ref string textField, string propertyName, double? value)
        {
            var displayText = value?.ToString("0.00", CultureInfo.InvariantCulture);
            if (textField != displayText)
            {
                textField = displayText;
                OnPropertyChanged(propertyName);
            }
        }

        [JsonProperty]
        public double? AvgFuelPerLapDry
        {
            get => _avgFuelPerLapDry;
            set
            {
                if (_avgFuelPerLapDry != value)
                {
                    _avgFuelPerLapDry = value;
                    OnPropertyChanged();
                    NotifyWetVsDryDeltasChanged();
                    if (!_suppressDryFuelSync)
                    {
                        SetFuelPerLapDisplayText(ref _avgFuelPerLapDryText, nameof(AvgFuelPerLapDryText), _avgFuelPerLapDry);
                    }
                }
            }
        }

        public string AvgFuelPerLapDryText
        {
            get => _avgFuelPerLapDryText;
            set
            {
                if (_avgFuelPerLapDryText != value)
                {
                    _avgFuelPerLapDryText = value;
                    OnPropertyChanged();
                    var parsedValue = StringToNullableDouble(value);
                    if (parsedValue.HasValue)
                    {
                        if (!_isHydrating && !_suppressDryFuelSync)
                        {
                            MarkFuelUpdatedDry("Manual");
                        }
                        _suppressDryFuelSync = true;
                        AvgFuelPerLapDry = parsedValue;
                        _suppressDryFuelSync = false;
                    }
                }
            }
        }

        [JsonProperty]
        public double? MinFuelPerLapDry
        {
            get => _minFuelPerLapDry;
            set
            {
                if (_minFuelPerLapDry != value)
                {
                    _minFuelPerLapDry = value;
                    OnPropertyChanged();
                    if (!_suppressDryMinFuelSync)
                    {
                        SetFuelPerLapDisplayText(ref _minFuelPerLapDryText, nameof(MinFuelPerLapDryText), _minFuelPerLapDry);
                    }
                }
            }
        }

        public string MinFuelPerLapDryText
        {
            get => _minFuelPerLapDryText;
            set
            {
                if (_minFuelPerLapDryText != value)
                {
                    _minFuelPerLapDryText = value;
                    OnPropertyChanged();
                    var parsedValue = StringToNullableDouble(value);
                    if (parsedValue.HasValue)
                    {
                        if (!_isHydrating && !_suppressDryMinFuelSync)
                        {
                            MarkFuelUpdatedDry("Manual");
                        }
                        _suppressDryMinFuelSync = true;
                        MinFuelPerLapDry = parsedValue;
                        _suppressDryMinFuelSync = false;
                    }
                }
            }
        }

        [JsonProperty]
        public double? MaxFuelPerLapDry
        {
            get => _maxFuelPerLapDry;
            set
            {
                if (_maxFuelPerLapDry != value)
                {
                    _maxFuelPerLapDry = value;
                    OnPropertyChanged();
                    if (!_suppressDryMaxFuelSync)
                    {
                        SetFuelPerLapDisplayText(ref _maxFuelPerLapDryText, nameof(MaxFuelPerLapDryText), _maxFuelPerLapDry);
                    }
                }
            }
        }

        public string MaxFuelPerLapDryText
        {
            get => _maxFuelPerLapDryText;
            set
            {
                if (_maxFuelPerLapDryText != value)
                {
                    _maxFuelPerLapDryText = value;
                    OnPropertyChanged();
                    var parsedValue = StringToNullableDouble(value);
                    if (parsedValue.HasValue)
                    {
                        if (!_isHydrating && !_suppressDryMaxFuelSync)
                        {
                            MarkFuelUpdatedDry("Manual");
                        }
                        _suppressDryMaxFuelSync = true;
                        MaxFuelPerLapDry = parsedValue;
                        _suppressDryMaxFuelSync = false;
                    }
                }
            }
        }
        private int? _dryFuelSampleCount;
        [JsonProperty] public int? DryFuelSampleCount { get => _dryFuelSampleCount; set { if (_dryFuelSampleCount != value) { _dryFuelSampleCount = value; OnPropertyChanged(); } } }

        private int? _avgLapTimeDry;

        [JsonProperty]
        public int? AvgLapTimeDry
        {
            get => _avgLapTimeDry;
            set
            {
                if (_avgLapTimeDry != value)
                {
                    var old = _avgLapTimeDry;
                    _avgLapTimeDry = value;
                    OnPropertyChanged();
                    NotifyWetVsDryDeltasChanged();

                    // LOG: Avg dry lap changed
                    if (!_isHydrating)
                    {
                        try
                        {
                            SimHub.Logging.Current.Debug(
                                $"[LalaPlugin:Profile/Pace] AvgDry updated for track '{DisplayName ?? "(null)"}' ({Key ?? "(null)"}): " +
                                $"'{MillisecondsToLapTimeString(old)}' -> '{MillisecondsToLapTimeString(_avgLapTimeDry)}'"
                            );
                        }
                        catch { }
                    }

                    OnPropertyChanged(nameof(AvgLapTimeDryText));
                }
            }
        }

        public string AvgLapTimeDryText
        {
            get => AvgLapTimeDry > 0 ? MillisecondsToLapTimeString(AvgLapTimeDry) : string.Empty;
            set
            {
                // An incomplete edit is not a request to clear learned history.
                var parsed = LapTimeStringToMilliseconds(value?.Replace(',', '.'));
                if (parsed >= 20000 && parsed <= 900000 && AvgLapTimeDry != parsed)
                {
                    if (!_isHydrating) MarkAvgLapUpdatedDry("Manual");
                    AvgLapTimeDry = parsed;
                }
                else OnPropertyChanged();
            }
        }

        private int? _dryLapTimeSampleCount;
        [JsonProperty] public int? DryLapTimeSampleCount { get => _dryLapTimeSampleCount; set { if (_dryLapTimeSampleCount != value) { _dryLapTimeSampleCount = value; OnPropertyChanged(); } } }

        private double? _avgDryTrackTemp;
        public double? AvgDryTrackTemp { get => _avgDryTrackTemp; set { if (_avgDryTrackTemp != value) { _avgDryTrackTemp = value; OnPropertyChanged(); OnPropertyChanged(nameof(AvgDryTrackTempText)); } } }
        public string AvgDryTrackTempText { get => _avgDryTrackTemp?.ToString(System.Globalization.CultureInfo.InvariantCulture); set => AvgDryTrackTemp = StringToNullableDouble(value); }

        // --- Wet Conditions Data ---
        private double? _avgFuelPerLapWet;
        private string _avgFuelPerLapWetText;
        private bool _suppressWetFuelSync = false;

        private double? _minFuelPerLapWet;
        private string _minFuelPerLapWetText;
        private bool _suppressWetMinFuelSync = false;

        private double? _maxFuelPerLapWet;
        private string _maxFuelPerLapWetText;
        private bool _suppressWetMaxFuelSync = false;

        [JsonProperty]
        public double? AvgFuelPerLapWet
        {
            get => _avgFuelPerLapWet;
            set
            {
                if (_avgFuelPerLapWet != value)
                {
                    _avgFuelPerLapWet = value;
                    OnPropertyChanged();
                    NotifyWetVsDryDeltasChanged();
                    if (!_suppressWetFuelSync)
                    {
                        SetFuelPerLapDisplayText(ref _avgFuelPerLapWetText, nameof(AvgFuelPerLapWetText), _avgFuelPerLapWet);
                    }
                }
            }
        }

        public string AvgFuelPerLapWetText
        {
            get => _avgFuelPerLapWetText;
            set
            {
                if (_avgFuelPerLapWetText != value)
                {
                    _avgFuelPerLapWetText = value;
                    OnPropertyChanged();
                    var parsedValue = StringToNullableDouble(value);
                    if (parsedValue.HasValue)
                    {
                        if (!_isHydrating && !_suppressWetFuelSync)
                        {
                            MarkFuelUpdatedWet("Manual");
                        }
                        _suppressWetFuelSync = true;
                        AvgFuelPerLapWet = parsedValue;
                        _suppressWetFuelSync = false;
                    }
                }
            }
        }

        [JsonProperty]
        public double? MinFuelPerLapWet
        {
            get => _minFuelPerLapWet;
            set
            {
                if (_minFuelPerLapWet != value)
                {
                    _minFuelPerLapWet = value;
                    OnPropertyChanged();
                    if (!_suppressWetMinFuelSync)
                    {
                        SetFuelPerLapDisplayText(ref _minFuelPerLapWetText, nameof(MinFuelPerLapWetText), _minFuelPerLapWet);
                    }
                }
            }
        }

        public string MinFuelPerLapWetText
        {
            get => _minFuelPerLapWetText;
            set
            {
                if (_minFuelPerLapWetText != value)
                {
                    _minFuelPerLapWetText = value;
                    OnPropertyChanged();
                    var parsedValue = StringToNullableDouble(value);
                    if (parsedValue.HasValue)
                    {
                        if (!_isHydrating && !_suppressWetMinFuelSync)
                        {
                            MarkFuelUpdatedWet("Manual");
                        }
                        _suppressWetMinFuelSync = true;
                        MinFuelPerLapWet = parsedValue;
                        _suppressWetMinFuelSync = false;
                    }
                }
            }
        }

        [JsonProperty]
        public double? MaxFuelPerLapWet
        {
            get => _maxFuelPerLapWet;
            set
            {
                if (_maxFuelPerLapWet != value)
                {
                    _maxFuelPerLapWet = value;
                    OnPropertyChanged();
                    if (!_suppressWetMaxFuelSync)
                    {
                        SetFuelPerLapDisplayText(ref _maxFuelPerLapWetText, nameof(MaxFuelPerLapWetText), _maxFuelPerLapWet);
                    }
                }
            }
        }

        public string MaxFuelPerLapWetText
        {
            get => _maxFuelPerLapWetText;
            set
            {
                if (_maxFuelPerLapWetText != value)
                {
                    _maxFuelPerLapWetText = value;
                    OnPropertyChanged();
                    var parsedValue = StringToNullableDouble(value);
                    if (parsedValue.HasValue)
                    {
                        if (!_isHydrating && !_suppressWetMaxFuelSync)
                        {
                            MarkFuelUpdatedWet("Manual");
                        }
                        _suppressWetMaxFuelSync = true;
                        MaxFuelPerLapWet = parsedValue;
                        _suppressWetMaxFuelSync = false;
                    }
                }
            }
        }
        private int? _wetFuelSampleCount;
        [JsonProperty] public int? WetFuelSampleCount { get => _wetFuelSampleCount; set { if (_wetFuelSampleCount != value) { _wetFuelSampleCount = value; OnPropertyChanged(); } } }

        private int? _avgLapTimeWet;

        [JsonProperty]
        public int? AvgLapTimeWet
        {
            get => _avgLapTimeWet;
            set
            {
                if (_avgLapTimeWet != value)
                {
                    var old = _avgLapTimeWet;
                    _avgLapTimeWet = value;
                    OnPropertyChanged();
                    NotifyWetVsDryDeltasChanged();

                    // LOG: Avg wet lap changed
                    if (!_isHydrating)
                    {
                        try
                        {
                            SimHub.Logging.Current.Info(
                                $"[LalaPlugin:Profile / Pace] AvgWet updated for track '{DisplayName ?? "(null)"}' ({Key ?? "(null)"}): " +
                                $"'{MillisecondsToLapTimeString(old)}' -> '{MillisecondsToLapTimeString(_avgLapTimeWet)}'"
                            );
                        }
                        catch { }
                    }

                    OnPropertyChanged(nameof(AvgLapTimeWetText));
                }
            }
        }

        public string AvgLapTimeWetText
        {
            get => AvgLapTimeWet > 0 ? MillisecondsToLapTimeString(AvgLapTimeWet) : string.Empty;
            set
            {
                // An incomplete edit is not a request to clear learned history.
                var parsed = LapTimeStringToMilliseconds(value?.Replace(',', '.'));
                if (parsed >= 20000 && parsed <= 900000 && AvgLapTimeWet != parsed)
                {
                    if (!_isHydrating) MarkAvgLapUpdatedWet("Manual");
                    AvgLapTimeWet = parsed;
                }
                else OnPropertyChanged();
            }
        }

        private int? _wetLapTimeSampleCount;
        [JsonProperty] public int? WetLapTimeSampleCount { get => _wetLapTimeSampleCount; set { if (_wetLapTimeSampleCount != value) { _wetLapTimeSampleCount = value; OnPropertyChanged(); } } }

        private double? _avgWetTrackTemp;
        public double? AvgWetTrackTemp { get => _avgWetTrackTemp; set { if (_avgWetTrackTemp != value) { _avgWetTrackTemp = value; OnPropertyChanged(); OnPropertyChanged(nameof(AvgWetTrackTempText)); } } }
        public string AvgWetTrackTempText { get => _avgWetTrackTemp?.ToString(System.Globalization.CultureInfo.InvariantCulture); set => AvgWetTrackTemp = StringToNullableDouble(value); }

        private void NotifyWetVsDryDeltasChanged()
        {
            OnPropertyChanged(nameof(WetVsDryAvgLapDeltaSeconds));
            OnPropertyChanged(nameof(WetVsDryAvgLapDeltaPercent));
            OnPropertyChanged(nameof(WetVsDryAvgLapDeltaText));
            OnPropertyChanged(nameof(WetVsDryAvgFuelDelta));
            OnPropertyChanged(nameof(WetVsDryAvgFuelPercent));
            OnPropertyChanged(nameof(WetVsDryAvgFuelDeltaText));
        }

        [JsonIgnore]
        public double? WetVsDryAvgLapDeltaSeconds
        {
            get
            {
                if (AvgLapTimeWet.HasValue && AvgLapTimeDry.HasValue)
                {
                    return (AvgLapTimeWet.Value - AvgLapTimeDry.Value) / 1000.0;
                }
                return null;
            }
        }

        [JsonIgnore]
        public double? WetVsDryAvgLapDeltaPercent
        {
            get
            {
                if (AvgLapTimeWet.HasValue && AvgLapTimeDry.HasValue && AvgLapTimeDry.Value != 0)
                {
                    return (AvgLapTimeWet.Value / (double)AvgLapTimeDry.Value) * 100.0;
                }
                return null;
            }
        }

        [JsonIgnore]
        public string WetVsDryAvgLapDeltaText
        {
            get
            {
                if (!WetVsDryAvgLapDeltaSeconds.HasValue) return "—";
                var delta = WetVsDryAvgLapDeltaSeconds.Value;
                var sign = delta >= 0 ? "+" : string.Empty;
                var percent = WetVsDryAvgLapDeltaPercent;
                var deltaText = $"{sign}{delta:0.00}s";
                return percent.HasValue ? $"{deltaText} ({percent.Value:0.#}%)" : deltaText;
            }
        }

        [JsonIgnore]
        public double? WetVsDryAvgFuelDelta
        {
            get
            {
                if (AvgFuelPerLapWet.HasValue && AvgFuelPerLapDry.HasValue)
                {
                    return AvgFuelPerLapWet.Value - AvgFuelPerLapDry.Value;
                }
                return null;
            }
        }

        [JsonIgnore]
        public double? WetVsDryAvgFuelPercent
        {
            get
            {
                if (AvgFuelPerLapWet.HasValue && AvgFuelPerLapDry.HasValue && AvgFuelPerLapDry.Value != 0)
                {
                    return (AvgFuelPerLapWet.Value / AvgFuelPerLapDry.Value) * 100.0;
                }
                return null;
            }
        }

        [JsonIgnore]
        public string WetVsDryAvgFuelDeltaText
        {
            get
            {
                if (!WetVsDryAvgFuelDelta.HasValue) return "—";
                var delta = WetVsDryAvgFuelDelta.Value;
                var sign = delta >= 0 ? "+" : string.Empty;
                var percent = WetVsDryAvgFuelPercent;
                var deltaText = $"{sign}{delta:0.00}";
                return percent.HasValue ? $"{deltaText} ({percent.Value:0.#}%)" : deltaText;
            }
        }
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class ConditionMultipliers : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private double? _wetFactorPercent;
        [JsonProperty]
        public double? WetFactorPercent
        {
            get => _wetFactorPercent;
            set
            {
                if (_wetFactorPercent != value)
                {
                    _wetFactorPercent = value;
                    OnPropertyChanged();
                }
            }
        }

        private double? _formationLapBurnLiters;
        [JsonProperty]
        public double? FormationLapBurnLiters
        {
            get => _formationLapBurnLiters;
            set
            {
                if (_formationLapBurnLiters != value)
                {
                    _formationLapBurnLiters = value;
                    OnPropertyChanged();
                }
            }
        }

        private double? _refuelSecondsBase;
        [JsonProperty]
        public double? RefuelSecondsBase
        {
            get => _refuelSecondsBase;
            set
            {
                if (_refuelSecondsBase != value)
                {
                    _refuelSecondsBase = value;
                    OnPropertyChanged();
                }
            }
        }

        private double? _refuelSecondsPerLiter;
        [JsonProperty]
        public double? RefuelSecondsPerLiter
        {
            get => _refuelSecondsPerLiter;
            set
            {
                if (_refuelSecondsPerLiter != value)
                {
                    _refuelSecondsPerLiter = value;
                    OnPropertyChanged();
                }
            }
        }

        private double? _refuelSecondsPerSquare;
        [JsonProperty]
        public double? RefuelSecondsPerSquare
        {
            get => _refuelSecondsPerSquare;
            set
            {
                if (_refuelSecondsPerSquare != value)
                {
                    _refuelSecondsPerSquare = value;
                    OnPropertyChanged();
                }
            }
        }

        public ConditionMultipliers Clone()
        {
            return new ConditionMultipliers
            {
                WetFactorPercent = this.WetFactorPercent,
                FormationLapBurnLiters = this.FormationLapBurnLiters,
                RefuelSecondsBase = this.RefuelSecondsBase,
                RefuelSecondsPerLiter = this.RefuelSecondsPerLiter,
                RefuelSecondsPerSquare = this.RefuelSecondsPerSquare
            };
        }

        public static ConditionMultipliers CreateDefaultDry()
        {
            return new ConditionMultipliers
            {
                FormationLapBurnLiters = 1.5
            };
        }

        public static ConditionMultipliers CreateDefaultWet()
        {
            var cm = CreateDefaultDry();
            cm.WetFactorPercent = 90.0;
            return cm;
        }
    }
}
