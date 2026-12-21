// Isolated accelerated session with synthetic seconds. Not a real-time or connected trial.
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;

class Endurance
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
    }
    static void Main()
    {
        string dir=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Run-"+Guid.NewGuid().ToString("N"));
        var store=New("Store",dir,"fixture/team");
        var f=New("Frame");
        Set(f,"Event","fixture"); Set(f,"Entry","team"); Set(f,"Active",1);
        Set(f,"Player",0); Set(f,"SessionState",4); Set(f,"Replay",false);
        var session=New("Session");
        var lap=new int[1]; var pct=new double[1]; var last=new[]{100d}; var surface=new[]{3};
        int points=0,active=1,swaps=0,checks=0;
        var telemetry=new Dictionary<string,object>{
            ["CarIdxLapCompleted"]=lap,["CarIdxLapDistPct"]=pct,["CarIdxLastLapTime"]=last,["CarIdxTrackSurface"]=surface
        };
        Func<string,object> read=k=>telemetry.TryGetValue(k.Substring(k.LastIndexOf('.')+1),out var value)?value:null;
        for(int sec=0;sec<=86400;sec++)
        {
            int phase=sec%3600;
            bool lane=phase>=3500 && phase<3560;
            if(phase==3530 && sec/3600%3!=2)
            {
                active=active%4+1;
                Set(f,"Active",active);
                swaps++;
            }
            if(phase==1800)points++;
            telemetry["PlayerCarTeamIncidentCount"]=points;
            lap[0]=sec/100;pct[0]=(sec%100)/100d;
            Set(f,"Time",(double)sec); Set(f,"Received",Stopwatch.GetTimestamp());
            Call(session,"Update",f,dir,read,lane);
            if(sec==0 || sec==39601)
            {
                Call(session,"Flush");
                Call(session,"Update",f,dir,read,lane);
            }
            if(phase==0 && sec>0)
            {
                Call(session,"Flush");
                var loaded=Call(store,"Read","fixture/team");
                var rows=(IList)Get(loaded,"Actual");
                Check((string)Get(session,"Storage")=="Local","storage");
                Check(rows.Count==sec/3600 && Equals(Get(loaded,"Trips"),rows.Count),"trip count");
                Check(((IList)Get(loaded,"Drivers")).Count==swaps+1,"swaps");
                Check(Equals(Get(loaded,"Total"),points),"incident total");
                foreach(object row in rows)
                {
                    Check(Equals(Get(row,"LaneSeconds"),60d),"lane coverage");
                    Check(!(bool)Get(row,"Mixed"),"mixed on lane substitution");
                }
                checks++;
                if(sec==39600)session=New("Session");
            }
        }
        Console.WriteLine("PASS hours={0} swaps={1} no-change={2} incidents={3} files={4}",checks,swaps,checks-swaps,points,Directory.GetFiles(dir).Length);
    }
}
