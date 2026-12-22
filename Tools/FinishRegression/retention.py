"""Directed #887 checks in the candidate's own isolated timing host."""
from pathlib import Path
from tempfile import TemporaryDirectory
import run

def main():
    here = run.HERE
    source = run.source("LalaLaunch.cs", None)
    finish = "private string _finishTimingToken" in source
    with TemporaryDirectory() as tmp:
        run.HERE = Path(tmp)
        for file in here.glob("*.cs.txt"):
            data = file.read_text(encoding="utf-8-sig")
            if file.name == "Host.cs.txt":
                if not finish:
                    reset = source.split("        private void ManualRecoveryReset(", 1)[1].split(
                        "            ClearFuelInstructionOutputs();", 1)[1].split(
                        "            ResetSmoothedOutputs();", 1)[0]
                    assert reset.count("ResetFinishTimingState();") == 1 and len(reset) < 550
                    data = data.replace("// SOURCE", "void RecoveryTimingReset() {" + reset + "}\n        // SOURCE")
                tick = data.split("        void Tick(", 1)[1].split("\n        }", 1)[0]
                if finish:
                    tick = tick.replace("bool changed = next != _currentSessionToken;",
                        "bool changed = id >= 0 && next != _currentSessionToken;").replace(
                        "_currentSessionToken = next;", "if (changed) _currentSessionToken = next;")
                    tick = tick.replace('if (lastType != "" && lastType != type)',
                        'if (lastType != "" && type != "" && lastType != type)')
                else:
                    tick = tick.replace('long id=1)', 'long id=1,string type="Race")').replace(
                        'lap,id,"Race");', 'lap,id,type);').replace('state=phase;', '''
            if (id >= 0 && _currentSessionToken != id + ":1") {
                _currentSessionToken = id + ":1";
                RecoveryTimingReset();
            }
            state=phase;''')
                data = data.replace("// SOURCE", "void Sample(" + tick + "\n        }\n        // SOURCE")
            if file.name == "Countdown.cs.txt":
                entry = "static void Countdown()\n        {"
                assert entry in data
                cases = (here / "Retention.txt").read_text(encoding="utf-8")
                cases = cases.replace("NEW", "NewRace()" if finish else "new Probe()")
                cases = cases.replace("AUTH", "permitted" if finish else "_driverAuthority.Samples")
                data = data.replace(entry, entry + cases)
            (run.HERE/file.name).write_text(data, encoding="utf-8")
        return run.run(None, [])

if __name__ == "__main__":
    raise SystemExit(main())
