"""Run the #887 recovery path before the timing update, as in DataUpdate."""
from pathlib import Path
from tempfile import TemporaryDirectory

import run


def main():
    text = run.source("LalaLaunch.cs", None)
    recovery = text.split("        private void ManualRecoveryReset(", 1)[1]
    reset = recovery.split("            ClearFuelInstructionOutputs();", 1)[1].split(
        "            ResetSmoothedOutputs();", 1)[0]
    if reset.count("ResetFinishTimingState();") != 1 or len(reset) > 550:
        raise ValueError("Review recovery timing reset extraction")
    with TemporaryDirectory() as path:
        here = run.HERE
        run.HERE = Path(path)
        for file in here.glob("*.cs.txt"):
            data = file.read_text(encoding="utf-8")
            if file.name == "Host.cs.txt":
                data = data.replace("// SOURCE", "void Recover() {" + reset + "}\n        // SOURCE")
            if file.name == "Countdown.cs.txt":
                data = data.replace("            Countdown();", "            Identity();")
            (run.HERE / file.name).write_text(data, encoding="utf-8")
        (run.HERE / "Identity.cs.txt").write_text(
            (here / "Identity.txt").read_text(encoding="utf-8"), encoding="utf-8")
        return run.run(None, [])


if __name__ == "__main__":
    raise SystemExit(main())
