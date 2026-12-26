using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using GameReaderCommon;
using SimHub.Plugins;

namespace Lala.Development
{
    // A single callback builds each row. Published rows contain values only.
    internal sealed class TransportSample
    {
        internal DateTime Utc;
        internal long Tick, Sequence;
        internal int Thread;
        internal double ReadMs;
        internal bool FrameFault, CallbackManager, HasFrame, HasManager, HasStatus, HasMetadata;
        internal string FrameRaw, FrameState, FrameMode, DataCore, ManagerId, StatusId;
        internal string Mode = "Unknown", ModeAfter, ManagerState = "Unavailable";
        internal string StatusState = "Unavailable", File, Car, Track, Description, Faults, Reader;
        internal int? Position, Total, Speed, Min, Max;
        internal bool? Timestamps, UseTimestamps, Paused;

        internal const string Header =
            "Utc,ElapsedMs,Instance,Sequence,Thread,ReadMs,CallbackManager,HasFrame,FrameRaw,FrameState,FrameMode,DataCore," +
            "HasManager,ManagerIdentity,ManagerMode,ModeAfter,ManagerState,HasStatus,StatusIdentity,StatusState," +
            "File,HasMetadata,Car,Track,Description,Position,TotalRecords,HasTimestamps,UseTimestamps,Speed,IsPaused,RangeMin,RangeMax,Faults,Reader";

        internal string Csv(Guid instance, long origin)
        {
            object[] values = {
                Utc.ToString("o", CultureInfo.InvariantCulture), (Tick - origin) * 1000.0 / Stopwatch.Frequency,
                instance.ToString("N"), Sequence, Thread, ReadMs, CallbackManager, HasFrame, FrameRaw, FrameState,
                FrameMode, DataCore, HasManager, ManagerId, Mode, ModeAfter, ManagerState, HasStatus, StatusId,
                StatusState, File, HasMetadata, Car, Track, Description, Position, Total, Timestamps, UseTimestamps,
                Speed, Paused, Min, Max, Faults, Reader
            };
            return string.Join(",", Array.ConvertAll(values, v => "\"" +
                (Convert.ToString(v, CultureInfo.InvariantCulture) ?? "").Replace("\"", "\"\"") + "\""));
        }
    }

    internal sealed class TransportProbe
    {
        // Retain the first baseline in addition to the last ~17 minutes at 2 Hz.
        internal const int Capacity = 2048;
        private readonly Queue<TransportSample> history = new Queue<TransportSample>(Capacity);
        private TransportSample first;
        private readonly Guid instance;
        private readonly long origin = Stopwatch.GetTimestamp();
        private readonly string pending;
        private readonly HashSet<string> disabled = new HashSet<string>();
        private WeakReference manager, status;
        internal readonly TrialExchange Trial;

        internal void Consider(TransportSample row, PluginManager plugin) =>
            Trial.Observe(row, plugin, manager, status);

        internal TransportProbe(Guid id, string directory)
        {
            instance = id;
            Directory.CreateDirectory(directory);
            pending = Path.Combine(directory, id.ToString("N") + ".pending");
            using (var writer = new StreamWriter(new FileStream(pending, FileMode.CreateNew, FileAccess.Write),
                new UTF8Encoding(false)))
                writer.WriteLine(TransportSample.Header);
            Trial = new TrialExchange(pending, origin);
        }

        internal void Append(TransportSample row)
        {
            if (first == null) first = row;
            if (history.Count == Capacity) history.Dequeue();
            history.Enqueue(row);
        }

        // Only after detaching this session from publication. Sample history is written once at End.
        internal void Finish()
        {
            try
            {
                using (var writer = new StreamWriter(pending, true, new UTF8Encoding(false)))
                {
                    if (first != null && history.Peek() != first) writer.WriteLine(first.Csv(instance, origin));
                    foreach (var row in history) writer.WriteLine(row.Csv(instance, origin));
                }
                File.Move(pending, Path.ChangeExtension(pending, ".csv"));
            }
            finally { Trial.Export(); }
        }

        private static string Clip(string value, int limit = 180)
        {
            if (value == null) return null;
            if (value.Length > limit) value = value.Substring(0, limit);
            return value.Replace('\r', ' ').Replace('\n', ' ').Replace('\0', ' ');
        }

        // One exception per field per mode per lifetime. An idle failure must not suppress a Replay read.
        private T Read<T>(TransportSample row, string field, Func<T> read)
        {
            string key = field + "/" + row.Mode;
            if (disabled.Contains(key))
            {
                row.Faults += field + ":disabled|";
                return default(T);
            }
            try { return read(); }
            catch (Exception ex)
            {
                disabled.Add(key);
                row.Faults += field + ":" + Clip(ex.GetType().FullName) + ":" + Clip(ex.Message) + "|";
                return default(T);
            }
        }

        private static string Identity(ref WeakReference prior, object value)
        {
            if (value == null) return "Absent";
            object previous = prior?.Target;
            string result = prior == null ? "First" : previous == null ? "PreviousCollected" :
                ReferenceEquals(previous, value) ? "Same" : "Changed";
            prior = new WeakReference(value);
            return result;
        }

        private static string ModeName(ReplayModes? value)
        {
            switch (value)
            {
                case ReplayModes.Live: return "Live";
                case ReplayModes.Replay: return "Replay";
                case ReplayModes.Record: return "Record";
                default: return "Unknown";
            }
        }

        internal TransportSample Capture(PluginManager plugin, GameData data, long tick, long sequence)
        {
            var row = new TransportSample {
                Utc = DateTime.UtcNow, Tick = tick, Thread = Environment.CurrentManagedThreadId,
                Sequence = sequence, CallbackManager = plugin != null
            };
            var frame = Read(row, "NewData", () => data?.NewData);
            row.HasFrame = frame != null;
            if (row.HasFrame) row.FrameRaw = Read(row, "FrameMode", () => Clip(frame.ReplayMode));
            row.FrameFault = row.Faults != null;
            if (plugin == null) return row;

            row.DataCore = Read(row, "DataCore", () =>
                Clip(plugin.GetPropertyValue("DataCorePlugin.GameData.ReplayMode")?.ToString()));
            string beforeManager = row.Faults;
            var game = Read(row, "GameManager", () => plugin.GameManager);
            row.HasManager = game != null;
            row.ManagerId = Identity(ref manager, game);
            if (!row.HasManager)
            {
                row.ManagerState = row.Faults != beforeManager ? "Fault" : "NoManager";
                return row;
            }

            row.Mode = ModeName(Read<ReplayModes?>(row, "Mode", () => game.ReplayMode));
            string beforeStatus = row.Faults;
            var replay = Read(row, "Status", () => game.GetReplayStatus());
            row.HasStatus = replay != null;
            row.StatusId = Identity(ref status, replay);
            if (row.HasStatus)
            {
                row.File = Read(row, "File", () => Clip(Path.GetFileName(replay.FileName)));
                row.Position = Read<int?>(row, "Position", () => replay.Position);
                row.Total = Read<int?>(row, "Total", () => replay.TotalRecords);
                row.Timestamps = Read<bool?>(row, "Timestamps", () => replay.HasTimestamps);
                row.UseTimestamps = Read<bool?>(row, "UseTimestamps", () => replay.UseTimestamps);
                row.Speed = Read<int?>(row, "Speed", () => replay.ReplaySpeedMultiplier);
                row.Paused = Read<bool?>(row, "Paused", () => replay.IsPaused);
                row.Min = Read<int?>(row, "Min", () => replay.RangeMin);
                row.Max = Read<int?>(row, "Max", () => replay.RangeMax);
                var meta = Read(row, "Metadata", () => replay.Metadata);
                row.HasMetadata = meta != null;
                if (row.HasMetadata)
                {
                    row.Reader = Read(row, "Reader", () => Clip(meta.GameAndReader));
                    row.Car = Read(row, "Car", () => Clip(meta.CarModel));
                    row.Track = Read(row, "Track", () => Clip(meta.TrackName));
                    row.Description = Read(row, "Description", () => Clip(meta.Description));
                }
            }

            row.ModeAfter = ModeName(Read<ReplayModes?>(row, "ModeAfter", () => game.ReplayMode));
            row.ManagerState = row.Mode == "Unknown" || row.ModeAfter == "Unknown" ? "Unknown" :
                row.Mode != row.ModeAfter ? "Changing" : "Observed";
            if (row.ManagerState != "Observed") row.StatusState = "Uncertain";
            else if (!row.HasStatus) row.StatusState = row.Faults != beforeStatus ? "Fault" : "Absent";
            else if (row.Mode != "Replay") row.StatusState = "OutsideReplay";
            else if (row.Position < 0 || row.Total <= 0 || row.Position > row.Total ||
                row.Min < 0 || row.Max < row.Min || row.Max > row.Total || row.Speed <= 0 ||
                (row.UseTimestamps == true && row.Timestamps == false)) row.StatusState = "Inconsistent";
            else row.StatusState = string.IsNullOrWhiteSpace(row.File) || !row.Position.HasValue ||
                !row.Total.HasValue || !row.Speed.HasValue || !row.Paused.HasValue ||
                !row.Timestamps.HasValue || !row.UseTimestamps.HasValue ? "Incomplete" : "Populated";
            return row;
        }
    }
}
