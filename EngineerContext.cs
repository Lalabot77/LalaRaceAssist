using System;
using System.Diagnostics;
using System.Globalization;

namespace LaunchPlugin
{
    // One immutable-by-convention publication per host frame. No driver references or writes.
    internal sealed class EngineerFrame
    {
        // Bound at creation. A retained frame cannot be relabelled as a later callback.
        internal readonly object CallbackLifetime;
        internal readonly long CallbackSequence;
        internal string DataCoreMode;
        internal bool? DataCoreIsReplay;
        // Positive source capability, never inferred from a null property read.
        internal bool IsReplayUnsupported;
        internal bool ModeOnlyLive => IsReplayUnsupported && Replay == false;
        internal bool SourceFault, InvalidDriverIndex;
        internal EngineerFrame() { }
        internal EngineerFrame(object lifetime, long sequence)
        {
            CallbackLifetime = lifetime;
            CallbackSequence = sequence;
        }

        internal string Event, Entry, Number, Driver, Status = "Offline";
        internal int? Team, Local, Active, Player, Camera, DriverIndex;
        internal bool? TeamRace, Replay, SimulatorPlayback, Driving, Spectating;
        internal int Generation;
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
        internal const int FreshSeconds = 2;
        internal bool Fresh => Bound && Age < FreshSeconds;
    }

    internal sealed class EngineerContext
    {
        internal const string T = "DataCorePlugin.GameRawData.Telemetry.";
        internal const string Y = "DataCorePlugin.GameRawData.SessionData.";
        internal const string G = "DataCorePlugin.GameData.";
        private const string D = Y + "DriverInfo.";
        private readonly bool _isReplayUnsupported;
        private bool _profileContradicted;

        // Production uses the default until a specific host contract has been verified.
        internal EngineerContext() { }
        internal EngineerContext(bool isReplayVerifiedUnsupported)
        {
            _isReplayUnsupported = isReplayVerifiedUnsupported;
        }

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
        private long _advanced;
        internal Func<long> Timestamp = Stopwatch.GetTimestamp;
        private int? _lastRank;
        private int _generation;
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
        // Do not accept arbitrary objects, padded numbers or unknown encodings as clearance.
        private static bool? ReplayFlag(object value)
        {
            if (value is bool flag) return flag;
            if (value is string text)
            {
                if (text == "1" || string.Equals(text, "True", StringComparison.OrdinalIgnoreCase)) return true;
                if (text == "0" || string.Equals(text, "False", StringComparison.OrdinalIgnoreCase)) return false;
                return null;
            }
            if (value is byte || value is sbyte || value is short || value is ushort ||
                value is int || value is uint || value is long || value is ulong) return Flag(value);
            return null;
        }

        private static int? Slot(object value)
        {
            var n = Integer(value);
            return n >= 0 && n < 64 ? n : null;
        }

        internal void Update(Func<string, object> read) => Update(read, null, 0);

        internal EngineerFrame Update(Func<string, object> read, object lifetime, long sequence)
        {
            var f = new EngineerFrame(lifetime, sequence) { Received = Timestamp() };
            try
            {
                if (read == null)
                {
                    _event = _entry = null;
                    _last = null;
                }
                else f.Status = Resolve(f, read);
            }
            catch (Exception)
            {
                // A missing SimHub source must never interrupt driver updates.
                f = new EngineerFrame(lifetime, sequence) { Status = "Source error", SourceFault = true, Received = f.Received };
            }
            f.Generation = _generation;
            Current = f;
            return f;
        }

        private string Resolve(EngineerFrame f, Func<string, object> read)
        {
            f.Player = Slot(read(T + "PlayerCarIdx"));
            f.Camera = Slot(read(T + "CamCarIdx"));
            var driverIndex = read(D + "DriverCarIdx");
            f.DriverIndex = Slot(driverIndex);
            f.InvalidDriverIndex = driverIndex != null && !f.DriverIndex.HasValue;
            f.Local = Integer(read(D + "DriverUserID"));
            f.TeamRace = Flag(read(Y + "WeekendInfo.TeamRacing"));
            f.Spectating = Flag(read(G + "Spectating"));
            var mode = read(G + "ReplayMode");
            f.DataCoreMode = mode as string;
            var legacy = read(G + "IsReplay");
            f.DataCoreIsReplay = ReplayFlag(legacy);
            // A key observed on a supposedly unsupported host invalidates that exemption
            // for this resolver. A later dropout cannot establish non-support.
            if (_isReplayUnsupported && legacy != null) _profileContradicted = true;
            f.IsReplayUnsupported = _isReplayUnsupported && !_profileContradicted;
            // Keep historical replay vetoes, but only explicit Live can select a live event.
            if (Flag(legacy) == true || Flag(mode) == true || (Integer(mode) ?? 0) != 0 ||
                string.Equals(Convert.ToString(mode).Trim(), "Replay", StringComparison.OrdinalIgnoreCase))
                f.Replay = true;
            else if (f.DataCoreMode == "Live" &&
                (f.IsReplayUnsupported || (!_isReplayUnsupported && f.DataCoreIsReplay == false)))
                f.Replay = false;
            // Simulator playback can start during relief. It never selects the event namespace.
            f.SimulatorPlayback = ReplayFlag(read(T + "IsReplayPlaying"));
            f.SessionState = Integer(read(T + "SessionState"));
            f.Time = Numeric(read(T + "SessionTime"));
            var sub = Integer(read(Y + "WeekendInfo.SubSessionID"));
            var session = Integer(read(T + "SessionNum"));
            if (!(sub > 0 && session >= 0 && f.Time >= 0 && f.TeamRace.HasValue && f.Replay.HasValue))
                return "Missing session";

            f.Event = (f.Replay.Value ? "replay-" : "live-") + sub + "-" + session + (f.TeamRace.Value ? "-team" : "-solo");
            if (_event != f.Event || f.Time < _last || f.Time - _last > 5)
            {
                _advanced = 0;
                _generation++;
                _entry = null;
                _lastRank = null;
                _event = f.Event;
            }
            if (f.Time != _last || _advanced == 0 || _entry == null) _advanced = f.Received;
            f.Received = _advanced;
            _last = f.Time;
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
                return frame.Fresh ? frame.Driver ?? "" : "";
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
}
