"""Dependency policy and build-path regression checks (no Unity required)."""
from pathlib import Path
import json,os,shutil,subprocess,sys,tempfile,unittest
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
 def fixture(self):
  return {'dependencies':{k:{'version':v,'depth':0,'source':'builtin','dependencies':{}} for k,v in BASELINE.items()}}
 def test_locked_transitive_minimum(self):
  lock=self.fixture();d=lock['dependencies'];d['com.unity.ugui']['dependencies']['com.unity.example']='2.0.0';d['com.unity.example']={'version':'1.0.0','depth':1,'source':'registry','dependencies':{}}
  self.assertTrue(audit({'dependencies':BASELINE},lock,'6000.0.87f1')[0]);d['com.unity.example']['version']='2.1.0';self.assertEqual(audit({'dependencies':BASELINE},lock,'6000.0.87f1'),([],[]))
 def test_unreachable_and_invalid_depth(self):
  lock=self.fixture();d=lock['dependencies'];d['com.unity.example']={'version':'1.0.0','depth':1,'source':'registry','dependencies':{}}
  self.assertTrue(audit({'dependencies':BASELINE},lock,'6000.0.87f1')[0]);d['com.unity.ugui']['dependencies']['com.unity.example']='1.0.0';d['com.unity.example']['depth']=0
  self.assertTrue(audit({'dependencies':BASELINE},lock,'6000.0.87f1')[0])
 def test_malformed_lock(self):
  for lock in ({},{'dependencies':[]},{'dependencies':{'com.unity.ugui':None}}):
   self.assertTrue(audit({'dependencies':BASELINE},lock,'6000.0.87f1')[0])
 def test_migration_configuration(self):
  self.assertEqual(json.loads((root/'Packages/manifest.json').read_text())['dependencies'],BASELINE)
  self.assertIn('m_EditorVersion: 6000.0.87f1', (root/'ProjectSettings/ProjectVersion.txt').read_text().splitlines())
  self.assertEqual(BASELINE['com.unity.render-pipelines.universal'],'17.0.4')
 def test_editmode_rejects_stale_result(self):
  with tempfile.TemporaryDirectory() as d:
   p=Path(d);(p/'Tools').mkdir();(p/'Logs').mkdir();shutil.copyfile(root/'Tools/test_editmode.sh',p/'Tools/test_editmode.sh')
   (p/'Logs/editmode.xml').write_text('<test-run result="Passed" failed="0" total="1" passed="1"/>')
   mock=p/'unity';mock.write_text('#!/bin/bash\nexit 0\n');mock.chmod(0o755)
   result=subprocess.run(['bash','Tools/test_editmode.sh'],cwd=p,env=dict(os.environ,UNITY_EDITOR=str(mock)),capture_output=True,text=True)
   self.assertNotEqual(result.returncode,0)
 def test_migration_gate(self):
  # The editor double only exercises shell exit paths; it is not Unity or a resolved lock.
  for marker,strict_ok,expected in [(False,True,False),(True,False,False),(True,True,True)]:
   with self.subTest(marker=marker,strict_ok=strict_ok), tempfile.TemporaryDirectory() as d:
    p=Path(d);(p/'Tools').mkdir();shutil.copyfile(root/'Tools/prepare_unity.sh',p/'Tools/prepare_unity.sh')
    (p/'Tools/audit_dependencies.py').write_text('import os,sys\nsys.exit(1 if "--strict" in sys.argv and os.environ["STRICT_OK"]=="0" else 0)\n')
    (p/'Tools/test_editmode.sh').write_text('#!/bin/bash\ntouch editmode-called\n')
    mock=p/'unity';mock.write_text('#!/bin/bash\nif [[ "$MARKER" == 1 ]]; then printf 6000.0.87f1 > "$TRAMIO_MIGRATION_MARKER"; fi\n');mock.chmod(0o755)
    result=subprocess.run(['bash','Tools/prepare_unity.sh'],cwd=p,env=dict(os.environ,UNITY_EDITOR=str(mock),MARKER=str(int(marker)),STRICT_OK=str(int(strict_ok))),capture_output=True,text=True)
    self.assertEqual(result.returncode==0,expected,result.stdout+result.stderr);self.assertEqual((p/'editmode-called').exists(),expected)
 def test_build_paths(self):
  for file in ['Tools/build_android.sh','Tools/check_apk.sh']:
   self.assertIn('Builds/TramIO-arm64.apk',(root/file).read_text())
  self.assertIn('TRAMIO_STAGED_APK', (root/'Assets/TramIO/Editor/AndroidBuild.cs').read_text())
  self.assertIn('bash Tools/check_release.sh', (root/'Tools/build_android.sh').read_text())
  self.assertIn('mv -f --', (root/'Tools/build_android.sh').read_text())
if __name__=='__main__':unittest.main()
