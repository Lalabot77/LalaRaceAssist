"""Ten complete Summary epochs using production finish and green methods. Synthetic lap callbacks."""
import importlib.util
from pathlib import Path
from tempfile import TemporaryDirectory

here = Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location("finish", here/"run.py")
finish = importlib.util.module_from_spec(spec)
spec.loader.exec_module(finish)
checks = r'''
        static void RepeatedRaces()
        {
            var p=NewRace();
            var logger=new SessionSummaryLogger(new SessionFileManager());
            var path=logger.BuildSummaryFilename(logger.ResolveSummaryDirectory(""));
            var traces=logger.ResolveTraceDirectory("");
            p.car="same"; p.track="track";
            p.FuelCalculator=null;
            for (int i=0;i<10;i++)
            {
                int id=i<5?1:i+1;
                string key=id+":1";
                p.go=false;
                p.Tick(1,1200,0,2,false,id);
                p.go=true;
                p.data.Fuel=28+i;
                p.Tick(10,1200,0,4,false,id);
                p.go=false;
                p.Tick(10,1200,0,4,false,id); // frozen clock
                p.Tick(110,1100,1,4,false,id);
                Trace(key,1);
                Trace(key,1);
                Writer.OnFuelAdded(key,i);
                p.Tick(1209,1,1,4,false,id);
                p.Tick(1210,0,1,4,false,id);
                p.data.Fuel=2;
                p.Tick(1212,0,2,5,true,id);
                Trace(key,2);
                p.Tick(1320,0,3,6,true,id);
                Check(Calls.Count==i+1,"finish dispatch "+i);
                var rows=File.ReadAllLines(path);
                var r=rows.Last().Split(',');
                Check(rows.Length==i+2 && r.Length==30 && r[15]=="2" && r[19]==(28+i).ToString()
                    && r[20]==i.ToString() && r[21]=="2" && r[22]==(26+2*i).ToString(),"sealed row "+i);
                var files=Directory.GetFiles(traces,"*.csv");
                Check(files.Length==i+1 && files.All(f=>File.ReadAllLines(f).Skip(1)
                    .Select(line=>line.Split(',')).All(c=>c.Length==9) &&
                    File.ReadAllLines(f).Skip(1).Select(line=>line.Split(',')[0]).SequenceEqual(new[]{"1","2"})),
                    "trace isolation "+i);
            }
            // Rewind directly to running. A later line cannot invent a start.
            p.go=true;
            p.Tick(10,1200,0,4,false,10);
            p.Tick(111,0,1,5,true,10);
            // Loss of authority or telemetry during an eligible race abandons it.
            for (int i=11;i<=12;i++)
            {
                p.Tick(1,1200,0,2,false,i);
                p.Tick(10,1200,0,4,false,i);
                p.permitted=i!=11;
                p.Tick(20,1190,0,i==12?0:4,false,i);
                p.permitted=true;
                p.Tick(25,1185,0,4,false,i);
                p.Tick(110,0,1,5,true,i);
            }
            Check(File.ReadAllLines(path).Length==11,"no partial or rewind row");
            Check(Directory.GetFiles(traces,"*.csv").Length==10,"no orphan trace");
            Console.WriteLine("Repeated races: "+(File.ReadAllLines(path).Length-1)+" rows");
        }
'''
with TemporaryDirectory() as tmp:
    finish.HERE = Path(tmp)
    for file in here.glob("*.cs.txt"):
        src = file.read_text(encoding="utf-8")
        if file.name == "Driver.cs.txt":
            target = "        static void Driver()\n        {"
            assert src.count(target) == 1
            src = "using System.IO;\nusing Writer = LaunchPlugin.SessionSummaryRuntime;\n" + src.replace(
                target, checks + "\n" + target + "\n            RepeatedRaces();")
        (finish.HERE/file.name).write_text(src, encoding="utf-8")
    raise SystemExit(finish.run(None, []))
