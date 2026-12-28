using System;
using System.Text.Json;
using static Runner;

namespace LaunchPlugin
{
    // Isolated settings and host boundaries. The setting, toggle, registrations,
    // AttachCore and snapshot resolver come from LalaLaunch.cs.
    partial class ShiftSettings
    {
        void OnPropertyChanged(string name) { }
    }

    partial class ShiftExport
    {
        ShiftSettings Settings;
        readonly ShiftAssistEngine _shiftAssistEngine = new ShiftAssistEngine();
        ShiftExport ProfilesViewModel => this;
        void NotifyShiftAssistEnabledChanged() { }

        string saved;
        void SaveSettings() => saved = JsonSerializer.Serialize(Settings);
        void Reload() => Settings = JsonSerializer.Deserialize<ShiftSettings>(saved);

        Func<object> read;
        void AttachDelegate(string name, Func<object> getter)
        {
            if (name == "ShiftAssist.Enabled") read = getter;
        }

        internal void CheckEnabled()
        {
            Register();
            Equal("ShiftAssist", ResolvePropertySnapshotGroup("ShiftAssist.Enabled"));
            Equal(read, _attachedCoreGetters["ShiftAssist.Enabled"]);
            Equal(false, read(), "missing settings");
            Settings = new ShiftSettings();
            Equal(false, read(), "default");
            ShiftAssistToggle();
            Equal(true, read(), "toggle on");
            var state = _attachedCoreGetters["ShiftAssist.State"];
            Equal("Off", state(), "idle");
            _shiftAssistEngine.Evaluate(0, 0, 0, 0, 500, 300, 0, 6800);
            Equal("NoData", state());
            Equal(true, read(), "missing gear");
            _shiftAssistEngine.Evaluate(1, 6000, 1, 6000, 500, 300, 0, 6800);
            Equal("On", state());
            Equal(true, read(), "valid samples");
            DateTime.Advance(100);
            _shiftAssistEngine.Evaluate(1, 5500, 1, 6000, 500, 300, 0, 6800);
            DateTime.Advance(100);
            _shiftAssistEngine.Evaluate(1, 6000, 1, 6000, 500, 300, 0, 6800);
            Equal("Cooldown", state());
            Equal(true, read(), "cooldown");

            Settings.ShiftAssistEnabled = false;
            Equal(false, read(), "in-place edit");
            Equal("Cooldown", state(), "edit precedes next engine tick");
            Reload();
            Equal(true, read(), "reload enabled");
            _shiftAssistEngine.Reset();
            Equal(true, read(), "reset");
            ShiftAssistToggle();
            Equal(false, read(), "toggle off");
            Settings.ShiftAssistEnabled = true;
            Equal(true, read(), "in-place enable");
            Reload();
            Equal(false, read(), "reload disabled");
        }
    }
}
