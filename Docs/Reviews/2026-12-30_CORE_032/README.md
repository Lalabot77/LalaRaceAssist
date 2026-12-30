# CORE 032 — Race Header Authority and Publication Contract

**OWNER REVIEW · Cloud · 30 December 2026 · evidence only**

[Source matrix and native request](Authority.md) · [Qualification and reproduction](Qualification.md) · [Separate dashboard briefing](Dashboard.md) · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904) · [#1049](https://github.com/Lalabot77/LalaRaceAssist/issues/1049)

**Recommend one read-only String, `LalaLaunch.Race.Header`, with versioned JSON.** Race lifecycle supplies current race facts. DASH formats the entire header in one evaluation. No property exists yet. No change to production, candidate branches, packages or installed software.

**Full production implementation cannot proceed on existing evidence alone.** There is sufficient evidence to design and, once separately authorised, implement the conservative subset on a baseline carrying CORE 030E. Lap declarations with unresolved secondary time can safely show laps. Explicit time-only races include 24 hours. Genuine dual publication requires independent positive rule evidence. UKSIM must also verify source coherence, freshness, transport and rendering before acceptance. If the rule is unobservable, keep dual classification open and ship only a separately approved reduced scope. No threshold, track list, pace comparison or manual preset fills the gap.

### Decision in the reference case

The owner confirmed a 26-lap race with an administrative ceiling. The old Strategy bindings reconstructed as `-- LAPS LEFT` and `23:49:02` in the synthetic example. CORE 030E's fuel correction could never repair separate header expressions. At grid and formation show the 26-lap schedule. At green show 26 of 26 remaining, at lap seven 19 of 26, including the current leader lap. No timer or uncertainty suffix. A consumer lacking the owner's external confirmation must get the same visible result from partial evidence.

```json
{"v":1,"epoch":"E7","revision":42,"phase":"running","format":"unknown","limitLaps":26,"durationSec":null,"remainingLaps":19,"remainingSec":null,"timeBasis":"unresolved","lapSource":"nativeEx"}
```

If a verified current rule proves the ceiling, only `format` and `timeBasis` change to `laps` and `administrative`, with a new revision. The owner's confirmation qualifies this test case, never a runtime heuristic.

|Same input declarations except where indicated|Required evidence|Schedule|Official remainder|
|---|---|---|---|
|26 laps, both flags, 86400 seconds|No discriminator or contradictory secondary evidence|26 laps|19 laps|
|Same flags, totals, counts and clocks|Verified administrative rule|26 laps|19 laps|
|Same flags, totals, counts and clocks|Verified dual rule, synthetic only|26 laps and 24:00:00|19 laps and 23:49:02|
|Same dual event, Ex unavailable|Verified dual rule|Both|Time only|
|Same dual event, timer unavailable|Verified dual rule|Both|19 laps only|
|Lap flag explicitly false, time true|Valid current 86400 s schedule|24:00:00|Actual qualified countdown|
|20-minute timed race|Valid clock expired, still racing|20:00|00:00, no inferred finishing lap|

## Exact proposed v1 contract

Register **only** `AttachCore("Race.Header", …)`. External name `LalaLaunch.Race.Header`. Getter returns a cached immutable System.String. Empty string withdraws the entire race context. Otherwise return one compact JSON object, invariant numeric values, exact case, unique keys. All keys below required, explicit JSON `null` for unavailable quantities. No NaN, numeric strings, booleans as numbers, negative sentinels, participant identifiers, command capabilities or private data.

|Key|Wire type and domain|Meaning|
|---|---|---|
|`v`|integer 1|Reject other versions. Ignore extra keys in v1. Change version for incompatible semantics or enum expansion.|
|`epoch`|nonblank opaque string|Unique publication lifetime across reset, rejoin and process restart. Use a fresh opaque token, never a raw session or user ID. Compare only for equality.|
|`revision`|integer 1…9007199254740991|Begin at 1 per epoch. Increment on semantic change, including loss, recovery, phase, basis or source. Rotate before overflowing JS exact integers. No heartbeat.|
|`phase`|string `staged`, `running`, `expired`, `leaderFinished`, `playerFinished` or `complete`|Race information boundary. Existing finish views and diagnostics retain their own authority.|
|`format`|string `laps`, `time`, `dual` or `unknown`|Summary of publishable schedules. Both present → dual. Only duration → time. Only cap with absent or administrative time → laps. Otherwise unknown. A partial summary never proves the missing constraint absent. Render available fields even if unknown.|
|`limitLaps`|integer 1…32766 or null|Confirmed current scheduled lap cap.|
|`durationSec`|finite number greater than 0 and below 604800 or null|Confirmed competition schedule in seconds. Inherit 005C's supported display domain. The upper validation bound carries no format meaning.|
|`remainingLaps`|integer 0…limitLaps or null|Current official overall leader count including this lap. Requires valid cap and qualified Ex. Never player distance, even if numerically equal.|
|`remainingSec`|integer 0…ceil(durationSec) or null|Competition time for display in seconds. Validate positive raw seconds against unrounded duration, then round up once. Only confirmed expiry yields 0. No driving allowance.|
|`timeBasis`|string `race`, `administrative`, `absent` or `unresolved`|Confirmed competitive declaration, proven ceiling, explicitly no time limit, or insufficient/conflicting evidence. Only `race` permits time fields. A missing schedule can still leave a confirmed basis.|
|`lapSource`|string `nativeEx` or `unavailable`|First exactly when remainingLaps is present, including zero. No normalized fallback in v1.|

The whole-second remaining value is a deliberate refinement of DASH 005C's generic seconds proposal. It preserves small positive values as 1 and enables changed-value publication. The schedule retains its numeric precision. Neither quantity feeds a calculation.

## Publication and retirement

1. **Acquire once per existing update.** Use the existing observation generation and current race declaration path. Preserve presence, type, bounds, provenance and disagreement *before* lossy conversions. Reuse that frame for consumers of shared raw evidence. Keep the Fuel Model's distance selection, tolerances and fallbacks independent. Validate event, session number, generation and, where verified, source tick across reads. Reject a mixed generation, torn frame or stale observation. Equal ticks alone cannot certify separately cached sources. No new polling loop or race detector.
2. **Resolve after finish evidence.** Reuse `UpdateFinishTiming` and the current RaceFinish result after snapshot decisions, including the first driver latch. In #1046 timing runs near line 12693, dashboard selection at 12701, manual/frequency snapshot at 12841 and player capture near 12984. The 500 ms fuel group starts near 13537. Publishing inside it, or before player capture, risks a stale flag. Publish once after all applicable decisions on every valid path. Cover early exits and errors with withdrawal. Never move scoring, change PER LAP timing or force an extra fuel pass. A capture before commit sees the previous complete revision. Document this skew and compare revisions.
3. **Stage and run.** Require fresh Race agreement. States 1–3 with phase 0 publish schedules only, including garage, grid and formation. Pre-start timers stay separate. State 4 and phase 1 permit independently valid remainders. A missing Ex leaves the schedule. A delayed but current unchanged Ex remains official. Proven stale or contradictory Ex withdraws that remainder. No interpolation, hysteresis or holding the previous number. A first zero clock with no expiry evidence leaves the countdown null. Never select a positive clock because the lap count vanished.
4. **Expiry.** Require competitive time authority and the existing qualified zero latch, or current after-zero presentation (state 4, phase 2, actual zero) under 030E. The latter proves presentation only. Retain proven expiry at 0 through additional racing laps and clock replacement while the schedule remains valid. A phase-only rebound or sentinel without durable proof cannot supply time. Withhold a conflicted time-only Final, preserve any independent lap facts. A missing time declaration withdraws time and never clears the owner's expiry barrier. In a dual race continue Ex independently. An unresolved clock cannot promote the race to timed expiry.
5. **Finish takes priority.** Complete (state 6 / phase 4) outranks player finish (qualified player snapshot or latched driver crossing), then overall finish (state 5 / phase 3), then expiry and running. Publish no active remainder at any finish. Keep only still-confirmed schedules. No positive post-flag clock, even without a prior zero. Reject inconsistent lifecycle signals, unknown states or regression to running. A class result, generic Active, final cue or checkered bit alone cannot finish the player. Never overwrite the first driver result through cooldown.
6. **Retire safely.** Withdraw immediately on disconnect, missing/blocked or ambiguous identity, stale or frozen source, session change, restart, seek, replay transition, recovery reset or shutdown. Check freshness even if callbacks stop, using existing monotonic observation age on read. No local countdown. Keep retirement separate from 030E's deferred identity and result retention. On recovery require a newly qualified current observation and reconciled lifecycle, including any still-applicable finish or expiry. Never assume a fresh publication epoch resets race truth. No saved JSON restoration. Repeated values and zero-ID temporary scope are valid only within proven continuity.
7. **Commit once.** Keep one serialized lifecycle writer. Invalidate prior writer tickets on retirement and reject older callback sequences before committing. Publish a single immutable reference holding cached text and freshness metadata via release/acquire replacement (e.g. `Volatile.Write/Read`). Refresh liveness from advancing evidence even when text is unchanged. On stale expiry return empty until requalified in a new epoch. Recheck active generation when committing. No serialization, telemetry lookup, blocking or mutation in getters. On publication failure withdraw. A superseded callback cannot repopulate. Revisions order only one epoch. A buffered client must discard retired epochs and lower revisions. Equal revision requires identical content. Without source-ordered delivery a stateless expression cannot detect an old valid packet. Verify the host.

## Why one property

|Option|Strength|Limitation and decision|
|---|---|---|
|Existing typed Race, RaceFinish, Fuel and RE getters|Already discoverable, easy NCalc formatting|Different scopes, refresh times and missing-value rules. No common race revision or complete schedule. Retain unchanged.|
|New typed fields plus epoch/revision|Native types and simple NCalc. #1046 `FuelGuidance.cs` and `AttachFuelGuidance` show a readonly result and revision around reads. RE.Generation identifies observations, Ops.Revision edits.|Needs multiple public properties plus availability rules. Read epoch/revision before and after, require identical nonempty pair, reject changed reads. Requires ordered uncached getters. Even successful checks in two items can describe different frames. No Jint or NCalc cross-item transaction established.|
|Single formatted text or delimiter string|One read, little parsing for fixed text|Locks wording, language and units or creates a custom escaping/type protocol. Poor fit for different consumers, nulls and extensibility.|
|One cached JSON string|Existing string delegate path and Newtonsoft support, named fields, explicit nulls and one immutable read. Reuse the schema across packages.|Needs qualified JS parsing and one presentation unit. NCalc alone has no demonstrated object decoder here. Verify actual SimHub string limits, caching, nulls and renderer. Prefer this smallest public surface. Revisit typed publication if host qualification fails.|

**Property Snapshot list reviewed: yes**, `ResolvePropertySnapshotGroup` already assigns `Race.*`, `RaceFinish.*` and `RE.*` to `CarOppH2H`. `SessionType` and `ActivityPhase` belong to `RawDebug` and fuel to `FuelStrategy`. `AttachCore` records getters. Check the new row once, CSV quotes/commas, changed-value flags, rolling and PER LAP at implementation. No registration, capture-list edit or new external rows here.

## Integration sequence

1. Review this contract and the [UKSIM comparison](Authority.md#required-uksim-evidence). Qualify native formats, Ex and coherence. Keep unresolved time disabled indefinitely unless proven.
2. Recheck main and dependencies. Require #1046's reviewed 030D/E functionality or a verified successor including #886, #887, #1049 and observation continuity. Accepted main alone lacks those safeguards. Obtain separate implementation authority. Extend the existing reader and lifecycle, preserve existing consumers' conversion and timing, add only the getter. Update inventory, snapshot, subsystem, dashboard compatibility and applicable public docs with that change.
3. Re-run extracted and integrated regression, all three modes, race transitions, fuel/Engineer parity, summary, command and recovery negatives, Snapshot, full VS MSBuild and native performance gates. No acceptance credit from this model. Keep #1048 scoring, #911 forecast refinement, #919 Summary and #920 prescribed planner boundaries separate.
4. After producer verification, separately authorise dashboard copies and cross-package rendering checks under #904. Hold until same-read presentation and device tests pass. Preserve existing pairs, manifests, profile state and non-race behaviour. No deployment, merge, release, acceptance, closure or change to production holds. Next independent CORE 033.
