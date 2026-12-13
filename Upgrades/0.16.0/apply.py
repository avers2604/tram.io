#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
runtime=root/'Assets/TramIO/Runtime';core=root/'Assets/TramIO/Core';tests=root/'Assets/TramIO/Tests/Editor';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.15.9 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(runtime/'TramGame.Replay.cs',[('void OpenReplay(){CloseReplay();replayPanel=true;','void OpenReplay(){CloseReplay();replay3dWanted=true;replay3dUnavailable=false;replayPanel=true;'),('void CloseReplay(){replayPanel=','void CloseReplay(){DisposeReplay3D();replayPanel=')])
edit(runtime/'TramGame.CanvasExtras.cs',[
 ('RawImage replayImage;Slider replaySlider;','RawImage replayImage;Button replayViewButton;UiText replayViewLabel;Slider replaySlider;'),
 ('replayStatus=ExtraText(replayRoot,"Status","",14,64,28,TextAnchor.MiddleCenter);','replayStatus=ExtraText(replayRoot,"Status","",13,64,28,TextAnchor.MiddleLeft);HudPlace(replayStatus.rectTransform,26,64,258,28);replayViewButton=ExtraButton(replayRoot,"View","2D / 3D",()=>replay3dWanted=!replay3dWanted,290,60,114,36,out replayViewLabel);'),
 ('HudSet(replayStatus,valid?"Тактическая карта · запись последней игры":replayNotice);if(!valid)return;replayImage.texture=replayTexture;','HudVisible(replayViewButton,valid);if(!valid){HudSet(replayStatus,replayNotice);return;}bool three=UpdateReplay3D();HudSet(replayStatus,three?"3D · модели вагонов условные":"Тактическая карта");replayViewButton.interactable=!replay3dUnavailable;HudSet(replayViewLabel,replay3dUnavailable?"Только 2D":replay3dWanted?"Вид: 3D":"Вид: 2D");replayImage.texture=three?(Texture)replay3dTarget:replayTexture;'),
 ('HudVisible(replayMarkers[i],r.Alive);if(!r.Alive)continue;','HudVisible(replayMarkers[i],!three&&r.Alive);if(three||!r.Alive)continue;')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.15.9";','PlayerSettings.bundleVersion="0.16.0";')])
for target,source in [(core/'ReplayPresentation.cs','ReplayPresentation.cs'),(runtime/'TramGame.Replay3D.cs','TramGame.Replay3D.cs'),(tests/'ReplayPresentationTests.cs','ReplayPresentationTests.cs'),(root/'Tools/verify_replay3d.py','verify_replay3d.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.16.0 applied')
