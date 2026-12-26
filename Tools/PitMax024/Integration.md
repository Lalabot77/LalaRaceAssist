# CORE 024B — Combined Command and Fuel Integrity Integration

**OWNER REVIEW · Cloud · production HOLD** · [#881 requirements](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8101525599) · [#1024](https://github.com/Lalabot77/LalaRaceAssist/issues/1024) · [025D Windows scope](https://github.com/Lalabot77/LalaRaceAssist/pull/1025#issuecomment-8101382808)

## Source and rollback

Independent branch `codex/881-core-024b-integrity`. Main and rollback point `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. Leave the draft unmerged to retain production behaviour. Keep the three original drafts unchanged.

| Step | Revision | Result |
|---|---|---|
| [025C #1025](https://github.com/Lalabot77/LalaRaceAssist/pull/1025) | `cc3d51902b81143b0e607c9f23fa726d25f24353` | First parent after main. Preserve epoch retirement and interrupted selection protection. |
| [024A #1020](https://github.com/Lalabot77/LalaRaceAssist/pull/1020) | `20f7687c7d46a5790ffc068258e0effa7f23c5c8` | Merge `ebec61d8f07b05ed14d5a4d8391464b1e3636e3f`. Preserve corrected selectors and pass explicit exclusive admission only from SetMax. |
| [020A #1022](https://github.com/Lalabot77/LalaRaceAssist/pull/1022) | `e536e2df9a1e503112763a59a75e2820411c6919` | Merge `5d0e9434a3449972b32e4a8f88909f32072bd294`. Retain candidate history including tests and all 49 properties. |
| Integration and tests | `33463883156fcca9ffba8c9fa1c5a6648c6c216f` | [Capacity and measurement](../../Docs/Subsystems/Strategy/Fuel_Model_Subsystem.md#capacity-and-measurement), [publication](../../Docs/Subsystems/Strategy/DASH_003_Fuel_Contract.md) and [numeric control](../../Docs/Subsystems/Pit_System/Pit_Commands_And_Fuel_Control.md#combined-numeric-control). |

## Cloud verification

**Compilation.** Isolated C# 7.3 fixtures compiled with SDK 8.0.428. No Visual Studio, WPF build or installed SimHub references in Cloud. The project-source diagnostic comparison with incomplete references reported 380 errors on main and 382 on the combination. The two additional CS0246 errors were PluginManager parameters. With the same minimal PluginManager declaration both reported the same 211 errors. This comparison cannot establish a successful plugin build.

**Automated logic.** From the combined checkout with Python 3, .NET 8 SDK and the main Git object, run the following commands. All transport in the first two fixtures is inert. No private recordings were used.

```sh
python -B Tools/Command025/test.py
python -B Tools/PitMax024/test.py
python -B Tools/Fuel020A/test.py --baseline
python -B Tools/Fuel020A/test.py
python -B Tools/Test-Driver.py
python -B Tools/CloudFinish/run.py --pure
python -B Tools/CloudFinish/run.py --allowance
```

| Fixture | Observed |
|---|---|
| [Command025](../Command025/README.md) | 241 checks in each of three runs against the combined checkout, including old Enter denial, delayed confirmation, source commitment and both directions of contention. |
| [PitMax024](README.md) | 293 original checks and 86 [combined checks](Combined.cs) in each of three runs. |
| [Fuel020A](../Fuel020A/README.md) | 10 baseline reproductions, 127 candidate checks, 49 registrations. Includes enabled zero, full intent versus clipped add, disabled stored request and missing host measurement. |
| CORE 020 / 021 / 022 | 80 checks, 31 checks with pinned comparison, 12 sealed v2 rows. Temporary Linux adapters selected SDK Roslyn, .NET 8 references, startup and output location. |
| Driver | 21 passes and six existing #942 observations. |
| Engineer | 182 isolated checks. Temporary compiler host used source dependencies and inert SimHub and storage substitutes. Packaged NCalc bindings and recording checks excluded. |
| Strategy | 256 isolated checks from CheckCrossings, CheckTimedControls, CheckTimedGrid, CheckLapGrid and CheckStints. 4,608 timed, 3,888 lap-limited and 5,040 minimum-stop cases. Temporary host used production planner files, extracted pre-race methods and substitutes for UI, storage and host services. |
| CloudFinish | 9 pure and 36 allowance checks. Preserve the inherited DEBUG mismatch where zero allowance returns 100 and the assertion expects 0. |

The Driver and CloudFinish project launches required a retry for NuGet mutex initialization. Temporary hosts produced unused-field warnings and a Newtonsoft.Json reference warning CS1701. Preserve the inherited Framework Driver R.dropout result at 800 ms from 025D. It was outside this Linux run.

The combined fixture supplies synthetic time, a runtime basis and no saved profile. It exercises production input readers, capacity selection, property delegates, snapshot builder, controller and command engine. Fuel020A separately executes the tactical calculation and saved rates. Host callback order is a static check. Validate the 0.02 L cross-feed tolerance, inconsistent zero readings and sub-1% permission veto against real feed behaviour before acceptance.

**Static integration.** Property Snapshot list reviewed: yes. Existing FuelStrategy and PitPitExit prefixes cover the properties. The project includes FuelGuidance.cs once. Checked the command entry point, publication order, call boundaries and unchanged accounting, driver authority and tyre control against their respective pins. No dashboard package or independent replay change.

**Manual SimHub.** Not performed. No deployment, runtime slot, simulator input or production merge. STRATEGY 020B remains deferred. Keep #1024 open.

## Precision boundaries

CORE 024C qualified rollback `fce588078c5a5efad9b871647ecbd37a1c3e78eb` on Windows. [Original observations](https://github.com/Lalabot77/LalaRaceAssist/pull/1028#issuecomment-8102994393) · [CORE 024D follow-up and Windows evidence](https://github.com/Lalabot77/LalaRaceAssist/pull/1028).

Installed assembly metadata on UKSIM declares GameReaderCommon fuel and capacity properties as Double. PluginManager.GetPropertyValue returns Object. Retain an actual boxed Single tag at the read. Do not guess the original type of a Double. No live property types were sampled.

The [combined fixture](Combined.cs) recreates decimal inputs before casting to each source type. Run `python -B Tools/PitMax024/test.py` to repeat 293 MAX, 86 combined and 2,034 precision checks with the native sender removed. The original 1–100 L grid now accepts all 100 nominal 0.02 L gaps per type and admits zero MAX attempts at nominal 0.05 L space. Check both feed directions, separate zero, fractional inputs near empty, adjacent representable restrictions, a widened Single carried as Double, and genuinely distinct cases on each side. Preserve the measured product even at the Single encoding of 1%.

For a press, propagate half-step uncertainties through the selected base times the factor. Include the cross term, percentage conversion when applicable, product rounding and the raw fuel reading. Only dispatch if space clears 0.05 L after that allowance. No change to the guidance quantity, legacy toggle, accounting, timing or transport. The [connected gate](https://github.com/Lalabot77/LalaRaceAssist/issues/903) still needs actual feed types, scheduling, MFD saturation and takeover.

## Windows and connected checklist

1. Record the actual combined head and clean status. Locate Visual Studio MSBuild with vswhere. Rebuild `LaunchPlugin.sln /t:Rebuild /p:Configuration=Release "/p:Platform=Any CPU"`. Confirm Framework 4.8, C# 7.3, x86 target, WPF generated sources and SimHub references. Record warnings, errors and SHA-256 of the DLL used after any suite rebuild.
2. Repeat the checks above on that revision, including three command and MAX runs. Run the native Tools/Refuel020, Lifecycle021 and ActualFuel022 test.py runners and Tools/Test-Driver.ps1, Test-Engineer.ps1 and Test-Strategy.ps1. Compare to the same main and preserve known findings. Verify the built controllers with inert transport, especially manual and AUTO targets, unknown inputs, service veto, expiry, feedback, and shared versus exclusive admission.
3. Separately authorise [#903](https://github.com/Lalabot77/LalaRaceAssist/issues/903) before connected work. Verify installed identity, advancing frames, driver changes, partial input, fresh presses, actual MFD saturation, repeat monotonicity, mirror timing, takeover and fuel/tyre effects. Verify SimHub binding visibility, revision and row status consistency across authority loss, session, DATA and condition transitions. Transport success cannot establish delivery. Preserve the in-stall and ambiguous-service exclusions and all production holds.
