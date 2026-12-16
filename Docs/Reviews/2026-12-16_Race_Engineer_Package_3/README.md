# Race Engineer · Package 3 review

[Dash Studio owner guide](../../Features/Race_Engineer_Dash_Studio.md) · [Screen coverage](Verification.md) · [Navigation and touch regions](Navigation.md) · [PR #927](https://github.com/Lalabot77/LalaRaceAssist/pull/927)

## Current candidate · 0a29a15

**Accepted for development under #927.** Test runs restored the original files before the separate milestone deployment. [Design and remaining gaps](../../Subsystems/Race_Engineer.md#v02-milestone-coverage). No public release approval. Start with [matched results and gaps](Verification.md). For editing, use the [layer and button map](Navigation.md).

### SimHub 9.13.11 · actual WPF renderer

|[Before · 2295edd](Screenshots/Overview/Before.jpg)|[After · 0a29a15](Screenshots/Overview/After.jpg)|
|---|---|
|![Paused baseline, fixed slots](Screenshots/Overview/Before.jpg)|![Idle candidate, centred ladder](Screenshots/Overview/After.jpg)|

Both are 800 × 534 desktop captures without a current subject. Compare equal headers, the more prominent interactive titles, missing values and the central reference. The first is paused and the second is idle. Neither shows the populated scale. Spotter identities and sensitive content have been excluded from public images.

|Screen and build|Context and expected behaviour|Limits|
|---|---|---|
|[Wide scale · 7d1ff63](Screenshots/Traffic/WideIdle.jpg)|After playback stops, ±25 s remains selected and car markers withdraw|No populated positions in public view|
|[Class · 7d1ff63](Screenshots/Dashboard_Pages/Class.jpg)|Offline, eight columns and a separate leader line|Team inversion checked privately|
|[Race Plan · 7d1ff63](Screenshots/Dashboard_Pages/Plan.jpg)|Direct header route to four schedule slots and Race link|No forecast loaded|
|[Confirm · 7d1ff63](Screenshots/Dashboard_Pages/Confirm.jpg)|Offline, large steps and separate reload and apply|No measured fuel or saved edit|
|[Pit · 7d1ff63](Screenshots/Dashboard_Pages/Pit.jpg)|Offline, local choices only with unavailable amounts|No service authority. Window hover bar visible|
|[Strategy · 7d1ff63](Screenshots/Plugin_Workspaces/HostTrial.jpg)|Actual host, offline trial editor available while live controls disabled|Host styling and scaling differ from fixtures|

### Five compiled WPF workspaces

These use **0a29a15** with synthetic data from the regression harness. The same fixture and dimensions are used in the baseline below. No participant, replay or planner result is implied.

|Workspace|Before|After|What to check and limits|
|---|---|---|---|
|Race Plan|[Inputs first](Screenshots/Plugin_Workspaces/RacePlan.png)|[Schedule first](Screenshots/Plugin_Workspaces/After-RacePlan.png)|More rows fit, future editor visible, midnight and conflicts. Fixed stop count.|
|Strategy|[Service controls](Screenshots/Plugin_Workspaces/Strategy-900.png)|[Source and burn](Screenshots/Plugin_Workspaces/After-Strategy-900.png) · [What If](Screenshots/Plugin_Workspaces/After-Preview.png)|Confirmation age and local trial. Preview is separate from Apply. No finish forecast.|
|Stint History|[Seconds](Screenshots/Plugin_Workspaces/History.png)|[Racing times](Screenshots/Plugin_Workspaces/After-History.png)|Selected note, team points and comparison signs. No attribution of fault.|
|Driver Rotation|[Original roster](Screenshots/Plugin_Workspaces/Rotation.png)|[Revised roster](Screenshots/Plugin_Workspaces/After-Rotation.png)|Consecutive stints and local absence columns. Planned duties only.|
|Competitors|[Original table](Screenshots/Plugin_Workspaces/Competitors.png)|[Revised table](Screenshots/Plugin_Workspaces/After-Competitors.png)|Conditional stop range, observed runs and gap sequence. Synthetic example, text timeline only.|

![Compiled Race Plan with local future assignments](Screenshots/Plugin_Workspaces/After-RacePlan.png)

## Starting point

SimHub 9.13.11 window renderer, **2295edd**, paused replay. Expect identities and service values to withdraw. This shows the starting layout and missing state only. The fixed slots hide relative spacing. First changes target the vertical scale, information hierarchy and readable comparison signs.

![Paused overview before refinement](Screenshots/Overview/Before.jpg)

### Workspace baseline

All five are compiled WPF fixture renders from the Package 2 integration build (Engineer sources identical between 53cfda0 and 2295edd). Names and values are synthetic. These establish layout and expected states, without demonstrating host scaling or race behaviour.

|View|Expected state|Limitation to review|
|---|---|---|
|[Race Plan](Screenshots/Plugin_Workspaces/RacePlan.png)|Midnight rollover and original saved|Inputs occupy much of the schedule area|
|[Rotation](Screenshots/Plugin_Workspaces/Rotation.png)|Ordered roster and unavailable interval|Conflicts appear on schedule|
|[Strategy](Screenshots/Plugin_Workspaces/Strategy-900.png)|Quantity, age, adopted burn and local pit choices|Trials currently under Race Plan|
|[History](Screenshots/Plugin_Workspaces/History.png)|Selected run and editable note|Raw lap seconds and narrow selection|
|[Competitors](Screenshots/Plugin_Workspaces/Competitors.png)|Observed runs and conditional estimate|Text history only|

Public development review only. Retain originals privately. The inspected comparison set is retained as development documentation. Keep this directory out of distributions.
