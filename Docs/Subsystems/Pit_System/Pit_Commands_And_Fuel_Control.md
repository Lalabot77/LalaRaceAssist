# Pit Commands and Fuel/Tyre Control

[CORE 033D](../../../Tools/Command025/README.md#core-033d-local-driver-checks) extends pit service to an explicit zero pair. Positive IDs keep the existing path. Custom chat still needs two positive IDs. Missing, malformed, negative or mixed pairs cannot dispatch. A temporary observation never grants operational recovery or crew permission.

For 0:0, require the bound local user in the active roster entry, matching player and driver slots, car, track, positive session state, both on-track signals and independently cleared Live or Record. Wait for session time to advance in the same eligible observation. A first or frozen startup frame cannot qualify. The existing two-second deadline applies between advances. A new observation, disconnect, broken seat, playback, loss of host clearance or stale recovery retires the ticket and resets the anonymous controllers, including fuel mirror expectations and pending tyre AUTO evaluation. Require fresh intent. This extra reset does not change driver sampling, learning or Engineer history. A visually identical restart still needs an observable boundary such as a clock rewind, grid transition, gap or new session number.

[Racing DEV command admission](../../Internal/Racing_DEV_030A.md#observation-and-commands) adds matching SDK callback and manager evidence to the existing driver and freshness checks. Losing clearance or switching host modes retires outstanding tickets. Eligibility alone never bypasses per-control limits, AUTO provenance, service exclusion or exclusive MAX admission.

Native sends require fresh matching driver identity and explicit live mode at both action and transport. Replay, spectator and uncertain identity cannot dispatch. Loss of driver authority clears automatic controllers. Authority is checked again between transport steps and after the delayed confirmation. A role change can interrupt an in-progress send. Already delivered input cannot be recalled. Local Engineer operations have no command binding.

Validated against commit: HEAD
Last updated: 2026-06-05
Branch: work

## Purpose
This subsystem owns plugin-driven pit-lane command dispatch and command-state surfaces used by dashboards and hardware bindings.

UI/control surface note: Settings -> Fuel Strategy exposes `Fuel Data Plan Mode` (OFF=`LIVE`, ON=`PLAN`) for Pit Fuel Control DATA, and Bindings -> Pit Commands exposes `Fuel Data Cycle` (`LalaLaunch.Pit.FuelControl.CycleData`). The DATA selector is usable while idle/no live game/no profile: it persists the selected engine DATA mode and `LalaLaunch.Fuel.Refuel.DataMode` mirrors `LIVE`/`SAVED` without sending pit commands or changing refuel math.

It combines:
- built-in pit command actions (`LalaLaunch.Pit.*`),
- custom message actions (`LalaLaunch.CustomMessage01..10`),
- Pit Fuel Control (`LalaLaunch.Pit.FuelControl.*` + `Pit.FuelControl.*` exports),
- Tyre Control (`LalaLaunch.Pit.TyreControl.*` + `Pit.TyreControl.*` exports),
- short-lived command feedback exports (`Pit.Command.*`).

This is the canonical technical document for the pit/custom command stack and replaces ad-hoc split references across unrelated subsystem pages.

## Custom message metadata

The [ten dashboard bindings](../../Internal/SimHubParameterInventory.md#custom-message-buttons) use the same zero-based collection position as `TriggerCustomMessageSlot`. Slot 01 reads row 0 and slot 10 reads row 9. Each getter reads the current row, so replacement, reload and live edits need no separate cache, subscription or telemetry update. The slot setter and load normalization still own label trimming and defaults. A missing row gives an empty label and false without creating a row or saving settings.

`Configured` tests for nonblank message text only. It can remain true while idle, in replay, while spectating or with stale telemetry. Only the existing action path checks dispatch authority and publishes feedback. The metadata omits the chat text. Existing post-action `Pit.Command.LastRaw` diagnostics are unchanged.

## Fuel AUTO

**CORE 033F candidate** · [Mode table](FuelModesLogicCSV.csv) · [Inert evidence and owner card](../../../Tools/Command025/README.md#core-033f-fuel-auto)

* `ModeCycle` from MAN uses the existing ticket and source eligibility. A supported PUSH, NORM or SAVE selection arms with `AUTO REFUEL ARMED`. Preserve the last submitted whole-litre target and its existing echo window. Entry sends nothing. An unsupported target parks with `FUEL TARGET N/A`. STBY enters `AUTO REFUEL STBY` without arming.
* An eligible later lap crossing can send a changed rounded target. Unchanged targets stay silent. A deliberate source press is still a fresh request, including NORM when cycling out of STBY. It must pass its own checks. DATA changes park the source.
* `ModeCycle` in AUTO cancels locally, even in AUTO STBY. The controller disarms before any driver, target or window lookup, retires the previous decision, clears the active target and override, and reports `AUTO REFUEL CANCELLED`. The native request and fill selector are untouched. Mode follows `dpFuelFill` again. Repeated cancellation is inert. A subsequent eligible ModeCycle press is a new mode selection.
* Cycling AUTO from SAVE to STBY also works during an authority gap. It parks without leaving AUTO. Cancellation and parking retain mirror evidence for existing submissions. An echo cannot schedule a new send.
* A lap decision captures the armed selection revision and the existing driver ticket before input reads. Cancelling, parking, resetting or committing a replacement selection invalidates the revision. Each immediate post including Enter requires both permissions. No controller lock spans a host read or transport wait. Already posted input may remain in chat. An already submitted request cannot be recalled.

## Confirmed MAX and ZERO

**CORE 033E · dependent DEV candidate · no dashboard package change.** [DASH 008B proposal](https://github.com/Lalabot77/LalaRaceAssist/issues/903#issuecomment-8295112999) · [isolated checks and supervised card](../../../Tools/Command025/README.md#core-033e-request-checks).

Use exactly one press action, `LalaLaunch.Pit.FuelControl.ApplyMaxZero`. In the table below each name starts with `LalaLaunch.Pit.FuelControl.MaxZero.`. These six read-only fields belong to Pit/PitExit in Property Snapshot.

|Field|Type|Meaning|
|---|---|---|
|Next|String|MAX, ZERO or NONE. The plugin chooses the direction.|
|Eligible|Boolean|True only while a direction is available.|
|Pending|Boolean|True during admission, waiting for a request or settling. Does not promise a send.|
|State|String|ZERO, INTERMEDIATE, MAX, PENDING, AMBIGUOUS or UNAVAILABLE.|
|Outcome|String|IDLE, PENDING, OBSERVED, DENIED, FAILED or UNCONFIRMED. Last operation status can outlive the sample. Losing authority withdraws it.|
|Reason|String|Current gate, e.g. READY, AUTHORITY, STALE, TELEMETRY, REFUEL, AUTO, AUTO_UNKNOWN, SERVICE, RANGE, FULL, PRECISION, SENDING, ECHO, SETTLING, CHANGED or TRANSPORT.|

DASH owns presentation. Require coherent current live-driver MAN data, Eligible true, Pending false and a matching pair. For ZERO or INTERMEDIATE with Next MAX, show grey ZERO above blue MAX. For MAX with Next ZERO, show grey MAX above blue ZERO. In all other combinations, including missing properties or an unsupported plugin, mute both and disable the entire hit area. No second action, repeat, release event, simulated key, dashboard arithmetic or remembered direction. Keep the established pit command message area.

### Physical request evidence

Use the one-way MAX live inputs and vetoes below, including the named Offline Testing exclusion, plus current driving samples. Zero-ID **race** evidence can qualify if every guard passes. Do not infer explicit AutoFuel off from an absent property. The [033D return](https://github.com/Lalabot77/LalaRaceAssist/issues/903#issuecomment-8294683997) qualifies basic controls only. Verify native ownership before expecting the DEV button to work.

* At the existing fuel poll, compare unrounded selected `PitSvFuel` in litres with live restricted capacity minus measured `FuelLevel`. A request can exceed space. MAX means that the stored request covers the achievable fill at that instant. An exact equality of the raw represented quantities qualifies. For unequal values require separation beyond the combined capacity, fuel and request precision bounds. Overlapping intervals, full or effectively full tanks (0.05 L boundary including measurement uncertainty), insufficient +500 range, invalid restriction, disputed measurements or active service cannot offer a direction.
* Selected exact zero is ZERO. Positive quantities below space are INTERMEDIATE. OFF has no request direction. This describes the current selection only. Never use a rounded display, future burn, remaining uplift, WILL ADD, delivered fuel, mode history or `FuelSetMaxToggleState` to decide it.
* Expire the displayed offer at 1.25 s without a poll or immediately on ticket loss. Re-read the live inputs at press, require the same authority epoch, request and classification, MAN, no AUTO, no earlier unresolved operation and exclusive transport admission. MAX sends the existing `#fuel +500$` overshoot. ZERO sends the existing `#fuel 0.01$` and never disables refuelling. If native telemetry retains 0.01, it is positive and the ZERO result stays unconfirmed. The legacy alternating `Pit.FuelSetMax` (+150 / 0.01), `Pit.FuelSetZero` and one-way `Pit.FuelControl.SetMax` keep their commands and independent behaviour.
* No optimistic change or retry. A compatible changed selection within three seconds yields OBSERVED. A divergent selection, interrupted evidence or expiry cannot certify the request. Suppress repeat admission while waiting and for at least 750 ms after dispatch, then use a fresh sample. A failed attempt does not change direction. External edits can replace the selection. SENT means attempted transport only. A matching edit by the driver is observationally indistinguishable from an echo. Neither SENT nor OBSERVED proves execution, delivery or service.

### Relative adjustments

[034C candidate and evidence](../../../Tools/Command025/Relative034.md) · In a pending relative series, match the raw expected result or the exact whole-litre and observed binary32 alternatives. Apply the same check when a new press sees a pending result before the telemetry callback. An arbitrary near miss cannot qualify. MAX/ZERO, legacy absolute requests and native measurements keep their own comparisons.

Typed `Pit.FuelAdd1`, `Pit.FuelRemove1`, `Pit.FuelAdd10`, `Pit.FuelRemove10` and the short Add/Remove aliases share the same path. They remain independent of a race target. A successful attempt with a usable baseline can establish a bounded series of raw values, including subtraction down to zero. At most 32 outstanding steps share the first three-second monotonic deadline. A poll may consume an ordered prefix or a coalesced result. No timer alone hides an edit. No failed step adds a claim. Missing observations cannot synthesize zero. No guessed clamp or display rounding can establish attribution.

A compatible change keeps the attempt message while relinquishing the prior source and cancelling AUTO ownership as for manual takeover. Partial, clamped or uncertain changes use neutral `FUEL REQUEST CHANGED`. Divergent edits retain normal takeover, including a raw edit within a displayed litre. No input stream identifies the author of a coincident edit. Ordered expectations expire, are consumed or are retired on conflicting evidence, other fuel operations, DATA or manual standby selection, reset and authority changes. Free-form fuel/clear macros invalidate typed attribution and retain their separate positive-ID authority. A concurrent typed adjustment or DEV press is refused while the other is sending. Legacy shared admission and existing one-way MAX exclusivity remain separate.

## One-way MAN MAX

[CORE 024A fixture and acceptance gates](../../../Tools/PitMax024/README.md) · [Driver binding guide](../../Features/Pit_Assist.md#one-way-max)

Bind one press to **`LalaLaunch.Pit.FuelControl.SetMax`**. Gate both visibility and enabled state with the existing live-driver and session guards and `Pit.FuelControl.Mode == 1` (`ModeText == MAN`). Keep unknown states disabled. The plugin enforces eligibility even for hardware presses. Use `Pit.Command.Active`, `DisplayText` and `Severity` for feedback. No fallback to a stored second action, toggle phase prediction, automatic enable, mode cycle or dashboard-side litre calculation. Older builds retain the accurately labelled MAX / ZERO toggle and dedicated ZERO.

- A press reads fresh command authority before telemetry. Require the same epoch after reading, at raw dispatch and throughout the direct transport. Offline Testing, suppressed contexts, replay, observer and stale identities cannot send.
- MAN requires enabled `dpFuelFill`, explicitly disabled `dpAutoFuel` and no plugin AUTO ownership. SOURCE STBY, PUSH, NORM and SAVE and either DATA selection are eligible. A press leaves selection, override hysteresis and `Pit.Command.FuelSetMaxToggleState` alone.
- Use the existing live capacity calculation with its restriction required. Accept DriverInfo or the existing live GameData base with a valid DriverCarMaxFuelPct. Do not use the planner, last-valid cap or an assumed unrestricted multiplier. Require finite nonnegative measured FuelLevel within that capacity and finite nonnegative PitSvFuel. Genuine zero is valid. At or below 0.05 L space publish `FUEL MAX` without sending. The raw request may exceed headroom. Neither WillAdd nor remaining delivery is a replacement command amount.
- Service must be explicitly inactive and outside the stall. Require undisputed pit observation, no open CORE 022 measurement or refuelling indication, and a clear phase (None, EnteringPits, ApproachingBox or ExitingPits). Hold all in-stall edits, missed box, departure from the box and ambiguous transitions pending STRATEGY 020B. These are read-only vetoes.
- Each eligible invocation sends the existing positive override payload `#fuel +500$` once through ExecuteRawPitCommand. MAX has exclusive access during the native chat sequence. A collision fails immediately as transport-busy. Legacy sends retain shared access with each other. No queued command or retry.
- `MAX REQUEST SENT` means attempted delivery only. Failure retains the existing reason and severity. A successful attempt supersedes an earlier pending numeric target and starts normal 900 ms mirror suppression. No MAX litres are inferred for LastSentFuelLitres or a pending expectation. The previous numeric confirmation expiry remains 3000 ms from queueing for numeric sends. Subsequent external changes still use normal MFD takeover, including a possible STBY remap after a late change. Raw MAX acknowledgement, saturation and timing require live evidence.
- Apply [Fuel Model permission and measurement checks](../Strategy/Fuel_Model_Subsystem.md#capacity-and-measurement) on the press. Missing, nonnumeric, nonfinite, nonpositive, greater than 100 or sub-1% restriction evidence blocks MAX. A nominal 1% is eligible at the source precision. Do not infer permission from READY, LIVE, an estimated space or a completed numeric send. MAX is independent of burn and DATA readiness.
- Withhold MAX when free space could be 0.05 L or less after accounting for representation of the base, restriction, capacity arithmetic and raw fuel. Retain the strict over-cap veto. This check cannot grant permission or change the stored litres. [Boundary coverage](../../../Tools/PitMax024/Integration.md#precision-boundaries).

## Combined numeric control

The [024B integration](../../../Tools/PitMax024/Integration.md) preserves the command epoch across preparation. Explicit exclusive dispatch applies only to SetMax. Other ticketed commands retain shared admission.

The selected numeric source needs a measured, current sample with matching DATA and a valid runtime requirement for that row. Retain the existing SAVED profile pair and guard logic. A missing request alone does not disprove Current. An unsupported target uses an internal invalid value, displays N/A while selected and cannot dispatch or replace committed AUTO. A genuinely balanced supported target can still send zero. Recovery needs a new deliberate press or an independent eligible AUTO lap decision. No queued work.

## Inputs (source + cadence)
- Driver actions from SimHub Controls & Events / dash touch bindings.
- Live telemetry/state confirmation inputs used by stateful pit toggles (fuel/tyres/repair/auto-fuel).
- iRacing process/window availability for plugin-owned direct window-message transport.
- Pit telemetry seams used by fuel-control ownership/cancel logic:
  - requested pit fuel (`PitSvFuel`),
  - MFD fuel-enable truth (`dpFuelFill`),
  - iRacing AutoFuel state,
  - `Telemetry.IsOnTrackCar` lifecycle edges.
- Declared wetness + tyre-related telemetry for Tyre Control AUTO mode.

## Internal state
### Command transport state
- Transport is plugin-owned and fixed to the direct iRacing window-message path (`postmessage`). Users no longer choose a transport mode in Settings.
- Legacy foreground `SendInput` and Auto fallback are no longer part of the normal user workflow or dispatch path.
- Direct-path sequencing state is retained to avoid unsafe duplicate-open behavior after bounded direct-path aborts.
- Last action/raw command strings for bounded diagnostics (`Pit.Command.LastAction`, `Pit.Command.LastRaw`).

### Feedback state
- Manual service admission failure shows `PIT CMD LOCKED` before a requested mode can appear. Expired or replaced tickets cannot publish late success. STRAT in MAN stages the next row until the send succeeds. An unsupported row leaves STBY with a single `FUEL TARGET N/A` warning. Neither rejection replaces LastRaw. Existing armed AUTO retains its committed row on target rejection.
- Valid balanced fuel may send `#fuel 0`. Manual numeric, relative, mode and tyre send labels use `SENT` for local submission only. Check native selections separately. A lower-priority success can be hidden by a warning for the remainder of its existing hold.
- Short-lived command feedback text/active latch (`Pit.Command.DisplayText`, `Pit.Command.Active`).
- `Pit.Command.Active` is a restartable visibility pulse: every feedback publish re-arms the active window, including repeated identical `Pit.Command.DisplayText` values.
- Active hold window is owned in `PitCommandEngine` and is currently 3000 ms (`MessageHoldMs`).
- Severity is owned/published with feedback in `PitCommandEngine`:
  - `Pit.Command.Severity` (`0=None`, `1=Info`, `2=Advisory`, `3=Caution`, `4=Warning`)
  - `Pit.Command.SeverityText` (`None`, `Info`, `Advisory`, `Caution`, `Warning`)
- Severity-priority publishing rule (owned inside `PitCommandEngine` feedback publisher):
  - if no feedback is currently active, publish normally;
  - if feedback is currently active and new severity is higher/equal, replace immediately and restart hold;
  - if feedback is currently active and new severity is lower, suppress the new feedback and keep the current message/hold unchanged.
- Dash severity visual contract:
  - Severity 0 None:
    - no display
  - Severity 1 Info:
    - black background
    - white text
    - no blink
  - Severity 2 Advisory:
    - black background
    - cyan text
    - no blink
  - Severity 3 Caution:
    - yellow background
    - red text
    - no blink
  - Severity 4 Warning:
    - red background
    - yellow text
    - blink for 1 second at 750ms
- Driver-facing failure feedback is specific where existing code paths can distinguish the source; all remain `Warning` severity:
  - `PIT CMD WINDOW FAIL` = no usable iRacing process/main window,
  - `PIT CMD CHAT FAIL` = chat-open stage failed after a window was resolved,
  - `PIT CMD SEND FAIL` = empty/invalid command text or text/submit transport failure after a usable window/chat path exists,
  - `PIT CMD CONFIRM FAIL` = stateful built-in command was sent but before/after telemetry could not confirm the expected toggle state,
  - `PIT CMD TIMEOUT FAIL` = reserved/documented failure text, but not currently emitted because no existing generic failure publish path has a true timeout distinction.
- Reset seams that clear command feedback now clear:
  - `Pit.Command.DisplayText` to empty,
  - active pulse window,
  - severity to `0` / `None`.
- Stateful-toggle before/after verification status (effect-confirmed vs attempted-only).

### Pit Fuel Control state
- DATA state (`LIVE`/`PLAN`) that selects the burn-assumption basis for `PUSH`/`SAVE`.
- Source state (`STBY`/`NORM`/`PUSH`/`SAVE`) and AUTO arming semantics.
- Mode state where AUTO is plugin-owned; non-AUTO mode mirrors MFD truth (`OFF`/`MAN` from `dpFuelFill`).
- Target litres and override-active semantics for command generation.
- DATA defaults to `LIVE` on session/control reset. Changing DATA always forces `SOURCE=STBY`, disarms AUTO, and sends no fuel command.
- `SOURCE=PLAN` has been retired. The one-release compatibility action `Pit.FuelControl.SetPlan` now maps to `DATA=PLAN` + `SOURCE=STBY` and publishes `FUEL DATA PLAN`.
- Legacy `Pit.FuelControl.PushSaveMode*` compatibility exports/actions remain removed; issue #698 cleanup confirmed no live `PushSaveMode`/`PushSaveModeText` exports or legacy cycle action are present. Use `Pit.FuelControl.Data*` only.
- `NORM` now follows DATA like `PUSH`/`SAVE`: `DATA LIVE` uses runtime/live stable normal target; `DATA PLAN` uses planner/profile normal target. `PUSH`/`SAVE` behavior is unchanged (`LIVE` selects live push/save targets; `PLAN` selects planner/profile memory push/save targets with the existing guarded fallback behavior).
- Fault export state (`Pit.FuelControl.Fault`) for post-settle selector disagreement diagnostics only (`0/1/2/3` contract). Plugin-owned requested-fuel expectations now have a bounded confirmation expiry: after the existing post-send suppression window plus a short confirmation allowance, a still-unconfirmed `PitSvFuel` mismatch is treated as external/manual MFD takeover, clearing the stale pending request and fault for that tick rather than latching a long-lived request fault.

### Tyre Control state
- Mode state machine: `OFF -> DRY -> WET -> AUTO -> OFF`.
- Single-send model: each driver action or AUTO correction sends at most one tyre command.
- Command model: `OFF => #cleartires$`, `DRY => #t tc 0$`, `WET => #t tc 2$` (transport normalizes trailing `$`).
- Truth-mirror requested-compound family mapping uses telemetry `PitSvTireCompound` semantics (`0 => DRY`, `1 => WET`), which are intentionally separate from outgoing chat command values.
- One short settle hold (1.0 s) after plugin-issued tyre commands before truth reconciliation/cancel checks.
- Outside AUTO, plugin mirrors known MFD truth and does not fight manual pit-menu tyre changes.
- Fault export state (`Pit.TyreControl.Fault`) for post-settle selector disagreement diagnostics only (`0/1/2/3` contract).

## Calculation blocks (high level)
1. Receive an action from plugin-owned binding surface.
2. Resolve built-in pit/custom/fuel-control/tyre-control command intent.
3. Dispatch via fixed plugin-owned direct window-message transport.
4. Publish feedback + diagnostics:
   - stateful built-ins use effect confirmation when available,
   - custom/raw/stateless built-ins are transport-attempt only.
   - all pit/fuel/tyre/custom feedback severity classification is centralized in `PitCommandEngine` (dash consumers should not parse text for behavior).
5. Maintain Pit Fuel Control ownership rules:
   - AUTO can cancel on external requested-fuel or MFD-enable edges,
   - lifecycle resets (`IsOnTrackCar` edges, iRacing AutoFuel ownership, session suppression) force inert/disarmed safety state.
6. Maintain Tyre Control enforcement:
   - OFF sends one clear command (`#cleartires$`) and uses settle-hold before reconciliation,
   - DRY sends one combined command (`#t tc 0$`),
   - WET sends one combined command (`#t tc 2$`),
  - AUTO follows declared wetness (`false => DRY`, `true => WET`),
  - entering AUTO is feedback-only (`TYRE CHANGE AUTO`) and does not blindly send,
  - if AUTO initial evaluation occurs while tyre truth is unknown, initial evaluation remains pending (no send, no desired-state latch) until truth becomes known,
  - AUTO sends one correction command only when known MFD truth disagrees with declared-wet target (`TYRE AUTO CHANGE DRY/WET`),
  - once known truth is available for that first evaluation, AUTO either sends one correction on mismatch or clears pending with no send on match,
  - outside AUTO, known MFD truth remaps mode (`OFF`/`DRY`/`WET`) with no corrective command send and passive mirror wording only (`TYRE OFF` / `TYRE DRY` / `TYRE WET`) when the mirrored mode actually changes,
  - after a raw tyre send failure, a short failure-hold window suppresses only passive truth-mirror feedback publication so the warning remains visible; truth-mode remap still occurs,
  - manual commands show `TYRE OFF SENT`, `TYRE DRY SENT` or `TYRE WET SENT` only after submission,
  - AUTO manual takeover feedback is `TYRE AUTO CANCELLED`,
   - unknown/ambiguous tyre truth is held fail-safe (no mode flip, no send),
   - raw-send failure feedback is owned by `PitCommandEngine`, preserving specific `PIT CMD WINDOW FAIL` / `PIT CMD CHAT FAIL` / `PIT CMD SEND FAIL` text with no timeout-resend loop.

## Outputs (exports + logs)
Canonical export names live in `Docs/Internal/SimHubParameterInventory.md`; key families:
- `Pit.Command.*` (display text, active, last action/raw, max-toggle state),
- `Pit.FuelControl.*` (data, source, mode, target, override, fault),
- `Pit.TyreControl.*` (mode text/state + fault).

Fault export contract (diagnostic/visual only):
- `Pit.FuelControl.Fault`: `0=None`, `1=Mode fault`, `2=Source/request fault`, `3=Mode + Source/request fault`. Stale plugin-owned requested-fuel expectations expire after the bounded confirmation window; expiry is handled as manual MFD authority takeover and clears the stale request/fault without changing fuel math or sending a command.
- `Pit.TyreControl.Fault`: `0=None`, `1=Mode fault`, `2=Source/request fault`, `3=Mode + Source/request fault`.
- Both exports intentionally suppress evaluation during each subsystem’s existing post-command settle/suppression windows to avoid normal latency flash. Pit Fuel Control also exposes MsgCx as a no-command recovery check that routes already-stale/expired pending requests through the same external/manual takeover handling as telemetry expiry; it is not a live fault clear and not a normal pending-command cancel.
- Both exports compute from final post-tick state after mirror/remap/cancel handling; they are not latched from pre-remap state.
- During intentional same-tick mirror/remap/cancel transitions (external mirror, truth-mirror, AUTO cancel), fault export is suppressed to `0` for that tick to avoid one-tick false non-zero flashes.
- Fuel request-fault evaluation is ownership-gated (`AUTO`/armed ownership only), and external mirror/takeover handling clears pending owned mirror expectations so stale request ownership cannot leak after surrender.
- Tyre AUTO correction-send ticks are explicitly fault-suppressed (`0`) in the same tick as correction issue, and settle-window gating is evaluated from post-handler state.
- `Pit.TyreControl.Fault` additionally suppresses DRY/WET evaluation when requested-compound truth is present but cannot be mapped to a known dry/wet family (unknown/unmappable truth => `0`).
- Fault exports never trigger command sends/retries/corrections.

Canonical log wording and meaning live in `Docs/Internal/SimHubLogMessages.md`; key themes:
- transport mode/attempt path (`postmessage` vs `sendinput`),
- fallback reason context and suppression cases,
- effect-confirmed vs unverified delivery semantics,
- tyre compound attempt + single-window confirmation diagnostics.
- Fuel Control action-path diagnostics:
  - `LalaLaunch` Fuel Control action entry logs are intentionally emitted (`PitFuelControl* action received`) to prove SimHub binding reached plugin action methods;
  - `PitFuelControlEngine` entry snapshots (`entry action=... mode=... source=... suppressReason=...`) are gated by master `Enable debugging mode` plus child `Enable Debug Logging` for focused ownership diagnostics;
  - blocked/no-send branches preserve always-on evidence for serious cases (`snapshot-null`, `target-invalid`, `send-failed`) while benign ownership/mirror/suppression churn (`suppressed:<reason>`, `off-hard-guard`, `source-stby`, `auto-not-armed`, `lap-cross-no-material-delta`, `iracing-autofuel-ownership`, `external-mirror-change`, `owned-mirror-consumed`) is emitted only when master `Enable debugging mode` and child `Enable Debug Logging` are both enabled, and remains transition/rate-limited;
  - telemetry suppression diagnostics are transition/throttled `Enable Debug Logging` details (no per-tick spam), with explicit always-on suppression-clear transition logging.
- tyre mode transitions, one-shot command sends, and truth-mirror / AUTO-cancel reasons.

## Command expiry and recovery

DriverAuthority checks the outgoing bound frame under its lock when replacing it. At two seconds without session-time advancement that frame is stale. The next fresh binding retires the old command epoch even when no callback or getter reported expiry. A change in spectator evidence also invalidates the ticket, including unknown solo spectator state. Regular advancing updates keep the ticket if identity and authority remain valid.

A manual press carries its initial epoch through built-in inputs, custom slot reads and manual fuel/tyre preparation. Configuration permission alone cannot authorise a send. Transport checks the ticket before Escape, T, each character and Enter. Toggle confirmation checks again after the wait and after the telemetry read. On authority loss, no retry or cleanup input is queued. Already posted keys cannot be recalled. A fresh deliberate press can proceed once eligible.

An armed AUTO fuel controller continues to use its committed source during a manual selection. If the ticket expires, a concurrent or later lap crossing cannot inherit the rejected selection. New AUTO decisions capture authority before reading their inputs. The prior positive-ID continuity rules still apply. Anonymous authority boundaries also retire AUTO. Existing feedback still distinguishes window, chat, send and confirmation failures. See [CORE 025C](../../../Tools/Command025/README.md) for the offline boundary and held MAX integration.

## Dependencies / ordering assumptions
- This subsystem owns transport + command dispatch and must remain the only authority for pit/custom command sends.
- Dashboards are consumers only; they should bind plugin actions and read exports, not reimplement command logic.
- Fuel planner/runtime fuel math remains outside this subsystem; pit command/fuel-control uses those outputs but does not redefine fuel model behavior.
- `Fuel.Refuel.*` and `Fuel.Delta.AfterStop.Selected` are owned by Fuel Model runtime logic; this subsystem provides DATA/SOURCE state inputs (`LIVE/PLAN`, `NORM/PUSH/SAVE/STBY`) as read-only selectors only. `SOURCE STBY` remains command-neutral and advisory NORM for selected-delta projection. Pit command transport/send behavior does not own or mutate these fuel-runtime semantics.

## Reset rules
- `Telemetry.IsOnTrackCar` edge transitions reset Pit Fuel Control ownership state and Tyre Control mode to safe defaults.
- Session/lifecycle reset seams clear short-lived command feedback and stale command state.
- External ownership events (for example iRacing AutoFuel) force Pit Fuel Control to inert/disarmed state.

## Failure modes / edge cases
- No usable iRacing process/window: command send attempt fails and feedback/log surfaces should make this visible.
- Direct transport partial-state uncertainty fails closed for that press; there is no legacy fallback retry.
- Chat-open leak prevention is explicit in direct transport: command transport force-sends `Esc` before `T` so stale-open chat does not absorb the opener key into outgoing raw/custom command payload (`t#...` / `tt#...` corruption).
- Transport success for custom/raw/stateless commands is attempt-only; in-sim effect is unverified by design.
- Tyre control has no resend loop: each target change/correction sends once at most, with a 1.0s settle hold and truth-following remap outside AUTO.
- Tyre command failure feedback is owned by the raw command engine when raw send returns false, and passive truth-mirror feedback is briefly suppressed after send failure so the specific failure text is not immediately overwritten.
- External pit-menu edits can cancel AUTO once and force safety recovery state in fuel control.
- Fuel Control mode ownership is explicit-command only (no internal `Pit.ToggleFuel` use):
  - suppression gate is now reserved for truly invalid snapshot contexts (`no-plugin-manager`, `no-session`) and does not blanket-block active in-car/offline-testing pit-control button use;
  - `OFF -> MAN` explicitly sends MFD refuel ON (`#fuel$`) and then mirrors MAN truth (`Source=STBY`, AUTO disarmed);
  - OFF is a hard guard: `SourceCycle`/`SetPush`/`SetNorm`/`SetSave` send nothing and hold `OFF STBY`;
  - DATA actions (`SetDataLive`, `SetDataPlan`, `CycleData`, and legacy `SetPlan`) never send fuel commands; they publish `FUEL DATA <LIVE|PLAN>` and force `SOURCE=STBY`;
  - `MAN -> AUTO` arms a supported committed source locally. STBY stays parked. See [Fuel AUTO](#fuel-auto).
  - Leaving AUTO cancels local authority and returns to STBY with native MAN/OFF truth. Only the separate manual fuel control changes the native selector.
  - AUTO source sends (`SourceCycle`/`SetPush`/`SetNorm`/`SetSave`) use AUTO feedback wording (`AUTO REFUEL SET <SRC> X L`) and AUTO over-space wording (`AUTO FUEL <requested>L >MAX`), while MAN over-space wording is `<SRC> <requested>L >MAX SENT`;
  - Source cycle order is `STBY -> NORM -> PUSH -> SAVE -> STBY` in both MAN and AUTO; landing on `STBY` is a no-send parked state.
  - diagnostics-only instrumentation now logs every action-path early return reason before returning; command payload semantics remain unchanged.
  - External MFD/fuel-request changes are mirror-only:
    - while in AUTO, plugin sends nothing and publishes `AUTO REFUEL CANCELLED BY MFD`, then mirrors to `OFF STBY`/`MAN STBY` based on MFD truth;
    - while in MAN/OFF, plugin sends nothing and mirrors with `REFUEL SET OFF BY MFD`, `REFUEL SET ON BY MFD`, or `FUEL CHANGED BY MFD`;
    - MAN-owned plugin sends are tracked so delayed telemetry echoes are consumed as owned mirror updates (not reclassified as external MFD takeover).
    - Pending owned-mirror expectations are expired only on no-change ticks when observed telemetry already matches expected values, so same-tick owned ON/OFF transitions are consumed first and not misclassified as external MFD edits.

## Test checklist
- Bind and press representative built-in pit actions from SimHub Controls & Events.
- Confirm representative pit/custom/fuel/tyre commands dispatch via direct postmessage and fail visibly with `PIT CMD WINDOW FAIL` when no usable iRacing window exists.
- Confirm Fuel Control mode/source actions stay on explicit raw-command attempt semantics (single attempt, no retries/poll loops).
- Confirm Pit Fuel Control AUTO cancel triggers on external fuel request and MFD enable changes.
- Confirm Tyre Control mode cycle order and AUTO wet/dry switching follow declared-wet authority.
- Confirm `IsOnTrackCar` edges reset fuel/tyre control states to safe defaults.
