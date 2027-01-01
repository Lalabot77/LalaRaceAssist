// Independent x64 development tool. No SimHub, simulator or plugin references.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Speech.Synthesis;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace TestDirector
{
    // Only button bits on a selected WinMM slot. Never acquire or redirect input.
    internal static class Joystick
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct Caps
        {
            public ushort Maker, Product;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;
            public uint X0, X1, Y0, Y1, Z0, Z1, Buttons, PeriodMin, PeriodMax;
            public uint R0, R1, U0, U1, V0, V1, Features, MaxAxes, Axes, MaxButtons;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Registry;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string Oem;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct State
        {
            public uint Size, Flags, X, Y, Z, R, U, V, Buttons, Number, Pov, Reserved1, Reserved2;
        }

        [DllImport("winmm.dll")] private static extern uint joyGetNumDevs();
        [DllImport("winmm.dll")] private static extern uint joyGetPosEx(uint slot, ref State state);
        [DllImport("winmm.dll", EntryPoint = "joyGetDevCapsW", ExactSpelling = true)]
        private static extern uint Capabilities(UIntPtr slot, out Caps caps, uint size);

        internal sealed class Device
        {
            internal uint Slot;
            public string id { get; set; }
            public string name { get; set; }
            public int count { get; set; }
        }

        internal static bool Read(uint slot, out uint buttons)
        {
            var state = new State { Size = (uint)Marshal.SizeOf(typeof(State)), Flags = 0x80 };
            var result = joyGetPosEx(slot, ref state);
            buttons = state.Buttons;
            return result == 0;
        }

        internal static IEnumerable<Device> Discover()
        {
            uint slots = Math.Min(16u, joyGetNumDevs());
            for (uint i = 0; i < slots; i++)
            {
                Caps c;
                uint ignored;
                if (!Read(i, out ignored) || Capabilities((UIntPtr)i, out c, (uint)Marshal.SizeOf(typeof(Caps))) != 0 || c.Buttons < 4) continue;
                yield return new Device {
                    Slot = i, count = (int)Math.Min(32u, c.Buttons),
                    id = "slot-" + i + "-" + c.Maker + "-" + c.Product + "-" + c.Buttons,
                    name = "Joystick " + (i + 1) + " · " + c.Name
                };
            }
        }
    }

    internal sealed class Command
    {
        public string type { get; set; }
        public string device { get; set; }
        public string voice { get; set; }
        public string text { get; set; }
        public string session { get; set; }
        public string point { get; set; }
        public int[] buttons { get; set; }
        public int token { get; set; }
        public int seq { get; set; }
        public int attempt { get; set; }
        public int volume { get; set; }
        public bool direct { get; set; }
        public bool top { get; set; }
        public bool passive { get; set; }
    }

    internal sealed class Companion : Form
    {
        private readonly WebView2 page = new WebView2 { Dock = DockStyle.Fill };
        private readonly Label strip = new Label {
            Dock = DockStyle.Top, Height = 36, BackColor = Color.FromArgb(34, 66, 90),
            ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter,
            Text = "PASSIVE DISPLAY   /   Click here when stationary to restore interaction", Visible = false
        };
        private readonly JavaScriptSerializer json = new JavaScriptSerializer { MaxJsonLength = 16384 };
        private readonly Timer timer = new Timer { Interval = 20 };
        private readonly Stopwatch clock = Stopwatch.StartNew();
        private readonly Uri app = new Uri(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Test-Director.html"));
        private CoreWebView2 web;
        private Joystick.Device device;
        private uint permitted;
        private uint? previous;
        private int token, serial;
        private bool direct, passive, closing;
        private SpeechSynthesizer speaker;
        private Prompt prompt;
        private int promptId, promptToken;
        private string[] voices = new string[0];

        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Companion());
        }

        private Companion()
        {
            Text = "Test Director · 004D · Offline";
            ClientSize = new Size(1160, 800);
            MinimumSize = new Size(680, 520);
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(page);
            Controls.Add(strip);
            strip.Click += (s, e) => { passive = false; Display(); Post(new { type = "unlocked" }); };
            timer.Tick += Poll;
            Shown += LoadPage;
            FormClosed += (s, e) => {
                closing = true;
                timer.Dispose();
                Silence();
                if (speaker != null) speaker.Dispose();
            };
        }

        private async void LoadPage(object sender, EventArgs args)
        {
            try
            {
                if (!File.Exists(app.LocalPath)) throw new FileNotFoundException("Extract the entire package beside Test-Director.html.");
                CoreWebView2Environment.SetLoaderDllFolderPath(AppDomain.CurrentDomain.BaseDirectory);
                string profile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TestDirector004D", "WebView");
                var options = new CoreWebView2EnvironmentOptions("--disable-background-networking --disable-sync --no-first-run");
                var env = await CoreWebView2Environment.CreateAsync(null, profile, options);
                if (closing) return;
                await page.EnsureCoreWebView2Async(env);
                if (closing) return;
                web = page.CoreWebView2;
                web.Settings.AreHostObjectsAllowed = false;
                web.Settings.AreDevToolsEnabled = false;
                web.Settings.AreDefaultContextMenusEnabled = false;
                web.Settings.AreBrowserAcceleratorKeysEnabled = false;
                web.Settings.IsWebMessageEnabled = true;
                web.NavigationStarting += (s, e) => {
                    if (e.Uri != app.AbsoluteUri) { e.Cancel = true; return; }
                    timer.Stop(); device = null; direct = false; token = 0; Silence(); Display();
                };
                web.NewWindowRequested += (s, e) => e.Handled = true;
                web.PermissionRequested += (s, e) => e.State = CoreWebView2PermissionState.Deny;
                web.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
                web.WebResourceRequested += (s, e) => {
                    if (e.Request.Uri != app.AbsoluteUri && !e.Request.Uri.StartsWith("blob:", StringComparison.Ordinal))
                        e.Response = env.CreateWebResourceResponse(null, 403, "Offline", "");
                };
                web.ProcessFailed += (s, e) => {
                    timer.Stop(); device = null; direct = false; Silence(); Display();
                    Text = "Test Director · WebView process interrupted · restart before use";
                };
                web.WebMessageReceived += Receive;
                web.Navigate(app.AbsoluteUri);
            }
            catch (Exception ex)
            {
                if (!closing) {
                    MessageBox.Show(this, "Unable to open the offline companion. Check WebView2 and the extracted files. Open the HTML independently for simulation.\n" + ex.Message, Text);
                    Close();
                }
            }
        }

        private void Post(object value)
        {
            if (closing || web == null) return;
            var data = json.DeserializeObject(json.Serialize(value)) as Dictionary<string, object>;
            data["serial"] = ++serial;
            web.PostWebMessageAsJson(json.Serialize(data));
        }

        private void Receive(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            if (closing || e.Source != app.AbsoluteUri || e.WebMessageAsJson.Length > 8192) return;
            Command c;
            try { c = json.Deserialize<Command>(e.WebMessageAsJson); }
            catch (ArgumentException) { return; }
            catch (InvalidOperationException) { return; }
            if (c == null) return;
            switch (c.type)
            {
                case "scan":
                    LoadVoices();
                    Post(new { type = "inventory", devices = Joystick.Discover().ToArray(), voices });
                    break;
                case "configure":
                    TopMost = c.top;
                    passive = c.passive;
                    Display();
                    Configure(c);
                    break;
                case "context":
                    if (c.token <= token) break;
                    Silence();
                    token = c.token;
                    direct = c.direct;
                    previous = null;
                    Display();
                    break;
                case "stop": Silence(); break;
                case "speak":
                    if (direct && token == c.token && c.seq > 0 && c.attempt > 0 &&
                        !String.IsNullOrEmpty(c.session) && !String.IsNullOrEmpty(c.point) &&
                        c.volume > 0 && c.volume <= 100 && !String.IsNullOrEmpty(c.text) && c.text.Length <= 512)
                        Speak(c);
                    break;
            }
        }

        private void Configure(Command c)
        {
            timer.Stop();
            device = null;
            previous = null;
            if (String.IsNullOrEmpty(c.device)) return;
            var found = Joystick.Discover().FirstOrDefault(d => d.id == c.device);
            if (found == null || c.buttons == null || c.buttons.Length != 4 ||
                c.buttons.Distinct().Count() != 4 || c.buttons.Any(n => n < 1 || n > found.count))
            {
                Post(new { type = "lost", device = c.device });
                return;
            }
            device = found;
            permitted = c.buttons.Aggregate(0u, (mask, n) => mask | (1u << (n - 1)));
            Post(new { type = "armed", device = device.id });
            timer.Start();
        }

        private void Poll(object sender, EventArgs args)
        {
            if (device == null) return;
            uint mask;
            if (!Joystick.Read(device.Slot, out mask))
            {
                timer.Stop();
                Silence();
                Post(new { type = "lost", device = device.id });
                device = null;
                return;
            }
            mask &= permitted;
            if (!direct || previous == mask) return;
            previous = mask;
            Post(new { type = "buttons", token, device = device.id, mask, ms = clock.ElapsedMilliseconds });
        }

        private void LoadVoices()
        {
            if (speaker != null) return;
            try
            {
                speaker = new SpeechSynthesizer();
                voices = speaker.GetInstalledVoices().Where(v => v.Enabled).Select(v => v.VoiceInfo.Name).ToArray();
                speaker.SpeakStarted += (s, e) => SpeechStatus(e.Prompt, "Started");
                speaker.SpeakCompleted += (s, e) => SpeechStatus(e.Prompt, e.Error == null && !e.Cancelled ? "Completed" : "Unavailable");
            }
            catch (Exception)
            {
                if (speaker != null) speaker.Dispose();
                speaker = null;
                voices = new string[0];
            }
        }

        private void Silence()
        {
            prompt = null;
            if (speaker == null) return;
            try { speaker.SpeakAsyncCancelAll(); }
            catch (InvalidOperationException) { }
        }

        private void Speak(Command c)
        {
            Silence();
            if (speaker == null || !voices.Contains(c.voice)) { Audio(c.token, c.seq, "Unavailable"); return; }
            try
            {
                speaker.SetOutputToDefaultAudioDevice();
                speaker.SelectVoice(c.voice);
                speaker.Volume = c.volume;
                promptId = c.seq;
                promptToken = c.token;
                prompt = speaker.SpeakAsync(c.text);
            }
            catch (Exception) { Audio(c.token, c.seq, "Unavailable"); }
        }

        private void SpeechStatus(Prompt item, string status)
        {
            if (closing || !IsHandleCreated) return;
            BeginInvoke((Action)(() => {
                if (closing || !direct || token != promptToken || !ReferenceEquals(item, prompt)) return;
                if (status != "Started") prompt = null;
                Audio(promptToken, promptId, status);
            }));
        }

        private void Audio(int context, int id, string status)
        {
            Post(new { type = "audio", token = context, seq = id, status });
        }

        // No activate, focus or input injection calls on the timer or speech paths.
        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] private static extern IntPtr GetStyle(IntPtr h, int index);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] private static extern IntPtr SetStyle(IntPtr h, int index, IntPtr bits);

        private void Display()
        {
            bool locked = passive && direct;
            if (strip.Visible == locked) return;
            const long noActivate = 0x08000000;
            long style = GetStyle(Handle, -20).ToInt64();
            SetStyle(Handle, -20, new IntPtr(locked ? style | noActivate : style & ~noActivate));
            page.Enabled = !locked;
            strip.Visible = locked;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x21 && passive && direct) { m.Result = (IntPtr)3; return; }
            base.WndProc(ref m);
        }
    }
}
