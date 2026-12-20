// Exercise Update and Read between two projections. Prior row values are injected.
// Spot-A 20260117_205753, selected session clocks, remapped subject and redacted identity.
using System;
using System.Diagnostics;
using System.Reflection;
using System.Collections.Generic;

class HeldBoundary
{
    const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    static object New(string name) => Activator.CreateInstance(Assembly.Load("LaunchPlugin").GetType("LaunchPlugin.Engineer"+name,true),true);
    static void Set(object o,string name,object value) => o.GetType().GetField(name,Flags).SetValue(o,value);
    static int Main()
    {
        var s=New("Session");
        var type=s.GetType();
        var read=type.GetMethod("Read",Flags);
        Func<string,object> source=k=> k.EndsWith("CarIdxLapDistPct") ? new[]{.5} : null;
        object Tick(double time,int? rank)
        {
            var f=New("Frame");
            Set(f,"Player",0);Set(f,"Active",1);Set(f,"Entry","test");Set(f,"Event","fixture");
            Set(f,"Number","01");Set(f,"SessionState",4);Set(f,"TeamRace",true);Set(f,"Replay",true);
            Set(f,"Time",time);Set(f,"Received",Stopwatch.GetTimestamp());Set(f,"LastRank",10);Set(f,"Rank",rank);
            type.GetMethod("Update",Flags).Invoke(s,new object[]{f,null,source,false});
            return f;
        }
        var seed=Tick(31390.315494684546,10);
        var pub=type.GetMethod("Publish",Flags);
        var args=new object[pub.GetParameters().Length];
        args[0]=seed;args[1]=source;args[6]=true;
        pub.Invoke(s,args);
        var map=(Dictionary<string,object>)type.GetField("_display",Flags).GetValue(s);
        string[] keys={"Ahead.CarIdx","Behind.CarIdx","Leader.CarIdx","Overview.Rank","Track.Ahead1.CarIdx"};
        int[] values={3,1,12,10,34};
        for(int j=0;j<keys.Length;j++)map[keys[j]]=values[j];
        int Sample(int id)
        {
            int old=0;
            for(int j=0;j<keys.Length;j++)
            {
                var cur=read.Invoke(s,new object[]{keys[j]});
                if(j==4 && !Equals(cur,34))throw new Exception("physical lost");
                if(j<4 && cur!=null)old++;
            }
            Console.WriteLine("Frame {0} class fields {1}/4, physical retained",id,old);
            return old;
        }
        if(Sample(89869)!=4)throw new Exception("setup");
        Tick(31390.34882801788,null);
        int stale=Sample(89870);
        Tick(31390.448828017878,null);
        stale+=Sample(89877);
        Tick(31390.58216135121,10);
        stale+=Sample(89885);
        return stale>0?2:0;
    }
}
