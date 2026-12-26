using System;
using System.Collections.Generic;
using System.Threading;

namespace LaunchPlugin
{
    internal sealed partial class RecoveryAuthority
    {
        // The owner freezes its payload and destination and finishes preparation before calling.
        // Carry the observation from proposal time, never a freshly acquired replacement.
        internal abstract class PreparedCommit
        {
            internal readonly Observation Origin;
            internal readonly Guid Operation;
            internal readonly string Event, Entry;
            internal readonly object OwnerSync;

            protected PreparedCommit(Observation origin, Guid operation, string eventId, string entry, object ownerSync)
            {
                Origin = origin;
                Operation = operation;
                Event = eventId;
                Entry = entry;
                OwnerSync = ownerSync;
            }

            // Under OwnerSync only. Check revision, acknowledgement, materiality and provenance in memory.
            internal abstract bool ValidateOwner(EngineerFrame current);
        }

        // Single writer reservation, not a lock held across the owner's storage call.
        // Start/End and withdrawal must not release an already admitted writer.
        private Admission _writer;
        private object _admittedInterval;
        private HashSet<Guid> _admitted;

        internal sealed class Admission : IDisposable
        {
            private readonly RecoveryAuthority _authority;
            private readonly PreparedCommit _transaction;
            private bool _taken;
            internal readonly Callback AdmittedAt;

            internal Admission(RecoveryAuthority authority, PreparedCommit transaction, Callback admittedAt)
            {
                _authority = authority;
                _transaction = transaction;
                AdmittedAt = admittedAt;
            }

            // Delivery only. The decision is irreversible even if telemetry has since withdrawn.
            internal bool TryTake(PreparedCommit transaction)
            {
                lock (_authority._sync)
                {
                    if (_authority._writer != this || _taken || _transaction != transaction ||
                        Monitor.IsEntered(_transaction.OwnerSync)) return false;
                    _taken = true;
                    return true;
                }
            }

            public void Dispose()
            {
                lock (_authority._sync)
                {
                    if (_authority._writer == this) _authority._writer = null;
                }
            }
        }

        // Caller holds the owner monitor continuously through validation and admission.
        // Release it before any I/O. No owner call, wait or storage under the CORE monitor.
        internal Admission TryEnterCommit(PreparedCommit prepared, EngineerFrame current)
        {
            if (prepared == null || current == null || prepared.OwnerSync == null ||
                !Monitor.IsEntered(prepared.OwnerSync) || prepared.Operation == Guid.Empty) return null;

            var origin = prepared.Origin;
            if (!origin.Qualified || origin.Frame.Event != prepared.Event || origin.Frame.Entry != prepared.Entry ||
                !prepared.ValidateOwner(current)) return null;

            lock (_sync)
            {
                if (_writer != null) return null;
                // Re-enter the same monitor so ReadFor remains the only current-frame/age test.
                var latest = ReadFor(current);
                if (!latest.Qualified || latest.Interval != origin.Interval ||
                    latest.Callback.Lifetime != origin.Callback.Lifetime ||
                    origin.Callback.Sequence <= 0 || origin.Callback.Sequence > latest.Callback.Sequence ||
                    !origin.Frame.SameSubject(current)) return null;

                // Reconstructed requests with the same ID cannot enter twice, even after failure.
                // A retired interval can never pass the identity comparison above.
                if (_admittedInterval != latest.Interval)
                {
                    _admitted = new HashSet<Guid>();
                    _admittedInterval = latest.Interval;
                }
                if (!_admitted.Add(prepared.Operation)) return null;
                return _writer = new Admission(this, prepared, latest.Callback);
            }
        }
    }
}
