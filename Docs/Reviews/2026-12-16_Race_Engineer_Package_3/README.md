# Race Engineer · Package 3 review

[Dash Studio owner guide](../../Features/Race_Engineer_Dash_Studio.md) · [Screen coverage](Verification.md) · [Navigation and touch regions](Navigation.md) · [Draft #927](https://github.com/Lalabot77/LalaRaceAssist/pull/927)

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

Public development review only. Retain originals privately. Decide retention before merge and keep this directory out of distributions.
