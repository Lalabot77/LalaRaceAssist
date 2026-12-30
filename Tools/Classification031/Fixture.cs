using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SimHub.Plugins;
using State = LaunchPlugin.OpponentsEngine.NativeClassState;

// Host and upstream inputs are synthetic. Never link this file into the plugin.
namespace GameReaderCommon { public class GameData { } }
namespace SimHub.Plugins
{
    public class PluginManager : Dictionary<string, object>
    {
        public object GetPropertyValue(string key) => TryGetValue(key, out var value) ? value : null;
    }
}
namespace SimHub
{
    public class Logging
    {
        public static readonly Logging Current = new Logging();
        public void Info(string message) { }
        public void Warn(string message) { }
    }
}
namespace LaunchPlugin
{
    public class CarSAEngine
    {
        public struct FixedSectorValue { public bool HasValue; public double DurationSec; }
        public struct FixedSectorCacheSnapshot
        {
            public FixedSectorValue GetSector(int i) => throw new NotSupportedException();
        }
    }
    class CarSASlot
    {
        public int CarIdx, UserID, PositionInClass;
        public string ClassColor, ClassColorHex, CarNumber, Name;
        public bool IsValid, IsOnTrack;
        public double GapTrackSec;
    }
    static class NativeClassNameCatalogue
    {
        public static bool IsValidLabel(string text, out string label)
        {
            label = text;
            return !string.IsNullOrWhiteSpace(text);
        }
        public static string GenerateShortName(string label) => label;
        public static void LearnConfirmed(int id, string name, string label) { }
        public static int NextClassNameDiagnosticSequence() => 0;
    }

    class Fixture
    {
        const string Root = "DataCorePlugin.GameRawData.";
        const string T = Root + "Telemetry.";
        const string Y = Root + "SessionData.";
        const string D = Y + "DriverInfo.";
        const string Count = Y + "WeekendInfo.NumCarClasses";
        static string Row(int i) => D + "Drivers" + (i + 1).ToString("00", CultureInfo.InvariantCulture) + ".";
        static string Id(int i) => Row(i) + "CarClassID";
        readonly PluginManager PluginManager = new PluginManager();
        readonly OpponentsEngine _opponentsEngine = new OpponentsEngine();
        int[] _carSaClassPositionByIdx = { 2, 1, 3, 0 };
        class Config { public bool LeagueClassEnabled; }
        readonly Config Settings = new Config();
        readonly Dictionary<int, string> League = new Dictionary<int, string>();
        (bool Valid, string Name) ResolveLivePlayerLeagueClassInfo() => ResolveLeagueClassDriverInfo(10, "");
        (bool Valid, string Name) ResolveLeagueClassDriverInfo(int? user, string name)
            => League.TryGetValue(user ?? 0, out var label) ? (true, label) : (false, "");
        bool IsLeagueRaceContextClassPresentationActive() => Settings.LeagueClassEnabled && League.ContainsKey(10);
        // The absent race selector must return before any of these lookups.
        bool TryResolveCarIdxByIdentityKey(PluginManager pm, string key, out int idx) => throw new NotSupportedException();
        bool TryResolveH2HRaceCarIdxFromCarSa(string key, string number, string name, out int idx) => throw new NotSupportedException();
        string ResolveH2HNameFromCarSaCarIdx(int idx) => throw new NotSupportedException();
        string ResolveH2HCarNumberFromCarSaCarIdx(int idx) => throw new NotSupportedException();
        string ResolveH2HClassColorFromCarSaCarIdx(int idx) => throw new NotSupportedException();
        // PRODUCTION MEMBERS

        Fixture(int id = 7)
        {
            PluginManager[T+"PlayerCarIdx"] = 0;
            PluginManager[T+"CarIdxClassPosition"] = _carSaClassPositionByIdx;
            PluginManager[T+"CarIdxPosition"] = new[] { 2, 1, 3, 0 };
            PluginManager[T+"CarIdxTrackSurface"] = new[] { 3, 3, 3, 3 };
            PluginManager[T+"CarIdxLap"] = new[] { 4, 4, 4, 4 };
            PluginManager[T+"CarIdxLapDistPct"] = new[] { .5f, .7f, .3f, .9f };
            PluginManager[Count] = 1;
            for (int i = 0; i < 3; ++i) Entry(i, id);
        }

        // Synthetic eleven-entry group. Player is P8, the pace car is outside scoring.
        static Fixture Grid(int id)
        {
            var f = new Fixture(id);
            var scores = new[] { 8, 1, 2, 3, 4, 5, 6, 7, 9, 10, 11, 0 };
            for (int i = 0; i < 11; i++) f.Entry(i, id);
            f.Entry(11, 11);
            var pm = f.PluginManager;
            pm[D+"PaceCarIdx"] = 11;
            pm[T+"CarIdxPosition"] = scores;
            pm[T+"CarIdxClassPosition"] = f._carSaClassPositionByIdx = scores.ToArray();
            pm[T+"CarIdxTrackSurface"] = Enumerable.Repeat(3, 12).ToArray();
            pm[T+"CarIdxLap"] = Enumerable.Repeat(4, 12).ToArray();
            pm[T+"CarIdxLapDistPct"] = scores.Select(x => 1f - x / 13f).ToArray();
            pm[T+"PlayerCarPosition"] = 8;
            return f;
        }

        void Entry(int i, int id)
        {
            PluginManager[Row(i)+"CarIdx"] = i;
            PluginManager[Row(i)+"CarNumber"] = (i + 1).ToString();
            PluginManager[Row(i)+"CarClassColor"] = "0xffffff";
            PluginManager[Row(i)+"UserName"] = "Fixture " + i;
            PluginManager[Row(i)+"UserID"] = 10 + i;
            PluginManager[Row(i)+"CarID"] = 218;
            PluginManager[Id(i)] = id;
        }

        double now;
        void Tick(double seconds = 10, bool race = true, double left = 900)
        {
            now = seconds;
            _opponentsEngine.Update(null, PluginManager, true, race, 3, 80, 20, "test", false,
                false, .5, seconds, left, false, null, BuildRaceContextLeagueClassMatchDelegate());
        }

        bool Field(State state, int size) => _opponentsEngine.CurrentNativeClassState == state &&
            _opponentsEngine.CurrentClassRows(now).Count() == size;
        bool Empty => Field(State.Unresolved, 0) && !Ahead.IsValid && !Behind.IsValid &&
            _opponentsEngine.GetCurrentClassLeader() == null;
        OpponentsEngine.OpponentTargetOutput Ahead => _opponentsEngine.Outputs.Ahead1;
        OpponentsEngine.OpponentTargetOutput Behind => _opponentsEngine.Outputs.Behind1;
        bool Pit => _opponentsEngine.Outputs.PitExit.Valid;
        int Finish => ResolveRaceFinishLiveClassPosition(PluginManager, 0);
        int PlayerId => _opponentsEngine.CurrentNativeRoster.Single(r => r.CarIdx == 0).CarClassID;

        static int failures;
        static void Check(string label, bool result)
        {
            Console.WriteLine((result ? "PASS " : "FAIL ") + label);
            if (!result) failures++;
        }

        static int Main()
        {
            var f = new Fixture();
            f.Tick();
            Check("01 single, current P1 and both neighbours", f.Field(State.SingleClass, 3) &&
                f.Ahead.CarIdx == 1 && f.Behind.CarIdx == 2 && f.Pit &&
                f._opponentsEngine.GetCurrentClassLeader()?.CarIdx == 1);
            f.PluginManager[Count] = 2;
            f.PluginManager[Id(1)] = 8;
            f.Tick(11);
            Check("02 multi, exclude other class despite equal colour", f.Field(State.MultiClass, 2) &&
                !f.Ahead.IsValid && f.Behind.CarIdx == 2);

            f = new Fixture(0);
            f.Tick();
            Check("03 zero preserved, no cohort", f.Empty && f.PlayerId == 0 && !f.Pit);
            f = Grid(0);
            f.Tick(11);
            Check("04 only pace positive", f.Empty && f._opponentsEngine.CurrentNativeRoster.Count == 11 &&
                f._opponentsEngine.ObservedNativeClassCount == 0);
            f = Grid(7);
            f.Tick();
            Check("04 matched positive grid selects P7 and P9", f.Field(State.SingleClass, 11) &&
                f.Ahead.CarIdx == 7 && f.Behind.CarIdx == 8 && f.Ahead.PositionInClass == 7 &&
                f.Behind.PositionInClass == 9);
            foreach (var value in new object[] { "absent", null, -1, "invalid", "0", "2147483648" })
            {
                f = new Fixture();
                for (int i = 0; i < 3; ++i)
                    if (Equals(value, "absent")) f.PluginManager.Remove(Id(i));
                    else f.PluginManager[Id(i)] = value;
                f.Tick();
                int expected = Equals(value, -1) ? -1 : Equals(value, "0") ? 0 : int.MinValue;
                Check("05 " + (value ?? "null"), f.Empty && f.PlayerId == expected);
            }
            f = new Fixture();
            f.PluginManager.Remove(Id(2));
            f.Tick();
            Check("06 missing third ID blocks known pair", f.Empty);
            f.PluginManager[Id(2)] = 8;
            f.Tick(11);
            Check("07 count conflict", f.Empty && f._opponentsEngine.ObservedNativeClassCount == 2);
            f.PluginManager[Id(2)] = 7;
            f.PluginManager[T+"PlayerCarClassID"] = 8;
            f.PluginManager[D+"DriverCarClassID"] = 7;
            f.PluginManager[T+"CarIdxClass"] = new[] { 8, 8, 8, -1 };
            f.Tick(12);
            Check("07 player disagreement splits denominator and order",
                f.Field(State.SingleClass, 3) && f.GetNativePlayerClassDriverCount() == 0);
            f.PluginManager[T+"PlayerCarClassID"] = 0;
            Check("07 positive DriverInfo fallback", f.GetNativePlayerClassDriverCount() == 3);
            f = new Fixture();
            f.PluginManager.Remove(Row(2)+"CarNumber");
            f.Tick();
            Check("08 represented but incomplete identity", f.Empty);
            f.PluginManager.Remove(Row(2)+"CarIdx");
            f.Tick(11);
            Check("09 unseen row and low count can resolve prematurely", f.Field(State.SingleClass, 2));
            f.Entry(2, 8);
            f.Tick(12);
            Check("09 contradiction withdraws", f.Empty);
            f = Grid(0);
            // External ground truth is a deliberately single competition. No invented SDK flag.
            f.PluginManager[Y+"WeekendInfo.AIRosterName"] = "fixture";
            for (int i = 1; i < 11; i++) f.PluginManager[Row(i)+"CarIsAI"] = 1;
            f.Tick();
            Check("10 known single AI setup, equal scores still suppressed", f.Empty);
            f = new Fixture();
            f.PluginManager[Row(1)+"CarID"] = 99;
            f.Tick();
            Check("11 multiple models, one numeric class", f.Field(State.SingleClass, 3));

            f = new Fixture(0);
            f.Settings.LeagueClassEnabled = true;
            f.League[10] = "A";
            f.League[11] = "a";
            f.League[12] = "B";
            f.Tick();
            Check("12 resolved League with zero native IDs", f.Field(State.Unresolved, 2) &&
                f.Ahead.IsValid && !f.Behind.IsValid && f.Finish == 2);
            f.League.Remove(11);
            f.Tick(11);
            Check("13 partial League yields player-only computed P1", f.Field(State.Unresolved, 1) &&
                !f.Ahead.IsValid && f.Finish == 1);
            f.League.Remove(10);
            f.Tick(12);
            Check("13 unresolved player falls back to unresolved native", f.Empty);

            f = new Fixture();
            f.PluginManager[Row(1)+"IsSpectator"] = 1;
            f.Tick();
            Check("14 spectator flag alone does not filter a live row", f.Ahead.IsValid);
            f.PluginManager[Row(1)+"IsSpectator"] = 0;
            f.PluginManager[T+"CamCarIdx"] = 1;
            f.Tick(11);
            Check("15 camera cannot move player", f._opponentsEngine.CurrentNativePlayerCarIdx == 0 && f.Ahead.CarIdx == 1);
            f.PluginManager[Row(1)+"TeamID"] = 51;
            f.Tick(12);
            f.PluginManager[Row(1)+"UserID"] = 71;
            f.Tick(13);
            Check("16 team seat change updates user", f.Ahead.UserID == 71 && f.Ahead.TeamID == 51);
            f.Entry(3, 0);
            f.Tick(13.25);
            Check("17 late unknown withdraws race while off-pit prediction remains", f.Empty && f.Pit);
            f.Tick(14);
            Check("17 scheduled refresh clears prediction", !f.Pit);
            f = new Fixture();
            f.Tick();
            ((int[])f.PluginManager[T+"CarIdxTrackSurface"])[1] = -1;
            f.Tick(10.5);
            Check("18 disconnected row held invalid, excluded from fresh field",
                f.Field(State.SingleClass, 2) && !f.Ahead.IsValid && f.Ahead.CarIdx == -1 &&
                double.IsNaN(f.Ahead.GapToPlayerSec) && f._opponentsEngine.GetCurrentClassLeader() == null);
            f._opponentsEngine.Reset();
            Check("19 caller session reset", f.Empty && !f.Pit);
            ((int[])f.PluginManager[T+"CarIdxTrackSurface"])[1] = 3;
            f.Tick(1);
            Check("19 reconnect", f.Ahead.IsValid);
            Check("20 age and future rejected", !f._opponentsEngine.CurrentClassRows(2.01).Any() &&
                !f._opponentsEngine.CurrentClassRows(.99).Any());
            ((int[])f.PluginManager[T+"CarIdxTrackSurface"])[1] = -1;
            f.Tick(.9);
            Check("20 backward seek clears held identity", string.IsNullOrEmpty(f.Ahead.CarNumber));

            f = Grid(0);
            const string overall = "DataCorePlugin.GameData.PlayerLeaderboardPosition";
            f.PluginManager[overall] = 8;
            f._carSaClassPositionByIdx[0] = -1;
            // Move the player one place ahead of the last scoring update.
            ((float[])f.PluginManager[T+"CarIdxLapDistPct"])[0] = .5f;
            f.Tick();
            Check("21 overall only, progress order remains separate", f.Empty && f.Finish == 0 &&
                f._opponentsEngine.TryGetPlayerRaceState(out int rank, out int progress, out _) &&
                rank == 0 && progress == 7 && f.ResolveRaceFinishLiveOverallPosition(f.PluginManager) == 8);
            f.PluginManager.Remove(overall);
            f._carSaClassPositionByIdx[0] = 8;
            f.PluginManager.Remove(T+"PlayerCarPosition");
            f.PluginManager.Remove(T+"CarIdxPosition");
            f.Tick(11);
            Check("22 indexed seed survives without computed rank", f.Empty && f.Finish == 8 &&
                f.ResolveRaceFinishLiveOverallPosition(f.PluginManager) == 0 &&
                !f._opponentsEngine.TryGetComputedEffectivePositionInClassByCarIdx(0, out _));
            f.PluginManager[T+"PlayerCarClassPosition"] = 3;
            Check("22 native live finish prefers positive scalar on disagreement", f.Finish == 3);
            f.PluginManager.Remove(Row(0)+"CarNumber");
            f.Tick(12);
            Check("23 invalid player identity clears roster", f.Empty && f._opponentsEngine.CurrentNativePlayerCarIdx == -1);
            f = new Fixture();
            foreach (var key in f.PluginManager.Keys.Where(k => k.StartsWith(D)).ToArray()) f.PluginManager.Remove(key);
            f.Tick();
            Check("23 missing DriverInfo", f.Empty && f._opponentsEngine.CurrentNativeRoster.Count == 0);
            f = new Fixture();
            f.Tick();
            f.PluginManager[Id(0)] = 0;
            f.PluginManager[T+"SessionState"] = 5;
            f.Tick(20, left: 0);
            Check("24 flag, final suppression can retain prior prediction", f.Empty && f.Pit && f.Finish == 2);
            f.PluginManager[T+"SessionState"] = 6;
            f.Tick(21, false, 0);
            Check("24 caller exits race on cooldown, predictor reset", !f.Pit && f.Empty);

            f = new Fixture(4113);
            f.PluginManager[T+"PlayerCarClass"] = 4113;
            for (int i = 0; i < 3; i++) f.PluginManager[Row(i)+"CarClassShortName"] = "Example";
            f.Tick();
            Check("25 numeric PlayerCarClass stringified for label path", f.Field(State.SingleClass, 3) &&
                f.GetNativePlayerClassDriverCount() == 0);
            f.PluginManager[T+"PlayerCarClass"] = "Example";
            f.PluginManager[Id(0)] = 0;
            f.Tick(11);
            Check("25 label count is not membership", f.Empty && f.GetNativePlayerClassDriverCount() == 3);
            f = new Fixture();
            f.PluginManager[T+"CarIdxLapDistPct"] = new[] { .5f, .7f };
            f.Tick();
            Check("26 array too short for represented entrant", f.Empty);
            f = new Fixture();
            f.PluginManager[Row(2)+"CarIdx"] = 1;
            f.PluginManager[Id(2)] = 99;
            f.Tick();
            Check("26 duplicate index skipped before conflict check", f.Field(State.SingleClass, 2));
            f = new Fixture();
            f.PluginManager[Count] = 0;
            f.Tick();
            Check("26 zero count", f.Empty);
            f = new Fixture();
            f._carSaClassPositionByIdx[0] = 0;
            f.Tick();
            Check("27 computed rank remains when official rank drops", f.Field(State.SingleClass, 3) &&
                f._opponentsEngine.TryGetComputedEffectivePositionInClassByCarIdx(0, out int computed) &&
                computed == 2);
            f = new Fixture(0);
            f.PluginManager[T+"PlayerCarIdx"] = 1;
            f.Tick();
            var h = new H2HEngine();
            var front = f.BuildH2HRaceSelector(f.PluginManager, f.Ahead, null);
            var rear = f.BuildH2HRaceSelector(f.PluginManager, f.Behind, null);
            var empty = f.BuildH2HTrackSelector(Array.Empty<CarSASlot>(), "#FFFFFF");
            var physical = new CarSASlot { CarIdx = 2, UserID = 12, PositionInClass = 3, IsValid = true,
                IsOnTrack = true, ClassColor = "0xffffff", ClassColorHex = "#FFFFFF", CarNumber = "3",
                Name = "Fixture 2", GapTrackSec = double.NaN };
            var track = f.BuildH2HTrackSelector(new[] { physical }, "#FFFFFF");
            void Compare(int player)
            {
                h.Update(10, player, 0, (float[])f.PluginManager[T+"CarIdxLapDistPct"],
                    (int[])f.PluginManager[T+"CarIdxLap"], 80, 80, 0, null, null,
                    f._carSaClassPositionByIdx, null, front, rear, empty, track);
            }
            Compare(1);
            Check("28 absent selectors default to index zero", f.Empty && front.CarIdx == 0 &&
                rear.CarIdx == 0 && empty.CarIdx == 0 && string.IsNullOrEmpty(front.IdentityKey));
            Check("28 nonzero player, false race and track targets", h.Outputs.Race.Ahead.Valid &&
                h.Outputs.Race.Behind.Valid && h.Outputs.Track.Ahead.Valid &&
                h.Outputs.Race.Ahead.CarIdx == 0 && h.Outputs.Race.Behind.CarIdx == 0 &&
                h.Outputs.Race.Ahead.LiveGapSec != 0 && h.Outputs.Race.Ahead.PositionInClass == 2);
            Check("28 colour-only track selection, missing gap becomes zero", track.CarIdx == 2 &&
                h.Outputs.Track.Behind.Valid && h.Outputs.Track.Behind.LiveGapSec == 0);
            Compare(0);
            Check("28 player zero self guard masks empty selector", !h.Outputs.Race.Ahead.Valid &&
                !h.Outputs.Race.Behind.Valid && !h.Outputs.Track.Ahead.Valid);
            ((float[])f.PluginManager[T+"CarIdxLapDistPct"])[0] = -1;
            Compare(1);
            Check("28 invalid index zero progress blocks false validity", !h.Outputs.Race.Ahead.Valid);
            return failures == 0 ? 0 : 1;
        }
    }
}
