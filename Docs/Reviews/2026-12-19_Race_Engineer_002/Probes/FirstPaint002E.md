# TASK 002E — RACE ENGINEER — Continuous Race Acceptance

## First-paint transfer · #904 and #917

Keep [the original 002D source and build steps](FirstPaint002D.md) for exact reproduction. The retained D trace covers neither popup nor dismissal. Its selection included RE.PitVisible while the plugin registers RE.PitPopup. The class context registers separately. There is no WIDGETS action in the D trace. Do not infer that a binding was never evaluated from absence in this file.

### Separate optional 002E diagnostic

Use the [002D instructions](FirstPaint002D.md) on the G review branch, substituting **FirstPaint002E.patch** for FirstPaint002D.patch, a fresh obj/paint-review-E directory and **RE002E-Diagnostic/paintE.tsv** for RE002D-20261221/paint2.tsv. Apply **one** patch directly to c16987be07171768418fd09c4b2fdc10891180a2. Never stack patches. Keep the E trace directory private, create it before testing and require no existing trace. E uses CreateNew. Archive the entire closed file after each process. A pre-existing file disables capture. Do not commit an applied patch, deploy to the owner for regular use or transfer acceptance.

- [Patch](FirstPaint002E.patch) LF SHA-256 80F4167ACD6C4311BA687CAE274E0AD91077AC960A2177C36AA704BB37DC4CF5. Checked forward against G and in reverse against the detached diagnostic worktree. Only EngineerDisplay.cs and LalaLaunch.cs. Release Any CPU, VS MSBuild, .NET Framework 4.8 C# 7.3, zero warnings or errors. Diagnostic DLL SHA-256 67F43DAAB943444194CEB12922C142EF82E8035D830D6A40275BCDA405725E24. Use the G package from [002D](../002D.md). The initial transfer build had never been installed at first handover. A [later diagnostic attempt](../002E-G-Resume.md) during reallocation did not qualify. The regular G pair was restored.
- Adds logging for actual popup, automatic setting and post-dismiss latch, context rank/state, three class positions and one physical bar's rank and gap. No extra writes to shared state. The logging lock and I/O can perturb timing. A context read can race a separate session publication. The sequence is the last session publication at the trace call, not an atomic cross-subsystem snapshot. No record without an available event. The latch is not proof of a pixel change. The single bar cannot establish whole-field identity.
- [TraceSmoke002E](TraceSmoke002E.cs) only against the E diagnostic. Compile in its isolated output as in [Probes](README.md), pass the SimHub dependency directory as the only argument. Use a fresh private trace path and archive that synthetic file before any host attempt. Recovered from a missing dependency and a local variable compile error in the harness. An early fixture omitted SetInputs and the popup correctly stayed unavailable across the pending visit. The final version calls Update, SetInputs and Publish. 10 value and 12 key checks passed, 21 ordered calls. Synthetic rank 10 → Held/−1 → 10, popup false → true → dismissed false. The AutoPit setting is simulated, and class and bar keys with no rivals only demonstrate hook coverage.
- For licensed use follow [the guard procedure](../../../../Tools/Snapshot/README.md) exactly, one pass per process. Stay within 130,000 diagnostic calls and all Snapshot limits. Use separate short windows. Record frame-rate and synchronisation uncertainty on the **presented** output alongside navigation actions and binding evaluation where supported. Preserve the complete private trace, logs, recording identity and qualified extraction. No replay acceptance if a guard fails. Return to the uninstrumented pair.

### Offline analysis of the original private 002D Daytona attempt

Run [inspect_paint.py](inspect_paint.py) under Python 3.11+ against one closed TSV. Half-open intervals, UTC, times from [002D](../002D.md). For example, with the private path in $trace and this folder as the current directory:

~~~powershell
python -B inspect_paint.py $trace --window 2026-12-21T11:05:29.109Z 2026-12-21T11:05:29.578Z --window 2026-12-21T11:05:37.387Z 2026-12-21T11:05:37.792Z --window 2026-12-21T11:06:57.196Z 2026-12-21T11:06:57.364Z
~~~

Both the D trace and synthetic E trace parsed. Empty, concatenated, call gap, malformed and non-null pending controls rejected. Check for missing tail events and disabled logging independently. A trace with no applicable reads provides no evidence for that condition.

D · 119,648 consecutive calls, 1,280 publishes, four withdrawals. No decreasing ticks or publication sequence. All 27,492 RE.Fuel reads with measured input matched input and ready balance exactly as written. No non-null result in 52 pending reads across Fuel, Overview.Box, FuelLine and FuelDetail. This covers calls which reached the logger only.

| UTC interval | Recorded reads before the first cited or subsequent visible sample |
| --- | --- |
| RETURN 11:05:29.109–.578 | 19 fuel reads, eight at 3.493806 L and 11 at 3.491929 L. Four empty previews. Seven BOX true with 0.9 laps. Cancel true at .197, sequence 672 revision 2. No 6.6 L getter in this interval. |
| Our Car 11:05:37.387–.792 | Seven fuel reads at 3.222537 L. Four BOX true with 0.9 laps. First of these reads .402, sequence 702. |
| Entry 11:06:57.196–.364 | Withdrawal 997, then one empty read of each of the four fields. Publication 998 at .260. Ten reads at 0.716327 L and five BOX false with 0.1 laps and target 3.15. |

These are reads from the same historical diagnostic run, including its pause. The 469 ms and 405 ms gaps before the first sampled RETURN and Our Car frames are **still visually unobserved**. Current getter results neither establish renderer order nor clear the symptom. No production fix justified.

On desktop, capture RETURN and WIDGETS separately with a fresh draft, actual confirmation, Our Car, automatic activation and dismissal through lane exit. Then correlate the class clock around 89870–89890 on 20260117_205753 with the independent rank, position and physical samples. Include the 201324–201325 entry boundary on 20241227_230039. Use the exact recordings and constraints in [the original protocol](FirstPaint002D.md#evidence-contract). Keep physical tablet review and crew review independent.
