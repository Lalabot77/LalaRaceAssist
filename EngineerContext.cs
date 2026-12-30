using System;
using System.Diagnostics;
using System.Globalization;

namespace LaunchPlugin
{
    // One immutable-by-convention publication per host frame. No driver references or writes.
    internal sealed class EngineerFrame
    {
        internal string Event, Entry, Number, Driver, Status = "Offline";
        internal int? Team, Local, Active, Player, Camera, DriverIndex;
        internal bool? TeamRace, Replay, SimulatorPlayback, Driving, Spectating;
        internal string HostMode, CallbackMode, ManagerMode;
        internal string Car, TrackKey, TrackLabel;
        internal bool? LegacyReplay, GamePlayback, CallbackReplay;
        internal bool CommandHostVerified, ObservationBlocked, IdentityAvailable;
        internal int? SessionId, SubSessionId;
        internal bool Transient => SessionId == 0 || SubSessionId == 0;
        internal bool NewObservation;
        internal int Generation;
        internal int TimingEpoch;
        internal int? ResultLap;
        internal double? ResultSeconds;
        internal double? Time;
        internal long Received;
        internal int? Rank, LastRank;
        internal string RankState => !Fresh ? "Unavailable" :
            Rank > 0 ? "Current" : LastRank > 0 ? "Held" : "Unavailable";
        internal int? SessionState;
        internal bool ObserverFuelUnavailable => !(SessionState < 4) && (Spectating == true ||
            (TeamRace == true && (Driving != true || !Fresh)));
        internal bool Bound => Entry != null;
        internal double Age => (Stopwatch.GetTimestamp() - Received) / (double)Stopwatch.Frequency;
        internal bool Fresh => Bound && Age < 2;
    }

    internal sealed class EngineerContext
    {
        internal const string T = "DataCorePlugin.GameRawData.Telemetry.";
        internal const string Y = "DataCorePlugin.GameRawData.SessionData.";
        internal const string G = "DataCorePlugin.GameData.";
        private const string D = Y + "DriverInfo.";
        private static readonly string[] Slots = BuildSlots();
        private static string[] BuildSlots()
        {
            var paths = new string[64];
            for (int i = 0; i < paths.Length; i++)
                paths[i] = D + "Drivers" + (i + 1).ToString("00", CultureInfo.InvariantCulture) + ".CarIdx";
            return paths;
        }

        private string _event, _entry;
        private double? _last;
        private long _advanced, _received;
        private bool? _replay;
        internal Func<long> Timestamp = Stopwatch.GetTimestamp;
        private int? _lastRank;
        private int _generation;
        private readonly LapPublication _results = new LapPublication();
        internal volatile EngineerFrame Current = new EngineerFrame();

        internal static int? Integer(object value)
        {
            int n;
            return int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Integer,
                CultureInfo.InvariantCulture, out n) ? n : (int?)null;
        }
        internal static double? Numeric(object value)
        {
            // A .NET Framework G15 string round trip can put the same frame
            // just behind the exact timestamp used by Opponents.
            if (value is double d) return double.IsNaN(d) || double.IsInfinity(d) ? (double?)null : d;
            if (value is float f) return float.IsNaN(f) || float.IsInfinity(f) ? (double?)null : f;
            double n;
            return double.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Float,
                CultureInfo.InvariantCulture, out n) && !double.IsInfinity(n) && !double.IsNaN(n) ? n : (double?)null;
        }
        internal static bool? Flag(object value)
        {
            bool b;
            if (bool.TryParse(Convert.ToString(value), out b)) return b;
            var n = Integer(value);
            return n == 1 ? true : n == 0 ? false : (bool?)null;
        }
        private static string Label(object value)
        {
            var name = Convert.ToString(value)?.Trim();
            return string.IsNullOrEmpty(name) || name.Equals("unknown", StringComparison.OrdinalIgnoreCase) ? null : name;
        }

        private static int? Slot(object value)
        {
            var n = Integer(value);
            return n >= 0 && n < 64 ? n : null;
        }

        // A DataCore mode classifies the observation. Commands also need independent
        // SDK evidence from this callback and the active manager, never a text-only grant.
        internal struct HostEvidence
        {
            internal string CallbackMode, ManagerMode;
            internal bool? CallbackReplay;
            internal bool CommandClear;
        }

        internal void Update(Func<string, object> read, HostEvidence? host = null)
        {
            var f = new EngineerFrame { Received = Timestamp() };
            try
            {
                if (read == null)
                {
                    _event = _entry = null;
                    _last = null;
                }
                else f.Status = Resolve(f, read, host);
            }
            catch (Exception)
            {
                // A missing SimHub source must never interrupt driver updates.
                f = new EngineerFrame { Status = "Source error", Received = f.Received };
            }
            // A broken source cannot join two anonymous observations.
            if (f.Event == null && (Current.Transient || f.Transient)) _event = null;
            f.Generation = _generation;
            // Result evidence is optional. A missing timing source must never change
            // frame identity, host classification or driver/command permissions.
            try { _results.Observe(f, read); }
            catch (Exception) { _results.Clear(); }
            Current = f;
        }

        private string Resolve(EngineerFrame f, Func<string, object> read, HostEvidence? host)
        {
            // Use the same normalized identity for scope, profile focus and LIVE presentation.
            f.Car = Label(read(G + "CarModel"));
            f.TrackKey = Label(read(G + "TrackCode"));
            f.TrackLabel = Label(read(G + "TrackNameWithConfig")) ?? Label(read(G + "TrackName")) ?? f.TrackKey;
            f.TrackKey = f.TrackKey ?? f.TrackLabel;
            f.Player = Slot(read(T + "PlayerCarIdx"));
            f.Camera = Slot(read(T + "CamCarIdx"));
            f.DriverIndex = Slot(read(D + "DriverCarIdx"));
            f.Local = Integer(read(D + "DriverUserID"));
            f.TeamRace = Flag(read(Y + "WeekendInfo.TeamRacing"));
            f.Spectating = Flag(read(G + "Spectating"));
            object mode = read(G + "ReplayMode");
            string text = (mode as string)?.Trim();
            f.HostMode = text;
            f.CallbackMode = host?.CallbackMode;
            f.ManagerMode = host?.ManagerMode;
            f.CallbackReplay = host?.CallbackReplay;
            object legacy = read(G + "IsReplay");
            f.LegacyReplay = Flag(legacy);
            f.GamePlayback = Flag(read(G + "IsGameReplay"));
            f.SimulatorPlayback = Flag(read(T + "IsReplayPlaying"));

            bool playback = string.Equals(text, "Replay", StringComparison.OrdinalIgnoreCase) ||
                Flag(mode) == true || (Integer(mode) ?? 0) != 0;
            bool connected = text == "Live" || text == "Record";
            bool sdkMatches = !host.HasValue ||
                (f.CallbackMode == text && f.ManagerMode == text && f.CallbackReplay == playback);
            if (playback || f.LegacyReplay == true)
            {
                f.Replay = true;
                // Never treat a transition or contrary live/legacy signal as a usable replay.
                f.IdentityAvailable = sdkMatches && playback;
                f.ObservationBlocked = !f.IdentityAvailable || f.SimulatorPlayback != false || f.GamePlayback != false;
            }
            else if (connected && sdkMatches && (legacy == null || f.LegacyReplay == false))
            {
                f.Replay = false;
                f.IdentityAvailable = true;
                // IsGameReplay is a separate veto, never a substitute for the host mode.
                f.ObservationBlocked = f.SimulatorPlayback != false || f.GamePlayback != false;
                f.CommandHostVerified = !f.ObservationBlocked && host?.CommandClear == true;
            }
            else f.ObservationBlocked = true;
            f.SessionState = Integer(read(T + "SessionState"));
            f.Time = Numeric(read(T + "SessionTime"));
            f.SessionId = Integer(read(Y + "WeekendInfo.SessionID"));
            f.SubSessionId = Integer(read(Y + "WeekendInfo.SubSessionID"));
            var session = Integer(read(T + "SessionNum"));
            if (!(f.SessionId >= 0 && f.SubSessionId >= 0 && session >= 0 && f.Time >= 0 &&
                f.TeamRace.HasValue && f.IdentityAvailable)) return "Missing session";

            // A zero ID is real data, but offers no durable ownership. Use the existing
            // generation to delimit one continuous observation, including a pre-grid menu.
            string scope = (f.Replay.Value ? "replay-" : "live-") + f.SubSessionId + "-" + session +
                (f.TeamRace.Value ? "-team" : "-solo");
            bool discontinuity = f.Time < _last || f.Time - _last > 5 ||
                (Current.SessionId.HasValue && Current.SessionId != f.SessionId);
            if (f.Transient)
            {
                scope += "|" + f.SessionId + "|" + f.Player + "|" + f.Local + "|" + f.Car + "|" + f.TrackKey;
                discontinuity |= f.Received - _received >= 2 * Stopwatch.Frequency ||
                    (_advanced != 0 && f.Time != _last && f.Received - _advanced >= 2 * Stopwatch.Frequency) ||
                    (Current.SessionState >= 4 && f.SessionState < 4);
            }
            _received = f.Received;
            f.NewObservation = _replay != f.Replay ||
                (f.Transient && (_event != scope || discontinuity)) ||
                (f.Replay == true && _event == null);
            _replay = f.Replay;
            if (_event != scope || discontinuity)
            {
                _advanced = 0;
                _generation++;
                _entry = null;
                _lastRank = null;
                _event = scope;
            }
            f.Event = f.Transient ? "temporary-" + _generation : scope;
            if (f.Time != _last || _advanced == 0) _advanced = f.Received;
            f.Received = _advanced;
            _last = f.Time;
            if (f.ObservationBlocked) return "Playback or unverified host";
            if (!f.Player.HasValue || (f.DriverIndex.HasValue && f.Player != f.DriverIndex))
                return "Unconfirmed player";
            if (f.Player == Integer(read(D + "PaceCarIdx"))) return "Pace car";

            string row = null;
            foreach (string path in Slots)
            {
                if (Slot(read(path)) != f.Player) continue;
                if (row != null) return "Ambiguous roster";
                row = path.Substring(0, path.Length - 6);
            }
            if (row == null) return "Missing roster";
            f.Team = Integer(read(row + "TeamID"));
            f.Active = Integer(read(row + "UserID"));
            f.Number = Convert.ToString(read(row + "CarNumber")).Trim();
            f.Driver = Convert.ToString(read(row + "UserName"));
            var id = f.TeamRace.Value ? f.Team : f.Active;
            if (!(id > 0) || f.Number.Length == 0) return "Missing identity";
            var key = id + "-" + f.Number;
            if (_entry != null && _entry != key) return "Entry conflict";
            _entry = f.Entry = key;
            var ranks = read(T + "CarIdxClassPosition") as Array;
            if (ranks != null && ranks.Rank == 1 && f.Player.Value < ranks.Length)
            {
                var rank = Integer(ranks.GetValue(f.Player.Value));
                if (rank > 0) f.Rank = _lastRank = rank;
            }
            f.LastRank = _lastRank;
            if (f.Spectating == true || (f.Local > 0 && f.Active > 0 && f.Active != f.Local))
                f.Driving = false;
            else if (f.Spectating == false && f.Local > 0 && f.Active == f.Local)
            {
                var track = Flag(read(T + "IsOnTrack"));
                var car = Flag(read(T + "IsOnTrackCar"));
                if (track.HasValue && car.HasValue) f.Driving = track.Value && car.Value;
            }
            return f.Driving == true ? "Driving" : f.Driving == false ? "Not driving" : "Role unknown";
        }

        internal void Register(Action<string, Func<object>> attach)
        {
            attach("RE.Event", () => Current.Event ?? "");
            attach("RE.Generation", () => Current.Generation);
            attach("RE.Entry", () => Current.Entry ?? "");
            attach("RE.TeamID", () => Current.Team ?? -1);
            attach("RE.CarNumber", () => Current.Number ?? "");
            attach("RE.Driver", () =>
            {
                var frame = Current;
                return frame.Fresh && frame.Active > 0 ? frame.Driver ?? "" : "";
            });
            attach("RE.LocalUserID", () => Current.Local ?? -1);
            attach("RE.ActiveUserID", () => Current.Active ?? -1);
            attach("RE.PlayerCarIdx", () => Current.Player ?? -1);
            attach("RE.DriverCarIdx", () => Current.DriverIndex ?? -1);
            attach("RE.CameraCarIdx", () => Current.Camera ?? -1);
            attach("RE.Status", () => Current.Status);
            attach("RE.ClassRank", () => Current.Fresh ? Current.Rank ?? -1 : -1);
            attach("RE.LastClassRank", () => Current.LastRank ?? -1);
            attach("RE.ClassRankState", () => Current.RankState);
            attach("RE.Valid", () => Current.Fresh);
            attach("RE.Driving", () => Current.Fresh && Current.Driving == true);
            attach("RE.RoleKnown", () => Current.Fresh && Current.Driving.HasValue);
            attach("RE.FrameAgeSec", () => Current.Received == 0 ? -1 : Current.Age);
        }
    }

    // Correlates simulator publications only. It cannot admit a crossing, grant
    // eligibility or cause a write. Consumers still own their physical lap edges.
    internal sealed class LapPublication
    {
        private EngineerFrame _prior;
        private int _epoch;
        private int? _originLap, _completed;
        private double _origin, _line;
        private double? _published;
        internal const double Window = 3.0;

        internal static bool MatchesSectors(double seconds, double?[] values)
        {
            if (values == null || values.Length != 6) return false;
            double sum = 0;
            foreach (var value in values)
            {
                if (!(value > 0)) return false;
                sum += value.Value;
            }
            // Six individually rounded milliseconds and the rounded lap.
            return Math.Abs(sum - seconds) <= 0.0035;
        }

        internal void Clear()
        {
            if (_prior != null) ++_epoch;
            _prior = null;
            _originLap = _completed = null;
            _published = null;
        }

        internal void Observe(EngineerFrame frame, Func<string, object> read)
        {
            if (!frame.Fresh || !frame.Time.HasValue || !(frame.Active > 0) ||
                frame.ObservationBlocked || frame.SimulatorPlayback == true || read == null)
            {
                Clear();
                return;
            }
            const string t = EngineerContext.T;
            int? lap = EngineerContext.Integer(read(t + "LapCompleted"));
            double? elapsed = EngineerContext.Numeric(read(t + "LapCurrentLapTime"));
            if (!(lap >= 0) || !(elapsed >= 0)) { Clear(); return; }
            double now = frame.Time.Value;
            if (_prior != null && (_prior.Generation != frame.Generation || _prior.Entry != frame.Entry ||
                _prior.Player != frame.Player || _prior.Active != frame.Active || _prior.Local != frame.Local ||
                _prior.Replay != frame.Replay || _prior.Event != frame.Event ||
                (_prior.SessionState >= 4 && frame.SessionState < 4) ||
                now < _prior.Time || now - _prior.Time > 2 ||
                frame.Received - _prior.Received >= 2 * Stopwatch.Frequency ||
                lap < _completed || lap > _completed + 1))
                Clear();
            _prior = frame;
            frame.TimingEpoch = _epoch;
            if (_completed != lap)
            {
                _completed = lap;
                _line = now;
                _published = null;
            }

            // The old lap clock keeps running across the line until scoring updates.
            // Two consecutive start origins establish the time independently of
            // whether the last-lap field changed (equal consecutive laps are valid).
            double origin = now - elapsed.Value;
            if (!_published.HasValue && _originLap == lap - 1 && now - _line <= Window &&
                elapsed <= Window && Math.Abs(origin - _line) <= 2.1)
            {
                double? last = EngineerContext.Numeric(read(t + "LapLastLapTime"));
                if (last > 0 && last < 900 && Math.Abs(origin - _origin - last.Value) <= 0.0005)
                {
                    // Player-indexed channels can lag their scalar counterparts.
                    // An explicit disagreement must settle inside the same window.
                    object Indexed(string key)
                    {
                        var array = read(t + key) as Array;
                        return array != null && array.Rank == 1 && frame.Player >= 0 && frame.Player < array.Length
                            ? array.GetValue(frame.Player.Value) : null;
                    }
                    var count = EngineerContext.Integer(Indexed("CarIdxLapCompleted"));
                    var indexed = EngineerContext.Numeric(Indexed("CarIdxLastLapTime"));
                    if ((!count.HasValue || count == lap) &&
                        (!indexed.HasValue || Math.Abs(indexed.Value - last.Value) <= 0.0005))
                        _published = last;
                }
            }
            if (_published.HasValue)
            {
                frame.ResultLap = lap;
                frame.ResultSeconds = _published;
            }
            // Never overwrite the previous origin with an unreset clock during
            // the scoring window. Late or missing results simply expire.
            if (elapsed > Window && now - _line > Window)
            {
                _origin = origin;
                _originLap = lap;
            }
        }
    }

}
