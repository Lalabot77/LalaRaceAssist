using System;
using System.Diagnostics;

namespace LaunchPlugin
{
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

        // Private diagnostics only. No planner state, fuel allocation or live publication.
        internal struct ShadowCar
        {
            internal readonly int Completed, ServiceLine;
            internal readonly double Phase, Pace, Delay, Service;

            internal ShadowCar(int completed, double phase, double pace, double delay = 0,
                int serviceLine = 0, double service = 0)
            {
                Completed = completed;
                Phase = phase;
                Pace = pace;
                Delay = delay;
                ServiceLine = serviceLine;
                Service = service;
            }

            internal bool Valid => Completed >= 0 && Completed <= 100000 &&
                Phase >= 0 && Phase < 1 && Pace >= 1 && Pace <= 10000 &&
                Delay >= 0 && Delay <= 1e6 && Service >= 0 && Service <= 1e6 &&
                ((ServiceLine == 0 && Service == 0) || (ServiceLine > Completed && ServiceLine <= 100000));

            internal double Arrival(int line) =>
                (line - Completed - Phase) * Pace + Delay + (line > ServiceLine ? Service : 0);

            internal int FirstLine(double target, bool strict = false)
            {
                // Invert the uninterrupted segment. Re-evaluate beyond a known
                // service line only if its crossing has not reached the target.
                int first = Completed + 1;
                double loss = Delay;
                if (ServiceLine > 0 && !Reached(Arrival(ServiceLine), target, strict))
                {
                    first = ServiceLine + 1;
                    loss += Service;
                }
                int line = Math.Max(first, Completed + (int)Math.Ceiling(Phase + (target - loss) / Pace));
                if (line > first && Reached(Arrival(line - 1), target, strict)) return line - 1;
                return Reached(Arrival(line), target, strict) ? line : line + 1;
            }
        }

        // Match the private FuelCalcs comparison at machine precision. This
        // tolerance is not a telemetry confidence interval.
        private static bool SameInstant(double a, double b) => Math.Abs(a - b) <= 1e-12 * Math.Max(1, Math.Abs(b));
        private static bool Reached(double a, double b, bool strict) => SameInstant(a, b) ? !strict : a > b;

        internal struct ShadowResult
        {
            internal int WinnerLaps, PlayerLaps, CoverLaps;
            internal double LeaderSeconds, PlayerSeconds, Distance, DrivingAfterZero;
            internal int Deficit => WinnerLaps - PlayerLaps;
        }

        internal static bool TryShadow(ShadowCar leader, ShadowCar player, double remaining,
            int prescribedLaps, out ShadowResult result)
        {
            result = default(ShadowResult);
            bool timed = prescribedLaps == 0;
            if (!leader.Valid || !player.Valid || leader.Completed + leader.Phase < player.Completed + player.Phase ||
                (timed ? !(remaining >= 0 && remaining <= 1e7) :
                    prescribedLaps <= leader.Completed || prescribedLaps > 100000)) return false;

            int winning = timed ? Math.Max(leader.FirstLine(remaining), player.FirstLine(remaining)) : prescribedLaps;
            double flag = Math.Min(leader.Arrival(winning), player.Arrival(winning));
            int finish = Math.Min(winning, player.FirstLine(flag));
            int cover = finish;
            if (timed && SameInstant(flag, remaining))
            {
                int later = Math.Max(leader.FirstLine(remaining, true), player.FirstLine(remaining, true));
                cover = Math.Min(later, player.FirstLine(Math.Min(leader.Arrival(later), player.Arrival(later))));
            }
            else if (!timed && finish < winning && SameInstant(player.Arrival(finish), flag))
            {
                cover = Math.Min(winning, player.FirstLine(flag, true));
            }

            double crossing = player.Arrival(finish);
            double driving = timed ? crossing - Math.Max(remaining, player.Delay) : 0;
            if (timed && player.ServiceLine > 0 && player.ServiceLine < finish)
            {
                double start = player.Arrival(player.ServiceLine);
                driving -= Math.Max(0, start + player.Service - Math.Max(start, remaining));
            }
            result = new ShadowResult
            {
                WinnerLaps = winning, PlayerLaps = finish, CoverLaps = cover,
                LeaderSeconds = flag, PlayerSeconds = crossing,
                Distance = finish - player.Completed - player.Phase,
                DrivingAfterZero = Math.Max(0, driving)
            };
            return true;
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
