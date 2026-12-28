using System;
using System.Collections.Generic;
using System.Linq;

namespace LaunchPlugin
{
    // Detached observation series. No NativeCarRow survives the publication call.
    internal sealed class EngineerRival
    {
        internal sealed class Trip
        {
            internal int Lap;
            internal int? Length;
            internal double? Duration;
            internal string Conditions;
            internal bool Comparable => Length >= 4 && Duration >= 15 && Duration <= 120 && !string.IsNullOrWhiteSpace(Conditions);
        }

        internal readonly List<Trip> Trips = new List<Trip>();
        internal readonly Queue<string> Gaps = new Queue<string>();
        private double? _last, _entry;
        private int? _exitLap;
        private string _conditions;
        private double _sample = -1;
        private int _lap;
        private bool _pit;
        private bool _clean;
        internal string Key;
        internal int User;
        public int Position { get; internal set; }
        public string Car { get; internal set; }
        public string Driver { get; internal set; }
        public string Gap { get; internal set; }
        public string Rating { get; internal set; }
        public string Pace { get; internal set; }
        public string Status => _pit ? "PIT" : _exitLap == _lap ? "OUT" : "Track";
        public string Length => _exitLap.HasValue ? (_lap - _exitLap.Value).ToString() : "—";
        public int Entries => Trips.Count;
        public string Estimate { get; private set; }
        internal int Offset;
        private readonly Queue<double> _times = new Queue<double>();
        internal double? RawThree => _times.Count == 3 ? (double?)_times.Average() : null;
        internal int? ObservedLaps => _lap - _exitLap;
        internal string Three => _times.Count == 3 ? EngineerSession.RacingTime(_times.Average()) : "--";
        internal void ResetPace(int user)
        {
            User = user;
            _times.Clear();
        }
        internal void SampleLap(int lap, double last, bool pit)
        {
            if (!_last.HasValue || pit || _pit || lap < _lap || lap > _lap + 1) _times.Clear();
            else if (lap == _lap + 1)
            {
                if (!(last > 20 && last < 900) || _exitLap == _lap) { _times.Clear(); return; }
                if (_times.Count == 3) _times.Dequeue();
                _times.Enqueue(last);
            }
        }
        internal string Last;
        internal string PaceDelta;

        internal void Break()
        {
            _times.Clear();
            _last = _entry = null;
            _exitLap = null;
            _clean = false;
            Estimate = "—";
        }

        internal void Observe(double time, int lap, bool lane, string conditions, bool green, string gap)
        {
            if (time - _last > 2 || time < _last || lap < _lap || lap > _lap + 1) Break();
            if (!green || _conditions != conditions)
            {
                _clean = false;
                if (_entry.HasValue) Trips.Last().Conditions = null;
            }
            if (_last.HasValue && lane && !_pit)
            {
                Trips.Add(new Trip { Lap = lap, Length = lap - _exitLap, Conditions = _clean ? conditions : null });
                _conditions = conditions;
                _entry = time;
                _exitLap = null;
            }
            if (_last.HasValue && !lane && _pit && _entry.HasValue)
            {
                var trip = Trips.Last();
                trip.Duration = time - _entry;
                _entry = null;
                _exitLap = lap;
                _conditions = conditions;
                _clean = green && trip.Duration >= 15 && trip.Duration <= 120;
            }
            if (gap != "—" && (_sample < 0 || time - _sample >= 15))
            {
                if (Gaps.Count == 24) Gaps.Dequeue();
                Gaps.Enqueue("L" + lap + " " + gap);
                _sample = time;
            }
            Gap = gap;
            _lap = lap;
            _pit = lane;
            _last = time;
            Estimate = Predict();
        }

        private string Predict()
        {
            if (!_clean || !_exitLap.HasValue || Entries < 2) return "—";
            var a = Trips[Entries - 2];
            var b = Trips[Entries - 1];
            if (!a.Comparable || !b.Comparable || a.Conditions != _conditions || b.Conditions != _conditions) return "—";
            int lo = Math.Min(a.Length.Value, b.Length.Value);
            int hi = Math.Max(a.Length.Value, b.Length.Value);
            if (hi > lo * 1.15 || _lap > _exitLap + hi + 1) return "—";
            return "L" + Math.Max(_lap, _exitLap.Value + lo - 1) + "–" + (_exitLap.Value + hi + 1);
        }

        internal string Detail(bool times)
        {
            var history = Trips.Select(t => "L" + t.Lap + "  " + (times ?
                EngineerSession.Duration(t.Duration) : (t.Length?.ToString() ?? "—") + " laps"));
            return Car + "   /   " + Driver + "     •     " + (times ? "Lane time" : "Observed stints") +
                "     " + string.Join("     |     ", history) + "\nRecent gaps     " + string.Join("     ", Gaps.Reverse().Take(7).Reverse());
        }
    }

    internal sealed partial class EngineerSession
    {
        private readonly Dictionary<string, EngineerRival> _series = new Dictionary<string, EngineerRival>();
        internal readonly List<EngineerRival> ClassField = new List<EngineerRival>();

        private void ObserveClass(EngineerFrame f, Func<string, object> read, Dictionary<int, OpponentsEngine.NativeCarRow> rows,
            ClassFeed field, Dictionary<int, string> names, string conditions)
        {
            int position = field.Position;
            int? flags = EngineerContext.Integer(read(EngineerContext.T + "SessionFlags"));
            // Green session, no yellow, caution, red or white/checkered finish.
            bool green = EngineerContext.Integer(read(EngineerContext.T + "SessionState")) == 4 &&
                flags.HasValue && (flags.Value & 0xC71B) == 0;
            var us = rows[f.Player.Value];
            foreach (var row in rows.Values.OrderBy(r => r.EffectivePositionInClass))
            {
                int rank = row.EffectivePositionInClass;
                int id = f.TeamRace == true ? row.TeamID : row.UserID;
                if (EngineerContext.Flag(Indexed(read, "CarIdxOnPitRoad", row.CarIdx)) != row.IsInPit ||
                    EngineerContext.Integer(Indexed(read, "CarIdxLap", row.CarIdx)) != row.Lap) continue;
                if (rank < 1 || id < 1 || row.Lap < 0 || !row.IsCompetingParticipant) continue;
                string key = row.CarClassID + "/" + id + "/" + row.CarNumber;
                if (!_series.TryGetValue(key, out var r)) _series[key] = r = new EngineerRival { Key = key };
                r.Position = rank;
                r.Offset = rank - position;
                r.Car = "#" + row.CarNumber;
                bool changed = r.User != row.UserID;
                if (changed)
                {
                    // Visits belong to the entry. A rolling pace sample cannot span occupants.
                    r.ResetPace(row.UserID);
                }
                r.Driver = string.IsNullOrWhiteSpace(names[row.CarIdx]) ? "—" : names[row.CarIdx];
                r.Rating = row.IRating > 0 ? row.IRating.ToString() : "—";
                r.Last = row.LastLapSec > 0 ? row.LastLapSec.ToString("0.00") : "—";
                r.Pace = row.BlendedPaceSec > 0 ? row.BlendedPaceSec.ToString("0.00") : "—";
                r.PaceDelta = row.BlendedPaceSec > 0 && us.BlendedPaceSec > 0 ?
                    (row.BlendedPaceSec - us.BlendedPaceSec).ToString("+0.00;-0.00;0.00", System.Globalization.CultureInfo.InvariantCulture) : "--";
                var gap = field.Gap(row);
                if (!changed) r.SampleLap(row.Lap, row.LastLapSec, row.IsInPit);
                r.Observe(f.Time.Value, row.Lap, row.IsInPit, conditions, green,
                    rank == position || !gap.HasValue ? "—" : SignedGap(gap.Value, rank < position));
                ClassField.Add(r);
            }
        }
    }
}
