using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace LaunchPlugin
{
    internal sealed class NativeClassNameEntry
    {
        public string LongName { get; set; }
        public string ShortName { get; set; }
        public bool ShortNameIsCustom { get; set; }
        public string GeneratedShortName { get; set; }

        public NativeClassNameEntry Clone()
        {
            return new NativeClassNameEntry
            {
                LongName = LongName ?? string.Empty,
                ShortName = ShortName ?? string.Empty,
                ShortNameIsCustom = ShortNameIsCustom,
                GeneratedShortName = GeneratedShortName ?? string.Empty
            };
        }
    }

    /// <summary>
    /// Presentation-only names keyed by the native numeric CarClassID.
    /// </summary>
    internal static class NativeClassNameCatalogue
    {
        private const string UserFileName = "NativeClassNames.json";
        private const string ResourceName = "LaunchPlugin.Resources.NativeClassNames.json";
        private static readonly object Gate = new object();
        private static readonly Regex ClassWordRegex = new Regex(
            @"(?<![\p{L}\p{N}_])Class(?![\p{L}\p{N}_])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
        private static readonly Regex WhitespaceRegex = new Regex(@"\s+", RegexOptions.CultureInvariant | RegexOptions.Compiled);
        // Temporary, transition-deduplicated diagnostics for the reported ID 100 case. Remove after runtime diagnosis.
        private const int ClassNameDiagnosticId = 100;
        private static readonly object DiagnosticGate = new object();
        private static readonly Dictionary<string, string> DiagnosticStates = new Dictionary<string, string>(StringComparer.Ordinal);
        private static int _diagnosticSequence;
        private static Dictionary<int, NativeClassNameEntry> _defaults = new Dictionary<int, NativeClassNameEntry>();
        private static Dictionary<int, NativeClassNameEntry> _diskEntries = new Dictionary<int, NativeClassNameEntry>();
        private static Dictionary<int, NativeClassNameEntry> _effective = new Dictionary<int, NativeClassNameEntry>();
        private static Dictionary<int, NativeClassNameEntry> _pendingLearned = new Dictionary<int, NativeClassNameEntry>();
        private static string _path;
        private static bool _initialized;
        private static bool _persistenceBlocked;
        private static string _persistenceBlockedReason = string.Empty;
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
                _effective = new Dictionary<int, NativeClassNameEntry>(_defaults);
                try
                {
                    _path = PluginStorage.GetPluginFilePath(UserFileName);
                    if (!File.Exists(_path))
                    {
                        // Treat bundled values as the baseline if first-run file creation is unavailable.
                        _diskEntries = new Dictionary<int, NativeClassNameEntry>(_defaults);
                        TryCreateInitialFile(_path, _defaults);
                    }

                    if (File.Exists(_path))
                    {
                        if (TryReadFile(_path, out Dictionary<int, NativeClassNameEntry> userEntries))
                        {
                            _diskEntries = userEntries;
                            MergeInto(_effective, userEntries);
                        }
                        else
                        {
                            _persistenceBlocked = true;
                            _persistenceBlockedReason = "initial-file-malformed";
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
            return ResolveShortName(classId);
        }

        public static string ResolveShortName(int classId)
        {
            return TryResolve(classId, out NativeClassNameEntry entry) ? entry.ShortName : string.Empty;
        }

        public static string ResolveLongName(int classId)
        {
            return TryResolve(classId, out NativeClassNameEntry entry) ? entry.LongName : string.Empty;
        }

        public static bool TryResolve(int classId, out NativeClassNameEntry entry)
        {
            entry = null;
            EnsureInitialized();
            if (classId <= 0)
                return false;

            lock (Gate)
            {
                if (!_effective.TryGetValue(classId, out NativeClassNameEntry found))
                    return false;
                entry = found.Clone();
                return true;
            }
        }

        public static bool IsValidLabel(string value, out string label)
        {
            label = (value ?? string.Empty).Trim();
            if (label.Length < 1)
                return false;

            return !label.All(char.IsDigit);
        }

        public static string GenerateShortName(string value)
        {
            string original = (value ?? string.Empty).Trim();
            if (original.Length == 0)
                return string.Empty;

            string generated = ClassWordRegex.Replace(original, string.Empty);
            generated = WhitespaceRegex.Replace(generated, " ").Trim();
            return generated.Length == 0 ? original : generated;
        }

        /// <summary>Called only after Opponents has confirmed a repeated/corroborated native pair.</summary>
        public static void LearnConfirmed(int classId, string longName, string generatedShortName)
        {
            EnsureInitialized();
            if (classId <= 0)
                return;

            if (!IsValidLabel(longName, out string normalizedLongName)
                || !IsValidLabel(generatedShortName, out string normalizedGeneratedShortName))
            {
                if (classId == ClassNameDiagnosticId)
                {
                    LogClass100Diagnostic("learn-rejected", "invalid:" + (longName ?? string.Empty),
                        "label rejected reason=invalid-label long=" + FormatClassNameDiagnosticValue(longName)
                            + " short=" + FormatClassNameDiagnosticValue(generatedShortName));
                }
                return;
            }

            lock (Gate)
            {
                _effective.TryGetValue(classId, out NativeClassNameEntry current);
                bool preserveCustomShort = current != null && IsCustomShortName(current);
                string shortName = preserveCustomShort ? current.ShortName : normalizedGeneratedShortName;
                var learned = new NativeClassNameEntry
                {
                    LongName = normalizedLongName,
                    ShortName = shortName,
                    ShortNameIsCustom = preserveCustomShort,
                    GeneratedShortName = normalizedGeneratedShortName
                };

                if (current != null && EntriesEqual(current, learned))
                {
                    if (classId == ClassNameDiagnosticId)
                    {
                        bool pending = _pendingLearned.TryGetValue(classId, out NativeClassNameEntry pendingEntry);
                        LogClass100Diagnostic("learn-decision", "same:" + shortName + ":" + pending + ":" + _persistenceBlocked + ":" + _saveWorkerRunning + ":" + _saveRequested,
                            "same-value no-op label=" + FormatClassNameDiagnosticValue(shortName)
                                + " pending=" + pending.ToString().ToLowerInvariant()
                                + " pendingLabel=" + FormatClassNameDiagnosticValue(pending ? pendingEntry.ShortName : string.Empty)
                                + " persistenceBlocked=" + _persistenceBlocked.ToString().ToLowerInvariant()
                                + " workerRunning=" + _saveWorkerRunning.ToString().ToLowerInvariant()
                                + " saveRequested=" + _saveRequested.ToString().ToLowerInvariant());
                    }
                    return;
                }

                string previousValue = current?.ShortName;
                bool hadEffectiveValue = current != null;
                _effective[classId] = learned;
                _pendingLearned[classId] = learned;
                if (classId == ClassNameDiagnosticId)
                {
                    LogClass100Diagnostic("learn-decision", "accepted:" + shortName + ":" + previousValue + ":" + _persistenceBlocked,
                        "mapping accepted label=" + FormatClassNameDiagnosticValue(shortName)
                            + " previous=" + FormatClassNameDiagnosticValue(hadEffectiveValue ? previousValue : string.Empty)
                            + " previousState=" + (hadEffectiveValue ? "different" : "absent")
                            + " persistenceBlocked=" + _persistenceBlocked.ToString().ToLowerInvariant());
                }
                if (!_persistenceBlocked)
                    QueueSaveLocked(classId, learned);
                else if (classId == ClassNameDiagnosticId)
                {
                    LogClass100Diagnostic("save-queue", "blocked:" + shortName,
                        "save not queued label=" + FormatClassNameDiagnosticValue(shortName)
                            + " reason=persistence-blocked cause=" + FormatClassNameDiagnosticValue(_persistenceBlockedReason)
                            + " path=" + FormatClassNameDiagnosticValue(_path));
                }
            }
        }

        private static void EnsureInitialized()
        {
            if (!_initialized)
                Initialize();
        }

        private static Dictionary<int, NativeClassNameEntry> LoadBundledDefaults()
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName))
            {
                if (stream == null)
                {
                    WarnOnce("Bundled class-name JSON resource is missing; catalogue starts empty.");
                    return new Dictionary<int, NativeClassNameEntry>();
                }

                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    if (TryParse(reader.ReadToEnd(), out Dictionary<int, NativeClassNameEntry> defaults))
                        return defaults;
                }
            }

            WarnOnce("Bundled class-name JSON resource could not be parsed; catalogue starts empty.");
            return new Dictionary<int, NativeClassNameEntry>();
        }

        private static void TryCreateInitialFile(string path, Dictionary<int, NativeClassNameEntry> defaults)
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

        private static void QueueSaveLocked(int classId, NativeClassNameEntry entry)
        {
            _saveRequested = true;
            if (_saveWorkerRunning)
            {
                if (_pendingLearned.TryGetValue(ClassNameDiagnosticId, out NativeClassNameEntry pendingEntry))
                {
                    LogClass100Diagnostic("save-queue", "coalesced:" + pendingEntry.ShortName,
                        "save request coalesced workerRunning=true label=" + FormatClassNameDiagnosticValue(pendingEntry.ShortName));
                }
                return;
            }

            _saveWorkerRunning = true;
            bool queued = ThreadPool.QueueUserWorkItem(_ => SaveWorker());
            if (classId == ClassNameDiagnosticId)
            {
                LogClass100Diagnostic("save-queue", "queued:" + entry.ShortName + ":" + queued,
                    "save worker queue result=" + queued.ToString().ToLowerInvariant()
                        + " label=" + FormatClassNameDiagnosticValue(entry.ShortName));
            }
        }

        private static void SaveWorker()
        {
            while (true)
            {
                Dictionary<int, NativeClassNameEntry> learned;
                Dictionary<int, NativeClassNameEntry> baseline;
                string path;
                lock (Gate)
                {
                    if (!_saveRequested)
                    {
                        _saveWorkerRunning = false;
                        return;
                    }

                    _saveRequested = false;
                    learned = new Dictionary<int, NativeClassNameEntry>(_pendingLearned);
                    baseline = new Dictionary<int, NativeClassNameEntry>(_diskEntries);
                    path = _path;
                }

                bool hasClass100 = learned.TryGetValue(ClassNameDiagnosticId, out NativeClassNameEntry class100Entry);
                string class100Label = hasClass100 ? class100Entry.ShortName : string.Empty;
                if (hasClass100)
                {
                    LogClass100Diagnostic("save-worker", "started:" + path + ":" + class100Label,
                        "worker started label=" + FormatClassNameDiagnosticValue(class100Label)
                            + " path=" + FormatClassNameDiagnosticValue(path));
                }

                try
                {
                    Dictionary<int, NativeClassNameEntry> disk;
                    if (File.Exists(path))
                    {
                        if (!TryReadFile(path, out disk))
                        {
                            if (hasClass100)
                            {
                                LogClass100Diagnostic("save-read", "failed:" + path + ":" + class100Label,
                                    "existing file malformed-or-unreadable label=" + FormatClassNameDiagnosticValue(class100Label)
                                        + " path=" + FormatClassNameDiagnosticValue(path));
                                LogClass100Diagnostic("persistence", "blocked:" + path + ":" + class100Label,
                                    "persistence blocked reason=malformed-or-unreadable label=" + FormatClassNameDiagnosticValue(class100Label)
                                        + " path=" + FormatClassNameDiagnosticValue(path));
                            }
                            lock (Gate)
                            {
                                _persistenceBlocked = true;
                                _persistenceBlockedReason = "save-file-malformed-or-unreadable";
                            }
                            WarnOnce("User class-name JSON became malformed; keeping the original file and skipping persistence.");
                            if (hasClass100)
                            {
                                LogClass100Diagnostic("retry-state", "persistence-blocked:" + path + ":" + class100Label,
                                    "pending mapping retained; persistence blocked label=" + FormatClassNameDiagnosticValue(class100Label)
                                        + " worker exits when no other save request is pending; same-value LearnConfirmed calls do not queue a retry");
                            }
                            continue;
                        }
                        if (hasClass100)
                        {
                            LogClass100Diagnostic("save-read", "success:" + path + ":" + class100Label,
                                "existing file read successfully label=" + FormatClassNameDiagnosticValue(class100Label)
                                    + " path=" + FormatClassNameDiagnosticValue(path));
                        }
                    }
                    else
                    {
                        disk = new Dictionary<int, NativeClassNameEntry>(_defaults);
                        if (hasClass100)
                        {
                            LogClass100Diagnostic("save-read", "missing:" + path + ":" + class100Label,
                                "existing file absent; using bundled baseline label=" + FormatClassNameDiagnosticValue(class100Label)
                                    + " path=" + FormatClassNameDiagnosticValue(path));
                        }
                    }

                    bool changed = false;
                    bool class100PreservedDiskEdit = false;
                    bool class100AlreadyMatches = false;
                    bool class100NeedsWrite = false;
                    foreach (KeyValuePair<int, NativeClassNameEntry> pair in learned)
                    {
                        bool diskHasValue = disk.TryGetValue(pair.Key, out NativeClassNameEntry diskValue);
                        bool baselineHasValue = baseline.TryGetValue(pair.Key, out NativeClassNameEntry previousValue);
                        bool wasEditedOnDisk = diskHasValue != baselineHasValue
                            || (diskHasValue && !EntriesEqual(diskValue, previousValue));
                        if (wasEditedOnDisk)
                        {
                            if (pair.Key == ClassNameDiagnosticId)
                            {
                                class100PreservedDiskEdit = true;
                                LogClass100Diagnostic("save-merge", "disk-edit-preserved:" + (diskHasValue ? diskValue.ShortName : "<missing>"),
                                    "disk edit preserved label=" + FormatClassNameDiagnosticValue(pair.Value.ShortName)
                                        + " diskValue=" + FormatClassNameDiagnosticValue(diskHasValue ? diskValue.ShortName : string.Empty)
                                        + " path=" + FormatClassNameDiagnosticValue(path));
                            }
                            continue;
                        }

                        if (!disk.TryGetValue(pair.Key, out diskValue)
                            || !EntriesEqual(diskValue, pair.Value))
                        {
                            disk[pair.Key] = pair.Value.Clone();
                            changed = true;
                            if (pair.Key == ClassNameDiagnosticId)
                                class100NeedsWrite = true;
                        }
                        else if (pair.Key == ClassNameDiagnosticId)
                        {
                            class100AlreadyMatches = true;
                        }
                    }

                    if (changed)
                    {
                        if (hasClass100)
                        {
                            LogClass100Diagnostic("save-write", "starting:" + path + ":" + class100Label,
                                "write required label=" + FormatClassNameDiagnosticValue(class100Label)
                                    + " path=" + FormatClassNameDiagnosticValue(path));
                        }
                        WriteAtomically(path, disk, class100NeedsWrite ? class100Label : null);
                    }
                    else if (hasClass100 && class100AlreadyMatches)
                    {
                        LogClass100Diagnostic("save-write", "not-required:" + path + ":" + class100Label,
                            "no write required; disk already matches label=" + FormatClassNameDiagnosticValue(class100Label)
                                + " path=" + FormatClassNameDiagnosticValue(path));
                    }

                    lock (Gate)
                    {
                        _diskEntries = disk;
                        foreach (KeyValuePair<int, NativeClassNameEntry> pair in learned)
                        {
                            if (_pendingLearned.TryGetValue(pair.Key, out NativeClassNameEntry current)
                                && EntriesEqual(current, pair.Value))
                            {
                                _pendingLearned.Remove(pair.Key);
                            }
                        }

                        _effective = new Dictionary<int, NativeClassNameEntry>(_defaults);
                        MergeInto(_effective, disk);
                        MergeInto(_effective, _pendingLearned);
                    }

                    if (hasClass100)
                    {
                        string outcome = class100PreservedDiskEdit ? "disk-edit-preserved" : (changed ? "written" : "already-present");
                        LogClass100Diagnostic("save-worker", "completed:" + path + ":" + class100Label + ":" + outcome,
                            "worker completed outcome=" + outcome + " label=" + FormatClassNameDiagnosticValue(class100Label)
                                + " path=" + FormatClassNameDiagnosticValue(path));
                    }
                }
                catch (Exception ex)
                {
                    if (hasClass100)
                    {
                        LogClass100Diagnostic("save-worker", "exception:" + path + ":" + class100Label + ":" + ex.GetType().FullName + ":" + ex.Message,
                            "worker exception label=" + FormatClassNameDiagnosticValue(class100Label)
                                + " path=" + FormatClassNameDiagnosticValue(path)
                                + " error=" + FormatClassNameDiagnosticValue(ex.Message));
                    }
                    WarnOnce("Class-name catalogue could not be saved; existing JSON was preserved (" + ex.Message + ").");
                    lock (Gate)
                    {
                        _saveWorkerRunning = false;
                    }
                    if (hasClass100)
                    {
                        lock (Gate)
                        {
                            bool pending = _pendingLearned.TryGetValue(ClassNameDiagnosticId, out NativeClassNameEntry pendingEntry);
                            LogClass100Diagnostic("retry-state", "worker-failed:" + pending + ":" + (pending ? pendingEntry.ShortName : string.Empty),
                                "after worker failure pending=" + pending.ToString().ToLowerInvariant()
                                    + " pendingLabel=" + FormatClassNameDiagnosticValue(pending ? pendingEntry.ShortName : string.Empty)
                                    + " workerRunning=false saveRequested=" + _saveRequested.ToString().ToLowerInvariant()
                                    + " persistenceBlocked=" + _persistenceBlocked.ToString().ToLowerInvariant()
                                    + "; same-value LearnConfirmed calls do not queue a retry");
                        }
                    }
                    return;
                }
            }
        }

        private static void WriteAtomically(string path, Dictionary<int, NativeClassNameEntry> values, string class100Label)
        {
            string folder = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(folder))
                Directory.CreateDirectory(folder);

            string temp = path + ".tmp";
            string operation = "temp-write";
            try
            {
                File.WriteAllText(temp, Serialize(values), new UTF8Encoding(false));
                if (class100Label != null)
                {
                    LogClass100Diagnostic("save-file-op", "temp-write-success:" + temp + ":" + class100Label,
                        "temporary file write succeeded label=" + FormatClassNameDiagnosticValue(class100Label)
                            + " tempPath=" + FormatClassNameDiagnosticValue(temp));
                }
                if (File.Exists(path))
                {
                    operation = "replace";
                    File.Replace(temp, path, path + ".bak", true);
                    if (class100Label != null)
                    {
                        LogClass100Diagnostic("save-file-op", "replace-success:" + path + ":" + class100Label,
                            "File.Replace succeeded label=" + FormatClassNameDiagnosticValue(class100Label)
                                + " path=" + FormatClassNameDiagnosticValue(path));
                    }
                }
                else
                {
                    operation = "move";
                    File.Move(temp, path);
                    if (class100Label != null)
                    {
                        LogClass100Diagnostic("save-file-op", "move-success:" + path + ":" + class100Label,
                            "File.Move succeeded label=" + FormatClassNameDiagnosticValue(class100Label)
                                + " path=" + FormatClassNameDiagnosticValue(path));
                    }
                }
            }
            catch
            {
                if (class100Label != null)
                {
                    LogClass100Diagnostic("save-file-op", "failed:" + operation + ":" + path,
                        operation + " failed label=" + FormatClassNameDiagnosticValue(class100Label)
                            + " path=" + FormatClassNameDiagnosticValue(path)
                            + " error=see-worker-exception");
                }
                try { if (File.Exists(temp)) File.Delete(temp); } catch { }
                throw;
            }
        }

        private static void LogClass100Diagnostic(string stage, string state, string message)
        {
            lock (DiagnosticGate)
            {
                if (DiagnosticStates.TryGetValue(stage, out string prior)
                    && string.Equals(prior, state, StringComparison.Ordinal))
                {
                    return;
                }
                DiagnosticStates[stage] = state;
            }

            int sequence = NextClassNameDiagnosticSequence();
            try
            {
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    try
                    {
                        SimHub.Logging.Current.Info("[LalaPlugin:ClassNames] seq=" + sequence.ToString(CultureInfo.InvariantCulture)
                            + " id=" + ClassNameDiagnosticId.ToString(CultureInfo.InvariantCulture)
                            + " stage=" + stage + " " + message);
                    }
                    catch
                    {
                        // Diagnostics must not affect catalogue learning or persistence.
                    }
                });
            }
            catch
            {
                // Failure to enqueue a diagnostic must not affect catalogue learning or persistence.
            }
        }

        internal static int NextClassNameDiagnosticSequence()
        {
            return Interlocked.Increment(ref _diagnosticSequence);
        }

        private static string FormatClassNameDiagnosticValue(string value)
        {
            string escaped = (value ?? string.Empty)
                .Replace("\\", "\\\\")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n")
                .Replace("\t", "\\t");
            const int maxLength = 96;
            if (escaped.Length > maxLength)
                escaped = escaped.Substring(0, maxLength) + "...(truncated)";
            return "\"" + escaped + "\"";
        }

        private static bool TryReadFile(string path, out Dictionary<int, NativeClassNameEntry> values)
        {
            values = new Dictionary<int, NativeClassNameEntry>();
            try
            {
                return TryParse(File.ReadAllText(path), out values);
            }
            catch
            {
                return false;
            }
        }

        private static bool TryParse(string json, out Dictionary<int, NativeClassNameEntry> values)
        {
            values = new Dictionary<int, NativeClassNameEntry>();
            try
            {
                JObject root = JObject.Parse(json);
                if (!(root["classes"] is JObject classes))
                    return false;

                foreach (JProperty property in classes.Properties())
                {
                    if (!int.TryParse(property.Name, NumberStyles.Integer, CultureInfo.InvariantCulture, out int classId) || classId <= 0)
                        continue;

                    if (property.Value.Type == JTokenType.String)
                    {
                        if (!IsValidLabel((string)property.Value, out string legacyLabel))
                            continue;
                        values[classId] = new NativeClassNameEntry
                        {
                            LongName = legacyLabel,
                            ShortName = legacyLabel,
                            ShortNameIsCustom = true,
                            GeneratedShortName = GenerateShortName(legacyLabel)
                        };
                        continue;
                    }

                    if (!(property.Value is JObject entryObject))
                        continue;

                    string rawLong = (string)entryObject["LongName"];
                    string rawShort = (string)entryObject["ShortName"];
                    bool hasLong = IsValidLabel(rawLong, out string longName);
                    bool hasShort = IsValidLabel(rawShort, out string shortName);
                    if (!hasLong && !hasShort)
                        continue;
                    if (!hasLong)
                        longName = shortName;
                    if (!hasShort)
                        shortName = GenerateShortName(longName);

                    string generated = (string)entryObject["GeneratedShortName"];
                    if (!IsValidLabel(generated, out generated))
                        generated = GenerateShortName(longName);

                    bool explicitlyCustom = (bool?)entryObject["ShortNameIsCustom"] == true;
                    bool inferredCustom = !string.Equals(shortName, generated, StringComparison.Ordinal);
                    values[classId] = new NativeClassNameEntry
                    {
                        LongName = longName,
                        ShortName = shortName,
                        ShortNameIsCustom = explicitlyCustom || inferredCustom,
                        GeneratedShortName = generated
                    };
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string Serialize(Dictionary<int, NativeClassNameEntry> values)
        {
            var classes = new SortedDictionary<string, object>(StringComparer.Ordinal);
            foreach (KeyValuePair<int, NativeClassNameEntry> pair in values.OrderBy(p => p.Key))
                classes[pair.Key.ToString(CultureInfo.InvariantCulture)] = new
                {
                    LongName = pair.Value.LongName,
                    ShortName = pair.Value.ShortName,
                    ShortNameIsCustom = pair.Value.ShortNameIsCustom,
                    GeneratedShortName = pair.Value.GeneratedShortName
                };

            return JsonConvert.SerializeObject(new { classes }, Formatting.Indented);
        }

        private static void MergeInto(Dictionary<int, NativeClassNameEntry> target, Dictionary<int, NativeClassNameEntry> source)
        {
            foreach (KeyValuePair<int, NativeClassNameEntry> pair in source)
                target[pair.Key] = pair.Value.Clone();
        }

        private static bool IsCustomShortName(NativeClassNameEntry entry)
        {
            if (entry == null)
                return false;
            return entry.ShortNameIsCustom
                || !string.Equals(entry.ShortName ?? string.Empty, entry.GeneratedShortName ?? string.Empty, StringComparison.Ordinal);
        }

        private static bool EntriesEqual(NativeClassNameEntry left, NativeClassNameEntry right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left == null || right == null)
                return false;
            return string.Equals(left.LongName ?? string.Empty, right.LongName ?? string.Empty, StringComparison.Ordinal)
                && string.Equals(left.ShortName ?? string.Empty, right.ShortName ?? string.Empty, StringComparison.Ordinal)
                && left.ShortNameIsCustom == right.ShortNameIsCustom
                && string.Equals(left.GeneratedShortName ?? string.Empty, right.GeneratedShortName ?? string.Empty, StringComparison.Ordinal);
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
