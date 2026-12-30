"""Independent NTFS byte oracles and fresh-process challenges. Keep original destinations."""
import base64
import csv
import hashlib
import json
import os
from pathlib import Path
import runpy
import shutil
import subprocess
import sys
from time import perf_counter_ns as clock

stop = runpy.run_path(str(Path(__file__).resolve().parents[1] / "Engineer004B/windows.py"))["stop_child"]
offsets = (0, 50, 100, 200, 350, 500, 750, 1500)


def get(folder, suffix=""):
    return next((p.read_bytes() for p in folder.glob("*.json"+suffix)), None)


def digest(data):
    return base64.b64encode(hashlib.sha256(data).digest()).decode() if data is not None else None


def command(folder, *args):
    return [exe, folder, "storage/" + "/".join(args)]


def run(folder, *args):
    r = subprocess.run(command(folder, *args), cwd=out, capture_output=True, text=True)
    print(folder.name, args, r.stdout.strip(), r.stderr.strip(), flush=True)
    r.check_returncode()
    return r.stdout


def cold(folder, op, txn, outcome):
    if outcome == "blocked":
        for interval in ("1", "98"):
            run(folder, "blocked", op, interval)
        return
    # Challenge before even the ordinary detached-return save, and again after rotation.
    j = get(folder, ".journal")
    run(folder, "challenge", txn)
    after = get(folder, ".journal")
    if outcome == "repair":
        assert after.startswith(j) and after[len(j):].endswith(b" C\n") and after.count(b"\n")==j.count(b"\n")+1
    else:
        assert j == after
    run(folder, "verify", op, txn, "clean")
    run(folder, "challenge", txn)


def edge(folder, op, delay, writer):
    with subprocess.Popen(command(folder, op, "edge"), cwd=out, stdout=subprocess.PIPE,
                          text=True) as child:
        try:
            assert child.stdout.readline().strip() == "READY"
            line = child.stdout.readline()
            start = clock()
            target = start + delay*1000
            requested = []
            while clock() < target:
                pass
            sent = stop(child, exe, lambda: requested.append(clock()))
            returned = clock()
            rc = child.wait(timeout=10)
            extra = child.stdout.read()
        finally:
            if child.poll() is None:
                stop(child, exe)
    (folder.parent / (folder.name+".log")).write_text(f"{line}{extra}\n{start} {requested} {returned} {rc}\n")
    marker, txn, attempts, won, tried = line.split()
    assert [marker, attempts, won, tried] == ["EDGE", "1", "1", "1"]
    prior = Path(str(folder)+"-before")
    shutil.copytree(folder, folder.parent / (folder.name+"-raw"))
    old, backup, new, pending = (get(prior, s) for s in ("", ".bak", ".tmp", ".journal"))
    record = json.loads(pending.splitlines()[-1][47:])
    assert record["Id"] == txn == json.loads(new)["Transaction"]
    assert (record["Before"], record["Backup"], record["After"]) == tuple(map(digest, (old,backup,new)))
    def identify(data):
        if data is None:
            return "absent"
        return {old:"old",backup:"priorBackup",new:"new"}.get(data,"other")
    p,b,t = [identify(get(folder,s)) for s in ("",".bak",".tmp")]
    actual = get(folder,".journal")
    assert actual.startswith(pending)
    tail = actual[len(pending):]
    status = "pending" if not tail else "C" if tail.endswith(b" C\n") else "torn"
    installed = p=="new" and b=="old" and t=="absent"
    outcome = ("repair" if status=="pending" else "clean") if installed and status!="torn" else "blocked"
    writer.writerow([folder.name,op,delay,round((requested[0]-start)/1000,2) if requested else "",
                     round((returned-start)/1000,2),rc,int(sent),txn,p,b,t,status,attempts,won,tried,
                     int("replaced" in extra),int(status=="C"),int(p=="new"),int("disposed" in extra),outcome])
    table.flush()
    assert "other" not in (p,b,t) and (not sent or rc!=0)
    cold(folder, op, txn, outcome)


def faults():
    for stage, files in [("before","primary bak tmp journal lock"),("admitted","primary bak tmp journal"),
                         ("replace","primary bak tmp"),("replaced","journal")]:
        for file in files.split():
            yield "fault-share",stage,file
    yield "fault-dir","before","tmp"
    yield "fault-attribute","before","journal"
    yield "fault-attribute","admitted","journal"
    yield "fault-mutate","admitted","tmp"
    yield "fault-reader","replace","primary"
    yield "fault-peer","admitted","lock"


if __name__=="__main__":
    if sys.platform!="win32" or not __debug__ or not sys.flags.utf8_mode or sys.version_info[:2]!=(3,12):
        raise SystemExit("Windows Python 3.12 -X utf8 with assertions required")
    out = Path(sys.argv[1]).resolve(strict=True)
    assert not out.is_relative_to(Path(__file__).resolve().parents[2])
    exe = (out / "out/Measured.exe").resolve(strict=True)
    os.environ.update(TMP=str(out), TEMP=str(out))
    work = out / sys.argv[2]
    work.mkdir()
    if sys.argv[2].startswith("restore"):
        # A negative regression. Do not silently accept a second admission.
        folder=work/"Apply"
        txn=run(folder,"Apply","capture").split("RESULT ")[1].split()[0]
        saved=shutil.copytree(folder,work/"committed")
        for case in ("event","revision","lineage","checkpoint"):
            run(folder,"wrong",case)
        # Reopening a session performs its own detached-return save. Give that
        # immediate session challenge an independent event, before any rotations.
        separate=work/"Return"
        initial=run(separate,"Apply","capture").split("RESULT ")[1].split()[0]
        run(separate,"reissue",initial)
        cold(folder,"Apply",txn,"clean")
        run(folder,"reissue",txn)
        shutil.copytree(folder,work/"rotated")
        older=work/"Apply-previous"
        for f in older.iterdir():
            shutil.copyfile(f,folder/f.name)
        assert all(get(folder,s)==get(older,s) for s in ("",".bak",".tmp",".journal"))
        assert json.loads(get(saved))["Transaction"]==txn and txn.encode() not in get(folder,".journal")
        run(folder,"reissue",txn)
    elif sys.argv[2].startswith("race"):
        with (work / "race.csv").open("x",newline="") as table:
            writer=csv.writer(table)
            writer.writerow("case op requested_us issue_us return_us exit sent id primary backup temporary journal attempts admissions calls returned_marker receipt installed disposed_marker cold".split())
            for n in range(int(sys.argv[3])):
                for op in ("Save","Apply","Undo"):
                    free=shutil.disk_usage(work).free
                    print("FREE",free,flush=True)
                    assert free>20*1024**3
                    for delay in offsets:
                        edge(work/f"{op}-{delay}-{n}",op,delay,writer)
    else:
        for cut,stage,file in faults():
            folder=work/f"{cut}-{stage}-{file}"
            output=run(folder,"Apply",cut,stage,file)
            txn=output.split("FAULT ")[1].split()[0]
            shutil.copytree(folder,work/(folder.name+"-raw"))
            if stage=="before" and file in ("primary","bak","lock","journal") and cut=="fault-share":
                # No outstanding preparation. A fresh owner can resume once the handle is gone.
                run(folder,"challenge",json.loads(get(folder))["Transaction"])
            else:
                cold(folder,"Apply",txn,"clean" if cut=="fault-peer" else
                     "repair" if stage=="replaced" or (stage=="admitted" and cut=="fault-attribute") else "blocked")
        run(work/"stale","Save","stale")
        for cut in ("hold-unflushed","hold-journal","hold-prepared","hold-pending","hold-replace","subject","ticket"):
            run(work/cut,"Apply",cut)
