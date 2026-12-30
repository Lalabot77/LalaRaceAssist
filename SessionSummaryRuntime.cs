using System;

namespace LaunchPlugin
{
    internal static class SessionSummaryRuntime
    {
        private static readonly object Sync = new object();
        private static readonly SessionSummaryLogger Logger = new SessionSummaryLogger(new SessionFileManager());

        private static bool _greenSeen;
        // The finish is consumed even if its one append attempt fails.
        private static bool _finishConsumed, _summaryPending;
        private static bool _traceIncomplete;
        private static long? _traceLength;
        private static string _activeSessionKey = string.Empty;
        private static string _activeTraceFile = string.Empty;
        private static int _lastLapObserved;
        private static SessionSummaryModel _summary = new SessionSummaryModel();
        private static double? _raceStartSessionTimeSec;
        private static double? _raceCheckeredSessionTimeSec;
        private static double? _fuelAtGreenLiters;
        private static double? _fuelAddedTotalLiters;
        private static int _validPaceLapCountTotal;
        private static double _validPaceLapTimeSumSec;
        private static int _validFuelLapCountTotal;
        private static double _validFuelUsedSumLiters;
        private static int? _maxPitStopIndexSeen;

        private static string _frameKey, _car, _track;
        private static int _state, _laps, _leaderSlot = -1, _leaderLaps;
        private static double _time;
        private static SessionTraceLapRow _terminal;
        private static double _scoreWindow;
        private static int _scoreEpoch;
        private static bool _awaitingWinner;
        private static bool _replay, _runningSeen, _greenEdge, _awaitingGo;
        private static int? _winningLaps, _plannedLaps;
        // null means the witnessed race has no supported comparison basis.
        private static bool? _timed;
        private static double? _length;

        private static bool Measured(double value) => value >= 0 && !double.IsInfinity(value);

        // A visit requires witnessed entry and InBox in the same uninterrupted epoch.
        // Disarm on departure so phase chatter and the lane exit cannot count it twice.
        private static bool _visitOpen, _boxSeen;

        private static void ClearPitVisit()
        {
            _visitOpen = _boxSeen = false;
        }

        internal static void DiscardPitVisit()
        {
            lock (Sync) ClearPitVisit();
        }

        internal static bool CompletedBoxVisit(string key, bool wasInLane, bool inLane,
            bool inBox, bool leftBox)
        {
            lock (Sync)
            {
                if (!_greenSeen || _finishConsumed || key != _activeSessionKey || (inBox && leftBox))
                {
                    ClearPitVisit();
                    return false;
                }
                if (!wasInLane && inLane)
                {
                    // A first in-lane sample already in the stall can be a spawn.
                    _visitOpen = !inBox;
                    _boxSeen = false;
                }
                if (!_visitOpen) return false;
                if (inLane && inBox) _boxSeen = true;

                // Track position alone can select LeavingBox even on a drive-through.
                if (inLane && !(_boxSeen && leftBox)) return false;

                bool completed = wasInLane && _boxSeen;
                ClearPitVisit();
                return completed;
            }
        }

        internal static void Interrupt()
        {
            lock (Sync)
            {
                FlushTerminal();
                ClearPitVisit();
                _runningSeen = _greenEdge = _awaitingGo = false;
                _frameKey = null;
                _activeSessionKey = string.Empty;
                _greenSeen = false;
                _state = 0;
                _awaitingWinner = false;
                _leaderSlot = -1;
                _winningLaps = null;
                _plannedLaps = null;
            }
        }

        // Require a witnessed pre-start. Identity loss and rewind cancel pending green proof.
        internal static bool ObserveFrame(string key, string car, string track, bool replay,
            int state, double time, int laps, bool go, int leaderSlot, int leaderLaps, bool checkered = false)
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
                    time < _time || laps < _laps || (grid && ((_greenSeen && _finishConsumed) || state <= 2) && _state >= 4))
                {
                    Interrupt();
                }

                // Allow one adjacent 60 Hz sample of flag lag. Never backdate fuel.
                bool first = !_runningSeen && !_greenSeen && _state >= 1 && _state <= 3 && _laps == 0;
                bool start = state == 4 && laps == 0 && !checkered;
                bool adjacent = _awaitingGo && time - _time <= 1.0 / 60.0 + 1e-6;
                _greenEdge = start && go && time > _time && (first || adjacent);
                _awaitingGo = start && !go && ((first && time > _time) || (_awaitingGo && time == _time));
                // Scoring can lag the flag. Only a continuous, unique leader can
                // confirm the declared lap target. Timed races need the edge itself.
                bool sameLeader = leaderSlot >= 0 && leaderSlot == _leaderSlot && _leaderLaps >= 0;
                bool edge = _state == 4 && state == 5;
                if (_greenSeen && !_finishConsumed && !_winningLaps.HasValue && sameLeader &&
                    (edge || (_awaitingWinner && state == 5)) && time >= _time)
                {
                    _awaitingWinner = _timed == false && leaderLaps == _leaderLaps && leaderLaps + 1 == _length;
                    if (time > _time && leaderLaps > 0 && leaderLaps == _leaderLaps + 1 &&
                        ((_timed == true && edge) || (_timed == false && leaderLaps == _length)))
                        _winningLaps = leaderLaps;
                }
                else _awaitingWinner = false;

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
                if (!_greenEdge || key != _frameKey || _greenSeen || _state != 4 || _laps != 0) return false;

                bool supported = Measured(length) && length > 0 && (timed || length == Math.Truncate(length));
                _timed = supported ? timed : (bool?)null;
                _length = supported ? length : (double?)null;
                var match = supported ? planner?.GetPlannerSessionMatchSnapshot() : null;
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

                FlushTerminal();
                _activeTraceFile = string.Empty;
                _traceIncomplete = false;
                _traceLength = null;
                _winningLaps = null;
                _activeSessionKey = sessionKey ?? string.Empty;
                _greenSeen = true;
                _finishConsumed = false;
                _lastLapObserved = 0;
                _raceStartSessionTimeSec = Measured(sessionTimeSec) ? (double?)sessionTimeSec : null;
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

                if (!_greenSeen || _finishConsumed || !string.Equals(key, _activeSessionKey, StringComparison.Ordinal))
                {
                    return;
                }

                if (lapNumber <= _lastLapObserved)
                {
                    return;
                }

                if (pitStopIndex.HasValue && (!_maxPitStopIndexSeen.HasValue || pitStopIndex.Value > _maxPitStopIndexSeen.Value))
                {
                    _maxPitStopIndexSeen = pitStopIndex.Value;
                }

                // Counting and stop evidence are independent of trace availability.
                _lastLapObserved = lapNumber;
                if (_traceIncomplete) return;

                var lapRow = new SessionTraceLapRow
                {
                    LapNumber = lapNumber,
                    LapTime = lapTime,
                    FuelRemaining = Measured(fuelRemaining) ? fuelRemaining : double.NaN,
                    StableFuelPerLap = stableFuelPerLap,
                    FuelConfidence = fuelConfidence.HasValue ? fuelConfidence.Value : double.NaN,
                    LapsRemainingEstimate = lapsRemainingEstimate,
                    PitStopIndex = pitStopIndex,
                    PitStopPhase = pitStopPhase ?? string.Empty,
                    AfterZeroUsageSeconds = afterZeroUsedSeconds
                };

                _traceIncomplete = !Logger.TryAppendRaceLap(_summary.CarIdentifier, _summary.TrackKey,
                    lapRow, ref _activeTraceFile, ref _traceLength);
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
            bool fuelVisitOpen = false,
            bool extraKnown = true,
            TimeSpan? finalLapTime = null,
            double scoreWindow = 0,
            int scoreEpoch = 0)
        {
            lock (Sync)
            {
                if (!_greenSeen || completedLaps <= 0 || completedLaps < _lastLapObserved ||
                    !Measured(sessionTimeSec) || !(sessionTimeSec > _raceStartSessionTimeSec) ||
                    isReplay != _summary.IsReplay || _finishConsumed || !string.Equals(sessionKey ?? string.Empty, _activeSessionKey, StringComparison.Ordinal))
                {
                    return;
                }

                // Freeze the physical line before cooldown can change the fuel,
                // visit count or averages. Only its correlated score may arrive later.
                if (completedLaps > _lastLapObserved)
                {
                    _terminal = new SessionTraceLapRow
                    {
                        LapNumber = completedLaps, LapTime = finalLapTime ?? TimeSpan.Zero,
                        FuelRemaining = Measured(fuelRemaining) ? fuelRemaining : double.NaN,
                        StableFuelPerLap = double.NaN, FuelConfidence = double.NaN,
                        LapsRemainingEstimate = 0, PitStopIndex = pitStopsDone,
                        PitStopPhase = string.Empty, AfterZeroUsageSeconds = double.NaN
                    };
                    _scoreWindow = scoreWindow;
                    _scoreEpoch = scoreEpoch;
                }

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
                _summary.ActualFuelAddedLiters = fuelVisitOpen ? null : _fuelAddedTotalLiters;

                _raceCheckeredSessionTimeSec = sessionTimeSec;
                if (_raceStartSessionTimeSec.HasValue && _raceCheckeredSessionTimeSec.HasValue)
                {
                    double totalTime = _raceCheckeredSessionTimeSec.Value - _raceStartSessionTimeSec.Value;
                    _summary.ActualTotalTimeSec = totalTime >= 0.0 ? (double?)totalTime : null;
                }

                if (_summary.ActualFuelStartLiters.HasValue && _summary.ActualFuelFinishLiters.HasValue &&
                    _summary.ActualFuelAddedLiters.HasValue)
                {
                    _summary.ActualFuelUsed = _summary.ActualFuelStartLiters.Value +
                                              _summary.ActualFuelAddedLiters.Value -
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

                _finishConsumed = _summaryPending = true;
                if (_terminal == null || _terminal.LapTime > TimeSpan.Zero || !(scoreWindow > 0))
                    FlushTerminal();
            }
        }

        // The scoring owner already verified the completed lap, including equal results.
        internal static void SettleFinish(string key, int lap, double now, double seconds, bool retired, int epoch = 0)
        {
            lock (Sync)
            {
                if (_terminal == null) return;
                double age = now - _raceCheckeredSessionTimeSec.Value;
                if (!retired && epoch == _scoreEpoch && key == _activeSessionKey &&
                    lap == _terminal.LapNumber && age >= 0 && age <= _scoreWindow)
                {
                    if (seconds > 0 && seconds < TimeSpan.MaxValue.TotalSeconds)
                        _terminal.LapTime = TimeSpan.FromSeconds(seconds);
                    else if (age < _scoreWindow) return;
                }
                FlushTerminal();
            }
        }

        private static void FlushTerminal()
        {
            if (!_summaryPending) return;
            _summaryPending = false;
            if (_terminal != null && !_traceIncomplete)
                _traceIncomplete = !Logger.TryAppendRaceLap(_summary.CarIdentifier, _summary.TrackKey,
                    _terminal, ref _activeTraceFile, ref _traceLength);
            _terminal = null;
            Logger.AppendSummaryRow(_summary, string.Empty);
        }

        public static void OnFuelAdded(string sessionKey, double? fuelAdded)
        {
            lock (Sync)
            {
                if (!_greenSeen || _finishConsumed ||
                    !string.Equals(sessionKey ?? string.Empty, _activeSessionKey, StringComparison.Ordinal))
                {
                    return;
                }

                // A missing visit makes the whole total unknown, even after later good stops.
                _fuelAddedTotalLiters += fuelAdded >= 0 && fuelAdded < double.PositiveInfinity ? fuelAdded : null;
                SimHub.Logging.Current.Info($"[LalaPlugin:SessionSummary] fuelAddedL={fuelAdded?.ToString("R") ?? "n/a"} totalL={_fuelAddedTotalLiters?.ToString("R") ?? "n/a"}");
            }
        }

        public static void OnValidPaceLap(string sessionKey, double lapTimeSeconds)
        {
            lock (Sync)
            {
                if (!_greenSeen || _finishConsumed || !Measured(lapTimeSeconds) || lapTimeSeconds == 0 ||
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
                if (!_greenSeen || _finishConsumed || !Measured(fuelUsedLiters) || fuelUsedLiters == 0 ||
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

        private static bool IsBlankOrUnknown(string value)
        {
            return string.IsNullOrWhiteSpace(value) ||
                   string.Equals(value, "Unknown", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(value, "n/a", StringComparison.OrdinalIgnoreCase);
        }

    }
}
