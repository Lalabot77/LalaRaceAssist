# Development plugin observation contract

[Lala Development Tools](../../../Tools/LalaDevelopmentTools/README.md) owns only the five delegates below. These are disposable development diagnostics outside the LalaLaunch property catalogue, dashboard contracts and Property Snapshot groups. No production code acquires them. Disabling or removing the plugin leaves no required provider.

## Read boundary

The installed SDK example uses `IDataPlugin` with Init, DataUpdate and End. The [vendor SDK guidance](https://github.com/SHWotever/SimHub/wiki/Plugin-and-extensions-SDKs) limits support to examples. Treat the normalised frame string as a declared field of information whose transport semantics remain unqualified. The callback supplies a PluginManager argument, distinct from its GameManager. The plugin checks only the argument's presence and reads `GameData.NewData?.ReplayMode` on the callback itself when available. No polling of mutable SDK objects, cross-thread waits or dependency on a UI dispatcher.

A registered delegate reads an immutable local observation. Sampling starts on the first callback and is limited by a monotonic half-second interval. Sequence counts accepted samples including missing data. On a property read two seconds or more after a sample, state becomes Stale and mode becomes Unknown without needing another callback. Waiting has no sample. A frozen display cannot detect its own staleness. Individual reads may span samples.

|SimHub property|Type|Meaning|
|---|---|---|
|LalaDevelopmentTools.Replay.Available|Boolean|True after all registrations until retirement. Independent of data validity.|
|LalaDevelopmentTools.Replay.Version|String|Assembly and file version, 0.1.0.0.|
|LalaDevelopmentTools.Replay.ObservationState|String|Waiting, NoCallbackManager, NoFrame, NoMode, Unrecognised, Reported, Stale or Retired. First missing input wins.|
|LalaDevelopmentTools.Replay.FrameMode|String|Exact Live, Record or Replay only for a fresh Reported frame. Otherwise Unknown.|
|LalaDevelopmentTools.Replay.Sequence|Int64|Starts at zero for each active lifetime. Retirement clears the cache.|

`NoFrame` means absent GameData or NewData. `NoMode` covers null or empty strings. A recognised value does not establish SimHub transport state or distinguish native simulator replay. No direct GameManager, ReplayStatus, filename, progression or acknowledgement claim. Never infer Live from idle, a null property, GameRunning or IsGameReplay.

## Lifecycle and shared log

Init generates a GUID, attaches five delegates and rolls back completed registrations on failure. End retires the cache before detaching delegates in reverse order and clearing the manager reference. An in-flight sample uses compare-and-exchange to avoid replacing a retired state. A failed sample retires observation until another lifecycle. No event subscriptions or worker threads. A host detach failure leaves delegate removal uncertain and requires review.

`[LalaDevTools] <event> v=0.1.0.0 id=<32 hex> samples=<decimal>` uses Started, Ended, InitFault, SampleFault or CleanupFault. Only lifecycle and fault paths log. The count on Ended is the last cached sequence, zero if already retired. No exception details, host strings, paths, mode names or user input are interpolated. Logger failure cannot establish successful cleanup.

[ReplayGuard](../../../Tools/Snapshot/ReplayGuard.ps1) and [successive campaigns](../../../Tools/Snapshot/Campaign.ps1) consume the shared log. Test the complete line, including variable fields, after any vocabulary or parser change. The offline fixture feeds fault and normal lines to both parsers, including fragmented successive input. Native Live and wrap controls must still trigger. Never use these development lines as native playback, Snapshot, finish, shutdown or worker evidence.
