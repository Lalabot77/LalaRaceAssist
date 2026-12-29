using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LaunchPlugin
{
    // Session memory only. Driver zero designates the observed team reference.
    internal sealed class EngineerReferences
    {
        internal sealed class Lap
        {
            internal string Driver;
            internal double Seconds;
            internal double?[] Sectors;
        }

        private readonly Dictionary<int,Lap>[] _conditions = { new Dictionary<int,Lap>(), new Dictionary<int,Lap>() };
        internal Lap Find(int user, bool wet) => _conditions[wet ? 1 : 0].TryGetValue(user, out var lap) ? lap : null;

        internal void Offer(int user, bool wet, double seconds, string name, double?[] sectors)
        {
            if (user <= 0 || !(seconds > 20 && seconds < 900)) return;
            var set = _conditions[wet ? 1 : 0];
            if (set.TryGetValue(user, out var old) && old.Seconds <= seconds) return;
            var lap = new Lap { Driver = name, Seconds = seconds, Sectors = (double?[])sectors.Clone() };
            set[user] = lap;
            if (!set.TryGetValue(0, out old) || seconds < old.Seconds) set[0] = lap;
        }
    }

    // CarSA owns all durations. Require a changed value at its own observed boundary.
    // The first partial segment after acquisition cannot be attributed.
    internal sealed class EngineerSectors
    {
        private int _user, _segment = -1;
        private double _time;
        private double?[] _previous;
        private bool _anchored;
        internal readonly double?[] Live = new double?[6];
        internal readonly double?[] Latest = new double?[6];
        internal double?[] Completed;
        internal bool HasLap, Full;
        private bool _started;

        internal void Observe(int user, double now, int segment, double?[] values)
        {
            Full = false;
            Completed = null;
            bool reset = user <= 0 || user != _user || now < _time || now - _time > 2 ||
                segment < 0 || (_segment != segment && segment != (_segment + 1) % 6);
            if (reset)
            {
                Array.Clear(Live, 0, 6);
                Array.Clear(Latest, 0, 6);
                HasLap = _anchored = _started = false;
            }
            else if (_segment >= 0 && segment != _segment)
            {
                int i = _segment;
                var value = values[i];
                Live[i] = Latest[i] = _anchored && value > 0 && value < 900 && _previous[i] != value ? value : null;
                _anchored = true;
                if (segment == 0)
                {
                    Full = _started;
                    HasLap |= Full;
                    _started = true;
                    Completed = (double?[])Live.Clone();
                    Array.Clear(Live, 0, 6);
                }
            }
            _user = user;
            _time = now;
            _segment = segment;
            _previous = values;
        }
    }

    internal sealed class EngineerNotice
    {
        private int _user, _lap, _surface;
        private int? _out;
        private bool _pit;
        private double? _last, _offUntil, _changeUntil;

        internal string Update(double now, int user, int lap, int surface, bool pit, int rating)
        {
            if (!_last.HasValue || now < _last || now - _last > 2 || lap < _lap || lap > _lap + 1)
            {
                _offUntil = _changeUntil = null;
                _out = null;
            }
            else
            {
                if (_user != user) { _changeUntil = now + 10; _offUntil = null; }
                if (_surface == 3 && surface == 0) _offUntil = now + 5;
                if (_pit && !pit) _out = lap;
            }
            _last = now;
            _lap = lap;
            _pit = pit;
            _surface = surface;
            _user = user;
            if (now < _offUntil) return "OFF TRACK";
            if (pit) return "IN PITS";
            if (now < _changeUntil) return "DRIVER CHANGE " + EngineerSession.CompactRating(rating);
            return _out == lap ? "OUT LAP" : null;
        }
    }

    internal sealed partial class EngineerSession
    {
        private EngineerReferences _references = new EngineerReferences();
        private readonly Dictionary<int,EngineerSectors> _sectors = new Dictionary<int,EngineerSectors>();
        private readonly Dictionary<string,EngineerNotice> _notices = new Dictionary<string,EngineerNotice>();
        private bool? _lapWet;
        private bool _mixedWeather;
        private double?[] _lineSectors;
        private bool _lineWet;
        private int _lineUser, _referenceLap;

        private void InterruptComparisons()
        {
            _air.Observe(0, null);
            _road.Observe(0, null);
            _line = null;
            _lineSectors = null;
            _front.Reset();
            _rear.Reset();
            _sectors.Clear();
            _notices.Clear();
            _lapWet = null;
            _mixedWeather = true;
            _gridSeen = false;
        }

        private void Comparisons(EngineerFrame f, Func<string,object> read, Dictionary<string,object> view,
            Dictionary<int,Occupant> roster, Dictionary<int,OpponentsEngine.NativeCarRow> rows, int? rank,
            bool driver, CarSAOutputs traffic, Func<int,string,string> league, H2HEngine.FixedSectorCacheReader cache, Func<int,string> tag)
        {
            int player = f.Player.Value;
            double now = f.Time.Value;
            if (!driver || roster[player].Spectator == true || roster[player].Pace == true)
            {
                _sectors.Clear();
                _mixedWeather = true;
                return;
            }
            var own = roster[player];
            string cls = ClassOf(own, league);
            int? wetness = EngineerContext.Integer(read(EngineerContext.T + "TrackWetness"));
            bool? wet = wetness == 1 ? false : wetness >= 4 && wetness <= 7 ? true : (bool?)null;
            if (_lapWet != wet || wet == null) _mixedWeather = true;

            // Never use session player scalars or the spectator camera.
            var current = new Dictionary<int,EngineerSectors>();
            foreach (var pair in roster)
            {
                int idx = pair.Key;
                var o = pair.Value;
                if (!(o?.User > 0) || o.Spectator == true || o.Pace == true ||
                    (idx != player && (cls == null || ClassOf(o, league) != cls)) ||
                    (f.TeamRace == true && !(o.Team > 0))) continue;
                var pct = EngineerContext.Numeric(Indexed(read, "CarIdxLapDistPct", idx));
                if (!(pct >= 0 && pct < 1) || EngineerContext.Integer(Indexed(read, "CarIdxTrackSurface", idx)) != 3 ||
                    EngineerContext.Flag(Indexed(read, "CarIdxOnPitRoad", idx)) != false) continue;
                if (!_sectors.TryGetValue(idx, out var state)) state = new EngineerSectors();
                var values = new double?[6];
                if (cache != null && cache(idx, out var snapshot))
                    for (int i=0; i<6; i++)
                    {
                        var s = snapshot.GetSector(i);
                        if (s.HasValue) values[i] = EngineerContext.Numeric(s.DurationSec);
                    }
                state.Observe(o.User.Value, now, (int)(pct.Value * 6), values);
                current[idx] = state;
            }
            _sectors.Clear();
            foreach (var pair in current) _sectors.Add(pair.Key, pair.Value);
            current.TryGetValue(player, out var team);
            if (AtLine(f))
            {
                _lineSectors = team?.Full == true && !_mixedWeather && wet.HasValue
                    ? (double?[])team.Completed.Clone() : null;
                _lineWet = wet == true;
                _lineUser = f.Active.Value;
                _referenceLap = _lineLap;
                _lapWet = wet;
                _mixedWeather = !wet.HasValue;
            }

            if (_lineSectors != null && (_lineUser != f.Active || _referenceLap != _lap))
                _lineSectors = null;
            if (_lineSectors != null && _eligibleCrossing == _referenceLap && _lastResult.HasValue)
            {
                var sectors = LapPublication.MatchesSectors(_lastResult.Value, _lineSectors)
                    ? _lineSectors : new double?[6];
                _references.Offer(_lineUser, _lineWet, _lastResult.Value, own.Name, sectors);
                _lineSectors = null;
            }

            string category = Convert.ToString(read(EngineerContext.Y + "WeekendInfo.Category")).Trim().ToLowerInvariant();
            bool discipline = category == "oval" || category == "dirtoval" || category == "dirtroad" ||
                category == "sportscar" || category == "formulacar";
            var messages = new Dictionary<int,string>();
            if (rank.HasValue)
            {
                foreach (var r in rows.Values)
                {
                    if (!r.IsCompetingParticipant || r.Lap < 0 ||
                        EngineerContext.Integer(Indexed(read, "CarIdxLap", r.CarIdx)) != r.Lap ||
                        EngineerContext.Flag(Indexed(read, "CarIdxOnPitRoad", r.CarIdx)) != r.IsInPit) continue;
                    var s = EngineerContext.Integer(Indexed(read, "CarIdxTrackSurface", r.CarIdx));
                    if (!(s >= 0 && s <= 3)) continue;
                    string id = r.CarIdx + "/" + (f.TeamRace == true ? r.TeamID : r.UserID) + "/" + r.CarNumber;
                    if (!_notices.TryGetValue(id, out var notice)) _notices[id] = notice = new EngineerNotice();
                    var status = notice.Update(now, r.UserID, r.Lap, s.Value, r.IsInPit, r.IRating);
                    if (status == null && traffic != null)
                    {
                        var spatial = traffic.AheadSlots.Concat(traffic.BehindSlots).FirstOrDefault(slot =>
                            slot != null && slot.IsValid && slot.CarIdx == r.CarIdx && slot.UserID == r.UserID &&
                            SameNumber(slot.CarNumber, r.CarNumber) && (f.TeamRace != true || slot.TeamID == r.TeamID));
                        if (spatial?.StatusE == (int)CarSAStatusE.CompromisedOffTrack && !spatial.SuspectPulseActive)
                            status = "LAP INVALID";
                    }
                    if (status != null) messages[r.CarIdx] = status;
                }
                for (int i=1; i<=8; i++)
                {
                    string key = "Board" + i + ".";
                    if (view.TryGetValue(key + "Rank", out var pos))
                    {
                        var row = rows.Values.FirstOrDefault(r => Equals(pos, "P" + r.EffectivePositionInClass));
                        if (row != null && messages.TryGetValue(row.CarIdx, out var msg)) view[key + "Notice"] = msg;
                    }
                }
            }

            double? Last(int idx)
            {
                if (!current.TryGetValue(idx, out var source) || !source.HasLap) return null;
                var value = EngineerContext.Numeric(Indexed(read, "CarIdxLastLapTime", idx));
                return value > 20 && value < 900 ? value : null;
            }
            double? last = Last(player).HasValue ? _lastResult : null;
            bool observer = f.TeamRace == true && f.Driving == false && f.Local != f.Active &&
                (f.Spectating == true || (f.Local > 0 && f.Local != f.Active));
            if (observer)
            {
                view["Observer"] = true;
                view["Subject.Name"] = "#" + own.Number + " " + own.Name;
                view["Subject.Position"] = rank;
                if (team != null)
                {
                    if (last.HasValue) view["Subject.Last"] = RacingTime(last);
                    int through = team.Live.TakeWhile(x => x.HasValue).Count();
                    if (through > 0)
                        view["Subject.Split"] = "S" + through + " " + RacingTime(team.Live.Take(through).Sum());
                    view["Subject.Segment"] = 1 + (int)(EngineerContext.Numeric(Indexed(read, "CarIdxLapDistPct", player)).Value * 6);
                }
                view["Subject.Condition"] = wet == null ? "--" : wet == true ? "WET" : "DRY";
            }

            void Compare(string p, int idx, string distance, int? position)
            {
                var rival = roster[idx];
                if (cls == null || ClassOf(rival, league) != cls) return;
                view[p + "Name"] = "#" + rival.Number + " " + rival.Name;
                view[p + "Position"] = position;
                view[p + "Gap"] = distance;
                if (p.StartsWith("Physical.", StringComparison.Ordinal))
                {
                    if (tag != null) view[p + "Tag"] = tag(rival.User.Value);
                    if (rival.Rating > 0) view[p + "Rating"] = rival.Rating;
                    if (own.Rating > 0 && rival.Rating > 0) view[p + "RatingDelta"] = rival.Rating - own.Rating;
                    if (!string.IsNullOrWhiteSpace(rival.Licence)) view[p + "Licence"] = rival.Licence;
                }
                if (!current.TryGetValue(idx, out var other)) return;
                if (Last(idx).HasValue) view[p + "Last"] = RacingTime(Last(idx));
                if (team == null) return;
                view[p + "Delta"] = Last(idx) - last;
                for (int i=0; i<6; i++) view[p + "S" + (i+1)] = other.Latest[i] - team.Latest[i];
            }

            foreach (string side in new[] { "Ahead", "Behind", "Leader" })
            {
                bool ahead = side == "Ahead";
                string p = side + ".";
                if (rank.HasValue && cls != null && view.TryGetValue(p + "CarIdx", out var index) &&
                    ClassOf(roster[(int)index], league) == cls)
                {
                    var row = rows[(int)index];
                    var us = rows[player];
                    if (messages.TryGetValue(row.CarIdx, out var note)) view[p + "Notice"] = note;
                    if (tag != null) view[p + "Tag"] = tag(row.UserID);
                    if (row.IRating > 0 && roster[row.CarIdx].Rating == row.IRating)
                    {
                        view[p + "Rating"] = row.IRating;
                        if (us.IRating > 0 && own.Rating == us.IRating) view[p + "RatingDelta"] = row.IRating - us.IRating;
                    }
                    if (row.SafetyRating > 0 && row.SafetyRating < 5 && !string.IsNullOrWhiteSpace(row.Licence))
                    {
                        view[p + "Licence"] = row.Licence + " " + row.SafetyRating.ToString("0.00", CultureInfo.InvariantCulture);
                        // Same simulator event and licence category. Never compare cross-event profiles.
                        if (row.Licence == us.Licence && us.SafetyRating > 0 && us.SafetyRating < 5 &&
                            discipline)
                            view[p + "SafetyDelta"] = row.SafetyRating - us.SafetyRating;
                    }
                    if (observer && side != "Leader")
                    {
                        int? offset = LapOffset(us, row);
                        var gap = view[p + "GapSec"] as double?;
                        string distance = !offset.HasValue ? "--" : offset != 0 ? offset.Value.ToString("+0;-0") + "L" :
                            gap >= 0 ? SignedGap(gap.Value, ahead) : "--";
                        Compare("Race." + p, row.CarIdx, distance, row.EffectivePositionInClass);
                    }
                }
                if (side == "Leader") continue;
                if (traffic != null && cls != null)
                {
                    var slots = ahead ? traffic.AheadSlots : traffic.BehindSlots;
                    for (int i=0; i<Math.Min(slots.Length,5); i++)
                    {
                        var slot = slots[i];
                        if (slot == null || !slot.IsValid || !slot.IsOnTrack || slot.IsOnPitRoad) continue;
                        if (!view.ContainsKey("Track." + side + (i+1) + ".CarIdx")) break;
                        var target = roster[slot.CarIdx];
                        var identity = ClassOf(target, league);
                        if (identity == null) break;
                        if (identity != cls) continue;
                        if (!current.ContainsKey(slot.CarIdx) || !current.ContainsKey(player)) break;
                        int? pos = rank.HasValue && rows.TryGetValue(slot.CarIdx, out var matched)
                            ? matched.EffectivePositionInClass : (int?)null;
                        Compare("Physical." + p, slot.CarIdx,
                            SignedGap(slot.GapTrackSec, ahead) + (slot.LapDelta == 0 ? "" : " " + slot.LapDelta.ToString("+0;-0") + "L"), pos);
                        break;
                    }
                }
                if (!observer || !wet.HasValue) continue;
                var best = _references.Find(ahead ? f.Active.Value : 0, wet.Value);
                if (best == null) continue;
                string pb = "PB." + p;
                view[pb + "Name"] = (ahead ? "DRIVER " : "TEAM ") + best.Driver;
                view[pb + "Last"] = RacingTime(best.Seconds);
                if (team == null) continue;
                view[pb + "Delta"] = last - best.Seconds;
                for (int i=0; i<6; i++) view[pb + "S" + (i+1)] = team.Live[i] - best.Sectors[i];
            }
        }
    }
}
