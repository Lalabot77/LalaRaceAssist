"""Offline, synthetic evidence only. Run with python -B Tools/Snapshot/test_campaign.py."""
import csv
import json
import tempfile
import unittest
from datetime import datetime, timedelta, timezone
from pathlib import Path

from campaign import extract


class Extraction(unittest.TestCase):
    def setUp(self):
        folder = tempfile.TemporaryDirectory()
        self.addCleanup(folder.cleanup)
        self.guard = Path(folder.name)
        self.log = self.guard / "SimHub.txt"
        self.source = self.guard / "rolling.csv"
        self.output = self.guard / "epochs"
        base = datetime(2026, 1, 10, 12, tzinfo=timezone.utc)

        def utc(second):
            return (base + timedelta(seconds=second)).isoformat()

        def stamp(second):
            return (base + timedelta(seconds=second)).astimezone().strftime("%Y-%m-%d %H:%M:%S,000")

        self.prefix = (b"[host] INFO - Starting SimHub v9\n"
                       b"[host] INFO - Initializing LaunchPlugin.LalaLaunch plugin\n")
        self.plan = dict(hostId=50, started="12345", offset=len(self.prefix), maximum=2, seconds=60, utc=utc(0))
        self.save_plan()
        actions = [
            ("Start", "[LalaPlugin:Debug] Property snapshot rolling automation START (runtime-only)."),
            ("Replay", "Replay mode : Replay"),
            ("Finish", "[LalaPlugin:Finish] finish_latch trigger=driver_checkered"),
            ("Stop", "[LalaPlugin:Debug] Property snapshot rolling automation STOP."),
            ("Live", "Replay mode : Live"),
        ] * 2
        self.lines = [f"[{stamp(i)}] INFO - {message}\n" for i, (_, message) in
                      enumerate(actions + [("Exit", "Final Exit (took 1s)")], 1)]
        self.save_log()
        for pid, worker in enumerate(("primary", "reserve"), 21):
            def write(ext, content):
                (self.guard / f"{worker}.{ext}").write_text(content, encoding="utf-8")
            write("ready", f"{pid} 50 12345 {len(self.prefix)}")
            write("events", "".join(f"{i//5+1}|{key}|{stamp(i+1)}\n" for i, (key, _) in enumerate(actions)))
            write("csv", "".join(f"{utc(i)},12,34\n" for i in range(1, 12)))
            write("err", "")
            write("result", f"{utc(12)} campaign complete exit=True\n")
        self.capture(range(12))

    def save_log(self):
        self.log.write_bytes(self.prefix + "".join(self.lines).encode())

    def save_plan(self):
        (self.guard / "plan.json").write_text(json.dumps(self.plan))

    def capture(self, seconds):
        with self.source.open("w", newline="", encoding="utf-8-sig") as f:
            w = csv.writer(f)
            w.writerow(["SimHubProperty", *(f"2026-01-10_12-00-{i:02}-000" for i in seconds)])
            w.writerow(["Car", *(f"cell,{i}\nvalue" for i in seconds)])

    def run_extract(self):
        return extract(self.guard, self.log, self.source, self.output)

    def test_separation(self):
        self.assertIsNone(self.run_extract()["fault"])
        for epoch, samples in ((1, [2, 3]), (2, [7, 8])):
            log = (self.output / f"race-{epoch:02}-complete.log").read_text()
            self.assertEqual(log, "".join(self.lines[(epoch-1)*5:epoch*5]))
            with (self.output / f"race-{epoch:02}-complete.csv").open(newline="") as f:
                self.assertEqual(list(csv.reader(f))[1], ["Car", *(f"cell,{i}\nvalue" for i in samples)])
        with self.assertRaises(FileExistsError):
            self.run_extract()

    def test_termination(self):
        self.plan["termination"] = "018E"
        self.save_plan()
        self.assertIsNone(self.run_extract()["fault"])

    def test_late_live(self):
        self.plan["termination"] = "018E"
        self.save_plan()
        self.lines[9] = self.lines[9].replace(":10,000", ":24,000")
        self.save_log()
        result = self.run_extract()
        self.assertIn("Live timeout", result["fault"])
        self.assertEqual(result["races"][1]["status"], "interrupted")

    def test_finish_limit_survives_late_stop(self):
        self.plan["termination"] = "018E"
        self.save_plan()
        self.lines[8] = self.lines[8].replace(":09,000", ":25,000")
        self.lines[9] = self.lines[9].replace(":10,000", ":33,000")
        self.save_log()
        self.assertIn("Live timeout", self.run_extract()["fault"])

    def test_ceiling(self):
        self.plan.update(termination="018E", seconds=7201)
        self.save_plan()
        with self.assertRaisesRegex(ValueError, "guard plan"):
            self.run_extract()

    def test_unknown_policy(self):
        self.plan["termination"] = "unknown"
        self.save_plan()
        with self.assertRaisesRegex(ValueError, "termination"):
            self.run_extract()

    def test_interruption(self):
        self.lines[7] = self.lines[7].split("INFO")[0] + "INFO - Replay restarted\n"
        self.save_log()
        report = self.run_extract()
        self.assertTrue(report["fault"])
        self.assertEqual([(r["status"], r["samples"]) for r in report["races"]],
                         [("complete", 2), ("interrupted", 1)])
        self.assertTrue((self.output / "race-02-interrupted.csv").exists())

    def test_missing_finish(self):
        del self.lines[2]
        self.save_log()
        report = self.run_extract()
        self.assertTrue(report["fault"])
        self.assertEqual([r["status"] for r in report["races"]], ["interrupted"])

    def test_missing_exit(self):
        self.lines.pop()
        self.save_log()
        self.assertTrue(self.run_extract()["fault"])

    def test_missing_epoch_samples(self):
        self.capture(range(7))
        self.assertTrue(self.run_extract()["fault"])
        self.assertFalse((self.output / "race-02-complete.csv").exists())

    def test_wrong_host(self):
        (self.guard / "reserve.ready").write_text("22 51 12345 4")
        self.assertTrue(self.run_extract()["fault"])

    def test_worker_loss(self):
        (self.guard / "primary.csv").write_text("")
        self.assertTrue(self.run_extract()["fault"])

    def test_conflicting_journals(self):
        (self.guard / "reserve.events").write_text("1|Start|stale")
        self.assertTrue(self.run_extract()["fault"])

    def test_failed_close(self):
        (self.guard / "reserve.result").write_text("monitor lost exit=False")
        self.assertTrue(self.run_extract()["fault"])

    def test_capture_limit(self):
        self.lines[7] = self.lines[7].split("INFO")[0] + "WARN - Property snapshot export failed: Rolling CSV limit (8 MiB)\n"
        self.save_log()
        report = self.run_extract()
        self.assertTrue(report["fault"])
        self.assertEqual(report["races"][-1]["status"], "interrupted")

    def test_extra_wrap_after_final_live(self):
        self.lines.insert(-1, self.lines[-1].split("Final Exit")[0] + "Replay restarted\n")
        self.save_log()
        self.assertTrue(self.run_extract()["fault"])

    def test_process_restart(self):
        self.lines.insert(5, "[host] INFO - Starting SimHub v9\n")
        self.save_log()
        with self.assertRaises(ValueError):
            self.run_extract()

    def test_deadline(self):
        self.plan["seconds"] = 10
        self.save_plan()
        self.assertTrue(self.run_extract()["fault"])

    def test_bad_csv(self):
        for samples in ([2, 2], [7, 3], range(8193)):
            self.capture(samples)
            with self.assertRaises(ValueError):
                self.run_extract()
        self.capture(range(12))
        with self.source.open("a") as f:
            f.write("incomplete,row\n")
        with self.assertRaises(ValueError):
            self.run_extract()
        self.source.write_bytes(b" " * (8 * 1024 * 1024 + 1))
        with self.assertRaises(ValueError):
            self.run_extract()
        self.assertFalse(self.output.exists())


if __name__ == "__main__":
    unittest.main()
