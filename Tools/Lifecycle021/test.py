"""Run identical synthetic inputs through accepted 020 and the current checkout."""
from pathlib import Path
import argparse
import csv
import os
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
sys.path.insert(0, str(ROOT / "Docs/Internal/Audits/Shared_Fuel_019"))
import probe


def execute(path, ref):
    define = "BASELINE" if ref else "CANDIDATE"
    names = ["DriverAuthority", "EngineerContext", "PitObservation"]
    if not ref:
        names += ["PitFuelMeasurement", "PitDebriefEngine"]
    if os.name != "nt":
        # Advisory Cloud run. Keep the Windows Framework compiler path below.
        for name in names:
            file = name + ".cs"
            (path / file).write_bytes((ROOT / file).read_bytes())
        (path / "Probe.csproj").write_text(f"""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <LangVersion>7.3</LangVersion>
    <DefineConstants>{define}</DefineConstants>
  </PropertyGroup>
</Project>""", encoding="utf8")
        subprocess.run(["dotnet", "build", "-c", "Release", "--disable-build-servers", "-v:q"],
                       cwd=path, check=True)
        subprocess.run(["dotnet", "bin/Release/net8.0/Probe.dll"], cwd=path, check=True)
        return

    vswhere = Path(os.environ["ProgramFiles(x86)"]) / "Microsoft Visual Studio/Installer/vswhere.exe"
    csc = subprocess.check_output([vswhere, "-latest", "-products", "*", "-find",
                                   r"MSBuild\**\Bin\Roslyn\csc.exe"], text=True).splitlines()[0]
    subprocess.run([csc, "/nologo", "/langversion:7.3", "/optimize+", "/out:Probe.exe",
                    "/define:" + define, "Probe.cs", *(ROOT / (n + ".cs") for n in names)],
                   cwd=path, check=True)
    subprocess.run([path / "Probe.exe"], cwd=path, check=True)


def run(ref, windows):
    src = probe.source("LalaLaunch.cs", ref)

    def cut(start, end):
        i = src.index(start)
        return src[i:src.index(end, i)]

    code = cut("private enum RefuelRateSaveOutcome", "public bool SaveRefuelRateToActiveProfile(")
    code += cut("private bool _isRefuelling =", "private enum TyreLearnState")
    code += cut("private int _lapDetectorLastCompleted =", "private DateTime _lapDetectorLastLogUtc")
    code += cut("private bool IsSessionRunningForLapDetector(", "private bool ShouldLogLapDetector(")
    if not ref:
        code += cut("private bool _fuelRaceProgressed", "private bool _isRefuelling =")
        assert (src.index("bool flowContinuous = ObserveFuelFrame(")
                < src.index("ResetPitDebrief(_pit.PitEntryLineDebriefSerial);") < src.index("_pit.Update(data,")
                < src.index("UpdateFinishTiming(\n") < src.index("bool refuelCooldownActive ="))
        assert "bool sessionTokenChanged = hasUsableSessionToken &&" in src
        assert "if (sessionTypeChanged)" in src
    legacy = cut("bool refuelCooldownActive =", "// Consume PitEngine")
    assert src.count("SessionSummaryRuntime.OnFuelAdded(") == 1
    assert "if (completedLapsNow > _lastCompletedFuelLap)" in src
    if not ref:
        phase = probe.source("RejoinAssistEngine.cs", None).split("public enum PitPhase")[1].split("}")[0]
        code += "readonly PitFuelMeasurement actual = new PitFuelMeasurement();"
    host = probe.source("Tools/Refuel020/Cases.cs.txt", ref)
    cases = (HERE / "Cases.cs.txt").read_text(encoding="utf8")
    cases = cases.replace("// LEGACY", legacy).replace("// BURN", cut("double fuelUsed = (", "// 1) Global"))
    if not ref:
        debrief = cut("private double _pitBoxDebriefLatchedTargetSec", "private bool _pitBoxTargetLatched")
        debrief += cut("private string _pitBoxLastCompletedRepairInfluence", "private double _pitBoxLastDeltaSec")
        debrief += cut("private bool _pitBoxLastDeltaValid", "private const double PitBoxTargetLatch")
        debrief += cut("private bool _pitDebriefBoxCountdownFinalizeDiagLogged", "private const double PitDebriefFuel")
        debrief += cut("private void ResetPitDebrief(", "private double GetPitDebriefFuelTargetEvidence")
        debrief += cut("private bool _pitDebriefWasInBox", ";") + ";"
        dispatch = cut("if (confirmedRaceRestart)\n                ResetPitDebrief", "bool wasInLane = _pit.")
        cases = cases.replace("// DEBRIEF", debrief).replace("// DISPATCH", dispatch)
    host = host.replace("static void Main()", "static void Controls020()").replace("// SOURCE", code + cases)
    if not ref:
        host += "\nnamespace LaunchPlugin { public enum PitPhase" + phase + "} }"
    with tempfile.TemporaryDirectory(prefix="lifecycle021-") as work:
        path = Path(work)
        for name, rows in windows.items():
            with (path / (name + ".csv")).open("w", newline="") as stream:
                csv.writer(stream).writerows(rows)
        (path / "Probe.cs").write_text(host, encoding="utf-8-sig")
        execute(path, ref)


parser = argparse.ArgumentParser()
parser.add_argument("--recordings", type=Path)
windows = probe.inputs(parser.parse_args().recordings)
run("7c3631b6e0955e86a6ae1e2fea8c6b217e4158af", windows)
run(None, windows)
