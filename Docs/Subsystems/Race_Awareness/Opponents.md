# Opponents subsystem

Driver position suppresses nonpositive class rank. Engineer separates historical indexed rank from current rank. Neither changes Opponents order or League Class resolution. GetCurrentClassLeader reads the existing race model P1 row and gap for Engineer. A missing or stale leader is unavailable. This projection avoids neighbour pace ingestion.

> Product name: **Race Awareness**. Technical implementation name: **Opponents**. Contract warning: do not rename SimHub exports/actions, persisted settings, dashboard JSON contracts, profile/preset schema fields, or code contracts from documentation wording alone.


Validated against commit: HEAD
Last updated: 2026-12-12
Branch: codex/native-class-catalogue-diagnostics

Purpose: own all opponent-facing calculations for strict same-class race-target selection, lap-time enrichment, and race-scoped pit-exit forecasting with SimHub exports under `Opp.*` and `PitExit.*`.

Phase-1 Head-to-Head (`H2HRace.*`) consumes Opponents only as a **race-target selector seam** (`Opp.Ahead1` / `Opp.Behind1`) and as the effective-class-position context seam for published `PositionInClass` (target + player rows). H2H timing/state ownership remains in H2H/CarSA.

## Gating and scope
- Runs in live opponent sessions (Practice, Qualifying/Open Qualify, Lone Qualify, Race).
- No completed-lap gate.
- Pit-exit prediction remains race-scoped and resets on Race → non-Race transition.
- Opponents is now **native-only**: no runtime dependency on `IRacingExtraProperties` player/leaderboard/ahead-behind feeds.

## Native data inputs
Opponents now reads from:
- `DataCorePlugin.GameRawData.Telemetry.PlayerCarIdx`
- `DataCorePlugin.GameRawData.Telemetry.CarIdxLap`
- `DataCorePlugin.GameRawData.Telemetry.CarIdxLapDistPct`
- `DataCorePlugin.GameRawData.Telemetry.CarIdxClassPosition`
- `DataCorePlugin.GameRawData.Telemetry.CarIdxBestLapTime`
- `DataCorePlugin.GameRawData.Telemetry.CarIdxLastLapTime`
- `DataCorePlugin.GameRawData.Telemetry.CarIdxOnPitRoad`
- `DataCorePlugin.GameRawData.Telemetry.CarIdxTrackSurface`
- `DataCorePlugin.GameRawData.SessionData.DriverInfo.Drivers##.*`

## Native class-name catalogue
- Opponents owns one shared positive-`CarClassID`-to-name catalogue used by class-name presentation seams. `LongName` preserves the selected raw DriverInfo label; `ShortName` is the dashboard-facing value. Both are presentation metadata only; native class membership and state continue to use numeric `CarClassID` and the existing roster count checks.
- Bundled defaults are embedded in `Resources/NativeClassNames.json`. At plugin startup, defaults are merged with `NativeClassNames.json` under SimHub's common plugin storage `LalaPlugin` folder (`PluginStorage.GetPluginFilePath`). The user file is created from defaults only when missing; existing files are not replaced during initialization or plugin updates. User values override bundled values.
- Entries accept legacy strings and objects with `LongName`, `ShortName`, `ShortNameIsCustom`, and `GeneratedShortName`. A legacy string remains the displayed short value, is treated as custom, and is used provisionally as the long value until native long-name data arrives. New automatic entries set custom false. `GeneratedShortName` records the current automatic baseline so a differing manual short value can be detected even if its marker was left false; an explicit custom marker also protects a deliberate short value.
- IDs must be positive integers. Names are trimmed, nonempty, non-numeric-only labels with no arbitrary length limit. Invalid entries are skipped independently. A malformed file is left intact, bundled defaults remain available, and the catalogue emits one bounded warning for the plugin run.
- Native learning reads `CarClassName` and `CarClassShortName` from the same `Drivers##` row as its positive `CarClassID`. Long name prefers nonblank `CarClassName`, then short name. Short name is generated from `CarClassShortName` when present, otherwise from LongName, by removing standalone case-insensitive `Class` tokens, trimming, and collapsing whitespace. Punctuation is preserved and word boundaries prevent changes to words such as `Classic`; if removal empties the label, the original label is retained. A single pair must repeat across two valid session-info observations; matching rows for the same ID can confirm it in one observation. Both names are compared, so different long labels cannot collapse solely because their generated shorts match. Conflicting pairs for one ID in the same observation are ignored. Confirmation state resets when Opponents resets at session-token transitions.
- Confirmed new or changed pairs are written off the telemetry update path. Automatic short values update with their generated baseline; custom short values are retained while LongName and the generated baseline can update. Before replacement, valid disk entries are re-read and retained; a valid on-disk edit for the same ID that differs from the last known disk value across any stored name field is preserved. Writes use a temporary file and atomic replacement. Repeated unchanged observations do not write again. Manual edits are loaded on the next plugin initialization.
- Temporary ID 100 diagnostics use the `[LalaPlugin:ClassNames]` prefix and emit only on observation/candidate/persistence state transitions. They report the valid/eligible snapshot gate, same-ID row labels and label selection/validation, conflicts and candidate confirmation source, `LearnConfirmed` outcomes, queue coalescing/blocking, worker path/read/merge/write outcomes, and exceptions. Raw values are escaped and capped at 96 characters; each message has a process-wide sequence number because logging is dispatched asynchronously so the telemetry update path does not perform logging I/O. Sort by sequence to reconstruct event order. This temporary ID-specific diagnostic is for the reported GTE replay and should be removed after diagnosis. It does not alter learning or save decisions.
- Short-name properties resolve League Class short name then its Name fallback when enabled and resolved; otherwise they use raw native ShortName, catalogue ShortName by the same row's positive `CarClassID`, then `GameData.CarClass` only when Opponents has already resolved native state to `SingleClass` and the published player/opponent row is currently valid and owned by its player, Opponents, or CarSA slot. Long-name properties use resolved League Class Name, then raw/catalogue LongName, then that same guarded fallback. Invalid, unowned, stale, blink-held, and empty slots do not receive the fallback, even if a slot retains a nonnegative `CarIdx`. The fallback is best-effort presentation only: no reliable roster-complete/session-ready signal is available in the exposed data, and a temporarily underreported `WeekendInfo.NumCarClasses` can still cause premature `SingleClass` resolution. The cached global player names are refreshed after the current Opponents update and therefore withdraw the fallback in the same DataUpdate when state becomes `MultiClass` or `Unresolved`. The fallback never changes native identity, membership, or readiness. Numeric IDs, colours, car/model names, and screen names never determine native membership or enter learning. Missing raw labels for an unknown ID can only be learned from same-row DriverInfo fields.
- Initial bundled mappings preserve `2523=LMP2`, `4011=GT3`, `4029=GTP` as both long and short display values. User short names can be edited in the object entry; set `ShortNameIsCustom` true, or leave a short value differing from `GeneratedShortName` to have it recognised as custom. No safety-car ID is reserved by this catalogue.

## Identity model
- `DriverInfo.Drivers##.*` is the only trusted normal-driver identity/class/roster source. `DriverInfo.CompetingDrivers[*]` is not used as a runtime fallback because observed SimHub/iRacing data can represent Safety/Pace Car rows rather than normal competing drivers.
- Non-player `Drivers##` rows are excluded before native race-order rows are built when pace-car metadata is present, except that a Boolean-only `IsPaceCar` / `CarIsPaceCar` indication is overridden by corroborated competitor identity. The override requires all three: positive `UserID`, a complete existing canonical `ClassColor:CarNumber` identity, and a nonblank `UserName` or fallback `AbbrevName`. Any exact `Pace Car` label in `UserName`/`AbbrevName`/`CarScreenName`, or a `CarPath` containing a pacecar path segment, remains decisive and prevents the override. Missing or partial identity does not override a true Boolean flag. Skipped Pace Car `CarIdx`/canonical identity evidence clears matching blink-continuity holds before `AddUnseenHeldRows`, so a prior normal row cannot be resurrected after it is flagged. The player row remains exempt from removal and retains the existing one-time warning when pace-car metadata is reported.
- `DriverInfo.PaceCarIdx` is the primary direct pace-car identifier and is matched to `Drivers##.CarIdx` (never to the `Drivers##` suffix). Invalid/unavailable values leave the existing metadata/identity filter as the secondary safeguard. A direct match excludes a non-player row and clears its continuity hold; a matching player row remains protected and is reported through the existing one-time anomaly warning.
- If `Drivers##` session metadata is not ready, Opponents fails closed for that tick or relies only on its bounded same-identity continuity hold for previously live rows; it does not synthesize new live rows from suspect fallback identity data.
- Canonical identity key: `ClassColor:CarNumber`.
- `ClassColor` is normalized to canonical `0xRRGGBB` with signed/integer masking (`& 0xFFFFFF`).
- Plain numeric `CarClassColor` text is treated as decimal by default; explicit `0x`/`#` prefixes force hex parsing.
- Partial identity is rejected. If class color or car number is missing, identity is invalid and the row is not used for published Opp targets.

## Same-class ordering model
- Native class membership uses positive numeric `CarClassID` carried by the shared filtered `Drivers##` roster. Class names and colours remain presentation metadata, including class-leader gap selection. `WeekendInfo.NumCarClasses` is the expected competing class count; native state resolves to SingleClass or MultiClass only when the expected count is positive, every represented competing row has a positive class ID, no populated non-pace row could be represented, and the distinct observed ID count equals the expected count. Other cases remain Unresolved and native class matching fails closed. This per-update check does not prove that every participant row has arrived: a currently represented row set can match an underreported expected count and resolve early, then change state when a later row reveals another class. No timer is used as a readiness substitute.
- [CORE 030E](../../Internal/Racing_DEV_030E.md#calculation-and-identity-findings) verified the unresolved path with a single declared class and zero IDs on the competing roster. Even a complete official order matching class order does not supply membership. Player rank and track traffic can remain visible while class rows, racing neighbours and Engineer comparisons are unavailable. Exclude the pace car from membership evidence. A temporary session identity never substitutes for a class ID.
- A bounded warning is emitted once per distinct expected/observed/missing-row mismatch. `GameData.HasMultipleClassOpponents` is not a native class-state authority.
- Live same-class target selection is **RaceProgress-first**: class-filtered order by `CarIdxLap` then `CarIdxLapDistPct` (descending), with guards:
  - skip cars without valid lap distance (`0..1`)
  - skip cars not in world (`CarIdxTrackSurface < 0`)
  - skip non-player `Drivers##` pace-car rows before race-order rows, `Opp.Ahead1` / `Opp.Behind1`, H2HRace selector inputs, and PitExit prediction can consume them
- Native `CarIdxClassPosition` remains available as an **official/anchor input** only; published live race-context `PositionInClass` uses the effective RaceProgress-first order so official timing lag does not block immediate context updates.
- `ProgressPositionInClass` is assigned only when a row receives a rank in the current valid LapDistPct cohort. `TryGetComputedEffectivePositionInClassByCarIdx` exposes a rank only for the current `NativeRaceModel.Player` row when it is connected, not telemetry-stale, has valid current LapDistPct, and has a positive computed rank. Held rows and rows with only their initial official `CarIdxClassPosition` seed return unavailable. The existing effective-position getter retains its seed fallback for consumers that use that established behavior.
- **Blink row hold:** known non-player rows with stable `CarIdx`/canonical identity can remain in the RaceProgress order for up to 2.0 s when telemetry briefly reports NotInWorld or invalid/missing `LapDistPct`. Held rows keep their last race-progress anchor and identity so short disconnect/reconnect events do not immediately re-rank the class. They are marked telemetry-stale internally, are published with identity/cosmetics and effective position continuity but `IsValid=false`, `CarIdx=-1`, `IsOnTrack=false`, `GapTrackSec`/`GapRelativeSec`/`GapToPlayerSec` as NaN, do not use the CarSA checkpoint seam, and are excluded from pit-exit prediction rows so pit-exit behavior is not expanded. If any live usable row exists for the same canonical identity, that live row wins over an older held row; a same-identity snapshot at a different `CarIdx` fails closed unless that row itself is live usable.
- The existing `SessionID:SubSessionID` transition reset clears Opponents' continuity state. Eligible session-type transitions that do not change that token still rely on the existing session-time-backward reset; if session time remains monotonic, an otherwise eligible prior row can remain in the 2.0 s hold until it expires. Opponents has no separate replay-mode reset: a backward replay seek clears holds through the same session-time check, while a replay transition with the same token and monotonic time can retain them until expiry. AI participants use the same represented Drivers rows; there is no separate AI readiness signal.
- Opponents owns this ordering; CarSA ownership is unchanged.

## Gap and fight model (native)
- Car Tracking Probe CSV diagnostics can copy `Opp.Ahead1` / `Opp.Behind1` identity and `Gap.RelativeSec` values into a debug CSV row for correlation only. This read-only export-side observation does not participate in target selection, same-class ordering, row hold, pit-exit prediction, or gap fallback decisions.
- Gap export semantics are explicitly split:
  - `Gap.TrackSec` = progress/pace track-gap estimate from native RaceProgress delta.
  - `Gap.RelativeSec` = preferred relative gap (CarSA checkpoint seam for slot 1 per side when valid; otherwise fallback to `Gap.TrackSec`).
  - `GapToPlayerSec` = legacy-compatible mirror of the preferred relative gap value.
- `Opp.Ahead1.Gap.RelativeSec` and `Opp.Behind1.Gap.RelativeSec` can use the CarSA checkpoint-time seam (`TryGetCheckpointGapSec`) when available and sane.
- Fallback for those slots (and primary for Ahead2+ / Behind2+) remains progress delta (`Lap + LapDistPct`) scaled by a pace reference.
- Pace reference prefers current player pace input from LalaLaunch, then player best/last lap fallback.
- `PaceDeltaSecPerLap` and `LapsToFight` behavior remains unchanged in shape (same thresholds and NaN invalid behavior).

## Lap-time enrichment
- Per-car best/last lap uses native `CarIdxBestLapTime` / `CarIdxLastLapTime`.
- Existing identity-keyed blended pace cache remains (`0.70*recent + 0.30*(best*1.01)`).

## Pit-exit prediction model (native)
- Uses same-class progress model only (no leaderboard-relative gap inputs).
- Phase split:
  - **Pre-pit phase** (`!onPitRoad && !pitTripActive`): preserves the existing pre-pit model.
  - **Active pit-cycle phase** (`onPitRoad || pitTripActive`): latches player active-cycle start and uses a simple remaining pit-cycle countdown (`remaining = latched total stop loss - elapsed session time in cycle`, floored at 0) rather than repeatedly treating the stop as a fresh full-loss event. While the cycle is active, the latched total refreshes upward when the shared stop-loss estimate increases. Lower live estimates are accepted only when the pit-service model key changes (selected regulation, NEC factor, refuel amount/rate, tyre count/time, or modeled service overhead); lower estimates from unchanged service inputs, such as repair remaining naturally ageing down, are ignored because elapsed cycle time is already applied in the countdown.
- On active-cycle start, rival pit-road state is baseline-seeded from the current same-class field before transition detection so rivals already on pit road at cycle start are not misclassified as post-start entrants.
- During active pit-cycle phase, same-class rivals are still scanned across the full class field, but a rival behind who enters pit road after our active cycle starts is no longer treated as a normal on-track pass-before-exit threat while that rival remains on pit road.
- Nearest ahead/behind pit-exit gap seconds now use the same Opponents-owned pace reference seam used by native race-model gap conversion (runtime player pace input when valid, then native player best/last fallback, then 120s guard fallback), rather than a separate local fallback chain.
- Compares predicted player progress against the full same-class rival set to derive:
  - `PitExit.PredictedPositionInClass`
  - `PitExit.CarsAheadAfterPitCount`
  - `PitExit.RemainingCountdownSec` (`>0` while active countdown is running, else `0`)
  - `PitExit.ActivePitCycle` (`true` while active pit-cycle prediction phase is running)
  - nearest ahead/behind identities and gaps.
- Refresh cadence:
  - on pit road or active pit trip: per Opponents update tick (responsive path)
  - off pit road and no active pit trip: bounded time-based refresh interval (currently 1.0s minimum spacing) instead of lap-quarter gating.
- Final-120s suppression behavior remains unchanged.

## Invalid-state behavior and logging
- If native prerequisites are missing/incomplete (for example missing player row or invalid identity), Opponents publishes invalid/empty outputs and logs:
  - `[LalaPlugin:Opponents] Native data unavailable -> outputs invalid (<reason>).`
- Logging is cadence-limited / reason-change driven to avoid spam.

## Outputs
- `Opp.Ahead1..5.*`, `Opp.Behind1..5.*` under the existing flat `Opp.*` namespace.
  - Compatibility: existing `Opp.Ahead1/2.*` and `Opp.Behind1/2.*` names remain unchanged.
  - Passive League Class metadata is exported per slot (`LeagueClassName/ShortName/Rank/ColourHex/Valid/Source`) via `LeagueClassResolver` only; no opponent selection/filter/order behavior is altered.
  - Minimum per-slot shape includes:
    - identity/cosmetic: `CarIdx`, `Name`, `AbbrevName`, `CarNumber`, `ClassName`, `ClassColor`, `ClassColorHex`; `ClassName` uses the shared presentation precedence above, without affecting membership.
    - validity/position/pit: `IsValid`, `IsOnTrack`, `IsOnPitRoad`, `PositionInClass` (effective/live race order)
    - lap context: `LastLap`, `LastLapTimeSec`, `BestLap`, `BestLapTimeSec`, `LapsSincePit`
    - race gaps/fight: `Gap.RelativeSec`, `Gap.TrackSec`, `PaceDeltaSecPerLap`, `LapsToFight`
    - optional metadata: `IRating`, `SafetyRating`, `Licence`, `LicLevel`, `UserID`, `TeamID`, `IsFriend`, `IsTeammate`, `IsBad`
  - Legacy continuity fields still published: `GapToPlayerSec`, `BlendedPaceSec`.
- `Opp.Leader.BlendedPaceSec`, `Opp.P2.BlendedPaceSec`.
- `Opponents_SummaryAhead/Behind` and per-slot variants (`Ahead1..5`, `Behind1..5`).
  - Top-level `Opponents_SummaryAhead/Behind` remains short/readable (first two slots emphasis) for dash compatibility.
- `PitExit.Valid`, `PitExit.PredictedPositionInClass`, `PitExit.CarsAheadAfterPitCount`, `PitExit.RemainingCountdownSec`, `PitExit.ActivePitCycle`, `PitExit.Summary`, `PitExit.Ahead.*`, `PitExit.Behind.*`.
  - `PitExit.Ahead.ClassColor` / `PitExit.Behind.ClassColor` are class-presentation exports: when League Class is enabled+resolved they publish effective-class colour via the shared race-context presentation seam; disabled/unresolved paths keep native class colour fallback.
  - `PitExit.PredictedPositionInClass` remains owned by the existing pit-exit predictor/class-cohort selection seam; pit-exit timing/gap/countdown/loss math and target identity selection are unchanged.

## Known limitations vs old Extra-Properties-backed behavior
- No direct leaderboard `RelativeGapToLeader` parity path.
- Gap/pit-exit values are now native progress/pace-derived approximations.
- When native identity/order prerequisites are absent, outputs intentionally remain invalid instead of silently falling back.

- 2026-05-03 League Race Phase 3 behavior seam:
  - when League Class is enabled and the player effective class resolves valid, Opponents race-context cohort filtering (`Opp.Ahead1..5` / `Opp.Behind1..5`) switches from native class-color matching to resolver-backed effective-class-name matching (player effective class vs opponent effective class);
  - when League Class is disabled, or enabled with unresolved player effective class, Opponents keeps exact native class-color cohort behavior (fallback unchanged);
  - race-order ordering/gap/fight math remains unchanged; only the class cohort equality seam changed.

- 2026-05-04 League Race Final Behaviour phase:
  - `PitExit.*` class-relative cohort selection now uses the same race-context class seam as Opp targets (`IsRaceContextClassMatch`) so enabled+valid League Class uses effective-class matching; disabled/enabled+unresolved-player paths fall back to native class-color matching unchanged.
  - Pit-exit countdown/loss/progress/gap math and active pit-cycle model are unchanged; only same-class cohort inclusion changed.

- 2026-05-15 PitExit League-class cohort selector reliability follow-up:
  - League race-context matcher delegate creation is now gated only by `LeagueClassEnabled`; player effective-class resolution is performed per-row from the current race-model player identity inside the delegate.
  - This prevents null-delegate fallback to native class-color cohorting during PitExit updates when the live preview resolver is transiently unresolved while player row identity is valid.
  - PitExit selection outputs (`PredictedPositionInClass`, `CarsAheadAfterPitCount`, `PitExit.Ahead/Behind.*`, `PitExit.Summary`) now reliably use the effective-class cohort whenever enabled+player-resolved at update time; disabled/unresolved-player paths remain native fallback.
  - PitExit timing/gap/countdown/loss/distance math and Opp race-slot selection remain unchanged.

- 2026-05-16 PitExit League cohort authority follow-up:
  - when League Class is enabled and the live player effective class resolves valid, race-context class matching is locked to that effective class for PitExit/Opp cohort scans (candidate rows must resolve valid effective class to match);
  - this prevents per-row player-resolution fallback states from preserving native-equivalent PitExit target cohorts while only class-colour presentation changes;
  - when enabled but live player effective class is unresolved, fallback remains native class-colour matching only when both rows have native colours (no match-all);
  - a narrow League settings/definition-change invalidation resets Opponents/PitExit on next update tick so mode/definition toggles do not leave stale PitExit cohort selections in the off-pit refresh window;
  - pit-exit timing/gap/countdown/loss/distance math remains unchanged.


- 2026-05-05 replay identity/gating follow-up:
  - ClassLeader/ClassBest race-context candidate rows built in `LalaLaunch` now require canonical identity (`ClassColor:CarNumber`) and no longer synthesize `car:{idx}` fallback identities;
  - multiclass class-best resolution no longer hard-gates on native class-short when League race-context matcher is active, so ClassLeader/ClassBest stay on the same effective-class delegate seam used by Opponents/PitExit.
  - ClassLeader leader resolution now also bypasses native single-class and native player class-short gates whenever the League race-context matcher is active; enabled+valid League Class selects by lowest positive `CarIdxPosition` within the effective-class cohort, with direct player self-match for manual override/player-leading cases. Disabled or unresolved-player League Class still falls back to native behavior.
