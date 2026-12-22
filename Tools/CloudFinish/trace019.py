"""Exercise production Summary frame, final dispatch and CSV writer in an isolated host."""
import importlib.util
from pathlib import Path
from tempfile import TemporaryDirectory

here = Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location("finish", here/"run.py")
finish = importlib.util.module_from_spec(spec)
spec.loader.exec_module(finish)
checks = r'''
        double progress;
        static void TraceIntervals()
        {
            var p=NewRace();
            var logger=new SessionSummaryLogger(new SessionFileManager());
            var path=logger.BuildSummaryFilename(logger.ResolveSummaryDirectory(""));
            var traces=logger.ResolveTraceDirectory("");
            p.car="same"; p.track="track"; p.FuelCalculator=null;
            p.go=false;
            p.Tick(1,1200,0,2,false);
            p.go=true;
            p.Tick(64.9,1200,0,4,false);
            p.go=false;
            // Recorded McLaren line samples. The official second lap appears later.
            p.progress=.9999; p.Tick(185.733333,780,0);
            p.progress=.00022882; p.Tick(185.75,779.1,1);
            Trace("1:1",1);
            p.progress=.99997; p.Tick(294.683333,671,1);
            p.progress=.00023816; p.Tick(294.7,670.15,2);
            p.Tick(294.7,670.15,2);
            Writer.OnLapCrossed("1:1",2,TimeSpan.FromSeconds(120.8551),9,3,100,1,1,"out",44,"same","track","preset");
            Trace("1:1",2);
            // Unsupported edges, recovery and an equal-duration pair ending at finish.
            p.progress=double.NaN; p.Tick(394.68,571,2);
            p.progress=.001; p.Tick(394.7,570,3); Trace("1:1",3);
            for(int lap=4;lap<=6;lap++)
            {
                double t=394.7+(lap-3)*101;
                // Imola progress can overshoot one immediately before the lap increment.
                p.progress=lap==5?1.00033593:.999; p.Tick(t-.02,lap==6?.01:800-t,lap-1);
                p.progress=.001; p.Tick(t,lap==6?0:800-t,lap,lap==6?5:4,lap==6);
                Trace("1:1",lap);
            }
            p.Tick(800,0,7,6,true);
            Trace("1:1",7);
            var rows=File.ReadAllLines(Directory.GetFiles(traces,"*.csv").Single()).Skip(1)
                .Select(line=>line.Split(',')).ToArray();
            Console.WriteLine("Trace seconds: "+string.Join("|",rows.Select(row=>row[1])));
            Check(rows.Length==6 && rows.All(row=>row.Length==9) &&
                rows.Select(row=>row[0]).SequenceEqual(new[]{"1","2","3","4","5","6"}),"one row per racing lap");
            Check(rows[0][1]=="","no preceding line");
            Check(rows[1][1]=="108.95","lap 2 interval, stale 120.8551 rejected");
            Check(rows[2][1]=="" && rows[3][1]=="","no bridge across unsupported line");
            Check(rows[4][1]=="101" && rows[5][1]=="101","equal intervals including final");
            Check(File.ReadAllLines(path).Length==2 && File.ReadAllLines(path).Last().Split(',')[15]=="6","one seal");
        }
'''
with TemporaryDirectory() as tmp:
    finish.HERE = Path(tmp)
    for file in here.glob("*.cs.txt"):
        src = file.read_text(encoding="utf-8")
        if file.name == "Host.cs.txt":
            anchor = 'case t+"SessionState":'
            assert src.count(anchor) == 1
            src = src.replace(anchor, 'case t+"LapDistPct": return progress;\n                ' + anchor)
        if file.name == "Driver.cs.txt":
            target = "        static void Driver()\n        {"
            assert src.count(target) == 1
            src = "using System.IO;\nusing Writer = LaunchPlugin.SessionSummaryRuntime;\n" + src.replace(
                target, checks + "\n" + target + "\n            TraceIntervals();")
        (finish.HERE/file.name).write_text(src, encoding="utf-8")
    raise SystemExit(finish.run(None, []))
