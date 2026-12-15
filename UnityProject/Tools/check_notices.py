#!/usr/bin/env python3
"""Check known resource provenance and bundled MIT notices; not a legal clearance or complete SBOM."""
import argparse,hashlib,json,sys,zipfile
from pathlib import Path
NOTICE_FILES=('BlocklyIO-MIT.txt','BodhiProtocol-MIT.txt','NOTICE.txt')
NOTICE_DIR=Path('Assets/StreamingAssets/ThirdParty')
LICENSES={'BlocklyIO-MIT.txt':'Copyright (c) 2017 theKidOfArcrania','BodhiProtocol-MIT.txt':'Copyright (c) 2026 BodhiProtocol'}
MEDIA={'.wav','.ogg','.mp3','.flac','.aac','.aiff','.png','.jpg','.jpeg','.webp','.gif','.bmp','.tga','.psd','.svg','.ttf','.otf','.woff','.woff2','.fbx','.obj','.gltf','.glb','.blend','.dll','.so','.aar','.jar','.zip','.unitypackage','.mp4','.webm','.mov'}
def blob_sha(data):
 return hashlib.sha1(('blob %d\0'%len(data)).encode()+data).hexdigest()
def audit_source(root):
 root=Path(root);errors=[]
 for name in NOTICE_FILES:
  dest=root/NOTICE_DIR/name
  if not dest.is_file():errors.append('Missing packaged notice: '+name);continue
  if name in LICENSES:
   source=root/'ThirdParty'/name
   if not source.is_file() or source.read_bytes()!=dest.read_bytes():errors.append('Packaged notice differs from source: '+name)
   if LICENSES[name] not in dest.read_text() or 'THE SOFTWARE IS PROVIDED "AS IS"' not in dest.read_text():errors.append('Incomplete MIT notice: '+name)
  elif not all(token in dest.read_text() for token in ('BodhiProtocol','BlocklyIO','Natural Earth','public domain')):errors.append('Incomplete attribution: '+name)
 inventory=json.loads((root/'ThirdParty/asset-inventory.json').read_text())
 known=set()
 for entry in inventory['entries']:
  rel=entry['path'];path=root/rel
  if rel in known or not path.is_file() or blob_sha(path.read_bytes())!=entry['git_blob_sha1']:errors.append('Missing, duplicate or changed inventoried resource: '+rel)
  known.add(rel)
 for path in (root/'Assets').rglob('*'):
  if path.is_file() and path.suffix.lower() in MEDIA and path.relative_to(root).as_posix() not in known:errors.append('Unreviewed media or binary asset: '+path.relative_to(root).as_posix())
 return errors
def audit_archive(root,archive):
 errors=[]
 with zipfile.ZipFile(archive) as z:
  for name in NOTICE_FILES:
   key='assets/ThirdParty/'+name
   matches=[i for i in z.infolist() if i.filename==key]
   expected=(Path(root)/NOTICE_DIR/name).read_bytes()
   if len(matches)!=1 or matches[0].file_size!=len(expected) or z.read(matches[0])!=expected:errors.append('Missing, duplicate or changed APK notice: '+key)
 return errors
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('project',type=Path);p.add_argument('--apk');a=p.parse_args()
 try:
  errors=audit_source(a.project)
  if a.apk and not errors:errors.extend(audit_archive(a.project,a.apk))
 except (OSError,ValueError,KeyError,TypeError,RuntimeError,zipfile.BadZipFile) as e:
  errors=['Notice audit failed: '+str(e)]
 for error in errors:print('ERROR:',error,file=sys.stderr)
 print('Notice and inventoried resource checks:', 'FAILED' if errors else 'PASSED')
 return int(bool(errors))
if __name__=='__main__':raise SystemExit(main())
