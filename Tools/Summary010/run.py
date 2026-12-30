"""TASK 010. Characterize main's v2 seam, including known defects, in temporary storage."""
import argparse
from collections import Counter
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


def inspect_candidate(folder):
    header, race, replay, late, live, manual, wrong_track, auto, missing = rows(folder / "SessionSummary.csv")
    assert header == HEADER
    for row in (race, replay, late, live, manual, wrong_track, auto, missing):
        assert len(row) == 30 and row[0] == "v2" and row[2] == "Race"
        assert re.fullmatch(r"\d{4}-\d\d-\d\dT\d\d:\d\d:\d\d\.\d{7}Z", row[1])
    assert race[3:] == ['A, "wet"\r\nB', "Car", "Track", "Wet", "22.5", "9.5", "24.5",
                        "2", "1", "91.5", "3.25", "85.5", "4", "2", "11.5", "400",
                        "10", "7", "1", "16", "4", "100", "90.5", "3.5", "", "2", "1"], race
    assert replay[3:] == ["B", "Other", "Road", "Wet", "40", "9.5", "0", "0", "0", "91.5",
                          "3.25", "85.5", "2", "0", "0", "200", "3", "0", "0", "3", "1.5",
                          "100", "", "", "", "0", "0"], replay
    # Direct writer calls bypass the frame-level eligibility policy.
    assert late[3:] == ["", "C", "T"] + [""] * 9 + [
        "8", "", "0", "200", "6", "0", "2", "4", "0.5", "25", "", "", "", "0", "0"], late
    for row in (live, manual, wrong_track, auto, missing):
        assert row[15:] == ["4", "", "0", "400", "10", "0", "1", "9", "2.25", "100",
                           "", "", "", "0", "0"], row
    for row in (live, manual):
        assert row[3:15] == ["Green plan"] + race[4:15], row
    for row in (wrong_track, auto, missing):
        assert row[3:15] == ["", "Car", "Track"] + [""] * 9, row

    # Compare whole files independently of second boundaries or collision suffixes.
    actual = Counter()
    for path in (folder / "Traces").glob("SessionTrace_*.csv"):
        columns, *laps = rows(path)
        assert columns == ("LapNumber LapTimeSeconds FuelRemaining StableFuelPerLap FuelConfidence "
                           "LapsRemainingEstimate PitStopIndex PitStopPhase AfterZeroUsageSeconds").split()
        match = re.fullmatch(r"SessionTrace_(.+)_\d{8}_\d{6}(?:_\d+)?", path.stem)
        assert match, path
        actual[match[1], tuple(map(tuple, laps))] += 1

    def lap(number, stops):
        return (str(number), "90.25", "8.5", "3.25", "85", "2.5", str(stops), "Out,lap", "7.25")

    expected = Counter({
        ("Car_Track", (lap(1, 0), lap(2, 1), lap(3, 2), ("4", "", "1", "", "", "0", "", "", ""))): 1,
        ("Other_Road", (lap(2, 0),)): 1,
        ("X_Y", (lap(1, 1),)): 1,
        ("C_T", (("8", "", "2", "", "", "0", "", "", ""),)): 1,
        ("Car_Track", (("4", "100", "1", "", "", "0", "", "", ""),)): 5,
    })
    assert actual == expected, (expected - actual, actual - expected)
    print("PASS #971 planner selection, frozen v2 rows, reopen guard and isolated traces")


def run(root, candidate):
    with tempfile.TemporaryDirectory(prefix="summary010-") as tmp:
        path = Path(tmp)
        for name in ("SessionSummaryRuntime", "SessionSummaryLogger", "SessionSummaryModel",
                     "SessionFileManager", "SessionPlannerSnapshot", "SessionTraceLapRow"):
            shutil.copy(root / (name + ".cs"), path)
        if candidate:
            shutil.copy(root / "PlannerLiveSessionMatchHelper.cs", path)
        source = (HERE / "Fixture.cs.txt").read_text(encoding="utf-8")
        define = "#define SUMMARY_971\n" if candidate else ""
        (path / "Fixture.cs").write_text(define + source, encoding="utf-8")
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
        check = inspect_candidate if candidate else inspect
        check(binary / "Logs/LalaPluginData/LalaSessionSummaries")


def main():
    if not __debug__:
        raise SystemExit("Run without -O")
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--candidate-root", type=Path, help="also check a trusted #971 or later worktree")
    args = parser.parse_args()
    candidate = "CaptureGreen(" in (ROOT / "SessionSummaryRuntime.cs").read_text(encoding="utf-8-sig")
    print("Candidate controls" if candidate else "Legacy controls", ROOT, flush=True)
    run(ROOT, candidate)
    if args.candidate_root:
        root = args.candidate_root.resolve()
        print("Candidate controls", root, flush=True)
        run(root, True)


if __name__ == "__main__":
    main()
