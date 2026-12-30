# TASK 030F — CORE — Racing DEV Accounting, Learning and Finish Integrity

Private evidence is held on UKSIM. Development only. Starting candidate [#1046](https://github.com/Lalabot77/LalaRaceAssist/pull/1046) at `33c99a8b`. Earlier STRATEGY candidates stay independent, including their pinned Algarve evidence. No acceptance, deployment or transfer of historical verification.

## Reconciliation before implementation

| Draft and inspected tip | Relationship to 030E | Disposition |
|---|---|---|
| #965 `402abd90` | Countdown admission and observed expiry already covered by 030E #887. Historical identity assumptions differ. | Retain 030E, including its zero-ID and post-flag protections. |
| #967 `992f5253` | First continuous driver finish, cooldown retention and leader separation already owned by 030E #886. | Keep UpdateFinishTiming as sole driver finish authority. Share its verdict with the last line consumer. |
| #971 `6823dcd1` | Race-entry latch still present. Green witness, actual-only fallback, trace isolation, nullable observations and one append attempt needed. Historical trace intervals conflict with #1048. | Adapt writer and green lifecycle. Use correlated scoring from LapPublication, never derive the score from callback spacing. Keep CORE 022 nullable measurement. |
| #994 `e03ee4c5` | A consumed in/out pair can publish again on an ordinary lap. | Apply publication retirement to the completed-lap implementation. Do not restore value-change detection. |
| #995 `c2ba541e` | CORE 021 already observes continuity, but timing can still survive an interruption. | Reuse travel validation and timer cancellation at the existing boundary. Keep completed Debrief and fuel owners independent. |
| #996 `53136cfe` | Physical visits still incorrectly depend on saved loss. | Adapt witnessed entry, confirmed InBox and departure to current phase and continuity evidence, independent of quantity and timing. |
| #972 `b32a1a95` | Optional private crossing shadow, no required production accounting correction. | Leave diagnostic experiment on its own branch. |
| #1013 `a3ca84fe` | Overlap with #1049 on effective declaration and remaining distance. Its conservative dual-limit consensus and selector assumptions differ from the current limiting-basis contract. | No forecast or selector transplant. Retain actual native distance, genuine dual-limit and timed controls, and 030E post-flag behavior. |

## Risks and controls

Keep crossing, score settlement and file emission separate. Never count a pit-loss save as a service, infer an actual from a plan or repair a historical PB by guessing. Preserve the declared v2 columns. Keep marker capture, profile provenance, Replay storage restrictions, operational safeguards and existing holds independent.
