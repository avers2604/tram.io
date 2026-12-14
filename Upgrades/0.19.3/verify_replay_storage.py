"""Independent failure-injection model and patch integration checks (not C# execution)."""
from pathlib import Path
import itertools, subprocess, sys, tempfile, unittest
HERE=Path(__file__).resolve().parent
class Interrupted(Exception):pass

def publish(directory,primary,backup,fail_at):
    p=directory/'match';b=directory/'match.bak';t=directory/'match.tmp'
    for path,value in [(p,primary),(b,backup)]:
        if value is not None:path.write_bytes(value)
    step=0
    def operation(action):
        nonlocal step
        if step==fail_at:raise Interrupted()
        step+=1;action()
    try:
        operation(lambda:t.write_bytes(b'valid:new'))
        if p.exists():
            if b.exists() and not p.read_bytes().startswith(b'valid:'):
                operation(p.unlink)
            else:
                if b.exists():operation(b.unlink)
                operation(lambda:p.rename(b))
        operation(lambda:t.rename(p))
        if b.exists():operation(b.unlink)
    except Interrupted:pass
    return [q.read_bytes() for q in (p,b) if q.exists()]

class ReplayStorageTests(unittest.TestCase):
    def test_source_contract(self):
        s=(HERE/'ReplayFileStore.cs').read_text()
        for token in ['ReplayCodec.Read','ReplayCodec.Write','stream.Flush(true)','File.Move(tmp,path)','IsReadable(path)','TryDelete(bak)','EndOfStreamException','InvalidDataException']:
            self.assertIn(token,s)
        self.assertIn('ReplayFileStore.Save(path', (HERE/'apply.py').read_text())
    def test_failure_matrix(self):
        states=[None,b'bad',b'valid:old'];cases=0
        for primary,backup,fail in itertools.product([None,b'bad',b'valid:latest'],states,range(8)):
            with tempfile.TemporaryDirectory() as d:
                result=publish(Path(d),primary,backup,fail)
                if any(v is not None and v.startswith(b'valid:') for v in (primary,backup)):
                    self.assertTrue(any(v.startswith(b'valid:') for v in result),(primary,backup,fail,result))
                if primary==b'valid:latest' and b'valid:new' not in result:self.assertIn(primary,result)
                if fail==7:self.assertEqual(result,[b'valid:new'])
                cases+=1
        self.assertEqual(cases,72)
    def test_previous_algorithm_loses_valid_backup(self):
        with tempfile.TemporaryDirectory() as d:
            p=Path(d)/'match';b=Path(d)/'match.bak';p.write_bytes(b'bad');b.write_bytes(b'valid:old')
            b.unlink();p.rename(b) # crash before tmp promotion
            self.assertEqual(b.read_bytes(),b'bad');self.assertFalse(p.exists())
            result=publish(Path(d),b'bad',b'valid:old',2)
            self.assertIn(b'valid:old',result)
if __name__=='__main__':unittest.main()
