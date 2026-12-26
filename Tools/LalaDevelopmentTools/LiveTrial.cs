using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using GameReaderCommon;
using SimHub.Plugins;

namespace Lala.Development
{
    // Per Init, first playback opportunity only. No action, polling loop or persistent setting.
    internal sealed class LiveTrial
    {
        private readonly string marker;
        private readonly long origin;
        private readonly List<string> events = new List<string>();
        private long previous, start, expires;
        private int position, consumed, stopped;
        private bool idle, tracking;
        private static readonly long Hz = Stopwatch.Frequency;

        internal LiveTrial(string pending, long origin)
        {
            marker = Path.ChangeExtension(pending, ".arm");
            this.origin = origin;
        }

        private void Note(string name, long sequence, Exception error = null)
        {
            long now = Stopwatch.GetTimestamp();
            var utc = DateTime.UtcNow;
            lock (events)
                events.Add(string.Format(CultureInfo.InvariantCulture, "{0:o},{1:F4},{2},{3},{4},{5}",
                    utc, (now - origin) * 1000.0 / Hz, sequence, Environment.CurrentManagedThreadId,
                    name, error?.GetType().FullName));
        }

        internal void Stop() => Interlocked.Exchange(ref stopped, 1);

        internal void Export()
        {
            lock (events)
            {
                if (events.Count == 0) return;
                using (var file = new StreamWriter(new FileStream(Path.ChangeExtension(marker, ".events.csv"),
                    FileMode.CreateNew, FileAccess.Write)))
                {
                    file.WriteLine("Utc,ElapsedMs,Sequence,Thread,Event,Exception");
                    foreach (var line in events) file.WriteLine(line);
                }
            }
        }

        private void Reject(string reason, long seq, Exception error = null)
        {
            Interlocked.Exchange(ref consumed, 1);
            Note(reason, seq, error);
        }

        private static bool Expected(TransportSample r) =>
            r.CallbackManager && r.HasManager && r.ManagerId == "Same" && r.ManagerState == "Observed" &&
            r.Mode == "Replay" && r.ModeAfter == "Replay" && r.FrameMode == "Replay" && r.DataCore == "Replay" &&
            r.HasStatus && r.StatusState == "Populated" && r.HasMetadata && r.Faults == null &&
            r.File == "20260616_133857.telemetry.json" && r.Reader == "IRacing" &&
            r.Car == "McLaren 720S GT3 EVO" && r.Track == "spielberg gp" && r.Description == "Pit Entries" &&
            r.Total == 9460 && r.Min == 0 && r.Max == 9460 && r.Timestamps == true &&
            r.UseTimestamps == true && r.Speed == 1 && r.Paused == false && r.Position >= 0 && r.Position < 730;

        // OS process presence is independent of the recorded GameRunning flag.
        private static bool SimulatorPresent()
        {
            var processes = Process.GetProcesses();
            try
            {
                foreach (var process in processes)
                    if (process.ProcessName.StartsWith("iRacingSim", StringComparison.OrdinalIgnoreCase)) return true;
                return false;
            }
            finally { foreach (var process in processes) process.Dispose(); }
        }

        internal void Observe(TransportSample r, PluginManager plugin, WeakReference manager, WeakReference status)
        {
            if (Volatile.Read(ref consumed) != 0 || Volatile.Read(ref stopped) != 0) return;
            try
            {
                long gap = r.Tick - previous;
                previous = r.Tick;
                if (!tracking)
                {
                    if (r.Mode == "Live" && r.ManagerState == "Observed" && r.StatusState == "Absent" &&
                        !r.HasFrame && r.Faults == null)
                    {
                        idle = true;
                        return;
                    }
                    // Check exactly once, at the first departure from a clean idle baseline.
                    if (!File.Exists(marker))
                    {
                        idle = false;
                        if (r.Mode == "Replay" || r.Mode == "Record" || r.HasFrame)
                            Reject("Disarmed", r.Sequence);
                        return;
                    }
                    string used = Path.ChangeExtension(marker, ".used");
                    File.Move(marker, used);
                    var file = new FileInfo(used);
                    double age = (DateTime.UtcNow - file.LastWriteTimeUtc).TotalSeconds;
                    if (!idle || file.Length != 0 || age < 0 || age > 15 || !Expected(r) || r.Position > 65)
                    { Reject("RefusedEntry", r.Sequence); return; }
                    start = r.Tick;
                    expires = start + (long)((30 - age) * Hz);
                    tracking = true;
                    Note("Armed", r.Sequence);
                    Note("RecordingConfirmed", r.Sequence);
                }
                else if (!Expected(r) || r.StatusId != "Same" || r.Position <= position ||
                         Math.Abs(r.Position.Value - position - 60.0 * gap / Hz) > 15)
                { Reject("RefusedProgress", r.Sequence); return; }

                long now = Stopwatch.GetTimestamp();
                double seconds = (r.Tick - start) / (double)Hz;
                if (gap <= 0 || gap >= Hz || now < r.Tick || now - r.Tick > Hz / 4 ||
                    now >= expires || seconds > 11)
                { Reject("Expired", r.Sequence); return; }
                position = r.Position.Value;
                if (seconds < 9.65) return;
                if (position < 550 || position > 690 || SimulatorPresent())
                { Reject("RefusedContext", r.Sequence); return; }
                if (Interlocked.Exchange(ref consumed, 1) != 0) return;
                var ui = System.Windows.Application.Current?.Dispatcher;
                if (ui == null || ui.HasShutdownStarted || ui.HasShutdownFinished || Volatile.Read(ref stopped) != 0)
                { Reject("NoDispatcher", r.Sequence); return; }
                Note("Queued", r.Sequence);
                ui.BeginInvoke(new Action(() => Dispatch(r, plugin, manager, status)));
            }
            catch (Exception ex) { Reject("AdmissionFault", r.Sequence, ex); }
        }

        private void Dispatch(TransportSample r, PluginManager plugin, WeakReference manager, WeakReference status)
        {
            try
            {
                var ui = System.Windows.Application.Current?.Dispatcher;
                if (Volatile.Read(ref stopped) != 0 || ui == null || !ui.CheckAccess() ||
                    ui.HasShutdownStarted || ui.HasShutdownFinished || SimulatorPresent())
                { Reject("RefusedDispatch", r.Sequence); return; }
                var game = plugin.GameManager;
                if (game == null || !ReferenceEquals(game, manager?.Target) || game.ReplayMode != ReplayModes.Replay)
                { Reject("RefusedMode", r.Sequence); return; }
                var replay = game.GetReplayStatus();
                var meta = replay?.Metadata;
                if (replay == null || !ReferenceEquals(replay, status?.Target) || meta == null ||
                    Path.GetFileName(replay.FileName) != r.File || meta.GameAndReader != r.Reader ||
                    meta.CarModel != r.Car || meta.TrackName != r.Track || meta.Description != r.Description ||
                    replay.TotalRecords != 9460 || replay.RangeMin != 0 || replay.RangeMax != 9460 ||
                    replay.Position < position || replay.Position > position + 30 || replay.IsPaused ||
                    !replay.HasTimestamps || !replay.UseTimestamps || replay.ReplaySpeedMultiplier != 1)
                { Reject("RefusedStatus", r.Sequence); return; }

                if (!ReferenceEquals(plugin.GameManager, game) || game.ReplayMode != ReplayModes.Replay ||
                    ui.HasShutdownStarted || Stopwatch.GetTimestamp() >= expires || Stopwatch.GetTimestamp() - r.Tick > Hz / 3 ||
                    Volatile.Read(ref stopped) != 0)
                { Reject("RefusedFinal", r.Sequence); return; }
                Note("Admitted", r.Sequence);
                Note("Invoking", r.Sequence);
                try { game.ReplayMode = ReplayModes.Live; }
                catch (Exception ex) { Note("SetterFault", r.Sequence, ex); return; }
                Note("Returned", r.Sequence);
            }
            catch (Exception ex) { Reject("DispatchFault", r.Sequence, ex); }
        }
    }
}
