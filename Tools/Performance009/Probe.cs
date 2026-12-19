// Test-only dependencies. Compile ONLY through Run.ps1.
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Diagnostics;
using LaunchPlugin.Messaging;
using SimHub.Plugins;

namespace GameReaderCommon
{
    public class GameData
    {
        public bool GameRunning = true;
        public string GameName = "IRacing";
        public Frame NewData = new Frame();
    }
    public class Frame
    {
        public double SpeedKmh = 72, TrackPositionPercent = .5;
        public int IsInPitLane;
        public string Gear = "2", SessionTypeName = "Race";
    }
}

namespace SimHub
{
    public static class Logging
    {
        public static Logger Current = new Logger();
        public class Logger { public void Info(string ignored) { } }
    }
}

namespace SimHub.Plugins
{
    public class PluginManager
    {
        public int Reads;
        public object Laps;
        public bool Fail;
        public float[] Lap;
        public int[] Surface;
        public bool[] Pit;
        public object GetPropertyValue(string key)
        {
            if (Fail) throw new InvalidOperationException();
            const string t = "DataCorePlugin.GameRawData.Telemetry.";
            switch (key)
            {
                case t + "CarIdxOnPitRoad": Reads++; return Pit;
                case t + "CarIdxTrackSurface": Reads++; return Surface;
                case t + "CarIdxLapDistPct": return Lap;
                case t + "LapDistPct": return .5;
                case t + "IsOnTrack": return true;
                case "DataCorePlugin.GameData.CompletedLaps": return Laps;
                default: return null;
            }
        }
    }
}

namespace LaunchPlugin
{
    public class PitEngine { public PitPhase CurrentPitPhase; }
    static class TrackLengthHelper
    {
        public static double ParseTrackLengthKm(object raw, double fallback) => 5;
    }
    public class LalaLaunch
    {
        public double Fuel_Delta_LitresCurrent, LiveLapsRemainingInRace, DeltaLaps, Pace_Last5LapAvgSec;
        public bool CanAffordToPush, IsFuelReady, IsPitWindowOpen, Pulse;
        public int PitStopsRequiredByFuel;
        public string CurrentFasterClassApproachLine;
        public bool ConsumeTrackMarkerCapturedPulse() { var value = Pulse; Pulse = false; return value; }
        public bool ConsumeTrackMarkerLengthDeltaPulse() => false;
        public bool ConsumeTrackMarkerLockedMismatchPulse() => false;
    }

    static class Probe
    {
        static void Check(bool ok) { if (!ok) throw new Exception("Probe mismatch"); }
        static long Allocated => AppDomain.CurrentDomain.MonitoringTotalAllocatedMemorySize;
        static SignalProvider sink;

        static void Measure(string label, Action step)
        {
            const int count = 10000;
            for (int i = 0; i < 1000; i++) step();
            var watch = new Stopwatch();
            for (int batch = 0; batch < 21; batch++)
            {
                int gen = GC.CollectionCount(0);
                long start = Allocated;
                watch.Restart();
                for (int i = 0; i < count; i++) step();
                watch.Stop();
                long bytes = Allocated - start;
                Console.WriteLine("{0},{1},{2},{3},{4}", label, batch, watch.ElapsedTicks,
                    bytes, GC.CollectionCount(0) - gen);
            }
        }

        static void Main()
        {
            AppDomain.MonitoringIsEnabled = true;
            Console.Error.WriteLine("CLR {0}, Stopwatch Hz {1}", Environment.Version, Stopwatch.Frequency);
            Console.WriteLine("case,batch,ticks,domainBytes,gen0");
            var host = new PluginManager();
            var plugin = new LalaLaunch();
            var shared = new SignalProvider(host, plugin);
            foreach (bool reuse in new[] { false, true })
            {
                Func<SignalProvider> get = () => reuse ? shared : new SignalProvider(host, plugin);
                host.Laps = null;
                Check(!get().TryGet<int>("CompletedLaps", out _));
                host.Fail = true;
                Check(!get().TryGet<int>("CompletedLaps", out _));
                host.Fail = false;
                foreach (int lap in new[] { 1, 20, 0 })
                {
                    host.Laps = lap;
                    plugin.IsFuelReady = lap > 0;
                    plugin.Pulse = true;
                    Check(get().TryGet<int>("completedlaps", out var n) && n == lap);
                    Check(get().TryGet<bool>("FuelIsReady", out var ready) && ready == plugin.IsFuelReady);
                    Check(get().TryGet<bool>("TrackMarkers.Pulse.Captured", out var pulse) && pulse);
                    Check(get().TryGet<bool>("TrackMarkers.Pulse.Captured", out pulse) && !pulse);
                }
                Measure("empty-" + reuse, () => sink = get());
                Measure("active-" + reuse, () => {
                    sink = get();
                    Check(sink.TryGet<int>("CompletedLaps", out _));
                    Check(sink.TryGet<bool>("FuelIsReady", out _));
                });
            }
            new Wide().Run();
            foreach (int slots in new[] { 1, 20, 60, 64 })
            {
                var engine = new RejoinAssistEngine(() => 20, () => 2, () => 2);
                var data = new GameReaderCommon.GameData();
                host.Surface = new int[slots];
                host.Pit = new bool[slots];
                host.Lap = new float[slots];
                if (slots > 1) host.Lap[1] = .4995f;
                Action step = () => {
                    host.Reads = 0;
                    engine.Update(data, host, false);
                    Check(host.Reads == 2 * (slots - 1));
                    Check(engine.CurrentThreatLevel == (slots == 1 ? ThreatLevel.CLEAR : ThreatLevel.DANGER));
                };
                Measure("scan-" + slots, step);
            }
        }
    }
}

namespace LaunchPlugin
{
    partial class Wide
    {
        public void Run()
        {
            var rows = new List<Tuple<string, string, string, string>>();
            for (int i = 0; i < 500; i++)
                rows.Add(Tuple.Create("P" + i.ToString("D4", CultureInfo.InvariantCulture), "", "xxxx", ""));
            var path = Path.Combine(Path.GetTempPath(), "perf009-" + Guid.NewGuid() + ".csv");
            try
            {
                foreach (int size in new[] { 10, 100, 1000 })
                {
                    string suffix = new string('x', size - 1).Replace("x", ",xxxx");
                    string header = "SimHubProperty" + suffix.Replace("xxxx", "00000000");
                    string[] seed = new string[501], expected = new string[501];
                    seed[0] = header;
                    expected[0] = header + ",00000001";
                    for (int i = 0; i < rows.Count; i++)
                    {
                        seed[i+1] = rows[i].Item1 + suffix;
                        expected[i+1] = seed[i+1] + ",xxxx";
                    }
                    var watch = new Stopwatch();
                    for (int batch = -1; batch < 21; batch++)
                    {
                        File.WriteAllLines(path, seed);
                        int gen = GC.CollectionCount(0);
                        long start = AppDomain.CurrentDomain.MonitoringTotalAllocatedMemorySize;
                        watch.Restart();
                        WriteSnapshotRollingWide(path, "00000001", rows);
                        watch.Stop();
                        long bytes = AppDomain.CurrentDomain.MonitoringTotalAllocatedMemorySize - start;
                        int collections = GC.CollectionCount(0) - gen;
                        var lines = File.ReadAllLines(path);
                        if (lines.Length != expected.Length) throw new Exception("Row count");
                        for (int i = 0; i < lines.Length; i++)
                            if (lines[i] != expected[i]) throw new Exception("History mismatch");
                        if (batch >= 0) Console.WriteLine("wide-{0},{1},{2},{3},{4}",
                            size, batch, watch.ElapsedTicks, bytes, collections);
                    }
                }
            }
            finally { File.Delete(path); }
        }
    }
}
