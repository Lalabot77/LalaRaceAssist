# #912 · Research only

[Decision model](../../../Tools/FinishRegression/Release.cs.txt) · [Proposed task](Task_912.md). The fixture is plain text, compiled only by `python3 -B Tools/FinishRegression/run.py --release`. No service, fuel, configuration, Engineer or dashboard path calls it.

## Provisional recommendation

Use the predicted **player** finish for both terms. Elapsed since verified green plus remaining time to that line gives predicted total duration. Include necessary service once. Compare remaining time to min(600 seconds, total / 5), inclusive. This gives 240, 480, 600 and 600 seconds for totals of 20 min, 40 min, 60 min and 24 h. In a timed race include the additional time to the player's line. In a prescribed race use the covered crossing horizon, never a countdown sentinel. Do not feed a speculative reserve stop into the reference forecast that decides whether to omit that stop.

1. Require two consecutive advancing eligible observations in one epoch (experimental maximum 2 s apart). Withdraw immediately on a gap, reset, rewind, outside revision or unsupported identity. Clear on cooldown and finish. A pending entry cannot generate a reserve-only stop. A proven urgent shortfall and mandatory service can never wait for permission. At 960 elapsed and 240 left, provisional entry. At 961 and 239, confirmed. At 962 and 245, withdraw. A permanent latch would spend reserve too early on the longer revised forecast. Immediate unfiltered entry could flicker with every revision.
2. Let D be nominal remaining racing laps, U the additional plausible distance, b stable normal L/lap, F measured aboard, e measurement allowance and R the selected reserve. Nominal essential fuel is D × b. Desired supply is (D + U) × b + R. Outside the window protect R, inside protect zero optional litres. Required saving per lap is max(0, b − (max(0,F−e) − protected)/(D+U)). Use the same absolute lap basis as #911. No formation fuel, second lapping deduction or extra 40 s service credit.
3. Require fresh, qualified, condition-matched fuel samples. Trial the higher of credible ECO and second-lowest of at least three valid fresh laps. A single best lap, fallback 97%, passive #884 settings or profile minimum alone cannot cancel a stop. Recheck crossing and reach at the slower saving pace. Missing capability returns unproven. Price the longer distance and lower fuel before promising reach. When only the optimistic branch fits, retain uncertainty and the pit option.
4. Keep mandatory visits independent of fuel action. If a visit is necessary, retain the full reserve target and bound addition by available capacity. Report residual shortfall separately. Freeze decisions during an active service transaction. Re-evaluate after measured refuel. The model quotes instantaneous additions at the sample, with no travel to a future box. An eventual controller must use actual arrival residual, certify pit reach and reconcile any additional visit. Never overwrite configured reserve.

## Evidence and limits

|D / b / R|Fuel aboard|Inside with verified 2.8 L/lap|Interpretation|
|---|---:|---|---|
|4 / 3 / 2|14|normal|Full reserve available|
|same|12|reserve|No added visit to fund optional fuel|
|same|11.6|save|0.1 L/lap needed. Full target at a mandatory stop would add 2.4 L|
|same|11.2|save|Exact reach. With ±0.02 L uncertainty withhold the guarantee|
|same|11.6|uncertain if a fifth lap is possible|If confirmed at five laps, refuel to 17 L subject to capacity|
|same|11.6|refuel at proven minimum 2.95|Withdraw obsolete saving guidance immediately|

The model uses the actual #911 pure crossing path. At leader 35.6 @ 90 s and player 34.5 @ 100 s, 300 s remaining and a 20 s player loss after lap 35, required player distance is 3.5 laps. Delaying P1 by 70 s or increasing its pace to 88 s shifts the player to 4.5 laps. At 3 L/lap this raises essential fuel from 10.5 to 13.5 L. For elapsed 2,000 s the 370 s and 470 s forecasts both permit release after confirmation. For 600 s elapsed neither does. The sweep varies both paces, P1 delay, burn, fuel, noise, reserve, extra lap, mandatory status, tank and elapsed time. 46,656 rows include 3,672 reserve, 1,836 save, 9,288 uncertain and 23,760 refuel classifications. Remaining rows are normal or pending. All 46,696 invariants and directed controls passed. Counts are deterministic grid coverage, not frequencies in racing.

No observer evidence proves a future opponent visit. Uncertainty bounds, acceptable error, burn sample quality, pit reach, box transactions and actual slower-pace service schedules require independent replay and connected evidence before use. The approval requested next is for an isolated comparison only.
