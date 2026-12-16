using System;

namespace LaunchPlugin
{
    internal struct StintFuelMath
    {
        internal double Target, Stable, Economy, Push, Fraction;
        internal string Band;

        internal static StintFuelMath Calculate(double usableFuel, double stableBurn, double ecoBurn,
            double pushBurn, double lapPos, double pitPos)
        {
            var result = new StintFuelMath();
            if (usableFuel <= 0.0 || stableBurn <= 0.0 || ecoBurn <= 0.0 || pushBurn <= 0.0)
            {
                result.Target = 0.0;
                result.Band = "HOLD";
            }
            else
            {
                const double lapEpsilon = 1e-6;
                double lapsPossibleStable = usableFuel / stableBurn;
                double lapsPossibleEco = usableFuel / ecoBurn;
                double lapsPossiblePush = usableFuel / pushBurn;

                bool posValid = !double.IsNaN(lapPos) && lapPos >= 0.0 && lapPos <= 1.0;
                bool pitValid = !double.IsNaN(pitPos) && pitPos >= 0.0 && pitPos <= 1.0;

                double fracToPit = 0.0;
                if (posValid)
                {
                    if (pitValid)
                    {
                        fracToPit = pitPos >= lapPos
                            ? pitPos - lapPos
                            : (1.0 - lapPos) + pitPos;
                    }
                    else
                    {
                        fracToPit = 1.0 - lapPos;
                    }
                }
                else
                {
                    // LapDistPct invalid: disable position correction and fall back to legacy behavior.
                    fracToPit = 0.0;
                }

                fracToPit = Math.Max(0.0, Math.Min(0.999999, fracToPit));

                double stableWhole = Math.Floor((lapsPossibleStable - fracToPit) + lapEpsilon);
                double ecoWhole = Math.Floor((lapsPossibleEco - fracToPit) + lapEpsilon);
                double pushWhole = Math.Floor((lapsPossiblePush - fracToPit) + lapEpsilon);

                result.Stable = stableWhole;
                result.Push = pushWhole;
                result.Economy = ecoWhole;
                result.Fraction = fracToPit;

                if (stableWhole < 1.0)
                {
                    result.Target = stableBurn;
                    result.Band = "HOLD";
                }
                else if (ecoWhole > stableWhole)
                {
                    double desiredWhole = stableWhole + 1.0;
                    result.Target = usableFuel / Math.Max(1.0, desiredWhole + fracToPit);
                    result.Band = "SAVE";
                }
                else if (pushWhole == stableWhole)
                {
                    double desiredWhole = stableWhole;
                    result.Target = usableFuel / Math.Max(1.0, desiredWhole + fracToPit);
                    result.Band = "PUSH";
                }
                else
                {
                    result.Target = stableBurn;
                    result.Band = "HOLD";
                }

                double deadband = stableBurn * 0.01; // change to adapt driver behavior and accuracy of advice. Example 3.10 burn with 3.04 target would not trigger if at 2% deadband
                if (Math.Abs(result.Target - stableBurn) <= deadband)
                {
                    result.Band = "OKAY";
                }
            }
            return result;
        }
    }
}
