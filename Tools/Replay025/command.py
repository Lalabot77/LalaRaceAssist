"""CORE 025B. Exercise the actual command stack with an inert native boundary."""
from pathlib import Path
import re
import runpy
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
PINS = runpy.run_path(str(HERE / "test.py"))["REVS"]


def member(src, name):
    result, = re.findall(r"^        (?:private|public) [\w ]+ " + name +
                         r"\([^{;]*?\)\n        \{\n[\s\S]*?^        \}$", src, re.M)
    return result


def build(label, out):
    def src(name):
        return subprocess.check_output(["git", "--no-lazy-fetch", "show", PINS[label] + ":" + name + ".cs"],
                                       cwd=HERE).decode("utf-8-sig").replace("\r\n", "\n")

    def emit(name, code):
        (out / (name + ".cs")).write_text(code, encoding="utf-8")

    launch = src("LalaLaunch")
    members = """ExecutePitCommand SendPitFuelControlCommand SendPitTyreControlCommand
                 ResolvePitCommandTransportMode PitFuelControlSetPush TriggerCustomMessageSlot""".split()
    if label == "1020":
        members += """PitFuelControlSetMax ReadPitFuelMaxSnapshot NormalizeSessionTypeName
                      IsOfflineTestingSession ResolvePitFuelControlSuppression
                      TryNormalizeDriverCarMaxFuelPct ComputeLiveMaxFuelFromSimhub SafeReadDouble""".split()
    for mark in ['_pitCommandEngine.Authority = _driverAuthority;', '_driverAuthority.Observe(_engineer.Current);',
                 'this.AddAction("Pit.ClearAll", (a, b) => PitClearAll());',
                 'this.AddAction("Pit.FuelControl.SetPush", (a, b) => PitFuelControlSetPush());',
                 'this.AddAction("Pit.ToggleAutoFuel", (a, b) => PitToggleAutoFuel());'] + (
                 ['this.AddAction("Pit.FuelControl.SetMax", (a, b) => PitFuelControlSetMax());'] if label == "1020" else []):
        if launch.count(mark) != 1:
            raise ValueError(mark)
    actions = [re.findall(r"^        public void " + name + r"\(\) => .*;$", launch, re.M)[0]
               for name in ("PitClearAll", "PitToggleAutoFuel", "PitFuelSetMax")]
    emit("Actions", "using System; using SimHub.Plugins; namespace LaunchPlugin { partial class Probe {\n" +
         "\n".join(actions + [member(launch, name) for name in members]) + "\n}}")
    for name in ["DriverAuthority", "PitObservation", "PitFuelMeasurement", "PitFuelControlEngine",
                 "PitTyreControlEngine", "EngineerContext", "PitCommandEngine"]:
        code = src(name)
        if name == "EngineerContext":
            code = "using Stopwatch = LaunchPlugin.Clock;\n" + code
        if name == "PitCommandEngine":
            # Keep the window call, each gate, key pair, loop, submit and confirmation.
            start = code.index("        private static bool TryResolveIracingMainWindow(")
            end = code.index("        internal void PublishFailure(", start)
            code = code[:start] + """        private static bool TryResolveIracingMainWindow(out IntPtr handle, out string reason)
        {
            handle = new IntPtr(1);
            reason = "none";
            Probe.Window();
            return true;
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
            if code.count("Thread.Sleep(") != 4 or code.count("Authority.RunWhileCurrent(") != 4:
                raise ValueError("Review stages")
            code = code.replace("using System.Windows.Forms;", "").replace("Thread.Sleep(", "Probe.Wait(")
        if any(token in code for token in ["user32", "DllImport", "extern bool", "SendInput(", "Process.Get"]):
            raise ValueError("Native path in " + name)
        emit(name, code.replace("DateTime.UtcNow", "Clock.UtcNow"))
    emit("Probe", (HERE / "Command.cs.txt").read_text(encoding="utf-8"))
    versions = subprocess.check_output(["dotnet", "--list-sdks"], text=True).splitlines()
    version, root = next(v for v in reversed(versions) if v.startswith("8.0.")).split(" [", 1)
    sdk = Path(root.rstrip("]")) / version
    packs = sdk.parents[1] / "packs" / "Microsoft.NETCore.App.Ref"
    ref = max(packs.glob("8.0.*"), key=lambda p: int(p.name.split(".")[-1])) / "ref/net8.0"
    result = subprocess.run(["dotnet", sdk / "Roslyn/bincore/csc.dll", "-nologo", "-langversion:7.3",
                             "-nowarn:0649", "-out:Command.dll", "-define:" + ("MAX" if label == "1020" else "BASE"),
                             *["-r:" + str(p) for p in sorted(ref.glob("*.dll"))], *sorted(out.glob("*.cs"))], cwd=out)
    if result.returncode:
        raise SystemExit(result.returncode)
    (out / "Command.runtimeconfig.json").write_text(
        '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.0"}}}')
    subprocess.run(["dotnet", "Command.dll"], cwd=out, check=True, timeout=30)


if __name__ == "__main__":
    for key in ["main", "1020"]:
        print(key, PINS[key], flush=True)
        with tempfile.TemporaryDirectory(prefix="command025b-") as directory:
            build(key, Path(directory))
