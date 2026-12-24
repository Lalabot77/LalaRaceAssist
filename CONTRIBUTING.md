# Contributing

This project uses strict engineering discipline.

---

## Before contributing

* Read Docs/Project_Index.md
* Read Docs/Internal/CODEX_CONTRACT.txt
* Read Docs/RepoStatus.md and relevant entries in Docs/Internal/Development_Changelog.md
* Understand subsystem boundaries

## Git and validation

* Start new branches from current `origin/main`. Continue verified candidates on their own branches. Use independent worktrees for concurrent tasks. Never develop on main.
* Contract §1a authorises in-scope task commits, pushes and PRs. Use [the permissions guide](Docs/Internal/Codex_Permissions.md) for app controls. Batch owner decisions where practical. Each merge to main, remote deletion, destructive operation, material scope change, production acceptance and release needs explicit approval.
* Keep the plugin target at .NET Framework 4.8 and use C# 7.3 as enforced by the project file.
* Follow contract §8b. Check documentation statically. Build and test code changes. Explain any unavailable validation.

---

## Development principles

* Keep changes scoped and minimal
* Do not introduce new systems without approval
* Respect ownership boundaries

---

## Documentation

* Plan substantive documentation updates in the same PR. Record completed merges, closures and housekeeping on #881 without a follow-up PR for routine status alone.
* GitHub-facing docs are part of the product
* Documentation must reflect final behavior

---

## Pull Requests

Use WORKSTREAM NNN — Title with any continuation letter per [contract §1d](Docs/Internal/CODEX_CONTRACT.txt). Each PR must include:

* Clear description of change
* Behaviour impact (yes/no)
* Risk assessment
* Documentation updates
* Changelog classification

---

## What not to do

* Do not refactor unrelated code
* Do not expand scope
* Do not introduce breaking changes without approval

---

## Philosophy

* Stability over cleverness
* Clarity over abstraction
* Explicit behaviour over implicit assumptions
