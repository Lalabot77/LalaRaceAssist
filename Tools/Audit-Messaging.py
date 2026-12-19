"""TASK 011. Rebuild the research register from full history, source and package literals."""
import csv
import io
import json
from pathlib import Path
import re
import runpy
import subprocess
import zipfile

import openpyxl

ROOT = Path(__file__).resolve().parents[1]
REPORT = ROOT / 'Docs/Internal/Audits/Messaging_Recovery_011'
V5 = '1770a509aacca9f2847638b22c3f06cd0414f6c5:Docs/Message_Catalog_v5'


def blob(name):
    return subprocess.check_output(['git', 'cat-file', 'blob', name], cwd=ROOT)


def index(rows):
    result = {}
    seen = set()
    for row in rows:
        key = row['MsgId']
        if not key.strip() or key.lower() in seen:
            raise ValueError(f'Missing or duplicate ID {key!r}')
        seen.add(key.lower())
        result[key] = row
    return result


def workbook(name):
    book = openpyxl.load_workbook(io.BytesIO(blob(name)), read_only=True, data_only=True)
    rows = iter(book['Messages'].values)
    next(rows)
    keys = next(rows)
    return index(dict(zip(keys, row)) for row in rows if any(row))


def bindings():
    pattern = re.compile(r'\b(?:MSG(?:V1)?\.\w+|MsgCx\w*)', re.I)
    result = {}
    for package in sorted((ROOT / 'Dash Files').rglob('*.simhubdash')):
        documents = {}
        with zipfile.ZipFile(package) as archive:
            for name in archive.namelist():
                if name.lower().endswith(('json', '.js')):
                    hits = pattern.findall(archive.read(name).decode('utf-8-sig'))
                    if hits:
                        documents[name] = sorted(set(hits))
        result[package.relative_to(ROOT).as_posix()] = documents
    return result


# Reviewed against MessageEvaluators.cs. This describes predicates, not a second engine.
RULES = """
PitRequiredCaution|Fuel Model|Race|0 < LiveLapsRemainingInRace < 2|PIT_SOON
PitRequiredWarning|Fuel Model|Race|LiveLapsRemainingInRace <= 0|PIT_NOW
FlagGreenStart|Session flags|any|Green and CompletedLaps <= 1 (missing laps count as zero)|
FlagGreenClear|Session flags|any|Green level, no prior yellow required|GREEN
FlagBlue|Session flags|any|Blue 0x20|BLUE
FlagGreen|Session flags|any|Green 0x4|FLAG
FlagYellowLocal|Session flags|any|Yellow or waving (0x8 or 0x100), literal distance placeholder|
FlagFCY|Session flags|any|Caution or waving (0x4000 or 0x8000)|
SafetyCar|Session flags|any|Flags present and (PaceMode present and != 4 or FCY condition)|
FlagWhite|Session flags|any|White 0x2|WHITE
FlagCheckered|Session flags|any|Checkered 0x1|CHECKERED
FlagBlack|Session flags|any|Black 0x10000|BLACK
FlagMeatball|Session flags|any|0x100000, verify against #938|MEATBALL
PitWindowOpen|Fuel Model|any|IsPitWindowOpen true|
RefuelComplete|Pit service|any|PlayerCarPitSvFlags & 0x10 set, completion unproven|
TrackMarkersCaptured|Pit markers|any|Captured pulse once per normalized track per reset|trackmarkers.captured.<track> / Pit markers learned for <track>.
TrackMarkersLengthDelta|Pit markers|any|LengthDelta pulse once per normalized track per reset|trackmarkers.length_delta.<track> / Track length changed; pit marker distances may be off.
TrackMarkersLockedMismatch|Pit markers|any|LockedMismatch pulse once per normalized track per reset|trackmarkers.lock_mismatch.<track> / Locked pit markers differ from live detection for <track>.
FuelSaveRequired|Fuel Model|any|DeltaLaps < -0.15|
FuelCanPush|Fuel Model|Race|IsFuelReady and PitStopsRequiredByFuel == 0, once until non-Race, missing session or reset|PUSH_OK
CatchClassAhead|Unassigned (Strategy/Opponents candidate)|none|No evaluator, ahead gap unavailable|
DriverClassPosition|GameData class rank|any|Positive PositionInClass differs from previous positive sample|POS_CHANGE / {PXX} becomes P plus rank
TrafficBehindClose|Traffic|any|0 < TrafficBehindGapSeconds <= 2|BEHIND_CLOSE
TrafficBehindFast|Traffic|any|0 < TrafficBehindDistanceM <= 12|BEHIND_ATTACK
FasterClassBehind|Legacy MessagingSystem|Race|Nonblank CurrentFasterClassApproachLine|FASTER_CLASS
IncidentAhead|Unassigned (traffic candidate)|none|No evaluator, IncidentAheadWarning fixed false|
SlowDown|Race control|any|SlowDownTimeRemaining > 0|SLOWDOWN
IncPoints|Player incident telemetry|any|PlayerCarDriverIncidentCount >= 14|INCIDENT_WARN
"""


def main():
    defaults = index(json.loads(runpy.run_path(str(ROOT / 'Tools/Test-Messaging.py'))['run']())['Messages'])
    sample = index(json.loads((ROOT / 'Sample Simhub Folder jsons/LalaPlugin/Messages.json').read_text()))
    history = workbook(V5 + '.xlsx')
    mapping = index(csv.DictReader(io.StringIO(blob(V5 + '_MessageToSignal_Map.csv').decode())))
    signals = list(csv.DictReader(io.StringIO(blob(V5 + '_Signals.csv').decode())))
    rules = {'Eval_' + r[0]: r[1:] for r in (line.split('|') for line in RULES.strip().splitlines())}
    engine = (ROOT / 'Messaging/MessageEngine.cs').read_text()
    registered = dict(re.findall(r'{ "(Eval_\w+)", new (.+?) }', engine))
    if set(mapping) != set(history) or set(sample) - set(defaults):
        raise ValueError('Review catalogue membership')
    records = []
    for key in dict.fromkeys([*defaults, *history]):
        row = defaults.get(key)
        if row:
            ev = row['EvaluatorId']
            owner, session, trigger, token = rules[ev]
            status = 'registered' if ev in registered else 'placeholder'
            if ev in ('Eval_SlowDown', 'Eval_TrafficBehindClose', 'Eval_TrafficBehindFast'):
                status = 'registered, unavailable input'
        else:
            if key not in ('rejoin.threat_high', 'rejoin.threat_med'):
                raise ValueError(key)
            owner, session, trigger, token = 'Rejoin Assist', 'none', 'Excluded on load', ''
            status = 'excluded'
        records.append(dict(MsgId=key, owner=owner, status=status, sessionGate=session, trigger=trigger,
                            actualTokenAndOverrides=token or None, registration=registered.get(row['EvaluatorId']) if row else None,
                            definition=row, sampleDifferences=None if key not in sample else
                            {k: v for k, v in sample[key].items() if k not in row or row[k] != v},
                            sampleOmissions=sorted(set(row) - set(sample[key])) if key in sample else None,
                            workbookV5=history.get(key), csvV5=mapping.get(key)))
    data = dict(records=records, historicalSignals=signals, packageReferences=bindings(),
                workbookV3=workbook('3c6b6366e757fe68ae42ded62631586bd1caf221'),
                workbookV4=workbook('e36df2487e531269f19bfcbc22c6b31f6a4bbc98'))
    (REPORT / 'Register.json').write_text(json.dumps(data, indent=2, ensure_ascii=False) + '\n', encoding='utf-8')


if __name__ == '__main__':
    main()
