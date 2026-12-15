"""Independent wire-format reference and source contracts, not C# execution."""
from pathlib import Path
import struct,random,sys,unittest
root=Path(sys.argv.pop(1)); core=root/'Assets/TramIO/Core'; runtime=root/'Assets/TramIO/Runtime'
HEADER=36; EXTRA=30; FRAME=9274; CAP=1201

def encode(palette,appearance,frames):
 return struct.pack('<4sI7I',b'TMR2' if appearance is not None else b'TMR1',len(frames),*palette)+ (b''.join(struct.pack('<BI',m,c) for m,c in appearance) if appearance is not None else b'')+b''.join(frames)

def decode(blob):
 magic,count,*palette=struct.unpack_from('<4sI7I',blob)
 if magic not in (b'TMR1',b'TMR2') or not 1<=count<=CAP:raise ValueError('header')
 offset=HEADER; appearance=None
 if magic==b'TMR2':
  appearance=[struct.unpack_from('<BI',blob,offset+5*i) for i in range(6)];offset+=EXTRA
  if any(not 1<=m<=6 for m,c in appearance):raise ValueError('model')
 if len(blob)!=offset+count*FRAME:raise ValueError('length')
 return palette,appearance,blob[offset:]
class Appearance(unittest.TestCase):
 def test_integration(self):
  c=(core/'Replay.cs').read_text();r=(runtime/'TramGame.Replay.cs').read_text();v=(runtime/'TramGame.Replay3D.cs').read_text()
  for token in ['MagicV2','HeaderV2','AppearanceAt','HasAppearance'] : self.assertIn(token,c)
  for token in ['recordedAppearance','r.variant','BodyColor(r.id)']:self.assertIn(token,r)
  self.assertIn('replay.AppearanceAt(i)',v)
 def test_compatibility(self):
  rng=random.Random(163);f=bytes(FRAME)
  for _ in range(500):
   p=[rng.getrandbits(32) for i in range(7)];a=[(rng.randrange(1,7),rng.getrandbits(32)) for i in range(6)]
   for appearance in [None,a]:
    blob=encode(p,appearance,[f,f]);self.assertEqual(decode(blob),(p,appearance,f+f));self.assertEqual(len(blob),HEADER+(EXTRA if appearance else 0)+2*FRAME)
 def test_malformed(self):
  b=encode([0]*7,[(i+1,0) for i in range(6)],[bytes(FRAME)])
  for n in range(HEADER,HEADER+EXTRA):
   with self.assertRaises((struct.error,ValueError)):decode(b[:n])
  for bad in [0,7,255]:
   for i in range(6):
    v=bytearray(b);v[HEADER+5*i]=bad
    with self.assertRaises(ValueError):decode(v)
  for v in [b+b'\0',b[:-1]]:
   with self.assertRaises(ValueError):decode(v)
 def test_maximum(self):self.assertEqual(HEADER+EXTRA+CAP*FRAME,11138140)
if __name__=='__main__':unittest.main()
