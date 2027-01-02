using System;

namespace LaunchPlugin
{
    // Strategy owns only the forecast. The visit edges and every uplift come from CORE 022.
    internal sealed class FuelServiceGuidance
    {
        // A frame can precede the lane visit. Keep its publication separate from
        // 020C so that a preview cannot start a visit or manufacture a stop.
        internal sealed class Display
        {
            internal readonly EngineerFrame Frame;
            internal readonly long Revision, Visit;
            internal readonly PitFuelControlSource? Source;
            internal readonly string Selection, CapacityStatus, Delivery, Basis;
            internal readonly double Requested, Space, Excess;
            internal readonly bool ObservedRise;
            private readonly double _balance;
            private readonly long _departureRevision;
            private readonly Sample _sample;

            internal Display(EngineerFrame frame, long revision, Sample sample, PitFuelControlSource? source,
                string delivery, long departureRevision, bool before, double tank, double capacity,
                bool assumed, bool? fill, double request, bool observedRise = false)
            {
                Frame = frame;
                Revision = revision;
                Visit = sample?.Visit ?? 0;
                Source = source;
                Delivery = delivery;
                ObservedRise = observedRise;
                _sample = sample;
                _departureRevision = departureRevision;
                Selection = before ? RequestSelection(fill, request) : "UNAVAILABLE";
                Requested = Selection == "OFF" ? 0 : Selection == "ON" ? request : double.NaN;
                Space = before && tank >= 0 && tank <= capacity && capacity > 0 && capacity < double.PositiveInfinity
                    ? capacity - tank : double.NaN;
                Excess = Math.Max(0, Requested - Space);
                CapacityStatus = double.IsNaN(Space) ? "UNAVAILABLE" : assumed ? "DEGRADED" : "VALID";
                if (!double.IsNaN(Excess))
                {
                    Basis = "WILL_ADD";
                    _balance = tank + Math.Min(Requested, Space);
                }
                else if (sample?.ProjectionValid == true)
                {
                    Basis = "ESTIMATE";
                    _balance = sample.ExitFuel;
                }
                else if (delivery == "SEALED" && tank >= 0 && tank < double.PositiveInfinity)
                {
                    Basis = "ACTUAL";
                    _balance = tank;
                }
                else Basis = "UNAVAILABLE";
            }

            internal string Strategy => Source == PitFuelControlSource.Push ? "PUSH" :
                Source == PitFuelControlSource.Norm ? "NORM" : Source == PitFuelControlSource.Save ? "SAVE" :
                Source == PitFuelControlSource.Stby ? "STBY" : "UNAVAILABLE";

            internal double Delta(FuelGuidance guidance, out string status)
            {
                status = "UNAVAILABLE";
                if (Basis == "UNAVAILABLE" || Strategy == "UNAVAILABLE" || guidance?.Runtime == null ||
                    guidance.Revision <= 0 || !guidance.Measured ||
                    (Basis == "ESTIMATE" && _sample.Match(guidance) == null) ||
                    (Basis == "ACTUAL" && guidance.Revision <= _departureRevision)) return double.NaN;
                var runtime = guidance.Runtime;
                var row = Source == PitFuelControlSource.Push ? runtime.Push :
                    Source == PitFuelControlSource.Save ? runtime.Save : runtime.Norm;
                if (!row.Valid) return double.NaN;
                status = CapacityStatus == "DEGRADED" ? "DEGRADED" : runtime.Status(row);
                return row.Margin(_balance);
            }
        }

        private static string RequestSelection(bool? fill, double request) => fill == false ? "OFF" :
            fill == true && request >= 0 && request < double.PositiveInfinity ? "ON" : "UNAVAILABLE";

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
        internal volatile Display Readout;
        private long _departureRevision, _displayRevision;
        private bool _before;

        internal void Reset()
        {
            Current = null;
            Readout = null;
            _before = false;
            _target = _capacity = _exitTime = double.NaN;
        }

        // A complete transit never creates a measurement. A completed box visit keeps
        // only the actual result through pit exit, including a direct box-to-track edge.
        internal void Observe(EngineerFrame frame, PitFuelMeasurement measurement, PitFuelMeasurement.Result result,
            bool inLane, bool? stall, bool? service, double tank, double capacity, bool? fill,
            double request, bool manual, double noise, PitFuelControlSource? source, long guidanceRevision,
            double previewCapacity, bool assumed, bool preview, PitPhase phase)
        {
            Readout = null;
            if (result == PitFuelMeasurement.Result.Interrupted || !frame.Fresh || !frame.Time.HasValue)
            {
                Reset();
                return;
            }

            if (preview)
            {
                if (stall == false && service == false)
                    Readout = new Display(frame, ++_displayRevision, null, source, "BEFORE", 0,
                        true, tank, previewCapacity, assumed, fill, request);
                return;
            }
            if (measurement.Started)
            {
                Reset();
                ++_visit;
                _before = true;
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
                    frame.Time.Value >= _exitTime + DepartureHoldSeconds)
                {
                    Reset();
                    return;
                }
                double actual = completed ? measurement.Litres ?? double.NaN : previous.Delivered;
                Current = new Sample(frame, ++_revision, _visit, "DEPARTED", tank, actual);
                if (completed) _departureRevision = guidanceRevision;
                Readout = new Display(frame, ++_displayRevision, Current, source,
                    double.IsNaN(actual) ? "UNKNOWN" : "SEALED", _departureRevision,
                    false, tank, double.NaN, false, null, double.NaN);
                return;
            }
            if (!inLane)
            {
                Reset();
                return;
            }

            string selection = RequestSelection(fill, request);
            double requested = selection == "OFF" ? 0 : selection == "ON" ? request : double.NaN;
            bool boxed = measurement.Open;
            double delivered = boxed ? measurement.Litres ?? double.NaN : double.NaN;
            double prior = previous?.State == "APPROACH" ? 0 : previous?.Delivered ?? double.NaN;
            bool rising = boxed && stall == true && tank >= 0 && previous != null && frame.Time > previous.Frame.Time &&
                delivered > prior + noise;
            double remaining = double.NaN;
            // Never re-anchor an edit, countdown, automatic selection or second segment.
            // An observed rise before CORE opens its measurement also loses provenance.
            bool sameIntent = manual && selection == "ON" && request > 0 && request == _target;
            bool supportedTank = capacity == _capacity && capacity > 0 && capacity < double.PositiveInfinity &&
                tank >= 0 && tank <= capacity;
            // An open lane visit can outlast a missed box. Retire the forecast
            // without disturbing CORE's independent observation of this visit.
            bool approaching = phase == PitPhase.EnteringPits || phase == PitPhase.ApproachingBox;
            bool consistent = boxed
                ? stall == true && service.HasValue && delivered >= 0 && delivered <= request + noise &&
                    (delivered <= noise || service == true)
                : approaching && stall == false && service == false && (previous == null || tank <= previous.Tank + noise);
            _before &= !boxed && consistent;
            if (!sameIntent || !supportedTank || !consistent)
            {
                _target = double.NaN;
            }
            else if (rising && service == true)
            {
                // A flat high point cannot distinguish a pause, abandonment or a tyre tail.
                // Compare two CORE samples only. Never integrate deltas or use the gauge latch.
                remaining = Math.Max(0, Math.Min(capacity - tank, _target - delivered));
                if (remaining == 0) _target = double.NaN;
            }

            string state = !boxed ? "APPROACH" : double.IsNaN(remaining) ? "IN_BOX" : "ESTIMATING";
            Current = new Sample(frame, ++_revision, _visit, state, tank, delivered, selection,
                requested, remaining, capacity);
            string delivery = _before ? "BEFORE" :
                !boxed || stall != true || !service.HasValue || double.IsNaN(delivered) || double.IsNaN(tank) ? "UNKNOWN" :
                !double.IsNaN(remaining) ? "RISING" :
                double.IsNaN(_target) ? "WITHDRAWN" : delivered > noise ? "STEP_GAP" : "WAITING";
            Readout = new Display(frame, ++_displayRevision, Current, source, delivery, 0,
                _before, tank, previewCapacity, assumed, fill, request, rising);
        }
    }
}
