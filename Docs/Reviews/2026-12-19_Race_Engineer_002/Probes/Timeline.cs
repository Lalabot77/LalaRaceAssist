// Offline callback test against the compiled assembly. No command transport or live file paths.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Diagnostics;

class Timeline
{
    const BindingFlags Flags = BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance;
    static readonly Assembly Product = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"LaunchPlugin.dll"));
    static object New(string name) => Activator.CreateInstance(Product.GetType("LaunchPlugin."+name,true),true);
    static void Set(object o,string name,object v) => o.GetType().GetField(name,Flags).SetValue(o,v);
    static object Get(object o,string name)
    {
        var f=o.GetType().GetField(name,Flags);
        return f==null ? o.GetType().GetProperty(name,Flags).GetValue(o) : f.GetValue(o);
    }
    static object Call(object o,string name,params object[] args) => o.GetType().GetMethod(name,Flags).Invoke(o,args);
    static int Main(string[] args)
    {
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        bool ok=true;
        // Private relief extract columns: frame,offset,time,num,phase,player,camera,lap,fuel,rank,pct,lane.
        bool roles=args.Length==3 && args[1]=="--role";
        var fuel=new Dictionary<double,string[]>();
        if(roles)
            foreach(string row in File.ReadLines(args[2]).Skip(1))
            {
                var cells=row.Split(',');
                double t=double.Parse(cells[1]);
                if(t>2600 && t<2630)fuel.Add(Math.Round(t,7),cells);
            }
        foreach(string mode in roles ? new[]{"0","83","166"} : new[]{"Drive","Off","EntryGap","LaneGap","ExitGap","StintGap"})
        {
            var ctx=New("EngineerContext");var s=New("EngineerSession");var pit=New("PitObservation");var role=New("DriverAuthority");
            var inputs=New("EngineerInputs");
            Set(inputs,"Capacity",87d);Set(inputs,"Normal",3.2d);
            const string t="DataCorePlugin.GameRawData.Telemetry.", y="DataCorePlugin.GameRawData.SessionData.", g="DataCorePlugin.GameData.";
            const string d=y+"DriverInfo.",r=d+"Drivers03.";
            var publish=s.GetType().GetMethod("Publish",Flags);
            int eligible=0,blocked=0,authority=0,transitions=0,withdrawn=0;
            bool? previous=null;
            bool reported=false,preview=false,stale=false,gap=false;
            string key=null;
            int frames=0, before=0, after=0, edge=-1, last=-1;
            double next=roles ? 2600+int.Parse(mode)/1000d : 0;
            foreach(var line in File.ReadLines(args[0]))
            {
                var a=line.Split('\t');
                if(a[0]!="D")continue;
                double when=double.Parse(a[1]);
                if(roles && (when<=2600 || when>=2630))continue;
                int slot=int.Parse(a[2]);
                object[] Indexed(int n) {var ar=new object[64];ar[slot]=a[n];return ar;}
                var v=new Dictionary<string,object>{
                    [t+"PlayerCarIdx"]=slot,[y+"WeekendInfo.SubSessionID"]=a[3],[y+"WeekendInfo.TeamRacing"]=a[4],
                    [d+"DriverCarIdx"]=a[5],[d+"DriverUserID"]=a[6],[r+"UserID"]=a[7],[r+"TeamID"]=a[8],
                    [r+"CarNumber"]=a[9],[r+"CarIdx"]=slot,[d+"PaceCarIdx"]=a[10],[t+"SessionTime"]=a[11],
                    [t+"SessionState"]=a[12],[t+"SessionNum"]=a[13],[t+"CamCarIdx"]=a[14],[t+"IsOnTrack"]=a[15],
                    [t+"IsOnTrackCar"]=a[16],[t+"IsReplayPlaying"]=a[17],[t+"PlayerCarTeamIncidentCount"]=a[21],
                    [t+"CarIdxOnPitRoad"]=Indexed(22),[t+"CarIdxLapCompleted"]=Indexed(23),[t+"CarIdxLapDistPct"]=Indexed(24),
                    [t+"CarIdxLastLapTime"]=Indexed(25),[t+"CarIdxClassPosition"]=Indexed(26),[t+"CarIdxTrackSurface"]=Indexed(27),
                    [g+"ReplayMode"]="Replay",[g+"Spectating"]=false};
                Func<string,object> read=k=>v.TryGetValue(k,out object value)?value:null;
                Call(ctx,"Update",read);
                var f=Get(ctx,"Current");
                if(key==null)key=(string)Get(f,"Entry");
                if(key==null||!Equals(key,Get(f,"Entry")))throw new Exception("lost entry");
                Call(role,"Observe",f);
                Call(pit,"Update",f,bool.Parse(a[18]),bool.Parse(a[22]),3.6*double.Parse(a[19]));
                bool lane=(bool)Get(pit,"Lane");
                if((bool)Get(role,"Samples"))eligible++;
                if(!(bool)Get(pit,"Learn"))blocked++;
                if(Call(role,"CommandGeneration")!=null)authority++;
                if(previous!=null&&previous!=lane)transitions++;
                previous=lane;
                if(mode=="Off" || (mode=="EntryGap" && when>=2588 && when<2598) ||
                    (mode=="LaneGap" && when>=2613 && when<2625) ||
                    (mode=="ExitGap" && when>=2662 && when<2668) ||
                    (mode=="StintGap" && when>=2500 && when<2504))
                {
                    Call(s,"Suspend");gap=true;
                    if(Call(s,"Read","Stops")!=null||Call(s,"Operation","Fuel")!=null|| (bool)Call(s,"Act","Apply"))stale=true;
                    continue;
                }
                Call(s,"Update",f,null,read,lane);
                if(roles)
                {
                    var source=fuel[Math.Round(when,7)];
                    int index=int.Parse(source[0]);
                    if(index!=149255+frames++ || source[5]!=a[2] || source[6]!=a[14])
                        throw new Exception("incorrect role join");
                    bool driver=Equals(Get(f,"Driving"),true);
                    bool Mixed() => !driver && Equals(Call(s,"Operation","FuelSource"),"MEASURED");
                    if(!driver && edge<0)edge=index;
                    if(Mixed())before++;
                    if(when>=next)
                    {
                        do { next+=0.25; } while(next<=when);
                        var sample=New("EngineerInputs");
                        Set(sample,"Normal",3.2d);Set(sample,"Capacity",87d);
                        if(driver){Set(sample,"Measured",double.Parse(source[8]));last=index;}
                        Call(s,"SetInputs",sample);
                        var values=new object[publish.GetParameters().Length];values[0]=f;values[1]=read;values[6]=true;
                        publish.Invoke(s,values);
                        if(driver && !Equals(Call(s,"Operation","FuelSource"),"MEASURED"))
                            throw new Exception("missing driver measurement");
                    }
                    if(Mixed())after++;
                    continue;
                }
                if(gap)
                {
                    gap=false;
                    if(Call(s,"Read","Stops")!=null)stale=true;
                    else withdrawn++;
                }
                if(when<next)continue;
                next=when+0.25;
                Call(s,"SetInputs",inputs);
                var call=new object[publish.GetParameters().Length];call[0]=f;call[1]=read;call[6]=true;
                publish.Invoke(s,call);
                if(!reported && when>=2470)
                {
                    reported=(bool)Call(s,"Confirm",Get(s,"EditToken"),4.69,3.2,false,null,null);
                    if(!reported)throw new Exception("fuel confirmation");
                    preview=(bool)Call(s,"Act","Preview");
                }
                if(withdrawn>0 && ((bool)Call(s,"Act","Apply") || Call(s,"Operation","PreviewFuel")!=null))stale=true;
            }
            if(roles)
            {
                Console.WriteLine("phase={0} frames={1} lastDriverSample={2} loss={3} mixedBefore={4} mixedAfter={5}",
                    mode,frames,last,edge,before,after);
                ok &= frames==1631 && last>149255 && edge==150127 && before==0 && after==0;
                continue;
            }
            var e=Get(s,"Record");
            bool pass=authority==0 && transitions==2 && !stale;
            string result="";
            if(mode=="Off")pass &= e==null;
            else
            {
                var old=((IList)Get(e,"Actual"))[0];
                var ops=Get(e,"Operations");
                var duration=Get(old,"LaneSeconds");
                int trips=(int)Get(e,"Trips");
                bool interrupted=mode=="EntryGap"||mode=="StintGap";
                pass &= reported && preview && Equals(Get(ops,"Quantity"),4.69) && Equals(Get(ops,"Burn"),3.2)
                    && trips==(mode=="EntryGap"?0:1) && ((IList)Get(e,"Drivers")).Count==2 &&
                    (duration!=null)==(mode=="Drive"||mode=="StintGap") &&
                    (!interrupted || (Get(old,"Points")==null && (bool)Get(old,"Partial")));
                result=string.Format(" trips={0} lane={1} changes={2} pair={3}/{4}",trips,duration??"--",((IList)Get(e,"Drivers")).Count,Get(ops,"Quantity"),Get(ops,"Burn"));
            }
            Console.WriteLine("{0} {1} eligible={2} blockedLearn={3} authority={4} laneEdges={5} stale={6}{7}",mode,pass?"PASS":"FAIL",eligible,blocked,authority,transitions,stale,result);
            ok &= pass;
        }
        return ok?0:2;
    }
}
