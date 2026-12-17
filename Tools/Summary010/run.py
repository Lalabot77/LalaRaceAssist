"""TASK 010. Characterize main's v2 seam, including known defects, in temporary storage."""
import csv
import os
from pathlib import Path
import re
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
HEADER = """SchemaVersion RecordedAtUtc SessionType PresetName CarIdentifier TrackKey
Planner_TrackCondition Planner_TotalFuelNeeded_L Planner_EstDriveTimeAfterTimerZero_Sec
Planner_EstTimePerStop_Sec Planner_RequiredPitStops Planner_LapsLappedExpected
Profile_AvgLapTimeSec Profile_FuelAvgPerLap_L Profile_BestLapTimeSec Actual_LapsCompleted
Actual_PitStops Actual_AfterZeroSeconds Actual_TotalTimeSec Actual_FuelStart_L
Actual_FuelAdded_L Actual_FuelFinish_L Actual_FuelUsed_L Actual_AvgFuelPerLap_L_AllLaps
Actual_AvgLapTimeSec_AllLaps Actual_AvgLapTimeSec_ValidLaps Actual_AvgFuelPerLap_L_ValidLaps
Actual_LapsLapped Actual_ValidPaceLapCount Actual_ValidFuelLapCount""".split()


def rows(path):
    with path.open(encoding="utf-8-sig", newline="") as stream:
        return list(csv.reader(stream, strict=True))


def inspect(folder):
    header, race, replay, reopened, late = rows(folder / "SessionSummary.csv")
    assert header == HEADER
    for row in (race, replay, reopened, late):
        assert len(row) == 30 and row[0] == "v2" and row[2] == "Race"
        assert re.fullmatch(r"\d{4}-\d\d-\d\dT\d\d:\d\d:\d\d\.\d{7}Z", row[1])
    assert race[3:] == ['A, "wet"\r\nB', "Car", "Track", "Wet", "22.5", "9.5", "24.5",
                        "2", "1", "91.5", "3.25", "85.5", "4", "2", "11.5", "400",
                        "10", "7", "1", "16", "4", "100", "90.5", "3.5", "", "2", "1"], race
    assert replay[9:12] == ["0"] * 3 and replay[15:23] == ["2", "0", "0", "200", "3", "0", "0", "3"]
    assert reopened[6:15] == [""] * 9 and reopened[15:24] == [
        "2", "", "0", "", "NaN", "0", "", "", ""]
    assert late[15:] == ["8", "", "0", "200", "6", "0", "2", "4", "0.5", "25",
                         "", "", "", "0", "0"]
    print("PASS v2 order, escaping, units, frozen plan, two stops, independent counts and reset")
    print("KNOWN replay persisted twice after reopen, NaN start, late partial totals / full distance")
    trace, = (folder / "Traces").glob("SessionTrace_*.csv")
    columns, *laps = rows(trace)
    assert columns == ("LapNumber LapTimeSeconds FuelRemaining StableFuelPerLap FuelConfidence "
                       "LapsRemainingEstimate PitStopIndex PitStopPhase AfterZeroUsageSeconds").split()
    assert [r[0] for r in laps] == ["1", "2", "3", "2", "1"]
    assert laps[2] == ["3", "90.25", "8.5", "3.25", "85", "2.5", "2", "Out,lap", "7.25"]
    print("KNOWN one shared trace, final callback lost, rewind ignored, abandoned lap retained")


def main():
    if not __debug__:
        raise SystemExit("Run without -O")
    with tempfile.TemporaryDirectory(prefix="summary010-") as tmp:
        path = Path(tmp)
        for name in ("SessionSummaryRuntime", "SessionSummaryLogger", "SessionSummaryModel",
                     "SessionFileManager", "SessionPlannerSnapshot", "SessionTraceLapRow"):
            shutil.copy(ROOT / (name + ".cs"), path)
        shutil.copy(HERE / "Fixture.cs.txt", path / "Fixture.cs")
        (path / "NuGet.Config").write_text("<configuration><packageSources><clear/></packageSources></configuration>")
        (path / "Summary.csproj").write_text("""<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup><TargetFramework>net8.0</TargetFramework><LangVersion>7.3</LangVersion>
<OutputType>Exe</OutputType><UseSharedCompilation>false</UseSharedCompilation></PropertyGroup>
</Project>""")
        env = dict(os.environ, DOTNET_CLI_HOME=tmp, DOTNET_NOLOGO="1",
                   DOTNET_CLI_TELEMETRY_OPTOUT="1", NUGET_PACKAGES=str(path / "packages"))
        subprocess.run(["dotnet", "build", "-c", "Release", "--disable-build-servers"],
                       cwd=path, env=env, check=True)
        binary = path / "bin/Release/net8.0"
        subprocess.run(["dotnet", binary / "Summary.dll"], cwd=path, env=env, check=True)
        inspect(binary / "Logs/LalaPluginData/LalaSessionSummaries")


if __name__ == "__main__":
    main()
