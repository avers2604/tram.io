#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent;changes={}
def edit(path,pairs):
 p=root/path;s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.18.3 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
if 'PlayerSettings.bundleVersion="0.18.3";' not in (root/'Assets/TramIO/Editor/Setup.cs').read_text():raise SystemExit('Apply original 0.18.3 first')
edit('Assets/TramIO/Runtime/TramGame.CanvasHud.cs',[
 ('t.fontSize=size;t.color=color;','t.fontSize=size;t.fontStyle=UiPresentation.Heading(size)?FontStyle.Bold:FontStyle.Normal;t.color=color;'),
 ('b.navigation=nav;b.onClick.AddListener(()=>click());','b.navigation=nav;SetUiButtonMotion(b);b.onClick.AddListener(()=>click());'),
 ('label.rectTransform.offsetMin=label.rectTransform.offsetMax=Vector2.zero;','label.rectTransform.offsetMin=new Vector2(4,2);label.rectTransform.offsetMax=new Vector2(-4,-2);')])
edit('Assets/TramIO/Runtime/TramGame.CanvasGarage.cs',[
 ('garageFade.alpha=GarageMotion.Opacity(garageMenuAge);','garageFade.alpha=UiPresentation.MenuOpacity(garageMenuAge,UiMotionReduced);'),
 ('previewPivot.localScale=Vector3.one*GarageMotion.Scale(garagePreviewAge);previewPivot.Rotate(Vector3.up,22f*dt,Space.World);','previewPivot.localScale=Vector3.one*UiPresentation.PreviewScale(garagePreviewAge,UiMotionReduced);float angle=UiPresentation.PreviewDegrees(dt,UiMotionReduced);if(angle!=0)previewPivot.Rotate(Vector3.up,angle,Space.World);')])
edit('Assets/TramIO/Runtime/TramGame.CanvasPanels.cs',[
 ('diagnosticsButton=PanelButton("Diagnostics",r,DiagnosticsLabel(),ToggleDiagnostics,26,650,378,44).GetComponentInChildren<UiText>();','diagnosticsButton=PanelButton("Diagnostics",r,DiagnosticsLabel(),ToggleDiagnostics,26,650,186,44).GetComponentInChildren<UiText>();motionLabel=PanelButton("Motion",r,MotionLabel(),ToggleUiMotion,218,650,186,44).GetComponentInChildren<UiText>();'),
 ('HudSet(diagnosticsButton,DiagnosticsLabel());','HudSet(diagnosticsButton,DiagnosticsLabel());HudSet(motionLabel,MotionLabel());')])
edit('Assets/TramIO/Runtime/TramGame.Typography.cs',[('bool snap=!wasActive||','bool snap=UiMotionReduced||!wasActive||')])
for target,source in [('Assets/TramIO/Core/UiPresentation.cs','UiPresentation.cs'),('Assets/TramIO/Runtime/TramGame.UiMotion.cs','TramGame.UiMotion.cs'),('Assets/TramIO/Tests/Editor/UiPresentationTests.cs','UiPresentationTests.cs')]:
 p=root/target
 if p.exists() or not p.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(p))
 changes[p]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.18.3 UI polish applied; version unchanged')
