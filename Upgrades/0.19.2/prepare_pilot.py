#!/usr/bin/env python3
"""Create exactly one experimental Unity project from a clean source tree."""
import argparse,hashlib,json,shutil,subprocess,sys,tempfile
from pathlib import Path
from pilot_guard import pilot_violations
PIN='6f1be1082f8614fc212e74be8a16f1680434da55'
PILOTS={
 'clipper':('0.18.1','install_pilot.py',()),
 'jobs':('0.18.2','install_jobs_pilot.py',('--pilot-copy',)),
 'tmp':('0.18.3','install_tmp_pilot.py',()),
 'input':('0.18.4','install_input_pilot.py',('--pilot-copy',)),
 'profiler':('0.18.5','install_profiler_pilot.py',('--pilot-copy',)),
}
REQUIRED=('Assets','Packages','ProjectSettings','Tools')
OPTIONAL=('Docs','RECONSTRUCTION.json','README.md','LICENSE','THIRD_PARTY_NOTICES.md')
def git(repo,*args):return subprocess.check_output(['git','-C',str(repo),*args],stderr=subprocess.PIPE)
def export(repo,pin,stage,target):
 if git(repo,'rev-parse',pin+'^{commit}').decode().strip()!=pin:raise ValueError('Unexpected commit')
 for entry in git(repo,'ls-tree','-r','-z',pin,'--','Upgrades/'+stage+'/').split(b'\0'):
  if not entry:continue
  meta,path=entry.split(b'\t',1);mode,kind,oid=meta.decode().split();parts=path.decode().split('/')
  if parts[:2]!=['Upgrades',stage] or len(parts)<3 or any(p in ('','.','..') or '\\' in p or ':' in p for p in parts):raise ValueError('Unexpected patch path')
  if kind!='blob' or mode not in ('100644','100755'):raise ValueError('Unexpected patch object')
  data=git(repo,'cat-file','blob',oid)
  if hashlib.sha1(('blob %d\0'%len(data)).encode()+data).hexdigest()!=oid:raise ValueError('Blob hash mismatch')
  out=target.joinpath(*parts[2:]);out.parent.mkdir(parents=True,exist_ok=True)
  with out.open('xb') as f:f.write(data)
def copy_project(source,target):
 for name in REQUIRED+OPTIONAL:
  p=source/name
  if p.is_symlink():raise ValueError('Symlink: '+str(p))
  if not p.exists():
   if name in REQUIRED:raise ValueError('Missing source directory: '+name)
   continue
  if name in REQUIRED and not p.is_dir():raise ValueError('Expected directory: '+name)
  if p.is_dir():
   for child in p.rglob('*'):
    if child.is_symlink():raise ValueError('Symlink: '+str(child))
   shutil.copytree(p,target/name,ignore=shutil.ignore_patterns('__pycache__','*.pyc'))
  else:shutil.copy2(p,target/name)
def prepare(source,repo,out,name,*,pin=PIN):
 source,repo,out=Path(source).resolve(),Path(repo).resolve(),Path(out).absolute()
 if name not in PILOTS:raise ValueError('Unknown pilot')
 if out.exists() or out.is_symlink():raise FileExistsError('Refusing to overwrite '+str(out))
 if not out.parent.is_dir() or out.parent.resolve().is_relative_to(source):raise ValueError('Destination must be outside source, in an existing parent directory')
 if pilot_violations(source):raise ValueError('Source already contains a pilot')
 if 'bundleVersion="0.18.6"' not in (source/'Assets/TramIO/Editor/Setup.cs').read_text():raise ValueError('Expected reconstructed 0.18.6 source')
 if not (source/'Tools/pilot_guard.py').is_file():raise ValueError('Apply 0.19.2 release guard first')
 stage,script,extra=PILOTS[name]
 with tempfile.TemporaryDirectory(prefix='.tramio-pilot-',dir=out.parent) as tmp:
  work=Path(tmp);project=work/'project';patch=work/'patch';project.mkdir();patch.mkdir()
  copy_project(source,project);export(repo,pin,stage,patch)
  if not (patch/script).is_file():raise ValueError('Missing pinned installer')
  result=subprocess.run([sys.executable,str(patch/script),str(project),*extra],cwd=project,capture_output=True,text=True,timeout=120)
  if result.returncode:raise RuntimeError('Installer failed:\n'+result.stderr+'\n'+result.stdout)
  marker={'pilot':name,'source_commit':pin,'status':'configured_not_validated','unity_compiled':False,'android_tested':False}
  (project/'TRAMIO_PILOT.json').write_text(json.dumps(marker,indent=2)+'\n')
  if out.exists() or out.is_symlink():raise FileExistsError('Destination appeared during preparation')
  project.rename(out)
 print('Pilot configured (not validated): '+str(out),flush=True)
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('source',type=Path);p.add_argument('patch_repository',type=Path);p.add_argument('destination',type=Path);p.add_argument('pilot',choices=PILOTS);a=p.parse_args()
 try:prepare(a.source,a.patch_repository,a.destination,a.pilot)
 except (OSError,ValueError,RuntimeError,subprocess.SubprocessError) as e:print('Pilot preparation failed: '+str(e),file=sys.stderr);return 1
 return 0
if __name__=='__main__':raise SystemExit(main())
