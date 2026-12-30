"""Offline only. Use the 004D sources in a separate clean checkout. No event input."""
import argparse
from collections import Counter
import csv
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile

PIN = "56fa17f81bae70471367eb96c328165f7fce34de"


def project(root, out):
    tools = root / "Tools"
    d = tools / "Engineer004D"
    runpy.run_path(str(tools / "Engineer004B/test.py"))["project"](out)

    def edit(name, token, replacement):
        path = out / (name + ".cs")
        src = path.read_text()
        assert src.count(token) == 1, token
        path.write_text(src.replace(token, replacement))

    runpy.run_path(str(d / "Edges.py"))["install"](edit)
    # Leave the original reissue assertion intact. Separate controls change one input at a time.
    token = '    if(operation=="reissue")'
    edit("RecoveryCases", token, r'''
    if(operation=="control")
    {
        epoch=89;
        Restart(Now+4);
        check(session.FollowKey==null,"detached");
        var preview004=session.InspectRecovery("0436Z");
        check(preview004!=null && preview004.Block==null,"eligible control");
        Guid old004=Guid.Parse(args[3]);
        var binding004=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        if(cut=="request" || cut=="noack")
            typeof(RecoveryPreview).GetField("Request",binding004).SetValue(preview004,old004);
        if(cut=="proposal" || cut=="noack")
            typeof(EngineerOperation).GetField("Id",binding004).SetValue(preview004.Proposal,old004);
        Arm();
        bool fresh004=cut=="fresh";
        check(session.RequestRecovery(preview004,cut!="noack")==fresh004,"submission");
        session.Flush();
        int effects004=fresh004?1:0;
        Probe.Check(effects004,effects004,effects004,effects004);
        var record004=reader.Read(storageKey);
        check(record004.Transaction!=old004 && record004.Recovery.Audit.Count==effects004 &&
            RecoveryPreview.Z(record004.Recovery.Rows[15].PitUtc)==(fresh004?"0436Z":"0440Z"),"control effect");
        return;
    }
''' + token)
    # Same history generator and wait points. Count bytes in successful JournalMatches reads.
    shutil.copyfile(d / "Meter.cs.txt", out / "Meter.cs")
    token = '    if (operation == "Load")'
    edit("RecoveryCases", token, (d / "Scale.cs.txt").read_text() + "\n" + token)
    runpy.run_path(str(d / "History.py"))["install"](edit)
    token = "_tail = _tail.ContinueWith"
    edit("EngineerSession", token,
         "var m004 = Meter.Enqueue(snapshot.Transaction, (snapshot.Through % 2400).ToString(System.Globalization.CultureInfo.InvariantCulture)); " + token)
    token = "                }\n            }, System.Threading.Tasks.TaskScheduler.Default);"
    edit("EngineerSession", token, "                    Meter.Finish(m004, committed);\n" + token)
    edit("EngineerStore", "private bool JournalMatches()", """
        internal static long Compared, Scans;
        private bool JournalMatches()""")
    token = "return offset == _journal.Length;"
    edit("EngineerStore", token, "Compared += offset; Scans++; " + token)
    token = '        Console.WriteLine("END '
    edit("RecoveryCases", token, '        Console.WriteLine("READS {0} {1}",EngineerStore.Scans,EngineerStore.Compared);\n' + token)
    subprocess.run(["dotnet", "build", "-c", "Release", "-v:q"], cwd=out, check=True)


def run(folder, *phase):
    r = subprocess.run(["dotnet", "bin/Release/net8.0/Regression.dll", folder, "storage/" + "/".join(phase)],
                       cwd=folder.parent, capture_output=True, text=True, timeout=300)
    for line in r.stdout.splitlines():
        if line.startswith(("REISSUE ", "READS ")):
            print(line, flush=True)
    if r.returncode:
        if phase[0] == "reissue":
            print("post-restart tail", [json.loads(p[47:])["Kind"]
                  for p in journal(folder).splitlines()[-4::2]], flush=True)
        print(r.stderr, flush=True)
        r.check_returncode()
    return r.stdout


def journal(folder):
    return next(folder.glob("*.json.journal")).read_bytes()


def restore(out):
    for case in ("intact", "rotated", "request", "proposal", "noack", "fresh", "strict"):
        folder = out / case
        txn = run(folder, "Apply", "capture").split("RESULT ")[1].split()[0]
        assert txn.encode() in journal(folder)
        if case == "rotated":
            run(folder, "verify", "Apply", txn, "clean")
        if case not in ("intact", "rotated"):
            older = out / (case + "-previous")
            for f in older.iterdir():
                shutil.copyfile(f, folder / f.name)
            assert {p.name: p.read_bytes() for p in folder.iterdir() if not p.name.endswith(".lock")} == {
                p.name: p.read_bytes() for p in older.iterdir()}
            assert txn.encode() not in journal(folder)
        before = journal(folder)
        print(case, flush=True)
        if case in ("intact", "rotated", "strict"):
            run(folder, "reissue", txn)
        else:
            run(folder, "control", case, txn)
        after = journal(folder)
        assert after.startswith(before)
        delta = after[len(before):].splitlines()
        kinds = [json.loads(line[47:])["Kind"] for line in delta[::2]]
        assert len(delta) == 2 * len(kinds) and all(line.endswith(b" C") for line in delta[1::2])
        print("new commits", kinds, flush=True)
        assert kinds == (["Return", "Apply"] if case == "fresh" else ["Return"])


def history(out):
    folder = out / "day"
    result = run(folder, "History", "36", "continuous")
    with (folder / "metrics.csv").open() as stream:
        queued = list(csv.DictReader(stream))
    assert len(queued) == 982 and all(m["committed"] == "True" for m in queued)
    times = Counter(int(float(m["kind"])) for m in queued)
    print("queued by stint second", sorted(times.items()))
    expected = {s: 36 for s in range(110, 2201, 110)}
    expected.update({0: 37, 1: 1, 4: 44, 241: 36, 1350: 36, 1733: 12, 2310: 36, 2325: 24, 2355: 36})
    assert times == expected
    lines = journal(folder).splitlines(keepends=True)
    assert len(lines) == 2 * (982 + 1)
    length = compared = 0
    kinds = Counter()
    ids = set()
    for p, c in zip(lines[::2], lines[1::2]):
        assert c.endswith(b" C\n") and p[45:47] == b"P "
        doc = json.loads(p[47:])
        assert doc["Id"] not in ids
        if ids:
            assert doc["Id"] == queued[len(ids) - 1]["id"]
        ids.add(doc["Id"])
        kinds[doc["Kind"]] += 1
        compared += 6 * length + 4 * len(p) + len(c)
        length += len(p) + len(c)
    assert json.loads(next(folder.glob("*.json")).read_bytes())["Transaction"] == queued[-1]["id"]
    assert not list(folder.glob("*.tmp"))
    assert f"READS {6 * len(ids) - 2} {compared}\n" in result
    print("including setup", len(ids), length, sorted(kinds.items()))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("checkout", type=Path)
    parser.add_argument("experiment", choices=["history", "restore"])
    args = parser.parse_args()
    root = args.checkout.resolve(strict=True)
    if not __debug__:
        raise SystemExit("Assertions required")
    assert subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=root, text=True).strip() == PIN
    assert not subprocess.check_output(["git", "status", "--porcelain"], cwd=root)
    with tempfile.TemporaryDirectory() as temp:
        output = Path(temp)
        assert not output.resolve().is_relative_to(root)
        project(root, output)
        (history if args.experiment == "history" else restore)(output)
