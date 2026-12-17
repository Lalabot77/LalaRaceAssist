"""Compile unchanged finish methods from the checkout or a specified Git revision."""
import argparse
import os
from pathlib import Path
import subprocess
from tempfile import TemporaryDirectory

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
BASE = "82e5581e8e8d0bc0b721d8676001c3b5abed3e03"


def source(filename, revision):
    if revision:
        return subprocess.check_output(["git", "show", revision+":"+filename],
                                       cwd=ROOT).decode("utf-8-sig")
    return (ROOT/filename).read_text(encoding="utf-8-sig")


def excerpt(text):
    def block(start, end):
        a, b = "        private " + start, "        private " + end
        if text.count(a) != 1 or text.count(b) != 1:
            raise ValueError("Review changed source anchors: " + start + ", " + end)
        i = text.index(a)
        return text[i:text.index(b, i)]
    recovery = text.split(
        "        private void ManualRecoveryReset(", 1)[1]
    reset_call = recovery.split("            ClearFuelInstructionOutputs();",1)[1].split(
        "            ResetSmoothedOutputs();",1)[0]
    if reset_call.count("ResetFinishTimingState();") != 1 or len(reset_call)>550:
        raise ValueError("Review recovery timing reset extraction")
    return "".join([
        "        void RecoveryTimingReset() {" + reset_call + "        }\n",
        block("bool _timerZeroSeen;", "bool _leaderHasFinished;"),
        block("bool _overallLeaderHasFinished;", "int _raceEndPhase;"),
        block("int _nonRaceFinishTickStreak;", "int _raceFinishClassCaptureSessionState;"),
        block("double _lastClassLeaderLapPct", "string _classBestResolveLastLogReason"),
        block("int _lastCompletedLapForFinish", "double _afterZeroPlannerSeconds;"),
        block("void ResetFinishTimingState(", "void ResetRaceFinishSnapshot("),
        block("static bool IsCarInWorld(", "int ReadSessionStateInt("),
        block("static string FormatSecondsOrNA(", "string ResolvePitExitPitLossSource("),
        block("static bool IsFinitePositive(", "bool ResolvePitFuelControlSuppression("),
        block("static bool IsFiniteNonNegative(", "static ResolvedContingency BuildContingencyFromValue("),
        block("bool ShouldSuppressMonitorRaceEndingFuelGuidance(", "void LogMonitorRaceEndingFuelGuidanceSuppressed("),
        text[text.index("        private bool _afterZeroResultLogged;"):].splitlines()[0] + "\n",
        block("double ComputeObservedExtraSeconds(", "static string CompactPercent("),
    ])


def run(revision, args):
    with TemporaryDirectory(prefix="finish-") as work:
        path = Path(work)
        env = dict(os.environ, DOTNET_CLI_HOME=work, DOTNET_NOLOGO="1",
                   DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_SKIP_FIRST_TIME_EXPERIENCE="1")
        for stem in ("FuelProjectionMath", "StintFuelMath", "PitServiceTimeModel",
                     "SessionSummaryRuntime", "SessionSummaryLogger", "SessionSummaryModel",
                     "SessionFileManager", "SessionTraceLapRow", "SessionPlannerSnapshot"):
            (path/(stem+".cs")).write_text(source(stem+".cs",revision),encoding="utf-8")
        code = excerpt(source("LalaLaunch.cs",revision))
        for fixture in HERE.glob("*.cs.txt"):
            script = fixture.read_text(encoding="utf-8").replace("// SOURCE",code)
            (path/fixture.stem).write_text(script,encoding="utf-8")
        (path/"NuGet.Config").write_text(
            "<configuration><packageSources><clear /></packageSources></configuration>")
        (path/"Finish.csproj").write_text("""
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <LangVersion>7.3</LangVersion>
    <UseSharedCompilation>false</UseSharedCompilation>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="Newtonsoft.Json" HintPath="$(MSBuildBinPath)/Newtonsoft.Json.dll" />
  </ItemGroup>
</Project>""")
        subprocess.run(["dotnet","build","-c","Release","--disable-build-servers"],
                       cwd=work,env=env,check=True)
        binary = path/"bin/Release/net8.0"
        status = subprocess.run(["dotnet",binary/"Finish.dll",*args],cwd=work,env=env).returncode
        if not status and "--summary" in args:
            from summary_check import inspect
            return inspect(binary, "--strict" in args)
        return status


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--revision", help="trusted Git revision, default working tree")
    opts, args = parser.parse_known_args()
    raise SystemExit(run(opts.revision, args))
