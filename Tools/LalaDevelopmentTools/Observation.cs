using System;
using System.Diagnostics;
using System.Globalization;

namespace Lala.Development
{
    // Retain no mutable host objects or unbounded host strings.
    internal sealed class Observation
    {
        internal const string Version = "0.5.1.0";
        internal static readonly Observation Waiting = new Observation(0, 0, "Waiting", "Unknown");
        internal static readonly Observation Retired = new Observation(0, 0, "Retired", "Unknown");

        internal readonly long Sequence;
        internal readonly TransportSample Transport;
        private readonly long timestamp;
        private readonly string state;
        private readonly string mode;

        private Observation(long sequence, long now, string state, string mode, TransportSample row = null)
        {
            Sequence = sequence;
            timestamp = now;
            this.state = state;
            this.mode = mode;
            Transport = row;
        }

        internal bool Due(long now) => this != Retired &&
            (this == Waiting || now - timestamp >= Stopwatch.Frequency / 2);

        internal Observation Next(long now, bool hasManager, bool hasFrame, string value, TransportSample row = null)
        {
            if (!Due(now)) return this;
            string next = !hasManager ? "NoCallbackManager" : row?.FrameFault == true ? "FrameFault" :
                !hasFrame ? "NoFrame" :
                value == null || value.Length == 0 ? "NoMode" :
                value == "Live" || value == "Replay" || value == "Record" ? "Reported" : "Unrecognised";
            return new Observation(Sequence + 1, now, next, next == "Reported" ? value : "Unknown", row);
        }

        internal string State(long now) => Sequence > 0 && now - timestamp >= 2 * Stopwatch.Frequency
            ? "Stale" : state;

        internal string Mode(long now) => State(now) == "Reported" ? mode : "Unknown";

        internal string ManagerState(long now) => Transport == null || State(now) == "Stale"
            ? State(now) : Transport.ManagerState;

        internal string ManagerMode(long now) => ManagerState(now) == "Observed" ? Transport.Mode : "Unknown";

        internal string StatusState(long now) => Transport == null || State(now) == "Stale"
            ? State(now) : Transport.StatusState;

        // Only fixed event names, generated hex IDs and numeric counts reach the shared host log.
        internal enum Event { Started, InitFault, SampleFault, CleanupFault, ExchangeAborted, ExchangeFault, ExportFault, Ended }

        internal static string Line(Event kind, Guid instance, long sequence) =>
            "[LalaDevTools] " + kind + " v=" + Version + " id=" + instance.ToString("N") +
            " samples=" + sequence.ToString(CultureInfo.InvariantCulture);
    }
}
