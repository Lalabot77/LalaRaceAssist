using System;
using System.IO;
using Newtonsoft.Json;

namespace LaunchPlugin
{
    internal sealed partial class EngineerStore
    {
        // One latest state per event/entry. The full journal remains the spent-ID ledger.
        private sealed class Continuity
        {
            public int Version = 1;
            public string Station, Destination, Previous, Chain, Outcome, Primary, Backup;
            public Guid Lineage;
            public long Sequence, Length;
            public Pending Operation;
        }

        private string _proofPath, _station, _proofHash;
        private Continuity _proof;
        private long _sequence;
        private Pending _latest;
        private string _outcome;
        internal string Hold { get; private set; }

        internal static bool CanStart(EngineerFrame f) =>
            f.Fresh && f.Replay == false && f.SimulatorPlayback == false &&
            f.SessionState >= 1 && f.SessionState <= 3 && f.Time >= 0 && f.Player >= 0 && f.Active > 0 &&
            (f.TeamRace == true ? f.Team > 0 : f.TeamRace == false) &&
            !string.IsNullOrWhiteSpace(f.Number) && f.Entry == (f.TeamRace.Value ? f.Team : f.Active) + "-" + f.Number &&
            f.Event != null && f.Event.StartsWith("live-", StringComparison.Ordinal);

#if ENGINEER_FIXTURE
        // Standalone regression executables never touch the installed user's store.
        internal static bool SyntheticStart = true;
#endif
        private FileStream OwnContinuity()
        {
            Hold = "Continuity evidence unavailable";
            var folder = Path.GetDirectoryName(Path.GetFullPath(_path));
#if ENGINEER_FIXTURE
            var root = folder + ".continuity";
#else
            var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            Require(Path.IsPathRooted(local));
            var root = Path.Combine(local, "LalaRaceAssist", "EngineerContinuity");
            Require(!root.StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(root, folder, StringComparison.OrdinalIgnoreCase));
#endif
            _station = Hash("Engineer/1/" + Environment.MachineName + "\n" + root);
            string shared = Path.Combine(root, Path.GetFileNameWithoutExtension(_normal) + ".head");
            _proofPath = Path.Combine(root, Path.GetFileNameWithoutExtension(_path) + ".head");
            Directory.CreateDirectory(root);
            var lease = new FileStream(shared + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            Hold = "Reconciliation required";
            return lease;
        }

        private byte[] ProofBytes(string suffix = "")
        {
            try { return File.ReadAllBytes(_proofPath + suffix); }
            catch (FileNotFoundException) { return null; }
        }

        private void CheckProof(bool staging = false)
        {
            // A maintainer reports a restore while writers are stopped.
            Hold = "Historical restoration detected";
            Require(ProofBytes(".hold") == null);
            Hold = "Continuity evidence unavailable";
            var bytes = ProofBytes();
            Hold = "Reconciliation required";
            Require(Hash(bytes) == _proofHash && (staging || ProofBytes(".next") == null));
        }

        private void ReadProof()
        {
            Hold = "Continuity evidence unavailable";
            var bytes = ProofBytes();
            _proofHash = Hash(bytes);
            _proof = null;
            Require(ProofBytes(".next") == null);
            Hold = "Historical restoration detected";
            Require(ProofBytes(".hold") == null);
            Hold = "Continuity evidence unavailable";
            if (bytes != null)
            {
                var envelope = Utf8.GetString(bytes);
                Require(envelope.Length > 45 && envelope[44] == '\n');
                string body = envelope.Substring(45);
                Require(Hash(body) == envelope.Substring(0, 44));
                var state = JsonConvert.DeserializeObject<Continuity>(body);
                Require(state != null && JsonConvert.SerializeObject(state) == body &&
                    state.Version == 1 && state.Lineage != Guid.Empty && state.Station == _station &&
                    state.Destination == Destination && state.Sequence >= 0 && state.Length >= 0);
                _proof = state;
            }
            Hold = "Reconciliation required";
        }

        private void Advance(string outcome, Pending operation)
        {
            CheckProof();
            var next = new Continuity {
                Station = _station, Destination = Destination, Previous = _proofHash,
                Lineage = _proof?.Lineage ?? Guid.NewGuid(), Sequence = _sequence,
                Length = _journal.Length, Chain = _chain, Operation = operation, Outcome = outcome,
                Primary = _primary, Backup = _backup
            };
            if (outcome == "P")
                Require(_sequence == checked((_proof?.Sequence ?? 0) + 1) && _proof?.Outcome != "P");
            else if (outcome != "Legacy")
                Require(_proof?.Outcome == "P" && _proof.Sequence == _sequence &&
                    _proof.Operation.Id == operation.Id && (outcome == Committed || outcome == Refused));
            var body = JsonConvert.SerializeObject(next);
            var encoded = Utf8.GetBytes(Hash(body) + "\n" + body);
            string stage = _proofPath + ".next";
            using (var stream = new FileStream(stage, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                stream.Write(encoded, 0, encoded.Length);
                stream.Flush(true);
            }
            Require(Hash(ProofBytes(".next")) == Hash(encoded));
            CheckProof(true);
            if (_proofHash == null) File.Move(stage, _proofPath);
            else File.Replace(stage, _proofPath, null);
            _proofHash = Hash(encoded);
            CheckProof();
            _proof = next;
        }

        // Bind the exact P at replay, even if a local outcome is already present.
        private bool _pendingMatched;
        private void ObservePending(Pending operation, long length, string chain)
        {
            _sequence = checked(_sequence + 1);
            _latest = operation;
            _outcome = "P";
            if (_proof?.Sequence != _sequence || _proof.Outcome != "P") return;
            _pendingMatched = _proof.Length == length && _proof.Chain == chain &&
                _proof.Primary == operation.Before && _proof.Backup == operation.Backup &&
                JsonConvert.SerializeObject(_proof.Operation) == JsonConvert.SerializeObject(operation);
        }

        // A migration tool must supply the independently retained fingerprint of
        // the reviewed *unmarked* pair. No host path derives approval from local files.
        internal string LegacyFingerprint(byte[] primary, byte[] backup) =>
            Hash("Legacy/1/" + Destination + "\n" + Hash(primary) + "\n" + Hash(backup));

        private bool InspectContinuity(bool firstUse, string legacyProof, byte[] primary, byte[] backup)
        {
            CheckProof();
            if (_proof == null)
            {
                Hold = "Continuity evidence unavailable";
                Require(_journal.Length == 0);
                if (primary == null)
                {
#if ENGINEER_FIXTURE
                    firstUse |= SyntheticStart;
#endif
                    Require(firstUse && backup == null && legacyProof == null);
                }
                else
                {
                    Require(legacyProof != null && legacyProof == LegacyFingerprint(primary, backup));
                    Verify(_primary, _backup, null);
                    Advance("Legacy", null);
                }
                return false;
            }
            Hold = _proof.Sequence > _sequence || _proof.Length > _journal.Length ?
                "Historical restoration detected" : "Reconciliation required";
            Require(_proof.Sequence == _sequence && legacyProof == null);
            if (_proof.Outcome == "P")
            {
                // Replay admits no other suffix than C, F, or F then C for this P.
                Require(_pendingMatched && _outcome != Refused && _primary == _latest.After &&
                    _backup == _latest.Before);
                return true;
            }
            Require(_proof.Chain == _chain && _proof.Length == _journal.Length &&
                _proof.Primary == _primary && _proof.Backup == _backup &&
                _proof.Outcome == (_outcome ?? "Legacy") &&
                JsonConvert.SerializeObject(_proof.Operation) == JsonConvert.SerializeObject(_latest));
            return false;
        }
    }
}
