# Evidence and continuity · Task 005

Audit of [accepted main 82e5581](https://github.com/Lalabot77/LalaRaceAssist/commit/82e5581e8e8d0bc0b721d8676001c3b5abed3e03) after #936. Fresh HTTPS shallow clone, clean full status, git fetch origin main, dedicated branch codex/937-whole-product-technical-health-audit. The programme's historical b6c1df9 predates this integration. All source line numbers and dashboard paths refer to this frozen input. Parent #937 under #881.

## Reproduction

From repository root in Bash, use Python 3.12 and Node.js. Keep the temporary output outside the checkout. No host, network, credentials, telemetry recordings or settings required.

~~~bash
set -eo pipefail
audit=Tools/Technical_Health_2026-12
out=$(mktemp -d)
python3 Docs/Internal/VersionManifestAudit.py
python3 Tools/Audit-Dashboard.py "Dash Files/"*.simhubdash
python3 "$audit/inventory.py" > "$out/inventory.jsonl"
node "$audit/check.js" < "$out/inventory.jsonl"
python3 "$audit/probes.py" < "$out/inventory.jsonl"
python3 "$audit/wide_cost.py"
git diff --check 82e5581
git diff --name-only 82e5581
git status --porcelain=v1 -uall
~~~

inventory.py decompresses members in memory, never writes archive paths. JSONL includes document, screen settings, item, action, expression and asset rows. Locate bindings with package, file, path (zero-based), screen and item. Other rows cover project includes, registration sites, selected expansions, tick string literals and missing relative Markdown targets. Ignore generated JSONL in reviews. It can include proprietary expressions.

check.js compiles bodies without calling them. probes.py runs only six SHA-256 pinned extension helpers with a mock property lookup. Both probes.py and wide_cost.py reject optimised Python so assertions cannot silently disappear. The helper allowlist is also enforced independently of assertions. The JS version controls cover null, sentinel, blank, equal, same-family mismatch and different-family mismatch. The first diagnostic assumed every helper was 1.1.x. Vertical's 1.0.9 made that fixture invalid. The same-family control now derives its input from the helper. The separate manifest comparison still exposes the discrepancy.

Static matches use literal selectors, plus baseline-specific Opp, Car, H2H, LapRef, EngineerContext and Engineer action expansions. Review hard-coded ranges when source moves. Computed names, aliases, indirect calls, JS variables, disabled bindings, translated expressions, host short names and case sensitivity require review. Single-token bare names can be native. Inventory mentions are substrings, never proof of completeness. Link scan covers simple relative inline paths, excluding Code_Snapshot, remote URLs and anchors. No syntax or schema claim beyond the parsers used.

## Research checkpoint

The tooling checkpoint covers archive extraction, structural validation, binding comparison, JS controls, monitor catalogue, Rejoin control flow and service arithmetic. Findings TH01–TH16 filed as #940–#955. At that checkpoint, production, canonical docs, fixtures and release data were unchanged. Internal-only research. Keep generated extracts and host artifacts out of Git.

## Coverage checkpoint after consolidation

|Area|Result|Remaining evidence|
|---|---|---|
|A performance|Update gates, reads, allocations, getter demand, waits and file growth traced. Run python3 Tools/Technical_Health_2026-12/wide_cost.py for the in-memory comparison.|Matched Windows measurements, especially pit-edge inputs and file age.|
|B native|Catalogue 9.13.2, repository 9.13.11 history, public JS documentation and pinned SDK variable table compared.|Installed SDK equivalence and invalid/paused/connected behaviour.|
|C dashboards|All nine top-level ZIPs decompressed in memory. Six official packages compared to release and plugin contracts.|Native and web renders, touch, hardware, optional providers.|
|D architecture|Ownership and call order, compatibility and indirect consumers reviewed.|No whole-program proof of dead code or resource reachability.|
|E lifecycle|Startup, transitions, disconnect, workers, stores, backup, trace and replay paths reviewed.|File fault injection with real serializer, WPF timer and host lifecycle.|
|F regression|Existing tools and matrix reviewed. New probes in the audit Tools directory.|Assembly, WPF, connected and timing suites.|
|G documentation|Registration and log comparison, snapshot routing, links, release and support discrepancies recorded.|Confirm group CSV and log levels against installed build.|
|H build|Solution, included files, references, platform and embedded assets checked.|VS reference resolution, assembly loading and copy-local evidence.|

Audit owner is internal engineering research. Upstream inputs are accepted source, distributed packages, public SDK references and repo contracts. Downstream consumers are maintainers and local verification work. #934–936 added construction rules, Engineer Overview and Strategy readability. No proposed changes to those accepted calculations or team authority. Risks are false positives from static string matching, stale line numbers after integration and overinterpreting a mock. Check the frozen links before implementation. No deployment or runtime test needed to publish documentation. Host evidence remains necessary to accept the future behaviour changes.

## Verification levels

1. **Compilation NOT RUN.** Linux lacks Visual Studio MSBuild.exe, vswhere, Windows .NET Framework 4.8 WPF targeting and installed SimHub assemblies. No warnings/errors measured. No substituted build.
2. **Automated logic PARTIAL.** Python 3.12.14 and Node v24.22.3. Six reviewed helpers × six mock controls passed. Five helpers agree with expected and one disagrees (TH11). Independent control checks include 21 Monitor rows, 25 valid message sample IDs plus three rejected invalid shapes, six bypassed downward pairs, eight service arithmetic checks and four snapshot-growth cases. Independent checks are not a production assertion count. PowerShell and VS runners NOT RUN.
3. **Static/integration PARTIAL.** Existing VersionManifestAudit passed for all six. Audit-Dashboard passed all nine archives. Nine packages gave 144 documents, 343 screens, 9,698 item records and 15,472 expressions. 9,543 JS bodies parsed by Node without syntax errors. No SimHub NCalc or Jint execution. Six official archives gave four missing-key references, three unregistered action sites, one bare dotted key, 51 case variants and one helper mismatch. Static contract findings remain open. All eight baseline tracked JSON and 13 project/XAML XML files parsed. The audit also checks its own JSON after staging. Scope and whitespace checked separately.
4. **Manual SimHub NOT RUN.** No Windows host, simulator, hardware or replay assets in the task. No visual, connected, timing, audio or deployment claim. Use #902–904 for residual gates, and reserve real data and installation handling for authorised local work.

## GitHub coordination

Read #881 and #901 and their discussion, searched open issues and closed subjects including profiles, persistence, launch, reset, dashboard and pit. Closed #510 concerns shutdown deletion. TH13 covers different I/O failure paths. Active #918/#925 and later #956/#957 were checked for overlapping scope. Keep Strategy verification with #901 and Session Summary with #919. Keep #898–900, #931–932 and #956 responsible for Engineer context and paused display. No independent strategy math, telemetry authority or Engineer architecture proposal.

New audit work in #940–955 and #958–962, with 11 existing owners #889, #890, #891, #901, #902, #903, #904, #919, #933, #938 and #939 receiving evidence. #956 and #957 are concurrent PRs, not audit issues. The JSON register links each finding to its issue and source. Branch history and #937 contain the final commit and draft link. No issue closed or acceptance criterion removed.

Dashboard findings include exact archive document paths and item coordinates in findings.json. Match expression_sha256 to the SHA-256 of the inventory expr string encoded in UTF-8 without whitespace or newline normalization. These are targeted source pointers, not extracted templates. The synthetic timing rerun varied with host load (0.91, 8.22 and 81.4 ms in the same order). The exact cell counts did not change. The probes are designed to report baseline discrepancies and exit successfully when their control assertions hold. They are not a green release gate.

## Task 005A · acceptance review, 17 December 2026

The owner accepted the research as backlog only. [Draft #963](https://github.com/Lalabot77/LalaRaceAssist/pull/963) needs separate merge approval. No production requirement, fix, deployment or release was approved.

* **Scope and compatibility.** Fetched main again at 82e5581. It is the merge base of the audit branch. The PR contains 12 reports, the register, four standalone tools and links or status entries in Project Index, RepoStatus and the internal changelog. Check with `git diff --name-status origin/main...HEAD` and `git diff --check origin/main...HEAD`. The three shared pages also occur in #918, #925 and #956. Their additions are at different points in the index and precede recent log entries. Keep both histories if integration order changes. #957 has no shared path. Recheck the base before merging. The findings stay pinned to the audited source.
* **Traceability.** Matched TH01–37 to [the table](09_Prioritised_Development_Backlog.md) by ID, title, priority, classification, effort, risk and owner URL. Checked evidence, proposal, confidence, impact, scope and verification fields, and resolved 122 source links against the baseline tree and line bounds. Matched 41 expression hashes and property sets, four action targets and one helper constant to package coordinates. Verified each ID in its issue title, body or discussion across 32 open owners. All 30 distinct dependencies resolved, including historical #510. Priorities apply to the finding. For example TH21 is a P2 coverage item within P1 #901.
* **P1 review.** All four issues include triggers and acceptance checklists. [Failure matrix](05_Reliability_and_Persistence.md) distinguishes immediate replacement (#940, #941), deferred replacement (#945) and dictionary construction (#961). Scenarios were traced in source. Executing these paths with the production serializer, real timers and shutdown remains Windows work. Preserve real user files.
* **Reproduction.** Two runs of the commands above produced byte-identical manifest, archive, inventory, JS syntax and probe output. Inventory SHA-256 was `2a21c3e041de6b04e92c3a5ab6bbb8a2a36577431de716ee66252eb7bb46f2ce`. Both benchmark runs preserved prior cells and reproduced byte counts at 10, 100 and 1,000 columns. Elapsed time varies. Both assertion-based tools rejected `python3 -O`. A temporary archive containing only a dummy helper failed the hash check before Node execution. No unreviewed helper ran.
* **Side effects.** Compared `git ls-files -z | xargs -0 sha256sum` and full porcelain status before and after the runs. All 414 tracked hashes and status were unchanged. Tools read repository inputs, process archives and synthetic CSV in memory and send results to stdout. Only the shell redirects output to scratch. No live data, telemetry, settings or installation paths required. Session, timing and telemetry edge cases remain implementation tests because this change executes outside the plugin.

The four verification levels above still apply. No new SimHub test is required to publish internal research. Retain the host and hardware gates for the affected work items. The final remote commit and review state are recorded on [#937](https://github.com/Lalabot77/LalaRaceAssist/issues/937) and [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881).
