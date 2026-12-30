# TASK 020 — CORE — Refuel Learning Integrity

20 December 2026 · LALA-MSI-LAPTOP · #915 / #881 · package A

**Review boundary.** Main and rollback parent `2eaf6c8f43cc610ed19999f2d3e59241b763e9cf`. Product `ee9bf2423b96a21a51f8f53a147d35a0bdb6b0f8`. [Fuel Model rules](../../Docs/Subsystems/Strategy/Fuel_Model_Subsystem.md#driver-refuel-rate-learning) · [Driver workflow](../../Docs/Features/Fuel_Guidance.md#learn-validate-and-lock) · [original TASK 019 report](../../Docs/Internal/Audits/Shared_Fuel_019/README.md).

The three TASK 019 files are unchanged from `4710781ddf129238c1f67799bd8d853e0db896cb`. Their questions and policy proposals are historical. [CORE 030C](../../Docs/Internal/Racing_DEV_030C.md) supersedes the earlier replay permission. Replay measurements remain in memory, independent recent connected visits may learn and actual fuel must be independent of learning. No strategy or engineer candidate is part of this change.

## Reproduce

Use a Windows checkout with the baseline Git object, Python 3.10+, installed VS MSBuild, Framework 4.8 targeting pack and the existing SimHub references. Run from repository root.

```powershell
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$build = & $vswhere -latest -products '*' -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1
& $build LaunchPlugin.sln /t:Rebuild /p:Configuration=Release '/p:Platform=Any CPU' /v:minimal /clp:Summary
python -B Tools/Refuel020/test.py --baseline --recordings '<private iRacing replay folder>'
```

Without the recordings option only the synthetic cases run. Without the baseline option only the checkout runs. [Runner](test.py) · [Controls](Cases.cs.txt). For independent on-disk protection repeat the `Core016-940.cs` case from [Test-Core016](../Test-Core016.ps1) against that Release DLL. Use the fixture's private directory.

## Results

**Automated checks passed** · 238 learning assertions (80 synthetic and 158 across 79 recording cases), plus 48 CORE 016 #940 checks against the compiled DLL. The synthetic save stub records attempts and checks for false success. The separate file fixture exercises denied replacement, protection, memory-only updates, repair and lock persistence. Static checks compared the actual save path and legacy notification calculation against main, verified the single Summary call, inspected PitEngine ordering, checked new links and confirmed identical TASK 019 evidence.

- **Compilation** · VS MSBuild 18.12.3 Release Any CPU, .NET Framework 4.8, C# 7.3. Zero warnings or errors. DLL 1.1.0.0, SHA-256 `98FC6937B2BB518383ADFE15A252F280505E62EE996BA6E5C25E171397BA31E5`.
- **Baseline defects** · The pinned investigation passes when it reproduces the old defects. Its disposable MSBuild host has eight CS0649 warnings on unused planner inputs. In qualifying, lane loss retained the old start time. Omit the 17 L off-lane return and the next tick starts against zero. The 2 L cap applied to detection only, so the full 17 L divided by stale elapsed time could pass rate validation. The earlier observed 1.0726 L/s save is separate from the fixture request.
- **Candidate controls** · Direct production-source extraction with real DriverAuthority, PitObservation and save decision. The host models identity, PitEngine lane and box signals and save results. Recording inputs use raw values as proxies and a controlled identity. The actual protected storage checks use the compiled DLL. No claim of reproducing the historical host callback order.

| Control | Main | CORE 020 |
| --- | --- | --- |
| Sebring 20241227_230039 frames 8000–9574, all frames | No request | No request |
| Same, omit 9478 | One request at 1.05155 L/s | No request or smoothing |
| Strides 1, 2, 3, 4, 5, 6, 8, 10 with all phases | 31/39 unsupported requests | 0/39 |
| Imola 20260312_203911 frames 144000–149000 | 39/39 genuine first passes, old full-cadence handoff 42.62399 L | 39/39 one rate each within 2.65–2.85 L/s |
| Same lane, two long-separated rises | Two requests | One opportunity |
| Independent visits at 10, 20 and 40 s in original fixture | Second suppressed | Fresh visits inside and outside cooldown eligible |

The directed phases are deterministic cases. They do not estimate occurrence frequency. Imola includes a repeated timestamp with about 0.00069 L of drift and real sample gaps up to about 0.267 s during service. A frozen tick may tolerate noise only. The 0.5 s continuity bound deliberately rejects larger gaps. Starting in the lane, missing identity, no current capacity or no confirmed service may therefore miss a genuine opportunity. Repeat a clean approach before locking.

## Licensed replay

**PASS for the bounded recording controls** · Original licensed SimHub 9.13.11, non-elevated, successful creation and initialization, Overview Loaded v1.1. The prior installed DLL matched its retained Release build. Both runs used byte-identical initial profiles, with the McLaren rate temporarily unlocked at 2.66 L/s and the Corvette already unlocked. The following rates are L/s after normal shutdown and restart.

| Recording and scope | Tracking on | Tracking off |
| --- | --- | --- |
| Sebring, qualifying return at 36.867 s, fuel 0 → 17 L, no stall | 2.77641503832276 unchanged | 2.77641503832276 unchanged |
| Imola, lap 23, lane at 2523.983 s, box at 2540.600 s | One save, 2.74425916013971 | One save, 2.74425916013971 |

Sebring ran from the beginning past frame 9574 in each run. Its library label describes the later BMW/Virginia portion. Imola resumed outside the lane at frames 143614 and 143552 respectively. Continuous recorded 1× through departure, no wrap. Both service logs reported 44.0 L over 16.0 s rounded. The log attributes those figures only to learning. Exact file bytes matched the respective shutdown copy at each restart. The on-run reload also displayed 2.74 in Profiles. Tracking was toggled in settings. Engineer operations are race-only, so qualifying exercises the shared Driver route with either setting.

All four windows returned to Live. No rolling snapshot. Host closed, ten protected files matched their baseline hashes, temporary previous copies and traces archived privately, McLaren lock and tracking restored, candidate left installed, laptop released. Raw recordings, logs, test stores and recovery data stay private.

**To reproduce** use the [host procedure](../../Docs/Internal/SimHub_Replay_Testing.md) with exclusive access. Protect the affected files and confirm rollback availability. Disable rolling capture. Run the same seed and order with Engineer tracking on and off. Stop each window in Live, verify normal shutdown, archive changed stores privately, restart with the learned file and compare again before reseeding. Never let playback wrap.

## Scope for follow-up

The production detector for Summary, gauge and debrief is retained. It may still produce unsupported or incomplete notifications. Never use a learning interval or saved rate as proof of delivered litres. No correction to actual totals (#919, CORE 022), global lifecycle or pit continuity (#992, CORE 021), partial laps (#993) or finish. No new exports or schemas. Property Snapshot list reviewed: yes, Fuel and Pit remain in their existing groups.

#995 and #996 are independent. Main already supplies the before/after PitEngine lane state and boxed phase. Reconcile the shared `wasInLane` read once when integrating the pit stack. Preserve its continuity veto and Summary count ownership. Connected role changes and real driver swaps remain outside replay proof. All nine production holds remain.
