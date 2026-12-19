# iRacing replay regression library

14 December 2026. Duration is rounded indexed time. Session type, states and wetness are sampled at 15 s resolution, so a short event may be missed. State 4 includes active driving, 5 indicates checkered and 6 indicates cooldown. Look for the first player crossing in state 5 before scoring a result. Class count is the declared maximum sampled. Pit presence alone cannot prove service.

## Host inventory

Last reported by [CORE 013 desktop](https://github.com/Lalabot77/LalaRaceAssist/blob/c6ce101b8b59029a4e1cb7d7241139ebb538be59/Docs/Internal/Programme_Consolidation_012/16_Desktop_Acceptance_013.md) and [CORE 014 laptop](https://github.com/Lalabot77/LalaRaceAssist/blob/abbbe9c18200f3cd6ff16b0c1b6e164b6c863c80/Docs/Internal/CORE_Task_014_Laptop_Verification.md). Desktop reported all 44 indexed entries. Laptop R02 test copies were removed after use, original archive retained. R05 transferred to desktop for testing. A question mark means unverified, including family byte totals (payload, index and metadata). No duplicates or deletion candidates established yet. Preserve historical and short unique cases.

Update changed rows after discovery or owner sync. Retain source and observation date, missing companions, telemetry channels and gaps, regression purpose and duplicate or proposed deletion rationale. Join by recording ID to [capabilities](Programme_Consolidation_012/12_Recording_Capabilities.md). Sampled states are leads only. Keep detailed manifests private. The owner synchronises manually. Never automatically delete.

| File | Car / track | Seconds | Sessions | States | Classes | Candidate test | Desktop | Laptop | Bytes D/L |
|---|---|---:|---|---|---:|---|---|---|---|
| 20241114_221942.telemetry.json | McLaren 720S GT3 EVO / watkinsglen 2021 fullcourse | 463 | Race | 3 4 | 1 | pit road | present | ? | ? / ? |
| 20241115_174404.telemetry.json | McLaren 720S GT3 EVO / watkinsglen 2021 fullcourse | 504 | Race | 1 2 3 4 | 1 | pit road, service | present | ? | ? / ? |
| 20241124_004444.telemetry.json | McLaren 720S GT3 EVO / watkinsglen 2021 fullcourse | 146 | Race | 1 3 4 | 1 | pit road | present | ? | ? / ? |
| 20241203_211322.telemetry.json | Ferrari 296 GT3 / spa 2024 up | 6093 | Race / Practice / Lone Qualify | 1 2 3 4 5 6 | 1 | session changes, finish candidate, pit road, service | present | ? | ? / ? |
| 20241227_230039.telemetry.json | BMW M2 CS Racing / virginia 2022 north | 6057 | Practice / Lone Qualify / Race | 1 2 3 4 5 6 | 1 | session changes, finish candidate, pit road, service. Starts at Sebring, then Virginia around 4068 s. | present | ? | ? / ? |
| 20250119_134620.telemetry.json | McLaren 720S GT3 EVO / daytona 2011 road | 3807 | Practice / Lone Qualify / Race | 1 3 4 5 6 | 3 | session changes, multiclass, finish candidate, pit road, service. Older Daytona entry reference. | present | ? | ? / ? |
| 20250205_222725.telemetry.json | McLaren 720S GT3 EVO / roadamerica full | 4141 | Race / Offline Testing | 1 2 3 4 5 6 | 1 | session changes, finish candidate, pit road, service. Starts at Road Atlanta, then Road America around 3007 s. | present | ? | ? / ? |
| 20250529_193726.telemetry.json | Porsche 911 GT3 Cup (992) / Watkins Glen Classic | 31,244 frames | Race restarts | 1 2 4 | 1 | Standing starts and rejoins. Index timestamps −1, use alternate timing. Deliberate launch and off-track tests. Early discontinuities expected. | present | ? | ? / ? |
| 20250602_223556.telemetry.json | Dallara F312 F3 / sebring international | 243 | Offline Testing | 4 | 1 | pit road. Dedicated F3 standing starts. Manual prime outside pits. | present | ? | ? / ? |
| 20250723_233929.telemetry.json | Ferrari 296 GT3 / roadamerica full | 395 | Race | 1 2 3 4 | 1 | pit road | present | ? | ? / ? |
| 20250723_234847.telemetry.json | Ferrari 296 GT3 / roadamerica full | 441 | Race | 3 4 | 1 | pit road | present | ? | ? / ? |
| 20250728_221037.telemetry.json | McLaren 720S GT3 EVO / misano gp | 2632 | Practice / Lone Qualify / Race | 1 2 3 4 5 6 | 1 | session changes, finish candidate, pit road | present | ? | ? / ? |
| 20250825_210222.telemetry.json | McLaren 720S GT3 EVO / zandvoort 2023 gp | 4643 | Practice / Lone Qualify / Race | 1 2 3 4 5 6 | 1 | session changes, finish candidate, pit road, service. Starts at Silverstone, then Zandvoort around 3802 s. | present | ? | ? / ? |
| 20250908_204522.telemetry.json | McLaren 720S GT3 EVO / zandvoort 2023 gp | 1260 | Race | 1 2 4 5 6 | 1 | finish candidate, pit road | present | ? | ? / ? |
| 20250910_213646.telemetry.json | McLaren 720S GT3 EVO / hungaroring | 2022 | Offline Testing | 4 | 1 | pit road | present | ? | ? / ? |
| 20251124_214759.telemetry.json | McLaren 720S GT3 EVO / zolder gp | 2130 | Practice / Lone Qualify / Race | 1 2 3 4 5 6 | 1 | session changes, finish candidate, pit road | present | ? | ? / ? |
| 20251202_221329.telemetry.json | McLaren 720S GT3 EVO / mugello gp | 2864 | Race | 1 3 4 5 6 | 1 | finish candidate, pit road, service | present | ? | ? / ? |
| 20260117_152731.telemetry.json | Porsche 963 GTP / daytona 2011 road | 2690 | Race | 4 | 3 | multiclass, pit road, service, Early Stint. Newer Daytona entry reference. | present | ? | ? / ? |
| 20260117_205753.telemetry.json | Porsche 963 GTP / daytona 2011 road | 1622 | Race | 4 | 3 | multiclass, As Spotter | present | ? | ? / ? |
| 20260120_215234.telemetry.json | McLaren 720S GT3 EVO / algarve gp | 1486 | Race | 4 5 6 | 1 | finish candidate, wet, 2nd half of wet race | present | missing | ? / ? |
| 20260122_144613.telemetry.json | McLaren 720S GT3 EVO / algarve gp | 1749 | Race | 1 2 3 4 5 | 1 | finish candidate, wet, pit road, service, dry to wet at start | present | present | ? / ? |
| 20260202_205836.telemetry.json | McLaren 720S GT3 EVO / monza full | 926 | Race | 1 3 4 | 1 | pit road | present | ? | ? / ? |
| 20260203_202418.telemetry.json | McLaren 720S GT3 EVO / monza combinedchicanes | 299 | Open Qualify | 4 | 1 | pit road, Open Qualify | present | ? | ? / ? |
| 20260205_003643.telemetry.json | McLaren 720S GT3 EVO / monza full | 1118 | Open Qualify | 4 | 1 | pit road, service | present | ? | ? / ? |
| 20260209_215340.telemetry.json | McLaren 720S GT3 EVO / virginia 2022 full | 32 | Warmup | 4 | 1 | pit road | present | ? | ? / ? |
| 20260209_234300.telemetry.json | McLaren 720S GT3 EVO / virginia 2022 full | 818 | Warmup | 4 | 1 | pit road | present | ? | ? / ? |
| 20260210_145602.telemetry.json | McLaren 720S GT3 EVO / monza full | 760 | Race | 2 3 4 | 1 | pit road | present | ? | ? / ? |
| 20260214_174111.telemetry.json | McLaren 720S GT3 EVO / bathurst | 1277 | Race | 3 4 | 1 | pace / shifts | present | ? | ? / ? |
| 20260217_075148.telemetry.json | McLaren 720S GT3 EVO / indianapolis ovalindypit | 819 | Offline Testing | 4 | 1 | Accels Full and Individual | present | ? | ? / ? |
| 20260228_121626.telemetry.json | McLaren 720S GT3 EVO / monza gpsecondchicane | 530 | Offline Testing | 4 | 1 | Monza Accels | present | ? | ? / ? |
| 20260228_130755.telemetry.json | McLaren 720S GT3 EVO / monza gpsecondchicane | 823 | Offline Testing | 4 | 1 | Different RPM Shifts | present | ? | ? / ? |
| 20260312_203911.telemetry.json | McLaren 720S GT3 EVO / imola gp | 4062 | Race | 1 2 3 4 5 6 | 1 | finish candidate, pit road, service, SRi Full Race. League race. Requires verified event roster for league tests. | present | present | ? / ? |
| 20260421_223458.telemetry.json | Porsche 911 GT3 R (992) / fuji gp | 42 | Race | 1 3 | 1 | wet | present | ? | ? / ? |
| 20260421_224249.telemetry.json | Porsche 911 GT3 R (992) / fuji gp | 66 | Race | 1 2 3 | 1 | wet | present | ? | ? / ? |
| 20260512_200156.telemetry.json | Porsche 911 GT3 R (992) / suzuka grandprix | 4357 | Open Qualify / Race | 1 2 3 4 5 6 | 1 | session changes, finish candidate, pit road, service | present | ? | ? / ? |
| 20260519_221649.telemetry.json | Porsche 911 GT3 R (992) / magnycours gp | 2318 | Practice / Lone Qualify / Race | 1 2 3 4 5 6 | 1 | session changes, finish candidate, pit road | present | ? | ? / ? |
| 20260602_200359.telemetry.json | Porsche 911 GT3 R (992) / donington gp | 4181 | Warmup / Race | 1 3 4 5 6 | 1 | session changes, finish candidate, pit road, service | present | ? | ? / ? |
| 20260611_204604.telemetry.json | Porsche 911 GT3 R (992) / sebring international | 2574 | Race | 3 4 | 1 | pace / shifts | present | ? | ? / ? |
| 20260616_133857.telemetry.json | McLaren 720S GT3 EVO / spielberg gp | 158 | Offline Testing | 4 | 1 | pit road, Pit Entries | present | ? | ? / ? |
| 20261004_194419.telemetry.json | Caterham 420R / zandvoort 2023 gp | 1387 | Race | 1 4 5 6 | 1 | finish candidate, wet | present | ? | ? / ? |
| 20261005_101106.telemetry.json | Caterham 420R / zandvoort 2023 gp | 1845 | Practice / Lone Qualify / Race | 1 4 5 6 | 1 | session changes, finish candidate, pit road, service | present | archive only | ? / ? |
| 20261005_104221.telemetry.json | Caterham 420R / zandvoort 2023 gp | 1409 | Race | 1 4 5 6 | 1 | finish candidate, pit road | present | present | ? / ? |
| 20261202_215623.telemetry.json | Dallara P217 LMP2 / daytona 2011 road | 6133 | Practice / Lone Qualify / Race / Offline Testing | 1 2 3 4 5 6 | 1 | session changes, finish candidate, pit road, service. Starts at Suzuka. Daytona offline segment around 4131 s. | present | ? | ? / ? |
| 20261209_002845.telemetry.json | Dallara P217 LMP2 / daytona 2011 road | 4907 | Race | 4 | 3 | multiclass, pit road, service. Simulated 24-hour excerpt. Check marker history below. | present | ? | ? / ? |

The car and track column generally follows the library label. Some recordings span multiple circuits. The approximate changes above come from sampled session data. Confirm the active driver, circuit and session before scoring. Desktop coverage does not imply laptop availability. Check October Caterham and both December Daytona files first.

## Repeatable checks

| Recording stem | Playback window in seconds | Check and evidence |
|---|---|---|
| 20261005_104221 | 0–60 at 1×, then to 1286 | Standing start, profile to learned burn, green zero delta, 12 laps, no service, finish latch. Exclude cooldown lap 13. |
| 20260312_203911 | 0–135, 500–1000, 2450–2680 at 1×, finish around 3770 | Capture both forecasts, pit service and first crossing after checkered. Compare fuel by mass balance. |
| 20261209_002845 | 0–550, 890–1125 at 1× | Multiclass and source transitions, pit service with four tyres, locked candidate, debrief and H2H snapshot. |
| 20260122_144613 | 0–170, 490–580 at 1×, then through 1715 | Surface change, compound switch, separate wet and dry learning. |
| 20250529_193726 | Replay Manager bottom, 01/01/01, 0:00. Select Ignore record timestamps, 1× | Confirm AutoPrimed, Logging, Completed and Idle around frames 1,680 and 5,880. Inspect RejoinAlertReasonName near 19,800–24,600. Restore normal timing after this file. Use Caterham as timing control. |
| 20250602_223556 | 25–65, 100–153 and 158–205 at 1× | Dedicated Sebring manual launch trials. Start in neutral plugin state, prime while stopped outside pits, inspect clutch/RPM, transitions, logging, completion or abort, then reset. |
| 20260312_203911 | Same race first with League disabled, then enabled with validated CSV | Compare matched members, effective leader and class rank before and after the lap 23 stop. Check finish and native fallbacks. |
| 20250119_134620 and 20260117_152731 | 2335–2430 and 2565–2680 respectively at 1× | Cross-check older vs newer Daytona pit flags and marker sets before interpreting the December event. |
| 20261005_101106 | Practice to lone qualifying to race | Check session resets, neutral sources and cleared timers. |
| 20260228_130755 | Through the gear changes | Observe active stack and RPM targets. Keep learning and user audio preferences unchanged. |
| 20260616_133857 | 0–158 at 1× | Check entry-line wrapping, limiter and repeated pit approach. |

Use local copies or an existing SimHub library. Close any external reader before opening a recording in SimHub. Keep the 1× player running continuously across each timing edge, including the next crossing for the pit debrief. See [runtime procedure](SimHub_Replay_Testing.md) and [observations](Overnight_Review_2026-12-14.md).

## Recording notes and evidence limits

**Watkins Glen Classic.** The owner deliberately staged launches and off-track tests. Early discontinuities, stops and unusual manoeuvres are expected. Evaluate start states, off-track detection and Rejoin Assist rather than race pace, continuity or normal driving. The alternate playback clock is useful for sequence only.

**Sebring International.** The 243.082 s file from 2 June 2025 is the Dallara F312 F3, TrackID 95. Metadata and recorded session data agree. This is Offline Testing in state 4, distinct from the 2026 McLaren race. Sampling telemetry every 0.25 s found seven full-throttle departures outside pits near 40, 57, 114, 140, 168, 185 and 198 s. Stationary RPM was roughly 7200–7300 and the clutch channel rose from zero. The 140 s attempt used gear 2, the others gear 1. The departure near 13 s was on pit road. Check the pit inhibit separately. Use the LaunchMode action while stopped for manual trials. AutoPrimed requires race start conditions. These are offline observations, with plugin response still to test. See [Launch Mode](../Subsystems/Standing_Start_Assist/Launch_Mode.md).

**Imola.** The owner confirmed a league event. The desktop CSV configured at closeout had 60 distinct IDs with parseable ranks. Of 45 positive non-pace, non-spectator driver IDs sampled around 120 s, 23 overlapped across two CSV labels. This is an offline intersection only. Obtain the actual race roster and enabled class definitions separately. Repoint the path on the laptop, reload, disable manual override and isolate CSV-only resolution before suffix fallback. Validate against an independent class list, including unmatched drivers. Compare LeagueClass.Player.Source, Car.Player.PositionInClass, Opp, H2HRace, H2HTrack, PitExit and RaceFinish outputs. Verify physical targets remain spatial. The earlier Imola run used League off. See [League Class](../Subsystems/Race_Awareness/League_Class_System.md).

### Daytona marker investigation

The user recalls a historical pit line change. Raw iRacing OnPitRoad transitions bracketed below use LapDistPct immediately before and after selected edges. They do not directly measure painted lines or the exact SimHub update. All listed Daytona segments report track 192, daytona 2011 road, Road Course. The desktop locked pair and embedded seed for that key are approximately 0.958495 and 0.098544, dated 14 January 2026. The store date does not date a circuit change.

| Recording stem | Simulator build / length | Selected evidence in recording seconds |
|---|---|---|
| 20250119_134620 | 2025.01.08.01 / 5.69 km | Older entry at 2359.33, 0.965974 → 0.966120. Exit at 2409.56, 0.098362 → 0.098513. Second entry near 0.966122. |
| 20260117_152731 | 2026.01.02.01 / 5.6873 km | Newer entry at 2590.99, 0.958515 → 0.958574. Exit position sampled zero, unusable. |
| 20260117_205753 | 2026.01.02.01 / 5.6873 km | Spotter recording. No usable player edge established. |
| 20261202_215623 | 2026.11.02.01 / 5.6873 km | Use only the Daytona segment. Moving exit at 4294.6, 0.098507 → 0.098538. Exclude spawn and reset transitions. |
| 20261209_002845 | 2026.12.08.01 / 5.6873 km | Entry at 914.79, 0.958550 → 0.958616. Exit at 1009.61, 0.098513 → 0.098589. Another entry at 2456.84 near 0.958657. |

An entry shift of roughly 0.0075 lap (43 m) is plausible between the sampled 2025 and 2026 builds. No comparable exit shift is established. Exact change date and causal link to the reported wrap remain unknown. The December edge is close to the seed, so historical mismatch alone cannot explain the event. Before proposing code, confirm build and layout, both reference locations, session length, stored marker key, locks, profile and live flag timing. Compare matching contemporary data at 1× with signed distance, line-crossing tick, END and any reactivation. Use Imola and Algarve as controls. Preserve originals and isolate historical baselines. See [Track Markers](../Subsystems/Pit_System/Track_Markers.md).


## Proposed audit

CORE 017 is allocated. Issue separately when scheduled. See the [recording request procedure](SimHub_Replay_Testing.md#recording-requests) for genuine coverage gaps.

~~~text
TASK 017 — CORE — Replay Library Audit

PLANNED · Desktop Windows · New Codex conversation · Return to Lala Dev Control Centre under #881.

Read AGENTS.md, Docs/Project_Index.md, contract, guardrails, RepoStatus, development log, #881 and current programme decisions. Confirm CORE 017 in the register. Use the desktop read-only permissions in the local handover. Use an independent clean worktree from latest origin/main and one documentation branch and PR. Follow standing authority and checkpoint rules.

Read Docs/Internal/Replay_Matrix_2026-12-14.md, SimHub_Replay_Testing.md, recording_capabilities.csv and CORE 013 #990 / 014 #989 inventories and private manifests first. Compare the 44 indexed entries and any extras with read-only desktop metadata. Reuse verified identities. Request laptop access only for specific unresolved fields after exhausting records. Continue other checks if unavailable.

Update that inventory and machine register. For each host record identity, companions, duration, family bytes, track/layout, car, session, telemetry coverage and gaps, test purpose, provenance and availability. Separate unknowns, archives and missing files. Check R02 and R05 explicitly. Identify duplicates using existing hashes or targeted comparisons, preserve unique short and historical cases and justify any deletion recommendations. Provide a manual owner sync list and precise safe recording requests for uncovered criteria.

No deletion, sync, copying recordings, deployment, playback or product edits. Keep raw files and paths private. Verify counts by host against source records, unique IDs, sizes, exceptions, links and docs-only diff. Report all four verification levels, limitations, branch/PR/commit, decisions, next action and archive advice. Update #881. No merge.

End every progress report, review request and return with the following separate line after any archive advice. Put the entire task return in one copyable text block with the destination as its final content line.

RETURN TO: Lala Dev Control Centre
~~~
