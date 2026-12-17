# TASK 011 — Runtime, priority and cancellation

## Current path

1. LaunchPlugin.csproj includes MessagingSystem.cs and Messaging/*.cs. LalaLaunch registers MsgCx and legacy properties before building MessageEngine and attaching MSGV1 outputs (8319, 9046–9074). MessageDefinitionStore supplies definitions. OrdinalIgnoreCase ToDictionary runs outside its catch. BuildEvaluators maps IDs to evaluator instances, shared per evaluator ID. RegisterMissingEvaluators logs a startup summary and publishes evaluator-to-message pairs. Blank evaluator IDs skip evaluation.
2. In the elapsed ≥250 ms group (LalaLaunch 12957–12976), any traffic switch enables MessagingSystem.Update. Otherwise only its timers run, potentially leaving old traffic text. MSGV1.Tick runs in either branch. This cadence depends on callbacks. GameData is passed but Tick reads a new SignalProvider with live plugin accessors and PluginManager.GetPropertyValue instead. Exceptions, missing values and failed conversions normally become failed reads.
3. See [register](Register.json) for owner → actual predicate → token and definition. Example: PitEngine/LalaLaunch marker capture → ConsumeTrackMarkerCapturedPulse → Eval_TrackMarkersCaptured → trackmarkers.captured → latch normalized track key → Low both lanes for 4000 ms unless cancelled. Reset clears that latch. Evaluation occurs before cooldown/suppression, so a consumed edge or latch may never display.
4. A true evaluator return attempts activation. Cooldown and suppression precede create/update. Text comes from result or template, then ID if blank. Only {token}, {XXs}, {XXm}, {PXX}, {XX Laps} are replaced with a nonempty token. Position substitutes P plus rank first. Local yellow retains literal {dist to incident ahead}. Missing templates can break direct evaluator string operations.
5. Each tick processes timed clears then publishes selections. LalaLaunch uses ManualRecoveryReset on token and session-type transitions (12068–12095, 13139–13155) and manual paths including PrimaryDashMode. ResetSession clears active, cooldown, suppression, shown history and outputs, plus resettable push and marker latches. It does not reset rank history or last press. MissingEvaluatorsCsv disappears until reconstruction even though placeholders remain. No rewind clock in the engine.

## Observed selection versus documented intent

The notes call for High > Med > Low, walking the stack and double clear. Actual priority values are 90/50/10. MessageEngine.SelectCurrentForDash sorts descending priority then descending LastUpdateUtc. Every continuing match refreshes at the same tick time. A tie falls through to enumeration order. Source tests observe first insertion on .NET 8. Framework dictionary ordering is no durable tie contract. Newly updated peers can outrank old pulses.

Each lane independently takes its first enabled row. Higher priority interrupts immediately. A displaced row stays active, ages while hidden and can return with remaining lifetime. No paused timer, replay queue or visible-time guarantee. ActiveCount and StackCsv include all active entries in arbitration order, even when hidden. The private last-shown list is different.

|Mode or event|Current behavior|
|---|---|
|DelayThenClear|Positive ActiveUntilDelayMs sets one deadline at activation. MinOnTimeMS can postpone timed expiry only. A zero delay never schedules it. Updates do not extend it. Continuously true inputs can reappear next eligible tick after removal.|
|UntilStateChange, UntilValueIncrease, UntilValueDecrease|A false evaluation removes immediately, including on missing data. No engine comparison of value direction or minimum hold.|
|UntilManualMsgCx, UntilSessionEnd|No natural clear on false. Both can be cancelled. Reset removes both. For example BOX NOW can persist after recovery and overlap a later caution despite mutually exclusive predicates.|
|Removal|MinCoolDownMS starts at removal, including cancellation and natural expiry. No universal maximum or periodic scheduler. UTC wall time continues during pause and jumps independently of replay.|
|Overlap|Green at lap zero can activate start, clear and generic green together. Missing laps count as zero. FCY can also activate Safety Car. Level-based window, service and incident messages can repeat. Position is edge-based. Push latches once until reset or missing/non-Race session.|

## One physical action, several independent consequences

LalaLaunch.MsgCx (683–693) latches MsgCxPressed (stopwatch clears after >500 ms), calls legacy TriggerMsgCx, Rejoin override, V1 OnMsgCxPressed and Pit Fuel Control's expired pending request check. Each action callback reaches these paths even if the bool stays high. A dashboard changed() formula can also see the falling edge. There is no distinct MsgCxPressed action.

- Legacy handles one eligible lane in order. Timed silence defaults to 8 s, released on text change. State hides the current token until change. Action requests a callback and 0.5 s pulse. No production callers found for the three Publish*Message helpers. Traffic is separate. Rejoin resets during the first second and overrides for up to 30 s. This makes repeated control testing safety-sensitive.
- V1 inserts Lala then Msg at the front of a deduplicated shown list. **Msg wins a split**, even against a higher Lala priority. With neither shown it can use prior history or latest update. Single press immediately removes one ID globally and reselects. LastCancelMsgId is the latest removal by cancel. Repeated singles more than 350 ms apart walk current choices only if rows stay suppressed.
- A second press within **≤350 ms UTC** applies cancel to every remaining active ID, including hidden ones. ClearAllPulse stays true until a tick observes >250 ms. It does not wipe evaluator latches or suppression. First press counts even with nothing active. A third starts a new pair. The press timestamp survives reset.
- SilenceForDelay suppresses for positive MsgCxDelayMs. UntilSessionEnd blocks until reset. UntilStateChange compares a nonempty token ordinally on a later true evaluation. A false interval does not release the token. A constant BLUE-like token can suppress another event indefinitely with this action. Empty tokens provide no such protection. Cooldown still applies. There is no safety exemption. See [approval questions](Plan.md).
