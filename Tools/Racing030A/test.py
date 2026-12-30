"""Exercise production resolver, authority, crossing and per-lap gates. Optional private windows."""
from pathlib import Path
import os
import subprocess
import sys
import tempfile

here = Path(__file__).resolve().parent
root = here.parents[1]
vs = Path(os.environ["ProgramFiles(x86)"]) / "Microsoft Visual Studio/Installer/vswhere.exe"
csc = subprocess.check_output([vs, "-latest", "-products", "*", "-find",
                               r"MSBuild\**\Bin\Roslyn\csc.exe"], text=True).splitlines()[0]
src = (root / "LalaLaunch.cs").read_text(encoding="utf-8-sig")


def cut(start, end):
    i = src.index(start)
    return src[i:src.index(end, i)]


source = cut("private enum RefuelRateSaveOutcome", "public bool SaveRefuelRateToActiveProfile(")
source += "object _pendingLap; double _lastLapTimeSec;"
source += cut("private bool _fuelRaceProgressed", "private enum TyreLearnState")
source += cut("private int _lapDetectorLastCompleted =", "private DateTime _lapDetectorLastLogUtc")
source += cut("private bool IsSessionRunningForLapDetector(", "private bool ShouldLogLapDetector(")
source += cut("private void MaybeWritePropertySnapshotPerLap(", "private void StopSnapshotAutomationOnFailure(")
assert "if (lapCrossed)" in src and src.count("MaybeWritePropertySnapshotPerLap(sessionTime,") == 2
assert src.count("MaybeWritePropertySnapshotPerLap(sessionTime, lapCrossed, completedLapsNow);") == 1
assert src.count("MaybeWritePropertySnapshotPerLap(sessionTime, true, completedLaps);") == 1
assert src.index("_driverCheckeredSessionTime = sessionTime;") < src.index("MaybeWritePropertySnapshotPerLap(sessionTime, true,") < src.index("SessionSummaryRuntime.OnDriverCheckered(")
cases = (root / "Tools/Lifecycle021/Cases.cs.txt").read_text().split("double Deadline =>")[0]
source += cut("private static EngineerContext.HostEvidence ReadHostEvidence", "public void DataUpdate(")
source += cut("private sealed class ConditionPace", "private TimeSpan _lastSeenBestLap")
source += cut("private readonly List<double> _recentDryFuelLaps", "// Fuel burn analysis is")
source += cut("private static bool HasFreshBurn(", "private void UpdateStableFuelPerLap(")
source += cases.replace("double SpeedKmh => 100", """double SpeedKmh;
            public bool GameRunning = true, GameReplay, GamePaused;
            public string ReplayMode""")
source += (here / "Learning.cs.txt").read_text().replace("// FUEL", cut(
    "var window = recordWetFuel ?", "_usingFallbackFuelProfile = false;")).replace("// DRY", cut(
    "trackRecord.DryFuelSampleCount = _validDryLaps;", "if (!_dryFuelPersistLogged)")).replace("// PACE", cut(
    "int paceSamples = matchingPace.Count;", "string trackLabel = !string.IsNullOrWhiteSpace(trackRecord.DisplayName)"))
source += (here / "Windows.cs.txt").read_text().replace("// CROSSING", cut(
    "bool crossed = DetectLapCrossing(", "// Unfreeze once"))
host = (root / "Tools/Refuel020/Cases.cs.txt").read_text()
host = host.replace("static void Main()", "static void Unused()").replace("// SOURCE", source)
with tempfile.TemporaryDirectory(prefix="Racing030A-") as tmp:
    path = Path(tmp)
    (path / "Probe.cs").write_text("using System.Collections.Generic;\n" + host, encoding="utf-8-sig")
    subprocess.run([csc, "/nologo", "/langversion:7.3", "/platform:x86", "/optimize+",
                    "/nowarn:0169,0414,0649", "/out:Probe.exe", "Probe.cs",
                    *(root / (n + ".cs") for n in ("EngineerContext", "DriverAuthority", "PitObservation"))],
                   cwd=path, check=True)
    subprocess.run([path / "Probe.exe", *(Path(a).resolve() for a in sys.argv[1:])], cwd=path, check=True)
