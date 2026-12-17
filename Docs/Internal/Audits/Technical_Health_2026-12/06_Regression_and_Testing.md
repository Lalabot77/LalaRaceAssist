# Regression plan

## Existing strengths and limits

Tools/Test-Strategy.ps1 5–26 uses VS tooling, x86, Release output, WPF reference assemblies and installed SimHub. StrategyRegression.cs uses an assembly resolver, temporary data and independent controls including the race-entry latch around L872. RepoStatus for #936 records 865 assertions and 14,976 comparisons. Those results belong to the accepted Windows run. #901 retains live transitions, connected stop routing and independent verification. This audit has not rerun those suites.

Tools/Test-Engineer.ps1 compiles selected sources and uses Release, Newtonsoft and NCalc. EngineerRegression covers queued history, replay isolation and driver authority (74–164), including zero slot and playback veto. EngineerBindings 15/135 exercises NCalc with simulated host functions. Test-EngineerView.ps1 adds WPF. Test-EngineerDashboard.ps1 inspects the native archive and 14 linked widget instances. Existing scope does not imply six-package action semantics or render coverage. Preserve #898–900 and #931–932 ownership.

## Cloud probes

[Reproduction](11_Verification_and_Evidence.md) uses no installed assemblies. Genuine package JS is exercised only for hash-pinned helpers. 36 mock expected-version scenarios plus six manifest comparisons produced one discrepancy. Syntax parsing alone cannot verify Jint or property behaviour. The Monitor check matches 21 CSV rows against enum numbers and literal labels, without executing arbitration. The message check accepts 25 shipped sample keys and rejects three synthetic invalid shapes. TH03 control flow enumerates six falling pairs. Eight independent service assertions use sequential sum versus simultaneous maximum with shared overhead. They provide candidate oracles, not production coverage. Snapshot work counts use four independently summed sequences.

## Fixture backlog

|Owner and issue|Smallest useful input and observable result|Minimum boundary and escalation|
|---|---|---|
|Rejoin TH03/10/27|Deterministic clock, two severities around each hold, empty/short arrays, same gaps on both sides of S/F. Assert exact transitions, re-escalation, reset and slot calls.|Pure control first, assembly input adapter, spin replay and human message review.|
|Opponents / League TH09/25/31|Rows with tie in lap and fraction, player flagged pace, duplicate number, missing ID, disabled class, one missing clock and coincident pit edge. Assert order, membership, validity and call counts.|Assembly plus synthetic provider. #890 requires actual privately verified Imola membership.|
|CarSA / H2H / LapRef TH28/30|Six sectors, slot reused with different identity, NIW and reconnect, missed checkpoint, wrap and rewind. Check no old gap/sector carries. Verify direct/property/field flag reads individually and OR mask.|Offline indexed vectors, production types, continuous replay. Keep #938 visible-impact question separate.|
|Pit timing and service #888/889/915|Lane entry just above/below 5 km/h, stall, service, exit, out-lap, single candidate consumption and pending shutdown. 20 s fuel, 20 s tyres, 3 s overhead gives 43 sequential or 23 simultaneous. Include zero, NaN, infinity and regulation limits.|PitServiceTimeModel 100–151 with actual Newtonsoft reference. Assembly cycles then matched replay. No duplicate Strategy solver.|
|Profile / settings / presets / markers / messages TH01/02/06/12/21/35|Disposable roots with schema, alias, lock, partial JSON and replace failures. Assert byte preservation, exact backup lineage and reload after recovery.|Real serializer and assembly. WPF Save All, debounced edits and shutdown. Never point these tests at user paths.|
|Monitor TH14 / V1 TH36|Feed disabled, watch, competing warnings, repeated same alert, expiry, recovered and forced off. Assert presentation tuple and single consumption of captured marker pulses.|Pure MonitorSystem with test host, then timed orchestration, overlay and MsgCx review.|
|Shift / Standing Start TH13/28|Gear 0,1,8,9, rising RPM, downshift hysteresis, cooldown, rewind, aborted launch then successful shutdown. Mutate reset to prove test sensitivity.|ShiftAssistEngine 55–175 in isolation where clock permits. Assembly for learning and trace. Continuous start-ready replay, connected hardware beep and controls #903.|
|Dashboards TH04/05/11/19/33/34|Mutate a disposable case, missing property, valid-but-wrong action, root version and nested widget. Compare actual text, masks and one action per tap.|Python and Node, installed NCalc, Dash Studio re-import, native/web, human visual and hardware #904.|
|UI lifecycle TH07/08/23/29/37|Schedule delayed actions, unload and replace controls, replace radio object and revoke authority during simulated command. Check callbacks, generation and no stale stages.|WPF STA, host pause/resume, connected radio. No physical command during offline tests.|

Start TH28 with short data streams and per-sample expected outputs. Include a deliberately broken fixture input or mutation that must fail before promoting each check. Keep ambiguous requirements diagnostic. Use Docs/Internal/Replay_Matrix_2026-12-14.md for asset selection, including the staged launch at L62, and the canonical replay preflight for continuous 1×. Seek is a test stimulus, not a substitute for crossing timing. Missing recordings and connected cases remain under #902–904.
