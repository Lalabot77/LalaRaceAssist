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
            _pad = _uplift = null;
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
                "Exit.Rank", "Exit.Change", "Exit.Ahead", "Exit.Behind", "Exit.AheadGap", "Exit.BehindGap",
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

        internal void DismissPit()
        {
            lock (Sync)
            {
                if (_lane == true && Equals(Read("Lane"), true)) _dismissPit = true;
                _summary = null;
                _adjustVisit = false;
                _uplift = null;
            }
        }
        internal void TrafficScale() { lock (Sync) if (_pad == null && _uplift == null) _wide = !_wide; }
        private static readonly string[] SummaryFields =
        {
            "RaceRemainingSec", "RaceRemaining", "StintElapsedSec", "StintLaps", "StintPartial",
            "StintAverageSec", "LastThreeSec", "BestSec", "Incidents", "IncidentLimit", "StintPoints",
            "Lane", "Stops", "Surface", "AirC", "TrackC", "Message", "Team", "Points", "Storage"
        };

        internal void Register(Action<string, Func<object>> attach)
        {
            RegisterOperations(attach);
            foreach (string name in new[] { "Observer", "Subject.Name", "Subject.Position", "Subject.Last", "Subject.Segment", "Subject.Split",
                "Subject.Condition", "AirChangeC", "TrackChangeC", "RainPercent", "StartingField", "StartingAverage", "LiveAverage", "Occupancy" })
                RegisterField(attach, name);
            foreach (string side in new[] { "Ahead", "Behind" })
                foreach (string field in new[] { "Tag", "Rating", "RatingDelta", "Licence" })
                    RegisterField(attach, "Physical." + side + "." + field);
            foreach (string family in new[] { "Race", "Physical", "PB" })
                foreach (string side in new[] { "Ahead", "Behind" })
                    foreach (string field in new[] { "Name", "Last", "Delta", "S1", "S2", "S3", "S4", "S5", "S6" })
                        RegisterField(attach, family + "." + side + "." + field);
            foreach (string family in new[] { "Race", "Physical" })
                foreach (string side in new[] { "Ahead", "Behind" })
                    foreach (string field in new[] { "Position", "Gap" })
                        RegisterField(attach, family + "." + side + "." + field);
            foreach (string field in new[] { "Mode", "Stops", "TargetSec", "OffsetSec", "Drivers", "Engineers", "Tyres" })
                RegisterField(attach, "Plan." + field);
            for (int i = 1; i <= 4; i++)
                foreach (string field in new[] { "No", "Driver", "Engineer", "Laps", "Start", "Fuel", "Tyres", "BoxSec", "LossSec" })
                    RegisterField(attach, "Plan.Row" + i + "." + field);
            foreach (string kind in new[] { "Previous", "Driver", "BestTeam" })
                foreach (string field in new[] { "Name", "DurationSec", "Laps", "AverageSec", "DeltaSec" })
                    RegisterField(attach, "History." + kind + "." + field);
            foreach (string side in new[] { "Ahead", "Behind" })
                foreach (string field in new[] { "ThreeSec", "ThreeDeltaSec", "ObservedLaps", "ObservedStops",
                    "Sample1", "Sample2", "Sample3", "Sample4", "Sample5", "GainSec" })
                    RegisterField(attach, side + "." + field);
            RegisterOverview(attach);
            attach("RE.WideTraffic", () => _wide);
            attach("RE.PitPopup", () => !_dismissPit && Read("Lane") as bool? == true);
            for (int i = 1; i <= 8; i++)
            {
                RegisterField(attach, "Board" + i);
                RegisterField(attach, "Board" + i + "Us");
                foreach (string column in new[] { "Rank", "Number", "Driver", "Gap", "Last", "Three", "Delta", "Status", "Notice",
                    "TeamName", "LastSec", "ThreeSec", "ThreeDeltaSec", "ObservedLaps" })
                    RegisterField(attach, "Board" + i + "." + column);
            }
            RegisterField(attach, "TeamClass");
            foreach (string name in new[] { "Rank", "Change", "Ahead", "Behind", "AheadGap", "BehindGap" })
                RegisterField(attach, "Exit." + name);
            foreach (string family in new[] { "H2HRace", "H2HTrack" })
                foreach (string side in new[] { "Ahead", "Behind" })
                    RegisterField(attach, family + "." + side + ".Name");
            for (int i = 1; i <= 4; i++)
            {
                int index = i - 1;
                attach("RE.Run" + i, () => RunLine(index));
            }
            foreach (var name in SummaryFields) RegisterField(attach, name);
            foreach (string prefix in new[] { "Ahead", "Behind", "Leader" })
                foreach (string field in new[] { "CarIdx", "Number", "Name", "Position", "Class", "GapSec",
                    "PaceDeltaSec", "FightLaps", "LastLapSec", "LastLap", "InPit", "Line", "Notice",
                    "Tag", "Rating", "RatingDelta", "Licence", "SafetyDelta" })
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
                bool held = TimingHeld;
                var run = Runs.ElementAtOrDefault(index + _advanced);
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
                if (key.StartsWith("Plan.", StringComparison.Ordinal)) return PlanValue(key);
                if (_visitPending && (key.StartsWith("History.", StringComparison.Ordinal) ||
                    key.EndsWith(".ThreeDeltaSec", StringComparison.Ordinal) ||
                    key.EndsWith(".ThreeSec", StringComparison.Ordinal) ||
                    key.EndsWith(".ObservedLaps", StringComparison.Ordinal))) return null;
                if (!Available || _published?.Fresh != true || _published.Generation != _generation) return null;
                if ((key.StartsWith("PB.", StringComparison.Ordinal) || key.StartsWith("Race.", StringComparison.Ordinal) ||
                    key.StartsWith("Subject.", StringComparison.Ordinal)) && !_display.ContainsKey("Observer")) return null;
                return _display.TryGetValue(key, out var v) ? v : null;
            }
        }

        // Called under Sync between display ticks. Do not revive this order on a brief recovery.
        private void WithdrawClass(EngineerFrame f)
        {
            if (_lane == true) _prediction = null;
            foreach (string key in _display.Keys.Where(k => k.StartsWith("Exit.", StringComparison.Ordinal)).ToList())
                _display.Remove(key);
            if (!_display.TryGetValue("Overview.Rank", out var rank) || rank == null) return;
            ClassField.Clear();
            foreach (var key in _display.Keys.Where(k =>
                k.StartsWith("Race.", StringComparison.Ordinal) || k == "Subject.Position" ||
                (k.StartsWith("Physical.", StringComparison.Ordinal) && k.EndsWith(".Position", StringComparison.Ordinal)) ||
                k.StartsWith("Board", StringComparison.Ordinal) || k.StartsWith("H2HRace.", StringComparison.Ordinal) ||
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
            if (!(seconds >= 0.0005 && seconds < 86400)) return "--";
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
            var sign = ahead ? "+" : "-";
            var tenths = Math.Round(seconds, 1, MidpointRounding.AwayFromZero);
            if (tenths < 60) return sign + tenths.ToString("0.0", CultureInfo.InvariantCulture) + "s";
            int whole = (int)Math.Round(seconds, MidpointRounding.AwayFromZero);
            return sign + (whole / 60).ToString("00", CultureInfo.InvariantCulture) + ":" +
                (whole % 60).ToString("00", CultureInfo.InvariantCulture);
        }

        // Borrowed synchronously from Opponents, never retained in history.
        internal sealed class ClassFeed
        {
            internal int Player, Position;
            internal IEnumerable<OpponentsEngine.NativeCarRow> Rows;
            internal OpponentsEngine.OpponentTargetOutput Ahead, Behind, Leader;
            internal Func<OpponentsEngine.NativeCarRow, double?> Gap;
            internal string League;
            internal OpponentsEngine.PitExitSnapshot Exit;
        }

        private sealed class Occupant
        {
            internal string Number, Name, TeamName, Licence;
            internal int? User, Team, Rating, ClassId;
            internal bool? Spectator, Pace;
        }

        private static Dictionary<int, Occupant> Roster(Func<string, object> read)
        {
            var result = new Dictionary<int, Occupant>();
            var users = new HashSet<int>();
            var ambiguous = new HashSet<int>();
            for (int n = 1; n <= 64; n++)
            {
                var path = EngineerContext.Y + "DriverInfo.Drivers" + n.ToString("00", CultureInfo.InvariantCulture) + ".";
                var idx = EngineerContext.Integer(read(path + "CarIdx"));
                if (!(idx >= 0 && idx < 64)) continue;
                var user = EngineerContext.Integer(read(path + "UserID"));
                if (user > 0 && !users.Add(user.Value)) ambiguous.Add(user.Value);
                result[idx.Value] = result.ContainsKey(idx.Value) ? null : new Occupant
                {
                    Number = Convert.ToString(read(path + "CarNumber")),
                    User = user, Team = EngineerContext.Integer(read(path + "TeamID")),
                    Name = Convert.ToString(read(path + "UserName")),
                    Licence = Convert.ToString(read(path + "LicString")),
                    ClassId = EngineerContext.Integer(read(path + "CarClassID")),
                    Rating = EngineerContext.Integer(read(path + "IRating")),
                    Spectator = EngineerContext.Flag(read(path + "IsSpectator")),
                    Pace = EngineerContext.Flag(read(path + "CarIsPaceCar")),
                    TeamName = Convert.ToString(read(path + "TeamName"))
                };
            }
            foreach (var row in result.Values)
                if (row?.User > 0 && ambiguous.Contains(row.User.Value)) row.User = null;
            var duplicateEntries = result.Where(pair => pair.Value?.Team > 0)
                .GroupBy(pair => new { pair.Value.Team, Number = pair.Value.Number.Trim().TrimStart('#') })
                .Where(group => group.Count() > 1).SelectMany(group => group).ToList();
            foreach (var pair in duplicateEntries) result[pair.Key] = null;
            return result;
        }

        internal void Publish(EngineerFrame f, Func<string, object> read, CarSAOutputs traffic,
            OpponentsEngine opponents, string message, string surface, bool race = false, string league = null,
            H2HEngine.H2HOutputs h2h = null, Func<int,string,string> effective = null,
            H2HEngine.FixedSectorCacheReader cache = null, Func<int,string> tag = null, bool sampleOnly = false)
        {
            if (!Available || !f.Fresh || f.Generation != _generation) return;
            ClassFeed field = null;
            if (opponents != null && opponents.CurrentNativePlayerCarIdx == f.Player && f.Rank > 0 &&
                f.Time.HasValue && opponents.TryGetEffectivePositionInClassByCarIdx(f.Player.Value, out var position))
                field = new ClassFeed
                {
                    Player = f.Player.Value, Position = position, Rows = opponents.CurrentClassRows(f.Time.Value),
                    Ahead = opponents.Outputs.Ahead1, Behind = opponents.Outputs.Behind1,
                    Leader = opponents.GetCurrentClassLeader(), Gap = opponents.ClassGap, League = league
                };
            if (field != null && race && !sampleOnly && opponents.TryGetPitExitSnapshot(out var exit))
                field.Exit = exit;
            Project(f, read, traffic, field, message, surface, race, h2h, effective, cache, tag, sampleOnly);
        }

        internal void Project(EngineerFrame f, Func<string, object> read, CarSAOutputs traffic,
            ClassFeed field, string message, string surface, bool race = false, H2HEngine.H2HOutputs h2h = null,
            Func<int,string,string> effective = null, H2HEngine.FixedSectorCacheReader cache = null, Func<int,string> tag = null, bool sampleOnly = false)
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
                view["RaceRemaining"] = race ? Duration(time) : "--";
                view["StintElapsedSec"] = stint?.Elapsed(Clock);
                view["StintLaps"] = stint?.ObservedLaps;
                view["StintPartial"] = stint?.Partial;
                view["StintAverageSec"] = stint?.Average;
                view["LastThreeSec"] = stint?.LastThree;
                view["BestSec"] = stint?.Best;
                view["Incidents"] = e.Total;
                view["IncidentLimit"] = e.Limit;
                view["StintPoints"] = stint?.Points;
                view["Points"] = (e.Total?.ToString() ?? "--") + " / --";
                view["Team"] = "#" + f.Number + "   --";
                if (!sampleOnly && _lane != true) _dismissPit = false;
                // With no indexed evidence an observer's scalar false can mean loss of the seat.
                // Keep a disputed ON from PitObservation until its owner confirms exit.
                bool observer = f.TeamRace == true && f.Driving != true;
                view["Lane"] = observer && _lane == false &&
                    EngineerContext.Flag(Indexed(read, "CarIdxOnPitRoad", f.Player.Value)) != false ? null : _lane;
                view["Stops"] = e.Trips;
                if (read(EngineerContext.T + "TrackWetness") != null && !string.IsNullOrWhiteSpace(surface) && surface != "NA")
                    view["Surface"] = surface;
                view["AirC"] = EngineerContext.Numeric(read(EngineerContext.G + "AirTemperature"));
                view["TrackC"] = EngineerContext.Numeric(read(EngineerContext.G + "RoadTemperature"));

                var roster = Roster(read);
                bool Match(int idx, string number) => roster.TryGetValue(idx, out var entry) && SameNumber(number, entry?.Number);
                bool Current(int idx, string number, int user, int team) =>
                    Match(idx, number) && user > 0 && roster[idx].User == user &&
                    (f.TeamRace != true || (team > 0 && roster[idx].Team == team));
                bool ProgressValid(int idx)
                {
                    var pct = EngineerContext.Numeric(Indexed(read, "CarIdxLapDistPct", idx));
                    return pct >= 0 && pct < 1;
                }
                int player = f.Player.Value;
                bool validEntry = Match(player, f.Number) && (f.TeamRace == true
                    ? f.Team > 0 && roster[player].Team == f.Team : f.Active > 0 && roster[player].User == f.Active);
                bool driver = validEntry && f.Active > 0 && roster[player].User == f.Active;
                view["Overview.Driver"] = driver ? ShortLabel(roster[player].Name, 19) : "--";
                // An index repeated across the ten incoming slots has no unique placement.
                ulong seen = 0, ambiguous = 0;
                void CountSlot(CarSASlot car)
                {
                    if (car == null || !car.IsValid || !car.IsOnTrack || car.CarIdx < 0 || car.CarIdx >= 64) return;
                    ulong bit = 1UL << car.CarIdx;
                    ambiguous |= seen & bit;
                    seen |= bit;
                }
                void Traffic(CarSASlot car, int i, bool ahead)
                {
                    if (car != null && car.CarIdx != player && Current(car.CarIdx, car.CarNumber, car.UserID, car.TeamID)
                        && (ambiguous & (1UL << car.CarIdx)) == 0
                        && ProgressValid(car.CarIdx)) Track(view, car, i, ahead);
                }
                if (traffic?.Valid == true && traffic.PlayerSlot.CarIdx == player && validEntry && ProgressValid(player) &&
                    (traffic.PlayerSlot.TeamID <= 0 || traffic.PlayerSlot.TeamID == f.Team) &&
                    (traffic.PlayerSlot.UserID <= 0 || traffic.PlayerSlot.UserID == f.Active))
                {
                    for (int i = 0; i < 5; i++)
                    {
                        if (i < traffic.AheadSlots.Length) CountSlot(traffic.AheadSlots[i]);
                        if (i < traffic.BehindSlots.Length) CountSlot(traffic.BehindSlots[i]);
                    }
                    for (int i = 0; i < 5; i++)
                    {
                        if (i < traffic.AheadSlots.Length) Traffic(traffic.AheadSlots[i], i, true);
                        if (i < traffic.BehindSlots.Length) Traffic(traffic.BehindSlots[i], i, false);
                    }
                }
                else { message = null; traffic = null; }

                int? rank = null;
                Dictionary<int, OpponentsEngine.NativeCarRow> rows = null;
                if (!sampleOnly) ClassField.Clear();
                if (validEntry && field?.Player == player && field.Position > 0 && f.Rank > 0)
                {
                    // A number or a native position alone cannot identify an occupant.
                    // Reject collisions before selecting the team, leader or any board cell.
                    var candidates = field.Rows.ToList();
                    if (candidates.Any(r => r.CarIdx == player &&
                        (!Current(player, r.CarNumber, r.UserID, r.TeamID) || r.UserID != f.Active)))
                    {
                        driver = false;
                        view["Overview.Driver"] = "--";
                    }
                    rows = candidates.Where(r => r.EffectivePositionInClass > 0)
                        .GroupBy(r => r.CarIdx).Where(g => g.Count() == 1).Select(g => g.First())
                        .GroupBy(r => r.EffectivePositionInClass).Where(g => g.Count() == 1).Select(g => g.First())
                        .Where(r => Current(r.CarIdx, r.CarNumber, r.UserID, r.TeamID) && ProgressValid(r.CarIdx) &&
                            r.OfficialPositionInClass > 0 &&
                            r.OfficialPositionInClass == EngineerContext.Integer(Indexed(read, "CarIdxClassPosition", r.CarIdx)))
                        .ToDictionary(r => r.CarIdx);
                    if (driver && rows.TryGetValue(player, out var us) &&
                        us.EffectivePositionInClass == field.Position && f.Rank == us.OfficialPositionInClass)
                    {
                        rank = field.Position;
                        view["Team"] = "#" + f.Number + "   P" + rank;
                        var names = rows.Keys.ToDictionary(idx => idx, idx => roster[idx].Name);
                        if (!sampleOnly) ObserveClass(f, read, rows, field, names, EngineerContext.Integer(read(EngineerContext.T + "TrackWetness"))?.ToString());
                        view["TeamClass"] = field.League ?? us.ClassName;
                        if (!sampleOnly) Board(view, rows, field, names, read, roster, f.TeamRace == true);
                        Race(view, field.Ahead, "Ahead", rows, names, field);
                        Race(view, field.Behind, "Behind", rows, names, field);
                        Race(view, field.Leader, "Leader", rows, names, field);
                    }
                }
                if (!sampleOnly) ProjectExit(f, field, rows, rank, time, view);
                if (race)
                {
                    if (!sampleOnly) EnvironmentFields(view, f, roster, read, effective, driver);
                    Comparisons(f, read, view, roster, rows, rank, driver, traffic, effective, cache, tag);
                    string identity = driver ? ClassOf(roster[player], effective) : null;
                    bool Eligible(string side) => identity != null && view.TryGetValue(side + ".CarIdx", out var car) &&
                        ClassOf(roster[(int)car], effective) == identity;
                    Trend(f, view, "Ahead", _front, Eligible("Ahead") ? rows : null, read);
                    Trend(f, view, "Behind", _rear, Eligible("Behind") ? rows : null, read);
                    _line = null;
                }
                // An extra line sample must not republish fuel, arbitrate alerts or advance the visit UI.
                if (sampleOnly) return;
                if (driver && stint?.User == f.Active) HistoryFields(view, e);
                // H2H can retain a name on car identity alone. Use its selected subject only
                // when that same side and car survived the current Engineer projection.
                void Reference(string side, H2HEngine.H2HParticipantOutput target, bool track)
                {
                    if (target?.Valid != true || target.UserID <= 0 ||
                        !Match(target.CarIdx, target.CarNumber) || roster[target.CarIdx].User != target.UserID) return;
                    bool Matches(string key) => view.TryGetValue(key + ".CarIdx", out var idx) && Equals(idx, target.CarIdx);
                    if (track ? !Enumerable.Range(1, 5).Any(i => Matches("Track." + side + i)) : !Matches(side)) return;
                    var name = roster[target.CarIdx].Name;
                    if (!string.IsNullOrWhiteSpace(name))
                        view[(track ? "H2HTrack." : "H2HRace.") + side + ".Name"] = name;
                }
                if (driver && f.Driving == true && h2h != null)
                {
                    Reference("Ahead", h2h.Race.Ahead, false);
                    Reference("Behind", h2h.Race.Behind, false);
                    Reference("Ahead", h2h.Track.Ahead, true);
                    Reference("Behind", h2h.Track.Behind, true);
                }
                foreach (var item in _series.Values) if (!ClassField.Contains(item)) item.Break();
                // Only projection under Sync may expose the newly sampled inputs.
                _published = f;
                // A role-only projection may refresh independent traffic without fuel.
                _visitPending = false;
                if (_inputs != null) _guidancePending = false;
                Overview(view, f, read, traffic, race, rank, rows, EngineerContext.Integer(read(EngineerContext.T + "TrackWetness")));
                CheckCompound();
                ChooseMessage(view, f, message);
                if (!string.IsNullOrEmpty(view["Message"] as string)) _summary = null;
                _display = view;
                if (_uplift != null && !UpliftReady) _uplift = null;
                if (_pad != null && !PadReady) _pad = null;
            }
        }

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

        internal static void HistoryFields(Dictionary<string, object> view, EngineerEvent record)
        {
            var live = record.Current;
            if (live == null || !(live.User > 0)) return;
            void Publish(string kind, EngineerStint s)
            {
                if (s == null || s.Partial || !s.End.HasValue) return;
                string key = "History." + kind + ".";
                view[key + "Name"] = s.Mixed ? "MIXED" : s.Driver;
                view[key + "DurationSec"] = s.Elapsed(s.End);
                view[key + "Laps"] = s.LastLap >= s.FirstLap ? s.LastLap - s.FirstLap : null;
                view[key + "AverageSec"] = s.Average;
                view[key + "DeltaSec"] = live.Partial ? null : live.Average - s.Average;
            }
            // Same cohorts as the Engineer history view. Never skip a partial immediately preceding visit.
            var valid = record.Actual.Where(s => !s.Partial && s.Average.HasValue);
            Publish("Previous", record.Actual.LastOrDefault());
            if (!live.Mixed) Publish("Driver", valid.LastOrDefault(s => s.User == live.User && !s.Mixed));
            Publish("BestTeam", valid.OrderBy(s => s.Average).FirstOrDefault());
        }

        private void PublishTiming(Dictionary<string, object> view, string prefix, OpponentsEngine.NativeCarRow row,
            ClassFeed field, EngineerRival observation)
        {
            if (observation == null || observation.User != row.UserID || !(row.CarClassID > 0) ||
                observation.Car != "#" + row.CarNumber) return;
            var stint = Record.Current;
            var ours = stint != null && !stint.Mixed && stint.User > 0 && stint.User == _lastObservation.Active
                ? stint.LastThree : null;
            bool team = row.CarIdx == field.Player;
            view[prefix + "ThreeSec"] = team ? ours : observation.RawThree;
            view[prefix + "ThreeDeltaSec"] = team ? null : observation.RawThree - ours;
            view[prefix + "ObservedLaps"] = team ? stint?.ObservedLaps : observation.ObservedLaps;
            if (!team && !prefix.StartsWith("Board", StringComparison.Ordinal))
                view[prefix + "ObservedStops"] = observation.Entries;
        }

        private void Board(Dictionary<string, object> view, Dictionary<int, OpponentsEngine.NativeCarRow> rows,
            ClassFeed field, Dictionary<int, string> names, Func<string, object> read,
            Dictionary<int, Occupant> roster, bool teamRace)
        {
            int position = field.Position;
            var entries = rows.Values.ToDictionary(r => r.EffectivePositionInClass);
            var window = Window(entries.Keys, position);
            for (int i = 0; i < window.Count; i++)
            {
                int p = window[i];
                if (!entries.TryGetValue(p, out var r)) continue;
                bool team = r.CarIdx == field.Player;
                string key = "Board" + (i+1);
                var observation = ClassField.FirstOrDefault(c => c.Position == p);
                if (r.CarClassID > 0 && r.CarClassID == rows[field.Player].CarClassID && observation != null)
                {
                    PublishTiming(view, key + ".", r, field, observation);
                    string label = roster[r.CarIdx].TeamName;
                    if (teamRace && r.TeamID > 0 && !string.IsNullOrWhiteSpace(label)) view[key + ".TeamName"] = label;
                    if (r.LastLapSec > 20 && r.LastLapSec < 900) view[key + ".LastSec"] = r.LastLapSec;
                }
                string last = RacingTime(r.LastLapSec);
                var gap = field.Gap(r);
                string distance = team ? "OUR CAR" : gap.HasValue ? SignedGap(gap.Value, p < position) : "--";
                string status = EngineerContext.Flag(Indexed(read, "CarIdxOnPitRoad", r.CarIdx)) == true
                    ? "PIT" : observation?.Status == "OUT" ? "OUT" : "";
                var name = ShortLabel(names[r.CarIdx], 18);
                view[key + "Us"] = team;
                view[key + ".Rank"] = "P" + p;
                view[key + ".Number"] = "#" + r.CarNumber;
                view[key + ".Driver"] = name;
                view[key + ".Gap"] = distance;
                view[key + ".Last"] = last;
                view[key + ".Three"] = team ? RacingTime(Record.Current?.LastThree) : observation?.Three ?? "--";
                view[key + ".Delta"] = team ? "--" : observation?.PaceDelta ?? "--";
                view[key + ".Status"] = status;
                view[key] = "P" + p + "    #" + r.CarNumber + "    " + name + "      " + distance +
                    "      LAST  " + last + "     AVG3  " + view[key + ".Three"] + "     Δ  " + (team ? "--" : observation?.PaceDelta ?? "--") + "    " + status;
            }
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
            bool pitSoon = seconds > 0 && seconds <= 600 && Equals(view["Lane"], false);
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
            else if (_mismatch != null && Clock - _compoundSince < 5 && !_dismissed.Contains("compound"))
            {
                key = "compound";
                text = "CHECK TYRE COMPOUND";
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
            if (car == null || !car.IsValid || !car.IsOnTrack || car.CarIdx < 0 ||
                !EngineerContext.Numeric(car.GapTrackSec).HasValue) return;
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
            string side, Dictionary<int, OpponentsEngine.NativeCarRow> rows, Dictionary<int, string> names, ClassFeed field)
        {
            if (car == null || !car.IsValid || !rows.TryGetValue(car.CarIdx, out var row) ||
                row.EffectivePositionInClass != car.PositionInClass || !SameNumber(row.CarNumber, car.CarNumber)) return;
            // The read-only leader projection omits IDs. Bind it only through verified effective P1.
            if (side == "Leader")
            {
                if (car.PositionInClass != 1) return;
            }
            else if (car.CarIdx == field.Player || car.UserID != row.UserID ||
                (side == "Ahead" ? car.PositionInClass >= field.Position : car.PositionInClass <= field.Position)) return;
            if ((car.TeamID > 0 && row.TeamID != car.TeamID) || (car.UserID > 0 && row.UserID != car.UserID)) return;
            string p = side + ".";
            if (side != "Leader" && row.CarClassID == rows[field.Player].CarClassID)
                PublishTiming(view, p, row, field, ClassField.FirstOrDefault(c => c.Position == car.PositionInClass));
            view[p + "CarIdx"] = car.CarIdx;
            view[p + "Name"] = string.IsNullOrWhiteSpace(names[car.CarIdx]) ? "--" : names[car.CarIdx];
            view[p + "Number"] = car.CarNumber;
            view[p + "Class"] = field.League ?? (string.IsNullOrWhiteSpace(row.ClassName) ? "--" : row.ClassName);
            view[p + "Position"] = car.PositionInClass;
            string distance = Comparison(view, side, car.CarIdx == field.Player, car.GapToPlayerSec,
                car.PaceDeltaSecPerLap, car.LapsToFight);
            view[p + "LastLapSec"] = row.LastLapSec > 0 ? EngineerContext.Numeric(row.LastLapSec) : null;
            view[p + "LastLap"] = RacingTime(row.LastLapSec);
            view[p + "InPit"] = car.IsOnPitRoad;
            view[p + "Line"] = "P" + car.PositionInClass + "  #" + car.CarNumber + "   " +
                distance + (car.IsOnPitRoad ? "  PIT" : "");
        }
    }
}
