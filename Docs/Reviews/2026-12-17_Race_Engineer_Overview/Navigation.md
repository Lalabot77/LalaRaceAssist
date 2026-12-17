# Navigation and component map

Root 1200 × 800. Rectangles are x, y, width, height in dashboard units, including parent group offsets. Use the search field on the named screen. Dash Studio lists upper paint layers first. RE actions below use the LalaLaunch.RE. prefix. Every ordinary detail returns directly to Overview. The optional lane overlay dismisses to the underlying screen. A message tap is local and can reveal another alert.

```mermaid
flowchart LR
  H[Overview] --> |Race| P[Race Plan]
  P --> R[Race]
  H --> |Remaining| S[Stint]
  H --> |Track / air or conditions| W[Weather]
  H --> A[Ahead]
  H --> C[Our car]
  C --> X[H2H]
  H --> B[Behind]
  H --> |Leader| L[Class]
  H --> F[Fuel]
  F --> Q[Confirm]
  H --> I[Pit]
  I --> J[Adjust]
  J --> I
  H --> |Widgets| T[Traffic]
  D[All ordinary details] --> |RETURN| H
  O[Optional automatic pit] --> |Dismiss| U[Underlying screen]
```

Weather is the current track-status destination. Traffic is provisional gallery content. Class and H2H use the body width. The overview, automatic pit and twelve ordinary details each carry the same 290 × 693 EngineerTraffic definition at 905,97. Its title button at child 0,0,290,49 invokes TrafficScale. The parent owns the gallery hit area, absent on Traffic itself and the automatic overlay. Detail navigation is a foreground, never a destination. Its opaque mask covers only the title. The parent RETURN tap remains active. Confirm also cancels the preview. H2H cycles internally, subject to driver eligibility. See the [maintenance guide](../../Features/Race_Engineer_Dash_Studio.md).

|Screen|ScreenId|Linked foreground|
|---|---|---|
|Overview|37330594-3637-554a-9a4a-531681515a13|—|
|Ahead|e449cac8-d4f3-5692-8dfa-09fa2d500fe5|Detail navigation|
|Behind|8620fee0-11e2-5196-bc7b-710c464417bd|Detail navigation|
|Our car|adebab10-1552-5a11-8ac7-9d52040e9b05|Detail navigation|
|H2H|6a8153f2-ee43-5190-92c2-1441f32c7417|Detail navigation|
|Class|79d699a2-2dd5-5bf2-9f95-e94e7da45944|Detail navigation|
|Fuel|0460a436-95a1-50a4-84d1-95fd9e27b6b9|Detail navigation|
|Confirm|cc652354-8476-5530-9d27-c247d10933d9|Detail navigation|
|Pit|f592cf25-7ba1-5b37-b84c-a9dbf0f83f09|Detail navigation|
|Adjust|2b71c7f9-5438-50fc-ba07-1e83f832bcb4|Detail navigation|
|Automatic pit|317301e9-8224-5e0b-848f-5f5844775961|—|
|Stint|038e97a2-9c74-513e-8b27-e977238cd97a|Detail navigation|
|Weather|016ec14f-d52f-5bbf-965c-d92ad2240492|Detail navigation|
|Race|363fad3c-5140-51bb-8dea-3438dd052807|Detail navigation|
|Traffic|56678218-a1a0-5f47-9cdb-48300e7ee015|Detail navigation|
|Race Plan|065cba04-964a-59b1-b8b2-9ecf4faa23aa|Detail navigation|
|Detail navigation|781863d6-60e5-40c0-ac3c-ff706a328441|—|

## Native root buttons

|Page|Name|Rectangle|Destination|Engineer action|
|---|---|---|---|---|
|Overview|Header.Race.Tap|5, 5, 290, 84|Race Plan|—|
|Overview|Header.Stint.Tap|305, 5, 290, 84|Stint|—|
|Overview|Header.Temps.Tap|605, 5, 290, 84|Weather|—|
|Overview|Header.Conditions.Tap|905, 5, 290, 84|Weather|—|
|Overview|Ahead.Tap|5, 97, 440, 225|Ahead|—|
|Overview|Behind.Tap|5, 565, 440, 225|Behind|—|
|Overview|Leader.Tap|455, 97, 440, 225|Class|—|
|Overview|Team.Tap|5, 331, 440, 225|Our car|—|
|Overview|Fuel.Tap|455, 331, 440, 225|Fuel|—|
|Overview|Pit.Tap|455, 565, 440, 225|Pit|—|
|Overview|Traffic.Gallery.Tap|905, 738, 290, 52|Traffic|—|
|Overview|Message.Acknowledge|0, 0, 1200, 94|—|Acknowledge|
|Ahead|Traffic.Gallery.Tap|905, 738, 290, 52|Traffic|—|
|Ahead|Ahead.GoTo.Overview.Tap|905, 6, 290, 82|Overview|—|
|Behind|Traffic.Gallery.Tap|905, 738, 290, 52|Traffic|—|
|Behind|Behind.GoTo.Overview.Tap|905, 6, 290, 82|Overview|—|
|Our car|Ourcar.GoTo.H2H.Tap|6.0, 576.0, 894, 90.0|H2H|—|
|Our car|Ourcar.GoTo.Stint.Tap|6.0, 672.0, 894, 90.0|Stint|—|
|Our car|Traffic.Gallery.Tap|905, 738, 290, 52|Traffic|—|
|Our car|Ourcar.GoTo.Overview.Tap|905, 6, 290, 82|Overview|—|
|H2H|H2H.GoTo.Overview.Tap|905, 6, 290, 82|Overview|—|
|Class|Class.GoTo.Overview.Tap|905, 6, 290, 82|Overview|—|
|Fuel|Fuel.Push.Tap|6.0, 384.0, 299.0, 89.0|—|Push|
|Fuel|Fuel.Normal.Tap|311.0, 384.0, 299.0, 89.0|—|Normal|
|Fuel|Fuel.Save.Tap|616.0, 384.0, 284.0, 89.0|—|Save|
|Fuel|Fuel.GoTo.Confirm.Tap|6.0, 672.0, 894, 90.0|Confirm|Preview|
|Fuel|Traffic.Gallery.Tap|905, 738, 290, 52|Traffic|—|
|Fuel|Fuel.GoTo.Overview.Tap|905, 6, 290, 82|Overview|—|
|Confirm|Confirm.LitreDown.Tap|6.0, 288.0, 451.0, 89.0|—|LitreDown|
|Confirm|Confirm.LitreUp.Tap|463.0, 288.0, 437.0, 89.0|—|LitreUp|
|Confirm|Confirm.BurnDown.Tap|6.0, 480.0, 451.0, 89.0|—|BurnDown|
|Confirm|Confirm.BurnUp.Tap|463.0, 480.0, 437.0, 89.0|—|BurnUp|
|Confirm|Confirm.Preview.Tap|6.0, 576.0, 448.0, 90.0|—|Preview|
|Confirm|Confirm.Apply.Tap|460.0, 576.0, 440.0, 90.0|—|Apply|
|Confirm|Traffic.Gallery.Tap|905, 738, 290, 52|Traffic|—|
|Confirm|Confirm.GoTo.Overview.Tap|905, 6, 290, 82|Overview|Cancel|
|Pit|Pit.ZeroMax.Tap|6.0, 96.0, 448.0, 89.0|—|ZeroMax|
|Pit|Pit.Tyres.Tap|460.0, 96.0, 440.0, 89.0|—|Tyres|
|Pit|Pit.GoTo.Adjust.Tap|6.0, 672.0, 894, 90.0|Adjust|—|
|Pit|Pit.ToggleServices.Tap|6.0, 576.0, 894, 89.0|—|ToggleServices|
|Pit|Traffic.Gallery.Tap|905, 738, 290, 52|Traffic|—|
|Pit|Pit.GoTo.Overview.Tap|905, 6, 290, 82|Overview|—|
|Adjust|Adjust.ZeroMax.Tap|6.0, 96.0, 448.0, 89.0|—|ZeroMax|
|Adjust|Adjust.Tyres.Tap|460.0, 96.0, 440.0, 89.0|—|Tyres|
|Adjust|Adjust.AddDown.Tap|6.0, 192.0, 451.0, 89.0|—|AddDown|
|Adjust|Adjust.AddUp.Tap|463.0, 192.0, 437.0, 89.0|—|AddUp|
|Adjust|Adjust.TearOff.Tap|6.0, 288.0, 448.0, 89.0|—|TearOff|
|Adjust|Adjust.Repair.Tap|460.0, 288.0, 440.0, 89.0|—|Repair|
|Adjust|Adjust.GoTo.Pit.Tap|6.0, 672.0, 894, 90.0|Pit|—|
|Adjust|Adjust.ToggleServices.Tap|6.0, 576.0, 894, 89.0|—|ToggleServices|
|Adjust|Traffic.Gallery.Tap|905, 738, 290, 52|Traffic|—|
|Adjust|Adjust.GoTo.Overview.Tap|905, 6, 290, 82|Overview|—|
|Automatic pit|Automaticpit.DismissPit.Tap|6.0, 672.0, 894, 90.0|—|DismissPit|
|Automatic pit|Automaticpit.ZeroMax.Tap|6.0, 96.0, 448.0, 89.0|—|ZeroMax|
|Automatic pit|Automaticpit.Tyres.Tap|460.0, 96.0, 440.0, 89.0|—|Tyres|
|Automatic pit|Automaticpit.ToggleServices.Tap|6.0, 576.0, 894, 89.0|—|ToggleServices|
|Automatic pit|Message.Acknowledge|0, 0, 1200, 94|—|Acknowledge|
|Stint|Traffic.Gallery.Tap|905, 738, 290, 52|Traffic|—|
|Stint|Stint.GoTo.Overview.Tap|905, 6, 290, 82|Overview|—|
|Weather|Traffic.Gallery.Tap|905, 738, 290, 52|Traffic|—|
|Weather|Weather.GoTo.Overview.Tap|905, 6, 290, 82|Overview|—|
|Race|Race.GoTo.Class.Tap|6.0, 576.0, 894, 90.0|Class|—|
|Race|Race.GoTo.Race Plan.Tap|6.0, 672.0, 894, 90.0|Race Plan|—|
|Race|Traffic.Gallery.Tap|905, 738, 290, 52|Traffic|—|
|Race|Race.GoTo.Overview.Tap|905, 6, 290, 82|Overview|—|
|Traffic|Traffic.TrafficScale.Tap|540.0, 403.0, 360.0, 58.0|—|TrafficScale|
|Traffic|Traffic.GoTo.Overview.Tap|905, 6, 290, 82|Overview|—|
|Race Plan|RaceLink|6, 696, 894, 93|Race|—|
|Race Plan|Traffic.Gallery.Tap|905, 738, 290, 52|Traffic|—|
|Race Plan|RacePlan.GoTo.Overview.Tap|905, 6, 290, 82|Overview|—|
|Detail navigation|Message.Acknowledge|0, 0, 903, 94|—|Acknowledge|
