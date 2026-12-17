"""Synthetic scaling control for TH32. No production files or plugin code."""
import csv
import io
import statistics
import time


if not __debug__:
    raise SystemExit("Run without -O or PYTHONOPTIMIZE so all diagnostic checks execute.")


def render(rows):
    output = io.StringIO()
    csv.writer(output).writerows(rows)
    return output.getvalue()


def extend(text):
    rows = list(csv.reader(io.StringIO(text)))
    rows[0].append("next")
    for row in rows[1:]:
        row.append("1.25")
    return render(rows)


for columns in (10, 100, 1000):
    table = [["SimHubProperty"] + [str(i) for i in range(columns)]]
    table.extend([[f"Item.{n}"] + ["1.25"] * columns for n in range(500)])
    original = render(table)
    extend(original)
    samples = []
    for iteration in range(7):
        start = time.perf_counter()
        result = extend(original)
        samples.append((time.perf_counter() - start) * 1000)
    after = list(csv.reader(io.StringIO(result)))
    assert len(after) == 501 and all(len(row) == columns + 2 for row in after)
    assert [row[:-1] for row in after] == table
    print(columns, "existing columns", len(original), "ASCII bytes",
          round(statistics.median(samples), 2), "ms median")
