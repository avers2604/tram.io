#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent;changes={}
def edit(path,pairs):
 p=root/path;s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.17.5 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit('Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.17.5";','PlayerSettings.bundleVersion="0.18.0";')])
edit('Assets/TramIO/Editor/AndroidBuild.cs',[('PlayerSettings.Android.bundleVersionCode=16;','var version=new Version(PlayerSettings.bundleVersion);PlayerSettings.Android.bundleVersionCode=checked(version.Major*1000000+version.Minor*1000+version.Build);'),('Builds/TramIO-0.12.0-arm64.apk','Builds/TramIO-arm64.apk')])
edit('Tools/build_android.sh',[('mkdir -p Logs','python3 Tools/audit_dependencies.py "$PWD" --strict\nmkdir -p Logs\nrm -f -- Builds/TramIO-arm64.apk'),('Builds/TramIO-0.11.0-arm64.apk','Builds/TramIO-arm64.apk')])
edit('Tools/check_apk.sh',[('Builds/TramIO-0.11.0-arm64.apk','Builds/TramIO-arm64.apk')])
for target,source in [('Tools/audit_dependencies.py','audit_dependencies.py'),('Tools/verify_dependencies.py','verify_dependencies.py'),('Docs/DEPENDENCIES_0.18.md','README.md')]:
 p=root/target
 if p.exists() or not p.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(p))
 changes[p]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.18.0 applied')
