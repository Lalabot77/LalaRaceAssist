"""Synthetic dual-host checks. No recordings or installed software needed."""
from collections import Counter
import unittest

from Desktop012B import index, plan
from Parallel012B import allocate, reconcile


class ParallelTests(unittest.TestCase):
    def setUp(self):
        self.d = allocate('desktop', 'trial')
        self.l = allocate('laptop', 'trial')

    def test_every_gate_preserved_once(self):
        original = index(plan())
        assigned = index(r for r in self.d + self.l if r['scope'] != 'host control')
        self.assertEqual(assigned.keys(), original.keys())
        for key, row in original.items():
            self.assertEqual(row, {k: assigned[key][k] for k in row})
        counts = reconcile('trial', self.d, self.l)
        self.assertEqual([counts[k]['PENDING'] for k in counts], [135, 3, 6])

    def test_schedules(self):
        for rows, builds, total, n, seconds in [(self.d, 'ADEFGH', 94, 28, 58594),
                                                (self.l, 'ABCDE', 50, 20, 41691)]:
            self.assertEqual(len(rows), total)
            self.assertEqual(Counter(r['build'] for r in rows if r['scenario'].startswith('Build-')),
                             Counter(builds))
            runs = [r for r in rows if r['run_type'] == 'continuous']
            self.assertEqual(len(runs), n)
            self.assertEqual(sum(int(r['range'][2:]) for r in runs), seconds)
            self.assertTrue(all(r['build'] in builds for r in rows))
        self.assertTrue(all(r['host'] == 'desktop' for r in self.d + self.l
                            if r['run_type'] == 'profiling' or r['scenario'].startswith('R06-')))

    def test_missing_duplicate_wrong_host_or_campaign(self):
        for d, l in [(self.d[:-1], self.l), (self.d, self.l + self.l[:1]),
                     (self.l, self.d), (self.d, allocate('laptop', 'old'))]:
            with self.assertRaises(ValueError):
                reconcile('trial', d, l)

    def test_host_local_binaries_and_common_recording(self):
        for rows, key, binary in [(self.d, 'R01-A-local', 'a'), (self.l, 'R01-A', 'b')]:
            r = index(rows)[key]
            r.update(status='PASS', simhub_version='test', observed='synthetic',
                     private_reference='synthetic', run_ids='trial-' + r['host'] + '-01',
                     installed_dll_sha256=binary * 64, recording_or_session_hash='c' * 64)
        self.assertEqual(reconcile('trial', self.d, self.l)['original']['PASS'], 1)
        index(self.l)['R01-A']['recording_or_session_hash'] = 'd' * 64
        with self.assertRaisesRegex(ValueError, 'Cross-host recording'):
            reconcile('trial', self.d, self.l)

    def test_reused_run_id_and_failure_visibility(self):
        row = self.l[0]
        row.update(status='FAIL', observed='failure', private_reference='file',
                   run_ids='trial-laptop-01,trial-desktop-02')
        with self.assertRaisesRegex(ValueError, 'prefix'):
            reconcile('trial', self.d, self.l)
        row['run_ids'] = 'trial-laptop-01'
        self.assertEqual(reconcile('trial', self.d, self.l)[row['scope']]['FAIL'], 1)


if __name__ == '__main__':
    unittest.main()
