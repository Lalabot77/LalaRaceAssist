# WORKFLOW 004A — Test Director Architecture and Minimum Useful Version Investigation

**OWNER REVIEW · Cloud · 30 December 2026 · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · Workflow & Tools Management**

**Yes.** An owner can run a repeatable card, mark an event with the existing wheel button, record a verdict and review the evidence without changing LaunchPlugin or adding a high-frequency stream. The limit is what each observation proves. A logged action can complete a test of action receipt. It cannot verify a brief change of vehicle state.

Start with a portable HTML card runner and editor. For the full minimum add **one user-started Windows companion process** to serve those same files, collect local evidence, accept spare wheel controls and keep one durable timeline. Use the installed browser on the fourth monitor. Use a separate tablet as a client only after local network access has been explicitly enabled and qualified. No resident service, hosted backend, Codex connection or replay controller is required.

This is an investigation. Nothing is built, allocated, deployed or accepted for operation. All proposed names, card fields, thresholds and transports below are provisional.

## Decision boundary and evidence

| Source reviewed | What carries forward |
|---|---|
| [Current main](https://github.com/Lalabot77/LalaRaceAssist/commit/a0c7a37041b4a420c2621bf3f466c76e8a8524d4) and rollback parent for this report | `a0c7a37041b4a420c2621bf3f466c76e8a8524d4` after #1019. Started with [Project Index](../Project_Index.md), [AGENTS](../../AGENTS.md), [contract](CODEX_CONTRACT.txt), [guardrails](Architecture_Guardrails.md), [task template](CODEX_TASK_TEMPLATE.txt) and [replay procedure](SimHub_Replay_Testing.md). Reviewed subsystem references below, [RepoStatus](../RepoStatus.md), [internal changes](Development_Changelog.md) and [programme allocation](Programme_Consolidation_012/Programme_Status.md#task-allocation). No reliance on Code_Snapshot. |
| [CORE 034 draft #1060](https://github.com/Lalabot77/LalaRaceAssist/pull/1060) at `109df7ab4afbbf833ba70956a0d69844da914ab3` | [Governance](https://github.com/Lalabot77/LalaRaceAssist/blob/109df7ab4afbbf833ba70956a0d69844da914ab3/Docs/Internal/Programme_Consolidation_012/Integration/Governance.md), [WORKFLOW exemption and requirements](https://github.com/Lalabot77/LalaRaceAssist/blob/109df7ab4afbbf833ba70956a0d69844da914ab3/Docs/Internal/Programme_Consolidation_012/Integration/Reconciliation.md#workflow-exemption) and [plan](https://github.com/Lalabot77/LalaRaceAssist/blob/109df7ab4afbbf833ba70956a0d69844da914ab3/Docs/Internal/Programme_Consolidation_012/Integration/Plan.md) are proposals. Implementation deferred. Continue current main policy. No shared intake, DEV transition or release decision. |
| [Desktop draft #1021](https://github.com/Lalabot77/LalaRaceAssist/pull/1021) | Verified `codex/881-workflow-002d-development-plugin` and PR head `d40dc244a55991d714696dc890d72d88df25d59d`, [0.4.0.0](https://github.com/Lalabot77/LalaRaceAssist/blob/d40dc244a55991d714696dc890d72d88df25d59d/Tools/LalaDevelopmentTools/Observation.cs). Ancestor of the laptop evidence by 46 commits. Preserve as the desktop anchor. |
| [Laptop source](https://github.com/Lalabot77/LalaRaceAssist/blob/daaee6a634af669f9b1d568e8543f514d27829cc/Tools/LalaDevelopmentTools/Observation.cs) and [preparation](https://github.com/Lalabot77/LalaRaceAssist/blob/88f33afff97cb59a701500f65e07ac6385af84aa/Tools/LalaDevelopmentTools/Installed_Idle_002IB6.md) | Verified `codex/881-workflow-002h-laptop` at review cut `88f33afff97cb59a701500f65e07ac6385af84aa`. Implementation `daaee6a634af669f9b1d568e8543f514d27829cc` declares **0.6.3.0**. Two later documentation commits via `75c723f0`, ten Markdown paths in aggregate. Three successful offline runs reported. 002IB6 blocked before deployment because readiness led to permission. [002IB6A](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8223493849) continues independently offline. No binary revalidation here. |
| [CORE 030 / #1046](https://github.com/Lalabot77/LalaRaceAssist/pull/1046) at `4247f5dd0df6403021310b763936a77961b9931b` | Read [030C](https://github.com/Lalabot77/LalaRaceAssist/blob/4247f5dd0df6403021310b763936a77961b9931b/Docs/Internal/Racing_DEV_030C.md), [030E](https://github.com/Lalabot77/LalaRaceAssist/blob/4247f5dd0df6403021310b763936a77961b9931b/Docs/Internal/Racing_DEV_030E.md) and [030F](https://github.com/Lalabot77/LalaRaceAssist/blob/4247f5dd0df6403021310b763936a77961b9931b/Docs/Internal/Racing_DEV_030F.md). Distinguish reported installed 030E, offline 030F and main. Never assume identical exports, timing, dashboard versions or session identity rules. |

The supplied 004A brief provides the approved modes and controls. CORE 034 corroborates the broad scope. No separate approved specification or owner-reviewed `Test-Director.html` was located in the supplied files, reviewed trees, GitHub discussion or accessible Pages search. No visual details attributed to it. Obtain the original before claiming visual fidelity. Private recordings, cycle journals, wheel bindings, installed binaries, endpoint configuration, capture pairs and physical displays were unavailable. Neither remote branch was checked out for development or changed.

## How the owner would use it

| Mode | Local behaviour | Boundaries |
|---|---|---|
| OBSERVE | Before driving, select sources and begin a passive run. Record source readiness, last successful evidence, file growth, gaps and existing markers. Label recording as unconfirmed until the expected family and coverage are verified. After the session, open REVIEW. | Competitive default. No prompts, speech, auto-navigation, test actions, focus changes, new captures through simulator controls or simulator interaction. No silent upgrade to DIRECT. No inference of healthy recording from a quiet log. |
| DIRECT | Owner explicitly starts an offline development exercise while stationary. Show one instruction, required observations with age and units, objective state, acknowledgement and outcome. Allow hold, repeat and early end. | No active testing in competitive sessions. Require an owner-confirmed offline context. On conflicting context, lost control client or uncertain continuity, silence, suspend and require safe re-entry. Never manipulate the session. |
| REVIEW | Reopen a frozen run. Compare each attempt with expectations, browse markers and paired evidence, record discrepancies and select points for retest. | Read original evidence. Append corrections with attribution. Export a private machine-readable run and a readable Markdown summary. No re-execution or command channel. |

Before driving, finish editing, select the display and test sound and controls. Opening a normal desktop window or touching it may activate it. Keep desktop input off during driving unless non-activation is demonstrated. The owner always drives. A run ends locally even if every external source remains active.

## Presentation and local hosting

| Option | Credible use | Constraint and choice |
|---|---|---|
| Standalone local HTML | Open a self-contained file with bundled assets, import JSON through a file picker, execute manual cards, use local timers, download results. Earliest practical allocation. | Browser file permissions, origin-dependent persistence, background throttling and focus rule out dependable unattended log following, wheel input or recovery. Save explicitly. An independent copy on a tablet has independent state. |
| SimHub local web / Quick Run | Reuse existing dashboard renders as optional evidence. | Demonstrated render access does not establish arbitrary HTML hosting, a stable property feed, file writes, safe action routing or access control. Do not depend on undocumented sockets, scrape the DOM for telemetry or expose SimHub to the LAN. |
| Development Tools hosted interface | An SDK plugin could read selected properties and register development actions. | The pinned plugin has no general Test Director web host. A listener, speech and file processing there would couple availability and failure to SimHub and replay development. Keep any future adapter small and separately reviewed. |
| Companion with ordinary browser **(recommended)** | One portable per-user process serves packaged HTML and accepts typed run events on the same origin. Keep timing, file access, optional speech and the journal on the PC. Browser clients render current state and send bounded input. | Additional local process required for integration. Prefer existing Windows facilities and a simple request/response endpoint with revision-based refresh. Qualify unelevated binding, shutdown and offline launch. No database, permanent installation, external assets or internet service. |
| Optional Windows window | A thin native display can pin a passive view above other apps with no activation, for example via Windows no-activate styles and non-activating placement. | Ordinary HTML cannot guarantee topmost or focus behaviour. Qualify touch, pointer activation, DPI, full screen, recovery and foreground identity separately. A passive window can be input-transparent. Keep editing in the normal browser. |
| Optional development button dashboard | Large touch targets could invoke the same future development-only actions. | Adds a dashboard package, mapping, version and host dependency. Use only if the browser and spare controls prove inadequate. No sequencing or calculations in Dash Studio. |

Use the [Race Engineer reference](../Features/Race_Engineer_Dash_Studio.md) and [HMI guidance](../Product/HMI_Design_Standard.md). Check the 1200 × 800 landscape reference, wider tablet, resized window and fourth display at actual DPI. Keep instruction, point and large separated touch targets visible. Keep labels stable, Roboto where available, measured values white, manual selections cyan, calculated guidance labelled and uncertainty explicit in text. Show missing values as unavailable. Collapse secondary detail first. No new visual design is approved here.

**Access model.** Default to loopback only on a specific port. Serve packaged resources and a narrow run interface, never a directory or generic file/action proxy. Check Host and Origin, use an unpredictable session token and anti-forgery protection, reject cross-origin writes and limit body size and request rate. Keep the authoritative run in one process. Grant one controlling client at a time, other views read-only. Bind each action to a run, point, attempt, revision and unique event ID. Reject stale or duplicate delivery, including reconnect retries. Restore from the host revision after refresh.

A touch display attached to the PC needs no LAN access. A separate tablet controlling that PC **does**. Offer a separately enabled private-interface listener only with trusted HTTPS, device pairing, expiring credentials and a firewall restricted to the intended device/network. Revoke on exit. No wildcard binding, port forwarding, public tunnel, credential in a shared URL or remote file browsing. If trust, certificate setup or isolation cannot be proved, leave LAN off. Use the fourth monitor and wheel or a standalone tablet card. No server outside the PC is required.

## Interface inventory

**Use** means useful within the stated evidence boundary. **Qualify** requires a target-build or host check. **Missing** identifies new WORKFLOW work. **CORE** is a possible shared referral only. A registered delegate alone does not grant browser access.

| Class and owner | Existing interface or gap | Consumption and limits |
|---|---|---|
| Use · CORE / subsystem owners | [LalaLaunch.AttachCore](../../LalaLaunch.cs#L8100) registers delegates and Snapshot getters. Examples under `LalaLaunch.` include `Plugin.VersionNumberText`, `SessionTypeName`, `ActivityPhaseName`, `Fuel.LiveFuelPerLap_Stable`, `Fuel.LiveFuelPerLap_StableSource`, `Fuel.Burn.Analysis.SampleCount`, `Fuel.Live.IsFuelReady`, `Fuel.RequiredBurnToEnd.Valid`, `RaceFinish.Active`, `RE.AutoPit`. | Match [inventory](SimHubParameterInventory.md), build, type, group, units, validity and semantics. Snapshot keys can omit the plugin prefix. A profile seed, setting or zero default is insufficient evidence of a live calculation. No recomputation of fuel, pace, lap detection, command eligibility or strategy. |
| Use / qualify · CORE | [EventMarker and rolling actions](../../LalaLaunch.cs#L8658), [press registration](../../LalaLaunch.cs#L6375), `Debug.EventMarkerPressed`, `Debug.PropertySnapshot.RollingStatusText` and `RollingModeText`. | Observe receipt, modes and files as separate events. Verify log availability, timestamp basis and sharing on Windows. Never call `PropertySnapshotRolling.Start`, `.Stop` or `.ResetCsv`. |
| Use · CORE Developer Tools | [Snapshot workflow](Property_Snapshot_Debug_Workflow.md) and [writer](../../LalaLaunch.cs#L16710). Under application `Logs/LalaPluginData` or Documents `SimHub/Logs/LalaPluginData`, read `PropertySnapshots/PropertySnapshot_<UTC>_Sess<seconds-or-NA>.csv` and `PropertySnapshot_Rolling.csv`. | One-shot rows have SimHubProperty, InternalSource, Value, GroupType and optional ChangedVsPrevious. Rolling is a wide replacement with UTC columns, **not append-only**. Track both destinations, aliases, file revisions and column ordinals. Read completed stable copies with bounded retries and permissive sharing. Reject partial or incompatible input. Never reset, move or hold a writer open. |
| Use · CORE Monitor | [MonitorSystem](../Systems/Monitor_System.md) publishes `MonitorSystem.State`, `.Text`, `.Enum`, `.BackgroundColour`, `.TextColour`. [MonitorSystem_Events.csv](../../LalaLaunch.cs#L17740) in the resolved primary logs folder includes Utc, SessionTimeSec, SessionType, SessionState, MonitorEnum, MonitorSeverityText, MonitorText, MonitorState, Category, Reason, CurrentFuelLitres, OnPitRoad, InPitStall, PlayerCarIdx, ExtraDetail. | Requires MonitorSystemEnabled and EnableMonitorEventCsv. Changed WATCH through RECOVERED events and explicit lifecycle rows, with normal states filtered. Writer failure can disable output. Silence proves neither health nor absence of events. Use actual text and category, preserve unknowns and defaults. |
| Use · CORE / SimHub | [Host log inventory](SimHubLogMessages.md) including Dash, Debug, MonitorSystem, Lap Detector, Fuel Burn, PitCommand and Finish. [Trace logging](../Subsystems/Developer_Tools/Trace_Logging.md) gives `LalaSessionSummaries/SessionSummary.csv` v2 and `Traces/SessionTrace_<car>_<track>_<timestamp>.csv`. `CarSA_Debug_*.csv` can carry the marker latch on sampled rows. | Read available records only. Log detail depends on gates. Trace and Summary depend on lifecycle and writer completion. Preserve the [#919](https://github.com/Lalabot77/LalaRaceAssist/issues/919) caveats. Never enable another debug stream or equate sampled latch rows with presses. |
| Qualify · SimHub / owner | [Recording family](Replay_Matrix_2026-12-14.md#host-inventory) under `Replays/IRacing` with `.telemetry.json`, `.telemetry.jsonidx`, `.telemetry.json.metadata` and optional `.telemetry.json.bm`. Separately reference owner-supplied native iRacing telemetry such as an available `.ibt`. | Store private IDs and covered intervals. Verify clock, index, gaps and identity after close. No parser, native source availability or common clock assumed. No live reading of active payloads, file modification, playback control or mandatory video. |
| Qualify · WORKFLOW 002 | [Development Tools contract](https://github.com/Lalabot77/LalaRaceAssist/blob/88f33afff97cb59a701500f65e07ac6385af84aa/Docs/Subsystems/Developer_Tools/Development_Plugin.md). `LalaDevelopmentTools.Replay.` exposes Available, Version, Sequence, ObservationState, FrameMode, ManagerState, ManagerMode, StatusState. | Optional context only. At most 2 Hz, stale after two seconds, separate frame/manager/status observations. DataCore can disagree. Private Evidence history retains the initial and last 2,048 samples at most and finalises at End. A pending file is incomplete. No live general-purpose feed. No dependency on the DLL, campaign, SDK setter, permissions, worker inbox or guards. |
| Qualify · CORE DEV only | [030F registrations](https://github.com/Lalabot77/LalaRaceAssist/blob/4247f5dd0df6403021310b763936a77961b9931b/LalaLaunch.cs#L8491) include `Debug.Host.Mode`, `CallbackMode`, `ManagerMode`, `Samples`, `CommandEligible` and `DetectorLap` under the same prefix. | Detect by version and presence. Absent on reviewed main. Treat as context only. A command-eligible sample does not identify the decision for an individual action. |
| Qualify · DASH / SimHub | Existing local Quick Run Strategy and Engineer browser views. | Confirm actual route, package, page, renderer and liveness on each host. No stable public URL or physical display capture assumed. |
| Missing · WORKFLOW | Run store, browser interface, local imports, optional property adapter, spare-button events, voice queue, paired capture coordination and review export. | Start with files and local controls. A qualified read-only adapter could use `PluginManager.GetPropertyValue` for allowlisted existing names during `IDataPlugin.DataUpdate`, publish immutable bounded samples to a user-restricted local pipe and never call the SDK from the browser or writer thread. New development integration requires its own authority. |
| CORE · conditional | A guaranteed ordered marker identity with generation and source time, consistent freshness/validity or correlated action decision and outcome IDs where absent. | Refer individually only if a required test cannot be qualified by existing evidence. CORE defines semantics, registration, logging and Snapshot routing. No shared change required to start. |

**Existing offline readers.** [first_pass.py](../../Tools/Snapshot/first_pass.py) and [campaign.py](../../Tools/Snapshot/campaign.py) illustrate strict wide CSV parsing and bounded replay windows. The single-pass reader interprets SimHub log time on the recording host and Snapshot headers in UTC. Retain the host time zone and offset at acquisition. Reject ambiguous local times. Their guarded replay assumptions do not fit an arbitrary drive. [EngineerRecording](../../Tools/EngineerRecording.cs) consumes a prepared tab-separated fixture, with no general native file interface.

## MARK and other controls

**One wheel binding, one producer.** Leave the owner's assignment on LaunchPlugin's existing `EventMarker` action. Do not bind that button again, intercept it, trigger a second capture or use a replay permission. Qualify the following read-only path.

1. Establish the current host/log identity and cursor at run start. Follow complete new records. Prefer `[LalaPlugin:Debug] Event Marker press registered (count=N).` as the action receipt. The following `[LalaPlugin:Dash] Event marker action fired (pressed latched).` is corroboration of that call. Treat an isolated second line as weaker evidence, never a second mark. The Info calls exist independently of the Snapshot gates. Check actual delivery and buffering.
2. Deduplicate re-reads by file identity, generation and offset. Scope the counter by plugin lifetime and reset epoch. [Reset](../../LalaLaunch.cs#L11397), wrap, rotation, missing lines or a counter jump require a discontinuity record. Preserve distinct rapid receipts. Do not manufacture a press time or missing events.
3. The [inventory](SimHubParameterInventory.md#L379) describes 500 ms. [Source](../../LalaLaunch.cs#L6353) sets 5,000 ms with restart on press and [update-time expiry](../../LalaLaunch.cs#L12367) after the threshold. This discrepancy belongs with [#954](https://github.com/Lalabot77/LalaRaceAssist/issues/954). `Debug.EventMarkerPressed` is a latch. Repeated true values are context only. If the receipt log is unavailable, show degraded evidence and block receipt-based progression.
4. [Snapshot processing](../../LalaLaunch.cs#L16606) compares current and processed counts once per observation. Two increments before one check can yield one manual write. Soft Debug and Enable Property Snapshot gate one-shots. Combined mode also attempts a rolling column, even after STOP. Active FREQUENCY (1–2 Hz) or PER LAP can independently be due in that update. PER LAP requires a positive completed crossing different from the last captured lap. Keep the one-shot, manual column and lap column distinct. Do not infer an unrecorded reason solely from proximity or collapse legitimate columns.
5. Respect 8 MiB / 8,192 timestamps per rolling file and existing writer failure handling. Exported READY can coexist with local STOPPED. Record the log warning and absent column independently. Never restart automation, change groups, archive files or retry a capture. [030C connected evidence](https://github.com/Lalabot77/LalaRaceAssist/issues/1043#issuecomment-8181927167) reports two manual and eight successive PER LAP captures. That supports coexistence on that build only.

| Input in DIRECT | Proposed effect and route |
|---|---|
| MARK | Wheel uses the existing path above. Touch creates one labelled **local annotation only**, without a Snapshot. If a wheel receipt follows, link the two when justified and keep their separate origins. If identical Snapshot semantics are essential, qualify a single existing action mapping on a separate development dashboard under later authority. Never relay through two producers. |
| NEXT / acknowledgement | First acknowledge when required, then advance only when allowed. Make each transition explicit on the display. An operator skip records INCONCLUSIVE with reason. No inferred PASS. |
| REPEAT | Repeat the current instruction without changing evidence or resetting time. A deliberate retry starts a new numbered attempt and preserves the old outcome. |
| HOLD / RESUME | Silence and suspend evaluation and active time. Keep collecting with a held flag. Resume only after rechecking scope and conditions with fresh observations. Never pause the simulator. |
| PASS / FAIL / INCONCLUSIVE | Record driver judgement, source, time and reason. A required objective gap prevents a verified PASS. Keep subjective verdicts separate from machine checks. A disagreement remains visible for REVIEW. |
| END TEST | Use a deliberate long press or confirmation, flush the run, leave outstanding points incomplete and silence the voice. Does not stop any other recorder or application. |

All controls except existing wheel MARK need **new companion input handling**. Prefer opt-in Windows Raw Input with background delivery to the companion window for selected, unused HID buttons only. Check shared device access, report decoding, disconnects and assignment conflicts before use. No keyboard hook, focus requirement, synthetic key, exclusive acquisition or input suppression. Ignore held repeats, require release and re-arm after reconnect. If the device cannot share safely, use the tablet or a separate button pad. An alternative future development plugin could register namespaced `AddAction` entries for these local intents and pass one-way events to the same queue. No such actions are established at the pins. Choose one route per button, verify with the simulator foreground and leave production mappings intact.

### Speech

Use optional local speech in DIRECT only. An explicit enable and sound check while stationary should verify voice, language, output, volume and mute. Prefer a single PC speaker via installed Windows SAPI or .NET Framework System.Speech with a local voice. Run speech off the input path. Select an available output or verify actual Windows mixer routing. A headset, a separate speaker and a tablet can have different delays. No assumption of independent routing or automatic spotter detection.

For standalone HTML, try browser SpeechSynthesis only with an enumerated local voice, user activation and a successful offline check. Voice loading, suspension, audio unlocking, cancellation and volume vary across tablet browsers. With no confirmed local voice, remain text-only. Do not silently choose a remote voice. Elect one speaker per run. Announce the point ID and a short instruction, optionally a fresh value with units, completion or failure. Support repeat and brief hold/resume confirmation if enabled. Cancel stale utterances on transitions, hold, mute or loss of context. Never queue a backlog. OBSERVE disables the producer and cancels any pending audio. Never duck simulator audio. Test latency and overlap with spotter and warnings. Leave speech off if separation is unreliable.

## Proposed card and editor

One UTF-8 JSON document per versioned sequence, shared by owner, editor and Codex. Here the first point checks only that the plugin logged a new marker. The second asks a human to compare the evidence. The age, count and timing limits are illustrative. The event name is a proposed local mapping of the counted Info line.

```json
{
  "schema": "test-director/1",
  "sequenceId": "offline-marker-check",
  "revision": 1,
  "mode": "DIRECT",
  "points": [
    {
      "id": "M1",
      "enabled": true,
      "repeatable": true,
      "instruction": "While stationary, acknowledge, then press wheel MARK once.",
      "initial": ["ownerOfflineConfirmed", "stationaryConfirmed", "receiptSourceCurrent"],
      "ackRequired": true,
      "observe": [
        {"key": "marker.receipt", "unit": "event", "maxAgeMs": 2000}
      ],
      "expect": {
        "key": "marker.receipt",
        "op": "countAfterAckAtLeast",
        "value": 1,
        "unit": "event",
        "tolerance": 0
      },
      "timeLimitSec": 30,
      "progress": "automatic",
      "result": "objective"
    },
    {
      "id": "M2",
      "enabled": true,
      "repeatable": true,
      "instruction": "Compare the marked session phase with the Strategy display.",
      "initial": ["stationaryConfirmed", "matchedSnapshot", "matchedStrategyView"],
      "ackRequired": true,
      "observe": [{"key": "LalaLaunch.SessionTypeName", "unit": "text"}],
      "expect": {"op": "manual", "description": "The session type agrees in both views."},
      "timeLimitSec": 90,
      "progress": "manual",
      "result": ["PASS", "FAIL", "INCONCLUSIVE"]
    }
  ]
}
```

The first result proves at least one receipt, never exactly one physical press. If M2 lacks matched views, a visible session label or a relevant Snapshot row, record INCONCLUSIVE. The card does not enable Snapshot. Bind historical observations to the selected event window, never present them as current. Owner confirmations are recorded local inputs. Source availability and matched artifacts must be checked against the run. Generic replay plans, arbitrary expressions, scripts, file paths, action names and executable commands are outside the schema. Treat instructions as escaped text, including on export. Reject unknown operations and fields, duplicate keys or IDs, invalid units, negative tolerances, non-finite values, unbounded sizes and unsupported versions.

Use an ordered point list and a form with a parameter selector, expected value, unit, tolerance, timing, acknowledgement, repeat and enable controls. Create, edit, move up/down or drag, duplicate with a fresh ID, disable without deletion, validate, save as JSON and reload with a round-trip check. Show unavailable dependencies before starting. Allow creation without a live host. Pin the exact revision and digest at start. Keep actual results in the run. Edit a copy outside driving, never the active definition.

### Evaluation and division of work

- **Local application.** Check initial conditions, present, acknowledge, open a fresh attempt window, evaluate, record and advance. Ignore disabled points but list them as skipped. Serialize controls and evidence in one order. Repeated delivery cannot cause two transitions. Acknowledgement alone never passes an outcome.
- **Objective checks.** Require the declared source, point, attempt, generation, units, validity, coverage and age. For a numeric comparison use the specified inclusive absolute tolerance in the same units. For a sustained condition declare duration and maximum observation gap. Reset the qualifying interval on an invalid sample or gap. A pair of samples cannot prove continuity between them. Disallow a sustained physical claim at inadequate resolution.
- **Time.** Use monotonic active time, with the time limit starting at acknowledgement for the example. Accept only evidence known to belong after the opening boundary and before expiry. A buffered pre-ack line received later is ineligible. If source timing uncertainty overlaps a boundary, hold for review. No valid evidence by timeout means INCONCLUSIVE unless complete evidence proves a defined failure. A timer can end a local waiting step, never certify a vehicle event.
- **Owner and CORE.** Owner confirms visually or subjectively assessed outcomes. CORE and the owning subsystems retain interpretation, calculations, generation and operational authority. A stale, invalid, contradictory or missing required observation cannot yield PASS by any route.
- **Codex.** Design cases, author the same JSON, interpret discrepancies and competing explanations from owner-selected evidence, draft the report, recommend corrections and propose retests. Never run the active sequence, issue commands or silently revise a result. Routine execution works disconnected.

## Evidence and correlation

**Sampling limitation.** The supplied CORE 030 account reports 129 observation cycles, 15.044 s average spacing and no recorded skips. A roughly 7.83 s event fits entirely between polls. For example, a change starting 3 s after a poll and ending at +10.83 s is invisible at both ends of a 15.044 s gap. The mean is no bound on the largest gap. This illustrates the failure mode, not a reconstruction of that run. The underlying cycle journal was unavailable for independent measurement.

Use polling for readiness and coarse state. Read complete log records since the previous cursor to recover persisted events between checks. Use selected Snapshot rows for point samples and native recordings for later investigation. Event-driven file notifications may wake a reader but cannot prove completeness. Reconcile cursors after rotation, truncation or missed notifications. Inspect only closed evidence if live sharing could inhibit the writer. Live observation then degrades to manual operation and post-run import. No additional high-rate sampling or pre/post-event buffer is necessary for these claims.

### Private run record

Use one append-only JSON Lines ledger, a small manifest and references to original files in a user-private folder outside Git, SimHub data and release paths. Keep one writer. Close with a final sequence and evidence index. On interruption recover only complete records, mark the run incomplete and never resume automatically. Keep original artifacts unchanged. Record a gap or stop scoring if the queue fills, storage fails or the writer falls behind. No compensating simulator action.

| Record | Required meaning |
|---|---|
| Identity | Run ID, mode, sequence ID, revision/digest, point, attempt, local sequence, source instance, software/build and dashboard identities. Include host boot/process epoch and separate local segment ID. |
| Time | Host UTC, host monotonic tick and frequency at receipt, original source timestamp with zone/precision, simulator session seconds, lap and session IDs, generation where available. Keep unavailable fields null. Timestamp a tablet event at host receipt and preserve client time and uncertainty separately. |
| Observation | Source and event kind, raw and typed value, unit, validity, freshness, expected value, tolerance, acknowledgement, transition, reason, manual verdict and confidence in the match. Preserve conflicting reports. |
| Evidence locator | Log identity and byte range, Snapshot file/revision/column and row, dashboard capture ID and interval, recording family and index range, optional native file and sample span. Include integrity hashes after closure where practical. |
| Review | Link related record IDs with match basis and uncertainty. Store discrepancies, reviewer, explanation, open questions and retest point IDs separately from original observations. |

Anchor receipt UTC to the host monotonic clock at start and periodically. Retain both sides of clock jumps. Map simulator time piecewise using paired observations such as Monitor CSV UTC/session seconds or one-shot UTC/session filename. Record rounding, buffering and capture delay. Never subtract monotonic values across machines or restarts. Split on reconnect, reset, seek, rewind, identity change, lap discontinuity or uncertain handover. Pause breaks elapsed-time equivalence. Zero IDs can recur. A local segment cannot stand in for a missing CORE generation. Never join solely by lap number, nearest wall time or last known value. At green, pit transitions, crossing, finish and delayed score settlement, preserve separate before/after evidence. When several matches fit, retain candidates and mark the conclusion unresolved.

**Keep each stage independently nullable.** A typical disputed control investigation has six possible observations.

| Stage | Minimum support |
|---|---|
| Physical press | Direct input observation or attributed driver report with time uncertainty. MARK receipt alone cannot timestamp the switch. |
| Plugin receipt | Matching action log or explicitly identified callback. A dashboard image of a button is insufficient. |
| Authority decision | Specific CORE admission/refusal and reason for that request. Missing records remain unknown. |
| Dispatch attempt | Corresponding transport audit, including abort or partial send. A successful local call only describes that transport. |
| Simulator acknowledgement | Independent matching simulator response or confirmed state change with identity and timing. Flag unverified delivery explicitly. |
| Physical outcome | Subsequent measured effect, for example actual serviced fuel from the owning subsystem or matched native evidence. A request, ticked box or target is insufficient. |

Use [PitCommand audit fields](SimHubLogMessages.md#L64) and [CORE 033 findings](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8221442589) for interpretation. These stages describe existing activity. Test Director never generates a command to fill an evidence gap. For MARK, operational stages are inapplicable. A file write is a separate diagnostic outcome.

### Browser evidence

[030C standby](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8183295804) demonstrated both Quick Run views and reconnect, with blank captured native WPF content. [Supervised replay](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8184878368) produced correlated Strategy and Engineer samples. [030E](https://github.com/Lalabot77/LalaRaceAssist/blob/4247f5dd0df6403021310b763936a77961b9931b/Docs/Internal/Racing_DEV_030E.md) also shows why a final screenshot before score settlement cannot certify the settled value.

Start by importing private paired images. Later, qualify a separate local browser capture worker limited to the two approved pages, with no simulated clicks or navigation during a drive. For each pair store the triggering receipt, page and build, viewport, start/end time per image, measured skew and a changing clock or other liveness indicator. Require a test-specific skew bound and matching segment. Flag a late, stale, blank, missing or wrong-page image individually. A delayed capture depicts its actual interval. It cannot recover what preceded MARK. Browser renders do not establish native output, physical monitor contents, touch operation or driver visibility. Physical capture remains unqualified.

**Export.** Include run identity, scope and versions, evidence coverage and gaps, timeline, expected versus observed per attempt with units, manual versus objective outcomes, discrepancy references and proposed retest list. Keep raw logs, telemetry, images, machine paths and identifiers private. Export a redacted derivative for sharing only after review. Set bounded retention and disk budgets before a run. Never delete original evidence automatically.

## Scope and recommended sequence

**A · Minimum useful version.** Landscape browser, editor and JSON cards, optional offline speech, touch and spare physical inputs, single-owner wheel MARK observation, latest qualified values from existing evidence with age, timestamped ledger, simple automatic and manual progression, results, private import and report. Start with local display and existing recording references. The integrated minimum needs a local evidence reader and background input path. File-only HTML delivers a useful subset. If no qualified live parameter is available, show the last timestamped sample or unavailable and restrict progression accordingly.

**B · Practical follow-up.** Secured second-device control if required, qualified low-rate adapter for properties unavailable in files, alternative SimHub button actions, optional non-activating window, automatic paired browser captures and better recording navigation. Bring tablet networking into A only if a separate device must control the shared run from day one.

**C · Defer.** New high-frequency telemetry, pre/post buffers, continuous visual recording, physical monitor capture, advanced analysis, adaptive testing and unattended operation. Reopen a data-rate request only with a named missed requirement, measured gaps after existing evidence is exhausted and a separate performance review. Replay automation stays with WORKFLOW 002.

| Stage, each separately authorised | Independent exit evidence |
|---|---|
| 1 · **WORKFLOW 004B — Standalone Test Cards and Session Report** (proposed first allocation). New Cloud worktree from then-current approved independent tooling base. Offline files and synthetic cases only. | With networking off and no SimHub, create, duplicate, reorder, disable, reload and run a card. Verify acknowledgement, retry, hold, manual verdicts, local timed wait and download/reopen. Reproduce the same decisions from fixed event input. Check stale, duplicate, malformed, out-of-order and missing evidence, boundary times and no command vocabulary. Review landscape readability with the owner. |
| 2 · Local evidence and REVIEW, offline fixtures first | Add the single user process, local-only interface, durable ledger, MARK parser, Snapshot and Monitor readers, recording and image references. Demonstrate two receipts with one capture, a simultaneous PER LAP column, Debug off, partial and rotated files, clock jump, 0:0 restart, stalled inputs, disk full, crash recovery, stale clients and read-only OBSERVE. Confirm redacted report round trip and no production dependency. |
| 3 · Windows controls, sound and display | Build Windows components separately with the applicable Visual Studio MSBuild, .NET Framework 4.8 and C# 7.3 constraints. Test real HID reports, button conflicts, loss/reconnect, browser backgrounding, no focus change, speech cancellation, mute and routing. Check second-device authentication and isolation only if selected. Reject unexpected origins, expired sessions and replayed intents. |
| 4 · Separately reserved Windows / SimHub observation | Verify exact plugin, host, package and binding identities and recovery baseline. Compare production alone against the companion reading existing sources. Prove no duplicate capture, PER LAP continuity, no changed settings or assignments, no command path and clean removal. Qualify actual timestamps, read sharing and any optional adapter separately. Use [host protections](SimHub_Replay_Testing.md) for any later supervised replay, continuous recorded 1× for timing. |
| 5 · Owner acceptance | In a separately approved private controlled session the owner confirms usability, foreground retention, evidence agreement, spoken timing and manual override. Separately establish silent passive connected OBSERVE and review matched recordings. No directed competitive testing. Require owner review of gaps, performance and resulting report before operational use. Replay evidence alone cannot close this gate. |

**Why keep the existing cadence?** The [CORE 018A isolated sweep](../../Tools/Snapshot/README.md#why-the-limit-stays-at-8-mib) measured a 31.68 ms median and 58.96 ms p95 for a rolling-only call starting at 8 MiB. These are historical synchronous writer costs, not observed frame losses or Test Director benchmarks. Prefer selected groups, existing markers and PER LAP. Avoid repeatedly reading whole wide files during driving. Coalesce file changes and defer large comparisons until REVIEW.

**Performance gate.** Agree budgets before trials. Use matched baseline, companion idle, active observation and worst intended controls/capture loads on the same host and build. Compare simulator frame-time distribution and stalls, SimHub callback duration, gaps and dropped observations, action-to-display and speech latency, CPU, private memory growth, queue depth, disk latency, bytes per hour and lowest free space. Record p50/p95/p99 and worst observed delays with run duration. Include a race-length soak, slow storage, stalled browser and disconnected tablet. If callback instrumentation is unavailable, record the gap and refer measurement to CORE. No blocking I/O, speech, browser work or waiting in a host callback. Disable optional capture first under pressure, mark lost evidence and suspend dependent scoring. Stop the companion if driving responsiveness is affected.

## Ownership and decisions

WORKFLOW owns the companion, controls, display, evidence and development adapters. Keep it outside `LaunchPlugin.sln`, `LaunchPlugin.csproj`, plugin discovery, autostart, `LalaRaceAssist.VersionManifest.json`, dashboard packages and production payloads. Later check actual package contents and run production alone with the companion, Development Tools, network and Codex absent. Any separately approved SimHub adapter is development-only, removable and has no dependency back from production. No profile writes, second authority path, replay campaign reuse, automatic reset, vehicle actuation or session management. Failure or removal must leave the original controls and recording behaviour intact.

**Owner decisions that affect delivery**

1. Accept the staged offline-first scope and, after technical review and programme clearance, explicitly authorise 004B or keep implementation deferred. No allocation follows automatically.
2. Confirm whether a separate tablet must control the same run immediately. Default to a fourth monitor or attached touch display and spare wheel controls, with no LAN listener.
3. Confirm whether touch MARK may be a local note. If a true production Snapshot is required from touch, qualify one supported SimHub route before promising parity. Confirm available spare buttons and audio route at Windows preflight, without changing the owner's profile here.

No shared CORE interface is a prerequisite for 004B. Route the latch documentation discrepancy to #954. Require a separate CORE decision only for stronger evidence guarantees. Preserve 003 HOLD, 002IB6A offline work and all existing production gates. The explicit 004A assignment does not approve 005 or the proposed governance transition. Reconcile the WORKFLOW row and shared documentation by stream before any future integration.

## Verification of this investigation

- Compilation not performed. No project, build input or DLL changed.
- Automated logic tests not performed. No executable application, prototype or test engine exists in this change.
- Static review covers source and document references, Git identities, example JSON structure, links and documentation-only scope. Integration and runtime feasibility remain unqualified.
- Manual SimHub verification not performed. No installed host, simulator, desktop or laptop allocation, deployment or profile change.
- Property Snapshot list reviewed: yes, [group routing](../../LalaLaunch.cs#L17047) maps Debug to Raw Debug, Fuel and MonitorSystem to Fuel/Strategy and RE to Car/Opp/H2H. No exports, groups, cadences or actions changed.

Internal documentation only. No change to RepoStatus, subsystem contracts, inventories, user guidance or release notes is warranted by a proposal. Retain the independent draft, branch, worktree and conversation through technical and owner review. No merge or release recommendation.

RETURN TO: Workflow & Tools Management
