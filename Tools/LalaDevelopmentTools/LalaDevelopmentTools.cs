using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using GameReaderCommon;
using SimHub.Plugins;

[assembly: AssemblyTitle("Lala Development Tools")]
[assembly: AssemblyVersion(Lala.Development.Observation.Version)]
[assembly: AssemblyFileVersion(Lala.Development.Observation.Version)]

namespace Lala.Development
{
    [PluginName("Lala Development Tools")]
    [PluginAuthor("Lala")]
    [PluginDescription("Development only. Replay diagnostics and one controller-authorised Live trial.")]
    public sealed class LalaDevelopmentTools : IDataPlugin
    {
        public PluginManager PluginManager { get; set; }

        private Guid instance;
        private Observation current = Observation.Retired;
        private int attached, sampling;
        private readonly object publication = new object();
        private TransportProbe probe;
        internal string EvidenceDirectory = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LalaDevelopmentTools", "Evidence");
        private readonly string[] names = {
            "Replay.Available", "Replay.Version", "Replay.ObservationState",
            "Replay.FrameMode", "Replay.Sequence",
            "Replay.ManagerMode", "Replay.ManagerState", "Replay.StatusState"
        };

        private Observation Latest => Volatile.Read(ref current);

        public void Init(PluginManager pluginManager)
        {
            if (attached != 0) return;
            instance = Guid.NewGuid();
            PluginManager = pluginManager;
            try
            {
                if (pluginManager == null) throw new ArgumentNullException(nameof(pluginManager));
                this.AttachDelegate(names[0], () => Latest != Observation.Retired);
                attached++;
                this.AttachDelegate(names[1], () => Observation.Version);
                attached++;
                this.AttachDelegate(names[2], () => Latest.State(Stopwatch.GetTimestamp()));
                attached++;
                this.AttachDelegate(names[3], () => Latest.Mode(Stopwatch.GetTimestamp()));
                attached++;
                this.AttachDelegate(names[4], () => Latest.Sequence);
                attached++;
                this.AttachDelegate(names[5], () => Latest.ManagerMode(Stopwatch.GetTimestamp()));
                attached++;
                this.AttachDelegate(names[6], () => Latest.ManagerState(Stopwatch.GetTimestamp()));
                attached++;
                this.AttachDelegate(names[7], () => Latest.StatusState(Stopwatch.GetTimestamp()));
                attached++;
                probe = new TransportProbe(instance, EvidenceDirectory);
                Volatile.Write(ref current, Observation.Waiting);
                Log(Observation.Event.Started, 0);
            }
            catch (Exception)
            {
                Log(Observation.Event.InitFault, 0);
                Detach();
            }
        }

        public void DataUpdate(PluginManager pluginManager, ref GameData data)
        {
            var previous = Latest;
            long now = Stopwatch.GetTimestamp();
            if (!previous.Due(now) || Interlocked.Exchange(ref sampling, 1) != 0) return;
            try
            {
                var session = Volatile.Read(ref probe);
                if (session == null || Latest != previous) return;
                var row = session.Capture(pluginManager, data, now, previous.Sequence + 1);
                var next = previous.Next(now, row.CallbackManager, row.HasFrame, row.FrameRaw, row);
                row.FrameMode = next.Mode(now);
                row.FrameState = next.State(now);
                row.ReadMs = (Stopwatch.GetTimestamp() - now) * 1000.0 / Stopwatch.Frequency;
                lock (publication)
                {
                    if (probe != session || Latest != previous) return;
                    session.Append(row);
                    Volatile.Write(ref current, next);
                }
                session.Consider(row, pluginManager);
            }
            catch (Exception)
            {
                // Individual SDK faults are recorded privately by the probe.
                if (Interlocked.CompareExchange(ref current, Observation.Retired, previous) == previous)
                    Log(Observation.Event.SampleFault, previous.Sequence);
            }
            finally { Volatile.Write(ref sampling, 0); }
        }

        public void End(PluginManager pluginManager)
        {
            TransportProbe session;
            Observation last;
            lock (publication)
            {
                last = Interlocked.Exchange(ref current, Observation.Retired);
                session = probe;
                session?.Trial.Stop();
                probe = null;
            }
            if (attached == 0) return;
            Detach();
            try { session?.Finish(); }
            catch (Exception) { Log(Observation.Event.ExportFault, last.Sequence); }
            var retirement = session?.Trial.Retirement;
            if (retirement.HasValue) Log(retirement.Value, last.Sequence);
            Log(Observation.Event.Ended, last.Sequence);
        }

        private void Detach()
        {
            bool failed = false;
            while (attached > 0)
            {
                string name = names[--attached];
                try { PluginManager.DetachDelegate(name, GetType()); }
                catch (Exception) { failed = true; }
            }
            PluginManager = null;
            if (failed) Log(Observation.Event.CleanupFault, 0);
        }

        private void Log(Observation.Event kind, long count)
        {
            try { SimHub.Logging.Current.Info(Observation.Line(kind, instance, count)); }
            catch (Exception) { /* Never propagate a logging failure into the host. */ }
        }
    }
}
