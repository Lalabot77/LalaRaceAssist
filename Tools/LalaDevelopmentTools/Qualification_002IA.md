# WORKFLOW 002IA — Offline qualification

**Laptop · offline checks passed · supervised runtime pending.** [Source 41a431c9a5f166be9c7c1068cb8951d6e48f8aa4](https://github.com/Lalabot77/LalaRaceAssist/commit/41a431c9a5f166be9c7c1068cb8951d6e48f8aa4) on `codex/881-workflow-002h-laptop`. [Accepted architecture](Controller_002I.md) and rollback parent `180e6fb6ae4f5af2641f94ae6f024f30f36c4de7`. [Prior supervised evidence](Qualification_002H.md) at `5121dcd96c5d07aedd5fac330a64b59489f68d72` belongs to a different candidate and manual starts. Retain both branches and [draft #1021](https://github.com/Lalabot77/LalaRaceAssist/pull/1021).

[Controller guide](Controller/README.md) · [single example](Controller/single.json) · [build and tests](README.md#build-and-verify-offline) · [tracker](https://github.com/Lalabot77/LalaRaceAssist/issues/881)

## Candidate and verification

1. **Compilation passed.** Installed Visual Studio MSBuild 18.12.3, Release x86, .NET Framework 4.8, explicit C# 7.3. The source rebuild gave zero warnings and errors and the same SHA-256. Only LalaDevelopmentTools.dll 0.5.0.0 in bin/002IA/Release. SHA-256 `5907DC4DEFF7BAB204A6F249DF7282FD69755A4AEDE68DE00E0E110A6B442DBB`. The separate 0.4.0.0 DLL still hashes to `9FCD857B7A3EBEE17DA754092A20A1B6EABF6512EEC5DED082D5666C6DD356E6`.
2. **Automated logic passed.** Lifecycle and 2 Hz sampling, bounded history, 12 log payloads, 18 one-shot and 15 pair cases using the legacy test adapter. Original guard controls, paired transitions, single deadlines, stream splits, stale records, peer failure, host replacement, blocked close and simultaneous exit. Snapshot suites passed 817 splits and 19 Python tests. New tests rejected invalid schemas, changed limits, wrong routing, conflicting and incomplete events, duplicate start, output collision, loss of receipts at each phase and hung or failed launchers. All 17 worker rejection cases and queue saturation completed without a setter. End joined the worker. The isolated recovery test held on a modified native log and checked the final verdict only after synthetic reconciliation and restart.
3. **Static and offline integration passed.** IL requires 32-bit, contains one SDK setter call site and excludes legacy markers. A 32-bit Framework process decoded canonical permission and start intent using the built DLL. The controller checked the retained private hashes and lengths of all three Spielberg files, metadata and 9,460 ordered index entries ending at 158.2704278 s. The family leaves 133.270 s beyond the playback limit. The host SDK references are non-copying. Production projects, solution and Snapshot sources are unchanged. Installed G still matched the retained hash. No development DLL installed. Property Snapshot list reviewed: no, because this adds no production property, group or capture path.
4. **Manual SimHub runtime not performed.** No allocation, deployment, current licence check, live CLI process, playback, SDK call, UI observation, restoration, original restart or release under IA. No playback pass consumed. No intervention assessment. UKSIM remains unavailable and unverified.

## Retained synthetic measurement

The last full [fixture](Controller/Test-Campaign.ps1) used real local files and clocks, two detached PowerShell workers, synthetic process and SDK objects, a simulated launcher, a shared synthetic native log and a normal-close double. One dispatch, positions 8 through 617, 31 online observations and exactly one setter invocation. The following elapsed times are relative to simulated dispatch and describe only this run.

|Event|Elapsed seconds|
|---|---:|
|Received / Armed|−0.14806 / −0.14774|
|RecordingConfirmed / Advancing|0.15055 / 0.66426|
|Queued / Admitted|10.29715 / 10.29860|
|Invoking / Returned|10.29863 / 10.29880|
|SdkCleared / TransportConfirmed|11.31999 / 11.38873|

Both guards read the same Replay and Live stamps 10.289 s apart. Each received Live about 90 ms after the native stamp. Both settled, recorded normal exit and finished successfully. The immutable result survived a later simulated failure. The timed report deliberately held overall qualification at UNKNOWN. The final recovery test ran only on a copy. Raw fixtures and machine-specific evidence remain private.

Repeated loss tests exposed competing close observations, heartbeat file sharing and a race between the two settling intervals. The final controller profile uses replace-compatible pulse reads, rechecks exit after refresh, publishes terminal results atomically and requires both settlement signals before successful closure. It never extends the absolute deadline. In three final independent trials the synthetic controller exited with code 37 after both workers established heartbeats. Both workers in each trial observed the loss and completed failure closure. A missed result, blocked exit or controller crash still requires supervised reconciliation.

## Disposition

Seek a new exclusive laptop allocation and fresh supervision for exactly one Spielberg campaign. Retain immediate fallback and the 90-second budget. Actual CLI forwarding and launcher lifetime, real-time timing, live recording identity, Controls interference, installed worker independence, normal exit and two-stage recovery remain open. An unexpected launcher lasting a second can trigger a guard refusal. Never repeat on uncertainty.

Only after IA runtime review consider 002IB with a fresh second offer and permission, one original host, confirmed first seal and clean intermediate Live, Spielberg then Zandvoort, both B gates, 15–20 s intermediate target, 35 s cap and 120 s absolute limit. No complete race, unattended operation, production merge or replay-authority transfer. CORE 025 retains production investigation. Next independent WORKFLOW number 003.

## Closed-host preflight

**Runtime blocked before deployment at [52905d90](https://github.com/Lalabot77/LalaRaceAssist/commit/52905d908586ecc7f386993886ddd7fcbf543bda).** Command Centre confirmed one supervised Spielberg allocation. The GitHub candidate and local worktree matched, the installation was closed, no competing reservation was found, and the [exclusive lock was acquired](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8098153598). The preparation command refused a legitimate dashboard filename containing two adjacent dots inside its basename. The same asset matched the earlier recovery copy. The invalid inventory error came from testing the whole relative path for a substring. No exception was made for the asset and no dashboard file was renamed or omitted.

The fresh backup and independent closed-host reconciliation covered 2,020 hashes, including hidden files and all 12 Engineer package files. Both Snapshot destinations and the 156-entry recording inventory matched. Both Snapshot switches remained off. Original G and the approved DLL hash matched. The [lock was released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8098193157) and exclusive reopening verified. All previous copies remain. No ticket, runtime claim, installed development DLL, host launch, guard pair, CLI start, SDK assignment, intervention or restart. No automatic retry. No evidence of current licence activation or live supervision was assumed. No UKSIM activity.

### Offline follow-up

The controller now validates Windows filename components individually. The [recovery fixture](Controller/Test-Recovery.ps1) invokes the actual preparation entry point on isolated data, accepts the representative interior double dot and rejects 13 invalid or duplicate keys without creating a ticket. Both synthetic reconciliations and the altered-evidence hold passed. A separate read-only invocation of the corrected inventory function verified the complete fresh laptop inventory without creating a ticket.

A further synthetic test encountered Windows sharing violation 32 while the plugin atomically replaced its idle observation. Only that observation may be read once more after 10 ms. The original freshness checks still apply. The [controller suite](Controller/Test-Campaign.ps1) exercised transient replacement, a persistent lock and a stale sample. All passed. No additional command, permission, launcher attempt, setter call or guard time was added.

Compilation evidence carries forward from the unchanged 0.5.0.0 DLL, with SHA-256 rechecked. The final offline run passed the legacy 18 single and 15 pair tests, single and pair guard tests, compiled x86 decoder checks, synthetic campaign, three detached controller-loss tests, 17 negative exchange cases, queue saturation and synthetic recovery. Static scope excludes production, SDK source, dashboards and guard changes. Property Snapshot list reviewed: no, because only controller validation and regression coverage changed. Manual runtime remains outstanding. Any supervised handoff must use a current allocation, current owner confirmation, fresh baseline and new campaign ID.
