# CORE 025A — Replay Authority and Recovery Qualification

Internal offline evidence for [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8081722359). OWNER REVIEW. All production holds remain. No runtime, deployment or acceptance.

**Result.** The disconnect path withdrew availability. With a synthetic first valid Live callback and retained Replay, the command gate stayed closed and ENGINEER used transient history. In the opposite synthetic conflict the gate opened and a real local event file was written inside the sandbox. Neither conflict on a valid callback has been demonstrated on the host. Two ENGINEER recovery failures on accepted main were reproducible independently of transport conflict. The held ENGINEER revisions protected both.

## Reproduce

Use a disposable checkout with Python 3, Git supporting `--no-lazy-fetch` and a stable .NET 8 SDK including its reference pack and Newtonsoft.Json. Run from the repository root. Full commit pins in [test.py](test.py) identify the specimens even if a PR moves. If objects are missing, provision them before going offline, for example in Bash with `git fetch --no-tags origin $(python3 -B Tools/Replay025/test.py --refs)` in the disposable checkout. The runner never fetches, switches branches, restores packages or reads a recording.

```sh
python3 -B Tools/Replay025/test.py
# Optional subset
python3 -B Tools/Replay025/test.py main 995 1014
```

Each process uses one source tree. A missing anchor, unexpected candidate boundary, compilation error, failed assertion or unexpected CSV fails the run. A passing characterization **includes** reproduced defects. Counts include repeated controls.

| Source | Pin | Checks | v2 rows | Distinct coverage |
|---|---|---:|---:|---|
| accepted main | a0c7a370 | 204 | 3 | Baseline recovery, CORE 020–022, authority and audio |
| #956 | 24f3e4af | 238 | 3 | ENGINEER gap, service and publication protections |
| #968 | 46c822d5 | 238 | 3 | Same protections on display candidate |
| #1014 | 9e146a31 | 239 | 3 | Also rejects sample-only publication |
| #971 | 6823dcd1 | 207 | 2 | Summary green and finish agreement |
| #995 | c2ba541e | 227 | 2 | Also pre-exit measurement discard and rearm |
| #996 | 53136cfe | 230 | 2 | Also completed box only |
| #1020 | 20f7687c | 204 | 3 | CORE 024A shared driver gate only |
| #1022 | e536e2df | 206 | 3 | STRATEGY 020A guidance withdrawal request on replay edge |

Linux Cloud, Python 3.12.14, Git 2.56.1, SDK 8.0.428, .NET 8.0.34, Roslyn C# 7.3. All nine compiled. Each emitted CS1701 for SDK Newtonsoft.Json referencing System.Runtime 6 resolved against 8. Unused harness field warnings 0169/0414/0649 suppressed. **1,993 checks and 24 independently parsed 30-column Summary rows** per full run. Separate main controls passed CORE 020 (80), 021 (31) and 022 (12 sealed v2 rows). Those used temporary Linux compiler/host substitutions in the existing Windows runners, excluding the historical comparison and private inputs. They are outside the count above.

## Common read-only evidence for qualification

Record ordered observations with a monotonic time, source, availability, raw value/type or fault, last change and observation age. Keep these dimensions separate.

* Native transport and independently sampled GameManager mode, status presence, recording identity, position, pause and discontinuity. Distinguish Live, Replay, Record, transitioning, absent and faulted. A request, returned setter or visible window alone proves no transition.
* Callback presence and age, GameRunning, NewData presence and frame mode, DataCore ReplayMode and IsReplay, simulator IsReplayPlaying, session time and time since last advancement. Keep absence separate from false, unchanged data separate from silence and an explicit pause separate from both.
* Session/subsession, generation, event, team/entry, player, active/local drivers, observer and camera, lane and box evidence. Capture fuel eligibility, command epoch, publication sequence, record key, Follow revision and visit outcome at each boundary. A transport observation never grants any of these authorities.

[Host](Host.cs.txt) supplies immutable input rows and a monotonic test clock. Missing callbacks advance only that clock. Manager, frame-mode, file, position and pause labels describe the scenario and are deliberately invisible to the existing readers. A manager fault label tests isolation. A thrown property read tests actual exception handling. No new resolver or dependency on Development Tools.

The runner compiles pinned context, authority, ENGINEER logic and store, pit observation, fuel measurement, Lite, debrief and Summary sources. It checks DataUpdate source order and extracts the relevant LalaLaunch methods and dispatch fragments, including the disconnect path, snapshot edge, learning, audio test and candidate guards. The host supplies stable car/track and race inputs, token validity, lane, speed, stall, pit phases and timer values. It explicitly invokes publication on either side of a recovery, bypassing scheduling. Summary start/green and finish are driven separately with the production reader expression. JSON and CSV use real serializers in temporary directories. Profile saves, audio, snapshot and guidance calls end at counters. Command stages use inert delegates. No full plugin, dashboard, traffic feed, MAX actuator, playback controller or combined candidate build is exercised.

## What the sequences establish

[002F](https://github.com/Lalabot77/LalaRaceAssist/blob/7c67e568d72cdb760f87e307ce1d2bc10ff927ad/Tools/LalaDevelopmentTools/Qualification_002F.md) and [002G](https://github.com/Lalabot77/LalaRaceAssist/blob/3045374729fd0f142129be62b5b764aa5dc7c933/Tools/LalaDevelopmentTools/Qualification_002G.md) recorded 263/50/10 and 350/20/10 idle/playing/returned samples. The last positions were 1,521 and 602. Retention was still present 4.678 s and approximately 5.122 s after native Live respectively, with no frame and absent status. These are lower bounds. [Cases](Cases.cs.txt) and [Recovery](Recovery.cs.txt) preserve the order and counts. Callback delivery, clocks, role, raw flags and every later valid frame are synthetic. The sampling counts are neither callback counts measured on the host nor a timeout recommendation.

| Input with matching team driver unless stated | ENGINEER and commands | Snapshot and Shift Assist test with mute enabled |
|---|---|---|
| Disconnect or no NewData | Unbound, unavailable, commands closed. Fuel continuity dropped. | Live snapshot withdrawn. Retained Replay still suppresses an idle test. Blank idle permits it. |
| First valid Live, ReplayMode still Replay, IsReplay false | Fresh **replay** generation, transient history, no command. Team can publish. | No new mode edge from prior Replay. Test suppressed. |
| Later clear to Live | New Live generation and command eligibility. Storage load and qualified publication remain separate. | One forced refresh, interrupted fuel then outside seed. Audio test allowed. First callback already clear takes the edge immediately. |
| Actual Replay label, all consumed values Live, simulator false | **False Live** opens the guarded stage and creates cold-readable live JSON. Later correction leaves those bytes intact. | No replay indication. Test eligible. No real command or sound was sent. |
| IsReplay true alone or against text Live | Replay, no command | Snapshot false, test eligible |
| Simulator playback true with host Live | Host identity stays Live, command veto | Snapshot true, test suppressed |
| ReplayMode read throws, simulator true | Source error, no command | Snapshot catch returns false. Audio independently reads simulator and suppresses. |
| Missing both host values, or text Live alone | Unbound, no command. Recovery must qualify again. | Without simulator evidence, false and test eligible. Missing then restored mode can create two edges. |
| Missing simulator with IsReplay false, or text Record with IsReplay false | Live command gate can open if all other checks pass | False and test eligible. Numeric mode 2 instead forces replay and mute. |

The test action reads properties directly. Disabling replay mute permits the test. Zero volume produced no play and left a previous issued pulse set. An old pulse cannot prove a new play. These are eligibility observations only.

### Recovery, history and authority

* **Reproduced main failures against the recovery requirements.** After 2.1 s without callbacks, getters and Apply withdrew. On resumption the old edit token succeeded after publication. Separately, after explicit short Suspend and same-generation Update the old Team was readable before Publish. Both also reproduced on the non-ENGINEER branches. #956, #968 and #1014 rejected the old token, discarded the draft, ignored an acknowledgement during withdrawal, withheld the old projection and actions, then republished a current alert. #1014's sample-only call could not release the display.
* Unchanged clock with explicit pause remained fresh at 1,999 ms and expired at 2,000 ms. Repeated values with advancing session time remained usable. A pause label alone had no power to block progression. A coherent recording replacement with advancing time was invisible. A small forward skip interrupted fuel while preserving history. Exactly +5 s preserved generation, greater than +5 s, rewind and new session advanced it. Conflicting entry or ambiguous roster failed binding.
* [Visits](Visits.cs.txt) verified camera independence, retained team ownership through relief, disputed lane, observer restrictions and driver return. Stale epochs failed after role change and explicit disconnect. **Separate exposure** — silence blocked dispatch at two seconds, but on otherwise identical fresh resumption the original epoch again passed RunWhileCurrent. This proves gate reuse only. No queued command surviving the gap was demonstrated.
* Correctly classified replay remained memory-only. Reconnection discarded its earlier visit ledger. Matching Live reloaded a partial record without duplicating a driver. An unknown first callback could neither bind nor publish. On recovery a usable command epoch could precede a usable display. Completing the load alone did not publish.

### Measurement, Follow and persistence

* A continuous 2.5 L in 2.5 session seconds yielded 1 L/s and one save request, including with retained Replay throughout a synthetic Live fill. Clearing the flag during service yielded zero completions and zero saves. Profile locks, first usable fill, the 0.5 s boundary, frozen-time fuel movement, watermark retention on seek and witnessed grid restart have positive and negative controls.
* **Different clocks produce different outcomes.** With 2,100 ms between delivered callbacks but only +125 ms session time, CORE 022 completed the short 0.5 L measurement. The full fill also completed and requested one save. Delivering a frozen callback at expiry or an explicit no-frame callback yielded zero completions and saves. Held ENGINEER marked all three interrupted and detached Follow. Silence could include a legitimate pause. This divergence alone proves neither erroneous litres nor profile damage.
* On held ENGINEER, two distinct visits advanced once each. Duplicate terminals and repeated exit added nothing. Measured zero, drive-through, observer-only box and substitution could not assume completion. Lost approach, loss after box before exit, player loss, replay edge, freeze, disconnect and silent interruption never reconstructed a missing lane duration or decision. Already witnessed uplift survived in the old ledger. Old trial and stale revision submissions failed. Partial reconciliation preserved the original and measured fuel. No automatic Follow restoration. Keep DATA GAP and explicit reconciliation requirements from [003G](https://github.com/Lalabot77/LalaRaceAssist/blob/9e146a314220bbd2e31d9b161409b8d6690f64d4/Docs/Reviews/2026-12-24_Race_Engineer_003G/README.md#recommendation-only--003h). No claim of implementing the proposed UI.
* #995 and #996 discarded armed timers, pending Lite and debrief data before exit on clock/lap regression, mode-only edge, unusable token or disconnect. Late in-lane recovery stayed disarmed. A new outside approach produced one consumable candidate. #996 counted zero interrupted and one subsequent completed box. Summary reads IsReplay separately. All revisions emitted one row each for stable Replay and missing IsReplay (defaults false). Only #971/#995/#996 rejected a changed finish flag. Duplicate finish calls added no rows. This does not establish that missing flags identify Live.

Three consecutive full runs produced byte-identical console output. Each version runs independently. Combining branches still requires integration verification.

## Disposition and next evidence

1. Retain the existing ENGINEER recovery work under #932/#899. Preserve #992 and #919 discontinuity work and the #995 pre-exit boundary. Keep #1020 and #1022 held. Do not duplicate the ENGINEER fix on main. If delayed command work can span a stale interval, the smallest additional safeguard to qualify is retiring the old command epoch on expiry before accepting a fresh same-identity frame. Verify cancellation and legitimate fresh requests separately.
2. No general production replay change is justified yet. If a supported, current GameManager observation confirms active Replay while host flags say Live on usable frames, first qualify a narrow veto on live side effects at existing command and storage boundaries. Never promote manager Live to driver, service, learning or persistence authority. Unknown, conflicting or faulting observations cannot clear existing vetoes. Keep local simulator playback separate. No extra detector, timeout-based Live inference, blanket learning reset or shared production service.
3. **Windows gate.** On separately authorised revisions, build the full release target against supported SimHub/WPF references, rerun native regressions and candidate-specific suites, then verify actual DataUpdate order, lifecycle routing, queued command cancellation, Summary persistence, settings and 250 ms publication. Confirm production loads independently of Development Tools.
4. **One coordinated observation plan.** Reuse 002F/G. During the next already authorised WORKFLOW 002H/002I pass correlate native/manager transitions, status and UI separately with read availability, timestamps, position and pause. Where present in that pass capture play, pause above and below two seconds, resume, seek and replacement. Sample idle test eligibility without inferring actual sound from a pulse. Keep absent callbacks distinct from no-frame callbacks. Avoid another standalone playback or setter campaign.
5. **Connected gate #903.** On a separately allocated simulator pass align last good, first lost, first resumed, first valid, property-clear, first qualified publication and following steady frames. Record both age clocks and the evidence dimensions above before and after each. Include team relief in lane, simulator-only playback, a service spanning recovery and a fresh subsequent visit where safely available. Correlate gated intent without sending test commands, history/file changes, rates and measured litres, visit IDs, revision, guidance and audio. Require no stale action, false live write, invented timing or automatic reattachment. If no conflict or callback gap occurs, leave its runtime gate open. Share one timestamped trace across CORE, STRATEGY and ENGINEER.

No project, runtime property, dashboard, public documentation or changelog changes. Rollback is to close the isolated draft and retain its evidence.
