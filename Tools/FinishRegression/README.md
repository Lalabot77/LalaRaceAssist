# Isolated finish regression

Use Python 3.12 and .NET 8 SDK (tested on 8.0.428 Linux x64, SDK Newtonsoft.Json assembly required). From repository root, run `python3 -B Tools/FinishRegression/run.py`. Supply `--revision 82e5581` to see the old behaviour with today's tests. Run trusted source only. A negative control returns nonzero.

The runner generates a temporary offline net8.0 console project and removes it on exit. C# 7.3, Release, no package feeds. It takes method bodies from LalaLaunch.cs between unique declaration anchors, including clock handling, flag gates, timer/leader latches and Monitor suppression. Review extraction whenever an anchor changes. Do not silently substitute copies. Plain-text fixtures are outside LaunchPlugin.csproj. No project files or packages are written into the checkout.

Host.cs.txt supplies synthetic properties, raw arrays, logger, sample authority and planner values. It substitutes session type and class lookup and snapshot reset. It does not run DataUpdate, WPF, SimHub, actual profile learning, role arbitration, transport or real flag ordering. A NaN input represents the production missing-value fallback. Nine source files, including Summary code and pure projection/service helpers, are compiled intact. Passing isolated checks cannot replace a Windows build or replay.
