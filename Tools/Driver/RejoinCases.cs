using GameReaderCommon;
using SimHub.Plugins;
using static Runner;

namespace LaunchPlugin
{
    internal sealed class RejoinCases
    {
        const string Raw = "DataCorePlugin.GameRawData.";
        const string Telemetry = Raw + "Telemetry.";
        readonly PluginManager host = new PluginManager();
        readonly GameData game = new GameData();
        readonly RejoinAssistEngine engine = new RejoinAssistEngine(() => 60, () => 5, () => 2);
        readonly float[] gaps = { 0, 12 };
        readonly float[] positions = { .5f, .48f }; // 100 m behind, clear of distance thresholds

        RejoinCases()
        {
            host[Raw + "SessionData.WeekendInfo.TrackLength"] = "5 km";
            Set("PlayerCarIdx", 0);
            Set("CarIdxLapDistPct", positions);
            Set("CarIdxEstTime", gaps);
            Set("IsOnTrack", true);
        }

        void Set(string name, object value) => host[Telemetry + name] = value;

        ThreatLevel Tick(int ms = 0)
        {
            DateTime.Advance(ms);
            Set("LapDistPct", game.NewData.TrackPositionPercent);
            engine.Update(game, host, false);
            return engine.CurrentThreatLevel;
        }

        public static void Run()
        {
            Case("R.thresholds", () => new RejoinCases().Thresholds());
            Case("R.slots", () => new RejoinCases().Slots());
            Case("R.fallback", () => new RejoinCases().Fallback());
            Case("R.dropout", () => new RejoinCases().Dropout());
            Case("R.suppression", () => new RejoinCases().Suppression());
            Case("R.spin", () => new RejoinCases().Spin());
            Case("R.linger", () => new RejoinCases().Linger());
            Case("R.rewind", () => new RejoinCases().Rewind());
            for (ThreatLevel from = ThreatLevel.CAUTION; from <= ThreatLevel.DANGER; from++)
                for (ThreatLevel to = ThreatLevel.CLEAR; to < from; to++)
                    Demotion(from, to, () => new RejoinCases().Drop(from, to));
        }

        ThreatLevel Drop(ThreatLevel from, ThreatLevel to)
        {
            float[] seconds = { 12, 7, 3, 1 };
            gaps[1] = seconds[(int)from];
            Equal(from, Tick(), "seed");
            gaps[1] = seconds[(int)to];
            var first = Tick(10);
            if ((int)from - (int)to == 1)
            {
                int hold = new[] { 0, 1000, 800, 600 }[(int)from];
                // Accept only the complete current trace or the complete intended trace.
                Equal(first, Tick(hold - 1), "before hold");
                Equal(to, Tick(1), "at hold");
                Equal(to, Tick(1), "after hold");
                gaps[1] = seconds[(int)from];
                Equal(from, Tick(1));
                gaps[1] = seconds[(int)to];
                Equal(first, Tick(1));
                gaps[1] = seconds[(int)from];
                Equal(from, Tick(hold - 1), "interruption");
                gaps[1] = seconds[(int)to];
                Equal(first, Tick(2), "fresh demotion");
            }
            return first;
        }

        void Thresholds()
        {
            gaps[1] = 10;
            Equal(ThreatLevel.CLEAR, Tick());
            gaps[1] = 5;
            Equal(ThreatLevel.CAUTION, Tick(1));
            gaps[1] = 2;
            Equal(ThreatLevel.WARNING, Tick(1));
            gaps[1] = 1;
            Equal(ThreatLevel.DANGER, Tick(1));
            Equal(1d, engine.TimeToThreatSeconds);
        }

        void Slots()
        {
            positions[1] = float.NaN;
            Equal(ThreatLevel.CLEAR, Tick());
            positions[1] = .4f;
            gaps[1] = 1;
            Equal(99d, SampleAfter(0)); // far
            positions[1] = .48f;
            gaps[1] = .2f;
            Equal(99d, SampleAfter(0)); // spike
            Set("CarIdxEstTime", new float[] { 1 });
            Equal(ThreatLevel.CLEAR, Tick(800));
            Set("CarIdxEstTime", gaps);
            positions[1] = .499f;
            Set("CarIdxOnPitRoad", new[] { false, true });
            Equal(ThreatLevel.CLEAR, Tick());
            Set("CarIdxOnPitRoad", null);
            Set("CarIdxTrackSurface", new[] { 1, -1 });
            Equal(ThreatLevel.CLEAR, Tick());
            Set("CarIdxTrackSurface", null);
            Set("PlayerCarIdx", 1L);
            Equal(ThreatLevel.CLEAR, Tick());
            Set("PlayerCarIdx", 0);
            Equal(ThreatLevel.DANGER, Tick());
            Set("CarIdxLapDistPct", null);
            Equal(ThreatLevel.CLEAR, Tick());
            Equal(99d, engine.TimeToThreatSeconds);
        }


        void Fallback()
        {
            Set("CarIdxEstTime", null);
            Set("PlayerCarIdx", -1);
            game.NewData.SpeedKmh = 90;
            positions[1] = .484375f; // 78.125 m / 12.5 m/s
            Equal(ThreatLevel.CAUTION, Tick());
            Equal(6.25d, engine.TimeToThreatSeconds);
            Set("PlayerCarIdx", positions.Length);
            game.NewData.SpeedKmh = 0;
            positions[1] = .4999f;
            Equal(ThreatLevel.DANGER, Tick());
            Equal(99d, engine.TimeToThreatSeconds);
        }

        void Dropout()
        {
            gaps[1] = 1;
            Equal(ThreatLevel.DANGER, Tick());
            positions[1] = -1;
            Equal(1d, SampleAfter(799));
            Equal(99d, SampleAfter(1));
            Set("CarIdxLapDistPct", new float[0]);
            Equal(ThreatLevel.CLEAR, Tick());
        }

        double SampleAfter(int ms) { Tick(ms); return engine.TimeToThreatSeconds; }

        void Suppression()
        {
            Set("YawRate", 3d);
            game.NewData.IsInPitLane = 1;
            Tick();
            Equal(RejoinReason.InPit, engine.CurrentLogicCode);
            game.NewData.IsInPitLane = 0;
            Set("IsOnTrack", false);
            Tick();
            Equal(RejoinReason.None, engine.CurrentLogicCode);
            Equal(false, engine.IsSeriousIncidentActive);
            Set("IsOnTrack", true);
            Set("SessionState", 3);
            Tick();
            Equal(RejoinReason.RaceStart, engine.CurrentLogicCode);
            Set("SessionState", 4);
            engine.SetPitEngine(new PitEngine { CurrentPitPhase = PitPhase.ExitingPits });
            Tick();
            Equal(RejoinReason.PitExit, engine.CurrentLogicCode);
        }

        void Spin()
        {
            game.NewData.SpeedKmh = 50;
            Set("YawRate", 3d);
            gaps[1] = 5;
            Tick();
            Equal("SPIN - HOLD BRAKES!", engine.CurrentMessage);
            Set("YawRate", 0d);
            game.NewData.SpeedKmh = 51;
            Tick(2999);
            Equal("SPIN - REJOIN WHEN SAFE", engine.CurrentMessage);
            Tick(1);
            Equal("", engine.CurrentMessage);
            engine.TriggerMsgCxOverride();
            Tick(1);
            Equal(RejoinReason.MsgCxPressed, engine.CurrentLogicCode);
            engine.Reset();
            Equal(ThreatLevel.CLEAR, engine.CurrentThreatLevel);
            Equal(99d, engine.TimeToThreatSeconds);
            Equal(RejoinReason.None, engine.CurrentLogicCode);
            Equal(0d, engine.OverrideTimeSeconds);
        }

        void Linger()
        {
            game.NewData.SpeedKmh = 40;
            Set("PlayerTrackSurfaceMaterial", 15);
            Tick();
            Equal(RejoinReason.OffTrackLowSpeed, engine.DetectedReason);
            Tick(999);
            Equal(RejoinReason.None, engine.CurrentLogicCode);
            Tick(1);
            Equal(RejoinReason.OffTrackLowSpeed, engine.CurrentLogicCode);
            Set("PlayerTrackSurfaceMaterial", 0);
            Tick();
            Equal("", engine.CurrentMessage);
            Tick(5000);
            Equal(RejoinReason.OffTrackLowSpeed, engine.CurrentLogicCode);
            game.NewData.SpeedKmh = 61;
            Tick(1);
            Equal(RejoinReason.None, engine.CurrentLogicCode);
        }

        void Rewind()
        {
            game.NewData.TrackPositionPercent = .99;
            positions[1] = .99f;
            gaps[1] = 1;
            Tick();
            game.NewData.TrackPositionPercent = .01;
            Equal(ThreatLevel.DANGER, Tick(1));
            Equal(RejoinReason.None, engine.DetectedReason);
            game.NewData.TrackPositionPercent = .005;
            Tick(1);
            Equal(RejoinReason.WrongWay, engine.DetectedReason);
            engine.Reset();
            Tick(1);
            Equal(RejoinReason.None, engine.DetectedReason);
        }
    }
}
