# Screen matrix · ENGINEER 003H

[Design targets](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.md) · [Verification gates](Acceptance.md) · [Interface review](Dependencies.md)

E existing in the 003G package · O verified offline in code or package · I historical native idle, forced or illustrative presentation · A pending active verification · M missing implementation · B blocked on input, authority or feasibility. Codes describe different parts of a row. No I or O result proves the target. All new interactions are design-only.

RE prefixes stand for LalaLaunch.RE. Sibling names use the same prefix. Ranges and braces abbreviate actual keys. [Dashboard](../../../Dash%20Files/Lala-Race%20Engineer.simhubdash) · [003F per-field map](../2026-12-23_Race_Engineer_003F/Matrix.csv) · [003G idle keys](../2026-12-24_Race_Engineer_003G/Engineer.csv) · [Source files](../../../EngineerDisplay.cs). An inherited input may be registered without qualifying for this role. Actual live fuel requires a fresh driving subject. Plan and team observations have separate eligibility.

Trace [T1–T8](Acceptance.md) across S00, S05–08 and S11–14 and [P1–P6](Acceptance.md) across S09–14. These checks include absent or invalid preferences, two displays, restart during automatic override, rapid taps, empty history, repair zero versus unknown, observer changes and genuine repeat service. All remain open.

### S00

**Overview** · Selected target, clean position, last-lap fallback and protected alerts

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|RE.Overview.{FuelDetail,FuelLine,Ahead.Bottom,Behind.Bottom}, RE.Message, RE.Acknowledge|
|Source and role|EngineerOverview / EngineerDisplay · team, current class rank|
|Open risk|Target can rotate away. Missing denominator still leaves separator.|
|Owner|Engineer UI and alerts|
|Evidence|E O I A M · [Behind and all main routes](../2026-12-24_Race_Engineer_003G/00.jpg)|
|Next test|Drop count then rank. Cross fight cutoff on both sides. Combine urgent fuel, BOX and traffic and retest acknowledgement.|

### S01

**Race Plan** · Four starts in the header basis, patterns, Follow status and lapping

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|RE.Plan.{Mode,Stops,TargetSec,OffsetSec,Drivers,Engineers,Tyres}, Row1–4.Start, BoxSec, LossSec|
|Source and role|EngineerPlan / EngineerTrial · detached plan or fresh followed team|
|Open risk|Local starts can disagree with UTC. No validated pattern classifier or both lapping projections.|
|Owner|Engineer plan, timing owner|
|Evidence|E O I A M B · [Rotation clipped](../2026-12-24_Race_Engineer_003G/01.jpg)|
|Next test|Cross midnight and DST. Try a hold, detached revision, long crew names, partial last row and a terminal stop.|

### S02

**Current Stint** · Progress, duty versus driving, thresholds and historical comparisons

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|RE.Points, StintPoints, StintPartial, StintElapsedSec, StintRemainingSec, History.{Previous,Driver,BestTeam}|
|Source and role|EngineerHistory / EngineerSession · observed driver under team entry|
|Open risk|Incomplete intervals, unknown limits and unqualified incident policy.|
|Owner|Engineer history and #931|
|Evidence|E O I A M B · [Signed comparisons](../2026-12-24_Race_Engineer_003G/02.jpg)|
|Next test|Repeat a driver, pit, hand over and reconnect. Check in-box arithmetic, valid progress and partial coverage.|

### S03

**Weather** · Six cards, trend precision, real intensity, FROM wind and simulation solar events

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|RE.TrackC, AirC, TrackChangeC, AirChangeC, RainPercent, Surface and raw WindVel, WindDir, RelativeHumidity|
|Source and role|EngineerEnvironment / DataCore · coherent session, either role|
|Open risk|Missing continuity, intensity thresholds, wind convention and solar time authority.|
|Owner|Engineer environment and shared time owner|
|Evidence|E O I A M B · [Trends and raw wind](../2026-12-24_Race_Engineer_003G/03.jpg)|
|Next test|Test ±0.49 and ±0.50 °C, interrupted coverage, damp without rain, cardinal winds, midnight and acceleration.|

### S04

**Track Map** · Native modes, averages, original field and genuine occupancy

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|EngineerCircuit · RE.Valid, Driving, StartingAverage, LiveAverage, Occupancy, StartingField|
|Source and role|EngineerEnvironment / native map · verified field, heading driver only|
|Open risk|No verified observer marker, starting roster after late join or WATCH tint capability.|
|Owner|Engineer and Dashboard Dev|
|Evidence|E O I A B · [Heading unavailable](../2026-12-24_Race_Engineer_003G/04.jpg)|
|Next test|Compare qualifying grid and late join, transit versus stall, driver swaps, camera changes, wet surface and headings.|

### S05

**Racing Ahead** · Class versus physical opponent, pace, identity, WATCH and status

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|EngineerAhead · RE.Ahead.ThreeDeltaSec, RatingDelta, SafetyDelta, ObservedStops, Notice and Physical.Ahead.Gap|
|Source and role|EngineerCompetitors / Comparisons · fresh team, Opponents order or CarSA spatial|
|Open risk|Lost rank must withdraw race only. Car type, physical history and WATCH incomplete.|
|Owner|Engineer and Opponents|
|Evidence|E O I A M · [RACE / TRACK](../2026-12-24_Race_Engineer_003G/05.jpg)|
|Next test|Change class rank and camera separately. Test 1350, unlike licences, substitution, pit entry and invalid pace.|

### S06

**Our Car and H2H** · Preserve the selected mode through expansion and return

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|EngineerDuel / H2HStratDash · RE.RoleKnown, Driving, Observer, Subject, Race, Physical and PB.*|
|Source and role|EngineerComparisons / existing H2H · driving versus verified team observer|
|Open risk|Mode retained across sizes is missing. Advanced sector evidence needs a read-only interface.|
|Owner|Engineer, H2H and LapReference|
|Evidence|E O I A M B · [PB expanded to RACE](../2026-12-24_Race_Engineer_003G/06.jpg)|
|Next test|Expand and return every mode. Swap A→B→A, wet→dry, change camera and lose rank. Check sparse sectors and late join.|

### S07

**Racing Behind** · Mirror 05, distinguish race versus physical and retain the entry

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|EngineerBehind · RE.Behind.GapSec, ThreeDeltaSec, Licence, Tag, Notice and Physical.Behind.Gap|
|Source and role|EngineerCompetitors / Comparisons · same-class race and physical roles|
|Open risk|Physical evidence can survive rank loss. WATCH, type and status coverage remain incomplete.|
|Owner|Engineer and Opponents|
|Evidence|E O I A M · [Inactive Behind passed](../2026-12-24_Race_Engineer_003G/07.jpg)|
|Next test|Repeat the Behind hit test, clear and masked. Reverse closing pace, swap driver, change target and test notice expiry.|

### S08

**Class Leaderboard** · CLASS, TRACK, three WATCH entries, clocks and revalidated drill-down

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|EngineerOrder · RE.Board1–8.TeamName, Driver, ThreeDeltaSec, Notice, Status and Board1Us…Board8Us|
|Source and role|EngineerDisplay / Opponents · class order, CarSA physical all classes|
|Open risk|Stale rows, missing numbers, duplicate leader and unsafe selection.|
|Owner|Engineer identity and CarSA|
|Evidence|E O I A M · [Ellipsis and bare #](../2026-12-24_Race_Engineer_003G/08.jpg)|
|Next test|Pin our leader once. Try a fourth star, row reorder under a tap, class change, substitution and sparse TRACK.|

### S09

**Estimated Fuel and Stint** · Target versus observed burn, reach, reserve and original report

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|RE.Target, Mode, ReachPush, ReachNormal, ReachSave, Reserve, Confirmed, ConfirmedLap, AgeSec, Reminder|
|Source and role|EngineerOperations / fuel owner · measured driver or clearly sourced team estimate|
|Open risk|No comparable observed delta by default. Manual burn is not actual. Do not infer a lost confirmation lap.|
|Owner|Engineer and Fuel Model|
|Evidence|E O I A M · [Simultaneous reach example](../2026-12-24_Race_Engineer_003G/09.jpg)|
|Next test|Check true zero versus absent, 1199/1200 s, no report, unknown one band, mixed provenance and a cold reload.|

### S10

**Update Fuel and Burn** · Persistent edits, ±0.05 L/lap, independent reserve and explicit confirmation

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|RE.Preview, LitreUp/Down, BurnUp/Down (±0.10 now), Apply, Cancel. RE.Revision and PreviewBurn|
|Source and role|EngineerOperations.Confirm / EditToken · fresh matching team, valid progress, off lane|
|Open risk|Future transaction is absent. Shared reserve writes blocked pending interface review.|
|Owner|Engineer operations, Strategy if shared|
|Evidence|E O I A M B · [Idle exits only](../2026-12-24_Race_Engineer_003G/10.jpg)|
|Next test|Exercise both exit contracts separately. Move 0.5 lap at 3.00 L/lap from 25 L. Keep original 25 L and only one reduction to 23.5 L.|

### S11

**Next Pit Stop** · Four service rows, two forecast horizons and matched outcome

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|EngineerStop · RE.FuelAdd, Tyres, ToggleServices, ServiceRule, LaneLossSec, BoxSec and LossSec|
|Source and role|EngineerOperations / PitServiceTimeModel · team plan, driver-only predictor|
|Open risk|Missing forecast interface, setup evidence, fitted tyre history and forecast-to-actual link.|
|Owner|Engineer and shared Pit / Opponents|
|Evidence|E O I A M B · [Local service layout](../2026-12-24_Race_Engineer_003G/11.jpg)|
|Next test|Check 24 s lane plus 34 s box equals 58 s. Test sequential, simultaneous, NEC, unknown repair, plan edits and late exit.|

### S12

**Adjust Pit Plan** · Immediate services, direct ZERO/MAX, repair, feasible headroom and advisory slack

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|RE.ZeroMax, AddUp, AddDown, RepairAvailable, Repair, ToggleServices, TyreServiceSec and RefuelSec|
|Source and role|EngineerOperations / PitServiceTimeModel · local request, no dispatch|
|Open risk|Headroom, repair count, limit provenance and model slack need contracts. Unknown selected repair cost withholds time.|
|Owner|Engineer and Pit model|
|Evidence|E O I A M B · [Return reached 11](../2026-12-24_Race_Engineer_003G/12.jpg)|
|Next test|Try 48/60 L with fixed 20 L, full, zero and missing capacity. Remove unavailable repair, clear and select, alternate wetness and tap once.|

### S13

**Automatic Pit** · Visit popup, progress and two repairs, class result plus all-class merge

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|RE.AutoPit, PitPopup, DismissPit, Lane. EngineerStop / REVisit, Pit.Box.Active, PitExit.Valid and REPanel=3|
|Source and role|EngineerDisplay / Pit observation · per-visit team evidence, each observer field independent|
|Open risk|Scalar repairs, phase, progress, crew fuel, repeated visits and all-class merge need qualification.|
|Owner|Engineer, shared Pit and #903|
|Evidence|E O I A M B · [Editor plus forced mask only](../2026-12-24_Race_Engineer_003G/13.jpg)|
|Next test|Lane-only, missing feed, two zeroes, one unknown, role swap and second genuine visit. Verify masks, Adjust and stale-time reset.|

### S14

**Widget Gallery** · Four inert previews, ordinary drill-down and two durable manual preferences

|003G evidence and decision|Trace|
|---|---|
|Existing binding / action|REPanel, RELocked, RE.WideTraffic, RE.TrafficScale, LalaRE003View1–4, RE.Ahead / Behind.Sample1–5|
|Source and role|Root variables / EngineerTraffic / EngineerDisplay · display selection, role-gated data|
|Open risk|No durable pair, WATCH, ordinary graph routes or qualified all-class exit. Avoid pulse replay and preview writes.|
|Owner|Engineer presentation and settings owner|
|Evidence|E O I A M B · [Four choices and zoom](../2026-12-24_Race_Engineer_003G/14.jpg)|
|Next test|Select ±25 s then Trend. Visit, dismiss, exit, restart, switch to Live. Repeat with manual Pit Exit and two renderers.|
