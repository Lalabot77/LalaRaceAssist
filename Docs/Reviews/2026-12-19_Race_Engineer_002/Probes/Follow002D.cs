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
        // Indexed levels, lane, stall and speed. Pit phases here are synthetic fixture inputs.
        var meter=Activator.CreateInstance(Product.GetType("LaunchPlugin.PitFuelMeasurement",true),true);
        var phase=Product.GetType("LaunchPlugin.PitPhase",true);
        var outcome=Product.GetType("LaunchPlugin.EngineerFuelResult",true);
        bool boxed=false;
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
            if (frame>57616 && !lane && lane==wasLane && offset<next) continue;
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
            Set(f,"Driving",true);Set(f,"Local",1);
            Set(inputs,"Measured",double.Parse(a[8]));
            if (frame==201324) Check(Call(s,"Read","Overview.FuelDetail")!=null,"armed before entry");
            Call(s,"Update",f,null,read,lane);
            bool stall=bool.Parse(a[13]);
            var result=Call(meter,"Observe",true,true,wasLane,lane,
                Enum.Parse(phase,stall?"InBox":boxed?"LeavingBox":lane?"EnteringPits":"None"),
                stall,double.Parse(a[17])*3.6,double.Parse(a[8]),80d,2d).ToString();
            boxed=stall;
            var start=(bool)Get(meter,"Started");
            if(start || result!="None" || (wasLane && !lane))
            {
                var fuel=result=="Completed"?Get(meter,"Litres"):null;
                if(result!="None") Console.WriteLine("frame={0} {1} net={2}",frame,result,fuel);
                for(int repeat=0;repeat<2;repeat++)
                    Call(s,"ObserveService",f,start,Enum.Parse(outcome,result=="None"?"Unknown":result),fuel,!stall);
            }
            if (frame!=201324) // Defer projection on the second entry only.
            {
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
            }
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
                int advances=Math.Min(trips-(lane?1:0),2);
                var history=(IList)Get(record,"Actual");
                var runs=(IList)Get(s,"Runs");
                Console.WriteLine("frame={0} visits={1} locked={2} {3}",frame,trips,Get(s,"LockedRuns"),Get(s,"Drift"));
                Check(history.Count==trips && Equals(Get(s,"LockedRuns"),advances+1),"visit and schedule counts");
                if(!lane)
                {
                    var visit=history[trips-1];
                    var decision=Get(visit,"Decision");
                    Check(Equals(Get(decision,"Choice"),trips<3?"Assumed":"Pending"),"service decision");
                    Check(Equals(Get(decision,"Run"),trips),"distinct run");
                    if(trips<3)
                    {
                        Check((double)Get(visit,"ActualFuelAdded")>0,"net measured");
                        double elapsed=(double)Get(Get(record,"Current"),"Start")-(double)Get(history[0],"Start");
                        Check(Equals(Get(runs[trips],"Start"),elapsed),"count lane time once");
                    }
                    else Check(Get(visit,"ActualFuelAdded")==null && Equals(Get(runs[3],"Elapsed"),"—"),"no box, hold");
                }
                wasLane=lane;
            }
        }
        Check(trips==3 && !wasLane && seen>10000 && tested,"coverage");
        Console.WriteLine("PASS recorded callbacks="+seen);
    }
    static void Main(string[] args)
    {
        RecordedStart(args[0]);
        Console.WriteLine("PASS assertions="+count);
    }
}
