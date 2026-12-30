# WORKFLOW 004C — Local Evidence Collection and REVIEW

**OWNER REVIEW · offline · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)**

[Application](../../../Tools/TestDirector/Test-Director.html) · [Owner checklist](../../../Tools/TestDirector/README.md) · [Evidence rules](../../../Tools/TestDirector/Evidence.md) · [Text](../../../Tools/TestDirector/examples/evidence-report.txt) · [JSON](../../../Tools/TestDirector/examples/evidence-results.json)

These are browser captures from the standalone HTML, SHA-256 `dbc209f4a243e386e6f6e46a1cbfc92d56c555f9bb70198d81be04166583505b`. The fixture run uses a controlled clock, the accepted Strategy results and six synthetic sources. It qualifies no real vehicle, dashboard, host or live behaviour.

## Trace a MARK

Search for count=7. The source is a counted Debug receipt on local log time. The program leaves it unassigned. Inspect the line and enter a reason before linking it to A2. The Dash echo and a second press remain separate. The Snapshot requires its own file and association.

![Unassigned plugin receipt and source line in REVIEW](records.png)

## Inspect competing accounts

At 1024 × 768, the contradictory filter isolates two observations for A3. Both cite the same sample on lap 28. The same test point's retry has its own evidence. Neither receipt count nor pit phase resolves this conflict.

![Serviced and unserviced reports for the same attempt](landscape.png)

## Revise a judgement

A conflicting manual PASS is blocked. The engineer selects INCONCLUSIVE and explains why the original frames are needed. The revision records both supporting IDs.

![Engineer revising attempt three with a reason](revision.png)

## Read the whole session

The [full desktop capture](review.png) shows 43 records, 11 links, two contradictory rows and the event timeline. A3 keeps its original FAIL. A4 separately failed. The trace stops at lap 29, leaving the final crossing unavailable. Open the JSON above to inspect the individual records.

![Review from point totals through history and notes](review.png)

## Verification and decision

1. **Compilation** — No compiled component changed. No MSBuild or installed DLL operation. Chromium parsed and executed the embedded script.
2. **Automated logic** — [004B regression](../../../Tools/TestDirector/test_offline.py) and [004C regression](../../../Tools/TestDirector/test_evidence.py) passed in offline Playwright Chromium 151.0.7922.34. Covered all campaigns, OBSERVE, v1 resume, six inputs, filtered properties, duplicate and successive identical captures, malformed and cross-session rejection, exact and ambiguous clocks, mismatch, missing, stale and conflicting records, owner edits, revised verdict, history checks and v2 resume.
3. **Static and integration** — Direct file navigation with networking disabled. No page errors or external requests in either suite. Verified browser downloads, re-import and source hashes. Production project, assets, release paths, plugin and replay files unchanged. Property Snapshot list reviewed: yes, including RawDebug, FuelStrategy, CarOppH2H and PitPitExit. No export or registration changes.
4. **Manual SimHub runtime** — Not exercised. No access to installed host, recorded private evidence or physical controls required. Screenshot inspection covers the local interface only. A managed browser may block local HTML.

To reproduce from the source checkout with Python Playwright and Chromium already available, run `python3 test_offline.py` then `python3 test_evidence.py --artifacts <private-temporary-directory>` in Tools/TestDirector. The latter also generates negative test files. Keep them outside publication. Running the HTML itself needs no test dependencies.

Evaluate the readability of evidence labels, manual linking effort and review history before allocating 004D. Preserve [004A](https://github.com/Lalabot77/LalaRaceAssist/pull/1061) and [004B](https://github.com/Lalabot77/LalaRaceAssist/pull/1063). CORE retains authority over [#954](https://github.com/Lalabot77/LalaRaceAssist/issues/954), event semantics and production calculations. 002IB6B stays independent.
