"""Inspect disposable v2 CSV with a parser independent of the writer."""
import csv


def read(path):
    with path.open(encoding="utf-8-sig", newline="") as stream:
        return list(csv.reader(stream))


def inspect(binary, strict):
    directory = binary/"Logs/LalaPluginData/LalaSessionSummaries"
    header, *rows = read(directory/"SessionSummary.csv")
    traces = [read(p)[1:] for p in sorted((directory/"Traces").glob("*.csv"))]
    groups = [[row[0] for row in group] for group in traces]
    print("actual laps:", [r[15] for r in rows], "trace groups:", groups)
    assert len(header) == 30 and all(len(r) == 30 and r[0] == "v2" for r in rows)
    first = rows[0]
    assert first[15:17] == ["12", "1"] and abs(float(first[17])-44.2) < 1e-6
    assert float(first[21]) == 2 and float(first[20]) == 4
    print("first row: expected deficit", first[11], "actual deficit", repr(first[27]),
          "elapsed, start, added, finish, used:", first[18:23])
    if strict:
        # Acceptance tests for a future #919 patch. All should fail independently today.
        goals = {
            "separate trace per key": len(groups) >= 3,
            "green fuel, elapsed and plan": float(first[19]) == 28 and float(first[18]) == 1234.2
            and first[11] == "0",
            "finish lap present once": sum(g.count("12") for g in groups) == 1,
            "late entry excluded": not any(r[4] == "carlate" for r in rows),
            "no re-emission after duplicate start": sum(r[4] == "car2:1" for r in rows) == 1,
        }
        for description, ok in goals.items():
            print("PASS" if ok else "FAIL", description)
        return int(not all(goals.values()))
    assert [r[15] for r in rows] == ["12", "1", "2", "7"]
    assert [r[11] for r in rows] == ["1", "0", "0", ""]
    assert all(r[27] == "" for r in rows)
    assert [float(x) for x in first[18:23]] == [1244.2, 30, 4, 2, 32]
    assert float(rows[3][18]) == 200 and float(rows[3][19]) == 12
    assert groups == [["11", "1", "3"]]
    print("Reproduced current Summary behaviour, including unresolved defects")
    return 0
