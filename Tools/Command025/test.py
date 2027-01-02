"""CORE 024B. Run the 025C tests and MAX contention against this combined checkout."""
from pathlib import Path
import re
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]


def once(src, old, new):
    if src.count(old) != 1:
        raise ValueError("Review source boundary: " + old)
    return src.replace(old, new)


def member(src, name):
    result, = re.findall(r"^        (?:private|public) [\w ,<>]+ " + name +
                         r"\([^{;]*?\)\n        \{\n[\s\S]*?^        \}$", src, re.M)
    return result


def build(out):
    def src(name):
        return (ROOT / (name + ".cs")).read_text(encoding="utf-8-sig")

    def emit(name, code):
        (out / (name + ".cs")).write_text(code, encoding="utf-8")

    launch = src("LalaLaunch")
    members = """ExecutePitCommand PrepareAutomaticPitSender
                 ResolvePitCommandTransportMode PitFuelControlSetPush PitFuelControlSetSave PitFuelControlSetNorm
                 PitFuelControlModeCycle PitFuelControlSourceCycle TryPreparePitAction TriggerCustomMessageSlot""".split()
    members += """ResolvePropertySnapshotGroup PitFuelControlApplyMaxZero PitFuelControlSetMax ReadPitFuelMaxSnapshot NormalizeSessionTypeName
                  IsOfflineTestingSession ResolvePitFuelControlSuppression IsFinitePositive IsFiniteNonNegative HasMeasuredFuel ReadFuelNumber
                  TryNormalizeDriverCarMaxFuelPct ComputeLiveMaxFuelFromSimhub FuelHalfStep SafeReadDouble""".split()
    for mark in ['if (_driverAuthority.ResetPitControls)', '_pitCommandEngine.PublishTargetUnavailable);',
                 '_pitCommandEngine.Authority = _driverAuthority;', '_driverAuthority.Observe(_engineer.Current);',
                 'this.AddAction("Pit.ClearAll", (a, b) => PitClearAll());',
                 'this.AddAction("Pit.FuelControl.ApplyMaxZero", (a, b) => PitFuelControlApplyMaxZero());',
                 'this.AddAction("Pit.FuelAdd", (a, b) => PitFuelAdd1());',
                 'this.AddAction("Pit.FuelRemove", (a, b) => PitFuelRemove1());',
                 'this.AddAction("Pit.FuelControl.ModeCycle", (a, b) => PitFuelControlModeCycle());',
                 'this.AddAction("Pit.FuelControl.SourceCycle", (a, b) => PitFuelControlSourceCycle());',
                 'this.AddAction("Pit.FuelControl.SetPush", (a, b) => PitFuelControlSetPush());',
                 'this.AddAction("Pit.ToggleAutoFuel", (a, b) => PitToggleAutoFuel());',
                 'this.AddAction("Pit.FuelControl.SetMax", (a, b) => PitFuelControlSetMax());']:
        if launch.count(mark) != 1:
            raise ValueError(mark)
    for field in "Next Eligible Pending State Reason Outcome".split():
        getter = f'AttachCore("Pit.FuelControl.MaxZero.{field}", () => _pitFuelControlEngine.Requests.Current.{field});'
        if launch.count(getter) != 1:
            raise ValueError(getter)
    actions = [re.findall(r"^        public void " + name + r"\(\) => .*;$", launch, re.M)[0]
               for name in ("PitClearAll", "PitFuelAdd1", "PitFuelRemove1", "PitFuelAdd10", "PitFuelRemove10", "PitFuelAdd", "PitFuelRemove", "PitToggleAutoFuel", "PitFuelSetMax", "PitFuelSetZero")]
    actions.extend(re.findall(r"^        public void PitTyreControl.*$", launch, re.M))
    if len(actions) != 15:
        raise ValueError("Review tyre entry points")
    emit("Actions", "using System; using SimHub.Plugins; namespace LaunchPlugin { partial class Probe {\n" +
         re.search(r"private const double FuelNoiseEps = [^;]+;", launch).group() + "\n" +
         "\n".join(actions + [member(launch, name) for name in members]) + "\n}}")
    for name in ["DriverAuthority", "PitObservation", "PitFuelMeasurement", "PitFuelControlEngine", "PitFuelRequests",
                 "PitTyreControlEngine", "EngineerContext", "PitCommandEngine"]:
        code = src(name)
        if name == "EngineerContext":
            code = "using Stopwatch = LaunchPlugin.Clock;\n" + code
        if name == "PitFuelRequests":
            code = once(code, "using Stopwatch = System.Diagnostics.Stopwatch;", "using Stopwatch = LaunchPlugin.Clock;")
        if name == "PitCommandEngine":
            # Insert a scheduler boundary between characters outside the authority lock.
            code = once(code, "                if (!PostWhileCurrent(() => PostMessage(",
                        "                Probe.BeforeCharacter();\n                if (!PostWhileCurrent(() => PostMessage(")
            # Keep the window call, each gate, key pair, loop, submit and confirmation.
            start = code.index("        private static bool TryResolveIracingMainWindow(")
            end = code.index("        internal void PublishFailure(", start)
            code = code[:start] + """        private static bool TryResolveIracingMainWindow(out IntPtr handle, out string reason)
        {
            handle = new IntPtr(1);
            reason = "none";
            return Probe.Window(out reason);
        }

""" + code[end:]
            native = code.index('        [DllImport("user32.dll")]')
            if code[native:].split(";", 1)[1].strip().replace(" ", "").replace("\n", "") != "}}":
                raise ValueError("Native tail changed")
            code = code[:native] + """        private static bool PostMessage(IntPtr handle, uint msg, IntPtr value, IntPtr extra)
            => Probe.Post(msg, (int)value);
    }
}
"""
            if (code.count("Thread.Sleep(") != 4 or code.count("Authority.RunWhileCurrent(") != 1
                    or code.count("PostWhileCurrent(() =>") != 4):
                raise ValueError("Review stages")
            code = code.replace("using System.Windows.Forms;", "").replace("Thread.Sleep(", "Probe.Wait(")
        if any(token in code for token in ["user32", "DllImport", "extern bool", "SendInput(", "Process.Get"]):
            raise ValueError("Native path in " + name)
        emit(name, code.replace("DateTime.UtcNow", "Clock.UtcNow"))
    emit("Probe", (HERE / "Command.cs.txt").read_text(encoding="utf-8"))
    emit("Requests", (HERE / "Requests.cs.txt").read_text(encoding="utf-8"))
    versions = subprocess.check_output(["dotnet", "--list-sdks"], text=True).splitlines()
    # Prefer SDK 8, also support Desktop's Roslyn 9 with the same .NET 8 references/runtime.
    version, root = next(v for prefix in ("8.0.", "9.0.") for v in reversed(versions)
                         if v.startswith(prefix)).split(" [", 1)
    sdk = Path(root.rstrip("]")) / version
    packs = sdk.parents[1] / "packs" / "Microsoft.NETCore.App.Ref"
    ref = max(packs.glob("8.0.*"), key=lambda p: int(p.name.split(".")[-1])) / "ref/net8.0"
    result = subprocess.run(["dotnet", sdk / "Roslyn/bincore/csc.dll", "-nologo", "-langversion:7.3",
                             "-nowarn:0649", "-out:Command.dll", "-define:MAX",
                             *["-r:" + str(p) for p in sorted(ref.glob("*.dll"))], *sorted(out.glob("*.cs"))], cwd=out)
    if result.returncode:
        raise SystemExit(result.returncode)
    (out / "Command.runtimeconfig.json").write_text(
        '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.0"}}}')
    subprocess.run(["dotnet", "Command.dll"], cwd=out, check=True, timeout=30)


if __name__ == "__main__":
    with tempfile.TemporaryDirectory(prefix="command024b-") as directory:
        build(Path(directory))
