# TASK 022 — CORE — Actual Fuel Accounting

## Rapid return #1082

Run `python -B Tools/ActualFuel022/rapid.py` on Windows. For the historical failure run the same script by absolute path with `--baseline` from clean 45f21c85 and 732bd8cb trees. The fixture extracts UpdatePitPhase, controls the existing stopwatch and supplies synthetic authority and stall inputs. Counting starts after seeding. There is no native playback.

After a 1 L stop, observe moving outside and inside at 13 L, then stalls at 14 and 15 L. Expire the old timer, remain boxed at 15 L and depart. Both parents showed ExitingPits at 14 L, 0 L in CORE and Debrief and 1 L in the sealed Summary. The candidate shows InBox, 2 L in both and 3 L in Summary. 225 checks cover expiry before, during and after service, direct and lane departures, zero, chatter, transit, missed box codes 100–103, negative movement, missing and contradictory observations, interruption and authority loss.

Rejoin follows outside linger. PitEngine still owns the stop and lane clocks. Learning still needs its own continuous approach and qualified rise. CORE 021 resets, 030F travel/scoring and 023A Debrief retirement remain independent. A rapid entry can now expose InBox to those consumers. A same-lane re-box does not grant a second CORE 022 result. Verify host gear representation, continuous same-driver re-entry and command interactions separately. No production or native acceptance.

20 December 2026 · LALA-MSI-LAPTOP · [Package C](../../Docs/Internal/Audits/Shared_Fuel_019/README.md#proposed-sequence-and-acceptance) · [Fuel Model](../../Docs/Subsystems/Strategy/Fuel_Model_Subsystem.md#actual-fuel-added) · [Future Follow contract](../../Docs/Subsystems/Race_Engineer.md#actual-fuel-for-future-follow-work)

## Reproduction

Use Windows, Python 3.10+, Visual Studio Roslyn, Framework 4.8 and the existing private recordings. Omit `--recordings` for synthetic checks. The optional baseline needs the pinned 019 Git objects.

```powershell
python -B Tools/ActualFuel022/test.py --baseline --recordings '<private iRacing directory>'
python -B Tools/Lifecycle021/test.py --recordings '<private iRacing directory>'
python -B Tools/Refuel020/test.py --recordings '<private iRacing directory>'
./Tools/Snapshot/Run.ps1
./Tools/Snapshot/ReplayGuard.ps1 -SelfTest
```

[Cases](Cases.cs.txt) compile the production measurement, Debrief, Summary and CSV writer with a simulated host. [Runner](test.py) checks dispatch order and parses the sealed rows. Lane and stall stand in for PitEngine phase, the recordings exercise measured levels with synthetic authority, capacity and finish. [Lifecycle](../Lifecycle021/test.py) tests the real interruption, learning and storage decisions separately with modelled sinks. No raw frames in Git.

| Control | Before | Candidate |
|---|---|---|
| Synthetic 10 L at 2 L/s | 9.25 L on `2eaf6c8f` | 10 L on both starts |
| Forced repeated Summary starts, same key | 9.25 then 0 on `68cb6b46` | 10 then 10 with a fresh writer start each time |
| Imola 144000–149000 | 42.62399 L full cadence in 019 | 43.99962354 L twice, matching 45.05319 − 1.05356646 |
| Split flow, pause, last tick, immediate second visit | Legacy suppression risk | 0.75 + 1.00 = 1.75 L |
| Missing or interrupted evidence | Could look like zero | Empty 21, 23, 24 even after later good service. Valid-lap average independent |
| Daytona 20261209_002845 | Two completed lane windows | 72.84230688 + 43.72063 L |

**Daytona EOF nuance.** The third lane interval stays open. Full cadence shows stall true at 251770, clear at 251866 and true again at 251937. Native pit service status was 0 at those transitions. The clear sample has positive speed. Under the #996 explicit LeavingBox rule the model records one zero-rise departure before EOF. No second publication on re-box or simulated wrap. A genuinely open box is a separate synthetic control with no completion and unknown total. Recheck actual host phase and #995 continuity before integrating #996. This is no verdict on pit loss, stop count, team credit or a real driver change.

## Installed verification

Release Any CPU from `2fb226648dc27967c672b049648f785477a14242` on main `33f68819712f2ea82b40d9a958fcb6de3d2fc316`, Visual Studio MSBuild 18.12.3, .NET Framework 4.8, C# 7.3, zero warnings or errors. Installed LaunchPlugin.dll 1.1.0.0 SHA-256 `A7975357EAE1A6FFC9876E1E5CAF7B8EB1D6503E3045C063527EF78670844B3B`. Prior CORE 021A DLL retained for recovery.

Original licensed, non-elevated SimHub 9.13.11. Loaded v1.1 with 15 profiles. [Protected pass](../Snapshot/README.md#one-guarded-test-pass) twice in separate processes. Verified both Snapshot destinations, local stores, prior DLL and two growing worker logs per pass before playback. No rolling recording. Each guard had a 420 s limit and first-wrap shutdown. Recorded timestamps at 1× on Imola 20260312_203911. Paused outside the lane and resumed at 143253, continuously through service and lane exit. A separate paused seek to 216973 preceded continuous playback through driver checkered on lap 35.

| McLaren rate | Profile after shutdown | One completion, Debrief readback and writer total (L) | One sealed v2 row, column 21 (L) |
|---|---|---|---|
| Locked 2.66 | 2.66, no save | 43.999621868133545 | 43.9996218681335 |
| Unlocked 2.66 | 2.74425916013971, one save | 43.999621868133545 | 43.9996218681335 |

Both within 0.000002 L of the indexed range. The existing general numeric CSV formatter accounts for the final digits. This measures tank rise, with no calibrated pump claim. Paused at 219506 and 219538 of 234179, returned to Live, four clean worker exits, no wraps or host errors. Both Snapshot roots remained absent of capture files. Archived outputs privately, isolated new test traces and the temporary profile backup, restored originals and checked 62 protected files after each run. Host closed, candidate retained, slot released.

**PASS for measured uplift. PARTIAL for wider Summary.** Both 30-field rows retained zero start fuel and zero pit stops. Derived burn was 38.1355047225952 L, unreliable with this start. Do not accept these as full race totals. Reconcile #971 start and trace, #995 interruption veto and #996 count using the same lane reads and departure before sealing. Keep #967 finish eligibility and #972 forecasts separate. The host observations are two bounded windows per process. Complete successive host races, connected #915 handover, #993 and #929 remain open.

## Regression scope

16 sealed rows, 33 lifecycle checks, 238 learning checks, 48 CORE 016 profile checks against the DLL and 41 Snapshot controls including 1,200 writes passed. The protected and denied-write cases use isolated storage. The combined flow test models failure at the save boundary. The historical Summary010 and CloudFinish Summary characterizations reproduced the known start, trace and reopen issues. Their disposable builds used the installed net10.0 pack instead of net8.0, with eight unused fixture field warnings in CloudFinish. Property Snapshot list reviewed: yes, existing PitPitExit and FuelStrategy assignments apply. No new key, control, tooltip or dependency.
