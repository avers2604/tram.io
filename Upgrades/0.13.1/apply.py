#!/usr/bin/env python3
"""Apply to a Unity tree with upgrade 0.13.0 already installed."""
from pathlib import Path
import sys
root = Path(sys.argv[1]).resolve()
here = Path(__file__).resolve().parent
runtime = root / 'Assets/TramIO/Runtime/TramGame.cs'
core = root / 'Assets/TramIO/Core'
tests = root / 'Assets/TramIO/Tests/Editor'
old = 'planner.TryAttack(board,r.id,r.x,r.y,profile.Awareness,out int ax,out int ay)'
new = 'BotIntercept.TryChoose(board,r.id,r.pos.x,r.pos.y,profile.Awareness,RiderSpeed(r),Speed*RiderBoost.MaxMultiplier,rivalMotion,out int ax,out int ay)'
s = runtime.read_text()
if s.count(old) != 1 or not (core/'BotThreat.cs').is_file() or 'CaptureRivalMotion();' not in s or not tests.is_dir():
    raise SystemExit('Expected clean 0.13.0 baseline')
if (core/'BotIntercept.cs').exists() or (tests/'BotInterceptTests.cs').exists():
    raise SystemExit('Upgrade already present or conflicting files')
(core/'BotIntercept.cs').write_bytes((here/'BotIntercept.cs').read_bytes())
(tests/'BotInterceptTests.cs').write_bytes((here/'BotInterceptTests.cs').read_bytes())
runtime.write_text(s.replace(old,new,1))
print('0.13.1 tactical intercept installed')
