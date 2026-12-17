# #938 · Indexed flags and compromise lifetime

**Decision** — Correct individual definitions in a future CarSA change. Decide availability and lifetime separately. The current unsigned-to-signed conversion loses a combined penalty at the subsequent sign test. A change to that test would alter observable behaviour. No shared implementation here.

## Independent definitions

[SDK header mirror, irsdk_Flags](https://github.com/lespalt/iRon/blob/03f3270f30ae8d9a2f8ea08dc692307cc2b964d6/irsdk/irsdk_defines.h) · [indexed variable description](https://github.com/kutu/pyirsdk/blob/ff61356973467f4bc0b911813c689cdfaef43293/vars.txt) · [additional binding definitions](https://github.com/kutu/pyirsdk/blob/ff61356973467f4bc0b911813c689cdfaef43293/irsdk.py). CarIdxSessionFlags is indexed by car. SessionFlags is a separate scalar. Match the installed SDK revision before approval. The repository's [Messaging SessionFlagBits](../../../Messaging/MessageEvaluators.cs) agrees on black, disqualification and meatball. Its player message evaluators do not establish the status of an indexed rival.

|Raw hex|Reference|CarSA helper output|Isolated on-track priority slice|
|---|---|---|---|
|00010000|black|black|PEN|
|00020000|disqualify|furled|PEN|
|00040000|servicible, service allowed|none|no PEN|
|00080000|furled|repair|PEN|
|00100000|repair, mechanical|disqualify|PEN|
|00200000|scoring invalid in the newer binding|none|no PEN alone|
|00220000|scoring invalid plus DQ|furled|PEN|
|001B0000|all four included bits|all four|PEN|
|80000000|startGo|none|no PEN|
|80010000|startGo plus black|none|no PEN despite low bit|
|FFFFFFFF|signed missing sentinel|none|no PEN|

## What changes on actual source paths

[Cases](../../../Tools/EngineerOwnerCases.cs) · [source extraction](../../../Tools/Test-EngineerCloud.py) · [CarSA](../../../CarSAEngine.cs) · [host reader](../../../LalaLaunch.cs). 64 assertions, including 13 vectors × 3 read paths. The temporary C# harness injects plain values at GetPropertyValue, compiles the production reader and conversion, real car state, in-world and grace branches, lap reset, indexed slot selection, initial StatusE priority, mirrors, text and GetCompromisedFlagBits. It omits sector work, the remainder of class arbitration, session overrides, hot/cool overrides, debug refresh and transport. A reproduced priority result is intermediate. Final dashboard visibility remains unverified.

* Direct, reflected property and reflected field agree for null, zero-length, −1, zero, ordinary unsigned and wide inputs, the high bit paired with each of the four bits, and the high-bit union. Direct conversion accepts a short array before fallback. A missing element in world assigns −1. TryConvertToIntArray preserves low 32 bits, including sign. Both the individual helper and aggregate test then reject negative integers. For 0x80010000 the bits survive conversion as −2147418112, but 122, PEN and CompromisedThisLap are lost. The existence of this combination in an event is unproven.
* The three permuted constants do **not** change the four-bit OR set. No production call to the individual helper was found. A current status 122 is a broad compromise cue, incapable of distinguishing warning, repair, DQ, type, service or outstanding state. PIT takes display priority even with CompromisedStatusE 122. A missing surface is distinct from explicit −1 and needs independent evidence.
* Black → zero on the same lap clears immediately. Set → set across a lap stays active. Set → zero across a lap clears. Missing in-world array clears too. [CarSA documentation](../../Subsystems/Traffic_Awareness/CarSA.md) describes a next-lap latch. The code reassigns the penalty flag each in-world update. The off-track lap latch has separate state.
* Reusing a slot for index 1 with zero flags clears PEN. Returning to index 0 reads its previous active state. Changing user/team on the same index without a new flag sample retains the car state. This can be legitimate team continuity. It cannot establish liability of a new occupant. For explicit not-in-world, raw state survives exactly 3.0 s in this branch, the individual helper suppresses the result, and the car clears after 3.001 s. Do not infer an on-screen penalty during that gap.

## Minimal owner proposal

1. Name each constant from the pinned header and derive the union from those constants. Change only the individual expected results, then prove unchanged aggregate traces for every ordinary vector. Keep service permission outside the mask. Verify scoring-invalid handling against the current SDK.
2. In a separate reviewed change pass explicit sample presence and array bounds with unsigned bits. Preserve the −1 compatibility sentinel only at the reader boundary where its meaning is known. Never treat arbitrary missing data as all flags. Compare set/clear and high-bit edges through both readers and a real indexed trace before altering active state.
3. Decide with the owner whether compromise is intended as a lap latch or current evidence. Maintain separate concepts for a lap annotation and an outstanding penalty. A missing sample cannot prove clearance. Test fresh index identity, true replacement versus team relief, NIW grace, reset, pit and session priority with synchronized Race Control evidence. No use of incident count or pit entry as a penalty oracle.
