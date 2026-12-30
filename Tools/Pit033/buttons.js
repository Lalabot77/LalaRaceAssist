// Only the reviewed #1038 button formulas, evaluated separately from parent visibility and hit testing.
const assert = require('node:assert/strict');
const vm = require('node:vm');
const cases = JSON.parse(require('node:fs').readFileSync(0, 'utf8'));
const props = {
  GameRunning: true, 'LalaLaunch.SessionType': 400, 'LalaLaunch.ActivityPhase': 400,
  'LalaLaunch.RE.Valid': true, 'LalaLaunch.RE.Driving': true, 'LalaLaunch.Fuel.ObserverUnavailable': false,
  'LalaLaunch.Pit.FuelControl.Mode': 2, 'LalaLaunch.Pit.FuelControl.Source': 4,
  'LalaLaunch.Pit.TyreControl.Mode': 1, 'LalaLaunch.Fuel.Refuel.DataMode': 'LIVE',
  'DataCorePlugin.GameRawData.Telemetry.IsReplayPlaying': false,
  'DataCorePlugin.GameRawData.Telemetry.dpFuelFill': true,
  'DataCorePlugin.GameRawData.Telemetry.PitSvFlags': 16,
  'DataCorePlugin.GameRawData.Telemetry.FastRepairAvailable': 1
};
const guarded = cases.filter(([, , code]) => code.includes('GameData.ReplayMode'));
const modes = [false, 0, 'Live', 'Record', 'Replay', null];
const enabled = new Array(modes.length).fill(0);
let count = 0;
for (const [name, key, code] of guarded) {
  const script = new vm.Script('(function(){' + code + '})()');
  for (const [i, mode] of modes.entries()) {
    const value = script.runInNewContext({
      $prop: k => k === 'DataCorePlugin.GameData.ReplayMode' ? mode : props[k] ?? null
    }, { timeout: 500 });
    assert.equal(value, i < 2, name + ' ' + key + ' ' + JSON.stringify(mode));
    if (key === 'IsEnabled' && value) enabled[i]++;
  }
  if (key === 'IsEnabled') count++;
}
assert.equal(count, 56);
assert.equal(guarded.length, 78);
console.log('005 DEV guarded button formulas', guarded.length, 'including IsEnabled', count,
            'enabled by mode', JSON.stringify(modes), JSON.stringify(enabled));
