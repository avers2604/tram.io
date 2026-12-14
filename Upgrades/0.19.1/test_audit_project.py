"""Test source audit reporting; fixtures are not a compiled Unity project."""
import tempfile,unittest
from pathlib import Path
from audit_project import audit,REQUIRED,CONTRACTS
class AuditTests(unittest.TestCase):
 def setUp(self):
  self.temp=tempfile.TemporaryDirectory();self.addCleanup(self.temp.cleanup);self.root=Path(self.temp.name)
  for folder,names in REQUIRED.items():
   for name in names:
    p=self.root/folder/name;p.parent.mkdir(parents=True,exist_ok=True);p.write_text('{}' if name.endswith('.json') else '')
  for file,tokens in CONTRACTS.items():
   p=self.root/file;p.parent.mkdir(parents=True,exist_ok=True);p.write_text('\n'.join(('# ' if p.suffix=='.sh' else '// ')+t for t in tokens)+'\n')
 def test_valid_fixture_never_claims_compiled(self):
  r=audit(self.root);self.assertEqual(r['status'],'source_checks_passed');self.assertFalse(r['unity_compiled']);self.assertFalse(r['android_tested']);self.assertIn('Unity has not resolved the package lock',r['notes'])
 def test_missing_runtime_component_is_error(self):
  (self.root/'Assets/TramIO/Core/ReplayRecorder.cs').unlink();r=audit(self.root);self.assertEqual(r['status'],'source_checks_failed');self.assertTrue(any('ReplayRecorder.cs' in e for e in r['errors']))
 def test_invalid_syntax_and_manifest_are_errors(self):
  (self.root/'Tools/broken.py').write_text('if:');(self.root/'Tools/broken.sh').write_text('if');(self.root/'Packages/manifest.json').write_text('{');r=audit(self.root);self.assertEqual(r['status'],'source_checks_failed');self.assertEqual(len(r['errors']),3)
if __name__=='__main__':unittest.main()
