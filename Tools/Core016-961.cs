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

    static void Run()
    {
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
        foreach (var invalid in new[] { "{}", "null", "[]", "{", "{\"SchemaVersion\":2,\"Messages\":[]}",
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
