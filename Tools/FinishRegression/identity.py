"""Run the #887 recovery path before the timing update, as in DataUpdate."""
from pathlib import Path
from tempfile import TemporaryDirectory

import run


def main():
    with TemporaryDirectory() as path:
        here = run.HERE
        run.HERE = Path(path)
        for file in here.glob("*.cs.txt"):
            data = file.read_text(encoding="utf-8")
            if file.name == "Countdown.cs.txt":
                data = data.replace('Suite("countdown",Countdown);', 'Suite("countdown",Identity);')
            (run.HERE / file.name).write_text(data, encoding="utf-8")
        (run.HERE / "Identity.cs.txt").write_text(
            (here / "Identity.txt").read_text(encoding="utf-8"), encoding="utf-8")
        return run.run(None, ["--clock-only"])


if __name__ == "__main__":
    raise SystemExit(main())
