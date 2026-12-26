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
    // The second permission name becomes visible only after two fresh Live samples.
    // Every pending dispatcher delegate belongs exclusively to its originating trial.
    internal sealed class TrialPair
    {
        private readonly LiveTrial first, second;
        private int liveSamples;
        private long previous;

        internal TrialPair(string pending, long origin)
        {
            first = new LiveTrial(Path.ChangeExtension(pending, ".1.arm"), origin, false);
            second = new LiveTrial(Path.ChangeExtension(pending, ".2." + Guid.NewGuid().ToString("N") + ".arm"), origin, true);
        }

        internal void Stop() { first.Stop(); second.Stop(); }
        internal void Export() { first.Export(); second.Export(); }

        internal void Observe(TransportSample r, PluginManager plugin, WeakReference manager, WeakReference status)
        {
            var gap = r.Tick - previous;
            previous = r.Tick;
            if (!first.Consumed)
            {
                first.Observe(r, plugin, manager, status);
                return;
            }
            if (liveSamples < 0) return;
            if (liveSamples < 2)
            {
                // Require immediate acknowledgement. A delayed or failed first call cannot qualify a retry.
                if (!first.Returned || gap <= 0 || gap >= Stopwatch.Frequency ||
                    Stopwatch.GetTimestamp() - r.Tick > Stopwatch.Frequency / 4 ||
                    !LiveTrial.CleanLive(r) || r.ManagerId != "Same")
                {
                    first.Stop();
                    first.Record("NoSecondBaseline", r.Sequence);
                    liveSamples = -1;
                    return;
                }
                if (++liveSamples == 1)
                {
                    first.Stop();
                    first.Record("Cleared", r.Sequence);
                    return;
                }
                second.Offer(r);
                return;
            }
            second.Observe(r, plugin, manager, status);
        }
    }

    internal sealed class LiveTrial
    {
        private readonly string marker;
        private readonly long origin;
        private readonly List<string> events = new List<string>();
        private long previous, start, expires;
        private int position, consumed, stopped, returned;
        private readonly bool second;
        private long offered;
        internal bool Consumed => Volatile.Read(ref consumed) != 0;
        internal bool Returned => Volatile.Read(ref returned) != 0;
        internal void Record(string name, long seq) => Note(name, seq);

        internal static bool CleanLive(TransportSample r) =>
            r.CallbackManager && r.HasManager && r.Mode == "Live" && r.ModeAfter == "Live" &&
            r.ManagerState == "Observed" && r.StatusState == "Absent" && !r.HasStatus &&
            !r.HasFrame && r.Position == null && r.File == null && r.Faults == null;

        internal void Offer(TransportSample r)
        {
            if (Volatile.Read(ref stopped) != 0) return;
            try
            {
                if (File.Exists(marker)) { Reject("EarlyPermission", r.Sequence); return; }
                // Empty readiness receipt only. A separate operator-created .arm is still required.
                using (File.Open(Path.ChangeExtension(marker, ".ready"), FileMode.CreateNew, FileAccess.Write)) { }
                offered = previous = r.Tick;
                idle = true;
                Note("Baseline", r.Sequence);
            }
            catch (Exception ex) { Reject("OfferFault", r.Sequence, ex); }
        }
        private bool idle, tracking;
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
            if (second && offered != 0 && !tracking)
            {
                try { File.Move(Path.ChangeExtension(marker, ".ready"), Path.ChangeExtension(marker, ".withdrawn")); }
                catch (Exception ex) { Note("WithdrawalFault", seq, ex); }
            }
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
                    if (second && (offered == 0 || r.Tick - offered >= 35 * Hz || gap <= 0 || gap >= Hz ||
                        r.ManagerId != "Same" || (!CleanLive(r) && r.Mode != "Replay")))
                    { Reject("InvalidBaseline", r.Sequence); return; }
                    if (CleanLive(r))
                    {
                        idle = true;
                        return;
                    }
                    // Check exactly once, at the first departure from a clean idle baseline.
                    if (!File.Exists(marker))
                    {
                        idle = false;
                        if (second || r.Mode == "Replay" || r.Mode == "Record" || r.HasFrame)
                            Reject("Disarmed", r.Sequence);
                        return;
                    }
                    string used = Path.ChangeExtension(marker, ".used");
                    File.Move(marker, used);
                    var file = new FileInfo(used);
                    double age = (DateTime.UtcNow - file.LastWriteTimeUtc).TotalSeconds;
                    if (!idle || file.Length != 0 || age < 0 || age > 15 || !Expected(r) || r.Position > 65)
                    { Reject("RefusedEntry", r.Sequence); return; }
                    if (second) File.Move(Path.ChangeExtension(marker, ".ready"), Path.ChangeExtension(marker, ".accepted"));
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
                    replay.TotalRecords != r.Total || replay.RangeMin != 0 || replay.RangeMax != r.Total ||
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
                Volatile.Write(ref returned, 1);
            }
            catch (Exception ex) { Reject("DispatchFault", r.Sequence, ex); }
        }
    }
}
