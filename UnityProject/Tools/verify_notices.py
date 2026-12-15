"""Notice and resource provenance checks; ZIP fixtures are not real APKs."""
import io,shutil,sys,tempfile,unittest,warnings,zipfile
from pathlib import Path
root=Path(sys.argv.pop(1)).resolve()
from check_notices import audit_source,audit_archive,NOTICE_FILES
class NoticeTests(unittest.TestCase):
 def test_actual_project(self):
  self.assertEqual(audit_source(root),[])
 def archive(self,omit=None,modify=None,duplicate=False):
  f=io.BytesIO()
  with warnings.catch_warnings():
   warnings.simplefilter('ignore',UserWarning)
   with zipfile.ZipFile(f,'w') as z:
    for name in NOTICE_FILES:
     if name==omit:continue
     data=(root/'Assets/StreamingAssets/ThirdParty'/name).read_bytes()
     key='assets/ThirdParty/'+name
     z.writestr(key,b'wrong' if name==modify else data)
     if duplicate and name==NOTICE_FILES[0]:z.writestr(key,data)
  f.seek(0)
  return f
 def test_archive_notices(self):
  self.assertEqual(audit_archive(root,self.archive()),[])
  for name in NOTICE_FILES:
   self.assertTrue(audit_archive(root,self.archive(omit=name)))
   self.assertTrue(audit_archive(root,self.archive(modify=name)))
  self.assertTrue(audit_archive(root,self.archive(duplicate=True)))
 def test_modified_resource_and_unknown_asset(self):
  with tempfile.TemporaryDirectory() as d:
   p=Path(d)/'project';shutil.copytree(root,p,ignore=shutil.ignore_patterns('Library','Temp','Logs','Builds','bin','obj','.git','__pycache__'))
   (p/'Assets/TramIO/Resources/Audio/bell.wav').write_bytes(b'changed')
   self.assertTrue(any('bell.wav' in e for e in audit_source(p)))
   (p/'Assets/unknown.ttf').write_bytes(b'fixture')
   self.assertTrue(any('unknown.ttf' in e for e in audit_source(p)))
   (p/'Assets/StreamingAssets/ThirdParty/BlocklyIO-MIT.txt').write_text('changed')
   self.assertTrue(any('BlocklyIO-MIT.txt' in e for e in audit_source(p)))
if __name__=='__main__':unittest.main()
