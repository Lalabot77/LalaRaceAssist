using System;
using System.Diagnostics;

namespace LaunchPlugin
{
    // Evidence publication. No command, persistence or operational permission.
    internal sealed partial class RecoveryAuthority
    {
        internal enum Mode { Unknown, Live, Replay, Record, Fault }
        internal enum Status { Unknown, Absent, Present, Fault }

        [Flags]
        internal enum Block
        {
            None = 0, Inactive = 1, Pending = 2, WrongFrame = 4, MissingData = 8, Host = 16,
            Conflict = 32, Playback = 64, Pause = 128, Seek = 256, Restore = 512, Subject = 1024,
            Continuity = 2048, Seed = 4096, CallbackExpired = 8192, AdvanceExpired = 16384,
            Clock = 32768, Provider = 65536, Fault = 131072, Race = 262144
        }

        internal readonly struct Callback
        {
            internal readonly object Lifetime;
            internal readonly long Sequence;

            internal Callback(object lifetime, long sequence)
            {
                Lifetime = lifetime;
                Sequence = sequence;
            }
        }

        // Unknown is distinct from a successful observation of no replay status.
        // Manager and recording IDs represent source lifetimes, never SDK objects.
        internal readonly struct Transport
        {
            internal readonly bool Running, HasFrame;
            internal readonly Mode Normalized, Before, After;
            internal readonly Status ReplayStatus;
            internal readonly long Manager, Recording;
            internal readonly bool? Paused, Seeking, Restoring, Continuous, Race;

            internal Transport(bool running, bool hasFrame, Mode normalized,
                Mode before = Mode.Unknown, Mode after = Mode.Unknown, Status status = Status.Unknown,
                long manager = 0, long recording = 0, bool? paused = null, bool? seeking = null,
                bool? restoring = null, bool? continuous = null, bool? race = null)
            {
                Running = running;
                HasFrame = hasFrame;
                Normalized = normalized;
                Before = before;
                After = after;
                ReplayStatus = status;
                Manager = manager;
                Recording = recording;
                Paused = paused;
                Seeking = seeking;
                Restoring = restoring;
                Continuous = continuous;
                Race = race;
            }
        }

        internal static Mode ParseMode(string mode)
        {
            switch (mode)
            {
                case "Live": return Mode.Live;
                case "Replay": return Mode.Replay;
                case "Record": return Mode.Record;
                default: return Mode.Unknown;
            }
        }

        // Copy the resolver's subject. Do not retain a mutable frame in the returned observation.
        internal readonly struct Subject
        {
            internal readonly string Event, Entry, Number;
            internal readonly int Generation;
            internal readonly int? Team, Player, DriverIndex, Local, Active, SessionState;
            internal readonly bool? TeamRace, Driving, Spectating, Replay, Playback, IsReplay;
            internal readonly double? Time;
            internal readonly Mode DataCore;
            internal readonly long Advanced;
            internal readonly bool SourceFault, InvalidDriverIndex, IsReplayUnsupported;

            internal Subject(EngineerFrame f)
            {
                Event = f.Event;
                Entry = f.Entry;
                Number = f.Number;
                Generation = f.Generation;
                Team = f.Team;
                Player = f.Player;
                DriverIndex = f.DriverIndex;
                Local = f.Local;
                Active = f.Active;
                SessionState = f.SessionState;
                TeamRace = f.TeamRace;
                Driving = f.Driving;
                Spectating = f.Spectating;
                Replay = f.Replay;
                Playback = f.SimulatorPlayback;
                IsReplay = f.DataCoreIsReplay;
                IsReplayUnsupported = f.IsReplayUnsupported;
                DataCore = ParseMode(f.DataCoreMode);
                Time = f.Time;
                Advanced = f.Received;
                SourceFault = f.SourceFault;
                InvalidDriverIndex = f.InvalidDriverIndex;
            }

            internal bool SameSubject(EngineerFrame f) =>
                IsReplayUnsupported == f.IsReplayUnsupported &&
                Event == f.Event && Entry == f.Entry && Generation == f.Generation && Number == f.Number &&
                Player == f.Player && DriverIndex == f.DriverIndex && Team == f.Team && TeamRace == f.TeamRace &&
                Active == f.Active && Local == f.Local && Driving == f.Driving && Spectating == f.Spectating &&
                SessionState == f.SessionState;

            internal bool Unchanged(EngineerFrame f) => SameSubject(f) && Time == f.Time &&
                Advanced == f.Received && Replay == f.Replay && Playback == f.SimulatorPlayback &&
                SourceFault == f.SourceFault && InvalidDriverIndex == f.InvalidDriverIndex &&
                IsReplay == f.DataCoreIsReplay && DataCore == ParseMode(f.DataCoreMode);

            internal Block Check(Transport source)
            {
                Block reasons = Block.None;
                if (!source.Running || !source.HasFrame) reasons |= Block.MissingData;
                if (source.Before != Mode.Live || source.After != Mode.Live || source.Manager <= 0 ||
                    source.ReplayStatus != Status.Absent || source.Normalized != Mode.Live ||
                    DataCore != Mode.Live || Replay != false ||
                    (IsReplayUnsupported ? IsReplay.HasValue : IsReplay != false)) reasons |= Block.Host;

                bool live = source.Before == Mode.Live || source.After == Mode.Live ||
                    source.Normalized == Mode.Live || DataCore == Mode.Live || IsReplay == false || Replay == false;
                bool replay = source.Before == Mode.Replay || source.After == Mode.Replay ||
                    source.Normalized == Mode.Replay || DataCore == Mode.Replay || IsReplay == true ||
                    Replay == true || source.ReplayStatus == Status.Present;
                if ((live && replay) || source.Before != source.After) reasons |= Block.Conflict;
                if (SourceFault || source.Before == Mode.Fault || source.After == Mode.Fault || source.Normalized == Mode.Fault ||
                    source.ReplayStatus == Status.Fault) reasons |= Block.Fault;
                if (Playback != false) reasons |= Block.Playback;
                if (source.Paused != false) reasons |= Block.Pause;
                if (source.Seeking != false) reasons |= Block.Seek;
                if (source.Restoring != false) reasons |= Block.Restore;
                if (source.Continuous != true) reasons |= Block.Continuity;
                if (source.Race != true) reasons |= Block.Race;

                // Entry was built and verified by EngineerContext from the unique indexed roster.
                if (Generation <= 0 || Event == null || !Event.StartsWith("live-", StringComparison.Ordinal) ||
                    string.IsNullOrEmpty(Entry) ||
                    string.IsNullOrWhiteSpace(Number) || TeamRace != true || SessionState != 4 ||
                    !(Team > 0 && Local > 0 && Active > 0 && Player >= 0 && Player < 64) ||
                    InvalidDriverIndex || (DriverIndex.HasValue && DriverIndex != Player) ||
                    !Driving.HasValue || !Spectating.HasValue ||
                    (Driving == true && (Spectating == true || Local != Active)) ||
                    !(Time >= 0 && Time < double.PositiveInfinity)) reasons |= Block.Subject;
                // Recheck the copied key only on an otherwise complete candidate.
                if (reasons == Block.None && Entry != Team + "-" + Number) reasons |= Block.Subject;
                return reasons;
            }
        }

        internal readonly struct Observation
        {
            internal readonly Callback Callback;
            internal readonly long Received, AsOf;
            internal readonly Transport Source;
            internal readonly Subject Frame;
            internal readonly Block Reasons;
            // Reference equality only. A number or an earlier provider cannot reproduce this interval.
            internal readonly object Interval;
            internal bool Qualified => Interval != null && Reasons == Block.None;

            internal Observation(Callback callback, long received, long asOf, Transport source,
                Subject frame, Block reasons, object interval)
            {
                Callback = callback;
                Received = received;
                AsOf = asOf;
                Source = source;
                Frame = frame;
                Reasons = reasons;
                Interval = reasons == Block.None ? interval : null;
            }
        }

        private readonly object _sync = new object();
        private readonly Func<long> _timestamp;
        private readonly long _expiry = Stopwatch.Frequency * EngineerFrame.FreshSeconds;
        private object _provider, _lifetime, _interval;
        private long _sequence, _started, _received, _lastTick;
        private bool _pending;
        private Block _block = Block.Inactive;
        private Transport _source;
        private Subject _subject;
        private EngineerFrame _frame;

        internal RecoveryAuthority() : this(Stopwatch.GetTimestamp) { }
        internal RecoveryAuthority(Func<long> timestamp) { _timestamp = timestamp; }

        internal void Start(object provider)
        {
            lock (_sync)
            {
                Reset(Block.Inactive);
                if (provider == null) return;
                _provider = provider;
                _lifetime = new object();
            }
        }

        internal void End()
        {
            lock (_sync) Reset(Block.Inactive);
        }

        private void Reset(Block why)
        {
            _provider = _lifetime = _interval = null;
            _pending = false;
            _sequence = _started = _received = _lastTick = 0;
            _frame = null;
            _source = default;
            _subject = default;
            _block = why;
        }

        private bool SampleClock()
        {
            long now = _timestamp();
            if (now < _lastTick)
            {
                Reset(Block.Clock);
                return false;
            }
            _lastTick = now;
            return true;
        }

        private Block Age(long received, long advanced)
        {
            if (advanced < 0 || advanced > _lastTick) return Block.Clock;
            return (_lastTick - received >= _expiry ? Block.CallbackExpired : Block.None) |
                (_lastTick - advanced >= _expiry ? Block.AdvanceExpired : Block.None);
        }

        // Mark the previous result unavailable before any SDK reads. Nothing calls the host under _sync.
        internal Callback Begin(object provider)
        {
            lock (_sync)
            {
                if (_lifetime == null) return default;
                if (!ReferenceEquals(_provider, provider) || _sequence == long.MaxValue)
                {
                    Reset(Block.Provider);
                    return default;
                }
                if (!SampleClock()) return default;
                // Check outgoing deadlines even when nobody read during the silent interval.
                if (_pending || Age(_received, _subject.Advanced) != Block.None) _interval = null;
                _started = _lastTick;
                _pending = true;
                return new Callback(_lifetime, ++_sequence);
            }
        }

        internal void Publish(Callback callback, EngineerFrame frame, Transport source)
        {
            lock (_sync)
            {
                if (!_pending || callback.Lifetime != _lifetime || callback.Sequence != _sequence ||
                    !SampleClock()) return;
                _pending = false;
                // Collection itself may have straddled either outgoing deadline.
                if (_interval != null && (Age(_received, _subject.Advanced) != Block.None ||
                    !_subject.Unchanged(_frame))) _interval = null;
                _received = _started;
                if (frame == null || frame.CallbackLifetime != _lifetime || frame.CallbackSequence != _sequence)
                {
                    _interval = null;
                    _frame = null;
                    _block = Block.WrongFrame;
                    return;
                }

                var next = new Subject(frame);
                bool seeded = _block == Block.Seed;
                _block = next.Check(source) | Age(_received, next.Advanced);
                if (_interval != null && _subject.SameSubject(frame) &&
                    (next.Time == _subject.Time ? next.Advanced != _subject.Advanced : next.Advanced < _received))
                    _block |= Block.Continuity;
                if (_block != Block.None) _interval = null;
                else if (_interval == null || !_subject.SameSubject(frame) ||
                    _source.Manager != source.Manager || _source.Recording != source.Recording ||
                    next.Time < _subject.Time || next.Time - _subject.Time > 2)
                {
                    _interval = new object();
                    _block = Block.Seed;
                }
                else if (next.Time == _subject.Time && seeded) _block = Block.Seed;

                _frame = frame;
                _source = source;
                _subject = next;
            }
        }

        internal Observation ReadFor(EngineerFrame frame)
        {
            lock (_sync)
            {
                if (_lifetime == null || !SampleClock()) return Denied(_block);
                if (_pending) return Denied(Block.Pending);
                if (_frame == null) return Denied(_block);
                if (!ReferenceEquals(frame, _frame)) return Denied(Block.WrongFrame);
                if (!_subject.Unchanged(frame))
                {
                    _block |= Block.Subject;
                    _interval = null;
                }
                return new Observation(new Callback(_lifetime, _sequence), _received, _lastTick, _source,
                    _subject, _block | Age(_received, _subject.Advanced), _interval);
            }
        }

        private Observation Denied(Block why) =>
            new Observation(default, 0, _lastTick, default, default, why, null);
    }
}
