# CORE 026G — Replay Evidence Contract Correction and Offline Qualification

**OWNER REVIEW · Cloud** · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [026F findings](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8151754027) · [Canonical contract](../../Docs/Subsystems/Recovery_Authority.md#replay-source-contract)

Dependent draft on [#1031](https://github.com/Lalabot77/LalaRaceAssist/pull/1031) at `46bf34689c2da194b4609092aa7c7ea63080e713` over #1029 and #1027. Withhold this change to retain that rollback point. Main remains `a0c7a370`. The 026A design and 026B report describe their historical source requirements. This correction changes only replay evidence and the related consumer safeguards. Operational recovery stays disconnected.

## Reproduction and evidence

On the unmodified parent, the 026B Rig with the exact IsReplay dictionary entry removed returned Missing session for both Live/true and Live/false. Replay with either raw value bound replay-2401-2-team. The parent parsed Live through a Boolean converter and required a separate negative flag again in Subject.Check. The default resolver still denies missing evidence. The new capability separates a verified unsupported key from an unexplained dropout. The production constructor supplies no such verification.

|SimHub 9.13.11 owner observation|Conclusion and limit|
|---|---|
|SimHub playback · IsGameReplay false, ReplayMode Replay, raw true|A host replay report vetoes live use regardless of raw playback.|
|iRacing playback · false, Live, true|Independent layers can agree on this combination. Keep the represented event. Block commands and recovery.|
|Offline practice · false, Live, false|Candidate values only. Neither a team Race nor proof of correlated fresh telemetry.|
|After SimHub replay closed · raw true until game loaded|Retained value possible. No assumed post-close mode, no reconnect timer.|

[WORKFLOW 002F](https://github.com/Lalabot77/LalaRaceAssist/blob/5fbb847d65dd649b882cbe75a8a0ee4924a68323/Tools/LalaDevelopmentTools/Qualification_002F.md#L55-L63) also saw IsGameReplay false during Replay. [002G](https://github.com/Lalabot77/LalaRaceAssist/blob/5fbb847d65dd649b882cbe75a8a0ee4924a68323/Tools/LalaDevelopmentTools/Qualification_002G.md#L56) and [002H](https://github.com/Lalabot77/LalaRaceAssist/blob/5fbb847d65dd649b882cbe75a8a0ee4924a68323/Tools/LalaDevelopmentTools/Qualification_002H.md#L36) saw retained DataCore Replay after manager Live. H counted 72 observations. [002IB](https://github.com/Lalabot77/LalaRaceAssist/blob/5fbb847d65dd649b882cbe75a8a0ee4924a68323/Tools/LalaDevelopmentTools/Qualification_002IB.md#L86) saw manager Replay before usable status or frame. The [9.13.2 catalogue](../../Resources/SimHub-property-catalog.json) includes Replay with raw false. These observations concern different runs. No alias, availability guarantee or simultaneous source identity follows.

## Consumer audit

|Path|Effect in this candidate|
|---|---|
|[Context](../../EngineerContext.cs), presentation and team relief|Live requires exact text with explicit legacy clearance or the verified capability. Negative or zero fallback alone no longer binds. Affected RE.Event and RE.Entry clear and RE.Valid falls. Historical positive replay encodings still select replay history. Raw changes alone never select a namespace or increment event generation. Team entry survives relief, while role changes retire the recovery interval.|
|[Driver](../../DriverAuthority.cs) and [commands](../../PitCommandEngine.cs)|Newly represented Live entries without the legacy key cannot grant samples, controls or command tickets, including solo. For ordinary driver frames, unknown raw playback now also refuses commands. Existing replay sample eligibility and existing solo controls remain separate from command permission. Losing live binding can withdraw team samples and controls. Retain #1025 separately for silent expiry of in-flight commands.|
|[Pit observation](../../PitObservation.cs), [fuel and learning](../../LalaLaunch.cs)|Mode-only Live withholds Learn and driver samples. No new learning, actual fuel or pit permission. Existing bound frames keep role, dispute, crossing, interruption and 020–022 rules. Playback alone does not fabricate a service or reclassify an observer.|
|[Engineer](../../EngineerSession.cs)|A mode-only Live frame suspends tracking before indexed reads, opening or writing storage. Unbound frames still suspend. Ordinary host replay remains in memory. Existing live team tracking can continue through simulator playback under its existing gates. No promotion, new storage schema, automatic Follow, checkpoint or service change.|
|[CORE publication](../../RecoveryAuthority.cs) and [admission](../../RecoveryCommit.cs)|Same callback and copied source capability. A mutation, veto, role change or expired clock revokes. Matrix positives require a synthetic complete Transport. Production still omits required clearances. Admission remains irreversible and event-bound. No new reader or writer.|
|Other paths|Snapshot, Shift Assist and Summary use separate existing reads. Their fallback rules do not establish recovery authority. No new host reads, locks, I/O, polling, logs, detector or Development Tools dependency.|

## Offline checks

Run from this checkout with Python 3 and .NET SDK 8. The 026A/C runners need the local #1026 object at `7145d3e1`. Keep generated files disposable.

```sh
python3 -B Tools/Recovery026B/test.py
python3 -B Tools/Recovery026/test.py
python3 -B Tools/Recovery026C/test.py
python3 -B Tools/Test-Driver.py
python3 -B Tools/Snapshot/test_campaign.py
python3 -B Tools/CloudFinish/run.py --engineer
python3 -B Tools/CloudFinish/run.py --allowance
python3 -B Tools/CloudFinish/run.py --pure
python3 -B Tools/CloudFinish/run.py --clock-only
python3 -B Tools/CloudFinish/run.py --revision 46bf3468 --clock-only
```

1. **Compilation.** Linux SDK 8.0.428, isolated C# 7.3. Replay and admission fixtures passed Release compilation with zero warnings and errors. Full Visual Studio MSBuild Release / Any CPU, Windows WPF, .NET Framework 4.8 and installed SimHub references remain unverified.
2. **Automated logic.** [Replay matrix](Replay.cs.txt) passed 12,596 checks across 1,540 combinations and transitions. Two capability states × ten mode inputs × seven legacy inputs × eleven raw inputs. Tests cover absent, malformed, numeric, throwing and conflicting reads, non-support contradicted by a later value, no-frame retention, same-event relief, ticket loss, expiry, no revival and both admission orders. Original 026B passed 512, 026A 850 and 026C 651 including 102 admission checks. The pinned 004A control passed 881 Engineer, 61 restart/process, 64 CarSA, 29 Messaging and 492 property / 20 action checks.
3. **Static and integration.** Audited the paths above, the sole default production constructor, normalized getter, existing callback order and admission boundary. No production profile, storage integration or change to locks. Property Snapshot list reviewed: yes, RE.* remains CarOppH2H. No export or binding added. Driver-facing documentation covers eligibility. No release prepared.
4. **Manual SimHub.** Not run. Owner and WORKFLOW evidence predates this build. No allocation, deployment or merge.

### Regression limits

- Snapshot 19 passed. Driver 21 passed with six known #942 cases. CORE 020 / 021 / 022 passed 80 / 31 / 12 using the [026B Linux compiler adaptation](README.md#four-verification-levels). No historical Windows comparison. Temporary composition of the updated resolver and driver checks with #1025 at `cc3d5190` passed 219 command checks and 241 with the #1020 overlay. No command candidate incorporated.
- CloudFinish passed 53 Engineer checks. A disposable build of [EngineerRegression](../EngineerRegression.cs) passed 186 including store exclusion. Omitted the native binding and recording calls and substituted a throwing guard for the unused non-null Opponents path. One CS0649 on the unused current-rows field. Recheck with the Windows Engineer suite.
- Strategy allowance 36 and pure projection 9 passed. The latter retains the existing zero-allowance DEBUG mismatch note. **Countdown failed 119 of 247** with identical failing assertion lines on #1031. Keep this separate from replay acceptance. The isolated pure and countdown builds each reported eight CS0649 warnings on unset planner fixture fields. Full Windows Test-Strategy.ps1 remains open.

## Minimum later qualification on 9.13.11

1. **Windows, no host first.** Compile against the installed references and verify the exact legacy key contract and both mode types. A missing search result cannot distinguish unsupported, hidden, null, wrong type and fault. Require supported evidence of non-support and safe read semantics before selecting any capability. If unresolved, keep denial. Recheck #1025 integration and the native Driver, Engineer and Strategy suites.
2. **One recorded negative control, roughly 20–30 minutes if authorised.** Reuse the existing Spot recording, native property inspection and WORKFLOW observations. Compare Replay, pause, seek, resume, stop, no-frame and first fresh game. Observe the actual getter types and same-callback normalized mode, DataCore, raw value, manager/status and both ages where available. Existing probe text alone cannot establish CLR type or atomicity. No new recording, controller trial or positive credit.
3. **One separate connected team Race, roughly 45–60 minutes if authorised.** Only proceed when supported sources can address remaining [026E gaps](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8149356709). Include simulator playback entry/exit during host Live, driver relief, indexed team identity and role, camera independence, loss and rejoin. Establish pause, seek, queued restoration and continuity semantics, withdrawal before admission, seed then advancement and permanent rejection of old stamps. Leave unobserved transitions open. No test dispatch, recovery writes or controller use during driving.

Preserve #932, #992, #903 and the [026C Windows storage and Engineer gates](../Recovery026C/README.md#remaining-gates). Any missing correlation remains blocked. No diagnostic architecture is commissioned.
