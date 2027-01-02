using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using SimHub.Plugins;

namespace SimHub
{
    static class Logging { public static Log Current = new Log(); }
    class Log
    {
        public void Info(string s) { }
        public void Warn(string s) { }
    }
    namespace Plugins
    {
        class PluginManager : Dictionary<string, object>
        {
            internal Action OnRead;
            public object GetPropertyValue(string key)
            {
                OnRead?.Invoke();
                object value;
                return TryGetValue(key, out value) ? value : null;
            }
        }
    }
}

namespace LaunchPlugin
{
    enum PitPhase { None, EnteringPits, ApproachingBox, InBox, LeavingBox, ExitingPits, MissedBoxLeft }
    class Pit { internal PitPhase CurrentPitPhase; }

    partial class Fixture
    {
        const string T = EngineerContext.T;
        const string D = EngineerContext.Y + "DriverInfo.";
        const string Session = EngineerContext.G + "SessionTypeName";
        const PitCommandTransportMode Direct = PitCommandTransportMode.DirectMessageOnly;
        internal static DateTime Now = new DateTime(2026, 1, 1);
        internal static long Ticks = Stopwatch.Frequency * 10;
        static int checks;
        static readonly List<string> Attempts = new List<string>();
        static string failure;
        static Action during;

        readonly PluginManager PluginManager = new PluginManager();
        readonly DriverAuthority _driverAuthority = new DriverAuthority();
        readonly PitObservation _pitObservation = new PitObservation();
        readonly Pit _pit = new Pit();
        readonly PitCommandEngine _pitCommandEngine = new PitCommandEngine();
        readonly PitFuelControlEngine _pitFuelControlEngine;
        readonly PitFuelMeasurement _actualFuel = new PitFuelMeasurement();
        bool _isRefuelling;
        readonly PitFuelControlSnapshot mirror = new PitFuelControlSnapshot {
            TelemetryFuelFillEnabled = true, TargetNormLitres = 14, TargetSaveLitres = 12,
            TargetPushLitres = 16, TankSpaceLitres = 12, CurrentFuelLitres = 48, MaxTankLitres = 60,
            SuppressFuelControl = false, IracingAutoFuelEnabled = false
        };

        static EngineerFrame Driver() => new EngineerFrame {
            Generation = 1, SessionId = 11, SubSessionId = 12, Local = 10, Active = 10, Entry = "car", Received = Ticks,
            TeamRace = false, Driving = true, Replay = false, Spectating = false, SimulatorPlayback = false, CommandHostVerified = true
        };

        Fixture(bool combined = false)
        {
            Attempts.Clear();
            failure = null;
            during = null;
            _driverAuthority.Observe(Driver());
            _pitCommandEngine.Authority = _driverAuthority;
            _pitFuelControlEngine = new PitFuelControlEngine(() => combined ? BuildPitFuelControlSnapshot() : mirror,
                stage => (a, r, f) => _pitCommandEngine.ExecuteRawPitCommand(a, r, f, Direct, stage: stage),
                _pitCommandEngine.PublishActionFeedback, targetUnavailable: _pitCommandEngine.PublishTargetUnavailable);
            PluginManager[Session] = "Race";
            PluginManager[T+"PitstopActive"] = false;
            PluginManager[D + "DriverCarFuelMaxLtr"] = 120;
            PluginManager[D + "DriverCarMaxFuelPct"] = 0.5;
            PluginManager[T + "FuelLevel"] = 48;
            PluginManager[T + "PitSvFuel"] = 20;
            PluginManager[T + "dpFuelFill"] = true;
            PluginManager[T + "dpAutoFuel"] = false;
            PluginManager[T + "PlayerCarInPitStall"] = false;
        }

        internal static bool Post(int epoch, string command, out string reason)
        {
            Attempts.Add(command);
            Action callback = during;
            during = null;
            callback?.Invoke();
            reason = failure;
            return failure == null;
        }

        static void Check(bool pass, string label)
        {
            if (!pass) throw new Exception(label);
            checks++;
        }

        void Press(bool eligible, string label)
        {
            var f = _pitFuelControlEngine;
            var src = f.Source;
            var data = f.Data;
            var mode = f.Mode;
            bool phase = _pitCommandEngine.FuelSetMaxToggleState;
            bool armed = f.AutoArmed, active = f.OverrideActive;
            int n = Attempts.Count;
            PitFuelControlSetMax();
            Check(Attempts.Count == n + (eligible ? 1 : 0) && (!eligible || Attempts[n] == "#fuel +500"), label);
            Check(f.Source == src && f.Data == data && f.Mode == mode && f.AutoArmed == armed &&
                  f.OverrideActive == active && phase == _pitCommandEngine.FuelSetMaxToggleState, label + " state");
        }

        void Inputs()
        {
            foreach (string name in new[] {null, " ", "Offline Testing"})
            {
                PluginManager[Session] = name;
                Press(false, "suppressed session");
            }
            PluginManager[Session] = "Race";
            foreach (string key in new[] {T+"PitstopActive", T+"dpFuelFill", T+"dpAutoFuel", T+"PlayerCarInPitStall",
                                          T+"FuelLevel", T+"PitSvFuel", D+"DriverCarMaxFuelPct", D+"DriverCarFuelMaxLtr"})
            {
                object original = PluginManager[key];
                foreach (object bad in new object[] {null, "?", double.NaN, double.PositiveInfinity, -1})
                {
                    PluginManager[key] = bad;
                    Press(false, "invalid " + key + " " + bad);
                }
                PluginManager[key] = original;
            }
            foreach (double request in new double[] {0, 5, 12, 20, 60})
            {
                PluginManager[T+"PitSvFuel"] = request;
                Press(true, "request " + request);
                Press(true, "repeat " + request);
            }
            foreach (double level in new double[] {60, 61, 59.951, 59.95, 59.949, 0})
            {
                PluginManager[T+"FuelLevel"] = level;
                Press(level < 59.95, "restricted level " + level);
            }
            PluginManager[D+"DriverCarMaxFuelPct"] = 101;
            Press(false, "invalid restriction");
            PluginManager[D+"DriverCarMaxFuelPct"] = 100;
            PluginManager[D+"DriverCarFuelMaxLtr"] = 210;
            Press(true, "above 150");
            PluginManager[D+"DriverCarFuelMaxLtr"] = 0;
            Press(false, "no permitted cap despite mirror");
            PluginManager[EngineerContext.G+"MaxFuel"] = 100;
            Press(true, "host fallback with restriction");
            PluginManager[D+"DriverCarMaxFuelPct"] = null;
            Press(false, "no unrestricted assumption");
        }

        void Service()
        {
            _pit.CurrentPitPhase = PitPhase.ApproachingBox;
            Press(true, "approach");
            PluginManager[T+"PlayerCarInPitStall"] = true;
            Press(false, "before flow");
            _pit.CurrentPitPhase = PitPhase.InBox;
            PluginManager[T+"PitstopActive"] = true;
            _isRefuelling = true;
            PluginManager[T+"FuelLevel"] = 52;
            Press(false, "first rise");
            PluginManager[T+"PitSvFuel"] = 14;
            Press(false, "partial edit");
            _isRefuelling = false;
            Press(false, "interrupted");
            PluginManager[T+"PlayerCarInPitStall"] = false;
            Press(false, "contradictory stall");
            _pit.CurrentPitPhase = PitPhase.LeavingBox;
            PluginManager[T+"PitstopActive"] = false;
            Press(false, "departure");
            _pit.CurrentPitPhase = PitPhase.None;
            PluginManager[T+"PitstopActive"] = true;
            Press(false, "active service without stall");
            PluginManager[T+"PitstopActive"] = false;
            _pit.CurrentPitPhase = PitPhase.MissedBoxLeft;
            Press(false, "ambiguous");
            _pit.CurrentPitPhase = PitPhase.None;
            _actualFuel.Observe(true, true, false, false, PitPhase.None, false, 30, 40, 60, 3);
            _actualFuel.Observe(true, true, false, true, PitPhase.ApproachingBox, false, 10, 40, 60, 3);
            _actualFuel.Observe(true, true, true, true, PitPhase.InBox, true, 0, 41, 60, 3);
            Press(false, "open fuel visit");
            _actualFuel.Observe(true, true, true, false, PitPhase.None, false, 20, 41, 60, 3);
            _isRefuelling = true;
            Press(false, "late flow");
            _isRefuelling = false;
            Press(true, "next visit");
        }

        void Authority()
        {
            foreach (Action<EngineerFrame> change in new Action<EngineerFrame>[] {
                d => d.Replay = true, d => d.Replay = null, d => d.SimulatorPlayback = true,
                d => d.Entry = null, d => d.Received = 0, d => d.Active = 20,
                d => d.Spectating = true, d => d.Spectating = null, d => d.Local = null })
            {
                var frame = Driver();
                change(frame);
                _driverAuthority.Observe(frame);
                Press(false, "driver guard");
                Check(_pitCommandEngine.DisplayText == "PIT CMD LOCKED" && _pitCommandEngine.Severity == 4, "authority feedback");
                _pitCommandEngine.ResetFeedbackState();
            }
            var observer = Driver();
            observer.TeamRace = true;
            observer.Driving = false;
            _driverAuthority.Observe(observer);
            _pitObservation.Update(observer, false, false, 0);
            Press(false, "team observer");
            _pitObservation.Update(Driver(), false, false, 0);
            _driverAuthority.Observe(Driver());
            int epoch = _driverAuthority.CommandGeneration().Value;
            var replacement = Driver();
            replacement.Generation++;
            PluginManager.OnRead = () => _driverAuthority.Observe(replacement);
            Press(false, "handover during read");
            PluginManager.OnRead = null;
            Check(!_pitCommandEngine.ExecuteRawPitCommand("test", "#fuel +500$", "sent", Direct, epoch)
                  && Attempts.Count == 0, "old epoch");
            during = () => _driverAuthority.Observe(new EngineerFrame());
            Press(true, "handover during send");
            Check(!_pitCommandEngine.Active && !_driverAuthority.RunWhileCurrent(epoch, () => true), "revoked");
            Press(false, "offline");
        }

        void Modes()
        {
            var f = _pitFuelControlEngine;
            PluginManager[T+"dpFuelFill"] = mirror.TelemetryFuelFillEnabled = false;
            Press(false, "OFF");
            PluginManager[T+"dpFuelFill"] = mirror.TelemetryFuelFillEnabled = true;
            PluginManager[T+"dpAutoFuel"] = true;
            Press(false, "iRacing AutoFuel");
            PluginManager[T+"dpAutoFuel"] = false;
            f.SetDataPlan();
            Press(true, "PLAN STBY");
            f.SetPush();
            Press(true, "PUSH");
            f.SetNorm();
            Press(true, "NORM");
            f.SetSave();
            Press(true, "SAVE");
            mirror.StopsRequiredToEnd = 1.11;
            f.SetNorm();
            Check(f.OverrideActive && Attempts[Attempts.Count-1] == "#fuel +500", "existing override");
            Press(true, "armed override");
            mirror.StopsRequiredToEnd = 1.05;
            f.SetNorm();
            Check(f.OverrideActive, "hysteresis");
            mirror.StopsRequiredToEnd = 1.04;
            f.SetNorm();
            Check(!f.OverrideActive && Attempts[Attempts.Count-1] == "#fuel 14", "disarm");
            f.ModeCycle();
            Press(false, "AUTO armed");
            f.ResetToOffStby();
            f.ModeCycle();
            Press(false, "AUTO standby");
            f.ResetToOffStby();
            Press(true, "after reset");
        }

        void Reconcile()
        {
            var f = _pitFuelControlEngine;
            f.OnTelemetryTick();
            f.SetNorm();
            Now = Now.AddMilliseconds(2999);
            Check(!f.TryClearExpiredPendingOwnedRequest("test"), "not expired");
            Now = Now.AddMilliseconds(1);
            Check(f.TryClearExpiredPendingOwnedRequest("test"), "expired at 3000");
            f.SetNorm();
            Press(true, "supersede numeric request");
            mirror.TelemetryRequestedFuelLitres = 20;
            Now = Now.AddMilliseconds(899);
            f.OnTelemetryTick();
            Check(f.Source == PitFuelControlSource.Norm && f.Fault == 0, "settle");
            Now = Now.AddMilliseconds(1);
            f.OnTelemetryTick();
            Check(f.Source == PitFuelControlSource.Norm, "unchanged mirror");
            Now = Now.AddSeconds(4);
            Check(!f.TryClearExpiredPendingOwnedRequest("test"), "no fabricated expectation");
            Press(true, "after settle");
            Now = Now.AddMilliseconds(900);
            mirror.TelemetryRequestedFuelLitres = 7;
            int count = Attempts.Count;
            f.OnTelemetryTick();
            Check(f.Source == PitFuelControlSource.Stby && f.Fault == 0 && Attempts.Count == count, "takeover");
            f.SetPush();
            failure = "no-iracing-window";
            Press(true, "failed MAX");
            Now = Now.AddSeconds(4);
            Check(f.TryClearExpiredPendingOwnedRequest("test"), "failed MAX preserves expectation");
        }

        void Mirrors()
        {
            var f = _pitFuelControlEngine;
            foreach (double reading in new double[] {0, 12, 20, 60})
            {
                f.SetSave();
                Press(true, "immediate mirror");
                mirror.TelemetryRequestedFuelLitres = reading;
                f.OnTelemetryTick();
                Now = Now.AddMilliseconds(900);
                f.OnTelemetryTick();
                Check(f.Source == PitFuelControlSource.Save && f.Fault == 0, "no assumed raw MAX");
            }
            mirror.IracingAutoFuelEnabled = true;
            f.OnTelemetryTick();
            Check(f.Source == PitFuelControlSource.Stby && !f.AutoArmed, "external AutoFuel takeover");
            mirror.IracingAutoFuelEnabled = false;
            f.SetNorm();
            Press(true, "before reset");
            int count = Attempts.Count;
            f.ResetToOffStby();
            Now = Now.AddSeconds(5);
            f.OnTelemetryTick();
            f.OnLapCross();
            Check(Attempts.Count == count && f.Fault == 0 && !f.AutoArmed, "no deferred send");
        }

        void Legacy()
        {
            var cmd = _pitCommandEngine;
            foreach (var a in new[] {PitCommandAction.FuelSetMax, PitCommandAction.FuelSetMax,
                     PitCommandAction.FuelSetMax, PitCommandAction.FuelSetZero, PitCommandAction.FuelAdd1,
                     PitCommandAction.FuelRemove1, PitCommandAction.FuelAdd10, PitCommandAction.FuelRemove10})
            {
                cmd.Execute(a, PluginManager, 12, Direct);
                Press(true, "legacy " + a);
            }
            Check(string.Join("|", Attempts) ==
                "#fuel +150|#fuel +500|#fuel 0.01|#fuel +500|#fuel +150|#fuel +500|#fuel 0.01|#fuel +500|" +
                "#fuel +1|#fuel +500|#fuel -1|#fuel +500|#fuel +10|#fuel +500|#fuel -10|#fuel +500", "sequence");
            Check(cmd.Execute(PitCommandAction.FuelSetMax, PluginManager, 0, Direct), "ZERO phase full");
            Check(!cmd.Execute(PitCommandAction.FuelSetMax, PluginManager, 0.05, Direct) &&
                  cmd.FuelSetMaxToggleState, "legacy MAX flips on full");
            Check(cmd.Execute(PitCommandAction.FuelSetZero, PluginManager, 0, Direct), "dedicated zero full");
        }

        void Failures()
        {
            var cmd = _pitCommandEngine;
            foreach (var pair in new Dictionary<string,string> {{"no-iracing-window","WINDOW"},
                     {"postmessage-open-chat-failed","CHAT"}, {"postmessage-char-failed","SEND"},
                     {"postmessage-submit-failed","SEND"}})
            {
                failure = pair.Key;
                Press(true, failure);
                Check(cmd.DisplayText == "PIT CMD " + pair.Value + " FAIL" && cmd.Severity == 4, "specific warning");
                failure = null;
                Press(true, "explicit second press");
                Check(cmd.Severity == 4, "warning preserved");
                Now = Now.AddSeconds(4);
            }
            // Hold the outer sender open until a competing thread returns. No sleep or live chat.
            during = () => Check(Task.Run(() => Press(false, "concurrent MAX")).Wait(5000), "nonblocking MAX");
            Press(true, "first of concurrent presses");
            during = () => Check(Task.Run(() =>
                !cmd.Execute(PitCommandAction.FuelAdd1, PluginManager, 12, Direct)).Result, "legacy during MAX");
            Press(true, "MAX excludes other senders");
            during = () => Press(false, "legacy busy");
            cmd.Execute(PitCommandAction.FuelAdd1, PluginManager, 12, Direct);
            during = () => Press(false, "busy");
            Press(true, "outer");
            Now = Now.AddSeconds(4);
            Press(true, "released");
            Check(cmd.DisplayText == "MAX REQUEST SENT" && cmd.LastRaw == "#fuel +500$" &&
                  cmd.LastAction == "Pit.FuelControl.SetMax", "attempt only");
        }

        static void Main()
        {
            new Fixture().Inputs();
            new Fixture().Service();
            new Fixture().Authority();
            new Fixture().Modes();
            new Fixture().Reconcile();
            new Fixture().Mirrors();
            new Fixture().Legacy();
            new Fixture().Failures();
            Console.WriteLine("CORE 024A PASS: " + checks + " checks, native transport removed");
            checks = 0;
            new Fixture(true).Combined();
            Console.WriteLine("CORE 024B PASS: " + checks + " combined checks");
            checks = 0;
            new Fixture(true).Precision();
            Console.WriteLine("CORE 024D PASS: " + checks + " precision checks");
        }
    }
}
