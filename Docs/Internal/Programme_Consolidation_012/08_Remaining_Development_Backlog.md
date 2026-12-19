# CORE TASK 012 — Programme Consolidation

[Programme tracker #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) plus the 63 other open issues at inventory. This is a recommended sequence after consolidation. GitHub issues retain their own acceptance criteria. No implementation or closure implied. Protect data first, then prove team identity and driver isolation before relying on guidance. Keep #901 explicit zero versus missing evidence separate from #979 timed ties. #914 has accepted readability work, so check remaining criteria before reopening implementation.

## Protect data and startup

Profiles, settings, Pit, presets, Launch and MSGV1

- [#940](https://github.com/Lalabot77/LalaRaceAssist/issues/940) TH01 · Preserve unreadable car profiles through startup and shutdown
- [#941](https://github.com/Lalabot77/LalaRaceAssist/issues/941) TH02 · Protect GlobalSettings against fallback overwrite and interrupted writes
- [#945](https://github.com/Lalabot77/LalaRaceAssist/issues/945) TH06 · Protect all tracks after a failed marker store load
- [#961](https://github.com/Lalabot77/LalaRaceAssist/issues/961) TH35 · Validate message IDs before constructing the startup dictionary
- [#951](https://github.com/Lalabot77/LalaRaceAssist/issues/951) TH12 · Separate preset read failures from seeding and preserve known-good backups
- [#952](https://github.com/Lalabot77/LalaRaceAssist/issues/952) TH13 · Harden launch trace ownership on I/O failure and filename collision

## Daytona identity and operations

Race Engineer and driver owners

- [#898](https://github.com/Lalabot77/LalaRaceAssist/issues/898) January 2027 · Establish which telemetry is usable in driver and spectator contexts
- [#899](https://github.com/Lalabot77/LalaRaceAssist/issues/899) January 2027 · Define team-car identity, spectator context and safe subsystem reuse
- [#900](https://github.com/Lalabot77/LalaRaceAssist/issues/900) January 2027 · Agree Race Engineer dashboard requirements and Daytona readiness criteria
- [#915](https://github.com/Lalabot77/LalaRaceAssist/issues/915) Review pit cycle splitting and retained learning during a team driver change
- [#916](https://github.com/Lalabot77/LalaRaceAssist/issues/916) Verify spectator fuel validity and Basic strategy routing
- [#917](https://github.com/Lalabot77/LalaRaceAssist/issues/917) Review P0 display during camera-related rank dropouts
- [#929](https://github.com/Lalabot77/LalaRaceAssist/issues/929) Define a detached Strategy continuation contract for Race Engineer forecasts
- [#931](https://github.com/Lalabot77/LalaRaceAssist/issues/931) Race Engineer · Distinguish team incident count, next penalty threshold and disqualification limit
- [#932](https://github.com/Lalabot77/LalaRaceAssist/issues/932) Race Engineer · Preserve explicitly paused replay display without weakening live freshness
- [#938](https://github.com/Lalabot77/LalaRaceAssist/issues/938) CarSA · Verify individual penalty flag decoding and compromised status lifetime
- [#939](https://github.com/Lalabot77/LalaRaceAssist/issues/939) Messaging · Verify fallback approach time and selected subject before traffic highlighting
- [#888](https://github.com/Lalabot77/LalaRaceAssist/issues/888) Check Daytona pit guidance near the entry line with matched markers
- [#889](https://github.com/Lalabot77/LalaRaceAssist/issues/889) Measure PitExit class predictions against actual exit on the same basis
- [#890](https://github.com/Lalabot77/LalaRaceAssist/issues/890) Verify League Class end to end using the actual Imola event roster

## Build, replay, hardware and dashboard safety

Verification and Dash Studio

- [#901](https://github.com/Lalabot77/LalaRaceAssist/issues/901) Expand the isolated Strategy fixture with independent fuel and distance checks
- [#902](https://github.com/Lalabot77/LalaRaceAssist/issues/902) Complete outstanding replay coverage and identify missing test assets
- [#903](https://github.com/Lalabot77/LalaRaceAssist/issues/903) Verify connected iRacing, physical controls, audio and pit command acknowledgement
- [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904) Validate dashboard and overlay rendering against plugin state and message priority
- [#955](https://github.com/Lalabot77/LalaRaceAssist/issues/955) TH16 · Record reproducible SimHub reference and test prerequisites
- [#954](https://github.com/Lalabot77/LalaRaceAssist/issues/954) TH15 · Reconcile snapshot routing, cadence and recovery diagnostics with source
- [#933](https://github.com/Lalabot77/LalaRaceAssist/issues/933) Dash Studio construction standard, editor experiments and maintainability audit
- [#943](https://github.com/Lalabot77/LalaRaceAssist/issues/943) TH04 · Repair the unregistered launch toggle in shipped popup copies
- [#944](https://github.com/Lalabot77/LalaRaceAssist/issues/944) TH05 · Resolve stale PitExit sizing and Track Learning source bindings in Strategy
- [#950](https://github.com/Lalabot77/LalaRaceAssist/issues/950) TH11 · Check JS version constants and packaged binding contracts at release
- [#953](https://github.com/Lalabot77/LalaRaceAssist/issues/953) TH14 · Characterise Monitor arbitration independently of display wording
- [#958](https://github.com/Lalabot77/LalaRaceAssist/issues/958) TH28 · Add isolated continuity and boundary fixtures for non-Strategy engines
- [#942](https://github.com/Lalabot77/LalaRaceAssist/issues/942) TH03 · Make Rejoin threat demotion holds reachable

## Runtime evidence then Strategy

Strategy, finish timing and Summary

- [#887](https://github.com/Lalabot77/LalaRaceAssist/issues/887) Distinguish missing countdown data from a genuine final lap at race start
- [#886](https://github.com/Lalabot77/LalaRaceAssist/issues/886) Preserve the first driver finish through cooldown and distinguish provisional diagnostics
- [#919](https://github.com/Lalabot77/LalaRaceAssist/issues/919) Review Session Summary capture, race identity and CSV accuracy
- [#911](https://github.com/Lalabot77/LalaRaceAssist/issues/911) Refine live timed-race finish projections using overall leader progress
- [#979](https://github.com/Lalabot77/LalaRaceAssist/issues/979) Investigate timed tie coverage when the strict visit lands on the nominal finish
- [#912](https://github.com/Lalabot77/LalaRaceAssist/issues/912) Release late-race contingency for achievable fuel saving before adding a stop
- [#921](https://github.com/Lalabot77/LalaRaceAssist/issues/921) Show feasible planner pit windows alongside sustained lap-loss estimates
- [#907](https://github.com/Lalabot77/LalaRaceAssist/issues/907) Advanced Race Strategy Planner
- [#914](https://github.com/Lalabot77/LalaRaceAssist/issues/914) Keep the Strategy stint summary visible after plan changes and use singular stop labels
- [#897](https://github.com/Lalabot77/LalaRaceAssist/issues/897) Distinguish waiting for LIVE telemetry from an invalid manual lap time

## Message authority and warnings

Messaging and cue owners

- [#973](https://github.com/Lalabot77/LalaRaceAssist/issues/973) TASK 011 — MSG V2 Development Recovery and messaging completion
- [#975](https://github.com/Lalabot77/LalaRaceAssist/issues/975) TASK 011 — Verify pit and fuel cue authority before dashboard use
- [#976](https://github.com/Lalabot77/LalaRaceAssist/issues/976) TASK 011 — Isolate cancellation, rank and diagnostics across MSGV1 resets
- [#977](https://github.com/Lalabot77/LalaRaceAssist/issues/977) TASK 011 — Resolve literal distance placeholder in local yellow warning

## Measure before changing runtime

Performance, Opponents, Rejoin and messaging

- [#891](https://github.com/Lalabot77/LalaRaceAssist/issues/891) Measure repeated resets, validation and profile writes before reducing diagnostics
- [#948](https://github.com/Lalabot77/LalaRaceAssist/issues/948) TH09 · Measure repeated Opponents model builds and reuse same-row reads
- [#949](https://github.com/Lalabot77/LalaRaceAssist/issues/949) TH10 · Check Rejoin threat time against iRacing semantics and remove repeat slot lookups
- [#962](https://github.com/Lalabot77/LalaRaceAssist/issues/962) TH36 · Reuse stable Message V1 accessors while reading live values
- [#946](https://github.com/Lalabot77/LalaRaceAssist/issues/946) TH07 · Bind Overview refresh lifetime to its WPF view
- [#947](https://github.com/Lalabot77/LalaRaceAssist/issues/947) TH08 · Prevent obsolete auto dash work from consuming a newer page request
- [#959](https://github.com/Lalabot77/LalaRaceAssist/issues/959) TH29 · Test radio cache recovery after incomplete or replaced session data

## UI, learning and other requests

Plugin surfaces and respective feature owners

- [#892](https://github.com/Lalabot77/LalaRaceAssist/issues/892) Prioritise session status and clarify package versions in Overview
- [#893](https://github.com/Lalabot77/LalaRaceAssist/issues/893) Map Profiles navigation, numeric display precision and unsaved edits
- [#894](https://github.com/Lalabot77/LalaRaceAssist/issues/894) Preserve saved-run analysis in the Standing Start Assist redesign
- [#895](https://github.com/Lalabot77/LalaRaceAssist/issues/895) Map Settings dependencies, defaults and advanced controls
- [#896](https://github.com/Lalabot77/LalaRaceAssist/issues/896) Review Bindings press-type clipping, keyboard conflicts and editor parity
- [#960](https://github.com/Lalabot77/LalaRaceAssist/issues/960) TH34 · Restore two-way G7 lock control in Strategy ShiftLearning
- [#870](https://github.com/Lalabot77/LalaRaceAssist/issues/870) [Feature]: Auto load Track Driver screen in practice sessions with other cars
- [#847](https://github.com/Lalabot77/LalaRaceAssist/issues/847) [Feature]: League Class v1.2 Future Development Backlog
- [#712](https://github.com/Lalabot77/LalaRaceAssist/issues/712) [Feature]: Fuel / Laps Option
