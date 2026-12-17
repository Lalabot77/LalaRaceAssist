# CORE TASK 012B — Optimised Local Verification Campaign

**Start with the main desktop.** [Windows task](06_Windows_Acceptance_Task.md) · [recording capabilities](12_Recording_Capabilities.md) · [capture and automation](13_Evidence_Collection.md) · [row review](desktop_matrix.csv) · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881)

## Decision and scope

CORE owns test orchestration. The accepted input is #987 at `e4dd4df9cc14690899e6f1afd9cae271d9be8758`. This plan updates the order in [05](05_Consolidated_Verification_Matrix.md) while retaining its evidence rules, linked acceptance cards, [135 criteria](verification.csv) and [frozen identities](builds.csv). The worksheet joins on scenario, then build. Every original recording, time, actor, expected result and evidence requirement survives. The desktop can supply **more** recordings. Availability and credit start unknown.

The risk is false credit through a different build, missing lead-in, operator intervention, changed settings or sampled timing. Use one exclusive runtime per host, fresh matched stores and separate verdicts. See [the final single and dual estimates](14_Parallel_Testing.md) before scheduling. No production change. #981 messaging evidence and #987 paired Summary controls remain active. Subsystems still own their inputs, outputs and decisions. Only internal verification material and offline development tools change. No release notes, dependency, DLL, dashboard, log, export, tooltip or user workflow change. No SimHub runtime is needed to validate the plan. Physical acceptance itself still requires Windows and SimHub.

## Schedule accounting

|Pre-merge scenario|Release identities|Continuous sessions|Continuous time|Local planning allowance¹|
|---|---:|---:|---:|---:|
|Original CORE 012A and unchanged fixed commitments|8|43|24:05:49|41–51 h|
|Only D comparison missing|8|44|25:27:36|about 42½–52½ h|
|Cold desktop, all three comparison reserves needed|8|46|27:04:27|about 44–54½ h|
|Conditional pilot ceiling, all reserves needed and all four pairs plus four tails qualified|8|42|26:36:59|about 43½–54 h|
|Same conditional pilot with all three exact comparison records already available|8|39|23:38:21|about 40–50½ h|

¹ The original range includes 11 paired profiling conditions (66 intervals, 6 h 36 min), build and comparison allowances and STRATEGY directed work. Add actual new playback and 5–10 min per extra reset. Three reserves cost 2:58:38 plus 15–30 min. Times for pilot cases subtract 27:28 plus four resets only. Estimates are rounded. **No guaranteed saving against 43.** Budget the cold case until evidence is matched. A conditional saving of 47:28–67:28 versus the same evidence baseline requires every pilot condition. Never subtract existing sharing twice.

In addition, allow for independently directed work. One pass each of Pause960, Pause2470 and Plan on F/G/H already implies 18,360 s of lead-in and playback plus at least 180 s paused. H's directed T6 needs its own Imola and Algarve evidence (up to another 5,811 s for two full files, share with compatible T5-H). Those are outside the fixed continuous count. Add missing variants, controls, profiling resets, fresh/seeded histories, long profiling, discovery, analysis, remediation, owner availability, live events, soaks and final release work separately. No end-to-end duration is known. The final accepted Release build is a **new** identity after future authorised merges, outside the eight.

**Desktop booking rule.** Reserve the three comparison slots provisionally. Release a slot as soon as its evidence qualifies. Schedule the H T6 full-file pair as the first two suitable T5-H controls, retaining the other verbose state and all induced variants. If both files would otherwise be repeated solely to read T6 edges, that avoids up to 1:36:51 outside the table. Combine with passive Messages reuse only where both conditions hold. Neither saving is assumed. For a cold desktop include the known directed allowances above when booking time, about **51–61¼ h** including one 5:09 block and one 1:36:51 pair, before the remaining uncapped work.

### Original versus revised fixed playback

Seconds from file start. Keep original ranges by default. The [row review](desktop_matrix.csv) identifies the required events, focus intervals, reuse and operator per scenario. Focus offsets do not permit jumping over initialisation.

|Scenario|Original allocation|Revised default|Reason and comparison|
|---|---|---|---|
|R01 1409|A B C D E-off E-on|same six|Full grid to extra crossing. A doubles as Solo-A. D LIVE, E paired against D.|
|R02 1845|B C D|same three|Session transfer and finish on each changed caller.|
|R03 4062|D E-off E-on|same three + reserve A|CORE 010 main writer control. D deliberately matching MANUAL if eligible, repeat on E.|
|R04 1749|D E-off E-on|same three + reserve A|CORE 010 wet main control. Capture genuine missing cooldown separately.|
|R05 1486|D E-off E-on|same three|Partial race is an exclusion test.|
|R06 4907|E-off E-on|same pair + reserve D|Both E rows require D parity. No R06-D exists in the 43.|
|Drive 2690 / Off 360 / Gap 2690|A F G H each|12 distinct starts|Track continuously, start disabled, or interrupt a developed stint. See conditional pilot.|
|Spot 1622|A F G H|four|Separate camera and team identity, including recovery.|
|Solo 1409|F G H|three|Compare A, and H against E-off on identical settings.|
|Reset 1845|A F G H|four|Prior state, editor and suppression withdrawal. Passive Messages on A/H.|

The [CORE 010 card](../Audits/Race_Summaries_010/Windows.md) compares main with #971 and names three recordings. Only R01 has an A row. The reserves cover these comparisons, without claiming three new defects or changing the [STRATEGY schedule](../Task_015_Acceptance.md). Use an existing record only after proving exact checkout, installed DLL, package, host, recording and index, range, data seed, role, planner and capture settings, with complete raw evidence. Prior approximate numbers and code equality alone cannot discharge these rows. If a source or signal is absent mark the comparison incomplete. Never substitute a different track for matched parity.

### Where to save time

1. **Use the same playback for independent questions.** One R01-A supplies the solo control. Extract T6-D/E from R03 and R04 only where the required raw edges exist. R06 can also cover the individual Daytona stint if discovery confirms it. Keep the original paired inputs. A matching Reset-A/H can supply passive Messages evidence, avoiding up to 1:01:30 of additional playback. Preserve separate startup, press, control, expiry and interruption cases. None of this is a deduction from 43.
2. **Pair Off and Gap only as a proposed design change.** For each of A, F, G and H the possible replacement is one 0–2690 run from an isolated identical seed, tracking off for 0–360, then enabled and stable for the rest of the approach until the prescribed disable before entry and resume in lane. Compare the off prefix to that build's Drive. Before enabling, secure the off-only learning, settings, silence and profile evidence. Require three eligible laps in the prefix. Before the lane interruption prove a newly active same entry, driver, stint, known prior points, progress, report revision and preview. The second gap must independently invalidate a previously usable value. Require a matched protocol across builds. Keep separate short re-enable and preview tests.
3. **Why the pilot is conditional.** The earlier disabled period can change stint history, unknown points, shutdown writes or later age. `EngineerSession.Open` resets anchors and `Suspend` sets a gap. A pre-existing partial counter can mask a regression. If the off-only post-shutdown comparison is required, the gap needs the intact Drive prefix, the state cannot be established or the protocol is unapproved, retain both originals. No result may be attributed to an unobserved state. Maximum saving 4 × 360 s and four resets. Avoid running a speculative pilot that needs extra playback.
4. **Spot tail only.** The last listed window ends at 1570. Scouting must confirm all required recovery, authority, comparison and final observations have completed by that point across the four files' playbacks. Retain the same lead-in, clean stop and post-stop checks. If the tail contains an edge, requires natural end or is uncertain, keep 1622. Maximum 4 × 52 s. Both pilot changes require explicit agreement before altering a registered range or history. No exception is granted here.
5. **Do not trim the 20 STRATEGY rows.** R06's later stop and paired comparison extend beyond the short scouting window. R01 lap 13, R02 transfers, R03 debrief and R04/R05 weather and eligibility negatives are deliberate. Use event-bounded segments for independent Flags or stationary UI checks. Start at least 15 s before a flag with already valid context, continue through clearance, service and next lap. Earlier latch or history requires earlier lead-in.

## Candidate isolation and release decisions

Verified at the [registered SHAs](03_Production_Candidate_Chains.md) by comparing Git objects outside Docs and Tools. Reproduce with `git diff --name-status LEFT RIGHT -- . ':!Docs' ':!Tools'` from the root. Also check project inputs, package hash and both parents of H. Reassess after any change. [Cloud results](10_Cloud_Closeout_012A.md) establish repeatable source behaviour and guide targeting. They cannot establish installed timing, WPF, file operations or live authority.

|Individual gate|Shared or narrower evidence|Dependency difference and remaining risk|
|---|---|---|
|A fca4620f|One Release for #984 baseline and cross-workstream controls. 57be68e and accepted e4dd4df9 match A outside Docs/Tools.|Build and hash A itself. No DLL identity inferred. Preserve known failures, actual settings and writing side effects.|
|B 2732af46 · #965|R01/R02 plus T1/T3 and Clock-B. Reuse its own Monitor, driver and pit evidence. No B endurance replay added.|Only LalaLaunch changes from A. C changes that caller again. C's clean timing cannot prove B's sentinel recovery.|
|C 45bf8efa · #967|R01/R02 with T1–T3, Clock and Finish. Reuse B's recording qualification, never its verdict.|LalaLaunch now latches first driver evidence. D changes callbacks. Preserve delayed rank, lapped finish, leader and cooldown isolation.|
|D 540997ef · #971|R01–R05, comparison reserve, T1–T6 where applicable, Clock and Finish. Extract writer evidence from timed runs.|C→D changes caller, logger and runtime. Actual files, final trace and separate negative experiments still required. D control is part of T5-E.|
|E cd72c10a · #972|Keep off/on pairs, compare D, witness T5/T6 and connected Shadow. No additional dedicated writer replay for unchanged cases.|D→E leaves SessionSummary sources identical but adds shadow calls in LalaLaunch and FuelProjectionMath. Check diagnostics and authority parity.|
|F f7c41c90 · #956|Target A-matched team, solo, gap, pause, recovery, planning and live cards. Avoid full STRATEGY grid on F.|Only EngineerSession and EngineerDisplay differ from A. G changes both again. F needs its own stale, interrupted, backup and shutdown evidence. Retain multi-stint evidence under Team-F.|
|G 81e36549 · #968|Run F/G comparison, controls and G soak with the paired ZIP. No duplicate STRATEGY weather suite.|Seven Engineer sources, LalaLaunch publication and package differ from F. Retain occupant, preview, lane null, class, format, binding and tablet checks.|
|H e59153aa · #985|One combined timeline can score interactions for both streams. Compare Solo-H with E-off and team windows with G. Keep H T1–T6 and live variants.|G→H changes LalaLaunch, projection math and both Summary files. Engineer sources and archive match G. E→H changes Engineer and the publication call while retaining E's Summary and projection files. Different host paths can change timing. Test only. Never merge H.|

## Six stages and exit rules

|Stage|Original rows / fixed runs|Stop point or handoff|
|---|---|---|
|1 · Commission desktop|3 / 1 + two possible A controls|Inventory and rank recordings, prove A Release, suites, backup, protected deployment, restart and restoration. Capture all compatible A controls while installed, including stage 3 baseline windows.|
|2 · Critical runtime|22 / 9 + possible D control|Run B then C then D. Preserve D controls for E. Report each PR separately when its own gates are available.|
|3 · RACE ENGINEER|28 / 17|Run F then G against A. Include history, loss, actual vs estimated fuel, service and storage. Reserve real team time early.|
|4 · Combined integration|35 / 16|E off before on for each recording. Compare H with both parents. Prioritise the qualified individual stint on H for additional endurance questions.|
|5 · Owner and connected|47 / no fixed replay count|22 profiling rows, 16 connected, three Flags, four Touch, two Soak. Schedule early by build where safe. Complete all directed variants and outstanding crew evidence.|
|6 · Final acceptance|Decisions and release work outside 135|File separate verdicts and evidence by PR. No automatic merge, release or deployment.|

B→C→D→E and F→G are separate approval queues. A failed prerequisite blocks dependent credit. Prepare a decision when that candidate has its own build, applicable runtime, connected, safety, review and owner evidence. Unrelated guide, renderer or team work need not block independent testing. H cannot confer a parent approval. Shared regressions reopen affected decisions. Keep Summary policy with #919 and Daytona sign-off with the owner.

Only after **separate explicit approval for each production PR**, reconcile the approved parent against current main, inspect effective diff, check protection and rerun affected comparisons. Merge sequentially in dependency order, record rollback and reverify main after each. If the other stream lands first, a different combined tree requires renewed integration review. Build the final accepted SHA with VS, repeat assembly, startup, dashboard and critical runtime checks, test changed joins and verify restoration. Release and operational deployment require separate authority, matching package, hash-verified backup and monitored rollback. No such action is authorised by this plan.
