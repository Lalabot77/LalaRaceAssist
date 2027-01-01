"""Matched offline 004D workload on its original product and the 004F candidate."""
from array import array
from collections import Counter
import csv
import json
from math import ceil
from pathlib import Path
import runpy
import shutil
import subprocess
import sys
import tempfile
import time

ROOT = Path(__file__).resolve().parents[2]
PIN = "56fa17f81bae70471367eb96c328165f7fce34de"


def evidence():
    d = Path(sys.argv[1]).resolve(strict=True)
    assert __debug__ and subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=d, text=True).strip() == PIN
    assert not subprocess.check_output(["git", "status", "--porcelain"], cwd=d)
    return d


def project(out, base, extra=None):
    source = evidence()
    d = source / "Tools/Engineer004D"
    runpy.run_path(str((source if base else ROOT) / "Tools/Engineer004B/test.py"))["project"](out)

    def edit(name, key, value):
        p = out / (name + ".cs")
        s = p.read_text()
        assert s.count(key) == 1, key
        p.write_text(s.replace(key, value))

    for key in ('Probe.Write(file,bytes,"half"); Probe.Hit("unflushed");',
                'Probe.Write(file,bytes,value.StartsWith("P ") ? "journal" : "terminal");'):
        edit("EngineerStore", key, "file.Write(bytes, 0, bytes.Length);")
    token = "_tail = _tail.ContinueWith"
    edit("EngineerSession", token, "var metric = Meter.Enqueue(snapshot.Transaction,kind); " + token)
    edit("EngineerSession", "bool committed = false;", "Meter.Start(metric); bool committed = false;")
    token = "                }\n            }, System.Threading.Tasks.TaskScheduler.Default);"
    edit("EngineerSession", token, "                    Meter.Finish(metric,committed);\n" + token)
    shutil.copyfile(d / "Meter.cs.txt", out / "Meter.cs")
    token = '    if (operation == "Load")'
    edit("RecoveryCases", token, (d / "Scale.cs.txt").read_text() + "\n" + token)
    for name in ("History", "Edges"):
        runpy.run_path(str(d / (name + ".py")))["install"](edit)
    if extra:
        extra(edit)
    subprocess.run(["dotnet", "build", "-c", "Release", "-v:q"], cwd=out, check=True)


def command(folder, phase):
    return ["dotnet", "bin/Release/net8.0/Regression.dll", folder, "storage/" + phase]


def run(folder, phase):
    return subprocess.check_output(command(folder, phase), cwd=folder.parent, text=True, timeout=360)


def rank(seq, q):
    return round(sorted(seq)[ceil(q*len(seq))-1], 4)


def measure(folder, phase, count, base):
    log = run(folder, phase).splitlines()
    with (folder / "metrics.csv").open() as f:
        metrics = list(csv.DictReader(f))
    j = next(folder.glob("*.journal")).read_bytes()
    lines = j.splitlines()
    ids = [json.loads(p[47:])["Id"] for p in lines[::2]]
    assert len(ids) == len(set(ids)) == len(metrics)+1 and len(lines) == 2*len(ids)
    assert ids[1:] == [m["id"] for m in metrics]
    assert all(lines[2*i+3][45:] == (b"C" if m["committed"]=="True" else b"R") for i,m in enumerate(metrics))
    assert not list(folder.glob("*.tmp")) and json.loads(next(folder.glob("*.json")).read_bytes())["Transaction"] == ids[-1]
    lat = [float(m["latency"]) for m in metrics if m["committed"]=="True"]
    assert len(lat) == count and len(metrics)-count == (2 if folder.name=="gap" else 0)
    proof = Path(str(folder)+".continuity")
    size = 0
    if not base:
        path, = proof.glob("*.head")
        head = json.loads(path.read_bytes()[45:])
        assert head["Sequence"]==len(ids) and head["Length"]==len(j) and head["Outcome"]=="C"
        assert head["Operation"]["Id"]==ids[-1] and not list(proof.glob("*.next"))
        size = path.stat().st_size
    callback = None
    if phase.startswith("History"):
        rate = int(next(s for s in log if s.startswith("TICKS ")).split()[1])
        times = Counter()
        for path in folder.glob("ticks-*"):
            times.update(array("i", path.read_bytes()))
        assert times.total()==(5180400 if folder.name=="gap" else 5184000)
        left = ceil(times.total()*.99)
        for tick,n in sorted(times.items()):
            left -= n
            if left <= 0:
                callback=round(tick*1000/rate,5)
                break
        drain = float(next(s for s in log if s.startswith("END ")).split()[8])
    elif folder.name=="burst":
        drain = float(next(s for s in log if s.startswith("BURST 11 ")).split()[2])
    else:
        drain = float(next(s for s in log if s.startswith("DONE ")).split()[3])
    cold,wall=[],[]
    for i in range(3):
        start = time.monotonic()
        read = run(folder,"cold/"+ids[-1])
        wall.append((time.monotonic()-start)*1000)
        cold.append(float(read.split("COLD ")[1].split()[0]))
    assert j == next(folder.glob("*.journal")).read_bytes()
    if not base:
        assert head == json.loads(next(proof.glob("*.head")).read_bytes()[45:])
    mem=[s.split() for s in log if s.startswith("FREE ")]
    mid=count//2
    print("004D" if base else "004F",folder.name,count,len(j),size,
          *(rank(w,.5) for w in (lat[:100],lat[mid-50:mid+50],lat[-100:])),
          rank(lat,.95),rank(lat,.99),rank(lat,1),max(int(m["depth"]) for m in metrics),
          rank([float(m["wait"]) for m in metrics],1),drain,rank(cold,1),rank(wall,1),callback,
          *(max((int(s[k]) for s in mem),default=0) for k in (3,5)),sep=",",flush=True)


if __name__=="__main__":
    print("build,run,C,journal,head,early,mid,late,p95,p99,max,depth,max_wait,shutdown,cold_max,wall_max,callback99,working,managed")
    for base in (True,False):
        with tempfile.TemporaryDirectory() as tmp:
            out=Path(tmp)
            project(out,base)
            for group,phase,count in (("full","History/36/continuous",982),("gap","History/36",984),
                                     ("burst","Burst/ok",384),("adverse","Scale/2048",2048)):
                measure(out/group,phase,count,base)
