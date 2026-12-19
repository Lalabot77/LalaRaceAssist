# Assembly verification fixtures

These one-off review probes have no runtime hooks. Use an isolated writable build output containing the exact Release DLL and its dependencies. Never point at an installation or a real history directory. Keep all source-derived samples private. Build each executable independently from the corresponding file with Visual Studio Roslyn csc.exe, /langversion:7.3 /platform:x86 /target:exe, the Framework 4.8 reference assemblies, LaunchPlugin.dll and Newtonsoft.Json.dll.

* ColdStore.exe seed GUID followed by ColdStore.exe check GUID in a **second process**. Supply the same newly generated GUID twice. Writes deliberately damaged files only under Store-GUID beside the executable. Exit 2 on A is the missing orphan rejection.
* Endurance.exe uses a new synthetic Run-GUID directory. It accelerates the session clock. File flushing takes real time. No real simulator, roles or display are involved.
* Timeline.exe sample.tsv and Age.exe sample.tsv use the private tab-separated [recorded adapter](../../../../Tools/EngineerRecording.cs) schema. Preserve linking across anonymised identities. Use D for Early Stint, S for As Spotter and C for solo. Select the first frame per occupied integer second, plus every D frame in seconds 76–77 and 2590–2689, and S seconds 1294–1297, 1430–1462 and 1541–1560 inclusive. Preserve the last column as the zero-based source frame index. Age holds a callback and resumes at the next selected sample. Timeline uses a scripted manual input. No commands are connected.
* RankProbe.exe checks self comparison on A, F and G. For G pass spot.csv to exercise all rank frames. The projected class, identity, rival and publication scheduler are synthetic. Only the official rank, session clock and offset are fed from the source. Recovery means a valid competing target on a later eligible projection.
* Segments.exe R06.csv R02.csv Solo.csv emits observations to compare with the tables manually. Use every frame in the file. It selects a callback on tracked state changes or after at least 250 ms of recording time. It injects a synthetic solo identity and a measured amount. Driver authority during replay, real roster agreement, full feed priority and real service completion cannot be inferred from that fixture.

CSV inputs use invariant unquoted scalar fields, header first, true/false booleans and no names. First twelve columns for both CSV fixtures follow this order.

~~~text
frame,offset,time,num,phase,player,camera,lap,fuel,rank,pct,lane
~~~

Frame is the zero-based recording ordinal. Offset is indexed seconds. Then take SessionTime, SessionNum, SessionState, PlayerCarIdx, CamCarIdx, Lap, FuelLevel and the player slots of CarIdxClassPosition, CarIdxLapDistPct and CarIdxOnPitRoad. For Segments append the following fields.

~~~text
scalar,stall,active,on,car,speed,points,last,complete,surface,flag,localflag
~~~

Use OnPitRoad, PlayerCarInPitStall, PitstopActive, IsOnTrack, IsOnTrackCar, Speed, PlayerCarTeamIncidentCount, the player slots of CarIdxLastLapTime, CarIdxLapCompleted and CarIdxTrackSurface, SessionFlags and the player slot of CarIdxSessionFlags. The final two columns are for private review only. No assertions about penalties follow from them.
