using System;
using System.Diagnostics;
using System.IO;
using System.Collections.Generic;

namespace SimHub
{
    static class Logging
    {
        public static readonly Logger Current = new Logger();
        internal class Logger
        {
            public readonly List<string> Warnings = new List<string>();
            public void Info(string ignored) { }
            public void Warn(string text) { Warnings.Add(text); }
        }
    }
}

partial class Snapshot
{
    readonly Options Settings = new Options();
    bool SoftDebugEnabled = true;
    bool IsVerboseDebugLoggingOn => false;
    void RequestDebugUiRefresh() { }
    Snapshot PluginManager => this;
    object GetPropertyValue(string name) => null;

    static int Main(string[] args)
    {
        try
        {
#if CANDIDATE
            if (args.Length == 2 && args[0] == "scale") new Snapshot().MeasureScale(int.Parse(args[1]));
            else
#endif
            if (args.Length > 0) new Snapshot().Measure(int.Parse(args[0]));
#if CANDIDATE
            else new Snapshot().Check();
#endif
            return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
    }

    // Each age gets a fresh 32-bit CLR. Stream the seed before counting one real append.
    void Measure(int age)
    {
        AppDomain.MonitoringIsEnabled = true;
        var rows = new List<Tuple<string, string, string, string>>();
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "age.csv");
        using (var seed = new StreamWriter(path))
        {
            seed.Write("SimHubProperty");
            for (int j = 0; j < age; j++) seed.Write(",2026-12-20_00-00-00-000");
            seed.WriteLine();
            string values = new string('x', age).Replace("x", ",123456");
            for (int i = 0; i < 2278; i++)
            {
                string key = "Car." + i.ToString("D4");
                rows.Add(Tuple.Create(key, key, "123456", "CarOppH2H"));
                seed.WriteLine(key + values);
            }
        }
        long size = new FileInfo(path).Length;
        var process = Process.GetCurrentProcess();
        GC.Collect();
        long start = AppDomain.CurrentDomain.MonitoringTotalAllocatedMemorySize;
        var watch = Stopwatch.StartNew();
        string result = "written";
        try { WriteSnapshotRollingWide(path, "2026-12-20_00-00-01-000", rows); }
#if BASELINE
        catch (OutOfMemoryException ex) { result = "OOM " + ex.StackTrace; }
#else
        catch (InvalidDataException) { result = "stopped"; }
#endif
        watch.Stop();
        long allocated = AppDomain.CurrentDomain.MonitoringTotalAllocatedMemorySize - start;
        process.Refresh();
        Console.WriteLine("age={0} bytes={1} ms={2} allocated={3} peakWS={4} peakCommit={5} {6}",
            age, size, watch.ElapsedMilliseconds, allocated, process.PeakWorkingSet64, process.PeakPagedMemorySize64, result);
        File.Delete(path);
    }

#if CANDIDATE
    // Keep the production merge and callback intact. Run.ps1 lifts only the isolated byte guard.
    void MeasureScale(int mib)
    {
        const int count = 2278;
        const int bytesPerAppend = 24 + 7 * count;
        const int emptySize = 16 + 10 * count;
        int target = mib * 1024 * 1024;
        int columns = (target - emptySize) / bytesPerAppend;
        int padding = target - emptySize - columns * bytesPerAppend;
        var root = ResolvePropertySnapshotPrimaryLogsFolder();
        Directory.CreateDirectory(root);
        string path = Path.Combine(root, "PropertySnapshot_Rolling.csv");
        Settings.PropertySnapshotRollingCombinedCsv = true;
        Settings.PropertySnapshotSelectAllGroups = false;
        Settings.PropertySnapshotGroupFuelStrategy = false;
        Settings.PropertySnapshotGroupCarOppH2H = true;
        AppDomain.MonitoringIsEnabled = true;
        using (var seed = new StreamWriter(path))
        {
            seed.Write("SimHubProperty");
            for (int j = 0; j < columns; j++) seed.Write(",2026-12-20_00-00-00-000");
            seed.WriteLine();
            string values = new string('x', columns).Replace("x", ",123456");
            for (int i = 0; i < count; i++)
            {
                string key = "Car." + i.ToString("D4");
                _attachedCoreGetters[key] = () => "123456";
                seed.Write(key);
                seed.Write(values);
                seed.WriteLine(new string('0', padding / count + (i < padding % count ? 1 : 0)));
            }
        }
        if (new FileInfo(path).Length != target) throw new Exception("Seed width");
        var process = Process.GetCurrentProcess();
        var watch = new Stopwatch();
        GC.Collect();
        for (int i = 0; i <= 20; i++)
        {
            long start = AppDomain.CurrentDomain.MonitoringTotalAllocatedMemorySize;
            int gen2 = GC.CollectionCount(2);
            watch.Restart();
            WritePropertySnapshotCsv(0, false, true, "auto-frequency", false);
            watch.Stop();
            long allocated = AppDomain.CurrentDomain.MonitoringTotalAllocatedMemorySize - start;
            process.Refresh();
            if (new FileInfo(path).Length != target + (i + 1) * bytesPerAppend) throw new Exception("Append width");
            Console.WriteLine(FormattableString.Invariant($"{mib},{i},{watch.Elapsed.TotalMilliseconds:F3},{allocated},{process.PeakWorkingSet64},{process.PeakPagedMemorySize64},{GC.CollectionCount(2)-gen2}"));
        }
        File.Delete(path);
    }

    int checks;

    void Expect(bool ok, string label)
    {
        if (!ok) throw new Exception(label);
        checks++;
    }

    void Check()
    {
        string root = ResolvePropertySnapshotPrimaryLogsFolder();
        string path = Path.Combine(root, "PropertySnapshot_Rolling.csv");
        string fallback = BuildFallbackPathFromPrimary(path);
        string shots = Path.Combine(root, "PropertySnapshots");
        var warnings = SimHub.Logging.Current.Warnings;
        string value = "a,\"b\"\r\né";
        _attachedCoreGetters["PitLite.LastSaved.Sec"] = () => value;
        _attachedCoreGetters["Pit.X"] = () => 0;
        _attachedCoreGetters["Car.X"] = () => throw new Exception("missing");
        _attachedCoreGetters["RE.Y"] = () => true;
        _attachedCoreGetters["ShiftAssist.X"] = () => 1;
        _attachedCoreGetters["MSG.X"] = () => 2;
        _attachedCoreGetters["LeagueClass.X"] = () => 3;
        _attachedCoreGetters["Fuel.X"] = () => 4;
        Settings.EnablePropertySnapshot = true;
        Settings.PropertySnapshotRollingCombinedCsv = true;
        Settings.PropertySnapshotIncludeChangedValues = true;
        Settings.PropertySnapshotSelectAllGroups = false;
        Settings.PropertySnapshotGroupCarOppH2H = Settings.PropertySnapshotGroupFuelStrategy =
            Settings.PropertySnapshotGroupLeagueClass = Settings.PropertySnapshotGroupMessageSystem =
            Settings.PropertySnapshotGroupPitPitExit = Settings.PropertySnapshotGroupShiftAssist = false;
        SoftDebugEnabled = false;
        StartPropertySnapshotRolling();
        _eventMarkerPressCount++;
        MaybeWritePropertySnapshot(0);
        MaybeWritePropertySnapshot(0);
        SoftDebugEnabled = true;
        MaybeWritePropertySnapshot(0);
        Expect(!Directory.Exists(root) && warnings.Count == 2, "disabled gate consumes marker once");
        void Marker(int session)
        {
            _eventMarkerPressCount++;
            MaybeWritePropertySnapshot(session);
        }
        string Shot(int session) => File.ReadAllText(Directory.GetFiles(shots, "*Sess" + session + ".00.csv")[0]);
        Marker(1);
        Expect(Shot(1).Contains("\"a,\"\"b\"\"\\né\",RawDebug,NA"), "manual quoting, group and first value");
        Expect(File.ReadAllLines(path)[1] == "PitLite.LastSaved.Sec,\"a,\"\"b\"\"\\né\"", "paused manual rolling");
        StartPropertySnapshotRolling();
        MaybeWritePropertySnapshot(1);
        Expect(Directory.GetFiles(shots).Length == 1 && File.ReadAllLines(path)[0].Split(',').Length == 2, "manual mode");
        Settings.PropertySnapshotSelectAllGroups = true;
        Settings.PropertySnapshotRollingMode = 1;
        Settings.PropertySnapshotRollingFrequencyHz = 20;
        value = "new";
        MaybeWritePropertySnapshot(2);
        MaybeWritePropertySnapshot(2);
        var lines = File.ReadAllLines(path);
        Expect(Settings.PropertySnapshotRollingFrequencyHz == 2 && lines.Length == 20 && lines[1] == "Car.X,,", "frequency clamp, missing and external");
        Expect(lines[0].Split(',').Length == 3 && Directory.GetFiles(shots).Length == 1, "frequency dedup, no one-shot");
        _propertySnapshotLastAutoCaptureUtc = DateTime.UtcNow.AddSeconds(-1);
        Marker(3);
        Expect(Shot(3).Contains("new,RawDebug,0") && Shot(3).Contains("Pit.X,Pit.X,0,PitPitExit,0"), "previous rolling and zero");
        Expect(File.ReadAllLines(path)[0].Split(',').Length == 5, "simultaneous marker and automatic");
        StopPropertySnapshotRolling();
        value = "changed";
        Marker(4);
        Expect(Shot(4).Contains("changed,RawDebug,1"), "change");
        Settings.PropertySnapshotSelectAllGroups = false;
        Settings.PropertySnapshotRollingMode = 2;
        StartPropertySnapshotRolling();
        MaybeWritePropertySnapshotPerLap(4, false, 1);
        MaybeWritePropertySnapshotPerLap(4, true, 0);
        MaybeWritePropertySnapshotPerLap(4, true, 1);
        MaybeWritePropertySnapshotPerLap(4, true, 1);
        MaybeWritePropertySnapshotPerLap(4, true, 2);
        lines = File.ReadAllLines(path);
        Expect(lines[0].Split(',').Length == 8 && Array.IndexOf(lines, "Pit.X,,0,0,0,0,,") > 0, "per-lap and old groups");
        Expect(!IsSnapshotStorageFailure(new OutOfMemoryException()) && !IsSnapshotStorageFailure(new InvalidDataException()), "no OOM/data retry");
        string primary = File.ReadAllText(path);
        int warned = warnings.Count;
        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            MaybeWritePropertySnapshotPerLap(4, true, 3);
            MaybeWritePropertySnapshotPerLap(4, true, 4);
            Expect(warnings.Count == warned + 1 && File.ReadAllLines(fallback)[0].Split(',').Length == 3, "replace failure fallback once");
            using (File.Open(fallback, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                MaybeWritePropertySnapshotPerLap(4, true, 5);
            Expect(!_propertySnapshotRollingActiveRuntime && warnings.Count == warned + 2, "both locked stop");
        }
        Expect(File.ReadAllText(path) == primary && Directory.GetFiles(root, "*.tmp").Length == 0, "atomic failure");
        Expect(PropertySnapshotNoticeForUi.Contains("failed"), "failure visible");
        string oldFallback = File.ReadAllText(fallback);
        ResetPropertySnapshotRollingCsv();
        string archived = Directory.GetFiles(root, "PropertySnapshot_Rolling_*.csv")[0];
        Expect(File.ReadAllText(archived) == primary &&
            File.ReadAllText(Path.Combine(Path.GetDirectoryName(fallback), Path.GetFileName(archived))) == oldFallback,
            "both archives retain all bytes");
        Expect(!File.Exists(path) && !File.Exists(fallback), "both reset");
        File.WriteAllText(path, "SnapshotUtc,old\r\n");
        StartPropertySnapshotRolling();
        MaybeWritePropertySnapshotPerLap(5, true, 1);
        Expect(File.ReadAllLines(path)[0].StartsWith("SimHubProperty,"), "legacy reset");
        Settings.PropertySnapshotRollingMode = 1;
        void StopAt(string seed)
        {
            File.WriteAllText(path, seed);
            StartPropertySnapshotRolling();
            int before = warnings.Count;
            for (int i = 0; i < 100; i++) MaybeWritePropertySnapshot(6);
            Expect(warnings.Count == before + 1 && ResolvePropertySnapshotRollingStatusText() == "READY", "stop and no retry");
            Expect(File.ReadAllText(path) == seed && !File.Exists(fallback) && Directory.GetFiles(root, "*.tmp").Length == 0, "preserve and no fallback");
        }
        StopAt("SimHubProperty,x\r\nZ,old\r\nB,old\r\n");
        StopAt("SimHubProperty,x\r\nZ,\"broken\r\n");
        StopAt(new string('x', RollingMaxBytes));
        StopAt("SimHubProperty,x\r\nZ," + new string('a', RollingMaxBytes - 30) + "\r\n");
        StopAt("SimHubProperty" + new string(',', RollingMaxColumns) + "\r\n");
        Marker(7);
        Expect(Shot(7).Contains("RawDebug"), "one-shot survives rolling limit");
        ResetPropertySnapshotRollingCsv();
        StartPropertySnapshotRolling();
        _attachedCoreGetters["Car.Debug.Fault"] = () => new Fault();
        MaybeWritePropertySnapshot(8);
        Expect(!_propertySnapshotRollingActiveRuntime && !File.Exists(fallback), "injected OOM contained");
        _attachedCoreGetters.Remove("Car.Debug.Fault");
        StartPropertySnapshotRolling();
        for (int i = 0; i < 1200; i++)
        {
            _propertySnapshotLastAutoCaptureUtc = DateTime.MinValue;
            MaybeWritePropertySnapshot(9);
        }
        Expect(File.ReadAllLines(path)[1].Split(',').Length == 1201, "extended automatic capture");
        var fallbackShot = BuildFallbackPathFromPrimary(Path.Combine(shots, "locked.csv"));
        string lockedShot = Path.Combine(shots, "locked.csv");
        using (File.Open(lockedShot, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            WriteSnapshotWithFallback(lockedShot, "test");
        Expect(File.ReadAllText(fallbackShot) == "test" && new FileInfo(lockedShot).Length == 0, "one-shot fallback keeps subfolder");

        string full = "SimHubProperty" + new string(',', RollingMaxColumns) + "\r\n";
        File.WriteAllText(fallback, full);
        StartPropertySnapshotRolling();
        using (File.Open(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            MaybeWritePropertySnapshot(10);
        Expect(!_propertySnapshotRollingActiveRuntime && File.ReadAllText(fallback) == full, "capped fallback stops");
        ResetPropertySnapshotRollingCsv();
        File.WriteAllText(path, "SimHubProperty" + new string(',', RollingMaxColumns - 1) + "\r\n");
        StartPropertySnapshotRolling();
        MaybeWritePropertySnapshot(11);
        Expect(File.ReadAllLines(path)[1].Split(',').Length == RollingMaxColumns + 1, "last legal column");
        _propertySnapshotLastAutoCaptureUtc = DateTime.MinValue;
        MaybeWritePropertySnapshot(12);
        Expect(!_propertySnapshotRollingActiveRuntime && !File.Exists(fallback), "next capture stops");
        Expect(PropertySnapshotNoticeForUi == RollingLimitMessage, "actionable limit");
        string capped = File.ReadAllText(path);
        File.WriteAllText(fallback, "keep");
        using (File.Open(fallback, FileMode.Open, FileAccess.Read, FileShare.Read))
            ResetPropertySnapshotRollingCsv();
        Expect(!_propertySnapshotRollingActiveRuntime && PropertySnapshotNoticeForUi.Contains("incomplete")
            && File.ReadAllText(fallback) == "keep", "partial reset identified");
        Expect(Array.Exists(Directory.GetFiles(root, "PropertySnapshot_Rolling_*.csv"), x => File.ReadAllText(x) == capped),
            "partial reset preserves capped history");
        ResetPropertySnapshotRollingCsv();
        Expect(PropertySnapshotNoticeForUi == null && !File.Exists(fallback), "retry completed");
        StartPropertySnapshotRolling();
        MaybeWritePropertySnapshot(13);
        Expect(File.ReadAllLines(path)[0].Split(',').Length == 2 && File.ReadAllText(archived) == primary,
            "fresh capture with evidence intact");
        File.WriteAllText(Path.Combine(root, "PropertySnapshot_Rolling_collision.csv"), "sentinel");
        try { ArchiveRollingCsv(path, "collision"); throw new Exception("overwrote archive"); }
        catch (IOException) { Expect(File.Exists(path) && File.ReadAllText(Path.Combine(root, "PropertySnapshot_Rolling_collision.csv")) == "sentinel", "collision"); }
        Console.WriteLine("PASS {0} snapshot checks, 1200 consecutive writes", checks);
    }

    class Fault
    {
        public override string ToString() => throw new OutOfMemoryException("injected");
    }
#endif
}
