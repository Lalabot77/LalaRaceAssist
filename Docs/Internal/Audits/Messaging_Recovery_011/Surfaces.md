# TASK 011 — Presentation and warning ownership

## Package evidence

[Register packageReferences](Register.json) lists literal MSG, MSGV1 and MsgCx references per JSON/JS member. All nine top-level packages and archived Head 2 Head were inspected. None references MSGV1 directly or consumes the legacy timed/state/action exports. Static scans include dormant widgets and cannot establish dynamic names, installation, execution or actual pixels.

|Surface and member|Current presentation and control|Candidate, pending approval|
|---|---|---|
|Driver (Lala Race role), LalaAlerts-LalaDash.djson|MSG.OvertakeApproachLine text with LalaDashShowTraffic, nonempty line, decreasing 1000 ms and positive MSG.OtherClassBehindGap, gap-driven color. MonitorSystem.Text and separate alert windows. MsgCxPressed gates popups including launch.|Use Lala selection for verified immediate information. Keep dedicated alarms visible.|
|Strategy, Lala-Strategy Dash.djson|MsgDashShowTraffic, nonempty approach line, Race/Practice and decreasing CarDistBehind over 1000 ms. Direct LalaLaunch.MsgCx action and MsgCxPressed gates including pit debrief. Separate Monitor text/color and observer guard.|Msg selection for owner-verified fuel, pit and strategy. Confirm mixed Driver/Strategy use first.|
|Alerts Overlay, LalaAlerts.djson|Legacy line and gap use LalaDashShowTraffic here too. Overlay launch/rejoin/pit gates include changed(20000, MsgCxPressed). Launch popup includes 30 s and 180 s windows.|Avoid duplicate general window. Check active template, parent visibility and z-order.|
|VerticalTrafficBar, Fuel Calculator, Head2Head and archived Head 2 Head|No literal family hits.|Retain specialist views.|
|Lovely and Lovely TK Edition|Legacy line, gap and MsgCxPressed references.|Include in compatibility inventory before retirement.|
|Race Engineer root|RE.Message blank/nonblank visibility, RE.Overview.Severity presentation and RE.Acknowledge. No direct MsgCx or catalogue reference.|Keep Engineer-owned ordering, role checks and acknowledgement.|

The MSGV1 prefix exposes ActiveText, ActiveMsgId, ActivePriority, ActiveTextColor, ActiveBgColor, ActiveOutlineColor and ActiveFontSize with _Lala and _Msg suffixes. Global diagnostics are ActiveCount, StackCsv, LastCancelMsgId, ClearAllPulse and MissingEvaluatorsCsv. For future visibility use eligible context plus nonempty lane ID/text. Global count cannot establish lane visibility. Dash-specific enable flags are in definitions. Dash traffic settings are separate.

Blank colors use High yellow on red, Med blue on yellow, Low white on transparent, with matching text/outline. Positive font size else 24. With blank background a flag ID substring selects yellow, blue, green, white, red, checkered, black or meatball colors, otherwise transparent. Inspect literal matching order (checkered ends in red). White on white and yellow on yellow are possible. No contrast correction. Check the HMI standard's filled warning backgrounds, explicit labels, readable hierarchy, night mode and clipping in Dash Studio. Never infer severity solely from color.

## Source authority and duplicate risks

|Owner|Keep dedicated|Possible general cue|
|---|---|---|
|Monitor System|Report-by-exception fuel health, pit, reliability and stale WATCH state, recovery and colors. Its own priority and suppression survive general acknowledgement.|No mirror. Unreliable data should gate dependent guidance at source.|
|Rejoin Assist|Spin, hold brakes, danger, reason and control override. Two v5 threat rows deliberately filtered.|None during a threat.|
|Pit Assist and service|Entry, braking, limiter, box, command feedback, debrief. Service selection is distinct from confirmed delivery.|Marker learning and verified window changes only.|
|Shift and Standing Start|RPM/audio, launch, false start and traces. Existing popup suppression needs physical testing.|No timing-critical duplication.|
|Fuel Model and Strategy|Burn, reach, reserve, finish, pit plan, save/push authority and PreRace status.|One coherent state change after validity checks.|
|CarSA, Opponents, H2H|Spatial warnings, race-order and class identity, gaps, targets and battles. No catch calculation in messaging.|Confirmed position milestones or approved approach summary. Avoid repeating traffic overlay or inventing incident estimates.|
|Race control|Flag decode, penalty and session context require authoritative inputs. #938 concerns CarSA mapping. MSGV1 uses 0x100000 for repair. Verify bit fixtures independently.|Only validated, legible notices with protected urgent coverage.|
|Engineer|Team binding, active driver, stint, history, services, pit plan, team events and observer availability.|Owner-selected operational events only.|

## Observer safety

EngineerContext joins player CarIdx to a unique roster entry, using team ID and number across substitutions or solo user and number. Camera does not prove identity. RE.Driving, RoleKnown and DriverAuthority answer different questions. Invalidate on ambiguous joins, disconnect, generation change, rewind and gaps. Revalidate after driver swap. Do not carry mixed-lap learning, a prior driver's acknowledgements or local status into team advice.

EngineerDisplay.ChooseMessage already orders box, fuel update, selected traffic and ten/five-minute pit estimates with service checks. Dismissals are scoped by generation and trip. LalaLaunch passes legacy traffic only when Engineer traffic and shared traffic are enabled. #939 and draft #968 (6bf6f0d Approach.md) show why a formatted gap cannot identify a car. A normal miss holds for 350 ms, disabled polling can preserve old text and fallback CarIdxEstTime does not prove closure. Do not highlight a subject from text.

No stock V1 row establishes observer authority. Consider only verified session-wide states such as course caution, checkered context and pacing after proving scope and freshness. Local yellow, blue, black, repair, slowdown, player incidents, position, relative traffic, launch, shift, marker pulses and local pit/fuel data cannot establish observed-team conditions. For fuel, pit calls, driver changes and team events consume Engineer-qualified records with current entry, driver, stint and generation. Withdraw on unknown context, preserve unavailable indications and keep RE.Acknowledge local.
