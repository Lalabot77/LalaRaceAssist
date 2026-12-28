namespace LaunchPlugin
{
    // A lost seat can collapse scalar lane and stall flags before the team car leaves.
    internal sealed class PitObservation
    {
        private int _generation;
        private bool _team;
        private bool _disputed;
        internal bool Lane { get; private set; }
        internal bool Learn { get; private set; } = true;

        // Keep the driver's normal display signal except during a disputed team transition.
        internal bool DisplayLane(bool raw) => _team && !Learn ? Lane : raw;

        internal bool AllowsFuelAdvice(EngineerFrame frame) =>
            !frame.ObserverFuelUnavailable && (Learn || frame.SessionState < 4);

        internal void Update(EngineerFrame frame, bool scalarLane, bool? indexedLane, double speedKph)
        {
            if (_generation != frame.Generation || frame.Status == "Offline")
            {
                _generation = frame.Generation;
                _team = Lane = _disputed = false;
            }
            if (frame.TeamRace.HasValue) _team = frame.TeamRace.Value;
            if (frame.ModeOnlyLive)
            {
                Learn = false;
                return;
            }
            if (!_team)
            {
                Lane = scalarLane;
                Learn = true;
                return;
            }

            bool authorised = frame.Fresh && frame.Driving == true;
            if (!authorised && (Lane || scalarLane || indexedLane == true)) _disputed = true;
            bool observed = authorised ? scalarLane : indexedLane ?? scalarLane;
            if (Lane && !observed && _disputed &&
                (!frame.Fresh || indexedLane != false || !(speedKph > 0)))
                observed = true;

            Learn = authorised && !_disputed;
            Lane = observed;
            if (!Lane && indexedLane == false && frame.Fresh) _disputed = false;
        }
    }
}
