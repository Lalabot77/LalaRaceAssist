"""Test the non-fixture store in an isolated Linux profile. No host or provider."""
import os
from pathlib import Path
import runpy
import subprocess
import sys
import tempfile

if sys.platform != "linux":
    raise SystemExit("Linux Cloud projection only")
here = Path(__file__).resolve().parent
with tempfile.TemporaryDirectory() as directory:
    out = Path(directory).resolve()
    runpy.run_path(str(here.parent / "Test-EngineerCloud.py"))["project"](out)
    p = out / "Regression.csproj"
    p.write_text(p.read_text().replace("<DefineConstants>ENGINEER_FIXTURE</DefineConstants>",
                                       "<StartupObject>Station</StartupObject>"))
    (out / "Station.cs").write_bytes((here / "Station.cs.txt").read_bytes())
    (out / "profile").mkdir()
    subprocess.run(["dotnet","build","-c","Release","-v:q"], cwd=out, check=True)
    subprocess.run(["dotnet","bin/Release/net8.0/Regression.dll"], cwd=out, check=True,
                   env=dict(os.environ, HOME=str(out), XDG_DATA_HOME=str(out/"profile")))
