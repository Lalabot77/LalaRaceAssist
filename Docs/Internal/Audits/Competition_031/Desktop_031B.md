# TASK 031B — CORE — Native Competition Classification Evidence

**30 December 2026 · Reserve laptop · Partial offline qualification · UKSIM pending**

[Tracker #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [031 decision](https://github.com/Lalabot77/LalaRaceAssist/blob/96021470a6237e06a45fc2380b7f3f008ca7e733/Docs/Internal/Audits/Competition_031/README.md) · [Desktop request](https://github.com/Lalabot77/LalaRaceAssist/blob/96021470a6237e06a45fc2380b7f3f008ca7e733/Docs/Internal/Audits/Competition_031/Qualification.md) · [030E observations](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/Docs/Internal/Racing_DEV_030E.md#supervised-observations)

## Decision

Keep **VERIFIED SINGLE CLASS disabled for live membership**. Zero can originate in iRacing before any SimHub conversion. A completed hosted competition can have one official scoring sequence with zero vehicle class IDs. The controls establish both facts. They do not identify the Lime Rock configuration or provide a live guarantee of the entry list.

The owner confirmed the primary recording, its index and metadata, matched IBT and 030C–E private material are on UKSIM only. [#1046](https://github.com/Lalabot77/LalaRaceAssist/pull/1046) reports no positive competitor identity and a positive noncompetitor despite one declared class and agreeing ranks. The supplied abbreviated revision was reconciled to the linked full draft head. The earlier solo session and the eleven-entry race must be checked separately. The 030C change to temporary event ownership did not relax the positive class gate. No local evidence establishes the race's raw token types, slot, AI mode, official result, displayed targets or measured gaps.

**Failure mechanism.** [Opponents](../../../../Opponents.cs#L1205-L1219) counts every represented competitor ID ≤0 as missing. With eleven such rows there are no qualifying native peers. The excluded pace car cannot supply identity. A current player score and spatial traffic can survive while the effective board, leader and comparisons disappear. The relevant engine matches #1046. A source with no positive grouping is a credible explanation for Lime Rock. Neither a simulator fault nor a conversion defect is demonstrated. [#1050](https://github.com/Lalabot77/LalaRaceAssist/issues/1050) remains independent with 031A.

## Controls and provenance

Inventoried 45 iRacing containers and 834 native file names. Screened recording starts, quartiles and ends for candidate sessions, then decoded every indexed frame of five selected races. One similar eleven-car recording was in Warmup. Checked the saved roster and season files for matching fields, track, grid and vehicle mix. No exact event and mode binding was established. SimHub build versions for these original recordings were unverified. A roster name or a saved `multiclassType` value alone is insufficient. Local snapshots and traces supplied no matched plugin output for the primary.

| Control and recorded simulator build | Evidence of competition | Declared classes / car types / starters | Driver rows after exclusion and distinct models | Last active-session result |
|---|---|---|---|---|
| A′ · Monza McLaren GT3 · 2026.02.02.02 | Local player plus 10 AI, both event IDs zero | 1 / 11 / 11 | 11 zero, 10 models | Provisional, one sequence |
| B · Road America GT3 / GTP · 2026.12.16.02 | Local player plus 17 AI, both event IDs zero, roster label present | 2 / 18 / 18 | 12 × 2708 and 6 × 4029, 17 models | Official, two sequences |
| C · Zandvoort · 2026.09.10.02 | Official online, positive event IDs, no AI | 1 / 2 / 32 | 26 × 4113, one model | Official, one sequence |
| D · Daytona · 2026.01.02.01 | Official online team race, positive event IDs, no AI | 3 / 17 / 60 | 33 × 4011, 14 × 4029, 12 × 2523, 11 models | Provisional, three sequences |
| E · Sebring · 2026.06.09.02 | Hosted, positive event and League IDs, unofficial event, no AI | 1 / 12 / 62 | 17 zero, seven models | Official result, one sequence |

A′ is a separate control. No matched disk file was found for B, C or E. E's event flag and session result status answer different questions. Its hosted League ID establishes no local League Class override. The last available results for all five controls contain exactly the filtered indices once each, overall positions 1…N, and class positions beginning at **0** in each sequence. Live scored positions start at **1**. No offset belongs on live arrays. A′ and E are consistent with one group across multiple vehicles. B shows that zero SessionID and SubSessionID can coexist with positive class IDs. E demonstrates the inverse.

## Native and mapped evidence

| Boundary | Observation | Limit |
|---|---|---|
| Native IBT | A′ and D have one disk session-info snapshot each. Version 2, 60 Hz. Int32 scalars for player index, class, overall and class position, SessionTick, SessionNum and state. Double SessionTime in seconds and bitfield flags. | Neither header provides CarIdx class, scores, progress or surface arrays, camera, replay flag or PlayerCarClassID. The disk update field is zero. No history of live session-info edits. |
| A′ before SimHub | Eleven unquoted integer `CarClassID: 0` tokens, one flagged pace row with ID 11. Binary PlayerCarClass is zero throughout 45,972 samples. | 44,963 recorded frames matched session number, tick, time within 10 µs, track, event context and full entry identity across 39 overlapping metadata revisions. 38,986 distinct matched ticks. All shared player class and rank values agreed. No exact match of the full metadata text. |
| D before SimHub | Native player class 4029 throughout 431,012 samples. All three positive groups present. 150,127 frame matches by session, tick and clock (138,996 distinct ticks). All shared player class and score values agree. The comparison found one unexplained discrepancy each in LapCompleted and LapDistPct. The 59 team entries and pace row agree by index, team, number, vehicle and class across all 824 recording revisions. | Team entry and active driver require separate checks. |
| Recording | `SessionDataRaw` holds session text and `SessionDataInfoUpdate` its counter. The telemetry dictionary carries numeric PlayerCarClass and tagged Int32 arrays for CarIdxClass, CarIdxPosition and CarIdxClassPosition. | Serialised inputs precede plugin lookup. The containers have no CLR call results, GameData outputs or rendered widgets. |
| Driver declarations | No DriverCarClassID, DriverCarClass or row CarClassName observed in the selected session text. Short names blank in A′ and B, populated in C and D, “Hosted All Cars” in E. No recorded PlayerCarClassID alias. | Names, model, colour, CarID, term “All Cars” and the single reported count carry no independent entry guarantee. |
| Mapped control C | [SimHub property catalogue](../../../../Resources/SimHub-property-catalog.json) matches C by both event keys, track, session, tick, time, metadata revision and player. All 19 compared telemetry fields (session number, tick, clock, state, flags, simulator replay, player and camera indices, three player class and score scalars, eight full class, scoring and progress arrays), 26 results and 27 roster identities including pace agree after normalization. | One 9.13.2 Replay observation. The recording's simulator replay flag is false at that tick. No verified Live mapping or matching zero-ID property dump. |
| Mapped types and GameData | 25 competitor class IDs are JSON strings, one an integer. All normalize to 4113. Nineteen class placeholders are explicit null. Position and PlayerLeaderboardPosition agree with the raw player scores. Class opponents count is 26, multiple classes and spectating false, CarClass a label. | GameData.PlayerClassPosition and the three optional class aliases above are absent in this catalogue. A matching count here does not qualify a denominator rule. |

[ReadInt](../../../../Opponents.cs) normalizes numeric and text zero to zero, retaining negative values. Null, missing keys, unsupported paths returning null, thrown lookups, bad text and overflow can all end at Int32.MinValue. That value can itself be an input. False and small fractions can convert to zero. Preserve key existence, lookup outcome, raw kind, array bounds and conversion separately. The controls show real zeros and negative indexed values. Private conversion checks reproduced zero, text zero, negative, malformed, overflow, Boolean, fractional and sentinel cases. Absent aliases give no evidence of a thrown call or failed conversion.

## Full recording comparison

Decoded 522,184 frames across 1,371 metadata revisions. Joined by CarIdx, never row number. Required the active Race session by SessionNum. “Running” counts state 4 with simulator replay flag false, including held ticks. These are recording observations, not proof of connected Live operation. “Sequence” requires all entered positions positive and contiguous overall and within each observed ID bucket. For zero this tests the one-group hypothesis only. “Covered” requires the exact index set in that session's ResultsPositions. “Matched” additionally requires every normalized result pair to agree with the current arrays. ResultsFastestLap and qualifying data were excluded.

| Control | Frames / metadata revisions | Running | Sequence | Covered | Matched | Frames with row / indexed class disagreement across all phases |
|---|---:|---:|---:|---:|---:|---:|
| A′ | 45,237 / 42 | 39,345 | 39,223 | 39,176 | 39,075 | 274 |
| B | 88,765 / 92 | 53,472 | 53,375 | 53,340 | 53,237 | 0 |
| C | 81,561 / 226 | 74,968 | 54,651 | 54,596 | 52,472 | 1,805 |
| D | 154,317 / 824 | 150,447 | 150,447 | 150,447 | 144,444 | 3,870 |
| E | 152,304 / 187 | 138,514 | 138,400 | 138,372 | 137,938 | 1,795 |

- All 14,575,570 running competitor observations agreed between row and indexed class. The player class agreed too. Player rank scalars matched the corresponding indexed values even when unavailable. The index supplied no positive competitor ID in A′ or E.
- In A′ the grid and parade preceded 122 running frames without a complete positive order. All eleven then scored before the first completed player lap. Results coverage arrived later. The first indexed disagreement was at frame offset 44,963 (zero based). The remaining 274 frames had simulator replay active, indexed class −1 and player class zero. No checkered or cooldown sample. B and C cover grid through cooldown. D starts in progress. E starts on parade and includes reversed time. Only B and C include states 5 and 6.
- First disagreement offsets in C, D and E were 79,756, 150,127 and 150,509 respectively. B had none. All observed row/index disagreements coincided with simulator replay. C and D had positive row IDs while the player scalar became zero and indexed class became −1. A scalar zero alone cannot establish what the session rows contain. No camera causation follows.
- One explicit pace entry per control agreed with PaceCarIdx, CarIsPaceCar, local label or path and row ID 11. No spectator in the retained competitors. A′ and B have player index zero. C, D and E have nonzero players. B and C have 72 indexed slots with pace at 64 and indexed class −1. E has 64 slots with pace outside the array. A′ and D have 64 slots with pace inside. Every running frame had an extra nonnegative class value outside the competing and pace rows. No additional positive scored index appeared. Scan neither padding nor the configured starter maximum as entrants.
- D had 23 distinct roster snapshots when active user was included. The player row's user differed from DriverUserID in 27 of 824 revisions. A verified team entry can retain a score while driver-specific facts must be rebound. Camera, user and team are separate.

## What can be established

A complete official result can show one scored group independently of positive vehicle identity **for that result**. E has the same 17 eligible indices in the final session result, one class winner and all ranks once. B has two winners. This interpretation depends on results enumerating every classified entry and each group restarting at first place. It says nothing about an unseen entrant during loading or a private League subgroup. A′ has provisional scoring and no independently bound configuration.

A private check enumerated 3,279 ordered assignments of one to seven entries to up to three groups. With independent contiguous ranks each group adds a winner. Hiding one additional group's only entry makes the visible eleven indistinguishable from a single field. Matching cars, colours, counts, labels, equal ranks, repeated ticks and quiet periods cannot resolve that ambiguity.

| Fact | Required evidence and withdrawal |
|---|---|
| Overall / official class position | Current bound entry and positive, coherent score on that basis. Check observer agreement. Withdraw the affected rank on loss, conflict or hold. Never show P0 or substitute overall for class. |
| Membership / size | Preserve resolved League precedence and positive native gates. Require every relevant member or a trusted same-basis total for size. Never fill a partial override from native data. Historical result coverage cannot certify the current field. |
| Race H2H / class leader | Verified membership and order, unique eligible neighbours or leader. Distinguish progress from official ranking. A known pair cannot prove adjacency. Preserve overall finish authority. |
| Physical traffic | CarSA can use fresh in-world indexed progress, surface and pit data independently. A nearby participant proves neither class nor measured gap. No matched plugin Valid, target or gap observations here. |
| Race comparisons | Require verified subjects, membership, fresh comparable timing, lap and pit continuity. Preserve eligible personal references. Invalidate affected sides and trends on identity change. |
| Pit-exit class prediction | Require current cohort, projected progress and service basis. Revalidate before cache throttles or end-window returns. Physical approach may remain independently useful. |

**Scope for review.** Retain #1052. Separate official rank from comparison readiness and expose unavailability reasons through the existing owners. Preserve [#899](https://github.com/Lalabot77/LalaRaceAssist/issues/899) identity, [#900](https://github.com/Lalabot77/LalaRaceAssist/issues/900) display and [#917](https://github.com/Lalabot77/LalaRaceAssist/issues/917) loss gates. No new resolver, zero-ID fallback, label learning or scalar substitution. Future Opponents research requires an authoritative current competition rule, an independently complete eligible list and coherent scores. Withdraw on missing, duplicate or reused entries, conflicting classes or winners, changed role, mapping, session or roster, stale or reversed clocks, seek and reconnect. Requalify on fresh evidence.

## Outstanding UKSIM work

1. Run the linked request on the preserved Lime Rock material first. Bind event, session, player, competition roster, tick, time and metadata revision. Preserve raw tokens and type, named path presence, lookup or exception, conversion, all scored indices, excluded entries and results. Match any existing snapshots to actual target validity and measured gap separately. Confirm the chosen AI rule from the saved event if possible.
2. Only if still necessary, separately authorize two otherwise identical AI races using the same build, track, entrants, grid, at least two models from different native classes, and recording settings. Change only **All Cars in Single Class** versus **Use Car Classes**. Save the selected rule and independent eligible manifest. Expect one versus multiple independent scoring sequences. Do not predict the ID encoding.
3. Capture native session updates and arrays alongside SimHub Live/Record and plugin observations from loading through settled crossings and official results. Preserve each change and surrounding two seconds, with stable one-second samples. Compare the same ticks in separately authorized playback. Reuse proven controls and repeat only missing mappings. Identical observable modes or unprovable coverage leave the route disabled.

**Verification.** No production compilation or regression run for documentation. Private extraction, partition and result checks completed. Static checks covered source gates, joins, recording boundaries and catalogue values. Property Snapshot list reviewed: yes, existing groups cannot reconstruct native token presence or lookup failures. No SimHub or iRacing launch, playback, deployment, merge, release or runtime acceptance. All holds remain.
