using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using LaunchPlugin;

internal static partial class Fixture
{
    const string Name = "GlobalSettings.json";
    const string Valid = "{\"FuelSimulatorExpanded\":true,\"EnableSoftDebug\":true}";
    static LalaLaunch Load()
    {
        var owner = new LalaLaunch();
        typeof(LalaLaunch).GetProperty("Settings").SetValue(owner, Call(owner, "LoadSettings"));
        var ctor = typeof(ProfilesManagerViewModel).GetConstructors().Single();
        var profiles = (ProfilesManagerViewModel)ctor.Invoke(new object[ctor.GetParameters().Length]);
        profiles.LoadProfiles();
        typeof(LalaLaunch).GetProperty("ProfilesViewModel").SetValue(owner, profiles);
        return owner;
    }

    static void Run()
    {
        Fresh(Sample);
        var owner = Load();
        Check((bool)typeof(LalaLaunch).GetField("_settingsWritable", Private).GetValue(owner), "sample settings");
        Fresh();
        owner = Load();
        Check(File.Exists(path) && !owner.Settings.FuelSimulatorExpanded, "first run");
        foreach (var json in new[] { Valid.TrimEnd('}'), "null", "[]", "", "{\"Friends\":[null]}",
            "{\"SchemaVersion\":3}", "{\"SchemaVersion\":2,\"schemaversion\":2}", "{\"Foreign\":1}" })
        {
            Fresh(json);
            var before = Digest(path);
            owner = Load();
            Call(owner, "ScheduleCustomMessageSaveDebounce");
            Call(owner, "TryFlushPendingCustomMessageSaveDebounce", true);
            owner.Settings.FuelSimulatorExpanded = true;
            Call(owner, "SaveSettings");
            owner.End(null);
            Load().End(null);
            Check(before == Digest(path) && Directory.GetFiles(Path.GetDirectoryName(path), Name + ".*").All(p => p == path), "protected " + json);
        }
        Fresh(Valid);
        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None)) owner = Load();
        owner.End(null);
        Check(File.ReadAllText(path) == Valid, "temporary failure");
        owner = Load();
        Check(owner.Settings.FuelSimulatorExpanded && owner.Settings.EnableSoftDebug == owner.HardDebugEnabledForUi, "debug");
        owner.Settings.FuelSimulatorExpanded = false;
        Call(owner, "ScheduleCustomMessageSaveDebounce");
        Check(!(bool)Call(owner, "TryFlushPendingCustomMessageSaveDebounce", false), "before due");
        typeof(LalaLaunch).GetField("_customMessageSaveDueUtc", Private).SetValue(owner, DateTime.UtcNow);
        Check((bool)Call(owner, "TryFlushPendingCustomMessageSaveDebounce", false), "at due");
        Check(!Load().Settings.FuelSimulatorExpanded && File.ReadAllText(path + ".previous.bak") == Valid, "flush");
        owner.Settings.FuelSimulatorExpanded = true;
        Parallel.Invoke(() => Call(owner, "SaveSettings"), () => Call(owner, "SaveSettings"));
        Check(Load().Settings.FuelSimulatorExpanded, "parallel saves");
        owner.Settings.FuelSimulatorExpanded = false;
        Call(owner, "ScheduleCustomMessageSaveDebounce");
        owner.End(null);
        Check(!Load().Settings.FuelSimulatorExpanded, "forced shutdown");
        File.WriteAllText(path, "external");
        owner.End(null);
        Check(File.ReadAllText(path) == "external", "external edit");
        Fresh("{}");
        owner = Load();
        var profiles = PluginStorage.GetPluginFilePath("CarProfiles.json");
        var old = Digest(profiles);
        owner.ProfilesViewModel.CarProfiles.First().RefuelRate = 9;
        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read)) owner.End(null);
        Check(File.ReadAllText(path) == "{}" && Digest(profiles) != old, "End isolates write failures");
        Fresh();
        var legacy = PluginStorage.GetCommonFilePath("LalaLaunch.GlobalSettings_V2.json");
        File.WriteAllText(legacy, Valid);
        Check(Load().Settings.FuelSimulatorExpanded && File.Exists(path) && File.ReadAllText(legacy) == Valid, "migration");
        Fresh();
        File.WriteAllText(path + ".tmp", Valid);
        Load().End(null);
        Check(!File.Exists(path), "interrupted creation");
    }
}
