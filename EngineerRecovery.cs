using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace LaunchPlugin
{
    // Optional schema-1 event extension. Replaced, never edited in a queued event snapshot.
    internal sealed class EngineerGap
    {
        [JsonRequired] public double From, Until;
        [JsonRequired] public DateTime StartUtc, EndUtc;
        [JsonRequired] public int Unverified;
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool WithoutPlan;
        public string LastDriver;
        [JsonIgnore] public string Summary => "DATA GAP   " + StartUtc.ToString("dd MMM HHmm'Z'") + " – " +
            EndUtc.ToString("dd MMM HHmm'Z'") + "   ·   " + EngineerSession.Duration(Until - From) +
            (WithoutPlan ? "" : "   ·   " + Unverified + " planned stops unverified");
    }

    // The recording begins at an observed instant. Neither plan UTC nor the
    // simulation clock identifies green, or the length of the initial gap.
    internal sealed class EngineerRecording
    {
        [JsonRequired] public Guid Id;
        [JsonRequired] public int Operator, Driver, Generation;
        [JsonRequired] public long Epoch;
        [JsonRequired] public double At, Progress;
        [JsonRequired] public DateTime Utc;
        public string Previous;
        public int? Unverified;

        [JsonIgnore] public string Summary => "DATA GAP   ·   unknown start and duration   ·   local coverage from " +
            Utc.ToString("dd MMM HH:mm:ss'Z'", CultureInfo.InvariantCulture) + "   ·   session " +
            EngineerSession.Duration(At) + (Unverified.HasValue ? "   ·   " + Unverified + " planned stops unverified" : "");

        internal void Validate(EngineerEvent e)
        {
            var first = e.Actual.FirstOrDefault() ?? e.Current;
            EngineerPlan.Require(Id != Guid.Empty && Operator > 0 && Driver > 0 && Generation > 0 && Epoch > 0 &&
                !e.FromStart && At >= 0 && At <= e.Through && Progress >= 0 && Progress < double.PositiveInfinity &&
                Utc.Kind == DateTimeKind.Utc && Utc.Year >= 1999 && Utc.Year < 9999 &&
                first != null && first.Partial && first.Start == At && first.User == Driver &&
                first.FirstLap == Math.Floor(Progress) && e.Drivers.FirstOrDefault()?.User == Driver &&
                e.Drivers[0].At == At && Unverified.HasValue == (e.Recovery != null) &&
                e.Interruptions != null, "Invalid independent recording.");
            if (e.Recovery != null)
            {
                var c = e.Recovery;
                var a = c.Audit.FirstOrDefault();
                EngineerPlan.Require(c.AnchorUtc == Utc && c.Origin == At && a != null && !a.Undo &&
                    a.Request == Id && a.Operator == Operator && a.Driver == Driver && a.Generation == Generation &&
                    a.Epoch == Epoch && a.At == At && a.Progress == Progress && a.Visits == 0 &&
                    a.Index == Unverified && a.Index == c.OriginalPits.Count(t => t <= Utc) &&
                    a.Before == c.OriginalPits[a.Index], "Invalid initial alignment.");
            }
            double last = e.Recovery?.Through ?? At;
            foreach (var gap in e.Interruptions)
            {
                EngineerPlan.Require(e.Recovery?.Superseded != false && gap.From >= last && gap.Until > gap.From &&
                    gap.Until <= e.Through && gap.StartUtc == Utc.AddSeconds(gap.From - At) &&
                    gap.EndUtc == Utc.AddSeconds(gap.Until - At) && gap.WithoutPlan && gap.Unverified == 0, "Invalid independent coverage.");
                last = gap.Until;
            }
        }
    }

    internal sealed class EngineerStart
    {
        internal EngineerCheckpoint Schedule;
        internal DateTime Utc;
        internal double Time;
        internal int Revision, Decision;
        internal EngineerStore Store;
        internal EngineerPlan Original;
    }

    internal sealed class RecoveryAction
    {
        [JsonRequired] public Guid Request;
        [JsonRequired] public int Revision, PreviousIndex, Index, Visits, Operator, Driver, Generation;
        [JsonRequired] public long Epoch;
        [JsonRequired] public bool Undo, Driving;
        [JsonRequired] public double At, Progress;
        public DateTime? Before, After;
    }

    internal sealed class EngineerCheckpoint
    {
        [JsonRequired] public string Key;
        [JsonRequired] public Guid PlanId;
        [JsonRequired] public int OriginalRevision, Revision, Index, DriverId;
        // Existing checkpoints name the observed green. Independent ones
        // explicitly name the first covered instant instead.
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] public double? Green, CoverageFrom;
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] public DateTime? AnchorUtc;
        [JsonIgnore] internal double Origin
        {
            get => CoverageFrom ?? Green ?? double.NaN;
            set => CoverageFrom = value;
        }
        [JsonRequired] public double Through, Progress;
        public string Driver;
        public bool Superseded;
        [JsonRequired] public DateTime StartUtc;
        [JsonRequired] public EngineerPlan Original, Forecast;
        [JsonRequired] public List<EngineerRun> Rows;
        [JsonRequired] public List<DateTime?> OriginalPits;
        [JsonRequired] public List<EngineerGap> Gaps = new List<EngineerGap>();
        [JsonRequired] public List<RecoveryAction> Audit = new List<RecoveryAction>();

        internal EngineerCheckpoint Copy() => (EngineerCheckpoint)MemberwiseClone();
        internal DateTime Utc(double time) => (AnchorUtc ?? StartUtc).AddSeconds(time - Origin);
        internal int Next(DateTime now)
        {
            int i = Index;
            while (i < Rows.Count - 1 && Rows[i].PitUtc <= now) i++;
            return i;
        }

        internal static DateTime? Deadline(DateTime utc, EngineerRun row) =>
            row.Tyres == "END" ? (DateTime?)null : utc.AddSeconds(row.Start + row.Seconds);

        internal void Validate(EngineerEvent record)
        {
            var originalRows = Original.Schedule();
            Forecast.Schedule();
            EngineerPlan.Require(Key == record.Key && PlanId != Guid.Empty && OriginalRevision > 0 &&
                Revision >= OriginalRevision && Revision < int.MaxValue && Original.Start == Forecast.Start &&
                StartUtc.Kind == DateTimeKind.Utc && StartUtc.Year >= 1999 && StartUtc.Year < 9999 &&
                (record.Recording == null ? Green.HasValue && !CoverageFrom.HasValue && !AnchorUtc.HasValue :
                    !Green.HasValue && CoverageFrom.HasValue && AnchorUtc.HasValue) &&
                DriverId > 0 && Origin >= 0 && Through >= Origin && Through <= record.Through &&
                Through - Origin < 604800 && Progress >= 0 && Progress < double.PositiveInfinity &&
                Index >= 0 && Index < Rows.Count && Rows.Count == Forecast.Count &&
                OriginalPits.SequenceEqual(originalRows.Select(r => Deadline(StartUtc, r))),
                "Incomplete recovery checkpoint.");
            for (int i = 0; i < Rows.Count; i++)
            {
                var r = Rows[i];
                EngineerPlan.Require(r != null && r.No == i + 1 && !string.IsNullOrWhiteSpace(r.Driver) &&
                    !string.IsNullOrWhiteSpace(r.Engineer) && r.Status != null && r.Laps > 0 &&
                    r.Start >= 0 && r.Loss >= 0 && r.Start + r.Seconds + r.Loss < 604800 &&
                    r.Pace >= 20 && r.Pace <= 900 && r.Seconds == r.Laps * r.Pace && r.Burn > 0 &&
                    r.Burn <= Forecast.Capacity && (i == Rows.Count - 1 ? r.Tyres == "END" && !r.PitUtc.HasValue :
                    (r.Tyres == "DRY" || r.Tyres == "OFF" || r.Tyres == "WET") &&
                    r.PitUtc?.Kind == DateTimeKind.Utc && r.PitUtc > (i == 0 ? StartUtc : Rows[i-1].PitUtc) &&
                    r.PitUtc < StartUtc.AddDays(7)), "Invalid fixed schedule.");
            }
            double last = Origin;
            foreach (var gap in Gaps)
            {
                EngineerPlan.Require(gap.From >= last && gap.Until > gap.From && gap.Until <= Through &&
                    gap.StartUtc == Utc(gap.From) && gap.EndUtc == Utc(gap.Until) &&
                    !gap.WithoutPlan && gap.Unverified == OriginalPits.Count(t => t > gap.StartUtc && t <= gap.EndUtc), "Invalid coverage.");
                last = gap.Until;
            }
            var requests = new HashSet<Guid>();
            int revision = 0;
            foreach (var a in Audit)
            {
                EngineerPlan.Require(a.Request != Guid.Empty && requests.Add(a.Request) && a.Revision > revision &&
                    a.Revision <= Revision && a.At >= Origin && a.At <= Through && a.Index >= 0 && a.Index < Rows.Count &&
                    a.PreviousIndex >= 0 && a.PreviousIndex < Rows.Count && a.Visits <= record.Actual.Count &&
                    a.Driver > 0 && a.Operator > 0 && a.Epoch > 0, "Invalid recovery audit.");
                revision = a.Revision;
            }
        }
    }

    internal enum FollowingRange { Unknown, WithinPlan, MayExceed }

    internal sealed class RecoveryPreview
    {
        internal readonly EngineerOperation Proposal;
        internal bool Submitted;
        internal readonly Guid Request;
        private readonly Delegate _provider, _admission;
        internal RecoveryPreview(EngineerStore owner, Delegate provider, Delegate admission)
        {
            _provider = provider;
            _admission = admission;
            Proposal = new EngineerOperation(owner);
            Request = Proposal.Id;
        }
        internal bool IssuedFor(EngineerStore store) => store != null && Proposal.Store == store && Proposal.Id == Request;
        internal RecoveryPreview Freeze() => (RecoveryPreview)MemberwiseClone();
        internal string Acknowledgement() => JsonConvert.SerializeObject(new {
            Request, PlanId = Source?.PlanId, Revision = Source?.Revision, Independent = Start != null, Forecast = Revision, Operations, Visits, Index, Decision,
            Epoch, Progress, Time, Now, Pit, Following, Reach, Fuel, Burn, Laps, Reserve, Capacity, FollowingLaps,
            ReserveFraction, FuelSource, BurnSource, Mode, ReportAge, Range, Undo
        });
        internal EngineerStart Start;
        internal EngineerCheckpoint Source;
        internal EngineerFrame Frame;
        internal int Revision, Operations, Visits, Index, Decision;
        internal long? Epoch;
        internal double Progress, Time;
        internal DateTime Now;
        internal DateTime? Pit, Following, Reach;
        internal double? Fuel, Burn, Laps, Reserve, Capacity, FollowingLaps;
        internal double ReserveFraction;
        internal string FuelSource, BurnSource, Mode, Block;
        internal double? ReportAge;
        internal FollowingRange Range;
        internal string Warning => Range == FollowingRange.MayExceed ? "Following stint may exceed planned fuel range" :
            Range == FollowingRange.WithinPlan ? "Within planned fuel range" : "Check fuel range";
        internal bool Undo;
        internal TimeSpan? Margin => Reach - Pit;
        internal TimeSpan? Interval => Following - Pit;
        // Use the adopted two-decimal burn and whole-lap range. Report age, sub-lap
        // progress and signed seconds can move without changing the decision.
        private double? WholeLaps => Laps.HasValue ? Math.Floor(Laps.Value) : (double?)null;
        private double? AdoptedBurn => Burn.HasValue ? Math.Round(Burn.Value, 2, MidpointRounding.AwayFromZero) : (double?)null;
        private bool? Sufficient => Margin.HasValue ? Margin >= TimeSpan.Zero : (bool?)null;

        internal bool SameDecision(RecoveryPreview other) => SameContext(other) &&
            FuelSource == other.FuelSource && Fuel.HasValue == other.Fuel.HasValue && (Fuel == 0) == (other.Fuel == 0) &&
            Mode == other.Mode && BurnSource == other.BurnSource && AdoptedBurn == other.AdoptedBurn &&
            ReserveFraction == other.ReserveFraction && WholeLaps == other.WholeLaps &&
            Reach.HasValue == other.Reach.HasValue && Sufficient == other.Sufficient &&
            Range == other.Range && FollowingLaps == other.FollowingLaps;

        // The prospective undo window has no original fuel advice of its own.
        // Its displayed preview still goes through SameDecision at Apply and commit.
        internal bool SameContext(RecoveryPreview other) => other != null && Start == other.Start && Source == other.Source &&
            Frame.Event == other.Frame.Event && Frame.Entry == other.Frame.Entry &&
            _provider == other._provider && _admission == other._admission &&
            Decision == other.Decision && Revision == other.Revision && Operations == other.Operations && Visits == other.Visits &&
            Index == other.Index && Epoch == other.Epoch && Frame.Generation == other.Frame.Generation &&
            Frame.Local == other.Frame.Local && Frame.Driving == other.Frame.Driving &&
            Frame.Spectating == other.Frame.Spectating && Frame.Active == other.Frame.Active &&
            Frame.Player == other.Frame.Player && Math.Floor(Progress) == Math.Floor(other.Progress) &&
            other.Progress >= Progress && other.Time >= Time && Pit == other.Pit && Undo == other.Undo &&
            Block == other.Block;

        internal static string Z(DateTime? time) => time?.ToString("HHmm'Z'", CultureInfo.InvariantCulture) ?? "END";
        internal static DateTime? Edit(DateTime proposed, string text)
        {
            DateTime parsed;
            if (!DateTime.TryParseExact(text.Trim().ToUpperInvariant(), new[] { "HHmm'Z'", "HHmm" },
                CultureInfo.InvariantCulture, DateTimeStyles.NoCurrentDateDefault, out parsed)) return null;
            // Use the day nearest the scheduled deadline. Never roll a missed stop to tomorrow.
            var value = proposed.Date + parsed.TimeOfDay;
            double hours = (value - proposed).TotalHours;
            return Math.Abs(hours) == 12 ? (DateTime?)null : value.AddDays(hours > 12 ? -1 : hours < -12 ? 1 : 0);
        }
    }

    internal sealed partial class EngineerSession
    {
        // No production provider. Only the isolated fixture supplies an explicitly qualified epoch.
        // CORE must retire it on expiry (even without a poll), conflict, seek, pause or queued restore.
        private Func<EngineerFrame, long?> _authority;
        internal Func<EngineerFrame, long?> RecoveryAuthority
        {
            private get => _authority;
            set
            {
                lock (Sync)
                {
                    if (_authority != value) ProviderChanged();
                    _authority = value;
                }
            }
        }
        private bool _returning, _fixedSchedule, _committing;
        private int _decision;
        private Guid _loadedPlan;
        private long? _followingEpoch;
        private int _anchorVisits, _saveVersion;
        private RecoveryPreview _undo;
        internal string RecoveryMessage { get; private set; }

        private bool _startOnly;
        private EngineerStart _start;
        internal bool BusyRecording => _committing;
        internal bool CanPreviewStart => _startOnly && !_failed && !_ending && _store?.Blocked == false;
        internal bool SeparateHistory => _store?.Previous != null;

        // The UI reads an optional archive outside Sync. Preparing or cancelling
        // this selection never calls SetPlan, retires a checkpoint or saves.
        internal void PrepareStart(EngineerPlan selected)
        {
            var plan = selected?.Copy();
            var rows = plan?.Schedule();
            DateTime start = default(DateTime);
            if (plan != null)
            {
                EngineerPlan.Require(plan.Start.Kind == DateTimeKind.Utc ||
                    (!TimeZoneInfo.Local.IsAmbiguousTime(plan.Start) && !TimeZoneInfo.Local.IsInvalidTime(plan.Start)),
                    "Check the original local time and time zone.");
                start = plan.Start.ToUniversalTime();
                foreach (var r in rows) r.PitUtc = EngineerCheckpoint.Deadline(start, r);
            }
            lock (Sync)
            {
                EngineerPlan.Require(CanPreviewStart && !_committing && Clock.HasValue && Available && _lastObservation.Fresh,
                    "Wait for a current live observation.");
                var draft = new EngineerStart {
                    Store = _store, Time = Clock.Value, Utc = DateTime.UtcNow, Revision = ForecastRevision,
                    Decision = _decision, Original = Original
                };
                if (plan != null)
                {
                    EngineerPlan.Require(plan.EntryKey == null || plan.EntryKey == Record.Key,
                        "Original belongs to another event or entry.");
                    draft.Schedule = new EngineerCheckpoint {
                        Key = Record.Key, PlanId = Guid.NewGuid(), OriginalRevision = checked(ForecastRevision + 1),
                        Revision = ForecastRevision + 1, Original = plan, Forecast = plan.Copy(), StartUtc = start,
                        Rows = rows, OriginalPits = rows.Select(r => r.PitUtc).ToList()
                    };
                }
                _start = draft;
                RecoveryMessage = null;
            }
        }

        internal void CancelStart()
        {
            lock (Sync) if (!_committing) _start = null;
        }

        internal RecoveryPreview InspectStart(string edit = null)
        {
            lock (Sync)
            {
                var draft = _start;
                var f = _lastObservation;
                if (!CanPreviewStart || draft == null || draft.Store != _store || f == null || !f.Fresh ||
                    !Available || !(Clock >= draft.Time && Clock - draft.Time < 604800) ||
                    draft.Decision != _decision || draft.Revision != ForecastRevision || draft.Original != Original)
                    return null;
                var c = draft.Schedule;
                var p = new RecoveryPreview(_store, RecoveryAuthority, Admit) {
                    Start = draft, Source = c, Frame = f, Epoch = QualifiedEpoch(), Revision = ForecastRevision,
                    Operations = Ops.Revision, Visits = Record.Actual.Count, Decision = _decision,
                    Time = Clock.Value, Now = draft.Utc.AddSeconds(Clock.Value - draft.Time), Progress = Progress ?? -1
                };
                if (c != null)
                {
                    p.Index = c.Next(p.Now);
                    var pit = c.Rows[p.Index].PitUtc;
                    p.Pit = edit == null || !pit.HasValue ? pit : RecoveryPreview.Edit(pit.Value, edit);
                    p.Following = c.Rows.ElementAtOrDefault(p.Index + 1)?.PitUtc;
                    var end = c.Rows.Last();
                    if (p.Now < c.StartUtc || p.Now >= c.StartUtc.AddSeconds(end.Start + end.Seconds) ||
                        (Ready && _inputs.Capacity < c.Original.Capacity))
                        p.Block = "Check original date, capacity and event · or preview without a plan";
                    else if (pit.HasValue && !(p.Pit > p.Now &&
                        p.Pit < (p.Following ?? c.StartUtc.AddSeconds(end.Start + end.Seconds))))
                        p.Block = "Enter a future UTC time before the next fixed boundary";
                }
                if (!Editable || Record.Current == null || !Equals(Read("Lane"), false) ||
                    _published.Entry != f.Entry || _published.Player != f.Player || FollowKey != null ||
                    Record.Actual.Any(a => a.Decision != null && !a.Decision.Advances))
                    p.Block = "Wait for qualified progress clear of pit and service activity";
                else
                {
                    Advise(p);
                    if (!p.Epoch.HasValue || Admit == null)
                        p.Block = p.Block ?? "MONITOR ONLY · qualified CORE 026 admission unavailable";
                }
                return p;
            }
        }

        internal bool RequestStart(RecoveryPreview p, bool acknowledged)
        {
            lock (Sync)
            {
                if (!acknowledged || p?.Start == null || p.Start != _start || p.Submitted || !p.IssuedFor(_store) ||
                    !_tail.IsCompleted || _committing || Admit == null || !p.Epoch.HasValue || !Current(p)) return false;
                var f = _lastObservation;
                var now = p.Now.AddSeconds(Clock.Value - p.Time);
                var lap = (int)Math.Floor(Progress.Value);
                var start = new EngineerRecording {
                    Id = p.Request, Operator = f.Local.Value, Driver = f.Active.Value, Generation = f.Generation,
                    Epoch = p.Epoch.Value, At = Clock.Value, Utc = now, Progress = Progress.Value,
                    Previous = _store.Previous, Unverified = p.Source == null ? (int?)null : p.Index
                };
                // Retain independent local reports and working inputs only. Never
                // clone the monitor's visits, samples, stint or driver sequence.
                var snapshot = new EngineerEvent {
                    Key = Record.Key, Recording = start, Through = start.At, Transaction = p.Request, Proposal = p.Proposal,
                    Operations = Ops.Copy(), Total = Record.Total, Limit = Record.Limit,
                    ProtectedReserve = _reservePercent.HasValue || _startReset || Record.ProtectedReserve,
                    PitReservePercent = _reservePercent, ReserveEpoch = p.Epoch,
                    Drivers = { new EngineerDriverChange { User = f.Active, Name = f.Driver, At = start.At } },
                    Current = new EngineerStint { User = f.Active, Driver = f.Driver, Start = start.At,
                        FirstLap = lap, LastLap = lap, Partial = true, InitialPoints = Record.Total,
                        CounterGap = !Record.Total.HasValue, Points = Record.Total.HasValue ? (int?)0 : null }
                };
                snapshot.Interruptions = new List<EngineerGap>();
                if (p.Source != null)
                {
                    var c = snapshot.Recovery = p.Source.Copy();
                    c.AnchorUtc = now;
                    c.Origin = c.Through = start.At;
                    c.Progress = start.Progress;
                    c.Driver = f.Driver;
                    c.DriverId = start.Driver;
                    c.Index = p.Index;
                    c.Rows = c.Rows.Select(r => r.Copy()).ToList();
                    c.Rows[p.Index].PitUtc = p.Pit;
                    c.Audit = new List<RecoveryAction> { new RecoveryAction {
                        Request = p.Request, Revision = ++c.Revision, Epoch = start.Epoch, At = start.At,
                        Operator = start.Operator, Driver = start.Driver, Driving = f.Driving.Value,
                        Progress = start.Progress, Generation = start.Generation, PreviousIndex = p.Index,
                        Index = p.Index, Before = c.OriginalPits[p.Index], After = p.Pit
                    }};
                }
                p.Submitted = _committing = true;
                RecoveryMessage = "Saving independent recording…";
                QueueWrite(snapshot, null, p.Epoch, "Start", p.Freeze());
                return true;
            }
        }

        private void PublishStart(EngineerEvent snapshot, RecoveryPreview preview)
        {
            BindHistory(preview.Epoch);
            _start = null;
            _startOnly = false;
            _savedThrough = snapshot.Through;
            _excludeLap = true;
            _eligibleCrossing = null;
            _canAssume = false;
            _exitProgress = null;
            snapshot.Operations = Ops;
            snapshot.Through = Clock.Value;
            if (snapshot.Total != Record.Total)
            {
                snapshot.Current.CounterGap = true;
                snapshot.Current.Points = null;
                snapshot.Total = Record.Total;
            }
            Record = snapshot;
            _driver = snapshot.Recording.Driver;
            _editGeneration++;
            Storage = "Local";
            ForecastRevision++;
            if (snapshot.Recovery != null)
            {
                PublishRecovery(snapshot.Recovery, preview);
                foreach (var row in Runs.Take(_advanced)) row.Status = "Planned · unverified";
            }
            RecoveryMessage = "Recording · PARTIAL history · Follow detached";
        }

        private void RetireCheckpoint()
        {
            var prior = Record?.Recovery;
            if (prior == null || prior.Superseded) return;
            _decision++;
            _loadedPlan = Guid.Empty;
            var retired = prior.Copy();
            retired.Superseded = true;
            retired.Revision = checked(prior.Revision + 1);
            Record.Recovery = retired;
            // An offline edit can still detach. Without authority it has no durable
            // retirement yet, so report that state and retry before any replacement.
            if (QualifiedEpoch().HasValue) Save(edit: "Retirement");
            else
            {
                Notice("Retirement");
                _failed = true;
            }
        }

        private long? QualifiedEpoch() => Available && _lastObservation?.Time == Clock && Progress >= 0 &&
            !_skewSince.HasValue && _loading == null && !_heldTransaction.HasValue ? AuthorityFor(_lastObservation) : null;

        private long? AuthorityFor(EngineerFrame f, bool openingRecording = false)
        {
            if (RecoveryAuthority == null || f == null || !f.Fresh || f.Replay != false ||
                f.SimulatorPlayback != false || !(f.Local > 0 && f.Active > 0) ||
                (f.TeamRace == true ? !(f.Team > 0) || f.Entry != f.Team + "-" + f.Number :
                    f.TeamRace != false || !(openingRecording || _startOnly || Record.Recording != null) ||
                    f.Driving != true || f.Entry != f.Active + "-" + f.Number) || string.IsNullOrWhiteSpace(f.Number) ||
                string.IsNullOrWhiteSpace(f.Event) || f.Event + "/" + f.Entry != Record.Key ||
                !f.Driving.HasValue || !f.Spectating.HasValue || !(f.Player >= 0) ||
                (f.Driving == true && (f.Spectating == true || f.Local != f.Active)) || f.SessionState != 4 || f.Generation != _generation ||
                !(f.Time >= 0 && f.Time < double.PositiveInfinity) || _store == null) return null;
            if ((openingRecording || _startOnly || Record.Recording != null) &&
                (!f.Event.StartsWith("live-", StringComparison.Ordinal) || f.Generation <= 0 ||
                 (f.DriverIndex.HasValue && f.DriverIndex != f.Player))) return null;
            var epoch = RecoveryAuthority(f);
            if (_historyEpoch.HasValue && (epoch != _historyEpoch || Admit == null))
            {
                RevokeHistory();
                return null;
            }
            return epoch > 0 ? epoch : null;
        }

        // Ordinary Follow only. Partial coverage, decisions and recovery history belong to
        // the existing checkpoint. Never move those ledgers onto a new plan identity.
        private EngineerCheckpoint NewCheckpoint(EngineerPlan original, int revision)
        {
            if (_returning || !Record.FromStart || Record.Current == null || Record.Current.Partial ||
                Record.Actual.Any(s => s.Partial) || original == null) return null;
            var zone = TimeZoneInfo.Local;
            if (zone.IsInvalidTime(original.Start) || zone.IsAmbiguousTime(original.Start)) return null;
            var start = original.Start.ToUniversalTime();
            return new EngineerCheckpoint {
                Key = Record.Key, PlanId = Guid.NewGuid(), OriginalRevision = revision,
                Original = original, Green = (Record.Actual.FirstOrDefault() ?? Record.Current).Start, StartUtc = start,
                OriginalPits = original.Schedule().Select(r => EngineerCheckpoint.Deadline(start, r)).ToList()
            };
        }

        private void CaptureSchedule()
        {
            if (FollowKey == null || Original == null || Original.Start != Forecast.Start ||
                _returning || Record.Recovery?.Superseded == true) return;
            var epoch = QualifiedEpoch();
            if (!epoch.HasValue || Admit == null) return;
            var c = Record.Recovery?.Copy() ?? NewCheckpoint(Original, ForecastRevision);
            if (c != null) CaptureRows(c, epoch.Value);
        }

        private void CaptureRows(EngineerCheckpoint c, long epoch)
        {
            // Bind before exposing even the first ordinary Follow checkpoint.
            // A projection or successor must never renew a revoked interval.
            if (!_historyEpoch.HasValue) BindHistory(epoch);
            _loadedPlan = c.PlanId;
            c.Revision = ForecastRevision;
            c.Forecast = Forecast;
            c.Index = _advanced;
            c.Rows = Runs.Select(row => {
                var r = row.Copy();
                if (!_fixedSchedule) r.PitUtc = EngineerCheckpoint.Deadline(c.StartUtc, r);
                return r;
            }).ToList();
            Record.Recovery = c;
        }

        // Runs at existing save boundaries and before explicit suspension, never on a timer.
        private void StampObservation()
        {
            var prior = Record.Recovery;
            var start = Record.Recording;
            if (start != null && _returning && (prior == null || prior.Superseded) && Clock > _savedThrough)
            {
                Record.Interruptions = new List<EngineerGap>(Record.Interruptions) {
                    new EngineerGap { WithoutPlan = true, From = _savedThrough, Until = Clock.Value,
                        StartUtc = start.Utc.AddSeconds(_savedThrough - start.At),
                        EndUtc = start.Utc.AddSeconds(Clock.Value - start.At) }
                };
                _returning = false;
            }
            if (prior == null || prior.Superseded || Clock != Record.Through ||
                !(Clock >= prior.Through && Clock - prior.Origin < 604800 && Progress >= prior.Progress)) return;
            var c = prior.Copy();
            if (_returning)
            {
                if (Clock == prior.Through) return;
                var from = prior.Utc(prior.Through);
                var until = prior.Utc(Clock.Value);
                c.Gaps = new List<EngineerGap>(prior.Gaps) {
                    new EngineerGap { From = prior.Through, Until = Clock.Value, LastDriver = prior.Driver,
                        StartUtc = from, EndUtc = until, Unverified = prior.OriginalPits.Count(t => t > from && t <= until) }
                };
                _returning = false;
                Record.FromStart = false;
                ForecastRevision = Math.Max(ForecastRevision, c.Revision) + 1;
            }
            c.Through = Clock.Value;
            c.Progress = Progress.Value;
            c.Driver = _lastObservation.Driver;
            c.DriverId = _lastObservation.Active.Value;
            Record.Recovery = c;
        }

        private void InterruptRecovery()
        {
            if ((Record?.Recording != null || Record?.Recovery?.Superseded == false) && !_returning)
            {
                if (Clock > (Record.Recording == null ? Record.Recovery.Through : _savedThrough)) Save();
                _returning = true;
            }
            _undo = null;
        }

        internal RecoveryPreview InspectRecovery(string edit = null, bool undo = false)
        {
            lock (Sync)
            {
                var c = Record?.Recovery;
                var f = _lastObservation;
                bool alignment = undo && Record?.Recording != null && _undo != null && FollowKey == null;
                if (_store == null || _store.Blocked || c == null || (!alignment && c.Gaps.Count == 0) || f == null || f.Event + "/" + f.Entry != c.Key ||
                    !(Clock >= c.Through && Clock - c.Origin < 604800) || _returning) return null;
                var p = new RecoveryPreview(_store, RecoveryAuthority, Admit) {
                    Source = c, Frame = f, Epoch = QualifiedEpoch(), Revision = ForecastRevision, Decision = _decision,
                    Operations = Ops.Revision, Visits = Record.Actual.Count, Time = Clock.Value,
                    Progress = Progress ?? -1, Now = c.Utc(Clock.Value), Undo = undo
                };
                p.Index = _fixedSchedule ? _advanced : c.Next(p.Now);
                var pit = c.Rows[p.Index].PitUtc;
                p.Pit = edit == null || !pit.HasValue ? pit : RecoveryPreview.Edit(pit.Value, edit);
                p.Following = c.Rows.ElementAtOrDefault(p.Index + 1)?.PitUtc;
                if (!Ready || _published.Active != f.Active || _published.Driving != f.Driving ||
                    _published.Local != f.Local || _published.Player != f.Player || _published.Entry != f.Entry)
                    p.Epoch = null;
                // Independent recording cannot grant solo historical recovery.
                if (f.TeamRace != true) p.Epoch = null;
                if (!p.Epoch.HasValue)
                    p.Block = "Waiting for qualified CORE 026 authority";
                else if (_failed || c.Superseded || p.Progress < c.Progress ||
                    ((Original != null || Forecast != null) && _loadedPlan != c.PlanId))
                    p.Block = "Review storage, progress and plan revisions";
                else if (Record.Current == null || _lane != false || !Equals(Read("Lane"), false) ||
                    _visit != null || _observedEntry || _visitPending)
                    p.Block = "Resolve active visit or pending measurement";
                else if (undo ? (!_fixedSchedule && !alignment) || _undo == null || !_undo.SameContext(p) ||
                    p.Pit <= p.Now || c.Audit.Last().Before <= p.Now :
                    FollowKey != null || (pit.HasValue && !(p.Pit > p.Now && (!p.Following.HasValue || p.Pit < p.Following))))
                    p.Block = undo ? "Reconciliation required" : "Enter a future UTC time before the following stop";
                if (p.Epoch.HasValue) Advise(p);
                return p;
            }
        }

        private void Advise(RecoveryPreview p)
        {
            p.Fuel = Balance;
            p.FuelSource = !p.Fuel.HasValue ? "UNKNOWN" : _inputs.Measured.HasValue ? "MEASURED" :
                _dirty ? "WORKING EST" : Ops.Assumed ? "ASSUMED EST" : _fromReport ? "DRIVER REPORT" : "EST";
            if (p.FuelSource == "DRIVER REPORT") p.ReportAge = Clock - Ops.ReportedAt;
            p.Mode = Ops.Mode;
            p.ReserveFraction = EffectiveMargin;
            p.Reserve = Operation("Reserve") as double?;
            p.Capacity = _inputs.Capacity;
            p.Burn = Ops.Mode == "SAVE" ? Economy : Ops.Mode == "PUSH" ? Push : Burn;
            p.BurnSource = !p.Burn.HasValue ? "UNKNOWN" : Ops.Mode != "NORMAL" ? Ops.Mode : (_workingBurn.HasValue || Ops.Burn.HasValue) ? "MANUAL" :
                p.Frame.Driving == false ? "PROFILE" : "INHERITED";
            p.Laps = Operation("Reach") as double?;
            double? seconds = Operation("StintRemainingSec") as double?;
            if (seconds >= 0 && seconds < 604800) p.Reach = p.Now.AddSeconds(seconds.Value);
            if (!p.Interval.HasValue) return;
            var current = p.Source.Rows[p.Index];
            var next = p.Source.Rows[p.Index + 1];
            var tank = current.FillTo ?? _inputs.Capacity;
            if (!(tank > 0 && _inputs.Capacity >= tank)) return;
            var range = StintFuelMath.Calculate(tank.Value - p.Source.Forecast.Reserve,
                next.Burn, next.Burn, next.Burn, 0, 0).Stable;
            p.FollowingLaps = range;
            p.Range = range * next.Pace + current.Loss < p.Interval.Value.TotalSeconds
                ? FollowingRange.MayExceed : FollowingRange.WithinPlan;
        }

        private bool Current(RecoveryPreview preview)
        {
            string edit = preview.Pit.HasValue && preview.Pit != preview.Source.Rows[preview.Index].PitUtc
                ? RecoveryPreview.Z(preview.Pit) : null;
            var check = preview.Start == null ? InspectRecovery(edit, preview.Undo) : InspectStart(edit);
            return preview.Block == null && preview.SameDecision(check);
        }

        // Queue the acknowledged decision. Publish only after a verified receipt.
        internal bool RequestRecovery(RecoveryPreview p, bool acknowledged)
        {
            lock (Sync)
            {
                if (p == null || p.Start != null || !acknowledged || _ending || Admit == null || Record?.Recovery == null ||
                    !p.IssuedFor(_store) || p.Source?.Key != Record.Key || _store.Blocked) return false;
                // The audit is historical evidence, never a substitute acknowledgement.
                if (p.Submitted || Record.Recovery.Audit.Any(a => a.Request == p.Request))
                {
                    RecoveryMessage = "Duplicate request refused · review again";
                    return false;
                }
                if (_committing || !_tail.IsCompleted || !Current(p)) return false;
                var c = p.Source.Copy();
                var last = c.Audit.LastOrDefault();
                var action = new RecoveryAction {
                    Request = p.Request, At = Clock.Value, Progress = Progress.Value, Epoch = p.Epoch.Value,
                    Driver = p.Frame.Active.Value, Operator = p.Frame.Local.Value, Generation = p.Frame.Generation,
                    Driving = p.Frame.Driving.Value, Revision = Math.Max(ForecastRevision, c.Revision) + 1,
                    Visits = Record.Actual.Count, Index = p.Index, PreviousIndex = c.Index, Undo = p.Undo,
                    Before = c.Rows[p.Index].PitUtc, After = p.Undo ? last.Before : p.Pit
                };
                c.Audit = new List<RecoveryAction>(c.Audit) { action };
                c.Revision = action.Revision;
                c.Index = p.Undo ? last.PreviousIndex : p.Index;
                c.Rows = c.Rows.Select(r => r.Copy()).ToList();
                c.Rows[p.Index].PitUtc = action.After;
                c.Through = action.At;
                c.Progress = action.Progress;
                c.DriverId = action.Driver;
                c.Driver = p.Frame.Driver;
                var snapshot = Record.Snapshot();
                snapshot.Recovery = c;
                _committing = true;
                RecoveryMessage = "Saving recovery decision…";
                p.Submitted = true;
                snapshot.Proposal = p.Proposal;
                snapshot.Transaction = p.Request;
                QueueWrite(snapshot, null, p.Epoch, p.Undo ? "Undo" : "Apply", p.Freeze());
                return true;
            }
        }

        private bool _recoveredForecast;
        private void ForgetRecoveryPlan()
        {
            _loadedPlan = Guid.Empty;
            _followingEpoch = null;
            _undo = null;
            if (!_recoveredForecast) return;
            _recoveredForecast = false;
            ClearFollowContext();
            Forecast = Original = null;
            Runs = new List<EngineerRun>();
            _originalOffsetSec = null;
            ForecastRevision++;
            Drift = "Recovery withdrawn · review original";
        }

        private void PublishRecovery(EngineerCheckpoint c, RecoveryPreview p)
        {
            BindHistory(p.Epoch);
            _recoveredForecast = true;
            var action = c.Audit.Last();
            Record.Recovery = c;
            _loadedPlan = c.PlanId;
            Original = c.Original;
            Forecast = c.Forecast;
            ForecastRevision = c.Revision;
            ClearFollowContext();
            _fixedSchedule = !p.Undo && p.Start == null;
            _followingEpoch = _fixedSchedule ? p.Epoch : null;
            FollowKey = _fixedSchedule ? c.Key : null;
            _advanced = p.Undo && Record.Recording == null ? 0 : c.Index;
            _anchorVisits = action.Visits;
            Runs = c.Rows.Select(r => r.Copy()).ToList();
            if (_fixedSchedule) FixedStatus();
            else Drift = "DETACHED / PARTIAL HISTORY";
            _undo = p.Undo || (p.Start != null && action.Before == action.After) ? null : new RecoveryPreview(_store, RecoveryAuthority, Admit) {
                Source = c, Epoch = p.Epoch, Frame = p.Frame, Revision = c.Revision, Time = action.At, Decision = _decision,
                Operations = p.Operations, Visits = action.Visits, Progress = action.Progress,
                Index = c.Index, Pit = action.After, Undo = true
            };
            RecoveryMessage = Drift;
        }

        private void FixedStatus()
        {
            _completed = Record.Actual.Count;
            _inLane = Record.Current == null;
            _fixed = LockedRuns;
            _originalOffsetSec = (Runs[_advanced].PitUtc - Record.Recovery.OriginalPits.ElementAtOrDefault(_advanced))?.TotalSeconds;
            Drift = "FOLLOWING / PARTIAL HISTORY" + (TimingHeld ? " · Service pending" :
                Runs[_advanced].PitUtc.HasValue ? " · Next pit " + RecoveryPreview.Z(Runs[_advanced].PitUtc) : " · END OF PLAN");
        }

        private void FixedBoundary()
        {
            _undo = null;
            if (!_followingEpoch.HasValue || QualifiedEpoch() != _followingEpoch) { Detach(); return; }
            Runs = Runs.Select(r => r.Copy()).ToList();
            var last = Record.Actual.LastOrDefault();
            if (last?.Decision != null && Record.Actual.Count > _anchorVisits)
                Runs[last.Decision.Run - 1].Status = last.Decision.Choice;
            ForecastRevision++;
            FixedStatus();
            CaptureSchedule();
        }
    }
}
