# WORKFLOW 004D — Windows Controls, Speech and Display Integration

**OWNER REVIEW · Independent development tool · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)**

[First card](../../../Tools/TestDirector/README.md) · [Architecture and controls](../../../Tools/TestDirector/Windows.md) · [Qualification proposal](../../../Tools/TestDirector/Qualification.md) · [Text](../../../Tools/TestDirector/examples/assisted-report.txt) · [JSON](../../../Tools/TestDirector/examples/assisted-results.json)

All four images are actual offline Chromium 151.0.7922.34 captures of Test-Director.html, SHA-256 `fdc94851836dcef93578ac40115b8fceba5e954857ec1e8794336e453b441726`. They use synthetic Strategy data, simulated switches, captions and a controlled clock. No native window, wheel, real speech, private telemetry or Windows runtime is depicted.

## 1 · Choose the four switches

At 1366 × 900 the browser shows the short and long assignments together. Select **Use demo settings**, then **Apply controls**. Native display settings remain disabled in a browser. The input and voice selectors are independent.

![Browser demonstration settings and button assignments](setup.png)

## 2 · Acknowledge the next point

After the synthetic fuel check passes, the instruction advances to the stint assessment. Look for the Acknowledge label, the new cue and disabled PASS and FAIL controls until acknowledgement. Repeat cue reads the current instruction. Retry point opens another attempt.

![Strategy point two with simulated cue and four pairs of actions](driving.png)

## 3 · Stop the clock

At 1024 × 768 HOLD retains the acknowledged point. The four-switch panel now offers RESUME or a separate long END. The fixture waited 45 seconds with no increase in active time. Actual monitor scaling and foreground behaviour still need verification.

![Landscape hold with resume and deliberate end options](hold.png)

## 4 · Review after reopening

The example includes a failed stint attempt followed by a pass, an out-of-range service sample and a missing final crossing. The counts are per point. The three unassigned Monitor records remain unlinked. Reopen the supplied result to inspect control and speech events, original attempts and imported evidence.

![Four completed points with two passes, one failure and one inconclusive](review.png)

## Verification

1. **Compilation** — Cross-compiled the independent x64 Windows GUI executable twice using Roslyn 4.8.0, C# 7.3, .NET Framework 4.8 reference assemblies and WebView2 SDK 1.0.2903.40. Warnings treated as errors. Identical SHA-256 `86fef6c9f863ee563727f4a46b1d4373acffaec755395ef642bb5c09f77bfd5e`. No solution build, Windows execution or PowerShell wrapper test.
2. **Automated logic** — [Original campaigns](../../../Tools/TestDirector/test_offline.py), [evidence](../../../Tools/TestDirector/test_evidence.py) and [assisted workflow](../../../Tools/TestDirector/test_companion.py) passed. The last suite exercises the page with and without an injected WebView2 message fixture. It checks button 32, overlap, bounce, held input, MARK exclusion, explicit re-arm, device loss, cue cancellation, late replies, volume, mute, silent OBSERVE, display requests and v1–v3 portability. No native host execution.
3. **Static and integration** — Verified direct file navigation, downloads, re-import, absent page errors and external requests, development-only scope and exclusion from LaunchPlugin. Property Snapshot list reviewed: yes, RawDebug, FuelStrategy, CarOppH2H and PitPitExit unchanged. No new SimHub properties.
4. **Manual SimHub runtime** — Not performed. No installed DLL, hardware, live collection, speech routing, Windows focus, UKSIM or laptop verification.

To reproduce, use an isolated source checkout with Python Playwright and Chromium available. From Tools/TestDirector run `python3 test_offline.py`, `python3 test_evidence.py` and `python3 test_companion.py --artifacts <temporary-directory>`. The message fixture tests page behaviour only. Keep subsequent native evidence private. Reassess screenshot retention before any future integration.
