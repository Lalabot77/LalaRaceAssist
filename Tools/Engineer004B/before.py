"""Disposable instrumentation over the unmodified 005B logic, no production files."""
from pathlib import Path
import subprocess
import tempfile
from unittest.mock import patch

BASE = "7610a58e45d10063db2c736db2311f69dd7383f4"
ROOT = Path(__file__).resolve().parents[2]


def pinned(path):
    return subprocess.check_output(["git", "show", BASE + ":" + path], cwd=ROOT).decode("utf-8-sig")


def probe(out):
    scope = {"__file__": str(ROOT / "Tools/Test-EngineerCloud.py")}
    exec(pinned("Tools/Test-EngineerCloud.py"), scope)
    scope["source"] = lambda name: pinned(name + ".cs")
    real = subprocess.run
    def intercept(cmd, **kw):
        if cmd[0] == "dotnet":
            raise StopIteration
        return real(cmd, **kw)
    with patch("subprocess.run", intercept):
        try:
            scope["run"](out)
        except StopIteration:
            pass
    def insert(name, before, probe):
        file = out / name
        script = file.read_text()
        assert script.count(before) == 1
        file.write_text(script.replace(before, probe + "\n" + before))

    insert("EngineerSession.cs", "if (File.Exists(_path)) File.Replace", '''
            if (Locked != null && Locked()) Console.WriteLine("replacement under Sync");''')
    insert("EngineerSession.cs", "private string _identity;", "internal static Func<bool> Locked;")
    insert("RecoveryCases.cs", 'if (phase == "keypad")', '''
        EngineerStore.Locked = () => System.Threading.Monitor.IsEntered(session.Sync);
        if (phase == "challenge")
        {
            Restart(Now + 1);
            var p = session.InspectRecovery("0436Z");
            typeof(RecoveryPreview).GetField("Request",System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic).SetValue(p,Guid.Parse(File.ReadAllText(Path.Combine(folder,"id"))));
            int countBefore = session.Record.Recovery.Audit.Count;
            var accepted = session.RequestRecovery(p,true);
            session.Flush();
            Console.WriteLine("changed intent accepted="+accepted+" new effects="+(session.Record.Recovery.Audit.Count-countBefore));
            return;
        }
        if (phase == "queue")
        {
            Restart(1,false);
            int writes=0;
            session.BeforeWrite=()=>{ if (++writes==1) throw new IOException(); };
            lock(session.Sync) { session.Act("Select"); session.Act("Clear"); }
            session.Flush();
            Console.WriteLine("failed predecessor, writes="+writes+" final status="+session.Storage);
            return;
        }
        if (phase == "reset-read")
        {
            Restart(7,false);
            Console.WriteLine("reset protected="+session.Record.ProtectedReserve+" status="+session.Storage);
            return;
        }''')
    insert("RecoveryCases.cs", 'check(request.Margin.Value.TotalSeconds == 104', '''
                File.WriteAllText(Path.Combine(folder,"id"),request.Request.ToString());''')
    subprocess.run(["dotnet", "build", "-c", "Release", "-v:q"], cwd=out, check=True)

    def phase(folder, *names):
        for name in names:
            subprocess.run(["dotnet", "bin/Release/net8.0/Regression.dll", str(folder), name], cwd=out, check=True)
    for case in ("primary", "temporary", "backup"):
        folder = out / case
        phase(folder, "save", "return")
        path, = folder.glob("*.json")
        if case != "primary":
            old = Path(str(path)+".bak")
            prepared = path.read_bytes()
            path.write_bytes(old.read_bytes())
            Path(str(path)+(".tmp" if case == "temporary" else ".bak")).write_bytes(prepared)
        print(case, flush=True)
        phase(folder, "challenge")
    phase(out / "reserve", "reserve-save", "reserve-reset", "reset-read")
    phase(out / "queue", "queue")


if __name__ == "__main__":
    with tempfile.TemporaryDirectory() as tmp:
        probe(Path(tmp))
