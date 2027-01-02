// Pass a trusted extracted 008B root .djson. Only evaluate the two home visibility rules.
const assert = require('node:assert/strict');
const screens = JSON.parse(require('node:fs').readFileSync(process.argv[2], 'utf8').replace(/^\uFEFF/, '')).Screens;
let checks = 0;
for (const page of ['Basic', 'Advanced']) {
    const screen = screens.find(s => s.Name === page);
    const rule = name => {
        const formula = screen.Items.find(i => i.Name === name).Bindings.Visible.Formula;
        assert.equal(formula.Interpreter, 1);
        return new Function('$prop', formula.Expression);
    };
    const running = rule('Practice'), unavailable = rule('Unavailable');
    for (const [session, phase, observer, visible, waiting] of [
        [100, 0, false, false, true],
        [100, 310, false, true, false],
        [100, 400, false, false, false],
        [100, 720, false, false, false],
        [100, 310, true, false, false],
        [100, 310, null, false, true],
        [200, 310, false, true, false],
        [400, 300, false, false, false],
    ]) {
        const values = {
            GameRunning: true,
            'LalaLaunch.SessionType': session,
            'LalaLaunch.ActivityPhase': phase,
            'LalaLaunch.Fuel.ObserverUnavailable': observer,
            'LalaLaunch.RejoinCurrentPitPhase': 0,
            'LalaLaunch.Pit.Box.Active': false,
            'DataCorePlugin.GameRawData.Telemetry.OnPitRoad': phase === 720
        };
        assert.equal(running(key => values[key]), visible);
        assert.equal(unavailable(key => values[key]), waiting);
        checks += 2;
    }
}
console.log('008B home checks passed', checks);
