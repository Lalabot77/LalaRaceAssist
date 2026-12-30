"""Read-only CORE register checks. Python 3.9+ and a full Git checkout."""
import argparse
import csv
import hashlib
import re
import subprocess
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
DEV = "codex/881-racing-dev"


def git(*args):
    return subprocess.check_output(["git", *args], cwd=HERE, text=True).strip()


def table(name):
    with (HERE / (name + ".csv")).open(encoding="utf-8", newline="") as stream:
        for row in csv.DictReader(stream):
            if None in row or None in row.values():
                raise ValueError(f"Malformed {name} row {row}")
            yield row


def index(name, field):
    result = {}
    for row in table(name):
        key = row[field]
        if not key or key in result:
            raise ValueError(f"Invalid or duplicate {name} key {key}")
        result[key] = row
    return result


def drift(expected, actual):
    return [f"{name} expected {expected.get(name)}, observed {actual.get(name)}"
            for name in sorted(expected.keys() | actual.keys())
            if expected.get(name) != actual.get(name)]


def graph(pulls):
    for number in pulls:
        path = []
        while number:
            if number not in pulls or number in path:
                raise ValueError(f"Missing parent or cycle {path} -> {number}")
            path.append(number)
            number = pulls[number]["parent"]


def require(condition, message):
    if not condition:
        raise ValueError(message)


def check(remote=False, publication=None):
    branches = index("branches", "branch")
    pulls = index("pulls", "pr")
    issues = index("issues", "issue")
    recent = index("recent", "pr")
    graph(pulls)
    require(not (issues.keys() & pulls.keys() or pulls.keys() & recent.keys()), "Overlapping IDs")
    expected = {name: row["sha"] for name, row in branches.items()}
    main, dev = expected["main"], expected[DEV]
    for name, row in branches.items():
        sha = row["sha"]
        require(re.fullmatch("[0-9a-f]{40}", sha) and git("cat-file", "-t", sha) == "commit", name)
        for key, target in (("main", main), ("dev", dev)):
            counts = git("rev-list", "--left-right", "--count", sha + "..." + target).split()
            require(counts == [row["ahead_" + key], row["behind_" + key]], name + " counts")
            require(git("merge-base", sha, target) == row[key + "_base"], name + " ancestor")
        children = {n for n, p in pulls.items() if p["base"] == name}
        require(children == set(filter(None, row["base_for"].split("|"))), name + " dependents")
        if row["pr"]:
            require(pulls[row["pr"]]["head"] == name, name + " wrong PR")
        if row["batch"].startswith("B"):
            require(not children and not row["pr"] and row["exclusive"] == row["ahead_main"] == "0",
                    name + " unsafe review batch")
    for n, p in pulls.items():
        head, base = branches[p["head"]], branches[p["base"]]
        require((head["pr"], head["sha"], base["pr"], base["sha"]) ==
                (n, p["sha"], p["parent"], p["live_base"]), n + " inconsistent refs")
        require(git("merge-base", p["sha"], p["live_base"]) == p["merge_base"], n + " PR base")
        require(bool(p["conflicts_base"]) == (p["mergeable"] == "False"), n + " conflict status")
        if p["equivalence"] == "fully incorporated":
            require(head["ahead_dev"] == "0", n + " outside DEV")
        require(p["proposal"] and p["reason_and_gate"], n + " missing action")
    for n, row in issues.items():
        require(row["remaining_action"] and row["proposal"] and row["owner"], n + " incomplete")
        priority = row["priority"]
        require((priority in row["labels"].split("|")) == (row["priority_action"] == "keep"),
                n + " priority")
    for n, p in recent.items():
        if p["merged"] == "True":
            require(git("merge-base", p["merge_sha"], main) == p["merge_sha"], n + " missing merge")
        require(git("cat-file", "-t", p["sha"]) == "commit", n + " missing tip")
    for row in table("packages"):
        revision = main if row["pr"] == "main" else pulls[row["pr"]]["sha"]
        blob = git("rev-parse", revision + ":" + row["path"])
        content = subprocess.check_output(["git", "cat-file", "blob", blob], cwd=HERE)
        require(blob == row["blob"] and hashlib.sha256(content).hexdigest() == row["sha256"], row["path"])
    trees = {}
    for row in table("source"):
        p = pulls[row["pr"]]
        for key, rev in zip(("parent_blob", "head_blob", "main_blob", "dev_blob"),
                            (p["merge_base"], p["sha"], main, dev)):
            if rev not in trees:
                trees[rev] = {s.split("\t")[1]: s.split()[2] for s in git("ls-tree", "--full-tree", rev).splitlines()}
            require(trees[rev].get(row["file"], "") == row[key], p["pr"] + " " + row["file"])
    for doc in HERE.glob("*.md"):
        for link in re.findall(r"\]\(([^)]+)\)", doc.read_text(encoding="utf-8")):
            if link.startswith("https://"):
                match = re.search(r"/blob/([a-f0-9]{40})/(.+)", link)
                if match:
                    git("cat-file", "-t", match[1] + ":" + match[2].split("#")[0])
            else:
                require((doc.parent / link.split("#")[0]).exists(), link)
    print(f"{len(issues)} issues, {len(pulls)} drafts, {len(branches)} branches, {len(recent)} recent PRs")
    if remote:
        if publication:
            name = pulls["1060"]["head"]
            require(re.fullmatch("[a-f0-9]{40}", publication) and
                    git("merge-base", publication, expected[name]) == expected[name], "Unexpected publication")
            expected[name] = publication
        lines = git("ls-remote", "--heads", "origin").splitlines()
        actual = {ref.removeprefix("refs/heads/"): sha for sha, ref in map(str.split, lines)}
        changes = drift(expected, actual)
        require(not changes, "Review remote drift\n" + "\n".join(changes))
        print("Remote refs match")
    print("Register checks passed")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--remote", action="store_true", help="compare all origin heads")
    parser.add_argument("--publication", help="exact reviewed #1060 SHA from #881 for remote comparison")
    options = parser.parse_args()
    if options.publication and not options.remote:
        parser.error("--publication requires --remote")
    try:
        check(options.remote, options.publication)
    except (ValueError, KeyError, subprocess.CalledProcessError) as error:
        sys.exit(str(error))
