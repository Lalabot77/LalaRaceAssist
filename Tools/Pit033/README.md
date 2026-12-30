# CORE 033 — Pit Command and Fuel Control Availability Regression Investigation

**OWNER REVIEW · Cloud · offline only** · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [#903](https://github.com/Lalabot77/LalaRaceAssist/issues/903) · [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904)

[Action matrix](Controls.md) · [Synthetic run](Results.txt) · [Reproduction](#reproduction) · [Decision and qualification](#decision-and-qualification)

## Finding

A valid driver can reach AUTO standby and change the displayed fuel source without ever obtaining permission to send. With both server identifiers zero, neither [accepted main](https://github.com/Lalabot77/LalaRaceAssist/tree/a0c7a37041b4a420c2621bf3f466c76e8a8524d4) nor [pinned Racing DEV #1046](https://github.com/Lalabot77/LalaRaceAssist/tree/33c99a8b333f0ee0675992e7e2e2e3b6263d436c) grants a command ticket. The first common restriction entered through [#927](https://github.com/Lalabot77/LalaRaceAssist/pull/927). The driver and replay checks have a safety purpose. Their dependency on positive server identity excludes otherwise matching local competition. The interface gives the driver no clear reason.

The owner reports original Strategy Dash actions reaching the plugin, blocked physical dispatch and zero identifiers with eligibility false in all 30 observations. Zero alone suffices on this build. Other simultaneous vetoes, exact state at each press, target validity, individual touches and simulator changes remain unknown. Fuel delivered during a stop cannot identify who requested it. The earlier online report is unverified and could have a different cause. No private capture was accessed. The synthetic trace below demonstrates a possible path.

| Press with fill enabled, known targets and matching seated solo driver | Zero pair on both specimens | Positive pair with all other gates clear |
|---|---|---|
| Direct PUSH in MAN | Returns to STBY, no request or new warning | Selects PUSH and requests 8 L, remains manual |
| Mode from MAN STBY | AUTO STBY, disarmed, local feedback | Same local transition |
| Direct PUSH, NORMAL, SAVE in unarmed AUTO | Each source sticks locally, armed stays false, previous STBY feedback remains | First valid successful attempt arms, subsequent successful attempts commit the new source |
| Cycle STBY to NORM in AUTO | Failed request falls back to STBY | Successful request arms NORM |
| Request AUTO to OFF | Failure leaves AUTO unchanged | Attempts disable and relinquishes AUTO on transport success, then follows fill truth |
| Same 18 service, custom and tyre invocations | 0 requests at the inert sink | 18 requests, independent of confirmation success |

A second, independent finding concerns [Strategy 005 DEV v0.5.0 #1038](https://github.com/Lalabot77/LalaRaceAssist/pull/1038). Its guarded buttons reject textual Live and Record before registration is reached. The original package used in the report has different expressions. See [dashboard comparison](Controls.md#dashboard-comparison).

## Historical isolation

For the table, all other inputs are favourable. Live and Record have matching SDK evidence where supported. Missing legacy means no `GameData.IsReplay` key. Other columns use explicit false. A ticket means the next permission check passed. No native send is implied.

| Revision | Positive pair | Both zero or only SubSessionID zero | SessionID zero or missing, positive sub | Positive pair with missing legacy and text Live / Record |
|---|---|---|---|---|
| `76d146e5` parent | No ticket mechanism | Built-in, raw and custom all reach the sink at 0/0 | No session gate | No session gate |
| `547a0f95`, main `a0c7a370`, 025C `cc3d5190`, 024D `ff5b0a0b` | Yes | No | Yes | No |
| 030A `34305ec7` | Yes | No | Yes | Yes |
| 030C rule retained at 030E `33c99a8b` | Yes | No | No | Yes |

- [53bbac4](https://github.com/Lalabot77/LalaRaceAssist/commit/53bbac4) required a positive subsession for passive binding. [547a0f9](https://github.com/Lalabot77/LalaRaceAssist/commit/547a0f9) first wired that binding into built-in, raw fuel/tyre and custom dispatch. Missing session means no entry and thus no fresh owner. Local actions moved behind Controls. Solo could still configure with incomplete identity, team could not. [4f8c65b](https://github.com/Lalabot77/LalaRaceAssist/commit/4f8c65b) added simulator playback veto, `33c4f25` tightened delayed checks, `ab148f3` serialized posts and allowed Offline configuration. Preserve these protections. [#927 merge](https://github.com/Lalabot77/LalaRaceAssist/commit/fbb1ea8) brought the gate to main.
- Failure handling already differed by `91cc94a`. [1d9101c](https://github.com/Lalabot77/LalaRaceAssist/commit/1d9101c) removed generic fallback messages to protect specific transport warnings. Later early authority returns can bypass that publisher entirely. There is no evidence of a newly broken original binding.
- [#1024](https://github.com/Lalabot77/LalaRaceAssist/issues/1024) and [025C #1025](https://github.com/Lalabot77/LalaRaceAssist/pull/1025) address stale tickets, manual preparation and staged AUTO edits. At 1,999 ms a ticket exists, at 2,000 it expires. At 2,001 ms with a matching advancing frame main reused the epoch, DEV replaced it. A press captured before expiry cannot use the replacement. Retain these checks.
- 024A `20f7687` introduced one-way MAX. [024B–D #1028](https://github.com/Lalabot77/LalaRaceAssist/pull/1028) combined 025C, exclusive one-way MAX (`ebec61d`), finite numeric guidance (`3346388`) and precision corrections. A previously unsupported apparent zero may now be refused by design. The original toggle is distinct. `e08a3ef` integrated these safeguards into Racing DEV.
- [#1043](https://github.com/Lalabot77/LalaRaceAssist/issues/1043) explains another possible denial with positive IDs. Main cannot classify text Live/Record alone with missing legacy flag. 030A restored classification with corroboration and removed the loose connected solo Controls fallback. At zero sub this **also blocked local configuration**. [030C](https://github.com/Lalabot77/LalaRaceAssist/commit/cde1739) under [#1047](https://github.com/Lalabot77/LalaRaceAssist/issues/1047) restored fresh temporary binding and local configuration for explicit zeros, including team owners, while explicitly requiring **both** IDs positive for dispatch. This newly excludes SessionID zero with positive sub. Missing or negative IDs remain unresolved. 030D/E retained that rule. No attribution to ongoing 030F.
- [026G #1033](https://github.com/Lalabot77/LalaRaceAssist/pull/1033) is a separate recovery candidate outside the pinned ancestry. Its disabled native capability, exact callback, positive durable identity, replay and persistence rules supply no command grant. Do not import its Record veto as a blanket local UI restriction or enable operational recovery.

## Decision and qualification

**Recommend authorising a bounded design and evidence step first.** Treat positive IDs as necessary for durable identity under current policy. They are a poor universal test for purely local choices and insufficient proof of the driver. Retain today's physical gate pending explicit approval of a narrower exception and connected proof.

| Context | Minimum proposed treatment |
|---|---|
| Connected AI competition or solo practice | Permit safe local choices for the verified operator even at explicit zero. Consider single deliberate requests only after independent host and active-seat proof, verified solo context, continuous advancing scope and action checks. Prove the specific session type. A zero pair alone cannot classify AI. Distinguish Offline Testing and preserve its MAX veto. |
| Official online and hosted | Keep the positive path with fresh host, roster and action proof. Capture actual ID and mode types. No inference from the label, network presence or recalled failure. Hold exceptional zero or provisional cases until separately demonstrated. |
| Team | Require exact active local driver, stable indexed entry, team, car and role, plus seat and undisputed service evidence where applicable. Invalidate through relief, rejoin and ambiguity. No zero-ID team exception proposed. |
| Garage, grid, pit lane, box, finish | Fresh matching garage or unknown seating can currently pass CommandGeneration even with Samples false. Separate planning from operational use. Require confirmed control for any expanded send scope. Keep pit/service gates per operation. Confirm garage, grid and post-flag policy before changing existing rights. There is no general finish or stall veto in the ticket. |
| Observer, spectator, unresolved or stale role, playback | Read-only observation where supported. No physical requests, acquisition of AUTO or reuse of an old ticket. No camera substitution. Explicit Offline DATA preference remains local. |

1. **CORE first.** In the existing driver authority and pit handlers distinguish local preference, advisory source, automation and dispatch. Expose an explicit denial reason at action time, plus actual armed state and availability independently of mode. Prefer existing bounded feedback, for example “AUTO standby · no request”, “Session identity unavailable”, “Driver changed”, “Playback active”, “Fuel target unavailable”, “Service active” or “Command busy”. Preserve warning priority. Never describe a send as confirmed without matching telemetry. Keep projected choice distinct from committed AUTO source. Support local disarm even when an MFD OFF request cannot be sent, with the unconfirmed MFD state explicit. Any behaviour or export change requires a separate decision.
2. **Conditional later exception.** If evidence supports it, consider a narrowly scoped manual command permission within DriverAuthority for explicitly zero, verified connected solo sessions. Bind each press to the current driver, player, car, track, host and continuous session generation. Retire on scope loss, stale/frozen time, jump, restart, ID promotion or change, role change, withdrawal, reconnect, pause, conflict or playback. Preserve independent vetoes, original-epoch checks throughout transport and confirmation, numeric validity, precision, service exclusions and exclusivity. No blanket solo fallback, synthetic durable IDs, inferred zero, queued retry, inherited AUTO, automatic restoration or redispatch. Keep AUTO and custom paths outside any new exception until separately qualified. If continuity or simulator ownership cannot be established, explain the denial and remain closed.
3. **Referrals.** DASH #904 should verify the native property types and distinguish disabled, selected, armed, attempted and confirmed states using CORE evidence. STRATEGY should verify operand validity, multi-stop override explanations and the pending in-stall service policy without changing burn maths. ENGINEER should validate seat, team relief and temporary-scope retirement only. Keep its history and recovery independent. No new subsystem or second authority owner.

### Minimum UKSIM evidence

First collect a short **passive**, synchronized interval around one failed press and a matched positive control. Keep raw material private. Record exact DLL and package identity, screen/button, binding receipt and timestamp. Capture raw ID presence, values and types, session number, type, clock, generation and age, driver/roster match, seat, team and spectator evidence, SDK callback and manager mode, pause/status, legacy and both playback flags. Include the actual type/value delivered to dashboard JavaScript. Correlate command eligibility, MFD fill/auto/request, service and stall, target validity, source, mode, internal armed state where observable, rejection log, command feedback and any MFD change. A per-lap sample cannot establish the instant of a press. If absent, request only a bounded diagnostic trace in a later authorised build.

Keep the earlier online case separate until build, session type, positive/zero/missing IDs and press-level evidence exist. Open questions include whether all host checks cleared simultaneously, which targets were valid, actual native button routing, whether provisional IDs stabilize, and whether a continuous zero scope can reliably distinguish successive sessions.

**Proposed Windows gates, subject to separate authority**

- Build the exact candidate with Visual Studio MSBuild, Release solution Any CPU, x86 plugin, .NET Framework 4.8 and C# 7.3. Verify loaded DLL identity, recovery and protected files. Run native Windows isolated 024D, 025C, 026 and 030 suites plus this matrix. Include competing requests, interrupted preparation, each native stage, delayed confirmation, frozen expiry and session retirement.
- Under #904, verify original and 005 hit regions, hardware parity, actual typed Live/Record, Replay, warning priority and visible reasons. Supervised continuous 1× replay provides negative transport evidence only. Check disconnect, stop to Live, replacement and reconnect with no spontaneous sends.
- Under separately approved #903 controls, begin with safe reversible single presses in isolated connected solo practice and AI competition. Compare a positive-ID hosted control, then team relief and official evidence only where permitted. Record one receipt, one eligible attempt at most, expected MFD before/after and the observed inversion or quantity. Exercise cancellation, external takeover, full and unknown cases, ZERO versus both MAX paths, AUTO crossing and tyres. No dispatch during negative cases. Stop on ambiguity or unexpected input. Require separate owner acceptance per scope.

## Reproduction

Use a full Git checkout with the pinned objects, Python 3, Node.js and a portable .NET 8 SDK. From the repository root, fetch missing PR histories if necessary and run

```sh
git fetch origin refs/pull/1025/head refs/pull/1028/head refs/pull/1038/head refs/pull/1046/head
python3 Tools/Pit033/test.py
```

[test.py](test.py) selects exact blobs, compiles isolated C# 7.3 using Roslyn and runs [Probe.cs.txt](Probe.cs.txt). The parent exercises the three engine entry points. Intermediate revisions exercise the resolver and authority. Main and DEV additionally exercise production action wrappers and controllers with synthetic snapshot providers, an in-memory manager, a deterministic clock, controller resets and a whole-command sink. DEV includes the production MAX snapshot reader. Native functions and delays are removed before compilation. No key simulation. The 180 ms observation uses synthetic values. The fixture supplies SDK evidence and calls selected lifecycle methods directly. It excludes actual host acquisition, full DataUpdate, fuel calculations, settings writes, profiles and simulator response. [buttons.js](buttons.js) evaluates the pinned JS conditions with synthetic properties. Feedback in the transcript is the current display string, which can survive a later rejected press.

| Verification | Result |
|---|---|
| Compilation | Isolated Roslyn 8.0.408 SDK, C# 7.3, .NET 8 harness, no reported warnings or errors with unused-field CS0649 suppressed. No Visual Studio WPF solution build on Linux. |
| Automated logic | 235 C# checks per run across seven revisions, plus 78 JS formulas × six mode inputs. Two byte-identical runs. Characterisation passes include reproduced defects. |
| Static and integration | Git history, action registration, package comparison, evidence and property routing reviewed. No project or product changes. |
| Manual SimHub runtime | Not performed. No installed host, simulator, deployment, real input, private recording or acknowledgement used. |

**Property Snapshot list reviewed: yes.** [Resolver](https://github.com/Lalabot77/LalaRaceAssist/blob/33c99a8b333f0ee0675992e7e2e2e3b6263d436c/LalaLaunch.cs#L17117-L17159) routes `Pit.*` to PitPitExit, `RE.*` to CarOppH2H, `Debug.Host.*` to RawDebug and fuel/strategy to FuelStrategy. No export change. `Debug.Host.CommandEligible` is a point-in-time ticket indicator. AUTO armed and a complete denial reason are absent from the pit exports. Retain other groups unchanged.
