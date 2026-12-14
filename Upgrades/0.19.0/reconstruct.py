#!/usr/bin/env python3
"""Rebuild the source tree from the original archive and pinned patch objects."""
import argparse,hashlib,json,shutil,stat,subprocess,sys,tempfile,zipfile
from pathlib import Path,PurePosixPath

PIN='ced812200ab0d98f107c43285be2df2c44a8080c'
BASE_SHA='906195e59fafdca588308e59814be2fb93111814c7427daa14e89e084f13957f'
STAGES=('0.13.0','0.13.1','0.14.0','0.15.0','0.15.1','0.15.2','0.15.3','0.15.4','0.15.5','0.15.6','0.15.7','0.15.8','0.15.9','0.16.0','0.16.1','0.16.2','0.16.3','0.16.4','0.17.0','0.17.1','0.17.2','0.17.3','0.17.4','0.17.5','0.18.0','0.18.1','0.18.2','0.18.3','0.18.3-ui-polish','0.18.4','0.18.5','0.18.6')
SETUP=Path('Assets/TramIO/Editor/Setup.cs')

def sha256(path):
    with path.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()

def safe_parts(name):
    parts=name.rstrip('/').split('/')
    if not parts or any(not p or p in ('.','..') or '\\' in p or ':' in p or '\0' in p for p in parts):
        raise ValueError('Unsafe path: '+name)
    return parts

def extract_base(archive,target,expected):
    if sha256(archive)!=expected:raise ValueError('Base archive SHA-256 mismatch; use the original 0.12.0 archive')
    seen=set()
    with zipfile.ZipFile(archive) as z:
        for entry in z.infolist():
            parts=safe_parts(entry.filename)
            if parts[0]!='TramIO_0.12':raise ValueError('Unexpected archive root')
            if stat.S_ISLNK(entry.external_attr>>16):raise ValueError('Symlink in archive')
            relative=parts[1:]
            if not relative:continue
            if '__pycache__' in relative or relative[-1].endswith('.pyc'):continue
            key='/'.join(relative).casefold()
            if key in seen:raise ValueError('Duplicate archive entry: '+entry.filename)
            seen.add(key);out=target.joinpath(*relative)
            if entry.is_dir():out.mkdir(parents=True,exist_ok=True);continue
            out.parent.mkdir(parents=True,exist_ok=True)
            with z.open(entry) as src,out.open('xb') as dst:shutil.copyfileobj(src,dst)
    if 'bundleVersion="0.12.0"' not in (target/SETUP).read_text():raise ValueError('Unexpected base version')
    for name in ('Packages/manifest.json','ProjectSettings/ProjectVersion.txt'):
        if not (target/name).is_file():raise ValueError('Incomplete base: '+name)

def git(repo,*args):
    return subprocess.check_output(['git','-C',str(repo),*args],stderr=subprocess.PIPE)

def export_patches(repo,target,pin,stages):
    if git(repo,'rev-parse',pin+'^{commit}').decode().strip()!=pin:raise ValueError('Unexpected commit')
    listing=git(repo,'ls-tree','-r','-z',pin,'--','Upgrades')
    for item in listing.split(b'\0'):
        if not item:continue
        meta,rawpath=item.split(b'\t',1);mode,kind,oid=meta.decode().split();parts=safe_parts(rawpath.decode())
        if len(parts)<3 or parts[0]!='Upgrades' or parts[1] not in stages:continue
        if mode not in ('100644','100755') or kind!='blob':raise ValueError('Unsupported patch object')
        # Read immutable blobs, not the current working tree or local modifications.
        data=git(repo,'cat-file','blob',oid)
        digest=hashlib.sha1(('blob %d\0'%len(data)).encode()+data).hexdigest()
        if digest!=oid:raise ValueError('Patch hash mismatch: '+rawpath.decode())
        out=target.joinpath(*parts[1:]);out.parent.mkdir(parents=True,exist_ok=True)
        with out.open('xb') as f:f.write(data)
    for stage in stages:
        if not (target/stage/'apply.py').is_file():raise ValueError('Missing apply.py: '+stage)

def restore(archive,repo,out,*,pin=PIN,base_sha=BASE_SHA,through=STAGES[-1]):
    archive,repo,out=Path(archive).resolve(),Path(repo).resolve(),Path(out).absolute()
    if out.exists() or out.is_symlink():raise FileExistsError('Refusing to overwrite '+str(out))
    if not out.parent.is_dir():raise ValueError('Output parent must exist')
    if through not in STAGES:raise ValueError('Unknown stage: '+through)
    stages=STAGES[:STAGES.index(through)+1]
    with tempfile.TemporaryDirectory(prefix='.tramio-restore-',dir=out.parent) as tmp:
        work=Path(tmp);project=work/'project';patches=work/'patches';project.mkdir();patches.mkdir()
        extract_base(archive,project,base_sha);export_patches(repo,patches,pin,stages)
        for stage in stages:
            print('Applying '+stage,flush=True)
            result=subprocess.run([sys.executable,str(patches/stage/'apply.py'),str(project)],cwd=project,capture_output=True,text=True,timeout=120)
            if result.stdout:print(result.stdout.rstrip(),flush=True)
            if result.returncode:raise RuntimeError('Patch '+stage+' failed:\n'+result.stderr)
        if through==STAGES[-1] and 'bundleVersion="0.18.6"' not in (project/SETUP).read_text():raise RuntimeError('Final version mismatch')
        report={'source_commit':pin,'base_sha256':base_sha,'stages':list(stages),'unity_compiled':False,'status':'source_only'}
        (project/'RECONSTRUCTION.json').write_text(json.dumps(report,indent=2)+'\n')
        if out.exists() or out.is_symlink():raise FileExistsError('Output appeared during reconstruction')
        project.rename(out)
    print('Source tree reconstructed: '+str(out),flush=True)

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('base_archive',type=Path);p.add_argument('patch_repository',type=Path);p.add_argument('destination',type=Path);p.add_argument('--through',choices=STAGES,default=STAGES[-1]);a=p.parse_args()
    try:restore(a.base_archive,a.patch_repository,a.destination,through=a.through)
    except (OSError,ValueError,RuntimeError,zipfile.BadZipFile,subprocess.SubprocessError) as e:
        print('Reconstruction failed: '+str(e),file=sys.stderr);return 1
    return 0
if __name__=='__main__':raise SystemExit(main())
