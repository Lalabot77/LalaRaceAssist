"""Task 006. Independent Python model and read-only source checks, no plugin execution."""
import json
import re
import unittest
from collections import Counter
from hashlib import sha256
from pathlib import Path
from tempfile import TemporaryDirectory

ROOT = Path(__file__).resolve().parents[4]
STORES = {
    "profiles": {"SchemaVersion": 2, "Profiles": [
        {"ProfileName": "Car", "TrackStats": {"B": {"DryConditionsLocked": True,
                                                    "AvgFuelPerLapDry": 3.25}}}]},
    "settings": {"FuelSimulatorExpanded": True},
    "markers": {"A": {"Locked": False}, "B": {"Locked": True, "PitEntryTrkPct": .86}},
}


def encode(obj):
    return json.dumps(obj, sort_keys=True).encode()


def digest(path):
    return sha256(path.read_bytes()).hexdigest() if path.exists() else None


def validate(kind, obj):
    # Deliberately small fixture vocabulary, not a production schema.
    if kind == "profiles":
        rows = obj if isinstance(obj, list) else obj["Profiles"]
        return (isinstance(rows, list) and
                (isinstance(obj, list) or obj.get("SchemaVersion", 2) == 2) and
                all(isinstance(r, dict) and r.get("ProfileName") for r in rows))
    if kind == "settings":
        return (isinstance(obj, dict) and obj.get("SchemaVersion", 2) == 2
                and set(obj) <= {"FuelSimulatorExpanded", "SchemaVersion"})
    return (isinstance(obj, dict) and len(set(k.lower() for k in obj)) == len(obj)
            and all(k.strip() and isinstance(v, dict) for k, v in obj.items()))


class Gate:
    def __init__(self, path, kind, fault=None):
        self.path, self.kind = path, kind
        self.mode = "protected"
        self.events = []
        self.value = {}
        try:
            if fault:
                raise fault
            raw = path.read_bytes()
            candidate = json.loads(raw)
            if validate(kind, candidate):
                self.value = candidate
                self.expected = sha256(raw).hexdigest()
                self.mode = "ready"
        except FileNotFoundError:
            if not path.with_suffix(".bak").exists():
                self.mode, self.expected = "new", None
        except (OSError, ValueError, KeyError, TypeError):
            pass

    def request(self, cause, fault=None):
        self.events.append(cause)
        if self.mode == "protected" or not validate(self.kind, self.value):
            return False
        stage = self.path.with_suffix(".stage")
        try:
            stage.write_bytes(encode(self.value))
            if fault == "stage":
                raise OSError
            if not validate(self.kind, json.loads(stage.read_bytes())):
                return False
            if digest(self.path) != self.expected:
                self.mode = "protected"
                return False
            if fault == "replace":
                raise PermissionError
            if self.mode == "new":
                self.path.hardlink_to(stage)  # create only in disposable fixture
            else:
                self.path.with_suffix(".bak").write_bytes(self.path.read_bytes())
                stage.replace(self.path)
            self.mode, self.expected = "ready", digest(self.path)
            return True
        except OSError:
            return False
        finally:
            stage.unlink(missing_ok=True)


def admit(rows):
    # ASCII cases only. None denotes whole-document fallback.
    if isinstance(rows, dict):
        if rows.get("SchemaVersion", 1) != 1:
            return None
        rows = rows.get("Messages")
    if not isinstance(rows, list):
        return None
    ids = [(r["MsgId"].lower(), r) for r in rows if isinstance(r, dict)
           and isinstance(r.get("MsgId"), str) and r["MsgId"].strip()]
    counts = Counter(k for k, r in ids)
    return [r for k, r in ids if counts[k] == 1
            and k not in ("rejoin.threat_high", "rejoin.threat_med")
            and r.get("Priority", "Low") in ("Low", "Med", "High")] or None


class Research(unittest.TestCase):
    def setUp(self):
        temp = TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.path = Path(temp.name) / "synthetic.json"

    def test_loss_witnesses(self):
        # Simulate current catch/fall-through, including deferred marker save.
        for kind, obj in STORES.items():
            self.path.write_bytes(encode(obj)[:-1])
            before = digest(self.path)
            with self.assertRaises(ValueError):
                json.loads(self.path.read_bytes())
            fallback = {"profiles": {"SchemaVersion": 2, "Profiles": [
                {"ProfileName": "Default Settings"}]}, "settings": {},
                "markers": {"A": {"Locked": True}}}[kind]
            self.path.write_bytes(encode(fallback))
            self.assertNotEqual(before, digest(self.path))
            self.assertNotIn(b'"B"', self.path.read_bytes())

    def test_protection(self):
        bad = {"profiles": [b'[null]', b'{}', b'{"SchemaVersion":3,"Profiles":[]}'],
               "settings": [b'[]', b'{"Future":true}', b'{"SchemaVersion":3}'],
               "markers": [b'{"A":null}', b'{"A":{},"a":{}}']}
        for kind, obj in STORES.items():
            for raw in [b'', b'null', b'{bad}', encode(obj)[:-1]] + bad[kind]:
                self.path.write_bytes(raw)
                self.blocked(kind)
            self.path.write_bytes(encode(obj))
            for fault in (PermissionError(), OSError("sharing violation")):
                self.blocked(kind, fault)

    def blocked(self, kind, fault=None):
        before = digest(self.path)
        gate = Gate(self.path, kind, fault)
        gate.value = json.loads(encode(STORES[kind]))
        gate.value.update({"profiles": {"Profiles": []},
                           "settings": {"FuelSimulatorExpanded": False},
                           "markers": {"A": {"Locked": True}}}[kind])
        for cause in ("seed", "learn", "lock", "reset", "debounce", "End"):
            self.assertFalse(gate.request(cause))
            self.assertEqual(before, digest(self.path))

    def test_create_retry_backup_and_recovery(self):
        for kind, obj in STORES.items():
            path = self.path.with_name(kind)
            gate = Gate(path, kind)
            gate.value = obj
            self.assertTrue(gate.request("seed"))
            original = digest(path)
            self.assertEqual(Gate(path, kind, PermissionError()).mode, "protected")
            recovered = Gate(path, kind)
            if kind == "profiles":
                recovered.value["Profiles"][0]["ProfileName"] = "Edited"
            elif kind == "markers":
                recovered.value["A"]["Locked"] = True
            else:
                recovered.value["FuelSimulatorExpanded"] = False
            for fault in ("stage", "replace"):
                self.assertFalse(recovered.request("edit", fault))
                self.assertEqual(original, digest(path))
            self.assertTrue(recovered.request("retry"))
            self.assertNotEqual(original, digest(path))
            backup = path.with_suffix(".bak")
            self.assertEqual(original, digest(backup))
            self.assertEqual(recovered.value, Gate(path, kind).value)
            path.unlink()
            self.assertEqual("protected", Gate(path, kind).mode)
            path.write_bytes(backup.read_bytes())  # deliberate operator restore
            restored = Gate(path, kind)
            self.assertEqual(obj, restored.value)
            self.assertTrue(restored.request("End"))
            self.assertEqual(original, digest(path))

    def test_external_writer(self):
        for kind, obj in STORES.items():
            path = self.path.with_name(kind)
            for phase in ("new", "ready"):
                stale = Gate(path, kind)
                self.assertEqual(phase, stale.mode)
                stale.value = obj
                path.write_bytes(encode(obj) + (b" " if phase == "new" else b"  "))
                changed = digest(path)
                self.assertFalse(stale.request("End"))
                self.assertEqual(changed, digest(path))

    def test_empty_and_legacy(self):
        for kind, obj in (("profiles", []), ("settings", {}), ("markers", {}),
                          ("profiles", STORES["profiles"]["Profiles"])):
            self.path.write_bytes(encode(obj))
            self.assertEqual(Gate(self.path, kind).mode, "ready")

    def test_messages(self):
        good = {"MsgId": "keep", "Priority": "High", "MsgCxAction": "UntilStateChange"}
        for bad in ([None, {}, {"MsgId": None}, {"MsgId": ""}, {"MsgId": " "}],
                    [{"MsgId": "A"}, {"MsgId": "a", "Priority": "bad"}],
                    [{"MsgId": "A"}] * 2, [{"MsgId": "rejoin.threat_med"}],
                    [{"MsgId": "bad", "Priority": "invalid"}]):
            rows = bad + [good]
            for doc in (rows, {"SchemaVersion": 1, "Messages": rows}):
                self.path.write_bytes(encode(doc))
                before = digest(self.path)
                for _ in range(2):
                    self.assertEqual([good], admit(json.loads(self.path.read_bytes())))
                    self.assertEqual(before, digest(self.path))
        for doc in ([], None, [{}], {"SchemaVersion": 2, "Messages": [good]}):
            self.assertIsNone(admit(doc))

    def test_repository_controls(self):
        src = (ROOT / "Messaging/MessageDefinitionStore.cs").read_text(encoding="utf-8-sig")
        ids = re.findall(r'MsgId = "([^"]+)"', src)
        sample = json.loads((ROOT / "Sample Simhub Folder jsons/LalaPlugin/Messages.json").read_bytes())
        self.assertEqual(28, len(ids))
        self.assertEqual(28, len(set(i.lower() for i in ids)))
        self.assertEqual(25, len(sample))
        self.assertEqual(sample, admit(sample))
        self.assertEqual(set(ids) - {r["MsgId"] for r in sample},
                         {"trackmarkers.captured", "trackmarkers.length_delta", "trackmarkers.lock_mismatch"})


if __name__ == "__main__":
    unittest.main(verbosity=2)
