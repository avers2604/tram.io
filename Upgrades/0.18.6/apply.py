#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent;changes={}
def edit(path,pairs):
    p=root/path;s=p.read_text()
    for a,b in pairs:
        if s.count(a)!=1: raise SystemExit('Unexpected 0.18.5 baseline: '+a[:120])
        s=s.replace(a,b,1)
    changes[p]=s
edit('Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.18.5";','PlayerSettings.bundleVersion="0.18.6";')])
edit('Assets/TramIO/Editor/AndroidBuild.cs',[('   Setup.Prepare();','   if(Application.unityVersion!="6000.0.87f1")throw new BuildFailedException("Use reviewed Unity 6000.0.87f1; review policy before changing editor.");\n   Setup.Prepare();')])
edit('Tools/audit_dependencies.py',[("if not m or int(m.group(1))<38:warnings.append('Editor outside reviewed 6000.0.38f1+ line; 16 KB support not established')","if editor!='6000.0.87f1':warnings.append('Editor must be reviewed Unity 6000.0.87f1')")])
edit('Tools/build_android.sh',[
    ('cd "$(dirname "$0")/.."',': "${ZIPALIGN:?Set ZIPALIGN}"\n: "${APKSIGNER:?Set APKSIGNER}"\n: "${APKANALYZER:?Set APKANALYZER}"\ncd "$(dirname "$0")/.."'),
    ('test -s Builds/TramIO-arm64.apk','test -s Builds/TramIO-arm64.apk\nbash Tools/check_release.sh Builds/TramIO-arm64.apk')])
for target,source in [('Tools/check_native.py','check_native.py'),('Tools/check_release.sh','check_release.sh'),('Tools/verify_android.py','verify_android.py'),('Docs/ANDROID_COMPATIBILITY.md','README.md')]:
    p=root/target
    if p.exists() or not p.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(p))
    changes[p]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.18.6 applied; editor migration and device checks pending')
