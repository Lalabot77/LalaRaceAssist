# Strategy

For both race formats the planner estimates separate overall leader and player crossings, including necessary fuel stops. The [expected deficit](../Subsystems/Strategy/Fuel_Planner_Tab.md#expected-laps-down) uses those racing distances. The first three sustained losses appear in the breakdown. See [timed fuel coverage](../Subsystems/Strategy/Fuel_Planner_Tab.md#timed-finish-and-fuel-coverage) for ties, surplus and conditional visits.

Lap-limited plans stop at the first eligible player crossing, capped at the winning distance. Matched pre-race advice uses the funded lap count. Fuel carries forward between stops. A finishing reserve can require an extra visit, in which case the planner balances the last two stints within tank limits. See [Reading a lap-limited plan](../Features/Strategy_System.md#reading-a-lap-limited-plan).

Strategy is where you turn a race format into a plan you can actually drive. It brings together the selected profile, track data, race length, fuel assumptions, pit service rules, and live context so the dashboard can answer practical questions: can you make the stint, when is the window, and how much margin do you have?

Strategy offers LIVE and MANUAL planning layouts. LIVE uses detected identity and valid current-session inputs, with profile/preset fallbacks where defined; invalidated live lap/fuel/condition data is not treated as current. Track Condition Auto waits for valid live tyre-condition telemetry, while Dry/Wet are explicit overrides. MANUAL keeps planner inputs independent of session detection, starts with a deterministic Dry condition, and offers only Dry/Wet. LIVE is the default after each SimHub restart; MANUAL is an in-memory choice. Presets remain useful in both modes.

Pit service regulations are a manual Strategy assumption. Pick Default, IMSA, or NEC because that is the rule set you intend to model, not because you expect the plugin to guess it from the series name. Once the session starts, let fuel confidence settle before you react to every small movement in the numbers.

Verify **Pit Drive-Through Loss** against the track profile after a clean practice stop. [Lock a reliable value](../User_Guide.md#establish-and-lock-pit-lane-loss) in Profiles. Review any deliberate Strategy edits before Save All, since a manual change can replace the stored seconds.

Trust Strategy when the profile, race length, pit rules, contingency, and live confidence all match the race you are in. Question it when a preset was applied to the wrong format, a profile value was learned from bad data, live confidence is still immature, or the race definition does not match the server.

For the practical workflow, continue with [Strategy System](../Features/Strategy_System.md) and [Fuel Guidance](../Features/Fuel_Guidance.md). Technical planning ownership lives in [Fuel Planner Tab](../Subsystems/Strategy/Fuel_Planner_Tab.md) and runtime fuel logic lives in [Fuel Model](../Subsystems/Strategy/Fuel_Model_Subsystem.md).
