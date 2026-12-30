import unittest
from check import drift, graph


class RegisterChecks(unittest.TestCase):
    def test_ref_changes(self):
        self.assertEqual([], drift({"a": "1"}, {"a": "1"}))
        self.assertEqual(3, len(drift({"a": "1", "b": "2"}, {"a": "3", "c": "2"})))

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
