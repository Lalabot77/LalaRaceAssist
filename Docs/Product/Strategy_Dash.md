# Strategy Dash

**Development review only.** In the [005C offline examples](../Reviews/2026-12-30_Strategy_Dash_005C/README.md), TO 26 LAP CAP means the count follows the overall leader, including the current lap. TIME? means the dashboard cannot confirm a second time limit. TIME EXPIRED can appear while you are still racing. The installed 005B and published dashboards are unchanged.

Strategy Dash is the race-management and planning surface. It is for stint context, fuel guidance, pit-window decisions, race status, and strategy review while keeping the calculations plugin-owned.

## When you use it

Use it before the race to review the plan, during the race to monitor strategic state, and after changes in conditions or pit timing to confirm the plan still makes sense.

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
