# Verification backlog · ENGINEER 003H

[Screen checks](Matrix.md) · [Dependency gates](Dependencies.md) · [Recovery examples](Recovery.md) · [Historical 003G record](../2026-12-24_Race_Engineer_003G/Audit.md)

**All cases below remain open unless explicitly marked historical.** Run the per-screen next tests as well. Each future run needs its own authorisation, source and package hashes, role, host and renderer identity, input provenance, time basis, expected and actual visible result, action count, evidence and disposition. Record each case per candidate. No licensed result from this documentation pass.

## Touch, preference and restoration cases · 00, 05–08, 11–14

|ID|Exercise|Required observation|
|---|---|---|
|T1|Tap each Gallery column at heading, graph, row, bottom and boundary. Repeat quickly and while leaving.|Exactly one deliberate choice and return to 00. No zoom, graph route, competitor selection, service request or tap-through. RETURN alone changes neither selection nor scale.|
|T2|On ordinary strip tap Ahead, Behind and Class Progress. Try empty history and change target mid-tap.|Open 05, 07 and 08 CLASS respectively, without changing choice or scale. Empty data remains empty. Revalidate target before detail use. Only ordinary Live header toggles scale.|
|T3|Repeat T1/T2 beneath alerts, active Rejoin and automatic pit, including overlapping masks, navigation and protected exits.|Only uppermost eligible control fires. Test all [003G overlaps](../2026-12-24_Race_Engineer_003G/Touches.csv), edges, outside, repeats, disabled and inactive states. No covered input or delayed pulse after dismissal.|
|T4|Clean first use → Live ±5 s → ±25 s → Trend → enter, dismiss, exit → restart → Live.|First default correct. Trend resumes with ±25 s retained for Live. Repeat without dismissal and with restart during override. Resume the effective override only while genuinely active. Saved pair never changes on automatic events.|
|T5|Manually choose Pit Exit. Use Gallery RETURN, change pages, preview, pit and restart. Remove or corrupt each preference separately.|Manual Pit Exit persists even if forecast is unavailable. Preserve the good field and default only the bad one. No live substitution or preview writes.|
|T6|Two displays with different page states. Race rapid choices, delayed duplicates and concurrent scale changes.|Under proposed shared preference both converge to the last accepted value per field, with page routes local. Count distinct intents once. Re-run if owner selects per-display scope.|
|T7|Drive enabled with constant counter, 50→51, then change counter while ineligible and re-enter. Trigger mapped MsgCx on active content, navigate, test before/at/after 20 s, disable, withdraw to observer.|Time onset and expiry against the one existing decision and original child. Active protects, inactive releases. Check detail, automatic host, alerts and physical input separately. No second timer.|
|T8|Expand and return RACE, TRACK, PB and future WATCH. Change camera, driver, rain and class rank. Repeat in driver role.|Preserve mode and team. Withhold unsupported references independently. No camera attribution or leaked driver sectors. Keep driver controls unchanged.|

Historical 003G sampled inactive Behind routing and a forced outer mask. Code 51 remained off at 32 and was on by 38 following a counter reset. After the synthetic change at 40, access was clear through the sampled suppression interval and the mask had returned by 66. Isolate eligibility and counter changes. The exact onset, mapped cancellation, physical masks and PB retention are open. Expanded PB showed RACE. Check [the touch sequence](../2026-12-24_Race_Engineer_003G/Audit.md) before allocating a fix.

## Service and fuel cases · 09–13 and every Pit Exit

|ID|Exercise|Required observation|
|---|---|---|
|P1|Observe lane transit alone, then missing callbacks, missing role and a genuine missed box.|No invented box, missed state, service or fuel. Withdraw stale evidence independently. Distinguish no telemetry from a qualified lane observation.|
|P2|Test mandatory/optional pairs 14/6, 0/6, 0/unknown, unknown/0, 0/0, then stale or positive again.|Amber mandatory, white optional, green verified completion. Only two fresh zeroes release the row. Unknown immediately reclaims it. No inference of optional work or double counting.|
|P3|Visit one, dismiss, leave, enter a genuine second visit. Include repeated callbacks and another service. Change driver, crew and observer independently of camera.|Dismiss once per visit. Preserve final verified box through exit, reset before next. Retain only qualified fields. No assumed team fuel or previous crew data. Distinguish selected, observed, assumed and confirmed.|
|P4|Compare class result against physical all-class merge at each horizon. Invalidate one feed and restore.|One white EXIT P7 or EXIT — per instance, no footer. Withhold unsupported neighbours. No substitution of live traffic. Match forecasts to actual visits only.|
|P5|Current draft Apply/Reload and exit discard at ±0.10 L/lap. Separately simulate future ±0.05, quantity ±1 L, reserve 0–30% in 5-point steps, both exits and explicit confirm.|Keep two contracts separate. Reserve alone changes no age. Reject stale edits. Correct movement once. Test 1199/1200 s with no measurement, missing report and actual measured zero.|
|P6|Mix Guidance revisions, invalidate one rate, change capacity during MAX, interrupt delivery, change compound and clear all.|Reject incoherent groups. Keep advisory and delivery states separate. Verify effective space, prior compound restore without repair, removable selection and single taps. Verified mismatch warns only, unknown or OFF cannot warn.|

## Native and active evidence still required

* Verify the same reviewed package in the native editor, WPF and later authorised physical tablet. Confirm fonts, long values, SVG, clocks, alert priority, masking, linked propagation and export/reimport. Use synchronised input, action and **presented** frames at page change, fuel exits and automatic entry. A later still or queued state cannot prove first paint. Log desktop delays and reject any run where a late intervention makes ordering ambiguous.
* Re-establish current live role and freshness before trusting a registered name. Compare driver, crew and spectator separately for H2H, substitutions, class/rank loss and recovery, roster completeness, occupancy, weather, crossing order, missing Trend samples, pit resets and repeated visits. Verify timestamp, subject and withdrawal through reconnect and pause. Historical [idle catalogue](../2026-12-24_Race_Engineer_003G/Catalogue.md) cannot qualify those values.
* Property Snapshot review is static. The [registration routing](../../../LalaLaunch.cs#L17078) includes RE under CarOppH2H. The 003G idle list covers 634 RE names. Recheck the actual header, selected groups, active values and cadence per future build. Cross-stream draft keys need separate coverage checks. No property registration, capture setting or Snapshot file changed here.

## ENGINEER 002 acceptance retained

[002E controls](../2026-12-19_Race_Engineer_002/002E-Resume.md) · [independent G correction](../2026-12-19_Race_Engineer_002/002E-G-Resume.md). Preserve opening Driver A/F/G and tracking-off parity only within those windows. Numeric controls ran A 2 and F/G 43 each. All three returned 8 stable whole laps for the F inputs and 7 for G at Sebring sample 6. This downstream comparison alone cannot diagnose different upstream inputs. Synthetic consecutive 10 L completions advanced each row once despite repeated notifications. Keep the separate Donington G intervention from assumed work to manual Partial distinct from a measured refill, tyre evidence or a second automatic progression.

Still required on independent candidates where applicable:

- [ ] Licensed uninterrupted two-service progression, each qualified completion once, partial correction, stale rejection and genuine handover. Do not substitute the shared stop index (#919).
- [ ] Whole-race A/F/G including finish, assistance and tracking-off parity, measured versus assumed versus attested work, longevity and persistence.
- [ ] Synchronous first-visible-frame proof, physical controls and dense traffic (#904), connected crew (#903), real reconnects and endurance.
- [ ] Rank withdrawal (#917), incident evidence (#931), pause and freshness (#932 and CORE 025). Preserve CORE 018/020/021/022 safeguards and separate #929.

No finding closes an inherited issue. #956, #968 and #1014 stay on HOLD. Historical #985 confers no acceptance.
