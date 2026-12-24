# Agent Entry Point

Start with `Docs/Project_Index.md`.
For Dash Studio dashboards, overlays and widgets, read Docs/Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md before editing.

---

## Mandatory Working Order

1. Read `Docs/Project_Index.md`.
2. Read `Docs/Internal/CODEX_CONTRACT.txt`.
3. Read relevant `Docs/Subsystems/` documents.
4. Check `Docs/RepoStatus.md`.
5. Review relevant entries in `Docs/Internal/Development_Changelog.md`.

## Task administration

Use [the contract](Docs/Internal/CODEX_CONTRACT.txt) §§1a–1d and `Docs/Internal/CODEX_TASK_TEMPLATE.txt`. Start with WORKSTREAM NNN — Title, including any continuation letter per §1d. Request that exact numbered conversation title. Specify environment, new or existing conversation and state. Use concise ordinary commentary for progress. Reserve one copyable block for each substantive handover or final return. Check #881 and the programme register before allocation. Apply standing authority without repeating approved decisions. Use [Codex permissions](Docs/Internal/Codex_Permissions.md) for host guidance. Record routine closeout on #881. Return verification, disposition and archive advice to the review destination under §1d. End every progress report, checkpoint, owner-review request, handover and return with the standalone `RETURN TO: <exact ChatGPT conversation name>` line per contract §13. Supply each self-contained Codex instruction with all applicable amendments in one copyable text block. Put each complete task return in one copyable text block with the destination as its final content line.

## Git and build rules

* Start new branches from current `origin/main`. Continue verified candidates on their own branches. Use independent worktrees for concurrent tasks. Never develop on main.
* Follow standing project authority in `Docs/Internal/CODEX_CONTRACT.txt` §1a. Task branch commits and pushes are authorised within scope. Merging to `main` requires explicit user approval.
* Keep the target framework at .NET Framework 4.8 and use the explicitly configured C# 7.3 language version.
* For builds, locate the installed Visual Studio `MSBuild.exe` (for example with `vswhere`) and use it as the authoritative engine for this classic WPF/.NET Framework solution. Do not treat `dotnet build` as authoritative unless it independently produces the WPF-generated code and passes.
* Report verification separately at four levels: compilation, automated logic tests, static/integration checks, and manual SimHub runtime checks. Never claim SimHub runtime verification unless the plugin was actually loaded and exercised in SimHub.

---

## Core Rules

* Subsystems own logic
* Do not move logic across subsystem boundaries
* Prefer local edits over central expansion
* Do not introduce new ownership paths without explicit requirement

---

## Documentation Rules

* Documentation must match final behavior
* GitHub docs are part of the product
* Update docs in the same task as code

---

## Stability Rules

* Do not introduce unintended behaviour changes
* Respect system invariants
* Avoid timing or telemetry side effects

---

## Task Approach

* Always perform analysis before editing
* Always identify risks
* Always declare behaviour changes

---

## Repo Truth Hierarchy

1. Subsystem docs (source of truth)
2. RepoStatus.md (current validated state)
3. Code (implementation)
4. Code_Snapshot.md (orientation only)
