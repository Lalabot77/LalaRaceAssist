# CORE 026B — Passive Recovery Authority Publication

[026G replay qualification](Replay.md) extends this runner with the later admission source and replay matrix. The 026B counts and source policy below describe the original checkpoint.

**OWNER REVIEW · Cloud · Internal only · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)**

[Canonical contract and admission decision](../../Docs/Subsystems/Recovery_Authority.md) · [Original matrix](../Recovery026/Contract.md) · [Accepted offline fixture](../Recovery026/README.md) · [Engineer context](../../EngineerContext.cs) · [Publisher](../../RecoveryAuthority.cs) · [Host adapter](../../LalaLaunch.cs)

Dependent on [#1027](https://github.com/Lalabot77/LalaRaceAssist/pull/1027) at `03c2c694c80bd5a401e350cee2541d642c3020da`, over main `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. Withhold the dependent change to retain that parent. No installation or migration.

## Scope and reproduction

Run with Python 3 and .NET SDK 8 in a writable temporary environment. No external packages, host assemblies, private recordings or development plugin are needed for this test.

```sh
python3 -B Tools/Recovery026B/test.py
```

[Runner](test.py) compiles the working tree's complete publisher, resolver and DriverAuthority plus the exact Init, End, reader and DataUpdate excerpts up to driver observation. [Cases](Cases.cs.txt) supply the manager, sample and suspension doubles. The callback test checks property order against an independent call through the same resolver. Direct tests use deterministic Stopwatch ticks, real indexed resolution and synthetic transport fields. Some tests deliberately corrupt a resolved frame. Only those isolated inputs can establish the full positive path. The host adapter leaves unqualified sources unknown, so no host frame currently receives an interval.

|026 matrix|Production-source checks and limits|
|---|---|
|01–03|Startup, Live without usable data, missing or stopped data, manager and normalized conflicts in both directions, raw versus folded DataCore Replay, Record, field and resolver faults, missing status, playback, race, pause, seek, restore and continuity. Withdrawal requires a new seed plus advancement.|
|04–05, 08|Duplicate time, frozen advancement, silent and observed expiry at 1,999 / 2,000 / 2,001 / 60,000 ms, original observation at 1,940 and refresh +3 ms, acquisition across expiry, stalled callback, clock regression, rewind, 0.5 / 2 / 5 s boundaries. Only observation identity is checked for case 08. No admission test in production.|
|06–07|Old and copied objects, pending collection, overlap, late completion, restart and wrong provider, mutation, A → B → A, recording identity, observer, relief, camera, ambiguous roster, malformed optional slot and exact number. Check suspension and independent driver eligibility. Local loads, edits and full Engineer publication stay with Engineer.|
|09–12|No writer, receipt, checkpoint or Follow path in this change. Reran [026A](../Recovery026/README.md) as a separate historical control. Its guarded writer and ordering results apply to disposable copies only. The owner approved irreversible admission. Physical replacement and post-admission reconciliation require 026C qualification.|
|13|Checkout and independent controls below. Preserve existing acceptance gates. No combined candidate build.|

## Four verification levels

1. **Compilation.** Linux Cloud, SDK 8.0.428, .NET 8.0.34, C# 7.3. Isolated Release compilation with warnings as errors passed. Visual Studio MSBuild for the full .NET Framework 4.8 WPF solution was unavailable. The host doubles cannot verify real SDK signatures.
2. **Automated logic.** Three consecutive final runs each passed **512** checks. Checkout Snapshot campaign 19, CORE 020 / 021 / 022 respectively 80 / 31 / 12 and CloudFinish Engineer subset 51. The fuel runners used a temporary Linux compiler adapter replacing Windows compiler discovery and executable launch with SDK Roslyn and .NET 8. The 021 historical Windows comparison was omitted. No fuel test inputs or assertions were changed.
3. **Static and integration.** Reviewed project registration, frame construction, callback ordering, source separation, pending and teardown paths, lock order, production dependencies, public contracts and change list. Property Snapshot list reviewed: yes, RE.* remains in CarOppH2H and there are no new or changed exports. No change to command tickets, fuel, lifecycle, service reconciliation, historical facts, plan revisions, DATA GAP, UI, logs or Follow. No recovery reader consumption. No dependency on Development Tools.
4. **Manual SimHub.** Unrun. No runtime allocation, deployment, installed DLL change or connected exercise. No operational acceptance.

### Independent controls

- `python3 -B Tools/Snapshot/test_campaign.py` and `python3 -B Tools/CloudFinish/run.py --engineer` use the checkout. For Windows use the original [020](../Refuel020/test.py), [021](../Lifecycle021/test.py) and [022](../ActualFuel022/test.py) runners.
- `python3 -B Tools/Recovery026/test.py` with local [#1026](https://github.com/Lalabot77/LalaRaceAssist/pull/1026) object `7145d3e1` passed 850 fixture checks, including 564 authority checks. Pinned baseline passed 881 Engineer, 64 CarSA, 29 Messaging, 61 recovery process checks and archive checks for 492 properties and 20 actions.
- [025A/B](https://github.com/Lalabot77/LalaRaceAssist/tree/d8238d0cef00c5676b26f62a0863b6021b856ab6/Tools/Replay025) repeated 1,993 checks and 24 parsed rows across nine pins including #995 and #996, plus 121 and 140 command checks. These reproduce prior failure modes. The SDK Newtonsoft.Json reference emitted CS1701.
- [025C](https://github.com/Lalabot77/LalaRaceAssist/tree/cc3d51902b81143b0e607c9f23fa726d25f24353/Tools/Command025) passed 219 and 241 checks with its pinned #1020 overlay. Repeated both with this branch's EngineerContext in a disposable copy. [024A](https://github.com/Lalabot77/LalaRaceAssist/tree/20f7687c7d46a5790ffc068258e0effa7f23c5c8/Tools/PitMax024) passed 293 against the temporary 025C and #1020 composition. Those controls do not bring the held command correction into this branch. No 024B or ENGINEER 005 inputs.

## Callback cost and lock review

Two short publisher monitor entries surround collection. The existing property scan remains single pass. One normalized frame getter is added. No manager/status probe, extra roster traversal, per-callback worker, disk access, dispatch, logging or nested driver/Engineer synchronization. The denied path uses value copies and adds fields to the existing frame. A new interval object is allocated only on a coherent seed. No monitor is held across host access or suspension.

After warmup, 100,000 isolated denied Begin/frame/Publish cycles took **89.08, 51.54 and 32.00 ms** across three runs. Allocation was 200 bytes per cycle **including the synthetic frame**. This is total isolated work on Linux .NET 8. It excludes the host, resolver, full callback, contention and readers. It gives neither incremental native cost nor a latency guarantee.

## Remaining qualification

- Build Release / Any CPU with Visual Studio MSBuild and actual SDK references. Run native CORE and Engineer suites. Verify callback identity and order, overlapping callbacks, unload/reload, normalized getter safety, overhead and contention on a licensed host under separate authorization.
- Correlate supported manager/status lifetime and mode bracketing with the exact represented Race, DataCore, normalized frame, advance clock and simulator playback. Prove explicit pause, small seek, restoration queue and continuity semantics. Repeat no-frame retained Replay, recording swaps, first usable Live return, silence and freeze. Prior WORKFLOW transport observations cannot establish connected clearance.
- Verify connected team role, observer and relief, camera movement, indexed progress, real service interruptions and loss around two seconds. Preserve #899, #900, #902, #903, #904, #915, #919, #932, #992 and #1024. No automatic Follow, replay promotion or driver grant.
- After acceptance, qualify admission, writer serialization, revision and acknowledgement checks and the actual storage ordering under **CORE 026C**. The [026A contention control](../Recovery026/README.md) found the candidate held Engineer synchronization during replacement. Prove continued telemetry progress, failure and restart reconciliation before considering integration. Keep operational recovery disabled. Next independent CORE **027**.
