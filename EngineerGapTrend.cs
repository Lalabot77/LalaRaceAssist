using System;
using System.Collections.Generic;
using System.Linq;

namespace LaunchPlugin
{
    // A null point consumes its lap. Entry identity deliberately excludes the relief driver.
    internal sealed class EngineerGapTrend
    {
        private string _entry;
        private int? _lap;
        internal readonly List<double?> Points = new List<double?>(5);
        internal double? Gain => Points.Count(x => x.HasValue) < 2 ? null :
            Points.First(x => x.HasValue) - Points.Last(x => x.HasValue);

        internal void Reset()
        {
            _entry = null;
            _lap = null;
            Points.Clear();
        }

        internal void Match(string entry)
        {
            if (entry == null) return;
            if (_entry != null && entry != _entry) Reset();
            _entry = entry;
        }

        internal void Sample(int lap, string entry, double? signed)
        {
            if (lap == _lap) return;
            if (_lap.HasValue && lap != _lap + 1) Reset();
            Match(entry);
            _lap = lap;
            if (Points.Count == 5) Points.RemoveAt(0);
            Points.Add(entry == null ? null : EngineerContext.Numeric(signed));
        }

        internal void Display(Dictionary<string, object> view, string prefix)
        {
            if (!Gain.HasValue) return;
            view[prefix + "GainSec"] = Gain;
            for (int i = 0; i < Points.Count; i++) view[prefix + "Sample" + (i+1)] = Points[i];
        }
    }

    internal sealed partial class EngineerSession
    {
        private readonly EngineerGapTrend _front = new EngineerGapTrend(), _rear = new EngineerGapTrend();
        private EngineerFrame _line;
        private int _lineLap;
        internal bool AtLine(EngineerFrame f) => f != null && ReferenceEquals(f, _line);

        private void Crossing(EngineerFrame f, double? before, bool lane)
        {
            if (_line != null)
            {
                _front.Sample(_lineLap, null, null);
                _rear.Sample(_lineLap, null, null);
                _line = null;
            }
            if (lane || _gap || !before.HasValue || !Progress.HasValue)
            {
                _front.Reset();
                _rear.Reset();
                return;
            }
            // Progress is the session's coherent completed-lap + fraction anchor.
            int lap = (int)Progress.Value;
            if (lap == (int)before.Value + 1 && Progress - before < .5)
            {
                _line = f;
                _lineLap = lap;
            }
        }

        private void Trend(EngineerFrame f, Dictionary<string, object> view, string side,
            EngineerGapTrend series, Dictionary<int, OpponentsEngine.NativeCarRow> rows, Func<string, object> read)
        {
            string prefix = side + ".";
            if (rows == null || !view.TryGetValue(prefix + "CarIdx", out var index) ||
                !rows.TryGetValue((int)index, out var row) || !row.IsCompetingParticipant ||
                !rows.TryGetValue(f.Player.Value, out var us))
            {
                if (AtLine(f)) series.Sample(_lineLap, null, null);
                return;
            }
            int idx = row.CarIdx;
            bool ahead = side == "Ahead";
            string key = idx + "/" + (f.TeamRace == true ? row.TeamID : row.UserID) + "/" + row.CarNumber;
            series.Match(key);
            var pit = EngineerContext.Flag(Indexed(read, "CarIdxOnPitRoad", idx));
            int? offset = LapOffset(us, row);
            if (_lane == true || pit == true || row.IsInPit || (offset.HasValue && offset != 0))
            {
                series.Reset();
                return;
            }
            if (AtLine(f))
            {
                double? gap = view[prefix + "GapSec"] as double?;
                bool coherent = offset == 0 && pit == false && _lane == false &&
                    row.Lap == EngineerContext.Integer(Indexed(read, "CarIdxLap", idx)) &&
                    us.Lap == EngineerContext.Integer(Indexed(read, "CarIdxLap", us.CarIdx)) &&
                    us.Lap == _lineLap + 1 && row.Lap >= 0 && us.LapDistPct < .5 &&
                    (ahead ? row.Lap + row.LapDistPct >= us.Lap + us.LapDistPct :
                             row.Lap + row.LapDistPct <= us.Lap + us.LapDistPct);
                series.Sample(_lineLap, key, coherent && gap >= 0 && gap < 604800 ? (ahead ? gap : -gap) : null);
            }
            if (offset == 0 && pit == false && _lane == false) series.Display(view, prefix);
        }

        // A line straddle is not a lap down. Retain only whole intervening laps.
        private static int? LapOffset(OpponentsEngine.NativeCarRow us, OpponentsEngine.NativeCarRow them)
        {
            if (!us.HasValidLapDist || !them.HasValidLapDist || us.Lap < 0 || them.Lap < 0 ||
                !(us.LapDistPct >= 0 && us.LapDistPct < 1 && them.LapDistPct >= 0 && them.LapDistPct < 1)) return null;
            return (int)((them.Lap + them.LapDistPct) - (us.Lap + us.LapDistPct));
        }
    }
}
