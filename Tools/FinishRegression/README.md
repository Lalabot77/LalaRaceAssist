# Isolated finish regression

Use Python 3.12 and .NET 8 SDK (tested on 8.0.428 Linux x64, SDK Newtonsoft.Json assembly required). From repository root, run `python3 -B Tools/FinishRegression/run.py`. Supply `--revision 82e5581` to see the old behaviour with today's tests. Run trusted source only. A negative control returns nonzero.

The runner generates a temporary offline net8.0 console project and removes it on exit. C# 7.3, Release, no package feeds. It takes method bodies from LalaLaunch.cs between unique declaration anchors, including clock handling, flag gates, timer/leader latches and Monitor suppression. Review extraction whenever an anchor changes. Do not silently substitute copies. Plain-text fixtures are outside LaunchPlugin.csproj. No project files or packages are written into the checkout.

Host.cs.txt supplies synthetic properties, raw arrays, logger, sample authority and planner values. It substitutes session type and class lookup and snapshot reset. It does not run DataUpdate, WPF, SimHub, actual profile learning, role arbitration, transport or real flag ordering. A NaN input represents the production missing-value fallback. Nine source files, including Summary code and pure projection/service helpers, are compiled intact. Passing isolated checks cannot replace a Windows build or replay.

## TASK 019J — #887 identity recovery

Run python -B Tools/FinishRegression/identity.py separately from the original 247 assertions. This executable fixture extracts the timing reset from ManualRecoveryReset and runs it before the normal timing method for each changed pair. The probe supplies driver sample permission. It exercises same-lap return, warning gates, flags with and without crossings, repeated changes, invalid continuity, loss of permission, running clock pauses, grid, replacement and fresh expiry. Actual caution flags, host callback order and connected authority still require supervised verification.

The initial 461 checks reproduced 90 failures before editing. The final 501 checks reproduced 101 failures on 3c3e1f4c and none on the correction. The unchanged wider Tools/CloudFinish/run.py produced 5,107 failures in 39,905 assertions. Four newly exposed checks (39745, 39747–49) and two inherited origin checks (39746, 39754) now pass. No new failures. Retain the original failure ledger and the two supplemental non-race findings. An isolated resolution with #967 passed both 39,905-assertion timing suites. It does not modify the dependent branch.

## TASK 019K — #887 retention

Run `python -B Tools/FinishRegression/retention.py` for the original countdown cases and the bounded gap, renewed clock, flag, warning and immediate replacement probes. The new directed cases initially exposed 26 failures on 2b05a3c1. The 501 identity controls are unchanged.

Owner correction of two private supplemental expectations only. On 20241227_230039 both identities changed from Race to Practice across a 212.149 s recording gap and 2378.217 s clock regression. Expect immediate withdrawal and continued clearance in the first two Practice observations. Retain the 019J result of two failures in 3,767 and the old fixture. The revised 3,767 pass. Same-identity blanks have independent controls. The 5,107 wider failures are unchanged, including driver and cooldown expectations outside #965.
