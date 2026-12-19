# iRacing replay regression library

**TASK 017 — CORE — Replay Library Audit** · 19 December 2026 · [Programme](Programme_Consolidation_012/Programme_Status.md) · [Synchronisation evidence](#synchronisation-evidence) · [Coverage](#coverage-and-open-evidence) · [Deferred recording requests](#recording-requests)

## Host inventory

**Both machines have the same 44 complete recording IDs.** The Control Centre accepted TASK 017B on 19 December 2026. No families are missing, incomplete or unverified. No further transfer is needed in either direction.

| Installed library | Families | Core files | Bookmarks | Files | Bytes |
|---|---:|---:|---:|---:|---:|
| UKSIM desktop | 44 | 132 | 6 | 138 | 122,366,570,646 |
| Laptop | 44 | 132 | 9 | 141 | 122,366,571,064 |

The 418 extra bytes on the laptop are retained annotation and metadata differences. The [reconciliation](#synchronisation-evidence) accounts for each difference. Archive, secondary and campaign copies are outside these totals. No additional unique iRacing IDs were found in the surveyed sets.

**Sources.** The 14 December survey supplied labels, sessions, states and class counts at 15 s intervals. [CORE 013](Programme_Consolidation_012/16_Desktop_Acceptance_013.md#recording-qualification) and [CORE 014](CORE_Task_014_Laptop_Verification.md#local-recordings-at-preflight) are retained through #999. TASK 017A inventoried the laptop and TASK 017B verified its final installation. These supersede CORE 014 for availability. UKSIM inspection on 19 December matched all payload lengths to the private CORE 013 inventory and all IDs to the [planning CSV](Programme_Consolidation_012/recording_capabilities.csv). Its historical UNVERIFIED values, owner report and discovery template are not additional files. R06 resolves the individual Daytona lead.

**Reading the table**

- ID starts with recording date YYYYMMDD. Time suffix identifies the family, not an exact session start. Installed bytes include `.telemetry.json`, `.telemetry.jsonidx`, `.telemetry.json.metadata` and, for B rows, `.telemetry.json.bm` bookmarks. Every primary family has all three core files. Laptop suffixes identify the 27 complete families already present (017A), the 16 imported core sets (USB) and the local recovery (R02). Desktop extra copies use S for secondary loose, T for test evidence, Z for packaged and C for resource copy. See [copy evidence](#copies-and-retention).
- Time is rounded index seconds unless marked in frames. Race settings are sampled raw limits in seconds and laps (L), S for standing and R for StandingStart=0. Confirm formation and active limit independently. Numbers can span different sessions. Only the January 2026 Daytona pair sampled team mode. States 4/5/6 indicate running/checkered/cooldown. States combine the original survey with CORE 017 samples. Next are maximum declared class count and sampled positive PlayerCarClass IDs. ? means unverified or no positive sample. Do not infer identity from the model.
- Conditions show TrackWetness codes (0 unknown, 1 dry, higher codes increasing wetness), + for positive Precipitation, then observed nonnegative PlayerTrackSurfaceMaterial codes. Missing samples, a zero class or a roster dropout do not establish absence. Use the actual segment for scoring.
- Read-only index checks found increasing in-bounds offsets and nondecreasing clocks. Watkins Classic has unusable constant −1 time and default date metadata. Gaps shown are the largest index jumps over one second per file, with approximate start offsets. Smaller gaps still matter near boundaries.
- In 4,742 samples (roughly every 20 s, every second for short clips, every 300 frames for the bad clock, plus endpoints), all 44 exposed SessionFlags, remaining time and laps, lap, fuel, road/stall, service status and requests, repair time, player surface/material, wetness, precipitation, indexed distances, player/camera indices, RPM and gear. The literal telemetry key IsSpectating was absent throughout. Validate authority via roster, role and seat evidence. A populated field can still be invalid. Additional directed samples below are scouting only.

| ID | Car / track | Time | Sessions and race limits | States · classes · IDs | Wetness · materials | Retention and test purpose | Desktop bytes | Laptop bytes · source | Desktop copies |
|---|---|---:|---|---|---|---|---:|---|---|
| 20241114_221942 | McLaren 720S GT3 EVO / watkinsglen 2021 fullcourse | 463 | Race 1800s R | 3 4 · 1 · ? | 1 · 1 | REVIEW First Watkins rolling/pit baseline. Later clips add stops but start position differs | 821094763 | 821094763 · 017A | S C |
| 20241115_174404 | McLaren 720S GT3 EVO / watkinsglen 2021 fullcourse | 504 | Race 1800s R | 1 2 3 4 · 1 · ? | 1 · 1/9/14/5/15 | KEEP Bookmarked box entry and exit, long stall, ~59 L net rise and varied materials | 995402796 B | 995402796 B · 017A | S |
| 20241124_004444 | McLaren 720S GT3 EVO / watkinsglen 2021 fullcourse | 146 | Race 1800s R | 1 2 3 4 · 1 · ? | 1 · 1/5 | KEEP Short rolling grid, stall at 100–105 s with changing requests and no net fill | 235235002 | 235235002 · 017A | S |
| 20241203_211322 | Ferrari 296 GT3 / spa 2024 up | 6093 | Race / Practice / Lone Qualify 2400s/1200s R | 1 2 3 4 5 6 · 1 · 2708 | 0/1 · 1/9/11/24 | KEEP McLaren 720S GT3 EVO → Ferrari. Two Spa race limits and a pit bookmark. Check repeated session reset (gap 202.34 s near 2903 s) | 9481701707 B | 9481701707 B · 017A | S |
| 20241227_230039 | BMW M2 CS Racing / virginia 2022 north | 6057 | Practice / Lone Qualify / Race 2700s/720s R/S | 1 2 3 4 5 6 · 1 · 100/4073 | 0/1 · 5/3/1/16/15/13 | KEEP Corvette C8.R at Sebring International → BMW at Virginia near 4068 s. Populated Engineer reset control (gap 212.15 s near 3847 s) | 11115222817 | 11115222817 · 017A | S T |
| 20250119_134620 | McLaren 720S GT3 EVO / daytona 2011 road | 3807 | Practice / Lone Qualify / Race 2700s R | 1 3 4 5 6 · 3 · 4011 | 0/1 · 2/3/1/9/5/12 | KEEP Historic Daytona marker, partial fill, repair demand and lapped multiclass finish lead (gap 84.08 s near 5 s) | 7163043124 B | 7163043124 B · 017A | S |
| 20250205_222725 | McLaren 720S GT3 EVO / roadamerica full | 4141 | Race / Offline Testing 1200s R | 1 2 3 4 5 6 · 1 · 2708 | 1 · 1/9 | KEEP Road Atlanta Full → Road America near 3007 s. Long gap and race to offline recovery (gap 1271.35 s near 1705 s) | 5142818659 | 5142818659 · 017A | S |
| 20250529_193726 | Porsche 911 GT3 Cup (992) / Watkins Glen Classic | 31,244 frames | Race restarts 23L/86400s S | 1 2 4 · 1 · ? | 1 · 5/1/4/9/14/15 | KEEP Owner launch and Rejoin tests. Sequence only, invalid clock | 692998292 | 692998292 · USB | — |
| 20250602_223556 | Dallara F312 F3 / sebring international | 243 | Offline Testing | 4 · 1 · ? | 1 · 5/3 | KEEP F3 manual starts and pit inhibit | 231038472 | 231038472 · 017A | S |
| 20250723_233929 | Ferrari 296 GT3 / roadamerica full | 395 | Race 1200s R | 1 2 3 4 · 1 · ? | 1 · 1/24/15/16/11 | KEEP Surface changes and stall → re-grid near 325 s | 577808493 | 577808493 · 017A | S |
| 20250723_234847 | Ferrari 296 GT3 / roadamerica full | 441 | Race 1200s R | 3 4 · 1 · ? | 1 · 1/11/15/16 | KEEP Formation transit then long stationary dwell and rejoin | 657742168 | 657742168 · 017A | S |
| 20250728_221037 | McLaren 720S GT3 EVO / misano gp | 2632 | Practice / Lone Qualify / Race 1200s R | 1 2 3 4 5 6 · 1 · 2708 | 0/1 · 1/11/9 | KEEP Misano session reset through timed finish (gap 50.7 s near 366 s) | 3352272524 | 3352272524 · 017A | S |
| 20250825_210222 | McLaren 720S GT3 EVO / zandvoort 2023 gp | 4643 | Practice / Lone Qualify / Race 2400s/900s R/S | 1 2 3 4 5 6 · 1 · 2708 | 0/1 · 1/11/9/5/16/24 | KEEP Silverstone 2019 GP (Mercedes-AMG GT3 2020 and McLaren slots) → Zandvoort near 3802 s. Rolling and standing configurations (gap 311.92 s near 3475 s) | 6534194324 | 6534194324 · 017A | S |
| 20250908_204522 | McLaren 720S GT3 EVO / zandvoort 2023 gp | 1260 | Race 900s S | 1 2 4 5 6 · 1 · ? | 1 · 1/15 | KEEP Short finish scout and pit bookmark | 1883259154 B | 1883259154 B · 017A | S |
| 20250910_213646 | McLaren 720S GT3 EVO / hungaroring | 2022 | Offline Testing | 4 · 1 · ? | 1 · 5/1/11 | REVIEW Hungaroring testing with a large gap. Confirm whether intended as recovery or pit test (gap 532.1 s near 1378 s) | 1763582952 | 1763582952 · 017A | S |
| 20251124_214759 | McLaren 720S GT3 EVO / zolder gp | 2130 | Practice / Lone Qualify / Race 1200s R | 1 2 3 4 5 6 · 1 · 4091 | 1 · 1/9 | KEEP Zolder green and finish after session changes | 3103591711 | 3103591711 · 017A | S |
| 20251202_221329 | McLaren 720S GT3 EVO / mugello gp | 2864 | Race 2400s R | 1 3 4 5 6 · 1 · 4091 | 1 · 1/11/9 | KEEP Mugello race finish and pit service scout | 4004195711 | 4004195711 · 017A | S |
| 20260117_152731 | Porsche 963 GTP / daytona 2011 road | 2690 | Race 86400s R team | 4 · 3 · 4029 | 1 · 2/1/6/9/5/3 | KEEP Team Drive, seat loss and relief, traffic comparison (gap 1.8 s near 2618 s) | 5157708794 | 5157708794 · 017A | S T |
| 20260117_205753 | Porsche 963 GTP / daytona 2011 road | 1622 | Race 86400s R team | 4 · 3 · 4029 | 1 · 2/11/9 | KEEP Team Spot, camera vs owned slot (gap 1.74 s near 1469 s) | 3038399974 | 3038399974 · 017A | S T |
| 20260120_215234 | McLaren 720S GT3 EVO / algarve gp | 1486 | Race 3600s R | 4 5 6 · 1 · 4091 | 5 + · 1 | KEEP R05 Late wet attach, partial burn and finish-panel timing (gap 1.02 s near 1226 s) | 2112490038 | 2112490038 · USB | T |
| 20260122_144613 | McLaren 720S GT3 EVO / algarve gp | 1749 | Race 1500s R | 1 2 3 4 5 · 1 · ? | 1/2/3/4/5/6 + · 1/9 | KEEP R04 Dry → wet, fuel plus tyres, one visit | 2178083373 B | 2178083373 B · 017A | S |
| 20260202_205836 | McLaren 720S GT3 EVO / monza full | 926 | Race 1500s R | 1 3 4 · 1 · ? | 1 · 1/5/9/16 | KEEP Secondary incident and pit bookmark. Preserve recovery sequence | 1363812683 | 1363812796 B · 017A | S |
| 20260203_202418 | McLaren 720S GT3 EVO / monza combinedchicanes | 299 | Open Qualify | 4 · 1 · 4091 | 1 · 5/1 | KEEP Combined chicanes qualifying and pit inhibit | 468881282 | 468881282 · USB | — |
| 20260205_003643 | McLaren 720S GT3 EVO / monza full | 1118 | Open Qualify | 4 · 1 · ? | 1 · 5/1/11/16 | KEEP AI qualifying per secondary label. Optional repair demand at end (gap 1.21 s near 9 s) | 1659729934 | 1659729955 · 017A | S |
| 20260209_215340 | McLaren 720S GT3 EVO / virginia 2022 full | 32 | Warmup | 4 · 1 · ? | 1 · 1/15 | KEEP 32 s stall to road to off-track surface | 37992939 | 37992939 · USB | — |
| 20260209_234300 | McLaren 720S GT3 EVO / virginia 2022 full | 818 | Warmup | 4 · 1 · ? | 1 · 1/15 | KEEP Longer Virginia warmup and off-track material comparison | 1018615395 | 1018615395 · USB | — |
| 20260210_145602 | McLaren 720S GT3 EVO / monza full | 760 | Race 1500s R | 2 3 4 · 1 · ? | 1 · 1/11/5 | REVIEW Monza formation and pit scout. Check unique start purpose | 1029291279 | 1029291279 · USB | — |
| 20260214_174111 | McLaren 720S GT3 EVO / bathurst | 1277 | Race 1500s R | 3 4 · 1 · ? | 1 · 1/9/15 | KEEP Bathurst rolling start, shifts and surface transition | 1978095502 | 1978095502 · USB | — |
| 20260217_075148 | McLaren 720S GT3 EVO / indianapolis ovalindypit | 819 | Offline Testing | 4 · 1 · ? | 1 · 1 | KEEP Individual acceleration runs and preserved bookmark | 805239650 | 805239750 B · USB | — |
| 20260228_121626 | McLaren 720S GT3 EVO / monza gpsecondchicane | 530 | Offline Testing | 4 · 1 · ? | 1 · 1 | KEEP Monza acceleration baseline | 530432736 | 530432736 · USB | Z |
| 20260228_130755 | McLaren 720S GT3 EVO / monza gpsecondchicane | 823 | Offline Testing | 4 · 1 · ? | 1 · 1/24 | KEEP Different RPM shifts against acceleration baseline | 828377291 | 828377291 · USB | Z |
| 20260312_203911 | McLaren 720S GT3 EVO / imola gp | 4062 | Race 3600s R | 1 2 3 4 5 6 · 1 · 4091 | 1 · 1/4/9/11/5/15 | KEEP R03 League, fuel-only stop and finish. Independent roster needed (gap 8.78 s near 4044 s) | 7379808866 B | 7379808865 B · 017A | S |
| 20260421_223458 | Porsche 911 GT3 R (992) / fuji gp | 42 | Race 18000s R | 1 2 3 · 1 · ? | 0/5 + · 1 | REVIEW Stationary wet grid, compare shorter pre-start and data arrival against next | 54794908 | 54794908 · USB | — |
| 20260421_224249 | Porsche 911 GT3 R (992) / fuji gp | 66 | Race 18000s R | 1 2 3 · 1 · ? | 5 + · 1 | KEEP Longer stationary wet grid control before racing | 59881051 | 59881051 · USB | — |
| 20260512_200156 | Porsche 911 GT3 R (992) / suzuka grandprix | 4357 | Open Qualify / Race 3600s R | 1 2 3 4 5 6 · 1 · 4091 | 1 · 1/27/5/9/11 | KEEP Suzuka qualifying to race, fuel rise and cooldown pit | 5488366810 | 5488366995 B · 017A | S Z |
| 20260519_221649 | Porsche 911 GT3 R (992) / magnycours gp | 2318 | Practice / Lone Qualify / Race 1200s R | 1 2 3 4 5 6 · 1 · 4091 | 0/1 · 1/11/9 | KEEP Magny-Cours transitions and dry finish | 2714205309 | 2714205309 · USB | — |
| 20260602_200359 | Porsche 911 GT3 R (992) / donington gp | 4181 | Warmup / Race 60L/3600s R | 1 2 3 4 5 6 · 1 · 4091 | 0/1 · 5/1/9/11/16 | KEEP Warmup, dual limits and finish with time remaining | 4649749578 | 4649749578 · 017A | S Z |
| 20260611_204604 | Porsche 911 GT3 R (992) / sebring international | 2574 | Race 2400s R | 3 4 · 1 · ? | 1 · 5/3/1/9 | REVIEW Sebring rolling pace and shifts. No finish established (gap 2.95 s near 2524 s) | 3334074334 | 3334074334 · USB | — |
| 20260616_133857 | McLaren 720S GT3 EVO / spielberg gp | 158 | Offline Testing | 4 · 1 · ? | 1 · 1/9 | KEEP Six pit-road windows, last clipped. Entry prediction and false exit control | 132816794 | 132816794 · 017A | — |
| 20261004_194419 | Caterham 420R / zandvoort 2023 gp | 1387 | Race 1200s S | 1 4 5 6 · 1 · 4113 | 4/5 + · 1 | KEEP Wet Caterham finish comparison | 1717354281 | 1717354281 · 017A | — |
| 20261005_101106 | Caterham 420R / zandvoort 2023 gp | 1845 | Practice / Lone Qualify / Race 1200s S | 1 4 5 6 · 1 · 4113 | 0/1 · 1/11/9 | KEEP R02 Reset to grid only. Earlier checkered is qualifying (gap 23.52 s near 1227 s) | 1369669495 | 1369669495 · R02 | T |
| 20261005_104221 | Caterham 420R / zandvoort 2023 gp | 1409 | Race 1200s S | 1 2 4 5 6 · 1 · 4113 | 1 · 1/9 | KEEP R01 Standing grid, missing clock recovery and zero-stop finish | 1621712855 | 1621712855 · 017A | T |
| 20261202_215623 | Dallara P217 LMP2 / daytona 2011 road | 6133 | Practice / Lone Qualify / Race / Offline Testing 2400s R | 1 2 3 4 5 6 · 1 · 2708 | 0/1 · 1/5/11/9/3/2/16 | KEEP McLaren 720S GT3 EVO at Suzuka Grand Prix → Dallara at Daytona offline near 4131 s. Moving exit and reset (gap 360.55 s near 3751 s) | 6806708998 | 6806708998 · USB | Z |
| 20261209_002845 | Dallara P217 LMP2 / daytona 2011 road | 4907 | Race 86400s R | 4 · 3 · 2523 | 1 · 2/5/1/3 | KEEP R06 Solo full stint between stops, third open visit at EOF | 7075073828 | 7075073828 · USB | T |

## Copies and retention

**39 KEEP, 5 REVIEW, 0 DELETE CANDIDATE** among the 44 primaries. All payload lengths differ. No exact duplicates within that set. Review the five flagged purposes with the owner before treating any as superseded. Both stationary Fuji clips reach state 3 at different offsets (~26 vs ~17 s). Neither reaches racing. The Virginia warmup leaves the stall, reaches track and changes to surface 0 around 23 s. Preserve the paired Road America surface tests, Monza acceleration and RPM variants, F3 starts, old marker references and all annotated assets.

| Extra set | Count and bytes on desktop | Decision and evidence |
|---|---|---|
| T | 7 families · 31,490,277,801 | DUPLICATE at CORE 013 verification. Reused original and verified-copy manifests for the January team pair, December solo, Virginia multi-session, R01, R02 and R05. Retain campaign evidence. |
| S | 24 loose families plus one detached bookmark · 87,977,864,622 | DUPLICATE for 20241124_004444 by full byte comparison. REVIEW the other 23 as probable backups. All indices matched. Preserve annotation differences below. |
| C | One family plus one index and metadata pair · 821,827,060 | DUPLICATE for 20241114_221942 by full byte comparison. REVIEW detached 20241115_174404 companions. Primary is complete. |
| Z | Five .shreplay exports · 18,293,755,435 | REVIEW as portable copies. Archive directories match three core names and expanded lengths for both February Monza shift runs, May Suzuka, June Donington and December Suzuka/Daytona. No extraction or content equality claim. |

The nine duplicate instances above span nine IDs. Historical hash matches refer to staging time. For all 32 extra loose payloads we checked length and five 64 KiB windows (start, quarters and end) and compared full sidecars where present. Only the two directed comparisons above reread whole payloads. The two verified extra families together occupy 1,056,329,765 bytes. Their backup and sharing roles remain unresolved. **Recommended recovery is 0 bytes.** Retain all originals, archives, bookmarks and private evidence. No deletion is authorised.

S has a different Algarve R04 bookmark, an extra Monza 20260202_205836 incident bookmark, different Imola R03 bookmark and a standalone Indianapolis 20260217_075148 individual-runs bookmark. Its 20260205_003643 metadata identifies AI qualifying. Keep these variants separate. Do not overwrite them with the installed versions.

## Synchronisation evidence

- **TASK 017A** found 27 complete installed families, one local R02 recovery source, one Indianapolis bookmark without its core files and 15 absent families. No unique laptop family required transfer to the desktop.
- **[Desktop staging](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7872457226)** verified all 48 names and individual lengths twice. **TASK 017B** confirmed the 16 USB rows above, including R05 and Indianapolis. All 48 core files were present, totalling **29,547,152,832 bytes**. Each transferred core set matched the desktop family size. The Indianapolis bookmark was already on the laptop and is excluded from this transfer total.
- **R02** (`20261005_101106`) was restored locally from retained CORE 014 evidence. Payload 1,366,924,258 bytes, index 2,716,380 and metadata 28,857 total **1,369,669,495 bytes**. All three installed SHA-256 values matched the private manifest. The original archive was verified and preserved.
- **Accepted limitation.** The external drive was unavailable for the final laptop check. The laptop verification used filenames and family sizes, including separate R05 component sizes. It did not repeat the 48 individual comparisons against the drive. The Control Centre accepted this limitation. No further drive check, exhaustive hashing or playback is required for inventory acceptance. Runtime and release gates remain separate.

### Installed size differences

| Recording | Laptop minus desktop (bytes) | Retained difference |
|---|---:|---|
| 20260202_205836 | +113 | Monza bookmark |
| 20260205_003643 | +21 | Monza qualifying metadata |
| 20260217_075148 | +100 | Indianapolis bookmark now paired with its three imported files |
| 20260312_203911 | −1 | Imola bookmark, 93 bytes vs 94 |
| 20260512_200156 | +185 | Suzuka bookmark |
| **Total** | **+418** | All other installed family totals match |

All existing annotations were preserved. Equal sizes alone do not establish identical content. Do not replace variants to equalise byte counts.

**Maintenance.** On discovery or owner transfer, update the affected row with host, date, evidence, sizes, annotations and limits. Add new IDs once, link variants, update totals and the [machine register](Laptop_Development_Handover.md#machine-register). Keep raw identifiers beyond the stem, manifests and local paths private. Preserve previous observations when revising a status.

## Coverage and open evidence

[144 acceptance rows](Programme_Consolidation_012/acceptance_015.csv) · [Desktop queue](Programme_Consolidation_012/18_Decisions_015.md#desktop-only-verification-campaign) · [Strategy 018](Programme_Consolidation_012/21_Strategy_Desktop_015.md). Reuse inputs at their original scope. These are candidate windows in recording seconds. No acceptance verdict changes. Preserve all holds, repetitions, builds, continuous timestamped 1× timing and separate live gates.

| Programme checks | Existing inputs | Remaining need |
|---|---|---|
| Clock, T1, T4, Messages | R01 standing start has pre-green zero, −1 and recovery. R03/R04 rolling settings. R02 ends on the race grid after a qualifying checkered and a 23.5 s gap. Donington 20260602 has 60 laps and 3600 s, state 5 near 3957 with 41 completed and 19 remaining. Watkins Classic has 23 laps but no valid clock. | Request 1 for an active lap limit and continuous transition. Check Monitor decisions at invalid vs real expiry. Keep missing, conflict, first-lap expiry, NaN, exact thresholds, skipped zero and stale-token cases on controlled tests until qualified host evidence exists. |
| Finish, T2, T6, #886 | R01 lap 12 vs cooldown 13, R03/R04 matched zero and player line, R05 early display freeze. On 20250119 at ~3550 s state 5 shows player 24 vs indexed P1 28 completed. At ~3657 s state 6 shows 25 vs field maximum 29. Strong lapped multiclass lead. | Match official results and flags to overall, class and first eligible player crossing before scoring. Check delayed rank, P1 change, flag ordering, notification once and no cooldown duplicate. Collect missing reference with request 1. |
| R01–R06, T5, Shadow, #993 | R05 cold partial wet opening, R06 partial dry opening, R04 wet transition, R03 dry fuel and R01 no stops. Compare rolling burn, source recovery and E off/on. | Reuse for eligible complete laps vs rejected partials. Require paired plan, diagnostics and independent fuel balance. No repeat wet drive needed. |
| #919, #994–996, #992 | R03 one fuel-only visit, R04 one combined, R06 two completed visits and third open at wrap. R06 fuel ~2.2 → 75 L by 965 and 75 L again at 2500. Older Daytona ~6.9 → 45.5 L at 2365–2380, optional repair time falls 38 → 28 s. | R06 starts mid-race and cannot prove a positive Summary. Its long open stall has no observed long repair countdown. Use request 2 for consecutive departures in an eligible race and request 3 for genuine repair over 300 s. Retain tyre-only, cancelled, penalty-only, missed, aborted, fast/mandatory repair and finish-in-lane controls. |
| Empty box and transit | 20241124 stall ~100–105 has changing flags. 20250723_234847 has a formation transit and stationary stall ~236–324 with zero requests at 245 and 300, earlier flags nonzero. Spielberg has six lane windows, last clipped, no sampled stall. | None establishes deliberate deselection throughout or a served drive-through. Separate bare transit, penalty and departure. Require three departures and zero for the transit in request 2. Verify one publication/take per eligible cycle, trace PitStopIndex and Summary v2 column 17. |
| Pit predictions #888–890 | Spielberg approaches, Daytona marker pairs below, R03/R04 measured stops and R06 subsequent entry. | Match build, layout, locks, reference lines, signed distance, prediction and observed exit plus next line. Retain live timing checks. |
| Reset, T3, T4, Pause960/2470, Off, Perf, Profiles | R02, Virginia and venue switches, R06 open EOF, January Drive dropout. Reuse media for restart, seek, pause, switch and same-session recovery. | Protected future tests under both lock states, learning disabled and enabled. Check before first flush, no false writes or blocked metadata, closed-file diff, fresh outside-lane rearm and separate startup recovery. No new media for operator actions. Request 1 for next session. |
| Rejoin, surface, Launch and Shift | Watkins Classic and F3 below, Virginia short, Road America pair (surface 0 and 3 changes), Indianapolis and Monza variants. | Match material, surface, speed, alert reason and inhibit. Keep alternate-clock sequence separate from reaction timing. No staged incident needed. |
| Drive, Gap, Spot, Plan, Solo, Team, #915 | 20260117_152731 camera ~2616.5, seat loss ~2618.5, replacement ~2622, lane clears ~2665.5. Separate 205753 observer. R06 solo stint ~1010–2457. | Compare viewer vs team, authority and driver credit. Never splice the pair. Use request 4 only for missing continuous observer return. Keep supervised handover, commands, recovery and storage tests. |
| Traffic #904, Flags, Live, Touch, Soak | January Drive ~253–260, 272–289 and 432–472 for matched spacing, label overlap and smoothing. R06 sustained multiclass traffic. | Compare raw distance, ordering and displayed movement at matched scale. Retain owner spacing decision. No sampled negative temperatures in CORE 013. Retain that fixture and seek natural evidence if available. Physical, connected and 24 h uptime checks remain separate. |

## Recording requests

**Deferred by the owner.** Both P1 races and the P2 opportunities below remain on the recording list. None blocks inventory acceptance. Use the [owner recording procedure](SimHub_Replay_Testing.md#recording-requests). The owner drives. Use supported configurations and legal pit operation. If time is limited, prioritise the first race. If combining runs, use the second sequence in a longer lap-limited first race only where enough laps remain after service. Preserve the uninterrupted start and finish. Keep continuous SimHub timestamps, all sidecars and private results or service notes. Never stage damage, penalties, unsafe manoeuvres or a forced pass. In ranked racing only collect passive evidence from normal driving.

1. **P1 · Lap-limited finish and reset · about 20–25 minutes.** Dry private AI at Road America, McLaren 720S GT3 EVO, rolling start, 8 laps without a shorter time cap. Try 10 GT3s and 6 faster prototypes if supported. Start in the preceding session before grid, drive normally through formation, green, overall and class flags, player line and cooldown lap. Continue into the next session or re-grid if available. Save official results and any natural lead change or lapping. Expect valid lap progression without false timer expiry, one driver latch and clean reset (Clock, Finish, T1–T4). Do not repeat just to force traffic. Use the older Daytona scout first for lapped evidence.
2. **P1 · Pit counting · about 18–25 minutes.** Dry private AI race at Lime Rock Classic or a familiar short pit-equipped layout, same car, small matched GT3 field, roughly 12–15 laps with time for service. Start before grid with safe fuel and tank headroom. On successive safe laps stop fully in the assigned box with all work deselected, transit legally without stopping, request a small measured fuel-only top-up, then fill to capacity plus tyres. Continue through a full lap, finish, cooldown and results. Record selections before entry, stall, departures, fuel steps, tyre service and debrief. Expect three completed visits, no transit increment and one eligible Summary (#919, #994–996). Private testing without AI can cover the physical sequence only. Skip that fallback if race evidence is the objective.
3. **P2 · Opportunistic only · 10–15 minute window or longer.** At the next private or unranked endurance practice, e.g. Daytona Road in the McLaren, dry timed session, no AI needed, preserve a naturally required long repair or naturally assigned drive-through. Start before approach and run through genuine service or transit, exit and next lap. Retain the countdown and service selections. Distinguish continuous repair above 300 s from interruption and penalty transit from a visit (#995/#996). No dedicated damage or penalty run.
4. **P2 · Only with a willing teammate · about 10–15 minutes.** Private timed team practice, Daytona Road in the Porsche 963 or available shared car, dry, no AI. Start one lap before a normal swap. Record pit arrival, relief taking the seat, observation and camera changes, then a lawful return at a later stop and an out-lap. Expect camera independence, one owner per interval and recovery after reacquisition (Drive, Spot, Gap, Team). Keep live acceptance separate.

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
