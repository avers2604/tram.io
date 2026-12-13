#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
runtime=root/'Assets/TramIO/Runtime';core=root/'Assets/TramIO/Core';tests=root/'Assets/TramIO/Tests/Editor'
p=runtime/'TramGame.Atlas.cs';s=p.read_text()
for a,b in [('void OpenAtlas(){RestoreAtlasRegion();','void OpenAtlas(){atlasCountryDirty=true;RestoreAtlasRegion();'),('if(atlasWorld)return;atlasWorld=ReliefAtlas(ArenaAtlas.LandMask());','RefreshCountryAtlas();')]:
 if s.count(a)!=1:raise SystemExit('Unexpected 0.15.2 baseline: '+a)
 s=s.replace(a,b,1)
files={core/'AtlasCountries.cs':here/'AtlasCountries.cs',runtime/'TramGame.AtlasCountries.cs':here/'TramGame.AtlasCountries.cs',tests/'AtlasCountriesTests.cs':here/'AtlasCountriesTests.cs',root/'Tools/verify_countries.py':here/'verify_countries.py'}
for target,source in files.items():
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflicting or missing baseline: '+str(target))
for target,source in files.items():target.write_bytes(source.read_bytes())
p.write_text(s)
print('0.15.3 applied')
