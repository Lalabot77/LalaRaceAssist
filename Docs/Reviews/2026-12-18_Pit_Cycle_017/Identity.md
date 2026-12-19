# Evidence identity at Task 017 review

The accepted reference is origin/main after #988. The baseline for measurements stays frozen A. The [programme register](../../Internal/Programme_Consolidation_012/builds.csv) provides frozen checkouts and parents. The [Task 015 plan](../../Internal/Task_015_Acceptance.md) predates the CORE consolidation. Its original worksheet and the current owner tips are not installation records.

Stage | Owner branch | Owner tip | Frozen tested source
---|---|---|---
A | main | `a1ac0782bbf4a80f410369f8bd2973b8a2037901` | `fca4620fb58c67b9b7271881070511f7e0c55bcf`
B | #965 `codex/887-countdown-validity` | `849ba809e1ab6401d9a522792fc2290aaa4d4d71` | `2732af46983aaf874d5dc97444151c97dd91e8a7`
C | #967 `codex/886-first-driver-finish` | `79646ba161f37271d5e270af04f625314eb28be3` | `45bf8efaa62d35e0f37bd10512e682d3a118f45a`
D | #971 `codex/919-summary-epoch` | `e03221f645eca8de0283c80b2d1b7d7178769400` | `540997efb9f898eb19977b0a9699cb57962b8f0c`
E | #972 `codex/911-live-crossing-shadow` | `3db63184903f79e65a805428cbb8272d032ce0a1` | `cd72c10a798fd7c605347df56d925730c343f069`
F | #956 `codex/899-engineer-cloud-931-932` | `5575937347bf88490e4b579d8d591f9fbec125e7` | `f7c41c90e4e8db3953f447f43788647175103d9c`
G | #968 `codex/899-engineer-integrity-904-938-939` | `6bf6f0da8a0db309f7eabd094b1be53124f97705` | `81e36549dbe3cd32acef182996095694ff498237`
H | #985 `codex/core-012-combined-acceptance` | `e59153aa7f8f1de81db6ec324b40d6cdee13f45a` | `e59153aa7f8f1de81db6ec324b40d6cdee13f45a`

Compared each pair with `git diff --name-only FROZEN TIP -- . ':(exclude)Docs/**' ':(exclude)Tools/**'`. All eight are empty. All owner and frozen trees have PitCycleLite.cs blob `e1f69275fe507c2b925addb8c2eabe37a819a095`. The frozen commits preserve integration history. Substituting a new checkout or rebuilt binary in a measured run would lose exact provenance. B against current main has two content conflicts in Docs/RepoStatus.md and Docs/Internal/Development_Changelog.md (git merge-tree). C is based on the B owner branch. No reconciliation performed.

## Release DLL SHA-256

Stage | Laptop #989 | Desktop #990
---|---|---
A | `C8C1FB645BEDBD54CF30F737806880C15F5A4C0E1363419F09BE583B6EC19DBF` | `B293DB39EDCE01624856EB98B9789668ED24088D06F6FC233A770E8599124419`
B | `5ED9EB96C1330ABA2416FE73AACA058CA554D59646D9269577DDE81C8234DD58` | `—`
C | `E7B5BA60F42C5243B9F6036ADA3614E221583EDF9B83706202143607FF23BC98` | `—`
D | `9C28DC744FFFCEA645A030FA7CDD39A442C714B70002EAA298D44A5CE19EFB66` | `60497CFB6DAC473A4AF4AEBDEB635BC87285A9CBB7638A75FBE12F11A292419A`
E | `5D7EDC1A8A051F92EE1BAAB78E5F4D2855BDBE06F115706681FFA00FCD4758DF` | `C17DEC9E61AA90DED5EEF28C830017E687BCD3524405DF09E839EAD6F8ECF57B`
F | `—` | `C24DE823493CAD6769FC75D521B5DCC338EDABE409DC094783E98D31A5A25691`
G | `—` | `545CB4329964C06D87FB32F43428DF5A5E2D8D428083B7973DBF68AFD3734826`
H | `—` | `A6DC57450011C24E867924798B11FCD7865A8F25D129D62A83014BE1492F2164`

These are the recorded final test binaries after applicable Driver rebuilds. Dash means no corresponding test binary in that host report. Desktop H is offline only. A desktop binary cannot identify a laptop run. Source equality does not imply binary equality. SimHub 9.13.11, VS MSBuild 18.12.3 laptop and 17.14.60 desktop. Laptop original installed 1.1.0.0 SHA-256 `D56C5EDE4140F71ECAD859C60E9F6F7005E11371CB6493060E86F87C3654B1AC` was restored and 315 protected files matched. Desktop used an isolated installation. Keep its normal installation identity and private ledgers on host. No DLL was read from a running machine here.

* [#989 laptop report at abbbe9c](https://github.com/Lalabot77/LalaRaceAssist/blob/abbbe9c18200f3cd6ff16b0c1b6e164b6c863c80/Docs/Internal/CORE_Task_014_Laptop_Verification.md) on codex/881-core-014-laptop-verification.
* [#990 desktop report at 02e54e2](https://github.com/Lalabot77/LalaRaceAssist/blob/02e54e286943d8bd856d36ab1389e7c54e917047/Docs/Internal/Programme_Consolidation_012/16_Desktop_Acceptance_013.md) on codex/881-core-013-desktop-acceptance.
* [#919 laptop](https://github.com/Lalabot77/LalaRaceAssist/issues/919#issuecomment-7824500866), [assembly](https://github.com/Lalabot77/LalaRaceAssist/issues/919#issuecomment-7835957149), [R06](https://github.com/Lalabot77/LalaRaceAssist/issues/919#issuecomment-7839507816), [#915 handover](https://github.com/Lalabot77/LalaRaceAssist/issues/915#issuecomment-7847162078), [#886 R05](https://github.com/Lalabot77/LalaRaceAssist/issues/886#issuecomment-7846479520).
