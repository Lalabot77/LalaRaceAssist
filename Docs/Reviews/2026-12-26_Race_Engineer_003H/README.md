# ENGINEER 003H — Dashboard Owner Review and v0.4 Briefing

**OWNER REVIEW · 26 December 2026 · [#1014](https://github.com/Lalabot77/LalaRaceAssist/pull/1014) draft HOLD**

[Illustrated draft · 21 pages](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.pdf) · [Searchable Markdown](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.md)

The owner has reviewed all 15 screen designs. The written 003H targets take precedence over earlier illustrations. No executable or operational acceptance follows from this review.

## Review in order

1. [Screen matrix](Matrix.md) matches each decision to current bindings, role, missing evidence, owner and next test. [003G images](../2026-12-24_Race_Engineer_003G/README.md) are historical desktop examples.
2. [Interface review](Dependencies.md) traces CORE 025, CORE 024A, STRATEGY 020A, DASH, preference ownership, repairs and prediction. [49-field CSV](Guidance.csv) applies only after the revision, state, role and freshness gates.
3. [Acceptance checklist](Acceptance.md) preserves ENGINEER 002 evidence and remaining native, active, connected and physical gates. No new runtime claim.
4. [First proposal](Recovery.md) asks for operator-initiated plugin-only recovery of the fixed schedule with DATA GAP retained. Decide who may apply, how unresolved rows restrict apply and how long rollback remains possible. Coordinate CORE 025 before writes. No follow-up package is commissioned here.

## Proposed layouts

All three are offline document illustrations using fictional values. Open each image separately. No telemetry, installed asset or host capture was used to create them.

**13 · Team data** — Example of qualified in-box progress. Repair times remain distinct. The class outcome row and physical merge forecast have different subjects. A single fixed white EXIT P7 replaces the two earlier labels.

[Open team layout](13-team.png)

**13 · Limited observer** — Only independently qualified information survives. One known zero does not release the repair row. The unknown forecast keeps EXIT —. Crew fuel visibility is unresolved.

[Open observer layout](13-observer.png)

**14 · Gallery** — Four selection-only previews. Ahead history breaks at a missing lap. Endpoint changes are measured over the available completed laps. The current gap can differ. Live and exit positions are separate.

[Open populated gallery](14-gallery.png)

## Control record

|Reference|Disposition|
|---|---|
|Current policy and accepted main|a0c7a37041b4a420c2621bf3f466c76e8a8524d4. Common ancestor f32564950c124cf0f3991f567d3dce7843625754. No merge.|
|Independent holds|#956 at 24f3e4afa54f6ecec7eda64531517e2d3df04393 → #968 at 46c822d552b8cf98435c49c92ca9419244d6be71 → #1014 on codex/904-race-engineer-003a-review. #985 historical only.|
|003G source, review parent and rollback|[9e146a314220bbd2e31d9b161409b8d6690f64d4](https://github.com/Lalabot77/LalaRaceAssist/commit/9e146a314220bbd2e31d9b161409b8d6690f64d4). Revert only the documentation delta if required, preserving subsequent work.|
|Allocation|The main table still listed 003G RUNNING. [Release on #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8041711324) and [DASH 004B allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8082355018) govern. Only the candidate ENGINEER allocation row is reconciled. 004 remains free.|
|Historical record|[003D](../2026-12-23_Race_Engineer_003D/README.md) · [003E](../2026-12-23_Race_Engineer_003E/Catalogue.md) · [003F](../2026-12-23_Race_Engineer_003F/Matrix.csv) · [003G](../2026-12-24_Race_Engineer_003G/Audit.md). Keep independent candidates, evidence, HMI, prior briefings and operational guide intact.|

**Guide follow-up.** After implementation and acceptance, update the operator and maintenance guides for recovery eligibility, Follow and rollback, role-specific evidence, mode retention, clocks, shortcuts, preference scope, repairs, planned versus fitted tyres, local service controls and transaction exits. Until then teach the current draft, Apply / Reload and cancel on both exits with ±0.10 L/lap. The target ±0.05 step and explicit confirmation are design-only.

## Reproduction and verification

* Compilation and automated plugin suites were deliberately excluded for this document-only pass. No fresh binary identity. Native runtime excluded. DASH 004B retains exclusive access. No installed-state assertion.
* Static scope covers screen numbering, links and old anchors, candidate registrations and guards, 49 keys expanded from #1022, draft step separation, PNG metadata, PDF text, destinations and page renders. Property Snapshot scope is in [Acceptance](Acceptance.md).
* The PDF uses the 15 numbered Markdown sections in order, common decisions, per-screen next tests and linked references. Layout is 1060 × 745 pt landscape. Pages 3–15 place existing 003G images 00–12 beside decisions. Pages 16–18 use the three 1200 × 800 design layouts rendered at 1.5×. Pages 19–21 cover widgets, automatic assistance and next decisions. Use the package Roboto Regular/Bold fonts, ReportLab 4.4.9 invariant output and PDFium rendering. Two consecutive in-memory builds matched. No generator or script change. Check the delivered file hashes below for exact reproduction.
* Compare the review commit against the 003G parent with `git diff --name-only 9e146a314220bbd2e31d9b161409b8d6690f64d4 HEAD`. Only this folder, v0.4 Markdown/PDF and documentation indexes, status and changelog belong in scope. The non-document diff must be empty.

|Artifact|SHA-256|
|---|---|
|Repository Engineer dashboard, unchanged|096bb0fa6b946ea66853847ab5a5cf8749c75a76dbcd527f16d70eb3ac9cc3d9|
|v0.4 draft PDF|0d738079c4098cf60c6144ec75939999daddc96fae639af9901a9e0a2f742120|
|13-team.png|24435effde2219defc56f6ba423436346d4b183b3ecaa64aebb69e4f0b011322|
|13-observer.png|c343339c0f7dc199a87da239dc83ecb54d4da79f541c7668f7b13a8b31ee2fb1|
|14-gallery.png|133e793f6e3a4d66916d953d45b101a901044b8c94ceb54deb9290cd36755084|

Retain ENGINEER 002 and 003. No release, production acceptance or Daytona readiness decision.
