// Offline callback test against the compiled assembly. No command transport or live file paths.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Diagnostics;

class Segments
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

        bool flags = args.Length==2 && args[0]=="--r06-flags";
        bool reset = args.Length==2 && args[0]=="--r02-reset";
        foreach(string file in args.Skip(flags || reset ? 1 : 0))
        {
            var ctx=New("EngineerContext");var s=New("EngineerSession");var pit=New("PitObservation");
            var inputs=New("EngineerInputs");
            Set(inputs,"Capacity",87d);Set(inputs,"Normal",3.2d);
            const string t="DataCorePlugin.GameRawData.Telemetry.", y="DataCorePlugin.GameRawData.SessionData.", g="DataCorePlugin.GameData.";
            const string d=y+"DriverInfo.",r=d+"Drivers03.";
            var publish=s.GetType().GetMethod("Publish",Flags);
            string prior="",key=null;
            double next=0,last=0;
            int epochs=0,count=0,withdrawn=0,leaks=0,visits=0,rearm=0,shown=0,passes=0;
            bool lane=false;
            int missing=0, rawFlags=0, asRepair=0, asFurled=0;
            string lastPoints=null,token=null;
            int seeded=0,cleared=0;
            object record=null;
            var bits=typeof(LaunchPlugin.CarSAEngine).GetMethod("GetCompromisedFlagBits",BindingFlags.Static|BindingFlags.NonPublic);
            foreach(var line in File.ReadLines(file).Skip(1))
            {
                var a=line.Split(',');
                var state=string.Join("|",a[3],a[4],a[5],a[6],a[9],a[11],a[12],a[13],a[14],a[15],a[16],a[18],a[20]);
                if(flags) state+="|"+a[22]+"|"+a[23];
                double when=double.Parse(a[1]);
                bool edit=reset && (a[0]=="71344" || a[0]=="102210");
                if(!edit && state==prior && when<next)continue;
                count++;
                prior=state;next=when+0.25;
                int slot=int.Parse(a[5]);
                object[] Indexed(int n) {var ar=new object[64];ar[slot]=a[n];return ar;}
                var v=new Dictionary<string,object>{
                    [t+"PlayerCarIdx"]=slot,[y+"WeekendInfo.SubSessionID"]=1,[y+"WeekendInfo.TeamRacing"]=false,
                    [d+"DriverCarIdx"]=slot,[d+"DriverUserID"]=1,[r+"UserID"]=1,[r+"TeamID"]=0,
                    [r+"CarNumber"]="01",[r+"CarIdx"]=slot,[d+"PaceCarIdx"]=-1,[t+"SessionTime"]=a[2],
                    [t+"SessionState"]=a[4],[t+"SessionNum"]=a[3],[t+"CamCarIdx"]=a[6],[t+"IsOnTrack"]=a[15],
                    [t+"IsOnTrackCar"]=a[16],[t+"IsReplayPlaying"]=false,[t+"PlayerCarTeamIncidentCount"]=a[18],
                    [t+"CarIdxOnPitRoad"]=Indexed(11),[t+"CarIdxLapCompleted"]=Indexed(20),[t+"CarIdxLapDistPct"]=Indexed(10),
                    [t+"CarIdxLastLapTime"]=Indexed(19),[t+"CarIdxClassPosition"]=Indexed(9),[t+"CarIdxTrackSurface"]=Indexed(21),
                    [g+"ReplayMode"]="Replay",[g+"Spectating"]=false};
                if(flags)
                {
                    v[t+"SessionFlags"]=a[22];
                    v[t+"CarIdxSessionFlags"]=Indexed(23);
                    v[y+"WeekendInfo.WeekendOptions.IncidentLimit"]="unlimited";
                    // Artificial valid slot, to check only the owner bit decoder.
                    if((int.Parse(a[23]) & 0x80000)!=0)
                    {
                        rawFlags++;
                        var candidate=new LaunchPlugin.CarSASlot { CarIdx=slot, IsValid=true, SessionFlagsRaw=int.Parse(a[23]) };
                        typeof(LaunchPlugin.CarSASlot).GetProperty("TrackSurfaceRaw",Flags).SetValue(candidate,int.Parse(a[21]));
                        object[] vector={candidate,false,false,false,false};
                        bits.Invoke(null,vector);
                        if((bool)vector[2])asFurled++;
                        if((bool)vector[3])asRepair++;
                    }
                }
                Func<string,object> read=k=>v.TryGetValue(k,out object value)?value:null;
                Call(ctx,"Update",read);
                var f=Get(ctx,"Current");
                if(Get(f,"Entry")==null) throw new InvalidDataException("no entry");
                Call(pit,"Update",f,bool.Parse(a[12]),bool.Parse(a[11]),3.6*double.Parse(a[17]));
                bool current=(bool)Get(pit,"Lane");
                Call(s,"Update",f,null,read,current);
                bool changedRecord=reset && record!=null && record!=Get(s,"Record");
                if(changedRecord)
                {
                    var replacement=Get(s,"Record");
                    if((int)Get(replacement,"Trips")!=0 || (bool)Get(s,"_dismissPit") ||
                        Get(Get(replacement,"Operations"),"Quantity")!=null)
                    {
                        Console.WriteLine("FAIL frame={0} previous dismissal={1} trips={2} quantity={3}",a[0],
                            Get(s,"_dismissPit"),Get(replacement,"Trips"),Get(Get(replacement,"Operations"),"Quantity"));
                        leaks++;
                    }
                    Console.WriteLine("New record at frame "+a[0]);
                    record=replacement;
                }
                bool change=!Equals(key,Get(f,"Event"));
                if(change)
                {
                    key=(string)Get(f,"Event");
                    epochs++;
                    if(reset && epochs>1)
                    {
                        var now=Get(s,"Record");
                        if(!changedRecord || token==null || (bool)Get(s,"_dismissPit") || (int)Get(now,"Trips")!=0 ||
                            ((IList)Get(now,"Actual")).Count!=0 || Get(now,"Current")!=null ||
                            Get(Get(now,"Operations"),"Quantity")!=null || (bool)Call(s,"Act","Apply"))
                            throw new InvalidDataException("state survived reset");
                        Console.WriteLine("Fresh history and editor at frame {0}",a[0]);
                        cleared++;
                    }
                    if(Call(s,"Read","Stops")!=null || Call(s,"Operation","PreviewFuel")!=null)leaks++;
                }
                Set(inputs,"Measured",double.Parse(a[8])); Call(s,"SetInputs",inputs);
                var call=new object[publish.GetParameters().Length];call[0]=f;call[1]=read;call[6]=flags || a[3]=="2";
                publish.Invoke(s,call);
                if(flags)
                {
                    var points=Call(s,"Read","Incidents");
                    var limit=Call(s,"Read","IncidentLimit");
                    if(!Equals(points,int.Parse(a[18])) || !Equals(limit,"unlimited"))missing++;
                    if(lastPoints!=a[18])
                        Console.WriteLine("Frame {0} displayed {1}",a[0],Call(s,"Read","Points"));
                    lastPoints=a[18];
                }
                if(edit)
                {
                    record=Get(s,"Record");
                    if(!(bool)Call(s,"Confirm",Get(s,"EditToken"),12d,3.2d,false,null,null) ||
                        !(bool)Call(s,"Act","Preview")) throw new InvalidDataException("edit at "+a[0]);
                    token=(string)Get(s,"EditToken");
                    seeded++;
                    Console.WriteLine("Confirmed and previewed at frame {0}",a[0]);
                }
                if(reset && token!=null && !edit)
                {
                    if(Call(s,"Operation","PreviewFuel")!=null || (bool)Call(s,"Act","Apply") ||
                        (bool)Call(s,"Confirm",token,12d,3.2d,false,null,null))
                        throw new InvalidDataException("stale preview or token at "+a[0]);
                }
                if(a[4]!="4")
                {
                    withdrawn++;
                    if(Call(s,"Read","Stops")!=null || Call(s,"Operation","Fuel")!=null)leaks++;
                }
                else if(Equals(Get(f,"Driving"),true) && a[9]=="1")shown++;
                if(a[4]=="4" && current && !lane)
                {
                    visits++;
                    bool hidden=(bool)Get(s,"_dismissPit");
                    if(!hidden && Equals(Call(s,"Read","Lane"),true))rearm++;
                    Call(s,"DismissPit");
                    if((bool)Get(s,"_dismissPit"))passes++;
                    Console.WriteLine("Entry frame={0} offset={1} stops={2} visible={3}",a[0],a[1],Call(s,"Read","Stops"),!hidden);
                }
                lane=current;last=when;
            }
            if(flags)
            {
                Console.WriteLine("Incidents/limit mismatches {0}, bit present {1}, helper furled {2}, repair {3}",missing,rawFlags,asFurled,asRepair);
                Console.WriteLine("Sampled callbacks {0}",count);
                if(missing!=0 || rawFlags==0 || asFurled!=rawFlags || asRepair!=0)return 2;
            }
            var history=(IList)Get(Get(s,"Record"),"Actual");
            Console.WriteLine("{0} callbacks={1} epochs={2} inactive={3} stale={4} drivingP1={5} entries={6} visible={7} dismissed={8} trips={9} lane={10}",
                Path.GetFileName(file),count,epochs,withdrawn,leaks,shown,visits,rearm,passes,Get(Get(s,"Record"),"Trips"),
                string.Join("/",history.Cast<object>().Select(row=>Get(row,"LaneSeconds")??"--")));
            if(reset && (seeded!=2 || cleared!=2 || leaks!=0 || rearm!=6 || passes!=6)) return 2;
        }
        return 0;
    }
}
