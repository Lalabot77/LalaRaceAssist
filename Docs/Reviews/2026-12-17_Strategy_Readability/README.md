# Calculated Strategy · #914

These are cropped SimHub 9.13.11 screenshots of the WPF Strategy tab in MANUAL. Both builds report v1.1.0.0. The accepted installation used for the **before** captures had SHA-256 `CABCB3B7F73A68F4741879D77071FA1A98036517C3C3955A73F7AB5C7672C193`. The **after** captures use the Release build of [0fe40b6](https://github.com/Lalabot77/LalaRaceAssist/commit/0fe40b6b8eef869e877b32aca41439899def1253) with SHA-256 `C11EE77E600E9B3AAFD54943A760547E2E85C4FAB5FA0F93EEC7A85B5217C1CA`.

Use 100 s laps, 3 L/lap, a 78 L tank, 1.5 L formation and 1.5 laps of reserve (4.5 L). Use Default service with tyres enabled. Scroll to the final service and stint at 41 minutes and switch to 25 laps. The start, addition and total stay at 78, 3 and 81 L respectively.

## Before

At [41 minutes](before-41.png) the single stop has a plural label. After the [switch to 25 laps](before-25.png), the service is visible but the new summary is above the scroll position.

![Accepted build after switching to 25 laps](before-25.png)

## After

The [25-lap plan](after-25.png) shows the summary, both stints and the service together. The player needs one stop and the leader needs none.

![Updated build after switching to 25 laps](after-25.png)

| Additional checks on the updated build | What to look for |
| --- | --- |
| [40-minute tie](after-40.png) | 24 laps with 0 stops. The 25-lap alternative says 1 stop. |
| [120 laps, scrolled to the end](long-end.png) | Four stops in the summary, STOP 4 and STINT 5 in the detail area. |
| [Reduced height with the simulator open](short-bottom.png) | The page scrolls to the comparison while the detail area remains at the final stint. The window was 1372 × 896. |

These offline examples cover layout and wording. The LIVE check used a replay and is described in [RepoStatus](../../RepoStatus.md). The captures do not establish connected racing behaviour. Review retention before merging. These files are outside the plugin and dashboard packages.
