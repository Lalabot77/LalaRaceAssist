using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LaunchPlugin
{
    internal sealed partial class EngineerSession
    {
        private Dictionary<string, object> _display = new Dictionary<string, object>();
        private EngineerFrame _published;
        private bool _guidancePending, _visitPending;

        // Called under Sync. One or both lane edges can precede the next projection.
        // Independent team and traffic data keep their original freshness guard.
        private void WithdrawGuidance(bool visitChanged)
        {
            _guidancePending = true;
            _visitPending |= visitChanged;
            _inputs = null;
            _previewToken = null;
            if (visitChanged)
                foreach (string key in new[] { "Lane", "Stops", "StintElapsedSec", "StintLaps",
                    "StintPartial", "StintAverageSec", "LastThreeSec", "BestSec", "StintPoints",
                    "Overview.Stint", "Overview.Delta" })
                    _display.Remove(key);
            foreach (string key in new[] { "Overview.Remaining", "Overview.FuelLine",
                "Overview.FuelDetail", "Overview.Box", "Overview.FuelDue", "Overview.Check" })
                _display.Remove(key);
            if (_alertKey != "traffic")
            {
                _alertKey = null;
                _display.Remove("Message");
                _display.Remove("Overview.Severity");
            }
        }

        private string _message;
        private double _trafficStart;
        internal bool TrafficVisible(string line, double now)
        {
            // The messaging owner appends a changing ETA to the position and class.
            int end = line?.LastIndexOf(' ') ?? -1;
            string subject = end > 0 ? line.Substring(0, end) : line;
            if (_message != subject)
            {
                _dismissed.Remove("traffic");
                _message = subject;
                _trafficStart = now;
            }
            return !string.IsNullOrWhiteSpace(subject) && !_dismissed.Contains("traffic") &&
                now - _trafficStart < 6;
        }
        private bool _dismissPit, _wide;

        internal void DismissPit() { lock (Sync) if (_lane == true && Equals(Read("Lane"), true)) _dismissPit = true; }
        internal void TrafficScale() { lock (Sync) _wide = !_wide; }
        private static readonly string[] SummaryFields =
        {
            "RaceRemainingSec", "RaceRemaining", "StintElapsedSec", "StintLaps", "StintPartial",
            "StintAverageSec", "LastThreeSec", "BestSec", "Incidents", "IncidentLimit", "StintPoints",
            "Lane", "Stops", "Surface", "AirC", "TrackC", "Message", "Team", "Points", "Storage"
        };

        internal void Register(Action<string, Func<object>> attach)
        {
            RegisterOperations(attach);
            RegisterOverview(attach);
            attach("RE.WideTraffic", () => _wide);
            attach("RE.PitPopup", () => !_dismissPit && Read("Lane") as bool? == true);
            for (int i = 1; i <= 8; i++)
            {
                RegisterField(attach, "Board" + i);
                RegisterField(attach, "Board" + i + "Us");
                foreach (string column in new[] { "Rank", "Number", "Driver", "Gap", "Last", "Three", "Delta", "Status" })
                    RegisterField(attach, "Board" + i + "." + column);
            }
            RegisterField(attach, "TeamClass");
            for (int i = 1; i <= 4; i++)
            {
                int index = i - 1;
                attach("RE.Run" + i, () => RunLine(index));
            }
            foreach (var name in SummaryFields) RegisterField(attach, name);
            foreach (string prefix in new[] { "Ahead", "Behind", "Leader" })
                foreach (string field in new[] { "CarIdx", "Number", "Name", "Position", "Class", "GapSec",
                    "PaceDeltaSec", "FightLaps", "LastLapSec", "InPit", "Line" })
                    RegisterField(attach, prefix + "." + field);
            foreach (string side in new[] { "Ahead", "Behind" })
                for (int i = 1; i <= 5; i++)
                    foreach (string field in new[] { "CarIdx", "Number", "GapSec", "Status", "Class", "InPit", "Line", "Color", "Label", "Distance" })
                        RegisterField(attach, "Track." + side + i + "." + field);
        }

        private string RunLine(int index)
        {
            lock (Sync)
            {
                if (FollowKey != null && !Ready) return null;
                bool held = FollowKey != null && Record.Actual.Count > 0;
                var run = Runs.ElementAtOrDefault(index);
                if (run == null) return null;
                if (held && index == 0) return run.Status.ToUpperInvariant() + "    " + run.Stop;
                return (FollowKey == null || held ? "PLAN " : "EST ") + run.No + "    " + run.Driver + "    /    " +
                    run.Engineer + "     " + run.Laps + " LAPS    " + run.Local + "     " + run.Stop;
            }
        }

        private void RegisterField(Action<string, Func<object>> attach, string key)
        {
            attach("RE." + key, () => Read(key));
        }

        internal object Read(string key)
        {
            lock (Sync)
            {
                if (key == "Storage") return Storage;
                if (!Available || _published?.Fresh != true || _published.Generation != _generation) return null;
                return _display.TryGetValue(key, out var v) ? v : null;
            }
        }

        // Called under Sync between display ticks. Do not revive this order on a brief recovery.
        private void WithdrawClass(EngineerFrame f)
        {
            if (!_display.TryGetValue("Overview.Rank", out var rank) || rank == null) return;
            ClassField.Clear();
            foreach (var key in _display.Keys.Where(k =>
                k.StartsWith("Board", StringComparison.Ordinal) ||
                k.StartsWith("Ahead.", StringComparison.Ordinal) || k.StartsWith("Behind.", StringComparison.Ordinal) ||
                k.StartsWith("Leader.", StringComparison.Ordinal) || k.StartsWith("Overview.Ahead.", StringComparison.Ordinal) ||
                k.StartsWith("Overview.Behind.", StringComparison.Ordinal) || k.StartsWith("Overview.Leader.", StringComparison.Ordinal)).ToArray())
                _display.Remove(key);
            _display.Remove("Overview.Rank");
            _display["Team"] = "#" + f.Number + "   --";
            for (int i = 1; i <= 10; i++)
            {
                string p = "Bar" + i + ".";
                if (!_display.ContainsKey(p + "Gap")) continue;
                _display[p + "Rank"] = "--";
                _display[p + "Racing"] = false;
                if (Equals(_display[p + "Status"], "RCE")) _display[p + "Status"] = "";
            }
        }

        internal void Acknowledge()
        {
            lock (Sync)
            {
                if (string.IsNullOrEmpty(Read("Message") as string)) return;
                if (_alertKey != null) _dismissed.Add(_alertKey);
                _display["Message"] = "";
            }
        }

        internal static string Duration(double? seconds)
        {
            if (!(seconds >= 0 && seconds < 604800)) return "--";
            var t = TimeSpan.FromSeconds(seconds.Value);
            return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}", (int)t.TotalHours, t.Minutes, t.Seconds);
        }

        // Opponents publishes closing rate. For the car behind, positive means it gains on us.
        internal static double? RivalDelta(double closing, bool behind)
        {
            var delta = EngineerContext.Numeric(closing);
            return behind ? -delta : delta;
        }

        internal static string RacingTime(double? seconds)
        {
            if (!(seconds > 0 && seconds < 86400)) return "—";
            int ms = (int)Math.Round(seconds.Value * 1000, MidpointRounding.AwayFromZero);
            return (ms / 60000).ToString(CultureInfo.InvariantCulture) + ":" +
                ((ms / 1000) % 60).ToString("00", CultureInfo.InvariantCulture) + "." +
                (ms % 1000).ToString("000", CultureInfo.InvariantCulture);
        }

        internal static string Comparison(Dictionary<string, object> view, string side, bool self,
            double gap, double closing, double fight)
        {
            string p = side + ".";
            view[p + "GapSec"] = self ? null : EngineerContext.Numeric(gap);
            view[p + "PaceDeltaSec"] = self ? null : RivalDelta(closing, side == "Behind");
            // Opponents caps longer projections at 999.
            view[p + "FightLaps"] = !self && fight >= 0 && fight < 999 ? EngineerContext.Numeric(fight) : null;
            return self ? "OUR CAR" : SignedGap(gap, side != "Behind");
        }

        internal static string SignedGap(double seconds, bool ahead)
        {
            seconds = Math.Abs(seconds);
            if (!(seconds < 604800)) return "--";
            return (ahead ? "+" : "-") + (seconds < 60
                ? seconds.ToString("0.0", CultureInfo.InvariantCulture) + "s"
                : ((int)(seconds / 60)).ToString("00") + ":" + ((int)seconds % 60).ToString("00"));
        }

        internal void Publish(EngineerFrame f, Func<string, object> read, CarSAOutputs traffic,
            OpponentsEngine opponents, string message, string surface, bool race = false)
        {
            lock (Sync)
            {
                if (!Available || !f.Fresh || f.Generation != _generation) return;
                if (!ReferenceEquals(f, _lastObservation) || (_visitPending && _inputs == null)) return;
                var view = new Dictionary<string, object>();
                var e = Record;
                var stint = e.Current;
                var time = EngineerContext.Numeric(read(EngineerContext.T + "SessionTimeRemain"));
                view["RaceRemainingSec"] = time >= 0 && time < 604800 ? time : null;
                view["RaceRemaining"] = Duration(time);
                view["StintElapsedSec"] = stint?.Elapsed(Clock);
                view["StintLaps"] = stint?.LastLap - stint?.FirstLap;
                view["StintPartial"] = stint?.Partial;
                view["StintAverageSec"] = stint?.Average;
                view["LastThreeSec"] = stint?.LastThree;
                view["BestSec"] = stint?.Best;
                view["Incidents"] = e.Total;
                view["IncidentLimit"] = e.Limit;
                view["StintPoints"] = stint?.Points;
                view["Points"] = (e.Total?.ToString() ?? "--") + " / " + (string.IsNullOrWhiteSpace(e.Limit) ? "--" : e.Limit);
                view["Team"] = "#" + f.Number + "   --";
                if (_lane != true) _dismissPit = false;
                view["Lane"] = _lane;
                view["Stops"] = e.Trips;
                if (read(EngineerContext.T + "TrackWetness") != null) view["Surface"] = surface;
                view["AirC"] = EngineerContext.Numeric(read(EngineerContext.G + "AirTemperature"));
                view["TrackC"] = EngineerContext.Numeric(read(EngineerContext.G + "RoadTemperature"));

                var active = new Dictionary<int, string>();
                var users = new Dictionary<int, int?>();
                int? rank = null;
                for (int n = 1; n <= 64; n++)
                {
                    var path = EngineerContext.Y + "DriverInfo.Drivers" + n.ToString("00", CultureInfo.InvariantCulture) + ".";
                    var idx = EngineerContext.Integer(read(path + "CarIdx"));
                    if (idx >= 0 && idx < 64)
                    {
                        bool duplicate = active.ContainsKey(idx.Value);
                        active[idx.Value] = duplicate ? null : Convert.ToString(read(path + "CarNumber"));
                        users[idx.Value] = duplicate ? null : EngineerContext.Integer(read(path + "UserID"));
                    }
                }
                bool Match(int idx, string number) => active.TryGetValue(idx, out var seen) && SameNumber(number, seen);
                if (traffic?.Valid == true && traffic.PlayerSlot.CarIdx == f.Player && Match(f.Player.Value, f.Number))
                {
                    for (int i = 0; i < 5; i++)
                    {
                        if (i < traffic.AheadSlots.Length && Match(traffic.AheadSlots[i].CarIdx, traffic.AheadSlots[i].CarNumber)) Track(view, traffic.AheadSlots[i], i, true);
                        if (i < traffic.BehindSlots.Length && Match(traffic.BehindSlots[i].CarIdx, traffic.BehindSlots[i].CarNumber)) Track(view, traffic.BehindSlots[i], i, false);
                    }
                }
                else { message = null; traffic = null; }
                ClassField.Clear();
                if (opponents?.CurrentNativePlayerCarIdx == f.Player && f.Rank > 0)
                {
                    _currentRows = opponents.CurrentClassRows(f.Time.Value).Where(row =>
                        Match(row.CarIdx, row.CarNumber) && row.OfficialPositionInClass > 0 &&
                        row.OfficialPositionInClass == EngineerContext.Integer(Indexed(read, "CarIdxClassPosition", row.CarIdx)))
                        .ToDictionary(row => row.CarIdx);
                    var output = opponents.Outputs;
                    var leader = opponents.GetCurrentClassLeader();
                    if (_currentRows.ContainsKey(f.Player.Value) && opponents.TryGetEffectivePositionInClassByCarIdx(f.Player.Value, out var position) && position > 0)
                    {
                        rank = position;
                        view["Team"] = "#" + f.Number + "   P" + position;
                        ObserveClass(f, read, opponents, position, EngineerContext.Integer(read(EngineerContext.T + "TrackWetness"))?.ToString());
                        view["TeamClass"] = _currentRows[f.Player.Value].ClassName;
                        Board(view, f, position, opponents, read);
                        Race(view, output.Ahead1, "Ahead", read, f.Player.Value);
                        Race(view, output.Behind1, "Behind", read, f.Player.Value);
                        Race(view, leader, "Leader", read, f.Player.Value);
                    }
                }
                foreach (var item in _series.Values) if (!ClassField.Contains(item)) item.Break();
                // Only projection under Sync may expose the newly sampled inputs.
                _published = f;
                // A role-only projection may refresh independent traffic without fuel.
                _visitPending = false;
                if (_inputs != null) _guidancePending = false;
                Overview(view, f, read, traffic, race, rank, users, EngineerContext.Integer(read(EngineerContext.T + "TrackWetness")));
                ChooseMessage(view, f, message);
                _display = view;
            }
        }

        // Slots arrive in owner order, nearest first. Never infer class order from track position.
        private Dictionary<int, OpponentsEngine.NativeCarRow> _currentRows;
        internal static bool SameNumber(string a, string b) => !string.IsNullOrWhiteSpace(a) && !string.IsNullOrWhiteSpace(b) &&
            a.Trim().TrimStart('#') == b.Trim().TrimStart('#');

        internal static List<int> Window(IEnumerable<int> positions, int team)
        {
            var valid = positions.Where(p => p > 1 && p != team).Distinct().OrderBy(p => p).ToList();
            int count = team == 1 ? 7 : 6;
            int above = Math.Min(valid.Count(p => p < team), Math.Max(3, count - valid.Count(p => p > team)));
            var result = new List<int> { 1 };
            result.AddRange(valid.Where(p => p < team).Reverse().Take(above).Reverse());
            if (team != 1) result.Add(team);
            result.AddRange(valid.Where(p => p > team).Take(8 - result.Count));
            return result;
        }

        private void Board(Dictionary<string, object> view, EngineerFrame f, int position,
            OpponentsEngine owner, Func<string, object> read)
        {
            var entries = _currentRows.Values.GroupBy(r => r.EffectivePositionInClass)
                .Where(g => g.Count() == 1).ToDictionary(g => g.Key, g => g.First());
            var window = Window(entries.Keys, position);
            for (int i = 0; i < window.Count; i++)
            {
                int p = window[i];
                if (!entries.TryGetValue(p, out var r)) continue;
                bool team = r.CarIdx == f.Player;
                string key = "Board" + (i+1);
                var observation = ClassField.FirstOrDefault(c => c.Position == p);
                string last = RacingTime(r.LastLapSec);
                var gap = owner.ClassGap(r);
                string distance = team ? "OUR CAR" : gap.HasValue ? SignedGap(gap.Value, p < position) : "—";
                string status = EngineerContext.Flag(Indexed(read, "CarIdxOnPitRoad", r.CarIdx)) == true
                    ? "PIT" : observation?.Status == "OUT" ? "OUT" : "";
                var name = (team ? f.Driver : r.Name) ?? "";
                if (name.Length > 18) name = name.Substring(0,17) + "…";
                view[key + "Us"] = team;
                view[key + ".Rank"] = "P" + p;
                view[key + ".Number"] = "#" + r.CarNumber;
                view[key + ".Driver"] = name;
                view[key + ".Gap"] = distance;
                view[key + ".Last"] = last;
                view[key + ".Three"] = team ? RacingTime(Record.Current?.LastThree) : observation?.Three ?? "—";
                view[key + ".Delta"] = team ? "—" : observation?.PaceDelta ?? "—";
                view[key + ".Status"] = status;
                view[key] = "P" + p + "    #" + r.CarNumber + "    " + name + "      " + distance +
                    "      LAST  " + last + "     AVG3  " + view[key + ".Three"] + "     Δ  " + (team ? "—" : observation?.PaceDelta ?? "—") + "    " + status;
            }
        }

        private bool CurrentTarget(OpponentsEngine.OpponentTargetOutput car, Func<string, object> read)
        {
            if (car == null || !car.IsValid || car.CarIdx < 0 || car.PositionInClass <= 0) return false;
            int? raw = EngineerContext.Integer(Indexed(read, "CarIdxClassPosition", car.CarIdx));
            double? progress = EngineerContext.Numeric(Indexed(read, "CarIdxLapDistPct", car.CarIdx));
            return raw > 0 && progress >= 0 && progress < 1 && _currentRows.TryGetValue(car.CarIdx, out var row)
                && row.EffectivePositionInClass == car.PositionInClass && SameNumber(row.CarNumber, car.CarNumber)
                && (car.TeamID <= 0 || row.TeamID == car.TeamID) && (car.UserID <= 0 || row.UserID == car.UserID);
        }

        private readonly HashSet<string> _dismissed = new HashSet<string>();
        private string _alertKey;
        private int _alertTrip = -1, _alertGeneration = -1;

        internal static string UrgentMessage(bool box, bool due, HashSet<string> dismissed)
        {
            if (box && !dismissed.Contains("box")) return "box";
            return due && !dismissed.Contains("fuel") ? "fuel" : null;
        }

        private void ChooseMessage(Dictionary<string, object> view, EngineerFrame f, string traffic)
        {
            if (_alertGeneration != f.Generation || _alertTrip != Record.Trips)
            {
                _alertGeneration = f.Generation;
                _alertTrip = Record.Trips;
                _dismissed.Clear();
                _message = null;
            }
            string key = null, text = null;
            var seconds = Operation("StintRemainingSec") as double?;
            bool pitSoon = seconds > 0 && seconds <= 600 && _lane == false;
            bool box = (bool)view["Overview.Box"];
            bool due = (bool)view["Overview.FuelDue"];
            if (!box) _dismissed.Remove("box");
            if (!due) _dismissed.Remove("fuel");
            bool approach = TrafficVisible(traffic, Clock.Value);
            string urgent = UrgentMessage(box, due, _dismissed);
            if (urgent == "box")
            {
                key = "box";
                text = "BOX THIS LAP";
            }
            else if (urgent == "fuel")
            {
                key = "fuel";
                text = "FUEL UPDATE REQUIRED";
            }
            else if (approach && !traffic.StartsWith("P0 ", StringComparison.Ordinal))
            {
                text = traffic;
                key = "traffic";
            }
            else if (pitSoon && !box)
            {
                key = seconds <= 300 ? "five" : "ten";
                if (!_dismissed.Contains(key))
                {
                    text = "PIT EST   /   WITHIN " + (seconds <= 300 ? "5" : "10") + " MIN";
                    if (!Ops.Max && Ops.Add <= 0 && Ops.Compound == "OFF" && !Ops.TearOff && !Ops.Repair)
                        text += "   /   CHECK SERVICES";
                }
            }
            view["Overview.Severity"] = key == "box" ? "WARNING" : key == "traffic" ? "TRAFFIC" : "CAUTION";
            _alertKey = key;
            view["Message"] = text ?? "";
        }

        internal static string TrackStatus(int laps, int status, string text)
        {
            // CarSA's short lapping status is capped at nine. Show the actual relation once.
            string relation = laps == 0 ? "" : laps.ToString("+0;-0", CultureInfo.InvariantCulture) + "L";
            if (status == (int)CarSAStatusE.LappingYou || status == (int)CarSAStatusE.BeingLapped)
                return relation;
            return (relation + " " + text).Trim();
        }

        private static void Track(Dictionary<string, object> view, CarSASlot car, int i, bool ahead)
        {
            if (car == null || !car.IsValid || !car.IsOnTrack || car.CarIdx < 0) return;
            string p = "Track." + (ahead ? "Ahead" : "Behind") + (i + 1) + ".";
            view[p + "CarIdx"] = car.CarIdx;
            view[p + "Number"] = car.CarNumber;
            view[p + "Class"] = car.ClassName;
            view[p + "Color"] = car.ClassColorHex;
            view[p + "Status"] = car.StatusShort;
            view[p + "InPit"] = car.IsOnPitRoad;
            view[p + "GapSec"] = EngineerContext.Numeric(car.GapTrackSec);
            string status = TrackStatus(car.LapDelta, car.StatusE, car.StatusShort);
            string gap = SignedGap(car.GapTrackSec, ahead);
            view[p + "Label"] = "#" + car.CarNumber + " " + car.ClassName;
            view[p + "Distance"] = (gap + " " + status).TrimEnd();
            view[p + "Line"] = "#" + car.CarNumber + "  " + car.ClassName + "  " + gap + "  " + status;
        }

        private void Race(Dictionary<string, object> view, OpponentsEngine.OpponentTargetOutput car,
            string side, Func<string, object> read, int player)
        {
            if (!CurrentTarget(car, read)) return;
            bool self = car.CarIdx == player;
            if (self && side != "Leader") return;
            string p = side + ".";
            view[p + "CarIdx"] = car.CarIdx;
            view[p + "Name"] = car.Name;
            view[p + "Number"] = car.CarNumber;
            view[p + "Class"] = car.ClassName;
            view[p + "Position"] = car.PositionInClass;
            string distance = Comparison(view, side, self, car.GapToPlayerSec, car.PaceDeltaSecPerLap, car.LapsToFight);
            view[p + "LastLapSec"] = EngineerContext.Numeric(car.LastLapTimeSec);
            view[p + "InPit"] = car.IsOnPitRoad;
            view[p + "Line"] = "P" + car.PositionInClass + "  #" + car.CarNumber + "   " +
                distance + (car.IsOnPitRoad ? "  PIT" : "");
        }
    }
}
