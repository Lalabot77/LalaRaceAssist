"""Production measurement, Debrief and Summary v2 against synthetic and recorded frames."""
import argparse
import csv
import os
from pathlib import Path
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
sys.path.insert(0, str(ROOT / "Docs/Internal/Audits/Shared_Fuel_019"))
import probe

parser = argparse.ArgumentParser()
parser.add_argument("--recordings", type=Path)
parser.add_argument("--baseline", action="store_true", help="also verify pinned 019 failures")
args = parser.parse_args()
if args.baseline:
    probe.REFS = ["2eaf6c8f", "68cb6b46"]
    sys.argv.remove("--baseline")
    probe.main()
launch = probe.source("LalaLaunch.cs", None)
assert (launch.index("_pit.Update(data,") < launch.index("_actualFuel.Observe(")
        < launch.index("SetActualFuel(_actualFuel.Litres)")
        < launch.index("SessionSummaryRuntime.OnFuelAdded(_currentSessionToken, _actualFuel.Litres)")
        < launch.index("UpdateFinishTiming(\n"))
assert launch.count("SessionSummaryRuntime.OnFuelAdded(") == 1
assert "sessionTime, _actualFuel.Open, !double.IsNaN(driverExtra)" in launch
phase = probe.source("RejoinAssistEngine.cs", None).split("public enum PitPhase")[1].split("}")[0]
fixture = probe.source("Tools/Summary010/Fixture.cs.txt", None).split("    static class Fixture")[0]
fixture += "    public enum PitPhase" + phase + "} }"
vswhere = Path(os.environ["ProgramFiles(x86)"]) / "Microsoft Visual Studio/Installer/vswhere.exe"
csc = subprocess.check_output([vswhere, "-latest", "-products", "*", "-find",
                               r"MSBuild\**\Bin\Roslyn\csc.exe"], text=True).splitlines()[0]

with tempfile.TemporaryDirectory(prefix="actual022-") as work:
    path = Path(work)
    (path / "Inputs.cs").write_text(fixture, encoding="utf-8-sig")
    expected = dict(repeat1=10, repeat2=10, split=1.75, zero=0)
    if args.recordings:
        race = probe.inputs(args.recordings)["race"]
        with (path / "race.csv").open("w", newline="") as stream:
            csv.writer(stream).writerows(race)
        values = [r[2] for r in race if r[4]]
        expected["imola1"] = expected["imola2"] = max(values) - min(values)
        # Preserve every frame of each R06 lane interval, including the unfinished third visit.
        expected["eof"] = expected["daytona"] = 0
        for i, (first, last) in enumerate([(54000, 61000), (146500, 151000), (222000, 291430)]):
            values = []
            with (path / f"daytona{i}.csv").open("w", newline="") as stream:
                writer = csv.writer(stream)
                changes = []
                previous = False
                for row in probe.read_window(args.recordings, "20261209_002845", first, last):
                    if row[4] != previous:
                        changes.append(row[0])
                        previous = row[4]
                    writer.writerow(row)
                    if row[4]:
                        values.append(row[2])
            if i < 2:
                expected["daytona"] += max(values) - min(values)
            else:
                assert row[3:5] == [1, 1] and changes == [251770, 251866, 251937]
    files = ["PitFuelMeasurement", "PitDebriefEngine", "PlannerLiveSessionMatchHelper"] + [f for f in probe.FILES if f.startswith("Session")]
    subprocess.run([csc, "/nologo", "/define:SUMMARY_971", "/langversion:7.3", "/optimize+", "/out:Probe.exe", "Inputs.cs",
                    HERE / "Cases.cs.txt", *(ROOT / (f + ".cs") for f in files)], cwd=path, check=True)
    subprocess.run([path / "Probe.exe"], cwd=path, check=True)
    with (path / "Logs/LalaPluginData/LalaSessionSummaries/SessionSummary.csv").open(
            encoding="utf-8-sig", newline="") as stream:
        header, *rows = csv.reader(stream, strict=True)
    assert len(header) == 30 and header[20] == "Actual_FuelAdded_L"
    assert len(rows) == len(expected) + 8
    for row in rows:
        assert len(row) == 30 and row[0] == "v2" and row[26] == "3"
        if row[3] in expected:
            added = expected.pop(row[3])
            assert abs(float(row[20]) - added) < 1e-10
            assert abs(float(row[22]) - (9 + added)) < 1e-10
            assert abs(float(row[23]) - (9 + added) / 4) < 1e-10
        else:
            assert row[20] == row[22] == row[23] == "", row
    assert not expected
    print("PASS", len(rows), "sealed v2 rows", [(r[3], r[20]) for r in rows])
