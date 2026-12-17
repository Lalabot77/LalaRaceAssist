"""Offline worksheet controls. No access to SimHub or recordings."""
import unittest
from collections import Counter

from Desktop012B import REGISTER, index, plan, read, report


class DesktopTests(unittest.TestCase):
    def setUp(self):
        self.jobs = plan()
        self.rows = index(self.jobs)

    def test_preserves_every_original_field(self):
        original = list(read(REGISTER / 'verification.csv'))
        self.assertEqual(len(original), 135)
        for row in original:
            self.assertEqual(row, {k: self.rows[row['scenario']][k] for k in row})

    def test_time_and_comparisons(self):
        self.assertEqual(Counter(r['stage'] for r in self.jobs),
                         {'1': 5, '2': 23, '3': 28, '4': 35, '5': 47})
        runs = [r for r in self.jobs if r['run_type'] == 'continuous']
        self.assertEqual(len(runs), 46)
        self.assertEqual(sum(int(r['range'][2:]) for r in runs), 97467)
        for race in ['R01', 'R03', 'R04', 'R05', 'R06']:
            off, on = race + '-Eoff', race + '-Eon'
            self.assertLess(list(self.rows).index(off), list(self.rows).index(on))
            ref = self.rows[race + ('-D-control' if race == 'R06' else '-D')]
            for key in ('recording', 'range', 'speed'):
                for name in (off, on):
                    self.assertEqual(self.rows[name][key], ref[key])
        self.assertEqual(self.rows['R06-D-control']['candidate'], self.rows['Build-D']['candidate'])

    def test_missing_duplicate_and_changed_requirement(self):
        for rows in [self.jobs[1:], self.jobs + self.jobs[:1],
                     [dict(self.jobs[0], candidate='wrong')] + self.jobs[1:]]:
            with self.assertRaises(ValueError):
                report(self.jobs, rows)

    def test_no_mixed_binaries_or_replaced_recordings(self):
        rows = [dict(r) for r in self.jobs]
        table = index(rows)
        for key in ['R01-A', 'R01-B', 'Reset-A']:
            table[key].update(status='PASS', run_ids=key, private_reference='test', observed='trial',
                              installed_dll_sha256='a' * 64, simhub_version='test',
                              recording_or_session_hash='b' * 64)
        table['R01-B']['recording_or_session_hash'] = 'c' * 64
        with self.assertRaisesRegex(ValueError, 'recording hashes'):
            report(self.jobs, rows)
        table['R01-B']['recording_or_session_hash'] = 'b' * 64
        table['Reset-A']['installed_dll_sha256'] = 'd' * 64
        with self.assertRaisesRegex(ValueError, 'installed hashes'):
            report(self.jobs, rows)

    def test_pending_and_evidence_checks(self):
        self.assertEqual(report(self.jobs, self.jobs), {'PENDING': 138})
        rows = [dict(r) for r in self.jobs]
        row = index(rows)['R01-A']
        row.update(status='PASS', observed='synthetic', private_reference='file', run_ids='a')
        with self.assertRaises(ValueError):
            report(self.jobs, rows)
        row.update(installed_dll_sha256='a' * 64, recording_or_session_hash='b' * 64, simhub_version='test')
        self.assertEqual(report(self.jobs, rows), {'PASS': 1, 'PENDING': 137})
        row.update(status='FAIL', private_reference='')
        with self.assertRaises(ValueError):
            report(self.jobs, rows)


if __name__ == '__main__':
    unittest.main()
