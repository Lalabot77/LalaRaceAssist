# WORKFLOW 004EA · Early offline demonstration

[Editable card](../../../Tools/TestDirector/examples/replay.json) · [Fixture set](../../../Tools/TestDirector/replay/) · [Text report](../../../Tools/TestDirector/examples/replay-report.txt) · [JSON results](../../../Tools/TestDirector/examples/replay-results.json) · [Design](../../../Tools/TestDirector/Automatic.md)

Actual offline Chromium 151.0.7922.34 captures from the first end-to-end demonstration. All data is synthetic. HTML SHA-256 at this checkpoint was `64d82ad00373b897b2b9a10f4c9e33078d203349f18ba12eb419929cdfa4819d`. No hardware, installed evidence or production qualification.

1. Open the card with Open JSON. Start and opt into local recovery. Select all seven files in replay together. Acknowledge twice. Fuel 2.62 passes. A 21.4 s box timer fails the 20 ± 0.5 s rule.

![Measured box timer outside tolerance](assessment.png)

2. Reselecting the same files added no events. The browser tab closed without a portable save. Recover checkpoint in a fresh tab restored both decisions on hold. This case includes a visibility HOLD before closure.

![Interrupted session recovered on hold](recovered.png)

3. Resume and advance. Stale fuel is inconclusive. The synthetic MARK window contains one Debug receipt, a separate echo, a one-shot and a coincident rolling column. Their timing link is inferred. The monitor message is present. A manual review revises the original timer FAIL to INCONCLUSIVE with a reason. Both histories survive export and reopening.

![Original results and evidence review](discrepancy.png)

## Verification after the early checkpoint

[Original checkpoint with its exact outputs](https://github.com/Lalabot77/LalaRaceAssist/tree/480d6ae6e435eb418b1633c85e75a47fc02ff4ce/Tools/TestDirector/examples) · [Early review on #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8291259291) · [Dependent draft #1077](https://github.com/Lalabot77/LalaRaceAssist/pull/1077)

The screenshots above remain the historical checkpoint. The linked examples at the top now include the additional decision index and scan location maps from implementation `2544fae139317a0d0ecb290d78dd86752f657fd3`. [Owner instructions](../../../Tools/TestDirector/README.md) cover the complete exercise. [Automatic.md](../../../Tools/TestDirector/Automatic.md) compares 004DA, records the limits and proposes a separate minimum 004EB.

| Check | Cloud result |
| --- | --- |
| Compilation | Unchanged Windows companion cross-compiled with Roslyn, .NET Framework 4.8 references, C# 7.3, x64 and warnings as errors. Byte comparison passed. Standalone HTML ran directly. |
| Automated | All four earlier offline suites and both new suites passed with Python Playwright and offline Chromium 151.0.7922.34. The directory provider, storage faults and device bridge were simulated. The batch test selected actual local fixture files. |
| Static and integration | Parent `3196839874fafa03d03dee8db41f8dcfe8450361` preserved. Reviewed producer layouts and property registration, fixture digests, session replay and packaged scope. No change to LaunchPlugin, Windows source, controls, deployment or physical MARK. |
| Manual browser | Edited a tolerance and the expected text, applied revision 2, acknowledged before file selection, selected the seven fixture files, followed all five points and used local MARK separately. Original outcomes were PASS, FAIL, INCONCLUSIVE, PASS, PASS. No native Windows, installed evidence, SimHub, simulator or driving verification. |

For repeat checks run `python -B` on test_offline.py, test_evidence.py, test_companion.py, test_confirmation.py, test_arrival.py and test_replay.py in Tools/TestDirector with Playwright Chromium available. Give test_replay.py `--artifacts` followed by an empty directory to retain new exports and screenshots. Run IDs and browser event times vary.

The arrival tests include malformed and delayed sources, partial writes, replacement and rotation, changed offsets, counter restart, two receipts for one capture, missing receipt or capture, decimal boundaries, wrong session, conflicts, event absence, ordered samples and sampled duration. Storage write failures interrupt ingestion and judgement. Further closures exercise a retry, HOLD, pending END and a damaged newest checkpoint. These are controlled browser faults. Actual OS power loss and real picker permissions still require qualification.

Property Snapshot list reviewed: yes, the existing registrations support this fixture. CORE remains responsible for durable producer identities and loss or coverage semantics if stronger correlation is requested. Public changelog impact is none.

- HTML SHA-256 `fdb9001c72d27dd5a31751235136e10da4b3d93f7d46873ce0319759c6342faf`
- Companion SHA-256 `86fef6c9f863ee563727f4a46b1d4373acffaec755395ef642bb5c09f77bfd5e`
