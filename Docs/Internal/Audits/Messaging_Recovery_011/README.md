# TASK 011 — MSG V2 Development Recovery

[Completion issue #973](https://github.com/Lalabot77/LalaRaceAssist/issues/973) · #881 programme · baseline `57be68e52dbc933f1247dcebae12f4109bfcb6cd` · branch `task-011-973-msg-recovery`

**Keep MSGV1 and hold dashboard rollout.** The project builds the engine into its source list and calls it in the live update path. It is partially implemented. None of the nine top-level packages binds the new lanes directly. A driver could therefore acknowledge a catalogue message that no installed screen showed. Enabling a window today could also show BOX NOW based on race distance or render an unresolved yellow-flag placeholder.

|Question|Evidence and decision|
|---|---|
|Which version?|[History and catalogue](Catalogue.md) distinguishes legacy MSG, the v2 workbook heading, catalogue v5, JSON schema 1 and engine MSGV1. No evidence establishes a separate MSGV2 runtime.|
|How much works?|[Machine register](Register.json) includes 27 v5 rows, 28 current defaults, 25 sample definitions by difference and historical sources. Of 26 registered default evaluators, three depend on absent inputs. Two further defaults have placeholders. The remaining 23 are candidates for verification.|
|What happens on screen?|[Pipeline and controls](Lifecycle.md) traces selection, expiry, priority, reset, suppression and the shared action. [Surface matrix](Surfaces.md) covers dashboard evidence, alert ownership and observation.|
|What ran?|[Verification](Evidence.md) and [case results](Results.tsv) separate source execution, static contracts and pending host tests.|
|What next?|[Owner decisions and implementation tasks](Plan.md), then [Windows acceptance task](Windows.md). No implementation decision is approved by this report.|

Scope is internal only. No runtime, schema, catalogue, action, property, dependency, build, CI or package edits. The main risks here are mistaking historical intent for current behavior, confusing isolated inputs with telemetry and exposing user files to the loader. The register separates sources and the fixture writes only disposable files. Runtime testing is deferred because this work changes no product path and the Cloud host does not provide SimHub. Release acceptance still requires Windows and connected evidence.

## Coordination

#881 also records an unrelated Strategy Task 011 (#910/#928). Use #973 for this work. #938 owns CarSA penalty decoding, #939 owns traffic fallback and subject attribution, #961 owns unsafe catalogue initialization and #962 owns accessor measurement. #904 owns rendering review. See #975 for pit/fuel authority, #976 for reset and suppression, #977 for local-yellow text. No unrelated issues need closing. Archive this recovery separately from delivery after review, preserving the branch, verification and open decisions on #973.
