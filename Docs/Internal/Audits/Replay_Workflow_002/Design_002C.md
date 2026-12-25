# WORKFLOW 002C — Development-Only Replay Plugin Feasibility and Offline Design

OWNER REVIEW · UKSIM desktop · Existing 002B conversation · 25 December 2026 · [#881 continuation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8067533472) · Offline design only

## Recommendation

**A separate passive observer is feasible enough to justify a small, separately approved experiment. Explicit termination remains conditional.** Start with a headless plugin that can identify itself, report observations and disappear cleanly. Leave the control action out of the passive build. A writable Live enum is promising, but there is no evidence yet that setting it on a particular thread stops the reader, releases resources or produces the same transition as the operator control.

A local controller could later act on a deadline without waiting for Codex. The operator remains responsible for intervention. Neither the plugin nor the controller can recover a stalled SimHub by relying on that same process.

The Control Centre accepted [002](https://github.com/Lalabot77/LalaRaceAssist/blob/287364c9425024614d4f991dee89ef38d09bca34/Docs/Internal/Audits/Replay_Workflow_002/README.md), [002A](https://github.com/Lalabot77/LalaRaceAssist/blob/824ac5ceadbe69e63869432978dd5434b538dd7b/Docs/Internal/Audits/Replay_Workflow_002/Control_002A.md) and [002B](Installed_002B.md) at `cef59313`. Main remains `a0c7a370`. The [missed handoff](https://github.com/Lalabot77/LalaRaceAssist/issues/901#issuecomment-7913510376) explains why local sequencing matters. [Replay coverage](https://github.com/Lalabot77/LalaRaceAssist/issues/902), [Summary evidence](https://github.com/Lalabot77/LalaRaceAssist/issues/919) and Snapshot work under [#891](https://github.com/Lalabot77/LalaRaceAssist/issues/891) and [#954](https://github.com/Lalabot77/LalaRaceAssist/issues/954) remain separate.

## Minimum architecture

```text
Codex and owner  ── approved one-pass plan ──► Operator at UKSIM
                                                    │
                                         future local controller
                                        one named request, stage F
                                                    │
                           licensed SimHub process  ▼
                    ┌────────────────────────────────────────────┐
                    │ Lala Development Tools ⇄ host game manager │
                    │ Lala Race Assist       ⇄ normal SimHub API │
                    └────────────────────────────────────────────┘
                          │ host log, visible UI, process state
                          ├──► two independent ReplayGuard workers
                          │    └── normal close request to host
                          └──► external validator + operator
                               correlate with local timings and index
```

The diagram shows proposed responsibilities. The operator independently arms the existing workers. Neither worker depends on a plugin heartbeat, controller, new action, new file or Codex. Production and development plugins have no call path to one another.

### Project and distribution boundary

* **Proposed only** — `Tools/LalaDevelopmentTools/LalaDevelopmentTools.csproj`, a classic C# class library, assembly `LalaDevelopmentTools.dll`, display name **Lala Development Tools**. One project suffices for direct Visual Studio MSBuild. A separate solution adds little until a second development project needs it. Keep it out of [LaunchPlugin.sln](../../../../LaunchPlugin.sln) and [LaunchPlugin.csproj](../../../../LaunchPlugin.csproj). The present solution lists one project and the classic project explicitly includes its sources.
* Use .NET Framework 4.8 and explicit C# 7.3. Prefer x86 Release to match the existing UKSIM target. Keep project-local bin and obj, independent assembly/file version and informational revision. Record file SHA-256, source, configuration, host build and host-reference hashes privately. Verify bitness and the actual minimum reference closure on a later build.
* Expected references are System and System.Core, installed SimHub.Plugins for lifecycle and registration, GameReaderCommon for replay types, SimHub.Logging and log4net for `SimHub.Logging.Current` returning `log4net.ILog`. Use the configured host reference path and disable copying host binaries. WindowsBase may be needed if dispatcher types are used. Do not import the demo's entire UI dependency set, its automatic post-build installation or its language copy. No new packages, production project reference, embedded dashboard resource or dependency on production settings.
* Keep the development assembly, symbols and outputs out of production bin, [version manifest](../../../../LalaRaceAssist.VersionManifest.json), dashboard bundles, installers and release archives. Use the existing [release checklist](../../Release_Checklist.md) and inspect actual package contents. Production build, distribution, startup, shutdown and diagnostics must be unchanged when the tool is absent. Test absence before and after a later trial. No production consumer may rely on a development property or action.
* One public plugin class owns one manager lifetime and a small immutable observation record. Start with `IPlugin`, metadata attributes PluginName, PluginAuthor and PluginDescription, and the manager supplied at Init. No dedicated settings view, saved configuration, service, new thread or listener. Add `IDataPlugin` only if a demonstrated need justifies update callbacks. Verify discovery of this minimal shape. The demo includes optional UI and data interfaces, so the exact load behaviour is open.
* Proposed property and action prefix `LalaDevelopmentTools` follows the plugin class name. Verify the qualified names in the catalogue, including case, before use. Reserve `LalaDevelopmentTools.Replay.RequestLive` for later control trials only. No bindings or start, record, toggle, speed, reset or Snapshot actions in the observer. Keep future capabilities independent of this small replay component. No design or transfer of production diagnostics here. WORKFLOW 003 retains Snapshot.

### Future installation and removal

Only after a new exclusive allocation, apply [machine guidance](../../Laptop_Development_Handover.md) and [host protection](../../SimHub_Replay_Testing.md). With the original host closed, inventory binaries, activation and settings, mappings, profiles, custom histories, learning, retained dashboards including DEV and PREVIEW, recordings, logs and both Snapshot destinations. Verify recovery and prior absence. Resolve any existing same-name DLL before proceeding. Preserve production and every retained candidate.

Stage a reviewed development DLL alone beside the verified host executable. Verify hash before launch. Confirm discovery, any required host activation, exactly one intended initialisation and continued production load from the current log and UI. Activation may persist even with no plugin settings. Require specific authority for it. Never automate consent or replace a dependency. If loading fails, stop the trial and recover with the host closed.

After normal exit and saved evidence, isolate only the verified trial DLL, restore its prior state and attributable host changes, check hashes and prior absence, preserve unrelated changes and dashboard retention. Verify a clean production-only start and exit in the allocated window, repeat recovery checks and release. No hot unloading assumption. Disabled through the host should mean no callbacks if unloaded. A loaded but unavailable instance remains inert apart from a bounded diagnostic. Measure both states. Separate files cannot isolate shared CLR, memory, UI, log, device or startup failures.

## SDK evidence and limits

**A** means official documentation or a supplied example. **B** means public metadata only. **C** means a design assumption. **D** is the later evidence needed. The [SDK guide](https://github.com/SHWotever/SimHub/wiki/Plugin-and-extensions-SDKs) restricts its support assurance to demonstrated functionality. The [CLI reference](https://github.com/SHWotever/SimHub/wiki/Command-line-interface) documents named actions and file start. Neither establishes a supported Live setter protocol.

Offline sources were the installed User.PluginSdkDemo project and DataPluginDemo.cs, plus reflection-only public declarations in SimHub.Plugins, GameReaderCommon and SimHub.Logging. All three declare .NET Framework 4.8, MSIL and assembly version 1.0.0.0. Version alone is a poor compatibility check. The previously inspected host was 9.13.11. No instance creation, host calls or code generation took place.

|Surface|A or B evidence|C proposed use|D qualification needed|
|---|---|---|---|
|Lifecycle|A demo uses Init and End, rebuilds on game change and allows no settings control. B IPlugin requires a PluginManager setter, Init and End. IDataPlugin extends IPlugin. IWPFSettingsV2 is separate.|Load headless with no settings writes.|Discover, activate, disable, change manager and remove without duplicate registrations or production impact.|
|PluginManager.GameManager|B read-only IGameManager reference. IsApplicationExiting, PreApplicationExit and ApplicationExit exist.|Borrow the current manager only while valid.|Nulls, replacement, exit ordering and valid access thread.|
|IGameManager.ReplayMode|B readable and writable ReplayModes with Live, Record and Replay.|Observe host transport. Only Live could ever be requested.|Setter support, serialisation with genuine session changes, completion and cleanup.|
|GetReplays() and RequestedReplay|B ObservableCollection of ReplayEntry and a read/write string. Entries expose name, path, metadata and date.|Optional preflight inventory. Never write the request string or mutate the list.|Availability, enumeration thread, path format and stale requests. No proof of opened file.|
|GetReplayStatus()|B returns GameReaderCommon.Replays.ReplayStatus. FileName and Metadata exist.|Compare actual reader identity to planned file and metadata.|Null, previous file, basename versus path, replacement and time of hydration.|
|Position and TotalRecords|B integer fields exposed as properties.|Compare advancing positions to the planned index.|Base, skipped samples, end convention, discontinuity and wrap.|
|HasTimestamps and UseTimestamps|B booleans.|Require both plus visible recorded-clock selection.|Validate against effective clock. Availability alone is insufficient.|
|IsPaused and ReplaySpeedMultiplier|B boolean and integer.|Observe pause and requested speed, compare elapsed progress.|Units, 1× representation, stalls, pause and effective speed.|
|RangeMin and RangeMax|B integers.|Flag a possible restricted playback interval.|Units, defaults and actual loop/end behaviour. Never assume play-once.|
|ReplayStatus.PropertyChanged|B INotifyPropertyChanged. Status properties above expose setters.|Treat notifications only as reasons to refresh. Treat all status fields as read-only.|Which changes fire, on which thread, order, reuse and silence.|
|Manager signals|B IGameManager exposes GameStateChanged, DataUpdated, DataSampleChanged, SessionRestart and Boolean GameProcessDetected. PluginManager exposes GameProcessDetectedChanged. GameData exposes RunningGameProcessDetected.|Invalidate contradictory observations. Distinguish simulator presence from replay-fed GameRunning.|Delivery in pause, disconnection and shutdown. No proven atomic interlock or Live-complete event.|
|Registration and logging|A AttachDelegate evaluates on demand, AddAction accepts trigger callbacks. B RemoveAction and DetachDelegate exist.|Publish cached scalars and sparse diagnostics.|Exact identifiers, teardown ownership, callback threads, repeat delivery and logging delay.|

## Lifecycle, threading and observation

1. **Init** starts a new instance identity. Record version and compatibility once. Begin unavailable and disarmed. Check the manager and shutdown state before sampling. Missing manager or status is valid missing evidence. A missing type or incompatible assembly can fail before Init, so verify dependencies and signatures externally before installation. After a host update withhold activation pending review and repeat qualification.
2. **Observe** only on a confirmed safe context. The demo identifies DataUpdate as time-critical. PluginManager exposes UpdateThread and UIUpdateDispatcher, the latter a DispatcherTimer. Neither establishes affinity or authorises manipulating a host timer. Do not assume Init, property getters, events or action callbacks run on the UI thread. Confirm permitted reads and dispatch with the vendor. Without an established context, limit the trial to load evidence.
3. Prefer a single low-rate observation path over event handlers on each frame. If confirmed safe, use one plugin-owned dispatcher timer on the verified existing dispatcher during an approved trial. A provisional four samples per second bounds ordinary sampling cost, with one pending refresh at most and no catch-up. No worker thread. Record actual gaps. A stalled dispatcher can delay ticks indefinitely. If no safe timer context is established, use confirmed host callbacks for partial observations and explicitly expire old evidence externally.
4. Use lifecycle events to mark exit or invalidate the manager promptly. Add status PropertyChanged only if measured polling misses a required edge and delivery is understood. Coalesce signals. Do no host calls, file work, waits or logging per frame in notification callbacks. On a changed manager or status reference, retire the old source, detach its handlers and invalidate the previous sample. A new manager cannot inherit a control permission. Ignore late callbacks by instance identity. Do not retain game frames or enumerate mutable replay collections on the update path.
5. **End or pre-exit** first closes admission and invalidates pending work. Stop and detach any owned timer, unsubscribe only the exact handlers attached, unpublish owned delegates and actions using confirmed teardown semantics, and release references. Repeat cleanup safely after partial Init. Never dispose host-owned managers, timers or collections. Never wait synchronously for the dispatcher, call host End, change mode on exit or reactivate on reconnect.

### What the observer should report

Use a small read-only sample with instance, sequence and monotonic observation time. Capture related fields together, checking source identity and mode again at the end. Discard inconsistent reads. Cache a single result for property delegates. Multiple property reads may span samples, so compare sequence on either side. No mutable host object should escape. Use explicit unknown or unavailable values for missing fields. A past valid sample must not remain green after expiry.

|Proposed suffixes under LalaDevelopmentTools.Replay|Meaning and independent check|
|---|---|
|Availability, Sequence, SampleAge, Mode|Fresh host enum or unknown. A property consumer can read cached values. An external observer must time silence independently. No reads means no delegate evaluation.|
|FileName, Position, TotalRecords|Basename only, plus scalar progress. Cross-check planned family hash, car, track, Manager entry, loaded identity and observed positions. Never expose private paths or full metadata.|
|HasTimestamps, UseTimestamps, SpeedMultiplier, Paused|Reported settings only. Compare to Replay Controls and index time advanced divided by monotonic elapsed time over more than one sample.|
|Progress, Discontinuity|Advancing, paused, stationary, rewind, lost or unknown. Unexpected regression, changed total or file, mode loss or an unexplained new start invalidates the pass. Never infer Live from a frozen position.|
|RequestState, RequestSequence (control build only)|Local receipt, rejection, dispatch attempt, returned, observed mode change or fault. Independent confirmation belongs outside the DLL.|

Do the index lookup externally after matching the recording and validating numbering, effective range and rate. At continuous recorded 1×, estimated time left is the effective end timestamp less the current indexed timestamp. Shorten the allowance for stale observations and measurement uncertainty. If boundaries, rate, pause or position are uncertain, withdraw the estimate and intervene early. Never extrapolate from nominal FPS or count screenshots as telemetry.

The host enum concerns SimHub telemetry playback. Native iRacing playback flags such as `Telemetry.IsReplayPlaying`, simulator process presence, game-running values and the DataCore status string are separate signals. In 002B idle Live the string was null and GameRunning was zero. Those values define neither an admission rule nor a positive acknowledgement.

The timer and verified lifecycle signals can provide observations without DataUpdate while the dispatcher remains responsive. On silence, the operator and external log reader still have a monotonic deadline, process identity, visible state and independent guard health. No notification or callback is guaranteed. If a required observation is stale or cannot be read, declare the outcome unknown.

## Conditional Live action

**No action in stages A–D.** A future control build would register only the explicit Live request and begin disarmed. Restrict the first trial to one fresh host, one planned recording and one supervised request opportunity. Use a deliberate, temporary operator authorisation for the verified attempt, held in memory and expiring at the early cutoff. It cannot be inferred from the mere presence of a replay. If the chosen host interface cannot supply this independently of the request, defer control until there is a separately reviewed way to arm it. No persistent enable switch.

|Stage|Required behaviour|What it establishes|
|---|---|---|
|Received|Identify the current plugin instance, manager and eligible replay interval. Record a monotonic receipt sequence. Reject any duplicate, pending, expired or consumed request.|A callback occurred. No command effect yet.|
|Admission|Require a fresh transition from initial Live to the single expected SimHub Replay, stable file and progress, recorded 1×, correct game, healthy host and operator clearance. Reject shutdown, loss of identity, pause, seek, wrap, any recording, a real simulator process or ambiguous evidence.|The specific pass is eligible. A displayed game name or GameRunning alone cannot distinguish real driving.|
|Dispatch attempt|Consume permission before any re-entrant call. Execute only on the verified owner context. If forwarding is needed, post once without blocking. Re-read all conditions and deadline immediately there. Never queue behind an unknown delay without expiry.|One attempt to select only `ReplayModes.Live`. No call if stale. Never select Replay or Record, write RequestedReplay or modify status.|
|Returned or faulted|Record return or exception separately. Never repeat the setter, even on timeout or ambiguous completion.|API completion only. Host may have changed before an exception.|
|Mode observed|Read the same manager afresh on a later safe observation. Require Live after the active Replay sample. Retain ordering if callbacks fired inside the setter.|Reported state changed. Could still be a reflected request.|
|Playback ended and Live confirmed|Require a fresh original host Live record following the dispatch attempt, visible Live, Replay Controls gone, cessation of the prior reader's progression and no restart while the same process is still alive. Check settling and exit separately.|External validator owns the verdict. Missing or conflicting evidence invalidates the trial.|

**Already Live** produces a no-op result and no transition credit. **Record, genuine live session, shutdown, stale or conflicting data** cause refusal without a write. Treat an unexpected reinitialisation as a new, disarmed instance. Retire permission on cancellation, expiry, replacement or uncertainty. The plugin cannot independently certify external worker health. The operator and later controller check that before issuing anything. Never use the plugin to command the guards.

The public API provides a plain setter. A check followed by a write can race a new recording or genuine game session. Require positive external exclusion of real gameplay and recording in the controlled trial, fresh in-host checks and an established serialisation guarantee for the mode change. If safe ordering cannot be established, **do not enable the setter**. General-purpose live use remains excluded. A timeout cannot cancel a blocked in-process call.

## Communication and independent evidence

Start with **no new communication channel**. Stages A–D need only the existing UI and log. For F, try the documented `-triggeraction` facility against the verified qualified name only after a successful local trial. The CLI does not document a per-PID target, authenticated sender, request payload, receipt, exactly-once delivery or latency bound. The string argument of a callback is no proof of a caller-supplied token. No input creation or held button protocol.

* Codex prepares the bounded plan before the run. The operator confirms exclusive ownership, original licensed path, version, process count, PID, creation time, session, main handle/title, log offset, DLL hashes, expected recording, workers and early abort. Remain at an unlocked, visible desktop. No focus or minimisation guarantees.
* A later local controller already running on that desktop watches fresh evidence and its own clock. It checks identity again, records intent before the single dispatch and observes the result without another Codex turn. If the host disappears, a new instance appears, acknowledgement is delayed or the controller reconnects, stop sending. A launcher exit code proves nothing about the transition. An expired or delayed request must be refused in the plugin. No reuse of that process for another test.
* Begin with sparse, fixed host-log records prefixed `[LalaDevTools]` for load, invalidation, receipt, refusal, dispatch, result and end. Include instance, sequence, elapsed time and bounded reason codes. A few rate-limited progress observations in the short qualification interval may support external correlation. No unbounded frame stream, raw file paths, echoed host lines or user text. Logs and properties share the plugin source. Two workers reading one log share a failure source.
* **Avoid false guard signals.** [ReplayGuard](../../../../Tools/Snapshot/ReplayGuard.ps1#L17) recognises the host Live phrase by substring. [Campaign](../../../../Tools/Snapshot/Campaign.ps1#L14) rejects malformed lifecycle vocabulary. Use distinct labels such as `ModeObserved value=Live`. Never emit lookalike host, finish, capture or restart records, even inside diagnostic detail. Validate the proposed vocabulary against both parsers offline before installation.
* Compare independently timestamped input, plugin receipt and dispatch, setter return, next mode observation, UI transition, host event time, log arrival, verification and final exit. Use monotonic intervals in each clock domain, correlate with UTC and report observation uncertainty. Do not subtract unrelated clocks. Preserve raw evidence privately. If a second trustworthy signal is absent, report partial evidence.
* [Wait-Transition](../../../../Tools/Snapshot/Wait-Transition.ps1) expects a paired 018E plan. The [first-pass extractor](../../../../Tools/Snapshot/first_pass.py) expects a rolling CSV. Neither certifies this capture-free single pass. Use the original log and normal worker results. If measured log latency or ambiguity later prevents correlation, consider a bounded, read-only local status record with freshness and attempt identity under separate review. It would still be plugin evidence. No network listener, service or command file.

A static CLI name alone cannot distinguish an old delivery from the intended request during a new authorisation window. Restrict initial trials to a single isolated request and no outstanding senders. Require a demonstrated per-attempt discriminator or equivalent delivery guarantee before repeated or automated dispatch across attempts. If unsupported, retain manual control.

## Performance and failure review

|Failure mechanism|Proportionate response and later check|
|---|---|
|Disabled tool still consumes resources, or callbacks multiply on game change|Uninstalled is the reference state. Disabled means no sampling, action, subscription or logging loop. Compare startup, callback counts, CPU, memory and shutdown before, during and after removal. Check one subscription per lifetime.|
|Frame or UI latency from reads, enumeration, formatting or disk writes|No work per frame by default. Sample scalars only, with no synchronous file I/O, catalogue scans or image reads. Measure callback durations, scheduling gaps and host responsiveness. Stop if latency compromises the control window.|
|Re-entry, deadlock or event flood|One context owns state. Coalesce, latch before calling out, hold no lock across an SDK call, never synchronously wait on another host thread. A blocked dispatcher requires the operator.|
|Dependency drift, startup exception or missing SDK member|Check compatibility before copying, contain ordinary callback exceptions, invalidate once, stop observation and disarm. A load or fatal process failure can bypass handling. Recover offline.|
|Wrong file, inconsistent mode, recycled status or restart|Compare fresh samples with external file evidence. Reject wrong totals, rewind, stale events and ambiguous transitions. Retain failed evidence. Never restart or rearm.|
|Controller, plugin or log disappears|Operator takes over immediately. Do not wait for a future turn or substitute plugin data for missing worker evidence. Independent deadlines remain active.|
|Shutdown stalls or repeated load leaves resources|Require real exit, saved log, clean worker results and restoration. Never wait for plugin cleanup from a blocked host or force-kill. Escalate unresolved recovery.|

## Proposed qualification, no execution authority

Each stage requires its own applicable approval, a verified compatible build and any necessary exclusive UKSIM slot. A failed prerequisite stops progression. No stage ran here. Use [002B's recording and margins](Installed_002B.md#smallest-later-supervised-experiment-proposal-only) and the [single-pass safeguards](../../../../Tools/Snapshot/README.md#one-guarded-test-pass). [Successive races](../../../../Tools/Snapshot/Successive.md) and [018E](../../../../Tools/Snapshot/Termination.md) remain separate. No extension of the 7,200-second ceiling or changes to existing supervision.

|Stage and dependency|Smallest experiment and proof|Reject or stop on|
|---|---|---|
|A · Discovery and loading, after separate implementation approval|Build an isolated lifecycle-only DLL with Visual Studio MSBuild. Check references, output, production-only comparison, clean loading and removal. Save hashes, versions, logs and recovery comparison.|Missing discovery, duplicate Init, unexpected packaging, new dependency, load or exit error, production difference.|
|B · Passive Live, after A and safe read context|Read the manager in idle Live. Compare enum, unavailable status, timing gaps, instance lifetime and shutdown with visible Live, existing properties and log. Inspect action absence.|Unsupported read, assumed defaults, stale data reported fresh, leak, blocked UI or unexpected write.|
|C · Passive playback, after B|Operator starts once. Match loaded identity, actual advancement, total, clock, speed and range to Manager, index and Replay Controls. Save aligned observations. No plugin control.|Unproven identity, future/stale sample, interval mismatch, missing progress, rewind or inconsistent timing. Operator still terminates safely.|
|D · Manual reference, following C in the same pass if possible|Operator selects Live at the early cutoff regardless of observation success. Time the UI, reader, mode and independent log response. Establish the normal post-Live status lifetime, including possible nulls.|Unconfirmed transition, extra start, restart, deadline miss, teardown error or recovery mismatch. No requirement to reach EOF.|
|E · Explicit SDK trial, after accepted A–D and separate control approval|First settle vendor/thread and race questions and test rejection cases offline. In a fresh guarded pass use one deliberate operator-triggered local request, without CLI. Compare the full event sequence and latency against D.|No safe arming or trigger, modal obstruction, wrong thread, unsafe race, duplicate attempt, missing confirmation or operator rescue.|
|F · External dispatch, after accepted E and separate authority|First verify callback routing and refusal while disarmed in Live. Then on a fresh guarded replay, have a prestarted local controller send the verified name once. Compare controller timing, callback, dispatch and independent confirmation.|Additional host, stale or ambiguous delivery, intervention, changed binding, no callback, unexpected command effect or any missed gate.|

For E and F, prefer a deliberate local one-shot arm on an approved non-modal test surface bound to the displayed trial identity. Keep it separate from the CLI action and discard on expiry or exit. For E the operator could use the same surface to request Live through the common handler. If SimHub cannot provide suitable local interaction without new settings, review a minimal temporary control surface separately or stop at D. A permanent settings page is unnecessary for A–D. No hidden auto-arm, temporary bindings or changes to production UI are assumed.

**Playback envelope for each pass**

* Snapshot OFF for transport only if separately accepted. The default guard reads new log bytes and peer health without checking rolling growth. No Snapshot START, STOP, reset, capture credit or paired-campaign claim. Protect both roots even with capture off. If the approved procedure needs capture for a different gate, keep it separate.
* Fresh licensed host in verified Live. Run existing preflight and guard self-test, confirm ordinary close exits the host. Arm both default workers before playback. Require Armed and two growing CSVs. Maintain a 90-second overall budget from arming, including setup, evidence and shutdown. Never reset it. Operator watches locally with immediate access to Live.
* Start once within 15 seconds of arming. Use `IRacing` and `20260616_133857.telemetry`, McLaren 720S GT3 EVO at Spielberg GP, 9,460 telemetry entries ending near 158.2704 seconds. Verify the family hashes and Manager metadata again. Compare near entries 300, 600 and 900 with approximately 4.983, 9.982 and 14.982 seconds after confirming indexing. Recorded timestamps and continuous 1× only.
* Aim to select Live about 15 seconds into playback, leaving about 143 seconds to indexed EOF. Target confirmation within 10 seconds and fail the qualification if it takes longer. Operator intervenes **by the earlier of playback +25 seconds and arming +40 seconds**, immediately on uncertainty. A late request gets less time. Do not wait for missing evidence. A narrower active range or unknown EOF margin invalidates the plan.
* On fault, no automatic retries. Inspect original state, use supervised safe Live or normal close as appropriate, invalidate missed evidence and retain the original log. Do not interfere with genuine driving or recording. Keep five seconds for settling and the reserve's 12-second delay. Require no wrap, Final Exit, actual process exit, both worker results, empty worker errors and full restoration. A guard deadline requests close and cannot guarantee exit.

## Questions for SimHub and owner review

No vendor contact made. The following questions distinguish the passive decision from the write decision.

1. Is a standalone attributed IPlugin without IDataPlugin, IWPFSettings or persisted settings discovered and supported? Which references, architecture, activation and teardown rules apply across game changes?
2. Is PluginManager.GameManager available to third-party plugins for replay observation? On what thread can plugins call GetReplayStatus or GetReplays, read mode, enumerate entries and subscribe safely? May a plugin sample while game updates stop?
3. What guarantees distinguish the loaded FileName and Metadata from RequestedReplay, including paths, hydration, nulls, status replacement and reset? Which events cover pause, EOF, restart, exit and manager replacement, and where are they delivered?
4. What are Position and TotalRecords conventions, range endpoints, timestamp flags and multiplier units? Does a restricted range loop? Can actual playback rate or completion be read independently?
5. Is assigning ReplayModes.Live supported and equivalent to selecting Live in the main window? What dispatch mechanism, thread, preconditions, idempotence and ordering with recording or real game detection are guaranteed? Is there a conditional transition or safer official alternative?
6. What positively confirms reader shutdown and UI synchronisation? Can mode readback precede cleanup or success? How should failure, a delayed write and shutdown be handled?
7. How are plugin-qualified action names, callback arguments, repeated delivery, unregistering, CLI targeting and late delivery defined? Is a per-attempt receipt, target selection or safe local test trigger available?

**Owner decisions** — accept or revise the separate project boundary and observer-first sequence. Decide separately whether to request vendor clarification, authorise any new implementation and permit a capture-free transport control. The recommended ceiling for **WORKFLOW 002D** is isolated lifecycle discovery and passive Live observation (A–B), with offline build and dependency checks first, then a separately allocated supervised load only if authorised. Stop at A if safe read access remains unresolved. No playback, action registration, setter, external controller, production changes or Snapshot work in that proposed scope.

## Verification and disposition

Documentation only. No compilation, automated logic tests, host allocation, runtime verification, deployment or change to guards, diagnostics, supervision or production. Static review covered current main, the three preserved studies, installed example and public metadata, vendor guidance, project membership, release exclusions and parser boundaries. No new runtime claims. Property Snapshot list reviewed: no, because no export, grouping or capture behaviour changed.

Retain both investigation branches, worktrees, prior reports and private recovery evidence. All candidate and production holds remain. Technical review belongs to Workflow & Tools Management. Production decisions remain with Lala Dev Control Centre. No subsequent work is commissioned.
