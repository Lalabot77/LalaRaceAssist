# WORKFLOW 002D · UKSIM qualification · 25 December 2026

[Development-only build and recovery](../../../Tools/LalaDevelopmentTools/README.md) · [#881 acquisition](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8068075230) · [release](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8068202986)

**Stage A PASS. Stage B PARTIAL.** The licensed SimHub 9.13.11 window indicated Live. No current frame was supplied at the observations, so the plugin could not independently identify Live. No replay or recording was started. No action invocation, Snapshot exercise, control, real simulator session or transition qualification.

## Reproducible inputs and four levels

1. **Compilation PASS.** [Source 99baf420](https://github.com/Lalabot77/LalaRaceAssist/commit/99baf4207bdfe92d5bb5e37a52c3f821e39cfc4a) from main `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. Visual Studio 2022 Community MSBuild 17.14.60+43b635718, C# compiler 4.14.0-3.26424.7 (a528c90a), language 7.3, .NET Framework 4.8 Release x86. Two rebuilds, zero warnings and errors. One 8,192-byte LalaDevelopmentTools.dll, assembly and file 0.1.0.0, SHA-256 `AA95D245357A6F718434FC7D83008DF6A1067FC5033F1DB096D001058C7E416C`. Private retained, installed and removed copies matched.
2. **Automated logic PASS.** Offline doubles covered null inputs, partial registration, repeated lifecycle calls, missing and unrecognised modes, monotonic sampling, stale reads, retirement, cleanup exceptions and 1,000 callbacks after injecting a read fault. Eight lifecycle and fault lines caused no default stop or successive event, pending input or phase change. Native control fixtures triggered. No guard workers exercised.
3. **Static/integration PASS within scope.** Reviewed the exact project, source, PE references, installed SDK identities, independent output, explicit production compile items, solution and release exclusions. No host dependencies copied, automatic deployment, production reference, replay writes, action registrations or extra settings. No release built or production rebuild required.
4. **Manual UKSIM PASS for lifecycle and recovery, PARTIAL for observation.** The observations below apply to idle callback delivery and UI responsiveness only. No claim about active telemetry, callback continuity through transitions, pause or disconnect, or SDK manager access.

## Observed sequence

|Point (UTC)|Observation|
|---|---|
|13:58:42|Original installation started from closed, previously no development DLL. Existing Lala Race Assist initialised. SimHub offered Lala Development Tools disabled.|
|13:59:05.956–13:59:06.079|Enabling it stopped and recreated the plugin manager within the process. LalaLaunch ended and initialised again. One development Started at 0 samples. Existing Lala overview subsequently showed v1.1 Loaded, monitor ready and no detected car or track.|
|Idle inspection|[Available properties, sample 45](idle-45.jpg) in the actual SimHub desktop window. Expected five separate delegates and explicit missing data while waiting. Available True, Version 0.1.0.0, ObservationState NoFrame, FrameMode Unknown. A later read showed sequence 263 with the same state. DataCore GameRunning 0, GameData.ReplayMode null, IsGameReplay False. Rolling Snapshot OFF. The still image illustrates one sample only.|
|14:01:37.446–.461|Matching development instance Ended at 294 samples in 151.367 s (about 1.94 samples/s). Host reported 9,002 DataUpdate calls, 6.211 ms cumulative, 0.001 ms/call rounded, plugin end 0.000 s rounded. Final Exit 0.38 s and process gone. This is one idle run without a latency or load guarantee.|
|Closed interval|Verified and removed only the test DLL. Preserved and restored 52 changed settings, activation, caches and rotated backup files. Baseline matched before restarting.|
|14:02:34–14:02:57.381|New process without development DLL or development load. Original plugin initialised, Overview Loaded v1.1, 1,143 callbacks, normal end and Final Exit 0.55 s. Process gone. Preserved and restored 39 session changes.|
|14:03 UTC|Closed, development DLL absent, exclusive runtime released. No relevant loader, dependency, shutdown or diagnostic fault seen in either run. Both processes responded to normal navigation.|

Both reconciliations matched 3,496 protected file paths and hashes, including the existing Engineer 003F LaunchPlugin.dll 1.1.0.0 (`3C8F809FB5E8B79C15C1BCD7DEC1503BE222C5972F3F178D0A1AE24E7A406216`), executable, settings, bindings, profiles, histories and retained dashboard assets. Both Snapshot roots matched (four files). All 147 recording inventory entries matched by path, length and last-write time. No full recording hash claim. Private evidence includes session logs, process identities, dependency hashes, before/after manifests and recovery copies. Review screenshot is for this draft only. Review retention before integration and exclude from release.

**Open dependency.** Establish supported third-party access, owner thread, lifetime and idle behaviour of PluginManager.GameManager, IGameManager.ReplayMode and GetReplayStatus before direct observation. No such read was attempted. Requalify idle first. Preserve the independent guard, operator, deadlines and production holds.
