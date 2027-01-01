# WORKFLOW 004EA · Early offline demonstration

[Editable card](../../../Tools/TestDirector/examples/replay.json) · [Fixture set](../../../Tools/TestDirector/replay/) · [Text report](../../../Tools/TestDirector/examples/replay-report.txt) · [JSON results](../../../Tools/TestDirector/examples/replay-results.json) · [Design](../../../Tools/TestDirector/Automatic.md)

Actual offline Chromium 151.0.7922.34 captures from the first end-to-end demonstration. All data is synthetic. HTML SHA-256 at this checkpoint was `64d82ad00373b897b2b9a10f4c9e33078d203349f18ba12eb419929cdfa4819d`. No hardware, installed evidence or production qualification.

1. Open the card with Open JSON. Start and opt into local recovery. Select all seven files in replay together. Acknowledge twice. Fuel 2.62 passes. A 21.4 s box timer fails the 20 ± 0.5 s rule.

![Measured box timer outside tolerance](assessment.png)

2. Reselecting the same files added no events. The browser tab closed without a portable save. Recover checkpoint in a fresh tab restored both decisions on hold. This case includes a visibility HOLD before closure.

![Interrupted session recovered on hold](recovered.png)

3. Resume and advance. Stale fuel is inconclusive. The synthetic MARK window contains one Debug receipt, a separate echo, a one-shot and a coincident rolling column. Their timing link is inferred. The monitor message is present. A manual review revises the original timer FAIL to INCONCLUSIVE with a reason. Both histories survive export and reopening.

![Original results and evidence review](discrepancy.png)
