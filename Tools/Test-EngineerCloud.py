"""Run the synthetic Engineer regression body without the Windows host.

Compile temporary copies only. Omit the Opponents adapter (all synthetic
Publish calls supply null), WPF, package bindings and private recording runner.
No simulator assemblies, substitute implementations or NuGet downloads.
"""
import os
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

    refs, used = set(), set()

    def visit(value):
        if isinstance(value, list):
            for child in value:
                visit(child)
        elif isinstance(value, dict):
            for key, child in value.items():
                if key == "Expression" and isinstance(child, str):
                    refs.update(re.findall(r"LalaLaunch\.(RE\.[\w.]+)", child))
                elif key == "TriggerAction" and str(child).startswith("LalaLaunch.RE."):
                    used.add(child[len("LalaLaunch.RE."):])
                else:
                    visit(child)

    with ZipFile(ROOT / "Dash Files/Lala-Race Engineer.simhubdash") as archive:
        # Both native exits must abandon a preview. Navigation remains local to the screen.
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
        if sorted(exits) != [("Overview", "LalaLaunch.RE.Cancel"), ("Traffic", "LalaLaunch.RE.Cancel")]:
            raise ValueError(f"Confirm exit does not cancel the draft: {exits}")
        for name in archive.namelist():
            if name.endswith(".djson"):
                visit(json.loads(archive.read(name).decode("utf-8-sig")))
    if not refs or not used or refs - fields or used - actions:
        raise ValueError(f"Check RE bindings: {refs - fields}, {used - actions}")
    print(f"PASS {len(refs)} RE properties (including JS), {len(used)} RE actions in Engineer archive")


def run(out):
    for name in ("EngineerSession", "EngineerContext", "EngineerOperations", "EngineerTrial",
                 "EngineerPlan", "EngineerOverview", "CarSASlot", "CarSAStyleResolver", "StintFuelMath",
                 "PitObservation", "DriverAuthority", "PitServiceTimeModel"):
        (out / (name + ".cs")).write_text(source(name))

    # Retain the actual row definition used in Overview. No engine is instantiated.
    owner = source("Opponents")
    row = omit(owner[owner.index("namespace LaunchPlugin"):], "public enum NativeClassState", "public class NativeCarRow")
    (out / "Row.cs").write_text(row[:row.index("public class OpponentOutputs")] + "} }")
    competitors = source("EngineerCompetitors")
    (out / "EngineerCompetitors.cs").write_text(competitors[:competitors.index("private void ObserveClass")] + "} }")
    display = omit(source("EngineerDisplay"), "if (opponents?.CurrentNativePlayerCarIdx", "foreach (var item in _series.Values)")
    display = omit(display, "private void Board(", "private readonly HashSet<string> _dismissed")
    display = display[:display.index("private void Race(")] + "} }"
    assert display.count("OpponentsEngine opponents,") == 1
    (out / "EngineerDisplay.cs").write_text(display.replace("OpponentsEngine opponents,", ""))
    tests = omit(source("Tools/EngineerRegression"), "EngineerBindings.Check();", "return 0;")
    tests = tests.replace("            Run();", """            Run();
            var fields = new Dictionary<string, Func<object>>();
            new EngineerContext().Register(fields.Add);
            new EngineerSession().Register(fields.Add);
            System.IO.File.WriteAllLines("fields", fields.Keys);
            System.IO.File.WriteAllLines("actions", EngineerSession.LocalActions);""")
    lines = []
    for line in tests.splitlines():
        if ".Publish(" in line:
            # All calls are single-line with a null owner. Fail on other signatures.
            args = line.split(".Publish(", 1)[1].split(", ")
            assert args[3] == "null", line
            line = line.split(".Publish(", 1)[0] + ".Publish(" + ", ".join(args[:3] + args[4:])
        lines.append(line)
    (out / "Tests.cs").write_text("\n".join(lines))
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
    check_bindings(out)


if __name__ == "__main__":
    with tempfile.TemporaryDirectory() as folder:
        run(Path(folder))
