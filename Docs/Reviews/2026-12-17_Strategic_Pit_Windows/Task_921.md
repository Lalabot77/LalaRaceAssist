CODEX TASK - #921 Show certified one-stop ranges in prescribed Standard plans

Use Docs/Internal/CODEX_CONTRACT.txt as mandatory policy.
Use Docs/Project_Index.md as canonical entry point.
For Dash Studio dashboards, overlays and widgets, read Docs/Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md before editing.

---

Goal

Add a single informational line to existing StintDetails for supported lap-limited Standard plans with one voluntary refuelling stop. Show earliest and latest feasible completed player laps beside the nominal stop, and a supported nearby nominal sustained P1 loss when available. Preserve every published calculation. Submit an independent draft for owner review. No merge or deployment.

---

Context

Owner approval for this future implementation is separate from Task 016. Use codex/921-single-stop-display from freshly fetched accepted main. Read the Task 016 planner README, Presentation.md and model controls in Docs/Reviews/2026-12-17_Strategic_Pit_Windows. If still on a draft branch read them there without merging that branch. Strategy owns the calculation. FuelCalcs receives effective LIVE or MANUAL inputs. Only StintDetails consumes the new string. Preserve #882 supply, #883 crossing semantics, #920 coverage, #909 event ownership, #914 summary position and #884 passive isolation. Check #979 before implementation. No timed, multi-stop, #907 or live fuel implementation.

Review https://github.com/Lalabot77/LalaRaceAssist/issues/921 and its discussion plus #901 and #881. Report baseline, rollback, checkpoints, independent controls, outstanding Windows gates and draft link under §1b. No issue closure.

---

Follow §1c for checkpoint and resume, including commit, tests and next step.

Phase 1 - Analysis (NO EDITS)

Before editing:

* Read `Docs/Project_Index.md`
* Read `Docs/Internal/CODEX_CONTRACT.txt`
* Read relevant `Docs/Subsystems/` documents
* Check `Docs/RepoStatus.md`
* Review relevant `Docs/Internal/Development_Changelog.md` entries

Before editing, inspect the complete Git status, including staged, unstaged, untracked, and deleted paths. If any pre-existing changes are present, stop and report each affected path and status; do not begin implementation. Do not stash, discard, reset, overwrite, or incorporate pre-existing changes. Proceed only after the user explicitly resolves them or authorizes a specific safe approach. Once this preflight is resolved or explicitly authorized, fetch `origin`, confirm `origin/main` is available, and create a dedicated feature branch from the latest `origin/main`. Never develop directly on `main`. Follow CODEX_CONTRACT §1a for standing authority and record rollback references. Obtain explicit approval for each merge to `main`.

---

Identify and explicitly state:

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

* Internal: yes/no
* Public: yes/no
* Summary (1–3 bullets if needed)

Recent change alignment

* Confirm this task does NOT conflict with recent subsystem changes
* If overlap exists: explain how compatibility is preserved

---

Edit boundaries

Allowed:

* FuelCalcs.cs private helper and DescribeStrategy/StintDetails rendering only. Reuse current planner evidence. Do not alter accepted decisions, SolvePlayer, SolveCrossing, FinishAt, CalculateSingleStrategy, service, public model, bindings or XAML. If missing evidence requires broader work, withhold that result and identify a separate task.
* Tools/StrategyRegression.cs and isolated test fixtures, relevant canonical planner and user documentation, RepoStatus and Development_Changelog. No project, dependency, settings, dashboard, LalaLaunch, Race Engineer or runtime changes.

Do NOT:

* expand scope
* refactor unrelated systems
* modify other subsystems

---

Phase 2 - Implementation

Explicit behaviour statement:

* Does this change behaviour? (yes/no)
* If yes: exact impact

Before editing:

* confirm invariants
* confirm boundaries
* confirm docs impact

---

Required implementation and acceptance

1. Before production edits, reproduce the missing line in a real planner rendering test. Save unmodified Standard, conditional cover and simulator numerical outputs and service schedules. Preserve every accepted assertion.
2. Require coherent single-stop nominal evidence with no uncertain, conditional, mandatory or unsupported path. Use actual departure minus formation once. Let N be racing laps, H funded laps, C tank, R reserve and b stable burn. Use existing tolerance. Lower bound max(1,H-floor((C-R)/b)), upper min(N-1,floor((departure-formation)/b)). Reject a voluntary zero fill. Keep actual residual. Verify the nominal lap belongs to the result.
3. Certify the whole interval against the supplied P1 schedule and winning cap. A fixed one-stop addition is constant because carried residual is credited, so service shifts only lines following the stop. Check the affected pre-finish crossing including the special N-1 stop, tied lapped strict cover and earliest eligible line. If timing or funding cannot be certified, withhold the range. Do not enumerate an unbounded grid in the UI. Never fill holes or promote a different plan.
4. Keep the fixed summary, singular labels, simulator expansion, scroll access, selected inputs and actions intact. Label any event nominal. Omit unsupported events. Clear stale text on invalidation. No recommendation, ranking, new settings or changed scroll behaviour.
5. Independently enumerate small schedules. Require L36–L44 for 80,44,1 with nominal L44 and supplied L38 event, L39–L42 with formation 2 and reserve 3, L40 singleton with 40 capacity, and reserve-only L2–L9 for 10,10,1 with reserve 2. Check one-lap, zero-stop, unmatched, formation-limited, near equality, #979, earlier lapping and boundary-cover cases. Withhold timed and multi-stop output. Verify exact pre/post equality of ordered numerical Standard and saving grids, service allocations, stop count, after-zero and deficit.
6. Run full Tools/Test-Strategy.ps1, applicable Engineer and Driver checks after Visual Studio MSBuild Release Any CPU. Inspect Calculated Strategy in both modes with #914's 41-minute → 25-lap transition, narrow widths and normal LIVE refreshes. Require separately authorised protected host verification before acceptance including continuous 1× replay with matched inputs and unchanged runtime windows, exports and advice. Leave unavailable gates open.

Implementation rules

* Keep changes inside owning subsystem
* Do not widen responsibilities
* Update canonical docs if behaviour changes
* Preserve compatibility unless explicitly allowed

---

Documentation updates

Technical:

* Subsystem docs
* Parameter inventory
* Log messages
* Tooltips
* RepoStatus

GitHub-facing:

* README
* CHANGELOG
* Quick_Start
* User_Guide
* Feature docs

State explicitly if unchanged and why.

---

Phase 3 - Verification

Confirm:

* Scope respected
* Invariants hold
* No unintended behaviour changes
* Edge cases handled
* Docs match final state
* RepoStatus updated
* GitHub docs reviewed
* Changelog classification included
* Build with located Visual Studio MSBuild for this classic WPF/.NET Framework solution; report engine, configuration, warnings, and errors. Treat `dotnet build` as non-authoritative unless it independently generates WPF code and passes.

Verification levels (state each as completed, failed, or not performed):

1. Compilation verification — Visual Studio MSBuild command/configuration and result.
2. Automated logic testing — tests run, or state that no test project/tests exist.
3. Static and integration checks — checks performed and scope/results.
4. Manual SimHub runtime verification — claim completed only after actually loading and testing the plugin in SimHub; otherwise state not performed.

Optional runtime integration testing (risk-based; after build/static verification):

* Decide whether runtime testing is required for this task. It is optional and must not become a universal completion requirement.
* Runtime testing is likely appropriate for changes involving telemetry interpretation or session lifecycle, Strategy/fuel calculations, learning or persistence, pit timing/refuelling, dashboard expressions/exports, live-telemetry UI workflows, or interactions between subsystems.
* It may not be necessary for documentation-only changes, isolated visual polish with no behavioral impact, or simple internal refactoring when existing verification is sufficient.
* Record:
  * Is runtime testing required? Why or why not?
  * Which replay or other test scenario is appropriate?
  * What behavior is expected?
  * What observable evidence will demonstrate the result?
  * Which profile or configuration side effects are authorized?
  * What cleanup is required?
* If selected, use `Docs/Internal/SimHub_Replay_Testing.md` for the reusable SimHub replay procedure. Mark uncompleted or uncertain checks honestly; an uncertain observation is not a PASS.

---

Public review evidence (when applicable, contract §1b)

* Development branch publication of review-safe material is pre-authorised. Record the Docs/Reviews date/topic index and PR link.
* Link individual screenshots with build, renderer or fixture, context, expectation and limitations. Inspect pixels, metadata and staged paths. Keep originals and sensitive material private.
* Verify release exclusion and flag retention review before merge.

---

Output

Mandatory final-response format:

* Return the entire final response inside exactly one fenced text block.
* The opening line must be three backticks followed immediately by `text`; the closing line must be three backticks.
* Do not place any response content before or after the fenced text block.

Use exactly:

```text
<entire response>
```

Inside that single block include:

1. Summary of change
2. Files changed
3. Behaviour impact (explicit)
4. Verification result
5. Docs reviewed/updated
6. Any follow-up risks or improvements
