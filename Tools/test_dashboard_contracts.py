"""Disposable ZIP fixtures for the read-only contract audit."""
import argparse
import io
import json
import runpy
import shutil
import tempfile
import unittest
import zipfile
from pathlib import Path
from unittest.mock import patch

from dashboard_contracts import ERROR, INFO, UNKNOWN, WARNING, Report, compatible, run, versions
from dashboard_inventory import ROOT, inventory

audit = runpy.run_path(str(ROOT / 'Tools/Audit-Dashboard.py'))['audit']
HELPER = 'Demo/JavascriptExtensions/LalaDashboardVersion.js'
SCRIPT = 'const LALA_DASH_ID = "Demo";\nconst LALA_DASH_VERSION = "v1.2.3";'


def item(expression, js=False, binding='Visible', **values):
    formula = dict(Expression=expression, Interpreter=int(js))
    return {'$type': 'ButtonItem', 'Name': 'Touch', 'Bindings': {binding: dict(Formula=formula)}, **values}


class Contracts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.names = inventory()
        cls.names['helpers']['Demo'] = 'Demo'

    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.path = Path(temp.name) / 'Demo.simhubdash'
        self.asset = dict(folder='Dash Files/Demo', file='Demo.djson', latest='1.2.3',
                          releaseAudit=dict(package=self.path.name, rootFile='Demo.djson'),
                          compatiblePluginFamily='1.1', requiresPlugin='>=1.1.0 <1.2.0')
        self.doc = dict(Metadata=dict(DashboardVersion='1.2.3'),
                        Screens=[dict(Name='Main', ScreenId='1', Items=[])])

    def scan(self, *items, script=SCRIPT, extra=None, root='Demo/Demo.djson'):
        self.doc['Screens'][0]['Items'] = [{'$type': 'GroupItem', 'Name': 'Group', 'Childrens': items}]
        with zipfile.ZipFile(self.path, 'w') as z:
            z.writestr(root, json.dumps(self.doc))
            if script is not None:
                z.writestr(HELPER, script)
            for name, content in (extra or {}).items():
                z.writestr(name, content)
        before = self.path.read_bytes()
        report = Report(self.names)
        report.package = 'Demo'
        report.package_checks(self.path, audit, self.asset, '1.1.0.0')
        report.syntax()
        self.assertEqual(before, self.path.read_bytes())
        return {key[1:]: finding for key, finding in report.findings.items()}

    def test_generated_and_compatibility_names(self):
        for name in ('Opp.Ahead5.Name', 'Car.Behind05.CarIdx', 'H2HRace.Ahead.S6State',
                     'LapRef.Compare.ProfileBest.S6DeltaSec', 'Dashboards.Head2Head.LatestVersion',
                     'ShiftAssist.BeepLight', 'RE.Board8.Driver', 'RE.Overview.Leader.Identity',
                     'RE.Track.Behind5.GapSec', 'RE.Bar10.Threat', 'RE.Run4'):
            self.assertIn(name, self.names['property'])
        for name in ('Car.Ahead06.CarIdx', 'LapRef.ProfileBest.ActiveSegment', 'RE.Board9.Driver'):
            self.assertNotIn(name, self.names['property'])
        self.assertIn('RE.Preview', self.names['action'])
        self.assertEqual('PitPitExit', self.names['property']['PitExit.Ahead.GapSec']['group'])

    def test_racing_guidance_and_diagnostics(self):
        props = self.names['property']
        guidance = {key for key in props if key.startswith('Fuel.Guidance.')}
        self.assertEqual(49, len(guidance))
        self.assertTrue(all(props[key]['group'] == 'FuelStrategy' for key in guidance))
        self.assertIn('Fuel.Guidance.Plan.Norm.Rate', guidance)
        self.assertIn('Fuel.Guidance.Runtime.Save.WillAddStatus', guidance)
        self.assertNotIn('Fuel.Guidance.Runtime.Push.Rate', guidance)
        self.assertNotIn('Fuel.Guidance.Plan.Norm.CurrentStatus', guidance)
        self.assertIn('Pit.FuelControl.SetMax', self.names['action'])
        self.assertIn('Pit.FuelSetMax', self.names['action'])
        debug = [key for key in props if key.startswith('Debug.Host.')]
        self.assertEqual(11, len(debug))
        self.assertTrue(all(props[key]['group'] == 'RawDebug' for key in debug))

    def test_custom_message_metadata(self):
        props = self.names['property']
        expected = {f'Pit.CustomMessage{i:02}.{field}' for i in range(1, 11)
                    for field in ('Name', 'Configured')}
        self.assertEqual(expected, {key for key in props if key.startswith('Pit.CustomMessage')})
        for key in expected:
            self.assertEqual('AttachCore', props[key]['registration'])
            self.assertEqual('PitPitExit', props[key]['group'])
            self.assertTrue(props[key]['mentioned'], key)
        for i in range(1, 11):
            self.assertIn(f'CustomMessage{i:02}', self.names['action'])

    def test_dynamic_source_and_verbose(self):
        root = self.path.parent
        for name in ('EngineerOperations.cs', 'DashboardVersionManifest.cs', 'CarSAEngine.cs',
                     'H2HEngine.cs', 'LapReferenceEngine.cs', 'Docs/Internal/SimHubParameterInventory.md',
                     'Docs/Internal/Plugin_UI_Tooltips.md',
                     'Docs/Subsystems/Dashboard_Management/Dash_Integration.md'):
            (root / name).parent.mkdir(parents=True, exist_ok=True)
            (root / name).write_text('')
        (root / 'LaunchPlugin.csproj').write_text('<Project><Compile Include="LalaLaunch.cs"/></Project>')
        (root / 'LalaLaunch.cs').write_text('''// AttachCore("Gone", fn);
AttachVerbose("Diagnostic", fn);
this.AttachDelegate("Direct", fn);
AttachCore(prefixFromUser + ".Value", fn);
''')
        result = inventory(root)
        self.assertEqual(set(result['property']), {'Direct', 'Diagnostic'})
        self.assertEqual(1, len(result['unresolved']))
        report = Report(result)
        report.reference('property', 'LalaLaunch.Diagnostic', {})
        self.assertEqual({WARNING, UNKNOWN}, {f['severity'] for f in report.findings.values()})

    def test_clean_and_optional(self):
        result = self.scan(item('[LalaLaunch.Car.Ahead01.CarIdx]', TriggerAction='LalaLaunch.LaunchMode'),
                           item("'LalaLaunch.RE.Preview'", binding='TriggerAction'),
                           item("return $prop('LalaLaunch.ShiftAssist.BeepLight');", True),
                           item("[ATSR_Hub.Telemetry_Wiper] + [Native] + '[LalaLaunch.No]'"))
        self.assertEqual(INFO, result['external-property', 'ATSR_Hub.Telemetry_Wiper']['severity'])
        self.assertFalse(any(f['severity'] in (ERROR, WARNING) for f in result.values()))

    def test_controls_and_repeated_sites(self):
        bad = item('[LalaLaunch.PitExit.PredictedGapAheadSeconds]+[LalaLaunch.PitExit.PredictedGapBehindSeconds]',
                   TriggerAction='LalaLaunch.ToggleLaunchMode')
        result = self.scan(bad, bad, bad, item('[TrackLearning.PitLoss.SourceText]'),
                           item('[LalaLaunch.Radio.TransmitFrequencyName]'),
                           script=SCRIPT.replace('1.2.3', '1.0.9'))
        for key in [('unknown-action', 'LalaLaunch.ToggleLaunchMode'),
                    ('unknown-property', 'LalaLaunch.PitExit.PredictedGapAheadSeconds'),
                    ('unknown-property', 'LalaLaunch.PitExit.PredictedGapBehindSeconds')]:
            self.assertEqual(ERROR, result[key]['severity'])
            self.assertEqual(3, len({s['path'] for s in result[key]['sites']}))
            self.assertEqual('Touch', result[key]['sites'][0]['widget'])
        self.assertIn(('deprecated', 'LalaLaunch.Radio.TransmitFrequencyName'), result)
        self.assertIn(('unqualified-property', 'TrackLearning.PitLoss.SourceText'), result)
        self.assertIn(('helper-version', 'v1.0.9'), result)

    def test_bindings_and_namespaces(self):
        result = self.scan(item('[Wrong.PitExit.Valid]+[lalalaunch.PitExit.Valid]',
                                TriggerAction='Wrong.LaunchMode'),
                           item("'LalaLaunch.Unknown'", binding='TriggerAction'),
                           item('[LalaLaunch.MSGOtherClassBehindGap]+[IRacingExtraProperties.Old]'),
                           item('return $prop(dynamic);', True))
        self.assertTrue({'prefix-action', 'prefix-property', 'case-property', 'unknown-property',
                         'removed-provider', 'unknown-action', 'dynamic-property'} <= {k for k, n in result})

    def test_compatibility_and_helpers(self):
        self.assertTrue(compatible(self.asset, '1.1.0.0'))
        self.assertFalse(compatible(self.asset, '1.2.0.0'))
        self.asset['requiresPlugin'] = '>=1.1.1 <1.2.0'
        result = self.scan(script=SCRIPT.replace('Demo', 'Other'))
        self.assertIn(('compatibility', '1.1.0.0'), result)
        self.assertIn(('helper-id', 'Other'), result)

    def test_manifest_root_mismatch(self):
        self.scan()
        self.asset.update(latest='1.2.4', displayName='Demo', releaseCritical=True,
                          versionProperty='DashboardVersion')
        manifest = versions.read_json(versions.MANIFEST)
        manifest['assets'] = {'Demo': self.asset}
        issues = dict(critical=[], noncritical=[])
        with patch.object(versions, 'ROOT', self.path.parent), patch.object(versions, 'REQUIRED_ASSETS', ('Demo',)), \
                patch.object(versions, 'MANIFEST', self.path.parent / 'manifest.json'), \
                patch.object(versions, 'read_json', return_value=manifest), patch('sys.stdout', io.StringIO()):
            self.assertEqual(1, versions.main(issues))
        self.assertIn('does not match manifest latest', str(issues))

    @unittest.skipUnless(shutil.which('node'), 'Node unavailable')
    def test_javascript_compile_only(self):
        result = self.scan(item("throw Error('never run');", True), item('return +;', True))
        self.assertEqual(['javascript'], [k for k, n in result])

    def test_missing_node(self):
        with patch('subprocess.run', side_effect=FileNotFoundError):
            self.assertEqual(UNKNOWN, self.scan()['js-unavailable', 'node']['severity'])

    def test_missing_resources_and_bad_content(self):
        self.doc['Images'] = [dict(Name='Arrow', Extension='.png')]
        result = self.scan(item('return lalaDashTest();', True, Image='Arrow'),
                           item('if([Native]', **{'$type': 'WidgetItem', 'FileName': 'gone.djson'}),
                           script=None, extra={'Demo/bad.json': '{'})
        self.assertTrue({'image', 'missing-function', 'structure', 'delimiters', 'json'} <=
                        {k for k, n in result})

    def test_image_case_and_unused_catalog(self):
        self.doc['Images'] = [dict(Name=n, Extension='.png') for n in ('Arrow', 'Unused')]
        buf = io.BytesIO()
        with zipfile.ZipFile(buf, 'w') as z:
            z.writestr('Arrow.png', b'demo')
        result = self.scan(item('1', Image='Arrow'), extra={'Demo/demo.djson.ressources': buf.getvalue()})
        self.assertFalse(any(f['severity'] == ERROR for f in result.values()))

    def test_root_and_invalid_zip(self):
        result = self.scan(root='Demo/Other.djson')
        self.assertIn(('root', 'Demo/Demo.djson'), result)
        self.path.write_bytes(b'not a zip')
        report = Report(self.names)
        report.package_checks(self.path, audit)
        self.assertIn(('repository', 'archive', self.path.name), report.findings)

    def test_cli_determinism_and_exit_codes(self):
        self.asset.update(displayName='Demo', releaseCritical=True, versionProperty='DashboardVersion')
        manifest = versions.read_json(versions.MANIFEST)
        manifest['assets'] = {'Demo': self.asset}
        args = argparse.Namespace(packages=[], json=True)

        def execute(expected):
            with patch('sys.stdout', io.StringIO()) as output:
                self.assertEqual(expected, run(args, audit))
                return output.getvalue()

        with patch.object(versions, 'ROOT', self.path.parent), patch('dashboard_contracts.ROOT', self.path.parent), \
                patch.object(versions, 'REQUIRED_ASSETS', ('Demo',)), \
                patch.object(versions, 'MANIFEST', self.path.parent / 'manifest.json'), \
                patch.object(versions, 'read_json', return_value=manifest), \
                patch('dashboard_contracts.inventory', side_effect=lambda: self.names.copy()):
            self.scan(item('[LalaLaunch.PitExit.Valid]'))
            self.assertEqual(0, json.loads(execute(0))['summary'][ERROR])
            self.scan(item('[LalaLaunch.Missing]'))
            self.assertEqual(execute(1), execute(1))
        with patch('dashboard_contracts.inventory', side_effect=ValueError), patch('sys.stderr', io.StringIO()):
            self.assertEqual(2, run(args, audit))

    def test_bad_dashboard_json_and_nested_location(self):
        result = self.scan(extra={'Demo/Widget.djson': '{'})
        self.assertEqual(ERROR, result['json', 'Demo/Widget.djson']['severity'])
        result = self.scan(item('1', **{'$type': 'WidgetItem', 'FileName': 'gone.djson'}))
        failure = next(f for (rule, _), f in result.items() if rule == 'structure')
        self.assertEqual('/Screens/0/Items/0/Childrens/0', failure['sites'][0]['path'])


if __name__ == '__main__':
    unittest.main()
