# CORE 024A — Pit Control MAX Implementation and Regression

[CORE 024B combined verification](Integration.md) adds 86 checks to the original 293. [CORE 024D](Integration.md#precision-boundaries) adds 2,034 precision checks. This checkout runs all three groups with the same command. The original evidence and gates below describe #1020.

[Action and authority contract](../../Docs/Subsystems/Pit_System/Pit_Commands_And_Fuel_Control.md#one-way-man-max) · [Tracker](https://github.com/Lalabot77/LalaRaceAssist/issues/881)

Run `python -B Tools/PitMax024/test.py` with Python 3 and .NET SDK 8. The temporary C# 7.3 project uses no SimHub installation, recordings, network restore sources or profile writes. It compiles the checkout's control engine, command engine, driver authority, context, pit observation, fuel measurement and selected host methods. It substitutes a deterministic clock, scalar inputs, log sink and capturing sender. The native sender and Windows imports are removed before compilation. An attempt records the normalized command even on simulated failure.

## Offline evidence

|Cases|Required result|
|---|---|
|MAN, STBY, PUSH, NORM, SAVE, LIVE, PLAN, override hysteresis, both legacy phases|One positive MAX per eligible invocation. No change to selection, arming, override or toggle phase.|
|Repeated zero, partial, full-space and over-space requests, restricted 60 L and unrestricted 210 L tanks, changed capacity, genuine empty, 0.049 / 0.050 / 0.051 L space|No absolute replacement, no subtraction and no send at or below tolerance.|
|Unknown, non-finite or impossible inputs, planner-only capacity, OFF, AUTO, AutoFuel, suppressed session|No send.|
|Approach, stall before flow, first rise, revised partial request, interruption, active service, contradictory signals, open measurement, departure and next visit|Block throughout uncertainty. Re-evaluate on the next press.|
|Replay, playback, observer, offline, stale identity, driver change during read or send, busy sender|No stale dispatch or delayed retry. Already posted input cannot be recalled.|
|Immediate, unchanged, capped-size and delayed mirror examples, outside edit, AutoFuel takeover, reset, 899/900 and 2999/3000 ms boundaries|No invented numerical acknowledgement. Preserve independent takeover, suppression and numeric expiry.|
|Window, chat, character and submit failure, next explicit press, severity priority|Specific warning retained. No automatic retry.|
|Interleaved MAX/ZERO, ZERO, ±1 and ±10 L|Existing payloads, full-tank exception and toggle sequence retained.|

Cloud results from main `a0c7a370` plus this candidate, SDK 8.0.428. The MAX fixture passed 293 checks, including same-thread and concurrent contention. The existing driver suite reported 21 passes and six known #942 observations. The synthetic candidate cases for [020](../Refuel020/README.md), [021](../Lifecycle021/README.md) and [022](../ActualFuel022/README.md) passed 80 checks, 31 checks and 12 sealed rows respectively. A temporary Linux adapter substituted SDK compilation and output paths for Windows discovery, omitted historical baseline comparisons and used no private recordings. No authoritative plugin build or simulator exercise.

## Outstanding acceptance

1. Build the WPF plugin on Windows with Visual Studio MSBuild, .NET Framework 4.8 and C# 7.3. Compare against STRATEGY 020A on matching inputs, especially invalid, restricted and changing capacity. Verify the dashboard action resolves only on a supporting DLL.
2. In a separately authorised live driver session, record the installed identity, driver role, permitted tank, level, fill enable, AutoFuel, stall/service states, raw PitSvFuel before and after, Pit.Command feedback and actual delivery. Exercise partial, already maximum, over-space and fractional requests, repeats across settlement, supported large tanks and the legacy actions. Require no decrease or clear from MAX, no double-applied addition and no unintended source change. Determine the actual saturation ceiling and raw mirror timing. Transport success alone cannot pass this gate.
3. Verify the negative cases including busy sender, handover, external edits and service transitions. Keep in-stall commands excluded pending STRATEGY 020B evidence and further approval. Replay can test denial only. Restore test bindings and MFD selections after authorised testing. No profile writes or shared dashboard edits are part of this candidate.
