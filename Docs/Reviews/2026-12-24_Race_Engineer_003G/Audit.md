# UKSIM · 003G test record

[Screen index](README.md) · [Desktop touch log](Touches.csv) · [Property comparison](Catalogue.md) · [003F controls](../2026-12-23_Race_Engineer_003F/README.md)

## Four independent results

1. **Compilation passed.** Visual Studio MSBuild 17.14.60, LaunchPlugin.sln Release Any CPU, .NET Framework 4.8 and C# 7.3. Incremental build in the independent worktree reused the reviewed DLL, zero errors and warnings. No C# changes.
2. **Automated logic passed within scope.** Test-Engineer.ps1 covered 822 Engineer checks, 48 simulated Rejoin cases, 240 existing driver H2H guards, 23 Driver/Strategy expressions, 17 display checks and message masks. Test-Engineer003F.py exercised 256 JS sites and 199 assertions including finite geometry with insufficient data. Neither synthetic testing nor an idle property establishes real subject identity.
3. **Static and integration passed within Engineer scope.** Test-EngineerDashboard.ps1 checked 18 screens, 795 root items and 20 widgets. 492 RE references, 610 NCalc expressions and 20 local actions checked. Only EngineerTrend.djson differs across the 32 payloads. Eight editable two-pixel rectangles replace eight pairs of steps. Each spans 60 design units horizontally, rotated around its midpoint by atan2(dy,60), length hypot(60,dy). Adjacent slots must both exist. Original gain, reset, signs, masks, fonts, SVG and navigation survive. 74 source overlaps remain in the checklist. Carry forward the six #942 Driver cases and six non-Engineer contract errors recorded in 003F. Those wider suites were not repeated here.
4. **Licensed runtime partial.** SimHub 9.13.11, iRacing selected, Live waiting for data. Host logged creation and initialisation of LaunchPlugin.LalaLaunch and showed v1.1 Loaded. Idle Strategy lap-time validation was informational. Native editor, WPF pointer routes, private complete catalogue, native export and isolated reimport exercised. The corrected preview run showed no matching formula errors. No confirmed operator for the stop window, so no replay, active export, Snapshot capture, connection, device input or real service. No presented-frame timing claim.

## What the Rejoin retest proves

Compare the [003E blocked input](../2026-12-23_Race_Engineer_003E/warningHit.jpg) and [003E intervention](../2026-12-23_Race_Engineer_003E/probeHit.jpg) with [paired DEV](Dev.jpg) → [Behind](DevBehind.jpg). In 800 × 534 WPF, repeated taps near (149,430) reached Behind with the gate off. On the disposable copy the same location remained on [masked Overview](GateTap.jpg). The old failure serves as the historical control. No downgrade of the installed plugin was required.

**Fixture.** The temporary copy substituted inputs in the single parent decision. The original child retained its own bindings, hence IGNITION OFF with idle data. The small TEST label shows the second modulo 120 and outer decision. A synthetic counter changes at 40 and at rollover. The original changed(20000,...) remains in the decision. No input invoked the shared MsgCx action. The counter drives the test only. The copy has no command actions. PREVIEW's other role values remain illustrative.

|Second and evidence|Observed result|Limit|
|---|---|---|
|[0](Code50.jpg) → [7](Code50Behind.jpg)|Code 50 and Driving true. Behind opened.|The counter also resets at zero. This frame alone cannot isolate the threshold.|
|[32](Detail51.jpg) → [38](Suppress.jpg)|Code 51 was still OFF at 32, ON on returning to Overview by 38.|Unexpected delay relative to rollover. Check whether short-circuit evaluation first sees the changed counter after the reason becomes eligible. No exact onset claim.|
|[44](SuppressPit.jpg) → [51](SuppressReturn.jpg) → [59](SuppressBehind.jpg) → [66](Expiry.jpg)|After the input at 40, Pit, RETURN and Behind worked. Mask returned over Behind by 66.|Consistent with suppression across screen changes. Bracket only, no exact 20 s measurement.|
|[73](Gate.jpg) → [78](GateTap.jpg) → [85](GateDisabled.jpg) → [90](GateObserver.jpg)|Behind stayed covered, then opened with enablement off. Driving false kept the detail clear.|Synthetic state changes. Test a direct driving-to-observer transition and a real mapped cancellation separately.|
|[Gallery route](Outside.jpg) → [inside](GalleryTap.jpg) → [clear](GalleryOff.jpg)|At y505 below the shield, WIDGETS worked. A tap at (295,332) stayed masked, then returned home when clear.|No claim for untested edges, rapid pulses or hardware.|
|[Automatic](Auto.jpg) · [covered tap](AutoTap.jpg)|Forced pit overlay from 100 to 119 showed the child. It cleared at rollover.|Action stripping prevents proof of hidden service dispatch. Verify real visit, dismissal, inactive controls and simultaneous higher messages.|

**Priority before recovery work.** Repeat exact 50/51 transitions with a stable cancellation counter, then cancel while continuously eligible and measure actual clear/reappear timestamps across pages. Exercise the remaining [source intersections](Touches.csv) with action counters and priority messages. Block acceptance if inactive interception, active leakage, early dismissal or unexpected restart is reproduced. Investigate only the outer visibility input and sampling order first. Do not add a second timer or dispatcher. Test first presented frames for navigation, both fuel exits and automatic pit before declaring them accepted.

## Identities and retention

Branch codex/904-race-engineer-003a-review, draft #1014 HOLD. Main f32564950c124cf0f3991f567d3dce7843625754. Parent b28ebbea96f911c02790017ddc6f145694ebe5c5. Engineer publication source 47ea4d1d772effb01a89716bc4f0808dd46c696f. Cosmetic change 1af8dce537d240cf81d766eb7d252ceab1a8162d. Retain #956 at 24f3e4afa54f6ecec7eda64531517e2d3df04393 and #968 at 46c822d552b8cf98435c49c92ca9419244d6be71 independently on HOLD. #985 is historical.

|SHA-256 subject|Digest|
|---|---|
|003F DLL 1.1.0.0, Release output and retained installed DLL|3c8f809fb5e8b79c15c1bcd7dec1503be222c5972f3f178d0a1ae24e7a406216|
|Prior DLL, private protected copy|12a6a9b4790daaca08aded688182ef31a2d080e380fe7b5c2990e16125904b45|
|003F dashboard|0fee76d7d8ee9471393e5d7953e84f510382b77e8b9d119de3f6e6ae885772ef|
|003G repository dashboard, v0.1.0 source identity|096bb0fa6b946ea66853847ab5a5cf8749c75a76dbcd527f16d70eb3ac9cc3d9|
|DashRejoinWidget.djson|529d9f87a117c9964f836c3629cb542db1dc0be23d04e538ca4bbae24dcc34cb|
|DEV v0.1.1 review export|1b4d6068f881af86b61b7de3beb29aba3555faf9a5e3c10f9d6d90a83cb9d78f|
|DEV installed root|21b6d20d9c987c0f7f518bba582fdafd60531433599b0b39825d80727bae84d3|
|DEV native export, private container|3897766cc87c4b2021fbaff00f28b4ddfbea58ab2c3bd032607a55af87985cfa|
|Isolated import with changed identity|9b052f0c2312e7ccbb54a45a61aab2aebc59ea1cd84a2f3d539ab27c10c4f6b5|
|PREVIEW v0.1.1 final review export|ad2a5382e1dad589acdf83a9664d45d2955e540b618d9917a9fd94dbb505a467|
|PREVIEW installed root|6f65c02d2373b539ce2f8dfc94d5928efe9e771203b12ff1833eeedae760a741|
|Production Engineer v0.1.0 root unchanged|c2c28792bb0a2035be8dcfe33fb7197e8cc458023f86d67940f592b96ea80540|
|Strategy DEV v0.2.1 root unchanged|84e2e41fa63c6a2952f9bf52db1db87271d3a054f321ab742e78b1bef349e29f|
|Strategy PREVIEW v0.2.1 root unchanged|1b4fd3f117799d31dec1e2b6015bc5a4a57a83f7b463dfc82f967948f7683a67|

The DEV identity and metadata distinguish it from production. All 32 uncompressed DEV files matched the native export despite ZIP container differences. [Import succeeded](Import1.jpg) under a unique root identity, with 32/32 files matching that input. Archived that copy, the gate and the rejected first fixture privately. DEV and PREVIEW each matched 32/32 files on exit. PREVIEW uses constant examples, idle screen visibility and disabled external actions. The first fixture exposed double-minus literal parsing and a numeric missing-value sentinel. Parenthesising negative literals and resolving null defaults in fixture expressions fixed the examples. No change to production bindings. Screens 01–05 and 07 show unaffected first-pass views. H2H and leaderboard show the corrected second pass.

Live final exit logged at 17:52:56 UTC. ReplayGuard self-test passed. No operational pass or worker arming. Zero workers on close. Both Snapshot roots and four files matched. Restored only four changed Dash Studio settings/cache files after private archival and hash checks. Of 40 protected files only the deliberately retained DLL differs. All 84 existing dashboard files matched. Rollback assets are in the independent worktree under bin/003G/protected, with the original LaunchPlugin.dll at its root. Recheck hashes and new owner activity before any future closed-host rollback. Release recorded on #881.
