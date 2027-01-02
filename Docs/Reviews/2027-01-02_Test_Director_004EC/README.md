# WORKFLOW 004EC — Automatic Evidence Integrity and Recovery Feedback

[Dependent draft #1088](https://github.com/Lalabot77/LalaRaceAssist/pull/1088) · [Owner demonstration](../../../Tools/TestDirector/Requalification.md) · [Compatibility](../../../Tools/TestDirector/Formats.md) · [Technical design](../../../Tools/TestDirector/Automatic.md)

Synthetic offline Chromium 151.0.7922.34 only. Baseline [#1077](https://github.com/Lalabot77/LalaRaceAssist/pull/1077) at `7df313bd62910d8730838659ef2e502bcc4e4817`. Implementation `dcdfc113d0a56a0a94f865d4798efd5283231f6d`. Screenshots show the browser application with generated data. These results make no claim about Windows qualification or physical event causation.

## Reproductions

| Exercise | 004EA | 004EC |
| --- | --- | --- |
| Monitor match 100 ns after inclusive close | PASS | INCONCLUSIVE |
| Monitor match 0.9 ms after close | PASS | INCONCLUSIVE |
| Unspecified MARK contract with a causal question | PASS | INCONCLUSIVE |
| Equal receipt and capture times | PASS | INCONCLUSIVE |
| Exactly at inclusive close | — | PASS |
| Explicit receipt-before-capture with strict order | — | PASS for timing |
| Explicit causal proof with those same observations | — | INCONCLUSIVE |

### Monitor evidence

The old reader reduced seven fractional digits to three before comparison. The matching record is outside the window. Compare the [old synthetic result](../../../Tools/TestDirector/fixtures/old-event.json) with the current decision, which cites the actual excluded timestamp.

![004EA original synthetic pass](before-boundary.png)

![004EC outside closing boundary](after-boundary.png)

### MARK evidence

The original [synthetic causal question](../../../Tools/TestDirector/fixtures/old-causal.json) received a timing PASS. The current reader withholds that verdict on a legacy question. The explicit causal card also remains inconclusive even with both kinds of observation.

![004EA question and original result](before-legacy.png)

![004EC missing relationship contract](after-legacy.png)

![004EC causal criterion with order observed but no causal authority](causal-result.png)

[New causal campaign](../../../Tools/TestDirector/examples/causal.json) · [Text](../../../Tools/TestDirector/examples/causal-report.txt) · [JSON](../../../Tools/TestDirector/examples/causal-results.json)

### Review and recovery

Reopening the old Monitor result preserves its original and reviewed counts. Current support excludes the historical pass. This is a warning and a recheck requirement, with no mutation of the original verdict.

![004EC review distinguishes support from recorded decisions](history.png)

A missing synthetic log blocks sealing and is named beside the source controls. Restoring that file completes ingestion.

![004EC identifies the missing source](waiting.png)

The large synthetic exercise shows the difference between the earlier zero-record checkpoint and 1,850 in memory. Save session preserved all 1,850 on reopen. Local recovery restored only the earlier acknowledgement. A power loss can still lose every change after a successful write.

![004EC capacity warning and Save session guidance](capacity.png)

## Verification and limits

1. Compilation passed for the unchanged companion with Roslyn x64, C# 7.3, .NET Framework 4.8 references and warnings as errors. Byte comparison against the prior build passed. HTML runs directly.
2. All six earlier offline suites passed without test changes. [test_integrity.py](../../../Tools/TestDirector/test_integrity.py) adds negative cases, a separate integer boundary oracle, offset and order permutations, interrupted history, late contradiction, compatibility and recovery capacity. Browser storage denial and quota errors were injected. The earlier arrival suite simulates directory handles and publication interruption. Companion input and speech use the simulated bridge.
3. Reviewed all automatic verdict and association paths, full-precision window, freshness and duration comparisons, uncertain or conflicting records, ageing, transition ordering, historical verification, manual revisions and the supported-results projection. Property Snapshot list reviewed: yes, existing fields suffice. No plugin exports or packaging changes. Direct causal proof requires producer-owned identities and a cause mapping.
4. Manually exercised the causal workflow in offline Chromium, withheld the log, selected complete files, inspected the result and reopened the old boundary example. Real browser picker permissions, OS interruption and storage persistence need separate target-browser verification. No installed evidence, native runtime or driving checks.

To reproduce with Python Playwright Chromium, run `python -B test_integrity.py` from Tools/TestDirector. For the pre-fix comparison copy just that test into a disposable export of the baseline Tools/TestDirector directory and run it with `--before`. Use `--out` with an empty directory for local screenshots. Retain earlier versions for rollback.

- HTML SHA-256 `087a3f43c05882abf9feb2b8afea17c93ecc93c620f6b1c2f459c0b5f0e8caa6`
- Companion SHA-256 `86fef6c9f863ee563727f4a46b1d4373acffaec755395ef642bb5c09f77bfd5e`
