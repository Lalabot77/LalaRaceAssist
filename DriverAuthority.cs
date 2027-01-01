namespace LaunchPlugin
{
    internal sealed class DriverAuthority
    {
        private bool _interrupted;
        private int _generation;
        private int _authorityEpoch;
        private bool _zeroSeat, _zeroAdvanced;
        internal bool ResetPitControls { get; private set; }
        private readonly object _sync = new object();
        private EngineerFrame _frame = new EngineerFrame();
        internal bool Samples { get; private set; }
        internal bool Controls { get; private set; }
        internal bool CanLearnProfile
        {
            get
            {
                lock (_sync) return Samples && _frame.Fresh && _frame.Replay == false &&
                    _frame.SimulatorPlayback == false && _frame.GamePlayback == false;
            }
        }
        internal bool CanConfigure { get { lock (_sync) return Controls || _frame.Status == "Offline"; } }
        internal bool CanConfigureTyreAuto
        {
            get { lock (_sync) return _frame.Transient ? CommandGeneration().HasValue : CanConfigure; }
        }
        internal bool Revoked { get; private set; }

        internal void Observe(EngineerFrame frame)
        {
            lock (_sync) ObserveLocked(frame);
        }

        private void ObserveLocked(EngineerFrame frame)
        {
            // Read-only identity does not need a seat. Never infer a driver from solo playback.
            bool owner = frame.Fresh && frame.Local > 0 && frame.Local == frame.Active && frame.Spectating == false;
            bool controls = frame.Replay.HasValue && !frame.ObservationBlocked && owner;
            bool samples = controls && frame.Driving == true;
            bool changed = _generation != frame.Generation;
            Revoked = (Controls && (!controls || changed)) || (Samples && !samples);
            // Silence can expire the outgoing frame without any intervening observation
            // or command check. Never let an in-flight ticket bridge that gap.
            bool recovered = _frame.Bound && !_frame.Fresh && frame.Fresh;
            // Anonymous sessions need both a verified seat and an advancing sample
            // inside this observation. A menu, paused host or broken seat starts over.
            bool zeroSeat = frame.SessionId == 0 && frame.SubSessionId == 0 && samples &&
                frame.CommandHostVerified && frame.Replay == false && frame.GamePlayback == false &&
                frame.SimulatorPlayback == false && frame.DriverIndex == frame.Player && frame.Player.HasValue &&
                frame.Car != null && frame.TrackKey != null && frame.SessionState > 0;
            bool retire = changed || Revoked || recovered || zeroSeat != _zeroSeat || _frame.Spectating != frame.Spectating ||
                _frame.Active != frame.Active || _frame.Local != frame.Local ||
                _frame.CommandHostVerified != frame.CommandHostVerified || _frame.HostMode != frame.HostMode ||
                _frame.Replay != frame.Replay || _frame.Bound != frame.Bound ||
                _frame.SimulatorPlayback != frame.SimulatorPlayback || _frame.Player != frame.Player ||
                _frame.SessionId != frame.SessionId || _frame.SubSessionId != frame.SubSessionId;
            if (retire) _authorityEpoch++;
            ResetPitControls = Revoked || (retire && (_frame.Transient || frame.Transient));
            _zeroAdvanced = zeroSeat && !retire && (_zeroAdvanced || frame.Time > _frame.Time);
            _zeroSeat = zeroSeat;
            if (changed) _interrupted = false;
            if (!samples && frame.SessionState >= 4) _interrupted = true;
            _generation = frame.Generation;
            Samples = samples;
            Controls = controls;
            _frame = frame;
        }

        internal bool AcceptCrossing(bool crossed)
        {
            if (!crossed || !Samples) return false;
            if (!_interrupted) return true;
            _interrupted = false;
            return false;
        }

        internal bool RunWhileCurrent(int epoch, System.Func<bool> stage)
        {
            // Serialize just the immediate post with revocation. Never hold this lock over a delay.
            lock (_sync) return CommandGeneration() == epoch && stage();
        }

        internal int? CustomMessageGeneration()
        {
            lock (_sync) return _frame.Transient ? null : CommandGeneration();
        }

        internal int? CommandGeneration()
        {
            lock (_sync)
            {
                var f = _frame;
                bool identity = (f.SessionId > 0 && f.SubSessionId > 0) ||
                    (f.SessionId == 0 && f.SubSessionId == 0 && _zeroAdvanced);
                if (!identity || !Controls || !f.CommandHostVerified || f.Replay != false || f.SimulatorPlayback != false ||
                    !f.Fresh || f.Spectating != false ||
                    !(f.Local > 0 && f.Active == f.Local)) return null;
                return _authorityEpoch;
            }
        }
    }
}
