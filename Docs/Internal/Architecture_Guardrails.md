# Architecture Guardrails

## Core Principle

Each subsystem owns its logic.

Do not blur ownership boundaries.

## Functional telemetry parity

[CORE 030D](Racing_DEV_030D.md) distinguishes a physical line from publication of its score. Keep one crossing owner. Preserve interval evidence once at the line and join later scoring by identity and clock continuity before learning. A repeated value can be legitimate. Retire unresolved evidence on loss of continuity. Use the current race limits for all runtime forecasts. An administrative clock cannot extend a lap limit, and a missing clock cannot prove expiry.

**Permanent owner requirement · CORE 030C**. Given equivalent evidence, Live, Record and SimHub Replay must deliver equivalent identification, profile lookup, in-memory fuel and pace, strategy, dashboard, Race Engineer and snapshot behavior. Review any unexplained divergence as an architectural regression. A missing operational recovery or command grant cannot suppress ordinary observation or calculation.

- Use one frame and the existing subsystem owners. Resolve the host mode and iRacing simulator playback independently. A known car and track can identify a session before the seat is occupied. Never substitute the camera for a verified participant.
- Require evidence appropriate to each consumer. Bind an entry for Engineer work. Require fresh, matching driving and valid intervals for driver samples. A measured value does not itself qualify for durable learning.
- Keep temporary session scope local. A zero ID is different from an absent ID. Never synthesize durable identity, restore history or carry a command ticket from a temporary scope.
- Authorize external effects, permanent learning, persistence, physical commands and operational recovery separately. Allow differences only for unavailable evidence, playback lifecycle, external effects or permanent storage. Document each difference and its test.

For every affected change, exercise matched positive and zero-ID traces across all three modes through the production consumers. Include menu, seat, spectator, playback, stale reconnect, repeated events, profile hit and miss, three qualifying laps, PER LAP, and negative storage and dispatch checks. See the [reference evidence and limits](Racing_DEV_030C.md#verification).

---

## Subsystem Ownership Rules

* CarSA owns spatial awareness
* Opponents owns race-order targets
* Strategy owns planning
* Fuel Model owns runtime fuel logic
* Profiles own persistence
* DASH owns presentation, navigation and visual arbitration. Preserve the warning hierarchy.

### Programme boundaries

CORE owns shared telemetry, authority, official race limits, finish, identity, physical measurements and cross-stream integration. STRATEGY owns calculations, learning policy and guidance. ENGINEER owns engineering plans, working forecasts and applicable local history. These responsibilities use the subsystem owners above. Official limits, a fuel projection and a local plan remain separate facts. DASH consumes supported publications and suppresses unsupported secondary evidence.

Keep observation and planning independent of driving and authorised pit service. An inactive team engineer needs independent connected proof of permission before any physical grant. Preserve replay and spectator vetoes. Keep matched Live, Record and Replay calculation behaviour and existing persistence boundaries. Neither Development Tools nor Test Director may become a production dependency.

Use the [integration procedure](Programme_Consolidation_012/Integration/Governance.md). Record shared files and responsible reviewer before parallel work. Serialise changes to registration, project inputs, authority, persistence and shared callbacks unless a named reconciler coordinates the edits. Always integrate sequentially.

---

## Allowed Changes

* Modify logic inside owning subsystem
* Extend subsystem using existing seams
* Add outputs within subsystem scope

---

## Forbidden Changes

* Moving logic between subsystems
* Creating cross-subsystem dependencies
* Replacing ownership without explicit instruction

---

## Data Flow Rules

* Upstream systems provide data
* Downstream systems consume data
* No circular dependencies

---

## Behaviour Stability

* Do not change behaviour unless task explicitly requires it
* Maintain all invariants
* Prevent regression across recent changes

---

## Documentation Alignment

* Subsystem docs must reflect behaviour
* RepoStatus must reflect validated state
* No undocumented behaviour changes allowed

---

## When in doubt

* Keep logic where it is
* Do not expand scope
* Do not guess intent
