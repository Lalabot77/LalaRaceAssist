# ENGINEER 005 — Local Fuel, Burn and Pit Reserve Management

## Before editing · #1026 at 7145d3e

* EngineerOperations.cs owns fuel. LalaLaunch.CaptureEngineerInputs reads matching driver measurement (including zero), Fuel Model capacity, inherited pit fraction and qualified live/profile bands. EngineerSession.Update joins event/entry, indexed progress and lane. EngineerDisplay.Project publishes the fresh subject. LocalActions and RegisterOperations feed the adapter, EngineerView.xaml and .cs, tablet and Overview. Keep freshness, service observation, replay isolation and substitution guards from 002C–E.
* Four Fuel taps call Preview. Litre/Burn buttons edit a temporary quantity and rate. Reload reopens. Apply calls Confirm with opening time and progress when prefilled. Both Confirm → Overview and Confirm → Traffic send Cancel. WPF retains the opening reading for a burn-only Apply. Balance subtracts the **new** rate from the earlier progress. That can rewrite consumption. Confirmation also overwrites the last report. A moving measured anchor cannot supply the original report lap.
* Operation feeds Fuel, Confirm, service box/loss, reach bands, target, pit lap, stint time and Overview warnings. EngineerOverview uses report age separately. EngineerRecovery.Advise also reads Margin directly. SameContext checks operation revision and subject. SameDecision adds materially different advice, including sufficiency and following range. The WPF refresh, admission and queued writer recheck these. Keep 004A retirement, one gap, undo and future plan reserve independent. Leave StintFuelMath, Strategy, commands, profiles and other pages unchanged.

## Proposed transaction and migration

    matched measurement ──────────────► current balance (priority)
                └── fresh progress ───► estimate after withdrawal
    quantity edit ─► pending observation ─► working anchor ─► current balance
                          │                      ▲               │
                          │                 new burn ◄── old-rate balance
                          └── CONFIRM FUEL ─► report (L, progress, lap, time)
    inherited fraction or event override × adopted burn ─► subtract once for reach

Only confirm promotes an observation. Burn-only confirmation uses current balance when no pending quantity exists. Preserve internal precision. Reject skew, absent progress, lane and stale revisions. Keep service intent and the two existing alert priorities independent. Stale actions, repeated delivery, lost authority, incorrect provenance, double correction and hidden writes through ordinary snapshots are the main risks.

Use the schema 1 event owner. Keep pending values transient, retain existing explicit report persistence and leave missing historical metadata unknown. An optional percentage must distinguish absent from zero. Require qualified restore and a shared commit boundary for every snapshot carrying or removing the extension. CORE 026A demonstrated a check-to-replace race. Exercise that boundary synthetically and keep it disconnected in production. No new authority source. Both user-facing and internal impact.
