# CORE TASK 012B — Final Closeout and Parallel Testing Plan

> Historical CORE 012B assignment. Do not issue these blocks unchanged. Use the current #881 campaign, [task template](../CODEX_TASK_TEMPLATE.txt) and [installed-host procedure](../SimHub_Replay_Testing.md). These supersede old host commissioning, dual scheduling, blanket backups and routine DLL rollback. Preserve isolation of test data, evidence, timings, repetitions and acceptance criteria.

For **single-machine operation**, use the [complete desktop assignment](06_Windows_Acceptance_Task.md) unchanged. For **proposed dual operation**, use one block below on each local Windows PC. Use the same new private identifier on both. P01 is an example. The desktop coordinates the handoff. These blocks do not start a second agent, grant simultaneous account access or authorise a production merge.

## Desktop · coordinator

~~~text
CORE TASK 012B — Final Closeout and Parallel Testing Plan
Desktop commissioning and RACE ENGINEER / Daytona / combined acceptance under #881.

I authorise routine local checks, builds, isolated test installation and restoration, supported UI operation, protected replay, evidence collection and reporting on this desktop. Respect Windows and application controls. Do not use live user data, issue native commands, deploy operationally, merge, start another agent or control another PC.

Read AGENTS.md, Docs/Project_Index.md, Docs/Internal/CODEX_CONTRACT.txt §§1a–1c and 8, the guardrails, relevant subsystem docs, RepoStatus, development log, #881 and Docs/Internal/Programme_Consolidation_012. Pin the accepted #988 merge from #881 in an independent clean local register checkout. Check full git status including untracked, deleted and staged files before changes. Preserve existing edits. Fetch origin and verify builds.csv against #985 ancestry and the six owner heads. Record any later main difference before testing.

Use 14_Parallel_Testing.md as the assignment and synchronisation rules. Follow 06 for all build, suite, safety, timing and cleanup details, 11–13 for controls and evidence. In dual mode replace 06's global queue and A–H allocation with the desktop subset below. Use separate local detached worktrees for A,D,E,F,G,H. Keep a separate accepted runner checkout. Create a new private evidence folder outside Git and sync services. Point $private there. Agree an unused campaign ID, here P01. Never write into laptop storage.

From the register root run each command separately and check the exit code.
python -B Tools/Desktop012B.py check
python -B Tools/test_desktop012b.py
python -B Tools/test_parallel012b.py
python -B Tools/Parallel012B.py prepare P01 "$private\desktop.csv" --host desktop

On resume skip prepare. Expect 94 desktop records. Use run IDs P01-desktop-0001 etc. Inventory files and sidecars under 12, verify the individual Daytona recording against R06 and qualify both team roles, Zandvoort and H comparison files. Preserve originals. Verify independent storage, account permissions, display, hardware isolation, versions, data and usable Codex supervision. Commission A locally with VS Release, all suites, timestamped verified backups, protected DLL swap, startup identity, short disposable smoke and verified restoration. Book the two individual smoke tests serially. Exchange a closed readiness summary with the laptop via the owner-approved private channel.

Stay serial until both PCs meet section 14, including the permitted five-minute simultaneous offline trial and independently proven restoration. If no second session is available or permissions or storage are uncertain, release the dual queue and use 06 on this PC. Record any earlier results without duplicating valid work. Continue safe offline work while blocked.

After joint GO collect A controls including local R01-A, then F and G matching team, solo, interruption, storage and display gates. Run desktop-local D and E builds and all Daytona R06 controls together with E off before on. Include R01-Eoff-local. Check parent safety and both closed reports before H. H compares to local E and G only. Run A/H profiling on this PC in a quiet window. Follow the original 1× continuous ranges. Never combine Off/Gap or shorten Spot without the documented agreement. Preserve every child and known failure. Require separate owner supervision for real controls, connected roles, crew and visual sign-off.

After each batch close playback, return Live, close test windows, flush evidence, verify protected state, restore affected protected data, report installed DLL identity and record host status. Stop affected runtime and restore on failure. Use:
python -B Tools/Parallel012B.py report P01 "$private\desktop.csv" --host desktop
After receipt and SHA-256 verification of a closed private laptop export use:
python -B Tools/Parallel012B.py reconcile P01 "$private\desktop.csv" --laptop "$private\laptop.csv"

Report exit 1 means unresolved outcomes and 2 means invalid inputs. Never infer acceptance from exit 0. Review 135 unique originals, three reserve decisions, six local controls, all repetitions and conflicts under 14. Publish only sanitised results to #881. Before interruption restore safely and record independent §1c checkpoints with next IDs, exact hashes, branch, worktree status and blockers. Keep CORE open. No production merge.
~~~

## Laptop · STRATEGY

~~~text
CORE TASK 012B — Final Closeout and Parallel Testing Plan
Laptop commissioning and STRATEGY runtime acceptance under #881.

I authorise routine local checks, builds, isolated test installation and restoration, supported UI operation, protected replay, evidence collection and reporting on this laptop. Respect Windows and application controls. Do not use live user data, issue native commands, deploy operationally, merge, start another agent or control another PC.

Read AGENTS.md, Docs/Project_Index.md, Docs/Internal/CODEX_CONTRACT.txt §§1a–1c and 8, guardrails, relevant subsystem docs, RepoStatus, development log, #881 and Docs/Internal/Programme_Consolidation_012. Confirm the same accepted #988 register SHA and campaign ID as the desktop. Check full clean status including staged, deleted and untracked files, preserve existing edits, fetch origin and verify builds.csv against #985 ancestry and owner heads. Use an independent local clone with separate detached worktrees for A,B,C,D,E. Never share Git metadata, writable data, dashboards, DLLs, profiles, logs, evidence folders or controller outputs with the desktop.

Use 14_Parallel_Testing.md for assignment and synchronisation, 06 for all build, suite, protection, timing and restoration details and 11–13 for requirements and evidence. Replace the global queue and A–H allocation with the laptop subset. Keep the accepted register checkout for the runners. Create a new private nonsynchronised folder outside Git. Point $private there. Use the agreed ID in place of P01.

From the register root run separately and check exits.
python -B Tools/Desktop012B.py check
python -B Tools/test_desktop012b.py
python -B Tools/test_parallel012b.py
python -B Tools/Parallel012B.py prepare P01 "$private\laptop.csv" --host laptop

On resume skip prepare. Expect 50 laptop records. Use IDs P01-laptop-0001 etc. Inventory Zandvoort R01/R02, Imola R03 and both Algarve R04/R05 files, indexes and hashes. Identify missing media and safe authorised copies. Confirm actual licence and session permissions, independent normal UI control, sufficient disk, power, thermals, display, supervision and time for a full run. Never depend on an unverified remote session or shared quota.

Commission local A, VS Release and all suites. Verify backups, protected DLL installation, normal startup, isolated disposable replay and restoration with the desktop idle. Send a private readiness manifest. No simultaneous playback before the jointly arranged five-minute trial and explicit joint GO under 14. If blocked, keep the host restored and continue only safe assigned offline work. No uncoordinated reassignment.

After GO capture A sprint and matching Imola/Algarve controls or verify exact prior evidence. Run B countdown, C first driver, D eligible Summary and E diagnostic shadow in order. Keep D LIVE and matching MANUAL controls and E-off before E-on. Preserve all T variants and negative cases. The desktop owns all R06 rows including D comparison. Do not infer E approval from the laptop alone. Use continuous timestamped 1×, fresh data per run, actual CSV files and measured intervals. Coordinate supervised connected and owner-only cases serially. Keep timing and profiling local and never claim desktop performance from laptop results.

Stop and restore on a failed load, data or authority risk. On batch completion return Live, close test windows, drain writes, verify changes, close the host, record the installed candidate and restore affected protected data, verify hashes and account for legitimate isolated learning. Run:
python -B Tools/Parallel012B.py report P01 "$private\laptop.csv" --host laptop

Exit 1 indicates unresolved rows, 2 invalid input. Investigate every discrepancy. Export only a closed private worksheet and hash manifest via the approved channel. Keep originals. The desktop alone reconciles and posts the programme summary. Before interruption restore safely and write the §1c checkpoint with exact hashes, branch, worktree status, completed and next IDs, failures, unresolved media and owner decisions. No production merge.
~~~
