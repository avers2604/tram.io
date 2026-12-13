#!/usr/bin/env python3
"""Install the optional match input adapter in an isolated Unity project copy."""
from pathlib import Path
import argparse,json
p=argparse.ArgumentParser();p.add_argument('project',type=Path);p.add_argument('--pilot-copy',action='store_true',required=True);a=p.parse_args();root=a.project.resolve();here=Path(__file__).resolve().parent
runtime=root/'Assets/TramIO/Runtime';manifest=root/'Packages/manifest.json';assembly=runtime/'TramIO.Runtime.asmdef';dest=runtime/'TramGame.EnhancedInputPilot.cs';backup=root/'Packages/manifest.before-input-pilot.json';asmbackup=runtime/'TramIO.Runtime.asmdef.before-input-pilot.txt'
if not (runtime/'TramGame.Input.cs').is_file():raise SystemExit('Apply 0.18.4 first')
if any(x.exists() for x in (dest,backup,asmbackup)):raise SystemExit('Pilot or backup already exists')
old=manifest.read_bytes();oldasm=assembly.read_bytes();m=json.loads(old);asm=json.loads(oldasm)
if 'com.unity.inputsystem' in m['dependencies'] or 'Unity.InputSystem' in asm['references']:raise SystemExit('Existing Input System; review manually')
source=(here/'TramGame.EnhancedInputPilot.cs').read_bytes();m['dependencies']['com.unity.inputsystem']='1.17.0';asm['references'].append('Unity.InputSystem')
backup.write_bytes(old);asmbackup.write_bytes(oldasm);dest.write_bytes(source);manifest.write_text(json.dumps(m,indent=2)+'\n');assembly.write_text(json.dumps(asm,indent=2)+'\n')
print('Pilot configured. Resolve packages in Unity, set Active Input Handling to Both, restart Editor. Do not select New only: menus still use legacy input. Release audit rejects this experimental manifest.')
