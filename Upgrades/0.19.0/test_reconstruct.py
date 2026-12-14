"""Tests of reconstruction orchestration, not C# or Unity execution."""
import hashlib,json,subprocess,tempfile,unittest,zipfile
from pathlib import Path
from reconstruct import restore, extract_base, BASE_SHA, STAGES, PIN

def git(root,*args):
    return subprocess.check_output(['git','-C',str(root),*args],stderr=subprocess.STDOUT).decode().strip()

def fixture(root,fail=False):
    base=root/'base.zip';repo=root/'repo';repo.mkdir()
    with zipfile.ZipFile(base,'w') as z:
        z.writestr('TramIO_0.12/Assets/TramIO/Editor/Setup.cs','PlayerSettings.bundleVersion="0.12.0";')
        z.writestr('TramIO_0.12/ProjectSettings/ProjectVersion.txt','m_EditorVersion: 6000.0.23f1\n')
        z.writestr('TramIO_0.12/Packages/manifest.json','{"dependencies":{}}')
        z.writestr('TramIO_0.12/Tools/__pycache__/old.pyc','cache')
    for i,stage in enumerate(STAGES):
        d=repo/'Upgrades'/stage;d.mkdir(parents=True)
        code=f'from pathlib import Path\nimport sys\nr=Path(sys.argv[1])\np=r/"order.txt"\np.write_text((p.read_text() if p.exists() else "")+{stage!r}+"\\n")\n'
        if fail and i==2:code+='raise SystemExit("fixture failure")\n'
        if stage=='0.18.6':code+='(r/"Assets/TramIO/Editor/Setup.cs").write_text(\'PlayerSettings.bundleVersion="0.18.6";\')\n'
        (d/'apply.py').write_text(code)
    git(repo,'init','-q');git(repo,'add','.');git(repo,'-c','user.name=Test','-c','user.email=test@example.invalid','commit','-qm','fixture')
    return base,repo,git(repo,'rev-parse','HEAD'),hashlib.sha256(base.read_bytes()).hexdigest()

class ReconstructionTests(unittest.TestCase):
    def test_all_stages_and_immutable_checkout(self):
        with tempfile.TemporaryDirectory() as d:
            root=Path(d);base,repo,pin,sha=fixture(root)
            (repo/'Upgrades/0.13.0/apply.py').write_text('raise SystemExit("dirty working tree")')
            out=root/'out';restore(base,repo,out,pin=pin,base_sha=sha)
            self.assertEqual((out/'order.txt').read_text().splitlines(),list(STAGES))
            self.assertFalse((out/'Tools/__pycache__').exists())
            report=json.loads((out/'RECONSTRUCTION.json').read_text());self.assertEqual(report['stages'],list(STAGES));self.assertEqual(report['source_commit'],pin);self.assertEqual(report['unity_compiled'],False)
            self.assertEqual(hashlib.sha256(base.read_bytes()).hexdigest(),sha)
    def test_failure_leaves_no_output(self):
        with tempfile.TemporaryDirectory() as d:
            root=Path(d);base,repo,pin,sha=fixture(root,True);out=root/'out'
            with self.assertRaises(RuntimeError):restore(base,repo,out,pin=pin,base_sha=sha)
            self.assertFalse(out.exists())
    def test_wrong_hash_and_existing_destination(self):
        with tempfile.TemporaryDirectory() as d:
            root=Path(d);base,repo,pin,sha=fixture(root);out=root/'out'
            with self.assertRaises(ValueError):restore(base,repo,out,pin=pin,base_sha='0'*64)
            self.assertFalse(out.exists());out.mkdir();(out/'keep').write_text('safe')
            with self.assertRaises(FileExistsError):restore(base,repo,out,pin=pin,base_sha=sha)
            self.assertEqual((out/'keep').read_text(),'safe')
    def test_unsafe_archive_rejected(self):
        with tempfile.TemporaryDirectory() as d:
            root=Path(d);base=root/'bad.zip';out=root/'out';out.mkdir()
            with zipfile.ZipFile(base,'w') as z:z.writestr('TramIO_0.12/../escape','bad')
            with self.assertRaises(ValueError):extract_base(base,out,hashlib.sha256(base.read_bytes()).hexdigest())
            self.assertFalse((root/'escape').exists())
    def test_real_base_archive(self):
        base=Path('/mnt/data/TramIO_Unity_0.12.0.zip')
        if not base.is_file():self.skipTest('Original archive not supplied in environment')
        with tempfile.TemporaryDirectory() as d:
            out=Path(d);extract_base(base,out,BASE_SHA)
            self.assertIn('bundleVersion="0.12.0"',(out/'Assets/TramIO/Editor/Setup.cs').read_text())
            self.assertTrue((out/'Packages/manifest.json').is_file());self.assertTrue((out/'ProjectSettings/ProjectVersion.txt').is_file())
            self.assertGreater(len(list((out/'Assets').rglob('*.cs'))),30)
if __name__=='__main__':unittest.main()
