"""Baseline diagnostics, not a release gate. Read inventory JSONL on stdin."""
from collections import Counter
import csv
from hashlib import sha256
import json
from pathlib import Path
import re
import subprocess
import sys
from zipfile import ZipFile

if not __debug__:
    raise SystemExit("Run without -O or PYTHONOPTIMIZE so all diagnostic checks execute.")

# Run only the reviewed version helpers, never arbitrary package content.
HASHES = {
    "f5560f8ae3dd212e600ff3c48442752b5e6310b95a59c2058852e525cb6ca112",
    "0d807f2c8699fb49929d24e359585a3ca16e136d03659a168d07210fb7ef4918",
    "0dac3800f76bda581c99a49e2e5b127fe63679d9fcab0da5345fa59ab0f9de02",
    "6fc468ed01033b47f9e21f647d5aa7d0c9d7a34460896455a254fd6137978b6f",
    "54c49ac890639fd0e779637afcf05a10e7533945f9d6b5554f856ac81806cab8",
    "82c48a4c18dbd8ec14d863937a51afc9fe46a484248b98f569847dcd0fd23241"
}
manifest = json.loads(Path("LalaRaceAssist.VersionManifest.json").read_bytes())
records = [json.loads(row) for row in sys.stdin]
properties = {r["name"] for r in records if r["kind"] in ("registration", "expanded")
              and r.get("mode") != "AddAction"}
actions = {r["name"] for r in records if r.get("mode") == "AddAction"}
folded = {s.casefold() for s in properties}
counts = Counter()
for spec in manifest["assets"].values():
    file = Path(spec["releaseAudit"]["package"])
    group = [r for r in records if r.get("package") == file.stem]
    assert sum(r["kind"] == "document" and r["root"] for r in group) == 1
    formulas = [r for r in group if r["kind"] == "expr"]
    print(file.stem, Counter(r["kind"] for r in group), "JS", sum(r["js"] for r in formulas),
          "repeat sites", len(formulas) - len({r["expr"] for r in formulas}))
    for r in formulas:
        for ref in r["refs"]:
            if ref.lower().startswith("lalalaunch."):
                if ref[11:].casefold() not in folded:
                    print("unresolved", ref, r["file"], r["path"])
                    counts["unresolved"] += 1
                elif ref[:11] != "LalaLaunch." or ref[11:] not in properties:
                    counts["case"] += 1
            elif "." in ref and ref in properties:
                print("bare key", ref, r["path"])
                counts["bare"] += 1
    for r in group:
        if r["kind"] != "action":
            continue
        target = r["action"]
        if isinstance(target, dict):
            target = target["Formula"]["Expression"].strip("'")
        if target.startswith("LalaLaunch.") and target[11:] not in actions:
            print("unregistered", target, r["file"], r["path"])
            counts["actions"] += 1
    with ZipFile(file) as archive:
        helper, = [archive.read(n) for n in archive.namelist() if n.endswith("LalaDashboardVersion.js")]
    if sha256(helper).hexdigest() not in HASHES:
        raise ValueError(f"Refusing to execute an unreviewed helper in {file}")
    source = helper.decode("utf-8-sig")
    identity = re.search(r'const LALA_DASH_ID = "(\w+)"', source)[1]
    assert '"' + identity + '"' in Path("DashboardVersionManifest.cs").read_text()
    tests = """
const assert = require('node:assert/strict');
function $prop(key) {
    assert.equal(key, "LalaLaunch.Dashboards." + LALA_DASH_ID + ".ExpectedVersion");
    return expected;
}
let expected;
for (let [value,status] of [[null,"UNKNOWN"],["Unknown","UNKNOWN"],["","UNKNOWN"],
    [LALA_DASH_VERSION.slice(1),"OK"],[lalaDashFamily(LALA_DASH_VERSION)+".99","UPDATE RECOMMENDED"],["2.0.0","UPDATE REQUIRED"]]) {
    expected = value;
    assert.equal(lalaDashStatus(),status);
    assert.equal(lalaDashShowVersionWarning(),status !== "OK");
}
expected = process.argv[2];
console.log(lalaDashStatus());
"""
    result = subprocess.run(["node", "-", spec["latest"]], input=source + "\n" + tests,
                            text=True, check=True, stdout=subprocess.PIPE)
    if result.stdout.strip() != "OK":
        print("helper against expected", result.stdout.strip())
        counts["version"] += 1
print("observations", counts)

# Compare the actual monitor catalogue with declared enum codes and source strings.
monitor = Path("MonitorSystem.cs").read_text()
enum = {s.upper(): int(n) for s, n in re.findall(r"^\s*(\w+) = (\d+)", monitor, re.M)}
launch = Path("LalaLaunch.cs").read_text()
with open("Docs/Internal/MonitorSystem_Messages.csv", encoding="utf-8-sig") as file:
    rows = list(csv.DictReader(file))
    for row in rows:
        assert enum[row["Severity"]] == int(row["Enum"]), row["Severity"]
        assert '"' + row["Text"] + '"' in monitor + launch, row["Text"]
print("monitor rows", len(rows))

# Control flow witness for TH03, not execution of C#.
engine = Path("RejoinAssistEngine.cs").read_text()
method = engine.split("private void UpdateThreatAssessment(", 1)[1].split("public void Update(", 1)[0]
assert method.index("CurrentThreatLevel = ThreatLevel.CLEAR;") < method.index("if (instant >= CurrentThreatLevel)")
levels = re.findall(r"^\s*(CLEAR|CAUTION|WARNING|DANGER)\b", engine, re.M)
assert levels == ["CLEAR", "CAUTION", "WARNING", "DANGER"]
print("downward pairs bypassing hold", sum(new < old and new >= levels.index("CLEAR")
                                          for old in range(4) for new in range(4)))

# Independent arithmetic controls. These do not load the production assembly.
for fuel, tyres, overhead, sequential, concurrent in [
        (0, 0, 0, 0, 0), (0, 21, 2, 23, 23), (20, 20, 3, 43, 23), (30, 12, 1, 43, 31)]:
    assert fuel + tyres + overhead == sequential
    assert max(fuel, tyres) + overhead == concurrent
print("service controls", 8)
for n in (1, 20, 60, 64):
    print("slots", n, "Rejoin filter calls, full in-world with player", 2*(n-1),
          "Opponents repeated number/colour reads for retained rows", 2*n)

# Wide CSV cost model. Count serialized value cells, excluding keys and times.
for captures in (60, 600, 1200, 7200):
    cells = 500 * captures * (captures + 1) // 2
    assert cells == sum(500 * step for step in range(1, captures + 1))
    print("wide CSV", captures, "captures", cells, "cumulative cells", 500 * captures, "final")

# ASCII controls for the startup key precondition. Not a JSON.NET replacement.
def valid_keys(rows):
    ids = [row.get("MsgId") if isinstance(row, dict) else None for row in rows]
    return all(isinstance(k, str) and k.strip() for k in ids) and len(ids) == len({k.lower() for k in ids})


sample = json.loads(Path("Sample Simhub Folder jsons/LalaPlugin/Messages.json").read_bytes())
assert valid_keys(sample)
for invalid in [[None], [{}], [{"MsgId": "test"}, {"MsgId": "TEST"}]]:
    assert not valid_keys(invalid)
print("message key controls", len(sample), "valid sample rows and 3 invalid inputs")
