"""Disposable 004F projections only. Supply the pinned 004D tree and optionally suite names."""
import json
from pathlib import Path
import subprocess
import sys
import tempfile
here = Path(__file__).resolve().parent
sys.path.insert(0, str(here.parent / 'Engineer004F'))
import check as continuity
from measure import command, project, run


def install(edit):
    continuity.hooks(edit)
    token = '    if (operation=="inspect")'
    edit("RecoveryCases", token, (here/"Start.cs.txt").read_text()+token)
    token = "            if(history)"
    edit("RecoveryCases", token, '''            if(phase?.StartsWith("storage/join")==true)
            {
                if(field==EngineerContext.T+"CarIdxLapCompleted") return new[]{(int)distance};
                if(field==EngineerContext.T+"CarIdxLapDistPct") return new[]{distance%1};
                if(field==EngineerContext.T+"CarIdxLastLapTime") return new[]{110d};
                if(field==EngineerContext.T+"CarIdxTrackSurface") return new[]{3};
                if(field==EngineerContext.T+"PlayerCarTeamIncidentCount") return 7;
            }
''' + token)
    token = "            session.Update(f, folder, Read, lane);"
    edit("RecoveryCases",token,'''            if(phase?.StartsWith("storage/join")==true && time>0)
            {
                distance = time<Now ? 0 : time==Now ? 25.8 : phase.Contains("joinPlan") ? 25.81 : 26.1;
                if(race.EndsWith("-solo")) f.TeamRace=false;
            }
''' + token)


def cases(out):
    for case in ("Stall","Material","Dates","Parity","Busy","Queue","Normal","Monitor","Replay","Driver","Solo","Observer","Legacy","Plan"):
        print(case, run(out/case, "join"+case+"/ok").strip(),flush=True)
    for case in ("withdraw","lost"):
        print(run(out/case,"joinCut/"+case))
    path=out/"restart"
    print(run(path,"joinCut/ok"))
    print(run(path,"joinCold/ok"))


def cuts(out):
    phases = ("temp-before temp-after line-P-before line-P-after local-P pending enter admitted delivered "
              "replace replaced line-C-before line-C-after local-C published released visible local-R "
              "line-R-before line-R-after line-F-before line-F-after R-clean").split()
    phases += [k+"-"+s for k in "PCR" for s in continuity.STAGES]
    print("cut,attempts,admitted,calls,installed,releases,receipts,effects,transitions,reopen")
    for cut in phases:
        path = out / cut
        with subprocess.Popen(command(path,"joinCut/"+cut),stdout=subprocess.PIPE,cwd=out,text=True) as child:
            try:
                marker = child.stdout.readline().split()
                assert marker and marker[0]=="CUT", (cut,marker)
            finally:
                if child.poll() is None:
                    child.kill()
                child.wait(timeout=10)
        txn = marker[1]
        counts = list(map(int,marker[2:]))
        proof = continuity.independent(path)

        def pair():
            return continuity.files(path), continuity.files(proof)

        local,remote = pair()
        doc = next((json.loads(v) for k,v in local.items() if k.endswith(".json")),None)
        head = next((json.loads(v[45:]) for k,v in remote.items() if k.endswith(".head")),None)
        lines = next((v.splitlines() for k,v in local.items() if k.endswith(".journal")),[])
        committed = sum(line.endswith(b" C") for line in lines)
        effects = int(doc is not None)
        if doc:
            assert txn == doc["Transaction"] == doc["Recording"]["Id"] == doc["Recovery"]["Audit"][0]["Request"]
        if head:
            assert head["Operation"]["Id"] == txn and head["Sequence"] == 1
        steps = 0 if not head else 1 if head["Outcome"]=="P" else 2
        assert counts[3]==effects and committed<=effects
        assert counts[4]==int(cut in ("released","visible"))
        assert counts[1]==int(cut in ("admitted","delivered","replace") or cut.startswith("line-F") or effects)
        assert counts[0]==int(counts[1] or cut.startswith(("line-R","R-")) or cut=="local-R")
        assert counts[2]==int(cut=="replace" or cut.startswith("line-F") or effects)
        assert not counts[0] or steps>=1
        if effects and not list(proof.glob("*.next")):
            run(path,"joinRead/"+txn)
            now = pair()
            assert all(now[0][k]==v for k,v in local.items() if not k.endswith(".journal"))
            assert next(path.glob("*.journal")).read_bytes().count(b" C\n")==1
            assert json.loads(next(proof.glob("*.head")).read_bytes()[45:])["Outcome"]=="C"
            run(path,"joinRead/"+txn)
            assert pair()==now
            result = "verified" if steps==2 else "finish-head" if committed else "finish-C"
        elif cut=="R-clean":
            assert head["Outcome"]=="R" and lines[-1].endswith(b" R")
            for challenge in ("joinSpent", "joinSame"):
                run(path, challenge+"/"+txn)
                assert pair()==(local,remote)
            run(path, "joinFresh/"+txn)
            new = json.loads(next(path.glob("*.start.json")).read_bytes())["Transaction"]
            assert new != txn and next(path.glob("*.journal")).read_bytes().startswith(next(
                v for k,v in local.items() if k.endswith(".journal")))
            fresh = pair()
            for _ in range(2):
                run(path,"joinRead/"+new)
                assert pair()==fresh
            result = "spent"
        else:
            for _ in range(2):
                run(path,"joinHeld/"+txn)
                assert pair()==(local,remote)
            result = "blocked"
        print(cut,*counts,committed,effects,steps,result,sep=",",flush=True)


def separation(out):
    path = out/"isolate"
    run(path, "joinLegacy/ok")
    proof = continuity.independent(path)
    baseline, heads = continuity.files(path), continuity.files(proof)
    old, = (k for k in baseline if k.endswith(".json") and not k.endswith(".start.json"))
    primary = old[:-5]+".start.json"
    head = old[:-5]+".start.head"
    txn = json.loads(baseline[primary])["Transaction"]
    for defect in ("change-old","lose-old","backup-old","old-hold","old-journal","lose-head",
                   "lose-primary","temp-only","backup-only","orphan-head","missing-journal"):
        event, remote = baseline.copy(), heads.copy()
        if defect == "change-old":
            event[old] += b" "
        elif defect == "lose-old":
            del event[old]
        elif defect == "backup-old":
            event[old+".bak"] = event[old]
        elif defect == "old-hold":
            remote[old[:-5]+".head.hold"] = b"stop"
        elif defect == "old-journal":
            event[old+".journal"] = b""
        elif defect == "lose-head":
            del remote[head]
        elif defect == "lose-primary":
            del event[primary]
        elif defect in ("temp-only","backup-only"):
            event[primary+(".tmp" if defect=="temp-only" else ".bak")] = event.pop(primary)
        elif defect == "orphan-head":
            event = {old:baseline[old]}
        else:
            del event[primary+".journal"]
        continuity.replace(path,event)
        continuity.replace(proof,remote)
        for _ in range(2):
            run(path,"joinHeld/"+txn)
            assert (continuity.files(path),continuity.files(proof))==(event,remote)
        print("HELD",defect,flush=True)


def performance(out):
    import csv
    import time
    from measure import rank
    path=out/"sample"
    result=run(path,"joinScale/ok").splitlines()
    with (path/"metrics.csv").open() as f:
        rows=list(csv.DictReader(f))
    journal=next(path.glob("*.journal")).read_bytes()
    head=next(continuity.independent(path).glob("*.head")).read_bytes()
    lines=journal.splitlines()
    operations=[json.loads(line[47:]) for line in lines[::2]]
    ids=[op["Id"] for op in operations]
    assert len(ids)==len(set(ids))==len(rows) and ids==[m["id"] for m in rows]
    assert all(line[45:]==(b"C" if m["committed"]=="True" else b"R") for line,m in zip(lines[1::2],rows))
    assert operations[0]["Kind"]=="Start" and json.loads(head[45:])["Sequence"]==len(ids)
    t=[float(row["latency"]) for op,row in zip(operations,rows) if op["Kind"]=="Report"]
    drain=next(line.split() for line in result if line.startswith("DRAIN"))
    total=sum(line.endswith(b" C") for line in lines)
    assert len(t)==512 and len(ids)-total==7 and drain[2]=="0" and all(int(n)==total for n in drain[3:])
    cold,wall=[],[]
    for _ in range(3):
        start=time.monotonic()
        cold.append(float(run(path,"cold/"+ids[-1]).split("COLD ")[1].split()[0]))
        wall.append((time.monotonic()-start)*1000)
        assert next(path.glob("*.journal")).read_bytes()==journal
    mem=[line.split() for line in result if line.startswith("FREE ")]
    print(next(line for line in result if line.startswith("FIRST")))
    print("start completion",rows[0]["latency"],"C",total,"journal",len(journal),"head",len(head),
          "medians",rank(t[:100],.5),rank(t[-100:],.5),"p95",rank(t,.95),"depth",max(int(m["depth"]) for m in rows),
          "max wait",max(float(m["wait"]) for m in rows),"shutdown",drain[1],"cold",max(cold),"wall",round(max(wall),2),
          "working",max(int(s[3]) for s in mem),"managed",max(int(s[5]) for s in mem))


if __name__=="__main__":
    with tempfile.TemporaryDirectory() as tmp:
        out=Path(tmp)
        project(out,False,install)
        suites = (cases, cuts, separation, performance)
        assert not set(sys.argv[2:]) - {s.__name__ for s in suites}, "unknown suite"
        for suite in suites:
            if len(sys.argv)==2 or suite.__name__ in sys.argv[2:]:
                suite(out)
