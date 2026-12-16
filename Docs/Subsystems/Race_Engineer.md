# Race Engineer

## Passive context

EngineerContext.Update reads the current iRacing session and joins the player slot against Drivers01–64 on CarIdx. A team uses its team ID and car number across substitutions. Solo uses user ID and number. The camera is diagnostic only. Conflicting indexes, duplicate matches, unknown team mode and changed entry identity withdraw the binding. Session change, replay rewind, a gap over five session seconds or disconnect starts a new observation generation. A fresh frame can contain unchanged values. The two-second host arrival limit is provisional pending replay.

RE.Driving requires matching local and active IDs, both track flags and explicit non-spectator status. It describes observed driving only. It does not decide pre-grid commands. RoleKnown distinguishes unknown from a negative observation. DriverAuthority now separates control eligibility from team driving samples. The driver may configure controls before gridding. During a team handover the crossing detector continues, but mixed laps do not enter fuel, pace, LapRef or summary learning. Loss cancels launch traces and shift cues. Existing authorised dirty profile edits may still save. Connected role semantics and delayed callback behaviour need verification.

Run Tools/Test-Engineer.ps1 after the Release build. Replay and connected verification pending.
