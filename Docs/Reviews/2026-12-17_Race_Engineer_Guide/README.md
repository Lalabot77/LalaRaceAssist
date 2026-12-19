# Race Engineer · Guide verification and capture plan

[Canonical team guide](../../Features/Race_Engineer_Guide.md) · [Derived PDF](../../Features/Race_Engineer_Guide.pdf) · [Print styles](../../Features/Race_Engineer_Guide.css) · [#900](https://github.com/Lalabot77/LalaRaceAssist/issues/900) · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)

**TASK 001 · [draft #983](https://github.com/Lalabot77/LalaRaceAssist/pull/983)** covers accepted [#998 at 82e48718](https://github.com/Lalabot77/LalaRaceAssist/commit/82e4871808550c8d37bb229f655bc98813ada845). Branch codex/900-race-engineer-illustrated-guide retains the [pre-revision reconciliation](https://github.com/Lalabot77/LalaRaceAssist/commit/149171a2d57c36719e37692ce7836685c145b8dd). Revert the illustration amendment to return to the [owner review checkpoint](https://github.com/Lalabot77/LalaRaceAssist/commit/1b763fd28fc7fcbf73088433917a97c32930238e). To withdraw the entire draft before integration leave main unchanged. The accepted Engineer package has SHA-256 `6050168a196e16475a12efdaf312127f8bfa2f0154cb9126a60003b27694a347`. This review records static evidence. It grants no deployment or race approval.

### Baseline decisions

- [Package 3](../2026-12-16_Race_Engineer_Package_3/README.md) and [Overview](../2026-12-17_Race_Engineer_Overview/README.md) supply layout references and the cover preview. [Strategy readability](../2026-12-17_Strategy_Readability/README.md) supplies the separate planner example. The [HMI standard](../../Product/HMI_Design_Standard.md), [v0.2](../../Product/Race_Engineer_Technical_Briefing_v0.2.pdf) and [v0.3](../../Product/Race_Engineer_Overview_Technical_Briefing_v0.3.pdf) describe design intent. v0.3 supersedes the Overview only. No future artwork used.
- [Cloud #956](https://github.com/Lalabot77/LalaRaceAssist/tree/5575937347bf88490e4b579d8d591f9fbec125e7/Docs/Reviews/2026-12-17_Race_Engineer_Cloud) and [dependent #968](https://github.com/Lalabot77/LalaRaceAssist/tree/6bf6f0da8a0db309f7eabd094b1be53124f97705/Docs/Reviews/2026-12-17_Race_Engineer_Cloud_2) supply research, missing evidence and known limitations. Candidate runs supply no new accepted screenshots. Revisit interruptions, storage, identity, lane state, temperatures, signed comparisons, incident labels, schedule caption, preview cancellation and resource case after acceptance. #918 and #925 are research. The adjacent #957 work does not resolve #929 for Engineer.
- One operational source replaces the stale instruction in User Guide to look for What If on Race Plan. Keep [engineering contracts](../../Subsystems/Race_Engineer.md) and [Dash Studio maintenance](../../Features/Race_Engineer_Dash_Studio.md) separate. The roster, practice date, **80 L / 100 s** example and radio script are teaching choices. They establish no event settings or recommended race strategy.

### Checks against implementation

|Guide area|Evidence at the baseline|Important boundary|
|---|---|---|
|Setup, station and role|LaunchPluginCombinedSettingsControl.xaml.cs, GlobalSettingsView.xaml, LalaLaunch.cs, EngineerContext.cs|Team key, verified role, freshness loss, tracking and shared traffic enablement|
|Planner, roster and schedule|FuelCalculatorView.xaml, FuelCalcs.EngineerBasis, EngineerView.xaml, EngineerPlanView.cs, EngineerPlan.cs|One-time copy, dedicated reserve, absence overlap, row overrides, detached originals, final exit versus addition|
|What If and following|EngineerTrial.cs, EngineerPlanView.cs|Locked run count, stale preview, entry/exit anchors, fixed services, no remaining-race solution|
|History, competitors and recovery|EngineerHistory.cs, EngineerCompetitors.cs, EngineerSession.cs, EngineerView.xaml.cs|Incomplete coverage, trip and seat separation, cautious comparison ranges, replay and storage|
|Fuel and local service|LalaLaunch.CaptureEngineerInputs, EngineerOperations.cs, EngineerView.xaml.cs|Measured zero, missing progress, report time, timing-line disagreement, assumed exit, capacity, reserve and repair|
|Screens and alerts|EngineerDisplay.cs, EngineerOverview.cs, packed root and child definitions, [navigation map](../2026-12-17_Race_Engineer_Overview/Navigation.md)|16 user surfaces plus the shared foreground. Confirm RETURN cancels, Traffic shortcut lacks cancellation, popup dismisses locally, H2H entry requires driving.|

Checked the arithmetic independently. The 34-run schedule has 850 laps, one 63.5 s and 32 × 62.5 s stops, totalling 87,063.5 s. A 23-lap second run changes the schedule by −203 s. A 41 L exit after arriving with 5 L adds 36 L and permits 12 laps. The report, burn-only and prefilled touch examples yield 33.44, 31.84 and 39.425 L. These are arithmetic checks, not runtime observations.

The partial final run removes 1,300 s driving and 19.5 s refuelling. It ends at 85,744 s, 656 s short. At 3.15 L/lap twelve laps from 41 L leave 3.20 L. The service diagram separates core time (18 / 20 / 38 s), live box overhead (1 s), normalised lane time (25 s) and exit allowance (2 s). See EngineerPlan, EngineerOperations, LalaLaunch.CaptureEngineerInputs and PitServiceTimeModel.

### Scope and evidence

- [CORE 013](../../Internal/Programme_Consolidation_012/16_Desktop_Acceptance_013.md) supplies directed replay evidence. Retain traffic obstruction, incomplete coverage, role and rank caveats. The paired G result for leaving Confirm via WIDGETS does not apply to main. Confirm → RETURN dispatches Cancel. The gallery shortcut dispatches no Cancel.
- [CORE 014](../../Internal/CORE_Task_014_Laptop_Verification.md) closed laptop activity. [CORE 015](../../Internal/Programme_Consolidation_012/17_Acceptance_015.md) preserves historical assignments, transferred R05 results and failed Safety-A. Continue desktop only when authorised. No new runtime evidence, production approval or changed policy.
- Pages 3–15 cover roles, setup and the fixed rota. Pages 16–19 distinguish coverage, stint and rival evidence. Pages 20–28 cover the page map, alert priority, traffic and HMI. Pages 29–38 cover fuel, service and a printable handover. Pages 39–44 cover recovery, storage, status and a printable rehearsal. The proposed automatic full draft and burn are outside this change.
- **Illustration review.** The cover retains the Dash Studio preview and the offline planner shows a separate example. The 14 SVG diagrams remain. The 24 [training mock-ups](../../Features/Race_Engineer/Training/overview.png) replace masked or sparse screens and add detail views. They follow the accepted dashboard definitions and plugin XAML. The fictional Harbour Racing exercise uses GT3 #77. The panels illustrate specific moments, including rank loss and missing fuel. No masked information was recovered.
- **Limits.** Roboto and condensed Liberation Sans approximate the dashboard typography where proprietary fonts are unavailable. Crops, spacing and dynamic widget positions are illustrative. No new captures are needed for this review. The optional campaign below would test actual behaviour separately. Keep both issues open for owner review and exclude private evidence from releases.

### Verification levels

1. **Compilation — NOT APPLICABLE.** Documentation change only. No Windows or WPF build.
2. **Automated logic — NOT APPLICABLE.** No runtime logic changed or executed.
3. **Static and documentation integration — PASS.** Dashboard ZIP integrity and Python dashboard audit passed. Compared 17 root IDs and 71 button records with the navigation table, including multi-action routes. Checked local links, heading targets, 42 contents destinations, 102 PDF bookmarks and 152 link annotations. All 44 pages rendered identically on regeneration. PowerShell package checks from the earlier review were not rerun. No change to the accepted package. External links require repository access.
4. **Manual SimHub runtime — NOT RUN.** No installed integration, WPF host, connected simulator, new replay or tablet test. Reused evidence predates this task.

Property Snapshot list reviewed: yes, with reason. `LalaLaunch.ResolvePropertySnapshotGroup` routes RE.* to CarOppH2H. No properties, commands, profiles, learning, packages or inventory changed.

### Desktop capture order for a separately authorised campaign

Record the installed plugin commit and package hash, SimHub version, renderer, resolution, scaling and role. Use a backed-up rehearsal configuration. Review settings, plans and event files before and after testing. Preserve legitimate changes. Use private snapshots around transitions. **CarOppH2H** covers Engineer. Add **FuelStrategy**, **PitPitExit**, **LeagueClass**, **MessageSystem** or **RawDebug** only as needed. Retain useful car information, positions, timing, pace and fuel. Substitute fictional names. Keep raw recordings, snapshots, identifiers, credentials, private notes, browser addresses, QR codes and paths out of Git. Inspect metadata and remove unnecessary masks only from approved originals.

|Priority and window|Capture together|Success or limitation to record|
|---|---|---|
|1 · Before connecting|Plugin top tabs, all three settings, dashboard tile, windowed and landscape tablet|Paired versions, navigation, readable labels and four corner taps. Hide access details.|
|1 · Offline rehearsal|Main manual inputs, Engineer snapshot expanded, roster and absence, UPDATE ROW, save, 23-lap trial, 41 L last exit, load original|Confirm the exercise rows and labels. Use a separate test plan folder.|
|1 · Pre-green to lap 4, then first two stops|Following, locked current, Race Plan, Race, actual entry, pending loss, exit and drift|Compare against the original. Capture the full-tank caption with a partial selection. Include a late-join control and avoid filling missed history.|
|1 · Spotter from a clean crossing through 20 minutes|Fuel, Confirm, keyboard source and age before/after Apply, burn-only across a lap, RETURN, separate WIDGETS trial|Record progress and litres privately at opening and Apply. Verify distance debit, age, expiry and the cancellation limitation.|
|1 · Two minutes before entry through two clean laps after exit|Pit, Adjust, automatic page and dismissal, seat swap, History and Driver Rotation|Record zero, MAX, partial addition, service time, new driver and report. Include a no-fuel visit. Capture ASSUME FULL only if genuinely eligible.|
|2 · Stable class running, rank loss and recovery|Our Car, Ahead, Behind, populated Class and Competitors, physical wide page, both scales, camera switch, League Class comparison|Check leader, driver changes, stale names, gap rounding and signs, hidden ranks, close bars and recovered identity. Include two comparable rival runs for stop estimates.|
|2 · Driving then spectating|All three H2H modes, then role change, plus Stint after three clean laps|Verify driving-only eligibility, widget resources and missing-reference states.|
|2 · Changing surface and busy radio|Weather, both headers, ten/five-minute notices, box versus fuel versus approach, acknowledgment|Confirm units, alert order and card cues. Use a labelled synthetic case for sub-zero data if no replay exists.|
|2 · Pause over two seconds, resume, seek and rollover|Loss and return of progress, rank and fuel. Separate safe offline recovery fixture|Document actual blanking, no assumed pause state, current storage messages and isolation. Never damage live saves. Repeat on any newly accepted candidate separately.|

Retain the original review links while the guide uses them. Review retention again before merge. Do not bundle review material into a release.

### Regenerate the PDF

Run from the checkout root with Pandoc 3.1.11.1, WeasyPrint 66.0, Noto Sans and DejaVu Sans. Update the footer revision in the stylesheet when the documented baseline changes. Only the Markdown holds the procedures. The HTML step drops unused default styles and the PDF self-link and resolves three external documentation links. Keep intermediates outside the repository.

```sh
cd Docs/Features
tmp=$(mktemp -d)
pandoc -f gfm -t html5 --section-divs --standalone -M lang=en \
  -M pagetitle="Race Engineer | Daytona 24 hours • Team field guide" \
  --css Race_Engineer_Guide.css --wrap=none Race_Engineer_Guide.md |
  sed -e '/<style>/,/<\/style>/d' \
      -e 's|href="../Quick_Start.md"|href="https://github.com/Lalabot77/LalaRaceAssist/blob/main/Docs/Quick_Start.md"|' \
      -e 's|href="Strategy_System.md"|href="https://github.com/Lalabot77/LalaRaceAssist/blob/main/Docs/Features/Strategy_System.md"|' \
      -e 's|href="../Internal/Programme_Consolidation_012/17_Acceptance_015.md"|href="https://github.com/Lalabot77/LalaRaceAssist/blob/82e4871808550c8d37bb229f655bc98813ada845/Docs/Internal/Programme_Consolidation_012/17_Acceptance_015.md"|' \
      -e 's| · <a href="Race_Engineer_Guide.pdf">Printable field guide</a>||' > "$tmp/book.html"
python3 -m weasyprint --base-url "$PWD/" "$tmp/book.html" Race_Engineer_Guide.pdf
pdfinfo Race_Engineer_Guide.pdf
pdftoppm -scale-to 900 -png Race_Engineer_Guide.pdf "$tmp/page"
```

Inspect every page for overflow, displaced arrows and links. Expect one A4 page per primary heading including the cover, currently 44. Confirm contents destinations after edits. For the unchanged dashboard run `python3 Tools/Audit-Dashboard.py 'Dash Files/Lala-Race Engineer.simhubdash'` and `pwsh -NoProfile -File Tools/Test-EngineerDashboard.ps1` from the checkout root.
