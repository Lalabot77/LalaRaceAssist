using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace LaunchPlugin
{
    // Synthetic admission boundary only. No host provider is installed.
    internal interface IEngineerAdmission : IDisposable
    {
        bool TryTake(EngineerWrite prepared);
    }

    // The caller can submit only the original, locally issued operation.
    // Imported audit IDs and proposals for another store are never transferable.
    internal sealed class EngineerOperation
    {
        internal readonly Guid Id = Guid.NewGuid();
        internal readonly EngineerStore Store;
        internal EngineerOperation(EngineerStore store) { Store = store; }
    }

    internal sealed class EngineerWrite
    {
        internal readonly Guid Operation;
        internal readonly EngineerFrame Origin;
        internal readonly long? Epoch;
        internal readonly string Destination, Payload, Kind;
        internal EngineerWrite(Guid operation, EngineerFrame origin, long? epoch, string destination, string payload, string kind)
        {
            Operation = operation;
            Origin = origin;
            Epoch = epoch;
            Destination = destination;
            Payload = payload;
            Kind = kind;
        }
    }

    internal sealed partial class EngineerStore
    {
        private readonly string _normal, _key;
        private string _path;
        internal string Destination { get; private set; }
        internal bool StartOnly { get; private set; }
        internal string Previous { get; private set; }
        private bool Independent => _path != _normal;
        private volatile bool _blocked = true;
        internal bool Blocked => _blocked;

        internal EngineerStore(string folder, string key)
        {
            _key = key;
            using (var sha = SHA256.Create())
                _normal = Path.Combine(folder, BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(key))).Replace("-", "") + ".json");
            SelectPath(false);
        }

        private void SelectPath(bool independent)
        {
            _path = independent ? Path.ChangeExtension(_normal, ".start.json") : _normal;
            Destination = Hash(_key + "\n" + Path.GetFullPath(_path));
        }

        // Both slots share the original two leases. Never infer absence from
        // File.Exists (which hides access errors), or choose a slot by date.
        private bool HasFiles(string file, string pattern) =>
            Directory.EnumerateFileSystemEntries(Path.GetDirectoryName(file),
                Path.GetFileNameWithoutExtension(_normal) + pattern).Any();

        private bool HasIndependent() => HasFiles(_normal, ".start.*") || HasFiles(_proofPath, ".start.*");

        private string IsolatePrevious()
        {
            // Only a single unmarked legacy primary can be quarantined alongside
            // START. Any receipt, proof, hold, backup or unresolved write fences it.
            Require(!HasFiles(_proofPath, ".head") && !HasFiles(_proofPath, ".head.next") &&
                !HasFiles(_proofPath, ".head.hold") && !HasFiles(_normal, ".json.journal") &&
                !HasFiles(_normal, ".json.tmp") && !HasFiles(_normal, ".json.bak"));
            if (!HasFiles(_normal, ".json")) return null;
            var bytes = File.ReadAllBytes(_normal);
            var old = Decode(bytes, _key);
            Require(old.Transaction == Guid.Empty && old.Recording == null && old.Recovery == null && !old.ProtectedReserve);
            return Hash(bytes);
        }

        private void CheckSeparation()
        {
            if (Independent) Require(IsolatePrevious() == Previous);
            else Require(!HasIndependent());
        }

        private static string Hash(string text) => Hash(Encoding.UTF8.GetBytes(text));
        private static string Hash(byte[] bytes)
        {
            if (bytes == null) return null;
            using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(bytes));
        }

        private static EngineerEvent Decode(byte[] bytes, string key)
        {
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
            doc.ProtectedReserve |= doc.PitReservePercent.HasValue;
            if (doc.Checksum() != doc.RecoveryChecksum) throw new InvalidDataException("Recovery data changed.");
            Require(doc.Recording != null || doc.Interruptions == null);
            doc.Recording?.Validate(doc);
            doc.Recovery?.Validate(doc);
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

        // A terminal record names its pending record by chain hash. An unmatched
        // pending record may already have consumed authority, even on first creation.
        private sealed class Pending
        {
            public Guid Id;
            public string Destination, Kind, Before, Backup, After, Subject, Acknowledgement;
            public long? Epoch;
            public int Operations;
            public Guid? PriorPlan, Plan;
            public int? PriorRevision, Revision;
            public bool Retired;
        }

        private const string PendingTag = "P ", Committed = "C", Refused = "R", Failed = "F";
        private readonly HashSet<Guid> _spent = new HashSet<Guid>();
        private readonly HashSet<Guid> _plans = new HashSet<Guid>();
        private string _primary, _backup, _chain;
        private readonly MemoryStream _journal = new MemoryStream();
        private readonly byte[] _buffer = new byte[16384];
        private EngineerEvent _head;
        private static readonly Encoding Utf8 = new UTF8Encoding(false, true);

        private FileStream Own()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            try { return new FileStream(_normal + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None); }
            catch (IOException e) { throw new IOException("Event storage busy or unavailable.", e); }
        }

        // File.Exists also returns false on access errors. Only actual absence counts.
        private byte[] Bytes(string suffix)
        {
            try { return File.ReadAllBytes(_path + suffix); }
            catch (FileNotFoundException) { return null; }
        }

        private static void Require(bool valid)
        {
            if (!valid) throw new InvalidDataException("Event reconciliation required.");
        }

        private void Verify(string primary, string backup, string temporary)
        {
            if (Independent) CheckSeparation();
            Require(Hash(Bytes("")) == primary && Hash(Bytes(".bak")) == backup &&
                Hash(Bytes(".tmp")) == temporary);
            Require(JournalMatches());
            CheckProof();
        }

        // Compare the whole chain against the verified cold read without
        // allocating another copy of the growing journal for every probe.
        private bool JournalMatches()
        {
            try
            {
                using (var file = File.OpenRead(_path + ".journal"))
                {
                    if (_journal.Length == 0 || file.Length != _journal.Length) return false;
                    var expected = _journal.GetBuffer();
                    int offset = 0, count;
                    while ((count = file.Read(_buffer, 0, _buffer.Length)) > 0)
                    {
                        for (int i = 0; i < count; i++)
                            if (_buffer[i] != expected[offset++]) return false;
                    }
                    return offset == _journal.Length;
                }
            }
            catch (FileNotFoundException) { return _journal.Length == 0; }
        }

        private string Chain(string value) => Hash((_chain ?? "Engineer/1/" + Destination) + "\n" + value);

        private void Append(string value)
        {
            string next = Chain(value);
            string line = next + " " + value + "\n";
            var bytes = Utf8.GetBytes(line);
            using (var file = new FileStream(_path + ".journal", _journal.Length == 0 ? FileMode.CreateNew : FileMode.Open,
                FileAccess.Write, FileShare.None))
            {
                Require(file.Length == _journal.Length);
                file.Position = file.Length;
                file.Write(bytes, 0, bytes.Length);
                file.Flush(true);
            }
            _journal.Write(bytes, 0, bytes.Length);
            _chain = next;
        }

        private Guid _creation;
        private Pending Replay(string journal, out Pending last)
        {
            last = null;
            Pending open = null;
            bool failed = false;
            long length = 0;
            _sequence = 0;
            _creation = Guid.Empty;
            _pendingMatched = false;
            _latest = null;
            _outcome = null;
            if (journal == null) return null;
            Require(journal.Length > 0 && journal.EndsWith("\n", StringComparison.Ordinal));
            foreach (var line in journal.Substring(0, journal.Length - 1).Split('\n'))
            {
                Require(line.Length > 45 && line[44] == ' ');
                length += Utf8.GetByteCount(line) + 1;
                string value = line.Substring(45);
                Require(!failed || value == Committed);
                failed = false;
                string digest = Chain(value);
                Require(digest == line.Substring(0,44));
                if (open == null)
                {
                    Require(value.StartsWith(PendingTag, StringComparison.Ordinal));
                    open = JsonConvert.DeserializeObject<Pending>(value.Substring(2));
                    Require(open != null && open.Destination == Destination && open.Id != Guid.Empty &&
                        _spent.Add(open.Id) && open.After != null && open.After != open.Before &&
                        value == PendingTag + JsonConvert.SerializeObject(open));
                    if (Independent)
                        Require((_creation == Guid.Empty) == (open.Kind == "Start") && open.Epoch > 0 &&
                            (open.Kind != "Start" || (open.Acknowledgement != null && open.Before == null && open.Backup == null)));
                    else Require(open.Kind != "Start");
                    ObservePending(open, length, digest);
                    if (_chain == null)
                    {
                        _primary = open.Before;
                        _backup = open.Backup;
                        if (open.PriorPlan.HasValue) _plans.Add(open.PriorPlan.Value);
                    }
                    Require(open.Before == _primary && open.Backup == _backup &&
                        (last == null || (last.Plan == open.PriorPlan && last.Revision == open.PriorRevision)));
                    if (open.Plan.HasValue && open.Plan != open.PriorPlan) Require(!_plans.Contains(open.Plan.Value));
                }
                else
                {
                    Require(value == Committed || value == Refused || value == Failed);
                    _outcome = value;
                    if (value == Committed)
                    {
                        _backup = _primary;
                        _primary = open.After;
                        if (open.Kind == "Start") _creation = open.Id;
                        last = open;
                        if (open.Plan.HasValue) _plans.Add(open.Plan.Value);
                    }
                    if (value == Failed) failed = true;
                    else open = null;
                }
                _chain = digest;
            }
            return open;
        }

        // A working edit or anchor break can advance this revision without
        // confirming anything. Neither can erase an earlier report or its origin.
        private static void PreserveOperations(EngineerEvent old, EngineerEvent next)
        {
            var prior = old.Operations;
            var current = next.Operations;
            Require(current.Revision >= prior.Revision &&
                (!prior.ReportedAt.HasValue || current.ReportedAt >= prior.ReportedAt) &&
                (!prior.ConfirmationProgress.HasValue || current.ConfirmationProgress.HasValue) &&
                (!prior.Burn.HasValue || current.Burn.HasValue) &&
                (!old.ProtectedReserve || next.ProtectedReserve));
            if (current.Revision != prior.Revision) return;

            // Measurement can move or clear Anchor/AtProgress and end an
            // assumption. Starting one, changing intent or reporting requires a commit.
            Require(current.Quantity == prior.Quantity && current.ReportedAt == prior.ReportedAt &&
                current.ConfirmationProgress == prior.ConfirmationProgress &&
                current.ConfirmationLap == prior.ConfirmationLap && current.Burn == prior.Burn &&
                (!current.Assumed || prior.Assumed) && current.Mode == prior.Mode &&
                current.Compound == prior.Compound && current.Previous == prior.Previous &&
                current.Max == prior.Max && current.Add == prior.Add &&
                current.TearOff == prior.TearOff && current.Repair == prior.Repair &&
                old.ProtectedReserve == next.ProtectedReserve && old.PitReservePercent == next.PitReservePercent);
        }

        private static void PreserveDecision(EngineerServiceDecision prior, EngineerServiceDecision current)
        {
            if (prior == null) return;
            Require(current != null && current.Revision >= prior.Revision &&
                current.Run == prior.Run && current.Request == prior.Request &&
                (!prior.WasAssumed || current.WasAssumed));
            // A provisional box assessment can resolve on a later forecast revision.
            // Operator corrections retain the original basis and visit assignment.
            if (current.Revision != prior.Revision)
            {
                Require(prior.Choice == "Pending" || current.Basis == prior.Basis);
                return;
            }
            Require(current.Basis == prior.Basis && current.Choice == prior.Choice &&
                current.WasAssumed == prior.WasAssumed && current.Fuel == prior.Fuel &&
                current.Tyres == prior.Tyres && current.ReportedLitres == prior.ReportedLitres);
        }

        // Legacy backups can have evidence absent from a rolled-back primary.
        // Never adopt a different lineage without a journaled retirement.
        private static void Preserved(EngineerEvent old, EngineerEvent next, bool successor)
        {
            if (old == null) return;
            Require(next != null && next.Through >= old.Through &&
                next.Actual.Count >= old.Actual.Count && next.Drivers.Count >= old.Drivers.Count);
            PreserveOperations(old, next);
            if (old.Recording != null || next.Recording != null)
                Require(JsonConvert.SerializeObject(old.Recording) == JsonConvert.SerializeObject(next.Recording));
            if (old.Interruptions != null)
                Require(next.Interruptions != null && JsonConvert.SerializeObject(next.Interruptions.Take(old.Interruptions.Count)) ==
                    JsonConvert.SerializeObject(old.Interruptions));
            for (int i = 0; i < old.Drivers.Count; i++)
            {
                var driver = old.Drivers[i];
                var retained = next.Drivers[i];
                Require(driver.User == retained.User && driver.At == retained.At && driver.Name == retained.Name);
            }
            for (int i = 0; i < old.Actual.Count; i++)
            {
                var stint = old.Actual[i];
                var retained = next.Actual[i];
                Require(stint.Start == retained.Start && stint.End == retained.End && stint.User == retained.User &&
                    (!stint.DriverChanged || retained.DriverChanged) && stint.Pace.SequenceEqual(retained.Pace) &&
                    (!stint.LaneSeconds.HasValue || (stint.LaneSeconds == retained.LaneSeconds &&
                        stint.RefuelObserved == retained.RefuelObserved)) &&
                    (stint.FuelResult == EngineerFuelResult.Unknown || (stint.FuelResult == retained.FuelResult &&
                        stint.FuelDriver == retained.FuelDriver && stint.ActualFuelAdded == retained.ActualFuelAdded)));
                PreserveDecision(stint.Decision, retained.Decision);
            }
            var prior = old.Recovery;
            if (prior == null) return;
            var current = next.Recovery;
            Require(current != null && current.Revision >= prior.Revision);
            if (successor)
            {
                Require(prior.Superseded && prior.Audit.Count == 0 && prior.Gaps.Count == 0 &&
                    current.PlanId != prior.PlanId && current.OriginalRevision > prior.Revision && !current.Superseded);
                return;
            }
            Require(current.PlanId == prior.PlanId && (!prior.Superseded || current.Superseded) &&
                current.OriginalRevision == prior.OriginalRevision &&
                JsonConvert.SerializeObject(prior.Original) == JsonConvert.SerializeObject(current.Original) &&
                current.Through >= prior.Through && current.Progress >= prior.Progress &&
                JsonConvert.SerializeObject(current.Audit.Take(prior.Audit.Count)) == JsonConvert.SerializeObject(prior.Audit) &&
                JsonConvert.SerializeObject(current.Gaps.Take(prior.Gaps.Count)) == JsonConvert.SerializeObject(prior.Gaps));
        }

        internal EngineerEvent Read(string key, bool firstUse = false, string legacyProof = null,
            Func<bool> current = null, bool offerStart = false)
        {
            Stop();
            SelectPath(false);
            StartOnly = false;
            Previous = null;
            Require(key == _key);
            using (OwnContinuity())
            using (Own())
            {
                bool separate = HasIndependent();
#if ENGINEER_FIXTURE
                offerStart &= !SyntheticStart;
#endif
                if (separate || (offerStart && !firstUse && legacyProof == null &&
                    ProofBytes() == null && ProofBytes(".next") == null && ProofBytes(".hold") == null && !HasFiles(_normal, ".json.journal") &&
                    !HasFiles(_normal, ".json.bak") && !HasFiles(_normal, ".json.tmp")))
                {
                    Previous = IsolatePrevious();
                    SelectPath(true);
                    _proofPath = Path.ChangeExtension(_proofPath, ".start.head");
                }
                ReadProof();
                _spent.Clear();
                _plans.Clear();
                _chain = _primary = _backup = null;
                var primary = Bytes("");
                var backup = Bytes(".bak");
                var journal = Bytes(".journal");
                _journal.SetLength(0);
                if (journal != null) _journal.Write(journal, 0, journal.Length);
                if (_proof != null && _proof.Length > _journal.Length)
                {
                    Hold = "Historical restoration detected";
                    throw new InvalidDataException(Hold);
                }
                var open = Replay(journal == null ? null : Utf8.GetString(journal), out var last);
                Require(Bytes(".tmp") == null);
                var doc = primary == null ? null : Decode(primary, key);
                var prior = backup == null ? null : Decode(backup, key);
                if (open != null)
                {
                    // A prepared receipt alone cannot prove a physical effect.
                    Require(doc?.Transaction == open.Id && Hash(primary) == open.After && Hash(backup) == open.Before);
                    if (open.Kind == "Start") _creation = open.Id;
                    last = open;
                    _primary = open.After;
                    _backup = open.Before;
                }
                if (last == null)
                {
                    Require((doc == null ? backup == null : doc.Transaction == Guid.Empty) &&
                        (prior == null || prior.Transaction == Guid.Empty));
                    if (journal == null) { _primary = Hash(primary); _backup = Hash(backup); }
                }
                else
                {
                    Require(doc?.Transaction == last.Id && doc.Operations.Revision == last.Operations &&
                        doc.Recovery?.PlanId == last.Plan && doc.Recovery?.Revision == last.Revision &&
                        (doc.Recovery?.Superseded == true) == last.Retired && prior?.Recovery?.PlanId == last.PriorPlan &&
                        prior?.Recovery?.Revision == last.PriorRevision);
                }
                Require(doc == null || Independent == (doc.Recording != null));
                if (Independent && doc != null)
                    Require(doc.Recording.Previous == Previous && doc.Recording.Id == _creation);
                if (last?.Kind == "Start")
                    Require(last.Acknowledgement != null && last.Id == doc.Recording.Id && last.Epoch == doc.Recording.Epoch);
                else if (last?.Acknowledgement != null)
                {
                    var receipt = doc.Recovery?.Audit.LastOrDefault();
                    Require(receipt?.Request == last.Id && receipt.Epoch == last.Epoch &&
                        receipt.Undo == (last.Kind == "Undo"));
                }
                Require(_primary == Hash(primary) && _backup == Hash(backup));
                Preserved(prior, doc, last?.Kind == "Successor");
                if (doc?.Recovery != null)
                {
                    _plans.Add(doc.Recovery.PlanId);
                    foreach (var action in doc.Recovery.Audit) _spent.Add(action.Request);
                }
                if (current != null) Require(current());
                CheckSeparation();
                bool finalise = InspectContinuity(Independent ? !separate && offerStart : firstUse, legacyProof, primary, backup);
                StartOnly = Independent && doc == null;
                if (StartOnly) Require(offerStart && (!separate || _outcome == Refused));
                if (open != null || finalise)
                {
                    Require(finalise);
                    Verify(_primary, _backup, null);
                    if (current != null) Require(current());
                    if (open != null)
                    {
                        Append(Committed);
                        Verify(_primary, _backup, null);
                    }
                    Advance(Committed, _latest);
                    Verify(_primary, _backup, null);
                }
                Hold = null;
                _head = doc;
                _blocked = false;
                // The writer's predecessor must never alias mutable session history.
                return primary == null ? new EngineerEvent { Key = key } : Decode(primary, key);
            }
        }

        private Pending Describe(EngineerEvent doc, EngineerCheckpoint retired, EngineerFrame origin, long? epoch,
            string acknowledgement, string payload, string kind)
        {
            var prior = _head?.Recovery;
            var next = doc.Recovery;
            Preserved(_head, doc, retired != null);
            if (retired != null)
                Require(prior?.Superseded == true && prior.PlanId == retired.PlanId && prior.Revision == retired.Revision);
            Require(Independent == (doc.Recording != null) && StartOnly == (kind == "Start"));
            if (Independent)
            {
                Require(epoch > 0 && origin != null && Previous == doc.Recording.Previous);
                if (StartOnly)
                    Require(_head == null && acknowledgement != null && doc.Recording.Id == doc.Transaction &&
                        doc.Recording.Epoch == epoch && doc.Recording.Driver == origin.Active &&
                        doc.Recording.Operator == origin.Local && doc.Recording.Generation == origin.Generation);
            }
            if (next != null && next.PlanId != prior?.PlanId) Require(!_plans.Contains(next.PlanId));
            int added = (next?.Audit.Count ?? 0) - (prior?.Audit.Count ?? 0);
            Require(acknowledgement == null || (StartOnly && next == null) ? added == 0 :
                added == 1 && next.Audit.Last().Request == doc.Transaction && next.Audit.Last().Epoch == epoch);
            if (doc.ProtectedReserve || next != null) Require(epoch > 0 && origin != null);
            if (kind == "Save" || kind == "Checkpoint")
            {
                if (doc.ProtectedReserve && (_head?.ProtectedReserve != true ||
                    doc.PitReservePercent != _head.PitReservePercent))
                    kind = doc.PitReservePercent.HasValue ? "Override" : "Reset";
                else if (doc.Operations.ReportedAt.HasValue && (doc.Operations.ReportedAt != _head?.Operations.ReportedAt ||
                    doc.Operations.Quantity != _head?.Operations.Quantity))
                    kind = "Report";
            }
            return new Pending {
                Id = doc.Transaction, Destination = Destination, Kind = kind,
                Before = _primary, Backup = _backup, After = payload, Epoch = epoch,
                Subject = origin == null ? null : Hash(JsonConvert.SerializeObject(new {
                    origin.Event, origin.Entry, origin.Generation, origin.Local, origin.Active, origin.Player,
                    origin.Driving, origin.Spectating, origin.Time, origin.Received })),
                Operations = doc.Operations.Revision, PriorPlan = prior?.PlanId, PriorRevision = prior?.Revision,
                Plan = next?.PlanId, Revision = next?.Revision, Retired = next?.Superseded == true,
                Acknowledgement = acknowledgement == null ? null : Hash(acknowledgement)
            };
        }

        // The supplied callback enters the owner monitor only for the final
        // validation and admission. Neither monitor follows the reservation out.
        internal bool Write(EngineerEvent snapshot, EngineerCheckpoint retired, EngineerFrame origin, long? epoch,
            string acknowledgement, string kind, Func<EngineerWrite, IEngineerAdmission> admit,
            Func<bool> current = null)
        {
            Require(!Blocked && epoch.HasValue == (admit != null));
            using (OwnContinuity())
            using (Own())
            {
                if (!Independent) CheckSeparation();
                Verify(_primary, _backup, null);
                Require(snapshot.Proposal?.Store == this && snapshot.Proposal.Id == snapshot.Transaction &&
                    snapshot.Transaction != Guid.Empty && _spent.Add(snapshot.Transaction));
                Require(origin == null || origin.Event + "/" + origin.Entry == _key);
                if (current != null) Require(current());
                byte[] bytes = Utf8.GetBytes(snapshot.Encode());
                var doc = Decode(bytes, _key);
                string payload = Hash(bytes);
                var pending = Describe(doc, retired, origin, epoch, acknowledgement, payload, kind);
                var prepared = new EngineerWrite(doc.Transaction, origin, epoch, Destination, payload, pending.Kind);
                using (var file = new FileStream(_path + ".tmp", FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    file.Write(bytes, 0, bytes.Length);
                    file.Flush(true);
                }
                Verify(_primary, _backup, payload);
                Append(PendingTag + JsonConvert.SerializeObject(pending));
                Verify(_primary, _backup, payload);
                _sequence = checked(_sequence + 1);
                Advance("P", pending);
                Verify(_primary, _backup, payload);
                using (var admission = admit?.Invoke(prepared))
                {
                    if (admit != null ? admission == null : current != null && !current())
                    {
                        Verify(_primary, _backup, payload);
                        Append(Refused);
                        Verify(_primary, _backup, payload);
                        Advance(Refused, pending);
                        Verify(_primary, _backup, payload);
                        File.Delete(_path + ".tmp"); // only our positively refused preparation
                        Hold = null;
                        return false;
                    }
                    try
                    {
                        if (admission != null) Require(admission.TryTake(prepared));
                        Verify(_primary, _backup, payload);
                        if (_primary == null) File.Move(_path + ".tmp", _path);
                        else File.Replace(_path + ".tmp", _path, _path + ".bak");
                        Verify(payload, _primary, null);
                    }
                    catch
                    {
                        // Even a thrown Replace may have installed the new primary.
                        // Leave the pending record intact if the journal itself changed.
                        CheckProof();
                        if (JournalMatches()) Append(Failed);
                        throw;
                    }
                    Append(Committed);
                    Verify(payload, _primary, null);
                    _backup = _primary;
                    _primary = payload;
                    Advance(Committed, pending);
                    Verify(_primary, _backup, null);
                    Hold = null;
                    StartOnly = false;
                    _head = doc;
                    if (doc?.Recovery != null) _plans.Add(doc.Recovery.PlanId);
                    return true;
                }
            }
        }

        internal void Stop() { _blocked = true; }
    }
}
