"""Supplemental #967 diagnostic. Run with python3 -B from the review checkout."""
import importlib.util
from pathlib import Path
from tempfile import TemporaryDirectory

folder = Path(__file__).resolve().parents[3]/"Tools/CloudFinish"
spec = importlib.util.spec_from_file_location("finish", folder/"run.py")
finish = importlib.util.module_from_spec(spec)
spec.loader.exec_module(finish)
revision = finish.resolve("45bf8efaa62d35e0f37bd10512e682d3a118f45a")
extra = """
            foreach(int firstState in new[]{4,5})
            foreach(int nextState in new[]{5,6})
            {
                var trial = NewRace();
                trial.Tick(99,1,11);
                trial.Tick(100,0,11);
                trial.Tick(144,0,12,firstState,false);
                trial.Tick(144.1,0,12,5,true);
                trial.Tick(256,0,13,nextState,true);
                Console.WriteLine($"unflagged={firstState} next={nextState} notifications={Calls.Count} driver={trial._driverCheckeredSessionTime}");
            }
"""
with TemporaryDirectory() as d:
    finish.HERE = Path(d)
    for file in folder.glob("*.cs.txt"):
        source = file.read_text(encoding="utf-8")
        if file.name == "Driver.cs.txt":
            anchor = "            var p = NewRace();"
            if source.count(anchor) != 1:
                raise RuntimeError("Review test insertion point")
            source = source.replace(anchor, extra + anchor)
        (finish.HERE/file.name).write_text(source, encoding="utf-8")
    raise SystemExit(finish.run(revision, []))
