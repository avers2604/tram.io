#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent;tools=root/'Tools';changes={}
if not (root/'Assets/TramIO/Core/ReplayFileStore.cs').is_file():raise SystemExit('Apply 0.19.3 first')
if not (tools/'verify_gestures.py').is_file():raise SystemExit('Missing atlas gesture checks')
for name in ('verify_atlas_view.py','run_source_checks.py','test_source_checks.py'):
 target=tools/name;data=(here/name).read_bytes()
 if target.exists() and (name!='verify_atlas_view.py' or target.read_bytes()!=data):raise SystemExit('Conflict or already applied: '+str(target))
 changes[target]=data
# A historical script defaults to its own directory, not the restored project root.
p=tools/'verify_countries.py';s=p.read_text();old='ROOT=Path(sys.argv.pop(1)) if len(sys.argv)>1 else Path(__file__).parent';new='ROOT=Path(sys.argv.pop(1)) if len(sys.argv)>1 else Path(__file__).resolve().parents[1]'
if s.count(old)!=1:raise SystemExit('Unexpected country verification baseline')
changes[p]=s.replace(old,new,1).encode()
for p,data in changes.items():p.write_bytes(data)
print('0.19.5 source check integration applied; app version unchanged')
