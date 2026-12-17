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
git diff --check 82e5581
git diff --name-only 82e5581
git status --porcelain=v1 -uall
~~~

inventory.py decompresses members in memory, never writes archive paths. JSONL includes document, screen settings, item, action, expression and asset rows. Locate bindings with package, file, path (zero-based), screen and item. Other rows cover project includes, registration sites, selected expansions, tick string literals and missing relative Markdown targets. Ignore generated JSONL in reviews. It can include proprietary expressions.

check.js compiles bodies without calling them. probes.py runs only six SHA-256 pinned extension helpers with a mock property lookup. Run normally, without Python optimisation. The JS version controls cover null, sentinel, blank, equal, same-family mismatch and different-family mismatch. The first diagnostic assumed every helper was 1.1.x. Vertical's 1.0.9 made that fixture invalid. The same-family control now derives its input from the helper. The separate manifest comparison still exposes the discrepancy.

Static matches use literal selectors, plus baseline-specific Opp, Car, H2H, LapRef, EngineerContext and Engineer action expansions. Review hard-coded ranges when source moves. Computed names, aliases, indirect calls, JS variables, disabled bindings, translated expressions, host short names and case sensitivity require review. Single-token bare names can be native. Inventory mentions are substrings, never proof of completeness. Link scan covers simple relative inline paths, excluding Code_Snapshot, remote URLs and anchors. No syntax or schema claim beyond the parsers used.

## Research checkpoint

The tooling checkpoint covers archive extraction, structural validation, binding comparison, JS controls, monitor catalogue, Rejoin control flow and service arithmetic. Findings TH01–TH16 filed as #940–#955. No changes to production, canonical docs, fixtures or release data. Internal-only research. Keep generated extracts and host artifacts out of Git.
