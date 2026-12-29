# Strategy System

At Go to Grid, LIVE can identify a car and track even when the session IDs are zero. A missing profile can use temporary values. Record and SimHub Replay use the same calculations for equivalent driver telemetry. An unavailable tank or race length can still prevent a plan. MANUAL keeps your selections.

**Racing DEV** · In LIVE, check the source label. A saved average can appear while three fresh matching laps accumulate. A short planner entry such as `1:26` means 86 seconds in runtime projections too. Strategy 005 DEV retains its existing fields and [MAX toggle](Pit_Assist.md#one-way-max).

This page explains the user-facing Strategy workflow in Lala Race Assist Plugin.

![Strategy tab overview](../Images/StrategyTab.png)

For a full post-install SimHub walkthrough of the plugin tabs and setup flow, see: [YouTube walkthrough (~30 min)](https://youtu.be/Ug9BRo0WRbE).

## 1. What Strategy is

**Strategy** is the main race planner. For team duties, [copy the assumptions into Race Engineer](Race_Engineer_Guide.md#race-plan-inputs). Its local schedule uses a fixed number of stops.

The Strategy planner uses two columns of inputs. The green LIVE banner shows detected car and track, session type and direct time remaining. MANUAL uses a blue banner.

It brings together:

- saved profile and track data,
- live session snapshot data,
- deterministic planner outputs,
- preset management,
- PreRace display support.

User-facing docs should treat this as **Strategy**. Older “Fuel Planner” wording belongs to technical/internal documentation only.

## 2. Strategy vs live observation

### Runtime boundary (important)
Strategy owns planner intent and pre-race guidance inputs. Runtime race-running fuel authority remains in plugin-owned runtime exports (`Fuel.*`, `Fuel.Refuel.*`, `Fuel.Delta.*`, `Fuel.RequiredBurnToEnd*`). Dashboards consume these exports and do not replace plugin calculations.


The plugin keeps a deliberate split between:

- the **live fuel and pace systems**, which observe the current session and build confidence, and
- the **Strategy planner**, which creates a stable race plan from selected inputs.

That split is intentional. Stable planning should not drift every lap just because live conditions are still settling.

## 3. Planning modes

The Strategy page has two upper input layouts. Planning Mode starts at **LIVE** each time SimHub starts and is not saved.

Refresh Calcs, Save All to Profile and the modified indicator sit between the input cards and Calculated Strategy in both modes. Refresh recalculates the current plan. Save All keeps the existing profile and condition rules.

In **Calculated Strategy**, check the first line for your laps and required stops. Scroll the **STINT** and **STOP** rows to inspect later services. The summary stays above those rows when the plan changes. P1 has its own stop count. A **Conditional** line shows the full alternative if the race runs longer.

### Compare fuel saving with time loss

Expand **Fuel Save vs. Time Loss** below the stint breakdown. Set the fuel saved per lap (0 to 1 L) and estimated time lost per lap (m:ss.fff). Start with 0.10 L and 0:00.250 or enter zero to test no penalty. An incomplete penalty clears the Saving column until corrected. The simulator starts collapsed and remembers its last open or closed state after normal shutdown. It never applies a plan or saves your trial inputs.

Read **Standard** and **Saving** side by side. Saving assumes the same effort every lap against the same reference leader. Check racing laps first. Fewer laps also reduce fuel use. When distances differ, compare the expected laps down and fuel breakdown instead of elapsed times. Funded laps include extra coverage where indicated. A conditional stop applies only if the race extends.

For equal distances, **Net time** includes both driving and pit losses. Saving 30 seconds in the pits over 25 laps allows 1.200 seconds per lap before the benefit disappears. This estimate assumes those laps and stops stay fixed. A warning explains when finish uncertainty prevents a verdict.

### LIVE

Green **(live)** marks current lap pace or leader delta. Green fuel source text means the selected burn comes from live learning. Each value can switch independently. Profile and other fallbacks stay neutral. During a condition change, a pending average can carry the previous burn until a matching sample arrives. Formation fuel, contingency, pit lane loss and tyre time show up to two decimals. If validation blocks a plan, ignore the zero totals and **No stops** until the missing input is available.

### Reading a timed plan

**Expected laps down** compares your predicted racing laps with overall P1. Zero means you expect to finish on the same lap. Changing the fuel-saving comparison leaves the base forecast alone. Both race formats show this estimate when the plan is valid.

**Predicted laps lost** lists up to three completed laps of your race. For example, `L19, L41, L57 (+41 further)` means a predicted 44-lap deficit. If you fall two laps behind on lap 38, recover one during the leader's stop and stay two behind from lap 41, the second event is L41. Two losses can share a lap. Use these as rough timing estimates. They cannot tell you where a pass will happen or when a faster class will arrive.

Strategy estimates when overall P1 will cross at or after time runs out. You finish on your first crossing at or after that point. A faster class can therefore affect the forecast. The planner assumes similar tanks and pit service across the field, so check multiclass estimates carefully.

**Race** is fuel for complete predicted laps. **Finish** is what you expect to have left, including your chosen **reserve** and any extra **coverage**. For example, at exactly 20 minutes with 100 s laps and 3 L/lap, the prediction is 12 laps and 36 L. With room in the tank and no other allowances, the plan supplies 39 L in case timing requires lap 13. A **Conditional** line shows the longer case if it would need an extra stop. Check it before committing to your last fill.

Pit delays affect which crossing finishes the race. The driving time after zero excludes any part of those delays after expiry. Exact iRacing flag thresholds remain uncertain. Check wet estimates against actual wet laps.

LIVE uses detected car and track identity, live lap pace and pace-versus-leader information when available, and the existing live fuel AVG/ECO/MAX choices. Before live learning becomes authoritative, matching profile values can seed the plan. The selected AVG/ECO/MAX basis remains selected as its effective source changes; the source helper identifies the current calculation value. Telemetry can take time to settle; the page shows waiting or fallback status while values are unavailable.

The current live race definition takes priority over the selected preset's race definition. The current live maximum tank takes priority over the preset's tank assumption. When either live value is unavailable, Strategy can use the corresponding valid preset value. Other preset assumptions continue to apply. Stored preset values are left intact.

### MANUAL

MANUAL keeps the selected car profile, track, and planner values independent of session detection. Selecting a profile or track loads its saved values. You can leave both selectors blank and enter lap time, fuel burn, and maximum fuel yourself. Live detection and learning continue in the background but do not fill or replace these planning inputs.

Manual Race Basis has three choices: **Preset**, **Lap-Limited**, and **Time-Limited**. Preset owns race type and length only when selected. Choosing Lap-Limited or Time-Limited makes the corresponding manual race-length input authoritative; the selected preset can still supply other assumptions.

Presets remain available in either mode. Stint Plan is a PreRace display intent setting; it does not control planner or runtime fuel authority.

### Correcting Fuel per Lap

Enter more than 0 and up to 50 L/lap. Both `3.1` and `3,1` work. If you clear the field, enter zero or leave a decimal unfinished, Strategy shows a warning and clears the previous plan and simulator comparison. The zero cards and **No stops** carry no recommendation while the warning is visible.

Finish typing to recalculate. **Refresh Calcs** keeps the current text. **Save All to Profile** leaves the saved fuel average unchanged if the entry is invalid and confirms that it skipped that value.

## 4. What LIVE information means in practice

LIVE shows detected car, track, tank capacity, track state, average lap time, and pace-versus-leader as read-only information. Track Condition offers Auto, Dry, and Wet: Auto follows valid current-session tyre telemetry and reports waiting when unavailable; Dry/Wet remain explicit overrides until changed or Auto is selected. Fuel per Lap retains AVG/ECO/MAX controls and existing live learning. The current valid live pace value uses the existing three-sample planner gate; otherwise the displayed/calculated lap time falls back to the selected condition's profile value or a valid SimHub estimate. Live leader delta, including a measured zero, takes priority; a stored track delta is used if live leader pace is unavailable. Invalidated live lap/fuel values fall back to valid profile data or become unavailable; they are not reused from a previous session.

MANUAL Track Condition offers only Dry and Wet. It starts deterministically on Dry, remains user-owned through session changes, and is never changed by telemetry.

## 5. Why confidence matters

The plugin does not blindly trust every lap. Confidence exists because:

- pit laps are different,
- incident laps can poison the data,
- early laps are often noisy,
- wet and dry conditions need separate treatment.

Until confidence builds, saved profile values may still be the safer planning basis. For the fuel-learning side of that story, see [Fuel Model](Fuel_Guidance.md).

## 6. Presets

Presets are part of the Strategy workflow.

### Current preset flow

- Choose a race preset from Strategy.
- Open **`Presets...`** to create, rename, edit, save, or delete presets.
- Return to Strategy to apply and use them.
- The Preset Manager popup now uses the same working ComboBox behavior as the main Strategy page, keeping the selected value readable against the dark theme without breaking dropdown selection.
- Editing a preset and saving a different field preserves its Stint Plan. The embedded Sprint 20m default uses No Stop; existing user preset files continue to load as-is without merging shipped defaults.

There is no separate top-level Presets tab.

### What presets are good for

Use presets for repeatable race assumptions such as:

- laps vs timed race format,
- contingency,
- tyre-change time,
- max-fuel assumption,
- preferred PreRace mode.

## 7. Track-scoped planning values

Some planning values belong to the current track/layout record rather than the whole car profile.

That helps prevent carrying the wrong assumptions between venues. Examples include:

- wet multiplier,
- pace delta to leader,
- fuel contingency settings.


### Reading a lap-limited plan

Enter the winner's distance from 1 to 100,000 whole laps. The planner times overall P1 and your necessary fuel stops separately. You finish at your first crossing at or after P1 finishes, or on reaching the winning distance yourself. For example, at 95 s for P1 and 100 s for you, 19 prescribed laps need all 19 laps of fuel. At 3 L/lap that is 57 L before allowances.

If you tie the leader's finish while a lap or more down, the planner can carry fuel for the next lap with the same stops. A possible extra visit appears as **Conditional**. The breakdown distinguishes funded laps from racing laps. Never subtract predicted laps down from the fuel total.

A no-stop plan starts with exactly the fuel needed. A stopped plan starts full and deducts formation fuel once. Each **Add** figure is the extra fuel to put in at that stop. Fuel still aboard counts towards the next stint.

Contingency is the fuel you want left at the finish. If it forces another stop, the planner balances the last two stints as closely as the tank allows. For example, 19 laps at 3 L per lap with a 30 L tank, no formation fuel and a 6 L reserve gives 10 + 5 + 4 laps. Add 30 L, then 3 L. You finish with 6 L.

If the planner shows an error, check that the first racing lap fits after formation and the final lap fits with the reserve. Cleared stop figures during an error are unavailable estimates.

## Pit Service Regulations

Strategy includes a manual **Pit Service Regulations** selector. It is a strategy/preset assumption, not an automatic series detector.

- **Default:** fuel then tyres, sequential service.
- **IMSA:** fuel and tyres together, simultaneous service.
- **NEC:** fuel and tyres together, simultaneous service, with the selected car profile's **NEC Refuel Rate Factor (%)** applied to the normal refuel rate. A factor of `100%` means no restriction; `75%` means refuelling is modelled at 75% of the normal profile rate.

Race Presets persist this selection. Existing/legacy presets without the field load as **Default**. The plugin does not infer IMSA/NEC from series name, preset name, track, car, or session metadata. Runtime boxed-stop prediction and Strategy stop modelling use the same shared service-time authority so `Fuel.Live.TotalStopLoss`, PitExit prediction, and planner stop timing stay aligned. Stationary service time is not treated as additional race-driving time for fuel-to-end projections, so choosing a slower refuel regulation can increase stop-loss/PitExit timing without inflating `Fuel.Refuel.*` targets by itself.

## 8. PreRace

PreRace belongs under the Strategy story because it helps the driver understand the planned situation before the start.

Its role is intentionally limited:

- it is **display-oriented**,
- it is for **on-grid/pre-start guidance**,
- it does **not** replace Strategy calculations,
- it does **not** change the live fuel model.

PreRace status contract (dash-facing):
- `StatusText` now reports explicit outcomes (`NO STOP OKAY`, `SINGLE STOP OKAY`, `MAX FUEL REQUIRED`, `STRATEGY MISMATCH`, etc.).
- `StatusColour` publishes `green` / `orange` / `red` so dashboards can style the state without re-implementing logic.
- In `Auto`, PreRace first classifies the required strategy from stints (`<=1.0 no-stop`, `<=2.0 one-stop`, `>2.0 multi-stop`) and then evaluates status as that required strategy; Auto does not inherit manual mismatch warnings.
- In `Auto`, fuel-per-lap selection is live-stable first; when stable live fuel is unavailable it now falls back to selected planner fuel (`FuelCalculator.FuelPerLap`) before profile/generic fallback.
- In non-Auto modes, planner/live combo or race-definition mismatches are shown as an **orange caution** (`STRATEGY MISMATCH`) only when planner/live inputs are comparable; transient unknown values do not trigger mismatch.
- `FuelDelta` is now live for grid workflow:
  - required one-stop path uses `(current fuel + requested add) - total fuel needed`,
  - no-stop/multi-stop paths use `current fuel - total fuel needed`.
- One-stop feasibility now uses pit-stop refill capacity (`fuel still needed > effective stop-fill capacity` => red `ONE STOP NOT POSSIBLE`) before normal underfuel/overfuel checks.

## 9. What users should trust

Once the system has enough clean data, users should usually trust:

- the Strategy outputs,
- the stable fuel basis,
- the saved track data they have validated and locked,
- the profile data that has been learned and reviewed.

If Strategy looks repeatedly wrong, the usual causes are:

- poor live confidence,
- stale or bad saved track data,
- a profile value locked too early,
- a mismatch between live observation mode and stable planning intent.

## 10. Practical workflow

### Before the race

- Check the selected profile and track.
- Pick the right preset if you use presets.
- Select LIVE to plan from the current session with preset fallbacks, or MANUAL to own the planner inputs yourself.
- Confirm tank assumptions and contingency look sensible.
- Use PreRace for on-grid context only.

### During the race

- Let the plugin keep building live confidence.
- Avoid constant planner tweaking unless something is clearly wrong.
- Use the strategy displays as stable guidance, not as a reason to chase every lap.
- For end-of-race fuel pacing, prefer plugin-owned tactical guidance:
  - `Fuel.RequiredBurnToEnd*` for burn-to-end/state/source,
  - `Fuel.Delta.Litres*` tactical deltas (now contingency-protecting on the required-to-finish side).

### After the race

- Review anything that looked repeatedly wrong.
- Relearn only the affected saved values when needed.
- Keep good locks in place once validated.
