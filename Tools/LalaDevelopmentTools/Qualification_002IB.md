# WORKFLOW 002IB — Successive Controller-Managed Replay Qualification

**Laptop · offline PASS · one supervised pair authorised subject to preflight.** [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [controller and operating instructions](Controller/README.md) · [pair configuration](Controller/pair.json) · [offline reproduction](README.md#build-and-verify-offline).

## Candidate and scope

[Implementation 0c8904e8a982ee87b24c905a9fc629e2cb220b6c](https://github.com/Lalabot77/LalaRaceAssist/commit/0c8904e8a982ee87b24c905a9fc629e2cb220b6c) on `codex/881-workflow-002h-laptop`. Preserve the [accepted 002IA1 single at 8402ea09](https://github.com/Lalabot77/LalaRaceAssist/blob/8402ea090b97f74050e77c994fd7d14974108d0c/Tools/LalaDevelopmentTools/Qualification_002IA.md#002ia1-supervised-spielberg-qualification) as rollback parent and retain its separate 0.5.1.0 binary. Command Centre accepted and closed 002IA and 002IA1 in their single scope. The [002H pair](Qualification_002H.md) used manual starts. This qualification uses controller-managed starts.

The private PowerShell 7 controller accepts the single or the exact fixed order. Before the second permission it requires the first native and SDK acknowledgements, a sealed result and verified references, continuing healthy workers and host, fresh Live, a new SDK offer and gate B acknowledged by both guards. The single bounded exchange worker creates a distinct disarmed trial only after an explicit bound handoff. The second one-shot request and start intent carry their own ordinal, family, gate, nonce, request ID and digest. Reappearing consumed requests fail. There is no third slot. The unchanged SDK dispatcher owns the only setter call. A nonzero launcher exit remains diagnostic. Neither launcher status nor retained Controls or DataCore can prove transport.

The [existing guard state machine](PairState.ps1) and [workers](PairGuard.ps1) are unchanged. Each independently reads the original native stream. The 120 s budget includes guard startup and final settling. Replay must start before each gate +15 s and second Replay before first Live +35 s. Native Live must precede the earlier of that Replay +25 s and its gate +40 s. Gate B opens after 15 s of continuing Live to target a 15–20 s interval. The controller refuses to open it without room for the full gate under the intermediate cap. The 13 s controller return limit, fallback on doubt or at approximately 15 s, 9.65–11 s SDK window, five-second final settlement, pulse and peer protection remain. No repeated assignment, retry, automatic recovery launch or deadline extension.

## Offline verification

1. **Compilation PASS.** Visual Studio MSBuild, Release x86, .NET Framework 4.8 and C# 7.3. Zero warnings and errors. Development Tools 0.6.0.0 under `bin/002IB/Release`. DLL SHA-256 `12FE4C6E2AE3312345373356991A76FA0F216B13CF7F32AFC8A509B54DC982D2`.
2. **Automated logic PASS.** Single exit zero and delayed −1 paths each completed one start and one setter with SDK and native proof. Passed 18 one-shot, 15 paired legacy cases, 17 worker refusals, two CSV collisions, saturation, timing and lifecycle, CLI boundary and loss cases, 13 invalid protected keys and both recovery verdicts. Snapshot regression tests passed 817 stream splits and 19 Python cases. A transient missing idle filename during synthetic handoff exposed the replacement window. The pair now permits the same single read-only 10 ms re-observation used for sharing contention. The age limit still applies. No command is repeated.
3. **Static and offline integration PASS.** Eleven scripts parsed. Both canonical permission and intent shapes round-tripped in the x86 CLR including the null description. IL showed 32BITREQUIRED and one Live setter. The development output contains only its own DLL. The production solution, project, packaging, LiveTrial, both guard scripts, Snapshot tools and recording templates remained unchanged. Property Snapshot list reviewed: no, because no exposed property changed.
4. **Manual runtime pending at this checkpoint.** The following synthetic results do not qualify the installed host.

### Synthetic measurements

Two real worker processes used a temporary native stream, process doubles and SDK fixture. The final synthetic pair reached its timed summary at gate +44.355 s with two complete guard journals. First playback advanced from 19 to 601 in 10.022 s of native Replay. Second playback advanced from 5 to 586 in 9.770 s. Intermediate Live lasted 16.698 s. The first launcher returned 0 and the second returned −1 before delayed Replay. Two starts, two distinct permissions, one invocation each, 35 and 36 sealed evidence references. Both recovery paths passed including simulated failed playback followed by safe release.

Reusing the consumed first permission stopped before dispatch two. Wrong and missing second playback and a second setter exception stopped progression. All four preserved the sealed first result and both worker exits. Negative checks also covered stale first acknowledgements, missing intermediate Live or clearance, elapsed cap, duplicate dispatch and permission, extra Replay and altered second evidence. In three readiness trials, one intermediate Live trial and one second-playback trial, both workers independently observed parent exit 37 and closed the synthetic host normally.

### Recording validation

The six retained family hashes and lengths matched the private inventory. Version 2 indices contained strictly increasing in-file offsets and finite increasing timestamps. Metadata durations matched the last timestamps exactly. Full ranges, recorded timestamps, unpaused 1× and the expected identities are mandatory.

|Order|IRacing telemetry|Car and track|Description|Records|Seconds|
|---|---|---|---|---:|---:|
|1|`20260616_133857.telemetry`|McLaren 720S GT3 EVO · Spielberg GP|Pit Entries|9,460|158.2704278|
|2|`20261005_104221.telemetry`|Caterham 420R · Zandvoort 2023 GP|null|83,938|1409.0488363|

### Tested checkout hashes

SHA-256 values below refer to the Windows checkout with CRLF. Raw recordings, family manifests, private configuration, recovery copies and local logs stay outside Git.

|File|SHA-256|
|---|---|
|Controller/Campaign.ps1|`6B3D899750A2D0F699180D29E36E44842A11647B38D50645483BEE0EAE73F987`|
|Controller/Invoke-Campaign.ps1|`254031F16A2D003F72C8C425165D61A21B21A50B244DBEA2C9824949D66C8839`|
|Controller/pair.json|`256B9E968E6B2A39A1EEFED78598945F990BD06BCAB30789CD0B76514D7D9FAD`|
|PairGuard.ps1|`76DD1FE1AADAA4C7D62CE251012DBCB828103694A365DA8C28441D1C4D9C6D76`|
|PairState.ps1|`8930F3FE6BDB00D4CBDE5ABFEBFA97CFD00256FCD73684DED2A4124365AFEDD8`|
