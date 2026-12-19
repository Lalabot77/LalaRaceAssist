"""Compare Task 015 production boundaries with the actual parent commits."""
from pathlib import Path
import subprocess
import argparse

ROOT = Path(__file__).resolve().parents[2]
DRIVER = "79646ba161f37271d5e270af04f625314eb28be3"
SUMMARY = "e03221f645eca8de0283c80b2d1b7d7178769400"


def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT).decode("utf-8-sig")


def original(ref, name):
    return git("show", ref+":"+name)


def current(name):
    return original(candidate, name)


def remove(body, start, end):
    assert body.count(start) == 1 and body.count(end) == 1
    i = body.index(start)
    return body[:i] + body[body.index(end, i):]


def check():
    if not __debug__:
        raise RuntimeError("run Python without -O")
    # The two calls must be observational. Review their bodies separately.
    host = remove(current("LalaLaunch.cs"), "        // This cache belongs exclusively",
                  "        private void UpdateSummaryFrame(")
    host = remove(host, "            UpdateCrossingShadow(pluginManager,",
                  "            UpdateDashboardStateResolver(pluginManager, data);")
    host = host.replace("                _shadow = default(ShadowHistory);\n", "")
    assert host == original(SUMMARY, "LalaLaunch.cs")
    math = remove(current("FuelProjectionMath.cs"), "        // Private diagnostics only.", "#if DEBUG")
    assert math == original(SUMMARY, "FuelProjectionMath.cs")
    for name in ("SessionSummaryLogger.cs", "SessionSummaryRuntime.cs", "SessionFileManager.cs",
                 "SessionSummaryModel.cs", "SessionTraceLapRow.cs"):
        assert current(name) == original(SUMMARY, name)
    # Exact v2 column names, order and source expressions.
    marker = "        private string BuildSummaryHeaderLine()"
    for name in ("SessionSummaryLogger.cs",):
        def columns(body):
            return body[body.index(marker):body.index("        private string BuildTraceRowLine(")]
        assert columns(current(name)) == columns(original(DRIVER, name))
    paths = git("diff", "--name-only", DRIVER, candidate, "--", "*.cs", "*.csproj", "*.sln", "*.simhubdash")
    assert set(paths.splitlines()) == {"LalaLaunch.cs", "FuelProjectionMath.cs", "SessionSummaryLogger.cs",
                                       "SessionSummaryRuntime.cs"}
    print("Parent projection and host preserved outside shadow additions. Summary schema and scoped paths agree.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--revision", required=True, help="Task 015 shadow revision")
    candidate = git("rev-parse","--verify","--end-of-options",parser.parse_args().revision+"^{commit}").strip()
    check()
