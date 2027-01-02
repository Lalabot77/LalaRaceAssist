using System;
using System.Collections.Generic;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace LaunchPlugin
{
    // Command-side evidence only. No planner, service delivery or persistent toggle state.
    internal sealed class PitFuelRequests
    {
        internal enum Mirror { Normal, Deferred, Compatible, Uncertain, External }

        internal sealed class View
        {
            internal readonly string State, Next, Outcome, Reason;
            internal bool Eligible => Next != "NONE";
            internal bool Pending => State == "PENDING";

            internal View(string reason, string state = "UNAVAILABLE", string outcome = "IDLE")
            {
                State = state;
                Outcome = outcome;
                Reason = reason;
                Next = state == "MAX" ? "ZERO" : state == "ZERO" || state == "INTERMEDIATE" ? "MAX" : "NONE";
            }
        }

        private static readonly View Locked = new View("AUTHORITY");
        private static readonly View Stale = new View("STALE");
        private static readonly View Sending = new View("SENDING", "PENDING", "PENDING");
        private static long Now => Stopwatch.GetTimestamp();
        private static long Window => 3 * Stopwatch.Frequency;
        private static long FreshFor => Stopwatch.Frequency * 5 / 4;
        private static long Debounce => Stopwatch.Frequency * 3 / 4;
        private readonly object _gate = new object();
        private readonly List<RelativeStep> _steps = new List<RelativeStep>();
        private Func<int?> _ticket;
        private Func<PitFuelMaxSnapshot> _read;
        private int? _epoch;
        private int _revision, _legacy;
        private long _sample, _expires, _settle;
        private double _raw = double.NaN;
        private string _pending;
        private bool _sending;
        private View _view = Locked;

        // A relative command can echo whole litres or the observed binary32 scale
        // (one litre = the next Single above 1). Match discrete values, never a band.
        // Only a round-trip through that scale can decode an encoded starting value.
        private readonly struct RelativeStep
        {
            private const double Unit = 1.00000012f; // exactly 1 + 2^-23
            internal readonly double Raw;
            private readonly double _litres;
            private static double Encoded(double litres) => (float)(litres * Unit);

            internal RelativeStep(double before)
            {
                Raw = before;
                double whole = Math.Round(before);
                _litres = before == Encoded(whole) ? whole : before;
            }

            private RelativeStep(double raw, double litres) { Raw = raw; _litres = litres; }

            internal RelativeStep Add(int delta) => new RelativeStep(
                Math.Max(0, Raw + delta), Math.Max(0, _litres + delta));

            internal bool Matches(double raw) => raw == Raw || raw == _litres ||
                (_litres == Math.Truncate(_litres) && raw == Encoded(_litres));
        }

        private int RelativeIndex(double raw)
        {
            for (int i = 0; i < _steps.Count; i++)
                if (_steps[i].Matches(raw)) return i;
            return -1;
        }

        internal void Bind(Func<int?> ticket, Func<PitFuelMaxSnapshot> read)
        {
            _ticket = ticket;
            _read = read;
        }

        internal View Current
        {
            get
            {
                lock (_gate)
                {
                    int? ticket = _ticket?.Invoke();
                    if (!ticket.HasValue) return Locked;
                    if (ticket != _epoch) return Stale;
                    if (_sending || _legacy != 0) return Sending;
                    long age = Now - _sample;
                    if (age < 0 || age >= FreshFor) return Stale;
                    return _view;
                }
            }
        }

        private void Forget()
        {
            _steps.Clear();
            _pending = null;
            _expires = 0;
        }

        internal void Reset()
        {
            lock (_gate)
            {
                _revision++;
                _epoch = null;
                _raw = double.NaN;
                _view = Locked;
                _settle = 0;
                Forget();
            }
        }

        internal void CancelSelection()
        {
            lock (_gate)
            {
                _revision++;
                _settle = Math.Max(_settle, _expires);
                Forget();
                _view = Stale;
            }
        }

        // Other fuel writers supersede attribution. Preserve shared legacy admission.
        internal bool Other(Func<bool> send)
        {
            int? epoch;
            lock (_gate)
            {
                if (_sending) return false;
                epoch = _ticket?.Invoke();
                if (epoch != _epoch) Reset();
                _epoch = epoch;
                _legacy++;
                _revision++;
                Forget();
                _view = Stale;
            }
            bool sent = false;
            try
            {
                sent = send();
                return sent;
            }
            finally
            {
                lock (_gate)
                {
                    _legacy--;
                    _revision++;
                    if (sent && epoch == _epoch) _settle = Now + Window;
                }
            }
        }

        private static bool Valid(double litres) => litres >= 0 && litres <= double.MaxValue;

        internal bool Adjust(int epoch, int delta, Func<double> readRequest, Func<bool> send, Action supersede)
        {
            int revision;
            lock (_gate)
            {
                if (_sending || _legacy != 0 || _ticket() != epoch) return false;
                _sending = true;
                revision = ++_revision;
            }

            bool sent = false;
            double before = double.NaN;
            try
            {
                before = readRequest();
                lock (_gate)
                    if (revision != _revision || _ticket() != epoch) return false;
                sent = send();
                return sent;
            }
            finally
            {
                lock (_gate)
                {
                    _sending = false;
                    if (revision == _revision && _ticket() == epoch)
                    {
                        _revision++;
                        _view = Stale;
                        if (sent) supersede();
                        if (_epoch != epoch || _pending != null || !Valid(before) ||
                            Now >= _expires || (_raw != before && RelativeIndex(before) < 0))
                            Forget();
                        if (_epoch != epoch || !Valid(_raw)) _raw = before;
                        _epoch = epoch;
                        if (sent && Valid(before) && (_raw == before || RelativeIndex(before) >= 0))
                        {
                            // One deadline for the entire burst. Later presses cannot keep a
                            // missing echo alive. Ordered prefixes permit coalesced polls.
                            if (_steps.Count == 0) _expires = Now + Window;
                            var basis = _steps.Count == 0 ? new RelativeStep(before) : _steps[_steps.Count - 1];
                            var next = basis.Add(delta);
                            if (_steps.Count >= 32) Forget();
                            else if (next.Raw != basis.Raw) _steps.Add(next);
                        }
                        if (_steps.Count > 0) _view = new View("ECHO", "PENDING");
                        _settle = Now + Debounce;
                    }
                }
            }
        }

        private static View Classify(PitFuelMaxSnapshot input, string outcome)
        {
            if (input == null) return new View("TELEMETRY", outcome: outcome);
            if (input.FuelEnabled != true) return new View("REFUEL", outcome: outcome);
            if (input.AutoFuel != false) return new View(input.AutoFuel == true ? "AUTO" : "AUTO_UNKNOWN", outcome: outcome);
            if (!input.ServiceClear) return new View("SERVICE", outcome: outcome);
            double space = input.Capacity - input.Fuel;
            double request = input.Request;
            double error = input.HeadroomUncertainty + input.RequestUncertainty;
            if (!Valid(input.Fuel) || !Valid(input.Capacity) || !Valid(request) ||
                !Valid(error) || input.Capacity == 0 || space < 0)
                return new View("TELEMETRY", outcome: outcome);
            if (space <= 0.05 + input.HeadroomUncertainty)
                return new View("FULL", "AMBIGUOUS", outcome);
            // Native quantities, never rounded display litres. A stored request may
            // exceed feasible uplift. Do not promote a near miss across the boundary.
            if (space - request + error > PitFuelControlEngine.MaxFuelOvershootLitres)
                return new View("RANGE", outcome: outcome);
            if (request == 0) return new View("READY", "ZERO", outcome);
            if (request == space || request - space > error)
                return new View("READY", "MAX", outcome);
            if (space - request > error) return new View("READY", "INTERMEDIATE", outcome);
            return new View("PRECISION", "AMBIGUOUS", outcome);
        }

        internal bool Apply(int epoch, Func<bool> manual, Func<bool, bool> send)
        {
            View displayed;
            int revision;
            lock (_gate)
            {
                displayed = Current;
                if (_sending || _legacy != 0 || _ticket() != epoch || _epoch != epoch) return false;
                if (!displayed.Eligible)
                {
                    if (!displayed.Pending) _view = new View(displayed.Reason, displayed.State, "DENIED");
                    return false;
                }
                _sending = true;
                revision = ++_revision;
            }

            bool sent = false, attempted = false;
            try
            {
                var input = _read();
                var fresh = Classify(input, "IDLE");
                lock (_gate)
                {
                    if (revision != _revision || _ticket() != epoch || !manual() ||
                        Now - _sample >= FreshFor ||
                        fresh.State != displayed.State || input.Request != _raw) return false;
                    attempted = true;
                }
                sent = send(displayed.Next == "MAX");
                return sent;
            }
            finally
            {
                lock (_gate)
                {
                    _sending = false;
                    if (revision == _revision && _ticket() == epoch)
                    {
                        _revision++;
                        _settle = Now + Debounce;
                        if (sent)
                        {
                            _pending = displayed.Next;
                            _expires = Now + Window;
                            _view = new View("ECHO", "PENDING", "PENDING");
                        }
                        else _view = attempted ? new View("TRANSPORT", outcome: "FAILED")
                                               : new View("CHANGED", outcome: "DENIED");
                    }
                }
            }
        }

        // Capture before the controller samples. Never apply a poll that straddled a
        // command, a reset or an authority change. No lock spans a host read or send.
        internal int BeginSample(out int? epoch)
        {
            lock (_gate)
            {
                epoch = _ticket?.Invoke();
                return _revision;
            }
        }

        internal Mirror Observe(int revision, int? epoch, PitFuelControlSnapshot snapshot, bool manual, bool legacyPending)
        {
            if (_ticket == null) return Mirror.Normal;
            bool selected = snapshot != null && !snapshot.SuppressFuelControl &&
                snapshot.TelemetryFuelFillEnabled && !snapshot.IracingAutoFuelEnabled;
            var input = epoch.HasValue && selected && manual ? _read() : null;
            lock (_gate)
            {
                if (revision != _revision || epoch != _ticket()) return Mirror.Deferred;
                if (_sending)
                {
                    // An intervening native change can race the submit. A later
                    // matching amount cannot establish ownership across that edit.
                    if (!selected || snapshot.TelemetryRequestedFuelLitres != _raw)
                    {
                        _revision++;
                        Forget();
                        _view = new View("CHANGED", "AMBIGUOUS", "UNCONFIRMED");
                        _settle = Now + Window;
                        _raw = selected ? snapshot.TelemetryRequestedFuelLitres : double.NaN;
                        return selected && Valid(_raw) ? Mirror.Uncertain : Mirror.Normal;
                    }
                    return Mirror.Deferred;
                }
                if (_epoch != epoch || !epoch.HasValue) Reset();
                _revision++;
                _epoch = epoch;
                _sample = Now;
                double raw = selected ? snapshot.TelemetryRequestedFuelLitres : double.NaN;
                double before = _raw;
                _raw = raw;
                string outcome = _view.Outcome;
                if (!selected || !Valid(raw))
                {
                    Forget();
                    string reason = selected ? "TELEMETRY" : snapshot?.IracingAutoFuelEnabled == true ? "AUTO" : "REFUEL";
                    _view = new View(reason, outcome: outcome == "PENDING" ? "UNCONFIRMED" : outcome);
                    // Missing raw fuel must not turn into a fabricated zero transition.
                    return selected ? Mirror.Deferred : Mirror.Normal;
                }

                View next = manual ? Classify(input, outcome) : new View("AUTO");
                if (input != null && input.Request != raw) next = new View("CHANGED", "AMBIGUOUS");
                bool changed = Valid(before) && raw != before;
                Mirror result = changed && !legacyPending && _legacy == 0 &&
                    Math.Ceiling(raw) == Math.Ceiling(before) ? Mirror.External : Mirror.Normal;
                if (_pending != null || _steps.Count > 0)
                {
                    if (_sample >= _expires || (_pending != null && !next.Eligible))
                    {
                        outcome = "UNCONFIRMED";
                        Forget();
                    }
                    else if (changed)
                    {
                        if (_pending != null)
                        {
                            bool matches = next.State == _pending;
                            outcome = matches ? "OBSERVED" : "UNCONFIRMED";
                            result = matches ? Mirror.Compatible : Mirror.Uncertain;
                            Forget();
                        }
                        else
                        {
                            // Consume in order. A revisited value may still be followed
                            // by the remaining alternating steps before the same deadline.
                            int match = RelativeIndex(raw);
                            if (match >= 0)
                            {
                                _steps.RemoveRange(0, match + 1);
                                result = Mirror.Compatible;
                            }
                            else
                            {
                                // Partial / clamped requests cannot prove either origin.
                                bool partial = _steps.Exists(x => (before < raw && raw < x.Raw) ||
                                    (x.Raw < raw && raw < before) || (float)x.Raw == raw);
                                result = partial ? Mirror.Uncertain : Mirror.External;
                                Forget();
                            }
                        }
                    }
                }
                if (_pending != null || _steps.Count > 0 || legacyPending || _legacy != 0)
                    _view = new View("ECHO", "PENDING", _pending != null ? "PENDING" : outcome);
                else if (_sample < _settle)
                    _view = new View("SETTLING", "PENDING", outcome);
                else _view = next.Outcome == outcome ? next : new View(next.Reason, next.State, outcome);
                return result;
            }
        }
    }
}
