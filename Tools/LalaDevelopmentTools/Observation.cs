using System;
using System.Diagnostics;
using System.Globalization;

namespace Lala.Development
{
    // Retain no mutable host objects or unbounded host strings.
    internal sealed class Observation
    {
        internal const string Version = "0.1.0.0";
        internal static readonly Observation Waiting = new Observation(0, 0, "Waiting", "Unknown");
        internal static readonly Observation Retired = new Observation(0, 0, "Retired", "Unknown");

        internal readonly long Sequence;
        private readonly long timestamp;
        private readonly string state;
        private readonly string mode;

        private Observation(long sequence, long now, string state, string mode)
        {
            Sequence = sequence;
            timestamp = now;
            this.state = state;
            this.mode = mode;
        }

        internal bool Due(long now) => this != Retired &&
            (this == Waiting || now - timestamp >= Stopwatch.Frequency / 2);

        internal Observation Next(long now, bool hasManager, bool hasFrame, string value)
        {
            if (!Due(now)) return this;
            string next = !hasManager ? "NoCallbackManager" : !hasFrame ? "NoFrame" :
                value == null || value.Length == 0 ? "NoMode" :
                value == "Live" || value == "Replay" || value == "Record" ? "Reported" : "Unrecognised";
            return new Observation(Sequence + 1, now, next, next == "Reported" ? value : "Unknown");
        }

        internal string State(long now) => Sequence > 0 && now - timestamp >= 2 * Stopwatch.Frequency
            ? "Stale" : state;

        internal string Mode(long now) => State(now) == "Reported" ? mode : "Unknown";

        // Only fixed event names, generated hex IDs and numeric counts reach the shared host log.
        internal enum Event { Started, InitFault, SampleFault, CleanupFault, Ended }

        internal static string Line(Event kind, Guid instance, long sequence) =>
            "[LalaDevTools] " + kind + " v=" + Version + " id=" + instance.ToString("N") +
            " samples=" + sequence.ToString(CultureInfo.InvariantCulture);
    }
}
