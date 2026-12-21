"""Compile unchanged finish methods from the checkout or a specified Git revision."""
import argparse
import os
from pathlib import Path
import subprocess
from tempfile import TemporaryDirectory

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]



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
        block("static bool IsCarInWorld(", "bool IsRefuelSelected("),
        block("static string NormalizeSessionTypeName(", "static bool IsOpponentsEligibleSession("),
        block("static double SafeReadDouble(", "static int SafeReadInt("),
        block("static bool SafeReadBool(", "static int ResolveShiftAssistRedlineRpm("),
        block("static bool TryCoerceBool(", "bool TryResolveSetupFuelLevelLitres("),
        block("static bool ReadFlagBool(", "void UpdatePitExitDisplayValues("),
        block("static string FormatSecondsOrNA(", "string ResolvePitExitPitLossSource("),
        block("static bool IsFinitePositive(", "bool ResolvePitFuelControlSuppression("),
        block("static bool IsFiniteNonNegative(", "static ResolvedContingency BuildContingencyFromValue("),
        block("bool ShouldSuppressMonitorRaceEndingFuelGuidance(", "void LogMonitorRaceEndingFuelGuidanceSuppressed("),
        text[text.index("        private bool _afterZeroResultLogged;"):].splitlines()[0] + "\n",
        block("double ComputeObservedExtraSeconds(", "static string CompactPercent("),
    ])


def resolve(ref):
    return subprocess.check_output(["git","rev-parse","--verify","--end-of-options",ref+"^{commit}"],
                                   cwd=ROOT,text=True).strip()


def run(revision, args, parent=None):
    with TemporaryDirectory(prefix="finish-") as work:
        path = Path(work)
        env = dict(os.environ, TMPDIR=work, TEMP=work, TMP=work, DOTNET_CLI_HOME=work, DOTNET_NOLOGO="1",
                   DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_SKIP_FIRST_TIME_EXPERIENCE="1")
        def copy(*names):
            for stem in names:
                (path/(stem+".cs")).write_text(source(stem+".cs", revision), encoding="utf-8")

        copy("DriverAuthority", "EngineerContext")
        if "--allowance" in args:
            copy("FuelProjectionMath")
            launch = source("LalaLaunch.cs", revision)
            def segment(start, end):
                if launch.count(start) != 1 or launch.count(end) != 1:
                    raise ValueError("Review projection source anchors: " + start)
                return launch[launch.index(start):launch.index(end)]
            gate = segment("_afterZeroPlannerSeconds = FuelCalculator?", "LiveProjectedDriveTimeAfterZero = _afterZeroUsedSeconds;")
            stops = segment("double litresShort = Math.Max(0, litresRequiredToFinish", "_pitStopsRequiredByFuelValid =\n")
            fixture = (HERE/"Allowance.txt").read_text(encoding="utf-8")
            (path/"Allowance.cs").write_text(fixture.replace("// SELECT",gate).replace("// STOPS",stops),
                                            encoding="utf-8")
        elif "--debug-probe" in args:
            # Keep every original predicate and replace only the assertion sink
            # so a failed Debug.Assert cannot abort the worker or open a dialog.
            helper = source("FuelProjectionMath.cs",revision)
            (path/"FuelProjectionMath.cs").write_text("#define DEBUG\nusing Debug = ProbeSink;\n"+helper)
            (path/"Probe.cs").write_text("""using System;
static class ProbeSink
{
    static int failed;
    public static void Assert(bool ok, string message)
    {
        Console.WriteLine((ok ? "PASS " : "FAIL ") + message);
        if (!ok) failed++;
    }
    static int Main() { LaunchPlugin.FuelProjectionMath.RunSelfTests(); return failed==0 ? 0 : 1; }
}""")
        elif "--engineer" in args:
            copy("PitObservation")
            tests = source("Tools/EngineerRegression.cs", revision)
            # Keep context, role, lane, session-change and binary-clock assertions.
            # Omit the single SameNumber dependency and session/display suites.
            header = tests[:tests.index("    static int Main(")]
            start = tests.index("    static void Run()")
            role = tests[start:tests.index("        Check(EngineerSession.SameNumber", start)]
            pit = tests[tests.index("        var pit = new PitObservation();", start):
                        tests.index("        var session = new EngineerSession();", start)]
            clock = tests[tests.index("        Check(EngineerContext.Numeric(float.PositiveInfinity)", start):]
            isolated = header + "    static void Main() { Run(); }\n" + role + pit + clock
            (path/"EngineerRegression.cs").write_text(isolated,encoding="utf-8")
        else:
            copy("PlannerLiveSessionMatchHelper", "FuelProjectionMath", "StintFuelMath", "PitServiceTimeModel",
                 "SessionSummaryRuntime", "SessionSummaryLogger", "SessionSummaryModel",
                 "SessionFileManager", "SessionTraceLapRow", "SessionPlannerSnapshot")
            if "--parity" in args:
                original = source("FuelProjectionMath.cs", parent)
                (path/"ParentProjection.cs").write_text(original.replace("class FuelProjectionMath", "class ParentProjection"))
            launch = source("LalaLaunch.cs",revision)
            code = excerpt(launch)
            shadow = "private struct ShadowHistory" in launch
            if shadow:
                code += launch[launch.index("        private struct ShadowHistory"):
                               launch.index("        private void UpdateSummaryFrame(")]
                code += launch[launch.index("        private static float[] SafeReadFloatArray("):
                               launch.index("        private static bool TryReadTelemetryIntArray(")]
            epoch = "private void UpdateSummaryFrame(" in launch
            if epoch:
                code += launch[launch.index("        private void UpdateSummaryFrame("):
                               launch.index("        private double ComputeObservedExtraSeconds(")]
            planner = source("FuelCalcs.cs",revision)
            comparisons = planner[planner.index("    private static bool SameInstant("):
                                  planner.index("    private StrategyResult SolveCrossing(")]
            if comparisons.count("private static bool") != 2:
                raise ValueError("Review planner comparison helpers")
            for fixture in HERE.glob("*.cs.txt"):
                if fixture.name == "Parity.cs.txt" and "--parity" not in args:
                    continue
                script = fixture.read_text(encoding="utf-8").replace("// SOURCE",code)
                script = script.replace("// PLANNER_COMPARISONS",comparisons)
                if fixture.name == "Driver.cs.txt" and "go, slot, count, checkered," in code:
                    # Forward line progress only for revisions with the trace interval input.
                    script = script.replace("count,bool checkered=false)", "count,bool checkered,double progress)")
                    script = script.replace("go,slot,count,checkered);", "go,slot,count,checkered,progress);")
                if "--parity" in args:
                    script = "#define PARITY\n"+script
                if shadow:
                    script = "#define SHADOW\n"+script
                if epoch:
                    script = "#define EPOCH\n"+script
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
            return inspect(binary, epoch or "--strict" in args)
        return status


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--revision", help="trusted Git revision, default working tree")
    parser.add_argument("--parent", help="independent comparison revision for --parity")
    modes = parser.add_mutually_exclusive_group()
    for name in ("allowance", "clock-only", "summary", "shadow", "engineer", "pure", "parity", "live", "release", "debug-probe"):
        modes.add_argument("--"+name, dest="mode", action="store_const", const="--"+name)
    parser.add_argument("--strict", action="store_true", help="require proposed #919 outcomes")
    opts = parser.parse_args()
    if opts.strict and opts.mode != "--summary":
        parser.error("--strict requires --summary")
    if not __debug__:
        parser.error("use Python without -O to retain assertions")
    args = [opts.mode] if opts.mode else []
    if opts.strict:
        args.append("--strict")
    if opts.mode == "--parity" and not opts.parent:
        parser.error("supply --parent <trusted SHA> for --parity")
    revision = resolve(opts.revision) if opts.revision else None
    parent = resolve(opts.parent) if opts.parent else None
    if parent and parent == (revision or resolve("HEAD")):
        parser.error("comparison requires a distinct revision")
    raise SystemExit(run(revision, args, parent))
