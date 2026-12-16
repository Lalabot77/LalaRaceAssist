using GameReaderCommon;
using SimHub.Plugins;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace LaunchPlugin
{
    public class OpponentsEngine
    {
        public enum NativeClassState
        {
            Unresolved = 0,
            SingleClass = 1,
            MultiClass = 2
        }

        private const int NeighborSlotCount = 5;
        private const double BlinkRowHoldSec = 2.0;
        private const int TrackSurfaceOnTrack = 3;
        // Temporary, bounded diagnostics for the reported GTE catalogue case. Remove after runtime diagnosis.
        private const int ClassNameDiagnosticId = 100;

        private readonly EntityCache _entityCache = new EntityCache();
        private readonly NativeRaceModel _raceModel = new NativeRaceModel();
        private readonly PitExitPredictor _pitExitPredictor;
        private readonly Dictionary<int, ClassNameCandidate> _classNameCandidates = new Dictionary<int, ClassNameCandidate>();
        private readonly object _classNameDiagnosticGate = new object();
        private readonly Dictionary<string, string> _classNameDiagnosticStates = new Dictionary<string, string>(StringComparer.Ordinal);
        private TryGetCheckpointGapSec _tryGetCheckpointGapSec;
        private IsRaceContextClassMatch _isRaceContextClassMatch;

        private bool _gateActive;
        private bool _gateOpenedLogged;
        private bool _pitExitWasRaceActive;
        private string _playerIdentityKey = string.Empty;
        private DateTime _lastNativeInvalidLogUtc = DateTime.MinValue;
        private string _lastNativeInvalidReason = string.Empty;
        private bool _playerPaceCarAnomalyLogged;
        private string _lastNativeClassMismatchKey = string.Empty;
        private IReadOnlyList<NativeCarRow> _currentNativeRoster = new List<NativeCarRow>();
        private int _currentNativePlayerCarIdx = -1;

        public OpponentOutputs Outputs { get; } = new OpponentOutputs();
        public NativeClassState CurrentNativeClassState { get; private set; } = NativeClassState.Unresolved;
        public int ExpectedNativeClassCount { get; private set; }
        public int ObservedNativeClassCount { get; private set; }
        public IReadOnlyList<NativeCarRow> CurrentNativeRoster => _currentNativeRoster;
        public int CurrentNativePlayerCarIdx => _currentNativePlayerCarIdx;
        public delegate bool TryGetCheckpointGapSec(int playerCarIdx, int targetCarIdx, out double signedGapSec);
        public delegate bool IsRaceContextClassMatch(NativeCarRow playerRow, NativeCarRow candidateRow);

        public OpponentsEngine()
        {
            _pitExitPredictor = new PitExitPredictor(Outputs.PitExit);
        }

        public void Reset()
        {
            _gateActive = false;
            _gateOpenedLogged = false;
            _pitExitWasRaceActive = false;
            _playerIdentityKey = string.Empty;
            _lastNativeInvalidLogUtc = DateTime.MinValue;
            _lastNativeInvalidReason = string.Empty;
            _playerPaceCarAnomalyLogged = false;
            _lastNativeClassMismatchKey = string.Empty;
            if (_classNameCandidates.TryGetValue(ClassNameDiagnosticId, out ClassNameCandidate classNameCandidate))
            {
                LogClassNameDiagnostic("candidate", "cleared-by-reset:" + classNameCandidate.LongName + ":" + classNameCandidate.ShortName,
                    "candidate cleared reason=Opponents.Reset previousLong=" + FormatClassNameDiagnosticValue(classNameCandidate.LongName)
                        + " previousShort=" + FormatClassNameDiagnosticValue(classNameCandidate.ShortName));
            }
            _currentNativeRoster = new List<NativeCarRow>();
            _currentNativePlayerCarIdx = -1;
            _classNameCandidates.Clear();
            CurrentNativeClassState = NativeClassState.Unresolved;
            ExpectedNativeClassCount = 0;
            ObservedNativeClassCount = 0;
            Outputs.Reset();
            _entityCache.Clear();
            _raceModel.Reset();
            _pitExitPredictor.Reset();
        }

        public void Update(GameData data, PluginManager pluginManager, bool isEligibleSession, bool isRaceSession, int completedLaps, double myPaceSec, double pitLossSec, string pitServiceModelKey, bool pitTripActive, bool onPitRoad, double trackPct, double sessionTimeSec, double sessionTimeRemainingSec, bool debugEnabled, TryGetCheckpointGapSec tryGetCheckpointGapSec = null, IsRaceContextClassMatch isRaceContextClassMatch = null)
        {
            var _ = data;
            _tryGetCheckpointGapSec = tryGetCheckpointGapSec;
            _isRaceContextClassMatch = isRaceContextClassMatch;

            if (!isEligibleSession)
            {
                LogClassNameDiagnostic("observe-gate", "ineligible", "observation not reached eligible=false snapshot=not-built");
                if (_gateActive || _entityCache.Count > 0)
                {
                    Reset();
                }
                return;
            }

            if (!_gateActive)
            {
                _gateActive = true;
                if (!_gateOpenedLogged)
                {
                    SimHub.Logging.Current.Info("[LalaPlugin:Opponents] Opponents subsystem active (eligible live session).");
                    _gateOpenedLogged = true;
                }
            }

            var snapshot = NativeSnapshot.Build(pluginManager);
            if (snapshot.PlayerRowPaceCarFlagged && !_playerPaceCarAnomalyLogged)
            {
                _playerPaceCarAnomalyLogged = true;
                string source = string.IsNullOrWhiteSpace(snapshot.PlayerPaceCarSource) ? "unknown" : snapshot.PlayerPaceCarSource;
                SimHub.Logging.Current.Warn("[LalaPlugin:Opponents] Player Drivers row is pace-car flagged (source=" + source + "); preserving player row and filtering only non-player pace-car rows.");
            }

            if (!snapshot.IsValid)
            {
                LogClassNameDiagnostic("observe-gate", "invalid:" + (snapshot.InvalidReason ?? string.Empty),
                    "observation not reached eligible=true snapshot=invalid reason=" + FormatClassNameDiagnosticValue(snapshot.InvalidReason));
                _currentNativeRoster = new List<NativeCarRow>();
                _currentNativePlayerCarIdx = -1;
                CurrentNativeClassState = NativeClassState.Unresolved;
                ExpectedNativeClassCount = 0;
                ObservedNativeClassCount = 0;
                Outputs.Reset();
                _raceModel.Reset();
                _pitExitPredictor.Reset();
                _pitExitWasRaceActive = false;
                LogNativeInvalid(snapshot.InvalidReason);
                return;
            }

            _currentNativeRoster = snapshot.Rows;
            _currentNativePlayerCarIdx = snapshot.PlayerCarIdx;
            LogClassNameDiagnostic("observe-gate", "reached", "observation reached eligible=true snapshot=valid rows=" + snapshot.Rows.Count.ToString(CultureInfo.InvariantCulture));
            ObserveNativeClassNames(snapshot.Rows);
            CurrentNativeClassState = snapshot.ClassState;
            ExpectedNativeClassCount = snapshot.ExpectedClassCount;
            ObservedNativeClassCount = snapshot.ObservedClassCount;
            LogNativeClassCountMismatch(snapshot);

            _playerIdentityKey = snapshot.PlayerIdentityKey;
            double validatedMyPace = SanitizePace(myPaceSec);
            _raceModel.Build(snapshot, validatedMyPace, _entityCache, _isRaceContextClassMatch, sessionTimeSec);
            PublishRaceOutputs(validatedMyPace);

            if (isRaceSession)
            {
                _pitExitPredictor.Update(_raceModel, _playerIdentityKey, pitLossSec, pitServiceModelKey, pitTripActive, onPitRoad, trackPct, completedLaps, sessionTimeSec, sessionTimeRemainingSec, debugEnabled);
                _pitExitWasRaceActive = true;
            }
            else if (_pitExitWasRaceActive)
            {
                _pitExitPredictor.Reset();
                _pitExitWasRaceActive = false;
            }
        }

        private void ObserveNativeClassNames(IReadOnlyList<NativeCarRow> rows)
        {
            var observations = new Dictionary<int, Tuple<string, string, int>>();
            var conflicts = new HashSet<int>();
            var class100Rows = new List<string>();
            if (rows != null)
            {
                foreach (NativeCarRow row in rows)
                {
                    if (row == null || row.CarClassID <= 0)
                        continue;

                    bool shortNameValid = NativeClassNameCatalogue.IsValidLabel(row.ClassName, out string rawShortName);
                    bool longNameValid = NativeClassNameCatalogue.IsValidLabel(row.CarClassName, out string longName);
                    if (!longNameValid && shortNameValid)
                        longName = rawShortName;
                    if (!shortNameValid && longNameValid)
                        rawShortName = longName;
                    if (!longNameValid && !shortNameValid)
                        continue;

                    string generatedShortName = NativeClassNameCatalogue.GenerateShortName(rawShortName);

                    if (row.CarClassID == ClassNameDiagnosticId)
                    {
                        class100Rows.Add("short=" + FormatClassNameDiagnosticValue(row.ClassName)
                            + " full=" + FormatClassNameDiagnosticValue(row.CarClassName)
                            + " shortValid=" + shortNameValid.ToString().ToLowerInvariant()
                            + " longValid=" + longNameValid.ToString().ToLowerInvariant()
                            + " selectedLong=" + FormatClassNameDiagnosticValue(longName)
                            + " selectedShort=" + FormatClassNameDiagnosticValue(generatedShortName));
                    }

                    if (conflicts.Contains(row.CarClassID))
                        continue;

                    if (observations.TryGetValue(row.CarClassID, out Tuple<string, string, int> current))
                    {
                        if (!string.Equals(current.Item1, longName, StringComparison.OrdinalIgnoreCase)
                            || !string.Equals(current.Item2, generatedShortName, StringComparison.OrdinalIgnoreCase))
                        {
                            observations.Remove(row.CarClassID);
                            conflicts.Add(row.CarClassID);
                        }
                        else
                        {
                            observations[row.CarClassID] = Tuple.Create(current.Item1, current.Item2, current.Item3 + 1);
                        }
                    }
                    else
                    {
                        observations[row.CarClassID] = Tuple.Create(longName, generatedShortName, 1);
                    }
                }
            }

            string rowEvidence = class100Rows.Count == 0 ? "none" : string.Join("; ", class100Rows);
            LogClassNameDiagnostic("row-evidence", rowEvidence,
                "snapshot rowsWithId=" + class100Rows.Count.ToString(CultureInfo.InvariantCulture) + " details=" + rowEvidence);

            foreach (int classId in conflicts)
            {
                _classNameCandidates.Remove(classId);
                if (classId == ClassNameDiagnosticId)
                {
                    LogClassNameDiagnostic("candidate", "cleared-by-conflict:" + rowEvidence,
                        "candidate cleared reason=conflicting-labels rows=" + rowEvidence);
                }
            }

            if (!observations.ContainsKey(ClassNameDiagnosticId) && !conflicts.Contains(ClassNameDiagnosticId))
            {
                string candidateState = _classNameCandidates.TryGetValue(ClassNameDiagnosticId, out ClassNameCandidate retained)
                    ? "retainedLong=" + FormatClassNameDiagnosticValue(retained.LongName) + " retainedShort=" + FormatClassNameDiagnosticValue(retained.ShortName) + " count=" + retained.Count.ToString(CultureInfo.InvariantCulture) + " confirmed=" + retained.Confirmed.ToString().ToLowerInvariant()
                    : "none";
                LogClassNameDiagnostic("candidate", "no-observation:" + rowEvidence + ":" + candidateState,
                    "no valid ID observation candidateState=" + candidateState);
            }

            foreach (KeyValuePair<int, Tuple<string, string, int>> observation in observations)
            {
                bool hadCandidate = _classNameCandidates.TryGetValue(observation.Key, out ClassNameCandidate candidate);
                if (!hadCandidate
                    || !string.Equals(candidate.LongName, observation.Value.Item1, StringComparison.OrdinalIgnoreCase)
                    || !string.Equals(candidate.ShortName, observation.Value.Item2, StringComparison.OrdinalIgnoreCase))
                {
                    string prior = hadCandidate
                        ? "long=" + FormatClassNameDiagnosticValue(candidate.LongName) + " short=" + FormatClassNameDiagnosticValue(candidate.ShortName) + " count=" + candidate.Count.ToString(CultureInfo.InvariantCulture)
                        : "none";
                    candidate = new ClassNameCandidate { LongName = observation.Value.Item1, ShortName = observation.Value.Item2, Count = 0 };
                    _classNameCandidates[observation.Key] = candidate;
                    if (observation.Key == ClassNameDiagnosticId)
                    {
                        LogClassNameDiagnostic("candidate", "retained:" + candidate.LongName + ":" + candidate.ShortName + ":from:" + prior,
                            "candidate retained/replaced previous=" + prior + " long=" + FormatClassNameDiagnosticValue(candidate.LongName)
                                + " short=" + FormatClassNameDiagnosticValue(candidate.ShortName));
                    }
                }

                int priorCount = candidate.Count;
                candidate.Count = Math.Min(2, candidate.Count + 1);
                string confirmationSource = observation.Value.Item3 >= 2 ? "same-snapshot-rows" : "repeated-observations";
                if (observation.Key == ClassNameDiagnosticId)
                {
                    LogClassNameDiagnostic("candidate-count", candidate.LongName + ":" + candidate.ShortName + ":" + candidate.Count.ToString(CultureInfo.InvariantCulture),
                        "candidate updated long=" + FormatClassNameDiagnosticValue(candidate.LongName)
                            + " short=" + FormatClassNameDiagnosticValue(candidate.ShortName)
                            + " observations=" + priorCount.ToString(CultureInfo.InvariantCulture) + "->" + candidate.Count.ToString(CultureInfo.InvariantCulture)
                            + " sameSnapshotRows=" + observation.Value.Item3.ToString(CultureInfo.InvariantCulture));
                }
                if (!candidate.Confirmed && (candidate.Count >= 2 || observation.Value.Item3 >= 2))
                {
                    candidate.Confirmed = true;
                    if (observation.Key == ClassNameDiagnosticId)
                    {
                        LogClassNameDiagnostic("candidate", "confirmed:" + candidate.LongName + ":" + candidate.ShortName + ":" + confirmationSource,
                            "candidate confirmed long=" + FormatClassNameDiagnosticValue(candidate.LongName)
                                + " short=" + FormatClassNameDiagnosticValue(candidate.ShortName) + " source=" + confirmationSource);
                        LogClassNameDiagnostic("learn-call", "called:" + candidate.LongName + ":" + candidate.ShortName,
                            "calling LearnConfirmed long=" + FormatClassNameDiagnosticValue(candidate.LongName)
                                + " short=" + FormatClassNameDiagnosticValue(candidate.ShortName));
                    }
                    NativeClassNameCatalogue.LearnConfirmed(observation.Key, candidate.LongName, candidate.ShortName);
                }
            }
        }

        private void LogClassNameDiagnostic(string stage, string state, string message)
        {
            lock (_classNameDiagnosticGate)
            {
                if (_classNameDiagnosticStates.TryGetValue(stage, out string prior)
                    && string.Equals(prior, state, StringComparison.Ordinal))
                {
                    return;
                }

                _classNameDiagnosticStates[stage] = state;
            }

            int sequence = NativeClassNameCatalogue.NextClassNameDiagnosticSequence();
            try
            {
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    try
                    {
                        SimHub.Logging.Current.Info("[LalaPlugin:ClassNames] seq=" + sequence.ToString(CultureInfo.InvariantCulture)
                            + " id=" + ClassNameDiagnosticId.ToString(CultureInfo.InvariantCulture)
                            + " stage=observe " + message);
                    }
                    catch
                    {
                        // Diagnostics must not affect Opponents updates.
                    }
                });
            }
            catch
            {
                // Failure to enqueue a diagnostic must not affect Opponents updates.
            }
        }

        private static string FormatClassNameDiagnosticValue(string value)
        {
            string escaped = (value ?? string.Empty)
                .Replace("\\", "\\\\")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n")
                .Replace("\t", "\\t");
            const int maxLength = 96;
            if (escaped.Length > maxLength)
                escaped = escaped.Substring(0, maxLength) + "...(truncated)";
            return "\"" + escaped + "\"";
        }

        private sealed class ClassNameCandidate
        {
            public string LongName;
            public string ShortName;
            public int Count;
            public bool Confirmed;
        }

        public bool TryGetCurrentNativeClassId(int carIdx, out int classId)
        {
            classId = 0;
            if (!TryGetCurrentNativeRow(carIdx, out NativeCarRow row) || row.CarClassID <= 0)
            {
                return false;
            }

            classId = row.CarClassID;
            return true;
        }

        public bool TryGetCurrentNativeRow(int carIdx, out NativeCarRow row)
        {
            row = null;
            if (carIdx < 0 || _currentNativeRoster == null)
            {
                return false;
            }

            row = _currentNativeRoster.FirstOrDefault(r => r != null && r.CarIdx == carIdx && r.IsCompetingParticipant);
            return row != null;
        }

        public bool AreCurrentNativeCarsInSameClass(int firstCarIdx, int secondCarIdx)
        {
            if (CurrentNativeClassState == NativeClassState.Unresolved
                || !TryGetCurrentNativeClassId(firstCarIdx, out int firstClassId)
                || !TryGetCurrentNativeClassId(secondCarIdx, out int secondClassId))
            {
                return false;
            }

            return firstClassId == secondClassId;
        }

        private void LogNativeClassCountMismatch(NativeSnapshot snapshot)
        {
            if (snapshot == null || snapshot.ClassState != NativeClassState.Unresolved
                || snapshot.ExpectedClassCount <= 0
                || snapshot.MissingClassIdRows == 0
                    && !snapshot.HasUnrepresentedDriverRows
                    && snapshot.ObservedClassCount == snapshot.ExpectedClassCount)
            {
                return;
            }

            string key = snapshot.ExpectedClassCount.ToString(CultureInfo.InvariantCulture) + ":"
                + snapshot.ObservedClassCount.ToString(CultureInfo.InvariantCulture) + ":"
                + snapshot.MissingClassIdRows.ToString(CultureInfo.InvariantCulture);
            if (string.Equals(key, _lastNativeClassMismatchKey, StringComparison.Ordinal))
            {
                return;
            }

            _lastNativeClassMismatchKey = key;
            SimHub.Logging.Current.Warn("[LalaPlugin:Opponents] Native class roster unresolved (expected="
                + snapshot.ExpectedClassCount.ToString(CultureInfo.InvariantCulture)
                + ", observed=" + snapshot.ObservedClassCount.ToString(CultureInfo.InvariantCulture)
                + ", rowsWithoutClassId=" + snapshot.MissingClassIdRows.ToString(CultureInfo.InvariantCulture)
                + ", unrepresentedRows=" + (snapshot.HasUnrepresentedDriverRows ? "1" : "0") + ").");
        }

        public static string MakeIdentityKey(string classColor, string carNumber)
        {
            string normalizedColor = NormalizeClassColor(classColor);
            string normalizedNumber = NormalizeCarNumber(carNumber);
            if (string.IsNullOrWhiteSpace(normalizedColor) || string.IsNullOrWhiteSpace(normalizedNumber))
            {
                return string.Empty;
            }

            return normalizedColor + ":" + normalizedNumber;
        }

        public bool TryGetPitExitSnapshot(out PitExitSnapshot snapshot)
        {
            return _pitExitPredictor.TryGetSnapshot(out snapshot);
        }

        public bool TryGetPitExitMathAudit(out string auditLine)
        {
            return _pitExitPredictor.TryBuildMathAudit(_raceModel, out auditLine);
        }

        public void NotifyPitExitLine(int completedLaps, double sessionTimeSec, double trackPct)
        {
            _pitExitPredictor.NotifyPitExitLine(completedLaps, sessionTimeSec, trackPct);
        }

        public double? ClassGap(NativeCarRow row)
        {
            if (!_raceModel.TryGetPlayerRow(out var player) || player == null || row == null ||
                !player.HasValidLapDist || !row.HasValidLapDist || player.Lap < 0 || row.Lap < 0) return null;
            return _raceModel.ProgressGap(player, row);
        }

        // Borrowed rows for a synchronous projection only. Never feed the entity cache here.
        public IEnumerable<NativeCarRow> CurrentClassRows(double sessionSeconds)
        {
            if (!_raceModel.TryGetPlayerRow(out var player) || player == null || player.TelemetryStale ||
                !(sessionSeconds >= _raceModel.LastBuild && sessionSeconds - _raceModel.LastBuild <= 1)) yield break;
            foreach (var row in _raceModel.Rows)
                if (!row.TelemetryStale && row.IsConnected && row.HasValidLapDist &&
                    _raceModel.IsRaceContextClassMatch(player, row)) yield return row;
        }

        // Read-only effective P1. Avoid PopulateTarget, which also feeds the entity cache.
        public OpponentTargetOutput GetCurrentClassLeader()
        {
            if (!_raceModel.TryGetPlayerRow(out var player) || player == null) return null;
            var row = _raceModel.GetClassLeaderRow(player);
            if (row == null || row.TelemetryStale || row.EffectivePositionInClass != 1) return null;
            var target = new OpponentTargetOutput();
            target.Reset();
            target.IsValid = true;
            target.PositionInClass = 1;
            target.CarIdx = row.CarIdx;
            target.Name = row.Name;
            target.CarNumber = row.CarNumber;
            target.ClassName = row.ClassName;
            target.IsOnPitRoad = row.IsInPit;
            target.LastLapTimeSec = row.LastLapSec;
            target.GapToPlayerSec = _raceModel.ComputeGapToClassLeaderSec(player);
            return target;
        }

        public bool TryGetPlayerRaceState(out int posClass, out int posOverall, out double gapToLeaderSec)
        {
            posClass = 0;
            posOverall = 0;
            gapToLeaderSec = double.NaN;

            if (!_raceModel.TryGetPlayerRow(out var player))
            {
                return false;
            }

            posClass = player.EffectivePositionInClass;
            posOverall = player.PositionOverall;
            gapToLeaderSec = _raceModel.ComputeGapToClassLeaderSec(player);
            return true;
        }

        public bool TryGetEffectivePositionInClassByCarIdx(int carIdx, out int positionInClass)
        {
            positionInClass = 0;
            return _raceModel.TryGetEffectivePositionByCarIdx(carIdx, out positionInClass);
        }

        public bool TryGetComputedEffectivePositionInClassByCarIdx(int carIdx, out int positionInClass)
        {
            positionInClass = 0;
            return _raceModel.TryGetComputedEffectivePositionByCarIdx(carIdx, out positionInClass);
        }

        private static bool IsValidLapTimeSec(double value)
        {
            return !double.IsNaN(value)
                && !double.IsInfinity(value)
                && value > 0.0
                && value < 10000.0;
        }

        private void PublishRaceOutputs(double myPaceSec)
        {
            for (int i = 0; i < NeighborSlotCount; i++)
            {
                var aheadOutput = Outputs.GetAheadSlot(i);
                var behindOutput = Outputs.GetBehindSlot(i);
                if (aheadOutput != null) aheadOutput.Reset();
                if (behindOutput != null) behindOutput.Reset();

                PopulateTarget(aheadOutput, _raceModel.GetAheadSlot(i), myPaceSec, true, i == 0);
                PopulateTarget(behindOutput, _raceModel.GetBehindSlot(i), myPaceSec, false, i == 0);
            }

            Outputs.LeaderBlendedPaceSec = _raceModel.GetBlendedPaceForPosition(1);
            Outputs.P2BlendedPaceSec = _raceModel.GetBlendedPaceForPosition(2);

            var summaries = BuildSummaries(Outputs);
            Outputs.SummaryAhead = summaries.Ahead;
            Outputs.SummaryBehind = summaries.Behind;
            Outputs.SummaryAhead1 = summaries.Ahead1;
            Outputs.SummaryAhead2 = summaries.Ahead2;
            Outputs.SummaryAhead3 = summaries.Ahead3;
            Outputs.SummaryAhead4 = summaries.Ahead4;
            Outputs.SummaryAhead5 = summaries.Ahead5;
            Outputs.SummaryBehind1 = summaries.Behind1;
            Outputs.SummaryBehind2 = summaries.Behind2;
            Outputs.SummaryBehind3 = summaries.Behind3;
            Outputs.SummaryBehind4 = summaries.Behind4;
            Outputs.SummaryBehind5 = summaries.Behind5;
        }

        private void PopulateTarget(OpponentTargetOutput target, NativeCarRow row, double myPaceSec, bool isAhead, bool preferCarSaGap = false)
        {
            if (target == null)
            {
                return;
            }

            target.Reset();
            if (row == null || string.IsNullOrWhiteSpace(row.IdentityKey))
            {
                return;
            }

            bool telemetryStale = row.TelemetryStale;
            target.Name = row.Name ?? string.Empty;
            target.AbbrevName = row.AbbrevName ?? string.Empty;
            target.CarNumber = row.CarNumber ?? string.Empty;
            target.CarIdx = telemetryStale ? -1 : row.CarIdx;
            target.ClassName = row.ClassName ?? string.Empty;
            target.ClassColor = row.ClassColor ?? string.Empty;
            target.ClassColorHex = NormalizeClassColorHexHash(row.ClassColor);
            target.IsValid = !telemetryStale;
            target.IsOnTrack = !telemetryStale && row.IsOnTrack;
            target.IsOnPitRoad = !telemetryStale && row.IsInPit;
            target.PositionInClass = row.EffectivePositionInClass > 0 ? row.EffectivePositionInClass : 0;
            target.LastLapTimeSec = row.LastLapSec;
            target.BestLapTimeSec = row.BestLapSec;
            target.LastLap = FormatLapTime(row.LastLapSec);
            target.BestLap = FormatLapTime(row.BestLapSec);
            target.LapsSincePit = telemetryStale ? -1 : row.LapsSincePit;
            target.IRating = row.IRating;
            target.SafetyRating = row.SafetyRating;
            target.Licence = row.Licence ?? string.Empty;
            target.LicLevel = row.LicLevel;
            target.UserID = row.UserID;
            target.TeamID = row.TeamID;
            if (telemetryStale)
            {
                target.GapTrackSec = double.NaN;
                target.GapRelativeSec = double.NaN;
                target.GapToPlayerSec = double.NaN;
                return;
            }

            double trackGapSec = row.GapToPlayerSec;
            double preferredRelativeGapSec = trackGapSec;

            if (preferCarSaGap
                && !row.TelemetryStale
                && _tryGetCheckpointGapSec != null
                && _raceModel.TryGetPlayerRow(out var playerRow)
                && playerRow != null
                && playerRow.CarIdx >= 0
                && row.CarIdx >= 0
                && _tryGetCheckpointGapSec(playerRow.CarIdx, row.CarIdx, out double signedGapSec)
                && !double.IsNaN(signedGapSec)
                && !double.IsInfinity(signedGapSec))
            {
                double absoluteGap = Math.Abs(signedGapSec);
                bool signMatchesSide = isAhead ? signedGapSec > 0.0 : signedGapSec < 0.0;
                if (signMatchesSide && absoluteGap > 0.0 && absoluteGap <= 30.0)
                {
                    preferredRelativeGapSec = absoluteGap;
                }
            }

            double legacyGapSec = preferredRelativeGapSec;
            target.GapTrackSec = trackGapSec;
            target.GapRelativeSec = preferredRelativeGapSec;
            target.GapToPlayerSec = legacyGapSec;

            var entity = _entityCache.Touch(row.IdentityKey, row.Name, row.CarNumber, row.ClassColor);
            if (entity != null)
            {
                if (!row.TelemetryStale)
                {
                    entity.IngestLapTimes(row.LastLapSec, row.BestLapSec, row.IsInPit);
                }
                target.BlendedPaceSec = entity.GetBlendedPaceSec();
            }

            if (double.IsNaN(myPaceSec) || double.IsNaN(target.BlendedPaceSec) || target.BlendedPaceSec <= 0.0)
            {
                return;
            }

            double closingRate = isAhead
                ? target.BlendedPaceSec - myPaceSec
                : myPaceSec - target.BlendedPaceSec;

            target.PaceDeltaSecPerLap = closingRate;
            if (target.GapToPlayerSec > 0.0 && closingRate > 0.05)
            {
                double lapsToFight = target.GapToPlayerSec / closingRate;
                target.LapsToFight = lapsToFight > 999.0 ? 999.0 : lapsToFight;
            }
        }

        private void LogNativeInvalid(string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                reason = "native prerequisites missing";
            }

            bool reasonChanged = !string.Equals(reason, _lastNativeInvalidReason, StringComparison.Ordinal);
            bool cadenceOpen = (DateTime.UtcNow - _lastNativeInvalidLogUtc).TotalSeconds >= 5.0;
            if (reasonChanged || cadenceOpen)
            {
                SimHub.Logging.Current.Info("[LalaPlugin:Opponents] Native data unavailable -> outputs invalid (" + reason + ").");
                _lastNativeInvalidReason = reason;
                _lastNativeInvalidLogUtc = DateTime.UtcNow;
            }
        }

        private static OpponentSummaries BuildSummaries(OpponentOutputs outputs)
        {
            string ahead1 = BuildTargetSummary("A1", outputs.Ahead1, true);
            string ahead2 = BuildTargetSummary("A2", outputs.Ahead2, true);
            string ahead3 = BuildTargetSummary("A3", outputs.Ahead3, true);
            string ahead4 = BuildTargetSummary("A4", outputs.Ahead4, true);
            string ahead5 = BuildTargetSummary("A5", outputs.Ahead5, true);
            string behind1 = BuildTargetSummary("B1", outputs.Behind1, false);
            string behind2 = BuildTargetSummary("B2", outputs.Behind2, false);
            string behind3 = BuildTargetSummary("B3", outputs.Behind3, false);
            string behind4 = BuildTargetSummary("B4", outputs.Behind4, false);
            string behind5 = BuildTargetSummary("B5", outputs.Behind5, false);

            return new OpponentSummaries
            {
                Ahead = BuildSideSummary("Ahead", ahead1, ahead2),
                Behind = BuildSideSummary("Behind", behind1, behind2),
                Ahead1 = ahead1,
                Ahead2 = ahead2,
                Ahead3 = ahead3,
                Ahead4 = ahead4,
                Ahead5 = ahead5,
                Behind1 = behind1,
                Behind2 = behind2,
                Behind3 = behind3,
                Behind4 = behind4,
                Behind5 = behind5
            };
        }

        private static string BuildSideSummary(string label, params string[] slots)
        {
            var populated = (slots ?? new string[0]).Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
            if (populated.Count == 0)
            {
                return label + ": —";
            }

            return label + ":  " + string.Join(" | ", populated);
        }

        private static string BuildTargetSummary(string label, OpponentTargetOutput target, bool isAhead)
        {
            if (target == null)
            {
                return string.Empty;
            }

            if (string.IsNullOrWhiteSpace(target.Name) && string.IsNullOrWhiteSpace(target.CarNumber))
            {
                return label + " —";
            }

            string ident = !string.IsNullOrWhiteSpace(target.CarNumber) ? "#" + target.CarNumber : target.Name;
            string gap = FormatGap(target.GapToPlayerSec, isAhead);
            string delta = FormatDelta(target.PaceDeltaSecPerLap);
            string lapsToFight = FormatLapsToFight(target.LapsToFight);

            return label + " " + ident + " " + gap + " " + delta + " LTF=" + lapsToFight;
        }

        private static string FormatGap(double gapSec, bool isAhead)
        {
            if (double.IsNaN(gapSec) || double.IsInfinity(gapSec) || gapSec <= 0.0)
            {
                return "—";
            }

            string signed = (isAhead ? "+" : "-") + gapSec.ToString("0.0", CultureInfo.InvariantCulture);
            return signed + "s";
        }

        private static string FormatDelta(double delta)
        {
            if (double.IsNaN(delta) || double.IsInfinity(delta))
            {
                return "Δ—";
            }

            return "Δ" + delta.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture) + "s/L";
        }

        private static string FormatLapsToFight(double lapsToFight)
        {
            if (double.IsNaN(lapsToFight) || double.IsInfinity(lapsToFight) || lapsToFight <= 0.0)
            {
                return "—";
            }

            return lapsToFight.ToString("0.#", CultureInfo.InvariantCulture);
        }

        private static string FormatLapTime(double seconds)
        {
            if (double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds <= 0.0)
            {
                return string.Empty;
            }

            TimeSpan ts = TimeSpan.FromSeconds(seconds);
            if (ts.TotalHours >= 1.0)
            {
                return ts.ToString(@"h\:mm\:ss\.fff", CultureInfo.InvariantCulture);
            }

            if (ts.TotalMinutes >= 1.0)
            {
                return ts.ToString(@"m\:ss\.fff", CultureInfo.InvariantCulture);
            }

            return ts.ToString(@"s\.fff", CultureInfo.InvariantCulture);
        }

        private static string NormalizeClassColorHexHash(string classColor)
        {
            string normalized = NormalizeClassColor(classColor);
            if (string.IsNullOrWhiteSpace(normalized))
            {
                return string.Empty;
            }

            string hex = normalized.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
                ? normalized.Substring(2)
                : normalized;
            if (hex.Length != 6)
            {
                return string.Empty;
            }

            return "#" + hex.ToUpperInvariant();
        }

        private static double SanitizePace(double paceSec)
        {
            if (paceSec <= 0.0 || double.IsNaN(paceSec) || double.IsInfinity(paceSec) || paceSec > 10000.0)
            {
                return double.NaN;
            }

            return paceSec;
        }

        private static string NormalizeCarNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value.Trim();
        }

        private static string NormalizeClassColor(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return string.Empty;
            }

            string text = raw.Trim();
            bool prefixedHex = false;

            if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                prefixedHex = true;
                text = text.Substring(2);
            }
            if (text.StartsWith("#", StringComparison.OrdinalIgnoreCase))
            {
                prefixedHex = true;
                text = text.Substring(1);
            }

            // Native DriverInfo values commonly arrive as decimal text via ReadString(...),
            // so prefer integer parsing unless the source was explicitly hex-prefixed.
            if (!prefixedHex && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedInt))
            {
                return "0x" + (parsedInt & 0xFFFFFF).ToString("X6", CultureInfo.InvariantCulture);
            }

            if (int.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var parsedHex))
            {
                return "0x" + (parsedHex & 0xFFFFFF).ToString("X6", CultureInfo.InvariantCulture);
            }

            return string.Empty;
        }

        private static int ReadInt(PluginManager pluginManager, string propertyName, int fallback)
        {
            try
            {
                return Convert.ToInt32(pluginManager?.GetPropertyValue(propertyName) ?? fallback, CultureInfo.InvariantCulture);
            }
            catch
            {
                return fallback;
            }
        }

        private static string ReadString(PluginManager pluginManager, string propertyName)
        {
            try
            {
                return Convert.ToString(pluginManager?.GetPropertyValue(propertyName), CultureInfo.InvariantCulture) ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static bool ReadBool(PluginManager pluginManager, string propertyName, bool fallback)
        {
            try
            {
                object raw = pluginManager?.GetPropertyValue(propertyName);
                if (raw == null)
                {
                    return fallback;
                }

                if (raw is bool boolValue)
                {
                    return boolValue;
                }

                if (raw is IConvertible)
                {
                    string text = (Convert.ToString(raw, CultureInfo.InvariantCulture) ?? string.Empty).Trim();
                    if (string.Equals(text, "1", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(text, "true", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(text, "yes", StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }

                    if (string.Equals(text, "0", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(text, "false", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(text, "no", StringComparison.OrdinalIgnoreCase))
                    {
                        return false;
                    }
                }
            }
            catch
            {
                return fallback;
            }

            return fallback;
        }

        private static bool IsDriversRowPaceCarMetadata(PluginManager pluginManager, string basePath, out string source)
        {
            source = string.Empty;
            if (string.IsNullOrWhiteSpace(basePath))
            {
                return false;
            }

            if (ReadBool(pluginManager, basePath + ".IsPaceCar", false))
            {
                source = "IsPaceCar";
                return true;
            }

            if (ReadBool(pluginManager, basePath + ".CarIsPaceCar", false))
            {
                source = "CarIsPaceCar";
                return true;
            }

            if (IsPaceCarLabel(ReadString(pluginManager, basePath + ".UserName")))
            {
                source = "UserName";
                return true;
            }

            if (IsPaceCarLabel(ReadString(pluginManager, basePath + ".AbbrevName")))
            {
                source = "AbbrevName";
                return true;
            }

            if (IsPaceCarLabel(ReadString(pluginManager, basePath + ".CarScreenName")))
            {
                source = "CarScreenName";
                return true;
            }

            if (IsPaceCarPath(ReadString(pluginManager, basePath + ".CarPath")))
            {
                source = "CarPath";
                return true;
            }

            return false;
        }

        private static bool IsPaceCarLabel(string value)
        {
            return string.Equals((value ?? string.Empty).Trim(), "Pace Car", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsPaceCarPath(string value)
        {
            string text = (value ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string[] parts = text.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string normalized = parts[i].Replace("_", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty);
                if (string.Equals(normalized, "pacecar", StringComparison.OrdinalIgnoreCase)
                    || normalized.StartsWith("pacecar", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static double ReadDouble(object raw)
        {
            if (raw == null)
            {
                return double.NaN;
            }

            try
            {
                if (raw is TimeSpan ts)
                {
                    return ts.TotalSeconds;
                }

                if (raw is IConvertible)
                {
                    return Convert.ToDouble(raw, CultureInfo.InvariantCulture);
                }

                string text = Convert.ToString(raw, CultureInfo.InvariantCulture);
                if (string.IsNullOrWhiteSpace(text))
                {
                    return double.NaN;
                }

                if (double.TryParse(text.Trim(), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var parsed))
                {
                    return parsed;
                }
            }
            catch
            {
            }

            return double.NaN;
        }

        private static float[] ReadFloatArray(PluginManager pluginManager, string propertyName)
        {
            try
            {
                return pluginManager?.GetPropertyValue(propertyName) as float[];
            }
            catch
            {
                return null;
            }
        }

        private static int[] ReadIntArray(PluginManager pluginManager, string propertyName)
        {
            try
            {
                return pluginManager?.GetPropertyValue(propertyName) as int[];
            }
            catch
            {
                return null;
            }
        }

        private static bool[] ReadBoolArray(PluginManager pluginManager, string propertyName)
        {
            try
            {
                return pluginManager?.GetPropertyValue(propertyName) as bool[];
            }
            catch
            {
                return null;
            }
        }

        private static bool IsInWorld(int trackSurface)
        {
            return trackSurface >= 0;
        }

        private class NativeSnapshot
        {
            public readonly List<NativeCarRow> Rows = new List<NativeCarRow>();
            public bool IsValid;
            public string InvalidReason;
            public NativeClassState ClassState = NativeClassState.Unresolved;
            public int ExpectedClassCount;
            public int ObservedClassCount;
            public int MissingClassIdRows;
            public bool HasUnrepresentedDriverRows;
            public int PlayerCarIdx;
            public string PlayerIdentityKey;
            public double PaceReferenceSec;
            public int PaceCarRowsSkipped;
            public bool PlayerRowPaceCarFlagged;
            public string PlayerPaceCarSource;
            public readonly HashSet<int> SkippedPaceCarCarIdx = new HashSet<int>();
            public readonly HashSet<string> SkippedPaceCarIdentityKeys = new HashSet<string>(StringComparer.Ordinal);

            public static NativeSnapshot Build(PluginManager pluginManager)
            {
                var snapshot = new NativeSnapshot();
                snapshot.PlayerCarIdx = ReadInt(pluginManager, "DataCorePlugin.GameRawData.Telemetry.PlayerCarIdx", -1);
                snapshot.ExpectedClassCount = ReadInt(pluginManager, "DataCorePlugin.GameRawData.SessionData.WeekendInfo.NumCarClasses", int.MinValue);
                int paceCarIdx = ReadInt(pluginManager, "DataCorePlugin.GameRawData.SessionData.DriverInfo.PaceCarIdx", -1);
                bool hasPaceCarIdx = paceCarIdx >= 0;
                if (snapshot.PlayerCarIdx < 0)
                {
                    snapshot.IsValid = false;
                    snapshot.InvalidReason = "PlayerCarIdx unavailable";
                    return snapshot;
                }

                var carIdxLap = ReadIntArray(pluginManager, "DataCorePlugin.GameRawData.Telemetry.CarIdxLap");
                var carIdxLapDist = ReadFloatArray(pluginManager, "DataCorePlugin.GameRawData.Telemetry.CarIdxLapDistPct");
                var carIdxBestLap = ReadFloatArray(pluginManager, "DataCorePlugin.GameRawData.Telemetry.CarIdxBestLapTime");
                var carIdxLastLap = ReadFloatArray(pluginManager, "DataCorePlugin.GameRawData.Telemetry.CarIdxLastLapTime");
                var carIdxClassPos = ReadIntArray(pluginManager, "DataCorePlugin.GameRawData.Telemetry.CarIdxClassPosition");
                var carIdxOnPitRoad = ReadBoolArray(pluginManager, "DataCorePlugin.GameRawData.Telemetry.CarIdxOnPitRoad");
                var carIdxTrackSurface = ReadIntArray(pluginManager, "DataCorePlugin.GameRawData.Telemetry.CarIdxTrackSurface");

                if (carIdxLap == null || carIdxLapDist == null)
                {
                    snapshot.IsValid = false;
                    snapshot.InvalidReason = "CarIdxLap/CarIdxLapDistPct unavailable";
                    return snapshot;
                }

                var seenCarIdx = new HashSet<int>();

                for (int i = 1; i <= 64; i++)
                {
                    string basePath = "DataCorePlugin.GameRawData.SessionData.DriverInfo.Drivers" + i.ToString("00", CultureInfo.InvariantCulture);
                    int idx = ReadInt(pluginManager, basePath + ".CarIdx", int.MinValue);
                    if (idx == int.MinValue || idx < 0 || seenCarIdx.Contains(idx))
                    {
                        continue;
                    }

                    bool isPlayerCarIdx = idx == snapshot.PlayerCarIdx;
                    string rowIdentityKey = BuildSkippedPaceCarIdentityKey(pluginManager, basePath);
                    if (!isPlayerCarIdx
                        && (snapshot.SkippedPaceCarCarIdx.Contains(idx)
                            || (!string.IsNullOrWhiteSpace(rowIdentityKey) && snapshot.SkippedPaceCarIdentityKeys.Contains(rowIdentityKey))))
                    {
                        continue;
                    }

                    bool paceCarIdxMatch = hasPaceCarIdx && idx == paceCarIdx;
                    if (paceCarIdxMatch && !isPlayerCarIdx)
                    {
                        snapshot.PaceCarRowsSkipped++;
                        snapshot.SkippedPaceCarCarIdx.Add(idx);
                        if (!string.IsNullOrWhiteSpace(rowIdentityKey))
                        {
                            snapshot.SkippedPaceCarIdentityKeys.Add(rowIdentityKey);
                        }
                        continue;
                    }

                    if (paceCarIdxMatch && isPlayerCarIdx)
                    {
                        snapshot.PlayerRowPaceCarFlagged = true;
                        snapshot.PlayerPaceCarSource = "PaceCarIdx";
                    }

                    if (!paceCarIdxMatch && IsDriversRowPaceCarMetadata(pluginManager, basePath, out string paceCarSource))
                    {
                        if (!isPlayerCarIdx && !HasReliableCompetitorIdentity(pluginManager, basePath))
                        {
                            snapshot.PaceCarRowsSkipped++;
                            snapshot.SkippedPaceCarCarIdx.Add(idx);
                            if (!string.IsNullOrWhiteSpace(rowIdentityKey))
                            {
                                snapshot.SkippedPaceCarIdentityKeys.Add(rowIdentityKey);
                            }
                            continue;
                        }
                        else if (isPlayerCarIdx)
                        {
                            snapshot.PlayerRowPaceCarFlagged = true;
                            snapshot.PlayerPaceCarSource = paceCarSource;
                        }
                    }

                    var row = BuildRowFromDriver(pluginManager, basePath, idx, carIdxLap, carIdxLapDist, carIdxBestLap, carIdxLastLap, carIdxClassPos, carIdxOnPitRoad, carIdxTrackSurface);
                    if (row != null)
                    {
                        row.CarClassID = ReadInt(pluginManager, basePath + ".CarClassID", int.MinValue);
                        row.CarClassName = ReadString(pluginManager, basePath + ".CarClassName");
                        row.IsCompetingParticipant = true;
                        if (string.IsNullOrWhiteSpace(row.IdentityKey))
                        {
                            snapshot.HasUnrepresentedDriverRows = true;
                        }
                        seenCarIdx.Add(idx);
                        snapshot.Rows.Add(row);
                    }
                    else
                    {
                        snapshot.HasUnrepresentedDriverRows = true;
                    }
                }

                var player = snapshot.Rows.FirstOrDefault(r => r.CarIdx == snapshot.PlayerCarIdx);
                if (player == null)
                {
                    snapshot.IsValid = false;
                    snapshot.InvalidReason = "player not found in DriverInfo";
                    return snapshot;
                }

                snapshot.PlayerIdentityKey = player.IdentityKey;
                if (string.IsNullOrWhiteSpace(snapshot.PlayerIdentityKey))
                {
                    snapshot.IsValid = false;
                    snapshot.InvalidReason = "player identity incomplete";
                    return snapshot;
                }

                snapshot.PaceReferenceSec = IsValidLapTimeSec(player.BestLapSec) ? player.BestLapSec : (IsValidLapTimeSec(player.LastLapSec) ? player.LastLapSec : 120.0);
                snapshot.MissingClassIdRows = snapshot.Rows.Count(r => r.CarClassID <= 0);
                snapshot.ObservedClassCount = snapshot.Rows
                    .Where(r => r.CarClassID > 0)
                    .Select(r => r.CarClassID)
                    .Distinct()
                    .Count();
                if (!snapshot.HasUnrepresentedDriverRows
                    && snapshot.MissingClassIdRows == 0
                    && snapshot.ExpectedClassCount > 0
                    && snapshot.ObservedClassCount == snapshot.ExpectedClassCount)
                {
                    snapshot.ClassState = snapshot.ObservedClassCount == 1
                        ? NativeClassState.SingleClass
                        : NativeClassState.MultiClass;
                }
                snapshot.IsValid = true;
                return snapshot;
            }

            private static string BuildSkippedPaceCarIdentityKey(PluginManager pluginManager, string basePath)
            {
                if (string.IsNullOrWhiteSpace(basePath))
                {
                    return string.Empty;
                }

                string number = ReadString(pluginManager, basePath + ".CarNumber");
                if (string.IsNullOrWhiteSpace(number))
                {
                    int raw = ReadInt(pluginManager, basePath + ".CarNumberRaw", int.MinValue);
                    if (raw != int.MinValue)
                    {
                        number = raw.ToString(CultureInfo.InvariantCulture);
                    }
                }

                string classColor = NormalizeClassColor(ReadString(pluginManager, basePath + ".CarClassColor"));
                return MakeIdentityKey(classColor, number);
            }

            private static bool HasReliableCompetitorIdentity(PluginManager pluginManager, string basePath)
            {
                if (string.IsNullOrWhiteSpace(basePath))
                {
                    return false;
                }

                // Explicit pace-car identity evidence remains authoritative. A Boolean alone can be
                // contradicted only by multiple independent normal-driver identity fields.
                if (IsPaceCarLabel(ReadString(pluginManager, basePath + ".UserName"))
                    || IsPaceCarLabel(ReadString(pluginManager, basePath + ".AbbrevName"))
                    || IsPaceCarLabel(ReadString(pluginManager, basePath + ".CarScreenName"))
                    || IsPaceCarPath(ReadString(pluginManager, basePath + ".CarPath")))
                {
                    return false;
                }

                int userId = ReadInt(pluginManager, basePath + ".UserID", 0);
                if (userId <= 0)
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(BuildSkippedPaceCarIdentityKey(pluginManager, basePath)))
                {
                    return false;
                }

                string driverName = ReadString(pluginManager, basePath + ".UserName");
                if (string.IsNullOrWhiteSpace(driverName))
                {
                    driverName = ReadString(pluginManager, basePath + ".AbbrevName");
                }

                return !string.IsNullOrWhiteSpace(driverName);
            }

            private static NativeCarRow BuildRowFromDriver(PluginManager pluginManager, string basePath, int carIdx,
                int[] carIdxLap, float[] carIdxLapDist, float[] carIdxBestLap, float[] carIdxLastLap, int[] carIdxClassPos, bool[] carIdxOnPitRoad, int[] carIdxTrackSurface)
            {
                string name = ReadString(pluginManager, basePath + ".UserName");
                string abbrevName = ReadString(pluginManager, basePath + ".AbbrevName");
                if (string.IsNullOrWhiteSpace(name))
                {
                    name = abbrevName;
                }

                string number = ReadString(pluginManager, basePath + ".CarNumber");
                if (string.IsNullOrWhiteSpace(number))
                {
                    int raw = ReadInt(pluginManager, basePath + ".CarNumberRaw", int.MinValue);
                    if (raw != int.MinValue)
                    {
                        number = raw.ToString(CultureInfo.InvariantCulture);
                    }
                }

                string classColor = NormalizeClassColor(ReadString(pluginManager, basePath + ".CarClassColor"));
                string className = ReadString(pluginManager, basePath + ".CarClassShortName");
                int iRating = ReadInt(pluginManager, basePath + ".IRating", 0);
                int licLevel = ReadInt(pluginManager, basePath + ".LicLevel", 0);
                int userId = ReadInt(pluginManager, basePath + ".UserID", 0);
                int teamId = ReadInt(pluginManager, basePath + ".TeamID", 0);
                string licString = ReadString(pluginManager, basePath + ".LicString");
                ParseLicence(licString, out string licence, out double safetyRating);
                return BuildTelemetryRow(carIdx, name, abbrevName, number, classColor, className, iRating, licence, safetyRating, licLevel, userId, teamId,
                    carIdxLap, carIdxLapDist, carIdxBestLap, carIdxLastLap, carIdxClassPos, carIdxOnPitRoad, carIdxTrackSurface);
            }

            private static NativeCarRow BuildTelemetryRow(int carIdx, string name, string abbrevName, string number, string classColor, string className,
                int iRating, string licence, double safetyRating, int licLevel, int userId, int teamId,
                int[] carIdxLap, float[] carIdxLapDist, float[] carIdxBestLap, float[] carIdxLastLap, int[] carIdxClassPos, bool[] carIdxOnPitRoad, int[] carIdxTrackSurface)
            {
                if (carIdx < 0 || carIdx >= carIdxLap.Length || carIdx >= carIdxLapDist.Length)
                {
                    return null;
                }

                double lapDist = carIdxLapDist[carIdx];
                bool validLapDist = !float.IsNaN((float)lapDist) && !float.IsInfinity((float)lapDist) && lapDist >= 0.0 && lapDist <= 1.0;
                int lap = carIdxLap[carIdx];
                int trackSurface = (carIdxTrackSurface != null && carIdx < carIdxTrackSurface.Length) ? carIdxTrackSurface[carIdx] : -1;
                bool inWorld = IsInWorld(trackSurface);
                bool onPitRoad = carIdxOnPitRoad != null && carIdx < carIdxOnPitRoad.Length && carIdxOnPitRoad[carIdx];
                bool onTrack = trackSurface == TrackSurfaceOnTrack;

                double bestLap = (carIdxBestLap != null && carIdx < carIdxBestLap.Length) ? carIdxBestLap[carIdx] : float.NaN;
                double lastLap = (carIdxLastLap != null && carIdx < carIdxLastLap.Length) ? carIdxLastLap[carIdx] : float.NaN;

                int classPos = (carIdxClassPos != null && carIdx < carIdxClassPos.Length) ? carIdxClassPos[carIdx] : 0;

                string carNumber = NormalizeCarNumber(number);
                string identityKey = MakeIdentityKey(classColor, carNumber);

                return new NativeCarRow
                {
                    CarIdx = carIdx,
                    Name = name ?? string.Empty,
                    AbbrevName = abbrevName ?? string.Empty,
                    CarNumber = carNumber,
                    ClassColor = classColor,
                    ClassName = className ?? string.Empty,
                    IRating = iRating > 0 ? iRating : 0,
                    Licence = licence ?? string.Empty,
                    SafetyRating = safetyRating,
                    LicLevel = licLevel > 0 ? licLevel : 0,
                    UserID = userId > 0 ? userId : 0,
                    TeamID = teamId > 0 ? teamId : 0,
                    IdentityKey = identityKey,
                    Lap = lap,
                    LapDistPct = validLapDist ? lapDist : double.NaN,
                    HasValidLapDist = validLapDist,
                    IsConnected = inWorld,
                    IsOnTrack = onTrack,
                    IsInPit = onPitRoad,
                    BestLapSec = IsValidLapTimeSec(bestLap) ? bestLap : double.NaN,
                    LastLapSec = IsValidLapTimeSec(lastLap) ? lastLap : double.NaN,
                    OfficialPositionInClass = classPos,
                    ProgressPositionInClass = 0,
                    EffectivePositionInClass = classPos > 0 ? classPos : 0,
                    LapsSincePit = -1
                };
            }

            

            private static void ParseLicence(string licString, out string licence, out double safetyRating)
            {
                licence = string.Empty;
                safetyRating = double.NaN;

                if (string.IsNullOrWhiteSpace(licString))
                {
                    return;
                }

                string trimmed = licString.Trim();
                string[] parts = trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 0)
                {
                    licence = parts[0];
                }

                if (parts.Length > 1 && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
                {
                    safetyRating = parsed;
                    return;
                }

                int numericStart = -1;
                for (int i = 0; i < trimmed.Length; i++)
                {
                    char c = trimmed[i];
                    if ((c >= '0' && c <= '9') || c == '.')
                    {
                        numericStart = i;
                        break;
                    }
                }

                if (numericStart >= 0)
                {
                    string numeric = trimmed.Substring(numericStart);
                    if (double.TryParse(numeric, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed))
                    {
                        safetyRating = parsed;
                        if (string.IsNullOrWhiteSpace(licence))
                        {
                            licence = trimmed.Substring(0, numericStart).Trim();
                        }
                    }
                }
            }
        }

        private class NativeRaceModel
        {
            private readonly List<NativeCarRow> _rows = new List<NativeCarRow>();
            private double _paceReferenceSec = 120.0;
            private IsRaceContextClassMatch _raceContextClassMatchOverride;
            private readonly NativeCarRow[] _aheadSlots = new NativeCarRow[NeighborSlotCount];
            private readonly NativeCarRow[] _behindSlots = new NativeCarRow[NeighborSlotCount];
            private readonly Dictionary<int, int> _lastPitLapByCarIdx = new Dictionary<int, int>();
            private readonly Dictionary<string, HeldOpponentRow> _heldRowsByIdentity = new Dictionary<string, HeldOpponentRow>(StringComparer.Ordinal);
            private double _lastBuildSessionTimeSec = double.NaN;
            private NativeClassState _nativeClassState = NativeClassState.Unresolved;

            public NativeCarRow Player { get; private set; }
            public NativeCarRow Ahead1 => GetAheadSlot(0);
            public NativeCarRow Ahead2 => GetAheadSlot(1);
            public NativeCarRow Behind1 => GetBehindSlot(0);
            public NativeCarRow Behind2 => GetBehindSlot(1);

            public IReadOnlyList<NativeCarRow> Rows => _rows;
            public double LastBuild => _lastBuildSessionTimeSec;

            public void Reset()
            {
                ClearTransientState();
                _lastPitLapByCarIdx.Clear();
                _heldRowsByIdentity.Clear();
                _lastBuildSessionTimeSec = double.NaN;
                _paceReferenceSec = 120.0;
                _nativeClassState = NativeClassState.Unresolved;
            }

            private void ClearTransientState()
            {
                _rows.Clear();
                Player = null;
                Array.Clear(_aheadSlots, 0, _aheadSlots.Length);
                Array.Clear(_behindSlots, 0, _behindSlots.Length);
            }

            public void Build(NativeSnapshot snapshot, double myPaceSec, EntityCache cache, IsRaceContextClassMatch isRaceContextClassMatch, double sessionTimeSec)
            {
                ClearTransientState();
                _raceContextClassMatchOverride = isRaceContextClassMatch;
                _nativeClassState = snapshot != null ? snapshot.ClassState : NativeClassState.Unresolved;
                bool timeWentBackward = !double.IsNaN(_lastBuildSessionTimeSec)
                    && !double.IsNaN(sessionTimeSec)
                    && sessionTimeSec < _lastBuildSessionTimeSec;
                if (timeWentBackward)
                {
                    _heldRowsByIdentity.Clear();
                }
                _lastBuildSessionTimeSec = sessionTimeSec;
                RemoveHeldRowsForSkippedPaceCars(snapshot.SkippedPaceCarCarIdx, snapshot.SkippedPaceCarIdentityKeys);
                _rows.AddRange(BuildRowsWithContinuity(snapshot.Rows, sessionTimeSec, snapshot.PlayerIdentityKey));
                Player = _rows.FirstOrDefault(r => string.Equals(r.IdentityKey, snapshot.PlayerIdentityKey, StringComparison.Ordinal));
                if (Player == null)
                {
                    return;
                }

                PrunePitLapStateToVisibleRows();

                _paceReferenceSec = !double.IsNaN(myPaceSec) ? myPaceSec : snapshot.PaceReferenceSec;
                if (double.IsNaN(_paceReferenceSec) || _paceReferenceSec <= 0.0)
                {
                    _paceReferenceSec = 120.0;
                }

                foreach (var row in _rows)
                {
                    var entity = cache.Touch(row.IdentityKey, row.Name, row.CarNumber, row.ClassColor);
                    if (entity != null)
                    {
                        if (!row.TelemetryStale)
                        {
                            entity.IngestLapTimes(row.LastLapSec, row.BestLapSec, row.IsInPit);
                        }
                        row.BlendedPaceSec = entity.GetBlendedPaceSec();
                    }
                }

                var overallOrdered = _rows
                    .Where(r => r.HasValidLapDist)
                    .OrderByDescending(r => r.Lap)
                    .ThenByDescending(r => r.LapDistPct)
                    .ThenBy(r => r.CarIdx)
                    .ToList();
                for (int i = 0; i < overallOrdered.Count; i++)
                {
                    overallOrdered[i].PositionOverall = i + 1;
                }

                var sameClass = _rows.Where(r => IsRaceContextClassMatch(Player, r, isRaceContextClassMatch, _nativeClassState)).ToList();
                if (sameClass.Count == 0)
                {
                    return;
                }

                sameClass = sameClass
                    .Where(r => r.HasValidLapDist)
                    .OrderByDescending(r => r.Lap)
                    .ThenByDescending(r => r.LapDistPct)
                    .ThenBy(r => r.CarIdx)
                    .ToList();

                foreach (var row in sameClass)
                {
                    if (row.IsInPit)
                    {
                        _lastPitLapByCarIdx[row.CarIdx] = row.Lap;
                    }
                }

                for (int i = 0; i < sameClass.Count; i++)
                {
                    sameClass[i].ProgressPositionInClass = i + 1;
                    sameClass[i].EffectivePositionInClass = sameClass[i].ProgressPositionInClass;

                    if (_lastPitLapByCarIdx.TryGetValue(sameClass[i].CarIdx, out var lastPitLap))
                    {
                        sameClass[i].LapsSincePit = Math.Max(0, sameClass[i].Lap - lastPitLap);
                    }
                    else
                    {
                        sameClass[i].LapsSincePit = -1;
                    }
                }

                int playerIndex = sameClass.FindIndex(r => string.Equals(r.IdentityKey, Player.IdentityKey, StringComparison.Ordinal));
                if (playerIndex < 0)
                {
                    return;
                }

                for (int offset = 1; offset <= NeighborSlotCount; offset++)
                {
                    int slotIndex = offset - 1;
                    _aheadSlots[slotIndex] = playerIndex - offset >= 0 ? sameClass[playerIndex - offset] : null;
                    _behindSlots[slotIndex] = playerIndex + offset < sameClass.Count ? sameClass[playerIndex + offset] : null;

                    ApplyGapToPlayer(Player, _aheadSlots[slotIndex]);
                    ApplyGapToPlayer(Player, _behindSlots[slotIndex]);
                }
            }


            private void RemoveHeldRowsForSkippedPaceCars(HashSet<int> skippedCarIdx, HashSet<string> skippedIdentityKeys)
            {
                bool hasSkippedCarIdx = skippedCarIdx != null && skippedCarIdx.Count > 0;
                bool hasSkippedIdentity = skippedIdentityKeys != null && skippedIdentityKeys.Count > 0;
                if (!hasSkippedCarIdx && !hasSkippedIdentity)
                {
                    return;
                }

                if (hasSkippedCarIdx && _lastPitLapByCarIdx.Count > 0)
                {
                    foreach (int carIdx in skippedCarIdx)
                    {
                        _lastPitLapByCarIdx.Remove(carIdx);
                    }
                }

                if (_heldRowsByIdentity.Count == 0)
                {
                    return;
                }

                var staleKeys = _heldRowsByIdentity
                    .Where(kv => IsHeldRowSkippedPaceCar(kv.Key, kv.Value, skippedCarIdx, skippedIdentityKeys))
                    .Select(kv => kv.Key)
                    .ToList();
                for (int i = 0; i < staleKeys.Count; i++)
                {
                    _heldRowsByIdentity.Remove(staleKeys[i]);
                }
            }

            private static bool IsHeldRowSkippedPaceCar(string identityKey, HeldOpponentRow held, HashSet<int> skippedCarIdx, HashSet<string> skippedIdentityKeys)
            {
                if (skippedIdentityKeys != null && !string.IsNullOrWhiteSpace(identityKey) && skippedIdentityKeys.Contains(identityKey))
                {
                    return true;
                }

                NativeCarRow row = held != null ? held.Row : null;
                if (row == null)
                {
                    return false;
                }

                if (skippedIdentityKeys != null && !string.IsNullOrWhiteSpace(row.IdentityKey) && skippedIdentityKeys.Contains(row.IdentityKey))
                {
                    return true;
                }

                return skippedCarIdx != null && row.CarIdx >= 0 && skippedCarIdx.Contains(row.CarIdx);
            }

            private List<NativeCarRow> BuildRowsWithContinuity(IEnumerable<NativeCarRow> snapshotRows, double sessionTimeSec, string playerIdentityKey)
            {
                var result = new List<NativeCarRow>();
                var seen = new HashSet<string>(StringComparer.Ordinal);
                bool hasSessionTime = !double.IsNaN(sessionTimeSec) && !double.IsInfinity(sessionTimeSec);
                var snapshotList = snapshotRows != null
                    ? snapshotRows.Where(r => r != null && !string.IsNullOrWhiteSpace(r.IdentityKey)).ToList()
                    : new List<NativeCarRow>();
                var liveRowsByIdentity = new Dictionary<string, NativeCarRow>(StringComparer.Ordinal);

                foreach (var row in snapshotList)
                {
                    if (row.IsConnected && row.HasValidLapDist && !liveRowsByIdentity.ContainsKey(row.IdentityKey))
                    {
                        liveRowsByIdentity[row.IdentityKey] = row;
                    }
                }

                foreach (var row in snapshotList)
                {
                    if (!liveRowsByIdentity.TryGetValue(row.IdentityKey, out NativeCarRow liveRow) || !object.ReferenceEquals(liveRow, row))
                    {
                        continue;
                    }

                    bool isPlayer = string.Equals(row.IdentityKey, playerIdentityKey, StringComparison.Ordinal);
                    row.TelemetryStale = false;
                    result.Add(row);
                    seen.Add(row.IdentityKey);
                    if (!isPlayer && hasSessionTime)
                    {
                        _heldRowsByIdentity[row.IdentityKey] = new HeldOpponentRow(CloneRow(row), sessionTimeSec);
                    }
                }

                foreach (var row in snapshotList)
                {
                    if (seen.Contains(row.IdentityKey))
                    {
                        continue;
                    }

                    bool isPlayer = string.Equals(row.IdentityKey, playerIdentityKey, StringComparison.Ordinal);
                    if (isPlayer)
                    {
                        seen.Add(row.IdentityKey);
                        continue;
                    }

                    if (IsHeldRowCarIdxMismatch(row.IdentityKey, row.CarIdx))
                    {
                        _heldRowsByIdentity.Remove(row.IdentityKey);
                        seen.Add(row.IdentityKey);
                        continue;
                    }

                    if (row.IsConnected)
                    {
                        TouchHeldRowMetadata(row);
                    }

                    if (TryGetHeldRow(row.IdentityKey, row.CarIdx, sessionTimeSec, out NativeCarRow heldRow))
                    {
                        MergeHeldRowMetadata(heldRow, row);
                        result.Add(heldRow);
                        seen.Add(heldRow.IdentityKey);
                    }
                }

                AddUnseenHeldRows(result, seen, sessionTimeSec);
                PruneExpiredHeldRows(sessionTimeSec);
                return result;
            }


            private bool IsHeldRowCarIdxMismatch(string identityKey, int currentCarIdx)
            {
                if (string.IsNullOrWhiteSpace(identityKey) || currentCarIdx < 0)
                {
                    return false;
                }

                return _heldRowsByIdentity.TryGetValue(identityKey, out HeldOpponentRow held)
                    && held != null
                    && held.Row != null
                    && held.Row.CarIdx >= 0
                    && held.Row.CarIdx != currentCarIdx;
            }

            private void AddUnseenHeldRows(List<NativeCarRow> result, HashSet<string> seen, double sessionTimeSec)
            {
                if (result == null || seen == null || _heldRowsByIdentity.Count == 0 || double.IsNaN(sessionTimeSec) || double.IsInfinity(sessionTimeSec))
                {
                    return;
                }

                foreach (var kv in _heldRowsByIdentity)
                {
                    if (string.IsNullOrWhiteSpace(kv.Key) || seen.Contains(kv.Key))
                    {
                        continue;
                    }

                    if (TryGetHeldRow(kv.Key, -1, sessionTimeSec, out NativeCarRow heldRow))
                    {
                        result.Add(heldRow);
                        seen.Add(kv.Key);
                    }
                }
            }

            private bool TryGetHeldRow(string identityKey, int currentCarIdx, double sessionTimeSec, out NativeCarRow heldRow)
            {
                heldRow = null;
                if (string.IsNullOrWhiteSpace(identityKey) || double.IsNaN(sessionTimeSec) || double.IsInfinity(sessionTimeSec))
                {
                    return false;
                }

                if (!_heldRowsByIdentity.TryGetValue(identityKey, out HeldOpponentRow held) || held == null || held.Row == null)
                {
                    return false;
                }

                if (currentCarIdx >= 0 && held.Row.CarIdx >= 0 && currentCarIdx != held.Row.CarIdx)
                {
                    return false;
                }

                double ageSec = sessionTimeSec - held.LastLiveSessionTimeSec;
                if (double.IsNaN(ageSec) || double.IsInfinity(ageSec) || ageSec < 0.0 || ageSec > BlinkRowHoldSec)
                {
                    return false;
                }

                heldRow = CloneRow(held.Row);
                heldRow.TelemetryStale = true;
                heldRow.IsConnected = true;
                heldRow.IsOnTrack = false;
                heldRow.IsInPit = false;
                return true;
            }

            private void TouchHeldRowMetadata(NativeCarRow row)
            {
                if (row == null || string.IsNullOrWhiteSpace(row.IdentityKey))
                {
                    return;
                }

                if (_heldRowsByIdentity.TryGetValue(row.IdentityKey, out HeldOpponentRow held) && held != null && held.Row != null)
                {
                    MergeHeldRowMetadata(held.Row, row);
                }
            }

            private void PruneExpiredHeldRows(double sessionTimeSec)
            {
                if (_heldRowsByIdentity.Count == 0 || double.IsNaN(sessionTimeSec) || double.IsInfinity(sessionTimeSec))
                {
                    return;
                }

                var staleKeys = _heldRowsByIdentity
                    .Where(kv => kv.Value == null || kv.Value.Row == null || (sessionTimeSec - kv.Value.LastLiveSessionTimeSec) > BlinkRowHoldSec)
                    .Select(kv => kv.Key)
                    .ToList();
                for (int i = 0; i < staleKeys.Count; i++)
                {
                    _heldRowsByIdentity.Remove(staleKeys[i]);
                }
            }

            private static void MergeHeldRowMetadata(NativeCarRow heldRow, NativeCarRow currentRow)
            {
                if (heldRow == null || currentRow == null)
                {
                    return;
                }

                if (!string.IsNullOrWhiteSpace(currentRow.Name)) heldRow.Name = currentRow.Name;
                if (!string.IsNullOrWhiteSpace(currentRow.AbbrevName)) heldRow.AbbrevName = currentRow.AbbrevName;
                if (!string.IsNullOrWhiteSpace(currentRow.CarNumber)) heldRow.CarNumber = currentRow.CarNumber;
                if (!string.IsNullOrWhiteSpace(currentRow.ClassColor)) heldRow.ClassColor = currentRow.ClassColor;
                if (!string.IsNullOrWhiteSpace(currentRow.ClassName)) heldRow.ClassName = currentRow.ClassName;
                if (currentRow.IRating > 0) heldRow.IRating = currentRow.IRating;
                if (!string.IsNullOrWhiteSpace(currentRow.Licence)) heldRow.Licence = currentRow.Licence;
                if (!double.IsNaN(currentRow.SafetyRating) && !double.IsInfinity(currentRow.SafetyRating)) heldRow.SafetyRating = currentRow.SafetyRating;
                if (currentRow.LicLevel > 0) heldRow.LicLevel = currentRow.LicLevel;
                if (currentRow.UserID > 0) heldRow.UserID = currentRow.UserID;
                if (currentRow.TeamID > 0) heldRow.TeamID = currentRow.TeamID;
                if (currentRow.OfficialPositionInClass > 0) heldRow.OfficialPositionInClass = currentRow.OfficialPositionInClass;
                if (IsValidLapTimeSec(currentRow.BestLapSec)) heldRow.BestLapSec = currentRow.BestLapSec;
                if (IsValidLapTimeSec(currentRow.LastLapSec)) heldRow.LastLapSec = currentRow.LastLapSec;
            }

            private static NativeCarRow CloneRow(NativeCarRow row)
            {
                if (row == null)
                {
                    return null;
                }

                return new NativeCarRow
                {
                    CarIdx = row.CarIdx,
                    CarClassID = row.CarClassID,
                    IsCompetingParticipant = row.IsCompetingParticipant,
                    IdentityKey = row.IdentityKey,
                    Name = row.Name,
                    AbbrevName = row.AbbrevName,
                    CarNumber = row.CarNumber,
                    ClassColor = row.ClassColor,
                    ClassName = row.ClassName,
                    IRating = row.IRating,
                    Licence = row.Licence,
                    SafetyRating = row.SafetyRating,
                    LicLevel = row.LicLevel,
                    UserID = row.UserID,
                    TeamID = row.TeamID,
                    PositionOverall = row.PositionOverall,
                    OfficialPositionInClass = row.OfficialPositionInClass,
                    ProgressPositionInClass = row.ProgressPositionInClass,
                    EffectivePositionInClass = row.EffectivePositionInClass,
                    GapToPlayerSec = row.GapToPlayerSec,
                    IsConnected = row.IsConnected,
                    TelemetryStale = row.TelemetryStale,
                    IsOnTrack = row.IsOnTrack,
                    IsInPit = row.IsInPit,
                    Lap = row.Lap,
                    LapDistPct = row.LapDistPct,
                    HasValidLapDist = row.HasValidLapDist,
                    BestLapSec = row.BestLapSec,
                    LastLapSec = row.LastLapSec,
                    BlendedPaceSec = row.BlendedPaceSec,
                    LapsSincePit = row.LapsSincePit
                };
            }

            private sealed class HeldOpponentRow
            {
                public HeldOpponentRow(NativeCarRow row, double lastLiveSessionTimeSec)
                {
                    Row = row;
                    LastLiveSessionTimeSec = lastLiveSessionTimeSec;
                }

                public NativeCarRow Row { get; private set; }
                public double LastLiveSessionTimeSec { get; private set; }
            }

            private void PrunePitLapStateToVisibleRows()
            {
                if (_lastPitLapByCarIdx.Count == 0)
                {
                    return;
                }

                var visibleCarIdx = new HashSet<int>(_rows.Select(r => r.CarIdx));
                var stale = _lastPitLapByCarIdx.Keys.Where(k => !visibleCarIdx.Contains(k)).ToList();
                for (int i = 0; i < stale.Count; i++)
                {
                    _lastPitLapByCarIdx.Remove(stale[i]);
                }
            }

            public bool TryGetPlayerRow(out NativeCarRow player)
            {
                player = Player;
                return player != null;
            }

            public bool IsRaceContextClassMatch(NativeCarRow playerRow, NativeCarRow candidateRow)
            {
                return IsRaceContextClassMatch(playerRow, candidateRow, _raceContextClassMatchOverride, _nativeClassState);
            }

            public double GetBlendedPaceForPosition(int positionInClass)
            {
                if (positionInClass <= 0 || Player == null)
                {
                    return double.NaN;
                }

                var row = _rows.FirstOrDefault(r => IsRaceContextClassMatch(Player, r, _raceContextClassMatchOverride, _nativeClassState) && r.EffectivePositionInClass == positionInClass);
                return row != null ? row.BlendedPaceSec : double.NaN;
            }

            private static bool IsRaceContextClassMatch(NativeCarRow playerRow, NativeCarRow candidateRow, IsRaceContextClassMatch classMatchOverride, NativeClassState nativeClassState)
            {
                if (playerRow == null || candidateRow == null)
                {
                    return false;
                }

                if (classMatchOverride != null)
                {
                    return classMatchOverride(playerRow, candidateRow);
                }

                return nativeClassState != NativeClassState.Unresolved
                    && playerRow.CarClassID > 0
                    && candidateRow.CarClassID > 0
                    && candidateRow.CarClassID == playerRow.CarClassID;
            }

            public double GetPaceReferenceSec()
            {
                if (!double.IsNaN(_paceReferenceSec) && !double.IsInfinity(_paceReferenceSec) && _paceReferenceSec > 0.0)
                {
                    return _paceReferenceSec;
                }

                if (Player != null)
                {
                    if (IsValidLapTimeSec(Player.BestLapSec))
                    {
                        return Player.BestLapSec;
                    }

                    if (IsValidLapTimeSec(Player.LastLapSec))
                    {
                        return Player.LastLapSec;
                    }
                }

                return 120.0;
            }

            public NativeCarRow GetAheadSlot(int index)
            {
                return index >= 0 && index < _aheadSlots.Length ? _aheadSlots[index] : null;
            }

            public NativeCarRow GetBehindSlot(int index)
            {
                return index >= 0 && index < _behindSlots.Length ? _behindSlots[index] : null;
            }

            public bool TryGetEffectivePositionByCarIdx(int carIdx, out int positionInClass)
            {
                positionInClass = 0;
                var row = _rows.FirstOrDefault(r => r.CarIdx == carIdx);
                if (row == null || row.EffectivePositionInClass <= 0)
                {
                    return false;
                }

                positionInClass = row.EffectivePositionInClass;
                return true;
            }

            public bool TryGetComputedEffectivePositionByCarIdx(int carIdx, out int positionInClass)
            {
                positionInClass = 0;
                var row = _rows.FirstOrDefault(r => r.CarIdx == carIdx);
                if (row == null
                    || !object.ReferenceEquals(row, Player)
                    || row.CarIdx != carIdx
                    || !row.IsConnected
                    || row.TelemetryStale
                    || !row.HasValidLapDist
                    || row.ProgressPositionInClass <= 0)
                {
                    return false;
                }

                positionInClass = row.ProgressPositionInClass;
                return true;
            }

            public NativeCarRow GetClassLeaderRow(NativeCarRow player) =>
                _rows.Where(r => IsRaceContextClassMatch(player, r))
                    .OrderBy(r => r.EffectivePositionInClass <= 0 ? int.MaxValue : r.EffectivePositionInClass)
                    .FirstOrDefault();

            public double ProgressGap(NativeCarRow player, NativeCarRow row) =>
                Math.Abs(ComputeProgressDeltaLaps(player, row) * _paceReferenceSec);

            public double ComputeGapToClassLeaderSec(NativeCarRow player)
            {
                if (player == null)
                {
                    return double.NaN;
                }

                var leader = GetClassLeaderRow(player);

                if (leader == null)
                {
                    return double.NaN;
                }

                return Math.Abs(ComputeProgressDeltaLaps(player, leader) * _paceReferenceSec);
            }

            private void ApplyGapToPlayer(NativeCarRow player, NativeCarRow target)
            {
                if (player == null || target == null)
                {
                    return;
                }

                double deltaLaps = ComputeProgressDeltaLaps(player, target);
                target.GapToPlayerSec = Math.Abs(deltaLaps * _paceReferenceSec);
            }

            public static double ComputeProgressDeltaLaps(NativeCarRow left, NativeCarRow right)
            {
                if (left == null || right == null || !left.HasValidLapDist || !right.HasValidLapDist)
                {
                    return double.NaN;
                }

                return (right.Lap + right.LapDistPct) - (left.Lap + left.LapDistPct);
            }
        }

        private class PitExitPredictor
        {
            private const double OffPitRoadRefreshMinIntervalSec = 1.0;

            private readonly PitExitOutput _output;
            private bool _lastValid;
            private int _lastPredictedPos;
            private DateTime _lastPredictedLogUtc = DateTime.MinValue;
            private bool _lastPitTripActive;
            private bool _lastOnPitRoad;
            private bool _hasSnapshot;
            private PitExitSnapshot _snapshot;
            private double _lastOffPitRoadRefreshSessionTimeSec = double.NaN;
            private DateTime _lastOffPitRoadRefreshUtc = DateTime.MinValue;
            private bool _pitTripLockActive;
            private double _pitEntryProgressLaps = double.NaN;
            private double _pitLossLockedSec;
            private bool _activePitCycle;
            private double _activePitCycleStartSessionTimeSec = double.NaN;
            private double _activePitCycleStartProgressLaps = double.NaN;
            private double _activePitCycleTotalLossSec;
            private string _activePitCycleServiceModelKey = string.Empty;
            private readonly Dictionary<string, bool> _rivalPitRoadStateByIdentity = new Dictionary<string, bool>(StringComparer.Ordinal);
            private readonly HashSet<string> _rivalsEnteredPitAfterOurStart = new HashSet<string>(StringComparer.Ordinal);
            private bool _pendingSettledPitOut;
            private int _pendingSettledPitOutLap = -1;
            private double _pitExitSessionTimeSec = double.NaN;
            private double _pitExitTrackPct = double.NaN;

            public PitExitPredictor(PitExitOutput output)
            {
                _output = output;
            }

            public void Reset()
            {
                _lastValid = false;
                _lastPredictedPos = 0;
                _lastPredictedLogUtc = DateTime.MinValue;
                _lastPitTripActive = false;
                _lastOnPitRoad = false;
                _hasSnapshot = false;
                _snapshot = new PitExitSnapshot();
                _lastOffPitRoadRefreshSessionTimeSec = double.NaN;
                _lastOffPitRoadRefreshUtc = DateTime.MinValue;
                _pitTripLockActive = false;
                _pitEntryProgressLaps = double.NaN;
                _pitLossLockedSec = 0.0;
                _activePitCycle = false;
                _activePitCycleStartSessionTimeSec = double.NaN;
                _activePitCycleStartProgressLaps = double.NaN;
                _activePitCycleTotalLossSec = 0.0;
                _activePitCycleServiceModelKey = string.Empty;
                _rivalPitRoadStateByIdentity.Clear();
                _rivalsEnteredPitAfterOurStart.Clear();
                _pendingSettledPitOut = false;
                _pendingSettledPitOutLap = -1;
                _pitExitSessionTimeSec = double.NaN;
                _pitExitTrackPct = double.NaN;
                _output.Reset();
            }

            public void Update(NativeRaceModel raceModel, string playerIdentityKey, double pitLossSec, string pitServiceModelKey, bool pitTripActive, bool onPitRoad, double trackPct, int completedLaps, double sessionTimeSec, double sessionTimeRemainingSec, bool debugEnabled)
            {
                bool allowLogs = true;
                bool inFinalSuppressionWindow = !double.IsNaN(sessionTimeRemainingSec)
                    && !double.IsInfinity(sessionTimeRemainingSec)
                    && sessionTimeRemainingSec <= 120.0;

                if (inFinalSuppressionWindow && !_pendingSettledPitOut)
                {
                    return;
                }

                if (inFinalSuppressionWindow && _pendingSettledPitOut)
                {
                    _pendingSettledPitOut = false;
                    _pendingSettledPitOutLap = -1;
                    _pitExitSessionTimeSec = double.NaN;
                    _pitExitTrackPct = double.NaN;
                }

                if (!onPitRoad && !pitTripActive)
                {
                    bool hasSessionTime = !double.IsNaN(sessionTimeSec) && !double.IsInfinity(sessionTimeSec);
                    if (hasSessionTime)
                    {
                        bool timeWentBackward = !double.IsNaN(_lastOffPitRoadRefreshSessionTimeSec)
                            && sessionTimeSec < _lastOffPitRoadRefreshSessionTimeSec;
                        if (timeWentBackward)
                        {
                            _lastOffPitRoadRefreshSessionTimeSec = double.NaN;
                        }

                        if (!double.IsNaN(_lastOffPitRoadRefreshSessionTimeSec)
                            && (sessionTimeSec - _lastOffPitRoadRefreshSessionTimeSec) < OffPitRoadRefreshMinIntervalSec)
                        {
                            return;
                        }

                        _lastOffPitRoadRefreshSessionTimeSec = sessionTimeSec;
                    }
                    else
                    {
                        if (_lastOffPitRoadRefreshUtc != DateTime.MinValue
                            && (DateTime.UtcNow - _lastOffPitRoadRefreshUtc).TotalSeconds < OffPitRoadRefreshMinIntervalSec)
                        {
                            return;
                        }

                        _lastOffPitRoadRefreshUtc = DateTime.UtcNow;
                    }
                }

                if (!raceModel.TryGetPlayerRow(out var player))
                {
                    SetInvalid(allowLogs);
                    return;
                }

                var classRows = raceModel.Rows.Where(r => raceModel.IsRaceContextClassMatch(player, r) && r.IsConnected && r.HasValidLapDist && !r.TelemetryStale).ToList();
                if (classRows.Count == 0 || !player.HasValidLapDist)
                {
                    SetInvalid(allowLogs);
                    return;
                }

                double playerProgress = player.Lap + player.LapDistPct;
                double pitLoss = (pitLossSec > 0.0 && !double.IsNaN(pitLossSec) && !double.IsInfinity(pitLossSec)) ? pitLossSec : 0.0;
                string serviceModelKey = string.IsNullOrWhiteSpace(pitServiceModelKey) ? string.Empty : pitServiceModelKey;
                double paceRef = raceModel.GetPaceReferenceSec();
                bool activePitPhase = onPitRoad || pitTripActive;
                bool activePitPhaseStarted = activePitPhase && !_activePitCycle;
                bool activePitPhaseEnded = !activePitPhase && _activePitCycle;

                bool pitTripStarted = pitTripActive && !_lastPitTripActive;
                bool pitTripEnded = !pitTripActive && _lastPitTripActive;

                if (pitTripStarted)
                {
                    _pitTripLockActive = true;
                    _pitEntryProgressLaps = playerProgress;
                    _pitLossLockedSec = pitLoss;
                }
                else if (pitTripEnded)
                {
                    _pitTripLockActive = false;
                    _pitEntryProgressLaps = double.NaN;
                    _pitLossLockedSec = 0.0;
                }

                if (activePitPhaseStarted)
                {
                    _activePitCycle = true;
                    _activePitCycleStartSessionTimeSec = (!double.IsNaN(sessionTimeSec) && !double.IsInfinity(sessionTimeSec)) ? sessionTimeSec : double.NaN;
                    _activePitCycleStartProgressLaps = playerProgress;
                    _activePitCycleTotalLossSec = pitLoss;
                    _activePitCycleServiceModelKey = serviceModelKey;
                    _rivalPitRoadStateByIdentity.Clear();
                    _rivalsEnteredPitAfterOurStart.Clear();

                    for (int i = 0; i < classRows.Count; i++)
                    {
                        var row = classRows[i];
                        if (row == null
                            || string.IsNullOrWhiteSpace(row.IdentityKey)
                            || string.Equals(row.IdentityKey, playerIdentityKey, StringComparison.Ordinal))
                        {
                            continue;
                        }

                        _rivalPitRoadStateByIdentity[row.IdentityKey] = row.IsInPit;
                    }
                }
                else if (_activePitCycle && Math.Abs(pitLoss - _activePitCycleTotalLossSec) > 0.001)
                {
                    // Lower active-cycle totals are safe only when deliberate service-model inputs changed.
                    // Unchanged-key decreases are usually repair/countdown ageing, and elapsed time is
                    // already subtracted below. Higher totals still extend the countdown immediately.
                    bool serviceModelChanged = !string.IsNullOrWhiteSpace(serviceModelKey)
                        && !string.IsNullOrWhiteSpace(_activePitCycleServiceModelKey)
                        && !string.Equals(serviceModelKey, _activePitCycleServiceModelKey, StringComparison.Ordinal);
                    if ((serviceModelChanged && pitLoss > 0.001) || pitLoss > _activePitCycleTotalLossSec + 0.001)
                    {
                        _activePitCycleTotalLossSec = pitLoss;
                        _activePitCycleServiceModelKey = serviceModelKey;
                    }
                }

                if (activePitPhaseEnded)
                {
                    _activePitCycle = false;
                    _activePitCycleStartSessionTimeSec = double.NaN;
                    _activePitCycleStartProgressLaps = double.NaN;
                    _activePitCycleTotalLossSec = 0.0;
                    _activePitCycleServiceModelKey = string.Empty;
                    _rivalsEnteredPitAfterOurStart.Clear();
                }

                double playerPredictedProgressAfterPit;
                double pitLossUsed;
                if (activePitPhase && _activePitCycle)
                {
                    double elapsedSec = 0.0;
                    if (!double.IsNaN(_activePitCycleStartSessionTimeSec)
                        && !double.IsNaN(sessionTimeSec)
                        && !double.IsInfinity(sessionTimeSec)
                        && sessionTimeSec >= _activePitCycleStartSessionTimeSec)
                    {
                        elapsedSec = sessionTimeSec - _activePitCycleStartSessionTimeSec;
                    }

                    pitLossUsed = _activePitCycleTotalLossSec - elapsedSec;
                    if (double.IsNaN(pitLossUsed) || double.IsInfinity(pitLossUsed) || pitLossUsed < 0.0)
                    {
                        pitLossUsed = 0.0;
                    }

                    playerPredictedProgressAfterPit = playerProgress - (pitLossUsed / paceRef);
                }
                else
                {
                    double progressUsed = (_pitTripLockActive && !double.IsNaN(_pitEntryProgressLaps)) ? _pitEntryProgressLaps : playerProgress;
                    pitLossUsed = _pitTripLockActive ? _pitLossLockedSec : pitLoss;
                    playerPredictedProgressAfterPit = progressUsed - (pitLossUsed / paceRef);
                }

                HashSet<string> seenRivalIdentities = null;
                if (activePitPhase && _activePitCycle)
                {
                    seenRivalIdentities = new HashSet<string>(StringComparer.Ordinal);
                    foreach (var row in classRows)
                    {
                        if (string.IsNullOrWhiteSpace(row.IdentityKey) || string.Equals(row.IdentityKey, playerIdentityKey, StringComparison.Ordinal))
                        {
                            continue;
                        }

                        seenRivalIdentities.Add(row.IdentityKey);
                        bool wasOnPitRoad;
                        _rivalPitRoadStateByIdentity.TryGetValue(row.IdentityKey, out wasOnPitRoad);
                        bool enteredPitRoadNow = row.IsInPit && !wasOnPitRoad;
                        if (enteredPitRoadNow)
                        {
                            double ourStartProgress = !double.IsNaN(_activePitCycleStartProgressLaps) ? _activePitCycleStartProgressLaps : playerProgress;
                            double rivalProgress = row.Lap + row.LapDistPct;
                            if (!double.IsNaN(rivalProgress) && !double.IsInfinity(rivalProgress) && rivalProgress < ourStartProgress)
                            {
                                _rivalsEnteredPitAfterOurStart.Add(row.IdentityKey);
                            }
                        }

                        _rivalPitRoadStateByIdentity[row.IdentityKey] = row.IsInPit;
                    }

                    var staleKeys = _rivalPitRoadStateByIdentity.Keys.Where(k => !seenRivalIdentities.Contains(k)).ToList();
                    for (int i = 0; i < staleKeys.Count; i++)
                    {
                        _rivalPitRoadStateByIdentity.Remove(staleKeys[i]);
                    }
                }
                else
                {
                    _rivalPitRoadStateByIdentity.Clear();
                    _rivalsEnteredPitAfterOurStart.Clear();
                }

                int carsAheadAfterPit = 0;
                double nearestAheadDelta = double.NegativeInfinity;
                double nearestBehindDelta = double.PositiveInfinity;
                NativeCarRow nearestAhead = null;
                NativeCarRow nearestBehind = null;

                foreach (var row in classRows)
                {
                    if (string.Equals(row.IdentityKey, playerIdentityKey, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    double candidateProgress = row.Lap + row.LapDistPct;
                    double delta = candidateProgress - playerPredictedProgressAfterPit;
                    if (double.IsNaN(delta) || double.IsInfinity(delta))
                    {
                        continue;
                    }

                    bool excludeFromOnTrackThreats = activePitPhase
                        && _rivalsEnteredPitAfterOurStart.Contains(row.IdentityKey)
                        && row.IsInPit;
                    if (excludeFromOnTrackThreats)
                    {
                        continue;
                    }

                    if (delta > 0.0)
                    {
                        carsAheadAfterPit++;
                        if (delta < nearestBehindDelta)
                        {
                            nearestBehindDelta = delta;
                            nearestBehind = row;
                        }
                    }
                    else if (delta < 0.0)
                    {
                        if (delta > nearestAheadDelta)
                        {
                            nearestAheadDelta = delta;
                            nearestAhead = row;
                        }
                    }
                }

                int predictedPos = 1 + carsAheadAfterPit;

                if (nearestBehind != null)
                {
                    _output.AheadName = nearestBehind.Name ?? string.Empty;
                    _output.AheadCarNumber = nearestBehind.CarNumber ?? string.Empty;
                    _output.AheadUserID = nearestBehind.UserID > 0 ? nearestBehind.UserID : 0;
                    _output.AheadClassColor = nearestBehind.ClassColor ?? string.Empty;
                    _output.AheadGapSec = Math.Abs(nearestBehindDelta * paceRef);
                }
                else
                {
                    _output.AheadName = string.Empty;
                    _output.AheadCarNumber = string.Empty;
                    _output.AheadUserID = 0;
                    _output.AheadClassColor = string.Empty;
                    _output.AheadGapSec = 0.0;
                }

                if (nearestAhead != null)
                {
                    _output.BehindName = nearestAhead.Name ?? string.Empty;
                    _output.BehindCarNumber = nearestAhead.CarNumber ?? string.Empty;
                    _output.BehindUserID = nearestAhead.UserID > 0 ? nearestAhead.UserID : 0;
                    _output.BehindClassColor = nearestAhead.ClassColor ?? string.Empty;
                    _output.BehindGapSec = Math.Abs(nearestAheadDelta * paceRef);
                }
                else
                {
                    _output.BehindName = string.Empty;
                    _output.BehindCarNumber = string.Empty;
                    _output.BehindUserID = 0;
                    _output.BehindClassColor = string.Empty;
                    _output.BehindGapSec = 0.0;
                }

                _output.Valid = true;
                _output.PredictedPositionInClass = predictedPos;
                _output.CarsAheadAfterPitCount = carsAheadAfterPit;
                _output.RemainingCountdownSec = (activePitPhase && _activePitCycle) ? pitLossUsed : 0.0;
                _output.ActivePitCycle = activePitPhase && _activePitCycle;
                _output.Summary = "PitExit: P" + predictedPos.ToString(CultureInfo.InvariantCulture) + " after stop (A=" +
                    (string.IsNullOrWhiteSpace(_output.AheadCarNumber) ? "-" : _output.AheadCarNumber + "+" + _output.AheadGapSec.ToString("F1", CultureInfo.InvariantCulture) + "s") +
                    ", B=" +
                    (string.IsNullOrWhiteSpace(_output.BehindCarNumber) ? "-" : _output.BehindCarNumber + "+" + _output.BehindGapSec.ToString("F1", CultureInfo.InvariantCulture) + "s") +
                    ", loss=" + pitLossUsed.ToString("F1", CultureInfo.InvariantCulture) + "s)";

                _snapshot = new PitExitSnapshot
                {
                    Valid = true,
                    PlayerIdentityKey = playerIdentityKey,
                    PlayerPositionInClass = player.EffectivePositionInClass,
                    PlayerPositionOverall = player.PositionOverall,
                    PlayerGapToLeader = double.NaN,
                    PitLossSec = pitLoss,
                    PredictedPositionInClass = predictedPos,
                    CarsAheadAfterPit = carsAheadAfterPit,
                    RemainingCountdownSec = _output.RemainingCountdownSec,
                    ActivePitCycle = _output.ActivePitCycle,
                    AheadName = _output.AheadName,
                    AheadCarNumber = _output.AheadCarNumber,
                    AheadUserID = _output.AheadUserID,
                    AheadClassColor = _output.AheadClassColor,
                    AheadGapSec = _output.AheadGapSec,
                    BehindName = _output.BehindName,
                    BehindCarNumber = _output.BehindCarNumber,
                    BehindUserID = _output.BehindUserID,
                    BehindClassColor = _output.BehindClassColor,
                    BehindGapSec = _output.BehindGapSec,
                    GapToLeaderLiveSec = double.NaN,
                    GapToLeaderUsedSec = double.NaN,
                    PitEntryGapToLeaderSec = _pitEntryProgressLaps,
                    PitLossLiveSec = pitLoss,
                    PitLossUsedSec = pitLossUsed,
                    PredGapAfterPitSec = playerPredictedProgressAfterPit,
                    PitTripLockActive = _pitTripLockActive
                };
                _hasSnapshot = true;

                if (_output.Valid != _lastValid)
                {
                    SimHub.Logging.Current.Info("[LalaPlugin:PitExit] Predictor valid -> true (pitLoss=" + pitLoss.ToString("F1", CultureInfo.InvariantCulture) + "s)");
                }
                else if (_output.Valid && predictedPos != _lastPredictedPos && debugEnabled)
                {
                    bool largeChange = Math.Abs(predictedPos - _lastPredictedPos) >= 2;
                    bool timeElapsed = (DateTime.UtcNow - _lastPredictedLogUtc).TotalSeconds >= 2.0;
                    bool pitTripChanged = pitTripActive != _lastPitTripActive;
                    bool onPitRoadChanged = onPitRoad != _lastOnPitRoad;

                    if (largeChange || timeElapsed || pitTripChanged || onPitRoadChanged)
                    {
                        SimHub.Logging.Current.Info("[LalaPlugin:PitExit] Predicted class position changed -> P" + predictedPos.ToString(CultureInfo.InvariantCulture) + " (ahead=" + carsAheadAfterPit.ToString(CultureInfo.InvariantCulture) + ")");
                        _lastPredictedLogUtc = DateTime.UtcNow;
                    }
                }

                _lastValid = _output.Valid;
                _lastPredictedPos = predictedPos;
                _lastPitTripActive = pitTripActive;
                _lastOnPitRoad = onPitRoad;
            }

            public bool TryGetSnapshot(out PitExitSnapshot snapshot)
            {
                snapshot = _snapshot;
                return _hasSnapshot;
            }

            public void NotifyPitExitLine(int completedLaps, double sessionTimeSec, double trackPct)
            {
                _pendingSettledPitOut = true;
                _pendingSettledPitOutLap = completedLaps;
                _pitExitSessionTimeSec = sessionTimeSec;
                _pitExitTrackPct = trackPct;
            }

            public bool TryBuildMathAudit(NativeRaceModel raceModel, out string auditLine)
            {
                auditLine = null;
                if (!_hasSnapshot || !raceModel.TryGetPlayerRow(out var player))
                {
                    return false;
                }

                auditLine = "Math audit: native progress model active (playerProgressLock=" +
                    (_pitTripLockActive && !double.IsNaN(_pitEntryProgressLaps)
                        ? _pitEntryProgressLaps.ToString("F3", CultureInfo.InvariantCulture)
                        : "off") +
                    ", pitLossUsed=" + _snapshot.PitLossUsedSec.ToString("F1", CultureInfo.InvariantCulture) + "s)";
                return true;
            }

            private void SetInvalid(bool allowLogs)
            {
                if (_lastValid && allowLogs)
                {
                    SimHub.Logging.Current.Info("[LalaPlugin:PitExit] Predictor valid -> false");
                }

                _output.Reset();
                _lastValid = false;
                _lastPredictedPos = 0;
                _hasSnapshot = false;
            }
        }

        private class EntityCache
        {
            private readonly Dictionary<string, OpponentEntity> _entities = new Dictionary<string, OpponentEntity>();
            public int Count => _entities.Count;
            public void Clear() { _entities.Clear(); }

            public OpponentEntity Touch(string identityKey, string name, string carNumber, string classColor)
            {
                if (string.IsNullOrWhiteSpace(identityKey)) return null;
                if (!_entities.TryGetValue(identityKey, out var entity))
                {
                    entity = new OpponentEntity(identityKey);
                    _entities[identityKey] = entity;
                }

                entity.UpdateMetadata(name, carNumber, classColor);
                return entity;
            }
        }

        private class OpponentEntity
        {
            private const int PaceWindowSize = 5;
            private readonly double[] _recentLaps = new double[PaceWindowSize];
            private int _lapCount;
            private int _lapIndex;

            public OpponentEntity(string identityKey)
            {
                IdentityKey = identityKey;
            }

            public string IdentityKey { get; private set; }
            public string Name { get; private set; } = string.Empty;
            public string CarNumber { get; private set; } = string.Empty;
            public string ClassColor { get; private set; } = string.Empty;
            public double BestLapSec { get; private set; } = double.NaN;

            public void UpdateMetadata(string name, string carNumber, string classColor)
            {
                if (!string.IsNullOrWhiteSpace(name)) Name = name;
                if (!string.IsNullOrWhiteSpace(carNumber)) CarNumber = carNumber;
                if (!string.IsNullOrWhiteSpace(classColor)) ClassColor = classColor;
            }

            public void IngestLapTimes(double lastLapSec, double bestLapSec, bool isInPit)
            {
                if (!double.IsNaN(bestLapSec) && !double.IsInfinity(bestLapSec) && bestLapSec > 0.0 && bestLapSec < 10000.0)
                {
                    if (double.IsNaN(BestLapSec) || bestLapSec < BestLapSec)
                    {
                        BestLapSec = bestLapSec;
                    }
                }

                if (isInPit || double.IsNaN(lastLapSec) || double.IsInfinity(lastLapSec) || lastLapSec <= 0.0 || lastLapSec >= 10000.0)
                {
                    return;
                }

                _recentLaps[_lapIndex] = lastLapSec;
                _lapIndex = (_lapIndex + 1) % PaceWindowSize;
                if (_lapCount < PaceWindowSize) _lapCount++;
            }

            public double GetBlendedPaceSec()
            {
                double recent = GetRecentAverage();
                bool hasRecent = !double.IsNaN(recent) && recent > 0.0;
                bool hasBest = !double.IsNaN(BestLapSec) && BestLapSec > 0.0;
                double bestAdjusted = hasBest ? BestLapSec * 1.01 : double.NaN;

                if (hasRecent && hasBest) return (0.70 * recent) + (0.30 * bestAdjusted);
                if (hasRecent) return recent;
                if (hasBest) return bestAdjusted;
                return double.NaN;
            }

            private double GetRecentAverage()
            {
                if (_lapCount == 0) return double.NaN;
                double sum = 0.0;
                for (int i = 0; i < _lapCount; i++) sum += _recentLaps[i];
                return sum / _lapCount;
            }
        }

        public class NativeCarRow
        {
            public int CarIdx;
            public int CarClassID;
            public string CarClassName;
            public bool IsCompetingParticipant;
            public string IdentityKey;
            public string Name;
            public string AbbrevName;
            public string CarNumber;
            public string ClassColor;
            public string ClassName;
            public int IRating;
            public string Licence;
            public double SafetyRating;
            public int LicLevel;
            public int UserID;
            public int TeamID;
            public int PositionOverall;
            public int OfficialPositionInClass;
            public int ProgressPositionInClass;
            public int EffectivePositionInClass;
            public double GapToPlayerSec;
            public bool IsConnected;
            public bool TelemetryStale;
            public bool IsOnTrack;
            public bool IsInPit;
            public int Lap;
            public double LapDistPct;
            public bool HasValidLapDist;
            public double BestLapSec;
            public double LastLapSec;
            public double BlendedPaceSec;
            public int LapsSincePit;
        }

        public class OpponentOutputs
        {
            public OpponentOutputs()
            {
                PitExit = new PitExitOutput();
            }

            private readonly OpponentTargetOutput[] _aheadSlots =
            {
                new OpponentTargetOutput(), new OpponentTargetOutput(), new OpponentTargetOutput(), new OpponentTargetOutput(), new OpponentTargetOutput()
            };
            private readonly OpponentTargetOutput[] _behindSlots =
            {
                new OpponentTargetOutput(), new OpponentTargetOutput(), new OpponentTargetOutput(), new OpponentTargetOutput(), new OpponentTargetOutput()
            };

            public OpponentTargetOutput Ahead1 => _aheadSlots[0];
            public OpponentTargetOutput Ahead2 => _aheadSlots[1];
            public OpponentTargetOutput Ahead3 => _aheadSlots[2];
            public OpponentTargetOutput Ahead4 => _aheadSlots[3];
            public OpponentTargetOutput Ahead5 => _aheadSlots[4];
            public OpponentTargetOutput Behind1 => _behindSlots[0];
            public OpponentTargetOutput Behind2 => _behindSlots[1];
            public OpponentTargetOutput Behind3 => _behindSlots[2];
            public OpponentTargetOutput Behind4 => _behindSlots[3];
            public OpponentTargetOutput Behind5 => _behindSlots[4];
            public OpponentTargetOutput Leader { get; } = new OpponentTargetOutput();
            public OpponentTargetOutput P2 { get; } = new OpponentTargetOutput();
            public PitExitOutput PitExit { get; }
            public string SummaryAhead { get; set; } = string.Empty;
            public string SummaryBehind { get; set; } = string.Empty;
            public string SummaryAhead1 { get; set; } = string.Empty;
            public string SummaryAhead2 { get; set; } = string.Empty;
            public string SummaryAhead3 { get; set; } = string.Empty;
            public string SummaryAhead4 { get; set; } = string.Empty;
            public string SummaryAhead5 { get; set; } = string.Empty;
            public string SummaryBehind1 { get; set; } = string.Empty;
            public string SummaryBehind2 { get; set; } = string.Empty;
            public string SummaryBehind3 { get; set; } = string.Empty;
            public string SummaryBehind4 { get; set; } = string.Empty;
            public string SummaryBehind5 { get; set; } = string.Empty;
            public double LeaderBlendedPaceSec { get; set; } = double.NaN;
            public double P2BlendedPaceSec { get; set; } = double.NaN;

            public OpponentTargetOutput GetAheadSlot(int index) => index >= 0 && index < _aheadSlots.Length ? _aheadSlots[index] : null;
            public OpponentTargetOutput GetBehindSlot(int index) => index >= 0 && index < _behindSlots.Length ? _behindSlots[index] : null;

            public void Reset()
            {
                for (int i = 0; i < _aheadSlots.Length; i++) _aheadSlots[i].Reset();
                for (int i = 0; i < _behindSlots.Length; i++) _behindSlots[i].Reset();
                Leader.Reset();
                P2.Reset();
                PitExit.Reset();
                SummaryAhead = string.Empty;
                SummaryBehind = string.Empty;
                SummaryAhead1 = string.Empty;
                SummaryAhead2 = string.Empty;
                SummaryAhead3 = string.Empty;
                SummaryAhead4 = string.Empty;
                SummaryAhead5 = string.Empty;
                SummaryBehind1 = string.Empty;
                SummaryBehind2 = string.Empty;
                SummaryBehind3 = string.Empty;
                SummaryBehind4 = string.Empty;
                SummaryBehind5 = string.Empty;
                LeaderBlendedPaceSec = double.NaN;
                P2BlendedPaceSec = double.NaN;
            }
        }

        public class OpponentSummaries
        {
            public string Ahead { get; set; } = string.Empty;
            public string Behind { get; set; } = string.Empty;
            public string Ahead1 { get; set; } = string.Empty;
            public string Ahead2 { get; set; } = string.Empty;
            public string Ahead3 { get; set; } = string.Empty;
            public string Ahead4 { get; set; } = string.Empty;
            public string Ahead5 { get; set; } = string.Empty;
            public string Behind1 { get; set; } = string.Empty;
            public string Behind2 { get; set; } = string.Empty;
            public string Behind3 { get; set; } = string.Empty;
            public string Behind4 { get; set; } = string.Empty;
            public string Behind5 { get; set; } = string.Empty;
        }

        public class OpponentTargetOutput
        {
            public int CarIdx { get; set; } = -1;
            public string Name { get; set; } = string.Empty;
            public string AbbrevName { get; set; } = string.Empty;
            public string CarNumber { get; set; } = string.Empty;
            public string ClassName { get; set; } = string.Empty;
            public string ClassColor { get; set; } = string.Empty;
            public string ClassColorHex { get; set; } = string.Empty;
            public bool IsValid { get; set; }
            public bool IsOnTrack { get; set; }
            public bool IsOnPitRoad { get; set; }
            public int PositionInClass { get; set; }
            public string LastLap { get; set; } = string.Empty;
            public double LastLapTimeSec { get; set; } = double.NaN;
            public string BestLap { get; set; } = string.Empty;
            public double BestLapTimeSec { get; set; } = double.NaN;
            public int LapsSincePit { get; set; } = -1;
            public int IRating { get; set; } = 0;
            public double SafetyRating { get; set; } = double.NaN;
            public string Licence { get; set; } = string.Empty;
            public int LicLevel { get; set; } = 0;
            public int UserID { get; set; } = 0;
            public int TeamID { get; set; } = 0;
            public bool IsFriend { get; set; }
            public bool IsTeammate { get; set; }
            public bool IsBad { get; set; }
            public double GapRelativeSec { get; set; } = 0.0;
            public double GapTrackSec { get; set; } = 0.0;
            public double GapToPlayerSec { get; set; } = 0.0;
            public double BlendedPaceSec { get; set; } = double.NaN;
            public double PaceDeltaSecPerLap { get; set; } = double.NaN;
            public double LapsToFight { get; set; } = double.NaN;

            public void Reset()
            {
                CarIdx = -1;
                Name = string.Empty;
                AbbrevName = string.Empty;
                CarNumber = string.Empty;
                ClassName = string.Empty;
                ClassColor = string.Empty;
                ClassColorHex = string.Empty;
                IsValid = false;
                IsOnTrack = false;
                IsOnPitRoad = false;
                PositionInClass = 0;
                LastLap = string.Empty;
                LastLapTimeSec = double.NaN;
                BestLap = string.Empty;
                BestLapTimeSec = double.NaN;
                LapsSincePit = -1;
                IRating = 0;
                SafetyRating = double.NaN;
                Licence = string.Empty;
                LicLevel = 0;
                UserID = 0;
                TeamID = 0;
                IsFriend = false;
                IsTeammate = false;
                IsBad = false;
                GapRelativeSec = 0.0;
                GapTrackSec = 0.0;
                GapToPlayerSec = 0.0;
                BlendedPaceSec = double.NaN;
                PaceDeltaSecPerLap = double.NaN;
                LapsToFight = double.NaN;
            }
        }

        public class PitExitSnapshot
        {
            public bool Valid { get; set; }
            public string PlayerIdentityKey { get; set; }
            public int PlayerPositionInClass { get; set; }
            public int PlayerPositionOverall { get; set; }
            public double PlayerGapToLeader { get; set; }
            public double PitLossSec { get; set; }
            public double GapToLeaderLiveSec { get; set; }
            public double GapToLeaderUsedSec { get; set; }
            public double PitEntryGapToLeaderSec { get; set; }
            public double PitLossLiveSec { get; set; }
            public double PitLossUsedSec { get; set; }
            public double PredGapAfterPitSec { get; set; }
            public bool PitTripLockActive { get; set; }
            public int PredictedPositionInClass { get; set; }
            public int CarsAheadAfterPit { get; set; }
            public double RemainingCountdownSec { get; set; }
            public bool ActivePitCycle { get; set; }
            public string AheadName { get; set; } = string.Empty;
            public string AheadCarNumber { get; set; } = string.Empty;
            public int AheadUserID { get; set; }
            public string AheadClassColor { get; set; } = string.Empty;
            public double AheadGapSec { get; set; }
            public string BehindName { get; set; } = string.Empty;
            public string BehindCarNumber { get; set; } = string.Empty;
            public int BehindUserID { get; set; }
            public string BehindClassColor { get; set; } = string.Empty;
            public double BehindGapSec { get; set; }
        }

        public class PitExitOutput
        {
            public bool Valid { get; set; }
            public int PredictedPositionInClass { get; set; }
            public int CarsAheadAfterPitCount { get; set; }
            public double RemainingCountdownSec { get; set; }
            public bool ActivePitCycle { get; set; }
            public string Summary { get; set; } = string.Empty;
            public string AheadName { get; set; } = string.Empty;
            public string AheadCarNumber { get; set; } = string.Empty;
            public int AheadUserID { get; set; }
            public string AheadClassColor { get; set; } = string.Empty;
            public double AheadGapSec { get; set; }
            public string BehindName { get; set; } = string.Empty;
            public string BehindCarNumber { get; set; } = string.Empty;
            public int BehindUserID { get; set; }
            public string BehindClassColor { get; set; } = string.Empty;
            public double BehindGapSec { get; set; }

            public void Reset()
            {
                Valid = false;
                PredictedPositionInClass = 0;
                CarsAheadAfterPitCount = 0;
                RemainingCountdownSec = 0.0;
                ActivePitCycle = false;
                Summary = string.Empty;
                AheadName = string.Empty;
                AheadCarNumber = string.Empty;
                AheadUserID = 0;
                AheadClassColor = string.Empty;
                AheadGapSec = 0.0;
                BehindName = string.Empty;
                BehindCarNumber = string.Empty;
                BehindUserID = 0;
                BehindClassColor = string.Empty;
                BehindGapSec = 0.0;
            }
        }
    }
}
