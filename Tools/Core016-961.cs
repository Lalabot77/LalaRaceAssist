using System;
using System.IO;
using System.Linq;
using LaunchPlugin;
using LaunchPlugin.Messaging;

internal static partial class Fixture
{
    const string Name = "Messages.json";
    const string Good = "{\"MsgId\":\"good\",\"Priority\":\"High\",\"EvaluatorId\":\"missing_eval\",\"MinOnTimeMS\":11}";
    const string Mixed = "[null,{}, {\"MsgId\":null},{\"MsgId\":\"  \"},{\"MsgId\":1}," +
        "{\"MsgId\":\"test\"},{\"MsgId\":\"TEST\",\"Priority\":\"invalid\"}," +
        "{\"MsgId\":\"bad\",\"Priority\":90,\"Priority\":50},{\"MsgId\":\"bad2\",\"ActiveUntil\":123}," +
        "{\"MsgId\":\"flag.yellow.local\"},{\"MsgId\":\"FLAG.YELLOW.LOCAL\"}," +
        "{\"MsgId\":\"rejoin.threat_high\"}," + Good + ",{\"msgID\":\"last\"}]";

    static LalaLaunch Start()
    {
        var owner = new LalaLaunch();
        var engine = new MessageEngine(null, owner);
        typeof(LalaLaunch).GetField("_msgV1Engine", Private).SetValue(owner, engine);
        return owner;
    }

    static void CheckStatus()
    {
        Fresh(Sample);
        var owner = Start();
        Check(owner.MessagingNotice == "" && (string)Call(owner, "ResolvePluginStatusText") != "MESSAGING DEGRADED",
            "sample coverage");
        var rows = MessageDefinitionStore.LoadOrCreateDefault();
        var yellow = rows.Single(r => r.MsgId == "flag.yellow.local");
        var collision = yellow.Clone();
        collision.MsgId = "FLAG.YELLOW.LOCAL";
        rows.Add(collision);
        MessageDefinitionStore.SaveAll(rows);
        var before = Digest(path);
        owner = Start();
        Check(owner.MessagingNotice.Contains("local yellow") && !owner.MessagingNotice.Contains("stock") &&
            !owner.MessagingNotice.Contains("safety car") && !owner.MessagingNotice.Contains("full-course yellow"),
            "specific local-yellow gap, no substitution");
        Check((string)Call(owner, "ResolvePluginStatusText") == "MESSAGING DEGRADED" &&
            Call(owner, "ResolvePluginStatusLineText").ToString().Contains("MESSAGING DEGRADED"), "ready withheld");
        Check(MessageDefinitionStore.LoadOrCreateDefault().Count == 24 && Digest(path) == before, "independent alerts kept");
        rows.Remove(collision);
        foreach (var id in new[]{"flag.yellow.local","flag.yellow.fcy","flag.safetycar"})
        {
            var row = rows.Single(r => r.MsgId == id);
            var original = row.EvaluatorId;
            row.EvaluatorId = "unregistered";
            MessageDefinitionStore.SaveAll(rows);
            Check(Start().MessagingNotice.Contains("unavailable"), "placeholder cannot supply " + id);
            row.EvaluatorId = original;
        }
        yellow.EnableOnLalaDash = yellow.EnableOnMsgDash = false;
        MessageDefinitionStore.SaveAll(rows);
        Check(Start().MessagingNotice.Contains("local yellow"), "no enabled lane");
        yellow.EnableOnMsgDash = true;
        MessageDefinitionStore.SaveAll(rows);
        Check(Start().MessagingNotice == "", "one configured lane is enough");
        File.WriteAllText(path, "{");
        owner = Start();
        Check(owner.MessagingNotice.Contains("stock") && !owner.MessagingNotice.Contains("unavailable") &&
            File.ReadAllText(path) == "{", "whole-document fallback visible");
        Check((string)Call(owner, "ResolvePluginStatusText") == "MESSAGING DEGRADED", "fallback cannot say ready");
        bool refused = false;
        try { MessageDefinitionStore.SaveAll(MessageDefinitionStore.LoadOrCreateDefault()); }
        catch (InvalidDataException) { refused = true; }
        catch (Newtonsoft.Json.JsonException) { refused = true; }
        Check(refused && File.ReadAllText(path) == "{", "explicit save cannot replace unreadable original");
        foreach (var empty in new[]{"[]", "[{\"MsgId\":\"rejoin.threat_high\"}]", "[{}]"})
        {
            File.WriteAllText(path, empty);
            Check(MessageDefinitionStore.LoadOrCreateDefault().Count == 0 && Start().MessagingNotice.Contains("local yellow") &&
                File.ReadAllText(path) == empty, "readable zero survivors stay empty");
        }
        File.WriteAllText(path, Sample);
        Check(Start().MessagingNotice == "", "restart after repair");
    }

    static void Run()
    {
        CheckStatus();
        Fresh();
        var rows = MessageDefinitionStore.LoadOrCreateDefault();
        Check(rows.Count == 28 && File.Exists(path), "first run");
        var initial = Digest(path);
        Check(MessageDefinitionStore.LoadOrCreateDefault().Count == 28 && initial == Digest(path), "built-ins restart");
        Fresh(Sample);
        Check(MessageDefinitionStore.LoadOrCreateDefault().Count == 25, "repository sample");
        foreach (var json in new[] { Mixed, "{\"SchemaVersion\":1,\"Messages\":" + Mixed + "}" })
        {
            Fresh(json);
            var before = Digest(path);
            for (int restart = 0; restart < 2; restart++)
            {
                var engine = new MessageEngine(null, null);
                Check(engine.Outputs.MissingEvaluatorsCsv == "missing_eval|good", "placeholder");
                rows = MessageDefinitionStore.LoadOrCreateDefault();
                Check(rows.Select(x => x.MsgId).SequenceEqual(new[] { "good", "last" }) &&
                    rows[0].Priority == MessagePriority.High && rows[0].MinOnTimeMS == 11, "survivor semantics");
                Check(Digest(path) == before && Directory.GetFiles(Path.GetDirectoryName(path)).Length == 1, "source unchanged");
            }
        }
        foreach (var invalid in new[] { "{}", "null", "{", "{\"SchemaVersion\":2,\"Messages\":[]}",
            "{\"Messages\":[],\"messages\":[]}", "[] trailing", "{\"Messages\":null}" })
        {
            Fresh(invalid);
            Check(MessageDefinitionStore.LoadOrCreateDefault().Count == 28 && File.ReadAllText(path) == invalid, "fallback " + invalid);
        }
        Fresh("[" + Good + "," + Good + "]");
        var empty = new MessageEngine(null, null);
        empty.Tick(null);
        empty.OnMsgCxPressed();
        Check(empty.Outputs.ActiveCount == 0 && MessageDefinitionStore.LoadOrCreateDefault().Count == 0, "no silent override");
        Fresh(Mixed);
        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
            Check(MessageDefinitionStore.LoadOrCreateDefault().Count == 28, "sharing failure");
        Check(File.ReadAllText(path) == Mixed && MessageDefinitionStore.LoadOrCreateDefault().Count == 2, "after sharing failure");
        Fresh();
        var legacy = PluginStorage.GetCommonFilePath("LalaLaunch.Messages.json");
        File.WriteAllText(legacy, Mixed);
        Check(MessageDefinitionStore.LoadOrCreateDefault().Count == 2 && !File.Exists(path), "no partial migration");
        File.WriteAllText(legacy, Sample);
        Check(MessageDefinitionStore.LoadOrCreateDefault().Count == 25 && Digest(legacy) == Digest(path), "legacy migration");
        Fresh();
        File.WriteAllText(path + ".tmp", Sample);
        Check(MessageDefinitionStore.LoadOrCreateDefault().Count == 28 && !File.Exists(path), "interrupted creation");
    }
}
