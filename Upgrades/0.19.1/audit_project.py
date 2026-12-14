#!/usr/bin/env python3
"""Source-only audit of a reconstructed Tram.io project. Never builds an APK."""
import argparse,ast,json,subprocess,sys
from pathlib import Path
REQUIRED={
 'Assets/TramIO/Core':('Board.cs','BotThreat.cs','BotIntercept.cs','ReplayRecorder.cs','FrameDiagnostics.cs','SteeringGesture.cs','ProfileHistory.cs','UiPresentation.cs'),
 'Assets/TramIO/Runtime':('TramGame.cs','TramGame.UI.cs','TramGame.CanvasHud.cs','TramGame.CanvasGarage.cs','TramGame.CanvasPanels.cs','TramGame.Replay3D.cs','TramGame.Quality.cs','TramGame.Energy.cs','TramGame.Diagnostics.cs','TramGame.Input.cs','TramGame.Profile.cs','TramGame.UiMotion.cs'),
 'Tools':('audit_dependencies.py','check_native.py','check_release.sh','build_android.sh','test_release_gate.py'),
 'Packages':('manifest.json',),
 'ProjectSettings':('ProjectVersion.txt',),
}
CONTRACTS={
 'Assets/TramIO/Core/Board.cs':('CopyReplayCells(', 'CopyReplayInputs(', 'Clearance('),
 'Assets/TramIO/Runtime/TramGame.cs':('ReadSteeringPointer()', 'TickDiagnostics();','TickEnergy()'),
 'Assets/TramIO/Runtime/TramGame.UI.cs':('ResetSteering();','DisposeDiagnostics();'),
 'Assets/TramIO/Runtime/TramGame.Diagnostics.cs':('CaptureProfileTiming();','StoreProfileSample('),
 'Assets/TramIO/Editor/Setup.cs':('bundleVersion="0.18.6"',),
 'Assets/TramIO/Editor/AndroidBuild.cs':('TRAMIO_STAGED_APK','Builds/dev/TramIO-arm64.apk','6000.0.87f1','AndroidApiLevel30'),
 'Tools/build_android.sh':('audit_dependencies.py "$PWD" --strict','bash Tools/check_release.sh "$staged"','mv -f -- "$staged" Builds/TramIO-arm64.apk'),
}
def audit(root):
 errors=[];notes=[];parsed=0;shells=0
 for folder,names in REQUIRED.items():
  for name in names:
   if not (root/folder/name).is_file():errors.append('Missing '+folder+'/'+name)
 for file,tokens in CONTRACTS.items():
  path=root/file
  if not path.is_file():errors.append('Missing '+file);continue
  s=path.read_text()
  for token in tokens:
   if token not in s:errors.append(file+': missing '+token)
 for path in sorted((root/'Tools').glob('*.py')):
  try:ast.parse(path.read_text(),filename=str(path));parsed+=1
  except SyntaxError as e:errors.append(str(e))
 for path in sorted((root/'Tools').glob('*.sh')):
  result=subprocess.run(['bash','-n',str(path)],capture_output=True,text=True)
  if result.returncode:errors.append(str(path)+': '+result.stderr.strip())
  else:shells+=1
 for path in [root/'Packages/manifest.json',*sorted((root/'Assets').rglob('*.asmdef'))]:
  if not path.is_file():continue
  try:json.loads(path.read_text())
  except ValueError as e:errors.append(str(path)+': '+str(e))
 if not (root/'Packages/packages-lock.json').is_file():notes.append('Unity has not resolved the package lock')
 if not (root/'RECONSTRUCTION.json').is_file():notes.append('No reconstruction provenance file')
 return {'status':'source_checks_passed' if not errors else 'source_checks_failed','errors':errors,'notes':notes,'python_files_parsed':parsed,'shell_files_parsed':shells,'unity_compiled':False,'android_tested':False}
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('project',type=Path);a=p.parse_args();report=audit(a.project.resolve());print(json.dumps(report,indent=2));return int(bool(report['errors']))
if __name__=='__main__':raise SystemExit(main())
