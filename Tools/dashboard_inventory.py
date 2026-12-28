"""Static registration evidence for Audit-Dashboard. Never loads plugin code."""
import bisect
import itertools
import re
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def strings(text):
    return re.findall(r'"([^"]+)"', text)


def array(source, name):
    match = re.search(r'\b' + re.escape(name) + r'\s*=\s*\{([^}]+)\}', source)
    return strings(match[1]) if match else []


def expand(expression, variables):
    """Restricted C# string concatenation. Repeated variables share a value."""
    parts = re.split(r'\s*\+\s*', expression)
    keys = sorted(set(p for p in parts if not re.fullmatch(r'"[^"]*"', p)))
    for values in itertools.product(*(variables.get(k, []) for k in keys)):
        env = dict(zip(keys, values))
        yield ''.join(env.get(p, p[1:-1]) for p in parts)


def engineer_fields(source):
    # RegisterField calls are inside simple, sometimes unbraced nested loops.
    # Use their indentation scopes and actual list literals, including Overview.
    scopes = {}
    flattened = re.sub(r'new\[\] \{[^}]+\}',
                       lambda m: m[0].replace('\n', ' '), source)
    for line in flattened.splitlines():
        depth = len(line) - len(line.lstrip())
        if not line.strip() or line.strip() == '{':
            continue
        scopes = {d: v for d, v in scopes.items() if d < depth}
        loop = re.search(r'foreach \(\w+ (\w+) in ([^)]+)\)', line)
        count = re.search(r'for \(int (\w+) = 1; \w+ <= (\d+);', line)
        if loop:
            scopes[depth] = (loop[1], strings(loop[2]) or array(source, loop[2]))
        if count:
            scopes[depth] = (count[1], list(map(str, range(1, int(count[2]) + 1))))
        call = re.search(r'RegisterField\(attach, (.*?)\);', line)
        if call:
            yield call[1], list(expand(call[1], dict(scopes.values())))


def inventory(root=ROOT):
    def read(file):
        return (root / file).read_text(encoding='utf-8-sig', errors='replace')

    source = read('LalaLaunch.cs')
    ops = read('EngineerOperations.cs')
    docs = '\n'.join(read(f) for f in (
        'Docs/Internal/SimHubParameterInventory.md',
        'Docs/Subsystems/Dashboard_Management/Dash_Integration.md',
        'Docs/Internal/Plugin_UI_Tooltips.md'))
    tokens = set(re.findall(r'[\w.]+', docs.replace('LalaLaunch.', '')))
    result = dict(property={}, action={}, unresolved=[])
    result['documentedProviders'] = sorted(set(re.findall(r'\b(\w+)\.\w', docs)))
    result['helpers'] = dict(re.findall(r'case "([^"]+)": return "(\w+)";',
                                        read('DashboardVersionManifest.cs')))
    resolver = source.split('private static string ResolvePropertySnapshotGroup(')[-1].split(
        'private static string SnapshotValueToString')[0]
    groups = [(re.findall(r'StartsWith\("([^"]+)"', condition), group)
              for condition, group in re.findall(r'if \((.*?)return "(\w+)";', resolver, re.S)]

    def add(kind, names, mode, location, expression):
        if not names:
            result['unresolved'].append(dict(kind=kind, source=location, expression=expression))
        for name in names:
            info = dict(source=location, registration=mode, mentioned=name in tokens)
            if kind == 'property' and mode not in ('AttachVerbose', 'AttachDelegate', 'AddProperty'):
                info['group'] = next((g for prefixes, g in groups if name.startswith(tuple(prefixes))),
                                     'RawDebug')
            result[kind][name] = info

    def arguments(method):
        return re.findall(method + r'\(\s*"([^"]+)"', source)

    def limit(file, key):
        match = re.search(r'const int ' + key + r'\s*=\s*(\d+)', read(file))
        return int(match[1]) if match else 0

    families = arguments('AttachH2HFamilyExports')
    sides = re.findall(r'AttachH2HTargetExports\(prefix, "(\w+)"', source)
    slots = re.search(r'for \(int slot = 1; slot <= (\d+);', source)
    variables = {'local': array(ops, 'LocalActions'),
                 'propertyKey': arguments('AttachDashboardVersionExports'),
                 'baseName': [f'{f}.{s}' for f in families for s in sides]}
    for side in ('Ahead', 'Behind'):
        variables[side.lower() + 'Prefix'] = [f'Opp.{side}{n}' for n in
                                              range(1, int(slots[1]) + 1)] if slots else []
    segments = {key: [f'S{i+1}' for i in range(limit(file, 'SegmentCount'))]
                for key, file in [('H2H', 'H2HEngine.cs'), ('LapRef', 'LapReferenceEngine.cs')]}
    car = {s: limit('CarSAEngine.cs', 'Slots' + s) for s in ('Ahead', 'Behind')}
    methods = {'AttachH2HFamilyExports': families,
               'AttachLapRefSideExports': arguments('AttachLapRefSideExports'),
               'AttachLapRefCompareExports': arguments('AttachLapRefCompareExports')}
    if 'AttachCustomMessageExports();' in source:
        stems = re.findall(r'string prefix = \$"([^"]+)\{slotNumber:00\}";', source)
        methods['AttachCustomMessageExports'] = [
            f'{stem}{i+1:02}' for stem in stems
            for i in range(limit('LalaLaunch.cs', 'CustomPitMessageSlotCount'))]

    # Task 005 expansions keyed by enclosing method instead of source line numbers.
    project = ET.parse(root / 'LaunchPlugin.csproj')
    for item in project.findall('.//{*}Compile'):
        file = item.attrib['Include'].replace('\\', '/')
        code = source if file == 'LalaLaunch.cs' else read(file)
        if not re.search(r'\b(?:AttachCore|AttachVerbose|AttachDelegate|AddProperty|AddAction|attach|RegisterField)\b', code):
            continue
        code = re.sub(r'/\*.*?\*/', lambda m: '\n' * m[0].count('\n'), code, flags=re.S)
        newlines = [m.start() for m in re.finditer('\n', code)]
        method = ''
        pattern = (r'^\s*(?:(?:public|internal|private) (?:static )?void (\w+)\(|'
                   r'(?:(?:foreach|if) \([^\n]+?\)\s*)?(?:\w+\.)?'
                   r'(AttachCore|AttachVerbose|AttachDelegate|AddProperty|AddAction|attach)\s*\(\s*([^,]+),)')
        for match in re.finditer(pattern, code, re.M):
            declaration, mode, expr = match.groups()
            if declaration:
                method = declaration
                continue
            expr = expr.strip()
            if mode == 'AttachDelegate' and method in ('AttachCore', 'AttachVerbose') and expr == 'name':
                continue
            kind = 'action' if mode == 'AddAction' else 'property'
            env = dict(variables, prefix=methods.get(method, []),
                       segmentLabel=segments.get('H2H' if 'H2H' in method else 'LapRef', []))
            if method == 'AttachFuelGuidance':
                # Local AttachBasis and AttachRow register different shapes per basis.
                roots = re.findall(r'const string root = "(Fuel\.Guidance\.)";', code)
                bases = arguments('AttachBasis')
                if expr in ('prefix + "Laps"', 'key + "Rate"', 'key + "Status"'):
                    bases = [b for b in bases if b == 'Plan']
                elif expr in ('key + "CurrentStatus"', 'key + "WillAddStatus"'):
                    bases = [b for b in bases if b == 'Runtime']
                prefixes = [stem + b + '.' for stem in roots for b in bases]
                env.update(root=roots, prefix=prefixes,
                           key=[p + m + '.' for p in prefixes for m in arguments('AttachRow')])
            if expr == 'prefix + ".ActiveSegment"' and method == 'AttachLapRefSideExports':
                env['prefix'] = re.findall(r'AttachLapRefSideExports\("([^"]+)",[^\n]+, true\)', source)
            if expr == '"RE." + key' and method == 'RegisterField':
                continue
            if expr == '"RE." + field':
                env['field'] = array(ops, 'OperationsFields')
            if expr == '"RE.Run" + i':
                bound = re.search(r'i <= (\d+); i\+\+\)\s*\{\s*int index = i - 1;\s*attach\("RE.Run"', code)
                env['i'] = [str(i+1) for i in range(int(bound[1]))] if bound else []
            label = re.fullmatch(r'\$"Car\.(Ahead|Behind)\{label\}([^"]+)"', expr)
            if label:
                names = [f'Car.{label[1]}{i+1:02}{label[2]}' for i in range(car[label[1]])]
            else:
                names = list(expand(expr, env))
            line = bisect.bisect_left(newlines, match.start(2)) + 1
            add(kind, names, mode, f'{file}:{line}', expr)
        if 'RegisterField(attach,' not in code:
            continue
        for expr, fields in engineer_fields(code):
            add('property', ['RE.' + f for f in fields], 'RegisterField', file + ' / ' + expr, expr)
    return result
