# ENGINEER 004F — Restoration Continuity Protection

## Pre-implementation decision record

Cloud offline, continuing 004E on #1040 b46a727b. [Baseline](https://github.com/Lalabot77/LalaRaceAssist/tree/7d02c5b384672fea76f38e88d6673b560eec2cf3/Docs/Reviews/2026-12-30_Race_Engineer_004E) independently reproduced on #1051. The final two operations were Return and Apply. The original strict challenge failed at 0436Z.

|Entry|Earliest evidence change|Protection point|
|---|---|---|
|Session Open → queued Store.Read, including A → B → A|Receipt-only C repair can precede Loaded, operator review and even a qualified callback.|Check independent ownership and full chain first. No adoption of unknown bytes.|
|First creation, observation, substitution, lane, service completion, ordinary Save and detached Return|StampObservation changes the in-memory checkpoint. Store.Write creates the first temporary, appends P and installs or rotates.|Check both heads under single ownership before any temporary. A detached session alone cannot authorize Return.|
|Fuel confirmation, assumptions, service intent, reserve override / zero / reset, notes, reconciliation|CommitOperation, SaveNote or Reconcile → Save and the same queue. Working quantities stay volatile.|Preserve 004C checks and bind all snapshot fields to one admission.|
|Follow checkpoint, retirement, successor, suspension and End|SetPlan, InterruptRecovery or Drain can queue even without another lap.|Same preflight, pending and final barriers. Close and drain outside Sync.|
|Explicit Apply and Undo|RequestRecovery queues a frozen proposal directly. A ticket can outlive withdrawal.|Revalidate after independent pending durability. Publish only after both outcomes.|
|Original archives|SaveOriginal creates a separate version under Plans.|Preserve archive bytes independently. Never use an archive to establish continuity.|

EngineerContext supplies subject and session state. EngineerStore owns physical proof and EngineerSession owns ordering, current materiality and publication. WPF, RE.Storage, service decisions and recovery consume those outcomes. CORE 026C stays irreversible and unwired. Preserve the 005B editor split, confirmed origins, 004A advisory, service evidence and original plans. No journal optimisation.

Behaviour change approved for this candidate: unverified histories cannot continue or mix with fresh observations. First-use evidence must be independent of an empty folder. Missing proof costs availability. Double-domain rollback remains undetectable. Additional flushes can delay admission and shutdown. Fault injection, cross-process challenges and matched workload measurements must cover these risks. No licensed host, driver, command, Strategy or shared authority changes.
