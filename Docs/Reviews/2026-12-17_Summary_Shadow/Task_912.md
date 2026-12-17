CODEX TASK - #912 Compare late contingency release privately

Use Docs/Internal/CODEX_CONTRACT.txt as mandatory policy.
Use Docs/Project_Index.md as canonical entry point.
For Dash Studio dashboards, overlays and widgets, read Docs/Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md before editing.

---

Goal

Using the accepted finish and crossing evidence, compare an isolated dynamic fuel decision against the authoritative current recommendation without altering any guidance, exports, controls, settings or planner state. Return a draft for owner review.

---

Context

Read Task 015 Contingency_912.md, Acceptance.md and the isolated Release.cs.txt controls in #972. Recheck #965, #967, #971 and #972 acceptance status. The owner must separately authorise this task. Use codex/912-release-comparison. Fuel Model owns decisions. Pace and Projection owns distance. Preserve mandatory service independently. #884 and Engineer remain passive.

Review https://github.com/Lalabot77/LalaRaceAssist/issues/912 and all discussion. Update #912, #901 and #881 per §1b with rollback, PR, tests, design decisions and remaining gates. Keep issues open.

---

If usage is running low follow CODEX_CONTRACT §1c to checkpoint and resume.

Phase 1 - Analysis (NO EDITS)

Before editing:

* Read `Docs/Project_Index.md`
* Read `Docs/Internal/CODEX_CONTRACT.txt`
* Read relevant `Docs/Subsystems/` documents
* Check `Docs/RepoStatus.md`
* Review relevant `Docs/Internal/Development_Changelog.md` entries

Before editing, inspect the complete Git status, including staged, unstaged, untracked, and deleted paths. If any pre-existing changes are present, stop and report each affected path and status. Do not begin implementation. Do not stash, discard, reset, overwrite, or incorporate pre-existing changes. Proceed only after the user explicitly resolves them or authorizes a specific safe approach. Once this preflight is resolved or explicitly authorized, fetch `origin`, confirm `origin/main` is available, and create a dedicated feature branch from the latest `origin/main`. Never develop directly on `main`. Follow CODEX_CONTRACT §1a for standing authority and record rollback references. Obtain explicit approval for each merge to `main`.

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

* Tools/FinishRegression private experiments and tests, relevant documentation. Only if the preceding Windows acceptance gates have passed and the owner explicitly authorises private runtime diagnostics, use LalaLaunch.cs at the existing Fuel Model comparison/log seam and FuelProjectionMath.cs for pure private calculations. No production activation, public contracts, dashboard, profile, project, Engineer, Summary or Strategy changes.

Do NOT:

* expand scope
* refactor unrelated systems
* modify other subsystems

---

Phase 2 - Implementation

Explicit behaviour statement:

No change to authoritative behaviour. Private comparison output only.

Before editing:

* confirm invariants
* confirm boundaries
* confirm docs impact

---

Implementation rules

Start with independent failing tests. Reuse confirmed player finish estimates from matching race evidence. Derive total as elapsed from green plus matched remaining horizon. Open inclusively at min(600 seconds, 20% of predicted total). Require two advancing eligible frames, immediate invalidation and explicit pending treatment. Do not latch through a revised earlier window exit. Keep the configured reserve outside. Release only the optional portion inside. When service is needed preserve the full refuel target, certified obligations, residual and tank limits. No double formation, service credit or lapping deductions. Distinguish normal, reserve, proven saving, unproven, uncertainty, refuel and independent mandatory service. Use qualified repeatable matching consumption. Recompute the no-add path at saving pace and compare uncertain extra laps. Preserve protected pit reach and transaction ownership. No new controls.

Reproduce the Task 015 examples, all release boundaries and the uncertainty sweep. Add event-based slower saving pace comparisons, capacity shortfalls, noisy threshold reversals, same-key restart, role changes and arbitrary service ordering. Compare enabled and disabled output bitwise for all authoritative paths. Require current full Windows suites and separately authorised continuous 1× and connected validation before any recommendation. Apply Acceptance.md protections and cleanup. No deployment, activation or merge under this task.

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
