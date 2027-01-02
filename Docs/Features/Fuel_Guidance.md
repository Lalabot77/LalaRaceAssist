# Fuel Model

### Racing DEV · Reading the race distance

A lap race can have a long administrative clock. Use the remaining race laps to check fuel to the finish. If both limits count, a genuinely shorter time limit can reduce the estimate. The number of stops needed for fuel can differ from the stops in your plan. Check fuel on board and the selected consumption rate before interpreting zero stops.

The simulator can score a lap shortly after you cross the line. The live average needs three qualifying laps and can update a little later. An unconfirmed time is left out. Earlier saved estimates can still appear while the live window fills.

### Fuel during a stop

**Racing DEV candidate** · [Service bindings for dashboard authors](../Subsystems/Strategy/Fuel_Service_Guidance.md) separate requested fuel, measured fuel added and estimated fuel still to come. Existing dashboards keep their current bindings.

The [new display fields](../Subsystems/Strategy/Service_Display.md) compare the enabled request with room in the tank before service. For example, requesting 20 L with 12 L free gives 8 L excess. Treat assumed capacity as an estimate. A positive race margin can coexist with an oversized request. After a disputed approach, use the current request and measured addition separately until the next visit. During service watch measured litres added. The margin may disappear between fuel updates or after an edit. STBY displays the normal consumption margin without selecting a strategy. After departure the actual margin waits for fresh fuel guidance. Check tyre fitting, repairs and delivery completion with the crew.

If the tank starts at 12 L and the crew adds 8 L, the tank already reads 20 L. For a confirmed 20 L request with room to spare, another 12 L would put you at 32 L. Check the tank and crew confirmation when estimates disappear. Fuel delivery can pause while tyres are still being changed. Zero remaining alone cannot confirm that the stop is finished.

### Reading the fuel figures

Current shows the margin on board. Plan includes the full enabled request, even when it will not fit. WillAdd includes only what fits now. None tells you how much more fuel the crew will deliver during a stop. A minus sign means a shortage. Reserve is included once in the litre margins. Pit lap margins use laps and exclude that tactical reserve.

A capacity estimate can support a degraded WillAdd figure while MAX stays unavailable. A measured empty tank is zero. Setup fuel is a preparation estimate. Without supported burn there is no endurance estimate. SAVED can use simulator burn when the matching profile average is missing. A derived PUSH or SAVE rate is an estimate. In qualifying, tank endurance does not guarantee timed attempts or a return lap.

[Dashboard data and availability](../Subsystems/Strategy/DASH_003_Fuel_Contract.md)

The two fuel readings can differ by up to 0.02 L, including a difference of exactly 0.02 L at the precision supplied. If only one reading is zero, the plugin treats the measurement as unavailable.

This page explains the driver-facing fuel-learning model in Lala Race Assist Plugin.

![Fuel model and strategy fuel context](../Images/StrategyDashFuelMidStint.png)

For a full post-install SimHub walkthrough of the plugin tabs and setup flow, see: [YouTube walkthrough (~30 min)](https://youtu.be/Ug9BRo0WRbE).

## 1. What the fuel model does

The fuel model learns how much fuel your current car uses in the current conditions, then turns that into a trustworthy basis for Strategy and race support.

It exists so the driver is not forced to guess fuel burn from one noisy lap or from stale memory.

## 2. How fuel use is learned

### Learn, validate and lock

1. Run several representative laps in practice. Compare the fuel used per lap with the track profile for the same conditions. Validate dry and wet separately.
2. Enter the pit lane from the track and take a steady fill in the box. Compare **Profiles → Settings → Refuel Rate** for the active car with the litres delivered divided by seconds of fuel flow. Exclude repair time. A 10 L fill over five seconds suggests about 2 L/s.
3. Once the figures are representative, lock the track condition and the car's refuel rate separately. Unlock only the value you want to retrain. Check the profile after restarting if a save warning appeared.

**Reading a stop.** Keep your validated rate locked. Pit Debrief and Session Summary still use the measured tank rise, even for a short top-up or a failed profile save. A complete observation with no rise means zero. If Debrief says `FUEL UNKNOWN`, the race CSV leaves added fuel, total burn and all-laps average empty. Keep driving through pit exit before stopping a recording. After a [confirmed restart](Pit_Assist.md#completed-stop-debrief), the previous fuel result clears. The next visit needs its own measurement.

**Repeating a race in replay.** Start on the grid and let the recording run through green before the first completed lap. That lets Fuel Guidance process low lap numbers again. In a continuous positive-ID session a seek alone cannot rearm previously processed laps. A clock reset in a zero-ID session can start a new temporary observation. After a seek, return to the track before entering the pits for a fresh measurement. A pause with unchanged telemetry does not create a second learning opportunity. Keep the same profile locks in replay.

SimHub Replay calculates fuel and pace without automatically updating an unlocked profile. Use connected practice for permanent learning. Returning to the car with a different tank level does not qualify. A stop offers at most one rate sample, even if flow resumes after a long pause. A separate visit can qualify within 20 seconds.

A lock protects a saved assumption. Fuel delivered still matters whether or not the stop teaches a rate. The current Summary can misstate additions, especially on split fills or closely spaced stops. Check the tank change when reviewing those stops.

### Fuel use per lap

The plugin learns fuel use gradually from accepted laps. In practical terms, that means it is looking for laps that represent real running instead of obviously misleading ones.

Early on, the model is still learning. Later, once enough clean data exists, the model becomes much more trustworthy.

## 3. Why values stabilize slowly

Stable fuel values are intentionally not instant. They settle slowly because:

- pit laps are not normal race laps,
- incidents and compromised laps can distort the result,
- conditions can change,
- the plugin is trying to protect you from chasing noisy data.

That slower stabilization is usually a feature, not a flaw.

## 4. Confidence and accepted laps

Confidence is the driver-facing sign that the model has enough good information to be trusted.

A simple mental model is:

- **low confidence:** still learning, be cautious
- **rising confidence:** the picture is getting better
- **good confidence:** the Strategy basis is becoming trustworthy

The plugin does not blindly trust every lap equally. That is why clean representative laps matter so much.

## 5. Relationship to Strategy

[Timed Strategy](Strategy_System.md#reading-a-timed-plan) predicts whole racing laps. Its allowance after expiry includes driving only. Live guidance can change as pace and consumption samples arrive. The planner does not release your chosen contingency late in the race.

The fuel model and Strategy work together, but they are not the same thing.

- The **fuel model** learns and stabilizes burn behavior.
- **Strategy** uses that information, along with other planning inputs, to build a race plan.
- Live tactical guidance includes plugin-owned burn-to-end and tactical fuel-delta exports, so dashboards do not need to rebuild end-of-race fuel math with custom formulas.

If the live fuel model is still weak, Strategy may still be better served by saved profile values until the live session becomes trustworthy.

For dashboard analysis pages, the plugin publishes `LalaLaunch.Fuel.Burn.Analysis.*` from accepted laps. A popup or page can be toggled with `LalaLaunch.BurnDisplayToggle` through `LalaLaunch.Fuel.Burn.DisplayAnalysis`; dashboards should display those plugin-owned values rather than rebuild accepted-lap filtering, Avg3/Avg5/Avg10 averages, min/max tracking, or the conservative/optimistic remaining-laps range. Readiness colouring should use the matching plugin-owned count: `AvgSampleCount` for Avg3/Avg5/Avg10, `StintSampleCount` for `CurrentStint`, and `SessionSampleCount` for `SessionAvg`; legacy `SampleCount` remains a session-count alias. `LalaLaunch.BurnAnalysisResetMaxObserved` and `LalaLaunch.BurnAnalysisResetMinObserved` reset their extrema independently.

## 6. Why users should trust it once learned and locked

Once the model has enough clean data and the related profile values are validated and locked, users should usually trust it.

That trust matters because constant second-guessing tends to make race planning worse, not better. The goal is to move from reactive guesswork toward a stable planning basis.

## 7. What to do when the values look wrong

If fuel values look wrong once, keep driving and let the session develop. If they look wrong repeatedly, use this recovery order:

1. Check whether confidence is still low.
2. Check whether the laps being fed into learning were actually representative.
3. Review the selected profile and track context.
4. Relearn only the affected value or condition if needed.
5. Lock again only after the data has clearly settled.

For debug workflows (manual snapshot, rolling capture, replay triage), use `Docs/Internal/Property_Snapshot_Debug_Workflow.md`.

## 8. Practical guidance

- Expect the model to become better over several clean laps, not one.
- Keep dry and wet trust separate in your own thinking.
- Use the model as a reason to trust Strategy more, not as a reason to change the plan every lap.
- Once good values are learned and locked, let them do their job.
