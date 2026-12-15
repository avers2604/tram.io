"""Independent checks of the actual embedded raster and mapped arena IDs; no Unity execution."""
from pathlib import Path
import base64,gzip,re,sys,unittest
ROOT=Path(sys.argv.pop(1)) if len(sys.argv)>1 else Path(__file__).resolve().parents[1]
class Countries(unittest.TestCase):
 @classmethod
 def setUpClass(cls):
  source=(ROOT/'AtlasCountries.cs').read_text() if (ROOT/'AtlasCountries.cs').exists() else (ROOT/'Assets/TramIO/Core/AtlasCountries.cs').read_text()
  cls.mask=gzip.decompress(base64.b64decode(re.search(r'Compressed="([A-Za-z0-9+/=]+)"',source)[1],validate=True))
  cls.ids={key:int(value) for key,value in re.findall(r'case ArenaShape\.(\w+):return (\d+);',source)}
 def test_dimensions(self):
  self.assertEqual(len(self.mask),64800);self.assertEqual(len(set(self.mask)),173);self.assertIn(0,self.mask);self.assertLessEqual(max(self.mask),177)
 def test_country_ids(self):
  expected={'Argentina':10,'Greenland':23,'Mexico':28,'Brazil':30,'France':44,'Madagascar':79,'SouthKorea':97,'India':99,'Turkey':125,'Australia':138,'Italy':142,'UnitedKingdom':144,'Iceland':145,'Japan':156}
  self.assertEqual(self.ids,expected);self.assertTrue(all(i in self.mask for i in expected.values()))
 def test_pin_locations(self):
  pins={'Mexico':(-102,23),'Brazil':(-52,-12),'Greenland':(-43,72),'Argentina':(-64,-36),'Italy':(12,42),'UnitedKingdom':(-3,55),'Iceland':(-19,65),'France':(2,46),'Turkey':(35,39),'Japan':(138,37),'India':(79,22),'SouthKorea':(127,36),'Madagascar':(47,-20),'Australia':(134,-25)}
  for name,(lon,lat) in pins.items():
   with self.subTest(name=name): self.assertEqual(self.mask[(lat+90)*360+lon+180],self.ids[name])
 def test_real_land_boundaries(self):
  # At least one neighboring land cell in Brazil and Argentina has a different land ID.
  for name in ['Brazil','Argentina','France','India','Mexico']:
   cid=self.ids[name];self.assertTrue(any(self.mask[y*360+x]==cid and any(v not in (0,cid) for v in [self.mask[y*360+(x+1)%360],self.mask[y*360+(x-1)%360],self.mask[(y+1)*360+x],self.mask[(y-1)*360+x]]) for y in range(1,179) for x in range(360)))
 def test_ocean_not_country(self):self.assertEqual(self.mask[(90+0)*360+180-140],0)
if __name__=='__main__':unittest.main()
