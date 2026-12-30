"""Generate only disposable 004D measurement sources over the 004B projection."""
from pathlib import Path
import hashlib
import os
import runpy
import shutil
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent
TRANSFER = HERE.parent / "Engineer004B"


def build(control, ms):
    assert sys.version_info[:2] == (3, 12) and sys.flags.utf8_mode and __debug__
    assert not control.is_relative_to(HERE.parents[1])
    out = Path(tempfile.mkdtemp(dir=control.parent, prefix="004D-"))
    print(out, flush=True)
    os.environ.update(TMP=str(out), TEMP=str(out))
    runpy.run_path(str(TRANSFER / "test.py"))["project"](out)
    shutil.copy2(control / "Newtonsoft.Json.dll", out)
    project = (control / "Qualification.csproj").read_text()
    (out / "Measured.csproj").write_text(project.replace(">Qualification<", ">Measured<"))

    def edit(name, token, replacement):
        path = out / (name + ".cs")
        src = path.read_text()
        assert src.count(token) == 1, token
        path.write_text(src.replace(token, replacement))

    # Use the original single Write calls for native races and measurements.
    edit("EngineerStore", 'Probe.Write(file,bytes,"half"); Probe.Hit("unflushed");',
         'file.Write(bytes, 0, bytes.Length); if(Probe.Cut=="hold-unflushed") Probe.Hit("unflushed");')
    edit("EngineerStore", 'Probe.Write(file,bytes,value.StartsWith("P ") ? "journal" : "terminal");',
         'file.Write(bytes, 0, bytes.Length); if(Probe.Cut=="hold-journal" && value.StartsWith("P ")) Probe.Hit("journal");')
    edit("EngineerStore", "Require(JournalMatches());",
         "long stamp = Probe.Stamp(); Require(JournalMatches()); Meter.Verified(stamp);")
    edit("EngineerStore", "string next = Chain(value);", "long stamp = Probe.Stamp(); string next = Chain(value);")
    edit("EngineerStore", "_chain = next;", "_chain = next; Meter.Appended(stamp);")
    edit("EngineerStore", "byte[] bytes = Utf8.GetBytes(snapshot.Encode());",
         "byte[] bytes = Utf8.GetBytes(snapshot.Encode()); Meter.Payload(bytes.Length);")
    edit("EngineerSession", "_tail = _tail.ContinueWith", "var metric = Meter.Enqueue(snapshot.Transaction,kind); _tail = _tail.ContinueWith")
    edit("EngineerSession", "bool committed = false;", "Meter.Start(metric); bool committed = false;")
    edit("EngineerSession", "store.Stop();\n                    error = ex", 'Console.Error.WriteLine(ex); store.Stop();\n                    error = ex')
    token = "                }\n            }, System.Threading.Tasks.TaskScheduler.Default);"
    edit("EngineerSession", token, "                    Meter.Finish(metric,committed);\n" + token)
    shutil.copyfile(HERE / "Meter.cs.txt", out / "Meter.cs")
    cases = "RecoveryCases"
    token = '    if (operation == "Load")'
    edit(cases, token, (HERE / "Scale.cs.txt").read_text() + "\n" + token)
    for script in ("History", "Edges"):
        if (HERE / (script + ".py")).exists():
            runpy.run_path(str(HERE / (script + ".py")))["install"](edit)
    subprocess.run([ms, "Measured.csproj", "/t:Rebuild", "/nr:false", "/p:UseSharedCompilation=false",
                    "/p:Configuration=Release", "/p:Platform=AnyCPU", "/v:minimal"], cwd=out, check=True)
    print(hashlib.sha256((out / "out/Measured.exe").read_bytes()).hexdigest())


if __name__ == "__main__":
    build(Path(sys.argv[1]).resolve(strict=True), sys.argv[2])
