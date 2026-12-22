"""T2-C. Run in a trusted Strategy checkout. Extract the production player snapshot.
Simulate rank, best lap and flag delivery, not the finish decision or fuel reading.
"""
from pathlib import Path
import importlib.util
import argparse
from tempfile import TemporaryDirectory

folder = Path.cwd() / "Tools/CloudFinish"
spec = importlib.util.spec_from_file_location("finish", folder/"run.py")
finish = importlib.util.module_from_spec(spec)
spec.loader.exec_module(finish)
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--gap", action="store_true", help="include indexed winner and driver crossing controls")
parser.add_argument("--revision", help="trusted local commit, default working tree")
args = parser.parse_args()
revision = finish.resolve(args.revision) if args.revision else None
launch = finish.source("LalaLaunch.cs", revision)


def section(start, end):
    assert launch.count(start) == 1
    i = launch.index(start)
    return launch[i:launch.index(end, i)]


panel = section("        private void SetRaceFinishGap(" if "private void SetRaceFinishGap(" in launch else
                "        private void TryCaptureRaceFinishPlayerSnapshot(",
                "        private bool IsRaceFinishPlayerLiveWindow(")
fields = section("        private int _raceFinishClassCaptureSessionState;",
                 "        private int _playerCarIdxLastTick")
fuel = section("        private double ResolveRaceFinishLiveFuelLeft(",
               "        private double ResolveBestLapLiveSeconds(")
# Exercise the production call sites as well as both snapshot methods. The
# portable timing fixture supplies the role and token. Field sizes are stubs.
panel += section("        private void TryCaptureRaceFinishClassSnapshot(",
                 "        private void TryRefreshRaceFinishPlayerClassFieldSizeWhilePending(")
sites = [line.strip() for line in launch.splitlines()
         if "bool raceFinishEligible =" in line or
         "TryCaptureRaceFinishClassSnapshot(sessionState," in line or
         "TryCaptureRaceFinishPlayerSnapshot(pluginManager, sessionState," in line]
assert len(sites) in (2, 3)
fixture = """
        PluginManager PluginManager = new PluginManager();
        bool ClassLeaderValid => false;
        int ClassLeaderCarIdx => -1;
        string ClassLeaderName => "";
        string ClassLeaderAbbrevName => "";
        string ClassLeaderCarNumber => "";
        int ResolveLiveOverallFieldSize(PluginManager manager) => 10;
        int ResolveCanonicalPlayerClassRaceDenominator(PluginManager manager) => 10;
        void FinishFrame(string type, double sessionTimeSec, int sessionState)
        {
            Tick(sessionTimeSec,0,12,sessionState,true,1,type);
            string currentSessionTypeForConfidence=type;
            int playerCarIdx=0;
            var pluginManager=PluginManager;
            SITES
        }
        static void NonRacePanel()
        {
            foreach(string type in new[]{"Practice","Lone Qualify","Unknown",""})
            {
                var x=NewRace();
                for(int i=0;i<5;i++)
                {
                    x.FinishFrame(type,150+i,6);
                    Check(!x._raceFinishClassSnapshotActive && !x._raceFinishPlayerSnapshotActive &&
                        Calls.Count==0,"no non-race cooldown snapshot "+type);
                }
            }
            var p=NewRace();
            p.FinishFrame("Race",170,6);
            Check(p._raceFinishPlayerSnapshotActive && p._raceFinishClassSnapshotActive,"race fallback");
            p.FinishFrame("",171,6);
            Check(p._raceFinishPlayerSnapshotActive,"transient blank preserves snapshot");
            for(int i=0;i<3;i++)
            {
                p.FinishFrame("Practice",172+i,6);
                Check(p._raceFinishClassSnapshotActive==(i<2) &&
                    p._raceFinishPlayerSnapshotActive==(i<2),"three confirmed non-race frames");
            }
        }
        int rank = 4;
        int ResolveRaceFinishLiveOverallPosition(PluginManager manager) => 9;
        int ResolveRaceFinishLiveClassPosition(PluginManager manager, int idx) => rank;
        TimeSpan _lastSeenBestLap = TimeSpan.FromSeconds(108);
        double[] _carSaBestLapTimeSecByIdx = new double[0];
        bool IsValidCarSaLapTimeSec(double t) => t > 0;
        string FormatLapTime(double t) => "1:48";
        double ClassBestBestLapTimeSec = 101;
        string ClassBestBestLapTime = "1:41";
        void PanelTick(double now,int lap,int state,bool flag,double fuel)
        {
            data.Fuel=fuel;
            Tick(now,0,lap,state,flag);
            var manager=new PluginManager{Read=name=>fuel};
            TryCaptureRaceFinishPlayerSnapshot(manager,state,0FLAG_ARGS);
        }
        static void Panel()
        {
            NonRacePanel();
            var noLine=NewRace();
            noLine.PanelTick(260,30,6,true,3);
            Check(noLine._raceFinishPlayerSnapshotActive && noLine._raceFinishPlayerFuelLeft==0 && Calls.Count==0,"cooldown rank fallback without garage fuel");
            foreach(bool delayRank in new[]{false,true})
            foreach(double fuel in new[]{5.930,0,double.NaN})
            {
                double expected=double.IsNaN(fuel)?0:fuel;
                var x=NewRace();
                x.Tick(99,1,29);
                x.Tick(100,0,29);
                x._raceFinishClassSnapshotActive=true;
                x._raceFinishClassFinishSessionTimeSec=190;
                x.PanelTick(190,29,5,false,7);
                x.PanelTick(210.2,29,5,true,6.21);
                Check(!x._raceFinishPlayerSnapshotActive && Calls.Count==0,"early flag with no player crossing");
                if(delayRank) x.rank=0;
                x.PanelTick(216.8,30,5,true,fuel);
                Check(x._raceFinishPlayerSnapshotActive!=delayRank && Calls.Count==1,"verified player crossing and rank gate");
                if(delayRank) Check(x.ResolveRaceFinishLiveFuelLeft(new PluginManager{Read=n=>4.0})==expected,"pending rank holds line fuel");
                x.rank=4;
                x.PanelTick(217,30,5,true,4);
                x.PanelTick(340,31,6,true,0);
                Check(x._raceFinishPlayerSnapshotActive && x._raceFinishPlayerFuelLeft==expected,"line fuel retained through delayed rank and garage");
                Check(Math.Abs(x._raceFinishPlayerFinishGapSec-26.8)<1e-8,"class-to-player gap");
                Check(x._raceFinishPlayerOverallPosition==9 && x._raceFinishPlayerClassPosition==4,"position owners");
                Check(Calls.Count==1,"no cooldown notification");
                x.Tick(1,1200,0,2);
                Check(!x._raceFinishPlayerSnapshotActive && double.IsNaN(x._driverCheckeredSessionTime),"new grid");
            }
        }
""".replace("SITES", "\n            ".join(sites)).replace("FLAG_ARGS", ",flag,flag,now" if "bool playerFinishedByFlags" in panel else "")
if "private struct FinishLineSample" in launch:
    fixture = fixture.replace("x._raceFinishClassFinishSessionTimeSec=190;",
                              "x._gapPlayer=0; x._raceFinishWinnerSlot=1; x._gapWinner=new FinishLineSample{Slot=1,Time=190};")
gap = args.gap
if gap:
    # Exercise the complete production panel dispatch, including the live timer.
    calls = section("                bool raceFinishEligible =", "                if (_h2hEngine != null)")
    fixture += (folder/"Gap019F.txt").read_text(encoding="utf-8").replace("GAP_SITES", calls)
    fixture = (fixture.replace("ClassLeaderValid => false", "ClassLeaderValid => gapMode && classIdx>=0")
               .replace("ClassLeaderCarIdx => -1", "ClassLeaderCarIdx => classIdx")
               .replace('ClassLeaderName => "";', 'ClassLeaderName => "Winner";')
               .replace("=> 9;", "=> gapMode ? gapRank : 9;")
               .replace("            NonRacePanel();", "            GapCases();\n            NonRacePanel();"))
    fixture += """
        void TryRefreshRaceFinishPlayerClassFieldSizeWhilePending() {}
    """
    gap_inputs = """
            if (gapMode)
            {
                if(name==t+"CarIdxLapCompleted") return gapMissing ? null : gapLaps;
                if(name==t+"CarIdxLap") return gapLaps.Select(lap=>lap<0?-1:lap+1).ToArray();
                if(name==t+"CarIdxLapDistPct") return gapProgress;
                if(name==t+"CarIdxPosition") return gapPositions;
                if(name==t+"CarIdxClassPosition") return new[]{classIdx==0 ? 1 : 2,1,1};
                if(name==t+"CarIdxTrackSurface") return new[]{0,0,0};
                if(name==t+"CarIdxSessionFlags") return new[]{0,individualFlag,0};
            }
    """
with TemporaryDirectory() as d:
    finish.HERE = Path(d)
    for file in folder.glob("*.cs.txt"):
        source = file.read_text(encoding="utf-8")
        if file.name == "Host.cs.txt":
            if gap:
                start = source.index("        void ResetRaceFinishSnapshot(")
                source = source[:start] + section("        private void ResetRaceFinishSnapshot(",
                                                 "        private void TryCaptureRaceFinishClassSnapshot(") + source[source.index("        // SOURCE"):]
                source = source.replace("            switch(name)", gap_inputs + "            switch(name)")
            assert source.count("// SOURCE") == 1
            source = source.replace("// SOURCE", fields + panel + fuel + fixture + "\n// SOURCE")
            source = source.replace('case Remain: return remaining;',
                                    'case t+"FuelLevel": return data.Fuel;\n                case Remain: return remaining;')
        if file.name == "Driver.cs.txt":
            anchor = "            var p = NewRace();"
            assert source.count(anchor) == 1
            source = source.replace(anchor, "            Panel();\n" + anchor)
        (finish.HERE/file.name).write_text(source, encoding="utf-8")
    raise SystemExit(finish.run(revision, []))
