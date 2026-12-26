"""CORE 026A. Run pinned 004A controls, then instrument disposable source copies only."""
from pathlib import Path
import os
import runpy
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
PIN = "7145d3e11ecff49ad847b064c2023405f91d0a43"
os.environ.update(DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_NOLOGO="1", TZ="UTC")


def git(*args):
    return subprocess.check_output(["git", "--no-lazy-fetch", *args], cwd=HERE)


def baseline(root, out):
    sources = git("ls-tree", "--full-tree", "--name-only", PIN).decode().splitlines()
    for name in [p for p in sources if p.endswith(".cs")] + [
        "Tools/Test-EngineerCloud.py", "Tools/EngineerRecoveryCases.cs",
        "Tools/EngineerOwnerCases.cs", "Tools/EngineerRegression.cs",
        "Dash Files/Lala-Race Engineer.simhubdash",
    ]:
        target = root / name
        target.parent.mkdir(exist_ok=True)
        target.write_bytes(git("show", f"{PIN}:{name}"))
    # Reuse the pinned compiler inputs, projection and independent restart controls.
    runpy.run_path(str(root / "Tools/Test-EngineerCloud.py"))["run"](out)


def change(path, *pairs):
    text = path.read_text(encoding="utf-8-sig")
    for old, new in pairs:
        if text.count(old) != 1:
            raise ValueError(f"Review source anchor in {path.name}: {old}")
        text = text.replace(old, new)
    path.write_text(text, encoding="utf-8")


def instrument(out):
    subprocess.run(["dotnet", "bin/Release/net8.0/Regression.dll", str(out / "seed"), "save"],
                   cwd=out, check=True, timeout=60)
    # Simulated ticks for the Engineer Fresh getter. Baseline above uses its original clock.
    change(out / "EngineerContext.cs",
           ("Stopwatch.GetTimestamp() - Received", "Cases.Ticks - Received"))
    change(out / "EngineerSession.cs",
           ("int idx = f.Player.Value;", """if (Gate != null && f.Replay == false && Gate.ReadFor(f).Stamp == null)
                {
                    Suspend();
                    Storage = "Recovery held";
                    return;
                }
                int idx = f.Player.Value;"""),
           ("if (f.Replay == false && !string.IsNullOrWhiteSpace(folder))",
            """loadStamp = Gate?.ReadFor(f).Stamp;
            if (f.Replay == false && !string.IsNullOrWhiteSpace(folder) && (Gate == null || loadStamp != null))"""),
           ("var saved = _loading.GetAwaiter().GetResult();", """var saved = _loading.GetAwaiter().GetResult();
                if (Gate != null && Gate.ReadFor(f).Stamp?.Interval != loadStamp.Interval)
                {
                    Storage = "Recovery held";
                    return false;
                }"""),
           ("file.Flush(true);", "Probe.DuringWrite?.Invoke(); file.Flush(true);"),
           ("private string _pendingIdentity;", """private string _pendingIdentity;
        internal void VerifyPrimary(bool first = false)
        {
            if (first && _identity == null && !File.Exists(_path) && !File.Exists(_path + ".bak")) return;
            if (_identity == null || !File.Exists(_path) || Identity() != _identity)
                throw new InvalidDataException("Changed primary");
        }"""),
           ("var snapshot = Record.Snapshot();", """var snapshot = Record.Snapshot();
            var captured = CaptureWrite();"""),
           ("if (snapshot.Recovery == null) store.Save(snapshot.Encode());",
            """if (snapshot.Recovery == null)
                    {
                        store.Prepare(snapshot.Encode(), false);
                        Probe.Prepared?.Invoke();
                        if (Probe.Guarded) store.VerifyPrimary(true);
                        FinishWrite(captured, store, null);
                    }"""),
           ("if (retired == null) store.Commit(snapshot.Recovery);",
            """Probe.Prepared?.Invoke();
                        if (Probe.Guarded) store.VerifyPrimary();
                        if (retired == null) FinishWrite(captured, store, snapshot.Recovery);"""),
           ("store.Commit(snapshot.Recovery, retired);",
            "FinishWrite(captured, store, snapshot.Recovery, retired);"))
    change(out / "EngineerRecovery.cs",
           ("internal EngineerFrame Frame;", "internal EngineerFrame Frame; internal Stamp Origin;"),
           ("Source = c, Frame = f,", "Source = c, Frame = f, Origin = Gate?.ReadFor(f).Stamp,"),
           ("Source = c, Epoch = p.Epoch,", "Source = c, Origin = p.Origin, Epoch = p.Epoch,"),
           ("Epoch == other.Epoch &&", "Epoch == other.Epoch && Origin?.Interval == other.Origin?.Interval &&"),
           ("var snapshot = Record.Snapshot();", """var snapshot = Record.Snapshot();
                var captured = CaptureWrite();
                captured.Stamp = p.Origin;"""),
           ("store.Prepare(snapshot.Encode(), true);",
            "store.Prepare(snapshot.Encode(), true); Probe.Prepared?.Invoke(); if (Probe.Guarded) store.VerifyPrimary();"),
           ("RecoveryMessage = Drift;", """RecoveryMessage = Drift;
                            if (Gate != null && Gate.ReadFor(_lastObservation).Stamp?.Interval != captured.Stamp.Interval)
                                Detach();"""),
           ("store.Commit(c);", "FinishWrite(captured, store, c);"))
    for src in HERE.glob("*.cs.txt"):
        (out / src.stem).write_bytes(src.read_bytes())
    change(out / "Regression.csproj", ("<OutputType>Exe", "<StartupObject>Cases</StartupObject><OutputType>Exe"))
    subprocess.run(["dotnet", "build", "-c", "Release", "--no-restore", "--nologo", "-v:q"],
                   cwd=out, check=True, timeout=120)
    subprocess.run(["dotnet", "bin/Release/net8.0/Regression.dll"], cwd=out, check=True, timeout=90)


if __name__ == "__main__":
    if not __debug__:
        raise SystemExit("The pinned checks require assertions enabled")
    print("CORE 026A / ENGINEER 004A", PIN, flush=True)
    with tempfile.TemporaryDirectory(prefix="core026-") as temp:
        root = Path(temp)
        out = root / "build"
        out.mkdir()
        baseline(root, out)
        instrument(out)
