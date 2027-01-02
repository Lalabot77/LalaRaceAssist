# CORE 034C — Relative fuel attribution

Windows offline review · #903 and #1069 · dependent on #1084 at `031dcccd951198498b795d6405517d65744c2703` including #1080.

## Reproduction

Run `python -B Tools/Command025/test.py` on Windows with .NET 8 reference assemblies and SDK 8 or 9. The fixture compiles production members against a fake clock and inert transport. No native sender or simulator is required.

Two +1 L actions followed by −1 L started in MAN/STBY with refuelling checked and zero requested. The first poll for each new request was between the logged send attempt and mirror classification. Times are milliseconds relative to the first receipt.

|Action|Receipt|Attempt logged|First observed request|Mirror classification|Native litres (Single)|
|---|---:|---:|---:|---:|---:|
|+1|0|75|116|166|1.00000012|
|+1|458|528|649|683|2.00000024|
|−1|1420|1495|1683|1716|1.00000012|

The recorded decimal values round-trip as Single. Raw CLR types were not recorded. An offline reconstruction with those Singles and the same timing produced three External classifications on the parent. Integer controls remained compatible. All three expectations were pending. The exact-double step lookup missed the reflected values, and the changed amounts also fell outside the partial-result checks. No additional send, expiry or strategy recalculation was needed to reproduce it. The capture cannot identify the simulator's internal conversion or the author of a coincident edit.

## Corrected behaviour

Keep exact raw arithmetic. For a whole-litre step also recognise its exact binary32 encoding at the observed scale of 1 + 2⁻²³ per litre. Decode the prior selection only if encoding the candidate integer gives exactly that sample. Never round an arbitrary fractional baseline into a whole-litre request. Use the same alternatives for the next action reading a pending echo before the callback and for ordered consumption. This is a finite set of values, with no epsilon or extended deadline.

The original sequence now retains SENT three times. A match neither acknowledges delivery nor preserves AUTO ownership. The adjacent edit after consumption still reports MFD takeover. Different numeric encodings outside these alternatives remain subject to the existing partial or divergent rules. Longer and ±10 L sequences at that scale are synthetic extrapolations. Verify the scale on additional cars before extending the model.

## Verification

* VS 2022 MSBuild Release / Any CPU, .NET Framework 4.8, C# 7.3, deployment disabled. Zero warnings or errors.
* 1,206 command checks, 2,422 MAX regression checks. The command suite also passed on Windows .NET Framework using VS Roslyn and a local clock fixture with the Unix epoch written as a UTC DateTime constructor. Includes repeated steps, ±10 L, zero and capacity, split and coalesced changes, deadlines, failures, conflicting writes, session and authority loss, and interleaving.
* Disposable 034B9 component combination passed the same command checks, 53 phase checks, lifecycle, observation, accounting, timing, rapid re-entry and 2,067 service checks. For the combined tools only, the guidance extractor excluded a local diagnostic method and the dashboard scanner expanded existing service keys. No production adaptation.
* Native runtime and UI confirmation are outstanding. After separate approval, with native AutoFuel off and MAN/STBY at 0 L, request +1, +1, −1. Verify native 1, 2, 1 L and SENT without a false MFD message. Change to a different amount directly on the MFD and check takeover. Stop on unexpected output.

Keep the draft unmerged to retain #1084. No transport, capacity, MAX decision, timer, strategy or dashboard changes.
