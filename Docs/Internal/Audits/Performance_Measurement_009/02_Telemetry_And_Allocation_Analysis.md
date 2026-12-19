# TASK 009 — Performance Investigation and Measurement Tooling
## #948 · TH09

LalaLaunch.cs has two Update expressions and three scheduled entries. Capture all arguments and state after **each** invocation, even with equal session time.

|Order|Inputs and possible differences|Observable boundary|
|---|---|---|
|12329 direct|After Pit.Update, inLane from PitEngine with GameData fallback (12155), current or last-five or best pace, stop loss, model key, lap count, player fraction, shift clock helper, remaining, session flags, recent lane <1 s or lap latch, refreshed eligibility, checkpoint reader, League matcher|Before debrief, current CarSA crossing, RaceFinish capture and H2H. Removing this can shift a target by a tick|
|13097 poll|After CarSA, entry log or NotifyPitExitLine (12555), service learning, possible Engineer publication, fresh fuel/LapRef/best and combo. Helper 21201–82 rereads pace, loss, key, player, arrays and clocks (safe SessionTime default 0), raw OnPitRoad OR GameData lane, recomputes trip and eligibility, refreshes checkpoint access and League match|Refreshes presentation names explicitly. Publication precedes live properties, session transition and possible reset|
|13244 edge|Raw road flag at 13210 differs from saved value, either direction. Same helper, after live/Shift and session handling, rereads even road and UTC recency|Can republish after reset or new lane information. Final state reaches health and host getters|

Opponents.cs 94–161 resets on leaving eligibility, invalidates roster, outputs, model and predictor on invalid snapshot, otherwise publishes rows, class learning/counts and race order. Predictor is Race-only, with the 2119–48 throttle downstream of build. 1460–1524 and 1694–1792 maintain held rows (2 s, reject negative age/index mismatch, clear on rewind), touch entities and ingest fresh laps again. Check repeated ingestion even for equal inputs. Never assume idempotence. Unresolved counts, same-number rivals, pace-car anomalies and League effective rank (LalaLaunch 10577–99) affect finish and H2H. CarSA uses native multiclass state at 12361 and owns physical slots. H2H takes race selectors at 12465–66. The direct publication is required by this ordering. Later calls overlap in work, but neither is proven removable, especially across simultaneous edge and session changes.

### Counting the clean path

Opponents.cs 848–955,1023–1055,1086–1219,1225–1242,1282–1311. Valid player, seven arrays, 64 DriversNN probes, N unique normal rows, other probes missing, no pace flags and nonblank numbers. Three scalars + seven arrays + 64 index reads = 74. Per row add two identity reads, six negative pace checks, ten BuildRow reads and two class fields. Thus 74+20N within Build. Name and abbreviated name also repeat across pace checks and row building. Leave them alone until anomaly cases are covered.

|N|Current|Number and colour reused|Saved once / three builds|
|---:|---:|---:|---:|
|1|94|92|2 / 6|
|20|474|434|40 / 120|
|60|1274|1154|120 / 360|
|64|1354|1226|128 / 384|

Blank number adds raw fallback twice versus once if stable. Duplicate indices, skipped identities, short arrays, reliable-competitor checks, invalid player and early exits change totals. Held-only rows add no fresh identity reads. Limit an experiment to passing resolved number and normalized colour from skip-key creation to the same row. Keep raw formatting, player exception, success-only seen index and all publication steps. A mid-row replacement falsifies reuse. Require a provider guarantee or leave unchanged.

## #949 · TH27 separate from TH10 and #942

RejoinAssistEngine.cs 474–490,615,299–470. On a running frame, reason/suppression processing precedes assessment. Clear defaults precede non-iRacing return. Read float estimate then require nonempty float lap fractions. Player int/long else 0, own fraction default 0, length fallback 5 km. S is lap length truncated by present estimate length. No independent clamp to 64 here. Skip player only if in range. For M remaining indices and R negative surfaces, request M surfaces and M−R pit arrays. Wrong type, missing or short filter falls through. True pit rejects. Even invalid fractions pay both reads after surface passes.

|S with player|1|8|20|60|64|
|---|---:|---:|---:|---:|---:|
|All in world|0|14|38|118|126|
|First-use local references|0|2|2|2|2|

All NIW gives M → one for M>0. Invalid player can yield 128 at 64. Use separate attempted flags so null is cached only under verified stable availability. Preserve first use, bounds, type tests and per-slot element access. A replaced array can diverge, a stable reference can mutate in place, and reducing calls can change sampling time. No cross-tick cache or copy.

Positive opponent fraction, wrapped gap (0,0.6], distance and positive estimate or speed fallback feed independent minima. Preserve far (>200 m) and spike (<0.45 s beyond 35 m) rejection, dropout, EMA state, speed scaling, severity and existing reset/hold order. #968/#939 phase-shift evidence concerns interpretation. A faster lookup must reproduce even suspect outcomes until separately approved.

## #962 · TH36

Messaging/MessageEngine.cs 12–81,219–221 and Messaging/SignalProvider.cs 18–120. Tick creates a provider for evaluator dispatch, including empty periods. Constructor builds a case-insensitive dictionary with backing arrays, 26 insertions and lambda delegates. Instance getters capture the provider through this, some constant lambdas may be compiler-cached. Exact object and boxing counts need CLR measurement. TryGet invokes on demand, converts or returns false/default on null, conversion or getter failure. Legacy unavailable signals, placeholder false and consuming marker pulses differ.

At 4 polls/s over 60 s one engine makes 240 providers and 6,240 entries. One per engine would avoid 239 providers/dictionaries and 6,214 insertions. Values and pulses must remain live. Engine owns readonly manager/plugin references, ResetSession clears evaluation state without rebinding. Settings and telemetry affect returned values and rules, not the key set. Immutable static definitions would need explicit context parameters. Splitting definitions or invalidating on settings change adds lifecycle paths without evidence. Compare one engine-local instance first, recreate on re-init, never share across plugins. Selection awaits full arbitration parity and allocation evidence. Leave definition load #961 alone.
