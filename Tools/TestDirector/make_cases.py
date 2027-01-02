"""Build self-contained synthetic requalification inputs from the supplied fixtures."""
from hashlib import sha256
from pathlib import Path
import json
import sys

ROOT = Path(__file__).resolve().parent
FEED = ROOT / 'replay'
MONITOR = 'SYNTHETIC_MonitorSystem_Events.csv'
LOG = 'SYNTHETIC_SimHub.txt'


def large_monitor():
    header, row = (FEED / MONITOR).read_text().splitlines(True)
    return header + ''.join(row.replace('22.0000000', f'22.{i:07d}').replace('Synthetic', 'x')
                            for i in range(1850))


def build(folder):
    folder.mkdir(parents=True, exist_ok=False)

    def save(path, data):
        path.write_bytes((json.dumps(data, indent=2) + '\n').encode())

    def source(name, files):
        dest = folder / name
        dest.mkdir()
        manifest = json.loads((FEED / 'feed.json').read_bytes())
        manifest['files'] = []
        for basename, text in files.items():
            data = text.encode()
            (dest / basename).write_bytes(data)
            manifest['files'].append(dict(name=basename, hash=sha256(data).hexdigest()))
        save(dest / 'feed.json', manifest)

    for name, point in [('timing', 'marker'), ('monitor', 'monitor')]:
        library = json.loads((ROOT / 'examples/replay.json').read_bytes())
        card = library['cards'][0]
        card.update(id='check-' + name, title='Check ' + name,
                    description='SYNTHETIC · one recorded window',
                    points=[p for p in card['points'] if p['id'] == point])
        save(folder / (name + '.json'), library)

    csv = (FEED / MONITOR).read_text()
    for name, clock in [('on-close', '24.0000000'), ('one-tick-late', '24.0000001'),
                        ('fraction-late', '24.0009000')]:
        source(name, {MONITOR: csv.replace('22.0000000', clock)})
    source('capacity', {MONITOR: large_monitor()})
    capture, = FEED.glob('*PropertySnapshot*Sess818*')
    source('two-captures', {
        LOG: (FEED / LOG).read_text(),
        capture.name: capture.read_text(),
        capture.name.replace('-18-000', '-18-500'): capture.read_text(),
    })
    for name, sec in [('ordered', '17,'), ('equal', '18,')]:
        source(name, {LOG: (FEED / LOG).read_text().replace('17,', sec),
                      capture.name: capture.read_text()})


if __name__ == '__main__':
    build(Path(sys.argv[1]) if len(sys.argv) > 1 else ROOT / 'checks')
