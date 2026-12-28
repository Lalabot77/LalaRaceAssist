using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace LaunchPlugin
{
    internal enum EngineerFuelResult { Unknown, Interrupted, Completed }

    internal sealed class EngineerStint
    {
        internal EngineerStint Copy()
        {
            var copy = (EngineerStint)MemberwiseClone();
            copy.Pace = new List<double>(Pace);
            return copy;
        }
        public int? User;
        public string Driver;
        public string Note { get; set; }
        public bool Mixed, RefuelObserved;
        public double? LaneSeconds;
        // Old history has no receipt. RefuelObserved belongs to manual fuel eligibility only.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public EngineerFuelResult FuelResult;
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public double? ActualFuelAdded;
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public int? FuelDriver;
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool DriverChanged;
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public EngineerServiceDecision Decision;
        internal string ServiceDetail =>
            (FuelResult == EngineerFuelResult.Interrupted ? "Fuel interrupted" :
             !ActualFuelAdded.HasValue ? "Fuel unknown" : ActualFuelAdded == 0 ? "No fuel rise" :
             ActualFuelAdded < 0.001 ? "Rise <0.001 L" : "+" + ActualFuelAdded.Value.ToString("0.###") + " L net") +
            " / Tyres unknown / " + (DriverChanged ? "Driver change observed" : "Change unconfirmed");
        public double Start;
        public double? End;
        public int? FirstLap, LastLap, InitialPoints, Points;
        public bool Partial, CounterGap;
        // Keep endpoints for real pit edges, but never time across an unobserved interval.
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool TimingGap;
        internal int? ObservedLaps => TimingGap ? null : LastLap - FirstLap;
        internal double? Elapsed(double? until) => TimingGap ? null : until - Start;
        [JsonRequired] public List<double> Pace = new List<double>();
        [JsonIgnore] public double? Average => Pace.Count >= 3 ? Pace.Average() : (double?)null;
        [JsonIgnore] public double? Best => Pace.Count > 0 ? Pace.Min() : (double?)null;
        [JsonIgnore] public double? LastThree => Pace.Count >= 3 ? Pace.Skip(Pace.Count - 3).Average() : (double?)null;
    }

    internal sealed class EngineerDriverChange
    {
        public int? User;
        public string Name;
        public double At;
    }

    internal sealed class EngineerEvent
    {
        [JsonRequired] public int Schema = 1;
        [JsonRequired] public EngineerOperations Operations = new EngineerOperations();
        public string Key;
        [JsonRequired] public double Through;
        [JsonRequired] public List<EngineerStint> Actual = new List<EngineerStint>();
        [JsonRequired] public List<EngineerDriverChange> Drivers = new List<EngineerDriverChange>();
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EngineerCheckpoint Recovery;
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? PitReservePercent;
        [JsonIgnore] internal bool ProtectedReserve;
        [JsonIgnore] internal long? ReserveEpoch;
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RecoveryChecksum;

        internal string Checksum()
        {
            if (Recovery == null) return null;
            using (var sha = SHA256.Create())
                return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(Recovery))));
        }

        internal string Encode()
        {
            RecoveryChecksum = Checksum();
            return JsonConvert.SerializeObject(this);
        }

        public EngineerStint Current;
        public int? Total;
        public string Limit;
        public int Trips;
        public bool FromStart;
        internal EngineerEvent Snapshot()
        {
            var copy = (EngineerEvent)MemberwiseClone();
            copy.Operations = Operations.Copy();
            copy.Drivers = new List<EngineerDriverChange>(Drivers);
            copy.Actual = Actual.Select(s => s.Copy()).ToList();
            copy.Current = Current?.Copy();
            return copy;
        }
    }

    internal sealed class EngineerStore
    {
        private readonly string _path;
        internal EngineerStore(string folder, string key)
        {
            using (var sha = SHA256.Create())
                _path = Path.Combine(folder, BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(key))).Replace("-", "") + ".json");
        }

        internal EngineerEvent Read(string key)
        {
            if (!File.Exists(_path))
            {
                if (File.Exists(_path + ".bak") || File.Exists(_path + ".tmp")) throw new InvalidDataException();
                return new EngineerEvent { Key = key };
            }
            var bytes = File.ReadAllBytes(_path);
            EngineerEvent doc;
            using (var reader = new StreamReader(new MemoryStream(bytes)))
                doc = JsonConvert.DeserializeObject<EngineerEvent>(reader.ReadToEnd());
            if (doc == null || doc.Schema != 1 || doc.Key != key || doc.Operations == null || doc.Actual == null || doc.Drivers == null ||
                !(doc.Through >= 0 && doc.Through < double.PositiveInfinity) || !doc.Operations.Valid() || doc.Trips < 0 ||
                doc.Operations.Quantity.HasValue != doc.Operations.ReportedAt.HasValue || doc.Operations.ReportedAt > doc.Through ||
                (doc.Operations.Quantity.HasValue && !doc.Operations.Burn.HasValue) ||
                doc.Total < 0 || doc.Trips > doc.Actual.Count ||
                doc.Drivers.Any(d => d == null || !(d.At >= 0 && d.At <= doc.Through && d.User > 0)) ||
                doc.Drivers.Zip(doc.Drivers.Skip(1), (a,b) => a.At > b.At).Any(x => x) ||
                doc.Actual.Any(s => s == null || (!s.Partial && !s.End.HasValue) || s.End > doc.Through || s.Start > doc.Through) ||
                doc.Actual.Zip(doc.Actual.Skip(1), (a,b) => a.Start > b.Start || a.End > b.Start).Any(x => x) ||
                (doc.Current != null && (doc.Current.End.HasValue || doc.Current.Start > doc.Through ||
                    doc.Actual.Any(a => a.Start > doc.Current.Start || a.End > doc.Current.Start))) ||
                doc.Actual.Any(s => s == null || !ValidStint(s)) || (doc.Current != null && !ValidStint(doc.Current)))
                throw new InvalidDataException();
            if (doc.PitReservePercent.HasValue && (doc.PitReservePercent < 0 || doc.PitReservePercent > 30 ||
                doc.PitReservePercent % 5 != 0)) throw new InvalidDataException("Invalid event reserve.");
            doc.ProtectedReserve = doc.PitReservePercent.HasValue;
            if (doc.Checksum() != doc.RecoveryChecksum) throw new InvalidDataException("Recovery data changed.");
            doc.Recovery?.Validate(doc);
            _committed = doc.Recovery;
            using (var sha = SHA256.Create()) _identity = Convert.ToBase64String(sha.ComputeHash(bytes));
            return doc;
        }

        private static bool ValidStint(EngineerStint s) =>
            (s.Decision == null || (s.LaneSeconds.HasValue && s.Decision.Valid())) &&
            (!s.DriverChanged || s.End.HasValue) &&
            (s.FuelResult == EngineerFuelResult.Unknown ? !s.FuelDriver.HasValue && !s.ActualFuelAdded.HasValue :
                s.End.HasValue && s.FuelDriver > 0 && (s.FuelResult == EngineerFuelResult.Interrupted ?
                    !s.ActualFuelAdded.HasValue : s.FuelResult == EngineerFuelResult.Completed &&
                    (!s.ActualFuelAdded.HasValue || s.ActualFuelAdded >= 0 && s.ActualFuelAdded < double.PositiveInfinity))) &&
            (!s.TimingGap || (s.Partial && s.CounterGap && !s.Points.HasValue)) &&
            (s.Note == null || s.Note.Length <= 500) && (!s.LaneSeconds.HasValue ||
                (s.End.HasValue && s.LaneSeconds >= 0 && s.LaneSeconds < double.PositiveInfinity)) &&
            s.Start >= 0 && s.Start < double.PositiveInfinity && (!s.End.HasValue || s.End >= s.Start) &&
            !(s.Points < 0 || s.InitialPoints < 0 || s.FirstLap < 0 || s.LastLap < 0) && s.Pace != null && s.Pace.All(x => x > 20 && x < 900);

        private string _identity;
        private string Identity()
        {
            using (var sha = SHA256.Create())
            using (var file = File.OpenRead(_path)) return Convert.ToBase64String(sha.ComputeHash(file));
        }

        internal void Save(string snapshot)
        {
            Prepare(snapshot, false);
            Commit();
        }

        private string _pendingIdentity;
        internal void Prepare(string snapshot, bool checkRevision)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            string tmp = _path + ".tmp";
            byte[] json = Encoding.UTF8.GetBytes(snapshot);
            using (var file = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                file.Write(json, 0, json.Length);
                file.Flush(true);
            }
            if (checkRevision && (_identity == null || Identity() != _identity))
                throw new InvalidDataException("Event changed on disk.");
            using (var sha = SHA256.Create()) _pendingIdentity = Convert.ToBase64String(sha.ComputeHash(json));
        }

        // Accessed only on the existing ordered writer. An ordinary observation save
        // must never publish a new identity after the replacement write failed.
        private EngineerCheckpoint _committed;
        internal void Commit(EngineerCheckpoint next = null, EngineerCheckpoint retired = null)
        {
            if (retired != null)
                EngineerPlan.Require(_committed?.Superseded == true && _committed.PlanId == retired.PlanId &&
                    _committed.Revision == retired.Revision && next.PlanId != retired.PlanId &&
                    next.Revision > retired.Revision, "Prior checkpoint retirement was not committed.");
            else if (_committed != null && next != null)
                EngineerPlan.Require(next.PlanId == _committed.PlanId && (!_committed.Superseded || next.Superseded),
                    "Checkpoint identity changed outside replacement.");
            string tmp = _path + ".tmp";
            if (File.Exists(_path)) File.Replace(tmp, _path, _path + ".bak");
            else File.Move(tmp, _path);
            _identity = _pendingIdentity;
            _committed = next;
        }
    }

    internal sealed partial class EngineerSession
    {
        internal readonly object Sync = new object();
        internal EngineerEvent Record { get; private set; }
        private string _storage = "Offline";
        internal string Storage { get => _failed ? "Unsaved" : _storage; private set => _storage = value; }
        private EngineerStore _store;
        private int _generation;
        private int? _lap, _driver;
        private double? _skewSince;
        private bool? _lane;
        private int? _eligibleCrossing;
        private bool _excludeLap, _gap, _greenSeen, _awaitingFirstLine, _observedEntry;
        private EngineerFrame _lastObservation, _entryFrame, _fuelOwner;
        private EngineerStint _visit;

        // A capability for this particular entry, never reconstructed from disk or a pit count.
        private bool SameDriver(EngineerFrame f) => f.Fresh && f.SessionState == 4 &&
            f.Driving == true && f.Local > 0 && f.Local == f.Active && f.Player >= 0 &&
            f.Player == _fuelOwner.Player && f.Active == _fuelOwner.Active &&
            f.Generation == _fuelOwner.Generation && f.Event == _fuelOwner.Event && f.Entry == _fuelOwner.Entry;

        private void EndObservation(EngineerFuelResult result, double? litres = null)
        {
            if (_visit == null) return;
            if (result != EngineerFuelResult.Unknown)
            {
                _visit.FuelDriver = _fuelOwner.Active;
                _visit.FuelResult = result;
                _visit.ActualFuelAdded = litres;
                Save();
            }
            _visit = null;
            _fuelOwner = null;
        }

        // Called synchronously after PitFuelMeasurement, using the very same frame as Update.
        internal void ObserveService(EngineerFrame frame, bool started, EngineerFuelResult result, double? litres,
            bool clearOfStall = true)
        {
            lock (Sync)
            {
                if (!Available || !ReferenceEquals(frame, _lastObservation) || frame == null) return;
                if (started && _entryFrame == frame && _observedEntry && _visit == null)
                {
                    _entryFrame = null;
                    _fuelOwner = frame;
                    if (SameDriver(frame)) _visit = Record.Actual.Last();
                    else _fuelOwner = null;
                }
                if (_visit == null) return;
                var observed = _visit;
                // CORE 022 can close on lane loss. A conflicting stall signal vetoes the
                // planning assumption only. Preserve the measurement exactly as received.
                if (result == EngineerFuelResult.Completed && !clearOfStall)
                {
                    _uncertainVisit = true;
                    if (_exitFrame == frame && observed.Decision?.Choice == "Pending")
                    {
                        observed.Decision = null;
                        FinishService(frame, observed);
                    }
                }
                if (!SameDriver(frame) || result == EngineerFuelResult.Interrupted)
                    EndObservation(EngineerFuelResult.Interrupted);
                else if (result == EngineerFuelResult.Completed)
                    EndObservation(result, litres >= 0 && litres < double.PositiveInfinity ? litres : null);
                else if (_lane != true)
                    EndObservation(EngineerFuelResult.Unknown); // No boxed completion on this exit.
                if (_exitFrame == frame && observed.Decision != null && result != EngineerFuelResult.Unknown)
                {
                    ResolveService(observed);
                    Reproject();
                    Save();
                }
            }
        }
        internal double? Progress { get; private set; }
        internal double? Clock { get; private set; }
        internal bool Available { get; private set; }

        internal bool FollowExpired => FollowKey != null && (!Available || _lastObservation?.Fresh != true);

        internal void Suspend()
        {
            lock (Sync)
            {
                ResetPitPresentation();
                EndObservation(EngineerFuelResult.Interrupted);
                InterruptRecovery();
                InterruptComparisons();
                CloseTablet();
                Available = false;
                // A short interruption can leave the old frame fresh in this generation.
                _published = null;
                _entryFrame = _lastObservation = null;
                _guidancePending = _visitPending = false;
                _greenSeen = _awaitingFirstLine = false;
                _gap = true;
                Progress = Clock = null;
                // A disconnect need not deliver another Update to retire the live schedule.
                Detach();
            }
        }

        private System.Threading.Tasks.Task _tail = System.Threading.Tasks.Task.CompletedTask;
        private System.Threading.Tasks.Task<EngineerEvent> _loading;
        private volatile bool _failed;
        internal Action BeforeWrite { get; set; } // Deterministic storage barrier for isolated regression tests.

        private void Open(EngineerFrame f, string folder)
        {
            Suspend();
            _returning = false;
            RecoveryMessage = null;
            _failed = false;
            _generation = f.Generation;
            _dismissPit = _showSetup = false;
            string key = f.Event + "/" + f.Entry;
            _references = new EngineerReferences();
            _fieldSize = null;
            _startingAverage = null;
            _startClosed = false;
            _series.Clear();
            ClassField.Clear();
            _reservePercent = null;
            Record = new EngineerEvent { Key = key };
            _store = null;
            _loading = null;
            Storage = "Replay";
            if (f.Replay == false && !string.IsNullOrWhiteSpace(folder))
            {
                var store = new EngineerStore(folder, key);
                _store = store;
                Storage = "Loading";
                // Reads queue behind earlier writes, even on a rapid return to the same entry.
                _loading = _tail.ContinueWith(_ => store.Read(key), System.Threading.Tasks.TaskScheduler.Default);
                _tail = _loading;
            }
            _lane = null;
            _lap = null;
            _driver = null;
            _skewSince = null;
            _eligibleCrossing = null;
            _excludeLap = _gap = true;
            Progress = null;
        }

        private bool Loaded(EngineerFrame f, double? progress)
        {
            if (_loading == null) return true;
            if (!_loading.IsCompleted) return false;
            try
            {
                var saved = _loading.GetAwaiter().GetResult();
                if (saved.Through > f.Time) throw new InvalidDataException();
                if (saved.Recovery != null && (!AuthorityFor(f).HasValue || !(progress >= saved.Recovery.Progress)))
                {
                    Storage = "Recovery held";
                    return false;
                }
                if (saved.ProtectedReserve && (AdmitReserve == null || !AuthorityFor(f).HasValue || !progress.HasValue))
                {
                    Storage = "Reserve held";
                    return false;
                }
                if (saved.ProtectedReserve) saved.ReserveEpoch = AuthorityFor(f);
                _reservePercent = saved.PitReservePercent;
                Record = saved;
                _returning = saved.Recovery != null && !saved.Recovery.Superseded;
                _driver = Record.Drivers.LastOrDefault()?.User;
                Storage = "Local";
            }
            catch (Exception)
            {
                _store = null;
                Storage = "Recovery required";
            }
            _loading = null;
            return true;
        }

        internal void Flush()
        {
            System.Threading.Tasks.Task pending;
            lock (Sync)
            {
                // Plugin End may be the final callback, without an explicit Suspend.
                if (!_committing && !_returning && Record?.Recovery != null && Clock > Record.Recovery.Through)
                    Save();
                pending = _tail;
            }
            try { pending.GetAwaiter().GetResult(); }
            catch (Exception) { /* A failed read is handled by Loaded on the next update. */ }
        }

        // Synthetic only. Admission returns the bound write or null, never a passive
        // eligibility result. CORE 026B supplies no production admission API.
        internal Func<long, Action, Action> AdmitReserve { private get; set; }

        private bool ProtectReserve()
        {
            var epoch = QualifiedEpoch();
            if (AdmitReserve == null || !epoch.HasValue) return false;
            Record.ReserveEpoch = epoch;
            Record.ProtectedReserve = true; // keep protecting ordinary saves after a reset to inherited
            Record.PitReservePercent = _reservePercent;
            return true;
        }

        private void CommitSnapshot(EngineerStore store, EngineerEvent snapshot, long? epoch, Action commit)
        {
            if (!snapshot.ProtectedReserve) { commit(); return; }
            Action admitted;
            lock (Sync)
            {
                EngineerPlan.Require(_store == store && epoch.HasValue && snapshot.ReserveEpoch == epoch &&
                    QualifiedEpoch() == epoch && snapshot.PitReservePercent == _reservePercent &&
                    snapshot.Operations.Revision == Ops.Revision, "Event reserve write withdrawn.");
                admitted = AdmitReserve?.Invoke(epoch.Value, commit);
            }
            EngineerPlan.Require(admitted != null, "No admission for event reserve.");
            admitted();
        }

        private void Save(EngineerCheckpoint retired = null, long? epoch = null)
        {
            var store = _store;
            if (store == null || _loading != null) return;
            if (retired == null && Record.Recovery != null && !QualifiedEpoch().HasValue) return;
            if (Record.ProtectedReserve)
            {
                epoch = epoch ?? QualifiedEpoch();
                if (!epoch.HasValue || AdmitReserve == null) { _failed = true; return; }
            }
            StampObservation();
            _saveVersion++;
            var snapshot = Record.Snapshot();
            _tail = _tail.ContinueWith(_ =>
            {
                bool failed = false;
                try
                {
                    BeforeWrite?.Invoke();
                    if (snapshot.Recovery == null && !snapshot.ProtectedReserve) store.Save(snapshot.Encode());
                    else
                    {
                        snapshot.Recovery?.Validate(snapshot);
                        store.Prepare(snapshot.Encode(), true);
                        if (retired == null) CommitSnapshot(store, snapshot, epoch, () => store.Commit(snapshot.Recovery));
                        else lock (Sync)
                        {
                            EngineerPlan.Require(_store == store && epoch.HasValue && QualifiedEpoch() == epoch,
                                "Authority changed while replacing the checkpoint.");
                            CommitSnapshot(store, snapshot, epoch, () => store.Commit(snapshot.Recovery, retired));
                        }
                    }
                }
                catch (Exception) { failed = true; }
                lock (Sync)
                {
                    if (_store != store) return;
                    _failed = failed;
                    if (failed && retired != null && Record.Recovery?.PlanId == snapshot.Recovery.PlanId)
                    {
                        Record.Recovery = retired;
                        _loadedPlan = Guid.Empty;
                        Detach();
                    }
                }
            }, System.Threading.Tasks.TaskScheduler.Default);
        }

        private static object Indexed(Func<string, object> read, string field, int index)
        {
            var a = read(EngineerContext.T + field) as Array;
            return a != null && a.Rank == 1 && index < a.Length ? a.GetValue(index) : null;
        }

        internal void Update(EngineerFrame f, string folder, Func<string, object> read, bool lane, bool autoPit = false)
        {
            lock (Sync)
            {
                if (!f.Fresh || !f.Time.HasValue || !f.SessionState.HasValue || f.SessionState > 4)
                {
                    Suspend();
                    return;
                }
                int idx = f.Player.Value;
                int? completed = EngineerContext.Integer(Indexed(read, "CarIdxLapCompleted", idx));
                double? pct = EngineerContext.Numeric(Indexed(read, "CarIdxLapDistPct", idx));
                double? last = EngineerContext.Numeric(Indexed(read, "CarIdxLastLapTime", idx));
                int? surface = EngineerContext.Integer(Indexed(read, "CarIdxTrackSurface", idx));
                int? points = EngineerContext.Integer(read(EngineerContext.T + "PlayerCarTeamIncidentCount"));
                if (points < 0) points = null;
                int? lap = completed >= 0 ? completed : null;
                if (_generation != f.Generation || Record == null || Record.Key != f.Event + "/" + f.Entry)
                    Open(f, folder);
                double? next = lap.HasValue && pct >= 0 && pct < 1 ? lap + pct : null;
                if (!Loaded(f, next)) return;
                if (Record.Recovery != null && (!AuthorityFor(f).HasValue || f.Time < Record.Through ||
                    (_returning && !(next >= Record.Recovery.Progress))))
                {
                    Suspend();
                    return;
                }
                // A silent host can resume with an advancing clock and no stale callback.
                if (_lastObservation?.Fresh == false) Suspend();
                bool discontinuity = f.Time < Clock || f.Time - Clock > 2;
                // Observe disablement even between display samples, including the exit callback.
                if (!autoPit) _summary = null;
                if (discontinuity || lane) _pad = null;
                if (discontinuity || _gap || lane && _lane != true || f.SessionState < 4) ResetPitPresentation();
                if (discontinuity && Record.Recovery != null && RecoveryAuthority != null) Suspend();
                else if (discontinuity) InterruptComparisons();
                var e = Record;
                Clock = f.Time;
                e.Limit = Convert.ToString(read(EngineerContext.Y + "WeekendInfo.WeekendOptions.IncidentLimit"));
                // A deferred projection cannot consume an earlier callback's recovery sample.
                if (_guidancePending) _inputs = null;
                _entryFrame = null;
                TrackService(f);
                if (_visit != null && (!_observedEntry || !SameDriver(f)))
                    EndObservation(EngineerFuelResult.Interrupted);
                bool substitution = !_gap && _lastObservation?.Active > 0 && f.Active > 0 &&
                    _lastObservation.Active != f.Active && _lastObservation.Player == f.Player;
                if (_lastObservation?.Active != f.Active || _lastObservation?.Player != f.Player || lane)
                {
                    _sectors.Remove(idx);
                    _mixedWeather = true;
                }
                if (_lastObservation != null && (_lastObservation.Active != f.Active ||
                    _lastObservation.Local != f.Local || _lastObservation.Player != f.Player ||
                    _lastObservation.Spectating != f.Spectating || _lastObservation.Driving != f.Driving))
                {
                    _uplift = null;
                    _adjustVisit = false;
                    _summary = null;
                    _prediction = null;
                    if (_inBox || _boxTime.HasValue) { _boxTime = null; _inBox = false; _boxInterrupted = true; }
                    if (e.Recovery != null) _decision++;
                    _editGeneration++;
                    CloseTablet();
                    ClearPending();
                }
                _lastObservation = f;
                if (f.SessionState < 4)
                {
                    CloseTablet();
                    _gridSeen = f.SessionState == 3;
                    _greenSeen = true;
                    Available = false;
                    return;
                }
                Available = true;
                bool reset = _gap || (_lane != true && lane);
                if (_published != null)
                {
                    bool withdraw = !_published.Fresh || _published.Active != f.Active || _published.Player != f.Player;
                    // Role callbacks can precede the next fuel/display sample. Retain the team anchor.
                    if (withdraw || (_published.Driving != f.Driving &&
                        (_inputs != null || _display.ContainsKey("Overview.FuelDetail"))))
                    {
                        WithdrawGuidance(false);
                        if (!reset) Ops.Revision++;
                        if (withdraw) _published = null;
                    }
                }
                if (reset) BreakAnchor();
                if (lane && _lane != true && _published != null)
                {
                    foreach (string side in new[] { "Ahead.", "Behind." })
                    {
                        _display.Remove(side + "GainSec");
                        for (int i=1; i<=5; i++) _display.Remove(side + "Sample" + i);
                    }
                }
                if (!_gap && _lane.HasValue && _lane.Value != lane)
                    WithdrawGuidance(true);
                if (_published != null)
                {
                    if (_published.Rank != f.Rank) WithdrawClass(f);
                    if (_published.Driving != f.Driving || f.Spectating != _published.Spectating || f.Local != _published.Local)
                        _display.Remove("Observer");
                    if (_published.Driving == true && f.Driving != true)
                    {
                        _display.Remove("H2HRace.Ahead.Name");
                        _display.Remove("H2HRace.Behind.Name");
                        _display.Remove("H2HTrack.Ahead.Name");
                        _display.Remove("H2HTrack.Behind.Name");
                    }
                }
                bool dirty = _gap || points != e.Total;
                bool changed = f.Active > 0 && _driver != f.Active;
                if (!(f.Active > 0)) _excludeLap = true;
                if (changed)
                {
                    e.Drivers.Add(new EngineerDriverChange { At = Clock.Value, User = f.Active, Name = f.Driver });
                    _driver = f.Active;
                    dirty = _excludeLap = true;
                }

                double? before = Progress;
                // Ignore one-sided wrap updates until both halves agree.
                if (_gap) { _observedEntry = false; _lane = null; Progress = null; _skewSince = null; }
                if (next.HasValue && (!Progress.HasValue || (next >= Progress && next - Progress < 0.5)))
                {
                    Progress = next;
                    _skewSince = null;
                }
                else
                {
                    _pad = _uplift = null;
                    if (!_skewSince.HasValue) _skewSince = Clock;
                    if (!next.HasValue || Clock - _skewSince > 1)
                    {
                        if (Progress.HasValue && !lane)
                        {
                            BreakAnchor();
                            WithdrawGuidance(false);
                            dirty = true;
                        }
                        Progress = null;
                        _excludeLap = true;
                    }
                }

                // Team incidents are per entry. The local driver's counter can stay flat during relief.
                bool invalid = surface != 3 || !points.HasValue || (e.Total.HasValue && points != e.Total);
                if (invalid) _excludeLap = true;

                var stint = e.Current;
                if (stint != null && (f.Active != stint.User || !(f.Active > 0))) stint.Mixed = true;
                if (_gap && stint != null)
                {
                    stint.TimingGap = stint.Partial = stint.CounterGap = true;
                    stint.Points = null;
                    _excludeLap = true;
                }
                if (lane)
                {
                    _awaitingFirstLine = false;
                    if (stint != null)
                    {
                        if (!_gap && _lane == false)
                        {
                            stint.End = Clock;
                            // Never assign an incident change sampled on the pit boundary.
                            if (points != e.Total || !points.HasValue) { stint.CounterGap = true; stint.Points = null; }
                            stint.LastLap = lap;
                            e.Trips++;
                            _pitVisit = stint;
                            _entryFrame = f;
                            BeginService(f);
                            _observedEntry = true;
                            // A complete exit and re-entry may fall between publications.
                            _dismissPit = false;
                        }
                        else stint.Partial = true;
                        e.Actual.Add(stint);
                        e.Current = null;
                        dirty = true;
                    }
                    _excludeLap = true;
                }
                else
                {
                    if (stint == null)
                    {
                        if (_greenSeen && e.Actual.Count == 0)
                        {
                            if (lap == 0) e.FromStart = true;
                            _awaitingFirstLine = completed == -1;
                        }
                        stint = e.Current = new EngineerStint
                        {
                            User = f.Active, Driver = f.Driver,
                            Start = Clock.Value, InitialPoints = points, FirstLap = lap,
                            Partial = !_greenSeen && (_gap || _lane != true)
                        };
                        _excludeLap = dirty = true;
                    }
                    // At a rolling green the player may still be on lap 0 with -1 completed.
                    // Keep the observed start time, but wait for the indexed 0 -> 1 crossing.
                    if (_awaitingFirstLine)
                    {
                        int? number = EngineerContext.Integer(Indexed(read, "CarIdxLap", idx));
                        bool located = pct >= 0 && pct < 1;
                        if (located && number == 1 && lap == 0 && !stint.Partial)
                        {
                            stint.FirstLap = 0;
                            e.FromStart = true;
                            dirty = true;
                        }
                        _awaitingFirstLine = located && number == 0 && completed == -1;
                    }
                    if (!points.HasValue || points < e.Total || !stint.InitialPoints.HasValue)
                        stint.CounterGap = true;
                    stint.Points = stint.CounterGap ? null : points - stint.InitialPoints;
                    stint.LastLap = lap;
                    if (lap != _lap)
                    {
                        if (!_excludeLap && !_gap && lap == _lap + 1 && last > 20 && last < 900)
                        {
                            stint.Pace.Add(last.Value);
                            _eligibleCrossing = lap;
                        }
                        else _eligibleCrossing = null;
                        if (_lap.HasValue && lap != _lap + 1) stint.Partial = true;
                        _excludeLap = invalid || !lap.HasValue;
                        dirty = true;
                    }
                }
                if (_observedEntry && substitution)
                {
                    e.Actual.Last().DriverChanged = true;
                    dirty = true;
                }
                if (_lane == true && !lane)
                {
                    var previous = e.Actual.LastOrDefault();
                    if (_observedEntry && previous?.End != null && !previous.LaneSeconds.HasValue)
                    {
                        previous.LaneSeconds = Clock - previous.End;
                        previous.RefuelObserved = _canAssume;
                        FinishService(f, previous);
                        FinishPitPresentation(previous, f, autoPit, f.Driving == true ||
                            EngineerContext.Flag(Indexed(read, "CarIdxOnPitRoad", idx)) == false);
                        dirty = true;
                    }
                    _observedEntry = false;
                    _exitProgress = _skewSince.HasValue ? null : Progress;
                    if (!_exitProgress.HasValue) _canAssume = false;
                }
                if (lane || _gap || changed) _eligibleCrossing = null;
                if (_fixedSchedule && QualifiedEpoch() != _followingEpoch) Detach();
                Crossing(f, discontinuity ? null : before, lane);
                Boundary();
                _greenSeen = _gap = false;
                _lap = lap;
                _lane = lane;
                e.Total = points;
                e.Through = Clock.Value;
                if (dirty || (_returning && QualifiedEpoch().HasValue && Clock > Record.Recovery.Through)) Save();
            }
        }
    }
}
