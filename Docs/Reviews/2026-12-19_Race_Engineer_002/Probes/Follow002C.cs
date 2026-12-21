// Isolated synthetic planning checks against each compiled Release assembly.
using Newtonsoft.Json;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;

class PlanProbe
{
    const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly Assembly Product = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"LaunchPlugin.dll"));
    static object New(string name,params object[] args) => Activator.CreateInstance(
        Product.GetType("LaunchPlugin.Engineer"+name,true),Flags,null,args,null);
    static object Call(object o,string method,params object[] args) => o.GetType().GetMethod(method,Flags).Invoke(o,args);
    static object Get(object o,string key) => o.GetType().GetProperty(key,Flags)?.GetValue(o) ?? o.GetType().GetField(key,Flags)?.GetValue(o);
    static void Set(object o,string key,object value) => o.GetType().GetField(key,Flags).SetValue(o,value);
    static void Check(bool ok,string label)
    {
        if(!ok) throw new InvalidDataException(label);
        count++;
    }
    static int count;
    static void Reject(Action action,string text)
    {
        try { action(); }
        catch(TargetInvocationException e) when(e.InnerException is InvalidDataException &&
            e.InnerException.Message.Contains(text)) {count++;return;}
        throw new Exception("Allowed "+text);
    }
    static void Run(bool fromStart, bool rolling = false)
    {
        string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Plan-"+Guid.NewGuid().ToString("N"));
        var s=New("Session");
        Set(s,"PlanFolder",path);
        var inputs=New("Inputs");
        Set(inputs,"Normal",4d);Set(inputs,"Capacity",80d);
        void Tick(int t,bool lane=false)
        {
            var f=New("Frame");
            Set(f,"Number","12");Set(f,"Driver",t<930?"A":"B");
            Set(f,"Entry","team");Set(f,"Event","day");Set(f,"Player",0);Set(f,"Active",t<930?1:2);Set(f,"Replay",true);
            Set(f,"Time",100d+t);Set(f,"Received",Stopwatch.GetTimestamp());
            Set(f,"SessionState",t<0?3:4);
            Func<string,object> read=k=>{
                if(k.EndsWith("CarIdxLapCompleted"))return new[]{rolling && t<5 ? -1 : Math.Max(0,t/100)};
                if(k.EndsWith("CarIdxLap"))return new[]{rolling && t<5 ? 0 : 1 + Math.Max(0,t/100)};
                if(k.EndsWith("CarIdxLapDistPct"))return new[]{rolling && t<5 ? .96 + t*.008 : Math.Max(0,t%100)/100d};
                if(k.EndsWith("CarIdxTrackSurface"))return new[]{3};
                if(k.EndsWith("CarIdxLastLapTime"))return new[]{100d};
                if(k.EndsWith("PlayerCarTeamIncidentCount"))return 2;
                return null;
            };
            Call(s,"Update",f,null,read,lane);
            Call(s,"SetInputs",inputs);
            var publish=s.GetType().GetMethod("Publish",Flags);
            var args=new object[publish.GetParameters().Length];
            args[0]=f;args[1]=read;args[6]=true;
            publish.Invoke(s,args);
        }
        var plan=JsonConvert.DeserializeObject(@"{
            'Schema':1,'Source':'LOCAL','Start':'2027-01-30T23:50:00','Count':4,'Capacity':80,'Burn':4,
            'Pace':100,'Reserve':4,'Formation':4,'Lane':25,'Rate':2,'TyreTime':20,'Cadence':0,
            'Roster':[{'Driver':'A'},{'Driver':'B','AwayFrom':'2027-01-31T00:00:00','Until':'2027-01-31T02:00:00'}],
            'Changes':{}}",Product.GetType("LaunchPlugin.EngineerPlan",true));
        Call(s,"SaveOriginal",plan);
        Call(s,"SetPlan",plan,false,false);
        object Row(int i) => ((IList)Get(s,"Runs"))[i-1];
        bool Is(int i,string key,object value)=>Equals(Get(Row(i),key),value);
        object Trial(double value) => Call(s,"Preview",true,null,null,null,null,null,null,value,null);
        Check(Is(1,"Laps",18)&&Is(2,"Laps",19)&&Is(4,"Laps",19),"full schedule");
        Check(((string)Get(Row(2),"Status")).Contains("Driver away"),"conflict");
        if(fromStart)Tick(-1);
        Tick(0);
        if(!fromStart)
        {
            Reject(()=>Call(s,"SetPlan",plan,false,true),"uninterrupted");
            Check(Get(s,"FollowKey")==null,"late start");
            return;
        }
        if (rolling)
        {
            for(int i=1;i<5;i++)Tick(i);
            Reject(()=>Call(s,"SetPlan",plan,false,true),"uninterrupted");
            Tick(5);
            Check(Equals(Get(Get(s,"Record"),"FromStart"),true),"rolling zero withheld");
        }
        Call(s,"SetPlan",plan,false,true);
        var abandoned=Trial(40);
        Check(Is(3,"FillTo",null)&&Is(4,"Laps",19),"discard");
        var trial=Trial(36);
        Call(s,"Apply",trial);
        Check(Is(3,"FillTo",36d)&&Is(3,"Loss",41d)&&Is(4,"Laps",8)&&Is(4,"Loss",0d),"partial fill");
        Reject(()=>Call(s,"Apply",abandoned),"Stale");
        Reject(()=>Trial(4),"Final tank");
        var stale=Trial(32);
        for(int i=rolling?6:1;i<=900;i++)Tick(i,i==900);
        Check(Is(2,"Elapsed","—")&&((string)Get(s,"Drift")).Contains("pending"),"early pit");
        Reject(()=>Call(s,"Apply",stale),"Stale");
        for(int i=901;i<=960;i++)Tick(i,i<960);
        Check(Equals(Get(s,"LockedRuns"),1)&&Is(3,"Elapsed","—")&&Is(1,"Status","Service pending"),"no service proof");
        var record=Get(s,"Record");
        Check(Equals(Get(record,"Trips"),1)&&((IList)Get(record,"Drivers")).Count==2,"one observed change");
        for(int i=961;i<=3100;i++)Tick(i);
        Check(Equals(Get(s,"LockedRuns"),1)&&Equals(Get(record,"Trips"),1)&&
            Is(3,"Elapsed","—")&&((IList)Get(record,"Actual")).Count==1,"missed scheduled stop");
        for(int i=3101;i<=3161;i++)Tick(i,i<3161);
        Check(Equals(Get(s,"LockedRuns"),1)&&Is(4,"Elapsed","—"),"late second stop");
        Check(Trial(32)!=null && Is(3,"FillTo",36d),"future scenario without applying");
        Call(s,"Suspend");
        Tick(3162);
        Check(Get(s,"FollowKey")==null&&Is(2,"Start",1863d),"gap detaches");
        var other=New("Session");
        Set(other,"PlanFolder",path);
        var saved=Call(other,"Latest");
        Check(JsonConvert.SerializeObject(saved)==JsonConvert.SerializeObject(plan)&&
            Get(saved,"FinalTank")==null&&Directory.GetFiles(path).Length==1,"saved baseline");
    }
    // 20241227_230039, race at Sebring. Remap the indexed player to a synthetic slot.
    // CSV column 7 must be the indexed lap, not a scalar substitute.
    static void RecordedStart(string file)
    {
        var s=New("Session");
        var inputs=New("Inputs");
        Set(inputs,"Normal",4d);Set(inputs,"Capacity",80d);
        var plan=JsonConvert.DeserializeObject(@"{
            'Schema':1,'Source':'LOCAL','Start':'2027-01-30T23:50:00','Count':5,'Capacity':80,'Burn':4,
            'Pace':100,'Reserve':4,'Formation':4,'Lane':25,'Rate':2,'TyreTime':20,'Cadence':0,
            'Roster':[{'Driver':'A'},{'Driver':'B'}],'Changes':{}}",Product.GetType("LaunchPlugin.EngineerPlan",true));
        Call(s,"SetPlan",plan,false,false);
        int seen=0,trips=0;
        bool wasLane=false, tested=false;
        double next=0;
        foreach(string line in File.ReadLines(file))
        {
            if (line.StartsWith("frame")) continue;
            var a=line.Split(',');
            int frame=int.Parse(a[0]);
            if (frame<57328 || frame>211318) continue;
            double offset=double.Parse(a[1]);
            bool lane=bool.Parse(a[11]);
            if (frame>57616 && frame!=201325 && lane==wasLane && offset<next) continue;
            next=offset+.25;
            seen++;
            var f=New("Frame");
            Set(f,"Number","12");Set(f,"Driver","A");
            Set(f,"Entry","car");Set(f,"Event","race");Set(f,"Player",0);Set(f,"Active",1);Set(f,"Replay",true);
            Set(f,"Time",double.Parse(a[2]));Set(f,"Received",Stopwatch.GetTimestamp());Set(f,"SessionState",int.Parse(a[4]));
            Func<string,object> read=k=>{
                if(k.EndsWith("CarIdxLapCompleted"))return new[]{int.Parse(a[20])};
                if(k.EndsWith("CarIdxLap"))return new[]{int.Parse(a[7])};
                if(k.EndsWith("CarIdxLapDistPct"))return new[]{double.Parse(a[10])};
                if(k.EndsWith("CarIdxTrackSurface"))return new[]{int.Parse(a[21])};
                if(k.EndsWith("CarIdxLastLapTime"))return new[]{double.Parse(a[19])};
                if(k.EndsWith("PlayerCarTeamIncidentCount"))return int.Parse(a[18]);
                return null;
            };
            Set(f,"Driving",true);
            Set(inputs,"Measured",double.Parse(a[8]));
            if (frame==201324) Check(Call(s,"Read","Overview.FuelDetail")!=null,"armed before entry");
            Call(s,"Update",f,null,read,lane);
            if (frame==201324) continue; // Projection is not due on the entry callback.
            if (frame==201325)
            {
                Check(Call(s,"Read","Overview.FuelDetail")==null,"withdraw before new inputs");
                tested=true; Console.WriteLine("201325 after Update: prior detail withdrawn");
            }
            Call(s,"SetInputs",inputs);
            if (frame==201325) Check(Call(s,"Read","Overview.FuelDetail")==null,"no revival from inputs");
            var pub=s.GetType().GetMethod("Publish",Flags);
            var args=new object[pub.GetParameters().Length];
            args[0]=f;args[1]=read;args[6]=true;
            pub.Invoke(s,args);
            var record=Get(s,"Record");
            if (frame==201325) Check(Call(s,"Read","Overview.FuelDetail")!=null,"fresh projection");
            if (frame<57616 && (bool)Get(record,"FromStart")) throw new Exception("premature coverage");
            if (frame==57615) Reject(()=>Call(s,"SetPlan",plan,false,true),"uninterrupted");
            if (frame==57616)
            {
                Check(Equals(Get(record,"FromStart"),true),"first indexed crossing");
                Call(s,"SetPlan",plan,false,true);
                Check(Equals(Get(Get(record,"Current"),"FirstLap"),0),"first completed baseline");
            }
            if (frame>=57616 && Get(s,"FollowKey")==null) throw new Exception("detached at "+frame);
            if (lane!=wasLane)
            {
                if (lane) trips++;
                Check(Equals(Get(record,"Trips"),trips),"entry count");
                Check(Equals(Get(s,"LockedRuns"),1),"retain planned service independently of visits");
                var runs=(IList)Get(s,"Runs");
                Check(Equals(Get(runs[0],"Status"),"Service pending") &&
                    Equals(Get(runs[1],"Elapsed"),"—"),"pending with no invented timing");
                Console.WriteLine("frame={0} trips={1} {2}",frame,trips,Get(s,"Drift"));
                wasLane=lane;
            }
        }
        Check(trips==3 && !wasLane && seen>10000 && tested,"coverage");
        Console.WriteLine("PASS recorded callbacks="+seen);
    }
    static void Main(string[] args)
    {
        if(args.Length==1) { RecordedStart(args[0]);return; }
        Run(false);Run(true);Run(true,true);
        Console.WriteLine("PASS assertions="+count);
    }
}
