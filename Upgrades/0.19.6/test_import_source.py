import hashlib, tempfile, unittest, zipfile
from pathlib import Path
from import_source import prepare, tree_hash, ARCHIVE_SHA, PROJECT_TREE

class ImportTests(unittest.TestCase):
 def fixture(self, root, files):
  p=root/'base.zip'
  with zipfile.ZipFile(p,'w') as z:
   for name,data in files.items():z.writestr('TramIO_Project/'+name,data)
  return p,hashlib.sha256(p.read_bytes()).hexdigest()
 def test_partial_tree_is_completed(self):
  with tempfile.TemporaryDirectory() as d:
   r=Path(d);a,s=self.fixture(r,{'Assets/a.cs':b'code','Tools/t.py':b'test'});dest=r/'UnityProject';(dest/'Assets').mkdir(parents=True);(dest/'Assets/a.cs').write_bytes(b'code')
   result=prepare(a,dest,archive_sha=s,expected_tree=None,expected_count=2);self.assertEqual(result['files'],2);self.assertEqual((dest/'Tools/t.py').read_bytes(),b'test')
 def test_conflict_preserves_existing_tree(self):
  with tempfile.TemporaryDirectory() as d:
   r=Path(d);a,s=self.fixture(r,{'Assets/a.cs':b'code'});dest=r/'UnityProject';(dest/'Assets').mkdir(parents=True);p=dest/'Assets/a.cs';p.write_bytes(b'other')
   with self.assertRaises(ValueError):prepare(a,dest,archive_sha=s,expected_tree=None,expected_count=1)
   self.assertEqual(p.read_bytes(),b'other')
 def test_unknown_file_rejected(self):
  with tempfile.TemporaryDirectory() as d:
   r=Path(d);a,s=self.fixture(r,{'a.cs':b'code'});dest=r/'UnityProject';dest.mkdir();(dest/'unexpected').touch()
   with self.assertRaises(ValueError):prepare(a,dest,archive_sha=s,expected_tree=None,expected_count=1)
   self.assertTrue((dest/'unexpected').exists())
 def test_archive_hash_rejected(self):
  with tempfile.TemporaryDirectory() as d:
   r=Path(d);a,s=self.fixture(r,{'a.cs':b'code'})
   with self.assertRaises(ValueError):prepare(a,r/'UnityProject',archive_sha='0'*64,expected_tree=None,expected_count=1)
   self.assertFalse((r/'UnityProject').exists())
 def test_bad_path_rejected(self):
  with tempfile.TemporaryDirectory() as d:
   r=Path(d);a,s=self.fixture(r,{'../outside':b'code'})
   with self.assertRaises(ValueError):prepare(a,r/'UnityProject',archive_sha=s,expected_tree=None,expected_count=1)
   self.assertFalse((r/'outside').exists())
 def test_real_archive(self):
  a=Path('/mnt/data/TramIO_0.18.6_recovered.zip')
  if not a.exists():self.skipTest('recovered archive not available')
  with tempfile.TemporaryDirectory() as d:
   dest=Path(d)/'UnityProject';r=prepare(a,dest);self.assertEqual(r['files'],213);self.assertEqual(tree_hash(dest),PROJECT_TREE)
if __name__=='__main__':unittest.main()
