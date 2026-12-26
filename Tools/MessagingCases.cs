// TASK 011. Only compile via Test-Messaging.py in a disposable folder.
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using LaunchPlugin.Messaging;

namespace GameReaderCommon { public class GameData { } }
namespace SimHub
{
    public class Logging
    {
        public static Logging Current = new Logging();
        public void Debug(string text) { }
        public void Warn(string text) { }
    }
    namespace Plugins
    {
        public class PluginManager
        {
            public object Flags = 32, Position, Session = "Race";
            public object GetPropertyValue(string key)
            {
                switch (key)
                {
                    case "DataCorePlugin.GameRawData.Telemetry.SessionFlags": return Flags;
                    case "DataCorePlugin.GameData.PositionInClass": return Position;
                    case "DataCorePlugin.GameData.SessionTypeName": return Session;
                    default: return null;
                }
            }
        }
    }
}
namespace LaunchPlugin
{
    internal static class PluginStorage
    {
        public static string GetPluginFolder() => Directory.GetCurrentDirectory();
        public static string GetCommonFilePath(string name) => Path.Combine(GetPluginFolder(), name);
        public static void TryMigrate(string from, string to) { }
    }
    public class LalaLaunch
    {
        public double Fuel_Delta_LitresCurrent, LiveLapsRemainingInRace = 3, DeltaLaps, Pace_Last5LapAvgSec;
        public int PitStopsRequiredByFuel;
        public bool CanAffordToPush, IsFuelReady, IsPitWindowOpen;
        public string CurrentFasterClassApproachLine;
        internal TrackMarkerCapturedMessage ConsumeTrackMarkerCapturedPulse() => null;
        internal TrackMarkerLengthDeltaMessage ConsumeTrackMarkerLengthDeltaPulse() => null;
        internal TrackMarkerLockedMismatchMessage ConsumeTrackMarkerLockedMismatchPulse() => null;
    }
    internal static class Cases
    {
        static SimHub.Plugins.PluginManager host;
        static LalaLaunch plugin;
        static int failures;
        static MessageDefinition Row(string id, string eval = "Eval_FlagBlue", MessagePriority p = MessagePriority.Low)
            => new MessageDefinition { MsgId = id, TextTemplate = id + " {token}", Priority = p,
                EvaluatorId = eval, EnableOnLalaDash = true, EnableOnMsgDash = true,
                ActiveUntil = MessageActiveUntil.UntilStateChange };

        static MessageEngine Load(params MessageDefinition[] rows)
        {
            MessageDefinitionStore.SaveAll(new List<MessageDefinition>(rows));
            return new MessageEngine(host, plugin);
        }
        static FieldInfo Field(string name) => typeof(MessageEngine).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
        static void Expect(bool condition)
        {
            if (!condition) throw new Exception("trace mismatch");
        }
        static void Check(string id, Action test, bool diagnostic = false)
        {
            host = new SimHub.Plugins.PluginManager();
            plugin = new LalaLaunch();
            string status = diagnostic ? "KNOWN" : "PASS";
            try { test(); }
            catch (Exception ex) { failures++; status = "FAIL " + ex; }
            Console.WriteLine("SOURCE-BASED EXECUTION\t" + id + "\t" + status);
        }
        static void Quarantine(params MessageDefinition[] rows)
        {
            var engine = Load(rows);
            var path = MessageDefinitionStore.GetFilePath();
            var original = File.ReadAllText(path);
            engine.Tick(null);
            Expect(engine.Outputs.ActiveCount == 0 && MessageDefinitionStore.LoadOrCreateDefault().Count == 0);
            Expect(File.ReadAllText(path) == original);
        }
        static int Main()
        {
            new CustomMessageCases().Run();
            Console.WriteLine("category\tid\tstatus");
            var file = MessageDefinitionStore.GetFilePath();
            if (File.Exists(file)) throw new Exception("requires fresh fixture");
            Check("stock", () => {
                var engine = new MessageEngine(host, plugin);
                Expect(MessageDefinitionStore.LoadOrCreateDefault().Count == 28);
                Expect(engine.StartupNotice == "");
                Expect(engine.Outputs.MissingEvaluatorsCsv == "Eval_CatchClassAhead|strategy.overtake_soon;Eval_IncidentAhead|racecontrol.ahead_slow");
                engine.Tick(null);
                Expect(engine.Outputs.ActiveMsgIdLala == "flag.BlueFlag" && engine.Outputs.ActiveMsgIdMsg == "");
            });
            string defaults = File.ReadAllText(file);
            Check("stock pit boundary and stale warning", () => {
                host.Flags = 0;
                var e = new MessageEngine(host, plugin);
                plugin.LiveLapsRemainingInRace = 2; e.Tick(null); Expect(e.Outputs.ActiveCount == 0);
                plugin.LiveLapsRemainingInRace = 1; e.Tick(null);
                Expect(e.Outputs.ActiveMsgIdMsg == "fuel.pit_required_Caution");
                plugin.LiveLapsRemainingInRace = 0; e.Tick(null);
                Expect(e.Outputs.StackCsv == "fuel.pit_required_Warning|High");
                plugin.LiveLapsRemainingInRace = 4; e.Tick(null);
                Expect(e.Outputs.ActiveMsgIdLala == "fuel.pit_required_Warning");
            }, true);
            Check("stock yellow placeholder", () => {
                host.Flags = 8;
                var e = new MessageEngine(host, plugin); e.Tick(null);
                Expect(e.Outputs.ActiveTextLala == "Yellow (local) {dist to incident ahead}");
            }, true);
            Check("stock session push", () => {
                host.Flags = 0; plugin.IsFuelReady = true;
                var e = new MessageEngine(host, plugin); e.Tick(null);
                Expect(e.Outputs.ActiveMsgIdLala == "fuel.push_ok");
                e.OnMsgCxPressed(); e.Tick(null); Expect(e.Outputs.ActiveCount == 0);
                e.ResetSession(); e.Tick(null); Expect(e.Outputs.ActiveMsgIdLala == "fuel.push_ok");
            });
            Check("single/change/missing", () => {
                var e = Load(Row("a")); e.Tick(null);
                Expect(e.Outputs.ActiveTextLala == "a BLUE" && e.Outputs.ActiveCount == 1);
                host.Flags = null; e.Tick(null); Expect(e.Outputs.ActiveCount == 0);
                host.Flags = "32"; e.Tick(null); Expect(e.Outputs.ActiveCount == 1);
                host.Flags = "invalid"; e.Tick(null); Expect(e.Outputs.ActiveCount == 0);
            });
            Check("interrupt/recover", () => {
                var e = Load(Row("low"), Row("high","Eval_FlagWhite",MessagePriority.High),
                             Row("mid","Eval_FlagGreen",MessagePriority.Med));
                e.Tick(null); Expect(e.Outputs.ActiveMsgIdMsg == "low");
                host.Flags = 38; e.Tick(null);
                Expect(e.Outputs.StackCsv == "high|High;mid|Med;low|Low");
                host.Flags = 32; e.Tick(null); Expect(e.Outputs.ActiveMsgIdMsg == "low");
            });
            Check("hidden expiry", () => {
                var low = Row("low"); low.ActiveUntil = MessageActiveUntil.DelayThenClear;
                low.ActiveUntilDelayMs = 5000;
                var e = Load(low, Row("high","Eval_FlagWhite", MessagePriority.High));
                e.Tick(null); Expect(e.Outputs.ActiveMsgIdMsg == "low");
                host.Flags = 2; e.Tick(null); Expect(e.Outputs.StackCsv == "high|High;low|Low");
                var active = (Dictionary<string,MessageInstance>)Field("_active").GetValue(e);
                active["low"].NaturalClearUtc = DateTime.UtcNow.AddSeconds(-1);
                e.Tick(null); Expect(e.Outputs.StackCsv == "high|High");
                host.Flags = 0; e.Tick(null); Expect(e.Outputs.ActiveCount == 0);
            });
            Check("tie/slow presses", () => {
                var e = Load(Row("a"), Row("b")); e.Tick(null);
                Expect(e.Outputs.ActiveMsgIdMsg == "a");
                e.OnMsgCxPressed(); Expect(e.Outputs.ActiveMsgIdMsg == "b");
                Field("_lastMsgCxPressUtc").SetValue(e, DateTime.UtcNow.AddSeconds(-1));
                e.OnMsgCxPressed(); Expect(!e.Outputs.ClearAllPulse && e.Outputs.ActiveCount == 0);
            });
            Check("lanes", () => {
                var a = Row("a","Eval_FlagBlue",MessagePriority.High); a.EnableOnMsgDash = false;
                var b = Row("b"); b.EnableOnLalaDash = false;
                var e = Load(a,b); e.Tick(null);
                Expect(e.Outputs.ActiveMsgIdMsg == "b" && e.Outputs.ActiveMsgIdLala == "a");
                e.OnMsgCxPressed(); Expect(e.Outputs.LastCancelMsgId == "b" && e.Outputs.ActiveCount == 1);
            });
            Check("double/pulse", () => {
                var e = Load(Row("a"),Row("b"),Row("c")); e.Tick(null);
                e.OnMsgCxPressed(); e.OnMsgCxPressed();
                Expect(e.Outputs.ClearAllPulse && e.Outputs.ActiveCount == 0);
                Field("_lastClearAllPulseUtc").SetValue(e, DateTime.UtcNow.AddSeconds(-1));
                e.Tick(null); Expect(!e.Outputs.ClearAllPulse && e.Outputs.ActiveCount == 3);
            });
            Check("expiry/minimum/repeat", () => {
                var a = Row("a"); a.ActiveUntil = MessageActiveUntil.DelayThenClear;
                a.ActiveUntilDelayMs = 1000; a.MinOnTimeMS = 60000; a.MinCoolDownMS = 60000;
                var e = Load(a); e.Tick(null);
                var item = ((Dictionary<string,MessageInstance>)Field("_active").GetValue(e))["a"];
                item.NaturalClearUtc = DateTime.UtcNow.AddSeconds(-1);
                e.Tick(null); Expect(e.Outputs.ActiveCount == 1);
                item.MinVisibleUntilUtc = DateTime.UtcNow.AddSeconds(-1);
                e.Tick(null); Expect(e.Outputs.ActiveCount == 0);
                e.Tick(null); Expect(e.Outputs.ActiveCount == 0);
                ((Dictionary<string,DateTime>)Field("_cooldowns").GetValue(e))["a"] = DateTime.MinValue;
                e.Tick(null); Expect(e.Outputs.ActiveCount == 1);
            });
            Check("constant token across clearance", () => {
                var a = Row("a"); a.MsgCxAction = MessageCancelAction.UntilStateChange;
                var e = Load(a); e.Tick(null); e.OnMsgCxPressed();
                host.Flags = 0; e.Tick(null); host.Flags = 32; e.Tick(null);
                Expect(e.Outputs.ActiveCount == 0);
                e.ResetSession(); e.Tick(null); Expect(e.Outputs.ActiveCount == 1);
            }, true);
            Check("null token immediate repeat", () => {
                var a = Row("a","Eval_FlagYellowLocal"); a.MsgCxAction = MessageCancelAction.UntilStateChange;
                host.Flags = 8; var e = Load(a); e.Tick(null); e.OnMsgCxPressed();
                Expect(e.Outputs.ActiveCount == 0); e.Tick(null); Expect(e.Outputs.ActiveCount == 1);
            }, true);
            Check("settings/reload", () => {
                var a = Row("a"); var e = Load(a); a.EnableOnMsgDash = false;
                MessageDefinitionStore.SaveAll(new List<MessageDefinition>{a});
                e.Tick(null); Expect(e.Outputs.ActiveMsgIdMsg == "a");
                e = new MessageEngine(host,plugin); e.Tick(null);
                Expect(e.Outputs.ActiveMsgIdMsg == "" && e.Outputs.ActiveMsgIdLala == "a");
            });
            Check("replay jump/reset position", () => {
                var e = Load(Row("pos","Eval_DriverClassPosition"));
                host.Position = 8; e.Tick(null); Expect(e.Outputs.ActiveCount == 0);
                e.ResetSession(); host.Position = 2; e.Tick(null); Expect(e.Outputs.ActiveCount == 1);
            }, true);
            Check("reset diagnostics/press", () => {
                var e = Load(Row("a","unknown")); e.Tick(null);
                Expect(e.Outputs.MissingEvaluatorsCsv == "unknown|a" && e.Outputs.ActiveCount == 0);
                e.OnMsgCxPressed(); e.ResetSession(); e.OnMsgCxPressed(); e.Tick(null);
                Expect(e.Outputs.ClearAllPulse && e.Outputs.MissingEvaluatorsCsv == "");
            }, true);
            Check("duplicate and local warning coverage", () => {
                Quarantine(Row("A"), Row("a"));
                host.Flags = 8;
                var yellow = Row("flag.yellow.local", "Eval_FlagYellowLocal");
                var engine = Load(yellow, Row("FLAG.YELLOW.LOCAL"), Row("blue"));
                Expect(engine.StartupNotice.Contains("local yellow"));
                engine.Tick(null);
                Expect(engine.Outputs.ActiveMsgIdMsg == "" && engine.Outputs.ActiveMsgIdLala == "");
                host.Flags = 32;
                engine.Tick(null);
                Expect(engine.Outputs.ActiveMsgIdMsg == "blue" && engine.Outputs.ActiveMsgIdLala == "blue");
                host.Flags = 8;
                engine = Load(yellow, Row("blue"));
                Expect(!engine.StartupNotice.Contains("local yellow"));
                engine.Tick(null);
                Expect(engine.Outputs.ActiveMsgIdMsg == yellow.MsgId && engine.Outputs.ActiveMsgIdLala == yellow.MsgId);
            });
            Check("null id", () => Quarantine(Row(null)));
            Check("null row", () => Quarantine((MessageDefinition)null));
            Check("malformed fallback", () => {
                File.WriteAllText(file,"{");
                Expect(MessageDefinitionStore.LoadOrCreateDefault().Count == 28);
                Expect(File.ReadAllText(file) == "{");
            });
            File.WriteAllText(file, defaults);
            return failures == 0 ? 0 : 1;
        }
    }
}
