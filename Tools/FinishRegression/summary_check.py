"""Inspect disposable v2 CSV with a parser independent of the writer."""
import csv


def read(path):
    with path.open(encoding="utf-8-sig", newline="") as stream:
        return list(csv.reader(stream))


def inspect(binary, strict):
    directory = binary/"Logs/LalaPluginData/LalaSessionSummaries"
    header, *rows = read(directory/"SessionSummary.csv")
    paths = sorted((directory/"Traces").glob("*.csv"))
    traces = [read(p)[1:] for p in paths if not p.name.startswith("SessionTrace_Same_Same_")]
    groups = [[row[0] for row in group] for group in traces]
    print("actual laps:", [r[15] for r in rows], "trace groups:", groups)
    assert len(header) == 30 and all(len(r) == 30 and r[0] == "v2" for r in rows)
    first = rows[0]
    assert first[15:17] == ["12", "1"] and abs(float(first[17])-44.2) < 1e-6
    assert float(first[21]) == 2 and float(first[20]) == 4
    print("first row: expected deficit", first[11], "actual deficit", repr(first[27]),
          "elapsed, start, added, finish, used:", first[18:23])
    if strict:
        # Original five #919 controls. Extend only after all five agree.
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
        if not all(goals.values()):
            return 1
        assert [float(x) for x in first[18:23]] == [1234.2, 28, 4, 2, 30]
        assert first[27] == "1"
        assert [r[4] for r in rows] == ["car1:1", "car2:1", "carRestart", "carRestart", "carManual", "carWrongPlan", "carLap"]
        assert [r[11] for r in rows] == ["0", "0", "", "", "1", "", ""]
        assert rows[1][17] == "0" and rows[1][27] == "0"
        assert rows[2][17] == "" and rows[2][27] == "" and rows[2][21] == "0"
        assert rows[3][19] == "0" and rows[3][21] == "0"
        assert all(v == "" for v in rows[-2][6:12])
        assert rows[-1][27] == "1" and rows[-1][17] == rows[-1][19] == rows[-1][22] == ""
        assert len(paths) == 10
        assert sorted(groups) == sorted([["11","12"],["11"],["1"],["3"],["1"],["1"],["1"],["1"]])
        assert all(len(row)==9 for group in traces for row in group)
        print("PASS exact v2 rows, elapsed, mass balance, nullable fields, plan and trace isolation")
        return 0
    assert [r[15] for r in rows] == ["12", "1", "2", "7"]
    assert [r[11] for r in rows] == ["1", "0", "0", ""]
    assert all(r[27] == "" for r in rows)
    assert [float(x) for x in first[18:23]] == [1244.2, 30, 4, 2, 32]
    assert float(rows[3][18]) == 200 and float(rows[3][19]) == 12
    assert groups == [["11", "1", "3"]]
    print("Reproduced current Summary behaviour, including unresolved defects")
    return 0
