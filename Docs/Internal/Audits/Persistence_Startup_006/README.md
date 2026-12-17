# Task 006 · Persistence and startup protection

**Keep fallback data in memory until the store has been validated.** Three owners can replace recoverable files after a failed read. The fourth failure can interrupt initialization even when JSON parses. These are source findings. No production fix or runtime validation is included.

| Order | Confirmed trigger | Minimum correction |
|---|---|---|
| 1 · [#940](https://github.com/Lalabot77/LalaRaceAssist/issues/940) | Failed load creates a new baseline and writes learned profiles immediately | Gate all profile saves, including learning and End |
| 2 · [#941](https://github.com/Lalabot77/LalaRaceAssist/issues/941) | Settings catch writes defaults and pending edits can save later | Separate fallback, migration and normal commits |
| 3 · [#945](https://github.com/Lalabot77/LalaRaceAssist/issues/945) | Failed load latches loaded, reset A can remove B | Keep failed snapshots read-only through Reload |
| 4 · [#961](https://github.com/Lalabot77/LalaRaceAssist/issues/961) | Invalid ID reaches dictionary construction outside loader catch | Validate before registration, preserve valid independent messages |

Use four reviewable changes. Profiles risk immediate learned-data loss. Settings also writes immediately and shares shutdown ordering. Markers require a later mutation. Messaging can proceed independently. A common rule suffices because migration, publication, retries and lock authority differ. No shared persistence framework.

[Persistence traces](01_Persistence.md) · [Message traces](02_Messages.md) · [Recovery decisions](03_Requirements.md) · [Fault matrix](04_Matrix.md) · [Paste-ready tasks](05_Tasks.md) · [Evidence](06_Evidence.md) · [Fixture](probe.py)

Production baseline 82e5581. [Task 005 audit and task pack](https://github.com/Lalabot77/LalaRaceAssist/tree/16c194592cf74749e9c5140e16a176a35a39f0ad/Docs/Internal/Audits/Technical_Health_2026-12) read directly during research and merged via #963 at eb6f468. Programme #881, audit #937. Confirm stopped-plugin repair, backup retention, unknown schema policy and conflict handling before implementation. Keep all owners open.
