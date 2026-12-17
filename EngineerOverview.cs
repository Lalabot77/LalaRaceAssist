using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LaunchPlugin
{
    internal sealed partial class EngineerSession
    {
        // These are presentation fields on the coherent RE publication, never telemetry inputs.
        private void RegisterOverview(Action<string, Func<object>> attach)
        {
            foreach (var name in new[] { "Race", "Remaining", "Weather", "Rank", "TeamTitle", "TeamColor",
                "Driver", "Stint", "Last", "Delta", "FuelLine", "FuelDetail", "FuelDue", "Box", "Check", "Severity" })
                RegisterField(attach, "Overview." + name);
            foreach (var side in new[] { "Ahead", "Behind", "Leader" })
                foreach (var field in new[] { "Identity", "Distance", "Context", "Bottom", "Delta" })
                    RegisterField(attach, "Overview." + side + "." + field);
            for (int n = 1; n <= 10; n++)
                foreach (var field in new[] { "Gap", "Rank", "Class", "Color", "Racing", "Status", "Threat" })
                    RegisterField(attach, "Bar" + n + "." + field);
        }

        internal static string ShortLabel(string text, int limit)
        {
            if (string.IsNullOrWhiteSpace(text)) return "--";
            text = text.Trim().Replace('\r', ' ').Replace('\n', ' ');
            if (text.Length <= limit) return text;
            int end = limit - 1;
            if (char.IsHighSurrogate(text[end - 1])) end--;
            return text.Substring(0, end).TrimEnd() + "…";
        }

        internal static string ShortClock(double? seconds)
        {
            var clock = Duration(seconds);
            return clock.StartsWith("00:", StringComparison.Ordinal) ? clock.Substring(3) : clock;
        }

        private static string Badge(string color)
        {
            var s = (color ?? "").TrimStart('#');
            if (s.Length == 8) s = s.Substring(2);
            return s.Length == 6 && s.All(Uri.IsHexDigit) ? "#FF" + s : "#FF929CA8";
        }

        internal static string BarStatus(CarSASlot c, bool racing)
        {
            switch ((CarSAStatusE)c.StatusE)
            {
                case CarSAStatusE.HotlapWarning: return "FAST!";
                case CarSAStatusE.CoolLapWarning: return "SLOW!";
                case CarSAStatusE.CompromisedOffTrack: return "OFF";
                case CarSAStatusE.OutLap: return "OUT";
                case CarSAStatusE.InPits: return "PIT";
            }
            if (c.IsOnPitRoad) return "PIT";
            if (c.IsBad) return "BAD";
            if (c.IsFriend) return "FRIEND";
            if (c.IsTeammate) return "TEAM";
            if (c.LapDelta != 0) return c.LapDelta.ToString("+0;-0", CultureInfo.InvariantCulture) + "L";
            return racing ? "RCE" : "";
        }

        internal static bool Conflict(CarSASlot c) => c.StatusE == (int)CarSAStatusE.HotlapWarning ||
            c.StatusE == (int)CarSAStatusE.CoolLapWarning;

        // Far to near. A warning changes stacking only. A new dictionary removes obsolete bars every tick.
        internal static IEnumerable<CarSASlot> DrawOrder(IEnumerable<CarSASlot> cars) =>
            cars.Where(c => c != null && c.IsValid && c.IsOnTrack && c.CarIdx >= 0 &&
                EngineerContext.Numeric(c.GapTrackSec).HasValue)
                .OrderBy(Conflict).ThenByDescending(c => Math.Abs(c.GapTrackSec));

        private void Overview(Dictionary<string, object> v, EngineerFrame f, Func<string, object> read,
            CarSAOutputs traffic, bool race, int? rank, Dictionary<int, int?> users, int? wetness)
        {
            const string prefix = "Overview.";
            string cls = v.TryGetValue("TeamClass", out var name) ? ShortLabel(name as string, 11) : "--";
            v[prefix + "Race"] = race ? v["RaceRemaining"] : "--";
            v[prefix + "Rank"] = rank;
            v[prefix + "Driver"] = f.Active > 0 ? ShortLabel(f.Driver, 19) : "--";
            v[prefix + "TeamTitle"] = "OUR CAR · #" + f.Number.TrimStart('#') + " " + cls;
            var stint = Record.Current;
            v[prefix + "Stint"] = stint == null ? "--" : (Record.FromStart ? "STINT " : "OBS. STINT ") +
                (Record.Actual.Count + 1).ToString("00", CultureInfo.InvariantCulture);
            var last = EngineerContext.Numeric(Indexed(read, "CarIdxLastLapTime", f.Player.Value));
            v[prefix + "Last"] = RacingTime(last);
            if (stint?.Best > 0 && _eligibleCrossing == _lap && _eligibleCrossing.HasValue &&
                stint.Pace.Last() == last) v[prefix + "Delta"] = last - stint.Best;
            var rain = EngineerContext.Numeric(read(EngineerContext.T + "Precipitation"));
            string surface = v.TryGetValue("Surface", out var label) && (string)label != "NA" ?
                ShortLabel(label as string, 10).ToUpperInvariant() : "--";
            v[prefix + "Weather"] = surface + " · " + (rain >= 0 && rain <= 1 ?
                (rain.Value * 100).ToString("0.#", CultureInfo.InvariantCulture) + "%" : "--");

            var slots = new List<CarSASlot>(10);
            if (traffic != null)
            {
                v[prefix + "TeamColor"] = Badge(traffic.PlayerSlot.ClassColorHex);
                int z = 0;
                foreach (var car in DrawOrder(traffic.AheadSlots.Take(5).Concat(traffic.BehindSlots.Take(5))))
                {
                    bool ahead = traffic.AheadSlots.Contains(car);
                    string original = "Track." + (ahead ? "Ahead" : "Behind") +
                        (Array.IndexOf(ahead ? traffic.AheadSlots : traffic.BehindSlots, car) + 1) + ".CarIdx";
                    if (!v.ContainsKey(original) || car.CarIdx == f.Player ||
                        !users.TryGetValue(car.CarIdx, out var user) || user != car.UserID ||
                        car.UserID <= 0) continue;
                    var pct = EngineerContext.Numeric(Indexed(read, "CarIdxLapDistPct", car.CarIdx));
                    if (!(pct >= 0 && pct < 1)) continue;
                    slots.Add(car);
                    string key = "Bar" + (++z) + ".";
                    var raw = EngineerContext.Integer(Indexed(read, "CarIdxClassPosition", car.CarIdx));
                    bool same = rank.HasValue && _currentRows.ContainsKey(car.CarIdx);
                    int pos = same ? _currentRows[car.CarIdx].EffectivePositionInClass : car.PositionInClass;
                    bool validRank = raw > 0 && pos > 0 && (same || raw == pos);
                    bool racing = validRank && race && same && car.LapDelta == 0 &&
                        (Equals(v.TryGetValue("Ahead.CarIdx", out var a) ? a : null, car.CarIdx) ||
                         Equals(v.TryGetValue("Behind.CarIdx", out var b) ? b : null, car.CarIdx));
                    v[key + "Rank"] = validRank ? "P" + pos : "--";
                    v[key + "Class"] = ShortLabel(car.ClassName, 9);
                    v[key + "Gap"] = Math.Abs(car.GapTrackSec) * (ahead ? 1 : -1);
                    v[key + "Color"] = Badge(car.ClassColorHex);
                    v[key + "Racing"] = racing;
                    v[key + "Threat"] = Conflict(car);
                    v[key + "Status"] = BarStatus(car, racing);
                }
            }

            foreach (string side in new[] { "Ahead", "Behind", "Leader" })
            {
                if (!v.TryGetValue(side + ".CarIdx", out var id)) continue;
                var row = _currentRows[(int)id];
                if (!users.TryGetValue(row.CarIdx, out var currentUser) || !(currentUser > 0) || row.UserID != currentUser) continue;
                string key = prefix + side + ".";
                bool self = row.CarIdx == f.Player;
                var slot = slots.FirstOrDefault(c => c.CarIdx == row.CarIdx && c.UserID == row.UserID);
                string context = row.IsInPit ? "IN PITS" :
                    slot?.StatusE == (int)CarSAStatusE.CompromisedOffTrack ?
                    (slot.SuspectPulseActive ? "OFF TRACK" : "LAP INVALID") : "";
                v[key + "Identity"] = self ? "OUR CAR" :
                    ShortLabel("#" + row.CarNumber.TrimStart('#') + " " + ShortLabel(row.Name, 22), 23);
                v[key + "Context"] = context;
                double? gap = v[side + ".GapSec"] as double?;
                if (!self && gap.HasValue)
                    v[key + "Distance"] = slot != null && slot.LapDelta != 0 ?
                        slot.LapDelta.ToString("+0;-0", CultureInfo.InvariantCulture) + "L" :
                        SignedGap(gap.Value, side != "Behind");
                if (side == "Leader")
                {
                    var us = _currentRows[f.Player.Value];
                    if (!self && row.BlendedPaceSec > 0 && us.BlendedPaceSec > 0)
                        v[key + "Delta"] = EngineerContext.Numeric(row.BlendedPaceSec - us.BlendedPaceSec);
                    var history = ClassField.FirstOrDefault(c => c.Position == 1 && c.Car == "#" + row.CarNumber);
                    v[key + "Bottom"] = history == null ? "--" : "STINT " + history.Length + " LAPS";
                    if (context == "" && history != null) v[key + "Context"] = history.Entries + " OBS. STOPS";
                }
                else
                {
                    v[key + "Delta"] = v[side + ".PaceDeltaSec"];
                    var fight = v[side + ".FightLaps"] as double?;
                    v[key + "Bottom"] = fight >= 0 && fight < 999 && Math.Ceiling(fight.Value) < 999 ?
                        "FIGHT IN " + Math.Ceiling(fight.Value) + " LAPS" : "LAST LAP " + RacingTime(row.LastLapSec);
                }
            }
            var seconds = Operation("StintRemainingSec") as double?;
            v[prefix + "Remaining"] = ShortClock(seconds);
            var reach = Operation("Reach") as double?;
            var pit = Operation("PitLap") as double?;
            var age = Operation("AgeSec") as double?;
            var target = Operation("Target") as double?;
            v[prefix + "FuelLine"] = reach >= 0 && pit > 0 ?
                reach.Value.ToString("0.0", CultureInfo.InvariantCulture) + " LAPS TO PIT · LAP " + pit : "--";
            bool measured = _inputs?.Measured.HasValue == true;
            v[prefix + "FuelDetail"] = Ready && !measured && Balance.HasValue && age >= 0 && (Clock.Value % 20 < 4 || !target.HasValue) ?
                (Ops.Assumed ? "ASSUMED " : "CONFIRMED ") + ShortClock(age) + " AGO" :
                (target.HasValue ? Ops.Mode + " TARGET · " + target.Value.ToString("0.00", CultureInfo.InvariantCulture) + " L/lap" : "TARGET  --");
            bool box = race && _lane == false && reach >= 0 && reach < 1 && !_skewSince.HasValue;
            bool due = race && _lane == false && Ready &&
                (!Balance.HasValue || Operation("Reminder") as bool? == true);
            v[prefix + "Box"] = box;
            v[prefix + "FuelDue"] = due;
            v[prefix + "Check"] = (box || seconds > 0 && seconds <= 600) && Ready && !AnyService(Ops) ?
                "NO SERVICES SELECTED" : Ready && wetness >= 4 && wetness <= 7 && Ops.Compound == "DRY" ?
                "DRY TYRES · WET TRACK" : "";
        }
    }
}
