# Architecture Guardrails

## Core Principle

Each subsystem owns its logic.

Do not blur ownership boundaries.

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
