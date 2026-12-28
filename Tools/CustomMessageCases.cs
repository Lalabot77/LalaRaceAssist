// Test-Messaging.py supplies the production slot, registration and snapshot resolver.
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Newtonsoft.Json;

namespace LaunchPlugin
{
    partial class CustomMessageCases
    {
        private class SettingsStub
        {
            public ObservableCollection<CustomMessageSlot> CustomMessages { get; set; }
        }

        private SettingsStub Settings;
        private readonly Dictionary<string, Func<object>> _attachedCoreGetters = new Dictionary<string, Func<object>>();
        private readonly Dictionary<string, Func<object>> host = new Dictionary<string, Func<object>>();
        private void AttachDelegate(string name, Func<object> getter) => host.Add(name, getter);

        private void Check(int number, string name, bool configured)
        {
            string prefix = $"Pit.CustomMessage{number:00}";
            if (!name.Equals(host[prefix + ".Name"]()) || !configured.Equals(host[prefix + ".Configured"]()))
                throw new Exception("Incorrect custom message metadata for " + prefix);
        }

        internal void Run()
        {
            AttachCustomMessageExports();
            if (host.Count != 20 || _attachedCoreGetters.Count != 20)
                throw new Exception("Expected exactly ten metadata pairs");
            foreach (var pair in host)
                if (_attachedCoreGetters[pair.Key] != pair.Value || ResolvePropertySnapshotGroup(pair.Key) != "PitPitExit")
                    throw new Exception("Incorrect snapshot registration for " + pair.Key);

            Check(1, "", false);
            Settings = new SettingsStub();
            Check(10, "", false);
            var rows = Settings.CustomMessages = new ObservableCollection<CustomMessageSlot>();
            for (int i = 1; i <= 10; i++)
            {
                Check(i, "", false);
                var row = new CustomMessageSlot(i);
                rows.Add(row);
                Check(i, $"Custom Msg {i}", false);
                row.Name = $"  Label {i}  ";
                row.MessageText = " \t\r\n";
                Check(i, $"Label {i}", false);
                row.MessageText = "private text";
                Check(i, $"Label {i}", true);
                row.Name = " ";
                Check(i, $"Custom Msg {i}", true);
                row.Name = $"Label {i}";
                row.MessageText = null;
                Check(i, $"Label {i}", false);
                if (i % 2 == 0) row.MessageText = "configured";
            }

            Settings = JsonConvert.DeserializeObject<SettingsStub>(JsonConvert.SerializeObject(Settings));
            rows.Clear();
            for (int i = 1; i <= 10; i++) Check(i, $"Label {i}", i % 2 == 0);
            rows = Settings.CustomMessages;
            rows[0] = new CustomMessageSlot { MessageText = "text only" };
            Check(1, "", true);
            rows[0].EnsureDefaults(1);
            Check(1, "Custom Msg 1", true);
            rows[9] = null;
            Check(10, "", false);

            var getters = new List<Func<object>>(host.Values);
            foreach (var read in getters) read();
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++)
                foreach (var read in getters) read();
            if (GC.GetAllocatedBytesForCurrentThread() != before)
                throw new Exception("Allocation during custom message reads");
            Settings.CustomMessages = new ObservableCollection<CustomMessageSlot>();
            Check(1, "", false);
            Check(10, "", false);
            Console.WriteLine("PASS custom message metadata, 10 pairs, 20000 reads without allocation");
        }
    }
}
