#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve(); here=Path(__file__).resolve().parent
runtime=root/'Assets/TramIO/Runtime'; core=root/'Assets/TramIO/Core'; tests=root/'Assets/TramIO/Tests/Editor'
p=runtime/'TramGame.UI.cs'; s=p.read_text()
for a,b in [('else if(mapEditor)DrawMapEditor(w,h);','else if(mapEditor)DrawMapEditor(w,h);else if(atlasPanel)DrawAtlas(w,h);'),('DrawHud(w,h);','DrawModernHud(w,h);'),('"Редактор карт · PNG",secondary))OpenMapEditor();','"Карты мира и арены",secondary))OpenAtlas();'),('void OnDestroy(){CloseReplay();','void OnDestroy(){DisposeAtlas();CloseReplay();'),('safe.yMax-164*scale','safe.yMax-178*scale'),('safe.yMin+140*scale','safe.yMin+164*scale')]:
 if s.count(a)!=1:raise SystemExit('Unexpected baseline: '+a)
 s=s.replace(a,b,1)
for target in [core/'ArenaAtlas.cs',runtime/'TramGame.Atlas.cs',tests/'ArenaAtlasTests.cs']:
 if target.exists():raise SystemExit('Already exists: '+str(target))
 if not target.parent.is_dir():raise SystemExit('Missing baseline: '+str(target.parent))
for target in [core/'ArenaAtlas.cs',runtime/'TramGame.Atlas.cs',tests/'ArenaAtlasTests.cs']:target.write_bytes((here/target.name).read_bytes())
p.write_text(s)
print('0.15.0 atlas + HUD applied')
