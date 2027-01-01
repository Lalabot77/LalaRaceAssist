using System;
using System.Collections.Generic;
using System.Linq;
using State = LaunchPlugin.OpponentsEngine.NativeClassState;
using Side = LaunchPlugin.H2HEngine.H2HParticipantOutput;
using Selector = LaunchPlugin.H2HEngine.TargetSelector;

namespace LaunchPlugin
{
    partial class Fixture
    {
        readonly Dictionary<string, Func<object>> getters = new Dictionary<string, Func<object>>();
        void AttachCore(string key, Func<object> read) => getters.Add(key, read);
        string ResolveRaceContextClassColor(int? user, string name, string fallback) => fallback;
        string ResolveRaceContextClassColorHex(int? user, string name, string fallback) => fallback;

        static bool Withdrawn(Side row) => !row.Valid && row.CarIdx == -1 && row.PositionInClass == 0 &&
            double.IsNaN(row.LiveGapSec) && row.LapRef == 0 && row.ActiveSegment == 0 &&
            row.LastLapSec == 0 && row.BestLapSec == 0 && row.LastLapDeltaToBestSec == 0 &&
            row.LiveDeltaToBestSec == 0 && row.LastLapDeltaToPlayerSec == 0 && row.LastLapColor == "#FFFFFF" &&
            Enumerable.Range(0, 6).All(i => row.GetSegmentState(i) == 0 && row.GetSegmentDeltaSec(i) == 0);

        static bool Clear(Side row) => Withdrawn(row) && row.IdentityKey == "" && row.Name == "" &&
            row.CarNumber == "" && row.ClassColor == "" && row.UserID == 0;

        static CarSASlot Physical(int i, double gap) => new CarSASlot
        {
            IsOnTrack = true, IsValid = true, CarIdx = i, CarNumber = (i+1).ToString(),
            UserID = 10+i, ClassColorHex = "#FFFFFF", Name = "Fixture " + i, GapTrackSec = gap
        };

        static bool ReadSectors(int idx, out CarSAEngine.FixedSectorCacheSnapshot snapshot)
        {
            var s = new CarSAEngine.FixedSectorValue(true, 12 + idx);
            snapshot = new CarSAEngine.FixedSectorCacheSnapshot(s, s, s, s, s, s);
            return true;
        }

        void TargetCases()
        {
            var h = new H2HEngine();
            var race = h.Outputs.Race;
            var track = h.Outputs.Track;
            var rows = new[] { race.Ahead, race.Behind, track.Ahead, track.Behind };
            var pct = (float[])PluginManager[T+"CarIdxLapDistPct"];
            var laps = (int[])PluginManager[T+"CarIdxLap"];
            var times = new[] { 81d, 82d, 83d };
            var positions = _carSaClassPositionByIdx;
            var ahead = Physical(1, 3);
            var behind = Physical(2, -4);
            Selector Track(CarSASlot car) => BuildH2HTrackSelector(PluginManager, new[] { car }, "#FFFFFF");
            void Update(int player, double time, Selector ra, Selector rb, Selector ta, Selector tb)
                => h.Update(time, player, 2, pct, laps, 80, 80, 0, times, times, positions, ReadSectors, ra, rb, ta, tb);
            void Both(Selector a, Selector b, double time = 11) => Update(0, time, a, default, b, default);
            var cars = new CarSAOutputs(5, 5) { Valid = true };
            cars.PlayerSlot.ClassColor = "#FFFFFF";
            void Current(double time)
            {
                Tick(time);
                var color = GetH2HTrackPlayerColor(PluginManager, cars, 0, (int[])PluginManager[T+"CarIdxTrackSurface"]);
                Update(0, time, BuildH2HRaceSelector(Ahead), BuildH2HRaceSelector(Behind),
                    BuildH2HTrackSelector(PluginManager, new[] { ahead }, color),
                    BuildH2HTrackSelector(PluginManager, new[] { behind }, color));
            }
            foreach (var family in new[] { "H2HRace", "H2HTrack" })
            {
                var selected = family == "H2HRace" ? race : track;
                AttachH2HTargetExports(family, "Ahead", () => selected.Ahead, true);
                AttachH2HTargetExports(family, "Behind", () => selected.Behind, true);
            }
            Check("29 initial targets empty", rows.All(Clear));
            Current(10);
            Check("29 player zero, valid live neighbours both directions", rows.All(x => x.Valid) &&
                race.Ahead.CarIdx == 1 && race.Behind.CarIdx == 2 && track.Ahead.LiveGapSec == 3 &&
                track.Behind.LiveGapSec == 4 && race.Ahead.LiveGapSec > 15 && race.Behind.LiveGapSec > 15);
            Check("29 comparison and six sectors populated", rows.All(x => x.BestLapSec > 0 &&
                x.LastLapDeltaToPlayerSec != 0 && Enumerable.Range(0,6).All(i =>
                x.GetSegmentState(i) == 2 && x.GetSegmentDeltaSec(i) == x.CarIdx)));
            var r = BuildH2HRaceSelector(Ahead);
            var t = Track(ahead);
            Update(0, 11, default, default, default, default);
            Check("30 immediate all-side withdrawal", rows.All(Clear));
            Check("30 exported withdrawal", getters.Count == 4 * 29 && getters.All(g =>
            {
                object v = g.Value();
                if (g.Key.EndsWith(".LiveGapSec")) return double.IsNaN((double)v);
                if (g.Key.EndsWith(".CarIdx")) return (int)v == -1;
                if (g.Key.EndsWith(".LastLapColor")) return (string)v == "#FFFFFF";
                return Equals(v, false) || Equals(v, 0) || Equals(v, 0d) || Equals(v, "");
            }));
            Check("30 player PB survives loss of both comparisons", race.Player.BestLapSec == 80 &&
                track.Player.LastLapColor == "#00FF00" && race.Player.LastLapColor == "#00FF00");
            foreach (var bad in new[] { new Selector { CarIdx = 1 }, new Selector { IdentityKey = "key" },
                new Selector { CarIdx = 1, CarNumber = "1", ClassColor = "#FFFFFF", IdentityKey = "key" },
                new Selector { CarIdx = 1, Selection = H2HEngine.TargetSelection.Live, IdentityKey = "key" } })
            {
                Both(r,t);
                Both(bad,bad);
                Check("31 incomplete or implicit selection", rows.All(Clear));
            }
            var incomplete = Physical(1, 0);
            incomplete.CarNumber = "";
            var missing = new OpponentsEngine.OpponentTargetOutput { IsValid = true, CarIdx = 1, CarNumber = "1" };
            Both(BuildH2HRaceSelector(missing), Track(incomplete));
            Check("31 incomplete owner identity", rows.All(Clear));
            var invalidHold = r;
            invalidHold.Selection = H2HEngine.TargetSelection.Held;
            Both(invalidHold, invalidHold);
            Check("31 held selector must relinquish the index", rows.All(Clear));
            var other = Physical(1, 1);
            other.ClassColorHex = "#112233";
            Both(default, Track(other));
            Check("31 different track colour", rows.All(Clear));
            Both(default, BuildH2HTrackSelector(PluginManager, new[] { ahead }, ""));
            Check("31 no active player track context", rows.All(Clear));
            Update(1, 12, r, default, t, default);
            Check("31 reject self", rows.All(Clear));
            Update(-1, 13, r, default, t, default);
            Check("31 no player", rows.All(Clear));

            foreach (double gap in new[] { double.NegativeInfinity, double.PositiveInfinity, double.NaN })
            {
                Both(r, Track(Physical(1, gap)));
                Check("32 nonfinite Track gap, usable target", track.Ahead.Valid &&
                    double.IsNaN(track.Ahead.LiveGapSec) && track.Ahead.BestLapSec == 82);
            }
            times[1] = double.NaN;
            Both(r,t);
            Check("32 live rival without last lap cannot support pace comparison", new[] { race.Ahead, track.Ahead }.All(
                x => x.Valid && x.LastLapSec == 0 && x.LastLapDeltaToPlayerSec == 0 && x.LiveGapSec > 0));
            times[1] = 82;
            pct[1] = pct[0];
            Both(r, Track(Physical(1, 0)));
            Check("32 valid zero in both families", race.Ahead.Valid && track.Ahead.Valid &&
                race.Ahead.LiveGapSec == 0 && track.Ahead.LiveGapSec == 0);
            pct[1] = float.NaN;
            Both(r,t);
            Check("32 invalid target progress clears timing and sectors", rows.All(Clear));
            pct[1] = .7f;
            laps[0] = -1;
            Both(r,t);
            Check("32 missing player lap", rows.All(Clear));
            laps[0] = 4;
            Both(r,t);
            Check("33 recovery", race.Ahead.Valid && track.Ahead.Valid);
            Both(BuildH2HRaceSelector(Behind), Track(behind));
            Check("33 new rival uses own identity, time and sector cache", new[] { race.Ahead, track.Ahead }.All(
                x => x.Valid && x.UserID == 12 && x.LastLapSec == 83 && x.GetSegmentDeltaSec(0) == 2));
            pct[1] = .01f;
            Both(r,t,20);
            pct[1] = .2f;
            Both(r,t,30);
            Check("33 lap reference active", race.Ahead.LiveDeltaToBestSec != 0 && track.Ahead.LiveDeltaToBestSec != 0);
            var relief = r;
            var replacement = t;
            relief.UserID = replacement.UserID = 91;
            relief.Name = replacement.Name = "Relief";
            Both(relief,replacement,31);
            Check("33 new driver at same index restarts delta", new[] { race.Ahead, track.Ahead }.All(
                x => x.LiveDeltaToBestSec == 0 && x.UserID == 91 && x.Name == "Relief"));
            pct[1] = .01f;
            Both(r,t,40);
            pct[1] = .2f;
            Both(r,t,50);
            Both(r,t,47);
            Check("34 backward seek retires timing history", race.Ahead.LiveDeltaToBestSec == 0 &&
                track.Ahead.LiveDeltaToBestSec == 0);
            Both(r,t,double.NaN);
            Check("34 invalid session time withdraws all targets", rows.All(Clear));
            Both(r,t,48);
            h.Reset();
            Check("34 session reset", rows.All(Clear) && race.Player.BestLapSec == 0 && track.Player.LastLapSec == 0);

            pct[1] = .7f;
            Current(60);
            PluginManager[Id(1)] = 0;
            Current(61);
            Check("35 race authority withdrawn, physical selection independent", Clear(race.Ahead) &&
                Clear(race.Behind) && track.Ahead.Valid && track.Behind.Valid);
            PluginManager[Id(1)] = 7;
            Current(62);
            Check("35 membership recovery", rows.All(x => x.Valid));
            var surface = (int[])PluginManager[T+"CarIdxTrackSurface"];
            surface[1] = -1;
            ahead.DebugBlinkHeld = true;
            Current(62.5);
            Check("36 owner hold has cosmetics only, Track withdraws", Withdrawn(race.Ahead) &&
                race.Ahead.CarNumber == "2" && race.Ahead.IdentityKey != "" && Clear(track.Ahead));
            pct[0] = -1;
            Both(BuildH2HRaceSelector(Ahead),t,63);
            Check("36 lost player context retires owner hold", rows.All(Clear));
            pct[0] = .5f;
            Current(65);
            Check("36 expiry", Clear(race.Ahead) && Clear(track.Ahead));
            surface[1] = 3;
            ahead.DebugBlinkHeld = false;
            Current(66);
            Check("36 reconnect", rows.All(x => x.Valid));
            // A cached CarSA slot can outlive its DriverInfo row.
            PluginManager.Remove(Row(1)+"CarIdx");
            Both(default, Track(ahead), 66.1);
            Check("38 cached Track target without a current row", Clear(track.Ahead));
            Entry(1,7);
            PluginManager[Row(1)+"CarNumber"] = "92";
            Both(default, Track(ahead), 66.2);
            Check("38 cached slot belongs to the previous number", Clear(track.Ahead));
            Entry(1,7);
            PluginManager[Row(1)+"UserName"] = "Relief";
            ahead.UserID = 81;
            PluginManager[Row(1)+"UserID"] = 81;
            Current(66.3);
            Check("38 same-index name refresh despite cached cosmetics", track.Ahead.Name == "Relief"
                && race.Ahead.Name == "Relief" && track.Ahead.UserID == 81);
            Entry(1,7);
            ahead.UserID = 11;
            Current(66.4);
            PluginManager.Remove(Row(0)+"CarNumber");
            Current(66.5);
            Check("39 player identity loss despite cached colour", rows.All(Clear) && track.Player.BestLapSec == 80);
            Entry(0,7);
            Current(66.6);
            Check("39 player identity recovery", rows.All(x => x.Valid));
            surface[0] = -1;
            Current(66.7);
            Check("39 frozen progress after player leaves world", Clear(track.Ahead) && Clear(track.Behind));
            surface[0] = 3;
            for (int cycle = 0; cycle < 3; ++cycle)
            {
                Current(66.71 + cycle * .06);
                Check("40 repeated live recovery", rows.All(x => x.Valid));
                pct[1] = -1;
                Both(r, t, 66.72 + cycle * .06);
                Check("40 repeated withdrawal", rows.All(Clear));
                pct[1] = .7f;
            }
            var noRank = r;
            var noTrackRank = t;
            noRank.PositionInClass = noTrackRank.PositionInClass = 0;
            int priorRank = positions[1];
            positions[1] = 0;
            Both(noRank, noTrackRank,66.9);
            Check("41 no previous position when both rank sources disappear", race.Ahead.Valid && track.Ahead.Valid
                && race.Ahead.PositionInClass == 0 && track.Ahead.PositionInClass == 0);
            positions[1] = priorRank;
            h.Update(66.95, 0, 2, null, laps, 80, 80, 0, times, times, positions, ReadSectors, r, r, t, t);
            Check("41 missing progress array", rows.All(Clear));
            Check("41 probe distinguishes unavailable and zero", FormatCsvDouble(double.NaN, "F3") == ""
                && FormatCsvDouble(0, "F3") == "0.000");
            Check("42 snapshot preserves NaN and measured zero", SnapshotValueToString(double.NaN) == "NaN"
                && SnapshotValueToString(0d) == "0" && getters.Keys.All(key => ResolvePropertySnapshotGroup(key) == "CarOppH2H"));
            bool rejected = false;
            try { TimeSpan.FromSeconds(track.Ahead.LiveGapSec); }
            catch (ArgumentException) { rejected = true; }
            Check("42 .NET time conversion requires a guard", rejected && TimeSpan.FromSeconds(0) == TimeSpan.Zero);
            PluginManager[T+"PlayerCarIdx"] = 1;
            Tick(67);
            Update(1, 67, BuildH2HRaceSelector(Ahead), BuildH2HRaceSelector(Behind), default, Track(Physical(0,-2)));
            Check("37 first position, selected zero behind", Field(State.SingleClass, 3) && Clear(race.Ahead) &&
                Clear(track.Ahead) && race.Behind.Valid && track.Behind.Valid &&
                race.Behind.CarIdx == 0 && track.Behind.CarIdx == 0);
            PluginManager[T+"PlayerCarIdx"] = 2;
            Tick(68);
            Update(2, 68, BuildH2HRaceSelector(Ahead), BuildH2HRaceSelector(Behind), Track(Physical(0,2)), default);
            Check("37 last position, selected zero ahead", Field(State.SingleClass, 3) && Clear(race.Behind) &&
                Clear(track.Behind) && race.Ahead.Valid && track.Ahead.Valid &&
                race.Ahead.CarIdx == 0 && track.Ahead.CarIdx == 0);
        }
    }
}
