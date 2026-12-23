using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LaunchPlugin
{
    internal sealed class EngineerTemperature
    {
        private readonly Queue<KeyValuePair<double,double>> _values = new Queue<KeyValuePair<double,double>>();
        private double? _last;
        internal double? Observe(double now, double? value)
        {
            if (!value.HasValue || now < _last || now - _last > 2)
            {
                _values.Clear();
                _last = null;
                if (!value.HasValue) return null;
            }
            if (_last != now) _values.Enqueue(new KeyValuePair<double,double>(now, value.Value));
            _last = now;
            while (_values.Count > 1 && _values.ElementAt(1).Key <= now - 300) _values.Dequeue();
            return _values.Peek().Key <= now - 300 ? value - _values.Peek().Value : null;
        }
    }

    internal sealed partial class EngineerSession
    {
        private readonly EngineerTemperature _air = new EngineerTemperature(), _road = new EngineerTemperature();
        private int? _fieldSize;
        private double? _startingAverage;
        private bool _gridSeen, _startClosed;
        private string _startingClass;

        internal static string CompactRating(int rating) => rating <= 0 ? "--" : rating < 1000
            ? rating.ToString(CultureInfo.InvariantCulture)
            : Math.Round(rating / 1000m, 1, MidpointRounding.AwayFromZero).ToString("0.0", CultureInfo.InvariantCulture) + "k";

        private static string ClassOf(Occupant o, Func<int,string,string> league)
        {
            if (!(o?.User > 0)) return null;
            if (league != null)
            {
                string cls = league(o.User.Value, o.Name);
                return string.IsNullOrWhiteSpace(cls) ? null : "L/" + cls.Trim().ToUpperInvariant();
            }
            return o.ClassId > 0 ? "N/" + o.ClassId : null;
        }

        private void EnvironmentFields(Dictionary<string, object> view, EngineerFrame f,
            Dictionary<int, Occupant> roster, Func<string,object> read, Func<int,string,string> league, bool driver)
        {
            view["AirChangeC"] = _air.Observe(f.Time.Value, view["AirC"] as double?);
            view["TrackChangeC"] = _road.Observe(f.Time.Value, view["TrackC"] as double?);
            var rain = EngineerContext.Numeric(read(EngineerContext.T + "Precipitation"));
            if (rain >= 0 && rain <= 1) view["RainPercent"] = rain * 100;

            bool first = _gridSeen && !_startClosed && (_lap == 0 || (!_lap.HasValue && _awaitingFirstLine));
            _startClosed = true;
            if (!driver || roster[f.Player.Value].Spectator != false || roster[f.Player.Value].Pace != false) return;
            int player = f.Player.Value;
            string cls = ClassOf(roster[player], league);
            var pace = EngineerContext.Integer(read(EngineerContext.Y + "DriverInfo.PaceCarIdx"));
            var ratings = new List<int>();
            var grid = new List<int>();
            bool complete = true, allClasses = true, surfaces = true;
            int count = 0, total = 0;
            foreach (var pair in roster)
            {
                var car = pair.Value;
                int idx = pair.Key;
                if (pace == idx || car?.Spectator == true || car?.Pace == true) continue;
                if (car == null || car.Spectator != false || car.Pace != false || !(car.User > 0) ||
                    string.IsNullOrWhiteSpace(car.Number) || (f.TeamRace == true && !(car.Team > 0)))
                {
                    complete = false;
                    continue;
                }
                total++;
                var id = ClassOf(car, league);
                bool same = cls != null && cls == id;
                if (id == null || (same && !(car.Rating > 0))) allClasses = false;
                if (same && car.Rating > 0) grid.Add(car.Rating.Value);
                var surface = EngineerContext.Integer(Indexed(read, "CarIdxTrackSurface", idx));
                if (!(surface >= -1 && surface <= 3)) surfaces = false;
                if (surface != 0 && surface != 2 && surface != 3) continue;
                var progress = EngineerContext.Numeric(Indexed(read, "CarIdxLapDistPct", idx));
                if (!(progress >= 0 && progress < 1)) { surfaces = false; continue; }
                if (surface != 0) count++;
                if (same && car.Rating > 0) ratings.Add(car.Rating.Value);
            }
            if (first && complete && total > 0)
            {
                _fieldSize = total;
                _startingClass = cls;
                if (allClasses && grid.Count > 0) _startingAverage = grid.Average();
            }
            view["StartingField"] = _fieldSize;
            if (cls != null && cls == _startingClass) view["StartingAverage"] = _startingAverage;
            if (surfaces && complete && total > 0)
            {
                if (!_fieldSize.HasValue || count <= _fieldSize) view["Occupancy"] = count;
                if (ratings.Count > 0) view["LiveAverage"] = ratings.Average();
            }
        }
    }
}
