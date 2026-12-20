"""Task 017. Disposable source probe, independent of the production build."""
import argparse
import csv
import hashlib
import shutil
import subprocess
import tempfile
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[2]


def git(*args):
    if args[0] == "show" and args[1].startswith("WORK:"):
        return (ROOT/args[1][5:]).read_text(encoding="utf-8-sig")
    return subprocess.check_output(["git", *args], cwd=ROOT).decode("utf-8-sig")


def between(s, a, b):
    start = s.index(a)
    return s[start:s.index(b, start)]


def sources(rev):
    def src(name):
        return git("show", rev + ":" + name + ".cs")
    files = {n + ".cs": src(n) for n in (
        "PitCycleLite PitDebriefEngine DriverAuthority PitObservation EngineerContext "
        "SessionSummaryRuntime SessionSummaryLogger SessionFileManager SessionPlannerSnapshot "
        "SessionSummaryModel SessionTraceLapRow PlannerLiveSessionMatchHelper").split()}
    launch = src("LalaLaunch")
    files["Phase.cs"] = "namespace LaunchPlugin {\n" + between(
        src("RejoinAssistEngine"), "public enum PitPhase", "public enum ThreatLevel") + "}\n"
    boundary = "private void InterruptPitMeasurement(" in launch
    if boundary:
        files["Continuity.cs"] = ("using System; namespace LaunchPlugin { partial class Probe {"
            + between(launch, "private double _pitMeasurementClock", "private readonly PitObservation")
            + "} public partial class PitEngine {"
            + between(src("PitEngine"), "internal void InterruptMeasurement(", "public void Reset()") + "}}")
    if "private bool CompletedSummaryPitVisit(" in launch:
        # Run the exact handoff conditional, counting true service results independently of its index update.
        dispatch = between(launch, "if (pitVisitContinuous && (wasInLane || inLane)", "UpdateFinishTiming(")
        if dispatch.count("CompletedSummaryPitVisit(") != 1:
            raise ValueError("Review Summary visit dispatch")
        if "CompletedSummaryPitVisit(stall," in dispatch:
            # The integrated layer shares the nullable CORE 022 sample. Older revisions read the manager.
            dispatch = "bool? stall=pluginManager?.Stall;" + dispatch
        dispatch = dispatch.replace("CompletedSummaryPitVisit(", "CountService(")
        files["Service.cs"] = ("using System; namespace LaunchPlugin { partial class Probe {"
            + between(launch, "private bool CompletedSummaryPitVisit(", "private double _pitMeasurementClock")
            + between(launch, "private static double SafeReadDouble(", "private static long SafeReadLong(")
            + "void DispatchVisit(PluginManager pluginManager,bool pitVisitContinuous,bool wasInLane,bool inLane){"
            + dispatch + "}}}")
    files["Seams.cs"] = """using System;
namespace LaunchPlugin {
partial class Probe {
""" + "".join(between(launch, a, b) for a, b in [
        ("private void Pit_OnValidPitStopTimeLossCalculated", "private void ProcessTrackMarkerTriggers"),
        ("private static string ResolvePitLossLearningMode", "private static double NormalizeDriveThrough"),
        ("public bool SavePendingPitLaneLossIfAny", "public void End("),
        ("private double NormalizePitDebriefActualTotalLossSeconds", "private void FinalizePitDebriefIfReady")
    ]) + "void Auto(int completedLaps){\n" + between(
        launch, "if (_pitLite != null && _pitLite.ConsumeCandidate(out var lossSec", "int laps = Convert") + (
        "}\nvoid Transition(){\n") + between(launch,
        "InterruptPitMeasurement(); // session token" if boundary else "if (_pitLite != null && _pitLite.ConsumeCandidate(out var scLoss", "_lastSessionId = currentSessionId;") + "}\n}}\n"
    return files


def run(rev, root):
    files = sources(rev)
    print(rev, "subset", hashlib.sha256("".join(files.values()).encode()).hexdigest(), flush=True)
    host = (HERE.parent/"Host.cs.txt").read_text(encoding="utf-8-sig")
    files["Host.cs"] = between(host, "using System;", "    class PluginManager").replace(
        "internal static void Info", "internal static void Debug(string s) {}\n"
        "        internal static void Warn(string s) => Messages.Add(s);\n        internal static void Info").replace(
        "public class FuelCalcs", "public partial class FuelCalcs") + "}"
    files["Probe.cs"] = (HERE/"Probe.cs.txt").read_text(encoding="utf-8")
    define = "EPOCH" if "private void UpdateSummaryFrame(" in git("show", rev + ":LalaLaunch.cs") else ""
    if "internal void SetActualFuel(" in files["PitDebriefEngine.cs"]:
        define += ";ACTUAL_022"
    if "Continuity.cs" in files:
        define += ";CONTINUITY"
    if "Service.cs" in files:
        define += ";SERVICE"
        if "CompletedSummaryPitVisit(bool? stall," in files["Service.cs"]:
            define += ";SHARED_STALL"
    if args.stage in ("C", "C-service"):
        define += ";EXTENDED"
    if args.stage == "C":
        define += ";BOX_VISITS"
    files["Probe.csproj"] = f"""<Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup><TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType>
    <LangVersion>7.3</LangVersion><DefineConstants>{define}</DefineConstants>
    <NuGetAudit>false</NuGetAudit></PropertyGroup>
    <ItemGroup><Reference Include="Newtonsoft.Json" HintPath="$(MSBuildBinPath)/Newtonsoft.Json.dll" /></ItemGroup>
</Project>"""
    for name, content in files.items():
        (root/name).write_text(content, encoding="utf-8")
    subprocess.run(["dotnet", "build", "-c", "Release", "-v:q", "-clp:ErrorsOnly"], cwd=root, check=True)
    binary = root/"bin/Release/net8.0"
    if args.stage:
        subprocess.run(["dotnet", binary/"Probe.dll", "producer"], cwd=root, check=True)
    if args.stage in ("B", "C", "C-service"):
        subprocess.run(["dotnet", binary/"Probe.dll", "continuity"], cwd=root, check=True)
    cases = subprocess.check_output(["dotnet", binary/"Probe.dll"], cwd=root, text=True).split()
    rows = ["case\tvisits\tready\tconsumed\trequests\twrites\tblocked\tsaves\treloads\tfinal\tindex\tloss\trow\ttrace"]
    if args.stage in ("C", "C-service"):
        rows[0] += "\tcompletedBox" if args.stage == "C" else "\tserviced"
    for case in cases:
        work = root/case
        shutil.copytree(binary, work)
        data = subprocess.check_output(["dotnet", "Probe.dll", case], cwd=work, text=True).strip()
        if args.stage in ("C", "C-service"):
            data, serviced = data.rsplit("\t", 1)
        actual, trace = [], []
        for path in work.rglob("*.csv"):
            with path.open(encoding="utf-8-sig", newline="") as f:
                reader = csv.DictReader(f)
                if "Actual_PitStops" in reader.fieldnames:
                    if len(reader.fieldnames) != 30: raise ValueError("Summary schema")
                    actual.extend(r["Actual_PitStops"] for r in reader)
                else:
                    if len(reader.fieldnames) != 9: raise ValueError("Trace schema")
                    trace.extend(r["PitStopIndex"] for r in reader)
        rows.append("\t".join([case, data, ",".join(actual) or "-", ",".join(trace) or "-"]))
        if args.stage in ("C", "C-service"):
            rows[-1] += "\t" + serviced
    return rows


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("revision")
    modes = parser.add_mutually_exclusive_group()
    modes.add_argument("--strict", action="store_true", help="require no extra releases, including after reset")
    modes.add_argument("--stage", choices=["A","B","C","C-service"], help="check the separate corrected matrix")
    modes.add_argument("--observe", action="store_true", help="print observations only")
    args = parser.parse_args()
    revision = "WORK" if args.revision == "WORK" else git("rev-parse", "--verify", "--end-of-options", args.revision+"^{commit}").strip()
    with tempfile.TemporaryDirectory() as tmp:
        rows = run(revision, Path(tmp))
    print("\n".join(rows))
    if args.stage:
        matrix = {"C": "stageC-box", "C-service": "stageC"}.get(args.stage, "stage" + args.stage)
        expected = (HERE/(matrix + ".tsv")).read_text(encoding="utf-8").splitlines()
        if rows != expected:
            import difflib
            raise SystemExit("\n".join(difflib.unified_diff(expected, rows, lineterm="")))
        print(f"PASS stage {args.stage}: {len(rows)-1} scenarios")
    elif args.strict:
        observations = {r["case"]: r for r in csv.DictReader(rows, delimiter="\t")}
        failed = []
        for case, r in observations.items():
            if int(r["ready"]) > int(r["visits"]):
                failed.append(case + " rearmed")
        for case, count in {"fuel":1, "two":2, "ordinary":1, "fixedDTL":1, "repeated":1,
                            "locked":1, "sameDTL":2, "tyres":1, "combined":1, "wet":1,
                            "zero":0, "missing":0, "handover":0, "interrupt":0}.items():
            for field in ("ready", "consumed", "requests", "final"):
                if int(observations[case][field]) != count:
                    failed.append(f"{case} {field} expected {count}")
        for case in ("reset", "rewind", "restart", "cooldown", "resample"):
            if observations[case]["consumed"] != "1":
                failed.append(case + " stale consumption")
        if observations["pending"]["consumed"] != "0":
            failed.append("pending crosses entry")
        if failed:
            raise SystemExit("Producer failures: " + ", ".join(failed))
    elif not args.observe:
        expected = (HERE/"observed.tsv").read_text(encoding="utf-8").splitlines()
        if rows != expected:
            raise SystemExit("Changed baseline observations. Inspect each change, including improvements.")
        print("Matched historical observations (includes known failures).")
