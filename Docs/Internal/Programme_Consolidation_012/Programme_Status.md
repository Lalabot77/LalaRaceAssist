# Programme status · 30 December 2026

**CORE 034A — Racing DEV Governance Transition and Programme Restart · OWNER REVIEW** · [Register](Integration/README.md) · [#881 decisions](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [Draft #1060](https://github.com/Lalabot77/LalaRaceAssist/pull/1060)

Nine decisions approved. **Activation pending.** Until matching publication and owner activation on #881, keep the origin/main rule for new work and the pause on new shared implementation. Continue expressly assigned exceptions. The latest [activation and checkpoint](Integration/Governance.md) on #881 governs subsequent changes. CORE owns integration through Lala Dev Control Centre. All production holds continue. No Daytona readiness.

## Task allocation

Reconcile current and next numbers against #881 at commissioning and closeout. [Exact PRs](Integration/pulls.csv) · [Issue actions](Integration/issues.csv) · [Five phases and resource assignments](Integration/Plan.md) · [034B–D preparations](Integration/Administration.md) · [Host guidance](../Laptop_Development_Handover.md)

|Workstream|Current and assigned work|Next independent|
|---|---|---|
|CORE|034A governance publication pending. 034B–D prepared only. 030G commissioned separately, return pending. 030H follows. 033A–C P1. First practical DEV correction 023A. Preserve 031A/B, conservative 032, 026J and profile gates.|035|
|STRATEGY|019M evidence held. 020A present on DEV. Prioritise 020B service investigation and independent representative learning review. Preserve #972, #1013 and Algarve.|021|
|ENGINEER|004F offline accepted. 004F1 START FROM NOW approved dependent continuation awaiting allocation, then 004G and priority 008. Preserve 006A. 007 requirements and design may continue independently.|009|
|DASH|#1015 separate. Preserve #1018 → #1038 → #1053. 004 shelved, 006 cosmetics deferred. 005D depends on 032. 007 H2H depends on 031A. Prioritise control availability and navigation.|Check #881 before any number beyond 007|
|WORKFLOW|002IB6A OWNER REVIEW, offline 3/3 after blocked 002IB6. Installed idle unqualified. [004A Test Director](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8225404118) OWNER REVIEW, investigation only. 003 HOLD. 004B proposed only. 005 feasibility unallocated.|003 HOLD remains next per laptop. 004A separately assigned. Confirm before allocating 005.|

### Verified GitHub references at 034A review

|Remote branch|Verified commit|Use and dependency|
|---|---|---|
|main|a0c7a37041b4a420c2621bf3f466c76e8a8524d4|Accepted production via #1019|
|codex/881-racing-dev|4247f5dd0df6403021310b763936a77961b9931b|030F approved initial candidate, offline. #1046 rolling comparison only. DO NOT MERGE.|
|codex/1034-engineer-004f-continuity|449c25b30650a6831080045dd0b2b8689c117703|#1059 based on #1040. Approved 004F1 exception.|
|codex/900-engineer-006-local-pit|4b98f31c60d56201ab4f4ac262fe29a0eeb5ca1f|#1041 on #1030, separate until 008|
|codex/881-workflow-002d-development-plugin|d40dc244a55991d714696dc890d72d88df25d59d|#1021 retained tooling parent|
|codex/881-workflow-002h-laptop|1c7709a125fc56498c494b0bdd541edfdb7cb52f|002IB6A laptop checkpoint, dependent PR only after technical acceptance|
|codex/881-workflow-004a-test-director|cbfc2d4c2e5790e0d0c59e8a7e3c3e7df8850fa3|[Draft #1061](https://github.com/Lalabot77/LalaRaceAssist/pull/1061) · 004A from accepted main, retain independent analysis|

[002IB6A evidence](https://github.com/Lalabot77/LalaRaceAssist/blob/1c7709a125fc56498c494b0bdd541edfdb7cb52f/Tools/LalaDevelopmentTools/Idle_002IB6A.md) advanced the laptop four commits from 88f33aff to 50 ahead of #1021. Preserve all seven attempts and prior rollback. [004A investigation](https://github.com/Lalabot77/LalaRaceAssist/blob/cbfc2d4c2e5790e0d0c59e8a7e3c3e7df8850fa3/Docs/Internal/Test_Director_004A.md) published during review. Preserve its independent index, changelog and allocation entries during future reconciliation. The [004A return](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8225608545) treats 005 as unallocated. The [laptop return](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8225617291) retains 003 as next. Keep 003 held and 004A distinct. Confirm numbering with WORKFLOW before new commissioning. Use the [register](Integration/README.md#five-minute-review) for separate installed and Development Tools identities. #1060 continues 109df7ab4afbbf833ba70956a0d69844da914ab3. Its current publication SHA is recorded on #881.

## Historical decisions through 21 December 2026

The records below preserve acceptance and rollback history. Earlier task numbers, holds, host reservations and proposed merge orders describe their original checkpoints. Use the allocation table above and the [current plan](Integration/Plan.md) for commissioning.

**CORE 018E/F · Runtime Termination Reliability** · [CLOSED after #1011](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7915677304) under [#901](https://github.com/Lalabot77/LalaRaceAssist/issues/901#issuecomment-7913510376). [Procedure and timing](../../../Tools/Snapshot/Termination.md) from accepted #1010 at `528ebd8a`. UKSIM released. Preserve the two successful 019G orders, the invalid R01 → R03 attempt, the 7,200-second ceiling and all nine holds.

**CORE 022 · Actual Fuel Accounting** · [Package C](../../../Tools/ActualFuel022/README.md) from accepted CORE 021A [#1008](https://github.com/Lalabot77/LalaRaceAssist/pull/1008) at `33f68819`. Integrated in #1009 under #919 and #915. All nine production holds continue.

**CORE 021 · Shared Lifecycle Integrity** · [Package B](../../../Tools/Lifecycle021/README.md) from accepted main `7c3631b6`. Integrated through #1008. CORE 022 covers actual fuel accounting. All nine production holds continue.

**CORE 020A · Refuel Learning Production Integration.** Following [CORE 018B at `4b37ffe1`](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7887311473), the owner approved [#1007](https://github.com/Lalabot77/LalaRaceAssist/pull/1007) at `f56b20c6` with documentation reconciliation only. [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) records final revisions, rollback and installations. Keep the [Snapshot limits and guarded STOP → Live procedure](../../../Tools/Snapshot/README.md), [refuel evidence](../../../Tools/Refuel020/README.md) and all nine production holds. Connected driver handover remains open on #915. CORE 021 covers lifecycle, CORE 022 covers actual fuel accounting and #993 remains separate.

[Master tracker #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [Acceptance](17_Acceptance_015.md) · [PR gates and campaign](18_Decisions_015.md) · [Defects and assignments](19_Corrections_015.md) · [Branches, issues and archives](20_Repository_015.md)

**[TASK 016C · Persistence integration](../../RepoStatus.md#task-016c--core--persistence-production-integration).** #1001, #1002, #1003 and #1005 were approved in order from `39e8b5e`. Retain follow-ups for visible settings and marker protection and live essential warning delivery. The following CORE 015 evidence describes the earlier baseline.

**Hold all nine production candidates. Daytona is not ready for operational use.** Accepted main advanced to [#997 at 435a193](https://github.com/Lalabot77/LalaRaceAssist/commit/435a1930f7d9537c07ef938d38d6d0defbaf452d) with documentation only. The reviewed baseline was [#988 at a1ac0782](https://github.com/Lalabot77/LalaRaceAssist/commit/a1ac0782bbf4a80f410369f8bd2973b8a2037901). It has the same production inputs as frozen A `fca4620f`. Keep the accepted Strategy, Race Engineer #927, Overview #935 and readability #936 behaviour. The following changes remain unmerged.

**Accepted evidence baseline.** [#999](https://github.com/Lalabot77/LalaRaceAssist/pull/999) merged at [a9a82659](https://github.com/Lalabot77/LalaRaceAssist/commit/a9a8265981b5f96027840fcf6bdadf137b57b7b1) with [#997 at 435a1930](https://github.com/Lalabot77/LalaRaceAssist/commit/435a1930f7d9537c07ef938d38d6d0defbaf452d) as rollback. [All 144 records](acceptance_015.csv) and the production baseline are unchanged. #989, #990 and #991 closed as consolidated. Retain all three source branches for provenance.

The accepted tree matches reviewed head [036397a](https://github.com/Lalabot77/LalaRaceAssist/commit/036397a9cdb71e224211b16442c4f8d5ae97c612), preserving 15 exact source files and six shared additions. This closeout supersedes the pending closure proposal in the [evidence record](https://github.com/Lalabot77/LalaRaceAssist/blob/a9a8265981b5f96027840fcf6bdadf137b57b7b1/Docs/Internal/Programme_Consolidation_012/22_Evidence_015.md).

[The laptop report](https://github.com/Lalabot77/LalaRaceAssist/pull/989#issuecomment-7867948971), [desktop evidence](https://github.com/Lalabot77/LalaRaceAssist/pull/990#issuecomment-7867950052) and [Strategy research](https://github.com/Lalabot77/LalaRaceAssist/pull/991#issuecomment-7867951204) are preserved in #999. All three PRs closed as consolidated without separate merges. Keep their branches, intermediate commits and discussions. The [TASK 015A handoff](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7867945045) records the new baseline.

**Strategy development is on HOLD.** Tasks 017 and 018 are development complete. The research and regression tools from #991 are preserved in #999. The historical integration order was #965 → #967 → #971 → #994 → #995 → #996, followed by reconciliation of #972. No further Strategy implementation or production merges are authorised. [Task 018 desktop gates](21_Strategy_Desktop_015.md) remain open.

**CORE 014 / 015 campaign history.** The owner formally closed CORE 014 and approved it for archiving. [#989 at abbbe9c](https://github.com/Lalabot77/LalaRaceAssist/blob/abbbe9c18200f3cd6ff16b0c1b6e164b6c863c80/Docs/Internal/CORE_Task_014_Laptop_Verification.md) is the final laptop evidence. Desktop R05 replaces the original assignment. Use the [CORE 013 desktop comparison](https://github.com/Lalabot77/LalaRaceAssist/blob/c6ce101b8b59029a4e1cb7d7241139ebb538be59/Docs/Internal/Programme_Consolidation_012/16_Desktop_Acceptance_013.md#vertical-traffic-bar-comparison) for vertical traffic under #904.

**Windows results.** Among 135 originals, 4 PASS, 10 FAIL, 34 PARTIAL, 41 NOT RUN and 46 BLOCKED. All four passes are build gates. [The register](acceptance_015.csv) separates three reserves and six local controls. Laptop attribution is reconstructed from #989. Count the three transferred R05 failures on desktop only. Preserve both campaigns and #991's accepted investigation. The new Task 018 drafts have no installed credit.

|Assignment|PR sequence and evidence|Next decision|
|---|---|---|
|CORE|Preserve #989, #990 and #991 in [one evidence review](22_Evidence_015.md). #985 acceptance only, never merge.|Verify #995 replay protection under #992. Retain independent startup safeguards #940, #941, #945 and #961.|
|STRATEGY|[#994](https://github.com/Lalabot77/LalaRaceAssist/pull/994) `f2f1b38` single publication · [#995](https://github.com/Lalabot77/LalaRaceAssist/pull/995) `84d7a84` replay protection · [#996](https://github.com/Lalabot77/LalaRaceAssist/pull/996) `bad0466` box visits|#965 retains independent gates. #967 needs accepted #965 and official flag order. #995 is required to prevent the first corrupt write. Hold #971 for combined evidence under #919. Track opening burn #993 and finish-panel capture #886 separately. Explain parity differences #911 before #972 acceptance.|
|RACE ENGINEER|#956 reliability → #968 identity and paired dashboard. Guide #983 stays separate.|Close interruption, storage and authority gaps. Resolve #917 rank boundary and #904 obscured traffic labels. Owner selects label policy and spacing semantics.|

[Evidence, archive and branch decisions](22_Evidence_015.md) · [Pre-#997 branch names, tips and bases](branches_015.csv) · [Historical plan and frozen controls](00_Executive_Summary.md)

**[Owner decision on #919](https://github.com/Lalabot77/LalaRaceAssist/issues/919#issuecomment-7866534914).** Count genuine completed pit-box visits independently of services, learning eligibility, profile locks and lap timing validity. Drive-throughs count zero. Preserve the 30-column Summary v2 contract. This is the #996 candidate rule. Accepted main still uses learning dispatches. Keep #991 as evidence without an independent merge.

**[Next Windows campaign](18_Decisions_015.md#desktop-only-verification-campaign).** Use one serial desktop queue. Start with Gap-A and local A controls. Qualify B and C on desktop for missing clock, Monitor, lifecycle and official finish cases. Reuse valid evidence at its original scope. Test corrected service, EOF and learning paths on new identities only when authorised. Investigate #888 entry wrap and #889 exit discrepancy on matched inputs. Hold installed H and paired profiling for safe parents, desktop controls and join approval. Review each effective diff and rollback point and obtain explicit approval per merge.

**Daytona release gate.** Retain the [full event checklist](07_Daytona_Readiness_Register.md). Require connected team changes, spectator and reconnect proof, real flags and service, no incorrect learning or command authority, tablet and crew rehearsal, separate G/H endurance evidence and owner sign-off on the final approved build. The solo 24-hour definition supplied 81:47 of playback. Keep native timing, voice-confirmed fuel and printed rotation available.

## Historical allocation at #1019

Update on allocation and closeout against [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881). Use the workstream prefix and numbered title from [contract §1d](../CODEX_CONTRACT.txt). A draft does not reserve a number or lift a hold.

|Workstream|Current and assigned work|Next unallocated|
|---|---|---|
|CORE|015A · CLOSED upon #998 integration. 016 · Persistence and Startup Protection · CLOSED for production integration under #881 (#940, #941, #945, #961). 017 · Replay Library Audit · CLOSED [#1004](https://github.com/Lalabot77/LalaRaceAssist/pull/1004). 018/018A/018B · [Property Snapshot protection and acceptance](../../../Tools/Snapshot/README.md) · CLOSED [#1006](https://github.com/Lalabot77/LalaRaceAssist/pull/1006), #891 / #954. 018C/D · [Successive-Race ReplayGuard](../../../Tools/Snapshot/Successive.md) · CLOSED #1010. 018E/F · [Runtime Termination Reliability](../../../Tools/Snapshot/Termination.md) · CLOSED #1011. 019 · [Shared Fuel and Lifecycle Investigation](../Audits/Shared_Fuel_019/README.md) · accepted evidence. 020/020A · [Refuel Learning Integrity](https://github.com/Lalabot77/LalaRaceAssist/pull/1007) · merged under #915. 021 · [Shared Lifecycle Integrity](../../../Tools/Lifecycle021/README.md) · merged in #1008 under #992 and #919. 022 · [Actual Fuel Accounting](../../../Tools/ActualFuel022/README.md) · merged in #1009 under #919 and #915. [CORE 023A — Pit Debrief Lifecycle Correction](https://github.com/Lalabot77/LalaRaceAssist/pull/1012) · follows 023 · HOLD.|024|
|STRATEGY|018 development complete. [STRATEGY 019M — Daytona Acceptance and Candidate Reconciliation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7950575925) · ACCEPTANCE STANDBY. Production holds remain.|020|
|ENGINEER|001 guide [#983](https://github.com/Lalabot77/LalaRaceAssist/pull/983). [002E](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7925752809) · #956 and #968 HOLD. [ENGINEER 003G — Native Dashboard Acceptance and Active Property Qualification](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8040905223) · RUNNING on #1014 following 003F. Exclusive UKSIM desktop runtime (SimHub and Dash Studio).|004|
|DASH|001 inventory. 002A evidence #1015 and 002B pilot retained. [DASH 002C — Complete Main Screen Presentations](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8037862460) on #1018. DASH 002D · offline implementation approved. No runtime allocation.|003|
|WORKFLOW|001 retention policy technically accepted at `b9416b1`. [WORKFLOW 001A — Policy and Administration Completion](https://github.com/Lalabot77/LalaRaceAssist/pull/1019) · technically accepted. WORKFLOW 001B — Policy and Administration Integration · CLOSED upon #1019 merge. Retain branch and worktree.|002|

Preserve historical Cloud Package and PR identifiers independently of task numbering. Follow [contract §1d](../CODEX_CONTRACT.txt) for follow-ups and routing. [Machine register](../Laptop_Development_Handover.md#machine-register) · [Replay inventory](../Replay_Matrix_2026-12-14.md#host-inventory)

**CORE 017 · 19 December 2026.** The Control Centre accepted [017B synchronisation](../Replay_Matrix_2026-12-14.md#synchronisation-evidence) with the external-drive limitation. Both hosts have 44 complete families. [P1 and P2 recordings](../Replay_Matrix_2026-12-14.md#recording-requests) remain deferred. The documentation merged at `2eaf6c8f`. No production or acceptance gate changes.
