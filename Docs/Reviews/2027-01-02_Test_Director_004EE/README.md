# WORKFLOW 004EE — Supported Result Integrity and Live Status Correction

**Cloud synthetic review · operational acceptance HOLD** · [Owner requalification](../../../Tools/TestDirector/Requalification.md) · [Compatibility](../../../Tools/TestDirector/Formats.md)

Baseline [#1088](https://github.com/Lalabot77/LalaRaceAssist/pull/1088) at `5b1ff66f01628af1359a2428760e4e6de844afea`. First implementation `fcd5d2afe2ab3edf0aa645d249ba4c4ababde15c`. Final implementation `24702c3c1beddbc19c40d9365abfa93613544c5b`. All images below are synthetic offline Chromium 151.0.7922.34 captures. No native Windows evidence was used.

## ED-1 · reviewed PASS without eligible evidence

The operator acknowledged the Monitor point and recorded INCONCLUSIVE before ingestion. A later manual association cited a matching event at 10:00:24.0000001 UTC, one producer tick beyond the inclusive close. The operator recorded PASS with a reason. In 004EC the absence of a JUDGE event left an unchecked route to supported PASS. The old result survived JSON and recovery.

![004EC incorrectly counts one supported PASS](before-review.png)

004EE preserves original INCONCLUSIVE and reviewed PASS. The supported result is INCONCLUSIVE. The outstanding Monitor requirement and excluded record are identified.

![004EE retains the operator decision and explains the unsupported result](after-review.png)

An eligible event exactly at close with the correct association supports PASS, including after successive reasoned revisions.

![004EE valid reviewed PASS with zero outstanding requirements](after-valid-review.png)

[Prior result](../../../Tools/TestDirector/fixtures/old-reviewed.json) · [Current report](../../../Tools/TestDirector/examples/reviewed-report.txt) · [Current result](../../../Tools/TestDirector/examples/reviewed-results.json)

## ED-2 · live support changes

The timing-only criterion passed with one receipt and one later capture. While the next point was active, a second plausible capture arrived. The old reader refreshed the warning without repainting the tick.

![004EC warning and conflicting green tick](before-live.png)

A changed scan now refreshes the status, progress and point tabs together. A question mark replaces the tick and the count drops to zero without refreshing the page.

![004EE shows an inconclusive point and zero supported passes](after-live.png)

The next two captures repeat the manual Cloud browser check on the final build with [the live example](../../../Tools/TestDirector/examples/live.json). The typed observation stays in place. The browser test also checks the note, reference, caret, focus and review attachment.

![One ordered capture and a typed observation](ordered.png)

![Another plausible capture withdraws support without clearing the draft](second-capture.png)

## Independent mixed-campaign follow-up

The first implementation returned supported PASS for five additional cases. A manual observation or synthetic sample could retain a pass after an explicit contradiction was attached to the attempt or point. A manual revision could also bypass a required acknowledgement. The final build checks these conditions before applying the criterion-specific rules. All five now retain the decision and withhold support. An optional acknowledgement still permits PASS. An ordinary manual observation needs no file. Unrelated optional evidence stays neutral.

![Explicit contradiction on an otherwise valid manual observation](manual-contradiction.png)

[Mixed exercise](../../../Tools/TestDirector/examples/mixed.json) · [Synthetic first-draft history](../../../Tools/TestDirector/fixtures/old-mixed.json)

## Verification

1. **Compilation** · The unchanged companion cross-compiled under Roslyn x64, C# 7.3, .NET Framework 4.8 references, warnings as errors. The binary matched 004EC byte for byte. HTML runs directly.
2. **Browser regression** · The seven prior suites passed unchanged. [test_support.py](../../../Tools/TestDirector/test_support.py) adds both reproductions, valid proof, multiple revisions, link withdrawal and reassignment, changed sources, explicit contradiction, historical files, rapid updates, recovery and round trips. Copy this test alone into a disposable baseline export of Tools/TestDirector and run `python -B test_support.py --before` for the original results. Omit the flag on the candidate. Use `--out` with a private directory for new screenshots.
3. **Static and integration** · Followed ASSESS, SAMPLE, JUDGE, REVIEW revisions, link changes, source replacement, recovery and export through the support calculation. Checked the rendered tab independently of the model. A separate negative check found and closed the case of a pre-existing row flagged contradictory after review. The old projection is used only to validate prior exports. Original and reviewed totals are independent of support. The physical MARK, controller, speech, WebView2 and production packaging paths remain unchanged.
4. **Manual** · Exercised the live campaign in disconnected Cloud Chromium with both source sets, then reviewed the driver observation and opened the prior result. Folder handles and storage faults were simulated in tests. Real grants, denial, cancellation, revocation, re-grant and recovery after browser restart remain open Windows checks.

Property Snapshot list reviewed: yes, no new property is needed for result support. Causal proof still requires producer-owned identities. No installed, physical or driving qualification.

- HTML SHA-256 `939003291973fabfac4c087b634de08a3a157fcccb32f7f9fd9dce2979ccca4a`
- Companion SHA-256 `86fef6c9f863ee563727f4a46b1d4373acffaec755395ef642bb5c09f77bfd5e`
