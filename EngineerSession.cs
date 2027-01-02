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
        public EngineerRecording Recording;
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<EngineerGap> Interruptions;
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? PitReservePercent;
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        internal bool ProtectedReserve;
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        internal Guid Transaction;
        [JsonIgnore] internal EngineerOperation Proposal;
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

    internal sealed partial class EngineerSession
    {
        internal readonly object Sync = new object();
        internal EngineerEvent Record { get; private set; }
        private string _storage = "Offline";
        internal string Storage { get => _failed ? "Unsaved" : _storage; private set => _storage = value; }
        internal string HistoryStatus
        {
            get
            {
                if (_failed) return "Unsaved · " + (_store?.Blocked == true ? "history read-only" : "check history");
                if (!HistoryVisible) return "MONITOR ONLY · authority unavailable";
                if (_startOnly) return _committing ? "Saving · not yet recorded" :
                    _store.Previous == null ? "History read-only · MONITOR ONLY · no local recording" :
                    "History read-only · MONITOR ONLY · prior file isolated";
                if (_storage == "Recovery required") return "History read-only · MONITOR ONLY · " + RecoveryMessage;
                if (_storage == "Recovery held" || _storage == "Reserve held") return "MONITOR ONLY · " + _storage;
                if (_storage != "Local") return _storage;
                if (Record?.Recovery?.Gaps.Count > 0 && FollowKey == null &&
                    Record.Recovery.Superseded == false && InspectRecovery() is RecoveryPreview preview && preview.Block == null)
                    return "Continuity verified · recovery available";
                return Record?.Recording != null ? "Recording · partial history" : "Continuity verified";
            }
        }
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

        internal bool FollowExpired => FollowKey != null && (!Available || _lastObservation?.Fresh != true || !HistoryVisible);

        internal void Suspend()
        {
            lock (Sync)
            {
                // Observe withdrawal before dropping the last eligible frame. An
                // unchanged, still-qualified interval can survive a short gap.
                if (_historyEpoch > 0 && !_heldTransaction.HasValue && _lastObservation?.Fresh == true &&
                    !AuthorityFor(_lastObservation).HasValue) RevokeHistory();
                _decision++;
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
            ForgetRecoveryPlan();
            BindHistory(null);
            _heldTransaction = null;
            ClearNotices();
            _monitorEdited = _startReset = false;
            _successorOf = null;
            _startOnly = false;
            _start = null;
            _returning = false;
            RecoveryMessage = null;
            _failed = false;
            _generation = f.Generation;
            _dismissPit = false;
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
                bool firstUse = EngineerStore.CanStart(f);
                bool CurrentStore() { lock (Sync) return store == _store; }
                _loading = _tail.ContinueWith(_ => store.Read(key, firstUse, current: CurrentStore, offerStart: true),
                    System.Threading.Tasks.TaskScheduler.Default);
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

        // An event on disk and the live monitor have different lifetimes. Never
        // promote the result of a previously held read when a provider appears.
        private Guid? _heldTransaction;
        private double _heldProgress;
        private bool _heldRecording, _monitorEdited;
        private long? _historyEpoch;
        private void BindHistory(long? epoch) => _historyEpoch = epoch;

        // Previews and queued requests can precede the first protected record.
        private void ProviderChanged()
        {
            _decision++;
            RevokeHistory();
        }

        // A removed delegate cannot revive its old interval by being reinstalled.
        // Zero is a local veto only. AuthorityFor accepts positive provider epochs.
        private void RevokeHistory()
        {
            if (_historyEpoch.HasValue) _historyEpoch = 0;
        }

        // Between observations withhold dependent values until the next Update
        // can replace the protected record and publish independent inputs.
        internal bool HistoryVisible
        {
            get
            {
                // View commands can run between observations and outside Refresh.
                lock (Sync) return !_historyEpoch.HasValue || _heldTransaction.HasValue ||
                    (Available && AuthorityFor(_lastObservation).HasValue);
            }
        }

        private bool Loaded(EngineerFrame f, double? progress)
        {
            if (_loading == null && _heldTransaction.HasValue && !_monitorEdited &&
                progress >= _heldProgress && Admit != null && !_ending)
            {
                var epoch = AuthorityFor(f, _heldRecording);
                if (epoch.HasValue)
                {
                    BindHistory(epoch);
                    var store = _store;
                    string key = Record.Key;
                    bool CurrentStore() { lock (Sync) return store == _store && !_monitorEdited; }
                    _loading = _tail.ContinueWith(_ => store.Read(key, current: CurrentStore),
                        System.Threading.Tasks.TaskScheduler.Default);
                    _tail = _loading;
                }
            }
            if (_loading == null) return true;
            if (!_loading.IsCompleted) return _heldTransaction.HasValue;
            try
            {
                var saved = _loading.GetAwaiter().GetResult();
                if (saved.Through > f.Time || (_heldTransaction.HasValue &&
                    (_monitorEdited || saved.Transaction != _heldTransaction))) throw new InvalidDataException();
                if (saved.Recording != null || saved.Recovery != null || saved.ProtectedReserve)
                {
                    var epoch = AuthorityFor(f, saved.Recording != null);
                    if (Admit == null || !epoch.HasValue || !progress.HasValue ||
                        progress < saved.Recording?.Progress || progress < saved.Recovery?.Progress)
                    {
                        _store.Stop();
                        _heldTransaction = saved.Transaction;
                        _heldRecording = saved.Recording != null;
                        _heldProgress = Math.Max(saved.Recording?.Progress ?? 0, saved.Recovery?.Progress ?? 0);
                        _loading = null;
                        BindHistory(null);
                        Storage = _heldRecording || saved.Recovery != null ? "Recovery held" : "Reserve held";
                        return true;
                    }
                    BindHistory(epoch);
                    if (saved.ProtectedReserve) saved.ReserveEpoch = epoch;
                    if (Available)
                    {
                        Suspend();
                        _lane = null;
                        _lap = null;
                        _observedEntry = false;
                    }
                }
                _reservePercent = saved.PitReservePercent;
                Record = saved;
                _returning = saved.Recording != null || (saved.Recovery != null && !saved.Recovery.Superseded);
                _savedThrough = saved.Through;
                _driver = Record.Drivers.LastOrDefault()?.User;
                _startOnly = _store.StartOnly;
                Storage = _startOnly ? "Recovery required" : "Local";
            }
            catch (Exception ex)
            {
                RecoveryMessage = _store.Hold ?? (ex is IOException ? "Storage busy or inaccessible" : "Reconciliation required");
                _store = null;
                BindHistory(null);
                Storage = "Recovery required";
            }
            _heldTransaction = null;
            _loading = null;
            return true;
        }

        internal void Flush() => Drain(false);
        internal void Shutdown() => Drain(true);

        private void Drain(bool shutdown)
        {
            System.Threading.Tasks.Task pending;
            lock (Sync)
            {
                // Plugin End may be the final callback, without an explicit Suspend.
                if (!_committing && !_returning && ((Record?.Recording != null && Clock > _savedThrough) ||
                    (Record?.Recovery?.Superseded == false && Clock > Record.Recovery.Through)))
                    Save();
                if (shutdown) _ending = true;
                pending = _tail;
            }
            try { pending.GetAwaiter().GetResult(); }
            catch (Exception) { /* A failed read is handled by Loaded on the next update. */ }
        }

        // Set only by isolated qualification fixtures. The same provider owns
        // every protected snapshot, including reserve changes within recovery.
        private Func<EngineerWrite, EngineerFrame, IEngineerAdmission> _admit;
        internal Func<EngineerWrite, EngineerFrame, IEngineerAdmission> Admit
        {
            private get => _admit;
            set
            {
                lock (Sync)
                {
                    if (_admit != value) ProviderChanged();
                    _admit = value;
                }
            }
        }
        private bool _ending;
        private double _savedThrough;
        private EngineerCheckpoint _successorOf;

        private bool _startReset;
        private bool ProtectReserve()
        {
            var epoch = QualifiedEpoch();
            if (Admit == null || !epoch.HasValue) return false;
            if (_startOnly)
            {
                // Keep a deliberate reset distinct from untouched inheritance.
                // Only the separately acknowledged START can bind or save it.
                _startReset = !_reservePercent.HasValue;
                return false;
            }
            BindHistory(epoch);
            Record.ReserveEpoch = epoch;
            Record.ProtectedReserve = true;
            Record.PitReservePercent = _reservePercent;
            return true;
        }

        // Only fixed operation labels are keys. The queue already owns each pending
        // notice. Keep counts and the last affected quantity, never a list of writes.
        private sealed class SaveCounts
        {
            internal long Pending, Refused, Failed;
            internal double? LastPending, LastRefused, LastFailed;

            internal string Summary(string label)
            {
                string Quantity(double? value) => value.HasValue ? $" (last {value:0.##} L)" : "";
                var parts = new List<string>();
                if (Failed > 0) parts.Add($"Failed {Failed}" + Quantity(LastFailed));
                if (Refused > 0) parts.Add($"Refused {Refused}" + Quantity(LastRefused));
                if (Pending > 0) parts.Add($"Pending {Pending}" + Quantity(LastPending));
                return parts.Count == 0 ? null : label + " · " + string.Join(" / ", parts);
            }
        }

        private enum SaveOutcome { SessionOnly, Pending, Committed, Reopen, Refused, Failed }

        private sealed class SaveNotice
        {
            internal string Label;
            internal SaveOutcome Outcome = SaveOutcome.SessionOnly;
            internal double? Quantity;
            internal SaveCounts Counts;
            internal string Message => Label + " · " +
                (Outcome == SaveOutcome.Failed ? "Failed · verify history" :
                 Outcome == SaveOutcome.Reopen ? "Committed · reopen event" :
                 Outcome == SaveOutcome.SessionOnly ? "Session only · not saved" : Outcome.ToString());
        }

        private const string FuelReport = "Fuel report";
        private readonly Dictionary<string, SaveCounts> _saveCounts = new Dictionary<string, SaveCounts>();
        private SaveNotice _reportNotice, _editNotice;
        private object _review;
        internal string ReportFeedback => HistoryVisible ? _reportNotice?.Message : null;
        internal string EditFeedback => HistoryVisible ? _editNotice?.Message : null;

        private void ClearNotices()
        {
            _reportNotice = _editNotice = null;
            _saveCounts.Clear();
            _review = null;
        }

        internal string SaveSummary(out object review)
        {
            lock (Sync)
            {
                review = null;
                if (!HistoryVisible) return "";
                review = _review;
                return string.Join("     •     ", _saveCounts.Select(x => x.Value.Summary(x.Key)).Where(x => x != null));
            }
        }

        internal void AcknowledgeSaves(object review)
        {
            lock (Sync)
            {
                // A refusal or failure since the displayed summary needs a new review.
                if (review == null || review != _review || !HistoryVisible) return;
                foreach (var counts in _saveCounts.Values)
                {
                    counts.Failed = counts.Refused = 0;
                    counts.LastFailed = counts.LastRefused = null;
                }
                _review = null;
            }
        }

        private SaveNotice Notice(string label, SaveOutcome outcome = SaveOutcome.Refused)
        {
            if (label == null) return null; // automatic observation
            if (!_saveCounts.TryGetValue(label, out var counts))
                _saveCounts.Add(label, counts = new SaveCounts());
            var notice = new SaveNotice { Label = label, Counts = counts };
            if (label == FuelReport)
            {
                notice.Quantity = Ops.Quantity;
                _reportNotice = notice;
            }
            else _editNotice = notice;
            SetOutcome(notice, outcome);
            return notice;
        }

        private void SetOutcome(SaveNotice notice, SaveOutcome outcome)
        {
            var counts = notice.Counts;
            if (notice.Outcome == SaveOutcome.Pending) counts.Pending--;
            notice.Outcome = outcome;
            if (outcome == SaveOutcome.Pending)
            {
                counts.Pending++;
                // FIFO finishes the latest request for this label last.
                counts.LastPending = notice.Quantity;
            }
            else if (outcome == SaveOutcome.Refused)
            {
                counts.Refused++;
                counts.LastRefused = notice.Quantity;
                _review = new object();
            }
            else if (outcome == SaveOutcome.Failed)
            {
                counts.Failed++;
                counts.LastFailed = notice.Quantity;
                _review = new object();
            }
        }

        private void Save(EngineerCheckpoint retired = null, long? epoch = null, string edit = null)
        {
            var store = _store;
            if (_startOnly || store == null || _heldTransaction.HasValue)
            {
                Notice(edit, SaveOutcome.SessionOnly);
                return;
            }
            if (_loading != null || _ending || store.Blocked)
            {
                Notice(edit);
                return;
            }
            bool protect = Record.Recording != null || Record.Recovery != null || Record.ProtectedReserve || Admit != null;
            if (protect)
            {
                epoch = epoch ?? QualifiedEpoch();
                if (!epoch.HasValue || Admit == null)
                {
                    Notice(edit);
                    _failed = true;
                    RecoveryMessage = "No current admission · changes unsaved";
                    return;
                }
            }
            string kind = retired != null ? "Successor" : _returning ? "Return" :
                Record.Recovery?.Superseded == true ? "Retired" : Record.Recovery != null ? "Checkpoint" : "Save";
            StampObservation();
            _savedThrough = Record.Through;
            _saveVersion++;
            var snapshot = Record.Snapshot();
            snapshot.Proposal = new EngineerOperation(store);
            snapshot.Transaction = snapshot.Proposal.Id;
            QueueWrite(snapshot, retired, epoch, kind, null, edit);
        }

        private void QueueWrite(EngineerEvent snapshot, EngineerCheckpoint retired, long? epoch,
            string kind, RecoveryPreview preview, string edit = null)
        {
            var notice = Notice(preview != null ? kind : edit, SaveOutcome.Pending);
            var store = _store;
            var origin = preview?.Frame ?? _lastObservation;
            var provider = Admit;
            var authority = RecoveryAuthority;
            int version = _saveVersion, decision = _decision;
            var source = retired ?? Record.Recovery;
            int forecast = ForecastRevision;
            int visits = Record.Actual.Count;
            bool starting = kind == "Start";
            bool CurrentRequest()
            {
                if (_store != store || _loading != null || authority != RecoveryAuthority || provider != Admit ||
                    (starting && _ending) || !epoch.HasValue || QualifiedEpoch() != epoch || _decision != decision ||
                    _lastObservation.Active != origin.Active || _lastObservation.Local != origin.Local ||
                    _lastObservation.Player != origin.Player || _lastObservation.Driving != origin.Driving ||
                    _lastObservation.Spectating != origin.Spectating || _lastObservation.Generation != origin.Generation ||
                    _lastObservation.Time < origin.Time || snapshot.Key != Record.Key ||
                    snapshot.Operations.Revision != Ops.Revision || visits != Record.Actual.Count ||
                    (!starting && snapshot.ProtectedReserve != Record.ProtectedReserve) ||
                    (snapshot.ProtectedReserve && (snapshot.ReserveEpoch != epoch || snapshot.PitReservePercent != _reservePercent)))
                    return false;
                // An explicit retirement may already have a dependent successor queued.
                if (retired == null && source?.Superseded == true && source == _successorOf) return true;
                if (retired != null && (_successorOf != retired || forecast != ForecastRevision)) return false;
                return version == _saveVersion && source == Record.Recovery && (preview == null || Current(preview));
            }

            bool CurrentStore() { lock (Sync) return _store == store && _generation == origin?.Generation; }

            IEngineerAdmission Enter(EngineerWrite prepared)
            {
                lock (Sync) return CurrentRequest() ? provider(prepared, _lastObservation) : null;
            }

            _tail = _tail.ContinueWith(_ =>
            {
                bool committed = false;
                string error = null;
                try
                {
                    if (store.Blocked || !CurrentStore()) return;
                    BeforeWrite?.Invoke();
                    if (starting)
                    {
                        lock (Sync) if (!CurrentRequest()) return;
                    }
                    committed = store.Write(snapshot, retired, origin, epoch, preview?.Acknowledgement(), kind,
                        epoch.HasValue ? (Func<EngineerWrite, IEngineerAdmission>)Enter : null, CurrentStore);
                }
                catch (Exception ex)
                {
                    store.Stop();
                    error = ex is IOException ? "Storage busy or interrupted · reconciliation required" :
                        "Transaction uncertain · reconciliation required";
                }
                finally
                {
                    lock (Sync)
                    {
                        if (preview != null) _committing = false;
                        if (_store == store)
                        {
                            bool current = committed && (epoch == null || CurrentRequest());
                            // Write returns true only after the receipt and the
                            // independent outcome have both been verified.
                            if (notice != null)
                                SetOutcome(notice, error != null ? SaveOutcome.Failed :
                                    !committed ? SaveOutcome.Refused :
                                    (preview != null || retired != null) && (!current || _ending) ?
                                        SaveOutcome.Reopen : SaveOutcome.Committed);
                            if (retired != null) _successorOf = null;
                            if (!committed)
                            {
                                if (store.Blocked || (preview == null && version == _saveVersion)) _failed = true;
                                if (store.Blocked) Detach();
                                RecoveryMessage = error ?? (store.Blocked ? "Reconciliation required" :
                                    "Admission refused · review current evidence");
                                if (retired != null && Record.Recovery == source)
                                {
                                    Record.Recovery = retired;
                                    _loadedPlan = Guid.Empty;
                                    Detach();
                                }
                            }
                            else if (preview != null || retired != null)
                            {
                                if (current && !_ending)
                                {
                                    _failed = false;
                                    if (starting) PublishStart(snapshot, preview);
                                    else if (preview != null) PublishRecovery(snapshot.Recovery, preview);
                                    else
                                    {
                                        Record.Recovery = snapshot.Recovery;
                                        _loadedPlan = snapshot.Recovery.PlanId;
                                        FollowKey = Record.Key;
                                        UpdateDrift();
                                    }
                                }
                                else
                                {
                                    // A late completion is evidence only. Do not overwrite
                                    // later observations or allow stale lineage to rotate it.
                                    store.Stop();
                                    _failed = true;
                                    RecoveryMessage = "Committed after change · reopen event";
                                }
                            }
                            else if (version == _saveVersion && current) _failed = false;
                        }
                    }
                }
            }, System.Threading.Tasks.TaskScheduler.Default);
        }

        // Never cancel an irreversible admission. Retire the session's reference
        // first so neither Suspend nor the old writer can publish to the monitor.
        private bool WithdrawHistory(EngineerFrame f, double? next, bool lane)
        {
            bool continuous = !lane && _lane == false && !_gap && _lastObservation?.Fresh == true &&
                f.Active == _lastObservation.Active && f.Local == _lastObservation.Local &&
                f.Player == _lastObservation.Player && f.Driving == _lastObservation.Driving &&
                f.Spectating == _lastObservation.Spectating && f.Time >= Clock && f.Time - Clock <= 2 &&
                next >= Progress && next - Progress < .5 && !_skewSince.HasValue;
            bool keepQuantity = continuous && _pendingQuantity.HasValue &&
                (_workingBurn.HasValue || !Ops.Burn.HasValue);
            bool keepBurn = continuous && _dirty && _workingBurn.HasValue;
            _store.Stop();
            _store = null;
            _failed |= !_tail.IsCompleted;
            ClearNotices();
            BindHistory(null);
            _successorOf = null;
            _start = null;
            _startOnly = false;
            Suspend();
            ForgetRecoveryPlan();
            WithdrawGuidance(false);
            _returning = false;
            ClearFollowContext();
            ForecastRevision++;
            _driver = _lap = _eligibleCrossing = null;
            _lane = null;
            _observedEntry = _canAssume = _dismissPit = false;
            _exitProgress = _laneFuel = _skewSince = null;
            _excludeLap = true;
            if (Record.ProtectedReserve) _reservePercent = null;
            Record = new EngineerEvent { Key = Record.Key };
            if (!keepQuantity)
            {
                ClearPending();
                _workingFuel = _workingAt = null;
            }
            if (!keepBurn) _workingBurn = null;
            _dirty = keepQuantity || keepBurn;
            _fromReport = false;
            _editGeneration++;
            Storage = "Recovery required";
            RecoveryMessage = "History held · reopen with qualified authority";
            return _dirty;
        }

        private static object Indexed(Func<string, object> read, string field, int index)
        {
            var a = read(EngineerContext.T + field) as Array;
            return a != null && a.Rank == 1 && index < a.Length ? a.GetValue(index) : null;
        }

        internal void Update(EngineerFrame f, string folder, Func<string, object> read, bool lane)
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
                bool keepWorking = false;
                if (!_heldTransaction.HasValue &&
                    (Record.Recording != null || Record.Recovery != null || Record.ProtectedReserve))
                {
                    if (Admit == null || !AuthorityFor(f).HasValue ||
                        (Record.Recording != null && f.Time < Record.Through))
                        keepWorking = WithdrawHistory(f, next, lane);
                    else if (Record.Recovery != null && (f.Time < Record.Through ||
                        (_returning && !(next >= Record.Recovery.Progress))))
                    {
                        Suspend();
                        return;
                    }
                }
                // A silent host can resume with an advancing clock and no stale callback.
                if (_lastObservation?.Fresh == false) Suspend();
                bool discontinuity = f.Time < Clock || f.Time - Clock > 2;
                if (discontinuity || lane) _pad = null;
                if (discontinuity && _startOnly) _decision++;
                if (discontinuity && (Record.Recovery != null || Record.Recording != null) && RecoveryAuthority != null) Suspend();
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
                    if (e.Recovery != null || _startOnly || e.Recording != null) _decision++;
                    _editGeneration++;
                    CloseTablet();
                    ClearPending();
                }
                _lastObservation = f;
                if (f.SessionState < 4)
                {
                    if (_startOnly) _decision++;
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
                if (reset && !keepWorking) BreakAnchor();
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
                    _pad = null;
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
                        _excludeLap = invalid || !lap.HasValue || (e.Recording != null && _gap);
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
                if (dirty || (_returning && QualifiedEpoch().HasValue && Clock > (Record.Recovery?.Through ?? _savedThrough))) Save();
            }
        }
    }
}
