using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;

namespace LaunchPlugin
{
    /// <summary>
    /// Presentation-only names keyed by the native numeric CarClassID.
    /// </summary>
    internal static class NativeClassNameCatalogue
    {
        private const string UserFileName = "NativeClassNames.json";
        private const string ResourceName = "LaunchPlugin.Resources.NativeClassNames.json";
        private static readonly object Gate = new object();
        private static Dictionary<int, string> _defaults = new Dictionary<int, string>();
        private static Dictionary<int, string> _diskEntries = new Dictionary<int, string>();
        private static Dictionary<int, string> _effective = new Dictionary<int, string>();
        private static Dictionary<int, string> _pendingLearned = new Dictionary<int, string>();
        private static string _path;
        private static bool _initialized;
        private static bool _persistenceBlocked;
        private static bool _saveRequested;
        private static bool _saveWorkerRunning;
        private static bool _warningLogged;

        public static void Initialize()
        {
            lock (Gate)
            {
                if (_initialized)
                    return;

                _defaults = LoadBundledDefaults();
                _effective = new Dictionary<int, string>(_defaults);
                try
                {
                    _path = PluginStorage.GetPluginFilePath(UserFileName);
                    if (!File.Exists(_path))
                    {
                        // Treat bundled values as the baseline if first-run file creation is unavailable.
                        _diskEntries = new Dictionary<int, string>(_defaults);
                        TryCreateInitialFile(_path, _defaults);
                    }

                    if (File.Exists(_path))
                    {
                        if (TryReadFile(_path, out Dictionary<int, string> userEntries))
                        {
                            _diskEntries = userEntries;
                            MergeInto(_effective, userEntries);
                        }
                        else
                        {
                            _persistenceBlocked = true;
                            WarnOnce("User class-name JSON is malformed; keeping the original file and using bundled defaults.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    WarnOnce("Class-name catalogue initialization failed; bundled defaults remain active (" + ex.Message + ").");
                }

                _initialized = true;
            }
        }

        public static string Resolve(int classId)
        {
            EnsureInitialized();
            if (classId <= 0)
                return string.Empty;

            lock (Gate)
            {
                return _effective.TryGetValue(classId, out string label) ? label : string.Empty;
            }
        }

        public static bool IsValidLabel(string value, out string label)
        {
            label = (value ?? string.Empty).Trim();
            if (label.Length < 1 || label.Length > 6)
                return false;

            return !label.All(char.IsDigit);
        }

        /// <summary>Called only after Opponents has confirmed a repeated/corroborated native pair.</summary>
        public static void LearnConfirmed(int classId, string value)
        {
            EnsureInitialized();
            if (classId <= 0 || !IsValidLabel(value, out string label))
                return;

            lock (Gate)
            {
                if (_effective.TryGetValue(classId, out string current)
                    && string.Equals(current, label, StringComparison.Ordinal))
                {
                    return;
                }

                _effective[classId] = label;
                _pendingLearned[classId] = label;
                if (!_persistenceBlocked)
                    QueueSaveLocked();
            }
        }

        private static void EnsureInitialized()
        {
            if (!_initialized)
                Initialize();
        }

        private static Dictionary<int, string> LoadBundledDefaults()
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName))
            {
                if (stream == null)
                {
                    WarnOnce("Bundled class-name JSON resource is missing; catalogue starts empty.");
                    return new Dictionary<int, string>();
                }

                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    if (TryParse(reader.ReadToEnd(), out Dictionary<int, string> defaults))
                        return defaults;
                }
            }

            WarnOnce("Bundled class-name JSON resource could not be parsed; catalogue starts empty.");
            return new Dictionary<int, string>();
        }

        private static void TryCreateInitialFile(string path, Dictionary<int, string> defaults)
        {
            string folder = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(folder))
                Directory.CreateDirectory(folder);

            string temp = path + ".tmp";
            try
            {
                File.WriteAllText(temp, Serialize(defaults), new UTF8Encoding(false));
                try
                {
                    File.Move(temp, path); // Fails safely if a user file appeared meanwhile.
                }
                catch (IOException)
                {
                    if (File.Exists(temp)) File.Delete(temp);
                    if (!File.Exists(path)) throw;
                }
            }
            catch
            {
                try { if (File.Exists(temp)) File.Delete(temp); } catch { }
                throw;
            }
        }

        private static void QueueSaveLocked()
        {
            _saveRequested = true;
            if (_saveWorkerRunning)
                return;

            _saveWorkerRunning = true;
            ThreadPool.QueueUserWorkItem(_ => SaveWorker());
        }

        private static void SaveWorker()
        {
            while (true)
            {
                Dictionary<int, string> learned;
                Dictionary<int, string> baseline;
                string path;
                lock (Gate)
                {
                    if (!_saveRequested)
                    {
                        _saveWorkerRunning = false;
                        return;
                    }

                    _saveRequested = false;
                    learned = new Dictionary<int, string>(_pendingLearned);
                    baseline = new Dictionary<int, string>(_diskEntries);
                    path = _path;
                }

                try
                {
                    Dictionary<int, string> disk;
                    if (File.Exists(path))
                    {
                        if (!TryReadFile(path, out disk))
                        {
                            lock (Gate) _persistenceBlocked = true;
                            WarnOnce("User class-name JSON became malformed; keeping the original file and skipping persistence.");
                            continue;
                        }
                    }
                    else
                    {
                        disk = new Dictionary<int, string>(_defaults);
                    }

                    bool changed = false;
                    foreach (KeyValuePair<int, string> pair in learned)
                    {
                        bool diskHasValue = disk.TryGetValue(pair.Key, out string diskValue);
                        bool baselineHasValue = baseline.TryGetValue(pair.Key, out string previousValue);
                        bool wasEditedOnDisk = diskHasValue != baselineHasValue
                            || (diskHasValue && !string.Equals(diskValue, previousValue, StringComparison.Ordinal));
                        if (wasEditedOnDisk)
                            continue;

                        if (!disk.TryGetValue(pair.Key, out diskValue)
                            || !string.Equals(diskValue, pair.Value, StringComparison.Ordinal))
                        {
                            disk[pair.Key] = pair.Value;
                            changed = true;
                        }
                    }

                    if (changed)
                        WriteAtomically(path, disk);

                    lock (Gate)
                    {
                        _diskEntries = disk;
                        foreach (KeyValuePair<int, string> pair in learned)
                        {
                            if (_pendingLearned.TryGetValue(pair.Key, out string current)
                                && string.Equals(current, pair.Value, StringComparison.Ordinal))
                            {
                                _pendingLearned.Remove(pair.Key);
                            }
                        }

                        _effective = new Dictionary<int, string>(_defaults);
                        MergeInto(_effective, disk);
                        MergeInto(_effective, _pendingLearned);
                    }
                }
                catch (Exception ex)
                {
                    WarnOnce("Class-name catalogue could not be saved; existing JSON was preserved (" + ex.Message + ").");
                    lock (Gate)
                    {
                        _saveWorkerRunning = false;
                    }
                    return;
                }
            }
        }

        private static void WriteAtomically(string path, Dictionary<int, string> values)
        {
            string folder = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(folder))
                Directory.CreateDirectory(folder);

            string temp = path + ".tmp";
            try
            {
                File.WriteAllText(temp, Serialize(values), new UTF8Encoding(false));
                if (File.Exists(path))
                    File.Replace(temp, path, path + ".bak", true);
                else
                    File.Move(temp, path);
            }
            catch
            {
                try { if (File.Exists(temp)) File.Delete(temp); } catch { }
                throw;
            }
        }

        private static bool TryReadFile(string path, out Dictionary<int, string> values)
        {
            values = new Dictionary<int, string>();
            try
            {
                return TryParse(File.ReadAllText(path), out values);
            }
            catch
            {
                return false;
            }
        }

        private static bool TryParse(string json, out Dictionary<int, string> values)
        {
            values = new Dictionary<int, string>();
            try
            {
                JObject root = JObject.Parse(json);
                if (!(root["classes"] is JObject classes))
                    return false;

                foreach (JProperty property in classes.Properties())
                {
                    if (!int.TryParse(property.Name, NumberStyles.Integer, CultureInfo.InvariantCulture, out int classId)
                        || classId <= 0
                        || property.Value.Type != JTokenType.String
                        || !IsValidLabel((string)property.Value, out string label))
                    {
                        continue;
                    }

                    values[classId] = label;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string Serialize(Dictionary<int, string> values)
        {
            var classes = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (KeyValuePair<int, string> pair in values.OrderBy(p => p.Key))
                classes[pair.Key.ToString(CultureInfo.InvariantCulture)] = pair.Value;

            return JsonConvert.SerializeObject(new { classes }, Formatting.Indented);
        }

        private static void MergeInto(Dictionary<int, string> target, Dictionary<int, string> source)
        {
            foreach (KeyValuePair<int, string> pair in source)
                target[pair.Key] = pair.Value;
        }

        private static void WarnOnce(string message)
        {
            if (_warningLogged)
                return;

            _warningLogged = true;
            try { SimHub.Logging.Current.Warn("[LalaPlugin:ClassNames] " + message); } catch { }
        }
    }
}
