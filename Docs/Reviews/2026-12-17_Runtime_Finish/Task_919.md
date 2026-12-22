CODEX TASK - #919 Bind v2 Summary evidence to a confirmed race

Use Docs/Internal/CODEX_CONTRACT.txt as mandatory policy.
Use Docs/Project_Index.md as canonical entry point.
For Dash Studio dashboards, overlays and widgets, read Docs/Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md before editing.

---

Goal

Produce one complete green-to-first-driver row and an independent trace per eligible epoch. Preserve the v2 reader contract and legitimate zeros. Make all five #919 negative controls green using the actual writer.

---

Context

Only after owner acceptance of Summary_919.md and #887/#886 lifecycle verification. Branch codex/919-summary-epoch. Confirm #922 and #901 controls. Samples can differ from Controls. Same-type token changes and absent start flags are significant.

Read https://github.com/Lalabot77/LalaRaceAssist/issues/919 and all discussion. Revalidate draft PRs #965 and #967 against fetched main. Read Docs/Reviews/2026-12-17_Runtime_Finish in #967 and the Task 013 controls in #957, without merging those branches. Follow CODEX_CONTRACT §1b for branch and PR references, rollback, findings, decisions, verification and status. Keep issues open.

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

* Internal: yes/no
* Public: yes/no
* Summary (1–3 bullets if needed)

Recent change alignment

* Confirm this task does NOT conflict with recent subsystem changes
* If overlap exists: explain how compatibility is preserved

---

Edit boundaries

Allowed

* SessionSummaryRuntime.cs, SessionSummaryLogger.cs and SessionFileManager.cs for per-epoch ownership and unique paths. LalaLaunch.cs only for Summary handoffs. Tools/FinishRegression Summary controls, isolated tests and relevant docs. No change to public exports, CSV layout, Strategy calculations, finish detection, Engineer, runtime dependencies or profiles.

Do NOT

* expand scope
* refactor unrelated systems
* modify other subsystems

---

Phase 2 - Implementation

Explicit behaviour statement

Yes. Summary eligibility and trace boundaries change. Keep incomplete or late races out of full-race comparisons. Preserve completed rows, existing files and current numeric compatibility.

Before editing

* confirm invariants
* confirm boundaries
* confirm docs impact

---

Implementation rules

First reproduce the five failures with run.py --summary --strict. Add failing controls for token-only changes, same key restart, identical names in one second, caution restart, missing level, replay rewind, car mismatch, interrupted races, valid zeros and post-green plan edits. Use explicit eligibility. Capture matching LIVE or deliberate matching MANUAL plan, profile, time and fuel once at a verified first green. Reject stale snapshots. Deduplicate callbacks before and after emission. Never reopen solely on type churn. Distinguish first driver from class and overall. Only compute actual laps down from same-epoch absolute winning and driver counts. Leave unavailable fields blank. Correlate final eligible lap before closing, without a cooldown row. Keep trace ownership isolated even on abort. No synthetic end event.

Validate actual parsed v2 rows with independent expected figures from Summary_919.md, including lap 12 once, 28 + 4 − 2 = 30 L used and 1234.2 seconds. Replace historical defect pins with corrected expectations on the implementation branch. Preserve the original reproduction at #967. Run full Strategy and relevant Engineer suites. Require continuous 1× pre-grid to cooldown replay, rolling and standing starts, connected verification and protected cleanup per Task 014 checklist under separate approval. Stop at draft review. No merge or deployment.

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

Confirm

* Scope respected
* Invariants hold
* No unintended behaviour changes
* Edge cases handled
* Docs match final state
* RepoStatus updated
* GitHub docs reviewed
* Changelog classification included
* Build with located Visual Studio MSBuild for this classic WPF/.NET Framework solution; report engine, configuration, warnings, and errors. Treat `dotnet build` as non-authoritative unless it independently generates WPF code and passes.

Verification levels (state each as completed, failed, or not performed)

1. Compilation verification — Visual Studio MSBuild command/configuration and result.
2. Automated logic testing — tests run, or state that no test project/tests exist.
3. Static and integration checks — checks performed and scope/results.
4. Manual SimHub runtime verification — claim completed only after actually loading and testing the plugin in SimHub; otherwise state not performed.

Optional runtime integration testing (risk-based; after build/static verification)

* Decide whether runtime testing is required for this task. It is optional and must not become a universal completion requirement.
* Runtime testing is likely appropriate for changes involving telemetry interpretation or session lifecycle, Strategy/fuel calculations, learning or persistence, pit timing/refuelling, dashboard expressions/exports, live-telemetry UI workflows, or interactions between subsystems.
* It may not be necessary for documentation-only changes, isolated visual polish with no behavioral impact, or simple internal refactoring when existing verification is sufficient.
* Record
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

Mandatory final-response format

* Return the entire final response inside exactly one fenced text block.
* The opening line must be three backticks followed immediately by `text`; the closing line must be three backticks.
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
