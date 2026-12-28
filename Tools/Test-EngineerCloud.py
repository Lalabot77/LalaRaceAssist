"""Run the synthetic Engineer regression body without the Windows host.

Compile temporary copies only. Omit the live Opponents adapter, WPF, package bindings and private recording runner.
No simulator assemblies, substitute implementations or NuGet downloads.
"""
import os
import sys
from pathlib import Path
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[1]


def omit(text, first, following):
    assert text.count(first) == 1 and text.count(following) == 1, first
    start = text.index(first)
    return text[:start] + text[text.index(following, start):]


def source(name):
    return (ROOT / (name + ".cs")).read_text(encoding="utf-8-sig")


def check_bindings(out):
    from zipfile import ZipFile
    import json
    import re

    fields = set((out / "fields").read_text().splitlines())
    actions = set((out / "actions").read_text().splitlines())
    launch = source("LalaLaunch")
    if 'AttachCore("RE.AutoPit"' in launch:
        fields.add("RE.AutoPit")
    for name in ("Acknowledge", "DismissPit", "TrafficScale"):
        if 'AddAction("RE.' + name + '"' in launch:
            actions.add(name)

    if 'if (propertyName.StartsWith("RE.", StringComparison.Ordinal)) return "CarOppH2H";' not in launch:
        raise ValueError("Review RE Property Snapshot grouping")
    for prefix in ("Ahead", "Behind", "Leader"):
        if "RE." + prefix + ".LastLap" not in fields:
            raise ValueError("Missing lap presentation property")

    refs, used = set(), set()

    def visit(value):
        if isinstance(value, list):
            for child in value:
                visit(child)
        elif isinstance(value, dict):
            for key, child in value.items():
                if key == "Expression" and isinstance(child, str):
                    # Dynamic $prop prefixes end in a dot. Only complete literals are registrations.
                    refs.update(re.findall(r"""LalaLaunch\.(RE\.[\w.]*\w)(?=\]|['"](?!\s*\+))""", child))
                    for prefix in re.findall(r"""LalaLaunch\.(RE\.[\w.]+)['"]\s*\+""", child):
                        if not any(name.startswith(prefix) for name in fields):
                            raise ValueError("Unknown dynamic RE prefix " + prefix)
                elif key == "TriggerAction" and str(child).startswith("LalaLaunch.RE."):
                    used.add(child[len("LalaLaunch.RE."):])
                else:
                    visit(child)

    with ZipFile(ROOT / "Dash Files/Lala-Race Engineer.simhubdash") as archive:
        # Both exits retire tablet input without discarding working values. Navigation remains local to the screen.
        screens = json.loads(archive.read("Lala-Race Engineer/Lala-Race Engineer.djson"))["Screens"]
        ids = {screen["ScreenId"]: screen["Name"] for screen in screens}
        def buttons(items):
            for item in items:
                if item.get("Behavior"):
                    yield item
                yield from buttons(item.get("Childrens", []))
        confirm, = [screen for screen in screens if screen["Name"] == "Confirm"]
        exits = [(ids[b["Behavior"]["Settings"]["ScreenId"]], b.get("TriggerAction"))
                 for b in buttons(confirm["Items"])]
        if sorted(exits) != [("Overview", "LalaLaunch.RE.CloseFuel"), ("Traffic", "LalaLaunch.RE.CloseFuel")]:
            raise ValueError(f"Confirm exit does not close the tablet: {exits}")
        for name in archive.namelist():
            if name.endswith(".djson"):
                visit(json.loads(archive.read(name).decode("utf-8-sig")))
    if not refs or not used or refs - fields or used - actions:
        raise ValueError(f"Check RE bindings: {refs - fields}, {used - actions}")
    print(f"PASS {len(refs)} RE properties (including JS), {len(used)} RE actions in Engineer archive")


def owner_probes(out):
    """Characterize shared defects separately. No simulator types or duplicate selectors."""
    def block(s, first, following):
        assert s.count(first) == 1, first
        start = s.index(first)
        return s[start:s.index(following, start)]

    c, m = source("CarSAEngine"), source("MessagingSystem")
    # H2H needs only the two real sector declarations from CarSA.
    sector = block(c, "public struct FixedSectorValue", "private sealed class FixedSectorCacheEntry")
    (out / "Sectors.cs").write_text("namespace LaunchPlugin { public class CarSAEngine {" + sector + "} }")
    (out / "H2HEngine.cs").write_text(source("H2HEngine"))
    pieces = [
        """using System;
using System.Collections.Generic;
using System.Globalization;
using LaunchPlugin;
internal partial class OwnerCases {""",
        block(source("LalaLaunch"), "private static bool TryReadTelemetryIntArray(", "private static string ResolveRawTelemetryReadMode(")
        .replace("PluginManager pluginManager", "Func<string, object> pluginManager")
        .replace("pluginManager.GetPropertyValue(", "pluginManager("),
        block(source("LalaLaunch"), "private static bool TryConvertToIntArray(", "private static bool ReadFlagBool("),
        block(c, "private const int TrackSurfaceUnknown", "private static bool IsOnTrackSurface("),
        block(c, "private sealed class CarSA_CarState", "public struct CheckpointTruthDiagnosticSnapshot"),
        block(c, "internal static void GetCompromisedFlagBits(", "private static bool IsRacingFromOpponents"),
        block(c, "private static void UpdateStatusEText(", "// === CSV"),
        # Only the flag update, NIW grace and lap reset. No sector cache.
        "void Sample(int[] carIdxSessionFlags, int[] carIdxLap, double sessionTimeSec) {",
        block(c, "const double niwGraceSec", "bool prevWasPitArea"),
        block(c, "state.Lap = (carIdxLap", "state.LapDistPct ="),
        block(c, "bool inWorldNow = state.TrackSurfaceRaw", "bool pitAreaNow"),
        block(c, "if (inWorldNow)\n                {\n                    state.LastInWorldSessionTimeSec",
              "if (!hasLapPct)").replace("ClearFixedSectorCacheForCar(carIdx);", ""),
        block(c, "bool lapAdvanced = prevLap != int.MinValue", "if (state.HasStartLap"),
        block(c, "state.LastLapSeen = state.Lap;", "\n"),
        "}}",
        # Include real slot selection, pit/penalty priority, mirrors and text.
        # End before class status and bypass session/hot-cool policy.
        "void Display(CarSASlot slot, bool isAhead = true) {",
        block(c, "CarSA_CarState carState = null;", "else if (IsSameClass(slot, playerClassColor))"),
        block(c, "if (carState != null)\n            {\n                slot.OutLapActive", "if (allowHotCool)"),
        block(c, "slot.StatusE = statusE;\n            slot.StatusEReason = statusEReason;", "private bool IsHotCoolSessionActive"),
        block(m, "public double WarnSeconds", "// --- MsgCx placeholders"),
        block(m, "private DateTime _lastHitUtc", "public void Update("),
        # Supply plain observations and a property reader at the host boundary.
        # Display label lookup, host gate and unrelated MsgCx timers are excluded.
        """void Select(DateTime now, Func<string, object> pm, string myClass, List<Observation> behind) {""",
        block(m, "var gate = WarnSeconds", "// SimHub OpponentsBehindOnTrack"),
        block(m, "if (behind != null", "// --- MsgCx helpers")
            .replace("ResolveOpponentDisplayClassName(opp, effectiveClassNameResolver)", "oppClass")
            .replace("MaintainMsgCxTimers();", "").replace("DateTime.UtcNow", "now")
            .replace("ClearWithTinyHold();", "ClearWithTinyHold(now);")
            .replace("void ClearWithTinyHold()", "void ClearWithTinyHold(DateTime now)"),
        (block(m, "private static bool StringEqualsCI(", "private static string ResolveOpponentDisplayClassName")
         + block(m, "private static bool[] GetBoolArray(", "\n    }"))
        .replace("PluginManager pm", "Func<string, object> pm")
        .replace("pm?.GetPropertyValue(path)", "pm?.Invoke(path)"),
        "}"
    ]
    (out / "OwnerSlices.cs").write_text("\n".join(pieces))
    (out / "OwnerCases.cs").write_text(source("Tools/EngineerOwnerCases"))


def run(out):
    owner_probes(out)
    (out / "RecoveryCases.cs").write_text(source("Tools/EngineerRecoveryCases"))
    for name in ("EngineerSession", "EngineerContext", "EngineerOperations", "EngineerPit", "EngineerKeypad", "EngineerTrial", "EngineerRecovery",
                 "EngineerComparisons", "EngineerEnvironment", "EngineerGapTrend", "EngineerPlan", "EngineerOverview", "CarSASlot", "CarSAStyleResolver", "StintFuelMath",
                 "PitObservation", "DriverAuthority", "PitServiceTimeModel"):
        (out / (name + ".cs")).write_text(source(name))

    # Retain the actual row and target declarations. No engine is instantiated.
    owner = source("Opponents")
    row = omit(owner[owner.index("namespace LaunchPlugin"):], "public enum NativeClassState", "public class NativeCarRow")
    target = row[row.index("public class OpponentTargetOutput"):row.index("public class PitExitOutput")]
    (out / "Row.cs").write_text(row[:row.index("public class OpponentOutputs")] + target + "} }")
    (out / "EngineerCompetitors.cs").write_text(source("EngineerCompetitors"))
    display = omit(source("EngineerDisplay"), "internal void Publish(", "internal void Project(")
    (out / "EngineerDisplay.cs").write_text(display)
    tests = omit(source("Tools/EngineerRegression"), "EngineerBindings.Check();", "return 0;")
    # This fixture passes no Opponents instance. Exercise the same null ClassFeed projection.
    tests = tests.replace("session.Publish(f, Read, null, null, null, null, true);",
                          "session.Project(f, Read, null, null, null, null, true);")
    tests = tests.replace("            Run();", """            if (args.Length == 2)
            {
                EngineerRecoveryCases.Run(args[0], Check, args[1]);
                Console.WriteLine("PASS recovery process " + args[1] + " (" + checks + " checks)");
                return 0;
            }
            Run();
            OwnerCases.Run();
            System.IO.File.WriteAllText("pit.json", Newtonsoft.Json.JsonConvert.SerializeObject(PitCases));
            var fields = new Dictionary<string, Func<object>>();
            new EngineerContext().Register(fields.Add);
            new EngineerSession().Register(fields.Add);
            System.IO.File.WriteAllLines("fields", fields.Keys);
            System.IO.File.WriteAllLines("actions", EngineerSession.LocalActions);""")
    (out / "Tests.cs").write_text(tests)
    (out / "Regression.csproj").write_text("""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <LangVersion>7.3</LangVersion>
    <OutputType>Exe</OutputType>
    <NuGetAudit>false</NuGetAudit>
    <RestoreSources>$(MSBuildProjectDirectory)</RestoreSources>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="Newtonsoft.Json" HintPath="$(MSBuildToolsPath)/Newtonsoft.Json.dll" />
  </ItemGroup>
</Project>""")
    env = dict(os.environ, TMPDIR=str(out), DOTNET_CLI_TELEMETRY_OPTOUT="1")
    subprocess.run(["dotnet", "run", "--configuration", "Release"], cwd=out, env=env, check=True)
    def processes(folder, *phases):
        for phase in phases:
            subprocess.run(["dotnet", "bin/Release/net8.0/Regression.dll", str(out / folder), phase],
                           cwd=out, env=env, check=True)
    processes("cold", "save", "return", "receipt")
    processes("replacement", "replace", "replacement-return")
    processes("interrupted", "failure", "failure-return")
    for phase in ("materiality", "admission", "queued"):
        processes(phase, phase)
    processes("working", "working")
    processes("keypad-advice", "keypad-advice")
    processes("reserve", "reserve-save", "reserve-read", "reserve-expire", "reserve-reset")
    processes("reserve-advice", "reserve-advice")
    check_bindings(out)
    subprocess.run([sys.executable, "-B", str(ROOT / "Tools/Test-Engineer006A.py"), str(out / "pit.json")],
                   check=True)
    if "--compile-view" in sys.argv:
        compile_view(out, env)


def compile_view(out, env):
    # Optional SDK WindowsDesktop targeting pack only. No host/planner behaviour or native rendering.
    import shutil
    for name in ("EngineerView.xaml", "EngineerView.xaml.cs", "EngineerPlanView.cs", "EngineerHistory.cs"):
        shutil.copy(ROOT / name, out / name)
    assert "internal double[] EngineerBasis(bool live)" in source("FuelCalcs")
    (out / "PlannerShape.cs").write_text(
        "namespace LaunchPlugin { internal abstract class FuelCalcs { internal abstract double[] EngineerBasis(bool live); } }")
    project = out / "Regression.csproj"
    project.write_text(project.read_text().replace(
        "net8.0</TargetFramework>", "net8.0-windows</TargetFramework><EnableWindowsTargeting>true</EnableWindowsTargeting><UseWPF>true</UseWPF>"
    ).replace("<OutputType>Exe", "<OutputType>Library"))
    subprocess.run(["dotnet", "build", "--configuration", "Release"], cwd=out, env=env, check=True)
    obj = out / "obj/Release/net8.0-windows"
    assert (obj / "EngineerView.baml").is_file() and "InitializeComponent" in (obj / "EngineerView.g.cs").read_text()
    print("PASS isolated Engineer WPF markup compilation (SDK references only)")


if __name__ == "__main__":
    with tempfile.TemporaryDirectory() as folder:
        run(Path(folder))
