#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
runtime=root/'Assets/TramIO/Runtime';core=root/'Assets/TramIO/Core';tests=root/'Assets/TramIO/Tests/Editor';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.15.5 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(runtime/'TramGame.CanvasHud.cs', [('  void BuildCanvasHud(){\n   hudFont=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");if(!hudFont){hudUnavailable=true;return;}\n   hudRound=Rounded(Color.white);hudSprite=Sprite.Create(hudRound,new Rect(0,0,48,48),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(14,14,14,14));','''  bool EnsureCanvasAssets(){
   if(hudUnavailable)return false;if(!hudFont)hudFont=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");if(!hudFont){hudUnavailable=true;return false;}
   if(!hudSprite){hudRound=Rounded(Color.white);hudSprite=Sprite.Create(hudRound,new Rect(0,0,48,48),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(14,14,14,14));}
   if(!EventSystem.current){hudEvents=new GameObject("Tram EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));hudEvents.transform.SetParent(transform,false);}return true;
  }
  void BuildCanvasHud(){
   if(!EnsureCanvasAssets())return;'''),('   if(!EventSystem.current){hudEvents=new GameObject("Match EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));hudEvents.transform.SetParent(transform,false);}\n',''),('  void LateUpdate(){','  void LateUpdate(){\n   TickGarageCanvas();')])
edit(runtime/'TramGame.UI.cs',[('   if(previewPivot){previewPivot.gameObject.SetActive(false);Destroy(previewPivot.gameObject);}','   var angle=previewPivot?previewPivot.localRotation:Quaternion.identity;if(previewPivot){previewPivot.gameObject.SetActive(false);Destroy(previewPivot.gameObject);}'),('model.GetComponent<TramVisual>().Pose(history,Vector2.up,0);','model.GetComponent<TramVisual>().Pose(history,Vector2.up,0);previewPivot.localRotation=angle;garagePreviewAge=0;previewPivot.localScale=Vector3.one*GarageMotion.Scale(0);'),('else DrawGarage(w,h);','else if(!GarageCanvasActive)DrawGarage(w,h);'),('void OnDestroy(){DisposeCanvasHud();','void OnDestroy(){DisposeGarageCanvas();DisposeCanvasHud();')])
edit(runtime/'TramGame.cs',[('TickAtlas();if(replayPanel){AdvanceReplay();return;}if(previewPivot)previewPivot.Rotate(Vector3.up,22f*Time.unscaledDeltaTime,Space.World);return;','TickAtlas();TickGaragePresentation();if(replayPanel)AdvanceReplay();return;')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.15.5";','PlayerSettings.bundleVersion="0.15.6";')])
for target,source in [(core/'GarageLayout.cs','GarageLayout.cs'),(runtime/'TramGame.CanvasGarage.cs','TramGame.CanvasGarage.cs'),(tests/'GarageLayoutTests.cs','GarageLayoutTests.cs'),(root/'Tools/verify_garage.py','verify_garage.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.15.6 applied')
