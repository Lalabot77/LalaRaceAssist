# WORKFLOW 004B — Standalone Test Cards and Session Report

**Owner evaluation · 30 December 2026 · independent offline tool · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)**

Download [Test-Director.html](Test-Director.html) and double-click the saved file. From GitHub use **Download raw file**, not Save page on the source viewer. If prompted, open the file with a current desktop Chromium browser that permits local HTML and downloads. Everything needed is inside the file. No installation, build, server, sign-in or SimHub component is required.

Use this version away from live driving. It supports synthetic exercises and local review only. No plugin, dashboard, simulator, speech, wheel or network connection exists. The PC and any tablet have independent files.

## First five minutes

1. Select **Strategy**, optionally edit **Session details**, then **Start test**. A point tab previews its definition without changing the sequence. The active tab identifies the current point.
2. **Acknowledge & begin**. Leave 2.62 L/lap and age 0, then **Submit sample**. Expect an automatic synthetic PASS and the next point. For a negative test try age 6 or check Invalid sample first. Neither should score. Enter a fresh value with age 0 to continue.
3. Acknowledge the stint check. Select **MARK** once. Enter an actual observation, for example “Two future stints shown separately”. Select **PASS**, then **NEXT**. A manual PASS or FAIL needs a written observation. Choose **INCONCLUSIVE** for insufficient evidence.
4. Submit the deliberately high 21.4 s service sample. Expect FAIL. Add a discrepancy and evidence reference. Choose **REPEAT** to retain the failed attempt and begin a new one. Try **HOLD** and **RESUME**. The clock stops on hold and the synthetic input clears on resume.
5. Choose **Save session**. Verify the JSON download before closing. Open the HTML again, choose **Open JSON**, select the saved file, then **RESUME**. Expect two completed points and the open retry. Enter 20 s and age 0 to pass the retry or 21.4 s to fail again and select NEXT.
6. Submit the empty race-distance field. Expect MISSING without progression. Choose INCONCLUSIVE, then **FINISH**. In **REVIEW** inspect each attempt, add any further notes, download **Text report** and **JSON results**, then reopen the results in a fresh tab.

**Ready-made files.** [Example library](examples/library.json) · [Interrupted Strategy run](examples/interrupted.json) · [Completed report](examples/report.txt) · [Reopenable results](examples/results.json). The interrupted run begins its second pit-service attempt with 3.3 s of its 60 s allowance used. The completed example intentionally retains two failed service attempts for one failed point. The clock and evidence in these examples are synthetic.

## Owner evaluation checklist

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
- No autosave, browser storage or remote copy. Keep files private. Browser download settings determine destination. Save creates a new snapshot of the run, never updates the original file. A cancelled or blocked download is not a backup. An older file opens at its own checkpoint. There is no branch merge or tamper-proof audit guarantee.
- MARK records a local annotation only. Future touchscreen MARK must reuse the existing SimHub Snapshot action and preserve the physical binding and PER LAP ownership. [#954](https://github.com/Lalabot77/LalaRaceAssist/issues/954) is independent. CORE owns operational decisions, calculations and telemetry interpretation.

## Review and continuation

[File formats](Formats.md) · [Illustrated review](../../Docs/Reviews/2026-12-30_Test_Director_004B/README.md) · [Accepted 004A design](https://github.com/Lalabot77/LalaRaceAssist/blob/cbfc2d4c2e5790e0d0c59e8a7e3c3e7df8850fa3/Docs/Internal/Test_Director_004A.md).

WORKFLOW owns this separate tool. Keep it out of LaunchPlugin, development plugin loading, dashboards and release assets. There is no dependency on the replay campaign. After owner review, propose **004C** for read-only local evidence collection and deeper REVIEW. Preserve raw timestamps, distinguish plugin receipt from a local mark and fail closed on lost evidence. **004D** covers Windows controls, optional speech and display. **004E** covers SimHub integration qualification. **004F** covers connected owner acceptance. Each needs separate authority.
