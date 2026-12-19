# TASK 010 — CSV v2 accuracy register

Order and conversions from [writer](../../../../SessionSummaryLogger.cs), inputs from [runtime](../../../../SessionSummaryRuntime.cs), [FuelCalcs](../../../../FuelCalcs.cs) and [callback map](README.md). Accuracy below describes provenance and limits. No physical telemetry accuracy is certified.

**Capture and reset key** applies to every row below. V is a constant. E is new accepted Race entry including startup. I is E with identity repair until finish. A accumulates from E until F. F is first matching driver checkered, calculated before append. Each new non-ignored start replaces E/I/F values and resets A sums/counts to zero and maximum index to null. Duplicate active starts retain state except blank identity. Session exit, token change alone and recovery are insufficient resets. Files persist. No edits after emission.

CSV strings quote comma, CR, LF and quotes, doubling quotes. Nullable numeric absence writes empty, ordinary zero writes 0. Invariant general numeric formatting does not filter nonfinite inputs. Empty text cannot distinguish absent from deliberately blank. Current code sometimes loses validity upstream. Preserve observed zero and leave unsupported numeric values blank in any approved correction.

| # | Exact field | When and authority | Use, units and actual limits on main |
|---|---|---|---|
|1|SchemaVersion|V model constant|Parser discriminator v2. Existing file header never checked.|
|2|RecordedAtUtc|E model constructor UtcNow|ISO round-trip UTC host creation time. Neither simulation time nor finish nor unique ID.|
|3|SessionType|I normalized GameData type|Race label, no length/format. Empty allowed at seam.|
|4|PresetName|I SelectedPreset.Name then lap AppliedPreset.Name|Plan label. May name a different or later plan. Blank if absent.|
|5|CarIdentifier|I CurrentCarModel then lap CarModel|Combo lookup text. Missing/Unknown/n/a repairable. No team or slot identity.|
|6|TrackKey|I CurrentTrackKey then lap TrackName|Layout lookup text. Name fallback may differ from key. Profile lookup never retried.|
|7|Planner_TrackCondition|E IsWet|Wet/Dry input, empty without planner. No proof of surface or matched tyres.|
|8|Planner_TotalFuelNeeded_L|E TotalFuelNeeded|Funded L including formation and contingency. Invalid plan reset can yield 0. Compare budgets separately from consumption.|
|9|Planner_EstDriveTimeAfterTimerZero_Sec|E StrategyDriverExtraSecondsAfterZero|Predicted driver extension s. Zero can mean reset or inapplicable. Compare timed races only.|
|10|Planner_EstTimePerStop_Sec|E FirstStopTimeLoss|First visit loss s, zero if none/reset. Never multiply as measured average.|
|11|Planner_RequiredPitStops|E RequiredPitStops|Planned integer visits. Zero legitimate or reset. No eligibility gate.|
|12|Planner_LapsLappedExpected|E LastLapsLappedExpected|Final base overall racing deficit laps in either format. 0 same lap, null unavailable. Reliable copy, potentially stale plan.|
|13|Profile_AvgLapTimeSec|E TryGetProfileAvgLapTimeSec|Positive wet/dry average ms ÷ 1000 gives s. Null on missing match/value. Condition follows planner.|
|14|Profile_FuelAvgPerLap_L|E TryGetProfileFuelAvgPerLap|Positive wet/dry average L/lap. Null on missing/nonpositive. Historical baseline only.|
|15|Profile_BestLapTimeSec|E TryGetProfileBestLapTimeSec|Positive dry PB ms ÷ 1000 gives s, else blank. Can mislead on wet runs.|
|16|Actual_LapsCompleted|F GameData.CompletedLaps|Whole racing laps from callback. Missing defaults 0. Late join still uses full count. No independent classification.|
|17|Actual_PitStops|A/F maximum trace index else callback null|Completed cycle proxy, integer. Trace 0 distinguishes no observed cycle from no lap. Pending last cycle can be absent.|
|18|Actual_AfterZeroSeconds|F ComputeObservedExtraSeconds|Driver s after timer origin, clamped ≥0. Missing/invalid origin and lap limit can masquerade as measured zero.|
|19|Actual_TotalTimeSec|F session time minus E|Elapsed s if endpoints present and difference ≥0. Host fallback 0, formation wait or late join biases duration.|
|20|Actual_FuelStart_L|E NewData.Fuel|Tank L at entry, fallback 0. Direct NaN survives. No separate grid/formation reading.|
|21|Actual_FuelAdded_L|A OnFuelAdded|Sum positive finalized increases L. Initial 0 means none reported. Misses pending or interrupted fills and can double count repeats.|
|22|Actual_FuelFinish_L|F NewData.Fuel|Tank L at first callback. Direct NaN blank, host fallback 0 ambiguous. Flag timing matters.|
|23|Actual_FuelUsed_L|F 20 + 21 − 22|Balance L if endpoints supplied. No sanity check for negative or nonfinite result. Includes any pre-green burn.|
|24|Actual_AvgFuelPerLap_L_AllLaps|F 23 ÷ 16|L/lap with supplied balance and positive laps. Pit/formation and partial coverage bias it.|
|25|Actual_AvgLapTimeSec_AllLaps|F 19 ÷ 16|s/lap with elapsed and positive laps. Includes waiting/service, unlike clean pace.|
|26|Actual_AvgLapTimeSec_ValidLaps|A/F OnValidPaceLap sum ÷ 29|s per accepted pace lap. Empty for no samples. May miss finish and mixes conditions.|
|27|Actual_AvgFuelPerLap_L_ValidLaps|A/F OnValidFuelLap sum ÷ 30|L per accepted burn lap. Empty for no samples. Selection differs from pace.|
|28|Actual_LapsLapped|F explicit null|Overall deficit laps absent even at equality. Never infer from prediction, class or cooldown.|
|29|Actual_ValidPaceLapCount|A/F recordPaceForStats|Positive-time callback count, 0 no samples. No lap deduplication in accumulator.|
|30|Actual_ValidFuelLapCount|A/F recordFuelForStats|Positive-burn callback count, 0 no samples. Includes profile bracket filtering upstream. No coverage guarantee.|

Profile calls require a planner and ActiveProfile, resolve track by key then name and do not track subsequent saves. For A, the direct guard rejects values ≤0 but cannot reject NaN by that comparison alone.

## Comparisons possible without schema changes

Save the matching Standard racing laps and crossing time privately at both E and witnessed green. Neither predicted distance nor whole predicted duration appears in v2. Compare 16 with nominal distance and 19 with like-for-like elapsed seconds, excluding funded extensions. Compare 18 − 9 only with confirmed timed origin. Compare 17 − 11 after reconciling service definitions. Use winner completed laps at its finishing line minus driver completed laps at theirs for an independent reference against 12. No column 28 error score on main.

Check 20, each fill, 22 and the balance against aligned tank observations. Compare racing burn with the plan after separating formation, reserve and any funded headroom. Planned tank start, additions, finish, burn rate and pace are absent as distinct v2 predictions. Compare 26/27 to 13/14 with matching conditions and counts, never substitute PB or profile averages for the actual plan.
