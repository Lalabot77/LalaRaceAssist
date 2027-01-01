# D WORKFLOW 004DB — Native Windows Companion Qualification

**Preparation only · UKSIM Desktop · separate allocation and execution authority required.** No 004DB activity is authorised by 004DA. Prefer a weekend when the owner and equipment are available. Daytona-critical work takes precedence. Defer if there is a conflict.

Plan one **35-minute stationary session**, with the owner present throughout for control identification, listening, display judgement and configuration checks. Allow a separate five minutes for the operator to prepare a blank private evidence sheet. Use one disconnected Windows desktop, one wheel, the actual side monitor and headset or speakers. No SimHub, active simulator, replay, live driving, installation or controller remapping. A harmless foreground application provides the focus check.

## Entry checks

- Verify the approved 004DA commit, ZIP, executable and HTML hashes against the completion report. Use the whole extracted package in a user folder separate from SimHub. The executable alone cannot identify the confirmation behaviour.
- Windows x64 with .NET Framework 4.8 and Evergreen WebView2 Runtime already available. Apply existing unsigned-executable policy. Stop if blocked. No policy changes or elevation.
- Confirm a compatible WinMM controller with four spare switches in the exposed range 1–32, and independently identify the existing MARK binding. Obtain owner agreement before any safe disconnect exercise. If unsafe, omit that step and record the gap.
- Read [launch and mapping](Windows.md) and the [disconnected walkthrough](README.md). Record versions, local start and end UTC, result, observations and evidence reference per step. Keep host identities, mappings, captures and exported sessions private. Use synthetic card inputs throughout.

| Step | Time | Action and expected outcome | Private evidence |
|---|---:|---|---|
| A · Startup | 3 min | Launch TestDirector.exe disconnected. Windows controls appears with input and speech off. | Build and runtime versions, window status and launch outcome |
| B · Wheel | 4 min | Owner identifies actual device and four spare switches. Check duplicate rejection, neutral, sustained press, quick repeat and overlap. One action at most per valid release. | Numbered map and ledger entries compared with owner presses |
| C · MARK | 2 min | Owner checks original mapping against read-only records. Try reserving an assigned number in the companion. Arming must be refused. Restore the correct spare selection. No production action or Snapshot invocation. | Before and after binding comparison and rejection text |
| D · Audio | 3 min | Owner chooses a local voice and checks actual output, two volume levels and mute. Other audio settings remain unchanged. | Listening judgement, route and settings |
| E · Interruption | 3 min | Owner listens through repeat cue, retry, hold, resume, mute, stop and OBSERVE. Obsolete instructions stop. OBSERVE stays silent. | Heard order versus request IDs and callbacks, delays or clipping |
| F · Display | 4 min | Owner uses actual side monitor, scaling and foreground test window. Resize, pin and lock passive mode. Exercise wheel and voice. No background activation. Unlock deliberately. | Readability and foreground identity before and after each change |
| G · Hands-free | 6 min | Run Strategy after starting stationary. Use only the actual switches for all four points. Retry the manual point. Complete the card, then export. | Both attempts, synthetic pit failure, missing crossing, WINMM actions and any intervention |
| H · END | 6 min | Start another card. Hold 4, release after 1.6 s. No END. Verify prompt on screen and headset, frozen timing, ignored repeat and chords. Short 4 cancels. Check the same attempt and normal progression. Repeat from HOLD and verify held cancellation. Save during a prompt and reopen. If safe, test loss and re-arm separately. No pending END survives. Request again, release fully, then short 1. Exactly one END, no verdict or NEXT. | Owner wheel sequence, heard prompts, session and attempt IDs, UTC and active times, request/disposition pairs and outstanding results |
| I · Standalone | 2 min | Close the host. Open the HTML in an offline browser and reopen v1, v2 and assisted results. Check history and absence of armed hardware. | Browser version and matching outcomes |
| J · Shutdown | 2 min | Close and restart once, then close. Owner verifies no continuing speech or controller handling, no service and unchanged MARK, wheel and audio settings. | Process and settings comparison, disarmed restart, retained downloads and profile |

**Stop immediately** on unexpected termination, progression, binding conflict, unintended command, device instability, focus loss, uncontrolled audio or lost evidence. Stop if prerequisites fail or operational priorities change. Preserve the originals. Close the candidate safely. Do not alter mappings, bypass blocking policy or substitute another host. Return PASS, FAIL or INCONCLUSIVE per step. Missing evidence cannot qualify a check. Keep simulator-specific coexistence and connected testing for separate authority.

## Tutorial backlog · #881 · after native qualification

WORKFLOW retains the practical first-card tutorial. Use demonstrated launch screens, actual device discovery and spare assignments, sound and display setup, loading, acknowledgement, HOLD, repeat versus retry, END confirmation and cancellation, result recording, save and resume, evidence review and both exports. Include unavailable voices and unsupported wheels. Obtain approval before using owner captures. The [initial walkthrough](README.md) is available now.
