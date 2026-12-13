#!/usr/bin/env python3
"""Apply the 0.13 bot upgrade to the original Tram.io 0.12.0 tree."""
from pathlib import Path
import sys
root = Path(sys.argv[1]).resolve()
here = Path(__file__).resolve().parent
core = root / 'Assets/TramIO/Core'
runtime = root / 'Assets/TramIO/Runtime/TramGame.cs'
steering = core / 'CloneBotSteering.cs'

def replace_once(text, old, new):
    if text.count(old) != 1:
        raise SystemExit('Unexpected baseline: ' + old[:100])
    return text.replace(old, new, 1)

s = steering.read_text()
s = replace_once(s, 'bool returning,double aggression){', 'bool returning,double aggression,BotThreat threat=default(BotThreat)){')
s = replace_once(s, 'if(b.Owner(cx,cy)==self)score+=(returning?3.5:-.35)*weight;', 'if(b.Owner(cx,cy)==self)score+=(returning?3.5:-.35)*weight;\n     else score-=8*weight*threat.PenaltyAt(cx+.5,cy+.5,distance);')
r = runtime.read_text()
r = replace_once(r, '    foreach(var r in riders)if(r.alive&&(r.id!=1||Observer))Bot(r);', '    CaptureRivalMotion();\n    foreach(var r in riders)if(r.alive&&(r.id!=1||Observer))Bot(r);')
r = replace_once(r, '  void Bot(Rider r){', '''  readonly RivalMotion[] rivalMotion=new RivalMotion[6];
  float RiderSpeed(Rider r)=>Speed*(r.id==1&&!Observer?1:MatchRules.BotSpeed)*r.boost.Multiplier(simulationTime);
  void CaptureRivalMotion(){
   System.Array.Clear(rivalMotion,0,rivalMotion.Length);
   foreach(var r in riders)if(r.alive){float speed=RiderSpeed(r);rivalMotion[r.id-1]=new RivalMotion(r.id,r.pos.x,r.pos.y,r.dir.x*speed,r.dir.y*speed);}
  }
  void Bot(Rider r){''')
r = replace_once(r, '   bool outside=board.Owner(r.x,r.y)!=r.id;', '   bool outside=board.Owner(r.x,r.y)!=r.id;\n   var threat=new BotThreat(r.id,r.pos.x,r.pos.y,profile.Awareness,RiderSpeed(r),rivalMotion);')
r = replace_once(r, 'if(outside&&(r.phase>=2||Vector2.Distance(r.pos,r.home)>profile.MaxExcursion||simulationTime>r.until)){', 'if(outside&&(r.phase>=2||Vector2.Distance(r.pos,r.home)>profile.MaxExcursion||simulationTime>r.until||threat.TrailThreatened(board))){')
r = replace_once(r, 'oldAngle,desiredAngle,r.phase==2,profile.Aggression);', 'oldAngle,desiredAngle,r.phase==2,profile.Aggression,threat);')
r = replace_once(r, 'r.pos+r.dir*Speed*dt*(r.id==1&&!Observer?1:MatchRules.BotSpeed)*r.boost.Multiplier(simulationTime)', 'r.pos+r.dir*RiderSpeed(r)*dt')
# Validate all edit anchors before writing either existing source file.
steering.write_text(s)
runtime.write_text(r)
(core/'BotThreat.cs').write_bytes((here/'BotThreat.cs').read_bytes())
(root/'Assets/TramIO/Tests/Editor/BotThreatTests.cs').write_bytes((here/'BotThreatTests.cs').read_bytes())
print('0.13 bot upgrade applied')
