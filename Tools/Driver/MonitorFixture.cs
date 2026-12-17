using System.Collections.Generic;
using static Runner;

namespace LaunchPlugin
{
    // Selected LalaLaunch members share this minimal owner. No disk or host access.
    partial class MonitorFixture
    {
        readonly MonitorSystem _monitorSystem = new MonitorSystem();
        readonly List<string> events = new List<string>();
        readonly List<string> logs = new List<string>();
        class Options { public bool MonitorSystemEnabled = true; }
        readonly Options Settings = new Options();
        class MonitorPitStopSnapshot { public int CompletedLaps; }
        int RaceEndPhase;

        void WriteMonitorEventCsvLine(MonitorSeverity severity, string text, string category, string reason, string detail)
            => events.Add(text);
        void LogMonitorStaleHealth(string action, MonitorStaleCheckState state, string detail) => logs.Add(action);
        void Publish(MonitorSeverity severity, string text) => PublishMonitorSystemEvent(severity, text, "", "", "");

        public static void Run()
        {
            Case("M.policy.csv", Csv);
            Case("M.policy.priority", () => new MonitorFixture().Priority());
            Case("M.policy.recovery", () => new MonitorFixture().Recovery());
            Case("M.policy.stale", () => new MonitorFixture().Stale());
            Case("M.policy.pit", () => new MonitorFixture().Pit());
        }

        static void Csv()
        {
            for (int i = 1; i < Rows.Length; i++)
            {
                var row = Rows[i].Split(',');
                var severity = (MonitorSeverity)int.Parse(row[0]);
                Equal(row[1], severity.ToString().ToUpperInvariant());
                bool eligible = int.Parse(row[0]) >= 2;
                Equal(eligible, IsMonitorEventCsvRecordable(severity, row[2]), row[2]);
                if (eligible) Equal(row[3], ResolveMonitorEventCategory(row[2]), row[2]);
                else Equal(false, IsMonitorEventCsvRecordable(MonitorSeverity.Warning, row[2]));
            }
            var f = new MonitorFixture();
            f.Publish(MonitorSeverity.Caution, "REFUEL OFF");
            f.Publish(MonitorSeverity.Caution, "REFUEL OFF");
            f.Publish(MonitorSeverity.Warning, "REFUEL OFF");
            f.Publish(MonitorSeverity.Ok, "MONITOR READY");
            f._monitorSystem.SetEnabled(false);
            f.Publish(MonitorSeverity.Warning, "MFD FUEL LOW");
            Equal("REFUEL OFF,REFUEL OFF", string.Join(",", f.events));
        }

        void Priority()
        {
            _monitorOppTargetCheckState.Active = _monitorCarSaSlotCheckState.Active = _monitorH2HTargetCheckState.Active = true;
            Publish(MonitorSeverity.Watch, "FUEL MODEL STALE");
            PublishMonitorCarOppH2HHealthWarning(SelectActiveMonitorCarOppH2HCheckState());
            Equal("OPPONENT DATA UNRELIABLE", _monitorSystem.DisplayText);
            Equal(false, CanPublishMonitorStaleHealthWarning());
            _monitorOppTargetCheckState.Active = false;
            Equal(_monitorCarSaSlotCheckState, SelectActiveMonitorCarOppH2HCheckState());
            _monitorCarSaSlotCheckState.Active = false;
            Equal(_monitorH2HTargetCheckState, SelectActiveMonitorCarOppH2HCheckState());
            var pit = new MonitorPitWarningResult(MonitorSeverity.Warning, "MFD FUEL LOW");
            PublishMonitorPitWarningOrClear(pit);
            PublishMonitorCarOppH2HHealthWarning(_monitorH2HTargetCheckState);
            Equal("MFD FUEL LOW", _monitorSystem.DisplayText);
            Equal(false, CanPublishMonitorStaleHealthWarning());
            PublishMonitorPitWarningOrClear(MonitorPitWarningResult.None);
            Equal("MONITOR READY", _monitorSystem.DisplayText);
            Publish(MonitorSeverity.Fault, "FUEL DATA FAULT");
            PublishMonitorPitWarningOrClear(pit);
            PublishMonitorCarOppH2HHealthWarning(_monitorH2HTargetCheckState);
            Equal(false, CanPublishMonitorStaleHealthWarning());
            Equal("FUEL DATA FAULT", _monitorSystem.DisplayText);
        }

        void Recovery()
        {
            Publish(MonitorSeverity.Watch, "CHECK FUEL DATA");
            Publish(MonitorSeverity.Recovered, "FUEL DATA RECOVERED");
            DateTime.Advance(9999);
            UpdateMonitorFuelDataRecoveredAutoClear();
            Equal("FUEL DATA RECOVERED", _monitorSystem.DisplayText);
            DateTime.Advance(1);
            UpdateMonitorFuelDataRecoveredAutoClear();
            Equal("MONITOR READY", _monitorSystem.DisplayText);
            Publish(MonitorSeverity.Recovered, "FUEL DATA RECOVERED");
            Publish(MonitorSeverity.Warning, "EXIT FUEL SHORT");
            DateTime.Advance(10001);
            UpdateMonitorFuelDataRecoveredAutoClear();
            Equal("EXIT FUEL SHORT", _monitorSystem.DisplayText);
        }

        void Tick(int ms, bool active)
        {
            DateTime.Advance(ms);
            UpdateMonitorStaleCheckState(_monitorLaunchActiveTooLongState, active, "", DateTime.UtcNow,
                MonitorLaunchActiveTooLongSeconds);
        }

        void Stale()
        {
            Tick(0, true);
            Tick(59999, true);
            Equal(null, SelectActiveMonitorStaleHealthState());
            Tick(1, true);
            _monitorRejoinActiveTooLongState.Active = true;
            Equal(_monitorLaunchActiveTooLongState, SelectActiveMonitorStaleHealthState());
            Publish(MonitorSeverity.Watch, SelectActiveMonitorStaleHealthState().Text);
            Tick(59999, true);
            Equal("fail", string.Join(",", logs));
            Tick(1, true);
            Tick(1, false);
            Equal("fail,still-failing,recovered", string.Join(",", logs));
            ClearActiveMonitorStaleHealthWarningIfOwned();
            Equal("REJOIN ACTIVE TOO LONG", _monitorSystem.DisplayText);
            _monitorFuelProjectionHasValue = true;
            _monitorFuelProjectionLastValue = 42;
            _monitorFuelLearningLastSampleCount = _monitorFuelLearningLastCompletedLap = _monitorFuelLearningNoProgressStartLap = 4;
            ResetMonitorStaleHealthStates();
            Equal(false, _monitorFuelProjectionHasValue);
            Equal(0d, _monitorFuelProjectionLastValue);
            Equal(-1, _monitorFuelLearningLastSampleCount);
            Equal(-1, _monitorFuelLearningLastCompletedLap);
            Equal(-1, _monitorFuelLearningNoProgressStartLap);
            ClearActiveMonitorStaleHealthWarningIfOwned();
            Equal("MONITOR READY", _monitorSystem.DisplayText);
        }

        void Pit()
        {
            RaceEndPhase = 1;
            Equal(false, ShouldSuppressMonitorRaceEndingFuelGuidance("REFUEL OFF", MonitorSeverity.Warning, true));
            RaceEndPhase = 2;
            foreach (string text in new[] { "REFUEL OFF", "MFD FUEL LOW" })
                Equal(true, ShouldSuppressMonitorRaceEndingFuelGuidance(text, MonitorSeverity.Warning, false));
            Equal(true, ShouldSuppressMonitorRaceEndingFuelGuidance("BASELINE SHORT", MonitorSeverity.Caution, true));
            Equal(false, ShouldSuppressMonitorRaceEndingFuelGuidance("BASELINE SHORT", MonitorSeverity.Warning, true));
            Equal(false, ShouldSuppressMonitorRaceEndingFuelGuidance("EXIT FUEL SHORT", MonitorSeverity.Warning, true));
            _monitorPostPitRefuelOffInhibitActive = true;
            _monitorPostPitRefuelOffExitCompletedLap = 4;
            Equal(true, IsMonitorPostPitRefuelOffInhibitActive(new MonitorPitStopSnapshot { CompletedLaps = 4 }));
            Equal(false, IsMonitorPostPitRefuelOffInhibitActive(new MonitorPitStopSnapshot { CompletedLaps = 5 }));
            Publish(MonitorSeverity.Caution, "BASELINE SHORT");
            PublishMonitorPitWarningOrClear(new MonitorPitWarningResult(MonitorSeverity.Warning, null, true));
            PublishMonitorPitWarningOrClear(MonitorPitWarningResult.None, false);
            Equal("BASELINE SHORT", _monitorSystem.DisplayText);
        }
    }
}
