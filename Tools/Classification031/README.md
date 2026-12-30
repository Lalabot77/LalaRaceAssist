# CORE 031 — Offline qualification

[Investigation and decision](../../Docs/Internal/Audits/Competition_031/README.md) · [Native evidence request](../../Docs/Internal/Audits/Competition_031/Qualification.md)

Run `python3 -B Tools/Classification031/run.py` from the repository root with a .NET 8 SDK on PATH. The runner uses the existing catalogue, copies full Opponents.cs and H2HEngine.cs and extracts 18 unique LalaLaunch.cs methods verbatim into a temporary C# 7.3 console project. [Fixture.cs](Fixture.cs) supplies host properties, League decisions, physical slots and inert catalogue/logging seams. No simulator, plugin assembly, dashboard package, production project reference or external package is needed.

**51/51 characterization checks passed** on Linux, Python 3.12 and SDK 8.0.419. The fixture build had zero warnings and errors. A pass means the named behaviour was reproduced, including defects. No classification alternative was implemented. Explicit AI configuration is an external scenario fact, not a fabricated SDK property. The secondary catalogue check normalizes mixed numeric strings and integers and reports aggregate counts only.

| Cases | Observed result |
|---|---|
| 01–04 | Positive single selects both sides and P1. Multi excludes a differently classified car sharing colour. All zero leaves no class. A positive pace car changes nothing. The matching 11-competitor positive control selects P7 and P9 around P8. |
| 05–07 | Null, omitted, invalid and overflow map to the fallback. Negative and numeric/text zero remain nonpositive. A missing third ID suppresses a known pair. Conflicting counts fail. Conflicting player scalar and row sources can split denominator from race selection. |
| 08–11 | Incomplete identity fails. Removing that row's index lets an underreported count pass until contradiction arrives. An externally single AI grid with equal ranks still fails without positive IDs. Different models sharing a positive ID qualify. |
| 12–13 | Resolved injected League assignments supersede zeros. Removing the sole mapped peer leaves a computed P1. An unresolved player reverts to native suppression. This tests the real matcher with controlled resolutions, not the CSV parser. |
| 14–16 | A spectator flag alone does not exclude a live-looking Opponents row. Camera switch does not move the player. User change updates the same team entry. Separate Engineer checks below test role and authority. |
| 17–20 | A late zero-ID entrant withdraws Opp before PitExit refreshes at one second. A disconnected target loses validity and gap. Session Reset and reconnect rebuild. Future and older-than-one-second class reads fail. Reverse time clears the prior hold. |
| 21–24 | Overall P8 remains separate from progress P7. Indexed class P8 survives independently without computed membership. Positive native finish scalar wins a conflict. Invalid player or missing DriverInfo clears the snapshot. Final-window suppression can leave PitExit.Valid true until the caller exits race. This simulates caller inputs and the live finish getters, not the entire callback. |
| 25–27 | A numeric PlayerCarClass cannot match a readable name. A label count can survive lost membership. Short arrays or zero expected count fail. Duplicate index can hide conflicting class. Progress rank can remain when indexed rank drops. |
| 28 | Empty Race and Track selectors default to index 0. Player 1 and valid progress at 0 yield false targets, including both race sides. Player 0 or invalid progress at 0 masks validity. A colour-only physical selection with NaN gap produces a valid participant and zero seconds. See [#1050](https://github.com/Lalabot77/LalaRaceAssist/issues/1050). |

## Separate checks on Racing DEV

Used an isolated export of [33c99a8b](https://github.com/Lalabot77/LalaRaceAssist/tree/33c99a8b333f0ee0675992e7e2e2e3b6263d436c). Its Tools/CloudFinish/run.py default and --integrity modes passed 39,905 and 121 assertions respectively, each with 12 CS0649 warnings and no errors. They exercise timing and retirement, not complete RaceFinish rendering.

The stock --engineer mode failed compilation with three CS0103 errors. Its extracted Run calls Examples, Operational and ObservedRace without their definitions. **No full Engineer pass.** A separate disposable C# 7.3 project compiled the unchanged EngineerContext, DriverAuthority and PitObservation with [EngineerRegression.cs](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/Tools/EngineerRegression.cs#L1501-L1658) lines 1–14, a Main calling Run, then lines 1501–1502, 1506–1613, 1616–1658 and 2124–end. All 51 selected checks passed, four CS0649 warnings and no errors. These include current → held → recovery, camera, substitution, spectator, duplicate/lost roster, session, seek and freshness. Excluded display and service suites remain unverified here.

Static review compared production methods across the reviewed revisions, traced data ownership and read Driver and Strategy ZIP bindings without modification. No Visual Studio WPF build, installed DLL, private recording, connected test, licensed SimHub runtime or visual acceptance.
