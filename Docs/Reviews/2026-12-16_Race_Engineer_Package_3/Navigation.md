# Dash Studio navigation

1200 × 800. Coordinates below are left, top, width, height in design pixels. Each target uses a native screen jump or a plugin action. RETURN resets to Overview. Automatic pit is a dismissible overlay. Class and the embedded H2H view occupy the full width.

```mermaid
flowchart TD
  Overview -->|Race remaining| Race_Plan
  Overview -->|Stint remaining| Stint
  Overview -->|Temperatures| Weather
  Overview -->|Conditions| Weather
  Overview -->|Racing ahead| Ahead
  Overview -->|Racing behind| Behind
  Overview -->|Class leader| Class
  Overview -->|Our car| Our_car
  Overview -->|Fuel and stint| Fuel
  Overview -->|Next pit stop| Pit
  Overview -->|Graphic| Traffic
  Our_car --> H2H
  Our_car --> Stint
  Fuel --> Confirm
  Pit --> Adjust
  Adjust --> Pit
  Race --> Class
  Race --> Race_Plan
  Race_Plan --> Race
  AutoPit{AutoPit and PitPopup} -.-> Automatic_pit
```

Header order runs Race Plan, Stint, Weather, Weather. Both temperature and conditions go to Weather. The left column opens Ahead, Our car and Behind. The right opens Class, Fuel and Pit. The traffic scale is separate from the Traffic detail link.

## Overview

`37330594-3637-554a-9a4a-531681515a13`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|5, 5, 290, 84|Race Plan|
|Element5|305, 5, 290, 84|Stint|
|Element8|605, 5, 290, 84|Weather|
|Element11|905, 5, 290, 84|Weather|
|Element16|5, 97, 440, 225|Ahead|
|Element21|5, 565, 440, 225|Behind|
|Element26|455, 97, 440, 225|Class|
|Element31|5, 331, 440, 225|Our car|
|Element36|455, 331, 440, 225|Fuel|
|Element41|455, 565, 440, 225|Pit|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|
|TrafficOpen76|905, 738, 290, 52|Traffic|
|Element78|0, 0, 1200, 94|LalaLaunch.RE.Acknowledge|

## Ahead

`e449cac8-d4f3-5692-8dfa-09fa2d500fe5`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview|
|Element52|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|
|TrafficOpen76|905, 738, 290, 52|Traffic|

## Behind

`8620fee0-11e2-5196-bc7b-710c464417bd`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview|
|Element52|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|
|TrafficOpen76|905, 738, 290, 52|Traffic|

## Our car

`adebab10-1552-5a11-8ac7-9d52040e9b05`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview|
|Element14|6, 576, 894, 90|H2H|
|Element16|6, 672, 894, 90|Stint|
|Element52|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|
|TrafficOpen76|905, 738, 290, 52|Traffic|

## H2H

`6a8153f2-ee43-5190-92c2-1441f32c7417`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview|
|Element4|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|

## Class

`79d699a2-2dd5-5bf2-9f95-e94e7da45944`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview|
|Element12|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|

## Fuel

`0460a436-95a1-50a4-84d1-95fd9e27b6b9`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview|
|Element10|6, 384, 299, 89|LalaLaunch.RE.Push|
|Element12|311, 384, 299, 89|LalaLaunch.RE.Normal|
|Element14|616, 384, 284, 89|LalaLaunch.RE.Save|
|Element20|6, 672, 894, 90|Confirm + LalaLaunch.RE.Preview|
|Element56|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|
|TrafficOpen76|905, 738, 290, 52|Traffic|

## Confirm

`cc652354-8476-5530-9d27-c247d10933d9`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview + LalaLaunch.RE.Cancel|
|Element8|6, 288, 451, 89|LalaLaunch.RE.LitreDown|
|Element10|463, 288, 437, 89|LalaLaunch.RE.LitreUp|
|Element14|6, 480, 451, 89|LalaLaunch.RE.BurnDown|
|Element16|463, 480, 437, 89|LalaLaunch.RE.BurnUp|
|Element18|6, 576, 448, 90|LalaLaunch.RE.Preview|
|Element20|460, 576, 440, 90|LalaLaunch.RE.Apply|
|Element58|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|
|TrafficOpen76|905, 738, 290, 52|Traffic|

## Pit

`f592cf25-7ba1-5b37-b84c-a9dbf0f83f09`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview|
|Element4|6, 96, 448, 89|LalaLaunch.RE.ZeroMax|
|Element6|460, 96, 440, 89|LalaLaunch.RE.Tyres|
|Element16|6, 672, 894, 90|Adjust|
|Element52|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|
|Element54|6, 576, 894, 89|LalaLaunch.RE.ToggleServices|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|
|TrafficOpen76|905, 738, 290, 52|Traffic|

## Adjust

`2b71c7f9-5438-50fc-ba07-1e83f832bcb4`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview|
|Element4|6, 96, 448, 89|LalaLaunch.RE.ZeroMax|
|Element6|460, 96, 440, 89|LalaLaunch.RE.Tyres|
|Element8|6, 192, 451, 89|LalaLaunch.RE.AddDown|
|Element10|463, 192, 437, 89|LalaLaunch.RE.AddUp|
|Element12|6, 288, 448, 89|LalaLaunch.RE.TearOff|
|Element14|460, 288, 440, 89|LalaLaunch.RE.Repair|
|Element20|6, 672, 894, 90|Pit|
|Element56|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|
|Element58|6, 576, 894, 89|LalaLaunch.RE.ToggleServices|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|
|TrafficOpen76|905, 738, 290, 52|Traffic|

## Automatic pit

`317301e9-8224-5e0b-848f-5f5844775961`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element3|6, 672, 894, 90|LalaLaunch.RE.DismissPit|
|Element5|6, 96, 448, 89|LalaLaunch.RE.ZeroMax|
|Element7|460, 96, 440, 89|LalaLaunch.RE.Tyres|
|Element51|0, 0, 1200, 94|LalaLaunch.RE.Acknowledge|
|Element53|6, 576, 894, 89|LalaLaunch.RE.ToggleServices|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|

## Stint

`038e97a2-9c74-513e-8b27-e977238cd97a`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview|
|Element52|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|
|TrafficOpen76|905, 738, 290, 52|Traffic|

## Weather

`016ec14f-d52f-5bbf-965c-d92ad2240492`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview|
|Element44|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|
|TrafficOpen76|905, 738, 290, 52|Traffic|

## Race

`363fad3c-5140-51bb-8dea-3438dd052807`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview|
|Element14|6, 576, 894, 90|Class|
|Element50|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|
|Element52|6, 672, 894, 90|Race Plan|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|
|TrafficOpen76|905, 738, 290, 52|Traffic|

## Traffic

`56678218-a1a0-5f47-9cdb-48300e7ee015`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview|
|Element45|540, 403, 360, 58|LalaLaunch.RE.TrafficScale|
|Element81|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|

## Race Plan

`065cba04-964a-59b1-b8b2-9ecf4faa23aa`

|Layer|Rectangle|Destination or action|
|---|---|---|
|Element2|905, 6, 290, 82|Overview|
|Element43|0, 0, 903, 94|LalaLaunch.RE.Acknowledge|
|RaceLink|6, 696, 894, 93|Race|
|SetScale|905, 97, 290, 49|LalaLaunch.RE.TrafficScale|
|TrafficOpen76|905, 738, 290, 52|Traffic|
