# TASK 023A — CORE — Pit Debrief Lifecycle Correction

[Development changelog entry](../../Docs/Internal/Development_Changelog_023A.md) · [Pit Debrief contract](../../Docs/Subsystems/Pit_System/Pit_Timing_And_PitLoss.md#pit-debrief-consumer-layer)

Run `python -B Tools/Lifecycle021/test.py` from a trusted checkout with Git object `7c3631b6e0955e86a6ae1e2fea8c6b217e4158af` available. Windows uses Visual Studio Roslyn with .NET Framework 4.8. Linux uses .NET SDK 8 in a temporary directory with C# 7.3. No recordings are required for the synthetic controls.

The fixture extracts the production restart decision, dispatch and latch resets and compiles the real PitDebriefEngine. It supplies the producer serial, entry and service inputs directly. It checks an aged final, pending log and collection, repeated running frames, fresh and stale serials, ordinary second entry, pause, playback, seek, caution, disputed seat, lost grid authority and full reset. The order check places dispatch before PitEngine. This fixture does not run the full host callback.

Cloud synthetic result on the correction and both detached #996 overlays (`438d7da0`, `516eba16`): 49 checks passed with SDK 8.0.428. Both overlays also passed the 62-scenario stage C matrix, strict pit checks and repeated Summary epochs. The reconciled trace check passed. Six storage lock assertions failed identically on each untouched revision and its overlay. Retain the Windows storage and connected handover gates. Installed verification should inspect all Debrief exports at the witnessed restart and first fresh stop, alongside independent Summary, measured fuel and durable write counts. No licensed run was performed for this change.
