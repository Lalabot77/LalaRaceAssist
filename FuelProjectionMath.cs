using System;
using System.Diagnostics;
using System.Globalization;

namespace LaunchPlugin
{
    internal static class FuelProjectionMath
    {
        // Only current-session declarations belong here. The planner may independently
        // discover a later race while practice or qualifying is still running.
        internal struct RaceDistance
        {
            internal int? Laps;
            internal double? Clock;
            internal bool UsesClock(double pace, double extra)
            {
                if (!Clock.HasValue) return false;
                if (!Laps.HasValue) return true;
                // A declared second limit can shorten, never extend, a lap race.
                return pace > 0 && !double.IsInfinity(pace) &&
                    Clock.Value + Math.Max(0, extra) < Laps.Value * pace;
            }
        }

        internal static bool ValidLapLimit(long laps) => laps > 0 && laps < 32767;

        internal static RaceDistance ResolveRaceDistance(bool race, int state, bool finished,
            bool lapLimited, long laps, bool timed, double duration, double nativeRemaining,
            double normalized, double clock, bool expired)
        {
            if (!race || state < 1) return default;
            if (finished || state >= 6) return new RaceDistance { Laps = 0 };
            var result = new RaceDistance();
            if (lapLimited)
            {
                if (!ValidLapLimit(laps)) return default;
                // Ex is leader-relative and includes the current lap. Never subtract
                // player laps (lapped cars), or use the short counter one lap early.
                double count = state < 4 ? laps : nativeRemaining;
                if (double.IsNaN(count) && normalized > 0) count = normalized;
                if (!(count >= 0 && count <= laps && count == Math.Truncate(count))) return default;
                result.Laps = (int)count;
                if (count == 0) return result;
            }
            if (timed && duration > 0 && !double.IsInfinity(duration))
            {
                // After the overall flag the simulator can replace the expired
                // timer with a positive post-race clock, even before we finish.
                if (state < 4) result.Clock = duration;
                else if (expired) result.Clock = 0;
                else if (state == 4 && clock > 0 && clock <= duration) result.Clock = clock;
            }
            return result;
        }

        internal static double ParsePlannerLapSeconds(string timeString)
        {
            if (string.IsNullOrWhiteSpace(timeString)) return 0.0;

            // be tolerant to comma decimals and stray spaces
            timeString = timeString.Trim().Replace(',', '.');

            try
            {
                // sanity: still enforce 0 <= seconds < 60 like before
                var parts = timeString.Split(':');
                if (parts.Length != 2) return 0.0;

                if (!double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var secs))
                    return 0.0;
                if (secs < 0.0 || secs >= 60.0) return 0.0;

                // accept m:ss, m:ss.f, m:ss.ff, m:ss.fff (and mm: variants)
                string[] formats =
                {
                @"m\:ss\.fff", @"mm\:ss\.fff",
                @"m\:ss\.ff",  @"mm\:ss\.ff",
                @"m\:ss\.f",   @"mm\:ss\.f",
                @"m\:ss",      @"mm\:ss"
            };

                foreach (var fmt in formats)
                {
                    if (TimeSpan.TryParseExact(timeString, fmt, CultureInfo.InvariantCulture, TimeSpanStyles.None, out var ts))
                        return ts.TotalSeconds;
                }
            }
            catch
            {
                // ignore and fall through
            }

            return 0.0;
        }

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
