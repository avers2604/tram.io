#!/usr/bin/env python3
"""Import the verified recovered tree, without running Unity or pushing Git."""
import argparse, hashlib, json, shutil, stat, tempfile, zipfile
from pathlib import Path
ARCHIVE_SHA='d47bc8973ceefe0dc634a6598024368666905c140bae9c780ec886ca48d6fc59'
PROJECT_TREE='7a55b653a6f613b2e47f8b63106a0400b2212d2c'
COUNT=213

def digest(kind,data):
 return hashlib.sha1(kind+b' '+str(len(data)).encode()+b'\0'+data).digest()
def tree_hash(root):
 entries=[]
 for p in root.iterdir():
  if p.is_symlink():raise ValueError('Symlink: '+str(p))
  name=p.name.encode('utf-8')
  if p.is_dir():entries.append((name+b'/',b'40000 '+name+b'\0'+bytes.fromhex(tree_hash(p))))
  elif p.is_file():entries.append((name,b'100644 '+name+b'\0'+digest(b'blob',p.read_bytes())))
  else:raise ValueError('Unsupported entry: '+str(p))
 return digest(b'tree',b''.join(v for _,v in sorted(entries))).hex()
def compare_subset(dest,full):
 if dest.is_symlink() or not dest.is_dir():raise ValueError('Invalid destination')
 for p in dest.rglob('*'):
  q=full/p.relative_to(dest)
  if p.is_symlink():raise ValueError('Destination symlink: '+str(p))
  if p.is_dir():
   if not q.is_dir():raise ValueError('Unexpected directory: '+str(p))
  elif not p.is_file() or not q.is_file() or p.read_bytes()!=q.read_bytes():raise ValueError('Destination conflict: '+str(p))
def prepare(archive,dest,*,archive_sha=ARCHIVE_SHA,expected_tree=PROJECT_TREE,expected_count=COUNT):
 archive=Path(archive);dest=Path(dest).absolute()
 if hashlib.sha256(archive.read_bytes()).hexdigest()!=archive_sha:raise ValueError('Recovered archive SHA-256 mismatch')
 if not dest.parent.is_dir():raise ValueError('Destination parent missing')
 if dest.is_symlink():raise ValueError('Destination symlink')
 with tempfile.TemporaryDirectory(prefix='.tramio-import-',dir=dest.parent) as tmp:
  full=Path(tmp)/'full';full.mkdir();seen=set();count=total=0
  with zipfile.ZipFile(archive) as z:
   for info in z.infolist():
    p=info.filename.split('/')
    if len(p)<2 or p[0]!='TramIO_Project' or any(not x or x in ('.','..') or '\\' in x or ':' in x or '\0' in x for x in p):raise ValueError('Unsafe archive path: '+info.filename)
    if info.is_dir() or stat.S_ISLNK(info.external_attr>>16):raise ValueError('Expected regular file: '+info.filename)
    key='/'.join(p[1:]).casefold()
    if key in seen:raise ValueError('Duplicate entry: '+info.filename)
    seen.add(key);count+=1;total+=info.file_size
    if total>16*1024*1024:raise ValueError('Archive too large')
    out=full.joinpath(*p[1:]);out.parent.mkdir(parents=True,exist_ok=True)
    with z.open(info) as src,out.open('xb') as dst:shutil.copyfileobj(src,dst)
    out.chmod(0o644)
  actual=tree_hash(full)
  if count!=expected_count or (expected_tree is not None and actual!=expected_tree):raise ValueError('Recovered tree mismatch')
  if dest.exists():
   compare_subset(dest,full);backup=Path(tmp)/'previous';dest.rename(backup)
   try:full.rename(dest)
   except BaseException:backup.rename(dest);raise
  else:full.rename(dest)
 return {'files':count,'tree':actual,'unity_compiled':False,'android_tested':False}
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('archive',type=Path);p.add_argument('destination',type=Path);a=p.parse_args();print(json.dumps(prepare(a.archive,a.destination),indent=2))
if __name__=='__main__':main()
