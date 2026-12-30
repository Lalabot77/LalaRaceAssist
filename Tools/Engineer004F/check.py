"""Use only synthetic events and the pinned 004D workload. Never accept an event path."""
import base64
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
from measure import project, command, run

STAGES = ("begin","written","flushed","swapped","verified")


def hooks(edit):
    token = '    if(operation=="reissue")'
    edit("RecoveryCases",token,Path(__file__).with_name("Checks.cs.txt").read_text()+token)
    edit("RecoveryCases",'EndsWith(" R"))==2,"both stale saves refused"',
         'EndsWith(" R"))==1,"started refused and queued successor suppressed"')
    token = '    if (cut=="denied") commit=false;'
    edit("RecoveryCases",token,'''    if(cut=="exhaust" || cut=="lost")
    {
        Probe.Step=point=>{
            if (point==(cut=="lost"?"C-swapped":"P-written")) throw new IOException("synthetic failure");
        };
        check(session.RequestRecovery(session.InspectRecovery("0435Z"),true),"submit");
        session.Flush();
        int done004=cut=="lost"?1:0;
        Probe.Check(done004,done004,done004,done004);
        check(session.Storage=="Unsaved" && session.FollowKey==null && Receipts()==receipts+done004,"no false success");
        session.Act("Select");
        session.Shutdown();
        Probe.Check(done004,done004,done004,done004);
        return;
    }
    if(cut=="provider" || cut=="withdraw-proof")
        Probe.Step=point=>{ if(point=="P-flushed") {
            if(cut=="provider") session.RecoveryAuthority=f=>epoch;
            else epoch++;
        }};
    if(cut.StartsWith("R-") || cut.StartsWith("line-R") || cut=="local-R") commit=false;
    if(cut.StartsWith("line-F")) Probe.Step=point=>{if(point=="replace") throw new IOException();};
''' + token)
    edit("RecoveryCases",'if(cut=="event") source004.Event', 'if(cut=="entry") source004.Entry="77-78"; if(cut=="event") source004.Event')
    edit("RecoveryCases",'    Console.WriteLine("RESULT "', '    Probe.Hit("visible"); Console.WriteLine("RESULT "')
    edit("RecoveryCases",'if (cut=="subject" || cut=="withdraw"', 'if (cut=="provider" || cut=="withdraw-proof" || cut=="subject" || cut=="withdraw"')
    edit("EngineerStore",'File.Delete(_path + ".tmp");', 'File.Delete(_path + ".tmp"); Probe.Hit("R-clean");')
    token = "            _proof = next;"
    for key,point,prefix in [
        ("using (var stream = new FileStream(stage", "begin", True),
        ("stream.Write(encoded, 0, encoded.Length);","written",False),
        ("stream.Flush(true);","flushed",False),
        ("_proofHash = Hash(encoded);","swapped",True),
        (token,"verified",False)]:
        hit = 'Probe.Hit(outcome+"-'+point+'");'
        edit("EngineerContinuity",key,hit+" "+key if prefix else key+" "+hit)
    edit("Probe",' + Replaced);\n        Console.Out.Flush', ' + Replaced + " " + Releases);\n        Console.Out.Flush')
    edit("RecoveryCases",'Probe.Releases++;','Probe.Releases++; Probe.Hit("released");')
    key = "if (admission != null) Require(admission.TryTake(prepared));"
    edit("EngineerStore",key,key+' Probe.Hit("delivered");')
    key = "Append(PendingTag + JsonConvert.SerializeObject(pending));"
    edit("EngineerStore",key,key+' Probe.Hit("local-P");')
    key = "                    Append(Committed);\n                    Verify(payload"
    edit("EngineerStore",key,key.replace("Append(Committed);",'Append(Committed); Probe.Hit("local-C");'))
    key = "                        Append(Refused);"
    edit("EngineerStore",key,key+' Probe.Hit("local-R");')
    for name,space in (("temp",20),("line",16)):
        key = " "*space+"file.Flush(true);"
        hit = '"temp"' if name=="temp" else '(value.StartsWith("P ")? "line-P": "line-"+value)'
        edit("EngineerStore","\n"+key, '\n'+" "*space+'Probe.Hit('+hit+'+"-before"); file.Flush(true); Probe.Hit('+hit+'+"-after");')


def independent(folder):
    return Path(str(folder)+".continuity")


def files(folder):
    return {p.name:p.read_bytes() for p in folder.iterdir() if p.is_file() and not p.name.endswith(".lock")}


def replace(folder, contents):
    for p in folder.iterdir():
        if p.is_file() and p.name not in contents and not p.name.endswith(".lock"):
            p.unlink()
    for name,data in contents.items():
        (folder/name).write_bytes(data)


def check_held(folder,txn,case):
    proof=independent(folder)
    before=files(folder),files(proof)
    result=run(folder,"inspect/"+txn)
    assert (files(folder),files(proof))==before and "HELD " in result
    print("HELD",case,result.split("HELD ")[1].splitlines()[0],flush=True)


def restore(out):
    for phase in ("grid","six"):
        run(out/phase,phase+"/ok")
        print("PASS",phase)
    folder=out/"Apply"
    proof=independent(folder)
    txn=run(folder,"Apply/capture").split("RESULT ")[1].split()[0]
    for case in ("entry","event","lineage","revision","checkpoint"):
        run(folder,"wrong/"+case)
    print("PASS wrong identity and revisions")
    old=files(out/"Apply-previous")
    saved,head=files(folder),files(proof)
    run(folder,"reissue/"+txn)
    replace(folder,saved)
    replace(proof,head)
    run(folder,"verify/Apply/"+txn+"/clean")
    run(folder,"reissue/"+txn)
    rotated,advanced=files(folder),files(proof)
    print("PASS intact and rotated")
    h=next(iter(head))
    p=next(k for k in saved if k.endswith(".json"))
    for case,event,witness in [
        ("pre-Apply",old,head),("only primary",{**saved,p:old[p]},head),
        ("missing proof",saved,{}),("damaged proof",saved,{h:head[h][:-1]}),
        ("stale proof",rotated,head),("future proof",saved,advanced),
        ("missing event",{},head),("empty after loss",{},{}),
        ("operator hold",saved,{**head,h+".hold":b""}),
        ("unexpected suffix",{**saved,p+".journal":saved[p+".journal"]+b"broken"},head)]:
        replace(folder,event)
        replace(proof,witness)
        check_held(folder,txn,case)
    # The envelope is intact but the wrong local station or transaction is named.
    for case,field in [("station","Station"),("operation","Id"),("predecessor","Before")]:
        body=head[h][45:]
        value=json.loads(body)
        old_value=(value if field=="Station" else value["Operation"])[field].encode()
        body=body.replace(old_value,b"0"*len(old_value) if field!="Id" else b"11111111-1111-1111-1111-111111111111")
        replace(folder,saved)
        replace(proof,{h:base64.b64encode(hashlib.sha256(body).digest())+b"\n"+body})
        check_held(folder,txn,case)
    # Reuse the same destination with a completely separate lineage at equal depth.
    replace(folder,{})
    replace(proof,{})
    (out/"Apply-previous").rename(out/"first-snapshot")
    alt=run(folder,"Apply/capture").split("RESULT ")[1].split()[0]
    assert alt!=txn and json.loads((proof/h).read_bytes()[45:])["Sequence"]==json.loads(head[h][45:])["Sequence"]
    replace(folder,saved)
    check_held(folder,txn,"equal sequence fork")
    replace(proof,head)
    moved=out/"moved"
    shutil.copytree(folder,moved)
    shutil.copytree(proof,independent(moved))
    check_held(moved,txn,"copied destination")
    replace(folder,rotated)
    replace(proof,advanced)
    replace(folder,saved)
    check_held(folder,txn,"local marker restored")
    replace(proof,head)
    run(folder,"reissue/"+txn)
    assert files(folder)!=saved
    print("LIMIT both domains reverted, Return allowed")
    retired=out/"retired"
    tx=run(retired,"Retired/capture").split("RESULT ")[1].split()[0]
    replace(retired,files(out/"retired-previous"))
    check_held(retired,tx,"pre-retirement")
    for case in ("exhaust","lost","stale","withdraw-proof","provider","subject","ticket","hold-P-flushed","hold-C-flushed"):
        run(out/case,("Save" if case=="stale" else "Apply")+"/"+case)
        print("PASS",case)


def faults(out):
    # Linux supports cooperative .NET leases, but NTFS sharing around a
    # physical replacement and read-only attributes require Windows.
    for stage,targets in (("before","primary bak tmp journal lock"),
                          ("admitted","primary bak tmp journal"),("replaced","journal")):
        for target in targets.split():
            name=stage+"-"+target
            run(out/name,"Apply/fault-share/"+stage+"/"+target)
            print("PASS share",name)
    for case in ("dir/before/tmp","mutate/admitted/tmp","peer/admitted/lock"):
        run(out/case.split("/")[0],"Apply/fault-"+case)
        print("PASS",case)


def cuts(out):
    print("cut,attempts,admitted,calls,replaced,released,C,effects,independent_transitions,reopen")
    cases=["temp-before","temp-after","line-P-before","line-P-after","local-P","pending",
           "enter","admitted","delivered","replace","replaced","line-C-before","line-C-after","local-C",
           "published","released","visible","local-R","line-R-before","line-R-after","line-F-before","line-F-after","R-clean"]
    cases += [k+"-"+s for k in "PCR" for s in STAGES]
    for cut in cases:
        folder=out/cut
        with subprocess.Popen(command(folder,"Apply/"+cut),stdout=subprocess.PIPE,cwd=out,text=True) as child:
            try:
                marker=child.stdout.readline().split()
                assert marker and marker[0]=="CUT", (marker,cut)
            finally:
                if child.poll() is None:
                    child.kill()
                child.wait(timeout=10)
        txn=marker[1]
        counters=list(map(int,marker[2:]))
        proof=independent(folder)
        h=json.loads(next(proof.glob("*.head")).read_bytes()[45:])
        j=next(folder.glob("*.journal")).read_bytes().splitlines()
        p=json.loads(next(folder.glob("*.json")).read_bytes())
        installed=int(p["Transaction"]==txn)
        receipts=sum(line.endswith(b" C") and txn.encode() in j[i-1] for i,line in enumerate(j))
        steps=0 if h["Operation"]["Id"]!=txn else 1 if h["Outcome"]=="P" else 2
        assert len(p["Recovery"]["Audit"])==installed and receipts<=installed
        assert counters[3]==installed and counters[4]==int(cut in ("released","visible"))
        assert counters[1]==int(cut in ("admitted","delivered","replace") or cut.startswith("line-F") or installed)
        assert counters[0]==int(counters[1] or cut.startswith("R-") or cut=="local-R" or cut.startswith("line-R"))
        assert counters[2]==int(cut=="replace" or cut.startswith("line-F") or installed)
        assert not counters[0] or steps>=1
        assert steps==2 if cut in ("published","released","visible","C-swapped","C-verified","R-swapped","R-verified","R-clean") else steps<2
        if cut=="replaced":
            original=files(proof)
            replace(proof,{})
            check_held(folder,txn,"no proof before receipt repair")
            replace(proof,original)
        if cut=="admitted":
            original=files(folder)
            restored={k:v for k,v in original.items() if not k.endswith(".tmp")}
            restored[next(folder.glob("*.journal")).name]=b"\n".join(j[:-1])+b"\n"
            replace(folder,restored)
            check_held(folder,txn,"prefix before uncertain admission")
            replace(folder,original)
        if cut=="R-clean":
            assert h["Outcome"]=="R" and j[-1].endswith(b" R")
            run(folder,"challenge/"+txn)
            result="spent"
        elif installed and not list(proof.glob("*.next")):
            before=files(folder)
            run(folder,"cold/"+txn)
            after=files(folder)
            assert all(before[k]==v for k,v in after.items() if not k.endswith(".journal"))
            assert next(folder.glob("*.journal")).read_bytes().count(b" C\n")==sum(s.endswith(b" C") for s in j)+1-receipts
            assert json.loads(next(proof.glob("*.head")).read_bytes()[45:])["Outcome"]=="C"
            run(folder,"challenge/"+txn)
            result="verified" if steps==2 else "finish-head" if receipts else "finish-C"
        else:
            check_held(folder,txn,cut)
            result="blocked"
        print(cut,*counters,receipts,installed,steps,result,sep=",",flush=True)


if __name__=="__main__":
    with tempfile.TemporaryDirectory() as tmp:
        out=Path(tmp)
        project(out,False,hooks)
        for suite in (restore, cuts, faults):
            if len(sys.argv)==2 or suite.__name__ in sys.argv[2:]:
                suite(out)
