"""Exercise the production phase method, measurement and stop sinks under controlled exit linger."""
from pathlib import Path
import os
import subprocess
import tempfile
import csv
import sys

here = Path(__file__).resolve().parent
root = Path.cwd() if '--baseline' in sys.argv else here.parents[1]
sys.path.insert(0, str(root / "Docs/Internal/Audits/Shared_Fuel_019"))
import probe

engine = probe.source("PitEngine.cs", None)
method = engine[engine.index("private void UpdatePitPhase("):].split("\n        }", 1)[0] + "\n        }"
phase = probe.source("RejoinAssistEngine.cs", None).split("public enum PitPhase")[1].split("}")[0]
fixture = probe.source("Tools/Summary010/Fixture.cs.txt", None).split("    static class Fixture")[0]
fixture += "    public enum PitPhase" + phase + "} }"
vs = Path(os.environ["ProgramFiles(x86)"]) / "Microsoft Visual Studio/Installer/vswhere.exe"
compiler = subprocess.check_output([vs, "-latest", "-products", "*", "-find",
                                    r"MSBuild\**\Bin\Roslyn\csc.exe"], text=True).splitlines()[0]
files = ["PitFuelMeasurement", "PitDebriefEngine", "PlannerLiveSessionMatchHelper"]
files += [f for f in probe.FILES if f.startswith("Session")]
with tempfile.TemporaryDirectory() as d:
    src = Path(d) / "Rapid.cs"
    src.write_text((here / "Rapid.cs.txt").read_text().replace("// PHASE", method) + fixture[fixture.index("namespace "):])
    subprocess.run([compiler, "/nologo", "/langversion:7.3", "/define:SUMMARY_971", "/out:Rapid.exe",
                    src, *(root / (f + ".cs") for f in files)], cwd=d, check=True)
    baseline = "--baseline" in sys.argv
    subprocess.run([Path(d) / "Rapid.exe"] + (["baseline"] if baseline else []), cwd=d, check=True)
    with (Path(d) / "Logs/LalaPluginData/LalaSessionSummaries/SessionSummary.csv").open(encoding="utf-8-sig") as stream:
        header, *rows = csv.reader(stream)
        assert len(rows) == 1 and float(rows[0][20]) == (1 if baseline else 3)
        print("Sealed Summary litres (including 1 L first stop)", rows[0][20])
