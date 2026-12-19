"""Read-only checks against the baseline tree, no SimHub execution."""
import json
from pathlib import Path
import re
import xml.etree.ElementTree as ET
from zipfile import ZipFile

REVIEW = Path(__file__).resolve().parents[1]
ROOT = REVIEW.parents[2]
if not __debug__:
    raise RuntimeError("enable assertions")
project = ET.parse(ROOT/"LaunchPlugin.csproj")
assert project.find(".//{*}TargetFrameworkVersion").text == "v4.8"
assert project.find(".//{*}LangVersion").text == "7.3"
for node in project.iter():
    item = node.attrib.get("Include", "")
    assert REVIEW.name not in item and "**" not in item
for file in REVIEW.glob("*.md"):
    for ref in re.findall(r"\]\(([^)#]+)",file.read_text()):
        if not ref.startswith("https:"):
            assert (file.parent/ref).exists(), (file,ref)
for file in (REVIEW/"model").glob("*.py"):
    compile(file.read_text(),file.name,"exec")

logger = (ROOT/"SessionSummaryLogger.cs").read_text()
header = logger.split("private string BuildSummaryHeaderLine()")[1].split("private string BuildSummaryRowLine")[0]
fields = re.findall('"([A-Za-z0-9_]+)"',header)
row = logger.split("private string BuildSummaryRowLine")[1].split("private string BuildTraceHeaderLine")[0]
values = re.findall(r"ToCsvValue\(([^)]+)",row)
assert len(fields) == len(values) == 30
assert (fields[11],values[11]) == ("Planner_LapsLappedExpected","summary.PlannerLapsLappedExpected")
assert (fields[27],values[27]) == ("Actual_LapsLapped","summary.ActualLapsLapped")
print("Project, Python syntax, links and CSV source mapping passed")


def nodes(items):
    for item in items:
        yield item
        yield from nodes(item.get("Childrens") or [])


for name in ("Strategy Dash","Driver Dash","Race Engineer"):
    with ZipFile(ROOT/"Dash Files"/("Lala-"+name+".simhubdash")) as z:
        pages = {key.replace("\\","/").split("/")[-1]:json.loads(z.read(key).decode("utf-8-sig"))
                 for key in z.namelist() if key.lower().endswith(".djson")}
    root = pages["Lala-"+name+".djson"]
    text = json.dumps(pages,ensure_ascii=False)
    if name == "Strategy Dash":
        assert "isnull([LalaLaunch.Fuel.ObserverUnavailable],false) or not isnull([LalaLaunch.Fuel.Burn.TargetValid],false),'--',format([LalaLaunch.Fuel.Burn.Target]" in text
    if name == "Race Engineer":
        assert len(set(x["ScreenId"] for x in root["Screens"])) == len(root["Screens"]) == 17
        for page in (root,pages["EngineerTraffic.djson"]):
            for screen in page["Screens"]:
                for item in nodes(screen["Items"]):
                    assert not item.get("SimulateKey")
                    assert not item.get("TriggerAction") or item["TriggerAction"].startswith("LalaLaunch.RE.")
    tokens = sorted(set(re.findall(r"LalaLaunch\.((?:Race\.|RaceFinish\.|Fuel\.|MonitorSystem\.|PreRace\.)[\w.]+)",text)))
    print(name,len(tokens),"distinct scoped references")
    print(" ".join(t for t in tokens if name == "Race Engineer" or re.search("LapLikely|EndPhase|PitWindow|StopsRequired|Refuel|Burn.Target|RemainingInRace",t)))
