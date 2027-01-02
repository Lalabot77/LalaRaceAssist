using System;

namespace LaunchPlugin
{
    internal enum PitFuelControlSource
    {
        Push = 0,
        Norm = 1,
        Save = 2,
        Stby = 4
    }

    internal enum PitFuelControlData
    {
        Live = 0,
        Plan = 1
    }

    internal enum PitFuelControlMode
    {
        Off = 0,
        Man = 1,
        Auto = 2
    }

    internal sealed class PitFuelControlSnapshot
    {
        public bool SuppressFuelControl;
        public string SuppressFuelControlReason = "none";
        public bool IracingAutoFuelEnabled;
        public bool TelemetryFuelFillEnabled;

        public double TargetPushLitres;
        public double TargetNormLitres;
        public double TargetSaveLitres;

        public double CurrentFuelLitres;
        public double TankSpaceLitres;
        public double MaxTankLitres;
        public double StopsRequiredToEnd;
        public double TelemetryRequestedFuelLitres;
    }

    // Read on a driver press and for manual request publication. Unknown telemetry must not inherit planner or display defaults.
    internal sealed class PitFuelMaxSnapshot
    {
        public bool? FuelEnabled;
        public bool? AutoFuel;
        public bool ServiceClear;
        public double Capacity;
        public double HeadroomUncertainty;
        public double RequestUncertainty;
        public double Fuel;
        public double Request;
    }

    internal sealed class PitFuelControlEngine
    {
        internal readonly PitFuelRequests Requests = new PitFuelRequests();

        private const double OverrideArmStopsThreshold = 1.10;
        private const double OverrideDisarmStopsThreshold = 1.05;
        private const int PluginSendSuppressionMs = 900;
        private const int PendingOwnedRequestConfirmationMs = 3000;
        internal const int MaxFuelOvershootLitres = 500;

        private readonly Func<PitFuelControlSnapshot> _snapshotProvider;
        private readonly PreparePitSender _prepareSender;
        private readonly Action<string, string, string> _feedbackPublisher;
        private readonly Func<bool> _verboseDebugLoggingEnabledProvider;
        private readonly Action _targetUnavailable;

        private DateTime _suppressManualOverrideUntilUtc = DateTime.MinValue;
        private bool _maxOverrideArmed;
        private bool _hasObservedRequestedFuelLitres;
        private int _lastObservedRequestedFuelLitres = -1;
        private bool _hasObservedFuelFillEnabled;
        private bool _lastObservedFuelFillEnabled;
        private bool _hasPendingOwnedRequestedFuelLitres;
        private int _pendingOwnedRequestedFuelLitres = -1;
        private DateTime _pendingOwnedRequestedFuelLitresQueuedUtc = DateTime.MinValue;
        private bool _hasPendingOwnedFuelFillEnabled;
        private bool _pendingOwnedFuelFillEnabled;
        private bool _telemetrySuppressionActive;
        private string _lastTelemetrySuppressionReason = "none";
        private DateTime _lastTelemetrySuppressionLogUtc = DateTime.MinValue;
        private string _lastVerboseDebugBlockedLogKey = string.Empty;
        private DateTime _lastVerboseDebugBlockedLogUtc = DateTime.MinValue;

        public PitFuelControlSource Source { get; private set; } = PitFuelControlSource.Stby;
        public PitFuelControlData Data { get; private set; } = PitFuelControlData.Live;
        private bool IsAutoModeActive { get; set; }
        public PitFuelControlMode Mode => ResolveEffectiveMode();
        private readonly object _autoGate = new object();
        private volatile int _autoRevision;
        private volatile bool _autoArmed;
        public bool AutoArmed
        {
            get => _autoArmed;
            private set
            {
                lock (_autoGate)
                {
                    _autoRevision++;
                    _autoArmed = value;
                }
            }
        }
        public int LastSentFuelLitres { get; private set; } = -1;
        public double TargetLitres { get; private set; }
        public string TargetText { get; private set; } = "0L";
        public bool OverrideActive { get; private set; }
        public int Fault { get; private set; }

        public PitFuelControlEngine(
            Func<PitFuelControlSnapshot> snapshotProvider,
            PreparePitSender prepareSender,
            Action<string, string, string> feedbackPublisher,
            Func<bool> verboseDebugLoggingEnabledProvider = null, Action targetUnavailable = null)
        {
            _snapshotProvider = snapshotProvider;
            _targetUnavailable = targetUnavailable;
            _prepareSender = prepareSender;
            _feedbackPublisher = feedbackPublisher;
            _verboseDebugLoggingEnabledProvider = verboseDebugLoggingEnabledProvider;
        }

        public void ResetToOffStby()
        {
            Requests.Reset();
            Source = PitFuelControlSource.Stby;
            Data = PitFuelControlData.Live;
            IsAutoModeActive = false;
            AutoArmed = false;
            LastSentFuelLitres = -1;
            ClearObservedExternalState();
            TargetLitres = 0.0;
            TargetText = "0L";
            OverrideActive = false;
            Fault = 0;
            _maxOverrideArmed = false;
            _suppressManualOverrideUntilUtc = DateTime.MinValue;
            _lastVerboseDebugBlockedLogKey = string.Empty;
            _lastVerboseDebugBlockedLogUtc = DateTime.MinValue;
            RefreshDerivedState();
        }

        public void SourceCycle(Func<string, string, string, bool> send = null, Func<bool> stillCurrent = null)
        {
            LogActionEntry("SourceCycle");
            if (TryApplySuppressedState())
            {
                LogActionBlockedSuppressed("SourceCycle");
                return;
            }

            RefreshDerivedState();
            PitFuelControlMode effectiveMode = ResolveEffectiveMode();
            if (effectiveMode == PitFuelControlMode.Off)
            {
                Source = PitFuelControlSource.Stby;
                AutoArmed = false;
                IsAutoModeActive = false;
                LogActionBlockedInfo("SourceCycle", "off-hard-guard");
                return;
            }

            var next = NextSource(Source);
            if (next == PitFuelControlSource.Stby)
            {
                Requests.CancelSelection();
                AutoArmed = false;
                Source = next;
                RefreshDerivedState();
                LastSentFuelLitres = -1;
                ClearPendingOwnedMirrorExpectations();
                PublishSelectionFeedback("Pit.FuelControl.SourceCycle", "FUEL SRC STBY");
                return;
            }

            // Only publish a requested selection after the original ticket succeeds.
            bool armed = AutoArmed;
            if (!SendCurrentTarget(send, out bool attempted, false, "Pit.FuelControl.SourceCycle", next, stillCurrent))
            {
                if (stillCurrent?.Invoke() == false || (armed && !attempted)) return;
                Source = PitFuelControlSource.Stby;
                AutoArmed = false;
                RefreshDerivedState();
            }
        }

        public void ModeCycle(Func<string, string, string, bool> send = null, Func<bool> stillCurrent = null)
        {
            if (TryCancelAuto()) return;
            LogActionEntry("ModeCycle");
            if (TryApplySuppressedState())
            {
                LogActionBlockedSuppressed("ModeCycle");
                return;
            }

            RefreshDerivedState();
            PitFuelControlMode effectiveMode = ResolveEffectiveMode();
            if (stillCurrent?.Invoke() == false) return;
            if (effectiveMode == PitFuelControlMode.Off)
            {
                Source = PitFuelControlSource.Stby;
                bool sentOn = (send ?? _prepareSender())?.Invoke("Pit.FuelControl.ModeCycle", "#fuel$", "FUEL MAN SENT") ?? false;
                if (stillCurrent?.Invoke() == false) return;
                if (!sentOn)
                {
                    LogActionBlockedInfo("ModeCycle", "send-failed");
                    return;
                }

                IsAutoModeActive = false;
                AutoArmed = false;
                QueueOwnedMirrorExpectation(null, true);
                return;
            }

            if (effectiveMode != PitFuelControlMode.Man) return;

            // Keep the previous submission as the lap-cross comparison. Arming
            // neither sends it again nor creates a new mirror expectation.
            int revision = _autoRevision;
            bool standby = Source == PitFuelControlSource.Stby;
            bool valid = !standby && ComputeRoundedTargetLitres() >= 0;
            if (stillCurrent?.Invoke() == false) return;
            Requests.CancelSelection();
            lock (_autoGate)
            {
                if (revision != _autoRevision) return;
                IsAutoModeActive = true;
                AutoArmed = valid;
                if (!valid) Source = PitFuelControlSource.Stby;
            }
            if (!valid && !standby)
            {
                _targetUnavailable?.Invoke();
                return;
            }
            PublishSelectionFeedback("Pit.FuelControl.ModeCycle", valid ? "AUTO REFUEL ARMED" : "AUTO REFUEL STBY");
        }

        internal bool TryCancelAuto(bool standbyOnly = false)
        {
            lock (_autoGate)
            {
                if (!IsAutoModeActive || (standbyOnly && NextSource(Source) != PitFuelControlSource.Stby))
                    return false;

                AutoArmed = false;
                IsAutoModeActive = standbyOnly;
                Source = PitFuelControlSource.Stby;
                LastSentFuelLitres = -1;
                TargetLitres = 0;
                TargetText = "0L";
                OverrideActive = _maxOverrideArmed = false;
                Fault = 0;
            }
            // Preserve attribution for commands already submitted. Native fill
            // selection remains authoritative outside AUTO.
            if (standbyOnly) PublishSelectionFeedback("Pit.FuelControl.SourceCycle", "FUEL SRC STBY");
            else PublishSelectionFeedback("Pit.FuelControl.ModeCycle", "AUTO REFUEL CANCELLED");
            return true;
        }

        private static string MaxCommand => string.Format("#fuel +{0}$", MaxFuelOvershootLitres);

        internal bool Adjust(int epoch, int delta, Func<double> readRequest, Func<bool> send)
        {
            return Requests.Adjust(epoch, delta, readRequest, send, () =>
            {
                // A new relative send supersedes an older numeric target. Keep any
                // independent fill-selector expectation until its own observation.
                _hasPendingOwnedRequestedFuelLitres = false;
                _suppressManualOverrideUntilUtc = DateTime.MinValue;
            });
        }

        internal void ApplyMaxZero(int epoch, Func<string, string, string, bool> send)
        {
            Requests.Apply(epoch, () => !IsAutoModeActive && !AutoArmed && !_hasPendingOwnedRequestedFuelLitres &&
                !_hasPendingOwnedFuelFillEnabled && DateTime.UtcNow >= _suppressManualOverrideUntilUtc,
                max => send("Pit.FuelControl.ApplyMaxZero", max ? MaxCommand : PitCommandEngine.FuelSetZeroCommand,
                    max ? "MAX REQUEST SENT" : "ZERO REQUEST SENT"));
        }

        internal void SetMax(PitFuelMaxSnapshot input, Func<string, string, string, bool> send)
        {
            const string action = "Pit.FuelControl.SetMax";
            if (input == null || IsAutoModeActive || AutoArmed || input.FuelEnabled != true ||
                input.AutoFuel != false || !input.ServiceClear)
                return;

            // Ordered comparisons also reject NaN. A stored request may exceed free space.
            if (!(input.Capacity > 0 && input.Capacity <= double.MaxValue &&
                  input.Fuel >= 0 && input.Fuel <= input.Capacity &&
                  input.Request >= 0 && input.Request <= double.MaxValue))
                return;

            // Send only when the entire source interval clears the full-tank limit.
            const double fullTolerance = 0.05;
            if (input.Fuel >= input.Capacity - fullTolerance ||
                !(input.Capacity - input.Fuel - fullTolerance > input.HeadroomUncertainty))
            {
                PublishSelectionFeedback(action, "FUEL MAX");
                return;
            }

            if (!Requests.Other(() => send(action, MaxCommand, "MAX REQUEST SENT"))) return;

            // Supersede only the old numeric target. Neither +500 nor headroom predicts PitSvFuel.
            // Keep the normal settle window, then let the existing MFD takeover logic decide.
            _hasPendingOwnedRequestedFuelLitres = false;
            _pendingOwnedRequestedFuelLitres = -1;
            _pendingOwnedRequestedFuelLitresQueuedUtc = DateTime.MinValue;
            _suppressManualOverrideUntilUtc = DateTime.UtcNow.AddMilliseconds(PluginSendSuppressionMs);
        }

        public void SetPush(Func<string, string, string, bool> send = null, Func<bool> stillCurrent = null) =>
            SetSource(PitFuelControlSource.Push, "Pit.FuelControl.SetPush", send, stillCurrent);
        public void SetNorm(Func<string, string, string, bool> send = null, Func<bool> stillCurrent = null) =>
            SetSource(PitFuelControlSource.Norm, "Pit.FuelControl.SetNorm", send, stillCurrent);
        public void SetSave(Func<string, string, string, bool> send = null, Func<bool> stillCurrent = null) =>
            SetSource(PitFuelControlSource.Save, "Pit.FuelControl.SetSave", send, stillCurrent);
        public void SetDataLive() => SetData(PitFuelControlData.Live, "Pit.FuelControl.SetDataLive");
        public void SetDataPlan() => SetData(PitFuelControlData.Plan, "Pit.FuelControl.SetDataPlan");
        public void CycleData() => SetData(Data == PitFuelControlData.Live ? PitFuelControlData.Plan : PitFuelControlData.Live, "Pit.FuelControl.CycleData");
        public void SetPlan() => SetData(PitFuelControlData.Plan, "Pit.FuelControl.SetPlan");

        public void OnLapCross()
        {
            int revision = _autoRevision;
            bool Current() => IsAutoModeActive && AutoArmed &&
                Source != PitFuelControlSource.Stby && revision == _autoRevision;
            bool RunStage(Func<bool> post)
            {
                // Serialize cancellation with one post, never with input reads or waits.
                lock (_autoGate) return Current() && post();
            }
            var send = AutoArmed ? _prepareSender(RunStage) : null;
            if (TryApplySuppressedState())
            {
                LogActionBlockedVerboseDebug("OnLapCross", "suppressed:" + ResolveSuppressionReason(_snapshotProvider()));
                return;
            }

            RefreshDerivedState();
            if (IsAutoModeActive || AutoArmed)
            {
                LogActionEntry("OnLapCross");
            }

            if (!IsAutoModeActive || !AutoArmed)
            {
                LogActionBlockedVerboseDebug("OnLapCross", "auto-not-armed");
                return;
            }

            if (Source == PitFuelControlSource.Stby)
            {
                LogActionBlockedVerboseDebug("OnLapCross", "source-stby");
                return;
            }

            int targetRounded = ComputeRoundedTargetLitres(Current);
            if (targetRounded < 0)
            {
                LogActionBlockedVerboseDebug("OnLapCross", "target-invalid");
                return;
            }

            if (targetRounded == LastSentFuelLitres)
            {
                LogActionBlockedVerboseDebug("OnLapCross", "lap-cross-no-material-delta");
                return;
            }

            if (send != null) SendCurrentTarget(send, out _, isAutoUpdate: true, stillCurrent: Current);
        }

        public void OnTelemetryTick()
        {
            int revision = Requests.BeginSample(out int? epoch);
            RefreshDerivedState();
            var snapshot = _snapshotProvider();
            var change = Requests.Observe(revision, epoch, snapshot, !IsAutoModeActive && !AutoArmed,
                _hasPendingOwnedRequestedFuelLitres || _hasPendingOwnedFuelFillEnabled ||
                DateTime.UtcNow < _suppressManualOverrideUntilUtc);
            if (change == PitFuelRequests.Mirror.Deferred) return;
            if (change != PitFuelRequests.Mirror.Normal)
            {
                // Even an exact echo could be a coincident driver edit. Park the
                // old source as before, without assigning blame or claiming delivery.
                ClearPendingOwnedMirrorExpectations();
                _suppressManualOverrideUntilUtc = DateTime.MinValue;
                if (change == PitFuelRequests.Mirror.External)
                    HandleExternalMirrorChange(true, true);
                else
                {
                    if (IsAutoModeActive) DisarmAutoAndForceStby(clearSuppressWindow: true);
                    Source = PitFuelControlSource.Stby;
                    AutoArmed = false;
                    if (change == PitFuelRequests.Mirror.Uncertain)
                        PublishSelectionFeedback("Pit.FuelControl.RequestChanged", "FUEL REQUEST CHANGED");
                }
                UpdateObservedExternalState(snapshot);
                Fault = 0;
                return;
            }

            if (snapshot == null)
            {
                Fault = 0;
                LogActionBlockedVerboseDebug("OnTelemetryTick", "snapshot-null");
                return;
            }

            if (DateTime.UtcNow < _suppressManualOverrideUntilUtc)
            {
                Fault = 0;
                UpdateObservedExternalState(snapshot);
                return;
            }

            if (snapshot.SuppressFuelControl)
            {
                Fault = 0;
                DisarmAutoAndForceStby(clearSuppressWindow: true);
                MaybeLogTelemetrySuppressed(snapshot);
                return;
            }

            if (_telemetrySuppressionActive)
            {
                _telemetrySuppressionActive = false;
                SimHub.Logging.Current.Info($"[LalaPlugin:PitFuelControl] telemetry suppression-cleared previousReason={_lastTelemetrySuppressionReason}");
            }

            double currentRequestedRawLitres = snapshot.TelemetryRequestedFuelLitres;
            int currentRequestedLitres = RoundUpLitres(currentRequestedRawLitres);
            bool currentFuelFillEnabled = snapshot.TelemetryFuelFillEnabled;
            bool remapAppliedThisTick = false;
            if (!_hasObservedRequestedFuelLitres || !_hasObservedFuelFillEnabled)
            {
                _hasObservedRequestedFuelLitres = true;
                _lastObservedRequestedFuelLitres = currentRequestedLitres;
                _hasObservedFuelFillEnabled = true;
                _lastObservedFuelFillEnabled = currentFuelFillEnabled;
                ExpireSatisfiedOwnedMirrorExpectations(currentRequestedLitres, currentFuelFillEnabled, requestedFuelChanged: false, fuelFillChanged: false);
            }
            else
            {
                bool requestedFuelChanged = currentRequestedLitres != _lastObservedRequestedFuelLitres;
                bool fuelFillChanged = currentFuelFillEnabled != _lastObservedFuelFillEnabled;
                _lastObservedRequestedFuelLitres = currentRequestedLitres;
                _lastObservedFuelFillEnabled = currentFuelFillEnabled;

                ExpireSatisfiedOwnedMirrorExpectations(currentRequestedLitres, currentFuelFillEnabled, requestedFuelChanged, fuelFillChanged);

                if (snapshot.IracingAutoFuelEnabled)
                {
                    LogActionBlockedInfo("OnTelemetryTick", "iracing-autofuel-ownership");
                    CancelAutoToStby("Pit.FuelControl.AutoFuelOwnership", "AUTO CANCELLED");
                    Fault = 0;
                    return;
                }

                if (requestedFuelChanged || fuelFillChanged)
                {
                    if (TryConsumeOwnedMirrorChange(currentRequestedLitres, currentFuelFillEnabled, requestedFuelChanged, fuelFillChanged))
                    {
                        LogActionBlockedVerboseDebug("OnTelemetryTick", "owned-mirror-consumed");
                    }
                    else
                    {
                        LogActionBlockedInfo("OnTelemetryTick", "external-mirror-change");
                        HandleExternalMirrorChange(currentFuelFillEnabled, requestedFuelChanged);
                        remapAppliedThisTick = true;
                    }
                }
            }

            if (remapAppliedThisTick)
            {
                Fault = 0;
                return;
            }

            if (TryHandleExpiredPendingOwnedRequest(currentRequestedRawLitres, currentRequestedLitres, currentFuelFillEnabled))
            {
                Fault = 0;
                return;
            }

            Fault = ComputeFault(snapshot, currentRequestedLitres);
        }

        public string SourceText => SourceToText(Source);
        public string DataText => DataToText(Data);
        public string ModeText => ModeToText(Mode);

        public bool TryClearExpiredPendingOwnedRequest(string reason)
        {
            var snapshot = _snapshotProvider();
            if (snapshot == null)
            {
                return false;
            }

            double currentRequestedRawLitres = snapshot.TelemetryRequestedFuelLitres;
            int currentRequestedLitres = RoundUpLitres(currentRequestedRawLitres);
            return TryApplyExpiredPendingOwnedRequest(
                currentRequestedRawLitres,
                currentRequestedLitres,
                snapshot.TelemetryFuelFillEnabled,
                reason);
        }

        private void SetSource(PitFuelControlSource requestedSource, string actionName,
            Func<string, string, string, bool> send, Func<bool> stillCurrent)
        {
            LogActionEntry(SourceToActionLabel(actionName));
            if (TryApplySuppressedState())
            {
                LogActionBlockedSuppressed(SourceToActionLabel(actionName));
                return;
            }

            RefreshDerivedState();
            PitFuelControlMode effectiveMode = ResolveEffectiveMode();
            if (effectiveMode == PitFuelControlMode.Off)
            {
                Source = PitFuelControlSource.Stby;
                AutoArmed = false;
                IsAutoModeActive = false;
                LogActionBlockedInfo(SourceToActionLabel(actionName), "off-hard-guard");
                return;
            }

            bool armed = AutoArmed;
            if (SendCurrentTarget(send, out bool attempted, false, actionName, requestedSource, stillCurrent)
                || stillCurrent?.Invoke() == false) return;

            // Preserve the armed direct-selection policy on actual transport failure.
            if (attempted && armed && AutoArmed) Source = requestedSource;
            else if (effectiveMode == PitFuelControlMode.Man) Source = PitFuelControlSource.Stby;
            RefreshDerivedState();
        }

        public void SetData(PitFuelControlData requestedData, string actionName, bool publishFeedback = true)
        {
            Requests.CancelSelection();
            string label = DataToActionLabel(actionName);
            LogActionEntry(label);
            Data = requestedData;
            Source = PitFuelControlSource.Stby;
            AutoArmed = false;
            LastSentFuelLitres = -1;
            OverrideActive = false;
            _maxOverrideArmed = false;
            ClearPendingOwnedMirrorExpectations();
            RefreshDerivedState();

            if (publishFeedback)
            {
                PublishSelectionFeedback(actionName, string.Format("FUEL DATA {0}", DataToText(Data)));
            }
        }

        private bool SendCurrentTarget(Func<string, string, string, bool> send, out bool attempted, bool isAutoUpdate, string actionNameOverride = null,
            PitFuelControlSource? proposed = null, Func<bool> stillCurrent = null)
        {
            attempted = false;
            RefreshDerivedState();
            if (ResolveEffectiveMode() == PitFuelControlMode.Off)
            {
                LogActionBlockedInfo(actionNameOverride ?? "SendCurrentTarget", "off-hard-guard");
                return false;
            }

            if ((proposed ?? Source) == PitFuelControlSource.Stby)
            {
                LogActionBlockedInfo(actionNameOverride ?? "SendCurrentTarget", "source-stby");
                return false;
            }

            var commandSource = proposed ?? Source;
            int roundedTarget = ComputeTargetForSource(commandSource, out double target, out string targetText,
                out var snapshot, isAutoUpdate ? stillCurrent : null);
            if (stillCurrent?.Invoke() == false) return false;
            if (roundedTarget < 0)
            {
                if (!isAutoUpdate) _targetUnavailable?.Invoke();
                LogActionBlockedInfo(actionNameOverride ?? "SendCurrentTarget", "target-invalid");
                return false;
            }

            if (isAutoUpdate && roundedTarget == LastSentFuelLitres) return false;
            bool useMax = OverrideActive;
            bool showMaxFeedback = IsMaxStyleFeedbackRequest(roundedTarget, snapshot, useMax);
            string commandText = useMax
                ? MaxCommand
                : string.Format("#fuel {0}$", roundedTarget);
            PitFuelControlMode feedbackMode = ResolveEffectiveMode();
            string feedback = BuildFeedbackText(isAutoUpdate, showMaxFeedback, roundedTarget, feedbackMode, commandSource);
            string actionName = !string.IsNullOrWhiteSpace(actionNameOverride)
                ? actionNameOverride.Trim()
                : (isAutoUpdate ? "Pit.FuelControl.AutoUpdate" : "Pit.FuelControl.SourceSet");

            if (stillCurrent?.Invoke() == false) return false;
            attempted = true;
            bool sent = (send ?? _prepareSender())?.Invoke(actionName, commandText, feedback) ?? false;
            if (stillCurrent?.Invoke() == false) return false;
            if (sent)
            {
                lock (_autoGate)
                {
                    if (isAutoUpdate && stillCurrent() == false) return false;
                    if (proposed.HasValue)
                    {
                        Source = proposed.Value;
                        TargetLitres = target;
                        TargetText = targetText;
                    }
                    LastSentFuelLitres = roundedTarget;
                    _suppressManualOverrideUntilUtc = DateTime.UtcNow.AddMilliseconds(PluginSendSuppressionMs);
                    UpdateObservedExternalState(snapshot);
                    QueueOwnedMirrorExpectation(roundedTarget, null);
                    if (!isAutoUpdate && IsAutoModeActive)
                    {
                        AutoArmed = true;
                    }
                }
            }
            else
            {
                LogActionBlockedInfo(actionName, "send-failed");
            }

            return sent;
        }

        private void PublishSelectionFeedback(string actionName, string message)
        {
            _feedbackPublisher?.Invoke(actionName, message, string.Empty);
        }

        private int ComputeRoundedTargetLitres(Func<bool> autoCurrent = null) =>
            ComputeTargetForSource(Source, out _, out _, out _, autoCurrent);

        private int ComputeTargetForSource(PitFuelControlSource source, out double target, out string text,
            out PitFuelControlSnapshot snapshot, Func<bool> autoCurrent = null)
        {
            snapshot = _snapshotProvider();
            lock (_autoGate)
            {
                // A cancellation during the host read also retires its MAX override.
                if (autoCurrent?.Invoke() == false)
                {
                    target = 0;
                    text = "0L";
                    return -1;
                }
                return ComputeTarget(source, snapshot, out target, out text);
            }
        }

        private int ComputeTarget(PitFuelControlSource source, PitFuelControlSnapshot snapshot,
            out double target, out string text)
        {
            target = 0.0;
            text = "0L";
            if (snapshot == null)
            {
                TargetLitres = 0.0;
                TargetText = "0L";
                OverrideActive = false;
                return -1;
            }

            double rawTarget = ResolveSourceTarget(snapshot, source);
            if (double.IsNaN(rawTarget) || double.IsInfinity(rawTarget)) return -1;
            target = ApplyTargetCaps(rawTarget, snapshot, out bool isMaxCapped);
            text = BuildTargetText(target, isMaxCapped);
            if (source == Source)
            {
                TargetLitres = target;
                TargetText = text;
            }

            bool canOverride = source == PitFuelControlSource.Push ||
                               source == PitFuelControlSource.Norm ||
                               source == PitFuelControlSource.Save;

            if (canOverride)
            {
                if (_maxOverrideArmed)
                {
                    if (snapshot.StopsRequiredToEnd < OverrideDisarmStopsThreshold)
                    {
                        _maxOverrideArmed = false;
                    }
                }
                else if (snapshot.StopsRequiredToEnd > OverrideArmStopsThreshold)
                {
                    _maxOverrideArmed = true;
                }
            }
            else
            {
                _maxOverrideArmed = false;
            }

            OverrideActive = canOverride && _maxOverrideArmed;

            double effectiveTargetRaw = OverrideActive
                ? Math.Max(0.0, snapshot.TankSpaceLitres)
                : Math.Max(0.0, rawTarget);
            double effectiveTarget = ApplyTargetCaps(effectiveTargetRaw, snapshot, out _);

            return RoundUpLitres(effectiveTarget);
        }

        private static int RoundUpLitres(double litres)
        {
            if (double.IsNaN(litres) || litres < 0.0)
            {
                return 0;
            }

            return (int)Math.Ceiling(litres);
        }

        private static bool IsMaxStyleFeedbackRequest(int requestedLitres, PitFuelControlSnapshot snapshot, bool useMaxOverride)
        {
            if (useMaxOverride)
            {
                return true;
            }

            if (snapshot == null)
            {
                return false;
            }

            if (double.IsNaN(snapshot.TankSpaceLitres) || double.IsInfinity(snapshot.TankSpaceLitres))
            {
                return false;
            }

            if (snapshot.TankSpaceLitres < 0.0)
            {
                return false;
            }

            int requestedSafe = Math.Max(0, requestedLitres);
            return requestedSafe > snapshot.TankSpaceLitres;
        }

        private void RefreshDerivedState()
        {
            var snapshot = _snapshotProvider();
            if (snapshot == null)
            {
                TargetLitres = 0.0;
                TargetText = "0L";
                OverrideActive = false;
                return;
            }

            if (snapshot.SuppressFuelControl)
            {
                DisarmAutoAndForceStby(clearSuppressWindow: true);
                TargetLitres = 0.0;
                TargetText = "0L";
                OverrideActive = false;
                return;
            }

            double raw = ResolveSourceTarget(snapshot, Source);
            if (double.IsNaN(raw) || double.IsInfinity(raw))
            {
                TargetLitres = 0;
                TargetText = "N/A";
                return;
            }
            TargetLitres = ApplyTargetCaps(raw, snapshot, out bool isMaxCapped);
            TargetText = BuildTargetText(TargetLitres, isMaxCapped);
        }

        private bool TryApplySuppressedState()
        {
            var snapshot = _snapshotProvider();
            if (snapshot == null || !snapshot.SuppressFuelControl)
            {
                return false;
            }

            DisarmAutoAndForceStby(clearSuppressWindow: true);
            TargetLitres = 0.0;
            TargetText = "0L";
            OverrideActive = false;
            return true;
        }

        private void DisarmAutoAndForceStby(bool clearSuppressWindow)
        {
            IsAutoModeActive = false;
            Source = PitFuelControlSource.Stby;
            AutoArmed = false;
            LastSentFuelLitres = -1;
            OverrideActive = false;
            _maxOverrideArmed = false;
            ClearObservedExternalState();
            if (clearSuppressWindow)
            {
                _suppressManualOverrideUntilUtc = DateTime.MinValue;
            }
        }

        private void CancelAutoToStby(string actionName, string message)
        {
            if (!IsAutoModeActive || !AutoArmed)
            {
                DisarmAutoAndForceStby(clearSuppressWindow: true);
                return;
            }

            DisarmAutoAndForceStby(clearSuppressWindow: true);
            PublishSelectionFeedback(actionName, message);
        }

        private void HandleExternalMirrorChange(bool currentFuelFillEnabled, bool requestedFuelChanged)
        {
            ClearPendingOwnedMirrorExpectations();

            if (IsAutoModeActive)
            {
                DisarmAutoAndForceStby(clearSuppressWindow: true);
                PublishSelectionFeedback("Pit.FuelControl.ExternalMirror", "AUTO REFUEL CANCELLED BY MFD");
                return;
            }

            IsAutoModeActive = false;
            AutoArmed = false;
            Source = PitFuelControlSource.Stby;
            if (!currentFuelFillEnabled)
            {
                PublishSelectionFeedback("Pit.FuelControl.ExternalMirror", "REFUEL SET OFF BY MFD");
                return;
            }

            if (requestedFuelChanged)
            {
                PublishSelectionFeedback("Pit.FuelControl.ExternalMirror", "FUEL CHANGED BY MFD");
                return;
            }

            PublishSelectionFeedback("Pit.FuelControl.ExternalMirror", "REFUEL SET ON BY MFD");
        }

        private void LogActionEntry(string actionName)
        {
            if (!IsVerboseDebugLoggingEnabled())
            {
                return;
            }

            var snapshot = _snapshotProvider();
            string targetText = snapshot == null ? "n/a" : TargetLitres.ToString("F2");
            string lastSentText = LastSentFuelLitres >= 0 ? LastSentFuelLitres.ToString() : "none";
            string suppressReason = ResolveSuppressionReason(snapshot);
            SimHub.Logging.Current.Info(
                $"[LalaPlugin:PitFuelControl] entry action={actionName} mode={ModeToText(ResolveEffectiveMode())} source={SourceToText(Source)} data={DataToText(Data)} autoArmed={AutoArmed} isAutoModeActive={IsAutoModeActive} suppressFuelControl={(snapshot != null && snapshot.SuppressFuelControl)} suppressReason={suppressReason} iracingAutoFuelEnabled={(snapshot != null && snapshot.IracingAutoFuelEnabled)} telemetryFuelFillEnabled={(snapshot != null && snapshot.TelemetryFuelFillEnabled)} targetLitres={targetText} overrideActive={OverrideActive} lastSentFuelLitres={lastSentText}");
        }

        private void LogActionBlockedInfo(string actionName, string reason)
        {
            if (IsAlwaysOnBlockedReason(reason) || ShouldLogVerboseDebugBlocked(actionName, reason))
            {
                SimHub.Logging.Current.Info($"[LalaPlugin:PitFuelControl] blocked action={actionName} reason={reason}");
            }
        }

        private void LogActionBlockedVerboseDebug(string actionName, string reason)
        {
            if (IsAlwaysOnBlockedReason(reason))
            {
                LogActionBlockedInfo(actionName, reason);
                return;
            }

            if (ShouldLogVerboseDebugBlocked(actionName, reason))
            {
                SimHub.Logging.Current.Info($"[LalaPlugin:PitFuelControl] blocked action={actionName} reason={reason}");
            }
        }

        private bool IsVerboseDebugLoggingEnabled()
        {
            return _verboseDebugLoggingEnabledProvider != null && _verboseDebugLoggingEnabledProvider();
        }

        private static bool IsAlwaysOnBlockedReason(string reason)
        {
            if (string.IsNullOrWhiteSpace(reason)) return false;
            string normalized = reason.Trim();
            return string.Equals(normalized, "send-failed", StringComparison.Ordinal) ||
                string.Equals(normalized, "target-invalid", StringComparison.Ordinal) ||
                string.Equals(normalized, "snapshot-null", StringComparison.Ordinal);
        }

        private bool ShouldLogVerboseDebugBlocked(string actionName, string reason)
        {
            if (!IsVerboseDebugLoggingEnabled())
            {
                return false;
            }

            string key = string.Format("{0}|{1}", actionName ?? string.Empty, reason ?? string.Empty);
            DateTime now = DateTime.UtcNow;
            if (!string.Equals(key, _lastVerboseDebugBlockedLogKey, StringComparison.Ordinal) ||
                (now - _lastVerboseDebugBlockedLogUtc).TotalSeconds >= 5.0)
            {
                _lastVerboseDebugBlockedLogKey = key;
                _lastVerboseDebugBlockedLogUtc = now;
                return true;
            }

            return false;
        }

        private static string SourceToActionLabel(string actionName)
        {
            if (string.Equals(actionName, "Pit.FuelControl.SetPush", StringComparison.Ordinal))
            {
                return "SetPush";
            }

            if (string.Equals(actionName, "Pit.FuelControl.SetNorm", StringComparison.Ordinal))
            {
                return "SetNorm";
            }

            if (string.Equals(actionName, "Pit.FuelControl.SetSave", StringComparison.Ordinal))
            {
                return "SetSave";
            }

            return actionName ?? "SetSource";
        }

        private static string DataToActionLabel(string actionName)
        {
            if (string.Equals(actionName, "Pit.FuelControl.SetDataLive", StringComparison.Ordinal))
            {
                return "SetDataLive";
            }

            if (string.Equals(actionName, "Pit.FuelControl.SetDataPlan", StringComparison.Ordinal))
            {
                return "SetDataPlan";
            }

            if (string.Equals(actionName, "Pit.FuelControl.CycleData", StringComparison.Ordinal))
            {
                return "CycleData";
            }

            if (string.Equals(actionName, "Pit.FuelControl.SetPlan", StringComparison.Ordinal))
            {
                return "SetPlan";
            }

            return actionName ?? "SetData";
        }

        private static double ApplyTargetCaps(double targetLitres, PitFuelControlSnapshot snapshot, out bool isMaxCapped)
        {
            isMaxCapped = false;
            double nonNegative = Math.Max(0.0, targetLitres);
            if (snapshot == null)
            {
                return nonNegative;
            }

            double maxTank = snapshot.MaxTankLitres;
            bool hasValidMaxTank = !double.IsNaN(maxTank) && !double.IsInfinity(maxTank) && maxTank > 0.0;
            if (!hasValidMaxTank)
            {
                return nonNegative;
            }

            if (nonNegative > maxTank)
            {
                isMaxCapped = true;
                return maxTank;
            }

            return nonNegative;
        }

        private static string BuildTargetText(double targetLitres, bool isMaxCapped)
        {
            int wholeLitres = RoundUpLitres(Math.Max(0.0, targetLitres));
            return isMaxCapped
                ? string.Concat(wholeLitres.ToString(), "L MAX")
                : string.Concat(wholeLitres.ToString(), "L");
        }

        private static string ResolveSuppressionReason(PitFuelControlSnapshot snapshot)
        {
            if (snapshot == null)
            {
                return "snapshot-null";
            }

            if (string.IsNullOrWhiteSpace(snapshot.SuppressFuelControlReason))
            {
                return "unknown";
            }

            return snapshot.SuppressFuelControlReason.Trim();
        }

        private void LogActionBlockedSuppressed(string actionName)
        {
            string reason = ResolveSuppressionReason(_snapshotProvider());
            LogActionBlockedInfo(actionName, "suppressed:" + reason);
        }

        private void MaybeLogTelemetrySuppressed(PitFuelControlSnapshot snapshot)
        {
            string reason = ResolveSuppressionReason(snapshot);
            DateTime now = DateTime.UtcNow;
            bool reasonChanged = !string.Equals(_lastTelemetrySuppressionReason, reason, StringComparison.Ordinal);
            bool dueForThrottleLog = now >= _lastTelemetrySuppressionLogUtc.AddSeconds(5);
            if (!_telemetrySuppressionActive || reasonChanged || dueForThrottleLog)
            {
                LogActionBlockedInfo("OnTelemetryTick", "suppressed:" + reason);
                _lastTelemetrySuppressionLogUtc = now;
                _lastTelemetrySuppressionReason = reason;
            }

            _telemetrySuppressionActive = true;
        }

        private void UpdateObservedExternalState(PitFuelControlSnapshot snapshot)
        {
            if (snapshot == null)
            {
                return;
            }

            _hasObservedRequestedFuelLitres = true;
            _lastObservedRequestedFuelLitres = RoundUpLitres(snapshot.TelemetryRequestedFuelLitres);
            _hasObservedFuelFillEnabled = true;
            _lastObservedFuelFillEnabled = snapshot.TelemetryFuelFillEnabled;
            ExpireSatisfiedOwnedMirrorExpectations(_lastObservedRequestedFuelLitres, _lastObservedFuelFillEnabled, requestedFuelChanged: false, fuelFillChanged: false);
        }

        private void ClearObservedExternalState()
        {
            _hasObservedRequestedFuelLitres = false;
            _lastObservedRequestedFuelLitres = -1;
            _hasObservedFuelFillEnabled = false;
            _lastObservedFuelFillEnabled = false;
            _hasPendingOwnedRequestedFuelLitres = false;
            _pendingOwnedRequestedFuelLitres = -1;
            _pendingOwnedRequestedFuelLitresQueuedUtc = DateTime.MinValue;
            _hasPendingOwnedFuelFillEnabled = false;
            _pendingOwnedFuelFillEnabled = false;
        }

        private void QueueOwnedMirrorExpectation(int? requestedFuelLitres, bool? fuelFillEnabled)
        {
            if (requestedFuelLitres.HasValue)
            {
                _hasPendingOwnedRequestedFuelLitres = true;
                _pendingOwnedRequestedFuelLitres = Math.Max(0, requestedFuelLitres.Value);
                _pendingOwnedRequestedFuelLitresQueuedUtc = DateTime.UtcNow;
            }

            if (fuelFillEnabled.HasValue)
            {
                _hasPendingOwnedFuelFillEnabled = true;
                _pendingOwnedFuelFillEnabled = fuelFillEnabled.Value;
            }
        }

        private void ClearPendingOwnedMirrorExpectations()
        {
            _hasPendingOwnedRequestedFuelLitres = false;
            _pendingOwnedRequestedFuelLitres = -1;
            _pendingOwnedRequestedFuelLitresQueuedUtc = DateTime.MinValue;
            _hasPendingOwnedFuelFillEnabled = false;
            _pendingOwnedFuelFillEnabled = false;
        }

        private bool TryHandleExpiredPendingOwnedRequest(double currentRequestedRawLitres, int currentRequestedLitres, bool currentFuelFillEnabled)
        {
            return TryApplyExpiredPendingOwnedRequest(
                currentRequestedRawLitres,
                currentRequestedLitres,
                currentFuelFillEnabled,
                "telemetry");
        }

        private bool TryApplyExpiredPendingOwnedRequest(double currentRequestedRawLitres, int currentRequestedLitres, bool currentFuelFillEnabled, string reason)
        {
            if (!IsPendingOwnedRequestExpired(currentRequestedRawLitres, currentRequestedLitres))
            {
                return false;
            }

            string safeReason = string.IsNullOrWhiteSpace(reason) ? "unspecified" : reason.Trim();
            SimHub.Logging.Current.Info(
                $"[LalaPlugin:PitFuelControl] stale owned fuel request expired reason={safeReason} pending={_pendingOwnedRequestedFuelLitres} current={currentRequestedLitres} ageMs={(DateTime.UtcNow - _pendingOwnedRequestedFuelLitresQueuedUtc).TotalMilliseconds:F0}");
            HandleExternalMirrorChange(currentFuelFillEnabled, requestedFuelChanged: true);
            Fault = 0;
            return true;
        }

        private bool IsPendingOwnedRequestExpired(double currentRequestedRawLitres, int currentRequestedLitres)
        {
            if (!_hasPendingOwnedRequestedFuelLitres)
            {
                return false;
            }

            if (_pendingOwnedRequestedFuelLitresQueuedUtc == DateTime.MinValue)
            {
                _pendingOwnedRequestedFuelLitresQueuedUtc = DateTime.UtcNow;
                return false;
            }

            if (DateTime.UtcNow < _suppressManualOverrideUntilUtc)
            {
                return false;
            }

            if (DateTime.UtcNow < _pendingOwnedRequestedFuelLitresQueuedUtc.AddMilliseconds(PendingOwnedRequestConfirmationMs))
            {
                return false;
            }

            if (double.IsNaN(currentRequestedRawLitres) || double.IsInfinity(currentRequestedRawLitres) || currentRequestedRawLitres < 0.0)
            {
                return false;
            }

            if (currentRequestedLitres == _pendingOwnedRequestedFuelLitres)
            {
                _hasPendingOwnedRequestedFuelLitres = false;
                _pendingOwnedRequestedFuelLitres = -1;
                _pendingOwnedRequestedFuelLitresQueuedUtc = DateTime.MinValue;
                return false;
            }

            return true;
        }

        private void ExpireSatisfiedOwnedMirrorExpectations(int currentRequestedLitres, bool currentFuelFillEnabled, bool requestedFuelChanged, bool fuelFillChanged)
        {
            if (!requestedFuelChanged && _hasPendingOwnedRequestedFuelLitres && currentRequestedLitres == _pendingOwnedRequestedFuelLitres)
            {
                _hasPendingOwnedRequestedFuelLitres = false;
                _pendingOwnedRequestedFuelLitres = -1;
                _pendingOwnedRequestedFuelLitresQueuedUtc = DateTime.MinValue;
            }

            if (!fuelFillChanged && _hasPendingOwnedFuelFillEnabled && currentFuelFillEnabled == _pendingOwnedFuelFillEnabled)
            {
                _hasPendingOwnedFuelFillEnabled = false;
                _pendingOwnedFuelFillEnabled = false;
            }
        }

        private bool TryConsumeOwnedMirrorChange(int currentRequestedLitres, bool currentFuelFillEnabled, bool requestedFuelChanged, bool fuelFillChanged)
        {
            bool requestedOwned = !requestedFuelChanged;
            bool fuelFillOwned = !fuelFillChanged;

            if (requestedFuelChanged && _hasPendingOwnedRequestedFuelLitres && currentRequestedLitres == _pendingOwnedRequestedFuelLitres)
            {
                requestedOwned = true;
                _hasPendingOwnedRequestedFuelLitres = false;
                _pendingOwnedRequestedFuelLitres = -1;
                _pendingOwnedRequestedFuelLitresQueuedUtc = DateTime.MinValue;
            }

            if (fuelFillChanged && _hasPendingOwnedFuelFillEnabled && currentFuelFillEnabled == _pendingOwnedFuelFillEnabled)
            {
                fuelFillOwned = true;
                _hasPendingOwnedFuelFillEnabled = false;
                _pendingOwnedFuelFillEnabled = false;
            }

            return requestedOwned && fuelFillOwned;
        }

        private PitFuelControlMode ResolveEffectiveMode()
        {
            if (IsAutoModeActive)
            {
                return PitFuelControlMode.Auto;
            }

            var snapshot = _snapshotProvider();
            bool fuelEnabled = snapshot != null && snapshot.TelemetryFuelFillEnabled;
            return fuelEnabled ? PitFuelControlMode.Man : PitFuelControlMode.Off;
        }

        private int ComputeFault(PitFuelControlSnapshot snapshot, int currentRequestedLitres)
        {
            if (snapshot == null || snapshot.SuppressFuelControl)
            {
                return 0;
            }

            bool modeFault = false;
            PitFuelControlMode mode = ResolveEffectiveMode();
            if (mode == PitFuelControlMode.Off)
            {
                modeFault = snapshot.TelemetryFuelFillEnabled;
            }
            else if (mode == PitFuelControlMode.Man)
            {
                modeFault = !snapshot.TelemetryFuelFillEnabled;
            }
            else if (mode == PitFuelControlMode.Auto)
            {
                modeFault = !snapshot.TelemetryFuelFillEnabled;
            }

            bool requestFault = false;
            bool ownershipActive = IsAutoModeActive || AutoArmed;
            if (ownershipActive && _hasPendingOwnedRequestedFuelLitres)
            {
                requestFault = currentRequestedLitres != _pendingOwnedRequestedFuelLitres;
            }

            int value = 0;
            if (modeFault)
            {
                value |= 1;
            }

            if (requestFault)
            {
                value |= 2;
            }

            return value;
        }

        private static double ResolveSourceTarget(PitFuelControlSnapshot snapshot, PitFuelControlSource source)
        {
            switch (source)
            {
                case PitFuelControlSource.Push:
                    return Math.Max(0.0, snapshot.TargetPushLitres);
                case PitFuelControlSource.Norm:
                    return Math.Max(0.0, snapshot.TargetNormLitres);
                case PitFuelControlSource.Save:
                    return Math.Max(0.0, snapshot.TargetSaveLitres);
                default:
                    return 0.0;
            }
        }

        private static string BuildFeedbackText(bool isAutoUpdate, bool showMaxFeedback, int roundedTarget,
            PitFuelControlMode feedbackMode, PitFuelControlSource source)
        {
            string sourceText = SourceToText(source);
            bool autoStyleFeedback = feedbackMode == PitFuelControlMode.Auto;

            if (isAutoUpdate)
            {
                return showMaxFeedback
                    ? string.Format("AUTO FUEL {0}L >MAX", roundedTarget)
                    : string.Format("AUTO FUEL {0}L", roundedTarget);
            }

            if (showMaxFeedback)
            {
                return autoStyleFeedback
                    ? string.Format("AUTO FUEL {0}L >MAX", roundedTarget)
                    : string.Format("{0} {1}L >MAX SENT", sourceText, roundedTarget);
            }

            return autoStyleFeedback
                ? string.Format("AUTO REFUEL SET {0} {1}L", sourceText, roundedTarget)
                : string.Format("{0} {1}L SENT", sourceText, roundedTarget);
        }

        private static PitFuelControlSource NextSource(PitFuelControlSource current)
        {
            switch (current)
            {
                case PitFuelControlSource.Norm:
                    return PitFuelControlSource.Push;
                case PitFuelControlSource.Push:
                    return PitFuelControlSource.Save;
                case PitFuelControlSource.Save:
                    return PitFuelControlSource.Stby;
                case PitFuelControlSource.Stby:
                default:
                    return PitFuelControlSource.Norm;
            }
        }

        private static string SourceToText(PitFuelControlSource source)
        {
            switch (source)
            {
                case PitFuelControlSource.Push: return "PUSH";
                case PitFuelControlSource.Norm: return "NORM";
                case PitFuelControlSource.Save: return "SAVE";
                case PitFuelControlSource.Stby: return "STBY";
                default: return "PUSH";
            }
        }

        private static string DataToText(PitFuelControlData data)
        {
            return data == PitFuelControlData.Plan ? "PLAN" : "LIVE";
        }

        private static string ModeToText(PitFuelControlMode mode)
        {
            switch (mode)
            {
                case PitFuelControlMode.Off: return "OFF";
                case PitFuelControlMode.Man: return "MAN";
                case PitFuelControlMode.Auto: return "AUTO";
                default: return "OFF";
            }
        }
    }
}
