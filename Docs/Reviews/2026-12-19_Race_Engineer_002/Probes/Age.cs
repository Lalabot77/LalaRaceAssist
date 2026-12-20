// Offline callback test against the compiled assembly. No command transport or live file paths.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Diagnostics;

class Age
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
        bool silent=args.Length>1 && args[1]=="--silent";
        // Optional clock-only discontinuities. Do not seek a licensed user session.
        foreach(int offset in silent ? new[]{0,-1,1,-10,10} : new[]{0})
        foreach(string family in new[]{"D","S"})
        {
            var ctx=New("EngineerContext");var s=New("EngineerSession");var pit=New("PitObservation");
            var inputs=New("EngineerInputs");
            Set(inputs,"Capacity",87d);Set(inputs,"Normal",3.2d);
            if(family=="D")Set(inputs,"Measured",4.69d);
            const string t="DataCorePlugin.GameRawData.Telemetry.", y="DataCorePlugin.GameRawData.SessionData.", g="DataCorePlugin.GameData.";
            const string d=y+"DriverInfo.",r=d+"Drivers03.";
            var publish=s.GetType().GetMethod("Publish",Flags);
            var lines=File.ReadLines(args[0]).Select(row=>row.Split('\t')).Where(a=>a[0]==family && double.Parse(a[1])>=(family=="D"?2470:960)).Take(2).ToArray();
            object token=null;
            double start=double.Parse(lines[0][11]);
            foreach(var a in lines)
            {
                double when=double.Parse(a[1]);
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
                if(token!=null && offset!=0)v[t+"SessionTime"]=start+offset;
                Func<string,object> read=k=>v.TryGetValue(k,out object value)?value:null;
                Call(ctx,"Update",read);
                var f=Get(ctx,"Current");

                void Update()
                {
                    Call(pit,"Update",f,bool.Parse(a[18]),bool.Parse(a[22]),3.6*double.Parse(a[19]));
                    Call(s,"Update",f,null,read,Get(pit,"Lane"));
                }
                void Publish()
                {
                    Call(s,"SetInputs",inputs);
                    var call=new object[publish.GetParameters().Length];call[0]=f;call[1]=read;call[6]=true;
                    publish.Invoke(s,call);
                }
                Update();
                if(token==null)
                {
                    Publish();
                    token=Get(s,"EditToken");
                    bool initial=Call(s,"Read","Stops")!=null && Get(f,"Rank")!=null;
                    bool preview=(bool)Call(s,"Act","Preview");
                    if(offset==0)System.Threading.Thread.Sleep(2100);
                    else Set(f,"Received",(long)Get(f,"Received")-3*Stopwatch.Frequency);
                    bool expired=Call(s,"Read","Stops")==null && Call(s,"Operation","Fuel")==null && !(bool)Call(s,"Act","Apply");
                    if(!silent){ Call(ctx,"Update",read); f=Get(ctx,"Current"); Update(); Publish(); }
                    bool frozen=!(bool)Get(f,"Fresh") && Call(s,"Read","Stops")==null;
                    Console.WriteLine("{0} frame={1} offset={2} role={3} initial={4} preview={5} expired={6} sameClockHidden={7}",
                        family,a[28],when,Get(f,"Status"),initial,preview,expired,frozen);
                    ok &= initial && preview && expired && frozen;
                }
                else
                {
                    bool stale=Call(s,"Read","Stops")!=null;
                    Publish();
                    bool resumed=Call(s,"Read","Stops")!=null;
                    bool draft=Call(s,"Operation","PreviewBurn")!=null || (bool)Call(s,"Act","Apply");
                    bool edit=(bool)Call(s,"Confirm",token,10d,3d,false,null,null);
                    Console.WriteLine("{0} frame={1} offset={2} stale={3} fresh={4} oldEditApplied={5} oldDraft={6} override={7}",
                        family,a[28],when,stale,resumed,edit,draft,offset);
                    ok &= !stale && resumed && !edit && !draft;
                }
            }
        }
        return ok?0:2;
    }
}
