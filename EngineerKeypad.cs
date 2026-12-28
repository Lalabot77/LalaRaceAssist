using System;
using System.Globalization;

namespace LaunchPlugin
{
    internal sealed partial class EngineerSession
    {
        // Shared by the local tablets, under Sync. Never copied into an event or a recovery decision.
        private sealed class NumericEntry
        {
            internal string Token;
            internal bool Fuel;
            internal string Text = "";
            internal string Error;

            internal bool Key(string action)
            {
                if (action == "PadBack")
                {
                    if (Error != null) Error = null;
                    else if (Text.Length > 0) Text = Text.Substring(0, Text.Length - 1);
                    return true;
                }
                if (Error != null) return false;
                int point = Text.IndexOf('.');
                if (action == "PadPoint")
                {
                    if (point >= 0) Error = "Only one decimal point allowed";
                    else Text = Text.Length == 0 ? "0." : Text + ".";
                }
                else if (action.Length == 4 && action[3] >= '0' && action[3] <= '9')
                {
                    if (point >= 0 && Text.Length - point > (Fuel ? 1 : 2))
                        Error = Fuel ? "Fuel allows one decimal place" : "Burn allows two decimal places";
                    // Beyond Decimal's integer precision no input can pass the round trip below.
                    else if (point < 0 && Text.Length >= 29) Error = "Number too long";
                    else Text = (Text == "0" ? "" : Text) + action[3];
                }
                else return false;
                return Error == null;
            }
        }

        private NumericEntry _pad;
        private volatile bool _padRejoin;

        // The existing Rejoin owner can change between fuel samples. Observe each edge
        // without duplicating the host's changed() timer or polling a new data source.
        internal void ObserveRejoin(bool active)
        {
            if (_padRejoin == active) return;
            lock (Sync)
            {
                _padRejoin = active;
                if (active)
                {
                    _pad = _uplift = null;
                    _summary = null;
                    _adjustVisit = false;
                }
            }
        }

        private bool PadReady => Editable && _tabletToken == EditToken && !_padRejoin &&
            (!_display.TryGetValue("Message", out var message) || string.IsNullOrEmpty(message as string)) &&
            (!_display.TryGetValue("Lane", out var lane) || !Equals(lane, true));

        private void CloseTablet()
        {
            _uplift = null;
            _pad = null;
            _tabletToken = null;
        }

        private string PadProblem(out double amount)
        {
            amount = 0;
            if (_pad == null || !PadReady || _pad.Token != EditToken) return "Reopen the fuel editor";
            if (_pad.Error != null) return _pad.Error;
            if (_pad.Text.Length == 0) return _pad.Fuel ? "Enter litres" : "Enter litres per lap";
            if (_pad.Text.EndsWith(".", StringComparison.Ordinal)) return "Enter a digit after the point";
            var culture = CultureInfo.InvariantCulture;
            if (!decimal.TryParse(_pad.Text, NumberStyles.AllowDecimalPoint, culture, out var exact) ||
                exact.ToString(culture) != _pad.Text ||
                !double.TryParse(_pad.Text, NumberStyles.AllowDecimalPoint, culture, out amount) ||
                !decimal.TryParse(amount.ToString("G15", culture), NumberStyles.Float, culture, out var roundTrip) ||
                roundTrip != exact) return "Cannot represent this value";
            if (amount > _inputs.Capacity) return "Exceeds capacity (" + _inputs.Capacity.Value.ToString("G", culture) + " L)";
            if (!_pad.Fuel && amount < .01) return "Minimum burn is 0.01 L/lap";
            if (!_pad.Fuel && amount == Burn) return "Burn is unchanged";
            if (_consumedFrame == _published) return "Wait for the next update";
            return null;
        }

        private bool PadAction(string action)
        {
            if (action == "PadCancel") { _pad = null; return true; }
            if (!PadReady || (_pad != null && _pad.Token != EditToken))
            {
                _pad = null;
                return false;
            }
            if (action == "PadFuel" || action == "PadBurn")
            {
                bool fuel = action == "PadFuel";
                if (_pad != null || (fuel && (_inputs.Measured.HasValue || !(Burn >= .01)))) return false;
                _pad = new NumericEntry { Token = EditToken, Fuel = fuel };
                return true;
            }
            if (_pad == null) return false;
            // Digit deliveries can share a frame. Only SET is a working transaction.
            if (action != "PadSetFuel" && action != "PadSetBurn") return _pad.Key(action);
            if (_pad.Fuel != (action == "PadSetFuel") || PadProblem(out double amount) != null) return false;
            bool edited = _pad.Fuel ? EditFuel(_pad.Token, amount, null) : EditFuel(_pad.Token, null, amount);
            if (!edited) return false;
            FinishTabletEdit(false);
            return true;
        }

        internal static string ShortDuration(double? seconds)
        {
            string result = Duration(seconds);
            return result.StartsWith("00:", StringComparison.Ordinal) ? result.Substring(3) : result;
        }
    }
}
