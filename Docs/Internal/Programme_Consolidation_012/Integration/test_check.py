import unittest
from check import DEV, classifications, drift, graph, live_refs


class RegisterChecks(unittest.TestCase):
    def test_ref_changes(self):
        self.assertEqual([], drift({"a": "1"}, {"a": "1"}))
        self.assertEqual(3, len(drift({"a": "1", "b": "2"}, {"a": "3", "c": "2"})))

    def test_status_independent_of_priority(self):
        row = dict(owner="CORE", proposed_stream_label="stream:CORE", priority="P1",
                   proposed_status="verification", proposed_status_label="verification required")
        classifications(row)
        with self.assertRaises(ValueError):
            classifications(dict(row, proposed_status="implemented"))
        with self.assertRaises(ValueError):
            classifications(dict(row, owner="ENGINEER"))

    def test_live_table(self):
        header = "|Remote branch|Verified commit|Use and dependency|\n|---|---|---|\n"
        main = "|main|" + "a" * 40 + "|production|"
        dev = "|" + DEV + "|" + "b" * 40 + "|development|"
        table = header + main + "\n" + dev
        self.assertEqual(live_refs(table + "\n\n" + main)[DEV], "b" * 40)
        for invalid in (header + main, table + "\n" + dev, table.replace("a" * 40, "abcdef")):
            with self.assertRaises(ValueError):
                live_refs(invalid)

    def test_fork(self):
        graph({"1": {"parent": ""}, "2": {"parent": "1"}, "3": {"parent": "1"}})

    def test_missing_parent(self):
        with self.assertRaises(ValueError):
            graph({"1": {"parent": "2"}})

    def test_cycle(self):
        with self.assertRaises(ValueError):
            graph({"1": {"parent": "2"}, "2": {"parent": "1"}})


if __name__ == "__main__":
    unittest.main()
