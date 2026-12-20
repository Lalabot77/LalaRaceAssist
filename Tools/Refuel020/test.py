"""Use the preserved 019 indexed windows and compile the checkout's learning and save paths."""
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
parser.add_argument("--baseline", action="store_true", help="also run the pinned 019 characterization of main")
args = parser.parse_args()
if args.baseline:
    probe.REFS = ["2eaf6c8f"]
    sys.argv.remove("--baseline")
    probe.main()

launch = probe.source("LalaLaunch.cs", None)


def section(start, end):
    i = launch.index(start)
    return launch[i:launch.index(end, i)]


production = (section("private enum RefuelRateSaveOutcome", "public bool SaveRefuelRateToActiveProfile(")
              + section("private const double FuelNoiseEps", "private enum TyreLearnState"))
assert "EngineerTracking" not in production
assert launch.count("SessionSummaryRuntime.OnFuelAdded(") == 1
assert "bool wasInLane = _pit.IsOnPitRoad;" in launch
assert launch.index("bool wasInLane =") < launch.index("_pit.Update(data,") < launch.index("UpdateRefuelLearning(pitSubject,")
assert "EngineerTracking" not in section("bool? service = inLane", "// Save exactly once at the S/F")
windows = probe.inputs(args.recordings)
vswhere = Path(os.environ["ProgramFiles(x86)"]) / "Microsoft Visual Studio/Installer/vswhere.exe"
csc = subprocess.check_output([vswhere, "-latest", "-products", "*", "-find",
                               r"MSBuild\**\Bin\Roslyn\csc.exe"], text=True).splitlines()[0]
with tempfile.TemporaryDirectory(prefix="core020-") as work:
    path = Path(work)
    for name, data in windows.items():
        with (path / (name + ".csv")).open("w", newline="") as stream:
            csv.writer(stream).writerows(data)
    host = (HERE / "Cases.cs.txt").read_text(encoding="utf8")
    (path / "Probe.cs").write_text(host.replace("// SOURCE", production), encoding="utf-8-sig")
    subprocess.run([csc, "/nologo", "/langversion:7.3", "/optimize+", "/out:Probe.exe", "Probe.cs",
                    *(ROOT / (f + ".cs") for f in ("DriverAuthority", "EngineerContext", "PitObservation"))],
                   cwd=path, check=True)
    subprocess.run([path / "Probe.exe"], cwd=path, check=True)
