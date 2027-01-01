"""Integrated writer fault campaign. Only temporary sources receive instrumentation."""
from pathlib import Path
import argparse
import json
import runpy
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
CUTS = ("half", "unflushed", "prepared", "journal", "pending", "enter", "admitted",
        "replace", "replaced", "terminal", "published")


def project(out, baseline=False):
    if baseline:
        # Reproduce 004C's control with its original fixture and API, including
        # the original assertion that only the store changed since 004B.
        pin = "b46a727b7dac56ca2394896f6eea4d61260d45cc"
        root = HERE.parents[1]
        with tempfile.TemporaryDirectory() as directory:
            src = Path(directory)
            paths = subprocess.check_output(["git", "ls-tree", "-r", "--name-only", pin], cwd=root, text=True)
            for name in paths.splitlines():
                if name.endswith(".cs") or name.startswith("Tools/Engineer004B/") or name=="Tools/Test-EngineerCloud.py":
                    path = src / name
                    path.parent.mkdir(parents=True,exist_ok=True)
                    path.write_bytes(subprocess.check_output(["git","show",pin+":"+name],cwd=root))
            before = runpy.run_path(str(src / "Tools/Engineer004B/legacy.py"))["BASE"]
            subprocess.run(["git","diff","--exit-code",before,pin,"--","*.cs",":(exclude)EngineerStore.cs"],
                           cwd=root,check=True)
            (src / "EngineerStore.cs").write_bytes(subprocess.check_output(["git","show",before+":EngineerStore.cs"],cwd=root))
            return runpy.run_path(str(src / "Tools/Engineer004B/test.py"))["project"](out)
    runpy.run_path(str(HERE.parent / "Test-EngineerCloud.py"))["project"](out)
    (out / "Probe.cs").write_text((HERE / "Probe.cs.txt").read_text())

    def edit(file, token, replacement):
        path = out / (file + ".cs")
        src = path.read_text()
        assert src.count(token) == 1, token
        path.write_text(src.replace(token, replacement))

    anchor = 'if (phase == "keypad-advice" ||'
    cases = (HERE / "Legacy.cs.txt").read_text() + (HERE / "Cases.cs.txt").read_text()
    edit("RecoveryCases", anchor, cases + '\n        ' + anchor)
    edit("RecoveryCases", 'internal Ticket(EngineerWrite write) {', 'internal Ticket(EngineerWrite write) { if (Probe.Cut!=null) Probe.Admissions++;')
    edit("RecoveryCases", 'public void Dispose() {', 'public void Dispose() { if (Probe.Cut!=null) Probe.Releases++;')
    edit("EngineerSession", 'lock (Sync) return CurrentRequest() ? provider(prepared, _lastObservation) : null;',
         '''Probe.Hit("enter");
                lock (Sync) {
                    if (!CurrentRequest()) return null;
                    if (Probe.Cut!=null) Probe.Attempts++;
                    return provider(prepared, _lastObservation);
                }''')
    edit("EngineerStore", '                byte[] bytes = Utf8.GetBytes(snapshot.Encode());',
         '                Probe.Id = snapshot.Transaction; Probe.Hit("start"); byte[] bytes = Utf8.GetBytes(snapshot.Encode());')
    edit("EngineerStore", 'file.Write(bytes, 0, bytes.Length);\n                file.Flush(true);',
         'Probe.Write(file,bytes,value.StartsWith("P ") ? "journal" : "terminal");\n                file.Flush(true);')
    edit("EngineerStore", 'file.Write(bytes, 0, bytes.Length);\n                    file.Flush(true);',
         'Probe.Write(file,bytes,"half"); Probe.Hit("unflushed");\n                    file.Flush(true);')
    for anchor, point in [('Append(PendingTag +', 'prepared'), ('using (var admission =', 'pending'),
                          ('if (admission != null) Require', 'admitted'), ('if (_primary == null) File.Move', 'replace')]:
        edit("EngineerStore", anchor, f'Probe.Hit("{point}"); {anchor}')
    for anchor, point in [('else File.Replace(_path + ".tmp", _path, _path + ".bak");', 'replaced'),
                          ('_head = doc;\n                    if', 'published')]:
        edit("EngineerStore", anchor, anchor.replace('_head = doc;', '_head = doc; Probe.Hit("published");')
             if point == 'published' else anchor + ' Probe.Hit("replaced");')


def exercise(out, exe, quick):
    def command(folder, *args):
        return [*exe, str(folder), 'storage/' + '/'.join(args)]

    def run(folder, *args):
        r = subprocess.run(command(folder, *args), cwd=out, capture_output=True, text=True, timeout=60)
        if r.returncode:
            raise RuntimeError((args, r.stdout, r.stderr))
        for line in r.stdout.splitlines():
            if line.startswith(("LOAD ", "DRAIN ", "CALLBACKS ")):
                print(line, flush=True)
        return r.stdout

    def primary(folder):
        path, = folder.glob("*.json")
        return path

    def interrupt(kind, cut):
        folder = out / (kind + "-" + cut)
        with subprocess.Popen(command(folder, kind, cut), cwd=out, stdout=subprocess.PIPE, text=True) as child:
            try:
                marker = child.stdout.readline().split()
                assert marker and marker[0] == "CUT", (kind, cut, marker)
                if kind == "Apply" and cut == "replace":
                    run(folder, "busy", cut)
            finally:
                if child.poll() is None:
                    child.kill()
                child.wait(timeout=10)
        pos = CUTS.index(cut)
        counts = [int(i) for i in marker[2:]]
        assert counts == [int(pos >= n) for n in (6, 6, 7, 8)], (kind, cut, counts)
        journal = next(folder.glob("*.journal"), None)
        lines = journal.read_bytes().splitlines() if journal else []
        receipts = sum(line.endswith(b" C") and marker[1].encode() in lines[i-1] for i, line in enumerate(lines))
        installed = next(folder.glob("*.json"), None)
        effects = int(installed is not None and json.loads(installed.read_text()).get("Transaction") == marker[1])
        assert (receipts, effects) == (int(pos == 10), int(pos >= 8)), (kind, cut, receipts, effects)
        if pos in (8, 10):
            run(folder, "verify", kind, marker[1], "repair" if pos == 8 else "clean")
        else:
            run(folder, "blocked", cut)
        print(kind, cut, *counts, receipts, effects, flush=True)

    print("kind cut attempted admitted attemptedIO replaced receipts effects", flush=True)
    for kind in ("Save", "Apply", "Undo"):
        for cut in CUTS if not quick else ("replace","replaced"):
            interrupt(kind, cut)
    for kind in ("First", "Return", "Retired", "Successor", "Reset", "Report"):
        for cut in ("admitted", "replaced"):
            interrupt(kind, cut)
    for op, cases in {
        "Apply": "denied withdraw changed late edit shutdown switch journalwait iofail missing service",
        "Save": "missing iofail", "Undo": "missing iofail", "Retired": "denied iofail",
        "Successor": "denied iofail", "Queue": "failure ordered", "Combined": "ok", "Visits": "ok"
    }.items():
        for case in cases.split():
            folder = out / (op + "-" + case)
            run(folder, op, case)
            if case in ("missing", "iofail"):
                run(folder, "blocked", case)
            print("PASS", op, case, flush=True)
    for damage in ("backup", "older", "corrupt", "truncated", "nojournal", "payload", "wrongpath", "legacybackup"):
        folder = out / damage
        run(folder, "Apply", "ok")
        path = primary(folder)
        backup = Path(str(path)+".bak")
        log = Path(str(path)+".journal")
        if damage in ("backup", "older", "legacybackup"):
            original = path.read_bytes()
            path.write_bytes(backup.read_bytes())
            if damage != "older":
                backup.write_bytes(original)
            if damage == "legacybackup":
                log.unlink()
                for f in (path, backup):
                    data = json.loads(f.read_text())
                    del data["Transaction"]
                    f.write_text(json.dumps(data))
        elif damage == "corrupt":
            path.write_text("{")
        elif damage == "truncated":
            log.write_bytes(log.read_bytes()[:-1])
        elif damage == "nojournal":
            log.unlink()
        elif damage == "payload":
            path.write_bytes(path.read_bytes()+b" ")
        elif damage == "wrongpath":
            folder = folder.rename(out / "moved")
        run(folder, "blocked", damage)
        print("PASS", damage, flush=True)
    run(out / "stress", "Load", "ok")
    runpy.run_path(str(HERE / "legacy.py"))["exercise"](out, exe)


if __name__ == "__main__":
    if not __debug__:
        raise SystemExit("Enable Python assertions")
    parser = argparse.ArgumentParser()
    parser.add_argument("--quick", action="store_true")
    parser.add_argument("--legacy", choices=("before", "after"))
    options = parser.parse_args()
    with tempfile.TemporaryDirectory() as temp:
        directory = Path(temp)
        project(directory, options.legacy == "before")
        subprocess.run(["dotnet", "build", "-c", "Release", "-v:q"], cwd=directory, check=True)
        command = ["dotnet", "bin/Release/net8.0/Regression.dll"]
        if options.legacy:
            runpy.run_path(str(HERE / "legacy.py"))["exercise"](directory, command, options.legacy == "before")
        else:
            exercise(directory, command, options.quick)
