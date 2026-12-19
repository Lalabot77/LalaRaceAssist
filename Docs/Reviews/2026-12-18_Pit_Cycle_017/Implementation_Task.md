CODEX TASK - One pit-loss publication per eligible visit (#919, producer only)

Use Docs/Internal/CODEX_CONTRACT.txt as mandatory policy.
Use Docs/Project_Index.md as canonical entry point.
For Dash Studio dashboards, overlays and widgets, read Docs/Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md before editing.

---

Goal

Prevent a completed PitCycleLite measurement from being published more than once across all consumers. Preserve release on each new qualified visit. Create a dedicated candidate from the programme-approved parent only after separate implementation authority. No merge, deployment, host operation or profile changes under this request.

---

Context

Pit System owns measurement eligibility. Read AGENTS.md, Architecture_Guardrails.md, CODEX_TASK_TEMPLATE.txt and Docs/Reviews/2026-12-18_Pit_Cycle_017/README.md and linked findings. Check current main, parent, rollback and active work. Reuse isolated CloudFinish/PitCycle from the reviewed analysis branch if absent. Do not import other candidate code. Preserve accepted baseline observations. No changes to Summary semantics, timer validity, service rules, learning math or profile policy. Track independent physical-count and transport-regression decisions separately.

Review https://github.com/Lalabot77/LalaRaceAssist/issues/919 and #915, #901, #881, #989, #990 and latest candidate evidence. Follow CODEX_CONTRACT §1b for branch, PR and verification updates. Use codex/919-pit-publication-once and one new draft PR against the designated parent. Avoid closure keywords.

Regression first. Run python3 Tools/CloudFinish/PitCycle/run.py PARENT and repeat with --strict. Retain the exact pre-change matrix and expected failing exit. Extend tests before implementation for held-ready recomputation, prior pending on reset/new entry, orphan exit, stall/slow entry, close visits, late evidence, multiple consumers and authority loss/reacquisition. Add an independent candidate table, including per-lap trace indices. Preserve legacy CloudFinish and Engineer controls. Prove the new tests fail on the parent for the intended reasons, then pass on the candidate.

Prefer one private eligibility bit distinct from ready and public Armed. Grant only on genuine accepted entry, discard carry-over publication/flags on reset or superseding entry, retain display data, gate both DTL and direct publication, spend eligibility when first published, freeze the pending result, and allow only one destructive read via either alias. Retain valid delayed evidence and source selection. Avoid publishing stale evidence after reset, ordinary updates, manual/token flush or cooldown. No lock, timestamp or same-value workarounds. Identify limitations requiring orchestration outside Lite rather than broadening edits.

One visit plus ten changing ordinary laps must give one publication, one successful automatic take, one qualified request, one final debrief and one stop with flat trace after first increment. Repeated takes fail. Locks block adoption without repeated metadata churn. Two complete eligible visits must still publish twice even with equal DTL and one accepted WRITE. Do not invent a second measurement with incomplete pairs. Preserve independent non-learning and no-service observations. Keep the separate clock-wrap and same-lap guard failures visible until specifically resolved.

Record compilation, automated, static/integration and manual gates separately. Require Windows Release / Any CPU with all existing suites, exact-DLL one-visit and two-visit controls and the protected future runtime plan in Replay.md before declaring runtime acceptance. These local steps require separate host authorization. No weakening of #915, #919 or the parent stack. Keep private artifacts off GitHub. Stop at programme review.

---

Follow CODEX_CONTRACT §1c for usage checkpoints, issue updates and resumption.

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

* PitCycleLite.cs only for production. Tools/CloudFinish/PitCycle isolated tests, targeted Pit timing and trace documentation, internal changelog and status. Exclude LalaLaunch, PitEngine, PitDebriefEngine, Summary writer, Engineer, Strategy, dashboards, exports, production project and dependencies.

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
