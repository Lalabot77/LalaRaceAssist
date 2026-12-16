# Screen coverage · 16 December v0.2

## Verification record

The matched comparison uses accepted main 2950829 and the archived Package 2 candidate 2295edd. The Package 3 changes are downstream presentation, tests and documentation. The graphical check uses 7d1ff63 and the corrected 0a29a15. Do not extrapolate from these windows to full endurance or connected driving.

|Level|Result|Scope|
|---|---|---|
|Compilation|PASS|Visual Studio MSBuild 18.12.3 Release / Any CPU, C# 7.3, .NET Framework 4.8|
|Automated logic|PASS|156 Engineer checks, 23 packaged driver and Strategy cases, 4,269 frame adapter, 856 Strategy checks and 14,976 additional cases and comparisons|
|Static and integration|PASS|189 referenced properties, 20 local actions, 264 NCalc expressions, 16 screens with 1,211 items, four embedded definitions, compiled WPF exercise. Property Snapshot list reviewed. New RE cells use CarOppH2H.|
|Manual SimHub|PARTIAL|9.13.11 WPF renderer, real 1× controls, spotter and offline navigation. No full race or device coverage.|

### Driver comparison · #901 and #902

All 1,900 settings and installed dashboard files matched by hash at the start of each run. Used identical recording starts and order, normal recorded timestamps and four rolling snapshot groups (Fuel/Strategy, Pit/PitExit, Shift Assist and Raw Debug) at a nominal 2 Hz. Candidate tracking enabled. Aligned on session time within 250 ms, inside the common segments. Playback stop times varied by several seconds. This is a matched window, not a frame lock.

* Daytona team driving, about six minutes per build. Same rejected opening crossing, then three accepted dry laps with identical reported pace, confidence and sample progression. The dry fuel count went from five to three and dry pace from six to three on **both** builds. LalaLaunch saves the active five-lap fuel window count and the matching pace sample count, not lifetime totals. The fuel average has a separate minimum of two samples and respects the lock. Both builds also populated the same existing wet pace default. Car profiles were byte-identical at shutdown. Global settings differed only by the three Engineer keys.
* 612 matched Daytona samples. Fuel target validity and active gear stack matched. All 13 active-gear differences fell next to a gear transition. Live burn differed in 310 pairs, with stable non-transition differences below 0.004 L/lap. Four trace rows per build. Computing the mean from each build's own fuel at the first and subsequent crossings reproduced every logged dry average to three decimals. This localises the burn difference to the sampled fuel, without proving why scheduling differed.
* The remaining trace differences included stable burn, projected laps (maximum about 0.016 lap) and planner time after zero (maximum about 1.51 s). The trace and shared Strategy calculations were not edited. Recheck with a frame-matched input stream before claiming numerical parity.
* Solo offline Pit Entries, about 2 min 23 s per build. Five entries and five exits in order with at most 0.083 s difference. No stall signal in those monitor events. Rejected pit laps did not add dry samples. 130 matched samples, same target validity, target value and active stack. Five active-gear differences were near transitions. Live and push fuel estimates varied on the interrupted laps. This covers repeated crossings, not consecutive completed services, refuelling, repair or tyre learning.
* Final Exit recorded with no ERROR-level entries on either run. A sample during candidate driving reported a responsive host at about 547 MiB working set. A single observation cannot show a trend. All protected files and the original DLL were hash-verified after each test. Test-only outputs and templates were archived privately. No simulator commands were sent. Runtime lock released.

### Persistence and isolation

The added test generates one synthetic frame per event second through 24 hours plus duplicate boundary samples. It checks 36 distinct visits, 37 driver records, pit duration, pace, unassigned boundary points and clock coverage. It seeds an isolated test store, reopens it and verifies that a replay rewind cannot modify the saved history. No wall-clock duration or SimHub performance is inferred. The suite also covers pending writes, a failed store, invalid and backup files, replacement sessions, revoked command authority with fake dispatch, stale trial rejection and elapsed loss replacement.

### Visual checks and residual gates

At 7d1ff63, opened Strategy What If offline and navigated the five workspaces. Checked the dashboard schedule header, Race, Fuel, Confirm, Pit, Adjust, class table, Ahead, Traffic, scale switch, RETURN, missing values and temporary alert coverage. In the spotter segment, checked the pinned leader, signed comparisons and inverse team cells. A long class label clipped and CarSA short lapping status repeated a capped count. Corrected those in 0a29a15 and retested the same spotter segment at both scales. Confirmed the full relation once, range withdrawal, moving markers and readable long class label. Populated screenshots contain identifying details and stay private.

Still open are a matched disabled run, garage and pre-grid activity, practice, qualifying, solo racing and finish, full summaries, launch and shift cues, matched substitution and resumed learning, actual consecutive service stops, long competitor and forecast observations, shutdown under real slow storage, day/night and tablet interaction, unattended message arbitration and automatic dismissal across visits. Previous Package 2 samples and synthetic cases supplement these gaps. Connected testing remains separately controlled by #903. No release or merge approval.

## Package 3 changes from the baseline

The current [touch map](Navigation.md) supersedes the original routes below. Static integration passed across 16 screens. Runtime is reported separately.

* Overview now uses rounded edges, signed pace comparisons, direct Race Plan entry and a scaled ladder. Every standard detail page keeps its own copy of the ladder with a shared scale action. The wide Traffic display explicitly hides beyond-range bars.
* Class now has eight headed columns, a leader keyline, a separator and inverse team cells. Times use m:ss.fff. Ahead and Behind use consistent pace signs. The separate nearest physical row stays independent.
* Detail alerts stop before RETURN. The automatic overlay retains its bottom dismissal. Confirm distinguishes reload from apply. H2H has an explicit unavailable state away from the local driving seat.
* Remaining gaps include general widget gallery, native map, richer track subject selectors, stint comparison drill-down, observer rejoin and any unsupported driver references. No remaining-race or safe pit-exit projection.

## Baseline

Initial inspection of the packaged 2295edd definitions. Each row is a static check unless runtime is identified. The private design reference and recordings are excluded.

|Screen|Goal and classification|Candidate and source|Gap and proposed action|Evidence|
|---|---|---|---|---|
|Overview|Partial · four headers, six cards|RE team, Opponents, operations and CarSA|Replace slot bars, separate labels and actions|Paused renderer|
|Ahead|Partial · race or track|Class rival plus separate nearest CarSA line|Select subject only with proven details, avoid mixed comparisons|Definition|
|Behind|Partial · race or track|Same ownership as Ahead|Show opponent minus team and correct closing direction|Definition|
|Our car|Partial · identity, incidents, references|Context and session|Keep observer PB unavailable pending attributable source|Definition|
|H2H|External dependency · attributable reference|Packaged H2H widgets, driver gate|Validate subject and PB before wider use|Definition|
|Class|Partial · pinned leader and local window|Opponents order, RE rows|Split headings and cells, highlight team and leader|Package 2 window check|
|Fuel|Partial · source, reach and reserve|Operations and shared owner fuel rules|Emphasise age and estimate|Definition|
|Confirm|Implemented · local corrections|Operations preview, reload and apply|Clarify discard and apply labels|Package 2 moving correction|
|Pit|Partial · local intent and loss|Operations service choices|Exit forecast and rejoin safety unsupported without reliable subject|Definition|
|Adjust|Implemented · change service intent|Operations actions|Distinguish immediate local choices from simulator acceptance|Definition|
|Automatic pit|Partial · optional and dismissible|AutoPit, PitPopup and DismissPit|Check overlay priority and dismissal|Definition|
|Stint|Partial · pace and comparisons|Session eligible laps|Expose qualified references where available|Definition|
|Weather|Partial · track and air|Observed conditions|Native map depends on verified track and monitored marker, defer unsupported location|Definition|
|Race|Partial · time, points, trips|Engineer display|Remaining-race feasibility deferred to #929|Definition|
|Traffic|Partial · graphical gallery|CarSA physical neighbours|Scale spatial markers and label out-of-range traffic, further widgets need validated sources|Definition|
|Race Plan|Partial · upcoming schedule|Local forecast|Check legibility and distinguish plan from finish prediction|Definition|

Alert audit must retain local acknowledgement, independent driver message state and optional pit behaviour. Unsupported observer radio, flag, limiter or rejoin guidance must remain unavailable. No connected verification (#903).
