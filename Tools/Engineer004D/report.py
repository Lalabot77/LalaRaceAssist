"""Read completed private runs only. Export non-identifying counts, sizes and distributions."""
from array import array
from collections import Counter
import csv
import json
from math import ceil
from pathlib import Path
import re
import sys
from campaign import get, digest, offsets

HERE = Path(__file__).resolve().parent
TRANSFER = HERE.parent / "Engineer004B"


def save(name, header, rows):
    with (review / (name + ".csv")).open("w", newline="") as table:
        writer = csv.writer(table, lineterminator="\n")
        writer.writerow(header.split())
        writer.writerows(rows)


def controls(log):
    lines = log.read_text().splitlines()
    control = Path(lines[0].split("Preserve ")[1])
    assert sum(int(m[1]) for s in lines if (m := re.search(r"PASS recovery process .* \((\d+) checks\)",s)))==182
    expected = (TRANSFER / "Results.txt").read_text().splitlines()
    actual = lines[lines.index(expected[0]):]
    assert actual[:46]==expected[:46]
    assert [s for s in expected if s.startswith("PASS ")] == [s for s in actual if s.startswith("PASS ")]
    rows=[]
    for line in actual[1:46]:
        op,cut,*counts=line.split()
        folder=control/"originals"/(op+"-"+cut)
        txn=(folder/"marker").read_text().split()[1]
        p,b,t,j=[get(folder,s) for s in ("",".bak",".tmp",".journal")]
        records=j.splitlines()
        complete=[json.loads(r[47:]) for r in records if r[45:47]==b"P " and r.endswith(b"}")]
        last=complete[-1]
        installed=counts[-1]=="1"
        if last["Id"]==txn:
            assert digest(p)==last["After" if installed else "Before"]
            assert digest(b)==last["Before" if installed else "Backup"]
            if installed:
                assert t is None
            else:
                assert digest(t)==last["After"]
        else:
            assert cut in ("half","unflushed","prepared","journal")
            assert digest(p)==last["After"] and digest(b)==last["Before"]
            if cut in ("prepared","journal"):
                assert json.loads(t)["Transaction"]==txn
        journal={"terminal":"partial-C","journal":"partial-P","published":"C"}.get(
            cut,"pending" if last["Id"]==txn else "unchanged")
        outcome="clean" if cut=="published" else "repair" if cut=="replaced" else "block"
        rows.append([op,cut,*counts,0,("new" if installed else "old") if p else "absent",
                     ("old" if installed else "priorBackup") if b else "absent",
                     len(t) if t is not None else "-",journal,outcome])
    save("Fixed","operation cut attempts admissions calls returned receipts installed disposed primary backup tempBytes journal cold",rows)
    ref=(TRANSFER / "LegacyResults.tsv").read_text().splitlines()
    actual=[s.split()[1:] for s in lines if s.startswith("PAIR ")]
    assert len(actual)==134 and actual==[s.split()[1:] for s in ref if s.startswith("004C\t")]
    for phase in ("first","again"):
        assert Counter(r[2] for r in actual if r[0]==phase)=={"Recovery_required":47,"Local":20}
    save("Legacy"," ".join(ref[0].split()[1:])+" disposals", [r+[r[4]] for r in actual])


def cuts(native, faults):
    rows=list(csv.DictReader(native.open()))
    assert len(rows)%24==0 and len(rows)>0
    assert Counter((r["op"],int(r["requested_us"])) for r in rows)=={
        (op,d):len(rows)//24 for op in ("Apply","Save","Undo") for d in offsets}
    assert all(r["sent"]=="1" and float(r["issue_us"])>=int(r["requested_us"]) for r in rows)
    header=[k for k in rows[0] if k!="id"]
    save("Native"," ".join(header),[[r[k] for k in header] for r in rows])
    data=[]
    for line in faults.read_text().splitlines():
        if " FAULT " in line:
            data.append([line.split()[0]]+line.split(" FAULT ")[1].split()[1:])
    assert len(data)==19 and all(row[-1]=="True" for row in data)
    save("Faults","case attempts admissions calls returned receipts effects disposed storage injected",data)


def stats(seq):
    values=sorted(seq)
    return [len(values)]+[round(values[ceil(q*len(values))-1],6) for q in (.5,.95,.99,1)]


def performance(history, burst, scale):
    distributions=[]
    def add(group,window,key,values):
        distributions.append([group,window,key,*stats(values)])

    for group,base in (("gap",history),("full",history),("burst",burst),("physical",scale)):
        if base is None:
            continue
        folder=base/group
        lines=(base/(group+".log")).read_text().splitlines()
        assert lines[-1].startswith("PASS recovery process")
        metrics=list(csv.DictReader((folder/"metrics.csv").open()))
        j=get(folder,".journal")
        p=get(folder)
        ids=[json.loads(line[47:])["Id"] for line in j.splitlines() if line[45:47]==b"P "]
        records=j.splitlines()
        assert len(ids)==len(set(ids))==len(metrics)+1 and len(records)==len(ids)*2
        refused=[i for i,r in enumerate(metrics) if r["committed"]=="False"]
        assert len(refused)==(2 if group=="gap" else 0)
        for i in refused:
            assert metrics[i]["kind"]=="Checkpoint" and float(metrics[i]["replace"])==0
            assert metrics[i+1]["kind"]=="Return" and metrics[i+1]["committed"]=="True"
        assert j.count(b" C\n")==len(ids)-len(refused)
        assert all(records[2*i+3][45:]==(b"R" if i in refused else b"C") for i in range(len(metrics)))
        assert ids[1:]==[r["id"] for r in metrics] and json.loads(p)["Transaction"]==ids[-1]
        assert get(folder,".tmp") is None
        metrics=[r for r in metrics if r["committed"]=="True"]
        print(group,len(metrics),len(j),len(p),len(j)/(len(metrics)+1))
        for key in ("age","wait","prep","verify","append","replace","latency","depth","bytes"):
            add(group,"all",key,(float(r[key]) for r in metrics))
        free=[s.split() for s in lines if s.startswith("FREE ")]
        if free:
            add(group,"all","workingSetBytes",(int(r[3]) for r in free))
            add(group,"all","managedBytes",(int(r[5]) for r in free))
        if group=="burst":
            add(group,"all","drain",(float(s.split()[2]) for s in lines if s.startswith("BURST ")))
            continue
        if group=="physical":
            blocks=[s.split()[1:] for s in lines if s.startswith("SCALE ")]
            assert int(blocks[-1][0])==len(metrics)
            for n,row in enumerate(blocks):
                start=n*512
                row.extend(stats(float(r["latency"]) for r in metrics[start:start+512])[1:])
                row.append(free[n+1][3])
            save("Scaling","writes elapsedMs blockMs journalBytes coldMs high oldestMs median p95 p99 max workingSetBytes",blocks)
            add(group,"all","cold",(float(r[4]) for r in blocks))
            width=512
            indices=(0,((len(metrics)//2)//512)*512,len(metrics)-width)
        else:
            events=[s.split()[1:] for s in lines if s.startswith("EVENT ")]
            assert len(events)==36
            save(group,"stint callbacks attempted admitted replaced receipts visits drivers gaps audits snapshot journal high oldestMs coldMs seconds edits reports corrections trips lap",events)
            add(group,"all","cold",(float(r[14]) for r in events))
            tickrate=int(next(s.split()[1] for s in lines if s.startswith("TICKS ")))
            samples=[]
            for i in range(1,37):
                ticks=array("i",(folder/f"ticks-{i}").read_bytes())
                assert min(ticks)>=0
                samples.append(Counter(ticks))
            assert sum(c.total() for c in samples)==int(events[-1][1])
            for window,start,end in (("all",0,36),("early",0,4),("middle",16,20),("late",32,36)):
                counts=sum(samples[start:end],Counter())
                ranks=[ceil(counts.total()*q) for q in (.5,.95,.99,1)]
                total=0
                result=[]
                for value in sorted(counts):
                    total+=counts[value]
                    while ranks and total>=ranks[0]:
                        result.append(value*1000/tickrate)
                        ranks.pop(0)
                distributions.append([group,window,"callback",counts.total(),*result])
            width=100
            indices=(0,len(metrics)//2-width//2,len(metrics)-width)
        for label,start in zip(("early","middle","late"),indices):
            for key in ("latency","verify","append","prep","replace","wait","bytes"):
                add(group,label,key,(float(r[key]) for r in metrics[start:start+width]))
    samples=(history/"provider/gate.txt").read_text().splitlines()
    assert len(samples)==86400
    add("ticket","all","gate",(int(v)*1000/tickrate for v in samples))
    save("Distributions","workload window metric count median p95 p99 max",distributions)


if __name__=="__main__":
    assert __debug__ and sys.flags.utf8_mode
    review, log, race, faults, history, burst, *scale = map(Path,sys.argv[1:])
    review.mkdir(exist_ok=True)
    controls(log)
    cuts(race,faults)
    performance(history,burst,scale[0] if scale else None)
