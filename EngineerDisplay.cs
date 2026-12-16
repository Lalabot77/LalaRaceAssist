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

        internal void DismissPit() { lock (Sync) _dismissPit = true; }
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
            attach("RE.WideTraffic", () => _wide);
            attach("RE.PitPopup", () => !_dismissPit && Read("Lane") as bool? == true);
            for (int i = 1; i <= 8; i++) RegisterField(attach, "Board" + i);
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

        internal void Acknowledge()
        {
            lock (Sync)
            {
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

        internal static string SignedGap(double seconds, bool ahead)
        {
            seconds = Math.Abs(seconds);
            if (!(seconds < 604800)) return "--";
            return (ahead ? "+" : "-") + (seconds < 60
                ? seconds.ToString("0.0", CultureInfo.InvariantCulture) + "s"
                : ((int)(seconds / 60)).ToString("00") + ":" + ((int)seconds % 60).ToString("00"));
        }

        internal void Publish(EngineerFrame f, Func<string, object> read, CarSAOutputs traffic,
            OpponentsEngine opponents, string message, string surface)
        {
            lock (Sync)
            {
                if (!Available || !f.Fresh || f.Generation != _generation) return;
                var view = new Dictionary<string, object>();
                var e = Record;
                var stint = e.Current;
                var time = EngineerContext.Numeric(read(EngineerContext.T + "SessionTimeRemain"));
                view["RaceRemainingSec"] = time >= 0 && time < 604800 ? time : null;
                view["RaceRemaining"] = Duration(time);
                view["StintElapsedSec"] = Clock - stint?.Start;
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
                if (_lane != true || _published?.Generation != f.Generation) _dismissPit = false;
                view["Lane"] = _lane;
                view["Stops"] = e.Trips;
                if (read(EngineerContext.T + "TrackWetness") != null) view["Surface"] = surface;
                view["AirC"] = EngineerContext.Numeric(read(EngineerContext.G + "AirTemperature"));
                view["TrackC"] = EngineerContext.Numeric(read(EngineerContext.G + "RoadTemperature"));

                var active = new Dictionary<int, string>();
                for (int n = 1; n <= 64; n++)
                {
                    var path = EngineerContext.Y + "DriverInfo.Drivers" + n.ToString("00", CultureInfo.InvariantCulture) + ".";
                    var idx = EngineerContext.Integer(read(path + "CarIdx"));
                    if (idx >= 0 && idx < 64)
                        active[idx.Value] = active.ContainsKey(idx.Value) ? null : Convert.ToString(read(path + "CarNumber"));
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
                else message = null;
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
                        view["Team"] = "#" + f.Number + "   P" + position;
                        ObserveClass(f, read, opponents, position, EngineerContext.Integer(read(EngineerContext.T + "TrackWetness"))?.ToString());
                        Board(view, f, position, output, leader, read);
                        Race(view, output.Ahead1, "Ahead", read);
                        Race(view, output.Behind1, "Behind", read);
                        Race(view, leader, "Leader", read);
                    }
                }
                foreach (var item in _series.Values) if (!ClassField.Contains(item)) item.Break();
                ChooseMessage(view, f, message);
                _published = f;
                _display = view;
            }
        }

        // Slots arrive in owner order, nearest first. Never infer class order from track position.
        private Dictionary<int, OpponentsEngine.NativeCarRow> _currentRows;
        internal static bool SameNumber(string a, string b) => !string.IsNullOrWhiteSpace(a) && !string.IsNullOrWhiteSpace(b) &&
            a.Trim().TrimStart('#') == b.Trim().TrimStart('#');

        private void Board(Dictionary<string, object> view, EngineerFrame f, int position,
            OpponentsEngine.OpponentOutputs source, OpponentsEngine.OpponentTargetOutput first, Func<string, object> read)
        {
            var ids = new HashSet<int> { f.Player.Value };
            var up = new List<string>();
            var down = new List<string>();
            string team = "P" + position + "   #" + f.Number + "     " + f.Driver + "     /   OUR CAR";
            string leader = position == 1 ? team : null;

            string Line(OpponentsEngine.OpponentTargetOutput car, bool ahead)
            {
                if (!CurrentTarget(car, read) || !ids.Add(car.CarIdx)) return null;
                return "P" + car.PositionInClass + "   #" + car.CarNumber + "     " + car.Name +
                    "     " + SignedGap(car.GapToPlayerSec, ahead) + (car.IsOnPitRoad ? "   PIT" : "");
            }

            if (position != 1 && first?.PositionInClass == 1) leader = Line(first, true);
            for (int i = 0; i < 5; i++)
            {
                var a = source.GetAheadSlot(i);
                var b = source.GetBehindSlot(i);
                if (a.PositionInClass == 1 && leader == null) leader = Line(a, true);
                if (a.PositionInClass > 1 && a.PositionInClass < position)
                {
                    var line = Line(a, true);
                    if (line != null) up.Add(line);
                }
                if (b.PositionInClass > position)
                {
                    var line = Line(b, false);
                    if (line != null) down.Add(line);
                }
            }
            int above = Math.Min(up.Count, Math.Max(3, 6 - down.Count));
            var rows = new List<string> { leader ?? "P1   —" };
            rows.AddRange(up.Take(above).Reverse());
            if (position != 1) rows.Add(team);
            rows.AddRange(down.Take(8 - rows.Count));
            for (int i = 0; i < rows.Count; i++) view["Board" + (i + 1)] = rows[i];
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
        private int _alertTrip = -1;

        private void ChooseMessage(Dictionary<string, object> view, EngineerFrame f, string traffic)
        {
            if (_published?.Generation != f.Generation || _alertTrip != Record.Trips)
            {
                _alertTrip = Record.Trips;
                _dismissed.Clear();
                _message = null;
            }
            string key = null, text = null;
            var seconds = Operation("StintRemainingSec") as double?;
            bool pitSoon = seconds > 0 && seconds <= 600 && _lane == false;
            if (TrafficVisible(traffic, Clock.Value))
            {
                text = traffic;
                key = "traffic";
            }
            else if (pitSoon)
            {
                key = seconds <= 300 ? "five" : "ten";
                if (!_dismissed.Contains(key))
                {
                    text = "PIT EST   /   WITHIN " + (seconds <= 300 ? "5" : "10") + " MIN";
                    if (!Ops.Max && Ops.Add <= 0 && Ops.Compound == "OFF" && !Ops.TearOff && !Ops.Repair)
                        text += "   /   CHECK SERVICES";
                }
            }
            _alertKey = key;
            view["Message"] = text ?? "";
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
            view[p + "Label"] = "#" + car.CarNumber + "   " + car.ClassName;
            view[p + "Distance"] = SignedGap(car.GapTrackSec, ahead) + "   " + car.StatusShort;
            view[p + "Line"] = "#" + car.CarNumber + "  " + car.ClassName + "  " +
                SignedGap(car.GapTrackSec, ahead) + "  " + car.StatusShort;
        }

        private void Race(Dictionary<string, object> view, OpponentsEngine.OpponentTargetOutput car,
            string side, Func<string, object> read)
        {
            if (!CurrentTarget(car, read)) return;
            string p = side + ".";
            view[p + "CarIdx"] = car.CarIdx;
            view[p + "Name"] = car.Name;
            view[p + "Number"] = car.CarNumber;
            view[p + "Class"] = car.ClassName;
            view[p + "Position"] = car.PositionInClass;
            view[p + "GapSec"] = EngineerContext.Numeric(car.GapToPlayerSec);
            view[p + "PaceDeltaSec"] = EngineerContext.Numeric(car.PaceDeltaSecPerLap);
            view[p + "FightLaps"] = EngineerContext.Numeric(car.LapsToFight);
            view[p + "LastLapSec"] = EngineerContext.Numeric(car.LastLapTimeSec);
            view[p + "InPit"] = car.IsOnPitRoad;
            view[p + "Line"] = "P" + car.PositionInClass + "  #" + car.CarNumber + "   " +
                SignedGap(car.GapToPlayerSec, side != "Behind") + (car.IsOnPitRoad ? "  PIT" : "");
        }
    }
}
