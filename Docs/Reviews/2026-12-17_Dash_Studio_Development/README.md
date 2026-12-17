# Dash Studio lab · 17 December 2026

[Development standard](../../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md) · [Engineer assessment](Engineer.md) · [Tracking issue](https://github.com/Lalabot77/LalaRaceAssist/issues/933)

All captures below use accepted fbb1ea8 and SimHub 9.13.11 on Windows. Editor images are static examples. The lab is a synthetic fixture in the real WPF renderer, offline. No replay values, timing validation, web or tablet claims. The fixture name DS933 identifies disposable copies. Review retention before merge. Exclude this folder from distribution.

## Reproduce the result

1. Make two 770 × 440 pages with native GoTo buttons and an instance of a 240 × 100 Select widget. Put a Beacon widget on its first page and a label on the second. Cycle it with Next screen. Use the JS and NCalc bindings in the standard.
2. Give the dashboard two extra screens with background and foreground roles. In the unlinked control the rail and header were absent. In both consumer pages assign the background and foreground IDs under Manage screens → Appearance.
3. Change Header.Title once from SHARED 01 to ONE EDIT 02. Save, close, export from More, import the exported package, reopen and test. Both runtime pages show the new heading and rail. The shared definition contains one new literal and two links to each role.

|Image|Expected and observed|
|---|---|
|[Engineer before](Before.jpg)|Existing editor. Blank values and an opaque alert hide the normal preview.|
|[Strategy](Strategy.jpg) · [Driver](Driver.jpg) · [Driver content](WidgetEdit.jpg)|Readable placeholder values, structural locks and embedded pages. These are design examples only.|
|[Pit](PitPopup.jpg) · [Alerts hierarchy](AlertsTree.png) · [H2H](H2H.jpg) · [Vertical](Vertical.jpg)|Child widgets, independent visibility, configured intervals and local page modes. No simulator commands tested.|
|[Unlinked control](LabA.jpg) · [Child selected](LabCycle.jpg)|Runtime overrides EXAMPLE and PREVIEW. Cursor moves. Child switches while Primary remains selected.|
|[Linked before](LinkedEditor.jpg) · [Reopened](Reopened.jpg)|Both editor thumbnails show the same single edit.|
|[Primary](LinkedA.jpg) · [Secondary](LinkedB.jpg)|Runtime heading and background persist after native export and reimport. The moving marker changes position. The title strip is host chrome.|

## Results and limits

VS Release Any CPU build passed with no warnings or errors. The read-only audit passed all nine active repository packages plus the round trip. The existing Engineer structural check passed. The actual host initialised the accepted plugin unelevated. Idle demonstration passed. The laboratory export contained three definitions and 35 distinct fonts in 3,029,275 bytes. No claim of lower CPU, hidden-element suppression, portable fonts, arbitrary parameter scope or identical web behaviour. No production definitions changed. After archiving disposable assets and test-only changes, all 1,993 protected files matched the closed baseline.

```mermaid
flowchart LR
  BG[Shared rail] --> A[Primary]
  BG --> B[Secondary]
  A --> FG[Shared heading]
  B --> FG
  A <--> B
  A --> S[Select widget definition]
  B --> S
  S --> N[Number with Beacon child]
  S --> T[Selected label]
```
