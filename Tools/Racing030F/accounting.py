"""Synthetic race boundaries, physical visits and delayed terminal scores in the actual v2 writer."""
from pathlib import Path
import csv
import os
import subprocess
import tempfile

root = Path(__file__).resolve().parents[2]
vs = Path(os.environ["ProgramFiles(x86)"]) / "Microsoft Visual Studio/Installer/vswhere.exe"
csc = subprocess.check_output([vs, "-latest", "-products", "*", "-find",
                               r"MSBuild\**\Bin\Roslyn\csc.exe"], text=True).splitlines()[0]
prefix = (root / "Tools/Summary010/Fixture.cs.txt").read_text(encoding="utf-8-sig").split("    static class Fixture")[0]
case = r"""
    static class Accounting
    {
        const string K = "0:0";
        static void Require(bool ok) { if (!ok) throw new Exception("accounting boundary"); }
        static void Start(string car, bool replay, double fuel)
        {
            S.Interrupt();
            Require(!S.ObserveFrame(K,car,"track",replay,3,6,0,false,0,0));
            Require(S.ObserveFrame(K,car,"track",replay,4,7,0,true,0,0));
            Require(S.CaptureGreen(K,"track",null,fuel,false,8,null));
        }

        static void Main()
        {
            S.ObserveFrame(K,"late","track",true,4,50,2,true,0,2);
            Require(!S.CaptureGreen(K,"track",null,20,false,8,null));
            S.OnDriverCheckered(K,8,0,0,0,true,900);
            Start("withdrawn",true,10);
            S.Interrupt();
            S.OnDriverCheckered(K,8,0,0,0,true,900);

            foreach (string car in new[]{"live","replay","timeout","changed","rewind","shutdown","missing","open"})
            {
                bool replay = car=="replay";
                Start(car,replay,car=="missing" ? double.NaN : 19);
                bool Visit(bool prior,bool lane,bool box=false,bool left=false) =>
                    S.CompletedBoxVisit(K,prior,lane,box,left);
                Require(!Visit(true,true,true) && !Visit(true,false)); // joined in lane
                Require(!Visit(false,true,true) && !Visit(true,false)); // apparent stall spawn
                Require(!Visit(false,true) && !Visit(true,true,true,true) && !Visit(true,false));
                Require(!Visit(false,true) && !Visit(true,true,false,true) && !Visit(true,false));
                Require(!Visit(false,true) && !Visit(true,true,true));
                S.DiscardPitVisit();
                Require(!Visit(true,false));
                Require(!Visit(false,true) && !Visit(true,true,true) && !Visit(true,true,true));
                Require(Visit(true,true,false,true) && !Visit(true,true,false,true) && !Visit(true,false));
                S.OnFuelAdded(K,0);
                Require(!Visit(false,true) && !Visit(true,true,true) && Visit(true,false));
                S.OnFuelAdded(K,5);
                S.ObserveFrame(K,car,"track",replay,4,500,5,false,1,7);
                S.OnLapCrossed(K,5,TimeSpan.FromSeconds(85),4,3,90,1,2,"",0,car,"track","");
                S.ObserveFrame(K,car,"track",replay,5,501,5,false,1,7);
                S.ObserveFrame(K,car,"track",replay,5,504,5,false,car=="changed" ? 2 : 1,8);
                S.OnDriverCheckered(K,6,0,0,2,replay,585,car=="open",false,null,3,9);
                S.OnDriverCheckered(K,7,1,0,7,replay,700);
                S.OnFuelAdded(K,20);
                Require(!Visit(false,true) && !Visit(true,true,true) && !Visit(true,false));
                S.OnLapCrossed(K,6,TimeSpan.FromSeconds(75),4,3,90,1,3,"",0,car,"track","");
                S.SettleFinish(K,6,586,0,false,9);
                if (car=="shutdown") S.Interrupt();
                else if (car=="timeout") S.SettleFinish(K,6,588,0,false,9);
                else S.SettleFinish(K,6,car=="rewind"?100:587,85,false,car=="changed"?10:9);
                S.SettleFinish(K,6,588,72,false,9);
                S.Interrupt();
            }
        }
    }
}
"""

with tempfile.TemporaryDirectory() as tmp:
    path = Path(tmp)
    (path/"Case.cs").write_text(prefix + case, encoding="utf-8-sig")
    files = ["PlannerLiveSessionMatchHelper", "SessionSummaryRuntime", "SessionSummaryLogger",
             "SessionSummaryModel", "SessionFileManager", "SessionPlannerSnapshot", "SessionTraceLapRow"]
    subprocess.run([csc, "/nologo", "/langversion:7.3", "/platform:x86", "/define:SUMMARY_971",
                    "/nowarn:0649", "Case.cs", *(root/(n+".cs") for n in files)], check=True, cwd=path)
    subprocess.run([path/"Case.exe"], check=True, cwd=path)
    folder = path/"Logs/LalaPluginData/LalaSessionSummaries"
    with (folder/"SessionSummary.csv").open(encoding="utf-8-sig", newline="") as stream:
        header, *rows = csv.reader(stream, strict=True)
    assert len(header) == 30 and len(rows) == 8
    assert [r[4] for r in rows] == "live replay timeout changed rewind shutdown missing open".split()
    assert len(list((folder/"Traces").glob("*.csv"))) == len(rows)
    for r in rows:
        car = r[4]
        assert r[15:19] == ["6", "2", "", "578"] and r[21] == "0"
        assert r[19] == ("" if car == "missing" else "19")
        assert r[20] == ("" if car == "open" else "5")
        assert r[22] == ("" if car in ("missing", "open") else "24")
        assert r[27] == ("" if car == "changed" else "2")
        trace, = (folder/"Traces").glob("SessionTrace_"+car+"_*.csv")
        with trace.open(encoding="utf-8-sig", newline="") as stream:
            _, before, final = csv.reader(stream, strict=True)
        assert before[:2] == ["5", "85"]
        score = "" if car in ("changed", "timeout", "rewind", "shutdown") else "85"
        assert final == ["6", score, "0", "", "", "0", "2", "", ""], final
    print("PASS physical visits, late joins, withdrawal, zero, missing, delayed, expired and retired scores")
