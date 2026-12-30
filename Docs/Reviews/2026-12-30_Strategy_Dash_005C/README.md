# DASH 005C — Race Header Integrity

**OWNER REVIEW · Cloud · v0.5.1 · offline only**

[Illustrated review](Owner-review.pdf) · [Inventory, authority and CORE request](Authority.md) · [Later UKSIM plan](Qualification.md) · [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904) · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)

The previous header could display **-- LAPS LEFT** above a near-24-hour clock in a 26-lap race. It read an unavailable normalized count and treated any declared timer as competition time. The offline pair now shows the declared cap and the current native leader count. In the illustrated case, **19 LAPS** remain to the 26-lap cap. **TIME?** means the second constraint is unconfirmed. The adjacent calculated fuel horizon has a different meaning.

A genuine dual race and a lap race with a ceiling can present identical declarations. This build withholds that clock in both cases. A confirmed time-only event retains its schedule and countdown, including 24 hours. A running countdown reaching zero needs CORE expiry evidence. The overall flag is distinct from player finish. Existing result screens own cooldown. Values withdraw on detected conflict. Independent bindings cannot rule out undetectable stale or split frames. Full dual-limit and revision integrity remain open.

## Editable evidence

* [005C PREVIEW](Lala-Strategy%20005C%20PREVIEW.simhubdash) · fixed examples, navigation only · ID `1a9a761a-27c4-55ed-97ab-0a8da568d856`
* [005C DEV](Lala-Strategy%20005C%20DEV.simhubdash) · **live actions and keys, keep passive** · ID `221ced80-0cb6-57e0-9d3c-8e7f5cfe0d1c`
* [Package SHA-256](SHA256SUMS.txt) · [Editable illustration source](review.py) · [Regression harness](verify.py) · [Synthetic inputs and expectations](verify.cjs)

The ZIPs are native editable definitions prepared offline, without a build generator. The v0.5.1 patch has distinct root folders, filenames, titles, IDs and matching metadata. Screen IDs and instance IDs are retained. Shell version captions reflect the patch. Shelved Pit, AutoPit and report identities deliberately retain their original v0.5.0 captions to preserve those screens exactly. No import or installation. Exclude this directory from production packaging and review evidence retention before merge.

|Offline illustration|What to inspect|
|---|---|
|[01 · Basic](images/01.png)|Four tiles and enlarged Lime Rock comparison|
|[02 · Advanced](images/02.png)|Nine tiles, official count versus calculated projection|
|[03 · Timed and dual](images/03.png)|Sprint, genuine 24 hours and the unresolved second limit|
|[04 · Staging](images/04.png)|Garage, grid, start ready and formation|
|[05 · Finish](images/05.png)|After zero, flag and the existing result surface|
|[06 · Withdrawal](images/06.png)|Missing format, missing counter and lapped player|

All six pages are synthetic ReportLab illustrations. Full views use fixed PREVIEW objects, with the former fault reconstructed from the parent formula. Non-header values are illustrative parent fixtures. The specific clock, count and fuel examples are not a synchronized recorded frame. No SimHub screenshots or personal evidence. The [CORE record](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/Docs/Internal/Racing_DEV_030E.md) is separate supervised evidence from the earlier pair.

## Verification

1. **Compilation** inapplicable. No plugin, project, framework or DLL changes. No Visual Studio MSBuild run.
2. **Automated logic** passed 248 synthetic pair evaluations on actual packaged JS with both mode selectors, all 44 fixed examples matched by screen, Session utility checks, 14 dashboard contract unit tests and the retained suites. Both generations passed 768 phase cases, 799 Main JS sites × three missing/zero sets, 103 field cases, 726 Fuel combinations, 48 detail examples, 21 service steps, 149 Pit expressions with 76 expectations, 100 slot checks and 50 Shift Assist combinations. Shared utility/reserve expressions numbered 213 parent and 214 candidate. The inherited harness checks the 003C example gauge with its own service study and checks the current tank with 004B. Node substitution cannot certify Jint.
3. **Static integration** passed structural and manifest audits. Checked 25 DEV and 29 PREVIEW members, 113 and 180 root screens, 98 and 172 reachable interactive pages respectively. Verified all unchanged member bytes outside root definition and metadata, and semantic equivalence outside the listed texts, identities and version labels. Parent tests cover route reachability, action mapping, widget fidelity, geometry, role links, menu returns and disabled controls. Exact equality preserves these checks. PREVIEW has no actions, scripts, keys or bindings. Roboto Bold fixture maxima measured 199.16 and 156.83 px in 204 px boxes. Native fit remains open. Six PDF pages rendered, images and metadata reviewed. Advisory failures below remain.
4. **Manual SimHub runtime** not performed. No Windows allocation, native import, deployment, replay, connected or device test. The [retained 005B installation](../2026-12-28_Strategy_Dash_005/Completion.md) is unchanged by this task. Its current host contents were not inspected. 005C retention is outstanding.

|Contract audit inputs|Errors|Warnings|Information|Exit|
|---|---:|---:|---:|---:|
|#1038 production only|6|23|16|1|
|#1038 plus 005B|28|26|21|1|
|#1038 plus 005C|28|26|21|1|
|#1046 production only|6|23|16|1|
|#1046 plus 005B|7|26|21|1|
|#1046 plus 005C|7|26|21|1|

No changed finding groups after accounting for package name and generated finding IDs on either baseline. Production retains three #943 Launch actions, two #944 PitExit names and #950 helper version. DEV adds one inherited #943 popup. The #1038 catalogue also lacks 20 #1032 message fields and the #1039 saved Shift Assist Boolean, registered separately and present on #1046. Preserve case and pit-loss warnings. Keep #960 G7, #1016 box time, #1017 Behind, #1035 H2H identity and #1036 Driver settings separate. Retain the [Burn Analysis Exit referral](../2026-12-26_Strategy_Dash_004B/README.md) for FuelRemove1 versus BurnDisplayToggle. No dispatch. #1048 concerns delayed scored laps, #1049 distance and header authority. No duplicate issue, closure or acceptance. #1018 remains shelved and 006 deferred.

Property Snapshot list reviewed: yes, no registration change. ResolvePropertySnapshotGroup assigns session and activity to RawDebug, Race, RaceFinish and RE to CarOppH2H and Fuel to FuelStrategy. Native DataCore reads are external. Internal development changelog only. No production workflow, logs, tooltips, public installation or release changes.

### Reproduce

Use a trusted checkout with Python 3.12, Pillow, Node and the #1032 and #1039 objects available. Run from this directory. For the reference audit run the unmodified Tools/Audit-Dashboard.py in a separate archive of #1046 with these same absolute package paths. The contract checks deliberately return 1. To rebuild illustrations use ReportLab and PyMuPDF.

```sh
python verify.py
python -m unittest discover -s ../../../Tools -p test_dashboard_contracts.py
python ../../../Docs/Internal/VersionManifestAudit.py
python ../../../Tools/Audit-Dashboard.py *.simhubdash
python ../../../Tools/Audit-Dashboard.py --contracts --details
python ../../../Tools/Audit-Dashboard.py --contracts --details ../2026-12-28_Strategy_Dash_005/*.simhubdash
python ../../../Tools/Audit-Dashboard.py --contracts --details *.simhubdash
python review.py
```

### Disposition and rollback

Keep `codex/904-dash-005c-race-header` dependent on [#1038](https://github.com/Lalabot77/LalaRaceAssist/pull/1038) at `f131ae38f27cd1f057ccb516c9a5b3d8ddf0389e`. Roll back by selecting its unchanged [v0.5.0 packages and hashes](../2026-12-28_Strategy_Dash_005/SHA256SUMS.txt). No installed rollback needed. Production main at review was `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. [#1046](https://github.com/Lalabot77/LalaRaceAssist/pull/1046) at `33c99a8b333f0ee0675992e7e2e2e3b6263d436c` is read-only evidence. Keep the worktree, conversation, draft and parent evidence for technical review. No production or operational approval.
