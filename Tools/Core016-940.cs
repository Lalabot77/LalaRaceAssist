using System;
using System.IO;
using System.Linq;
using LaunchPlugin;

internal static partial class Fixture
{
    const string Name = "CarProfiles.json";
    const string Valid = "[{\"ProfileName\":\"Car\",\"TrackStats\":{\"B\":{\"DryConditionsLocked\":true,\"AvgFuelPerLapDry\":3.25}}}]";
    static ProfilesManagerViewModel Load()
    {
        var ctor = typeof(ProfilesManagerViewModel).GetConstructors().Single();
        var vm = (ProfilesManagerViewModel)ctor.Invoke(new object[ctor.GetParameters().Length]);
        vm.CarProfiles.CollectionChanged += (_, e) => vm.SaveProfiles();
        vm.LoadProfiles();
        return vm;
    }

    static void CheckResults()
    {
        Fresh(Valid);
        var vm = Load();
        var owner = new LalaLaunch();
        var planner = (FuelCalcs)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(FuelCalcs));
        typeof(FuelCalcs).GetField("_plugin", Private).SetValue(planner, owner);
        typeof(LalaLaunch).GetProperty("ProfilesViewModel").SetValue(owner, vm);
        void Bind() => typeof(LalaLaunch).GetField("_activeProfile", Private).SetValue(owner, vm.GetProfileForCar("Car"));
        Bind();
        Check(owner.SaveRefuelRateToActiveProfile(3.15) && Load().GetProfileForCar("Car").RefuelRate == 3.15,
            "refuel persisted");
        Check((bool)Call(planner, "TrySavePlannerProfile", owner.ActiveProfile), "verified unchanged save");
        var original = Digest(path);
        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            Check(!owner.SaveRefuelRateToActiveProfile(3.31), "denied replacement");
        Check(!owner.SaveRefuelRateToActiveProfile(3.32) && owner.ActiveProfile.RefuelRate == 3.32,
            "blocked refuel stays in memory");
        Check(vm.ProfileSaveWarning.Contains("CarProfiles.json"), "visible repair guidance");
        Check(!(bool)Call(planner, "TrySavePlannerProfile", owner.ActiveProfile) && planner.IsPlannerDirty,
            "planner failure keeps pending edits");
        typeof(LalaLaunch).GetField("_isActiveProfileDirty", Private).SetValue(owner, true);
        Call(owner, "SaveActiveProfile");
        Check(owner.IsActiveProfileDirty, "active profile unsaved");
        Check(Call(owner, "SaveTireChangeTimeToActiveProfile", 18.5, 0d).ToString() == "InMemoryOnly",
            "tyre result distinguishes memory");
        Check(original == Digest(path), "no blocked write");
        vm.LoadProfiles();
        Bind();
        Check(vm.ProfileSaveWarning == "" && owner.ActiveProfile.RefuelRate == 3.15, "validated recovery");
        owner.ActiveProfile.RefuelRate = 3.45;
        Call(owner, "SaveActiveProfile");
        Check(!owner.IsActiveProfileDirty && Load().GetProfileForCar("Car").RefuelRate == 3.45, "confirmed active save");
        owner.ActiveProfile.RefuelRateLocked = true;
        Check(!owner.SaveRefuelRateToActiveProfile(3.7) && owner.ActiveProfile.RefuelRate == 3.45, "lock retained");
        Check((bool)Call(planner, "TrySavePlannerProfile", owner.ActiveProfile) &&
            Load().GetProfileForCar("Car").RefuelRateLocked, "planner success verified on disk");
        Check(!(bool)Call(planner, "TrySavePlannerProfile", new CarProfile()), "detached target cannot be saved");
        owner.ActiveProfile.RefuelRateLocked = false;
        File.WriteAllText(path, "{");
        vm.LoadProfiles();
        Check(!owner.SaveRefuelRateToActiveProfile(3.8) && File.ReadAllText(path) == "{", "failed reload");
    }

    static void Run()
    {
        CheckResults();
        Fresh(Sample);
        var sample = Load();
        Check(sample.CarProfiles.Count > 1 && (bool)sample.GetType().GetField("_profileWritable", Private).GetValue(sample), "repository profiles");
        Fresh();
        var vm = Load();
        Check(File.Exists(path) && vm.CarProfiles.Count == 1, "seed");
        var first = Digest(path);
        vm.CarProfiles.First().RefuelRate = 8;
        vm.SaveProfiles();
        Check(Digest(Directory.GetFiles(Path.GetDirectoryName(path), "*.bak").Single()) == first, "previous generation");
        foreach (var json in new[] { Valid.TrimEnd(']'), "null", "", "{}", "[null]", "[{\"ProfileName\":null}]",
            "{\"SchemaVersion\":3,\"Profiles\":[]}", "[{\"TrackStats\":{\"B\":null}}]", "[{\"Foreign\":1}]" })
        {
            Fresh(json);
            var before = Digest(path);
            vm = Load();
            vm.CarProfiles.First().RefuelRate = 9;
            vm.SaveProfiles();
            Load().SaveProfiles();
            Check(before == Digest(path) && Directory.GetFiles(Path.GetDirectoryName(path)).Length == 1, "protected " + json);
        }
        Fresh(Valid);
        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None)) vm = Load();
        vm.SaveProfiles();
        Check(File.ReadAllText(path) == Valid, "sharing failure");
        vm.LoadProfiles();
        vm.SaveProfiles();
        var b = Load().GetProfileForCar("Car").TrackStats["B"];
        Check(b.DryConditionsLocked && b.AvgFuelPerLapDry == 3.25 && File.ReadAllText(path).Contains("SchemaVersion"), "locked B");
        File.WriteAllText(path, "external");
        vm.SaveProfiles();
        Check(File.ReadAllText(path) == "external", "external edit");
        Fresh();
        var legacy = PluginStorage.GetCommonFilePath("LalaLaunch_CarProfiles.json");
        File.WriteAllText(legacy, Valid);
        Load();
        Check(File.Exists(path) && File.ReadAllText(legacy) == Valid, "migration");
        var old = Digest(path);
        vm = Load();
        vm.CarProfiles.First().RefuelRate = 7;
        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read)) vm.SaveProfiles();
        Check(Digest(path) == old, "replacement denied");
        Fresh();
        File.WriteAllText(path + ".tmp", Valid);
        Load().SaveProfiles();
        Check(!File.Exists(path), "interrupted creation");
    }
}
