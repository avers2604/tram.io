import hashlib,json,subprocess,tempfile,unittest,zipfile
from pathlib import Path
from restore_snapshot import extract_verified,restore,STAGES,BASE_SHA,hash_tree

class SnapshotTests(unittest.TestCase):
 def setUp(self):
  self.tmp=tempfile.TemporaryDirectory();self.addCleanup(self.tmp.cleanup);self.root=Path(self.tmp.name)
  self.source=self.root/'source';self.source.mkdir()
  for stage in STAGES:
   p=self.source/stage;p.mkdir();s=f'from pathlib import Path\nimport sys\nr=Path(sys.argv[1])\np=r/"order.txt"\np.write_text((p.read_text() if p.exists() else "")+{stage!r}+"\\n")\n'
   if stage=='0.18.6':s+='(r/"Assets/TramIO/Editor/Setup.cs").write_text(\'PlayerSettings.bundleVersion="0.18.6";\')\n'
   (p/'apply.py').write_text(s)
  self.pin=hash_tree(self.source)
  self.archive=self.root/'patches.zip';self.make_zip()
  self.base=self.root/'base.zip'
  with zipfile.ZipFile(self.base,'w') as z:
   z.writestr('TramIO_0.12/Assets/TramIO/Editor/Setup.cs','PlayerSettings.bundleVersion="0.12.0";')
   z.writestr('TramIO_0.12/Packages/manifest.json','{"dependencies":{}}')
   z.writestr('TramIO_0.12/ProjectSettings/ProjectVersion.txt','m_EditorVersion: 6000.0.23f1\n')
  self.base_hash=hashlib.sha256(self.base.read_bytes()).hexdigest()
 def make_zip(self,extra=()):
  with zipfile.ZipFile(self.archive,'w') as z:
   for p in self.source.rglob('*'):
    if p.is_file():z.write(p,'tram.io-commit/Upgrades/'+p.relative_to(self.source).as_posix())
   for name,data in extra:z.writestr(name,data)
 def test_hash_matches_git(self):
  subprocess.run(['git','init','-q',str(self.source)],check=True);subprocess.run(['git','-C',str(self.source),'add','.'],check=True)
  expected=subprocess.check_output(['git','-C',str(self.source),'write-tree']).decode().strip()
  self.assertEqual(self.pin,expected)
 def test_complete_order(self):
  out=self.root/'result';restore(self.base,self.archive,out,tree=self.pin,base_sha=self.base_hash)
  self.assertEqual((out/'order.txt').read_text().splitlines(),list(STAGES));r=json.loads((out/'RECONSTRUCTION.json').read_text());self.assertEqual(len(r['stages']),35);self.assertFalse(r['unity_compiled'])
 def test_tampering_rejected(self):
  (self.source/STAGES[-1]/'apply.py').write_text('raise SystemExit("tampered")');self.make_zip();out=self.root/'result'
  with self.assertRaises(ValueError):restore(self.base,self.archive,out,tree=self.pin,base_sha=self.base_hash)
  self.assertFalse(out.exists())
 def test_failure_leaves_previous_files(self):
  (self.source/STAGES[2]/'apply.py').write_text('raise SystemExit("fixture failure")');self.make_zip();out=self.root/'result'
  with self.assertRaises(RuntimeError):restore(self.base,self.archive,out,tree=hash_tree(self.source),base_sha=self.base_hash)
  self.assertFalse(out.exists());self.assertEqual(hashlib.sha256(self.base.read_bytes()).hexdigest(),self.base_hash)
 def test_unsafe_path(self):
  self.make_zip([('tram.io-commit/Upgrades/../escape','bad')]);out=self.root/'extract';out.mkdir()
  with self.assertRaises(ValueError):extract_verified(self.archive,out,self.pin)
 def test_refuse_existing_destination(self):
  out=self.root/'result';out.mkdir();(out/'keep').write_text('safe')
  with self.assertRaises(FileExistsError):restore(self.base,self.archive,out,tree=self.pin,base_sha=self.base_hash)
  self.assertEqual((out/'keep').read_text(),'safe')
 def test_real_base_sha(self):
  real=Path('/mnt/data/TramIO_Unity_0.12.0.zip')
  if not real.is_file():self.skipTest('Original archive unavailable')
  self.assertEqual(hashlib.sha256(real.read_bytes()).hexdigest(),BASE_SHA)
if __name__=='__main__':unittest.main()
