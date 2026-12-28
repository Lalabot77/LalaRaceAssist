"""Stage W. Generate only in a fresh ignored scratch directory on local Windows storage."""
from pathlib import Path
import hashlib
import os
import runpy
import shutil
import subprocess
import sys
import tempfile
import time

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
PIN = "7145d3e11ecff49ad847b064c2023405f91d0a43"
CORE = "083d0481a95a49b018e8ba46044c3b4995d8d89c"
TOOLS = ("Test-EngineerCloud.py", "EngineerRecoveryCases.cs", "EngineerOwnerCases.cs", "EngineerRegression.cs")


def git(*args):
    return subprocess.check_output(["git", "--no-lazy-fetch", *args], cwd=ROOT)


def project_sources(path, cutoff, out):
    # Run only the pinned source projection. Do not enter either SDK build.
    text = path.read_text(encoding="utf-8-sig")
    assert text.count(cutoff) == 1
    ns = dict(__file__=str(path))
    exec(compile(text.split(cutoff)[0], str(path), "exec"), ns)
    (ns.get("instrument") or ns["run"])(out)


def prepare(root, out):
    names = git("ls-tree", "--name-only", "--full-tree", PIN).decode().splitlines()
    (root / "Tools").mkdir()
    for name in [p for p in names if p.endswith(".cs")] + ["Tools/" + f for f in TOOLS]:
        (root / name).write_bytes(git("show", f"{PIN}:{name}"))
    project_sources(root / "Tools" / TOOLS[0], "    env = dict(os.environ,", out)


def build(ms, out, entry, name):
    (out / "Stage.csproj").write_text(f"""<Project xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
<PropertyGroup>
 <TargetFrameworkVersion>v4.8</TargetFrameworkVersion><LangVersion>7.3</LangVersion>
 <PlatformTarget>x86</PlatformTarget><OutputType>Exe</OutputType><Optimize>true</Optimize>
 <AssemblyName>{name}</AssemblyName><StartupObject>{entry}</StartupObject>
 <OutputPath>out\\</OutputPath><TreatWarningsAsErrors>true</TreatWarningsAsErrors>
</PropertyGroup>
<ItemGroup>
 <Reference Include="System"/><Reference Include="System.Core"/>
 <Reference Include="System.Xml"/><Reference Include="System.Runtime.Serialization"/>
 <Reference Include="Newtonsoft.Json"><HintPath>Newtonsoft.Json.dll</HintPath></Reference>
 <Compile Include="*.cs"/>
</ItemGroup>
<Import Project="$(MSBuildToolsPath)\\Microsoft.CSharp.targets"/>
</Project>""")
    subprocess.run([ms, "Stage.csproj", "/t:Rebuild", "/nr:false", "/p:UseSharedCompilation=false",
                    "/p:Configuration=Release", "/p:Platform=AnyCPU", "/v:minimal"], cwd=out, check=True, timeout=120)
    return out / "out" / (name + ".exe")


def run(exe, wd, *args, timeout=120):
    subprocess.run([exe, *args], cwd=wd, check=True, timeout=timeout)


def main():
    if not __debug__ or sys.platform != "win32":
        raise SystemExit("Windows with Python assertions enabled required")
    os.environ["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1"
    for f in ["RecoveryCommit.cs", "RecoveryAuthority.cs", "EngineerContext.cs"]:
        assert git("show", CORE + ":" + f).replace(b"\r\n", b"\n") == (ROOT/f).read_bytes().replace(b"\r\n", b"\n")
    ms, json_dll = (Path(p).resolve(strict=True) for p in sys.argv[1:])
    scratch = ROOT / "bin"
    scratch.mkdir(exist_ok=True)
    root = Path(tempfile.mkdtemp(dir=scratch, prefix="W-"))
    print("Scratch", root, flush=True)
    os.environ.update(TMP=str(root), TEMP=str(root))
    out = root / "native"
    out.mkdir()
    shutil.copy2(json_dll, out / "Newtonsoft.Json.dll")
    prepare(root, out)
    base = build(ms, out, "EngineerRegression", "Control")
    run(base, out)
    for folder, phases in [("cold", ["save", "return", "receipt"]),
                           ("replacement", ["replace", "replacement-return"]),
                           ("interrupted", ["failure", "failure-return"])]:
        for phase in phases:
            run(base, out, out / folder, phase)
    for phase in ("materiality", "admission", "queued"):
        run(base, out, out / phase, phase)
    run(base, out, out / "seed", "save")
    project_sources(HERE.parent / "Recovery026C" / "test.py", '    subprocess.run(["dotnet", "build"', out)
    for f in ("RecoveryCommit.cs", "RecoveryAuthority.cs"):
        assert (out/f).read_bytes() == (ROOT/f).read_bytes()
    native = build(ms, out, "Trials", "Native")
    run(native, out)
    windows(out, ms)


def interrupt(exe, out, op, cut, serial):
    # Start in a unique directory. The reader has no shared session or provider.
    wd = out.parent / f"{op}-{cut}-{serial}"
    wd.mkdir()
    shutil.copytree(out / "seed", wd / "seed")
    with (wd / "signal").open("wb") as output:
        with subprocess.Popen([exe, "cut", op, cut], cwd=wd, stdout=output,
                              creationflags=subprocess.CREATE_NO_WINDOW) as child:
            try:
                until = time.monotonic() + 20
                while (wd / "signal").stat().st_size == 0:
                    if child.poll() is not None or time.monotonic() >= until:
                        raise RuntimeError((wd / "signal").read_text())
                    if cut != "edge":
                        time.sleep(.005)
                if cut == "edge":
                    target = time.perf_counter_ns() + [0, 50, 100, 200, 350, 500, 750, 1500][serial]*1000
                    while time.perf_counter_ns() < target:
                        pass
                child.kill()
                assert child.wait(timeout=10) != 0
            finally:
                if child.poll() is None:
                    child.kill()
    print("CUT", wd.name, flush=True)
    message = (wd / "signal").read_text().strip()
    assert message.startswith("CUT "), message
    (wd / "id").write_text(message[4:])
    run(exe, wd, "read", op, cut)


def supplement(exe, out):
    wd = out.parent / "overlap"
    wd.mkdir()
    shutil.copytree(out / "seed", wd / "seed")
    run(exe, wd, "overlap")
    for mode, cut in [("committed", "replaced"), ("uncertain", "admitted"), ("rollback", "replaced")]:
        source = out.parent / f"Apply-{cut}-0"
        wd = out.parent / mode
        wd.mkdir()
        shutil.copytree(out / "seed", wd / "seed")
        shutil.copyfile(source / "id", wd / "id")
        p, = (source / "trial-1").glob("*.json")
        b = Path(str(p) + ".bak")
        if mode == "rollback":
            p, b = b, p
        shutil.copyfile(p, wd / "primary")
        shutil.copyfile(b, wd / "previous")
        if mode == "uncertain":
            shutil.copyfile(str(p) + ".tmp", wd / "temporary")
        run(exe, wd, "cold", mode)


def windows(out, ms):
    change = runpy.run_path(str(HERE.parent / "Recovery026" / "test.py"))["change"]
    change(out / "Storage.cs", ("public static void Main()", "public static void Main(string[] args)"),
           ("        Authority();", "        if (args.Length != 0) { Windows(args); return; }\n        Authority();"))
    change(out / "Writer.cs",
           ("private readonly bool _acknowledged;", """private readonly bool _acknowledged;
            private readonly Guid _operation;"""),
           ("_acknowledged = acknowledged;", """_acknowledged = acknowledged;
                _operation = preview?.Request ?? Guid.NewGuid();"""),
           ("p._preview?.Request ?? Guid.NewGuid()", "p._operation"),
           ("_destination.Prepare(payload, _snapshot.Recovery != null);",
            "Trials.Op = _operation;\n                _destination.Prepare(payload, _snapshot.Recovery != null);"),
           ("            internal void Write()\n            {", """            internal void Write()
            {
                try { WriteBody(); }
                catch (Exception ex) { Trials.Error(ex); throw; }
            }

            private void WriteBody()
            {"""))
    change(out / "EngineerSession.cs",
           ("file.Write(json, 0, json.Length);", """if (Trials.Cut == "partial" && Probe.Step != null)
                {
                    file.Write(json, 0, json.Length / 2);
                    file.Flush(true);
                    Probe.Hit("partial");
                    throw new IOException();
                }
                file.Write(json, 0, json.Length);"""))
    change(out / "EngineerSession.cs", ('Probe.Hit("writing"); file.Flush(true);',
        'Probe.Hit("writing"); file.Flush(true); Probe.Hit("flushed");'))
    change(out / "Writer.cs", ("""                lock (_session.Sync)
                    admission = _session.Gate.TryEnterCommit(prepared, _session._lastObservation);""",
        """                Probe.Hit("locking");
                lock (_session.Sync)
                {
                    Probe.Hit("entered");
                    admission = _session.Gate.TryEnterCommit(prepared, _session._lastObservation);
                }"""))
    for file in HERE.glob("*.cs.txt"):
        shutil.copyfile(file, out / file.stem)
    exe = build(ms, out, "Trials", "StageW")
    print("SHA256", hashlib.sha256(exe.read_bytes()).hexdigest(), flush=True)
    wd = out.parent / "faults"
    wd.mkdir()
    shutil.copytree(out / "seed", wd / "seed")
    run(exe, wd, "faults")
    for op in ("save", "Apply", "Undo"):
        for cut in ("partial", "writing", "prepared", "admitted", "replace", "replaced", "edge"):
            for i in range(8 if cut == "edge" else 1):
                interrupt(exe, out, op, cut, i)
    supplement(exe, out)
    wd = out.parent / "load"
    wd.mkdir()
    shutil.copytree(out / "seed", wd / "seed")
    run(exe, wd, "load", timeout=1800)
    print("Stage W observations complete. HOLD for restart duplicates and replacement reconciliation.", flush=True)


if __name__ == "__main__":
    main()
