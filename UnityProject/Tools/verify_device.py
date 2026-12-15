"""Tests for read-only Android preflight with a mocked ADB transport."""
import subprocess, unittest
from unittest.mock import patch
from android_device import probe
class DeviceTests(unittest.TestCase):
 def run_probe(self, sdk='30', abis='arm64-v8a,armeabi-v7a', page='4096', state='device', require_16k=False, serial=None):
  values={('get-state',):state,('shell','getprop','ro.build.version.sdk'):sdk,('shell','getprop','ro.product.cpu.abilist'):abis,('shell','getconf','PAGE_SIZE'):page}
  prefix=['adb']+(['-s',serial] if serial else [])
  def execute(args,**kwargs):
   self.assertEqual(args[:len(prefix)],prefix)
   tail=tuple(args[len(prefix):]);self.assertIn(tail,values)
   return subprocess.CompletedProcess(args,0,values[tail]+'\n','')
  with patch('android_device.subprocess.run',side_effect=execute):
   return probe('adb',serial,require_16k)
 def test_android11_arm64_4k(self):
  r=self.run_probe();self.assertTrue(r['eligible']);self.assertEqual(r['api_level'],30);self.assertEqual(r['page_size'],4096);self.assertFalse(r['app_tested'])
 def test_16k(self):
  r=self.run_probe(sdk='35',page='16384',require_16k=True,serial='test-device');self.assertTrue(r['eligible']);self.assertNotIn('test-device',str(r))
 def test_4k_not_16k(self):
  self.assertFalse(self.run_probe(require_16k=True)['eligible'])
 def test_wrong_device(self):
  for args in ({'sdk':'29'},{'abis':'x86_64'},{'page':'8192'},{'sdk':'unknown'},{'state':'unauthorized'}):
   with self.subTest(args=args):self.assertFalse(self.run_probe(**args)['eligible'])
 def test_transport_failure(self):
  for error in (OSError('adb missing'),subprocess.TimeoutExpired('adb',10),subprocess.CalledProcessError(1,'adb')):
   with self.subTest(error=error),patch('android_device.subprocess.run',side_effect=error):
    r=probe('adb');self.assertFalse(r['eligible']);self.assertFalse(r['app_tested'])
if __name__=='__main__':unittest.main()
