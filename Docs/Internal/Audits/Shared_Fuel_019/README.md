# TASK 019 — CORE — Shared Fuel and Lifecycle Investigation

20 December 2026 · LALA-MSI-LAPTOP · OWNER REVIEW · internal research only

**A learning window is doing two jobs.** Its start test can admit a return to the car as service. Its baseline can miss real litres and its cooldown can suppress the only notification of actual fuel. A second, independent counter suppresses ordinary lap records. Neither explains loss of a driver finish. No runtime, product or candidate edits. Retain the existing nine holds.

[Allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7885887589) · [Driver incident](https://github.com/Lalabot77/LalaRaceAssist/issues/915#issuecomment-7883535845) · [Desktop control](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7885328207) · [Summary observations](https://github.com/Lalabot77/LalaRaceAssist/issues/919#issuecomment-7885318666) · [Interruption limits](https://github.com/Lalabot77/LalaRaceAssist/issues/901#issuecomment-7885324886)

## Matched revisions

Accepted main `2eaf6c8f43cc610ed19999f2d3e59241b763e9cf`. The signed-off baseline, both Engineer heads and all seven Strategy heads have identical extracted refuel logic (SHA-256 prefix `55d466783277` from the start comment through the final sample update). Identical generated inputs reuse a single run. This equivalence applies only to the extracted scope.

| Revision | What changes at these boundaries | Combined fixture hash prefix |
|---|---|---|
| Main, #956 df5867e8 | Race-entry writer and original timing. F has no LalaLaunch diff | 06abde30e30a |
| #968 bcf2f700 | G changes presentation inputs at Engineer.Publish and driver display availability. Same fuel and Summary outcomes | 99426f2635e6 |
| #965 30d084e7 | Countdown work, original Summary | 096bfcfae706 |
| #967 455e9a45 | First qualified driver finish and restart rules, original Summary | bca092a067e5 |
| #971 9cbb4814, #994 e8f0bd38, #995 132bacaa | Green epoch and independent final line. Publication and pit continuity change outside that fixture | 4a3bc36cf93e |
| #996 68cb6b46, #972 114f0c23 | Completed visit count. Shadow forecasting remains separate | 2c30903bdf2f |

The #915 host write was on F product 9862462. An earlier G 2b9d16e also learned, another F and final G did not show the anomaly. No attribution to G's final head or tracking. The interrupted Imola test was on #996 only. Preserve both original campaigns.

## Reproduce offline

Run `python -B Docs/Internal/Audits/Shared_Fuel_019/probe.py` from the evidence branch on Windows with all listed Git objects, Python 3.10+, VS MSBuild and .NET Framework 4.8 targeting support. Add `--recordings "<private iRacing recording directory>"` for the two indexed read-only windows. Do not publish raw excerpts or console paths. [Runner](probe.py) · [Cases](Cases.cs.txt) · [Timing extraction](../../../../Tools/CloudFinish/run.py).

The runner builds six distinct Release fixtures via VS 18 amd64 MSBuild, C# 7.3, Framework 4.8. Zero errors, 38 CS0649 warnings across the builds from unused planner inputs and rolling mode in the synthetic host. All characterization checks completed. Defective outcomes are expected here. This is neither a plugin build nor acceptance.

The production learner, save decision, driver authority, pit observation, lap detector, timing methods, Summary and CSV implementation run in disposable storage. The host supplies stable solo permission, scalar inputs, race callbacks, near-line speed/progress, a profile stub and an in-memory save result. It models the outer lap guard, start dispatch and selected reset assignments. It supplies visit edges to #996 and #972. It does not run DataUpdate end to end, PitEngine, dashboard updates, Engineer tracking, WPF, profile I/O or real-time playback. The recording runs feed raw fuel and lane as proxies for processed GameData. The race series uses synthetic crossings. These tests identify sufficient mechanisms, not exact historical callback schedules.

## Fuel evidence

* **Unsupported change confirmed offline on main.** Sebring 20241227_230039 frames 8000–9574 contain neither stall nor PitstopActive. The retained private F and earlier G logs corroborate the historical saves. At 8552 lane goes false. Fuel changes off track and falls to zero again. At 9478 fuel returns at 17 L, lane still false. At 9479 lane is true. With every frame the seed stays 2.7764 L/s. Omitting only 9478 produces one save request at 1.05155 L/s. Across strides 1, 2, 3, 4, 5, 6, 8 and 10, 31 of 39 phase offsets request a save (1.04830–1.07822 L/s). These are directed inputs, not probabilities. The historical 1.0726 is within range. There is no proof that the host skipped that exact frame.
* A prior open lane window survives the off-lane interval. While outside lane, positive changes do **not** accumulate in the idle start branch. Missing the first return sample moves the rise onto the lane tick. The delta is capped at 2 L for detection only. A window already older than 0.5 s starts against the previous zero. The final unrestricted 17 L divided by that old duration looks plausible. Solo eligibility suffices. A real loss of Samples or Learn reaching the blocked branch clears the window. Revocation alone only drops the active flag before possible early returns. An authority failure is unnecessary to reproduce the defect.
* **Real service undercount confirmed offline on main.** Imola R03 20260312_203911 frames 144000–149000. Stall 146079–147072, first-to-last net 43.98551 L, observed max minus min 43.99962 L. Neither is a calibrated pump total. Full cadence yields 42.62399 L at the learner handoff. Across the same 39 offsets it spans 42.30262–43.98591 L. All 39 repeats at the same session times with the same retained learner produce zero positive completions. The desktop 43.998 sampled, 43.7 debrief and 42.329 Summary are consistent with different sampling and baselines. Exact desktop timing and debrief loss remain unproved.
* A controlled 10 L rise at 2 L/s, 8 Hz reports 9.25 L. Detection uses the sample immediately before confirmation, already 0.75 L into the fill, but timestamps the start at the window origin. This biases both litres and rate. Validate litres independently. Derived burn and average can still balance perfectly.
* **Time suppression is not stop identity.** Visits starting at 10, 20 and 40 s report completions for the first and third. The first cooldown ends at 35.5 s, including with a usable lock. A single continuous lane interval with two rises starting 29 s apart produces two save requests. Retain protection against repeated learning even after a long pause. Observer-only flow yields none. Team dispute inhibits learning, consumes the first interrupted crossing and recovers after a fresh outside sample. A usable lock blocks the save, a locked empty rate takes the existing first fill, a failed save leaves an in-memory change.

## Owners and data flow

Line references use accepted main unless marked otherwise.

| Owner | Current contract and failure boundary |
|---|---|
| Driver and Pit System | EngineerContext supplies identity and generations even with tracking off. DriverAuthority allows solo non-spectators or a fresh matching team driver (Samples requires Driving for the latter). Command authority separately requires live mode. PitObservation reconciles disputed team lane using indexed departure. PitEngine.UpdatePitPhase owns lane, stall, missed box, InBox and LeavingBox. Position alone can imply LeavingBox. #995 interrupts measurement before a false edge. #996 consumes witnessed lane entry, InBox and explicit departure or lane exit once per armed visit. Neither supplies identity to the learner. |
| Fuel Model | LalaLaunch.cs 7653–7679, 12935–13061. Samples, Learn and elapsed cooldown gate the whole detector. Session time >5 s and scalar lane suffice to arm. Positive ticks >0.02 L, 2 L cap, ≥0.40 L in a window evaluated after ≥0.50 s. End on 0.50 s idle or lane loss. A positive delta supplies debrief duration and the sole OnFuelAdded before the rate tests. Rate requires ≥1 L, ≥2 s, 0.05–10 L/s. No box identity, explicit replay exclusion or requirement for active service. |
| Profiles and Strategy | LalaLaunch.cs 6134–6194, ProfilesManagerViewModel.cs 2222 onward. EMA weight 0.35 changes before the lock test. A finite stored rate in (0,10] with lock wins. Preserve first-fill exception, target membership and CORE 016 protection. TrySaveProfiles distinguishes confirmed storage from memory. Even a blocked outcome sets a 20 s session-clock deadline. EMA has no explicit session or car reset in this path. Check cross-car carry and blocked samples separately. FuelCalcs.SetLastRefuelRate updates display. Service calculations use effective planner/profile rate and applicable regulation. |
| Box gauge and Pit Debrief | LalaLaunch.cs 12354–12369, 23818–23839, 24547–24617. The boxed candidate precedes flow. Selection latches the target. Rise or active learning latches entry. Deselect or box end clears gauge state. Debrief samples before clear and retains the maximum of prior evidence, AddedSoFar and same-tick current minus entry. PitDebriefEngine.LatchFuelAdded keeps the maximum. Use this existing measurement basis after validating continuity and first/last ticks. Never sum maxima or use target, displayed rounding or requested fuel as actual. |
| Summary and trace | SessionSummaryRuntime adds positive notifications to the active unsealed key, without visit deduplication. Column 21 feeds 23 and 24. Valid-lap metrics have separate callbacks. Main samples the PitLite saved-lap index after out-lap publication. #994 limits publication, #995 protects continuity, #996 counts completed boxes before finish independently of fuel, tyre choice and persistence. A counted service can legitimately have no fuel. Final timing can seal before the later learner runs. |
| Race Engineer | LalaLaunch.cs 12269–12278, 13100–13105, 23452–23488. Tracking and Race gate operations. Driving supplies measured fuel, planner/profile supplies service assumptions. EngineerOperations.SetInputs compares measured lane rise >1 L to its lane anchor. EngineerSession records RefuelObserved and supports local assumptions, not measured litres for Summary. Observer estimates and Follow never establish driver fuel or profile writes. Preserve independent team history and command isolation. |

## Lifecycle and selective resets

* **Identity.** The runtime token is SessionID plus SubSessionID. Token change invokes session recovery. Type transition runs later, with separate Fuel Model seed handling and recovery skipping a second model reset. Combo change resets model confidence and lap state. Full recovery clears pending refuel and cooldown, not EMA. A planner-safe manual recovery may return early. A stable token and type can span a replay wrap. A genuine same-type new token can reset fuel while main misses a new Summary start.
* **Transport and role.** EngineerContext uses mode, sub-session, SessionNum, team and clock (backwards or gap >5 s) for generation. Seat loss can change permission without changing race. Revocation clears controls, PitLite, active learning, lap start and prior finish lap. A no-data return can bypass the rest. #995 guards clock/lap rollback, restart, unavailable identity, replay switch and revocation before pit exit. It discards pending pit, debrief and visit evidence and waits for outside. This does not clear the refuel deadline or ordinary lap counter. Replay mode change alone is insufficient to detect a loop.
* **Lap stream.** DetectLapCrossing rebases on state change or lap regression. DriverAuthority.AcceptCrossing handles interruption. The additional completedLapsNow > _lastCompletedFuelLap guard at 4773 surrounds valid pace, fuel and ordinary trace callbacks through 5292. Only model reset clears this counter. A new Summary does not. An initial positive fuel sample is also enough to start a partial interval, the separate #993 risk.
* **Result.** Main starts on Race entry or startup under Controls and has no general per-frame epoch interruption. Its checkered callback can repeat, while the writer seals once. #967 defers ambiguous identity during finish, resets on confirmed identity, grid restart or sustained non-race and requires a previously armed, advancing, one-lap checkered crossing. #971 interrupts on invalid identity/state, lost racing authority, mode, key, combo or clock/lap regression. Capture requires witnessed pre-start then first running zero-lap green with valid format. It resets writer totals, trace and stop index. OnDriverCheckered can add the final line independently. A result without a fresh qualifying start must stay withheld.

### Synthetic 35-lap races

Same token, same type, state 4 through lap 34 then state 5 at lap 35. Timing runs before the ordinary crossing. The detector stops at 34. The following table is from #971 through #972 in stack order. Diagnostic assignments between races isolate each dependency.

| Condition before race | Fuel added L | Trace laps | Driver latch |
|---|---:|---|---|
| Fresh | 9.25 | 1–35 | Yes |
| Same key, witnessed new grid, no intervention | 0 | 35 only | Yes |
| Clear deadline only | 9.25 | 35 only | Yes |
| Clear lap counter only, deadline retained | 0 | 1–35 | Yes |
| Rewind directly to running, grid missed | No row | None | No |
| Grid witnessed, checkered first arrives one tick after the lap increment | No row | None in this sequence | No |
| New token, grid and both fuel fields rearmed | 9.25 | 1–35 | Yes |

Every emitted #996/#972 row counted one synthetic visit. Main, F, G, #965 and #967 wrote one row with laps 1–34 across initial, repeat, no-grid and new-token Race-to-Race tests. Only #967 among those withheld a second notification on direct rewind to running. Main's absent subsequent rows differ from the later stack's final-line-only rows.

The five desktop zero rows and short traces have independently demonstrated mechanisms. The three missing finish notifications remain **unattributed**. Same-key complete grid repeats still latched in the fixture. Missing grid or a late flag suffices to suppress a candidate latch. Neither was proved in those loops. R03 first-pass flag preceded the driver line ([#886](https://github.com/Lalabot77/LalaRaceAssist/issues/886#issuecomment-7885309280)). Do not infer later callback order from that or assign causation to memory pressure, failed appends or #891 merely by coincidence.

## Proposed sequence and acceptance

1. **Protect learning first (#915).** Require a current, continuous driver-owned box using existing PitObservation and PitEngine evidence. Invalidate pending windows on unsupported return, loss, discontinuity or bad fuel. A positive movement must occur during that service. Reject missing, nonfinite, out-of-capacity and implausible samples. No change to rate, EMA or lock policy without review. Keep cooldown and add one consumed learning opportunity per proven visit, including blocked saves. Never rearm on deselection, pause or box chatter.
2. **Align boundaries before consumers (#992, #919, #886).** Extend the existing interruption path before edge processing. Discard pending flow, baselines and partial intervals on discontinuity. Rebase clock deadlines and lap deduplication only at a proven new epoch. Wait for fresh outside/entry and witnessed start. Keep pause, uncertain identity, caution, handover and post-finish protection distinct. Keep live type seed carry and manual plans. Avoid a global reset. Review #993 separately for full-interval eligibility.
3. **One physical quantity (#919).** Use the existing Fuel Model boxed baseline and retained positive high point, with a trustworthy pre-flow sample and validated last reading before deselection or exit. Pit System supplies the visit boundary. Share the frozen, unrounded completed delta with debrief and Summary once, before checkered sealing, independently of learning filters, cooldown, locks and storage. Aggregate split flow once. Distinguish known zero from incomplete evidence. No new timer, competing counter, inferred service or Engineer write. Preserve #995/#996 as the sole continuity/count route.
4. **Trace and finish.** Scope lap deduplication to the new epoch and leave green capture, valid-lap rules, final-line deduplication and v2 compatibility intact. Only change finish logic after a bounded reproduction shows which precondition failed. Maintain strict separation of request, latch, append attempt, success, profile mutation and durable write.

### Matched gates still required

Use the same private seed, car, format, callback sequence and asset on main and the affected pins. Repeat against each proposed correction. Keep tracking off/on and seeded locked/unlocked as independent factors. Include empty locked first fill and protected store. Compare driver outputs and file changes after reload, not log counts alone.

| Control | Required observations |
|---|---|
| Sebring qualifying and genuine services | All frames, omit 9478, phase offsets, lane dropout, garage, zero-return, stale/missing input, drive-through, missed box. Zero unsupported adds, durations, EMA, deadlines or saves. Genuine fills still learn once when eligible. |
| R03 and synthetic fills | Independent endpoint and high-point samples, exact synthetic 10 L, small/short fill, empty/full, cancel before and during flow, deselect on last tick, repair pause >20 s, two visits inside/outside cooldown, simultaneous finish. Compare raw, processed, frozen debrief, columns 17/21/23/24 and save outcomes. Each proven litre counted once even when rate learning is blocked. |
| R01, R03, R06 | No-stop control, successive complete same-key races, new key same type, type transition, stop/restart, backwards and forward seek, EOF with open third visit, reconnect in lane, pause, repeated green and missing identity. No artificial exit, count, pending or durable loss. Preserve two genuine visits, reload and recovery under both locks. |
| Team, authority and #993 | Driver to observer to driver, indexed dropout, camera-only change, local seat loss around flow, disputed departure. Preserve one team trip, withdraw unsupported driver learning and commands. Verify full cold/seeded wet R05 and dry R06 intervals before admitting burn. |
| Finish and trace | Repeat complete R03 with deliberate grid, clock, flag and lap omissions as separate controls. Count ordinary accepted crossings, state 4→5, prior/current lap, first flag, timer, latch, row and trace. Expect one result and each witnessed lap once per eligible epoch, no cooldown duplicates or fabricated missing laps. |

No new runtime until coordinated with CORE 018 and #891. Use protected licensed host, bounded existing diagnostics, recorded 1×, explicit stop at the intended boundary and interruption recovery. No extended rolling Property Snapshot. Preserve profile, log and CSV originals privately. Live transitions need separate connected proof.

**Owner policy still open.** Decide whether qualified replay learning may persist or stays session-only, how incomplete service evidence should affect v2 totals and derived fields, and whether a distinct visit within 20 s may learn. Recommend withholding uncertain totals and retaining the existing cooldown for learning pending that decision. All verified actuals should count. No approval sought for any merge, release or historical data rewrite.
