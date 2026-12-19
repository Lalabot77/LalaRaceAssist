"""Prepare independent #881 worksheets and reconcile reported status. No host control."""
import argparse
from collections import Counter
import csv
from pathlib import Path
import re
import sys

from Desktop012B import index, plan, read, report

HOSTS = ('desktop', 'laptop')
# Local controls have their own IDs. Never replace the original gate on its assigned host.
SUPPORT = {
    'desktop': ('Build-D', 'Build-E', 'R01-A', 'R01-Eoff'),
    'laptop': ('Build-A', 'Safety-A'),
}


def owner(row):
    name = row['scenario']
    if name in ('R01-A', 'R03-A-control', 'R04-A-control'):
        return 'laptop'
    if row['build'] in 'BCDE' and not name.startswith('R06-'):
        return 'laptop'
    return 'desktop'


def allocate(host, campaign):
    if host not in HOSTS or not re.fullmatch('[A-Za-z0-9][A-Za-z0-9_-]{0,63}', campaign):
        raise ValueError('Invalid host or campaign identifier')
    queue = []
    for row in plan():
        if owner(row) == host:
            queue.append(dict(row, host=host, campaign=campaign))
        elif row['scenario'] in SUPPORT[host]:
            local = dict(row, host=host, campaign=campaign, scope='host control')
            local['scenario'] += '-local'
            if row['scenario'] == 'R01-Eoff':
                local['expected_and_pass_criterion'] = (
                    'Local E-off reference for Solo-H guidance, writer and finish. '
                    'E on/off acceptance remains with the laptop.')
                local['shared_evidence'] = 'Repeat matched R01 inputs. Compare with Solo-H here.'
            queue.append(local)
    return queue


def validate(host, campaign, rows):
    counts = report(allocate(host, campaign), rows)
    for row in rows:
        if row['status'] != 'PENDING':
            ids = row['run_ids'].split(',')
            prefix = campaign + '-' + host + '-'
            if any(not value.strip().startswith(prefix) or not value.strip()[len(prefix):]
                   for value in ids):
                raise ValueError('Use campaign and host prefixes on each run ID')
    return counts


def reconcile(campaign, desktop, laptop):
    # DLL and SimHub identities are local. Never combine the sheets in a single-host report.
    jobs = []
    samples = {}
    for host, rows in zip(HOSTS, (desktop, laptop)):
        validate(host, campaign, rows)
        for row in rows:
            if row['run_type'] == 'continuous' and row['status'] == 'PASS':
                digest = row['recording_or_session_hash'].lower()
                if samples.setdefault(row['recording'], digest) != digest:
                    raise ValueError('Cross-host recording mismatch. Quarantine comparison.')
            jobs.append(row)
    assigned = index(r for r in jobs if r['scope'] != 'host control')
    if assigned.keys() != index(plan()).keys():
        raise ValueError('Incomplete or overlapping allocation')
    return {scope: Counter(r['status'] for r in jobs if r['scope'] == scope)
            for scope in ('original', 'comparison reserve', 'host control')}


def private_path(path):
    path = path.resolve()
    if any((p / '.git').is_file() or (p / '.git' / 'HEAD').exists() for p in path.parents):
        raise ValueError('Use private storage outside Git')
    return path


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('action', choices=('prepare', 'report', 'reconcile'))
    parser.add_argument('campaign', help='same non-identifying batch ID on both hosts')
    parser.add_argument('file', type=Path, help='local CSV or desktop CSV for reconciliation')
    parser.add_argument('--host', choices=HOSTS)
    parser.add_argument('--laptop', type=Path, help='second CSV for reconciliation only')
    args = parser.parse_args()
    path = private_path(args.file)
    if args.action == 'reconcile':
        if args.host or not args.laptop:
            parser.error('Supply desktop CSV and --laptop CSV')
        results = reconcile(args.campaign, list(read(path)), list(read(private_path(args.laptop))))
    else:
        if not args.host or args.laptop:
            parser.error('Supply only the local --host')
        if args.action == 'prepare':
            jobs = allocate(args.host, args.campaign)
            with path.open('x', encoding='utf-8-sig', newline='') as stream:
                writer = csv.DictWriter(stream, fieldnames=list(jobs[0]))
                writer.writeheader()
                writer.writerows(jobs)
            print(args.host, len(jobs), 'rows prepared')
            return 0
        results = {args.host: validate(args.host, args.campaign, list(read(path)))}
    print('Reported status only. Review individual evidence and conflicts before acceptance.')
    for label, counts in results.items():
        print(label, dict(sorted(counts.items())))
    return int(any(set(counts) != {'PASS'} for counts in results.values()))


if __name__ == '__main__':
    try:
        sys.exit(main())
    except (ValueError, KeyError, OSError, csv.Error) as exc:
        print('Worksheet error:', exc, file=sys.stderr)
        sys.exit(2)
