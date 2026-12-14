"""Local orchestration and guard tests; not Unity execution."""
import json,subprocess,tempfile,unittest,sys
from pathlib import Path
from pilot_guard import pilot_violations
from prepare_pilot import prepare,PILOTS

class PilotTests(unittest.TestCase):
 def setUp(self):
  self.tmp=tempfile.TemporaryDirectory();self.addCleanup(self.tmp.cleanup);self.root=Path(self.tmp.name)
  self.source=self.root/'source';self.source.mkdir();self.repo=self.root/'repo';self.repo.mkdir()
  for d in ('Assets/TramIO/Core','Assets/TramIO/Runtime','Assets/TramIO/Editor','Packages','ProjectSettings','Tools'):(self.source/d).mkdir(parents=True,exist_ok=True)
  (self.source/'Assets/TramIO/Editor/Setup.cs').write_text('PlayerSettings.bundleVersion="0.18.6";')
  (self.source/'Packages/manifest.json').write_text('{"dependencies":{}}')
  (self.source/'ProjectSettings/ProjectVersion.txt').write_text('m_EditorVersion: 6000.0.23f1\n')
  (self.source/'Tools/audit_dependencies.py').write_text('# release guard fixture\n')
  (self.source/'Tools/pilot_guard.py').write_text('# guard fixture\n')
  (self.source/'Library').mkdir();(self.source/'Library/cache').write_text('do not copy')
  (self.source/'Builds').mkdir();(self.source/'Builds/old').write_text('do not copy')
  self.original=self.snapshot(self.source)
 def snapshot(self,p):return {str(f.relative_to(p)):f.read_bytes() for f in p.rglob('*') if f.is_file()}
 def fixture_repo(self,behavior='ok'):
  for name,(stage,script,extra) in PILOTS.items():
   dest=self.repo/'Upgrades'/stage;dest.mkdir(parents=True,exist_ok=True)
   content='from pathlib import Path\nimport sys\nr=Path(sys.argv[1])\n'
   content+='(r/"Tools/pilot-result.txt").write_text('+repr(name)+')\n'
   if behavior=='fail':content+='raise SystemExit("fixture failure")\n'
   (dest/script).write_text(content)
  self.git('init','-q');self.git('add','.');self.git('-c','user.name=Test','-c','user.email=test@example.invalid','commit','-qm','fixture');return self.git('rev-parse','HEAD')
 def git(self,*args):return subprocess.check_output(['git','-C',str(self.repo),*args],stderr=subprocess.STDOUT).decode().strip()
 def test_each_pilot_isolated_and_pinned(self):
  pin=self.fixture_repo()
  for name,(stage,script,extra) in PILOTS.items():
   (self.repo/'Upgrades'/stage/script).write_text('raise SystemExit("dirty working tree")')
   out=self.root/name;prepare(self.source,self.repo,out,name,pin=pin)
   self.assertEqual((out/'Tools/pilot-result.txt').read_text(),name)
   self.assertEqual(json.loads((out/'TRAMIO_PILOT.json').read_text())['pilot'],name)
   self.assertTrue(pilot_violations(out));self.assertFalse((out/'Library').exists());self.assertFalse((out/'Builds').exists())
  self.assertEqual(self.original,self.snapshot(self.source))
 def test_failed_installer_leaves_no_copy(self):
  pin=self.fixture_repo('fail');out=self.root/'failed'
  with self.assertRaises(RuntimeError):prepare(self.source,self.repo,out,'jobs',pin=pin)
  self.assertFalse(out.exists());self.assertEqual(self.original,self.snapshot(self.source))
 def test_existing_destination_rejected(self):
  pin=self.fixture_repo();out=self.root/'existing';out.mkdir();(out/'keep').write_text('keep')
  with self.assertRaises(FileExistsError):prepare(self.source,self.repo,out,'jobs',pin=pin)
  self.assertEqual((out/'keep').read_text(),'keep')
 def test_manual_pilot_guard(self):
  for path in ('Assets/TramIO/GeometryPilot','Assets/TramIO/TypographyPilot','Assets/TramIO/JobsPilot','Assets/TramIO/Runtime/TramGame.EnhancedInputPilot.cs','Packages/manifest.before-profiler-pilot.json','TRAMIO_PILOT.json'):
   p=self.source/path;p.parent.mkdir(parents=True,exist_ok=True);p.touch();self.assertTrue(pilot_violations(self.source),path);p.unlink()
  self.assertFalse(pilot_violations(self.source))
 def test_contaminated_source_rejected(self):
  pin=self.fixture_repo();(self.source/'TRAMIO_PILOT.json').write_text('{}');out=self.root/'out'
  with self.assertRaises(ValueError):prepare(self.source,self.repo,out,'jobs',pin=pin)
  self.assertFalse(out.exists())
 def test_symlink_rejected(self):
  pin=self.fixture_repo();(self.source/'Assets/link').symlink_to(self.root/'missing');out=self.root/'out'
  with self.assertRaises(ValueError):prepare(self.source,self.repo,out,'jobs',pin=pin)
  self.assertFalse(out.exists())
 def test_guard_wired_into_audit(self):
  # Minimal fixture preserving the actual import and result anchors.
  audit=self.source/'Tools/audit_dependencies.py'
  audit.write_text('from pathlib import Path\ndef audit(*args):return [],[]\ndef main():\n r=Path(__file__).resolve().parents[1]\n manifest=lock=editor=None\n errors,warnings=audit(manifest,lock,editor)\n print(errors)\n return int(bool(errors))\nif __name__=="__main__":raise SystemExit(main())\n')
  (self.source/'Tools/audit_project.py').touch();(self.source/'Tools/pilot_guard.py').unlink()
  cmd=[sys.executable,str(Path(__file__).resolve().parent/'apply.py'),str(self.source)]
  subprocess.run(cmd,check=True,capture_output=True)
  self.assertEqual(subprocess.run([sys.executable,str(audit)],capture_output=True).returncode,0)
  (self.source/'Assets/TramIO/GeometryPilot').mkdir()
  result=subprocess.run([sys.executable,str(audit)],capture_output=True,text=True)
  self.assertEqual(result.returncode,1);self.assertIn('GeometryPilot',result.stdout)
  self.assertNotEqual(subprocess.run(cmd,capture_output=True).returncode,0)
 def test_nested_destination_rejected(self):
  pin=self.fixture_repo()
  with self.assertRaises(ValueError):prepare(self.source,self.repo,self.source/'nested','jobs',pin=pin)
  self.assertFalse((self.source/'nested').exists())
if __name__=='__main__':unittest.main()
