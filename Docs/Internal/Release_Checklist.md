# Internal Release Checklist (Lala Race Assist)

> Maintainer-only process checklist for future plugin releases.
> 
> Scope: practical release workflow validated during the first successful public release.

## How to use this checklist

[Programme verification](Programme_Consolidation_012/05_Consolidated_Verification_Matrix.md) tracks development acceptance. Keep candidate DLLs, diagnostics, private worksheets and test assets out of release packages. No hosted gate is added.

[Driver regression checks](Automated_Regression_Testing.md) are advisory. The owner accepted the infrastructure in TASK 008A. Windows assembly and SimHub verification remain open.

- [ ] Copy this checklist into the release tracking issue/notes for the target version.
- [ ] Work top-to-bottom; do not mark a section complete until every critical checkbox is done.
- [ ] Track open findings inline as **Blocker**, **Acceptable for release**, or **Post-release cleanup**.

---

## 1) Release planning

- [ ] Apply [integration governance](Programme_Consolidation_012/Integration/Governance.md). #1046 is the rolling comparison. DO NOT MERGE. Record the separate release PR, qualified tree, exact main parent and rollback. Distinguish DEV acceptance, Daytona acceptance and production release approval.
- [ ] Verify the production build, loader, runtime and release payload have no dependency on Development Tools or Test Director. Exclude DEV and PREVIEW packages. Obtain separate approval for each main merge.

- [ ] Define release scope in one sentence (what is included, what is intentionally excluded).
- [ ] Triage known issues into:
  - [ ] **Blockers** (must fix before publish)
  - [ ] **Non-blockers** (safe to ship)
  - [ ] **Deferred cleanup** (schedule after release)
- [ ] Decide target version number and confirm it matches release notes + GitHub release title.
- [ ] Draft release notes early (features, fixes, known caveats, upgrade notes).
- [ ] Confirm no hidden scope creep since final test pass.

## 2) Code and plugin readiness

- [ ] Build plugin in release configuration successfully.
- [ ] Confirm no unintended dependency regressions (especially removed/renamed dash properties).
- [ ] Confirm subsystem boundaries are still respected (no cross-subsystem shortcuts added late).
- [ ] Confirm user-facing behavior changes are reflected in docs (README, Quick Start, User Guide, relevant feature pages).
- [ ] Confirm internal docs/log/property inventories are still aligned where applicable.

## 3) Clean install / new-user test

- [ ] Remove any existing local plugin copy from SimHub.
- [ ] Remove/reset local plugin settings/data needed to validate first-run behavior.
- [ ] Install plugin package as a new user would.
- [ ] Verify first-run defaults seed correctly.
- [ ] Verify required plugin tabs/pages load.
- [ ] Verify plugin startup has no exceptions or repeated warning spam.

## 4) Dashboard package validation

Optional review under #950. Run `python3 Tools/Audit-Dashboard.py --contracts` and review [contract findings and limits](Dashboard_Contracts.md). Existing errors remain visible. The accepted tool remains advisory. Release gating requires a separate decision.

- [ ] Edit dashboards in SimHub, update each package root `Metadata.DashboardVersion`, and export the official `.simhubdash` packages into `Dash Files/`; unpacked dashboard folders are not required in the repository.
- [ ] Confirm `LalaRaceAssist.VersionManifest.json` lists each asset's runtime `folder` / `file` fields unchanged and includes release-audit `releaseAudit.package` / `releaseAudit.rootFile` metadata for the exported package.
- [ ] Run `python3 Docs/Internal/VersionManifestAudit.py`; it must inspect the exported `.simhubdash` packages directly without extraction and all release-critical mismatches must be resolved before packaging.
- [ ] Confirm `LalaRaceAssist.VersionManifest.json` is the release/version source of truth for plugin and dashboard package versions and is embedded in `LaunchPlugin.csproj` as the runtime resource.
- [ ] Confirm the plugin Overview shows Installed local metadata, Bundled embedded versions, and Available GitHub versions for all six packages; verify remote failure shows `CHECK UNAVAILABLE` and leaves local/bundled values visible.
- [ ] Confirm the SimHub exports `LalaLaunch.Dashboards.*.ExpectedVersion`, compatibility `LatestVersion`, `AvailableVersion`, `PackageStatusText`, release-critical flags, and both manifest status surfaces; official-catalogue completeness does not imply users must install every asset.
- [ ] Verify remote manifest compatibility metadata cannot supply or change local scan paths, filenames, archive paths, or executable behavior, and verify no automatic dashboard download/install occurs.
- [ ] Verify plugin compatibility uses the loaded `LaunchPlugin` assembly identity/version, rejects equal package versions when `compatiblePluginFamily` or `requiresPlugin` fails, and does not infer installed plugin family from the embedded manifest.
- [ ] Verify Check Now advances a serialized request generation behind an in-flight check, repeated clicks coalesce, old results are not published even when refresh races completion, failed requests can recover on retry, and recurring Overview status ticks preserve the GitHub result without network calls.
- [ ] Confirm shared copied widgets inherit their containing package version and are not independently versioned.
- [ ] Import each dashboard package into a clean/fresh dashboard context.
- [ ] Verify no missing-property or broken-expression errors.
- [ ] Verify shared widgets/components are current (no stale embedded copies).
- [ ] Verify old third-party property dependencies were fully removed.
- [ ] Verify key visibility/navigation behavior works (tab switches, conditional panels, fallbacks).

## 5) Runtime validation (session + logs)

- [ ] Run at least one real session or representative replay session.
- [ ] Exercise major systems at least once:
  - [ ] Strategy/fuel planning surfaces
  - [ ] Pit-related surfaces
  - [ ] Launch-related displays
  - [ ] H2H/opponent context
  - [ ] Dash visibility/driver cues
- [ ] Separate replay-specific oddities from true release blockers.
- [ ] Review SimHub logs for:
  - [ ] Exceptions/errors
  - [ ] Missing properties
  - [ ] Expression faults
  - [ ] Stale dependency/property references

## 6) Documentation and assets

- [ ] Confirm `README.md` renders cleanly on GitHub (headings, links, images, spacing).
- [ ] Confirm `Docs/Quick_Start.md` is current for install and first setup.
- [ ] Confirm `Docs/User_Guide.md` is current for practical usage.
- [ ] Confirm screenshots/assets are cleanly named, stored, and linked.
- [ ] Confirm optional setup items are documented where users actually need them.
- [ ] Finalize release notes text from validated behavior (not draft assumptions).

## 7) GitHub release preparation

- [ ] Verify release artifacts (zip/package contents, naming, expected files).
- [ ] Verify repository landing page presentation (README top section, key links, first impression).
- [ ] Verify Issues/Discussions/templates are in a usable state for incoming feedback.
- [ ] Prepare announcement copy (Discord/community) with:
  - [ ] What is new
  - [ ] How to install/update
  - [ ] Known caveats
  - [ ] Where to report issues

## 8) Final go / no-go gate

- [ ] Reclassify every remaining item as:
  - [ ] **Blocker → stop release**
  - [ ] **Acceptable risk → ship with note**
  - [ ] **Future cleanup → backlog**
- [ ] Download the actual GitHub release package and install/test that exact artifact.
- [ ] Confirm package contents and published docs/release notes match exactly.
- [ ] Explicit go/no-go decision recorded by owner.

## 9) Post-release owner actions

- [ ] Monitor early Issues/Discussions for the first feedback window.
- [ ] Label/triage early bug reports quickly (blocker, hotfix candidate, next release).
- [ ] Capture lessons learned while fresh (what failed, what saved time, what to tighten).
- [ ] Update this checklist when workflow improvements are proven.

---

## First-release lessons to preserve

- [ ] Always run a true clean-install test before publishing.
- [ ] Always re-import dashboards fresh to catch stale property references.
- [ ] Treat replay-only quirks carefully; do not over-classify them as blockers without impact check.
- [ ] Search logs for missing properties/expressions before calling release-ready.
- [ ] Validate the final downloadable GitHub artifact yourself before public announcement.
- [ ] Keep docs and package synchronized so users do not see mixed instructions.
