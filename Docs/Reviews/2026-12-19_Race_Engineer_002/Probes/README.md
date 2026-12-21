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

### Optional R06 flag control

Run Segments.exe --r06-flags R06.csv using the full source index in order. This variant also takes both flag fields as state transitions. It supplies session 1 as a race and injects the sampled literal unlimited for IncidentLimit. Check WeekendOptions independently on the recording before use. Only this variant calls GetCompromisedFlagBits directly using a fabricated valid slot for the player, with actual surface and indexed bits. Exit 2 is expected on A, F and G because the flag helper reports repair for bit 0x80000. It would also result from missing incident data or a missing stimulus. Inspect the counts. No simulator connection, owner priority decision, service or penalty adjudication.

### PlanProbe.exe

Use the same isolated Release directory and references. This synthetic fixture advances a local four-run schedule with a pre-green frame, two pit visits, a driver substitution and a tracking interruption. Repeat with a rolling start where the car reaches the line five seconds after green. The indexed pair (lap, completed) advances from (0, −1) to (1, 0). Follow must refuse before that crossing and accept after it. A separate late start must refuse Follow. The fixture writes only new Plan-GUID directories. It does not exercise the import button, Strategy, a host clock or a simulator connection.

### PlanImport.exe and Segments.exe --r02-reset R02.csv

Compile PlanImport using the same Framework and x86 settings. Include PresentationCore, PresentationFramework, WindowsBase and System.Xaml. Pass the SimHub installation directory as the only argument for dependency resolution. This creates an inert FuelCalcs instance, a compiled WPF control and a new Import-GUID folder beside the executable. No live Strategy, settings, input binding or native transport. The field comparison checks values and references, without recursively comparing mutable objects.

The reset variant adds two forced callbacks to the existing reduced R02 procedure, immediately before the last practice entry with valid progress and immediately before qualifying cooldown. Check the synthetic editor token, pit dismissals, history and next record before publication. The raw session discontinuities stay in the fixture. Exit 2 on A records a retained dismissal at 73230.

### Optional role window

Run Timeline.exe redacted.tsv --role relief.csv from the exact assembly directory. Same build and redaction as Timeline. The private CSV has frame,offset,time,num,phase,player,camera,lap,fuel,rank,pct,lane in that order with one header row and invariant numbers. Use ordinal, elapsed recording seconds, native session time, session number and state, indexed player, camera, lap, FuelLevel, rank, distance fraction and indexed pit state. Reject duplicate offset keys after rounding to seven decimal places. Expect source frames 149255–150885 from Early Stint and a one-to-one role join. Three projection phases. Read FuelSource immediately after each session update and again after any scheduled projection. The first observation must not report measured fuel after loss, even if the second would correct it. Start in lane. No transfer to the continuous history test.

### Silent callback test

The default Age test delivers a callback at the frozen clock after 2.1 seconds. Also run Age.exe redacted.tsv --silent. No intermediate callback. The first pair uses the real elapsed wait and recorded next sample. For the other pairs age the previous frame by three seconds and override the next session clock using the first clock ±1 and ±10 s. These are controlled engine inputs, not real SimHub seeks. Offset and frame in the printout identify the source row prior to any override. Each test opens a preview, checks stale withdrawal and tests old dashboard and WPF tokens after fresh publication. It does not establish a pause signal, renderer expiry, or detection of a short fresh seek.

### PlanProbe.exe SebringIndexed.csv

Optional rolling-start replay test. Use 20241227_230039, first Sebring race in session 2. Use the Segments schema with column 7 (zero-based) set to **CarIdxLap for the player**. Include 57328–211318 inclusive. All frames through 57616, then each lane transition and the first frame at least 250 ms after the last selection. The fixture uses one redacted slot with simulated identity and inputs, a five-run fixed plan, the observed clock, race state, incidents, progress, lap fields and pit status. Require no Follow until the first crossing, then a lock and continued attachment through three visits. A lane entry proves neither service nor a driver change. No host scheduler or rendered controls are exercised.

### 002C · Follow002C and Withdrawal002C

Use the assembly instructions above. Run Follow002C.exe without arguments for the synthetic checks. Then pass the private indexed 20241227_230039 CSV as the sole argument, including frame 201325. The zero-based fields are frame 0, offset seconds 1, session time 2, phase 4, indexed lap 7, progress fraction 10, lane 11, points 18, last lap 19, completed 20 and surface 21. Use original frame order. The projection scheduler and plan are controlled inputs. No driver fuel result comes from this probe.

Pass the same private spot.csv as RankProbe to Withdrawal002C.exe. The fixture uses real assembly Update, Publish and Read, with class and physical fields seeded on each scheduled projection. The return counter is seeded, so use the separate RankProbe and installed attempts for recovery evidence. See [results and limits](../002C.md).

Pass the SimHub installation directory to Interval002C.exe only to resolve assembly references. The isolated fixture does not initialise a plugin. It seeds the learning dependency and exercises the two callback intervals. It does not run a full lap or determine the caller cadence.

## Follow002D

Run Follow002D.exe with a private invariant CSV as the sole argument. See [002D](../002D.md) for ordinal coverage. Retain the 002C indexed starting rows including 57615/57616, sample outside visits as in 002C, and include all three full lane segments with immediate approach and exit. The twelve scalar columns above are followed by scalar,stall,active,on,car,speed,points,last,complete,surface,flag,localflag. Speed uses m/s. Pit phase and plan are synthetic. The compiled CORE 022 owner receives indexed level and stall samples. Output is a regression comparison only. Never commit the source fixture.
