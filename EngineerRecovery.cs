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
        public string LastDriver;
        [JsonIgnore] public string Summary => "DATA GAP   " + StartUtc.ToString("dd MMM HHmm'Z'") + " – " +
            EndUtc.ToString("dd MMM HHmm'Z'") + "   ·   " + EngineerSession.Duration(Until - From) +
            "   ·   " + Unverified + " planned stops unverified";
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
        [JsonRequired] public double Green, Through, Progress;
        public string Driver;
        public bool Superseded;
        [JsonRequired] public DateTime StartUtc;
        [JsonRequired] public EngineerPlan Original, Forecast;
        [JsonRequired] public List<EngineerRun> Rows;
        [JsonRequired] public List<DateTime?> OriginalPits;
        [JsonRequired] public List<EngineerGap> Gaps = new List<EngineerGap>();
        [JsonRequired] public List<RecoveryAction> Audit = new List<RecoveryAction>();

        internal EngineerCheckpoint Copy() => (EngineerCheckpoint)MemberwiseClone();
        internal DateTime Utc(double time) => StartUtc.AddSeconds(time - Green);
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
                DriverId > 0 && Green >= 0 && Through >= Green && Through <= record.Through &&
                Through - Green < 604800 && Progress >= 0 && Progress < double.PositiveInfinity &&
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
            double last = Green;
            foreach (var gap in Gaps)
            {
                EngineerPlan.Require(gap.From >= last && gap.Until > gap.From && gap.Until <= Through &&
                    gap.StartUtc == Utc(gap.From) && gap.EndUtc == Utc(gap.Until) &&
                    gap.Unverified == OriginalPits.Count(t => t > gap.StartUtc && t <= gap.EndUtc), "Invalid coverage.");
                last = gap.Until;
            }
            var requests = new HashSet<Guid>();
            int revision = 0;
            foreach (var a in Audit)
            {
                EngineerPlan.Require(a.Request != Guid.Empty && requests.Add(a.Request) && a.Revision > revision &&
                    a.Revision <= Revision && a.At >= Green && a.At <= Through && a.Index >= 0 && a.Index < Rows.Count &&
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
            Request, Source.PlanId, Source.Revision, Forecast = Revision, Operations, Visits, Index, Decision,
            Epoch, Progress, Time, Now, Pit, Following, Reach, Fuel, Burn, Laps, Reserve, Capacity, FollowingLaps,
            ReserveFraction, FuelSource, BurnSource, Mode, ReportAge, Range, Undo
        });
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
        internal bool SameContext(RecoveryPreview other) => other != null && Source == other.Source &&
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
        internal Func<EngineerFrame, long?> RecoveryAuthority { private get; set; }
        private bool _returning, _fixedSchedule, _committing;
        private int _decision;
        private Guid _loadedPlan;
        private long? _followingEpoch;
        private int _anchorVisits, _saveVersion;
        private RecoveryPreview _undo;
        internal string RecoveryMessage { get; private set; }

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
            if (QualifiedEpoch().HasValue) Save();
            else _failed = true;
        }

        private long? QualifiedEpoch() => Available && _lastObservation?.Time == Clock && Progress >= 0 &&
            !_skewSince.HasValue && _loading == null ? AuthorityFor(_lastObservation) : null;

        private long? AuthorityFor(EngineerFrame f)
        {
            if (RecoveryAuthority == null || f == null || !f.Fresh || f.Replay != false ||
                f.SimulatorPlayback != false || f.TeamRace != true || !(f.Team > 0 && f.Local > 0 && f.Active > 0) ||
                f.Entry != f.Team + "-" + f.Number || string.IsNullOrWhiteSpace(f.Number) ||
                string.IsNullOrWhiteSpace(f.Event) || f.Event + "/" + f.Entry != Record.Key ||
                !f.Driving.HasValue || !f.Spectating.HasValue || !(f.Player >= 0) ||
                (f.Driving == true && (f.Spectating == true || f.Local != f.Active)) || f.SessionState != 4 || f.Generation != _generation ||
                !(f.Time >= 0 && f.Time < double.PositiveInfinity) || _store == null) return null;
            var epoch = RecoveryAuthority(f);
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
                !QualifiedEpoch().HasValue || _returning || Record.Recovery?.Superseded == true) return;
            var c = Record.Recovery?.Copy() ?? NewCheckpoint(Original, ForecastRevision);
            if (c != null) CaptureRows(c);
        }

        private void CaptureRows(EngineerCheckpoint c)
        {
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
            if (prior == null || prior.Superseded || Clock != Record.Through ||
                !(Clock >= prior.Through && Clock - prior.Green < 604800 && Progress >= prior.Progress)) return;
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
            if (Record?.Recovery != null && !Record.Recovery.Superseded && !_returning)
            {
                if (Clock > Record.Recovery.Through) Save();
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
                if (_store == null || _store.Blocked || c == null || c.Gaps.Count == 0 || f == null || f.Event + "/" + f.Entry != c.Key ||
                    !(Clock >= c.Through && Clock - c.Green < 604800) || _returning) return null;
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
                if (!p.Epoch.HasValue)
                    p.Block = "Waiting for qualified CORE 026 authority";
                else if (_failed || c.Superseded || p.Progress < c.Progress ||
                    ((Original != null || Forecast != null) && _loadedPlan != c.PlanId))
                    p.Block = "Review storage, progress and plan revisions";
                else if (Record.Current == null || _lane != false || !Equals(Read("Lane"), false) ||
                    _visit != null || _observedEntry || _visitPending)
                    p.Block = "Resolve active visit or pending measurement";
                else if (undo ? !_fixedSchedule || _undo == null || !_undo.SameContext(p) ||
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
            var check = InspectRecovery(preview.Pit.HasValue && preview.Pit != preview.Source.Rows[preview.Index].PitUtc
                ? RecoveryPreview.Z(preview.Pit) : null, preview.Undo);
            return preview.Block == null && preview.SameDecision(check);
        }

        // Queue the acknowledged decision. Publish only after a verified receipt.
        internal bool RequestRecovery(RecoveryPreview p, bool acknowledged)
        {
            lock (Sync)
            {
                if (p == null || !acknowledged || _ending || Admit == null || Record?.Recovery == null ||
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

        private void PublishRecovery(EngineerCheckpoint c, RecoveryPreview p)
        {
            var action = c.Audit.Last();
            Record.Recovery = c;
            _loadedPlan = c.PlanId;
            Original = c.Original;
            Forecast = c.Forecast;
            ForecastRevision = c.Revision;
            ClearFollowContext();
            _fixedSchedule = !p.Undo;
            _followingEpoch = p.Undo ? null : p.Epoch;
            FollowKey = p.Undo ? null : c.Key;
            _advanced = p.Undo ? 0 : c.Index;
            _anchorVisits = action.Visits;
            Runs = c.Rows.Select(r => r.Copy()).ToList();
            if (_fixedSchedule) FixedStatus();
            else Drift = "DETACHED / PARTIAL HISTORY";
            _undo = p.Undo ? null : new RecoveryPreview(_store, RecoveryAuthority, Admit) {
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
