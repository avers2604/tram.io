#!/usr/bin/env python3
"""Static dependency policy; strict mode also requires editor floor and resolved lock."""
import argparse,json,re
from pathlib import Path
from pilot_guard import pilot_violations
BASELINE={'com.unity.test-framework':'1.4.5','com.unity.modules.imgui':'1.0.0','com.unity.modules.physics':'1.0.0','com.unity.render-pipelines.universal':'17.0.4','com.unity.modules.audio':'1.0.0','com.unity.modules.imageconversion':'1.0.0','com.unity.ugui':'2.0.0'}
BLOCKED=re.compile(r'(^|[.\-])(ads|advertising|analytics|telemetry|services|remote-config|purchasing|authentication|mediation|multiplayer)([.\-]|$)',re.I)
VERSION=re.compile(r'^\d+\.\d+\.\d+$')
def stable_version(value):return isinstance(value,str) and VERSION.fullmatch(value) is not None
def audit(manifest,lock,editor):
 errors=[];warnings=[];deps=manifest['dependencies']
 if deps!=BASELINE:errors.append('Direct dependencies differ from approved baseline; review policy first')
 if manifest.get('scopedRegistries'):errors.append('Unapproved scoped registry')
 for name,version in deps.items():
  if BLOCKED.search(name) or not stable_version(version):errors.append('Blocked or unpinned dependency: '+name)
 if editor!='6000.0.87f1':warnings.append('Editor must be reviewed Unity 6000.0.87f1')
 if lock is None:warnings.append('No resolved packages-lock.json; transitive dependencies unverified')
 else:
  if not isinstance(lock,dict) or not isinstance(lock.get('dependencies'),dict):
   errors.append('Malformed package lock');return errors,warnings
  resolved=lock['dependencies']
  if any(not isinstance(entry,dict) for entry in resolved.values()):
   errors.append('Malformed resolved package entry');return errors,warnings
  for name,version in deps.items():
   entry=resolved.get(name,{})
   if entry.get('version')!=version or entry.get('depth')!=0:errors.append('Missing or mismatched direct lock entry: '+name)
  for name,entry in resolved.items():
   if BLOCKED.search(name) or not name.startswith('com.unity.') or entry.get('source') not in ('registry','builtin') or not stable_version(entry.get('version')):errors.append('Unreviewed resolved dependency: '+name)
   depth=entry.get('depth')
   if type(depth) is not int or depth<0 or ((depth==0)!=(name in deps)):errors.append('Invalid lock depth: '+name)
   url=entry.get('url','https://packages.unity.com')
   if entry.get('source')=='registry' and (not isinstance(url,str) or url.rstrip('/')!='https://packages.unity.com'):errors.append('Unreviewed registry: '+name)
   children=entry.get('dependencies')
   if not isinstance(children,dict):errors.append('Malformed dependency edges: '+name);continue
   for child,minimum in children.items():
    if child not in resolved:errors.append('Missing transitive lock entry: '+child);continue
    actual=resolved[child].get('version')
    if not stable_version(minimum) or not stable_version(actual):errors.append('Invalid dependency version: '+name+' -> '+child);continue
    if tuple(map(int,actual.split('.')))<tuple(map(int,minimum.split('.'))):errors.append('Unsatisfied dependency minimum: '+name+' -> '+child)
  reachable=set();pending=list(deps)
  while pending:
   name=pending.pop()
   if name in reachable or name not in resolved:continue
   reachable.add(name);children=resolved[name].get('dependencies')
   if isinstance(children,dict):pending.extend(children)
  for name in sorted(set(resolved)-reachable):errors.append('Unreachable lock entry: '+name)
 return errors,warnings
def main():
 p=argparse.ArgumentParser();p.add_argument('project',type=Path);p.add_argument('--strict',action='store_true');a=p.parse_args();r=a.project
 manifest=json.loads((r/'Packages/manifest.json').read_text());lockpath=r/'Packages/packages-lock.json';lock=json.loads(lockpath.read_text()) if lockpath.exists() else None
 editor=(r/'ProjectSettings/ProjectVersion.txt').read_text().splitlines()[0].split(':',1)[1].strip()
 errors,warnings=audit(manifest,lock,editor)
 errors.extend(pilot_violations(r))
 print('Editor:',editor,'| direct:',len(manifest['dependencies']),'| resolved:',len(lock['dependencies']) if isinstance(lock,dict) and isinstance(lock.get('dependencies'),dict) else 'unknown')
 for e in errors:print('ERROR:',e)
 for w in warnings:print('WARNING:',w)
 return int(bool(errors or (a.strict and warnings)))
if __name__=='__main__':raise SystemExit(main())
