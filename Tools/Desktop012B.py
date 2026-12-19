"""Prepare and check a private desktop worksheet. Never operate SimHub or award acceptance."""
import argparse
import csv
from collections import Counter
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
REGISTER = ROOT / 'Docs/Internal/Programme_Consolidation_012'
EDITABLE = {'installed_dll_sha256', 'simhub_version', 'recording_or_session_hash',
            'status', 'private_reference', 'observed', 'run_ids'}


def read(path):
    with path.open(encoding='utf-8-sig', newline='') as stream:
        reader = csv.DictReader(stream, strict=True)
        if not reader.fieldnames or len(set(reader.fieldnames)) != len(reader.fieldnames):
            raise ValueError('Missing or duplicate headings')
        for row in reader:
            if None in row or None in row.values():
                raise ValueError('Malformed CSV row')
            yield row


def index(rows, key='scenario'):
    result = {}
    for row in rows:
        if not row[key] or row[key] in result:
            raise ValueError('Missing or duplicate ID')
        result[row[key]] = row
    return result


def plan(directory=REGISTER):
    original = index(read(directory / 'verification.csv'))
    review = index(read(directory / 'desktop_matrix.csv'))
    builds = index(read(directory / 'builds.csv'), 'build')
    if len(original) != 135 or original.keys() != review.keys() or set(builds) != set('ABCDEFGH'):
        raise ValueError('Reconcile the programme register before scheduling')
    jobs = []
    for key, row in original.items():
        build = builds[row['build']]
        if row['candidate'] != build['candidate'] or row['status'] != 'PENDING':
            raise ValueError('Unexpected source identity or verdict')
        detail = review[key]
        if set(row) & set(detail) != {'scenario'} or not all(detail.values()):
            raise ValueError('Incomplete or overlapping review fields')
        jobs.append(dict(row, **{k: v for k, v in detail.items() if k != 'scenario'},
                         engineer_zip=build['engineer_zip_sha256'], scope='original',
                         observed='', run_ids=''))
    by_id = index(jobs)
    # Add provision for missing matched evidence. Never copy a different build's verdict.
    for source, target, stage, criterion in [
        ('R03-D', 'A', '1', 'CORE 010 main Imola writer, service and cooldown control vs D'),
        ('R04-D', 'A', '1', 'CORE 010 main Algarve wet writer control vs D, supplement missing cooldown'),
        ('R06-Eoff', 'D', '2', 'D reference for E R06 fuel, guidance, pit, messages, learning and no green')
    ]:
        template = by_id[source]
        build = builds[target]
        jobs.append(dict(template, scenario=source[:3] + '-' + target + '-control',
                         candidate=build['candidate'], engineer_zip=build['engineer_zip_sha256'],
                         build=target, stage=stage, scope='comparison reserve',
                         expected_and_pass_criterion=criterion,
                         shared_evidence='Use exact prior evidence or run. Record actual baseline defects.'))
    # Group by installation within each stage. Keep profiling pairs adjacent.
    def order(r):
        name = r['scenario']
        priority = {'Build': 0, 'Safety': 1}.get(name.split('-')[0], 2)
        if r['run_type'] == 'profiling':
            return (r['stage'], '0', priority, name)
        return (r['stage'], r['build'], priority, name)
    return sorted(jobs, key=order)


def report(jobs, rows):
    expected, actual = index(jobs), index(rows)
    if expected.keys() != actual.keys():
        raise ValueError('Missing or unexpected scenario')
    counts = Counter()
    binaries, recordings = {}, {}
    for key, row in actual.items():
        src = expected[key]
        if row.keys() != src.keys() or any(row[k] != v for k, v in src.items() if k not in EDITABLE):
            raise ValueError('Schedule drift at ' + key)
        verdict = row['status']
        if verdict not in ('PENDING', 'PARTIAL', 'UNCERTAIN', 'FAIL', 'PASS'):
            raise ValueError('Invalid status at ' + key)
        if verdict != 'PENDING' and any(row[k].strip().upper() in ('', 'PENDING')
                                        for k in ('private_reference', 'observed', 'run_ids')):
            raise ValueError('Missing evidence reference at ' + key)
        if verdict == 'PASS':
            for k in ('installed_dll_sha256', 'recording_or_session_hash'):
                if k == 'recording_or_session_hash' and row['recording'] == 'None':
                    continue
                if not re.fullmatch('[a-fA-F0-9]{64}', row[k]):
                    raise ValueError('Missing hash at ' + key)
            binary = row['installed_dll_sha256'].lower()
            if binaries.setdefault(row['build'], binary) != binary:
                raise ValueError('Multiple installed hashes for one build at ' + key)
            if row['run_type'] == 'continuous':
                recording = row['recording_or_session_hash'].lower()
                if recordings.setdefault(row['recording'], recording) != recording:
                    raise ValueError('Different recording hashes for the same control at ' + key)
            if row['simhub_version'].strip().upper() in ('', 'PENDING'):
                raise ValueError('Missing host version at ' + key)
        counts[verdict] += 1
    return counts


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('action', choices=['check', 'prepare', 'report'])
    parser.add_argument('file', nargs='?', type=Path)
    args = parser.parse_args()
    jobs = plan()
    if args.action == 'check':
        if args.file:
            parser.error('check takes no file')
        for scope in ('original', 'comparison reserve'):
            rows = [r for r in jobs if r['scope'] == scope]
            runs = [r for r in rows if r['run_type'] == 'continuous']
            print(scope, len(rows), 'rows,', len(runs), 'runs,',
                  sum(int(r['range'].split('-')[1]) for r in runs), 'seconds')
        return 0
    if not args.file:
        parser.error('Supply a private worksheet path outside Git')
    path = args.file.resolve()
    if any((p / '.git').is_file() or (p / '.git' / 'HEAD').exists() for p in path.parents):
        parser.error('Use private storage outside Git')
    if args.action == 'prepare':
        with path.open('x', encoding='utf-8-sig', newline='') as stream:
            writer = csv.DictWriter(stream, fieldnames=list(jobs[0]))
            writer.writeheader()
            writer.writerows(jobs)
        return 0
    counts = report(jobs, read(path))
    print('Recorded worksheet statuses only. Child coverage and owner approval require review.')
    print(dict(sorted(counts.items())))
    return int(counts['PASS'] != len(jobs))


if __name__ == '__main__':
    try:
        sys.exit(main())
    except (ValueError, OSError, KeyError, csv.Error) as exc:
        print('Worksheet error:', exc, file=sys.stderr)
        sys.exit(2)
