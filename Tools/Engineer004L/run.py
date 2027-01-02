"""Exercise the session and its WPF feedback expressions in disposable offline projections."""
from pathlib import Path
import runpy
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
CASES = ("outcomes", "review", "initial", "epoch", "authority", "admission", "reinstall", "successor", "retirement",
         "queued", "post-admission", "ordinary", "confirmed", "refused", "failed", "receipt", "independent", "late-first",
         "superseded", "two-reports", "new-event", "monitor", "reserve", "tablet", "held", "local-report", "retry-retirement")


def project(out):
    runpy.run_path(str(HERE.parent / "Engineer004B/test.py"))["project"](out)
    store = out / "EngineerStore.cs"
    advance = "Advance(Committed, pending);"
    source = store.read_text()
    assert source.count(advance) == 1
    store.write_text(source.replace(advance, 'Probe.Hit("before-proof"); ' + advance))
    # Execute the actual Confirm branch and displayed text with a string sink.
    # This does not exercise WPF events, focus, layout or the dispatcher.
    view = (ROOT / "EngineerView.xaml.cs").read_text()
    first = view.index("                if (!_state.AdjustFuel")
    action = view[first:view.index("\n            }", first)]
    first = view.index("                var ready = _state.EditToken")
    refresh = view[first:view.index("                var record =", first)]
    assert "Feedback.Text" in refresh and "confirmation recorded" not in view.lower()
    code = (HERE / "Cases.cs.txt").read_text()
    code = code.replace("// CONFIRM", action).replace("// REFRESH", refresh.replace("Feedback.Text", "shown"))
    # The store correctly stops on failure. Exercise later success at the
    # notice boundary without bypassing the writer's stop in any store test.
    (out / "SummaryChecks.cs").write_text((HERE / "SummaryChecks.cs.txt").read_text())
    src = out / "RecoveryCases.cs"
    text = src.read_text()
    marker = '    if (operation == "blocked" || operation == "busy")'
    assert text.count(marker) == 1
    src.write_text(text.replace(marker, code + "\n" + marker))
    subprocess.run(["dotnet", "build", "-c", "Release", "-v:q"], cwd=out, check=True)


if __name__ == "__main__":
    if not __debug__:
        raise SystemExit("Run with assertions enabled")
    with tempfile.TemporaryDirectory() as directory:
        dest = Path(directory)
        project(dest)
        for case in CASES:
            for role in ("driver", "observer"):
                subprocess.run(["dotnet", "bin/Release/net8.0/Regression.dll", str(dest / (case+"-"+role)),
                                "storage/feedback/"+case+"/"+role], cwd=dest, check=True, timeout=45)
