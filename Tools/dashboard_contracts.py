"""Read-only dashboard contract checks. See Docs/Internal/Dashboard_Contracts.md."""
import collections
import contextlib
import hashlib
import io
import json
import re
import subprocess
import sys
import zipfile
import zlib
import xml.etree.ElementTree as ET
from pathlib import PurePosixPath

from dashboard_inventory import ROOT, inventory

sys.path.insert(0, str(ROOT / 'Docs/Internal'))
import VersionManifestAudit as versions

ERROR, WARNING, INFO, UNKNOWN = 'ERROR', 'WARNING', 'INFORMATION', 'UNRESOLVED'
OBSOLETE = {
    'ToggleLaunchMode': '#943 LaunchMode',
    'PitExit.PredictedGapAheadSeconds': '#944 PitExit.Ahead.GapSec',
    'PitExit.PredictedGapBehindSeconds': '#944 PitExit.Behind.GapSec',
    'MSGOtherClassBehindGap': 'SimHubParameterInventory.md excludes this alias for MSG.OtherClassBehindGap',
}
INVALID = (OSError, zipfile.BadZipFile, zlib.error, ValueError, RuntimeError, KeyError,
           TypeError, AttributeError, ET.ParseError, EOFError)
QUOTED = r"'(?:\\.|''|[^'\\])*'" + '|' + r'"(?:\\.|[^"\\])*"'


def walk(obj, path='', screen='', widget=''):
    """Task 005 inventory walk with escaped JSON pointers and inherited context."""
    if isinstance(obj, list):
        for i, value in enumerate(obj):
            yield from walk(value, f'{path}/{i}', screen, widget)
    if isinstance(obj, dict):
        if 'Items' in obj and 'ScreenId' in obj:
            screen, widget = obj.get('Name'), ''
        elif '$type' in obj and 'Name' in obj:
            widget = obj['Name']
        yield dict(path=path, screen=screen, widget=widget), obj
        for key, value in obj.items():
            yield from walk(value, path + '/' + key.replace('~', '~0').replace('/', '~1'), screen, widget)


def compatible(asset, assembly):
    def parts(v):
        return tuple(map(int, v.split('.'))) + (0,) * (3 - v.count('.'))

    limits = re.fullmatch(r'\s*>=\s*v?(\d+(?:\.\d+){1,3})\s+<\s*v?(\d+(?:\.\d+){1,3})\s*',
                          asset.get('requiresPlugin') or '')
    return (asset.get('compatiblePluginFamily') == '.'.join(assembly.split('.')[:2])
            and limits and parts(limits[1]) <= parts(assembly) < parts(limits[2]))


class Report:
    def __init__(self, registrations):
        self.inventory = registrations
        self.names = {k: {n.casefold(): n for n in registrations[k]} for k in ('action', 'property')}
        self.findings = {}
        self.packages = {}
        self.js = []
        self.package = 'repository'
        for item in registrations['unresolved']:
            self.record(UNKNOWN, 'registration', item['expression'], 'Dynamic ' + item['kind'],
                        item['source'], document=item['source'])

    def record(self, severity, rule, name, reason, evidence, **site):
        key = (self.package, rule, name)
        digest = hashlib.sha256(json.dumps(key).encode()).hexdigest()[:12]
        finding = self.findings.setdefault(key, dict(id=rule + '-' + digest, package=self.package,
            severity=severity, name=name, reason=reason, evidence=evidence, sites=[]))
        finding['sites'].append(dict({'document': '', 'screen': '', 'widget': '',
                                      'path': '', 'expression': ''}, **site))

    def reference(self, kind, name, site):
        prefix, _, short = name.partition('.')
        known = self.names[kind]
        canonical = known.get(short.casefold())
        if prefix.casefold() == 'lalalaunch':
            if not canonical:
                uncertain = any(u['kind'] == kind for u in self.inventory['unresolved'])
                self.record(UNKNOWN if uncertain else ERROR, 'unknown-' + kind, name,
                            'No matching ' + kind + ' registration',
                            OBSOLETE.get(short, 'See source inventory in JSON'), **site)
                return
            info = self.inventory[kind][canonical]
            expected = 'LalaLaunch.' + canonical
            if name != expected:
                self.record(WARNING, 'case-' + kind, name, 'Case differs from ' + expected,
                            info['source'], **site)
            if info['registration'] == 'AttachVerbose':
                self.record(WARNING, 'conditional', name, 'Requires SimhubPublish.VERBOSE',
                            info['source'], **site)
            if canonical == 'Radio.TransmitFrequencyName':
                self.record(WARNING, 'deprecated', name, 'Always empty by design',
                            'SimHubParameterInventory.md / Radio', **site)
        elif name.casefold() in known:
            match = known[name.casefold()]
            ambiguous = kind == 'property' and '.' not in name
            self.record(INFO if ambiguous else WARNING, 'unqualified-' + kind, name,
                        'May also be native' if ambiguous else 'Possible missing LalaLaunch prefix',
                        self.inventory[kind][match]['source'], **site)
        elif prefix.lower() in ('iracingextraproperties', 'extraproperties') or name.lower().startswith(
                'rsc.iracingextraproperties.'):
            self.record(WARNING, 'removed-provider', name, 'Removed external dependency',
                        'iRacingExtraProperties_Dependency_Audit.md', **site)
        elif prefix in ('DataCorePlugin', 'GameRawData'):
            return
        elif canonical:
            self.record(WARNING, 'prefix-' + kind, name, 'Suffix matches LalaLaunch.' + canonical,
                        self.inventory[kind][canonical]['source'], **site)
        elif '.' in name or kind == 'action':
            documented = prefix in self.inventory['documentedProviders']
            self.record(INFO, 'external-' + kind, name, 'Check provider availability and fallback',
                        'Provider mentioned in contract docs' if documented else
                        'Provider absent from reviewed contract docs', **site)

    def expression(self, expr, js, site, functions):
        site = dict(site, expression=expr)
        if '/Bindings/TriggerAction/' in site['path']:
            literal = re.fullmatch(r"""\s*(?:return\s+)?(['"])([^'"]+)\1\s*;?\s*""", expr)
            if literal:
                if literal[2] != 'None':
                    self.reference('action', literal[2], site)
            else:
                self.record(UNKNOWN, 'dynamic-action', expr, 'Computed action', 'TriggerAction', **site)
        if js:
            self.javascript(expr, site, functions, True)
            return
        # Ignore quoted display strings when extracting NCalc reads and delimiters.
        clean = re.sub(QUOTED, '', expr)
        for name in sorted(set(re.findall(r'\[([^\[\]]+)\]', clean))):
            self.reference('property', name, site)
        stack = []
        for token in re.sub(r'\[[^\[\]]+\]', '', clean):
            if token in '([':
                stack.append(token)
            elif token in ')]' and (not stack or stack.pop() != {')': '(', ']': '['}[token]):
                stack.append(token)
                break
        if stack:
            self.record(ERROR, 'delimiters', expr, 'Unbalanced expression', 'NCalc brackets', **site)

    def javascript(self, code, site, functions, formula=False):
        self.js.append((self.package, site, formula, code))
        # Consume comments and strings before looking for calls.
        pattern = r"""//[^\n]*|/\*.*?\*/|'(?:\\.|[^'\\])*'|"(?:\\.|[^"\\])*"|\$prop\s*\(\s*(?:(['"])([^'"\\]+)\1\s*\)|([^)]*))|\b(lalaDash\w+)\s*\("""
        for m in re.finditer(pattern, code, re.S):
            if not any(group is not None for group in m.groups()):
                continue
            if not formula:
                site = dict(site, path='line ' + str(code.count('\n', 0, m.start()) + 1),
                            expression=m[0])
            if m[2]:
                self.reference('property', m[2], site)
            elif m[3] is not None:
                # Resolve the bundled helper's simple constant concatenation only.
                key = re.search(r'^\s*const LALA_DASH_ID = "(\w+)";', code, re.M)
                assignment = 'const propName = "LalaLaunch.Dashboards." + LALA_DASH_ID + ".ExpectedVersion";'
                if m[3] == 'propName' and key and assignment in code:
                    self.reference('property', f'LalaLaunch.Dashboards.{key[1]}.ExpectedVersion', site)
                else:
                    self.record(UNKNOWN, 'dynamic-property', m[3], 'Computed property', '$prop', **site)
            elif m[4] and m[4] not in functions:
                self.record(WARNING, 'missing-function', m[4], 'Check package helper',
                            'No function declaration in packaged scripts', **site)

    def syntax(self):
        if not self.js:
            return
        # Compile only. Package text travels on stdin and is never invoked.
        program = """
const vm = require('node:vm');
const rows = JSON.parse(require('node:fs').readFileSync(0, 'utf8'));
console.log(JSON.stringify(rows.map(([formula, code]) => {
  try {
    if (formula) vm.compileFunction(code);
    else new vm.Script(code);
    return null;
  } catch (e) { return e.message; }
})));
"""
        try:
            result = subprocess.run(['node', '-e', program], text=True, capture_output=True,
                                    input=json.dumps([row[2:] for row in self.js]), check=True, timeout=30)
            messages = json.loads(result.stdout)
        except (OSError, subprocess.SubprocessError, ValueError):
            for package, site, _, _ in self.js:
                self.package = package
                self.record(UNKNOWN, 'js-unavailable', 'node', 'Syntax check unavailable',
                            'Node vm could not compile the batch', **site)
            return
        for (package, site, _, _), message in zip(self.js, messages):
            if message:
                self.package = package
                self.record(ERROR, 'javascript', message, 'JavaScript syntax failure', 'Node vm', **site)

    def package_checks(self, file, audit, asset=None, assembly=None):
        counts = self.packages[self.package] = collections.Counter()

        def structural_failure(message, **site):
            self.record(ERROR, 'structure', message.replace('\\', '/'), 'Structural audit failed',
                        'Audit-Dashboard.py', **site)

        try:
            with contextlib.redirect_stdout(io.StringIO()):
                audit(file, structural_failure)
        except INVALID as exc:
            # The member pass below reports malformed JSON and unreadable archives.
            if not isinstance(exc, (json.JSONDecodeError, UnicodeError, OSError, zipfile.BadZipFile)):
                self.record(ERROR, 'structure', file.name, 'Cannot complete structural audit',
                            str(exc).replace(str(file), file.name))
        try:
            with zipfile.ZipFile(file) as archive:
                self.inspect(archive, counts, asset, assembly)
        except INVALID as exc:
            self.record(ERROR, 'archive', file.name, 'Cannot inspect package',
                        str(exc).replace(str(file), file.name))

    def inspect(self, archive, counts, asset, assembly):
        entries = {name.replace('\\', '/'): name for name in sorted(archive.namelist())}
        paths = {name.casefold(): raw for name, raw in entries.items()}
        scripts = {}
        docs = {}
        for name, raw in entries.items():
            suffix = PurePosixPath(name).suffix.lower()
            if suffix in ('.js', '.json', '.metadata', '.djson', '.carclasses'):
                try:
                    content = archive.read(raw).decode('utf-8-sig')
                    if suffix == '.js':
                        scripts[name] = content
                    elif suffix == '.djson':
                        docs[name] = json.loads(content)
                    else:
                        json.loads(content)
                except INVALID as exc:
                    self.record(ERROR, 'encoding' if suffix == '.js' else 'json', name,
                                'Cannot decode package member', str(exc), document=name)
        counts['documents'] = len(docs)
        counts['scripts'] = len(scripts)
        functions = {f for code in scripts.values() for f in re.findall(r'\bfunction\s+(\w+)\s*\(', code)}
        for name, code in scripts.items():
            self.javascript(code, dict(document=name), functions)
        roots = [n for n in docs if PurePosixPath(n).stem == PurePosixPath(n).parent.name]
        if asset:
            release = asset['releaseAudit']
            expected = PurePosixPath(asset['folder']).name + '/' + asset['file']
            if (roots != [expected] or release['rootFile'] != asset['file']
                    or PurePosixPath(release['package']).stem != PurePosixPath(expected).stem):
                self.record(ERROR, 'root', expected, 'Package, folder and root must agree',
                            str(roots), document=expected)
            if not compatible(asset, assembly):
                self.record(ERROR, 'compatibility', assembly, 'Assembly outside declared family or range',
                            f"{asset.get('compatiblePluginFamily')} {asset.get('requiresPlugin')}",
                            document=versions.MANIFEST.name)
        helpers = [n for n in scripts if n.endswith('/JavascriptExtensions/LalaDashboardVersion.js')]
        if asset and not helpers:
            self.record(WARNING, 'helper-absent', 'LalaDashboardVersion.js',
                        'No standard version helper', 'Review package version contract')
        for name in helpers:
            constants = {}
            lines = {}
            pattern = r"""^\s*(?:const|let|var)\s+LALA_DASH_(ID|VERSION)\s*=\s*['"]([^'"]+)['"]\s*;?\s*(?://.*)?$"""
            for number, line in enumerate(scripts[name].splitlines(), 1):
                match = re.match(pattern, line)
                if match:
                    constants[match[1]] = match[2]
                    lines[match[1]] = f'line {number}'
            expected = self.inventory['helpers'].get(self.package)
            if asset and not expected:
                self.record(UNKNOWN, 'helper-mapping', self.package, 'Cannot resolve helper ID',
                            'DashboardVersionManifest.ToPropertyKey', document=name)
            if expected and 'ID' not in constants:
                self.record(UNKNOWN, 'helper-constant', 'LALA_DASH_ID',
                            'Cannot resolve literal ID', name, document=name)
            elif expected and constants['ID'] != expected:
                self.record(ERROR, 'helper-id', constants.get('ID', ''), 'Expected ' + expected,
                            'DashboardVersionManifest.ToPropertyKey', document=name)
            if len(roots) == 1:
                version = (docs[roots[0]].get('Metadata') or {}).get('DashboardVersion')
                actual = constants.get('VERSION')
                if not actual:
                    self.record(UNKNOWN, 'helper-constant', 'LALA_DASH_VERSION',
                                'Cannot resolve literal version', name, document=name)
                elif versions.normalize_version(actual) != versions.normalize_version(version):
                    self.record(ERROR, 'helper-version', actual or '', 'Expected root version ' + str(version),
                                roots[0] + ' / Metadata.DashboardVersion', document=name,
                                path=lines['VERSION'],
                                expression='LALA_DASH_VERSION')
        for name, doc in docs.items():
            counts['screens'] += len(doc.get('Screens', []))
            resources = set()
            resource = paths.get(name.casefold() + '.ressources')
            if resource:
                with zipfile.ZipFile(io.BytesIO(archive.read(resource))) as nested:
                    resources = {f.casefold() for f in nested.namelist()}
                    if nested.testzip():
                        self.record(ERROR, 'resource-crc', name, 'Corrupt resource', 'CRC', document=name)
            images = {i['Name']: i['Name'] + i['Extension'] for i in doc.get('Images') or []}
            for site, obj in walk(doc):
                site['document'] = name
                for key in ('Image', 'PressedImage', 'BackgroundImage'):
                    ref = obj.get(key)
                    if isinstance(ref, str) and ref in images and images[ref].casefold() not in resources:
                        self.record(ERROR, 'image', images[ref], 'Referenced image missing',
                                    name + '.ressources', **site)
                if '$type' in obj and 'Name' in obj and '/Items/' in site['path']:
                    counts['items'] += 1
                action = obj.get('TriggerAction')
                if action is not None and not isinstance(action, (str, dict)):
                    self.record(WARNING, 'action-format', str(action), 'Unexpected action format',
                                'Expected a string or binding', **site)
                if isinstance(action, str) and action:
                    counts['actions'] += 1
                    if action != 'None':
                        self.reference('action', action, dict(site, expression=action))
                if obj.get('Expression'):
                    if obj.get('Interpreter') not in (None, 0, 1):
                        self.record(UNKNOWN, 'interpreter', str(obj['Interpreter']),
                                    'Unsupported interpreter', 'Expression', **site)
                        continue
                    js = obj.get('Interpreter') == 1
                    counts['javascript' if js else 'ncalc'] += 1
                    if '/Bindings/TriggerAction/' in site['path']:
                        counts['actions'] += 1
                    self.expression(obj['Expression'], js, site, functions)
                for key in ('ScriptFile', 'ResourceFile', 'FileName'):
                    ref = obj.get(key)
                    if isinstance(ref, str) and ref and ':' not in ref and not ref.lower().endswith('.djson'):
                        path = PurePosixPath(name).parent / ref.replace('\\', '/')
                        if path.as_posix().casefold() not in paths and ref.casefold() not in resources:
                            self.record(WARNING, 'resource', ref, 'Check missing local resource',
                                        key, **site)


def validate(extra, audit):
    report = Report(inventory())
    manifest = versions.read_json(versions.MANIFEST)
    assets = manifest.get('assets')
    if not isinstance(assets, dict):
        assets = {}
    assembly = versions.read_assembly_versions()['AssemblyVersion']
    issues = dict(critical=[], noncritical=[])
    with contextlib.redirect_stdout(io.StringIO()):
        versions.main(issues)
    for message in issues['critical'] + issues['noncritical']:
        report.package = next((n for n in assets if message.startswith(n + ' ')), 'repository')
        report.record(ERROR, 'manifest', message, 'Version manifest audit failed',
                      'VersionManifestAudit.py', document=versions.MANIFEST.name)
    files = set()
    for name, asset in sorted(assets.items()):
        report.package = name
        if isinstance(asset, dict) and isinstance(asset.get('releaseAudit'), dict):
            package = asset['releaseAudit'].get('package')
            if isinstance(package, str) and package:
                file = ROOT / package
                files.add(file.resolve())
                report.package_checks(file, audit, asset, assembly)
    for file in sorted(extra):
        if file.resolve() not in files:
            report.package = 'additional/' + file.name
            if report.package in report.packages:
                raise ValueError('Additional package names must be distinct: ' + file.name)
            report.package_checks(file, audit)
            files.add(file.resolve())
    report.syntax()
    report.inventory.pop('documentedProviders')
    findings = sorted(report.findings.values(), key=lambda f: (f['severity'], f['package'], f['id']))
    totals = collections.Counter(f['severity'] for f in findings)
    return dict(packages=report.packages, inventory=report.inventory, findings=findings,
                summary={level: totals[level] for level in (ERROR, WARNING, INFO, UNKNOWN)})


def run(options, audit):
    try:
        result = validate(options.packages, audit)
    except INVALID as exc:
        print('Cannot build contract report:', exc, file=sys.stderr)
        return 2
    if options.json:
        print(json.dumps(result, sort_keys=True, indent=2))
    else:
        for kind in ('property', 'action'):
            records = result['inventory'][kind]
            mentions = sum(r['mentioned'] for r in records.values())
            print(f'{kind} registrations {len(records)}, literal documentation matches {mentions}')
        for package, counts in result['packages'].items():
            print(package, dict(counts))
        for f in result['findings']:
            print(f"{f['severity']} {f['id']} {f['package']} ({len(f['sites'])}) "
                  f"{f['name']} - {f['reason']}")
            if options.details:
                print(' ', f['evidence'])
                for site in f['sites']:
                    print(' ', site['document'], site['screen'], site['widget'], site['path'], site['expression'])
        print('Finding groups', dict(result['summary']))
    return int(bool(result['summary'][ERROR]))
