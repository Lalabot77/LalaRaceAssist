# Implementation task pack

These tasks are for future authorised work. Copy the common instruction and one task. Numbers link to the parent #937 register. Analysis-only gates remain analysis-only until the relevant decision is recorded.

## Common instruction

~~~text
Work on Lalabot77/LalaRaceAssist. Follow AGENTS.md, Docs/Project_Index.md, CODEX_CONTRACT including §1c, Architecture_Guardrails and CODEX_TASK_TEMPLATE. Read the owning issue and discussion, current subsystem docs, RepoStatus and Development_Changelog. Check full status and preflight, fetch origin/main and branch with issue number. Compare main against audit baseline 82e5581 before relying on lines. Start with no edits. State ownership, inputs, consumers, recent changes, invariants, failure case, proposed scope, verification and rollback. Preserve .NET Framework 4.8, C# 7.3, WPF, public actions, units, locks, schema and telemetry cadence. Avoid cross-owner redesign. No merge. Use isolated fixtures and disposable copies, preserve real data. Where implementation is authorised, keep edits to the named owner plus tests and required docs. Review Property Snapshot groups, property/log inventories, tooltips, subsystem/user guides, index, RepoStatus and internal changelog. Report public release-note impact separately. Report compilation via VS MSBuild, automated logic, static integration and actual SimHub evidence separately. Record commit and PR on the owning issue. Follow replay preflight and return fenced text.
~~~

## 1 · Protect persistent files

~~~text
TH01 #940. Limit production edits to ProfilesManagerViewModel load/save state and necessary LalaLaunch lifecycle calls. Reproduce a failed read with recoverable learned and locked tracks. Prove whether seeding and End replace it. Implement recovery-aware writes once policy is clear. A missing store still seeds, valid legacy arrays migrate, schema 2 round-trips, and failed reads preserve source through automatic saves and exit. No changes to learning, user locks or Save All semantics. Inject failed staging and replace, read lock then release, null row and restart. Compare exact bytes and backups. Document recovery steps, status and log triggers in Profiles and support guidance. Coordinate #891.
~~~

~~~text
TH02 #941. Restrict to settings read, normalization failure, save, debounce and shutdown in LalaLaunch. Reproduce malformed and literal null JSON. Separate missing, migrated, valid and recovery states. Preserve failed inputs, use validated staged saves and prevent fallback state overwriting through later handlers. Test startup, custom message edits, overlapping save requests, debug defaults, failed replace and restart. Record owner decision on deliberate reset and align #895. Keep profile files, action keys and successful normalization unchanged.
~~~

~~~text
TH06 #945. Restrict to PitEngine marker persistence. Demonstrate failed cold load followed by one-key reset with a two-track fixture. Preserve bytes and unrelated locks through capture, lock, reset, migration and reload failures. Preserve normal seeding and explicit reload rollback. Test retry, interrupted replace and successful capture with matched markers. Keep pit timing and prediction unchanged. Update Track_Markers and Profiles workflow. Coordinate #888.
~~~

## 2 · Prevent startup failure

~~~text
TH35 #961. Limit to Messaging/MessageDefinitionStore and MessageEngine construction. Demonstrate null entry, absent key, blank, case-insensitive duplicate and syntax failure in wrapper and legacy array. Agree reject vs fallback policy. Preserve original data and give a single actionable diagnostic. Verify unrelated registration completes, sample and shipped defaults still resolve, exclusions work, evaluator diagnostics and MsgCx priority remain identical. Document schema and recovery. Keep TH36 optimization in a separate change.
~~~

## 3 · Rejoin correctness before optimisation

~~~text
TH03 #942. Restrict to RejoinAssistEngine and deterministic state tests. Reproduce the unreachable demotion branch. Retain prior level only on appropriate valid scans. Test instant escalation, sustained adjacent holds at 600/800/1000 ms and interrupted declines. Decide skipped levels, EMA publication, invalid arrays, replay pause and rewind before changing those behaviours. Preserve independent dropout, visibility, serious incident, pit, launch, MsgCx and linger gates. Replay spin and HOLD BRAKES and compare output trace. Update Rejoin threat and validity contracts. TH10 and TH27 under #949 remain independent.
~~~

## 4 · Dashboard release controls

~~~text
TH11 #950. Follow Dash_Studio_Development_Standard. Extend a read-only release validator first. Compare the six manifest roots, JS helper constants and registered actions and properties including generated families. Show failures with disposable bad-key, case, wrong-target and stale-version mutations. Keep dynamic or uncertain references diagnostic. Correct the Vertical version only by controlled editable re-export when authorised. Verify native and web version status, offline fallback and release checklist. Do not import over an owner's template.
~~~

~~~text
TH04 #943, TH05 #944 and TH34 #960. Execute one issue per branch using the paths in report 03. Confirm intended behaviour before editing. Change only official affected native templates and required version metadata, tests and documentation. Bind the guarded LaunchMode action in three copies, repair Strategy sizing and PitData fallback, or correct G7 toggle parity as appropriate. Preserve hardware IDs, thresholds, learning and all other packages. Validate every affected hit region in #904, one event per tap, disabled/hidden controls, reload and archived semantic diff. No Lovely or Engineer edits.
~~~

## 5 · Bounded local fixes

~~~text
TH07 #946. Only OverviewTabView timer lifetime. In STA create and unload ten settings views. Measure refresh count and collection after pending requests finish. Pair start, stop and return, avoiding duplicate callbacks. Require zero timer callbacks while unloaded and a single normal sequence on reload. Preserve immediate state, manual check generations, stale response handling and visual design. Review Overview lifecycle documentation and #892.
~~~

~~~text
TH36 #962. Measure provider and dictionary constructions in MessageEngine.Tick. Limit edits to MessageEngine provider lifetime if justified. Keep reads live including exactly-once track marker pulses. Compare allocations, outputs, expiry, disabled traffic and session reset with sparse and full catalogues. Preserve legacy unavailable signals and V1 cadence. Update Message System V1 documentation. No change to evaluator policy.
~~~

## 6 · Measurement and decision tasks

~~~text
TH09/24 #948, TH25 #890 and TH31 #889. Analysis first, no production edits. Trace direct, 500 ms and road-edge invocations against fixed 1/20/60-car inputs. Record per-call pit flags, time validity, class identity, ordering, checkpoint freshness and target changes. Measure provider counts, allocations and p95/p99 on identical runs. Propose local repeated-row reuse separately from any call consolidation. Test genuine zero vs missing time. Require parity across session changes and #899 boundaries. Attach a decision table and reproduction, then scope implementation with Opponents.
~~~

~~~text
TH32/17 #891. Analysis only. Measure wide snapshot cost at 10, 100 and 1000 captures in disposable storage. Include narrow/all groups, combined manual/rolling triggers, quoted values, schema reset, file contention, and failed primary path. Attribute serialization, file and UI wait separately from reset logs. Propose skipping unused formatting first. Decide durability, history limits and export compatibility before buffering or rotation. Record cost distribution and exact CSV parity. No changes to release settings.
~~~

~~~text
TH28 #958 and TH14 #953. Test-only changes. Start with a failing synthetic case for slot replacement, H2H six-sector continuity, or a Monitor recovery conflict. Keep a separate fixture per owner. Add explicit timestamps and missing/zero cases. Demonstrate a mutation is detected, preserve Strategy and Engineer runners, then link each offline case to remaining #902–904 checks. No production edits or new dependencies.
~~~
