# Lala Race Assist — HMI Design Standard

Version 0.2 · Owner revisions · 23 December 2026

[Illustrated standard](Lala_HMI_Design_Standard.pdf) · [Previous edition](Lala_HMI_Design_Standard_v0.1.pdf)

## 1. Purpose and principles

Project-wide visual and interaction conventions for SimHub dashboards. Race Engineer is the first application. Adoption on other dashboards needs separate scope. This standard conveys neither release approval nor aviation certification.

Use aviation-inspired human-machine interface principles to reduce interpretation time, preserve attention and make abnormal states conspicuous. Driver displays prioritise glance readability; engineer displays may expose richer detail while retaining the same visual language.

- Normal information remains quiet; urgency determines visual prominence.
- Colour carries consistent meaning, supported by labels, symbols and stable placement.
- Distinguish measured values, manual selections, calculated guidance and invalid data.
- Performance comparisons always use our team's perspective.
- Retain motorsport conventions and existing class identification where they do not conflict with alert semantics.
- Prefer reusable visual components and shared styling over dashboard-specific exceptions.

Applies to Driver, Strategy, Race Engineer and overlays as developed or revised. Existing dashboards are not changed by this document. Exact shades and timings are initial defaults requiring visual and runtime validation.

## 2. Colour semantics

| Colour | Initial hex | Meaning |
|---|---|---|
| White | `#FFFFFF` | Actual values; neutral information |
| Grey | `#929CA8` | Labels, references, secondary or unavailable information |
| Green | `#35E879` | Favourable to our team; meaningful satisfactory state |
| Red | `#FF4545` | Unfavourable performance; warning when used as alert background |
| Amber | `#FFC247` | Caution, degraded condition or uncertainty requiring attention |
| Cyan | `#39D9F5` | Manual selection or user-controlled target |
| Violet | `#A99AFF` | Automated target or calculated guidance, labelled AUTO/CALC |
| Magenta | `#F05BEA` | Fastest lap or session-best performance in the relevant scope |

Alert severity overrides normal field styling. Otherwise, use source colour for targets, performance colour for comparisons, and identity colour only within bounded badges. Do not recolour a measured value simply because it is live. Reserve magenta for explicitly labelled best-performance scope; personal best and class/session best must be distinguishable.

## 3. Performance and alerts

Coloured foreground text conveys performance or condition. Filled amber or red alert backgrounds convey attention-demanding caution or warning. A red pace delta is not an urgent alert. Define each delta sign and comparison reference explicitly. For example, a team pace advantage of −0.42 s is green and a team pace loss of +0.68 s is red when the delta is team lap time minus reference lap time.

### Alert style 2

Use a rounded panel, visible border, dedicated symbol area, vertical divider and readable message. The symbol and wording convey meaning independently of colour. Use dark symbols and text on bright warning and caution fills. Give the other levels a restrained dark surface and a high-contrast symbol. Keep text steady during attention cues.

|Level|Symbol and surface|Meaning|
|---|---|---|
|Warning|Octagon containing ! on red|Immediate action|
|Caution|Triangle containing ! on amber|Attention needed soon|
|Advisory|Cyan diamond containing !|Changing conditions|
|Info|Circled lower-case i|Fact or confirmation|
|Note|Page with folded corner|Reminder for reference|

![Five owner-selected alert symbols](../Reviews/2026-12-23_Race_Engineer_003D/01-Selected/Lala-HMI-Alert-Symbols.png)

Race Engineer maps WARNING, CAUTION and TRAFFIC to the first three levels. Info and Note are shared design conventions until a source publishes them. BOX THIS LAP precedes FUEL UPDATE REQUIRED. Both precede traffic. Mask underlying taps across the entire replaced area. Preserve RETURN or DISMISS outside the detail mask. Rejoin Assist retains its own existing artwork, activation and external cancellation path.

### Message behaviour

On Race Engineer overview, priority messages temporarily replace the top information bar. Tap the message to acknowledge/dismiss the overlay and restore the bar. An active underlying warning or caution must remain indicated elsewhere or be retrievable; acknowledgement is not resolution. Prioritise warnings over cautions over advisories. Avoid repeated alerts for an unchanged condition.

## 4. State transitions and attention

Inverse video briefly highlights a meaningful state transition. Once established, show a steady state. Operational context determines whether the state is normal or abnormal. A limiter active in pit lane is expected; active during racing may require attention.

| Behaviour | Initial convention |
|---|---|
| Normal / established state | Steady, unobtrusive |
| Significant transition | Inverse video for 3 seconds |
| New advisory | Temporary emphasis for 5 seconds |
| New caution / warning | Flash attention cue until acknowledged or resolved |
| Acknowledged active alert | Steady severity indication |
| Resolved condition | Restore normal presentation |

Do not flash ordinary telemetry, continuously changing numbers or every minor state update. Keep critical text readable during flashing; prefer flashing a border or background accent rather than hiding the message. Synchronise cues where practical. Flash cadence and alert re-trigger rules require testing; no fixed frequency is approved yet.

Use a steady abnormal indication when the condition persists. A transient inverse-video cue must not replace a persistent caution or warning. Avoid competing simultaneous animations.

## 5. Controls and navigation

Information tiles use restrained backgrounds. Navigable tiles add a consistent chevron or other navigation affordance. Settings controls have clear boundaries, labels and selected-state styling. Cyan indicates manual selection, not merely that a button can be pressed.

### RETURN B and navigation

![RETURN B and alert geometry](../Reviews/2026-12-23_Race_Engineer_003D/01-Selected/RETURN-B-and-Alert-2.png)

Use this illustration for geometry. The five-symbol sheet governs glyph selection.

Overview tiles and top-bar fields open detail views. Use RETURN B at the top right. Place a bent cyan arrow and a white RETURN label inside a cyan outline on a dark rounded surface. Keep a single large hit area. On a 1200 × 800 Engineer page the control occupies 290 × 82 at (905, 6). RETURN goes to Overview except Adjust Pit Plan, which goes to Next Pit Stop. Automatic pit uses × DISMISS for the active visit. Prefer in-page selectors for leaderboard modes and alternative views instead of nested pages. The graphical gallery may select the overview widget and return directly.

Do not rely on tapping arbitrary screen areas to return when those areas contain interactive controls. The active message itself is a dismiss target. Keep hit areas large enough for touch use and separate navigation from actions that modify settings.

## 6. Identity, source and validity

Use explicit LIVE, MANUAL, PLAN, AUTO, CALC or ESTIMATED labels as appropriate to the actual source. An estimate is not measured telemetry. Stale data must be marked stale or suppressed; missing values must not appear as valid zero. Retain the last value only where its age and validity are clear.

Preserve existing iRacing class colours in bounded position/class badges. Retain safety-rating and iRating identifiers and established friend/team markings, but distinguish identity from urgency. A low safety rating is context, not a warning. Use text or icons to identify team membership, lapping status and class, not colour alone.

Class colours illustrated in the PDF are examples, not a replacement for the current mapping. Avoid cyan team highlighting being confused with manual selection: use a labelled team row and neutral or distinct bounded identity styling.

## 7. Implementation and verification

Use this document alongside the [Project Index](../Project_Index.md), [Codex contract](../Internal/CODEX_CONTRACT.txt) and [Dash Integration](../Subsystems/Dashboard_Management/Dash_Integration.md). Do not change subsystem calculations or export semantics merely to achieve a visual style. Reuse existing bindings and components where their meaning is verified. Existing technical colour, timing and severity contracts remain authoritative until explicitly migrated.

### Acceptance checks

- Check normal, favourable, unfavourable, caution and warning states against the palette.
- Verify fastest-lap magenta and automation violet are distinguishable, including on small screens and in dark mode.
- Check that text and icons remain legible without colour, including common colour-vision deficiencies.
- Exercise state changes, acknowledgement, resolution, overlapping alerts and reconnects.
- Verify manual, estimated, stale and unavailable data presentation; no misleading zero values.
- Verify navigation, touch targets and standard return placement on all detail pages.
- Inspect actual SimHub rendering at intended display sizes; check clipping, contrast, flashing and readability.
- Verify existing driver functionality is unaffected by Race Engineer development.

### Reference material and limitations

Aviation-inspired design references for further review: FAA AC 25.1322-1 (Flightcrew Alerting), EASA AMC 25-11 (Electronic Flight Deck Displays), and Bombardier Global-series FCOM EICAS/CAS descriptions. These are inspiration, not normative requirements for this racing product. Specific manufacturer manual passages have not been independently verified for this edition.

Verify palette contrast, violet and magenta separation, transition timing, alert arbitration, acknowledgement and reusable SimHub components. Migration of existing dashboards remains future work.
