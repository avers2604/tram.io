#!/usr/bin/env python3
"""Install the editor-only trial in a disposable copy, not the release project."""
from pathlib import Path
import argparse,json
p=argparse.ArgumentParser();p.add_argument('project',type=Path);p.add_argument('--pilot-copy',action='store_true',required=True);a=p.parse_args();root=a.project.resolve();here=Path(__file__).resolve().parent
manifest=root/'Packages/manifest.json';dest=root/'Assets/TramIO/JobsPilot/Editor'
if not (root/'Assets/TramIO/Core/TramIO.Core.asmdef').is_file():raise SystemExit('Missing Unity project')
if 'public void CopyReplayInputs(' not in (root/'Assets/TramIO/Core/Board.cs').read_text():raise SystemExit('Apply 0.18.2 first')
if dest.exists():raise SystemExit('Pilot already exists; refusing overwrite')
original=manifest.read_bytes();data=json.loads(original);deps=data['dependencies'];versions={'com.unity.burst':'1.8.30','com.unity.collections':'2.6.3'}
if any(k in deps for k in versions):raise SystemExit('Existing Burst or Collections dependency; review manually')
source=(here/'BurstPackingPilot.cs').read_bytes();backup=root/'Packages/manifest.before-jobs-pilot.json'
if backup.exists():raise SystemExit('Backup exists; refusing overwrite')
deps.update(versions);dest.mkdir(parents=True);(dest/'BurstPackingPilot.cs').write_bytes(source);(dest/'TramIO.JobsPilot.asmdef').write_text(json.dumps({'name':'TramIO.JobsPilot','references':['TramIO.Core','Unity.Burst','Unity.Collections'],'includePlatforms':['Editor']},indent=2)+'\n');backup.write_bytes(original);manifest.write_text(json.dumps(data,indent=2)+'\n')
print('Pilot configured. Open this copy in Unity to resolve packages. Release audit remains unchanged and rejects experimental dependencies.')
