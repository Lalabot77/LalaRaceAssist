CODEX TASK - #911 Compare live overall crossings in shadow mode

Use Docs/Internal/CODEX_CONTRACT.txt as mandatory policy.
Use Docs/Project_Index.md as canonical entry point.
For Dash Studio dashboards, overlays and widgets, read Docs/Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md before editing.

---

Goal

Record a private per-lap comparison between the unchanged live projection and an independently tested prediction from coherent overall P1 and player progress. Require identical production guidance and accepted Strategy outputs with or without shadow.

---

Context

Only after owner approval of Shadow_911.md, #887/#886 finish evidence and the #901 baseline. Branch codex/911-overall-shadow. Pace and Projection owns sampling, Strategy owns crossing semantics from #883 and #920. #919 is required for automated CSV scoring only. Keep #912 disabled.

Read https://github.com/Lalabot77/LalaRaceAssist/issues/911 and all discussion. Revalidate draft PRs #965 and #967 against fetched main. Read Docs/Reviews/2026-12-17_Runtime_Finish in #967 and the Task 013 controls in #957, without merging those branches. Follow CODEX_CONTRACT §1b for branch and PR references, rollback, findings, decisions, verification and status. Keep issues open.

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

* LalaLaunch.cs only at existing projection sample and diagnostic seams. FuelProjectionMath.cs for pure bounded shadow logic. FuelCalcs.cs only for behaviour-neutral sharing of pure comparison helpers under exact parity. Isolated regression controls, Tools/StrategyRegression.cs and relevant docs. No project changes, public properties, dashboard changes, plan mutations, Engineer, persistence, Summary or new configuration.

Do NOT

* expand scope
* refactor unrelated systems
* modify other subsystems

---

Phase 2 - Implementation

Explicit behaviour statement

Yes, diagnostic output only under existing verbose logging. No effect on live projection, planner, fuel, pit, finish latches, class competition or Monitor.

Before editing

* confirm invariants
* confirm boundaries
* confirm docs impact

---

Implementation rules

Reproduce Task 014 examples with failing controls first. Read coherent CarIdxLapCompleted and LapDistPct for unique in-world overall P1 and authorised player. Cross-check the absolute player count. Reject stale or split wraps, changed roles, nonmonotone time, ambiguous definitions, pit uncertainty and unqualified pace. Require a consistent second frame on recovery. Reset on epoch change and P1 change. Handle player leadership and lapped ties. Compare no outstanding loss against explicit remaining commitments only. No inferred opponent fills or duplicate formation and lapping deductions. Keep measured elapsed and driving seconds separate. Stop at first observed overall finish. Use #886 observations for retrospective scoring. Preserve production if shadow fails.

Prove deterministic parity with the independent event grid and accepted tie examples. Share pure helpers without a second authoritative solver. Measure cost and allocations. Emit bounded transition and lap diagnostics from Shadow_911.md. Compare baseline and candidate Strategy scenarios and downstream logs with shadow on and off. Require protected 1× single and multiclass, lap and timed, lead changes and final-stop replays plus connected verification under separate authorisation. No merge, deployment or activation. Return draft for review.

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
