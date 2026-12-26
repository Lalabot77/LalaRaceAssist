// Test only the hashed DEV package passed by verify.py, with no command transport.
const assert = require('node:assert/strict')
const [deck, tank, manual, report] = JSON.parse(require('node:fs').readFileSync(0, 'utf8'))
const {manual: base, service, interrupted, final} = require('./examples.json')
const raw = 'DataCorePlugin.GameRawData.Telemetry.'
const cache = new Map()
function flat(page) {
  return (page.Items || page.Childrens || []).flatMap(i => [i, ...flat(i)])
}
function evaluate(f, data) {
  if (!cache.has(f)) cache.set(f, new Function('$prop', f))
  return cache.get(f)(key => data[key] ?? null)
}
const fuel = deck.Screens[0]
const traffic = deck.Screens[1]
const gauge = tank.Screens[0]
function read(page, name, data, key = 'Text') {
  const i = flat(page).find(i => i.Name === name)
  return evaluate(i.Bindings[key].Formula.Expression, data)
}
for (const page of [fuel, traffic, gauge, manual, report]) {
  for (const item of flat(page)) {
    for (const binding of Object.values(item.Bindings || {})) {
      if (binding.Formula.Interpreter !== 1) continue
      for (const data of [{}, base, service, interrupted, final]) {
        const x = evaluate(binding.Formula.Expression, data)
        assert.ok(typeof x !== 'number' || Number.isFinite(x), item.Name)
      }
    }
  }
}
let checks = 0
function expect(page, name, data, expected, key) {
  assert.equal(read(page, name, data, key), expected, name + ' → ' + expected)
  checks++
}
for (const [t, label] of [[0,'0 s'],[0.1,'1 s'],[59,'59 s'],[59.1,'1:00'],[60,'1:00'],
                          [68,'1:08'],[125,'2:05'],[600,'10:00'],[-1,'--'],[null,'--'],[NaN,'--']]) {
  expect(traffic, 'Timing.Value', {...service, 'LalaLaunch.Pit.Box.RemainingSec': t}, label)
}
expect(fuel, 'Fuel.Value', base, 'ON PLAN')
for (const [v, result] of [[18,'-2.0 L'],[21,'+1.0 L'],[0,'-20.0 L'],[null,'PLAN --']]) {
  expect(fuel, 'Fuel.Value', {...base, [raw+'PitSvFuel']: v}, result)
}
for (const [prop, val] of [['BurnSource','SAVED'],['LapSource','SAVED'],['Valid',false],['DataMode','SAVED']]) {
  expect(fuel, 'Fuel.Value', {...base, ['LalaLaunch.Fuel.Refuel.'+prop]: val}, 'PLAN --')
}
expect(gauge, 'Tank.Level', {...base, [raw+'FuelLevel']:0}, '0.0 L')
expect(gauge, 'Tank.AddLabel', service, 'TO GO')
expect(gauge, 'Tank.WillAdd', service, '12.0 L')
expect(gauge, 'Tank.AddLabel', {...service, 'LalaLaunch.Pit.Command.Active':true,
                                'LalaLaunch.Pit.Command.Severity':4}, 'WILL ADD')
expect(fuel, 'Fuel.Status', {...service, 'LalaLaunch.Fuel.Pit.WillAdd': 12}, 'WILL ADD   20.0 L')
expect(fuel, 'Timing.Value', interrupted, '--')
expect(fuel, 'Exit.Value', interrupted, '--')
expect(traffic, 'Track.Exit', interrupted, false, 'Visible')
expect(traffic, 'Track.Exit', base, 'EXIT >')
expect(traffic, 'Track.Exit', {...base,'LalaLaunch.Fuel.Live.TotalStopLoss':10}, 320, 'Top')
expect(traffic, 'Exit.Value', final, 'P9')
expect(traffic, 'Timing.Value', final, '51.2 s')
for (const data of [{}, {...base, 'LalaLaunch.Fuel.ObserverUnavailable':true},
                    {...base, 'DataCorePlugin.GameData.ReplayMode':true},
                    {...base, 'LalaLaunch.RE.Driving':false}]) {
  for (const button of flat(manual).filter(i => i.TriggerAction)) {
    assert.equal(evaluate(button.Bindings.IsEnabled.Formula.Expression, data), false, button.Name)
    checks++
  }
}
console.log(cache.size, 'distinct JS expressions sampled,', checks, 'explicit expectations passed.')
