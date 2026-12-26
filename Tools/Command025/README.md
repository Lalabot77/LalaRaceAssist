# CORE 025C — Command Authority Expiry Correction

[Defect #1024](https://github.com/Lalabot77/LalaRaceAssist/issues/1024) · [Pit command contract](../../Docs/Subsystems/Pit_System/Pit_Commands_And_Fuel_Control.md#command-expiry-and-recovery) · [025B reproductions on #1023](https://github.com/Lalabot77/LalaRaceAssist/blob/d8238d0cef00c5676b26f62a0863b6021b856ab6/Tools/Replay025/Command_025B.md)

The original sender could regain its command ticket after two seconds of callback silence. With the correction, a press started at frame age 1,940 ms can still post text at 1,992 ms. A new advancing frame at 2,001 ms retires the old ticket under the existing authority lock. At 2,004 ms the old press cannot post Enter. It cannot retry. Already delivered input may remain in chat. A new eligible press works.

## Reproduce offline

Run from the corrective checkout with Python 3 and a stable .NET 8 SDK with reference assemblies. No SimHub, external packages, native sender, recording or network access required.

```sh
python3 -B Tools/Command025/test.py
python3 -B Tools/Command025/test.py --overlay
```

The first command tests the checkout. The second also needs Git with `--no-lazy-fetch` and local objects for baseline `a0c7a37041b4a420c2621bf3f466c76e8a8524d4` and [#1020](https://github.com/Lalabot77/LalaRaceAssist/pull/1020) at `20f7687c7d46a5790ffc068258e0effa7f23c5c8`. The runner uses only temporary files. It never switches refs, changes a branch or downloads missing objects.

[The runner](test.py) compiles checkout context, authority, command, observation, measurement and controller code plus selected LalaLaunch entry points. [The fixture](Command.cs.txt) adapts the 025B reproductions into acceptance checks. It substitutes monotonic and UTC clocks, waits, synthetic settings, telemetry, logging, window lookup and the native PostMessage sink. One test hook allows an observation between successive characters outside the authority lock. The real key pairing, sender loops, checks, feedback, controller decisions and candidate exclusion lock execute. A test worker delivers observations at controlled points. These interleavings establish logic behaviour without measuring live host scheduling.

## Evidence

Three consecutive runs gave identical console results with SDK 8.0.428, .NET 8.0.34 and C# 7.3. Both fixtures compiled successfully. CS0649 is suppressed for unassigned synthetic fields.

| Scope | Result per run |
|---|---:|
| Corrected main | 219 checks |
| Corrected main with integrated #1020 overlay | 241 checks |

* Silent expiry with and without a getter, a prolonged stall, repeated timestamps, frozen solo and team callbacks, advancing refresh beyond two seconds, the 1,999/2,000 ms edge, fresh presses and no automatic retries.
* Authority changes within the freshness interval, including disconnect, session, driver, spectator, unknown solo spectator, missing host classification, host replay and simulator playback. Loss of explicit solo spectator evidence must also retire an old ticket even when solo sampling remains possible.
* Built-in inputs, custom slot text, manual fuel and tyre preparation, window lookup, Escape, T, each possible character cutoff, Enter, delayed confirmation and a change during the confirmation read. Preserved window, chat, send and confirmation warnings.
* Legacy MAX/ZERO alternation and dedicated ZERO, source and mode changes, offline configuration, pending fuel expectations, current lap decisions, resumed tyre AUTO and one-way MAX. Separate tests cover both directions of MAX contention and shared admission for two legacy commands.

During correction a rejected manual SAVE could still replace armed PUSH, causing a new lap to send the rejected amount. A lap could also arrive while the original sender was waiting. Both direct selection and cycling now keep the proposed active source local until the send returns. Tests require the previous PUSH target during interruption, its independent update on a later lap, and correct SAVE feedback after a new eligible press. A genuine transport failure retains its existing controller policy.

Additional Cloud checks, outside the two counts above:

* The original #1020 PitMax024 fixture passed 293 checks on the temporary integration, including service exclusions and restricted capacity. Its SDK project runner failed at NuGet mutex initialization. The same fixture and source extraction ran with direct Roslyn compilation and a temporary .NET 8 host.
* Existing CORE 020, 021 and 022 synthetic controls passed 80, 31 and 12 sealed v2 rows respectively using temporary Linux compiler and host substitutions. Historical comparison and private recordings excluded.
* Unchanged 025B on the two original pins reproduced its 121 and 140 characterization checks. A temporary 025A run against this checkout with the old epoch expectation inverted passed 204 checks and three v2 rows. Its SDK Newtonsoft.Json reference produced the previously documented CS1701. Prior recovery and replay risks remain separate.

## #1020 integration requirements

The overlay uses a three-way source merge in a temporary directory with two deliberate integration decisions. It preserves #1020's SetMax method and the corrected PUSH/NORM/SAVE method signatures beside it. It also separates exclusive admission from the presence of an expected generation. The original MAX candidate inferred exclusivity from that argument. Doing so after this correction would make ordinary manual sends exclusive too. The overlay passes an explicit exclusive flag only from one-way MAX. Retain both decisions when integrating, review the effective merged diff and rerun both suites on the actual combined branch. Neither branch alone contains this combined implementation.

## Remaining gates

Build the actual solution and eventual combination with Visual Studio MSBuild, .NET Framework 4.8, C# 7.3, WPF and supported SimHub references. Run native controller, Engineer and Strategy regressions, including settings/feedback and real callback order. Under separately authorised [#903](https://github.com/Lalabot77/LalaRaceAssist/issues/903) conditions correlate advancing telemetry, role, action, stage and acknowledgement times. Check safe interrupted prefixes and current deliberate presses. No observed simulator effect, runtime allocation, deployment or production acceptance here. Preserve all holds.
