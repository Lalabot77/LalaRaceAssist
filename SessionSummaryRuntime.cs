using System;

namespace LaunchPlugin
{
    internal static class SessionSummaryRuntime
    {
        private static readonly object Sync = new object();
        private static readonly SessionSummaryLogger Logger = new SessionSummaryLogger(new SessionFileManager());

        private static bool _greenSeen;
        private static bool _summaryEmitted;
        private static string _activeSessionKey = string.Empty;
        private static string _activeTraceFile = string.Empty;
        private static int _lastLapWritten;
        private static SessionSummaryModel _summary = new SessionSummaryModel();
        private static double? _raceStartSessionTimeSec;
        private static double? _raceCheckeredSessionTimeSec;
        private static double? _fuelAtGreenLiters;
        private static double _fuelAddedTotalLiters;
        private static int _validPaceLapCountTotal;
        private static double _validPaceLapTimeSumSec;
        private static int _validFuelLapCountTotal;
        private static double _validFuelUsedSumLiters;
        private static int? _maxPitStopIndexSeen;

        private static string _frameKey, _car, _track;
        private static int _state, _laps, _leaderSlot = -1, _leaderLaps;
        private static double _time;
        private static bool _replay, _runningSeen, _greenEdge;
        private static int? _winningLaps, _plannedLaps;
        private static bool _timed;
        private static double _length;

        private static bool Measured(double value) => value >= 0 && !double.IsInfinity(value);

        // The Pit System supplies the visit edges and confirmed InBox samples.
        // An order, penalty dwell or learning candidate is not evidence of work.
        internal struct PitBoxSample
        {
            internal double Fuel, Mandatory, Optional;
            internal int FastRepairs, Compound, Tyres, TearOff, Status;
        }

        private static bool _visitOpen, _workConfirmed;
        private static PitBoxSample? _boxStart;
        private static bool _tyresInProgress, _tearOffInProgress;

        private static void ClearPitVisit()
        {
            _visitOpen = _workConfirmed = _tyresInProgress = _tearOffInProgress = false;
            _boxStart = null;
        }

        internal static void DiscardPitVisit()
        {
            lock (Sync) ClearPitVisit();
        }

        private static bool RepairProgress(double before, double now)
        {
            // A vanished stream or cancellation can look like a jump to zero.
            return Measured(before) && now > 0 && before - now > 0.001;
        }

        internal static bool CompletedService(string key, bool wasInLane, bool inLane,
            PitBoxSample? box, double fuelRise)
        {
            lock (Sync)
            {
                if (!_greenSeen || _summaryEmitted || key != _activeSessionKey)
                {
                    ClearPitVisit();
                    return false;
                }
                if (!wasInLane && inLane)
                {
                    ClearPitVisit();
                    _visitOpen = true;
                }
                if (!_visitOpen) return false;
                if (!inLane)
                {
                    bool completed = wasInLane && _workConfirmed;
                    ClearPitVisit();
                    return completed;
                }
                if (!box.HasValue)
                {
                    _boxStart = null;
                    _tyresInProgress = _tearOffInProgress = false;
                    return false;
                }
                if (_workConfirmed) return false;

                var current = box.Value;
                if (!_boxStart.HasValue) _boxStart = current;
                var start = _boxStart.Value;
                // Native pit service in progress (1) then complete (2) must be
                // corroborated by actual work. Missing tyre flags never default to four.
                if (current.Status == 1)
                {
                    _tyresInProgress |= current.Tyres > 0;
                    _tearOffInProgress |= current.TearOff == 1;
                }
                else if (current.Status != 2)
                {
                    _tyresInProgress = _tearOffInProgress = false;
                }
                bool completedOrder = current.Status == 2 &&
                    ((_tyresInProgress && current.Tyres == 0) || (_tearOffInProgress && current.TearOff == 0));
                bool changedCompound = (start.Compound == 0 && current.Compound == 1) ||
                    (start.Compound == 1 && current.Compound == 0);
                _workConfirmed = completedOrder || changedCompound ||
                    (Measured(start.Fuel) && Measured(current.Fuel) && current.Fuel - start.Fuel >= fuelRise) ||
                    (start.FastRepairs >= 0 && current.FastRepairs - start.FastRepairs == 1) ||
                    RepairProgress(start.Mandatory, current.Mandatory) ||
                    RepairProgress(start.Optional, current.Optional);

                // Repair estimates can appear after box entry. As in Pit Debrief,
                // compare the observed peak with a measured remaining value.
                if (Measured(current.Mandatory) && !(start.Mandatory >= current.Mandatory))
                    start.Mandatory = current.Mandatory;
                if (Measured(current.Optional) && !(start.Optional >= current.Optional))
                    start.Optional = current.Optional;
                if (!Measured(start.Fuel)) start.Fuel = current.Fuel;
                if (start.FastRepairs < 0) start.FastRepairs = current.FastRepairs;
                if (start.Compound != 0 && start.Compound != 1) start.Compound = current.Compound;
                _boxStart = start;
                return false;
            }
        }

        internal static void Interrupt()
        {
            lock (Sync)
            {
                ClearPitVisit();
                _runningSeen = _greenEdge = false;
                _frameKey = null;
                _activeSessionKey = string.Empty;
                _greenSeen = false;
                _state = 0;
                _leaderSlot = -1;
                _winningLaps = null;
                _plannedLaps = null;
            }
        }

        // Only a witnessed pre-start followed by the first running frame can open
        // an epoch. Losing identity or rewinding abandons an incomplete comparison.
        internal static bool ObserveFrame(string key, string car, string track, bool replay,
            int state, double time, int laps, bool go, int leaderSlot, int leaderLaps)
        {
            lock (Sync)
            {
                if (IsBlankOrUnknown(key) || IsBlankOrUnknown(car) || IsBlankOrUnknown(track) ||
                    state < 1 || state > 5 || !Measured(time) || laps < 0)
                {
                    Interrupt();
                    return false;
                }
                bool grid = state <= 3 && laps == 0;
                if (key != _frameKey || car != _car || track != _track || replay != _replay ||
                    time < _time || laps < _laps || (grid && (_summaryEmitted || state <= 2) && _state >= 4))
                {
                    Interrupt();
                }

                _greenEdge = !_runningSeen && !_greenSeen && _state >= 1 && _state <= 3 && _laps == 0 &&
                    state == 4 && laps == 0 && go && time > _time;
                if (!_winningLaps.HasValue && _greenSeen && !_summaryEmitted && _state == 4 && state == 5 &&
                    leaderSlot >= 0 && leaderSlot == _leaderSlot && _leaderLaps >= 0 &&
                    leaderLaps > 0 && leaderLaps - _leaderLaps == 1 && time > _time &&
                    (_timed || leaderLaps == _length))
                {
                    _winningLaps = leaderLaps;
                }
                _frameKey = key;
                _car = car;
                _track = track;
                _replay = replay;
                _time = time;
                _laps = laps;
                _state = state;
                _leaderSlot = leaderSlot;
                _leaderLaps = leaderLaps;
                _runningSeen |= state >= 4;
                return _greenEdge;
            }
        }

        internal static bool CaptureGreen(string key, string trackName, FuelCalcs planner,
            double fuel, bool timed, double length, bool? wet)
        {
            lock (Sync)
            {
                if (!_greenEdge || key != _frameKey || _greenSeen || _state != 4 || _laps != 0 ||
                    !Measured(length) || length <= 0 || (!timed && length != Math.Truncate(length))) return false;

                var match = planner?.GetPlannerSessionMatchSnapshot();
                bool eligible = false;
                if (match != null)
                {
                    match.LiveCar = _car;
                    match.LiveTrack = _track;
                    match.HasLiveBasis = match.HasLiveRaceLength = true;
                    match.LiveBasisIsTimeLimited = timed;
                    match.LiveRaceLengthValue = length;
                    eligible = PlannerLiveSessionMatchHelper.Evaluate(match).IsMatch &&
                        Math.Abs(match.PlannerRaceLengthValue - length) <= (timed ? 0.01 : 0.001) &&
                        (planner.IsPlanningModeLive || (planner.IsPlanningModeManual && !planner.IsLiveDetectRace)) &&
                        wet.HasValue && planner.IsWet == wet.Value &&
                        planner.StandardScenario?.Laps > 0 && planner.LastLapsLappedExpected.HasValue;
                }

                _timed = timed;
                _length = length;
                FuelCalcs plan = eligible ? planner : null;
                OnRaceSessionStart(key, "Race", _car, _track, trackName, plan?.SelectedPreset?.Name,
                    plan, _replay, fuel, _time);
                _plannedLaps = plan?.StandardScenario?.Laps;
                return true;
            }
        }

        // Low-level snapshot seam retained for the isolated Strategy fixture.
        public static void OnRaceSessionStart(
            string sessionKey,
            string sessionType,
            string carIdentifier,
            string trackKey,
            string trackName,
            string presetName,
            FuelCalcs planner,
            bool isReplay,
            double fuelAtGreen,
            double sessionTimeSec)
        {
            lock (Sync)
            {
                string key = sessionKey ?? string.Empty;

                if (IsBlankOrUnknown(key) || (_greenSeen && key == _activeSessionKey)) return;

                _activeTraceFile = string.Empty;
                _winningLaps = null;
                _activeSessionKey = sessionKey ?? string.Empty;
                _greenSeen = true;
                _summaryEmitted = false;
                _lastLapWritten = 0;
                _raceStartSessionTimeSec = double.IsNaN(sessionTimeSec) ? (double?)null : sessionTimeSec;
                _raceCheckeredSessionTimeSec = null;
                _fuelAtGreenLiters = Measured(fuelAtGreen) ? (double?)fuelAtGreen : null;
                _fuelAddedTotalLiters = 0.0;
                _validPaceLapCountTotal = 0;
                _validPaceLapTimeSumSec = 0.0;
                _validFuelLapCountTotal = 0;
                _validFuelUsedSumLiters = 0.0;
                ClearPitVisit();
                _maxPitStopIndexSeen = null;

                var snapshot = BuildPlannerSnapshot(planner, presetName, carIdentifier, trackKey, sessionType);
                string plannerTrackCondition = string.Empty;
                if (planner != null)
                {
                    plannerTrackCondition = planner.IsWet ? "Wet" : "Dry";
                }

                double? profileAvgLapTimeSec = planner?.TryGetProfileAvgLapTimeSec(trackKey, trackName, planner?.IsWet == true);
                double? profileFuelAvgPerLap = planner?.TryGetProfileFuelAvgPerLap(trackKey, trackName, planner?.IsWet == true);
                double? profileBestLapTimeSec = planner?.TryGetProfileBestLapTimeSec(trackKey, trackName);

                _summary = new SessionSummaryModel
                {
                    CarIdentifier = carIdentifier ?? string.Empty,
                    TrackKey = trackKey ?? string.Empty,
                    PresetName = presetName ?? string.Empty,
                    SessionType = sessionType ?? string.Empty,
                    PlannerSnapshot = snapshot,
                    PlannerTrackCondition = plannerTrackCondition,
                    PlannerTotalFuelNeededLiters = planner?.TotalFuelNeeded,
                    PlannerEstDriveTimeAfterTimerZeroSec = planner?.StrategyDriverExtraSecondsAfterZero,
                    PlannerEstTimePerStopSec = planner?.FirstStopTimeLoss,
                    PlannerRequiredPitStops = planner?.RequiredPitStops,
                    PlannerLapsLappedExpected = planner?.LastLapsLappedExpected,
                    ProfileAvgLapTimeSec = profileAvgLapTimeSec,
                    ProfileFuelAvgPerLapLiters = profileFuelAvgPerLap,
                    ProfileBestLapTimeSec = profileBestLapTimeSec,
                    GreenSeen = true,
                    CheckeredSeen = false,
                    IsReplay = isReplay
                };

            }
        }

        public static void OnLapCrossed(
    string sessionKey,
    int lapNumber,
    TimeSpan lapTime,
    double fuelRemaining,
    double stableFuelPerLap,
    int? fuelConfidence,
    double lapsRemainingEstimate,
    int? pitStopIndex,
    string pitStopPhase,
    double afterZeroUsedSeconds,
    string carIdentifier,
    string trackKey,
    string presetName)
        {
            lock (Sync)
            {
                string key = sessionKey ?? string.Empty;

                if (!_greenSeen || _summaryEmitted || !string.Equals(key, _activeSessionKey, StringComparison.Ordinal))
                {
                    return;
                }

                if (lapNumber <= _lastLapWritten)
                {
                    return;
                }

                if (pitStopIndex.HasValue && (!_maxPitStopIndexSeen.HasValue || pitStopIndex.Value > _maxPitStopIndexSeen.Value))
                {
                    _maxPitStopIndexSeen = pitStopIndex.Value;
                }

                if (string.IsNullOrEmpty(_activeTraceFile))
                {
                    _activeTraceFile = Logger.ReserveTraceFile(_summary.CarIdentifier, _summary.TrackKey);
                }

                _lastLapWritten = lapNumber;

                var lapRow = new SessionTraceLapRow
                {
                    LapNumber = lapNumber,
                    LapTime = lapTime,
                    FuelRemaining = fuelRemaining,
                    StableFuelPerLap = stableFuelPerLap,
                    FuelConfidence = fuelConfidence.HasValue ? fuelConfidence.Value : double.NaN,
                    LapsRemainingEstimate = lapsRemainingEstimate,
                    PitStopIndex = pitStopIndex,
                    PitStopPhase = pitStopPhase ?? string.Empty,
                    AfterZeroUsageSeconds = afterZeroUsedSeconds
                };

                // Logger has a circuit breaker: if _activeTraceFile is blank, it returns (no per-lap file spam).
                Logger.AppendLapTraceRows(new[] { lapRow }, string.Empty, _activeTraceFile);
            }
        }


        public static void OnDriverCheckered(
            string sessionKey,
            int completedLaps,
            double fuelRemaining,
            double observedAfterZeroSeconds,
            int? pitStopsDone,
            bool isReplay,
            double sessionTimeSec,
            TimeSpan? finalLapTime = null,
            bool extraKnown = true)
        {
            lock (Sync)
            {
                if (!_greenSeen || completedLaps <= 0 || completedLaps < _lastLapWritten ||
                    !Measured(sessionTimeSec) || !(sessionTimeSec > _raceStartSessionTimeSec) ||
                    isReplay != _summary.IsReplay || _summaryEmitted || !string.Equals(sessionKey ?? string.Empty, _activeSessionKey, StringComparison.Ordinal))
                {
                    return;
                }

                // Timing precedes the ordinary per-lap callback. Use this line once,
                // even when learning rejects the lap. Do not invent missing samples.
                OnLapCrossed(sessionKey, completedLaps, finalLapTime ?? TimeSpan.Zero,
                    Measured(fuelRemaining) ? fuelRemaining : double.NaN, double.NaN, null, 0, pitStopsDone, null,
                    double.NaN, _summary.CarIdentifier, _summary.TrackKey, _summary.PresetName);

                _summary.GreenSeen = _greenSeen;
                _summary.CheckeredSeen = true;
                _summary.IsReplay = isReplay;
                _summary.ActualLapsCompleted = completedLaps;
                // A completed exit can follow the last sampled lap and precede the finish callback.
                _summary.ActualPitStops = pitStopsDone.HasValue && _maxPitStopIndexSeen.HasValue
                    ? Math.Max(pitStopsDone.Value, _maxPitStopIndexSeen.Value)
                    : pitStopsDone ?? _maxPitStopIndexSeen;
                ClearPitVisit();
                _summary.ActualAfterZeroSeconds = extraKnown && Measured(observedAfterZeroSeconds) ? (double?)observedAfterZeroSeconds : null;
                _summary.ActualFuelStartLiters = _fuelAtGreenLiters;
                _summary.ActualFuelFinishLiters = Measured(fuelRemaining) ? (double?)fuelRemaining : null;
                _summary.ActualFuelAddedLiters = _fuelAddedTotalLiters;

                _raceCheckeredSessionTimeSec = double.IsNaN(sessionTimeSec) ? (double?)null : sessionTimeSec;
                if (_raceStartSessionTimeSec.HasValue && _raceCheckeredSessionTimeSec.HasValue)
                {
                    double totalTime = _raceCheckeredSessionTimeSec.Value - _raceStartSessionTimeSec.Value;
                    _summary.ActualTotalTimeSec = totalTime >= 0.0 ? (double?)totalTime : null;
                }

                if (_summary.ActualFuelStartLiters.HasValue && _summary.ActualFuelFinishLiters.HasValue)
                {
                    _summary.ActualFuelUsed = _summary.ActualFuelStartLiters.Value +
                                              (_summary.ActualFuelAddedLiters ?? 0.0) -
                                              _summary.ActualFuelFinishLiters.Value;
                }
                else
                {
                    _summary.ActualFuelUsed = null;
                }

                if (_summary.ActualFuelUsed < 0) _summary.ActualFuelUsed = null;

                if (_summary.ActualLapsCompleted.HasValue && _summary.ActualLapsCompleted.Value > 0)
                {
                    if (_summary.ActualFuelUsed.HasValue)
                    {
                        _summary.ActualAvgFuelPerLapAllLaps =
                            _summary.ActualFuelUsed.Value / _summary.ActualLapsCompleted.Value;
                    }

                    if (_summary.ActualTotalTimeSec.HasValue)
                    {
                        _summary.ActualAvgLapTimeSecAllLaps =
                            _summary.ActualTotalTimeSec.Value / _summary.ActualLapsCompleted.Value;
                    }
                }

                if (_validPaceLapCountTotal > 0)
                {
                    _summary.ActualAvgLapTimeSecValidLaps = _validPaceLapTimeSumSec / _validPaceLapCountTotal;
                }

                if (_validFuelLapCountTotal > 0)
                {
                    _summary.ActualAvgFuelPerLapValidLaps = _validFuelUsedSumLiters / _validFuelLapCountTotal;
                }

                _summary.ActualValidPaceLapCount = _validPaceLapCountTotal;
                _summary.ActualValidFuelLapCount = _validFuelLapCountTotal;
                _summary.ActualLapsLapped = _winningLaps >= completedLaps ? _winningLaps - completedLaps : null;
                SimHub.Logging.Current.Info($"[LalaPlugin:SessionSummary] finish timed={_timed} length={_length} planned={_plannedLaps} actual={completedLaps} winner={_winningLaps}");

                Logger.AppendSummaryRow(_summary, string.Empty);
                _summaryEmitted = true;
            }
        }

        public static void OnFuelAdded(string sessionKey, double fuelAdded)
        {
            lock (Sync)
            {
                if (!_greenSeen || _summaryEmitted || !Measured(fuelAdded) || fuelAdded == 0 ||
                    !string.Equals(sessionKey ?? string.Empty, _activeSessionKey, StringComparison.Ordinal))
                {
                    return;
                }

                _fuelAddedTotalLiters += fuelAdded;
            }
        }

        public static void OnValidPaceLap(string sessionKey, double lapTimeSeconds)
        {
            lock (Sync)
            {
                if (!_greenSeen || _summaryEmitted || !Measured(lapTimeSeconds) || lapTimeSeconds == 0 ||
                    !string.Equals(sessionKey ?? string.Empty, _activeSessionKey, StringComparison.Ordinal))
                {
                    return;
                }

                _validPaceLapCountTotal++;
                _validPaceLapTimeSumSec += lapTimeSeconds;
            }
        }

        public static void OnValidFuelLap(string sessionKey, double fuelUsedLiters)
        {
            lock (Sync)
            {
                if (!_greenSeen || _summaryEmitted || !Measured(fuelUsedLiters) || fuelUsedLiters == 0 ||
                    !string.Equals(sessionKey ?? string.Empty, _activeSessionKey, StringComparison.Ordinal))
                {
                    return;
                }

                _validFuelLapCountTotal++;
                _validFuelUsedSumLiters += fuelUsedLiters;
            }
        }

        private static SessionPlannerSnapshot BuildPlannerSnapshot(
            FuelCalcs planner,
            string presetName,
            string carIdentifier,
            string trackKey,
            string sessionType)
        {
            if (planner == null)
            {
                return new SessionPlannerSnapshot
                {
                    PresetName = presetName ?? string.Empty,
                    CarIdentifier = carIdentifier ?? string.Empty,
                    TrackKey = trackKey ?? string.Empty,
                    SessionType = sessionType ?? string.Empty
                };
            }

            return new SessionPlannerSnapshot
            {
                PresetName = presetName ?? string.Empty,
                CarIdentifier = carIdentifier ?? string.Empty,
                TrackKey = trackKey ?? string.Empty,
                SessionType = sessionType ?? string.Empty,
                PlannerFuelPerLap = planner.FuelPerLap,
                PlannerLapTime = TimeSpan.Zero,
                TotalFuelRequired = planner.TotalFuelNeeded,
                PlannedPitStops = planner.RequiredPitStops,
                PlannedAfterZeroAllowance = planner.StrategyDriverExtraSecondsAfterZero,
                CondensedStintPlanSummary = string.Empty
            };
        }

        private static string BuildSummaryTraceLine(SessionSummaryModel summary)
        {
            return $"schema=v1 session_type={summary.SessionType ?? string.Empty} car={summary.CarIdentifier ?? string.Empty} track={summary.TrackKey ?? string.Empty} laps={summary.ActualLapsCompleted?.ToString() ?? string.Empty} pit_stops={summary.ActualPitStops?.ToString() ?? string.Empty} after0_s={summary.ActualAfterZeroSeconds?.ToString("F1") ?? string.Empty} fuel_used_l=n/a";
        }
        private static bool IsBlankOrUnknown(string value)
        {
            return string.IsNullOrWhiteSpace(value) ||
                   string.Equals(value, "Unknown", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(value, "n/a", StringComparison.OrdinalIgnoreCase);
        }

    }
}
