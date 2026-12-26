"""CORE 025A. Compile each pinned revision separately. No downloads or checkout changes."""
import argparse
import csv
import shutil
from pathlib import Path
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
REVS = {
    "main": "a0c7a37041b4a420c2621bf3f466c76e8a8524d4",
    "956": "24f3e4afa54f6ecec7eda64531517e2d3df04393",
    "968": "46c822d552b8cf98435c49c92ca9419244d6be71",
    "1014": "9e146a314220bbd2e31d9b161409b8d6690f64d4",
    "971": "6823dcd129ac7b2f901569529e9c2d0cca83b1d9",
    "995": "c2ba541e824dcd252e87de45b7b18ff93a43789f",
    "996": "53136cfe8e825373cbf6b2c82fce043820b89edc",
    "1020": "20f7687c7d46a5790ffc068258e0effa7f23c5c8",
    "1022": "e536e2df9a1e503112763a59a75e2820411c6919",
}


def cut(src, start, stop):
    if src.count(start) != 1:
        raise ValueError(f"Expected one {start!r}, got {src.count(start)}")
    i = src.index(start)
    return src[i:src.index(stop, i)]


def build(label, out):
    sha = REVS[label]

    def source(path):
        return subprocess.check_output(["git", "--no-lazy-fetch", "show", f"{sha}:{path}"], cwd=ROOT).decode(
            "utf-8-sig").replace("\r\n", "\n")

    def cs(name):
        return source(name + ".cs")

    def put(name, body):
        (out / (name + ".cs")).write_text(body, encoding="utf-8")

    launch = cs("LalaLaunch")
    display = cs("EngineerDisplay")
    held = "internal void ObserveService(" in cs("EngineerSession")
    pit = "private bool ObservePitMeasurement(" in launch
    summary = "static bool ObserveFrame(" in cs("SessionSummaryRuntime")
    comparison = "sampleOnly" in display
    if (held != (label in ("956", "968", "1014")) or pit != (label in ("995", "996"))
            or summary != (label in ("971", "995", "996")) or comparison != (label == "1014")):
        raise ValueError("Unexpected candidate boundaries")
    flags = [key for key, val in (("HELD", held), ("PIT995", pit),
             ("SUMMARY_971", summary), ("COMPARISON", comparison)) if val]

    names = """DriverAuthority PitObservation PitFuelMeasurement PitCycleLite PitDebriefEngine
        EngineerSession EngineerOperations EngineerTrial EngineerPlan EngineerOverview
        EngineerCompetitors CarSASlot CarSAStyleResolver StintFuelMath PitServiceTimeModel
        SessionSummaryRuntime SessionSummaryLogger SessionSummaryModel SessionFileManager
        SessionTraceLapRow SessionPlannerSnapshot PlannerLiveSessionMatchHelper""".split()
    if comparison:
        names += ["EngineerComparisons", "EngineerEnvironment", "EngineerGapTrend"]
    if "H2HEngine." in display:
        names.append("H2HEngine")
        sector = cut(cs("CarSAEngine"), "public struct FixedSectorValue",
                     "private sealed class FixedSectorCacheEntry")
        put("Sectors", "namespace LaunchPlugin { public class CarSAEngine {" + sector + "} }")
    for name in names:
        put(name, cs(name))
    # Substitute the monotonic clock only. No sleeping or mutation of prior frames.
    put("EngineerContext", "using Stopwatch = LaunchPlugin.Clock025;\n" + cs("EngineerContext"))
    put("EngineerDisplay", display)
    owner = cs("Opponents")
    put("Rows", "namespace LaunchPlugin { public partial class OpponentsEngine {" +
        cut(owner, "public class NativeCarRow", "public class OpponentOutputs") +
        cut(owner, "public class OpponentTargetOutput", "public class PitExitSnapshot") + "} }")
    inputs = source("Tools/Summary010/Fixture.cs.txt").split("    static class Fixture")[0]
    inputs = inputs[inputs.index("namespace LaunchPlugin"):]
    put("Inputs", inputs + cut(cs("RejoinAssistEngine"), "public enum PitPhase", "\n    }") + "} }")

    # Keep source decisions intact, including differing exception policies and read order.
    def part(start, stop):
        return cut(launch, start, stop)

    methods = [
        part("private void PushLiveSnapshotIdentity(", "private string GetCanonicalTrackKeyForMarkers"),
        part("private void TriggerShiftAssistTestBeep()", "private void EvaluateShiftAssist("),
        part("private bool IsShiftAssistReplayAudioSuppressed(", "private int ResolveShiftAssistMaxForwardGears"),
        part("private static bool TryReadNullableInt(object raw", "private static float[] SafeReadFloatArray"),
        part("private static bool? TryReadNullableBool(object value)", "private int ReadTrackWetness("),
        part("private bool _fuelRaceProgressed", "private enum TyreLearnState"),
        part("private enum RefuelRateSaveOutcome", "public bool SaveRefuelRateToActiveProfile("),
        part("private int _lapDetectorLastCompleted =", "private DateTime _lapDetectorLastLogUtc"),
    ]
    if label == "1022":
        flags.append("GUIDANCE")
    summary_reader = ('SafeReadBool(pluginManager, "DataCorePlugin.GameData.IsReplay", false)' if summary else
                      'Convert.ToBoolean(pluginManager.GetPropertyValue("DataCorePlugin.GameData.IsReplay") ?? false)')
    if summary_reader not in launch:
        raise ValueError("Summary replay reader changed")
    if summary:
        methods.extend([part("private static bool SafeReadBool(", "private static int ResolveShiftAssistRedlineRpm("),
                        part("private static bool TryCoerceBool(", "private bool TryResolveSetupFuelLevelLitres(")])
    methods.append("bool SummaryFlag(PluginManager pluginManager) => " + summary_reader + ";")
    completed_box = "private bool CompletedSummaryPitVisit(" in launch
    if completed_box:
        flags.append("BOX996")
        methods.append(part("private bool CompletedSummaryPitVisit(", "private double _pitMeasurementClock"))
    pit_var = "pitVisitContinuous" if completed_box else "pitMeasurementContinuous"
    pit_call = f"bool {pit_var} = ObservePitMeasurement("
    if pit:
        methods.append(part("private double _pitMeasurementClock", "private readonly PitObservation _pitObservation"))
    order = ["_engineer.Update(data.GameRunning", "if (!data.GameRunning || data.NewData == null)",
             "bool replayActive = IsReplayActiveForSnapshot", "Engineer.Update(pitSubject,",
             "bool flowContinuous = ObserveFuelFrame(", "_pit.Update(data,", "_actualFuel.Observe(",
             "SessionSummaryRuntime.OnFuelAdded(", "UpdateFinishTiming(\n",
             "UpdateRefuelLearning(pitSubject,", "Engineer.SetInputs(CaptureEngineerInputs(", "Engineer.Publish(pitSubject,"]
    if pit:
        order.insert(4, pit_call)
    if held:
        order.insert(8, "Engineer.ObserveService(pitSubject,")
    offset = launch.index("public void DataUpdate(")
    for marker in order:
        offset = launch.index(marker, offset) + len(marker)
    # The host supplies token, phase, capacity, lane and surface inputs. Compile the
    # actual transition, ownership, measurement and service dispatch expressions.
    accounting_end = ("if (_actualFuel.Started || fuelVisit" if held else
                      "if (pitVisitContinuous && (wasInLane || inLane)" if completed_box else "UpdateFinishTiming(")
    blocks = {
        "METHODS": "\n".join(methods),
        "TRAVEL": cut(cs("PitEngine"), "internal void InterruptMeasurement(", "public void Reset()") if pit else "",
        "CONTEXT": part("_engineer.Update(data.GameRunning", "if (_driverAuthority.Revoked)\n"),
        "DISCONNECT": part("if (!data.GameRunning || data.NewData == null)\n            {",
                           "SessionType = 0;"),
        "MODE": part("bool replayActive = IsReplayActiveForSnapshot", "string normalizedSnapshotSessionType"),
        "REFRESH": part("if (_driverAuthority.Controls) PushLiveSnapshotIdentity(", "UpdateLiveSurfaceSummary("),
        "PIT": part(pit_call, "double currentFuel =") if pit else "",
        "LITE": part(f"if (!{pit_var}) _pitLite?.ResetCycle();" if pit else
                     "if (!_driverAuthority.Samples || !_pitObservation.Learn) _pitLite?.ResetCycle();",
                     "bool pitEntryEdge ="),
        "BOX": part("if (pitVisitContinuous && (wasInLane || inLane)", "UpdateFinishTiming(") if completed_box else "",
        "FLOW": part("bool flowContinuous = ObserveFuelFrame(", "bool wasInLane ="),
        "ACTUAL": part("var fuelVisit = _actualFuel.Observe(", accounting_end),
        "SERVICE": part("if (_actualFuel.Started || fuelVisit", "UpdateFinishTiming(") if held else "",
        "LEARN": part("UpdateRefuelLearning(pitSubject,", "// Save exactly once at the S/F"),
    }
    host = (HERE / "Host.cs.txt").read_text(encoding="utf-8")
    for key, code in blocks.items():
        marker = "// INSERT " + key
        if host.count(marker) != 1:
            raise ValueError(marker)
        host = host.replace(marker, code.rstrip())
    put("Host", host)
    put("Cases", (HERE / "Cases.cs.txt").read_text(encoding="utf-8"))
    put("Recovery", (HERE / "Recovery.cs.txt").read_text(encoding="utf-8"))
    put("Visits", (HERE / "Visits.cs.txt").read_text(encoding="utf-8"))
    # Direct Roslyn invocation needs no restore, global tools, WPF or build server.
    versions = subprocess.check_output(["dotnet", "--list-sdks"], text=True).splitlines()
    line = next((x for x in reversed(versions) if x.startswith("8.0.")), None)
    if not line:
        raise SystemExit("Install a stable .NET 8 SDK before running the offline fixture")
    version, root = line.split(" [", 1)
    sdk = Path(root.rstrip("]")) / version
    packs = sdk.parents[1] / "packs" / "Microsoft.NETCore.App.Ref"
    ref = max(packs.glob("8.0.*"), key=lambda p: int(p.name.split(".")[-1])) / "ref/net8.0"
    references = [sdk / "Newtonsoft.Json.dll", *sorted(ref.glob("*.dll"))]
    subprocess.run(["dotnet", sdk / "Roslyn/bincore/csc.dll", "-nologo", "-langversion:7.3",
                    "-nowarn:0169,0414,0649", "-optimize+", "-out:Probe.dll",
                    "-define:" + ";".join(["OFFLINE"] + flags),
                    *["-r:" + str(p) for p in references], *sorted(out.glob("*.cs"))], cwd=out, check=True)
    (out / "Probe.runtimeconfig.json").write_text(
        '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.0"}}}')
    shutil.copyfile(references[0], out / "Newtonsoft.Json.dll")
    subprocess.run(["dotnet", "Probe.dll", label], cwd=out, check=True)
    path, = out.glob("Logs/**/SessionSummary.csv")
    with path.open(encoding="utf-8-sig", newline="") as stream:
        header, *rows = csv.reader(stream, strict=True)
    expected = ["consistent", "absent"] + ([] if summary else ["change"])
    if (len(header) != 30 or header[4] != "CarIdentifier" or [r[4] for r in rows] != expected
            or any(len(r) != 30 or r[0] != "v2" or r[15] != "4" for r in rows)):
        raise ValueError(f"{label} unexpected Summary rows: {len(rows)}")
    print(f"{label} Summary v2 rows {len(rows)}", flush=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("labels", nargs="*", help="default all, or main and/or PR numbers")
    parser.add_argument("--refs", action="store_true", help="print pinned object IDs without compiling")
    args = parser.parse_args()
    for label in args.labels:
        if label not in REVS:
            parser.error(f"Unknown label {label}. Choose from {', '.join(REVS)}")
    for label in args.labels or REVS:
        if args.refs:
            print(REVS[label])
            continue
        print(label, REVS[label], flush=True)
        with tempfile.TemporaryDirectory(prefix="replay025-") as tmp:
            build(label, Path(tmp))
