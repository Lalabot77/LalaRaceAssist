"""Run from a trusted checkout. Real CSV writer, isolated temporary files only."""
import importlib.util
from pathlib import Path
from tempfile import TemporaryDirectory

here = Path.cwd() / "Tools/CloudFinish"
spec = importlib.util.spec_from_file_location("finish", here/"run.py")
finish = importlib.util.module_from_spec(spec)
spec.loader.exec_module(finish)
checks = r'''
        static void Storage()
        {
            var logger=new SessionSummaryLogger(new SessionFileManager());
            var path=logger.BuildSummaryFilename(logger.ResolveSummaryDirectory(""));
            var traceDir=logger.ResolveTraceDirectory("");
            var model=new SessionSummaryModel {GreenSeen=true,CheckeredSeen=true,ActualLapsCompleted=1};
            logger.AppendSummaryRow(model,"");
            var first=File.ReadAllText(path);
            var header=File.ReadAllLines(path)[0];
            var root=Path.GetDirectoryName(path);
            int seq=0;
            foreach(string invalid in new[]{"","wrong,header\n",header,header+"\npartial",header+"X\n"})
            {
                var dir=Path.Combine(root,"invalid"+seq++);
                Directory.CreateDirectory(dir);
                var file=logger.BuildSummaryFilename(dir);
                File.WriteAllText(file,invalid);
                var before=File.ReadAllBytes(file);
                logger.AppendSummaryRow(model,dir);
                Check(before.SequenceEqual(File.ReadAllBytes(file)),"incompatible Summary preserved "+seq);
            }
            foreach(string end in new[]{"\n","\r\n"})
            {
                var dir=Path.Combine(root,"valid"+seq++);
                Directory.CreateDirectory(dir);
                var file=logger.BuildSummaryFilename(dir);
                File.WriteAllText(file,header+end,new System.Text.UTF8Encoding(true));
                var before=File.ReadAllBytes(file);
                logger.AppendSummaryRow(model,dir);
                Check(File.ReadAllBytes(file).Take(before.Length).SequenceEqual(before) &&
                      File.ReadAllLines(file).Length==2,"UTF-8 BOM prefix and line end "+seq);
            }
            var p=NewRace();
            p.Entry("lockedsummary");
            p.Tick(70,40,1);
            Trace("1:1",1);
            using(File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read))
            {
                p.Tick(110,0,2,5,true);
            }
            p.Tick(111,0,2,5,true);
            Writer.OnDriverCheckered("1:1",2,1,0,null,true,110);
            Check(File.ReadAllText(path)==first && Calls.Count==1,"locked Summary no retry");
            Check(Messages.Count(m=>m.Contains("summary not saved"))==1,"one Summary warning");
            p.Entry("recoverysummary");
            p.Tick(110,0,1,5,true);
            Check(File.ReadAllLines(path).Length==3 && File.ReadAllText(path).StartsWith(first),"next eligible race");
            foreach(string why in new[]{"lock","wrong","missing","truncate","empty"})
            {
                p=NewRace();
                p.Entry("trace"+why);
                p.Tick(60,50,1);
                Trace("1:1",1);
                var trace=Directory.GetFiles(traceDir,"*cartrace"+why+"_*.csv").Single();
                var lines=File.ReadAllLines(trace);
                Check(lines.Length==2 && lines[0].Split(',').Length==9,"initial trace row "+why);
                if(why=="wrong") File.WriteAllText(trace,"Bad"+File.ReadAllText(trace).Substring(3));
                if(why=="missing") File.Move(trace,trace+".away");
                if(why=="truncate") File.WriteAllText(trace,lines[0]+Environment.NewLine);
                if(why=="empty") File.WriteAllBytes(trace,new byte[0]);
                var before=File.Exists(trace)?File.ReadAllBytes(trace):null;
                using(why=="lock"?File.Open(trace,FileMode.Open,FileAccess.Read,FileShare.Read):null)
                    Trace("1:1",2);
                Trace("1:1",2);
                Trace("1:1",3);
                p.Tick(90,20,3);
                Writer.OnFuelAdded("1:1",4);
                Writer.OnValidPaceLap("1:1",103);
                Writer.OnValidFuelLap("1:1",2.1);
                p.Tick(110,0,4,5,true);
                p.Tick(111,0,4,5,true);
                Check(before==null?!File.Exists(trace):before.SequenceEqual(File.ReadAllBytes(trace)),"trace preserved "+why);
                Check(Messages.Count(s=>s.Contains("trace incomplete"))==1,"one incomplete warning "+why);
                var cells=File.ReadAllLines(path).Last().Split(',');
                Check(cells.Length==30 && cells[15]=="4" && cells[16]=="1" &&
                      cells[20]=="4" && cells[28]=="1" && cells[29]=="1","independent lap and fuel accounting "+why);
                Check(Calls.Count==1 && p._driverCheckeredSessionTime==110,"finish still runs "+why);
                p.Entry("fresh"+why);
                p.Tick(110,0,1,5,true);
                var fresh=Directory.GetFiles(traceDir,"*carfresh"+why+"_*.csv").Single();
                Check(File.ReadAllLines(fresh).Length==2,"fresh trace recovery "+why);
            }
            p=NewRace();
            p.Entry("final");
            p.Tick(60,50,1);
            Trace("1:1",1);
            var last=Directory.GetFiles(traceDir,"*carfinal_*.csv").Single();
            var old=File.ReadAllBytes(last);
            using(File.Open(last,FileMode.Open,FileAccess.Read,FileShare.Read))
                p.Tick(110,0,2,5,true);
            p.Tick(111,0,2,5,true);
            Trace("1:1",2);
            Check(old.SequenceEqual(File.ReadAllBytes(last)) && Messages.Count(m=>m.Contains("trace incomplete lap=2"))==1,
                  "no retry of missing final trace row");
            Check(File.ReadAllLines(path).Last().Split(',')[15]=="2" && Calls.Count==1,"finish despite failed final trace");

            string stored=traceDir+".away";
            Directory.Move(traceDir,stored);
            File.WriteAllText(traceDir,"blocked");
            p=NewRace();
            p.Entry("reservation");
            Trace("1:1",1);
            Writer.OnLapCrossed("1:1",2,TimeSpan.FromSeconds(100),5,3,100,1,2,"out",44,"car","track","preset");
            p.Tick(90,20,2);
            p.Tick(110,0,3,5,true);
            Check(Messages.Count(m=>m.Contains("trace incomplete"))==1 && File.ReadAllText(traceDir)=="blocked",
                  "reserve failure contained and logged once");
            Check(File.ReadAllLines(path).Last().Split(',')[15]=="3","reservation failure still counts finish");
            Check(File.ReadAllLines(path).Last().Split(',')[16]=="2","later stop evidence after trace loss");
            File.Move(traceDir,traceDir+".blocker");
            Directory.Move(stored,traceDir);
            p.Entry("afterreservation");
            p.Tick(110,0,1,5,true);
            Check(Directory.GetFiles(traceDir,"*carafterreservation_*.csv").Length==1,"next race after reservation failure");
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
                target, checks + "\n" + target + "\n            Storage();")
        (finish.HERE/file.name).write_text(src, encoding="utf-8")
    raise SystemExit(finish.run(None, []))
