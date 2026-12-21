// Assembly probe. CSV carries indexed source frame, offset, session clock and official rank.
// All display participants, effective positions, distances and projection schedules are synthetic.
using System;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Globalization;
using System.Reflection;
using System.Collections.Generic;
using LaunchPlugin;
using Row = LaunchPlugin.OpponentsEngine.NativeCarRow;
using Target = LaunchPlugin.OpponentsEngine.OpponentTargetOutput;

class RankProbe
{
    const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    static object New(string name) => Activator.CreateInstance(typeof(Row).Assembly.GetType("LaunchPlugin.Engineer"+name,true),true);
    static object Call(object o,string method,params object[] args) => o.GetType().GetMethods(Flags).Single(m=>m.Name==method && m.GetParameters().Length==args.Length).Invoke(o,args);
    static void Set(object o,string key,object value) => o.GetType().GetField(key,Flags).SetValue(o,value);
    static object Get(object s,string k) => Call(s,"Read",k);
    static Row us=new Row { CarIdx=0, UserID=1, TeamID=11, CarNumber="01", OfficialPositionInClass=1, EffectivePositionInClass=1 };
    static Row rival=new Row { CarIdx=1, UserID=2, TeamID=22, CarNumber="02", OfficialPositionInClass=9, EffectivePositionInClass=1 };
    static Target leader=new Target { CarIdx=0, CarNumber="01", PositionInClass=1, IsValid=true, GapToPlayerSec=0, PaceDeltaSecPerLap=0, LapsToFight=0 };
    static int[] ranks={1,9};
    static object Read(string key)
    {
        if(key.EndsWith(".CarIdxClassPosition"))return ranks;
        if(key.EndsWith(".CarIdxLapDistPct"))return new[]{0.1,0.2};
        if(key.EndsWith(".CarIdxOnPitRoad"))return new[]{false,false};
        if(key.EndsWith(".CarIdxLap"))return new[]{1,1};
        if(key.EndsWith(".CarIdxLapCompleted"))return new[]{0,0};
        int n=key.IndexOf("Drivers",StringComparison.Ordinal);
        if(n<0)return null;
        int i=int.Parse(key.Substring(n+7,2))-1;
        if(i>1)return null;
        var row=i==0?us:rival;
        switch(key.Substring(n+10))
        {
            case "CarIdx":return i;
            case "UserID":return row.UserID;
            case "TeamID":return row.TeamID;
            case "CarNumber":return row.CarNumber;
            case "UserName":return i==0?"A":"B";
            default:return null;
        }
    }
    static int Main(string[] args)
    {
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        var session=New("Session");
        var rows=new Dictionary<int,Row>{{0,us}};
        var view=new Dictionary<string,object>();
        Func<string,object> read=Read;
        int count=session.GetType().GetMethod("Race",Flags).GetParameters().Length;
        if(count<6)
        {
            Set(session,"_currentRows",rows);
            if(count==4) Call(session,"Race",view,leader,"Leader",read);
            else Call(session,"Race",view,leader,"Leader",read,0);
        }
        else
        {
            var feed=New("Session+ClassFeed");
            Set(feed,"Player",0); Set(feed,"Position",1);
            Call(session,"Race",view,leader,"Leader",rows,new Dictionary<int,string>{{0,"A"}},feed);
        }
        bool ok=view["Leader.GapSec"]==null && view["Leader.PaceDeltaSec"]==null && view["Leader.FightLaps"]==null &&
            view["Leader.Line"].ToString().Contains("OUR CAR");
        Console.WriteLine("Self comparison {0} gap={1} line={2}",ok?"PASS":"FAIL",view["Leader.GapSec"]??"null",view["Leader.Line"]);
        if(count==6 && args.Length==1)
        {
            us.OfficialPositionInClass=10; us.EffectivePositionInClass=2;
            var feed=New("Session+ClassFeed");
            Set(feed,"Player",0); Set(feed,"Position",2); Set(feed,"Rows",new[]{us,rival});
            Set(feed,"Gap",(Func<Row,double?>)(r=>r==us?0:1));
            Set(feed,"Ahead",new Target{CarIdx=1,CarNumber="02",UserID=2,TeamID=22,PositionInClass=1,IsValid=true,GapToPlayerSec=1});
            foreach(int phase in new[]{0,83,166})
            {
                session=New("Session");
                int total=0,loss=0,stale=0,recovered=0,shown=0,edges=0;
                bool wasHeld=false,waiting=false;
                double next=phase/1000d;
                foreach(var line in File.ReadLines(args[0]))
                {
                    if(line.StartsWith("frame"))continue;
                    var parts=line.Split(',');
                    double now=double.Parse(parts[1]);
                    int raw=int.Parse(parts[9]); ranks[0]=raw;
                    var f=New("Frame");
                    Set(f,"Entry","11-01");Set(f,"Event","fixture");Set(f,"Player",0);Set(f,"Time",double.Parse(parts[2]));
                    Set(f,"SessionState",4);Set(f,"TeamRace",true);Set(f,"Team",11);Set(f,"Active",1);Set(f,"Number","01");
                    Set(f,"Replay",true);Set(f,"LastRank",10);
                    if(raw>0)Set(f,"Rank",raw);
                    Set(f,"Received",Stopwatch.GetTimestamp());
                    Call(session,"Update",f,null,read,false);
                    if(raw<=0)
                    {
                        loss++;
                        if(!wasHeld) edges++;
                        waiting=true;
                    }
                    wasHeld=raw<=0;
                    if(waiting && Get(session,"Ahead.CarIdx")!=null)stale++;
                    if(now>=next)
                    {
                        Call(session,"Project",f,read,null,feed,null,null,true,null);
                        next=now+0.25;
                        if(raw>0 && Get(session,"Ahead.CarIdx")!=null)
                        {
                            shown++;
                            if(waiting){recovered++;waiting=false;}
                        }
                    }
                    if(raw<=0 && Get(session,"Ahead.CarIdx")!=null)stale++;
                    total++;
                }
                Console.WriteLine("Phase {0} ms, frames {1}, absent {2}, edges {3}, stale reads {4}, confirmed returns {5}, positive publications {6}",phase,total,loss,edges,stale,recovered,shown);
                if(total!=93602 || loss!=2535 || edges!=5 || stale!=0 || recovered!=5 || shown==0)ok=false;
            }
        }
        return ok?0:2;
    }
}
