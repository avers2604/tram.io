#!/usr/bin/env python3
"""Static dependency policy; strict mode also requires editor floor and resolved lock."""
import argparse,json,re
from pathlib import Path
from pilot_guard import pilot_violations
BASELINE={'com.unity.test-framework':'1.4.5','com.unity.modules.imgui':'1.0.0','com.unity.modules.physics':'1.0.0','com.unity.render-pipelines.universal':'17.0.3','com.unity.modules.audio':'1.0.0','com.unity.modules.imageconversion':'1.0.0','com.unity.ugui':'2.0.0'}
BLOCKED=re.compile(r'(^|[.\-])(ads|advertising|analytics|telemetry|services|remote-config|purchasing|authentication|mediation|multiplayer)([.\-]|$)',re.I)
VERSION=re.compile(r'^\d+\.\d+\.\d+$')
def audit(manifest,lock,editor):
 errors=[];warnings=[];deps=manifest['dependencies']
 if deps!=BASELINE:errors.append('Direct dependencies differ from approved baseline; review policy first')
 if manifest.get('scopedRegistries'):errors.append('Unapproved scoped registry')
 for name,version in deps.items():
  if BLOCKED.search(name) or not VERSION.fullmatch(version):errors.append('Blocked or unpinned dependency: '+name)
 m=re.fullmatch(r'6000\.0\.(\d+)f\d+',editor)
 if editor!='6000.0.87f1':warnings.append('Editor must be reviewed Unity 6000.0.87f1')
 if lock is None:warnings.append('No resolved packages-lock.json; transitive dependencies unverified')
 else:
  resolved=lock['dependencies']
  for name,version in deps.items():
   entry=resolved.get(name,{})
   if entry.get('version')!=version or entry.get('depth')!=0:errors.append('Missing or mismatched direct lock entry: '+name)
  for name,entry in resolved.items():
   if BLOCKED.search(name) or not name.startswith('com.unity.') or entry.get('source') not in ('registry','builtin') or not VERSION.fullmatch(entry.get('version','')):errors.append('Unreviewed resolved dependency: '+name)
   if entry.get('source')=='registry' and entry.get('url','https://packages.unity.com').rstrip('/')!='https://packages.unity.com':errors.append('Unreviewed registry: '+name)
   for child in entry.get('dependencies',{}):
    if child not in resolved:errors.append('Missing transitive lock entry: '+child)
 return errors,warnings
def main():
 p=argparse.ArgumentParser();p.add_argument('project',type=Path);p.add_argument('--strict',action='store_true');a=p.parse_args();r=a.project
 manifest=json.loads((r/'Packages/manifest.json').read_text());lockpath=r/'Packages/packages-lock.json';lock=json.loads(lockpath.read_text()) if lockpath.exists() else None
 editor=(r/'ProjectSettings/ProjectVersion.txt').read_text().splitlines()[0].split(':',1)[1].strip()
 errors,warnings=audit(manifest,lock,editor)
 errors.extend(pilot_violations(r))
 print('Editor:',editor,'| direct:',len(manifest['dependencies']),'| resolved:',len(lock['dependencies']) if lock is not None else 'unknown')
 for e in errors:print('ERROR:',e)
 for w in warnings:print('WARNING:',w)
 return int(bool(errors or (a.strict and warnings)))
if __name__=='__main__':raise SystemExit(main())
