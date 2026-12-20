# Strategy Dash

Strategy Dash is the race-management and planning surface. It is for stint context, fuel guidance, pit-window decisions, race status, and strategy review while keeping the calculations plugin-owned.

## When you use it

Use it before the race to review the plan, during the race to monitor strategic state, and after changes in conditions or pit timing to confirm the plan still makes sense.

## Finish gap on the #967 candidate

The class winner can appear before the finish line is observed. The timer starts at the observed class winner crossing and stops at your verified crossing. For a lapped car this is elapsed time between the two finishes. Use the race result for laps down. A missing measurement can appear as NaN. Only a measured zero means the two observations coincided.

## What it owns

Strategy Dash owns presentation of strategy, pit, race-awareness, and monitor outputs. It may provide dashboard controls for supported plugin actions, but those actions remain plugin-owned.

## What it does not own

It does not own strategy math, fuel learning, pit service timing, race-position logic, settings, profiles, or dashboard contracts.

## Where to go next

- [Strategy](../Systems/Strategy.md)
- [Fuel Guidance](../Features/Fuel_Guidance.md)
- [Pit System](../Systems/Pit_System.md)
- [Race Awareness](../Systems/Race_Awareness.md)
- [Dashboards](../Features/Dashboards.md)
