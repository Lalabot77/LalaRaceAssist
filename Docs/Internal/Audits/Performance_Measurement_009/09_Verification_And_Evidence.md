# TASK 009 — Performance Investigation and Measurement Tooling
## Verification checkpoint

Baseline and rollback reference bc49138fa10790527f06b90837d5cee9618e19c5. Fresh GitHub clone, clean full status, fetched main confirmed unchanged. Branch codex/009-performance-measurement-tooling-891 includes the owning measurement issue per contract. Final SHA, draft and continuation are recorded on #881 and the owning issues. No merge. Revert only the internal tooling commit if withdrawn.

Reviewed AGENTS, Project_Index, contract, guardrails, template, subsystem docs for CarSA, Opponents, H2H, League, Rejoin, messages, profiles, markers and traces, inventories, snapshot and replay procedures, RepoStatus, Development_Changelog, December runtime review, Task 005 reports 01/02/04/09/10 and Task 006 recovery paths. Checked #881/#891/#901/#948/#949/#962 discussions and #937. Open finish, countdown, Strategy prediction and Race Engineer work stays separate including #968. Existing Strategy and Engineer runners remain independent. No new issue needed.

1. **Compilation**. Python 3.12.14 py_compile passed for all three scripts. No installed C# compiler, Windows PowerShell, VS MSBuild or SimHub here. Microsoft SDK download check returned HTTP 403. B probe and production Release Any CPU NOT RUN. No compiler warning/error assessment for either.
2. **Automated logic**. Source sentinels passed. Independent Rejoin subset matched ordered accepted inputs and minima on 12 cases plus four sizes. Three identity cases matched. Both changing-provider controls detected divergence. Comparator accepted matching ordered events and rejected empty, mismatched type, extra, reordered and incomplete events. CSV schema/quote/group controls and full output checks passed. Synthetic direct and staged JSON round trips passed. No full C# behavioural parity established. Existing 14 dashboard tests passed unchanged.
3. **Static and integration**. Run [04](04_Benchmark_Results.md). Hash seeds 5 and 76 yielded identical 36-case LF JSON, SHA-256 c6fa671720d2aca3767a37ac15ce137196cd4d975bc4972ab480ce3886dabea7. Two benchmark runs agreed on dimensions, bytes and operation totals. The second 500 × 1,000 median was 77,409 µs. Temp-only generated files. Register source ranges, relative report links, 20-path scope and all 10 tracked .simhubdash SHA-256 comparisons passed. No CI, project, production, package or existing assertion changes.
4. **Manual SimHub runtime**. NOT RUN. Isolated tools have no plugin integration. Windows commissioning is required before production timing or equivalence claims. Follow 05–08 for remaining checks, especially provider stability, message arbitration, counters, failed writes and connected sessions.

~~~sh
PYTHONPYCACHEPREFIX=/tmp/p009compile python3 -m py_compile Tools/Performance009/*.py
python3 -B -m unittest discover -s Tools -p test_dashboard_contracts.py
git diff --check bc49138
git diff --name-status bc49138
git diff --exit-code bc49138 -- 'Dash Files' LaunchPlugin.csproj LaunchPlugin.sln
~~~

Property Snapshot list reviewed: yes, with reason. ResolvePropertySnapshotGroup at LalaLaunch.cs 16611–51 and selected external rows were checked for the writer study. No export or group changed. Internal-only impact. Public docs, release notes, subsystem contracts, inventories and tooltips remain applicable. No deployment or user data access.
