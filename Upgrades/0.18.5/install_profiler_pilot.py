#!/usr/bin/env python3
"""Configure profiling packages only in a disposable Unity project copy."""
from pathlib import Path
import argparse,json
p=argparse.ArgumentParser();p.add_argument('project',type=Path);p.add_argument('--pilot-copy',action='store_true',required=True);a=p.parse_args();root=a.project.resolve()
if not (root/'Assets/TramIO/Core/ProfileHistory.cs').is_file():raise SystemExit('Apply 0.18.5 first')
manifest=root/'Packages/manifest.json';backup=root/'Packages/manifest.before-profiler-pilot.json'
if backup.exists():raise SystemExit('Pilot backup already exists')
old=manifest.read_bytes();data=json.loads(old);deps=data['dependencies'];versions={'com.unity.memoryprofiler':'1.1.9','com.unity.performance.profile-analyzer':'1.2.4','com.unity.mobile.android-logcat':'1.4.6','com.unity.test-framework.performance':'3.2.0'}
if any(k in deps for k in versions):raise SystemExit('Existing profiler package; review manually')
deps.update(versions);backup.write_bytes(old);manifest.write_text(json.dumps(data,indent=2)+'\n')
print('Profiling copy configured; resolve packages in Unity. Enable Frame Timing Stats only in this test copy, or use Development Player. Release audit remains unchanged.')
