# Race Engineer · Guide verification and capture plan

[Canonical team guide](../../Features/Race_Engineer_Guide.md) · [Derived PDF](../../Features/Race_Engineer_Guide.pdf) · [Print styles](../../Features/Race_Engineer_Guide.css) · [#900](https://github.com/Lalabot77/LalaRaceAssist/issues/900) · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)

**Documentation only · 17 December 2026.** The branch started at 5d7b9a3 and advanced to [8950204](https://github.com/Lalabot77/LalaRaceAssist/commit/89502046aac9e9455e3cd572bcfbdca781adb497) before committing. The intervening change concerned Race Summary. The accepted Engineer package has SHA-256 `6050168a196e16475a12efdaf312127f8bfa2f0154cb9126a60003b27694a347`. This review records static evidence. It grants no deployment or race approval.

### Baseline decisions

- [Package 3](../2026-12-16_Race_Engineer_Package_3/README.md) and [Overview](../2026-12-17_Race_Engineer_Overview/README.md) supply the approved illustrations. [Strategy readability](../2026-12-17_Strategy_Readability/README.md) supplies the separate planner example. The [HMI standard](../../Product/HMI_Design_Standard.md), [v0.2](../../Product/Race_Engineer_Technical_Briefing_v0.2.pdf) and [v0.3](../../Product/Race_Engineer_Overview_Technical_Briefing_v0.3.pdf) describe design intent. v0.3 supersedes the Overview only. No future artwork used.
- [Cloud #956](https://github.com/Lalabot77/LalaRaceAssist/tree/5575937347bf88490e4b579d8d591f9fbec125e7/Docs/Reviews/2026-12-17_Race_Engineer_Cloud) and [dependent #968](https://github.com/Lalabot77/LalaRaceAssist/tree/6bf6f0da8a0db309f7eabd094b1be53124f97705/Docs/Reviews/2026-12-17_Race_Engineer_Cloud_2) supply research, missing evidence and known limitations. Neither supplies new installed screenshots. Revisit interruptions, storage, identity, lane state, temperatures, signed comparisons, incident labels, schedule caption, preview cancellation and resource case after acceptance. #918 and #925 are research. The adjacent #957 work does not resolve #929 for Engineer.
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

Checked the arithmetic independently. The 34-run schedule has 850 laps, one 63.5 s and 32 × 62.5 s stops, totalling 87,063.5 s. A 23-lap second run changes the schedule by −203 s. A 41 L exit after arriving with 5 L adds 36 L and permits 12 laps. The report, burn-only and prefilled touch examples yield 33.44, 31.84 and 39.45 L. These are arithmetic checks, not runtime observations.

### Verification levels

1. **Compilation — NOT APPLICABLE.** Documentation change only. No Windows or WPF build.
2. **Automated logic — NOT APPLICABLE.** No runtime logic changed or executed.
3. **Static and documentation integration — PASS.** Dashboard ZIP integrity, Python audit and PowerShell package checks passed. Compared 17 root IDs and 71 button records including multi-action routes to the navigation table. Reviewed XAML labels and handlers, local links, heading targets and image metadata. Checked rendered pages, all 28 contents targets, 68 bookmarks, 23 embedded illustrations, 17 pairs of reading markers and 107 PDF link annotations. No filesystem URLs or attachments. External references require normal repository access.
4. **Manual SimHub runtime — NOT RUN.** No installed integration, WPF host, connected simulator, new replay or tablet test. Reused evidence predates this task.

Property Snapshot list reviewed: yes, with reason. `LalaLaunch.ResolvePropertySnapshotGroup` routes RE.* to CarOppH2H. No properties, commands, profiles, learning, packages or inventory changed.

### Laptop capture order

Record the installed plugin commit and package hash, SimHub version, renderer, resolution, scaling and role. Use a backed-up rehearsal configuration. Review settings, plans and event files before and after testing. Preserve legitimate changes. Use private snapshots around transitions. **CarOppH2H** covers Engineer. Add **FuelStrategy**, **PitPitExit**, **LeagueClass**, **MessageSystem** or **RawDebug** only as needed. Keep snapshots, original replays, team names, identifiers, telemetry, private notes, devices, browser addresses, QR codes and paths out of Git. Use consented generic fixtures or irreversibly masked crops, inspect metadata and obtain review before replacing any figure.

|Priority and window|Capture together|Success or limitation to record|
|---|---|---|
|1 · Before connecting|Plugin top tabs, all three settings, dashboard tile, windowed and landscape tablet|Paired versions, navigation, readable labels and four corner taps. Replace HostTrial. Hide access details.|
|1 · Offline rehearsal|Main manual inputs, Engineer snapshot expanded, roster and absence, UPDATE ROW, save, 23-lap trial, 41 L last exit, load original|Confirm the exercise rows and labels. Replace the synthetic WPF sequence and 25-lap summary. Use a separate test plan folder.|
|1 · Pre-green to lap 4, then first two stops|Following, locked current, Race Plan, Race, actual entry, pending loss, exit and drift|Compare against the original. Capture the full-tank caption with a partial selection. Include a late-join control and avoid filling missed history.|
|1 · Spotter from a clean crossing through 20 minutes|Fuel, Confirm, keyboard source and age before/after Apply, burn-only across a lap, RETURN, separate WIDGETS trial|Record progress and litres privately at opening and Apply. Verify distance debit, age, expiry and the cancellation limitation. Replace Confirm.|
|1 · Two minutes before entry through two clean laps after exit|Pit, Adjust, automatic page and dismissal, seat swap, History and Driver Rotation|Record zero, MAX, partial addition, service time, new driver and report. Include a no-fuel visit. Capture ASSUME FULL only if genuinely eligible. Replace Pit and handover.|
|2 · Stable class running, rank loss and recovery|Our Car, Ahead, Behind, populated Class and Competitors, physical wide page, both scales, camera switch, League Class comparison|Check leader, driver changes, stale names, gap rounding and signs, hidden ranks, close bars and recovered identity. Include two comparable rival runs for stop estimates.|
|2 · Driving then spectating|All three H2H modes, then role change, plus Stint after three clean laps|Verify driving-only eligibility, widget resources and missing-reference states. Replace idle or sparse examples.|
|2 · Changing surface and busy radio|Weather, both headers, ten/five-minute notices, box versus fuel versus approach, acknowledgment|Confirm units, alert order and card cues. Use a labelled synthetic case for sub-zero data if no replay exists.|
|2 · Pause over two seconds, resume, seek and rollover|Loss and return of progress, rank and fuel. Separate safe offline recovery fixture|Document actual blanking, no assumed pause state, current storage messages and isolation. Never damage live saves. Repeat on any newly accepted candidate separately.|

Retain the original review links while the guide uses them. Review retention again before merge. Do not bundle review material into a release.

### Regenerate the PDF

Run from the checkout root with Pandoc 3.1.11.1, WeasyPrint 66.0, Noto Sans and DejaVu Sans. Update the footer revision in the stylesheet when the documented baseline changes. Only the Markdown holds the procedures. The HTML step drops unused default styles and the PDF self-link and resolves two external documentation links. Keep intermediates outside the repository.

```sh
cd Docs/Features
tmp=$(mktemp -d)
pandoc -f gfm -t html5 --section-divs --standalone -M lang=en \
  -M pagetitle="Race Engineer | Daytona 24 hours • Team field guide" \
  --css Race_Engineer_Guide.css --wrap=none Race_Engineer_Guide.md |
  sed -e '/<style>/,/<\/style>/d' \
      -e 's|href="../Quick_Start.md"|href="https://github.com/Lalabot77/LalaRaceAssist/blob/main/Docs/Quick_Start.md"|' \
      -e 's|href="Strategy_System.md"|href="https://github.com/Lalabot77/LalaRaceAssist/blob/main/Docs/Features/Strategy_System.md"|' \
      -e 's| · <a href="Race_Engineer_Guide.pdf">Printable field guide</a>||' > "$tmp/book.html"
python3 -m weasyprint --base-url "$PWD/" "$tmp/book.html" Race_Engineer_Guide.pdf
pdfinfo Race_Engineer_Guide.pdf
pdftoppm -scale-to 900 -png Race_Engineer_Guide.pdf "$tmp/page"
```

Inspect every page for overflow, displaced arrows and links. Expect one A4 page per primary heading including the cover, currently 30. Confirm contents destinations after edits. For the unchanged dashboard run `python3 Tools/Audit-Dashboard.py 'Dash Files/Lala-Race Engineer.simhubdash'` and `pwsh -NoProfile -File Tools/Test-EngineerDashboard.ps1` from the checkout root.
