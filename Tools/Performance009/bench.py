"""Category C. No plugin imports, real settings, configurable paths or time gates."""
import csv
import io
import json
import math
import os
import platform
import statistics
import tempfile
import time
import tracemalloc
from pathlib import Path


def encode(rows):
    stream = io.StringIO(newline="")
    csv.writer(stream).writerows(rows)
    return stream.getvalue().encode("utf8")


def extend(data, stamp, values):
    reader = csv.reader(io.StringIO(data.decode("utf8"), newline=""))
    header = next(reader, [])
    if header[:1] != ["SimHubProperty"]:
        header, reader = ["SimHubProperty"], []
    previous = {row[0]: row[1:] for row in reader}
    width = len(header)-1
    rows = [header + [stamp]]
    for name in sorted(previous.keys() | values.keys()):
        old = previous.get(name, [])
        rows.append([name] + old + [""]*(width-len(old)) + [values.get(name, "")])
    return encode(rows)


def wide(folder, properties, captures, chars, cap=None):
    keys = [f"P{i:04}" for i in range(properties)]
    value = "x"*chars
    values = dict.fromkeys(keys, value)
    prior = min(captures-1, cap-1) if cap else captures-1
    header = ["SimHubProperty"] + ["00000000"]*prior
    data = encode([header] + [[key] + [value]*prior for key in keys])
    path = folder / "history.csv"
    path.write_bytes(data)
    expected = encode([header + ["00000001"]] + [[key] + [value]*(prior+1) for key in keys])

    def run():
        return extend(path.read_bytes(), "00000001", values)

    # Fixed-width ASCII with CRLF. Sum all emitted files, not just values.
    cells = sum(min(i, cap or i) for i in range(1, captures+1))
    cumulative = captures*(16 + properties*7) + cells*(9 + (chars+1)*properties)
    assert len(expected) == 16 + properties*7 + (prior+1)*(9 + (chars+1)*properties)
    return dict(properties=properties, captures=captures, chars=chars, hypothetical_cap=cap,
                cumulative_bytes=cumulative, cumulative_cells=cells*properties,
                **measure(run, expected))


def measure(run, expected):
    assert run() == expected
    samples = []
    for _ in range(21):
        start = time.perf_counter_ns()
        actual = run()
        samples.append(time.perf_counter_ns()-start)
        assert actual == expected
    tracemalloc.start()
    actual = run()
    peak = tracemalloc.get_traced_memory()[1]
    tracemalloc.stop()
    assert actual == expected
    return dict(bytes=len(expected), peak_python_bytes=peak,
                us=[round(x/1000) for x in (statistics.median(samples),
                    sorted(samples)[math.ceil(.95*len(samples))-1], max(samples))])


def persist(folder, n, staged):
    payload = [{"id": i, "locked": True, "pace": 92.5} for i in range(n)]
    target = folder / "test.json"
    stage = folder / "test.tmp"
    expected = json.dumps(payload).encode()
    target.write_bytes(expected)

    def run():
        data = json.dumps(payload).encode()
        if staged:
            stage.write_bytes(data)
            os.replace(stage, target)
        else:
            target.write_bytes(data)
        return target.read_bytes()

    result = measure(run, expected)
    assert json.loads(target.read_bytes()) == payload and not stage.exists()
    return dict(rows=n, staged=staged, **result)


if __name__ == "__main__":
    if not __debug__:
        raise SystemExit("Assertions required")
    a = extend(b"SnapshotUtc,legacy\r\n", "a", {"Z": 'x,"y"'})
    assert extend(a, "b", {"A": "1"}) == encode([
        ["SimHubProperty", "a", "b"], ["A", "", "1"], ["Z", 'x,"y"', ""]])
    with tempfile.TemporaryDirectory(prefix="perf009-") as temp:
        folder = Path(temp)
        tests = [(20, 10, 4), (500, 10, 4), (500, 100, 4), (500, 1000, 4),
                 (500, 100, 32), (500, 1000, 4, 60)]
        print(json.dumps(dict(runtime=platform.python_version(), system=platform.platform(),
                              wide=[wide(folder, *args) for args in tests],
                              json_io=[persist(folder, n, staged) for n in (20, 2000)
                                       for staged in (False, True)]), indent=2))
