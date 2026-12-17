"""Compare Task 015 production boundaries with the actual parent commits."""
from pathlib import Path
import subprocess

ROOT = Path(__file__).resolve().parents[2]
DRIVER = "632f00f3bf8d26b81fa6e645b2fc6f49f3931f11"
SUMMARY = "820e577e80172c12199ba4baf7cd9a2d11ccb5e0"


def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT).decode("utf-8-sig")


def original(ref, name):
    return git("show", ref+":"+name)


def current(name):
    return (ROOT/name).read_text(encoding="utf-8-sig")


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
    paths = git("diff", "--name-only", DRIVER, "--", "*.cs", "*.csproj", "*.sln", "*.simhubdash")
    assert set(paths.splitlines()) == {"LalaLaunch.cs", "FuelProjectionMath.cs", "SessionSummaryLogger.cs",
                                       "SessionSummaryRuntime.cs"}
    print("Parent projection and host preserved outside shadow additions. Summary schema and scoped paths agree.")


if __name__ == "__main__":
    check()
