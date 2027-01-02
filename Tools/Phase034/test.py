"""Isolated resolver and real observation gates. Windows, VS Roslyn, no SimHub."""
from pathlib import Path
import os
import re
import subprocess
import tempfile

here = Path(__file__).resolve().parent
root = here.parents[1]
source = (root / "LalaLaunch.cs").read_text(encoding="utf-8-sig")
members = []
for name in ("NormalizeSessionTypeName", "IsWarmupSession", "IsPracticeLikeSession",
             "IsRaceSession", "IsOfflineTestingSession", "TryReadNullableBool",
             "UpdateDashboardStateResolver"):
    member, = re.findall(r"^        private [^\n]* " + name +
                         r"\([^\n]*\)\n        \{.*?^        \}$", source, re.S | re.M)
    members.append(member)

frame = (root / "EngineerContext.cs").read_text(encoding="utf-8-sig")
frame = frame[frame.index("    internal sealed class EngineerFrame"):frame.index("    internal sealed class EngineerContext")]
fixture = (here / "Phase.cs.txt").read_text(encoding="utf-8")
vs = Path(os.environ["ProgramFiles(x86)"]) / "Microsoft Visual Studio/Installer/vswhere.exe"
csc = subprocess.check_output([vs, "-latest", "-products", "*", "-find",
                               r"MSBuild\**\Bin\Roslyn\csc.exe"], text=True).splitlines()[0]
with tempfile.TemporaryDirectory() as tmp:
    path = Path(tmp)
    (path / "Phase.cs").write_text(fixture.replace("// FRAME", frame).replace(
        "// PRODUCTION", "\n".join(members)), encoding="utf-8")
    subprocess.run([csc, "/nologo", "/langversion:7.3", "/nowarn:0649,0414", "/out:Probe.exe",
                    "Phase.cs", root / "DriverAuthority.cs"], cwd=path, check=True)
    subprocess.run([path / "Probe.exe"], cwd=path, check=True, timeout=30)
