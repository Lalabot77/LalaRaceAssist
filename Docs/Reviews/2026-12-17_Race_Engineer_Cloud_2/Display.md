# Display integrity · #899 / #900 / #904

Use the [previous 17-screen matrix](../2026-12-17_Race_Engineer_Cloud/Dashboard.md) for unchanged gaps. [Package comparison](Package.txt) is the exact candidate delta. Visual acceptance remains separate.

## Reproduced before and after

Baseline 5575937 passed its 209 checks. Its isolated runner omitted the class projections. A temporary baseline probe supplied two real NativeCarRow records, a target, a constant class gap and synthetic indexed values at the owner boundary. The roster had already moved from user 2 to 3 on the same team and number. The previous user still occupied the owner row and target. A missing active player ID was paired with an old name. The probe retained the original Board, Race, ObserveClass, Overview and formatting code. [Projection and boundary tests](../../../Tools/EngineerRegression.cs) now exercise the candidate directly. No recordings or external identities were used.

|Input|Baseline observation|Candidate|
|---|---|---|
|Roster ahead of owner|Overview identity null, Ahead and Leader still old, Board1 old, competitor old with rating 1234|No current target, row, rating or driver tag until sources agree. The reverse lag also withdraws.|
|Missing active team user|Board2 displayed the old frame name. WPF source selected the last history row.|Current name unavailable. A changed active user or player slot invalidates the pending display before the next projection. History stays historical.|
|8 team points, option unlimited|8 / unlimited|8 / -- in Our car, Race and WPF. Raw IncidentLimit remains available. Numeric options receive the same treatment pending #931.|
|Ahead 59.94 / 59.95 / 59.99 s|+59.9s / +60.0s / +60.0s|+59.9s / +01:00 / +01:00. Round to tenths before switching. Round longer gaps to whole seconds, so 119.9 becomes +02:00 instead of +01:59.|
|Lap 59.9998 s|Class already carried milliseconds. Ahead used seconds-only formatting.|Ahead, Behind and Class use the same 1:00.000 clock. 59.9994 remains 0:59.999. Zero, missing and nonfinite lap times show --. Elapsed stint duration and labelled seconds fields retain their own units.|

## Subject checks

* Match unique Drivers01–64 rows by CarIdx, with number (preserve leading zeroes), positive UserID and team ID in team mode. Suppress ambiguous indices, repeated users and repeated team/number combinations. A camera change has no vote. The session and pit owners still establish the team entry. RE.Driver is a frame diagnostic, withdrawn when stale or without an active user. Our car and the WPF heading use the bounded published Overview.Driver.
* Opponents supplies fresh connected class rows. Require valid indexed progress, unique effective position, current positive indexed class rank equal to the official row rank, and the owner's effective team position. Do not require official and effective order to coincide. The fixture uses official 4 and 6 with effective 2 and 1. The active League Class presentation supplies the common race label, otherwise use native row short names. Physical traffic retains CarSA labels. The Overview field-size source remains Race.PlayerClassFieldSize. Check native fallback when the League count is unavailable.
* Ahead and Behind require the correct side, effective position, index, number and user. Reject conflicting team IDs. The owner constructs its leader without IDs. Use verified effective P1 with matching index and number. Never substitute the closest physical slot. The P1 change case rejects the old leader before accepting OUR CAR without a self gap or delta.
* Use current roster names, never cached target names. The competitor's observed visits belong to the entry. Clear rolling three-lap samples on a new user and exclude the handover crossing. The WPF rating comes from the verified owner row. Last lap, stint history, blended pace and timing references remain car observations, with no personal-best attribution. No change to driver learning or storage.
* Both physical views require a verified slot, current progress and finite gap. Missing rank can leave a physical observation with -- rank. The embedded Race and Track names now also require driving, valid H2H target, user, number and matching projected subject on that side. BuildH2HRaceSelector can carry a previous name or ID for a matching identity key. The four Engineer bindings use verified names instead. No H2H selection, sectors, Delta or colour semantics changed. With no Engineer projection those name cells show --.
* Tests cover asynchronous roster and owner updates in both directions, a cached target with a new row, duplicate user, duplicate slot, duplicate entry and position, same-number slot reuse, missing rank and progress, wrong player, camera changes, role and leader changes, and withdrawal/recovery. Evidence cannot distinguish a substitution before any source reports it, or detect all sources returning the same obsolete identity. Check the slower display cadence, raw joins and stale intervals on the laptop. Additional roster reads and allocations occur only during Engineer publication. No performance measurement in the host.

## Binding and action evidence

The new static test rejected the original Confirm → Traffic route because it lacked Cancel. The old Our car null fallback evaluated as false, the Weather comparison rejected every negative number and positive pace used unsigned formatting. The new [read-only comparison](../../../Tools/Test-EngineerIntegrity.py) checks both native exits, the full replacement formulas, case-sensitive resources and every other JSON value against #956. [Installed test cases](../../../Tools/EngineerBindings.cs) cover null, true, false, subzero, zero and signed values. NCalc evaluation remains NOT RUN in cloud.

|Page|Candidate and expectation|
|---|---|
|Our car|Two null defaults distinguish unknown from OFF and ON. A non-driving team observer needs indexed off-lane evidence for OFF. Preserve the pit owner's held ON. Unknown off-lane state cannot create a fresh box, fuel or timed pit reminder. Status needs a known role and a published team.|
|Weather|Same missing sentinel as Overview. −4.5 C and 0.0 C remain values. NA or blank surface is unavailable.|
|Ahead / Behind|Show signed rival minus team s/lap. Positive is slower, negative is faster. Rear closing sign conversion stays in Engineer. A missing value has no units or invented zero.|
|Race / Race Plan|Race clock requires the race context. LOCAL SCHEDULE covers full and partial final fuel. No finish prediction.|
|Fuel / Confirm|Both native exits call Cancel. The prior draft cannot Apply, including a cancellation while suspended. Reopen from Fuel to reload. An overlay is temporary and does not itself navigate. External host screen switching has no verified callback.|
|Class / Traffic / Overview|Keep order, signs, team highlight, colour rules, scale and original hit regions. Blank unused slots and optional status remain intentional. Use -- for unavailable measurements.|
|H2H|Exact lowercase child filenames. Existing driver-only navigation and child switching. Verify that every displayed name and visible no-data layer belongs to the same subject.|
|Pit, Adjust, Automatic pit, Stint, Detail navigation|No layout or binding edits. Verify entry, overlays, dismissal, partial stints, repeated transitions and message priority on the unchanged controls.|

Archive SHA-256 `fcf5d7a3f00266d52a1b6e2e46b17aa349837937524ca30d6b56890ee04f7411`. Ten root binding or action changes and one caption, three child filename corrections and four child name formulas. The accepted 1200×800 Overview, all dimensions, IDs, linked layers, navigation destinations and editor positions compare equal. Unchanged members including the reusable traffic widget, Delta, sidecars, fonts, notices and licences retain identical uncompressed bytes. Existing font fallback, sector validity and detail layout decisions await owner review.
