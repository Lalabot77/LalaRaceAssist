using GameReaderCommon;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SimHub.Plugins;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace LaunchPlugin
{
    public class PitEngine
    {
        private const double MinTrackLengthM = 500.0;
        private const double MaxTrackLengthM = 20000.0;
        private const double PitEntryLineSpeedToleranceKph = 1.0;

        // --- Public pit phase/timing surface ---
        public PitPhase CurrentPitPhase { get; private set; } = PitPhase.None;
        public bool IsOnPitRoad { get; private set; } = false;
        // Live while in lane; frozen (latched) after exit until next pit event
        public TimeSpan TimeOnPitRoad => _pitRoadTimer.IsRunning ? _pitRoadTimer.Elapsed : _lastTimeOnPitRoad;
        public TimeSpan PitStopDuration => _lastPitStopDuration;

        public double PitStopElapsedSec
        {
            get
            {
                if (_pitStopTimer != null && _pitStopTimer.IsRunning)
                    return _pitStopTimer.Elapsed.TotalSeconds;

                return _lastPitStopDuration.TotalSeconds; // 0 if we’ve never had a stop
            }
        }

        // --- Public properties for our calculated time loss values ---
        public double LastDirectTravelTime { get; private set; } = 0.0;
        public double LastTotalPitCycleTimeLoss { get; private set; } = 0.0;
        public double LastPaceDeltaNetLoss { get; private set; } = 0.0;

        // --- Event to notify when the Pace Delta calculation is complete and valid ---
        public event Action<double, string> OnValidPitStopTimeLossCalculated;

        // --- Timers/State mirrors of the rejoin engine ---
        private readonly Stopwatch _pitExitTimer = new Stopwatch();   // shows ExitingPits for a short time after lane exit
        private readonly Stopwatch _pitRoadTimer = new Stopwatch();   // time spent in pit lane
        private readonly Stopwatch _pitStopTimer = new Stopwatch();   // time spent in stall
        private TimeSpan _lastPitStopDuration = TimeSpan.Zero;
        private TimeSpan _lastTimeOnPitRoad = TimeSpan.Zero; // <-- NEW (latched tPit)
        // --- Decel Calcs ---
        public double ConfigPitEntryDecelMps2 { get; set; } = 13.5;
        public double ConfigPitEntryBufferM { get; set; } = 15.0;
        // --- Pit Entry Assist outputs (for dash) ---
        public bool PitEntryAssistActive { get; private set; } = false;
        public double PitEntryDistanceToLine_m { get; private set; } = 0.0;
        public double PitEntryRequiredDistance_m { get; private set; } = 0.0;
        public double PitEntryMargin_m { get; private set; } = 0.0;
        public int PitEntryCue { get; private set; } = 0; // 0 Off, 1 OK, 2 BrakeSoon, 3 BrakeNow, 4 Late
        public int PitEntryBrakeCueState { get; private set; } = 0; // 0 Off, 1 Fault, 2 Ready, 3 BrakeIn, 4 BrakeNow, 5 BrakeHard, 6 SlowDown, 7 SpeedOkay, 8 BelowLimit, 9 TooSlow

        public double PitEntrySpeedDelta_kph { get; private set; } = 0.0;
        public double PitEntryDecelProfile_mps2 { get; private set; } = 0.0;
        public double PitEntryBuffer_m { get; private set; } = 0.0;
        public string PitEntryLineDebrief { get; private set; } = "normal";
        public string PitEntryLineDebriefText { get; private set; } = string.Empty;
        public double PitEntryLineTimeLoss_s { get; private set; } = 0.0;
        public double PitEntryLineLateBy_m { get; private set; } = 0.0;
        public int PitEntryLineDebriefSerial { get; private set; } = 0;
        public double PlayerTrackPercentNormalized { get; private set; } = double.NaN;
        public double PlayerPitBoxTrackPct { get; private set; } = double.NaN;
        private bool _pitEntryAssistWasActive;
        private bool _pitEntryFirstCompliantCaptured;
        private double _pitEntryFirstCompliantDToLine_m;
        private double _pitEntryFirstCompliantRawDToLine_m;
        private double _pitEntryLastDistanceRaw_m = double.NaN;
        private bool _pitEntryMissingMarkerWarned = false;
        private bool _pitEntryMissingPitLimitWarned = false;
        private bool _pitEntryPostLineHoldActive = false;
        private bool _pitEntryLimiterOn = false;
        private int _pitEntrySpeedStatusState = 0;

        private const int PitEntryBrakeCueOff = 0;
        private const int PitEntryBrakeCueFault = 1;
        private const int PitEntryBrakeCueReady = 2;
        private const int PitEntryBrakeCueBrakeIn = 3;
        private const int PitEntryBrakeCueBrakeNow = 4;
        private const int PitEntryBrakeCueBrakeHard = 5;
        private const int PitEntryBrakeCueSlowDown = 6;
        private const int PitEntryBrakeCueSpeedOkay = 7;
        private const int PitEntryBrakeCueBelowLimit = 8;
        private const int PitEntryBrakeCueTooSlow = 9;
        private const double PitEntryBrakeInWindowM = 300.0;
        private const double PitEntrySpeedHysteresisKph = 1.0;


        // --- State management for the Pace Delta calculation ---

        public enum PaceDeltaState { Idle, AwaitingPitLap, AwaitingOutLap, Complete }
        private PaceDeltaState _paceDeltaState = PaceDeltaState.Idle;
        public PaceDeltaState CurrentState => _paceDeltaState;
        private double _avgPaceAtPit = 0.0;
        private double _pitLapSeconds = 0.0; // stores the actual pit lap (includes stop)

        private bool _wasInPitLane = false;
        private bool _wasInPitStall = false;
        private string _trackMarkersLastKey = "unknown";
        private Dictionary<string, TrackMarkerRecord> _trackMarkerStore = new Dictionary<string, TrackMarkerRecord>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, TrackMarkerSessionState> _trackMarkerSessionState = new Dictionary<string, TrackMarkerSessionState>(StringComparer.OrdinalIgnoreCase);
        private readonly Queue<TrackMarkerTriggerEvent> _trackMarkerTriggers = new Queue<TrackMarkerTriggerEvent>();
        private bool _trackMarkersLoaded = false;

        private const double TrackMarkerDeltaTolerancePct = 0.00030; // 0.1%
        private const double TrackLengthChangeThresholdM = 20.0;

        private readonly Func<double> _getLingerTime;
        public PitEngine() : this(null) { }
        public PitEngine(Func<double> getLingerTime)
        {
            _getLingerTime = getLingerTime;
            EnsureTrackMarkerStoreLoaded();
        }

        // Cancel only timing. Keep phase detection, marker history and the last good display.
        internal void InterruptMeasurement()
        {
            _pitRoadTimer.Reset();
            _pitStopTimer.Reset();
            _lastPitStopDuration = TimeSpan.Zero;
            _wasInPitStall = false;
            _paceDeltaState = PaceDeltaState.Idle;
        }

        internal static bool ValidTravel(double lane, double box)
        {
            // Existing travel bound excludes stationary service, including long repairs.
            double travel = lane - box;
            return lane > 0 && box >= 0 && travel >= 0 && travel <= 300;
        }

        public void Reset()
        {
            CurrentPitPhase = PitPhase.None;
            IsOnPitRoad = false;

            _pitExitTimer.Reset();
            _pitRoadTimer.Reset();
            _pitStopTimer.Reset();
            _lastPitStopDuration = TimeSpan.Zero;

            _wasInPitLane = false;
            _wasInPitStall = false;

            // --- NEW: Reset new state properties ---
            LastDirectTravelTime = 0.0;
            LastTotalPitCycleTimeLoss = 0.0;
            LastPaceDeltaNetLoss = 0.0;
            _paceDeltaState = PaceDeltaState.Idle;
            _avgPaceAtPit = 0.0;
            _lastTimeOnPitRoad = TimeSpan.Zero;
            _trackMarkersLastKey = "unknown";
            lock (_markerGate)
            {
                _trackMarkerSessionState.Clear();
                _trackMarkerTriggers.Clear();
            }
            _pitEntryLastDistanceRaw_m = double.NaN;
            _pitEntryMissingMarkerWarned = false;
            _pitEntryMissingPitLimitWarned = false;
            _pitEntryPostLineHoldActive = false;
            _pitEntryLimiterOn = false;
            _pitEntrySpeedStatusState = 0;
            PitEntryBrakeCueState = PitEntryBrakeCueOff;
            PitEntryLineDebrief = "normal";
            PitEntryLineDebriefText = string.Empty;
            PitEntryLineTimeLoss_s = 0.0;
            PitEntryLineLateBy_m = 0.0;
            PitEntryLineDebriefSerial = 0;
            PlayerTrackPercentNormalized = double.NaN;
            PlayerPitBoxTrackPct = double.NaN;
        }

        public string PitEntryCueText
        {
            get
            {
                switch (PitEntryCue)
                {
                    case 1: return "OK";
                    case 2: return "BRAKE SOON";
                    case 3: return "BRAKE NOW";
                    case 4: return "LATE";
                    default: return "OFF";
                }
            }
        }

        public string PitEntryBrakeCueText
        {
            get
            {
                switch (PitEntryBrakeCueState)
                {
                    case PitEntryBrakeCueFault: return "FAULT";
                    case PitEntryBrakeCueReady: return "READY";
                    case PitEntryBrakeCueBrakeIn:
                    {
                        double brakeInM = Math.Max(0.0, PitEntryMargin_m - PitEntryBuffer_m);
                        if (double.IsNaN(brakeInM) || double.IsInfinity(brakeInM)) brakeInM = 0.0;
                        return $"BRAKE {brakeInM:F0}m";
                    }
                    case PitEntryBrakeCueBrakeNow: return "BRAKE NOW";
                    case PitEntryBrakeCueBrakeHard: return "BRAKE HARD";
                    case PitEntryBrakeCueSlowDown: return "SLOW DOWN";
                    case PitEntryBrakeCueSpeedOkay: return "SPEED OKAY";
                    case PitEntryBrakeCueBelowLimit: return "BELOW LIMIT";
                    case PitEntryBrakeCueTooSlow: return "TOO SLOW";
                    default: return "OFF";
                }
            }
        }

        public void ApplyPitEntryPostLineHold(bool isInPitLane, int pitBoxDistanceM)
        {
            if (!_pitEntryPostLineHoldActive) return;

            if (!isInPitLane || pitBoxDistanceM < 200)
            {
                _pitEntryPostLineHoldActive = false;
                ResetPitEntryAssistCueOutputsPreserveLineEvidence();
                return;
            }

            PitEntryAssistActive = true;
            NeutralizePitEntryLiveGeometryForPostLineHold();
            PitEntryBrakeCueState = ResolvePitEntryPostLineSpeedCueState();
            _pitEntryAssistWasActive = true;
        }

        private void SetPitEntryAssistFault()
        {
            ResetPitEntryAssistOutputs();
            PitEntryBrakeCueState = PitEntryBrakeCueFault;
        }

        private int ResolvePitEntrySpeedStatusState(double speedDeltaKph)
        {
            if (double.IsNaN(speedDeltaKph) || double.IsInfinity(speedDeltaKph)) return PitEntryBrakeCueSlowDown;

            switch (_pitEntrySpeedStatusState)
            {
                case PitEntryBrakeCueSlowDown:
                    if (speedDeltaKph <= 2.0 - PitEntrySpeedHysteresisKph) return PitEntryBrakeCueSpeedOkay;
                    return PitEntryBrakeCueSlowDown;

                case PitEntryBrakeCueSpeedOkay:
                    if (speedDeltaKph > 2.0 + PitEntrySpeedHysteresisKph) return PitEntryBrakeCueSlowDown;
                    if (speedDeltaKph < -10.0 - PitEntrySpeedHysteresisKph)
                        return speedDeltaKph < -20.0 - PitEntrySpeedHysteresisKph ? PitEntryBrakeCueTooSlow : PitEntryBrakeCueBelowLimit;
                    return PitEntryBrakeCueSpeedOkay;

                case PitEntryBrakeCueBelowLimit:
                    if (speedDeltaKph >= -10.0 + PitEntrySpeedHysteresisKph) return PitEntryBrakeCueSpeedOkay;
                    if (speedDeltaKph < -20.0 - PitEntrySpeedHysteresisKph) return PitEntryBrakeCueTooSlow;
                    return PitEntryBrakeCueBelowLimit;

                case PitEntryBrakeCueTooSlow:
                    if (speedDeltaKph >= -20.0 + PitEntrySpeedHysteresisKph)
                        return speedDeltaKph >= -10.0 + PitEntrySpeedHysteresisKph ? PitEntryBrakeCueSpeedOkay : PitEntryBrakeCueBelowLimit;
                    return PitEntryBrakeCueTooSlow;
            }

            if (speedDeltaKph > 2.0) return PitEntryBrakeCueSlowDown;
            if (speedDeltaKph >= -10.0) return PitEntryBrakeCueSpeedOkay;
            if (speedDeltaKph >= -20.0) return PitEntryBrakeCueBelowLimit;
            return PitEntryBrakeCueTooSlow;
        }

        private int ResolvePitEntryBrakeCueState()
        {
            if (_pitEntryPostLineHoldActive)
            {
                return ResolvePitEntryPostLineSpeedCueState();
            }

            return ResolvePitEntryPreLineBrakeCueState();
        }

        private int ResolvePitEntryPostLineSpeedCueState()
        {
            int speedStatusState = ResolvePitEntrySpeedStatusState(PitEntrySpeedDelta_kph);
            _pitEntrySpeedStatusState = speedStatusState;
            return speedStatusState;
        }

        private int ResolvePitEntryPreLineBrakeCueState()
        {
            _pitEntrySpeedStatusState = 0;

            if (!PitEntryAssistActive) return PitEntryBrakeCueOff;

            double brakeInM = PitEntryMargin_m - PitEntryBuffer_m;
            if (double.IsNaN(PitEntryMargin_m) || double.IsInfinity(PitEntryMargin_m) ||
                double.IsNaN(brakeInM) || double.IsInfinity(brakeInM))
            {
                return PitEntryBrakeCueFault;
            }

            if (_pitEntryLimiterOn && PitEntrySpeedDelta_kph <= PitEntryLineSpeedToleranceKph)
            {
                return ResolvePitEntryPostLineSpeedCueState();
            }

            if (PitEntryMargin_m < 0.0) return PitEntryBrakeCueBrakeHard;
            if (PitEntryMargin_m <= PitEntryBuffer_m) return PitEntryBrakeCueBrakeNow;
            if (brakeInM <= PitEntryBrakeInWindowM) return PitEntryBrakeCueBrakeIn;
            return PitEntryBrakeCueReady;
        }

        private void NeutralizePitEntryLiveGeometryForPostLineHold()
        {
            PitEntryDistanceToLine_m = 0.0;
            PitEntryRequiredDistance_m = 0.0;
            PitEntryMargin_m = 0.0;
            PitEntryCue = 0;
        }

        public void Update(GameData data, PluginManager pluginManager, bool pitScreenActive, bool isInPitLane, bool allowLearning)
        {
            if (!allowLearning) _paceDeltaState = PaceDeltaState.Idle;
            bool isInPitStall = allowLearning && Convert.ToBoolean(
                pluginManager.GetPropertyValue("DataCorePlugin.GameRawData.Telemetry.PlayerCarInPitStall") ?? false);
            if (!allowLearning)
            {
                // A relief driver can leave the scalar stall flag latched even after departure.
                _pitStopTimer.Reset();
                _wasInPitStall = false;
                _lastPitStopDuration = TimeSpan.Zero;
            }
            string trackKey = GetCanonicalTrackKey(pluginManager);
            _trackMarkersLastKey = trackKey;
            var sessionState = GetSessionState(trackKey, create: true);
            double carPct = NormalizeTrackPercent(data?.NewData?.TrackPositionPercent ?? double.NaN);
            PlayerTrackPercentNormalized = carPct;
            PlayerPitBoxTrackPct = ReadPlayerPitBoxTrackPct(pluginManager);

            if (double.IsNaN(sessionState.SessionStartTrackLengthM))
            {
                double trackLenKm = TrackLengthHelper.ParseTrackLengthKm(
                    pluginManager.GetPropertyValue("DataCorePlugin.GameRawData.SessionData.WeekendInfo.TrackLength"),
                    double.NaN);
                if (!double.IsNaN(trackLenKm))
                {
                    double lenM = trackLenKm * 1000.0;
                    sessionState.SessionStartTrackLengthM = lenM;
                    sessionState.SessionTrackLengthM = lenM;
                }
            }

            double trackLenM = sessionState.SessionTrackLengthM;

            // A transport reset cancels the stopwatch before an apparent lane exit.
            bool justExitedPits = _wasInPitLane && !isInPitLane && _pitRoadTimer.IsRunning;
            if (justExitedPits)
            {
                _pitExitTimer.Restart();

                // --- NEW: Calculate the Direct Travel Time on pit exit ---
                // This is the "Direct Stopwatch" method.
                if (allowLearning && _pitRoadTimer.IsRunning)
                {
                    _lastTimeOnPitRoad = _pitRoadTimer.Elapsed; // <-- NEW: latch tPit

                    double direct = _pitRoadTimer.Elapsed.TotalSeconds - _lastPitStopDuration.TotalSeconds;

                    // Discard impossible values (e.g., sitting in pits, resets, telemetry oddities)
                    if (!ValidTravel(_lastTimeOnPitRoad.TotalSeconds, _lastPitStopDuration.TotalSeconds))
                    {
                        _paceDeltaState = PaceDeltaState.Idle;
                        allowLearning = false;
                        SimHub.Logging.Current.Warn($"[LalaPlugin:Pit Cycle] Ignoring invalid Direct Travel Time ({direct:F2}s)");
                    }
                    else
                    {
                        LastDirectTravelTime = direct;
                        SimHub.Logging.Current.Info(
                            $"[LalaPlugin:Pit Cycle] Direct lane travel computed -> lane={_lastTimeOnPitRoad.TotalSeconds:F2}s, stop={_lastPitStopDuration.TotalSeconds:F2}s, direct={LastDirectTravelTime:F2}s");
                    }
                }
            }

            double linger = _getLingerTime != null ? Math.Max(0.5, _getLingerTime()) : 3.0;
            if (_pitExitTimer.IsRunning && _pitExitTimer.Elapsed.TotalSeconds >= linger)
                _pitExitTimer.Reset();

            double speedKph = data?.NewData?.SpeedKmh ?? 0.0;

            if (isInPitLane)
            {
                if (!_pitRoadTimer.IsRunning)
                {
                    _pitRoadTimer.Restart();
                    // --- Reset last stop duration on entry to prevent using stale data for drive-throughs ---
                    _lastPitStopDuration = TimeSpan.Zero;
                }
                // IGNORE early pit-outs before any valid racing lap
                var lapsCompleted = data?.NewData?.CompletedLaps ?? 0;
                if (lapsCompleted < 1)
                {
                    // Keep live pit phase and Pit Entry Assist handover state current even on
                    // pre-race/out-lap pit-road passes where pit-loss learning is intentionally
                    // suppressed. Without this, an EnteringPits pre-line phase can remain latched
                    // through pit lane and block Box Entry visibility/assist handover.
                    UpdatePitStallTimingTransition(isInPitStall, pluginManager);
                    UpdatePitPhase(data, pluginManager, isInPitLane, isInPitStall);
                    UpdatePitEntryAssist(data, pluginManager, ConfigPitEntryDecelMps2, ConfigPitEntryBufferM, pitScreenActive);
                    if (allowLearning) UpdateTrackMarkers(trackKey, carPct, trackLenM, isInPitLane, justExitedPits, isInPitStall, speedKph);
                    _paceDeltaState = PaceDeltaState.Idle;
                    IsOnPitRoad = isInPitLane;
                    _wasInPitLane = isInPitLane;
                    _wasInPitStall = isInPitStall;
                    return;
                }
            }
            else
            {
                if (_pitRoadTimer.IsRunning) _pitRoadTimer.Reset();
            }

            UpdatePitStallTimingTransition(isInPitStall, pluginManager);

            // --- Store the previous phase before updating to the new one ---
            //var previousPhase = CurrentPitPhase;
            UpdatePitPhase(data, pluginManager, isInPitLane, isInPitStall);
           
            UpdatePitEntryAssist(data, pluginManager, ConfigPitEntryDecelMps2, ConfigPitEntryBufferM, pitScreenActive);
            if (allowLearning) UpdateTrackMarkers(trackKey, carPct, trackLenM, isInPitLane, justExitedPits, isInPitStall, speedKph);

            // If we have just left the pits, start waiting for the out-lap.
            if (justExitedPits)
            {
                // Only arm if we've actually started racing
                var lapsCompleted = data?.NewData?.CompletedLaps ?? 0;
                if (allowLearning && lapsCompleted >= 1)
                {
                    SimHub.Logging.Current.Info(
                        $"[LalaPlugin:Pit Cycle] Pit exit detected – lane={_lastTimeOnPitRoad.TotalSeconds:F2}s, stop={_lastPitStopDuration.TotalSeconds:F2}s, direct={LastDirectTravelTime:F2}s. Awaiting pit-lap completion.");
                    _paceDeltaState = PaceDeltaState.AwaitingPitLap;
                    _pitLapSeconds = 0.0;
                }
                else
                {
                    _paceDeltaState = PaceDeltaState.Idle;
                }
            }


            IsOnPitRoad = isInPitLane;
            _wasInPitLane = isInPitLane;
            _wasInPitStall = isInPitStall;
        }

        private void UpdatePitStallTimingTransition(bool isInPitStall, PluginManager pluginManager)
        {
            if (isInPitStall && !_wasInPitStall)
            {
                _pitStopTimer.Restart();
            }
            else if (!isInPitStall && _wasInPitStall)
            {
                _pitStopTimer.Stop();
                _lastPitStopDuration = _pitStopTimer.Elapsed;

                // --- NEW: Add validation check for our internal tStop timer ---
                object stopTimeProp = pluginManager.GetPropertyValue("DataCorePlugin.GameData.LastPitStopDuration");
                double simhubStopSeconds = stopTimeProp is TimeSpan span
                    ? span.TotalSeconds : Convert.ToDouble(stopTimeProp ?? 0.0);
                SimHub.Logging.Current.Debug($"[LalaPlugin:Pit Cycle] Stop Time Validation -> Internal: {_lastPitStopDuration.TotalSeconds:F2}s, SimHub: {simhubStopSeconds:F2}s");

                _pitStopTimer.Reset();
            }
        }

        private void UpdatePitEntryAssist(GameData data, PluginManager pluginManager, double profileDecel_mps2, double profileBuffer_m, bool pitScreenActive)
        {
            // Clamp profile values to sane range
            double a = Math.Max(5.0, Math.Min(25.0, profileDecel_mps2));
            double buffer = Math.Max(0.0, Math.Min(50.0, profileBuffer_m));

            PitEntryDecelProfile_mps2 = a;
            PitEntryBuffer_m = buffer;

            // Inputs
            double speedKph = data?.NewData?.SpeedKmh ?? 0.0;
            bool isInPitLane = (data?.NewData?.IsInPitLane ?? 0) != 0;

            // IMPORTANT: use the engine’s pit-lane edge (set in Update())
            bool crossedPitLineThisTick = isInPitLane && !_wasInPitLane;

            // Pit limit (native session data only)
            double pitLimitKph =
                ReadDouble(pluginManager, "DataCorePlugin.GameRawData.SessionData.WeekendInfo.TrackPitSpeedLimit", double.NaN);

            if (double.IsNaN(pitLimitKph) || pitLimitKph <= 0.1)
            {
                if (!_pitEntryMissingPitLimitWarned)
                {
                    _pitEntryMissingPitLimitWarned = true;
                    SimHub.Logging.Current.Warn(
                        "[LalaPlugin:PitEntryAssist] Session pit-speed authority unavailable. " +
                        "Legacy IRacingExtraProperties pit-speed fallback is removed; Pit Entry Assist outputs remain reset/off until session pit limit is valid.");
                }
                SetPitEntryAssistFault();
                return;
            }
            _pitEntryMissingPitLimitWarned = false;

            PitEntrySpeedDelta_kph = speedKph - pitLimitKph;

            if (isInPitLane && !crossedPitLineThisTick && _pitEntryPostLineHoldActive)
            {
                return;
            }

            // Arming (EnteringPits OR limiter ON and overspeed > +2kph)
            bool limiterOn = (data?.NewData?.PitLimiterOn ?? 0) != 0;
            _pitEntryLimiterOn = limiterOn;
            bool autoArmed = (CurrentPitPhase == PitPhase.EnteringPits) || (limiterOn && PitEntrySpeedDelta_kph > 2.0);

            // Distance to pit entry (authoritative source: stored markers only)
            double dToEntry_m = double.NaN;

            // Precompute stored marker validity
            double carPct = NormalizeTrackPercent(data?.NewData?.TrackPositionPercent ?? double.NaN);

            var stored = GetStoredTrackMarkers(_trackMarkersLastKey);
            double storedEntryPct = stored?.PitEntryTrkPct ?? double.NaN;

            var session = GetSessionState(_trackMarkersLastKey);
            double sessionTrackLenM = session?.SessionTrackLengthM ?? double.NaN;

            bool useStored = !double.IsNaN(carPct) &&
                             !double.IsNaN(storedEntryPct) && storedEntryPct >= 0.0 && storedEntryPct <= 1.0 &&
                             !double.IsNaN(sessionTrackLenM) && sessionTrackLenM >= MinTrackLengthM && sessionTrackLenM <= MaxTrackLengthM &&
                             !string.Equals(_trackMarkersLastKey, "unknown", StringComparison.OrdinalIgnoreCase);

            // PRIMARY: use stored pct + cached track length
            if (useStored)
            {
                double trackLen_m = sessionTrackLenM;
                double dp = storedEntryPct - carPct;
                if (dp < 0) dp += 1.0;
                dToEntry_m = dp * trackLen_m;
                _pitEntryMissingMarkerWarned = false;
            }
            else
            {
                if (!_pitEntryMissingMarkerWarned)
                {
                    _pitEntryMissingMarkerWarned = true;
                    SimHub.Logging.Current.Warn(
                        $"[LalaPlugin:PitEntryAssist] Stored pit-entry marker unavailable for track='{_trackMarkersLastKey}'. " +
                        "Legacy iRacingExtraProperties pit-entry fallbacks are disabled (DistanceToPitEntry, PitEntryTrkPct).");
                }
                SetPitEntryAssistFault();
                return;
            }

            double dToEntryRaw_m = dToEntry_m;
            if (double.IsNaN(dToEntryRaw_m) || double.IsInfinity(dToEntryRaw_m))
            {
                SetPitEntryAssistFault();
                return;
            }

            if (!double.IsNaN(_pitEntryLastDistanceRaw_m) && dToEntryRaw_m > _pitEntryLastDistanceRaw_m + 1.0 && !crossedPitLineThisTick)
            {
                ResetPitEntryAssistOutputs();
                _pitEntryLastDistanceRaw_m = dToEntryRaw_m;
                return;
            }

            // Window clamp (your spec)
            dToEntry_m = Math.Max(0.0, Math.Min(500.0, dToEntry_m));
            double dToEntryGuided_m = Math.Max(0.0, dToEntry_m - buffer);

            bool pitScreenEligible = pitScreenActive && !isInPitLane && dToEntryRaw_m <= 500.0;
            bool armed = autoArmed || pitScreenEligible;

            // If we are NOT armed and did NOT cross the line this tick -> fully reset and exit
            if (!armed && !crossedPitLineThisTick)
            {
                ResetPitEntryAssistOutputs();
                _pitEntryLastDistanceRaw_m = dToEntryRaw_m;
                return;
            }

            // If we’re armed: keep the 500m inhibit behaviour.
            // If we crossed the line: DO NOT early-return; we want LINE to log.
            if (dToEntry_m >= 500.0 && !crossedPitLineThisTick)
            {
                ResetPitEntryAssistOutputs();
                _pitEntryLastDistanceRaw_m = dToEntryRaw_m;
                return;
            }

            if (isInPitLane && !crossedPitLineThisTick)
            {
                if (!_pitEntryPostLineHoldActive) ResetPitEntryAssistOutputs();
                _pitEntryLastDistanceRaw_m = dToEntryRaw_m;
                return;
            }

            // Required distance under constant decel to reach pit speed at the line
            double v = Math.Max(0.0, speedKph / 3.6);
            double vT = Math.Max(0.0, pitLimitKph / 3.6);

            double dReq = 0.0;
            if (v > vT + 0.05)
                dReq = (v * v - vT * vT) / (2.0 * a);

            double margin = dToEntryGuided_m - dReq;

            // Publish
            PitEntryAssistActive = true;
            PitEntryDistanceToLine_m = dToEntryGuided_m;
            PitEntryRequiredDistance_m = dReq;
            PitEntryMargin_m = margin;

            // Cue thresholds (as agreed)
            if (margin < -buffer) PitEntryCue = 4;          // Late
            else if (margin <= 0) PitEntryCue = 3;          // BrakeNow
            else if (margin <= buffer) PitEntryCue = 2;     // BrakeSoon
            else PitEntryCue = 1;                           // OK

            PitEntryBrakeCueState = ResolvePitEntryBrakeCueState();

            // --- Edge-triggered logging (no spam) ---
            if (PitEntryAssistActive && !_pitEntryAssistWasActive)
            {
                // Reset firstOK tracking at activation start
                _pitEntryFirstCompliantCaptured = false;
                _pitEntryFirstCompliantDToLine_m = double.NaN;
                _pitEntryFirstCompliantRawDToLine_m = double.NaN;
                PitEntryLineTimeLoss_s = 0.0;
                PitEntryLineLateBy_m = 0.0;

                SimHub.Logging.Current.Info(
                    $"[LalaPlugin:PitEntryAssist] ACTIVATE " +
                    $"dToLineRaw={dToEntryRaw_m:F1}m " +
                    $"dToLineGuided={PitEntryDistanceToLine_m:F1}m " +
                    $"dReq={PitEntryRequiredDistance_m:F1}m " +
                    $"margin={PitEntryMargin_m:F1}m " +
                    $"spdΔ={PitEntrySpeedDelta_kph:F1}kph " +
                    $"decel={PitEntryDecelProfile_mps2:F1} " +
                    $"buffer={PitEntryBuffer_m:F1} " +
                    $"cue={PitEntryCue}"
                );
            }

            // Capture first compliant/marginal point AFTER ACTIVATE reset
            if (!_pitEntryFirstCompliantCaptured && PitEntrySpeedDelta_kph <= PitEntryLineSpeedToleranceKph)
            {
                _pitEntryFirstCompliantCaptured = true;
                _pitEntryFirstCompliantDToLine_m = PitEntryDistanceToLine_m;
                _pitEntryFirstCompliantRawDToLine_m = dToEntryRaw_m;
            }

            // LINE log (exactly once on pit-lane entry)
            if (crossedPitLineThisTick)
            {
                _pitEntryPostLineHoldActive = true;
                PitEntryLineDebriefSerial++;
                bool entrySafe = PitEntrySpeedDelta_kph <= 0.0;
                bool hitLimiter = _pitEntryFirstCompliantCaptured && !double.IsNaN(_pitEntryFirstCompliantRawDToLine_m);
                string firstOkText = hitLimiter
                    ? (_pitEntryFirstCompliantRawDToLine_m.ToString("F1") + "m")
                    : "n/a";

                double timeLossSec = 0.0;
                if (hitLimiter)
                {
                    double limitSpeedMps = Math.Max(0.1, pitLimitKph / 3.6);
                    double currentSpeedMps = Math.Max(0.1, speedKph / 3.6);
                    double distanceM = Math.Max(0.0, _pitEntryFirstCompliantRawDToLine_m);
                    double tOpt = distanceM / limitSpeedMps;
                    double tActual = distanceM / currentSpeedMps;
                    timeLossSec = Math.Max(0.0, tActual - tOpt);
                }

                PitEntryLineTimeLoss_s = timeLossSec;
                PitEntryLineLateBy_m = 0.0;

                if (entrySafe)
                {
                    bool entrySafeEarly = hitLimiter && _pitEntryFirstCompliantRawDToLine_m >= PitEntryBuffer_m;
                    PitEntryLineDebrief = entrySafeEarly ? "safe" : "normal";
                    PitEntryLineDebriefText = hitLimiter
                        ? $"{PitEntryLineDebrief.ToUpperInvariant()} entry: below limiter {firstOkText} before line, time loss +{timeLossSec:F2}s."
                        : $"{PitEntryLineDebrief.ToUpperInvariant()} entry: below limiter n/a before line.";

                    SimHub.Logging.Current.Info(
                        $"[LalaPlugin:PitEntryAssist] ENTRY LINE {PitEntryLineDebrief.ToUpperInvariant()}: " +
                        $"Speed Δ at Line {PitEntrySpeedDelta_kph:+0.0;-0.0;0.0}kph, " +
                        $"Below Limiter at {firstOkText}, " +
                        $"Time Loss: +{timeLossSec:F2}s"
                    );
                }
                else if (PitEntrySpeedDelta_kph <= PitEntryLineSpeedToleranceKph)
                {
                    PitEntryLineDebrief = "normal";
                    PitEntryLineDebriefText =
                        $"NORMAL entry: Speed Δ at line {PitEntrySpeedDelta_kph:+0.0;-0.0;0.0}kph within {PitEntryLineSpeedToleranceKph:F1}kph margin.";

                    SimHub.Logging.Current.Info(
                        $"[LalaPlugin:PitEntryAssist] ENTRY LINE NORMAL: " +
                        $"Speed Δ at Line {PitEntrySpeedDelta_kph:+0.0;-0.0;0.0}kph, " +
                        $"Within {PitEntryLineSpeedToleranceKph:F1}kph Margin, " +
                        $"Below Limiter at {firstOkText}, " +
                        $"Time Loss: +{timeLossSec:F2}s"
                    );
                }
                else
                {
                    PitEntryLineDebrief = "bad";
                    double lateByM = Math.Max(0.0, -PitEntryMargin_m);
                    PitEntryLineLateBy_m = lateByM;
                    string lateText = lateByM >= 0.05
                        ? $", braked {lateByM:F1}m too late"
                        : string.Empty;
                    PitEntryLineDebriefText =
                        $"BAD entry: Speed Δ at line {PitEntrySpeedDelta_kph:+0.0;-0.0;0.0}kph{lateText}.";
                    PitEntryLineTimeLoss_s = 0.0;

                    SimHub.Logging.Current.Info(
                        $"[LalaPlugin:PitEntryAssist] ENTRY LINE BAD: " +
                        $"Speed Δ at Line {PitEntrySpeedDelta_kph:+0.0;-0.0;0.0}kph" +
                        (lateByM >= 0.05 ? $", Braked {lateByM:F1}m too late" : string.Empty)
                    );
                }
            }

            _pitEntryLastDistanceRaw_m = dToEntryRaw_m;
            _pitEntryAssistWasActive = PitEntryAssistActive;
        }

        private static double ReadDouble(PluginManager pluginManager, string prop, double fallback)
        {
            try
            {
                var v = pluginManager.GetPropertyValue(prop);
                if (v == null) return fallback;

                if (v is double d) return d;
                if (v is float f) return (double)f;
                if (v is int i) return (double)i;
                if (v is long l) return (double)l;

                if (v is string s)
                {
                    s = s.Trim();
                    var m = System.Text.RegularExpressions.Regex.Match(s, @"[-+]?\d+(\.\d+)?");
                    if (m.Success)
                    {
                        if (double.TryParse(
                                m.Value,
                                System.Globalization.NumberStyles.Float,
                                System.Globalization.CultureInfo.InvariantCulture,
                                out var parsed))
                            return parsed;
                    }
                    return fallback;
                }

                return Convert.ToDouble(v, System.Globalization.CultureInfo.InvariantCulture);
            }
            catch
            {
                return fallback;
            }
        }

        private void ResetPitEntryAssistOutputs()
        {
            ResetPitEntryAssistCueOutputsPreserveLineEvidence();
            PitEntrySpeedDelta_kph = 0.0;
            PitEntryLineLateBy_m = 0.0;
        }

        private void ResetPitEntryAssistCueOutputsPreserveLineEvidence()
        {
            // Log END once per activation
            if (_pitEntryAssistWasActive)
            {
                SimHub.Logging.Current.Info("[LalaPlugin:PitEntryAssist] END");
                _pitEntryFirstCompliantCaptured = false;
                _pitEntryFirstCompliantDToLine_m = double.NaN;
                _pitEntryFirstCompliantRawDToLine_m = double.NaN;
                _pitEntryAssistWasActive = false;
            }

            PitEntryAssistActive = false;
            PitEntryDistanceToLine_m = 0.0;
            PitEntryRequiredDistance_m = 0.0;
            PitEntryMargin_m = 0.0;
            PitEntryCue = 0;
            PitEntryBrakeCueState = PitEntryBrakeCueOff;
            _pitEntrySpeedStatusState = 0;
            // keep PitEntryDecelProfile_mps2 / PitEntryBuffer_m as last-used (useful for debugging)
            // keep PitEntrySpeedDelta_kph / PitEntryLine* evidence for Pit Debrief handoff
        }


        // --- Method to be called from LalaLaunch.cs when the out-lap is complete ---
        public void FinalizePaceDeltaCalculation(double outLapTime, double averagePace, bool isLapValid)
        {
            // We call this at every S/F crossing; act only when armed.
            if (_paceDeltaState == PaceDeltaState.AwaitingPitLap)
            {
                // First lap after pit exit = PIT LAP (includes the stop)
                if (!isLapValid)
                {
                    SimHub.Logging.Current.Debug("[LalaPlugin:Pit Cycle] Pit-lap invalid – aborting pit-cycle evaluation.");
                    ResetPaceDelta();
                    return;
                }
              
                _avgPaceAtPit = averagePace;
                _pitLapSeconds = outLapTime;   // this first finalize call is the PIT LAP

                SimHub.Logging.Current.Info($"[LalaPlugin:Pit Cycle] Pit-lap captured = {_pitLapSeconds:F2}s – awaiting out-lap completion.");
                _paceDeltaState = PaceDeltaState.AwaitingOutLap;
                return; // wait for next S/F
            }

            if (_paceDeltaState != PaceDeltaState.AwaitingOutLap)
                return;

            // This lap is the OUT-LAP
            if (!isLapValid)
            {
                SimHub.Logging.Current.Debug("[LalaPlugin:Pit Cycle] Out-lap invalid – aborting pit-cycle evaluation.");
                ResetPaceDelta();
                return;
            }

            double outLapSec = outLapTime; // this finalize call is the OUT LAP
            double avg = averagePace;
            double stopSeconds = _lastPitStopDuration.TotalSeconds;

            // Canonical DTL (drive-through loss vs race pace), flooring tiny negatives
            // DTL = (Lpit - Stop + Lout) - 2*Avg
            double dtl = (_pitLapSeconds - stopSeconds + outLapSec) - (2.0 * avg);
            LastTotalPitCycleTimeLoss = Math.Max(0.0, dtl);

            // Keep NetMinusStop for diagnostics (DTL - stop), floored
            LastPaceDeltaNetLoss = Math.Max(0.0, LastTotalPitCycleTimeLoss - stopSeconds);

            SimHub.Logging.Current.Info(
                $"[LalaPlugin:Pit Cycle] DTL computed (formula): Total={LastTotalPitCycleTimeLoss:F2}s, NetMinusStop={LastPaceDeltaNetLoss:F2}s " +
                $"(avg={avg:F2}s, pitLap={_pitLapSeconds:F2}s, outLap={outLapSec:F2}s, stop={stopSeconds:F2}s)");

            // Fire a single, typed callback to avoid double notifications
            OnValidPitStopTimeLossCalculated?.Invoke(LastTotalPitCycleTimeLoss, "total");

            ResetPaceDelta(); // back to Idle until next pit entry
        }


        private void ResetPaceDelta()
        {
            _paceDeltaState = PaceDeltaState.Idle;
            _avgPaceAtPit = 0.0;
            _pitLapSeconds = 0.0;
        }

        // === Track Markers (auto-learn + store) ===
        public double TrackMarkersStoredEntryPct => GetStoredTrackMarkers(_trackMarkersLastKey)?.PitEntryTrkPct ?? double.NaN;
        public double TrackMarkersStoredExitPct => GetStoredTrackMarkers(_trackMarkersLastKey)?.PitExitTrkPct ?? double.NaN;
        public bool TrackMarkersStoredLocked => GetStoredTrackMarkers(_trackMarkersLastKey)?.Locked ?? true;
        public string TrackMarkersTrackKey => _trackMarkersLastKey ?? "unknown";
        public string TrackMarkersStoredLastUpdatedUtc
        {
            get
            {
                var dt = GetStoredTrackMarkers(_trackMarkersLastKey)?.LastUpdatedUtc ?? DateTime.MinValue;
                return dt == DateTime.MinValue ? string.Empty : dt.ToString("o");
            }
        }

        public double TrackMarkersSessionTrackLengthM => GetSessionState(_trackMarkersLastKey)?.SessionTrackLengthM ?? double.NaN;
        public bool TrackMarkersSessionTrackLengthChanged => GetSessionState(_trackMarkersLastKey)?.TrackLengthChanged ?? false;
        public bool TrackMarkersSessionNeedsEntryRefresh => GetSessionState(_trackMarkersLastKey)?.NeedsEntryRefresh ?? false;
        public bool TrackMarkersSessionNeedsExitRefresh => GetSessionState(_trackMarkersLastKey)?.NeedsExitRefresh ?? false;

        public bool TryGetStoredTrackMarkers(string trackKey, out double entryPct, out double exitPct, out DateTime lastUpdatedUtc, out bool locked)
        {
            lock (_markerGate)
            {
                EnsureTrackMarkerStoreLoaded();
                string key = NormalizeTrackKey(trackKey);

                if (string.IsNullOrWhiteSpace(key) || string.Equals(key, "unknown", StringComparison.OrdinalIgnoreCase))
                {
                    entryPct = double.NaN;
                    exitPct = double.NaN;
                    locked = true;
                    lastUpdatedUtc = DateTime.MinValue;
                    return false;
                }

                var record = GetStoredTrackMarkers(key);
                if (record == null)
                {
                    entryPct = double.NaN;
                    exitPct = double.NaN;
                    locked = true;
                    lastUpdatedUtc = DateTime.MinValue;
                    return false;
                }

                entryPct = record.PitEntryTrkPct;
                exitPct = record.PitExitTrkPct;
                locked = record.Locked;
                lastUpdatedUtc = record.LastUpdatedUtc;
                return true;
            }
        }

        public bool TryDequeueTrackMarkerTrigger(out TrackMarkerTriggerEvent trigger)
        {
            lock (_markerGate)
            {
                if (_trackMarkerTriggers.Count > 0)
                {
                    trigger = _trackMarkerTriggers.Dequeue();
                    return true;
                }

                trigger = default;
                return false;
            }
        }

        public void SetTrackMarkersLock(string trackKey, bool locked)
        {
            lock (_markerGate)
            {
                EnsureTrackMarkerStoreLoaded();
                if (!_markerWritable) return;
                string key = NormalizeTrackKey(trackKey);
                if (string.Equals(key, "unknown", StringComparison.OrdinalIgnoreCase))
                    return;
                var record = GetOrCreateTrackMarkerRecord(key);
                if (record.Locked == locked)
                    return;
                record.Locked = locked;
                if (!SaveTrackMarkers()) return;
                SimHub.Logging.Current.Info($"[LalaPlugin:TrackMarkers] lock trackKey={key} locked={locked}");
            }
        }

        public void ResetTrackMarkersForKey(string trackKey)
        {
            lock (_markerGate)
            {
                EnsureTrackMarkerStoreLoaded();
                if (!_markerWritable) return;
                string key = NormalizeTrackKey(trackKey);
                if (string.Equals(key, "unknown", StringComparison.OrdinalIgnoreCase))
                    return;

                var record = GetOrCreateTrackMarkerRecord(key);
                record.PitEntryTrkPct = double.NaN;
                record.PitExitTrkPct = double.NaN;
                record.LastUpdatedUtc = DateTime.MinValue;
                SaveTrackMarkers();
            }
        }

        private void UpdateTrackMarkers(string trackKey, double carPct, double trackLenM, bool isInPitLane, bool justExitedPits, bool isInPitStall, double speedKph)
        {
            lock (_markerGate)
            {
                EnsureTrackMarkerStoreLoaded();
                if (!_markerWritable) return;

                string key = NormalizeTrackKey(trackKey);
                if (string.Equals(key, "unknown", StringComparison.OrdinalIgnoreCase))
                    return;

                var record = GetOrCreateTrackMarkerRecord(key);
                var session = GetSessionState(key, create: true);

                UpdateSessionTrackLength(session, record, trackLenM, key);
                if (!_markerWritable) return;

                bool entryEdge = isInPitLane && !_wasInPitLane;
                bool exitEdge = justExitedPits;

                if (entryEdge)
                {
                    if (!isInPitStall && speedKph > 5.0)
                    {
                        HandlePitLineEdge(record, session, key, carPct, isEntry: true);
                    }
                    else
                    {
                        SimHub.Logging.Current.Info(
                            $"[LalaPlugin:TrackMarkers] block entry capture track='{key}' pitStall={isInPitStall} speed={speedKph:F1}kph");
                    }
                }

                if (exitEdge && _markerWritable)
                {
                    if (!isInPitStall && speedKph > 10.0)
                    {
                        HandlePitLineEdge(record, session, key, carPct, isEntry: false);
                    }
                    else
                    {
                        SimHub.Logging.Current.Info(
                            $"[LalaPlugin:TrackMarkers] block exit capture track='{key}' pitStall={isInPitStall} speed={speedKph:F1}kph");
                    }
                }

                if (!_markerWritable) return;
                TryFireFirstCapture(record, session, key);
                TryFireLinesRefreshed(session, key);
            }
        }

        private void UpdateSessionTrackLength(TrackMarkerSessionState session, TrackMarkerRecord record, double trackLenM, string key)
        {
            if (double.IsNaN(trackLenM) || trackLenM < MinTrackLengthM || trackLenM > MaxTrackLengthM)
                return;

            if (double.IsNaN(session.SessionStartTrackLengthM))
            {
                session.SessionStartTrackLengthM = trackLenM;
                session.SessionTrackLengthM = trackLenM;
                return;
            }

            session.SessionTrackLengthM = trackLenM;

            if (!session.TrackLengthChanged)
            {
                double delta = Math.Abs(trackLenM - session.SessionStartTrackLengthM);
                if (delta > TrackLengthChangeThresholdM)
                {
                    if (record.Locked)
                    {
                        record.Locked = false;
                        if (!SaveTrackMarkers()) return;
                    }

                    session.TrackLengthChanged = true;
                    session.NeedsEntryRefresh = true;
                    session.NeedsExitRefresh = true;

                    SimHub.Logging.Current.Info(
                        $"[LalaPlugin:TrackMarkers] track length change detected for '{key}' ({session.SessionStartTrackLengthM:F1}m -> {trackLenM:F1}m). Unlocking and forcing refresh.");
                    EnqueueTrackMarkerTrigger(new TrackMarkerTriggerEvent
                    {
                        TrackKey = key,
                        Trigger = TrackMarkerTriggerType.TrackLengthChanged,
                        StartTrackLengthM = session.SessionStartTrackLengthM,
                        CurrentTrackLengthM = trackLenM,
                        TrackLengthDeltaM = delta
                    });
                }
            }
        }

        private void HandlePitLineEdge(TrackMarkerRecord record, TrackMarkerSessionState session, string key, double carPct, bool isEntry)
        {
            double pct = NormalizeTrackPercent(carPct);
            if (double.IsNaN(pct))
                return;

            if (isEntry && pct < 0.50)
            {
                SimHub.Logging.Current.Info(
                    $"[LalaPlugin:TrackMarkers] block entry capture track='{key}' pct={pct:F4} (below min bound)");
                return;
            }

            if (!isEntry && pct > 0.50)
            {
                SimHub.Logging.Current.Info(
                    $"[LalaPlugin:TrackMarkers] block exit capture track='{key}' pct={pct:F4} (above max bound)");
                return;
            }

            double stored = isEntry ? record.PitEntryTrkPct : record.PitExitTrkPct;
            bool missing = double.IsNaN(stored) || stored == 0.0;
            bool refreshOverride = session.TrackLengthChanged &&
                                   ((isEntry && session.NeedsEntryRefresh) || (!isEntry && session.NeedsExitRefresh));
            bool locked = record.Locked && !missing && !refreshOverride;

            bool shouldOverwrite = false;

            if (locked && !session.LockedMismatchTriggered)
            {
                double deltaPct = WrapAbsDeltaPct(pct, stored);
                if (!double.IsNaN(deltaPct) && deltaPct > TrackMarkerDeltaTolerancePct)
                {
                    session.LockedMismatchTriggered = true;
                    EnqueueTrackMarkerTrigger(new TrackMarkerTriggerEvent
                    {
                        TrackKey = key,
                        Trigger = TrackMarkerTriggerType.LockedMismatch,
                        EntryPct = record.PitEntryTrkPct,
                        ExitPct = record.PitExitTrkPct,
                        CandidateEntryPct = isEntry ? pct : double.NaN,
                        CandidateExitPct = isEntry ? double.NaN : pct,
                        TolerancePct = TrackMarkerDeltaTolerancePct
                    });
                }
            }

            if (missing)
            {
                shouldOverwrite = true;
            }
            else if (refreshOverride)
            {
                shouldOverwrite = true;
            }
            else if (!locked && WrapAbsDeltaPct(pct, stored) > TrackMarkerDeltaTolerancePct)
            {
                shouldOverwrite = true;
            }

            if (!shouldOverwrite)
                return;

            if (isEntry)
            {
                record.PitEntryTrkPct = pct;
            }
            else
            {
                record.PitExitTrkPct = pct;
            }

            record.LastUpdatedUtc = DateTime.UtcNow;
            if (!SaveTrackMarkers()) return;

            if (refreshOverride)
            {
                if (isEntry) session.NeedsEntryRefresh = false;
                else session.NeedsExitRefresh = false;
            }

            string edgeName = isEntry ? "entry" : "exit";
            string reason = missing ? "capture" : refreshOverride ? "refresh" : "update";
            SimHub.Logging.Current.Info(
                $"[LalaPlugin:TrackMarkers] {reason} {edgeName} pct track='{key}' pct={pct:F4} locked={record.Locked}");
        }

        private void TryFireFirstCapture(TrackMarkerRecord record, TrackMarkerSessionState session, string key)
        {
            if (session.FirstCaptureTriggered)
                return;

            if (IsValidPct(record.PitEntryTrkPct) && IsValidPct(record.PitExitTrkPct))
            {
                session.FirstCaptureTriggered = true;
                EnqueueTrackMarkerTrigger(new TrackMarkerTriggerEvent
                {
                    TrackKey = key,
                    Trigger = TrackMarkerTriggerType.FirstCapture,
                    EntryPct = record.PitEntryTrkPct,
                    ExitPct = record.PitExitTrkPct,
                    Locked = record.Locked
                });
            }
        }

        private void TryFireLinesRefreshed(TrackMarkerSessionState session, string key)
        {
            if (!session.TrackLengthChanged || session.NeedsEntryRefresh || session.NeedsExitRefresh || session.LinesRefreshedTriggered)
                return;

            session.LinesRefreshedTriggered = true;
            EnqueueTrackMarkerTrigger(new TrackMarkerTriggerEvent
            {
                TrackKey = key,
                Trigger = TrackMarkerTriggerType.LinesRefreshed
            });
        }

        private void EnqueueTrackMarkerTrigger(TrackMarkerTriggerEvent trigger)
        {
            _trackMarkerTriggers.Enqueue(trigger);
        }

        private TrackMarkerRecord GetStoredTrackMarkers(string trackKey)
        {
            lock (_markerGate)
            {
                string key = NormalizeTrackKey(trackKey);
                if (string.IsNullOrWhiteSpace(key))
                    return null;
                _trackMarkerStore.TryGetValue(key, out var rec);
                return rec;
            }
        }

        private TrackMarkerRecord GetOrCreateTrackMarkerRecord(string trackKey)
        {
            string key = NormalizeTrackKey(trackKey);
            if (!_trackMarkerStore.TryGetValue(key, out var rec))
            {
                rec = new TrackMarkerRecord { Locked = true };
                _trackMarkerStore[key] = rec;
            }

            return rec;
        }

        private TrackMarkerSessionState GetSessionState(string trackKey, bool create = false)
        {
            lock (_markerGate)
            {
                string key = NormalizeTrackKey(trackKey);
                if (string.IsNullOrWhiteSpace(key))
                    return null;

                if (_trackMarkerSessionState.TryGetValue(key, out var state))
                    return state;

                if (!create)
                    return null;

                state = new TrackMarkerSessionState();
                _trackMarkerSessionState[key] = state;
                return state;
            }
        }

        private string GetCanonicalTrackKey(PluginManager pluginManager)
        {
            try
            {
                string rawKey = Convert.ToString(pluginManager.GetPropertyValue("DataCorePlugin.GameData.TrackCode") ?? string.Empty);
                string rawName = Convert.ToString(
                    pluginManager.GetPropertyValue("DataCorePlugin.GameData.TrackNameWithConfig") ??
                    pluginManager.GetPropertyValue("DataCorePlugin.GameData.TrackName") ??
                    string.Empty);

                rawKey = NormalizeTrackKey(rawKey);
                rawName = NormalizeTrackKey(rawName);

                if (!string.IsNullOrWhiteSpace(rawKey))
                    return rawKey;
                if (!string.IsNullOrWhiteSpace(rawName))
                    return rawName;

                return "unknown";
            }
            catch
            {
                return "unknown";
            }
        }

        private string NormalizeTrackKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return "unknown";
            var trimmed = key.Trim();
            if (trimmed.Equals("unknown", StringComparison.OrdinalIgnoreCase))
                return "unknown";
            return trimmed;
        }

        private double NormalizeTrackPercent(double pct)
        {
            if (double.IsNaN(pct)) return double.NaN;
            if (pct > 1.0001 && pct <= 100.0) pct /= 100.0;
            if (pct < 0.0 || pct > 1.0) return double.NaN;
            return pct;
        }

        private double WrapAbsDeltaPct(double a, double b)
        {
            if (double.IsNaN(a) || double.IsNaN(b)) return double.NaN;
            double diff = a - b;
            diff = (diff + 1.0) % 1.0;
            if (diff > 0.5) diff -= 1.0;
            return Math.Abs(diff);
        }

        private bool IsValidPct(double pct)
        {
            return !double.IsNaN(pct) && pct > 0.0 && pct <= 1.0;
        }

        private double ReadPlayerPitBoxTrackPct(PluginManager pluginManager)
        {
            if (pluginManager == null) return double.NaN;

            try
            {
                object pitBoxTrackPctRaw = pluginManager.GetPropertyValue("DataCorePlugin.GameRawData.SessionData.DriverInfo.DriverPitTrkPct");
                if (pitBoxTrackPctRaw == null) return double.NaN;

                return NormalizeTrackPercent(Convert.ToDouble(pitBoxTrackPctRaw));
            }
            catch
            {
                return double.NaN;
            }
        }

        private string GetTrackMarkersFolderPath()
        {
            return PluginStorage.GetPluginFolder();

        }

        private string GetTrackMarkersFilePath()
        {
            return Path.Combine(GetTrackMarkersFolderPath(), "TrackMarkers.json");
        }

        private string GetLegacyTrackMarkersFilePath()
        {
            return Path.Combine(GetTrackMarkersFolderPath(), "LalaPlugin.TrackMarkers.json");
        }

        private bool TryLoadEmbeddedTrackMarkerSeed(out Dictionary<string, TrackMarkerRecord> seededStore)
        {
            seededStore = new Dictionary<string, TrackMarkerRecord>(StringComparer.OrdinalIgnoreCase);

            try
            {
                AddEmbeddedTrackMarkerSeed(seededStore, "daytona 2011 road-Road Course", 0.9584953784942627, 0.09854353964328766, "2026-01-14T00:04:41.3335024Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "watkinsglen 2021 fullcourse-Boot", 0.9533379673957825, 0.040650948882102966, "2026-01-15T23:07:47.4212531Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "algarve gp-Grand Prix", 0.9851894974708557, 0.08810660988092422, "2026-01-20T19:52:37.8166586Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "roadatlanta full-Full Course", 0.9852728247642517, 0.08843562006950378, "2026-01-21T00:48:42.6644141Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "mugello gp-Grand Prix", 0.9445547461509705, 0.019067654386162758, "2026-01-21T01:32:25.8272175Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "miami gp-Grand Prix", 0.9884277582168579, 0.04780568927526474, "2026-01-22T23:04:00.7833623Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "monza full", 0.9825137257575989, 0.05763554945588112, "2026-02-02T21:07:23.8858139Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "monza combinedchicanes", 0.9900556802749634, 0.03306782245635986, "2026-02-02T23:31:27.7140271Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "virginia 2022 full-Full Course", 0.9302977919578552, 0.965314, "2026-02-10T20:02:44.9859779Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "spielberg gp-Grand Prix", 0.9823088049888611, 0.06598767638206482, "2026-02-13T21:04:01.5303566Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "imola gp", 0.932594358921051, 0.04608271270990372, "2026-02-10T10:17:17.4874821Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "sebring international-International", 0.9727578163146973, 0.048124514520168304, "2026-02-10T12:59:39.2462415Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "nurburgring gp", 0.9878191351890564, 0.062147799879312515, "2026-02-24T20:37:51.7901529Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "misano gp-Grand Prix", 0.9494248628616333, 0.07366493344306946, "2026-03-03T19:36:36.386349Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "hockenheim gp-Grand Prix", 0.98753821849823, 0.05686870589852333, "2026-03-17T23:46:11.5231502Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "okayama full", 0.9196758270263672, 0.003685770323500037, "2026-03-22T00:00:00Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "silverstone 2019 gp", 0.942277193069458, 0.06540275365114212, "2026-03-22T00:00:00Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "donington gp", 0.978685736656189, 0.04303457960486412, "2026-03-22T00:00:00Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "tsukuba 2kfull", 0.9532710313796997, 0.061123888939619064, "2026-03-22T00:00:00Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "fuji gp", 0.9919514060020447, 0.10028695315122604, "2026-03-22T00:00:00Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "spa 2024 up", 0.9877252578735352, 0.04072536528110504, "2026-03-22T00:00:00Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "zandvoort 2023 gp", 0.9934133887290955, 0.049291037023067474, "2026-03-22T00:00:00Z", true);
                AddEmbeddedTrackMarkerSeed(seededStore, "lemans full", 0.9897839426994324, 0.027248606085777283, "2026-03-22T00:00:00Z", true);

                SimHub.Logging.Current.Info($"[LalaPlugin:TrackMarkers] embedded seed load ok ({seededStore.Count} track(s))");
                return seededStore.Count > 0;
            }
            catch (Exception ex)
            {
                SimHub.Logging.Current.Warn($"[LalaPlugin:TrackMarkers] embedded seed load fail err='{ex.Message}'");
                seededStore.Clear();
                return false;
            }
        }

        private void AddEmbeddedTrackMarkerSeed(
            Dictionary<string, TrackMarkerRecord> seededStore,
            string key,
            double entryPctRaw,
            double exitPctRaw,
            string lastUpdatedUtc,
            bool locked)
        {
            string normalizedKey = NormalizeTrackKey(key);
            if (string.IsNullOrWhiteSpace(normalizedKey))
                return;

            double entryPct = NormalizeTrackPercent(entryPctRaw);
            double exitPct = NormalizeTrackPercent(exitPctRaw);
            if (!IsValidPct(entryPct) || !IsValidPct(exitPct))
                return;

            // Parse lastUpdatedUtc into a DateTime; fall back to UtcNow if invalid or missing
            DateTime parsedLastUpdated;
            if (string.IsNullOrWhiteSpace(lastUpdatedUtc) ||
                !DateTime.TryParse(lastUpdatedUtc, null, System.Globalization.DateTimeStyles.RoundtripKind, out parsedLastUpdated))
            {
                parsedLastUpdated = DateTime.UtcNow;
            }

            seededStore[normalizedKey] = new TrackMarkerRecord
            {
                PitEntryTrkPct = entryPct,
                PitExitTrkPct = exitPct,
                LastUpdatedUtc = parsedLastUpdated,
                Locked = locked
            };
        }

        // Only a successful load can establish write authority. Null generation means create-only.
        private byte[] _markerGeneration;
        private byte[] _markerLegacy;
        private bool _markerWritable;
        private bool _markerWarned;

        private static byte[] ReadTrackMarkersBytes(string path)
        {
            try { return File.ReadAllBytes(path); }
            catch (FileNotFoundException)
            {
                // Missing leaf only. Ambiguous absence and interrupted writes require inspection.
                if (Directory.EnumerateFileSystemEntries(Path.GetDirectoryName(path), Path.GetFileName(path) + ".*").Any())
                    throw new InvalidDataException();
                return null;
            }
        }

        private static void CheckTrackMarkersMembers(JToken token)
        {
            if (token is JObject obj)
            {
                var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var property in obj.Properties())
                    if (!names.Add(property.Name)) throw new InvalidDataException();
            }
            foreach (var child in token.Children()) CheckTrackMarkersMembers(child);
        }

        private static JToken ParseTrackMarkersJson(byte[] bytes)
        {
            using (var stream = new StreamReader(new MemoryStream(bytes), new System.Text.UTF8Encoding(false, true)))
            using (var reader = new JsonTextReader(stream) { DateParseHandling = DateParseHandling.None })
            {
                var root = JToken.Load(reader, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
                if (reader.Read()) throw new InvalidDataException();
                CheckTrackMarkersMembers(root);
                return root;
            }
        }

        private void ProtectTrackMarkers(Exception error)
        {
            _markerWritable = false;
            if (!_markerWarned)
                SimHub.Logging.Current.Warn($"[LalaPlugin:TrackMarkers] TrackMarkers.json protected ({error.GetType().Name}). Changes unsaved. Preserve copies, repair and Reload.");
            _markerWarned = true;
        }

        private void CommitTrackMarkers(string path, string legacy, string json)
        {
            if (!_markerWritable) return;
            var bytes = System.Text.Encoding.UTF8.GetBytes(json);
            if (_markerGeneration != null && bytes.SequenceEqual(_markerGeneration) && bytes.SequenceEqual(File.ReadAllBytes(path)))
                return;
            var stage = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            var backup = stage + ".bak";
            using (var file = new FileStream(stage, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                file.Write(bytes, 0, bytes.Length);
                file.Flush(true);
            }
            var staged = File.ReadAllBytes(stage);
            if (!bytes.SequenceEqual(staged)) throw new IOException();
            DecodeMarkers(staged);

            if (_markerGeneration == null)
            {
                var source = ReadTrackMarkersBytes(legacy);
                if (source == null ? _markerLegacy != null : _markerLegacy == null || !source.SequenceEqual(_markerLegacy))
                    throw new InvalidDataException();
                File.Move(stage, path);
            }
            else
            {
                // Deny in-place writers. A racing rename is detectable in the displaced copy.
                using (var current = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
                {
                    if (!_markerGeneration.SequenceEqual(File.ReadAllBytes(path))) throw new InvalidDataException();
                    File.Replace(stage, path, backup);
                }
                if (!_markerGeneration.SequenceEqual(File.ReadAllBytes(backup))) throw new InvalidDataException();
            }
            if (!bytes.SequenceEqual(File.ReadAllBytes(path))) throw new InvalidDataException();
            if (_markerGeneration != null)
            {
                // Rotate the reserved backup only after verifying both generations.
                var previous = path + ".previous.bak";
                if (File.Exists(previous)) File.Replace(backup, previous, null);
                else File.Move(backup, previous);
            }
            _markerGeneration = bytes;
            _markerLegacy = null;
        }

        private readonly object _markerGate = new object();

        private static Dictionary<string, TrackMarkerRecord> DecodeMarkers(byte[] bytes)
        {
            var root = ParseTrackMarkersJson(bytes) as JObject ?? throw new InvalidDataException();
            var serializer = JsonSerializer.Create(new JsonSerializerSettings { MissingMemberHandling = MissingMemberHandling.Error });
            var records = new Dictionary<string, TrackMarkerRecord>(StringComparer.OrdinalIgnoreCase);
            foreach (var pair in root.Properties())
            {
                if (string.IsNullOrWhiteSpace(pair.Name) || !(pair.Value is JObject row))
                    throw new InvalidDataException();
                var record = row.ToObject<TrackMarkerRecord>(serializer);
                if (record == null || record.PitEntryTrkPct < 0 || record.PitEntryTrkPct > 1 ||
                    record.PitExitTrkPct < 0 || record.PitExitTrkPct > 1)
                    throw new InvalidDataException();
                records.Add(pair.Name, record);
            }
            return records;
        }

        private void EnsureTrackMarkerStoreLoaded()
        {
            if (!_trackMarkersLoaded) ReloadTrackMarkerStore();
        }

        public void ReloadTrackMarkerStore()
        {
            lock (_markerGate)
            {
                _markerWritable = false;
                try
                {
                    var path = GetTrackMarkersFilePath();
                    var legacyPath = GetLegacyTrackMarkersFilePath();
                    var primary = ReadTrackMarkersBytes(path);
                    if (primary == null && _trackMarkersLoaded) throw new InvalidDataException();
                    var legacy = primary == null ? ReadTrackMarkersBytes(legacyPath) : null;
                    var bytes = primary ?? legacy;
                    Dictionary<string, TrackMarkerRecord> candidate;
                    if (bytes != null) candidate = DecodeMarkers(bytes);
                    else if (!TryLoadEmbeddedTrackMarkerSeed(out candidate)) throw new InvalidDataException();

                    _markerGeneration = primary;
                    _markerLegacy = legacy;
                    _markerWritable = true;
                    if (primary == null)
                        CommitTrackMarkers(path, legacyPath, JsonConvert.SerializeObject(candidate, Formatting.Indented));
                    _trackMarkerStore = candidate;
                    _trackMarkerSessionState.Clear();
                    _trackMarkerTriggers.Clear();
                    if (_markerWarned) SimHub.Logging.Current.Info("[LalaPlugin:TrackMarkers] TrackMarkers.json recovered.");
                    _markerWarned = false;
                }
                catch (Exception ex) { ProtectTrackMarkers(ex); }
                finally { _trackMarkersLoaded = true; }
            }
        }

        private bool SaveTrackMarkers()
        {
            if (!_markerWritable) return false;
            try
            {
                CommitTrackMarkers(GetTrackMarkersFilePath(), GetLegacyTrackMarkersFilePath(),
                    JsonConvert.SerializeObject(_trackMarkerStore, Formatting.Indented));
                return true;
            }
            catch (Exception ex)
            {
                ProtectTrackMarkers(ex);
                // Revert the uncommitted edge or lock without reading a possibly changed file.
                _trackMarkerStore = DecodeMarkers(_markerGeneration);
                return false;
            }
        }

        private class TrackMarkerRecord
        {
            public double PitEntryTrkPct { get; set; } = double.NaN;
            public double PitExitTrkPct { get; set; } = double.NaN;
            public DateTime LastUpdatedUtc { get; set; } = DateTime.MinValue;
            public bool Locked { get; set; } = true;
        }

        private class TrackMarkerSessionState
        {
            public double SessionStartTrackLengthM { get; set; } = double.NaN;
            public double SessionTrackLengthM { get; set; } = double.NaN;
            public bool TrackLengthChanged { get; set; }
            public bool NeedsEntryRefresh { get; set; }
            public bool NeedsExitRefresh { get; set; }
            public bool FirstCaptureTriggered { get; set; }
            public bool LinesRefreshedTriggered { get; set; }
            public bool LockedMismatchTriggered { get; set; }
        }

        public enum TrackMarkerTriggerType
        {
            FirstCapture,
            TrackLengthChanged,
            LinesRefreshed,
            LockedMismatch
        }

        public struct TrackMarkerTriggerEvent
        {
            public string TrackKey { get; set; }
            public TrackMarkerTriggerType Trigger { get; set; }
            public double EntryPct { get; set; }
            public double ExitPct { get; set; }
            public bool Locked { get; set; }
            public double StartTrackLengthM { get; set; }
            public double CurrentTrackLengthM { get; set; }
            public double TrackLengthDeltaM { get; set; }
            public double CandidateEntryPct { get; set; }
            public double CandidateExitPct { get; set; }
            public double TolerancePct { get; set; }
        }

        // Call this when a new session starts, car changes, or the sim connects.
        // === PIT PHASE UPDATE ===
        private bool _prevInPitLane;
        private bool _prevInPitStall;
        private bool _afterBoxThisLane;
        private bool _pitPhaseSeeded;

        public void ResetPitPhaseState()
        {
            _prevInPitLane = false;
            _prevInPitStall = false;
            _afterBoxThisLane = false;
            _pitPhaseSeeded = false;
            CurrentPitPhase = PitPhase.None;
            if (_pitExitTimer != null) _pitExitTimer.Reset();
        }

        // Called once on the first tick of a session, or when car is already in the lane on startup
        private void SeedPitPhaseIfNeeded(GameData data, PluginManager pluginManager)
        {
            if (_pitPhaseSeeded) return;

            var isInPitLane = data.NewData.IsInPitLane != 0;
            var isInPitStall = Convert.ToBoolean(
                pluginManager.GetPropertyValue("DataCorePlugin.GameRawData.Telemetry.PlayerCarInPitStall") ?? false);

            _prevInPitLane = isInPitLane;
            _prevInPitStall = isInPitStall;

            if (isInPitLane)
            {
                if (isInPitStall)
                {
                    _afterBoxThisLane = true; // already in the box
                }
                else
                {
                    double carPct = PlayerTrackPercentNormalized;
                    double boxPct = PlayerPitBoxTrackPct;

                    if (!double.IsNaN(boxPct) && !double.IsNaN(carPct))
                    {
                        double delta = (boxPct - carPct + 1.0) % 1.0;
                        _afterBoxThisLane = (delta >= 0.5); // box is behind → already passed it
                    }
                    else
                    {
                        _afterBoxThisLane = false;
                    }
                }
            }
            else
            {
                _afterBoxThisLane = false;
            }

            _pitPhaseSeeded = true;
        }

        private void UpdatePitPhase(GameData data, PluginManager pluginManager, bool isInPitLane, bool isInPitStall)
        {
            // Ensure the state is initialized
            SeedPitPhaseIfNeeded(data, pluginManager);

            // Reset "after box" latch on lane entry/exit
            if (!_prevInPitLane && isInPitLane) _afterBoxThisLane = false; // entered lane
            if (_prevInPitLane && !isInPitLane) _afterBoxThisLane = false; // exited lane

            var pitLimiterOn = data.NewData.PitLimiterOn != 0;
            var trackLocation = Convert.ToInt32(pluginManager.GetPropertyValue("DataCorePlugin.GameRawData.Telemetry.PlayerTrackSurface") ?? 0);
            var stintLength = data.NewData.StintOdo;

            // Entering pits (only if previously off-lane)
            if (!_prevInPitLane && !isInPitLane && (pitLimiterOn || trackLocation == 2) && stintLength > 100)
            {
                CurrentPitPhase = PitPhase.EnteringPits;
                _prevInPitLane = isInPitLane;
                _prevInPitStall = isInPitStall;
                return;
            }

            // Exit linger describes the previous visit only while outside. Never mask
            // the next approach, missed box, first stall sample or departure.
            if (!isInPitLane && _pitExitTimer.IsRunning)
            {
                CurrentPitPhase = PitPhase.ExitingPits;
                _prevInPitLane = isInPitLane;
                _prevInPitStall = isInPitStall;
                return;
            }

            // Stall phases (take precedence)
            if (isInPitStall)
            {
                _afterBoxThisLane = true;
                var pitSvStatus = Convert.ToInt32(pluginManager.GetPropertyValue("DataCorePlugin.GameRawData.Telemetry.PlayerCarPitSvStatus") ?? -1);
                switch (pitSvStatus)
                {
                    case 100: CurrentPitPhase = PitPhase.MissedBoxRight; break;
                    case 101: CurrentPitPhase = PitPhase.MissedBoxLeft; break;
                    case 102: CurrentPitPhase = PitPhase.MissedBoxShort; break;
                    case 103: CurrentPitPhase = PitPhase.MissedBoxLong; break;
                    default: CurrentPitPhase = PitPhase.InBox; break;
                }
            }
            else if (isInPitLane)
            {
                // Left stall this tick → definitely after box
                if (_prevInPitStall && !isInPitStall)
                    _afterBoxThisLane = true;

                if (_afterBoxThisLane)
                {
                    CurrentPitPhase = PitPhase.LeavingBox;
                }
                else
                {
                    double carPct = PlayerTrackPercentNormalized;
                    double boxPct = PlayerPitBoxTrackPct;

                    if (!double.IsNaN(boxPct) && !double.IsNaN(carPct))
                    {
                        double delta = (boxPct - carPct + 1.0) % 1.0;
                        CurrentPitPhase = (delta < 0.5)
                            ? PitPhase.ApproachingBox
                            : PitPhase.LeavingBox;
                    }
                    else
                    {
                        CurrentPitPhase = PitPhase.ApproachingBox;
                    }
                }
            }
            else
            {
                CurrentPitPhase = PitPhase.None;
            }

            _prevInPitLane = isInPitLane;
            _prevInPitStall = isInPitStall;
        }

    }
}
