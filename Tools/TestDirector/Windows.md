# WORKFLOW 004D — Windows Controls, Speech and Display Integration

## Architecture decision before implementation

Baseline [#1064](https://github.com/Lalabot77/LalaRaceAssist/pull/1064) at `9d7c988bbc1e0b841b4cbe4bfca9e834ad69b68a`. The [004A investigation](https://github.com/Lalabot77/LalaRaceAssist/pull/1061) proposed a served page, Raw Input and optional local speech. This allocation requires disconnected use without a listener. No reusable standalone wheel or speech host was identified in the accepted tool.

**Selected design.** Start a single x64 .NET Framework 4.8 WinForms application by hand. Embed the same local HTML using Microsoft's WebView2 control and an installed Evergreen runtime. The companion owns a window, device sampling and an optional Windows System.Speech synthesizer. The page owns every campaign, timer, transition, evidence record and export. Closing the window ends the companion. WebView2 has its own runtime subprocesses. No service, network endpoint, simulator input, plugin loading or shared installation.

Exchange typed JSON messages with the exact local document. Restrict navigation, popups, permissions and web requests. No host objects, command strings, arbitrary file APIs or code evaluation. The ordinary browser has no host. It can run all earlier workflows and a separate simulated controls and speech exercise. Host availability alone never arms input or speech.

**Input choice.** Poll the selected legacy Windows multimedia joystick button mask using winmm.dll. It is shared, requires no foreground keyboard hooks, and exposes at most the first 32 buttons of a compatible joystick. The owner must identify the existing MARK assignment and choose different spare switches. Discard unrelated bits. Require neutral, then one press and one release. Disarm on disappearance. Windows device slot numbers are temporary. Do not persist a physical binding across launches. If the owner's spare switches are invisible, stop physical qualification and consider HID Raw Input after inspecting the actual report descriptor.

**Alternatives considered.** Browser Gamepad polling and browser voices depend on browser visibility, gesture and voice availability. XInput assumes a gamepad layout. HID Raw Input would support wider devices but requires usage, report-ID and multi-collection handling before we have the owner's hardware evidence. A native rewrite would duplicate the accepted application. An ordinary browser plus a local HTTP server would expose an unnecessary listener. A plugin, global shortcut, virtual controller or background service would add operational coupling. No approach is qualified for wheel sharing, speech routing or focus until a separate Windows exercise.

## Launch and configuration

The browser exercise is [ready to use](README.md). The native procedure below is for a **separately authorised, disconnected Windows qualification**. The Windows build is an unsigned evaluation candidate. No native Windows campaign was run in Cloud.

1. On a Windows x64 desktop with .NET Framework 4.8 and the Evergreen WebView2 runtime already available, extract the entire package to a user directory. Keep it separate from the simulator, SimHub and plugin folders. Verify the supplied checksums. If policy blocks unsigned programs, stop and record the restriction. Leave security controls unchanged.
2. Start **TestDirector.exe**. A successful handshake changes **Controls & speech** to **Windows controls**. If startup fails, record the error and use **Test-Director.html** for the standalone exercise. No elevated launch, installer, account or server.
3. While stationary, identify four spare numbered switches in the controller's own mapping or Windows controller properties. Check all existing bindings including MARK. Select the device and set each number. Identify MARK or explicitly select another device for MARK. Confirm the four switches are spare. If unsure, stay in simulation. Refresh devices after a hardware change, then review the assignments and apply again.
4. Select an installed offline voice and a modest volume. Start DIRECT while stationary to check the first cue. Try Repeat cue, Stop voice and Mute. The Windows output is the default audio device. The volume setting belongs to the synthesizer. Existing application and warning levels are untouched. Test audible routing with the owner before relying on it.
5. Resize and place the window. Always on top and passive display are independent choices. Apply and release all switches. Confirm ARMED. Start the selected card. Passive display disables WebView interaction during DIRECT. Click the strip above the page to unlock while stationary. Deliberate setup, clicks, file dialogs and downloads can change focus. Exclusive fullscreen, display scaling, minimisation and occlusion need separate checks. A hidden page requests HOLD.
6. Save the session before closing. Configuration is in memory only. A new process starts with controls and speech off. Downloads and a dedicated WebView2 user profile under LocalAppData/TestDirector004D/WebView may remain. WebView2 can manage its own cache and runtime processes. No Test Director service, scheduled task or startup registration.

## Four-switch model

| Role | Short release | Long release |
|---|---|---|
| 1 · Continue | ACK, submit the frozen synthetic card sample, NEXT or FINISH according to the current prompt | Repeat the current cue without changing attempts or time |
| 2 · Pass | Driver PASS for an acknowledged manual point | INCONCLUSIVE on an unresolved attempt |
| 3 · Fail | Driver FAIL for an acknowledged manual point | Retry the point in a new attempt. An open attempt becomes inconclusive |
| 4 · Hold | HOLD or RESUME | Request END TEST after at least 1.6 seconds, from running or held DIRECT |

Roles are configurable button numbers. The synthetic panel uses separate tap and long controls. Physical actions require neutral followed by a single selected switch and release. Polling requests 20 ms on the UI timer. Reject pulses below 40 ms, presses over 8 s, overlapping switches and new presses within 220 ms of release. Long starts at 700 ms. The timer can be delayed. Timing uses the host stopwatch at sampled changes. Very short contacts can be missed. Bit 32 is supported. Unassigned buttons never enter the page.

### 004DA · Confirm or cancel

The HTML owns the request. The existing host supplies changes to the masked buttons and the monotonic sample time. The request fires on release. Releases of role 4 between 0.7 and 1.6 s have no effect. Wait for the prompt, leave all switches released for at least 220 ms, then make a fresh short press (40 to 699 ms).

- **First assignment** confirms END exactly once. The session opens in REVIEW. Unfinished points stay outstanding.
- **Fourth assignment** cancels and returns to the same running or held state. Timing and automatic checks continue from the paused position. Prior attempts, draft inputs and evidence remain.
- No other switch can confirm, progress or assess. Overlap requires neutral again. Additional long requests are ignored. There is no timeout that ends a run.

The amber prompt uses the physical button numbers. In DIRECT the selected voice or simulated caption explains the choice. Mute and Stop voice interrupt the cue without deciding. A new input and speech context discards late messages. The synthetic panel provides a separate pair of demonstration buttons. In physical mode only the wheel can confirm the pending request. The ordinary touch END confirmation and normal completion of a card are independent.

Saving, entering REVIEW, hiding the page or losing the device cancels the question and holds an unfinished run. Replacing a run clears the old question. After loss, verify assignments and re-arm while stationary. The next run or restored checkpoint never inherits confirmation authority. A new request is required. OBSERVE has no wheel END or speech.

No MARK role exists. The companion does not acquire the device exclusively, inject input, register global keys, suppress any physical action or invoke Snapshot. The touch MARK remains a local annotation. Existing physical MARK routing, PER LAP and [#954](https://github.com/Lalabot77/LalaRaceAssist/issues/954) stay with CORE. Trace reliability remains under [#919](https://github.com/Lalabot77/LalaRaceAssist/issues/919).

A failed device read stops polling, cancels speech, disarms input and requests HOLD for a running DIRECT session. Reconnect manually while stationary. Slot, manufacturer, product and reported count are a temporary identity. Identical devices and very fast replacement can be indistinguishable. Verify numbers after every reconnect. Four switches cover the running sequence. Campaign selection, arming, typed observations, evidence import and saving remain deliberate stationary tasks. A verdict switch records the driver's judgement. Add a detailed discrepancy later. Numeric checks consume only explicit synthetic example values, including missing samples. They provide no live assessment.

## Message and speech lifecycle

- Page to host — scan, configure, context, speak and stop. Host to page — inventory, armed, lost, buttons, audio and unlocked. The selected four-bit subset is extracted in the host. Serial numbers reject duplicate deliveries. A changing context token rejects previous button and audio messages. The host holds no authoritative test position.
- A cue carries session ID, point, attempt, request event number, context token, volume, voice and plain text. On progression, retry, hold, resume, mode change or end, invalidate the old cue and cancel outstanding synthesis. Only DIRECT can request a cue. HOLD can announce its own short feedback. Mute and interruption cancel playback. Only the matching current prompt may report status. Repeating reads the current instruction or result. OBSERVE has no speech or wheel decisions.
- Simulated speech shows a caption only. Windows Started or Completed is a synthesizer callback. Only an owner listening test can establish audibility, interruption latency, coexistence and routing. If no suitable voice exists, use visible instructions. The companion cannot silence third-party audio.
- The Windows UI uses a resizable WinForms window, optional TopMost, WS_EX_NOACTIVATE and MA_NOACTIVATE for passive presentation. Background input and speech have no focus calls. Actual foreground preservation is unverified. The page enforces a local content policy and the host restricts page navigation, popup requests and resource loads. Use the extracted trusted HTML. OS/runtime background activity is outside the app's network checks.

## Development rebuild

The [source](Windows/Companion.cs) and [build script](Windows/Build.ps1) are independent of LaunchPlugin. Use an x64 Visual Studio developer PowerShell with Roslyn C# 7.3 support and .NET Framework 4.8 targeting pack. Provide a local extracted Microsoft.Web.WebView2 1.0.2903.40 NuGet package. Its original nupkg SHA-256 is `ef128016dd1e51c59178c827ed5b8aa3322c57afa8675d930f8109505542ad74`. No restore occurs in the script.

```powershell
.\Windows\Build.ps1 -Sdk C:\OfflineSdk\WebView2 -Output C:\Evaluation\Director004D
```

Choose a new output directory. The script copies the page, two managed WebView2 libraries, x64 loader, licence and notices beside the executable. The Evergreen runtime is a prerequisite. No DLL belongs in SimHub. The Cloud build used the same source, Roslyn 4.8.0, Microsoft.NETFramework.ReferenceAssemblies.net48 1.0.3 and the pinned WebView2 SDK. The Windows PowerShell wrapper itself awaits Windows verification.
