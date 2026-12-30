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
    internal sealed partial class LiveTrial
    {
        private readonly string marker;
        private readonly long origin;
        private readonly List<string> events = new List<string>();
        private long previous, start, expires;
        private long confirmUntil = long.MaxValue;
        private int position, consumed, stopped, returned;
        private readonly bool second;
        internal bool Consumed => Volatile.Read(ref consumed) != 0;
        internal bool Returned => Volatile.Read(ref returned) != 0;
        internal void Record(string name, long seq) => Note(name, seq);

        internal static bool CleanLive(TransportSample r) =>
            r.CallbackManager && r.HasManager && r.Mode == "Live" && r.ModeAfter == "Live" &&
            r.ManagerState == "Observed" && r.StatusState == "Absent" && !r.HasStatus &&
            !r.HasFrame && r.Position == null && r.File == null && r.Faults == null;

        private bool idle, tracking, advancing;
        private static readonly long Hz = Stopwatch.Frequency;

        internal LiveTrial(string marker, long origin, bool second)
        {
            this.marker = marker;
            this.second = second;
            this.origin = origin;
        }

        private void Note(string name, long sequence, Exception error = null)
        {
            long now = Stopwatch.GetTimestamp();
            var utc = DateTime.UtcNow;
            Publish(name, sequence, now, utc);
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
            Revoke(seq);
            Note(reason, seq, error);
        }

        private bool Expected(TransportSample r) =>
            r.CallbackManager && r.HasManager && r.ManagerId == "Same" && r.ManagerState == "Observed" &&
            r.Mode == "Replay" && r.ModeAfter == "Replay" && r.FrameMode == "Replay" && r.DataCore == "Replay" &&
            r.HasStatus && r.StatusState == "Populated" && r.HasMetadata && r.Faults == null &&
            r.Reader == "IRacing" &&
            (second
                ? r.File == "20261005_104221.telemetry.json" && r.Car == "Caterham 420R" &&
                  r.Track == "zandvoort 2023 gp" && string.IsNullOrEmpty(r.Description) && r.Total == 83938
                : r.File == "20260616_133857.telemetry.json" && r.Car == "McLaren 720S GT3 EVO" &&
                  r.Track == "spielberg gp" && r.Description == "Pit Entries" && r.Total == 9460) &&
            r.Min == 0 && r.Max == r.Total && r.Timestamps == true &&
            r.UseTimestamps == true && r.Speed == 1 && r.Paused == false && r.Position >= 0 && r.Position < 730;

        // OS process presence is independent of the recorded GameRunning flag.
        internal static bool SimulatorPresent()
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
                bool hadConfirmation = tracking;
                if (!tracking)
                {
                    if (!Baseline(r, gap)) return;
                    if (CleanLive(r))
                    {
                        if (start != 0) { Reject("RefusedEntry", r.Sequence); return; }
                        idle = true;
                        return;
                    }
                    if (!Enter(r)) return;
                    if (start == 0) start = r.Tick;
                    tracking = true;
                    Note("RecordingConfirmed", r.Sequence);
                }
                else if (!Expected(r) || r.StatusId != "Same" || r.Position <= position ||
                         Math.Abs(r.Position.Value - position - 60.0 * gap / Hz) > 15)
                { Reject("RefusedProgress", r.Sequence); return; }

                long now = Stopwatch.GetTimestamp();
                double seconds = (r.Tick - start) / (double)Hz;
                if (gap <= 0 || gap >= Hz || now < r.Tick || now - r.Tick > Hz / 4 ||
                    now >= expires || (!advancing && now >= confirmUntil) || seconds > 11)
                { Reject("Expired", r.Sequence); return; }
                if (hadConfirmation && !advancing)
                {
                    advancing = true;
                    Note("Advancing", r.Sequence);
                }
                position = r.Position.Value;
                if (!advancing || seconds < 9.65) return;
                if (position < 550 || position > 690 || !Valid() || SimulatorPresent())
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
                    replay.TotalRecords != r.Total || replay.RangeMin != 0 || replay.RangeMax != r.Total ||
                    replay.Position < position || replay.Position > position + 30 || replay.IsPaused ||
                    !replay.HasTimestamps || !replay.UseTimestamps || replay.ReplaySpeedMultiplier != 1)
                { Reject("RefusedStatus", r.Sequence); return; }

                if (!ReferenceEquals(plugin.GameManager, game) || game.ReplayMode != ReplayModes.Replay ||
                    !Valid() || ui.HasShutdownStarted || Stopwatch.GetTimestamp() >= expires || Stopwatch.GetTimestamp() - r.Tick > Hz / 3 ||
                    Volatile.Read(ref stopped) != 0)
                { Reject("RefusedFinal", r.Sequence); return; }
                Note("Admitted", r.Sequence);
                Note("Invoking", r.Sequence);
                if (!Valid() || Volatile.Read(ref stopped) != 0) { Reject("Cancelled", r.Sequence); return; }
                try { game.ReplayMode = ReplayModes.Live; }
                catch (Exception ex) { Note("SetterFault", r.Sequence, ex); return; }
                Note("Returned", r.Sequence);
                Volatile.Write(ref returned, 1);
            }
            catch (Exception ex) { Reject("DispatchFault", r.Sequence, ex); }
        }
    }
}
