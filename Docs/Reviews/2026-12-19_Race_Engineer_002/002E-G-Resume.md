# TASK 002E — RACE ENGINEER — Continuous Race Acceptance

21 December 2026 · Independent G supplement to [Plan-G](002E-G.md) and [current reallocation](002E-Resume.md). HOLD on both candidates.

### Plan-G · independent post-advancement intervention

21 December, licensed 9.13.11 on LALA-MSI-LAPTOP. UTC for observations. Donington 20260602_200359 (250,469 frames, 1:09:41). Session 3, player and camera 7, Driver. Matching G release 1.1.0.0, DLL 4D78AF546CE9D03B699B848D5754FBC57978367715FE47DEF36155FD66E04FAD, dashboard 2E8EEE470383480025DBD4C261E878A7B728CB7D4C7F7DDDDE1F69AAADAA722B, 12/12. Loaded the earlier fictional saved original from a protected copy. The manual decision is a test report and cannot attest an actual service. Tracking on. Fuel/Strategy, Car/Opp/H2H, Pit/PitExit and Raw Debug. Default guard 2,220 seconds, PID 25348, workers 5132/25140, main window 54461616.

| UTC | Evidence |
| --- | --- |
| 18:29:16.436 | Load Original r1. Five runs, first MAX/OFF, run 2 at 31:03. |
| 18:29:51.921 / 18:30:08.150 | PER LAP START then recorded timestamps 1× from beginning, counters 186 and 451. Warmup preceded Race. Warmup interruption excluded from Race accounting. |
| 18:34:53.351 / 18:34:58.332 | After the first crossing, measured Driver, Follow from start r2, one locked, 0.0 s drift. |
| 18:45:16.444 / 18:55:05.261 / 18:56:30.885 | Still r2, unchanged drift, intervening counter 89709 at 1×. |
| 18:56:53.352 | Visit 1 entry at 22:06, r3, Service pending, no projected elapsed or start for run 2 onwards. |
| 18:57:17.771 / 18:57:23.673 | CORE 022 Completed and debrief both 38.135629653930664 L. Exit log lane 34.26 s, stopped 16.83 s and direct 17.43 s. |
| 18:57:27.815 / 18:57:33.068 | WPF r4, two locked, Assumed, −501.9 s drift, run 2 in progress at 22:41. Visit 1 run 1 MAX/OFF Qualified box, +38.136 L net, tyres unknown, change unconfirmed. Still r4 at 18:58:57. |
| 18:59:03.539 / 18:59:06.749 | Applied Decision Partial and manual fuel Partial, no litres, tyres Unknown. r5 previously assumed, Partial, one visit, same 22:41 exit, service pending, timing held. Rows 2–5 Plan only with no elapsed or start times. |
| 18:59:13.770 | Selected Stint History showed one complete 22:06 stint, 14 laps, 11 eligible, lane 34 s, same +38.136 L and distinct r5 report. No substitution inferred. |
| 18:59:19.211 / 18:59:22.585 | STOP, READY, Live. Final Exit 18:59:27.977, both workers exit=True with empty errors. 16 first-pass captures, zero at/after boundary. Restored all 60 protected files and both Snapshot manifests matched. |

Pass for independent Plan-G post-advance correction in this continuous window. No second service, finish or cold recovery claim.

Source landmarks at recording offsets in seconds. 16421 green 274.13306, 16620 line 277.46328, 95954 lane 1600.99702, 96645 stall 1612.53045, 97654 stall clear 1629.36316, 98008 lane clear 1635.26329. Separate these ordinals from delivered callbacks. Session clocks 134.80 and 1495.95 imply an exit elapsed about 22:41, or −501.85 s against plan, subject to callback timing.

### First-paint diagnostic · INVALID attempt, no gate credit

Separate [E diagnostic and instructions](Probes/FirstPaint002E.md) on c16987be07171768418fd09c4b2fdc10891180a2 with the G package. Unlike the earlier transfer-only review, this reallocation temporarily installed the isolated 67F43D… diagnostic. No applied patch in either candidate. Automatic Engineer pit display and tracking were on. Short FREQUENCY capture at 2 Hz, same four groups as Donington.

- **Paint-Day**. 20260117_152731, 1× recorded, single positioning seek to counter 136449 of 154317. WPF renderer. Initial main-window check returned the pinned renderer. Stayed Live, unpinned the dashboard and reactivated the host before arming. Verified PID 22052, host handle 28706080, 330 s guard, workers 14904 and 19580 with growing journals. START 20:15:06.471, replay 20:15:25.482.
- Observations for troubleshooting only. Overview at 20:15:39.753 showed 7.4 L, 2.2 laps to pit, lap 122. Recent getter at .710, sequence 40 r1, 7.39529 L. Selected Fuel & Stint at 20:15:47.405. Frame sampled by .866 showed 7.0 L measured. A getter at .853, sequence 70 r1, returned 7.02098 L. Neither sample identifies the first emitted frame or the consumer.
- No further UI observation until 20:21:52.313. The intended draft click targeted an exited process. No diagnostic act events. Worker journals continued through 20:20:27, 318 rows each. Both reported deadline exit=True at 20:20:40.033/.036, empty stderr. Final Exit 20:20:39.762. Rolling stopped at the size limit, 8,380,532 bytes retained. No restart logged. No STOP or Live, so first_pass.py rejected the capture. The private trace ends at 129,984 flushed calls. Do not reuse it for acceptance or infer what the operator would have seen.
- A second interaction gap between staging at 20:23:13 and observing the next Live host at 20:29:36 prevented assurance of timely supervision. Cause unknown. **Paint-Nav** cancelled before START or playback. Normal Final Exit 20:29:58.321. Kept the attempts separate. Both restores verified 60 protected files and both Snapshot roots.

### Independent G recommendation

1. Reused [002D compilation](002D.md) and the separately built diagnostic. No new release binary.
2. 43 new G assertions passed including the two synthetic automatic advances, correction and numeric controls. Preserve earlier shared failures.
3. Unchanged production diff against tested G, matching DLL and 12 dashboard files, protected extracts and [numeric analysis](002E-Resume.md). No evidence to justify a renderer fix.
4. Licensed Plan-G post-advance intervention passed for the Donington window. [Opening Drive-G and Off-G](002E-Resume.md) compared to A/F. Two consecutive qualified automatic advances in one race and presented-frame acceptance are still open.

**HOLD #968 independently and on #956**. Keep #919 with shared Pit and Summary, #929 with Strategy. Retain #903 connected crew, #904 physical tablet and traffic, and sustained endurance. Use a present operator with reliable control and synchronised local frame capture. Follow [018E/F](../../../Tools/Snapshot/Termination.md) and [the separate window list](Probes/FirstPaint002E.md). Split draft RETURN, WIDGETS and confirmation, Our Car/BOX, service entry and automatic pit dismissal, then held rank and recovery. Require timestamped presented frames across each transition, getter/publication and navigation evidence and valid first-pass extraction. Keep any uncovered interval open.

The stopped host was restored to the original uninstrumented **unaccepted G** release and matched all 12 files. Exclusive reservation released 20:30 UTC. Use the [verified A rollback](002E-Resume.md) if required. Preserve private evidence locally and retain TASK 002.

RETURN TO: Lala Dev Control Centre
