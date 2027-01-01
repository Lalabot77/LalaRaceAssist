"""Inventory the pinned DEV expressions, including hidden items. No NCalc emulation."""
from collections import Counter
import json
from pathlib import Path
import zipfile

ROOT = Path(__file__).resolve().parents[2]
DIRECT = {"Lala-Driver Dash", "Lala-Strategy Dash", "Lala-Race Engineer"}


def expressions(node):
    if isinstance(node, dict):
        for key, value in node.items():
            if key == "Expression" and isinstance(value, str) and "livegapsec" in value.lower():
                yield value
            else:
                yield from expressions(value)
    elif isinstance(node, list):
        for item in node:
            yield from expressions(item)


def main():
    seen = set()
    for package in sorted((ROOT / "Dash Files").glob("*.simhubdash")):
        actual = Counter()
        with zipfile.ZipFile(package) as archive:
            for member in archive.namelist():
                if not member.lower().endswith((".djson", ".json", ".js")):
                    continue
                raw = archive.read(member)
                if b"livegapsec" not in raw.lower():
                    continue
                found = list(expressions(json.loads(raw.decode("utf-8-sig"))))
                if len(found) != raw.lower().count(b"livegapsec"):
                    raise ValueError(f"Review indirect or compound binding in {member}")
                actual.update(found)
        expected = Counter()
        if package.stem in DIRECT:
            for family in ("Race", "Track"):
                for side in ("Ahead", "Behind"):
                    key = f"[LalaLaunch.H2H{family}.{side}.LiveGapSec]"
                    expected.update((key, key + "<60", f"secondstotimespan({key})"))
        if actual != expected:
            raise ValueError(f"Re-audit DASH gap guards in {package.name}")
        seen.add(package.stem)
        if actual or package.stem == "Lala-Head2Head":
            print(package.stem, sum(actual.values()), "direct expressions")
    if not seen.issuperset(DIRECT | {"Lala-Head2Head"}):
        raise ValueError("Missing DEV dashboard package")


if __name__ == "__main__":
    main()
