"""Exact ordered JSONL comparison. Never echo potentially private contents."""
import itertools
import json
import sys


def unique(pairs):
    obj = dict(pairs)
    if len(obj) != len(pairs):
        raise ValueError("Duplicate key")
    return obj


def records(lines):
    for line in lines:
        row = json.loads(line, object_pairs_hook=unique)
        if not isinstance(row, dict) or not {"frame", "stage", "outputs"} <= row.keys():
            raise ValueError("Incomplete event")
        yield json.dumps(row, sort_keys=True, allow_nan=False)


def compare(before, after):
    count = 0
    for count, pair in enumerate(itertools.zip_longest(records(before), records(after)), 1):
        if pair[0] != pair[1]:
            raise ValueError(f"Event {count} differs or missing")
    if not count:
        raise ValueError("Empty trace")
    return count


if __name__ == "__main__":
    if len(sys.argv) == 1:
        a, b = [json.dumps(dict(frame=1, stage="direct", outputs={"valid": v}))
                for v in (True, 1)]
        compare([a, b], [a, b])
        for x, y in (([], []), ([a], [b]), ([a], [a, b]), ([a, b], [b, a]), (["{}"], ["{}"])):
            try:
                compare(x, y)
            except ValueError:
                continue
            raise RuntimeError("Negative control accepted")
        print("Comparator controls passed")
    elif len(sys.argv) == 3:
        with open(sys.argv[1], encoding="utf-8-sig") as first, open(sys.argv[2], encoding="utf-8-sig") as second:
            print(compare(first, second), "matching events")
    else:
        raise SystemExit("compare.py [before.jsonl after.jsonl]")
