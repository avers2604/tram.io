"""Synthetic in-memory ELF/ZIP fixtures, not a Unity APK or device test."""
import io, struct, unittest, zipfile
from check_native import inspect_elf, inspect_archive, PAGE

def elf(load_align=PAGE, relro=0x1000, load_mem=0x5000, machine=183, offset=0, vaddr=0):
    ident=b'\x7fELF\x02\x01\x01'+bytes(9)
    headers=[(1,6,offset,vaddr,0,256,load_mem,load_align)]
    if relro is not None: headers.append((0x6474e552,4,0,vaddr,0,128,relro,1))
    h=struct.pack('<16sHHIQQQIHHHHHH',ident,3,machine,1,0,64,0,0,64,56,len(headers),0,0,0)
    return (h+b''.join(struct.pack('<IIQQQQQQ',*p) for p in headers)).ljust(max(256,offset+256),b'\0')

def archive(entries):
    f=io.BytesIO()
    with zipfile.ZipFile(f,'w',compression=zipfile.ZIP_DEFLATED) as z:
        for name,data in entries: z.writestr(name,data)
    f.seek(0)
    return f

class AndroidTests(unittest.TestCase):
    def errors(self,data): return inspect_elf(io.BytesIO(data),len(data))
    def test_load_alignment(self):
        self.assertFalse(self.errors(elf(relro=None)))
        for align in (0,1,4096,8192,24576): self.assertTrue(self.errors(elf(load_align=align,relro=None)))
        self.assertTrue(self.errors(elf(vaddr=4096,relro=None)))
    def test_relro(self):
        self.assertTrue(self.errors(elf()))
        self.assertFalse(self.errors(elf(relro=0x4000)))
        self.assertFalse(self.errors(elf(relro=0x1000,load_mem=0x1000)))
    def test_invalid_elf(self):
        self.assertTrue(self.errors(b'garbage'))
        self.assertTrue(self.errors(elf(machine=62,relro=None)))
        self.assertTrue(self.errors(elf(relro=None)[:80]))
    def test_required_libraries(self):
        good=elf(relro=None);entries=[('lib/arm64-v8a/libunity.so',good),('lib/arm64-v8a/libil2cpp.so',good)]
        self.assertEqual(inspect_archive(archive(entries)),(2,[]))
        self.assertTrue(inspect_archive(archive(entries[:1]))[1])
        self.assertTrue(inspect_archive(archive(entries+[('lib/x86_64/libextra.so',good)]))[1])
        self.assertTrue(inspect_archive(archive(entries+[('lib/arm64-v8a/libextra.so',elf())]))[1])
    def test_duplicate_library(self):
        import warnings
        good=elf(relro=None)
        with warnings.catch_warnings():
            warnings.simplefilter('ignore');f=archive([('lib/arm64-v8a/libunity.so',good),('lib/arm64-v8a/libunity.so',good),('lib/arm64-v8a/libil2cpp.so',good)])
        self.assertTrue(inspect_archive(f)[1])
if __name__=='__main__': unittest.main()
