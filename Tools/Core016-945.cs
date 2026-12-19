using System;
using System.IO;
using LaunchPlugin;

internal static partial class Fixture
{
    const string Name = "TrackMarkers.json";
    const string Valid = "{\"A\":{\"Locked\":false},\"B\":{\"PitEntryTrkPct\":0.86,\"Locked\":true}}";
    static void Edge(PitEngine pit, double pct = .8, double length = 4000, bool entry = true) =>
        Call(pit, "UpdateTrackMarkers", "A", pct, length, entry, !entry, false, 60d);
    static void Attempt(PitEngine pit)
    {
        pit.ResetTrackMarkersForKey("A");
        pit.SetTrackMarkersLock("B", false);
        Edge(pit);
        Edge(pit, .1, 4030, false);
    }
    static bool LockedB(PitEngine pit) =>
        pit.TryGetStoredTrackMarkers("B", out var b, out _, out _, out var locked) && locked && b == .86;

    static void Run()
    {
        Fresh(Sample);
        var pit = new PitEngine();
        Check((bool)typeof(PitEngine).GetField("_markerWritable", Private).GetValue(pit), "sample markers");
        Fresh();
        pit = new PitEngine();
        Check(File.ReadAllText(path).Contains("daytona"), "seed");
        foreach (var json in new[] { Valid.Substring(0, Valid.Length - 1), "null", "", "[]", "{\"A\":null}",
            "{\"A\":{},\"a\":{}}", "{\"A\":{},\"A\":{}}", "{\"A\":{\"Foreign\":1}}", "{\"A\":{\"PitExitTrkPct\":2}}" })
        {
            Fresh(json);
            var before = Digest(path);
            pit = new PitEngine();
            Attempt(pit);
            Attempt(new PitEngine());
            Check(before == Digest(path) && Directory.GetFiles(Path.GetDirectoryName(path)).Length == 1 &&
                !pit.TryDequeueTrackMarkerTrigger(out _), "protected " + json);
        }
        Fresh(Valid);
        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None)) pit = new PitEngine();
        Attempt(pit);
        Check(File.ReadAllText(path) == Valid, "sharing denial");
        pit.ReloadTrackMarkerStore();
        pit.SetTrackMarkersLock("A", true);
        Edge(pit);
        Edge(pit, .1, 4020, false);
        Check(pit.TryGetStoredTrackMarkers("A", out var a, out var exit, out _, out var locked) &&
            a == .8 && exit == .1 && locked, "locked missing edges at threshold");
        File.WriteAllText(path, "broken");
        pit.ReloadTrackMarkerStore();
        Attempt(pit);
        Check(LockedB(pit) && pit.TryDequeueTrackMarkerTrigger(out _) && File.ReadAllText(path) == "broken", "warm failure");
        File.WriteAllText(path, Valid);
        pit.ReloadTrackMarkerStore();
        pit.ResetTrackMarkersForKey("A");
        Check(LockedB(new PitEngine()) && File.ReadAllText(path + ".previous.bak") == Valid, "repair, reset A");
        pit.SetTrackMarkersLock("A", true);
        Edge(pit);
        Edge(pit, .9, 4021);
        Check(pit.TryGetStoredTrackMarkers("A", out a, out _, out _, out locked) && !locked && a == .9, "length refresh");
        var old = Digest(path);
        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read)) pit.SetTrackMarkersLock("B", false);
        Check(Digest(path) == old && LockedB(pit), "failed replace");
        Fresh();
        var legacy = PluginStorage.GetPluginFilePath("LalaPlugin.TrackMarkers.json");
        File.WriteAllText(legacy, Valid);
        Check(LockedB(new PitEngine()) && File.Exists(path) && File.ReadAllText(legacy) == Valid, "migration");
        Fresh("{}");
        pit = new PitEngine();
        pit.ResetTrackMarkersForKey("unknown");
        Check(File.ReadAllText(path) == "{}", "valid empty and unknown track");
        File.WriteAllText(path, Valid);
        pit.ResetTrackMarkersForKey("A");
        Check(File.ReadAllText(path) == Valid, "external edit");
        Fresh();
        File.WriteAllText(path + ".tmp", Valid);
        Attempt(new PitEngine());
        Check(!File.Exists(path), "interrupted creation");
    }
}
