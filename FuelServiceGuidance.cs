using System;

namespace LaunchPlugin
{
    // Strategy owns only the forecast. The visit edges and every uplift come from CORE 022.
    internal sealed class FuelServiceGuidance
    {
        internal sealed class Sample
        {
            internal readonly EngineerFrame Frame;
            internal readonly long Revision, Visit;
            internal readonly string State, RequestState;
            internal readonly double Tank, Requested, Delivered, Remaining, ExitFuel;
            private readonly double _capacity;
            internal bool ProjectionValid => !double.IsNaN(Remaining);

            internal Sample(EngineerFrame frame, long revision, long visit, string state, double tank,
                double delivered, string requestState = "UNAVAILABLE", double requested = double.NaN,
                double remaining = double.NaN, double capacity = double.NaN)
            {
                Frame = frame;
                Revision = revision;
                Visit = visit;
                State = state;
                Tank = tank;
                Delivered = delivered;
                RequestState = requestState;
                Requested = requested;
                Remaining = remaining;
                ExitFuel = tank + remaining;
                _capacity = capacity;
            }

            // Reuse only the runtime requirement. The slower poll's tank and request
            // never enter the per-frame exit calculation.
            internal FuelGuidance Match(FuelGuidance guidance) =>
                ProjectionValid && guidance != null && guidance.Revision > 0 && guidance.Runtime != null &&
                guidance.Feasible && guidance.CapacitySource == "LIVE" && !guidance.AssumedCapacity &&
                guidance.Capacity == _capacity ? guidance : null;

            internal double Margin(FuelRequirement row) =>
                ProjectionValid && row.Valid ? row.Margin(ExitFuel) : double.NaN;
        }

        private const double DepartureHoldSeconds = 2;
        private long _revision, _visit;
        private double _target, _capacity, _exitTime;
        internal volatile Sample Current;

        internal void Reset()
        {
            Current = null;
            _target = _capacity = _exitTime = double.NaN;
        }

        // A complete transit never creates a measurement. A completed box visit keeps
        // only the actual result through pit exit, including a direct box-to-track edge.
        internal void Observe(EngineerFrame frame, PitFuelMeasurement measurement, PitFuelMeasurement.Result result,
            bool inLane, bool? stall, bool? service, double tank, double capacity, bool? fill,
            double request, bool manual, double noise)
        {
            if (result == PitFuelMeasurement.Result.Interrupted || !frame.Fresh || !frame.Time.HasValue)
            {
                Reset();
                return;
            }

            if (measurement.Started)
            {
                Reset();
                ++_visit;
                // Before service the enabled manual amount is wholly unfulfilled.
                // Demand independent evidence that it stays set as measurable fuel arrives.
                _target = request;
                _capacity = capacity;
            }
            var previous = Current;
            if (!measurement.Started && previous == null) return;

            bool completed = result == PitFuelMeasurement.Result.Completed;
            if (completed || previous?.State == "DEPARTED")
            {
                if (!inLane && double.IsNaN(_exitTime)) _exitTime = frame.Time.Value;
                if (stall != false || measurement.Open || (inLane && !double.IsNaN(_exitTime)) ||
                    frame.Time.Value - _exitTime >= DepartureHoldSeconds)
                {
                    Reset();
                    return;
                }
                double actual = completed ? measurement.Litres ?? double.NaN : previous.Delivered;
                Current = new Sample(frame, ++_revision, _visit, "DEPARTED", tank, actual);
                return;
            }
            if (!inLane)
            {
                Reset();
                return;
            }

            string selection = fill == false ? "OFF" :
                fill == true && request >= 0 && request < double.PositiveInfinity ? "ON" : "UNAVAILABLE";
            double requested = selection == "OFF" ? 0 : selection == "ON" ? request : double.NaN;
            bool boxed = measurement.Open;
            double delivered = boxed ? measurement.Litres ?? double.NaN : double.NaN;
            double remaining = double.NaN;
            // Never re-anchor an edit, countdown, automatic selection or second segment.
            // An observed rise before CORE opens its measurement also loses provenance.
            bool sameIntent = manual && selection == "ON" && request > 0 && request == _target;
            bool supportedTank = capacity == _capacity && capacity > 0 && capacity < double.PositiveInfinity &&
                tank >= 0 && tank <= capacity;
            bool consistent = boxed
                ? stall == true && service.HasValue && delivered >= 0 && delivered <= request + noise &&
                    (delivered <= noise || service == true)
                : stall == false && service == false && (previous == null || tank <= previous.Tank + noise);
            if (!sameIntent || !supportedTank || !consistent)
            {
                _target = double.NaN;
            }
            else if (boxed && service == true && previous != null && frame.Time > previous.Frame.Time)
            {
                // A flat high point cannot distinguish a pause, abandonment or a tyre tail.
                // Compare two CORE samples only. Never integrate deltas or use the gauge latch.
                double prior = previous.State == "APPROACH" ? 0 : previous.Delivered;
                if (delivered > prior + noise)
                {
                    remaining = Math.Max(0, Math.Min(capacity - tank, _target - delivered));
                    if (remaining == 0) _target = double.NaN;
                }
            }

            string state = !boxed ? "APPROACH" : double.IsNaN(remaining) ? "IN_BOX" : "ESTIMATING";
            Current = new Sample(frame, ++_revision, _visit, state, tank, delivered, selection,
                requested, remaining, capacity);
        }
    }
}
