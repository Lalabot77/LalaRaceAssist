using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace LaunchPlugin
{
    /// <summary>
    /// Owns active session summary CSV output and lap-based trace writing.
    /// </summary>
    public sealed class SessionSummaryLogger
    {
        private readonly SessionFileManager _fileManager;
        private readonly object _ioLock = new object();

        public SessionSummaryLogger(SessionFileManager fileManager)
        {
            _fileManager = fileManager ?? throw new ArgumentNullException(nameof(fileManager));
        }

        public string ResolveSummaryDirectory(string configuredPath)
        {
            return string.IsNullOrWhiteSpace(configuredPath)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "LalaPluginData", "LalaSessionSummaries")
                : configuredPath.Trim();
        }

        public string ResolveTraceDirectory(string configuredPath)
        {
            return string.IsNullOrWhiteSpace(configuredPath)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "LalaPluginData", "LalaSessionSummaries", "Traces")
                : configuredPath.Trim();
        }


        public string BuildSummaryFilename(string directory)
        {
            return Path.Combine(directory, "SessionSummary.csv");
        }

        public string BuildTraceFilename(string directory, string carIdentifier, string trackKey, DateTime? timestamp = null)
        {
            var safeCar = _fileManager.SanitizeName(carIdentifier);
            var safeTrack = _fileManager.SanitizeName(trackKey);
            var stamp = (timestamp ?? DateTime.UtcNow).ToString("yyyyMMdd_HHmmss");
            return Path.Combine(directory, $"SessionTrace_{safeCar}_{safeTrack}_{stamp}.csv");
        }

        internal string ReserveTraceFile(string car, string track, DateTime? timestamp = null)
        {
            string directory = ResolveTraceDirectory(string.Empty);
            Directory.CreateDirectory(directory);
            string first = BuildTraceFilename(directory, car, track, timestamp);
            for (int suffix = 0; ; suffix++)
            {
                string path = suffix == 0 ? first : Path.ChangeExtension(first, null) + "_" + suffix + ".csv";
                FileStream stream;
                try { stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write); }
                catch (IOException) when (File.Exists(path)) { continue; }
                using (stream)
                using (var writer = new StreamWriter(stream))
                    writer.WriteLine(BuildTraceHeaderLine());
                return path;
            }
        }

        public void AppendSummaryRow(SessionSummaryModel summary, string configuredPath)
        {
            SimHub.Logging.Current.Info($"[LalaPlugin:SessionSummary] AppendSummaryRow called green={summary?.GreenSeen} checkered={summary?.CheckeredSeen}");

            if (summary == null || !summary.GreenSeen || !summary.CheckeredSeen)
            {
                return;
            }

            TryWrite("summary not saved", () =>
            {
                string directory = ResolveSummaryDirectory(configuredPath);
                Directory.CreateDirectory(directory);
                string row = BuildSummaryRowLine(summary);
                AppendChecked(BuildSummaryFilename(directory), BuildSummaryHeaderLine(), true, null,
                    writer => writer.WriteLine(row));
            });
        }

        // A reserved trace must never be silently recreated or resumed after a gap.
        internal bool TryAppendRaceLap(string car, string track, SessionTraceLapRow lap,
            ref string activeTraceFile, ref long? traceLength)
        {
            string path = activeTraceFile;
            long? length = traceLength;
            bool ok = TryWrite("trace incomplete lap=" + lap.LapNumber, () =>
            {
                if (string.IsNullOrEmpty(path)) path = ReserveTraceFile(car, track);
                string row = BuildTraceRowLine(lap);
                length = AppendChecked(path, BuildTraceHeaderLine(), false, length,
                    writer => writer.WriteLine(row));
            });
            activeTraceFile = path;
            traceLength = length;
            return ok;
        }

        public void AppendLapTraceRows(IEnumerable<SessionTraceLapRow> laps, string configuredPath, string activeTraceFile)
        {
            if (laps == null || string.IsNullOrWhiteSpace(activeTraceFile)) return;
            TryWrite("trace incomplete", () =>
            {
                Directory.CreateDirectory(ResolveTraceDirectory(configuredPath));
                AppendChecked(activeTraceFile, BuildTraceHeaderLine(), true, null, writer =>
                {
                    foreach (var lap in laps)
                        if (lap != null) writer.WriteLine(BuildTraceRowLine(lap));
                });
            });
        }

        private static bool TryWrite(string failure, Action write)
        {
            try
            {
                write();
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidDataException ||
                ex is UnauthorizedAccessException || ex is System.Security.SecurityException ||
                ex is ArgumentException || ex is NotSupportedException)
            {
                SimHub.Logging.Current.Info($"[LalaPlugin:SessionSummary] {failure} reason={ex.GetType().Name} retry=false");
                return false;
            }
        }

        private long AppendChecked(string path, string header, bool allowCreate, long? expectedLength,
            Action<StreamWriter> append)
        {
            lock (_ioLock)
            {
                // The same handle excludes competing writers across validation and append.
                // CreateNew never overwrites a file that appeared after the existence check.
                bool create = allowCreate && !File.Exists(path);
                using (var stream = new FileStream(path, create ? FileMode.CreateNew : FileMode.Open,
                    FileAccess.ReadWrite, FileShare.Read))
                {
                    if (!create)
                    {
                        if (expectedLength.HasValue && stream.Length != expectedLength.Value)
                            throw new InvalidDataException();
                        CheckHeaderAndTail(stream, header);
                    }

                    using (var writer = new StreamWriter(stream, new System.Text.UTF8Encoding(false), 1024, true))
                    {
                        if (create) writer.WriteLine(header);
                        append(writer);
                    }
                    return stream.Length;
                }
            }
        }

        private static void CheckHeaderAndTail(FileStream stream, string header)
        {
            // Both canonical headers are ASCII. Inspect only that bounded prefix and the
            // last byte. A missing line terminator could be an interrupted previous write.
            int next = stream.ReadByte();
            if (next == 0xef && stream.ReadByte() == 0xbb && stream.ReadByte() == 0xbf)
                next = stream.ReadByte();
            foreach (char c in header)
            {
                if (next != c) throw new InvalidDataException();
                next = stream.ReadByte();
            }
            if (next == '\r') next = stream.ReadByte();
            if (next != '\n') throw new InvalidDataException();
            stream.Seek(-1, SeekOrigin.End);
            if (stream.ReadByte() != '\n') throw new InvalidDataException();
        }

        public void AppendSummaryToTrace(string summaryLine, string traceFilePath)
        {
            if (string.IsNullOrWhiteSpace(traceFilePath))
            {
                return;
            }

            TryWrite("trace incomplete", () =>
                AppendChecked(traceFilePath, BuildTraceHeaderLine(), false, null, writer =>
                {
                    writer.WriteLine();
                    writer.WriteLine("#[SessionSummary]");
                    writer.WriteLine(summaryLine ?? string.Empty);
                    writer.WriteLine("#[EndSessionSummary]");
                }));
        }

        private string BuildSummaryHeaderLine()
        {
            return string.Join(",",
                "SchemaVersion",
                "RecordedAtUtc",
                "SessionType",
                "PresetName",
                "CarIdentifier",
                "TrackKey",
                "Planner_TrackCondition",
                "Planner_TotalFuelNeeded_L",
                "Planner_EstDriveTimeAfterTimerZero_Sec",
                "Planner_EstTimePerStop_Sec",
                "Planner_RequiredPitStops",
                "Planner_LapsLappedExpected",
                "Profile_AvgLapTimeSec",
                "Profile_FuelAvgPerLap_L",
                "Profile_BestLapTimeSec",
                "Actual_LapsCompleted",
                "Actual_PitStops",
                "Actual_AfterZeroSeconds",
                "Actual_TotalTimeSec",
                "Actual_FuelStart_L",
                "Actual_FuelAdded_L",
                "Actual_FuelFinish_L",
                "Actual_FuelUsed_L",
                "Actual_AvgFuelPerLap_L_AllLaps",
                "Actual_AvgLapTimeSec_AllLaps",
                "Actual_AvgLapTimeSec_ValidLaps",
                "Actual_AvgFuelPerLap_L_ValidLaps",
                "Actual_LapsLapped",
                "Actual_ValidPaceLapCount",
                "Actual_ValidFuelLapCount");
        }

        private string BuildSummaryRowLine(SessionSummaryModel summary)
        {
            return string.Join(",",
                ToCsvValue(SessionSummaryModel.SchemaVersion),
                ToCsvValue(summary.RecordedAtUtc.ToString("o", CultureInfo.InvariantCulture)),
                ToCsvValue(summary.SessionType),
                ToCsvValue(summary.PresetName),
                ToCsvValue(summary.CarIdentifier),
                ToCsvValue(summary.TrackKey),
                ToCsvValue(summary.PlannerTrackCondition),
                ToCsvValue(summary.PlannerTotalFuelNeededLiters),
                ToCsvValue(summary.PlannerEstDriveTimeAfterTimerZeroSec),
                ToCsvValue(summary.PlannerEstTimePerStopSec),
                ToCsvValue(summary.PlannerRequiredPitStops),
                ToCsvValue(summary.PlannerLapsLappedExpected),
                ToCsvValue(summary.ProfileAvgLapTimeSec),
                ToCsvValue(summary.ProfileFuelAvgPerLapLiters),
                ToCsvValue(summary.ProfileBestLapTimeSec),
                ToCsvValue(summary.ActualLapsCompleted),
                ToCsvValue(summary.ActualPitStops),
                ToCsvValue(summary.ActualAfterZeroSeconds),
                ToCsvValue(summary.ActualTotalTimeSec),
                ToCsvValue(summary.ActualFuelStartLiters),
                ToCsvValue(summary.ActualFuelAddedLiters),
                ToCsvValue(summary.ActualFuelFinishLiters),
                ToCsvValue(summary.ActualFuelUsed),
                ToCsvValue(summary.ActualAvgFuelPerLapAllLaps),
                ToCsvValue(summary.ActualAvgLapTimeSecAllLaps),
                ToCsvValue(summary.ActualAvgLapTimeSecValidLaps),
                ToCsvValue(summary.ActualAvgFuelPerLapValidLaps),
                ToCsvValue(summary.ActualLapsLapped),
                ToCsvValue(summary.ActualValidPaceLapCount),
                ToCsvValue(summary.ActualValidFuelLapCount));
        }

        private string BuildTraceHeaderLine()
        {
            return string.Join(",",
                "LapNumber",
                "LapTimeSeconds",
                "FuelRemaining",
                "StableFuelPerLap",
                "FuelConfidence",
                "LapsRemainingEstimate",
                "PitStopIndex",
                "PitStopPhase",
                "AfterZeroUsageSeconds");
        }

        private string BuildTraceRowLine(SessionTraceLapRow lap)
        {
            return string.Join(",",
                ToCsvValue(lap.LapNumber),
                lap.LapTime > TimeSpan.Zero ? ToCsvValue(lap.LapTime.TotalSeconds) : string.Empty,
                ToCsvValue(lap.FuelRemaining),
                ToCsvValue(lap.StableFuelPerLap),
                ToCsvValue(lap.FuelConfidence),
                ToCsvValue(lap.LapsRemainingEstimate),
                ToCsvValue(lap.PitStopIndex),
                ToCsvValue(lap.PitStopPhase),
                ToCsvValue(lap.AfterZeroUsageSeconds));
        }

        private string ToCsvValue(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            bool needsEscaping = value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r");
            if (needsEscaping)
            {
                string escaped = value.Replace("\"", "\"\"");
                return "\"" + escaped + "\"";
            }

            return value;
        }

        private string ToCsvValue(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        private string ToCsvValue(double value)
        {
            return double.IsNaN(value) || double.IsInfinity(value) ? string.Empty : value.ToString("G", CultureInfo.InvariantCulture);
        }

        private string ToCsvValue(int? value)
        {
            return value.HasValue ? value.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;
        }

        private string ToCsvValue(double? value)
        {
            return value.HasValue ? ToCsvValue(value.Value) : string.Empty;
        }
    }
}
