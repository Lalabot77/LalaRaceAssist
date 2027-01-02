# WORKFLOW 004EE · Owner demonstration and disconnected requalification

Extract **Test-Director-004EE.zip** into its own directory. Open **Test-Director.html** in one browser tab. Keep existing packages and exports separate. All files in this exercise are synthetic. The ZIP includes **checks**. For a source checkout only, run `python make_cases.py` once in Tools/TestDirector to create that directory. The generator refuses to replace an existing folder.

## 004EE · Windows requalification required

Operational acceptance remains **HOLD**. Use separate, disposable copies in the target Chrome and Edge profiles. Keep all Windows captures, environment details, permissions and exported runs private. Do not use installed evidence. The checks below require only the extracted HTML and synthetic files.

### A. Operator decision and current support

1. **Open JSON → checks/monitor.json**. Start, opt into local recovery, acknowledge, select **INCONCLUSIVE** before choosing any evidence, then **Finish**.
2. In REVIEW use **Select files** to select both files from **checks/one-tick-late**. Choose **Browse records**, associate the Monitor row with **A1**, give a reason and confirm the link.
3. **Revise assessment · A1 → PASS**. Record the operator reason. Expect original INCONCLUSIVE, reviewed PASS, **Supported now · PASS 0** and an outstanding Monitor discrepancy. The supporting row is 100 ns outside the window.
4. Export **Text report** and **JSON results**. Reopen the JSON. Repeat via **Recover checkpoint** after closing the original tab. Verify all three outcomes, the reason and record timestamp. Open [the old example](fixtures/old-reviewed.json) to verify migration.
5. Repeat from a new session with **checks/on-close**. Acknowledgement and the properly linked eligible row support PASS. Remove the link or reassign it to the point alone. Expect support to drop. Restore A1 and verify it returns. Repeat revisions with different reasons and check the history.

### B. Live change while typing

1. Open [examples/live.json](examples/live.json). Start, select all of **checks/ordered**, acknowledge the timing point, then acknowledge the driver check. Confirm the first tab has a tick and the progress line shows one supported pass.
2. Type an observation, a note and a reference without submitting. Select all files in **checks/two-captures**. Do not reload. The first tab must change to a question mark and the supported count to zero. The warning must identify A1. Check all three drafts.
3. Submit a PASS for the genuine driver observation and finish. Expect two original passes, one supported pass and one outstanding MARK discrepancy. Confirm the text report, JSON and recovered session agree.

### C. Manual confirmation, mixed campaigns and ACK

1. Open [examples/mixed.json](examples/mixed.json). Acknowledge the driver check, enter an observation, select PASS and Next without choosing files. Expect one supported pass.
2. Enter REVIEW. Select **checks/on-close**. An unrelated optional record must leave the manual PASS intact. In **Browse records**, associate it with the driver check A1 and tick **Contradicts other evidence**. Enter a reason. Expect original and reviewed PASS but zero supported passes. Repeat using the point-only association. Remove the contradiction and verify support returns.
3. Start fresh and choose INCONCLUSIVE before acknowledging the driver check. Choose Next, REVIEW, select **checks/on-close**, link to A1 without a conflict and revise to PASS. The missing required ACK must prevent supported PASS. Repeat with ACK optional in the editor. The optional setting must allow the operator’s judgement.
4. Reopen [the mixed first-draft result](fixtures/old-mixed.json) and verify the old decision and contradiction remain visible with zero supported passes. Save, reopen and check again.

### D. Native folder permissions still open

- In both Windows browsers check a real **Watch folder** grant on a disposable copy of **ordered**. Cancel the native picker first. Verify that cancellation grants no new access. Check denial or a blocked permission, the fallback **Select files** path and re-grant in the same profile.
- Repeat B with the watched copy. While typing, copy the second Snapshot from **two-captures** into it, then replace feed.json last. Wait for the next completed poll. Verify the tab, counts, caret and text without switching views. Confirm repeated discovery adds no decision.
- Revoke read permission while watching, or make the directory unavailable. Confirm no stale supported PASS survives a failed scan. Test reopening the folder after permission is restored. Stop watching and verify changes are no longer consumed.
- Close and recover without a folder grant. Confirm no automatic reading, pending END, input arming or speech. Explicitly reselect and verify the source. Record each unavailable permission path as unverified. Keep the acceptance hold until reviewed.
- Repeat the boundary, causal, storage and interruption checks below. End the exercise if any unsupported PASS, changed history, stale indicator or lost draft appears.

[Illustrated comparison](../../Docs/Reviews/2027-01-02_Test_Director_004EE/README.md) · [Reviewed example](examples/reviewed-results.json) · [Text](examples/reviewed-report.txt)


## Timing and causation regression

1. **Open JSON → examples/causal.json**. Choose **Start test**, allow local recovery in a trusted profile, then **Acknowledge & begin**.
2. **Select files** and select everything in **checks/ordered**, including feed.json. One counted receipt precedes one capture. Expect **INCONCLUSIVE** because the source cannot prove cause. Choose **Finish**.
3. Check zero supported passes. Export **Text report** and **JSON results**. Reopen the JSON and check the same outcome.
4. **Open JSON → checks/timing.json**. Repeat with **checks/ordered**. The narrower timing criterion passes. Try **checks/equal** with a fresh timing test. Expect **INCONCLUSIVE**.

[Example causal report](examples/causal-report.txt) · [Causal results](examples/causal-results.json) · [Five-point exercise](README.md) · [Timing screenshots](../../Docs/Reviews/2027-01-02_Test_Director_004EC/README.md)

## Previous gate checks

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
