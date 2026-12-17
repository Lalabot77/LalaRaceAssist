# Task 014 · Runtime finish candidates

## Owner review

1. [Draft #965](https://github.com/Lalabot77/LalaRaceAssist/pull/965) · #887 countdown from main. [Draft #967](https://github.com/Lalabot77/LalaRaceAssist/pull/967) · #886 first player finish on #965. Review in that order. No merge, deployment or runtime acceptance.
2. [Comparison, epoch rules, residual risks and precise Windows checklist](Verification.md) · [Cloud commands](../../../Tools/FinishRegression/README.md). Final isolated timing checks 39,905/39,905. Subset build and logic only.
3. [#919 writer evidence](Summary_919.md) · [Paste-ready #919 task](Task_919.md). Five independent red controls remain. No Summary implementation edits.
4. [#911 isolated model](Shadow_911.md) · [Paste-ready #911 task](Task_911.md). 12,150 decimal event comparisons agree. No new live advice. No production solver changes.

### Decisions and next checkpoint

Review actual zero sampling tolerance, availability of both format flags, same-frame driver checkered requirement, state-6 exclusion and restart evidence after replay. Keep conservative unknowns until host evidence supports a change. Confirm green-only full rows, unmatched MANUAL eligibility and treatment of partial data for #919. Keep unknown P1 service as sensitivity only and agree shadow logging cadence for #911. Defer #912 activation. The two future tasks require separate authorisation.

Branches codex/887-countdown-validity and codex/886-first-driver-finish. Checkpoints 2319ddc → 7952790 → 3b7a216 (countdown), fedae41 → 87859b8 → d706b40 (driver and reset controls), 147d837 (writer), 714d681 (projection and reusable harness), then the verification commit containing this index. Resume from the PR heads with a clean checkout. Recheck origin/main and the issue threads first. Windows and connected gates outstanding.

## #887 · Countdown validity

Branch `codex/887-countdown-validity` from clean fetched main **82e5581e8e8d0bc0b721d8676001c3b5abed3e03**, also rollback. #936 accepted presentation, #935 and #927 Engineer, #844 per-car trust and #814 suppression retained. Open #918, #925, #956 and #963 left separate. [Task 013](https://github.com/Lalabot77/LalaRaceAssist/pull/957) at a2f201a supplied controls, never merged. Review standalone countdown PR before its #886 dependent.

DataUpdate reads Telemetry.SessionTimeRemain via SafeReadDouble (missing/error → NaN, numeric −1 passes through). The upstream origin of −1 is unresolved. Previously any non-NaN value implied timed, so −1 could select phase 2, LastLapLikely and suppression of REFUEL OFF, MFD FUEL LOW and caution BASELINE SHORT. Separately 1→0.4 after a lap latched the origin early.

At 7952790 the finish owner requires an explicit timed, non-lap-limited definition and finite nonnegative samples. Only an observed positive running sample can arm the next zero. The session clock must advance, allowing the zero sample up to 50 ms early for read skew and 1 s late for sparse frames. Provisional bounds reject implausible zeroes and large seeks. Use the observed frame time. A first-lap crossing is valid. Negative, NaN, infinite, missing or late uncorroborated zero gives no new expiry. Grid, positive-clock rewind and timing reset clear proof. Verified expiry survives later unavailable countdown. A skipped zero or loss of definition at the edge can leave the origin unavailable. Verify actual cadence, format flags including dual limits and any post-zero sentinel at 1× before accepting these bounds. No early projection activation or fuel formula change. Host state 5/6 and separate per-car flag gates remain authoritative.

### Verification and scope

1. **Compilation** · Temporary .NET 8 SDK Release C# 7.3 subset, zero warnings and errors. Visual Studio/.NET Framework 4.8 WPF build unperformed.
2. **Logic** · [Runner](../../../Tools/FinishRegression/README.md). Regression-first 2319ddc recorded 84/212 failing assertions on baseline. Expanded checks failed 119/247 on baseline and passed 247/247 at 7952790. Each sequence checks multiple signals, including the actual warning suppression predicate.
3. **Static** · VersionManifestAudit, all nine top-level package audits and git diff --check passed. No registration, dependency, UI, Engineer, Summary, planner or project changes. Property Snapshot list reviewed: yes, existing ResolvePropertySnapshotGroup assigns Race/RaceFinish to CarOppH2H and Fuel/MonitorSystem to FuelStrategy. Internal and driver-visible fix. Reviewed Project Index, parameter/log inventory, tooltips, user guide, quick start, README and release changelog. Existing navigation, setup, controls and tooltips remain accurate. Driver note in Fuel Guidance. No release notes until release preparation.
4. **Runtime** · Windows suites, SimHub, deployment and connected verification unperformed. On Windows rebuild LaunchPlugin.sln with vswhere-located Visual Studio MSBuild Release / Any CPU, run Tools/Test-Strategy.ps1 and relevant Engineer suites in isolation. Follow contract §8b and [replay procedure](../../Internal/SimHub_Replay_Testing.md) under separate authorisation. Compare the first 60 seconds of 20261005_104221 and 20261005_101106 at continuous 1× with matched profile and hashes. Record raw clocks, flags, format, completed count, phase, likely, Monitor and origin across actual expiry, laps-only, late join and cooldown. Repeat at a connected start and finish. Keep issues open until verified.

Checkpoints use the branch log. Run `git log --format='%H %s%n%b' 82e5581..HEAD` and `git status --short --branch` on resume. Preserve existing edits and limits. No deployment or merge in Task 014.
