# Screen coverage · 16 December v0.2

## Package 3 changes from the baseline

The current [touch map](Navigation.md) supersedes the original routes below. Static integration passed across 16 screens. Runtime is reported separately.

* Overview now uses rounded edges, signed pace comparisons, direct Race Plan entry and a scaled ladder. Every standard detail page keeps its own copy of the ladder with a shared scale action. The wide Traffic display explicitly hides beyond-range bars.
* Class now has eight headed columns, a leader keyline, a separator and inverse team cells. Times use m:ss.fff. Ahead and Behind use consistent pace signs. The separate nearest physical row stays independent.
* Detail alerts stop before RETURN. The automatic overlay retains its bottom dismissal. Confirm distinguishes reload from apply. H2H has an explicit unavailable state away from the local driving seat.
* Remaining gaps include general widget gallery, native map, richer track subject selectors, stint comparison drill-down, observer rejoin and any unsupported driver references. No remaining-race or safe pit-exit projection.

## Baseline

Initial inspection of the packaged 2295edd definitions. Each row is a static check unless runtime is identified. The private design reference and recordings are excluded.

|Screen|Goal and classification|Candidate and source|Gap and proposed action|Evidence|
|---|---|---|---|---|
|Overview|Partial · four headers, six cards|RE team, Opponents, operations and CarSA|Replace slot bars, separate labels and actions|Paused renderer|
|Ahead|Partial · race or track|Class rival plus separate nearest CarSA line|Select subject only with proven details, avoid mixed comparisons|Definition|
|Behind|Partial · race or track|Same ownership as Ahead|Show opponent minus team and correct closing direction|Definition|
|Our car|Partial · identity, incidents, references|Context and session|Keep observer PB unavailable pending attributable source|Definition|
|H2H|External dependency · attributable reference|Packaged H2H widgets, driver gate|Validate subject and PB before wider use|Definition|
|Class|Partial · pinned leader and local window|Opponents order, RE rows|Split headings and cells, highlight team and leader|Package 2 window check|
|Fuel|Partial · source, reach and reserve|Operations and shared owner fuel rules|Emphasise age and estimate|Definition|
|Confirm|Implemented · local corrections|Operations preview, reload and apply|Clarify discard and apply labels|Package 2 moving correction|
|Pit|Partial · local intent and loss|Operations service choices|Exit forecast and rejoin safety unsupported without reliable subject|Definition|
|Adjust|Implemented · change service intent|Operations actions|Distinguish immediate local choices from simulator acceptance|Definition|
|Automatic pit|Partial · optional and dismissible|AutoPit, PitPopup and DismissPit|Check overlay priority and dismissal|Definition|
|Stint|Partial · pace and comparisons|Session eligible laps|Expose qualified references where available|Definition|
|Weather|Partial · track and air|Observed conditions|Native map depends on verified track and monitored marker, defer unsupported location|Definition|
|Race|Partial · time, points, trips|Engineer display|Remaining-race feasibility deferred to #929|Definition|
|Traffic|Partial · graphical gallery|CarSA physical neighbours|Scale spatial markers and label out-of-range traffic, further widgets need validated sources|Definition|
|Race Plan|Partial · upcoming schedule|Local forecast|Check legibility and distinguish plan from finish prediction|Definition|

Alert audit must retain local acknowledgement, independent driver message state and optional pit behaviour. Unsupported observer radio, flag, limiter or rejoin guidance must remain unavailable. No connected verification (#903).
