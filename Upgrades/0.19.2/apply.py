#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
path=root/'Tools/audit_dependencies.py';s=path.read_text();guard=root/'Tools/pilot_guard.py'
if not (root/'Tools/audit_project.py').is_file():raise SystemExit('Apply 0.19.1 first')
if guard.exists() or guard.is_symlink():raise SystemExit('Pilot guard already exists')
for a,b in [('from pathlib import Path','from pathlib import Path\nfrom pilot_guard import pilot_violations'),('errors,warnings=audit(manifest,lock,editor)','errors,warnings=audit(manifest,lock,editor)\n errors.extend(pilot_violations(r))')]:
 if s.count(a)!=1:raise SystemExit('Unexpected 0.19.1 baseline: '+a)
 s=s.replace(a,b,1)
data=(here/'pilot_guard.py').read_bytes();guard.write_bytes(data);path.write_text(s)
print('0.19.2 pilot guard applied; application version unchanged')
