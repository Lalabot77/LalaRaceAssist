# WORKFLOW 004B — Standalone Test Cards and Session Report

**OWNER REVIEW · Cloud · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)**

[Launch and evaluation checklist](../../../Tools/TestDirector/README.md) · [Application](../../../Tools/TestDirector/Test-Director.html) · [Formats](../../../Tools/TestDirector/Formats.md) · [Example report](../../../Tools/TestDirector/examples/report.txt)

These are actual offline browser captures of the 004B HTML, SHA-256 `47bdb680deba611b1161e9b60c3ac59de48df7c6f1159e08a4656c3641123ba5`. The supplied owner-reviewed HTML guided the landscape composition, typography, colours, tabs, two panels, control row and event log. Its demonstration evidence was not imported. No owner telemetry, personal paths, original mock-up, real dashboards or installed applications appear in the captures.

## 1 · DIRECT

[Desktop at 1366 × 850](direct.png). The first fuel point has been acknowledged. Target, tolerance and synthetic source are visible. The runner awaits explicit sample submission. The driver controls and local log remain separate from the assessment.

![Direct mode with the synthetic fuel check](direct.png)

## 2 · Interrupted attempt

[Landscape at 1024 × 768](tablet.png). Two earlier results are retained. The second service attempt is held with 58 seconds left. The event log shows the prior failure and repeat. Resume clears the simulated input and keeps elapsed time.

![Held pit-service retry in a landscape viewport](tablet.png)

## 3 · Library editor

[Editor at 1366 × 1040](editor.png). A numeric condition, stable point identity and library save controls are visible together. The dialog scrolls on shorter screens. The regression also creates a card, duplicates and reorders points, disables one and reloads the saved library.

![Card and point editing with numeric comparison](editor.png)

## 4 · OBSERVE

[Desktop, full page](observe.png). A synthetic temperature, local marker and annotation were recorded. The screen offers no assessment or live data. No sound is produced.

![Passive observation with only local entries](observe.png)

## 5 · REVIEW

[Desktop, full page](review.png). The same Strategy run resumes from a saved retry. Two attempts fail the service check but only one point is counted as failed. The discrepancy remains with the original attempt. An absent final classification is inconclusive. The scrolled event pane shows the newest entries. The exported reports retain all events.

![Review with point status totals and individual attempts](review.png)

## Verification and limits

1. **Compilation** — no build is required for this standalone HTML. No solution or plugin input changed. Browser loading and script parsing were exercised. No Windows MSBuild result.
2. **Automated logic** — [Playwright regression](../../../Tools/TestDirector/test_offline.py) passed in isolated headless Chromium 151.0.7922.34 on Linux using the local file URL with networking disabled, a controlled clock and synthetic data. Checked the library and editor, literal text rendering, invalid structures and duplicate keys, age and attempt boundaries, missing/invalid inputs, inclusive tolerance, timeout, manual feedback, all three campaigns, early end, hold, repeat, local MARK, restore with a new page and a long time gap, prior results, outstanding points, annotations, JSON round trip, inconsistent history rejection and text export. No page errors or network requests observed.
3. **Static and browser integration** — verified file-only loading, downloads, no horizontal overflow in the sampled runner at 1280 × 720, 1024 × 768, 960 × 600, 820 × 640 and 390 × 800, plus desktop evidence above. Inspected all five PNGs and metadata, text output and paths. Verified unchanged production project, solution, asset manifest and dashboard paths and no references to the companion from production packaging. No release built. Property Snapshot list reviewed: yes. No change to registrations, Debug / Raw Debug, Fuel / Strategy, Pit / PitExit, RE / CarOppH2H or MARK behaviour.
4. **Manual SimHub runtime** — not performed or authorised. Manual review was visual inspection of implemented screens and exported artifacts. Browser actions and simulated touches were automated. Owner operation, physical touch, actual side-monitor legibility and Windows browser policy remain unverified.

The Cloud desktop's managed Chromium 156 blocked local file navigation. No policy changes were made. An optional Firefox launch did not complete. Only Playwright Chromium is credited for the full file-based test. Browser downloads and local scripts must be enabled. The controlled clock intentionally gives some events the same UTC timestamp. Use sequence order. These results qualify only the standalone exercise and cannot establish actual dashboard or plugin behaviour.

For developer reproduction with Python Playwright and its Chromium already available, run `python3 Tools/TestDirector/test_offline.py` from the repository root. Supply `--artifacts <empty-private-directory>` to retain generated downloads and screenshots. Session IDs vary per run. Use only synthetic inputs for publishable reviews. Keep these images in development review and reconsider retention before any integration. Exclude everything here from production packages.

No changes to [#1061](https://github.com/Lalabot77/LalaRaceAssist/pull/1061), #1021 or the laptop line. Follow [CORE 034A](https://github.com/Lalabot77/LalaRaceAssist/blob/52b6301f6c0ac26c562e295f73cbe3d794f1b279/Docs/Internal/Programme_Consolidation_012/Integration/Governance.md) for independent packaging. Accept 004B for owner evaluation only. Review control ergonomics, report content and file recovery before a separate 004C allocation. No shared interface authority or runtime reservation.
