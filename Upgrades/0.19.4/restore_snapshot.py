#!/usr/bin/env python3
"""Restore Tram.io from the original base ZIP and a pinned GitHub source snapshot."""
import argparse,hashlib,json,shutil,stat,subprocess,sys,tempfile,zipfile
from pathlib import Path

PIN='7a044ad56b003681e91ea0e20bba6a0098b5d333'
TREE='141e1db5b34ebd72a869547c3244d3acbbe08988'
BASE_SHA='906195e59fafdca588308e59814be2fb93111814c7427daa14e89e084f13957f'
STAGES=('0.13.0','0.13.1','0.14.0','0.15.0','0.15.1','0.15.2','0.15.3','0.15.4','0.15.5','0.15.6','0.15.7','0.15.8','0.15.9','0.16.0','0.16.1','0.16.2','0.16.3','0.16.4','0.17.0','0.17.1','0.17.2','0.17.3','0.17.4','0.17.5','0.18.0','0.18.1','0.18.2','0.18.3','0.18.3-ui-polish','0.18.4','0.18.5','0.18.6','0.19.1','0.19.2','0.19.3')
SETUP=Path('Assets/TramIO/Editor/Setup.cs')
LIMIT=64*1024*1024

def digest(kind,data):
 return hashlib.sha1(kind+b' '+str(len(data)).encode()+b'\0'+data).digest()

def hash_tree(root):
 # The pinned tree contains only ordinary non-executable files (mode 100644).
 entries=[]
 for p in root.iterdir():
  if p.is_symlink():raise ValueError('Symlink: '+str(p))
  name=p.name.encode('utf-8')
  if p.is_dir():
   if not any(p.iterdir()):continue
   entries.append((name+b'/',b'40000 '+name+b'\0'+bytes.fromhex(hash_tree(p))))
  elif p.is_file():entries.append((name,b'100644 '+name+b'\0'+digest(b'blob',p.read_bytes())))
  else:raise ValueError('Unsupported file: '+str(p))
 return digest(b'tree',b''.join(value for _,value in sorted(entries))).hex()

def parts(name):
 p=name.rstrip('/').split('/')
 if any(not x or x in ('.','..') or '\\' in x or ':' in x or '\0' in x for x in p):raise ValueError('Unsafe archive path: '+name)
 return p

def extract(archive,target,subtree=None):
 seen=set();total=0;root_name=None
 with zipfile.ZipFile(archive) as z:
  for info in z.infolist():
   p=parts(info.filename)
   if root_name is None:root_name=p[0]
   if p[0]!=root_name:raise ValueError('Archive must have one root')
   if stat.S_ISLNK(info.external_attr>>16):raise ValueError('Symlink in archive')
   if subtree:
    if len(p)<2 or p[1]!=subtree:continue
    relative=p[2:]
   else:
    if p[0]!='TramIO_0.12':raise ValueError('Unexpected base root')
    relative=p[1:]
    if '__pycache__' in relative or (relative and relative[-1].endswith('.pyc')):continue
   if not relative:continue
   key='/'.join(relative).casefold()
   if key in seen:raise ValueError('Duplicate archive entry: '+info.filename)
   seen.add(key);out=target.joinpath(*relative)
   if info.is_dir():out.mkdir(parents=True,exist_ok=True);continue
   total+=info.file_size
   if total>LIMIT:raise ValueError('Archive exceeds extraction limit')
   out.parent.mkdir(parents=True,exist_ok=True)
   with z.open(info) as src,out.open('xb') as dst:shutil.copyfileobj(src,dst)

def extract_verified(archive,target,tree=TREE):
 extract(archive,target,'Upgrades')
 actual=hash_tree(target)
 if actual!=tree:raise ValueError('Upgrades tree mismatch: '+actual+'; expected '+tree)
 for stage in STAGES:
  if not (target/stage/'apply.py').is_file():raise ValueError('Missing patch: '+stage)


def restore(base,snapshot,out,*,tree=TREE,base_sha=BASE_SHA):
 base,snapshot,out=Path(base).resolve(),Path(snapshot).resolve(),Path(out).absolute()
 if out.exists() or out.is_symlink():raise FileExistsError('Refusing to overwrite '+str(out))
 if not out.parent.is_dir():raise ValueError('Destination parent must exist')
 with base.open('rb') as f:actual=hashlib.file_digest(f,'sha256').hexdigest()
 if actual!=base_sha:raise ValueError('Original base SHA-256 mismatch')
 with tempfile.TemporaryDirectory(prefix='.tramio-snapshot-',dir=out.parent) as tmp:
  work=Path(tmp);project=work/'project';patches=work/'patches';project.mkdir();patches.mkdir()
  extract_verified(snapshot,patches,tree)
  extract(base,project)
  if 'bundleVersion="0.12.0"' not in (project/SETUP).read_text():raise ValueError('Expected base version 0.12.0')
  for name in ('Packages/manifest.json','ProjectSettings/ProjectVersion.txt'):
   if not (project/name).is_file():raise ValueError('Incomplete base: '+name)
  for stage in STAGES:
   print('Applying '+stage,flush=True)
   result=subprocess.run([sys.executable,str(patches/stage/'apply.py'),str(project)],cwd=project,capture_output=True,text=True,timeout=120)
   if result.stdout:print(result.stdout.rstrip(),flush=True)
   if result.returncode:raise RuntimeError('Patch '+stage+' failed:\n'+result.stderr)
  if 'bundleVersion="0.18.6"' not in (project/SETUP).read_text():raise RuntimeError('Final app version mismatch')
  report={'source_commit':PIN if tree==TREE else None,'upgrades_tree':tree,'base_sha256':base_sha,'stages':list(STAGES),'status':'source_only','unity_compiled':False,'android_tested':False}
  (project/'RECONSTRUCTION.json').write_text(json.dumps(report,indent=2)+'\n')
  if out.exists() or out.is_symlink():raise FileExistsError('Destination appeared during restoration')
  project.rename(out)
 print('Source tree restored: '+str(out),flush=True)

def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('base',type=Path);p.add_argument('snapshot',type=Path);p.add_argument('destination',type=Path);a=p.parse_args()
 try:restore(a.base,a.snapshot,a.destination)
 except (OSError,ValueError,RuntimeError,zipfile.BadZipFile,subprocess.SubprocessError) as e:print('Restore failed: '+str(e),file=sys.stderr);return 1
 return 0
if __name__=='__main__':raise SystemExit(main())
