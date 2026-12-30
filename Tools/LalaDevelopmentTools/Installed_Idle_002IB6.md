# L WORKFLOW 002IB6 — Installed Idle SimHub Compatibility

**Follow-up · [002IB6A permission-free idle](Idle_002IB6A.md).** The historical findings below apply to the original 0.6.3.0 candidate. The new offline profile still requires an independent restoration restart. Installed compatibility remains unverified.

**BLOCKED before deployment · PARTIAL offline evidence only · OWNER REVIEW**

Laptop · Existing WORKFLOW conversation · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [replay coverage #902](https://github.com/Lalabot77/LalaRaceAssist/issues/902)

The approved software passed its offline qualification. The earlier [002IB5B6 readiness recommendation](Reliability_002IB5B6.md#verification-and-limits) did not verify a permission-free route through successful guard closure and claim release. This review supersedes that recommendation. No executable changes were authorised or made. The single supervised idle allocation was **not consumed**.

## Candidate verification

|Item|Verified value|
|---|---|
|Current upstream main at review|`a0c7a37041b4a420c2621bf3f466c76e8a8524d4`|
|Accepted laptop evidence before this report|`75c723f0a331f911a986e8a74b19e515c8196935`|
|Qualified implementation|`daaee6a634af669f9b1d568e8543f514d27829cc`|
|Development Tools|0.6.3.0 · Release x86 · .NET Framework 4.8 · C# 7.3|
|Local development DLL SHA-256|`74ED2823AD479CDEC68B3B40C7186CA414DED75F701181D13E175F8A2A9C7550`|
|56-input CSV SHA-256|`53D87EB6D55B9F5AEA6037FD3684CE31AECD7C6DB763BEBF8B01B20243D7AB75`|
|Prior private evidence index SHA-256|`DF3749EDD70ED47A7DDD7506B7164BB734B5E08DCABD9CA9C5BEAB602DCA3437`|
|Installed production DLL SHA-256|`4D78AF546CE9D03B699B848D5754FBC57978367715FE47DEF36155FD66E04FAD`|
|SimHubWPF executable SHA-256|`B43112A9C31DD578A65D60F03EA73DB538C9460B4F2B26A4E035D99CE546EC14`|
|Preserved desktop branch and [draft #1021](https://github.com/Lalabot77/LalaRaceAssist/pull/1021)|`d40dc244a55991d714696dc890d72d88df25d59d`|

The laptop branch `codex/881-workflow-002h-laptop` and remote matched. Nine Markdown files were the only differences between the qualified implementation and its evidence commit. Each of the three successful archived runs had a matching result digest, candidate and 56 distinct inputs. Rehashed all 56 working files against each manifest, including the tested DLL and scripts. Verified the prior 39,410-entry index digest. The original three-run series remains intact. No replacement build or new combined run.

## Why the installed assessment stopped

1. **Admission.** [Read-Campaign](Controller/Campaign.ps1#L53-L91) accepts only the fixed single and pair shapes. The read-only parser test rejected an in-memory idle profile with “Unknown profile” and empty recording lists for both supported shapes with “Wrong array length”. No plan or preflight ticket was installed.
2. **Permission follows readiness.** [New-ProtectedHost](Controller/ProtectedSession.ps1#L6-L34) claims ownership before it creates the original host. The [qualified holder](Controller/ProtectedSession.ps1#L54-L106) starts a dedicated controller and witness. The [controller entry](Controller/Invoke-Campaign.ps1#L153-L195) calls Invoke-Sequence. The next statement after GuardsReady is [Send-Permission](Controller/Campaign.ps1#L724-L782). This creates a request and publishes it into the SDK inbox. With the two acknowledgements it can invoke the launcher. Even if playback were subsequently prevented, permission itself is prohibited. There is no supported pause or idle completion at this boundary.
3. **Idle cannot complete these guards.** In memory, each [guard state machine](PairState.ps1#L1-L89) with healthy peers, matching UTC and elapsed clocks, empty log input and no second gate remained in FirstStart at 0, 5 and 14.999 s, then returned “timeout FirstStart” at exactly 15 s with zero native receipts. Successful settlement requires real Replay and Live transitions. The [close path](Controller/Lifecycle.ps1#L132-L154) sets the failure flag for any reason other than campaign complete. The [controller](Controller/Campaign.ps1#L882-L915) requires actual native journals for normal completion. A timeout, deliberate abort or manual window close would fail the test.
4. **Recovery and retirement.** [The holder](Controller/ProtectedSession.ps1#L147-L201) retains the claim while it checks whole-job drain and both outside worker proofs. [Reconciliation](Controller/Invoke-Campaign.ps1#L82-L148) records a pre-restart check, requires a subsequent original-candidate host log and moves the outstanding claim only at the final gate. The replay success path also requires ordered transport results. A second host is outside the one-session brief. An external verifier would need to retain the holder's own process handle through exit. A missing PID or a vanished window is insufficient.
5. **No alternate qualified path.** [The synthetic Session fixture](Controller/Test-Session.ps1#L17-L45) substitutes process and SDK boundaries, bypasses idle validation and still sends permission. It is not an installed entry point. Starting only the host, replacing the controller with an unverified wrapper, manipulating the inbox, fabricating receipts or forcing a protective stop could not satisfy this assessment. No such action was taken.

## Closed-host baseline and release

On 30 December 2026 the interactive Windows desktop was in session 1 with Explorer present, AC online, a full battery and about 642 GiB free. The Balanced scheme permits Modern Standby. Automatic AC sleep was disabled and battery sleep was set to 3,600 s. Closing the lid requests sleep on both power sources. No persistent or temporary power setting changed. No current SimHub or simulator process, unretired development instance marker, outstanding campaign claim or conflicting laptop allocation was found. Checked the programme register, #881, #902, #905 and related verification and CORE issues. No UKSIM access.

The last installed native log recorded SimHub 9.13.11 starting at 12:21:42 local time, licensed edition valid, production plugin initialisation and Final Exit at 12:30:00. Those entries describe the previous session. Neither licence activation nor Monitor Ready in a new host was verified. The temporary DLL was absent, both Snapshot settings were off and CloseInTray was false.

The exclusive laptop lock covered the successful inventory from **12:44:34 to 12:57:17 UTC**. Two preliminary folder setups stopped on unavailable PowerShell API or parameter forms before copying any installation files. Their locks were released. The verified baseline used a new owner-private folder and a fresh read of the closed source. No deployment or runtime attempt occurred.

|Scope|Evidence|
|---|---|
|Installed tree|6,399 files with SHA-256, size and write timestamp, 1,166 directories. Includes 320 DLLs.|
|Standard restoration tree|2,020 verified copies including the production DLL, 279 PluginsData files including profiles and activation settings, 92 log files and 1,648 DashTemplates files.|
|Additional assets|4,193 verified copies including 63 dashboard fonts, supporting libraries and other installation assets. Update, Redist and Temp were inventory-only.|
|Local development and settings|559 verified Development Tools files and one additional local SimHub file outside browser profile caches. No new claim, ticket or campaign.|
|Documents|13 names, sizes and timestamps. Two resident files hashed. Eleven cloud placeholders were left untouched and have metadata only. No activation file was edited. Do not treat a placeholder as a verified local recovery copy.|
|Property Snapshot|Both installation and Documents roots checked by [Protect.ps1](../Snapshot/Protect.ps1) and [Assert-SnapshotBaseline](Controller/Campaign.ps1#L1160-L1189). Both rolling-file and snapshot-directory presence flags were false at each root. Zero matching files.|
|Recordings|179 files, 140,450,097,105 bytes. SHA-256 computed in place. The Test Sessions for Codex subset comprises 20 files, 5,713,748,823 bytes. No relocation, playback or edits. Catalogue validation and cross-machine comparison remain separate follow-ups.|

All 6,773 recovery copies were compared by SHA-256 to their sources. The final installed file set, sizes and modification times matched the initial inventory. Rechecked the hashes of the copied installation sources, both Snapshot roots, executable, production DLL and candidate. No changed, added or missing installation files detected. A second full recording hash pass was unnecessary because there was no deployment or test. No restoration or independent host restart occurred. No SimHub or simulator process, temporary DLL or outstanding claim was present at release. Preserve this evidence privately and refresh before any authorised deployment.

|Private manifest|SHA-256|
|---|---|
|Additional.csv|`71EB66B7214CA4A191F77330113B41B59C96F129AAB347215D682753E953289A`|
|Development.csv|`ED75303D2E397920F66B7442C6960C1C77086DE1E4081D4749090F13088F30EF`|
|Documents.csv|`3451986278C1EBAA9AD2CEF54C5CC40CE7D2FA1265D2D7EDF062F138149E9735`|
|External.csv|`C77A5F5025A5AA28B414CBB8B341742A4B90ACAC2D0C92DA41CABFF936497211`|
|installation.csv|`47C66D7959A1BA6F1F82F56175F701A8D35D0D325A32CBD24870A8AFE4A0A5BA`|
|protected.csv|`092211441A695C54148251BFD20046BD006FA245710D1ABEA649E4ECA7E134B4`|
|recordings.csv|`2F39D1D62A758179C6DAC8F141169B956DCAF67258C19307291DF5AB4CAD4B8F`|
|shared.csv|`77CD5A013B9E38311CBEFDB5A373CC7FEC39D643F17E7DA61C98D9857E8A6CC6`|
|Snapshot/manifest.csv|`CF432A0C1A6567C8879AB09BFFCE597571258442FA36FF4B3E7629A5E2A678F5`|

## Verification and acceptance

|Level|Result|
|---|---|
|Compilation|Accepted build reused. Visual Studio MSBuild 18.12.3 located. No rebuild or implementation change.|
|Automated logic|Read-only profile and empty-stream state-machine probes passed, demonstrating the blocker. Prior offline 3/3 retained. No new installed-compatibility pass.|
|Static and integration|Identity, input hashes, scope, closed-host inventory and backup checks passed. No supported idle-only handoff, normal guard completion or one-session claim release. No property-list change.|
|Manual SimHub runtime|Not performed. The READY FOR ANDY gate was withheld. No owner confirmation requested or assumed. No temporary installation or host creation.|

**PARTIAL preparation only.** Installed Job membership, process tree, controller, holder, witness and both worker startup timings, native and SDK idle continuity, advertisement availability, installed atomic rename, reread behaviour, closure acknowledgement and independent exit timestamps were not measured. No permission, dispatch, recording activity, SDK setter or emergency recovery was initiated. No class A–E outcome exists for an unstarted campaign. The closed-host inventory lock is released. No runtime or installation clearance follows from that release.

## Proposed assessment after separate correction and verification

The shortest useful test would observe five continuous seconds after **both** guard acknowledgements within the existing first 15 seconds from origin. If the full interval cannot fit, refuse it. Keep the laptop on AC with the lid open, owner physically present, no simulator, Snapshot off and no competing reservation. Use a temporary session-scoped keep-awake request if necessary. Do not depend on it to prevent lid sleep. Recheck the closed baseline and licence before arming. Confirm the live native startup, production load, Monitor Ready, SDK instance and host identities. The owner supervises with an immediate fallback and makes no input on success. Allow several minutes for startup, verification and restoration, separate from the five-second observation.

Request a bounded offline revision and fresh verification first.

* Provide an explicit idle-only selection that cannot create a recording request, start intent, dispatch, playback or setter invocation. Bind that selection in the controller, external holder and both guards. Require positive identity and witness completion. Preserve the irreversible STOP and the original single and pair behaviours.
* Require independently growing worker journals, native idle continuity, fresh nonregressing publications with fixed expiry and no unexpected processes. Observe at least two distinct SDK sequences. Log all permitted rereads, missing names, sharing failures and contradictions. Refuse unverified or stale samples.
* Define a positive idle completion verified independently by each guard. Keep the 1,800 ms startup probe, one-second unresolved identity limit, two-second verified launcher ceiling, all playback and SDK deadlines, intermediate Live limits and 90/120 s absolute budgets. After STOP retain the existing graceful interval before +3 s and the verified emergency interval to +6 s. An emergency or unresolved result fails compatibility.
* Prove delivery of normal close, both independent process and worker exit records, witness and controller retirement, empty Jobs and the external holder's exit. Authorise a one-session idle reconciliation path with independent restoration evidence or explicitly resolve the extra original restart requirement. Never clear a claim on the basis of a missing process alone.

No owner attendance was requested because the readiness gate was not met. A new READY FOR ANDY checkpoint and current supervision confirmation must precede deployment. No overnight work, unattended authority or emergency exercise. 002IB7 is **not ready**. 002IB7 and 002IB8 each require separate Command Centre authority. Windows endurance remains open, 002IB unqualified, 002J and 003 on hold. Retain both branches, worktrees, draft PR, candidates, private evidence and this conversation. Next independent WORKFLOW number remains 003.
