# Review decision · Task 013

**Fix finish evidence before activating live guidance.** The research branch changes no production behaviour. It contains reproducible synthetic calculations and a staged proposal, with no authorisation to implement, deploy or merge.

1. Resolve #887 then #886. State 4 can interpret −1 as a last lap. Timing can substitute the leader-phase instant for a missing driver result and later overwrite the first driver finish in cooldown. The Summary emitted guard is independent. Multiclass derived leader time may be class-relative. Review #919 start and actuals before trusting historical errors.
2. Trial #911 privately. Use overall P1 and player completed racing laps plus fractional progress and stable pace. Include only credible outstanding service. The current post-zero helper returns planner seconds or one lap, without current phase. Keep class competition separate. Reuse the accepted crossing and service semantics without invoking a fresh full-race plan. Fuel Model owns actionable advice. Engineer consumes it read-only.
3. For #912 use the predicted player finish provisionally. Require fresh evidence inside min(600 s, 20% of predicted duration). Release only the optional reserve for deciding whether to save or stop. Keep the full target at necessary refuelling, verified mandatory service, measured residual and line coverage. A missing or unsupported saving estimate cannot justify cancelling a stop.
4. Keep #921 planner-only. Fix the prefix and prove a feasible suffix. A tested IMSA move saved 2 s of service but put lap 25 before P1, requiring lap 26. No automatic recommendation.

## Evidence and limits

20 focused Python tests passed. Direct prediction matched an independently stepped event queue in 20,520 cases. Another 738,720 fill, 24,192 advice and 9,504 single-window checks passed. In 4,536 paired synthetic cases, current phase alone had mean absolute error 0.2220 laps. Including known player service reduced this to 0.1731 while increasing short forecasts from 338 to 389. Exact future service was a control. A fictitious P1 stop raised error to 0.3329. These results justify testing an uncertainty range before committing fuel. They cannot establish real race accuracy.

[Owner decisions](Owner_Decisions.md) cover clock authority, reserve entry, repeatable saving, uncertainty funding, mandatory-service proof and incomplete sessions. Reject pure countdown, permanently latched release, unconditional extra laps, hidden P1 inventory assumptions and duplicate Engineer calculations. [Verification](Verification_Report.md) separates portable passes from pending Windows, SimHub and connected checks. [Implementation order](Implementation_Roadmap.md) and [copyable tasks](Proposed_Codex_Tasks.md) are ready for review.
