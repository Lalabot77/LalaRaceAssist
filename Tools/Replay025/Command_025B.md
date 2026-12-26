# CORE 025B — Command Authority Expiry Investigation

**OWNER REVIEW · [#1024](https://github.com/Lalabot77/LalaRaceAssist/issues/1024) · offline only.** The sender can submit an in-flight command across freshness expiry on both accepted main and CORE 024A. This extends the [025A gate observation](README.md) to the actual command sequence. No physical command, simulator acknowledgement or observation of live SimHub scheduling is claimed.

## Reproduction and bounds

Run `python3 -B Tools/Replay025/command.py` from the checkout with the [025A prerequisites](README.md#reproduce) and both Git objects locally available. The runner needs no network, game, recording, plugin install or native window. Passing results characterize current behaviour **including the defect**.

| Specimen | Source | Assertions per run |
|---|---|---:|
| Accepted main | `a0c7a37041b4a420c2621bf3f466c76e8a8524d4` | 121 |
| Held #1020 | `20f7687c7d46a5790ffc068258e0effa7f23c5c8` | 140 |

Three identical full console runs, 261 checks each. The unchanged 025A subset also passed 204 checks and three Summary rows per specimen. Cloud SDK 8.0.428, C# 7.3 with .NET 8 reference assemblies. Isolated command compilation succeeded with unassigned fixture field warning CS0649 disabled. The separate 025A run retains its documented CS1701. No full Windows release build or manual runtime verification.

[Runner](command.py) compiles the pinned EngineerContext, DriverAuthority, command and controller sources, with selected LalaLaunch action and forwarding methods. It preserves the native stage loop, key pairs, per-stage locks, return paths, sleeps' requested durations, feedback, and #1020 dispatch lock. It substitutes clocks, virtual waits, window lookup and the lowest PostMessage boundary. The unmanaged import is removed. [Probe](Command.cs.txt) supplies synthetic telemetry, controller snapshots, settings and logging. It resolves real driver frames, calls Observe and exercises relevant revocation resets. It does not run the entire DataUpdate callback.

During a selected wait the sender's actual call stack remains active. A separate test worker completes the advancing observation before the sender proceeds. The worker models a possible callback interleaving. It is not a queue or continuation in production. The test clock charges the requested waits and zero cost for individual successful posts. The relevant ordering can occur whenever the sender and callback overlap across the deadline. The host thread arrangement and frequency of that overlap remain unknown.

## Shortest ordinary wait example

| Milliseconds since last advancing frame | Original command |
|---:|---|
| 1,940 | Fresh matching Live driver. Capture epoch and post Escape pair. |
| 1,952 | Post T pair after 12 ms. |
| 1,992 | Post complete text after 40 ms. Enter still pending. |
| 2,000 | Age reaches two seconds. CommandGeneration returns null. |
| 2,001 | Advancing Live callback, same generation, entry and driver. Old epoch becomes available again. |
| 2,004 | Final 12 ms wait ends. RunWhileCurrent accepts the **original** ticket and posts Enter down/up. |

This result required no extended sleep, second press or retry. The custom-message case omitted the stale-time query and still submitted. A separate case starting at 1,960 ms posted **all** characters and Enter after recovery. Delaying the before-toggle read or window resolution until recovery allowed the entire sequence. A longer scheduling stall also reproduced it.

Built-in ClearAll, custom text, fuel PUSH, tyre Wet and legacy FuelSetMax (+150 on its first call) all reached the inert submit boundary on both specimens. The one-way #1020 SetMax (+500) did too, including a separate case spanning its input snapshot. All trace comparisons check exact normalized text and key pairs.

## Source trace and controls

1. [LalaLaunch actions](https://github.com/Lalabot77/LalaRaceAssist/blob/a0c7a370/LalaLaunch.cs#L379-L579) route built-ins, custom slots and fuel/tyre raw sends to PitCommandEngine. The transport is direct window messaging. No plugin task queue, async send, retry loop or delayed command continuation was found. Dashboard switching and version checks are unrelated asynchronous work.
2. [EngineerFrame](https://github.com/Lalabot77/LalaRaceAssist/blob/a0c7a370/EngineerContext.cs#L21-L24) expires at age ≥2 s measured from advancement, even without callbacks. [DriverAuthority](https://github.com/Lalabot77/LalaRaceAssist/blob/a0c7a370/DriverAuthority.cs#L20-L64) guards each immediate stage under its lock. Reading a stale frame yields no ticket. It does not retire the stored integer. ObserveLocked compares generation, revocation and identity/playback fields without testing whether the outgoing frame expired during silence. A same-identity advancing frame can therefore revalidate that integer.
3. [PitCommandEngine](https://github.com/Lalabot77/LalaRaceAssist/blob/a0c7a370/PitCommandEngine.cs#L467-L564) checks the ticket before transport, resolves the window, then guards Escape, T, each character and Enter separately. Key down and up share one check. A failed Escape is best effort. The probe skipped an expired Escape and recovered before T, then sent text and Enter. Failure at T, a character or Enter ends that call. With no intervening callback, Enter passed at 1,999 ms and failed at 2,000 ms. A later observation produced no automatic retry. A fresh press worked. Already posted input and the external window's queue cannot be recalled by the plugin.
4. Disconnect, session change, driver substitution, spectating, simulator playback, host replay and missing classification prevented the old submission through recovery. A frozen team callback at expiry revoked ownership. A frozen solo callback blocked dispatch while stale but retained the epoch through thaw because solo control/sample eligibility can persist. Changing general control or sampling policy is unnecessary for this defect.
5. [#1020 SetMax](https://github.com/Lalabot77/LalaRaceAssist/blob/20f7687c/LalaLaunch.cs#L409-L418) captures before reading inputs, rechecks afterward and passes the expected epoch to raw execution. Its [nonblocking exclusive dispatch](https://github.com/Lalabot77/LalaRaceAssist/blob/20f7687c/PitCommandEngine.cs#L468-L508) rejected contention without queueing. It does not serialize telemetry observations. A genuine epoch change or still-stale snapshot blocked the action. A stale final submit did not retry on the next tick.
6. **Earlier caller boundary.** Legacy SetPush checks CanConfigure and reads fuel inputs before the raw engine acquires its first ticket. With a simulated snapshot delay spanning a simulator veto and return, the earlier press acquired a **different, fresh** epoch and submitted. The veto itself stayed effective. This is distinct from an old ticket surviving. A ticket retirement change alone cannot cancel work that never captured one. The fixture pauses the supplied snapshot provider, without claiming a live property read stalled.

## Confirmation versus new decisions

* [Stateful feedback](https://github.com/Lalabot77/LalaRaceAssist/blob/a0c7a370/PitCommandEngine.cs#L212-L242) waits 180 ms **after** Enter. The test submitted once at 1,924 ms. Without recovery the second state read was skipped. With recovery the old invocation could read the new state and publish confirmation. Neither case emitted another keystroke. A matching later state alone cannot establish causation.
* Fuel-owned mirror expectations reconcile observed changes. A mismatched numeric expectation remained pending before 3,000 ms and expired at the deadline without sending. Existing settle and failure holds are not command queues.
* Tyre AUTO with initially unknown truth sent one new wet correction on the resumed known mismatch. Armed fuel AUTO sent nothing for an unchanged target and one new request at a later simulated lap crossing with a changed target. These decisions evaluate current inputs and acquire new authority at dispatch. Keep them distinct from completing the prior call.

## Smallest correction to qualify separately

In DriverAuthority.ObserveLocked, under the existing lock, include expiry of the previously bound frame when deciding whether a fresh replacement needs a new **command epoch**. Use the same monotonic Fresh predicate. Cover both direct silence-to-fresh replacement and stale solo observations followed by thaw. Do not depend on a stale-time getter call. Leave control, sampling, session generation, driver matching, replay and simulator vetoes, fuel continuity and service ownership intact. No new state service, timer or transport fallback.

For legacy manual actions that can prepare a send before acquiring a ticket, separately bind the original eligible action to its expected epoch through the sender, following the #1020 pattern. Keep configuration-only actions available under their existing rules. Independent AUTO decisions must use current evidence. Neither fix should post cleanup keystrokes on loss of authority.

For a corrective branch, invert the demonstrated stale-continuation expectations. Require no further post, no old success feedback and no implicit replay after recovery. Include expiry during before-state read, snapshot, window resolution, pre-close, open, between characters, before Enter and during confirmation. Cover no stale-time query, frozen solo/team, a genuinely new press, continuous refresh across two seconds, all existing vetoes, MAX contention and independent AUTO evaluations. Preserve paired key semantics and account for already posted prefixes.

Windows gate — build both relevant release configurations with supported .NET Framework 4.8, Visual Studio MSBuild, WPF and SimHub references. Run native controller regressions and verify action registration, thread overlap and callback order. Under a separately coordinated [#903](https://github.com/Lalabot77/LalaRaceAssist/issues/903) scope, collect monotonic callback, authority and stage timing with a safe sink first. Distinguish posts from simulator acknowledgement. No standalone replay campaign, runtime allocation or production changes here. Retain all existing holds.
