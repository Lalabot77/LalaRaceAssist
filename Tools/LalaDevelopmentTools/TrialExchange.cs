using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using SimHub.Plugins;

namespace Lala.Development
{
    // Closed, compact JSON. A round trip rejects unknown/duplicate keys, coercion,
    // alternate spellings, trailing data and non-canonical ordering.
    [DataContract]
    internal sealed class Permission
    {
        [DataMember(IsRequired=true)] public string campaignId { get; set; }
        [DataMember(IsRequired=true)] public string family { get; set; }
        [DataMember(IsRequired=true)] public string gate { get; set; }
        [DataMember(IsRequired=true)] public string instance { get; set; }
        [DataMember(IsRequired=true)] public string offer { get; set; }
        [DataMember(IsRequired=true)] public string operation { get; set; }
        [DataMember(IsRequired=true)] public string profile { get; set; }
        [DataMember(IsRequired=true)] public string reader { get; set; }
        [DataMember(IsRequired=true)] public string requestId { get; set; }
        [DataMember(IsRequired=true)] public long entryUntil { get; set; }
        [DataMember(IsRequired=true)] public long frequency { get; set; }
        [DataMember(IsRequired=true)] public long gateTick { get; set; }
        [DataMember(IsRequired=true)] public long hostId { get; set; }
        [DataMember(IsRequired=true)] public long hostStart { get; set; }
        [DataMember(IsRequired=true)] public long invokeUntil { get; set; }
        [DataMember(IsRequired=true)] public long issued { get; set; }
        [DataMember(IsRequired=true)] public long ordinal { get; set; }
        [DataMember(IsRequired=true)] public long schema { get; set; }
        [DataMember(IsRequired=true)] public long target { get; set; }
        [DataMember(IsRequired=true)] public long utc { get; set; }
        [DataMember(IsRequired=true)] public Recording expected { get; set; }
    }

    [DataContract]
    internal sealed class Recording
    {
        [DataMember(IsRequired=true)] public string car { get; set; }
        [DataMember(IsRequired=true)] public string description { get; set; }
        [DataMember(IsRequired=true)] public string file { get; set; }
        [DataMember(IsRequired=true)] public string track { get; set; }
        [DataMember(IsRequired=true)] public int records { get; set; }
        [DataMember(IsRequired=true)] public decimal durationSeconds { get; set; }
    }

    [DataContract]
    internal sealed class StartIntent
    {
        [DataMember(IsRequired=true)] public Permission binding { get; set; }
        [DataMember(IsRequired=true)] public string digest { get; set; }
        [DataMember(IsRequired=true)] public long tick { get; set; }
    }

    [DataContract]
    internal sealed class Receipt
    {
        [DataMember] public Permission binding;
        [DataMember] public string digest, phase, reason, csv, outcome;
        [DataMember] public long number, tick, utc, sequence, thread;
    }

    [DataContract]
    internal sealed class IdleOffer
    {
        [DataMember] public string instance, offer, version;
        [DataMember(EmitDefaultValue = false)] public string idleCampaign;
        [DataMember] public long expires, frequency, hostId, hostStart, sequence, tick, utc;
    }

    internal sealed partial class LiveTrial
    {
        internal TrialExchange Exchange;

        // One LiveTrial per recording. Only the worker binds the request.
        // The sampler latches the first departure and never resets it.
        private Permission request;
        private long firstDeparture;
        internal int Ordinal => second ? 2 : 1;
        internal Permission Request => Volatile.Read(ref request);
        internal long Departure => Interlocked.Read(ref firstDeparture);
        internal void Depart(long tick) => Interlocked.CompareExchange(ref firstDeparture, tick, 0);

        internal void Bind(Permission value)
        {
            if (value.ordinal != Ordinal || Departure != 0 ||
                Interlocked.CompareExchange(ref request, value, null) != null)
                throw new InvalidDataException("Recording already departed or bound");
        }

        internal void CheckDeadlines(long now)
        {
            var p = Request;
            long tick = Departure;
            if (tick == 0 && now >= p.entryUntil) throw new InvalidDataException("Entry deadline expired");
            if (tick != 0 && (tick < p.issued || tick >= p.entryUntil))
                throw new InvalidDataException("Departure outside recording permission");
            if (now >= p.invokeUntil && !Returned) throw new InvalidDataException("Invocation deadline expired");
        }

        // Distinct one-shot state, one chronological event export for this instance.
        internal LiveTrial(LiveTrial first) : this(first.marker, first.origin, true)
        {
            events = first.events;
            Exchange = first.Exchange;
        }
        private bool Baseline(TransportSample r, long gap) => true;
        private void Revoke(long seq) { Stop(); }
        private bool Valid() => Exchange.Valid(this, start);
        private bool sawStatus;
        private int? lastEntryPosition;

        // A manager can enter Replay before the first frame or status. Check
        // every available field even when some other part is still missing.
        private static bool Conflicts(string actual, string expected) =>
            !string.IsNullOrEmpty(actual) && actual != expected;

        internal enum Admission { Reject, Wait, Confirm }

        internal Admission Classify(TransportSample r, Permission p, long now)
        {
            if (p == null || p.ordinal != (second ? 2 : 1) || r.Tick < p.issued ||
                now < r.Tick || now >= p.entryUntil || now >= p.invokeUntil ||
                !r.CallbackManager || !r.HasManager || r.ManagerId != "Same" ||
                r.ManagerState != "Observed" || r.Mode != "Replay" || r.ModeAfter != "Replay" ||
                r.Faults != null || r.FrameFault || Conflicts(r.DataCore, "Replay") ||
                (r.HasFrame ? r.FrameState != "Reported" && r.FrameState != "NoMode" :
                    r.FrameState != "NoFrame") || Conflicts(r.FrameRaw, "Replay") ||
                (r.FrameMode != "Replay" && r.FrameMode != "Unknown"))
                return Admission.Reject;

            if (start == 0)
            {
                start = r.Tick;
                confirmUntil = Math.Min(p.entryUntil, start + 3 * Hz);
            }
            if (now >= confirmUntil) return Admission.Reject;

            var expected = p.expected;
            if (!r.HasStatus)
                return !sawStatus && r.StatusState == "Absent" && r.StatusId == "Absent" &&
                    !r.HasMetadata && r.Position == null && r.File == null ? Admission.Wait : Admission.Reject;

            // Bind freshness at the first non-null status, even without a frame.
            if (sawStatus ? r.StatusId != "Same" : second ?
                r.StatusId != "Changed" && r.StatusId != "PreviousCollected" : r.StatusId != "First")
                return Admission.Reject;
            sawStatus = true;
            if ((r.StatusState != "Populated" && r.StatusState != "Incomplete") ||
                Conflicts(r.File, expected.file + ".json") || Conflicts(r.Reader, p.reader) ||
                Conflicts(r.Car, expected.car) || Conflicts(r.Track, expected.track) ||
                Conflicts(r.Description, expected.description) ||
                r.Total != expected.records || r.Min != 0 || r.Max != expected.records ||
                r.Timestamps != true || r.UseTimestamps != true || r.Speed != 1 || r.Paused != false ||
                !r.Position.HasValue || r.Position < 0 || r.Position > 65 || r.Position < lastEntryPosition)
                return Admission.Reject;
            lastEntryPosition = r.Position;
            return r.HasFrame && r.FrameState == "Reported" && Expected(r) ?
                Admission.Confirm : Admission.Wait;
        }

        private bool Enter(TransportSample r)
        {
            var permission = Request;
            var decision = idle ? Classify(r, permission, Stopwatch.GetTimestamp()) : Admission.Reject;
            if (decision == Admission.Reject) Reject("RefusedEntry", r.Sequence);
            if (decision != Admission.Confirm) return false;
            expires = permission.invokeUntil;
            return true;
        }

        private void Publish(string name, long sequence, long now, DateTime utc) =>
            Exchange.Event(name, sequence, now, utc);
    }

    // All filesystem work during sampling and dispatch is owned by this one worker.
    // Its queue retains only value snapshots. No manager, status or plugin reference.
    internal sealed class TrialExchange
    {
        private static readonly long Hz = Stopwatch.Frequency;
        private readonly BlockingCollection<Receipt> queue = new BlockingCollection<Receipt>(32);
        private readonly Thread worker;
        private volatile LiveTrial trial;
        private readonly IdleOffer idle;
        // Latched before the worker starts. No command file can select a mode.
        private readonly bool idleOnly;
        private readonly Guid id;
        private readonly long origin;
        private readonly string root, home;
        private string request, claimed, priorRequest;
        private Permission prior;
        private int advance;
        private long firstClearance;
        private string run, output, digest;
        private long simulatorCheck;
        private long previous, issuedOffer, armedAt, lastCheck, intent, count, samples;
        private int clearance, stopped;
        private volatile bool failed, aborted;
        internal Observation.Event? Retirement =>
            failed ? Observation.Event.ExchangeFault :
            aborted ? Observation.Event.ExchangeAborted : (Observation.Event?)null;
        // 'trial' follows the sampler. 'active' follows the worker's FIFO.
        // They may deliberately differ until the worker consumes NextSlot.
        private LiveTrial active;
        private Permission bound => active.Request;
        internal Permission Armed => trial.Request;
        private string stage;
        private Permission claiming;
        private Exception evidenceFailure;

        internal TrialExchange(string pending, long origin)
        {
            this.origin = origin;
            id = Guid.ParseExact(Path.GetFileNameWithoutExtension(pending), "N");
            root = Directory.GetParent(Path.GetDirectoryName(pending)).FullName;
            home = Path.Combine(root, "instances", id.ToString("N"));
            using (var host = Process.GetCurrentProcess())
                idle = new IdleOffer { instance = id.ToString("N"), offer = Guid.NewGuid().ToString("N"),
                    version = Observation.Version, frequency = Hz, hostId = host.Id,
                    hostStart = host.StartTime.ToUniversalTime().Ticks };
            string assessment = Environment.GetEnvironmentVariable("LALA_IDLE_CAMPAIGN");
            if (assessment != null)
            {
                Guid campaign = Guid.ParseExact(assessment, "D");
                if (campaign == Guid.Empty || campaign.ToString() != assessment) throw new InvalidDataException();
                idleOnly = true;
                idle.idleCampaign = assessment;
            }
            request = Path.Combine(home, "inbox", idle.offer + ".request.json");
            claimed = Path.ChangeExtension(Path.ChangeExtension(request, null), ".claimed.json");
            active = trial = new LiveTrial(pending, origin, false) { Exchange = this };
            worker = new Thread(Run) { IsBackground = true, Name = "Lala trial exchange" };
            worker.Start();
        }

        internal static void Local(string path)
        {
            if (new DriveInfo(Path.GetPathRoot(path)).DriveType != DriveType.Fixed)
                throw new IOException("Nonlocal");
            for (var item = new DirectoryInfo(path); item != null; item = item.Parent)
                if (item.Exists && (item.Attributes & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("Redirected");
        }

        private static byte[] Encode<T>(T value)
        {
            using (var stream = new MemoryStream())
            {
                new DataContractJsonSerializer(typeof(T)).WriteObject(stream, value);
                if (stream.Length > 8192) throw new InvalidDataException();
                return stream.ToArray();
            }
        }

        private static byte[] Read(string path)
        {
            Local(Path.GetDirectoryName(path));
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) throw new IOException();
            using (var file = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
            {
                if (file.Length < 1 || file.Length > 8192) throw new InvalidDataException();
                return new BinaryReader(file).ReadBytes((int)file.Length);
            }
        }

        private static T Decode<T>(byte[] bytes)
        {
            using (var stream = new MemoryStream(bytes))
            {
                var value = (T)new DataContractJsonSerializer(typeof(T)).ReadObject(stream);
                if (!Equal(bytes, Encode(value))) throw new InvalidDataException();
                return value;
            }
        }

        private static bool Equal(byte[] a, byte[] b) => Convert.ToBase64String(a) == Convert.ToBase64String(b);

        private static void Write<T>(string path, T value)
        {
            var bytes = Encode(value);
            Local(Path.GetDirectoryName(path));
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            using (var file = File.Open(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                file.Write(bytes, 0, bytes.Length);
                file.Flush(true);
            }
            File.Move(temp, path);
        }

        private void Enqueue(Receipt item)
        {
            if (Volatile.Read(ref stopped) != 0) return;
            try { if (!queue.TryAdd(item)) Fail(); }
            catch (InvalidOperationException) { Fail(); }
        }

        internal void Event(string phase, long sequence, long tick, DateTime utc)
        {
            if (phase == "Armed") Interlocked.Exchange(ref armedAt, tick);
            Enqueue(new Receipt { phase = phase, sequence = sequence, tick = tick, utc = utc.Ticks,
                thread = Environment.CurrentManagedThreadId });
        }

        internal void Observe(TransportSample row, PluginManager plugin, WeakReference manager, WeakReference status)
        {
            if (Volatile.Read(ref stopped) != 0) return;
            var gap = row.Tick - previous;
            bool clean = LiveTrial.CleanLive(row);
            if (previous != 0 && (gap <= 0 || gap >= Hz || row.ManagerId != "Same") ||
                Stopwatch.GetTimestamp() - row.Tick > Hz / 4)
            {
                if (Armed != null) QueueSample(row);
                trial.Record("SampleGap", row.Sequence);
                Fail();
                return;
            }
            previous = row.Tick;
            if (idleOnly)
            {
                if (!clean || (row.DataCore != null && row.DataCore != "Live")) Fail();
                else QueueSample(row);
                return;
            }
            // Only a sealed-result handoff can request this boundary. Switch on
            // the sampling thread, then let the worker retire the old binding
            // in FIFO order before advertising a new, still disarmed nonce.
            if (Interlocked.CompareExchange(ref advance, 2, 1) == 1)
            {
                if (!clean || clearance < 2 || !trial.Returned) { Fail(); return; }
                var retiring = trial;
                retiring.Stop();
                trial = new LiveTrial(retiring);
                clearance = 0;
                Enqueue(new Receipt { phase = "NextSlot", binding = retiring.Request, tick = row.Tick });
            }
            if (!clean) trial.Depart(row.Tick);
            QueueSample(row);
            if (!trial.Consumed)
            {
                trial.Observe(row, plugin, manager, status);
                if (!clean && (Armed == null || Armed.ordinal != (advance == 2 ? 2 : 1))) Fail();
                return;
            }
            if (!trial.Returned || !clean)
            { trial.Record("UnconfirmedLive", row.Sequence); Fail(); return; }
            if (++clearance == 2) trial.Record("SdkCleared", row.Sequence);
        }

        private void QueueSample(TransportSample row) =>
            Enqueue(new Receipt { phase = "Observation", tick = row.Tick, sequence = row.Sequence,
                utc = row.Utc.Ticks, thread = row.Thread, csv = row.Csv(id, origin) });

        internal bool Valid(LiveTrial source, long first)
        {
            long now = Stopwatch.GetTimestamp(), seen = Interlocked.Read(ref intent);
            var permission = source.Request;
            return !idleOnly && ReferenceEquals(source, trial) && permission != null && !failed && Volatile.Read(ref stopped) == 0 && seen > 0 && seen <= first &&
                now < permission.invokeUntil && now - Interlocked.Read(ref lastCheck) < Hz / 4;
        }

        internal void Stop()
        {
            trial.Stop();
            if (Interlocked.Exchange(ref stopped, 1) == 0) queue.CompleteAdding();
        }

        private void Fail() { failed = true; Stop(); }

        internal void Export()
        {
            Stop();
            if (!worker.Join(1500)) throw new TimeoutException();
            trial.Export();
            if (evidenceFailure != null) throw new IOException("Exchange diagnostic publication failed", evidenceFailure);
        }

        private void Publish(Receipt item)
        {
            item.binding = bound;
            item.digest = digest;
            if (item.csv != null)
            {
                if (++samples > 96) throw new InvalidDataException();
                item.number = samples;
                item.outcome = "Observed";
                Write(Path.Combine(output, "sample-" + samples.ToString("D3") + ".json"), item);
                return;
            }
            if (++count > 12) throw new InvalidDataException();
            item.number = count;
            switch (item.phase)
            {
                case "Received": case "Armed": case "RecordingConfirmed": case "Advancing":
                case "Queued": case "Admitted": case "Invoking": case "Returned": case "SdkCleared":
                    item.outcome = "Observed";
                    break;
                default:
                    item.reason = item.phase;
                    item.outcome = item.phase = item.phase == "SetterFault" ? "Faulted" : "Rejected";
                    Fail();
                    break;
            }
            if (item.phase == "SdkCleared" && prior == null) firstClearance = item.tick;
            Write(Path.Combine(output, "event-" + count.ToString("D3") + ".json"), item);
        }

        private static bool Uuid(string s) => Guid.TryParseExact(s, "D", out var g) && g != Guid.Empty && g.ToString("D") == s;
        private void NextSlot(Receipt item)
        {
            var next = trial;
            if (prior != null || bound?.profile != "pair" || !ReferenceEquals(item.binding, bound) ||
                Volatile.Read(ref advance) != 2 || active.Ordinal != 1 || next.Ordinal != 2 ||
                next.Request != null || next.Departure != 0 || !active.Consumed || !active.Returned ||
                active.Departure == 0 || count != 9 || firstClearance == 0 ||
                item.tick <= firstClearance || item.tick - firstClearance >= 35 * Hz)
                throw new InvalidDataException("Invalid recording retirement");

            // Validate A one last time, including its original gate, pulse and
            // abort marker. No permission can cross the retirement boundary.
            Check();
            if (Volatile.Read(ref stopped) != 0) return;
            long now = Stopwatch.GetTimestamp();
            if (item.tick > now || now - firstClearance >= 35 * Hz)
                throw new InvalidDataException("Retirement outside intermediate Live");
            prior = bound;
            priorRequest = request;
            active = next;
            idle.offer = Guid.NewGuid().ToString("N");
            idle.tick = idle.sequence = issuedOffer = samples = count = 0;
            Interlocked.Exchange(ref intent, 0);
            Interlocked.Exchange(ref armedAt, 0);
            request = Path.Combine(home, "inbox", idle.offer + ".request.json");
            claimed = Path.ChangeExtension(Path.ChangeExtension(request, null), ".claimed.json");
        }

        private bool MatchesSlot(Permission p, Recording r)
        {
            if (prior == null)
                return (p.profile == "single" || p.profile == "pair") && p.ordinal == 1 && p.gate == "A" &&
                    r.file == "20260616_133857.telemetry" && r.car == "McLaren 720S GT3 EVO" &&
                    r.track == "spielberg gp" && r.description == "Pit Entries" &&
                    r.records == 9460 && r.durationSeconds == 158.2704278m;
            return p.profile == "pair" && p.ordinal == 2 && p.gate == "B" &&
                p.campaignId == prior.campaignId && p.requestId != prior.requestId &&
                p.offer != prior.offer && p.family != prior.family && p.gateTick > firstClearance &&
                p.gateTick < firstClearance + 35 * Hz &&
                r.file == "20261005_104221.telemetry" && r.car == "Caterham 420R" &&
                r.track == "zandvoort 2023 gp" && r.description == null &&
                r.records == 83938 && r.durationSeconds == 1409.0488363m;
        }

        private void Claim()
        {
            if (idleOnly) throw new InvalidOperationException("Idle cannot claim");
            File.Move(request, claimed);
            var bytes = Read(claimed);
            var p = claiming = Decode<Permission>(bytes);
            var r = p.expected;
            long now = Stopwatch.GetTimestamp(), utc = DateTime.UtcNow.Ticks;
            if (p.schema != 1 || !Uuid(p.campaignId) || !Uuid(p.requestId) || p.requestId == p.campaignId ||
                !MatchesSlot(p, r) || p.instance != idle.instance || p.offer != idle.offer ||
                p.hostId != idle.hostId || p.hostStart != idle.hostStart || p.frequency != Hz ||
                p.reader != "IRacing" || p.operation != "returnLiveOnce" || p.target != 10 ||
                !Regex.IsMatch(p.family, @"\A[0-9A-F]{64}\z") ||
                p.gateTick < issuedOffer || p.issued < p.gateTick || p.issued > now ||
                p.utc <= 0 || p.utc > utc || Math.Abs((utc-p.utc)/1e7 - (now-p.issued)/(double)Hz) > 1 ||
                now - p.issued >= 2 * Hz || now >= idle.expires || now - idle.tick >= Hz ||
                p.entryUntil != p.gateTick + 15 * Hz || now >= p.entryUntil ||
                p.invokeUntil != Math.Min(p.issued + 30 * Hz, p.gateTick + 40 * Hz) ||
                active.Departure != 0) throw new InvalidDataException("Invalid recording request");
            using (var sha = SHA256.Create()) digest = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
            run = Path.Combine(root, "runs", p.campaignId);
            output = Path.Combine(home, "out", p.requestId);
            Local(output);
            Directory.CreateDirectory(output);
            active.Bind(p);
            claiming = null;
            Check();
            if (aborted) return;
            active.Record("Received", idle.sequence);
            active.Record("Armed", idle.sequence);
        }

        private void Check()
        {
            var p = bound;
            var now = Stopwatch.GetTimestamp();
            if (File.Exists(Path.Combine(run, "abort")))
            {
                // Revoke immediately, drain already queued evidence, then report
                // cancellation independently of either CSV operation.
                aborted = true;
                Stop();
                return;
            }
            if (File.Exists(request)) throw new InvalidDataException("Consumed permission reappeared");
            if (now >= simulatorCheck && LiveTrial.SimulatorPresent()) throw new InvalidDataException("Simulator present");
            active.CheckDeadlines(now);
            if (now >= simulatorCheck) simulatorCheck = now + Hz / 2;
            long pulse = long.Parse(Encoding.ASCII.GetString(Read(Path.Combine(run, "pulse"))), CultureInfo.InvariantCulture);
            var slot = Path.Combine(run, (prior == null ? "01-" : "02-") + p.requestId);
            var path = Path.Combine(slot, "start-intent.json");
            if (File.Exists(path))
            {
                var value = Decode<StartIntent>(Read(path));
                long armed = Interlocked.Read(ref armedAt);
                if (armed == 0 || value.tick < armed || value.tick >= p.entryUntil ||
                    value.tick > Stopwatch.GetTimestamp() || (intent != 0 && intent != value.tick) ||
                    value.digest != digest || !Equal(Encode(value.binding), Encode(p))) throw new InvalidDataException();
                Interlocked.Exchange(ref intent, value.tick);
            }
            else if (intent != 0) throw new InvalidDataException();
            now = Stopwatch.GetTimestamp();
            if (pulse < p.gateTick || pulse > now || now - pulse >= 5 * Hz)
                throw new InvalidDataException("Invalid controller pulse");
            if (Math.Abs((DateTime.UtcNow.Ticks-p.utc)/1e7 - (now-p.issued)/(double)Hz) > 1)
                throw new InvalidDataException();
            Interlocked.Exchange(ref lastCheck, now);
            string handoff = Path.Combine(slot, "advance.json");
            if (Volatile.Read(ref advance) == 0 && File.Exists(handoff))
            {
                var value = Decode<StartIntent>(Read(handoff));
                if (p.profile != "pair" || count != 9 || firstClearance == 0 || !active.Returned ||
                    value.tick < firstClearance || value.tick > Stopwatch.GetTimestamp() ||
                    value.digest != digest || !Equal(Encode(value.binding), Encode(p)) ||
                    !File.Exists(Path.Combine(slot, "result.json"))) throw new InvalidDataException();
                Volatile.Write(ref advance, 1);
            }
        }

        [DataContract]
        private sealed class WorkerFault
        {
            [DataMember] public string classification, stage, type, message, stack, instance, campaign;
            [DataMember] public string requestId, activeRequest, retiringRequest, priorRequest, samplerRequest, offer;
            [DataMember] public long ordinal, activeOrdinal, samplerOrdinal, departure, samplerDeparture;
            [DataMember] public long tick, utc, frequency, entryUntil, invokeUntil, firstClearance, offerExpiry;
            [DataMember] public string queuedRequest;
            [DataMember] public long queuedOrdinal, queuedTick;
            [DataMember] public int advance, queued, hresult;
            [DataMember] public bool completed, returned;
        }

        private static string Clip(string value, int max) =>
            value == null || value.Length <= max ? value : value.Substring(0, max);

        // Called only by the existing exchange worker after revocation. Two
        // create-only records at most. Keep the first error even if rejection
        // publication also fails. An unavailable diagnostic is an export fault.
        private void SaveFault(Exception error, string classification, string suffix, Receipt item = null)
        {
            try
            {
                var sampler = trial;
                var p = claiming ?? bound ?? prior;
                int boundary = Volatile.Read(ref advance);
                var detail = new WorkerFault {
                    tick = Stopwatch.GetTimestamp(), utc = DateTime.UtcNow.Ticks, frequency = Hz,
                    classification = classification, stage = Clip(stage, 40),
                    type = Clip(error.GetType().FullName, 96), hresult = error.HResult,
                    message = Clip(error.Message, 240), stack = Clip(error.StackTrace, 480),
                    instance = id.ToString("N"), offer = idle.offer, campaign = Clip(idle.idleCampaign ?? p?.campaignId, 36),
                    ordinal = p?.ordinal ?? 0, requestId = Clip(p?.requestId, 36),
                    activeOrdinal = active.Ordinal, activeRequest = bound?.requestId,
                    retiringRequest = boundary != 0 && prior == null ? bound?.requestId : null,
                    priorRequest = prior?.requestId, departure = active.Departure, returned = active.Returned,
                    samplerOrdinal = sampler.Ordinal, samplerRequest = sampler.Request?.requestId,
                    samplerDeparture = sampler.Departure, entryUntil = p?.entryUntil ?? 0,
                    invokeUntil = p?.invokeUntil ?? 0, firstClearance = firstClearance, offerExpiry = idle.expires,
                    queuedRequest = Clip(item?.binding?.requestId, 36), queuedOrdinal = item?.binding?.ordinal ?? 0,
                    queuedTick = item?.tick ?? 0, advance = boundary, queued = queue.Count, completed = queue.IsAddingCompleted
                };
                Write(Path.Combine(root, "Evidence", detail.instance + suffix), detail);
            }
            catch (Exception ex) { if (evidenceFailure == null) evidenceFailure = ex; }
        }

        private void Run()
        {
            Receipt item = null;
            try
            {
                stage = "initialise";
                Local(home);
                Directory.CreateDirectory(Path.GetDirectoryName(request));
                while (!queue.IsCompleted)
                {
                    stage = "queue";
                    if (queue.TryTake(out item, 50))
                    {
                        stage = item.phase;
                        if (item.phase == "NextSlot") NextSlot(item);
                        else if (bound != null) Publish(item);
                        else if (item.csv != null && active.Departure == 0)
                        {
                            idle.tick = item.tick;
                            idle.utc = item.utc;
                            idle.sequence = item.sequence;
                            if (item.sequence >= 2)
                            {
                                if (LiveTrial.SimulatorPresent()) throw new InvalidOperationException();
                                if (issuedOffer == 0)
                                {
                                    issuedOffer = Stopwatch.GetTimestamp();
                                    idle.expires = prior == null ? issuedOffer + 120 * Hz : firstClearance + 35 * Hz;
                                }
                                Local(home);
                                IdlePublisher.Publish(Path.Combine(home, "idle.json"), Encode(idle));
                            }
                        }
                    }
                    item = null;
                    if (idleOnly)
                    {
                        stage = "idle-inbox";
                        if (Directory.GetFileSystemEntries(Path.GetDirectoryName(request)).Length != 0)
                            throw new InvalidDataException("Unexpected idle command");
                    }
                    if (Volatile.Read(ref stopped) != 0) continue;
                    stage = "handoff";
                    if (prior != null && (File.Exists(priorRequest) || File.Exists(Path.Combine(run, "abort"))))
                    {
                        if (File.Exists(priorRequest)) throw new InvalidDataException("Consumed permission reappeared");
                        aborted = true;
                        Stop();
                        continue;
                    }
                    if (bound != null) { stage = "check"; Check(); }
                    else if (issuedOffer != 0)
                    {
                        stage = "idle";
                        long now = Stopwatch.GetTimestamp();
                        if (now >= idle.expires || now - idle.tick >= Hz) throw new TimeoutException();
                        if (!idleOnly && File.Exists(request)) { stage = "claim"; Claim(); }
                    }
                    else if (prior == null && Stopwatch.GetTimestamp() - origin >= 120 * Hz) throw new TimeoutException();
                }
            }
            catch (Exception ex)
            {
                Fail();
                SaveFault(ex, "ExchangeFault", ".exchange.json", item);
            }
            if (failed || aborted)
            {
                stage = "rejection";
                try { Write(Path.Combine(home, idle.offer + ".rejected.json"), idle); }
                catch (Exception ex)
                {
                    string original = failed ? "ExchangeFault" : "ExchangeAborted";
                    failed = true;
                    SaveFault(ex, original, ".rejection.json");
                }
            }
        }
    }
}
