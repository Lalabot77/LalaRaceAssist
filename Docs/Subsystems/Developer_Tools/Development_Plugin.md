# Development plugin observation contract

[Lala Development Tools](../../../Tools/LalaDevelopmentTools/README.md) 0.6.0.0 retains the experimental SDK observations added to the [002E frame baseline](../../../Tools/LalaDevelopmentTools/Qualification_002E.md). The separate assembly owns eight delegates. These are internal diagnostics outside production exports, dashboard contracts and LalaLaunch Snapshot groups. No production dependency. The [002H experiment](../../../Tools/LalaDevelopmentTools/Qualification_002H.md) extends the [002G trial](../../../Tools/LalaDevelopmentTools/Qualification_002G.md) to two separately permitted one-shot Live assignments outside the property delegates. Both start disarmed. The [supervised laptop pair](../../../Tools/LalaDevelopmentTools/Qualification_002H.md#two-sdk-returns-in-one-host) showed two native returns to Live and status clearance in the same process. The Replay highlight and DataCore value persisted after both stops. The second recording opened with a new Controls window despite retention of the first.

The [002IB supervised pair](../../../Tools/LalaDevelopmentTools/Qualification_002IB.md#supervised-pair-attempt) stopped at the first transition. The same manager reported Replay while frame and ReplayStatus were absent. Entry requires the complete matching sample. The permission was consumed by rejection and no setter ran. Neither successive controller operation nor post-Live behaviour was qualified. Recovery passed.

## Read boundary

The [vendor SDK guidance](https://github.com/SHWotever/SimHub/wiki/Plugin-and-extensions-SDKs) covers the supplied examples. Reading the manager on the existing IDataPlugin.DataUpdate thread is an authorised experiment. Public declarations do not guarantee lifetime, thread safety or operational support. Only the one-shot trials use asynchronous dispatcher work for revalidation and the setter. A single bounded [controller exchange worker](../../../Tools/LalaDevelopmentTools/Controller/README.md) handles local files using value records only. It has no SDK access. The new DLL excludes the previous marker path and accepts a Spielberg single or the fixed [002IB ordered pair](../../../Tools/LalaDevelopmentTools/Qualification_002IB.md). Only an explicit bound handoff after first clearance and sealing permits a new offer. A separate trial checks the new Zandvoort status. The same manager and instance must persist. The [002IA1 supervised single](../../../Tools/LalaDevelopmentTools/Qualification_002IA.md#002ia1-supervised-spielberg-qualification) confirmed one CLI start and one SDK return. Manager Live and absent status persisted for ten samples after native Live while DataCore still reported Replay. The owner saw retained Controls with fallback accessible. This leaves production authority with CORE 025.

Each accepted sample reads the supplied NewData frame, DataCorePlugin.GameData.ReplayMode via GetPropertyValue, the callback manager's current GameManager, its ReplayMode, GetReplayStatus() and associated public fields. A second mode read brackets status access. This is not an atomic snapshot. A detected change invalidates the published manager mode. No inference crosses sources. Native simulator replay is a separate signal.

Sampling is limited to once per half second by Stopwatch. Re-entrant calls skip sampling. An in-flight read publishes only to its original active session. No lock spans an SDK read. Weak references compare successive non-null objects without extending their lifetime. First, Same, Changed, PreviousCollected and Absent are identity observations. A change of wrapper alone proves no change of underlying playback. A missing callback leaves the last record to age. Delegates compute Stale after two seconds without a sample. A frozen display needs an independent observer. In the [002F supervised pass](../../../Tools/LalaDevelopmentTools/Qualification_002F.md) manager mode tracked native Replay and Live while DataCore retained Replay after disconnect. Treat that lookup as potentially stale until revalidated.

## Development properties

All names have the prefix `LalaDevelopmentTools.Replay.`. No settings or persistent binding required.

|Suffix|Type|Meaning|
|---|---|---|
|Available|Boolean|True after initialisation until retirement. Data may still be unavailable.|
|Version|String|Independent assembly and file version.|
|Sequence|Int64|Accepted samples, including missing inputs. Zero while waiting or retired.|
|ObservationState|String|Waiting, NoCallbackManager, NoFrame, NoMode, Unrecognised, Reported, Stale or Retired. FrameFault isolates a failed frame read.|
|FrameMode|String|Exact Live, Record or Replay from a fresh Reported frame. Otherwise Unknown.|
|ManagerState|String|Observed for two matching recognised reads, Changing on mismatch, Unknown on unreadable mode, Unavailable for no callback manager, NoManager or Fault for absent or failed GameManager. Also Waiting, Stale or Retired.|
|ManagerMode|String|Live, Record or Replay for fresh Observed manager state. Otherwise Unknown.|
|StatusState|String|Absent, Fault, Unavailable, Uncertain, OutsideReplay, Inconsistent, Incomplete or Populated. Also Waiting, Stale or Retired.|

OutsideReplay means a status object exists outside Replay. Inspect its private fields for retained or empty values. Populated is a basic file, position, timing and pause completeness check. Validate range, identity, progress and faults independently. Position and speed are raw SDK integers. Neither a present object nor one non-throwing read proves that playback is running. No value is substituted for another source.

## Private history

Init creates an instance-specific header in `%LOCALAPPDATA%\LalaDevelopmentTools\Evidence\<guid>.pending`. Each sample adds a bounded value-only row to memory. Retain the initial sample and the last 2,048 at most (about 17 minutes at 2 Hz, 2,049 rows maximum). An initial sequence gap marks rollover. End retires publication, detaches delegates, writes the retained rows once and renames the file to .csv. The observer adds Reader to the CSV. The worker advertises the initial offer after two clean Live observations, exclusively claims one JSON request per nonce and publishes numbered observations and phases. The controller corroborates both native journals. End cancels admission, signals the worker, waits at most 1.5 seconds for it during export and writes a separate event history. A crash or failed export can leave only a header or partial pending file. Require a complete CSV, matching instance, sequence and Ended evidence. Archive privately before removal.

Each row carries UTC, monotonic elapsed milliseconds, instance, sequence, managed thread ID, measured read time, callback manager and frame presence, raw and normalised frame mode, frame state, independent DataCore value, manager identity and modes, status identity and validity, basename, metadata presence/car/track/description, position, total records, timestamp flags, multiplier, pause, range and faults. Blank nullable fields are unknown. A sample start is not the instant of a transition. Treat captures as private untrusted text. Parse with Import-Csv, never publish the raw file.

Each failed field records the exception type and bounded message privately. Subsequent attempts for that field and mode key are suppressed for the instance. Pre-mode reads use the Unknown key. Unaffected fields continue. No repeated shared-log exception messages.

## Lifecycle and shared log

Init rolls back partial registration. End retires before detach. A detach failure makes cleanup uncertain. The fixed format is `[LalaDevTools] <event> v=0.6.0.0 id=<32 hex> samples=<decimal>`. Events are Started, InitFault, SampleFault, CleanupFault, ExchangeAborted, ExchangeFault, ExportFault and Ended. A detected abort withdraws permission, drains queued evidence and reports ExchangeAborted. Worker or rejection publication faults report ExchangeFault. Both invalidate qualification. History and event exports are attempted independently. ExportFault covers a failed finish operation, including worker join timeout or file failure. SampleFault retires an unexpected whole-sampler failure. ExportFault leaves evidence unqualified. Ended alone cannot prove a successful export.

[ReplayGuard](../../../Tools/Snapshot/ReplayGuard.ps1) and [successive campaigns](../../../Tools/Snapshot/Campaign.ps1) read the shared log. The fixture checks both and the [experimental pair parser](../../../Tools/LalaDevelopmentTools/PairState.ps1) against normal and fault lines, including fragmented input and native positive controls. Never use development messages as native transport or worker acknowledgement.
