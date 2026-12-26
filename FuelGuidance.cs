using System;

namespace LaunchPlugin
{
    // Operands of the existing tactical calculations. No service state or command policy.
    internal readonly struct FuelRate
    {
        internal readonly double Value;
        internal readonly string Source;
        internal bool Supported => Value > 0 && Value < double.PositiveInfinity;
        internal bool Degraded => Source != "LIVE" && Source != "PROFILE";

        internal FuelRate(double value, string source)
        {
            Value = value > 0 && value < double.PositiveInfinity ? value : 0;
            Source = Value > 0 ? source : "NONE";
        }

        internal FuelRate Extreme(double observed, bool push, string origin)
        {
            if (!Supported) return default;
            if (observed > 0 && observed < double.PositiveInfinity &&
                (push ? observed >= Value : observed <= Value))
                return new FuelRate(observed, origin);
            return new FuelRate(Value * (push ? 1.02 : 0.97), "DERIVED_" + Source);
        }
    }

    internal readonly struct FuelRequirement
    {
        internal readonly FuelRate Rate;
        internal readonly double Base, Reserve;
        internal double Total => Base + Reserve;
        internal bool Valid => Base > 0 && Reserve >= 0 && Total < double.PositiveInfinity;

        internal double BaseLitres => Valid ? Base : double.NaN;
        internal double ReserveLitres => Valid ? Reserve : double.NaN;
        internal double TotalLitres => Valid ? Total : double.NaN;

        internal FuelRequirement(FuelRate rate, double laps, double reserve, bool inLaps)
        {
            Rate = rate;
            Base = rate.Value * laps;
            Reserve = inLaps ? reserve * rate.Value : reserve;
        }

        internal double Margin(double litres) =>
            Valid && litres >= 0 && litres < double.PositiveInfinity ? litres - Total : 0;
    }

    internal sealed class FuelBasis
    {
        internal readonly double Laps;
        internal readonly string DistanceSource;
        internal readonly FuelRequirement Push, Norm, Save;
        internal readonly bool Degraded;

        internal FuelBasis(double laps, string source, FuelRate push, FuelRate norm, FuelRate save,
            double reserve, bool inLaps, bool defaultReserve)
        {
            Laps = laps > 0 && laps < double.PositiveInfinity ? laps : 0;
            DistanceSource = Laps > 0 ? source : "NONE";
            Push = new FuelRequirement(push, Laps, reserve, inLaps);
            Norm = new FuelRequirement(norm, Laps, reserve, inLaps);
            Save = new FuelRequirement(save, Laps, reserve, inLaps);
            Degraded = defaultReserve || norm.Degraded || source == "SIM" || source == "PLAN" ||
                source == "WET_DERIVED" || source == "telemetry.lastlap" || source == "fuelcalc.estimated";
        }

        internal string Status(FuelRequirement row) =>
            !row.Valid ? "UNAVAILABLE" : Degraded || row.Rate.Degraded ? "DEGRADED" : "VALID";
    }

    // Published once per fuel calculation. Callers read Revision around a group of bindings.
    internal sealed class FuelGuidance
    {
        internal readonly long Revision;
        internal readonly double Tank, Capacity;
        internal readonly string CapacitySource, RequestState, Condition, Data;
        internal readonly FuelBasis Runtime, Plan;
        internal readonly bool AssumedCapacity;
        internal bool Measured => Tank >= 0 && Tank < double.PositiveInfinity;
        internal bool Feasible => Measured && Capacity > 0 && Tank <= Capacity;
        internal bool RequestKnown => RequestState == "ON" || RequestState == "OFF";

        internal FuelGuidance(long revision, double fuel, bool measured, double capacity,
            string capacitySource, bool? enabled, bool requestReadable, bool? wet, bool saved,
            FuelBasis runtime, FuelBasis plan, bool assumedCapacity = false)
        {
            Revision = revision;
            Tank = measured && fuel >= 0 && fuel < double.PositiveInfinity ? fuel : double.NaN;
            Capacity = capacity > 0 && capacity < double.PositiveInfinity ? capacity : 0;
            AssumedCapacity = assumedCapacity;
            CapacitySource = Capacity > 0 ? capacitySource : "NONE";
            RequestState = enabled == false ? "OFF" : enabled == true && requestReadable ? "ON" : "UNAVAILABLE";
            Condition = wet.HasValue ? (wet.Value ? "WET" : "DRY") : "UNKNOWN";
            Data = saved ? "SAVED" : "LIVE";
            Runtime = runtime;
            Plan = plan;
        }

        internal string MarginStatus(string family, FuelRequirement row)
        {
            bool plan = family == "Plan";
            bool achievable = family == "WillAdd";
            var basis = plan ? Plan : Runtime;
            if (!Measured || basis == null || !row.Valid || (achievable && !Feasible) ||
                ((plan || achievable) && !RequestKnown)) return "UNAVAILABLE";
            if (achievable && (AssumedCapacity || CapacitySource == "HELD" || CapacitySource == "OVERRIDE")) return "DEGRADED";
            return basis.Status(row);
        }
    }
}
