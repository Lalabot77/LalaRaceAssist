"""CORE 025C. Compile the checkout alone, or with the pinned #1020 integration in a temporary directory."""
import argparse
from pathlib import Path
import re
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
BASE = "a0c7a37041b4a420c2621bf3f466c76e8a8524d4"
MAX = "20f7687c7d46a5790ffc068258e0effa7f23c5c8"


def pinned(ref, path):
    return subprocess.check_output(["git", "--no-lazy-fetch", "show", ref + ":" + path],
                                   cwd=ROOT).decode("utf-8-sig").replace("\r\n", "\n")


def once(src, old, new):
    if src.count(old) != 1:
        raise ValueError("Review source boundary: " + old)
    return src.replace(old, new)


def source(name, overlay, tmp):
    path = name + ".cs"
    current = (ROOT / path).read_text(encoding="utf-8-sig")
    if not overlay:
        return current
    base, candidate = pinned(BASE, path), pinned(MAX, path)
    if candidate == base:
        return current
    if name == "PitFuelControlEngine":
        # Resolve the adjacency conflict by retaining the three corrected entry
        # points immediately following #1020's inserted SetMax.
        def selectors(text):
            return text[text.index("        public void SetPush("):text.index("        public void SetDataLive(")]
        candidate = once(candidate, selectors(base), selectors(current))
        base = once(base, selectors(base), selectors(current))
    for label, code in [("ours", current), ("base", base), ("max", candidate)]:
        (tmp / label).write_bytes(code.encode())
    merged = subprocess.check_output(["git", "merge-file", "-p", "ours", "base", "max"], cwd=tmp).decode()
    # Explicit integration requirement. #1020 uses expectedGeneration.HasValue
    # for exclusivity. Legacy manual commands now carry tickets too.
    if name == "PitCommandEngine":
        i = merged.index("public bool ExecuteRawPitCommand(")
        merged = merged[:i] + once(merged[i:], "int? expectedGeneration = null)",
                                   "int? expectedGeneration = null, bool exclusive = false)")
        merged = once(merged, "exclusive: expectedGeneration.HasValue", "exclusive: exclusive")
    if name == "LalaLaunch":
        merged = once(merged, "ResolvePitCommandTransportMode(), generation.Value));",
                      "ResolvePitCommandTransportMode(), generation.Value, exclusive: true));")
    return merged


def member(src, name):
    result, = re.findall(r"^        (?:private|public) [\w ]+ " + name +
                         r"\([^{;]*?\)\n        \{\n[\s\S]*?^        \}$", src, re.M)
    return result


def build(overlay, out):
    def src(name):
        return source(name, overlay, out)

    def emit(name, code):
        (out / (name + ".cs")).write_text(code, encoding="utf-8")

    launch = src("LalaLaunch")
    members = """ExecutePitCommand SendPitFuelControlCommand SendPitTyreControlCommand
                 ResolvePitCommandTransportMode PitFuelControlSetPush PitFuelControlSetSave PitFuelControlSetNorm
                 PitFuelControlModeCycle PitFuelControlSourceCycle TryPreparePitAction TriggerCustomMessageSlot""".split()
    if overlay:
        members += """PitFuelControlSetMax ReadPitFuelMaxSnapshot NormalizeSessionTypeName
                      IsOfflineTestingSession ResolvePitFuelControlSuppression
                      TryNormalizeDriverCarMaxFuelPct ComputeLiveMaxFuelFromSimhub SafeReadDouble""".split()
    for mark in ['_pitCommandEngine.Authority = _driverAuthority;', '_driverAuthority.Observe(_engineer.Current);',
                 'this.AddAction("Pit.ClearAll", (a, b) => PitClearAll());',
                 'this.AddAction("Pit.FuelControl.SetPush", (a, b) => PitFuelControlSetPush());',
                 'this.AddAction("Pit.ToggleAutoFuel", (a, b) => PitToggleAutoFuel());'] + (
                 ['this.AddAction("Pit.FuelControl.SetMax", (a, b) => PitFuelControlSetMax());'] if overlay else []):
        if launch.count(mark) != 1:
            raise ValueError(mark)
    actions = [re.findall(r"^        public void " + name + r"\(\) => .*;$", launch, re.M)[0]
               for name in ("PitClearAll", "PitToggleAutoFuel", "PitFuelSetMax", "PitFuelSetZero")]
    actions.extend(re.findall(r"^        public void PitTyreControl.*$", launch, re.M))
    if len(actions) != 9:
        raise ValueError("Review tyre entry points")
    emit("Actions", "using System; using SimHub.Plugins; namespace LaunchPlugin { partial class Probe {\n" +
         "\n".join(actions + [member(launch, name) for name in members]) + "\n}}")
    for name in ["DriverAuthority", "PitObservation", "PitFuelMeasurement", "PitFuelControlEngine",
                 "PitTyreControlEngine", "EngineerContext", "PitCommandEngine"]:
        code = src(name)
        if name == "EngineerContext":
            code = "using Stopwatch = LaunchPlugin.Clock;\n" + code
        if name == "PitCommandEngine":
            # Insert a scheduler boundary between characters outside the authority lock.
            code = once(code, "                if (!Authority.RunWhileCurrent(generation, () => PostMessage(",
                        "                Probe.BeforeCharacter();\n                if (!Authority.RunWhileCurrent(generation, () => PostMessage(")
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
                             "-nowarn:0649", "-out:Command.dll", "-define:" + ("MAX" if overlay else "BASE"),
                             *["-r:" + str(p) for p in sorted(ref.glob("*.dll"))], *sorted(out.glob("*.cs"))], cwd=out)
    if result.returncode:
        raise SystemExit(result.returncode)
    (out / "Command.runtimeconfig.json").write_text(
        '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.0"}}}')
    subprocess.run(["dotnet", "Command.dll"], cwd=out, check=True, timeout=30)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--overlay", action="store_true", help="also run the pinned CORE 024A integration")
    args = parser.parse_args()
    for overlay in ([False, True] if args.overlay else [False]):
        print("checkout" + (" + #1020 " + MAX if overlay else ""), flush=True)
        with tempfile.TemporaryDirectory(prefix="command025c-") as directory:
            build(overlay, Path(directory))
