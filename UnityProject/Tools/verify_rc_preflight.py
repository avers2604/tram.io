"""Exercise the cross-platform RC preflight using mocks, not a Unity editor."""
import tempfile,unittest,subprocess
from pathlib import Path
from unittest.mock import patch
from rc_preflight import preflight,EDITOR
GOOD='<test-run result="Passed" total="2" passed="2" failed="0"/>'
class PreflightTests(unittest.TestCase):
 def run_case(self,mode):
  with tempfile.TemporaryDirectory() as d:
   root=Path(d);unity=root/'Unity.exe';unity.touch()
   (root/'Packages').mkdir();calls=[]
   def execute(args,**kw):
    calls.append(args)
    if 'audit_dependencies.py' in Path(args[1]).name:
     if '--strict' in args and mode=='no-lock':raise subprocess.CalledProcessError(1,args)
     return
    if '-executeMethod' in args:
     if mode!='no-marker':Path(kw['env']['TRAMIO_MIGRATION_MARKER']).write_text(EDITOR)
     return
    if '-runTests' in args:
     kind=args[args.index('-testPlatform')+1]
     if mode=='no-report' and kind=='EditMode':return
     path=Path(args[args.index('-testResults')+1])
     path.write_text('<test-run result="Failed" total="2" passed="1" failed="1"/>' if mode=='failed-play' and kind=='PlayMode' else '<test-run result="Passed" total="2" passed="1" failed="0"/>' if mode=='skipped' else GOOD)
   with patch('rc_preflight.subprocess.run',side_effect=execute):
    if mode=='good':
     report=preflight(root,unity);self.assertEqual(report['editmode_passed'],2);self.assertEqual(report['playmode_passed'],2);self.assertFalse(report['apk_built']);self.assertFalse(report['android_tested'])
    else:
     with self.assertRaises((ValueError,RuntimeError,OSError,subprocess.CalledProcessError)):preflight(root,unity)
   self.assertEqual(any('PlayMode' in x for x in calls),mode in ('good','failed-play'))
 def test_success(self):self.run_case('good')
 def test_missing_import_marker(self):self.run_case('no-marker')
 def test_missing_lock(self):self.run_case('no-lock')
 def test_missing_editmode_report(self):self.run_case('no-report')
 def test_failed_playmode(self):self.run_case('failed-play')
 def test_skipped_tests_rejected(self):self.run_case('skipped')
if __name__=='__main__':unittest.main()
