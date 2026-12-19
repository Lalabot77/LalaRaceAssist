"""No SDK or host required. Run from the repository root with Python 3.12."""
from contextlib import redirect_stdout
from io import StringIO
from pathlib import Path
import runpy
import unittest
from unittest.mock import patch
from subprocess import CompletedProcess

runner = runpy.run_path(str(Path(__file__).with_name("Test-Programme.py")))
classify = runner["classify"]


class ProgrammeTests(unittest.TestCase):
    def test_contract_recovery_and_changed_failure(self):
        self.assertEqual(classify("dashboard-contracts", 0, "zero errors"), "XPASS")
        self.assertEqual(classify("dashboard-contracts", 1, "ERROR changed"), "FAIL")
        self.assertEqual(classify("dashboard-contracts", 2, ""), "FAIL")

    def test_driver_complete_known_and_recovery(self):
        rows = ["category\tid\tstatus"]
        rows += [f"fixture\tcase{i}\tPASS" for i in range(21)]
        rows += [f"fixture\tR942.{i}\tKNOWN" for i in range(6)]
        output = "\n".join(rows)
        self.assertEqual(classify("driver", 0, output), "KNOWN")
        self.assertEqual(classify("driver", 0, output.replace("KNOWN", "PASS", 1)), "XPASS")
        self.assertEqual(classify("driver", 0, "\n".join(rows[:-1])), "FAIL")

    def test_summary_needs_both_legacy_and_candidate_results(self):
        legacy = "KNOWN replay\nKNOWN trace\n"
        candidate = "PASS #971 planner"
        self.assertEqual(classify("summary-971", 0, legacy), "FAIL")
        self.assertEqual(classify("summary-971", 0, candidate), "FAIL")
        self.assertEqual(classify("summary-971", 1, legacy + candidate), "FAIL")
        self.assertEqual(classify("summary-971", 0, legacy + candidate), "KNOWN")

    def test_raw_failure_cannot_be_hidden_by_known_text(self):
        self.assertEqual(classify("finish", 1, "KNOWN\nFAIL"), "FAIL")
        self.assertEqual(classify("finish", 1, "XPASS"), "XPASS")
        self.assertEqual(classify("finish", 0, ""), "FAIL")

    def test_unavailable_dependency_still_runs_other_suites(self):
        with patch("sys.argv", ["runner"]), patch("shutil.which", side_effect=lambda x: x != "dotnet"), \
                patch("subprocess.run", return_value=CompletedProcess([], 0, "ok")) as run, \
                redirect_stdout(StringIO()) as output:
            self.assertEqual(runner["main"](), 2)
        self.assertIn("UNAVAILABLE driver dotnet", output.getvalue())
        self.assertTrue(run.called)


if __name__ == "__main__":
    unittest.main()
