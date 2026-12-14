#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent;changes={}
def edit(path,pairs):
 p=root/path;s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.18.6 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
if 'bundleVersion="0.18.6"' not in (root/'Assets/TramIO/Editor/Setup.cs').read_text():raise SystemExit('Reconstruct 0.18.6 first')
edit('Assets/TramIO/Editor/AndroidBuild.cs',[
 ('[MenuItem("Tram.io/Build Android APK")]','[MenuItem("Tram.io/Build unverified development APK")]'),
 ('var path=Path.GetFullPath("Builds/TramIO-arm64.apk");','var staged=Environment.GetEnvironmentVariable("TRAMIO_STAGED_APK");var path=Path.GetFullPath(string.IsNullOrEmpty(staged)?"Builds/dev/TramIO-arm64.apk":staged);')])
edit('Tools/build_android.sh',[
 ('mkdir -p Logs\nrm -f -- Builds/TramIO-arm64.apk','mkdir -p Logs Builds\nstage_dir=$(mktemp -d "$PWD/Builds/.release.XXXXXXXX")\ntrap \'rm -rf -- "$stage_dir"\' EXIT\nstaged="$stage_dir/TramIO-arm64.apk"'),
 ('"$UNITY_EDITOR" -batchmode','TRAMIO_STAGED_APK="$staged" "$UNITY_EDITOR" -batchmode'),
 ('test -s Builds/TramIO-arm64.apk\nbash Tools/check_release.sh Builds/TramIO-arm64.apk','test -f "$staged" && test -s "$staged" || exit 1\nbash Tools/check_release.sh "$staged"\ntest ! -d Builds/TramIO-arm64.apk\nmv -f -- "$staged" Builds/TramIO-arm64.apk\necho "Validated APK promoted to Builds/TramIO-arm64.apk"')])
edit('Tools/verify_dependencies.py',[
 ("for file in ['Assets/TramIO/Editor/AndroidBuild.cs','Tools/build_android.sh','Tools/check_apk.sh']:","for file in ['Tools/build_android.sh','Tools/check_apk.sh']:"),
 ("self.assertIn('rm -f --', (root/'Tools/build_android.sh').read_text())","self.assertIn('TRAMIO_STAGED_APK', (root/'Assets/TramIO/Editor/AndroidBuild.cs').read_text())\n  self.assertIn('bash Tools/check_release.sh', (root/'Tools/build_android.sh').read_text())\n  self.assertIn('mv -f --', (root/'Tools/build_android.sh').read_text())")])
for target,source in [('Tools/test_release_gate.py','test_release_gate.py'),('Tools/audit_project.py','audit_project.py')]:
 p=root/target
 if p.exists() or not p.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(p))
 changes[p]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.19.1 integration patch applied; application version remains 0.18.6')
