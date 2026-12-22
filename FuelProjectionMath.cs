using System;
using System.Diagnostics;
using System.Globalization;

namespace LaunchPlugin
{
    // A session declaration is not a forecast. Keep the original values even
    // when a malformed or conflicting field makes this observation unusable.
    internal enum RaceLimit { Unavailable, Lap, Timed, Combined, Unresolved }

    internal sealed class LiveRaceLimits
    {
        internal readonly string Token, Source, RawLaps, RawTime;
        internal readonly int Session;
        internal readonly int Laps;
        internal readonly double Seconds;
        internal readonly bool UnlimitedLaps, UnlimitedTime;
        internal readonly RaceLimit Format;
        internal bool Dual => Format == RaceLimit.Unresolved || Format == RaceLimit.Combined;

        // Independent authority is intentionally never inferred from two SDK booleans.
        internal LiveRaceLimits(string token, int session, string source, string laps, string time,
            RaceLimit authority = RaceLimit.Unresolved)
        {
            Token = token;
            Session = session;
            Source = source;
            RawLaps = laps;
            RawTime = time;
            laps = laps?.Trim();
            time = time?.Trim();
            UnlimitedLaps = string.Equals(laps, "unlimited", StringComparison.OrdinalIgnoreCase);
            UnlimitedTime = string.Equals(time, "unlimited", StringComparison.OrdinalIgnoreCase);
            if (time != null && time.EndsWith(" sec", StringComparison.OrdinalIgnoreCase))
                time = time.Substring(0, time.Length - 4);
            if (int.TryParse(laps, NumberStyles.None, CultureInfo.InvariantCulture, out int count) &&
                count > 0 && count <= 100000) Laps = count;
            if (double.TryParse(time, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double value) &&
                value > 0 && value < TimeSpan.MaxValue.TotalSeconds) Seconds = value;
            if (string.IsNullOrEmpty(token) || session < 0) return;
            if (Laps > 0 && Seconds > 0) Format = authority;
            else if (Laps > 0 && UnlimitedTime) Format = RaceLimit.Lap;
            else if (Seconds > 0 && UnlimitedLaps) Format = RaceLimit.Timed;
        }

        internal bool SameDefinition(LiveRaceLimits other) => other != null &&
            Token == other.Token && Session == other.Session && Source == other.Source &&
            RawLaps == other.RawLaps && RawTime == other.RawTime && Format == other.Format;

        internal static LiveRaceLimits Read(Func<string, string> read, string token, bool racing)
        {
            const string root = "DataCorePlugin.GameRawData.";
            const string current = root + "CurrentSessionInfo.";
            int Number(string path) => int.TryParse(read(path), NumberStyles.None,
                CultureInfo.InvariantCulture, out int n) ? n : -1;
            bool IsRace(string path) => string.Equals(read(path + "IsRace"), "True", StringComparison.OrdinalIgnoreCase);
            int active = Number(root + "Telemetry.SessionNum");
            if (active < 0 || string.IsNullOrEmpty(token)) return null;

            LiveRaceLimits Capture(string path, int number)
            {
                return new LiveRaceLimits(token, number, path, read(path + "SessionLaps"), read(path + "SessionTime"));
            }

            if (IsRace(current))
                return racing && Number(current + "SessionNum") == active ? Capture(current, active) : null;
            // A running race never inherits another session's plan. In practice
            // or qualifying permit only one unambiguous upcoming declaration.
            LiveRaceLimits candidate = null;
            for (int i = 1; i <= 64; ++i)
            {
                string path = root + "SessionData.SessionInfo.Sessions" + i.ToString("00", CultureInfo.InvariantCulture) + ".";
                if (!IsRace(path)) continue;
                int n = Number(path + "SessionNum");
                if (n < 0) return null;
                if (racing && n == active) return Capture(path, n);
                if (racing || n <= active) continue;
                if (candidate != null) return null;
                candidate = Capture(path, n);
            }
            return candidate;
        }

        // Both primary and alternate-burn projections must see the same clock.
        internal static double ProjectionClock(RaceLimit prediction, bool grid, double duration,
            double elapsed, double remaining)
        {
            if (prediction != RaceLimit.Timed) return double.NaN;
            return grid ? Math.Max(0, duration - Math.Max(0, elapsed)) : remaining;
        }

        internal static double LapDistance(int target, int completed, double progress, bool grid)
        {
            if (target <= 0) return double.NaN;
            if (grid) return target;
            if (completed < 0 || completed >= target || !(progress >= 0 && progress <= 1)) return double.NaN;
            return target - completed - progress;
        }
    }


    internal static class FuelProjectionMath
    {
        public static double EstimateDriveTimeAfterZero(
            double sessionTime,
            double sessionTimeRemain,
            double lapSeconds,
            double strategyProjection,
            bool timerZeroSeen,
            double timerZeroSessionTime)
        {
            double projected = Math.Max(0.0, strategyProjection);

            if (projected <= 0.0 && lapSeconds > 0.0)
            {
                // Fall back to at least a lap's worth of buffer when the strategy projection
                // is unavailable; keep it bounded to avoid runaway values.
                projected = lapSeconds;
            }

            return projected;
        }

        public static double ProjectLapsRemaining(
            double lapSeconds,
            double sessionTimeRemain,
            double driveTimeAfterZero,
            double simLapsRemaining,
            out double projectedSecondsRemaining)
        {
            double timePortion = (!double.IsNaN(sessionTimeRemain) && sessionTimeRemain > 0.0)
                ? sessionTimeRemain
                : 0.0;

            projectedSecondsRemaining = timePortion + Math.Max(0.0, driveTimeAfterZero);

            if (lapSeconds > 0.0 && projectedSecondsRemaining > 0.0)
            {
                double projectedLaps = projectedSecondsRemaining / lapSeconds;
                if (projectedLaps > 0.0)
                {
                    return projectedLaps;
                }
            }

            return simLapsRemaining;
        }

#if DEBUG
        public static void RunSelfTests()
        {
            double projectedSeconds;

            double laps = ProjectLapsRemaining(60.0, 120.0, 60.0, 0.0, out projectedSeconds);
            Debug.Assert(Math.Abs(laps - 3.0) < 0.001, "Timed race projection should include after-zero lap");
            Debug.Assert(Math.Abs(projectedSeconds - 180.0) < 0.001, "Projected seconds should include extra drive time");

            double lapsFallback = ProjectLapsRemaining(0.0, double.NaN, 0.0, 5.0, out projectedSeconds);
            Debug.Assert(Math.Abs(lapsFallback - 5.0) < 0.001, "Projection should fall back to sim laps when pace missing");

            double projectedAfterZero = EstimateDriveTimeAfterZero(1810.0, -12.0, 90.0, 15.0, true, 1800.0);
            Debug.Assert(Math.Abs(projectedAfterZero - 15.0) < 0.001, "Strategy projection should drive after-zero");
            double lapBasedAfterZero = EstimateDriveTimeAfterZero(0.0, 50.0, 100.0, 0.0, false, double.NaN);
            Debug.Assert(Math.Abs(lapBasedAfterZero - 0.0) < 0.001, "Zero strategy projection should return zero");
        }
#endif
    }
}
