"""One-time migration. Never overwrite an edited export. Use a new output directory."""
import argparse
import io
import json
from pathlib import Path
import re
import uuid
import zipfile

from inputs import INPUTS, blob, doc, items, title, unpack
from expressions import apply


def encode(value):
    return (json.dumps(value, ensure_ascii=False, allow_nan=False, indent=2) + '\n').encode()


def output_name(old, new, n):
    return new + n[len(old):] if n.startswith(old + '.djson') else n


def pack(files):
    out = io.BytesIO()
    with zipfile.ZipFile(out, 'w') as z:
        for path, data in sorted(files.items()):
            info = zipfile.ZipInfo(path, (2027, 1, 2, 0, 0, 0))
            info.create_system = 3
            info.external_attr = 0o100644 << 16
            z.writestr(info, data, compress_type=zipfile.ZIP_DEFLATED, compresslevel=9)
    return out.getvalue()


def migrate(key, source):
    old, before = unpack(source)
    new = title(key)
    result = {}
    root = old + '.djson'
    version = doc(before[root])['Metadata']['DashboardVersion'] + '.7'
    meta = {'Title': new, 'DashboardVersion': version}
    for file, contents in before.items():
        if file.lower().endswith('.djson'):
            body = doc(contents)
            if file == root:
                body['Id'] = str(uuid.uuid5(uuid.NAMESPACE_URL, 'LalaRaceAssist/1071/' + new))
                body['Metadata'].update(meta)
            for screen in body['Screens']:
                for path, item in items(screen['Items']):
                    apply(key, file, screen['Name'], path, item)
            if body != doc(contents):
                contents = encode(body)
        elif file == root + '.metadata':
            sidecar = doc(contents)
            sidecar.update(meta)
            contents = encode(sidecar)
        elif file == 'JavascriptExtensions/LalaDashboardVersion.js':
            for const, value in [('NAME', new), ('VERSION', version)]:
                pattern = (r'(const LALA_DASH_' + const + r' = ")[^"]*(";)').encode()
                contents, count = re.subn(pattern, lambda m: m[1]+value.encode()+m[2], contents)
                assert count == 1
        result[new + '/' + output_name(old, new, file)] = contents
    return pack(result)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('destination', type=Path)
    out = parser.parse_args().destination
    out.mkdir(parents=True, exist_ok=False)
    for key, source in INPUTS.items():
        package = migrate(key, blob(*source))
        (out / (title(key)+'.simhubdash')).write_bytes(package)
        print(title(key), len(package))
