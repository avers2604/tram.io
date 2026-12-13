#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent;changes={}
def edit(path,pairs):
 p=root/path;s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.18.2 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit('Assets/TramIO/Runtime/TramGame.CanvasHud.cs',[
 ('if(!hudFont)hudFont=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");','if(!hudFont)hudFont=ChooseHudFont();'),
 ('if(session==null||session.Mode==SessionMode.Garage||board==null||riders.Count==0){if(hudCanvas)HudVisible(hudCanvas,false);return;}','if(session==null||session.Mode==SessionMode.Garage||board==null||riders.Count==0){hudMeterBoard=null;if(hudCanvas)HudVisible(hudCanvas,false);return;}'),
 ('bool changed=hudLastMode!=session.Mode;hudLastMode=session.Mode;','TickHudMeter(watched.id,wasActive);bool changed=hudLastMode!=session.Mode;hudLastMode=session.Mode;'),
 ('hudProgress.color=Palette[watched.id];hudProgress.fillAmount=Mathf.Clamp01(percent/100);','')])
edit('Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.18.2";','PlayerSettings.bundleVersion="0.18.3";')])
for target,source in [('Assets/TramIO/Core/UiMeterMotion.cs','UiMeterMotion.cs'),('Assets/TramIO/Runtime/TramGame.Typography.cs','TramGame.Typography.cs'),('Assets/TramIO/Tests/Editor/UiMeterMotionTests.cs','UiMeterMotionTests.cs'),('Tools/verify_typography.py','verify_typography.py')]:
 p=root/target
 if p.exists() or not p.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(p))
 changes[p]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.18.3 applied')
