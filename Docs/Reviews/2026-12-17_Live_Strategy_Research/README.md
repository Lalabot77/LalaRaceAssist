# Task 013 · Live strategy research

**[Draft #957](https://github.com/Lalabot77/LalaRaceAssist/pull/957) · Review only.** Internal research on `codex/013-live-strategy-research`, based on clean fetched [82e5581e8e8d0bc0b721d8676001c3b5abed3e03](https://github.com/Lalabot77/LalaRaceAssist/commit/82e5581e8e8d0bc0b721d8676001c3b5abed3e03). Stop for owner review. No changes to product behaviour, project, dependencies, deployment, public contracts, shared truth documents or parallel work. All source line references use this baseline and paths from the repository root. Synthetic data only.

## Read in this order

1. [Executive summary](Executive_Summary.md) and [provisional decisions and alternatives](Owner_Decisions.md)
2. [Runtime architecture and data flow](Runtime_Architecture.md), [clock and finish evidence](Finish_Detection_Review.md), [Engineer integration handover](Race_Engineer_Integration.md)
3. [Overall leader and crossings](Live_Finish_Prediction.md), [final service](Final_Stop.md), [reserve release](Contingency_Release.md) and [achievable saving](Fuel_Saving_Feasibility.md)
4. [Conditional strategic windows](Strategic_Pit_Windows.md)
5. [Independent test matrix](Independent_Test_Matrix.md), [research files including an isolated C# probe](model/), [synthetic scenarios](model/scenarios.csv) and [verification and local replay matrix](Verification_Report.md)
6. [Roadmap](Implementation_Roadmap.md) and [three standalone Codex tasks](Proposed_Codex_Tasks.md)

## Programme at preflight

GitHub [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) and issue discussions checked. Accepted merges in order, short hashes from first-parent history.

|PR|Commit|Constraint|
|---|---|---|
|#908|b6c1df9|#882 whole stints, carry, formation once|
|#913|212b99e|#883 timed crossings and conditional coverage|
|#922|67b9a2e|#909 sustained losses and Race-entry capture|
|#923|007f647|#920 winning cap and matched PreRace|
|#924|2af85d2|#884 separate passive comparisons|
|#926|bd807b9|#885 condition-specific learning|
|#928, #930|2950829, 182c92e|#910 invalid edits withdraw results|
|#927, #934, #935|fbb1ea8, 0610170, 9fdec85|Engineer milestones, dashboard standard and Overview v0.3|
|#936|82e5581|#914 presentation and regression baseline|

At preflight #918 and #925 were open Engineer discovery and architecture branches. Concurrent [draft #956](https://github.com/Lalabot77/LalaRaceAssist/pull/956) appeared during research. It proposes interrupted-session and visit recovery work. No part of it was applied. Use accepted main for integration. Outstanding #901 covers verification including connected controls. #907 affects manual constraints on #921. #886/#887 affect evidence for #919 and #911. #912 needs trusted distance. No decisions here resolve #888–890 attribution or #898–900 Engineer design.

## Working agreement and continuity

Read AGENTS, Project Index, contract, guardrails, task template, Strategy system and subsystem references, Engineer architecture, RepoStatus and relevant changelog. Internal-only classification. User limits override shared documentation updates. No SimHub operation authorised. Linux has Python 3.12, Git and Node, no Visual Studio WPF toolchain. Empty workspace populated via Git HTTPS and main fetched again. No private inputs needed.

The checkpoint ledger is the branch history. Run `git log --reverse --format='%H %s%n%b' 82e5581..HEAD` and `git status --short --branch`. Each checkpoint SHA identifies its own tree, completed phases, findings, checks and next work. At resume verify issue status, remote and local HEAD, inspect any edits before proceeding, retain original authority and rerun only invalidated work. Never merge or continue into implementation from this assignment.
