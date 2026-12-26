# WORKFLOW 002IB4 — Identity-Bound CLI Forwarding Protection

**Laptop · offline only · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · no runtime allocation**

The [002IB3 observation](Observation_002IB3.md#supervised-spielberg-observation) at `0fbcb319`, accepted evidence `f4d7060f`, showed that both workers rejected the exact authorised child. The new exception applies to one independently identified process instance for one dispatch. Unresolved identity still expires at one second. The [earlier pair identities](Investigation_002IB2.md) remain unknown.

## Implementation

* [Campaign.ps1](Controller/Campaign.ps1) preserves the original start intent, final checks and pre-call dispatch reference. Immediately after Process.Start returns the controller writes a create-only, atomically renamed `guards/launch-1.json` (or `launch-2.json` for the second ordinal) before LauncherCreated and Dispatch. It records the intent SHA-256, campaign, ordinal, request, gate and tick, profile, controller/host/child PID and UTC birth, installation path, pinned image hash, session, exact arguments and dispatch UTC and Stopwatch ticks. Failure consumes the attempt. Neither the later exit file nor the journal is used for positive admission. The guard directory is covered by the timed evidence digest on success and retained on failure.
* [PairGuard.ps1](PairGuard.ps1) keeps the two original controlled workers, their original host binding, window, log offset, pulse and peer checks, independent native readers and polling schedule. Each has a private [PowerShell query](Forwarding.ps1) warmed against its own process before readiness. Each pins the first candidate handle and PID/birth, records the initial poll clock and checks local process image path, session and absence of a main window. A new query for the observed slot runs asynchronously. There is no shared identity authority, extra service or dependency on a common diagnostic verdict.
* Each worker verifies the unique slot, exact start intent against request bytes and digest, campaign directory and claim, controller, host, gate A or B, profile, ordinal, recording, reader and dispatch interval. Both independently resolve the Windows process, compare CIM creation at microsecond precision against exact Process birth, check direct parent PID and lifetime, session, exact command line, canonical pinned executable path and on-disk SHA-256. A claim from the controller alone cannot grant extra time. An absent or failed probe cannot promote the candidate.
* The original host check still runs every controlled iteration. Controller exit, missed pulse, peer loss, abort, host replacement, simulator presence and native faults retain protective normal closure. No force termination, retry, automatic rearm or second dispatch on failure. The 002IA1 exit semantics, 002IB1 Replay transition and production DLL are unchanged. Neither witness data nor receipt admission grants transport credit.

## Decision rules

|Observation|Independent worker action|
|---|---|
|No extra before dispatch|Continue existing protection.|
|Multiple extras, settlement, wrong phase, absent slot/intent, different PID/birth, contradictory OS proof, wrong session, path, arguments, host-like window, mismatching or changed receipt|Reject on detection. No delay to complete the one-second interval.|
|One candidate during publication|Preserve the original first-positive clock. Pending while evidence arrives. Never block the loop on CIM or image hashing. At **≥1 s** without previous positive verification reject, including when proof first arrives on that poll.|
|Verified child|Require the same instance and unchanged records. Reject at **≥2 s from dispatch**, even if the receipt arrived late. The controller also checks this limit while waiting for exit.|
|First empty census after sighting|Require the pinned process to have exited. Retire that instance permanently. Reject a late exit or unmeasurable exit across the applicable deadline. Reject a replacement or reappearance in the same slot. A new slot requires its own intent, permission, receipt and gate.|

The one-second clock is monotonic and starts at the existing pre-enumeration sample. The two-second clock is monotonic from the original dispatch. A valid OS exit time can establish an earlier exit between polls. Zero FILETIME (1601), pre-birth, future and inaccessible exit timestamps are unavailable. Observation ticks remain separate. As with the other sampled limits, the next poll can observe a crossing after the exact boundary. Neither clock restarts on verification. Unrelated processes too short for any sample remain outside the census.

Worker .polls rows retain enumeration and decision ticks, original identity, extra keys, first clock, elapsed ticks, phase and exact decision. Appended fields are OS proof state, first verification tick, bound dispatch tick and valid observed exit UTC ticks when available. Calculate unresolved duration from first clock to verification or rejection. Use the private [002IB3 witness](Controller/Watch-Forwarding.ps1) for independent start/exit evidence. Preserve worker results, normal closure attempts, native receipts, SDK history and failure records. An absent or invalid measurement cannot support a lifetime claim.

## Offline comparison

[Test-PollTrace](Controller/Test-PollTrace.ps1) checks the normalized nine-poll series and accepts an optional private `-Archive`. Both modes passed. All four private 002IB3 manifests were rechecked (39 timed, eight exchange, three witness and 44 final files) with seven partial references and the OS identity join. The archived replay uses the original clocks, dispatch, birth, controller, command, image and intent. Receipt publication and verification by poll three are modeled because the new receipt and CIM timestamp field did not exist in 002IB3.

|Worker|Old predicate at poll nine|Corrected sequence given timely receipt and OS match|
|---|---|---|
|Primary|Rejected at 1.0925948 s of consecutive presence|Two pending, seven verified. Still admitted at dispatch +1.1274704 s.|
|Reserve|Rejected at 1.0923647 s|Two pending, seven verified. Still admitted at dispatch +1.1273260 s.|

Tests covered first proof one tick before, exactly at and one tick beyond one second. Only proof before expiry qualified. The verified child passed one tick before the two-second dispatch ceiling and failed at equality and beyond. Mutations covered each receipt binding, stale campaign and request, wrong birth, PID reuse, replacement, parent, path, hash, session, arguments, missing proof, settlement, multiple extras, retirement and invalid exit stamps.

### Isolated Windows exercise

[Test-ForwardWorkers](Controller/Test-ForwardWorkers.ps1) compiles a uniquely named sleeping executable in a temporary folder. It replaces the installation, image pin, process name and host/window boundary **only in that folder**. The two worker processes enumerate real children independently and run the actual identity, timing, pulse and close logic. No SimHub process, telemetry or production binary is used.

|Case|Observed outcome|
|---|---|
|Exact|Verified at dispatch +352 / +389 ms, remained verified beyond one second and retired on exit.|
|Late|Receipt deliberately held 550 ms. Both verified by +777 ms, retaining the original first poll.|
|Wrong|Both rejected contradictory OS command lines.|
|Missing|Both rejected unresolved identity at the first expired sample.|
|Long|Both verified and then rejected at the first expired dispatch sample.|
|Multiple|Both rejected immediately.|
|Controller|Both detected the exiting controller during verified forwarding and completed normal closure of the host double.|
|Peer|One synthetic worker departed. The survivor detected peer loss during verified forwarding and closed the host double.|

First positive decision work in the exact case fell from roughly 177 ms during development to 58–61 ms after moving intent validation into the independent query. Subsequent verified checks were normally a few milliseconds. First use and scheduling still have a cost. The two late-publication workers spent up to 81 ms on a positive decision. Polling, disk, antivirus, CIM and scheduling latency on a real run remain unqualified.

### Bound and future authority

Recommend retaining **two seconds from dispatch for the verified launcher only** for one supervised single. The observed OS lifetime was 1.2621568 s. With 24.5242 ms of pre-creation delay, the launcher exited at dispatch +1.286681 s, about 713 ms below the proposed limit. Host closure had already begun. The earlier +1.008, +1.836 and +1.773 s controller observations were collection times. None establishes uninterrupted lifetime. The new bound covers the captured sequence and stays inside the required pre-dispatch margin. It never adds time to the gate +15 s or first evidence +3 s acknowledgement requirements.

A future qualification needs fresh Command Centre authority, exclusive laptop access, current owner supervision, fresh protection, licensed original G, Snapshot OFF, two healthy workers and the independent witness active before arming. Follow the [single handoff](Controller/README.md) and [witness procedure](Observation_002IB3.md#boundaries-and-use). Require one Spielberg dispatch, both independent identity decisions, valid launcher lifecycle, native and SDK recording and advancing proof at recorded 1×, one conditional SDK Live, independent transport confirmation, five-second settlement, normal closure, protected recovery and independent original-only restart. Retain fallback and every existing deadline including 90 s single, 120 s pair, Live before Replay +25 s or gate +40 s whichever is earlier and intermediate cap 35 s. Any failure stops progress. No automatic repeat.

No runtime requested from the laptop by these tests. No installation, production or dashboard changes, Snapshot migration or merge. Paired runtime on HOLD. 002IB unqualified. 002J and 003 on HOLD. Next independent number 003.
