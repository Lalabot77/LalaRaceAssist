# Race Engineer 003C · Detail pages 05–14

23 December 2026 · UKSIM · [Draft #1014](https://github.com/Lalabot77/LalaRaceAssist/pull/1014) · OWNER REVIEW · #881 / #904

The owner's [ten illustrations](../Reviews/2026-12-23_Race_Engineer_003C/README.md) replace the 05–14 arrangements and interactions in [v0.2](Race_Engineer_Technical_Briefing_v0.2.pdf). The pack's 07 is the agreed mirror of 05. Preserve [v0.3 Overview](Race_Engineer_Overview_Technical_Briefing_v0.3.pdf) and [003B](Race_Engineer_003B.md). Artwork and static editor text are examples. Actual values require qualified sources. The proposed follow-ups below require separate owner approval.

## Ownership and presentation

The dashboard consumes Race Engineer (RE) publications. Opponents supplies racing order, CarSA spatial context, the existing lap references supply driving comparisons and Engineer owns local service intent and manual fuel reporting. No new plugin property, action, lifecycle, setting, shared calculation, simulator command or change to Follow, learning, Strategy or fuel accounting. Keep #903, #904, #919 and #929 open. Retain #931 incident requirements and both TASK 002 production holds.

Use [HMI colours](HMI_Design_Standard.md), Roboto, rounded card surfaces and cyan title bands. Dashes mean unavailable. Estimates use violet. Keep red and green comparisons independent of distance signs. Ordinary pages share the 903-pixel alert mask and upper-right RETURN. Automatic pit has its own 903-pixel mask so DISMISS remains reachable. The existing Overview mask still covers all four header taps. No new command can originate from a warning.

REAL is UTC HHmmZ. SIM is simulation time HHmm. Use the existing EngineerClock on Fuel and Gallery. Selectors, Apply, Adjust and Dismiss need the remaining headers. Retain 003B's compact Overview clocks. The optional zone setting still requires an Engineer-owned preference and conversion at the represented instant, including DST. No reinterpretation of plan starts.

## 05 and 07 · Racing Ahead and Behind

The RACE selector uses RE.Ahead or RE.Behind and the matching Overview identity and distance. The signed distance retains lap context and uses + ahead and − behind. Pace is opponent minus ours. Negative is red on either page. Positive is green. Show FightLaps only for closing pace, positive ahead or negative behind, with a current gap and no lap offset. Neither page calculates a new intercept. TRACK uses RE.Track.Ahead1 or Behind1 and withdraws the racing comparison. The driver on the racing page must never become the assumed physical target.

The matrix displays the opponent's LastLap, our Overview.Last, LastThreeSec, StintAverageSec and BestSec. Read a rival's formatted last three only from a Board row matching both published position and car number. Do not subtract rounded display strings. The approved pace card currently shows the qualified delta alone. Last stop loss, tyre age, absolute pace, comparable deltas, rival stint history, team, model and ratings lack the required complete contract.

**Proposed follow-up.** Extend the existing Engineer projection with one identity-checked summary per side. Include qualified raw pace and eligible samples, matching reference deltas and observed service coverage. Gate rating comparisons on current driver, discipline and licence data. Higher rival iRating is red and higher rival SR is green. Unknown tyre service stays unknown. Require an independent physical-identity match before offering a TRACK comparison.

## 06 · Our Car

The compact RACE, TRACK and PB selectors instantiate the existing h2hrace, h2htrack and h2hdelta files. PB retains all existing LapRef scopes, including session and profile comparisons. The stored children and full-screen wrapper are unchanged. RE.Driving gates the embedded references. The main body opens the legacy full reference. The middle lower card opens Current Stint. The outer cards use the same qualified fights as 05 and 07. A positive last-lap delta against stint best is red and a negative value is green. Retain the unknown incident denominator.

## 08 · Class Leaderboard

CLASS uses the full-width eight-row Board window. The first row distinguishes the leader and BoardNUs controls the white team highlight. Keep signed gaps, eligible last three, pace deltas, PIT and OUT. Team stint laps use RE.StintLaps. TRACK offers the existing expanded five-ahead and five-behind physical list around the team. Use this list to identify a marker hidden by a closer car.

**Proposed follow-up.** Add a stable entry key, verified team label, stint length and scoped best-lap status to each published row. A drill-down needs a local selection action that revalidates generation, car and active driver. Rows are read-only until that exists.

## 09 and 10 · Fuel and confirmation

Keep RE.Target in the 09 title even when unavailable. The two fuel cards and UPDATE FUEL & BURN invoke Preview and open Confirm. Display FuelSource, BurnSource, Reserve, the three burn choices, selected Reach, PitLap, StintRemaining, Confirmed and AgeSec. Present PUSH, NORMAL and SAVE as the existing local actions. Only the selected mode gets a reach figure. Preserve the difference between manual, measured, inherited and estimated values. No ASSUME FULL workflow.

On 10, LitreDown/Up, BurnDown/Up and Preview change or reload the existing draft. Apply remains explicit. Its owner checks the generation and revision and corrects for distance travelled. RETURN and WIDGETS both send Cancel before leaving. The draft never inherits the active reach. Reload after a rejected or stale edit.

**Proposed follow-up.** Publish all three reaches, the original confirmation lap and two preview fields for the current edit token from the same Engineer operation snapshot. Use the existing StintFuelMath path. Withhold on stale token or invalid progress. Avoid a second fuel solver.

## 11–13 · Services and pit visit

11 and 13 share EngineerStop. Top cards use ZeroMax, Tyres and ToggleServices. BoxSec and LossSec are existing estimates. Read-only setup and exit slots remain visible in the approved order of Behind, Our Car, Ahead. Selecting the header control on 11 opens Adjust. Its RETURN goes back to 11. The next RETURN goes home.

12 uses ±1 L, compound cycling, tear-off, available repair and all-service controls. Changes are local and immediate. ZeroMax is a toggle. MAX is enabled from a finite amount, ZERO from MAX. From a custom quantity select MAX then ZERO. This two-step path needs careful checking because the intermediate selection takes effect immediately. A direct zero from a custom amount needs an idempotent Engineer action. A selected repair can still be removed if availability changes. CLEAR ALL suppresses services. SELECT ALL restores MAX, the retained compound and tear-off and never enables repair.

13 retains AutoPit with PitPopup, native overlay roles and visit-specific DismissPit. The upper-right control replaces RETURN. A read-only lane footer replaces WIDGETS. No automatic service command is introduced.

**Proposed follow-up.** Reuse existing timing components to publish lane transit, tyre and refuelling durations separately, without inferring sequential work from total loss. Qualify ABS, traction control and brake balance by car, role, availability and units. A separate single Engineer exit projection should supply current class order, estimated rejoin position, neighbours, deltas and uncertainty for 11, 13 and 14. Withdraw it on a stale order, unsupported loss or coverage gap. No optimisation under #929.

## 14 · Graphical widgets

Four full-column touch areas return to Overview. Live and Wide select ±5 s and ±25 s through the existing RE.WideTraffic and TrafficScale pair. The selected class view is the published Board window in order with numeric gaps. The rejoin view displays its unavailable state pending the exit contract. The traffic header remains a scale toggle. WIDGETS opens the gallery from ordinary strip pages. On 13 it is absent.

REPanel is a root dashboard variable, shared through native widget inheritance. The four uniquely named graphical inputs select a panel without keyboard simulation or new plugin actions. The gallery overrides variables only for its fixed preview instances. On a scale change the root returns to physical traffic. Navigate away and back to verify the selection. No persistent user setting or device isolation is claimed. Raw graphical inputs can be shared between renderers. A very short pulse can fall between sampled frames, particularly on a repeat choice. Confirm SELECTED visually. If tablet tests reproduce a miss, request an atomic Engineer-owned display selection and readback before acceptance.

Signed gap maps to the original 270-pixel half range. Anchor ticks keep their physical coordinates. Filter out-of-range labels, protect a 37-pixel half-band around our car, then accept labels in reverse published draw order at a minimum 33-pixel separation. The late conflict and nearest priorities remain upstream. A compact separate line repeats the highest-priority in-range verified threat with its signed gap even when its label would collide with OUR CAR. Do not move labels to manufacture separation. The full list remains available under 08 TRACK. Check flicker, colour, tablet target sizes and performance under representative load.

## Review boundary

See the [consolidated draft](Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.md), [verification](../Reviews/2026-12-23_Race_Engineer_003C/README.md) and [identities](../Reviews/2026-12-23_Race_Engineer_003C/Identities.md). Any added data or action contract requires separate approval. No production merge, release or Daytona acceptance.
