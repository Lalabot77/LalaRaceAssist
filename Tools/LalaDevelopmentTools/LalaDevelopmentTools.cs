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
    [PluginDescription("Development only. Passive callback diagnostics. No playback controls.")]
    public sealed class LalaDevelopmentTools : IDataPlugin
    {
        public PluginManager PluginManager { get; set; }

        private Guid instance;
        private Observation current = Observation.Retired;
        private int attached;
        private readonly string[] names = {
            "Replay.Available", "Replay.Version", "Replay.ObservationState",
            "Replay.FrameMode", "Replay.Sequence"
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
            Observation previous = Latest;
            long now = Stopwatch.GetTimestamp();
            if (!previous.Due(now)) return;
            try
            {
                // Only sample the supplied normalised frame on its own callback.
                var frame = data?.NewData;
                var sample = previous.Next(now, pluginManager != null, frame != null, frame?.ReplayMode);
                Interlocked.CompareExchange(ref current, sample, previous);
            }
            catch (Exception)
            {
                // Retire once instead of retrying a failing read every update.
                if (Interlocked.CompareExchange(ref current, Observation.Retired, previous) == previous)
                    Log(Observation.Event.SampleFault, previous.Sequence);
            }
        }

        public void End(PluginManager pluginManager)
        {
            var last = Interlocked.Exchange(ref current, Observation.Retired);
            if (attached == 0) return;
            Detach();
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
