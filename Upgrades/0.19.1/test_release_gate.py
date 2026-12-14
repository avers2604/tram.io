"""Exercise the real patched shell script with mock SDK/Unity tools, not an APK."""
import os,shutil,subprocess,sys,tempfile,unittest
from pathlib import Path
ROOT=Path(sys.argv.pop(1)).resolve()
class ReleaseGateTests(unittest.TestCase):
 def setUp(self):
  self.temp=tempfile.TemporaryDirectory();self.addCleanup(self.temp.cleanup);self.root=Path(self.temp.name)
  for d in ['Tools','Builds']:(self.root/d).mkdir()
  shutil.copyfile(ROOT/'Tools/build_android.sh',self.root/'Tools/build_android.sh')
  self.final=self.root/'Builds/TramIO-arm64.apk';self.final.write_text('previous verified fixture')
  (self.root/'Tools/audit_dependencies.py').write_text('import os,sys\nsys.exit(int(os.environ.get("FAIL_AUDIT","0")))\n')
  (self.root/'Tools/check_release.sh').write_text('#!/bin/bash\nset -eu\ntest -s "$1"\n[[ "$(cat "$1")" == "candidate fixture" ]]\nexit "${FAIL_CHECK:-0}"\n')
  unity=self.root/'unity-mock';unity.write_text('#!/bin/bash\nset -eu\ntouch unity-called\n[[ "${FAIL_UNITY:-0}" == 0 ]] || exit 1\n[[ "${NO_OUTPUT:-0}" == 0 ]] || exit 0\nprintf "candidate fixture" > "$TRAMIO_STAGED_APK"\n');unity.chmod(0o755)
  self.env=dict(os.environ,UNITY_EDITOR=str(unity),ZIPALIGN='mock',APKSIGNER='mock',APKANALYZER='mock')
 def build(self,**flags):
  p=subprocess.run(['bash','Tools/build_android.sh'],cwd=self.root,env=dict(self.env,**flags),capture_output=True,text=True)
  self.assertFalse(list((self.root/'Builds').glob('.release.*')),p.stderr)
  return p
 def test_success_promotes_candidate(self):
  p=self.build();self.assertEqual(p.returncode,0,p.stderr);self.assertEqual(self.final.read_text(),'candidate fixture')
 def test_failed_validation_preserves_previous(self):
  self.assertNotEqual(self.build(FAIL_CHECK='1').returncode,0);self.assertEqual(self.final.read_text(),'previous verified fixture')
 def test_failed_build_preserves_previous(self):
  self.assertNotEqual(self.build(FAIL_UNITY='1').returncode,0);self.assertEqual(self.final.read_text(),'previous verified fixture')
 def test_no_candidate_preserves_previous(self):
  self.assertNotEqual(self.build(NO_OUTPUT='1').returncode,0);self.assertEqual(self.final.read_text(),'previous verified fixture')
 def test_audit_failure_never_builds(self):
  self.assertNotEqual(self.build(FAIL_AUDIT='1').returncode,0);self.assertFalse((self.root/'unity-called').exists());self.assertEqual(self.final.read_text(),'previous verified fixture')
 def test_editor_menu_has_distinct_default(self):
  s=(ROOT/'Assets/TramIO/Editor/AndroidBuild.cs').read_text();self.assertIn('Builds/dev/TramIO-arm64.apk',s);self.assertIn('TRAMIO_STAGED_APK',s);self.assertNotIn('Path.GetFullPath("Builds/TramIO-arm64.apk")',s)
if __name__=='__main__':unittest.main()
