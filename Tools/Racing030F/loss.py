"""Desktop, C# 7.3. Production PitCycleLite and travel validator with inert timer inputs."""
from pathlib import Path
import os
import subprocess
import tempfile

root = Path(__file__).resolve().parents[2]
vs = Path(os.environ["ProgramFiles(x86)"]) / "Microsoft Visual Studio/Installer/vswhere.exe"
csc = subprocess.check_output([vs, "-latest", "-products", "*", "-find",
                               r"MSBuild\**\Bin\Roslyn\csc.exe"], text=True).splitlines()[0]
engine = (root / "PitEngine.cs").read_text(encoding="utf-8-sig")
start = engine.index("internal static bool ValidTravel")
check = engine[start:engine.index("public void Reset()", start)]
case = """
using System;
namespace SimHub { static class Logging { public static class Current {
    public static void Debug(string s) {} public static void Info(string s) {}
}}}
namespace LaunchPlugin {
    public class PitEngine {
        public TimeSpan TimeOnPitRoad = TimeSpan.FromSeconds(38);
        public double PitStopElapsedSec = 12;
        // VALIDATION
    }
    class Cases {
        static void Main() {
            var timer = new PitEngine();
            var cycle = new PitCycleLite(timer);
            void Frame(int n, bool lane, double score = 0) =>
                cycle.Update(lane, n, score, 80, false, 90);
            void Take(bool expected) {
                if (cycle.ConsumeCandidate(out var loss, out var source) != expected ||
                    (expected && (source != "dtl" || loss != 28))) throw new Exception("loss");
            }
            void Trip(int n) {
                Frame(n,false); Frame(n,true); Frame(n+1,true); Frame(n+1,true,100);
                Frame(n+1,false); Frame(n+2,false); Take(false); Frame(n+2,false,100);
            }
            Trip(1); Take(true); Take(false);
            for(int i=4;i<12;i++){ Frame(i,false,99); Take(false); }
            if (cycle.LastLapType != PitCycleLite.LapKind.Normal) throw new Exception("stale out-lap");
            Trip(12); cycle.ResetCycle(); Take(false);
            Frame(14,true); cycle.ResetCycle(); Frame(15,false,100); Take(false);
            Trip(15); Frame(17,true); Take(false);
            cycle.ResetCycle(); timer.PitStopElapsedSec = 52; Trip(21); Take(false);
            timer.PitStopElapsedSec = 12; Trip(23); Take(true);
            Frame(25,true); Frame(26,true); Frame(26,false); Frame(27,false,100); Take(false);
            if (!PitEngine.ValidTravel(601, 550) || PitEngine.ValidTravel(301,0) ||
                PitEngine.ValidTravel(double.NaN, 0)) throw new Exception("travel");
            Console.WriteLine("PASS visit-scoped timing, delays, equal laps, invalid pairs and retirement");
        }
    }
}
"""
with tempfile.TemporaryDirectory() as d:
    path = Path(d)
    (path/"Case.cs").write_text(case.replace("// VALIDATION", check))
    subprocess.run([csc, "/nologo", "/langversion:7.3", "/platform:x86", "Case.cs",
                    root/"PitCycleLite.cs"], check=True, cwd=d)
    subprocess.run([path/"Case.exe"], check=True, cwd=d)
