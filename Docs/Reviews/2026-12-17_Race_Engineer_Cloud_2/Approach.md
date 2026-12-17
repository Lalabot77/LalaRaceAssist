# #939 · Traffic approach and subject identity

**Decision** — Keep the current line as owner text only. The array fallback uses a location time that cannot establish a relative gap, a closing rate or time to catch. Do not select an Engineer bar from the text, ETA, rank or an independent scan.

## Trace

[MessagingSystem.Update](../../../MessagingSystem.cs) is called from [LalaLaunch](../../../LalaLaunch.cs) when a shared traffic display is enabled. It publishes MSG.OvertakeApproachLine and MSG.OtherClassBehindGap. Engineer also requires its traffic option and a valid player context. Disabling the caller can bypass Update entirely. A future subject contract must explicitly handle that transition.

* The direct Update guard clears for disabled, missing data or manager, or another game. The gate defaults to 5 s when nonpositive or NaN and caps at 60. The primary path examines up to MaxScanBehind entries (default five) in OpponentsBehindOnTrack. Compare raw class labels case-insensitively. Prefer RelativeGapToPlayer, use GaptoPlayer only on null. Strictly positive values up to the gate qualify. First minimum wins. Use positive class position else overall position floored at zero. Resolve effective class for the caption **after** candidate selection. The selector has no explicit closure, class-speed, player-index or indexed pit test. Verify SimHub's list membership, gap basis and sign under lapping, missing class and pit transitions.
* A list with no hit also falls through. The fallback scans **all** EstTime elements, skips the player (missing index defaults to zero), and looks up the first matching Drivers01–64 CarIdx. It needs a player class, uses short then long names, skips the same class, falls back to CLASS or P0 for unavailable opponent fields, and compares positive times directly. It skips known pit booleans and surface ≤0 when present. Short or absent filters can admit traffic. Surface 2 alone is insufficient to exclude pit lane. It never checks relative direction.
* A hit stamps UTC. A normal miss holds the line and gap for less than 350 ms, then clears to empty and −1. Missing player class with arrays present clears immediately. Engineer suppresses P0, arbitrates box and fuel above traffic and has a separate six-second visibility window and acknowledgement keyed by the line without its last word. Two unrelated cars with the same P/class can alias. A text hold has no subject freshness guarantee.

## Synthetic outcomes

The [SDK variable list](https://github.com/kutu/pyirsdk/blob/ff61356973467f4bc0b911813c689cdfaef43293/vars.txt#L17) says “Estimated time to reach current location on track, s”. No relative-to-player or closure assertion. These synthetic examples use a uniform 100 s lap solely to define ground truth. The production selector never reads the supplied progress. Small location times recur each lap. Simple subtraction would still need compatible pace scales, phase wrapping and direction. Catch time additionally needs credible closing motion.

|Input|Observed selection|
|---|---|
|Primary GTP at 4 s with fallback gap 2 s|P7 GTP 4.0s. Null relative selects 2. Negative relative blocks that candidate.|
|Add slower GT4 at 3 s with no class position|P12 GT4 3.0s via overall position. Equal 4 s retains first GTP. Class difference suffices even without closing evidence.|
|GTP at 5 s with indexed pit true|Primary selects it. If beyond the first five, fallback sees pit and rejects. Removing pit evidence admits the array value.|
|Player 1%, car 2%|P7 GTP 2.0s despite being ahead.|
|Player 1%, car 99%|No hit after hold even though two percentage points behind across the line.|
|Player 99%, car 1%|P7 GTP 1.0s despite being ahead across the line.|
|Player 50%, A 2%, B 47% on 5 km circuit|A 2.0s wins while 2400 m behind. B is 150 m behind. Shift all by +10 percentage points, same separation and speed, and the message disappears. Share capture with [#949](https://github.com/Lalabot77/LalaRaceAssist/issues/949). No Rejoin execution or change.|
|Two fallback cars at 3 and 2 s, then 3 and 3|Index 2 wins, then index 1. Surface 0 rejects index 1. Surface 2 with no pit array admits it.|
|Missing rank, missing player index, wrong index|P0 can still publish. Missing player assumes index 0. Wrong index 1 can select the real player at index 0. Unknown player class clears even 1 ms after a hit.|
|Miss at 349 and 350 ms since hit|First held, second cleared. A fresh qualifying primary wins over an array hit. 5.01 misses a 5 s gate, 5 qualifies. 61 misses a capped 90 s setting, 60 qualifies.|

[29 cases](../../../Tools/EngineerOwnerCases.cs) compile the qualifying loops, getter conversions, roster lookup, line and hold logic through the [isolated runner](../../../Tools/Test-EngineerCloud.py). Inputs are typed observations and property values with an injected clock. Display labels use plain readable candidate classes. The host guard, catalogue/League label resolver, list construction, MsgCx timers, live callback order and actual speeds are outside the test. Class examples designate quicker and slower cars without implying the owner uses class pace.

## Minimal Messaging proposal

1. At each existing winning assignment retain its source row/index along with bestEta, position and class. Publish one immutable observation with line, measured value and declared basis, source, session generation, player, selected CarIdx, number, current user/team where supported, sample time and state (current, held, unavailable). No ranking change in this step.
2. For primary candidates verify whether the installed API supplies a stable index. Otherwise require an unambiguous owner join to a current roster entry. A name, rank, displayed class or formatted seconds alone cannot bind the subject. Preserve text if necessary and mark identity unavailable. For arrays, require positive player evidence, distinct subject, current filters and independently verified relative timing before enabling any highlight. Propose suppressing the fallback when comparison cannot be established, subject to driver review.
3. Invalidate subject on first miss, expiration, disable, seek, generation or role loss, slot reuse or contradictory evidence. A held caption may remain explicitly held. Clear stale output even if the caller stops invoking Update. In Engineer match only the current published winner to an already verified displayed CarSA slot. If absent, show no highlight. Retain conflict stacking, distance and owner order. Test equal captions, order swaps and handovers. Approval and linked runtime evidence precede any shared change.
