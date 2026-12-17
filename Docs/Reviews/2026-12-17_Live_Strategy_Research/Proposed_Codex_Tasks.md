# Proposed Codex tasks · separate submissions

Copy one complete block after owner approval. Each uses the repository template. The third assumes the first two and the #919 evidence review have been accepted. These are future instructions only.

## #887 · Validate race countdown before asserting a last lap

````text
CODEX TASK - #887 Validate race countdown before asserting a last lap

Use Docs/Internal/CODEX_CONTRACT.txt as mandatory policy.
Use Docs/Project_Index.md as canonical entry point.
For Dash Studio dashboards, overlays and widgets, read Docs/Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md before editing.

---

Goal

Prevent unavailable or invalid countdown data from triggering a timed last-lap prediction, after-zero phase or timer origin. Preserve genuine expiry and real flags.

---

Context

Finish timing consumes raw SessionTimeRemain with different gates for phase and zero. At 82e5581 state 4 with −1 can assert phase 2. This affects Monitor warning suppression. Review #844, #814, #886, #901 and #919. Keep genuine state 5, state 6 and lap-limited handling intact.

Review https://github.com/Lalabot77/LalaRaceAssist/issues/887 and all discussion. Record baseline, rollback, acceptance criteria, dependencies, four verification levels and findings under §1b. Use codex/887-countdown-validity. Read https://github.com/Lalabot77/LalaRaceAssist/tree/codex/013-live-strategy-research/Docs/Reviews/2026-12-17_Live_Strategy_Research for the controls. Revalidate against fresh main.

---

If usage is running low, follow CODEX_CONTRACT §1c to checkpoint and resume.

Phase 1 - Analysis (NO EDITS)

Before editing

* Read `Docs/Project_Index.md`
* Read `Docs/Internal/CODEX_CONTRACT.txt`
* Read relevant `Docs/Subsystems/` documents
* Check `Docs/RepoStatus.md`
* Review relevant `Docs/Internal/Development_Changelog.md` entries

Before editing, inspect the complete Git status, including staged, unstaged, untracked, and deleted paths. If any pre-existing changes are present, stop and report each affected path and status. Do not begin implementation. Do not stash, discard, reset, overwrite, or incorporate pre-existing changes. Proceed only after the user explicitly resolves them or authorizes a specific safe approach. Once this preflight is resolved or explicitly authorized, fetch `origin`, confirm `origin/main` is available, and create a dedicated feature branch from the latest `origin/main`. Never develop directly on `main`. Follow CODEX_CONTRACT §1a for standing authority and record rollback references. Obtain explicit approval for each merge to `main`.

---

Identify and explicitly state

1. Owning subsystem
2. Upstream dependencies
3. Downstream consumers
4. Relevant recent changes
5. System invariants that must not change

---

Risk assessment

* What could this break?
* Why is it safe?
* What edge cases exist?

---

Changelog impact

* Internal impact is expected.
* Public impact is expected.
* Prevent unavailable or invalid countdown data from triggering a timed last-lap prediction, after-zero phase or timer origin. Preserve genuine expiry and real flags.

Recent change alignment

* Confirm this task does NOT conflict with recent subsystem changes
* If overlap exists, explain how compatibility is preserved

---

Edit boundaries

Allowed

* LalaLaunch.cs only within UpdateFinishTiming, its timing fields/reset and a pure private clock predicate. Tools/StrategyRegression.cs for isolated predicate and sequence tests.
* Only relevant documentation required by the contract. Review ResolvePropertySnapshotGroup and report grouping with reasons. Keep C# 7.3 and .NET Framework 4.8. No dependency, dashboard, Engineer, profile schema or public surface changes.

Do NOT

* expand scope
* refactor unrelated systems
* modify other subsystems

---

Phase 2 - Implementation

Explicit behaviour statement

Yes. Prevent unavailable or invalid countdown data from triggering a timed last-lap prediction, after-zero phase or timer origin. Preserve genuine expiry and real flags.

Before editing

* confirm invariants
* confirm boundaries
* confirm docs impact

---

Implementation rules

Trace −1 from the raw read against the session definition, completed laps, state and elapsed session time. Identify invalid and recovering values. Implement one internal classification for valid timed evidence, unknown and verified expiry. Reuse it for phase, likelihood and zero establishment. Keep flag trust semantics separate. Preserve verified expiry across later gaps. Never establish an origin solely from a negative number, a sub-half-second positive sample or unconfirmed late join. Allow legitimate first-lap expiry with independent evidence. Invalidate continuity on rewind, restart and real session change. Do not edit #886 driver capture, monitor policy, summary, planner or fuel calculations.

* Keep changes inside owning subsystem
* Do not widen responsibilities
* Update canonical docs if behaviour changes
* Preserve compatibility unless explicitly allowed

---

Documentation updates

Technical

* Subsystem docs
* Parameter inventory
* Log messages
* Tooltips
* RepoStatus

GitHub-facing

* README
* CHANGELOG
* Quick_Start
* User_Guide
* Feature docs

State explicitly if unchanged and why.

---

Phase 3 - Verification

Record baseline and candidate for −1, missing, NaN, ±infinity, 1197.3, 0.4, valid positive→zero, a gap before zero, recovered clock, one-lap race and lap-limited state 4/5/6. Invalid evidence alone must never create phase 2 or likely. Compare phase confidence, origin and actual warning suppression at 1× for the first 60 s of 20261005_104221 and transition 20261005_101106. Require live start, true expiry and lap-limited flag checks before claiming connected behaviour.

Locate Visual Studio MSBuild, rebuild LaunchPlugin.sln Release / Any CPU and run Tools/Test-Strategy.ps1 in separate x86 processes against clean baseline and candidate with isolated data. Inspect git diff and packaged expressions. Apply §8b deployment, hash, backup and restoration safeguards for any authorised runtime test. Runtime evidence is needed for acceptance because of telemetry ordering. Do not change personal settings or authorise extra learning. Compare protected data before and after, preserve legitimate evidence, close test windows and stop playback. Keep private evidence local. If host access is unavailable, record the gap and complete all independent work. Open a draft PR, leave issues open and stop for owner review. No merge.

Confirm

* Scope respected
* Invariants hold
* No unintended behaviour changes
* Edge cases handled
* Docs match final state
* RepoStatus updated
* GitHub docs reviewed
* Changelog classification included
* Build with located Visual Studio MSBuild for this classic WPF/.NET Framework solution. Report engine, configuration, warnings, and errors. Treat `dotnet build` as non-authoritative unless it independently generates WPF code and passes.

Verification levels (state each as completed, failed, or not performed)

1. Compilation verification — Visual Studio MSBuild command/configuration and result.
2. Automated logic testing — tests run, or state that no test project/tests exist.
3. Static and integration checks — checks performed and scope/results.
4. Manual SimHub runtime verification — claim completed only after actually loading and testing the plugin in SimHub. otherwise state not performed.

Optional runtime integration testing (risk-based. after build/static verification)

* Decide whether runtime testing is required for this task. It is optional and must not become a universal completion requirement.
* Runtime testing is likely appropriate for changes involving telemetry interpretation or session lifecycle, Strategy/fuel calculations, learning or persistence, pit timing/refuelling, dashboard expressions/exports, live-telemetry UI workflows, or interactions between subsystems.
* It may not be necessary for documentation-only changes, isolated visual polish with no behavioral impact, or simple internal refactoring when existing verification is sufficient.
* Record the following
  * Is runtime testing required? Why or why not?
  * Which replay or other test scenario is appropriate?
  * What behavior is expected?
  * What observable evidence will demonstrate the result?
  * Which profile or configuration side effects are authorized?
  * What cleanup is required?
* If selected, use `Docs/Internal/SimHub_Replay_Testing.md` for the reusable SimHub replay procedure. Mark uncompleted or uncertain checks honestly. an uncertain observation is not a PASS.

---

Public review evidence (when applicable, contract §1b)

* Development branch publication of review-safe material is pre-authorised. Record the Docs/Reviews date/topic index and PR link.
* Link individual screenshots with build, renderer or fixture, context, expectation and limitations. Inspect pixels, metadata and staged paths. Keep originals and sensitive material private.
* Verify release exclusion and flag retention review before merge.

---

Output

Mandatory final-response format

* Return the entire final response inside exactly one fenced text block.
* The opening line must be three backticks followed immediately by `text`. the closing line must be three backticks.
* Do not place any response content before or after the fenced text block.

Use exactly

```text
<entire response>
```

Inside that single block include

1. Summary of change
2. Files changed
3. Behaviour impact (explicit)
4. Verification result
5. Docs reviewed/updated
6. Any follow-up risks or improvements
````

## #886 · Latch the first verified player crossing through cooldown

````text
CODEX TASK - #886 Latch the first verified player crossing through cooldown

Use Docs/Internal/CODEX_CONTRACT.txt as mandatory policy.
Use Docs/Project_Index.md as canonical entry point.
For Dash Studio dashboards, overlays and widgets, read Docs/Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md before editing.

---

Goal

Keep one driver timestamp and one finish notification per confirmed race epoch. Withhold a final driver result until actual driver evidence. Preserve measured zero separately from unknown diagnostics.

---

Context

Finish timing owns the crossing. Accepted #887 clock evidence is required. The class-derived LeaderHasFinished, overall leader, active RaceFinish position snapshot and Session Summary writer have independent gates. Review #919 and #901. Baseline history includes +44.2 followed by +156.0 and an early provisional +38.0.

Review https://github.com/Lalabot77/LalaRaceAssist/issues/886 and all discussion. Record baseline, rollback, acceptance criteria, dependencies, four verification levels and findings under §1b. Use codex/886-first-driver-finish. Read https://github.com/Lalabot77/LalaRaceAssist/tree/codex/013-live-strategy-research/Docs/Reviews/2026-12-17_Live_Strategy_Research for the controls. Revalidate against fresh main.

---

If usage is running low, follow CODEX_CONTRACT §1c to checkpoint and resume.

Phase 1 - Analysis (NO EDITS)

Before editing

* Read `Docs/Project_Index.md`
* Read `Docs/Internal/CODEX_CONTRACT.txt`
* Read relevant `Docs/Subsystems/` documents
* Check `Docs/RepoStatus.md`
* Review relevant `Docs/Internal/Development_Changelog.md` entries

Before editing, inspect the complete Git status, including staged, unstaged, untracked, and deleted paths. If any pre-existing changes are present, stop and report each affected path and status. Do not begin implementation. Do not stash, discard, reset, overwrite, or incorporate pre-existing changes. Proceed only after the user explicitly resolves them or authorizes a specific safe approach. Once this preflight is resolved or explicitly authorized, fetch `origin`, confirm `origin/main` is available, and create a dedicated feature branch from the latest `origin/main`. Never develop directly on `main`. Follow CODEX_CONTRACT §1a for standing authority and record rollback references. Obtain explicit approval for each merge to `main`.

---

Identify and explicitly state

1. Owning subsystem
2. Upstream dependencies
3. Downstream consumers
4. Relevant recent changes
5. System invariants that must not change

---

Risk assessment

* What could this break?
* Why is it safe?
* What edge cases exist?

---

Changelog impact

* Internal impact is expected.
* Public impact is expected.
* Keep one driver timestamp and one finish notification per confirmed race epoch. Withhold a final driver result until actual driver evidence. Preserve measured zero separately from unknown diagnostics.

Recent change alignment

* Confirm this task does NOT conflict with recent subsystem changes
* If overlap exists, explain how compatibility is preserved

---

Edit boundaries

Allowed

* LalaLaunch.cs only within UpdateFinishTiming, ComputeObservedExtraSeconds, MaybeLogAfterZeroResult, timing reset fields and directly related reset call sites. Tools/StrategyRegression.cs for isolated event controls. Read Summary and RaceFinish paths without changing their contracts.
* Only relevant documentation required by the contract. Review ResolvePropertySnapshotGroup and report grouping with reasons. Keep C# 7.3 and .NET Framework 4.8. No dependency, dashboard, Engineer, profile schema or public surface changes.

Do NOT

* expand scope
* refactor unrelated systems
* modify other subsystems

---

Phase 2 - Implementation

Explicit behaviour statement

Yes. Keep one driver timestamp and one finish notification per confirmed race epoch. Withhold a final driver result until actual driver evidence. Preserve measured zero separately from unknown diagnostics.

Before editing

* confirm invariants
* confirm boundaries
* confirm docs impact

---

Implementation rules

Trace token and type resets before and after timing, deferred snapshot reset, non-race handling and absent Samples. Preserve first supported driver count, fuel and time. Repeated flags, later lap counts, cooldown and temporary identity loss cannot replace the result or re-notify Summary. Reset on a confirmed new epoch including restart. Distinguish unavailable origin internally and in diagnostics. Keep existing numeric CSV compatibility pending #919. Do not substitute session time or class finish for driver time. Leave no-data or delayed evidence explicitly unknown when a true crossing cannot be established. Retain class winner and position capture semantics. Log only on confirmed transitions.

* Keep changes inside owning subsystem
* Do not widen responsibilities
* Update canonical docs if behaviour changes
* Preserve compatibility unless explicitly allowed

---

Documentation updates

Technical

* Subsystem docs
* Parameter inventory
* Log messages
* Tooltips
* RepoStatus

GitHub-facing

* README
* CHANGELOG
* Quick_Start
* User_Guide
* Feature docs

State explicitly if unchanged and why.

---

Phase 3 - Verification

Use independent sequences for leader-only +38, driver +44.2, repeat +156, driver exactly zero, missing origin, no authority, delayed class rank, transient token loss, sustained non-race, rewind, caution and next race. Compare first notification count, visible snapshot, actual eligible CSV rows, learned profile changes and logs separately. Replay 20261005_104221 through the following crossing, 20261005_101106 transitions and Imola/Algarve at 1×. Verify multiclass leader split and handover in connected racing before acceptance.

Locate Visual Studio MSBuild, rebuild LaunchPlugin.sln Release / Any CPU and run Tools/Test-Strategy.ps1 in separate x86 processes against clean baseline and candidate with isolated data. Inspect git diff and packaged expressions. Apply §8b deployment, hash, backup and restoration safeguards for any authorised runtime test. Runtime evidence is needed for acceptance because of telemetry ordering. Do not change personal settings or authorise extra learning. Compare protected data before and after, preserve legitimate evidence, close test windows and stop playback. Keep private evidence local. If host access is unavailable, record the gap and complete all independent work. Open a draft PR, leave issues open and stop for owner review. No merge.

Confirm

* Scope respected
* Invariants hold
* No unintended behaviour changes
* Edge cases handled
* Docs match final state
* RepoStatus updated
* GitHub docs reviewed
* Changelog classification included
* Build with located Visual Studio MSBuild for this classic WPF/.NET Framework solution. Report engine, configuration, warnings, and errors. Treat `dotnet build` as non-authoritative unless it independently generates WPF code and passes.

Verification levels (state each as completed, failed, or not performed)

1. Compilation verification — Visual Studio MSBuild command/configuration and result.
2. Automated logic testing — tests run, or state that no test project/tests exist.
3. Static and integration checks — checks performed and scope/results.
4. Manual SimHub runtime verification — claim completed only after actually loading and testing the plugin in SimHub. otherwise state not performed.

Optional runtime integration testing (risk-based. after build/static verification)

* Decide whether runtime testing is required for this task. It is optional and must not become a universal completion requirement.
* Runtime testing is likely appropriate for changes involving telemetry interpretation or session lifecycle, Strategy/fuel calculations, learning or persistence, pit timing/refuelling, dashboard expressions/exports, live-telemetry UI workflows, or interactions between subsystems.
* It may not be necessary for documentation-only changes, isolated visual polish with no behavioral impact, or simple internal refactoring when existing verification is sufficient.
* Record the following
  * Is runtime testing required? Why or why not?
  * Which replay or other test scenario is appropriate?
  * What behavior is expected?
  * What observable evidence will demonstrate the result?
  * Which profile or configuration side effects are authorized?
  * What cleanup is required?
* If selected, use `Docs/Internal/SimHub_Replay_Testing.md` for the reusable SimHub replay procedure. Mark uncompleted or uncertain checks honestly. an uncertain observation is not a PASS.

---

Public review evidence (when applicable, contract §1b)

* Development branch publication of review-safe material is pre-authorised. Record the Docs/Reviews date/topic index and PR link.
* Link individual screenshots with build, renderer or fixture, context, expectation and limitations. Inspect pixels, metadata and staged paths. Keep originals and sensitive material private.
* Verify release exclusion and flag retention review before merge.

---

Output

Mandatory final-response format

* Return the entire final response inside exactly one fenced text block.
* The opening line must be three backticks followed immediately by `text`. the closing line must be three backticks.
* Do not place any response content before or after the fenced text block.

Use exactly

```text
<entire response>
```

Inside that single block include

1. Summary of change
2. Files changed
3. Behaviour impact (explicit)
4. Verification result
5. Docs reviewed/updated
6. Any follow-up risks or improvements
````

## #911 · Shadow current overall and player crossing predictions

````text
CODEX TASK - #911 Shadow current overall and player crossing predictions

Use Docs/Internal/CODEX_CONTRACT.txt as mandatory policy.
Use Docs/Project_Index.md as canonical entry point.
For Dash Studio dashboards, overlays and widgets, read Docs/Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md before editing.

---

Goal

Measure a private live crossing forecast against current handoff and actual first driver finishes with zero effect on guidance or commands.

---

Context

Pace and Projection owns live distance. Require #887/#886 evidence, #919 comparison policy and #901 baseline. Respect #883/#920 tie funding, #909 and #884 isolation. The live helper currently returns a planner allowance or pace fallback.

Review https://github.com/Lalabot77/LalaRaceAssist/issues/911 and all discussion. Record baseline, rollback, acceptance criteria, dependencies, four verification levels and findings under §1b. Use codex/911-live-crossing-shadow. Read https://github.com/Lalabot77/LalaRaceAssist/tree/codex/013-live-strategy-research/Docs/Reviews/2026-12-17_Live_Strategy_Research for the controls. Revalidate against fresh main.

---

If usage is running low, follow CODEX_CONTRACT §1c to checkpoint and resume.

Phase 1 - Analysis (NO EDITS)

Before editing

* Read `Docs/Project_Index.md`
* Read `Docs/Internal/CODEX_CONTRACT.txt`
* Read relevant `Docs/Subsystems/` documents
* Check `Docs/RepoStatus.md`
* Review relevant `Docs/Internal/Development_Changelog.md` entries

Before editing, inspect the complete Git status, including staged, unstaged, untracked, and deleted paths. If any pre-existing changes are present, stop and report each affected path and status. Do not begin implementation. Do not stash, discard, reset, overwrite, or incorporate pre-existing changes. Proceed only after the user explicitly resolves them or authorizes a specific safe approach. Once this preflight is resolved or explicitly authorized, fetch `origin`, confirm `origin/main` is available, and create a dedicated feature branch from the latest `origin/main`. Never develop directly on `main`. Follow CODEX_CONTRACT §1a for standing authority and record rollback references. Obtain explicit approval for each merge to `main`.

---

Identify and explicitly state

1. Owning subsystem
2. Upstream dependencies
3. Downstream consumers
4. Relevant recent changes
5. System invariants that must not change

---

Risk assessment

* What could this break?
* Why is it safe?
* What edge cases exist?

---

Changelog impact

* Internal impact is expected.
* No public impact is planned.
* Measure a private live crossing forecast against current handoff and actual first driver finishes with zero effect on guidance or commands.

Recent change alignment

* Confirm this task does NOT conflict with recent subsystem changes
* If overlap exists, explain how compatibility is preserved

---

Edit boundaries

Allowed

* LalaLaunch.cs only for guarded sampling on the existing fuel tick, reset and existing soft-debug diagnostics. FuelProjectionMath.cs only for pure internal projection using accepted crossing helpers. Tools/StrategyRegression.cs for parity controls. Read FuelCalcs.cs and PitServiceTimeModel.cs. If a shared extraction is required, define and verify that pure extraction as a separate parity PR first. No parallel production solver.
* Only relevant documentation required by the contract. Review ResolvePropertySnapshotGroup and report grouping with reasons. Keep C# 7.3 and .NET Framework 4.8. No dependency, dashboard, Engineer, profile schema or public surface changes.

Do NOT

* expand scope
* refactor unrelated systems
* modify other subsystems

---

Phase 2 - Implementation

Explicit behaviour statement

Only private diagnostics and tests change. Live decisions stay unchanged.

Before editing

* confirm invariants
* confirm boundaries
* confirm docs impact

---

Implementation rules

Read coherent overall P1 and player racing counts and fractions with stable pace and epoch, using the existing overall resolver. Reject stale, mismatched, retired or incomplete progress. Track P1 changes independently of class ranking. Reuse pure crossing comparison and service replay, taking only supported remaining service. Supply nominal distance, after-zero driving, coverage and uncertainty to rate-limited private shadow diagnostics only. Keep the production path byte-equivalent in output. Do not alter public exports, learning, Summary, commands, dashboards, Engineer, guidance or canonical planner inputs. No arbitrary extra lap, repeated formation or double deduction.

* Keep changes inside owning subsystem
* Do not widen responsibilities
* Update canonical docs if behaviour changes
* Preserve compatibility unless explicitly allowed

---

Documentation updates

Technical

* Subsystem docs
* Parameter inventory
* Log messages
* Tooltips
* RepoStatus

GitHub-facing

* README
* CHANGELOG
* Quick_Start
* User_Guide
* Feature docs

State explicitly if unchanged and why.

---

Phase 3 - Verification

Run hand-derived #883/#920 controls, same-lap and lapped leadership cases, delayed P1, near-two-lap exposure, synthetic service and wrap sequences against an independent event queue. Prove identical base outputs, resets, simulator isolation and bounded update cost. At 1× compare signed errors near the final stop against first driver racing count, excluding cooldown. Require connected leader changes, P1 service, multiclass and degraded telemetry before proposing activation. Publish error distributions and unresolved shortfalls, including worse cases.

Locate Visual Studio MSBuild, rebuild LaunchPlugin.sln Release / Any CPU and run Tools/Test-Strategy.ps1 in separate x86 processes against clean baseline and candidate with isolated data. Inspect git diff and packaged expressions. Apply §8b deployment, hash, backup and restoration safeguards for any authorised runtime test. Runtime evidence is needed for acceptance because of telemetry ordering. Do not change personal settings or authorise extra learning. Compare protected data before and after, preserve legitimate evidence, close test windows and stop playback. Keep private evidence local. If host access is unavailable, record the gap and complete all independent work. Open a draft PR, leave issues open and stop for owner review. No merge.

Confirm

* Scope respected
* Invariants hold
* No unintended behaviour changes
* Edge cases handled
* Docs match final state
* RepoStatus updated
* GitHub docs reviewed
* Changelog classification included
* Build with located Visual Studio MSBuild for this classic WPF/.NET Framework solution. Report engine, configuration, warnings, and errors. Treat `dotnet build` as non-authoritative unless it independently generates WPF code and passes.

Verification levels (state each as completed, failed, or not performed)

1. Compilation verification — Visual Studio MSBuild command/configuration and result.
2. Automated logic testing — tests run, or state that no test project/tests exist.
3. Static and integration checks — checks performed and scope/results.
4. Manual SimHub runtime verification — claim completed only after actually loading and testing the plugin in SimHub. otherwise state not performed.

Optional runtime integration testing (risk-based. after build/static verification)

* Decide whether runtime testing is required for this task. It is optional and must not become a universal completion requirement.
* Runtime testing is likely appropriate for changes involving telemetry interpretation or session lifecycle, Strategy/fuel calculations, learning or persistence, pit timing/refuelling, dashboard expressions/exports, live-telemetry UI workflows, or interactions between subsystems.
* It may not be necessary for documentation-only changes, isolated visual polish with no behavioral impact, or simple internal refactoring when existing verification is sufficient.
* Record the following
  * Is runtime testing required? Why or why not?
  * Which replay or other test scenario is appropriate?
  * What behavior is expected?
  * What observable evidence will demonstrate the result?
  * Which profile or configuration side effects are authorized?
  * What cleanup is required?
* If selected, use `Docs/Internal/SimHub_Replay_Testing.md` for the reusable SimHub replay procedure. Mark uncompleted or uncertain checks honestly. an uncertain observation is not a PASS.

---

Public review evidence (when applicable, contract §1b)

* Development branch publication of review-safe material is pre-authorised. Record the Docs/Reviews date/topic index and PR link.
* Link individual screenshots with build, renderer or fixture, context, expectation and limitations. Inspect pixels, metadata and staged paths. Keep originals and sensitive material private.
* Verify release exclusion and flag retention review before merge.

---

Output

Mandatory final-response format

* Return the entire final response inside exactly one fenced text block.
* The opening line must be three backticks followed immediately by `text`. the closing line must be three backticks.
* Do not place any response content before or after the fenced text block.

Use exactly

```text
<entire response>
```

Inside that single block include

1. Summary of change
2. Files changed
3. Behaviour impact (explicit)
4. Verification result
5. Docs reviewed/updated
6. Any follow-up risks or improvements
````
