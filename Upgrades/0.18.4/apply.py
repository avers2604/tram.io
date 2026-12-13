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
edit('Assets/TramIO/Runtime/TramGame.cs',[
 ('Vector2 touchStart; bool dragging; int touchId=-1;',''),
 ('''   if(Input.touchCount>0){for(int i=0;i<Input.touchCount;i++){var t=Input.GetTouch(i);if(t.phase==TouchPhase.Began&&touchId==-1&&CanSteer(t.position)){touchId=t.fingerId;touchStart=t.position;}if(t.fingerId!=touchId)continue;if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled){touchId=-1;continue;}v=t.position-touchStart;if(v.sqrMagnitude>100)r.dir=v.normalized;}}
   else {touchId=-1;if(Input.GetMouseButtonDown(0)&&CanSteer(Input.mousePosition)){touchStart=Input.mousePosition;dragging=true;}if(Input.GetMouseButtonUp(0))dragging=false;if(dragging){v=(Vector2)Input.mousePosition-touchStart;if(v.sqrMagnitude>100)r.dir=v.normalized;}}''','   v=ReadSteeringPointer();if(v.sqrMagnitude>0)r.dir=v.normalized;')])
edit('Assets/TramIO/Runtime/TramGame.UI.cs',[('void ResetInput(){dragging=false;touchId=-1;}','void ResetInput(){ResetSteering();}'),('void OnDestroy(){','void OnDestroy(){ResetInput();')])
edit('Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.18.3";','PlayerSettings.bundleVersion="0.18.4";')])
for target,source in [('Assets/TramIO/Core/SteeringGesture.cs','SteeringGesture.cs'),('Assets/TramIO/Runtime/TramGame.Input.cs','TramGame.Input.cs'),('Assets/TramIO/Tests/Editor/SteeringGestureTests.cs','SteeringGestureTests.cs'),('Tools/verify_input.py','verify_input.py')]:
 p=root/target
 if p.exists() or not p.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(p))
 changes[p]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.18.4 applied; legacy input retained, optional EnhancedTouch pilot separate')
