"""Dependency policy and build-path regression checks (no Unity required)."""
from pathlib import Path
import sys,unittest
root=Path(sys.argv.pop(1));sys.path.insert(0,str(root/'Tools'))
from audit_dependencies import audit,BASELINE
class DependencyTests(unittest.TestCase):
 def test_baseline(self):
  errors,warnings=audit({'dependencies':BASELINE},None,'6000.0.23f1');self.assertFalse(errors);self.assertEqual(len(warnings),2)
 def test_unapproved_or_unpinned(self):
  for extra in [{'com.unity.ads':'4.0.0'},{'com.example.foo':'https://example.com/pkg.git'},{'com.unity.ugui':'latest'}]:
   errors,_=audit({'dependencies':dict(BASELINE,**extra)},None,'6000.0.87f1');self.assertTrue(errors)
 def test_lock(self):
  lock={'dependencies':{k:{'version':v,'depth':0,'source':'builtin' if k.startswith('com.unity.modules.') else 'registry','dependencies':{}} for k,v in BASELINE.items()}}
  self.assertEqual(audit({'dependencies':BASELINE},lock,'6000.0.87f1'),([],[]))
  lock['dependencies']['com.unity.ads']={'version':'4.0.0','depth':1,'source':'registry','dependencies':{}}
  self.assertTrue(audit({'dependencies':BASELINE},lock,'6000.0.87f1')[0])
  del lock['dependencies']['com.unity.ads'];lock['dependencies']['com.unity.ugui']['version']='9.0.0';self.assertTrue(audit({'dependencies':BASELINE},lock,'6000.0.87f1')[0])
 def test_build_paths(self):
  for file in ['Tools/build_android.sh','Tools/check_apk.sh']:
   self.assertIn('Builds/TramIO-arm64.apk',(root/file).read_text())
  self.assertIn('TRAMIO_STAGED_APK', (root/'Assets/TramIO/Editor/AndroidBuild.cs').read_text())
  self.assertIn('bash Tools/check_release.sh', (root/'Tools/build_android.sh').read_text())
  self.assertIn('mv -f --', (root/'Tools/build_android.sh').read_text())
if __name__=='__main__':unittest.main()
