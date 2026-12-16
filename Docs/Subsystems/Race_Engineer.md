# Race Engineer

## Tablet prototype

The four top areas open race, current stint and conditions details. The six main tiles open racing ahead, our car, racing behind, the local class window, fuel and the next stop. The physical strip opens bar lengths in seconds, with 5/25 second scale. Return goes home. Tap a traffic message to dismiss it locally. A changing ETA does not restart the six-second overlay for that position and class. The traffic column separates identification from gap and status. Class P1 reads the existing Opponents effective leader and gap without feeding its pace cache. Auto pit is optional. Fuel preview changes become active only on Apply. Reload refreshes a stale preview. All services are local.

This prototype has no readiness claim. Class window pins P1 and uses up to five owner slots either side. It cannot fill a sixth row behind P2. Team rank in the window follows effective class order. Pit reminders at ten and five minutes require a credible estimate and are locally dismissible. Turning off Engineer tracking leaves the driver protections and identity diagnostics in place. The existing H2H is restricted to observed driving. Return sits below the widget to keep it clear of the window controls and traffic alerts. No spectator PB, inferred repair duration, track map, unverified pit exit, complete warning arbitration or connected command workflow.

## Plugin tab

Open Race Engineer after Strategy. Strategy edits current fuel and next service. Reset discards typed fuel values. Race Plan shows the selected planning inputs read-only. History lists observed intervals and driver changes. Competitors separates class rivals and physical neighbours. Offline operation has no editable race state yet.

## Fuel and service

Confirm litres and L/lap at the current verified lap fraction. Measured driving fuel takes priority. The Strategy dashboard requires Fuel.Burn.TargetValid for its TargetBurn display. A missing validity flag shows dashes. Manual or last observed fuel decreases by adopted burn, independent of selected guidance. The 20 minute reminder uses session seconds. Lane entry and gaps withdraw anchors. AssumeFull requires evidence of rising measured fuel and explicit local selection. No automatic refill. Never infer tyre work from lane time.

Reach uses the shared StintFuelMath and current one-lap reserve setting. Remaining time and local service estimates assume selected burn, known pit geometry, pace and arrival balance. Service time uses the local selection. Add normalised lane loss and the pit transition allowance once. No lane evidence leaves total loss unknown. Observer burn bands and pace require a matching car and track profile, with last-three pace as an observed fallback. Fast repair requires a finite available allowance and suppresses unmodelled time. Local Clear removes all services. Select restores MAX, previous compound (initially dry) and tear-off. No action sends a simulator command.

## Overview

At the existing 250 ms update, match CarSA player for physical all-class traffic and Opponents player for race rivals. Native class position is separate from effective order. Withdraw the race view on absent current rank or target progress. Read gap and pace values from the subsystem, with signed display text (+ ahead, − behind). Use RE.Acknowledge for local traffic messages only. Stint elapsed describes coverage. Remaining time needs a fuel estimate.

## Local event history

RaceEngineer under plugin storage contains one schema 1 JSON file per hashed event and entry, plus the previous revision as .bak. No automatic deletion. SimHub host replay stays in memory. The simulator playback flag can change when a seat is vacated, so it vetoes commands independently and does not reset the team event. An absent schema, incomplete history structure, mismatched event or future revision blocks writes and reports Recovery required. Restore a checked backup with SimHub stopped. Recovered stints are partial. Driver changes are distinct from lane trips. Pace excludes pit laps, missing or implausible times, missing or off-track indexed surfaces, changing team points and disrupted laps. A one-sided lap wrap cannot accept a new confirmation. Persistent disagreement or missing progress invalidates the fuel anchor. Three eligible samples qualify the recent average. Team counter resets invalidate attribution. No individual blame is inferred.

## Passive context

EngineerContext.Update reads the current iRacing session and joins the player slot against Drivers01–64 on CarIdx. A team uses its team ID and car number across substitutions. Solo uses user ID and number. The camera is diagnostic only. Conflicting indexes, duplicate matches, unknown team mode and changed entry identity withdraw the binding. Session change, replay rewind, a gap over five session seconds or disconnect starts a new observation generation. A fresh frame can contain unchanged values. The two-second host arrival limit is provisional pending replay.

RE.Driving requires matching local and active IDs, both track flags and explicit non-spectator status. It describes observed driving only. It does not decide pre-grid commands. RoleKnown distinguishes unknown from a negative observation. DriverAuthority now separates control eligibility from team driving samples. The driver may configure controls before gridding. During a team handover the crossing detector continues, but mixed laps do not enter fuel, pace, LapRef or summary learning. Loss cancels launch traces and shift cues. Existing authorised dirty profile edits may still save. Connected role semantics and delayed callback behaviour need verification.

After the Release build run Tools/Test-Engineer.ps1, Tools/Test-EngineerDashboard.ps1 and Tools/Test-EngineerView.ps1. The first checks local actions, referenced properties and NCalc syntax against the installed assembly. It evaluates eight packaged Driver and Strategy expressions with local substitutes for isnull and format. It checks measured zero, missing guidance, observer routing, genuine pre-grid and current versus absent rank. The last check renders compiled WPF with synthetic observations and exercises local service and fuel edits in both directions. It does not operate SimHub. Spotter replay exercised Driver and Strategy in separate test copies. Observer gating also covers Driver pre-green and garage overlays and the Strategy stint rail and positive fuel health message. Full driver parity and connected checks remain pending.
