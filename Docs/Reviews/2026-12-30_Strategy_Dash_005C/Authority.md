# DASH 005C — Race Header Integrity

## Authority audit

The [005B pair](../2026-12-28_Strategy_Dash_005/Completion.md) reads two independent declarations. When both were true the top line formatted normalized laps, even when missing. The bottom line always selected the raw countdown. Neither expression read the extended native counter, the declared totals, phase or expiry. The Session utility repeated the assumption with a second time source. Correct fuel calculations cannot correct those bindings.

The [030E observations](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/Docs/Internal/Racing_DEV_030E.md#supervised-observations) establish this symptom through early racing. They do not cover a full finish. This audit uses the actual #1046 head. The supplied abbreviated reference omits an internal `e2`. The [distance contract](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/Docs/Internal/Racing_DEV_030D.md#race-distance) and the implementations below take precedence over earlier baseline behaviour for the proposed qualification.

### Inventory

Each row below names **two independent DEV paths**, one under Basic and one under Advanced. Append `/Session.Limit` and `/Session.Left` to each path. Each is a direct text child of that phase layer, visible with its parent. All 44 original pairs had identical JS and geometry. The assigned parent gate determines whether the same pair can serve non-race sessions. Each PREVIEW suffix likewise occurs under both modes as a separate fixed screen. No Main header uses a background, foreground, nested widget or secondary units item. Both lines embed units. Limit is at (310,46), 204 × 22, Roboto Bold 16. Left is at (310,67), 204 × 37, Bold 28. Heading.Name and the flag, finish and phase selectors are unchanged.

|DEV layer|Eligibility after existing session and observer gates|005C treatment|PREVIEW suffix and result|
|---|---|---|---|
|Gridding|Race 110, 120|Full schedule|grid · LAP CAP / TIME? · 26 LAPS|
|Formation|Race 200|Full schedule|formation · LAP CAP / TIME? · 26 LAPS|
|PracticeGarage|100/200, phase 10|Non-race|PracticeGarage · 11:52|
|QualGarage|300/310/320, phase 10|Non-race|QualGarage · 11:52|
|PreRace|Race 10 or 100|Schedule including garage|PreRace · 24:00:00|
|Practice|100/200, phase 310|Non-race including Warmup|Practice · 11:52|
|Solo|310, phase 320|Non-race|Solo · 11:52|
|Open|320, phase 330|Non-race|Open · 11:52|
|QualOut|300/310, phase 400|Non-race|QualOut · 2 LAPS LEFT · 11:52|
|OpenOut|320, phase 400|Non-race|OpenOut · 11:52|
|OutLap|Race or practice 400|Shared|OutLap · 31:40 of 45:00|
|Unclassified|400, phase 300|Running|Unclassified · RACE / --|
|NoStop|410, phase 300|Running|NoStop · 14:15 of 20:00|
|Single|420, phase 300|Running|Single · 19 LAPS to cap 26, TIME?|
|Multi|430, phase 300|Running|Multi · 53 LAPS of 80|
|Final|Race 850 or running with final cue|Expiry or flag under CORE|Final · TIME EXPIRED / 00:00|
|Entry|700|Shared|Entry · 31:40 of 45:00|
|Lane|710|Shared|Lane · 31:40 of 45:00|
|Approach|715|Shared|Approach · 31:40 of 45:00|
|Service|720|Shared|Service · 31:40 of 45:00|
|Departure|725|Shared|Departure · 31:40 of 45:00|
|Exit|730|Shared|Exit · 31:40 of 45:00|

The 16 race-only, 14 shared and 14 non-race pairs total 88 DEV text sites. Seven non-race layers per mode retain the old algorithm behind a native race veto. Shared layers select the non-race path only for recognized non-race codes without a native race assertion. 30 PREVIEW pairs changed, 14 retained. Finish (player snapshot, 800 or 900), SessionEnd, Observer and Unavailable have no pair. Leader 850 can route through pit layers. A class snapshot alone never selects player finish.

**Shared Session → Competition** adds one Limit item (Text and FontSize) and one Left item (Text). Static labels Limit and Time left retain their meaning. Twelve DEV consumers are Basic and Advanced × menu / Session, fuel settings / Session, burn settings / Session, pit settings / Session, session and plan / Session. The fixed Practice example remains 60 min and 0:24:10. Its 17 PREVIEW links are Configuration / Session, four menu links (Basic, Advanced, Detail, Analysis), and Advanced links for grid, formation, PracticeGarage, QualGarage, PreRace, Practice, Solo, QualOut, OpenOut, OutLap, Unclassified and SessionEnd.

Searched all 14 DEV and 18 PREVIEW definitions. Four Shared Fuel detail sites (Qual and QGarage, Value and Detail at slot 2) are qualifying-only. The Calculator, fuel margin, tank and stint sites consume range or projections. They do not duplicate the race header. No changes to them or to protected Pit, AutoPit, report, mode, warning or control logic.

## Authority matrix

C denotes DataCorePlugin.GameRawData.CurrentSessionInfo, T denotes DataCorePlugin.GameRawData.Telemetry, G denotes DataCorePlugin.GameData. Bare plugin names below take the LalaLaunch prefix. DataCore supplies the simulator values externally. The repository shows reads and coercions, not the host setter, freshness guarantees or exact boxed representation on every build. Native verification must record types. Numbers here are JS numbers and flags accept Boolean or 0/1.

|Field and former binding|Intended authority and available type / units|Validity and lifetime|005C binding and remaining dependency|
|---|---|---|---|
|A · Limit and Left, C.IsLimitedSessionLaps and C.IsLimitedTime|Explicit current declarations, two flags. C.IsRace is the current session flag. No official combined format export.|Two true flags occur for both genuine dual limits and an administrative ceiling. Neither duration magnitude nor a pace comparison establishes event rules.|Require current Race agreement. Show only independently supported limits. TIME? marks unresolved time alongside a lap cap. CORE must qualify the second constraint.|
|B · Limit, formerly no total. Competition.Limit used short GameRawData alias|C._SessionLaps, integer laps. CORE reads Int64 then SessionLaps fallback.|Explicit lap declaration and 1–32766. Never use a later session found by the planner.|Full cap before green. Running title identifies the cap. Missing primary declaration withdraws the figure. Alternate representations need owner qualification.|
|C · Limit and Competition.Limit|C._SessionTime, seconds, numeric. CORE also checks SessionTime fallback.|Time asserted, lap flag explicitly false. Retain positive finite values within the inherited clock display range below 604800 seconds, including 86400. This bound does not select race format.|Full duration before green. Show schedule above the running clock. No schedule from a staging countdown. Dual time requires CORE.|
|D · Left or Limit formerly G.LapsRemaining|T.SessionLapsRemainEx, leader-relative whole laps including current. G.LapsRemaining is normalized numeric laps.|Require active state 4, running authority and 0 through declared cap. Ex is independent of player progress. The short native counter can be a lap early.|Display Ex including zero and 1 LAP. No subtraction, rounding, score interpolation or use of delayed completed laps. CORE permits positive normalized fallback for distance on absent Ex. Its scoring identity is unproved here, so reserve it for non-race.|
|E · Left used T.SessionTimeRemain. Competition.Left used SessionTimeLeft|Raw seconds and SimHub display value respectively. No independent race-qualified clock export for Strategy.|Running phase 1, state 4, explicit time-only declaration, positive finite seconds within duration. Zero alone proves nothing.|Round display upward to seconds, retain total hours. Phase 2 plus current zero and valid time evidence can show 00:00. Withhold rebound or disagreement. Competition retains its host value for non-race.|
|F · Calculated tiles only|Fuel.LiveLapsRemainingInRace and Fuel.LiveLapsRemainingInRace_Stable are doubles in laps. The _S forms smooth presentation.|May follow the lap count, or a timed driving horizon with extra driving. Zero can reflect invalidity. Updated in the projection cycle.|Leave projections separate even at integral values. No basis tag or official remainder contract.|
|F · Engineer alternative|RE.RaceRemaining string and nullable RE.RaceRemainingSec seconds via Engineer.RegisterField.|Older code formats raw time. 030E selects one horizon, can show laps and suppresses pre-green activity. Depends on subject, availability and generation.|No parsing of Engineer display text. Neither a stable basis discriminator nor simultaneous limits.|
|G · Final gate|Race.EndPhase int 0 unknown, 1 running, 2 after zero, 3 overall flag, 4 complete. EndPhaseText string, EndPhaseConfidence int and LastLapLikely bool are supporting signals.|030E requires continuous expiry evidence or supported checkered presentation. Older phase 2 could be premature. LastLapLikely is a presentation cue.|Keep the existing selector. Require state 5 and phase 3 for OVERALL LEADER / FINISHED. No positive post-flag clock. Never add laps or declare player finish.|
|G/H · Finish and class|Race.OverallLeaderHasFinished and Race.ClassLeaderHasFinished with Valid flags, RaceFinish.ClassSnapshotActive, PlayerSnapshotActive and Active are Booleans.|Class and overall can finish separately. Active can mean either snapshot. Positions and gaps are owned by RaceFinish.|Keep existing 850 and pit handling, player snapshot / 800 and cooldown 900 precedence. No inference from class flag, position, zero fuel or timer.|
|I · Parent Visible and headings|GameRunning, Fuel.ObserverUnavailable Booleans, SessionType and ActivityPhase ints, T.SessionState integer code.|400–430 in steps of ten describe race stop classes. They say nothing about race length. Native states 1–3 staging, 4 racing, 5 flag, 6+ completion.|Reuse layer gates and reject conflicting race context. Missing required race signals give RACE / -- or existing unavailable view. No saved values, JS root or independent timer.|
|J · All fields|Independent property calls and independently refreshed Text items. No shared epoch or revision.|Same-looking old and new readings, stale reconnect data and split-frame updates can pass local checks. A delayed score cannot be corrected in presentation.|No atomicity claim. Visible contradictions withdraw. Full protection requires a single CORE publication and coherent consumption.|

### Implementation trace

* [Presentation state](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/LalaLaunch.cs#L2090-L2125) and [registrations](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/LalaLaunch.cs#L9070-L9177) feed the layer and finish gates.
* [Current declarations and later planner search](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/LalaLaunch.cs#L5111-L5265) differ from [live distance reads and publication](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/LalaLaunch.cs#L25457-L25564). [ResolveRaceDistance and UsesClock](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/FuelProjectionMath.cs#L11-L56) qualify projection inputs. AttachCore registers both lap outputs at lines 8897–8900.
* [Engineer selection](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/EngineerDisplay.cs#L316-L330) uses the EngineerRaceDistance result. Compare the [parent implementation](https://github.com/Lalabot77/LalaRaceAssist/blob/f131ae38f27cd1f057ccb516c9a5b3d8ddf0389e/EngineerDisplay.cs#L140-L150).
* [Finish lifecycle](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/LalaLaunch.cs#L25838-L25978) owns identity deferral, zero crossing and phase transitions. Session flags, timer and player snapshot are not one read.

## Minimum CORE dependency for review

Propose **one** read-only property, `LalaLaunch.Race.Header`, String containing versioned JSON. Proposal only. No registration, operational reference or change to existing properties. CORE race lifecycle owns publication. The Fuel Model supplies validated declarations and official counter evidence upstream of projection. Reuse finish timing and RaceFinish boundaries. No planner, team or forecast dependency.

```json
{"v":1,"epoch":"A","revision":42,"phase":"running","format":"unknown","limitLaps":26,"durationSec":null,"remainingLaps":19,"remainingSec":null,"timeBasis":"unresolved","lapSource":"nativeEx"}
```

* One immutable replacement per coherent update, on every input, evidence loss or phase change before consumers read. Opaque session epoch and monotonic integer revision within it. Empty string means no valid race context. Missing, malformed or unsupported versions withdraw. Publish null per unknown field. A changing revision alone cannot prove fresh inputs.
* Format is laps, time, dual or unknown. timeBasis is race, administrative, absent or unresolved. Require positive rule provenance to distinguish true dual from ceiling. ReadRaceLimits and UsesClock alone cannot do this. CORE must secure that evidence or report unresolved. Keep a separately proven cap when format is unknown. Never classify by a long duration threshold.
* Positive integer limitLaps and finite positive durationSec in seconds are scheduled competition limits only. remainingLaps is nullable integer leader-relative laps including current, bounded by limit, independent of player or class. lapSource is nativeEx, validatedNormalized or unavailable. Validate delayed or fallback evidence against the current session before publishing. remainingSec is nullable finite nonnegative race seconds. Real running lap zero and confirmed expired time zero survive. Missing values never become zero.
* Phase is staged, running, expired, leaderFinished, playerFinished or complete. Garage before start, grid and formation show schedules with null remainders. Running publishes each qualified constraint independently. After zero preserve applicable lap evidence and zero time until superseded by finish. Never substitute positive post-flag clocks. Suppress active remainders at finish, retain separate existing class and player snapshots. Withdraw on disconnect, identity uncertainty, reset, replay seek and session change before publishing a new epoch.
* Older clients ignore the additive field. Future DASH should read once for a complete presentation unit, with independent units on each line. Two separately parsed calls cannot guarantee matching revisions. Prove a single evaluation or a native revision-consistent display before claiming atomic presentation. Keep this candidate's conservative fallback on older builds.
* CORE tests must cover every fixture in [verify.cjs](verify.cjs), actual format provenance for both identical-flag events, valid partial fields, invalid and delayed native scoring, absent and conflicting fallback, time rebound, identity churn, same-value reconnects, concurrent reads during updates, epoch retirement and unchanged fuel, finish and Snapshot groups. Review Race.* under CarOppH2H at implementation.
