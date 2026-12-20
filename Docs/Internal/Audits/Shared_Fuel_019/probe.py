"""Windows, Python 3.10+. Characterize pinned source in disposable directories."""
import argparse
import csv
import hashlib
import json
import os
from pathlib import Path
import struct
import subprocess
import sys
import tempfile
import zlib

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[3]
sys.path.insert(0, str(ROOT / "Tools/CloudFinish"))
from run import excerpt, source

REFS = "2eaf6c8f 30d084e7 455e9a45 9cbb4814 e8f0bd38 132bacaa 68cb6b46 114f0c23 df5867e8 bcf2f700".split()
FILES = """DriverAuthority EngineerContext PitObservation PlannerLiveSessionMatchHelper
SessionSummaryRuntime SessionSummaryLogger SessionSummaryModel SessionFileManager
SessionTraceLapRow SessionPlannerSnapshot""".split()


def read_window(folder, recording, lo, hi):
    path = folder / (recording + ".telemetry.json")
    index = Path(str(path) + "idx").read_bytes()
    with path.open("rb") as stream:
        for i in range(lo, hi + 1):
            pos = struct.unpack_from("<Bqqd", index, 5 + 25 * i)[1]
            stream.seek(pos)
            size = struct.unpack("<BI", stream.read(5))[1]
            frame = json.loads(json.loads(zlib.decompress(stream.read(size), -15))["Telemetry"])
            yield [i, frame["SessionTime"], frame["FuelLevel"], int(frame["OnPitRoad"]),
                   int(frame["PlayerCarInPitStall"]), int(frame["PitstopActive"])]


def inputs(folder):
    if not folder:
        return {}
    q = list(read_window(folder, "20241227_230039", 8000, 9574))
    race = list(read_window(folder, "20260312_203911", 144000, 149000))
    assert all(not (r[4] or r[5]) for r in q)
    stall = [r for r in race if r[4]]
    assert stall and not race[0][3] and not race[-1][3]
    print("Stall bounds", stall[0], stall[-1], "range L", max(r[2] for r in stall)-min(r[2] for r in stall))
    return {"q": q, "race": race}


def assembled(ref):
    launch = source("LalaLaunch.cs", ref)
    def cut(a, b):
        i = launch.index(a)
        return launch[i:launch.index(b, i)]

    epoch = "private void UpdateSummaryFrame(" in launch
    code = excerpt(launch)
    if epoch:
        code += cut("private void UpdateSummaryFrame(", "private double ComputeObservedExtraSeconds(")
    code += cut("private enum RefuelRateSaveOutcome", "public bool SaveRefuelRateToActiveProfile(")
    code += cut("private bool _isRefuelling =", "private enum TyreLearnState")
    code += cut("private int _lapDetectorLastCompleted =", "private DateTime _lapDetectorLastLogUtc")
    code += cut("private bool IsSessionRunningForLapDetector(", "private bool ShouldLogLapDetector(")
    learner = cut("// === AUTO-LEARN REFUEL RATE", "_refuelLastFuel = currentFuel;") + "_refuelLastFuel = currentFuel;"
    assert launch.count("SessionSummaryRuntime.OnFuelAdded(") == 1
    assert launch.count("_lastCompletedFuelLap =") == 3
    assert "if (completedLapsNow > _lastCompletedFuelLap)" in launch
    assert "if (Settings.EngineerTracking && IsRaceSession(" in launch
    assert "EngineerTracking" not in learner
    host = source("Tools/CloudFinish/Host.cs.txt", ref)
    host = host.replace("// SOURCE", code).replace("public double Fuel = 2;",
        "public double Fuel = 2, SpeedKmh=100; public int IsInPitLane, CompletedLaps;")
    host = host.replace("internal static void Info", "internal static void Warn(string s) => Messages.Add(s);\n"
                        "            internal static void Info")
    host = host.replace("public bool IsLiveDetectRace", "public void SetLastRefuelRate(double r) {}\n"
                        "        public bool IsLiveDetectRace")
    fixture = (HERE / "Cases.cs.txt").read_text(encoding="utf8").replace("// LEARNER", learner)
    files = {name: source(name + ".cs", ref) for name in FILES}
    files.update(Host=host, Cases=fixture)
    return files, epoch, hashlib.sha256(learner.encode()).hexdigest()


def verify(path, epoch, visit):
    out = path / "Logs/LalaPluginData/LalaSessionSummaries"
    def rows(file):
        with file.open(encoding="utf-8-sig", newline="") as stream:
            return list(csv.reader(stream))[1:]
    races = rows(out / "SessionSummary.csv")
    traces = [[int(r[0]) for r in rows(f)] for f in sorted((out / "Traces").glob("*.csv"))]
    assert all(len(r) == 30 and int(r[15]) == 35 for r in races)
    print("Summary litres", [r[20] for r in races], "trace lengths", [len(t) for t in traces])
    if epoch:
        assert [float(r[20]) for r in races] == [9.25, 0, 9.25, 0, 9.25]
        full = list(range(1, 36))
        assert traces == [full, [35], [35], full, full]
        if visit:
            assert all(r[16] == "1" for r in races)
    else:
        assert len(races) == 1 and float(races[0][20]) == 9.25
        assert sum(traces, []) == list(range(1, 35))


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--recordings", type=Path, help="optional private iRacing replay directory")
    args = parser.parse_args()
    windows = inputs(args.recordings)
    vswhere = Path(os.environ["ProgramFiles(x86)"]) / "Microsoft Visual Studio/Installer/vswhere.exe"
    engine = subprocess.check_output([vswhere, "-latest", "-products", "*", "-find",
                                      r"MSBuild\**\Bin\amd64\MSBuild.exe"], text=True).splitlines()[0]
    print(engine)
    seen = {}
    for ref in REFS:
        files, epoch, digest = assembled(ref)
        key = hashlib.sha256(json.dumps(files, sort_keys=True).encode()).hexdigest()
        print(ref, "learner", digest[:12], "fixture", key[:12], "same as", seen.get(key, "-"), flush=True)
        if key in seen:
            continue
        with tempfile.TemporaryDirectory(prefix="core019-") as work:
            path = Path(work)
            for name, data in windows.items():
                with (path / (name + ".csv")).open("w", newline="") as stream:
                    csv.writer(stream).writerows(data)
            for name, data in files.items():
                (path / (name + ".cs")).write_text(data, encoding="utf-8-sig")
            visit = "bool CompletedBoxVisit(" in files["SessionSummaryRuntime"]
            defines = "EPOCH;VISIT" if visit else "EPOCH" if epoch else "BASE"
            (path / "Audit.csproj").write_text(f"""<Project xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
<PropertyGroup><OutputType>Exe</OutputType><AssemblyName>Audit</AssemblyName>
<TargetFrameworkVersion>v4.8</TargetFrameworkVersion><LangVersion>7.3</LangVersion>
<DefineConstants>{defines}</DefineConstants><OutputPath>.</OutputPath><Optimize>true</Optimize>
<UseSharedCompilation>false</UseSharedCompilation></PropertyGroup>
<ItemGroup><Compile Include="*.cs"/><Reference Include="System"/><Reference Include="System.Core"/></ItemGroup>
<Import Project="$(MSBuildToolsPath)/Microsoft.CSharp.targets"/></Project>""")
            subprocess.run([engine, "Audit.csproj", "/p:Configuration=Release", "/nologo", "/v:minimal",
                            "/nr:false"], cwd=work, check=True)
            subprocess.run([path / "Audit.exe"], cwd=work, check=True)
            verify(path, epoch, visit)
            seen[key] = ref


if __name__ == "__main__":
    main()
