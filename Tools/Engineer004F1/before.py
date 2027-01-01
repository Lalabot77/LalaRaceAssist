"""Pin the original 004F owner and disable the fixture's automatic first use."""
from pathlib import Path
import runpy
import subprocess
import tempfile

pin = "449c25b30650a6831080045dd0b2b8689c117703"
root = Path(__file__).resolve().parents[2]
with tempfile.TemporaryDirectory() as scratch:
    folder = Path(scratch)
    src = folder / "original"
    src.mkdir()
    for name in subprocess.check_output(["git","ls-tree","-r","--name-only",pin], cwd=root, text=True).splitlines():
        if name.endswith(".cs") or name == "Tools/Test-EngineerCloud.py":
            path = src / name
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(subprocess.check_output(["git","show",pin+":"+name], cwd=root))
    out = folder / "build"
    out.mkdir()
    runpy.run_path(str(src / "Tools/Test-EngineerCloud.py"))["project"](out)
    cases = out / "RecoveryCases.cs"
    anchor = '        if (phase == "keypad")'
    assert cases.read_text().count(anchor) == 1
    cases.write_text(cases.read_text().replace(anchor, '''
        if (phase == "join")
        {
            EngineerStore.SyntheticStart = false;
            Restart(Now);
            Tick(Now+1);
            session.Shutdown();
            check(session.Available && session.Record.Current.Partial &&
                session.Storage == "Recovery required" && session.InspectRecovery() == null &&
                !Directory.GetFiles(folder,"*.json*").Any(x => !x.EndsWith(".lock")),
                "004F observed, no recording or preview despite qualified fixture");
            Console.WriteLine(session.HistoryStatus);
            return;
        }
''' + anchor))
    subprocess.run(["dotnet","build","-c","Release","-v:q"], cwd=out, check=True)
    subprocess.run(["dotnet","bin/Release/net8.0/Regression.dll",folder/"event","join"], cwd=out, check=True)
