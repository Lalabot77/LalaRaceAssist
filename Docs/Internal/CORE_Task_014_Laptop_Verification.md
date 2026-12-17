# CORE TASK 014 — Laptop Strategy Runtime Acceptance

[Programme #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [Accepted allocation](Programme_Consolidation_012/14_Parallel_Testing.md) · [Frozen builds](Programme_Consolidation_012/builds.csv)

**Checkpoint, 17 December 2026.** Windows compilation and offline verification advanced through A–E. SimHub runtime acceptance remains open. The laptop worksheet has 50 assigned records, with six partial build or safety records and 44 pending records. No worksheet runtime record has been credited. This checkpoint has no product behaviour or public changelog impact.

## Identity, host and protection

Accepted `origin/main` was fetched and independently checked at `a1ac0782bbf4a80f410369f8bd2973b8a2037901`. Its production tree equals frozen A. Git ancestry confirms A → B → C → D → E and reachability from draft #985. Each live owner head matches the corresponding frozen tree outside `Docs` and `Tools`. Each frozen stage was checked out clean and detached. The machine-specific report lives on `codex/881-core-014-laptop-verification`, based on accepted main.

| Stage | Frozen source | Current owner head | Final local Release DLL SHA-256 |
|---|---|---|---|
| A | `fca4620fb58c67b9b7271881070511f7e0c55bcf` | Accepted main above | `C8C1FB645BEDBD54CF30F737806880C15F5A4C0E1363419F09BE583B6EC19DBF` |
| B [#965](https://github.com/Lalabot77/LalaRaceAssist/pull/965) | `2732af46983aaf874d5dc97444151c97dd91e8a7` | `849ba809e1ab6401d9a522792fc2290aaa4d4d71` | `5ED9EB96C1330ABA2416FE73AACA058CA554D59646D9269577DDE81C8234DD58` |
| C [#967](https://github.com/Lalabot77/LalaRaceAssist/pull/967) | `45bf8efaa62d35e0f37bd10512e682d3a118f45a` | `79646ba161f37271d5e270af04f625314eb28be3` | `E7B5BA60F42C5243B9F6036ADA3614E221583EDF9B83706202143607FF23BC98` |
| D [#971](https://github.com/Lalabot77/LalaRaceAssist/pull/971) | `540997efb9f898eb19977b0a9699cb57962b8f0c` | `e03221f645eca8de0283c80b2d1b7d7178769400` | `9C28DC744FFFCEA645A030FA7CDD39A442C714B70002EAA298D44A5CE19EFB66` |
| E [#972](https://github.com/Lalabot77/LalaRaceAssist/pull/972) | `cd72c10a798fd7c605347df56d925730c343f069` | `3db63184903f79e65a805428cbb8272d032ce0a1` | `5D7EDC1A8A051F92EE1BAAB78E5F4D2855BDBE06F115706681FFA00FCD4758DF` |

Windows 26H2 build 26300.10251, Visual Studio 18 Community MSBuild 18.12.3, .NET Framework 4.8 reference assemblies and installed SimHub 9.13.11 were present. The drive had approximately 730 GB free at preflight. SimHub started and ended this checkpoint closed. The installed plugin is 1.1.0.0, SHA-256 `D56C5EDE4140F71ECAD859C60E9F6F7005E11371CB6493060E86F87C3654B1AC`. The original DLL, plugin-data tree and Lala session/launch log trees were copied and verified by hash. The closing comparison found 315 matching files and zero additions in those trees. No settings, diagnostics, original recordings, active installation files or power settings were changed. A protected install, startup and restore rehearsal, complete writable-path isolation check and unattended power readiness still need runtime commissioning.

Strategy and Fuel Model own planning and guidance. iRacing/SimHub clocks, role, identity, progress and fuel feed RaceFinish and the Summary lifecycle. Summary owns its capture and CSV, Profiles own learning, and dashboards and Race Engineer remain downstream consumers. The latest programme merge #988 changed the register and test tools. The primary verification risks are stale clocks and identities, first-line versus cooldown timing, replay-generated writes, and evidence collected on different seeds or host configurations.

## Four verification levels

1. **Compilation — PASS A–E.** Visual Studio MSBuild rebuilt `LaunchPlugin.sln` using `/t:Rebuild /p:Configuration=Release "/p:Platform=Any CPU" /nr:false`, C# 7.3, .NET Framework 4.8, generated WPF source and the installed SimHub references. All builds had zero warnings and errors. SimHub references include GameReaderCommon, SimHub.Plugins, SimHub.Logging, SimHubWPF, log4net, NCalc, Newtonsoft.Json, MahApps.Metro, AvalonDock and GongSolutions.WPF.DragDrop. The table records each post-Driver rebuild DLL, assembly version 1.1.0.0. The pre-Driver and post-Driver hashes differed and were recorded separately. The accepted-main checkout also compiled independently.
2. **Automated logic — evaluated for A–E.** The Windows Driver, Strategy, Engineer, EngineerDashboard and EngineerView commands all exited zero on each stage. Driver distinguishes compiled checks from source-only skips. For each stage, Strategy included 4,608 independent timed and 3,888 lap-limited crossing cases, plus 5,040 minimum-stop cases. Engineer passed 182 cases and EngineerView exercised compiled WPF navigation and local edits under a synthetic host. The canonical programme used a private, checksum-verified .NET 8.0.428 SDK for the source fixtures. Main Messaging passed 10 assertions and matched 10 reviewed known findings. It is absent from the frozen checkouts, whose production trees are equivalent to A for Messaging. The disposable persistence fixture initially failed at create-only hard-link seeding under the sandbox. Normal-permission reruns passed all seven checks per stage without changing the fixture or its assertions. The full canonical programme rerun exited zero for every stage and retained the reviewed known results.
3. **Static and integration — PASS for the checked contracts, with known findings.** The dashboard validator matched the fingerprint for six known errors, plus 23 warnings and 16 informational groups. Dashboard structure, manifest and worksheet fixture tests passed. The laptop worksheet remains separate from the shared register. Property Snapshot list reviewed: yes, by registration and routing diff across A–E. The candidate changes do not add or remove registrations or alter the group resolver. Live snapshot capture remains pending.
4. **Manual SimHub runtime — NOT RUN.** There was no qualifying CORE TASK 013 checkpoint confirming a serial slot for the first laptop smoke, no joint trial and no joint GO. No offline result discharges continuous 1× playback, accelerated in-app scouting, baseline comparisons, live property capture, connected iRacing, hardware or desktop cross-host evidence.

## Strategy gates

| Candidate | Offline outcome | Runtime acceptance |
|---|---|---|
| A | CloudFinish matched 7,857 known timing failures and five known strict writer failures. The legacy Summary controls reproduced both known groups. | R01 baseline and matched Imola/Algarve reserves remain open. No prior or desktop record established equivalence at the required scope. |
| B [#887](https://github.com/Lalabot77/LalaRaceAssist/issues/887) | Zero countdown failures. The 5,113 known driver and lifecycle failures and five strict writer failures remained. The fixture distinguishes valid zero, unknown values, recovery, rewind and conflicting limits. | Countdown visibility and validity, final-lap eligibility, fuel warning suppression, session changes and replay discontinuities remain open in host. |
| C [#886](https://github.com/Lalabot77/LalaRaceAssist/issues/886) | All 39,905 timing assertions passed. Five strict writer failures remained as expected. | The historical Zandvoort +44.2 s to +156.0 s cooldown case still needs continuous 1× on the actual recording with separate leader and driver evidence. |
| D [#919](https://github.com/Lalabot77/LalaRaceAssist/issues/919) | Timing and strict writer passed. The CORE 010 comparison retains the two legacy known groups and candidate checks passed. A separate production-DLL probe exercised the real writer in a disposable application directory. It parsed exact v2 columns, first finish, duplicate and cooldown exclusion, fuel and pit values, unknown fields and separate traces with synthesized final-lap rows. An eligible synthetic replay persisted only under the private test root. | Genuine green and source ordering, matched planner/profile values, telemetry-derived pit/fuel evidence, delayed learning callbacks and operational replay/write policy remain open. |
| E [#911](https://github.com/Lalabot77/LalaRaceAssist/issues/911) | Timing, writer, 47 sampling, 46,696 release and 4,620 bitwise D-parent parity assertions passed. E also matched the D production writer probe. The explicit-zero allowance DEBUG failure remains known in every stage. | E-off before E-on, observed convergence and measured finish accuracy, late state withdrawal, diagnostic configuration and parent parity in host remain open. |

Source-based Driver controls retained six known #942 findings. The dashboard findings, Messaging known set and explicit-zero allowance are tracked separately from the recovered persistence environment failure. The isolated D/E writer fed synthetic events directly into the compiled assembly. Operations such as real telemetry dispatch, profile learning and loaded-host persistence still need direct verification.

## Local recordings

| Worksheet | Local asset | Inspection |
|---|---|---|
| R01 | Zandvoort `20261005_104221` | Payload, index and metadata present and hashed. Read-only index clock ends at 1409.049 s. |
| R02 | Zandvoort `20261005_101106` | Missing locally. Check the desktop or an approved closed copy. |
| R03 | Imola `20260312_203911` | Payload and sidecars present and hashed. Index clock ends at 4061.863 s. |
| R04 | Algarve `20260122_144613` | Payload and sidecars present and hashed. Index clock ends at 1748.541 s. |
| R05 | Algarve `20260120_215234` | Missing locally. Check the desktop or an approved closed copy. |

The Zandvoort wet and shorter finish scouts `20261004_194419` and `20250908_204522` were also found and hashed. The read-only index checks used an inferred record layout and checked increasing offsets, bounded file pointers and clock order. Telemetry events and vehicle roles were not verified by those checks. No recording substitute was applied.

## Continuation

- Confirm an idle desktop window, finish laptop path/permissions commissioning and exercise the protected A smoke and rollback in disposable data. Coordinate the five-minute two-host offline trial on the same batch ID. Obtain joint GO before parallel playback. The private provisional worksheet uses `core-881-014`.
- Capture A sprint and the Imola/Algarve reserves before advancing through B/C/D/E. Keep the D controls and separate E-off and E-on runs, uninterrupted lead-ins, timing windows, directed variants and original worksheet rows. Qualify the missing media and required directed assets. Preserve supervised connected and explicit owner judgement gates.
- Verify actual deployment hashes against the DLLs above or record a new matched identity if a rebuild is required. The checkpoint starts with the original DLL in place, SimHub closed, no replay identity or position, no keep-awake mechanism and no required restoration.
- Private evidence contains the full command logs, hashes, 50-row worksheet, isolated synthetic writer outputs and backup manifest. Share redacted findings and worksheet outcomes with the desktop task. The available laptop build and offline results can corroborate future checks, but supply no desktop playback or performance credit.
- Recommend holding #965, #967, #971 and #972 individually until their runtime gates and outstanding owner decisions are resolved. Preserve #985 and the production branch ancestry.
