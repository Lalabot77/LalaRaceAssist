# WORKFLOW 004DA — END TEST Confirmation and Native Qualification Preparation

**Offline owner review · 1 January 2027 · [#1066](https://github.com/Lalabot77/LalaRaceAssist/pull/1066)**

[Try the prompt](../../../Tools/TestDirector/README.md) · [Controls](../../../Tools/TestDirector/Windows.md) · [Proposed 004DB campaign](../../../Tools/TestDirector/Qualification.md)

This [1024 × 768 capture](confirmation.png) shows the standalone HTML in offline Chromium 151.0.7922.34. A synthetic pit-service retry has 57 seconds left. The question remains open after 90 seconds of simulated time. The unsent 20 s input is still visible. The first assignment confirms and the fourth cancels. A physical request can only be confirmed by a new physical release. The two on-screen choices shown here simulate those releases.

![Amber confirmation prompt above a paused pit-service attempt](confirmation.png)

The [focused regression](../../../Tools/TestDirector/test_confirmation.py) checks cancellation, saved history, speech interruption, neutral and overlapping inputs, device loss and held re-entry. The browser simulation exports SYNTHETIC controls. Injected WebView2 messages exercise the expected WINMM and WINDOWS routes only in memory. They do not provide hardware evidence.

The [004D checkpoint](https://github.com/Lalabot77/LalaRaceAssist/commit/e8fa5b8c6caea4fdc051d732990266f3d3bdcf94) and its [original illustrations](../2026-12-30_Test_Director_004D/README.md) are retained. Use the updated HTML with the companion. The executable hash alone cannot distinguish 004DA from 004D.

| Component | SHA-256 |
|---|---|
| Test-Director.html | `958c29343281735c8a1b49fe2f6616ec1a8b3bf0e87bc45a19995cf66beeafa4` |
| TestDirector.exe | `86fef6c9f863ee563727f4a46b1d4373acffaec755395ef642bb5c09f77bfd5e` |

1. **Compilation** — Independent x64 executable rebuilt with Roslyn 4.8.0, C# 7.3 and .NET Framework 4.8 reference assemblies. Byte-identical to 004D. No production build.
2. **Automated checks** — All four browser suites passed. Run test_offline.py, test_evidence.py, test_companion.py and test_confirmation.py in Tools/TestDirector using Python Playwright and Chromium. The last suite accepts `--artifacts` with a private output directory.
3. **Static and integration** — File-only browser, ledger, exports and v1–v3 reopens checked. Test Director remains outside the production project and packaging. Property Snapshot list reviewed: yes, no export changes.
4. **Manual SimHub runtime** — Not performed. Windows execution, real switches, audio output and focus remain unverified. No connected qualification.
