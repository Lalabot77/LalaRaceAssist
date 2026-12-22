# Cloud finish regression · #901

## TASK 019M — Actual-only recording

Run `python -B Tools/CloudFinish/actual019.py` from #971 or a reconciled descendant. The fixture extracts the Summary dispatch and calls production frame, finish and persistence methods with synthetic inputs and ordinary lap callbacks. The 16-case grid/green and limit matrix plus 22 directed cases checks start evidence, optional predictions, classification and fuel. From #996 it also exercises the actual visit owner with directed post-trace departure, open and disputed observations. Run alongside epochs019, trace019, storage019 and the strict Summary campaign. These checks cannot establish historical normalized host values or physical phase delivery.

On the #971 stack run `python -B Tools/CloudFinish/trace019.py` alongside `epochs019.py` and `storage019.py`. It exercises the production Summary frame, writer and final dispatch with a simulated ordinary callback. A recorded 185.750 to 294.700 interval must yield 108.950 seconds despite a stale 120.8551 input. The later scored time was 108.9328. Synthetic missing evidence, equal adjacent durations, duplicates and cooldown are separate controls. Run only in an isolated temporary directory. This does not exercise SimHub.

Independent, advisory source execution from accepted main 57be68e. No WPF, plugin install, remote, candidate checkout, package download or credentials needed for the baseline. Requires Python 3.12 and .NET SDK 8 with net8.0 targeting pack and SDK Newtonsoft.Json on PATH. Tested on Linux with 8.0.428. Run from the root with a writable temp folder. On Windows use `py -3.12` instead of `python3`. Use only trusted revisions. A revision builds and runs its code.

```sh
python3 -B Tools/CloudFinish/test_campaign.py
python3 -B Tools/CloudFinish/campaign.py
python3 -B Tools/Test-Driver.py
```

The first runner exercises status handling. The campaign defaults to current files with accepted-main expectations. The independent [#969 runner](../../Docs/Internal/Automated_Regression_Testing.md) uses the current checkout. Keep its six KNOWN #942 probes visible. Record the commands, commit, working tree state, SDK, console output and exit codes separately. Neither runner modifies the production project. No required CI gate is added.

## Pinned comparisons

Run the following in this checkout with the named commits available in the local Git object store. Fetch the trusted branches from origin first if needed. The profile selects expectations, never source. An explicit revision selects production and original Engineer sources. The fixtures always come from this checkout.

```sh
python3 -B Tools/CloudFinish/campaign.py --profile main --revision 57be68e
python3 -B Tools/CloudFinish/campaign.py --profile countdown --revision 849ba80
python3 -B Tools/CloudFinish/campaign.py --profile driver --revision 79646ba
python3 -B Tools/CloudFinish/campaign.py --profile summary --revision e03221f
python3 -B Tools/CloudFinish/campaign.py --profile shadow --revision 3db6318 --parent e03221f
python3 -B Tools/CloudFinish/check_boundaries.py --revision 3db6318
```

The final optional scope check specifically compares Task 015 to its two historical parents. Use a full clone including the #967, #971 and #972 objects for that check. No hardwired candidate object is loaded by run.py. The parity mode requires an independent explicit parent. Tools/CloudFinish holds a portable snapshot of the text fixtures from #972 at 3db6318 so merging this infrastructure cannot overwrite the pending stack's Tools/FinishRegression. Reconcile the two fixture directories when accepting that stack. Do not maintain two long-term forks.

## Failure contract

Raw timing, strict Summary and DEBUG return 1 on failed assertions. Raw summary by itself pins the legacy observations on A–C. Those historical controls remain additional evidence. Run raw failures separately to see all assertion numbers, names and observations.

```sh
python3 -B Tools/CloudFinish/run.py
python3 -B Tools/CloudFinish/run.py --summary --strict
python3 -B Tools/CloudFinish/run.py --debug-probe
```

|Profile|Countdown / driver / lifecycle failures|Strict writer failures|Shadow assertions|
|---|---|---|---|
|main|119 / 11 / 7,727|5|12,171|
|countdown #965|0 / 11 / 5,102|5|12,171|
|driver #967|0 / 0 / 0|5|12,171|
|summary #971|0 / 0 / 0|0|12,171|
|shadow #972|0 / 0 / 0|0|24,321|

All profiles run 247 + 17 + 39,641 timing assertions, 480 lifecycle variations, 51 selected Engineer checks, nine pure controls and five DEBUG assertions. The fifth DEBUG zero-allowance assertion fails on the pinned sources. The shadow profile also requires 47 sampling, 46,696 offline release and 4,620 bitwise parent parity checks.

The campaign uses #969 status semantics. KNOWN requires the raw exit, expected counts and SHA-256 of **every** ordered timing failure line with its assertion index, UTF-8 and LF. Strict writer and DEBUG failures use exact named lists. A changed failure trace, missing result, build failure or unexpected recovery (XPASS) returns nonzero. Zero means matched expectations including visible KNOWN failures. Never regenerate fingerprints automatically. Review actual outcomes before updating the reference. No skipped assertion counts as a pass.

## Fidelity

The disposable Release C# 7.3 project compiles selected LalaLaunch methods, actual role, Summary writer, projection and service files, and two planner comparison helpers. Review extraction anchors when source changes. Host.cs.txt provides synthetic raw properties, clocks, positions, class lookup, planner, tyres and logging. A parser verifies actual CSV rows. Each mode starts a fresh process. The DEBUG probe substitutes only a recording assertion sink. The independent crossing oracle uses decimal events. The Engineer mode excludes UI, storage, SameNumber, long-event and recording paths. This subset cannot establish full DataUpdate ordering, hardware or transport fidelity, WPF binding, rendered output or real deployment safety.

See [zero allowance](Zero_Allowance.md) for the separate --allowance probe and proposed decision.

[Recorded results](Evidence.tsv) use the five pinned source revisions. All campaign statuses matched, including the raw exit-1 failures. An additional clean accepted source export without .git or any candidate objects reproduced the main profile and allowance probes. The #969 runner produced identical output to Task 015, with 20 source passes, one static pass and six KNOWN. Isolated compilation only. No full Windows build, deployment or SimHub test.

## TASK 019 — STRATEGY — Integrated offline verification

Run `python -B Tools/CloudFinish/epochs019.py` on #971 and later. The same probe receives ten green-to-cooldown epochs, five using a reused identity. It then checks 13 start sequences including McLaren Zandvoort frames 1402–1404 (20250908_204522). Only direct delivery, adjacent delivery and adjacent delivery after a duplicate clock produce rows. The start inputs are recorded values with normalized zero completed laps. Subsequent callbacks are synthetic. Check pause, duplicate callbacks, fresh starts, independent fuel balances, ten separate traces and exclusion after rewind, missing data and authority loss. The test supplies lap callbacks and measured quantities. Use [CORE 021](../Lifecycle021/README.md) to exercise callback detection, [CORE 022](../ActualFuel022/README.md) to check measured inputs and `storage019.py` for file failures. Host verification still requires two complete passes in the same process.
