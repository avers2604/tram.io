#!/usr/bin/env python3
"""Optional editor-only TMP pilot; no changes to package manifest or font downloads."""
from pathlib import Path
import json,sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
if not (root/'Assets/TramIO/Core/UiMeterMotion.cs').is_file():raise SystemExit('Apply 0.18.3 first')
if json.loads((root/'Packages/manifest.json').read_text())['dependencies'].get('com.unity.ugui')!='2.0.0':raise SystemExit('Expected Unity UI 2.0.0; review other versions first')
dest=root/'Assets/TramIO/TypographyPilot/Editor'
if dest.exists():raise SystemExit('Pilot exists; refusing overwrite')
source=(here/'TypographyPilot.cs').read_bytes();dest.mkdir(parents=True)
(dest/'TypographyPilot.cs').write_bytes(source)
(dest/'TramIO.TypographyPilot.asmdef').write_text(json.dumps({'name':'TramIO.TypographyPilot','references':['TramIO.Core','Unity.TextMeshPro','UnityEngine.UI'],'includePlatforms':['Editor']},indent=2)+'\n')
print('Import TMP Essential Resources in Unity; select a TMP font asset and run the typography menu.')
