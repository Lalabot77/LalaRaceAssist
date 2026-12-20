using System;

namespace LaunchPlugin
{
    // Fuel Model. PitEngine supplies the visit edges. No service request, profile or flow timer.
    internal sealed class PitFuelMeasurement
    {
        internal enum Result { None, Interrupted, Completed }

        private bool _outside, _approach, _consumed, _valid;
        private double _previous, _baseline, _high;
        internal bool Started { get; private set; }
        internal bool Open { get; private set; }
        internal double? Litres { get; private set; }

        internal Result Observe(bool continuous, bool authorised, bool wasInLane, bool inLane, PitPhase phase,
            bool? stall, double speed, double level, double capacity, double maxStep)
        {
            Started = false;
            bool boxed = inLane && phase == PitPhase.InBox;
            bool usable = level >= 0 && level <= capacity && capacity > 0 && capacity < double.PositiveInfinity;
            bool outside = authorised && !inLane && stall == false && speed > 0;
            if (!continuous || !authorised)
            {
                bool lost = Open || _approach || (boxed && !_consumed);
                Open = _approach = false;
                _outside = outside; // CORE 021 seed frame may arm a future approach, never an exit.
                _consumed = inLane && (_consumed || lost);
                Litres = null;
                return lost ? Result.Interrupted : Result.None;
            }

            if (!wasInLane && inLane)
            {
                Started = _approach = _outside && stall == false && speed > 0;
                _consumed = false;
                Litres = null;
            }
            _outside = outside;

            if (boxed && !Open && !_consumed)
            {
                if (!_approach)
                {
                    _consumed = true;
                    Litres = null;
                    return Result.Interrupted;
                }
                Open = true;
                _approach = false;
                // Include a rise on the first boxed tick. Until the first rise, allow idle burn.
                _baseline = _high = _previous;
            }

            if (Open)
            {
                // The SimHub level advances in steps. A learning-rate filter would reject
                // genuine fills. Reject broken samples and retain only a continuous high point.
                double step = level - _previous;
                _valid &= usable && Math.Abs(step) <= maxStep && step >= -0.1 &&
                    (level != 0 || _previous == 0) && (!inLane || stall.HasValue);
                if (_high == _baseline && level < _baseline) _baseline = _high = level;
                _high = Math.Max(_high, level);
                Litres = _valid ? (double?)(_high - _baseline) : null;
                if (wasInLane && (!inLane || (phase == PitPhase.LeavingBox && stall == false)))
                {
                    Open = false;
                    _consumed = true;
                    return Result.Completed;
                }
            }
            else if (_approach)
            {
                _valid = usable && stall.HasValue;
            }

            if (!inLane)
            {
                _approach = _consumed = false;
                Litres = null;
            }
            _previous = level;
            return Result.None;
        }
    }
}
