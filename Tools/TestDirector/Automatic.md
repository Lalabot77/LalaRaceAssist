# WORKFLOW 004EA · Decision before implementation

Continue [004DA](https://github.com/Lalabot77/LalaRaceAssist/commit/3196839874fafa03d03dee8db41f8dcfe8450361) independently. The frozen card and event reducer in Test-Director.html already own active time, attempts and results. The 004C readers retain original timestamps, record locations and hashes. Their optional proximity links cannot establish an objective outcome. The 004B numeric input is a synthetic exercise. Keep that path separate.

## Bounded design

- Use a local, synthetic replay manifest. Only read named basenames in an explicitly selected fixture directory through browser File System Access. Poll while that choice is active. Where directory handles are unavailable, accept an explicit batch of files through the same ingestion path. No recursive listing, unrestricted paths, native watcher, listener or new Windows permission. The companion continues to provide only input, voice and display.
- Reuse the documented Monitor, Snapshot, SessionTrace and counted Debug/Dash parsers. Read bounded file versions. Commit complete rows only and retain a content cursor and stable record references in the ledger. Newline termination and a matching manifest hash gate a complete fixture. Handle incomplete writes and inaccessible files conservatively. Retain conflicting versions for review.
- Raw exports lack a universal run ID. Bind explicit fixture session and generation to the campaign and define disjoint UTC windows per point. A replay ACK opens that window. Evaluate freshness against its recorded close, never today's browser time. The log needs an explicit UTC offset. Lap traces lack reliable UTC. Treat a counted receipt, a latch echo and a one-shot file separately. Rolling capture can coincide. No latch-duration assumption or production command.
- Add typed rules to the existing editor and a new library/session version. Recompute decisions during ledger replay. A completed verdict stays frozen, with separate reasoned revisions and late evidence review. Only sealed unambiguous input may justify PASS. A missing event cannot prove absence. Sampled intervals cannot prove continuous state.
- Use two bounded rotating browser storage entries for recovery. Preserve the last valid generation if publication fails. Store ledger and cursor together. Restore only on explicit request, held and disarmed, without pending END or speech. Retain portable JSON independently. Browser storage is local to the profile and origin and may be unavailable or evicted. No native durability claim.

## Producer review

[LalaLaunch.cs](../../LalaLaunch.cs) writes UTC one-shot filenames with simulator seconds, rolling UTC columns and the 15-column MonitorSystem header. It registers Fuel.LiveFuelPerLap_Stable, Pit.Box.ElapsedSec and Debug.EventMarkerPressed. Counted Debug receipts and Dash messages are distinct. [SessionSummaryLogger.cs](../../SessionSummaryLogger.cs) owns the nine-field lap trace. [Evidence.md](Evidence.md) describes exact layouts, unavailable values and CORE limitations. The manifest is a WORKFLOW fixture contract, never a production format.

## 004EE · current support policy

The same assessment function evaluates a recorded rule at judgement and when checking a PASS against an earlier attempt. The latter reads the frozen point, original acknowledgement, current sealed scan, original timestamps, applicable rule and current links. The attempt must still own the cited eligible observations. A point-only link, withdrawn source or unresolved contradiction cannot provide support. An out-of-window record remains available for investigation. Its association and the operator reason cannot extend the window.

Every criterion respects required ACK and explicit contradictions scoped to the attempt or point. An optional ACK can be omitted. An unflagged optional attachment to a manual point does not determine the verdict. A point with no condition accepts direct operator observation. A synthetic sample exercise requires a passing sample. A recorded criterion requires eligible evidence even when the operator recorded INCONCLUSIVE before automatic judgement. New evidence cannot silently promote the earlier decision. A fresh review can cite qualifying evidence on an attempt without an automatic verdict. Existing safeguards against overriding conflicting automatic judgements and claiming causal MARK authority remain.

On each changed scan the page redraws the affected status through its normal renderer. Unsubmitted observation, note and reference fields, review attachment target and input focus are preserved across the update. Drafts are not checkpointed. If the selected source becomes incomplete, verify the files and links again. Re-discovery of the identical evidence does not add a judgement.

## 004EC · timestamp and relationship policy

[Owner check card](Requalification.md) · [Format migration](Formats.md). The original design above records the starting decision. The rules below govern new assessments. No change to the host, hardware binding or producer.

## Preparing a fixture

Start with [the five-point library](examples/replay.json) and [its manifest](replay/feed.json). Use **Library & editor → Recorded evidence** to edit a condition or activate one on a new point. Update the owner-facing expected text and the structured target together. Apply or save the library before starting a fresh run. The editor increments the changed card revision. When editing JSON externally increment it yourself.

`lala.feed/1` binds a synthetic **session** and **generation** to the card. **offset** is local minus UTC in minutes for the log, or null if unknown. The example uses +60. Keep one fixed offset per generation. Each entry names a single `SYNTHETIC_` CSV, TXT or LOG file. A null hash means still writing. For a finished file, terminate the last line with LF and set the lowercase SHA-256 of the exact bytes. Preserve the UTC and Sess portions of one-shot filenames. On Windows, `(Get-FileHash -Algorithm SHA256 -LiteralPath $file).Hash.ToLowerInvariant()` produces the digest. Publish the completed manifest last.

The browser reads only feed.json and up to 16 listed files. Limits are 32 KiB for the manifest, 8 MiB per file, 16 MiB per selection, 12,000 records, 7,500,000 normalised source bytes and 4,000,000 bytes of changed scan history per run. The directory path polls every two seconds while visible, subject to browser scheduling, modal dialogs and pending END. Stop watching to release the reader. File selection is one batch. Reselect to refresh. Nothing is watched at startup.

A scan reads bounded versions in full. Complete decoded rows enter the ledger incrementally, even while a trailing line awaits completion. Unsupported syntax, inaccessible files, partial tails, mismatched digests and duplicate rows block sealing. Only a complete set with matching digests can trigger judgement. File versions retain basename, byte length, actual and expected hashes, status, record IDs and row/column or line references. A record identity compares format, kind, field, original stamp, simulator time, lap, value and detail across versions. Repeated or rotated copies share IDs. Changed observations survive side by side. Identical one-shot bytes with different UTC filenames represent separate captures.

This is a trusted offline fixture convention. A hash verifies a file against the selected manifest. It cannot verify the author's session assignment, prove that a file contains every production event or distinguish physically different actions with identical log content. Preserve the original files and use separate generations when session identity or clock alignment is uncertain.

## What a result establishes

Each ACK authorises one disjoint closed UTC interval. `from` and `until` use ISO UTC with Z and zero to seven fractional digits. `maxAgeSec` is integer seconds at the recorded close. `unit` is the campaign author's label. Check the producer's units before comparing. There is no implicit conversion. Source and key must match.

| Rule | Match and limits |
| --- | --- |
| near, min, max | Snapshot or Rolling Snapshot. Decimal target string. Inclusive bounds. Only near uses numeric tolerance. Conflicting readings are inconclusive. |
| state | Exact discrete value, including case. Invalid or missing values cannot pass. |
| transition | Enter `before → after` with spaces. The second sample must be later and fresh. No claim about intermediate states. |
| maintained | All samples in the window match the target, cover at least durationSec and leave no gap greater than maxAgeSec. A sampled counterexample in an adequately covered window fails. Continuity between samples is unknown. |
| event | MonitorSystem key `MonitorSeverityText · Category` and exact MonitorText. A fresh occurrence passes. Missing events stay inconclusive because coverage is unproven. |
| mark | SimHub log, EventMarker, target `receipt + capture`. ACK records the synthetic request. Require one fresh counted Debug receipt and one one-shot strictly after it in the same window. Dash echoes do not increment the count. Rolling columns can coincide and never satisfy the one-shot requirement. The timing link is inferred. Only the explicit timing contract permits PASS. |

No file set or incomplete publication leaves an open point OUTSTANDING. Wait, explicitly record INCONCLUSIVE or end with outstanding work. Sealed data with an absent key, stale observation, unresolved history, insufficient coverage or ambiguous match yields INCONCLUSIVE. A repeated attempt cannot reuse the original window for a new automatic PASS. Author a new point or campaign revision with distinct evidence. Late records are listed for review. Record a reasoned revision to change the reviewed verdict. Preserve both reports and the unaltered sources for investigation.

### Clock and proof boundaries

Compare whole UTC seconds plus integer 100 ns ticks. A shorter decimal fraction denotes that recorded instant with trailing zeroes. This preserves the declared boundary, without inventing a more accurate physical clock. The raw text remains in each source record. Only explicit UTC is accepted for Monitor timestamps. The log is local to the declared offset, including date rollover. Missing or changing offsets cannot establish MARK order. Snapshot and log resolution remains milliseconds. Equal timestamps leave strict order unresolved. Unsupported or malformed timestamps block source sealing. A sealed set without adequate evidence gives INCONCLUSIVE. The timestamp used for the operator timeline stays separate from producer time.

Counted receipts and one-shot files are observations. Ordering is a comparison of those observations. Pairing two records inside the window is an inference. Causal proof would require an authoritative shared session and generation, action identity and a capture record explicitly citing that action and all contributing causes, including PER LAP. No such proof is available in this reader.

**Supported now** is a conservative review of the latest attempt per enabled point. Investigate any incompatible historical verdict, late matching evidence, changed clock or conflicting association. A reasoned revision is preserved separately. A manually changed verdict cannot supply missing producer authority.

## Recovery boundary

Use one tab, one trusted browser profile and the same local HTML path. Opt in at replay start or use **Enable local recovery** during a run. This stores selected evidence and session details in that browser. Two rotating localStorage entries each allow 900,000 JavaScript characters. Publication follows recorded events and samples active time about every five seconds. The latest valid copy wins. Recovery can lose activity since the last successful write. Sleep, throttling, quota, eviction, another tab, changed file origins and browser policy can defeat this mechanism. A failed write shows a warning with the previous successful checkpoint when available. Use **Save session** immediately and verify the download. Export portable JSON regularly, especially for large runs.

**Recover checkpoint** replays the frozen history. Verify the session and last completed attempt. Active work opens held with closed time excluded. Completed work opens for review. Reselect sources, explicitly resume and separately configure any permitted assistance. An interrupted END question has no authority. Unsubmitted edits, directory permissions and device mappings are outside the checkpoint. **Clear local recovery** removes both local entries. Keep portable files independently.

## Comparison and qualification proposal

004DA provides assisted manual operation, synthetic examples, closed-file review, explicit saves and confirmed END. 004EA adds fixture acquisition, evidence rules, discrepancies and optional local interruption recovery in the HTML. The Windows host, production packaging, Snapshot assignment and PER LAP ownership are unchanged.

The earlier minimum proposal for 004EB is a disconnected owner run on the target Windows browser profile. Verify real read-only picker permission and batch fallback, timed growth and rotation, process termination during publication and pending END, storage denial and clearing, active-time exclusion, muted and disarmed recovery, report reopening and a reasoned revision. Check WebView2 file origin and permission behaviour separately if that host is selected. Preserve a redacted results bundle. Keep 004DB independent.

Existing Fuel, Pit and Debug properties cover this demonstration. No Property Snapshot list change is needed. Stronger future claims require CORE to define a stable session/generation identity, action and capture IDs, UTC alignment, capture cause including shared and PER LAP captures, field quality and completeness or loss indicators. SessionTrace would require a trustworthy lap-to-window mapping. These are review dependencies only. No CORE work, physical action or production diagnosis follows from this exercise.
