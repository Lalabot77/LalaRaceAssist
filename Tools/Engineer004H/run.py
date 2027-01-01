"""Portable, isolated 004G inputs. See the 004H review for pins and commands."""
import csv
from pathlib import Path
import runpy
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
G = Path(sys.argv[2]).resolve(strict=True)
assert __debug__ and subprocess.check_output(["git","rev-parse","HEAD"],cwd=G,text=True).strip() == "c634958871729897cfe88d72a48e4de098ca52a7"
assert not subprocess.check_output(["git","status","--porcelain"],cwd=G)
before = "--before" in sys.argv
start = runpy.run_path(str((G if before else ROOT)/"Tools/Engineer004F1/run.py"))
check = start["continuity"]
run = start["run"]
review = G/"Docs/Reviews/2027-01-01_Race_Engineer_004G"


def install(edit):
    start["install"](edit)
    code = (G/"Tools/Engineer004G/Observe.cs.txt").read_text()
    if not before:
        # Keep the original 600 observations and all seed/owner checks. Replace
        # only the failure expectations and allow for the fresh proof read.
        a = code.index('            if(cut=="reserve")')
        b = code.index('        if(!withdraw',a)
        code = code[:a]+'''            check(!session.Record.ProtectedReserve && session.Record.Recording==null &&
                session.Record.Recovery==null && session.InspectRecovery()==null,"no withdrawn history");
        }
''' + code[b:]
        a = code.index('        if(reserveOnly && !withdraw)')
        b = code.index('        Sample(601',a)
        code = code[:a]+'''        check(availableG==600 && publishedG==600,"all live frames");
        if(reserveOnly && !withdraw) check(session.Storage=="Reserve held","reserve remains held");
''' + code[b:]
        code = code.replace('            Sample(603);','            Sample(603); session.Flush(); Sample(604);')
        code = code.replace('!session.Available && session.Storage=="Reserve held"', 'session.Available && session.Storage=="Reserve held"')
        code = code.replace('            if(session.Available) availableG++;','''            if(n<=600) {
                check(Equals(session.Read("Overview.Rank"),2) && Equals(session.Read("Track.Ahead1.Number"),"2") &&
                    Equals(session.Read("RaceRemainingSec"),4000-n/60d) && session.Record.Current!=null,"live timing and traffic");
                bool zeroG=withdraw && cut=="reserve" && n<60;
                check(Equals(session.Operation("ReserveLocal"),zeroG) &&
                    Equals(session.Operation("ReservePercent"),zeroG?0d:10d) &&
                    Math.Abs((double)session.Operation("Reserve")-(zeroG?0:.32))<1e-9,"immediate margin");
                if(n>=240) check(Equals(session.Operation("Fuel"),0d),"measured zero");
            }
            if(session.Available) availableG++;''')
        assert 'FAIL E' not in code and 'immediate margin' in code
        code += (HERE/"Checks.cs.txt").read_text()
    token = '    if (operation=="inspect")'
    edit('RecoveryCases',token,code+'\n'+token)


def observe(out):
    with (review/"Observation.csv").open() as stream:
        rows=list(csv.DictReader(stream))
    assert len(rows)==28
    for row in rows:
        kind,mode=row["history"],row["mode"]
        path = out/("obs-"+kind+"-"+mode)
        path.mkdir()
        proof = check.independent(path)
        proof.mkdir()
        if kind == 'start':
            run(path,'joinCut/ok')
        elif kind != 'empty':
            run(path,'seedG/'+(kind if kind in ('ordinary','recovery','reset') else 'reserve'))
        if kind == 'missing':
            next(proof.glob('*.head')).unlink()
        elif kind == 'damaged':
            next(proof.glob('*.head')).write_bytes(b'bad')
        elif kind == 'hold':
            Path(str(next(proof.glob('*.head')))+'.hold').write_bytes(b'hold')
        original=check.files(path),check.files(proof)
        output=run(path,'observeG/'+kind+'/'+mode)
        result=next(x for x in output.splitlines() if x.startswith("OBS "))
        if before:
            assert result=="OBS "+" ".join(row.values()),result
        print(result,flush=True)
        if mode not in ('restore','withdraw','withdraw-driver','switch') and kind not in ('ordinary','empty'):
            assert original==(check.files(path),check.files(proof))


if __name__=="__main__":
    assert set(sys.argv[3:]) <= {"--before","observe","extra"}
    with tempfile.TemporaryDirectory() as tmp:
        out=Path(tmp)
        start["project"](out,False,install)
        if "extra" not in sys.argv:
            observe(out)
        if not before and "observe" not in sys.argv:
            for case in ("follow","start","pending","admitted","replaced","held-edit","held-damage","held-replace",
                         "role","substitute","subject","offline-gap","offline","reach","unknown","working","local",
                         "nonzero","reset","epoch","provider","admit","gap-loss","load-original","held-lost","start-reset","start-zero"):
                for role in ("driver","observer"):
                    print(run(out/(case+"-"+role),"authorityH/"+case+"/"+role).strip(),flush=True)
