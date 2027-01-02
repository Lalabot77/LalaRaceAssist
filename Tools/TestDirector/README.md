# WORKFLOW 004EE — Supported Result Integrity and Live Status Correction

**Owner evaluation · 2 January 2027 · independent offline tool · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)**

Download [Test-Director.html](Test-Director.html) and double-click the saved file. From GitHub use **Download raw file**, not Save page on the source viewer. If prompted, open the file with a current desktop Chromium browser that permits local HTML and downloads. Everything needed is inside the file. No installation, build, server, sign-in or SimHub component is required.

Start with the browser demonstration while stationary. It needs no hardware, sound or Windows host. The optional [Windows companion](Windows.md) adds a local wheel, voice and display path for separate qualification. No SimHub, simulator, plugin, network server or remote tablet connection.

## Start here · evidence integrity

[Short owner demonstration and requalification card](Requalification.md) · [Before and after](../../Docs/Reviews/2027-01-02_Test_Director_004EE/README.md) · [Compatibility and migration](Formats.md)

**Operational acceptance is on hold pending Windows requalification.** Open [the historical reviewed result](fixtures/old-reviewed.json) for a quick check. The operator PASS and original INCONCLUSIVE both remain visible. The row falls one tick after close, so the current outcome is INCONCLUSIVE. Compare [text](examples/reviewed-report.txt) and [JSON](examples/reviewed-results.json).

For the live demonstration open [examples/live.json](examples/live.json), use **checks/ordered** and acknowledge twice. Type the driver observation. Select **checks/two-captures** and verify the first tick disappears immediately while the draft stays intact. See [the Windows card](Requalification.md) for the native permission checks and exact sequence.

Run the same ordered records against [a causal question](examples/causal.json) and the timing-only check in the evaluation ZIP. The first is **INCONCLUSIVE**. Only the second can pass. A legacy MARK question needs an explicit contract. Monitor events keep up to seven fractional digits.

Review **Original**, **Reviewed** and **Supported now** separately. A historical or contradicted PASS can remain in the ledger and require investigation. If recovery is incomplete, choose **Save session** and verify the downloaded file before closing. The status shows the last checkpoint and the in-memory count.

## Five recorded checks · 004EE

Use the extracted **004EE** folder for this stationary synthetic exercise. Keep all earlier candidates separate. The example needs the [editable campaign](examples/replay.json) and all seven files in [replay](replay/). The older exercises below still work with the HTML alone.

1. Choose **Open JSON → examples/replay.json**. Inspect **Replay checks**. To experiment, use **Library & editor → Recorded evidence**, change the fuel tolerance and expected text, then **Apply library**. For the reference results keep the original revision.
2. Choose **Start test** and accept local recovery for this exercise. Use **Select files** to select all seven files together, including feed.json. Expect **Sealed fixture** and 17 records. Alternatively choose **Watch folder** where offered and select only the replay folder.
3. **Acknowledge & begin** twice. Fuel passes at 2.62 L/lap. The box timer fails at 21.4 s. Reselect the same files and check that the record count and two decisions stay unchanged.
4. Check that local recovery is current near the top of the page. Close the tab without saving this disposable exercise. Reopen the same HTML in the same profile and choose **Recover checkpoint**. Check HOLD, both results and disabled controls. Reselect the files, **Resume** and choose **Next**.
5. Acknowledge stale fuel. Expect INCONCLUSIVE. Choose **Next** and acknowledge the MARK check. One counted receipt, a separate latch echo and a one-shot support an inferred timing link. No action is sent. Acknowledge the Monitor event to finish.
6. In REVIEW choose **Revise assessment · A2**, set INCONCLUSIVE and enter a reason. Export **Text report** and **JSON results**. Reopen the JSON with **Open JSON**. Verify the original FAIL and the revision. Keep your exports and **Clear local recovery** when finished.

For delayed arrival, copy the fixture directory, move the Monitor CSV outside the copy and watch that copy. Acknowledge fuel. It waits for the complete set. Restore the unchanged CSV and check that fuel passes on the next successful read. With file selection, select all files again after restoring the CSV.

[Illustrated demonstration](../../Docs/Reviews/2027-01-02_Test_Director_004EE/README.md) · [Text report](examples/replay-report.txt) · [Reopenable results](examples/replay-results.json) · [Rules, limits and recovery](Automatic.md)

## First assisted card · disconnected

1. Open **Test-Director.html**. Choose **Controls & speech → Use demo settings → Apply controls**. Select **Strategy** and **Start test**. The simulated voice is text only. Each short or long action has its own button.
2. Tap **1** to acknowledge fuel burn. Try **Long 1** to repeat the current cue. Tap **1** again to submit the synthetic 2.62 L/lap example. A PASS advances automatically.
3. Tap **1** to acknowledge the stint check. Tap **4** to HOLD, then **4** again to RESUME. Tap **3** for a deliberate manual FAIL. Select **Long 3** for a new attempt. Tap **1** to acknowledge, **2** to PASS and **1** to advance. Both attempts remain.
4. Tap **1** for the 21.4 s pit example. Expect FAIL. Choose **Save session** and check the JSON download. Open the HTML in a fresh tab and use **Open JSON** to restore that file or [the saved example](examples/assisted-session.json). Reapply the demo settings. Tap **4** to resume.
5. Tap **1** to advance and **1** again to try the missing final sample. Choose **Long 2** for INCONCLUSIVE, then **1** to finish.
6. In REVIEW check two passed points, one failure and one inconclusive. Import [the synthetic Monitor CSV](fixtures/SYNTHETIC_MonitorSystem_Events.csv) with default options. Its three records stay unlinked. Export both reports and reopen the JSON. Compare [text](examples/assisted-report.txt) and [JSON](examples/assisted-results.json). Speech simulations and input appear separately in the timeline.

## Try END TEST on a separate run

Start another Strategy exercise with demo settings. Choose **Long 4 · Request END** while running. The amber prompt pauses the clock and scoring. Press **4 · Cancel**. Verify that you can still acknowledge the same point. Repeat from HOLD and check that cancellation leaves the test held.

Request again, then tap **1 · Confirm END TEST**. Look for a single END and outstanding unfinished points in REVIEW. In the timeline compare END REQUEST, END CANCELLED and END CONFIRMED. Save while the question is open on another run. Reopen the saved file and verify that RESUME returns to the card without an END prompt.

The wheel equivalent is a long press of the fourth assignment for at least 1.6 seconds, release, then a separate short press of the first assignment to confirm or the fourth to cancel. The displayed numbers follow your assignments. Repeating a long press cannot confirm. The existing touchscreen END TEST keeps its own confirmation dialog.

[Confirmation screenshot](../../Docs/Reviews/2027-01-01_Test_Director_004DA/README.md) · [Original 004D illustrated workflow](../../Docs/Reviews/2026-12-30_Test_Director_004D/README.md) · [Control mapping and native launch](Windows.md) · [Proposed qualification and tutorial backlog](Qualification.md)

## Review an example in five minutes

1. Choose **Open JSON** and select [evidence-results.json](examples/evidence-results.json). In REVIEW expect 43 synthetic records from six files, 11 linked and two conflicting. Read the original point totals and the separate judgement for each attempt.
2. Choose **Browse records** and filter **Contradictory**. Compare the two pit-service accounts for A3. Its original FAIL remains visible alongside the revised INCONCLUSIVE. A4 remains FAIL. A5 has no final crossing support.
3. For a fresh exercise, open [results.json](examples/results.json). Choose **Import evidence**, select [SYNTHETIC_references.json](fixtures/SYNTHETIC_references.json) and **Read files**. Import the four CSV files and log from [fixtures](fixtures/) next. Leave Synthetic checked and the UTC confirmation clear. Expect nine initial links. The CSV and local log records stay unassigned.
4. Search for `count=7`. Assign the plugin receipt to A2 with a reason, correct it or remove it, then link it again. Separately link the one-shot `RE.Ahead.PaceDeltaSec` value to A2. Compare the receipt, Dash echo, captured property and local MARK.
5. Choose **Revise assessment · A3**. Confirm a PASS is blocked by the conflict. Record INCONCLUSIVE with a reason. Add a discrepancy note and export **Text report** and **JSON results**. Reopen the JSON and check both attempts and their history against the [sample report](examples/evidence-report.txt).

For actual files, save a checkpoint first. Import only closed sources you can identify. The exports include selected data and filenames. Keep them private. See [formats, clocks and evidence limits](Evidence.md) and the [illustrated review](https://github.com/Lalabot77/LalaRaceAssist/blob/9d7c988bbc1e0b841b4cbe4bfca9e834ad69b68a/Docs/Reviews/2026-12-30_Test_Director_004C/README.md).

## Run the original campaigns

1. Select **Strategy**, optionally edit **Session details**, then **Start test**. A point tab previews its definition without changing the sequence. The active tab identifies the current point.
2. **Acknowledge & begin**. Leave 2.62 L/lap and age 0, then **Submit sample**. Expect an automatic synthetic PASS and the next point. For a negative test try age 6 or check Invalid sample first. Neither should score. Enter a fresh value with age 0 to continue.
3. Acknowledge the stint check. Select **MARK** once. Enter an actual observation, for example “Two future stints shown separately”. Select **PASS**, then **NEXT**. A manual PASS or FAIL needs a written observation. Choose **INCONCLUSIVE** for insufficient evidence.
4. Submit the deliberately high 21.4 s service sample. Expect FAIL. Add a discrepancy and evidence reference. Choose **REPEAT** to retain the failed attempt and begin a new one. Try **HOLD** and **RESUME**. The clock stops on hold and the synthetic input clears on resume.
5. Choose **Save session**. Verify the JSON download before closing. Open the HTML again, choose **Open JSON**, select the saved file, then **RESUME**. Expect two completed points and the open retry. Enter 20 s and age 0 to pass the retry or 21.4 s to fail again and select NEXT.
6. Submit the empty race-distance field. Expect MISSING without progression. Choose INCONCLUSIVE, then **FINISH**. In **REVIEW** inspect each attempt, add any further notes, download **Text report** and **JSON results**, then reopen the results in a fresh tab.

**Ready-made files.** [Example library](examples/library.json) · [Interrupted Strategy run](examples/interrupted.json) · [Completed report](examples/report.txt) · [Reopenable results](examples/results.json). The interrupted run begins its second pit-service attempt with 3.3 s of its 60 s allowance used. The completed example intentionally retains two failed service attempts for one failed point. The clock and evidence in these examples are synthetic.

## Owner evaluation checklist

- [ ] Follow the evidence exercise above. Confirm the expected value, observed record, link method, source row and owner judgement are distinguishable on the intended display.
- [ ] Reimport the same file. Check the rejection and unchanged record count. Find the stale and missing rows. Confirm no imported record awarded a PASS.
- [ ] Open the interrupted example. Enter REVIEW, import the Monitor CSV with verified UTC for this synthetic exercise, then save, reopen and resume. Check that an ambiguous match stays unassigned and closed time did not count.

- [ ] Read the current instruction, point, attempt, acceptance check and timer from the intended side-monitor position. Resize the window and check large touch targets. Scroll for notes or longer text.
- [ ] Try all three built-in campaigns. **Race Engineer** covers traffic, competitor pace, stint laps and a pit event. **Dashboard** uses this local display for visual, hold, navigation and touch judgements.
- [ ] Before a run, open **Library & editor**. Create a campaign or edit an existing card. Add, remove, move, duplicate and disable points. Configure a numeric check with Synthetic auto. Scroll to **Save library JSON**, then open it again. Check the order and IDs. **Apply library** only changes this tab.
- [ ] Verify the Strategy procedure above, including a held interruption, original result, second attempt and missing sample. End another run early and confirm the unfinished points remain outstanding.
- [ ] Try **New session → OBSERVE → Start observation**. Record metadata beforehand, then a synthetic reading, MARK, note and evidence reference. No test prompts, live monitoring or scoring. END TEST only ends this local run.
- [ ] Verify that the text report is readable and the reopened results preserve the timeline. Report any ambiguity or ergonomic problem with the card revision and attempt number.

## Operating limits

- A session freezes one card. Start another with **New session**. Opening a library replaces the library in memory. Keep exported originals. The **Examples** button restores the bundled cards to the editor draft. Editing a library never changes an existing session.
- REVIEW pauses an active session. Use **Return to session**, then RESUME. Hiding the page also requests a hold. Save explicitly before suspension. Only submitted observations and recorded decisions count. Finish typing and submit before switching views. A note or reference is local text, never an uploaded attachment.
- **REPEAT** opens a new attempt on the current point. An unfinished superseded attempt becomes inconclusive. Prior results stay visible. A successful automatic condition advances immediately. NEXT follows a manual decision, timeout or automatic failure. END TEST leaves unfinished work outstanding. An ended session can receive review notes but cannot be restarted in place.
- Local recovery is opt-in and limited to this browser. Export portable files even when it is enabled. There is no remote copy. Keep files private. Browser download settings determine destination. Save creates a new snapshot of the run, never updates the original file. A cancelled or blocked download is not a backup. An older file opens at its own checkpoint. There is no branch merge or tamper-proof audit guarantee.
- MARK records a local annotation only. Future touchscreen MARK must reuse the existing SimHub Snapshot action and preserve the physical binding and PER LAP ownership. [#954](https://github.com/Lalabot77/LalaRaceAssist/issues/954) is independent. CORE owns operational decisions, calculations and telemetry interpretation.

## Review and continuation

[File formats](Formats.md) · [004B campaign review](https://github.com/Lalabot77/LalaRaceAssist/blob/702b6fc6290d13f10d447b80b57ee6319625335d/Docs/Reviews/2026-12-30_Test_Director_004B/README.md) · [Accepted 004A design](https://github.com/Lalabot77/LalaRaceAssist/blob/cbfc2d4c2e5790e0d0c59e8a7e3c3e7df8850fa3/Docs/Internal/Test_Director_004A.md).

WORKFLOW owns this separate tool. Keep it out of LaunchPlugin, development plugin loading, dashboards and release assets. There is no dependency on the replay campaign. Retain [004D](https://github.com/Lalabot77/LalaRaceAssist/commit/e8fa5b8c6caea4fdc051d732990266f3d3bdcf94) and [004C](https://github.com/Lalabot77/LalaRaceAssist/pull/1064) for rollback. Native Windows qualification, SimHub integration and connected acceptance each require separate authority.
