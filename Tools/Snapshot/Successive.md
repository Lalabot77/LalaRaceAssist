# TASK 018C — CORE — Successive-Race ReplayGuard

**[CORE 018C/D accepted for two supervised races](https://github.com/Lalabot77/LalaRaceAssist/issues/901#issuecomment-7897297482).** The [018E termination changes](Termination.md) are under owner review after the [019G interruption](https://github.com/Lalabot77/LalaRaceAssist/issues/901#issuecomment-7913510376). The [one-pass procedure](README.md#one-guarded-test-pass) remains the default. Use this exception only for two complete races in one freshly started licensed SimHub process. It requires the current player finish log contract. Keep all [#992](https://github.com/Lalabot77/LalaRaceAssist/issues/992) discontinuity and production gates.

## Before playback

1. Reserve the host. Follow the [deployment and protection guide](../../Docs/Internal/SimHub_Replay_Testing.md). With SimHub closed preserve settings, bindings, profiles and backups, histories, learning, launch and session logs, third-party wheel and dashboard settings, and recording identities. Include existing trace paths and usage timestamps in the inventory. Run `Protect.ps1` into a new private folder for **both** Snapshot destinations. Check absence as well as hashes. Confirm the primary rolling CSV has headroom for all passes within **8 MiB and 8,192 timestamps**. No archive, reset, fallback merge or limit recovery mid-campaign.
2. Choose and record the exact order, frame counts, expected finishes and safe post-flag margins. Require a grid, player finish and time to STOP and select Live before EOF. Use PER LAP for this test. Include Raw Debug and the groups needed for the gate. Never seek, accelerate or leave the run unattended. Check independent expected laps and evidence requirements before using a result.
3. In PowerShell 7 run the first three checks below from the repository root. Use Python 3.11+ on the recording host. Launch in Live, verify version, license, plugin load, input and the current log. Require normal close to exit. Use a new absolute private guard path. Arm **once**, before any capture or replay.

```powershell
./Tools/Snapshot/ReplayGuard.ps1 -SelfTest
./Tools/Snapshot/Test-Campaign.ps1
python -B Tools/Snapshot/test_campaign.py
./Tools/Snapshot/ReplayGuard.ps1 -HostId $simHubPid -Evidence $guard -Supervised -MaxRaces 2 -Seconds 3600
```

For multiple races specify `-Supervised`, `-MaxRaces` and a total budget of 10–7,200 seconds via `-Seconds`. The example targets two. Each worker measures from the same monotonic origin, including startup, all Live gaps and final settling time. No extension or rearming. Verify Armed, distinct worker PIDs, the same host PID, creation ticks and log offset in both ready files, and both growing CSVs. Allow for shutdown after the stop request.

## Manual restart through Live

For this branch use the [018E finish procedure](Termination.md#operator-sequence). Prepare the main window before the expected line. Each worker requires Live strictly before both **Finish + 25 s** and **STOP + 15 s**. Missing either cutoff requests normal close and invalidates the campaign. No timer extends the original deadline. Keep a local operator available throughout.

|Operator action|Required evidence in both worker journals|
|---|---|
|In Live click Snapshot START and verify RECORDING.|One `Start` for this race. This permits exactly one replay entry.|
|Select the planned recording in Replay Manager. Verify car, track, advancing frames, 1× and Use record timestamps.|One `Replay`. Check fresh lap columns while running.|
|Watch both journals for the player finish.|One `Finish` from `[LalaPlugin:Finish] finish_latch trigger=driver_checkered`. Defer Summary callback and saved row inspection until after Live. A missing or stale Summary is evidence for the owning gate.|
|Click Snapshot STOP, verify READY and immediately select Live **before EOF**.|One `Stop` with primary file growth, then one `Live` in both journals. Require Live selected and Replay Controls gone. If finish evidence is missing, stop early and classify the race as interrupted.|
|Below the maximum, check both heartbeats, Live, unloaded replay controls and the unchanged host. Repeat from START using Replay Manager.|The race number advances only on fresh START. At the maximum take no further action. Both workers watch for five more seconds and request normal host exit, with reserve close delayed by 12 seconds.|

A manual restart always goes **through Live**. SimHub's `Replay restarted` gives no positive proof of operator intent. Every such marker, including the first automatic wrap, is an emergency stop. Never use the in-place restart control. Any unexpected order, duplicate transition, premature STOP/Live, capture failure (including a logged limit), missing growth at STOP, memory exception, lost peer, log truncation, worker I/O failure or deadline ends the campaign. Workers request normal close on the bound process only. They never force-kill. Keep intervention available for loss of both workers, a stalled host, a modal dialog or blocked close. If a log, capture, heartbeat or advancing frame check fails, intervene immediately. Preserve failures, including any GraphicalDash teardown fault. Do not restart in place or grant partial credit for a missing race.

## Evidence and recovery

After process exit preserve the unedited current log, both guard records and all outputs. Run `Protect.ps1` again into a separate folder. Use the primary CSV from that copy with unchanged clock and time zone.

```powershell
python -B Tools/Snapshot/campaign.py $guard $savedLog $savedPrimary $freshOutput
```

Require exit code zero, a null manifest fault, the planned count and complete races only. The extractor checks one host and plugin startup, the shared plan, both identities, journals, sampling continuity, empty stderr, both completion results and one Final Exit. It writes separate private log slices and wide CSVs using UTC samples from Replay inclusive to STOP exclusive. Prehistory and Live gaps are excluded. A failed campaign may retain earlier complete windows and an interrupted log with samples up to the first known interruption. A missing safe end leaves only the log slice. An invalid source may prevent any extract. Never rely on filenames alone or reuse an output directory.

Review the original log for errors, reconcile per-race samples and saved Summary rows against the recording, and independently check the owning workstream's criteria. With the host closed isolate new test files, restore only verified test changes and check hashes and prior absence in both roots. Retain the verified DLL, private originals and evidence. Release the runtime slot.

## Regression evidence

[CORE 018 and 018A](README.md#installed-acceptance-on-uksim) cover the production writer, guard default and historical shutdown fault. CORE 018C changes only test tools and guidance.

### Offline controls

PowerShell 7 passed the original guard self-test and the separate campaign suite. The latter checked all 817 two-chunk splits of a two-race stream, 20 invalid sequences, the maximum, peer loss, time reversal, the deadline during Live and the five-second close delay. The same parser read four retained CORE 018/018A logs from their arm offsets in 509-byte chunks. Virginia and PER LAP stopped on the first wrap. Frequency and restart limit runs stopped on diagnostic failure. No deliberate live wrap was necessary.

Python 3.12 passed 14 independent extraction tests including quoted multiline cells, exclusive boundaries, partial race two, missing finish, clock and size limits, invalid CSV, process changes, conflicting journals, lost monitoring and failed exit. The unchanged single-pass extractor reproduced the retained six-sample PER LAP file byte for byte.

### UKSIM · 20 December 2026 · UTC

Tools based on `e50bc46b`. Used the original licensed SimHub 9.13.11 and the verified installed [CORE 018B build](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7887311473), commit `4b37ffe18dc2fcb8adfc6f937bb805cb334507b0`. Release / Any CPU, x86 .NET Framework 4.8, C# 7.3, Visual Studio MSBuild 17.14.60, zero warnings and errors reused. No new plugin build or replacement. Loaded LaunchPlugin.dll 1.1.0.0, SHA-256 `2C6D5C9AE5562B322A11210F5515DBF44C279AC51581A8BCA3562648FCE372A1`. Checked the plugin and inputs in the host. These observations apply only to that binary.

Selected the shortest suitable complete races in the local inventory, both Zandvoort GP. McLaren 720S GT3 EVO (21:00, 74,080 frames) and Caterham 420R (23:07, 81,561 frames) each had time for manual STOP after driver checkered. Both campaigns ran at recorded 1× from the grid with two races and a 3,600-second budget each. No seeks or wraps.

**Interrupted prototype** · PID 1732 ran Caterham then McLaren. The initial guard depended on the Summary callback. Both driver flags arrived, but only the Caterham saved a Summary (11 laps) and SessionTrace. STOP during race two triggered emergency close. Both workers confirmed exit at 18:08:24.186. Re-extraction returned nonzero with ten complete first-race samples and eight interrupted second-race samples. One VerticalTrafficBar Gap1 expression error appeared during this run. No acceptance credit. The final guard uses the driver finish marker so the Summary under investigation cannot determine whether the race finished.

**Final procedure** · One host PID 6320 and one plugin initialisation. Workers 5256 and 2520 armed at 18:10:50.720. The PID and process start ticks stayed unchanged across the Live interval. A fresh manual START authorised race two.

|Epoch|Replay|Driver checkered|STOP|Live|PER LAP columns|New Summary / SessionTrace|
|---|---|---|---|---|---|---|
|1 · McLaren|18:12:20.846|18:28:31.003|18:29:16.898|18:29:25.053|8 · player laps 2–9|9 laps / yes|
|2 · Caterham|18:30:15.191|18:52:23.370|18:52:39.989|18:52:48.591|10 · player laps 2–11|none / none|

- Both journals agreed on all ten events. Maximum sampling gap below 1.125 s for each worker. No worker stderr, host ERROR, exception or wrap. Close began 5.162 s after final Live. Final Exit at 18:52:55.353 was 6.762 s after Live and 2,524.633 s after arming. Both workers confirmed normal exit.
- The primary file grew from 75,211 to 168,282 to 341,539 bytes. Four historical columns and all first-race values survived. Compared every cell of the two extracts against source columns 5–12 and 13–22 (excluding the property name). Repeat extraction reproduced both log slices, CSVs and the null-fault manifest byte for byte. PER LAP has no separate flag sample. The log establishes the finish.
- After each exit 333 protected originals matched their hashes and both Snapshot manifests matched the baseline including prior absence. Isolated new session and launch traces. Verified the DLL, wheel settings, dashboard and joystick settings, and recording inventory. Routine log rotation and host cache activity remain. Raw recordings, recovery files, guard journals and extracted data stay private.

**Later evidence** · Larger counts remain unverified and unapproved. [019G saved both races in both Zandvoort orders on #996](https://github.com/Lalabot77/LalaRaceAssist/issues/919#issuecomment-7910877590). Preserve these results, the separate fuel interruption and the invalid R01 → R03 campaign. No production or release decision follows from these tests.
