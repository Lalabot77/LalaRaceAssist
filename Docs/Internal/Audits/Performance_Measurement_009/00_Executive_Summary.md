# TASK 009 — Performance Investigation and Measurement Tooling

[Accepted baseline bc49138](https://github.com/Lalabot77/LalaRaceAssist/tree/bc49138fa10790527f06b90837d5cee9618e19c5) · #881 · [originating audit #937](../Technical_Health_2026-12/01_Performance_Audit.md)

**Commission measurements before changing the plugin.** No current production cost was measured. The best continuous-work candidates are Rejoin filter acquisition and Opponents identity reads. A 64-slot scan can request 126 filter arrays. A clean 60-row roster makes 1,274 provider calls in NativeSnapshot.Build alone, including 120 duplicate identity requests. Changing provider responses defeated both reuse models. Neither optimisation is safe on callback boundaries alone.

1. Run the [Windows plan](06_Windows_Profiling_Plan.md) and establish provider stability, callback attribution and a clean output trace. Message V1 offers the smallest lifecycle experiment if its allocation share matters. At four polls/s it builds 104 entries/s even without traffic alerts.
2. If stable, test lazy per-scan filter capture (#949), then one identity tuple per candidate row (#948). Retain all three refresh points. Their intermediate publications and pit notifications matter.
3. For long diagnostic sessions, wide history dominates the growth *in serialized cells*. At 500 properties and 1,000 captures, 500,000 retained cells require 250,250,000 cumulative cell emissions. Gate unused formatting separately. Agree retention and crash behaviour before redesign. Measure store writes by reason under #891 alongside Task 006.

Read the [execution map](01_DataUpdate_Execution_Map.md), [telemetry analysis](02_Telemetry_And_Allocation_Analysis.md), [storage study](03_Persistence_And_Snapshot_Performance.md), [results](04_Benchmark_Results.md), [equivalence matrix](05_Equivalence_Test_Matrix.md), [backlog](07_Prioritised_Performance_Backlog.md), [task pack](08_Implementation_Task_Pack.md) and [verification record](09_Verification_And_Evidence.md). [Tools](../../../../Tools/Performance009/) are standalone. No production change, deployment or CI gate.
