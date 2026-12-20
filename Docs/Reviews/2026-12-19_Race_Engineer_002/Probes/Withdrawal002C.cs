// Sweep 20260117_205753 session clocks and rank through the real Update/Read methods.
// The field values after scheduled projections are synthetic. No host or opponent feed.
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Collections.Generic;

class Withdrawal002C
{
    const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly Assembly Product = Assembly.Load("LaunchPlugin");
    static object New(string name) => Activator.CreateInstance(Product.GetType("LaunchPlugin.Engineer"+name,true),true);
    static void Set(object o,string name,object value) => o.GetType().GetField(name,Flags).SetValue(o,value);
    static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        bool ok = true;
        foreach (int phase in new[]{0,83,166})
        {
            var s = New("Session");
            var type = s.GetType();
            var read = type.GetMethod("Read",Flags);
            var update = type.GetMethod("Update",Flags);
            var pub = type.GetMethod("Publish",Flags);
            Func<string,object> source = k => k.EndsWith("CarIdxLapDistPct") ? new[]{.5} : null;
            string[] keys = {"Ahead.CarIdx","Behind.CarIdx","Leader.CarIdx","Overview.Rank","Board1.Driver"};
            object[] values = {3,1,12,10,"Rival"};
            int lost=0, absent=0, stale=0, returned=0, total=0, gaps=0;
            bool waiting=false, seeded=false, held=false;
            double next=phase/1000d;
            foreach (var line in File.ReadLines(args[0]))
            {
                if (line.StartsWith("frame")) continue;
                var p=line.Split(',');
                double now=double.Parse(p[1]);
                int rank=int.Parse(p[9]);
                var f=New("Frame");
                Set(f,"Player",0); Set(f,"Active",1); Set(f,"Entry","test"); Set(f,"Event","fixture");
                Set(f,"Number","01"); Set(f,"SessionState",4); Set(f,"TeamRace",true); Set(f,"Replay",true);
                Set(f,"Time",double.Parse(p[2])); Set(f,"LastRank",10);
                if (rank>0) Set(f,"Rank",rank);
                Set(f,"Received",Stopwatch.GetTimestamp());
                update.Invoke(s,new object[]{f,null,source,false});
                if (rank<=0)
                {
                    absent++;
                    if (!held) lost++;
                    waiting=true;
                }
                held=rank<=0;
                object Get(string key) => read.Invoke(s,new object[]{key});
                if (waiting)
                {
                    if (Array.Exists(keys,key=>Get(key)!=null)) stale++;
                    if (seeded && !Equals(Get("Track.Ahead1.CarIdx"),34)) gaps++;
                }
                if (now>=next)
                {
                    var parameters=new object[pub.GetParameters().Length];
                    parameters[0]=f; parameters[1]=source; parameters[6]=true;
                    pub.Invoke(s,parameters);
                    var map=(Dictionary<string,object>)type.GetField("_display",Flags).GetValue(s);
                    map["Track.Ahead1.CarIdx"]=34;
                    if (!held)
                    {
                        for(int j=0;j<keys.Length;j++)map[keys[j]]=values[j];
                        if (!Array.TrueForAll(keys,key=>Get(key)!=null)) throw new Exception("fixture unavailable");
                        if (waiting) returned++;
                        waiting=false;
                        seeded=true;
                    }
                    else if (Array.Exists(keys,key=>Get(key)!=null)) stale++;
                    next=now+.25;
                }
                total++;
            }
            Console.WriteLine($"Phase {phase} ms frames {total}, absent {absent}, losses {lost}, seeded returns {returned}, stale reads {stale}, physical gaps {gaps}");
            ok &= total==93602 && absent==2535 && lost==5 && returned==5 && stale==0 && gaps==0;
        }
        return ok?0:2;
    }
}
