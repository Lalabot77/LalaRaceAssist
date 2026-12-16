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
        private string _acknowledged, _message;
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
            foreach (var name in SummaryFields) RegisterField(attach, name);
            foreach (string prefix in new[] { "Ahead", "Behind", "Leader" })
                foreach (string field in new[] { "CarIdx", "Number", "Name", "Position", "Class", "GapSec",
                    "PaceDeltaSec", "FightLaps", "LastLapSec", "InPit", "Line" })
                    RegisterField(attach, prefix + "." + field);
            foreach (string side in new[] { "Ahead", "Behind" })
                for (int i = 1; i <= 5; i++)
                    foreach (string field in new[] { "CarIdx", "Number", "GapSec", "Status", "Class", "InPit", "Line", "Color" })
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
                _acknowledged = _message;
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
                view["Team"] = "#" + f.Number + "   " + (f.Rank > 0 ? "P" + f.Rank : "--");
                if (_lane != true || _published?.Generation != f.Generation) _dismissPit = false;
                view["Lane"] = _lane;
                view["Stops"] = e.Trips;
                if (read(EngineerContext.T + "TrackWetness") != null) view["Surface"] = surface;
                view["AirC"] = EngineerContext.Numeric(read(EngineerContext.G + "AirTemperature"));
                view["TrackC"] = EngineerContext.Numeric(read(EngineerContext.G + "RoadTemperature"));

                if (traffic?.PlayerSlot.CarIdx == f.Player)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        if (i < traffic.AheadSlots.Length) Track(view, traffic.AheadSlots[i], i, true);
                        if (i < traffic.BehindSlots.Length) Track(view, traffic.BehindSlots[i], i, false);
                    }
                }
                else message = null;
                if (opponents?.CurrentNativePlayerCarIdx == f.Player && f.Rank > 0)
                {
                    var output = opponents.Outputs;
                    Race(view, output.Ahead1, "Ahead", read);
                    Race(view, output.Behind1, "Behind", read);
                    Race(view, output.Leader, "Leader", read);
                }
                if (_message != message || _published?.Generation != f.Generation) _acknowledged = null;
                _message = message;
                view["Message"] = message == _acknowledged ? "" : message ?? "";
                _published = f;
                _display = view;
            }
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
            view[p + "Line"] = "#" + car.CarNumber + "  " + car.ClassName + "  " +
                SignedGap(car.GapTrackSec, ahead) + "  " + car.StatusShort;
        }

        private static void Race(Dictionary<string, object> view, OpponentsEngine.OpponentTargetOutput car,
            string side, Func<string, object> read)
        {
            if (car == null || !car.IsValid || car.CarIdx < 0 || car.PositionInClass <= 0) return;
            int? raw = EngineerContext.Integer(Indexed(read, "CarIdxClassPosition", car.CarIdx));
            double? progress = EngineerContext.Numeric(Indexed(read, "CarIdxLapDistPct", car.CarIdx));
            if (!(raw > 0 && progress >= 0 && progress < 1)) return;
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
