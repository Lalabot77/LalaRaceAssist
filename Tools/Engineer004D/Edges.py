"""Extra checks embedded only in the measured copy of the existing Daytona harness."""
from pathlib import Path


def install(edit):
    def insert(token, src):
        edit("RecoveryCases", token, src + "\n" + token)

    insert('    if (operation == "blocked"', r'''
    if (operation=="cold")
    {
        var watch=Stopwatch.StartNew();
        var doc=reader.Read(storageKey);
        double elapsed=watch.Elapsed.TotalMilliseconds;
        check(doc.Transaction==Guid.Parse(cut),"cold transaction");
        Console.WriteLine("COLD {0:F5}",elapsed);
        return;
    }
    if (operation=="wrong")
    {
        var doc=reader.Read(storageKey);
        var before=Directory.GetFiles(folder).ToDictionary(x=>x, File.ReadAllBytes);
        Arm();
        doc.Proposal=new EngineerOperation(reader);
        doc.Transaction=doc.Proposal.Id;
        var source004=new EngineerFrame{Event=Event,Entry="77-77"};
        if(cut=="event") source004.Event+="-foreign";
        if(cut=="lineage") doc.Recovery.PlanId=Guid.NewGuid();
        if(cut=="revision") doc.Operations.Revision--;
        if(cut=="checkpoint") doc.Recovery.Revision--;
        bool reached=false;
        Reject(()=>reader.Write(doc,null,source004,88,null,"Save",w=>{
            reached=true;return new Ticket(w);}),"wrong "+cut);
        check(!reached && !File.Exists(PathOf()+".tmp") &&
            before.All(kv=>File.ReadAllBytes(kv.Key).SequenceEqual(kv.Value)),"intact");
        Probe.Check(0,0,0,0);
        return;
    }
    if(operation=="reissue")
    {
        epoch=89;
        Restart(Now+4);
        check(session.FollowKey==null,"no auto follow");
        Guid id=Guid.Parse(cut);
        var request004=session.InspectRecovery("0436Z");
        check(request004!=null && request004.Block==null,"eligible challenge");
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        typeof(RecoveryPreview).GetField("Request",flags).SetValue(request004,id);
        typeof(EngineerOperation).GetField("Id",flags).SetValue(request004.Proposal,id);
        Arm();
        int baseline=Receipts();
        bool reissued004=session.RequestRecovery(request004,true);
        session.Flush();
        var disk004=reader.Read(storageKey);
        Console.WriteLine("REISSUE {0} {1} {2} {3} {4} {5} {6} {7} {8}",reissued004,Probe.Attempts,Probe.Admissions,
            Probe.AttemptsIO,Probe.Replaced,Receipts()-baseline,disk004.Transaction==id,Probe.Releases,
            RecoveryPreview.Z(disk004.Recovery.Rows[15].PitUtc));
        check(!reissued004 && Receipts()==baseline && disk004.Transaction!=id,"previously spent request denied");
        Probe.Check(0,0,0,0);
        return;
    }
    if (operation=="challenge")
    {
        Guid id=Guid.Parse(cut);
        var doc=reader.Read(storageKey);
        var before=Directory.GetFiles(folder).ToDictionary(x=>x, File.ReadAllBytes);
        Arm();
        var oldMax=doc.Operations.Max;
        foreach (bool flipped in new[]{false,true})
        {
            doc.Operations.Max=flipped ? !oldMax : oldMax;
            doc.Transaction=id;
            doc.Proposal=new EngineerOperation(reader);
            typeof(EngineerOperation).GetField("Id",System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic).SetValue(doc.Proposal,id);
            bool reached=false;
            Reject(()=>reader.Write(doc,null,new EngineerFrame{Event=Event,Entry="77-77"},88,null,
                "Save",w=>{reached=true;return new Ticket(w);}),"spent before delivery");
            check(!reached && !File.Exists(PathOf()+".tmp") && before.All(kv=>
                File.ReadAllBytes(kv.Key).SequenceEqual(kv.Value)),"no duplicate mutation");
        }
        Probe.Check(0,0,0,0);
        return;
    }
    if (operation=="blocked") { Arm(); epoch=long.Parse(args[3]); }
''')
    edit("RecoveryCases", "epoch = 99;\n        Restart(Now+5);", 'if(operation=="busy") epoch=99;\n        Restart(Now+5);')
    insert('    if (cut=="denied") commit=false;', r'''
    if (cut=="stale")
    {
        Probe.Step=point=>{
            if(point=="pending")
            {
                parked.Set();
                if(!release.Wait(15000)) throw new TimeoutException();
            }
        };
        check(session.Act("Select") && parked.Wait(5000),"park first");
        check(session.Act("Clear"),"queue second");
        race+="-other";
        generation++;
        Tick(2);
        release.Set();
        session.Flush();
        check(session.Record.Key!=storageKey && session.FollowKey==null,"new event isolated");
        check(previousBytes.SequenceEqual(File.ReadAllBytes(path)) &&
            File.ReadLines(path+".journal").Count(x=>x.EndsWith(" R"))==2,"both stale saves refused");
        Probe.Check(0,0,0,0);
        return;
    }
    if (cut=="capture")
    {
        var dir=Directory.CreateDirectory(folder+"-previous").FullName;
        foreach(var x in Directory.GetFiles(folder).Where(x=>!x.EndsWith(".lock")))
            File.Copy(x,Path.Combine(dir,Path.GetFileName(x)));
    }
    if (cut=="edge")
    {
        // Flush independent byte oracles before admission. No parking at the replace call.
        var dir=Directory.CreateDirectory(folder+"-before").FullName;
        Console.WriteLine("READY");
        Probe.Step=point=>{
            if(point=="pending")
            {
                foreach(var x in Directory.GetFiles(folder).Where(x=>!x.EndsWith(".lock")))
                    File.Copy(x,Path.Combine(dir,Path.GetFileName(x)));
            }
            if(point=="replace")
            {
                Console.WriteLine("EDGE "+Probe.Id+" "+Probe.Attempts+" "+Probe.Admissions+" "+Probe.AttemptsIO);
                Console.Out.Flush();
            }
            if(point=="replaced" || point=="published") Console.WriteLine(point);
        };
    }
    if (cut.StartsWith("hold-"))
    {
        string hold=cut.Substring(5);
        Probe.Step=point=>{
            if(point==hold) { parked.Set(); if(!release.Wait(15000)) throw new TimeoutException(); }
        };
    }
    if (cut.StartsWith("fault-"))
    {
        string stage=args[3], suffix=args[4]=="primary"?"":"."+args[4];
        string target=path+suffix;
        FileStream held=null;
        bool injected=false;
        void Block()
        {
            if (cut=="fault-dir") Directory.CreateDirectory(target);
            else if(cut=="fault-attribute") File.SetAttributes(target,FileAttributes.ReadOnly);
            else if(cut=="fault-reader") held=new FileStream(target,FileMode.Open,FileAccess.Read,FileShare.ReadWrite);
            else if(cut=="fault-mutate") File.AppendAllText(target," ");
            else if(cut=="fault-peer")
            {
                try { new EngineerStore(folder,storageKey).Read(storageKey); }
                catch(IOException) { injected=true; return; }
                throw new Exception("Peer acquired owned store");
            }
            else held=new FileStream(target,suffix==".tmp" && stage=="before" ? FileMode.CreateNew :
                FileMode.Open, FileAccess.ReadWrite,FileShare.None);
            injected=true;
        }
        Probe.Step=point=>{if(point==stage) Block();};
        try
        {
            if (stage=="before") Block();
            check(session.RequestRecovery(session.InspectRecovery("0435Z"),true),"queued fault");
            session.Flush();
        }
        finally
        {
            held?.Dispose();
            if(cut=="fault-attribute" && injected) File.SetAttributes(target,FileAttributes.Normal);
        }
        var after=Directory.GetFiles(folder).ToDictionary(x=>x, File.ReadAllBytes);
        bool peer=cut=="fault-peer", installed=stage=="replaced" || peer ||
            (stage=="admitted" && cut=="fault-attribute");
        int a=stage=="before"?0:1, done=installed?1:0;
        var loaded=Newtonsoft.Json.JsonConvert.DeserializeObject<EngineerEvent>(File.ReadAllText(path));
        Console.WriteLine("FAULT {0} {1} {2} {3} {4} {5} {6} {7} {8} {9}",Probe.Id,Probe.Attempts,
            Probe.Admissions,Probe.AttemptsIO,Probe.Replaced,Receipts()-receipts,loaded.Recovery.Audit.Count,
            Probe.Releases,session.Storage,injected);
        check(injected && loaded.Recovery.Audit.Count==done && Receipts()==receipts+(peer?1:0) &&
            (installed || previousBytes.SequenceEqual(File.ReadAllBytes(path))),"evidence");
        if (!peer)
        {
            check(session.Storage=="Unsaved" && session.FollowKey==null,"delivery failed");
            session.Act("Select");
            session.Flush();
            check(after.All(kv=>File.ReadAllBytes(kv.Key).SequenceEqual(kv.Value)) &&
                Directory.GetFiles(folder).Length==after.Count,"no retry");
        }
        Probe.Check(a,a,stage=="replace"?1:done,done);
        return;
    }
    if(cut=="subject")
        Probe.Step=point=>{ if(point=="pending") { local=3; Tick(Now); } };
    if(cut=="ticket")
        Probe.Step=point=>{ if(point=="admitted") epoch++; };
''')
    edit("RecoveryCases", 'if (cut=="shutdown" || cut=="switch"', 'if (cut.StartsWith("hold-") || cut=="shutdown" || cut=="switch"')
    edit("RecoveryCases", 'if (cut=="withdraw" || cut=="changed"', 'if (cut=="subject" || cut=="withdraw" || cut=="changed"')
    edit("RecoveryCases", 'if (cut=="late" || cut=="shutdown"', 'if (cut=="ticket" || cut=="late" || cut=="shutdown"')
    insert('    Console.WriteLine("RESULT " + Probe.Id);', '    if(cut=="edge") Console.WriteLine("released "+Probe.Releases);')
    edit("RecoveryCases", "if (Probe.Cut!=null) Probe.Releases++;", '''if (Probe.Cut!=null) {
            Probe.Releases++;
            if (Probe.Cut=="edge") Console.WriteLine("disposed");
        }''')
    token = "if (admission != null) Require(admission.TryTake(prepared));"
    edit("EngineerStore", token, '''if (Probe.Cut=="ticket")
                        {
                            var other=new EngineerWrite(prepared.Operation,origin,epoch,Destination,payload,pending.Kind);
                            Require(!admission.TryTake(other));
                        }
                        '''+token+'''
                        if (Probe.Cut=="ticket") Require(!admission.TryTake(prepared));''')
