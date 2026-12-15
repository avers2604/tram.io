import importlib.util,sys,tempfile,unittest
from pathlib import Path
HERE=Path(__file__).resolve().parent
sys.path.insert(0,str(HERE))
from run_source_checks import PLAN,verify
class SourceCheckTests(unittest.TestCase):
 def test_exact_inventory(self):
  names=[name for name,_ in PLAN];self.assertEqual(len(names),len(set(names)));self.assertIn('verify_atlas_view.py',names);self.assertIn('verify_gestures.py',names);self.assertIn('verify_android.py',names);self.assertIn('test_release_gate.py',names)
 def test_failure_does_not_hide_later_success(self):
  with tempfile.TemporaryDirectory() as d:
   root=Path(d);tools=root/'Tools';tools.mkdir();(tools/'bad.py').write_text('raise SystemExit(7)\n');(tools/'good.py').write_text('print("OK")\n')
   report=verify(root,[('bad.py',False),('good.py',False)],timeout=5);self.assertEqual(report['failed'],1);self.assertEqual(report['passed'],1);self.assertEqual(report['checks'][0]['exit_code'],7);self.assertFalse(report['unity_compiled'])
 def test_missing_and_new_scripts_are_not_silently_ignored(self):
  with tempfile.TemporaryDirectory() as d:
   root=Path(d);tools=root/'Tools';tools.mkdir();(tools/'verify_new.py').write_text('pass\n');r=verify(root,[('verify_missing.py',False)],timeout=5);self.assertEqual(r['failed'],1);self.assertEqual(r['unlisted'],['verify_new.py']);self.assertEqual(r['checks'][0]['status'],'missing')
 def test_root_argument_and_working_directory(self):
  with tempfile.TemporaryDirectory() as d:
   root=Path(d);tools=root/'Tools';tools.mkdir();(tools/'verify_root.py').write_text('import sys, pathlib\nassert pathlib.Path(sys.argv[1])==pathlib.Path.cwd()\n');r=verify(root,[('verify_root.py',True)],timeout=5);self.assertEqual(r['passed'],1);self.assertEqual(r['failed'],0)
if __name__=='__main__':unittest.main()
