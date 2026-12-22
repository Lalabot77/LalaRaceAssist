"""#919: isolated Summary eligibility with real dispatch, methods and writer."""
import importlib.util
from pathlib import Path
from tempfile import TemporaryDirectory

here = Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location("finish", here / "run.py")
finish = importlib.util.module_from_spec(spec)
spec.loader.exec_module(finish)


def replace_once(text, old, new):
    if text.count(old) != 1:
        raise ValueError("Review fixture anchor: " + old)
    return text.replace(old, new)


# Use the production call, including its measured-lap check. The synthetic host
# supplies the nullable input, not the unknown historical GameReader mapping.
launch = finish.source("LalaLaunch.cs", None)
start = launch.index("UpdateSummaryFrame(pluginManager, data,")
dispatch = launch[start:launch.index(");", start) + 2]
conversion = "int completedLaps = Convert.ToInt32(data.NewData?.CompletedLaps ?? 0);"
if conversion not in launch:
    raise ValueError("Review shared lap conversion")
inputs = """
            var pluginManager=manager;
            bool hasUsableSessionToken=id>=0;
            string currentSessionTypeForConfidence=type;
            int snapshotSessionState=phase;
            double sessionTime=now;
            data.CompletedLaps=missing ? (int?)null : lap;
""" + conversion + "\n            " + dispatch

checks = r'''
        bool missing, wet;
        object seconds=1200, distance=2;
        static void ActualOnly()
        {
            var logger=new SessionSummaryLogger(new SessionFileManager());
            var path=logger.BuildSummaryFilename(logger.ResolveSummaryDirectory(""));
            var traces=logger.ResolveTraceDirectory("");
            string[] Files() => Directory.Exists(traces) ? Directory.GetFiles(traces,"*.csv") : new string[0];
            string[] Rows() => File.Exists(path) ? File.ReadAllLines(path).Skip(1).ToArray() : new string[0];
            int next=100;
            void Race(string name, int grid, int green, object timed, object limited,
                      bool start, bool basis, bool prediction)
            {
                var p=NewRace();
                int id=++next;
                string key=id+":1";
                var old=Rows();
                var prior=Files();
                p.car=p.FuelCalculator.Car="car";
                p.track=p.FuelCalculator.Track="track";
                p.FuelCalculator.LastLapsLappedExpected=0;
                p.timed=timed;
                p.lapLimited=limited;
                switch(name)
                {
                    case "bad time": p.seconds="x"; break;
                    case "missing length": p.seconds=null; break;
                    case "infinite": p.seconds=double.PositiveInfinity; break;
                    case "fractional laps": p.distance=2.5; break;
                    case "no planner": p.FuelCalculator=null; break;
                    case "wrong car": p.FuelCalculator.Car="other"; break;
                    case "wrong track": p.FuelCalculator.Track="other"; break;
                    case "wet": p.wet=true; break;
                    case "manual": p.FuelCalculator.IsPlanningModeManual=true; break;
                    case "unsupported laps down": p.FuelCalculator.LastLapsLappedExpected=null; break;
                }
                p.missing=name=="missing grid";
                p.Tick(1,1200,grid,3,false,id);
                p.missing=name=="missing green";
                if(name=="adjacent" || name=="late") p.Tick(9.99,1200,0,4,false,id);
                if(name=="changed") p.track="other";
                p.permitted=name!="lost";
                p.go=true;
                p.data.Fuel=name=="no start fuel" ? double.NaN : name=="zero" ? 0 : 20;
                p.Tick(name=="late"?10.02:10,1200,green,4,false,id);
                p.go=false;
                p.missing=false;
                p.permitted=true;
                p.winner=1;
                p.Tick(100,1110,1,4,false,id);
                Trace(key,1);
                Writer.OnFuelAdded(key,name=="interrupted" ? (double?)null : 4);
                p.data.Fuel=2;
                p.winner=2;
                p.Tick(200,1010,2,5,true,id);
                Trace(key,2);
                p.Tick(300,900,3,6,true,id);
                var all=Rows();
                var fresh=Files().Except(prior).ToArray();
                Check(old.SequenceEqual(all.Take(old.Length)),name+" preserves prior rows");
                Check(all.Length==old.Length+(start?1:0),name+" seal");
                Check(fresh.Length==(start?1:0),name+" trace");
                if(!start || all.Length<=old.Length || fresh.Length!=1) return;
                var r=all.Last().Split(',');
                var lines=File.ReadAllLines(fresh[0]).Skip(1).Select(x=>x.Split(',')).ToArray();
                Check(lines.Length==2 && lines.All(x=>x.Length==9) && lines[0][0]=="1" && lines[1][0]=="2",
                      name+" single final lap and no cooldown");
                Check(r.Length==30 && r[0]=="v2" && r[15]=="2" && r[16]=="1",name+" actual laps and visit input");
                Check(r[27]==(basis?"0":""),name+" classification");
                Check(prediction ? r[7]=="36" && r[11]=="0" :
                      r[3]=="" && r.Skip(6).Take(9).All(x=>x==""),name+" comparison");
                Check(r[19]==(name=="no start fuel"?"":name=="zero"?"0":"20") &&
                      r[20]==(name=="interrupted"?"":"4") && r[21]=="2" &&
                      r[22]==(name=="interrupted" || name=="no start fuel"?"":name=="zero"?"2":"22"),
                      name+" measured fuel and unknowns");
            }

            foreach(int grid in new[]{-1,0})
            foreach(int green in new[]{-1,0})
            foreach(bool time in new[]{true,false})
            foreach(bool laps in new[]{true,false})
                Race($"grid={grid} green={green} time={time} laps={laps}",grid,green,time,laps,
                     grid==0 && green==0,time!=laps,time && !laps);
            foreach(string test in new[]{"missing grid","missing green","late","changed","lost"})
                Race(test,0,0,true,false,false,false,false);
            foreach(string test in new[]{"no planner","wrong car","wrong track","wet","unsupported laps down"})
                Race(test,0,0,true,false,true,true,false);
            Race("manual",0,0,true,false,true,true,true);
            foreach(string test in new[]{"bad time","missing length","infinite"})
                Race(test,0,0,true,false,true,false,false);
            Race("fractional laps",0,0,false,true,true,false,false);
            Race("missing lap flag",0,0,true,null,true,false,false);
            Race("missing time flag",0,0,null,true,true,false,false);
            Race("malformed flag",0,0,true,"unknown",true,false,false);
            foreach(string test in new[]{"adjacent","no start fuel","zero","interrupted"})
                Race(test,0,0,true,true,true,false,false);
            Console.WriteLine($"Actual-only cases={next-100} rows={Rows().Length} traces={Files().Length}");
        }
'''
# Only #996 and descendants own the physical visit counter. Supply the
# independently witnessed phase observations after the last trace sample.
if "internal static bool CompletedBoxVisit(" in finish.source("SessionSummaryRuntime.cs", None):
    anchor = '            Console.WriteLine($"Actual-only cases='
    checks = replace_once(checks, anchor, r'''
            foreach(string test in new[]{"departure","open","disputed"})
            {
                int id=++next;
                string key=id+":1";
                var p=NewRace();
                var before=Files();
                var rows=Rows().Length;
                p.car="car"; p.track="track"; p.timed=true; p.lapLimited=true;
                p.Tick(1,-1,0,3,false,id);
                p.data.Fuel=20; p.go=true; p.Tick(10,-1,0,4,false,id);
                p.go=false; p.Tick(100,1100,1,4,false,id);
                Writer.OnLapCrossed(key,1,TimeSpan.FromSeconds(90),5,3,100,1,0,"out",0,"car","track","");
                Check(!Writer.CompletedBoxVisit(key,false,true,false,false),test+" entry");
                Check(!Writer.CompletedBoxVisit(key,true,true,true,false),test+" in box");
                if(test=="disputed") Writer.DiscardPitVisit();
                bool done=Writer.CompletedBoxVisit(key,true,true,false,test!="open");
                Check(done==(test=="departure"),test+" physical completion");
                Writer.OnDriverCheckered(key,1,5,0,done?1:0,true,101,null,false,test=="open");
                Writer.OnDriverCheckered(key,1,5,0,2,true,102);
                var row=Rows().Last().Split(',');
                Check(Rows().Length==rows+1 && row[15]=="1" && row[16]==(test=="departure"?"1":"0")
                    && row[11]=="" && row[27]=="",test+" single actual-only seal");
                Check(File.ReadAllLines(Files().Except(before).Single()).Length==2,test+" no extra lap");
                if(test=="open") Check(row[20]=="" && row[22]=="","open fuel unavailable");
            }
''' + anchor)


with TemporaryDirectory() as tmp:
    finish.HERE = Path(tmp)
    for file in here.glob("*.cs.txt"):
        src = file.read_text(encoding="utf-8")
        if file.name == "Host.cs.txt":
            src = replace_once(src, "public double Fuel = 2;", "public int? CompletedLaps;\n        public double Fuel = 2;")
            src = replace_once(src, 'source="PlayerTireCompound"; return false;', 'source="PlayerTireCompound"; return wet;')
            src = replace_once(src, '._SessionTime": return 1200;', '._SessionTime": return seconds;')
            src = replace_once(src, '._SessionLaps": return 12;', '._SessionLaps": return distance;')
            src = replace_once(src, "if (car!=null) UpdateSummaryFrame(manager,data,id>=0 && IsRaceSession(type),phase,now,lap);",
                               "if (car!=null) {" + inputs + " }")
        if file.name == "Driver.cs.txt":
            target = "        static void Driver()\n        {"
            src = "using System.IO;\nusing Writer = LaunchPlugin.SessionSummaryRuntime;\n" + replace_once(
                src, target, checks + "\n" + target + "\n            ActualOnly();")
        (finish.HERE/file.name).write_text(src, encoding="utf-8")
    raise SystemExit(finish.run(None, []))
