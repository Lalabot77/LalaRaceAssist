## TASK 023A — CORE — Pit Debrief Lifecycle Correction (#915)

User-facing and internal. Pit Debrief clears the previous result and entry number when CORE 021 confirms a same-token race restart. The next entry starts at 1. Preserve the current entry-line serial as the baseline and discard pending Debrief evidence. [Regression coverage](../../Tools/Lifecycle021/Debrief023.md) includes interrupted playback and seat changes. No change to fuel, Summary, finish or pit-loss accounting.
