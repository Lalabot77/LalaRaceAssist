# WORKFLOW 004EC · Owner demonstration and disconnected requalification

Extract **Test-Director-004EC.zip** into its own directory. Open **Test-Director.html** in one browser tab. Keep existing packages and exports separate. All files in this exercise are synthetic. The ZIP includes **checks**. For a source checkout only, run `python make_cases.py` once in Tools/TestDirector to create that directory. The generator refuses to replace an existing folder.

## Two-minute demonstration

1. **Open JSON → examples/causal.json**. Choose **Start test**, allow local recovery in a trusted profile, then **Acknowledge & begin**.
2. **Select files** and select everything in **checks/ordered**, including feed.json. One counted receipt precedes one capture. Expect **INCONCLUSIVE** because the source cannot prove cause. Choose **Finish**.
3. Check zero supported passes. Export **Text report** and **JSON results**. Reopen the JSON and check the same outcome.
4. **Open JSON → checks/timing.json**. Repeat with **checks/ordered**. The narrower timing criterion passes. Try **checks/equal** with a fresh timing test. Expect **INCONCLUSIVE**.

[Example causal report](examples/causal-report.txt) · [Causal results](examples/causal-results.json) · [Five-point exercise](README.md) · [Screenshots](../../Docs/Reviews/2027-01-02_Test_Director_004EC/README.md)

## Requalification card

Use a fresh run per row. Load the library, start, opt into recovery and acknowledge **before** selecting the indicated source folder with **Watch folder**, or all its files with **Select files**. Check both browser routes on the target Windows browsers. Keep screenshots and machine-specific results private.

| Library | Folder under checks | Required result |
| --- | --- | --- |
| checks/monitor.json | on-close | PASS at the inclusive closing boundary |
| checks/monitor.json | one-tick-late | INCONCLUSIVE, 100 ns outside |
| checks/monitor.json | fraction-late | INCONCLUSIVE, 0.9 ms outside |
| checks/timing.json | ordered | PASS for observed order alone |
| checks/timing.json | equal | INCONCLUSIVE, order unresolved |
| examples/causal.json | ordered | INCONCLUSIVE, causation unproven |
| checks/monitor.json | capacity | Large batch assessed, recovery incomplete, **Save session** recommended |

- With a copy of **ordered**, withhold the TXT file. Expect its name and a waiting state. Restore the file and check discovery. Repeated discovery must add no new assessment.
- For **capacity**, check the earlier checkpoint's count against 1,850 in memory. Choose **Save session**, verify its download and close the tab. **Recover checkpoint** should show the earlier state, potentially zero records. **Open JSON** on the saved download must restore all 1,850. Verify that an unavailable or restricted profile recommends **Save session**.
- Open [the old boundary result](fixtures/old-event.json) and [the old MARK result](fixtures/old-causal.json). Check the preserved original PASS, historical warning and **Supported now** count of zero passes. Export and reopen.
- In a disposable assisted run with demo controls, opt into recovery, request END, then interrupt the browser. Check HOLD, no pending confirmation, silent and disarmed recovery and no closed-time credit. Repeat during an import. Verify the last successful event and reselect the source.
- Verify the exports before **Clear local recovery**. Treat any unsupported PASS, changed history or unreported recovery gap as a blocker. No driving, physical input, installed evidence or production action is part of this card.
