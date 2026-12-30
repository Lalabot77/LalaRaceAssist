"""Schema 1 predecessor challenges. Only the synthetic file set is edited."""
from copy import deepcopy
import base64
import hashlib
import json
import subprocess

BASE = "0f6f1fa260d84ec632c4202e4f14282cc8e04c70"


def cases(seed):
    # Name, required disposition, backup and primary. None means missing JSON key.
    base = deepcopy(seed)
    del base["Transaction"], base["Recovery"], base["RecoveryChecksum"]
    ops = base["Operations"]
    ops.update(Revision=12, Quantity=48, ReportedAt=12, Burn=3.2, Anchor=42, AtProgress=2)
    for field in ("ConfirmationProgress", "ConfirmationLap"):
        ops.pop(field, None)

    def pair(name, allow, earlier=None, later=None, source=base, section=None):
        old, new = deepcopy(source), deepcopy(source)
        for doc, changes in ((old, earlier), (new, later)):
            target = doc
            if section == "Operations":
                target = doc["Operations"]
            elif section == "Actual":
                target = doc["Actual"][0]
            elif section == "Decision":
                target = doc["Actual"][0]["Decision"]
            for key, value in (changes or {}).items():
                if value is None:
                    target.pop(key, None)
                else:
                    target[key] = value
        return name, allow, old, new

    def fuel(name, allow, earlier=None, later=None):
        return pair(name, allow, earlier, later, section="Operations")

    missing = dict(Quantity=None, ReportedAt=None, Burn=None)
    meta = dict(ConfirmationProgress=.25, ConfirmationLap=1)
    yield fuel("equivalent", True)
    yield fuel("48-to-38", False, later=dict(Quantity=38))
    yield fuel("zero-lost", False, dict(Quantity=0), missing)
    yield fuel("zero-invented", False, missing, dict(Quantity=0))
    yield fuel("backup-report", False, later=missing)
    yield fuel("later-loss", False, later=dict(Revision=13, **missing))
    yield fuel("time", False, later=dict(ReportedAt=13))
    yield fuel("time-regressed", False, later=dict(Revision=13, ReportedAt=11))
    yield fuel("progress", False, meta, dict(ConfirmationProgress=.5, ConfirmationLap=1))
    yield fuel("lap", False, meta, dict(ConfirmationProgress=1.25, ConfirmationLap=2))
    yield fuel("metadata-loss", False, meta)
    yield fuel("metadata-invented", False, later=meta)
    yield fuel("later-metadata-loss", False, meta, dict(Revision=13))
    yield fuel("later-burn-loss", False, dict(Quantity=None, ReportedAt=None), dict(Revision=13, **missing))
    yield fuel("burn", False, later=dict(Burn=3.1))
    yield fuel("next-service", False, later=dict(Add=4))
    yield fuel("next-mode", False, later=dict(Mode="SAVE"))
    yield fuel("working", True, later=dict(Revision=13))
    yield fuel("later-confirm", True, later=dict(Revision=13, Quantity=38, ReportedAt=14, **meta))
    yield fuel("same-clock-confirm", True, later=dict(Revision=13, Quantity=0))
    yield fuel("old-no-metadata", True, later=dict(Revision=13, Quantity=38, ReportedAt=14))
    yield fuel("measured-zero", True, dict(Assumed=True), dict(Anchor=0, AtProgress=2.2))
    yield fuel("anchor-gap", True, later=dict(Anchor=None, AtProgress=None))
    yield fuel("assumption-created", False, later=dict(Assumed=True))
    yield fuel("later-assumption", True, later=dict(Revision=13, Assumed=True, Burn=3.3))
    override = dict(PitReservePercent=10)
    reset = dict(ProtectedReserve=True)
    yield pair("no-reserve-support", True)
    yield pair("reserve-equivalent", True, override, dict(ProtectedReserve=True, **override))
    yield pair("reserve-value", False, override, dict(PitReservePercent=15))
    yield pair("explicit-zero", False, later=dict(PitReservePercent=0))
    yield pair("override-reset", False, override, reset)
    yield pair("unmarked-reset", False, override)
    yield pair("protected-only-backup", False, reset)
    yield pair("new-reset-marker", False, later=reset)
    for name, later in (("later-override", dict(PitReservePercent=0)), ("later-reset", reset),
                        ("later-unprotected", {})):
        row = pair(name, name != "later-unprotected", override, later)
        row[3]["Operations"]["Revision"] += 1
        yield row
    checkpoint = deepcopy(base)
    for key in ("Recovery", "RecoveryChecksum"):
        checkpoint[key] = seed[key]
    yield pair("checkpoint-reserve", True, override, override, checkpoint)
    yield pair("checkpoint-reserve-conflict", False, override, dict(PitReservePercent=0), checkpoint)

    visit = deepcopy(base)
    visit.update(Trips=1, Actual=[dict(User=1, Driver="James", Start=1, End=4, Pace=[],
                 LaneSeconds=3, FuelResult=2, ActualFuelAdded=20, FuelDriver=1)])
    visit["Current"]["Start"] = 7
    service = dict(Run=1, Revision=5, Request="MAX / DRY", Basis="Qualified box",
                   Choice="Assumed", Fuel="Unknown", Tyres="Unknown", WasAssumed=True)
    visit["Actual"][0]["Decision"] = service
    confirmed = dict(Choice="Confirmed", Fuel="Target met", Tyres="DRY", ReportedLitres=20)
    partial = dict(Choice="Partial", Fuel="Partial", ReportedLitres=10)
    pending = dict(Choice="Pending", Basis="Box unverified", WasAssumed=False)

    def decision(name, allow, earlier=None, later=None):
        return pair(name, allow, earlier, later, visit, "Decision")

    yield decision("service-equivalent", True)
    yield decision("assumed-confirmed", False, later=confirmed)
    yield decision("partial-completed", False, partial, confirmed)
    yield decision("reported-litres", False, partial, dict(partial, ReportedLitres=12))
    yield decision("service-tyres", False, partial, dict(partial, Tyres="WET"))
    yield decision("service-fuel", False, partial, dict(partial, Fuel="Unknown"))
    yield decision("pending-resolved", False, pending, confirmed)
    for key, val in dict(Run=2, Request="MAX / OFF", Basis="Ambiguous visit", WasAssumed=False).items():
        yield decision("service-"+key, False, later={key: val})
    yield decision("later-correction", True, partial, dict(confirmed, Revision=6))
    yield decision("later-box-result", True, pending, dict(Revision=6))
    yield decision("later-retarget", False, later=dict(confirmed, Revision=6, Run=2))
    yield decision("later-lost-assumption", False, later=dict(confirmed, Revision=6, WasAssumed=False))
    yield decision("later-basis-rewritten", False, partial, dict(confirmed, Basis="Ambiguous visit", Revision=6))
    row = decision("other-revision", False, partial, confirmed)
    row[3]["Operations"]["Revision"] += 1
    yield row
    yield decision("earlier-decision", False, later=dict(Revision=4))
    repair = decision("repair-normal", False, dict(Choice="Repair only", Fuel="None", Tyres="None",
                                                   WasAssumed=False, Basis="No rise"),
                      dict(confirmed, WasAssumed=False, Basis="No rise"))
    for event in repair[2:]:
        event["Actual"][0]["ActualFuelAdded"] = 0
    yield repair
    for name, allow, before, after in (
            ("note", True, {}, dict(Note="Reviewed")),
            ("delivery", False, {}, dict(ActualFuelAdded=10)),
            ("delivery-zero", False, dict(ActualFuelAdded=0), dict(ActualFuelAdded=None)),
            ("substitution-lost", False, dict(DriverChanged=True), {}),
            ("lane-observation-loss", False, dict(RefuelObserved=True), {}),
            ("interrupted", False, dict(FuelResult=1, ActualFuelAdded=None), {}),
            ("unknown-completed", True, dict(FuelResult=None, ActualFuelAdded=None, FuelDriver=None), {}),
            ("unknown-interrupted", True, dict(FuelResult=None, ActualFuelAdded=None, FuelDriver=None),
             dict(FuelResult=1, ActualFuelAdded=None)),
            ("driver-changed", False, {}, dict(FuelDriver=2))):
        if name not in ("note", "delivery"):
            before["Decision"] = after["Decision"] = None
        yield pair(name, allow, before, after, visit, "Actual")
    row = pair("substitution-seen", True, dict(Decision=None, LaneSeconds=None),
               dict(Decision=None, DriverChanged=True), visit, "Actual")
    row[2].update(Current=None)
    row[3]["Drivers"].append(dict(User=2, Name="Michael", At=6))
    row[3]["Current"].update(User=2, Driver="Michael")
    yield row


def exercise(out, exe, baseline=False):
    def run(folder, phase):
        result = subprocess.run([*exe, str(folder), phase], cwd=out, capture_output=True,
                                text=True, timeout=120)
        if result.returncode:
            raise RuntimeError((phase, result.stderr, result.stdout[-400:]))
        return result.stdout

    seed_dir = out / "legacy-seed"
    run(seed_dir, "save")
    path, = seed_dir.glob("*.json")
    rows = list(cases(json.loads(path.read_text())))
    root = out / "legacy-pairs"
    root.mkdir()
    for name, allow, old, new in rows:
        folder = root / name
        folder.mkdir()
        for suffix, doc in (("", new), (".bak", old)):
            (folder / (path.name + suffix)).write_text(json.dumps(doc, ensure_ascii=False), encoding="utf8")

        # Independent oracle from the seed bytes and approved original destination.
        def digest(data):
            return base64.b64encode(hashlib.sha256(data).digest()).decode()
        destination = digest((new["Key"] + "\n" + str(folder / path.name)).encode())
        parts = [digest(json.dumps(d, ensure_ascii=False).encode()) for d in (new, old)]
        (folder / "review").write_text(digest(("Legacy/1/" + destination + "\n" + "\n".join(parts)).encode()))

    def evidence(name):
        return {f.name: f.read_bytes() for f in (root / name).glob(path.name + "*")
                if not f.name.endswith(".lock")}

    initial = {name: evidence(name) for name, *_ in rows}
    for phase in ("first", "again"):
        output = run(root, "legacy/" + phase)
        observed = {result[1]: result[2:] for line in output.splitlines()
                    if (result := line.split()) and result[0] == "PAIR"}
        assert len(observed) == len(rows)
        exposed = 0
        for name, allow, old, new in rows:
            status, *counts, transitions = observed[name]
            actual = evidence(name)
            receipts = sum(line.endswith(b" C") for line in actual.get(path.name+".journal", b"").splitlines())
            primary = json.loads(actual[path.name])
            effects = int(primary["Operations"].get("Max", False) == (phase == "first") and
                          primary["Through"] > new["Through"])
            assert int(transitions) == effects, name
            if status == "Recovery_required":
                assert not allow and actual == initial[name] and receipts == effects == 0, name
                assert counts == ["0"] * 4
            else:
                assert status == "Local" and counts == ["2"] * 4 and effects == 1, name
                assert receipts == (2 if phase == "first" else 4), name
                assert actual[path.name+".bak"] != initial[name][path.name+".bak"], name
                if not allow:
                    exposed += 1
                    assert baseline, name
                for key in ("Quantity", "ReportedAt", "Burn", "ConfirmationProgress", "ConfirmationLap"):
                    assert primary["Operations"].get(key) == new["Operations"].get(key), (name, key)
                assert primary.get("PitReservePercent") == new.get("PitReservePercent")
                assert bool(primary.get("ProtectedReserve")) == (bool(new.get("ProtectedReserve")) or
                                                                 "PitReservePercent" in new)
                assert len(primary["Actual"]) == len(new["Actual"])
                for seen, expected in zip(primary["Actual"], new["Actual"]):
                    assert all(seen.get(k) == v for k, v in expected.items() if k != "Decision"), name
                    assert all(seen["Decision"].get(k) == v for k, v in expected.get("Decision", {}).items()), name
                assert primary["Drivers"][:len(new["Drivers"])] == new["Drivers"], name
            print("PAIR", phase, name, status, *counts, receipts, transitions)
        print("SUMMARY", phase, "pairs", len(rows), "controls", sum(x[1] for x in rows),
              "exposed", exposed, flush=True)
